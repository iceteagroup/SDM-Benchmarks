# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, GDI+ (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  b71d28db7c49fd83e9d6d3da328aa9b85461273f
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52749136791
machine: AMD EPYC 9V74 80-Core Processor, 4 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100 (AMD64)
sdm:     bench/lib/sdm (package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0, branch: main, commit: 7a8076c)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | GDI+ | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 255 ms (0.20x) | 1.29 s | 652 ms (0.51x) | 1.56 s (1.21x) | 331 ms (0.26x) | 588 ms (0.46x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 9.3 ms (0.82x) | 11.3 ms | 26.0 ms (2.30x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 6.6 ms (0.76x) | 8.7 ms | 18.0 ms (2.07x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 7.4 ms (0.73x) | 10.2 ms | 20.6 ms (2.03x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.5 ms (0.53x) | 23.7 ms | 38.4 ms (1.62x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 6.9 ms (0.33x) | 20.8 ms | 20.3 ms (0.97x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 8.7 ms (0.41x) | 21.4 ms | 23.7 ms (1.11x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 64.4 ms (0.47x) | 136 ms | 189 ms (1.39x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 39.3 ms (0.32x) | 124 ms | 118 ms (0.95x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 48.2 ms (0.38x) | 127 ms | 144 ms (1.13x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 124 ms (0.86x) | 145 ms | 359 ms (2.48x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 75.6 ms (0.65x) | 116 ms | 225 ms (1.93x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 97.1 ms (0.77x) | 125 ms | 278 ms (2.22x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 14.9 ms (0.84x) | 17.8 ms | 43.4 ms (2.43x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.1 ms (0.68x) | 14.9 ms | 33.5 ms (2.25x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 12.0 ms (0.75x) | 16.1 ms | 33.4 ms (2.07x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.6 ms (0.84x) | 3.1 ms | 6.6 ms (2.10x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.4 ms (0.52x) | 2.6 ms | 3.7 ms (1.41x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.8 ms (0.65x) | 2.7 ms | 4.5 ms (1.65x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 10.5 ms (0.53x) | 19.6 ms | 29.6 ms (1.51x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.0 ms (0.35x) | 17.3 ms | 17.8 ms (1.03x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.2 ms (0.40x) | 18.1 ms | 20.4 ms (1.13x) |  |  |  |
| JpegDecode | - | 140 ms (0.85x) | 165 ms | 283 ms (1.71x) |  |  |  |
| FillPolygon | Case=all-states | 14.5 ms (0.54x) | 27.1 ms | 22.2 ms (0.82x) |  |  |  |
| FillPolygon | Case=mississippi | 239 us (0.51x) | 467 us | 288 us (0.62x) |  |  |  |
| FillPolygon | Case=utah | 234 us (0.43x) | 550 us | 202 us (0.37x) |  |  |  |
| DrawText | Case=Decorated | 325 us (0.18x) | 1.8 ms | 622 us (0.35x) |  |  |  |
| DrawText | Case=Outlined | 13.8 ms (0.35x) | 39.4 ms | 16.5 ms (0.42x) |  |  |  |
| DrawText | Case=Plain | 289 us (0.19x) | 1.5 ms | 502 us (0.33x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 308 us (0.28x) | 1.1 ms | 533 us (0.49x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 5.3 ms (0.69x) | 7.6 ms | 7.2 ms (0.95x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 811 us (0.63x) | 1.3 ms | 1.5 ms (1.13x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 10.5 ms (0.61x) | 17.4 ms | 13.3 ms (0.76x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 2.0 ms (0.25x) | 8.0 ms | 1.5 ms (0.19x) |  |  |  |
| DrawShapes | Case=FillRectangle | 375 us (0.06x) | 6.7 ms | 804 us (0.12x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 176 us (0.29x) | 599 us | 781 us (1.30x) |  |  |  |
| MapRender | - | 15.5 ms (0.54x) | 28.4 ms | 35.0 ms (1.23x) |  |  |  |
| UiFrame | Case=AnimationTick | 3.3 ms (0.32x) | 10.1 ms | 2.9 ms (0.29x) |  |  |  |
| UiFrame | Case=DataGrid | 5.0 ms (0.50x) | 10.0 ms | 2.8 ms (0.28x) |  |  |  |
| UiFrame | Case=DirtyRegion | 221 us (0.55x) | 400 us | 126 us (0.31x) |  |  |  |
| UiFrame | Case=Effects | 4.9 ms (0.14x) | 35.0 ms | 6.2 ms (0.18x) |  |  |  |
| UiFrame | Case=OpacityLayers | 5.9 ms (0.12x) | 48.9 ms | 6.5 ms (0.13x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 3.2 ms (0.33x) | 9.8 ms | 2.6 ms (0.26x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 6.0 ms (0.20x) | 30.4 ms | 7.3 ms (0.24x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 3.4 ms (0.23x) | 14.6 ms | 4.3 ms (0.30x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 4.2 ms (0.21x) | 20.1 ms | 5.6 ms (0.28x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 6.7 ms (0.20x) | 34.1 ms | 8.6 ms (0.25x) |  |  |  |
| Processing | Case=Crop | 87.3 us (0.01x) | 8.4 ms | 673 us (0.08x) | 4.2 ms (0.50x) | 717 us (0.09x) |  |
| Processing | Case=Resize | 3.0 ms (0.09x) | 34.5 ms | 1.9 ms (0.06x) | 43.2 ms (1.25x) | 5.2 ms (0.15x) |  |
| Processing | Case=Rotate | 11.1 ms (0.09x) | 125 ms | 24.6 ms (0.20x) | 801 ms (6.43x) | 60.6 ms (0.49x) |  |
| Processing | Case=Skew | 9.6 ms (0.09x) | 107 ms | 14.9 ms (0.14x) | 650 ms (6.09x) | 54.3 ms (0.51x) |  |
| GaussianBlur | - |  |  | 18.8 ms | 1.73 s | 9.6 ms |  |
| DetectEdges | - |  |  |  | 187 ms | 11.8 ms |  |
| Throughput | Workers=1, Workload=DataGrid | 5.0 ms (0.50x) | 10.0 ms | 3.1 ms (0.31x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 4.1 ms (0.51x) | 8.2 ms | 5.2 ms (0.64x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 4.8 ms (0.14x) | 35.1 ms | 6.2 ms (0.18x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 30.9 ms (0.30x) | 102 ms | 61.6 ms (0.60x) |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 6.0 ms (0.12x) | 49.1 ms | 6.4 ms (0.13x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 3.3 ms (0.33x) | 9.8 ms | 2.7 ms (0.27x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 6.0 ms (0.20x) | 29.9 ms | 7.3 ms (0.25x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 6.9 ms (0.20x) | 34.5 ms | 8.9 ms (0.26x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 40.3 ms (0.17x) | 234 ms | 271 ms (1.16x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 43.6 ms (0.13x) | 339 ms | 94.8 ms (0.28x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 48.7 ms (0.06x) | 765 ms | 55.9 ms (0.07x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 28.5 ms (0.15x) | 194 ms | 71.4 ms (0.37x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 71.4 ms (0.14x) | 526 ms | 121 ms (0.23x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 82.6 ms (0.14x) | 599 ms | 119 ms (0.20x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 5.4 ms (0.20x) | 27.3 ms | 4.0 ms (0.15x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 4.3 ms (0.21x) | 20.3 ms | 5.6 ms (0.28x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 6.5 ms (0.14x) | 45.3 ms | 6.8 ms (0.15x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 32.2 ms (0.19x) | 174 ms | 62.8 ms (0.36x) |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 6.8 ms (0.07x) | 95.0 ms | 6.6 ms (0.07x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.4 ms (0.15x) | 22.5 ms | 2.9 ms (0.13x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 8.4 ms (0.13x) | 64.8 ms | 9.6 ms (0.15x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 9.7 ms (0.13x) | 73.8 ms | 11.4 ms (0.15x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 9.4 ms (0.17x) | 55.7 ms | 65.0 ms (1.17x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 7.2 ms (0.18x) | 41.3 ms | 8.2 ms (0.20x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 11.5 ms (0.13x) | 86.5 ms | 20.5 ms (0.24x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 43.5 ms (0.13x) | 331 ms | 100 ms (0.30x) |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 12.9 ms (0.07x) | 185 ms | 12.6 ms (0.07x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 6.2 ms (0.13x) | 47.0 ms | 13.6 ms (0.29x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 17.0 ms (0.13x) | 132 ms | 25.0 ms (0.19x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 19.6 ms (0.13x) | 148 ms | 24.9 ms (0.17x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 19.9 ms (0.17x) | 115 ms | 134 ms (1.17x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 22.5 ms (0.13x) | 175 ms | 49.0 ms (0.28x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 25.2 ms (0.07x) | 375 ms | 26.7 ms (0.07x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 14.1 ms (0.15x) | 94.6 ms | 33.8 ms (0.36x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 34.2 ms (0.13x) | 258 ms | 57.4 ms (0.22x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 41.7 ms (0.14x) | 300 ms | 57.4 ms (0.19x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 255 ms | 280 us | 66.2 MB | 0.20 |  |
| - | GDI+ | 1.29 s | 1.5 ms | 1.4 KB | 1.00 |  |
| - | SkiaSharp | 652 ms | 377 us | 8.6 KB | 0.51 |  |
| - | SkiaSharp TargetSize | 338 ms | 746 us | 8.6 KB | 0.26 |  |
| - | Magick | 1.56 s | 1.1 ms | 63.2 KB | 1.21 |  |
| - | Magick SizeHint | 359 ms | 391 us | 68.8 KB | 0.28 |  |
| - | NetVips | 331 ms | 488 us | 29.4 KB | 0.26 |  |
| - | NetVips FullDecode | 420 ms | 1.5 ms | 38.3 KB | 0.33 |  |
| - | MagicScaler | 588 ms | 1.7 ms | 12.4 KB | 0.46 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 9.3 ms | 10.2 us | 4.9 MB | 0.82 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 11.3 ms | 71.3 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 26.0 ms | 14.2 us | 344 B | 2.30 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.6 ms | 103 us | 4.9 MB | 0.76 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 8.7 ms | 549 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 18.0 ms | 15.1 us | 344 B | 2.07 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 7.4 ms | 62.6 us | 4.9 MB | 0.73 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 10.2 ms | 24.0 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 20.6 ms | 35.8 us | 351 B | 2.03 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.5 ms | 45.8 us | 4.9 MB | 0.53 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 23.7 ms | 83.1 us | 184 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 38.4 ms | 68.8 us | 344 B | 1.62 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 6.9 ms | 10.2 us | 4.9 MB | 0.33 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 20.8 ms | 14.7 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 20.3 ms | 22.4 us | 344 B | 0.97 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 8.7 ms | 42.4 us | 4.9 MB | 0.41 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 21.4 ms | 14.8 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.7 ms | 35.9 us | 344 B | 1.11 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 64.4 ms | 57.9 us | 30.6 MB | 0.47 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 136 ms | 168 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 189 ms | 1.6 ms | 344 B | 1.39 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 39.3 ms | 11.0 us | 30.6 MB | 0.32 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 124 ms | 157 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 118 ms | 36.8 us | 344 B | 0.95 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 48.2 ms | 16.0 us | 30.6 MB | 0.38 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 127 ms | 173 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 144 ms | 62.2 us | 344 B | 1.13 |  |
| Image=large.jpg, Quality=100 | SDM new | 124 ms | 91.3 us | 60.2 MB | 0.86 |  |
| Image=large.jpg, Quality=100 | GDI+ | 145 ms | 336 us | 136 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 359 ms | 301 us | 344 B | 2.48 |  |
| Image=large.jpg, Quality=75 | SDM new | 75.6 ms | 39.4 us | 60.2 MB | 0.65 |  |
| Image=large.jpg, Quality=75 | GDI+ | 116 ms | 264 us | 760 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 225 ms | 211 us | 344 B | 1.93 |  |
| Image=large.jpg, Quality=90 | SDM new | 97.1 ms | 58.2 us | 60.2 MB | 0.77 |  |
| Image=large.jpg, Quality=90 | GDI+ | 125 ms | 1.2 ms | 136 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 278 ms | 918 us | 344 B | 2.22 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 14.9 ms | 19.8 us | 8.1 MB | 0.84 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 17.8 ms | 62.2 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 43.4 ms | 99.9 us | 344 B | 2.43 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.1 ms | 220 us | 8.1 MB | 0.68 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 14.9 ms | 33.0 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 33.5 ms | 612 us | 344 B | 2.25 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 12.0 ms | 9.2 us | 8.1 MB | 0.75 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 16.1 ms | 20.5 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 33.4 ms | 15.7 us | 344 B | 2.07 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.6 ms | 18.6 us | 913.1 KB | 0.84 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 3.1 ms | 8.6 us | 149 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.6 ms | 3.3 us | 344 B | 2.10 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.4 ms | 555 ns | 913.1 KB | 0.52 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 2.6 ms | 6.6 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.7 ms | 4.4 us | 344 B | 1.41 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.8 ms | 12.6 us | 913.1 KB | 0.65 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 2.7 ms | 29.8 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.5 ms | 5.6 us | 344 B | 1.65 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 10.5 ms | 5.6 us | 4.9 MB | 0.53 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 19.6 ms | 193 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 29.6 ms | 123 us | 344 B | 1.51 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 6.0 ms | 7.3 us | 4.9 MB | 0.35 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 17.3 ms | 12.1 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 17.8 ms | 28.8 us | 344 B | 1.03 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.2 ms | 44.2 us | 4.9 MB | 0.40 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 18.1 ms | 200 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 20.4 ms | 34.1 us | 344 B | 1.13 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 140 ms | 74.8 us | 10.1 MB | 0.85 |  |
| - | GDI+ | 165 ms | 284 us | 1.1 KB | 1.00 |  |
| - | SkiaSharp | 283 ms | 264 us | 1.5 KB | 1.71 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 14.5 ms | 38.7 us | 0 B | 0.54 |  |
| Case=all-states | GDI+ | 27.1 ms | 21.4 us | 0 B | 1.00 |  |
| Case=all-states | SkiaSharp | 22.2 ms | 62.7 us | 0 B | 0.82 |  |
| Case=mississippi | SDM new | 239 us | 280 ns | 1 B | 0.51 |  |
| Case=mississippi | GDI+ | 467 us | 480 ns | 0 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 288 us | 1.2 us | 2 B | 0.62 |  |
| Case=utah | SDM new | 234 us | 153 ns | 0 B | 0.43 |  |
| Case=utah | GDI+ | 550 us | 396 ns | 2 B | 1.00 |  |
| Case=utah | SkiaSharp | 202 us | 477 ns | 0 B | 0.37 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 325 us | 525 ns | 1.2 KB | 0.18 |  |
| Case=Decorated | GDI+ | 1.8 ms | 9.7 us | 0 B | 1.00 |  |
| Case=Decorated | SkiaSharp | 622 us | 2.8 us | 4.1 KB | 0.35 |  |
| Case=Outlined | SDM new | 13.8 ms | 19.4 us | 2.2 MB | 0.35 |  |
| Case=Outlined | GDI+ | 39.4 ms | 35.8 us | 648 B | 1.00 |  |
| Case=Outlined | SkiaSharp | 16.5 ms | 118 us | 2.2 KB | 0.42 |  |
| Case=Plain | SDM new | 289 us | 835 ns | 0 B | 0.19 |  |
| Case=Plain | GDI+ | 1.5 ms | 1.8 us | 3 B | 1.00 |  |
| Case=Plain | SkiaSharp | 502 us | 996 ns | 4.1 KB | 0.33 |  |
| Case=RepeatedGlyphs | SDM new | 308 us | 230 ns | 0 B | 0.28 |  |
| Case=RepeatedGlyphs | GDI+ | 1.1 ms | 553 ns | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 533 us | 494 ns | 4.1 KB | 0.49 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.3 ms | 3.2 us | 0 B | 0.69 |  |
| Case=DrawBeziers | GDI+ | 7.6 ms | 9.3 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SkiaSharp | 7.2 ms | 18.9 us | 16.4 KB | 0.95 |  |
| Case=DrawPolygon | SDM new | 811 us | 457 ns | 0 B | 0.63 |  |
| Case=DrawPolygon | GDI+ | 1.3 ms | 629 ns | 0 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 1.5 ms | 3.9 us | 7.0 KB | 1.13 |  |
| Case=EllipseStressTest | SDM new | 10.5 ms | 5.1 us | 0 B | 0.61 |  |
| Case=EllipseStressTest | GDI+ | 17.4 ms | 25.2 us | 32 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 13.3 ms | 48.1 us | 0 B | 0.76 |  |
| Case=FillPathGradientBrush | SDM new | 2.0 ms | 956 ns | 6.4 KB | 0.25 |  |
| Case=FillPathGradientBrush | GDI+ | 8.0 ms | 57.4 us | 376 B | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.5 ms | 14.8 us | 832 B | 0.19 |  |
| Case=FillRectangle | SDM new | 375 us | 763 ns | 0 B | 0.06 |  |
| Case=FillRectangle | GDI+ | 6.7 ms | 11.2 us | 2 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 804 us | 1.7 us | 0 B | 0.12 |  |
| Case=FillWithPattern | SDM new | 176 us | 192 ns | 408 B | 0.29 |  |
| Case=FillWithPattern | GDI+ | 599 us | 907 ns | 24 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 781 us | 2.7 us | 192 B | 1.30 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 15.5 ms | 27.4 us | 56 B | 0.54 |  |
| - | GDI+ | 28.4 ms | 49.7 us | 56 B | 1.00 |  |
| - | SkiaSharp | 35.0 ms | 72.2 us | 88 B | 1.23 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.3 ms | 2.5 us | 123.6 KB | 0.32 | worst frame 3.64 ms, p99 3.47 ms, over 114 frames |
| Case=AnimationTick | GDI+ | 10.1 ms | 142 us | 9.0 KB | 1.00 | worst frame 14.63 ms, p99 13.47 ms, over 130 frames |
| Case=AnimationTick | SkiaSharp | 2.9 ms | 34.9 us | 17.1 KB | 0.29 | worst frame 4.48 ms, p99 4.03 ms, over 443 frames |
| Case=DataGrid | SDM new | 5.0 ms | 17.4 us | 315.1 KB | 0.50 |  |
| Case=DataGrid | GDI+ | 10.0 ms | 19.1 us | 51.9 KB | 1.00 |  |
| Case=DataGrid | SkiaSharp | 2.8 ms | 7.7 us | 81.3 KB | 0.28 |  |
| Case=DirtyRegion | SDM new | 221 us | 618 ns | 21.8 KB | 0.55 |  |
| Case=DirtyRegion | GDI+ | 400 us | 286 ns | 1.5 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 126 us | 511 ns | 2.8 KB | 0.31 |  |
| Case=Effects | SDM new | 4.9 ms | 96.7 us | 136.5 KB | 0.14 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | GDI+ | 35.0 ms | 20.2 us | 9.3 KB | 1.00 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 6.2 ms | 20.0 us | 17.0 KB | 0.18 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 5.9 ms | 5.4 us | 177.3 KB | 0.12 |  |
| Case=OpacityLayers | GDI+ | 48.9 ms | 35.7 us | 10.2 KB | 1.00 |  |
| Case=OpacityLayers | SkiaSharp | 6.5 ms | 60.2 us | 5.6 KB | 0.13 |  |
| Case=WindowFrame-1080p | SDM new | 3.2 ms | 9.6 us | 122.0 KB | 0.33 |  |
| Case=WindowFrame-1080p | GDI+ | 9.8 ms | 5.1 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 2.6 ms | 20.2 us | 17.1 KB | 0.26 |  |
| Case=WindowFrame-4K | SDM new | 6.0 ms | 24.3 us | 122.0 KB | 0.20 |  |
| Case=WindowFrame-4K | GDI+ | 30.4 ms | 239 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 7.3 ms | 46.4 us | 17.1 KB | 0.24 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 3.4 ms | 3.8 us | 126.3 KB | 0.23 |  |
| Case=WindowFrameZoom-1.25 | GDI+ | 14.6 ms | 10.6 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.3 ms | 27.6 us | 17.1 KB | 0.30 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 4.2 ms | 5.1 us | 126.4 KB | 0.21 |  |
| Case=WindowFrameZoom-1.5 | GDI+ | 20.1 ms | 17.9 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 5.6 ms | 79.3 us | 17.1 KB | 0.28 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 6.7 ms | 20.4 us | 68.7 KB | 0.20 |  |
| Case=WindowFrameZoom-2.0 | GDI+ | 34.1 ms | 59.5 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 8.6 ms | 68.5 us | 17.1 KB | 0.25 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 87.3 us | 61 ns | 288 B | 0.01 |  |
| Case=Crop | GDI+ | 8.4 ms | 2.6 us | 40 B | 1.00 |  |
| Case=Crop | SkiaSharp | 673 us | 2.6 us | 184 B | 0.08 |  |
| Case=Crop | Magick | 4.2 ms | 3.3 us | 2.2 KB | 0.50 |  |
| Case=Crop | NetVips | 717 us | 1.2 us | 2.1 KB | 0.09 |  |
| Case=Resize | SDM new | 3.0 ms | 27.0 us | 578.9 KB | 0.09 |  |
| Case=Resize | GDI+ | 34.5 ms | 390 us | 192 B | 1.00 |  |
| Case=Resize | SkiaSharp | 1.9 ms | 1.5 us | 192 B | 0.06 |  |
| Case=Resize | Magick | 43.2 ms | 46.5 us | 1.9 KB | 1.25 |  |
| Case=Resize | NetVips | 5.2 ms | 8.0 us | 2.1 KB | 0.15 |  |
| Case=Rotate | SDM new | 11.1 ms | 81.9 us | 275.5 KB | 0.09 |  |
| Case=Rotate | GDI+ | 125 ms | 2.1 ms | 96 B | 1.00 |  |
| Case=Rotate | SkiaSharp | 24.6 ms | 72.6 us | 272 B | 0.20 |  |
| Case=Rotate | Magick | 801 ms | 4.1 ms | 1.7 KB | 6.43 |  |
| Case=Rotate | NetVips | 60.6 ms | 142 us | 1.9 KB | 0.49 |  |
| Case=Skew | SDM new | 9.6 ms | 49.2 us | 180.9 KB | 0.09 |  |
| Case=Skew | GDI+ | 107 ms | 183 us | 120 B | 1.00 |  |
| Case=Skew | SkiaSharp | 14.9 ms | 36.5 us | 272 B | 0.14 |  |
| Case=Skew | Magick | 650 ms | 1.0 ms | 1.7 KB | 6.09 |  |
| Case=Skew | NetVips | 54.3 ms | 454 us | 1.9 KB | 0.51 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 18.8 ms | 18.5 us | 376 B |  |  |
| - | Magick | 1.73 s | 1.8 ms | 1.7 KB |  |  |
| - | NetVips | 9.6 ms | 32.3 us | 1.5 KB |  |  |

## DetectEdges

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | Magick | 187 ms | 173 us | 1.7 KB |  |  |
| - | NetVips | 11.8 ms | 16.0 us | 972 B |  |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 5.0 ms | 16.2 us | 314.9 KB | 0.50 |  |
| Workers=1, Workload=DataGrid | GDI+ | 10.0 ms | 17.8 us | 51.9 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 3.1 ms | 15.9 us | 81.3 KB | 0.31 |  |
| Workers=1, Workload=DrawScene | SDM new | 4.1 ms | 2.9 us | 31 B | 0.51 |  |
| Workers=1, Workload=DrawScene | GDI+ | 8.2 ms | 7.2 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 5.2 ms | 16.1 us | 8.3 KB | 0.64 |  |
| Workers=1, Workload=Effects | SDM new | 4.8 ms | 23.4 us | 136.5 KB | 0.14 |  |
| Workers=1, Workload=Effects | GDI+ | 35.1 ms | 17.6 us | 9.4 KB | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 6.2 ms | 29.7 us | 17.0 KB | 0.18 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 30.9 ms | 16.6 us | 371.1 KB | 0.30 |  |
| Workers=1, Workload=LoadResizeSave | GDI+ | 102 ms | 106 us | 352 B | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 61.6 ms | 48.7 us | 2.2 KB | 0.60 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 6.0 ms | 3.2 us | 177.3 KB | 0.12 |  |
| Workers=1, Workload=OpacityLayers | GDI+ | 49.1 ms | 92.5 us | 10.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 6.4 ms | 49.9 us | 5.6 KB | 0.13 |  |
| Workers=1, Workload=WindowFrame | SDM new | 3.3 ms | 24.4 us | 122.0 KB | 0.33 |  |
| Workers=1, Workload=WindowFrame | GDI+ | 9.8 ms | 15.4 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 2.7 ms | 7.6 us | 17.1 KB | 0.27 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 6.0 ms | 10.3 us | 122.0 KB | 0.20 |  |
| Workers=1, Workload=WindowFrame4K | GDI+ | 29.9 ms | 9.6 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 7.3 ms | 45.8 us | 17.1 KB | 0.25 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 6.9 ms | 2.6 us | 68.7 KB | 0.20 |  |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 34.5 ms | 16.4 us | 9.0 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 8.9 ms | 38.1 us | 17.1 KB | 0.26 |  |
| Workers=16, Workload=DataGrid | SDM new | 40.3 ms | 407 us | 4.9 MB | 0.17 |  |
| Workers=16, Workload=DataGrid | GDI+ | 234 ms | 3.3 ms | 830.0 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 271 ms | 1.3 ms | 1.3 MB | 1.16 |  |
| Workers=16, Workload=Effects | SDM new | 43.6 ms | 126 us | 2.0 MB | 0.13 |  |
| Workers=16, Workload=Effects | GDI+ | 339 ms | 1.3 ms | 148.4 KB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 94.8 ms | 3.8 ms | 274.1 KB | 0.28 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 48.7 ms | 310 us | 2.8 MB | 0.06 |  |
| Workers=16, Workload=OpacityLayers | GDI+ | 765 ms | 1.9 ms | 163.5 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 55.9 ms | 753 us | 90.0 KB | 0.07 |  |
| Workers=16, Workload=WindowFrame | SDM new | 28.5 ms | 165 us | 1.9 MB | 0.15 |  |
| Workers=16, Workload=WindowFrame | GDI+ | 194 ms | 2.2 ms | 138.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 71.4 ms | 888 us | 273.8 KB | 0.37 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 71.4 ms | 476 us | 1.9 MB | 0.14 |  |
| Workers=16, Workload=WindowFrame4K | GDI+ | 526 ms | 404 us | 138.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 121 ms | 1.4 ms | 273.8 KB | 0.23 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 82.6 ms | 765 us | 1.1 MB | 0.14 |  |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 599 ms | 609 us | 140.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 119 ms | 5.0 ms | 273.8 KB | 0.20 |  |
| Workers=2, Workload=DataGrid | SDM new | 5.4 ms | 76.9 us | 630.3 KB | 0.20 |  |
| Workers=2, Workload=DataGrid | GDI+ | 27.3 ms | 168 us | 103.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 4.0 ms | 38.9 us | 162.5 KB | 0.15 |  |
| Workers=2, Workload=DrawScene | SDM new | 4.3 ms | 50.7 us | 0 B | 0.21 |  |
| Workers=2, Workload=DrawScene | GDI+ | 20.3 ms | 168 us | 0 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.6 ms | 146 us | 16.6 KB | 0.28 |  |
| Workers=2, Workload=Effects | SDM new | 6.5 ms | 49.5 us | 266.2 KB | 0.14 |  |
| Workers=2, Workload=Effects | GDI+ | 45.3 ms | 494 us | 18.5 KB | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 6.8 ms | 136 us | 34.1 KB | 0.15 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 32.2 ms | 198 us | 742.1 KB | 0.19 |  |
| Workers=2, Workload=LoadResizeSave | GDI+ | 174 ms | 89.0 us | 704 B | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 62.8 ms | 846 us | 4.3 KB | 0.36 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 6.8 ms | 79.7 us | 354.6 KB | 0.07 |  |
| Workers=2, Workload=OpacityLayers | GDI+ | 95.0 ms | 759 us | 20.4 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 6.6 ms | 41.6 us | 11.3 KB | 0.07 |  |
| Workers=2, Workload=WindowFrame | SDM new | 3.4 ms | 36.9 us | 244.1 KB | 0.15 |  |
| Workers=2, Workload=WindowFrame | GDI+ | 22.5 ms | 16.2 us | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 2.9 ms | 41.0 us | 34.2 KB | 0.13 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 8.4 ms | 94.4 us | 244.1 KB | 0.13 |  |
| Workers=2, Workload=WindowFrame4K | GDI+ | 64.8 ms | 114 us | 17.8 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 9.6 ms | 120 us | 34.3 KB | 0.15 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 9.7 ms | 192 us | 137.5 KB | 0.13 |  |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 73.8 ms | 23.7 us | 18.0 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 11.4 ms | 113 us | 34.3 KB | 0.15 |  |
| Workers=4, Workload=DataGrid | SDM new | 9.4 ms | 126 us | 1.2 MB | 0.17 |  |
| Workers=4, Workload=DataGrid | GDI+ | 55.7 ms | 503 us | 207.5 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 65.0 ms | 746 us | 325.0 KB | 1.17 |  |
| Workers=4, Workload=DrawScene | SDM new | 7.2 ms | 65.0 us | 0 B | 0.18 |  |
| Workers=4, Workload=DrawScene | GDI+ | 41.3 ms | 485 us | 0 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 8.2 ms | 18.2 us | 33.2 KB | 0.20 |  |
| Workers=4, Workload=Effects | SDM new | 11.5 ms | 27.1 us | 516.7 KB | 0.13 |  |
| Workers=4, Workload=Effects | GDI+ | 86.5 ms | 292 us | 37.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 20.5 ms | 212 us | 68.2 KB | 0.24 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 43.5 ms | 293 us | 1.4 MB | 0.13 |  |
| Workers=4, Workload=LoadResizeSave | GDI+ | 331 ms | 851 us | 1.4 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 100 ms | 102 us | 8.6 KB | 0.30 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 12.9 ms | 53.8 us | 709.1 KB | 0.07 |  |
| Workers=4, Workload=OpacityLayers | GDI+ | 185 ms | 609 us | 40.9 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 12.6 ms | 129 us | 22.5 KB | 0.07 |  |
| Workers=4, Workload=WindowFrame | SDM new | 6.2 ms | 32.7 us | 488.2 KB | 0.13 |  |
| Workers=4, Workload=WindowFrame | GDI+ | 47.0 ms | 434 us | 34.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 13.6 ms | 165 us | 68.4 KB | 0.29 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 17.0 ms | 25.1 us | 488.2 KB | 0.13 |  |
| Workers=4, Workload=WindowFrame4K | GDI+ | 132 ms | 1.2 ms | 34.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 25.0 ms | 237 us | 68.6 KB | 0.19 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 19.6 ms | 18.9 us | 275.0 KB | 0.13 |  |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 148 ms | 191 us | 35.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 24.9 ms | 145 us | 68.4 KB | 0.17 |  |
| Workers=8, Workload=DataGrid | SDM new | 19.9 ms | 116 us | 2.5 MB | 0.17 |  |
| Workers=8, Workload=DataGrid | GDI+ | 115 ms | 2.4 ms | 415.0 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 134 ms | 289 us | 650.0 KB | 1.17 |  |
| Workers=8, Workload=Effects | SDM new | 22.5 ms | 21.0 us | 1.0 MB | 0.13 |  |
| Workers=8, Workload=Effects | GDI+ | 175 ms | 3.0 ms | 74.2 KB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 49.0 ms | 380 us | 136.5 KB | 0.28 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 25.2 ms | 117 us | 1.4 MB | 0.07 |  |
| Workers=8, Workload=OpacityLayers | GDI+ | 375 ms | 558 us | 81.8 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 26.7 ms | 503 us | 45.2 KB | 0.07 |  |
| Workers=8, Workload=WindowFrame | SDM new | 14.1 ms | 42.9 us | 976.3 KB | 0.15 |  |
| Workers=8, Workload=WindowFrame | GDI+ | 94.6 ms | 337 us | 69.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 33.8 ms | 401 us | 136.9 KB | 0.36 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 34.2 ms | 260 us | 976.9 KB | 0.13 |  |
| Workers=8, Workload=WindowFrame4K | GDI+ | 258 ms | 206 us | 69.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 57.4 ms | 77.4 us | 136.9 KB | 0.22 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 41.7 ms | 268 us | 549.4 KB | 0.14 |  |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 300 ms | 1.8 ms | 70.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 57.4 ms | 184 us | 137.1 KB | 0.19 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 199 | 371 | 427 | 1.87x | 2.15x | 314.9 KB | 315.1 KB | 5.95x |  |
| DataGrid | GDI+ | 100 | 73.3 | 71.8 | 0.73x | 0.72x | 51.9 KB | 51.9 KB | 1.00x |  |
| DataGrid | SkiaSharp | 325 | 505 | 61.5 | 1.55x | 0.19x | 81.3 KB | 81.3 KB | 0.86x |  |
| DrawScene | SDM new | 242 | 464 | 553 | 1.92x | 2.28x | 31 B | 0 B | 5.71x |  |
| DrawScene | GDI+ | 122 | 98.4 | 96.8 | 0.80x | 0.79x | 0 B | 0 B | 1.00x |  |
| DrawScene | SkiaSharp | 191 | 356 | 491 | 1.87x | 2.57x | 8.3 KB | 8.3 KB | 5.07x |  |
| Effects | SDM new | 206 | 310 | 348 | 1.50x | 1.69x | 136.5 KB | 129.2 KB | 7.52x |  |
| Effects | GDI+ | 28.5 | 44.1 | 46.2 | 1.55x | 1.62x | 9.4 KB | 9.3 KB | 1.00x |  |
| Effects | SkiaSharp | 160 | 295 | 195 | 1.84x | 1.21x | 17.0 KB | 17.0 KB | 4.21x |  |
| LoadResizeSave | SDM new | 32.3 | 62.0 | 91.9 | 1.92x | 2.84x | 371.1 KB | 371.2 KB | 7.61x |  |
| LoadResizeSave | GDI+ | 9.8 | 11.5 | 12.1 | 1.18x | 1.23x | 352 B | 352 B | 1.00x |  |
| LoadResizeSave | SkiaSharp | 16.2 | 31.9 | 39.9 | 1.96x | 2.46x | 2.2 KB | 2.1 KB | 3.31x |  |
| OpacityLayers | SDM new | 167 | 293 | 311 | 1.75x | 1.86x | 177.3 KB | 177.3 KB | 14.42x |  |
| OpacityLayers | GDI+ | 20.4 | 21.1 | 21.6 | 1.04x | 1.06x | 10.2 KB | 10.2 KB | 1.00x |  |
| OpacityLayers | SkiaSharp | 157 | 301 | 318 | 1.92x | 2.02x | 5.6 KB | 5.6 KB | 14.75x |  |
| WindowFrame | SDM new | 306 | 589 | 650 | 1.93x | 2.13x | 122.0 KB | 122.0 KB | 7.63x |  |
| WindowFrame | GDI+ | 102 | 88.8 | 85.2 | 0.87x | 0.84x | 8.7 KB | 8.7 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 376 | 694 | 294 | 1.84x | 0.78x | 17.1 KB | 17.1 KB | 3.45x |  |
| WindowFrame4K | SDM new | 165 | 238 | 235 | 1.44x | 1.42x | 122.0 KB | 122.0 KB | 7.76x |  |
| WindowFrame4K | GDI+ | 33.4 | 30.8 | 30.3 | 0.92x | 0.91x | 8.7 KB | 8.7 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 136 | 209 | 160 | 1.53x | 1.17x | 17.1 KB | 17.1 KB | 5.29x |  |
| WindowFrameZoom2 | SDM new | 146 | 206 | 204 | 1.42x | 1.40x | 68.7 KB | 68.7 KB | 7.57x |  |
| WindowFrameZoom2 | GDI+ | 29.0 | 27.1 | 27.0 | 0.94x | 0.93x | 9.0 KB | 8.8 KB | 1.00x |  |
| WindowFrameZoom2 | SkiaSharp | 112 | 175 | 161 | 1.56x | 1.43x | 17.1 KB | 17.1 KB | 5.96x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 306 | 589 | 650 | 569 | 562 | 96% | 53% | 23% | 11% |
| WindowFrame | GDI+ | 102 | 88.8 | 85.2 | 84.6 | 82.6 | 44% | 21% | 10% | 5% |
| WindowFrame | SkiaSharp | 376 | 694 | 294 | 237 | 224 | 92% | 20% | 8% | 4% |
| WindowFrame4K | SDM new | 165 | 238 | 235 | 234 | 224 | 72% | 36% | 18% | 8% |
| WindowFrame4K | GDI+ | 33.4 | 30.8 | 30.3 | 31.0 | 30.4 | 46% | 23% | 12% | 6% |
| WindowFrame4K | SkiaSharp | 136 | 209 | 160 | 139 | 132 | 77% | 29% | 13% | 6% |
| WindowFrameZoom2 | SDM new | 146 | 206 | 204 | 192 | 194 | 71% | 35% | 16% | 8% |
| WindowFrameZoom2 | GDI+ | 29.0 | 27.1 | 27.0 | 26.7 | 26.7 | 47% | 23% | 12% | 6% |
| WindowFrameZoom2 | SkiaSharp | 112 | 175 | 161 | 139 | 135 | 78% | 36% | 15% | 8% |
| DataGrid | SDM new | 199 | 371 | 427 | 402 | 397 | 93% | 54% | 25% | 13% |
| DataGrid | GDI+ | 100 | 73.3 | 71.8 | 69.8 | 68.4 | 37% | 18% | 9% | 4% |
| DataGrid | SkiaSharp | 325 | 505 | 61.5 | 59.6 | 59.0 | 78% | 5% | 2% | 1% |
| OpacityLayers | SDM new | 167 | 293 | 311 | 318 | 329 | 87% | 46% | 24% | 12% |
| OpacityLayers | GDI+ | 20.4 | 21.1 | 21.6 | 21.3 | 20.9 | 52% | 27% | 13% | 6% |
| OpacityLayers | SkiaSharp | 157 | 301 | 318 | 299 | 286 | 96% | 51% | 24% | 11% |
| Effects | SDM new | 206 | 310 | 348 | 356 | 367 | 75% | 42% | 22% | 11% |
| Effects | GDI+ | 28.5 | 44.1 | 46.2 | 45.6 | 47.3 | 77% | 41% | 20% | 10% |
| Effects | SkiaSharp | 160 | 295 | 195 | 163 | 169 | 92% | 30% | 13% | 7% |
| DrawScene | SDM new | 242 | 464 | 553 |  |  | 96% | 57% |  |  |
| DrawScene | GDI+ | 122 | 98.4 | 96.8 |  |  | 40% | 20% |  |  |
| DrawScene | SkiaSharp | 191 | 356 | 491 |  |  | 93% | 64% |  |  |
| LoadResizeSave | SDM new | 32.3 | 62.0 | 91.9 |  |  | 96% | 71% |  |  |
| LoadResizeSave | GDI+ | 9.8 | 11.5 | 12.1 |  |  | 59% | 31% |  |  |
| LoadResizeSave | SkiaSharp | 16.2 | 31.9 | 39.9 |  |  | 98% | 61% |  |  |
