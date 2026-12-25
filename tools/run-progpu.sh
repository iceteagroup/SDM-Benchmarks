#!/usr/bin/env bash
# Runs ProGPU (its System.Drawing.Common package) against SDM and SkiaSharp on this Linux machine and writes one report
# (out/progpu/report.md, report.html) plus the rendered outputs of SDM and ProGPU (out/progpu/check).
#
#   tools/run-progpu.sh                          # the GPU, or Mesa's llvmpipe (software) if Vulkan finds no GPU
#   SUITES="UiFrame DrawText" tools/run-progpu.sh
#   SUITE_TIMEOUT=3600 tools/run-progpu.sh       # seconds per engine and suite (default 1800)
#
# Needs: the .NET 10 SDK (ProGPU targets net10.0; every engine runs on the newest installed runtime), Python 3 with Pillow
# (inputs), and a Vulkan driver (software: Ubuntu's mesa-vulkan-drivers and libvulkan1).
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/out/progpu"
SUITES=${SUITES:-"FillPolygon DrawText DrawShapes MapRender UiFrame Processing LoadResizeSave JpegDecode JpegEncode Throughput"}
SUITE_TIMEOUT=${SUITE_TIMEOUT:-1800}
mkdir -p "$OUT/parts"
rm -f "$OUT"/parts/*.json
cd "$ROOT/bench"

export BENCH_INPUTS=${BENCH_INPUTS:-$ROOT/bench/inputs}
export DOTNET_ROLL_FORWARD=LatestMajor
export XDG_RUNTIME_DIR=${XDG_RUNTIME_DIR:-/tmp}
[ -f "$BENCH_INPUTS/manifest.json" ] || python3 prepare.py "$BENCH_INPUTS"

declare -A dll
for t in progpu sdmdll comparators; do
  dotnet build System.Drawing.Benchmarks.csproj -c Release -p:BenchTarget=$t -nologo -v q
  dll[$t]="bin/$t/Release/net8.0/DrawingBenchmarks.dll"
done
dll[progpu]="bin/progpu/Release/net10.0/DrawingBenchmarks.dll"

dotnet "${dll[progpu]}" progpu-info | tee "$OUT/meta.txt"
{
  echo "cpu:      $(grep -m1 'model name' /proc/cpuinfo | cut -d: -f2- | xargs) ($(nproc) threads)"
  echo "runtime:  $(dotnet --list-runtimes | grep 'Microsoft.NETCore.App' | tail -1 | cut -d' ' -f1,2) (every engine)"
  echo "commit:   $(git rev-parse HEAD)"
} | tee -a "$OUT/meta.txt"

run() { # target, label, suite, filter
  echo "run: $2 / $3"
  timeout "$SUITE_TIMEOUT" dotnet "${dll[$1]}" run --label "$2" --out "$OUT/parts/$1-$3" "$4" > "$OUT/parts/$1-$3.log" 2>&1 \
    || echo "  ($2 / $3 exited with $?; see $OUT/parts/$1-$3.log)"
}
for s in $SUITES; do
  run sdmdll "SDM new" "$s" "*.$s.*"
  run progpu "ProGPU" "$s" "*.$s.*"
  run comparators "Comparators" "$s" "*.$s.SkiaSharp*"
done
dotnet "${dll[sdmdll]}" report --out "$OUT" --meta "$OUT/meta.txt" "$OUT"/parts/*/results-*.json

# The rendered outputs, to compare by eye.
for t in sdmdll progpu; do
  timeout "$SUITE_TIMEOUT" dotnet "${dll[$t]}" check --save "$OUT/check/$t" DrawText. DrawShapes. MapRender. UiFrame. Processing. > "$OUT/check-$t.log" 2>&1 || true
done
echo "Report: $OUT/report.md"
