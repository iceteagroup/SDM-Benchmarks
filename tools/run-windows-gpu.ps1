<#
.SYNOPSIS
  Runs the Windows comparison on this machine's GPU (bench/README.md, "Direct2D" and "WPF"): SDM new, GDI+, Direct2D
  (draw-only and readback), WIC and WPF (software, RenderTargetBitmap: UiFrame and the Throughput UI workloads), one
  combined report with GDI+ as the baseline, in out/direct2d-gpu/. Throughput includes the UI workloads (WindowFrame,
  WindowFrame4K, WindowFrameZoom2, DataGrid, OpacityLayers, Effects) on 1, 2, 4, 8 and 16 workers, with Direct2D per
  device and on a shared device, and a Scaling table (fps and efficiency). With -WpfWindow yes it also measures real
  on-screen WPF windows (hardware: Direct3D 9; software) and SDM presented into a WPF window, in wpf-window.md
  (appended to report.md). tools/run-direct2d.ps1 is the same script under its former name.

.PARAMETER Suites
  Suites to run (default: all Direct2D suites): LoadResizeSave JpegEncode JpegDecode FillPolygon DrawText DrawShapes
  MapRender UiFrame Throughput.

.PARAMETER Memory
  yes (default): also run the process memory suite; no: skip it; only: run only the memory suite.

.PARAMETER Device
  BENCH_D2D_DEVICE: hardware (default; fails if there is no GPU), auto (GPU if any, else WARP) or warp.

.PARAMETER Adapter
  Optional part of the GPU name, to pick one GPU when there are several (default: the high-performance GPU).

.PARAMETER D2DThreading
  BENCH_D2D_THREADING: the Direct2D threading modes of the Throughput suite. per: every worker has its own D3D11
  device, Direct2D device and device context (independent renderers); shared: one D3D11 device and one Direct2D device
  for all workers, each with its own device context and target (one application with several windows); both (default).

.PARAMETER Wpf
  yes (default): build the WPF runner and include WPF (software) in UiFrame, Throughput and the output check; no: skip it.

.PARAMETER WpfWindow
  yes (default): run the on-screen measurement (wpf-window): a real WPF window per case, WPF hardware (Direct3D 9),
  WPF software (RenderOptions.ProcessRenderMode = SoftwareOnly) and SDM drawn into a Bitmap and blitted through a
  WriteableBitmap; 60 warm-up and 300 measured frames each; writes wpf-window.md (and screenshots of one frame per case
  in wpf-window-capture/). Needs an interactive desktop session at the console (not a service; Remote Desktop renders
  without the local GPU); do not touch the machine while the windows run. no: skip it.

.PARAMETER SkipCheck
  Skip saving and comparing the outputs of every case.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1
  powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites DrawText,MapRender -Memory no
  powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites Throughput -Memory no -D2DThreading shared
  powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites UiFrame -Memory no -SkipCheck
  powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites none -Memory no -SkipCheck -WpfWindow yes
#>
param(
  [string[]] $Suites = @('LoadResizeSave', 'JpegEncode', 'JpegDecode', 'FillPolygon', 'DrawText', 'DrawShapes', 'MapRender', 'UiFrame', 'Throughput'),
  [ValidateSet('yes', 'no', 'only')] [string] $Memory = 'yes',
  [ValidateSet('hardware', 'auto', 'warp')] [string] $Device = 'hardware',
  [string] $Adapter = '',
  [ValidateSet('per', 'shared', 'both')] [string] $D2DThreading = 'both',
  [ValidateSet('yes', 'no')] [string] $Wpf = 'yes',
  [ValidateSet('yes', 'no')] [string] $WpfWindow = 'yes',
  [switch] $SkipCheck
)

# Native tools report failures through exit codes, checked explicitly (in Windows PowerShell 5.1, 'Stop' would turn
# any stderr line of a native command into a terminating error).
$ErrorActionPreference = 'Continue'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
$out = Join-Path $root 'out/direct2d-gpu'
$inputs = Join-Path $root 'bench/inputs'
# Accept -Suites "A B" as well as -Suites A,B.
$Suites = @($Suites | ForEach-Object { $_ -split '[ ,]+' } | Where-Object { $_ -and $_ -ne 'none' })
# The suites the WPF runner has (WPF draws UI frames only).
$wpfSuites = @('UiFrame', 'Throughput')

function Fail([string] $message) {
  Write-Host ""
  Write-Host "ERROR: $message" -ForegroundColor Red
  exit 1
}

function Invoke-Checked([string] $exe, [string[]] $arguments) {
  & $exe @arguments
  if ($LASTEXITCODE -ne 0) { Fail "$exe $($arguments -join ' ') exited with $LASTEXITCODE" }
}

# --- .NET 8 SDK ---------------------------------------------------------------------------------------------------
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
  Fail "dotnet is not on PATH. Install the .NET 8 SDK: winget install Microsoft.DotNet.SDK.8 (then reopen the terminal)."
}
$sdks = & dotnet --list-sdks
if (-not ($sdks | Where-Object { $_ -match '^(8|9|10|11)\.' })) {
  Fail "No .NET 8 (or newer) SDK found. Install it: winget install Microsoft.DotNet.SDK.8 (then reopen the terminal)."
}
if (-not (& dotnet --list-runtimes | Where-Object { $_ -match '^Microsoft\.NETCore\.App 8\.' })) {
  Fail "The .NET 8 runtime is missing (the runners target net8.0). Install it: winget install Microsoft.DotNet.SDK.8"
}
if (($Wpf -eq 'yes' -or $WpfWindow -eq 'yes') -and -not (& dotnet --list-runtimes | Where-Object { $_ -match '^Microsoft\.WindowsDesktop\.App 8\.' })) {
  Fail "The .NET 8 Windows Desktop runtime (WPF) is missing. Install it: winget install Microsoft.DotNet.DesktopRuntime.8 (or run with -Wpf no -WpfWindow no)"
}

# --- Python with Pillow: the 'py -3' launcher first, then 'python'; pip only as '<python> -m pip' ----------------------
$py = $null
if (Get-Command py -ErrorAction SilentlyContinue) {
  & py -3 -c "import sys" 2>$null
  if ($LASTEXITCODE -eq 0) { $py = @('py', '-3') }
}
if (-not $py -and (Get-Command python -ErrorAction SilentlyContinue)) {
  # The Microsoft Store alias 'python' exists without Python and fails here.
  & python -c "import sys" 2>$null
  if ($LASTEXITCODE -eq 0) { $py = @('python') }
}
if (-not $py) {
  Fail "Python 3 not found (neither 'py -3' nor 'python' works). Install it with:`n    winget install Python.Python.3.12`nthen reopen the terminal and run this script again."
}
$pyExe = $py[0]
$pyArgs = @($py | Select-Object -Skip 1)
Write-Host "Python: $($py -join ' ') ($(& $pyExe @pyArgs -c 'import sys; print(sys.version.split()[0])'))"
& $pyExe @pyArgs -c "import PIL" 2>$null
if ($LASTEXITCODE -ne 0) {
  Write-Host "Installing Pillow: $($py -join ' ') -m pip install --user pillow"
  & $pyExe @pyArgs -m pip install --disable-pip-version-check --user pillow
  if ($LASTEXITCODE -ne 0) { Fail "Could not install Pillow ($($py -join ' ') -m pip install --user pillow)." }
  & $pyExe @pyArgs -c "import PIL"
  if ($LASTEXITCODE -ne 0) { Fail "Pillow was installed but cannot be imported." }
}

# --- Inputs and build ---------------------------------------------------------------------------------------------
Write-Host "Preparing the inputs in $inputs (downloads on the first run)"
Invoke-Checked $pyExe ($pyArgs + @('bench/prepare.py', $inputs))
$env:BENCH_INPUTS = $inputs

$targets = @('direct2d', 'sdmdll', 'gdiplus')
if ($Wpf -eq 'yes' -or $WpfWindow -eq 'yes') { $targets += 'wpf' }
foreach ($t in $targets) {
  Write-Host "Building the $t runner"
  Invoke-Checked 'dotnet' @('build', 'bench/System.Drawing.Benchmarks.csproj', '-c', 'Release', "-p:BenchTarget=$t", '--nologo', '-v', 'q')
}
$runners = @(
  @{ Flavour = 'gdiplus'; Label = 'GDI+'; Dll = 'bench/bin/gdiplus/Release/net8.0/DrawingBenchmarks.dll' },
  @{ Flavour = 'sdmdll'; Label = 'SDM new'; Dll = 'bench/bin/sdmdll/Release/net8.0/DrawingBenchmarks.dll' },
  @{ Flavour = 'direct2d'; Label = 'Direct2D'; Dll = 'bench/bin/direct2d/Release/net8.0-windows/DrawingBenchmarks.dll' }
)
$d2dDll = $runners[2].Dll
$sdmDll = $runners[1].Dll
$wpfDll = 'bench/bin/wpf/Release/net8.0-windows/DrawingBenchmarks.dll'
if ($Wpf -eq 'yes') {
  $runners += @{ Flavour = 'wpf'; Label = 'WPF'; Dll = $wpfDll; Suites = $wpfSuites }
}

# --- Device and meta ----------------------------------------------------------------------------------------------
$env:BENCH_D2D_DEVICE = $Device
if ($Adapter) { $env:BENCH_D2D_ADAPTER = $Adapter }
$env:BENCH_D2D_THREADING = $D2DThreading
$d2dInfo = & dotnet $d2dDll d2d-info
if ($LASTEXITCODE -ne 0) {
  $d2dInfo | Write-Host
  Fail "No Direct2D device for BENCH_D2D_DEVICE=$Device. Use -Device auto to fall back to WARP."
}
$d2dInfo = $d2dInfo | Select-Object -Last 1
Write-Host $d2dInfo
$wpfInfo = ''
if ($targets -contains 'wpf') {
  $wpfInfo = & dotnet $wpfDll wpf-info | Select-Object -Last 1
  Write-Host $wpfInfo
}

New-Item -ItemType Directory -Force $out | Out-Null
$cpu = (Get-CimInstance Win32_Processor | Select-Object -First 1).Name
$os = Get-CimInstance Win32_OperatingSystem
$gpus = (Get-CimInstance Win32_VideoController | ForEach-Object { $date = if ($_.DriverDate) { " ($($_.DriverDate.ToString('yyyy-MM-dd')))" } else { '' }; "$($_.Name), driver $($_.DriverVersion)$date" }) -join '; '
$commit = (& git rev-parse HEAD 2>$null)
@(
  "commit:   $commit",
  "machine:  $cpu, $([Environment]::ProcessorCount) logical cores, $($os.Caption) $($os.Version) (build $($os.BuildNumber))",
  "gpu:      $gpus",
  $d2dInfo,
  $wpfInfo,
  "gdiplus:  $((Get-Item "$env:WINDIR\System32\gdiplus.dll").VersionInfo.FileVersion)",
  "d2d1:     $((Get-Item "$env:WINDIR\System32\d2d1.dll").VersionInfo.FileVersion)",
  "dotnet:   $(& dotnet --version)",
  "run:      tools/run-windows-gpu.ps1 -Device $Device -D2DThreading $D2DThreading -Wpf $Wpf -WpfWindow $WpfWindow, $(Get-Date -Format 'yyyy-MM-dd HH:mm')"
) | Where-Object { $_ } | Set-Content (Join-Path $out 'meta.txt')
Get-Content (Join-Path $out 'meta.txt')
$meta = Join-Path $out 'meta.txt'

# --- Time suites --------------------------------------------------------------------------------------------------
if ($Memory -ne 'only' -and $Suites.Count -gt 0) {
  $parts = Join-Path $out 'parts'
  New-Item -ItemType Directory -Force $parts | Out-Null
  Get-ChildItem $parts -Filter '*.json' | Remove-Item
  foreach ($r in $runners) {
    foreach ($s in $Suites) {
      if ($r.Suites -and -not ($r.Suites -contains $s)) { continue }
      Write-Host "run: $($r.Label) / $s"
      & dotnet $r.Dll run --label $r.Label --out $parts "*.$s.*"
      if ($LASTEXITCODE -ne 0) { Write-Host "  ($($r.Label) / $s exited with $LASTEXITCODE; continuing)" -ForegroundColor Yellow }
      Get-ChildItem $parts -Filter 'results-*.json' | ForEach-Object { Move-Item $_.FullName (Join-Path $parts "$($_.BaseName)-$s.part") -Force }
    }
  }
  Get-ChildItem $parts -Filter '*.part' | ForEach-Object { Rename-Item $_.FullName ($_.BaseName + '.json') }
  $files = Get-ChildItem $parts -Filter '*.json' | ForEach-Object { $_.FullName }
  if ($files) { Invoke-Checked 'dotnet' (@($sdmDll, 'report', '--out', $out, '--meta', $meta, '--baseline', 'GDI+') + $files) }
}

# --- Outputs and pixel comparison ---------------------------------------------------------------------------------
if (-not $SkipCheck) {
  $check = Join-Path $out 'check'
  # Throughput saves one worker's frame per UI workload and engine, and checks that all workers drew the same frame.
  $filters = @('LoadResizeSave.', 'FillPolygon.', 'DrawText.', 'DrawShapes.', 'MapRender.', 'UiFrame.', 'Throughput.')
  foreach ($r in $runners) {
    $f = if ($r.Suites) { @('UiFrame.', 'Throughput.') } else { $filters }
    & dotnet $r.Dll check --save (Join-Path $check $r.Flavour) @f | Tee-Object -FilePath (Join-Path $out "check-$($r.Flavour).log")
  }
  $wpfArgs = if ($Wpf -eq 'yes') { @('--wpf', (Join-Path $check 'wpf')) } else { @() }
  & $pyExe @pyArgs tools/compare-outputs.py --d2d (Join-Path $check 'direct2d') --sdm (Join-Path $check 'sdmdll') --gdiplus (Join-Path $check 'gdiplus') @wpfArgs --out $check
}

# --- WPF on screen (hardware and software) and SDM presented in a WPF window --------------------------------------
if ($WpfWindow -eq 'yes') {
  Write-Host "wpf-window: real WPF windows on this screen for a few minutes (WPF hardware, WPF software, SDM); do not touch the machine."
  & dotnet $wpfDll wpf-window --out $out --capture (Join-Path $out 'wpf-window-capture')
  if ($LASTEXITCODE -ne 0) { Write-Host "  (wpf-window exited with $LASTEXITCODE; see wpf-window.md)" -ForegroundColor Yellow }
  $report = Join-Path $out 'report.md'
  $window = Join-Path $out 'wpf-window.md'
  if ((Test-Path $report) -and (Test-Path $window)) {
    Add-Content $report ("`n" + (Get-Content $window -Raw))
  }
}

# --- Memory suite -------------------------------------------------------------------------------------------------
if ($Memory -ne 'no') {
  $mem = Join-Path $out 'memory'
  foreach ($r in ($runners | Where-Object { $_.Flavour -ne 'wpf' })) {
    $a = @('memory', '--out', (Join-Path $mem $r.Flavour), '--workers', '1,4,16', '--workloads', 'LoadResizeSave,JpegDecode,DrawText,MapRender', '--meta', $meta)
    if ($r.Flavour -ne 'direct2d') { $a += @('--label', $r.Label) }
    Write-Host "memory: $($r.Label)"
    & dotnet $r.Dll @a
  }
  $files = Get-ChildItem $mem -Recurse -Filter 'memory-*.json' | Where-Object { $_.Name -ne 'memory-report.json' } | ForEach-Object { $_.FullName }
  Invoke-Checked 'dotnet' (@($sdmDll, 'memory-report', '--out', $out, '--meta', $meta) + $files)
}

Write-Host ""
Write-Host "Done. Results in $out :" -ForegroundColor Green
Write-Host "  report.md / report.html   time per operation, GDI+ = 1.00"
if ($Memory -ne 'no') { Write-Host "  memory-report.md          process memory" }
if (-not $SkipCheck) { Write-Host "  check/compare.md, check/contact-sheet.png   output comparison" }
if ($WpfWindow -eq 'yes') { Write-Host "  wpf-window.md             on-screen WPF (hardware, software) and SDM frame times (also appended to report.md)" }
