#!/bin/sh
# Times forms with a title bar on macOS: today's WinForms-NT (old) against the one that shows them from the GPU (new).
# old and new are main before and after the pull request; SDM and its GPU package come from nuget.org.
# Everything stays in the folder given as $1. Usage: run-mac.sh <folder> build|check|time
set -e
here=$(cd "$(dirname "$0")" && pwd); mkdir -p "$1"; cd "$1"; root=$(pwd); export NUGET_PACKAGES="$root/packages" BORDER=Sizable
commit=e377f5c5ac5326fcbfdb4a52f9d941e2738b4922 sdm=4.2.1-beta.19
case $2 in
build)
  if [ ! -d winforms ]; then
    git init -q winforms; git -C winforms fetch -q --depth 2 https://github.com/iceteagroup/WinForms-NT $commit
  fi
  for side in new old; do
    if [ $side = new ]; then git -C winforms checkout -q $commit; else git -C winforms checkout -q $commit^1; fi
    git -C winforms log -1 --format="$side winforms %h %s"
    mkdir -p winforms/tools/_gpuwin; cp "$here/window.csproj" "$here/Program.cs" winforms/tools/_gpuwin/
    dotnet build winforms/tools/_gpuwin/window.csproj -c Release -v q -p:SdmVersion=$sdm -p:SdmGpuVersion=$sdm -o "$root/$side"
  done;;
check) : > check.txt; for m in Off Full; do dotnet new/MacSmoke.dll $m 1800 930 shots >> check.txt 2>&1; done;;
time) : > result.txt
  for r in "old Off" "new Off" "old Full" "new Full" "new Full" "old Full" "new Off" "old Off"; do
    set -- $r; echo "== $1" >> result.txt; dotnet $1/MacSmoke.dll $2 1800 930 >> result.txt 2>&1
  done;;
esac
