#!/bin/sh
# Times MAUI-NT windows on macOS: today's MAUI-NT (old) against the one that shows them from the GPU (new).
# Everything stays in the folder given as $1. Usage: run.sh <folder> build|check|time
set -e
here=$(cd "$(dirname "$0")" && pwd); mkdir -p "$1"; cd "$1"; root=$(pwd); export NUGET_PACKAGES="$root/packages"
branch=claude/project-thread-jt3d8x; size="1800 930"
case $2 in
build)
  if [ ! -d sdm ]; then
    git clone -q -b $branch https://github.com/iceteagroup/System.Drawing.Managed sdm
    git -C sdm checkout -q f3bf464; git -C sdm apply --ignore-whitespace "$here/sdm.patch"
  fi
  if [ ! -d maui ]; then
    git clone -q --depth 1 --no-single-branch -b $branch https://github.com/iceteagroup/MAUI-NT maui
  fi
  [ -f feed/IceTeaGroup.SystemDrawing-NT.99.0.5.nupkg ] || dotnet pack sdm/System.Drawing.Managed.csproj -c Release -v q -p:Version=99.0.5 -p:TargetFrameworks=net10.0 -o "$root/feed"
  dotnet build sdm/Gpu/System.Drawing.Managed.Gpu.csproj -c Release -v q -f net8.0
  dotnet build sdm/Gpu/System.Drawing.Managed.Gpu.csproj -t:FetchWgpuNative -p:SdmWgpuNative=host -v q -f net8.0
  for side in new old; do
    if [ $side = new ]; then git -C maui checkout -q origin/$branch; else git -C maui checkout -q origin/main; fi
    git -C maui log -1 --format="$side maui %h %s"
    mkdir -p maui/samples/_gpuwin; cp "$here/window.csproj" "$here/Program.cs" maui/samples/_gpuwin/
    dotnet build maui/src/Controls/src/Build.Tasks/Controls.Build.Tasks.csproj -c Release -v q
    dotnet build maui/samples/_gpuwin/window.csproj -c Release -v q "-p:RestoreAdditionalProjectSources=$root/feed" "-p:SdmGpu=$root/sdm/Gpu/bin/Release/net8.0/System.Drawing.Managed.Gpu.dll"
    rm -rf "$side"; cp -R maui/artifacts/bin/window/Release/net10.0 "$side"
    cp "$(find sdm/Gpu/bin/wgpu-native -name libwgpu_native.dylib | head -1)" "$side/"
  done;;
check) : > check.txt; for m in Off Full; do dotnet new/MauiNt.Tests.dll $m $size shots >> check.txt 2>&1; done;;
time) : > result.txt
  for r in "old Off" "new Off" "old Full" "new Full" "new Full" "old Full" "new Off" "old Off"; do
    set -- $r; echo "== $1" >> result.txt; dotnet $1/MauiNt.Tests.dll $2 $size >> result.txt 2>&1
  done;;
esac
