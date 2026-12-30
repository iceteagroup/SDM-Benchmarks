#!/bin/sh
# Times forms with a title bar on macOS: today's WinForms-NT (old) against the one that shows them from the GPU (new).
# Everything stays in the folder given as $1. Usage: run-mac.sh <folder> build|check|time
set -e
here=$(cd "$(dirname "$0")" && pwd); mkdir -p "$1"; cd "$1"; root=$(pwd); export NUGET_PACKAGES="$root/packages" BORDER=Sizable
branch=claude/project-thread-jt3d8x
case $2 in
build)
  [ -d sdm ] || git clone -q --depth 1 -b $branch https://github.com/iceteagroup/System.Drawing.Managed sdm
  [ -d winforms ] || { git clone -q -b $branch https://github.com/iceteagroup/WinForms-NT winforms; }
  git -C sdm log -1 --format='sdm %h %s'
  [ -f feed/IceTeaGroup.SystemDrawing-NT.99.0.1.nupkg ] || dotnet pack sdm/System.Drawing.Managed.csproj -c Release -v q -p:Version=99.0.1 -p:TargetFrameworks=net10.0 -o "$root/feed"
  dotnet build sdm/Gpu/System.Drawing.Managed.Gpu.csproj -c Release -v q -f net8.0
  for side in new old; do
    if [ $side = new ]; then git -C winforms checkout -q $branch; else git -C winforms checkout -q origin/main; fi
    git -C winforms log -1 --format="$side winforms %h %s"
    mkdir -p winforms/tools/_gpuwin; cp "$here/window.csproj" "$here/Program.cs" winforms/tools/_gpuwin/
    dotnet build winforms/tools/_gpuwin/window.csproj -c Release -v q "-p:RestoreAdditionalProjectSources=$root/feed" -o "$root/$side"
    lib=$(find "$root/sdm/Gpu" "$root/packages" "$root/../win2/win/new" -name libwgpu_native.dylib 2>/dev/null | head -1); cp "$lib" "$root/$side/"
  done;;
check) : > check.txt; for m in Off Full; do dotnet new/MacSmoke.dll $m 1800 930 shots >> check.txt 2>&1; done;;
time) : > result.txt
  for r in "old Off" "new Off" "old Full" "new Full" "new Full" "old Full" "new Off" "old Off"; do
    set -- $r; echo "== $1" >> result.txt; dotnet $1/MacSmoke.dll $2 1800 930 >> result.txt 2>&1
  done;;
esac
