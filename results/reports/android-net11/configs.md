# Android: configurations compared

Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). SkiaSharp TargetSize and other variants are in each configuration's report.md.

| Suite | Case | mono-default | mono-llvm | coreclr | nativeaot |
|---|---|---:|---:|---:|---:|
| LoadResizeSave | - | 162 ms / 378 ms (0.43) | 104 ms / 374 ms (0.28) | 89.4 ms / 380 ms (0.24) | 80.9 ms / 369 ms (0.22) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 30 ms / 26.4 ms (1.14) | 19.2 ms / 26 ms (0.74) | 15 ms / 26.4 ms (0.57) | 14.8 ms / 25.2 ms (0.59) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 25 ms / 16.8 ms (1.49) | 15.6 ms / 16.8 ms (0.93) | 11.2 ms / 16.8 ms (0.67) | 11 ms / 16.5 ms (0.67) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 26.2 ms / 19.6 ms (1.34) | 16.6 ms / 19.3 ms (0.86) | 12.5 ms / 19.4 ms (0.64) | 12.4 ms / 18.9 ms (0.65) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 36.9 ms / 41.1 ms (0.90) | 23.3 ms / 40.1 ms (0.58) | 19.1 ms / 39.2 ms (0.49) | 19.1 ms / 39.3 ms (0.48) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 26.1 ms / 19.4 ms (1.34) | 16.4 ms / 21.7 ms (0.76) | 12.5 ms / 19.1 ms (0.66) | 12.4 ms / 18.8 ms (0.66) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 29.3 ms / 23.5 ms (1.25) | 18.3 ms / 23 ms (0.80) | 14.5 ms / 22.6 ms (0.64) | 14.4 ms / 22.7 ms (0.64) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 202 ms / 205 ms (0.99) | 127 ms / 197 ms (0.64) | 99.2 ms / 196 ms (0.51) | 96.9 ms / 194 ms (0.50) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 155 ms / 121 ms (1.28) | 96.8 ms / 120 ms (0.80) | 71.7 ms / 120 ms (0.60) | 71.2 ms / 120 ms (0.59) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 173 ms / 152 ms (1.14) | 108 ms / 150 ms (0.72) | 80.8 ms / 146 ms (0.55) | 79.3 ms / 144 ms (0.55) |
| JpegEncode | Image=large.jpg, Quality=100 | 393 ms / 394 ms (1.00) | 253 ms / 377 ms (0.67) | 202 ms / 387 ms (0.52) | 200 ms / 372 ms (0.54) |
| JpegEncode | Image=large.jpg, Quality=75 | 311 ms / 236 ms (1.32) | 194 ms / 237 ms (0.82) | 144 ms / 233 ms (0.62) | 137 ms / 230 ms (0.60) |
| JpegEncode | Image=large.jpg, Quality=90 | 350 ms / 301 ms (1.16) | 219 ms / 294 ms (0.75) | 169 ms / 294 ms (0.57) | 161 ms / 281 ms (0.57) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 50.4 ms / 45.7 ms (1.10) | 31.7 ms / 44.4 ms (0.72) | 24.3 ms / 44.3 ms (0.55) | 23.4 ms / 41.9 ms (0.56) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 41.7 ms / 28.7 ms (1.45) | 25.6 ms / 27.3 ms (0.94) | 18.4 ms / 26.9 ms (0.69) | 18 ms / 26.4 ms (0.68) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 44.9 ms / 34.1 ms (1.32) | 28 ms / 32.8 ms (0.85) | 20.4 ms / 33.4 ms (0.61) | 20 ms / 31.2 ms (0.64) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 7.23 ms / 7.07 ms (1.02) | 4.71 ms / 6.78 ms (0.69) | 3.84 ms / 6.67 ms (0.58) | 3.8 ms / 6.68 ms (0.57) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 5.02 ms / 3.53 ms (1.42) | 3.18 ms / 3.45 ms (0.92) | 2.32 ms / 3.42 ms (0.68) | 2.29 ms / 3.4 ms (0.67) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 5.62 ms / 4.48 ms (1.26) | 3.65 ms / 4.3 ms (0.85) | 2.81 ms / 4.26 ms (0.66) | 2.74 ms / 4.25 ms (0.65) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 33.1 ms / 31.1 ms (1.06) | 21.5 ms / 30.3 ms (0.71) | 16.9 ms / 29.9 ms (0.56) | 16.7 ms / 29.4 ms (0.57) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 24.8 ms / 16.9 ms (1.47) | 15.8 ms / 16.9 ms (0.93) | 11.2 ms / 16.7 ms (0.67) | 11 ms / 16.4 ms (0.67) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 26.8 ms / 19.8 ms (1.35) | 17.2 ms / 19.5 ms (0.88) | 13 ms / 19.4 ms (0.67) | 12.7 ms / 19.3 ms (0.66) |
| JpegDecode | - | 609 ms / 289 ms (2.10) | 344 ms / 293 ms (1.17) | 196 ms / 293 ms (0.67) | 188 ms / 289 ms (0.65) |
| FillPolygon | Case=all-states | 31.7 ms / 22.9 ms (1.39) | 25 ms / 20.3 ms (1.23) | 19.6 ms / 23 ms (0.85) | 20 ms / 21.5 ms (0.93) |
| FillPolygon | Case=mississippi | 907 us / 303 us (2.99) | 618 us / 300 us (2.06) | 369 us / 298 us (1.24) | 378 us / 309 us (1.22) |
| FillPolygon | Case=utah | 912 us / 277 us (3.30) | 631 us / 282 us (2.23) | 379 us / 273 us (1.39) | 380 us / 282 us (1.35) |
| DrawText | Case=Decorated | 1.43 ms / 322 us (4.44) | 741 us / 325 us (2.28) | 421 us / 305 us (1.38) | 454 us / 297 us (1.53) |
| DrawText | Case=Outlined | 31.8 ms / 8.86 ms (3.58) | 17.9 ms / 8.75 ms (2.05) | 17.1 ms / 8.86 ms (1.93) | 18 ms / 8.78 ms (2.05) |
| DrawText | Case=Plain | 1.31 ms / 267 us (4.90) | 687 us / 265 us (2.59) | 372 us / 255 us (1.46) | 415 us / 247 us (1.68) |
| DrawText | Case=RepeatedGlyphs | 1.46 ms / 267 us (5.45) | 715 us / 262 us (2.72) | 364 us / 254 us (1.44) | 418 us / 246 us (1.70) |
| DrawShapes | Case=DrawBeziers | 11.1 ms / 3.37 ms (3.30) | 7.47 ms / 3.37 ms (2.22) | 5.54 ms / 3.26 ms (1.70) | 5.72 ms / 3.25 ms (1.76) |
| DrawShapes | Case=DrawPolygon | 1.97 ms / 813 us (2.42) | 1.37 ms / 802 us (1.70) | 949 us / 804 us (1.18) | 963 us / 801 us (1.20) |
| DrawShapes | Case=EllipseStressTest | 24.8 ms / 5.64 ms (4.40) | 16.4 ms / 5.61 ms (2.93) | 11.4 ms / 5.51 ms (2.07) | 11.6 ms / 5.61 ms (2.07) |
| DrawShapes | Case=FillPathGradientBrush | 5.98 ms / 2.06 ms (2.91) | 3.08 ms / 2.06 ms (1.50) | 3.01 ms / 2.04 ms (1.47) | 3.08 ms / 2.04 ms (1.51) |
| DrawShapes | Case=FillRectangle | 1.36 ms / 751 us (1.81) | 814 us / 723 us (1.13) | 549 us / 639 us (0.86) | 580 us / 653 us (0.89) |
| DrawShapes | Case=FillWithPattern | 507 us / 309 us (1.64) | 335 us / 305 us (1.10) | 218 us / 306 us (0.71) | 217 us / 303 us (0.72) |
| MapRender | - | 36.6 ms / 25.5 ms (1.44) | 21.8 ms / 24.6 ms (0.88) | 16.9 ms / 26.4 ms (0.64) | 17.9 ms / 24.4 ms (0.73) |
| ComplexVector | - | 347 ms / - | 150 ms / - | 123 ms / - | 122 ms / - |
| Processing | Case=Crop | 259 us / 1.05 ms (0.25) | 250 us / 1.14 ms (0.22) | 247 us / 1.14 ms (0.22) | 263 us / 1.05 ms (0.25) |
| Processing | Case=Resize | 11.8 ms / 4.34 ms (2.72) | 6.79 ms / 4.35 ms (1.56) | 5.31 ms / 4.34 ms (1.22) | 4.52 ms / 4.3 ms (1.05) |
| Processing | Case=Rotate | 25 ms / 26.6 ms (0.94) | 20.7 ms / 25.4 ms (0.81) | 17.2 ms / 27.4 ms (0.63) | 14.1 ms / 24.1 ms (0.59) |
| Processing | Case=Skew | 22.9 ms / 25.5 ms (0.90) | 18.1 ms / 22 ms (0.82) | 14.7 ms / 25.6 ms (0.58) | 12.9 ms / 21.1 ms (0.61) |
| GaussianBlur | - | - / 23.4 ms | - / 23 ms | - / 25 ms | - / 20.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 10.4 ms / 2.63 ms (3.95) | 6.44 ms / 2.58 ms (2.50) | 4.43 ms / 2.52 ms (1.76) | 4.49 ms / 2.49 ms (1.81) |
| Throughput | Workers=1, Workload=LoadResizeSave | 69.1 ms / 61.5 ms (1.12) | 38.3 ms / 59.6 ms (0.64) | 40.3 ms / 61 ms (0.66) | 37.2 ms / 59.4 ms (0.63) |
| Throughput | Workers=2, Workload=DrawScene | 10.8 ms / 2.81 ms (3.83) | 6.63 ms / 2.67 ms (2.48) | 4.44 ms / 2.57 ms (1.73) | 4.55 ms / 2.57 ms (1.77) |
| Throughput | Workers=2, Workload=LoadResizeSave | 71 ms / 62.9 ms (1.13) | 41 ms / 61.5 ms (0.67) | 41.2 ms / 65.4 ms (0.63) | 38.5 ms / 63.1 ms (0.61) |
| Throughput | Workers=4, Workload=DrawScene | 21.7 ms / 5.48 ms (3.95) | 13.2 ms / 5.4 ms (2.45) | 9.27 ms / 5.18 ms (1.79) | 9.31 ms / 5.16 ms (1.80) |
| Throughput | Workers=4, Workload=LoadResizeSave | 146 ms / 129 ms (1.14) | 79.2 ms / 124 ms (0.64) | 83.7 ms / 126 ms (0.66) | 76.3 ms / 124 ms (0.62) |
