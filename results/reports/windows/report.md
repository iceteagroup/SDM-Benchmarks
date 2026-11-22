# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, GDI+ (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips and MagicScaler are not counted).

```
commit:  ce8017972dfafb4e1fac34b1aec3e46c492c53bc
machine: Intel(R) Xeon(R) Platinum 8370C CPU @ 2.80GHz, 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
gdiplus: 10.0.26100.33648 (WinBuild.160101.0800)
dotnet:  10.0.403
```

## Overview

| Suite | Case | SDM new | GDI+ | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 100 ms (0.12x) | 828 ms | 438 ms (0.53x) | 1.20 s (1.45x) | 232 ms (0.28x) | 398 ms (0.48x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.2 ms (0.98x) | 12.5 ms | 32.2 ms (2.58x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.6 ms (0.76x) | 11.3 ms | 22.6 ms (1.99x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 9.2 ms (0.84x) | 11.0 ms | 24.3 ms (2.21x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 16.3 ms (0.56x) | 28.8 ms | 48.6 ms (1.69x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.9 ms (0.33x) | 27.3 ms | 23.9 ms (0.87x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 11.4 ms (0.42x) | 27.2 ms | 28.1 ms (1.04x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 85.1 ms (0.50x) | 171 ms | 236 ms (1.38x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 54.4 ms (0.37x) | 145 ms | 146 ms (1.00x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 68.6 ms (0.46x) | 150 ms | 178 ms (1.19x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 165 ms (0.88x) | 187 ms | 444 ms (2.37x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 119 ms (0.74x) | 160 ms | 278 ms (1.74x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 132 ms (0.84x) | 158 ms | 342 ms (2.17x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 20.4 ms (1.03x) | 19.8 ms | 53.5 ms (2.70x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 14.0 ms (0.89x) | 15.7 ms | 36.2 ms (2.31x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 16.3 ms (0.95x) | 17.3 ms | 41.4 ms (2.40x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.4 ms (0.92x) | 3.7 ms | 8.4 ms (2.27x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.9 ms (0.63x) | 3.0 ms | 4.6 ms (1.50x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.3 ms (0.66x) | 3.5 ms | 5.3 ms (1.51x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.2 ms (0.55x) | 24.1 ms | 35.4 ms (1.47x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 8.0 ms (0.38x) | 20.9 ms | 21.0 ms (1.00x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 9.8 ms (0.46x) | 21.3 ms | 24.4 ms (1.14x) |  |  |  |
| JpegDecode | - | 209 ms (0.89x) | 234 ms | 339 ms (1.45x) |  |  |  |
| FillPolygon | Case=all-states | 26.4 ms (0.79x) | 33.5 ms | 33.4 ms (1.00x) |  |  |  |
| FillPolygon | Case=mississippi | 460 us (0.60x) | 766 us | 512 us (0.67x) |  |  |  |
| FillPolygon | Case=utah | 452 us (0.47x) | 968 us | 397 us (0.41x) |  |  |  |
| DrawText | Case=Decorated | 566 us (0.24x) | 2.4 ms | 874 us (0.37x) |  |  |  |
| DrawText | Case=Outlined | 17.9 ms (0.34x) | 52.5 ms | 21.8 ms (0.42x) |  |  |  |
| DrawText | Case=Plain | 499 us (0.25x) | 2.0 ms | 680 us (0.34x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 502 us (0.35x) | 1.4 ms | 866 us (0.61x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 7.8 ms (0.73x) | 10.7 ms | 9.9 ms (0.93x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 1.3 ms (0.67x) | 1.9 ms | 2.2 ms (1.13x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 14.4 ms (0.69x) | 20.8 ms | 23.2 ms (1.12x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 3.2 ms (0.37x) | 8.7 ms | 2.9 ms (0.33x) |  |  |  |
| DrawShapes | Case=FillRectangle | 893 us (0.10x) | 9.1 ms | 1.3 ms (0.14x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 287 us (0.26x) | 1.1 ms | 3.2 ms (2.94x) |  |  |  |
| MapRender | - | 26.8 ms (0.69x) | 38.7 ms | 47.0 ms (1.22x) |  |  |  |
| Processing | Case=Crop | 240 us (0.02x) | 12.9 ms | 1.1 ms (0.08x) | 4.7 ms (0.36x) | 1.4 ms (0.11x) |  |
| Processing | Case=Resize | 7.9 ms (0.21x) | 38.6 ms | 5.7 ms (0.15x) | 63.3 ms (1.64x) | 9.3 ms (0.24x) |  |
| Processing | Case=Rotate | 41.6 ms (0.25x) | 169 ms | 42.8 ms (0.25x) | 1.13 s (6.71x) | 78.2 ms (0.46x) |  |
| Processing | Case=Skew | 35.4 ms (0.26x) | 135 ms | 39.7 ms (0.29x) | 846 ms (6.28x) | 61.8 ms (0.46x) |  |
| GaussianBlur | - |  |  | 29.5 ms | 2.36 s | 15.6 ms |  |
| DetectEdges | - |  |  |  | 258 ms | 19.2 ms |  |
| Throughput | Workers=1, Workload=DrawScene | 5.6 ms (0.51x) | 10.9 ms | 8.5 ms (0.78x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 43.3 ms (0.40x) | 109 ms | 70.7 ms (0.65x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 10.2 ms (0.35x) | 29.3 ms | 16.4 ms (0.56x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 65.5 ms (0.31x) | 213 ms | 117 ms (0.55x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 20.4 ms (0.34x) | 59.4 ms | 33.1 ms (0.56x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 127 ms (0.30x) | 419 ms | 232 ms (0.55x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 100 ms | 4.0 ms | 676.0 KB | 0.12 |  |
| - | GDI+ | 828 ms | 4.9 ms | 704 B | 1.00 |  |
| - | SkiaSharp | 438 ms | 4.5 ms | 5.4 KB | 0.53 |  |
| - | SkiaSharp TargetSize | 227 ms | 3.5 ms | 5.4 KB | 0.27 |  |
| - | Magick | 1.20 s | 2.7 ms | 40.2 KB | 1.45 |  |
| - | Magick SizeHint | 245 ms | 5.2 ms | 42.0 KB | 0.30 |  |
| - | NetVips | 232 ms | 3.6 ms | 13.2 KB | 0.28 |  |
| - | NetVips FullDecode | 325 ms | 4.0 ms | 17.6 KB | 0.39 |  |
| - | MagicScaler | 398 ms | 4.7 ms | 7.6 KB | 0.48 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.2 ms | 383 us | 13.0 KB | 0.98 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 12.5 ms | 330 us | 158 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 32.2 ms | 628 us | 656 B | 2.58 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.6 ms | 420 us | 12.9 KB | 0.76 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 11.3 ms | 353 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 22.6 ms | 651 us | 351 B | 1.99 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 9.2 ms | 105 us | 12.9 KB | 0.84 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 11.0 ms | 286 us | 178 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 24.3 ms | 129 us | 344 B | 2.21 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 16.3 ms | 491 us | 13.0 KB | 0.56 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 28.8 ms | 291 us | 292 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 48.6 ms | 1.1 ms | 656 B | 1.69 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 8.9 ms | 30.0 us | 12.9 KB | 0.33 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 27.3 ms | 846 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 23.9 ms | 25.2 us | 344 B | 0.87 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 11.4 ms | 324 us | 13.0 KB | 0.42 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 27.2 ms | 826 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 28.1 ms | 12.5 us | 656 B | 1.04 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 85.1 ms | 2.5 ms | 12.9 KB | 0.50 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 171 ms | 3.9 ms | 760 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 236 ms | 4.9 ms | 344 B | 1.38 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 54.4 ms | 1.1 ms | 13.2 KB | 0.37 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 145 ms | 204 us | 760 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 146 ms | 5.5 ms | 1.6 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 68.6 ms | 2.5 ms | 12.9 KB | 0.46 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 150 ms | 480 us | 760 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 178 ms | 3.7 ms | 344 B | 1.19 |  |
| Image=large.jpg, Quality=100 | SDM new | 165 ms | 853 us | 47.4 KB | 0.88 |  |
| Image=large.jpg, Quality=100 | GDI+ | 187 ms | 5.7 ms | 760 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 444 ms | 4.1 ms | 344 B | 2.37 |  |
| Image=large.jpg, Quality=75 | SDM new | 119 ms | 4.8 ms | 49.0 KB | 0.74 |  |
| Image=large.jpg, Quality=75 | GDI+ | 160 ms | 6.0 ms | 760 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 278 ms | 4.4 ms | 1.6 KB | 1.74 |  |
| Image=large.jpg, Quality=90 | SDM new | 132 ms | 280 us | 49.0 KB | 0.84 |  |
| Image=large.jpg, Quality=90 | GDI+ | 158 ms | 558 us | 760 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 342 ms | 4.9 ms | 1.6 KB | 2.17 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 20.4 ms | 766 us | 47.5 KB | 1.03 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 19.8 ms | 572 us | 214 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 53.5 ms | 1.1 ms | 656 B | 2.70 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 14.0 ms | 566 us | 47.5 KB | 0.89 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 15.7 ms | 75.2 us | 205 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 36.2 ms | 1.2 ms | 344 B | 2.31 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 16.3 ms | 545 us | 47.3 KB | 0.95 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 17.3 ms | 47.8 us | 205 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 41.4 ms | 1.4 ms | 656 B | 2.40 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.4 ms | 94.4 us | 12.9 KB | 0.92 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 3.7 ms | 12.0 us | 149 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 8.4 ms | 145 us | 383 B | 2.27 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.9 ms | 57.1 us | 12.9 KB | 0.63 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 3.0 ms | 116 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.6 ms | 118 us | 370 B | 1.50 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.3 ms | 64.5 us | 12.9 KB | 0.66 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 3.5 ms | 105 us | 149 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.3 ms | 61.1 us | 383 B | 1.51 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.2 ms | 25.9 us | 13.0 KB | 0.55 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 24.1 ms | 749 us | 292 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 35.4 ms | 47.7 us | 656 B | 1.47 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 8.0 ms | 18.0 us | 12.9 KB | 0.38 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 20.9 ms | 59.6 us | 240 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 21.0 ms | 159 us | 522 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 9.8 ms | 271 us | 13.0 KB | 0.46 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 21.3 ms | 133 us | 240 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 24.4 ms | 191 us | 552 B | 1.14 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 209 ms | 6.1 ms | 765.3 KB | 0.89 |  |
| - | GDI+ | 234 ms | 4.4 ms | 1.1 KB | 1.00 |  |
| - | SkiaSharp | 339 ms | 5.9 ms | 2.8 KB | 1.45 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 26.4 ms | 223 us | 0 B | 0.79 |  |
| Case=all-states | GDI+ | 33.5 ms | 747 us | 0 B | 1.00 |  |
| Case=all-states | SkiaSharp | 33.4 ms | 76.4 us | 312 B | 1.00 |  |
| Case=mississippi | SDM new | 460 us | 11.3 us | 4 B | 0.60 |  |
| Case=mississippi | GDI+ | 766 us | 647 ns | 5 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 512 us | 14.5 us | 4 B | 0.67 |  |
| Case=utah | SDM new | 452 us | 13.3 us | 1 B | 0.47 |  |
| Case=utah | GDI+ | 968 us | 42.2 us | 5 B | 1.00 |  |
| Case=utah | SkiaSharp | 397 us | 906 ns | 3 B | 0.41 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 566 us | 20.4 us | 1.2 KB | 0.24 |  |
| Case=Decorated | GDI+ | 2.4 ms | 60.3 us | 0 B | 1.00 |  |
| Case=Decorated | SkiaSharp | 874 us | 39.7 us | 4.1 KB | 0.37 |  |
| Case=Outlined | SDM new | 17.9 ms | 61.4 us | 2.4 MB | 0.34 |  |
| Case=Outlined | GDI+ | 52.5 ms | 711 us | 804 B | 1.00 |  |
| Case=Outlined | SkiaSharp | 21.8 ms | 692 us | 2.4 KB | 0.42 |  |
| Case=Plain | SDM new | 499 us | 16.8 us | 0 B | 0.25 |  |
| Case=Plain | GDI+ | 2.0 ms | 22.8 us | 8 B | 1.00 |  |
| Case=Plain | SkiaSharp | 680 us | 24.3 us | 4.1 KB | 0.34 |  |
| Case=RepeatedGlyphs | SDM new | 502 us | 18.3 us | 4 B | 0.35 |  |
| Case=RepeatedGlyphs | GDI+ | 1.4 ms | 52.6 us | 6 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 866 us | 38.4 us | 4.1 KB | 0.61 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 7.8 ms | 363 us | 241.9 KB | 0.73 |  |
| Case=DrawBeziers | GDI+ | 10.7 ms | 250 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SkiaSharp | 9.9 ms | 93.5 us | 16.5 KB | 0.93 |  |
| Case=DrawPolygon | SDM new | 1.3 ms | 40.3 us | 25.0 KB | 0.67 |  |
| Case=DrawPolygon | GDI+ | 1.9 ms | 50.3 us | 8 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 2.2 ms | 111 us | 7.0 KB | 1.13 |  |
| Case=EllipseStressTest | SDM new | 14.4 ms | 46.7 us | 94 B | 0.69 |  |
| Case=EllipseStressTest | GDI+ | 20.8 ms | 4.6 us | 89 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 23.2 ms | 887 us | 178 B | 1.12 |  |
| Case=FillPathGradientBrush | SDM new | 3.2 ms | 121 us | 6.4 KB | 0.37 |  |
| Case=FillPathGradientBrush | GDI+ | 8.7 ms | 39.7 us | 393 B | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.9 ms | 48.7 us | 842 B | 0.33 |  |
| Case=FillRectangle | SDM new | 893 us | 2.3 us | 0 B | 0.10 |  |
| Case=FillRectangle | GDI+ | 9.1 ms | 16.1 us | 39 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 1.3 ms | 1.5 us | 11 B | 0.14 |  |
| Case=FillWithPattern | SDM new | 287 us | 550 ns | 402 B | 0.26 |  |
| Case=FillWithPattern | GDI+ | 1.1 ms | 36.9 us | 28 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 3.2 ms | 92.6 us | 212 B | 2.94 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 26.8 ms | 977 us | 1.5 MB | 0.69 |  |
| - | GDI+ | 38.7 ms | 1.0 ms | 56 B | 1.00 |  |
| - | SkiaSharp | 47.0 ms | 174 us | 424 B | 1.22 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 240 us | 1.1 us | 296 B | 0.02 |  |
| Case=Crop | GDI+ | 12.9 ms | 356 us | 40 B | 1.00 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 22.1 us | 193 B | 0.08 |  |
| Case=Crop | Magick | 4.7 ms | 11.0 us | 2.2 KB | 0.36 |  |
| Case=Crop | NetVips | 1.4 ms | 13.8 us | 2.1 KB | 0.11 |  |
| Case=Resize | SDM new | 7.9 ms | 302 us | 144.9 KB | 0.21 |  |
| Case=Resize | GDI+ | 38.6 ms | 1.3 ms | 120 B | 1.00 |  |
| Case=Resize | SkiaSharp | 5.7 ms | 17.3 us | 240 B | 0.15 |  |
| Case=Resize | Magick | 63.3 ms | 83.1 us | 2.5 KB | 1.64 |  |
| Case=Resize | NetVips | 9.3 ms | 383 us | 2.1 KB | 0.24 |  |
| Case=Rotate | SDM new | 41.6 ms | 1.8 ms | 34.2 KB | 0.25 |  |
| Case=Rotate | GDI+ | 169 ms | 6.4 ms | 96 B | 1.00 |  |
| Case=Rotate | SkiaSharp | 42.8 ms | 1.3 ms | 272 B | 0.25 |  |
| Case=Rotate | Magick | 1.13 s | 1.6 ms | 3.2 KB | 6.71 |  |
| Case=Rotate | NetVips | 78.2 ms | 3.2 ms | 2.5 KB | 0.46 |  |
| Case=Skew | SDM new | 35.4 ms | 1.7 ms | 34.1 KB | 0.26 |  |
| Case=Skew | GDI+ | 135 ms | 344 us | 120 B | 1.00 |  |
| Case=Skew | SkiaSharp | 39.7 ms | 1.4 ms | 584 B | 0.29 |  |
| Case=Skew | Magick | 846 ms | 7.7 ms | 1.7 KB | 6.28 |  |
| Case=Skew | NetVips | 61.8 ms | 214 us | 1.9 KB | 0.46 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 29.5 ms | 211 us | 688 B |  |  |
| - | Magick | 2.36 s | 863 us | 2.9 KB |  |  |
| - | NetVips | 15.6 ms | 211 us | 1.6 KB |  |  |

## DetectEdges

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | Magick | 258 ms | 7.5 ms | 2.0 KB |  |  |
| - | NetVips | 19.2 ms | 64.5 us | 1.1 KB |  |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 5.6 ms | 84.8 us | 25.0 KB | 0.51 |  |
| Workers=1, Workload=DrawScene | GDI+ | 10.9 ms | 453 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 8.5 ms | 82.3 us | 8.3 KB | 0.78 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 43.3 ms | 1.1 ms | 385.6 KB | 0.40 |  |
| Workers=1, Workload=LoadResizeSave | GDI+ | 109 ms | 223 us | 976 B | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 70.7 ms | 99.4 us | 2.1 KB | 0.65 |  |
| Workers=2, Workload=DrawScene | SDM new | 10.2 ms | 10.4 us | 50.1 KB | 0.35 |  |
| Workers=2, Workload=DrawScene | GDI+ | 29.3 ms | 104 us | 72 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 16.4 ms | 16.4 us | 16.6 KB | 0.56 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 65.5 ms | 922 us | 770.5 KB | 0.31 |  |
| Workers=2, Workload=LoadResizeSave | GDI+ | 213 ms | 5.3 ms | 1.3 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 117 ms | 422 us | 4.1 KB | 0.55 |  |
| Workers=4, Workload=DrawScene | SDM new | 20.4 ms | 42.0 us | 100.1 KB | 0.34 |  |
| Workers=4, Workload=DrawScene | GDI+ | 59.4 ms | 255 us | 312 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 33.1 ms | 93.0 us | 33.4 KB | 0.56 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 127 ms | 978 us | 1.5 MB | 0.30 |  |
| Workers=4, Workload=LoadResizeSave | GDI+ | 419 ms | 5.6 ms | 1.4 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 232 ms | 608 us | 9.4 KB | 0.55 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 178 | 197 | 196 | 1.10x | 1.10x | 25.0 KB | 25.0 KB | 2.92x |  |
| DrawScene | GDI+ | 91.7 | 68.2 | 67.3 | 0.74x | 0.73x | 0 B | 78 B | 1.00x |  |
| DrawScene | SkiaSharp | 117 | 122 | 121 | 1.04x | 1.03x | 8.3 KB | 8.4 KB | 1.80x |  |
| LoadResizeSave | SDM new | 23.1 | 30.5 | 31.6 | 1.32x | 1.37x | 385.6 KB | 385.2 KB | 3.31x |  |
| LoadResizeSave | GDI+ | 9.1 | 9.4 | 9.6 | 1.03x | 1.04x | 976 B | 352 B | 1.00x |  |
| LoadResizeSave | SkiaSharp | 14.1 | 17.1 | 17.3 | 1.21x | 1.22x | 2.1 KB | 2.4 KB | 1.81x |  |
