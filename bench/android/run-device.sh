#!/usr/bin/env bash
# Runs the Android harness on the connected device or emulator (adb) and collects the results.
#
#   run-device.sh <apk> <out-dir> [suite ...]
#
# Installs the APK (com.sdmbench.android), then for every suite starts the app once for SDM and once for SkiaSharp
# (a fresh process per suite and library, as the desktop workflow runs one process per suite), follows logcat
# (tag BENCH) until the run prints DONE, and writes:
#   <out-dir>/parts/results-<lib>-<suite>.json   the ROW lines: the desktop results-*.json shape (report command)
#   <out-dir>/logs/<lib>-<suite>.log             the whole BENCH log of the run (META, CASE, errors)
#   <out-dir>/device.txt                         the META lines of the first run
# Environment: SUITE_TIMEOUT (seconds per run, default 3600), BENCH_ITERATIONS (default 5), BENCH_CASES (filter).
set -u
apk="$1"
out="$2"
shift 2
suites="${*:-LoadResizeSave JpegEncode JpegDecode FillPolygon DrawText DrawShapes MapRender ComplexVector Processing GaussianBlur Throughput}"
pkg=com.sdmbench.android
activity=$pkg/com.sdmbench.android.MainActivity
timeout="${SUITE_TIMEOUT:-3600}"
mkdir -p "$out/parts" "$out/logs"

adb wait-for-device
adb uninstall "$pkg" >/dev/null 2>&1 || true
adb install -r "$apk" || { echo "install failed"; exit 1; }
adb shell svc power stayon true || true
adb shell settings put system screen_off_timeout 2147483647 || true
adb shell settings put global window_animation_scale 0 || true
adb shell settings put global transition_animation_scale 0 || true
adb shell settings put global animator_duration_scale 0 || true
adb shell input keyevent 82 || true
adb logcat -G 16M >/dev/null 2>&1 || true

# run <lib> <suite> <log>: one process; returns 0 when the run printed DONE.
run() {
	local lib="$1" suite="$2" log="$3"
	adb shell am force-stop "$pkg"
	adb logcat -c
	adb logcat -v raw -s BENCH:V > "$log" 2>/dev/null &
	local logcat=$!
	local extras=(--es lib "$lib" --es suites "$suite")
	[ -n "${BENCH_ITERATIONS:-}" ] && extras+=(--es iterations "$BENCH_ITERATIONS")
	[ -n "${BENCH_CASES:-}" ] && extras+=(--es cases "$BENCH_CASES")
	adb shell am start -W -n "$activity" "${extras[@]}" >/dev/null
	local start=$SECONDS ok=1
	while [ $((SECONDS - start)) -lt "$timeout" ]; do
		if grep -q '^DONE' "$log"; then ok=0; break; fi
		if [ $((SECONDS - start)) -gt 20 ] && [ -z "$(adb shell pidof "$pkg" | tr -d '\r')" ]; then
			sleep 3
			grep -q '^DONE' "$log" && ok=0
			[ $ok -ne 0 ] && echo "process died: $lib $suite"
			break
		fi
		sleep 5
	done
	[ $ok -ne 0 ] && [ $((SECONDS - start)) -ge "$timeout" ] && echo "timeout: $lib $suite"
	kill "$logcat" 2>/dev/null
	wait "$logcat" 2>/dev/null
	if [ $ok -ne 0 ]; then
		adb logcat -d -b crash > "${log%.log}-crash.txt" 2>/dev/null || true
		adb logcat -d -t 400 > "${log%.log}-tail.txt" 2>/dev/null || true
	fi
	return $ok
}

# First start: copies the inputs out of the APK and lets the system settle; nothing is measured.
run sdm none "$out/logs/first-start.log" || echo "first start did not finish"
grep '^META' "$out/logs/first-start.log" | sed 's/^META //' > "$out/device.txt"
sleep 30

for suite in $suites; do
	for lib in sdm skia; do
		log="$out/logs/$lib-$suite.log"
		echo "run: $lib / $suite"
		run "$lib" "$suite" "$log" || echo "FAILED: $lib $suite"
		grep '^CASE\|^FATAL' "$log" || true
		if grep -q '^ROW ' "$log"; then
			grep '^ROW ' "$log" | sed 's/^ROW //' | python3 -c 'import json, sys; json.dump([json.loads(l) for l in sys.stdin if l.strip()], open(sys.argv[1], "w"), indent=1)' "$out/parts/results-$lib-$suite.json"
		fi
		grep '^META library' "$log" | sed 's/^META //' | sort -u >> "$out/libraries.txt"
	done
done
sort -u -o "$out/libraries.txt" "$out/libraries.txt"
ls "$out/parts"
