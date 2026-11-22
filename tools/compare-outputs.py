"""Compares the check --save outputs of Direct2D, SkiaSharp and/or WPF with those of System.Drawing (SDM, and GDI+ if given).

usage: python tools/compare-outputs.py --sdm DIR [--d2d DIR] [--skia DIR] [--wpf DIR] [--gdiplus DIR] --out DIR

Pairs every output with the System.Drawing (SDM) output of the same case (<suite>-systemdrawing-<case>.png):
  Direct2D   the readback PNG (<suite>-direct2d-readback-<case>.png; WIC for LoadResizeSave). In Throughput, the
             per-device readback frame (throughput-direct2d-perdevice-readback-1--<workload>.png), and the shared-device
             frame is compared with the per-device one.
  SkiaSharp  <suite>-skiasharp-<case>.png (UiFrame and the Throughput UI workloads).
  WPF        <suite>-wpf-software-<case>.png: the RenderTargetBitmap (software) output (UiFrame and the Throughput UI
             workloads).
and writes:
  compare.md          per case: mean absolute difference (0-255, max over the RGB channels), share of pixels that
                      differ by more than 32 and by more than 96, for each engine vs SDM, Direct2D vs GDI+ and SDM vs
                      GDI+ (the last one is the scale of ordinary antialiasing differences between two renderers)
  contact-sheet.png   per case: SDM | GDI+ | Direct2D | SkiaSharp | WPF | |engine - SDM| x4 (Direct2D or SkiaSharp)
                      | |WPF - SDM| x4, each scaled to 300 px wide
Needs Pillow.
"""
import argparse
import os
import re

from PIL import Image, ImageChops, ImageDraw, ImageOps

CELL = 300


def index(folder, method):
    out = {}
    if not folder or not os.path.isdir(folder):
        return out
    rx = re.compile(r'^([a-z0-9]+)-' + method + r'(?:-(.*))?\.(png|jpg)$')
    for name in sorted(os.listdir(folder)):
        m = rx.match(name)
        if m:
            out[(m.group(1), m.group(2) or '')] = os.path.join(folder, name)
    return out


def load(path):
    im = Image.open(path)
    im.load()
    return im.convert('RGB')


def stats(a, b):
    if a.size != b.size:
        return None, None
    diff = ImageChops.difference(a, b)
    r, g, bl = diff.split()
    mx = ImageChops.lighter(ImageChops.lighter(r, g), bl)
    hist = mx.histogram()
    n = a.size[0] * a.size[1]
    mean = sum(i * c for i, c in enumerate(hist)) / n
    over32 = sum(hist[33:]) / n * 100
    over96 = sum(hist[97:]) / n * 100
    return (mean, over32, over96), mx


def fmt(s):
    return '' if s is None else f'{s[0]:.2f} / {s[1]:.2f}% / {s[2]:.2f}%'


def thumb(im):
    w, h = im.size
    k = CELL / w
    return im.resize((CELL, max(1, round(h * k))), Image.LANCZOS)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--d2d')
    ap.add_argument('--skia')
    ap.add_argument('--wpf')
    ap.add_argument('--sdm', required=True)
    ap.add_argument('--gdiplus')
    ap.add_argument('--out', required=True)
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)

    d2d = index(a.d2d, 'direct2d-readback')
    d2d.update(index(a.d2d, 'wic'))
    d2d.update(index(a.d2d, 'direct2d-perdevice-readback'))
    d2d_shared = index(a.d2d, 'direct2d-shareddevice-readback')
    skia = index(a.skia, 'skiasharp')
    wpf = index(a.wpf, 'wpf-software')
    sdm = index(a.sdm, 'systemdrawing')
    gdi = index(a.gdiplus, 'systemdrawing')

    cols = [('Direct2D vs SDM', 'd_s'), ('Direct2D shared vs per device', 'sh_d'), ('SkiaSharp vs SDM', 'k_s'),
            ('WPF vs SDM', 'w_s'), ('WPF vs Direct2D', 'w_d'), ('Direct2D vs GDI+', 'd_g'), ('WPF vs GDI+', 'w_g'),
            ('SDM vs GDI+', 's_g')]
    rows, tiles = [], []
    for key in sorted(set(d2d) | set(skia) | set(wpf) | set(sdm)):
        suite, case = key
        p_d, p_k, p_s, p_g, p_sh = d2d.get(key), skia.get(key), sdm.get(key), gdi.get(key), d2d_shared.get(key)
        p_w = wpf.get(key)
        if a.d2d and not p_d and suite == 'drawshapes' and case == 'fillpathgradientbrush':
            rows.append((suite, case, 'Direct2D: not applicable', {}))
        if not p_s or not (p_d or p_k or p_w):
            continue
        im_s = load(p_s)
        im_d = load(p_d) if p_d else None
        im_k = load(p_k) if p_k else None
        im_g = load(p_g) if p_g else None
        im_w = load(p_w) if p_w else None
        st, heat, heat_w = {}, None, None
        if im_d is not None:
            st['d_s'], heat = stats(im_d, im_s)
            if im_g is not None:
                st['d_g'] = stats(im_d, im_g)[0]
            if p_sh:
                st['sh_d'] = stats(load(p_sh), im_d)[0]
        if im_k is not None:
            st['k_s'], heat_k = stats(im_k, im_s)
            heat = heat if heat is not None else heat_k
        if im_w is not None:
            st['w_s'], heat_w = stats(im_w, im_s)
            if im_d is not None:
                st['w_d'] = stats(im_w, im_d)[0]
            if im_g is not None:
                st['w_g'] = stats(im_w, im_g)[0]
        if im_g is not None:
            st['s_g'] = stats(im_s, im_g)[0]
        rows.append((suite, case, f'{im_s.size[0]}x{im_s.size[1]}', st))
        cells = [('SDM', im_s), ('GDI+', im_g), ('Direct2D', im_d), ('SkiaSharp', im_k)]
        if a.wpf:
            cells.append(('WPF (software)', im_w))
        if heat is not None:
            label = '|D2D - SDM| x4' if im_d is not None else '|Skia - SDM| x4'
            cells.append((label, ImageOps.invert(heat.point(lambda v: min(255, v * 4))).convert('RGB')))
        if heat_w is not None:
            cells.append(('|WPF - SDM| x4', ImageOps.invert(heat_w.point(lambda v: min(255, v * 4))).convert('RGB')))
        tiles.append((f'{suite} {case}'.strip(), [(t, thumb(i) if i is not None else None) for t, i in cells]))

    used = [(h, k) for h, k in cols if any(k in r[3] for r in rows)]
    with open(os.path.join(a.out, 'compare.md'), 'w', encoding='utf-8') as f:
        f.write('# Output check\n\n')
        f.write('Per case: mean absolute difference (0-255, the largest of the R, G, B differences per pixel) / share of '
                'pixels differing by more than 32 / by more than 96. SDM vs GDI+ is the scale of ordinary antialiasing '
                'differences between two renderers of the same scene. LoadResizeSave compares the last thumbnail '
                '(JPEG, different resamplers). Throughput rows are the frame of one worker (case 1--<workload>).\n\n')
        f.write('| Suite | Case | Size | ' + ' | '.join(h for h, _ in used) + ' |\n|---|---|---|' + '---:|' * len(used) + '\n')
        for suite, case, size, st in rows:
            f.write(f'| {suite} | {case or "-"} | {size} | ' + ' | '.join(fmt(st.get(k)) for _, k in used) + ' |\n')

    if tiles:
        head = 22
        ncol = max(len(cells) for _, cells in tiles)
        heights = [max((t.size[1] for _, t in cells if t is not None), default=0) + head + 8 for _, cells in tiles]
        sheet = Image.new('RGB', (ncol * (CELL + 8) + 8, sum(heights) + 8), 'white')
        draw = ImageDraw.Draw(sheet)
        y = 8
        for (title, cells), h in zip(tiles, heights):
            draw.text((8, y), title, fill='black')
            for k, (label, t) in enumerate(cells):
                x = 8 + k * (CELL + 8)
                draw.text((x + 120, y), label, fill='#555555')
                if t is not None:
                    sheet.paste(t, (x, y + head))
                    draw.rectangle([x - 1, y + head - 1, x + t.size[0], y + head + t.size[1]], outline='#cccccc')
            y += h
        sheet.save(os.path.join(a.out, 'contact-sheet.png'))
    print(f'compared {len(tiles)} cases -> {a.out}')


if __name__ == '__main__':
    main()
