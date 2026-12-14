# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, GDI+ (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   4ce5f6a0007e90dc82167557f9215df638323dee
run:      GitHub Actions run 44013330286 (made before the repository moved to iceteagroup)
machine:  AMD EPYC 9V45 96-Core Processor                , 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
display:  Microsoft Hyper-V Video (driver 10.0.26100.1150)
direct2d: WARP (BENCH_D2D_DEVICE=warp): Microsoft Basic Render Driver, vendor 0x1414 device 0x008c, driver 10.0.26100.33648, feature level Level_11_1
gdiplus:  10.0.26100.33648 (WinBuild.160101.0800)
d2d1:     10.0.26100.1 (WinBuild.160101.0800)
dotnet:   10.0.403
```

## Overview

| Suite | Case | SDM new | GDI+ | Direct2D | Direct2D Readback | Direct2D (per device) | Direct2D Readback (per device) | Direct2D (shared device) | Direct2D Readback (shared device) | WIC |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 57.4 ms (0.10x) | 563 ms |  |  |  |  |  |  | 383 ms (0.68x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 7.4 ms (1.00x) | 7.4 ms |  |  |  |  |  |  | 4.3 ms (0.58x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 4.5 ms (0.72x) | 6.3 ms |  |  |  |  |  |  | 2.7 ms (0.43x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 5.6 ms (0.84x) | 6.6 ms |  |  |  |  |  |  | 3.3 ms (0.49x) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 10.4 ms (0.58x) | 18.0 ms |  |  |  |  |  |  | 5.3 ms (0.29x) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 5.8 ms (0.36x) | 15.8 ms |  |  |  |  |  |  | 3.2 ms (0.20x) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 7.0 ms (0.44x) | 15.9 ms |  |  |  |  |  |  | 3.6 ms (0.22x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 54.3 ms (0.53x) | 103 ms |  |  |  |  |  |  | 27.4 ms (0.27x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 31.4 ms (0.32x) | 98.7 ms |  |  |  |  |  |  | 19.3 ms (0.20x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 38.8 ms (0.40x) | 96.5 ms |  |  |  |  |  |  | 21.6 ms (0.22x) |
| JpegEncode | Image=large.jpg, Quality=100 | 105 ms (0.92x) | 114 ms |  |  |  |  |  |  | 52.8 ms (0.46x) |
| JpegEncode | Image=large.jpg, Quality=75 | 63.2 ms (0.64x) | 98.3 ms |  |  |  |  |  |  | 36.8 ms (0.37x) |
| JpegEncode | Image=large.jpg, Quality=90 | 77.4 ms (0.79x) | 97.9 ms |  |  |  |  |  |  | 43.0 ms (0.44x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 12.1 ms (0.94x) | 12.8 ms |  |  |  |  |  |  | 7.2 ms (0.56x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 7.3 ms (0.74x) | 9.9 ms |  |  |  |  |  |  | 4.9 ms (0.50x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 9.4 ms (0.83x) | 11.3 ms |  |  |  |  |  |  | 5.6 ms (0.50x) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.2 ms (0.98x) | 2.2 ms |  |  |  |  |  |  | 1.0 ms (0.45x) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.1 ms (0.59x) | 1.8 ms |  |  |  |  |  |  | 628 us (0.34x) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.4 ms (0.75x) | 1.9 ms |  |  |  |  |  |  | 705 us (0.38x) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 9.0 ms (0.61x) | 14.7 ms |  |  |  |  |  |  | 4.4 ms (0.30x) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 4.6 ms (0.34x) | 13.5 ms |  |  |  |  |  |  | 2.7 ms (0.20x) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 5.7 ms (0.44x) | 13.1 ms |  |  |  |  |  |  | 3.2 ms (0.24x) |
| JpegDecode | - | 100 ms (0.74x) | 136 ms |  |  |  |  |  |  | 135 ms (0.99x) |
| FillPolygon | Case=all-states | 12.5 ms (0.62x) | 20.1 ms | 13.9 ms (0.69x) | 31.1 ms (1.55x) |  |  |  |  |  |
| FillPolygon | Case=mississippi | 159 us (0.37x) | 431 us | 312 us (0.72x) | 745 us (1.73x) |  |  |  |  |  |
| FillPolygon | Case=utah | 147 us (0.29x) | 509 us | 282 us (0.55x) | 619 us (1.22x) |  |  |  |  |  |
| DrawText | Case=Decorated | 266 us (0.19x) | 1.4 ms | 689 us (0.48x) | 903 us (0.63x) |  |  |  |  |  |
| DrawText | Case=Outlined | 10.0 ms (0.29x) | 34.3 ms | 24.4 ms (0.71x) | 19.9 ms (0.58x) |  |  |  |  |  |
| DrawText | Case=Plain | 233 us (0.18x) | 1.3 ms | 669 us (0.52x) | 816 us (0.63x) |  |  |  |  |  |
| DrawText | Case=RepeatedGlyphs | 228 us (0.25x) | 924 us | 366 us (0.40x) | 778 us (0.84x) |  |  |  |  |  |
| DrawShapes | Case=DrawBeziers | 3.8 ms (0.65x) | 5.8 ms | 6.0 ms (1.04x) | 6.1 ms (1.05x) |  |  |  |  |  |
| DrawShapes | Case=DrawPolygon | 597 us (0.58x) | 1.0 ms | 1.3 ms (1.24x) | 1.5 ms (1.43x) |  |  |  |  |  |
| DrawShapes | Case=EllipseStressTest | 7.7 ms (0.58x) | 13.1 ms | 9.2 ms (0.70x) | 10.0 ms (0.76x) |  |  |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 1.3 ms (0.22x) | 6.1 ms | n/a | n/a |  |  |  |  |  |
| DrawShapes | Case=FillRectangle | 224 us (0.04x) | 5.3 ms | 758 us (0.14x) | 1.2 ms (0.22x) |  |  |  |  |  |
| DrawShapes | Case=FillWithPattern | 126 us (0.26x) | 485 us | 789 us (1.63x) | 1.1 ms (2.35x) |  |  |  |  |  |
| MapRender | - | 13.2 ms (0.55x) | 24.2 ms | 29.5 ms (1.22x) | 24.4 ms (1.01x) |  |  |  |  |  |
| UiFrame | Case=AnimationTick | 2.6 ms (0.35x) | 7.4 ms | 5.8 ms (0.79x) | 6.0 ms (0.81x) |  |  |  |  |  |
| UiFrame | Case=DataGrid | 4.5 ms (0.56x) | 8.0 ms | 6.3 ms (0.78x) | 7.3 ms (0.91x) |  |  |  |  |  |
| UiFrame | Case=DirtyRegion | 213 us (0.66x) | 320 us | 436 us (1.36x) | 1.6 ms (4.88x) |  |  |  |  |  |
| UiFrame | Case=Effects | 24.2 ms (0.86x) | 27.9 ms | 13.1 ms (0.47x) | 13.8 ms (0.50x) |  |  |  |  |  |
| UiFrame | Case=OpacityLayers | 11.1 ms (0.29x) | 37.7 ms | 15.4 ms (0.41x) | 16.0 ms (0.42x) |  |  |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 2.6 ms (0.35x) | 7.4 ms | 4.2 ms (0.56x) | 4.8 ms (0.64x) |  |  |  |  |  |
| UiFrame | Case=WindowFrame-4K | 5.5 ms (0.25x) | 22.1 ms | 9.4 ms (0.43x) | 11.6 ms (0.52x) |  |  |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 2.6 ms (0.23x) | 11.1 ms | 12.3 ms (1.11x) | 8.2 ms (0.74x) |  |  |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 3.5 ms (0.22x) | 15.5 ms | 13.6 ms (0.87x) | 9.6 ms (0.62x) |  |  |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 6.7 ms (0.26x) | 25.3 ms | 13.9 ms (0.55x) | 14.2 ms (0.56x) |  |  |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 4.5 ms (0.57x) | 7.9 ms |  |  | 5.9 ms (0.75x) | 6.5 ms (0.82x) | 5.9 ms (0.74x) | 11.7 ms (1.47x) |  |
| Throughput | Workers=1, Workload=DrawScene | 3.0 ms (0.45x) | 6.6 ms |  |  | 12.3 ms (1.87x) | 3.8 ms (0.58x) | 12.3 ms (1.87x) | 4.1 ms (0.63x) |  |
| Throughput | Workers=1, Workload=Effects | 24.3 ms (0.88x) | 27.6 ms |  |  | 16.6 ms (0.60x) | 11.6 ms (0.42x) | 15.1 ms (0.54x) | 15.2 ms (0.55x) |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 23.5 ms (0.32x) | 73.4 ms |  |  |  |  |  |  | 44.1 ms (0.60x) |
| Throughput | Workers=1, Workload=OpacityLayers | 10.6 ms (0.28x) | 37.8 ms |  |  | 16.3 ms (0.43x) | 14.0 ms (0.37x) | 13.9 ms (0.37x) | 13.8 ms (0.37x) |  |
| Throughput | Workers=1, Workload=WindowFrame | 2.5 ms (0.33x) | 7.6 ms |  |  | 4.2 ms (0.55x) | 5.3 ms (0.70x) | 4.0 ms (0.52x) | 5.5 ms (0.73x) |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 5.7 ms (0.26x) | 22.4 ms |  |  | 8.7 ms (0.39x) | 12.9 ms (0.57x) | 8.1 ms (0.36x) | 12.7 ms (0.57x) |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 6.3 ms (0.25x) | 25.4 ms |  |  | 9.4 ms (0.37x) | 14.8 ms (0.58x) | 9.9 ms (0.39x) | 14.8 ms (0.58x) |  |
| Throughput | Workers=16, Workload=DataGrid | 70.5 ms (0.32x) | 223 ms |  |  | 100 ms (0.45x) | 118 ms (0.53x) | 79.8 ms (0.36x) | 91.4 ms (0.41x) |  |
| Throughput | Workers=16, Workload=Effects | 351 ms (0.78x) | 447 ms |  |  | 186 ms (0.42x) | 203 ms (0.45x) | 177 ms (0.40x) | 180 ms (0.40x) |  |
| Throughput | Workers=16, Workload=OpacityLayers | 143 ms (0.24x) | 603 ms |  |  | 206 ms (0.34x) | 235 ms (0.39x) | 217 ms (0.36x) | 217 ms (0.36x) |  |
| Throughput | Workers=16, Workload=WindowFrame | 42.1 ms (0.26x) | 160 ms |  |  | 65.9 ms (0.41x) | 82.8 ms (0.52x) | 60.8 ms (0.38x) | 73.3 ms (0.46x) |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 83.8 ms (0.22x) | 379 ms |  |  | 127 ms (0.33x) | 176 ms (0.47x) | 126 ms (0.33x) | 161 ms (0.42x) |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 91.9 ms (0.20x) | 451 ms |  |  | 151 ms (0.34x) | 215 ms (0.48x) | 166 ms (0.37x) | 188 ms (0.42x) |  |
| Throughput | Workers=2, Workload=DataGrid | 8.6 ms (0.31x) | 27.5 ms |  |  | 11.9 ms (0.43x) | 13.9 ms (0.51x) | 11.8 ms (0.43x) | 12.1 ms (0.44x) |  |
| Throughput | Workers=2, Workload=DrawScene | 4.8 ms (0.25x) | 19.0 ms |  |  | 7.5 ms (0.39x) | 8.1 ms (0.43x) | 7.9 ms (0.42x) | 8.1 ms (0.43x) |  |
| Throughput | Workers=2, Workload=Effects | 45.6 ms (0.78x) | 58.3 ms |  |  | 23.8 ms (0.41x) | 26.7 ms (0.46x) | 22.8 ms (0.39x) | 23.5 ms (0.40x) |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 31.7 ms (0.26x) | 124 ms |  |  |  |  |  |  | 60.2 ms (0.49x) |
| Throughput | Workers=2, Workload=OpacityLayers | 18.3 ms (0.25x) | 74.2 ms |  |  | 25.9 ms (0.35x) | 28.9 ms (0.39x) | 26.2 ms (0.35x) | 27.8 ms (0.37x) |  |
| Throughput | Workers=2, Workload=WindowFrame | 5.1 ms (0.25x) | 20.2 ms |  |  | 7.6 ms (0.38x) | 11.3 ms (0.56x) | 7.7 ms (0.38x) | 8.9 ms (0.44x) |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 11.0 ms (0.22x) | 49.7 ms |  |  | 14.5 ms (0.29x) | 25.4 ms (0.51x) | 13.9 ms (0.28x) | 26.7 ms (0.54x) |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 12.3 ms (0.22x) | 56.9 ms |  |  | 21.9 ms (0.39x) | 27.5 ms (0.48x) | 19.3 ms (0.34x) | 29.5 ms (0.52x) |  |
| Throughput | Workers=4, Workload=DataGrid | 17.6 ms (0.31x) | 57.4 ms |  |  | 22.3 ms (0.39x) | 23.8 ms (0.41x) | 19.1 ms (0.33x) | 27.0 ms (0.47x) |  |
| Throughput | Workers=4, Workload=DrawScene | 9.8 ms (0.26x) | 38.4 ms |  |  | 18.6 ms (0.48x) | 17.1 ms (0.45x) | 16.3 ms (0.42x) | 18.1 ms (0.47x) |  |
| Throughput | Workers=4, Workload=Effects | 89.2 ms (0.78x) | 114 ms |  |  | 51.8 ms (0.45x) | 50.1 ms (0.44x) | 46.6 ms (0.41x) | 45.4 ms (0.40x) |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 63.1 ms (0.25x) | 254 ms |  |  |  |  |  |  | 110 ms (0.43x) |
| Throughput | Workers=4, Workload=OpacityLayers | 35.8 ms (0.24x) | 152 ms |  |  | 54.6 ms (0.36x) | 55.5 ms (0.37x) | 59.2 ms (0.39x) | 53.3 ms (0.35x) |  |
| Throughput | Workers=4, Workload=WindowFrame | 10.6 ms (0.26x) | 41.1 ms |  |  | 16.0 ms (0.39x) | 18.5 ms (0.45x) | 15.1 ms (0.37x) | 22.1 ms (0.54x) |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 21.3 ms (0.22x) | 96.8 ms |  |  | 28.9 ms (0.30x) | 45.1 ms (0.47x) | 29.7 ms (0.31x) | 39.4 ms (0.41x) |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 23.6 ms (0.21x) | 112 ms |  |  | 44.1 ms (0.39x) | 49.9 ms (0.45x) | 38.6 ms (0.34x) | 47.3 ms (0.42x) |  |
| Throughput | Workers=8, Workload=DataGrid | 34.0 ms (0.29x) | 119 ms |  |  | 44.7 ms (0.38x) | 53.4 ms (0.45x) | 41.1 ms (0.35x) | 49.2 ms (0.41x) |  |
| Throughput | Workers=8, Workload=Effects | 178 ms (0.77x) | 231 ms |  |  | 94.1 ms (0.41x) | 98.6 ms (0.43x) | 94.9 ms (0.41x) | 91.8 ms (0.40x) |  |
| Throughput | Workers=8, Workload=OpacityLayers | 72.7 ms (0.24x) | 297 ms |  |  | 110 ms (0.37x) | 112 ms (0.38x) | 109 ms (0.37x) | 106 ms (0.36x) |  |
| Throughput | Workers=8, Workload=WindowFrame | 19.8 ms (0.25x) | 79.6 ms |  |  | 32.7 ms (0.41x) | 38.3 ms (0.48x) | 31.6 ms (0.40x) | 40.0 ms (0.50x) |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 45.7 ms (0.24x) | 193 ms |  |  | 61.2 ms (0.32x) | 88.5 ms (0.46x) | 57.9 ms (0.30x) | 78.6 ms (0.41x) |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 45.6 ms (0.21x) | 218 ms |  |  | 84.4 ms (0.39x) | 108 ms (0.50x) | 76.8 ms (0.35x) | 93.5 ms (0.43x) |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 57.4 ms | 1.9 ms | 675.3 KB | 0.10 |  |
| - | GDI+ | 563 ms | 28.1 ms | 704 B | 1.00 |  |
| - | WIC | 383 ms | 3.6 ms | 10.3 KB | 0.68 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 7.4 ms | 72.8 us | 12.9 KB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 7.4 ms | 76.7 us | 145 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | WIC | 4.3 ms | 49.0 us | 5.1 KB | 0.58 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 4.5 ms | 66.8 us | 12.9 KB | 0.72 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 6.3 ms | 165 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | WIC | 2.7 ms | 45.0 us | 5.1 KB | 0.43 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 5.6 ms | 74.8 us | 12.9 KB | 0.84 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 6.6 ms | 79.8 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | WIC | 3.3 ms | 28.6 us | 5.1 KB | 0.49 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 10.4 ms | 28.1 us | 12.9 KB | 0.58 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 18.0 ms | 245 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | WIC | 5.3 ms | 97.9 us | 5.1 KB | 0.29 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 5.8 ms | 123 us | 12.9 KB | 0.36 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 15.8 ms | 190 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | WIC | 3.2 ms | 67.1 us | 5.1 KB | 0.20 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 7.0 ms | 67.6 us | 12.9 KB | 0.44 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 15.9 ms | 70.2 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | WIC | 3.6 ms | 76.3 us | 5.1 KB | 0.22 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 54.3 ms | 898 us | 12.9 KB | 0.53 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 103 ms | 250 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | WIC | 27.4 ms | 90.3 us | 5.1 KB | 0.27 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 31.4 ms | 600 us | 12.9 KB | 0.32 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 98.7 ms | 1.7 ms | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | WIC | 19.3 ms | 464 us | 5.1 KB | 0.20 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 38.8 ms | 283 us | 12.9 KB | 0.40 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 96.5 ms | 134 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | WIC | 21.6 ms | 138 us | 5.1 KB | 0.22 |  |
| Image=large.jpg, Quality=100 | SDM new | 105 ms | 566 us | 48.6 KB | 0.92 |  |
| Image=large.jpg, Quality=100 | GDI+ | 114 ms | 1.9 ms | 136 B | 1.00 |  |
| Image=large.jpg, Quality=100 | WIC | 52.8 ms | 700 us | 5.1 KB | 0.46 |  |
| Image=large.jpg, Quality=75 | SDM new | 63.2 ms | 643 us | 47.4 KB | 0.64 |  |
| Image=large.jpg, Quality=75 | GDI+ | 98.3 ms | 1.5 ms | 136 B | 1.00 |  |
| Image=large.jpg, Quality=75 | WIC | 36.8 ms | 303 us | 5.1 KB | 0.37 |  |
| Image=large.jpg, Quality=90 | SDM new | 77.4 ms | 124 us | 47.3 KB | 0.79 |  |
| Image=large.jpg, Quality=90 | GDI+ | 97.9 ms | 1.7 ms | 136 B | 1.00 |  |
| Image=large.jpg, Quality=90 | WIC | 43.0 ms | 673 us | 5.1 KB | 0.44 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 12.1 ms | 9.1 us | 47.3 KB | 0.94 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 12.8 ms | 202 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | WIC | 7.2 ms | 155 us | 5.1 KB | 0.56 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 7.3 ms | 90.2 us | 47.3 KB | 0.74 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 9.9 ms | 242 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | WIC | 4.9 ms | 74.0 us | 5.1 KB | 0.50 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 9.4 ms | 113 us | 47.3 KB | 0.83 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 11.3 ms | 29.0 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | WIC | 5.6 ms | 18.2 us | 5.1 KB | 0.50 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.2 ms | 19.5 us | 12.9 KB | 0.98 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 2.2 ms | 31.8 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | WIC | 1.0 ms | 7.8 us | 5.1 KB | 0.45 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.1 ms | 21.6 us | 12.9 KB | 0.59 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 1.8 ms | 27.0 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | WIC | 628 us | 13.6 us | 5.1 KB | 0.34 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.4 ms | 15.6 us | 12.9 KB | 0.75 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 1.9 ms | 10.7 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | WIC | 705 us | 13.8 us | 5.1 KB | 0.38 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 9.0 ms | 63.8 us | 12.9 KB | 0.61 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 14.7 ms | 67.5 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | WIC | 4.4 ms | 56.5 us | 5.1 KB | 0.30 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 4.6 ms | 63.3 us | 12.9 KB | 0.34 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 13.5 ms | 285 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | WIC | 2.7 ms | 55.1 us | 5.1 KB | 0.20 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 5.7 ms | 60.1 us | 12.9 KB | 0.44 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 13.1 ms | 121 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | WIC | 3.2 ms | 65.8 us | 5.1 KB | 0.24 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 100 ms | 399 us | 765.3 KB | 0.74 |  |
| - | GDI+ | 136 ms | 1.2 ms | 1.1 KB | 1.00 |  |
| - | WIC | 135 ms | 4.8 ms | 24.1 KB | 0.99 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 12.5 ms | 82.3 us | 0 B | 0.62 |  |
| Case=all-states | GDI+ | 20.1 ms | 226 us | 0 B | 1.00 |  |
| Case=all-states | Direct2D | 13.9 ms | 51.4 us | 0 B | 0.69 | device: WARP (Microsoft Basic Render Driver) |
| Case=all-states | Direct2D Readback | 31.1 ms | 1.2 ms | 0 B | 1.55 | device: WARP (Microsoft Basic Render Driver) |
| Case=mississippi | SDM new | 159 us | 1.8 us | 0 B | 0.37 |  |
| Case=mississippi | GDI+ | 431 us | 4.2 us | 0 B | 1.00 |  |
| Case=mississippi | Direct2D | 312 us | 3.3 us | 0 B | 0.72 | device: WARP (Microsoft Basic Render Driver) |
| Case=mississippi | Direct2D Readback | 745 us | 27.5 us | 0 B | 1.73 | device: WARP (Microsoft Basic Render Driver) |
| Case=utah | SDM new | 147 us | 3.2 us | 0 B | 0.29 |  |
| Case=utah | GDI+ | 509 us | 9.6 us | 0 B | 1.00 |  |
| Case=utah | Direct2D | 282 us | 3.2 us | 0 B | 0.55 | device: WARP (Microsoft Basic Render Driver) |
| Case=utah | Direct2D Readback | 619 us | 1.8 us | 0 B | 1.22 | device: WARP (Microsoft Basic Render Driver) |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 266 us | 7.8 us | 1.2 KB | 0.19 |  |
| Case=Decorated | GDI+ | 1.4 ms | 23.1 us | 0 B | 1.00 |  |
| Case=Decorated | Direct2D | 689 us | 5.2 us | 624 B | 0.48 | device: WARP (Microsoft Basic Render Driver) |
| Case=Decorated | Direct2D Readback | 903 us | 16.0 us | 624 B | 0.63 | device: WARP (Microsoft Basic Render Driver) |
| Case=Outlined | SDM new | 10.0 ms | 22.8 us | 2.3 MB | 0.29 |  |
| Case=Outlined | GDI+ | 34.3 ms | 188 us | 648 B | 1.00 |  |
| Case=Outlined | Direct2D | 24.4 ms | 1.8 ms | 61.8 KB | 0.71 | device: WARP (Microsoft Basic Render Driver) |
| Case=Outlined | Direct2D Readback | 19.9 ms | 387 us | 61.8 KB | 0.58 | device: WARP (Microsoft Basic Render Driver) |
| Case=Plain | SDM new | 233 us | 4.4 us | 0 B | 0.18 |  |
| Case=Plain | GDI+ | 1.3 ms | 14.3 us | 2 B | 1.00 |  |
| Case=Plain | Direct2D | 669 us | 44.5 us | 0 B | 0.52 | device: WARP (Microsoft Basic Render Driver) |
| Case=Plain | Direct2D Readback | 816 us | 11.3 us | 0 B | 0.63 | device: WARP (Microsoft Basic Render Driver) |
| Case=RepeatedGlyphs | SDM new | 228 us | 4.9 us | 0 B | 0.25 |  |
| Case=RepeatedGlyphs | GDI+ | 924 us | 16.6 us | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | Direct2D | 366 us | 16.4 us | 0 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Case=RepeatedGlyphs | Direct2D Readback | 778 us | 89.9 us | 0 B | 0.84 | device: WARP (Microsoft Basic Render Driver) |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 3.8 ms | 24.6 us | 241.9 KB | 0.65 |  |
| Case=DrawBeziers | GDI+ | 5.8 ms | 16.1 us | 0 B | 1.00 |  |
| Case=DrawBeziers | Direct2D | 6.0 ms | 85.7 us | 5.5 KB | 1.04 | device: WARP (Microsoft Basic Render Driver) |
| Case=DrawBeziers | Direct2D Readback | 6.1 ms | 173 us | 5.5 KB | 1.05 | device: WARP (Microsoft Basic Render Driver) |
| Case=DrawPolygon | SDM new | 597 us | 12.3 us | 25.0 KB | 0.58 |  |
| Case=DrawPolygon | GDI+ | 1.0 ms | 6.8 us | 0 B | 1.00 |  |
| Case=DrawPolygon | Direct2D | 1.3 ms | 21.9 us | 4.1 KB | 1.24 | device: WARP (Microsoft Basic Render Driver) |
| Case=DrawPolygon | Direct2D Readback | 1.5 ms | 12.9 us | 4.1 KB | 1.43 | device: WARP (Microsoft Basic Render Driver) |
| Case=EllipseStressTest | SDM new | 7.7 ms | 128 us | 0 B | 0.58 |  |
| Case=EllipseStressTest | GDI+ | 13.1 ms | 38.6 us | 0 B | 1.00 |  |
| Case=EllipseStressTest | Direct2D | 9.2 ms | 34.1 us | 0 B | 0.70 | device: WARP (Microsoft Basic Render Driver) |
| Case=EllipseStressTest | Direct2D Readback | 10.0 ms | 380 us | 0 B | 0.76 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillPathGradientBrush | SDM new | 1.3 ms | 24.0 us | 6.3 KB | 0.22 |  |
| Case=FillPathGradientBrush | GDI+ | 6.1 ms | 91.7 us | 376 B | 1.00 |  |
| Case=FillPathGradientBrush | Direct2D | n/a |  |  |  | not applicable: Direct2D has no path gradient brush (only linear and radial gradients); not approximated |
| Case=FillPathGradientBrush | Direct2D Readback | n/a |  |  |  | not applicable: Direct2D has no path gradient brush (only linear and radial gradients); not approximated |
| Case=FillRectangle | SDM new | 224 us | 802 ns | 0 B | 0.04 |  |
| Case=FillRectangle | GDI+ | 5.3 ms | 34.0 us | 0 B | 1.00 |  |
| Case=FillRectangle | Direct2D | 758 us | 18.0 us | 0 B | 0.14 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillRectangle | Direct2D Readback | 1.2 ms | 57.3 us | 0 B | 0.22 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillWithPattern | SDM new | 126 us | 404 ns | 400 B | 0.26 |  |
| Case=FillWithPattern | GDI+ | 485 us | 10.2 us | 24 B | 1.00 |  |
| Case=FillWithPattern | Direct2D | 789 us | 6.7 us | 24 B | 1.63 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillWithPattern | Direct2D Readback | 1.1 ms | 54.3 us | 24 B | 2.35 | device: WARP (Microsoft Basic Render Driver) |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 13.2 ms | 120 us | 1.5 MB | 0.55 |  |
| - | GDI+ | 24.2 ms | 269 us | 56 B | 1.00 |  |
| - | Direct2D | 29.5 ms | 1.5 ms | 0 B | 1.22 | device: WARP (Microsoft Basic Render Driver) |
| - | Direct2D Readback | 24.4 ms | 340 us | 0 B | 1.01 | device: WARP (Microsoft Basic Render Driver) |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 2.6 ms | 27.7 us | 656.9 KB | 0.35 | worst frame 4.67 ms, p99 4.40 ms, over 289 frames |
| Case=AnimationTick | GDI+ | 7.4 ms | 21.1 us | 8.8 KB | 1.00 | worst frame 12.01 ms, p99 11.72 ms, over 180 frames |
| Case=AnimationTick | Direct2D | 5.8 ms | 699 us | 0 B | 0.79 | worst frame 19.15 ms, p99 16.21 ms, over 366 frames; device: WARP (Microsoft Basic Render Driver) |
| Case=AnimationTick | Direct2D Readback | 6.0 ms | 130 us | 0 B | 0.81 | worst frame 32.30 ms, p99 30.04 ms, over 198 frames; device: WARP (Microsoft Basic Render Driver) |
| Case=DataGrid | SDM new | 4.5 ms | 56.3 us | 1.4 MB | 0.56 |  |
| Case=DataGrid | GDI+ | 8.0 ms | 32.2 us | 51.9 KB | 1.00 |  |
| Case=DataGrid | Direct2D | 6.3 ms | 499 us | 0 B | 0.78 | device: WARP (Microsoft Basic Render Driver) |
| Case=DataGrid | Direct2D Readback | 7.3 ms | 325 us | 0 B | 0.91 | device: WARP (Microsoft Basic Render Driver) |
| Case=DirtyRegion | SDM new | 213 us | 3.5 us | 144.7 KB | 0.66 |  |
| Case=DirtyRegion | GDI+ | 320 us | 5.7 us | 1.5 KB | 1.00 |  |
| Case=DirtyRegion | Direct2D | 436 us | 12.6 us | 0 B | 1.36 | device: WARP (Microsoft Basic Render Driver) |
| Case=DirtyRegion | Direct2D Readback | 1.6 ms | 70.7 us | 3 B | 4.88 | device: WARP (Microsoft Basic Render Driver) |
| Case=Effects | SDM new | 24.2 ms | 303 us | 627.6 KB | 0.86 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | GDI+ | 27.9 ms | 324 us | 9.4 KB | 1.00 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | Direct2D | 13.1 ms | 526 us | 96 B | 0.47 | different implementations: Direct2D built-in Shadow and GaussianBlur effects; device: WARP (Microsoft Basic Render Driver) |
| Case=Effects | Direct2D Readback | 13.8 ms | 609 us | 96 B | 0.50 | different implementations: Direct2D built-in Shadow and GaussianBlur effects; device: WARP (Microsoft Basic Render Driver) |
| Case=OpacityLayers | SDM new | 11.1 ms | 41.0 us | 13.9 MB | 0.29 |  |
| Case=OpacityLayers | GDI+ | 37.7 ms | 38.5 us | 10.2 KB | 1.00 |  |
| Case=OpacityLayers | Direct2D | 15.4 ms | 227 us | 0 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Case=OpacityLayers | Direct2D Readback | 16.0 ms | 624 us | 0 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-1080p | SDM new | 2.6 ms | 48.1 us | 655.1 KB | 0.35 |  |
| Case=WindowFrame-1080p | GDI+ | 7.4 ms | 68.6 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | Direct2D | 4.2 ms | 179 us | 7 B | 0.56 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-1080p | Direct2D Readback | 4.8 ms | 68.2 us | 0 B | 0.64 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-4K | SDM new | 5.5 ms | 51.4 us | 655.1 KB | 0.25 |  |
| Case=WindowFrame-4K | GDI+ | 22.1 ms | 293 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-4K | Direct2D | 9.4 ms | 662 us | 0 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-4K | Direct2D Readback | 11.6 ms | 427 us | 0 B | 0.52 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.25 | SDM new | 2.6 ms | 8.9 us | 656.8 KB | 0.23 |  |
| Case=WindowFrameZoom-1.25 | GDI+ | 11.1 ms | 93.5 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | Direct2D | 12.3 ms | 1.3 ms | 0 B | 1.11 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.25 | Direct2D Readback | 8.2 ms | 43.3 us | 0 B | 0.74 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.5 | SDM new | 3.5 ms | 102 us | 659.6 KB | 0.22 |  |
| Case=WindowFrameZoom-1.5 | GDI+ | 15.5 ms | 293 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | Direct2D | 13.6 ms | 1.0 ms | 0 B | 0.87 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.5 | Direct2D Readback | 9.6 ms | 50.3 us | 0 B | 0.62 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-2.0 | SDM new | 6.7 ms | 108 us | 599.6 KB | 0.26 |  |
| Case=WindowFrameZoom-2.0 | GDI+ | 25.3 ms | 54.5 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | Direct2D | 13.9 ms | 1.2 ms | 0 B | 0.55 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-2.0 | Direct2D Readback | 14.2 ms | 735 us | 52 B | 0.56 | device: WARP (Microsoft Basic Render Driver) |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 4.5 ms | 57.9 us | 1.5 MB | 0.57 |  |
| Workers=1, Workload=DataGrid | GDI+ | 7.9 ms | 23.3 us | 51.9 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | Direct2D (per device) | 5.9 ms | 399 us | 0 B | 0.75 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DataGrid | Direct2D Readback (per device) | 6.5 ms | 107 us | 0 B | 0.82 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DataGrid | Direct2D (shared device) | 5.9 ms | 512 us | 0 B | 0.74 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DataGrid | Direct2D Readback (shared device) | 11.7 ms | 475 us | 24 B | 1.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | SDM new | 3.0 ms | 44.3 us | 25.0 KB | 0.45 |  |
| Workers=1, Workload=DrawScene | GDI+ | 6.6 ms | 80.0 us | 9 B | 1.00 |  |
| Workers=1, Workload=DrawScene | Direct2D (per device) | 12.3 ms | 782 us | 4.1 KB | 1.87 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | Direct2D Readback (per device) | 3.8 ms | 5.0 us | 4.1 KB | 0.58 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | Direct2D (shared device) | 12.3 ms | 632 us | 4.1 KB | 1.87 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | Direct2D Readback (shared device) | 4.1 ms | 4.8 us | 4.1 KB | 0.63 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | SDM new | 24.3 ms | 287 us | 627.6 KB | 0.88 |  |
| Workers=1, Workload=Effects | GDI+ | 27.6 ms | 168 us | 9.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | Direct2D (per device) | 16.6 ms | 488 us | 96 B | 0.60 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | Direct2D Readback (per device) | 11.6 ms | 31.1 us | 96 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | Direct2D (shared device) | 15.1 ms | 195 us | 96 B | 0.54 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | Direct2D Readback (shared device) | 15.2 ms | 347 us | 96 B | 0.55 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=LoadResizeSave | SDM new | 23.5 ms | 276 us | 385.2 KB | 0.32 |  |
| Workers=1, Workload=LoadResizeSave | GDI+ | 73.4 ms | 1.5 ms | 352 B | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | WIC | 44.1 ms | 1.7 ms | 5.3 KB | 0.60 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 10.6 ms | 16.7 us | 13.9 MB | 0.28 |  |
| Workers=1, Workload=OpacityLayers | GDI+ | 37.8 ms | 49.1 us | 10.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | Direct2D (per device) | 16.3 ms | 1.3 ms | 0 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=OpacityLayers | Direct2D Readback (per device) | 14.0 ms | 93.2 us | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=OpacityLayers | Direct2D (shared device) | 13.9 ms | 772 us | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=OpacityLayers | Direct2D Readback (shared device) | 13.8 ms | 25.1 us | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | SDM new | 2.5 ms | 4.2 us | 655.1 KB | 0.33 |  |
| Workers=1, Workload=WindowFrame | GDI+ | 7.6 ms | 60.9 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | Direct2D (per device) | 4.2 ms | 165 us | 0 B | 0.55 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | Direct2D Readback (per device) | 5.3 ms | 40.2 us | 0 B | 0.70 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | Direct2D (shared device) | 4.0 ms | 37.6 us | 0 B | 0.52 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | Direct2D Readback (shared device) | 5.5 ms | 26.3 us | 0 B | 0.73 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | SDM new | 5.7 ms | 112 us | 655.1 KB | 0.26 |  |
| Workers=1, Workload=WindowFrame4K | GDI+ | 22.4 ms | 385 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | Direct2D (per device) | 8.7 ms | 359 us | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | Direct2D Readback (per device) | 12.9 ms | 29.6 us | 0 B | 0.57 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | Direct2D (shared device) | 8.1 ms | 29.6 us | 0 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | Direct2D Readback (shared device) | 12.7 ms | 49.7 us | 0 B | 0.57 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 6.3 ms | 92.2 us | 599.6 KB | 0.25 |  |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 25.4 ms | 152 us | 8.8 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D (per device) | 9.4 ms | 95.3 us | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 14.8 ms | 40.9 us | 62 B | 0.58 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D (shared device) | 9.9 ms | 43.4 us | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 14.8 ms | 79.2 us | 0 B | 0.58 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | SDM new | 70.5 ms | 1.0 ms | 23.1 MB | 0.32 |  |
| Workers=16, Workload=DataGrid | GDI+ | 223 ms | 1.1 ms | 830.0 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | Direct2D (per device) | 100 ms | 8.5 ms | 312 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | Direct2D Readback (per device) | 118 ms | 10.1 ms | 624 B | 0.53 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | Direct2D (shared device) | 79.8 ms | 5.0 ms | 312 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | Direct2D Readback (shared device) | 91.4 ms | 249 us | 312 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | SDM new | 351 ms | 1.2 ms | 9.8 MB | 0.78 |  |
| Workers=16, Workload=Effects | GDI+ | 447 ms | 2.5 ms | 148.4 KB | 1.00 |  |
| Workers=16, Workload=Effects | Direct2D (per device) | 186 ms | 7.8 ms | 1.5 KB | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | Direct2D Readback (per device) | 203 ms | 6.7 ms | 1.5 KB | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | Direct2D (shared device) | 177 ms | 8.8 ms | 1.5 KB | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | Direct2D Readback (shared device) | 180 ms | 898 us | 1.5 KB | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | SDM new | 143 ms | 1.2 ms | 223.0 MB | 0.24 |  |
| Workers=16, Workload=OpacityLayers | GDI+ | 603 ms | 5.6 ms | 163.5 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | Direct2D (per device) | 206 ms | 5.3 ms | 0 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | Direct2D Readback (per device) | 235 ms | 10.4 ms | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | Direct2D (shared device) | 217 ms | 9.9 ms | 0 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | Direct2D Readback (shared device) | 217 ms | 1.2 ms | 0 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | SDM new | 42.1 ms | 165 us | 10.2 MB | 0.26 |  |
| Workers=16, Workload=WindowFrame | GDI+ | 160 ms | 2.2 ms | 138.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | Direct2D (per device) | 65.9 ms | 4.5 ms | 0 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | Direct2D Readback (per device) | 82.8 ms | 4.2 ms | 0 B | 0.52 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | Direct2D (shared device) | 60.8 ms | 2.8 ms | 0 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | Direct2D Readback (shared device) | 73.3 ms | 342 us | 0 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | SDM new | 83.8 ms | 427 us | 10.2 MB | 0.22 |  |
| Workers=16, Workload=WindowFrame4K | GDI+ | 379 ms | 3.5 ms | 138.8 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | Direct2D (per device) | 127 ms | 9.3 ms | 0 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | Direct2D Readback (per device) | 176 ms | 6.9 ms | 624 B | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | Direct2D (shared device) | 126 ms | 6.2 ms | 624 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | Direct2D Readback (shared device) | 161 ms | 357 us | 0 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 91.9 ms | 522 us | 9.4 MB | 0.20 |  |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 451 ms | 2.8 ms | 140.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D (per device) | 151 ms | 18.5 us | 0 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 215 ms | 7.4 ms | 624 B | 0.48 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D (shared device) | 166 ms | 15.7 ms | 624 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 188 ms | 1.7 ms | 0 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | SDM new | 8.6 ms | 72.9 us | 2.9 MB | 0.31 |  |
| Workers=2, Workload=DataGrid | GDI+ | 27.5 ms | 435 us | 103.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | Direct2D (per device) | 11.9 ms | 650 us | 0 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | Direct2D Readback (per device) | 13.9 ms | 46.4 us | 0 B | 0.51 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | Direct2D (shared device) | 11.8 ms | 851 us | 0 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | Direct2D Readback (shared device) | 12.1 ms | 97.5 us | 0 B | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | SDM new | 4.8 ms | 7.6 us | 50.1 KB | 0.25 |  |
| Workers=2, Workload=DrawScene | GDI+ | 19.0 ms | 72.1 us | 0 B | 1.00 |  |
| Workers=2, Workload=DrawScene | Direct2D (per device) | 7.5 ms | 38.4 us | 8.2 KB | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | Direct2D Readback (per device) | 8.1 ms | 57.6 us | 8.2 KB | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | Direct2D (shared device) | 7.9 ms | 223 us | 8.2 KB | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | Direct2D Readback (shared device) | 8.1 ms | 130 us | 8.2 KB | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | SDM new | 45.6 ms | 106 us | 1.2 MB | 0.78 |  |
| Workers=2, Workload=Effects | GDI+ | 58.3 ms | 454 us | 18.5 KB | 1.00 |  |
| Workers=2, Workload=Effects | Direct2D (per device) | 23.8 ms | 445 us | 192 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | Direct2D Readback (per device) | 26.7 ms | 1.1 ms | 192 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | Direct2D (shared device) | 22.8 ms | 249 us | 192 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | Direct2D Readback (shared device) | 23.5 ms | 80.0 us | 192 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=LoadResizeSave | SDM new | 31.7 ms | 22.4 us | 770.4 KB | 0.26 |  |
| Workers=2, Workload=LoadResizeSave | GDI+ | 124 ms | 922 us | 704 B | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | WIC | 60.2 ms | 60.0 us | 10.3 KB | 0.49 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 18.3 ms | 60.0 us | 27.9 MB | 0.25 |  |
| Workers=2, Workload=OpacityLayers | GDI+ | 74.2 ms | 109 us | 20.4 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | Direct2D (per device) | 25.9 ms | 70.3 us | 0 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=OpacityLayers | Direct2D Readback (per device) | 28.9 ms | 213 us | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=OpacityLayers | Direct2D (shared device) | 26.2 ms | 237 us | 104 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=OpacityLayers | Direct2D Readback (shared device) | 27.8 ms | 178 us | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | SDM new | 5.1 ms | 28.5 us | 1.3 MB | 0.25 |  |
| Workers=2, Workload=WindowFrame | GDI+ | 20.2 ms | 311 us | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | Direct2D (per device) | 7.6 ms | 391 us | 0 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | Direct2D Readback (per device) | 11.3 ms | 463 us | 0 B | 0.56 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | Direct2D (shared device) | 7.7 ms | 431 us | 0 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | Direct2D Readback (shared device) | 8.9 ms | 19.1 us | 0 B | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | SDM new | 11.0 ms | 24.4 us | 1.3 MB | 0.22 |  |
| Workers=2, Workload=WindowFrame4K | GDI+ | 49.7 ms | 971 us | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | Direct2D (per device) | 14.5 ms | 57.3 us | 0 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | Direct2D Readback (per device) | 25.4 ms | 905 us | 0 B | 0.51 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | Direct2D (shared device) | 13.9 ms | 36.6 us | 0 B | 0.28 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | Direct2D Readback (shared device) | 26.7 ms | 68.2 us | 0 B | 0.54 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 12.3 ms | 485 us | 1.2 MB | 0.22 |  |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 56.9 ms | 717 us | 17.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D (per device) | 21.9 ms | 977 us | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 27.5 ms | 865 us | 0 B | 0.48 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D (shared device) | 19.3 ms | 398 us | 0 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 29.5 ms | 930 us | 0 B | 0.52 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | SDM new | 17.6 ms | 220 us | 5.8 MB | 0.31 |  |
| Workers=4, Workload=DataGrid | GDI+ | 57.4 ms | 425 us | 207.5 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | Direct2D (per device) | 22.3 ms | 954 us | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | Direct2D Readback (per device) | 23.8 ms | 515 us | 0 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | Direct2D (shared device) | 19.1 ms | 233 us | 0 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | Direct2D Readback (shared device) | 27.0 ms | 1.8 ms | 156 B | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | SDM new | 9.8 ms | 95.2 us | 100.1 KB | 0.26 |  |
| Workers=4, Workload=DrawScene | GDI+ | 38.4 ms | 257 us | 0 B | 1.00 |  |
| Workers=4, Workload=DrawScene | Direct2D (per device) | 18.6 ms | 976 us | 16.5 KB | 0.48 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | Direct2D Readback (per device) | 17.1 ms | 686 us | 16.4 KB | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | Direct2D (shared device) | 16.3 ms | 869 us | 16.5 KB | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | Direct2D Readback (shared device) | 18.1 ms | 359 us | 16.4 KB | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | SDM new | 89.2 ms | 329 us | 2.5 MB | 0.78 |  |
| Workers=4, Workload=Effects | GDI+ | 114 ms | 353 us | 37.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | Direct2D (per device) | 51.8 ms | 2.6 ms | 384 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | Direct2D Readback (per device) | 50.1 ms | 1.6 ms | 384 B | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | Direct2D (shared device) | 46.6 ms | 2.3 ms | 384 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | Direct2D Readback (shared device) | 45.4 ms | 361 us | 540 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=LoadResizeSave | SDM new | 63.1 ms | 93.1 us | 1.5 MB | 0.25 |  |
| Workers=4, Workload=LoadResizeSave | GDI+ | 254 ms | 5.6 ms | 1.4 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | WIC | 110 ms | 1.6 ms | 20.5 KB | 0.43 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 35.8 ms | 216 us | 55.8 MB | 0.24 |  |
| Workers=4, Workload=OpacityLayers | GDI+ | 152 ms | 3.5 ms | 40.9 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | Direct2D (per device) | 54.6 ms | 1.8 ms | 156 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=OpacityLayers | Direct2D Readback (per device) | 55.5 ms | 1.5 ms | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=OpacityLayers | Direct2D (shared device) | 59.2 ms | 3.9 ms | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=OpacityLayers | Direct2D Readback (shared device) | 53.3 ms | 44.7 us | 156 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | SDM new | 10.6 ms | 74.9 us | 2.6 MB | 0.26 |  |
| Workers=4, Workload=WindowFrame | GDI+ | 41.1 ms | 400 us | 34.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | Direct2D (per device) | 16.0 ms | 708 us | 62 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | Direct2D Readback (per device) | 18.5 ms | 167 us | 0 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | Direct2D (shared device) | 15.1 ms | 672 us | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | Direct2D Readback (shared device) | 22.1 ms | 1.6 ms | 89 B | 0.54 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | SDM new | 21.3 ms | 275 us | 2.6 MB | 0.22 |  |
| Workers=4, Workload=WindowFrame4K | GDI+ | 96.8 ms | 335 us | 34.7 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | Direct2D (per device) | 28.9 ms | 388 us | 156 B | 0.30 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | Direct2D Readback (per device) | 45.1 ms | 1.5 ms | 0 B | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | Direct2D (shared device) | 29.7 ms | 320 us | 156 B | 0.31 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | Direct2D Readback (shared device) | 39.4 ms | 107 us | 0 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 23.6 ms | 122 us | 2.3 MB | 0.21 |  |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 112 ms | 460 us | 35.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D (per device) | 44.1 ms | 2.8 ms | 156 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 49.9 ms | 193 us | 312 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D (shared device) | 38.6 ms | 1.2 ms | 156 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 47.3 ms | 135 us | 0 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | SDM new | 34.0 ms | 237 us | 11.6 MB | 0.29 |  |
| Workers=8, Workload=DataGrid | GDI+ | 119 ms | 2.1 ms | 415.0 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | Direct2D (per device) | 44.7 ms | 2.4 ms | 156 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | Direct2D Readback (per device) | 53.4 ms | 2.1 ms | 0 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | Direct2D (shared device) | 41.1 ms | 2.1 ms | 0 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | Direct2D Readback (shared device) | 49.2 ms | 1.2 ms | 0 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | SDM new | 178 ms | 2.1 ms | 4.9 MB | 0.77 |  |
| Workers=8, Workload=Effects | GDI+ | 231 ms | 2.1 ms | 74.2 KB | 1.00 |  |
| Workers=8, Workload=Effects | Direct2D (per device) | 94.1 ms | 3.2 ms | 768 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | Direct2D Readback (per device) | 98.6 ms | 3.5 ms | 768 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | Direct2D (shared device) | 94.9 ms | 5.4 ms | 768 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | Direct2D Readback (shared device) | 91.8 ms | 687 us | 768 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | SDM new | 72.7 ms | 638 us | 111.5 MB | 0.24 |  |
| Workers=8, Workload=OpacityLayers | GDI+ | 297 ms | 4.6 ms | 81.8 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | Direct2D (per device) | 110 ms | 6.4 ms | 0 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | Direct2D Readback (per device) | 112 ms | 5.6 ms | 0 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | Direct2D (shared device) | 109 ms | 10.5 ms | 624 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | Direct2D Readback (shared device) | 106 ms | 466 us | 0 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | SDM new | 19.8 ms | 74.4 us | 5.1 MB | 0.25 |  |
| Workers=8, Workload=WindowFrame | GDI+ | 79.6 ms | 1.5 ms | 69.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | Direct2D (per device) | 32.7 ms | 2.4 ms | 156 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | Direct2D Readback (per device) | 38.3 ms | 1.4 ms | 0 B | 0.48 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | Direct2D (shared device) | 31.6 ms | 2.0 ms | 156 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | Direct2D Readback (shared device) | 40.0 ms | 4.1 ms | 0 B | 0.50 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | SDM new | 45.7 ms | 4.1 ms | 5.1 MB | 0.24 |  |
| Workers=8, Workload=WindowFrame4K | GDI+ | 193 ms | 5.9 ms | 69.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | Direct2D (per device) | 61.2 ms | 2.9 ms | 156 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | Direct2D Readback (per device) | 88.5 ms | 3.2 ms | 312 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | Direct2D (shared device) | 57.9 ms | 736 us | 312 B | 0.30 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | Direct2D Readback (shared device) | 78.6 ms | 841 us | 0 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 45.6 ms | 685 us | 4.7 MB | 0.21 |  |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 218 ms | 4.1 ms | 70.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D (per device) | 84.4 ms | 12.2 ms | 312 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 108 ms | 8.5 ms | 0 B | 0.50 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D (shared device) | 76.8 ms | 4.4 ms | 0 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 93.5 ms | 1.0 ms | 0 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 223 | 233 | 227 | 1.05x | 1.02x | 1.5 MB | 1.4 MB | 3.26x |  |
| DataGrid | GDI+ | 126 | 72.7 | 69.6 | 0.58x | 0.55x | 51.9 KB | 51.9 KB | 1.00x |  |
| DataGrid | Direct2D (per device) | 169 | 168 | 180 | 0.99x | 1.06x | 0 B | 0 B | 2.58x | device: WARP (Microsoft Basic Render Driver) |
| DataGrid | Direct2D Readback (per device) | 154 | 143 | 168 | 0.93x | 1.09x | 0 B | 0 B | 2.41x | device: WARP (Microsoft Basic Render Driver) |
| DataGrid | Direct2D (shared device) | 169 | 170 | 210 | 1.00x | 1.24x | 0 B | 0 B | 3.01x | device: WARP (Microsoft Basic Render Driver) |
| DataGrid | Direct2D Readback (shared device) | 85.7 | 165 | 148 | 1.92x | 1.73x | 24 B | 39 B | 2.13x | device: WARP (Microsoft Basic Render Driver) |
| DrawScene | SDM new | 338 | 421 | 408 | 1.25x | 1.21x | 25.0 KB | 25.0 KB | 3.91x |  |
| DrawScene | GDI+ | 152 | 105 | 104 | 0.69x | 0.68x | 9 B | 0 B | 1.00x |  |
| DrawScene | Direct2D (per device) | 81.5 | 268 | 216 | 3.29x | 2.65x | 4.1 KB | 4.1 KB | 2.07x | device: WARP (Microsoft Basic Render Driver) |
| DrawScene | Direct2D Readback (per device) | 265 | 246 | 233 | 0.93x | 0.88x | 4.1 KB | 4.1 KB | 2.24x | device: WARP (Microsoft Basic Render Driver) |
| DrawScene | Direct2D (shared device) | 81.3 | 252 | 246 | 3.10x | 3.02x | 4.1 KB | 4.1 KB | 2.36x | device: WARP (Microsoft Basic Render Driver) |
| DrawScene | Direct2D Readback (shared device) | 241 | 246 | 221 | 1.02x | 0.91x | 4.1 KB | 4.1 KB | 2.12x | device: WARP (Microsoft Basic Render Driver) |
| Effects | SDM new | 41.1 | 43.9 | 44.8 | 1.07x | 1.09x | 627.6 KB | 627.6 KB | 1.28x |  |
| Effects | GDI+ | 36.2 | 34.3 | 35.1 | 0.95x | 0.97x | 9.3 KB | 9.3 KB | 1.00x |  |
| Effects | Direct2D (per device) | 60.1 | 83.9 | 77.2 | 1.40x | 1.28x | 96 B | 96 B | 2.20x | device: WARP (Microsoft Basic Render Driver) |
| Effects | Direct2D Readback (per device) | 86.2 | 75.0 | 79.9 | 0.87x | 0.93x | 96 B | 96 B | 2.28x | device: WARP (Microsoft Basic Render Driver) |
| Effects | Direct2D (shared device) | 66.4 | 87.8 | 85.8 | 1.32x | 1.29x | 96 B | 96 B | 2.45x | device: WARP (Microsoft Basic Render Driver) |
| Effects | Direct2D Readback (shared device) | 65.7 | 84.9 | 88.1 | 1.29x | 1.34x | 96 B | 135 B | 2.51x | device: WARP (Microsoft Basic Render Driver) |
| LoadResizeSave | SDM new | 42.6 | 63.0 | 63.4 | 1.48x | 1.49x | 385.2 KB | 385.2 KB | 4.02x |  |
| LoadResizeSave | GDI+ | 13.6 | 16.2 | 15.8 | 1.19x | 1.16x | 352 B | 352 B | 1.00x |  |
| LoadResizeSave | WIC | 22.7 | 33.2 | 36.4 | 1.47x | 1.61x | 5.3 KB | 5.1 KB | 2.31x |  |
| OpacityLayers | SDM new | 94.0 | 109 | 112 | 1.16x | 1.19x | 13.9 MB | 13.9 MB | 4.25x |  |
| OpacityLayers | GDI+ | 26.4 | 26.9 | 26.4 | 1.02x | 1.00x | 10.2 KB | 10.2 KB | 1.00x |  |
| OpacityLayers | Direct2D (per device) | 61.2 | 77.2 | 73.3 | 1.26x | 1.20x | 0 B | 39 B | 2.78x | device: WARP (Microsoft Basic Render Driver) |
| OpacityLayers | Direct2D Readback (per device) | 71.6 | 69.3 | 72.0 | 0.97x | 1.01x | 0 B | 0 B | 2.73x | device: WARP (Microsoft Basic Render Driver) |
| OpacityLayers | Direct2D (shared device) | 72.0 | 76.4 | 67.6 | 1.06x | 0.94x | 0 B | 0 B | 2.57x | device: WARP (Microsoft Basic Render Driver) |
| OpacityLayers | Direct2D Readback (shared device) | 72.2 | 71.9 | 75.1 | 1.00x | 1.04x | 0 B | 39 B | 2.85x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | SDM new | 399 | 395 | 377 | 0.99x | 0.94x | 655.1 KB | 655.1 KB | 3.88x |  |
| WindowFrame | GDI+ | 132 | 99.0 | 97.3 | 0.75x | 0.74x | 8.7 KB | 8.7 KB | 1.00x |  |
| WindowFrame | Direct2D (per device) | 239 | 262 | 250 | 1.10x | 1.05x | 0 B | 15 B | 2.57x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | Direct2D Readback (per device) | 188 | 177 | 216 | 0.94x | 1.15x | 0 B | 0 B | 2.22x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | Direct2D (shared device) | 253 | 258 | 265 | 1.02x | 1.05x | 0 B | 0 B | 2.72x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | Direct2D Readback (shared device) | 181 | 225 | 181 | 1.24x | 1.00x | 0 B | 22 B | 1.86x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | SDM new | 174 | 181 | 188 | 1.04x | 1.08x | 655.1 KB | 655.1 KB | 4.54x |  |
| WindowFrame4K | GDI+ | 44.7 | 40.3 | 41.3 | 0.90x | 0.92x | 8.7 KB | 8.7 KB | 1.00x |  |
| WindowFrame4K | Direct2D (per device) | 115 | 137 | 138 | 1.20x | 1.21x | 0 B | 39 B | 3.35x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | Direct2D Readback (per device) | 77.7 | 78.7 | 88.8 | 1.01x | 1.14x | 0 B | 0 B | 2.15x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | Direct2D (shared device) | 123 | 144 | 135 | 1.17x | 1.09x | 0 B | 39 B | 3.26x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | Direct2D Readback (shared device) | 78.8 | 74.8 | 102 | 0.95x | 1.29x | 0 B | 0 B | 2.46x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | SDM new | 159 | 163 | 170 | 1.02x | 1.06x | 599.6 KB | 599.6 KB | 4.75x |  |
| WindowFrameZoom2 | GDI+ | 39.4 | 35.1 | 35.7 | 0.89x | 0.91x | 8.8 KB | 8.8 KB | 1.00x |  |
| WindowFrameZoom2 | Direct2D (per device) | 106 | 91.2 | 90.7 | 0.86x | 0.86x | 0 B | 39 B | 2.54x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | Direct2D Readback (per device) | 67.5 | 72.6 | 80.2 | 1.07x | 1.19x | 62 B | 78 B | 2.24x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | Direct2D (shared device) | 101 | 104 | 104 | 1.03x | 1.03x | 0 B | 39 B | 2.91x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | Direct2D Readback (shared device) | 67.5 | 67.8 | 84.5 | 1.00x | 1.25x | 0 B | 0 B | 2.37x | device: WARP (Microsoft Basic Render Driver) |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 399 | 395 | 377 | 403 | 380 | 49% | 24% | 13% | 6% |
| WindowFrame | GDI+ | 132 | 99.0 | 97.3 | 100 | 100 | 38% | 18% | 10% | 5% |
| WindowFrame | Direct2D (per device) | 239 | 262 | 250 | 245 | 243 | 55% | 26% | 13% | 6% |
| WindowFrame | Direct2D Readback (per device) | 188 | 177 | 216 | 209 | 193 | 47% | 29% | 14% | 6% |
| WindowFrame | Direct2D (shared device) | 253 | 258 | 265 | 253 | 263 | 51% | 26% | 12% | 7% |
| WindowFrame | Direct2D Readback (shared device) | 181 | 225 | 181 | 200 | 218 | 62% | 25% | 14% | 8% |
| WindowFrame4K | SDM new | 174 | 181 | 188 | 175 | 191 | 52% | 27% | 13% | 7% |
| WindowFrame4K | GDI+ | 44.7 | 40.3 | 41.3 | 41.4 | 42.2 | 45% | 23% | 12% | 6% |
| WindowFrame4K | Direct2D (per device) | 115 | 137 | 138 | 131 | 126 | 60% | 30% | 14% | 7% |
| WindowFrame4K | Direct2D Readback (per device) | 77.7 | 78.7 | 88.8 | 90.4 | 90.7 | 51% | 29% | 15% | 7% |
| WindowFrame4K | Direct2D (shared device) | 123 | 144 | 135 | 138 | 127 | 58% | 27% | 14% | 6% |
| WindowFrame4K | Direct2D Readback (shared device) | 78.8 | 74.8 | 102 | 102 | 99.5 | 48% | 32% | 16% | 8% |
| WindowFrameZoom2 | SDM new | 159 | 163 | 170 | 175 | 174 | 51% | 27% | 14% | 7% |
| WindowFrameZoom2 | GDI+ | 39.4 | 35.1 | 35.7 | 36.7 | 35.5 | 45% | 23% | 12% | 6% |
| WindowFrameZoom2 | Direct2D (per device) | 106 | 91.2 | 90.7 | 94.8 | 106 | 43% | 21% | 11% | 6% |
| WindowFrameZoom2 | Direct2D Readback (per device) | 67.5 | 72.6 | 80.2 | 74.0 | 74.5 | 54% | 30% | 14% | 7% |
| WindowFrameZoom2 | Direct2D (shared device) | 101 | 104 | 104 | 104 | 96.6 | 51% | 26% | 13% | 6% |
| WindowFrameZoom2 | Direct2D Readback (shared device) | 67.5 | 67.8 | 84.5 | 85.6 | 85.3 | 50% | 31% | 16% | 8% |
| DataGrid | SDM new | 223 | 233 | 227 | 235 | 227 | 52% | 25% | 13% | 6% |
| DataGrid | GDI+ | 126 | 72.7 | 69.6 | 67.3 | 71.6 | 29% | 14% | 7% | 4% |
| DataGrid | Direct2D (per device) | 169 | 168 | 180 | 179 | 160 | 50% | 27% | 13% | 6% |
| DataGrid | Direct2D Readback (per device) | 154 | 143 | 168 | 150 | 135 | 47% | 27% | 12% | 5% |
| DataGrid | Direct2D (shared device) | 169 | 170 | 210 | 195 | 201 | 50% | 31% | 14% | 7% |
| DataGrid | Direct2D Readback (shared device) | 85.7 | 165 | 148 | 163 | 175 | 96% | 43% | 24% | 13% |
| OpacityLayers | SDM new | 94.0 | 109 | 112 | 110 | 112 | 58% | 30% | 15% | 7% |
| OpacityLayers | GDI+ | 26.4 | 26.9 | 26.4 | 27.0 | 26.5 | 51% | 25% | 13% | 6% |
| OpacityLayers | Direct2D (per device) | 61.2 | 77.2 | 73.3 | 72.6 | 77.6 | 63% | 30% | 15% | 8% |
| OpacityLayers | Direct2D Readback (per device) | 71.6 | 69.3 | 72.0 | 71.5 | 68.1 | 48% | 25% | 12% | 6% |
| OpacityLayers | Direct2D (shared device) | 72.0 | 76.4 | 67.6 | 73.1 | 73.6 | 53% | 23% | 13% | 6% |
| OpacityLayers | Direct2D Readback (shared device) | 72.2 | 71.9 | 75.1 | 75.2 | 73.7 | 50% | 26% | 13% | 6% |
| Effects | SDM new | 41.1 | 43.9 | 44.8 | 44.9 | 45.6 | 53% | 27% | 14% | 7% |
| Effects | GDI+ | 36.2 | 34.3 | 35.1 | 34.6 | 35.8 | 47% | 24% | 12% | 6% |
| Effects | Direct2D (per device) | 60.1 | 83.9 | 77.2 | 85.0 | 85.8 | 70% | 32% | 18% | 9% |
| Effects | Direct2D Readback (per device) | 86.2 | 75.0 | 79.9 | 81.2 | 78.6 | 43% | 23% | 12% | 6% |
| Effects | Direct2D (shared device) | 66.4 | 87.8 | 85.8 | 84.3 | 90.5 | 66% | 32% | 16% | 9% |
| Effects | Direct2D Readback (shared device) | 65.7 | 84.9 | 88.1 | 87.1 | 88.9 | 65% | 33% | 17% | 8% |
| DrawScene | SDM new | 338 | 421 | 408 |  |  | 62% | 30% |  |  |
| DrawScene | GDI+ | 152 | 105 | 104 |  |  | 35% | 17% |  |  |
| DrawScene | Direct2D (per device) | 81.5 | 268 | 216 |  |  | 165% | 66% |  |  |
| DrawScene | Direct2D Readback (per device) | 265 | 246 | 233 |  |  | 47% | 22% |  |  |
| DrawScene | Direct2D (shared device) | 81.3 | 252 | 246 |  |  | 155% | 76% |  |  |
| DrawScene | Direct2D Readback (shared device) | 241 | 246 | 221 |  |  | 51% | 23% |  |  |
| LoadResizeSave | SDM new | 42.6 | 63.0 | 63.4 |  |  | 74% | 37% |  |  |
| LoadResizeSave | GDI+ | 13.6 | 16.2 | 15.8 |  |  | 59% | 29% |  |  |
| LoadResizeSave | WIC | 22.7 | 33.2 | 36.4 |  |  | 73% | 40% |  |  |
