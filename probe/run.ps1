# Builds and runs the text-measuring probe (probe/README.md) on Windows, writing probe/out:
#   env.json                     Windows, GDI+ (gdiplus.dll), DirectWrite, Chromium versions, font smoothing per phase
#   gdi-asis.json, chrome.json   GDI+ and Chromium measurements with the runner's font smoothing as it is
#   gdi-<mode>.json, chrome-<mode>.json
#                                the same after SPI_SETFONTSMOOTHINGTYPE for the current user: mode "cleartype"
#                                (type 2), or "standard" (type 1) when the runner already uses ClearType
#   smoothing-*.json, fonts.json, *.log
# Needs .NET 8 and Node with require('playwright') resolvable (NODE_PATH) and its Chromium installed.
# Every step runs even when an earlier one failed; the script exits 1 if any failed.

$ErrorActionPreference = 'Continue'
$probe = $PSScriptRoot
$out = Join-Path $probe 'out'
$cases = Join-Path $probe 'cases.json'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$failed = @()
$steps = [ordered]@{}

function Step([string]$name, [scriptblock]$body) {
    Write-Host "== $name"
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $global:LASTEXITCODE = 0
    try { & $body } catch { Write-Host "ERROR: $_"; $global:LASTEXITCODE = 1 }
    $code = $LASTEXITCODE
    $script:steps[$name] = [ordered]@{ seconds = [math]::Round($sw.Elapsed.TotalSeconds, 1); exitCode = $code }
    if ($code -ne 0) { Write-Host "FAILED: $name (exit $code)"; $script:failed += $name }
    Write-Host ("   {0:F1} s" -f $sw.Elapsed.TotalSeconds)
}

$gdiProject = Join-Path $probe 'gdi/GdiProbe.csproj'
$gdiDll = Join-Path $probe 'gdi/bin/Release/net8.0-windows/GdiProbe.dll'
$chromeScript = Join-Path $probe 'chrome/probe.js'
function Gdi { & dotnet $gdiDll @args }

Step 'build gdi' { dotnet build $gdiProject -c Release --nologo }
Step 'env' { Gdi env (Join-Path $out 'env-gdi.json') }
Step 'smoothing before' { Gdi smoothing (Join-Path $out 'smoothing-before.json') }

Step 'fonts' {
    $files = Get-ChildItem "$env:WINDIR\Fonts" -File | Sort-Object Name | ForEach-Object { [ordered]@{ name = $_.Name; bytes = $_.Length } }
    $reg = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts'
    $names = [ordered]@{}
    foreach ($p in $reg.PSObject.Properties) { if ($p.Name -notlike 'PS*') { $names[$p.Name] = "$($p.Value)" } }
    $links = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\FontLink\SystemLink' -ErrorAction SilentlyContinue
    $systemLink = [ordered]@{}
    if ($links) { foreach ($p in $links.PSObject.Properties) { if ($p.Name -notlike 'PS*') { $systemLink[$p.Name] = @($p.Value) } } }
    $subst = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\FontSubstitutes' -ErrorAction SilentlyContinue
    $substitutes = [ordered]@{}
    if ($subst) { foreach ($p in $subst.PSObject.Properties) { if ($p.Name -notlike 'PS*') { $substitutes[$p.Name] = "$($p.Value)" } } }
    [ordered]@{ files = $files; registry = $names; systemLink = $systemLink; substitutes = $substitutes } |
        ConvertTo-Json -Depth 6 -Compress | Set-Content -Encoding utf8 (Join-Path $out 'fonts.json')
}

# Phase 1: as the runner is.
Step 'gdi asis' { Gdi measure $cases (Join-Path $out 'gdi-asis.json') asis 2>&1 | Tee-Object (Join-Path $out 'gdi-asis.log') }
Step 'chrome asis' { node $chromeScript $cases (Join-Path $out 'chrome.json') asis 2>&1 | Tee-Object (Join-Path $out 'chrome.log') }

# Phase 2: ClearType on (or standard smoothing when ClearType is already on), in new processes.
$mode = 'cleartype'; $type = 2
try {
    $before = Get-Content (Join-Path $out 'smoothing-before.json') -Raw | ConvertFrom-Json
    if ($before.spi.SPI_GETFONTSMOOTHINGTYPE -eq 2) { $mode = 'standard'; $type = 1 }
} catch { Write-Host "could not read smoothing-before.json: $_" }
Write-Host "second phase: $mode (SPI_SETFONTSMOOTHINGTYPE=$type)"
$setFile = Join-Path $out "smoothing-set-$mode.json"
Step "set smoothing $mode" {
    # SPIF_SENDCHANGE broadcasts WM_SETTINGCHANGE: bounded so that a hung broadcast cannot stall the job.
    $p = Start-Process dotnet -ArgumentList @("`"$gdiDll`"", 'set-smoothing', $type, "`"$setFile`"") -NoNewWindow -PassThru
    $null = $p.Handle  # keeps ExitCode readable after the exit
    if (-not $p.WaitForExit(120000)) { $p.Kill(); Write-Host 'set-smoothing timed out'; $global:LASTEXITCODE = 1 }
    else { $global:LASTEXITCODE = $p.ExitCode }
}
$changed = $false
try { $changed = [bool](Get-Content $setFile -Raw | ConvertFrom-Json).changed } catch { }
Write-Host "smoothing changed: $changed"
if ($changed) {
    Step "gdi $mode" { Gdi measure $cases (Join-Path $out "gdi-$mode.json") $mode 2>&1 | Tee-Object (Join-Path $out "gdi-$mode.log") }
    Step "chrome $mode" { node $chromeScript $cases (Join-Path $out "chrome-$mode.json") $mode 2>&1 | Tee-Object (Join-Path $out "chrome-$mode.log") }
} else {
    Write-Host "font smoothing could not be changed: no second phase (see $setFile)"
}
Step 'smoothing after' { Gdi smoothing (Join-Path $out 'smoothing-after.json') }

# env.json: the versions and the settings of each phase.
Step 'env.json' {
    function ReadJson($name) {
        $f = Join-Path $out $name
        if (-not (Test-Path $f)) { return $null }
        try { Get-Content $f -Raw | ConvertFrom-Json } catch { "unreadable: $_" }
    }
    $chrome = ReadJson 'chrome.json'
    $os = try { Get-CimInstance Win32_OperatingSystem -ErrorAction Stop } catch { $null }
    $info = [ordered]@{
        generated = (Get-Date).ToUniversalTime().ToString('o')
        windows = [ordered]@{ caption = $os.Caption; version = $os.Version; build = $os.BuildNumber; image = $env:ImageOS; imageVersion = $env:ImageVersion }
        gdi = ReadJson 'env-gdi.json'
        gdiplusFile = (Get-Item "$env:WINDIR\System32\gdiplus.dll" -ErrorAction SilentlyContinue).VersionInfo.FileVersion
        dwriteFile = (Get-Item "$env:WINDIR\System32\DWrite.dll" -ErrorAction SilentlyContinue).VersionInfo.FileVersion
        chromium = if ($chrome) { [ordered]@{ version = $chrome.browserVersion; channel = $chrome.channel; userAgent = $chrome.userAgent; playwright = $chrome.playwrightVersion } } else { $null }
        node = (& node --version)
        dotnet = (& dotnet --version)
        smoothingBefore = ReadJson 'smoothing-before.json'
        secondPhase = [ordered]@{ mode = $mode; requestedType = $type; changed = $changed; set = ReadJson "smoothing-set-$mode.json" }
        smoothingAfter = ReadJson 'smoothing-after.json'
        files = @(Get-ChildItem $out -File | Sort-Object Name | ForEach-Object { [ordered]@{ name = $_.Name; bytes = $_.Length } })
        steps = $script:steps
        failed = $script:failed
    }
    $info | ConvertTo-Json -Depth 12 | Set-Content -Encoding utf8 (Join-Path $out 'env.json')
}

Get-ChildItem $out | Format-Table Name, Length -AutoSize | Out-String | Write-Host
if ($failed.Count -gt 0) { Write-Host "failed steps: $($failed -join ', ')"; exit 1 }
exit 0
