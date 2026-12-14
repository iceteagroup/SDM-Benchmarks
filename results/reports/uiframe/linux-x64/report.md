# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  7267e1237a621a87bc0c78f9f3de7624539b0853
run:     GitHub Actions run 44012871425 (made before the repository moved to iceteagroup)
machine: AMD EPYC 9V74 80-Core Processor, 2 logical cores, Ubuntu 26.04.1 LTS (X64)
dotnet:  11.0.100
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 110 ms (0.26x) | 430 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 8.9 ms (0.35x) | 25.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 5.6 ms (0.32x) | 17.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 6.8 ms (0.34x) | 20.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.3 ms (0.32x) | 37.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 6.8 ms (0.34x) | 19.6 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 8.3 ms (0.36x) | 23.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 62.6 ms (0.34x) | 183 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 39.2 ms (0.34x) | 114 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 50.6 ms (0.36x) | 140 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 125 ms (0.34x) | 372 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 75.2 ms (0.32x) | 235 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 96.7 ms (0.33x) | 291 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 14.7 ms (0.35x) | 42.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 9.0 ms (0.32x) | 27.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 11.5 ms (0.35x) | 32.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.5 ms (0.38x) | 6.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.3 ms (0.34x) | 3.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.6 ms (0.37x) | 4.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 10.4 ms (0.36x) | 28.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 5.8 ms (0.33x) | 17.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.0 ms (0.35x) | 20.1 ms |
| JpegDecode | - | 151 ms (0.46x) | 326 ms |
| FillPolygon | Case=all-states | 15.0 ms (0.48x) | 31.0 ms |
| FillPolygon | Case=mississippi | 219 us (0.45x) | 486 us |
| FillPolygon | Case=utah | 222 us (0.62x) | 357 us |
| DrawText | Case=Decorated | 366 us (0.29x) | 1.3 ms |
| DrawText | Case=Outlined | 13.7 ms (0.56x) | 24.5 ms |
| DrawText | Case=Plain | 338 us (0.34x) | 989 us |
| DrawText | Case=RepeatedGlyphs | 344 us (0.26x) | 1.3 ms |
| DrawShapes | Case=DrawBeziers | 5.4 ms (0.42x) | 12.8 ms |
| DrawShapes | Case=DrawPolygon | 820 us (0.32x) | 2.5 ms |
| DrawShapes | Case=EllipseStressTest | 10.7 ms (0.32x) | 33.2 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.4 ms (0.67x) | 3.5 ms |
| DrawShapes | Case=FillRectangle | 366 us (0.35x) | 1.0 ms |
| DrawShapes | Case=FillWithPattern | 188 us (0.04x) | 4.6 ms |
| MapRender | - | 19.1 ms (0.38x) | 50.3 ms |
| UiFrame | Case=AnimationTick | 3.8 ms (0.40x) | 9.7 ms |
| UiFrame | Case=DataGrid | 6.7 ms (1.48x) | 4.5 ms |
| UiFrame | Case=DirtyRegion | 313 us (1.03x) | 305 us |
| UiFrame | Case=Effects | 34.3 ms (3.30x) | 10.4 ms |
| UiFrame | Case=OpacityLayers | 18.8 ms (0.67x) | 28.0 ms |
| UiFrame | Case=WindowFrame-1080p | 3.7 ms (0.40x) | 9.4 ms |
| UiFrame | Case=WindowFrame-4K | 7.2 ms (0.22x) | 32.5 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 3.7 ms (0.24x) | 15.2 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 4.7 ms (0.23x) | 20.8 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 8.0 ms (0.23x) | 35.2 ms |
| Processing | Case=Crop | 92.9 us (0.40x) | 231 us |
| Processing | Case=Resize | 5.5 ms (0.96x) | 5.7 ms |
| Processing | Case=Rotate | 19.9 ms (0.50x) | 39.9 ms |
| Processing | Case=Skew | 17.2 ms (0.48x) | 35.7 ms |
| GaussianBlur | - |  | 16.9 ms |
| Throughput | Workers=1, Workload=DataGrid | 7.9 ms (1.72x) | 4.6 ms |
| Throughput | Workers=1, Workload=DrawScene | 4.1 ms (0.33x) | 12.5 ms |
| Throughput | Workers=1, Workload=Effects | 34.3 ms (3.30x) | 10.4 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 32.8 ms (0.54x) | 60.8 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 23.0 ms (0.82x) | 28.2 ms |
| Throughput | Workers=1, Workload=WindowFrame | 4.1 ms (0.44x) | 9.4 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.0 ms (0.26x) | 31.1 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 7.6 ms (0.22x) | 35.1 ms |
| Throughput | Workers=16, Workload=DataGrid | 130 ms (2.16x) | 60.4 ms |
| Throughput | Workers=16, Workload=Effects | 499 ms (3.79x) | 131 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 273 ms (0.88x) | 309 ms |
| Throughput | Workers=16, Workload=WindowFrame | 64.2 ms (0.60x) | 107 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 148 ms (0.43x) | 342 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 130 ms (0.34x) | 387 ms |
| Throughput | Workers=2, Workload=DataGrid | 14.5 ms (2.11x) | 6.9 ms |
| Throughput | Workers=2, Workload=DrawScene | 7.0 ms (0.43x) | 16.0 ms |
| Throughput | Workers=2, Workload=Effects | 62.4 ms (3.95x) | 15.8 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 45.6 ms (0.48x) | 95.0 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 37.2 ms (1.00x) | 37.0 ms |
| Throughput | Workers=2, Workload=WindowFrame | 7.9 ms (0.63x) | 12.5 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 15.2 ms (0.37x) | 41.3 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 14.8 ms (0.31x) | 47.1 ms |
| Throughput | Workers=4, Workload=DataGrid | 28.8 ms (2.08x) | 13.9 ms |
| Throughput | Workers=4, Workload=DrawScene | 13.7 ms (0.42x) | 32.3 ms |
| Throughput | Workers=4, Workload=Effects | 122 ms (3.88x) | 31.4 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 89.5 ms (0.49x) | 184 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 69.0 ms (0.91x) | 75.8 ms |
| Throughput | Workers=4, Workload=WindowFrame | 16.0 ms (0.63x) | 25.5 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 31.6 ms (0.38x) | 82.9 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 31.0 ms (0.33x) | 94.5 ms |
| Throughput | Workers=8, Workload=DataGrid | 58.5 ms (1.94x) | 30.2 ms |
| Throughput | Workers=8, Workload=Effects | 245 ms (3.74x) | 65.5 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 129 ms (0.83x) | 155 ms |
| Throughput | Workers=8, Workload=WindowFrame | 32.4 ms (0.63x) | 51.6 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 63.7 ms (0.38x) | 166 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 63.4 ms (0.33x) | 195 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 110 ms | 2.5 ms | 678.2 KB | 0.26 |  |
| - | SkiaSharp | 430 ms | 1.2 ms | 4.2 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 213 ms | 1.8 ms | 4.8 KB | 0.50 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 8.9 ms | 26.2 us | 12.9 KB | 0.35 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 25.2 ms | 19.1 us | 504 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 5.6 ms | 14.4 us | 12.9 KB | 0.32 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 17.4 ms | 18.7 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 6.8 ms | 6.0 us | 12.9 KB | 0.34 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 20.4 ms | 210 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.3 ms | 8.9 us | 13.0 KB | 0.32 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 37.8 ms | 20.5 us | 584 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 6.8 ms | 23.1 us | 12.9 KB | 0.34 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 19.6 ms | 9.4 us | 464 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 8.3 ms | 16.9 us | 13.0 KB | 0.36 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.0 ms | 11.5 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 62.6 ms | 66.0 us | 13.3 KB | 0.34 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 183 ms | 72.8 us | 680 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 39.2 ms | 37.8 us | 13.2 KB | 0.34 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 114 ms | 68.6 us | 680 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 50.6 ms | 1.1 ms | 12.9 KB | 0.36 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 140 ms | 111 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 125 ms | 308 us | 48.3 KB | 0.34 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 372 ms | 1.5 ms | 680 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 75.2 ms | 123 us | 48.2 KB | 0.32 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 235 ms | 209 us | 1.3 KB | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 96.7 ms | 105 us | 47.8 KB | 0.33 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 291 ms | 1.7 ms | 680 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 14.7 ms | 24.3 us | 47.4 KB | 0.35 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 42.0 ms | 34.0 us | 584 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 9.0 ms | 17.4 us | 47.4 KB | 0.32 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 27.8 ms | 65.7 us | 584 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 11.5 ms | 113 us | 47.4 KB | 0.35 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 32.4 ms | 36.2 us | 584 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.5 ms | 3.6 us | 12.9 KB | 0.38 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.6 ms | 7.3 us | 354 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.3 ms | 2.7 us | 12.9 KB | 0.34 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.8 ms | 3.2 us | 364 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.6 ms | 3.2 us | 12.9 KB | 0.37 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.5 ms | 3.1 us | 364 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 10.4 ms | 15.1 us | 13.0 KB | 0.36 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 28.9 ms | 8.6 us | 584 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 5.8 ms | 20.5 us | 12.9 KB | 0.33 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 17.4 ms | 33.0 us | 451 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.0 ms | 15.2 us | 12.9 KB | 0.35 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 20.1 ms | 5.3 us | 351 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 151 ms | 2.1 ms | 765.3 KB | 0.46 |  |
| - | SkiaSharp | 326 ms | 476 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 15.0 ms | 89.8 us | 0 B | 0.48 |  |
| Case=all-states | SkiaSharp | 31.0 ms | 302 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 219 us | 190 ns | 1 B | 0.45 |  |
| Case=mississippi | SkiaSharp | 486 us | 332 ns | 3 B | 1.00 |  |
| Case=utah | SDM new | 222 us | 243 ns | 2 B | 0.62 |  |
| Case=utah | SkiaSharp | 357 us | 3.0 us | 1 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 366 us | 1.3 us | 1.2 KB | 0.29 |  |
| Case=Decorated | SkiaSharp | 1.3 ms | 665 ns | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 13.7 ms | 62.0 us | 2.4 MB | 0.56 |  |
| Case=Outlined | SkiaSharp | 24.5 ms | 24.6 us | 2.4 KB | 1.00 |  |
| Case=Plain | SDM new | 338 us | 411 ns | 3 B | 0.34 |  |
| Case=Plain | SkiaSharp | 989 us | 402 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 344 us | 128 ns | 3 B | 0.26 |  |
| Case=RepeatedGlyphs | SkiaSharp | 1.3 ms | 1.0 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.4 ms | 8.9 us | 241.9 KB | 0.42 |  |
| Case=DrawBeziers | SkiaSharp | 12.8 ms | 76.4 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 820 us | 4.3 us | 25.0 KB | 0.32 |  |
| Case=DrawPolygon | SkiaSharp | 2.5 ms | 5.5 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 10.7 ms | 135 us | 0 B | 0.32 |  |
| Case=EllipseStressTest | SkiaSharp | 33.2 ms | 211 us | 240 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.4 ms | 2.2 us | 6.3 KB | 0.67 |  |
| Case=FillPathGradientBrush | SkiaSharp | 3.5 ms | 4.5 us | 838 B | 1.00 |  |
| Case=FillRectangle | SDM new | 366 us | 138 ns | 10 B | 0.35 |  |
| Case=FillRectangle | SkiaSharp | 1.0 ms | 785 ns | 4 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 188 us | 570 ns | 400 B | 0.04 |  |
| Case=FillWithPattern | SkiaSharp | 4.6 ms | 11.7 us | 204 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 19.1 ms | 137 us | 1.5 MB | 0.38 |  |
| - | SkiaSharp | 50.3 ms | 619 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.8 ms | 44.3 us | 656.9 KB | 0.40 | worst frame 5.94 ms, p99 5.94 ms, over 97 frames |
| Case=AnimationTick | SkiaSharp | 9.7 ms | 14.3 us | 17.4 KB | 1.00 | worst frame 12.14 ms, p99 11.21 ms, over 130 frames |
| Case=DataGrid | SDM new | 6.7 ms | 97.7 us | 1.4 MB | 1.48 |  |
| Case=DataGrid | SkiaSharp | 4.5 ms | 9.0 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 313 us | 2.1 us | 144.7 KB | 1.03 |  |
| Case=DirtyRegion | SkiaSharp | 305 us | 1.1 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 34.3 ms | 429 us | 628.1 KB | 3.30 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 10.4 ms | 22.4 us | 17.1 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 18.8 ms | 81.2 us | 13.9 MB | 0.67 |  |
| Case=OpacityLayers | SkiaSharp | 28.0 ms | 39.6 us | 5.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 3.7 ms | 21.6 us | 655.2 KB | 0.40 |  |
| Case=WindowFrame-1080p | SkiaSharp | 9.4 ms | 16.0 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 7.2 ms | 4.1 us | 655.2 KB | 0.22 |  |
| Case=WindowFrame-4K | SkiaSharp | 32.5 ms | 657 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 3.7 ms | 10.6 us | 656.9 KB | 0.24 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 15.2 ms | 30.8 us | 17.2 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 4.7 ms | 29.7 us | 659.6 KB | 0.23 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 20.8 ms | 19.3 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 8.0 ms | 50.4 us | 599.7 KB | 0.23 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 35.2 ms | 135 us | 17.2 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 92.9 us | 457 ns | 296 B | 0.40 |  |
| Case=Crop | SkiaSharp | 231 us | 543 ns | 184 B | 1.00 |  |
| Case=Resize | SDM new | 5.5 ms | 34.0 us | 144.7 KB | 0.96 |  |
| Case=Resize | SkiaSharp | 5.7 ms | 7.1 us | 212 B | 1.00 |  |
| Case=Rotate | SDM new | 19.9 ms | 128 us | 33.8 KB | 0.50 |  |
| Case=Rotate | SkiaSharp | 39.9 ms | 48.1 us | 272 B | 1.00 |  |
| Case=Skew | SDM new | 17.2 ms | 86.9 us | 33.8 KB | 0.48 |  |
| Case=Skew | SkiaSharp | 35.7 ms | 60.7 us | 512 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 16.9 ms | 510 us | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 7.9 ms | 333 us | 1.4 MB | 1.72 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 4.6 ms | 11.8 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 4.1 ms | 4.9 us | 25.1 KB | 0.33 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 12.5 ms | 87.7 us | 8.4 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 34.3 ms | 847 us | 628.7 KB | 3.30 |  |
| Workers=1, Workload=Effects | SkiaSharp | 10.4 ms | 36.9 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 32.8 ms | 203 us | 385.8 KB | 0.54 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 60.8 ms | 661 us | 2.4 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 23.0 ms | 38.4 us | 13.9 MB | 0.82 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 28.2 ms | 53.3 us | 5.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 4.1 ms | 5.8 us | 655.2 KB | 0.44 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 9.4 ms | 4.2 us | 17.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.0 ms | 95.3 us | 655.3 KB | 0.26 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 31.1 ms | 33.0 us | 17.3 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 7.6 ms | 29.2 us | 599.6 KB | 0.22 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 35.1 ms | 53.6 us | 17.3 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 130 ms | 2.9 ms | 23.1 MB | 2.16 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 60.4 ms | 1.3 ms | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 499 ms | 4.0 ms | 9.8 MB | 3.79 |  |
| Workers=16, Workload=Effects | SkiaSharp | 131 ms | 1.0 ms | 275.1 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 273 ms | 15.3 ms | 223.0 MB | 0.88 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 309 ms | 5.6 ms | 90.9 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 64.2 ms | 450 us | 10.2 MB | 0.60 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 107 ms | 3.2 ms | 274.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 148 ms | 8.8 ms | 10.2 MB | 0.43 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 342 ms | 2.1 ms | 274.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 130 ms | 2.8 ms | 9.4 MB | 0.34 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 387 ms | 5.0 ms | 274.7 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 14.5 ms | 76.3 us | 2.9 MB | 2.11 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 6.9 ms | 18.1 us | 162.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 7.0 ms | 33.1 us | 50.1 KB | 0.43 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 16.0 ms | 14.9 us | 16.7 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 62.4 ms | 115 us | 1.2 MB | 3.95 |  |
| Workers=2, Workload=Effects | SkiaSharp | 15.8 ms | 24.4 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 45.6 ms | 49.2 us | 770.9 KB | 0.48 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 95.0 ms | 554 us | 4.6 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 37.2 ms | 171 us | 27.9 MB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 37.0 ms | 112 us | 11.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 7.9 ms | 48.2 us | 1.3 MB | 0.63 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 12.5 ms | 28.4 us | 34.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 15.2 ms | 114 us | 1.3 MB | 0.37 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 41.3 ms | 111 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 14.8 ms | 47.3 us | 1.2 MB | 0.31 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 47.1 ms | 68.0 us | 34.5 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 28.8 ms | 241 us | 5.8 MB | 2.08 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 13.9 ms | 68.1 us | 325.1 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 13.7 ms | 20.6 us | 100.4 KB | 0.42 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 32.3 ms | 110 us | 33.4 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 122 ms | 237 us | 2.5 MB | 3.88 |  |
| Workers=4, Workload=Effects | SkiaSharp | 31.4 ms | 222 us | 68.5 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 89.5 ms | 436 us | 1.5 MB | 0.49 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 184 ms | 914 us | 9.3 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 69.0 ms | 488 us | 55.8 MB | 0.91 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 75.8 ms | 1.4 ms | 23.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 16.0 ms | 49.1 us | 2.6 MB | 0.63 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 25.5 ms | 127 us | 68.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 31.6 ms | 194 us | 2.6 MB | 0.38 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 82.9 ms | 229 us | 68.9 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 31.0 ms | 337 us | 2.3 MB | 0.33 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 94.5 ms | 123 us | 68.9 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 58.5 ms | 317 us | 11.6 MB | 1.94 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 30.2 ms | 917 us | 650.2 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 245 ms | 137 us | 4.9 MB | 3.74 |  |
| Workers=8, Workload=Effects | SkiaSharp | 65.5 ms | 449 us | 137.1 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 129 ms | 4.9 ms | 111.5 MB | 0.83 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 155 ms | 4.8 ms | 45.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 32.4 ms | 368 us | 5.1 MB | 0.63 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 51.6 ms | 110 us | 137.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 63.7 ms | 2.7 ms | 5.1 MB | 0.38 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 166 ms | 458 us | 137.8 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 63.4 ms | 439 us | 4.7 MB | 0.33 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 195 ms | 5.0 ms | 137.8 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 127 | 138 | 139 | 1.09x | 1.10x | 1.4 MB | 1.4 MB | 0.48x |  |
| DataGrid | SkiaSharp | 218 | 291 | 288 | 1.34x | 1.32x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 246 | 287 | 292 | 1.17x | 1.19x | 25.1 KB | 25.1 KB | 2.36x |  |
| DrawScene | SkiaSharp | 80.0 | 125 | 124 | 1.56x | 1.55x | 8.4 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 29.2 | 32.0 | 32.8 | 1.10x | 1.12x | 628.7 KB | 627.6 KB | 0.26x |  |
| Effects | SkiaSharp | 96.2 | 126 | 127 | 1.31x | 1.32x | 17.1 KB | 17.1 KB | 1.00x |  |
| LoadResizeSave | SDM new | 30.5 | 43.8 | 44.7 | 1.44x | 1.47x | 385.8 KB | 385.5 KB | 2.06x |  |
| LoadResizeSave | SkiaSharp | 16.4 | 21.0 | 21.7 | 1.28x | 1.32x | 2.4 KB | 2.3 KB | 1.00x |  |
| OpacityLayers | SDM new | 43.4 | 53.8 | 58.0 | 1.24x | 1.34x | 13.9 MB | 13.9 MB | 1.10x |  |
| OpacityLayers | SkiaSharp | 35.5 | 54.0 | 52.8 | 1.52x | 1.49x | 5.9 KB | 5.7 KB | 1.00x |  |
| WindowFrame | SDM new | 243 | 253 | 250 | 1.04x | 1.03x | 655.2 KB | 655.1 KB | 1.60x |  |
| WindowFrame | SkiaSharp | 106 | 160 | 157 | 1.51x | 1.48x | 17.2 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 125 | 132 | 126 | 1.05x | 1.01x | 655.3 KB | 655.3 KB | 2.62x |  |
| WindowFrame4K | SkiaSharp | 32.2 | 48.4 | 48.2 | 1.50x | 1.50x | 17.3 KB | 17.2 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 131 | 135 | 129 | 1.03x | 0.99x | 599.6 KB | 599.6 KB | 3.05x |  |
| WindowFrameZoom2 | SkiaSharp | 28.5 | 42.4 | 42.3 | 1.49x | 1.49x | 17.3 KB | 17.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 243 | 253 | 250 | 247 | 249 | 52% | 26% | 13% | 6% |
| WindowFrame | SkiaSharp | 106 | 160 | 157 | 155 | 149 | 75% | 37% | 18% | 9% |
| WindowFrame4K | SDM new | 125 | 132 | 126 | 126 | 108 | 53% | 25% | 13% | 5% |
| WindowFrame4K | SkiaSharp | 32.2 | 48.4 | 48.2 | 48.2 | 46.8 | 75% | 37% | 19% | 9% |
| WindowFrameZoom2 | SDM new | 131 | 135 | 129 | 126 | 123 | 52% | 25% | 12% | 6% |
| WindowFrameZoom2 | SkiaSharp | 28.5 | 42.4 | 42.3 | 41.1 | 41.4 | 74% | 37% | 18% | 9% |
| DataGrid | SDM new | 127 | 138 | 139 | 137 | 123 | 55% | 27% | 14% | 6% |
| DataGrid | SkiaSharp | 218 | 291 | 288 | 265 | 265 | 67% | 33% | 15% | 8% |
| OpacityLayers | SDM new | 43.4 | 53.8 | 58.0 | 62.2 | 58.5 | 62% | 33% | 18% | 8% |
| OpacityLayers | SkiaSharp | 35.5 | 54.0 | 52.8 | 51.5 | 51.7 | 76% | 37% | 18% | 9% |
| Effects | SDM new | 29.2 | 32.0 | 32.8 | 32.7 | 32.1 | 55% | 28% | 14% | 7% |
| Effects | SkiaSharp | 96.2 | 126 | 127 | 122 | 122 | 66% | 33% | 16% | 8% |
| DrawScene | SDM new | 246 | 287 | 292 |  |  | 58% | 30% |  |  |
| DrawScene | SkiaSharp | 80.0 | 125 | 124 |  |  | 78% | 39% |  |  |
| LoadResizeSave | SDM new | 30.5 | 43.8 | 44.7 |  |  | 72% | 37% |  |  |
| LoadResizeSave | SkiaSharp | 16.4 | 21.0 | 21.7 |  |  | 64% | 33% |  |  |
