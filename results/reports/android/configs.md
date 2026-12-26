# Android: configurations compared

Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). SkiaSharp TargetSize and other variants are in each configuration's report.md.

| Suite | Case | default | default-rerun | llvm |
|---|---|---:|---:|---:|
| LoadResizeSave | - | 218 ms / 493 ms (0.44) | 220 ms / 501 ms (0.44) | 78.9 ms / 319 ms (0.25) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 40.9 ms / 35.7 ms (1.14) | 40.3 ms / 35.7 ms (1.13) | 15.4 ms / 22.6 ms (0.68) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 34 ms / 23.6 ms (1.45) | 33.2 ms / 23.4 ms (1.41) | 11.9 ms / 13.2 ms (0.90) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 36.5 ms / 27 ms (1.35) | 35.9 ms / 27.1 ms (1.32) | 12.8 ms / 16.3 ms (0.78) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 50.5 ms / 54 ms (0.94) | 49.4 ms / 54.1 ms (0.91) | 20 ms / 34.8 ms (0.57) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 36.4 ms / 26.8 ms (1.36) | 36.2 ms / 26.7 ms (1.36) | 13.5 ms / 16.1 ms (0.84) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 40.7 ms / 32.1 ms (1.27) | 40.1 ms / 32 ms (1.25) | 14.5 ms / 20.5 ms (0.71) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 266 ms / 265 ms (1.00) | 264 ms / 265 ms (0.99) | 101 ms / 159 ms (0.64) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 212 ms / 161 ms (1.32) | 207 ms / 162 ms (1.27) | 73.2 ms / 92.9 ms (0.79) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 232 ms / 200 ms (1.16) | 229 ms / 203 ms (1.13) | 81.7 ms / 121 ms (0.68) |
| JpegEncode | Image=large.jpg, Quality=100 | 524 ms / 510 ms (1.03) | 524 ms / 506 ms (1.04) | 198 ms / 310 ms (0.64) |
| JpegEncode | Image=large.jpg, Quality=75 | 410 ms / 305 ms (1.35) | 405 ms / 310 ms (1.31) | 137 ms / 179 ms (0.77) |
| JpegEncode | Image=large.jpg, Quality=90 | 469 ms / 387 ms (1.21) | 464 ms / 386 ms (1.20) | 159 ms / 238 ms (0.67) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 67.5 ms / 59.8 ms (1.13) | 66.7 ms / 59.4 ms (1.12) | 24.9 ms / 35.8 ms (0.70) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 55.8 ms / 37.9 ms (1.47) | 54.5 ms / 37.8 ms (1.44) | 18.8 ms / 21.4 ms (0.88) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 59.9 ms / 44.4 ms (1.35) | 59.4 ms / 44.6 ms (1.33) | 24.5 ms / 25.8 ms (0.95) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 9.72 ms / 9.29 ms (1.05) | 9.74 ms / 9.26 ms (1.05) | 3.7 ms / 5.6 ms (0.66) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 6.76 ms / 4.94 ms (1.37) | 6.7 ms / 4.94 ms (1.36) | 2.37 ms / 2.82 ms (0.84) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 7.56 ms / 6.14 ms (1.23) | 7.57 ms / 6.16 ms (1.23) | 2.73 ms / 3.55 ms (0.77) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 45.2 ms / 41 ms (1.10) | 45 ms / 40.8 ms (1.10) | 18.5 ms / 24.6 ms (0.75) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 34.9 ms / 23.7 ms (1.47) | 34.1 ms / 23.6 ms (1.45) | 11.9 ms / 13.3 ms (0.89) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 37.2 ms / 27.5 ms (1.35) | 37.1 ms / 27.5 ms (1.35) | 13.6 ms / 15.7 ms (0.86) |
| JpegDecode | - | 968 ms / 408 ms (2.37) | 971 ms / 415 ms (2.34) | 266 ms / 248 ms (1.07) |
| FillPolygon | Case=all-states | 35.2 ms / 20.5 ms (1.72) | 35.4 ms / 20.7 ms (1.71) | 17.1 ms / 15.1 ms (1.14) |
| FillPolygon | Case=mississippi | 945 us / 260 us (3.64) | 992 us / 264 us (3.76) | 371 us / 133 us (2.79) |
| FillPolygon | Case=utah | 958 us / 207 us (4.64) | 1.06 ms / 209 us (5.08) | 373 us / 99.8 us (3.74) |
| DrawText | Case=Decorated | 2.07 ms / 324 us (6.39) | 2.29 ms / 327 us (7.00) | 548 us / 194 us (2.82) |
| DrawText | Case=Outlined | 47.7 ms / 11.6 ms (4.12) | 47.7 ms / 11.5 ms (4.16) | 14.2 ms / 7.06 ms (2.01) |
| DrawText | Case=Plain | 1.94 ms / 252 us (7.69) | 2.09 ms / 252 us (8.29) | 494 us / 150 us (3.29) |
| DrawText | Case=RepeatedGlyphs | 2.22 ms / 260 us (8.53) | 2.31 ms / 265 us (8.74) | 554 us / 150 us (3.70) |
| DrawShapes | Case=DrawBeziers | 17 ms / 5.19 ms (3.28) | 17.1 ms / 4.39 ms (3.89) | 6.34 ms / 2.68 ms (2.37) |
| DrawShapes | Case=DrawPolygon | 2.78 ms / 1.01 ms (2.75) | 2.81 ms / 996 us (2.82) | 1.01 ms / 593 us (1.70) |
| DrawShapes | Case=EllipseStressTest | 39.5 ms / 7.04 ms (5.62) | 37.1 ms / 7.02 ms (5.28) | 13.7 ms / 4.5 ms (3.04) |
| DrawShapes | Case=FillPathGradientBrush | 10.6 ms / 2.38 ms (4.43) | 10.5 ms / 2.37 ms (4.43) | 2.38 ms / 1.56 ms (1.52) |
| DrawShapes | Case=FillRectangle | 1.91 ms / 923 us (2.07) | 1.9 ms / 933 us (2.04) | 470 us / 462 us (1.02) |
| DrawShapes | Case=FillWithPattern | 696 us / 439 us (1.58) | 679 us / 416 us (1.63) | 229 us / 251 us (0.91) |
| MapRender | - | 53.7 ms / 32.4 ms (1.66) | 51.9 ms / 32.1 ms (1.62) | 18.3 ms / 22.5 ms (0.81) |
| ComplexVector | - | 588 ms / - | 573 ms / - | 128 ms / - |
| Processing | Case=Crop | 205 us / 1.06 ms (0.19) | 202 us / 1.06 ms (0.19) | 70.9 us / 645 us (0.11) |
| Processing | Case=Resize | 19.2 ms / 5.17 ms (3.71) | 19.4 ms / 5.11 ms (3.79) | 5.94 ms / 3.31 ms (1.79) |
| Processing | Case=Rotate | 39.8 ms / 29.8 ms (1.33) | 38.1 ms / 29.9 ms (1.27) | 16.8 ms / 21.8 ms (0.77) |
| Processing | Case=Skew | 35.6 ms / 25.8 ms (1.38) | 35 ms / 24.9 ms (1.41) | 14.7 ms / 19.7 ms (0.75) |
| GaussianBlur | - | - / 24.8 ms | - / 25.5 ms | - / 17.1 ms |
| Throughput | Workers=1, Workload=DrawScene | 15.4 ms / 3.22 ms (4.78) | 15.4 ms / 3.16 ms (4.88) | 5.25 ms / 1.91 ms (2.75) |
| Throughput | Workers=1, Workload=LoadResizeSave | 107 ms / 84.1 ms (1.27) | 106 ms / 82.4 ms (1.28) | 29.4 ms / 50.8 ms (0.58) |
| Throughput | Workers=2, Workload=DrawScene | 16.1 ms / 3.55 ms (4.54) | 15.9 ms / 3.38 ms (4.70) | 5.61 ms / 2.07 ms (2.71) |
| Throughput | Workers=2, Workload=LoadResizeSave | 109 ms / 86.3 ms (1.26) | 107 ms / 95.9 ms (1.12) | 31.5 ms / 51 ms (0.62) |
| Throughput | Workers=4, Workload=DrawScene | 32.4 ms / 6.53 ms (4.97) | 31.7 ms / 6.61 ms (4.80) | 11.7 ms / 4.07 ms (2.88) |
| Throughput | Workers=4, Workload=LoadResizeSave | 217 ms / 172 ms (1.26) | 214 ms / 177 ms (1.21) | 61.7 ms / 103 ms (0.60) |
