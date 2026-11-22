#!/usr/bin/env python3
# Copyright (c) Ice Tea Group LLC.
"""Downloads and generates the benchmark inputs into tests/.cache/bench/ (git-ignored).

Requires Python 3.9+ and Pillow (pip install pillow). Idempotent: existing files are kept; delete the cache folder
(or a sub-folder) to rebuild it. Every source URL and licence is recorded in tests/System.Drawing.Benchmarks/README.md
and in <cache>/manifest.json.

Layout written:
  raw/            original downloads (NASA photos, Natural Earth GeoJSON)
  lrs/            LoadResizeSave set: 8 photos sized like the USGS "Bee Heads" originals, every other one progressive
  jpeg/           JPEG encode/decode test images (see JPEG_CASES below)
  geo/            us-states.json (US states, lon/lat rings), map-france.json (roads and urban areas)
  manifest.json   what was generated from what
"""

import io
import json
import os
import struct
import sys
import urllib.request

from PIL import Image

ROOT = os.path.abspath(sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "..", ".cache", "bench"))
UA = "sdm-benchmarks-prepare/1.0"

# Public-domain NASA photos (images.nasa.gov, Kennedy Space Center wildlife series). Used instead of the USGS
# "Bee Heads" Flickr album, whose CDN refuses this machine's network range (HTTP 429, "CIDR range blocked").
NASA_IDS = [
	"KSC-2014-1679", "KSC-2014-1682", "KSC-2014-1683", "KSC-2014-1685",
	"KSC-2012-6468", "KSC-2012-6470", "KSC-2012-6472", "KSC-2012-6474",
	"KSC-2012-6476", "KSC-2012-6478",
]

# Pixel sizes of eight originals of the USGS "Bee Heads" album (flickr.com/photos/usgsbiml/albums/72157633925491877),
# read from the album page. The fallback photos are centre-cropped and scaled to these sizes.
BEE_HEAD_SIZES = [(5256, 3444), (4994, 3553), (4416, 2976), (3831, 3686), (3343, 3134), (3182, 3444), (2892, 2496), (2244, 2022)]

NE_BASE = "https://raw.githubusercontent.com/nvkelso/natural-earth-vector/v5.1.2/geojson/"


def log(msg):
	print(msg, flush=True)


def fetch(url, dest):
	if os.path.exists(dest) and os.path.getsize(dest) > 0:
		return dest
	os.makedirs(os.path.dirname(dest), exist_ok=True)
	log(f"  download {url}")
	req = urllib.request.Request(url, headers={"User-Agent": UA})
	with urllib.request.urlopen(req, timeout=300) as r, open(dest + ".part", "wb") as f:
		while True:
			chunk = r.read(1 << 20)
			if not chunk:
				break
			f.write(chunk)
	os.replace(dest + ".part", dest)
	return dest


def nasa_original(nasa_id):
	dest = os.path.join(ROOT, "raw", "nasa", nasa_id + ".jpg")
	if os.path.exists(dest):
		return dest
	req = urllib.request.Request(f"https://images-assets.nasa.gov/image/{nasa_id}/collection.json", headers={"User-Agent": UA})
	with urllib.request.urlopen(req, timeout=60) as r:
		files = json.load(r)
	orig = next(u for u in files if "~orig." in u.lower())
	return fetch(orig.replace("http://", "https://"), dest)


def crop_to(im, w, h):
	"""Centre-crops im to the aspect ratio w:h, then scales it to w x h (Lanczos)."""
	sw, sh = im.size
	if sw * h > sh * w:
		cw = sh * w // h
		box = ((sw - cw) // 2, 0, (sw - cw) // 2 + cw, sh)
	else:
		ch = sw * h // w
		box = (0, (sh - ch) // 2, sw, (sh - ch) // 2 + ch)
	return im.crop(box).resize((w, h), Image.LANCZOS)


def save_jpeg(im, path, **kw):
	os.makedirs(os.path.dirname(path), exist_ok=True)
	im.save(path + ".part", "JPEG", **kw)
	os.replace(path + ".part", path)


def adobe_rgb_compatible_icc():
	"""A minimal ICC v2 RGB display profile with the Adobe RGB (1998) primaries, D65 white (adapted to D50) and gamma
	563/256, built from the ICC.1:2001-04 specification (header, tag table, desc/wtpt/cprt/rXYZ/gXYZ/bXYZ/TRC tags)."""

	def s15(v):
		return struct.pack(">i", int(round(v * 65536)))

	def xyz(x, y, z):
		return b"XYZ " + b"\0" * 4 + s15(x) + s15(y) + s15(z)

	def desc(text):
		a = text.encode("ascii") + b"\0"
		return b"desc" + b"\0" * 4 + struct.pack(">I", len(a)) + a + b"\0" * 4 + b"\0" * 4 + b"\0" * 2 + b"\0" + b"\0" * 67

	def text(t):
		return b"text" + b"\0" * 4 + t.encode("ascii") + b"\0"

	curve = b"curv" + b"\0" * 4 + struct.pack(">I", 1) + struct.pack(">H", 563) + b"\0\0"
	# Bradford-adapted (D50) colorant tristimulus values of the Adobe RGB (1998) primaries.
	tags = [
		(b"desc", desc("Benchmark RGB (Adobe RGB 1998 primaries)")),
		(b"cprt", text("No copyright, use freely")),
		(b"wtpt", xyz(0.9642, 1.0, 0.8249)),
		(b"rXYZ", xyz(0.60974, 0.31111, 0.01947)),
		(b"gXYZ", xyz(0.20528, 0.62567, 0.06087)),
		(b"bXYZ", xyz(0.14919, 0.06322, 0.74457)),
		(b"rTRC", curve), (b"gTRC", curve), (b"bTRC", curve),
	]
	offset = 128 + 4 + 12 * len(tags)
	table, data = b"", b""
	shared = {}
	for sig, body in tags:
		if body in shared:
			table += sig + struct.pack(">II", shared[body], len(body))
			continue
		while (offset + len(data)) % 4:
			data += b"\0"
		shared[body] = offset + len(data)
		table += sig + struct.pack(">II", offset + len(data), len(body))
		data += body
	body = struct.pack(">I", len(tags)) + table + data
	size = 128 + len(body)
	header = struct.pack(">I", size) + b"none" + bytes([2, 0x10, 0, 0]) + b"mntrRGB XYZ " + struct.pack(">HHHHHH", 2026, 1, 1, 0, 0, 0)
	header += b"acsp" + b"\0" * 4 + struct.pack(">I", 0) + b"\0" * 8 + b"\0" * 8 + struct.pack(">I", 0)
	header += s15(0.9642) + s15(1.0) + s15(0.8249) + b"\0" * 4 + b"\0" * 16 + b"\0" * 28
	assert len(header) == 128, len(header)
	return header + body


def corrupt_restart_marker(data):
	"""Renumbers the RST marker in the middle of the first scan, so that the restart sequence is broken (the classic
	"bad RST" file: decoders must resynchronise instead of failing)."""
	sos = data.find(b"\xff\xda")
	rst = [i for i in range(sos, len(data) - 1) if data[i] == 0xFF and 0xD0 <= data[i + 1] <= 0xD7]
	if not rst:
		raise RuntimeError("no restart markers written")
	i = rst[len(rst) // 2]
	b = bytearray(data)
	b[i + 1] = 0xD0 + ((data[i + 1] - 0xD0 + 3) & 7)
	return bytes(b)


def ycck_from_rgb(rgb):
	"""Writes an Adobe YCCK JPEG: the CMY channels (inverted RGB) are stored as YCbCr and K separately, and the APP14
	"Adobe" transform flag is 2 (Adobe Technical Note 5116; ITU-T T.81 for the colour transform)."""
	cmyk = rgb.convert("CMYK")
	r, g, b = [ch for ch in rgb.split()]
	k = cmyk.split()[3]
	# Adobe stores CMYK inverted, so the transformed "CMY" triple is the RGB triple itself (checked against
	# ImageMagick's decoding of the result).
	y, cb, cr = Image.merge("RGB", (r, g, b)).convert("YCbCr").split()
	stored = Image.merge("CMYK", (y, cb, cr, k))
	buf = io.BytesIO()
	stored.save(buf, "JPEG", quality=90)
	data = bytearray(buf.getvalue())
	i = data.find(b"Adobe")
	if i < 0:
		raise RuntimeError("no Adobe segment")
	data[i + 11] = 2
	return bytes(data)


def main():
	os.makedirs(ROOT, exist_ok=True)
	manifest = {"root": ROOT, "sources": {}, "generated": {}}

	log("NASA photos (public domain)")
	originals = []
	for nid in NASA_IDS:
		try:
			p = nasa_original(nid)
			with Image.open(p) as im:
				originals.append((p, im.size))
			manifest["sources"][os.path.basename(p)] = f"https://images.nasa.gov/details/{nid}"
		except Exception as e:  # noqa: BLE001
			log(f"  skip {nid}: {e}")
	originals.sort(key=lambda t: -t[1][0] * t[1][1])
	if len(originals) < 4:
		raise SystemExit("too few NASA photos downloaded")

	log("LoadResizeSave set")
	for n, (w, h) in enumerate(BEE_HEAD_SIZES):
		progressive = n % 2 == 1
		name = f"lrs/{n + 1:02d}-{w}x{h}{'-progressive' if progressive else ''}.jpg"
		path = os.path.join(ROOT, name)
		# Only the largest originals (about 21 MP), so that no file is upscaled.
		large = [o for o in originals if o[1][0] * o[1][1] >= 5000 * 3300] or originals
		src = large[n % len(large)][0]
		if not os.path.exists(path):
			with Image.open(src) as im:
				exif = im.info.get("exif")
				out = crop_to(im.convert("RGB"), w, h)
				kw = {"quality": 90, "progressive": progressive, "subsampling": "4:2:0"}
				if exif:
					kw["exif"] = exif
				save_jpeg(out, path, **kw)
		manifest["generated"][name] = f"{os.path.basename(src)}, centre crop, Lanczos to {w}x{h}, q90 4:2:0" + (", progressive" if progressive else ", baseline")

	log("JPEG test images")
	big = originals[0][0]
	second = originals[1][0]
	with Image.open(big) as im0:
		exif = im0.info.get("exif") or b""
		rgb = im0.convert("RGB")
	with Image.open(second) as im1:
		rgb2 = im1.convert("RGB")

	def gen(name, make, what):
		path = os.path.join(ROOT, "jpeg", name)
		if not os.path.exists(path):
			data = make()
			os.makedirs(os.path.dirname(path), exist_ok=True)
			with open(path + ".part", "wb") as f:
				f.write(data)
			os.replace(path + ".part", path)
		manifest["generated"]["jpeg/" + name] = what

	def enc(im, **kw):
		buf = io.BytesIO()
		im.save(buf, "JPEG", **kw)
		return buf.getvalue()

	gen("large.jpg", lambda: open(big, "rb").read(), f"{os.path.basename(big)} unchanged ({rgb.size[0]}x{rgb.size[1]} camera original)")
	gen("small-444.jpg", lambda: enc(crop_to(rgb2, 640, 480), quality=90, subsampling="4:4:4"), "640x480 4:4:4 q90")
	gen("mid-420-exif.jpg", lambda: enc(crop_to(rgb, 2048, 1365), quality=90, subsampling="4:2:0", exif=exif), "2048x1365 4:2:0 q90, camera EXIF")
	gen("mid-420-progressive.jpg", lambda: enc(crop_to(rgb2, 2048, 1365), quality=90, subsampling="4:2:0", progressive=True), "2048x1365 4:2:0 q90 progressive")
	gen("huge-420-exif.jpg", lambda: enc(crop_to(rgb, 7200, 4800), quality=90, subsampling="4:2:0", exif=exif), "7200x4800 (upscaled) 4:2:0 q90, camera EXIF")
	gen("small-mono.jpg", lambda: enc(crop_to(rgb2, 640, 480).convert("L"), quality=90), "640x480 greyscale (1 component) q90")
	gen("large-badrst-progressive.jpg",
		lambda: corrupt_restart_marker(enc(crop_to(rgb2, 4000, 2667), quality=90, subsampling="4:2:0", progressive=True, restart_marker_blocks=64)),
		"4000x2667 progressive 4:2:0 with restart interval 64 MCUs; one RST marker renumbered (out of sequence)")
	gen("adobergb-icc.jpg", lambda: enc(crop_to(rgb, 1600, 1067), quality=90, subsampling="4:2:0", icc_profile=adobe_rgb_compatible_icc()),
		"1600x1067 4:2:0 q90 with an embedded ICC profile using the Adobe RGB (1998) primaries (built by this script)")
	gen("cmyk.jpg", lambda: enc(crop_to(rgb2, 1600, 1067).convert("CMYK"), quality=90), "1600x1067 Adobe CMYK (APP14 transform 0)")
	gen("ycck.jpg", lambda: ycck_from_rgb(crop_to(rgb, 1600, 1067)), "1600x1067 Adobe YCCK (APP14 transform 2)")

	log("Natural Earth (public domain)")
	states_src = fetch(NE_BASE + "ne_10m_admin_1_states_provinces.geojson", os.path.join(ROOT, "raw", "ne_10m_admin_1_states_provinces.geojson"))
	manifest["sources"]["ne_10m_admin_1_states_provinces.geojson"] = NE_BASE + "ne_10m_admin_1_states_provinces.geojson"
	states_out = os.path.join(ROOT, "geo", "us-states.json")
	if not os.path.exists(states_out):
		with open(states_src, encoding="utf-8") as f:
			fc = json.load(f)
		states = []
		for feat in fc["features"]:
			p = feat["properties"]
			if p.get("adm0_a3") != "USA" or not feat.get("geometry"):
				continue
			g = feat["geometry"]
			polys = g["coordinates"] if g["type"] == "MultiPolygon" else [g["coordinates"]]
			rings = []
			for poly in polys:
				for ring in poly:
					# Wrap the Aleutians across the antimeridian so that Alaska stays in one piece.
					rings.append([[round(x - 360 if x > 0 else x, 5), round(y, 5)] for x, y in ring])
			states.append({"name": p["name"], "rings": rings})
		states.sort(key=lambda s: s["name"])
		os.makedirs(os.path.dirname(states_out), exist_ok=True)
		with open(states_out, "w", encoding="utf-8") as f:
			json.dump(states, f, separators=(",", ":"))
	manifest["generated"]["geo/us-states.json"] = "US states and DC from ne_10m_admin_1_states_provinces (adm0_a3 = USA), every ring, lon wrapped to < 0"

	map_out = os.path.join(ROOT, "geo", "map-france.json")
	if not os.path.exists(map_out):
		roads_src = fetch(NE_BASE + "ne_10m_roads.geojson", os.path.join(ROOT, "raw", "ne_10m_roads.geojson"))
		urban_src = fetch(NE_BASE + "ne_10m_urban_areas.geojson", os.path.join(ROOT, "raw", "ne_10m_urban_areas.geojson"))
		box = (-5.5, 41.0, 10.0, 51.5)

		def inside(pts):
			return any(box[0] <= x <= box[2] and box[1] <= y <= box[3] for x, y in pts)

		roads, urban = [], []
		with open(roads_src, encoding="utf-8") as f:
			for feat in json.load(f)["features"]:
				g = feat.get("geometry")
				if not g:
					continue
				lines = g["coordinates"] if g["type"] == "MultiLineString" else [g["coordinates"]]
				kind = feat["properties"].get("type", "")
				width = 3 if "Major" in kind else (2 if "Secondary" in kind else 1)
				for line in lines:
					if inside(line):
						roads.append({"w": width, "pts": [[round(x, 4), round(y, 4)] for x, y in line]})
		with open(urban_src, encoding="utf-8") as f:
			for feat in json.load(f)["features"]:
				g = feat.get("geometry")
				if not g:
					continue
				polys = g["coordinates"] if g["type"] == "MultiPolygon" else [g["coordinates"]]
				for poly in polys:
					if inside(poly[0]):
						urban.append([[[round(x, 4), round(y, 4)] for x, y in ring] for ring in poly])
		with open(map_out, "w", encoding="utf-8") as f:
			json.dump({"box": box, "roads": roads, "urban": urban}, f, separators=(",", ":"))
	manifest["sources"]["ne_10m_roads.geojson"] = NE_BASE + "ne_10m_roads.geojson"
	manifest["sources"]["ne_10m_urban_areas.geojson"] = NE_BASE + "ne_10m_urban_areas.geojson"
	manifest["generated"]["geo/map-france.json"] = "Natural Earth 10m roads and urban areas inside lon -5.5..10, lat 41..51.5"

	with open(os.path.join(ROOT, "manifest.json"), "w", encoding="utf-8") as f:
		json.dump(manifest, f, indent=1)
	log(f"Inputs ready in {ROOT}")


if __name__ == "__main__":
	main()
