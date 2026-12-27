# iOS: configurations compared

Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). SkiaSharp TargetSize and other variants are in each configuration's report.md.

| Suite | Case | mono-default-rerun |
|---|---|---:|
| LoadResizeSave | - | 159 ms / 256 ms (0.62) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 17.1 ms / 17.2 ms (0.99) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 14 ms / 8.44 ms (1.66) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 14.3 ms / 11.1 ms (1.28) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 20.4 ms / 68.6 ms (0.30) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 16.8 ms / 27.1 ms (0.62) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 16.3 ms / 41.8 ms (0.39) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 100 ms / 113 ms (0.89) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 106 ms / 81.1 ms (1.30) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 83.3 ms / 88.5 ms (0.94) |
| JpegEncode | Image=large.jpg, Quality=100 | 270 ms / 197 ms (1.37) |
| JpegEncode | Image=large.jpg, Quality=75 | 428 ms / 177 ms (2.42) |
| JpegEncode | Image=large.jpg, Quality=90 | 848 ms / 148 ms (5.74) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 45.9 ms / 27.2 ms (1.69) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 28.1 ms / 15.5 ms (1.81) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 32.4 ms / 22.9 ms (1.41) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.3 ms / 5.51 ms (0.78) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 35.1 ms / 2.45 ms (14.33) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.87 ms / 3.21 ms (1.21) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 17.8 ms / 18.3 ms (0.97) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 13.5 ms / 7.95 ms (1.70) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 14.6 ms / 11.9 ms (1.22) |
| JpegDecode | - | 431 ms / 245 ms (1.76) |
| FillPolygon | Case=all-states | 41.2 ms / 23.3 ms (1.76) |
| FillPolygon | Case=mississippi | 433 us / 281 us (1.54) |
| FillPolygon | Case=utah | 362 us / 198 us (1.83) |
| DrawText | Case=Decorated | 820 us / 358 us (2.29) |
| DrawText | Case=Outlined | 33.8 ms / 10.2 ms (3.31) |
| DrawText | Case=Plain | 744 us / 275 us (2.71) |
| DrawText | Case=RepeatedGlyphs | 828 us / 300 us (2.76) |
| DrawShapes | Case=DrawBeziers | 9.17 ms / 3.62 ms (2.53) |
| DrawShapes | Case=DrawPolygon | 1.2 ms / 849 us (1.41) |
| DrawShapes | Case=EllipseStressTest | 29.4 ms / 10.1 ms (2.90) |
| DrawShapes | Case=FillPathGradientBrush | 3.21 ms / 2.45 ms (1.31) |
| DrawShapes | Case=FillRectangle | 659 us / 765 us (0.86) |
| DrawShapes | Case=FillWithPattern | 386 us / 754 us (0.51) |
| MapRender | - | 30.7 ms / 27.5 ms (1.12) |
| ComplexVector | - | 434 ms / - |
| Processing | Case=Crop | 135 us / 584 us (0.23) |
| Processing | Case=Resize | 17.5 ms / 3.55 ms (4.94) |
| Processing | Case=Rotate | 36.9 ms / 12.2 ms (3.03) |
| Processing | Case=Skew | 25.1 ms / 10 ms (2.49) |
| GaussianBlur | - | - / 77.8 ms |
| Throughput | Workers=1, Workload=DrawScene | 6.69 ms / 3.85 ms (1.74) |
| Throughput | Workers=1, Workload=LoadResizeSave | 40.4 ms / 31.5 ms (1.28) |
| Throughput | Workers=2, Workload=DrawScene | 10.7 ms / 3.53 ms (3.03) |
| Throughput | Workers=2, Workload=LoadResizeSave | 49.9 ms / 32.6 ms (1.53) |
| Throughput | Workers=4, Workload=DrawScene | 21 ms / 6.82 ms (3.07) |
| Throughput | Workers=4, Workload=LoadResizeSave | 78.4 ms / 53.9 ms (1.45) |
| UiFrame | Case=AnimationTick | 8.32 ms / 3.79 ms (2.20) |
| UiFrame | Case=DataGrid | 9.81 ms / 2.3 ms (4.26) |
| UiFrame | Case=DirtyRegion | 369 us / 166 us (2.22) |
| UiFrame | Case=Effects | 17.5 ms / 18.6 ms (0.94) |
| UiFrame | Case=OpacityLayers | 22.5 ms / 8.2 ms (2.74) |
| UiFrame | Case=WindowFrame-1080p | 6.5 ms / 3.54 ms (1.84) |
| UiFrame | Case=WindowFrame-4K | 13 ms / 14 ms (0.93) |
| UiFrame | Case=WindowFrameZoom-1.25 | 7.33 ms / 6.92 ms (1.06) |
| UiFrame | Case=WindowFrameZoom-1.5 | 10.3 ms / 9.77 ms (1.05) |
| UiFrame | Case=WindowFrameZoom-2.0 | 15.1 ms / 16.3 ms (0.92) |
