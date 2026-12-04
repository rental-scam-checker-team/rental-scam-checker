# Runs the SafetyTip unit tests and saves a screenshot of the terminal after each run.
# Run from anywhere:  powershell -ExecutionPolicy Bypass -File tests\RSC.Tests\SafetyTip\take_safetytip_screenshots.ps1
# Tip: make the terminal big first (maximise the window or the VS Code terminal panel).
# Don't switch to another window while it runs; it brings VS Code / PowerShell to the front before each screenshot.

$ErrorActionPreference = 'Stop'
$repo = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
Set-Location $repo
$out = Join-Path $PSScriptRoot 'screenshots'
New-Item -ItemType Directory -Force $out | Out-Null

Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class Win {
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
  [DllImport("kernel32.dll")] public static extern IntPtr GetConsoleWindow();
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  public struct RECT { public int Left, Top, Right, Bottom; }
}
"@
[Win]::SetProcessDPIAware() | Out-Null

# The window to capture: VS Code when run in its terminal, otherwise this PowerShell window.
function Get-TermWindow {
    if ($env:TERM_PROGRAM -eq 'vscode') {
        $p = Get-Process Code -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
        if ($p) { return $p.MainWindowHandle }
    }
    return [Win]::GetConsoleWindow()
}

function Save-Shot([string]$name) {
    $hwnd = Get-TermWindow
    if ([Win]::IsIconic($hwnd)) { [Win]::ShowWindow($hwnd, 9) | Out-Null }
    [Win]::SetForegroundWindow($hwnd) | Out-Null
    Start-Sleep -Milliseconds 1500
    $r = New-Object Win+RECT
    [Win]::GetWindowRect($hwnd, [ref]$r) | Out-Null
    $w = $r.Right - $r.Left; $h = $r.Bottom - $r.Top
    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($r.Left, $r.Top, 0, 0, $bmp.Size)
    $bmp.Save((Join-Path $out $name), [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose()
    Write-Host "Saved $name" -ForegroundColor DarkGray
}

Write-Host 'Building the test project...'
dotnet build tests/RSC.Tests -v q
if ($LASTEXITCODE -ne 0) { Write-Host 'Build failed - no screenshots taken.' -ForegroundColor Red; exit 1 }

Clear-Host
Write-Host "PS $repo> dotnet test tests/RSC.Tests --filter `"FullyQualifiedName~SafetyTipTests`""
dotnet test tests/RSC.Tests --no-build --filter "FullyQualifiedName~SafetyTipTests" 2>&1 | Tee-Object (Join-Path $out '00_all_safetytip_tests.txt')
Save-Shot '00_all_safetytip_tests.png'

$plans = @(
  @('01_title_tests',       'SafetyTipTests.Title'),
  @('02_description_tests', 'SafetyTipTests.Description'),
  @('03_category_tests',    'SafetyTipTests.Category'),
  @('04_priority_tests',    'SafetyTipTests.Priority'),
  @('05_dateadded_tests',   'SafetyTipTests.DateAdded')
)
foreach ($p in $plans) {
    Clear-Host
    Write-Host "PS $repo> dotnet test tests/RSC.Tests --filter `"FullyQualifiedName~$($p[1])`" --logger `"console;verbosity=normal`""
    dotnet test tests/RSC.Tests --no-build --filter "FullyQualifiedName~$($p[1])" --logger "console;verbosity=normal" 2>&1 | Tee-Object (Join-Path $out "$($p[0]).txt")
    Save-Shot "$($p[0]).png"
}
# Database tests for SafetyTipCollection (needs SQL Server Express running with tblSafetyTip.sql already run)
Clear-Host
Write-Host "PS $repo> dotnet test tests/RSC.Tests --filter `"FullyQualifiedName~SafetyTipCollectionTests`" --logger `"console;verbosity=normal`""
dotnet test tests/RSC.Tests --no-build --filter "FullyQualifiedName~SafetyTipCollectionTests" --logger "console;verbosity=normal" 2>&1 | Tee-Object (Join-Path $out '06_collection_tests.txt')
Save-Shot '06_collection_tests.png'

Write-Host "Done. Screenshots are in $out" -ForegroundColor Green
