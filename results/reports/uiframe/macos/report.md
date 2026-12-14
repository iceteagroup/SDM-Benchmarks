# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:  7267e1237a621a87bc0c78f9f3de7624539b0853
run:     GitHub Actions run 44012871425 (made before the repository moved to iceteagroup)
machine: Apple M2 Pro (Virtual), 5 logical cores, macOS 26.7.2 (ARM64)
dotnet:  10.0.403
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 247 ms (0.68x) | 365 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 10.7 ms (1.02x) | 10.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 6.6 ms (1.01x) | 6.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 9.4 ms (1.22x) | 7.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 13.8 ms (0.76x) | 18.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.8 ms (1.22x) | 7.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 10.7 ms (1.15x) | 9.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 62.9 ms (0.72x) | 87.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 43.9 ms (1.07x) | 40.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 51.4 ms (0.94x) | 54.9 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 130 ms (0.77x) | 169 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 87.7 ms (1.19x) | 73.7 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 102 ms (0.86x) | 118 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 17.7 ms (0.96x) | 18.5 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.4 ms (1.01x) | 10.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 12.3 ms (0.93x) | 13.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.6 ms (0.75x) | 3.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.6 ms (0.92x) | 1.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms (0.82x) | 2.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 11.3 ms (0.83x) | 13.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.6 ms (1.01x) | 6.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 8.0 ms (0.92x) | 8.7 ms |
| JpegDecode | - | 149 ms (1.26x) | 118 ms |
| FillPolygon | Case=all-states | 12.3 ms (0.94x) | 13.1 ms |
| FillPolygon | Case=mississippi | 284 us (1.76x) | 161 us |
| FillPolygon | Case=utah | 244 us (1.96x) | 125 us |
| DrawText | Case=Decorated | 313 us (1.20x) | 262 us |
| DrawText | Case=Outlined | 10.3 ms (1.16x) | 8.8 ms |
| DrawText | Case=Plain | 282 us (1.34x) | 211 us |
| DrawText | Case=RepeatedGlyphs | 335 us (1.68x) | 199 us |
| DrawShapes | Case=DrawBeziers | 4.8 ms (1.86x) | 2.6 ms |
| DrawShapes | Case=DrawPolygon | 863 us (1.52x) | 568 us |
| DrawShapes | Case=EllipseStressTest | 9.8 ms (1.54x) | 6.4 ms |
| DrawShapes | Case=FillPathGradientBrush | 1.6 ms (1.06x) | 1.5 ms |
| DrawShapes | Case=FillRectangle | 475 us (0.92x) | 518 us |
| DrawShapes | Case=FillWithPattern | 192 us (0.59x) | 329 us |
| MapRender | - | 14.1 ms (0.77x) | 18.3 ms |
| UiFrame | Case=AnimationTick | 5.0 ms (1.56x) | 3.2 ms |
| UiFrame | Case=DataGrid | 5.3 ms (3.61x) | 1.5 ms |
| UiFrame | Case=DirtyRegion | 253 us (2.67x) | 94.7 us |
| UiFrame | Case=Effects | 29.1 ms (2.00x) | 14.6 ms |
| UiFrame | Case=OpacityLayers | 18.9 ms (3.56x) | 5.3 ms |
| UiFrame | Case=WindowFrame-1080p | 4.1 ms (1.50x) | 2.7 ms |
| UiFrame | Case=WindowFrame-4K | 8.7 ms (0.91x) | 9.6 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 4.1 ms (0.88x) | 4.6 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.3 ms (1.05x) | 6.0 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 10.0 ms (0.93x) | 10.7 ms |
| Processing | Case=Crop | 70.2 us (0.27x) | 264 us |
| Processing | Case=Resize | 5.8 ms (2.18x) | 2.7 ms |
| Processing | Case=Rotate | 16.1 ms (1.57x) | 10.3 ms |
| Processing | Case=Skew | 16.3 ms (1.94x) | 8.4 ms |
| GaussianBlur | - |  | 68.2 ms |
| Throughput | Workers=1, Workload=DataGrid | 6.2 ms (3.88x) | 1.6 ms |
| Throughput | Workers=1, Workload=DrawScene | 3.6 ms (1.00x) | 3.5 ms |
| Throughput | Workers=1, Workload=Effects | 32.1 ms (1.82x) | 17.6 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 30.2 ms (1.02x) | 29.5 ms |
| Throughput | Workers=1, Workload=OpacityLayers | 21.2 ms (3.12x) | 6.8 ms |
| Throughput | Workers=1, Workload=WindowFrame | 4.3 ms (1.30x) | 3.3 ms |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.4 ms (0.78x) | 10.8 ms |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 9.0 ms (0.76x) | 11.8 ms |
| Throughput | Workers=16, Workload=DataGrid | 43.1 ms (0.22x) | 199 ms |
| Throughput | Workers=16, Workload=Effects | 98.8 ms (0.93x) | 106 ms |
| Throughput | Workers=16, Workload=OpacityLayers | 73.9 ms (2.19x) | 33.7 ms |
| Throughput | Workers=16, Workload=WindowFrame | 19.4 ms (0.28x) | 70.4 ms |
| Throughput | Workers=16, Workload=WindowFrame4K | 41.7 ms (0.48x) | 86.4 ms |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 40.4 ms (0.41x) | 98.2 ms |
| Throughput | Workers=2, Workload=DataGrid | 8.4 ms (0.44x) | 19.1 ms |
| Throughput | Workers=2, Workload=DrawScene | 3.6 ms (1.01x) | 3.6 ms |
| Throughput | Workers=2, Workload=Effects | 27.3 ms (1.73x) | 15.8 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 27.6 ms (0.94x) | 29.2 ms |
| Throughput | Workers=2, Workload=OpacityLayers | 20.0 ms (2.84x) | 7.1 ms |
| Throughput | Workers=2, Workload=WindowFrame | 4.3 ms (1.01x) | 4.3 ms |
| Throughput | Workers=2, Workload=WindowFrame4K | 10.3 ms (0.75x) | 13.8 ms |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 11.6 ms (0.88x) | 13.2 ms |
| Throughput | Workers=4, Workload=DataGrid | 14.2 ms (0.27x) | 52.5 ms |
| Throughput | Workers=4, Workload=DrawScene | 3.6 ms (1.04x) | 3.4 ms |
| Throughput | Workers=4, Workload=Effects | 39.8 ms (1.76x) | 22.7 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 35.7 ms (1.03x) | 34.7 ms |
| Throughput | Workers=4, Workload=OpacityLayers | 31.9 ms (3.44x) | 9.3 ms |
| Throughput | Workers=4, Workload=WindowFrame | 7.8 ms (0.61x) | 12.8 ms |
| Throughput | Workers=4, Workload=WindowFrame4K | 14.1 ms (0.59x) | 24.0 ms |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 17.6 ms (0.81x) | 21.8 ms |
| Throughput | Workers=8, Workload=DataGrid | 28.8 ms (0.38x) | 75.7 ms |
| Throughput | Workers=8, Workload=Effects | 62.0 ms (1.09x) | 57.0 ms |
| Throughput | Workers=8, Workload=OpacityLayers | 50.4 ms (3.02x) | 16.7 ms |
| Throughput | Workers=8, Workload=WindowFrame | 13.0 ms (0.45x) | 29.0 ms |
| Throughput | Workers=8, Workload=WindowFrame4K | 23.6 ms (0.59x) | 40.3 ms |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 22.9 ms (0.51x) | 45.1 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 247 ms | 522 us | 69.5 MB | 0.68 |  |
| - | SkiaSharp | 365 ms | 4.1 ms | 13.0 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 283 ms | 1.0 ms | 14.2 KB | 0.77 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 10.7 ms | 71.7 us | 417.4 KB | 1.02 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 10.5 ms | 264 us | 478 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.6 ms | 58.0 us | 304.9 KB | 1.01 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.6 ms | 177 us | 392 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 9.4 ms | 44.3 us | 177.2 KB | 1.22 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 7.8 ms | 125 us | 416 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 13.8 ms | 683 us | 490.9 KB | 0.76 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 18.1 ms | 456 us | 627 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 8.8 ms | 171 us | 177.2 KB | 1.22 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 7.2 ms | 9.6 us | 407 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 10.7 ms | 106 us | 388.5 KB | 1.15 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 9.3 ms | 763 ns | 479 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 62.9 ms | 677 us | 15.5 MB | 0.72 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 87.2 ms | 568 us | 1.6 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 43.9 ms | 1.1 ms | 7.8 MB | 1.07 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 40.9 ms | 137 us | 846 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 51.4 ms | 2.0 ms | 7.8 MB | 0.94 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 54.9 ms | 83.9 us | 884 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 130 ms | 929 us | 60.9 MB | 0.77 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 169 ms | 2.2 ms | 2.8 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 87.7 ms | 913 us | 30.5 MB | 1.19 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 73.7 ms | 66.0 us | 1.3 KB | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 102 ms | 131 us | 60.9 MB | 0.86 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 118 ms | 3.1 ms | 2.8 KB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 17.7 ms | 515 us | 896.3 KB | 0.96 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 18.5 ms | 31.4 us | 595 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.4 ms | 34.4 us | 653.7 KB | 1.01 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.4 ms | 75.5 us | 526 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 12.3 ms | 33.8 us | 754.8 KB | 0.93 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.2 ms | 21.8 us | 527 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.6 ms | 20.4 us | 29.2 KB | 0.75 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.5 ms | 37.9 us | 386 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.6 ms | 13.3 us | 22.2 KB | 0.92 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.8 ms | 21.3 us | 365 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.9 ms | 5.7 us | 25.9 KB | 0.82 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.3 ms | 38.4 us | 384 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 11.3 ms | 167 us | 451.1 KB | 0.83 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 13.6 ms | 102 us | 530 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 6.6 ms | 48.3 us | 177.2 KB | 1.01 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.5 ms | 31.9 us | 424 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 8.0 ms | 158 us | 177.1 KB | 0.92 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.7 ms | 120 us | 407 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 149 ms | 3.6 ms | 138.5 MB | 1.26 |  |
| - | SkiaSharp | 118 ms | 819 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 12.3 ms | 111 us | 0 B | 0.94 |  |
| Case=all-states | SkiaSharp | 13.1 ms | 40.2 us | 0 B | 1.00 |  |
| Case=mississippi | SDM new | 284 us | 6.4 us | 2 B | 1.76 |  |
| Case=mississippi | SkiaSharp | 161 us | 864 ns | 1 B | 1.00 |  |
| Case=utah | SDM new | 244 us | 1.7 us | 2 B | 1.96 |  |
| Case=utah | SkiaSharp | 125 us | 195 ns | 1 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 313 us | 204 ns | 1.2 KB | 1.20 |  |
| Case=Decorated | SkiaSharp | 262 us | 7.3 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 10.3 ms | 10.9 us | 2.5 MB | 1.16 |  |
| Case=Outlined | SkiaSharp | 8.8 ms | 95.4 us | 2.3 KB | 1.00 |  |
| Case=Plain | SDM new | 282 us | 1.0 us | 2 B | 1.34 |  |
| Case=Plain | SkiaSharp | 211 us | 3.4 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 335 us | 14.8 us | 2 B | 1.68 |  |
| Case=RepeatedGlyphs | SkiaSharp | 199 us | 2.8 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 4.8 ms | 26.2 us | 241.9 KB | 1.86 |  |
| Case=DrawBeziers | SkiaSharp | 2.6 ms | 7.8 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 863 us | 16.0 us | 25.0 KB | 1.52 |  |
| Case=DrawPolygon | SkiaSharp | 568 us | 777 ns | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 9.8 ms | 156 us | 85 B | 1.54 |  |
| Case=EllipseStressTest | SkiaSharp | 6.4 ms | 26.8 us | 30 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 1.6 ms | 9.3 us | 6.4 KB | 1.06 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.5 ms | 34.5 us | 841 B | 1.00 |  |
| Case=FillRectangle | SDM new | 475 us | 4.3 us | 27 B | 0.92 |  |
| Case=FillRectangle | SkiaSharp | 518 us | 358 ns | 3 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 192 us | 5.6 us | 402 B | 0.59 |  |
| Case=FillWithPattern | SkiaSharp | 329 us | 173 ns | 194 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 14.1 ms | 68.9 us | 7.5 MB | 0.77 |  |
| - | SkiaSharp | 18.3 ms | 68.5 us | 88 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 5.0 ms | 286 us | 1.1 MB | 1.56 | worst frame 6.37 ms, p99 6.36 ms, over 122 frames |
| Case=AnimationTick | SkiaSharp | 3.2 ms | 32.6 us | 17.1 KB | 1.00 | worst frame 3.80 ms, p99 3.67 ms, over 403 frames |
| Case=DataGrid | SDM new | 5.3 ms | 91.5 us | 1.6 MB | 3.61 |  |
| Case=DataGrid | SkiaSharp | 1.5 ms | 16.8 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 253 us | 785 ns | 145.0 KB | 2.67 |  |
| Case=DirtyRegion | SkiaSharp | 94.7 us | 345 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 29.1 ms | 196 us | 3.1 MB | 2.00 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 14.6 ms | 209 us | 17.1 KB | 1.00 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 18.9 ms | 165 us | 13.9 MB | 3.56 |  |
| Case=OpacityLayers | SkiaSharp | 5.3 ms | 1.3 us | 5.7 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.1 ms | 83.5 us | 803.5 KB | 1.50 |  |
| Case=WindowFrame-1080p | SkiaSharp | 2.7 ms | 16.6 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 8.7 ms | 254 us | 1.0 MB | 0.91 |  |
| Case=WindowFrame-4K | SkiaSharp | 9.6 ms | 138 us | 17.2 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 4.1 ms | 148 us | 657.0 KB | 0.88 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.6 ms | 68.3 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 6.3 ms | 46.3 us | 659.8 KB | 1.05 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.0 ms | 6.5 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 10.0 ms | 133 us | 599.6 KB | 0.93 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 10.7 ms | 18.1 us | 17.2 KB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 70.2 us | 108 ns | 296 B | 0.27 |  |
| Case=Crop | SkiaSharp | 264 us | 1.4 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 5.8 ms | 11.9 us | 186.1 KB | 2.18 |  |
| Case=Resize | SkiaSharp | 2.7 ms | 6.9 us | 207 B | 1.00 |  |
| Case=Rotate | SDM new | 16.1 ms | 285 us | 33.9 KB | 1.57 |  |
| Case=Rotate | SkiaSharp | 10.3 ms | 287 us | 332 B | 1.00 |  |
| Case=Skew | SDM new | 16.3 ms | 105 us | 34.0 KB | 1.94 |  |
| Case=Skew | SkiaSharp | 8.4 ms | 72.5 us | 332 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 68.2 ms | 223 us | 376 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 6.2 ms | 164 us | 2.0 MB | 3.88 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.6 ms | 92.3 us | 81.3 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM new | 3.6 ms | 54.5 us | 25.1 KB | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.5 ms | 69.5 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 32.1 ms | 906 us | 3.1 MB | 1.82 |  |
| Workers=1, Workload=Effects | SkiaSharp | 17.6 ms | 59.5 us | 17.2 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 30.2 ms | 86.0 us | 1.4 MB | 1.02 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 29.5 ms | 1.4 ms | 2.8 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 21.2 ms | 343 us | 13.9 MB | 3.12 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 6.8 ms | 102 us | 5.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM new | 4.3 ms | 73.2 us | 823.8 KB | 1.30 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.3 ms | 105 us | 17.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.4 ms | 243 us | 1.0 MB | 0.78 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 10.8 ms | 221 us | 17.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 9.0 ms | 95.2 us | 599.8 KB | 0.76 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 11.8 ms | 95.4 us | 17.1 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM new | 43.1 ms | 2.3 ms | 30.3 MB | 0.22 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 199 ms | 11.0 ms | 1.3 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM new | 98.8 ms | 1.0 ms | 30.7 MB | 0.93 |  |
| Workers=16, Workload=Effects | SkiaSharp | 106 ms | 1.7 ms | 275.1 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 73.9 ms | 2.8 ms | 223.1 MB | 2.19 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 33.7 ms | 874 us | 90.2 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM new | 19.4 ms | 125 us | 16.7 MB | 0.28 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 70.4 ms | 1.4 ms | 274.2 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 41.7 ms | 257 us | 21.0 MB | 0.48 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 86.4 ms | 1.1 ms | 274.2 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 40.4 ms | 1.1 ms | 9.4 MB | 0.41 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 98.2 ms | 1.1 ms | 274.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM new | 8.4 ms | 117 us | 3.2 MB | 0.44 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 19.1 ms | 325 us | 162.6 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 3.6 ms | 35.2 us | 50.1 KB | 1.01 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.6 ms | 64.2 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM new | 27.3 ms | 48.3 us | 5.1 MB | 1.73 |  |
| Workers=2, Workload=Effects | SkiaSharp | 15.8 ms | 116 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 27.6 ms | 491 us | 2.1 MB | 0.94 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 29.2 ms | 697 us | 5.3 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 20.0 ms | 423 us | 27.9 MB | 2.84 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 7.1 ms | 226 us | 11.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM new | 4.3 ms | 108 us | 1.7 MB | 1.01 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 4.3 ms | 128 us | 34.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 10.3 ms | 260 us | 2.1 MB | 0.75 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 13.8 ms | 254 us | 34.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 11.6 ms | 308 us | 1.2 MB | 0.88 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 13.2 ms | 228 us | 34.3 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM new | 14.2 ms | 303 us | 7.2 MB | 0.27 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 52.5 ms | 411 us | 325.2 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 3.6 ms | 3.0 us | 100.2 KB | 1.04 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 3.4 ms | 20.7 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM new | 39.8 ms | 558 us | 8.5 MB | 1.76 |  |
| Workers=4, Workload=Effects | SkiaSharp | 22.7 ms | 299 us | 68.3 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 35.7 ms | 1.9 ms | 5.5 MB | 1.03 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 34.7 ms | 535 us | 10.3 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 31.9 ms | 327 us | 55.8 MB | 3.44 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 9.3 ms | 72.3 us | 22.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 7.8 ms | 314 us | 3.3 MB | 0.61 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 12.8 ms | 152 us | 68.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 14.1 ms | 422 us | 5.2 MB | 0.59 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 24.0 ms | 710 us | 68.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 17.6 ms | 162 us | 2.3 MB | 0.81 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 21.8 ms | 151 us | 68.6 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM new | 28.8 ms | 240 us | 19.1 MB | 0.38 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 75.7 ms | 2.3 ms | 650.9 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM new | 62.0 ms | 1.7 ms | 15.0 MB | 1.09 |  |
| Workers=8, Workload=Effects | SkiaSharp | 57.0 ms | 1.9 ms | 136.7 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 50.4 ms | 6.4 ms | 111.5 MB | 3.02 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 16.7 ms | 889 us | 45.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 13.0 ms | 1.3 ms | 7.8 MB | 0.45 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 29.0 ms | 887 us | 137.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 23.6 ms | 1.4 ms | 8.6 MB | 0.59 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 40.3 ms | 1.7 ms | 137.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 22.9 ms | 1.6 ms | 4.7 MB | 0.51 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 45.1 ms | 479 us | 137.1 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 160 | 237 | 282 | 1.48x | 1.76x | 2.0 MB | 1.8 MB | 3.70x |  |
| DataGrid | SkiaSharp | 622 | 105 | 76.2 | 0.17x | 0.12x | 81.3 KB | 81.3 KB | 1.00x |  |
| DrawScene | SDM new | 282 | 550 | 1115 | 1.95x | 3.96x | 25.1 KB | 25.0 KB | 0.96x |  |
| DrawScene | SkiaSharp | 282 | 557 | 1163 | 1.97x | 4.12x | 8.3 KB | 8.3 KB | 1.00x |  |
| Effects | SDM new | 31.2 | 73.3 | 100 | 2.35x | 3.22x | 3.1 MB | 2.1 MB | 0.57x |  |
| Effects | SkiaSharp | 56.8 | 127 | 176 | 2.23x | 3.11x | 17.2 KB | 17.1 KB | 1.00x |  |
| LoadResizeSave | SDM new | 33.1 | 72.5 | 112 | 2.19x | 3.38x | 1.4 MB | 1.4 MB | 0.97x |  |
| LoadResizeSave | SkiaSharp | 33.9 | 68.5 | 115 | 2.02x | 3.41x | 2.8 KB | 2.6 KB | 1.00x |  |
| OpacityLayers | SDM new | 47.2 | 99.8 | 126 | 2.11x | 2.66x | 13.9 MB | 13.9 MB | 0.29x |  |
| OpacityLayers | SkiaSharp | 147 | 283 | 432 | 1.92x | 2.93x | 5.7 KB | 5.6 KB | 1.00x |  |
| WindowFrame | SDM new | 231 | 461 | 515 | 1.99x | 2.23x | 823.8 KB | 845.6 KB | 1.65x |  |
| WindowFrame | SkiaSharp | 300 | 465 | 313 | 1.55x | 1.04x | 17.1 KB | 17.1 KB | 1.00x |  |
| WindowFrame4K | SDM new | 120 | 194 | 284 | 1.62x | 2.37x | 1.0 MB | 1.3 MB | 1.70x |  |
| WindowFrame4K | SkiaSharp | 92.8 | 145 | 167 | 1.56x | 1.79x | 17.2 KB | 17.1 KB | 1.00x |  |
| WindowFrameZoom2 | SDM new | 111 | 172 | 227 | 1.54x | 2.04x | 599.8 KB | 599.7 KB | 1.24x |  |
| WindowFrameZoom2 | SkiaSharp | 84.7 | 151 | 184 | 1.79x | 2.17x | 17.1 KB | 17.1 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 231 | 461 | 515 | 614 | 823 | 100% | 56% | 33% | 22% |
| WindowFrame | SkiaSharp | 300 | 465 | 313 | 276 | 227 | 78% | 26% | 12% | 5% |
| WindowFrame4K | SDM new | 120 | 194 | 284 | 339 | 384 | 81% | 59% | 35% | 20% |
| WindowFrame4K | SkiaSharp | 92.8 | 145 | 167 | 198 | 185 | 78% | 45% | 27% | 12% |
| WindowFrameZoom2 | SDM new | 111 | 172 | 227 | 349 | 396 | 77% | 51% | 39% | 22% |
| WindowFrameZoom2 | SkiaSharp | 84.7 | 151 | 184 | 177 | 163 | 89% | 54% | 26% | 12% |
| DataGrid | SDM new | 160 | 237 | 282 | 277 | 371 | 74% | 44% | 22% | 14% |
| DataGrid | SkiaSharp | 622 | 105 | 76.2 | 106 | 80.5 | 8% | 3% | 2% | 1% |
| OpacityLayers | SDM new | 47.2 | 99.8 | 126 | 159 | 217 | 106% | 66% | 42% | 29% |
| OpacityLayers | SkiaSharp | 147 | 283 | 432 | 480 | 474 | 96% | 73% | 41% | 20% |
| Effects | SDM new | 31.2 | 73.3 | 100 | 129 | 162 | 118% | 81% | 52% | 32% |
| Effects | SkiaSharp | 56.8 | 127 | 176 | 140 | 151 | 112% | 78% | 31% | 17% |
| DrawScene | SDM new | 282 | 550 | 1115 |  |  | 98% | 99% |  |  |
| DrawScene | SkiaSharp | 282 | 557 | 1163 |  |  | 99% | 103% |  |  |
| LoadResizeSave | SDM new | 33.1 | 72.5 | 112 |  |  | 109% | 84% |  |  |
| LoadResizeSave | SkiaSharp | 33.9 | 68.5 | 115 |  |  | 101% | 85% |  |  |
