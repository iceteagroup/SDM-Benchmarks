# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM main (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC and Impeller are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  de283b7e783d7c5f6076e68e3da1679556cd2994
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/50670353859
machine: Apple M1 (Virtual), 3 cores, Darwin (arm64)
sdm:     baseline 'SDM main' and 'SDM gpu' (ref main: 5d24eff;ref gpu: 12bbd09)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SkiaSharp |
|---|---|---:|
| LoadResizeSave | - | 289 ms (1.57x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 18.2 ms (1.57x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 10.3 ms (1.23x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 13.1 ms (1.18x) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 31.2 ms (1.60x) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 13.2 ms (1.24x) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 16.7 ms (1.29x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 119 ms (1.33x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 76.3 ms (1.20x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 114 ms (1.17x) |
| JpegEncode | Image=large.jpg, Quality=100 | 240 ms (1.00x) |
| JpegEncode | Image=large.jpg, Quality=75 | 137 ms (1.26x) |
| JpegEncode | Image=large.jpg, Quality=90 | 194 ms (1.28x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.7 ms (0.73x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 14.1 ms (0.82x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 16.6 ms (0.75x) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.4 ms (1.17x) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.1 ms (0.81x) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.8 ms (0.96x) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 16.1 ms (1.08x) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 8.0 ms (0.80x) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 10.0 ms (0.85x) |
| JpegDecode | - | 180 ms (0.88x) |
| FillPolygon | Case=all-states | 25.1 ms (1.45x) |
| FillPolygon | Case=mississippi | 262 us (0.83x) |
| FillPolygon | Case=utah | 188 us (0.53x) |
| DrawText | Case=Decorated | 354 us (0.69x) |
| DrawText | Case=Outlined | 10.4 ms (0.58x) |
| DrawText | Case=Plain | 226 us (0.61x) |
| DrawText | Case=RepeatedGlyphs | 204 us (0.47x) |
| DrawShapes | Case=DrawBeziers | 3.1 ms (0.50x) |
| DrawShapes | Case=DrawPolygon | 690 us (0.71x) |
| DrawShapes | Case=EllipseStressTest | 9.6 ms (0.95x) |
| DrawShapes | Case=FillPathGradientBrush | 1.9 ms (0.97x) |
| DrawShapes | Case=FillRectangle | 563 us (1.08x) |
| DrawShapes | Case=FillWithPattern | 382 us (1.91x) |
| MapRender | - | 25.0 ms (1.43x) |
| UiFrame | Case=AnimationTick | 3.2 ms (0.66x) |
| UiFrame | Case=DataGrid | 2.0 ms (0.21x) |
| UiFrame | Case=DirtyRegion | 111 us (0.41x) |
| UiFrame | Case=Effects | 16.7 ms (1.81x) |
| UiFrame | Case=OpacityLayers | 7.1 ms (0.55x) |
| UiFrame | Case=WindowFrame-1080p | 3.3 ms (0.75x) |
| UiFrame | Case=WindowFrame-4K | 13.8 ms (1.43x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.8 ms (0.93x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.7 ms (1.19x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 17.3 ms (1.53x) |
| Processing | Case=Crop | 321 us (3.72x) |
| Processing | Case=Resize | 2.9 ms (0.24x) |
| Processing | Case=Rotate | 11.1 ms (0.67x) |
| Processing | Case=Skew | 9.1 ms (0.64x) |
| GaussianBlur | - | 70.3 ms |
| Throughput | Workers=1, Workload=DataGrid | 2.6 ms (0.45x) |
| Throughput | Workers=1, Workload=DrawScene | 4.2 ms (0.95x) |
| Throughput | Workers=1, Workload=Effects | 17.8 ms (1.88x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 28.2 ms (0.91x) |
| Throughput | Workers=1, Workload=OpacityLayers | 6.2 ms (0.52x) |
| Throughput | Workers=1, Workload=WindowFrame | 3.6 ms (0.95x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 13.9 ms (1.53x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 14.5 ms (1.34x) |
| Throughput | Workers=16, Workload=DataGrid | 194 ms (4.53x) |
| Throughput | Workers=16, Workload=Effects | 163 ms (2.25x) |
| Throughput | Workers=16, Workload=OpacityLayers | 83.8 ms (0.62x) |
| Throughput | Workers=16, Workload=WindowFrame | 81.1 ms (2.19x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 133 ms (1.79x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 157 ms (1.72x) |
| Throughput | Workers=2, Workload=DataGrid | 11.5 ms (1.23x) |
| Throughput | Workers=2, Workload=DrawScene | 3.3 ms (0.50x) |
| Throughput | Workers=2, Workload=Effects | 19.6 ms (1.94x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 35.1 ms (0.99x) |
| Throughput | Workers=2, Workload=OpacityLayers | 9.8 ms (0.55x) |
| Throughput | Workers=2, Workload=WindowFrame | 4.6 ms (0.81x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 20.9 ms (1.71x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 26.0 ms (1.60x) |
| Throughput | Workers=4, Workload=DataGrid | 42.3 ms (2.85x) |
| Throughput | Workers=4, Workload=DrawScene | 11.0 ms (1.28x) |
| Throughput | Workers=4, Workload=Effects | 42.0 ms (2.03x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 67.7 ms (1.18x) |
| Throughput | Workers=4, Workload=OpacityLayers | 18.9 ms (0.74x) |
| Throughput | Workers=4, Workload=WindowFrame | 20.3 ms (1.98x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 35.7 ms (1.63x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 42.6 ms (1.87x) |
| Throughput | Workers=8, Workload=DataGrid | 85.1 ms (3.64x) |
| Throughput | Workers=8, Workload=Effects | 86.2 ms (2.47x) |
| Throughput | Workers=8, Workload=OpacityLayers | 47.4 ms (1.11x) |
| Throughput | Workers=8, Workload=WindowFrame | 30.9 ms (1.79x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 63.3 ms (1.11x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 63.0 ms (1.38x) |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 289 ms | 2.7 ms | 8.1 KB | 1.57 |  |
| - | SkiaSharp TargetSize | 205 ms | 4.2 ms | 7.8 KB | 1.11 |  |
| - | SDM gpu | 183 ms | 13.0 ms | 29.4 MB | 0.99 |  |
| - | SDM main | 185 ms | 1.7 ms | 29.4 MB | 1.00 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 18.2 ms | 406 us | 460 B | 1.57 |  |
| Image=adobergb-icc.jpg, Quality=100 | SDM gpu | 17.3 ms | 1.2 ms | 5.0 MB | 1.50 |  |
| Image=adobergb-icc.jpg, Quality=100 | SDM main | 11.6 ms | 244 us | 5.0 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 10.3 ms | 147 us | 419 B | 1.23 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM gpu | 9.6 ms | 549 us | 4.9 MB | 1.15 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM main | 8.4 ms | 288 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 13.1 ms | 339 us | 455 B | 1.18 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM gpu | 10.7 ms | 225 us | 4.9 MB | 0.97 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM main | 11.1 ms | 844 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 31.2 ms | 913 us | 980 B | 1.60 |  |
| Image=cmyk.jpg, Quality=100 | SDM gpu | 18.1 ms | 177 us | 5.0 MB | 0.93 |  |
| Image=cmyk.jpg, Quality=100 | SDM main | 19.5 ms | 893 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 13.2 ms | 144 us | 527 B | 1.24 |  |
| Image=cmyk.jpg, Quality=75 | SDM gpu | 11.7 ms | 342 us | 4.9 MB | 1.11 |  |
| Image=cmyk.jpg, Quality=75 | SDM main | 10.6 ms | 526 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 16.7 ms | 470 us | 494 B | 1.29 |  |
| Image=cmyk.jpg, Quality=90 | SDM gpu | 14.3 ms | 416 us | 5.0 MB | 1.11 |  |
| Image=cmyk.jpg, Quality=90 | SDM main | 12.9 ms | 490 us | 5.0 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 119 ms | 2.3 ms | 1.9 KB | 1.33 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM gpu | 102 ms | 5.9 ms | 30.8 MB | 1.13 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM main | 89.9 ms | 3.8 ms | 30.8 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 76.3 ms | 4.0 ms | 868 B | 1.20 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM gpu | 68.7 ms | 6.5 ms | 30.8 MB | 1.08 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM main | 63.7 ms | 1.5 ms | 30.8 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 114 ms | 5.1 ms | 1.5 KB | 1.17 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM gpu | 81.5 ms | 2.0 ms | 30.8 MB | 0.83 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM main | 98.0 ms | 7.8 ms | 30.8 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 240 ms | 6.4 ms | 1.9 KB | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM gpu | 200 ms | 6.4 ms | 60.9 MB | 0.84 |  |
| Image=large.jpg, Quality=100 | SDM main | 239 ms | 15.5 ms | 60.9 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 137 ms | 5.6 ms | 1.4 KB | 1.26 |  |
| Image=large.jpg, Quality=75 | SDM gpu | 156 ms | 14.4 ms | 60.9 MB | 1.44 |  |
| Image=large.jpg, Quality=75 | SDM main | 109 ms | 2.9 ms | 60.9 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 194 ms | 4.6 ms | 1.9 KB | 1.28 |  |
| Image=large.jpg, Quality=90 | SDM gpu | 164 ms | 5.4 ms | 60.9 MB | 1.08 |  |
| Image=large.jpg, Quality=90 | SDM main | 152 ms | 5.5 ms | 60.9 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.7 ms | 419 us | 631 B | 0.73 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM gpu | 20.4 ms | 730 us | 8.1 MB | 0.69 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM main | 29.5 ms | 883 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 14.1 ms | 844 us | 627 B | 0.82 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM gpu | 17.7 ms | 811 us | 8.1 MB | 1.03 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM main | 17.1 ms | 484 us | 8.2 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 16.6 ms | 544 us | 475 B | 0.75 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM gpu | 19.3 ms | 692 us | 8.2 MB | 0.88 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM main | 22.0 ms | 649 us | 8.2 MB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 4.4 ms | 266 us | 377 B | 1.17 |  |
| Image=small-444.jpg, Quality=100 | SDM gpu | 4.7 ms | 604 us | 917.8 KB | 1.26 |  |
| Image=small-444.jpg, Quality=100 | SDM main | 3.8 ms | 35.3 us | 917.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.1 ms | 37.1 us | 355 B | 0.81 |  |
| Image=small-444.jpg, Quality=75 | SDM gpu | 2.8 ms | 61.5 us | 919.6 KB | 1.07 |  |
| Image=small-444.jpg, Quality=75 | SDM main | 2.6 ms | 122 us | 916.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.8 ms | 54.4 us | 369 B | 0.96 |  |
| Image=small-444.jpg, Quality=90 | SDM gpu | 2.8 ms | 125 us | 917.9 KB | 0.96 |  |
| Image=small-444.jpg, Quality=90 | SDM main | 2.9 ms | 38.8 us | 919.9 KB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 16.1 ms | 823 us | 549 B | 1.08 |  |
| Image=ycck.jpg, Quality=100 | SDM gpu | 19.6 ms | 2.3 ms | 4.9 MB | 1.31 |  |
| Image=ycck.jpg, Quality=100 | SDM main | 14.9 ms | 596 us | 5.0 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 8.0 ms | 250 us | 423 B | 0.80 |  |
| Image=ycck.jpg, Quality=75 | SDM gpu | 9.5 ms | 185 us | 4.9 MB | 0.95 |  |
| Image=ycck.jpg, Quality=75 | SDM main | 10.0 ms | 256 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 10.0 ms | 355 us | 478 B | 0.85 |  |
| Image=ycck.jpg, Quality=90 | SDM gpu | 13.2 ms | 464 us | 4.9 MB | 1.13 |  |
| Image=ycck.jpg, Quality=90 | SDM main | 11.7 ms | 668 us | 4.9 MB | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 180 ms | 14.6 ms | 1.5 KB | 0.88 |  |
| - | SDM gpu | 208 ms | 14.3 ms | 155.7 MB | 1.02 |  |
| - | SDM main | 204 ms | 8.0 ms | 155.7 MB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SkiaSharp | 25.1 ms | 1.4 ms | 0 B | 1.45 |  |
| Case=all-states | SDM gpu | 20.8 ms | 1.4 ms | 0 B | 1.21 |  |
| Case=all-states | SDM main | 17.3 ms | 653 us | 0 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 262 us | 4.7 us | 2 B | 0.83 |  |
| Case=mississippi | SDM gpu | 321 us | 5.9 us | 2 B | 1.02 |  |
| Case=mississippi | SDM main | 315 us | 11.3 us | 2 B | 1.00 |  |
| Case=utah | SkiaSharp | 188 us | 3.8 us | 0 B | 0.53 |  |
| Case=utah | SDM gpu | 343 us | 15.3 us | 0 B | 0.97 |  |
| Case=utah | SDM main | 353 us | 13.7 us | 2 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SkiaSharp | 354 us | 27.1 us | 4.1 KB | 0.69 |  |
| Case=Decorated | SDM gpu | 441 us | 27.8 us | 1.2 KB | 0.86 |  |
| Case=Decorated | SDM main | 512 us | 16.6 us | 1.2 KB | 1.00 |  |
| Case=Outlined | SkiaSharp | 10.4 ms | 126 us | 2.2 KB | 0.58 |  |
| Case=Outlined | SDM gpu | 20.1 ms | 1.3 ms | 2.7 MB | 1.13 |  |
| Case=Outlined | SDM main | 17.9 ms | 554 us | 2.7 MB | 1.00 |  |
| Case=Plain | SkiaSharp | 226 us | 11.8 us | 4.1 KB | 0.61 |  |
| Case=Plain | SDM gpu | 351 us | 3.2 us | 3 B | 0.95 |  |
| Case=Plain | SDM main | 368 us | 10.8 us | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 204 us | 4.3 us | 4.1 KB | 0.47 |  |
| Case=RepeatedGlyphs | SDM gpu | 312 us | 5.1 us | 0 B | 0.72 |  |
| Case=RepeatedGlyphs | SDM main | 434 us | 15.8 us | 0 B | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SkiaSharp | 3.1 ms | 29.6 us | 16.4 KB | 0.50 |  |
| Case=DrawBeziers | SDM gpu | 6.0 ms | 169 us | 0 B | 0.96 |  |
| Case=DrawBeziers | SDM main | 6.2 ms | 369 us | 0 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 690 us | 16.8 us | 7.0 KB | 0.71 |  |
| Case=DrawPolygon | SDM gpu | 896 us | 21.3 us | 5 B | 0.92 |  |
| Case=DrawPolygon | SDM main | 977 us | 43.0 us | 5 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 9.6 ms | 655 us | 60 B | 0.95 |  |
| Case=EllipseStressTest | SDM gpu | 10.4 ms | 184 us | 60 B | 1.04 |  |
| Case=EllipseStressTest | SDM main | 10.1 ms | 162 us | 64 B | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.9 ms | 40.3 us | 842 B | 0.97 |  |
| Case=FillPathGradientBrush | SDM gpu | 2.2 ms | 15.2 us | 6.4 KB | 1.11 |  |
| Case=FillPathGradientBrush | SDM main | 1.9 ms | 7.9 us | 6.4 KB | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 563 us | 1.5 us | 4 B | 1.08 |  |
| Case=FillRectangle | SDM gpu | 467 us | 328 ns | 20 B | 0.89 |  |
| Case=FillRectangle | SDM main | 523 us | 22.0 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 382 us | 5.6 us | 194 B | 1.91 |  |
| Case=FillWithPattern | SDM gpu | 181 us | 8.1 us | 409 B | 0.90 |  |
| Case=FillWithPattern | SDM main | 200 us | 6.0 us | 409 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 25.0 ms | 663 us | 88 B | 1.43 |  |
| - | SDM gpu | 21.0 ms | 941 us | 256.1 KB | 1.20 |  |
| - | SDM main | 17.5 ms | 195 us | 256.1 KB | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SkiaSharp | 3.2 ms | 90.9 us | 17.1 KB | 0.66 | worst frame 8.69 ms, p99 4.27 ms, over 371 frames |
| Case=AnimationTick | SDM gpu | 3.6 ms | 114 us | 166.0 KB | 0.75 | worst frame 11.22 ms, p99 11.22 ms, over 88 frames |
| Case=AnimationTick | SDM main | 4.8 ms | 88.4 us | 159.7 KB | 1.00 | worst frame 8.14 ms, p99 8.06 ms, over 105 frames |
| Case=DataGrid | SkiaSharp | 2.0 ms | 15.2 us | 81.3 KB | 0.21 |  |
| Case=DataGrid | SDM gpu | 7.1 ms | 478 us | 327.7 KB | 0.74 |  |
| Case=DataGrid | SDM main | 9.6 ms | 588 us | 328.7 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 111 us | 2.2 us | 2.8 KB | 0.41 |  |
| Case=DirtyRegion | SDM gpu | 231 us | 5.1 us | 22.6 KB | 0.85 |  |
| Case=DirtyRegion | SDM main | 272 us | 14.1 us | 22.6 KB | 1.00 |  |
| Case=Effects | SkiaSharp | 16.7 ms | 275 us | 17.1 KB | 1.81 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SDM gpu | 8.0 ms | 98.7 us | 525.2 KB | 0.87 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM main | 9.2 ms | 226 us | 734.9 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=OpacityLayers | SkiaSharp | 7.1 ms | 178 us | 5.7 KB | 0.55 |  |
| Case=OpacityLayers | SDM gpu | 9.6 ms | 182 us | 211.6 KB | 0.74 |  |
| Case=OpacityLayers | SDM main | 13.0 ms | 144 us | 216.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.3 ms | 22.2 us | 17.1 KB | 0.75 |  |
| Case=WindowFrame-1080p | SDM gpu | 4.7 ms | 300 us | 134.3 KB | 1.08 |  |
| Case=WindowFrame-1080p | SDM main | 4.4 ms | 36.9 us | 138.3 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 13.8 ms | 322 us | 17.2 KB | 1.43 |  |
| Case=WindowFrame-4K | SDM gpu | 7.9 ms | 147 us | 138.3 KB | 0.82 |  |
| Case=WindowFrame-4K | SDM main | 9.7 ms | 176 us | 153.7 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 5.8 ms | 89.3 us | 17.1 KB | 0.93 |  |
| Case=WindowFrameZoom-1.25 | SDM gpu | 4.6 ms | 120 us | 130.8 KB | 0.74 |  |
| Case=WindowFrameZoom-1.25 | SDM main | 6.3 ms | 331 us | 130.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.7 ms | 86.2 us | 17.1 KB | 1.19 |  |
| Case=WindowFrameZoom-1.5 | SDM gpu | 6.3 ms | 155 us | 130.8 KB | 0.87 |  |
| Case=WindowFrameZoom-1.5 | SDM main | 7.3 ms | 304 us | 131.0 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 17.3 ms | 403 us | 17.1 KB | 1.53 |  |
| Case=WindowFrameZoom-2.0 | SDM gpu | 9.8 ms | 169 us | 68.8 KB | 0.87 |  |
| Case=WindowFrameZoom-2.0 | SDM main | 11.3 ms | 324 us | 68.8 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SkiaSharp | 321 us | 4.2 us | 184 B | 3.72 |  |
| Case=Crop | SDM gpu | 88.4 us | 3.0 us | 288 B | 1.03 |  |
| Case=Crop | SDM main | 86.2 us | 962 ns | 288 B | 1.00 |  |
| Case=Resize | SkiaSharp | 2.9 ms | 2.7 us | 207 B | 0.24 |  |
| Case=Resize | SDM gpu | 12.7 ms | 368 us | 236.7 KB | 1.04 |  |
| Case=Resize | SDM main | 12.2 ms | 1.7 ms | 199.2 KB | 1.00 |  |
| Case=Rotate | SkiaSharp | 11.1 ms | 215 us | 272 B | 0.67 |  |
| Case=Rotate | SDM gpu | 16.1 ms | 449 us | 1.7 KB | 0.98 |  |
| Case=Rotate | SDM main | 16.5 ms | 289 us | 1.7 KB | 1.00 |  |
| Case=Skew | SkiaSharp | 9.1 ms | 34.2 us | 332 B | 0.64 |  |
| Case=Skew | SDM gpu | 17.4 ms | 775 us | 1.5 KB | 1.22 |  |
| Case=Skew | SDM main | 14.3 ms | 457 us | 1.7 KB | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 70.3 ms | 294 us | 376 B |  |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SkiaSharp | 2.6 ms | 179 us | 81.3 KB | 0.45 |  |
| Workers=1, Workload=DataGrid | SDM gpu | 5.9 ms | 115 us | 359.5 KB | 1.03 |  |
| Workers=1, Workload=DataGrid | SDM main | 5.7 ms | 50.2 us | 353.9 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 4.2 ms | 315 us | 8.3 KB | 0.95 |  |
| Workers=1, Workload=DrawScene | SDM gpu | 4.1 ms | 109 us | 39 B | 0.91 |  |
| Workers=1, Workload=DrawScene | SDM main | 4.5 ms | 117 us | 36 B | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 17.8 ms | 1.1 ms | 17.1 KB | 1.88 |  |
| Workers=1, Workload=Effects | SDM gpu | 10.1 ms | 666 us | 685.4 KB | 1.07 |  |
| Workers=1, Workload=Effects | SDM main | 9.5 ms | 840 us | 866.8 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 28.2 ms | 138 us | 2.7 KB | 0.91 |  |
| Workers=1, Workload=LoadResizeSave | SDM gpu | 32.9 ms | 124 us | 1.0 MB | 1.07 |  |
| Workers=1, Workload=LoadResizeSave | SDM main | 30.9 ms | 182 us | 1.0 MB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 6.2 ms | 106 us | 5.6 KB | 0.52 |  |
| Workers=1, Workload=OpacityLayers | SDM gpu | 9.4 ms | 84.0 us | 209.4 KB | 0.79 |  |
| Workers=1, Workload=OpacityLayers | SDM main | 11.8 ms | 119 us | 216.8 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.6 ms | 107 us | 17.1 KB | 0.95 |  |
| Workers=1, Workload=WindowFrame | SDM gpu | 3.9 ms | 45.8 us | 134.3 KB | 1.03 |  |
| Workers=1, Workload=WindowFrame | SDM main | 3.8 ms | 25.1 us | 134.3 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 13.9 ms | 135 us | 17.2 KB | 1.53 |  |
| Workers=1, Workload=WindowFrame4K | SDM gpu | 7.5 ms | 134 us | 153.6 KB | 0.82 |  |
| Workers=1, Workload=WindowFrame4K | SDM main | 9.1 ms | 9.2 us | 151.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 14.5 ms | 108 us | 17.2 KB | 1.34 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM gpu | 8.2 ms | 69.8 us | 68.8 KB | 0.76 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM main | 10.8 ms | 132 us | 68.8 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 194 ms | 19.6 ms | 1.3 MB | 4.53 |  |
| Workers=16, Workload=DataGrid | SDM gpu | 48.9 ms | 5.1 ms | 6.1 MB | 1.14 |  |
| Workers=16, Workload=DataGrid | SDM main | 42.9 ms | 2.5 ms | 6.1 MB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 163 ms | 7.6 ms | 275.1 KB | 2.25 |  |
| Workers=16, Workload=Effects | SDM gpu | 76.4 ms | 9.0 ms | 53.3 MB | 1.05 |  |
| Workers=16, Workload=Effects | SDM main | 72.7 ms | 1.6 ms | 53.2 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 83.8 ms | 6.8 ms | 90.0 KB | 0.62 |  |
| Workers=16, Workload=OpacityLayers | SDM gpu | 59.0 ms | 2.8 ms | 6.8 MB | 0.44 |  |
| Workers=16, Workload=OpacityLayers | SDM main | 135 ms | 3.7 ms | 6.8 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 81.1 ms | 11.2 ms | 274.2 KB | 2.19 |  |
| Workers=16, Workload=WindowFrame | SDM gpu | 24.0 ms | 573 us | 3.0 MB | 0.65 |  |
| Workers=16, Workload=WindowFrame | SDM main | 37.0 ms | 3.3 ms | 3.5 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 133 ms | 5.5 ms | 274.7 KB | 1.79 |  |
| Workers=16, Workload=WindowFrame4K | SDM gpu | 63.0 ms | 3.0 ms | 5.0 MB | 0.85 |  |
| Workers=16, Workload=WindowFrame4K | SDM main | 74.1 ms | 4.8 ms | 5.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 157 ms | 20.4 ms | 274.7 KB | 1.72 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM gpu | 73.5 ms | 969 us | 1.1 MB | 0.81 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM main | 91.0 ms | 6.0 ms | 1.1 MB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 11.5 ms | 429 us | 162.5 KB | 1.23 |  |
| Workers=2, Workload=DataGrid | SDM gpu | 6.7 ms | 97.5 us | 661.8 KB | 0.72 |  |
| Workers=2, Workload=DataGrid | SDM main | 9.4 ms | 46.8 us | 685.3 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.3 ms | 19.1 us | 16.6 KB | 0.50 |  |
| Workers=2, Workload=DrawScene | SDM gpu | 5.1 ms | 41.4 us | 48 B | 0.78 |  |
| Workers=2, Workload=DrawScene | SDM main | 6.5 ms | 371 us | 72 B | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 19.6 ms | 377 us | 34.2 KB | 1.94 |  |
| Workers=2, Workload=Effects | SDM gpu | 12.8 ms | 135 us | 1.3 MB | 1.27 |  |
| Workers=2, Workload=Effects | SDM main | 10.1 ms | 94.8 us | 1.4 MB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 35.1 ms | 1.8 ms | 5.1 KB | 0.99 |  |
| Workers=2, Workload=LoadResizeSave | SDM gpu | 46.2 ms | 1.9 ms | 2.0 MB | 1.30 |  |
| Workers=2, Workload=LoadResizeSave | SDM main | 35.5 ms | 291 us | 2.0 MB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 9.8 ms | 270 us | 11.3 KB | 0.55 |  |
| Workers=2, Workload=OpacityLayers | SDM gpu | 15.6 ms | 179 us | 439.9 KB | 0.87 |  |
| Workers=2, Workload=OpacityLayers | SDM main | 17.9 ms | 223 us | 457.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 4.6 ms | 411 us | 34.2 KB | 0.81 |  |
| Workers=2, Workload=WindowFrame | SDM gpu | 6.2 ms | 187 us | 289.0 KB | 1.09 |  |
| Workers=2, Workload=WindowFrame | SDM main | 5.6 ms | 266 us | 276.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 20.9 ms | 948 us | 34.3 KB | 1.71 |  |
| Workers=2, Workload=WindowFrame4K | SDM gpu | 13.1 ms | 356 us | 322.1 KB | 1.07 |  |
| Workers=2, Workload=WindowFrame4K | SDM main | 12.2 ms | 319 us | 316.4 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 26.0 ms | 748 us | 34.4 KB | 1.60 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM gpu | 19.0 ms | 359 us | 137.6 KB | 1.17 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM main | 16.2 ms | 591 us | 137.5 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 42.3 ms | 771 us | 325.2 KB | 2.85 |  |
| Workers=4, Workload=DataGrid | SDM gpu | 20.9 ms | 1.4 ms | 1.4 MB | 1.41 |  |
| Workers=4, Workload=DataGrid | SDM main | 14.8 ms | 1.1 ms | 1.3 MB | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 11.0 ms | 712 us | 33.2 KB | 1.28 |  |
| Workers=4, Workload=DrawScene | SDM gpu | 11.6 ms | 512 us | 0 B | 1.35 |  |
| Workers=4, Workload=DrawScene | SDM main | 8.6 ms | 213 us | 72 B | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 42.0 ms | 1.1 ms | 68.5 KB | 2.03 |  |
| Workers=4, Workload=Effects | SDM gpu | 23.7 ms | 770 us | 4.7 MB | 1.14 |  |
| Workers=4, Workload=Effects | SDM main | 20.7 ms | 840 us | 4.4 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 67.7 ms | 855 us | 11.6 KB | 1.18 |  |
| Workers=4, Workload=LoadResizeSave | SDM gpu | 111 ms | 3.6 ms | 6.7 MB | 1.93 |  |
| Workers=4, Workload=LoadResizeSave | SDM main | 57.4 ms | 2.6 ms | 4.1 MB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 18.9 ms | 505 us | 22.6 KB | 0.74 |  |
| Workers=4, Workload=OpacityLayers | SDM gpu | 25.9 ms | 1.3 ms | 1.2 MB | 1.02 |  |
| Workers=4, Workload=OpacityLayers | SDM main | 25.4 ms | 658 us | 1.0 MB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 20.3 ms | 1.0 ms | 68.5 KB | 1.98 |  |
| Workers=4, Workload=WindowFrame | SDM gpu | 9.9 ms | 244 us | 622.9 KB | 0.96 |  |
| Workers=4, Workload=WindowFrame | SDM main | 10.3 ms | 576 us | 600.8 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 35.7 ms | 690 us | 68.7 KB | 1.63 |  |
| Workers=4, Workload=WindowFrame4K | SDM gpu | 18.9 ms | 312 us | 675.3 KB | 0.86 |  |
| Workers=4, Workload=WindowFrame4K | SDM main | 21.9 ms | 714 us | 723.9 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 42.6 ms | 1.9 ms | 68.7 KB | 1.87 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM gpu | 23.5 ms | 1.1 ms | 275.0 KB | 1.03 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM main | 22.8 ms | 789 us | 275.1 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 85.1 ms | 5.3 ms | 650.5 KB | 3.64 |  |
| Workers=8, Workload=DataGrid | SDM gpu | 20.5 ms | 1.8 ms | 2.8 MB | 0.88 |  |
| Workers=8, Workload=DataGrid | SDM main | 23.4 ms | 2.0 ms | 2.8 MB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 86.2 ms | 15.2 ms | 137.1 KB | 2.47 |  |
| Workers=8, Workload=Effects | SDM gpu | 37.4 ms | 1.8 ms | 13.3 MB | 1.07 |  |
| Workers=8, Workload=Effects | SDM main | 34.9 ms | 559 us | 13.8 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 47.4 ms | 416 us | 45.2 KB | 1.11 |  |
| Workers=8, Workload=OpacityLayers | SDM gpu | 31.7 ms | 1.8 ms | 2.4 MB | 0.74 |  |
| Workers=8, Workload=OpacityLayers | SDM main | 42.8 ms | 2.3 ms | 2.4 MB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 30.9 ms | 3.5 ms | 137.1 KB | 1.79 |  |
| Workers=8, Workload=WindowFrame | SDM gpu | 15.6 ms | 1.1 ms | 1.3 MB | 0.90 |  |
| Workers=8, Workload=WindowFrame | SDM main | 17.3 ms | 2.8 ms | 1.4 MB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 63.3 ms | 2.9 ms | 137.3 KB | 1.11 |  |
| Workers=8, Workload=WindowFrame4K | SDM gpu | 34.1 ms | 993 us | 1.7 MB | 0.60 |  |
| Workers=8, Workload=WindowFrame4K | SDM main | 57.2 ms | 6.1 ms | 1.7 MB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 63.0 ms | 1.3 ms | 137.3 KB | 1.38 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM gpu | 42.8 ms | 2.8 ms | 549.9 KB | 0.93 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM main | 45.8 ms | 1.8 ms | 549.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SkiaSharp | 392 | 174 | 94.6 | 0.44x | 0.24x | 81.3 KB | 81.3 KB | 0.35x |  |
| DataGrid | SDM main | 176 | 214 | 270 | 1.21x | 1.53x | 353.9 KB | 341.1 KB | 1.00x |  |
| DataGrid | SDM gpu | 171 | 299 | 192 | 1.75x | 1.12x | 359.5 KB | 346.5 KB | 0.71x |  |
| DrawScene | SkiaSharp | 237 | 611 | 364 | 2.58x | 1.54x | 8.3 KB | 8.3 KB | 0.78x |  |
| DrawScene | SDM main | 225 | 306 | 468 | 1.36x | 2.08x | 36 B | 18 B | 1.00x |  |
| DrawScene | SDM gpu | 246 | 390 | 346 | 1.59x | 1.41x | 39 B | 0 B | 0.74x |  |
| Effects | SkiaSharp | 56.2 | 102 | 95.3 | 1.81x | 1.69x | 17.1 KB | 17.1 KB | 0.49x |  |
| Effects | SDM main | 106 | 198 | 193 | 1.87x | 1.83x | 866.8 KB | 1.1 MB | 1.00x |  |
| Effects | SDM gpu | 99.2 | 156 | 169 | 1.57x | 1.70x | 685.4 KB | 1.2 MB | 0.87x |  |
| LoadResizeSave | SkiaSharp | 35.5 | 57.0 | 59.1 | 1.60x | 1.66x | 2.7 KB | 2.9 KB | 0.85x |  |
| LoadResizeSave | SDM main | 32.4 | 56.4 | 69.7 | 1.74x | 2.15x | 1.0 MB | 1.0 MB | 1.00x |  |
| LoadResizeSave | SDM gpu | 30.4 | 43.3 | 36.1 | 1.42x | 1.19x | 1.0 MB | 1.7 MB | 0.52x |  |
| OpacityLayers | SkiaSharp | 162 | 204 | 212 | 1.26x | 1.31x | 5.6 KB | 5.7 KB | 1.34x |  |
| OpacityLayers | SDM main | 84.6 | 112 | 158 | 1.32x | 1.86x | 216.8 KB | 262.7 KB | 1.00x |  |
| OpacityLayers | SDM gpu | 107 | 128 | 154 | 1.21x | 1.45x | 209.4 KB | 305.4 KB | 0.98x |  |
| WindowFrame | SkiaSharp | 278 | 437 | 197 | 1.57x | 0.71x | 17.1 KB | 17.1 KB | 0.51x |  |
| WindowFrame | SDM main | 265 | 355 | 389 | 1.34x | 1.47x | 134.3 KB | 150.2 KB | 1.00x |  |
| WindowFrame | SDM gpu | 258 | 325 | 406 | 1.26x | 1.57x | 134.3 KB | 155.7 KB | 1.04x |  |
| WindowFrame4K | SkiaSharp | 71.8 | 95.7 | 112 | 1.33x | 1.56x | 17.2 KB | 17.2 KB | 0.61x |  |
| WindowFrame4K | SDM main | 110 | 163 | 183 | 1.49x | 1.66x | 151.9 KB | 181.0 KB | 1.00x |  |
| WindowFrame4K | SDM gpu | 134 | 153 | 211 | 1.14x | 1.58x | 153.6 KB | 168.8 KB | 1.16x |  |
| WindowFrameZoom2 | SkiaSharp | 69.1 | 76.9 | 94.0 | 1.11x | 1.36x | 17.2 KB | 17.2 KB | 0.53x |  |
| WindowFrameZoom2 | SDM main | 92.6 | 123 | 176 | 1.33x | 1.90x | 68.8 KB | 68.8 KB | 1.00x |  |
| WindowFrameZoom2 | SDM gpu | 121 | 105 | 170 | 0.87x | 1.40x | 68.8 KB | 68.8 KB | 0.97x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SkiaSharp | 278 | 437 | 197 | 259 | 197 | 79% | 18% | 12% | 4% |
| WindowFrame | SDM gpu | 258 | 325 | 406 | 512 | 665 | 63% | 39% | 25% | 16% |
| WindowFrame | SDM main | 265 | 355 | 389 | 463 | 432 | 67% | 37% | 22% | 10% |
| WindowFrame4K | SkiaSharp | 71.8 | 95.7 | 112 | 126 | 120 | 67% | 39% | 22% | 10% |
| WindowFrame4K | SDM gpu | 134 | 153 | 211 | 234 | 254 | 57% | 39% | 22% | 12% |
| WindowFrame4K | SDM main | 110 | 163 | 183 | 140 | 216 | 74% | 42% | 16% | 12% |
| WindowFrameZoom2 | SkiaSharp | 69.1 | 76.9 | 94.0 | 127 | 102 | 56% | 34% | 23% | 9% |
| WindowFrameZoom2 | SDM gpu | 121 | 105 | 170 | 187 | 218 | 43% | 35% | 19% | 11% |
| WindowFrameZoom2 | SDM main | 92.6 | 123 | 176 | 175 | 176 | 67% | 47% | 24% | 12% |
| DataGrid | SkiaSharp | 392 | 174 | 94.6 | 94.0 | 82.5 | 22% | 6% | 3% | 1% |
| DataGrid | SDM gpu | 171 | 299 | 192 | 389 | 327 | 88% | 28% | 29% | 12% |
| DataGrid | SDM main | 176 | 214 | 270 | 342 | 373 | 61% | 38% | 24% | 13% |
| OpacityLayers | SkiaSharp | 162 | 204 | 212 | 169 | 191 | 63% | 33% | 13% | 7% |
| OpacityLayers | SDM gpu | 107 | 128 | 154 | 253 | 271 | 60% | 36% | 30% | 16% |
| OpacityLayers | SDM main | 84.6 | 112 | 158 | 187 | 118 | 66% | 47% | 28% | 9% |
| Effects | SkiaSharp | 56.2 | 102 | 95.3 | 92.8 | 97.9 | 91% | 42% | 21% | 11% |
| Effects | SDM gpu | 99.2 | 156 | 169 | 214 | 209 | 79% | 43% | 27% | 13% |
| Effects | SDM main | 106 | 198 | 193 | 229 | 220 | 94% | 46% | 27% | 13% |
| DrawScene | SkiaSharp | 237 | 611 | 364 |  |  | 129% | 38% |  |  |
| DrawScene | SDM gpu | 246 | 390 | 346 |  |  | 79% | 35% |  |  |
| DrawScene | SDM main | 225 | 306 | 468 |  |  | 68% | 52% |  |  |
| LoadResizeSave | SkiaSharp | 35.5 | 57.0 | 59.1 |  |  | 80% | 42% |  |  |
| LoadResizeSave | SDM gpu | 30.4 | 43.3 | 36.1 |  |  | 71% | 30% |  |  |
| LoadResizeSave | SDM main | 32.4 | 56.4 | 69.7 |  |  | 87% | 54% |  |  |
