# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, GDI+ (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   fcc6d96eb6cda5783961776bf88c426993821693
run:      GitHub Actions run 44000573442 (made before the repository moved to iceteagroup)
machine:  AMD EPYC 7763 64-Core Processor                , 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
display:  Microsoft Hyper-V Video (driver 10.0.26100.1150)
direct2d: WARP (BENCH_D2D_DEVICE=warp): Microsoft Basic Render Driver, vendor 0x1414 device 0x008c, driver 10.0.26100.33648, feature level Level_11_1
gdiplus:  10.0.26100.33648 (WinBuild.160101.0800)
d2d1:     10.0.26100.1 (WinBuild.160101.0800)
dotnet:   10.0.403
```

## Overview

| Suite | Case | SDM new | GDI+ | Direct2D | Direct2D Readback | WIC |
|---|---|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 98.9 ms (0.11x) | 892 ms |  |  | 578 ms (0.65x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.9 ms (0.97x) | 13.3 ms |  |  | 6.5 ms (0.49x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.0 ms (0.85x) | 9.4 ms |  |  | 4.7 ms (0.50x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 11.4 ms (1.17x) | 9.8 ms |  |  | 5.3 ms (0.54x) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 22.1 ms (0.71x) | 31.2 ms |  |  | 8.1 ms (0.26x) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 11.9 ms (0.43x) | 27.4 ms |  |  | 5.1 ms (0.18x) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 15.8 ms (0.53x) | 29.7 ms |  |  | 5.7 ms (0.19x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 112 ms (0.74x) | 152 ms |  |  | 45.4 ms (0.30x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 75.3 ms (0.53x) | 143 ms |  |  | 31.0 ms (0.22x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 89.1 ms (0.62x) | 145 ms |  |  | 36.2 ms (0.25x) |
| JpegEncode | Image=large.jpg, Quality=100 | 220 ms (1.21x) | 182 ms |  |  | 86.0 ms (0.47x) |
| JpegEncode | Image=large.jpg, Quality=75 | 141 ms (0.94x) | 150 ms |  |  | 58.3 ms (0.39x) |
| JpegEncode | Image=large.jpg, Quality=90 | 178 ms (1.12x) | 160 ms |  |  | 65.4 ms (0.41x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 26.8 ms (1.36x) | 19.6 ms |  |  | 10.8 ms (0.55x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.5 ms (1.16x) | 15.9 ms |  |  | 7.5 ms (0.47x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 21.9 ms (1.24x) | 17.6 ms |  |  | 8.5 ms (0.48x) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.5 ms (1.13x) | 4.0 ms |  |  | 1.7 ms (0.43x) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.5 ms (0.85x) | 2.9 ms |  |  | 1.0 ms (0.35x) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.1 ms (1.00x) | 3.1 ms |  |  | 1.2 ms (0.40x) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 18.8 ms (0.73x) | 25.8 ms |  |  | 7.3 ms (0.28x) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.3 ms (0.48x) | 23.5 ms |  |  | 4.6 ms (0.20x) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 13.3 ms (0.53x) | 25.4 ms |  |  | 5.2 ms (0.20x) |
| JpegDecode | - | 193 ms (0.91x) | 212 ms |  |  | 207 ms (0.97x) |
| FillPolygon | Case=all-states | 21.6 ms (0.62x) | 34.7 ms | 21.0 ms (0.60x) | 52.3 ms (1.51x) |  |
| FillPolygon | Case=mississippi | 346 us (0.40x) | 869 us | 651 us (0.75x) | 1.3 ms (1.55x) |  |
| FillPolygon | Case=utah | 304 us (0.27x) | 1.1 ms | 523 us (0.46x) | 1.1 ms (0.98x) |  |
| DrawText | Case=Decorated | 542 us (0.24x) | 2.2 ms | 1.4 ms (0.60x) | 1.7 ms (0.74x) |  |
| DrawText | Case=Outlined | 18.0 ms (0.37x) | 48.3 ms | 31.6 ms (0.65x) | 30.1 ms (0.62x) |  |
| DrawText | Case=Plain | 450 us (0.24x) | 1.9 ms | 1.2 ms (0.63x) | 1.6 ms (0.83x) |  |
| DrawText | Case=RepeatedGlyphs | 450 us (0.30x) | 1.5 ms | 711 us (0.48x) | 926 us (0.62x) |  |
| DrawShapes | Case=DrawBeziers | 8.8 ms (0.86x) | 10.3 ms | 9.4 ms (0.92x) | 10.2 ms (0.99x) |  |
| DrawShapes | Case=DrawPolygon | 1.9 ms (1.14x) | 1.7 ms | 1.9 ms (1.14x) | 2.7 ms (1.63x) |  |
| DrawShapes | Case=EllipseStressTest | 14.9 ms (0.65x) | 23.1 ms | 15.9 ms (0.69x) | 16.6 ms (0.72x) |  |
| DrawShapes | Case=FillPathGradientBrush | 2.5 ms (0.22x) | 11.4 ms | n/a | n/a |  |
| DrawShapes | Case=FillRectangle | 640 us (0.05x) | 12.2 ms | 1.4 ms (0.11x) | 1.6 ms (0.13x) |  |
| DrawShapes | Case=FillWithPattern | 257 us (0.23x) | 1.1 ms | 1.3 ms (1.21x) | 1.8 ms (1.61x) |  |
| MapRender | - | 26.4 ms (0.61x) | 43.4 ms | 40.6 ms (0.94x) | 40.0 ms (0.92x) |  |
| Throughput | Workers=1, Workload=DrawScene | 7.1 ms (0.64x) | 11.1 ms | 6.7 ms (0.60x) | 7.9 ms (0.71x) |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 43.4 ms (0.35x) | 123 ms |  |  | 82.0 ms (0.67x) |
| Throughput | Workers=2, Workload=DrawScene | 9.4 ms (0.27x) | 35.1 ms | 15.4 ms (0.44x) | 13.8 ms (0.39x) |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 55.0 ms (0.23x) | 235 ms |  |  | 98.3 ms (0.42x) |
| Throughput | Workers=4, Workload=DrawScene | 18.9 ms (0.24x) | 80.0 ms | 28.2 ms (0.35x) | 27.7 ms (0.35x) |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 108 ms (0.23x) | 461 ms |  |  | 188 ms (0.41x) |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 98.9 ms | 3.5 ms | 676.0 KB | 0.11 |  |
| - | GDI+ | 892 ms | 4.1 ms | 704 B | 1.00 |  |
| - | WIC | 578 ms | 2.8 ms | 10.3 KB | 0.65 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.9 ms | 357 us | 12.9 KB | 0.97 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 13.3 ms | 315 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | WIC | 6.5 ms | 145 us | 5.1 KB | 0.49 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.0 ms | 338 us | 12.9 KB | 0.85 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 9.4 ms | 93.8 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | WIC | 4.7 ms | 123 us | 5.1 KB | 0.50 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 11.4 ms | 782 us | 13.0 KB | 1.17 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 9.8 ms | 8.9 us | 155 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | WIC | 5.3 ms | 161 us | 5.1 KB | 0.54 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 22.1 ms | 31.6 us | 12.9 KB | 0.71 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 31.2 ms | 121 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | WIC | 8.1 ms | 127 us | 5.1 KB | 0.26 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 11.9 ms | 725 us | 12.9 KB | 0.43 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 27.4 ms | 24.9 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | WIC | 5.1 ms | 166 us | 5.1 KB | 0.18 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 15.8 ms | 29.1 us | 13.0 KB | 0.53 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 29.7 ms | 854 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | WIC | 5.7 ms | 165 us | 5.1 KB | 0.19 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 112 ms | 87.5 us | 12.9 KB | 0.74 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 152 ms | 213 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | WIC | 45.4 ms | 1.6 ms | 5.1 KB | 0.30 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 75.3 ms | 50.1 us | 12.9 KB | 0.53 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 143 ms | 957 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | WIC | 31.0 ms | 832 us | 5.1 KB | 0.22 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 89.1 ms | 267 us | 12.9 KB | 0.62 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 145 ms | 495 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | WIC | 36.2 ms | 1.2 ms | 5.1 KB | 0.25 |  |
| Image=large.jpg, Quality=100 | SDM new | 220 ms | 708 us | 47.4 KB | 1.21 |  |
| Image=large.jpg, Quality=100 | GDI+ | 182 ms | 2.9 ms | 136 B | 1.00 |  |
| Image=large.jpg, Quality=100 | WIC | 86.0 ms | 2.3 ms | 5.1 KB | 0.47 |  |
| Image=large.jpg, Quality=75 | SDM new | 141 ms | 286 us | 47.4 KB | 0.94 |  |
| Image=large.jpg, Quality=75 | GDI+ | 150 ms | 576 us | 136 B | 1.00 |  |
| Image=large.jpg, Quality=75 | WIC | 58.3 ms | 1.1 ms | 5.1 KB | 0.39 |  |
| Image=large.jpg, Quality=90 | SDM new | 178 ms | 714 us | 47.4 KB | 1.12 |  |
| Image=large.jpg, Quality=90 | GDI+ | 160 ms | 489 us | 760 B | 1.00 |  |
| Image=large.jpg, Quality=90 | WIC | 65.4 ms | 237 us | 5.4 KB | 0.41 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 26.8 ms | 40.1 us | 47.3 KB | 1.36 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 19.6 ms | 204 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | WIC | 10.8 ms | 300 us | 5.1 KB | 0.55 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.5 ms | 41.4 us | 47.3 KB | 1.16 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 15.9 ms | 434 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | WIC | 7.5 ms | 160 us | 5.1 KB | 0.47 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 21.9 ms | 30.3 us | 47.3 KB | 1.24 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 17.6 ms | 44.2 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | WIC | 8.5 ms | 163 us | 5.1 KB | 0.48 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.5 ms | 3.2 us | 12.9 KB | 1.13 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 4.0 ms | 81.7 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | WIC | 1.7 ms | 46.4 us | 5.1 KB | 0.43 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.5 ms | 11.4 us | 12.9 KB | 0.85 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 2.9 ms | 56.6 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | WIC | 1.0 ms | 3.7 us | 5.1 KB | 0.35 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.1 ms | 9.9 us | 12.9 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 3.1 ms | 67.4 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | WIC | 1.2 ms | 39.3 us | 5.1 KB | 0.40 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 18.8 ms | 28.8 us | 12.9 KB | 0.73 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 25.8 ms | 27.2 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | WIC | 7.3 ms | 149 us | 5.1 KB | 0.28 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.3 ms | 49.2 us | 12.9 KB | 0.48 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 23.5 ms | 80.1 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | WIC | 4.6 ms | 112 us | 5.1 KB | 0.20 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 13.3 ms | 51.7 us | 12.9 KB | 0.53 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 25.4 ms | 579 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | WIC | 5.2 ms | 136 us | 5.1 KB | 0.20 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 193 ms | 4.7 ms | 765.3 KB | 0.91 |  |
| - | GDI+ | 212 ms | 6.9 ms | 1.1 KB | 1.00 |  |
| - | WIC | 207 ms | 6.6 ms | 24.1 KB | 0.97 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 21.6 ms | 172 us | 0 B | 0.62 |  |
| Case=all-states | GDI+ | 34.7 ms | 705 us | 0 B | 1.00 |  |
| Case=all-states | Direct2D | 21.0 ms | 103 us | 0 B | 0.60 | device: WARP (Microsoft Basic Render Driver) |
| Case=all-states | Direct2D Readback | 52.3 ms | 1.9 ms | 72 B | 1.51 | device: WARP (Microsoft Basic Render Driver) |
| Case=mississippi | SDM new | 346 us | 10.3 us | 1 B | 0.40 |  |
| Case=mississippi | GDI+ | 869 us | 2.4 us | 2 B | 1.00 |  |
| Case=mississippi | Direct2D | 651 us | 9.4 us | 0 B | 0.75 | device: WARP (Microsoft Basic Render Driver) |
| Case=mississippi | Direct2D Readback | 1.3 ms | 72.4 us | 0 B | 1.55 | device: WARP (Microsoft Basic Render Driver) |
| Case=utah | SDM new | 304 us | 732 ns | 0 B | 0.27 |  |
| Case=utah | GDI+ | 1.1 ms | 28.4 us | 0 B | 1.00 |  |
| Case=utah | Direct2D | 523 us | 5.7 us | 0 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Case=utah | Direct2D Readback | 1.1 ms | 2.7 us | 3 B | 0.98 | device: WARP (Microsoft Basic Render Driver) |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 542 us | 36.0 us | 1.2 KB | 0.24 |  |
| Case=Decorated | GDI+ | 2.2 ms | 55.6 us | 0 B | 1.00 |  |
| Case=Decorated | Direct2D | 1.4 ms | 623 ns | 624 B | 0.60 | device: WARP (Microsoft Basic Render Driver) |
| Case=Decorated | Direct2D Readback | 1.7 ms | 10.8 us | 624 B | 0.74 | device: WARP (Microsoft Basic Render Driver) |
| Case=Outlined | SDM new | 18.0 ms | 20.1 us | 2.4 MB | 0.37 |  |
| Case=Outlined | GDI+ | 48.3 ms | 240 us | 720 B | 1.00 |  |
| Case=Outlined | Direct2D | 31.6 ms | 246 us | 61.9 KB | 0.65 | device: WARP (Microsoft Basic Render Driver) |
| Case=Outlined | Direct2D Readback | 30.1 ms | 503 us | 61.8 KB | 0.62 | device: WARP (Microsoft Basic Render Driver) |
| Case=Plain | SDM new | 450 us | 16.4 us | 0 B | 0.24 |  |
| Case=Plain | GDI+ | 1.9 ms | 2.5 us | 0 B | 1.00 |  |
| Case=Plain | Direct2D | 1.2 ms | 1.9 us | 0 B | 0.63 | device: WARP (Microsoft Basic Render Driver) |
| Case=Plain | Direct2D Readback | 1.6 ms | 38.1 us | 0 B | 0.83 | device: WARP (Microsoft Basic Render Driver) |
| Case=RepeatedGlyphs | SDM new | 450 us | 13.7 us | 0 B | 0.30 |  |
| Case=RepeatedGlyphs | GDI+ | 1.5 ms | 48.4 us | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | Direct2D | 711 us | 47.1 us | 1 B | 0.48 | device: WARP (Microsoft Basic Render Driver) |
| Case=RepeatedGlyphs | Direct2D Readback | 926 us | 17.5 us | 0 B | 0.62 | device: WARP (Microsoft Basic Render Driver) |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 8.8 ms | 244 us | 241.9 KB | 0.86 |  |
| Case=DrawBeziers | GDI+ | 10.3 ms | 212 us | 0 B | 1.00 |  |
| Case=DrawBeziers | Direct2D | 9.4 ms | 11.7 us | 5.5 KB | 0.92 | device: WARP (Microsoft Basic Render Driver) |
| Case=DrawBeziers | Direct2D Readback | 10.2 ms | 578 us | 5.5 KB | 0.99 | device: WARP (Microsoft Basic Render Driver) |
| Case=DrawPolygon | SDM new | 1.9 ms | 37.8 us | 25.0 KB | 1.14 |  |
| Case=DrawPolygon | GDI+ | 1.7 ms | 17.3 us | 3 B | 1.00 |  |
| Case=DrawPolygon | Direct2D | 1.9 ms | 10.7 us | 4.1 KB | 1.14 | device: WARP (Microsoft Basic Render Driver) |
| Case=DrawPolygon | Direct2D Readback | 2.7 ms | 146 us | 4.1 KB | 1.63 | device: WARP (Microsoft Basic Render Driver) |
| Case=EllipseStressTest | SDM new | 14.9 ms | 462 us | 0 B | 0.65 |  |
| Case=EllipseStressTest | GDI+ | 23.1 ms | 139 us | 0 B | 1.00 |  |
| Case=EllipseStressTest | Direct2D | 15.9 ms | 19.7 us | 0 B | 0.69 | device: WARP (Microsoft Basic Render Driver) |
| Case=EllipseStressTest | Direct2D Readback | 16.6 ms | 41.8 us | 69 B | 0.72 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillPathGradientBrush | SDM new | 2.5 ms | 112 us | 6.3 KB | 0.22 |  |
| Case=FillPathGradientBrush | GDI+ | 11.4 ms | 369 us | 376 B | 1.00 |  |
| Case=FillPathGradientBrush | Direct2D | n/a |  |  |  | not applicable: Direct2D has no path gradient brush (only linear and radial gradients); not approximated |
| Case=FillPathGradientBrush | Direct2D Readback | n/a |  |  |  | not applicable: Direct2D has no path gradient brush (only linear and radial gradients); not approximated |
| Case=FillRectangle | SDM new | 640 us | 16.9 us | 0 B | 0.05 |  |
| Case=FillRectangle | GDI+ | 12.2 ms | 885 us | 0 B | 1.00 |  |
| Case=FillRectangle | Direct2D | 1.4 ms | 44.6 us | 0 B | 0.11 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillRectangle | Direct2D Readback | 1.6 ms | 5.2 us | 0 B | 0.13 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillWithPattern | SDM new | 257 us | 8.5 us | 400 B | 0.23 |  |
| Case=FillWithPattern | GDI+ | 1.1 ms | 34.3 us | 24 B | 1.00 |  |
| Case=FillWithPattern | Direct2D | 1.3 ms | 12.0 us | 24 B | 1.21 | device: WARP (Microsoft Basic Render Driver) |
| Case=FillWithPattern | Direct2D Readback | 1.8 ms | 4.4 us | 24 B | 1.61 | device: WARP (Microsoft Basic Render Driver) |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 26.4 ms | 544 us | 1.5 MB | 0.61 |  |
| - | GDI+ | 43.4 ms | 2.4 ms | 56 B | 1.00 |  |
| - | Direct2D | 40.6 ms | 1.6 ms | 0 B | 0.94 | device: WARP (Microsoft Basic Render Driver) |
| - | Direct2D Readback | 40.0 ms | 1.4 ms | 72 B | 0.92 | device: WARP (Microsoft Basic Render Driver) |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 7.1 ms | 627 us | 25.0 KB | 0.64 |  |
| Workers=1, Workload=DrawScene | GDI+ | 11.1 ms | 90.5 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | Direct2D | 6.7 ms | 27.5 us | 4.1 KB | 0.60 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | Direct2D Readback | 7.9 ms | 646 us | 4.1 KB | 0.71 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=LoadResizeSave | SDM new | 43.4 ms | 1.2 ms | 385.6 KB | 0.35 |  |
| Workers=1, Workload=LoadResizeSave | GDI+ | 123 ms | 828 us | 976 B | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | WIC | 82.0 ms | 1.7 ms | 5.1 KB | 0.67 |  |
| Workers=2, Workload=DrawScene | SDM new | 9.4 ms | 11.0 us | 50.1 KB | 0.27 |  |
| Workers=2, Workload=DrawScene | GDI+ | 35.1 ms | 104 us | 0 B | 1.00 |  |
| Workers=2, Workload=DrawScene | Direct2D | 15.4 ms | 1.8 ms | 8.2 KB | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | Direct2D Readback | 13.8 ms | 71.0 us | 8.2 KB | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=LoadResizeSave | SDM new | 55.0 ms | 46.3 us | 770.4 KB | 0.23 |  |
| Workers=2, Workload=LoadResizeSave | GDI+ | 235 ms | 5.1 ms | 704 B | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | WIC | 98.3 ms | 205 us | 10.3 KB | 0.42 |  |
| Workers=4, Workload=DrawScene | SDM new | 18.9 ms | 66.2 us | 100.1 KB | 0.24 |  |
| Workers=4, Workload=DrawScene | GDI+ | 80.0 ms | 3.7 ms | 144 B | 1.00 |  |
| Workers=4, Workload=DrawScene | Direct2D | 28.2 ms | 464 us | 16.4 KB | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | Direct2D Readback | 27.7 ms | 150 us | 16.6 KB | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=LoadResizeSave | SDM new | 108 ms | 215 us | 1.5 MB | 0.23 |  |
| Workers=4, Workload=LoadResizeSave | GDI+ | 461 ms | 4.8 ms | 1.4 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | WIC | 188 ms | 560 us | 20.5 KB | 0.41 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 141 | 214 | 212 | 1.52x | 1.51x | 25.0 KB | 25.0 KB | 4.24x |  |
| DrawScene | GDI+ | 90.0 | 57.0 | 50.0 | 0.63x | 0.56x | 0 B | 36 B | 1.00x |  |
| DrawScene | Direct2D | 150 | 130 | 142 | 0.87x | 0.94x | 4.1 KB | 4.1 KB | 2.83x | 1w device: WARP (Microsoft Basic Render Driver); 2w device: WARP (Microsoft Basic Render Driver); 4w device: WARP (Microsoft Basic Render Driver) |
| DrawScene | Direct2D Readback | 127 | 145 | 144 | 1.14x | 1.13x | 4.1 KB | 4.1 KB | 2.89x | 1w device: WARP (Microsoft Basic Render Driver); 2w device: WARP (Microsoft Basic Render Driver); 4w device: WARP (Microsoft Basic Render Driver) |
| LoadResizeSave | SDM new | 23.0 | 36.4 | 37.0 | 1.58x | 1.61x | 385.6 KB | 385.8 KB | 4.26x |  |
| LoadResizeSave | GDI+ | 8.1 | 8.5 | 8.7 | 1.05x | 1.07x | 976 B | 352 B | 1.00x |  |
| LoadResizeSave | WIC | 12.2 | 20.3 | 21.3 | 1.67x | 1.74x | 5.1 KB | 5.1 KB | 2.45x |  |
