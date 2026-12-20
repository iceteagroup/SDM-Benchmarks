# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC and Impeller are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  e04b9485d32cf60aea3c83699fe42574f97be049
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/50648317916
machine: Apple M1 (Virtual), 3 logical cores, macOS 26.7.3 (arm64)
sdm:     bench/lib/sdm (branch: main, commit: 5d24eff)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 191 ms (0.61x) | 312 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.0 ms (0.73x) | 17.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.3 ms (1.29x) | 8.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.5 ms (0.83x) | 12.6 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 17.9 ms (0.69x) | 26.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.8 ms (1.00x) | 10.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.5 ms (0.80x) | 15.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 99.0 ms (0.77x) | 128 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 54.5 ms (0.66x) | 81.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 74.2 ms (0.78x) | 94.8 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 148 ms (0.68x) | 218 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 133 ms (1.18x) | 112 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 150 ms (0.85x) | 176 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 27.7 ms (1.29x) | 21.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 13.4 ms (1.03x) | 13.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 25.4 ms (1.28x) | 19.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.8 ms (1.05x) | 4.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 3.6 ms (1.95x) | 1.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 4.1 ms (1.61x) | 2.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 15.6 ms (0.89x) | 17.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 10.6 ms (1.27x) | 8.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 13.8 ms (1.48x) | 9.4 ms |
| JpegDecode | - | 345 ms (2.56x) | 135 ms |
| FillPolygon | Case=all-states | 20.3 ms (0.78x) | 25.9 ms |
| FillPolygon | Case=mississippi | 348 us (0.97x) | 359 us |
| FillPolygon | Case=utah | 327 us (1.19x) | 274 us |
| DrawText | Case=Decorated | 648 us (2.00x) | 323 us |
| DrawText | Case=Outlined | 18.5 ms (1.56x) | 11.9 ms |
| DrawText | Case=Plain | 450 us (1.56x) | 288 us |
| DrawText | Case=RepeatedGlyphs | 564 us (2.28x) | 248 us |
| DrawShapes | Case=DrawBeziers | 9.3 ms (2.91x) | 3.2 ms |
| DrawShapes | Case=DrawPolygon | 1.2 ms (0.90x) | 1.3 ms |
| DrawShapes | Case=EllipseStressTest | 12.1 ms (0.87x) | 13.9 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.2 ms (0.90x) | 2.5 ms |
| DrawShapes | Case=FillRectangle | 1.1 ms (0.80x) | 1.3 ms |
| DrawShapes | Case=FillWithPattern | 190 us (0.40x) | 474 us |
| MapRender | - | 28.6 ms (0.89x) | 32.2 ms |
| UiFrame | Case=AnimationTick | 7.2 ms (1.08x) | 6.7 ms |
| UiFrame | Case=DataGrid | 8.1 ms (3.73x) | 2.2 ms |
| UiFrame | Case=DirtyRegion | 235 us (1.69x) | 139 us |
| UiFrame | Case=Effects | 9.9 ms (0.49x) | 20.4 ms |
| UiFrame | Case=OpacityLayers | 11.9 ms (1.32x) | 9.0 ms |
| UiFrame | Case=WindowFrame-1080p | 4.8 ms (1.30x) | 3.7 ms |
| UiFrame | Case=WindowFrame-4K | 10.5 ms (0.75x) | 14.0 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.5 ms (1.11x) | 5.9 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.1 ms (0.92x) | 8.8 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 13.9 ms (0.96x) | 14.6 ms |
| Processing | Case=Crop | 126 us (0.33x) | 376 us |
| Processing | Case=Resize | 12.4 ms (4.19x) | 3.0 ms |
| Processing | Case=Rotate | 17.0 ms (1.67x) | 10.2 ms |
| Processing | Case=Skew | 13.9 ms (1.57x) | 8.9 ms |
| GaussianBlur | - |  | 73.9 ms |
| Throughput | Workers=1, Workload=DataGrid | 5.3 ms (3.19x) | 1.7 ms |
| Throughput | Workers=1, Workload=DrawScene | 4.1 ms (1.25x) | 3.3 ms |
| Throughput | Workers=1, Workload=Effects | 8.0 ms (0.53x) | 15.0 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 29.4 ms (0.96x) | 30.6 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 10.3 ms (1.40x) | 7.4 ms |
| Throughput | Workers=1, Workload=WindowFrame | 3.5 ms (1.06x) | 3.3 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.9 ms (0.66x) | 13.5 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 9.8 ms (0.64x) | 15.2 ms |
| Throughput | Workers=16, Workload=DataGrid | 33.2 ms (0.17x) | 196 ms |
| Throughput | Workers=16, Workload=Effects | 70.3 ms (0.56x) | 125 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 74.7 ms (1.20x) | 62.3 ms |
| Throughput | Workers=16, Workload=WindowFrame | 24.5 ms (0.38x) | 64.3 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 60.6 ms (0.49x) | 124 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 81.8 ms (0.46x) | 179 ms |
| Throughput | Workers=2, Workload=DataGrid | 5.3 ms (0.37x) | 14.3 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.5 ms (1.61x) | 3.4 ms |
| Throughput | Workers=2, Workload=Effects | 9.7 ms (0.53x) | 18.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 30.2 ms (0.70x) | 43.1 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 15.4 ms (1.44x) | 10.7 ms |
| Throughput | Workers=2, Workload=WindowFrame | 7.5 ms (1.28x) | 5.8 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 15.1 ms (0.65x) | 23.3 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 14.8 ms (0.57x) | 25.9 ms |
| Throughput | Workers=4, Workload=DataGrid | 13.0 ms (0.27x) | 47.8 ms |
| Throughput | Workers=4, Workload=DrawScene | 10.6 ms (1.00x) | 10.6 ms |
| Throughput | Workers=4, Workload=Effects | 20.7 ms (0.49x) | 42.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 58.3 ms (0.78x) | 74.6 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 21.7 ms (1.13x) | 19.3 ms |
| Throughput | Workers=4, Workload=WindowFrame | 8.7 ms (0.48x) | 18.0 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 17.0 ms (0.51x) | 33.1 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 19.3 ms (0.37x) | 51.6 ms |
| Throughput | Workers=8, Workload=DataGrid | 16.6 ms (0.14x) | 120 ms |
| Throughput | Workers=8, Workload=Effects | 31.0 ms (0.40x) | 77.8 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 33.2 ms (1.01x) | 32.9 ms |
| Throughput | Workers=8, Workload=WindowFrame | 12.6 ms (0.38x) | 32.8 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 30.2 ms (0.46x) | 66.2 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 42.2 ms (0.47x) | 90.8 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 191 ms | 7.5 ms | 29.4 MB | 0.61 |  |
| - | SkiaSharp | 312 ms | 9.9 ms | 8.1 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 246 ms | 17.6 ms | 7.8 KB | 0.79 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.0 ms | 451 us | 5.0 MB | 0.73 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 17.7 ms | 844 us | 449 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.3 ms | 992 us | 4.9 MB | 1.29 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.8 ms | 698 us | 410 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.5 ms | 289 us | 5.0 MB | 0.83 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 12.6 ms | 312 us | 446 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 17.9 ms | 917 us | 5.0 MB | 0.69 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 26.0 ms | 822 us | 608 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.8 ms | 462 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.8 ms | 363 us | 425 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 12.5 ms | 53.1 us | 5.0 MB | 0.80 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 15.5 ms | 784 us | 444 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 99.0 ms | 2.5 ms | 30.8 MB | 0.77 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 128 ms | 5.8 ms | 2.8 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 54.5 ms | 1.3 ms | 30.7 MB | 0.66 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 81.9 ms | 2.5 ms | 868 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 74.2 ms | 4.6 ms | 30.8 MB | 0.78 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 94.8 ms | 5.6 ms | 2.4 KB | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 148 ms | 1.1 ms | 60.9 MB | 0.68 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 218 ms | 11.6 ms | 1.9 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 133 ms | 3.5 ms | 60.9 MB | 1.18 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 112 ms | 2.8 ms | 1.4 KB | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 150 ms | 9.7 ms | 60.9 MB | 0.85 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 176 ms | 6.9 ms | 2.8 KB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 27.7 ms | 892 us | 8.1 MB | 1.29 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.4 ms | 331 us | 846 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 13.4 ms | 359 us | 8.2 MB | 1.03 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 13.0 ms | 421 us | 476 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 25.4 ms | 1.5 ms | 8.2 MB | 1.28 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 19.9 ms | 1.7 ms | 449 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.8 ms | 329 us | 917.6 KB | 1.05 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 4.6 ms | 84.9 us | 366 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 3.6 ms | 235 us | 917.8 KB | 1.95 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.8 ms | 23.2 us | 357 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 4.1 ms | 133 us | 920.2 KB | 1.61 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.5 ms | 70.0 us | 384 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 15.6 ms | 1.5 ms | 5.0 MB | 0.89 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 17.4 ms | 511 us | 453 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 10.6 ms | 638 us | 4.9 MB | 1.27 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 8.3 ms | 282 us | 503 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 13.8 ms | 1.9 ms | 4.9 MB | 1.48 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 9.4 ms | 116 us | 410 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 345 ms | 18.9 ms | 155.7 MB | 2.56 |  |
| - | SkiaSharp | 135 ms | 3.8 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 20.3 ms | 592 us | 0 B | 0.78 |  |
| Case=all-states | SkiaSharp | 25.9 ms | 2.0 ms | 320 B | 1.00 |  |
| Case=mississippi | SDM new | 348 us | 24.4 us | 2 B | 0.97 |  |
| Case=mississippi | SkiaSharp | 359 us | 28.6 us | 2 B | 1.00 |  |
| Case=utah | SDM new | 327 us | 16.3 us | 0 B | 1.19 |  |
| Case=utah | SkiaSharp | 274 us | 18.6 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 648 us | 83.6 us | 1.2 KB | 2.00 |  |
| Case=Decorated | SkiaSharp | 323 us | 24.4 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 18.5 ms | 1.1 ms | 2.7 MB | 1.56 |  |
| Case=Outlined | SkiaSharp | 11.9 ms | 397 us | 2.3 KB | 1.00 |  |
| Case=Plain | SDM new | 450 us | 25.6 us | 0 B | 1.56 |  |
| Case=Plain | SkiaSharp | 288 us | 12.6 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 564 us | 25.5 us | 0 B | 2.28 |  |
| Case=RepeatedGlyphs | SkiaSharp | 248 us | 5.5 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 9.3 ms | 451 us | 0 B | 2.91 |  |
| Case=DrawBeziers | SkiaSharp | 3.2 ms | 42.3 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.2 ms | 116 us | 8 B | 0.90 |  |
| Case=DrawPolygon | SkiaSharp | 1.3 ms | 84.3 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 12.1 ms | 321 us | 0 B | 0.87 |  |
| Case=EllipseStressTest | SkiaSharp | 13.9 ms | 353 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.2 ms | 72.4 us | 6.4 KB | 0.90 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.5 ms | 147 us | 832 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.1 ms | 176 us | 30 B | 0.80 |  |
| Case=FillRectangle | SkiaSharp | 1.3 ms | 150 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 190 us | 1.9 us | 410 B | 0.40 |  |
| Case=FillWithPattern | SkiaSharp | 474 us | 25.9 us | 196 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 28.6 ms | 2.4 ms | 256.1 KB | 0.89 |  |
| - | SkiaSharp | 32.2 ms | 249 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 7.2 ms | 397 us | 223.4 KB | 1.08 | worst frame 11.89 ms, p99 11.89 ms, over 35 frames |
| Case=AnimationTick | SkiaSharp | 6.7 ms | 608 us | 17.1 KB | 1.00 | worst frame 17.48 ms, p99 13.51 ms, over 305 frames |
| Case=DataGrid | SDM new | 8.1 ms | 272 us | 343.4 KB | 3.73 |  |
| Case=DataGrid | SkiaSharp | 2.2 ms | 42.1 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 235 us | 7.7 us | 22.6 KB | 1.69 |  |
| Case=DirtyRegion | SkiaSharp | 139 us | 4.4 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 9.9 ms | 704 us | 643.6 KB | 0.49 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 20.4 ms | 1.5 ms | 17.0 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 11.9 ms | 194 us | 219.9 KB | 1.32 |  |
| Case=OpacityLayers | SkiaSharp | 9.0 ms | 366 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.8 ms | 274 us | 134.3 KB | 1.30 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.7 ms | 120 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 10.5 ms | 630 us | 161.0 KB | 0.75 |  |
| Case=WindowFrame-4K | SkiaSharp | 14.0 ms | 703 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 6.5 ms | 199 us | 130.8 KB | 1.11 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 5.9 ms | 36.1 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 8.1 ms | 133 us | 130.9 KB | 0.92 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.8 ms | 294 us | 17.2 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 13.9 ms | 397 us | 68.7 KB | 0.96 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 14.6 ms | 97.2 us | 17.2 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 126 us | 5.8 us | 288 B | 0.33 |  |
| Case=Crop | SkiaSharp | 376 us | 15.2 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 12.4 ms | 1.8 ms | 213.8 KB | 4.19 |  |
| Case=Resize | SkiaSharp | 3.0 ms | 31.1 us | 207 B | 1.00 |  |
| Case=Rotate | SDM new | 17.0 ms | 294 us | 1.7 KB | 1.67 |  |
| Case=Rotate | SkiaSharp | 10.2 ms | 108 us | 341 B | 1.00 |  |
| Case=Skew | SDM new | 13.9 ms | 291 us | 1.5 KB | 1.57 |  |
| Case=Skew | SkiaSharp | 8.9 ms | 92.2 us | 328 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 73.9 ms | 832 us | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 5.3 ms | 27.9 us | 353.9 KB | 3.19 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.7 ms | 3.9 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 4.1 ms | 139 us | 42 B | 1.25 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.3 ms | 26.6 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 8.0 ms | 321 us | 549.4 KB | 0.53 |  |
| Workers=1, Workload=Effects | SkiaSharp | 15.0 ms | 117 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 29.4 ms | 162 us | 1.0 MB | 0.96 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 30.6 ms | 477 us | 2.7 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 10.3 ms | 103 us | 214.0 KB | 1.40 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 7.4 ms | 67.1 us | 5.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 3.5 ms | 6.2 us | 134.3 KB | 1.06 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.3 ms | 38.4 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.9 ms | 257 us | 138.3 KB | 0.66 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 13.5 ms | 168 us | 17.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 9.8 ms | 107 us | 68.8 KB | 0.64 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 15.2 ms | 659 us | 17.2 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 33.2 ms | 424 us | 6.1 MB | 0.17 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 196 ms | 25.9 ms | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 70.3 ms | 5.4 ms | 51.1 MB | 0.56 |  |
| Workers=16, Workload=Effects | SkiaSharp | 125 ms | 287 us | 274.1 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 74.7 ms | 4.2 ms | 6.8 MB | 1.20 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 62.3 ms | 2.8 ms | 90.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 24.5 ms | 90.4 us | 3.0 MB | 0.38 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 64.3 ms | 875 us | 274.2 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 60.6 ms | 789 us | 3.5 MB | 0.49 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 124 ms | 4.2 ms | 274.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 81.8 ms | 1.8 ms | 1.1 MB | 0.46 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 179 ms | 10.1 ms | 274.7 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 5.3 ms | 40.2 us | 661.8 KB | 0.37 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 14.3 ms | 510 us | 162.6 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.5 ms | 129 us | 48 B | 1.61 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.4 ms | 21.2 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 9.7 ms | 184 us | 1.3 MB | 0.53 |  |
| Workers=2, Workload=Effects | SkiaSharp | 18.4 ms | 74.7 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 30.2 ms | 66.0 us | 2.0 MB | 0.70 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 43.1 ms | 972 us | 5.1 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 15.4 ms | 187 us | 433.5 KB | 1.44 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 10.7 ms | 382 us | 11.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 7.5 ms | 185 us | 276.5 KB | 1.28 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 5.8 ms | 130 us | 34.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 15.1 ms | 80.2 us | 337.8 KB | 0.65 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 23.3 ms | 808 us | 34.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 14.8 ms | 1.5 ms | 137.6 KB | 0.57 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 25.9 ms | 1.3 ms | 34.4 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 13.0 ms | 138 us | 1.4 MB | 0.27 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 47.8 ms | 1.5 ms | 325.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 10.6 ms | 55.5 us | 177 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 10.6 ms | 355 us | 33.2 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 20.7 ms | 912 us | 4.2 MB | 0.49 |  |
| Workers=4, Workload=Effects | SkiaSharp | 42.5 ms | 754 us | 68.5 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 58.3 ms | 2.9 ms | 4.1 MB | 0.78 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 74.6 ms | 5.4 ms | 9.8 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 21.7 ms | 698 us | 1.2 MB | 1.13 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 19.3 ms | 1.1 ms | 22.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 8.7 ms | 238 us | 600.8 KB | 0.48 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 18.0 ms | 784 us | 68.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 17.0 ms | 732 us | 675.3 KB | 0.51 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 33.1 ms | 1.1 ms | 68.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 19.3 ms | 633 us | 274.7 KB | 0.37 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 51.6 ms | 2.8 ms | 68.7 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 16.6 ms | 197 us | 2.8 MB | 0.14 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 120 ms | 5.7 ms | 650.5 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 31.0 ms | 402 us | 14.3 MB | 0.40 |  |
| Workers=8, Workload=Effects | SkiaSharp | 77.8 ms | 4.6 ms | 136.7 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 33.2 ms | 1.1 ms | 2.4 MB | 1.01 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 32.9 ms | 1.2 ms | 45.2 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 12.6 ms | 54.0 us | 1.3 MB | 0.38 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 32.8 ms | 1.7 ms | 137.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 30.2 ms | 366 us | 1.7 MB | 0.46 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 66.2 ms | 1.5 ms | 137.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 42.2 ms | 3.3 ms | 549.9 KB | 0.47 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 90.8 ms | 2.5 ms | 137.3 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 188 | 380 | 308 | 2.02x | 1.63x | 353.9 KB | 349.9 KB | 3.68x |  |
| DataGrid | SkiaSharp | 601 | 140 | 83.6 | 0.23x | 0.14x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 244 | 362 | 378 | 1.48x | 1.55x | 42 B | 44 B | 1.00x |  |
| DrawScene | SkiaSharp | 305 | 583 | 377 | 1.91x | 1.23x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 125 | 206 | 193 | 1.64x | 1.54x | 549.4 KB | 1.0 MB | 2.05x |  |
| Effects | SkiaSharp | 66.7 | 109 | 94.2 | 1.63x | 1.41x | 17.1 KB | 17.1 KB | 1.00x |  |
| LoadResizeSave | SDM new | 34.0 | 66.3 | 68.7 | 1.95x | 2.02x | 1.0 MB | 1.0 MB | 1.28x |  |
| LoadResizeSave | SkiaSharp | 32.6 | 46.4 | 53.6 | 1.42x | 1.64x | 2.7 KB | 2.4 KB | 1.00x |  |
| OpacityLayers | SDM new | 97.3 | 130 | 184 | 1.34x | 1.89x | 214.0 KB | 305.4 KB | 0.89x |  |
| OpacityLayers | SkiaSharp | 136 | 188 | 207 | 1.38x | 1.53x | 5.7 KB | 5.7 KB | 1.00x |  |
| WindowFrame | SDM new | 288 | 267 | 461 | 0.93x | 1.60x | 134.3 KB | 150.2 KB | 2.07x |  |
| WindowFrame | SkiaSharp | 306 | 343 | 223 | 1.12x | 0.73x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 113 | 133 | 236 | 1.18x | 2.09x | 138.3 KB | 168.8 KB | 1.95x |  |
| WindowFrame4K | SkiaSharp | 74.2 | 85.9 | 121 | 1.16x | 1.63x | 17.2 KB | 17.2 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 102 | 135 | 208 | 1.32x | 2.03x | 68.8 KB | 68.7 KB | 2.68x |  |
| WindowFrameZoom2 | SkiaSharp | 65.6 | 77.3 | 77.6 | 1.18x | 1.18x | 17.2 KB | 17.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 288 | 267 | 461 | 634 | 654 | 46% | 40% | 28% | 14% |
| WindowFrame | SkiaSharp | 306 | 343 | 223 | 244 | 249 | 56% | 18% | 10% | 5% |
| WindowFrame4K | SDM new | 113 | 133 | 236 | 265 | 264 | 59% | 52% | 29% | 15% |
| WindowFrame4K | SkiaSharp | 74.2 | 85.9 | 121 | 121 | 129 | 58% | 41% | 20% | 11% |
| WindowFrameZoom2 | SDM new | 102 | 135 | 208 | 189 | 196 | 66% | 51% | 23% | 12% |
| WindowFrameZoom2 | SkiaSharp | 65.6 | 77.3 | 77.6 | 88.1 | 89.1 | 59% | 30% | 17% | 8% |
| DataGrid | SDM new | 188 | 380 | 308 | 483 | 482 | 101% | 41% | 32% | 16% |
| DataGrid | SkiaSharp | 601 | 140 | 83.6 | 66.8 | 81.6 | 12% | 3% | 1% | 1% |
| OpacityLayers | SDM new | 97.3 | 130 | 184 | 241 | 214 | 67% | 47% | 31% | 14% |
| OpacityLayers | SkiaSharp | 136 | 188 | 207 | 243 | 257 | 69% | 38% | 22% | 12% |
| Effects | SDM new | 125 | 206 | 193 | 258 | 228 | 82% | 38% | 26% | 11% |
| Effects | SkiaSharp | 66.7 | 109 | 94.2 | 103 | 128 | 81% | 35% | 19% | 12% |
| DrawScene | SDM new | 244 | 362 | 378 |  |  | 74% | 39% |  |  |
| DrawScene | SkiaSharp | 305 | 583 | 377 |  |  | 95% | 31% |  |  |
| LoadResizeSave | SDM new | 34.0 | 66.3 | 68.7 |  |  | 98% | 51% |  |  |
| LoadResizeSave | SkiaSharp | 32.6 | 46.4 | 53.6 |  |  | 71% | 41% |  |  |
