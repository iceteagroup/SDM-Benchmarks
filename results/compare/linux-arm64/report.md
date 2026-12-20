# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM main (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC and Impeller are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  de283b7e783d7c5f6076e68e3da1679556cd2994
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/50670353859
machine: Neoverse-V3, 4 cores, Linux (aarch64)
sdm:     baseline 'SDM main' and 'SDM gpu' (ref main: 5d24eff;ref gpu: 12bbd09)
dotnet:  11.0.101
```

## Overview

| Suite | Case | SkiaSharp |
|---|---|---:|
| LoadResizeSave | - | 402 ms (1.72x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.0 ms (0.97x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.6 ms (0.77x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.2 ms (0.85x) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 20.0 ms (1.21x) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.1 ms (0.85x) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.3 ms (0.94x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 96.2 ms (1.07x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 59.6 ms (0.83x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 73.8 ms (0.93x) |
| JpegEncode | Image=large.jpg, Quality=100 | 190 ms (1.09x) |
| JpegEncode | Image=large.jpg, Quality=75 | 118 ms (0.87x) |
| JpegEncode | Image=large.jpg, Quality=90 | 146 ms (0.95x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.5 ms (0.99x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 13.9 ms (0.79x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 16.8 ms (0.83x) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.5 ms (1.11x) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.9 ms (0.86x) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.3 ms (0.94x) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 14.8 ms (1.00x) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 8.7 ms (0.76x) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 10.4 ms (0.86x) |
| JpegDecode | - | 169 ms (0.90x) |
| FillPolygon | Case=all-states | 13.6 ms (1.30x) |
| FillPolygon | Case=mississippi | 187 us (0.82x) |
| FillPolygon | Case=utah | 185 us (0.78x) |
| DrawText | Case=Decorated | 369 us (1.11x) |
| DrawText | Case=Outlined | 10.3 ms (0.94x) |
| DrawText | Case=Plain | 281 us (0.96x) |
| DrawText | Case=RepeatedGlyphs | 333 us (1.05x) |
| DrawShapes | Case=DrawBeziers | 4.5 ms (1.02x) |
| DrawShapes | Case=DrawPolygon | 902 us (1.33x) |
| DrawShapes | Case=EllipseStressTest | 9.4 ms (0.93x) |
| DrawShapes | Case=FillPathGradientBrush | 2.4 ms (1.01x) |
| DrawShapes | Case=FillRectangle | 698 us (1.62x) |
| DrawShapes | Case=FillWithPattern | 2.6 ms (17.31x) |
| MapRender | - | 23.1 ms (1.78x) |
| UiFrame | Case=AnimationTick | 3.2 ms (0.78x) |
| UiFrame | Case=DataGrid | 2.1 ms (0.53x) |
| UiFrame | Case=DirtyRegion | 118 us (0.59x) |
| UiFrame | Case=Effects | 16.7 ms (3.12x) |
| UiFrame | Case=OpacityLayers | 11.7 ms (0.74x) |
| UiFrame | Case=WindowFrame-1080p | 3.1 ms (0.77x) |
| UiFrame | Case=WindowFrame-4K | 9.4 ms (0.93x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.2 ms (0.99x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.9 ms (1.00x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 11.2 ms (1.00x) |
| Processing | Case=Crop | failed |
| Processing | Case=Resize | failed |
| Processing | Case=Rotate | failed |
| Processing | Case=Skew | failed |
| GaussianBlur | - | failed |
| Throughput | Workers=1, Workload=DataGrid | 2.1 ms (0.54x) |
| Throughput | Workers=1, Workload=DrawScene | 3.7 ms (0.97x) |
| Throughput | Workers=1, Workload=Effects | 16.7 ms (3.11x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 32.2 ms (1.01x) |
| Throughput | Workers=1, Workload=OpacityLayers | 11.8 ms (0.76x) |
| Throughput | Workers=1, Workload=WindowFrame | 3.1 ms (0.77x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 9.6 ms (0.93x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 11.2 ms (1.01x) |
| Throughput | Workers=16, Workload=DataGrid | 16.5 ms (0.89x) |
| Throughput | Workers=16, Workload=Effects | 70.2 ms (1.79x) |
| Throughput | Workers=16, Workload=OpacityLayers | 51.4 ms (0.75x) |
| Throughput | Workers=16, Workload=WindowFrame | 14.8 ms (0.81x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 40.0 ms (0.88x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 48.2 ms (0.97x) |
| Throughput | Workers=2, Workload=DataGrid | 2.7 ms (0.65x) |
| Throughput | Workers=2, Workload=DrawScene | 3.8 ms (1.01x) |
| Throughput | Workers=2, Workload=Effects | 16.8 ms (2.14x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 31.8 ms (1.01x) |
| Throughput | Workers=2, Workload=OpacityLayers | 11.9 ms (0.76x) |
| Throughput | Workers=2, Workload=WindowFrame | 3.3 ms (0.78x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 9.6 ms (0.94x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 11.4 ms (1.02x) |
| Throughput | Workers=4, Workload=DataGrid | 4.0 ms (0.87x) |
| Throughput | Workers=4, Workload=DrawScene | 4.3 ms (0.93x) |
| Throughput | Workers=4, Workload=Effects | 17.1 ms (1.73x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 32.0 ms (0.96x) |
| Throughput | Workers=4, Workload=OpacityLayers | 12.1 ms (0.74x) |
| Throughput | Workers=4, Workload=WindowFrame | 3.8 ms (0.84x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 9.9 ms (0.89x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 12.2 ms (1.03x) |
| Throughput | Workers=8, Workload=DataGrid | 8.6 ms (0.98x) |
| Throughput | Workers=8, Workload=Effects | 35.7 ms (1.85x) |
| Throughput | Workers=8, Workload=OpacityLayers | 25.5 ms (0.72x) |
| Throughput | Workers=8, Workload=WindowFrame | 7.5 ms (0.78x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 22.1 ms (0.99x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 24.9 ms (0.95x) |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 402 ms | 334 us | 8.7 KB | 1.72 |  |
| - | SkiaSharp TargetSize | 241 ms | 124 us | 8.7 KB | 1.03 |  |
| - | SDM gpu | 232 ms | 123 us | 66.0 MB | 1.00 |  |
| - | SDM main | 233 ms | 351 us | 66.0 MB | 1.00 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 13.0 ms | 9.7 us | 344 B | 0.97 |  |
| Image=adobergb-icc.jpg, Quality=100 | SDM gpu | 13.4 ms | 2.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | SDM main | 13.4 ms | 2.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.6 ms | 5.9 us | 344 B | 0.77 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM gpu | 11.2 ms | 4.8 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM main | 11.2 ms | 7.6 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 10.2 ms | 10.2 us | 344 B | 0.85 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM gpu | 12.0 ms | 6.8 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM main | 12.0 ms | 9.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.0 ms | 29.5 us | 344 B | 1.21 |  |
| Image=cmyk.jpg, Quality=100 | SDM gpu | 16.5 ms | 8.0 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM main | 16.5 ms | 7.2 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.1 ms | 7.3 us | 344 B | 0.85 |  |
| Image=cmyk.jpg, Quality=75 | SDM gpu | 11.9 ms | 3.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM main | 11.9 ms | 4.6 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 12.3 ms | 10.1 us | 344 B | 0.94 |  |
| Image=cmyk.jpg, Quality=90 | SDM gpu | 13.0 ms | 3.7 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM main | 13.0 ms | 2.4 us | 4.9 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 96.2 ms | 16.4 us | 344 B | 1.07 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM gpu | 90.0 ms | 35.7 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM main | 90.0 ms | 38.2 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 59.6 ms | 90.3 us | 584 B | 0.83 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM gpu | 72.4 ms | 86.5 us | 30.6 MB | 1.01 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM main | 72.0 ms | 115 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 73.8 ms | 24.7 us | 344 B | 0.93 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM gpu | 79.1 ms | 64.0 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM main | 79.3 ms | 50.9 us | 30.6 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 190 ms | 136 us | 344 B | 1.09 |  |
| Image=large.jpg, Quality=100 | SDM gpu | 175 ms | 18.8 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM main | 175 ms | 45.1 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 118 ms | 38.2 us | 392 B | 0.87 |  |
| Image=large.jpg, Quality=75 | SDM gpu | 137 ms | 133 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM main | 136 ms | 85.0 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 146 ms | 120 us | 344 B | 0.95 |  |
| Image=large.jpg, Quality=90 | SDM gpu | 153 ms | 36.5 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM main | 153 ms | 68.5 us | 60.2 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.5 ms | 8.9 us | 481 B | 0.99 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM gpu | 21.8 ms | 5.7 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM main | 21.8 ms | 11.9 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 13.9 ms | 18.1 us | 344 B | 0.79 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM gpu | 17.5 ms | 8.6 us | 8.1 MB | 0.99 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM main | 17.6 ms | 24.9 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 16.8 ms | 28.0 us | 344 B | 0.83 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM gpu | 20.2 ms | 5.7 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM main | 20.2 ms | 10.8 us | 8.1 MB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.5 ms | 616 ns | 344 B | 1.11 |  |
| Image=small-444.jpg, Quality=100 | SDM gpu | 3.2 ms | 645 ns | 913.1 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM main | 3.2 ms | 233 ns | 913.1 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.9 ms | 457 ns | 344 B | 0.86 |  |
| Image=small-444.jpg, Quality=75 | SDM gpu | 2.2 ms | 330 ns | 913.1 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM main | 2.2 ms | 526 ns | 913.1 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.3 ms | 612 ns | 350 B | 0.94 |  |
| Image=small-444.jpg, Quality=90 | SDM gpu | 2.5 ms | 204 ns | 913.1 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM main | 2.5 ms | 950 ns | 913.1 KB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 14.8 ms | 6.5 us | 344 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM gpu | 14.8 ms | 9.9 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM main | 14.9 ms | 9.4 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 8.7 ms | 7.5 us | 344 B | 0.76 |  |
| Image=ycck.jpg, Quality=75 | SDM gpu | 11.5 ms | 20.4 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM main | 11.4 ms | 14.3 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 10.4 ms | 3.7 us | 344 B | 0.86 |  |
| Image=ycck.jpg, Quality=90 | SDM gpu | 12.1 ms | 2.7 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM main | 12.1 ms | 6.4 us | 4.9 MB | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 169 ms | 162 us | 1.5 KB | 0.90 |  |
| - | SDM gpu | 188 ms | 95.2 us | 10.1 MB | 1.00 |  |
| - | SDM main | 188 ms | 133 us | 10.1 MB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SkiaSharp | 13.6 ms | 4.3 us | 0 B | 1.30 |  |
| Case=all-states | SDM gpu | 10.4 ms | 5.1 us | 0 B | 1.00 |  |
| Case=all-states | SDM main | 10.4 ms | 36.3 us | 0 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 187 us | 722 ns | 0 B | 0.82 |  |
| Case=mississippi | SDM gpu | 228 us | 174 ns | 0 B | 1.00 |  |
| Case=mississippi | SDM main | 228 us | 103 ns | 0 B | 1.00 |  |
| Case=utah | SkiaSharp | 185 us | 297 ns | 0 B | 0.78 |  |
| Case=utah | SDM gpu | 232 us | 43 ns | 0 B | 0.98 |  |
| Case=utah | SDM main | 236 us | 32 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SkiaSharp | 369 us | 35 ns | 4.1 KB | 1.11 |  |
| Case=Decorated | SDM gpu | 319 us | 55 ns | 1.2 KB | 0.96 |  |
| Case=Decorated | SDM main | 332 us | 288 ns | 1.2 KB | 1.00 |  |
| Case=Outlined | SkiaSharp | 10.3 ms | 2.8 us | 2.2 KB | 0.94 |  |
| Case=Outlined | SDM gpu | 10.9 ms | 7.6 us | 2.2 MB | 0.99 |  |
| Case=Outlined | SDM main | 10.9 ms | 2.0 us | 2.2 MB | 1.00 |  |
| Case=Plain | SkiaSharp | 281 us | 105 ns | 4.1 KB | 0.96 |  |
| Case=Plain | SDM gpu | 292 us | 62 ns | 0 B | 0.99 |  |
| Case=Plain | SDM main | 294 us | 33 ns | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 333 us | 96 ns | 4.1 KB | 1.05 |  |
| Case=RepeatedGlyphs | SDM gpu | 315 us | 328 ns | 0 B | 0.99 |  |
| Case=RepeatedGlyphs | SDM main | 318 us | 305 ns | 0 B | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SkiaSharp | 4.5 ms | 2.6 us | 16.4 KB | 1.02 |  |
| Case=DrawBeziers | SDM gpu | 4.4 ms | 1.7 us | 0 B | 0.98 |  |
| Case=DrawBeziers | SDM main | 4.5 ms | 6.7 us | 0 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 902 us | 351 ns | 7.0 KB | 1.33 |  |
| Case=DrawPolygon | SDM gpu | 668 us | 310 ns | 0 B | 0.98 |  |
| Case=DrawPolygon | SDM main | 680 us | 384 ns | 0 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 9.4 ms | 4.4 us | 0 B | 0.93 |  |
| Case=EllipseStressTest | SDM gpu | 8.7 ms | 4.9 us | 0 B | 0.86 |  |
| Case=EllipseStressTest | SDM main | 10.1 ms | 1.5 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 202 ns | 832 B | 1.01 |  |
| Case=FillPathGradientBrush | SDM gpu | 2.3 ms | 143 ns | 6.4 KB | 0.96 |  |
| Case=FillPathGradientBrush | SDM main | 2.4 ms | 610 ns | 6.4 KB | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 698 us | 143 ns | 2 B | 1.62 |  |
| Case=FillRectangle | SDM gpu | 414 us | 241 ns | 0 B | 0.96 |  |
| Case=FillRectangle | SDM main | 430 us | 275 ns | 0 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 2.6 ms | 725 ns | 192 B | 17.31 |  |
| Case=FillWithPattern | SDM gpu | 152 us | 27 ns | 408 B | 1.01 |  |
| Case=FillWithPattern | SDM main | 151 us | 121 ns | 408 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 23.1 ms | 18.2 us | 88 B | 1.78 |  |
| - | SDM gpu | 12.9 ms | 16.2 us | 56 B | 0.99 |  |
| - | SDM main | 13.0 ms | 1.7 us | 56 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SkiaSharp | 3.2 ms | 2.3 us | 17.1 KB | 0.78 | worst frame 3.34 ms, p99 3.32 ms, over 385 frames |
| Case=AnimationTick | SDM gpu | 3.3 ms | 6.7 us | 127.7 KB | 0.81 | worst frame 3.59 ms, p99 3.54 ms, over 122 frames |
| Case=AnimationTick | SDM main | 4.1 ms | 2.2 us | 127.8 KB | 1.00 | worst frame 4.32 ms, p99 4.31 ms, over 114 frames |
| Case=DataGrid | SkiaSharp | 2.1 ms | 760 ns | 81.3 KB | 0.53 |  |
| Case=DataGrid | SDM gpu | 4.0 ms | 8.8 us | 315.1 KB | 1.01 |  |
| Case=DataGrid | SDM main | 4.0 ms | 1.2 us | 315.1 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 118 us | 8 ns | 2.8 KB | 0.59 |  |
| Case=DirtyRegion | SDM gpu | 186 us | 289 ns | 22.5 KB | 0.93 |  |
| Case=DirtyRegion | SDM main | 199 us | 28 ns | 22.5 KB | 1.00 |  |
| Case=Effects | SkiaSharp | 16.7 ms | 3.5 us | 17.0 KB | 3.12 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SDM gpu | 5.0 ms | 26.2 us | 142.3 KB | 0.94 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM main | 5.3 ms | 20.6 us | 142.4 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=OpacityLayers | SkiaSharp | 11.7 ms | 2.2 us | 5.6 KB | 0.74 |  |
| Case=OpacityLayers | SDM gpu | 10.4 ms | 2.3 us | 177.3 KB | 0.66 |  |
| Case=OpacityLayers | SDM main | 15.9 ms | 25.2 us | 177.3 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.1 ms | 2.3 us | 17.1 KB | 0.77 |  |
| Case=WindowFrame-1080p | SDM gpu | 3.2 ms | 14.6 us | 126.3 KB | 0.80 |  |
| Case=WindowFrame-1080p | SDM main | 4.0 ms | 2.4 us | 126.3 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 9.4 ms | 9.4 us | 17.2 KB | 0.93 |  |
| Case=WindowFrame-4K | SDM gpu | 6.9 ms | 7.4 us | 126.3 KB | 0.68 |  |
| Case=WindowFrame-4K | SDM main | 10.1 ms | 57.4 us | 126.3 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 5.2 ms | 5.0 us | 17.1 KB | 0.99 |  |
| Case=WindowFrameZoom-1.25 | SDM gpu | 3.9 ms | 10.9 us | 130.6 KB | 0.74 |  |
| Case=WindowFrameZoom-1.25 | SDM main | 5.2 ms | 3.5 us | 130.6 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.9 ms | 8.1 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM gpu | 5.1 ms | 38.5 us | 130.6 KB | 0.74 |  |
| Case=WindowFrameZoom-1.5 | SDM main | 7.0 ms | 13.6 us | 130.6 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 11.2 ms | 7.4 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM gpu | 7.7 ms | 10.4 us | 68.7 KB | 0.69 |  |
| Case=WindowFrameZoom-2.0 | SDM main | 11.2 ms | 19.2 us | 68.7 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Crop | SDM gpu | 75.8 us | 280 ns | 288 B | 0.91 |  |
| Case=Crop | SDM main | 83.2 us | 716 ns | 288 B | 1.00 |  |
| Case=Resize | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Resize | SDM gpu | 9.2 ms | 17.8 us | 130.7 KB | 0.98 |  |
| Case=Resize | SDM main | 9.3 ms | 18.7 us | 130.7 KB | 1.00 |  |
| Case=Rotate | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Rotate | SDM gpu | 17.9 ms | 37.2 us | 1.5 KB | 0.93 |  |
| Case=Rotate | SDM main | 19.2 ms | 38.8 us | 1.5 KB | 1.00 |  |
| Case=Skew | SkiaSharp | failed |  |  |  | failed: no result |
| Case=Skew | SDM gpu | 16.6 ms | 7.7 us | 1.7 KB | 0.93 |  |
| Case=Skew | SDM main | 17.8 ms | 15.3 us | 1.6 KB | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | failed |  |  |  | failed: no result |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM main | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SkiaSharp | 2.1 ms | 1.6 us | 81.3 KB | 0.54 |  |
| Workers=1, Workload=DataGrid | SDM gpu | 4.0 ms | 4.3 us | 315.3 KB | 0.99 |  |
| Workers=1, Workload=DataGrid | SDM main | 4.0 ms | 4.6 us | 315.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.7 ms | 4.0 us | 8.3 KB | 0.97 |  |
| Workers=1, Workload=DrawScene | SDM gpu | 3.2 ms | 2.3 us | 0 B | 0.85 |  |
| Workers=1, Workload=DrawScene | SDM main | 3.8 ms | 5.1 us | 0 B | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 16.7 ms | 8.0 us | 17.0 KB | 3.11 |  |
| Workers=1, Workload=Effects | SDM gpu | 5.2 ms | 69.9 us | 142.3 KB | 0.97 |  |
| Workers=1, Workload=Effects | SDM main | 5.4 ms | 12.2 us | 142.4 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 32.2 ms | 16.6 us | 2.2 KB | 1.01 |  |
| Workers=1, Workload=LoadResizeSave | SDM gpu | 31.7 ms | 66.7 us | 371.2 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM main | 31.7 ms | 72.3 us | 371.4 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 11.8 ms | 12.6 us | 5.6 KB | 0.76 |  |
| Workers=1, Workload=OpacityLayers | SDM gpu | 10.4 ms | 5.9 us | 177.3 KB | 0.67 |  |
| Workers=1, Workload=OpacityLayers | SDM main | 15.5 ms | 22.3 us | 177.3 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.1 ms | 1.6 us | 17.1 KB | 0.77 |  |
| Workers=1, Workload=WindowFrame | SDM gpu | 3.3 ms | 7.7 us | 126.3 KB | 0.80 |  |
| Workers=1, Workload=WindowFrame | SDM main | 4.1 ms | 2.5 us | 126.3 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 9.6 ms | 77.5 us | 17.1 KB | 0.93 |  |
| Workers=1, Workload=WindowFrame4K | SDM gpu | 7.0 ms | 86.8 us | 126.3 KB | 0.68 |  |
| Workers=1, Workload=WindowFrame4K | SDM main | 10.2 ms | 36.5 us | 126.3 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 11.2 ms | 5.3 us | 17.1 KB | 1.01 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM gpu | 7.7 ms | 19.9 us | 68.7 KB | 0.69 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM main | 11.1 ms | 15.8 us | 68.7 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 16.5 ms | 188 us | 1.3 MB | 0.89 |  |
| Workers=16, Workload=DataGrid | SDM gpu | 18.7 ms | 102 us | 4.9 MB | 1.02 |  |
| Workers=16, Workload=DataGrid | SDM main | 18.4 ms | 280 us | 4.9 MB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 70.2 ms | 223 us | 273.3 KB | 1.79 |  |
| Workers=16, Workload=Effects | SDM gpu | 37.2 ms | 47.6 us | 2.1 MB | 0.95 |  |
| Workers=16, Workload=Effects | SDM main | 39.2 ms | 581 us | 2.1 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 51.4 ms | 201 us | 90.1 KB | 0.75 |  |
| Workers=16, Workload=OpacityLayers | SDM gpu | 47.8 ms | 199 us | 2.8 MB | 0.69 |  |
| Workers=16, Workload=OpacityLayers | SDM main | 69.0 ms | 1.1 ms | 2.8 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 14.8 ms | 206 us | 273.8 KB | 0.81 |  |
| Workers=16, Workload=WindowFrame | SDM gpu | 15.4 ms | 191 us | 2.0 MB | 0.84 |  |
| Workers=16, Workload=WindowFrame | SDM main | 18.3 ms | 537 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 40.0 ms | 144 us | 273.8 KB | 0.88 |  |
| Workers=16, Workload=WindowFrame4K | SDM gpu | 32.8 ms | 248 us | 2.0 MB | 0.72 |  |
| Workers=16, Workload=WindowFrame4K | SDM main | 45.6 ms | 319 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 48.2 ms | 232 us | 273.8 KB | 0.97 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM gpu | 37.4 ms | 450 us | 1.1 MB | 0.75 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM main | 49.8 ms | 296 us | 1.1 MB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 2.7 ms | 3.5 us | 162.5 KB | 0.65 |  |
| Workers=2, Workload=DataGrid | SDM gpu | 4.1 ms | 538 ns | 630.1 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM main | 4.2 ms | 1.7 us | 630.1 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.8 ms | 10.6 us | 16.6 KB | 1.01 |  |
| Workers=2, Workload=DrawScene | SDM gpu | 3.3 ms | 476 ns | 42 B | 0.86 |  |
| Workers=2, Workload=DrawScene | SDM main | 3.8 ms | 1.3 us | 42 B | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 16.8 ms | 2.4 us | 34.1 KB | 2.14 |  |
| Workers=2, Workload=Effects | SDM gpu | 7.3 ms | 50.0 us | 276.1 KB | 0.94 |  |
| Workers=2, Workload=Effects | SDM main | 7.9 ms | 42.2 us | 275.4 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 31.8 ms | 3.4 us | 4.3 KB | 1.01 |  |
| Workers=2, Workload=LoadResizeSave | SDM gpu | 32.0 ms | 113 us | 742.6 KB | 1.01 |  |
| Workers=2, Workload=LoadResizeSave | SDM main | 31.6 ms | 61.5 us | 742.3 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 11.9 ms | 3.2 us | 11.3 KB | 0.76 |  |
| Workers=2, Workload=OpacityLayers | SDM gpu | 10.6 ms | 3.9 us | 354.6 KB | 0.67 |  |
| Workers=2, Workload=OpacityLayers | SDM main | 15.7 ms | 10.5 us | 354.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 3.3 ms | 7.4 us | 34.2 KB | 0.78 |  |
| Workers=2, Workload=WindowFrame | SDM gpu | 3.3 ms | 5.1 us | 252.5 KB | 0.79 |  |
| Workers=2, Workload=WindowFrame | SDM main | 4.2 ms | 3.5 us | 252.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 9.6 ms | 15.2 us | 34.3 KB | 0.94 |  |
| Workers=2, Workload=WindowFrame4K | SDM gpu | 7.2 ms | 59.7 us | 252.6 KB | 0.70 |  |
| Workers=2, Workload=WindowFrame4K | SDM main | 10.2 ms | 42.6 us | 252.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 11.4 ms | 9.6 us | 34.2 KB | 1.02 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM gpu | 8.0 ms | 39.1 us | 137.4 KB | 0.72 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM main | 11.2 ms | 25.4 us | 137.4 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 4.0 ms | 25.2 us | 325.0 KB | 0.87 |  |
| Workers=4, Workload=DataGrid | SDM gpu | 4.8 ms | 73.2 us | 1.2 MB | 1.04 |  |
| Workers=4, Workload=DataGrid | SDM main | 4.6 ms | 48.4 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 4.3 ms | 95.3 us | 33.1 KB | 0.93 |  |
| Workers=4, Workload=DrawScene | SDM gpu | 4.0 ms | 99.6 us | 20 B | 0.86 |  |
| Workers=4, Workload=DrawScene | SDM main | 4.6 ms | 167 us | 42 B | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 17.1 ms | 73.1 us | 68.2 KB | 1.73 |  |
| Workers=4, Workload=Effects | SDM gpu | 9.5 ms | 109 us | 536.8 KB | 0.96 |  |
| Workers=4, Workload=Effects | SDM main | 9.9 ms | 105 us | 537.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 32.0 ms | 38.3 us | 8.6 KB | 0.96 |  |
| Workers=4, Workload=LoadResizeSave | SDM gpu | 33.6 ms | 299 us | 1.4 MB | 1.01 |  |
| Workers=4, Workload=LoadResizeSave | SDM main | 33.3 ms | 443 us | 1.5 MB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 12.1 ms | 32.9 us | 22.6 KB | 0.74 |  |
| Workers=4, Workload=OpacityLayers | SDM gpu | 11.0 ms | 44.1 us | 709.1 KB | 0.68 |  |
| Workers=4, Workload=OpacityLayers | SDM main | 16.3 ms | 110 us | 709.3 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 3.8 ms | 159 us | 68.4 KB | 0.84 |  |
| Workers=4, Workload=WindowFrame | SDM gpu | 4.0 ms | 74.2 us | 505.1 KB | 0.89 |  |
| Workers=4, Workload=WindowFrame | SDM main | 4.5 ms | 74.1 us | 505.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 9.9 ms | 73.9 us | 68.4 KB | 0.89 |  |
| Workers=4, Workload=WindowFrame4K | SDM gpu | 7.5 ms | 78.1 us | 505.1 KB | 0.67 |  |
| Workers=4, Workload=WindowFrame4K | SDM main | 11.1 ms | 198 us | 505.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 12.2 ms | 124 us | 68.5 KB | 1.03 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM gpu | 8.4 ms | 161 us | 274.7 KB | 0.71 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM main | 11.8 ms | 90.3 us | 274.7 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 8.6 ms | 55.4 us | 650.0 KB | 0.98 |  |
| Workers=8, Workload=DataGrid | SDM gpu | 9.3 ms | 142 us | 2.5 MB | 1.06 |  |
| Workers=8, Workload=DataGrid | SDM main | 8.8 ms | 106 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 35.7 ms | 1.3 ms | 136.5 KB | 1.85 |  |
| Workers=8, Workload=Effects | SDM gpu | 19.0 ms | 397 us | 1.0 MB | 0.98 |  |
| Workers=8, Workload=Effects | SDM main | 19.4 ms | 367 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 25.5 ms | 562 us | 45.0 KB | 0.72 |  |
| Workers=8, Workload=OpacityLayers | SDM gpu | 24.8 ms | 185 us | 1.4 MB | 0.70 |  |
| Workers=8, Workload=OpacityLayers | SDM main | 35.3 ms | 738 us | 1.4 MB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 7.5 ms | 101 us | 136.9 KB | 0.78 |  |
| Workers=8, Workload=WindowFrame | SDM gpu | 7.7 ms | 460 us | 1010.1 KB | 0.81 |  |
| Workers=8, Workload=WindowFrame | SDM main | 9.6 ms | 228 us | 1010.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 22.1 ms | 615 us | 136.9 KB | 0.99 |  |
| Workers=8, Workload=WindowFrame4K | SDM gpu | 16.4 ms | 378 us | 1010.2 KB | 0.74 |  |
| Workers=8, Workload=WindowFrame4K | SDM main | 22.3 ms | 407 us | 1010.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 24.9 ms | 101 us | 136.9 KB | 0.95 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM gpu | 19.1 ms | 333 us | 549.4 KB | 0.73 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM main | 26.1 ms | 238 us | 549.5 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SkiaSharp | 465 | 744 | 988 | 1.60x | 2.12x | 81.3 KB | 81.3 KB | 1.14x |  |
| DataGrid | SDM gpu | 252 | 483 | 829 | 1.92x | 3.29x | 315.3 KB | 315.1 KB | 0.96x |  |
| DataGrid | SDM main | 249 | 482 | 863 | 1.93x | 3.46x | 315.3 KB | 315.1 KB | 1.00x |  |
| DrawScene | SkiaSharp | 270 | 522 | 935 | 1.93x | 3.46x | 8.3 KB | 8.3 KB | 1.08x |  |
| DrawScene | SDM gpu | 309 | 611 | 1009 | 1.98x | 3.26x | 0 B | 5 B | 1.16x |  |
| DrawScene | SDM main | 263 | 525 | 867 | 2.00x | 3.30x | 0 B | 10 B | 1.00x |  |
| Effects | SkiaSharp | 60.0 | 119 | 233 | 1.99x | 3.89x | 17.0 KB | 17.0 KB | 0.58x |  |
| Effects | SDM gpu | 193 | 272 | 421 | 1.41x | 2.18x | 142.3 KB | 134.2 KB | 1.04x |  |
| Effects | SDM main | 187 | 254 | 404 | 1.36x | 2.16x | 142.4 KB | 134.3 KB | 1.00x |  |
| LoadResizeSave | SkiaSharp | 31.1 | 62.8 | 125 | 2.02x | 4.02x | 2.2 KB | 2.1 KB | 1.04x |  |
| LoadResizeSave | SDM gpu | 31.5 | 62.5 | 119 | 1.98x | 3.77x | 371.2 KB | 371.1 KB | 0.99x |  |
| LoadResizeSave | SDM main | 31.5 | 63.4 | 120 | 2.01x | 3.80x | 371.4 KB | 371.2 KB | 1.00x |  |
| OpacityLayers | SkiaSharp | 85.0 | 168 | 330 | 1.97x | 3.89x | 5.6 KB | 5.6 KB | 1.35x |  |
| OpacityLayers | SDM gpu | 95.8 | 189 | 362 | 1.97x | 3.78x | 177.3 KB | 177.3 KB | 1.48x |  |
| OpacityLayers | SDM main | 64.4 | 127 | 245 | 1.97x | 3.80x | 177.3 KB | 177.3 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 319 | 613 | 1052 | 1.92x | 3.30x | 17.1 KB | 17.1 KB | 1.19x |  |
| WindowFrame | SDM gpu | 307 | 606 | 995 | 1.97x | 3.24x | 126.3 KB | 126.3 KB | 1.12x |  |
| WindowFrame | SDM main | 245 | 481 | 887 | 1.96x | 3.62x | 126.3 KB | 126.3 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 105 | 208 | 402 | 1.99x | 3.84x | 17.1 KB | 17.1 KB | 1.12x |  |
| WindowFrame4K | SDM gpu | 143 | 278 | 536 | 1.94x | 3.74x | 126.3 KB | 126.3 KB | 1.49x |  |
| WindowFrame4K | SDM main | 97.6 | 196 | 359 | 2.00x | 3.68x | 126.3 KB | 126.3 KB | 1.00x |  |
| WindowFrameZoom2 | SkiaSharp | 89.5 | 175 | 329 | 1.96x | 3.68x | 17.1 KB | 17.1 KB | 0.97x |  |
| WindowFrameZoom2 | SDM gpu | 130 | 249 | 476 | 1.92x | 3.67x | 68.7 KB | 68.7 KB | 1.40x |  |
| WindowFrameZoom2 | SDM main | 90.2 | 178 | 339 | 1.98x | 3.76x | 68.7 KB | 68.7 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SkiaSharp | 319 | 613 | 1052 | 1070 | 1080 | 96% | 82% | 42% | 21% |
| WindowFrame | SDM gpu | 307 | 606 | 995 | 1035 | 1041 | 99% | 81% | 42% | 21% |
| WindowFrame | SDM main | 245 | 481 | 887 | 838 | 876 | 98% | 91% | 43% | 22% |
| WindowFrame4K | SkiaSharp | 105 | 208 | 402 | 362 | 400 | 99% | 96% | 43% | 24% |
| WindowFrame4K | SDM gpu | 143 | 278 | 536 | 487 | 488 | 97% | 93% | 42% | 21% |
| WindowFrame4K | SDM main | 97.6 | 196 | 359 | 359 | 351 | 100% | 92% | 46% | 22% |
| WindowFrameZoom2 | SkiaSharp | 89.5 | 175 | 329 | 321 | 332 | 98% | 92% | 45% | 23% |
| WindowFrameZoom2 | SDM gpu | 130 | 249 | 476 | 420 | 428 | 96% | 92% | 40% | 21% |
| WindowFrameZoom2 | SDM main | 90.2 | 178 | 339 | 307 | 321 | 99% | 94% | 43% | 22% |
| DataGrid | SkiaSharp | 465 | 744 | 988 | 930 | 971 | 80% | 53% | 25% | 13% |
| DataGrid | SDM gpu | 252 | 483 | 829 | 857 | 855 | 96% | 82% | 43% | 21% |
| DataGrid | SDM main | 249 | 482 | 863 | 909 | 869 | 97% | 87% | 46% | 22% |
| OpacityLayers | SkiaSharp | 85.0 | 168 | 330 | 313 | 311 | 99% | 97% | 46% | 23% |
| OpacityLayers | SDM gpu | 95.8 | 189 | 362 | 323 | 334 | 98% | 95% | 42% | 22% |
| OpacityLayers | SDM main | 64.4 | 127 | 245 | 227 | 232 | 99% | 95% | 44% | 22% |
| Effects | SkiaSharp | 60.0 | 119 | 233 | 224 | 228 | 99% | 97% | 47% | 24% |
| Effects | SDM gpu | 193 | 272 | 421 | 421 | 430 | 70% | 54% | 27% | 14% |
| Effects | SDM main | 187 | 254 | 404 | 413 | 408 | 68% | 54% | 28% | 14% |
| DrawScene | SkiaSharp | 270 | 522 | 935 |  |  | 97% | 86% |  |  |
| DrawScene | SDM gpu | 309 | 611 | 1009 |  |  | 99% | 82% |  |  |
| DrawScene | SDM main | 263 | 525 | 867 |  |  | 100% | 82% |  |  |
| LoadResizeSave | SkiaSharp | 31.1 | 62.8 | 125 |  |  | 101% | 100% |  |  |
| LoadResizeSave | SDM gpu | 31.5 | 62.5 | 119 |  |  | 99% | 94% |  |  |
| LoadResizeSave | SDM main | 31.5 | 63.4 | 120 |  |  | 100% | 95% |  |  |
