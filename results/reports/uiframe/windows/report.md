# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, GDI+ (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  c7b221a6050b9b9358e6b321d6b0191bf6ddb39b
run:     GitHub Actions run 44017352126 (made before the repository moved to iceteagroup)
machine: INTEL(R) XEON(R) PLATINUM 8573C, 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
gdiplus: 10.0.26100.33648 (WinBuild.160101.0800)
dotnet:  10.0.403
```

## Overview

| Suite | Case | SDM new | GDI+ | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 99.5 ms (0.11x) | 895 ms | 440 ms (0.49x) | 1.09 s (1.22x) | 250 ms (0.28x) | 431 ms (0.48x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.4 ms (0.83x) | 15.0 ms | 33.0 ms (2.21x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.0 ms (0.81x) | 9.9 ms | 29.9 ms (3.02x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 9.1 ms (0.85x) | 10.7 ms | 25.9 ms (2.42x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 21.1 ms (0.75x) | 28.3 ms | 52.0 ms (1.84x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.1 ms (0.39x) | 25.7 ms | 24.5 ms (0.96x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 11.5 ms (0.43x) | 26.6 ms | 29.8 ms (1.12x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 113 ms (0.66x) | 171 ms | 257 ms (1.50x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 68.9 ms (0.44x) | 155 ms | 146 ms (0.94x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 84.4 ms (0.48x) | 177 ms | 182 ms (1.03x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 220 ms (1.03x) | 213 ms | 470 ms (2.21x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 139 ms (0.80x) | 174 ms | 275 ms (1.58x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 173 ms (1.05x) | 164 ms | 350 ms (2.13x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 26.3 ms (1.32x) | 19.9 ms | 56.9 ms (2.87x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 17.0 ms (1.06x) | 16.1 ms | 36.2 ms (2.25x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.1 ms (1.22x) | 16.4 ms | 40.7 ms (2.48x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.7 ms (1.21x) | 3.8 ms | 8.9 ms (2.32x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.4 ms (0.73x) | 3.3 ms | 4.6 ms (1.40x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.0 ms (1.02x) | 3.0 ms | 5.9 ms (1.98x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 18.8 ms (0.87x) | 21.6 ms | 39.2 ms (1.82x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 10.8 ms (0.57x) | 19.1 ms | 22.3 ms (1.17x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 12.6 ms (0.61x) | 20.7 ms | 24.9 ms (1.20x) |  |  |  |
| JpegDecode | - | 259 ms (1.12x) | 230 ms | 335 ms (1.46x) |  |  |  |
| FillPolygon | Case=all-states | 38.5 ms (1.08x) | 35.5 ms | 39.2 ms (1.10x) |  |  |  |
| FillPolygon | Case=mississippi | 454 us (0.52x) | 881 us | 513 us (0.58x) |  |  |  |
| FillPolygon | Case=utah | 438 us (0.39x) | 1.1 ms | 415 us (0.37x) |  |  |  |
| DrawText | Case=Decorated | 532 us (0.22x) | 2.4 ms | 820 us (0.34x) |  |  |  |
| DrawText | Case=Outlined | 18.5 ms (0.32x) | 57.3 ms | 20.2 ms (0.35x) |  |  |  |
| DrawText | Case=Plain | 495 us (0.24x) | 2.1 ms | 625 us (0.30x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 453 us (0.32x) | 1.4 ms | 825 us (0.59x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 9.0 ms (0.86x) | 10.4 ms | 9.5 ms (0.92x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 2.1 ms (1.17x) | 1.8 ms | 1.9 ms (1.04x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 13.8 ms (0.60x) | 22.8 ms | 19.0 ms (0.83x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 2.8 ms (0.28x) | 10.0 ms | 2.9 ms (0.29x) |  |  |  |
| DrawShapes | Case=FillRectangle | 715 us (0.07x) | 9.9 ms | 1.2 ms (0.12x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 256 us (0.22x) | 1.1 ms | 2.9 ms (2.50x) |  |  |  |
| MapRender | - | 27.6 ms (0.66x) | 41.4 ms | 47.2 ms (1.14x) |  |  |  |
| UiFrame | Case=AnimationTick | 6.2 ms (0.45x) | 13.9 ms | 5.9 ms (0.43x) |  |  |  |
| UiFrame | Case=DataGrid | 10.8 ms (0.74x) | 14.7 ms | 4.4 ms (0.30x) |  |  |  |
| UiFrame | Case=DirtyRegion | 379 us (0.69x) | 552 us | 198 us (0.36x) |  |  |  |
| UiFrame | Case=Effects | 41.2 ms (0.86x) | 47.8 ms | 11.6 ms (0.24x) |  |  |  |
| UiFrame | Case=OpacityLayers | 26.6 ms (0.43x) | 61.2 ms | 23.1 ms (0.38x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 5.8 ms (0.43x) | 13.7 ms | 5.9 ms (0.43x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 12.8 ms (0.33x) | 39.0 ms | 18.0 ms (0.46x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.5 ms (0.33x) | 19.8 ms | 9.6 ms (0.49x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.6 ms (0.28x) | 27.4 ms | 12.9 ms (0.47x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 12.9 ms (0.26x) | 49.0 ms | 19.7 ms (0.40x) |  |  |  |
| Processing | Case=Crop | 248 us (0.02x) | 14.8 ms | 1.1 ms (0.07x) | 5.0 ms (0.34x) | 1.4 ms (0.10x) |  |
| Processing | Case=Resize | 7.6 ms (0.15x) | 51.1 ms | 6.2 ms (0.12x) | 59.5 ms (1.16x) | 9.6 ms (0.19x) |  |
| Processing | Case=Rotate | 39.6 ms (0.21x) | 185 ms | 45.6 ms (0.25x) | 1.07 s (5.81x) | 74.1 ms (0.40x) |  |
| Processing | Case=Skew | 31.1 ms (0.19x) | 161 ms | 41.3 ms (0.26x) | 856 ms (5.32x) | 64.6 ms (0.40x) |  |
| GaussianBlur | - |  |  | 35.9 ms | 1.98 s | 17.0 ms |  |
| DetectEdges | - |  |  |  | 231 ms | 22.3 ms |  |
| Throughput | Workers=1, Workload=DataGrid | 12.5 ms (0.67x) | 18.6 ms | 4.7 ms (0.25x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 6.1 ms (0.43x) | 14.4 ms | 7.6 ms (0.53x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 47.0 ms (0.84x) | 56.1 ms | 10.9 ms (0.19x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 42.7 ms (0.36x) | 120 ms | 69.3 ms (0.58x) |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 25.7 ms (0.41x) | 62.3 ms | 21.8 ms (0.35x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 6.4 ms (0.47x) | 13.7 ms | 5.9 ms (0.44x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 13.9 ms (0.34x) | 40.4 ms | 19.3 ms (0.48x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 13.0 ms (0.27x) | 48.6 ms | 20.5 ms (0.42x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 166 ms (0.40x) | 418 ms | 226 ms (0.54x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 613 ms (0.83x) | 738 ms | 182 ms (0.25x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 343 ms (0.33x) | 1.05 s | 248 ms (0.24x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 95.2 ms (0.33x) | 284 ms | 115 ms (0.40x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 219 ms (0.30x) | 739 ms | 317 ms (0.43x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 212 ms (0.24x) | 871 ms | 368 ms (0.42x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 22.7 ms (0.48x) | 47.5 ms | 8.0 ms (0.17x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 10.3 ms (0.33x) | 31.5 ms | 13.4 ms (0.43x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 78.6 ms (0.82x) | 95.8 ms | 18.6 ms (0.19x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 60.5 ms (0.27x) | 220 ms | 109 ms (0.49x) |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 43.9 ms (0.33x) | 131 ms | 30.9 ms (0.24x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 11.3 ms (0.32x) | 35.2 ms | 10.3 ms (0.29x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 27.0 ms (0.30x) | 91.3 ms | 34.4 ms (0.38x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 25.3 ms (0.25x) | 101 ms | 38.5 ms (0.38x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 43.3 ms (0.43x) | 100 ms | 52.3 ms (0.52x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 20.8 ms (0.34x) | 61.5 ms | 27.1 ms (0.44x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 155 ms (0.82x) | 189 ms | 42.8 ms (0.23x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 119 ms (0.28x) | 428 ms | 212 ms (0.49x) |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 85.8 ms (0.34x) | 252 ms | 62.9 ms (0.25x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 23.9 ms (0.35x) | 68.8 ms | 26.0 ms (0.38x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 58.6 ms (0.31x) | 187 ms | 79.9 ms (0.43x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 57.0 ms (0.28x) | 205 ms | 88.3 ms (0.43x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 88.3 ms (0.44x) | 201 ms | 116 ms (0.57x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 309 ms (0.83x) | 373 ms | 89.3 ms (0.24x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 169 ms (0.33x) | 512 ms | 132 ms (0.26x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 48.4 ms (0.35x) | 139 ms | 56.1 ms (0.41x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 112 ms (0.30x) | 368 ms | 161 ms (0.44x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 108 ms (0.26x) | 417 ms | 181 ms (0.43x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 99.5 ms | 4.1 ms | 676.0 KB | 0.11 |  |
| - | GDI+ | 895 ms | 9.1 ms | 704 B | 1.00 |  |
| - | SkiaSharp | 440 ms | 4.5 ms | 4.2 KB | 0.49 |  |
| - | SkiaSharp TargetSize | 239 ms | 4.9 ms | 4.2 KB | 0.27 |  |
| - | Magick | 1.09 s | 2.7 ms | 39.0 KB | 1.22 |  |
| - | Magick SizeHint | 265 ms | 4.3 ms | 40.8 KB | 0.30 |  |
| - | NetVips | 250 ms | 1.6 ms | 13.3 KB | 0.28 |  |
| - | NetVips FullDecode | 343 ms | 3.5 ms | 17.9 KB | 0.38 |  |
| - | MagicScaler | 431 ms | 812 us | 6.4 KB | 0.48 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.4 ms | 289 us | 13.0 KB | 0.83 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 15.0 ms | 329 us | 165 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 33.0 ms | 65.1 us | 344 B | 2.21 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.0 ms | 199 us | 12.9 KB | 0.81 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 9.9 ms | 337 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 29.9 ms | 261 us | 344 B | 3.02 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 9.1 ms | 34.4 us | 12.9 KB | 0.85 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 10.7 ms | 412 us | 136 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 25.9 ms | 551 us | 344 B | 2.42 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 21.1 ms | 522 us | 12.9 KB | 0.75 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 28.3 ms | 31.1 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 52.0 ms | 700 us | 344 B | 1.84 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.1 ms | 433 us | 12.9 KB | 0.39 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 25.7 ms | 695 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 24.5 ms | 67.6 us | 344 B | 0.96 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 11.5 ms | 88.9 us | 12.9 KB | 0.43 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 26.6 ms | 807 us | 136 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 29.8 ms | 405 us | 344 B | 1.12 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 113 ms | 187 us | 12.9 KB | 0.66 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 171 ms | 364 us | 760 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 257 ms | 4.3 ms | 344 B | 1.50 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 68.9 ms | 238 us | 12.9 KB | 0.44 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 155 ms | 234 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 146 ms | 3.4 ms | 344 B | 0.94 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 84.4 ms | 309 us | 12.9 KB | 0.48 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 177 ms | 331 us | 136 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 182 ms | 4.5 ms | 344 B | 1.03 |  |
| Image=large.jpg, Quality=100 | SDM new | 220 ms | 1.1 ms | 47.4 KB | 1.03 |  |
| Image=large.jpg, Quality=100 | GDI+ | 213 ms | 8.9 ms | 760 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 470 ms | 2.8 ms | 344 B | 2.21 |  |
| Image=large.jpg, Quality=75 | SDM new | 139 ms | 1.1 ms | 47.4 KB | 0.80 |  |
| Image=large.jpg, Quality=75 | GDI+ | 174 ms | 10.1 ms | 136 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 275 ms | 2.2 ms | 344 B | 1.58 |  |
| Image=large.jpg, Quality=90 | SDM new | 173 ms | 399 us | 47.4 KB | 1.05 |  |
| Image=large.jpg, Quality=90 | GDI+ | 164 ms | 5.0 ms | 136 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 350 ms | 4.0 ms | 344 B | 2.13 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 26.3 ms | 116 us | 47.3 KB | 1.32 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 19.9 ms | 618 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 56.9 ms | 1.1 ms | 344 B | 2.87 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 17.0 ms | 194 us | 47.3 KB | 1.06 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 16.1 ms | 583 us | 136 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 36.2 ms | 1.1 ms | 344 B | 2.25 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.1 ms | 102 us | 47.3 KB | 1.22 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 16.4 ms | 74.8 us | 240 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 40.7 ms | 79.2 us | 344 B | 2.48 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.7 ms | 27.2 us | 12.9 KB | 1.21 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 3.8 ms | 21.4 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 8.9 ms | 133 us | 344 B | 2.32 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.4 ms | 15.7 us | 12.9 KB | 0.73 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 3.3 ms | 190 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.6 ms | 14.5 us | 344 B | 1.40 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.0 ms | 18.7 us | 12.9 KB | 1.02 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 3.0 ms | 6.4 us | 136 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.9 ms | 142 us | 344 B | 1.98 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 18.8 ms | 127 us | 12.9 KB | 0.87 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 21.6 ms | 103 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 39.2 ms | 796 us | 344 B | 1.82 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 10.8 ms | 120 us | 12.9 KB | 0.57 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 19.1 ms | 255 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 22.3 ms | 766 us | 344 B | 1.17 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 12.6 ms | 34.6 us | 12.9 KB | 0.61 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 20.7 ms | 582 us | 136 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 24.9 ms | 131 us | 344 B | 1.20 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 259 ms | 1.5 ms | 765.3 KB | 1.12 |  |
| - | GDI+ | 230 ms | 3.8 ms | 1.1 KB | 1.00 |  |
| - | SkiaSharp | 335 ms | 3.0 ms | 1.5 KB | 1.46 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 38.5 ms | 142 us | 0 B | 1.08 |  |
| Case=all-states | GDI+ | 35.5 ms | 324 us | 0 B | 1.00 |  |
| Case=all-states | SkiaSharp | 39.2 ms | 673 us | 0 B | 1.10 |  |
| Case=mississippi | SDM new | 454 us | 12.1 us | 0 B | 0.52 |  |
| Case=mississippi | GDI+ | 881 us | 20.4 us | 2 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 513 us | 9.7 us | 0 B | 0.58 |  |
| Case=utah | SDM new | 438 us | 5.0 us | 0 B | 0.39 |  |
| Case=utah | GDI+ | 1.1 ms | 34.9 us | 0 B | 1.00 |  |
| Case=utah | SkiaSharp | 415 us | 2.1 us | 0 B | 0.37 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 532 us | 17.7 us | 1.2 KB | 0.22 |  |
| Case=Decorated | GDI+ | 2.4 ms | 52.6 us | 0 B | 1.00 |  |
| Case=Decorated | SkiaSharp | 820 us | 27.0 us | 4.1 KB | 0.34 |  |
| Case=Outlined | SDM new | 18.5 ms | 73.3 us | 2.4 MB | 0.32 |  |
| Case=Outlined | GDI+ | 57.3 ms | 612 us | 648 B | 1.00 |  |
| Case=Outlined | SkiaSharp | 20.2 ms | 129 us | 2.2 KB | 0.35 |  |
| Case=Plain | SDM new | 495 us | 11.7 us | 4 B | 0.24 |  |
| Case=Plain | GDI+ | 2.1 ms | 34.8 us | 0 B | 1.00 |  |
| Case=Plain | SkiaSharp | 625 us | 20.5 us | 4.1 KB | 0.30 |  |
| Case=RepeatedGlyphs | SDM new | 453 us | 11.9 us | 2 B | 0.32 |  |
| Case=RepeatedGlyphs | GDI+ | 1.4 ms | 32.7 us | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 825 us | 25.6 us | 4.1 KB | 0.59 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 9.0 ms | 206 us | 241.9 KB | 0.86 |  |
| Case=DrawBeziers | GDI+ | 10.4 ms | 122 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SkiaSharp | 9.5 ms | 415 us | 16.4 KB | 0.92 |  |
| Case=DrawPolygon | SDM new | 2.1 ms | 52.0 us | 25.0 KB | 1.17 |  |
| Case=DrawPolygon | GDI+ | 1.8 ms | 6.5 us | 8 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 1.9 ms | 50.1 us | 7.0 KB | 1.04 |  |
| Case=EllipseStressTest | SDM new | 13.8 ms | 41.3 us | 0 B | 0.60 |  |
| Case=EllipseStressTest | GDI+ | 22.8 ms | 660 us | 0 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 19.0 ms | 37.6 us | 0 B | 0.83 |  |
| Case=FillPathGradientBrush | SDM new | 2.8 ms | 110 us | 6.3 KB | 0.28 |  |
| Case=FillPathGradientBrush | GDI+ | 10.0 ms | 47.0 us | 376 B | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.9 ms | 76.5 us | 832 B | 0.29 |  |
| Case=FillRectangle | SDM new | 715 us | 8.6 us | 0 B | 0.07 |  |
| Case=FillRectangle | GDI+ | 9.9 ms | 323 us | 0 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 1.2 ms | 41.0 us | 0 B | 0.12 |  |
| Case=FillWithPattern | SDM new | 256 us | 771 ns | 400 B | 0.22 |  |
| Case=FillWithPattern | GDI+ | 1.1 ms | 24.9 us | 24 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 2.9 ms | 93.7 us | 192 B | 2.50 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 27.6 ms | 160 us | 1.5 MB | 0.66 |  |
| - | GDI+ | 41.4 ms | 1.2 ms | 56 B | 1.00 |  |
| - | SkiaSharp | 47.2 ms | 811 us | 88 B | 1.14 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.2 ms | 346 us | 656.8 KB | 0.45 | worst frame 9.57 ms, p99 9.57 ms, over 92 frames |
| Case=AnimationTick | GDI+ | 13.9 ms | 269 us | 8.8 KB | 1.00 | worst frame 20.55 ms, p99 20.55 ms, over 96 frames |
| Case=AnimationTick | SkiaSharp | 5.9 ms | 143 us | 17.1 KB | 0.43 | worst frame 10.58 ms, p99 10.56 ms, over 215 frames |
| Case=DataGrid | SDM new | 10.8 ms | 60.9 us | 1.4 MB | 0.74 |  |
| Case=DataGrid | GDI+ | 14.7 ms | 164 us | 51.9 KB | 1.00 |  |
| Case=DataGrid | SkiaSharp | 4.4 ms | 103 us | 81.3 KB | 0.30 |  |
| Case=DirtyRegion | SDM new | 379 us | 11.0 us | 144.7 KB | 0.69 |  |
| Case=DirtyRegion | GDI+ | 552 us | 14.5 us | 1.5 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 198 us | 533 ns | 2.8 KB | 0.36 |  |
| Case=Effects | SDM new | 41.2 ms | 589 us | 627.6 KB | 0.86 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | GDI+ | 47.8 ms | 1.4 ms | 9.3 KB | 1.00 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 11.6 ms | 433 us | 17.0 KB | 0.24 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 26.6 ms | 1.1 ms | 13.9 MB | 0.43 |  |
| Case=OpacityLayers | GDI+ | 61.2 ms | 699 us | 10.2 KB | 1.00 |  |
| Case=OpacityLayers | SkiaSharp | 23.1 ms | 102 us | 5.6 KB | 0.38 |  |
| Case=WindowFrame-1080p | SDM new | 5.8 ms | 223 us | 655.1 KB | 0.43 |  |
| Case=WindowFrame-1080p | GDI+ | 13.7 ms | 319 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 5.9 ms | 212 us | 17.1 KB | 0.43 |  |
| Case=WindowFrame-4K | SDM new | 12.8 ms | 255 us | 655.2 KB | 0.33 |  |
| Case=WindowFrame-4K | GDI+ | 39.0 ms | 358 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 18.0 ms | 148 us | 17.1 KB | 0.46 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 6.5 ms | 356 us | 656.9 KB | 0.33 |  |
| Case=WindowFrameZoom-1.25 | GDI+ | 19.8 ms | 133 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 9.6 ms | 369 us | 17.1 KB | 0.49 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 7.6 ms | 52.1 us | 659.6 KB | 0.28 |  |
| Case=WindowFrameZoom-1.5 | GDI+ | 27.4 ms | 126 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 12.9 ms | 411 us | 17.1 KB | 0.47 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 12.9 ms | 332 us | 599.8 KB | 0.26 |  |
| Case=WindowFrameZoom-2.0 | GDI+ | 49.0 ms | 792 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 19.7 ms | 148 us | 17.1 KB | 0.40 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 248 us | 971 ns | 297 B | 0.02 |  |
| Case=Crop | GDI+ | 14.8 ms | 584 us | 40 B | 1.00 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 19.3 us | 184 B | 0.07 |  |
| Case=Crop | Magick | 5.0 ms | 171 us | 2.2 KB | 0.34 |  |
| Case=Crop | NetVips | 1.4 ms | 8.1 us | 2.1 KB | 0.10 |  |
| Case=Resize | SDM new | 7.6 ms | 79.2 us | 144.8 KB | 0.15 |  |
| Case=Resize | GDI+ | 51.1 ms | 1.0 ms | 120 B | 1.00 |  |
| Case=Resize | SkiaSharp | 6.2 ms | 177 us | 192 B | 0.12 |  |
| Case=Resize | Magick | 59.5 ms | 65.5 us | 1.9 KB | 1.16 |  |
| Case=Resize | NetVips | 9.6 ms | 347 us | 2.2 KB | 0.19 |  |
| Case=Rotate | SDM new | 39.6 ms | 1.3 ms | 33.6 KB | 0.21 |  |
| Case=Rotate | GDI+ | 185 ms | 8.3 ms | 384 B | 1.00 |  |
| Case=Rotate | SkiaSharp | 45.6 ms | 1.2 ms | 272 B | 0.25 |  |
| Case=Rotate | Magick | 1.07 s | 2.5 ms | 1.7 KB | 5.81 |  |
| Case=Rotate | NetVips | 74.1 ms | 300 us | 1.9 KB | 0.40 |  |
| Case=Skew | SDM new | 31.1 ms | 1.9 ms | 33.7 KB | 0.19 |  |
| Case=Skew | GDI+ | 161 ms | 4.6 ms | 120 B | 1.00 |  |
| Case=Skew | SkiaSharp | 41.3 ms | 1.6 ms | 272 B | 0.26 |  |
| Case=Skew | Magick | 856 ms | 7.2 ms | 1.7 KB | 5.32 |  |
| Case=Skew | NetVips | 64.6 ms | 102 us | 1.9 KB | 0.40 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 35.9 ms | 1.2 ms | 376 B |  |  |
| - | Magick | 1.98 s | 7.0 ms | 1.7 KB |  |  |
| - | NetVips | 17.0 ms | 443 us | 1.5 KB |  |  |

## DetectEdges

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| - | Magick | 231 ms | 7.6 ms | 1.7 KB |  |  |
| - | NetVips | 22.3 ms | 603 us | 987 B |  |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 12.5 ms | 348 us | 1.4 MB | 0.67 |  |
| Workers=1, Workload=DataGrid | GDI+ | 18.6 ms | 1.1 ms | 51.9 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 4.7 ms | 130 us | 81.3 KB | 0.25 |  |
| Workers=1, Workload=DrawScene | SDM new | 6.1 ms | 20.1 us | 25.1 KB | 0.43 |  |
| Workers=1, Workload=DrawScene | GDI+ | 14.4 ms | 820 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 7.6 ms | 32.3 us | 8.3 KB | 0.53 |  |
| Workers=1, Workload=Effects | SDM new | 47.0 ms | 2.7 ms | 627.6 KB | 0.84 |  |
| Workers=1, Workload=Effects | GDI+ | 56.1 ms | 4.0 ms | 9.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 10.9 ms | 25.0 us | 17.1 KB | 0.19 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 42.7 ms | 833 us | 385.2 KB | 0.36 |  |
| Workers=1, Workload=LoadResizeSave | GDI+ | 120 ms | 2.3 ms | 352 B | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 69.3 ms | 201 us | 2.3 KB | 0.58 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 25.7 ms | 99.7 us | 13.9 MB | 0.41 |  |
| Workers=1, Workload=OpacityLayers | GDI+ | 62.3 ms | 248 us | 10.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 21.8 ms | 936 us | 5.6 KB | 0.35 |  |
| Workers=1, Workload=WindowFrame | SDM new | 6.4 ms | 121 us | 655.1 KB | 0.47 |  |
| Workers=1, Workload=WindowFrame | GDI+ | 13.7 ms | 386 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 5.9 ms | 225 us | 17.1 KB | 0.44 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 13.9 ms | 114 us | 655.1 KB | 0.34 |  |
| Workers=1, Workload=WindowFrame4K | GDI+ | 40.4 ms | 180 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 19.3 ms | 643 us | 17.2 KB | 0.48 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 13.0 ms | 455 us | 599.7 KB | 0.27 |  |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 48.6 ms | 1.1 ms | 8.8 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 20.5 ms | 144 us | 17.1 KB | 0.42 |  |
| Workers=16, Workload=DataGrid | SDM new | 166 ms | 2.7 ms | 23.1 MB | 0.40 |  |
| Workers=16, Workload=DataGrid | GDI+ | 418 ms | 1.0 ms | 830.0 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 226 ms | 1.6 ms | 1.3 MB | 0.54 |  |
| Workers=16, Workload=Effects | SDM new | 613 ms | 5.3 ms | 9.8 MB | 0.83 |  |
| Workers=16, Workload=Effects | GDI+ | 738 ms | 4.6 ms | 149.3 KB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 182 ms | 2.6 ms | 275.1 KB | 0.25 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 343 ms | 443 us | 223.0 MB | 0.33 |  |
| Workers=16, Workload=OpacityLayers | GDI+ | 1.05 s | 7.1 ms | 164.4 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 248 ms | 4.7 ms | 90.9 KB | 0.24 |  |
| Workers=16, Workload=WindowFrame | SDM new | 95.2 ms | 1.1 ms | 10.2 MB | 0.33 |  |
| Workers=16, Workload=WindowFrame | GDI+ | 284 ms | 5.4 ms | 139.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 115 ms | 2.6 ms | 274.2 KB | 0.40 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 219 ms | 697 us | 10.2 MB | 0.30 |  |
| Workers=16, Workload=WindowFrame4K | GDI+ | 739 ms | 3.6 ms | 139.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 317 ms | 9.3 ms | 273.8 KB | 0.43 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 212 ms | 1.2 ms | 9.4 MB | 0.24 |  |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 871 ms | 16.7 ms | 140.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 368 ms | 2.1 ms | 274.7 KB | 0.42 |  |
| Workers=2, Workload=DataGrid | SDM new | 22.7 ms | 241 us | 2.9 MB | 0.48 |  |
| Workers=2, Workload=DataGrid | GDI+ | 47.5 ms | 79.3 us | 103.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 8.0 ms | 40.7 us | 162.5 KB | 0.17 |  |
| Workers=2, Workload=DrawScene | SDM new | 10.3 ms | 26.1 us | 50.2 KB | 0.33 |  |
| Workers=2, Workload=DrawScene | GDI+ | 31.5 ms | 568 us | 240 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 13.4 ms | 25.0 us | 16.6 KB | 0.43 |  |
| Workers=2, Workload=Effects | SDM new | 78.6 ms | 147 us | 1.2 MB | 0.82 |  |
| Workers=2, Workload=Effects | GDI+ | 95.8 ms | 1.0 ms | 18.5 KB | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 18.6 ms | 49.9 us | 34.2 KB | 0.19 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 60.5 ms | 157 us | 770.4 KB | 0.27 |  |
| Workers=2, Workload=LoadResizeSave | GDI+ | 220 ms | 4.5 ms | 1.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 109 ms | 1.2 ms | 4.2 KB | 0.49 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 43.9 ms | 160 us | 27.9 MB | 0.33 |  |
| Workers=2, Workload=OpacityLayers | GDI+ | 131 ms | 4.8 ms | 21.4 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 30.9 ms | 34.3 us | 11.3 KB | 0.24 |  |
| Workers=2, Workload=WindowFrame | SDM new | 11.3 ms | 34.3 us | 1.3 MB | 0.32 |  |
| Workers=2, Workload=WindowFrame | GDI+ | 35.2 ms | 603 us | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 10.3 ms | 13.0 us | 34.2 KB | 0.29 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 27.0 ms | 120 us | 1.3 MB | 0.30 |  |
| Workers=2, Workload=WindowFrame4K | GDI+ | 91.3 ms | 491 us | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 34.4 ms | 201 us | 34.2 KB | 0.38 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 25.3 ms | 397 us | 1.2 MB | 0.25 |  |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 101 ms | 897 us | 17.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 38.5 ms | 287 us | 34.5 KB | 0.38 |  |
| Workers=4, Workload=DataGrid | SDM new | 43.3 ms | 300 us | 5.8 MB | 0.43 |  |
| Workers=4, Workload=DataGrid | GDI+ | 100 ms | 603 us | 207.5 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 52.3 ms | 508 us | 325.0 KB | 0.52 |  |
| Workers=4, Workload=DrawScene | SDM new | 20.8 ms | 72.1 us | 100.4 KB | 0.34 |  |
| Workers=4, Workload=DrawScene | GDI+ | 61.5 ms | 181 us | 480 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 27.1 ms | 119 us | 33.1 KB | 0.44 |  |
| Workers=4, Workload=Effects | SDM new | 155 ms | 457 us | 2.5 MB | 0.82 |  |
| Workers=4, Workload=Effects | GDI+ | 189 ms | 1.7 ms | 38.0 KB | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 42.8 ms | 820 us | 68.2 KB | 0.23 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 119 ms | 700 us | 1.5 MB | 0.28 |  |
| Workers=4, Workload=LoadResizeSave | GDI+ | 428 ms | 2.7 ms | 2.3 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 212 ms | 1.1 ms | 8.3 KB | 0.49 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 85.8 ms | 284 us | 55.8 MB | 0.34 |  |
| Workers=4, Workload=OpacityLayers | GDI+ | 252 ms | 3.5 ms | 41.8 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 62.9 ms | 848 us | 23.0 KB | 0.25 |  |
| Workers=4, Workload=WindowFrame | SDM new | 23.9 ms | 280 us | 2.6 MB | 0.35 |  |
| Workers=4, Workload=WindowFrame | GDI+ | 68.8 ms | 382 us | 35.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 26.0 ms | 535 us | 68.4 KB | 0.38 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 58.6 ms | 506 us | 2.6 MB | 0.31 |  |
| Workers=4, Workload=WindowFrame4K | GDI+ | 187 ms | 4.4 ms | 35.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 79.9 ms | 1.1 ms | 68.9 KB | 0.43 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 57.0 ms | 654 us | 2.3 MB | 0.28 |  |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 205 ms | 1.5 ms | 35.9 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 88.3 ms | 217 us | 68.4 KB | 0.43 |  |
| Workers=8, Workload=DataGrid | SDM new | 88.3 ms | 1.5 ms | 11.6 MB | 0.44 |  |
| Workers=8, Workload=DataGrid | GDI+ | 201 ms | 1.5 ms | 415.9 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 116 ms | 4.0 ms | 650.9 KB | 0.57 |  |
| Workers=8, Workload=Effects | SDM new | 309 ms | 1.7 ms | 4.9 MB | 0.83 |  |
| Workers=8, Workload=Effects | GDI+ | 373 ms | 4.2 ms | 75.1 KB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 89.3 ms | 1.3 ms | 137.1 KB | 0.24 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 169 ms | 1.4 ms | 111.5 MB | 0.33 |  |
| Workers=8, Workload=OpacityLayers | GDI+ | 512 ms | 5.1 ms | 81.8 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 132 ms | 3.7 ms | 45.9 KB | 0.26 |  |
| Workers=8, Workload=WindowFrame | SDM new | 48.4 ms | 569 us | 5.1 MB | 0.35 |  |
| Workers=8, Workload=WindowFrame | GDI+ | 139 ms | 1.2 ms | 69.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 56.1 ms | 159 us | 136.9 KB | 0.41 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 112 ms | 1.0 ms | 5.1 MB | 0.30 |  |
| Workers=8, Workload=WindowFrame4K | GDI+ | 368 ms | 3.8 ms | 70.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 161 ms | 1.6 ms | 137.8 KB | 0.44 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 108 ms | 2.2 ms | 4.7 MB | 0.26 |  |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 417 ms | 7.9 ms | 70.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 181 ms | 809 us | 136.9 KB | 0.43 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 80.2 | 88.3 | 92.4 | 1.10x | 1.15x | 1.4 MB | 1.4 MB | 2.32x |  |
| DataGrid | GDI+ | 53.7 | 42.1 | 39.9 | 0.78x | 0.74x | 51.9 KB | 51.9 KB | 1.00x |  |
| DataGrid | SkiaSharp | 214 | 249 | 76.4 | 1.16x | 0.36x | 81.3 KB | 81.3 KB | 1.91x |  |
| DrawScene | SDM new | 163 | 195 | 193 | 1.19x | 1.18x | 25.1 KB | 25.1 KB | 2.96x |  |
| DrawScene | GDI+ | 69.7 | 63.5 | 65.1 | 0.91x | 0.93x | 0 B | 120 B | 1.00x |  |
| DrawScene | SkiaSharp | 132 | 149 | 147 | 1.13x | 1.12x | 8.3 KB | 8.3 KB | 2.27x |  |
| Effects | SDM new | 21.3 | 25.5 | 25.8 | 1.20x | 1.21x | 627.6 KB | 628.1 KB | 1.22x |  |
| Effects | GDI+ | 17.8 | 20.9 | 21.2 | 1.17x | 1.19x | 9.3 KB | 9.5 KB | 1.00x |  |
| Effects | SkiaSharp | 91.6 | 107 | 93.4 | 1.17x | 1.02x | 17.1 KB | 17.1 KB | 4.41x |  |
| LoadResizeSave | SDM new | 23.4 | 33.0 | 33.5 | 1.41x | 1.43x | 385.2 KB | 385.8 KB | 3.59x |  |
| LoadResizeSave | GDI+ | 8.3 | 9.1 | 9.3 | 1.09x | 1.12x | 352 B | 592 B | 1.00x |  |
| LoadResizeSave | SkiaSharp | 14.4 | 18.4 | 18.9 | 1.27x | 1.31x | 2.3 KB | 2.1 KB | 2.02x |  |
| OpacityLayers | SDM new | 38.9 | 45.5 | 46.6 | 1.17x | 1.20x | 13.9 MB | 13.9 MB | 2.94x |  |
| OpacityLayers | GDI+ | 16.1 | 15.2 | 15.8 | 0.95x | 0.99x | 10.2 KB | 10.5 KB | 1.00x |  |
| OpacityLayers | SkiaSharp | 45.9 | 64.7 | 63.6 | 1.41x | 1.39x | 5.6 KB | 5.7 KB | 4.01x |  |
| WindowFrame | SDM new | 157 | 177 | 168 | 1.13x | 1.07x | 655.1 KB | 655.2 KB | 2.88x |  |
| WindowFrame | GDI+ | 73.2 | 56.8 | 58.1 | 0.78x | 0.79x | 8.7 KB | 8.8 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 168 | 194 | 154 | 1.15x | 0.92x | 17.1 KB | 17.1 KB | 2.65x |  |
| WindowFrame4K | SDM new | 72.0 | 74.2 | 68.3 | 1.03x | 0.95x | 655.1 KB | 655.3 KB | 3.19x |  |
| WindowFrame4K | GDI+ | 24.7 | 21.9 | 21.4 | 0.89x | 0.86x | 8.7 KB | 8.9 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 51.7 | 58.1 | 50.1 | 1.12x | 0.97x | 17.2 KB | 17.2 KB | 2.34x |  |
| WindowFrameZoom2 | SDM new | 76.7 | 79.0 | 70.2 | 1.03x | 0.92x | 599.7 KB | 599.6 KB | 3.60x |  |
| WindowFrameZoom2 | GDI+ | 20.6 | 19.8 | 19.5 | 0.96x | 0.95x | 8.8 KB | 9.0 KB | 1.00x |  |
| WindowFrameZoom2 | SkiaSharp | 48.7 | 52.0 | 45.3 | 1.07x | 0.93x | 17.1 KB | 17.1 KB | 2.32x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 157 | 177 | 168 | 165 | 168 | 56% | 27% | 13% | 7% |
| WindowFrame | GDI+ | 73.2 | 56.8 | 58.1 | 57.7 | 56.3 | 39% | 20% | 10% | 5% |
| WindowFrame | SkiaSharp | 168 | 194 | 154 | 143 | 139 | 58% | 23% | 11% | 5% |
| WindowFrame4K | SDM new | 72.0 | 74.2 | 68.3 | 71.4 | 73.2 | 52% | 24% | 12% | 6% |
| WindowFrame4K | GDI+ | 24.7 | 21.9 | 21.4 | 21.7 | 21.6 | 44% | 22% | 11% | 5% |
| WindowFrame4K | SkiaSharp | 51.7 | 58.1 | 50.1 | 49.5 | 50.5 | 56% | 24% | 12% | 6% |
| WindowFrameZoom2 | SDM new | 76.7 | 79.0 | 70.2 | 74.2 | 75.5 | 52% | 23% | 12% | 6% |
| WindowFrameZoom2 | GDI+ | 20.6 | 19.8 | 19.5 | 19.2 | 18.4 | 48% | 24% | 12% | 6% |
| WindowFrameZoom2 | SkiaSharp | 48.7 | 52.0 | 45.3 | 44.3 | 43.5 | 53% | 23% | 11% | 6% |
| DataGrid | SDM new | 80.2 | 88.3 | 92.4 | 90.6 | 96.1 | 55% | 29% | 14% | 7% |
| DataGrid | GDI+ | 53.7 | 42.1 | 39.9 | 39.8 | 38.3 | 39% | 19% | 9% | 4% |
| DataGrid | SkiaSharp | 214 | 249 | 76.4 | 69.2 | 70.7 | 58% | 9% | 4% | 2% |
| OpacityLayers | SDM new | 38.9 | 45.5 | 46.6 | 47.3 | 46.7 | 58% | 30% | 15% | 7% |
| OpacityLayers | GDI+ | 16.1 | 15.2 | 15.8 | 15.6 | 15.2 | 47% | 25% | 12% | 6% |
| OpacityLayers | SkiaSharp | 45.9 | 64.7 | 63.6 | 60.8 | 64.6 | 71% | 35% | 17% | 9% |
| Effects | SDM new | 21.3 | 25.5 | 25.8 | 25.9 | 26.1 | 60% | 30% | 15% | 8% |
| Effects | GDI+ | 17.8 | 20.9 | 21.2 | 21.4 | 21.7 | 59% | 30% | 15% | 8% |
| Effects | SkiaSharp | 91.6 | 107 | 93.4 | 89.6 | 87.9 | 59% | 25% | 12% | 6% |
| DrawScene | SDM new | 163 | 195 | 193 |  |  | 60% | 29% |  |  |
| DrawScene | GDI+ | 69.7 | 63.5 | 65.1 |  |  | 46% | 23% |  |  |
| DrawScene | SkiaSharp | 132 | 149 | 147 |  |  | 57% | 28% |  |  |
| LoadResizeSave | SDM new | 23.4 | 33.0 | 33.5 |  |  | 71% | 36% |  |  |
| LoadResizeSave | GDI+ | 8.3 | 9.1 | 9.3 |  |  | 54% | 28% |  |  |
| LoadResizeSave | SkiaSharp | 14.4 | 18.4 | 18.9 |  |  | 64% | 33% |  |  |
