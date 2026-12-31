<#
.SYNOPSIS
  Runs SDM (released packages, on the CPU and with its GPU package), GDI+, ProGPU (its System.Drawing.Common package,
  WebGPU) and SkiaSharp (CPU and GPU) on this Windows machine and its GPU, one combined report with SDM as the baseline,
  in out/progpu/ (bench/README.md, "ProGPU").

.PARAMETER Suites
  Suites to run: FillPolygon DrawText DrawShapes MapRender UiFrame Processing LargeImages LoadResizeSave JpegDecode JpegEncode Throughput.

.PARAMETER Backend
  The graphics API ProGPU uses (PROGPU_WGPU_BACKEND): automatic (default), dx12, vulkan or gl.

.PARAMETER SuiteTimeout
  Seconds per engine and suite before it is stopped (default 1800).

.PARAMETER SkipCheck
  Skip saving the outputs of every case.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\run-progpu.ps1
  powershell -ExecutionPolicy Bypass -File tools\run-progpu.ps1 -Suites UiFrame,DrawText -SkipCheck
#>
param(
  [string[]] $Suites = @('FillPolygon', 'DrawText', 'DrawShapes', 'MapRender', 'UiFrame', 'Processing', 'LargeImages', 'LoadResizeSave', 'JpegDecode', 'JpegEncode', 'Throughput'),
  [ValidateSet('automatic', 'dx12', 'vulkan', 'gl')] [string] $Backend = 'automatic',
  [int] $SuiteTimeout = 1800,
  [switch] $SkipCheck
)

$ErrorActionPreference = 'Continue'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
$out = Join-Path $root 'out\progpu'
$parts = Join-Path $out 'parts'
$inputs = Join-Path $root 'bench\inputs'
$Suites = @($Suites | ForEach-Object { $_ -split '[ ,]+' } | Where-Object { $_ })

function Fail([string] $message) {
  Write-Host "ERROR: $message" -ForegroundColor Red
  exit 1
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue) -or -not (& dotnet --list-sdks | Where-Object { $_ -match '^(10|11)\.' })) {
  Fail "ProGPU targets net10.0: install the .NET 10 SDK with 'winget install Microsoft.DotNet.SDK.10', then reopen the terminal."
}

# --- Inputs and build ---------------------------------------------------------------------------------------------
if (-not (Test-Path (Join-Path $inputs 'manifest.json'))) {
  $py = $null
  foreach ($c in @(@('py', '-3'), @('python'))) {
    if (Get-Command $c[0] -ErrorAction SilentlyContinue) {
      $rest = @($c | Select-Object -Skip 1)
      & $c[0] @rest -c "import PIL" 2>$null
      if ($LASTEXITCODE -eq 0) { $py = $c; break }
    }
  }
  if (-not $py) { Fail "The inputs need Python 3 with Pillow (python -m pip install --user pillow)." }
  $rest = @($py | Select-Object -Skip 1)
  & $py[0] @rest bench/prepare.py $inputs
  if ($LASTEXITCODE -ne 0) { Fail "bench/prepare.py failed." }
}
$env:BENCH_INPUTS = $inputs
$env:PROGPU_WGPU_BACKEND = $Backend
# Every engine on the same runtime, the newest installed one.
$env:DOTNET_ROLL_FORWARD = 'LatestMajor'

$runners = @(
  @{ Target = 'sdmgpu'; Label = 'SDM new'; Tfm = 'net8.0'; Filter = '*.{0}.*'; Options = @('--gpu', 'off') },
  # Only the suites with operations that SDM's GPU package can take over.
  @{ Target = 'sdmgpu'; Label = 'SDM GPU'; Tfm = 'net8.0'; Filter = '*.{0}.*'; Options = @('--gpu', 'auto'); Suites = @('UiFrame', 'Processing', 'LargeImages', 'LoadResizeSave', 'Throughput') },
  @{ Target = 'gdiplus'; Label = 'GDI+'; Tfm = 'net8.0'; Filter = '*.{0}.*' },
  @{ Target = 'progpu'; Label = 'ProGPU'; Tfm = 'net10.0'; Filter = '*.{0}.*' },
  @{ Target = 'comparators'; Label = 'Comparators'; Tfm = 'net8.0'; Filter = '*.{0}.SkiaSharp*' },
  @{ Target = 'skiagpu'; Label = 'SkiaSharp GPU'; Tfm = 'net10.0'; Filter = '*.{0}.*'; Suites = @('FillPolygon', 'DrawText', 'DrawShapes', 'MapRender', 'UiFrame', 'Processing', 'LargeImages', 'Throughput') },
  # Whole pictures on the GPU.
  @{ Target = 'sdmgpu'; Label = 'SDM Full'; Tfm = 'net8.0'; Filter = '*.{0}.*'; Options = @('--gpu', 'full'); Suites = @('FillPolygon', 'DrawText', 'DrawShapes', 'MapRender', 'UiFrame', 'Processing', 'LargeImages', 'Throughput') }
)
foreach ($r in $runners) {
  $r.Dll = Join-Path $root "bench\bin\$($r.Target)\Release\$($r.Tfm)\DrawingBenchmarks.dll"
  if ($r.Label -in 'SDM GPU', 'SDM Full') { continue }
  Write-Host "Building the $($r.Target) runner"
  & dotnet build bench/System.Drawing.Benchmarks.csproj -c Release "-p:BenchTarget=$($r.Target)" --nologo -v q
  if ($LASTEXITCODE -ne 0) { Fail "The $($r.Target) build failed." }
}
$sdm = $runners[0].Dll
$progpu = $runners[3].Dll
$skiaGpu = $runners[5].Dll

# --- Meta ---------------------------------------------------------------------------------------------------------
if (Test-Path $parts) { Remove-Item $parts -Recurse -Force }
New-Item -ItemType Directory -Force $parts | Out-Null
$info = & dotnet $progpu progpu-info
if ($LASTEXITCODE -ne 0) { $info | Write-Host; Fail "ProGPU did not start." }
$sdmInfo = & dotnet $sdm sdmgpu-info
$skiaInfo = & dotnet $skiaGpu skiagpu-info
if ($LASTEXITCODE -ne 0) { $skiaInfo | Write-Host; Fail "SkiaSharp did not start on the GPU." }
$cpu = (Get-CimInstance Win32_Processor | Select-Object -First 1).Name
$os = Get-CimInstance Win32_OperatingSystem
$gpus = (Get-CimInstance Win32_VideoController | ForEach-Object { "$($_.Name), driver $($_.DriverVersion)" }) -join '; '
$runtime = & dotnet --list-runtimes | Where-Object { $_ -match '^Microsoft\.NETCore\.App ' } | Select-Object -Last 1
$meta = Join-Path $out 'meta.txt'
@(
  ($sdmInfo | Select-Object -Last 1),
  ($info | Select-Object -Last 1),
  ($skiaInfo | Select-Object -Last 1),
  "machine:  $cpu, $([Environment]::ProcessorCount) logical cores, $($os.Caption) $($os.Version)",
  "gpus:     $gpus",
  "runtime:  $(($runtime -split ' ')[0..1] -join ' ') (every engine)",
  "commit:   $(& git rev-parse HEAD)",
  "run:      tools/run-progpu.ps1 -Backend $Backend, $(Get-Date -Format 'yyyy-MM-dd HH:mm')"
) | Set-Content $meta
Get-Content $meta

# --- Suites -------------------------------------------------------------------------------------------------------
function Invoke-Runner([string] $dll, [string[]] $arguments, [string] $log) {
  $quoted = @($dll) + $arguments | ForEach-Object { '"' + $_ + '"' }
  $p = Start-Process dotnet -ArgumentList $quoted -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
  $null = $p.Handle
  if (-not $p.WaitForExit($SuiteTimeout * 1000)) {
    $p.Kill()
    $p.WaitForExit()
    Write-Host "  (stopped after $SuiteTimeout s; see $log)" -ForegroundColor Yellow
  }
  elseif ($p.ExitCode -ne 0) {
    Write-Host "  (exited with $($p.ExitCode); see $log)" -ForegroundColor Yellow
  }
}

foreach ($s in $Suites) {
  foreach ($r in $runners) {
    if ($r.Suites -and $r.Suites -notcontains $s) { continue }
    Write-Host "run: $($r.Label) / $s"
    $name = "$($r.Label -replace '[ +]', '')-$s"
    Invoke-Runner $r.Dll (@('run', '--label', $r.Label, '--out', (Join-Path $parts $name)) + @($r.Options | Where-Object { $_ }) + @($r.Filter -f $s)) (Join-Path $parts "$name.log")
  }
}
$files = Get-ChildItem $parts -Recurse -Filter 'results-*.json' | ForEach-Object { $_.FullName }
if (-not $files) { Fail "No results." }
& dotnet $sdm report --out $out --meta $meta @files

# --- Outputs, to compare by eye -----------------------------------------------------------------------------------
if (-not $SkipCheck) {
  foreach ($r in $runners) {
    Write-Host "check: $($r.Label)"
    $name = $r.Label -replace '[ +]', ''
    Invoke-Runner $r.Dll (@('check', '--save', (Join-Path $out "check\$name")) + @($r.Options | Where-Object { $_ }) + @('DrawText.', 'DrawShapes.', 'MapRender.', 'UiFrame.', 'Processing.', 'LargeImages.')) (Join-Path $out "check-$name.log")
  }
}
Write-Host "Report: $out\report.md" -ForegroundColor Green
