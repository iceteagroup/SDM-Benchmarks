#!/usr/bin/env bash
# Runs Impeller (Flutter's renderer, through its standalone SDK) against SDM and SkiaSharp on this Linux machine and
# writes one report (out/impeller/report.md, report.html) plus the rendered outputs of every engine (out/impeller/check).
#
#   tools/run-impeller.sh                         # GPU if the EGL default display has one, else llvmpipe
#   LIBGL_ALWAYS_SOFTWARE=1 tools/run-impeller.sh # force Mesa's llvmpipe (software)
#   SUITES="UiFrame DrawText" tools/run-impeller.sh
#
# Needs: the .NET 8 SDK, Python 3 with Pillow (inputs), curl and unzip (the SDK), libEGL with an OpenGL ES 3 driver
# (Ubuntu: libegl1 libgles2 libegl-mesa0 libgl1-mesa-dri; NVIDIA's driver ships its own EGL).
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/out/impeller"
SUITES=${SUITES:-"UiFrame DrawShapes DrawText FillPolygon MapRender"}
mkdir -p "$OUT"
cd "$ROOT/bench"

"$ROOT/tools/get-impeller.sh"
export BENCH_INPUTS=${BENCH_INPUTS:-$ROOT/bench/inputs}
[ -f "$BENCH_INPUTS/manifest.json" ] || python3 prepare.py "$BENCH_INPUTS"

for t in impeller sdmdll comparators; do
  dotnet build System.Drawing.Benchmarks.csproj -c Release -p:BenchTarget=$t -nologo -v q
done
run() { dotnet "bin/$1/Release/net8.0/DrawingBenchmarks.dll" "${@:2}"; }

imp=(); skia=()
for s in $SUITES; do imp+=("*$s*"); skia+=("*$s.SkiaSharp*"); done

run impeller impeller-info | tee "$OUT/meta.txt"
echo "cpu: $(grep -m1 'model name' /proc/cpuinfo | cut -d: -f2- | xargs) ($(nproc) threads)" >> "$OUT/meta.txt"
run impeller run --label "Impeller" --out "$OUT" "${imp[@]}"
run sdmdll run --label "SDM new" --out "$OUT" "${imp[@]}"
run comparators run --label "Comparators" --out "$OUT" "${skia[@]}"
run impeller report --out "$OUT" --meta "$OUT/meta.txt" "$OUT"/results-*.json

# The rendered frames of every engine, to compare by eye.
run impeller check --save "$OUT/check/impeller" $SUITES >/dev/null
run sdmdll check --save "$OUT/check/sdm" $SUITES >/dev/null
run comparators check --save "$OUT/check/skiasharp" $SUITES >/dev/null
echo "Report: $OUT/report.md"
