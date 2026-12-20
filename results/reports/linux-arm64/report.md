# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC and Impeller are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  e04b9485d32cf60aea3c83699fe42574f97be049
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/50648317916
machine: Neoverse-N2, 4 logical cores, Ubuntu 24.04.5 LTS (aarch64)
sdm:     bench/lib/sdm (branch: main, commit: 5d24eff)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 255 ms (0.58x) | 442 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 14.5 ms (1.11x) | 13.0 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 12.3 ms (1.40x) | 8.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 13.1 ms (1.28x) | 10.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 17.9 ms (0.88x) | 20.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 12.8 ms (1.26x) | 10.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 13.9 ms (1.13x) | 12.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 95.9 ms (1.00x) | 95.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 77.7 ms (1.30x) | 59.7 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 84.8 ms (1.14x) | 74.5 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 186 ms (0.96x) | 194 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 145 ms (1.19x) | 123 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 163 ms (1.08x) | 151 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 24.4 ms (1.14x) | 21.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.5 ms (1.33x) | 14.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.9 ms (1.26x) | 16.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.4 ms (0.95x) | 3.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.4 ms (1.23x) | 2.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.7 ms (1.12x) | 2.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 15.9 ms (1.07x) | 14.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 12.4 ms (1.41x) | 8.8 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 12.7 ms (1.23x) | 10.3 ms |
| JpegDecode | - | 197 ms (1.07x) | 184 ms |
| FillPolygon | Case=all-states | 12.7 ms (0.77x) | 16.6 ms |
| FillPolygon | Case=mississippi | 355 us (1.03x) | 346 us |
| FillPolygon | Case=utah | 345 us (1.25x) | 276 us |
| DrawText | Case=Decorated | 429 us (0.83x) | 517 us |
| DrawText | Case=Outlined | 13.8 ms (1.05x) | 13.1 ms |
| DrawText | Case=Plain | 382 us (0.96x) | 397 us |
| DrawText | Case=RepeatedGlyphs | 397 us (0.84x) | 472 us |
| DrawShapes | Case=DrawBeziers | 5.8 ms (0.88x) | 6.7 ms |
| DrawShapes | Case=DrawPolygon | 987 us (0.71x) | 1.4 ms |
| DrawShapes | Case=EllipseStressTest | 13.3 ms (0.94x) | 14.1 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.0 ms (1.24x) | 2.5 ms |
| DrawShapes | Case=FillRectangle | 968 us (0.67x) | 1.4 ms |
| DrawShapes | Case=FillWithPattern | 239 us (0.09x) | 2.6 ms |
| MapRender | - | 16.9 ms (0.56x) | 30.3 ms |
| UiFrame | Case=AnimationTick | 5.1 ms (1.30x) | 3.9 ms |
| UiFrame | Case=DataGrid | 5.8 ms (1.92x) | 3.0 ms |
| UiFrame | Case=DirtyRegion | 271 us (1.79x) | 151 us |
| UiFrame | Case=Effects | 7.1 ms (0.41x) | 17.6 ms |
| UiFrame | Case=OpacityLayers | 17.5 ms (1.22x) | 14.4 ms |
| UiFrame | Case=WindowFrame-1080p | 4.8 ms (1.29x) | 3.7 ms |
| UiFrame | Case=WindowFrame-4K | 10.8 ms (1.01x) | 10.7 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.0 ms (0.98x) | 6.2 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.0 ms (0.98x) | 8.2 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 12.2 ms (0.97x) | 12.6 ms |
| Processing | Case=Crop | 155 us | failed |
| Processing | Case=Resize | 10.5 ms | failed |
| Processing | Case=Rotate | 21.4 ms | failed |
| Processing | Case=Skew | 19.4 ms | failed |
| GaussianBlur | - |  | failed |
| Throughput | Workers=1, Workload=DataGrid | 5.7 ms (1.91x) | 3.0 ms |
| Throughput | Workers=1, Workload=DrawScene | 5.2 ms (0.95x) | 5.5 ms |
| Throughput | Workers=1, Workload=Effects | 7.3 ms (0.41x) | 17.7 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 34.2 ms (1.03x) | 33.1 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 17.9 ms (1.24x) | 14.4 ms |
| Throughput | Workers=1, Workload=WindowFrame | 5.0 ms (1.30x) | 3.8 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 11.0 ms (1.03x) | 10.7 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 12.2 ms (0.96x) | 12.7 ms |
| Throughput | Workers=16, Workload=DataGrid | 26.1 ms (1.17x) | 22.4 ms |
| Throughput | Workers=16, Workload=Effects | 53.3 ms (0.70x) | 76.2 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 78.9 ms (1.25x) | 63.0 ms |
| Throughput | Workers=16, Workload=WindowFrame | 22.5 ms (1.24x) | 18.2 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 49.0 ms (1.01x) | 48.6 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 55.4 ms (0.99x) | 56.2 ms |
| Throughput | Workers=2, Workload=DataGrid | 6.0 ms (1.60x) | 3.8 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.2 ms (0.95x) | 5.5 ms |
| Throughput | Workers=2, Workload=Effects | 10.4 ms (0.58x) | 18.0 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 34.9 ms (1.04x) | 33.5 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 18.1 ms (1.24x) | 14.6 ms |
| Throughput | Workers=2, Workload=WindowFrame | 5.1 ms (1.29x) | 4.0 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 11.1 ms (0.98x) | 11.4 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 12.9 ms (0.97x) | 13.3 ms |
| Throughput | Workers=4, Workload=DataGrid | 6.4 ms (1.19x) | 5.3 ms |
| Throughput | Workers=4, Workload=DrawScene | 5.4 ms (0.89x) | 6.0 ms |
| Throughput | Workers=4, Workload=Effects | 13.2 ms (0.71x) | 18.6 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 37.0 ms (1.10x) | 33.7 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 19.2 ms (1.25x) | 15.4 ms |
| Throughput | Workers=4, Workload=WindowFrame | 5.3 ms (1.11x) | 4.8 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 12.1 ms (1.00x) | 12.0 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 13.5 ms (0.98x) | 13.8 ms |
| Throughput | Workers=8, Workload=DataGrid | 13.6 ms (1.27x) | 10.7 ms |
| Throughput | Workers=8, Workload=Effects | 26.4 ms (0.70x) | 37.9 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 39.9 ms (1.27x) | 31.4 ms |
| Throughput | Workers=8, Workload=WindowFrame | 11.2 ms (1.26x) | 8.9 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 25.2 ms (1.01x) | 25.1 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 28.0 ms (0.94x) | 29.7 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 255 ms | 254 us | 66.0 MB | 0.58 |  |
| - | SkiaSharp | 442 ms | 176 us | 8.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 258 ms | 140 us | 8.7 KB | 0.58 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 14.5 ms | 15.5 us | 4.9 MB | 1.11 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 13.0 ms | 7.2 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 12.3 ms | 12.7 us | 4.9 MB | 1.40 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.8 ms | 3.5 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 13.1 ms | 28.3 us | 4.9 MB | 1.28 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 10.2 ms | 5.1 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 17.9 ms | 3.8 us | 4.9 MB | 0.88 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.3 ms | 14.8 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 12.8 ms | 15.2 us | 4.9 MB | 1.26 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.1 ms | 5.8 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 13.9 ms | 6.5 us | 4.9 MB | 1.13 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 12.3 ms | 1.5 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 95.9 ms | 110 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 95.9 ms | 68.7 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 77.7 ms | 60.1 us | 30.6 MB | 1.30 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 59.7 ms | 20.5 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 84.8 ms | 73.5 us | 30.6 MB | 1.14 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 74.5 ms | 14.8 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 186 ms | 175 us | 60.2 MB | 0.96 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 194 ms | 233 us | 680 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 145 ms | 106 us | 60.2 MB | 1.19 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 123 ms | 116 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 163 ms | 176 us | 60.2 MB | 1.08 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 151 ms | 97.6 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 24.4 ms | 17.5 us | 8.1 MB | 1.14 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.3 ms | 14.3 us | 481 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.5 ms | 7.5 us | 8.1 MB | 1.33 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 14.0 ms | 6.5 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.9 ms | 4.8 us | 8.1 MB | 1.26 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 16.6 ms | 11.8 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.4 ms | 884 ns | 913.1 KB | 0.95 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.6 ms | 659 ns | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.4 ms | 2.0 us | 913.1 KB | 1.23 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.0 ms | 528 ns | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.7 ms | 1.8 us | 913.1 KB | 1.12 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.4 ms | 1.5 us | 349 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 15.9 ms | 18.0 us | 4.9 MB | 1.07 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 14.9 ms | 2.8 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 12.4 ms | 14.2 us | 4.9 MB | 1.41 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 8.8 ms | 3.8 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 12.7 ms | 11.3 us | 4.9 MB | 1.23 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 10.3 ms | 4.7 us | 344 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 197 ms | 113 us | 10.1 MB | 1.07 |  |
| - | SkiaSharp | 184 ms | 372 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 12.7 ms | 67.4 us | 0 B | 0.77 |  |
| Case=all-states | SkiaSharp | 16.6 ms | 70.4 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 355 us | 623 ns | 0 B | 1.03 |  |
| Case=mississippi | SkiaSharp | 346 us | 399 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 345 us | 91 ns | 0 B | 1.25 |  |
| Case=utah | SkiaSharp | 276 us | 407 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 429 us | 419 ns | 1.2 KB | 0.83 |  |
| Case=Decorated | SkiaSharp | 517 us | 802 ns | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 13.8 ms | 6.8 us | 2.2 MB | 1.05 |  |
| Case=Outlined | SkiaSharp | 13.1 ms | 6.7 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 382 us | 103 ns | 0 B | 0.96 |  |
| Case=Plain | SkiaSharp | 397 us | 554 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 397 us | 421 ns | 0 B | 0.84 |  |
| Case=RepeatedGlyphs | SkiaSharp | 472 us | 739 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.8 ms | 4.7 us | 0 B | 0.88 |  |
| Case=DrawBeziers | SkiaSharp | 6.7 ms | 8.3 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 987 us | 1.1 us | 0 B | 0.71 |  |
| Case=DrawPolygon | SkiaSharp | 1.4 ms | 1.1 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 13.3 ms | 7.0 us | 0 B | 0.94 |  |
| Case=EllipseStressTest | SkiaSharp | 14.1 ms | 12.0 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.0 ms | 1.1 us | 6.4 KB | 1.24 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.5 ms | 1.2 us | 832 B | 1.00 |  |
| Case=FillRectangle | SDM new | 968 us | 97 ns | 6 B | 0.67 |  |
| Case=FillRectangle | SkiaSharp | 1.4 ms | 1.1 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 239 us | 215 ns | 408 B | 0.09 |  |
| Case=FillWithPattern | SkiaSharp | 2.6 ms | 174 ns | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 16.9 ms | 3.8 us | 56 B | 0.56 |  |
| - | SkiaSharp | 30.3 ms | 173 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 5.1 ms | 8.8 us | 127.8 KB | 1.30 | worst frame 5.36 ms, p99 5.36 ms, over 88 frames |
| Case=AnimationTick | SkiaSharp | 3.9 ms | 6.4 us | 17.1 KB | 1.00 | worst frame 4.06 ms, p99 4.01 ms, over 309 frames |
| Case=DataGrid | SDM new | 5.8 ms | 20.2 us | 315.1 KB | 1.92 |  |
| Case=DataGrid | SkiaSharp | 3.0 ms | 7.6 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 271 us | 174 ns | 22.5 KB | 1.79 |  |
| Case=DirtyRegion | SkiaSharp | 151 us | 250 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 7.1 ms | 41.4 us | 142.2 KB | 0.41 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 17.6 ms | 12.7 us | 17.0 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 17.5 ms | 24.6 us | 177.3 KB | 1.22 |  |
| Case=OpacityLayers | SkiaSharp | 14.4 ms | 25.2 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.8 ms | 4.2 us | 126.3 KB | 1.29 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.7 ms | 4.4 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 10.8 ms | 11.4 us | 126.4 KB | 1.01 |  |
| Case=WindowFrame-4K | SkiaSharp | 10.7 ms | 21.8 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 6.0 ms | 9.3 us | 130.6 KB | 0.98 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.2 ms | 4.1 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 8.0 ms | 8.0 us | 130.6 KB | 0.98 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.2 ms | 19.2 us | 17.2 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 12.2 ms | 12.9 us | 68.7 KB | 0.97 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.6 ms | 11.5 us | 17.1 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 155 us | 3.1 us | 288 B |  |  |
| Case=Crop | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Resize | SDM new | 10.5 ms | 12.4 us | 130.7 KB |  |  |
| Case=Resize | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Rotate | SDM new | 21.4 ms | 34.6 us | 1.5 KB |  |  |
| Case=Rotate | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Skew | SDM new | 19.4 ms | 33.7 us | 1.5 KB |  |  |
| Case=Skew | SkiaSharp | failed |  |  |  | failed: no result |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | failed |  |  |  | failed: no result |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 5.7 ms | 25.1 us | 314.9 KB | 1.91 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 3.0 ms | 4.6 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 5.2 ms | 5.3 us | 0 B | 0.95 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 5.5 ms | 1.6 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 7.3 ms | 44.6 us | 142.3 KB | 0.41 |  |
| Workers=1, Workload=Effects | SkiaSharp | 17.7 ms | 8.7 us | 17.0 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 34.2 ms | 27.7 us | 371.3 KB | 1.03 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 33.1 ms | 14.0 us | 2.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 17.9 ms | 8.9 us | 177.3 KB | 1.24 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 14.4 ms | 10.0 us | 5.6 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 5.0 ms | 5.9 us | 126.3 KB | 1.30 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.8 ms | 4.8 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 11.0 ms | 15.5 us | 126.3 KB | 1.03 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 10.7 ms | 4.6 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 12.2 ms | 15.3 us | 68.7 KB | 0.96 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 12.7 ms | 4.5 us | 17.1 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 26.1 ms | 343 us | 4.9 MB | 1.17 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 22.4 ms | 205 us | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 53.3 ms | 375 us | 2.1 MB | 0.70 |  |
| Workers=16, Workload=Effects | SkiaSharp | 76.2 ms | 660 us | 273.3 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 78.9 ms | 468 us | 2.8 MB | 1.25 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 63.0 ms | 99.0 us | 90.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 22.5 ms | 167 us | 2.0 MB | 1.24 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 18.2 ms | 386 us | 273.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 49.0 ms | 336 us | 2.0 MB | 1.01 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 48.6 ms | 399 us | 273.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 55.4 ms | 125 us | 1.1 MB | 0.99 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 56.2 ms | 272 us | 273.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 6.0 ms | 18.3 us | 630.3 KB | 1.60 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 3.8 ms | 11.1 us | 162.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.2 ms | 5.0 us | 63 B | 0.95 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.5 ms | 5.5 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 10.4 ms | 17.8 us | 275.5 KB | 0.58 |  |
| Workers=2, Workload=Effects | SkiaSharp | 18.0 ms | 47.3 us | 34.1 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 34.9 ms | 165 us | 742.6 KB | 1.04 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 33.5 ms | 23.2 us | 4.3 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 18.1 ms | 23.6 us | 354.5 KB | 1.24 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 14.6 ms | 14.8 us | 11.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 5.1 ms | 3.4 us | 252.5 KB | 1.29 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 4.0 ms | 2.7 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 11.1 ms | 9.9 us | 252.7 KB | 0.98 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 11.4 ms | 8.0 us | 34.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 12.9 ms | 11.5 us | 137.4 KB | 0.97 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 13.3 ms | 23.4 us | 34.2 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 6.4 ms | 129 us | 1.2 MB | 1.19 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 5.3 ms | 16.1 us | 325.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 5.4 ms | 40.6 us | 54 B | 0.89 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.0 ms | 139 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 13.2 ms | 154 us | 607.0 KB | 0.71 |  |
| Workers=4, Workload=Effects | SkiaSharp | 18.6 ms | 137 us | 68.2 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 37.0 ms | 683 us | 1.5 MB | 1.10 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 33.7 ms | 96.2 us | 8.6 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 19.2 ms | 483 us | 709.2 KB | 1.25 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 15.4 ms | 280 us | 22.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 5.3 ms | 24.5 us | 505.1 KB | 1.11 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 4.8 ms | 68.6 us | 68.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 12.1 ms | 133 us | 505.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 12.0 ms | 71.1 us | 68.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 13.5 ms | 209 us | 274.7 KB | 0.98 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 13.8 ms | 110 us | 68.4 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 13.6 ms | 179 us | 2.5 MB | 1.27 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 10.7 ms | 41.5 us | 650.0 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 26.4 ms | 548 us | 1.0 MB | 0.70 |  |
| Workers=8, Workload=Effects | SkiaSharp | 37.9 ms | 763 us | 136.5 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 39.9 ms | 564 us | 1.4 MB | 1.27 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 31.4 ms | 978 us | 45.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 11.2 ms | 214 us | 1010.1 KB | 1.26 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 8.9 ms | 112 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 25.2 ms | 395 us | 1010.3 KB | 1.01 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 25.1 ms | 163 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 28.0 ms | 476 us | 549.7 KB | 0.94 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 29.7 ms | 300 us | 137.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 175 | 333 | 628 | 1.90x | 3.58x | 314.9 KB | 315.1 KB | 0.84x |  |
| DataGrid | SkiaSharp | 334 | 533 | 748 | 1.59x | 2.24x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 193 | 382 | 745 | 1.98x | 3.87x | 0 B | 13 B | 1.12x |  |
| DrawScene | SkiaSharp | 183 | 361 | 663 | 1.97x | 3.61x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 137 | 193 | 303 | 1.41x | 2.21x | 142.3 KB | 151.7 KB | 1.41x |  |
| Effects | SkiaSharp | 56.5 | 111 | 215 | 1.96x | 3.81x | 17.0 KB | 17.0 KB | 1.00x |  |
| LoadResizeSave | SDM new | 29.3 | 57.3 | 108 | 1.96x | 3.69x | 371.3 KB | 371.2 KB | 0.91x |  |
| LoadResizeSave | SkiaSharp | 30.2 | 59.8 | 119 | 1.98x | 3.92x | 2.2 KB | 2.1 KB | 1.00x |  |
| OpacityLayers | SDM new | 55.9 | 111 | 209 | 1.98x | 3.73x | 177.3 KB | 177.3 KB | 0.80x |  |
| OpacityLayers | SkiaSharp | 69.4 | 137 | 260 | 1.97x | 3.74x | 5.6 KB | 5.6 KB | 1.00x |  |
| WindowFrame | SDM new | 200 | 389 | 760 | 1.95x | 3.80x | 126.3 KB | 126.3 KB | 0.90x |  |
| WindowFrame | SkiaSharp | 260 | 501 | 842 | 1.93x | 3.24x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 90.7 | 180 | 332 | 1.98x | 3.66x | 126.3 KB | 126.3 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 93.1 | 176 | 333 | 1.89x | 3.58x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 82.0 | 155 | 295 | 1.89x | 3.60x | 68.7 KB | 68.7 KB | 1.02x |  |
| WindowFrameZoom2 | SkiaSharp | 78.7 | 150 | 290 | 1.91x | 3.69x | 17.1 KB | 17.1 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 200 | 389 | 760 | 713 | 711 | 97% | 95% | 45% | 22% |
| WindowFrame | SkiaSharp | 260 | 501 | 842 | 900 | 880 | 96% | 81% | 43% | 21% |
| WindowFrame4K | SDM new | 90.7 | 180 | 332 | 317 | 326 | 99% | 92% | 44% | 23% |
| WindowFrame4K | SkiaSharp | 93.1 | 176 | 333 | 319 | 329 | 95% | 89% | 43% | 22% |
| WindowFrameZoom2 | SDM new | 82.0 | 155 | 295 | 286 | 289 | 95% | 90% | 44% | 22% |
| WindowFrameZoom2 | SkiaSharp | 78.7 | 150 | 290 | 269 | 285 | 95% | 92% | 43% | 23% |
| DataGrid | SDM new | 175 | 333 | 628 | 589 | 614 | 95% | 90% | 42% | 22% |
| DataGrid | SkiaSharp | 334 | 533 | 748 | 746 | 715 | 80% | 56% | 28% | 13% |
| OpacityLayers | SDM new | 55.9 | 111 | 209 | 201 | 203 | 99% | 93% | 45% | 23% |
| OpacityLayers | SkiaSharp | 69.4 | 137 | 260 | 255 | 254 | 99% | 94% | 46% | 23% |
| Effects | SDM new | 137 | 193 | 303 | 303 | 300 | 70% | 55% | 28% | 14% |
| Effects | SkiaSharp | 56.5 | 111 | 215 | 211 | 210 | 98% | 95% | 47% | 23% |
| DrawScene | SDM new | 193 | 382 | 745 |  |  | 99% | 97% |  |  |
| DrawScene | SkiaSharp | 183 | 361 | 663 |  |  | 98% | 90% |  |  |
| LoadResizeSave | SDM new | 29.3 | 57.3 | 108 |  |  | 98% | 92% |  |  |
| LoadResizeSave | SkiaSharp | 30.2 | 59.8 | 119 |  |  | 99% | 98% |  |  |
