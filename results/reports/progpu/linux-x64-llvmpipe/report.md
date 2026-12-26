# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.11+e106d4b64f605fd8b3b17ccbd083540a628decd8; Not available, the CPU does the work: llvmpipe (LLVM 20.1.2, 256 bits) is a software renderer, not a GPU.
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; software: llvmpipe (LLVM 20.1.2, 256 bits) (Vulkan)
skia:     SkiaSharp 4.154.0.0, Ganesh; software: llvmpipe (LLVM 20.1.2, 256 bits) (Vulkan)
cpu:      Intel(R) Xeon(R) Processor @ 2.10GHz (4 threads)
runtime:  Microsoft.NETCore.App 10.0.16 (every engine)
commit:   4beeda4a951221e991ba8bed673824e462936d11
note:     LargeImages and Throughput are from a second run of tools/run-progpu.sh right after the first, whose times for them were disturbed (every engine up to 2x slower)
```

## Overview

| Suite | Case | SDM new | SDM GPU | ProGPU | ProGPU Readback | SkiaSharp | SkiaSharp GPU | SkiaSharp GPU Readback |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 345 ms | 341 ms (0.99x) | 1.85 s (5.36x) |  | 729 ms (2.11x) |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.4 ms |  | 58.8 ms (4.76x) |  | 31.8 ms (2.57x) |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 9.0 ms |  | 33.6 ms (3.74x) |  | 22.9 ms (2.55x) |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.9 ms |  | 36.8 ms (3.38x) |  | 25.8 ms (2.36x) |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 18.0 ms |  | 95.3 ms (5.29x) |  | 46.1 ms (2.56x) |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.0 ms |  | 40.2 ms (4.02x) |  | 25.6 ms (2.57x) |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.8 ms |  | 44.8 ms (3.49x) |  | 23.9 ms (1.86x) |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 88.8 ms |  | 420 ms (4.73x) |  | 196 ms (2.20x) |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 62.1 ms |  | 219 ms (3.52x) |  | 147 ms (2.36x) |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 68.2 ms |  | 221 ms (3.24x) |  | 173 ms (2.53x) |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 175 ms |  | 840 ms (4.81x) |  | 394 ms (2.26x) |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 111 ms |  | 365 ms (3.27x) |  | 274 ms (2.46x) |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 133 ms |  | 403 ms (3.03x) |  | 295 ms (2.22x) |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 18.3 ms |  | 99.9 ms (5.47x) |  | 44.8 ms (2.45x) |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 14.4 ms |  | 54.4 ms (3.77x) |  | 36.2 ms (2.51x) |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 15.9 ms |  | 61.4 ms (3.86x) |  | 36.6 ms (2.30x) |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.5 ms |  | 16.8 ms (4.82x) |  | 7.9 ms (2.26x) |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.0 ms |  | 7.2 ms (3.67x) |  | 4.0 ms (2.02x) |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.4 ms |  | 8.5 ms (3.49x) |  | 5.4 ms (2.21x) |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.3 ms |  | 77.1 ms (5.78x) |  | 29.4 ms (2.21x) |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 8.8 ms |  | 34.5 ms (3.92x) |  | 18.6 ms (2.12x) |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 9.8 ms |  | 38.5 ms (3.91x) |  | 25.6 ms (2.60x) |  |  |
| JpegDecode | - | 203 ms |  | 1.01 s (4.99x) |  | 315 ms (1.55x) |  |  |
| FillPolygon | Case=all-states | 31.1 ms |  | 187 ms (6.00x) | 499 ms (16.04x) | 66.5 ms (2.14x) | 55.4 ms (1.78x) | 230 ms (7.40x) |
| FillPolygon | Case=mississippi | 439 us |  | 10.1 ms (23.13x) | 19.3 ms (44.00x) | 961 us (2.19x) | 2.6 ms (6.01x) | 4.6 ms (10.52x) |
| FillPolygon | Case=utah | 548 us |  | 10.8 ms (19.68x) | 20.8 ms (38.00x) | 747 us (1.36x) | 2.2 ms (3.99x) | 6.2 ms (11.35x) |
| DrawText | Case=Decorated | 445 us |  | 11.3 ms (25.43x) | 18.1 ms (40.63x) | 2.7 ms (6.18x) | 3.0 ms (6.66x) | 3.8 ms (8.54x) |
| DrawText | Case=Outlined | 18.7 ms |  | 267 ms (14.25x) | 256 ms (13.69x) | 40.1 ms (2.14x) | 66.1 ms (3.53x) | 63.2 ms (3.38x) |
| DrawText | Case=Plain | 377 us |  | 8.0 ms (21.32x) | 12.0 ms (31.71x) | 2.2 ms (5.87x) | 2.1 ms (5.53x) | 3.3 ms (8.79x) |
| DrawText | Case=RepeatedGlyphs | 383 us |  | 9.1 ms (23.66x) | 14.2 ms (37.20x) | 2.9 ms (7.70x) | 2.1 ms (5.60x) | 3.1 ms (8.21x) |
| DrawShapes | Case=DrawBeziers | 6.4 ms |  | 10.2 ms (1.60x) | 13.1 ms (2.06x) | 25.6 ms (4.01x) | 63.1 ms (9.87x) | 54.0 ms (8.45x) |
| DrawShapes | Case=DrawPolygon | 1.1 ms |  | 4.9 ms (4.48x) | 7.6 ms (6.94x) | 4.2 ms (3.82x) | 11.6 ms (10.66x) | 11.9 ms (10.88x) |
| DrawShapes | Case=EllipseStressTest | 12.9 ms |  | 39.1 ms (3.04x) | 42.5 ms (3.31x) | 67.4 ms (5.24x) | 13.9 ms (1.08x) | 16.2 ms (1.26x) |
| DrawShapes | Case=FillPathGradientBrush | 3.1 ms |  | 5.7 ms (1.81x) | 11.2 ms (3.59x) | 7.8 ms (2.50x) | 1.5 ms (0.47x) | 2.6 ms (0.85x) |
| DrawShapes | Case=FillRectangle | 829 us |  | 17.5 ms (21.09x) | 21.5 ms (25.92x) | 1.6 ms (1.91x) | 6.2 ms (7.50x) | 8.5 ms (10.26x) |
| DrawShapes | Case=FillWithPattern | 270 us |  | 4.9 ms (18.06x) | 9.5 ms (35.24x) | 10.8 ms (39.91x) | 1.1 ms (4.17x) | 2.5 ms (9.40x) |
| MapRender | - | 23.0 ms |  | 66.3 ms (2.88x) | 82.8 ms (3.60x) | 88.0 ms (3.82x) | 104 ms (4.50x) | 106 ms (4.59x) |
| UiFrame | Case=AnimationTick | 5.2 ms | 6.7 ms (1.29x) | 69.4 ms (13.42x) | 79.4 ms (15.35x) | 22.7 ms (4.39x) | 11.0 ms (2.12x) | 18.0 ms (3.48x) |
| UiFrame | Case=DataGrid | 6.7 ms | 7.0 ms (1.05x) | 49.3 ms (7.35x) | 56.9 ms (8.48x) | 8.6 ms (1.28x) | 11.9 ms (1.78x) | 16.3 ms (2.44x) |
| UiFrame | Case=DirtyRegion | 241 us | 245 us (1.01x) | 3.0 ms (12.25x) | 20.2 ms (83.52x) | 623 us (2.58x) | 1.1 ms (4.67x) | 4.3 ms (17.69x) |
| UiFrame | Case=Effects | 10.5 ms | 11.7 ms (1.12x) | 91.4 ms (8.74x) | 116 ms (11.06x) | 23.3 ms (2.23x) | 15.0 ms (1.43x) | 20.0 ms (1.91x) |
| UiFrame | Case=OpacityLayers | 10.2 ms | 12.7 ms (1.24x) | 608 ms (59.37x) | 608 ms (59.36x) | 68.8 ms (6.72x) | 27.2 ms (2.65x) | 34.5 ms (3.37x) |
| UiFrame | Case=WindowFrame-1080p | 5.5 ms | 5.3 ms (0.95x) | 33.6 ms (6.08x) | 50.2 ms (9.08x) | 22.3 ms (4.03x) | 12.0 ms (2.17x) | 14.6 ms (2.65x) |
| UiFrame | Case=WindowFrame-4K | 13.2 ms | 15.5 ms (1.17x) | 62.0 ms (4.69x) | 133 ms (10.05x) | 78.4 ms (5.93x) | 21.6 ms (1.63x) | 42.4 ms (3.21x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.5 ms | 6.6 ms (1.01x) | 45.0 ms (6.88x) | 77.7 ms (11.88x) | 36.4 ms (5.56x) | 16.1 ms (2.47x) | 25.0 ms (3.82x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.4 ms | 8.2 ms (1.11x) | 62.6 ms (8.43x) | 104 ms (13.99x) | 51.9 ms (6.98x) | 21.1 ms (2.84x) | 35.5 ms (4.79x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 15.2 ms | 13.2 ms (0.87x) | 108 ms (7.11x) | 165 ms (10.88x) | 94.7 ms (6.25x) | 32.7 ms (2.16x) | 51.4 ms (3.39x) |
| Processing | Case=Crop | 307 us | 299 us (0.98x) | 13.8 ms (45.03x) | 15.9 ms (51.86x) | 496 us (1.62x) | 1.9 ms (6.26x) | 4.1 ms (13.22x) |
| Processing | Case=Resize | 4.9 ms | 5.5 ms (1.13x) | 13.3 ms (2.73x) | 14.8 ms (3.05x) | 10.8 ms (2.22x) | 2.4 ms (0.49x) | 3.8 ms (0.78x) |
| Processing | Case=Rotate | 19.1 ms | 22.8 ms (1.19x) | 32.7 ms (1.71x) | 68.5 ms (3.58x) | 72.5 ms (3.79x) | 14.5 ms (0.76x) | 38.2 ms (2.00x) |
| Processing | Case=Skew | 19.0 ms | 19.1 ms (1.01x) | 26.3 ms (1.38x) | 55.8 ms (2.94x) | 66.5 ms (3.50x) | 12.9 ms (0.68x) | 32.0 ms (1.69x) |
| LargeImages | Case=Blur-1080p | 14.6 ms | 13.2 ms (0.91x) |  |  | 18.6 ms (1.28x) | 14.6 ms (1.00x) | 19.8 ms (1.36x) |
| LargeImages | Case=Blur-4K | 82.9 ms | 74.3 ms (0.90x) |  |  | 68.1 ms (0.82x) | 53.6 ms (0.65x) | 79.8 ms (0.96x) |
| LargeImages | Case=Enlarge-1080p | 9.2 ms | 9.2 ms (1.00x) | 81.0 ms (8.82x) | 91.6 ms (9.97x) | 107 ms (11.60x) | 15.1 ms (1.64x) | 21.4 ms (2.33x) |
| LargeImages | Case=Enlarge-4K | 34.4 ms | 35.7 ms (1.04x) | 299 ms (8.68x) | 471 ms (13.67x) | 442 ms (12.85x) | 62.0 ms (1.80x) | 83.0 ms (2.41x) |
| LargeImages | Case=Rotate-1080p | 57.7 ms | 60.0 ms (1.04x) | 68.6 ms (1.19x) | 96.6 ms (1.68x) | 84.8 ms (1.47x) | 14.9 ms (0.26x) | 21.4 ms (0.37x) |
| LargeImages | Case=Rotate-4K | 275 ms | 243 ms (0.88x) | 279 ms (1.01x) | 328 ms (1.19x) | 392 ms (1.42x) | 59.6 ms (0.22x) | 89.7 ms (0.33x) |
| LargeImages | Case=Shadow-1080p | 13.6 ms | 12.8 ms (0.94x) |  |  | 56.1 ms (4.14x) | 18.0 ms (1.33x) | 23.2 ms (1.71x) |
| LargeImages | Case=Shadow-4K | 69.5 ms | 64.0 ms (0.92x) |  |  | 257 ms (3.70x) | 73.5 ms (1.06x) | 93.4 ms (1.34x) |
| Throughput | Workers=1, Workload=DataGrid | 7.7 ms | 8.0 ms (1.03x) | 43.7 ms (5.65x) | 55.0 ms (7.11x) | 10.2 ms (1.32x) | 11.2 ms (1.44x) | 16.3 ms (2.10x) |
| Throughput | Workers=1, Workload=DrawScene | 5.0 ms | 4.8 ms (0.96x) | 15.2 ms (3.03x) | 20.1 ms (3.99x) | 26.2 ms (5.20x) | 13.2 ms (2.63x) | 15.5 ms (3.08x) |
| Throughput | Workers=1, Workload=Effects | 9.7 ms | 9.2 ms (0.95x) | 80.4 ms (8.25x) | 108 ms (11.04x) | 23.5 ms (2.41x) | 15.3 ms (1.57x) | 21.8 ms (2.23x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 39.4 ms | 40.7 ms (1.03x) | 157 ms (3.99x) | 153 ms (3.87x) | 63.1 ms (1.60x) |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 12.2 ms | 12.1 ms (1.00x) | 505 ms (41.48x) | 545 ms (44.73x) | 72.9 ms (5.98x) | 23.6 ms (1.94x) | 32.5 ms (2.66x) |
| Throughput | Workers=1, Workload=WindowFrame | 5.5 ms | 5.5 ms (1.01x) | 33.5 ms (6.13x) | 49.1 ms (8.99x) | 21.0 ms (3.85x) | 8.3 ms (1.51x) | 13.6 ms (2.49x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 13.7 ms | 13.9 ms (1.01x) | 69.1 ms (5.03x) | 121 ms (8.79x) | 77.1 ms (5.61x) | 19.3 ms (1.41x) | 41.2 ms (3.00x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 14.3 ms | 16.1 ms (1.13x) | 104 ms (7.26x) | 155 ms (10.78x) | 87.6 ms (6.11x) | 24.1 ms (1.68x) | 45.9 ms (3.20x) |
| Throughput | Workers=16, Workload=DataGrid | 40.1 ms | 43.0 ms (1.07x) | 485 ms (12.10x) | 593 ms (14.81x) | 73.1 ms (1.82x) | 120 ms (2.98x) | 137 ms (3.41x) |
| Throughput | Workers=16, Workload=Effects | 59.6 ms | 62.0 ms (1.04x) | 834 ms (13.99x) | 976 ms (16.37x) | 125 ms (2.09x) | 155 ms (2.59x) | 183 ms (3.07x) |
| Throughput | Workers=16, Workload=OpacityLayers | 70.0 ms | 67.0 ms (0.96x) | 7.29 s (104.10x) | 6.71 s (95.79x) | 296 ms (4.22x) | 240 ms (3.43x) | 280 ms (4.00x) |
| Throughput | Workers=16, Workload=WindowFrame | 34.1 ms | 37.3 ms (1.10x) | 468 ms (13.73x) | 637 ms (18.69x) | 105 ms (3.08x) | 90.2 ms (2.65x) | 133 ms (3.91x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 92.8 ms | 100 ms (1.08x) | 1.19 s (12.86x) | 1.58 s (16.99x) | 364 ms (3.93x) | 185 ms (1.99x) | 321 ms (3.46x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 106 ms | 109 ms (1.02x) | 1.58 s (14.84x) | 2.02 s (18.94x) | 406 ms (3.81x) | 317 ms (2.98x) | 358 ms (3.37x) |
| Throughput | Workers=2, Workload=DataGrid | 7.6 ms | 7.7 ms (1.01x) | 81.2 ms (10.67x) | 84.9 ms (11.16x) | 12.2 ms (1.60x) | 18.0 ms (2.36x) | 23.3 ms (3.07x) |
| Throughput | Workers=2, Workload=DrawScene | 6.1 ms | 5.3 ms (0.86x) | 25.6 ms (4.16x) | 33.1 ms (5.39x) | 25.7 ms (4.18x) | 26.1 ms (4.24x) | 28.1 ms (4.57x) |
| Throughput | Workers=2, Workload=Effects | 12.6 ms | 12.5 ms (0.99x) | 114 ms (9.05x) | 134 ms (10.63x) | 28.2 ms (2.23x) | 24.5 ms (1.94x) | 32.2 ms (2.55x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 42.3 ms | 42.0 ms (0.99x) | 166 ms (3.93x) | 159 ms (3.75x) | 64.4 ms (1.52x) |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 14.1 ms | 13.1 ms (0.93x) | 847 ms (60.09x) | 776 ms (55.06x) | 67.5 ms (4.79x) | 44.7 ms (3.17x) | 50.5 ms (3.58x) |
| Throughput | Workers=2, Workload=WindowFrame | 6.5 ms | 5.9 ms (0.91x) | 56.4 ms (8.69x) | 70.5 ms (10.87x) | 22.5 ms (3.46x) | 14.5 ms (2.24x) | 20.4 ms (3.15x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 15.1 ms | 18.2 ms (1.21x) | 127 ms (8.43x) | 187 ms (12.39x) | 78.1 ms (5.18x) | 35.4 ms (2.35x) | 56.5 ms (3.75x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 16.3 ms | 19.0 ms (1.17x) | 168 ms (10.32x) | 244 ms (15.01x) | 89.0 ms (5.47x) | 44.8 ms (2.75x) | 66.4 ms (4.08x) |
| Throughput | Workers=4, Workload=DataGrid | 9.6 ms | 8.4 ms (0.87x) | 129 ms (13.48x) | 156 ms (16.23x) | 15.5 ms (1.62x) | 32.0 ms (3.34x) | 40.9 ms (4.26x) |
| Throughput | Workers=4, Workload=DrawScene | 7.2 ms | 6.8 ms (0.94x) | 51.4 ms (7.12x) | 62.9 ms (8.71x) | 26.5 ms (3.68x) | 42.9 ms (5.95x) | 41.9 ms (5.80x) |
| Throughput | Workers=4, Workload=Effects | 16.9 ms | 16.5 ms (0.98x) | 217 ms (12.84x) | 239 ms (14.14x) | 28.9 ms (1.71x) | 38.8 ms (2.30x) | 45.2 ms (2.68x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 54.3 ms | 56.1 ms (1.03x) | 225 ms (4.13x) | 216 ms (3.98x) | 93.3 ms (1.72x) |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 15.0 ms | 18.1 ms (1.21x) | 1.57 s (105.00x) | 1.62 s (108.43x) | 68.6 ms (4.58x) | 71.1 ms (4.74x) | 79.7 ms (5.32x) |
| Throughput | Workers=4, Workload=WindowFrame | 7.7 ms | 7.1 ms (0.92x) | 106 ms (13.75x) | 139 ms (17.97x) | 23.4 ms (3.02x) | 25.0 ms (3.23x) | 30.0 ms (3.87x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 16.8 ms | 19.4 ms (1.15x) | 249 ms (14.76x) | 343 ms (20.37x) | 82.1 ms (4.88x) | 57.6 ms (3.42x) | 88.1 ms (5.23x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 21.9 ms | 24.5 ms (1.12x) | 329 ms (15.04x) | 421 ms (19.23x) | 106 ms (4.83x) | 82.3 ms (3.76x) | 110 ms (5.03x) |
| Throughput | Workers=8, Workload=DataGrid | 18.9 ms | 21.7 ms (1.15x) | 243 ms (12.86x) | 292 ms (15.47x) | 37.3 ms (1.98x) | 62.4 ms (3.30x) | 74.5 ms (3.95x) |
| Throughput | Workers=8, Workload=Effects | 28.1 ms | 30.4 ms (1.08x) | 398 ms (14.15x) | 451 ms (16.04x) | 63.1 ms (2.24x) | 88.2 ms (3.14x) | 97.4 ms (3.46x) |
| Throughput | Workers=8, Workload=OpacityLayers | 28.8 ms | 35.3 ms (1.23x) | 3.01 s (104.56x) | 3.16 s (109.53x) | 157 ms (5.44x) | 114 ms (3.97x) | 156 ms (5.42x) |
| Throughput | Workers=8, Workload=WindowFrame | 14.9 ms | 18.3 ms (1.23x) | 216 ms (14.50x) | 289 ms (19.38x) | 60.8 ms (4.08x) | 49.2 ms (3.30x) | 62.5 ms (4.20x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 44.0 ms | 49.5 ms (1.12x) | 535 ms (12.16x) | 700 ms (15.91x) | 180 ms (4.09x) | 107 ms (2.43x) | 187 ms (4.24x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 55.5 ms | 59.4 ms (1.07x) | 661 ms (11.91x) | 838 ms (15.11x) | 206 ms (3.70x) | 124 ms (2.23x) | 215 ms (3.88x) |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 345 ms | 7.6 ms | 66.1 MB | 1.00 |  |
| - | SDM GPU | 341 ms | 1.9 ms | 66.1 MB | 0.99 | no usable GPU: CPU |
| - | ProGPU | 1.85 s | 17.5 ms | 494.4 MB | 5.36 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 729 ms | 22.7 ms | 8.6 KB | 2.11 |  |
| - | SkiaSharp TargetSize | 462 ms | 2.6 ms | 12.5 KB | 1.34 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.4 ms | 483 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 58.8 ms | 3.3 ms | 3.6 KB | 4.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 31.8 ms | 31.9 us | 1.4 KB | 2.57 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 9.0 ms | 51.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 33.6 ms | 155 us | 1.5 KB | 3.74 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 22.9 ms | 20.0 us | 344 B | 2.55 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.9 ms | 115 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 36.8 ms | 163 us | 2.6 KB | 3.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 25.8 ms | 41.4 us | 1.0 KB | 2.36 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 18.0 ms | 33.1 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 95.3 ms | 139 us | 3.5 KB | 5.29 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 46.1 ms | 407 us | 1.4 KB | 2.56 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.0 ms | 29.1 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 40.2 ms | 700 us | 2.6 KB | 4.02 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 25.6 ms | 127 us | 1.0 KB | 2.57 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 12.8 ms | 739 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 44.8 ms | 115 us | 2.6 KB | 3.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.9 ms | 175 us | 1.4 KB | 1.86 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 88.8 ms | 638 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 420 ms | 2.5 ms | 5.7 KB | 4.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 196 ms | 819 us | 4.6 KB | 2.20 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 62.1 ms | 354 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 219 ms | 5.6 ms | 5.7 KB | 3.52 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 147 ms | 338 us | 4.6 KB | 2.36 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 68.2 ms | 3.1 ms | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 221 ms | 4.7 ms | 5.7 KB | 3.24 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 173 ms | 1.1 ms | 4.6 KB | 2.53 |  |
| Image=large.jpg, Quality=100 | SDM new | 175 ms | 438 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | ProGPU | 840 ms | 28.0 ms | 5.7 KB | 4.81 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=100 | SkiaSharp | 394 ms | 16.2 ms | 4.6 KB | 2.26 |  |
| Image=large.jpg, Quality=75 | SDM new | 111 ms | 1.1 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | ProGPU | 365 ms | 4.6 ms | 5.7 KB | 3.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=75 | SkiaSharp | 274 ms | 5.0 ms | 4.6 KB | 2.46 |  |
| Image=large.jpg, Quality=90 | SDM new | 133 ms | 4.0 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | ProGPU | 403 ms | 2.3 ms | 5.7 KB | 3.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=90 | SkiaSharp | 295 ms | 4.9 ms | 4.6 KB | 2.22 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 18.3 ms | 316 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 99.9 ms | 4.8 ms | 5.7 KB | 5.47 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 44.8 ms | 467 us | 1.4 KB | 2.45 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 14.4 ms | 34.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 54.4 ms | 688 us | 3.6 KB | 3.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 36.2 ms | 43.0 us | 1.4 KB | 2.51 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 15.9 ms | 381 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 61.4 ms | 349 us | 3.6 KB | 3.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 36.6 ms | 674 us | 1.4 KB | 2.30 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.5 ms | 20.5 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 16.8 ms | 482 us | 2.0 KB | 4.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 7.9 ms | 50.7 us | 479 B | 2.26 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.0 ms | 12.3 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 7.2 ms | 25.8 us | 1.7 KB | 3.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.0 ms | 145 us | 434 B | 2.02 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.4 ms | 9.2 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 8.5 ms | 15.7 us | 1.7 KB | 3.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.4 ms | 8.2 us | 434 B | 2.21 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.3 ms | 186 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 77.1 ms | 88.5 us | 3.6 KB | 5.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 29.4 ms | 156 us | 1.4 KB | 2.21 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 8.8 ms | 104 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 34.5 ms | 13.2 us | 2.6 KB | 3.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 18.6 ms | 245 us | 961 B | 2.12 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 9.8 ms | 42.9 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 38.5 ms | 18.5 us | 2.6 KB | 3.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 25.6 ms | 52.0 us | 1.0 KB | 2.60 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 203 ms | 710 us | 10.1 MB | 1.00 |  |
| - | ProGPU | 1.01 s | 3.1 ms | 472.8 MB | 4.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 315 ms | 10.0 ms | 1.5 KB | 1.55 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 31.1 ms | 131 us | 0 B | 1.00 |  |
| Case=all-states | ProGPU | 187 ms | 1.8 ms | 43.3 KB | 6.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | ProGPU Readback | 499 ms | 16.4 ms | 263.7 MB | 16.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | SkiaSharp | 66.5 ms | 336 us | 0 B | 2.14 |  |
| Case=all-states | SkiaSharp GPU | 55.4 ms | 1.4 ms | 0 B | 1.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | SkiaSharp GPU Readback | 230 ms | 7.4 ms | 4.0 KB | 7.40 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | SDM new | 439 us | 616 ns | 13 B | 1.00 |  |
| Case=mississippi | ProGPU | 10.1 ms | 709 us | 3.6 KB | 23.13 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | ProGPU Readback | 19.3 ms | 853 us | 7.6 MB | 44.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | SkiaSharp | 961 us | 5.5 us | 30 B | 2.19 |  |
| Case=mississippi | SkiaSharp GPU | 2.6 ms | 110 us | 55 B | 6.01 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | SkiaSharp GPU Readback | 4.6 ms | 261 us | 129 B | 10.52 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | SDM new | 548 us | 60.3 us | 16 B | 1.00 |  |
| Case=utah | ProGPU | 10.8 ms | 905 us | 3.6 KB | 19.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | ProGPU Readback | 20.8 ms | 1.1 ms | 7.6 MB | 38.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | SkiaSharp | 747 us | 20.1 us | 25 B | 1.36 |  |
| Case=utah | SkiaSharp GPU | 2.2 ms | 10.8 us | 77 B | 3.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | SkiaSharp GPU Readback | 6.2 ms | 132 us | 166 B | 11.35 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 445 us | 4.8 us | 0 B | 1.00 |  |
| Case=Decorated | ProGPU | 11.3 ms | 885 us | 219.7 KB | 25.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | ProGPU Readback | 18.1 ms | 1.0 ms | 3.9 MB | 40.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | SkiaSharp | 2.7 ms | 107 us | 4.1 KB | 6.18 |  |
| Case=Decorated | SkiaSharp GPU | 3.0 ms | 148 us | 4.1 KB | 6.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | SkiaSharp GPU Readback | 3.8 ms | 143 us | 4.1 KB | 8.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | SDM new | 18.7 ms | 222 us | 2.2 MB | 1.00 |  |
| Case=Outlined | ProGPU | 267 ms | 4.5 ms | 1.9 MB | 14.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | ProGPU Readback | 256 ms | 3.2 ms | 5.6 MB | 13.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | SkiaSharp | 40.1 ms | 1.2 ms | 3.1 KB | 2.14 |  |
| Case=Outlined | SkiaSharp GPU | 66.1 ms | 3.5 ms | 3.9 KB | 3.53 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | SkiaSharp GPU Readback | 63.2 ms | 770 us | 3.0 KB | 3.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | SDM new | 377 us | 1.9 us | 12 B | 1.00 |  |
| Case=Plain | ProGPU | 8.0 ms | 576 us | 18.2 KB | 21.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | ProGPU Readback | 12.0 ms | 600 us | 3.7 MB | 31.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | SkiaSharp | 2.2 ms | 8.4 us | 4.1 KB | 5.87 |  |
| Case=Plain | SkiaSharp GPU | 2.1 ms | 123 us | 4.1 KB | 5.53 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | SkiaSharp GPU Readback | 3.3 ms | 174 us | 4.1 KB | 8.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | SDM new | 383 us | 2.1 us | 10 B | 1.00 |  |
| Case=RepeatedGlyphs | ProGPU | 9.1 ms | 353 us | 18.3 KB | 23.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | ProGPU Readback | 14.2 ms | 184 us | 3.7 MB | 37.20 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | SkiaSharp | 2.9 ms | 16.3 us | 4.1 KB | 7.70 |  |
| Case=RepeatedGlyphs | SkiaSharp GPU | 2.1 ms | 48.8 us | 4.1 KB | 5.60 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | SkiaSharp GPU Readback | 3.1 ms | 42.1 us | 4.1 KB | 8.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.4 ms | 24.8 us | 0 B | 1.00 |  |
| Case=DrawBeziers | ProGPU | 10.2 ms | 534 us | 134.4 KB | 1.60 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | ProGPU Readback | 13.1 ms | 432 us | 3.8 MB | 2.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | SkiaSharp | 25.6 ms | 230 us | 16.4 KB | 4.01 |  |
| Case=DrawBeziers | SkiaSharp GPU | 63.1 ms | 3.1 ms | 16.4 KB | 9.87 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | SkiaSharp GPU Readback | 54.0 ms | 402 us | 18.4 KB | 8.45 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | SDM new | 1.1 ms | 2.5 us | 25 B | 1.00 |  |
| Case=DrawPolygon | ProGPU | 4.9 ms | 397 us | 48.8 KB | 4.48 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | ProGPU Readback | 7.6 ms | 190 us | 3.7 MB | 6.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | SkiaSharp | 4.2 ms | 135 us | 7.1 KB | 3.82 |  |
| Case=DrawPolygon | SkiaSharp GPU | 11.6 ms | 468 us | 7.3 KB | 10.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | SkiaSharp GPU Readback | 11.9 ms | 542 us | 7.4 KB | 10.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | SDM new | 12.9 ms | 156 us | 332 B | 1.00 |  |
| Case=EllipseStressTest | ProGPU | 39.1 ms | 838 us | 306.8 KB | 3.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | ProGPU Readback | 42.5 ms | 2.0 ms | 4.0 MB | 3.31 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | SkiaSharp | 67.4 ms | 2.2 ms | 1.8 KB | 5.24 |  |
| Case=EllipseStressTest | SkiaSharp GPU | 13.9 ms | 317 us | 362 B | 1.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | SkiaSharp GPU Readback | 16.2 ms | 227 us | 443 B | 1.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | SDM new | 3.1 ms | 111 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | ProGPU | 5.7 ms | 311 us | 5.4 KB | 1.81 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | ProGPU Readback | 11.2 ms | 549 us | 3.7 MB | 3.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | SkiaSharp | 7.8 ms | 34.7 us | 1.0 KB | 2.50 |  |
| Case=FillPathGradientBrush | SkiaSharp GPU | 1.5 ms | 42.1 us | 879 B | 0.47 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | SkiaSharp GPU Readback | 2.6 ms | 47.7 us | 907 B | 0.85 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | SDM new | 829 us | 2.9 us | 18 B | 1.00 |  |
| Case=FillRectangle | ProGPU | 17.5 ms | 653 us | 607.0 KB | 21.09 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | ProGPU Readback | 21.5 ms | 1.6 ms | 4.3 MB | 25.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | SkiaSharp | 1.6 ms | 6.4 us | 38 B | 1.91 |  |
| Case=FillRectangle | SkiaSharp GPU | 6.2 ms | 215 us | 166 B | 7.50 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | SkiaSharp GPU Readback | 8.5 ms | 573 us | 221 B | 10.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | SDM new | 270 us | 1.6 us | 415 B | 1.00 |  |
| Case=FillWithPattern | ProGPU | 4.9 ms | 73.4 us | 3.2 KB | 18.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | ProGPU Readback | 9.5 ms | 99.3 us | 3.7 MB | 35.24 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | SkiaSharp | 10.8 ms | 94.8 us | 496 B | 39.91 |  |
| Case=FillWithPattern | SkiaSharp GPU | 1.1 ms | 11.4 us | 228 B | 4.17 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | SkiaSharp GPU Readback | 2.5 ms | 76.1 us | 260 B | 9.40 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 23.0 ms | 25.0 us | 56 B | 1.00 |  |
| - | ProGPU | 66.3 ms | 3.0 ms | 3.3 MB | 2.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | ProGPU Readback | 82.8 ms | 898 us | 26.2 MB | 3.60 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 88.0 ms | 609 us | 88 B | 3.82 |  |
| - | SkiaSharp GPU | 104 ms | 3.1 ms | 88 B | 4.50 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp GPU Readback | 106 ms | 3.7 ms | 4.4 KB | 4.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 5.2 ms | 48.2 us | 128.2 KB | 1.00 | worst frame 16.99 ms, p99 16.99 ms, over 80 frames |
| Case=AnimationTick | SDM GPU | 6.7 ms | 699 us | 128.2 KB | 1.29 | worst frame 21.83 ms, p99 21.83 ms, over 80 frames; no usable GPU: CPU |
| Case=AnimationTick | ProGPU | 69.4 ms | 13.0 ms | 254.9 KB | 13.42 | worst frame 173.53 ms, p99 173.53 ms, over 9 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | ProGPU Readback | 79.4 ms | 11.8 ms | 16.1 MB | 15.35 | worst frame 177.22 ms, p99 177.22 ms, over 9 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | SkiaSharp | 22.7 ms | 199 us | 17.1 KB | 4.39 | worst frame 29.75 ms, p99 29.75 ms, over 54 frames |
| Case=AnimationTick | SkiaSharp GPU | 11.0 ms | 168 us | 17.1 KB | 2.12 | worst frame 30.61 ms, p99 30.61 ms, over 97 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | SkiaSharp GPU Readback | 18.0 ms | 874 us | 17.5 KB | 3.48 | worst frame 59.71 ms, p99 59.71 ms, over 99 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | SDM new | 6.7 ms | 21.5 us | 315.3 KB | 1.00 |  |
| Case=DataGrid | SDM GPU | 7.0 ms | 119 us | 315.3 KB | 1.05 | no usable GPU: CPU |
| Case=DataGrid | ProGPU | 49.3 ms | 2.0 ms | 3.5 MB | 7.35 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | ProGPU Readback | 56.9 ms | 1.5 ms | 19.3 MB | 8.48 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | SkiaSharp | 8.6 ms | 59.7 us | 81.6 KB | 1.28 |  |
| Case=DataGrid | SkiaSharp GPU | 11.9 ms | 629 us | 81.6 KB | 1.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | SkiaSharp GPU Readback | 16.3 ms | 180 us | 81.7 KB | 2.44 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | SDM new | 241 us | 3.2 us | 22.6 KB | 1.00 |  |
| Case=DirtyRegion | SDM GPU | 245 us | 3.1 us | 22.6 KB | 1.01 | no usable GPU: CPU |
| Case=DirtyRegion | ProGPU | 3.0 ms | 150 us | 56.8 KB | 12.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | ProGPU Readback | 20.2 ms | 1.2 ms | 15.9 MB | 83.52 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | SkiaSharp | 623 us | 1.9 us | 2.8 KB | 2.58 |  |
| Case=DirtyRegion | SkiaSharp GPU | 1.1 ms | 31.9 us | 2.8 KB | 4.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | SkiaSharp GPU Readback | 4.3 ms | 35.9 us | 2.9 KB | 17.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | SDM new | 10.5 ms | 361 us | 142.4 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM GPU | 11.7 ms | 997 us | 142.8 KB | 1.12 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; no usable GPU: CPU |
| Case=Effects | ProGPU | 91.4 ms | 2.5 ms | 15.3 MB | 8.74 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | ProGPU Readback | 116 ms | 6.4 ms | 31.1 MB | 11.06 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | SkiaSharp | 23.3 ms | 112 us | 17.6 KB | 2.23 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SkiaSharp GPU | 15.0 ms | 358 us | 17.5 KB | 1.43 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | SkiaSharp GPU Readback | 20.0 ms | 486 us | 17.6 KB | 1.91 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | SDM new | 10.2 ms | 98.4 us | 176.6 KB | 1.00 |  |
| Case=OpacityLayers | SDM GPU | 12.7 ms | 198 us | 176.6 KB | 1.24 | no usable GPU: CPU |
| Case=OpacityLayers | ProGPU | 608 ms | 11.6 ms | 2.3 MB | 59.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | ProGPU Readback | 608 ms | 28.4 ms | 18.2 MB | 59.36 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | SkiaSharp | 68.8 ms | 224 us | 7.7 KB | 6.72 |  |
| Case=OpacityLayers | SkiaSharp GPU | 27.2 ms | 360 us | 6.6 KB | 2.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | SkiaSharp GPU Readback | 34.5 ms | 1.9 ms | 6.6 KB | 3.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | SDM new | 5.5 ms | 113 us | 126.9 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM GPU | 5.3 ms | 81.1 us | 126.9 KB | 0.95 | no usable GPU: CPU |
| Case=WindowFrame-1080p | ProGPU | 33.6 ms | 637 us | 255.9 KB | 6.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | ProGPU Readback | 50.2 ms | 1.8 ms | 16.1 MB | 9.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | SkiaSharp | 22.3 ms | 176 us | 17.7 KB | 4.03 |  |
| Case=WindowFrame-1080p | SkiaSharp GPU | 12.0 ms | 330 us | 17.4 KB | 2.17 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | SkiaSharp GPU Readback | 14.6 ms | 261 us | 17.7 KB | 2.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | SDM new | 13.2 ms | 240 us | 127.4 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM GPU | 15.5 ms | 345 us | 128.2 KB | 1.17 | no usable GPU: CPU |
| Case=WindowFrame-4K | ProGPU | 62.0 ms | 691 us | 258.0 KB | 4.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | ProGPU Readback | 133 ms | 4.6 ms | 63.5 MB | 10.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | SkiaSharp | 78.4 ms | 516 us | 19.2 KB | 5.93 |  |
| Case=WindowFrame-4K | SkiaSharp GPU | 21.6 ms | 773 us | 17.7 KB | 1.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | SkiaSharp GPU Readback | 42.4 ms | 1.1 ms | 18.1 KB | 3.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | SDM new | 6.5 ms | 28.6 us | 131.2 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM GPU | 6.6 ms | 55.0 us | 131.3 KB | 1.01 | no usable GPU: CPU |
| Case=WindowFrameZoom-1.25 | ProGPU | 45.0 ms | 1.5 ms | 256.0 KB | 6.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 77.7 ms | 2.6 ms | 25.0 MB | 11.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 36.4 ms | 475 us | 18.2 KB | 5.56 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU | 16.1 ms | 859 us | 17.5 KB | 2.47 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU Readback | 25.0 ms | 2.0 ms | 18.1 KB | 3.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | SDM new | 7.4 ms | 62.8 us | 131.3 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM GPU | 8.2 ms | 253 us | 131.4 KB | 1.11 | no usable GPU: CPU |
| Case=WindowFrameZoom-1.5 | ProGPU | 62.6 ms | 2.3 ms | 258.1 KB | 8.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 104 ms | 748 us | 35.9 MB | 13.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 51.9 ms | 110 us | 18.2 KB | 6.98 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU | 21.1 ms | 1.5 ms | 17.6 KB | 2.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU Readback | 35.5 ms | 1.9 ms | 18.1 KB | 4.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | SDM new | 15.2 ms | 172 us | 69.2 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM GPU | 13.2 ms | 347 us | 69.2 KB | 0.87 | no usable GPU: CPU |
| Case=WindowFrameZoom-2.0 | ProGPU | 108 ms | 3.0 ms | 262.3 KB | 7.11 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 165 ms | 5.0 ms | 63.5 MB | 10.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 94.7 ms | 3.7 ms | 19.2 KB | 6.25 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU | 32.7 ms | 860 us | 18.1 KB | 2.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU Readback | 51.4 ms | 1.5 ms | 18.1 KB | 3.39 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 307 us | 4.4 us | 289 B | 1.00 |  |
| Case=Crop | SDM GPU | 299 us | 1.9 us | 289 B | 0.98 | no usable GPU: CPU |
| Case=Crop | ProGPU | 13.8 ms | 527 us | 10.7 MB | 45.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | ProGPU Readback | 15.9 ms | 284 us | 10.7 MB | 51.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | SkiaSharp | 496 us | 13.6 us | 184 B | 1.62 |  |
| Case=Crop | SkiaSharp GPU | 1.9 ms | 31.9 us | 1.4 KB | 6.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | SkiaSharp GPU Readback | 4.1 ms | 261 us | 1.5 KB | 13.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | SDM new | 4.9 ms | 141 us | 534.8 KB | 1.00 |  |
| Case=Resize | SDM GPU | 5.5 ms | 283 us | 555.6 KB | 1.13 | no usable GPU: CPU |
| Case=Resize | ProGPU | 13.3 ms | 706 us | 689.2 KB | 2.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | ProGPU Readback | 14.8 ms | 745 us | 2.0 MB | 3.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | SkiaSharp | 10.8 ms | 193 us | 453 B | 2.22 |  |
| Case=Resize | SkiaSharp GPU | 2.4 ms | 72.9 us | 1.5 KB | 0.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | SkiaSharp GPU Readback | 3.8 ms | 279 us | 1.5 KB | 0.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | SDM new | 19.1 ms | 263 us | 273.7 KB | 1.00 |  |
| Case=Rotate | SDM GPU | 22.8 ms | 1.3 ms | 272.5 KB | 1.19 | no usable GPU: CPU |
| Case=Rotate | ProGPU | 32.7 ms | 1.5 ms | 22.2 MB | 1.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | ProGPU Readback | 68.5 ms | 467 us | 66.7 MB | 3.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | SkiaSharp | 72.5 ms | 263 us | 2.0 KB | 3.79 |  |
| Case=Rotate | SkiaSharp GPU | 14.5 ms | 392 us | 1.9 KB | 0.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | SkiaSharp GPU Readback | 38.2 ms | 1.3 ms | 2.3 KB | 2.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | SDM new | 19.0 ms | 1.1 ms | 182.2 KB | 1.00 |  |
| Case=Skew | SDM GPU | 19.1 ms | 427 us | 182.4 KB | 1.01 | no usable GPU: CPU |
| Case=Skew | ProGPU | 26.3 ms | 150 us | 16.8 MB | 1.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | ProGPU Readback | 55.8 ms | 826 us | 50.3 MB | 2.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | SkiaSharp | 66.5 ms | 172 us | 2.0 KB | 3.50 |  |
| Case=Skew | SkiaSharp GPU | 12.9 ms | 259 us | 1.8 KB | 0.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | SkiaSharp GPU Readback | 32.0 ms | 1.5 ms | 2.3 KB | 1.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 14.6 ms | 450 us | 5.9 KB | 1.00 |  |
| Case=Blur-1080p | SDM GPU | 13.2 ms | 887 us | 5.9 KB | 0.91 | no usable GPU: CPU |
| Case=Blur-1080p | SkiaSharp | 18.6 ms | 53.5 us | 104 B | 1.28 |  |
| Case=Blur-1080p | SkiaSharp GPU | 14.6 ms | 134 us | 104 B | 1.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Blur-1080p | SkiaSharp GPU Readback | 19.8 ms | 274 us | 768 B | 1.36 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Blur-4K | SDM new | 82.9 ms | 10.7 ms | 8.4 KB | 1.00 |  |
| Case=Blur-4K | SDM GPU | 74.3 ms | 5.6 ms | 8.5 KB | 0.90 | no usable GPU: CPU |
| Case=Blur-4K | SkiaSharp | 68.1 ms | 3.3 ms | 1.7 KB | 0.82 |  |
| Case=Blur-4K | SkiaSharp GPU | 53.6 ms | 458 us | 1.1 KB | 0.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Blur-4K | SkiaSharp GPU Readback | 79.8 ms | 2.0 ms | 2.0 KB | 0.96 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-1080p | SDM new | 9.2 ms | 135 us | 677.5 KB | 1.00 |  |
| Case=Enlarge-1080p | SDM GPU | 9.2 ms | 275 us | 677.3 KB | 1.00 | no usable GPU: CPU |
| Case=Enlarge-1080p | ProGPU | 81.0 ms | 1.1 ms | 984 B | 8.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-1080p | ProGPU Readback | 91.6 ms | 1.8 ms | 15.8 MB | 9.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-1080p | SkiaSharp | 107 ms | 4.4 ms | 3.7 KB | 11.60 |  |
| Case=Enlarge-1080p | SkiaSharp GPU | 15.1 ms | 102 us | 555 B | 1.64 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-1080p | SkiaSharp GPU Readback | 21.4 ms | 350 us | 681 B | 2.33 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-4K | SDM new | 34.4 ms | 487 us | 1.3 MB | 1.00 |  |
| Case=Enlarge-4K | SDM GPU | 35.7 ms | 1.8 ms | 1.3 MB | 1.04 | no usable GPU: CPU |
| Case=Enlarge-4K | ProGPU | 299 ms | 4.9 ms | 5.2 KB | 8.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-4K | ProGPU Readback | 471 ms | 22.4 ms | 63.3 MB | 13.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-4K | SkiaSharp | 442 ms | 125 us | 3.7 KB | 12.85 |  |
| Case=Enlarge-4K | SkiaSharp GPU | 62.0 ms | 930 us | 2.1 KB | 1.80 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-4K | SkiaSharp GPU Readback | 83.0 ms | 733 us | 2.1 KB | 2.41 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-1080p | SDM new | 57.7 ms | 364 us | 184.3 KB | 1.00 |  |
| Case=Rotate-1080p | SDM GPU | 60.0 ms | 1.3 ms | 181.8 KB | 1.04 | no usable GPU: CPU |
| Case=Rotate-1080p | ProGPU | 68.6 ms | 1.5 ms | 3.1 KB | 1.19 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-1080p | ProGPU Readback | 96.6 ms | 5.0 ms | 15.8 MB | 1.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-1080p | SkiaSharp | 84.8 ms | 46.2 us | 3.7 KB | 1.47 |  |
| Case=Rotate-1080p | SkiaSharp GPU | 14.9 ms | 225 us | 510 B | 0.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-1080p | SkiaSharp GPU Readback | 21.4 ms | 487 us | 776 B | 0.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-4K | SDM new | 275 ms | 27.3 ms | 378.2 KB | 1.00 |  |
| Case=Rotate-4K | SDM GPU | 243 ms | 20.0 ms | 373.1 KB | 0.88 | no usable GPU: CPU |
| Case=Rotate-4K | ProGPU | 279 ms | 4.4 ms | 5.2 KB | 1.01 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-4K | ProGPU Readback | 328 ms | 2.2 ms | 63.3 MB | 1.19 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-4K | SkiaSharp | 392 ms | 20.8 ms | 3.7 KB | 1.42 |  |
| Case=Rotate-4K | SkiaSharp GPU | 59.6 ms | 593 us | 2.1 KB | 0.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-4K | SkiaSharp GPU Readback | 89.7 ms | 2.8 ms | 4.0 KB | 0.33 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-1080p | SDM new | 13.6 ms | 382 us | 8.6 KB | 1.00 |  |
| Case=Shadow-1080p | SDM GPU | 12.8 ms | 150 us | 8.5 KB | 0.94 | no usable GPU: CPU |
| Case=Shadow-1080p | SkiaSharp | 56.1 ms | 760 us | 1.0 KB | 4.14 |  |
| Case=Shadow-1080p | SkiaSharp GPU | 18.0 ms | 292 us | 610 B | 1.33 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-1080p | SkiaSharp GPU Readback | 23.2 ms | 130 us | 776 B | 1.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-4K | SDM new | 69.5 ms | 2.3 ms | 10.6 KB | 1.00 |  |
| Case=Shadow-4K | SDM GPU | 64.0 ms | 2.0 ms | 10.5 KB | 0.92 | no usable GPU: CPU |
| Case=Shadow-4K | SkiaSharp | 257 ms | 300 us | 3.7 KB | 3.70 |  |
| Case=Shadow-4K | SkiaSharp GPU | 73.5 ms | 1.1 ms | 2.1 KB | 1.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-4K | SkiaSharp GPU Readback | 93.4 ms | 204 us | 2.1 KB | 1.34 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 7.7 ms | 175 us | 315.3 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SDM GPU | 8.0 ms | 281 us | 315.3 KB | 1.03 | no usable GPU: CPU |
| Workers=1, Workload=DataGrid | ProGPU | 43.7 ms | 2.7 ms | 3.5 MB | 5.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | ProGPU Readback | 55.0 ms | 1.8 ms | 19.3 MB | 7.11 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | SkiaSharp | 10.2 ms | 478 us | 81.3 KB | 1.32 |  |
| Workers=1, Workload=DataGrid | SkiaSharp GPU | 11.2 ms | 424 us | 81.3 KB | 1.44 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | SkiaSharp GPU Readback | 16.3 ms | 292 us | 81.8 KB | 2.10 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | SDM new | 5.0 ms | 75.8 us | 192 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM GPU | 4.8 ms | 28.9 us | 217 B | 0.96 | no usable GPU: CPU |
| Workers=1, Workload=DrawScene | ProGPU | 15.2 ms | 547 us | 236.2 KB | 3.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | ProGPU Readback | 20.1 ms | 485 us | 3.9 MB | 3.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | SkiaSharp | 26.2 ms | 1.6 ms | 9.0 KB | 5.20 |  |
| Workers=1, Workload=DrawScene | SkiaSharp GPU | 13.2 ms | 201 us | 8.7 KB | 2.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | SkiaSharp GPU Readback | 15.5 ms | 351 us | 8.7 KB | 3.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | SDM new | 9.7 ms | 251 us | 142.5 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM GPU | 9.2 ms | 101 us | 142.4 KB | 0.95 | no usable GPU: CPU |
| Workers=1, Workload=Effects | ProGPU | 80.4 ms | 1.7 ms | 15.3 MB | 8.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | ProGPU Readback | 108 ms | 2.5 ms | 31.1 MB | 11.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | SkiaSharp | 23.5 ms | 467 us | 17.8 KB | 2.41 |  |
| Workers=1, Workload=Effects | SkiaSharp GPU | 15.3 ms | 417 us | 17.4 KB | 1.57 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | SkiaSharp GPU Readback | 21.8 ms | 623 us | 17.7 KB | 2.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | SDM new | 39.4 ms | 1.1 ms | 372.4 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 40.7 ms | 279 us | 372.4 KB | 1.03 | no usable GPU: CPU |
| Workers=1, Workload=LoadResizeSave | ProGPU | 157 ms | 1.8 ms | 57.4 MB | 3.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 153 ms | 3.8 ms | 57.4 MB | 3.87 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 63.1 ms | 2.6 ms | 4.3 KB | 1.60 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 12.2 ms | 142 us | 176.6 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM GPU | 12.1 ms | 221 us | 176.6 KB | 1.00 | no usable GPU: CPU |
| Workers=1, Workload=OpacityLayers | ProGPU | 505 ms | 13.6 ms | 2.3 MB | 41.48 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 545 ms | 16.0 ms | 18.2 MB | 44.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 72.9 ms | 2.0 ms | 7.7 KB | 5.98 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU | 23.6 ms | 214 us | 6.3 KB | 1.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU Readback | 32.5 ms | 917 us | 6.6 KB | 2.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | SDM new | 5.5 ms | 181 us | 126.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM GPU | 5.5 ms | 69.9 us | 126.9 KB | 1.01 | no usable GPU: CPU |
| Workers=1, Workload=WindowFrame | ProGPU | 33.5 ms | 958 us | 255.8 KB | 6.13 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 49.1 ms | 884 us | 16.1 MB | 8.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | SkiaSharp | 21.0 ms | 937 us | 17.7 KB | 3.85 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU | 8.3 ms | 97.9 us | 17.3 KB | 1.51 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU Readback | 13.6 ms | 156 us | 17.5 KB | 2.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SDM new | 13.7 ms | 608 us | 127.3 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM GPU | 13.9 ms | 1.0 ms | 127.2 KB | 1.01 | no usable GPU: CPU |
| Workers=1, Workload=WindowFrame4K | ProGPU | 69.1 ms | 2.5 ms | 257.8 KB | 5.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 121 ms | 2.5 ms | 63.5 MB | 8.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 77.1 ms | 2.0 ms | 19.2 KB | 5.61 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU | 19.3 ms | 381 us | 17.7 KB | 1.41 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU Readback | 41.2 ms | 478 us | 18.1 KB | 3.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 14.3 ms | 641 us | 69.4 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM GPU | 16.1 ms | 606 us | 70.1 KB | 1.13 | no usable GPU: CPU |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 104 ms | 6.5 ms | 257.9 KB | 7.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 155 ms | 6.9 ms | 63.5 MB | 10.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 87.6 ms | 348 us | 19.2 KB | 6.11 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU | 24.1 ms | 166 us | 17.8 KB | 1.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 45.9 ms | 629 us | 18.1 KB | 3.20 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | SDM new | 40.1 ms | 621 us | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM GPU | 43.0 ms | 172 us | 4.9 MB | 1.07 | no usable GPU: CPU |
| Workers=16, Workload=DataGrid | ProGPU | 485 ms | 9.7 ms | 55.4 MB | 12.10 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | ProGPU Readback | 593 ms | 23.9 ms | 308.5 MB | 14.81 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | SkiaSharp | 73.1 ms | 4.4 ms | 1.3 MB | 1.82 |  |
| Workers=16, Workload=DataGrid | SkiaSharp GPU | 120 ms | 5.3 ms | 1.3 MB | 2.98 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | SkiaSharp GPU Readback | 137 ms | 13.2 ms | 1.3 MB | 3.41 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | SDM new | 59.6 ms | 1.9 ms | 2.1 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM GPU | 62.0 ms | 1.9 ms | 2.1 MB | 1.04 | no usable GPU: CPU |
| Workers=16, Workload=Effects | ProGPU | 834 ms | 31.1 ms | 244.1 MB | 13.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | ProGPU Readback | 976 ms | 56.4 ms | 497.2 MB | 16.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | SkiaSharp | 125 ms | 4.2 ms | 278.3 KB | 2.09 |  |
| Workers=16, Workload=Effects | SkiaSharp GPU | 155 ms | 11.7 ms | 278.0 KB | 2.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | SkiaSharp GPU Readback | 183 ms | 15.1 ms | 278.0 KB | 3.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | SDM new | 70.0 ms | 7.3 ms | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM GPU | 67.0 ms | 3.6 ms | 2.8 MB | 0.96 | no usable GPU: CPU |
| Workers=16, Workload=OpacityLayers | ProGPU | 7.29 s | 190 ms | 37.1 MB | 104.10 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 6.71 s | 144 ms | 290.4 MB | 95.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 296 ms | 14.3 ms | 94.2 KB | 4.22 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU | 240 ms | 24.2 ms | 93.9 KB | 3.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU Readback | 280 ms | 30.0 ms | 93.9 KB | 4.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | SDM new | 34.1 ms | 514 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM GPU | 37.3 ms | 2.5 ms | 2.0 MB | 1.10 | no usable GPU: CPU |
| Workers=16, Workload=WindowFrame | ProGPU | 468 ms | 15.9 ms | 4.0 MB | 13.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 637 ms | 19.2 ms | 257.1 MB | 18.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | SkiaSharp | 105 ms | 2.5 ms | 278.0 KB | 3.08 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU | 90.2 ms | 3.7 ms | 275.7 KB | 2.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU Readback | 133 ms | 2.0 ms | 277.6 KB | 3.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SDM new | 92.8 ms | 2.0 ms | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM GPU | 100 ms | 3.4 ms | 2.0 MB | 1.08 | no usable GPU: CPU |
| Workers=16, Workload=WindowFrame4K | ProGPU | 1.19 s | 22.2 ms | 4.0 MB | 12.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 1.58 s | 16.9 ms | 1016.5 MB | 16.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 364 ms | 30.0 ms | 278.0 KB | 3.93 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU | 185 ms | 8.6 ms | 277.6 KB | 1.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU Readback | 321 ms | 32.4 ms | 277.6 KB | 3.46 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 106 ms | 2.8 ms | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM GPU | 109 ms | 2.1 ms | 1.1 MB | 1.02 | no usable GPU: CPU |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 1.58 s | 82.8 ms | 4.0 MB | 14.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 2.02 s | 41.1 ms | 1016.5 MB | 18.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 406 ms | 8.4 ms | 278.0 KB | 3.81 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU | 317 ms | 17.3 ms | 277.6 KB | 2.98 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 358 ms | 21.5 ms | 277.6 KB | 3.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | SDM new | 7.6 ms | 65.8 us | 630.5 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM GPU | 7.7 ms | 34.4 us | 630.5 KB | 1.01 | no usable GPU: CPU |
| Workers=2, Workload=DataGrid | ProGPU | 81.2 ms | 3.2 ms | 6.9 MB | 10.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | ProGPU Readback | 84.9 ms | 1.4 ms | 38.6 MB | 11.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | SkiaSharp | 12.2 ms | 70.0 us | 162.9 KB | 1.60 |  |
| Workers=2, Workload=DataGrid | SkiaSharp GPU | 18.0 ms | 285 us | 162.9 KB | 2.36 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | SkiaSharp GPU Readback | 23.3 ms | 102 us | 163.1 KB | 3.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | SDM new | 6.1 ms | 205 us | 188 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM GPU | 5.3 ms | 107 us | 188 B | 0.86 | no usable GPU: CPU |
| Workers=2, Workload=DrawScene | ProGPU | 25.6 ms | 564 us | 473.7 KB | 4.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | ProGPU Readback | 33.1 ms | 514 us | 7.8 MB | 5.39 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | SkiaSharp | 25.7 ms | 341 us | 16.6 KB | 4.18 |  |
| Workers=2, Workload=DrawScene | SkiaSharp GPU | 26.1 ms | 385 us | 17.5 KB | 4.24 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | SkiaSharp GPU Readback | 28.1 ms | 293 us | 17.2 KB | 4.57 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | SDM new | 12.6 ms | 202 us | 275.3 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM GPU | 12.5 ms | 413 us | 274.5 KB | 0.99 | no usable GPU: CPU |
| Workers=2, Workload=Effects | ProGPU | 114 ms | 3.3 ms | 30.5 MB | 9.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | ProGPU Readback | 134 ms | 2.4 ms | 62.2 MB | 10.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | SkiaSharp | 28.2 ms | 1.3 ms | 34.8 KB | 2.23 |  |
| Workers=2, Workload=Effects | SkiaSharp GPU | 24.5 ms | 184 us | 34.7 KB | 1.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | SkiaSharp GPU Readback | 32.2 ms | 540 us | 35.1 KB | 2.55 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | SDM new | 42.3 ms | 1.4 ms | 743.2 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM GPU | 42.0 ms | 529 us | 743.2 KB | 0.99 | no usable GPU: CPU |
| Workers=2, Workload=LoadResizeSave | ProGPU | 166 ms | 5.3 ms | 114.8 MB | 3.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 159 ms | 4.8 ms | 114.8 MB | 3.75 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 64.4 ms | 180 us | 6.4 KB | 1.52 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 14.1 ms | 797 us | 352.7 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM GPU | 13.1 ms | 87.0 us | 352.6 KB | 0.93 | no usable GPU: CPU |
| Workers=2, Workload=OpacityLayers | ProGPU | 847 ms | 17.8 ms | 4.6 MB | 60.09 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 776 ms | 32.5 ms | 36.3 MB | 55.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 67.5 ms | 1.8 ms | 13.4 KB | 4.79 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU | 44.7 ms | 2.3 ms | 12.2 KB | 3.17 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU Readback | 50.5 ms | 1.2 ms | 12.2 KB | 3.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | SDM new | 6.5 ms | 191 us | 253.6 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM GPU | 5.9 ms | 57.5 us | 253.6 KB | 0.91 | no usable GPU: CPU |
| Workers=2, Workload=WindowFrame | ProGPU | 56.4 ms | 1.2 ms | 509.7 KB | 8.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 70.5 ms | 888 us | 32.1 MB | 10.87 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | SkiaSharp | 22.5 ms | 120 us | 34.8 KB | 3.46 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU | 14.5 ms | 430 us | 34.7 KB | 2.24 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU Readback | 20.4 ms | 183 us | 34.8 KB | 3.15 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SDM new | 15.1 ms | 352 us | 254.0 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM GPU | 18.2 ms | 961 us | 254.2 KB | 1.21 | no usable GPU: CPU |
| Workers=2, Workload=WindowFrame4K | ProGPU | 127 ms | 1.8 ms | 516.0 KB | 8.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 187 ms | 3.2 ms | 127.1 MB | 12.39 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 78.1 ms | 277 us | 36.3 KB | 5.18 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU | 35.4 ms | 892 us | 35.2 KB | 2.35 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU Readback | 56.5 ms | 922 us | 35.2 KB | 3.75 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 16.3 ms | 543 us | 138.1 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM GPU | 19.0 ms | 1.5 ms | 138.3 KB | 1.17 | no usable GPU: CPU |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 168 ms | 2.3 ms | 516.2 KB | 10.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 244 ms | 11.6 ms | 127.1 MB | 15.01 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 89.0 ms | 201 us | 36.3 KB | 5.47 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU | 44.8 ms | 673 us | 35.2 KB | 2.75 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 66.4 ms | 963 us | 36.2 KB | 4.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | SDM new | 9.6 ms | 274 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM GPU | 8.4 ms | 111 us | 1.2 MB | 0.87 | no usable GPU: CPU |
| Workers=4, Workload=DataGrid | ProGPU | 129 ms | 3.3 ms | 13.8 MB | 13.48 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | ProGPU Readback | 156 ms | 2.4 ms | 77.1 MB | 16.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | SkiaSharp | 15.5 ms | 119 us | 325.5 KB | 1.62 |  |
| Workers=4, Workload=DataGrid | SkiaSharp GPU | 32.0 ms | 404 us | 326.0 KB | 3.34 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | SkiaSharp GPU Readback | 40.9 ms | 1.0 ms | 326.0 KB | 4.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | SDM new | 7.2 ms | 224 us | 333 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM GPU | 6.8 ms | 354 us | 300 B | 0.94 | no usable GPU: CPU |
| Workers=4, Workload=DrawScene | ProGPU | 51.4 ms | 1.1 ms | 946.7 KB | 7.12 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | ProGPU Readback | 62.9 ms | 1.6 ms | 15.6 MB | 8.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | SkiaSharp | 26.5 ms | 121 us | 34.2 KB | 3.68 |  |
| Workers=4, Workload=DrawScene | SkiaSharp GPU | 42.9 ms | 1.4 ms | 34.1 KB | 5.95 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | SkiaSharp GPU Readback | 41.9 ms | 1.4 ms | 34.1 KB | 5.80 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | SDM new | 16.9 ms | 443 us | 538.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM GPU | 16.5 ms | 547 us | 539.7 KB | 0.98 | no usable GPU: CPU |
| Workers=4, Workload=Effects | ProGPU | 217 ms | 5.8 ms | 61.0 MB | 12.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | ProGPU Readback | 239 ms | 4.4 ms | 124.3 MB | 14.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | SkiaSharp | 28.9 ms | 1.1 ms | 69.3 KB | 1.71 |  |
| Workers=4, Workload=Effects | SkiaSharp GPU | 38.8 ms | 971 us | 69.2 KB | 2.30 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | SkiaSharp GPU Readback | 45.2 ms | 2.0 ms | 69.2 KB | 2.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | SDM new | 54.3 ms | 4.1 ms | 1.5 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM GPU | 56.1 ms | 3.7 ms | 1.5 MB | 1.03 | no usable GPU: CPU |
| Workers=4, Workload=LoadResizeSave | ProGPU | 225 ms | 1.7 ms | 229.6 MB | 4.13 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 216 ms | 5.2 ms | 229.6 MB | 3.98 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 93.3 ms | 3.5 ms | 10.7 KB | 1.72 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 15.0 ms | 567 us | 705.7 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM GPU | 18.1 ms | 668 us | 704.8 KB | 1.21 | no usable GPU: CPU |
| Workers=4, Workload=OpacityLayers | ProGPU | 1.57 s | 49.2 ms | 9.3 MB | 105.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 1.62 s | 73.8 ms | 72.6 MB | 108.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 68.6 ms | 283 us | 24.6 KB | 4.58 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU | 71.1 ms | 4.1 ms | 22.5 KB | 4.74 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU Readback | 79.7 ms | 2.2 ms | 24.4 KB | 5.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | SDM new | 7.7 ms | 369 us | 507.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM GPU | 7.1 ms | 140 us | 507.1 KB | 0.92 | no usable GPU: CPU |
| Workers=4, Workload=WindowFrame | ProGPU | 106 ms | 1.4 ms | 1023.5 KB | 13.75 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 139 ms | 1.8 ms | 64.3 MB | 17.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | SkiaSharp | 23.4 ms | 202 us | 69.1 KB | 3.02 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU | 25.0 ms | 1.7 ms | 69.1 KB | 3.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU Readback | 30.0 ms | 2.8 ms | 69.4 KB | 3.87 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SDM new | 16.8 ms | 199 us | 506.8 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM GPU | 19.4 ms | 348 us | 508.2 KB | 1.15 | no usable GPU: CPU |
| Workers=4, Workload=WindowFrame4K | ProGPU | 249 ms | 1.4 ms | 1023.5 KB | 14.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 343 ms | 1.2 ms | 254.1 MB | 20.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 82.1 ms | 1.3 ms | 70.5 KB | 4.88 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU | 57.6 ms | 778 us | 69.4 KB | 3.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU Readback | 88.1 ms | 1.2 ms | 70.4 KB | 5.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 21.9 ms | 745 us | 276.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM GPU | 24.5 ms | 1.8 ms | 275.5 KB | 1.12 | no usable GPU: CPU |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 329 ms | 2.8 ms | 1023.8 KB | 15.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 421 ms | 5.8 ms | 254.1 MB | 19.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 106 ms | 4.6 ms | 70.5 KB | 4.83 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU | 82.3 ms | 3.1 ms | 70.4 KB | 3.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 110 ms | 2.0 ms | 72.3 KB | 5.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | SDM new | 18.9 ms | 271 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM GPU | 21.7 ms | 314 us | 2.5 MB | 1.15 | no usable GPU: CPU |
| Workers=8, Workload=DataGrid | ProGPU | 243 ms | 3.1 ms | 27.7 MB | 12.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | ProGPU Readback | 292 ms | 3.5 ms | 154.2 MB | 15.47 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | SkiaSharp | 37.3 ms | 595 us | 651.1 KB | 1.98 |  |
| Workers=8, Workload=DataGrid | SkiaSharp GPU | 62.4 ms | 1.5 ms | 651.9 KB | 3.30 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | SkiaSharp GPU Readback | 74.5 ms | 1.9 ms | 651.9 KB | 3.95 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | SDM new | 28.1 ms | 141 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | SDM GPU | 30.4 ms | 1.1 ms | 1.0 MB | 1.08 | no usable GPU: CPU |
| Workers=8, Workload=Effects | ProGPU | 398 ms | 10.5 ms | 122.0 MB | 14.15 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | ProGPU Readback | 451 ms | 2.2 ms | 248.6 MB | 16.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | SkiaSharp | 63.1 ms | 1.5 ms | 138.8 KB | 2.24 |  |
| Workers=8, Workload=Effects | SkiaSharp GPU | 88.2 ms | 6.8 ms | 138.6 KB | 3.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | SkiaSharp GPU Readback | 97.4 ms | 202 us | 138.6 KB | 3.46 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | SDM new | 28.8 ms | 655 us | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM GPU | 35.3 ms | 717 us | 1.4 MB | 1.23 | no usable GPU: CPU |
| Workers=8, Workload=OpacityLayers | ProGPU | 3.01 s | 220 ms | 18.6 MB | 104.56 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 3.16 s | 83.6 ms | 145.2 MB | 109.53 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 157 ms | 3.5 ms | 45.0 KB | 5.44 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU | 114 ms | 2.6 ms | 48.9 KB | 3.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU Readback | 156 ms | 9.0 ms | 48.9 KB | 5.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | SDM new | 14.9 ms | 412 us | 1014.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM GPU | 18.3 ms | 503 us | 1014.3 KB | 1.23 | no usable GPU: CPU |
| Workers=8, Workload=WindowFrame | ProGPU | 216 ms | 2.5 ms | 2.0 MB | 14.50 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 289 ms | 8.4 ms | 128.6 MB | 19.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | SkiaSharp | 60.8 ms | 3.8 ms | 139.0 KB | 4.08 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU | 49.2 ms | 631 us | 136.9 KB | 3.30 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU Readback | 62.5 ms | 2.8 ms | 136.9 KB | 4.20 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SDM new | 44.0 ms | 473 us | 1015.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM GPU | 49.5 ms | 1.2 ms | 1015.0 KB | 1.12 | no usable GPU: CPU |
| Workers=8, Workload=WindowFrame4K | ProGPU | 535 ms | 6.8 ms | 2.0 MB | 12.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 700 ms | 12.6 ms | 508.3 MB | 15.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 180 ms | 7.4 ms | 141.1 KB | 4.09 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU | 107 ms | 1.4 ms | 140.8 KB | 2.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU Readback | 187 ms | 11.8 ms | 140.8 KB | 4.24 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 55.5 ms | 646 us | 550.6 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM GPU | 59.4 ms | 4.3 ms | 550.6 KB | 1.07 | no usable GPU: CPU |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 661 ms | 6.4 ms | 2.0 MB | 11.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 838 ms | 8.2 ms | 508.3 MB | 15.11 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 206 ms | 11.1 ms | 141.1 KB | 3.70 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU | 124 ms | 10.7 ms | 140.8 KB | 2.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 215 ms | 7.6 ms | 140.8 KB | 3.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 129 | 263 | 416 | 2.03x | 3.22x | 315.3 KB | 315.3 KB | 1.00x |  |
| DataGrid | SDM GPU | 125 | 259 | 478 | 2.07x | 3.82x | 315.3 KB | 315.1 KB | 1.15x | no usable GPU: CPU |
| DataGrid | ProGPU | 22.9 | 24.6 | 30.9 | 1.08x | 1.35x | 3.5 MB | 3.5 MB | 0.07x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | ProGPU Readback | 18.2 | 23.5 | 25.7 | 1.29x | 1.41x | 19.3 MB | 19.3 MB | 0.06x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | SkiaSharp | 98.1 | 164 | 258 | 1.67x | 2.63x | 81.3 KB | 81.4 KB | 0.62x |  |
| DataGrid | SkiaSharp GPU | 89.7 | 111 | 125 | 1.24x | 1.39x | 81.3 KB | 81.5 KB | 0.30x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | SkiaSharp GPU Readback | 61.5 | 85.7 | 97.8 | 1.39x | 1.59x | 81.8 KB | 81.5 KB | 0.23x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | SDM new | 199 | 325 | 554 | 1.64x | 2.79x | 192 B | 83 B | 1.00x |  |
| DrawScene | SDM GPU | 207 | 379 | 590 | 1.83x | 2.85x | 217 B | 75 B | 1.06x | no usable GPU: CPU |
| DrawScene | ProGPU | 65.6 | 78.1 | 77.9 | 1.19x | 1.19x | 236.2 KB | 236.7 KB | 0.14x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | ProGPU Readback | 49.8 | 60.3 | 63.6 | 1.21x | 1.28x | 3.9 MB | 3.9 MB | 0.11x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | SkiaSharp | 38.2 | 77.9 | 151 | 2.04x | 3.95x | 9.0 KB | 8.5 KB | 0.27x |  |
| DrawScene | SkiaSharp GPU | 75.7 | 76.7 | 93.2 | 1.01x | 1.23x | 8.7 KB | 8.5 KB | 0.17x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | SkiaSharp GPU Readback | 64.5 | 71.1 | 95.5 | 1.10x | 1.48x | 8.7 KB | 8.5 KB | 0.17x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | SDM new | 103 | 158 | 237 | 1.54x | 2.31x | 142.5 KB | 134.5 KB | 1.00x |  |
| Effects | SDM GPU | 108 | 160 | 242 | 1.48x | 2.24x | 142.4 KB | 134.9 KB | 1.02x | no usable GPU: CPU |
| Effects | ProGPU | 12.4 | 17.5 | 18.4 | 1.41x | 1.48x | 15.3 MB | 15.3 MB | 0.08x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | ProGPU Readback | 9.3 | 14.9 | 16.8 | 1.60x | 1.80x | 31.1 MB | 31.1 MB | 0.07x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | SkiaSharp | 42.6 | 70.9 | 138 | 1.66x | 3.25x | 17.8 KB | 17.3 KB | 0.58x |  |
| Effects | SkiaSharp GPU | 65.4 | 81.7 | 103 | 1.25x | 1.58x | 17.4 KB | 17.3 KB | 0.43x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | SkiaSharp GPU Readback | 45.9 | 62.1 | 88.4 | 1.35x | 1.92x | 17.7 KB | 17.3 KB | 0.37x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | SDM new | 25.4 | 47.3 | 73.6 | 1.86x | 2.90x | 372.4 KB | 371.2 KB | 1.00x |  |
| LoadResizeSave | SDM GPU | 24.5 | 47.6 | 71.3 | 1.94x | 2.91x | 372.4 KB | 371.2 KB | 0.97x | no usable GPU: CPU |
| LoadResizeSave | ProGPU | 6.4 | 12.0 | 17.8 | 1.89x | 2.80x | 57.4 MB | 57.4 MB | 0.24x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | ProGPU Readback | 6.6 | 12.6 | 18.5 | 1.92x | 2.82x | 57.4 MB | 57.4 MB | 0.25x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | SkiaSharp | 15.8 | 31.1 | 42.9 | 1.96x | 2.71x | 4.3 KB | 2.7 KB | 0.58x |  |
| OpacityLayers | SDM new | 82.1 | 142 | 267 | 1.73x | 3.25x | 176.6 KB | 176.4 KB | 1.00x |  |
| OpacityLayers | SDM GPU | 82.5 | 153 | 222 | 1.85x | 2.69x | 176.6 KB | 176.2 KB | 0.83x | no usable GPU: CPU |
| OpacityLayers | ProGPU | 2.0 | 2.4 | 2.5 | 1.19x | 1.29x | 2.3 MB | 2.3 MB | 0.01x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | ProGPU Readback | 1.8 | 2.6 | 2.5 | 1.40x | 1.34x | 18.2 MB | 18.1 MB | 0.01x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | SkiaSharp | 13.7 | 29.6 | 58.3 | 2.16x | 4.25x | 7.7 KB | 6.2 KB | 0.22x |  |
| OpacityLayers | SkiaSharp GPU | 42.3 | 44.8 | 56.3 | 1.06x | 1.33x | 6.3 KB | 5.6 KB | 0.21x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | SkiaSharp GPU Readback | 30.8 | 39.6 | 50.2 | 1.29x | 1.63x | 6.6 KB | 6.1 KB | 0.19x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | SDM new | 183 | 308 | 517 | 1.68x | 2.82x | 126.9 KB | 126.8 KB | 1.00x |  |
| WindowFrame | SDM GPU | 182 | 337 | 562 | 1.85x | 3.09x | 126.9 KB | 126.8 KB | 1.09x | no usable GPU: CPU |
| WindowFrame | ProGPU | 29.9 | 35.4 | 37.6 | 1.19x | 1.26x | 255.8 KB | 255.9 KB | 0.07x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | ProGPU Readback | 20.4 | 28.4 | 28.8 | 1.39x | 1.41x | 16.1 MB | 16.1 MB | 0.06x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | SkiaSharp | 47.6 | 89.0 | 171 | 1.87x | 3.60x | 17.7 KB | 17.3 KB | 0.33x |  |
| WindowFrame | SkiaSharp GPU | 121 | 138 | 160 | 1.14x | 1.32x | 17.3 KB | 17.3 KB | 0.31x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | SkiaSharp GPU Readback | 73.7 | 97.9 | 134 | 1.33x | 1.81x | 17.5 KB | 17.4 KB | 0.26x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | SDM new | 72.8 | 133 | 238 | 1.82x | 3.26x | 127.3 KB | 126.7 KB | 1.00x |  |
| WindowFrame4K | SDM GPU | 71.8 | 110 | 206 | 1.53x | 2.88x | 127.2 KB | 127.1 KB | 0.87x | no usable GPU: CPU |
| WindowFrame4K | ProGPU | 14.5 | 15.7 | 16.1 | 1.09x | 1.11x | 257.8 KB | 255.9 KB | 0.07x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | ProGPU Readback | 8.3 | 10.7 | 11.7 | 1.29x | 1.41x | 63.5 MB | 63.5 MB | 0.05x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | SkiaSharp | 13.0 | 25.6 | 48.7 | 1.97x | 3.75x | 19.2 KB | 17.6 KB | 0.21x |  |
| WindowFrame4K | SkiaSharp GPU | 51.8 | 56.5 | 69.4 | 1.09x | 1.34x | 17.7 KB | 17.4 KB | 0.29x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | SkiaSharp GPU Readback | 24.3 | 35.4 | 45.4 | 1.46x | 1.87x | 18.1 KB | 17.6 KB | 0.19x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | SDM new | 69.8 | 123 | 183 | 1.76x | 2.62x | 69.4 KB | 69.0 KB | 1.00x |  |
| WindowFrameZoom2 | SDM GPU | 61.9 | 105 | 163 | 1.70x | 2.64x | 70.1 KB | 68.9 KB | 0.89x | no usable GPU: CPU |
| WindowFrameZoom2 | ProGPU | 9.6 | 11.9 | 12.2 | 1.24x | 1.26x | 257.9 KB | 256.0 KB | 0.07x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | ProGPU Readback | 6.5 | 8.2 | 9.5 | 1.27x | 1.47x | 63.5 MB | 63.5 MB | 0.05x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | SkiaSharp | 11.4 | 22.5 | 37.9 | 1.97x | 3.32x | 19.2 KB | 17.6 KB | 0.21x |  |
| WindowFrameZoom2 | SkiaSharp GPU | 41.4 | 44.7 | 48.6 | 1.08x | 1.17x | 17.8 KB | 17.6 KB | 0.27x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 21.8 | 30.1 | 36.4 | 1.38x | 1.67x | 18.1 KB | 18.1 KB | 0.20x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 183 | 308 | 517 | 537 | 469 | 84% | 71% | 37% | 16% |
| WindowFrame | SDM GPU | 182 | 337 | 562 | 438 | 428 | 93% | 77% | 30% | 15% |
| WindowFrame | ProGPU | 29.9 | 35.4 | 37.6 | 37.0 | 34.2 | 59% | 31% | 15% | 7% |
| WindowFrame | ProGPU Readback | 20.4 | 28.4 | 28.8 | 27.7 | 25.1 | 70% | 35% | 17% | 8% |
| WindowFrame | SkiaSharp | 47.6 | 89.0 | 171 | 132 | 152 | 94% | 90% | 35% | 20% |
| WindowFrame | SkiaSharp GPU | 121 | 138 | 160 | 163 | 177 | 57% | 33% | 17% | 9% |
| WindowFrame | SkiaSharp GPU Readback | 73.7 | 97.9 | 134 | 128 | 120 | 66% | 45% | 22% | 10% |
| WindowFrame4K | SDM new | 72.8 | 133 | 238 | 182 | 172 | 91% | 82% | 31% | 15% |
| WindowFrame4K | SDM GPU | 71.8 | 110 | 206 | 162 | 159 | 77% | 72% | 28% | 14% |
| WindowFrame4K | ProGPU | 14.5 | 15.7 | 16.1 | 14.9 | 13.4 | 54% | 28% | 13% | 6% |
| WindowFrame4K | ProGPU Readback | 8.3 | 10.7 | 11.7 | 11.4 | 10.1 | 65% | 35% | 17% | 8% |
| WindowFrame4K | SkiaSharp | 13.0 | 25.6 | 48.7 | 44.4 | 43.9 | 99% | 94% | 43% | 21% |
| WindowFrame4K | SkiaSharp GPU | 51.8 | 56.5 | 69.4 | 74.8 | 86.6 | 55% | 34% | 18% | 10% |
| WindowFrame4K | SkiaSharp GPU Readback | 24.3 | 35.4 | 45.4 | 42.8 | 49.8 | 73% | 47% | 22% | 13% |
| WindowFrameZoom2 | SDM new | 69.8 | 123 | 183 | 144 | 150 | 88% | 66% | 26% | 13% |
| WindowFrameZoom2 | SDM GPU | 61.9 | 105 | 163 | 135 | 147 | 85% | 66% | 27% | 15% |
| WindowFrameZoom2 | ProGPU | 9.6 | 11.9 | 12.2 | 12.1 | 10.1 | 62% | 32% | 16% | 7% |
| WindowFrameZoom2 | ProGPU Readback | 6.5 | 8.2 | 9.5 | 9.5 | 7.9 | 63% | 37% | 18% | 8% |
| WindowFrameZoom2 | SkiaSharp | 11.4 | 22.5 | 37.9 | 38.9 | 39.5 | 98% | 83% | 43% | 22% |
| WindowFrameZoom2 | SkiaSharp GPU | 41.4 | 44.7 | 48.6 | 64.8 | 50.4 | 54% | 29% | 20% | 8% |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 21.8 | 30.1 | 36.4 | 37.2 | 44.7 | 69% | 42% | 21% | 13% |
| DataGrid | SDM new | 129 | 263 | 416 | 424 | 399 | 102% | 81% | 41% | 19% |
| DataGrid | SDM GPU | 125 | 259 | 478 | 369 | 372 | 104% | 96% | 37% | 19% |
| DataGrid | ProGPU | 22.9 | 24.6 | 30.9 | 32.9 | 33.0 | 54% | 34% | 18% | 9% |
| DataGrid | ProGPU Readback | 18.2 | 23.5 | 25.7 | 27.4 | 27.0 | 65% | 35% | 19% | 9% |
| DataGrid | SkiaSharp | 98.1 | 164 | 258 | 214 | 219 | 84% | 66% | 27% | 14% |
| DataGrid | SkiaSharp GPU | 89.7 | 111 | 125 | 128 | 134 | 62% | 35% | 18% | 9% |
| DataGrid | SkiaSharp GPU Readback | 61.5 | 85.7 | 97.8 | 107 | 117 | 70% | 40% | 22% | 12% |
| OpacityLayers | SDM new | 82.1 | 142 | 267 | 278 | 228 | 86% | 81% | 42% | 17% |
| OpacityLayers | SDM GPU | 82.5 | 153 | 222 | 226 | 239 | 93% | 67% | 34% | 18% |
| OpacityLayers | ProGPU | 2.0 | 2.4 | 2.5 | 2.7 | 2.2 | 60% | 32% | 17% | 7% |
| OpacityLayers | ProGPU Readback | 1.8 | 2.6 | 2.5 | 2.5 | 2.4 | 70% | 34% | 17% | 8% |
| OpacityLayers | SkiaSharp | 13.7 | 29.6 | 58.3 | 51.0 | 54.1 | 108% | 106% | 46% | 25% |
| OpacityLayers | SkiaSharp GPU | 42.3 | 44.8 | 56.3 | 70.0 | 66.6 | 53% | 33% | 21% | 10% |
| OpacityLayers | SkiaSharp GPU Readback | 30.8 | 39.6 | 50.2 | 51.2 | 57.1 | 64% | 41% | 21% | 12% |
| Effects | SDM new | 103 | 158 | 237 | 284 | 268 | 77% | 58% | 35% | 16% |
| Effects | SDM GPU | 108 | 160 | 242 | 263 | 258 | 74% | 56% | 30% | 15% |
| Effects | ProGPU | 12.4 | 17.5 | 18.4 | 20.1 | 19.2 | 70% | 37% | 20% | 10% |
| Effects | ProGPU Readback | 9.3 | 14.9 | 16.8 | 17.7 | 16.4 | 80% | 45% | 24% | 11% |
| Effects | SkiaSharp | 42.6 | 70.9 | 138 | 127 | 128 | 83% | 81% | 37% | 19% |
| Effects | SkiaSharp GPU | 65.4 | 81.7 | 103 | 90.7 | 104 | 62% | 39% | 17% | 10% |
| Effects | SkiaSharp GPU Readback | 45.9 | 62.1 | 88.4 | 82.1 | 87.5 | 68% | 48% | 22% | 12% |
| DrawScene | SDM new | 199 | 325 | 554 |  |  | 82% | 70% |  |  |
| DrawScene | SDM GPU | 207 | 379 | 590 |  |  | 92% | 71% |  |  |
| DrawScene | ProGPU | 65.6 | 78.1 | 77.9 |  |  | 60% | 30% |  |  |
| DrawScene | ProGPU Readback | 49.8 | 60.3 | 63.6 |  |  | 61% | 32% |  |  |
| DrawScene | SkiaSharp | 38.2 | 77.9 | 151 |  |  | 102% | 99% |  |  |
| DrawScene | SkiaSharp GPU | 75.7 | 76.7 | 93.2 |  |  | 51% | 31% |  |  |
| DrawScene | SkiaSharp GPU Readback | 64.5 | 71.1 | 95.5 |  |  | 55% | 37% |  |  |
| LoadResizeSave | SDM new | 25.4 | 47.3 | 73.6 |  |  | 93% | 72% |  |  |
| LoadResizeSave | SDM GPU | 24.5 | 47.6 | 71.3 |  |  | 97% | 73% |  |  |
| LoadResizeSave | ProGPU | 6.4 | 12.0 | 17.8 |  |  | 94% | 70% |  |  |
| LoadResizeSave | ProGPU Readback | 6.6 | 12.6 | 18.5 |  |  | 96% | 71% |  |  |
| LoadResizeSave | SkiaSharp | 15.8 | 31.1 | 42.9 |  |  | 98% | 68% |  |  |
