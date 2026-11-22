# iOS: configurations compared

Mean time per operation, SDM new / SkiaSharp, in brackets the ratio (below 1 = SDM faster). SkiaSharp TargetSize and other variants are in each configuration's report.md.

| Suite | Case | default | default-rerun | jit | aot | llvm | nativeaot | interpreter |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 412 ms / 419 ms (0.98) | 311 ms / 350 ms (0.89) | 499 ms / 407 ms (1.23) | 665 ms / 360 ms (1.85) | 341 ms / 366 ms (0.93) | 285 ms / 389 ms (0.73) | 7.18 s / 339 ms (21.17) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.6 ms / 13.1 ms (0.96) | 13 ms / 11 ms (1.19) | 13.6 ms / 12.5 ms (1.09) | 23 ms / 12.9 ms (1.78) | 13.1 ms / 11.8 ms (1.11) | 9.56 ms / 10.8 ms (0.89) | 862 ms / 12.5 ms (69.04) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.7 ms / 7.39 ms (1.58) | 9.63 ms / 6.69 ms (1.44) | 10.5 ms / 7.19 ms (1.46) | 19.3 ms / 7.19 ms (2.68) | 10.1 ms / 6.83 ms (1.48) | 6.42 ms / 6.47 ms (0.99) | 816 ms / 6.5 ms (125.47) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 11.6 ms / 9.03 ms (1.29) | 10.3 ms / 8.03 ms (1.28) | 11.5 ms / 8.82 ms (1.31) | 19.7 ms / 9.1 ms (2.17) | 10.8 ms / 8.56 ms (1.27) | 7.18 ms / 7.9 ms (0.91) | 843 ms / 8.2 ms (102.81) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 15.2 ms / 21.2 ms (0.72) | 14.4 ms / 18.8 ms (0.77) | 15.1 ms / 20.4 ms (0.74) | 27.6 ms / 22.1 ms (1.25) | 14.6 ms / 19.7 ms (0.74) | 13.5 ms / 20 ms (0.67) | 898 ms / 19.2 ms (46.85) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 11.1 ms / 9.05 ms (1.22) | 10.3 ms / 8.22 ms (1.25) | 11.4 ms / 9.1 ms (1.25) | 20.8 ms / 8.96 ms (2.32) | 11.2 ms / 8.77 ms (1.28) | 7.12 ms / 7.92 ms (0.90) | 846 ms / 8.15 ms (103.77) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.3 ms / 11.1 ms (1.11) | 11 ms / 10.3 ms (1.07) | 12.2 ms / 12.4 ms (0.99) | 21.5 ms / 12 ms (1.78) | 11.9 ms / 11.2 ms (1.06) | 8.4 ms / 10 ms (0.84) | 861 ms / 10.4 ms (82.96) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 87.1 ms / 90.8 ms (0.96) | 77.6 ms / 90.6 ms (0.86) | 87.2 ms / 91.1 ms (0.96) | 159 ms / 96.6 ms (1.65) | 80.9 ms / 87.6 ms (0.92) | 63.1 ms / 83.3 ms (0.76) | 5.39 s / 88.7 ms (60.71) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 71 ms / 51.9 ms (1.37) | 62.9 ms / 46 ms (1.37) | 67.5 ms / 53.5 ms (1.26) | 122 ms / 52.5 ms (2.32) | 67.5 ms / 50.3 ms (1.34) | 46 ms / 44.7 ms (1.03) | 5.18 s / 45.6 ms (113.75) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 74.4 ms / 69 ms (1.08) | 67.3 ms / 61.3 ms (1.10) | 76.1 ms / 66.2 ms (1.15) | 130 ms / 73.6 ms (1.77) | 68.2 ms / 66.4 ms (1.03) | 54.2 ms / 61.9 ms (0.87) | 5.21 s / 61.5 ms (84.66) |
| JpegEncode | Image=large.jpg, Quality=100 | 177 ms / 167 ms (1.06) | 155 ms / 160 ms (0.97) | 178 ms / 175 ms (1.02) | 294 ms / 180 ms (1.64) | 167 ms / 165 ms (1.01) | 133 ms / 177 ms (0.75) | 10.8 s / 162 ms (66.83) |
| JpegEncode | Image=large.jpg, Quality=75 | 143 ms / 90 ms (1.59) | 120 ms / 83.9 ms (1.44) | 139 ms / 89.6 ms (1.55) | 239 ms / 95.2 ms (2.52) | 128 ms / 87 ms (1.47) | 90.3 ms / 97.4 ms (0.93) | 10.2 s / 84.7 ms (120.44) |
| JpegEncode | Image=large.jpg, Quality=90 | 152 ms / 129 ms (1.17) | 132 ms / 114 ms (1.15) | 157 ms / 120 ms (1.30) | 262 ms / 125 ms (2.10) | 138 ms / 115 ms (1.20) | 111 ms / 129 ms (0.87) | 10.5 s / 116 ms (90.39) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.7 ms / 21.1 ms (1.03) | 20.9 ms / 18.5 ms (1.13) | 22.5 ms / 21.1 ms (1.07) | 37.2 ms / 21.3 ms (1.75) | 21.3 ms / 19 ms (1.12) | 16.4 ms / 20.2 ms (0.81) | 1.42 s / 20.3 ms (70.03) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.6 ms / 12 ms (1.56) | 16 ms / 10.4 ms (1.53) | 17.9 ms / 11.8 ms (1.52) | 29.6 ms / 11.3 ms (2.61) | 16.8 ms / 10.8 ms (1.56) | 12.6 ms / 11.9 ms (1.05) | 1.33 s / 10.2 ms (130.05) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 18.4 ms / 15.4 ms (1.20) | 17.2 ms / 13.5 ms (1.27) | 19.6 ms / 14.1 ms (1.38) | 32.4 ms / 14.8 ms (2.19) | 19 ms / 13.3 ms (1.43) | 14.2 ms / 14.9 ms (0.95) | 1.36 s / 13.7 ms (98.62) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.89 ms / 3.66 ms (0.79) | 2.61 ms / 3.7 ms (0.71) | 3.1 ms / 3.61 ms (0.86) | 5.62 ms / 3.75 ms (1.50) | 2.73 ms / 3.61 ms (0.76) | 2.72 ms / 3.9 ms (0.70) | 178 ms / 3.37 ms (52.85) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.05 ms / 1.77 ms (1.15) | 1.91 ms / 1.55 ms (1.23) | 2.39 ms / 1.72 ms (1.39) | 3.96 ms / 1.81 ms (2.19) | 1.96 ms / 1.8 ms (1.09) | 1.5 ms / 1.84 ms (0.82) | 156 ms / 1.57 ms (99.46) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.32 ms / 2.34 ms (0.99) | 2.08 ms / 2.1 ms (0.99) | 2.5 ms / 2.18 ms (1.14) | 4.34 ms / 2.31 ms (1.88) | 2.18 ms / 2.18 ms (1.00) | 1.93 ms / 2.42 ms (0.79) | 156 ms / 2.09 ms (74.72) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 12.9 ms / 15.7 ms (0.82) | 13 ms / 13.1 ms (1.00) | 14.3 ms / 13.7 ms (1.05) | 24.8 ms / 15.3 ms (1.62) | 13.1 ms / 14.2 ms (0.93) | 10.5 ms / 12.7 ms (0.83) | 916 ms / 14.4 ms (63.60) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 10.7 ms / 7.61 ms (1.40) | 10.5 ms / 7.18 ms (1.47) | 11.2 ms / 7.33 ms (1.52) | 18.2 ms / 7.18 ms (2.54) | 10.3 ms / 6.92 ms (1.49) | 6.18 ms / 6.57 ms (0.94) | 841 ms / 6.67 ms (126.12) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 11.3 ms / 9.45 ms (1.20) | 11.9 ms / 8.15 ms (1.46) | 11.9 ms / 8.91 ms (1.33) | 20.3 ms / 9.04 ms (2.25) | 11.1 ms / 8.76 ms (1.27) | 7.14 ms / 7.95 ms (0.90) | 871 ms / 8.3 ms (104.87) |
| JpegDecode | - | 358 ms / 132 ms (2.71) | 321 ms / 114 ms (2.82) | 319 ms / 128 ms (2.48) | 540 ms / 119 ms (4.52) | 311 ms / 130 ms (2.39) | 131 ms / 114 ms (1.15) | 21.6 s / 115 ms (187.08) |
| FillPolygon | Case=all-states | 29.2 ms / 16.8 ms (1.74) | 25.8 ms / 14.8 ms (1.74) | 29.2 ms / 14.7 ms (1.99) | 38 ms / 14.9 ms (2.55) | 26.8 ms / 16.5 ms (1.62) | 12.8 ms / 14.5 ms (0.89) | 223 ms / 14 ms (15.89) |
| FillPolygon | Case=mississippi | 366 us / 210 us (1.74) | 310 us / 177 us (1.75) | 362 us / 175 us (2.07) | 652 us / 175 us (3.73) | 359 us / 203 us (1.76) | 278 us / 180 us (1.54) | 8 ms / 168 us (47.59) |
| FillPolygon | Case=utah | 341 us / 151 us (2.26) | 304 us / 140 us (2.17) | 315 us / 137 us (2.30) | 628 us / 145 us (4.33) | 325 us / 156 us (2.08) | 260 us / 138 us (1.89) | 9.11 ms / 131 us (69.35) |
| DrawText | Case=Decorated | 746 us / 297 us (2.52) | 593 us / 274 us (2.16) | 619 us / 286 us (2.17) | 1.3 ms / 327 us (3.97) | 674 us / 300 us (2.25) | 386 us / 257 us (1.50) | 14.1 ms / 338 us (41.74) |
| DrawText | Case=Outlined | 28.1 ms / 9.56 ms (2.94) | 23.6 ms / 7.79 ms (3.03) | 24.8 ms / 8.26 ms (3.00) | 46.3 ms / 8.25 ms (5.61) | 25.3 ms / 8.49 ms (2.98) | 10.9 ms / 7.71 ms (1.42) | 257 ms / 7.89 ms (32.62) |
| DrawText | Case=Plain | 644 us / 229 us (2.82) | 542 us / 208 us (2.61) | 559 us / 224 us (2.50) | 1.17 ms / 239 us (4.88) | 635 us / 228 us (2.79) | 344 us / 196 us (1.76) | 12.5 ms / 255 us (48.86) |
| DrawText | Case=RepeatedGlyphs | 701 us / 234 us (3.00) | 604 us / 225 us (2.68) | 589 us / 219 us (2.69) | 1.25 ms / 219 us (5.72) | 609 us / 229 us (2.66) | 368 us / 207 us (1.78) | 15.5 ms / 251 us (61.74) |
| DrawShapes | Case=DrawBeziers | 7.15 ms / 2.82 ms (2.54) | 5.67 ms / 2.87 ms (1.98) | 6.18 ms / 2.95 ms (2.10) | 13.3 ms / 2.87 ms (4.65) | 6.6 ms / 2.75 ms (2.40) | 4.4 ms / 2.64 ms (1.66) | 102 ms / 2.79 ms (36.56) |
| DrawShapes | Case=DrawPolygon | 1.09 ms / 742 us (1.47) | 896 us / 628 us (1.43) | 985 us / 704 us (1.40) | 2.23 ms / 699 us (3.19) | 1.07 ms / 652 us (1.64) | 754 us / 646 us (1.17) | 18.5 ms / 658 us (28.17) |
| DrawShapes | Case=EllipseStressTest | 21.2 ms / 7.52 ms (2.82) | 17 ms / 7 ms (2.43) | 18 ms / 8.35 ms (2.15) | 36.1 ms / 7.63 ms (4.73) | 18.2 ms / 7.24 ms (2.52) | 8.91 ms / 7.01 ms (1.27) | 302 ms / 7.05 ms (42.75) |
| DrawShapes | Case=FillPathGradientBrush | 2.29 ms / 1.68 ms (1.36) | 2.16 ms / 1.54 ms (1.40) | 2.11 ms / 1.71 ms (1.23) | 4.74 ms / 1.67 ms (2.83) | 2.25 ms / 1.54 ms (1.46) | 1.43 ms / 1.48 ms (0.97) | 329 ms / 1.52 ms (216.31) |
| DrawShapes | Case=FillRectangle | 652 us / 763 us (0.85) | 543 us / 593 us (0.92) | 580 us / 658 us (0.88) | 1.28 ms / 685 us (1.87) | 620 us / 587 us (1.06) | 482 us / 579 us (0.83) | 18 ms / 717 us (25.10) |
| DrawShapes | Case=FillWithPattern | 293 us / 400 us (0.73) | 262 us / 349 us (0.75) | 267 us / 372 us (0.72) | 466 us / 370 us (1.26) | 275 us / 350 us (0.79) | 191 us / 351 us (0.54) | 5.74 ms / 345 us (16.61) |
| MapRender | - | 37.5 ms / 24.8 ms (1.51) | 30 ms / 21.6 ms (1.39) | 32.6 ms / 20.6 ms (1.58) | 53.5 ms / 21.5 ms (2.49) | 32.3 ms / 19.8 ms (1.63) | 14.7 ms / 20 ms (0.74) | 294 ms / 19.9 ms (14.79) |
| ComplexVector | - | 240 ms / - | 194 ms / - | 207 ms / - | 428 ms / - | 205 ms / - | 75.7 ms / - | 2.33 s / - |
| Processing | Case=Crop | 104 us / 450 us (0.23) | 79.9 us / 393 us (0.20) | 85.8 us / 434 us (0.20) | 1.67 ms / 408 us (4.10) | 79.1 us / 412 us (0.19) | 73.4 us / 397 us (0.19) | 604 us / 387 us (1.56) |
| Processing | Case=Resize | 22.8 ms / 3.12 ms (7.33) | 18 ms / 2.66 ms (6.75) | 18.9 ms / 2.73 ms (6.93) | 17.9 ms / 2.9 ms (6.17) | 18.4 ms / 2.77 ms (6.64) | 6.4 ms / 2.61 ms (2.46) | 1.86 s / 2.6 ms (713.22) |
| Processing | Case=Rotate | 34.2 ms / 12.8 ms (2.68) | 31.6 ms / 10.2 ms (3.11) | 33.9 ms / 12.3 ms (2.76) | 64.7 ms / 10 ms (6.46) | 29.8 ms / 11.8 ms (2.51) | 17.4 ms / 10.4 ms (1.68) | 1.14 s / 10.2 ms (111.53) |
| Processing | Case=Skew | 32.8 ms / 9.7 ms (3.38) | 28.9 ms / 8.43 ms (3.42) | 28.3 ms / 10 ms (2.83) | 61.2 ms / 8.72 ms (7.02) | 30.1 ms / 10.5 ms (2.88) | 15.6 ms / 8.69 ms (1.79) | 1.1 s / 8.57 ms (128.17) |
| GaussianBlur | - | - / 98.6 ms | - / 62.4 ms | - / 69.6 ms | - / 68 ms | - / 67.7 ms | - / 63.8 ms | - / 67.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 9.91 ms / 11.2 ms (0.88) | 5.5 ms / 3.38 ms (1.63) | 6.86 ms / 3.43 ms (2.00) | 12.9 ms / 3.2 ms (4.02) | 5.98 ms / 3.8 ms (1.57) | 3.49 ms / 2.98 ms (1.17) | 124 ms / 3.27 ms (37.81) |
| Throughput | Workers=1, Workload=LoadResizeSave | 49.5 ms / 48.4 ms (1.02) | 36.9 ms / 28.3 ms (1.31) | 39.7 ms / 27.9 ms (1.42) | 74.2 ms / 27.7 ms (2.68) | 39.1 ms / 29.6 ms (1.32) | 29.2 ms / 26.7 ms (1.09) | 1.02 s / 27.1 ms (37.62) |
| Throughput | Workers=2, Workload=DrawScene | 27.8 ms / 15 ms (1.85) | 6.12 ms / 3.49 ms (1.75) | 8.39 ms / 3.62 ms (2.32) | 13.2 ms / 3.69 ms (3.57) | 6.66 ms / 4.47 ms (1.49) | 3.66 ms / 3.47 ms (1.05) | 129 ms / 3.53 ms (36.42) |
| Throughput | Workers=2, Workload=LoadResizeSave | 73.4 ms / 149 ms (0.49) | 35.9 ms / 29.1 ms (1.23) | 41.5 ms / 31.6 ms (1.32) | 74.3 ms / 29.7 ms (2.50) | 36.3 ms / 34.4 ms (1.05) | 29.7 ms / 29 ms (1.03) | 1.07 s / 31 ms (34.50) |
| Throughput | Workers=4, Workload=DrawScene | 42.1 ms / 23 ms (1.83) | 7.31 ms / 3.98 ms (1.84) | 9.29 ms / 4.53 ms (2.05) | 18.4 ms / 4 ms (4.60) | 8.2 ms / 6.84 ms (1.20) | 4.41 ms / 3.54 ms (1.25) | 125 ms / 3.96 ms (31.51) |
| Throughput | Workers=4, Workload=LoadResizeSave | 86.7 ms / 90 ms (0.96) | 39.1 ms / 35.1 ms (1.11) | 47.7 ms / 36.1 ms (1.32) | 88 ms / 32.5 ms (2.70) | 40 ms / 37.8 ms (1.06) | 32.3 ms / 30.7 ms (1.05) | 1.11 s / 32.2 ms (34.65) |
| UiFrame | Case=AnimationTick | 13.5 ms / 4.71 ms (2.86) | 6.21 ms / 2.95 ms (2.11) | 6.97 ms / 3.05 ms (2.29) | 13.3 ms / 3.12 ms (4.27) | 6.83 ms / 2.78 ms (2.46) | 3.77 ms / 2.78 ms (1.35) | 181 ms / 3.39 ms (53.39) |
| UiFrame | Case=DataGrid | 15.3 ms / 3.28 ms (4.66) | 8.57 ms / 1.83 ms (4.69) | 9.88 ms / 1.88 ms (5.26) | 15.3 ms / 2 ms (7.64) | 9.39 ms / 2.04 ms (4.60) | 6.26 ms / 1.53 ms (4.08) | 143 ms / 3.27 ms (43.67) |
| UiFrame | Case=DirtyRegion | 781 us / 221 us (3.53) | 416 us / 110 us (3.80) | 493 us / 129 us (3.83) | 955 us / 119 us (8.05) | 487 us / 114 us (4.27) | 251 us / 94.4 us (2.66) | 8.69 ms / 183 us (47.48) |
| UiFrame | Case=Effects | 54.7 ms / 22.1 ms (2.47) | 37.2 ms / 14.1 ms (2.64) | 40.2 ms / 15.5 ms (2.60) | 78.8 ms / 15.5 ms (5.10) | 41.8 ms / 15.2 ms (2.76) | 25.7 ms / 13.6 ms (1.89) | 974 ms / 14.8 ms (65.61) |
| UiFrame | Case=OpacityLayers | 103 ms / 13.8 ms (7.43) | 54.1 ms / 6.52 ms (8.31) | 61.4 ms / 7.45 ms (8.23) | 111 ms / 7.53 ms (14.80) | 62.3 ms / 6.99 ms (8.92) | 22.7 ms / 6.19 ms (3.66) | 1.74 s / 6.63 ms (262.66) |
| UiFrame | Case=WindowFrame-1080p | 10.5 ms / 5.05 ms (2.07) | 6.11 ms / 3 ms (2.03) | 6.59 ms / 3.35 ms (1.97) | 14 ms / 3.12 ms (4.48) | 8.3 ms / 3.04 ms (2.73) | 4.27 ms / 2.76 ms (1.55) | 176 ms / 3.69 ms (47.79) |
| UiFrame | Case=WindowFrame-4K | 29.2 ms / 15.3 ms (1.90) | 12.6 ms / 9.92 ms (1.27) | 14 ms / 11.1 ms (1.26) | 24.4 ms / 10.1 ms (2.42) | 15.7 ms / 9.98 ms (1.58) | 8.37 ms / 10.2 ms (0.82) | 444 ms / 10.6 ms (42.07) |
| UiFrame | Case=WindowFrameZoom-1.25 | 13.9 ms / 8.47 ms (1.64) | 8.19 ms / 4.83 ms (1.69) | 7.52 ms / 5.5 ms (1.37) | 15.8 ms / 5.34 ms (2.95) | 8.92 ms / 5.61 ms (1.59) | 3.83 ms / 4.73 ms (0.81) | 250 ms / 5.19 ms (48.24) |
| UiFrame | Case=WindowFrameZoom-1.5 | 19.9 ms / 10.6 ms (1.87) | 9.05 ms / 7.18 ms (1.26) | 10.7 ms / 7.12 ms (1.51) | 21.5 ms / 6.8 ms (3.16) | 11.1 ms / 7.23 ms (1.54) | 5.19 ms / 6.26 ms (0.83) | 310 ms / 7.03 ms (44.05) |
| UiFrame | Case=WindowFrameZoom-2.0 | 23.2 ms / 21.3 ms (1.09) | 13.9 ms / 11.4 ms (1.22) | 15.4 ms / 12.3 ms (1.26) | 29.6 ms / 13.4 ms (2.21) | 15.9 ms / 14.3 ms (1.11) | 8.17 ms / 11 ms (0.74) | 441 ms / 11.9 ms (36.98) |

## Configurations

- **default**: built; BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
  - built in 145 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 138M, executable 75 MB
  - Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
  - aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
  - AOT compiler invocations: 59, of which with LLVM: 59
  - executable sha256: f25917f882f57573
  - run: ran in 389 s, 22 result files; jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
- **jit**: built; BenchConfig=jit Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
  - built in 126 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 138M, executable 75 MB
  - Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
  - aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
  - AOT compiler invocations: 59, of which with LLVM: 59
  - executable sha256: 89dcddadc5d99f98
  - run: ran in 377 s, 22 result files; jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
- **aot**: built; BenchConfig=aot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=false PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
  - built in 29 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 123M, executable 58 MB
  - Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
  - aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
  - AOT compiler invocations: 59, of which with LLVM: 0
  - executable sha256: 3f2659d620aa66ac
  - run: ran in 371 s, 22 result files; jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
- **llvm**: built; BenchConfig=llvm Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
  - built in 126 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 138M, executable 75 MB
  - Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
  - aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
  - AOT compiler invocations: 59, of which with LLVM: 59
  - executable sha256: c7aeb8c5f05b86a3
  - run: ran in 360 s, 22 result files; jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
- **nativeaot**: built; BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm=true PublishAot=true _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true _SdkIsSimulator=true
  - built in 29 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app  91M, executable 47 MB
  - Mono AOT modules linked: 0; 
  - aotdata files: 0; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libSystem.Globalization.Native.dylib libSystem.Security.Cryptography.Native.Apple.dylib libSystem.Net.Security.Native.dylib 
  - AOT compiler invocations: 0, of which with LLVM: 0
  - executable sha256: c629c742c042619a
  - run: ran in 347 s, 22 result files; jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
- **interpreter**: built; BenchConfig=interpreter Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter=true MtouchInterpreter=all _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
  - built in 14 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app  61M, executable 0 MB
  - Mono AOT modules linked: 1; 
  - aotdata files: 1; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
  - AOT compiler invocations: 1, of which with LLVM: 1
  - executable sha256: ee58d9c3bdacea7d
  - run: ran in 1239 s, 22 result files; jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)

```
mac:     VirtualMac2,1, Apple M2 Pro (Virtual), 5 cores (5 P +  E), 14 GB, VM 1
macos:   macOS 26.7.2 (25G332), runner image macos26 20261112.0504.1
xcode:   Xcode 26.6 Build version 17F113 
dotnet:  SDK 10.0.404; ios 26.5.10318/10.0.100 SDK 10.0.400  
ios sdk: Microsoft.iOS.Sdk.net10.0_26.0 26.0.11017 Microsoft.iOS.Sdk.net10.0_26.5 26.5.10318 Microsoft.iOS.Sdk.net10.0_27.0 27.0.10539-xcode27.0 
simulator: iPhone 17 Pro (com.apple.CoreSimulator.SimDeviceType.iPhone-17-Pro), iOS 26.5 (23F77), 916959FB-78BF-4CCA-B9BA-C98FC62590C9
```
