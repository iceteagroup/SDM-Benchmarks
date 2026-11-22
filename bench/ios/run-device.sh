#!/usr/bin/env bash
# Runs the iOS harness on a simulator or an iPhone and collects the results (macOS with Xcode).
#
#   run-device.sh <app> <out-dir> [suite ...]
#
# <app> is the built DrawingBenchmarks.iOS.app. The target is IOS_DEVICE: a simulator UDID or "booted" (default: the
# booted simulator; xcrun simctl), or the identifier of a connected iPhone (xcrun devicectl list devices; Xcode 15 or
# later). Installs the app (com.sdmbench.ios), then for every suite launches it once for SDM and once for SkiaSharp
# (a fresh process per suite and library, as on Android and the desktop), polls the run's log in the app's
# Documents folder until it prints DONE (or the process dies, or SUITE_TIMEOUT passes), and writes:
#   <out-dir>/parts/results-<lib>-<suite>.json   the ROW lines: the desktop results-*.json shape (report command)
#   <out-dir>/logs/<lib>-<suite>.log             the whole log of the run (META, CASE, errors)
#   <out-dir>/device.txt                         the META lines of the first run
# Environment: SUITE_TIMEOUT (seconds per run, default 3600), BENCH_ITERATIONS (default 5), BENCH_CASES (filter).
set -u
app="$1"
out="$2"
shift 2
suites="${*:-LoadResizeSave JpegEncode JpegDecode FillPolygon DrawText DrawShapes MapRender ComplexVector Processing GaussianBlur Throughput UiFrame}"
bundle=com.sdmbench.ios
dev="${IOS_DEVICE:-booted}"
timeout="${SUITE_TIMEOUT:-3600}"
mkdir -p "$out/parts" "$out/logs"

if [ "$dev" = booted ] || xcrun simctl list devices | grep -q "($dev)"; then
	mode=sim
else
	mode=device
fi
echo "target: $mode $dev"

pid=""
# launch <run name> <arg ...>: starts the app with the launch arguments; sets pid (simulator only).
launch() {
	local run="$1"
	shift
	if [ $mode = sim ]; then
		local container
		container=$(xcrun simctl get_app_container "$dev" "$bundle" data 2>/dev/null)
		[ -n "$container" ] && rm -f "$container/Documents/$run.log"
		pid=$(xcrun simctl launch --terminate-running-process "$dev" "$bundle" -run "$run" "$@" | awk -F': ' '{print $2}')
	else
		xcrun devicectl device process launch --device "$dev" --terminate-existing "$bundle" -run "$run" "$@" >/dev/null
	fi
}

# fetch <run name> <file>: copies the run's log out of the app's Documents folder.
fetch() {
	if [ $mode = sim ]; then
		local container
		container=$(xcrun simctl get_app_container "$dev" "$bundle" data 2>/dev/null)
		[ -f "$container/Documents/$1.log" ] && cp "$container/Documents/$1.log" "$2"
	else
		xcrun devicectl device copy from --device "$dev" --domain-type appDataContainer --domain-identifier "$bundle" \
			--source "Documents/$1.log" --destination "$2" >/dev/null 2>&1
	fi
	return 0
}

# alive: is the launched process still running? (Simulator apps are processes of the Mac; on an iPhone: assumed.)
alive() {
	[ $mode = device ] && return 0
	[ -n "$pid" ] && kill -0 "$pid" 2>/dev/null
}

stop() {
	if [ $mode = sim ]; then
		xcrun simctl terminate "$dev" "$bundle" >/dev/null 2>&1 || true
	fi
}

# run <lib> <suite> <log>: one process; returns 0 when the run printed DONE.
run() {
	local lib="$1" suite="$2" log="$3" name="$1-$2"
	local extras=(-lib "$lib" -suites "$suite")
	[ -n "${BENCH_ITERATIONS:-}" ] && extras+=(-iterations "$BENCH_ITERATIONS")
	[ -n "${BENCH_CASES:-}" ] && extras+=(-cases "$BENCH_CASES")
	rm -f "$log"
	touch "$out/logs/.start"
	launch "$name" "${extras[@]}"
	local start=$SECONDS ok=1 poll=5
	[ $mode = device ] && poll=20
	while [ $((SECONDS - start)) -lt "$timeout" ]; do
		sleep $poll
		fetch "$name" "$log"
		if [ -f "$log" ] && grep -q '^DONE' "$log"; then ok=0; break; fi
		if ! alive; then
			sleep 2
			fetch "$name" "$log"
			[ -f "$log" ] && grep -q '^DONE' "$log" && ok=0
			[ $ok -ne 0 ] && echo "process died: $lib $suite"
			break
		fi
	done
	[ $ok -ne 0 ] && [ $((SECONDS - start)) -ge "$timeout" ] && echo "timeout: $lib $suite"
	stop
	touch "$log"
	if [ $ok -ne 0 ] && [ $mode = sim ]; then
		# The crash report of the app, if the system wrote one.
		sleep 5
		find ~/Library/Logs/DiagnosticReports -name 'DrawingBenchmarks.iOS*' -newer "$out/logs/.start" -exec cp {} "$out/logs/" \; 2>/dev/null || true
	fi
	return $ok
}

if [ $mode = sim ]; then
	xcrun simctl uninstall "$dev" "$bundle" >/dev/null 2>&1 || true
	xcrun simctl install "$dev" "$app" || { echo "install failed"; exit 1; }
else
	xcrun devicectl device uninstall app --device "$dev" "$bundle" >/dev/null 2>&1 || true
	xcrun devicectl device install app --device "$dev" "$app" || { echo "install failed"; exit 1; }
fi

# First start: lets the system settle and reports the device; nothing is measured.
run sdm none "$out/logs/first-start.log" || echo "first start did not finish"
grep '^META' "$out/logs/first-start.log" | sed 's/^META //' > "$out/device.txt"
grep -v '^ROW ' "$out/logs/first-start.log" | head -40
sleep 10

for suite in $suites; do
	for lib in sdm skia; do
		log="$out/logs/$lib-$suite.log"
		echo "run: $lib / $suite"
		run "$lib" "$suite" "$log" || echo "FAILED: $lib $suite"
		grep '^CASE\|^FATAL\|^ERROR' "$log" | cut -c1-400 || true
		if grep -q '^ROW ' "$log"; then
			grep '^ROW ' "$log" | sed 's/^ROW //' | python3 -c 'import json, sys; json.dump([json.loads(l) for l in sys.stdin if l.strip()], open(sys.argv[1], "w"), indent=1)' "$out/parts/results-$lib-$suite.json"
		fi
		grep '^META library' "$log" | sed 's/^META //' | sort -u >> "$out/libraries.txt"
	done
done
sort -u -o "$out/libraries.txt" "$out/libraries.txt"
ls "$out/parts"
