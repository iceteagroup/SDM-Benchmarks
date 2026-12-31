#!/usr/bin/env bash
# Runs SDM (released packages, on the CPU and with its GPU package), ProGPU (its System.Drawing.Common package) and
# SkiaSharp (CPU and GPU) on this Linux machine and writes one report (out/progpu/report.md, report.html) plus the
# rendered outputs (out/progpu/check).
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
SUITES=${SUITES:-"FillPolygon DrawText DrawShapes MapRender UiFrame Processing LargeImages LoadResizeSave JpegDecode JpegEncode Throughput"}
SUITE_TIMEOUT=${SUITE_TIMEOUT:-1800}
mkdir -p "$OUT/parts"
rm -f "$OUT"/parts/*.json
cd "$ROOT/bench"

export BENCH_INPUTS=${BENCH_INPUTS:-$ROOT/bench/inputs}
export DOTNET_ROLL_FORWARD=LatestMajor
export XDG_RUNTIME_DIR=${XDG_RUNTIME_DIR:-/tmp}
[ -f "$BENCH_INPUTS/manifest.json" ] || python3 prepare.py "$BENCH_INPUTS"

declare -A dll
for t in progpu sdmgpu comparators skiagpu; do
  dotnet build System.Drawing.Benchmarks.csproj -c Release -p:BenchTarget=$t -nologo -v q
  dll[$t]="bin/$t/Release/net8.0/DrawingBenchmarks.dll"
done
dll[progpu]="bin/progpu/Release/net10.0/DrawingBenchmarks.dll"
dll[skiagpu]="bin/skiagpu/Release/net10.0/DrawingBenchmarks.dll"

{
  dotnet "${dll[sdmgpu]}" sdmgpu-info | tail -1
  dotnet "${dll[progpu]}" progpu-info | tail -1
  dotnet "${dll[skiagpu]}" skiagpu-info | tail -1
  echo "cpu:      $(grep -m1 'model name' /proc/cpuinfo | cut -d: -f2- | xargs) ($(nproc) threads)"
  echo "runtime:  $(dotnet --list-runtimes | grep 'Microsoft.NETCore.App' | tail -1 | cut -d' ' -f1,2) (every engine)"
  echo "commit:   $(git rev-parse HEAD)"
} | tee "$OUT/meta.txt"

run() { # target, label, suite, filter, options
  local name="${2// /-}-$3"
  echo "run: $2 / $3"
  timeout "$SUITE_TIMEOUT" dotnet "${dll[$1]}" run --label "$2" --out "$OUT/parts/$name" "${@:5}" "$4" > "$OUT/parts/$name.log" 2>&1 \
    || echo "  ($2 / $3 exited with $?; see $OUT/parts/$name.log)"
}
for s in $SUITES; do
  run sdmgpu "SDM new" "$s" "*.$s.*" --gpu off
  # The suites with operations that SDM's GPU package can take over.
  case $s in UiFrame|Processing|LargeImages|LoadResizeSave|Throughput) run sdmgpu "SDM GPU" "$s" "*.$s.*" --gpu auto ;; esac
  # Whole pictures on the GPU; needs a GPU (it stops on a software driver).
  case $s in LoadResizeSave|JpegDecode|JpegEncode) ;; *) run sdmgpu "SDM Full" "$s" "*.$s.*" --gpu full ;; esac
  run progpu "ProGPU" "$s" "*.$s.*"
  run comparators "Comparators" "$s" "*.$s.SkiaSharp*"
  case $s in LoadResizeSave|JpegDecode|JpegEncode) ;; *) run skiagpu "SkiaSharp GPU" "$s" "*.$s.*" ;; esac
done
dotnet "${dll[sdmgpu]}" report --out "$OUT" --meta "$OUT/meta.txt" "$OUT"/parts/*/results-*.json

# The rendered outputs, to compare by eye.
for t in sdmgpu progpu skiagpu; do
  timeout "$SUITE_TIMEOUT" dotnet "${dll[$t]}" check --save "$OUT/check/$t" DrawText. DrawShapes. MapRender. UiFrame. Processing. LargeImages. > "$OUT/check-$t.log" 2>&1 || true
done
echo "Report: $OUT/report.md"
