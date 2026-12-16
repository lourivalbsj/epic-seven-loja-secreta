using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Windows.Foundation;
using Windows.Globalization;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage.Streams;

namespace EpicSevenLojaSecreta
{
    public class OcrLineInfo
    {
        public string Text;
        public string Norm;
        public int X1, Y1, X2, Y2, Cx, Cy;
    }

    public class FrameData : IDisposable
    {
        public Bitmap Bitmap;
        public List<OcrLineInfo> Lines;
        public void Dispose()
        {
            if (Bitmap != null) { Bitmap.Dispose(); Bitmap = null; }
        }
    }

    public class WindowInfo
    {
        public IntPtr Hwnd;
        public int X, Y, Width, Height;
    }

    public class TargetMatch
    {
        public string Type; // "Covenant" or "Mystic"
        public string Name;
        public string Via;
        public int BtnX, BtnY;
    }

    public class ModalSearchResult
    {
        public OcrLineInfo Button;
        public OcrLineInfo CancelButton;
        public List<string> DebugTexts;
        public List<string> FullModalNorms;
    }

    public class StopAutomationException : Exception
    {
        public bool PossibleShieldBlock;
        public StopAutomationException(string msg, bool shield) : base(msg)
        {
            PossibleShieldBlock = shield;
        }
    }

    public static class Win32
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X, Y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx, dy;
            public uint mouseData, dwFlags, time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct INPUTUNION
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SetCursorPos(int X, int Y);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool GetCursorPos(out POINT lpPoint);
        [DllImport("user32.dll")] public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        public const int VK_ESCAPE = 0x1B;
        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;

        public static bool IsEscPressed()
        {
            return (GetAsyncKeyState(VK_ESCAPE) & 0x8000) != 0;
        }

        public static bool MoveCursorChecked(int x, int y)
        {
            if (!SetCursorPos(x, y)) return false;
            Thread.Sleep(35);
            POINT cur;
            if (!GetCursorPos(out cur)) return false;
            return Math.Abs(cur.X - x) <= 15 && Math.Abs(cur.Y - y) <= 15;
        }

        public static bool ClickAt(int x, int y)
        {
            if (!MoveCursorChecked(x, y)) return false;
            Thread.Sleep(85);
            INPUT[] down = new INPUT[1];
            down[0].type = 0;
            down[0].u.mi.dwFlags = MOUSEEVENTF_LEFTDOWN;
            uint r1 = SendInput(1, down, Marshal.SizeOf(typeof(INPUT)));
            Thread.Sleep(95);
            INPUT[] up = new INPUT[1];
            up[0].type = 0;
            up[0].u.mi.dwFlags = MOUSEEVENTF_LEFTUP;
            uint r2 = SendInput(1, up, Marshal.SizeOf(typeof(INPUT)));
            return (r1 == 1 && r2 == 1);
        }

        public static bool Drag(int x1, int y1, int x2, int y2, int steps, CancellationToken ct)
        {
            if (!MoveCursorChecked(x1, y1)) return false;
            Thread.Sleep(55);
            INPUT[] down = new INPUT[1];
            down[0].type = 0;
            down[0].u.mi.dwFlags = MOUSEEVENTF_LEFTDOWN;
            if (SendInput(1, down, Marshal.SizeOf(typeof(INPUT))) != 1) return false;
            Thread.Sleep(70);

            for (int i = 1; i <= steps; i++)
            {
                if (IsEscPressed() || ct.IsCancellationRequested)
                {
                    INPUT[] cancelUp = new INPUT[1];
                    cancelUp[0].type = 0;
                    cancelUp[0].u.mi.dwFlags = MOUSEEVENTF_LEFTUP;
                    SendInput(1, cancelUp, Marshal.SizeOf(typeof(INPUT)));
                    return false;
                }
                int cx = x1 + (x2 - x1) * i / steps;
                int cy = y1 + (y2 - y1) * i / steps;
                if (!SetCursorPos(cx, cy)) return false;
                Thread.Sleep(18);
            }

            Thread.Sleep(120);
            INPUT[] up = new INPUT[1];
            up[0].type = 0;
            up[0].u.mi.dwFlags = MOUSEEVENTF_LEFTUP;
            uint rUp = SendInput(1, up, Marshal.SizeOf(typeof(INPUT)));
            return (rUp == 1);
        }
    }

    public class ShopBotEngine
    {
        private readonly OcrEngine _ocr;
        private readonly Random _rng = new Random();
        private readonly Action<string, string> _log;
        private readonly Action<int, int, int, int, bool> _onStats;

        public int Refreshes { get; private set; }
        public int CovenantCount { get; private set; }
        public int MysticCount { get; private set; }

        public ShopBotEngine(Action<string, string> logCallback, Action<int, int, int, int, bool> statsCallback)
        {
            _log = logCallback;
            _onStats = statsCallback;
            _ocr = OcrEngine.TryCreateFromLanguage(new Language("pt-BR"));
            if (_ocr == null)
                throw new InvalidOperationException("Pacote de OCR pt-BR do Windows não está disponível.");
        }

        public void ResetStats()
        {
            Refreshes = 0;
            CovenantCount = 0;
            MysticCount = 0;
        }

        private static string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            string formD = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < formD.Length; i++)
            {
                char ch = formD[i];
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return sb.ToString().ToLowerInvariant().Trim();
        }

        private void CheckAbort(IntPtr hwnd, CancellationToken ct)
        {
            if (ct.IsCancellationRequested)
                throw new StopAutomationException("Interrompido pelo usuário.", false);
            if (Win32.IsEscPressed())
                throw new StopAutomationException("Tecla ESC pressionada pelo usuário.", false);
            if (hwnd != IntPtr.Zero && Win32.GetForegroundWindow() != hwnd)
                throw new StopAutomationException("A janela do Epic Seven perdeu o foco.", false);
        }

        private void WaitInterruptible(int ms, IntPtr hwnd, CancellationToken ct)
        {
            int elapsed = 0;
            while (elapsed < ms)
            {
                CheckAbort(hwnd, ct);
                int step = Math.Min(40, ms - elapsed);
                Thread.Sleep(step);
                elapsed += step;
            }
        }

        private WindowInfo GetE7Window()
        {
            Process[] procs = Process.GetProcessesByName("EpicSeven");
            Process proc = procs.FirstOrDefault(p => p.MainWindowHandle != IntPtr.Zero);
            if (proc == null)
                throw new StopAutomationException("Janela do Epic Seven não encontrada. Abra o jogo na Loja Secreta.", false);

            IntPtr hwnd = proc.MainWindowHandle;
            Win32.RECT cRect;
            Win32.POINT pt = new Win32.POINT();
            Win32.GetClientRect(hwnd, out cRect);
            Win32.ClientToScreen(hwnd, ref pt);
            int cw = cRect.Right - cRect.Left;
            int ch = cRect.Bottom - cRect.Top;
            if (cw < 640 || ch < 360)
                throw new StopAutomationException(string.Format("Janela do Epic Seven minimizada ou inválida ({0}x{1}).", cw, ch), false);

            return new WindowInfo { Hwnd = hwnd, X = pt.X, Y = pt.Y, Width = cw, Height = ch };
        }

        private void FocusE7(IntPtr hwnd)
        {
            if (Win32.IsIconic(hwnd))
                Win32.ShowWindow(hwnd, 9);
            Win32.keybd_event(0x12, 0, 0, UIntPtr.Zero);
            Win32.keybd_event(0x12, 0, 2, UIntPtr.Zero);
            Win32.SetForegroundWindow(hwnd);
            Thread.Sleep(450);
            if (Win32.GetForegroundWindow() != hwnd)
                throw new StopAutomationException("Não foi possível colocar o Epic Seven em primeiro plano.", false);
        }

        private static T WaitWinRt<T>(IAsyncOperation<T> op)
        {
            using (ManualResetEventSlim mre = new ManualResetEventSlim(false))
            {
                op.Completed = (info, status) => mre.Set();
                mre.Wait();
                return op.GetResults();
            }
        }

        private static uint WaitWinRtUint(IAsyncOperation<uint> op)
        {
            using (ManualResetEventSlim mre = new ManualResetEventSlim(false))
            {
                op.Completed = (info, status) => mre.Set();
                mre.Wait();
                return op.GetResults();
            }
        }

        private FrameData CaptureAndOcr(WindowInfo win, CancellationToken ct)
        {
            CheckAbort(win.Hwnd, ct);

            Bitmap bmp = new Bitmap(win.Width, win.Height);
            try
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(win.X, win.Y, 0, 0, bmp.Size);
                }

                byte[] pngBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    pngBytes = ms.ToArray();
                }

                List<OcrLineInfo> lines = new List<OcrLineInfo>();
                using (InMemoryRandomAccessStream ras = new InMemoryRandomAccessStream())
                {
                    using (DataWriter writer = new DataWriter(ras.GetOutputStreamAt(0)))
                    {
                        writer.WriteBytes(pngBytes);
                        WaitWinRtUint(writer.StoreAsync());
                        writer.DetachStream();
                    }
                    ras.Seek(0);

                    BitmapDecoder decoder = WaitWinRt(BitmapDecoder.CreateAsync(ras));
                    using (SoftwareBitmap softBmp = WaitWinRt(decoder.GetSoftwareBitmapAsync()))
                    {
                        OcrResult ocrResult = WaitWinRt(_ocr.RecognizeAsync(softBmp));
                        foreach (OcrLine line in ocrResult.Lines)
                        {
                            double minX = double.MaxValue, minY = double.MaxValue;
                            double maxX = 0, maxY = 0;
                            foreach (OcrWord w in line.Words)
                            {
                                var r = w.BoundingRect;
                                if (r.X < minX) minX = r.X;
                                if (r.Y < minY) minY = r.Y;
                                if (r.X + r.Width > maxX) maxX = r.X + r.Width;
                                if (r.Y + r.Height > maxY) maxY = r.Y + r.Height;
                            }
                            lines.Add(new OcrLineInfo
                            {
                                Text = line.Text,
                                Norm = NormalizeText(line.Text),
                                X1 = (int)minX,
                                Y1 = (int)minY,
                                X2 = (int)maxX,
                                Y2 = (int)maxY,
                                Cx = (int)((minX + maxX) / 2.0),
                                Cy = (int)((minY + maxY) / 2.0)
                            });
                        }
                    }
                }
                return new FrameData { Bitmap = bmp, Lines = lines };
            }
            catch
            {
                bmp.Dispose();
                throw;
            }
        }

        private static string GetItemListSignature(List<OcrLineInfo> lines, WindowInfo win)
        {
            int xMin = (int)(win.Width * 0.50);
            int xMax = (int)(win.Width * 0.84);
            int yMin = (int)(win.Height * 0.11);
            int yMax = (int)(win.Height * 0.98);
            string[] skip = { "equipamento", "heroi", "apenas 1 disponivel", "consumivel", "moeda", "item", "evocacao" };

            var names = lines
                .Where(l => l.Cx >= xMin && l.Cx <= xMax && l.Cy >= yMin && l.Cy <= yMax && !skip.Contains(l.Norm))
                .OrderBy(l => l.Y1)
                .Select(l => l.Norm);
            return string.Join(" | ", names);
        }

        private void ClickClient(WindowInfo win, int cx, int cy)
        {
            int jx = _rng.Next(-4, 5);
            int jy = _rng.Next(-3, 4);
            bool ok = Win32.ClickAt(win.X + cx + jx, win.Y + cy + jy);
            if (!ok)
                throw new StopAutomationException(
                    string.Format("SetCursorPos/SendInput falhou ou foi bloqueado ao clicar em ({0},{1}).", cx, cy), true);
        }

        private static bool IsButtonAvailable(Bitmap bmp, int cx, int cy)
        {
            int xStart = Math.Max(2, cx - (int)(bmp.Width * 0.035));
            int xEnd = Math.Min(bmp.Width - 3, cx + (int)(bmp.Width * 0.035));
            int yStart = Math.Max(2, cy - (int)(bmp.Height * 0.025));
            int yEnd = Math.Min(bmp.Height - 3, cy + (int)(bmp.Height * 0.025));

            int brightWhite = 0, greenCount = 0, nonWhite = 0, sumR = 0, sumG = 0, cnt = 0;
            for (int x = xStart; x <= xEnd; x += 4)
            {
                for (int y = yStart; y <= yEnd; y += 3)
                {
                    System.Drawing.Color c = bmp.GetPixel(x, y);
                    sumR += c.R;
                    sumG += c.G;
                    cnt++;
                    if (c.R > 190 && c.G > 190 && c.B > 190)
                    {
                        brightWhite++;
                        continue;
                    }
                    nonWhite++;
                    if (c.G >= 35 && c.G >= (c.R + 10) && c.G >= (c.B + 8))
                        greenCount++;
                }
            }
            if (cnt == 0 || nonWhite == 0) return false;
            double avgDiff = (double)(sumG - sumR) / cnt;
            double gRatio = (double)greenCount / nonWhite;
            return (brightWhite >= 10 && avgDiff >= 12.0 && gRatio >= 0.25);
        }

        private ModalSearchResult WaitForModalButton(WindowInfo win, string buttonRegex, int maxWaitMs, CancellationToken ct)
        {
            int elapsed = 0;
            int interval = 350;
            int mXMin = (int)(win.Width * 0.22);
            int mXMax = (int)(win.Width * 0.82);
            int mYMin = (int)(win.Height * 0.40);
            int mYMax = (int)(win.Height * 0.92);
            int fullYMin = (int)(win.Height * 0.12);
            int yTol = (int)(win.Height * 0.06);
            List<string> lastTexts = new List<string>();
            List<string> lastFullNorms = new List<string>();

            while (elapsed <= maxWaitMs)
            {
                using (FrameData frame = CaptureAndOcr(win, ct))
                {
                    var insuf = frame.Lines.FirstOrDefault(l => Regex.IsMatch(l.Norm, "insuficiente"));
                    if (insuf != null)
                        throw new StopAutomationException(string.Format("Recursos insuficientes detectados ('{0}').", insuf.Text), false);

                    var modalArea = frame.Lines
                        .Where(l => l.Cx >= mXMin && l.Cx <= mXMax && l.Cy >= mYMin && l.Cy <= mYMax)
                        .ToList();
                    lastTexts = modalArea.Select(l => l.Text).ToList();

                    lastFullNorms = frame.Lines
                        .Where(l => l.Cx >= mXMin && l.Cx <= mXMax && l.Cy >= fullYMin && l.Cy <= mYMax)
                        .Select(l => l.Norm)
                        .ToList();

                    var cancelBtn = modalArea
                        .Where(l => Regex.IsMatch(l.Norm, "cancelar"))
                        .OrderByDescending(l => l.Cy)
                        .FirstOrDefault();

                    if (cancelBtn != null)
                    {
                        var confirmBtn = modalArea
                            .Where(l => Regex.IsMatch(l.Norm, buttonRegex)
                                && l.Cx > (cancelBtn.Cx + 40)
                                && Math.Abs(l.Cy - cancelBtn.Cy) <= yTol)
                            .OrderByDescending(l => l.Cx)
                            .FirstOrDefault();

                        if (confirmBtn != null)
                            return new ModalSearchResult
                            {
                                Button = confirmBtn,
                                CancelButton = cancelBtn,
                                DebugTexts = lastTexts,
                                FullModalNorms = lastFullNorms
                            };
                    }
                }

                if (elapsed >= maxWaitMs) break;
                WaitInterruptible(interval, win.Hwnd, ct);
                elapsed += interval;
            }

            return new ModalSearchResult { Button = null, CancelButton = null, DebugTexts = lastTexts, FullModalNorms = lastFullNorms };
        }

        private bool WaitModalClose(WindowInfo win, int maxWaitMs, CancellationToken ct)
        {
            int elapsed = 0;
            int interval = 300;
            int mXMin = (int)(win.Width * 0.22);
            int mXMax = (int)(win.Width * 0.82);
            int mYMin = (int)(win.Height * 0.40);
            int mYMax = (int)(win.Height * 0.92);

            while (elapsed <= maxWaitMs)
            {
                bool stillOpen;
                using (FrameData frame = CaptureAndOcr(win, ct))
                {
                    stillOpen = frame.Lines.Any(l =>
                        l.Cx >= mXMin && l.Cx <= mXMax &&
                        l.Cy >= mYMin && l.Cy <= mYMax &&
                        Regex.IsMatch(l.Norm, "cancelar"));
                }
                if (!stillOpen) return true;
                if (elapsed >= maxWaitMs) break;
                WaitInterruptible(interval, win.Hwnd, ct);
                elapsed += interval;
            }
            return false;
        }

        private static string GetRowPriceDigits(List<OcrLineInfo> lines, WindowInfo win, int buyBtnCy)
        {
            int priceXMin = (int)(win.Width * 0.82);
            int pLow = buyBtnCy - (int)(win.Height * 0.12);
            int pHigh = buyBtnCy - (int)(win.Height * 0.025);

            var priceLine = lines
                .Where(o => o.Cx >= priceXMin && o.Cy >= pLow && o.Cy <= pHigh)
                .OrderBy(o => Math.Abs((buyBtnCy - o.Cy) - (int)(win.Height * 0.072)))
                .FirstOrDefault();

            if (priceLine == null) return "";
            return Regex.Replace(priceLine.Norm, "[^0-9]", "");
        }

        private static bool VerifyModalMatchesTarget(List<string> fullModalNorms, string targetType)
        {
            if (fullModalNorms == null || fullModalNorms.Count == 0) return false;
            string joined = string.Join(" ", fullModalNorms);
            string digitsOnly = Regex.Replace(joined, "[^0-9]", " ");

            // Rejeita imediatamente se o popup indicar Equipamento ou Herói
            if (Regex.IsMatch(joined, "\\b(equipamento|heroi|grau bom|grau raro|grau heroico|grau epico|conj\\.)\\b"))
                return false;

            if (targetType == "Covenant")
            {
                bool hasPrice = Regex.IsMatch(digitsOnly, "\\b184000\\b") || joined.Contains("184,000") || joined.Contains("184.000");
                bool hasName = Regex.IsMatch(joined, "marca.?pagin.*alianc|pagin.*alianc|da alianca");
                return hasPrice || hasName;
            }
            else
            {
                bool hasPrice = Regex.IsMatch(digitsOnly, "\\b280000\\b") || joined.Contains("280,000") || joined.Contains("280.000");
                bool hasName = Regex.IsMatch(joined, "medalh.*m[i1l]st|medalhas? m[i1l]st[i1l]c");
                return hasPrice || hasName;
            }
        }

        private static TargetMatch FindTargetInFrame(FrameData frame, WindowInfo win, bool buyCovenant, bool buyMystic)
        {
            var lines = frame.Lines;
            // Todos os nomes reais da lista começam em X1 ~54% (693px em 1280);
            // exigir X1 >= 51% e Cx >= 55% elimina 100% os banners/toasts centralizados no topo!
            int nameX1Min = (int)(win.Width * 0.51);
            int nameCxMin = (int)(win.Width * 0.55);
            int nameXMax  = (int)(win.Width * 0.85);
            int priceXMin = (int)(win.Width * 0.82);
            int btnXMin   = (int)(win.Width * 0.82);
            int btnMinY   = (int)(win.Height * 0.16);
            int btnMaxY   = (int)(win.Height * 0.985);

            // 1) Detecção por NOME + CONFIRMAÇÃO OBRIGATÓRIA DO PREÇO EXATO NA MESMA LINHA (184,000 / 280,000)
            foreach (var ln in lines)
            {
                if (ln.X1 < nameX1Min || ln.Cx < nameCxMin || ln.Cx > nameXMax) continue;
                if (ln.Cy < (int)(win.Height * 0.13) || ln.Cy > (int)(win.Height * 0.96)) continue;

                string targetType = null;
                string expectedPrice = null;
                if (buyCovenant && (Regex.IsMatch(ln.Norm, "marca.?pagin.*alianc") || Regex.IsMatch(ln.Norm, "pagin.*alianc") || Regex.IsMatch(ln.Norm, "da alianca")))
                {
                    targetType = "Covenant";
                    expectedPrice = "184000";
                }
                else if (buyMystic && (Regex.IsMatch(ln.Norm, "medalh") || Regex.IsMatch(ln.Norm, "m[i1l]st[i1l]c")))
                {
                    targetType = "Mystic";
                    expectedPrice = "280000";
                }
                else
                    continue;

                int catLow = ln.Cy - (int)(win.Height * 0.08);
                int catHigh = ln.Cy + (int)(win.Height * 0.03);
                bool isGearOrHero = lines.Any(o =>
                    o.X1 >= nameX1Min && o.Cx <= nameXMax &&
                    o.Cy >= catLow && o.Cy <= catHigh &&
                    Regex.IsMatch(o.Norm, "^(equipamento|heroi|moeda)$"));
                if (isGearOrHero) continue;

                int yLow = ln.Cy - (int)(win.Height * 0.04);
                int yHigh = ln.Cy + (int)(win.Height * 0.11);

                var buyBtn = lines.FirstOrDefault(o =>
                    o.Cx >= btnXMin && o.Cy >= yLow && o.Cy <= yHigh &&
                    o.Cy >= btnMinY && o.Cy <= btnMaxY &&
                    Regex.IsMatch(o.Norm, "comprar"));

                if (buyBtn == null) continue;

                // CRÍTICO: valida que o preço acima DESTE botão Comprar é exatamente 184000 ou 280000!
                string rowPrice = GetRowPriceDigits(lines, win, buyBtn.Cy);
                if (rowPrice != expectedPrice) continue;

                bool soldMarker = lines.Any(o =>
                    o.Cx >= (btnXMin - 90) && o.Cy >= yLow && o.Cy <= yHigh &&
                    Regex.IsMatch(o.Norm, "esgotado|comprado|0/1"));

                if (!soldMarker && IsButtonAvailable(frame.Bitmap, buyBtn.Cx, buyBtn.Cy))
                {
                    return new TargetMatch
                    {
                        Type = targetType,
                        Name = ln.Text,
                        Via = "Nome+Preço",
                        BtnX = buyBtn.Cx,
                        BtnY = buyBtn.Cy
                    };
                }
            }

            // 2) Backup estrito por PREÇO EXCLUSIVO (184,000 / 280,000) + categoria não-Equipamento/Herói
            foreach (var ln in lines)
            {
                if (ln.Cx < priceXMin) continue;
                if (ln.Cy < (int)(win.Height * 0.11) || ln.Cy > (int)(win.Height * 0.92)) continue;

                string cleanPrice = Regex.Replace(ln.Norm, "[^0-9]", "");
                string targetType = null;
                string label = null;
                if (buyCovenant && cleanPrice == "184000")
                {
                    targetType = "Covenant";
                    label = "Marca-páginas da Aliança (184,000)";
                }
                else if (buyMystic && cleanPrice == "280000")
                {
                    targetType = "Mystic";
                    label = "Medalhas Místicas (280,000)";
                }
                else continue;

                int rowLow = ln.Cy - (int)(win.Height * 0.03);
                int rowHigh = ln.Cy + (int)(win.Height * 0.10);
                bool isGearOrHero = lines.Any(o =>
                    o.X1 >= nameX1Min && o.Cx <= nameXMax &&
                    o.Cy >= rowLow && o.Cy <= rowHigh &&
                    Regex.IsMatch(o.Norm, "^(equipamento|heroi|moeda)$"));
                if (isGearOrHero) continue;

                bool hasEvocacao = lines.Any(o =>
                    o.X1 >= nameX1Min && o.Cx <= nameXMax &&
                    o.Cy >= rowLow && o.Cy <= rowHigh &&
                    Regex.IsMatch(o.Norm, "evocac"));
                if (!hasEvocacao) continue;

                int btnLow = ln.Cy + (int)(win.Height * 0.025);
                int btnHigh = ln.Cy + (int)(win.Height * 0.13);

                var buyBtn = lines.FirstOrDefault(o =>
                    o.Cx >= btnXMin && o.Cy >= btnLow && o.Cy <= btnHigh &&
                    o.Cy >= btnMinY && o.Cy <= btnMaxY &&
                    Regex.IsMatch(o.Norm, "comprar"));

                bool soldMarker = lines.Any(o =>
                    o.Cx >= (btnXMin - 90) && o.Cy >= btnLow && o.Cy <= btnHigh &&
                    Regex.IsMatch(o.Norm, "esgotado|comprado|0/1"));

                if (buyBtn != null && !soldMarker && IsButtonAvailable(frame.Bitmap, buyBtn.Cx, buyBtn.Cy))
                {
                    return new TargetMatch
                    {
                        Type = targetType,
                        Name = label,
                        Via = "Evocação+Preço",
                        BtnX = buyBtn.Cx,
                        BtnY = buyBtn.Cy
                    };
                }
            }

            return null;
        }

        private void BuyVisibleTargets(WindowInfo win, bool buyCovenant, bool buyMystic, int goalRefreshes, bool unlimited, CancellationToken ct)
        {
            List<int> boughtYs = new List<int>();
            for (int guard = 0; guard < 4; guard++)
            {
                TargetMatch target;
                using (FrameData frame = CaptureAndOcr(win, ct))
                {
                    target = FindTargetInFrame(frame, win, buyCovenant, buyMystic);
                }

                if (target == null) break;
                if (boughtYs.Any(y => Math.Abs(y - target.BtnY) <= 25)) break;

                string tagColor = target.Type == "Covenant" ? "green" : "purple";
                _log(string.Format("Encontrado ({0}): {1} — clicando em ({2},{3})...", target.Via, target.Name, target.BtnX, target.BtnY), tagColor);
                ClickClient(win, target.BtnX, target.BtnY);
                WaitInterruptible(500, win.Hwnd, ct);

                ModalSearchResult res = WaitForModalButton(win, "(comprar|confirmar)", 1800, ct);
                if (res.Button == null)
                {
                    TargetMatch retryTarget;
                    using (FrameData retryFrame = CaptureAndOcr(win, ct))
                        retryTarget = FindTargetInFrame(retryFrame, win, buyCovenant, buyMystic);

                    if (retryTarget != null)
                    {
                        _log("Popup não abriu de primeira — tentando clicar mais 1 vez...", "warn");
                        ClickClient(win, retryTarget.BtnX, retryTarget.BtnY);
                        WaitInterruptible(550, win.Hwnd, ct);
                        res = WaitForModalButton(win, "(comprar|confirmar)", 2200, ct);
                    }
                }

                if (res.Button == null)
                {
                    string seen = string.Join(" | ", res.DebugTexts);
                    throw new StopAutomationException(
                        string.Format("Popup de compra não abriu em ({0},{1}) (OCR centro: '{2}').", target.BtnX, target.BtnY, seen), false);
                }

                // DUPLA CHECAGEM DE SEGURANÇA: valida o conteúdo do popup ANTES de confirmar a compra!
                if (!VerifyModalMatchesTarget(res.FullModalNorms, target.Type))
                {
                    _log("ALERTA: popup NÃO corresponde a Marca-páginas/Medalhas Místicas! Cancelando compra...", "warn");
                    if (res.CancelButton != null)
                    {
                        ClickClient(win, res.CancelButton.Cx, res.CancelButton.Cy);
                        WaitModalClose(win, 2000, ct);
                    }
                    boughtYs.Add(target.BtnY);
                    continue;
                }

                ClickClient(win, res.Button.Cx, res.Button.Cy);
                WaitInterruptible(600, win.Hwnd, ct);

                bool closed = WaitModalClose(win, 2500, ct);
                if (!closed)
                    throw new StopAutomationException("O popup de compra não fechou após confirmar. Encerrando com segurança.", false);

                // Aguarda a notificação flutuante de compra desaparecer antes de reescanear
                WaitInterruptible(1100, win.Hwnd, ct);
                boughtYs.Add(target.BtnY);

                if (target.Type == "Covenant")
                {
                    CovenantCount++;
                    _log("Marca-páginas da Aliança comprado! (+5)", "green");
                }
                else
                {
                    MysticCount++;
                    _log("Medalhas Místicas compradas! (+50)", "purple");
                }
                _onStats(Refreshes, goalRefreshes, CovenantCount, MysticCount, unlimited);
            }
        }

        private void ScrollShopDown(WindowInfo win, CancellationToken ct)
        {
            int x = win.X + (int)(win.Width * 0.65);
            int y1 = win.Y + (int)(win.Height * 0.80);
            int y2 = win.Y + (int)(win.Height * 0.18);
            if (!Win32.Drag(x, y1, x, y2, 16, ct))
            {
                CheckAbort(win.Hwnd, ct);
                throw new StopAutomationException("Falha ao arrastar a lista de itens (cursor/clique bloqueado).", true);
            }
            WaitInterruptible(650, win.Hwnd, ct);
        }

        private void ScrollShopUp(WindowInfo win, CancellationToken ct)
        {
            int x = win.X + (int)(win.Width * 0.65);
            int y1 = win.Y + (int)(win.Height * 0.20);
            int y2 = win.Y + (int)(win.Height * 0.80);
            if (!Win32.Drag(x, y1, x, y2, 16, ct))
            {
                CheckAbort(win.Hwnd, ct);
                throw new StopAutomationException("Falha ao arrastar a lista para cima (cursor/clique bloqueado).", true);
            }
            WaitInterruptible(650, win.Hwnd, ct);
        }

        private void RefreshShop(WindowInfo win, int goalRefreshes, bool unlimited, CancellationToken ct)
        {
            OcrLineInfo refreshBtn;
            string sigBefore;
            using (FrameData frame = CaptureAndOcr(win, ct))
            {
                sigBefore = GetItemListSignature(frame.Lines, win);
                refreshBtn = frame.Lines.FirstOrDefault(l =>
                    l.Cx <= (int)(win.Width * 0.35) &&
                    l.Cy >= (int)(win.Height * 0.82) &&
                    Regex.IsMatch(l.Norm, "renovar"));
            }

            if (refreshBtn == null)
                throw new StopAutomationException("Botão 'Renovar' não encontrado. Verifique se está na Loja Secreta.", false);

            ClickClient(win, refreshBtn.Cx, refreshBtn.Cy);
            WaitInterruptible(500, win.Hwnd, ct);

            ModalSearchResult res = WaitForModalButton(win, "confirmar", 1800, ct);
            if (res.Button == null)
            {
                _log("Popup de renovação não abriu de primeira — tentando mais 1 vez...", "warn");
                ClickClient(win, refreshBtn.Cx, refreshBtn.Cy);
                WaitInterruptible(550, win.Hwnd, ct);
                res = WaitForModalButton(win, "confirmar", 2200, ct);
            }
            if (res.Button == null)
            {
                string seen = string.Join(" | ", res.DebugTexts);
                throw new StopAutomationException(
                    string.Format("Popup de renovação não reconhecido (OCR centro: '{0}').", seen), false);
            }

            ClickClient(win, res.Button.Cx, res.Button.Cy);
            Refreshes++;
            _onStats(Refreshes, goalRefreshes, CovenantCount, MysticCount, unlimited);

            WaitInterruptible(850, win.Hwnd, ct);
            int waited = 0;
            while (waited < 2800)
            {
                bool stillModal;
                string newSig;
                using (FrameData chk = CaptureAndOcr(win, ct))
                {
                    stillModal = chk.Lines.Any(l =>
                        l.Cx >= (int)(win.Width * 0.22) && l.Cx <= (int)(win.Width * 0.82) &&
                        Regex.IsMatch(l.Norm, "confirmar|cancelar"));
                    newSig = GetItemListSignature(chk.Lines, win);
                }
                if (!stillModal && !string.IsNullOrWhiteSpace(newSig) && newSig != sigBefore)
                    break;
                WaitInterruptible(350, win.Hwnd, ct);
                waited += 350;
            }
            WaitInterruptible(420 + _rng.Next(0, 180), win.Hwnd, ct);
        }

        public void Run(int targetRefreshes, bool unlimited, bool buyCovenant, bool buyMystic, CancellationToken ct)
        {
            int goalRefreshes = unlimited ? 0 : (Refreshes + targetRefreshes);
            _onStats(Refreshes, goalRefreshes, CovenantCount, MysticCount, unlimited);

            _log("Iniciando em 2 segundos... Não mexa no mouse.", "cyan");
            for (int t = 0; t < 2000; t += 50)
            {
                if (ct.IsCancellationRequested || Win32.IsEscPressed())
                    throw new StopAutomationException("Cancelado antes de iniciar.", false);
                Thread.Sleep(50);
            }

            WindowInfo win = GetE7Window();
            FocusE7(win.Hwnd);
            win = GetE7Window();

            string sigBefore;
            using (FrameData initFrame = CaptureAndOcr(win, ct))
            {
                bool isSecretShop = initFrame.Lines.Any(l => Regex.IsMatch(l.Norm, "loja secreta"));
                if (!isSecretShop)
                    throw new StopAutomationException("A tela atual não parece ser a 'Loja Secreta'. Abra a Loja Secreta primeiro.", false);
                sigBefore = GetItemListSignature(initFrame.Lines, win);
                _log(string.Format("Loja Secreta detectada ({0}x{1}). Verificando rolagem...", win.Width, win.Height), "info");
            }

            BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);

            ScrollShopDown(win, ct);
            string sigAfter;
            using (FrameData afterFrame = CaptureAndOcr(win, ct))
                sigAfter = GetItemListSignature(afterFrame.Lines, win);

            if (string.IsNullOrWhiteSpace(sigAfter) || sigAfter == sigBefore)
            {
                ScrollShopUp(win, ct);
                string sigUp;
                using (FrameData upFrame = CaptureAndOcr(win, ct))
                    sigUp = GetItemListSignature(upFrame.Lines, win);

                if (string.IsNullOrWhiteSpace(sigUp) || sigUp == sigBefore)
                    throw new StopAutomationException(
                        "A lista não rolou nem para baixo nem para cima mesmo como Administrador. Possível bloqueio do STOVE Shield — encerrado sem novas tentativas.", true);

                _log("Lista já estava no fim; entrada validada! Verificando itens do topo...", "green");
                BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);
            }
            else
            {
                _log("Teste de rolagem OK! Verificando itens inferiores...", "green");
                BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);
            }

            int sessionDone = 0;
            while (unlimited || sessionDone < targetRefreshes)
            {
                sessionDone++;
                if (unlimited)
                    _log(string.Format("[#{0}] Renovando loja...", Refreshes + 1), "cyan");
                else
                    _log(string.Format("[{0}/{1}] Renovando loja...", sessionDone, targetRefreshes), "cyan");

                RefreshShop(win, goalRefreshes, unlimited, ct);
                BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);
                ScrollShopDown(win, ct);
                BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);
            }
        }
    }

    public class AppController
    {
        private Window _window;
        private TextBox _txtSkystones;
        private TextBlock _lblRefreshHint;
        private CheckBox _chkCovenant;
        private CheckBox _chkMystic;
        private CheckBox _chkUnlimited;
        private Button _btnStartStop;
        private Button _btnReset;
        private Button _btnPin;
        private TextBlock _lblStatus;
        private Ellipse _dotStatus;
        private Border _badgeStatus;
        private TextBlock _lblStatRefreshes;
        private TextBlock _lblStatSkystones;
        private TextBlock _lblStatCovenant;
        private TextBlock _lblStatCovenantUnits;
        private TextBlock _lblStatMystic;
        private TextBlock _lblStatMysticUnits;
        private ProgressBar _progressBar;
        private RichTextBox _rtbLog;

        private ShopBotEngine _engine;
        private CancellationTokenSource _cts;
        private bool _isRunning;
        private bool _isTopmost;

        private const string WindowXaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='Epic Seven — Loja Secreta'
        Width='500' Height='690'
        WindowStyle='None' AllowsTransparency='True' Background='Transparent'
        ResizeMode='CanMinimize' WindowStartupLocation='CenterScreen'
        FontFamily='Segoe UI'>
  <Window.Resources>
    <Style x:Key='PresetBtn' TargetType='Button'>
      <Setter Property='Background' Value='#1A2236'/>
      <Setter Property='Foreground' Value='#CBD5E1'/>
      <Setter Property='BorderBrush' Value='#2A3652'/>
      <Setter Property='BorderThickness' Value='1'/>
      <Setter Property='Padding' Value='10,5'/>
      <Setter Property='Margin' Value='0,0,6,0'/>
      <Setter Property='FontSize' Value='12'/>
      <Setter Property='FontWeight' Value='SemiBold'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Border x:Name='bd' Background='{TemplateBinding Background}'
                    BorderBrush='{TemplateBinding BorderBrush}'
                    BorderThickness='{TemplateBinding BorderThickness}'
                    CornerRadius='7' Padding='{TemplateBinding Padding}'>
              <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='bd' Property='Background' Value='#25324E'/>
                <Setter TargetName='bd' Property='BorderBrush' Value='#38BDF8'/>
                <Setter Property='Foreground' Value='#F8FAFC'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='TitleIconBtn' TargetType='Button'>
      <Setter Property='Background' Value='Transparent'/>
      <Setter Property='Foreground' Value='#94A3B8'/>
      <Setter Property='Width' Value='30'/>
      <Setter Property='Height' Value='30'/>
      <Setter Property='FontSize' Value='13'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Border x:Name='bd' Background='{TemplateBinding Background}' CornerRadius='7'>
              <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='bd' Property='Background' Value='#1E293B'/>
                <Setter Property='Foreground' Value='#F8FAFC'/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>
  </Window.Resources>

  <Border Background='#0B0F1A' BorderBrush='#1E293B' BorderThickness='1.2' CornerRadius='16' Margin='8'>
    <Border.Effect>
      <DropShadowEffect BlurRadius='18' ShadowDepth='4' Opacity='0.55' Color='#000000'/>
    </Border.Effect>

    <Grid Margin='18,14,18,16'>
      <Grid.RowDefinitions>
        <RowDefinition Height='Auto'/>
        <RowDefinition Height='Auto'/>
        <RowDefinition Height='Auto'/>
        <RowDefinition Height='Auto'/>
        <RowDefinition Height='*'/>
      </Grid.RowDefinitions>

      <!-- 1. TITLE BAR -->
      <Grid x:Name='TitleBar' Grid.Row='0' Margin='0,0,0,14' Background='Transparent'>
        <Grid.ColumnDefinitions>
          <ColumnDefinition Width='Auto'/>
          <ColumnDefinition Width='*'/>
          <ColumnDefinition Width='Auto'/>
        </Grid.ColumnDefinitions>

        <Border Grid.Column='0' Width='38' Height='38' CornerRadius='10' Margin='0,0,12,0'>
          <Border.Background>
            <LinearGradientBrush StartPoint='0,0' EndPoint='1,1'>
              <GradientStop Color='#38BDF8' Offset='0'/>
              <GradientStop Color='#2563EB' Offset='1'/>
            </LinearGradientBrush>
          </Border.Background>
          <Polygon Points='19,6 30,19 19,32 8,19' Fill='#E0F2FE' Stroke='#FFFFFF' StrokeThickness='1'/>
        </Border>

        <StackPanel Grid.Column='1' VerticalAlignment='Center'>
          <TextBlock Text='Epic Seven · Loja Secreta' Foreground='#F8FAFC' FontSize='16' FontWeight='Bold'/>
          <StackPanel Orientation='Horizontal' Margin='0,2,0,0'>
            <Border x:Name='BadgeStatus' Background='#132238' CornerRadius='9' Padding='7,2' HorizontalAlignment='Left'>
              <StackPanel Orientation='Horizontal'>
                <Ellipse x:Name='DotStatus' Width='7' Height='7' Fill='#38BDF8' Margin='0,0,6,0' VerticalAlignment='Center'/>
                <TextBlock x:Name='LblStatus' Text='Pronto' Foreground='#7DD3FC' FontSize='11' FontWeight='SemiBold'/>
              </StackPanel>
            </Border>
          </StackPanel>
        </StackPanel>

        <StackPanel Grid.Column='2' Orientation='Horizontal' VerticalAlignment='Top'>
          <Button x:Name='BtnPin' Content='📌' ToolTip='Fixar sempre no topo' Style='{StaticResource TitleIconBtn}' Margin='0,0,4,0'/>
          <Button x:Name='BtnMin' Content='─' ToolTip='Minimizar' Style='{StaticResource TitleIconBtn}' Margin='0,0,4,0'/>
          <Button x:Name='BtnClose' Content='✕' ToolTip='Fechar' Style='{StaticResource TitleIconBtn}'/>
        </StackPanel>
      </Grid>

      <!-- 2. KPI DASHBOARD -->
      <StackPanel Grid.Row='1' Margin='0,0,0,14'>
        <Grid>
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width='*'/>
            <ColumnDefinition Width='10'/>
            <ColumnDefinition Width='*'/>
          </Grid.ColumnDefinitions>
          <Grid.RowDefinitions>
            <RowDefinition Height='Auto'/>
            <RowDefinition Height='10'/>
            <RowDefinition Height='Auto'/>
          </Grid.RowDefinitions>

          <!-- Renovações -->
          <Border Grid.Row='0' Grid.Column='0' Background='#121826' BorderBrush='#1F2A40' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock Text='RENOVAÇÕES' Foreground='#64748B' FontSize='10' FontWeight='Bold'/>
              <TextBlock x:Name='LblStatRefreshes' Text='0' Foreground='#F8FAFC' FontSize='22' FontWeight='Bold' Margin='0,2,0,0'/>
            </StackPanel>
          </Border>

          <!-- Pedras Celestes -->
          <Border Grid.Row='0' Grid.Column='2' Background='#121826' BorderBrush='#1F2A40' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock Text='PEDRAS CELESTES' Foreground='#64748B' FontSize='10' FontWeight='Bold'/>
              <TextBlock x:Name='LblStatSkystones' Text='0' Foreground='#38BDF8' FontSize='22' FontWeight='Bold' Margin='0,2,0,0'/>
            </StackPanel>
          </Border>

          <!-- Marca-páginas -->
          <Border Grid.Row='2' Grid.Column='0' Background='#10201C' BorderBrush='#194036' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock Text='MARCA-PÁGINAS' Foreground='#6EE7B7' FontSize='10' FontWeight='Bold'/>
              <StackPanel Orientation='Horizontal' VerticalAlignment='Bottom' Margin='0,2,0,0'>
                <TextBlock x:Name='LblStatCovenant' Text='0' Foreground='#34D399' FontSize='22' FontWeight='Bold'/>
                <TextBlock x:Name='LblStatCovenantUnits' Text='  (0 un.)' Foreground='#6EE7B7' FontSize='12' VerticalAlignment='Bottom' Margin='0,0,0,3'/>
              </StackPanel>
            </StackPanel>
          </Border>

          <!-- Medalhas Místicas -->
          <Border Grid.Row='2' Grid.Column='2' Background='#1B1429' BorderBrush='#3B265E' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock Text='MEDALHAS MÍSTICAS' Foreground='#D8B4FE' FontSize='10' FontWeight='Bold'/>
              <StackPanel Orientation='Horizontal' VerticalAlignment='Bottom' Margin='0,2,0,0'>
                <TextBlock x:Name='LblStatMystic' Text='0' Foreground='#C084FC' FontSize='22' FontWeight='Bold'/>
                <TextBlock x:Name='LblStatMysticUnits' Text='  (0 un.)' Foreground='#D8B4FE' FontSize='12' VerticalAlignment='Bottom' Margin='0,0,0,3'/>
              </StackPanel>
            </StackPanel>
          </Border>
        </Grid>

        <ProgressBar x:Name='ProgressBar' Height='6' Margin='0,10,0,0' Minimum='0' Maximum='100' Value='0'
                     Background='#172033' Foreground='#38BDF8' BorderThickness='0'/>
      </StackPanel>

      <!-- 3. CONFIG CARD -->
      <Border Grid.Row='2' Background='#121826' BorderBrush='#1F2A40' BorderThickness='1' CornerRadius='12' Padding='14,12' Margin='0,0,0,14'>
        <StackPanel>
          <Grid Margin='0,0,0,8'>
            <Grid.ColumnDefinitions>
              <ColumnDefinition Width='*'/>
              <ColumnDefinition Width='Auto'/>
            </Grid.ColumnDefinitions>
            <TextBlock Grid.Column='0' Text='Limite de Pedras Celestes' Foreground='#E2E8F0' FontSize='13' FontWeight='SemiBold' VerticalAlignment='Center'/>
            <TextBlock Grid.Column='1' x:Name='LblRefreshHint' Text='= 100 renovações' Foreground='#38BDF8' FontSize='12' FontWeight='SemiBold' VerticalAlignment='Center'/>
          </Grid>

          <Grid Margin='0,0,0,10'>
            <Grid.ColumnDefinitions>
              <ColumnDefinition Width='115'/>
              <ColumnDefinition Width='12'/>
              <ColumnDefinition Width='*'/>
            </Grid.ColumnDefinitions>
            <Border Grid.Column='0' Background='#0B0F1A' BorderBrush='#2A3652' BorderThickness='1' CornerRadius='8' Padding='8,4'>
              <TextBox x:Name='TxtSkystones' Text='300' Background='Transparent' Foreground='#F8FAFC'
                       BorderThickness='0' FontSize='15' FontWeight='Bold' CaretBrush='#38BDF8' VerticalContentAlignment='Center'/>
            </Border>
            <CheckBox x:Name='ChkUnlimited' Grid.Column='2' Content='Modo contínuo (não parar até ESC)'
                      Foreground='#CBD5E1' FontSize='12' VerticalAlignment='Center' Cursor='Hand'/>
          </Grid>

          <StackPanel Orientation='Horizontal' Margin='0,0,0,12'>
            <Button x:Name='BtnP30' Content='30' Style='{StaticResource PresetBtn}'/>
            <Button x:Name='BtnP300' Content='300' Style='{StaticResource PresetBtn}'/>
            <Button x:Name='BtnP900' Content='900' Style='{StaticResource PresetBtn}'/>
            <Button x:Name='BtnP3000' Content='3000' Style='{StaticResource PresetBtn}'/>
            <Button x:Name='BtnPInf' Content='∞ Sem limite' Style='{StaticResource PresetBtn}'/>
          </StackPanel>

          <Border Height='1' Background='#1F2A40' Margin='0,0,0,10'/>

          <TextBlock Text='Itens para comprar automaticamente' Foreground='#94A3B8' FontSize='11' FontWeight='SemiBold' Margin='0,0,0,8'/>
          <Grid>
            <Grid.ColumnDefinitions>
              <ColumnDefinition Width='*'/>
              <ColumnDefinition Width='*'/>
            </Grid.ColumnDefinitions>
            <CheckBox x:Name='ChkCovenant' Grid.Column='0' IsChecked='True' Foreground='#A7F3D0' FontSize='12' FontWeight='SemiBold' Cursor='Hand'>
              <TextBlock Text='Marca-páginas (184k)'/>
            </CheckBox>
            <CheckBox x:Name='ChkMystic' Grid.Column='1' IsChecked='True' Foreground='#E9D5FF' FontSize='12' FontWeight='SemiBold' Cursor='Hand'>
              <TextBlock Text='Medalhas Místicas (280k)'/>
            </CheckBox>
          </Grid>
        </StackPanel>
      </Border>

      <!-- 4. ACTION BUTTONS -->
      <Grid Grid.Row='3' Margin='0,0,0,14'>
        <Grid.ColumnDefinitions>
          <ColumnDefinition Width='*'/>
          <ColumnDefinition Width='10'/>
          <ColumnDefinition Width='Auto'/>
        </Grid.ColumnDefinitions>

        <Button x:Name='BtnStartStop' Grid.Column='0' Height='44' Content='▶  Iniciar Automação'
                Foreground='#FFFFFF' FontSize='14' FontWeight='Bold' Cursor='Hand'>
          <Button.Template>
            <ControlTemplate TargetType='Button'>
              <Border x:Name='bd' CornerRadius='11' Background='{TemplateBinding Background}'>
                <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
              </Border>
              <ControlTemplate.Triggers>
                <Trigger Property='IsMouseOver' Value='True'>
                  <Setter TargetName='bd' Property='Opacity' Value='0.92'/>
                </Trigger>
              </ControlTemplate.Triggers>
            </ControlTemplate>
          </Button.Template>
          <Button.Background>
            <LinearGradientBrush StartPoint='0,0' EndPoint='1,0'>
              <GradientStop Color='#0EA5E9' Offset='0'/>
              <GradientStop Color='#2563EB' Offset='1'/>
            </LinearGradientBrush>
          </Button.Background>
        </Button>

        <Button x:Name='BtnReset' Grid.Column='2' Height='44' Padding='16,0' Content='↺ Zerar'
                Background='#172033' Foreground='#CBD5E1' BorderBrush='#2A3652' BorderThickness='1'
                FontSize='13' FontWeight='SemiBold' Cursor='Hand'>
          <Button.Template>
            <ControlTemplate TargetType='Button'>
              <Border x:Name='bd' CornerRadius='11' Background='{TemplateBinding Background}'
                      BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'
                      Padding='{TemplateBinding Padding}'>
                <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
              </Border>
              <ControlTemplate.Triggers>
                <Trigger Property='IsMouseOver' Value='True'>
                  <Setter TargetName='bd' Property='Background' Value='#22304A'/>
                </Trigger>
              </ControlTemplate.Triggers>
            </ControlTemplate>
          </Button.Template>
        </Button>
      </Grid>

      <!-- 5. ACTIVITY LOG -->
      <Border Grid.Row='4' Background='#0E1422' BorderBrush='#1F2A40' BorderThickness='1' CornerRadius='12' Padding='12,10'>
        <Grid>
          <Grid.RowDefinitions>
            <RowDefinition Height='Auto'/>
            <RowDefinition Height='*'/>
          </Grid.RowDefinitions>
          <Grid Grid.Row='0' Margin='0,0,0,6'>
            <TextBlock Text='REGISTRO DE ATIVIDADE' Foreground='#64748B' FontSize='10' FontWeight='Bold' HorizontalAlignment='Left'/>
            <TextBlock Text='Parar: ESC ou clicar fora do jogo' Foreground='#475569' FontSize='10' HorizontalAlignment='Right'/>
          </Grid>
          <RichTextBox x:Name='RtbLog' Grid.Row='1' Background='Transparent' BorderThickness='0'
                       IsReadOnly='True' VerticalScrollBarVisibility='Auto'
                       FontFamily='Consolas' FontSize='11.5' Foreground='#CBD5E1'/>
        </Grid>
      </Border>
    </Grid>
  </Border>
</Window>
";

        public Window BuildWindow()
        {
            _window = (Window)XamlReader.Parse(WindowXaml);

            Grid titleBar = (Grid)_window.FindName("TitleBar");
            titleBar.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ButtonState == MouseButtonState.Pressed)
                    _window.DragMove();
            };

            _txtSkystones = (TextBox)_window.FindName("TxtSkystones");
            _lblRefreshHint = (TextBlock)_window.FindName("LblRefreshHint");
            _chkCovenant = (CheckBox)_window.FindName("ChkCovenant");
            _chkMystic = (CheckBox)_window.FindName("ChkMystic");
            _chkUnlimited = (CheckBox)_window.FindName("ChkUnlimited");
            _btnStartStop = (Button)_window.FindName("BtnStartStop");
            _btnReset = (Button)_window.FindName("BtnReset");
            _btnPin = (Button)_window.FindName("BtnPin");
            _lblStatus = (TextBlock)_window.FindName("LblStatus");
            _dotStatus = (Ellipse)_window.FindName("DotStatus");
            _badgeStatus = (Border)_window.FindName("BadgeStatus");
            _lblStatRefreshes = (TextBlock)_window.FindName("LblStatRefreshes");
            _lblStatSkystones = (TextBlock)_window.FindName("LblStatSkystones");
            _lblStatCovenant = (TextBlock)_window.FindName("LblStatCovenant");
            _lblStatCovenantUnits = (TextBlock)_window.FindName("LblStatCovenantUnits");
            _lblStatMystic = (TextBlock)_window.FindName("LblStatMystic");
            _lblStatMysticUnits = (TextBlock)_window.FindName("LblStatMysticUnits");
            _progressBar = (ProgressBar)_window.FindName("ProgressBar");
            _rtbLog = (RichTextBox)_window.FindName("RtbLog");
            _rtbLog.Document.PagePadding = new Thickness(0, 2, 0, 0);

            Button btnMin = (Button)_window.FindName("BtnMin");
            Button btnClose = (Button)_window.FindName("BtnClose");
            btnMin.Click += (s, e) => _window.WindowState = WindowState.Minimized;
            btnClose.Click += (s, e) =>
            {
                if (_cts != null) _cts.Cancel();
                _window.Close();
            };

            _btnPin.Click += (s, e) =>
            {
                _isTopmost = !_isTopmost;
                _window.Topmost = _isTopmost;
                _btnPin.Foreground = _isTopmost ? BrushFromHex("#38BDF8") : BrushFromHex("#94A3B8");
            };

            ((Button)_window.FindName("BtnP30")).Click += (s, e) => SetPreset(30, false);
            ((Button)_window.FindName("BtnP300")).Click += (s, e) => SetPreset(300, false);
            ((Button)_window.FindName("BtnP900")).Click += (s, e) => SetPreset(900, false);
            ((Button)_window.FindName("BtnP3000")).Click += (s, e) => SetPreset(3000, false);
            ((Button)_window.FindName("BtnPInf")).Click += (s, e) => SetPreset(0, true);

            _txtSkystones.TextChanged += (s, e) => UpdateRefreshHint();
            _chkUnlimited.Checked += (s, e) => { _txtSkystones.IsEnabled = false; UpdateRefreshHint(); };
            _chkUnlimited.Unchecked += (s, e) => { _txtSkystones.IsEnabled = true; UpdateRefreshHint(); };

            _btnStartStop.Click += OnStartStopClicked;
            _btnReset.Click += (s, e) =>
            {
                if (_isRunning) return;
                if (_engine != null) _engine.ResetStats();
                UpdateStatsUI(0, 0, 0, 0, false);
                _rtbLog.Document.Blocks.Clear();
                AppendLog("Contadores zerados.", "info");
            };

            _engine = new ShopBotEngine(AppendLog, UpdateStatsUI);
            UpdateRefreshHint();
            AppendLog("Pronto! Deixe o Epic Seven aberto na Loja Secreta e clique em Iniciar.", "info");

            return _window;
        }

        private static SolidColorBrush BrushFromHex(string hex)
        {
            return (SolidColorBrush)(new BrushConverter().ConvertFrom(hex));
        }

        private void SetPreset(int skystones, bool unlimited)
        {
            if (_isRunning) return;
            _chkUnlimited.IsChecked = unlimited;
            if (!unlimited)
                _txtSkystones.Text = skystones.ToString();
            UpdateRefreshHint();
        }

        private void UpdateRefreshHint()
        {
            if (_chkUnlimited.IsChecked == true)
            {
                _lblRefreshHint.Text = "Sem limite (pare com ESC)";
                return;
            }
            int val;
            if (int.TryParse(_txtSkystones.Text.Trim(), out val) && val >= 3)
            {
                int refs = val / 3;
                _lblRefreshHint.Text = string.Format("= {0} renovações ({1} pedras)", refs, refs * 3);
            }
            else
            {
                _lblRefreshHint.Text = "Mínimo: 3 pedras";
            }
        }

        private void SetStatus(string text, string dotHex, string bgHex, string textHex)
        {
            _window.Dispatcher.Invoke(() =>
            {
                _lblStatus.Text = text;
                _dotStatus.Fill = BrushFromHex(dotHex);
                _badgeStatus.Background = BrushFromHex(bgHex);
                _lblStatus.Foreground = BrushFromHex(textHex);
            });
        }

        private void SetRunningState(bool running)
        {
            _isRunning = running;
            _window.Dispatcher.Invoke(() =>
            {
                _txtSkystones.IsEnabled = !running && (_chkUnlimited.IsChecked != true);
                _chkUnlimited.IsEnabled = !running;
                _chkCovenant.IsEnabled = !running;
                _chkMystic.IsEnabled = !running;
                _btnReset.IsEnabled = !running;

                if (running)
                {
                    _btnStartStop.Content = "■  Parar Automação (ESC)";
                    var g = new LinearGradientBrush();
                    g.StartPoint = new System.Windows.Point(0, 0);
                    g.EndPoint = new System.Windows.Point(1, 0);
                    g.GradientStops.Add(new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#EF4444"), 0));
                    g.GradientStops.Add(new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#DC2626"), 1));
                    _btnStartStop.Background = g;
                }
                else
                {
                    _btnStartStop.Content = "▶  Iniciar Automação";
                    var g = new LinearGradientBrush();
                    g.StartPoint = new System.Windows.Point(0, 0);
                    g.EndPoint = new System.Windows.Point(1, 0);
                    g.GradientStops.Add(new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#0EA5E9"), 0));
                    g.GradientStops.Add(new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2563EB"), 1));
                    _btnStartStop.Background = g;
                    _progressBar.IsIndeterminate = false;
                }
            });
        }

        private void UpdateStatsUI(int refreshes, int targetRefreshes, int covenant, int mystic, bool unlimited)
        {
            _window.Dispatcher.Invoke(() =>
            {
                _lblStatRefreshes.Text = unlimited || targetRefreshes <= 0
                    ? refreshes.ToString()
                    : string.Format("{0} / {1}", refreshes, targetRefreshes);
                _lblStatSkystones.Text = (refreshes * 3).ToString("N0", CultureInfo.GetCultureInfo("pt-BR"));
                _lblStatCovenant.Text = covenant.ToString();
                _lblStatCovenantUnits.Text = string.Format("  ({0} un.)", covenant * 5);
                _lblStatMystic.Text = mystic.ToString();
                _lblStatMysticUnits.Text = string.Format("  ({0} un.)", mystic * 50);

                if (unlimited && _isRunning)
                {
                    _progressBar.IsIndeterminate = true;
                }
                else if (targetRefreshes > 0)
                {
                    _progressBar.IsIndeterminate = false;
                    _progressBar.Value = Math.Min(100.0, (double)refreshes * 100.0 / targetRefreshes);
                }
                else
                {
                    _progressBar.IsIndeterminate = false;
                    _progressBar.Value = 0;
                }
            });
        }

        private void AppendLog(string message, string kind)
        {
            _window.Dispatcher.Invoke(() =>
            {
                string colorHex = "#CBD5E1";
                if (kind == "cyan") colorHex = "#38BDF8";
                else if (kind == "green") colorHex = "#34D399";
                else if (kind == "purple") colorHex = "#C084FC";
                else if (kind == "warn") colorHex = "#FBBF24";
                else if (kind == "error") colorHex = "#F87171";

                Paragraph p = new Paragraph { Margin = new Thickness(0, 1, 0, 2), LineHeight = 16 };
                Run ts = new Run(DateTime.Now.ToString("[HH:mm:ss] ")) { Foreground = BrushFromHex("#475569") };
                Run body = new Run(message) { Foreground = BrushFromHex(colorHex) };
                p.Inlines.Add(ts);
                p.Inlines.Add(body);
                _rtbLog.Document.Blocks.Add(p);

                while (_rtbLog.Document.Blocks.Count > 250)
                    _rtbLog.Document.Blocks.Remove(_rtbLog.Document.Blocks.FirstBlock);

                _rtbLog.ScrollToEnd();
            });
        }

        private async void OnStartStopClicked(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                if (_cts != null) _cts.Cancel();
                AppendLog("Solicitação de parada enviada...", "warn");
                return;
            }

            bool buyCov = _chkCovenant.IsChecked == true;
            bool buyMys = _chkMystic.IsChecked == true;
            if (!buyCov && !buyMys)
            {
                AppendLog("Selecione pelo menos um item alvo (Marca-páginas ou Medalhas Místicas).", "warn");
                return;
            }

            bool unlimited = _chkUnlimited.IsChecked == true;
            int targetRefreshes = 0;
            if (!unlimited)
            {
                int skystones;
                if (!int.TryParse(_txtSkystones.Text.Trim(), out skystones) || skystones < 3)
                {
                    AppendLog("Informe um valor válido de Pedras Celestes (mínimo 3) ou marque o modo contínuo.", "warn");
                    return;
                }
                targetRefreshes = skystones / 3;
            }

            _cts = new CancellationTokenSource();
            SetRunningState(true);
            SetStatus("Rodando", "#34D399", "#102820", "#6EE7B7");
            UpdateStatsUI(_engine.Refreshes, targetRefreshes, _engine.CovenantCount, _engine.MysticCount, unlimited);

            try
            {
                await Task.Run(() => _engine.Run(targetRefreshes, unlimited, buyCov, buyMys, _cts.Token));
                SetStatus("Concluído", "#34D399", "#102820", "#6EE7B7");
                AppendLog("Limite atingido! Automação concluída com sucesso.", "green");
            }
            catch (StopAutomationException ex)
            {
                if (ex.PossibleShieldBlock)
                {
                    SetStatus("Bloqueado", "#F87171", "#2D1215", "#FCA5A5");
                    AppendLog("[PROTEÇÃO STOVE SHIELD] " + ex.Message, "error");
                }
                else
                {
                    SetStatus("Parado", "#FBBF24", "#2B2110", "#FDE68A");
                    AppendLog("Parado: " + ex.Message, "warn");
                }
            }
            catch (Exception ex)
            {
                SetStatus("Erro", "#F87171", "#2D1215", "#FCA5A5");
                AppendLog("Erro inesperado: " + ex.Message, "error");
            }
            finally
            {
                SetRunningState(false);
                if (_cts != null) { _cts.Dispose(); _cts = null; }
            }
        }
    }

    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            Win32.SetProcessDPIAware();

            bool isAdmin = new WindowsPrincipal(WindowsIdentity.GetCurrent())
                .IsInRole(WindowsBuiltInRole.Administrator);
            if (!isAdmin)
            {
                MessageBox.Show(
                    "Este aplicativo precisa ser executado como Administrador para interagir com a janela do Epic Seven.",
                    "Epic Seven · Loja Secreta",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Application app = new Application();
            AppController ctrl = new AppController();
            Window win = ctrl.BuildWindow();
            app.Run(win);
        }
    }
}
