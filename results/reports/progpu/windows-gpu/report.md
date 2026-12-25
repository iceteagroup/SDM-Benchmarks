# SDM, GDI+, ProGPU and SkiaSharp on Windows x64 with a GPU

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than SDM). `ProGPU` is
draw-only: the frame is finished on the GPU and stays there. `ProGPU Readback` also copies the pixels into memory, where
SDM's and GDI+'s already are. [bench/README.md](../../../../bench/README.md), "ProGPU", explains both. This file is the
overview of the run, without the detail tables.

```
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: AMD Radeon Pro WX 2100 (D3D12)
machine:  Intel(R) Core(TM) i7-8700K CPU @ 3.70GHz, 12 logical cores, Microsoft Windows 11 Pro 10.0.26300
gpus:     AMD Radeon Pro WX 2100, driver 30.0.21002.46; Intel(R) UHD Graphics 630, driver 31.0.101.2141
runtime:  Microsoft.NETCore.App 11.0.0 (every engine)
commit:   451dafcdd623c4163cea994b5e6c6838bbb329ca
run:      tools/run-progpu.ps1 -Backend automatic, 2026-12-25 07:28
```

- **FillPolygon all-states failed on ProGPU:** the GPU device was lost (0x887A0005, device removed) in the first frame,
  after about 10 seconds. The run itself recorded 3.5 ms for the draw-only variant, from calls that no longer drew
  anything; that value is replaced by "failed" here. Later versions of the runner report such a case as failed.
- The output check lost the device once more, in DrawText Outlined.
- ProGPU's AnimationTick is an average of only a few frames (9 in the frame statistics, SDM: 311).

## Overview

| Suite | Case | SDM new | GDI+ | ProGPU | ProGPU Readback | SkiaSharp |
|---|---|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 514 ms | 1.62 s (3.15x) | 2.47 s (4.80x) |  | 1.03 s (2.01x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 10.3 ms | 10.1 ms (0.98x) | 59.9 ms (5.81x) |  | 25.5 ms (2.48x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 7.4 ms | 8.5 ms (1.14x) | 28.7 ms (3.86x) |  | 18.4 ms (2.48x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 8.9 ms | 8.7 ms (0.98x) | 31.6 ms (3.57x) |  | 20.6 ms (2.32x) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 13.1 ms | 25.0 ms (1.91x) | 81.2 ms (6.21x) |  | 38.2 ms (2.92x) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.1 ms | 22.1 ms (2.71x) | 33.4 ms (4.11x) |  | 20.1 ms (2.47x) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.6 ms | 22.7 ms (2.36x) | 37.8 ms (3.93x) |  | 24.2 ms (2.51x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 68.2 ms | 146 ms (2.13x) | 457 ms (6.70x) |  | 186 ms (2.73x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 45.5 ms | 134 ms (2.95x) | 198 ms (4.34x) |  | 120 ms (2.64x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 54.4 ms | 139 ms (2.55x) | 229 ms (4.21x) |  | 145 ms (2.67x) |
| JpegEncode | Image=large.jpg, Quality=100 | 134 ms | 156 ms (1.17x) | 764 ms (5.71x) |  | 355 ms (2.65x) |
| JpegEncode | Image=large.jpg, Quality=75 | 88.1 ms | 133 ms (1.51x) | 366 ms (4.15x) |  | 229 ms (2.60x) |
| JpegEncode | Image=large.jpg, Quality=90 | 104 ms | 141 ms (1.36x) | 440 ms (4.25x) |  | 274 ms (2.65x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 16.5 ms | 16.8 ms (1.02x) | 97.6 ms (5.90x) |  | 42.9 ms (2.59x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.8 ms | 13.5 ms (1.25x) | 47.7 ms (4.41x) |  | 28.9 ms (2.67x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 12.7 ms | 15.3 ms (1.20x) | 53.8 ms (4.22x) |  | 33.3 ms (2.61x) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms | 3.1 ms (1.13x) | 15.1 ms (5.54x) |  | 6.5 ms (2.37x) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.6 ms | 2.5 ms (1.56x) | 6.2 ms (3.78x) |  | 3.7 ms (2.28x) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms | 2.7 ms (1.44x) | 7.4 ms (3.94x) |  | 4.4 ms (2.37x) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 11.2 ms | 20.4 ms (1.82x) | 66.8 ms (5.98x) |  | 29.5 ms (2.64x) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.7 ms | 18.4 ms (2.73x) | 30.3 ms (4.49x) |  | 18.0 ms (2.66x) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 8.3 ms | 18.7 ms (2.25x) | 33.2 ms (4.00x) |  | 20.5 ms (2.47x) |
| JpegDecode | - | 163 ms | 179 ms (1.10x) | 970 ms (5.97x) |  | 284 ms (1.75x) |
| FillPolygon | Case=all-states | 20.2 ms | 24.2 ms (1.20x) | failed | failed | 26.3 ms (1.31x) |
| FillPolygon | Case=mississippi | 358 us | 589 us (1.64x) | 1.0 ms (2.85x) | 12.7 ms (35.35x) | 386 us (1.08x) |
| FillPolygon | Case=utah | 330 us | 643 us (1.95x) | 1.0 ms (3.17x) | 12.9 ms (39.25x) | 283 us (0.86x) |
| DrawText | Case=Decorated | 405 us | 2.0 ms (4.82x) | 1.7 ms (4.33x) | 6.8 ms (16.69x) | 739 us (1.83x) |
| DrawText | Case=Outlined | 16.4 ms | 37.7 ms (2.31x) | 27.0 ms (1.65x) | 30.8 ms (1.88x) | 18.0 ms (1.10x) |
| DrawText | Case=Plain | 357 us | 1.7 ms (4.80x) | 1.6 ms (4.51x) | 6.1 ms (16.97x) | 558 us (1.56x) |
| DrawText | Case=RepeatedGlyphs | 361 us | 1.2 ms (3.46x) | 600 us (1.66x) | 6.1 ms (16.85x) | 741 us (2.06x) |
| DrawShapes | Case=DrawBeziers | 6.7 ms | 8.3 ms (1.24x) | 1.6 ms (0.24x) | 6.3 ms (0.94x) | 8.4 ms (1.25x) |
| DrawShapes | Case=DrawPolygon | 1.1 ms | 1.5 ms (1.31x) | 1.5 ms (1.33x) | 6.6 ms (5.92x) | 1.7 ms (1.54x) |
| DrawShapes | Case=EllipseStressTest | 13.1 ms | 16.6 ms (1.27x) | 4.6 ms (0.35x) | 8.9 ms (0.68x) | 19.3 ms (1.47x) |
| DrawShapes | Case=FillPathGradientBrush | 2.8 ms | 2.7 ms (0.94x) | 1.0 ms (0.36x) | 6.7 ms (2.35x) | 2.2 ms (0.76x) |
| DrawShapes | Case=FillRectangle | 608 us | 7.1 ms (11.74x) | 3.2 ms (5.22x) | 9.1 ms (14.93x) | 957 us (1.57x) |
| DrawShapes | Case=FillWithPattern | 249 us | 810 us (3.25x) | 1.4 ms (5.44x) | 6.7 ms (26.81x) | 2.6 ms (10.46x) |
| MapRender | - | 19.1 ms | 28.7 ms (1.50x) | 19.2 ms (1.00x) | 38.6 ms (2.02x) | 40.0 ms (2.09x) |
| UiFrame | Case=AnimationTick | 4.6 ms | 10.2 ms (2.21x) | 19.1 ms (4.15x) | 32.6 ms (7.08x) | 5.6 ms (1.22x) |
| UiFrame | Case=DataGrid | 7.2 ms | 11.5 ms (1.60x) | 12.6 ms (1.74x) | 30.7 ms (4.25x) | 3.6 ms (0.50x) |
| UiFrame | Case=DirtyRegion | 274 us | 466 us (1.70x) | 1.4 ms (5.18x) | 22.2 ms (80.97x) | 202 us (0.74x) |
| UiFrame | Case=Effects | 8.6 ms | 58.4 ms (6.76x) | 105 ms (12.15x) | 115 ms (13.30x) | 9.4 ms (1.09x) |
| UiFrame | Case=OpacityLayers | 10.8 ms | 39.6 ms (3.67x) | 116 ms (10.76x) | 144 ms (13.30x) | 16.9 ms (1.56x) |
| UiFrame | Case=WindowFrame-1080p | 4.7 ms | 9.8 ms (2.10x) | 3.4 ms (0.73x) | 27.2 ms (5.84x) | 5.3 ms (1.13x) |
| UiFrame | Case=WindowFrame-4K | 10.7 ms | 29.1 ms (2.73x) | 6.0 ms (0.56x) | 68.7 ms (6.44x) | 18.5 ms (1.73x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.3 ms | 14.5 ms (2.71x) | 4.2 ms (0.79x) | 26.2 ms (4.91x) | 9.8 ms (1.82x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.0 ms | 20.2 ms (2.87x) | 5.2 ms (0.75x) | 44.7 ms (6.38x) | 13.2 ms (1.88x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 13.0 ms | 34.1 ms (2.62x) | 7.3 ms (0.56x) | 72.7 ms (5.58x) | 21.1 ms (1.62x) |
| Processing | Case=Crop | 118 us | 9.2 ms (78.13x) | 14.7 ms (124.25x) | 16.1 ms (136.03x) | 739 us (6.26x) |
| Processing | Case=Resize | 8.1 ms | 16.4 ms (2.01x) | 3.2 ms (0.40x) | 4.5 ms (0.55x) | 4.8 ms (0.59x) |
| Processing | Case=Rotate | 35.2 ms | 42.8 ms (1.21x) | 21.6 ms (0.61x) | 53.6 ms (1.52x) | 33.8 ms (0.96x) |
| Processing | Case=Skew | 31.3 ms | 42.1 ms (1.35x) | 16.1 ms (0.51x) | 43.1 ms (1.38x) | 27.2 ms (0.87x) |
| Throughput | Workers=1, Workload=DataGrid | 7.4 ms | 11.6 ms (1.56x) | 20.3 ms (2.74x) | 30.4 ms (4.11x) | 3.8 ms (0.51x) |
| Throughput | Workers=1, Workload=DrawScene | 5.1 ms | 8.3 ms (1.62x) | 2.2 ms (0.44x) | 8.3 ms (1.62x) | 7.8 ms (1.52x) |
| Throughput | Workers=1, Workload=Effects | 8.6 ms | 58.0 ms (6.73x) | 86.9 ms (10.08x) | 120 ms (13.91x) | 9.7 ms (1.13x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 35.5 ms | 72.5 ms (2.04x) | 158 ms (4.45x) | 160 ms (4.50x) | 65.5 ms (1.84x) |
| Throughput | Workers=1, Workload=OpacityLayers | 10.9 ms | 39.7 ms (3.63x) | 126 ms (11.49x) | 131 ms (11.95x) | 17.5 ms (1.60x) |
| Throughput | Workers=1, Workload=WindowFrame | 5.0 ms | 9.9 ms (1.98x) | 3.7 ms (0.75x) | 29.2 ms (5.87x) | 5.9 ms (1.18x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 12.0 ms | 29.4 ms (2.45x) | 6.1 ms (0.51x) | 72.6 ms (6.05x) | 19.7 ms (1.64x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 11.8 ms | 34.2 ms (2.90x) | 7.5 ms (0.64x) | 75.8 ms (6.43x) | 21.9 ms (1.85x) |
| Throughput | Workers=2, Workload=DataGrid | 8.6 ms | 28.3 ms (3.30x) | 15.9 ms (1.85x) | 42.6 ms (4.96x) | 6.9 ms (0.80x) |
| Throughput | Workers=2, Workload=DrawScene | 5.3 ms | 18.4 ms (3.45x) | 4.0 ms (0.74x) | 10.6 ms (1.99x) | 7.8 ms (1.46x) |
| Throughput | Workers=2, Workload=Effects | 12.5 ms | 67.9 ms (5.43x) | 119 ms (9.53x) | 148 ms (11.82x) | 11.5 ms (0.92x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 37.3 ms | 113 ms (3.02x) | 186 ms (4.99x) | 183 ms (4.91x) | 66.0 ms (1.77x) |
| Throughput | Workers=2, Workload=OpacityLayers | 13.5 ms | 71.0 ms (5.27x) | 207 ms (15.35x) | 213 ms (15.77x) | 17.8 ms (1.32x) |
| Throughput | Workers=2, Workload=WindowFrame | 6.0 ms | 23.2 ms (3.85x) | 6.2 ms (1.02x) | 33.5 ms (5.56x) | 6.6 ms (1.10x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 15.6 ms | 62.4 ms (4.01x) | 11.0 ms (0.71x) | 80.5 ms (5.17x) | 23.5 ms (1.51x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 17.2 ms | 71.0 ms (4.14x) | 13.6 ms (0.79x) | 81.1 ms (4.73x) | 26.4 ms (1.54x) |
| Throughput | Workers=4, Workload=DataGrid | 11.6 ms | 58.7 ms (5.05x) | 24.6 ms (2.12x) | 52.6 ms (4.53x) | 50.1 ms (4.31x) |
| Throughput | Workers=4, Workload=DrawScene | 5.5 ms | 38.9 ms (7.06x) | 7.4 ms (1.35x) | 13.6 ms (2.47x) | 8.4 ms (1.52x) |
| Throughput | Workers=4, Workload=Effects | 18.5 ms | 88.7 ms (4.79x) | 163 ms (8.82x) | 203 ms (10.96x) | 21.2 ms (1.14x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 38.6 ms | 199 ms (5.15x) | 231 ms (5.99x) | 222 ms (5.77x) | 70.3 ms (1.82x) |
| Throughput | Workers=4, Workload=OpacityLayers | 17.3 ms | 140 ms (8.11x) | 444 ms (25.70x) | 478 ms (27.65x) | 22.4 ms (1.30x) |
| Throughput | Workers=4, Workload=WindowFrame | 9.5 ms | 48.0 ms (5.07x) | 11.3 ms (1.20x) | 37.5 ms (3.97x) | 15.1 ms (1.60x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 29.2 ms | 126 ms (4.31x) | 21.4 ms (0.73x) | 106 ms (3.63x) | 38.3 ms (1.31x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 31.6 ms | 150 ms (4.74x) | 26.1 ms (0.83x) | 110 ms (3.49x) | 39.7 ms (1.26x) |
| Throughput | Workers=8, Workload=DataGrid | 22.8 ms | 118 ms (5.18x) | 46.2 ms (2.02x) | 69.0 ms (3.03x) | 105 ms (4.60x) |
| Throughput | Workers=8, Workload=Effects | 30.7 ms | 147 ms (4.79x) | 260 ms (8.47x) | 346 ms (11.28x) | 42.7 ms (1.39x) |
| Throughput | Workers=8, Workload=OpacityLayers | 34.8 ms | 285 ms (8.20x) | 919 ms (26.41x) | 937 ms (26.92x) | 37.8 ms (1.08x) |
| Throughput | Workers=8, Workload=WindowFrame | 18.1 ms | 95.7 ms (5.28x) | 20.9 ms (1.16x) | 56.2 ms (3.10x) | 34.1 ms (1.88x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 56.7 ms | 253 ms (4.46x) | 42.6 ms (0.75x) | 181 ms (3.20x) | 74.1 ms (1.31x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 64.5 ms | 299 ms (4.63x) | 56.7 ms (0.88x) | 177 ms (2.74x) | 76.6 ms (1.19x) |
| Throughput | Workers=16, Workload=DataGrid | 42.6 ms | 238 ms (5.60x) | 87.9 ms (2.06x) | 116 ms (2.73x) | 213 ms (5.00x) |
| Throughput | Workers=16, Workload=Effects | 53.3 ms | 261 ms (4.90x) | 500 ms (9.37x) | 555 ms (10.42x) | 89.6 ms (1.68x) |
| Throughput | Workers=16, Workload=OpacityLayers | 64.9 ms | 562 ms (8.66x) | 1.80 s (27.78x) | 1.96 s (30.16x) | 68.9 ms (1.06x) |
| Throughput | Workers=16, Workload=WindowFrame | 35.4 ms | 191 ms (5.40x) | 41.7 ms (1.18x) | 97.3 ms (2.74x) | 74.6 ms (2.10x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 113 ms | 513 ms (4.56x) | 81.6 ms (0.73x) | 316 ms (2.81x) | 137 ms (1.22x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 129 ms | 590 ms (4.57x) | 101 ms (0.78x) | 319 ms (2.47x) | 151 ms (1.17x) |
