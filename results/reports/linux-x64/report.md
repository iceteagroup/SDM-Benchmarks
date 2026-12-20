# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC and Impeller are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  e04b9485d32cf60aea3c83699fe42574f97be049
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/50648317916
machine: AMD EPYC 9V45 96-Core Processor, 4 logical cores, Ubuntu 26.04.1 LTS (x86_64)
sdm:     bench/lib/sdm (branch: main, commit: 5d24eff)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 219 ms (0.38x) | 581 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 7.8 ms (0.40x) | 19.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 5.8 ms (0.47x) | 12.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 6.5 ms (0.44x) | 14.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.0 ms (0.38x) | 31.5 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 6.2 ms (0.44x) | 14.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 7.3 ms (0.41x) | 17.8 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 55.8 ms (0.37x) | 150 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 33.0 ms (0.40x) | 81.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 42.6 ms (0.39x) | 108 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 105 ms (0.35x) | 297 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 62.0 ms (0.37x) | 170 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 78.4 ms (0.36x) | 219 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 13.2 ms (0.40x) | 33.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 7.9 ms (0.39x) | 20.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 9.7 ms (0.40x) | 24.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.2 ms (0.41x) | 5.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.1 ms (0.39x) | 2.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.4 ms (0.40x) | 3.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 8.8 ms (0.38x) | 23.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 4.6 ms (0.37x) | 12.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 5.8 ms (0.39x) | 14.8 ms |
| JpegDecode | - | 109 ms (0.46x) | 238 ms |
| FillPolygon | Case=all-states | 11.5 ms (0.41x) | 28.2 ms |
| FillPolygon | Case=mississippi | 156 us (0.37x) | 421 us |
| FillPolygon | Case=utah | 142 us (0.50x) | 286 us |
| DrawText | Case=Decorated | 236 us (0.17x) | 1.3 ms |
| DrawText | Case=Outlined | 9.9 ms (0.40x) | 24.5 ms |
| DrawText | Case=Plain | 219 us (0.21x) | 1.0 ms |
| DrawText | Case=RepeatedGlyphs | 216 us (0.15x) | 1.4 ms |
| DrawShapes | Case=DrawBeziers | 3.9 ms (0.30x) | 12.7 ms |
| DrawShapes | Case=DrawPolygon | 582 us (0.24x) | 2.4 ms |
| DrawShapes | Case=EllipseStressTest | 7.5 ms (0.22x) | 33.5 ms |
| DrawShapes | Case=FillPathGradientBrush | 1.5 ms (0.39x) | 3.8 ms |
| DrawShapes | Case=FillRectangle | 248 us (0.34x) | 732 us |
| DrawShapes | Case=FillWithPattern | 133 us (0.02x) | 5.7 ms |
| MapRender | - | 12.1 ms (0.28x) | 42.9 ms |
| UiFrame | Case=AnimationTick | 2.2 ms (0.21x) | 10.6 ms |
| UiFrame | Case=DataGrid | 3.5 ms (0.80x) | 4.3 ms |
| UiFrame | Case=DirtyRegion | 156 us (0.49x) | 320 us |
| UiFrame | Case=Effects | 3.6 ms (0.36x) | 10.0 ms |
| UiFrame | Case=OpacityLayers | 3.5 ms (0.11x) | 32.0 ms |
| UiFrame | Case=WindowFrame-1080p | 2.1 ms (0.21x) | 10.2 ms |
| UiFrame | Case=WindowFrame-4K | 4.6 ms (0.13x) | 34.3 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 2.4 ms (0.15x) | 16.1 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 3.1 ms (0.13x) | 23.2 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 5.2 ms (0.14x) | 38.0 ms |
| Processing | Case=Crop | 68.8 us (0.38x) | 182 us |
| Processing | Case=Resize | 3.5 ms (0.66x) | 5.4 ms |
| Processing | Case=Rotate | 11.7 ms (0.30x) | 39.4 ms |
| Processing | Case=Skew | 9.8 ms (0.27x) | 35.9 ms |
| GaussianBlur | - |  | 10.1 ms |
| Throughput | Workers=1, Workload=DataGrid | 3.4 ms (0.83x) | 4.1 ms |
| Throughput | Workers=1, Workload=DrawScene | 2.8 ms (0.22x) | 12.8 ms |
| Throughput | Workers=1, Workload=Effects | 3.7 ms (0.36x) | 10.2 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 24.4 ms (0.59x) | 41.2 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 3.6 ms (0.12x) | 31.4 ms |
| Throughput | Workers=1, Workload=WindowFrame | 2.1 ms (0.21x) | 10.3 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 4.7 ms (0.13x) | 35.6 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 5.3 ms (0.13x) | 39.9 ms |
| Throughput | Workers=16, Workload=DataGrid | 29.6 ms (0.88x) | 33.5 ms |
| Throughput | Workers=16, Workload=Effects | 38.9 ms (0.62x) | 62.7 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 38.1 ms (0.24x) | 161 ms |
| Throughput | Workers=16, Workload=WindowFrame | 20.4 ms (0.37x) | 55.8 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 56.3 ms (0.29x) | 191 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 64.9 ms (0.30x) | 214 ms |
| Throughput | Workers=2, Workload=DataGrid | 3.6 ms (0.81x) | 4.4 ms |
| Throughput | Workers=2, Workload=DrawScene | 2.8 ms (0.21x) | 13.2 ms |
| Throughput | Workers=2, Workload=Effects | 5.7 ms (0.54x) | 10.6 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 24.4 ms (0.53x) | 46.1 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 4.8 ms (0.15x) | 32.5 ms |
| Throughput | Workers=2, Workload=WindowFrame | 2.3 ms (0.22x) | 10.3 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 6.3 ms (0.16x) | 39.5 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 7.6 ms (0.18x) | 41.8 ms |
| Throughput | Workers=4, Workload=DataGrid | 6.6 ms (1.00x) | 6.7 ms |
| Throughput | Workers=4, Workload=DrawScene | 4.7 ms (0.29x) | 16.3 ms |
| Throughput | Workers=4, Workload=Effects | 10.0 ms (0.68x) | 14.9 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 34.0 ms (0.49x) | 69.8 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 9.6 ms (0.24x) | 39.6 ms |
| Throughput | Workers=4, Workload=WindowFrame | 4.6 ms (0.34x) | 13.4 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 14.0 ms (0.29x) | 47.7 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 15.8 ms (0.30x) | 53.5 ms |
| Throughput | Workers=8, Workload=DataGrid | 14.7 ms (0.93x) | 15.8 ms |
| Throughput | Workers=8, Workload=Effects | 20.4 ms (0.66x) | 31.1 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 17.6 ms (0.22x) | 81.6 ms |
| Throughput | Workers=8, Workload=WindowFrame | 10.4 ms (0.37x) | 28.0 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 27.7 ms (0.29x) | 97.0 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 33.7 ms (0.30x) | 111 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 219 ms | 2.2 ms | 66.0 MB | 0.38 |  |
| - | SkiaSharp | 581 ms | 3.4 ms | 8.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 296 ms | 2.7 ms | 8.7 KB | 0.51 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 7.8 ms | 61.0 us | 4.9 MB | 0.40 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 19.7 ms | 21.0 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 5.8 ms | 23.5 us | 4.9 MB | 0.47 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 12.4 ms | 135 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 6.5 ms | 36.0 us | 4.9 MB | 0.44 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 14.7 ms | 137 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.0 ms | 90.5 us | 4.9 MB | 0.38 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 31.5 ms | 62.1 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 6.2 ms | 25.0 us | 4.9 MB | 0.44 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 14.3 ms | 58.2 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 7.3 ms | 18.1 us | 4.9 MB | 0.41 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 17.8 ms | 112 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 55.8 ms | 130 us | 30.6 MB | 0.37 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 150 ms | 1.7 ms | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 33.0 ms | 273 us | 30.6 MB | 0.40 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 81.6 ms | 69.5 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 42.6 ms | 221 us | 30.6 MB | 0.39 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 108 ms | 848 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 105 ms | 888 us | 60.2 MB | 0.35 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 297 ms | 3.6 ms | 344 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 62.0 ms | 21.9 us | 60.2 MB | 0.37 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 170 ms | 254 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 78.4 ms | 1.1 ms | 60.2 MB | 0.36 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 219 ms | 424 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 13.2 ms | 19.7 us | 8.1 MB | 0.40 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 33.2 ms | 89.6 us | 584 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 7.9 ms | 26.3 us | 8.1 MB | 0.39 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 20.0 ms | 203 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 9.7 ms | 16.2 us | 8.1 MB | 0.40 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 24.0 ms | 25.0 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.2 ms | 19.2 us | 913.1 KB | 0.41 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 5.4 ms | 8.3 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.1 ms | 4.1 us | 913.1 KB | 0.39 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.8 ms | 1.2 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.4 ms | 1.1 us | 913.1 KB | 0.40 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 3.5 ms | 6.1 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 8.8 ms | 53.4 us | 4.9 MB | 0.38 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 23.2 ms | 39.1 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 4.6 ms | 18.9 us | 4.9 MB | 0.37 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 12.3 ms | 7.7 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 5.8 ms | 15.9 us | 4.9 MB | 0.39 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 14.8 ms | 5.2 us | 344 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 109 ms | 465 us | 10.1 MB | 0.46 |  |
| - | SkiaSharp | 238 ms | 711 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 11.5 ms | 46.8 us | 0 B | 0.41 |  |
| Case=all-states | SkiaSharp | 28.2 ms | 355 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 156 us | 267 ns | 0 B | 0.37 |  |
| Case=mississippi | SkiaSharp | 421 us | 415 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 142 us | 256 ns | 0 B | 0.50 |  |
| Case=utah | SkiaSharp | 286 us | 1.3 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 236 us | 135 ns | 1.2 KB | 0.17 |  |
| Case=Decorated | SkiaSharp | 1.3 ms | 18.9 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 9.9 ms | 12.0 us | 2.2 MB | 0.40 |  |
| Case=Outlined | SkiaSharp | 24.5 ms | 115 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 219 us | 778 ns | 0 B | 0.21 |  |
| Case=Plain | SkiaSharp | 1.0 ms | 3.0 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 216 us | 221 ns | 0 B | 0.15 |  |
| Case=RepeatedGlyphs | SkiaSharp | 1.4 ms | 2.0 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 3.9 ms | 27.6 us | 0 B | 0.30 |  |
| Case=DrawBeziers | SkiaSharp | 12.7 ms | 11.4 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 582 us | 858 ns | 4 B | 0.24 |  |
| Case=DrawPolygon | SkiaSharp | 2.4 ms | 13.7 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 7.5 ms | 28.7 us | 0 B | 0.22 |  |
| Case=EllipseStressTest | SkiaSharp | 33.5 ms | 33.4 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 1.5 ms | 11.4 us | 6.4 KB | 0.39 |  |
| Case=FillPathGradientBrush | SkiaSharp | 3.8 ms | 43.0 us | 832 B | 1.00 |  |
| Case=FillRectangle | SDM new | 248 us | 2.2 us | 0 B | 0.34 |  |
| Case=FillRectangle | SkiaSharp | 732 us | 2.6 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 133 us | 406 ns | 408 B | 0.02 |  |
| Case=FillWithPattern | SkiaSharp | 5.7 ms | 106 us | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 12.1 ms | 120 us | 56 B | 0.28 |  |
| - | SkiaSharp | 42.9 ms | 305 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 2.2 ms | 8.7 us | 127.8 KB | 0.21 | worst frame 2.80 ms, p99 2.41 ms, over 289 frames |
| Case=AnimationTick | SkiaSharp | 10.6 ms | 101 us | 17.1 KB | 1.00 | worst frame 11.35 ms, p99 11.27 ms, over 122 frames |
| Case=DataGrid | SDM new | 3.5 ms | 8.9 us | 315.1 KB | 0.80 |  |
| Case=DataGrid | SkiaSharp | 4.3 ms | 55.8 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 156 us | 1.2 us | 22.5 KB | 0.49 |  |
| Case=DirtyRegion | SkiaSharp | 320 us | 697 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 3.6 ms | 11.3 us | 141.6 KB | 0.36 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 10.0 ms | 39.2 us | 17.0 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 3.5 ms | 14.6 us | 177.3 KB | 0.11 |  |
| Case=OpacityLayers | SkiaSharp | 32.0 ms | 185 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 2.1 ms | 9.2 us | 126.3 KB | 0.21 |  |
| Case=WindowFrame-1080p | SkiaSharp | 10.2 ms | 91.4 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 4.6 ms | 17.4 us | 126.3 KB | 0.13 |  |
| Case=WindowFrame-4K | SkiaSharp | 34.3 ms | 55.7 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 2.4 ms | 10.1 us | 130.6 KB | 0.15 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 16.1 ms | 46.1 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 3.1 ms | 27.1 us | 130.6 KB | 0.13 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 23.2 ms | 253 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 5.2 ms | 26.2 us | 68.7 KB | 0.14 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 38.0 ms | 28.1 us | 17.1 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 68.8 us | 204 ns | 288 B | 0.38 |  |
| Case=Crop | SkiaSharp | 182 us | 727 ns | 184 B | 1.00 |  |
| Case=Resize | SDM new | 3.5 ms | 4.5 us | 130.7 KB | 0.66 |  |
| Case=Resize | SkiaSharp | 5.4 ms | 8.4 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 11.7 ms | 121 us | 1.5 KB | 0.30 |  |
| Case=Rotate | SkiaSharp | 39.4 ms | 87.5 us | 272 B | 1.00 |  |
| Case=Skew | SDM new | 9.8 ms | 43.0 us | 1.5 KB | 0.27 |  |
| Case=Skew | SkiaSharp | 35.9 ms | 98.4 us | 272 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 10.1 ms | 67.4 us | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 3.4 ms | 13.8 us | 315.0 KB | 0.83 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 4.1 ms | 6.0 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 2.8 ms | 4.2 us | 27 B | 0.22 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 12.8 ms | 29.2 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 3.7 ms | 33.5 us | 141.5 KB | 0.36 |  |
| Workers=1, Workload=Effects | SkiaSharp | 10.2 ms | 5.5 us | 17.0 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 24.4 ms | 206 us | 371.5 KB | 0.59 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 41.2 ms | 62.2 us | 2.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 3.6 ms | 13.1 us | 177.3 KB | 0.12 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 31.4 ms | 24.5 us | 5.6 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 2.1 ms | 4.2 us | 126.3 KB | 0.21 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 10.3 ms | 77.5 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 4.7 ms | 44.8 us | 126.3 KB | 0.13 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 35.6 ms | 27.8 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 5.3 ms | 40.6 us | 68.7 KB | 0.13 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 39.9 ms | 857 us | 17.1 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 29.6 ms | 429 us | 4.9 MB | 0.88 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 33.5 ms | 221 us | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 38.9 ms | 173 us | 2.1 MB | 0.62 |  |
| Workers=16, Workload=Effects | SkiaSharp | 62.7 ms | 2.0 ms | 273.3 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 38.1 ms | 3.6 ms | 2.8 MB | 0.24 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 161 ms | 2.0 ms | 90.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 20.4 ms | 217 us | 2.0 MB | 0.37 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 55.8 ms | 129 us | 273.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 56.3 ms | 270 us | 2.0 MB | 0.29 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 191 ms | 520 us | 274.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 64.9 ms | 207 us | 1.1 MB | 0.30 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 214 ms | 2.3 ms | 273.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 3.6 ms | 72.9 us | 630.1 KB | 0.81 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 4.4 ms | 13.3 us | 162.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 2.8 ms | 15.2 us | 0 B | 0.21 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 13.2 ms | 65.6 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 5.7 ms | 212 us | 275.0 KB | 0.54 |  |
| Workers=2, Workload=Effects | SkiaSharp | 10.6 ms | 90.4 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 24.4 ms | 24.0 us | 742.4 KB | 0.53 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 46.1 ms | 1.4 ms | 4.3 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 4.8 ms | 88.5 us | 354.6 KB | 0.15 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 32.5 ms | 167 us | 11.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 2.3 ms | 23.2 us | 252.5 KB | 0.22 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 10.3 ms | 26.5 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 6.3 ms | 14.4 us | 252.5 KB | 0.16 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 39.5 ms | 462 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 7.6 ms | 57.2 us | 137.4 KB | 0.18 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 41.8 ms | 49.8 us | 34.2 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 6.6 ms | 38.9 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 6.7 ms | 40.7 us | 325.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 4.7 ms | 51.5 us | 72 B | 0.29 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 16.3 ms | 186 us | 33.2 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 10.0 ms | 31.5 us | 535.5 KB | 0.68 |  |
| Workers=4, Workload=Effects | SkiaSharp | 14.9 ms | 70.7 us | 68.3 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 34.0 ms | 206 us | 1.5 MB | 0.49 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 69.8 ms | 108 us | 8.6 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 9.6 ms | 344 us | 709.1 KB | 0.24 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 39.6 ms | 193 us | 22.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 4.6 ms | 96.2 us | 505.1 KB | 0.34 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 13.4 ms | 216 us | 68.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 14.0 ms | 85.4 us | 505.1 KB | 0.29 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 47.7 ms | 252 us | 68.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 15.8 ms | 70.7 us | 274.7 KB | 0.30 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 53.5 ms | 209 us | 68.4 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 14.7 ms | 52.0 us | 2.5 MB | 0.93 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 15.8 ms | 12.3 us | 650.1 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 20.4 ms | 347 us | 1.0 MB | 0.66 |  |
| Workers=8, Workload=Effects | SkiaSharp | 31.1 ms | 689 us | 136.5 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 17.6 ms | 139 us | 1.4 MB | 0.22 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 81.6 ms | 1.3 ms | 45.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 10.4 ms | 49.3 us | 1010.2 KB | 0.37 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 28.0 ms | 414 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 27.7 ms | 375 us | 1010.5 KB | 0.29 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 97.0 ms | 2.1 ms | 137.8 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 33.7 ms | 186 us | 549.9 KB | 0.30 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 111 ms | 4.8 ms | 136.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 297 | 559 | 604 | 1.89x | 2.03x | 315.0 KB | 315.1 KB | 1.00x |  |
| DataGrid | SkiaSharp | 245 | 454 | 601 | 1.85x | 2.45x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 360 | 707 | 843 | 1.96x | 2.34x | 27 B | 18 B | 3.43x |  |
| DrawScene | SkiaSharp | 78.0 | 151 | 245 | 1.94x | 3.15x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 272 | 349 | 398 | 1.28x | 1.46x | 141.5 KB | 133.9 KB | 1.48x |  |
| Effects | SkiaSharp | 98.3 | 188 | 269 | 1.91x | 2.73x | 17.0 KB | 17.1 KB | 1.00x |  |
| LoadResizeSave | SDM new | 41.0 | 82.0 | 118 | 2.00x | 2.87x | 371.5 KB | 371.3 KB | 2.05x |  |
| LoadResizeSave | SkiaSharp | 24.3 | 43.4 | 57.3 | 1.79x | 2.36x | 2.2 KB | 2.2 KB | 1.00x |  |
| OpacityLayers | SDM new | 275 | 418 | 417 | 1.52x | 1.52x | 177.3 KB | 177.3 KB | 4.13x |  |
| OpacityLayers | SkiaSharp | 31.9 | 61.6 | 101 | 1.93x | 3.17x | 5.6 KB | 5.6 KB | 1.00x |  |
| WindowFrame | SDM new | 466 | 874 | 875 | 1.88x | 1.88x | 126.3 KB | 126.3 KB | 2.92x |  |
| WindowFrame | SkiaSharp | 97.4 | 194 | 300 | 2.00x | 3.08x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 212 | 315 | 287 | 1.49x | 1.36x | 126.3 KB | 126.3 KB | 3.41x |  |
| WindowFrame4K | SkiaSharp | 28.1 | 50.6 | 83.9 | 1.80x | 2.99x | 17.1 KB | 17.2 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 188 | 262 | 253 | 1.39x | 1.34x | 68.7 KB | 68.7 KB | 3.38x |  |
| WindowFrameZoom2 | SkiaSharp | 25.1 | 47.9 | 74.8 | 1.91x | 2.98x | 17.1 KB | 17.1 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 466 | 874 | 875 | 769 | 783 | 94% | 47% | 21% | 11% |
| WindowFrame | SkiaSharp | 97.4 | 194 | 300 | 285 | 287 | 100% | 77% | 37% | 18% |
| WindowFrame4K | SDM new | 212 | 315 | 287 | 289 | 284 | 74% | 34% | 17% | 8% |
| WindowFrame4K | SkiaSharp | 28.1 | 50.6 | 83.9 | 82.5 | 83.7 | 90% | 75% | 37% | 19% |
| WindowFrameZoom2 | SDM new | 188 | 262 | 253 | 238 | 246 | 70% | 34% | 16% | 8% |
| WindowFrameZoom2 | SkiaSharp | 25.1 | 47.9 | 74.8 | 71.8 | 74.7 | 95% | 75% | 36% | 19% |
| DataGrid | SDM new | 297 | 559 | 604 | 544 | 541 | 94% | 51% | 23% | 11% |
| DataGrid | SkiaSharp | 245 | 454 | 601 | 506 | 478 | 92% | 61% | 26% | 12% |
| OpacityLayers | SDM new | 275 | 418 | 417 | 455 | 420 | 76% | 38% | 21% | 10% |
| OpacityLayers | SkiaSharp | 31.9 | 61.6 | 101 | 98.1 | 99.5 | 97% | 79% | 38% | 20% |
| Effects | SDM new | 272 | 349 | 398 | 391 | 411 | 64% | 37% | 18% | 9% |
| Effects | SkiaSharp | 98.3 | 188 | 269 | 257 | 255 | 96% | 68% | 33% | 16% |
| DrawScene | SDM new | 360 | 707 | 843 |  |  | 98% | 58% |  |  |
| DrawScene | SkiaSharp | 78.0 | 151 | 245 |  |  | 97% | 79% |  |  |
| LoadResizeSave | SDM new | 41.0 | 82.0 | 118 |  |  | 100% | 72% |  |  |
| LoadResizeSave | SkiaSharp | 24.3 | 43.4 | 57.3 |  |  | 89% | 59% |  |  |
