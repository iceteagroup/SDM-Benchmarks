# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  7267e1237a621a87bc0c78f9f3de7624539b0853
run:     GitHub Actions run 44012871425 (made before the repository moved to iceteagroup)
machine: Neoverse-N2, 2 logical cores, Ubuntu 24.04.5 LTS (ARM64)
dotnet:  11.0.100
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 74.6 ms (0.29x) | 260 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.9 ms (1.05x) | 13.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.3 ms (1.28x) | 8.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 12.2 ms (1.17x) | 10.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 16.9 ms (0.83x) | 20.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 12.2 ms (1.19x) | 10.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 13.7 ms (1.09x) | 12.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 92.2 ms (0.96x) | 96.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 72.0 ms (1.20x) | 59.8 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 79.7 ms (1.07x) | 74.8 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 182 ms (0.94x) | 194 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 140 ms (1.13x) | 123 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 159 ms (1.05x) | 152 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 23.0 ms (1.06x) | 21.7 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.4 ms (1.25x) | 14.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.2 ms (1.19x) | 16.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.3 ms (0.92x) | 3.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.3 ms (1.15x) | 2.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.6 ms (1.07x) | 2.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 15.1 ms (1.00x) | 15.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.3 ms (1.28x) | 8.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 12.3 ms (1.18x) | 10.4 ms |
| JpegDecode | - | 194 ms (1.04x) | 186 ms |
| FillPolygon | Case=all-states | 14.0 ms (0.74x) | 18.8 ms |
| FillPolygon | Case=mississippi | 336 us (1.00x) | 337 us |
| FillPolygon | Case=utah | 321 us (1.14x) | 281 us |
| DrawText | Case=Decorated | 570 us (1.11x) | 514 us |
| DrawText | Case=Outlined | 13.7 ms (1.04x) | 13.1 ms |
| DrawText | Case=Plain | 519 us (1.31x) | 396 us |
| DrawText | Case=RepeatedGlyphs | 537 us (1.14x) | 473 us |
| DrawShapes | Case=DrawBeziers | 5.8 ms (0.89x) | 6.6 ms |
| DrawShapes | Case=DrawPolygon | 1.0 ms (0.74x) | 1.4 ms |
| DrawShapes | Case=EllipseStressTest | 13.3 ms (0.94x) | 14.1 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.8 ms (1.14x) | 2.5 ms |
| DrawShapes | Case=FillRectangle | 940 us (0.71x) | 1.3 ms |
| DrawShapes | Case=FillWithPattern | 262 us (0.10x) | 2.6 ms |
| MapRender | - | 19.8 ms (0.62x) | 31.9 ms |
| UiFrame | Case=AnimationTick | 5.8 ms (1.47x) | 3.9 ms |
| UiFrame | Case=DataGrid | 7.8 ms (2.69x) | 2.9 ms |
| UiFrame | Case=DirtyRegion | 372 us (2.46x) | 152 us |
| UiFrame | Case=Effects | 40.8 ms (2.30x) | 17.8 ms |
| UiFrame | Case=OpacityLayers | 35.8 ms (2.47x) | 14.5 ms |
| UiFrame | Case=WindowFrame-1080p | 5.6 ms (1.48x) | 3.7 ms |
| UiFrame | Case=WindowFrame-4K | 12.1 ms (1.11x) | 10.9 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.6 ms (1.04x) | 6.3 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.3 ms (1.02x) | 8.2 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 13.0 ms (1.00x) | 13.0 ms |
| Processing | Case=Crop | 189 us | failed |
| Processing | Case=Resize | 11.0 ms | failed |
| Processing | Case=Rotate | 25.1 ms | failed |
| Processing | Case=Skew | 24.6 ms | failed |
| GaussianBlur | - |  | failed |
| Throughput | Workers=1, Workload=DataGrid | 8.6 ms (2.81x) | 3.0 ms |
| Throughput | Workers=1, Workload=DrawScene | 5.2 ms (0.96x) | 5.5 ms |
| Throughput | Workers=1, Workload=Effects | 41.3 ms (2.32x) | 17.8 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 34.3 ms (1.03x) | 33.4 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 35.4 ms (2.42x) | 14.6 ms |
| Throughput | Workers=1, Workload=WindowFrame | 5.9 ms (1.53x) | 3.8 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 13.4 ms (1.22x) | 11.0 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 12.9 ms (0.99x) | 12.9 ms |
| Throughput | Workers=16, Workload=DataGrid | 80.6 ms (2.40x) | 33.6 ms |
| Throughput | Workers=16, Workload=Effects | 336 ms (2.19x) | 153 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 294 ms (2.34x) | 126 ms |
| Throughput | Workers=16, Workload=WindowFrame | 52.5 ms (1.54x) | 34.2 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 106 ms (1.13x) | 93.6 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 113 ms (1.00x) | 112 ms |
| Throughput | Workers=2, Workload=DataGrid | 9.7 ms (2.62x) | 3.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.6 ms (0.97x) | 5.8 ms |
| Throughput | Workers=2, Workload=Effects | 41.9 ms (2.30x) | 18.2 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 35.5 ms (1.05x) | 33.7 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 37.9 ms (2.52x) | 15.0 ms |
| Throughput | Workers=2, Workload=WindowFrame | 6.3 ms (1.53x) | 4.1 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 13.1 ms (1.15x) | 11.4 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 13.3 ms (0.99x) | 13.4 ms |
| Throughput | Workers=4, Workload=DataGrid | 19.9 ms (2.61x) | 7.6 ms |
| Throughput | Workers=4, Workload=DrawScene | 10.8 ms (0.93x) | 11.6 ms |
| Throughput | Workers=4, Workload=Effects | 83.7 ms (2.26x) | 37.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 71.3 ms (1.05x) | 67.8 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 71.6 ms (2.36x) | 30.3 ms |
| Throughput | Workers=4, Workload=WindowFrame | 12.7 ms (1.47x) | 8.6 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 27.7 ms (1.20x) | 23.0 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 27.7 ms (1.03x) | 26.9 ms |
| Throughput | Workers=8, Workload=DataGrid | 40.6 ms (2.70x) | 15.0 ms |
| Throughput | Workers=8, Workload=Effects | 169 ms (2.24x) | 75.4 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 143 ms (2.34x) | 61.2 ms |
| Throughput | Workers=8, Workload=WindowFrame | 26.3 ms (1.53x) | 17.2 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 53.6 ms (1.17x) | 45.9 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 56.5 ms (1.02x) | 55.5 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 74.6 ms | 1.1 ms | 675.2 KB | 0.29 |  |
| - | SkiaSharp | 260 ms | 311 us | 4.2 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 157 ms | 154 us | 4.2 KB | 0.61 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.9 ms | 3.9 us | 13.0 KB | 1.05 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 13.2 ms | 1.4 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.3 ms | 18.6 us | 12.9 KB | 1.28 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.8 ms | 4.3 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 12.2 ms | 5.1 us | 12.9 KB | 1.17 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 10.4 ms | 1.9 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 16.9 ms | 7.8 us | 12.9 KB | 0.83 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.4 ms | 5.2 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 12.2 ms | 4.2 us | 13.0 KB | 1.19 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.2 ms | 2.8 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 13.7 ms | 42.3 us | 12.9 KB | 1.09 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 12.5 ms | 7.4 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 92.2 ms | 89.1 us | 12.9 KB | 0.96 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 96.2 ms | 26.9 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 72.0 ms | 67.1 us | 12.9 KB | 1.20 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 59.8 ms | 13.5 us | 584 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 79.7 ms | 16.3 us | 12.9 KB | 1.07 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 74.8 ms | 27.0 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 182 ms | 85.8 us | 49.0 KB | 0.94 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 194 ms | 95.4 us | 1.3 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 140 ms | 79.0 us | 49.0 KB | 1.13 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 123 ms | 25.0 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 159 ms | 89.1 us | 48.1 KB | 1.05 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 152 ms | 37.8 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 23.0 ms | 10.7 us | 47.4 KB | 1.06 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.7 ms | 7.8 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.4 ms | 4.0 us | 47.3 KB | 1.25 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 14.8 ms | 165 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.2 ms | 9.0 us | 47.5 KB | 1.19 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 16.9 ms | 26.6 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.3 ms | 2.3 us | 12.9 KB | 0.92 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.6 ms | 1.5 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.3 ms | 839 ns | 12.9 KB | 1.15 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.0 ms | 1.6 us | 345 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.6 ms | 1.3 us | 12.9 KB | 1.07 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.4 ms | 969 ns | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 15.1 ms | 10.7 us | 12.9 KB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 15.1 ms | 3.8 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.3 ms | 15.6 us | 12.9 KB | 1.28 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 8.9 ms | 11.8 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 12.3 ms | 7.1 us | 12.9 KB | 1.18 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 10.4 ms | 10.0 us | 344 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 194 ms | 119 us | 765.3 KB | 1.04 |  |
| - | SkiaSharp | 186 ms | 104 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 14.0 ms | 19.9 us | 0 B | 0.74 |  |
| Case=all-states | SkiaSharp | 18.8 ms | 64.1 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 336 us | 298 ns | 0 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 337 us | 231 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 321 us | 328 ns | 0 B | 1.14 |  |
| Case=utah | SkiaSharp | 281 us | 324 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 570 us | 347 ns | 1.2 KB | 1.11 |  |
| Case=Decorated | SkiaSharp | 514 us | 656 ns | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 13.7 ms | 3.7 us | 2.4 MB | 1.04 |  |
| Case=Outlined | SkiaSharp | 13.1 ms | 4.0 us | 2.3 KB | 1.00 |  |
| Case=Plain | SDM new | 519 us | 389 ns | 1 B | 1.31 |  |
| Case=Plain | SkiaSharp | 396 us | 199 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 537 us | 531 ns | 3 B | 1.14 |  |
| Case=RepeatedGlyphs | SkiaSharp | 473 us | 400 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.8 ms | 277 ns | 241.9 KB | 0.89 |  |
| Case=DrawBeziers | SkiaSharp | 6.6 ms | 2.0 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.0 ms | 1.1 us | 25.0 KB | 0.74 |  |
| Case=DrawPolygon | SkiaSharp | 1.4 ms | 3.2 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 13.3 ms | 5.4 us | 26 B | 0.94 |  |
| Case=EllipseStressTest | SkiaSharp | 14.1 ms | 13.8 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.8 ms | 1.3 us | 6.3 KB | 1.14 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.5 ms | 745 ns | 832 B | 1.00 |  |
| Case=FillRectangle | SDM new | 940 us | 672 ns | 0 B | 0.71 |  |
| Case=FillRectangle | SkiaSharp | 1.3 ms | 1.2 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 262 us | 579 ns | 400 B | 0.10 |  |
| Case=FillWithPattern | SkiaSharp | 2.6 ms | 499 ns | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 19.8 ms | 45.7 us | 1.5 MB | 0.62 |  |
| - | SkiaSharp | 31.9 ms | 112 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 5.8 ms | 32.8 us | 656.9 KB | 1.47 | worst frame 6.44 ms, p99 6.44 ms, over 71 frames |
| Case=AnimationTick | SkiaSharp | 3.9 ms | 5.4 us | 17.1 KB | 1.00 | worst frame 4.10 ms, p99 4.05 ms, over 309 frames |
| Case=DataGrid | SDM new | 7.8 ms | 64.4 us | 1.4 MB | 2.69 |  |
| Case=DataGrid | SkiaSharp | 2.9 ms | 3.6 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 372 us | 383 ns | 144.7 KB | 2.46 |  |
| Case=DirtyRegion | SkiaSharp | 152 us | 144 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 40.8 ms | 32.7 us | 627.8 KB | 2.30 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 17.8 ms | 19.6 us | 17.0 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 35.8 ms | 311 us | 13.9 MB | 2.47 |  |
| Case=OpacityLayers | SkiaSharp | 14.5 ms | 12.2 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 5.6 ms | 8.6 us | 655.2 KB | 1.48 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.7 ms | 2.9 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 12.1 ms | 32.6 us | 655.1 KB | 1.11 |  |
| Case=WindowFrame-4K | SkiaSharp | 10.9 ms | 28.8 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 6.6 ms | 17.9 us | 656.8 KB | 1.04 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.3 ms | 11.6 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 8.3 ms | 5.7 us | 659.7 KB | 1.02 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.2 ms | 9.7 us | 17.2 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 13.0 ms | 18.7 us | 599.6 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 13.0 ms | 58.7 us | 17.1 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 189 us | 1.2 us | 296 B |  |  |
| Case=Crop | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Resize | SDM new | 11.0 ms | 42.2 us | 144.7 KB |  |  |
| Case=Resize | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Rotate | SDM new | 25.1 ms | 69.9 us | 33.7 KB |  |  |
| Case=Rotate | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Skew | SDM new | 24.6 ms | 172 us | 33.7 KB |  |  |
| Case=Skew | SkiaSharp | failed |  |  |  | failed: no result |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | failed |  |  |  | failed: no result |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 8.6 ms | 127 us | 1.4 MB | 2.81 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 3.0 ms | 3.8 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 5.2 ms | 12.8 us | 25.1 KB | 0.96 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 5.5 ms | 5.4 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 41.3 ms | 74.3 us | 628.1 KB | 2.32 |  |
| Workers=1, Workload=Effects | SkiaSharp | 17.8 ms | 25.9 us | 17.0 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 34.3 ms | 25.3 us | 385.2 KB | 1.03 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 33.4 ms | 23.9 us | 2.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 35.4 ms | 262 us | 13.9 MB | 2.42 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 14.6 ms | 18.6 us | 5.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 5.9 ms | 18.3 us | 655.1 KB | 1.53 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.8 ms | 9.0 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 13.4 ms | 448 us | 655.1 KB | 1.22 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 11.0 ms | 14.2 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 12.9 ms | 19.0 us | 599.8 KB | 0.99 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 12.9 ms | 30.5 us | 17.1 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 80.6 ms | 1.6 ms | 23.1 MB | 2.40 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 33.6 ms | 41.2 us | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 336 ms | 2.8 ms | 9.8 MB | 2.19 |  |
| Workers=16, Workload=Effects | SkiaSharp | 153 ms | 3.6 ms | 274.1 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 294 ms | 2.9 ms | 223.0 MB | 2.34 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 126 ms | 2.2 ms | 90.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 52.5 ms | 895 us | 10.2 MB | 1.54 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 34.2 ms | 307 us | 273.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 106 ms | 566 us | 10.2 MB | 1.13 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 93.6 ms | 722 us | 273.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 113 ms | 580 us | 9.4 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 112 ms | 3.8 ms | 273.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 9.7 ms | 136 us | 2.9 MB | 2.62 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 3.7 ms | 38.7 us | 162.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.6 ms | 77.2 us | 50.1 KB | 0.97 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.8 ms | 68.9 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 41.9 ms | 63.6 us | 1.2 MB | 2.30 |  |
| Workers=2, Workload=Effects | SkiaSharp | 18.2 ms | 82.0 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 35.5 ms | 251 us | 770.9 KB | 1.05 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 33.7 ms | 70.5 us | 4.2 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 37.9 ms | 80.8 us | 27.9 MB | 2.52 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 15.0 ms | 11.1 us | 11.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 6.3 ms | 56.1 us | 1.3 MB | 1.53 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 4.1 ms | 31.2 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 13.1 ms | 79.3 us | 1.3 MB | 1.15 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 11.4 ms | 15.3 us | 34.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 13.3 ms | 19.1 us | 1.2 MB | 0.99 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 13.4 ms | 55.4 us | 34.2 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 19.9 ms | 330 us | 5.8 MB | 2.61 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 7.6 ms | 104 us | 325.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 10.8 ms | 63.9 us | 100.1 KB | 0.93 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 11.6 ms | 137 us | 33.2 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 83.7 ms | 354 us | 2.5 MB | 2.26 |  |
| Workers=4, Workload=Effects | SkiaSharp | 37.0 ms | 227 us | 68.2 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 71.3 ms | 710 us | 1.5 MB | 1.05 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 67.8 ms | 451 us | 8.4 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 71.6 ms | 263 us | 55.8 MB | 2.36 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 30.3 ms | 72.8 us | 22.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 12.7 ms | 96.4 us | 2.6 MB | 1.47 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 8.6 ms | 210 us | 68.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 27.7 ms | 506 us | 2.6 MB | 1.20 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 23.0 ms | 90.8 us | 68.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 27.7 ms | 169 us | 2.3 MB | 1.03 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 26.9 ms | 141 us | 68.4 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 40.6 ms | 694 us | 11.6 MB | 2.70 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 15.0 ms | 41.4 us | 650.0 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 169 ms | 622 us | 4.9 MB | 2.24 |  |
| Workers=8, Workload=Effects | SkiaSharp | 75.4 ms | 1.4 ms | 136.7 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 143 ms | 189 us | 111.5 MB | 2.34 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 61.2 ms | 81.4 us | 45.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 26.3 ms | 675 us | 5.1 MB | 1.53 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 17.2 ms | 374 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 53.6 ms | 838 us | 5.1 MB | 1.17 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 45.9 ms | 138 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 56.5 ms | 496 us | 4.7 MB | 1.02 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 55.5 ms | 830 us | 136.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 117 | 206 | 201 | 1.76x | 1.72x | 1.4 MB | 1.4 MB | 0.38x |  |
| DataGrid | SkiaSharp | 329 | 538 | 523 | 1.64x | 1.59x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 191 | 357 | 372 | 1.87x | 1.95x | 25.1 KB | 25.0 KB | 1.08x |  |
| DrawScene | SkiaSharp | 183 | 346 | 344 | 1.89x | 1.88x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 24.2 | 47.7 | 47.8 | 1.97x | 1.97x | 628.1 KB | 627.6 KB | 0.44x |  |
| Effects | SkiaSharp | 56.1 | 110 | 108 | 1.96x | 1.93x | 17.0 KB | 17.1 KB | 1.00x |  |
| LoadResizeSave | SDM new | 29.1 | 56.4 | 56.1 | 1.94x | 1.93x | 385.2 KB | 385.2 KB | 0.95x |  |
| LoadResizeSave | SkiaSharp | 30.0 | 59.3 | 59.0 | 1.98x | 1.97x | 2.2 KB | 2.1 KB | 1.00x |  |
| OpacityLayers | SDM new | 28.3 | 52.8 | 55.9 | 1.87x | 1.98x | 13.9 MB | 13.9 MB | 0.42x |  |
| OpacityLayers | SkiaSharp | 68.4 | 133 | 132 | 1.95x | 1.93x | 5.7 KB | 5.7 KB | 1.00x |  |
| WindowFrame | SDM new | 170 | 318 | 314 | 1.87x | 1.85x | 655.1 KB | 655.2 KB | 0.68x |  |
| WindowFrame | SkiaSharp | 260 | 486 | 464 | 1.87x | 1.78x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 74.8 | 153 | 144 | 2.04x | 1.93x | 655.1 KB | 655.2 KB | 0.83x |  |
| WindowFrame4K | SkiaSharp | 91.1 | 175 | 174 | 1.92x | 1.91x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 77.8 | 151 | 144 | 1.94x | 1.85x | 599.8 KB | 599.8 KB | 0.97x |  |
| WindowFrameZoom2 | SkiaSharp | 77.3 | 150 | 148 | 1.93x | 1.92x | 17.1 KB | 17.1 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 170 | 318 | 314 | 304 | 305 | 94% | 46% | 22% | 11% |
| WindowFrame | SkiaSharp | 260 | 486 | 464 | 466 | 468 | 93% | 45% | 22% | 11% |
| WindowFrame4K | SDM new | 74.8 | 153 | 144 | 149 | 152 | 102% | 48% | 25% | 13% |
| WindowFrame4K | SkiaSharp | 91.1 | 175 | 174 | 174 | 171 | 96% | 48% | 24% | 12% |
| WindowFrameZoom2 | SDM new | 77.8 | 151 | 144 | 142 | 142 | 97% | 46% | 23% | 11% |
| WindowFrameZoom2 | SkiaSharp | 77.3 | 150 | 148 | 144 | 142 | 97% | 48% | 23% | 12% |
| DataGrid | SDM new | 117 | 206 | 201 | 197 | 199 | 88% | 43% | 21% | 11% |
| DataGrid | SkiaSharp | 329 | 538 | 523 | 532 | 476 | 82% | 40% | 20% | 9% |
| OpacityLayers | SDM new | 28.3 | 52.8 | 55.9 | 55.9 | 54.4 | 93% | 49% | 25% | 12% |
| OpacityLayers | SkiaSharp | 68.4 | 133 | 132 | 131 | 127 | 97% | 48% | 24% | 12% |
| Effects | SDM new | 24.2 | 47.7 | 47.8 | 47.5 | 47.6 | 99% | 49% | 25% | 12% |
| Effects | SkiaSharp | 56.1 | 110 | 108 | 106 | 104 | 98% | 48% | 24% | 12% |
| DrawScene | SDM new | 191 | 357 | 372 |  |  | 93% | 49% |  |  |
| DrawScene | SkiaSharp | 183 | 346 | 344 |  |  | 95% | 47% |  |  |
| LoadResizeSave | SDM new | 29.1 | 56.4 | 56.1 |  |  | 97% | 48% |  |  |
| LoadResizeSave | SkiaSharp | 30.0 | 59.3 | 59.0 |  |  | 99% | 49% |  |  |
