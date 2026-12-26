# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  beca51a782f288e93eb564a7da10dc8141022265
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52015334875
machine: Neoverse-N2, 4 logical cores, Ubuntu 24.04.5 LTS (aarch64)
sdm:     bench/lib/sdm (package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0, branch: main, commit: 7a8076c)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 257 ms (0.58x) | 445 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 14.4 ms (1.09x) | 13.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 12.4 ms (1.42x) | 8.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 13.2 ms (1.28x) | 10.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 18.1 ms (0.89x) | 20.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 12.9 ms (1.26x) | 10.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 14.0 ms (1.12x) | 12.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 96.9 ms (1.01x) | 96.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 78.0 ms (1.32x) | 59.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 84.9 ms (1.15x) | 73.9 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 187 ms (0.96x) | 193 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 146 ms (1.19x) | 122 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 163 ms (1.08x) | 151 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 24.5 ms (1.13x) | 21.7 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.5 ms (1.30x) | 14.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.9 ms (1.23x) | 17.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.5 ms (0.96x) | 3.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.4 ms (1.23x) | 2.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.7 ms (1.12x) | 2.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 16.1 ms (1.08x) | 15.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 12.7 ms (1.43x) | 8.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 12.8 ms (1.24x) | 10.3 ms |
| JpegDecode | - | 197 ms (1.07x) | 184 ms |
| FillPolygon | Case=all-states | 13.2 ms (0.72x) | 18.4 ms |
| FillPolygon | Case=mississippi | 355 us (1.05x) | 340 us |
| FillPolygon | Case=utah | 338 us (1.24x) | 274 us |
| DrawText | Case=Decorated | 416 us (0.81x) | 513 us |
| DrawText | Case=Outlined | 13.7 ms (1.05x) | 13.1 ms |
| DrawText | Case=Plain | 380 us (0.94x) | 404 us |
| DrawText | Case=RepeatedGlyphs | 398 us (0.84x) | 473 us |
| DrawShapes | Case=DrawBeziers | 5.7 ms (0.86x) | 6.6 ms |
| DrawShapes | Case=DrawPolygon | 995 us (0.72x) | 1.4 ms |
| DrawShapes | Case=EllipseStressTest | 11.9 ms (0.83x) | 14.4 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.0 ms (1.21x) | 2.5 ms |
| DrawShapes | Case=FillRectangle | 891 us (0.66x) | 1.4 ms |
| DrawShapes | Case=FillWithPattern | 238 us (0.09x) | 2.6 ms |
| MapRender | - | 17.6 ms (0.55x) | 32.0 ms |
| UiFrame | Case=AnimationTick | 4.3 ms (1.09x) | 3.9 ms |
| UiFrame | Case=DataGrid | 5.6 ms (1.83x) | 3.1 ms |
| UiFrame | Case=DirtyRegion | 253 us (1.67x) | 152 us |
| UiFrame | Case=Effects | 6.0 ms (0.33x) | 17.9 ms |
| UiFrame | Case=OpacityLayers | 12.6 ms (0.86x) | 14.7 ms |
| UiFrame | Case=WindowFrame-1080p | 4.0 ms (1.06x) | 3.8 ms |
| UiFrame | Case=WindowFrame-4K | 7.5 ms (0.67x) | 11.2 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 4.7 ms (0.76x) | 6.2 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.0 ms (0.73x) | 8.2 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 8.9 ms (0.70x) | 12.8 ms |
| Processing | Case=Crop | 160 us | failed |
| Processing | Case=Resize | 3.8 ms | failed |
| Processing | Case=Rotate | 6.7 ms | failed |
| Processing | Case=Skew | 7.2 ms | failed |
| GaussianBlur | - |  | failed |
| Throughput | Workers=1, Workload=DataGrid | 5.8 ms (1.93x) | 3.0 ms |
| Throughput | Workers=1, Workload=DrawScene | 4.6 ms (0.84x) | 5.5 ms |
| Throughput | Workers=1, Workload=Effects | 6.2 ms (0.35x) | 17.8 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 34.2 ms (1.03x) | 33.3 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 12.6 ms (0.86x) | 14.6 ms |
| Throughput | Workers=1, Workload=WindowFrame | 4.1 ms (1.07x) | 3.9 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 7.8 ms (0.72x) | 10.8 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 8.7 ms (0.68x) | 12.9 ms |
| Throughput | Workers=16, Workload=DataGrid | 26.6 ms (1.18x) | 22.4 ms |
| Throughput | Workers=16, Workload=Effects | 40.4 ms (0.52x) | 77.6 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 57.3 ms (0.90x) | 63.6 ms |
| Throughput | Workers=16, Workload=WindowFrame | 19.2 ms (1.06x) | 18.2 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 38.0 ms (0.76x) | 49.8 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 43.8 ms (0.76x) | 57.3 ms |
| Throughput | Workers=2, Workload=DataGrid | 5.9 ms (1.58x) | 3.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 4.7 ms (0.83x) | 5.6 ms |
| Throughput | Workers=2, Workload=Effects | 8.1 ms (0.45x) | 18.0 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 35.2 ms (1.05x) | 33.6 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 12.9 ms (0.86x) | 15.0 ms |
| Throughput | Workers=2, Workload=WindowFrame | 4.2 ms (1.04x) | 4.1 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 7.7 ms (0.69x) | 11.1 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 8.9 ms (0.68x) | 13.1 ms |
| Throughput | Workers=4, Workload=DataGrid | 6.5 ms (1.22x) | 5.4 ms |
| Throughput | Workers=4, Workload=DrawScene | 4.8 ms (0.79x) | 6.1 ms |
| Throughput | Workers=4, Workload=Effects | 10.1 ms (0.53x) | 19.2 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 37.2 ms (1.09x) | 34.2 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 13.8 ms (0.88x) | 15.6 ms |
| Throughput | Workers=4, Workload=WindowFrame | 4.7 ms (1.00x) | 4.7 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 9.1 ms (0.76x) | 12.0 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 10.1 ms (0.74x) | 13.7 ms |
| Throughput | Workers=8, Workload=DataGrid | 13.4 ms (1.27x) | 10.6 ms |
| Throughput | Workers=8, Workload=Effects | 21.7 ms (0.54x) | 39.8 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 28.6 ms (0.89x) | 32.2 ms |
| Throughput | Workers=8, Workload=WindowFrame | 9.7 ms (1.07x) | 9.1 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 19.5 ms (0.78x) | 24.9 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 22.7 ms (0.76x) | 30.0 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 257 ms | 288 us | 66.2 MB | 0.58 |  |
| - | SkiaSharp | 445 ms | 433 us | 8.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 262 ms | 209 us | 8.7 KB | 0.59 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 14.4 ms | 18.8 us | 4.9 MB | 1.09 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 13.2 ms | 21.4 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 12.4 ms | 11.8 us | 4.9 MB | 1.42 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.7 ms | 2.9 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 13.2 ms | 14.2 us | 4.9 MB | 1.28 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 10.3 ms | 19.5 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 18.1 ms | 24.1 us | 4.9 MB | 0.89 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.4 ms | 16.3 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 12.9 ms | 8.6 us | 4.9 MB | 1.26 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.2 ms | 38.6 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 14.0 ms | 10.3 us | 4.9 MB | 1.12 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 12.5 ms | 15.8 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 96.9 ms | 92.0 us | 30.6 MB | 1.01 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 96.1 ms | 41.6 us | 824 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 78.0 ms | 60.8 us | 30.6 MB | 1.32 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 59.1 ms | 26.9 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 84.9 ms | 53.5 us | 30.6 MB | 1.15 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 73.9 ms | 81.4 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 187 ms | 158 us | 60.2 MB | 0.96 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 193 ms | 56.6 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 146 ms | 221 us | 60.2 MB | 1.19 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 122 ms | 93.5 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 163 ms | 186 us | 60.2 MB | 1.08 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 151 ms | 100 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 24.5 ms | 22.8 us | 8.1 MB | 1.13 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.7 ms | 34.2 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.5 ms | 7.8 us | 8.1 MB | 1.30 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 14.2 ms | 14.3 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.9 ms | 7.6 us | 8.1 MB | 1.23 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 17.0 ms | 12.7 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.5 ms | 4.0 us | 913.1 KB | 0.96 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.6 ms | 1.1 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.4 ms | 543 ns | 913.1 KB | 1.23 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.0 ms | 929 ns | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.7 ms | 1.9 us | 913.1 KB | 1.12 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.4 ms | 1.4 us | 345 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 16.1 ms | 7.9 us | 4.9 MB | 1.08 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 15.0 ms | 7.1 us | 440 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 12.7 ms | 8.9 us | 4.9 MB | 1.43 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 8.9 ms | 5.7 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 12.8 ms | 5.5 us | 4.9 MB | 1.24 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 10.3 ms | 8.1 us | 344 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 197 ms | 119 us | 10.1 MB | 1.07 |  |
| - | SkiaSharp | 184 ms | 479 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 13.2 ms | 94.6 us | 0 B | 0.72 |  |
| Case=all-states | SkiaSharp | 18.4 ms | 97.7 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 355 us | 681 ns | 0 B | 1.05 |  |
| Case=mississippi | SkiaSharp | 340 us | 346 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 338 us | 472 ns | 0 B | 1.24 |  |
| Case=utah | SkiaSharp | 274 us | 556 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 416 us | 412 ns | 1.2 KB | 0.81 |  |
| Case=Decorated | SkiaSharp | 513 us | 546 ns | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 13.7 ms | 9.1 us | 2.2 MB | 1.05 |  |
| Case=Outlined | SkiaSharp | 13.1 ms | 6.6 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 380 us | 93 ns | 0 B | 0.94 |  |
| Case=Plain | SkiaSharp | 404 us | 1.4 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 398 us | 437 ns | 3 B | 0.84 |  |
| Case=RepeatedGlyphs | SkiaSharp | 473 us | 637 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.7 ms | 4.0 us | 0 B | 0.86 |  |
| Case=DrawBeziers | SkiaSharp | 6.6 ms | 8.6 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 995 us | 1.5 us | 0 B | 0.72 |  |
| Case=DrawPolygon | SkiaSharp | 1.4 ms | 932 ns | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 11.9 ms | 7.4 us | 0 B | 0.83 |  |
| Case=EllipseStressTest | SkiaSharp | 14.4 ms | 18.1 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.0 ms | 1.4 us | 6.4 KB | 1.21 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.5 ms | 977 ns | 847 B | 1.00 |  |
| Case=FillRectangle | SDM new | 891 us | 414 ns | 2 B | 0.66 |  |
| Case=FillRectangle | SkiaSharp | 1.4 ms | 986 ns | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 238 us | 175 ns | 408 B | 0.09 |  |
| Case=FillWithPattern | SkiaSharp | 2.6 ms | 257 ns | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 17.6 ms | 48.7 us | 56 B | 0.55 |  |
| - | SkiaSharp | 32.0 ms | 182 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 4.3 ms | 10.1 us | 123.6 KB | 1.09 | worst frame 6.02 ms, p99 6.02 ms, over 88 frames |
| Case=AnimationTick | SkiaSharp | 3.9 ms | 4.0 us | 17.1 KB | 1.00 | worst frame 4.06 ms, p99 4.00 ms, over 309 frames |
| Case=DataGrid | SDM new | 5.6 ms | 41.2 us | 315.1 KB | 1.83 |  |
| Case=DataGrid | SkiaSharp | 3.1 ms | 5.7 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 253 us | 516 ns | 21.8 KB | 1.67 |  |
| Case=DirtyRegion | SkiaSharp | 152 us | 166 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 6.0 ms | 11.2 us | 137.3 KB | 0.33 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 17.9 ms | 20.0 us | 17.0 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 12.6 ms | 12.6 us | 177.3 KB | 0.86 |  |
| Case=OpacityLayers | SkiaSharp | 14.7 ms | 7.5 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.0 ms | 2.6 us | 122.0 KB | 1.06 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.8 ms | 3.7 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 7.5 ms | 21.3 us | 122.0 KB | 0.67 |  |
| Case=WindowFrame-4K | SkiaSharp | 11.2 ms | 23.2 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 4.7 ms | 13.5 us | 126.3 KB | 0.76 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.2 ms | 6.0 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 6.0 ms | 7.8 us | 126.4 KB | 0.73 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.2 ms | 5.9 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 8.9 ms | 20.6 us | 68.7 KB | 0.70 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.8 ms | 20.0 us | 17.1 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 160 us | 5.3 us | 289 B |  |  |
| Case=Crop | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Resize | SDM new | 3.8 ms | 158 us | 578.6 KB |  |  |
| Case=Resize | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Rotate | SDM new | 6.7 ms | 68.5 us | 275.2 KB |  |  |
| Case=Rotate | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Skew | SDM new | 7.2 ms | 111 us | 181.1 KB |  |  |
| Case=Skew | SkiaSharp | failed |  |  |  | failed: no result |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | failed |  |  |  | failed: no result |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 5.8 ms | 39.0 us | 315.3 KB | 1.93 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 3.0 ms | 2.3 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 4.6 ms | 3.2 us | 0 B | 0.84 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 5.5 ms | 2.9 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 6.2 ms | 18.6 us | 137.3 KB | 0.35 |  |
| Workers=1, Workload=Effects | SkiaSharp | 17.8 ms | 14.6 us | 17.0 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 34.2 ms | 7.6 us | 371.1 KB | 1.03 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 33.3 ms | 6.7 us | 2.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 12.6 ms | 3.1 us | 177.3 KB | 0.86 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 14.6 ms | 3.5 us | 5.6 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 4.1 ms | 7.3 us | 122.0 KB | 1.07 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.9 ms | 4.5 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 7.8 ms | 88.8 us | 122.1 KB | 0.72 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 10.8 ms | 6.9 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 8.7 ms | 15.2 us | 68.7 KB | 0.68 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 12.9 ms | 13.1 us | 17.1 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 26.6 ms | 171 us | 4.9 MB | 1.18 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 22.4 ms | 357 us | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 40.4 ms | 532 us | 2.0 MB | 0.52 |  |
| Workers=16, Workload=Effects | SkiaSharp | 77.6 ms | 872 us | 273.3 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 57.3 ms | 565 us | 2.8 MB | 0.90 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 63.6 ms | 219 us | 90.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 19.2 ms | 452 us | 1.9 MB | 1.06 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 18.2 ms | 458 us | 273.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 38.0 ms | 509 us | 1.9 MB | 0.76 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 49.8 ms | 608 us | 273.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 43.8 ms | 750 us | 1.1 MB | 0.76 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 57.3 ms | 399 us | 273.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 5.9 ms | 9.3 us | 630.3 KB | 1.58 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 3.7 ms | 2.8 us | 162.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 4.7 ms | 3.2 us | 0 B | 0.83 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.6 ms | 6.8 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 8.1 ms | 19.4 us | 267.6 KB | 0.45 |  |
| Workers=2, Workload=Effects | SkiaSharp | 18.0 ms | 10.7 us | 34.1 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 35.2 ms | 33.5 us | 742.2 KB | 1.05 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 33.6 ms | 1.9 us | 4.3 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 12.9 ms | 45.4 us | 354.6 KB | 0.86 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 15.0 ms | 17.8 us | 11.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 4.2 ms | 9.5 us | 244.1 KB | 1.04 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 4.1 ms | 7.7 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 7.7 ms | 9.8 us | 244.1 KB | 0.69 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 11.1 ms | 13.0 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 8.9 ms | 10.3 us | 137.4 KB | 0.68 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 13.1 ms | 4.5 us | 34.2 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 6.5 ms | 137 us | 1.2 MB | 1.22 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 5.4 ms | 28.3 us | 325.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 4.8 ms | 10.4 us | 40 B | 0.79 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.1 ms | 71.8 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 10.1 ms | 88.7 us | 519.3 KB | 0.53 |  |
| Workers=4, Workload=Effects | SkiaSharp | 19.2 ms | 306 us | 68.2 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 37.2 ms | 622 us | 1.4 MB | 1.09 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 34.2 ms | 10.4 us | 8.6 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 13.8 ms | 253 us | 709.1 KB | 0.88 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 15.6 ms | 155 us | 22.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 4.7 ms | 94.9 us | 488.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 4.7 ms | 87.5 us | 68.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 9.1 ms | 61.6 us | 488.2 KB | 0.76 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 12.0 ms | 89.7 us | 68.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 10.1 ms | 46.2 us | 274.8 KB | 0.74 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 13.7 ms | 74.0 us | 68.4 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 13.4 ms | 231 us | 2.5 MB | 1.27 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 10.6 ms | 109 us | 650.0 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 21.7 ms | 145 us | 1.0 MB | 0.54 |  |
| Workers=8, Workload=Effects | SkiaSharp | 39.8 ms | 322 us | 136.5 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 28.6 ms | 506 us | 1.4 MB | 0.89 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 32.2 ms | 974 us | 45.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 9.7 ms | 259 us | 976.4 KB | 1.07 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 9.1 ms | 254 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 19.5 ms | 584 us | 976.5 KB | 0.78 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 24.9 ms | 671 us | 136.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 22.7 ms | 121 us | 549.5 KB | 0.76 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 30.0 ms | 248 us | 137.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 173 | 340 | 611 | 1.96x | 3.52x | 315.3 KB | 315.1 KB | 0.82x |  |
| DataGrid | SkiaSharp | 334 | 538 | 748 | 1.61x | 2.24x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 219 | 430 | 833 | 1.97x | 3.81x | 0 B | 10 B | 1.27x |  |
| DrawScene | SkiaSharp | 183 | 356 | 656 | 1.94x | 3.57x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 162 | 247 | 396 | 1.52x | 2.45x | 137.3 KB | 129.8 KB | 1.90x |  |
| Effects | SkiaSharp | 56.2 | 111 | 208 | 1.97x | 3.70x | 17.0 KB | 17.0 KB | 1.00x |  |
| LoadResizeSave | SDM new | 29.2 | 56.8 | 108 | 1.94x | 3.68x | 371.1 KB | 371.1 KB | 0.92x |  |
| LoadResizeSave | SkiaSharp | 30.0 | 59.6 | 117 | 1.98x | 3.90x | 2.2 KB | 2.1 KB | 1.00x |  |
| OpacityLayers | SDM new | 79.4 | 156 | 290 | 1.96x | 3.66x | 177.3 KB | 177.3 KB | 1.13x |  |
| OpacityLayers | SkiaSharp | 68.4 | 133 | 256 | 1.95x | 3.75x | 5.6 KB | 5.6 KB | 1.00x |  |
| WindowFrame | SDM new | 243 | 473 | 853 | 1.95x | 3.52x | 122.0 KB | 122.0 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 259 | 493 | 854 | 1.91x | 3.30x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 128 | 260 | 438 | 2.04x | 3.43x | 122.1 KB | 122.0 KB | 1.32x |  |
| WindowFrame4K | SkiaSharp | 92.2 | 180 | 333 | 1.95x | 3.61x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 115 | 225 | 396 | 1.95x | 3.45x | 68.7 KB | 68.7 KB | 1.36x |  |
| WindowFrameZoom2 | SkiaSharp | 77.8 | 152 | 292 | 1.96x | 3.75x | 17.1 KB | 17.1 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 243 | 473 | 853 | 826 | 834 | 98% | 88% | 43% | 21% |
| WindowFrame | SkiaSharp | 259 | 493 | 854 | 881 | 881 | 95% | 83% | 43% | 21% |
| WindowFrame4K | SDM new | 128 | 260 | 438 | 410 | 421 | 102% | 86% | 40% | 21% |
| WindowFrame4K | SkiaSharp | 92.2 | 180 | 333 | 321 | 321 | 98% | 90% | 44% | 22% |
| WindowFrameZoom2 | SDM new | 115 | 225 | 396 | 353 | 365 | 98% | 86% | 38% | 20% |
| WindowFrameZoom2 | SkiaSharp | 77.8 | 152 | 292 | 267 | 279 | 98% | 94% | 43% | 22% |
| DataGrid | SDM new | 173 | 340 | 611 | 595 | 602 | 98% | 88% | 43% | 22% |
| DataGrid | SkiaSharp | 334 | 538 | 748 | 758 | 713 | 80% | 56% | 28% | 13% |
| OpacityLayers | SDM new | 79.4 | 156 | 290 | 279 | 279 | 98% | 91% | 44% | 22% |
| OpacityLayers | SkiaSharp | 68.4 | 133 | 256 | 248 | 252 | 98% | 94% | 45% | 23% |
| Effects | SDM new | 162 | 247 | 396 | 369 | 396 | 76% | 61% | 28% | 15% |
| Effects | SkiaSharp | 56.2 | 111 | 208 | 201 | 206 | 99% | 93% | 45% | 23% |
| DrawScene | SDM new | 219 | 430 | 833 |  |  | 98% | 95% |  |  |
| DrawScene | SkiaSharp | 183 | 356 | 656 |  |  | 97% | 89% |  |  |
| LoadResizeSave | SDM new | 29.2 | 56.8 | 108 |  |  | 97% | 92% |  |  |
| LoadResizeSave | SkiaSharp | 30.0 | 59.6 | 117 |  |  | 99% | 97% |  |  |
