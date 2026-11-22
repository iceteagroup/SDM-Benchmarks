# Copyright (c) Ice Tea Group LLC.
# Runs the 13 scenarios three ways on this machine and writes out/report.md:
#   GDI+        System.Drawing.Common (gdiplus/), Windows only; the 3 SVG cases are n/a (GDI+ cannot load SVG)
#   SDM native  System.Drawing.Managed from lib/sdm/ on .NET 8 (native/), one thread (DisableParallelRendering)
#   SDM WASM    the same SDM in headless Chromium, compiled ahead of time to WebAssembly (web/)
# Both console runners run three times with DOTNET_TieredCompilation=0; each case keeps the fastest median.
# Also writes out/screen-aot.png (full page of the browser run), out/aot.log and the raw TSVs
# (name, median ms, first-run ms, pixel hash).
#
# Needs: the .NET 8 SDK (or later) with the .NET 8 WebAssembly workload (wasm-tools on SDK 8, wasm-tools-net8 on later
# SDKs), Node with Playwright and its Chromium (NODE_PATH pointing at the global modules if installed globally), Python 3.
# -Interpreter publishes without AOT (quick check of the page; the report column is then the interpreter).
param([switch]$Interpreter)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$out = Join-Path $here 'out'
if (Test-Path $out) { Remove-Item -Recurse -Force $out }
New-Item -ItemType Directory $out | Out-Null

function Check { if ($LASTEXITCODE -ne 0) { throw "exit code $LASTEXITCODE" } }

# TSV lines "name<TAB>median<TAB>first<TAB>hash" to an ordered name -> fields map.
function Read-Tsv($path) {
  $map = [ordered]@{}
  foreach ($l in Get-Content $path) { $c = $l -split "`t"; if ($c.Count -ge 2) { $map[$c[0]] = $c } }
  return $map
}

function Ms($v) { return $v -as [double] } # $null for ERROR, n/a, missing
function Fmt($v) { if ($null -eq $v) { return 'n/a' } if ($v -lt 9.95) { return $v.ToString('0.0') } return $v.ToString('0') }

# Builds a console runner, runs it three times and writes $out/<name>.txt with the fastest median of each case.
function Run-Console($project, $assembly = $project) {
  Write-Host "== $project"
  dotnet build "$here/$project/$project.csproj" -c Release -o "$out/$project" --nologo -v q; Check
  $env:DOTNET_TieredCompilation = '0'
  $runs = foreach ($i in 1..3) {
    dotnet "$out/$project/$assembly.dll" | Set-Content "$out/$project-$i.txt"; Check
    , (Read-Tsv "$out/$project-$i.txt")
  }
  Remove-Item Env:DOTNET_TieredCompilation
  $lines = foreach ($k in $runs[0].Keys) {
    $c = $runs[0][$k].Clone()
    $times = @($runs | ForEach-Object { Ms $_[$k][1] } | Where-Object { $null -ne $_ })
    if ($times.Count) { $c[1] = ($times | Measure-Object -Minimum).Minimum.ToString('0.00') }
    $c -join "`t"
  }
  $lines | Set-Content "$out/$project.txt"
}

Run-Console gdiplus gdiplus-runner
Run-Console native

$mode = if ($Interpreter) { 'interpreter' } else { 'AOT' }
Write-Host "== WebAssembly publish ($mode)"
dotnet publish "$here/web/web.csproj" -c Release "-p:RunAOTCompilation=$(-not $Interpreter)" -o "$out/web" --nologo -v q; Check
$www = "$out/web/wwwroot"
Copy-Item "$out/native.txt" "$www/native.txt"
Copy-Item "$out/gdiplus.txt" "$www/gdiplus.txt"

Write-Host "== browser run"
$server = Start-Process python -ArgumentList "`"$here/serve.py`"", 8092, "`"$www`"" -PassThru `
  -RedirectStandardOutput "$out/server.log" -RedirectStandardError "$out/server-err.log"
try {
  Start-Sleep 2
  node "$here/runbrowser.js" "http://localhost:8092/index.html?mode=$mode" "$out/aot.log" "$out/screen-aot.png"; Check
}
finally { Stop-Process $server -ErrorAction SilentlyContinue }
$log = @(Get-Content "$out/aot.log")
$start = [array]::IndexOf($log, 'SDM-WASM-RESULT'); $end = [array]::IndexOf($log, 'SDM-WASM-END')
if ($start -lt 0 -or $end -lt $start) { $log | Write-Host; throw 'the browser run did not finish' }
$log[($start + 1)..($end - 1)] | Where-Object { $_ -match "`t" } | Set-Content "$out/aot.txt"

Write-Host "== report"
$g = Read-Tsv "$out/gdiplus.txt"; $n = Read-Tsv "$out/native.txt"; $w = Read-Tsv "$out/aot.txt"
$cpu = if ($IsWindows) { (Get-CimInstance Win32_Processor | Select-Object -First 1).Name } else { 'unknown CPU' }
$gdip = if ($IsWindows) { (Get-Item "$env:SystemRoot\System32\gdiplus.dll").VersionInfo.FileVersion } else { '-' }
$sdm = (Get-Content "$here/lib/sdm/BUILD.txt" | Where-Object { $_ -match '^(branch|commit):' }) -join ', '
$browser = ($log | Where-Object { $_ -like 'SDM-WASM start*' }) -replace '^SDM-WASM start: ', ''
$r = @(
  '# GDI+ vs System.Drawing.Managed native vs System.Drawing.Managed in the browser',
  '',
  "Machine: $cpu, $([Environment]::ProcessorCount) logical cores, $([Environment]::OSVersion.VersionString); .NET SDK $(dotnet --version); gdiplus.dll $gdip; SDM $sdm.",
  "Browser: headless Chromium, WebAssembly $mode, SIMD on ($browser).",
  '',
  'Median ms per operation. GDI+ and SDM native: one thread, DOTNET_TieredCompilation=0, fastest median of 3 runs.',
  'GDI+ cannot load SVG (n/a). The metafile case on GDI+ includes taking the reference HDC.',
  '',
  "| Case | GDI+ | SDM native | SDM WASM $mode | $mode vs GDI+ |",
  '|---|---:|---:|---:|---:|'
)
$tg = 0; $tn = 0; $tw = 0; $count = 0
foreach ($k in $w.Keys) {
  $vg = Ms $g[$k][1]; $vn = Ms $n[$k][1]; $vw = Ms $w[$k][1]
  $ratio = if ($vg -and $null -ne $vw) { '{0:0.0}×' -f ($vw / $vg) } else { 'n/a' }
  $r += "| $k | $(Fmt $vg) | $(Fmt $vn) | $(Fmt $vw) | $ratio |"
  if ($null -ne $vg -and $null -ne $vn -and $null -ne $vw) { $tg += $vg; $tn += $vn; $tw += $vw; $count++ }
}
$r += "| **Total of the $count cases all three ran** | **$(Fmt $tg)** | **$(Fmt $tn)** | **$(Fmt $tw)** | **$('{0:0.0}×' -f ($tw / $tg))** |"
$r | Set-Content "$out/report.md"
$r | Write-Host
