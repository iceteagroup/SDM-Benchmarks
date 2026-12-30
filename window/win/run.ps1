# Times forms with a title bar on Windows: today's WinForms-NT (old) against the one that shows them from the GPU (new).
# old and new are main before and after the pull request; SDM and its GPU package come from nuget.org.
# Everything stays in the folder -Root. Usage: run.ps1 -Root <folder> -Step build|check|time
param([string]$Root, [string]$Step)
$here = $PSScriptRoot; New-Item -ItemType Directory -Force $Root | Out-Null; Set-Location $Root; $Root = (Get-Location).Path
$env:NUGET_PACKAGES = "$Root\packages"; $env:BORDER = 'Sizable'; $commit = 'e377f5c5ac5326fcbfdb4a52f9d941e2738b4922'; $sdm = '4.2.1-beta.19'
$size = '1600', '900'
function Run { & $args[0] $args[1..99]; if ($LASTEXITCODE) { throw "$args failed" } }
switch ($Step) {
  'build' {
    if (!(Test-Path winforms)) {
      Run git init -q winforms; Run git -C winforms config core.longpaths true
      Run git -C winforms fetch -q --depth 2 https://github.com/iceteagroup/WinForms-NT $commit
    }
    foreach ($side in 'new', 'old') {
      Run git -C winforms checkout -q $(if ($side -eq 'new') { $commit } else { "$commit^1" })
      git -C winforms log -1 --format="$side winforms %h %s"
      New-Item -ItemType Directory -Force winforms/tools/_gpuwin | Out-Null
      Copy-Item "$here\window.csproj", "$here\Program.cs" winforms/tools/_gpuwin/
      Run dotnet build winforms/tools/_gpuwin/window.csproj -c Release -v q "-p:SdmVersion=$sdm" "-p:SdmGpuVersion=$sdm" -o "$Root\$side"
    }
  }
  'check' { $(foreach ($m in 'Off', 'Full') { dotnet new/System.Windows.Forms.Win32.Tests.dll $m $size shots 2>&1 }) | Out-File check.txt -Encoding utf8 }
  'time' {
    $(foreach ($r in 'old Off', 'new Off', 'old Full', 'new Full', 'new Full', 'old Full', 'new Off', 'old Off') {
      $side, $m = $r.Split(' '); "== $side"; dotnet $side/System.Windows.Forms.Win32.Tests.dll $m $size 2>&1 }) | Out-File result.txt -Encoding utf8
  }
}
