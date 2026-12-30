# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  b71d28db7c49fd83e9d6d3da328aa9b85461273f
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52749136791
machine: INTEL(R) XEON(R) PLATINUM 8573C, 4 logical cores, Ubuntu 26.04.1 LTS (x86_64)
sdm:     bench/lib/sdm (package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0, branch: main, commit: 7a8076c)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 341 ms (0.41x) | 841 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.4 ms (0.37x) | 33.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.8 ms (0.41x) | 21.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.1 ms (0.40x) | 25.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 17.7 ms (0.34x) | 51.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.4 ms (0.42x) | 24.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 11.8 ms (0.40x) | 29.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 91.2 ms (0.37x) | 246 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 60.1 ms (0.41x) | 146 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 71.9 ms (0.40x) | 181 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 180 ms (0.37x) | 481 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 111 ms (0.38x) | 293 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 138 ms (0.38x) | 366 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.2 ms (0.38x) | 56.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 12.9 ms (0.37x) | 35.1 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 16.4 ms (0.39x) | 41.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.7 ms (0.42x) | 9.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.9 ms (0.40x) | 4.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.5 ms (0.43x) | 5.8 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 14.7 ms (0.38x) | 38.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 9.2 ms (0.42x) | 21.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 9.7 ms (0.38x) | 25.6 ms |
| JpegDecode | - | 201 ms (0.57x) | 352 ms |
| FillPolygon | Case=all-states | 27.7 ms (0.52x) | 53.7 ms |
| FillPolygon | Case=mississippi | 420 us (0.45x) | 938 us |
| FillPolygon | Case=utah | 419 us (0.61x) | 683 us |
| DrawText | Case=Decorated | 455 us (0.22x) | 2.1 ms |
| DrawText | Case=Outlined | 17.3 ms (0.38x) | 45.4 ms |
| DrawText | Case=Plain | 418 us (0.24x) | 1.7 ms |
| DrawText | Case=RepeatedGlyphs | 434 us (0.24x) | 1.8 ms |
| DrawShapes | Case=DrawBeziers | 6.7 ms (0.27x) | 24.7 ms |
| DrawShapes | Case=DrawPolygon | 1.1 ms (0.24x) | 4.7 ms |
| DrawShapes | Case=EllipseStressTest | 13.1 ms (0.24x) | 54.5 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.7 ms (0.58x) | 4.7 ms |
| DrawShapes | Case=FillRectangle | 798 us (0.50x) | 1.6 ms |
| DrawShapes | Case=FillWithPattern | 262 us (0.07x) | 4.0 ms |
| MapRender | - | 20.5 ms (0.24x) | 84.3 ms |
| UiFrame | Case=AnimationTick | 4.6 ms (0.32x) | 14.3 ms |
| UiFrame | Case=DataGrid | 6.5 ms (0.72x) | 9.0 ms |
| UiFrame | Case=DirtyRegion | 262 us (0.57x) | 460 us |
| UiFrame | Case=Effects | 6.5 ms (0.42x) | 15.5 ms |
| UiFrame | Case=OpacityLayers | 8.5 ms (0.22x) | 39.0 ms |
| UiFrame | Case=WindowFrame-1080p | 4.5 ms (0.35x) | 13.0 ms |
| UiFrame | Case=WindowFrame-4K | 9.3 ms (0.21x) | 44.6 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.3 ms (0.24x) | 21.9 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.9 ms (0.23x) | 30.0 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 10.5 ms (0.21x) | 49.2 ms |
| Processing | Case=Crop | 248 us (0.64x) | 389 us |
| Processing | Case=Resize | 4.4 ms (1.69x) | 2.6 ms |
| Processing | Case=Rotate | 11.4 ms (0.33x) | 35.0 ms |
| Processing | Case=Skew | 9.9 ms (0.31x) | 32.1 ms |
| GaussianBlur | - |  | 22.7 ms |
| Throughput | Workers=1, Workload=DataGrid | 6.7 ms (0.75x) | 8.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 5.0 ms (0.24x) | 20.8 ms |
| Throughput | Workers=1, Workload=Effects | 6.6 ms (0.42x) | 15.7 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 40.8 ms (0.61x) | 66.4 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 9.1 ms (0.23x) | 39.2 ms |
| Throughput | Workers=1, Workload=WindowFrame | 4.6 ms (0.34x) | 13.8 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 9.5 ms (0.21x) | 45.0 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 10.6 ms (0.23x) | 46.2 ms |
| Throughput | Workers=16, Workload=DataGrid | 58.8 ms (0.99x) | 59.1 ms |
| Throughput | Workers=16, Workload=Effects | 64.3 ms (0.64x) | 100 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 81.3 ms (0.42x) | 195 ms |
| Throughput | Workers=16, Workload=WindowFrame | 41.7 ms (0.56x) | 75.0 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 107 ms (0.47x) | 225 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 117 ms (0.46x) | 253 ms |
| Throughput | Workers=2, Workload=DataGrid | 6.7 ms (0.71x) | 9.4 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.0 ms (0.23x) | 21.6 ms |
| Throughput | Workers=2, Workload=Effects | 8.2 ms (0.50x) | 16.3 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 44.0 ms (0.64x) | 68.5 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 9.3 ms (0.23x) | 39.9 ms |
| Throughput | Workers=2, Workload=WindowFrame | 4.7 ms (0.34x) | 13.9 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 11.4 ms (0.27x) | 42.6 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 12.9 ms (0.26x) | 48.6 ms |
| Throughput | Workers=4, Workload=DataGrid | 12.2 ms (0.96x) | 12.7 ms |
| Throughput | Workers=4, Workload=DrawScene | 8.9 ms (0.35x) | 25.8 ms |
| Throughput | Workers=4, Workload=Effects | 14.6 ms (0.65x) | 22.4 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 66.5 ms (0.61x) | 109 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 16.8 ms (0.36x) | 46.1 ms |
| Throughput | Workers=4, Workload=WindowFrame | 8.0 ms (0.46x) | 17.4 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 22.4 ms (0.40x) | 56.5 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 25.5 ms (0.41x) | 61.7 ms |
| Throughput | Workers=8, Workload=DataGrid | 26.8 ms (0.98x) | 27.4 ms |
| Throughput | Workers=8, Workload=Effects | 31.2 ms (0.64x) | 48.6 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 39.1 ms (0.40x) | 96.5 ms |
| Throughput | Workers=8, Workload=WindowFrame | 18.6 ms (0.52x) | 36.0 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 49.1 ms (0.44x) | 113 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 56.6 ms (0.44x) | 128 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 341 ms | 1.8 ms | 66.1 MB | 0.41 |  |
| - | SkiaSharp | 841 ms | 1.4 ms | 8.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 464 ms | 1.9 ms | 8.7 KB | 0.55 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.4 ms | 14.3 us | 4.9 MB | 0.37 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 33.4 ms | 31.8 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.8 ms | 60.2 us | 4.9 MB | 0.41 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 21.8 ms | 22.8 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.1 ms | 30.8 us | 4.9 MB | 0.40 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 25.2 ms | 43.2 us | 504 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 17.7 ms | 18.1 us | 4.9 MB | 0.34 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 51.3 ms | 97.1 us | 428 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.4 ms | 45.3 us | 4.9 MB | 0.42 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 24.9 ms | 12.6 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 11.8 ms | 24.0 us | 4.9 MB | 0.40 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 29.6 ms | 22.0 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 91.2 ms | 169 us | 30.6 MB | 0.37 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 246 ms | 287 us | 1.3 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 60.1 ms | 99.3 us | 30.6 MB | 0.41 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 146 ms | 178 us | 1.3 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 71.9 ms | 196 us | 30.6 MB | 0.40 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 181 ms | 389 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 180 ms | 155 us | 60.2 MB | 0.37 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 481 ms | 679 us | 1.3 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 111 ms | 140 us | 60.2 MB | 0.38 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 293 ms | 320 us | 1.3 KB | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 138 ms | 250 us | 60.2 MB | 0.38 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 366 ms | 360 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 21.2 ms | 33.1 us | 8.1 MB | 0.38 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 56.2 ms | 63.1 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 12.9 ms | 17.3 us | 8.1 MB | 0.37 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 35.1 ms | 40.5 us | 428 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 16.4 ms | 70.7 us | 8.1 MB | 0.39 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 41.5 ms | 63.9 us | 584 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.7 ms | 4.6 us | 913.1 KB | 0.42 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 9.0 ms | 8.3 us | 354 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.9 ms | 462 ns | 913.1 KB | 0.40 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.8 ms | 8.7 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.5 ms | 3.7 us | 913.1 KB | 0.43 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.8 ms | 12.0 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 14.7 ms | 23.3 us | 4.9 MB | 0.38 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 38.9 ms | 37.0 us | 584 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 9.2 ms | 29.2 us | 4.9 MB | 0.42 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 21.9 ms | 23.2 us | 481 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 9.7 ms | 15.8 us | 4.9 MB | 0.38 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 25.6 ms | 39.4 us | 344 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 201 ms | 375 us | 10.1 MB | 0.57 |  |
| - | SkiaSharp | 352 ms | 103 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 27.7 ms | 94.9 us | 0 B | 0.52 |  |
| Case=all-states | SkiaSharp | 53.7 ms | 141 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 420 us | 569 ns | 0 B | 0.45 |  |
| Case=mississippi | SkiaSharp | 938 us | 297 ns | 5 B | 1.00 |  |
| Case=utah | SDM new | 419 us | 502 ns | 0 B | 0.61 |  |
| Case=utah | SkiaSharp | 683 us | 426 ns | 1 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 455 us | 450 ns | 1.2 KB | 0.22 |  |
| Case=Decorated | SkiaSharp | 2.1 ms | 1.3 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 17.3 ms | 12.2 us | 2.2 MB | 0.38 |  |
| Case=Outlined | SkiaSharp | 45.4 ms | 95.1 us | 2.3 KB | 1.00 |  |
| Case=Plain | SDM new | 418 us | 177 ns | 4 B | 0.24 |  |
| Case=Plain | SkiaSharp | 1.7 ms | 3.3 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 434 us | 12.6 us | 0 B | 0.24 |  |
| Case=RepeatedGlyphs | SkiaSharp | 1.8 ms | 1.5 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.7 ms | 7.0 us | 0 B | 0.27 |  |
| Case=DrawBeziers | SkiaSharp | 24.7 ms | 149 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.1 ms | 705 ns | 0 B | 0.24 |  |
| Case=DrawPolygon | SkiaSharp | 4.7 ms | 4.3 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 13.1 ms | 26.8 us | 0 B | 0.24 |  |
| Case=EllipseStressTest | SkiaSharp | 54.5 ms | 58.1 us | 240 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.7 ms | 6.6 us | 6.4 KB | 0.58 |  |
| Case=FillPathGradientBrush | SkiaSharp | 4.7 ms | 4.3 us | 834 B | 1.00 |  |
| Case=FillRectangle | SDM new | 798 us | 353 ns | 0 B | 0.50 |  |
| Case=FillRectangle | SkiaSharp | 1.6 ms | 2.0 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 262 us | 272 ns | 408 B | 0.07 |  |
| Case=FillWithPattern | SkiaSharp | 4.0 ms | 6.1 us | 212 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 20.5 ms | 30.9 us | 56 B | 0.24 |  |
| - | SkiaSharp | 84.3 ms | 117 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 4.6 ms | 7.1 us | 123.6 KB | 0.32 | worst frame 6.50 ms, p99 6.50 ms, over 88 frames |
| Case=AnimationTick | SkiaSharp | 14.3 ms | 51.9 us | 17.1 KB | 1.00 | worst frame 15.31 ms, p99 15.31 ms, over 88 frames |
| Case=DataGrid | SDM new | 6.5 ms | 39.0 us | 315.1 KB | 0.72 |  |
| Case=DataGrid | SkiaSharp | 9.0 ms | 9.7 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 262 us | 313 ns | 21.8 KB | 0.57 |  |
| Case=DirtyRegion | SkiaSharp | 460 us | 764 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 6.5 ms | 9.1 us | 136.5 KB | 0.42 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 15.5 ms | 17.7 us | 17.1 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 8.5 ms | 57.5 us | 177.4 KB | 0.22 |  |
| Case=OpacityLayers | SkiaSharp | 39.0 ms | 62.9 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.5 ms | 3.3 us | 122.1 KB | 0.35 |  |
| Case=WindowFrame-1080p | SkiaSharp | 13.0 ms | 28.6 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 9.3 ms | 29.2 us | 122.2 KB | 0.21 |  |
| Case=WindowFrame-4K | SkiaSharp | 44.6 ms | 222 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 5.3 ms | 12.3 us | 126.4 KB | 0.24 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 21.9 ms | 33.2 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 6.9 ms | 22.7 us | 126.4 KB | 0.23 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 30.0 ms | 232 us | 17.3 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 10.5 ms | 57.3 us | 68.7 KB | 0.21 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 49.2 ms | 414 us | 17.1 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 248 us | 338 ns | 289 B | 0.64 |  |
| Case=Crop | SkiaSharp | 389 us | 774 ns | 184 B | 1.00 |  |
| Case=Resize | SDM new | 4.4 ms | 115 us | 583.0 KB | 1.69 |  |
| Case=Resize | SkiaSharp | 2.6 ms | 2.6 us | 202 B | 1.00 |  |
| Case=Rotate | SDM new | 11.4 ms | 152 us | 274.8 KB | 0.33 |  |
| Case=Rotate | SkiaSharp | 35.0 ms | 116 us | 272 B | 1.00 |  |
| Case=Skew | SDM new | 9.9 ms | 47.0 us | 180.9 KB | 0.31 |  |
| Case=Skew | SkiaSharp | 32.1 ms | 295 us | 272 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 22.7 ms | 71.7 us | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 6.7 ms | 30.6 us | 315.3 KB | 0.75 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 8.9 ms | 17.6 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 5.0 ms | 4.7 us | 0 B | 0.24 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 20.8 ms | 38.5 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 6.6 ms | 19.3 us | 136.6 KB | 0.42 |  |
| Workers=1, Workload=Effects | SkiaSharp | 15.7 ms | 27.1 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 40.8 ms | 51.1 us | 371.0 KB | 0.61 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 66.4 ms | 352 us | 2.7 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 9.1 ms | 54.5 us | 177.4 KB | 0.23 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 39.2 ms | 48.1 us | 5.6 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 4.6 ms | 5.5 us | 122.1 KB | 0.34 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 13.8 ms | 64.5 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 9.5 ms | 38.9 us | 122.2 KB | 0.21 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 45.0 ms | 121 us | 17.3 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 10.6 ms | 55.6 us | 68.8 KB | 0.23 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 46.2 ms | 322 us | 17.3 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 58.8 ms | 647 us | 4.9 MB | 0.99 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 59.1 ms | 781 us | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 64.3 ms | 532 us | 2.0 MB | 0.64 |  |
| Workers=16, Workload=Effects | SkiaSharp | 100 ms | 520 us | 275.1 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 81.3 ms | 233 us | 2.8 MB | 0.42 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 195 ms | 1.5 ms | 90.9 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 41.7 ms | 277 us | 1.9 MB | 0.56 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 75.0 ms | 1.8 ms | 274.2 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 107 ms | 5.2 ms | 1.9 MB | 0.47 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 225 ms | 1.9 ms | 274.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 117 ms | 1.3 ms | 1.1 MB | 0.46 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 253 ms | 602 us | 274.7 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 6.7 ms | 67.2 us | 630.3 KB | 0.71 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 9.4 ms | 18.8 us | 162.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.0 ms | 6.8 us | 63 B | 0.23 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 21.6 ms | 181 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 8.2 ms | 32.7 us | 264.5 KB | 0.50 |  |
| Workers=2, Workload=Effects | SkiaSharp | 16.3 ms | 111 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 44.0 ms | 356 us | 742.6 KB | 0.64 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 68.5 ms | 831 us | 4.8 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 9.3 ms | 130 us | 354.7 KB | 0.23 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 39.9 ms | 53.9 us | 11.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 4.7 ms | 31.0 us | 244.1 KB | 0.34 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 13.9 ms | 152 us | 34.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 11.4 ms | 260 us | 244.2 KB | 0.27 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 42.6 ms | 199 us | 34.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 12.9 ms | 40.3 us | 137.5 KB | 0.26 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 48.6 ms | 299 us | 34.2 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 12.2 ms | 75.5 us | 1.2 MB | 0.96 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 12.7 ms | 136 us | 325.1 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 8.9 ms | 33.7 us | 136 B | 0.35 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 25.8 ms | 263 us | 33.3 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 14.6 ms | 271 us | 520.0 KB | 0.65 |  |
| Workers=4, Workload=Effects | SkiaSharp | 22.4 ms | 42.5 us | 68.3 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 66.5 ms | 842 us | 1.5 MB | 0.61 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 109 ms | 402 us | 9.6 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 16.8 ms | 134 us | 709.3 KB | 0.36 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 46.1 ms | 237 us | 22.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 8.0 ms | 15.9 us | 488.3 KB | 0.46 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 17.4 ms | 225 us | 68.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 22.4 ms | 137 us | 488.2 KB | 0.40 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 56.5 ms | 404 us | 68.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 25.5 ms | 80.4 us | 275.3 KB | 0.41 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 61.7 ms | 342 us | 68.9 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 26.8 ms | 63.1 us | 2.5 MB | 0.98 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 27.4 ms | 87.4 us | 650.2 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 31.2 ms | 151 us | 1.0 MB | 0.64 |  |
| Workers=8, Workload=Effects | SkiaSharp | 48.6 ms | 841 us | 136.5 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 39.1 ms | 512 us | 1.4 MB | 0.40 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 96.5 ms | 737 us | 45.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 18.6 ms | 80.1 us | 976.6 KB | 0.52 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 36.0 ms | 961 us | 137.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 49.1 ms | 276 us | 976.9 KB | 0.44 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 113 ms | 218 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 56.6 ms | 176 us | 549.9 KB | 0.44 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 128 ms | 2.1 ms | 136.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 150 | 298 | 327 | 1.98x | 2.17x | 315.3 KB | 315.0 KB | 1.04x |  |
| DataGrid | SkiaSharp | 112 | 212 | 315 | 1.89x | 2.81x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 200 | 398 | 449 | 1.99x | 2.25x | 0 B | 34 B | 2.89x |  |
| DrawScene | SkiaSharp | 48.0 | 92.5 | 155 | 1.93x | 3.23x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 152 | 244 | 274 | 1.61x | 1.81x | 136.6 KB | 130.0 KB | 1.54x |  |
| Effects | SkiaSharp | 63.7 | 123 | 178 | 1.93x | 2.80x | 17.1 KB | 17.1 KB | 1.00x |  |
| LoadResizeSave | SDM new | 24.5 | 45.5 | 60.2 | 1.85x | 2.46x | 371.0 KB | 371.3 KB | 1.64x |  |
| LoadResizeSave | SkiaSharp | 15.0 | 29.2 | 36.7 | 1.94x | 2.44x | 2.7 KB | 2.4 KB | 1.00x |  |
| OpacityLayers | SDM new | 110 | 216 | 239 | 1.96x | 2.17x | 177.4 KB | 177.3 KB | 2.75x |  |
| OpacityLayers | SkiaSharp | 25.5 | 50.1 | 86.8 | 1.97x | 3.40x | 5.6 KB | 5.7 KB | 1.00x |  |
| WindowFrame | SDM new | 216 | 422 | 498 | 1.96x | 2.31x | 122.1 KB | 122.1 KB | 2.16x |  |
| WindowFrame | SkiaSharp | 72.6 | 143 | 230 | 1.98x | 3.17x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 106 | 175 | 179 | 1.66x | 1.69x | 122.2 KB | 122.0 KB | 2.52x |  |
| WindowFrame4K | SkiaSharp | 22.2 | 46.9 | 70.7 | 2.11x | 3.18x | 17.3 KB | 17.2 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 94.1 | 155 | 157 | 1.65x | 1.67x | 68.8 KB | 68.8 KB | 2.42x |  |
| WindowFrameZoom2 | SkiaSharp | 21.6 | 41.2 | 64.8 | 1.90x | 2.99x | 17.3 KB | 17.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 216 | 422 | 498 | 430 | 384 | 98% | 58% | 25% | 11% |
| WindowFrame | SkiaSharp | 72.6 | 143 | 230 | 222 | 213 | 99% | 79% | 38% | 18% |
| WindowFrame4K | SDM new | 106 | 175 | 179 | 163 | 150 | 83% | 42% | 19% | 9% |
| WindowFrame4K | SkiaSharp | 22.2 | 46.9 | 70.7 | 71.0 | 71.2 | 106% | 80% | 40% | 20% |
| WindowFrameZoom2 | SDM new | 94.1 | 155 | 157 | 141 | 137 | 83% | 42% | 19% | 9% |
| WindowFrameZoom2 | SkiaSharp | 21.6 | 41.2 | 64.8 | 62.5 | 63.2 | 95% | 75% | 36% | 18% |
| DataGrid | SDM new | 150 | 298 | 327 | 299 | 272 | 99% | 54% | 25% | 11% |
| DataGrid | SkiaSharp | 112 | 212 | 315 | 292 | 271 | 95% | 70% | 33% | 15% |
| OpacityLayers | SDM new | 110 | 216 | 239 | 205 | 197 | 98% | 54% | 23% | 11% |
| OpacityLayers | SkiaSharp | 25.5 | 50.1 | 86.8 | 82.9 | 81.9 | 98% | 85% | 41% | 20% |
| Effects | SDM new | 152 | 244 | 274 | 257 | 249 | 80% | 45% | 21% | 10% |
| Effects | SkiaSharp | 63.7 | 123 | 178 | 164 | 160 | 96% | 70% | 32% | 16% |
| DrawScene | SDM new | 200 | 398 | 449 |  |  | 100% | 56% |  |  |
| DrawScene | SkiaSharp | 48.0 | 92.5 | 155 |  |  | 96% | 81% |  |  |
| LoadResizeSave | SDM new | 24.5 | 45.5 | 60.2 |  |  | 93% | 61% |  |  |
| LoadResizeSave | SkiaSharp | 15.0 | 29.2 | 36.7 |  |  | 97% | 61% |  |  |
