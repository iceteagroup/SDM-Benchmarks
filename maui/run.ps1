# Times MAUI-NT windows on Windows: today's MAUI-NT (old) against the one that shows them from the GPU (new).
# Everything stays in the folder -Root. Usage: run.ps1 -Root <folder> -Step build|check|time
param([string]$Root, [string]$Step)
$here = $PSScriptRoot; New-Item -ItemType Directory -Force $Root | Out-Null; Set-Location $Root; $Root = (Get-Location).Path
$env:NUGET_PACKAGES = "$Root\packages"; $branch = 'claude/project-thread-jt3d8x'; $size = '1600', '900'
function Run { & $args[0] $args[1..99]; if ($LASTEXITCODE) { throw "$args failed" } }
switch ($Step) {
  'build' {
    if (!(Test-Path sdm)) {
      Run git clone -q -b $branch https://github.com/iceteagroup/System.Drawing.Managed sdm
      Run git -C sdm checkout -q f3bf464
      Run git -C sdm apply --ignore-whitespace "$here\sdm.patch"
    }
    if (!(Test-Path maui)) { Run git clone -q --depth 1 --no-single-branch -c core.longpaths=true -b $branch https://github.com/iceteagroup/MAUI-NT maui }
    Run dotnet pack sdm/System.Drawing.Managed.csproj -c Release -v q "-p:Version=99.0.4" "-p:TargetFrameworks=net10.0" -o "$Root\feed"
    Run dotnet build sdm/Gpu/System.Drawing.Managed.Gpu.csproj -c Release -v q -f net8.0
    Run dotnet build sdm/Gpu/System.Drawing.Managed.Gpu.csproj "-t:FetchWgpuNative" "-p:SdmWgpuNative=host" -v q -f net8.0
    foreach ($side in 'new', 'old') {
      Run git -C maui checkout -q $(if ($side -eq 'new') { "origin/$branch" } else { 'origin/main' })
      git -C maui log -1 --format="$side maui %h %s"
      New-Item -ItemType Directory -Force maui/samples/_gpuwin | Out-Null
      Copy-Item "$here\window.csproj", "$here\Program.cs" maui/samples/_gpuwin/
      Run dotnet build maui/src/Controls/src/Build.Tasks/Controls.Build.Tasks.csproj -c Release -v q
      Run dotnet build maui/samples/_gpuwin/window.csproj -c Release -v q "-p:RestoreAdditionalProjectSources=$Root\feed" "-p:SdmGpu=$Root\sdm\Gpu\bin\Release\net8.0\System.Drawing.Managed.Gpu.dll"
      if (Test-Path $side) { Remove-Item -Recurse $side }
      Copy-Item -Recurse maui/artifacts/bin/window/Release/net10.0 $side
      Copy-Item (Get-ChildItem sdm/Gpu/bin/wgpu-native -Recurse -Filter wgpu_native.dll | Select-Object -First 1).FullName $side
    }
  }
  'check' { $(foreach ($m in 'Off', 'Full') { dotnet new/MauiNt.Tests.dll $m $size shots 2>&1 }) | Out-File check.txt -Encoding utf8 }
  'time' {
    $(foreach ($r in 'old Off', 'new Off', 'old Full', 'new Full', 'new Full', 'old Full', 'new Off', 'old Off') {
      $side, $m = $r.Split(' '); "== $side"; dotnet $side/MauiNt.Tests.dll $m $size 2>&1 }) | Out-File result.txt -Encoding utf8
  }
}
