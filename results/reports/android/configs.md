# Android: configurations compared

Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). SkiaSharp TargetSize and other variants are in each configuration's report.md.

| Suite | Case | default | default-rerun | fullaot | llvm | jit |
|---|---|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 575 ms / 1.07 s (0.54) | 219 ms / 467 ms (0.47) | 303 ms / 476 ms (0.64) | 121 ms / 472 ms (0.26) | 228 ms / 487 ms (0.47) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 45.3 ms / 37.1 ms (1.22) | 44 ms / 36.6 ms (1.20) | 140 ms / 38.7 ms (3.63) | 21.1 ms / 34.2 ms (0.62) | 43.5 ms / 36.7 ms (1.19) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 38.4 ms / 26.2 ms (1.46) | 35.6 ms / 24.4 ms (1.46) | 130 ms / 25.3 ms (5.14) | 16.5 ms / 24.1 ms (0.68) | 35.9 ms / 24.7 ms (1.46) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 40.1 ms / 29.1 ms (1.38) | 38.7 ms / 28.1 ms (1.38) | 132 ms / 28.2 ms (4.67) | 18.5 ms / 27.5 ms (0.67) | 37.5 ms / 28.1 ms (1.33) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 53.6 ms / 54.6 ms (0.98) | 51.8 ms / 54.7 ms (0.95) | 164 ms / 55.4 ms (2.96) | 38.3 ms / 51.3 ms (0.75) | 51.3 ms / 55.1 ms (0.93) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 39.1 ms / 29.2 ms (1.34) | 38.4 ms / 27.7 ms (1.39) | 137 ms / 28.9 ms (4.74) | 17.5 ms / 40.1 ms (0.44) | 38 ms / 27.9 ms (1.36) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 46.8 ms / 33.8 ms (1.38) | 42.4 ms / 33.4 ms (1.27) | 147 ms / 34.6 ms (4.24) | 21.2 ms / 32.2 ms (0.66) | 41.9 ms / 33.1 ms (1.27) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 293 ms / 273 ms (1.08) | 284 ms / 265 ms (1.07) | 927 ms / 269 ms (3.44) | 148 ms / 255 ms (0.58) | 283 ms / 269 ms (1.05) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 239 ms / 171 ms (1.40) | 236 ms / 166 ms (1.42) | 839 ms / 164 ms (5.10) | 113 ms / 162 ms (0.70) | 233 ms / 164 ms (1.42) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 262 ms / 208 ms (1.26) | 355 ms / 206 ms (1.72) | 870 ms / 205 ms (4.25) | 129 ms / 202 ms (0.64) | 255 ms / 205 ms (1.24) |
| JpegEncode | Image=large.jpg, Quality=100 | 1.3 s / 525 ms (2.48) | 572 ms / 530 ms (1.08) | 1.81 s / 630 ms (2.88) | 296 ms / 492 ms (0.60) | 566 ms / 586 ms (0.97) |
| JpegEncode | Image=large.jpg, Quality=75 | 1.56 s / 324 ms (4.81) | 456 ms / 307 ms (1.49) | 1.61 s / 313 ms (5.13) | 215 ms / 310 ms (0.69) | 461 ms / 324 ms (1.42) |
| JpegEncode | Image=large.jpg, Quality=90 | 1.96 s / 404 ms (4.84) | 508 ms / 388 ms (1.31) | 1.79 s / 394 ms (4.56) | 248 ms / 394 ms (0.63) | 504 ms / 400 ms (1.26) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 76.5 ms / 61.6 ms (1.24) | 71.9 ms / 60.3 ms (1.19) | 235 ms / 104 ms (2.27) | 34.7 ms / 59.2 ms (0.59) | 70.2 ms / 61.6 ms (1.14) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 96.9 ms / 39.6 ms (2.44) | 58 ms / 54.1 ms (1.07) | 208 ms / 66 ms (3.16) | 26.5 ms / 39.4 ms (0.67) | 58.3 ms / 40.2 ms (1.45) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 95.9 ms / 47.3 ms (2.02) | 64.1 ms / 46.1 ms (1.39) | 217 ms / 69.2 ms (3.13) | 29.4 ms / 45.2 ms (0.65) | 62.4 ms / 46.8 ms (1.33) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 16.7 ms / 9.49 ms (1.76) | 10.2 ms / 9.52 ms (1.07) | 30.8 ms / 27 ms (1.14) | 5.26 ms / 9.22 ms (0.57) | 10.3 ms / 9.39 ms (1.09) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 14.4 ms / 5.3 ms (2.71) | 7.18 ms / 5.24 ms (1.37) | 24.7 ms / 14.1 ms (1.75) | 3.32 ms / 5.04 ms (0.66) | 7.17 ms / 5.08 ms (1.41) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 13.3 ms / 6.57 ms (2.03) | 8.09 ms / 6.28 ms (1.29) | 26.9 ms / 8.36 ms (3.21) | 3.8 ms / 6.11 ms (0.62) | 8.05 ms / 6.28 ms (1.28) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 47.9 ms / 62.2 ms (0.77) | 46.5 ms / 41.8 ms (1.11) | 151 ms / 43.1 ms (3.51) | 22.9 ms / 39.6 ms (0.58) | 46.3 ms / 41.4 ms (1.12) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 36.9 ms / 24.6 ms (1.50) | 36.4 ms / 24.7 ms (1.48) | 132 ms / 25.3 ms (5.22) | 16.4 ms / 24.3 ms (0.67) | 35.8 ms / 25 ms (1.43) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 39.8 ms / 29.1 ms (1.37) | 39 ms / 29.1 ms (1.34) | 137 ms / 29 ms (4.71) | 18.2 ms / 27.6 ms (0.66) | 38.8 ms / 28.5 ms (1.36) |
| JpegDecode | - | 1.13 s / 504 ms (2.24) | 1.08 s / 491 ms (2.21) | 1.36 s / 403 ms (3.37) | 504 ms / 378 ms (1.34) | 1.09 s / 383 ms (2.86) |
| FillPolygon | Case=all-states | 41.7 ms / 24.4 ms (1.71) | 38.9 ms / 23.3 ms (1.67) | 41.4 ms / 23.6 ms (1.75) | 30.4 ms / 24.4 ms (1.25) | 40.1 ms / 23.9 ms (1.68) |
| FillPolygon | Case=mississippi | 1.04 ms / 292 us (3.56) | 994 us / 280 us (3.55) | 1.01 ms / 294 us (3.44) | 714 us / 285 us (2.50) | 1.05 ms / 288 us (3.67) |
| FillPolygon | Case=utah | 1 ms / 198 us (5.05) | 1.01 ms / 200 us (5.07) | 1.03 ms / 204 us (5.04) | 697 us / 194 us (3.59) | 1.01 ms / 198 us (5.13) |
| DrawText | Case=Decorated | 2.12 ms / 365 us (5.82) | 2.06 ms / 357 us (5.78) | 2.53 ms / 369 us (6.87) | 1.64 ms / 358 us (4.59) | 1.97 ms / 353 us (5.60) |
| DrawText | Case=Outlined | 48.6 ms / 11.5 ms (4.22) | 47.3 ms / 11.4 ms (4.16) | 51.4 ms / 12 ms (4.30) | 24.7 ms / 11.7 ms (2.12) | 47.7 ms / 11.3 ms (4.24) |
| DrawText | Case=Plain | 2.81 ms / 274 us (10.26) | 1.91 ms / 273 us (7.01) | 2.52 ms / 273 us (9.24) | 1.01 ms / 258 us (3.90) | 1.9 ms / 262 us (7.23) |
| DrawText | Case=RepeatedGlyphs | 2.14 ms / 273 us (7.85) | 2.1 ms / 269 us (7.81) | 2.59 ms / 279 us (9.28) | 1.03 ms / 262 us (3.95) | 2.06 ms / 266 us (7.75) |
| DrawShapes | Case=DrawBeziers | 19.1 ms / 4.77 ms (3.99) | 17.7 ms / 4.77 ms (3.71) | 29.8 ms / 4.97 ms (6.00) | 11.9 ms / 4.92 ms (2.42) | 18.2 ms / 4.46 ms (4.08) |
| DrawShapes | Case=DrawPolygon | 2.97 ms / 1.13 ms (2.63) | 2.98 ms / 1.08 ms (2.76) | 3.28 ms / 1.1 ms (2.99) | 1.97 ms / 1.07 ms (1.83) | 3.06 ms / 1.07 ms (2.85) |
| DrawShapes | Case=EllipseStressTest | 40.6 ms / 7.68 ms (5.28) | 38.8 ms / 7.33 ms (5.30) | 40.6 ms / 7.67 ms (5.29) | 24.5 ms / 7.46 ms (3.28) | 39.1 ms / 7.2 ms (5.43) |
| DrawShapes | Case=FillPathGradientBrush | 12.6 ms / 2.25 ms (5.59) | 12.8 ms / 2.16 ms (5.95) | 13.1 ms / 2.21 ms (5.94) | 4.08 ms / 2.25 ms (1.82) | 11.9 ms / 2.16 ms (5.49) |
| DrawShapes | Case=FillRectangle | 2.13 ms / 1.08 ms (1.97) | 1.97 ms / 1 ms (1.97) | 3.1 ms / 1.05 ms (2.94) | 994 us / 991 us (1.00) | 1.92 ms / 975 us (1.97) |
| DrawShapes | Case=FillWithPattern | 689 us / 448 us (1.54) | 876 us / 442 us (1.98) | 808 us / 438 us (1.84) | 419 us / 430 us (0.97) | 709 us / 434 us (1.64) |
| MapRender | - | 62.3 ms / 34.8 ms (1.79) | 60.5 ms / 34.9 ms (1.73) | 64.7 ms / 37.8 ms (1.71) | 42.1 ms / 36.3 ms (1.16) | 61.5 ms / 33.4 ms (1.84) |
| ComplexVector | - | 671 ms / - | 675 ms / - | 776 ms / - | 253 ms / - | 650 ms / - |
| Processing | Case=Crop | 195 us / 1.11 ms (0.17) | 204 us / 1.1 ms (0.19) | 321 us / 1.16 ms (0.28) | 136 us / 1.11 ms (0.12) | 199 us / 1.08 ms (0.18) |
| Processing | Case=Resize | 34.9 ms / 4.87 ms (7.17) | 35.6 ms / 4.78 ms (7.46) | 240 ms / 4.99 ms (48.00) | 18.2 ms / 4.93 ms (3.70) | 33.9 ms / 4.83 ms (7.01) |
| Processing | Case=Rotate | 74.3 ms / 33 ms (2.25) | 74.4 ms / 31.2 ms (2.38) | 125 ms / 30.9 ms (4.06) | 59.8 ms / 31.4 ms (1.90) | 74.1 ms / 31.9 ms (2.32) |
| Processing | Case=Skew | 68.4 ms / 24.9 ms (2.75) | 69.2 ms / 24 ms (2.88) | 116 ms / 24.2 ms (4.80) | 54.7 ms / 23.6 ms (2.31) | 66.7 ms / 24.5 ms (2.72) |
| GaussianBlur | - | - / 30.5 ms | - / 29 ms | - / 30.3 ms | - / 30.8 ms | - / 31.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 24.2 ms / 3.26 ms (7.41) | 16.6 ms / 3.29 ms (5.06) | 17.9 ms / 3.56 ms (5.03) | 9.58 ms / 3.37 ms (2.84) | 16.6 ms / 5.07 ms (3.29) |
| Throughput | Workers=1, Workload=LoadResizeSave | 112 ms / 78.9 ms (1.41) | 112 ms / 78.5 ms (1.43) | 214 ms / 76.3 ms (2.80) | 55 ms / 77 ms (0.71) | 114 ms / 78.5 ms (1.45) |
| Throughput | Workers=2, Workload=DrawScene | 24.8 ms / 5.09 ms (4.88) | 25.3 ms / 5.14 ms (4.93) | 26.9 ms / 5.35 ms (5.03) | 16.3 ms / 5.36 ms (3.05) | 24.9 ms / 5.14 ms (4.85) |
| Throughput | Workers=2, Workload=LoadResizeSave | 166 ms / 129 ms (1.29) | 164 ms / 129 ms (1.27) | 320 ms / 130 ms (2.47) | 82.7 ms / 126 ms (0.66) | 162 ms / 128 ms (1.27) |
| Throughput | Workers=4, Workload=DrawScene | 49.3 ms / 10.9 ms (4.53) | 50.3 ms / 10.6 ms (4.74) | 56.1 ms / 11.4 ms (4.90) | 32.4 ms / 10.5 ms (3.09) | 54.2 ms / 10 ms (5.41) |
| Throughput | Workers=4, Workload=LoadResizeSave | 326 ms / 256 ms (1.27) | 330 ms / 251 ms (1.31) | 647 ms / 252 ms (2.57) | 163 ms / 251 ms (0.65) | 327 ms / 253 ms (1.30) |
