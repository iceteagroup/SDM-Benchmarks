# Times MAUI-NT windows on Windows: today's MAUI-NT (old) against the one that shows them from the GPU (new).
# old and new are main before and after the pull request; SDM and its GPU package come from nuget.org.
# Everything stays in the folder -Root. Usage: run.ps1 -Root <folder> -Step build|check|time
param([string]$Root, [string]$Step)
$here = $PSScriptRoot; New-Item -ItemType Directory -Force $Root | Out-Null; Set-Location $Root; $Root = (Get-Location).Path
$env:NUGET_PACKAGES = "$Root\packages"; $commit = '7065ba5a20a13457d6294cfcda4e1f164198b215'; $sdm = '4.2.1-beta.19'; $size = '1600', '900'
function Run { & $args[0] $args[1..99]; if ($LASTEXITCODE) { throw "$args failed" } }
switch ($Step) {
  'build' {
    if (!(Test-Path maui)) {
      Run git init -q maui; Run git -C maui config core.longpaths true
      Run git -C maui fetch -q --depth 2 https://github.com/iceteagroup/MAUI-NT $commit
    }
    foreach ($side in 'new', 'old') {
      Run git -C maui checkout -q $(if ($side -eq 'new') { $commit } else { "$commit^1" })
      git -C maui log -1 --format="$side maui %h %s"
      New-Item -ItemType Directory -Force maui/samples/_gpuwin | Out-Null
      Copy-Item "$here\window.csproj", "$here\Program.cs" maui/samples/_gpuwin/
      Run dotnet build maui/src/Controls/src/Build.Tasks/Controls.Build.Tasks.csproj -c Release -v q
      Run dotnet build maui/samples/_gpuwin/window.csproj -c Release -v q "-p:SystemDrawingNtVersion=$sdm" "-p:SdmGpuVersion=$sdm"
      if (Test-Path $side) { Remove-Item -Recurse $side }
      Copy-Item -Recurse maui/artifacts/bin/window/Release/net10.0 $side
    }
  }
  'check' { $(foreach ($m in 'Off', 'Full') { dotnet new/MauiNt.Tests.dll $m $size shots 2>&1 }) | Out-File check.txt -Encoding utf8 }
  'time' {
    $(foreach ($r in 'old Off', 'new Off', 'old Full', 'new Full', 'new Full', 'old Full', 'new Off', 'old Off') {
      $side, $m = $r.Split(' '); "== $side"; dotnet $side/MauiNt.Tests.dll $m $size 2>&1 }) | Out-File result.txt -Encoding utf8
  }
}
