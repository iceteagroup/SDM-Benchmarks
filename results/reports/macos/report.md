# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips and MagicScaler are not counted).

```
commit:  ce8017972dfafb4e1fac34b1aec3e46c492c53bc
machine: Apple M2 Pro (Virtual), 5 logical cores, macOS 26.7.2 (ARM64)
dotnet:  11.0.100
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 290 ms (0.74x) | 392 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 10.5 ms (0.84x) | 12.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 7.4 ms (1.13x) | 6.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 8.5 ms (1.05x) | 8.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 13.8 ms (0.74x) | 18.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.1 ms (0.93x) | 8.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 10.0 ms (0.95x) | 10.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 59.0 ms (0.67x) | 88.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 45.5 ms (0.96x) | 47.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 52.1 ms (0.85x) | 61.1 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 133 ms (0.88x) | 150 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 81.6 ms (1.03x) | 79.0 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 99.9 ms (0.85x) | 117 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 15.6 ms (0.87x) | 18.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 11.2 ms (1.19x) | 9.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 13.8 ms (1.15x) | 12.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms (0.89x) | 3.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.5 ms (1.04x) | 1.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms (0.96x) | 2.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 11.1 ms (0.79x) | 14.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.9 ms (1.15x) | 6.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.5 ms (1.00x) | 7.5 ms |
| JpegDecode | - | 148 ms (1.25x) | 118 ms |
| FillPolygon | Case=all-states | 14.4 ms (0.85x) | 16.8 ms |
| FillPolygon | Case=mississippi | 285 us (1.52x) | 187 us |
| FillPolygon | Case=utah | 286 us (2.10x) | 136 us |
| DrawText | Case=Decorated | 350 us (1.29x) | 271 us |
| DrawText | Case=Outlined | 11.1 ms (1.08x) | 10.3 ms |
| DrawText | Case=Plain | 317 us (1.26x) | 252 us |
| DrawText | Case=RepeatedGlyphs | 285 us (1.32x) | 216 us |
| DrawShapes | Case=DrawBeziers | 5.2 ms (1.91x) | 2.7 ms |
| DrawShapes | Case=DrawPolygon | 876 us (1.35x) | 650 us |
| DrawShapes | Case=EllipseStressTest | 10.0 ms (1.36x) | 7.3 ms |
| DrawShapes | Case=FillPathGradientBrush | 1.6 ms (0.97x) | 1.6 ms |
| DrawShapes | Case=FillRectangle | 491 us (0.78x) | 631 us |
| DrawShapes | Case=FillWithPattern | 187 us (0.53x) | 351 us |
| MapRender | - | 16.7 ms (0.73x) | 22.8 ms |
| Processing | Case=Crop | 77.4 us (0.29x) | 263 us |
| Processing | Case=Resize | 10.9 ms (4.09x) | 2.7 ms |
| Processing | Case=Rotate | 18.9 ms (1.97x) | 9.6 ms |
| Processing | Case=Skew | 17.4 ms (2.11x) | 8.2 ms |
| GaussianBlur | - |  | 68.5 ms |
| Throughput | Workers=1, Workload=DrawScene | 3.6 ms (1.08x) | 3.3 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 29.4 ms (1.09x) | 26.9 ms |
| Throughput | Workers=2, Workload=DrawScene | 3.6 ms (1.07x) | 3.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 31.5 ms (1.07x) | 29.5 ms |
| Throughput | Workers=4, Workload=DrawScene | 4.6 ms (1.05x) | 4.4 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 31.1 ms (0.86x) | 36.3 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 290 ms | 5.1 ms | 69.5 MB | 0.74 |  |
| - | SkiaSharp | 392 ms | 6.9 ms | 12.9 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 337 ms | 5.6 ms | 12.8 KB | 0.86 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 10.5 ms | 135 us | 417.3 KB | 0.84 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 12.5 ms | 76.3 us | 535 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 7.4 ms | 133 us | 263.2 KB | 1.13 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.6 ms | 23.7 us | 377 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 8.5 ms | 205 us | 177.2 KB | 1.05 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.1 ms | 24.7 us | 424 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 13.8 ms | 154 us | 538.6 KB | 0.74 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 18.7 ms | 53.7 us | 698 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 8.1 ms | 43.8 us | 177.1 KB | 0.93 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 8.7 ms | 139 us | 416 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 10.0 ms | 171 us | 341.4 KB | 0.95 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.5 ms | 21.3 us | 532 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 59.0 ms | 94.2 us | 15.5 MB | 0.67 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 88.3 ms | 1.3 ms | 1.1 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 45.5 ms | 335 us | 7.8 MB | 0.96 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 47.3 ms | 704 us | 918 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 52.1 ms | 182 us | 7.8 MB | 0.85 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 61.1 ms | 281 us | 1.5 KB | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 133 ms | 2.4 ms | 60.9 MB | 0.88 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 150 ms | 1.8 ms | 3.1 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 81.6 ms | 1.2 ms | 30.5 MB | 1.03 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 79.0 ms | 249 us | 868 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 99.9 ms | 969 us | 60.9 MB | 0.85 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 117 ms | 2.9 ms | 3.1 KB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 15.6 ms | 198 us | 1.1 MB | 0.87 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 18.0 ms | 113 us | 599 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 11.2 ms | 295 us | 577.9 KB | 1.19 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 9.4 ms | 12.1 us | 521 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 13.8 ms | 171 us | 896.3 KB | 1.15 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 12.0 ms | 38.3 us | 535 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.7 ms | 65.0 us | 29.2 KB | 0.89 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.1 ms | 11.5 us | 392 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.5 ms | 9.2 us | 22.2 KB | 1.04 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.4 ms | 807 ns | 368 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.9 ms | 16.9 us | 23.8 KB | 0.96 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.0 ms | 36.9 us | 379 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 11.1 ms | 53.1 us | 417.4 KB | 0.79 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 14.1 ms | 725 us | 539 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 6.9 ms | 90.1 us | 177.2 KB | 1.15 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.0 ms | 25.4 us | 432 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.5 ms | 154 us | 177.2 KB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 7.5 ms | 18.6 us | 416 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 148 ms | 3.7 ms | 138.5 MB | 1.25 |  |
| - | SkiaSharp | 118 ms | 2.7 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 14.4 ms | 250 us | 0 B | 0.85 |  |
| Case=all-states | SkiaSharp | 16.8 ms | 276 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 285 us | 5.7 us | 3 B | 1.52 |  |
| Case=mississippi | SkiaSharp | 187 us | 5.3 us | 2 B | 1.00 |  |
| Case=utah | SDM new | 286 us | 9.3 us | 2 B | 2.10 |  |
| Case=utah | SkiaSharp | 136 us | 2.7 us | 1 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 350 us | 2.9 us | 1.2 KB | 1.29 |  |
| Case=Decorated | SkiaSharp | 271 us | 6.9 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 11.1 ms | 50.8 us | 2.6 MB | 1.08 |  |
| Case=Outlined | SkiaSharp | 10.3 ms | 42.9 us | 2.3 KB | 1.00 |  |
| Case=Plain | SDM new | 317 us | 3.9 us | 3 B | 1.26 |  |
| Case=Plain | SkiaSharp | 252 us | 8.3 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 285 us | 241 ns | 3 B | 1.32 |  |
| Case=RepeatedGlyphs | SkiaSharp | 216 us | 2.3 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.2 ms | 33.4 us | 241.9 KB | 1.91 |  |
| Case=DrawBeziers | SkiaSharp | 2.7 ms | 51.9 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 876 us | 18.7 us | 25.0 KB | 1.35 |  |
| Case=DrawPolygon | SkiaSharp | 650 us | 1.5 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 10.0 ms | 110 us | 80 B | 1.36 |  |
| Case=EllipseStressTest | SkiaSharp | 7.3 ms | 91.5 us | 39 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 1.6 ms | 13.5 us | 6.4 KB | 0.97 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.6 ms | 15.4 us | 845 B | 1.00 |  |
| Case=FillRectangle | SDM new | 491 us | 2.5 us | 4 B | 0.78 |  |
| Case=FillRectangle | SkiaSharp | 631 us | 6.6 us | 5 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 187 us | 1.8 us | 402 B | 0.53 |  |
| Case=FillWithPattern | SkiaSharp | 351 us | 2.2 us | 195 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 16.7 ms | 74.2 us | 7.5 MB | 0.73 |  |
| - | SkiaSharp | 22.8 ms | 440 us | 88 B | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 77.4 us | 893 ns | 296 B | 0.29 |  |
| Case=Crop | SkiaSharp | 263 us | 2.0 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 10.9 ms | 121 us | 214.8 KB | 4.09 |  |
| Case=Resize | SkiaSharp | 2.7 ms | 26.4 us | 212 B | 1.00 |  |
| Case=Rotate | SDM new | 18.9 ms | 435 us | 33.6 KB | 1.97 |  |
| Case=Rotate | SkiaSharp | 9.6 ms | 110 us | 272 B | 1.00 |  |
| Case=Skew | SDM new | 17.4 ms | 217 us | 34.0 KB | 2.11 |  |
| Case=Skew | SkiaSharp | 8.2 ms | 168 us | 311 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 68.5 ms | 1.8 ms | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 3.6 ms | 87.8 us | 25.0 KB | 1.08 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.3 ms | 83.0 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 29.4 ms | 116 us | 1.4 MB | 1.09 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 26.9 ms | 683 us | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 3.6 ms | 29.1 us | 50.1 KB | 1.07 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.4 ms | 20.9 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 31.5 ms | 423 us | 2.7 MB | 1.07 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 29.5 ms | 781 us | 5.3 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 4.6 ms | 127 us | 100.2 KB | 1.05 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 4.4 ms | 286 us | 33.2 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 31.1 ms | 415 us | 5.5 MB | 0.86 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 36.3 ms | 686 us | 10.3 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 278 | 553 | 870 | 1.99x | 3.13x | 25.0 KB | 25.0 KB | 0.95x |  |
| DrawScene | SkiaSharp | 301 | 592 | 911 | 1.97x | 3.03x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 34.0 | 63.5 | 129 | 1.87x | 3.78x | 1.4 MB | 1.4 MB | 1.17x |  |
| LoadResizeSave | SkiaSharp | 37.1 | 67.8 | 110 | 1.83x | 2.97x | 2.5 KB | 2.6 KB | 1.00x |  |
