# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips and MagicScaler are not counted).

```
commit:  ce8017972dfafb4e1fac34b1aec3e46c492c53bc
machine: AMD EPYC 7763 64-Core Processor, 2 logical cores, Ubuntu 26.04.1 LTS (X64)
dotnet:  11.0.100
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 242 ms (0.48x) | 509 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 11.0 ms (0.35x) | 31.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 7.8 ms (0.35x) | 22.3 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 12.9 ms (0.51x) | 25.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 15.5 ms (0.32x) | 47.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.8 ms (0.36x) | 24.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 10.8 ms (0.37x) | 29.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 80.9 ms (0.35x) | 230 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 51.9 ms (0.36x) | 145 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 63.2 ms (0.36x) | 176 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 161 ms (0.35x) | 465 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 101 ms (0.34x) | 296 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 127 ms (0.35x) | 366 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 18.9 ms (0.36x) | 52.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 12.6 ms (0.36x) | 35.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 14.9 ms (0.36x) | 40.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.2 ms (0.38x) | 8.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.7 ms (0.35x) | 4.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.1 ms (0.37x) | 5.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.5 ms (0.37x) | 36.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 7.8 ms (0.36x) | 22.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 9.1 ms (0.36x) | 25.5 ms |
| JpegDecode | - | 209 ms (0.54x) | 389 ms |
| FillPolygon | Case=all-states | 20.6 ms (0.58x) | 35.6 ms |
| FillPolygon | Case=mississippi | 323 us (0.53x) | 610 us |
| FillPolygon | Case=utah | 308 us (0.71x) | 433 us |
| DrawText | Case=Decorated | 497 us (0.32x) | 1.6 ms |
| DrawText | Case=Outlined | 17.0 ms (0.57x) | 30.1 ms |
| DrawText | Case=Plain | 464 us (0.38x) | 1.2 ms |
| DrawText | Case=RepeatedGlyphs | 449 us (0.27x) | 1.7 ms |
| DrawShapes | Case=DrawBeziers | 7.2 ms (0.45x) | 16.0 ms |
| DrawShapes | Case=DrawPolygon | 1.2 ms (0.37x) | 3.2 ms |
| DrawShapes | Case=EllipseStressTest | 13.9 ms (0.35x) | 39.2 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.9 ms (0.70x) | 4.2 ms |
| DrawShapes | Case=FillRectangle | 591 us (0.38x) | 1.5 ms |
| DrawShapes | Case=FillWithPattern | 259 us (0.05x) | 5.5 ms |
| MapRender | - | 27.3 ms (0.45x) | 60.2 ms |
| Processing | Case=Crop | 128 us (0.41x) | 310 us |
| Processing | Case=Resize | 7.4 ms (1.09x) | 6.8 ms |
| Processing | Case=Rotate | 31.4 ms (0.67x) | 46.8 ms |
| Processing | Case=Skew | 22.2 ms (0.53x) | 41.9 ms |
| GaussianBlur | - |  | 18.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 5.1 ms (0.34x) | 15.0 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 44.4 ms (0.62x) | 71.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 8.6 ms (0.42x) | 20.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 59.4 ms (0.52x) | 115 ms |
| Throughput | Workers=4, Workload=DrawScene | 16.8 ms (0.41x) | 40.6 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 118 ms (0.49x) | 240 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 242 ms | 30.4 ms | 676.0 KB | 0.48 |  |
| - | SkiaSharp | 509 ms | 2.7 ms | 4.2 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 244 ms | 1.9 ms | 5.1 KB | 0.48 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 11.0 ms | 18.9 us | 13.0 KB | 0.35 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 31.7 ms | 86.0 us | 572 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 7.8 ms | 179 us | 12.9 KB | 0.35 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 22.3 ms | 205 us | 522 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 12.9 ms | 50.8 us | 12.9 KB | 0.51 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 25.1 ms | 113 us | 572 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 15.5 ms | 30.5 us | 13.0 KB | 0.32 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 47.7 ms | 315 us | 656 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 8.8 ms | 19.5 us | 13.0 KB | 0.36 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 24.8 ms | 11.0 us | 552 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 10.8 ms | 33.6 us | 13.0 KB | 0.37 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 29.0 ms | 23.7 us | 656 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 80.9 ms | 634 us | 13.6 KB | 0.35 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 230 ms | 657 us | 1.6 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 51.9 ms | 78.5 us | 13.1 KB | 0.36 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 145 ms | 151 us | 1.6 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 63.2 ms | 127 us | 13.6 KB | 0.36 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 176 ms | 115 us | 1.6 KB | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 161 ms | 506 us | 49.0 KB | 0.35 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 465 ms | 1.9 ms | 1.2 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 101 ms | 229 us | 47.4 KB | 0.34 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 296 ms | 156 us | 1.6 KB | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 127 ms | 302 us | 49.0 KB | 0.35 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 366 ms | 1.5 ms | 728 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 18.9 ms | 23.1 us | 47.4 KB | 0.36 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 52.8 ms | 29.6 us | 656 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 12.6 ms | 101 us | 47.4 KB | 0.36 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 35.2 ms | 26.6 us | 656 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 14.9 ms | 4.1 us | 47.5 KB | 0.36 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 40.9 ms | 33.9 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.2 ms | 2.7 us | 12.9 KB | 0.38 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 8.3 ms | 5.9 us | 372 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.7 ms | 6.2 us | 12.9 KB | 0.35 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.9 ms | 101 us | 344 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.1 ms | 4.8 us | 12.9 KB | 0.37 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.7 ms | 65.1 us | 383 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.5 ms | 168 us | 13.0 KB | 0.37 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 36.3 ms | 37.7 us | 656 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 7.8 ms | 60.0 us | 12.9 KB | 0.36 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 22.0 ms | 15.1 us | 522 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 9.1 ms | 21.4 us | 13.0 KB | 0.36 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 25.5 ms | 109 us | 552 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 209 ms | 2.0 ms | 765.3 KB | 0.54 |  |
| - | SkiaSharp | 389 ms | 800 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 20.6 ms | 28.9 us | 0 B | 0.58 |  |
| Case=all-states | SkiaSharp | 35.6 ms | 69.5 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 323 us | 238 ns | 3 B | 0.53 |  |
| Case=mississippi | SkiaSharp | 610 us | 1.5 us | 6 B | 1.00 |  |
| Case=utah | SDM new | 308 us | 444 ns | 3 B | 0.71 |  |
| Case=utah | SkiaSharp | 433 us | 369 ns | 4 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 497 us | 270 ns | 1.2 KB | 0.32 |  |
| Case=Decorated | SkiaSharp | 1.6 ms | 13.3 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 17.0 ms | 32.6 us | 2.4 MB | 0.57 |  |
| Case=Outlined | SkiaSharp | 30.1 ms | 104 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 464 us | 803 ns | 4 B | 0.38 |  |
| Case=Plain | SkiaSharp | 1.2 ms | 2.0 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 449 us | 400 ns | 4 B | 0.27 |  |
| Case=RepeatedGlyphs | SkiaSharp | 1.7 ms | 968 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 7.2 ms | 11.0 us | 241.9 KB | 0.45 |  |
| Case=DrawBeziers | SkiaSharp | 16.0 ms | 106 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.2 ms | 4.9 us | 25.0 KB | 0.37 |  |
| Case=DrawPolygon | SkiaSharp | 3.2 ms | 13.0 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 13.9 ms | 9.7 us | 37 B | 0.35 |  |
| Case=EllipseStressTest | SkiaSharp | 39.2 ms | 49.2 us | 84 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.9 ms | 10.0 us | 6.4 KB | 0.70 |  |
| Case=FillPathGradientBrush | SkiaSharp | 4.2 ms | 8.7 us | 858 B | 1.00 |  |
| Case=FillRectangle | SDM new | 591 us | 10.6 us | 27 B | 0.38 |  |
| Case=FillRectangle | SkiaSharp | 1.5 ms | 4.1 us | 13 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 259 us | 378 ns | 402 B | 0.05 |  |
| Case=FillWithPattern | SkiaSharp | 5.5 ms | 6.0 us | 231 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 27.3 ms | 1.1 ms | 1.5 MB | 0.45 |  |
| - | SkiaSharp | 60.2 ms | 366 us | 88 B | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 128 us | 434 ns | 296 B | 0.41 |  |
| Case=Crop | SkiaSharp | 310 us | 579 ns | 184 B | 1.00 |  |
| Case=Resize | SDM new | 7.4 ms | 17.4 us | 144.7 KB | 1.09 |  |
| Case=Resize | SkiaSharp | 6.8 ms | 29.1 us | 231 B | 1.00 |  |
| Case=Rotate | SDM new | 31.4 ms | 3.5 ms | 34.0 KB | 0.67 |  |
| Case=Rotate | SkiaSharp | 46.8 ms | 63.8 us | 584 B | 1.00 |  |
| Case=Skew | SDM new | 22.2 ms | 54.6 us | 34.1 KB | 0.53 |  |
| Case=Skew | SkiaSharp | 41.9 ms | 104 us | 678 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 18.9 ms | 356 us | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 5.1 ms | 16.2 us | 25.0 KB | 0.34 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 15.0 ms | 25.7 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 44.4 ms | 241 us | 385.7 KB | 0.62 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 71.7 ms | 481 us | 2.1 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 8.6 ms | 102 us | 50.1 KB | 0.42 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 20.4 ms | 116 us | 16.7 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 59.4 ms | 391 us | 771.6 KB | 0.52 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 115 ms | 1.9 ms | 5.4 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 16.8 ms | 29.7 us | 100.1 KB | 0.41 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 40.6 ms | 148 us | 33.4 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 118 ms | 674 us | 1.5 MB | 0.49 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 240 ms | 2.3 ms | 9.5 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 196 | 232 | 237 | 1.19x | 1.21x | 25.0 KB | 25.0 KB | 2.41x |  |
| DrawScene | SkiaSharp | 66.5 | 98.2 | 98.5 | 1.48x | 1.48x | 8.3 KB | 8.4 KB | 1.00x |  |
| LoadResizeSave | SDM new | 22.5 | 33.7 | 34.0 | 1.49x | 1.51x | 385.7 KB | 385.8 KB | 2.04x |  |
| LoadResizeSave | SkiaSharp | 14.0 | 17.3 | 16.7 | 1.24x | 1.19x | 2.1 KB | 2.4 KB | 1.00x |  |
