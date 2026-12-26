# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  beca51a782f288e93eb564a7da10dc8141022265
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52015334875
machine: Apple M1 (Virtual), 3 logical cores, macOS 26.7.3 (arm64)
sdm:     bench/lib/sdm (package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0, branch: main, commit: 7a8076c)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 182 ms (0.56x) | 325 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 15.1 ms (1.13x) | 13.3 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.9 ms (1.10x) | 8.1 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 9.9 ms (0.95x) | 10.5 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 18.1 ms (0.80x) | 22.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 11.3 ms (1.09x) | 10.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 13.0 ms (0.90x) | 14.4 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 91.8 ms (0.86x) | 106 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 64.5 ms (1.11x) | 58.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 71.8 ms (0.82x) | 87.8 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 151 ms (0.79x) | 192 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 119 ms (1.11x) | 107 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 130 ms (0.79x) | 165 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.8 ms (1.00x) | 21.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 12.4 ms (0.85x) | 14.6 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 17.7 ms (0.92x) | 19.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.0 ms (1.04x) | 3.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.4 ms (1.11x) | 2.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.2 ms (1.23x) | 2.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.6 ms (0.82x) | 16.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 9.4 ms (1.05x) | 9.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 10.6 ms (0.94x) | 11.3 ms |
| JpegDecode | - | 178 ms (1.18x) | 150 ms |
| FillPolygon | Case=all-states | 21.0 ms (1.09x) | 19.2 ms |
| FillPolygon | Case=mississippi | 334 us (1.58x) | 212 us |
| FillPolygon | Case=utah | 284 us (1.49x) | 192 us |
| DrawText | Case=Decorated | 446 us (1.19x) | 375 us |
| DrawText | Case=Outlined | 14.4 ms (1.54x) | 9.4 ms |
| DrawText | Case=Plain | 431 us (1.87x) | 230 us |
| DrawText | Case=RepeatedGlyphs | 445 us (2.04x) | 218 us |
| DrawShapes | Case=DrawBeziers | 5.9 ms (1.37x) | 4.3 ms |
| DrawShapes | Case=DrawPolygon | 1.5 ms (1.53x) | 958 us |
| DrawShapes | Case=EllipseStressTest | 16.7 ms (1.28x) | 13.0 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.3 ms (1.79x) | 1.8 ms |
| DrawShapes | Case=FillRectangle | 822 us (1.29x) | 635 us |
| DrawShapes | Case=FillWithPattern | 261 us (0.59x) | 439 us |
| MapRender | - | 26.9 ms (0.97x) | 27.7 ms |
| UiFrame | Case=AnimationTick | 3.7 ms (0.97x) | 3.8 ms |
| UiFrame | Case=DataGrid | 6.0 ms (2.79x) | 2.1 ms |
| UiFrame | Case=DirtyRegion | 349 us (3.07x) | 114 us |
| UiFrame | Case=Effects | 8.1 ms (0.53x) | 15.3 ms |
| UiFrame | Case=OpacityLayers | 9.0 ms (1.35x) | 6.7 ms |
| UiFrame | Case=WindowFrame-1080p | 3.3 ms (0.92x) | 3.6 ms |
| UiFrame | Case=WindowFrame-4K | 10.4 ms (0.71x) | 14.7 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.7 ms (0.82x) | 6.9 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.6 ms (0.69x) | 9.6 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 10.2 ms (0.60x) | 17.1 ms |
| Processing | Case=Crop | 127 us (0.35x) | 363 us |
| Processing | Case=Resize | 5.8 ms (1.73x) | 3.3 ms |
| Processing | Case=Rotate | 11.8 ms (1.07x) | 11.1 ms |
| Processing | Case=Skew | 10.3 ms (1.14x) | 9.0 ms |
| GaussianBlur | - |  | 76.8 ms |
| Throughput | Workers=1, Workload=DataGrid | 7.5 ms (4.10x) | 1.8 ms |
| Throughput | Workers=1, Workload=DrawScene | 4.2 ms (0.99x) | 4.3 ms |
| Throughput | Workers=1, Workload=Effects | 5.8 ms (0.34x) | 17.2 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 34.3 ms (1.08x) | 31.8 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 8.9 ms (1.21x) | 7.3 ms |
| Throughput | Workers=1, Workload=WindowFrame | 3.2 ms (0.66x) | 4.8 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.1 ms (0.54x) | 14.9 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 8.7 ms (0.51x) | 17.1 ms |
| Throughput | Workers=16, Workload=DataGrid | 49.6 ms (0.32x) | 156 ms |
| Throughput | Workers=16, Workload=Effects | 76.4 ms (0.53x) | 144 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 83.2 ms (1.24x) | 67.1 ms |
| Throughput | Workers=16, Workload=WindowFrame | 35.3 ms (0.55x) | 64.0 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 63.9 ms (0.46x) | 139 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 88.0 ms (0.56x) | 157 ms |
| Throughput | Workers=2, Workload=DataGrid | 5.9 ms (0.63x) | 9.3 ms |
| Throughput | Workers=2, Workload=DrawScene | 3.9 ms (0.88x) | 4.4 ms |
| Throughput | Workers=2, Workload=Effects | 7.7 ms (0.34x) | 22.8 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 30.3 ms (0.88x) | 34.5 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 9.9 ms (1.06x) | 9.3 ms |
| Throughput | Workers=2, Workload=WindowFrame | 5.5 ms (1.02x) | 5.4 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 15.2 ms (0.90x) | 16.9 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 14.1 ms (0.75x) | 18.7 ms |
| Throughput | Workers=4, Workload=DataGrid | 14.0 ms (0.35x) | 40.0 ms |
| Throughput | Workers=4, Workload=DrawScene | 9.4 ms (1.26x) | 7.4 ms |
| Throughput | Workers=4, Workload=Effects | 19.2 ms (0.57x) | 33.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 60.7 ms (0.97x) | 62.4 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 22.8 ms (1.73x) | 13.1 ms |
| Throughput | Workers=4, Workload=WindowFrame | 10.8 ms (0.74x) | 14.5 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 28.0 ms (1.00x) | 28.1 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 25.4 ms (0.73x) | 34.6 ms |
| Throughput | Workers=8, Workload=DataGrid | 27.2 ms (0.34x) | 80.7 ms |
| Throughput | Workers=8, Workload=Effects | 35.1 ms (0.60x) | 58.7 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 42.1 ms (1.37x) | 30.8 ms |
| Throughput | Workers=8, Workload=WindowFrame | 23.5 ms (0.76x) | 30.9 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 57.6 ms (0.87x) | 65.9 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 50.2 ms (0.73x) | 68.4 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 182 ms | 6.4 ms | 29.4 MB | 0.56 |  |
| - | SkiaSharp | 325 ms | 10.1 ms | 8.1 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 204 ms | 3.0 ms | 9.1 KB | 0.63 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 15.1 ms | 605 us | 5.0 MB | 1.13 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 13.3 ms | 175 us | 449 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.9 ms | 234 us | 5.0 MB | 1.10 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.1 ms | 264 us | 396 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 9.9 ms | 295 us | 5.0 MB | 0.95 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 10.5 ms | 257 us | 446 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 18.1 ms | 203 us | 4.9 MB | 0.80 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 22.8 ms | 1.3 ms | 740 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 11.3 ms | 417 us | 4.9 MB | 1.09 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.4 ms | 618 us | 470 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 13.0 ms | 407 us | 5.0 MB | 0.90 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 14.4 ms | 1.3 ms | 540 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 91.8 ms | 2.0 ms | 30.8 MB | 0.86 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 106 ms | 6.9 ms | 1.6 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 64.5 ms | 3.1 ms | 30.8 MB | 1.11 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 58.0 ms | 4.2 ms | 846 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 71.8 ms | 2.2 ms | 30.8 MB | 0.82 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 87.8 ms | 5.9 ms | 1.4 KB | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 151 ms | 3.3 ms | 60.9 MB | 0.79 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 192 ms | 7.7 ms | 2.8 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 119 ms | 2.7 ms | 60.9 MB | 1.11 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 107 ms | 3.0 ms | 2.3 KB | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 130 ms | 5.4 ms | 60.9 MB | 0.79 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 165 ms | 4.9 ms | 1.9 KB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 21.8 ms | 295 us | 8.2 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.8 ms | 261 us | 519 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 12.4 ms | 252 us | 8.1 MB | 0.85 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 14.6 ms | 295 us | 476 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 17.7 ms | 685 us | 8.1 MB | 0.92 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 19.3 ms | 1.4 ms | 475 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.0 ms | 106 us | 917.6 KB | 1.04 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.9 ms | 136 us | 366 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.4 ms | 107 us | 915.4 KB | 1.11 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.1 ms | 66.0 us | 365 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.2 ms | 119 us | 921.2 KB | 1.23 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.6 ms | 109 us | 369 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.6 ms | 452 us | 4.9 MB | 0.82 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 16.7 ms | 522 us | 549 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 9.4 ms | 462 us | 5.0 MB | 1.05 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 9.0 ms | 156 us | 485 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 10.6 ms | 313 us | 5.0 MB | 0.94 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 11.3 ms | 299 us | 410 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 178 ms | 9.2 ms | 155.7 MB | 1.18 |  |
| - | SkiaSharp | 150 ms | 12.9 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 21.0 ms | 1.3 ms | 0 B | 1.09 |  |
| Case=all-states | SkiaSharp | 19.2 ms | 297 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 334 us | 24.6 us | 3 B | 1.58 |  |
| Case=mississippi | SkiaSharp | 212 us | 9.1 us | 1 B | 1.00 |  |
| Case=utah | SDM new | 284 us | 13.0 us | 0 B | 1.49 |  |
| Case=utah | SkiaSharp | 192 us | 10.1 us | 1 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 446 us | 14.7 us | 1.2 KB | 1.19 |  |
| Case=Decorated | SkiaSharp | 375 us | 14.9 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 14.4 ms | 460 us | 2.7 MB | 1.54 |  |
| Case=Outlined | SkiaSharp | 9.4 ms | 104 us | 2.3 KB | 1.00 |  |
| Case=Plain | SDM new | 431 us | 40.5 us | 0 B | 1.87 |  |
| Case=Plain | SkiaSharp | 230 us | 4.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 445 us | 23.5 us | 0 B | 2.04 |  |
| Case=RepeatedGlyphs | SkiaSharp | 218 us | 10.1 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.9 ms | 37.1 us | 0 B | 1.37 |  |
| Case=DrawBeziers | SkiaSharp | 4.3 ms | 136 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.5 ms | 138 us | 0 B | 1.53 |  |
| Case=DrawPolygon | SkiaSharp | 958 us | 56.9 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 16.7 ms | 1.9 ms | 96 B | 1.28 |  |
| Case=EllipseStressTest | SkiaSharp | 13.0 ms | 1.6 ms | 80 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.3 ms | 192 us | 6.4 KB | 1.79 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.8 ms | 43.3 us | 842 B | 1.00 |  |
| Case=FillRectangle | SDM new | 822 us | 71.9 us | 5 B | 1.29 |  |
| Case=FillRectangle | SkiaSharp | 635 us | 15.3 us | 4 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 261 us | 4.2 us | 410 B | 0.59 |  |
| Case=FillWithPattern | SkiaSharp | 439 us | 10.6 us | 194 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 26.9 ms | 399 us | 256.1 KB | 0.97 |  |
| - | SkiaSharp | 27.7 ms | 182 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.7 ms | 86.7 us | 153.0 KB | 0.97 | worst frame 11.96 ms, p99 9.10 ms, over 114 frames |
| Case=AnimationTick | SkiaSharp | 3.8 ms | 119 us | 17.1 KB | 1.00 | worst frame 11.89 ms, p99 8.98 ms, over 419 frames |
| Case=DataGrid | SDM new | 6.0 ms | 54.2 us | 336.1 KB | 2.79 |  |
| Case=DataGrid | SkiaSharp | 2.1 ms | 180 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 349 us | 49.4 us | 21.8 KB | 3.07 |  |
| Case=DirtyRegion | SkiaSharp | 114 us | 932 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 8.1 ms | 256 us | 562.3 KB | 0.53 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 15.3 ms | 295 us | 17.2 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 9.0 ms | 161 us | 209.4 KB | 1.35 |  |
| Case=OpacityLayers | SkiaSharp | 6.7 ms | 35.2 us | 5.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 3.3 ms | 26.6 us | 130.1 KB | 0.92 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.6 ms | 12.7 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 10.4 ms | 389 us | 134.1 KB | 0.71 |  |
| Case=WindowFrame-4K | SkiaSharp | 14.7 ms | 506 us | 17.2 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 5.7 ms | 523 us | 126.5 KB | 0.82 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.9 ms | 120 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 6.6 ms | 444 us | 126.6 KB | 0.69 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 9.6 ms | 108 us | 17.2 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 10.2 ms | 158 us | 68.9 KB | 0.60 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 17.1 ms | 319 us | 17.1 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 127 us | 10.5 us | 288 B | 0.35 |  |
| Case=Crop | SkiaSharp | 363 us | 4.0 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 5.8 ms | 123 us | 491.8 KB | 1.73 |  |
| Case=Resize | SkiaSharp | 3.3 ms | 101 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 11.8 ms | 512 us | 252.7 KB | 1.07 |  |
| Case=Rotate | SkiaSharp | 11.1 ms | 350 us | 272 B | 1.00 |  |
| Case=Skew | SDM new | 10.3 ms | 188 us | 145.6 KB | 1.14 |  |
| Case=Skew | SkiaSharp | 9.0 ms | 196 us | 352 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 76.8 ms | 2.5 ms | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 7.5 ms | 1.1 ms | 353.9 KB | 4.10 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.8 ms | 26.0 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 4.2 ms | 277 us | 0 B | 0.99 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 4.3 ms | 237 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 5.8 ms | 219 us | 460.8 KB | 0.34 |  |
| Workers=1, Workload=Effects | SkiaSharp | 17.2 ms | 796 us | 17.2 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 34.3 ms | 976 us | 1.0 MB | 1.08 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 31.8 ms | 1.2 ms | 2.7 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 8.9 ms | 295 us | 209.4 KB | 1.21 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 7.3 ms | 209 us | 5.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 3.2 ms | 94.2 us | 130.1 KB | 0.66 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 4.8 ms | 188 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.1 ms | 53.1 us | 134.1 KB | 0.54 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 14.9 ms | 714 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 8.7 ms | 47.3 us | 68.7 KB | 0.51 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 17.1 ms | 695 us | 17.2 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 49.6 ms | 693 us | 6.1 MB | 0.32 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 156 ms | 2.8 ms | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 76.4 ms | 3.5 ms | 55.3 MB | 0.53 |  |
| Workers=16, Workload=Effects | SkiaSharp | 144 ms | 6.5 ms | 275.1 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 83.2 ms | 7.8 ms | 6.8 MB | 1.24 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 67.1 ms | 3.7 ms | 90.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 35.3 ms | 1.9 ms | 2.9 MB | 0.55 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 64.0 ms | 1.5 ms | 274.2 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 63.9 ms | 1.5 ms | 4.9 MB | 0.46 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 139 ms | 7.1 ms | 274.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 88.0 ms | 4.0 ms | 1.1 MB | 0.56 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 157 ms | 5.2 ms | 274.7 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 5.9 ms | 112 us | 667.0 KB | 0.63 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 9.3 ms | 444 us | 162.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 3.9 ms | 82.1 us | 48 B | 0.88 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 4.4 ms | 133 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 7.7 ms | 110 us | 690.9 KB | 0.34 |  |
| Workers=2, Workload=Effects | SkiaSharp | 22.8 ms | 254 us | 34.1 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 30.3 ms | 464 us | 2.0 MB | 0.88 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 34.5 ms | 504 us | 5.1 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 9.9 ms | 65.9 us | 414.9 KB | 1.06 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 9.3 ms | 211 us | 11.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 5.5 ms | 171 us | 260.1 KB | 1.02 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 5.4 ms | 205 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 15.2 ms | 1.1 ms | 371.9 KB | 0.90 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 16.9 ms | 179 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 14.1 ms | 302 us | 137.7 KB | 0.75 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 18.7 ms | 265 us | 34.3 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 14.0 ms | 497 us | 1.3 MB | 0.35 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 40.0 ms | 1.4 ms | 325.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 9.4 ms | 171 us | 165 B | 1.26 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 7.4 ms | 131 us | 33.2 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 19.2 ms | 675 us | 3.8 MB | 0.57 |  |
| Workers=4, Workload=Effects | SkiaSharp | 33.5 ms | 1.3 ms | 68.5 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 60.7 ms | 1.3 ms | 6.7 MB | 0.97 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 62.4 ms | 2.0 ms | 10.0 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 22.8 ms | 1.2 ms | 1002.0 KB | 1.73 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 13.1 ms | 203 us | 22.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 10.8 ms | 593 us | 597.6 KB | 0.74 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 14.5 ms | 224 us | 68.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 28.0 ms | 2.1 ms | 706.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 28.1 ms | 530 us | 68.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 25.4 ms | 466 us | 275.3 KB | 0.73 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 34.6 ms | 1.4 ms | 68.7 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 27.2 ms | 734 us | 3.1 MB | 0.34 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 80.7 ms | 2.3 ms | 650.5 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 35.1 ms | 735 us | 14.3 MB | 0.60 |  |
| Workers=8, Workload=Effects | SkiaSharp | 58.7 ms | 118 us | 137.1 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 42.1 ms | 1.3 ms | 2.4 MB | 1.37 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 30.8 ms | 2.5 ms | 45.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 23.5 ms | 3.5 ms | 1.3 MB | 0.76 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 30.9 ms | 519 us | 137.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 57.6 ms | 4.4 ms | 1.7 MB | 0.87 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 65.9 ms | 3.4 ms | 137.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 50.2 ms | 1.1 ms | 549.9 KB | 0.73 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 68.4 ms | 1.8 ms | 137.3 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 133 | 342 | 286 | 2.56x | 2.15x | 353.9 KB | 339.1 KB | 2.86x |  |
| DataGrid | SkiaSharp | 546 | 216 | 100 | 0.40x | 0.18x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 238 | 518 | 426 | 2.17x | 1.79x | 0 B | 41 B | 0.79x |  |
| DrawScene | SkiaSharp | 235 | 457 | 538 | 1.94x | 2.28x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 173 | 260 | 209 | 1.50x | 1.21x | 460.8 KB | 981.6 KB | 1.75x |  |
| Effects | SkiaSharp | 58.0 | 87.7 | 119 | 1.51x | 2.06x | 17.2 KB | 17.1 KB | 1.00x |  |
| LoadResizeSave | SDM new | 29.2 | 66.0 | 65.9 | 2.26x | 2.26x | 1.0 MB | 1.7 MB | 1.03x |  |
| LoadResizeSave | SkiaSharp | 31.4 | 57.9 | 64.1 | 1.84x | 2.04x | 2.7 KB | 2.5 KB | 1.00x |  |
| OpacityLayers | SDM new | 113 | 202 | 176 | 1.80x | 1.56x | 209.4 KB | 250.5 KB | 0.58x |  |
| OpacityLayers | SkiaSharp | 136 | 215 | 304 | 1.58x | 2.24x | 5.7 KB | 5.6 KB | 1.00x |  |
| WindowFrame | SDM new | 317 | 365 | 371 | 1.15x | 1.17x | 130.1 KB | 149.4 KB | 1.34x |  |
| WindowFrame | SkiaSharp | 208 | 373 | 276 | 1.79x | 1.33x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 124 | 131 | 143 | 1.06x | 1.15x | 134.1 KB | 176.7 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 67.1 | 119 | 142 | 1.77x | 2.12x | 17.1 KB | 17.2 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 115 | 142 | 158 | 1.23x | 1.37x | 68.7 KB | 68.8 KB | 1.36x |  |
| WindowFrameZoom2 | SkiaSharp | 58.5 | 107 | 116 | 1.83x | 1.98x | 17.2 KB | 17.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 317 | 365 | 371 | 341 | 453 | 57% | 29% | 13% | 9% |
| WindowFrame | SkiaSharp | 208 | 373 | 276 | 259 | 250 | 90% | 33% | 16% | 7% |
| WindowFrame4K | SDM new | 124 | 131 | 143 | 139 | 250 | 53% | 29% | 14% | 13% |
| WindowFrame4K | SkiaSharp | 67.1 | 119 | 142 | 121 | 115 | 88% | 53% | 23% | 11% |
| WindowFrameZoom2 | SDM new | 115 | 142 | 158 | 159 | 182 | 62% | 34% | 17% | 10% |
| WindowFrameZoom2 | SkiaSharp | 58.5 | 107 | 116 | 117 | 102 | 92% | 49% | 25% | 11% |
| DataGrid | SDM new | 133 | 342 | 286 | 295 | 323 | 128% | 54% | 28% | 15% |
| DataGrid | SkiaSharp | 546 | 216 | 100 | 99.2 | 102 | 20% | 5% | 2% | 1% |
| OpacityLayers | SDM new | 113 | 202 | 176 | 190 | 192 | 90% | 39% | 21% | 11% |
| OpacityLayers | SkiaSharp | 136 | 215 | 304 | 260 | 238 | 79% | 56% | 24% | 11% |
| Effects | SDM new | 173 | 260 | 209 | 228 | 209 | 75% | 30% | 16% | 8% |
| Effects | SkiaSharp | 58.0 | 87.7 | 119 | 136 | 111 | 76% | 51% | 29% | 12% |
| DrawScene | SDM new | 238 | 518 | 426 |  |  | 109% | 45% |  |  |
| DrawScene | SkiaSharp | 235 | 457 | 538 |  |  | 97% | 57% |  |  |
| LoadResizeSave | SDM new | 29.2 | 66.0 | 65.9 |  |  | 113% | 56% |  |  |
| LoadResizeSave | SkiaSharp | 31.4 | 57.9 | 64.1 |  |  | 92% | 51% |  |  |
