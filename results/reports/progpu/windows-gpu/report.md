# SDM, GDI+, ProGPU and SkiaSharp on Windows x64 with a GPU

Mean time per operation; in brackets the ratio to the baseline, SDM new on the CPU (below 1 = faster than SDM). `SDM GPU`
is the same SDM with its GPU package in `Auto` mode, which uses the GPU only where it expects to be faster. `ProGPU` and
`SkiaSharp GPU` are draw-only: the frame is finished on the GPU and stays there. Their `Readback` columns also copy the
pixels into memory, where those of SDM, GDI+ and SkiaSharp on the CPU already are.
[bench/README.md](../../../../bench/README.md), "ProGPU", explains them. This file is the overview of the run, without the
detail tables.

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.12+1478c227a4059561df672c3634dbb174de44a93c; Ready: AMD Radeon Pro WX 2100 (Direct3D 12). Faster here than the CPU: bicubic rotation from 3.63 megapixels.
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: AMD Radeon Pro WX 2100 (D3D12)
skia:     SkiaSharp 4.154.0.0, Ganesh; GPU: AMD Radeon Pro WX 2100 (Direct3D 12)
machine:  Intel(R) Core(TM) i7-8700K CPU @ 3.70GHz, 12 logical cores, Microsoft Windows 11 Pro 10.0.26300
gpus:     AMD Radeon Pro WX 2100, driver 30.0.21002.46; Intel(R) UHD Graphics 630, driver 31.0.101.2141
runtime:  Microsoft.NETCore.App 11.0.0 (every engine)
commit:   4b6b4cfebc9026a3b86d39ce7ee0832959c779bf
run:      tools/run-progpu.ps1 -Backend automatic -SkipCheck, 2026-12-26 06:29, one suite at a time while other programs were idle
```

- **SDM GPU did everything on the CPU,** so both SDM columns are the same code. With SDM 4.2.1-beta.11 the package chose
  this GPU for Blur-4K (77 ms), Rotate-1080p (9.9 ms) and Rotate-4K (38 ms); since 4.2.1-beta.12 the CPU does them in 16,
  7.1 and 29 ms.
- **ProGPU failed** in FillPolygon all-states (both variants) and mississippi (draw-only): no result.
- Throughput is from its second try: another program disturbed the first.
- An empty cell: not measured, or the engine has no such operation.

## Overview

| Suite | Case | SDM new | SDM GPU | GDI+ | ProGPU | ProGPU Readback | SkiaSharp | SkiaSharp GPU | SkiaSharp GPU Readback |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 508 ms | 512 ms (1.01x) | 1.61 s (3.16x) | 2.42 s (4.76x) |  | 1.01 s (1.99x) |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 10.4 ms |  | 10.5 ms (1.01x) | 58.4 ms (5.60x) |  | 25.6 ms (2.46x) |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 7.3 ms |  | 8.7 ms (1.20x) | 28.1 ms (3.88x) |  | 18.1 ms (2.49x) |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 8.1 ms |  | 8.6 ms (1.07x) | 31.8 ms (3.92x) |  | 20.5 ms (2.52x) |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 13.0 ms |  | 25.8 ms (1.98x) | 81.5 ms (6.25x) |  | 37.8 ms (2.90x) |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 7.8 ms |  | 22.2 ms (2.84x) | 32.5 ms (4.16x) |  | 20.1 ms (2.57x) |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.3 ms |  | 22.6 ms (2.44x) | 37.8 ms (4.08x) |  | 24.0 ms (2.59x) |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 72.2 ms |  | 145 ms (2.01x) | 448 ms (6.21x) |  | 187 ms (2.59x) |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 46.3 ms |  | 131 ms (2.83x) | 192 ms (4.13x) |  | 118 ms (2.54x) |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 54.4 ms |  | 136 ms (2.50x) | 228 ms (4.19x) |  | 142 ms (2.61x) |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 133 ms |  | 157 ms (1.18x) | 760 ms (5.73x) |  | 352 ms (2.65x) |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 87.4 ms |  | 134 ms (1.53x) | 366 ms (4.19x) |  | 224 ms (2.56x) |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 105 ms |  | 141 ms (1.34x) | 432 ms (4.10x) |  | 276 ms (2.62x) |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 16.4 ms |  | 16.3 ms (0.99x) | 96.7 ms (5.89x) |  | 44.4 ms (2.70x) |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.8 ms |  | 14.3 ms (1.32x) | 46.7 ms (4.31x) |  | 29.0 ms (2.67x) |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 14.6 ms |  | 14.8 ms (1.01x) | 52.4 ms (3.58x) |  | 33.2 ms (2.27x) |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms |  | 3.1 ms (1.12x) | 14.7 ms (5.41x) |  | 6.5 ms (2.37x) |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.6 ms |  | 2.5 ms (1.58x) | 6.1 ms (3.82x) |  | 3.7 ms (2.32x) |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms |  | 2.6 ms (1.36x) | 7.2 ms (3.74x) |  | 4.4 ms (2.29x) |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 11.6 ms |  | 20.2 ms (1.74x) | 66.2 ms (5.72x) |  | 29.0 ms (2.50x) |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.8 ms |  | 18.7 ms (2.73x) | 30.1 ms (4.40x) |  | 18.2 ms (2.65x) |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.9 ms |  | 18.7 ms (2.37x) | 32.7 ms (4.14x) |  | 20.2 ms (2.56x) |  |  |
| JpegDecode | - | 164 ms |  | 177 ms (1.07x) | 942 ms (5.73x) |  | 279 ms (1.70x) |  |  |
| FillPolygon | Case=all-states | 20.0 ms |  | 24.3 ms (1.21x) | failed | failed | 26.0 ms (1.30x) | 1.7 ms (0.09x) | 109 ms (5.45x) |
| FillPolygon | Case=mississippi | 356 us |  | 581 us (1.63x) | failed | 12.2 ms (34.16x) | 388 us (1.09x) | 974 us (2.73x) | 4.4 ms (12.26x) |
| FillPolygon | Case=utah | 317 us |  | 637 us (2.01x) | 1.9 ms (5.98x) | 9.9 ms (31.25x) | 288 us (0.91x) | 993 us (3.13x) | 3.2 ms (10.22x) |
| DrawText | Case=Decorated | 395 us |  | 1.9 ms (4.90x) | 1.9 ms (4.73x) | 6.9 ms (17.58x) | 747 us (1.89x) | 697 us (1.77x) | 3.0 ms (7.50x) |
| DrawText | Case=Outlined | 16.1 ms |  | 37.4 ms (2.32x) | 26.7 ms (1.65x) | 31.0 ms (1.92x) | 17.6 ms (1.09x) | 16.4 ms (1.02x) | 19.1 ms (1.18x) |
| DrawText | Case=Plain | 347 us |  | 1.7 ms (4.90x) | 1.7 ms (4.82x) | 6.2 ms (18.02x) | 565 us (1.63x) | 1.1 ms (3.05x) | 2.9 ms (8.37x) |
| DrawText | Case=RepeatedGlyphs | 354 us |  | 1.2 ms (3.44x) | 1.5 ms (4.20x) | 6.3 ms (17.90x) | 727 us (2.05x) | 937 us (2.65x) | 3.0 ms (8.35x) |
| DrawShapes | Case=DrawBeziers | 6.7 ms |  | 8.2 ms (1.21x) | 1.6 ms (0.24x) | 6.2 ms (0.92x) | 8.7 ms (1.30x) | 13.4 ms (1.98x) | 15.4 ms (2.29x) |
| DrawShapes | Case=DrawPolygon | 1.1 ms |  | 1.4 ms (1.27x) | 1.5 ms (1.35x) | 6.6 ms (5.83x) | 1.8 ms (1.58x) | 2.6 ms (2.34x) | 4.3 ms (3.80x) |
| DrawShapes | Case=EllipseStressTest | 13.0 ms |  | 16.8 ms (1.29x) | 4.5 ms (0.35x) | 10.0 ms (0.77x) | 19.7 ms (1.51x) | 1.5 ms (0.11x) | 2.9 ms (0.22x) |
| DrawShapes | Case=FillPathGradientBrush | 2.8 ms |  | 2.6 ms (0.95x) | 1.1 ms (0.38x) | 6.6 ms (2.39x) | 2.2 ms (0.78x) | 1.1 ms (0.41x) | 2.9 ms (1.06x) |
| DrawShapes | Case=FillRectangle | 632 us |  | 7.1 ms (11.28x) | 3.2 ms (5.01x) | 9.2 ms (14.50x) | 977 us (1.55x) | 2.3 ms (3.71x) | 3.6 ms (5.62x) |
| DrawShapes | Case=FillWithPattern | 247 us |  | 808 us (3.27x) | 1.3 ms (5.24x) | 6.7 ms (27.07x) | 2.6 ms (10.33x) | 1.1 ms (4.33x) | 3.0 ms (12.06x) |
| MapRender | - | 19.3 ms |  | 28.5 ms (1.48x) | 19.0 ms (0.98x) | 38.9 ms (2.02x) | 38.7 ms (2.00x) | 10.6 ms (0.55x) | 24.5 ms (1.27x) |
| UiFrame | Case=AnimationTick | 4.9 ms | 5.0 ms (1.02x) | 9.7 ms (1.96x) | 17.5 ms (3.55x) | 35.8 ms (7.26x) | 5.4 ms (1.10x) | 1.9 ms (0.39x) | 7.8 ms (1.59x) |
| UiFrame | Case=DataGrid | 7.2 ms | 7.2 ms (1.00x) | 11.5 ms (1.59x) | 12.4 ms (1.72x) | 32.3 ms (4.48x) | 3.7 ms (0.51x) | 3.3 ms (0.46x) | 10.2 ms (1.41x) |
| UiFrame | Case=DirtyRegion | 269 us | 264 us (0.98x) | 455 us (1.69x) | 1.4 ms (5.16x) | 23.4 ms (87.02x) | 202 us (0.75x) | 398 us (1.48x) | 7.3 ms (27.17x) |
| UiFrame | Case=Effects | 6.8 ms | 6.8 ms (1.00x) | 55.3 ms (8.11x) | 101 ms (14.86x) | 123 ms (17.99x) | 9.4 ms (1.39x) | 2.4 ms (0.35x) | 8.8 ms (1.29x) |
| UiFrame | Case=OpacityLayers | 10.6 ms | 10.7 ms (1.02x) | 39.6 ms (3.75x) | 134 ms (12.68x) | 146 ms (13.77x) | 15.7 ms (1.48x) | 2.5 ms (0.24x) | 8.5 ms (0.80x) |
| UiFrame | Case=WindowFrame-1080p | 4.5 ms | 4.5 ms (1.01x) | 9.7 ms (2.15x) | 3.7 ms (0.82x) | 28.8 ms (6.37x) | 5.3 ms (1.17x) | 2.8 ms (0.63x) | 7.7 ms (1.69x) |
| UiFrame | Case=WindowFrame-4K | 10.6 ms | 10.9 ms (1.02x) | 29.0 ms (2.74x) | 6.0 ms (0.56x) | 73.0 ms (6.88x) | 19.0 ms (1.80x) | 3.0 ms (0.28x) | 26.5 ms (2.50x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.3 ms | 5.3 ms (0.99x) | 14.6 ms (2.75x) | 4.2 ms (0.79x) | 36.6 ms (6.86x) | 9.1 ms (1.71x) | 2.9 ms (0.54x) | 12.1 ms (2.27x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.1 ms | 7.4 ms (1.04x) | 20.3 ms (2.85x) | 5.2 ms (0.74x) | 46.5 ms (6.53x) | 12.9 ms (1.80x) | 3.0 ms (0.42x) | 15.4 ms (2.17x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 11.8 ms | 11.6 ms (0.98x) | 33.4 ms (2.84x) | 7.4 ms (0.63x) | 64.2 ms (5.46x) | 20.6 ms (1.75x) | 2.9 ms (0.24x) | 26.4 ms (2.24x) |
| Processing | Case=Crop | 134 us | 127 us (0.95x) | 9.7 ms (72.11x) | 16.1 ms (120.53x) | 20.1 ms (150.40x) | 822 us (6.14x) | 264 us (1.97x) | 3.3 ms (24.69x) |
| Processing | Case=Resize | 2.6 ms | 2.5 ms (0.97x) | 17.8 ms (6.95x) | 3.1 ms (1.23x) | 5.9 ms (2.31x) | 5.4 ms (2.10x) | 842 us (0.33x) | 980 us (0.38x) |
| Processing | Case=Rotate | 9.8 ms | 9.7 ms (0.98x) | 46.7 ms (4.75x) | 21.8 ms (2.21x) | 58.9 ms (5.99x) | 37.2 ms (3.78x) | 1.1 ms (0.11x) | 19.8 ms (2.02x) |
| Processing | Case=Skew | 7.6 ms | 7.6 ms (0.99x) | 42.8 ms (5.62x) | 19.3 ms (2.53x) | 50.8 ms (6.68x) | 30.9 ms (4.06x) | 1.1 ms (0.15x) | 14.9 ms (1.96x) |
| LargeImages | Case=Blur-1080p | 3.8 ms | 3.6 ms (0.96x) |  |  |  | 3.7 ms (0.99x) | 1.5 ms (0.40x) | 7.4 ms (1.97x) |
| LargeImages | Case=Blur-4K | 16.0 ms | 14.2 ms (0.89x) |  |  |  | 16.4 ms (1.02x) | 3.3 ms (0.21x) | 25.4 ms (1.58x) |
| LargeImages | Case=Enlarge-1080p | 5.6 ms | 5.6 ms (1.00x) | 17.5 ms (3.14x) | 5.7 ms (1.02x) | 30.3 ms (5.45x) | 53.1 ms (9.54x) | 1.9 ms (0.35x) | 7.3 ms (1.31x) |
| LargeImages | Case=Enlarge-4K | 24.9 ms | 26.4 ms (1.06x) | 69.9 ms (2.81x) | 20.7 ms (0.83x) | 79.6 ms (3.20x) | 213 ms (8.57x) | 5.7 ms (0.23x) | 23.5 ms (0.94x) |
| LargeImages | Case=Rotate-1080p | 7.1 ms | 7.4 ms (1.05x) | 95.6 ms (13.52x) | 5.5 ms (0.78x) | 33.0 ms (4.66x) | 54.4 ms (7.69x) | 1.9 ms (0.26x) | 7.2 ms (1.01x) |
| LargeImages | Case=Rotate-4K | 28.6 ms | 28.9 ms (1.01x) | 377 ms (13.16x) | 20.1 ms (0.70x) | 94.1 ms (3.29x) | 211 ms (7.37x) | 5.7 ms (0.20x) | 23.3 ms (0.81x) |
| LargeImages | Case=Shadow-1080p | 7.8 ms | 7.8 ms (1.01x) |  |  |  | 26.0 ms (3.34x) | 1.4 ms (0.18x) | 6.9 ms (0.89x) |
| LargeImages | Case=Shadow-4K | 32.3 ms | 33.5 ms (1.04x) |  |  |  | 128 ms (3.95x) | 3.2 ms (0.10x) | 25.1 ms (0.78x) |
| Throughput | Workers=1, Workload=DataGrid | 7.7 ms | 7.6 ms (0.99x) | 11.9 ms (1.55x) | 20.2 ms (2.64x) | 32.5 ms (4.23x) | 3.9 ms (0.50x) | 3.8 ms (0.50x) | 10.7 ms (1.40x) |
| Throughput | Workers=1, Workload=DrawScene | 5.2 ms | 5.1 ms (0.99x) | 8.5 ms (1.64x) | 2.2 ms (0.43x) | 7.8 ms (1.50x) | 7.7 ms (1.48x) | 3.9 ms (0.76x) | 5.7 ms (1.10x) |
| Throughput | Workers=1, Workload=Effects | 7.5 ms | 6.9 ms (0.93x) | 57.2 ms (7.67x) | 104 ms (13.99x) | 119 ms (16.03x) | 9.8 ms (1.32x) | 3.5 ms (0.47x) | 9.6 ms (1.28x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 35.9 ms | 35.8 ms (1.00x) | 71.9 ms (2.00x) | 158 ms (4.39x) | 160 ms (4.46x) | 64.1 ms (1.78x) |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 10.8 ms | 11.3 ms (1.05x) | 39.7 ms (3.68x) | 121 ms (11.17x) | 141 ms (13.05x) | 16.7 ms (1.54x) | 3.6 ms (0.33x) | 9.6 ms (0.88x) |
| Throughput | Workers=1, Workload=WindowFrame | 5.2 ms | 5.0 ms (0.95x) | 9.9 ms (1.89x) | 4.0 ms (0.76x) | 27.9 ms (5.36x) | 5.7 ms (1.09x) | 3.0 ms (0.57x) | 8.9 ms (1.70x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 11.1 ms | 11.0 ms (0.99x) | 28.8 ms (2.58x) | 6.0 ms (0.54x) | 69.6 ms (6.25x) | 19.4 ms (1.75x) | 3.1 ms (0.28x) | 26.5 ms (2.38x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 11.8 ms | 12.0 ms (1.02x) | 34.5 ms (2.92x) | 7.5 ms (0.63x) | 60.6 ms (5.13x) | 21.7 ms (1.83x) | 3.2 ms (0.27x) | 27.0 ms (2.29x) |
| Throughput | Workers=16, Workload=DataGrid | 42.5 ms | 38.5 ms (0.91x) | 238 ms (5.59x) | 76.1 ms (1.79x) | 131 ms (3.09x) | 216 ms (5.08x) | 272 ms (6.40x) | 307 ms (7.23x) |
| Throughput | Workers=16, Workload=Effects | 41.9 ms | 41.9 ms (1.00x) | 281 ms (6.70x) | 514 ms (12.25x) | 535 ms (12.77x) | 88.6 ms (2.11x) | 80.0 ms (1.91x) | 112 ms (2.68x) |
| Throughput | Workers=16, Workload=OpacityLayers | 62.0 ms | 62.3 ms (1.01x) | 565 ms (9.11x) | 1.75 s (28.22x) | 1.94 s (31.28x) | 68.8 ms (1.11x) | 41.6 ms (0.67x) | 77.4 ms (1.25x) |
| Throughput | Workers=16, Workload=WindowFrame | 34.4 ms | 35.2 ms (1.02x) | 190 ms (5.52x) | 40.5 ms (1.18x) | 95.6 ms (2.78x) | 71.7 ms (2.08x) | 75.6 ms (2.20x) | 109 ms (3.17x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 111 ms | 111 ms (1.00x) | 504 ms (4.56x) | 82.8 ms (0.75x) | 307 ms (2.78x) | 135 ms (1.22x) | 94.9 ms (0.86x) | 253 ms (2.28x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 126 ms | 126 ms (1.00x) | 594 ms (4.72x) | 101 ms (0.80x) | 291 ms (2.31x) | 153 ms (1.22x) | 108 ms (0.86x) | 265 ms (2.11x) |
| Throughput | Workers=2, Workload=DataGrid | 9.1 ms | 8.6 ms (0.95x) | 28.3 ms (3.12x) | 17.0 ms (1.87x) | 42.8 ms (4.73x) | 6.8 ms (0.75x) | 14.5 ms (1.60x) | 26.1 ms (2.88x) |
| Throughput | Workers=2, Workload=DrawScene | 5.2 ms | 5.2 ms (0.99x) | 18.4 ms (3.53x) | 4.2 ms (0.81x) | 10.2 ms (1.96x) | 7.7 ms (1.48x) | 4.5 ms (0.86x) | 6.8 ms (1.30x) |
| Throughput | Workers=2, Workload=Effects | 9.2 ms | 9.2 ms (1.00x) | 67.7 ms (7.34x) | 119 ms (12.91x) | 148 ms (16.00x) | 11.7 ms (1.27x) | 5.6 ms (0.61x) | 12.4 ms (1.35x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 37.4 ms | 37.6 ms (1.01x) | 114 ms (3.05x) | 175 ms (4.68x) | 179 ms (4.78x) | 66.4 ms (1.78x) |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 12.8 ms | 12.8 ms (1.00x) | 71.9 ms (5.60x) | 196 ms (15.30x) | 262 ms (20.44x) | 18.0 ms (1.40x) | 4.6 ms (0.36x) | 11.6 ms (0.90x) |
| Throughput | Workers=2, Workload=WindowFrame | 6.0 ms | 5.9 ms (0.99x) | 22.8 ms (3.80x) | 5.2 ms (0.86x) | 32.3 ms (5.39x) | 6.5 ms (1.09x) | 3.9 ms (0.66x) | 12.6 ms (2.09x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 15.5 ms | 15.4 ms (1.00x) | 62.0 ms (4.01x) | 11.3 ms (0.73x) | 77.1 ms (4.98x) | 23.5 ms (1.52x) | 4.3 ms (0.28x) | 30.8 ms (1.99x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 17.2 ms | 16.8 ms (0.98x) | 72.7 ms (4.23x) | 14.3 ms (0.83x) | 77.5 ms (4.51x) | 26.6 ms (1.55x) | 4.8 ms (0.28x) | 31.2 ms (1.82x) |
| Throughput | Workers=4, Workload=DataGrid | 12.0 ms | 12.0 ms (1.00x) | 59.6 ms (4.97x) | 24.9 ms (2.08x) | 50.0 ms (4.18x) | 50.6 ms (4.23x) | 63.5 ms (5.30x) | 72.1 ms (6.02x) |
| Throughput | Workers=4, Workload=DrawScene | 5.4 ms | 5.6 ms (1.02x) | 38.2 ms (7.01x) | 7.7 ms (1.41x) | 13.4 ms (2.46x) | 8.5 ms (1.55x) | 5.3 ms (0.98x) | 7.3 ms (1.34x) |
| Throughput | Workers=4, Workload=Effects | 13.4 ms | 13.2 ms (0.99x) | 87.5 ms (6.53x) | 162 ms (12.06x) | 189 ms (14.14x) | 21.4 ms (1.60x) | 23.3 ms (1.74x) | 33.7 ms (2.52x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 40.1 ms | 38.9 ms (0.97x) | 195 ms (4.88x) | 218 ms (5.43x) | 218 ms (5.45x) | 70.2 ms (1.75x) |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 17.2 ms | 17.3 ms (1.00x) | 141 ms (8.17x) | 446 ms (25.92x) | 473 ms (27.49x) | 21.8 ms (1.27x) | 10.6 ms (0.61x) | 21.3 ms (1.24x) |
| Throughput | Workers=4, Workload=WindowFrame | 9.5 ms | 9.5 ms (1.01x) | 46.9 ms (4.96x) | 11.1 ms (1.17x) | 36.5 ms (3.85x) | 15.2 ms (1.60x) | 19.7 ms (2.08x) | 32.8 ms (3.47x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 28.5 ms | 28.3 ms (1.00x) | 128 ms (4.50x) | 21.0 ms (0.74x) | 104 ms (3.65x) | 38.8 ms (1.36x) | 26.5 ms (0.93x) | 60.9 ms (2.14x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 31.3 ms | 31.0 ms (0.99x) | 147 ms (4.70x) | 27.8 ms (0.89x) | 107 ms (3.42x) | 40.3 ms (1.29x) | 27.5 ms (0.88x) | 60.0 ms (1.92x) |
| Throughput | Workers=8, Workload=DataGrid | 25.7 ms | 21.4 ms (0.83x) | 117 ms (4.55x) | 44.7 ms (1.74x) | 69.8 ms (2.72x) | 107 ms (4.17x) | 138 ms (5.38x) | 154 ms (5.99x) |
| Throughput | Workers=8, Workload=Effects | 22.6 ms | 22.6 ms (1.00x) | 144 ms (6.37x) | 289 ms (12.76x) | 327 ms (14.46x) | 42.6 ms (1.88x) | 44.8 ms (1.98x) | 60.1 ms (2.66x) |
| Throughput | Workers=8, Workload=OpacityLayers | 33.2 ms | 33.9 ms (1.02x) | 283 ms (8.50x) | 859 ms (25.84x) | 930 ms (27.97x) | 38.7 ms (1.16x) | 25.6 ms (0.77x) | 39.6 ms (1.19x) |
| Throughput | Workers=8, Workload=WindowFrame | 17.9 ms | 17.5 ms (0.98x) | 93.8 ms (5.23x) | 21.3 ms (1.19x) | 55.1 ms (3.07x) | 35.1 ms (1.96x) | 41.7 ms (2.33x) | 58.2 ms (3.24x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 54.0 ms | 54.0 ms (1.00x) | 251 ms (4.64x) | 41.7 ms (0.77x) | 158 ms (2.92x) | 71.5 ms (1.32x) | 50.2 ms (0.93x) | 120 ms (2.22x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 61.7 ms | 61.6 ms (1.00x) | 297 ms (4.81x) | 56.5 ms (0.92x) | 182 ms (2.95x) | 77.6 ms (1.26x) | 54.5 ms (0.88x) | 121 ms (1.97x) |
