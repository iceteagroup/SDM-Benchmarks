# iOS: configurations compared

Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). SkiaSharp TargetSize and other variants are in each configuration's report.md.

| Suite | Case | mono-default-rerun | nativeaot-net10-rerun | coreclr-rerun | nativeaot-rerun |
|---|---|---:|---:|---:|---:|
| LoadResizeSave | - | 215 ms / 309 ms (0.69) | 205 ms / 493 ms (0.42) | 187 ms / 357 ms (0.52) | 190 ms / 323 ms (0.59) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 23.7 ms / 21.4 ms (1.11) | 17.6 ms / 16.5 ms (1.07) | 13.8 ms / 14.7 ms (0.94) | 20.2 ms / 14 ms (1.45) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 24.4 ms / 14.6 ms (1.67) | 14 ms / 9.62 ms (1.45) | 9.77 ms / 12.4 ms (0.79) | 8.13 ms / 8.9 ms (0.91) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 22.4 ms / 15.8 ms (1.42) | 14.3 ms / 12.9 ms (1.11) | 11 ms / 10.5 ms (1.05) | 11.3 ms / 15.2 ms (0.75) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 143 ms / 34.9 ms (4.09) | 22.9 ms / 26.1 ms (0.88) | 19.3 ms / 20.8 ms (0.93) | 20.4 ms / 24.4 ms (0.84) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 22.4 ms / 15.4 ms (1.45) | 14.5 ms / 12 ms (1.21) | 11.3 ms / 10.7 ms (1.05) | 10.4 ms / 10.4 ms (1.00) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 18.7 ms / 23.2 ms (0.80) | 17.1 ms / 17.8 ms (0.96) | 12.8 ms / 14.3 ms (0.90) | 14.8 ms / 13.9 ms (1.06) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 182 ms / 171 ms (1.07) | 119 ms / 121 ms (0.98) | 96.7 ms / 112 ms (0.87) | 88 ms / 120 ms (0.74) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 155 ms / 93.9 ms (1.66) | 79.4 ms / 64.7 ms (1.23) | 103 ms / 68.6 ms (1.50) | 76.7 ms / 60.6 ms (1.27) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 142 ms / 126 ms (1.13) | 88.3 ms / 78.4 ms (1.13) | 112 ms / 72.8 ms (1.53) | 70 ms / 86.1 ms (0.81) |
| JpegEncode | Image=large.jpg, Quality=100 | 388 ms / 423 ms (0.92) | 254 ms / 288 ms (0.88) | 202 ms / 228 ms (0.88) | 216 ms / 245 ms (0.88) |
| JpegEncode | Image=large.jpg, Quality=75 | 281 ms / 189 ms (1.49) | 171 ms / 151 ms (1.13) | 134 ms / 121 ms (1.11) | 137 ms / 145 ms (0.94) |
| JpegEncode | Image=large.jpg, Quality=90 | 554 ms / 273 ms (2.02) | 219 ms / 273 ms (0.80) | 179 ms / 154 ms (1.16) | 182 ms / 181 ms (1.01) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 57.9 ms / 37.4 ms (1.55) | 27 ms / 22.9 ms (1.18) | 22.1 ms / 23.8 ms (0.93) | 21.5 ms / 21.3 ms (1.01) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 196 ms / 21.8 ms (8.97) | 22.5 ms / 13 ms (1.74) | 14.4 ms / 13.1 ms (1.10) | 13.7 ms / 13.8 ms (0.99) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 205 ms / 26.7 ms (7.69) | 20.4 ms / 16 ms (1.28) | 24.2 ms / 15.8 ms (1.53) | 16.4 ms / 20.4 ms (0.80) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 8.05 ms / 5.82 ms (1.38) | 4.35 ms / 4.84 ms (0.90) | 3.51 ms / 3.84 ms (0.92) | 3.26 ms / 4.1 ms (0.80) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 8.28 ms / 3.73 ms (2.22) | 3.16 ms / 2.94 ms (1.07) | 2.45 ms / 2.09 ms (1.17) | 2.25 ms / 2.06 ms (1.10) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 17.5 ms / 5.04 ms (3.47) | 3.3 ms / 4.1 ms (0.81) | 2.86 ms / 2.68 ms (1.07) | 2.11 ms / 2.67 ms (0.79) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 45.9 ms / 25 ms (1.83) | 17.3 ms / 20.1 ms (0.86) | 17.8 ms / 17 ms (1.05) | 19.3 ms / 18.5 ms (1.04) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 44.7 ms / 15.2 ms (2.94) | 13.8 ms / 9 ms (1.53) | 9.96 ms / 8.19 ms (1.22) | 8.43 ms / 9.3 ms (0.91) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 33.3 ms / 14.7 ms (2.27) | 14.4 ms / 12.4 ms (1.16) | 12.4 ms / 9.73 ms (1.27) | 9.91 ms / 13.8 ms (0.72) |
| JpegDecode | - | 560 ms / 317 ms (1.77) | 283 ms / 236 ms (1.20) | 194 ms / 157 ms (1.24) | 166 ms / 178 ms (0.93) |
| FillPolygon | Case=all-states | 172 ms / 29.5 ms (5.82) | 25.5 ms / 27.7 ms (0.92) | 25.5 ms / 23.8 ms (1.07) | 29.4 ms / 23.2 ms (1.27) |
| FillPolygon | Case=mississippi | 1.12 ms / 378 us (2.96) | 496 us / 279 us (1.78) | 429 us / 310 us (1.38) | 462 us / 340 us (1.36) |
| FillPolygon | Case=utah | 1.07 ms / 312 us (3.42) | 354 us / 195 us (1.81) | 381 us / 237 us (1.61) | 361 us / 204 us (1.77) |
| DrawText | Case=Decorated | 1.41 ms / 664 us (2.12) | 519 us / 419 us (1.24) | 2.94 ms / 352 us (8.35) | 525 us / 331 us (1.59) |
| DrawText | Case=Outlined | 43.8 ms / 18.1 ms (2.42) | 14.2 ms / 9.68 ms (1.47) | 17.1 ms / 9.7 ms (1.76) | 14.6 ms / 10.4 ms (1.40) |
| DrawText | Case=Plain | 1.14 ms / 526 us (2.18) | 450 us / 298 us (1.51) | 2.98 ms / 264 us (11.30) | 460 us / 263 us (1.75) |
| DrawText | Case=RepeatedGlyphs | 1.81 ms / 1.01 ms (1.80) | 461 us / 265 us (1.74) | 3.06 ms / 254 us (12.09) | 464 us / 267 us (1.74) |
| DrawShapes | Case=DrawBeziers | 14.6 ms / 6.73 ms (2.17) | 6.21 ms / 5.84 ms (1.06) | 9.18 ms / 4.04 ms (2.27) | 7.74 ms / 5.84 ms (1.32) |
| DrawShapes | Case=DrawPolygon | 1.68 ms / 1.55 ms (1.08) | 990 us / 923 us (1.07) | 1.39 ms / 990 us (1.41) | 1.22 ms / 887 us (1.38) |
| DrawShapes | Case=EllipseStressTest | 38.4 ms / 20.2 ms (1.90) | 19.8 ms / 12.6 ms (1.58) | 11.8 ms / 9.96 ms (1.18) | 10.5 ms / 8.85 ms (1.19) |
| DrawShapes | Case=FillPathGradientBrush | 3.36 ms / 3.34 ms (1.01) | 2.68 ms / 2.38 ms (1.13) | 2.63 ms / 2.03 ms (1.29) | 2.39 ms / 2.11 ms (1.13) |
| DrawShapes | Case=FillRectangle | 1.13 ms / 1.88 ms (0.60) | 697 us / 859 us (0.81) | 1.62 ms / 767 us (2.12) | 786 us / 816 us (0.96) |
| DrawShapes | Case=FillWithPattern | 392 us / 758 us (0.52) | 238 us / 710 us (0.34) | 259 us / 496 us (0.52) | 272 us / 491 us (0.55) |
| MapRender | - | 52 ms / 42.8 ms (1.22) | 28 ms / 43.6 ms (0.64) | 26.1 ms / 28.3 ms (0.92) | 27.8 ms / 27.4 ms (1.01) |
| ComplexVector | - | 1.14 s / - | 194 ms / - | 301 ms / - | 129 ms / - |
| Processing | Case=Crop | 614 us / 1.04 ms (0.59) | 110 us / 552 us (0.20) | 103 us / 619 us (0.17) | 108 us / 465 us (0.23) |
| Processing | Case=Resize | 73.3 ms / 6.63 ms (11.06) | 5.77 ms / 3.84 ms (1.50) | 6.72 ms / 5.07 ms (1.33) | 3.85 ms / 3.19 ms (1.21) |
| Processing | Case=Rotate | 295 ms / 27.9 ms (10.58) | 9.94 ms / 16.6 ms (0.60) | 8.3 ms / 16.4 ms (0.51) | 9.75 ms / 12.5 ms (0.78) |
| Processing | Case=Skew | 165 ms / 27.6 ms (5.95) | 8.16 ms / 13.5 ms (0.61) | 8.51 ms / 17 ms (0.50) | 5.8 ms / 11.2 ms (0.52) |
| GaussianBlur | - | - / 124 ms | - / 82.1 ms | - / 106 ms | - / 76.7 ms |
| Throughput | Workers=1, Workload=DrawScene | 36.2 ms / 14 ms (2.58) | 8.45 ms / 12.8 ms (0.66) | 7.28 ms / 4.83 ms (1.51) | 6.61 ms / 4.72 ms (1.40) |
| Throughput | Workers=1, Workload=LoadResizeSave | 77.3 ms / 60.4 ms (1.28) | 45.8 ms / 47.2 ms (0.97) | 37.7 ms / 38 ms (0.99) | 36 ms / 35.7 ms (1.01) |
| Throughput | Workers=2, Workload=DrawScene | 34.4 ms / 15.1 ms (2.27) | 5.72 ms / 5.74 ms (1.00) | 7.17 ms / 8.52 ms (0.84) | 7.45 ms / 6.87 ms (1.08) |
| Throughput | Workers=2, Workload=LoadResizeSave | 76.6 ms / 139 ms (0.55) | 37.9 ms / 57.6 ms (0.66) | 50.5 ms / 43.1 ms (1.17) | 45.6 ms / 44.3 ms (1.03) |
| Throughput | Workers=4, Workload=DrawScene | 50.3 ms / 30.7 ms (1.64) | 11.9 ms / 14.5 ms (0.82) | 14.7 ms / 14.4 ms (1.02) | 10.1 ms / 10.3 ms (0.98) |
| Throughput | Workers=4, Workload=LoadResizeSave | 120 ms / 205 ms (0.59) | 74.3 ms / 99.4 ms (0.75) | 89.3 ms / 74.6 ms (1.20) | 97.1 ms / 74.6 ms (1.30) |
| UiFrame | Case=AnimationTick | 14 ms / 7 ms (2.00) | 6.02 ms / 4.76 ms (1.26) | 8.55 ms / 6.39 ms (1.34) | 3.5 ms / 3.47 ms (1.01) |
| UiFrame | Case=DataGrid | 18.5 ms / 5.95 ms (3.10) | 9.47 ms / 2.7 ms (3.50) | 17.1 ms / 3.08 ms (5.57) | 5.73 ms / 2.03 ms (2.82) |
| UiFrame | Case=DirtyRegion | 632 us / 250 us (2.53) | 290 us / 143 us (2.03) | 801 us / 183 us (4.37) | 202 us / 129 us (1.57) |
| UiFrame | Case=Effects | 62.1 ms / 25.9 ms (2.40) | 11.4 ms / 22.8 ms (0.50) | 22.3 ms / 24.3 ms (0.92) | 8.56 ms / 15.8 ms (0.54) |
| UiFrame | Case=OpacityLayers | 53.3 ms / 16.1 ms (3.31) | 12.5 ms / 10.9 ms (1.14) | 12.7 ms / 11.5 ms (1.10) | 9.62 ms / 7.45 ms (1.29) |
| UiFrame | Case=WindowFrame-1080p | 12.9 ms / 7.32 ms (1.76) | 7.17 ms / 7.46 ms (0.96) | 7.97 ms / 4.55 ms (1.75) | 3.98 ms / 4.34 ms (0.92) |
| UiFrame | Case=WindowFrame-4K | 31.8 ms / 24 ms (1.32) | 14.4 ms / 16.5 ms (0.87) | 15.9 ms / 14.1 ms (1.13) | 8.18 ms / 16.1 ms (0.51) |
| UiFrame | Case=WindowFrameZoom-1.25 | 17.8 ms / 12.4 ms (1.44) | 7.72 ms / 7.63 ms (1.01) | 8.04 ms / 6.91 ms (1.16) | 7.54 ms / 7.69 ms (0.98) |
| UiFrame | Case=WindowFrameZoom-1.5 | 21.3 ms / 16.1 ms (1.33) | 7.28 ms / 10.9 ms (0.67) | 12 ms / 11 ms (1.09) | 7.57 ms / 9.63 ms (0.79) |
| UiFrame | Case=WindowFrameZoom-2.0 | 38.3 ms / 27.1 ms (1.41) | 16.3 ms / 16.7 ms (0.98) | 14.3 ms / 20.1 ms (0.71) | 11.1 ms / 15.5 ms (0.72) |
