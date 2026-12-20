# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, GDI+ (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC and Impeller are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  e04b9485d32cf60aea3c83699fe42574f97be049
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/50648317916
machine: AMD EPYC 7763 64-Core Processor, 4 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100 (AMD64)
sdm:     bench/lib/sdm (branch: main, commit: 5d24eff)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SDM new | GDI+ | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 325 ms (0.22x) | 1.49 s | 790 ms (0.53x) | 2.03 s (1.36x) | 394 ms (0.26x) | 667 ms (0.45x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.0 ms (1.06x) | 11.3 ms | 34.9 ms (3.09x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.4 ms (0.88x) | 9.6 ms | 23.4 ms (2.44x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 9.3 ms (0.94x) | 9.9 ms | 26.2 ms (2.63x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 16.3 ms (0.53x) | 31.1 ms | 48.5 ms (1.56x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 9.3 ms (0.33x) | 27.9 ms | 30.0 ms (1.08x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 11.7 ms (0.41x) | 28.4 ms | 30.0 ms (1.06x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 79.2 ms (0.51x) | 155 ms | 236 ms (1.53x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 53.6 ms (0.38x) | 139 ms | 149 ms (1.07x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 66.5 ms (0.46x) | 145 ms | 186 ms (1.28x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 158 ms (0.90x) | 176 ms | 451 ms (2.56x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 104 ms (0.69x) | 150 ms | 284 ms (1.89x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 123 ms (0.77x) | 160 ms | 349 ms (2.18x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 19.3 ms (1.03x) | 18.8 ms | 53.9 ms (2.87x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 13.3 ms (0.78x) | 17.0 ms | 36.5 ms (2.15x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 15.5 ms (0.95x) | 16.4 ms | 42.7 ms (2.60x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.3 ms (0.90x) | 3.7 ms | 8.2 ms (2.21x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.0 ms (0.64x) | 3.2 ms | 4.7 ms (1.50x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.4 ms (0.71x) | 3.3 ms | 5.7 ms (1.71x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.6 ms (0.48x) | 28.0 ms | 36.8 ms (1.31x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 8.1 ms (0.34x) | 23.7 ms | 22.6 ms (0.95x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 9.5 ms (0.30x) | 31.4 ms | 26.0 ms (0.83x) |  |  |  |
| JpegDecode | - | 185 ms (0.93x) | 200 ms | 342 ms (1.71x) |  |  |  |
| FillPolygon | Case=all-states | 21.5 ms (0.70x) | 30.8 ms | 31.3 ms (1.02x) |  |  |  |
| FillPolygon | Case=mississippi | 328 us (0.51x) | 639 us | 417 us (0.65x) |  |  |  |
| FillPolygon | Case=utah | 293 us (0.41x) | 711 us | 299 us (0.42x) |  |  |  |
| DrawText | Case=Decorated | 431 us (0.20x) | 2.2 ms | 833 us (0.38x) |  |  |  |
| DrawText | Case=Outlined | 18.8 ms (0.35x) | 53.2 ms | 21.0 ms (0.39x) |  |  |  |
| DrawText | Case=Plain | 396 us (0.20x) | 2.0 ms | 641 us (0.32x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 408 us (0.29x) | 1.4 ms | 787 us (0.57x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 8.3 ms (0.81x) | 10.3 ms | 10.8 ms (1.05x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 1.9 ms (1.09x) | 1.8 ms | 2.0 ms (1.16x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 14.3 ms (0.62x) | 23.0 ms | 21.3 ms (0.93x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 2.6 ms (0.20x) | 12.7 ms | 2.4 ms (0.19x) |  |  |  |
| DrawShapes | Case=FillRectangle | 688 us (0.06x) | 10.9 ms | 1.2 ms (0.11x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 279 us (0.32x) | 876 us | 2.7 ms (3.13x) |  |  |  |
| MapRender | - | 20.8 ms (0.57x) | 36.2 ms | 47.2 ms (1.30x) |  |  |  |
| UiFrame | Case=AnimationTick | 4.3 ms (0.36x) | 11.8 ms | 5.8 ms (0.49x) |  |  |  |
| UiFrame | Case=DataGrid | 6.7 ms (0.55x) | 12.3 ms | 4.1 ms (0.33x) |  |  |  |
| UiFrame | Case=DirtyRegion | 292 us (0.54x) | 536 us | 233 us (0.43x) |  |  |  |
| UiFrame | Case=Effects | 7.4 ms (0.18x) | 41.3 ms | 9.5 ms (0.23x) |  |  |  |
| UiFrame | Case=OpacityLayers | 9.9 ms (0.16x) | 60.4 ms | 16.8 ms (0.28x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 4.3 ms (0.37x) | 11.7 ms | 5.5 ms (0.47x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 9.6 ms (0.27x) | 35.0 ms | 17.9 ms (0.51x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 4.9 ms (0.28x) | 17.4 ms | 9.2 ms (0.53x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.0 ms (0.25x) | 24.0 ms | 12.6 ms (0.52x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 11.0 ms (0.27x) | 40.6 ms | 20.8 ms (0.51x) |  |  |  |
| Processing | Case=Crop | 111 us (0.01x) | 10.3 ms | 773 us (0.07x) | 6.8 ms (0.66x) | 958 us (0.09x) |  |
| Processing | Case=Resize | 7.4 ms (0.19x) | 39.5 ms | 5.3 ms (0.13x) | 57.8 ms (1.46x) | 7.4 ms (0.19x) |  |
| Processing | Case=Rotate | 26.8 ms (0.17x) | 161 ms | 37.0 ms (0.23x) | 1.08 s (6.70x) | 80.1 ms (0.50x) |  |
| Processing | Case=Skew | 25.4 ms (0.18x) | 140 ms | 32.3 ms (0.23x) | 842 ms (6.00x) | 72.0 ms (0.51x) |  |
| GaussianBlur | - |  |  | 24.1 ms | 2.04 s | 15.2 ms |  |
| DetectEdges | - |  |  |  | 223 ms | 16.7 ms |  |
| Throughput | Workers=1, Workload=DataGrid | 7.3 ms (0.57x) | 12.9 ms | 4.3 ms (0.34x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 6.3 ms (0.61x) | 10.4 ms | 8.3 ms (0.80x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 8.3 ms (0.20x) | 42.6 ms | 10.0 ms (0.23x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 41.4 ms (0.34x) | 121 ms | 72.4 ms (0.60x) |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 10.3 ms (0.17x) | 60.6 ms | 16.9 ms (0.28x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 4.5 ms (0.38x) | 11.9 ms | 5.7 ms (0.48x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 10.8 ms (0.30x) | 36.5 ms | 18.9 ms (0.52x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 12.4 ms (0.30x) | 41.4 ms | 21.1 ms (0.51x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 54.5 ms (0.16x) | 334 ms | 412 ms (1.23x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 74.4 ms (0.18x) | 421 ms | 148 ms (0.35x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 77.3 ms (0.08x) | 971 ms | 135 ms (0.14x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 39.6 ms (0.16x) | 254 ms | 121 ms (0.47x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 94.8 ms (0.15x) | 628 ms | 233 ms (0.37x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 109 ms (0.15x) | 723 ms | 239 ms (0.33x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 8.1 ms (0.20x) | 39.9 ms | 6.5 ms (0.16x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 8.8 ms (0.33x) | 26.9 ms | 9.1 ms (0.34x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 12.6 ms (0.22x) | 56.4 ms | 10.9 ms (0.19x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 42.9 ms (0.21x) | 206 ms | 73.8 ms (0.36x) |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 12.2 ms (0.10x) | 120 ms | 17.9 ms (0.15x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 5.2 ms (0.17x) | 31.0 ms | 6.4 ms (0.21x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 12.8 ms (0.17x) | 77.8 ms | 21.9 ms (0.28x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 15.5 ms (0.17x) | 90.1 ms | 23.5 ms (0.26x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 14.2 ms (0.18x) | 79.7 ms | 103 ms (1.29x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 10.3 ms (0.18x) | 57.0 ms | 14.3 ms (0.25x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 20.5 ms (0.19x) | 107 ms | 30.6 ms (0.29x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 55.5 ms (0.14x) | 391 ms | 120 ms (0.31x) |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 20.1 ms (0.08x) | 240 ms | 32.9 ms (0.14x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 9.6 ms (0.16x) | 61.6 ms | 23.8 ms (0.39x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 24.0 ms (0.15x) | 155 ms | 51.5 ms (0.33x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 27.4 ms (0.15x) | 180 ms | 50.8 ms (0.28x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 27.9 ms (0.17x) | 165 ms | 207 ms (1.26x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 38.3 ms (0.18x) | 211 ms | 70.8 ms (0.34x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 38.7 ms (0.08x) | 481 ms | 68.2 ms (0.14x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 19.9 ms (0.16x) | 125 ms | 58.0 ms (0.46x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 46.9 ms (0.15x) | 314 ms | 108 ms (0.34x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 52.5 ms (0.15x) | 360 ms | 108 ms (0.30x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 325 ms | 993 us | 66.0 MB | 0.22 |  |
| - | GDI+ | 1.49 s | 789 us | 1.4 KB | 1.00 |  |
| - | SkiaSharp | 790 ms | 1.6 ms | 8.6 KB | 0.53 |  |
| - | SkiaSharp TargetSize | 400 ms | 784 us | 8.6 KB | 0.27 |  |
| - | Magick | 2.03 s | 1.3 ms | 63.3 KB | 1.36 |  |
| - | Magick SizeHint | 435 ms | 2.4 ms | 69.7 KB | 0.29 |  |
| - | NetVips | 394 ms | 1.2 ms | 29.4 KB | 0.26 |  |
| - | NetVips FullDecode | 509 ms | 2.8 ms | 38.3 KB | 0.34 |  |
| - | MagicScaler | 667 ms | 1.0 ms | 13.3 KB | 0.45 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.0 ms | 17.2 us | 4.9 MB | 1.06 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 11.3 ms | 18.3 us | 158 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 34.9 ms | 638 us | 356 B | 3.09 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.4 ms | 16.8 us | 4.9 MB | 0.88 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 9.6 ms | 82.0 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 23.4 ms | 303 us | 344 B | 2.44 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 9.3 ms | 15.1 us | 4.9 MB | 0.94 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 9.9 ms | 15.5 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 26.2 ms | 102 us | 504 B | 2.63 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 16.3 ms | 18.2 us | 4.9 MB | 0.53 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 31.1 ms | 50.3 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 48.5 ms | 224 us | 344 B | 1.56 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 9.3 ms | 10.6 us | 4.9 MB | 0.33 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 27.9 ms | 26.9 us | 292 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 30.0 ms | 365 us | 504 B | 1.08 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 11.7 ms | 172 us | 4.9 MB | 0.41 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 28.4 ms | 14.4 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 30.0 ms | 46.0 us | 584 B | 1.06 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 79.2 ms | 81.2 us | 30.6 MB | 0.51 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 155 ms | 304 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 236 ms | 1.4 ms | 344 B | 1.53 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 53.6 ms | 47.2 us | 30.6 MB | 0.38 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 139 ms | 268 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 149 ms | 178 us | 344 B | 1.07 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 66.5 ms | 117 us | 30.6 MB | 0.46 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 145 ms | 147 us | 760 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 186 ms | 2.2 ms | 1.3 KB | 1.28 |  |
| Image=large.jpg, Quality=100 | SDM new | 158 ms | 400 us | 60.2 MB | 0.90 |  |
| Image=large.jpg, Quality=100 | GDI+ | 176 ms | 225 us | 136 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 451 ms | 1.4 ms | 344 B | 2.56 |  |
| Image=large.jpg, Quality=75 | SDM new | 104 ms | 700 us | 60.2 MB | 0.69 |  |
| Image=large.jpg, Quality=75 | GDI+ | 150 ms | 692 us | 136 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 284 ms | 211 us | 344 B | 1.89 |  |
| Image=large.jpg, Quality=90 | SDM new | 123 ms | 191 us | 60.2 MB | 0.77 |  |
| Image=large.jpg, Quality=90 | GDI+ | 160 ms | 202 us | 136 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 349 ms | 270 us | 344 B | 2.18 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 19.3 ms | 19.3 us | 8.1 MB | 1.03 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 18.8 ms | 252 us | 214 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 53.9 ms | 74.1 us | 584 B | 2.87 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 13.3 ms | 127 us | 8.1 MB | 0.78 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 17.0 ms | 13.7 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 36.5 ms | 79.8 us | 344 B | 2.15 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 15.5 ms | 49.9 us | 8.1 MB | 0.95 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 16.4 ms | 14.3 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 42.7 ms | 128 us | 344 B | 2.60 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.3 ms | 5.9 us | 913.1 KB | 0.90 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 3.7 ms | 23.6 us | 149 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 8.2 ms | 13.0 us | 344 B | 2.21 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.0 ms | 11.8 us | 913.1 KB | 0.64 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 3.2 ms | 2.0 us | 146 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.7 ms | 1.5 us | 374 B | 1.50 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.4 ms | 7.9 us | 913.1 KB | 0.71 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 3.3 ms | 14.1 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.7 ms | 5.3 us | 344 B | 1.71 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.6 ms | 15.9 us | 4.9 MB | 0.48 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 28.0 ms | 758 us | 240 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 36.8 ms | 87.6 us | 344 B | 1.31 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 8.1 ms | 11.9 us | 4.9 MB | 0.34 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 23.7 ms | 30.1 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 22.6 ms | 40.1 us | 344 B | 0.95 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 9.5 ms | 11.0 us | 4.9 MB | 0.30 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 31.4 ms | 1.8 ms | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 26.0 ms | 68.9 us | 344 B | 0.83 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 185 ms | 304 us | 10.1 MB | 0.93 |  |
| - | GDI+ | 200 ms | 894 us | 1.1 KB | 1.00 |  |
| - | SkiaSharp | 342 ms | 1.8 ms | 1.5 KB | 1.71 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 21.5 ms | 178 us | 0 B | 0.70 |  |
| Case=all-states | GDI+ | 30.8 ms | 128 us | 0 B | 1.00 |  |
| Case=all-states | SkiaSharp | 31.3 ms | 147 us | 0 B | 1.02 |  |
| Case=mississippi | SDM new | 328 us | 1.4 us | 0 B | 0.51 |  |
| Case=mississippi | GDI+ | 639 us | 1.4 us | 0 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 417 us | 1.1 us | 0 B | 0.65 |  |
| Case=utah | SDM new | 293 us | 2.3 us | 1 B | 0.41 |  |
| Case=utah | GDI+ | 711 us | 1.4 us | 0 B | 1.00 |  |
| Case=utah | SkiaSharp | 299 us | 103 ns | 0 B | 0.42 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 431 us | 691 ns | 1.2 KB | 0.20 |  |
| Case=Decorated | GDI+ | 2.2 ms | 38.2 us | 0 B | 1.00 |  |
| Case=Decorated | SkiaSharp | 833 us | 681 ns | 4.1 KB | 0.38 |  |
| Case=Outlined | SDM new | 18.8 ms | 187 us | 2.2 MB | 0.35 |  |
| Case=Outlined | GDI+ | 53.2 ms | 2.8 ms | 648 B | 1.00 |  |
| Case=Outlined | SkiaSharp | 21.0 ms | 86.4 us | 2.2 KB | 0.39 |  |
| Case=Plain | SDM new | 396 us | 5.5 us | 3 B | 0.20 |  |
| Case=Plain | GDI+ | 2.0 ms | 40.9 us | 8 B | 1.00 |  |
| Case=Plain | SkiaSharp | 641 us | 5.5 us | 4.1 KB | 0.32 |  |
| Case=RepeatedGlyphs | SDM new | 408 us | 8.3 us | 0 B | 0.29 |  |
| Case=RepeatedGlyphs | GDI+ | 1.4 ms | 29.9 us | 6 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 787 us | 2.7 us | 4.1 KB | 0.57 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 8.3 ms | 22.6 us | 0 B | 0.81 |  |
| Case=DrawBeziers | GDI+ | 10.3 ms | 294 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SkiaSharp | 10.8 ms | 142 us | 16.4 KB | 1.05 |  |
| Case=DrawPolygon | SDM new | 1.9 ms | 28.5 us | 0 B | 1.09 |  |
| Case=DrawPolygon | GDI+ | 1.8 ms | 38.6 us | 3 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 2.0 ms | 12.3 us | 7.0 KB | 1.16 |  |
| Case=EllipseStressTest | SDM new | 14.3 ms | 63.5 us | 87 B | 0.62 |  |
| Case=EllipseStressTest | GDI+ | 23.0 ms | 427 us | 0 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 21.3 ms | 175 us | 0 B | 0.93 |  |
| Case=FillPathGradientBrush | SDM new | 2.6 ms | 45.5 us | 6.4 KB | 0.20 |  |
| Case=FillPathGradientBrush | GDI+ | 12.7 ms | 122 us | 421 B | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 11.6 us | 832 B | 0.19 |  |
| Case=FillRectangle | SDM new | 688 us | 38.0 us | 2 B | 0.06 |  |
| Case=FillRectangle | GDI+ | 10.9 ms | 428 us | 42 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 1.2 ms | 13.6 us | 0 B | 0.11 |  |
| Case=FillWithPattern | SDM new | 279 us | 6.0 us | 408 B | 0.32 |  |
| Case=FillWithPattern | GDI+ | 876 us | 23.6 us | 28 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 2.7 ms | 3.2 us | 192 B | 3.13 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 20.8 ms | 32.0 us | 56 B | 0.57 |  |
| - | GDI+ | 36.2 ms | 255 us | 56 B | 1.00 |  |
| - | SkiaSharp | 47.2 ms | 792 us | 88 B | 1.30 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 4.3 ms | 19.1 us | 127.8 KB | 0.36 | worst frame 6.08 ms, p99 6.08 ms, over 80 frames |
| Case=AnimationTick | GDI+ | 11.8 ms | 39.5 us | 8.8 KB | 1.00 | worst frame 14.59 ms, p99 13.56 ms, over 105 frames |
| Case=AnimationTick | SkiaSharp | 5.8 ms | 29.0 us | 17.1 KB | 0.49 | worst frame 9.12 ms, p99 6.70 ms, over 215 frames |
| Case=DataGrid | SDM new | 6.7 ms | 18.2 us | 315.1 KB | 0.55 |  |
| Case=DataGrid | GDI+ | 12.3 ms | 40.6 us | 51.9 KB | 1.00 |  |
| Case=DataGrid | SkiaSharp | 4.1 ms | 9.8 us | 81.3 KB | 0.33 |  |
| Case=DirtyRegion | SDM new | 292 us | 395 ns | 22.5 KB | 0.54 |  |
| Case=DirtyRegion | GDI+ | 536 us | 5.2 us | 1.5 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 233 us | 1.1 us | 2.8 KB | 0.43 |  |
| Case=Effects | SDM new | 7.4 ms | 27.2 us | 141.7 KB | 0.18 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | GDI+ | 41.3 ms | 36.5 us | 9.5 KB | 1.00 | different implementations: GDI+ has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 9.5 ms | 50.5 us | 17.0 KB | 0.23 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 9.9 ms | 173 us | 177.3 KB | 0.16 |  |
| Case=OpacityLayers | GDI+ | 60.4 ms | 373 us | 10.2 KB | 1.00 |  |
| Case=OpacityLayers | SkiaSharp | 16.8 ms | 186 us | 5.6 KB | 0.28 |  |
| Case=WindowFrame-1080p | SDM new | 4.3 ms | 49.2 us | 126.3 KB | 0.37 |  |
| Case=WindowFrame-1080p | GDI+ | 11.7 ms | 8.0 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 5.5 ms | 13.7 us | 17.1 KB | 0.47 |  |
| Case=WindowFrame-4K | SDM new | 9.6 ms | 18.6 us | 126.4 KB | 0.27 |  |
| Case=WindowFrame-4K | GDI+ | 35.0 ms | 47.5 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 17.9 ms | 75.0 us | 17.1 KB | 0.51 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 4.9 ms | 46.4 us | 130.6 KB | 0.28 |  |
| Case=WindowFrameZoom-1.25 | GDI+ | 17.4 ms | 39.2 us | 8.9 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 9.2 ms | 44.3 us | 17.1 KB | 0.53 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 6.0 ms | 9.9 us | 130.6 KB | 0.25 |  |
| Case=WindowFrameZoom-1.5 | GDI+ | 24.0 ms | 28.6 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 12.6 ms | 82.7 us | 17.1 KB | 0.52 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 11.0 ms | 26.8 us | 68.7 KB | 0.27 |  |
| Case=WindowFrameZoom-2.0 | GDI+ | 40.6 ms | 75.6 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 20.8 ms | 57.2 us | 17.1 KB | 0.51 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 111 us | 4.1 us | 288 B | 0.01 |  |
| Case=Crop | GDI+ | 10.3 ms | 17.9 us | 40 B | 1.00 |  |
| Case=Crop | SkiaSharp | 773 us | 3.7 us | 184 B | 0.07 |  |
| Case=Crop | Magick | 6.8 ms | 6.9 us | 2.2 KB | 0.66 |  |
| Case=Crop | NetVips | 958 us | 16.6 us | 2.1 KB | 0.09 |  |
| Case=Resize | SDM new | 7.4 ms | 16.3 us | 130.7 KB | 0.19 |  |
| Case=Resize | GDI+ | 39.5 ms | 74.3 us | 120 B | 1.00 |  |
| Case=Resize | SkiaSharp | 5.3 ms | 18.0 us | 194 B | 0.13 |  |
| Case=Resize | Magick | 57.8 ms | 108 us | 1.9 KB | 1.46 |  |
| Case=Resize | NetVips | 7.4 ms | 67.9 us | 2.1 KB | 0.19 |  |
| Case=Rotate | SDM new | 26.8 ms | 66.0 us | 1.5 KB | 0.17 |  |
| Case=Rotate | GDI+ | 161 ms | 230 us | 720 B | 1.00 |  |
| Case=Rotate | SkiaSharp | 37.0 ms | 35.5 us | 272 B | 0.23 |  |
| Case=Rotate | Magick | 1.08 s | 3.1 ms | 2.6 KB | 6.70 |  |
| Case=Rotate | NetVips | 80.1 ms | 492 us | 2.4 KB | 0.50 |  |
| Case=Skew | SDM new | 25.4 ms | 83.0 us | 1.5 KB | 0.18 |  |
| Case=Skew | GDI+ | 140 ms | 922 us | 744 B | 1.00 |  |
| Case=Skew | SkiaSharp | 32.3 ms | 24.0 us | 272 B | 0.23 |  |
| Case=Skew | Magick | 842 ms | 2.9 ms | 1.7 KB | 6.00 |  |
| Case=Skew | NetVips | 72.0 ms | 416 us | 1.9 KB | 0.51 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 24.1 ms | 204 us | 376 B |  |  |
| - | Magick | 2.04 s | 6.7 ms | 2.6 KB |  |  |
| - | NetVips | 15.2 ms | 173 us | 1.6 KB |  |  |

## DetectEdges

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | Magick | 223 ms | 1.4 ms | 1.7 KB |  |  |
| - | NetVips | 16.7 ms | 215 us | 975 B |  |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 7.3 ms | 50.8 us | 315.2 KB | 0.57 |  |
| Workers=1, Workload=DataGrid | GDI+ | 12.9 ms | 144 us | 51.9 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 4.3 ms | 54.0 us | 81.3 KB | 0.34 |  |
| Workers=1, Workload=DrawScene | SDM new | 6.3 ms | 18.9 us | 51 B | 0.61 |  |
| Workers=1, Workload=DrawScene | GDI+ | 10.4 ms | 16.7 us | 45 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 8.3 ms | 14.1 us | 8.3 KB | 0.80 |  |
| Workers=1, Workload=Effects | SDM new | 8.3 ms | 61.8 us | 141.6 KB | 0.20 |  |
| Workers=1, Workload=Effects | GDI+ | 42.6 ms | 141 us | 9.5 KB | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 10.0 ms | 34.8 us | 17.1 KB | 0.23 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 41.4 ms | 190 us | 371.2 KB | 0.34 |  |
| Workers=1, Workload=LoadResizeSave | GDI+ | 121 ms | 86.8 us | 352 B | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 72.4 ms | 132 us | 2.6 KB | 0.60 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 10.3 ms | 44.6 us | 177.5 KB | 0.17 |  |
| Workers=1, Workload=OpacityLayers | GDI+ | 60.6 ms | 219 us | 10.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 16.9 ms | 182 us | 5.6 KB | 0.28 |  |
| Workers=1, Workload=WindowFrame | SDM new | 4.5 ms | 8.5 us | 126.3 KB | 0.38 |  |
| Workers=1, Workload=WindowFrame | GDI+ | 11.9 ms | 19.5 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 5.7 ms | 57.5 us | 17.1 KB | 0.48 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 10.8 ms | 89.9 us | 126.4 KB | 0.30 |  |
| Workers=1, Workload=WindowFrame4K | GDI+ | 36.5 ms | 510 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 18.9 ms | 240 us | 17.1 KB | 0.52 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 12.4 ms | 209 us | 68.9 KB | 0.30 |  |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 41.4 ms | 120 us | 9.0 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 21.1 ms | 59.1 us | 17.2 KB | 0.51 |  |
| Workers=16, Workload=DataGrid | SDM new | 54.5 ms | 963 us | 4.9 MB | 0.16 |  |
| Workers=16, Workload=DataGrid | GDI+ | 334 ms | 4.5 ms | 830.9 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 412 ms | 1.0 ms | 1.3 MB | 1.23 |  |
| Workers=16, Workload=Effects | SDM new | 74.4 ms | 423 us | 2.1 MB | 0.18 |  |
| Workers=16, Workload=Effects | GDI+ | 421 ms | 4.8 ms | 148.4 KB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 148 ms | 1.5 ms | 275.1 KB | 0.35 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 77.3 ms | 1.3 ms | 2.8 MB | 0.08 |  |
| Workers=16, Workload=OpacityLayers | GDI+ | 971 ms | 1.3 ms | 163.5 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 135 ms | 1.6 ms | 90.0 KB | 0.14 |  |
| Workers=16, Workload=WindowFrame | SDM new | 39.6 ms | 213 us | 2.0 MB | 0.16 |  |
| Workers=16, Workload=WindowFrame | GDI+ | 254 ms | 3.2 ms | 139.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 121 ms | 1.9 ms | 273.8 KB | 0.47 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 94.8 ms | 504 us | 2.0 MB | 0.15 |  |
| Workers=16, Workload=WindowFrame4K | GDI+ | 628 ms | 3.0 ms | 138.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 233 ms | 1.9 ms | 274.7 KB | 0.37 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 109 ms | 814 us | 1.1 MB | 0.15 |  |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 723 ms | 1.8 ms | 140.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 239 ms | 3.1 ms | 273.8 KB | 0.33 |  |
| Workers=2, Workload=DataGrid | SDM new | 8.1 ms | 148 us | 630.2 KB | 0.20 |  |
| Workers=2, Workload=DataGrid | GDI+ | 39.9 ms | 125 us | 103.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 6.5 ms | 66.9 us | 162.5 KB | 0.16 |  |
| Workers=2, Workload=DrawScene | SDM new | 8.8 ms | 541 us | 0 B | 0.33 |  |
| Workers=2, Workload=DrawScene | GDI+ | 26.9 ms | 312 us | 0 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 9.1 ms | 290 us | 16.6 KB | 0.34 |  |
| Workers=2, Workload=Effects | SDM new | 12.6 ms | 202 us | 276.0 KB | 0.22 |  |
| Workers=2, Workload=Effects | GDI+ | 56.4 ms | 234 us | 18.5 KB | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 10.9 ms | 203 us | 34.1 KB | 0.19 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 42.9 ms | 536 us | 742.4 KB | 0.21 |  |
| Workers=2, Workload=LoadResizeSave | GDI+ | 206 ms | 1.6 ms | 1.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 73.8 ms | 627 us | 4.3 KB | 0.36 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 12.2 ms | 418 us | 354.7 KB | 0.10 |  |
| Workers=2, Workload=OpacityLayers | GDI+ | 120 ms | 702 us | 20.4 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 17.9 ms | 544 us | 11.3 KB | 0.15 |  |
| Workers=2, Workload=WindowFrame | SDM new | 5.2 ms | 41.8 us | 252.5 KB | 0.17 |  |
| Workers=2, Workload=WindowFrame | GDI+ | 31.0 ms | 382 us | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 6.4 ms | 244 us | 34.2 KB | 0.21 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 12.8 ms | 170 us | 252.7 KB | 0.17 |  |
| Workers=2, Workload=WindowFrame4K | GDI+ | 77.8 ms | 199 us | 17.8 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 21.9 ms | 635 us | 34.2 KB | 0.28 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 15.5 ms | 229 us | 137.6 KB | 0.17 |  |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 90.1 ms | 194 us | 18.0 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 23.5 ms | 294 us | 34.5 KB | 0.26 |  |
| Workers=4, Workload=DataGrid | SDM new | 14.2 ms | 79.4 us | 1.2 MB | 0.18 |  |
| Workers=4, Workload=DataGrid | GDI+ | 79.7 ms | 273 us | 207.5 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 103 ms | 739 us | 325.0 KB | 1.29 |  |
| Workers=4, Workload=DrawScene | SDM new | 10.3 ms | 5.4 us | 0 B | 0.18 |  |
| Workers=4, Workload=DrawScene | GDI+ | 57.0 ms | 627 us | 0 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 14.3 ms | 90.5 us | 33.2 KB | 0.25 |  |
| Workers=4, Workload=Effects | SDM new | 20.5 ms | 227 us | 534.2 KB | 0.19 |  |
| Workers=4, Workload=Effects | GDI+ | 107 ms | 718 us | 37.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 30.6 ms | 331 us | 68.5 KB | 0.29 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 55.5 ms | 49.1 us | 1.4 MB | 0.14 |  |
| Workers=4, Workload=LoadResizeSave | GDI+ | 391 ms | 2.0 ms | 1.4 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 120 ms | 628 us | 9.5 KB | 0.31 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 20.1 ms | 68.8 us | 709.1 KB | 0.08 |  |
| Workers=4, Workload=OpacityLayers | GDI+ | 240 ms | 439 us | 40.9 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 32.9 ms | 303 us | 22.7 KB | 0.14 |  |
| Workers=4, Workload=WindowFrame | SDM new | 9.6 ms | 59.0 us | 505.1 KB | 0.16 |  |
| Workers=4, Workload=WindowFrame | GDI+ | 61.6 ms | 171 us | 35.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 23.8 ms | 108 us | 68.4 KB | 0.39 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 24.0 ms | 212 us | 505.4 KB | 0.15 |  |
| Workers=4, Workload=WindowFrame4K | GDI+ | 155 ms | 216 us | 34.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 51.5 ms | 561 us | 68.4 KB | 0.33 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 27.4 ms | 106 us | 274.7 KB | 0.15 |  |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 180 ms | 614 us | 35.9 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 50.8 ms | 471 us | 68.4 KB | 0.28 |  |
| Workers=8, Workload=DataGrid | SDM new | 27.9 ms | 199 us | 2.5 MB | 0.17 |  |
| Workers=8, Workload=DataGrid | GDI+ | 165 ms | 1.6 ms | 415.0 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 207 ms | 1.7 ms | 650.0 KB | 1.26 |  |
| Workers=8, Workload=Effects | SDM new | 38.3 ms | 206 us | 1.2 MB | 0.18 |  |
| Workers=8, Workload=Effects | GDI+ | 211 ms | 936 us | 75.1 KB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 70.8 ms | 598 us | 136.7 KB | 0.34 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 38.7 ms | 395 us | 1.4 MB | 0.08 |  |
| Workers=8, Workload=OpacityLayers | GDI+ | 481 ms | 2.7 ms | 81.8 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 68.2 ms | 1.0 ms | 45.0 KB | 0.14 |  |
| Workers=8, Workload=WindowFrame | SDM new | 19.9 ms | 163 us | 1010.1 KB | 0.16 |  |
| Workers=8, Workload=WindowFrame | GDI+ | 125 ms | 233 us | 69.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 58.0 ms | 934 us | 137.1 KB | 0.46 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 46.9 ms | 351 us | 1010.6 KB | 0.15 |  |
| Workers=8, Workload=WindowFrame4K | GDI+ | 314 ms | 2.0 ms | 69.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 108 ms | 3.3 ms | 136.9 KB | 0.34 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 52.5 ms | 672 us | 549.9 KB | 0.15 |  |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 360 ms | 2.4 ms | 70.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 108 ms | 4.7 ms | 137.8 KB | 0.30 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 137 | 248 | 282 | 1.81x | 2.06x | 315.2 KB | 315.0 KB | 5.61x |  |
| DataGrid | GDI+ | 77.8 | 50.1 | 50.2 | 0.64x | 0.65x | 51.9 KB | 51.9 KB | 1.00x |  |
| DataGrid | SkiaSharp | 230 | 309 | 38.8 | 1.34x | 0.17x | 81.3 KB | 81.3 KB | 0.77x |  |
| DrawScene | SDM new | 159 | 227 | 387 | 1.43x | 2.43x | 51 B | 0 B | 5.51x |  |
| DrawScene | GDI+ | 96.3 | 74.4 | 70.2 | 0.77x | 0.73x | 45 B | 0 B | 1.00x |  |
| DrawScene | SkiaSharp | 120 | 220 | 279 | 1.83x | 2.32x | 8.3 KB | 8.3 KB | 3.97x |  |
| Effects | SDM new | 120 | 159 | 195 | 1.32x | 1.62x | 141.6 KB | 133.5 KB | 5.23x |  |
| Effects | GDI+ | 23.5 | 35.4 | 37.3 | 1.51x | 1.59x | 9.5 KB | 9.3 KB | 1.00x |  |
| Effects | SkiaSharp | 100 | 183 | 131 | 1.83x | 1.31x | 17.1 KB | 17.1 KB | 3.50x |  |
| LoadResizeSave | SDM new | 24.2 | 46.7 | 72.0 | 1.93x | 2.98x | 371.2 KB | 371.1 KB | 7.04x |  |
| LoadResizeSave | GDI+ | 8.3 | 9.7 | 10.2 | 1.17x | 1.23x | 352 B | 352 B | 1.00x |  |
| LoadResizeSave | SkiaSharp | 13.8 | 27.1 | 33.3 | 1.96x | 2.41x | 2.6 KB | 2.4 KB | 3.26x |  |
| OpacityLayers | SDM new | 96.8 | 165 | 199 | 1.70x | 2.06x | 177.5 KB | 177.3 KB | 11.94x |  |
| OpacityLayers | GDI+ | 16.5 | 16.6 | 16.7 | 1.01x | 1.01x | 10.2 KB | 10.2 KB | 1.00x |  |
| OpacityLayers | SkiaSharp | 59.1 | 111 | 122 | 1.88x | 2.06x | 5.6 KB | 5.7 KB | 7.30x |  |
| WindowFrame | SDM new | 222 | 388 | 417 | 1.75x | 1.88x | 126.3 KB | 126.3 KB | 6.41x |  |
| WindowFrame | GDI+ | 83.8 | 64.5 | 65.0 | 0.77x | 0.78x | 8.7 KB | 8.8 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 174 | 312 | 168 | 1.80x | 0.96x | 17.1 KB | 17.1 KB | 2.58x |  |
| WindowFrame4K | SDM new | 92.3 | 156 | 167 | 1.69x | 1.81x | 126.4 KB | 126.4 KB | 6.45x |  |
| WindowFrame4K | GDI+ | 27.4 | 25.7 | 25.9 | 0.94x | 0.94x | 8.7 KB | 8.7 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 53.0 | 91.3 | 77.7 | 1.72x | 1.47x | 17.1 KB | 17.1 KB | 3.00x |  |
| WindowFrameZoom2 | SDM new | 80.5 | 129 | 146 | 1.61x | 1.81x | 68.9 KB | 68.7 KB | 6.56x |  |
| WindowFrameZoom2 | GDI+ | 24.1 | 22.2 | 22.2 | 0.92x | 0.92x | 9.0 KB | 9.0 KB | 1.00x |  |
| WindowFrameZoom2 | SkiaSharp | 47.4 | 85.1 | 78.7 | 1.80x | 1.66x | 17.2 KB | 17.1 KB | 3.54x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 222 | 388 | 417 | 402 | 404 | 87% | 47% | 23% | 11% |
| WindowFrame | GDI+ | 83.8 | 64.5 | 65.0 | 63.9 | 62.9 | 38% | 19% | 10% | 5% |
| WindowFrame | SkiaSharp | 174 | 312 | 168 | 138 | 132 | 90% | 24% | 10% | 5% |
| WindowFrame4K | SDM new | 92.3 | 156 | 167 | 171 | 169 | 84% | 45% | 23% | 11% |
| WindowFrame4K | GDI+ | 27.4 | 25.7 | 25.9 | 25.5 | 25.5 | 47% | 24% | 12% | 6% |
| WindowFrame4K | SkiaSharp | 53.0 | 91.3 | 77.7 | 74.2 | 68.7 | 86% | 37% | 18% | 8% |
| WindowFrameZoom2 | SDM new | 80.5 | 129 | 146 | 152 | 146 | 80% | 45% | 24% | 11% |
| WindowFrameZoom2 | GDI+ | 24.1 | 22.2 | 22.2 | 22.2 | 22.1 | 46% | 23% | 12% | 6% |
| WindowFrameZoom2 | SkiaSharp | 47.4 | 85.1 | 78.7 | 74.4 | 66.9 | 90% | 42% | 20% | 9% |
| DataGrid | SDM new | 137 | 248 | 282 | 286 | 294 | 90% | 51% | 26% | 13% |
| DataGrid | GDI+ | 77.8 | 50.1 | 50.2 | 48.6 | 47.9 | 32% | 16% | 8% | 4% |
| DataGrid | SkiaSharp | 230 | 309 | 38.8 | 38.7 | 38.9 | 67% | 4% | 2% | 1% |
| OpacityLayers | SDM new | 96.8 | 165 | 199 | 207 | 207 | 85% | 51% | 27% | 13% |
| OpacityLayers | GDI+ | 16.5 | 16.6 | 16.7 | 16.6 | 16.5 | 50% | 25% | 13% | 6% |
| OpacityLayers | SkiaSharp | 59.1 | 111 | 122 | 117 | 118 | 94% | 51% | 25% | 12% |
| Effects | SDM new | 120 | 159 | 195 | 209 | 215 | 66% | 41% | 22% | 11% |
| Effects | GDI+ | 23.5 | 35.4 | 37.3 | 38.0 | 38.0 | 75% | 40% | 20% | 10% |
| Effects | SkiaSharp | 100 | 183 | 131 | 113 | 108 | 91% | 33% | 14% | 7% |
| DrawScene | SDM new | 159 | 227 | 387 |  |  | 71% | 61% |  |  |
| DrawScene | GDI+ | 96.3 | 74.4 | 70.2 |  |  | 39% | 18% |  |  |
| DrawScene | SkiaSharp | 120 | 220 | 279 |  |  | 91% | 58% |  |  |
| LoadResizeSave | SDM new | 24.2 | 46.7 | 72.0 |  |  | 97% | 75% |  |  |
| LoadResizeSave | GDI+ | 8.3 | 9.7 | 10.2 |  |  | 59% | 31% |  |  |
| LoadResizeSave | SkiaSharp | 13.8 | 27.1 | 33.3 |  |  | 98% | 60% |  |  |
