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
    public class GameProfile
    {
        public string Code;
        public string OcrLangTag;
        public string ShopTitleRegex;
        public string BuyBtnRegex;
        public string RefreshBtnRegex;
        public string CancelBtnRegex;
        public string ConfirmRefreshRegex;
        public string ConfirmBuyRegex;
        public string InsufficientRegex;
        public string SoldMarkerRegex;
        public string CovenantNameRegex;
        public string MysticNameRegex;
        public string GearOrHeroCatRegex;
        public string SummonCatRegex;
        public string ModalRejectGearRegex;
        public string ModalCovenantRegex;
        public string ModalMysticRegex;
        public string[] SkipSignatureWords;

        public static readonly GameProfile PtBr = new GameProfile
        {
            Code = "PT-BR",
            OcrLangTag = "pt-BR",
            ShopTitleRegex = "loja secreta",
            BuyBtnRegex = "comprar",
            RefreshBtnRegex = "renovar",
            CancelBtnRegex = "cancelar",
            ConfirmRefreshRegex = "confirmar",
            ConfirmBuyRegex = "(comprar|confirmar)",
            InsufficientRegex = "insuficiente",
            SoldMarkerRegex = "esgotado|comprado|0/1",
            CovenantNameRegex = "(marca.?pagin.*alianc|pagin.*alianc|da alianca)",
            MysticNameRegex = "medalh.*m[i1l]st",
            GearOrHeroCatRegex = "(equipamento|heroi|moeda)",
            SummonCatRegex = "^evoc",
            ModalRejectGearRegex = "\\b(equipamento|heroi|grau|conj\\.|velocidade|ataque|defesa|vida|critico|eficacia|resistencia|nivel|nv\\.)\\b",
            ModalCovenantRegex = "(marca.?pagin|pagin).*alianc|da alianca",
            ModalMysticRegex = "medalh.*m[i1l]st|medalhas? m[i1l]st",
            SkipSignatureWords = new[] { "equipamento", "heroi", "apenas 1 disponivel", "consumivel", "moeda", "item", "evocacao" }
        };

        public static readonly GameProfile EnUs = new GameProfile
        {
            Code = "EN-US",
            OcrLangTag = "en-US",
            ShopTitleRegex = "secret shop",
            BuyBtnRegex = "\\bbuy\\b",
            RefreshBtnRegex = "refresh",
            CancelBtnRegex = "cancel",
            ConfirmRefreshRegex = "confirm",
            ConfirmBuyRegex = "(\\bbuy\\b|confirm)",
            InsufficientRegex = "(insufficient|not enough)",
            SoldMarkerRegex = "sold|purchased|0/1",
            CovenantNameRegex = "(covenant.*book|book.*covenant)",
            MysticNameRegex = "(mystic.*medal|medal.*mystic)",
            GearOrHeroCatRegex = "(equipment|hero|currency)",
            SummonCatRegex = "^summon",
            ModalRejectGearRegex = "\\b(equipment|hero|good|rare|heroic|epic|set|speed|attack|defense|health|crit|effectiveness|resistance|level|lv\\.)\\b",
            ModalCovenantRegex = "(covenant.*book|book.*covenant|covenant summon)",
            ModalMysticRegex = "(mystic.*medal|medal.*mystic|mystic summon)",
            SkipSignatureWords = new[] { "equipment", "hero", "only 1 available", "consumable", "currency", "item", "summon" }
        };
    }

    public class UiStrings
    {
        public bool IsEn;
        public string WindowTitle;
        public string HeaderTitle;
        public string PinTooltip;
        public string MinTooltip;
        public string CloseTooltip;
        public string StatusReady;
        public string StatusRunning;
        public string StatusStopped;
        public string StatusCompleted;
        public string StatusBlocked;
        public string StatusError;
        public string StatRefreshes;
        public string StatSkystones;
        public string StatCovenant;
        public string StatMystic;
        public string UnitSuffix;
        public string LimitTitle;
        public string ContinuousCheck;
        public string PresetUnlimited;
        public string TargetsHeader;
        public string TargetCovenant;
        public string TargetMystic;
        public string BtnStart;
        public string BtnStop;
        public string BtnReset;
        public string LogHeader;
        public string LogStopHint;
        public string HintUnlimited;
        public string HintMinSkystones;
        public string HintRefreshesFmt;
        public string LogWelcome;
        public string LogResetDone;
        public string LogStopRequested;
        public string LogSelectTarget;
        public string LogInvalidSkystones;
        public string LogCompleted;
        public string LogShieldPrefix;
        public string LogStoppedPrefix;
        public string LogErrorPrefix;
        public string AdminMsg;

        public static readonly UiStrings Pt = new UiStrings
        {
            IsEn = false,
            WindowTitle = "Epic Seven · Loja Secreta",
            HeaderTitle = "Epic Seven · Loja Secreta",
            PinTooltip = "Fixar sempre no topo",
            MinTooltip = "Minimizar",
            CloseTooltip = "Fechar",
            StatusReady = "Pronto",
            StatusRunning = "Rodando",
            StatusStopped = "Parado",
            StatusCompleted = "Concluído",
            StatusBlocked = "Bloqueado",
            StatusError = "Erro",
            StatRefreshes = "RENOVAÇÕES",
            StatSkystones = "PEDRAS CELESTES",
            StatCovenant = "MARCA-PÁGINAS",
            StatMystic = "MEDALHAS MÍSTICAS",
            UnitSuffix = "un.",
            LimitTitle = "Limite de Pedras Celestes",
            ContinuousCheck = "Modo contínuo (não parar até ESC)",
            PresetUnlimited = "∞ Sem limite",
            TargetsHeader = "Itens para comprar automaticamente",
            TargetCovenant = "Marca-páginas (184k)",
            TargetMystic = "Medalhas Místicas (280k)",
            BtnStart = "▶  Iniciar Automação",
            BtnStop = "■  Parar Automação (ESC)",
            BtnReset = "↺ Zerar",
            LogHeader = "REGISTRO DE ATIVIDADE",
            LogStopHint = "Parar: ESC ou clicar fora do jogo",
            HintUnlimited = "Sem limite (pare com ESC)",
            HintMinSkystones = "Mínimo: 3 pedras",
            HintRefreshesFmt = "= {0} renovações ({1} pedras)",
            LogWelcome = "Pronto! Deixe o Epic Seven aberto na Loja Secreta (PT-BR ou EN) e clique em Iniciar.",
            LogResetDone = "Contadores zerados.",
            LogStopRequested = "Solicitação de parada enviada...",
            LogSelectTarget = "Selecione pelo menos um item alvo (Marca-páginas ou Medalhas Místicas).",
            LogInvalidSkystones = "Informe um valor válido de Pedras Celestes (mínimo 3) ou marque o modo contínuo.",
            LogCompleted = "Limite atingido! Automação concluída com sucesso.",
            LogShieldPrefix = "[PROTEÇÃO STOVE SHIELD] ",
            LogStoppedPrefix = "Parado: ",
            LogErrorPrefix = "Erro inesperado: ",
            AdminMsg = "Este aplicativo precisa ser executado como Administrador para interagir com a janela do Epic Seven."
        };

        public static readonly UiStrings En = new UiStrings
        {
            IsEn = true,
            WindowTitle = "Epic Seven · Secret Shop",
            HeaderTitle = "Epic Seven · Secret Shop",
            PinTooltip = "Always on top",
            MinTooltip = "Minimize",
            CloseTooltip = "Close",
            StatusReady = "Ready",
            StatusRunning = "Running",
            StatusStopped = "Stopped",
            StatusCompleted = "Completed",
            StatusBlocked = "Blocked",
            StatusError = "Error",
            StatRefreshes = "REFRESHES",
            StatSkystones = "SKYSTONES",
            StatCovenant = "COVENANTS",
            StatMystic = "MYSTIC MEDALS",
            UnitSuffix = "pcs",
            LimitTitle = "Skystone Limit",
            ContinuousCheck = "Continuous mode (run until ESC)",
            PresetUnlimited = "∞ Unlimited",
            TargetsHeader = "Items to buy automatically",
            TargetCovenant = "Covenant Bookmarks (184k)",
            TargetMystic = "Mystic Medals (280k)",
            BtnStart = "▶  Start Automation",
            BtnStop = "■  Stop Automation (ESC)",
            BtnReset = "↺ Reset",
            LogHeader = "ACTIVITY LOG",
            LogStopHint = "Stop: hold ESC or click outside game",
            HintUnlimited = "Unlimited (stop with ESC)",
            HintMinSkystones = "Minimum: 3 skystones",
            HintRefreshesFmt = "= {0} refreshes ({1} skystones)",
            LogWelcome = "Ready! Keep Epic Seven open on the Secret Shop (EN or PT-BR) and click Start.",
            LogResetDone = "Counters reset.",
            LogStopRequested = "Stop requested...",
            LogSelectTarget = "Select at least one target item (Covenant Bookmarks or Mystic Medals).",
            LogInvalidSkystones = "Enter a valid Skystone limit (minimum 3) or enable continuous mode.",
            LogCompleted = "Limit reached! Automation completed successfully.",
            LogShieldPrefix = "[STOVE SHIELD GUARD] ",
            LogStoppedPrefix = "Stopped: ",
            LogErrorPrefix = "Unexpected error: ",
            AdminMsg = "This application must be run as Administrator to interact with the Epic Seven window."
        };
    }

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
        private readonly OcrEngine _ocrPt;
        private readonly OcrEngine _ocrEn;
        private readonly OcrEngine _ocrDefault;
        private OcrEngine _activeOcr;
        private GameProfile _profile = GameProfile.PtBr;

        private readonly Random _rng = new Random();
        private readonly Action<string, string> _log;
        private readonly Action<int, int, int, int, bool> _onStats;
        private readonly Func<bool> _isUiEnglish;

        public int Refreshes { get; private set; }
        public int CovenantCount { get; private set; }
        public int MysticCount { get; private set; }

        public ShopBotEngine(Action<string, string> logCallback, Action<int, int, int, int, bool> statsCallback, Func<bool> isUiEnglish)
        {
            _log = logCallback;
            _onStats = statsCallback;
            _isUiEnglish = isUiEnglish;

            _ocrPt = TryCreateOcr("pt-BR");
            _ocrEn = TryCreateOcr("en-US");
            _ocrDefault = OcrEngine.TryCreateFromUserProfileLanguages();
            _activeOcr = _ocrEn ?? _ocrPt ?? _ocrDefault;

            if (_activeOcr == null)
                throw new InvalidOperationException("No Windows OCR language pack found (install English or Portuguese in Windows Settings).");
        }

        private static OcrEngine TryCreateOcr(string tag)
        {
            try { return OcrEngine.TryCreateFromLanguage(new Language(tag)); }
            catch { return null; }
        }

        private string T(string pt, string en)
        {
            return (_isUiEnglish != null && _isUiEnglish()) ? en : pt;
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
                throw new StopAutomationException(T("Interrompido pelo usuário.", "Stopped by user."), false);
            if (Win32.IsEscPressed())
                throw new StopAutomationException(T("Tecla ESC pressionada pelo usuário.", "ESC key pressed by user."), false);
            if (hwnd != IntPtr.Zero && Win32.GetForegroundWindow() != hwnd)
                throw new StopAutomationException(T("A janela do Epic Seven perdeu o foco.", "Epic Seven window lost focus."), false);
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
                throw new StopAutomationException(
                    T("Janela do Epic Seven não encontrada. Abra o jogo na Loja Secreta.",
                      "Epic Seven window not found. Open the game on the Secret Shop screen."), false);

            IntPtr hwnd = proc.MainWindowHandle;
            Win32.RECT cRect;
            Win32.POINT pt = new Win32.POINT();
            Win32.GetClientRect(hwnd, out cRect);
            Win32.ClientToScreen(hwnd, ref pt);
            int cw = cRect.Right - cRect.Left;
            int ch = cRect.Bottom - cRect.Top;
            if (cw < 640 || ch < 360)
                throw new StopAutomationException(
                    string.Format(T("Janela do Epic Seven minimizada ou inválida ({0}x{1}).",
                                    "Epic Seven window is minimized or invalid ({0}x{1})."), cw, ch), false);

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
                throw new StopAutomationException(
                    T("Não foi possível colocar o Epic Seven em primeiro plano.",
                      "Could not bring Epic Seven to the foreground."), false);
        }

        private static TRes WaitWinRt<TRes>(IAsyncOperation<TRes> op)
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
            return CaptureAndOcrWithEngine(win, _activeOcr, ct);
        }

        private FrameData CaptureAndOcrWithEngine(WindowInfo win, OcrEngine engine, CancellationToken ct)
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
                        OcrResult ocrResult = WaitWinRt(engine.RecognizeAsync(softBmp));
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

        private static string GetItemListSignature(List<OcrLineInfo> lines, WindowInfo win, GameProfile profile)
        {
            int xMin = (int)(win.Width * 0.50);
            int xMax = (int)(win.Width * 0.84);
            int yMin = (int)(win.Height * 0.11);
            int yMax = (int)(win.Height * 0.98);

            var names = lines
                .Where(l => l.Cx >= xMin && l.Cx <= xMax && l.Cy >= yMin && l.Cy <= yMax && !profile.SkipSignatureWords.Contains(l.Norm))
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
                    string.Format(T("SetCursorPos/SendInput falhou ou foi bloqueado ao clicar em ({0},{1}).",
                                    "SetCursorPos/SendInput failed or was blocked while clicking ({0},{1})."), cx, cy), true);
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
                    var insuf = frame.Lines.FirstOrDefault(l => Regex.IsMatch(l.Norm, _profile.InsufficientRegex));
                    if (insuf != null)
                        throw new StopAutomationException(
                            string.Format(T("Recursos insuficientes detectados ('{0}').",
                                            "Insufficient resources detected ('{0}')."), insuf.Text), false);

                    var modalArea = frame.Lines
                        .Where(l => l.Cx >= mXMin && l.Cx <= mXMax && l.Cy >= mYMin && l.Cy <= mYMax)
                        .ToList();
                    lastTexts = modalArea.Select(l => l.Text).ToList();

                    lastFullNorms = frame.Lines
                        .Where(l => l.Cx >= mXMin && l.Cx <= mXMax && l.Cy >= fullYMin && l.Cy <= mYMax)
                        .Select(l => l.Norm)
                        .ToList();

                    var cancelBtn = modalArea
                        .Where(l => Regex.IsMatch(l.Norm, _profile.CancelBtnRegex))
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
                        Regex.IsMatch(l.Norm, _profile.CancelBtnRegex));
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

        private static bool VerifyModalMatchesTarget(List<string> fullModalNorms, string targetType, GameProfile profile)
        {
            if (fullModalNorms == null || fullModalNorms.Count == 0) return false;
            string joined = string.Join(" ", fullModalNorms);

            if (Regex.IsMatch(joined, profile.ModalRejectGearRegex))
                return false;

            if (targetType == "Covenant")
                return Regex.IsMatch(joined, profile.ModalCovenantRegex);
            else
                return Regex.IsMatch(joined, profile.ModalMysticRegex);
        }

        private static TargetMatch FindTargetInFrame(FrameData frame, WindowInfo win, bool buyCovenant, bool buyMystic, GameProfile profile)
        {
            var lines = frame.Lines;
            int nameX1Min = (int)(win.Width * 0.51);
            int nameCxMin = (int)(win.Width * 0.55);
            int nameXMax  = (int)(win.Width * 0.85);
            int priceXMin = (int)(win.Width * 0.82);
            int btnXMin   = (int)(win.Width * 0.82);
            int btnMinY   = (int)(win.Height * 0.16);
            int btnMaxY   = (int)(win.Height * 0.985);

            // 1) Primary detection: EXACT NAME + EXACT PRICE (184,000 / 280,000) + NOT Equipment/Hero/Currency
            foreach (var ln in lines)
            {
                if (ln.X1 < nameX1Min || ln.Cx < nameCxMin || ln.Cx > nameXMax) continue;
                if (ln.Cy < (int)(win.Height * 0.13) || ln.Cy > (int)(win.Height * 0.96)) continue;

                string targetType = null;
                string expectedPrice = null;
                if (buyCovenant && Regex.IsMatch(ln.Norm, profile.CovenantNameRegex))
                {
                    targetType = "Covenant";
                    expectedPrice = "184000";
                }
                else if (buyMystic && Regex.IsMatch(ln.Norm, profile.MysticNameRegex))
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
                    Regex.IsMatch(o.Norm, profile.GearOrHeroCatRegex));
                if (isGearOrHero) continue;

                int yLow = ln.Cy - (int)(win.Height * 0.04);
                int yHigh = ln.Cy + (int)(win.Height * 0.11);

                var buyBtn = lines.FirstOrDefault(o =>
                    o.Cx >= btnXMin && o.Cy >= yLow && o.Cy <= yHigh &&
                    o.Cy >= btnMinY && o.Cy <= btnMaxY &&
                    Regex.IsMatch(o.Norm, profile.BuyBtnRegex));

                if (buyBtn == null) continue;

                string rowPrice = GetRowPriceDigits(lines, win, buyBtn.Cy);
                if (rowPrice != expectedPrice) continue;

                bool soldMarker = lines.Any(o =>
                    o.Cx >= (btnXMin - 90) && o.Cy >= yLow && o.Cy <= yHigh &&
                    Regex.IsMatch(o.Norm, profile.SoldMarkerRegex));

                if (!soldMarker && IsButtonAvailable(frame.Bitmap, buyBtn.Cx, buyBtn.Cy))
                {
                    return new TargetMatch
                    {
                        Type = targetType,
                        Name = ln.Text,
                        Via = profile.Code == "EN-US" ? "Name+Price" : "Nome+Preço",
                        BtnX = buyBtn.Cx,
                        BtnY = buyBtn.Cy
                    };
                }
            }

            // 2) Strict backup: SUMMON CATEGORY ("Evocação" / "Summon") + EXACT PRICE (184,000 / 280,000)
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
                    label = profile.Code == "EN-US" ? "Covenant Bookmarks (184,000)" : "Marca-páginas da Aliança (184,000)";
                }
                else if (buyMystic && cleanPrice == "280000")
                {
                    targetType = "Mystic";
                    label = profile.Code == "EN-US" ? "Mystic Medals (280,000)" : "Medalhas Místicas (280,000)";
                }
                else continue;

                int rowLow = ln.Cy - (int)(win.Height * 0.04);
                int rowHigh = ln.Cy + (int)(win.Height * 0.08);

                bool isGearOrHero = lines.Any(o =>
                    o.X1 >= nameX1Min && o.Cx <= nameXMax &&
                    o.Cy >= rowLow && o.Cy <= rowHigh &&
                    Regex.IsMatch(o.Norm, profile.GearOrHeroCatRegex));
                if (isGearOrHero) continue;

                bool hasSummonCat = lines.Any(o =>
                    o.X1 >= nameX1Min && o.Cx <= nameXMax &&
                    o.Cy >= rowLow && o.Cy <= rowHigh &&
                    Regex.IsMatch(o.Norm, profile.SummonCatRegex));
                if (!hasSummonCat) continue;

                int btnLow = ln.Cy + (int)(win.Height * 0.025);
                int btnHigh = ln.Cy + (int)(win.Height * 0.13);

                var buyBtn = lines.FirstOrDefault(o =>
                    o.Cx >= btnXMin && o.Cy >= btnLow && o.Cy <= btnHigh &&
                    o.Cy >= btnMinY && o.Cy <= btnMaxY &&
                    Regex.IsMatch(o.Norm, profile.BuyBtnRegex));

                bool soldMarker = lines.Any(o =>
                    o.Cx >= (btnXMin - 90) && o.Cy >= btnLow && o.Cy <= btnHigh &&
                    Regex.IsMatch(o.Norm, profile.SoldMarkerRegex));

                if (buyBtn != null && !soldMarker && IsButtonAvailable(frame.Bitmap, buyBtn.Cx, buyBtn.Cy))
                {
                    return new TargetMatch
                    {
                        Type = targetType,
                        Name = label,
                        Via = profile.Code == "EN-US" ? "Summon+Price" : "Evocação+Preço",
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
                    target = FindTargetInFrame(frame, win, buyCovenant, buyMystic, _profile);
                }

                if (target == null) break;
                if (boughtYs.Any(y => Math.Abs(y - target.BtnY) <= 25)) break;

                string tagColor = target.Type == "Covenant" ? "green" : "purple";
                _log(string.Format(T("Encontrado ({0}): {1} — clicando em ({2},{3})...",
                                     "Found ({0}): {1} — clicking ({2},{3})..."),
                     target.Via, target.Name, target.BtnX, target.BtnY), tagColor);
                ClickClient(win, target.BtnX, target.BtnY);
                WaitInterruptible(500, win.Hwnd, ct);

                ModalSearchResult res = WaitForModalButton(win, _profile.ConfirmBuyRegex, 1800, ct);
                if (res.Button == null)
                {
                    TargetMatch retryTarget;
                    using (FrameData retryFrame = CaptureAndOcr(win, ct))
                        retryTarget = FindTargetInFrame(retryFrame, win, buyCovenant, buyMystic, _profile);

                    if (retryTarget != null)
                    {
                        _log(T("Popup não abriu de primeira — tentando clicar mais 1 vez...",
                               "Popup didn't open on first click — retrying once..."), "warn");
                        ClickClient(win, retryTarget.BtnX, retryTarget.BtnY);
                        WaitInterruptible(550, win.Hwnd, ct);
                        res = WaitForModalButton(win, _profile.ConfirmBuyRegex, 2200, ct);
                    }
                }

                if (res.Button == null)
                {
                    string seen = string.Join(" | ", res.DebugTexts);
                    throw new StopAutomationException(
                        string.Format(T("Popup de compra não abriu em ({0},{1}) (OCR centro: '{2}').",
                                        "Buy popup did not open at ({0},{1}) (center OCR: '{2}')."),
                                      target.BtnX, target.BtnY, seen), false);
                }

                if (!VerifyModalMatchesTarget(res.FullModalNorms, target.Type, _profile))
                {
                    string modalSeen = string.Join(" | ", res.FullModalNorms);
                    _log(string.Format(T("ALERTA: popup NÃO é alvo válido ('{0}') — cancelando compra!",
                                         "WARNING: popup is NOT a valid target ('{0}') — cancelling!"), modalSeen), "warn");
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
                    throw new StopAutomationException(
                        T("O popup de compra não fechou após confirmar. Encerrando com segurança.",
                          "Buy popup did not close after confirming. Stopping safely."), false);

                WaitInterruptible(1100, win.Hwnd, ct);
                boughtYs.Add(target.BtnY);

                if (target.Type == "Covenant")
                {
                    CovenantCount++;
                    _log(T("Marca-páginas da Aliança comprado! (+5)", "Covenant Bookmarks purchased! (+5)"), "green");
                }
                else
                {
                    MysticCount++;
                    _log(T("Medalhas Místicas compradas! (+50)", "Mystic Medals purchased! (+50)"), "purple");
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
                throw new StopAutomationException(
                    T("Falha ao arrastar a lista de itens (cursor/clique bloqueado).",
                      "Failed to drag item list (cursor/click blocked)."), true);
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
                throw new StopAutomationException(
                    T("Falha ao arrastar a lista para cima (cursor/clique bloqueado).",
                      "Failed to drag item list up (cursor/click blocked)."), true);
            }
            WaitInterruptible(650, win.Hwnd, ct);
        }

        private void RefreshShop(WindowInfo win, int goalRefreshes, bool unlimited, CancellationToken ct)
        {
            OcrLineInfo refreshBtn;
            string sigBefore;
            using (FrameData frame = CaptureAndOcr(win, ct))
            {
                sigBefore = GetItemListSignature(frame.Lines, win, _profile);
                refreshBtn = frame.Lines.FirstOrDefault(l =>
                    l.Cx <= (int)(win.Width * 0.35) &&
                    l.Cy >= (int)(win.Height * 0.82) &&
                    Regex.IsMatch(l.Norm, _profile.RefreshBtnRegex));
            }

            if (refreshBtn == null)
                throw new StopAutomationException(
                    T("Botão 'Renovar' não encontrado. Verifique se está na Loja Secreta.",
                      "'Refresh' button not found. Make sure you are on the Secret Shop screen."), false);

            ClickClient(win, refreshBtn.Cx, refreshBtn.Cy);
            WaitInterruptible(500, win.Hwnd, ct);

            ModalSearchResult res = WaitForModalButton(win, _profile.ConfirmRefreshRegex, 1800, ct);
            if (res.Button == null)
            {
                _log(T("Popup de renovação não abriu de primeira — tentando mais 1 vez...",
                       "Refresh popup didn't open on first click — retrying once..."), "warn");
                ClickClient(win, refreshBtn.Cx, refreshBtn.Cy);
                WaitInterruptible(550, win.Hwnd, ct);
                res = WaitForModalButton(win, _profile.ConfirmRefreshRegex, 2200, ct);
            }
            if (res.Button == null)
            {
                string seen = string.Join(" | ", res.DebugTexts);
                throw new StopAutomationException(
                    string.Format(T("Popup de renovação não reconhecido (OCR centro: '{0}').",
                                    "Refresh confirmation popup not recognized (center OCR: '{0}')."), seen), false);
            }

            ClickClient(win, res.Button.Cx, res.Button.Cy);
            Refreshes++;
            _onStats(Refreshes, goalRefreshes, CovenantCount, MysticCount, unlimited);

            WaitInterruptible(850, win.Hwnd, ct);
            int waited = 0;
            string modalPattern = _profile.ConfirmRefreshRegex + "|" + _profile.CancelBtnRegex;
            while (waited < 2800)
            {
                bool stillModal;
                string newSig;
                using (FrameData chk = CaptureAndOcr(win, ct))
                {
                    stillModal = chk.Lines.Any(l =>
                        l.Cx >= (int)(win.Width * 0.22) && l.Cx <= (int)(win.Width * 0.82) &&
                        Regex.IsMatch(l.Norm, modalPattern));
                    newSig = GetItemListSignature(chk.Lines, win, _profile);
                }
                if (!stillModal && !string.IsNullOrWhiteSpace(newSig) && newSig != sigBefore)
                    break;
                WaitInterruptible(350, win.Hwnd, ct);
                waited += 350;
            }
            WaitInterruptible(420 + _rng.Next(0, 180), win.Hwnd, ct);
        }

        private string DetectGameLanguageAndInit(WindowInfo win, CancellationToken ct)
        {
            OcrEngine[] candidates = new[] { _ocrEn, _ocrPt, _ocrDefault }
                .Where(e => e != null)
                .Distinct()
                .ToArray();

            foreach (OcrEngine eng in candidates)
            {
                using (FrameData f = CaptureAndOcrWithEngine(win, eng, ct))
                {
                    if (f.Lines.Any(l => Regex.IsMatch(l.Norm, GameProfile.EnUs.ShopTitleRegex)))
                    {
                        _profile = GameProfile.EnUs;
                        _activeOcr = _ocrEn ?? eng;
                        return GetItemListSignature(f.Lines, win, _profile);
                    }
                    if (f.Lines.Any(l => Regex.IsMatch(l.Norm, GameProfile.PtBr.ShopTitleRegex)))
                    {
                        _profile = GameProfile.PtBr;
                        _activeOcr = _ocrPt ?? eng;
                        return GetItemListSignature(f.Lines, win, _profile);
                    }
                }
            }

            throw new StopAutomationException(
                T("A tela atual não parece ser a 'Loja Secreta' (PT-BR) nem 'Secret Shop' (EN). Abra a Loja Secreta primeiro.",
                  "Current screen does not look like 'Secret Shop' (EN) or 'Loja Secreta' (PT-BR). Open the Secret Shop first."), false);
        }

        public void Run(int targetRefreshes, bool unlimited, bool buyCovenant, bool buyMystic, CancellationToken ct)
        {
            int goalRefreshes = unlimited ? 0 : (Refreshes + targetRefreshes);
            _onStats(Refreshes, goalRefreshes, CovenantCount, MysticCount, unlimited);

            _log(T("Iniciando em 2 segundos... Não mexa no mouse.",
                   "Starting in 2 seconds... Do not move the mouse."), "cyan");
            for (int t = 0; t < 2000; t += 50)
            {
                if (ct.IsCancellationRequested || Win32.IsEscPressed())
                    throw new StopAutomationException(T("Cancelado antes de iniciar.", "Cancelled before starting."), false);
                Thread.Sleep(50);
            }

            WindowInfo win = GetE7Window();
            FocusE7(win.Hwnd);
            win = GetE7Window();

            string sigBefore = DetectGameLanguageAndInit(win, ct);
            _log(string.Format(T("Loja Secreta detectada ({0}x{1}) [Jogo: {2}]. Verificando rolagem...",
                                 "Secret Shop detected ({0}x{1}) [Game: {2}]. Checking scroll..."),
                 win.Width, win.Height, _profile.Code), "info");

            BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);

            ScrollShopDown(win, ct);
            string sigAfter;
            using (FrameData afterFrame = CaptureAndOcr(win, ct))
                sigAfter = GetItemListSignature(afterFrame.Lines, win, _profile);

            if (string.IsNullOrWhiteSpace(sigAfter) || sigAfter == sigBefore)
            {
                ScrollShopUp(win, ct);
                string sigUp;
                using (FrameData upFrame = CaptureAndOcr(win, ct))
                    sigUp = GetItemListSignature(upFrame.Lines, win, _profile);

                if (string.IsNullOrWhiteSpace(sigUp) || sigUp == sigBefore)
                    throw new StopAutomationException(
                        T("A lista não rolou nem para baixo nem para cima mesmo como Administrador. Possível bloqueio do STOVE Shield — encerrado sem novas tentativas.",
                          "Item list did not scroll down or up even as Administrator. Possible STOVE Shield block — stopped with no further attempts."), true);

                _log(T("Lista já estava no fim; entrada validada! Verificando itens do topo...",
                       "List was already at bottom; input verified! Checking top items..."), "green");
                BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);
            }
            else
            {
                _log(T("Teste de rolagem OK! Verificando itens inferiores...",
                       "Scroll test passed! Checking bottom items..."), "green");
                BuyVisibleTargets(win, buyCovenant, buyMystic, goalRefreshes, unlimited, ct);
            }

            int sessionDone = 0;
            while (unlimited || sessionDone < targetRefreshes)
            {
                sessionDone++;
                if (unlimited)
                    _log(string.Format(T("[#{0}] Renovando loja...", "[#{0}] Refreshing shop..."), Refreshes + 1), "cyan");
                else
                    _log(string.Format(T("[{0}/{1}] Renovando loja...", "[{0}/{1}] Refreshing shop..."), sessionDone, targetRefreshes), "cyan");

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
        private TextBlock _lblHeaderTitle;
        private TextBox _txtSkystones;
        private TextBlock _lblRefreshHint;
        private TextBlock _lblLimitTitle;
        private TextBlock _lblTargetsHeader;
        private TextBlock _lblTargetCovenant;
        private TextBlock _lblTargetMystic;
        private TextBlock _lblLogHeader;
        private TextBlock _lblLogStopHint;
        private TextBlock _lblTitleRefreshes;
        private TextBlock _lblTitleSkystones;
        private TextBlock _lblTitleCovenant;
        private TextBlock _lblTitleMystic;
        private CheckBox _chkCovenant;
        private CheckBox _chkMystic;
        private CheckBox _chkUnlimited;
        private Button _btnStartStop;
        private Button _btnReset;
        private Button _btnPin;
        private Button _btnMin;
        private Button _btnClose;
        private Button _btnPInf;
        private Button _btnLangPt;
        private Button _btnLangEn;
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
        private UiStrings _ui;
        private string _statusKey = "ready";
        private int _lastGoalRefreshes;
        private bool _lastUnlimited;
        private bool _isRunning;
        private bool _isTopmost;

        private const string WindowXaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='Epic Seven · Loja Secreta'
        Width='510' Height='695'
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

    <Style x:Key='LangBtn' TargetType='Button'>
      <Setter Property='Background' Value='Transparent'/>
      <Setter Property='Foreground' Value='#94A3B8'/>
      <Setter Property='Padding' Value='7,3'/>
      <Setter Property='FontSize' Value='10.5'/>
      <Setter Property='FontWeight' Value='Bold'/>
      <Setter Property='Cursor' Value='Hand'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Button'>
            <Border x:Name='bd' Background='{TemplateBinding Background}' CornerRadius='6' Padding='{TemplateBinding Padding}'>
              <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key='TitleIconBtn' TargetType='Button'>
      <Setter Property='Background' Value='Transparent'/>
      <Setter Property='Foreground' Value='#94A3B8'/>
      <Setter Property='Width' Value='28'/>
      <Setter Property='Height' Value='28'/>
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
          <TextBlock x:Name='LblHeaderTitle' Text='Epic Seven · Loja Secreta' Foreground='#F8FAFC' FontSize='15.5' FontWeight='Bold'/>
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
          <Border Background='#121826' BorderBrush='#24314A' BorderThickness='1' CornerRadius='8' Padding='2' Margin='0,2,6,0' VerticalAlignment='Center'>
            <StackPanel Orientation='Horizontal'>
              <Button x:Name='BtnLangPt' Content='PT' Style='{StaticResource LangBtn}'/>
              <Button x:Name='BtnLangEn' Content='EN' Style='{StaticResource LangBtn}'/>
            </StackPanel>
          </Border>
          <Button x:Name='BtnPin' Content='📌' Style='{StaticResource TitleIconBtn}' Margin='0,0,2,0'/>
          <Button x:Name='BtnMin' Content='─' Style='{StaticResource TitleIconBtn}' Margin='0,0,2,0'/>
          <Button x:Name='BtnClose' Content='✕' Style='{StaticResource TitleIconBtn}'/>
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

          <Border Grid.Row='0' Grid.Column='0' Background='#121826' BorderBrush='#1F2A40' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock x:Name='LblTitleRefreshes' Text='RENOVAÇÕES' Foreground='#64748B' FontSize='10' FontWeight='Bold'/>
              <TextBlock x:Name='LblStatRefreshes' Text='0' Foreground='#F8FAFC' FontSize='22' FontWeight='Bold' Margin='0,2,0,0'/>
            </StackPanel>
          </Border>

          <Border Grid.Row='0' Grid.Column='2' Background='#121826' BorderBrush='#1F2A40' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock x:Name='LblTitleSkystones' Text='PEDRAS CELESTES' Foreground='#64748B' FontSize='10' FontWeight='Bold'/>
              <TextBlock x:Name='LblStatSkystones' Text='0' Foreground='#38BDF8' FontSize='22' FontWeight='Bold' Margin='0,2,0,0'/>
            </StackPanel>
          </Border>

          <Border Grid.Row='2' Grid.Column='0' Background='#10201C' BorderBrush='#194036' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock x:Name='LblTitleCovenant' Text='MARCA-PÁGINAS' Foreground='#6EE7B7' FontSize='10' FontWeight='Bold'/>
              <StackPanel Orientation='Horizontal' VerticalAlignment='Bottom' Margin='0,2,0,0'>
                <TextBlock x:Name='LblStatCovenant' Text='0' Foreground='#34D399' FontSize='22' FontWeight='Bold'/>
                <TextBlock x:Name='LblStatCovenantUnits' Text='  (0 un.)' Foreground='#6EE7B7' FontSize='12' VerticalAlignment='Bottom' Margin='0,0,0,3'/>
              </StackPanel>
            </StackPanel>
          </Border>

          <Border Grid.Row='2' Grid.Column='2' Background='#1B1429' BorderBrush='#3B265E' BorderThickness='1' CornerRadius='11' Padding='13,10'>
            <StackPanel>
              <TextBlock x:Name='LblTitleMystic' Text='MEDALHAS MÍSTICAS' Foreground='#D8B4FE' FontSize='10' FontWeight='Bold'/>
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
            <TextBlock Grid.Column='0' x:Name='LblLimitTitle' Text='Limite de Pedras Celestes' Foreground='#E2E8F0' FontSize='13' FontWeight='SemiBold' VerticalAlignment='Center'/>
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

          <TextBlock x:Name='LblTargetsHeader' Text='Itens para comprar automaticamente' Foreground='#94A3B8' FontSize='11' FontWeight='SemiBold' Margin='0,0,0,8'/>
          <Grid>
            <Grid.ColumnDefinitions>
              <ColumnDefinition Width='*'/>
              <ColumnDefinition Width='*'/>
            </Grid.ColumnDefinitions>
            <CheckBox x:Name='ChkCovenant' Grid.Column='0' IsChecked='True' Foreground='#A7F3D0' FontSize='12' FontWeight='SemiBold' Cursor='Hand'>
              <TextBlock x:Name='LblTargetCovenant' Text='Marca-páginas (184k)'/>
            </CheckBox>
            <CheckBox x:Name='ChkMystic' Grid.Column='1' IsChecked='True' Foreground='#E9D5FF' FontSize='12' FontWeight='SemiBold' Cursor='Hand'>
              <TextBlock x:Name='LblTargetMystic' Text='Medalhas Místicas (280k)'/>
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
            <TextBlock x:Name='LblLogHeader' Text='REGISTRO DE ATIVIDADE' Foreground='#64748B' FontSize='10' FontWeight='Bold' HorizontalAlignment='Left'/>
            <TextBlock x:Name='LblLogStopHint' Text='Parar: ESC ou clicar fora do jogo' Foreground='#475569' FontSize='10' HorizontalAlignment='Right'/>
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

            _lblHeaderTitle = (TextBlock)_window.FindName("LblHeaderTitle");
            _txtSkystones = (TextBox)_window.FindName("TxtSkystones");
            _lblRefreshHint = (TextBlock)_window.FindName("LblRefreshHint");
            _lblLimitTitle = (TextBlock)_window.FindName("LblLimitTitle");
            _lblTargetsHeader = (TextBlock)_window.FindName("LblTargetsHeader");
            _lblTargetCovenant = (TextBlock)_window.FindName("LblTargetCovenant");
            _lblTargetMystic = (TextBlock)_window.FindName("LblTargetMystic");
            _lblLogHeader = (TextBlock)_window.FindName("LblLogHeader");
            _lblLogStopHint = (TextBlock)_window.FindName("LblLogStopHint");
            _lblTitleRefreshes = (TextBlock)_window.FindName("LblTitleRefreshes");
            _lblTitleSkystones = (TextBlock)_window.FindName("LblTitleSkystones");
            _lblTitleCovenant = (TextBlock)_window.FindName("LblTitleCovenant");
            _lblTitleMystic = (TextBlock)_window.FindName("LblTitleMystic");
            _chkCovenant = (CheckBox)_window.FindName("ChkCovenant");
            _chkMystic = (CheckBox)_window.FindName("ChkMystic");
            _chkUnlimited = (CheckBox)_window.FindName("ChkUnlimited");
            _btnStartStop = (Button)_window.FindName("BtnStartStop");
            _btnReset = (Button)_window.FindName("BtnReset");
            _btnPin = (Button)_window.FindName("BtnPin");
            _btnMin = (Button)_window.FindName("BtnMin");
            _btnClose = (Button)_window.FindName("BtnClose");
            _btnPInf = (Button)_window.FindName("BtnPInf");
            _btnLangPt = (Button)_window.FindName("BtnLangPt");
            _btnLangEn = (Button)_window.FindName("BtnLangEn");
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

            _btnMin.Click += (s, e) => _window.WindowState = WindowState.Minimized;
            _btnClose.Click += (s, e) =>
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

            _btnLangPt.Click += (s, e) => ApplyLanguage(UiStrings.Pt);
            _btnLangEn.Click += (s, e) => ApplyLanguage(UiStrings.En);

            ((Button)_window.FindName("BtnP30")).Click += (s, e) => SetPreset(30, false);
            ((Button)_window.FindName("BtnP300")).Click += (s, e) => SetPreset(300, false);
            ((Button)_window.FindName("BtnP900")).Click += (s, e) => SetPreset(900, false);
            ((Button)_window.FindName("BtnP3000")).Click += (s, e) => SetPreset(3000, false);
            _btnPInf.Click += (s, e) => SetPreset(0, true);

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
                AppendLog(_ui.LogResetDone, "info");
            };

            bool systemIsPt = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("pt", StringComparison.OrdinalIgnoreCase);
            _ui = systemIsPt ? UiStrings.Pt : UiStrings.En;

            _engine = new ShopBotEngine(AppendLog, UpdateStatsUI, () => _ui.IsEn);
            ApplyLanguage(_ui);
            AppendLog(_ui.LogWelcome, "info");

            return _window;
        }

        public void ApplyLanguage(UiStrings ui)
        {
            _ui = ui;
            _window.Title = ui.WindowTitle;
            _lblHeaderTitle.Text = ui.HeaderTitle;
            _btnPin.ToolTip = ui.PinTooltip;
            _btnMin.ToolTip = ui.MinTooltip;
            _btnClose.ToolTip = ui.CloseTooltip;

            _lblTitleRefreshes.Text = ui.StatRefreshes;
            _lblTitleSkystones.Text = ui.StatSkystones;
            _lblTitleCovenant.Text = ui.StatCovenant;
            _lblTitleMystic.Text = ui.StatMystic;

            _lblLimitTitle.Text = ui.LimitTitle;
            _chkUnlimited.Content = ui.ContinuousCheck;
            _btnPInf.Content = ui.PresetUnlimited;
            _lblTargetsHeader.Text = ui.TargetsHeader;
            _lblTargetCovenant.Text = ui.TargetCovenant;
            _lblTargetMystic.Text = ui.TargetMystic;

            _btnStartStop.Content = _isRunning ? ui.BtnStop : ui.BtnStart;
            _btnReset.Content = ui.BtnReset;
            _lblLogHeader.Text = ui.LogHeader;
            _lblLogStopHint.Text = ui.LogStopHint;

            // Highlight active language pill
            _btnLangPt.Background = !ui.IsEn ? BrushFromHex("#2563EB") : BrushFromHex("Transparent");
            _btnLangPt.Foreground = !ui.IsEn ? BrushFromHex("#FFFFFF") : BrushFromHex("#94A3B8");
            _btnLangEn.Background = ui.IsEn ? BrushFromHex("#2563EB") : BrushFromHex("Transparent");
            _btnLangEn.Foreground = ui.IsEn ? BrushFromHex("#FFFFFF") : BrushFromHex("#94A3B8");

            RefreshStatusText();
            UpdateRefreshHint();
            if (_engine != null)
                UpdateStatsUI(_engine.Refreshes, _lastGoalRefreshes, _engine.CovenantCount, _engine.MysticCount, _lastUnlimited);
        }

        private void RefreshStatusText()
        {
            if (_statusKey == "ready") SetStatus("ready", _ui.StatusReady, "#38BDF8", "#132238", "#7DD3FC");
            else if (_statusKey == "running") SetStatus("running", _ui.StatusRunning, "#34D399", "#102820", "#6EE7B7");
            else if (_statusKey == "completed") SetStatus("completed", _ui.StatusCompleted, "#34D399", "#102820", "#6EE7B7");
            else if (_statusKey == "stopped") SetStatus("stopped", _ui.StatusStopped, "#FBBF24", "#2B2110", "#FDE68A");
            else if (_statusKey == "blocked") SetStatus("blocked", _ui.StatusBlocked, "#F87171", "#2D1215", "#FCA5A5");
            else SetStatus("error", _ui.StatusError, "#F87171", "#2D1215", "#FCA5A5");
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
            if (_ui == null) return;
            if (_chkUnlimited.IsChecked == true)
            {
                _lblRefreshHint.Text = _ui.HintUnlimited;
                return;
            }
            int val;
            if (int.TryParse(_txtSkystones.Text.Trim(), out val) && val >= 3)
            {
                int refs = val / 3;
                _lblRefreshHint.Text = string.Format(_ui.HintRefreshesFmt, refs, refs * 3);
            }
            else
            {
                _lblRefreshHint.Text = _ui.HintMinSkystones;
            }
        }

        private void SetStatus(string key, string text, string dotHex, string bgHex, string textHex)
        {
            _statusKey = key;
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
                    _btnStartStop.Content = _ui.BtnStop;
                    var g = new LinearGradientBrush();
                    g.StartPoint = new System.Windows.Point(0, 0);
                    g.EndPoint = new System.Windows.Point(1, 0);
                    g.GradientStops.Add(new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#EF4444"), 0));
                    g.GradientStops.Add(new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#DC2626"), 1));
                    _btnStartStop.Background = g;
                }
                else
                {
                    _btnStartStop.Content = _ui.BtnStart;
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

        private void UpdateStatsUI(int refreshes, int goalRefreshes, int covenant, int mystic, bool unlimited)
        {
            _lastGoalRefreshes = goalRefreshes;
            _lastUnlimited = unlimited;
            _window.Dispatcher.Invoke(() =>
            {
                CultureInfo numCulture = _ui.IsEn ? CultureInfo.GetCultureInfo("en-US") : CultureInfo.GetCultureInfo("pt-BR");
                _lblStatRefreshes.Text = unlimited || goalRefreshes <= 0
                    ? refreshes.ToString()
                    : string.Format("{0} / {1}", refreshes, goalRefreshes);
                _lblStatSkystones.Text = (refreshes * 3).ToString("N0", numCulture);
                _lblStatCovenant.Text = covenant.ToString();
                _lblStatCovenantUnits.Text = string.Format("  ({0} {1})", covenant * 5, _ui.UnitSuffix);
                _lblStatMystic.Text = mystic.ToString();
                _lblStatMysticUnits.Text = string.Format("  ({0} {1})", mystic * 50, _ui.UnitSuffix);

                if (unlimited && _isRunning)
                {
                    _progressBar.IsIndeterminate = true;
                }
                else if (goalRefreshes > 0)
                {
                    _progressBar.IsIndeterminate = false;
                    _progressBar.Value = Math.Min(100.0, (double)refreshes * 100.0 / goalRefreshes);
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
                AppendLog(_ui.LogStopRequested, "warn");
                return;
            }

            bool buyCov = _chkCovenant.IsChecked == true;
            bool buyMys = _chkMystic.IsChecked == true;
            if (!buyCov && !buyMys)
            {
                AppendLog(_ui.LogSelectTarget, "warn");
                return;
            }

            bool unlimited = _chkUnlimited.IsChecked == true;
            int targetRefreshes = 0;
            if (!unlimited)
            {
                int skystones;
                if (!int.TryParse(_txtSkystones.Text.Trim(), out skystones) || skystones < 3)
                {
                    AppendLog(_ui.LogInvalidSkystones, "warn");
                    return;
                }
                targetRefreshes = skystones / 3;
            }

            _cts = new CancellationTokenSource();
            SetRunningState(true);
            SetStatus("running", _ui.StatusRunning, "#34D399", "#102820", "#6EE7B7");

            try
            {
                await Task.Run(() => _engine.Run(targetRefreshes, unlimited, buyCov, buyMys, _cts.Token));
                SetStatus("completed", _ui.StatusCompleted, "#34D399", "#102820", "#6EE7B7");
                AppendLog(_ui.LogCompleted, "green");
            }
            catch (StopAutomationException ex)
            {
                if (ex.PossibleShieldBlock)
                {
                    SetStatus("blocked", _ui.StatusBlocked, "#F87171", "#2D1215", "#FCA5A5");
                    AppendLog(_ui.LogShieldPrefix + ex.Message, "error");
                }
                else
                {
                    SetStatus("stopped", _ui.StatusStopped, "#FBBF24", "#2B2110", "#FDE68A");
                    AppendLog(_ui.LogStoppedPrefix + ex.Message, "warn");
                }
            }
            catch (Exception ex)
            {
                SetStatus("error", _ui.StatusError, "#F87171", "#2D1215", "#FCA5A5");
                AppendLog(_ui.LogErrorPrefix + ex.Message, "error");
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
                bool isPt = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("pt", StringComparison.OrdinalIgnoreCase);
                UiStrings ui = isPt ? UiStrings.Pt : UiStrings.En;
                MessageBox.Show(ui.AdminMsg, ui.WindowTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Application app = new Application();
            AppController ctrl = new AppController();
            Window win = ctrl.BuildWindow();
            app.Run(win);
        }
    }
}
