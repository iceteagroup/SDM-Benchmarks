# Times WPF-NT windows on Windows: today's WPF-NT (old) against the one that shows them from the GPU (new).
# old and new are main before and after the pull request; SDM and its GPU package come from nuget.org.
# Everything stays in the folder -Root. Usage: run.ps1 -Root <folder> -Step build|check|time
param([string]$Root, [string]$Step)
$here = $PSScriptRoot; New-Item -ItemType Directory -Force $Root | Out-Null; Set-Location $Root; $Root = (Get-Location).Path
$env:NUGET_PACKAGES = "$Root\packages"; $commit = '25db7ddd5c44dfe52759ba4be709dd184cef3225'; $sdm = '4.2.1-beta.19'; $size = '1600', '900'
function Run { & $args[0] $args[1..99]; if ($LASTEXITCODE) { throw "$args failed" } }
switch ($Step) {
  'build' {
    if (!(Test-Path wpf)) {
      Run git init -q wpf; Run git -C wpf config core.longpaths true
      Run git -C wpf fetch -q --depth 2 https://github.com/iceteagroup/WPF-NT $commit
    }
    foreach ($side in 'new', 'old') {
      Run git -C wpf checkout -q $(if ($side -eq 'new') { $commit } else { "$commit^1" })
      git -C wpf log -1 --format="$side wpf %h %s"
      New-Item -ItemType Directory -Force wpf/samples/_gpuwin | Out-Null
      Copy-Item "$here\window.csproj", "$here\Program.cs" wpf/samples/_gpuwin/
      Run dotnet restore wpf/src/Microsoft.DotNet.Wpf/src/PresentationBuildTasks/PresentationBuildTasks.csproj "-p:Platform=x64" -v q
      Run dotnet build wpf/samples/_gpuwin/window.csproj -c Release "-p:Platform=x64" -v q "-p:SystemDrawingNtVersion=$sdm" "-p:SdmGpuVersion=$sdm"
      if (Test-Path $side) { Remove-Item -Recurse $side }
      Copy-Item -Recurse wpf/artifacts/bin/window/x64/Release/net10.0 $side
    }
  }
  'check' { $(foreach ($m in 'Off', 'Full') { dotnet new/GpuWindow.dll $m $size shots 2>&1 }) | Out-File check.txt -Encoding utf8 }
  'time' {
    $(foreach ($r in 'old Off', 'new Off', 'old Full', 'new Full', 'new Full', 'old Full', 'new Off', 'old Off') {
      $side, $m = $r.Split(' '); "== $side"; dotnet $side/GpuWindow.dll $m $size 2>&1 }) | Out-File result.txt -Encoding utf8
  }
}
