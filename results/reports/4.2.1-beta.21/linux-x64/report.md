# SDM 4.2.1-beta.21 on Linux x64, CPU only, December 31, 2026

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT 4.2.1-beta.21+79137395664598b9e1e440639a9838fe2d4b05f7, on the CPU
others:   SkiaSharp 4.154.0 (CPU, with SKGraphics.Init), Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0
machine:  cloud virtual machine, Intel Xeon @ 2.30 GHz (family 6, model 167), 4 virtual CPUs, 15 GB, x86_64, no GPU
runtime:  .NET 10.0.16 (every engine)
commit:   0393577
run:      December 31, 2026, 16:52 to 17:23 UTC, one suite and one engine at a time
```

## A. On the CPU: 95 tests

Both libraries draw on the processor. Time ratios here are SDM / SkiaSharp: below 1, SDM is faster. (The tables further down show the inverse.)

| SDM against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp 4.154.0 | 95 | **94** | 94 | 0 | 1 |
| - without the 7 tests SkiaSharp draws differently | 88 | **88** | 88 | 0 | 0 |
| SkiaSharp 3.119.1, an older version | 95 | **86** | 77 | 11 | 7 |
| - without the 7 tests SkiaSharp draws differently | 88 | **81** | 72 | 11 | 5 |

**SkiaSharp 4 is slow on Linux x64.** Its older version 3.119.1 draws the same shapes, text and frames up to 5.8 times as fast on this machine, so much of SDM's lead over
4.154.0 comes from that. Both ran with `SKGraphics.Init()`.

The 7 tests: DrawShapes FillPathGradientBrush and FillWithPattern, Processing Resize, LoadResizeSave, Throughput LoadResizeSave with 1, 2 and 4 workers.

Where SDM is slower than SkiaSharp 4.154.0: Processing Resize (3.590 against 2.292 ms).

Where SDM is slower than SkiaSharp 3.119.1:

| Test | SDM, ms | SkiaSharp 3.119.1, ms | Ratio |
|---|---:|---:|---:|
| DrawShapes Case=FillPathGradientBrush | 2.622 | 1.075 | 2.44 |
| DrawText Case=Outlined | 11.613 | 7.722 | 1.50 |
| DrawText Case=Plain | 0.282 | 0.276 | 1.02 |
| Processing Case=Resize | 3.590 | 1.717 | 2.09 |
| Processing Case=Rotate | 15.642 | 13.980 | 1.12 |
| Throughput Workers=16, Workload=OpacityLayers | 69.091 | 54.983 | 1.26 |
| Throughput Workers=4, Workload=OpacityLayers | 16.006 | 13.877 | 1.15 |
| Throughput Workers=8, Workload=WindowFrame | 11.229 | 11.147 | 1.01 |
| UiFrame Case=DirtyRegion | 0.140 | 0.096 | 1.46 |

Conditions: nothing else ran on the machine. The suites with close or noisy results ran three times, the last time with the engines reversed, and the report has the medians: Throughput for all,
DrawText, FillPolygon, UiFrame and Processing for SDM and SkiaSharp 3.119.1. The other suites ran once.

## B. On the graphics card

Not measured: this machine has none.

## Overview

| Suite | Case | SDM new | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 268 ms | 652 ms (2.43x) | 1.34 s (5.01x) | 358 ms (1.33x) | 316 ms (1.18x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 10.9 ms | 26.6 ms (2.44x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.0 ms | 19.6 ms (2.44x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 9.1 ms | 22.0 ms (2.43x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 14.4 ms | 39.8 ms (2.77x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.6 ms | 21.4 ms (2.49x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 10.1 ms | 24.2 ms (2.40x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 74.6 ms | 192 ms (2.57x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 49.0 ms | 129 ms (2.63x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 58.4 ms | 144 ms (2.47x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 150 ms | 376 ms (2.50x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 95.5 ms | 242 ms (2.53x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 120 ms | 289 ms (2.41x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 17.9 ms | 44.5 ms (2.49x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 11.6 ms | 31.7 ms (2.73x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 14.7 ms | 35.1 ms (2.39x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.0 ms | 6.7 ms (2.28x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.6 ms | 3.7 ms (2.26x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.0 ms | 4.5 ms (2.21x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.2 ms | 30.5 ms (2.32x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 8.0 ms | 19.3 ms (2.43x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 8.9 ms | 21.7 ms (2.44x) |  |  |  |
| JpegDecode | - | 171 ms | 286 ms (1.67x) |  |  |  |
| FillPolygon | Case=all-states | 27.9 ms | 60.0 ms (2.15x) |  |  |  |
| FillPolygon | Case=mississippi | 290 us | 789 us (2.72x) |  |  |  |
| FillPolygon | Case=utah | 325 us | 602 us (1.85x) |  |  |  |
| DrawText | Case=Decorated | 299 us | 1.8 ms (6.05x) |  |  |  |
| DrawText | Case=Outlined | 11.6 ms | 36.1 ms (3.11x) |  |  |  |
| DrawText | Case=Plain | 282 us | 1.5 ms (5.32x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 264 us | 1.6 ms (5.90x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 2.8 ms | 21.1 ms (7.47x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 547 us | 4.2 ms (7.65x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 5.9 ms | 46.9 ms (8.01x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 2.6 ms | 3.9 ms (1.50x) |  |  |  |
| DrawShapes | Case=FillRectangle | 573 us | 1.2 ms (2.14x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 171 us | 3.4 ms (19.77x) |  |  |  |
| MapRender | - | 13.5 ms | 80.9 ms (6.01x) |  |  |  |
| UiFrame | Case=AnimationTick | 2.7 ms | 11.8 ms (4.42x) |  |  |  |
| UiFrame | Case=DataGrid | 2.5 ms | 8.2 ms (3.28x) |  |  |  |
| UiFrame | Case=DirtyRegion | 140 us | 379 us (2.70x) |  |  |  |
| UiFrame | Case=Effects | 4.7 ms | 15.2 ms (3.23x) |  |  |  |
| UiFrame | Case=OpacityLayers | 8.0 ms | 33.4 ms (4.17x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 2.6 ms | 10.9 ms (4.11x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 6.8 ms | 43.5 ms (6.41x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 3.9 ms | 19.6 ms (5.10x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 5.1 ms | 27.7 ms (5.49x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 8.0 ms | 47.2 ms (5.90x) |  |  |  |
| Processing | Case=Crop | 214 us | 336 us (1.57x) | 2.5 ms (11.82x) | 958 us (4.47x) |  |
| Processing | Case=Resize | 3.6 ms | 2.3 ms (0.64x) | 48.6 ms (13.54x) | 8.2 ms (2.30x) |  |
| Processing | Case=Rotate | 15.6 ms | 37.7 ms (2.41x) | 711 ms (45.44x) | 45.4 ms (2.90x) |  |
| Processing | Case=Skew | 11.1 ms | 39.3 ms (3.54x) | 635 ms (57.14x) | 38.0 ms (3.42x) |  |
| LargeImages | Case=Blur-1080p | 5.3 ms | 47.3 ms (8.90x) |  |  |  |
| LargeImages | Case=Blur-4K | 23.3 ms | 216 ms (9.27x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 10.7 ms | 25.8 ms (2.41x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 36.9 ms | 108 ms (2.92x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 18.0 ms | 30.1 ms (1.67x) |  |  |  |
| LargeImages | Case=Rotate-4K | 69.2 ms | 115 ms (1.66x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 8.1 ms | 38.1 ms (4.69x) |  |  |  |
| LargeImages | Case=Shadow-4K | 42.1 ms | 196 ms (4.65x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 2.7 ms | 8.0 ms (2.92x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 3.0 ms | 18.0 ms (6.04x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 4.9 ms | 14.8 ms (3.00x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 29.0 ms | 55.2 ms (1.90x) |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 8.3 ms | 34.6 ms (4.16x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 2.9 ms | 11.5 ms (4.00x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.5 ms | 42.3 ms (5.00x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 9.9 ms | 45.7 ms (4.60x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 29.2 ms | 62.9 ms (2.16x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 47.9 ms | 77.9 ms (1.63x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 69.1 ms | 154 ms (2.23x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 27.3 ms | 65.6 ms (2.40x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 108 ms | 186 ms (1.73x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 114 ms | 217 ms (1.90x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 2.9 ms | 10.9 ms (3.72x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 2.9 ms | 19.1 ms (6.69x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 6.0 ms | 16.8 ms (2.81x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 31.0 ms | 61.4 ms (1.98x) |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 9.0 ms | 36.6 ms (4.07x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.8 ms | 12.4 ms (3.25x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 15.6 ms | 46.0 ms (2.94x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 17.9 ms | 49.3 ms (2.75x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 5.0 ms | 13.3 ms (2.65x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 4.9 ms | 22.9 ms (4.64x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 11.1 ms | 20.5 ms (1.85x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 41.5 ms | 77.0 ms (1.85x) |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 16.0 ms | 37.6 ms (2.35x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 5.4 ms | 14.8 ms (2.75x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 26.5 ms | 49.0 ms (1.85x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 31.4 ms | 58.7 ms (1.87x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 11.3 ms | 30.6 ms (2.72x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 22.2 ms | 47.8 ms (2.16x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 33.0 ms | 85.2 ms (2.58x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 11.2 ms | 32.4 ms (2.88x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 50.5 ms | 95.5 ms (1.89x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 62.4 ms | 118 ms (1.90x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 268 ms | 1.5 ms | 66.5 MB | 1.00 |  |
| - | SkiaSharp | 652 ms | 1.7 ms | 8.6 KB | 2.43 |  |
| - | SkiaSharp TargetSize | 392 ms | 3.0 ms | 12.2 KB | 1.46 |  |
| - | Magick | 1.34 s | 8.3 ms | 66.5 KB | 5.01 |  |
| - | Magick SizeHint | 333 ms | 277 us | 71.7 KB | 1.24 |  |
| - | NetVips | 358 ms | 2.5 ms | 32.8 KB | 1.33 |  |
| - | NetVips FullDecode | 514 ms | 3.9 ms | 41.6 KB | 1.92 |  |
| - | MagicScaler | 316 ms | 955 us | 15.7 KB | 1.18 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 10.9 ms | 54.0 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 26.6 ms | 33.9 us | 1.0 KB | 2.44 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.0 ms | 64.1 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 19.6 ms | 187 us | 344 B | 2.44 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 9.1 ms | 41.5 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 22.0 ms | 27.1 us | 961 B | 2.43 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 14.4 ms | 50.4 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 39.8 ms | 32.5 us | 1.4 KB | 2.77 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 8.6 ms | 26.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 21.4 ms | 63.4 us | 961 B | 2.49 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 10.1 ms | 21.9 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 24.2 ms | 125 us | 1.0 KB | 2.40 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 74.6 ms | 233 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 192 ms | 229 us | 4.6 KB | 2.57 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 49.0 ms | 285 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 129 ms | 310 us | 4.6 KB | 2.63 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 58.4 ms | 117 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 144 ms | 115 us | 4.6 KB | 2.47 |  |
| Image=large.jpg, Quality=100 | SDM new | 150 ms | 2.4 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 376 ms | 1.5 ms | 4.6 KB | 2.50 |  |
| Image=large.jpg, Quality=75 | SDM new | 95.5 ms | 136 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 242 ms | 747 us | 4.6 KB | 2.53 |  |
| Image=large.jpg, Quality=90 | SDM new | 120 ms | 737 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 289 ms | 972 us | 4.6 KB | 2.41 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 17.9 ms | 130 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 44.5 ms | 208 us | 1.4 KB | 2.49 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 11.6 ms | 48.0 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 31.7 ms | 192 us | 1.4 KB | 2.73 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 14.7 ms | 207 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 35.1 ms | 60.3 us | 1.4 KB | 2.39 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.0 ms | 6.1 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.7 ms | 5.9 us | 479 B | 2.28 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.6 ms | 5.1 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.7 ms | 9.7 us | 434 B | 2.26 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.0 ms | 6.9 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.5 ms | 10.3 us | 434 B | 2.21 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.2 ms | 150 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 30.5 ms | 97.9 us | 1.4 KB | 2.32 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 8.0 ms | 61.6 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 19.3 ms | 58.7 us | 884 B | 2.43 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 8.9 ms | 47.8 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 21.7 ms | 91.4 us | 961 B | 2.44 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 171 ms | 4.0 ms | 10.4 MB | 1.00 |  |
| - | SkiaSharp | 286 ms | 8.0 ms | 1.5 KB | 1.67 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 27.9 ms | 208 us | 0 B | 1.00 |  |
| Case=all-states | SkiaSharp | 60.0 ms | 291 us | 0 B | 2.15 |  |
| Case=mississippi | SDM new | 290 us | 4.2 us | 3 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 789 us | 2.6 us | 22 B | 2.72 |  |
| Case=utah | SDM new | 325 us | 346 ns | 10 B | 1.00 |  |
| Case=utah | SkiaSharp | 602 us | 4.0 us | 17 B | 1.85 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 299 us | 395 ns | 0 B | 1.00 |  |
| Case=Decorated | SkiaSharp | 1.8 ms | 5.0 us | 4.1 KB | 6.05 |  |
| Case=Outlined | SDM new | 11.6 ms | 53.7 us | 2.2 MB | 1.00 |  |
| Case=Outlined | SkiaSharp | 36.1 ms | 35.5 us | 3.0 KB | 3.11 |  |
| Case=Plain | SDM new | 282 us | 2.2 us | 8 B | 1.00 |  |
| Case=Plain | SkiaSharp | 1.5 ms | 6.4 us | 4.1 KB | 5.32 |  |
| Case=RepeatedGlyphs | SDM new | 264 us | 152 ns | 8 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 1.6 ms | 1.9 us | 4.1 KB | 5.90 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 2.8 ms | 10.0 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SkiaSharp | 21.1 ms | 36.3 us | 16.4 KB | 7.47 |  |
| Case=DrawPolygon | SDM new | 547 us | 2.6 us | 13 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 4.2 ms | 11.8 us | 7.1 KB | 7.65 |  |
| Case=EllipseStressTest | SDM new | 5.9 ms | 9.4 us | 114 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 46.9 ms | 81.6 us | 828 B | 8.01 |  |
| Case=FillPathGradientBrush | SDM new | 2.6 ms | 4.8 us | 6.5 KB | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 3.9 ms | 842 ns | 901 B | 1.50 |  |
| Case=FillRectangle | SDM new | 573 us | 291 ns | 23 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 1.2 ms | 2.1 us | 26 B | 2.14 |  |
| Case=FillWithPattern | SDM new | 171 us | 355 ns | 412 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 3.4 ms | 901 ns | 261 B | 19.77 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 13.5 ms | 291 us | 56 B | 1.00 |  |
| - | SkiaSharp | 80.9 ms | 275 us | 88 B | 6.01 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 2.7 ms | 14.5 us | 120.4 KB | 1.00 | worst frame 3.55 ms, p99 3.47 ms, over 226 frames |
| Case=AnimationTick | SkiaSharp | 11.8 ms | 40.9 us | 17.1 KB | 4.42 | worst frame 13.55 ms, p99 13.37 ms, over 105 frames |
| Case=DataGrid | SDM new | 2.5 ms | 2.4 us | 319.2 KB | 1.00 |  |
| Case=DataGrid | SkiaSharp | 8.2 ms | 24.9 us | 81.5 KB | 3.28 |  |
| Case=DirtyRegion | SDM new | 140 us | 447 ns | 21.9 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 379 us | 1.2 us | 2.8 KB | 2.70 |  |
| Case=Effects | SDM new | 4.7 ms | 43.8 us | 133.4 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 15.2 ms | 113 us | 17.4 KB | 3.23 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 8.0 ms | 87.4 us | 126.9 KB | 1.00 |  |
| Case=OpacityLayers | SkiaSharp | 33.4 ms | 74.5 us | 6.6 KB | 4.17 |  |
| Case=WindowFrame-1080p | SDM new | 2.6 ms | 3.5 us | 118.9 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 10.9 ms | 24.5 us | 17.4 KB | 4.11 |  |
| Case=WindowFrame-4K | SDM new | 6.8 ms | 31.7 us | 119.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 43.5 ms | 417 us | 18.1 KB | 6.41 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 3.9 ms | 24.6 us | 123.3 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 19.6 ms | 166 us | 17.7 KB | 5.10 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 5.1 ms | 7.2 us | 123.4 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 27.7 ms | 248 us | 18.1 KB | 5.49 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 8.0 ms | 60.0 us | 65.6 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 47.2 ms | 121 us | 18.1 KB | 5.90 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 214 us | 5.5 us | 329 B | 1.00 |  |
| Case=Crop | SkiaSharp | 336 us | 2.1 us | 184 B | 1.57 |  |
| Case=Crop | Magick | 2.5 ms | 23.5 us | 2.2 KB | 11.82 |  |
| Case=Crop | NetVips | 958 us | 24.8 us | 2.1 KB | 4.47 |  |
| Case=Resize | SDM new | 3.6 ms | 158 us | 533.3 KB | 1.00 |  |
| Case=Resize | SkiaSharp | 2.3 ms | 13.4 us | 246 B | 0.64 |  |
| Case=Resize | Magick | 48.6 ms | 248 us | 2.9 KB | 13.54 |  |
| Case=Resize | NetVips | 8.2 ms | 86.1 us | 2.4 KB | 2.30 |  |
| Case=Rotate | SDM new | 15.6 ms | 249 us | 270.2 KB | 1.00 |  |
| Case=Rotate | SkiaSharp | 37.7 ms | 70.9 us | 1.3 KB | 2.41 |  |
| Case=Rotate | Magick | 711 ms | 1.3 ms | 5.9 KB | 45.44 |  |
| Case=Rotate | NetVips | 45.4 ms | 598 us | 2.9 KB | 2.90 |  |
| Case=Skew | SDM new | 11.1 ms | 359 us | 181.5 KB | 1.00 |  |
| Case=Skew | SkiaSharp | 39.3 ms | 437 us | 1.3 KB | 3.54 |  |
| Case=Skew | Magick | 635 ms | 2.3 ms | 5.9 KB | 57.14 |  |
| Case=Skew | NetVips | 38.0 ms | 284 us | 2.9 KB | 3.42 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 5.3 ms | 112 us | 5.4 KB | 1.00 |  |
| Case=Blur-1080p | SkiaSharp | 47.3 ms | 401 us | 320 B | 8.90 |  |
| Case=Blur-4K | SDM new | 23.3 ms | 937 us | 5.6 KB | 1.00 |  |
| Case=Blur-4K | SkiaSharp | 216 ms | 1.3 ms | 3.5 KB | 9.27 |  |
| Case=Enlarge-1080p | SDM new | 10.7 ms | 329 us | 663.2 KB | 1.00 |  |
| Case=Enlarge-1080p | SkiaSharp | 25.8 ms | 80.2 us | 664 B | 2.41 |  |
| Case=Enlarge-4K | SDM new | 36.9 ms | 1.8 ms | 1.3 MB | 1.00 |  |
| Case=Enlarge-4K | SkiaSharp | 108 ms | 366 us | 3.3 KB | 2.92 |  |
| Case=Rotate-1080p | SDM new | 18.0 ms | 300 us | 181.2 KB | 1.00 |  |
| Case=Rotate-1080p | SkiaSharp | 30.1 ms | 31.1 us | 940 B | 1.67 |  |
| Case=Rotate-4K | SDM new | 69.2 ms | 697 us | 331.0 KB | 1.00 |  |
| Case=Rotate-4K | SkiaSharp | 115 ms | 834 us | 3.3 KB | 1.66 |  |
| Case=Shadow-1080p | SDM new | 8.1 ms | 75.6 us | 8.0 KB | 1.00 |  |
| Case=Shadow-1080p | SkiaSharp | 38.1 ms | 328 us | 940 B | 4.69 |  |
| Case=Shadow-4K | SDM new | 42.1 ms | 384 us | 8.9 KB | 1.00 |  |
| Case=Shadow-4K | SkiaSharp | 196 ms | 1.8 ms | 3.3 KB | 4.65 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 2.7 ms | 26.2 us | 319.2 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 8.0 ms | 64.3 us | 81.3 KB | 2.92 |  |
| Workers=1, Workload=DrawScene | SDM new | 3.0 ms | 108 us | 83 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 18.0 ms | 32.4 us | 8.8 KB | 6.04 |  |
| Workers=1, Workload=Effects | SDM new | 4.9 ms | 46.6 us | 133.4 KB | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 14.8 ms | 176 us | 17.4 KB | 3.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 29.0 ms | 111 us | 436.9 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 55.2 ms | 440 us | 3.2 KB | 1.90 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 8.3 ms | 64.8 us | 126.9 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 34.6 ms | 121 us | 6.7 KB | 4.16 |  |
| Workers=1, Workload=WindowFrame | SDM new | 2.9 ms | 13.0 us | 119.0 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 11.5 ms | 39.3 us | 17.2 KB | 4.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.5 ms | 745 us | 119.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 42.3 ms | 126 us | 18.2 KB | 5.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 9.9 ms | 449 us | 65.8 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 45.7 ms | 522 us | 18.2 KB | 4.60 |  |
| Workers=16, Workload=DataGrid | SDM new | 29.2 ms | 798 us | 5.0 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 62.9 ms | 1.3 ms | 1.3 MB | 2.16 |  |
| Workers=16, Workload=Effects | SDM new | 47.9 ms | 1.9 ms | 1.9 MB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 77.9 ms | 4.2 ms | 278.3 KB | 1.63 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 69.1 ms | 5.7 ms | 2.0 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 154 ms | 6.3 ms | 94.2 KB | 2.23 |  |
| Workers=16, Workload=WindowFrame | SDM new | 27.3 ms | 1.9 ms | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 65.6 ms | 479 us | 275.9 KB | 2.40 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 108 ms | 4.0 ms | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 186 ms | 5.9 ms | 278.0 KB | 1.73 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 114 ms | 5.2 ms | 1.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 217 ms | 7.1 ms | 278.0 KB | 1.90 |  |
| Workers=2, Workload=DataGrid | SDM new | 2.9 ms | 51.4 us | 638.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 10.9 ms | 193 us | 162.8 KB | 3.72 |  |
| Workers=2, Workload=DrawScene | SDM new | 2.9 ms | 43.2 us | 94 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 19.1 ms | 139 us | 16.6 KB | 6.69 |  |
| Workers=2, Workload=Effects | SDM new | 6.0 ms | 58.7 us | 259.3 KB | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 16.8 ms | 335 us | 34.7 KB | 2.81 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 31.0 ms | 649 us | 872.1 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 61.4 ms | 2.4 ms | 5.3 KB | 1.98 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 9.0 ms | 49.3 us | 253.2 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 36.6 ms | 156 us | 12.3 KB | 4.07 |  |
| Workers=2, Workload=WindowFrame | SDM new | 3.8 ms | 212 us | 237.8 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 12.4 ms | 99.4 us | 34.6 KB | 3.25 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 15.6 ms | 1.3 ms | 238.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 46.0 ms | 485 us | 35.3 KB | 2.94 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 17.9 ms | 1.5 ms | 131.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 49.3 ms | 938 us | 35.3 KB | 2.75 |  |
| Workers=4, Workload=DataGrid | SDM new | 5.0 ms | 72.5 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 13.3 ms | 242 us | 325.4 KB | 2.65 |  |
| Workers=4, Workload=DrawScene | SDM new | 4.9 ms | 135 us | 188 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 22.9 ms | 560 us | 33.8 KB | 4.64 |  |
| Workers=4, Workload=Effects | SDM new | 11.1 ms | 262 us | 506.6 KB | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 20.5 ms | 190 us | 68.9 KB | 1.85 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 41.5 ms | 196 us | 1.7 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 77.0 ms | 5.7 ms | 10.7 KB | 1.85 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 16.0 ms | 285 us | 506.2 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 37.6 ms | 1.1 ms | 23.6 KB | 2.35 |  |
| Workers=4, Workload=WindowFrame | SDM new | 5.4 ms | 96.8 us | 475.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 14.8 ms | 368 us | 68.9 KB | 2.75 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 26.5 ms | 362 us | 476.8 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 49.0 ms | 518 us | 69.5 KB | 1.85 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 31.4 ms | 637 us | 262.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 58.7 ms | 175 us | 69.5 KB | 1.87 |  |
| Workers=8, Workload=DataGrid | SDM new | 11.3 ms | 212 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 30.6 ms | 1.7 ms | 651.1 KB | 2.72 |  |
| Workers=8, Workload=Effects | SDM new | 22.2 ms | 762 us | 1008.0 KB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 47.8 ms | 827 us | 137.5 KB | 2.16 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 33.0 ms | 1.8 ms | 1012.6 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 85.2 ms | 461 us | 47.1 KB | 2.58 |  |
| Workers=8, Workload=WindowFrame | SDM new | 11.2 ms | 249 us | 951.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 32.4 ms | 917 us | 137.9 KB | 2.88 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 50.5 ms | 1.1 ms | 952.2 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 95.5 ms | 925 us | 136.9 KB | 1.89 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 62.4 ms | 2.5 ms | 523.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 118 ms | 3.7 ms | 141.1 KB | 1.90 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 364 | 684 | 795 | 1.88x | 2.18x | 319.2 KB | 319.2 KB | 1.00x |  |
| DataGrid | SkiaSharp | 124 | 184 | 300 | 1.48x | 2.41x | 81.3 KB | 81.3 KB | 0.38x |  |
| DrawScene | SDM new | 336 | 699 | 809 | 2.08x | 2.41x | 83 B | 47 B | 1.00x |  |
| DrawScene | SkiaSharp | 55.6 | 104 | 174 | 1.88x | 3.14x | 8.8 KB | 8.5 KB | 0.22x |  |
| Effects | SDM new | 202 | 336 | 361 | 1.66x | 1.78x | 133.4 KB | 126.6 KB | 1.00x |  |
| Effects | SkiaSharp | 67.4 | 119 | 195 | 1.77x | 2.90x | 17.4 KB | 17.2 KB | 0.54x |  |
| LoadResizeSave | SDM new | 34.5 | 64.4 | 96.4 | 1.87x | 2.79x | 436.9 KB | 435.7 KB | 1.00x |  |
| LoadResizeSave | SkiaSharp | 18.1 | 32.6 | 52.0 | 1.80x | 2.87x | 3.2 KB | 2.7 KB | 0.54x |  |
| OpacityLayers | SDM new | 120 | 223 | 250 | 1.85x | 2.08x | 126.9 KB | 126.6 KB | 1.00x |  |
| OpacityLayers | SkiaSharp | 28.9 | 54.7 | 106 | 1.89x | 3.68x | 6.7 KB | 5.9 KB | 0.43x |  |
| WindowFrame | SDM new | 348 | 525 | 746 | 1.51x | 2.14x | 119.0 KB | 118.9 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 87.0 | 161 | 271 | 1.85x | 3.11x | 17.2 KB | 17.2 KB | 0.36x |  |
| WindowFrame4K | SDM new | 118 | 128 | 151 | 1.08x | 1.28x | 119.1 KB | 119.2 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 23.6 | 43.5 | 81.6 | 1.84x | 3.46x | 18.2 KB | 17.4 KB | 0.54x |  |
| WindowFrameZoom2 | SDM new | 101 | 112 | 127 | 1.11x | 1.27x | 65.8 KB | 65.6 KB | 1.00x |  |
| WindowFrameZoom2 | SkiaSharp | 21.9 | 40.6 | 68.2 | 1.86x | 3.12x | 18.2 KB | 17.4 KB | 0.53x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 348 | 525 | 746 | 712 | 586 | 75% | 54% | 26% | 11% |
| WindowFrame | SkiaSharp | 87.0 | 161 | 271 | 247 | 244 | 93% | 78% | 35% | 18% |
| WindowFrame4K | SDM new | 118 | 128 | 151 | 159 | 149 | 54% | 32% | 17% | 8% |
| WindowFrame4K | SkiaSharp | 23.6 | 43.5 | 81.6 | 83.7 | 86.0 | 92% | 86% | 44% | 23% |
| WindowFrameZoom2 | SDM new | 101 | 112 | 127 | 128 | 140 | 55% | 32% | 16% | 9% |
| WindowFrameZoom2 | SkiaSharp | 21.9 | 40.6 | 68.2 | 67.6 | 73.8 | 93% | 78% | 39% | 21% |
| DataGrid | SDM new | 364 | 684 | 795 | 711 | 549 | 94% | 55% | 24% | 9% |
| DataGrid | SkiaSharp | 124 | 184 | 300 | 261 | 254 | 74% | 60% | 26% | 13% |
| OpacityLayers | SDM new | 120 | 223 | 250 | 243 | 232 | 93% | 52% | 25% | 12% |
| OpacityLayers | SkiaSharp | 28.9 | 54.7 | 106 | 93.9 | 104 | 95% | 92% | 41% | 23% |
| Effects | SDM new | 202 | 336 | 361 | 360 | 334 | 83% | 45% | 22% | 10% |
| Effects | SkiaSharp | 67.4 | 119 | 195 | 167 | 205 | 89% | 72% | 31% | 19% |
| DrawScene | SDM new | 336 | 699 | 809 |  |  | 104% | 60% |  |  |
| DrawScene | SkiaSharp | 55.6 | 104 | 174 |  |  | 94% | 78% |  |  |
| LoadResizeSave | SDM new | 34.5 | 64.4 | 96.4 |  |  | 93% | 70% |  |  |
| LoadResizeSave | SkiaSharp | 18.1 | 32.6 | 52.0 |  |  | 90% | 72% |  |  |
