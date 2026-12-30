#!/bin/sh
# Times MAUI-NT windows on macOS: today's MAUI-NT (old) against the one that shows them from the GPU (new).
# old and new are main before and after the pull request; SDM and its GPU package come from nuget.org.
# Everything stays in the folder given as $1. Usage: run.sh <folder> build|check|time
set -e
here=$(cd "$(dirname "$0")" && pwd); mkdir -p "$1"; cd "$1"; root=$(pwd); export NUGET_PACKAGES="$root/packages"
commit=7065ba5a20a13457d6294cfcda4e1f164198b215 sdm=4.2.1-beta.19; size="1800 930"
case $2 in
build)
  if [ ! -d maui ]; then
    git init -q maui; git -C maui fetch -q --depth 2 https://github.com/iceteagroup/MAUI-NT $commit
  fi
  for side in new old; do
    if [ $side = new ]; then git -C maui checkout -q $commit; else git -C maui checkout -q $commit^1; fi
    git -C maui log -1 --format="$side maui %h %s"
    mkdir -p maui/samples/_gpuwin; cp "$here/window.csproj" "$here/Program.cs" maui/samples/_gpuwin/
    dotnet build maui/src/Controls/src/Build.Tasks/Controls.Build.Tasks.csproj -c Release -v q
    dotnet build maui/samples/_gpuwin/window.csproj -c Release -v q -p:SystemDrawingNtVersion=$sdm -p:SdmGpuVersion=$sdm
    rm -rf "$side"; cp -R maui/artifacts/bin/window/Release/net10.0 "$side"
  done;;
check) : > check.txt; for m in Off Full; do dotnet new/MauiNt.Tests.dll $m $size shots >> check.txt 2>&1; done;;
time) : > result.txt
  for r in "old Off" "new Off" "old Full" "new Full" "new Full" "old Full" "new Off" "old Off"; do
    set -- $r; echo "== $1" >> result.txt; dotnet $1/MauiNt.Tests.dll $2 $size >> result.txt 2>&1
  done;;
esac
