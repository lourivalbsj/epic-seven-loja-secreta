$fw = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$wpf = "$fw\WPF"
$wm = "C:\Windows\System32\WinMetadata"
$root = $PSScriptRoot
$src = Join-Path $root "src"
$dist = Join-Path $root "dist"
New-Item -ItemType Directory -Force -Path $dist | Out-Null
$outExe = Join-Path $dist "EpicSeven_LojaSecreta.exe"

& "$fw\csc.exe" `
    /nologo `
    /utf8output `
    /target:winexe `
    /platform:x64 `
    /optimize+ `
    /win32icon:"$src\app.ico" `
    /win32manifest:"$src\app.manifest" `
    /out:"$outExe" `
    /r:"$wpf\PresentationFramework.dll" `
    /r:"$wpf\PresentationCore.dll" `
    /r:"$wpf\WindowsBase.dll" `
    /r:"$fw\System.Xaml.dll" `
    /r:"$fw\System.Drawing.dll" `
    /r:"$fw\System.Core.dll" `
    /r:"$fw\System.Runtime.dll" `
    /r:"$fw\System.Threading.Tasks.dll" `
    /r:"$fw\System.Runtime.WindowsRuntime.dll" `
    /r:"$fw\System.Runtime.InteropServices.WindowsRuntime.dll" `
    /r:"$wm\Windows.Foundation.winmd" `
    /r:"$wm\Windows.Globalization.winmd" `
    /r:"$wm\Windows.Graphics.winmd" `
    /r:"$wm\Windows.Media.winmd" `
    /r:"$wm\Windows.Storage.winmd" `
    "$src\Program.cs"

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build OK: $outExe" -ForegroundColor Green
} else {
    exit $LASTEXITCODE
}
