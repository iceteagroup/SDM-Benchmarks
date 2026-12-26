<#
.SYNOPSIS
  Builds and runs the GPU measuring program (gpu-spike/README.md) on this machine: pixel comparison, then CPU and GPU times, in
  out/gpu-spike/. Takes about six minutes; leave the machine idle meanwhile.

.PARAMETER Backend
  d3d12 (default) or vulkan.

.PARAMETER Seconds
  The measuring time per case and path (default 2).

.PARAMETER Cases
  Optional text: only the cases whose name contains it.
#>
param(
  [ValidateSet('d3d12', 'vulkan')] [string] $Backend = 'd3d12',
  [double] $Seconds = 2,
  [string] $Cases = ''
)

$root = Split-Path $PSScriptRoot -Parent
$out = Join-Path $root 'out\gpu-spike'
$bin = Join-Path $root 'gpu-spike\bin\run'
$culture = [Globalization.CultureInfo]::InvariantCulture
function Fail([string] $message) { Write-Host $message -ForegroundColor Red; exit 1 }

# --- wgpu-native ----------------------------------------------------------------------------------------------------
$zip = Join-Path $root 'out\wgpu-windows-x86_64-msvc-release-v29.0.1.1.zip'
$hash = '7e67d7445c42aeb85e30f88930fd8d7d83ee769e3390aeb1ada75ebf3cf78132'
New-Item -ItemType Directory -Force $out | Out-Null
if (-not (Test-Path $zip)) {
  [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
  $ProgressPreference = 'SilentlyContinue'
  Invoke-WebRequest 'https://github.com/gfx-rs/wgpu-native/releases/download/v29.0.1.1/wgpu-windows-x86_64-msvc-release.zip' -OutFile $zip -UseBasicParsing
}
if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne $hash) { Fail "Unexpected contents: $zip" }

& dotnet build (Join-Path $root 'gpu-spike\GpuSpike.csproj') -c Release -o $bin --nologo -v q
if ($LASTEXITCODE -ne 0) { Fail 'The build failed.' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
  $entry = $archive.Entries | Where-Object { $_.FullName -eq 'lib/wgpu_native.dll' }
  [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $bin 'wgpu_native.dll'), $true)
}
finally { $archive.Dispose() }

# --- Machine --------------------------------------------------------------------------------------------------------
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1
$os = Get-CimInstance Win32_OperatingSystem
$gpus = (Get-CimInstance Win32_VideoController | ForEach-Object { "$($_.Name), driver $($_.DriverVersion)" }) -join '; '
@(
  "machine:  $($cpu.Name), $($cpu.NumberOfCores) cores, $([Environment]::ProcessorCount) logical; $($os.Caption) $($os.Version)",
  "gpus:     $gpus",
  "commit:   $(& git -C $root rev-parse HEAD)",
  "run:      tools/run-gpu-spike.ps1 -Backend $Backend -Seconds $($Seconds.ToString($culture)), $(Get-Date -Format 'yyyy-MM-dd HH:mm')"
) | Tee-Object (Join-Path $out 'meta.txt')

$options = @('--backend', $Backend, '--out', $out, '--seconds', $Seconds.ToString($culture))
if ($Cases) { $options += @('--cases', $Cases) }
$dll = Join-Path $bin 'GpuSpike.dll'
& dotnet $dll check @options
$check = $LASTEXITCODE
& dotnet $dll bench @options
if ($LASTEXITCODE -ne 0) { Fail 'The measurement failed.' }
if ($check -ne 0) { Fail 'The pixels differ by more than one level.' }
Write-Host "Report: $out\bench.md" -ForegroundColor Green
