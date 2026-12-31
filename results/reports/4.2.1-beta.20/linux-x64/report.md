# SDM 4.2.1-beta.20 on Linux x64, CPU only, December 31, 2026

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT 4.2.1-beta.20+07f8fb34184cfe029b1c3d8404c568c0a93b36b3 (nuget.org), on the CPU
others:   SkiaSharp 4.154.0 (CPU, with SKGraphics.Init), Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0
machine:  cloud virtual machine, Intel Xeon @ 2.10 GHz (family 6, model 207), 4 virtual CPUs, 15 GB, x86_64, no GPU
runtime:  .NET 10.0.16 (every engine)
commit:   5662ba41f614a6dfa7ecf1fcd35a3fbe7d72baee
run:      December 31, 2026, 02:03 to 02:29 UTC, one suite and one engine at a time
```

## Counts

Time ratios here are SDM / SkiaSharp: below 1, SDM is faster. (The tables below show the inverse.) Both on the CPU.

| SDM against | Cases | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp 4.154.0 | 95 | **94** | 94 | 0 | 1 |
| - without the 7 cases SkiaSharp draws differently | 88 | **88** | 88 | 0 | 0 |
| SkiaSharp 3.119.1, an older version | 95 | **76** | 71 | 12 | 12 |
| - without the 7 cases SkiaSharp draws differently | 88 | **71** | 66 | 12 | 10 |

**SkiaSharp 4 is slow on Linux x64.** Its older version 3.119.1 draws the same shapes, text and frames up to 5.6 times as fast on this machine, so much of SDM's lead over
4.154.0 comes from that. The newest version, 4.159.0, was measured on the six drawing suites and is as slow as 4.154.0. All of them ran with `SKGraphics.Init()`. 3.119.1 and 4.159.0 were measured once.

The 7 cases: DrawShapes FillPathGradientBrush and FillWithPattern, Processing Resize, LoadResizeSave, Throughput LoadResizeSave with 1, 2 and 4 workers.

Where SDM is slower than SkiaSharp 4.154.0: Processing Resize (3.604 against 2.391 ms).

Where SDM is slower than SkiaSharp 3.119.1:

| Case | SDM, ms | SkiaSharp 3.119.1, ms | Ratio |
|---|---:|---:|---:|
| DrawShapes Case=FillPathGradientBrush | 2.964 | 1.288 | 2.30 |
| DrawText Case=Outlined | 13.798 | 9.644 | 1.43 |
| DrawText Case=RepeatedGlyphs | 0.332 | 0.316 | 1.05 |
| FillPolygon Case=utah | 0.344 | 0.325 | 1.06 |
| Processing Case=Resize | 3.604 | 1.922 | 1.88 |
| Throughput Workers=1, Workload=DataGrid | 3.145 | 3.094 | 1.02 |
| Throughput Workers=1, Workload=WindowFrame | 3.314 | 3.208 | 1.03 |
| Throughput Workers=16, Workload=OpacityLayers | 48.551 | 45.247 | 1.07 |
| Throughput Workers=16, Workload=WindowFrame | 18.793 | 16.426 | 1.14 |
| Throughput Workers=16, Workload=WindowFrame4K | 77.430 | 73.142 | 1.06 |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 92.306 | 88.341 | 1.04 |
| Throughput Workers=4, Workload=WindowFrame | 4.531 | 4.044 | 1.12 |
| Throughput Workers=4, Workload=WindowFrame4K | 10.288 | 9.867 | 1.04 |
| Throughput Workers=8, Workload=OpacityLayers | 22.741 | 19.612 | 1.16 |
| Throughput Workers=8, Workload=WindowFrame | 8.277 | 8.009 | 1.03 |
| Throughput Workers=8, Workload=WindowFrame4K | 34.366 | 32.096 | 1.07 |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 45.905 | 33.768 | 1.36 |
| UiFrame Case=DirtyRegion | 0.206 | 0.116 | 1.78 |
| UiFrame Case=WindowFrame-1080p | 3.026 | 2.995 | 1.01 |

Conditions: nothing else ran on the machine. The Throughput suite ran three times (the last with the engines reversed) and the report has the medians; the other suites ran once, and none of
their cases was close or noisy. The machine has no GPU, so only the CPU was measured.

## Overview

| Suite | Case | SDM new | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 285 ms | 737 ms (2.58x) | 1.58 s (5.52x) | 430 ms (1.51x) | 359 ms (1.26x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.4 ms | 31.7 ms (2.55x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.5 ms | 21.0 ms (2.47x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.1 ms | 25.2 ms (2.50x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 17.5 ms | 48.2 ms (2.76x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.0 ms | 23.4 ms (2.33x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 11.6 ms | 29.5 ms (2.55x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 86.0 ms | 235 ms (2.73x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 56.5 ms | 138 ms (2.45x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 70.2 ms | 174 ms (2.48x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 167 ms | 470 ms (2.81x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 103 ms | 286 ms (2.76x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 131 ms | 349 ms (2.67x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 19.4 ms | 53.8 ms (2.78x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 12.6 ms | 34.2 ms (2.72x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 15.9 ms | 40.9 ms (2.58x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.3 ms | 8.6 ms (2.56x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.9 ms | 4.6 ms (2.46x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.3 ms | 5.5 ms (2.42x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 14.4 ms | 38.5 ms (2.68x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 7.9 ms | 21.4 ms (2.70x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 9.6 ms | 24.9 ms (2.60x) |  |  |  |
| JpegDecode | - | 186 ms | 319 ms (1.71x) |  |  |  |
| FillPolygon | Case=all-states | 27.8 ms | 58.9 ms (2.12x) |  |  |  |
| FillPolygon | Case=mississippi | 322 us | 905 us (2.81x) |  |  |  |
| FillPolygon | Case=utah | 344 us | 710 us (2.06x) |  |  |  |
| DrawText | Case=Decorated | 367 us | 2.0 ms (5.54x) |  |  |  |
| DrawText | Case=Outlined | 13.8 ms | 44.8 ms (3.25x) |  |  |  |
| DrawText | Case=Plain | 338 us | 1.7 ms (5.09x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 332 us | 1.8 ms (5.34x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 3.5 ms | 23.0 ms (6.48x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 695 us | 4.5 ms (6.50x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 7.0 ms | 49.9 ms (7.17x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 3.0 ms | 4.2 ms (1.43x) |  |  |  |
| DrawShapes | Case=FillRectangle | 657 us | 1.5 ms (2.29x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 205 us | 3.7 ms (18.23x) |  |  |  |
| MapRender | - | 13.7 ms | 77.4 ms (5.64x) |  |  |  |
| UiFrame | Case=AnimationTick | 3.0 ms | 13.6 ms (4.56x) |  |  |  |
| UiFrame | Case=DataGrid | 2.8 ms | 8.7 ms (3.08x) |  |  |  |
| UiFrame | Case=DirtyRegion | 206 us | 459 us (2.23x) |  |  |  |
| UiFrame | Case=Effects | 4.6 ms | 14.5 ms (3.14x) |  |  |  |
| UiFrame | Case=OpacityLayers | 7.3 ms | 36.3 ms (5.00x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 3.0 ms | 13.0 ms (4.30x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 7.2 ms | 40.4 ms (5.62x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 4.4 ms | 19.5 ms (4.48x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 5.7 ms | 26.6 ms (4.65x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 8.4 ms | 44.0 ms (5.23x) |  |  |  |
| Processing | Case=Crop | 219 us | 370 us (1.69x) | 3.3 ms (14.93x) | 852 us (3.89x) |  |
| Processing | Case=Resize | 3.6 ms | 2.4 ms (0.66x) | 52.5 ms (14.57x) | 8.0 ms (2.22x) |  |
| Processing | Case=Rotate | 9.7 ms | 32.8 ms (3.36x) | 818 ms (83.90x) | 50.5 ms (5.18x) |  |
| Processing | Case=Skew | 9.4 ms | 33.9 ms (3.58x) | 686 ms (72.55x) | 40.9 ms (4.33x) |  |
| LargeImages | Case=Blur-1080p | 4.1 ms | 41.7 ms (10.09x) |  |  |  |
| LargeImages | Case=Blur-4K | 13.5 ms | 225 ms (16.73x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 8.5 ms | 27.3 ms (3.22x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 30.8 ms | 111 ms (3.61x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 13.8 ms | 29.3 ms (2.13x) |  |  |  |
| LargeImages | Case=Rotate-4K | 55.8 ms | 117 ms (2.10x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 7.3 ms | 31.7 ms (4.34x) |  |  |  |
| LargeImages | Case=Shadow-4K | 33.2 ms | 183 ms (5.53x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 3.1 ms | 9.1 ms (2.88x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 3.1 ms | 20.5 ms (6.53x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 5.1 ms | 15.5 ms (3.07x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 35.1 ms | 64.1 ms (1.83x) |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 7.8 ms | 37.4 ms (4.82x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 3.3 ms | 13.4 ms (4.03x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 7.5 ms | 44.8 ms (5.99x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 8.8 ms | 48.6 ms (5.49x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 20.9 ms | 57.4 ms (2.74x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 39.6 ms | 88.4 ms (2.23x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 48.6 ms | 176 ms (3.62x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 18.8 ms | 68.8 ms (3.66x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 77.4 ms | 205 ms (2.64x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 92.3 ms | 227 ms (2.46x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 3.3 ms | 10.3 ms (3.15x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 3.5 ms | 20.8 ms (6.03x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 5.9 ms | 16.0 ms (2.72x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 36.8 ms | 66.5 ms (1.81x) |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 8.3 ms | 39.3 ms (4.73x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.5 ms | 13.9 ms (3.96x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 7.8 ms | 45.1 ms (5.78x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 9.1 ms | 50.0 ms (5.47x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 3.6 ms | 12.4 ms (3.43x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 3.8 ms | 22.3 ms (5.80x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 7.6 ms | 16.8 ms (2.21x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 39.7 ms | 64.8 ms (1.63x) |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 9.0 ms | 39.5 ms (4.39x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 4.5 ms | 14.4 ms (3.19x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 10.3 ms | 46.5 ms (4.52x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 11.8 ms | 53.2 ms (4.51x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 8.3 ms | 26.2 ms (3.17x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 17.5 ms | 39.6 ms (2.26x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 22.7 ms | 89.1 ms (3.92x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 8.3 ms | 30.9 ms (3.73x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 34.4 ms | 107 ms (3.12x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 45.9 ms | 127 ms (2.76x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 285 ms | 1.3 ms | 66.4 MB | 1.00 |  |
| - | SkiaSharp | 737 ms | 3.7 ms | 8.6 KB | 2.58 |  |
| - | SkiaSharp TargetSize | 448 ms | 1.8 ms | 12.2 KB | 1.57 |  |
| - | Magick | 1.58 s | 4.2 ms | 63.0 KB | 5.52 |  |
| - | Magick SizeHint | 403 ms | 687 us | 71.7 KB | 1.41 |  |
| - | NetVips | 430 ms | 6.9 ms | 32.8 KB | 1.51 |  |
| - | NetVips FullDecode | 535 ms | 3.2 ms | 41.6 KB | 1.88 |  |
| - | MagicScaler | 359 ms | 2.7 ms | 15.7 KB | 1.26 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.4 ms | 50.1 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 31.7 ms | 289 us | 1.4 KB | 2.55 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.5 ms | 63.0 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 21.0 ms | 95.0 us | 344 B | 2.47 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.1 ms | 66.8 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 25.2 ms | 171 us | 1.0 KB | 2.50 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 17.5 ms | 120 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 48.2 ms | 150 us | 1.4 KB | 2.76 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.0 ms | 71.6 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 23.4 ms | 99.2 us | 1.0 KB | 2.33 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 11.6 ms | 41.5 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 29.5 ms | 315 us | 1.4 KB | 2.55 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 86.0 ms | 667 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 235 ms | 2.9 ms | 4.6 KB | 2.73 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 56.5 ms | 116 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 138 ms | 1.0 ms | 4.6 KB | 2.45 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 70.2 ms | 1.1 ms | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 174 ms | 963 us | 4.6 KB | 2.48 |  |
| Image=large.jpg, Quality=100 | SDM new | 167 ms | 2.2 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 470 ms | 1.7 ms | 4.6 KB | 2.81 |  |
| Image=large.jpg, Quality=75 | SDM new | 103 ms | 1.0 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 286 ms | 1.8 ms | 4.6 KB | 2.76 |  |
| Image=large.jpg, Quality=90 | SDM new | 131 ms | 1.3 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 349 ms | 963 us | 4.6 KB | 2.67 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 19.4 ms | 88.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 53.8 ms | 346 us | 1.4 KB | 2.78 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 12.6 ms | 86.5 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 34.2 ms | 225 us | 1.4 KB | 2.72 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 15.9 ms | 84.2 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 40.9 ms | 121 us | 1.4 KB | 2.58 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.3 ms | 19.3 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 8.6 ms | 17.0 us | 479 B | 2.56 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.9 ms | 10.8 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.6 ms | 37.2 us | 479 B | 2.46 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.3 ms | 6.5 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.5 ms | 38.5 us | 479 B | 2.42 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 14.4 ms | 48.8 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 38.5 ms | 83.1 us | 1.4 KB | 2.68 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 7.9 ms | 55.6 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 21.4 ms | 46.3 us | 961 B | 2.70 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 9.6 ms | 133 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 24.9 ms | 90.7 us | 1.0 KB | 2.60 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 186 ms | 1.0 ms | 10.4 MB | 1.00 |  |
| - | SkiaSharp | 319 ms | 961 us | 1.5 KB | 1.71 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 27.8 ms | 174 us | 0 B | 1.00 |  |
| Case=all-states | SkiaSharp | 58.9 ms | 306 us | 0 B | 2.12 |  |
| Case=mississippi | SDM new | 322 us | 2.9 us | 9 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 905 us | 7.9 us | 25 B | 2.81 |  |
| Case=utah | SDM new | 344 us | 1.1 us | 10 B | 1.00 |  |
| Case=utah | SkiaSharp | 710 us | 1.6 us | 19 B | 2.06 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 367 us | 5.1 us | 0 B | 1.00 |  |
| Case=Decorated | SkiaSharp | 2.0 ms | 22.7 us | 4.1 KB | 5.54 |  |
| Case=Outlined | SDM new | 13.8 ms | 47.7 us | 2.2 MB | 1.00 |  |
| Case=Outlined | SkiaSharp | 44.8 ms | 365 us | 3.0 KB | 3.25 |  |
| Case=Plain | SDM new | 338 us | 2.1 us | 10 B | 1.00 |  |
| Case=Plain | SkiaSharp | 1.7 ms | 15.0 us | 4.1 KB | 5.09 |  |
| Case=RepeatedGlyphs | SDM new | 332 us | 2.7 us | 10 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 1.8 ms | 14.1 us | 4.1 KB | 5.34 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 3.5 ms | 35.8 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SkiaSharp | 23.0 ms | 72.2 us | 16.4 KB | 6.48 |  |
| Case=DrawPolygon | SDM new | 695 us | 828 ns | 16 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 4.5 ms | 31.7 us | 7.1 KB | 6.50 |  |
| Case=EllipseStressTest | SDM new | 7.0 ms | 31.6 us | 114 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 49.9 ms | 233 us | 828 B | 7.17 |  |
| Case=FillPathGradientBrush | SDM new | 3.0 ms | 24.2 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 4.2 ms | 24.4 us | 901 B | 1.43 |  |
| Case=FillRectangle | SDM new | 657 us | 3.6 us | 25 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 1.5 ms | 7.6 us | 30 B | 2.29 |  |
| Case=FillWithPattern | SDM new | 205 us | 916 ns | 413 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 3.7 ms | 22.0 us | 261 B | 18.23 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 13.7 ms | 162 us | 56 B | 1.00 |  |
| - | SkiaSharp | 77.4 ms | 309 us | 88 B | 5.64 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.0 ms | 22.7 us | 120.4 KB | 1.00 | worst frame 3.47 ms, p99 3.41 ms, over 173 frames |
| Case=AnimationTick | SkiaSharp | 13.6 ms | 99.3 us | 17.1 KB | 4.56 | worst frame 14.62 ms, p99 14.62 ms, over 96 frames |
| Case=DataGrid | SDM new | 2.8 ms | 22.1 us | 319.2 KB | 1.00 |  |
| Case=DataGrid | SkiaSharp | 8.7 ms | 70.8 us | 81.5 KB | 3.08 |  |
| Case=DirtyRegion | SDM new | 206 us | 13.4 us | 21.9 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 459 us | 911 ns | 2.8 KB | 2.23 |  |
| Case=Effects | SDM new | 4.6 ms | 38.2 us | 133.4 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 14.5 ms | 88.9 us | 17.5 KB | 3.14 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 7.3 ms | 94.6 us | 126.5 KB | 1.00 |  |
| Case=OpacityLayers | SkiaSharp | 36.3 ms | 139 us | 6.6 KB | 5.00 |  |
| Case=WindowFrame-1080p | SDM new | 3.0 ms | 7.2 us | 118.9 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 13.0 ms | 122 us | 17.4 KB | 4.30 |  |
| Case=WindowFrame-4K | SDM new | 7.2 ms | 23.9 us | 119.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 40.4 ms | 343 us | 18.1 KB | 5.62 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 4.4 ms | 2.4 us | 123.3 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 19.5 ms | 187 us | 17.6 KB | 4.48 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 5.7 ms | 34.6 us | 123.4 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 26.6 ms | 272 us | 17.8 KB | 4.65 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 8.4 ms | 63.6 us | 65.6 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 44.0 ms | 232 us | 18.1 KB | 5.23 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 219 us | 2.2 us | 329 B | 1.00 |  |
| Case=Crop | SkiaSharp | 370 us | 1.8 us | 184 B | 1.69 |  |
| Case=Crop | Magick | 3.3 ms | 23.0 us | 2.2 KB | 14.93 |  |
| Case=Crop | NetVips | 852 us | 1.4 us | 2.1 KB | 3.89 |  |
| Case=Resize | SDM new | 3.6 ms | 38.1 us | 555.0 KB | 1.00 |  |
| Case=Resize | SkiaSharp | 2.4 ms | 6.4 us | 260 B | 0.66 |  |
| Case=Resize | Magick | 52.5 ms | 450 us | 2.9 KB | 14.57 |  |
| Case=Resize | NetVips | 8.0 ms | 63.9 us | 2.4 KB | 2.22 |  |
| Case=Rotate | SDM new | 9.7 ms | 78.1 us | 276.0 KB | 1.00 |  |
| Case=Rotate | SkiaSharp | 32.8 ms | 187 us | 1.3 KB | 3.36 |  |
| Case=Rotate | Magick | 818 ms | 7.4 ms | 5.9 KB | 83.90 |  |
| Case=Rotate | NetVips | 50.5 ms | 169 us | 2.9 KB | 5.18 |  |
| Case=Skew | SDM new | 9.4 ms | 149 us | 181.4 KB | 1.00 |  |
| Case=Skew | SkiaSharp | 33.9 ms | 221 us | 1.3 KB | 3.58 |  |
| Case=Skew | Magick | 686 ms | 2.4 ms | 5.9 KB | 72.55 |  |
| Case=Skew | NetVips | 40.9 ms | 248 us | 2.9 KB | 4.33 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 4.1 ms | 119 us | 5.4 KB | 1.00 |  |
| Case=Blur-1080p | SkiaSharp | 41.7 ms | 266 us | 320 B | 10.09 |  |
| Case=Blur-4K | SDM new | 13.5 ms | 300 us | 6.0 KB | 1.00 |  |
| Case=Blur-4K | SkiaSharp | 225 ms | 938 us | 3.5 KB | 16.73 |  |
| Case=Enlarge-1080p | SDM new | 8.5 ms | 66.9 us | 676.7 KB | 1.00 |  |
| Case=Enlarge-1080p | SkiaSharp | 27.3 ms | 227 us | 940 B | 3.22 |  |
| Case=Enlarge-4K | SDM new | 30.8 ms | 672 us | 1.3 MB | 1.00 |  |
| Case=Enlarge-4K | SkiaSharp | 111 ms | 593 us | 3.3 KB | 3.61 |  |
| Case=Rotate-1080p | SDM new | 13.8 ms | 240 us | 181.1 KB | 1.00 |  |
| Case=Rotate-1080p | SkiaSharp | 29.3 ms | 249 us | 940 B | 2.13 |  |
| Case=Rotate-4K | SDM new | 55.8 ms | 513 us | 316.1 KB | 1.00 |  |
| Case=Rotate-4K | SkiaSharp | 117 ms | 929 us | 3.3 KB | 2.10 |  |
| Case=Shadow-1080p | SDM new | 7.3 ms | 56.2 us | 8.0 KB | 1.00 |  |
| Case=Shadow-1080p | SkiaSharp | 31.7 ms | 80.5 us | 940 B | 4.34 |  |
| Case=Shadow-4K | SDM new | 33.2 ms | 616 us | 8.9 KB | 1.00 |  |
| Case=Shadow-4K | SkiaSharp | 183 ms | 237 us | 3.3 KB | 5.53 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 3.1 ms | 17.6 us | 319.0 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 9.1 ms | 63.3 us | 81.3 KB | 2.88 |  |
| Workers=1, Workload=DrawScene | SDM new | 3.1 ms | 11.0 us | 104 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 20.5 ms | 104 us | 8.8 KB | 6.53 |  |
| Workers=1, Workload=Effects | SDM new | 5.1 ms | 63.6 us | 133.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 15.5 ms | 96.2 us | 17.5 KB | 3.07 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 35.1 ms | 205 us | 436.8 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 64.1 ms | 233 us | 4.3 KB | 1.83 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 7.8 ms | 86.8 us | 126.5 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 37.4 ms | 155 us | 6.7 KB | 4.82 |  |
| Workers=1, Workload=WindowFrame | SDM new | 3.3 ms | 24.5 us | 118.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 13.4 ms | 190 us | 17.5 KB | 4.03 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 7.5 ms | 85.0 us | 119.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 44.8 ms | 299 us | 18.2 KB | 5.99 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 8.8 ms | 40.7 us | 65.6 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 48.6 ms | 302 us | 18.2 KB | 5.49 |  |
| Workers=16, Workload=DataGrid | SDM new | 20.9 ms | 690 us | 5.0 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 57.4 ms | 412 us | 1.3 MB | 2.74 |  |
| Workers=16, Workload=Effects | SDM new | 39.6 ms | 1.1 ms | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 88.4 ms | 5.2 ms | 275.4 KB | 2.23 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 48.6 ms | 695 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 176 ms | 6.1 ms | 90.0 KB | 3.62 |  |
| Workers=16, Workload=WindowFrame | SDM new | 18.8 ms | 706 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 68.8 ms | 2.6 ms | 273.8 KB | 3.66 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 77.4 ms | 668 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 205 ms | 3.6 ms | 278.0 KB | 2.64 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 92.3 ms | 2.2 ms | 1.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 227 ms | 5.1 ms | 278.0 KB | 2.46 |  |
| Workers=2, Workload=DataGrid | SDM new | 3.3 ms | 21.3 us | 638.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 10.3 ms | 333 us | 162.8 KB | 3.15 |  |
| Workers=2, Workload=DrawScene | SDM new | 3.5 ms | 16.0 us | 125 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 20.8 ms | 269 us | 17.2 KB | 6.03 |  |
| Workers=2, Workload=Effects | SDM new | 5.9 ms | 36.7 us | 259.1 KB | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 16.0 ms | 68.0 us | 34.6 KB | 2.72 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 36.8 ms | 396 us | 872.1 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 66.5 ms | 752 us | 6.4 KB | 1.81 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 8.3 ms | 136 us | 252.4 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 39.3 ms | 280 us | 12.3 KB | 4.73 |  |
| Workers=2, Workload=WindowFrame | SDM new | 3.5 ms | 26.2 us | 237.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 13.9 ms | 172 us | 34.6 KB | 3.96 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 7.8 ms | 37.9 us | 237.9 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 45.1 ms | 314 us | 35.3 KB | 5.78 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 9.1 ms | 42.7 us | 130.8 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 50.0 ms | 891 us | 35.3 KB | 5.47 |  |
| Workers=4, Workload=DataGrid | SDM new | 3.6 ms | 21.5 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 12.4 ms | 67.9 us | 325.4 KB | 3.43 |  |
| Workers=4, Workload=DrawScene | SDM new | 3.8 ms | 39.5 us | 125 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 22.3 ms | 603 us | 34.2 KB | 5.80 |  |
| Workers=4, Workload=Effects | SDM new | 7.6 ms | 163 us | 504.8 KB | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 16.8 ms | 373 us | 68.7 KB | 2.21 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 39.7 ms | 870 us | 1.7 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 64.8 ms | 426 us | 10.7 KB | 1.63 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 9.0 ms | 220 us | 504.6 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 39.5 ms | 620 us | 23.6 KB | 4.39 |  |
| Workers=4, Workload=WindowFrame | SDM new | 4.5 ms | 258 us | 475.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 14.4 ms | 122 us | 69.0 KB | 3.19 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 10.3 ms | 379 us | 475.3 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 46.5 ms | 210 us | 68.4 KB | 4.52 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 11.8 ms | 242 us | 261.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 53.2 ms | 607 us | 69.5 KB | 4.51 |  |
| Workers=8, Workload=DataGrid | SDM new | 8.3 ms | 244 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 26.2 ms | 842 us | 650.7 KB | 3.17 |  |
| Workers=8, Workload=Effects | SDM new | 17.5 ms | 1.4 ms | 1003.1 KB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 39.6 ms | 3.2 ms | 137.5 KB | 2.26 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 22.7 ms | 1.4 ms | 1009.6 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 89.1 ms | 2.2 ms | 47.1 KB | 3.92 |  |
| Workers=8, Workload=WindowFrame | SDM new | 8.3 ms | 404 us | 950.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 30.9 ms | 489 us | 137.9 KB | 3.73 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 34.4 ms | 755 us | 952.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 107 ms | 4.7 ms | 141.1 KB | 3.12 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 45.9 ms | 1.5 ms | 523.2 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 127 ms | 3.2 ms | 141.1 KB | 2.76 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 318 | 609 | 1110 | 1.92x | 3.49x | 319.0 KB | 319.1 KB | 1.00x |  |
| DataGrid | SkiaSharp | 110 | 193 | 323 | 1.75x | 2.93x | 81.3 KB | 81.3 KB | 0.29x |  |
| DrawScene | SDM new | 318 | 578 | 1042 | 1.82x | 3.27x | 104 B | 31 B | 1.00x |  |
| DrawScene | SkiaSharp | 48.8 | 96.0 | 180 | 1.97x | 3.68x | 8.8 KB | 8.5 KB | 0.17x |  |
| Effects | SDM new | 198 | 340 | 527 | 1.72x | 2.66x | 133.3 KB | 126.2 KB | 1.00x |  |
| Effects | SkiaSharp | 64.3 | 125 | 238 | 1.94x | 3.70x | 17.5 KB | 17.2 KB | 0.45x |  |
| LoadResizeSave | SDM new | 28.5 | 54.4 | 101 | 1.91x | 3.53x | 436.8 KB | 435.7 KB | 1.00x |  |
| LoadResizeSave | SkiaSharp | 15.6 | 30.1 | 61.7 | 1.93x | 3.95x | 4.3 KB | 2.7 KB | 0.61x |  |
| OpacityLayers | SDM new | 129 | 241 | 445 | 1.87x | 3.46x | 126.5 KB | 126.2 KB | 1.00x |  |
| OpacityLayers | SkiaSharp | 26.7 | 50.8 | 101 | 1.90x | 3.79x | 6.7 KB | 5.9 KB | 0.23x |  |
| WindowFrame | SDM new | 302 | 571 | 883 | 1.89x | 2.93x | 118.9 KB | 118.9 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 74.8 | 144 | 277 | 1.92x | 3.70x | 17.5 KB | 17.2 KB | 0.31x |  |
| WindowFrame4K | SDM new | 134 | 256 | 389 | 1.92x | 2.91x | 119.1 KB | 118.8 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 22.3 | 44.4 | 86.1 | 1.99x | 3.86x | 18.2 KB | 17.1 KB | 0.22x |  |
| WindowFrameZoom2 | SDM new | 113 | 219 | 339 | 1.94x | 2.99x | 65.6 KB | 65.4 KB | 1.00x |  |
| WindowFrameZoom2 | SkiaSharp | 20.6 | 40.0 | 75.1 | 1.94x | 3.65x | 18.2 KB | 17.4 KB | 0.22x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 302 | 571 | 883 | 967 | 851 | 95% | 73% | 40% | 18% |
| WindowFrame | SkiaSharp | 74.8 | 144 | 277 | 259 | 233 | 96% | 92% | 43% | 19% |
| WindowFrame4K | SDM new | 134 | 256 | 389 | 233 | 207 | 96% | 73% | 22% | 10% |
| WindowFrame4K | SkiaSharp | 22.3 | 44.4 | 86.1 | 74.6 | 78.1 | 99% | 96% | 42% | 22% |
| WindowFrameZoom2 | SDM new | 113 | 219 | 339 | 174 | 173 | 97% | 75% | 19% | 10% |
| WindowFrameZoom2 | SkiaSharp | 20.6 | 40.0 | 75.1 | 63.1 | 70.5 | 97% | 91% | 38% | 21% |
| DataGrid | SDM new | 318 | 609 | 1110 | 969 | 765 | 96% | 87% | 38% | 15% |
| DataGrid | SkiaSharp | 110 | 193 | 323 | 306 | 279 | 88% | 73% | 35% | 16% |
| OpacityLayers | SDM new | 129 | 241 | 445 | 352 | 330 | 94% | 87% | 34% | 16% |
| OpacityLayers | SkiaSharp | 26.7 | 50.8 | 101 | 89.8 | 91.0 | 95% | 95% | 42% | 21% |
| Effects | SDM new | 198 | 340 | 527 | 457 | 404 | 86% | 67% | 29% | 13% |
| Effects | SkiaSharp | 64.3 | 125 | 238 | 202 | 181 | 97% | 93% | 39% | 18% |
| DrawScene | SDM new | 318 | 578 | 1042 |  |  | 91% | 82% |  |  |
| DrawScene | SkiaSharp | 48.8 | 96.0 | 180 |  |  | 98% | 92% |  |  |
| LoadResizeSave | SDM new | 28.5 | 54.4 | 101 |  |  | 95% | 88% |  |  |
| LoadResizeSave | SkiaSharp | 15.6 | 30.1 | 61.7 |  |  | 96% | 99% |  |  |
