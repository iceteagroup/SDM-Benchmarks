# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips and MagicScaler are not counted).

```
commit:  ce8017972dfafb4e1fac34b1aec3e46c492c53bc
machine: Neoverse-N2, 2 logical cores, Ubuntu 24.04.5 LTS (ARM64)
dotnet:  11.0.100
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 74.4 ms (0.28x) | 264 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 14.0 ms (1.06x) | 13.3 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.3 ms (1.26x) | 9.0 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 12.3 ms (1.18x) | 10.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 17.0 ms (0.83x) | 20.5 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 12.2 ms (1.18x) | 10.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 13.7 ms (1.10x) | 12.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 92.6 ms (0.96x) | 96.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 72.0 ms (1.21x) | 59.4 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 80.3 ms (1.08x) | 74.2 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 184 ms (0.95x) | 194 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 141 ms (1.15x) | 122 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 160 ms (1.06x) | 150 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 23.2 ms (1.06x) | 21.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.6 ms (1.30x) | 14.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.3 ms (1.20x) | 16.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.4 ms (0.93x) | 3.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.3 ms (1.16x) | 2.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.6 ms (1.07x) | 2.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 15.3 ms (1.01x) | 15.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.4 ms (1.27x) | 9.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 12.4 ms (1.18x) | 10.5 ms |
| JpegDecode | - | 195 ms (1.02x) | 191 ms |
| FillPolygon | Case=all-states | 14.8 ms (0.75x) | 19.7 ms |
| FillPolygon | Case=mississippi | 386 us (1.12x) | 345 us |
| FillPolygon | Case=utah | 363 us (1.27x) | 286 us |
| DrawText | Case=Decorated | 571 us (1.10x) | 520 us |
| DrawText | Case=Outlined | 13.9 ms (1.05x) | 13.2 ms |
| DrawText | Case=Plain | 526 us (1.32x) | 400 us |
| DrawText | Case=RepeatedGlyphs | 543 us (1.15x) | 473 us |
| DrawShapes | Case=DrawBeziers | 6.0 ms (0.90x) | 6.7 ms |
| DrawShapes | Case=DrawPolygon | 1.0 ms (0.74x) | 1.4 ms |
| DrawShapes | Case=EllipseStressTest | 13.2 ms (0.92x) | 14.3 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.8 ms (1.14x) | 2.5 ms |
| DrawShapes | Case=FillRectangle | 936 us (0.67x) | 1.4 ms |
| DrawShapes | Case=FillWithPattern | 265 us (0.10x) | 2.6 ms |
| MapRender | - | 20.0 ms (0.57x) | 35.0 ms |
| Processing | Case=Crop | 196 us | failed |
| Processing | Case=Resize | 11.1 ms | failed |
| Processing | Case=Rotate | 25.0 ms | failed |
| Processing | Case=Skew | 24.2 ms | failed |
| GaussianBlur | - |  | failed |
| Throughput | Workers=1, Workload=DrawScene | 4.9 ms (0.89x) | 5.5 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 34.4 ms (1.03x) | 33.5 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.1 ms (0.88x) | 5.8 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 35.9 ms (1.00x) | 36.0 ms |
| Throughput | Workers=4, Workload=DrawScene | 10.6 ms (0.89x) | 11.9 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 70.6 ms (1.03x) | 68.7 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 74.4 ms | 876 us | 675.2 KB | 0.28 |  |
| - | SkiaSharp | 264 ms | 534 us | 4.2 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 159 ms | 147 us | 5.1 KB | 0.60 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 14.0 ms | 6.8 us | 12.9 KB | 1.06 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 13.3 ms | 2.7 us | 431 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.3 ms | 11.1 us | 12.9 KB | 1.26 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 9.0 ms | 5.4 us | 344 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 12.3 ms | 4.8 us | 12.9 KB | 1.18 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 10.4 ms | 12.8 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 17.0 ms | 7.0 us | 12.9 KB | 0.83 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.5 ms | 7.1 us | 392 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 12.2 ms | 1.4 us | 12.9 KB | 1.18 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.3 ms | 3.9 us | 344 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 13.7 ms | 12.6 us | 12.9 KB | 1.10 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 12.5 ms | 2.3 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 92.6 ms | 38.6 us | 13.3 KB | 0.96 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 96.2 ms | 60.0 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 72.0 ms | 33.7 us | 12.9 KB | 1.21 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 59.4 ms | 32.3 us | 344 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 80.3 ms | 49.9 us | 13.3 KB | 1.08 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 74.2 ms | 54.2 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 184 ms | 142 us | 47.4 KB | 0.95 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 194 ms | 112 us | 632 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 141 ms | 17.2 us | 47.4 KB | 1.15 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 122 ms | 56.7 us | 344 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 160 ms | 93.9 us | 49.0 KB | 1.06 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 150 ms | 74.7 us | 344 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 23.2 ms | 25.9 us | 47.4 KB | 1.06 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.8 ms | 9.5 us | 392 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.6 ms | 6.2 us | 47.3 KB | 1.30 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 14.3 ms | 4.7 us | 378 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.3 ms | 14.8 us | 47.3 KB | 1.20 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 16.9 ms | 3.2 us | 381 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.4 ms | 3.2 us | 12.9 KB | 0.93 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.6 ms | 1.0 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.3 ms | 1.1 us | 12.9 KB | 1.16 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.0 ms | 2.1 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.6 ms | 974 ns | 12.9 KB | 1.07 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.4 ms | 746 ns | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 15.3 ms | 12.4 us | 12.9 KB | 1.01 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 15.2 ms | 3.0 us | 373 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.4 ms | 6.0 us | 12.9 KB | 1.27 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 9.0 ms | 5.2 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 12.4 ms | 3.7 us | 12.9 KB | 1.18 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 10.5 ms | 7.6 us | 344 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 195 ms | 40.0 us | 765.3 KB | 1.02 |  |
| - | SkiaSharp | 191 ms | 668 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 14.8 ms | 91.4 us | 0 B | 0.75 |  |
| Case=all-states | SkiaSharp | 19.7 ms | 52.8 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 386 us | 530 ns | 0 B | 1.12 |  |
| Case=mississippi | SkiaSharp | 345 us | 338 ns | 3 B | 1.00 |  |
| Case=utah | SDM new | 363 us | 110 ns | 0 B | 1.27 |  |
| Case=utah | SkiaSharp | 286 us | 211 ns | 1 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 571 us | 680 ns | 1.2 KB | 1.10 |  |
| Case=Decorated | SkiaSharp | 520 us | 523 ns | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 13.9 ms | 12.4 us | 2.4 MB | 1.05 |  |
| Case=Outlined | SkiaSharp | 13.2 ms | 6.5 us | 2.3 KB | 1.00 |  |
| Case=Plain | SDM new | 526 us | 486 ns | 0 B | 1.32 |  |
| Case=Plain | SkiaSharp | 400 us | 292 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 543 us | 501 ns | 0 B | 1.15 |  |
| Case=RepeatedGlyphs | SkiaSharp | 473 us | 762 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.0 ms | 1.8 us | 241.9 KB | 0.90 |  |
| Case=DrawBeziers | SkiaSharp | 6.7 ms | 9.6 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.0 ms | 925 ns | 25.0 KB | 0.74 |  |
| Case=DrawPolygon | SkiaSharp | 1.4 ms | 1.6 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 13.2 ms | 8.3 us | 31 B | 0.92 |  |
| Case=EllipseStressTest | SkiaSharp | 14.3 ms | 16.8 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.8 ms | 811 ns | 6.3 KB | 1.14 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.5 ms | 1.1 us | 841 B | 1.00 |  |
| Case=FillRectangle | SDM new | 936 us | 1.3 us | 0 B | 0.67 |  |
| Case=FillRectangle | SkiaSharp | 1.4 ms | 625 ns | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 265 us | 1.7 us | 401 B | 0.10 |  |
| Case=FillWithPattern | SkiaSharp | 2.6 ms | 957 ns | 202 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 20.0 ms | 16.1 us | 1.5 MB | 0.57 |  |
| - | SkiaSharp | 35.0 ms | 17.2 us | 88 B | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 196 us | 590 ns | 296 B |  |  |
| Case=Crop | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Resize | SDM new | 11.1 ms | 13.3 us | 144.7 KB |  |  |
| Case=Resize | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Rotate | SDM new | 25.0 ms | 33.6 us | 33.6 KB |  |  |
| Case=Rotate | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Skew | SDM new | 24.2 ms | 190 us | 33.7 KB |  |  |
| Case=Skew | SkiaSharp | failed |  |  |  | failed: no result |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | failed |  |  |  | failed: no result |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 4.9 ms | 4.1 us | 25.1 KB | 0.89 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 5.5 ms | 2.9 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 34.4 ms | 44.7 us | 385.7 KB | 1.03 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 33.5 ms | 5.5 us | 2.1 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.1 ms | 30.2 us | 50.1 KB | 0.88 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.8 ms | 66.2 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 35.9 ms | 280 us | 770.9 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 36.0 ms | 1.2 ms | 4.1 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 10.6 ms | 142 us | 100.1 KB | 0.89 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 11.9 ms | 279 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 70.6 ms | 681 us | 1.5 MB | 1.03 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 68.7 ms | 264 us | 8.8 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 203 | 392 | 379 | 1.93x | 1.87x | 25.1 KB | 25.0 KB | 1.13x |  |
| DrawScene | SkiaSharp | 181 | 344 | 336 | 1.89x | 1.85x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 29.1 | 55.6 | 56.7 | 1.91x | 1.95x | 385.7 KB | 385.2 KB | 0.97x |  |
| LoadResizeSave | SkiaSharp | 29.8 | 55.6 | 58.2 | 1.86x | 1.95x | 2.1 KB | 2.2 KB | 1.00x |  |
