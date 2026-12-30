#!/bin/sh
# Times WPF-NT windows on macOS: today's WPF-NT (old) against the one that shows them from the GPU (new).
# old and new are main before and after the pull request; SDM and its GPU package come from nuget.org.
# Everything stays in the folder given as $1. Usage: run.sh <folder> build|check|time
set -e
here=$(cd "$(dirname "$0")" && pwd); mkdir -p "$1"; cd "$1"; root=$(pwd); export NUGET_PACKAGES="$root/packages"
commit=25db7ddd5c44dfe52759ba4be709dd184cef3225 sdm=4.2.1-beta.19; size="1800 930"; cpu=arm64
case $2 in
build)
  if [ ! -d wpf ]; then
    git init -q wpf; git -C wpf fetch -q --depth 2 https://github.com/iceteagroup/WPF-NT $commit
  fi
  for side in new old; do
    if [ $side = new ]; then git -C wpf checkout -q $commit; else git -C wpf checkout -q $commit^1; fi
    git -C wpf log -1 --format="$side wpf %h %s"
    mkdir -p wpf/samples/_gpuwin; cp "$here/window.csproj" "$here/Program.cs" wpf/samples/_gpuwin/
    dotnet restore wpf/src/Microsoft.DotNet.Wpf/src/PresentationBuildTasks/PresentationBuildTasks.csproj -p:Platform=$cpu -v q
    dotnet build wpf/samples/_gpuwin/window.csproj -c Release -p:Platform=$cpu -v q -p:SystemDrawingNtVersion=$sdm -p:SdmGpuVersion=$sdm
    rm -rf "$side"; cp -R wpf/artifacts/bin/window/$cpu/Release/net10.0 "$side"
  done;;
check) : > check.txt; for m in Off Full; do dotnet new/GpuWindow.dll $m $size shots >> check.txt 2>&1; done;;
time) : > result.txt
  for r in "old Off" "new Off" "old Full" "new Full" "new Full" "old Full" "new Off" "old Off"; do
    set -- $r; echo "== $1" >> result.txt; dotnet $1/GpuWindow.dll $2 $size >> result.txt 2>&1
  done;;
esac
