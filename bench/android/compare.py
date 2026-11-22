#!/usr/bin/env python3
"""Compares the configurations of an Android or iOS run: compare.py [--platform iOS] <out.md> <label>=<parts dir> ...

One row per suite and case, one column per configuration: "SDM mean / SkiaSharp mean (SDM/SkiaSharp ratio)",
below 1 = SDM faster. The per-configuration report.md files (report command) hold the details.
"""
import glob
import json
import os
import sys


def load(parts):
	rows = {}
	for f in sorted(glob.glob(os.path.join(parts, "*.json"))):
		with open(f, encoding="utf-8") as fh:
			for r in json.load(fh):
				rows[(r["Suite"], r["Case"], r["Impl"])] = r.get("MeanNs")
	return rows


def fmt(ns):
	if ns is None:
		return ""
	for unit, div in (("s", 1e9), ("ms", 1e6), ("us", 1e3)):
		if ns >= div:
			v = ns / div
			return f"{v:.3g} {unit}" if v < 100 else f"{v:.0f} {unit}"
	return f"{ns:.0f} ns"


def main():
	args = sys.argv[1:]
	platform = "Android"
	if args[:1] == ["--platform"]:
		platform, args = args[1], args[2:]
	out = args[0]
	configs = [a.split("=", 1) for a in args[1:]]
	data = [(label, load(path)) for label, path in configs]
	order = ["LoadResizeSave", "JpegEncode", "JpegDecode", "FillPolygon", "DrawText", "DrawShapes", "MapRender", "ComplexVector", "Processing", "GaussianBlur", "Throughput", "UiFrame"]
	keys = sorted({(s, c) for _, rows in data for (s, c, _) in rows}, key=lambda k: (order.index(k[0]) if k[0] in order else 99, k[0], k[1]))
	head = ["Suite", "Case"] + [label for label, _ in data]
	lines = ["| " + " | ".join(head) + " |", "|---|---|" + "---:|" * len(data)]
	for suite, case in keys:
		cells = [suite, case or "-"]
		for _, rows in data:
			sdm, skia = rows.get((suite, case, "SDM new")), rows.get((suite, case, "SkiaSharp"))
			ratio = f" ({sdm / skia:.2f})" if sdm and skia else ""
			cells.append(f"{fmt(sdm) or '-'} / {fmt(skia) or '-'}{ratio}")
		lines.append("| " + " | ".join(cells) + " |")
	with open(out, "w", encoding="utf-8") as fh:
		fh.write(f"# {platform}: configurations compared\n\n")
		fh.write("Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). ")
		fh.write("SkiaSharp TargetSize and other variants are in each configuration's report.md.\n\n")
		fh.write("\n".join(lines) + "\n")


if __name__ == "__main__":
	main()
