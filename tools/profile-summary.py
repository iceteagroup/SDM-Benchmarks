#!/usr/bin/env python3
"""Summarises a dotnet-trace speedscope file: the methods with the most self and inclusive sample time.

usage: profile-summary.py <trace.speedscope.json> [top]
Only the thread with the most samples is counted (the benchmark's own thread for single-threaded cases)."""
import json
import sys
from collections import Counter

def main():
    path = sys.argv[1]
    top = int(sys.argv[2]) if len(sys.argv) > 2 else 40
    d = json.load(open(path))
    frames = [f["name"] for f in d["shared"]["frames"]]
    pseudo = {i for i, n in enumerate(frames) if n in ("CPU_TIME", "UNMANAGED_CODE_TIME") or n.startswith("Thread (")}
    best = None
    for p in d["profiles"]:
        if p["type"] == "evented":
            continue
        total = sum(p["weights"])
        if best is None or total > best[0]:
            best = (total, p)
    if best is None:
        # Evented profiles: replay open/close events.
        prof = max(d["profiles"], key=lambda p: p["endValue"] - p["startValue"])
        self_t, incl_t, stack, last = Counter(), Counter(), [], prof["startValue"]
        for ev in prof["events"]:
            dt = ev["at"] - last
            real = [f for f in stack if f not in pseudo]
            if real:
                self_t[real[-1]] += dt
                for f in set(real):
                    incl_t[f] += dt
            last = ev["at"]
            if ev["type"] == "O":
                stack.append(ev["frame"])
            elif stack:
                stack.pop()
        total = prof["endValue"] - prof["startValue"]
    else:
        total, prof = best
        self_t, incl_t = Counter(), Counter()
        for s, w in zip(prof["samples"], prof["weights"]):
            s = [f for f in s if f not in pseudo]
            if s:
                self_t[s[-1]] += w
            for f in set(s):
                incl_t[f] += w
    print(f"total {total:.0f} ({prof.get('unit', '')}), thread {prof.get('name', '')}")
    print("\n## Self time")
    for f, t in self_t.most_common(top):
        print(f"{100 * t / total:6.1f}%  {frames[f][:200]}")
    print("\n## Inclusive time (System.Drawing only)")
    n = 0
    for f, t in incl_t.most_common():
        if "System.Drawing" in frames[f]:
            print(f"{100 * t / total:6.1f}%  {frames[f][:200]}")
            n += 1
            if n >= top:
                break

main()
