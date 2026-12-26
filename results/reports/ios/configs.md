# iOS: configurations compared

Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). SkiaSharp TargetSize and other variants are in each configuration's report.md.

| Suite | Case | default | default-rerun | nativeaot |
|---|---|---:|---:|---:|
| LoadResizeSave | - | 255 ms / 380 ms (0.67) | 265 ms / 550 ms (0.48) | 618 ms / 367 ms (1.68) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 37.1 ms / 20 ms (1.86) | 23.8 ms / 15.5 ms (1.54) | 18.6 ms / 25.6 ms (0.73) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 22.2 ms / 11.6 ms (1.91) | 18.4 ms / 9.27 ms (1.98) | 11.8 ms / 10.5 ms (1.13) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 28 ms / 15.2 ms (1.85) | 19.7 ms / 11 ms (1.79) | 15.3 ms / 13 ms (1.18) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 38.6 ms / 28.9 ms (1.34) | 23.1 ms / 27.8 ms (0.83) | 27.4 ms / 54.5 ms (0.50) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 29.7 ms / 15.7 ms (1.88) | 20 ms / 11.8 ms (1.70) | 13.1 ms / 13.4 ms (0.98) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 28.3 ms / 19.2 ms (1.47) | 19.6 ms / 15.6 ms (1.25) | 18 ms / 25.6 ms (0.70) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 167 ms / 151 ms (1.11) | 139 ms / 129 ms (1.08) | 116 ms / 202 ms (0.57) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 221 ms / 81.9 ms (2.70) | 134 ms / 85.3 ms (1.57) | 99.5 ms / 82.9 ms (1.20) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 164 ms / 114 ms (1.44) | 130 ms / 89 ms (1.46) | 98.1 ms / 117 ms (0.84) |
| JpegEncode | Image=large.jpg, Quality=100 | 278 ms / 270 ms (1.03) | 317 ms / 233 ms (1.36) | 243 ms / 241 ms (1.01) |
| JpegEncode | Image=large.jpg, Quality=75 | 214 ms / 143 ms (1.50) | 233 ms / 134 ms (1.74) | 204 ms / 140 ms (1.45) |
| JpegEncode | Image=large.jpg, Quality=90 | 213 ms / 292 ms (0.73) | 193 ms / 157 ms (1.23) | 234 ms / 181 ms (1.30) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 122 ms / 34.3 ms (3.56) | 44.2 ms / 31.6 ms (1.40) | 30.9 ms / 35.1 ms (0.88) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 30.7 ms / 23.9 ms (1.28) | 37.3 ms / 16.9 ms (2.21) | 27.1 ms / 18.6 ms (1.46) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 229 ms / 34 ms (6.74) | 35.4 ms / 22.3 ms (1.59) | 27.2 ms / 22.6 ms (1.20) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 6.13 ms / 6.33 ms (0.97) | 5.83 ms / 5.18 ms (1.13) | 6.84 ms / 6.39 ms (1.07) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 4.47 ms / 2.63 ms (1.70) | 4.84 ms / 2.43 ms (1.99) | 2.53 ms / 2.81 ms (0.90) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 5.21 ms / 3.43 ms (1.52) | 4.22 ms / 3.57 ms (1.18) | 3.12 ms / 3.51 ms (0.89) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 31.1 ms / 20.3 ms (1.53) | 21.2 ms / 17.6 ms (1.20) | 20.1 ms / 21.3 ms (0.95) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 28.4 ms / 10.8 ms (2.63) | 18.3 ms / 9.68 ms (1.89) | 15.6 ms / 14.2 ms (1.10) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 30.7 ms / 13.4 ms (2.29) | 19.4 ms / 11.5 ms (1.69) | 16.5 ms / 20.7 ms (0.80) |
| JpegDecode | - | 589 ms / 206 ms (2.87) | 413 ms / 200 ms (2.06) | 239 ms / 257 ms (0.93) |
| FillPolygon | Case=all-states | 46.7 ms / 44.3 ms (1.05) | 46.7 ms / 29.3 ms (1.59) | 44.9 ms / 43.1 ms (1.04) |
| FillPolygon | Case=mississippi | 719 us / 419 us (1.71) | 516 us / 389 us (1.33) | 592 us / 366 us (1.61) |
| FillPolygon | Case=utah | 487 us / 238 us (2.05) | 451 us / 293 us (1.54) | 800 us / 461 us (1.74) |
| DrawText | Case=Decorated | 998 us / 458 us (2.18) | 1.05 ms / 454 us (2.32) | 707 us / 657 us (1.08) |
| DrawText | Case=Outlined | 50.5 ms / 14.3 ms (3.54) | 47.5 ms / 11.5 ms (4.14) | 42.5 ms / 23.7 ms (1.79) |
| DrawText | Case=Plain | 1.61 ms / 361 us (4.47) | 1.23 ms / 328 us (3.76) | 559 us / 426 us (1.31) |
| DrawText | Case=RepeatedGlyphs | 1 ms / 357 us (2.81) | 1.13 ms / 351 us (3.21) | 670 us / 540 us (1.24) |
| DrawShapes | Case=DrawBeziers | 10.8 ms / 4.25 ms (2.53) | 11 ms / 3.64 ms (3.01) | 13.8 ms / 8.51 ms (1.62) |
| DrawShapes | Case=DrawPolygon | 1.57 ms / 981 us (1.60) | 1.62 ms / 970 us (1.67) | 1.56 ms / 1.68 ms (0.93) |
| DrawShapes | Case=EllipseStressTest | 31.2 ms / 13 ms (2.40) | 36.9 ms / 11.3 ms (3.25) | 29.8 ms / 12.7 ms (2.35) |
| DrawShapes | Case=FillPathGradientBrush | 3.26 ms / 4.25 ms (0.77) | 5.14 ms / 2.42 ms (2.12) | 5.57 ms / 2.94 ms (1.89) |
| DrawShapes | Case=FillRectangle | 819 us / 887 us (0.92) | 826 us / 855 us (0.97) | 1.64 ms / 1.9 ms (0.86) |
| DrawShapes | Case=FillWithPattern | 495 us / 586 us (0.84) | 410 us / 506 us (0.81) | 489 us / 654 us (0.75) |
| MapRender | - | 45.7 ms / 34.9 ms (1.31) | 41 ms / 47.6 ms (0.86) | 29.5 ms / 36.8 ms (0.80) |
| ComplexVector | - | 424 ms / - | 411 ms / - | 554 ms / - |
| Processing | Case=Crop | 247 us / 846 us (0.29) | 212 us / 680 us (0.31) | 139 us / 779 us (0.18) |
| Processing | Case=Resize | 31.7 ms / 4.55 ms (6.97) | 30.9 ms / 5.58 ms (5.54) | 24.4 ms / 7.5 ms (3.25) |
| Processing | Case=Rotate | 57 ms / 17.6 ms (3.24) | 41.2 ms / 21.2 ms (1.94) | 30.5 ms / 21.8 ms (1.40) |
| Processing | Case=Skew | 31.5 ms / 16.5 ms (1.91) | 49.2 ms / 22.8 ms (2.16) | 31.4 ms / 22.7 ms (1.39) |
| GaussianBlur | - | - / 105 ms | - / 109 ms | - / 127 ms |
| Throughput | Workers=1, Workload=DrawScene | 18.8 ms / 21.7 ms (0.87) | 10.5 ms / 7.12 ms (1.47) | 12.9 ms / 13.4 ms (0.96) |
| Throughput | Workers=1, Workload=LoadResizeSave | 60.6 ms / 49.6 ms (1.22) | 68.4 ms / 52.7 ms (1.30) | 60.4 ms / 66 ms (0.91) |
| Throughput | Workers=2, Workload=DrawScene | 27.8 ms / 11.6 ms (2.39) | 17.2 ms / 13.4 ms (1.29) | 26.4 ms / 11.7 ms (2.25) |
| Throughput | Workers=2, Workload=LoadResizeSave | 74.5 ms / 75.3 ms (0.99) | 80.4 ms / 85.2 ms (0.94) | 117 ms / 59.4 ms (1.97) |
| Throughput | Workers=4, Workload=DrawScene | 39 ms / 28.7 ms (1.36) | 46.5 ms / 26.5 ms (1.75) | 27.2 ms / 13.3 ms (2.05) |
| Throughput | Workers=4, Workload=LoadResizeSave | 104 ms / 150 ms (0.69) | 139 ms / 176 ms (0.79) | 104 ms / 113 ms (0.91) |
| UiFrame | Case=AnimationTick | 15.9 ms / 5.38 ms (2.96) | 15.1 ms / 6.6 ms (2.29) | 6.32 ms / 6.06 ms (1.04) |
| UiFrame | Case=DataGrid | 13.6 ms / 6.17 ms (2.21) | 14.7 ms / 3.42 ms (4.28) | 10.5 ms / 2.94 ms (3.56) |
| UiFrame | Case=DirtyRegion | 601 us / 610 us (0.99) | 674 us / 244 us (2.76) | 284 us / 175 us (1.62) |
| UiFrame | Case=Effects | 150 ms / 80.4 ms (1.87) | 63.7 ms / 27.5 ms (2.31) | 50.4 ms / 27.1 ms (1.86) |
| UiFrame | Case=OpacityLayers | 41.1 ms / 24.5 ms (1.67) | 42.3 ms / 12.8 ms (3.30) | 14.6 ms / 14.1 ms (1.04) |
| UiFrame | Case=WindowFrame-1080p | 12.2 ms / 8.08 ms (1.51) | 8.99 ms / 6.04 ms (1.49) | 6.73 ms / 5.46 ms (1.23) |
| UiFrame | Case=WindowFrame-4K | 27 ms / 21.8 ms (1.24) | 33.8 ms / 20.9 ms (1.62) | 15.3 ms / 19.2 ms (0.80) |
| UiFrame | Case=WindowFrameZoom-1.25 | 20.4 ms / 14.2 ms (1.44) | 18.3 ms / 11.8 ms (1.55) | 9.21 ms / 9.7 ms (0.95) |
| UiFrame | Case=WindowFrameZoom-1.5 | 18.2 ms / 15.4 ms (1.18) | 23 ms / 13.3 ms (1.74) | 8.83 ms / 15.3 ms (0.58) |
| UiFrame | Case=WindowFrameZoom-2.0 | 30.4 ms / 28.2 ms (1.08) | 27.8 ms / 23.2 ms (1.20) | 19.3 ms / 21.6 ms (0.89) |
