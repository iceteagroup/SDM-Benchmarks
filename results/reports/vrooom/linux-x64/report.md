# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT 4.2.1-beta.12+1478c227a4059561df672c3634dbb174de44a93c, on the CPU
skia:     SkiaSharp 4.154.0.0: on the CPU ("SkiaSharp"), and its Vulkan backend (Ganesh) on two software Vulkan drivers
VROOOM:   https://github.com/google/vrooom, commit 1115a79a478e664e6123482fad9387a3457bc6c6, cargo build --release, defaults (wave width 64)
llvmpipe: Mesa's software Vulkan driver, LLVM 20.1.2, 256 bits
cpu:      Intel(R) Xeon(R) Processor @ 2.10GHz (4 threads), a cloud machine without a GPU
runtime:  Microsoft.NETCore.App 10.0.16 (every engine)
note:     Neither driver uses a GPU. "Readback" adds the copy of the pixels into memory, where SDM's always are.
note:     SDM's GPU package does not use VROOOM or llvmpipe: it leaves software renderers alone, so SDM is on the CPU.
note:     The pictures SkiaSharp drew on VROOOM and on llvmpipe are practically the same.
note:     ProGPU is not in this report. Its wgpu hides VROOOM (no Khronos conformance version); with a VROOOM patched to report one, ProGPU drew unreadable text.
note:     LargeImages and Processing are from a second run; in the first, most times were higher (SDM by up to 38 %, VROOOM by up to 44 %). Expect such differences on this shared machine.
```

## Overview

| Suite | Case | SDM new | SkiaSharp | SkiaSharp VROOOM | SkiaSharp VROOOM Readback | SkiaSharp llvmpipe | SkiaSharp llvmpipe Readback |
|---|---|---:|---:|---:|---:|---:|---:|
| FillPolygon | Case=all-states | 34.1 ms | 64.4 ms (1.89x) | 48.5 ms (1.42x) | 264 ms (7.75x) | 53.0 ms (1.55x) | 233 ms (6.84x) |
| FillPolygon | Case=mississippi | 512 us | 968 us (1.89x) | 1.9 ms (3.65x) | 4.2 ms (8.21x) | 1.9 ms (3.62x) | 3.9 ms (7.67x) |
| FillPolygon | Case=utah | 487 us | 761 us (1.56x) | 2.4 ms (4.87x) | 5.6 ms (11.54x) | 1.9 ms (3.96x) | 4.7 ms (9.69x) |
| DrawText | Case=Decorated | 450 us | 2.7 ms (6.03x) | 3.8 ms (8.48x) | 5.8 ms (12.77x) | 2.8 ms (6.31x) | 3.7 ms (8.25x) |
| DrawText | Case=Outlined | 17.9 ms | 43.1 ms (2.40x) | 82.6 ms (4.60x) | 89.1 ms (4.97x) | 59.9 ms (3.34x) | 56.1 ms (3.13x) |
| DrawText | Case=Plain | 417 us | 2.2 ms (5.31x) | 2.7 ms (6.40x) | 3.8 ms (9.19x) | 1.7 ms (4.17x) | 2.8 ms (6.73x) |
| DrawText | Case=RepeatedGlyphs | 385 us | 3.0 ms (7.91x) | 2.7 ms (7.08x) | 4.1 ms (10.57x) | 1.9 ms (4.98x) | 2.9 ms (7.42x) |
| DrawShapes | Case=DrawBeziers | 6.4 ms | 23.3 ms (3.66x) | 51.0 ms (8.00x) | 47.7 ms (7.47x) | 53.6 ms (8.40x) | 57.7 ms (9.04x) |
| DrawShapes | Case=DrawPolygon | 1.1 ms | 4.9 ms (4.50x) | 8.6 ms (7.98x) | 10.8 ms (9.98x) | 10.2 ms (9.42x) | 11.2 ms (10.37x) |
| DrawShapes | Case=EllipseStressTest | 13.0 ms | 70.2 ms (5.41x) | 17.6 ms (1.36x) | 19.7 ms (1.52x) | 15.8 ms (1.21x) | 18.3 ms (1.41x) |
| DrawShapes | Case=FillPathGradientBrush | 3.2 ms | 8.2 ms (2.53x) | 4.4 ms (1.36x) | 6.5 ms (2.02x) | 1.6 ms (0.48x) | 3.0 ms (0.92x) |
| DrawShapes | Case=FillRectangle | 729 us | 1.6 ms (2.25x) | 7.2 ms (9.85x) | 8.9 ms (12.18x) | 6.9 ms (9.49x) | 8.5 ms (11.63x) |
| DrawShapes | Case=FillWithPattern | 285 us | 12.7 ms (44.47x) | 2.0 ms (7.18x) | 3.5 ms (12.29x) | 1.2 ms (4.21x) | 2.3 ms (7.93x) |
| MapRender | - | 23.2 ms | 85.7 ms (3.70x) | 115 ms (4.98x) | 134 ms (5.76x) | 111 ms (4.81x) | 129 ms (5.56x) |
| UiFrame | Case=AnimationTick | 5.6 ms | 22.5 ms (4.03x) | 12.4 ms (2.23x) | 17.2 ms (3.08x) | 11.8 ms (2.10x) | 18.5 ms (3.32x) |
| UiFrame | Case=DataGrid | 7.3 ms | 10.7 ms (1.47x) | 18.6 ms (2.54x) | 25.3 ms (3.45x) | 12.9 ms (1.77x) | 17.3 ms (2.37x) |
| UiFrame | Case=DirtyRegion | 264 us | 616 us (2.33x) | 838 us (3.17x) | 4.5 ms (16.95x) | 1.2 ms (4.64x) | 4.2 ms (15.92x) |
| UiFrame | Case=Effects | 8.7 ms | 23.5 ms (2.70x) | 21.7 ms (2.49x) | 24.5 ms (2.81x) | 18.2 ms (2.09x) | 25.8 ms (2.96x) |
| UiFrame | Case=OpacityLayers | 12.0 ms | 71.5 ms (5.96x) | 32.8 ms (2.74x) | 40.5 ms (3.37x) | 31.3 ms (2.61x) | 35.1 ms (2.92x) |
| UiFrame | Case=WindowFrame-1080p | 5.4 ms | 22.9 ms (4.21x) | 12.1 ms (2.23x) | 21.9 ms (4.03x) | 12.1 ms (2.22x) | 21.0 ms (3.86x) |
| UiFrame | Case=WindowFrame-4K | 13.2 ms | 78.4 ms (5.94x) | 24.8 ms (1.88x) | 49.1 ms (3.73x) | 28.5 ms (2.16x) | 49.6 ms (3.77x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.1 ms | 36.6 ms (5.99x) | 16.7 ms (2.73x) | 29.3 ms (4.79x) | 19.6 ms (3.21x) | 30.2 ms (4.94x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.5 ms | 51.8 ms (6.10x) | 24.2 ms (2.84x) | 43.6 ms (5.13x) | 26.6 ms (3.13x) | 42.3 ms (4.99x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 17.9 ms | 86.4 ms (4.82x) | 33.5 ms (1.87x) | 61.4 ms (3.43x) | 33.3 ms (1.86x) | 53.2 ms (2.97x) |
| Processing | Case=Crop | 293 us | 544 us (1.86x) | 2.3 ms (7.83x) | 4.4 ms (15.09x) | 2.2 ms (7.44x) | 3.7 ms (12.79x) |
| Processing | Case=Resize | 4.4 ms | 10.1 ms (2.31x) | 8.0 ms (1.82x) | 6.4 ms (1.47x) | 2.2 ms (0.51x) | 3.7 ms (0.84x) |
| Processing | Case=Rotate | 20.2 ms | 73.2 ms (3.62x) | 14.5 ms (0.72x) | 31.2 ms (1.54x) | 15.5 ms (0.76x) | 39.5 ms (1.95x) |
| Processing | Case=Skew | 14.8 ms | 66.7 ms (4.51x) | 15.5 ms (1.05x) | 29.4 ms (1.99x) | 14.6 ms (0.99x) | 32.8 ms (2.22x) |
| LargeImages | Case=Blur-1080p | 6.2 ms | 18.3 ms (2.97x) | 21.0 ms (3.42x) | 26.1 ms (4.24x) | 16.2 ms (2.62x) | 20.5 ms (3.34x) |
| LargeImages | Case=Blur-4K | 22.6 ms | 75.1 ms (3.32x) | 83.7 ms (3.70x) | 99.4 ms (4.40x) | 57.3 ms (2.53x) | 76.6 ms (3.39x) |
| LargeImages | Case=Enlarge-1080p | 12.5 ms | 111 ms (8.88x) | 74.3 ms (5.93x) | 72.0 ms (5.74x) | 15.7 ms (1.25x) | 22.4 ms (1.78x) |
| LargeImages | Case=Enlarge-4K | 44.0 ms | 448 ms (10.19x) | 247 ms (5.60x) | 268 ms (6.09x) | 64.8 ms (1.47x) | 82.3 ms (1.87x) |
| LargeImages | Case=Rotate-1080p | 18.1 ms | 108 ms (5.95x) | 59.4 ms (3.29x) | 71.1 ms (3.93x) | 16.5 ms (0.91x) | 23.2 ms (1.28x) |
| LargeImages | Case=Rotate-4K | 70.7 ms | 433 ms (6.13x) | 235 ms (3.33x) | 252 ms (3.57x) | 65.1 ms (0.92x) | 83.4 ms (1.18x) |
| LargeImages | Case=Shadow-1080p | 9.8 ms | 56.1 ms (5.71x) | 26.8 ms (2.73x) | 38.5 ms (3.92x) | 18.0 ms (1.84x) | 23.3 ms (2.37x) |
| LargeImages | Case=Shadow-4K | 47.6 ms | 251 ms (5.28x) | 110 ms (2.31x) | 129 ms (2.70x) | 74.8 ms (1.57x) | 92.9 ms (1.95x) |
| Throughput | Workers=1, Workload=DataGrid | 9.8 ms | 12.4 ms (1.26x) | 18.2 ms (1.86x) | 26.1 ms (2.66x) | 13.0 ms (1.32x) | 17.9 ms (1.82x) |
| Throughput | Workers=1, Workload=DrawScene | 5.4 ms | 26.8 ms (4.92x) | 16.4 ms (3.02x) | 18.7 ms (3.44x) | 16.2 ms (2.97x) | 17.7 ms (3.26x) |
| Throughput | Workers=1, Workload=Effects | 9.4 ms | 25.1 ms (2.68x) | 21.3 ms (2.27x) | 28.4 ms (3.04x) | 18.1 ms (1.93x) | 24.5 ms (2.61x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 42.7 ms | 69.6 ms (1.63x) |  |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 12.5 ms | 74.8 ms (5.97x) | 44.9 ms (3.58x) | 50.5 ms (4.03x) | 28.4 ms (2.26x) | 32.4 ms (2.59x) |
| Throughput | Workers=1, Workload=WindowFrame | 6.1 ms | 23.3 ms (3.85x) | 13.0 ms (2.15x) | 19.2 ms (3.16x) | 10.9 ms (1.80x) | 16.9 ms (2.79x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 18.5 ms | 99.3 ms (5.37x) | 27.7 ms (1.50x) | 47.0 ms (2.54x) | 21.0 ms (1.14x) | 42.0 ms (2.27x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 20.2 ms | 92.0 ms (4.55x) | 29.4 ms (1.46x) | 55.7 ms (2.76x) | 25.9 ms (1.28x) | 48.7 ms (2.41x) |
| Throughput | Workers=16, Workload=DataGrid | 79.1 ms | 74.6 ms (0.94x) | 218 ms (2.76x) | 226 ms (2.85x) | 143 ms (1.81x) | 157 ms (1.98x) |
| Throughput | Workers=16, Workload=Effects | 75.2 ms | 139 ms (1.85x) | 279 ms (3.70x) | 334 ms (4.44x) | 176 ms (2.33x) | 213 ms (2.83x) |
| Throughput | Workers=16, Workload=OpacityLayers | 93.9 ms | 328 ms (3.50x) | 614 ms (6.54x) | 623 ms (6.64x) | 280 ms (2.98x) | 341 ms (3.63x) |
| Throughput | Workers=16, Workload=WindowFrame | 59.0 ms | 108 ms (1.82x) | 130 ms (2.20x) | 172 ms (2.91x) | 127 ms (2.16x) | 138 ms (2.35x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 120 ms | 366 ms (3.05x) | 289 ms (2.41x) | 490 ms (4.09x) | 249 ms (2.07x) | 377 ms (3.14x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 130 ms | 414 ms (3.18x) | 384 ms (2.95x) | 527 ms (4.05x) | 309 ms (2.38x) | 461 ms (3.54x) |
| Throughput | Workers=2, Workload=DataGrid | 13.3 ms | 16.2 ms (1.22x) | 32.7 ms (2.46x) | 42.6 ms (3.20x) | 21.1 ms (1.59x) | 27.5 ms (2.07x) |
| Throughput | Workers=2, Workload=DrawScene | 7.8 ms | 29.6 ms (3.80x) | 31.1 ms (3.98x) | 36.5 ms (4.68x) | 30.0 ms (3.85x) | 30.1 ms (3.86x) |
| Throughput | Workers=2, Workload=Effects | 13.5 ms | 28.4 ms (2.10x) | 40.6 ms (3.00x) | 50.1 ms (3.70x) | 27.7 ms (2.04x) | 32.9 ms (2.43x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 52.4 ms | 77.3 ms (1.48x) |  |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 18.9 ms | 75.5 ms (3.99x) | 70.4 ms (3.72x) | 77.5 ms (4.10x) | 41.9 ms (2.22x) | 54.8 ms (2.90x) |
| Throughput | Workers=2, Workload=WindowFrame | 9.8 ms | 26.7 ms (2.74x) | 17.6 ms (1.80x) | 24.9 ms (2.55x) | 15.5 ms (1.59x) | 21.9 ms (2.25x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 29.3 ms | 84.5 ms (2.88x) | 31.7 ms (1.08x) | 57.4 ms (1.96x) | 36.2 ms (1.23x) | 56.1 ms (1.91x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 36.4 ms | 90.5 ms (2.48x) | 47.6 ms (1.31x) | 71.2 ms (1.95x) | 49.1 ms (1.35x) | 70.8 ms (1.94x) |
| Throughput | Workers=4, Workload=DataGrid | 21.2 ms | 19.4 ms (0.92x) | 52.5 ms (2.48x) | 67.8 ms (3.20x) | 35.1 ms (1.66x) | 45.0 ms (2.12x) |
| Throughput | Workers=4, Workload=DrawScene | 11.2 ms | 33.8 ms (3.01x) | 51.2 ms (4.57x) | 59.5 ms (5.30x) | 49.9 ms (4.45x) | 51.6 ms (4.60x) |
| Throughput | Workers=4, Workload=Effects | 15.7 ms | 33.0 ms (2.10x) | 72.8 ms (4.65x) | 81.9 ms (5.23x) | 45.9 ms (2.93x) | 55.7 ms (3.56x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 68.8 ms | 108 ms (1.57x) |  |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 31.6 ms | 82.2 ms (2.60x) | 135 ms (4.25x) | 150 ms (4.74x) | 73.7 ms (2.33x) | 86.5 ms (2.73x) |
| Throughput | Workers=4, Workload=WindowFrame | 16.5 ms | 24.5 ms (1.49x) | 34.3 ms (2.08x) | 39.1 ms (2.37x) | 28.5 ms (1.73x) | 42.6 ms (2.59x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 36.3 ms | 91.3 ms (2.52x) | 64.1 ms (1.77x) | 90.9 ms (2.51x) | 72.1 ms (1.99x) | 111 ms (3.07x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 28.7 ms | 108 ms (3.75x) | 89.6 ms (3.12x) | 134 ms (4.65x) | 91.5 ms (3.19x) | 123 ms (4.28x) |
| Throughput | Workers=8, Workload=DataGrid | 35.4 ms | 47.3 ms (1.34x) | 107 ms (3.03x) | 128 ms (3.61x) | 70.4 ms (1.99x) | 78.5 ms (2.22x) |
| Throughput | Workers=8, Workload=Effects | 36.6 ms | 74.9 ms (2.05x) | 183 ms (4.99x) | 168 ms (4.60x) | 81.2 ms (2.22x) | 95.2 ms (2.60x) |
| Throughput | Workers=8, Workload=OpacityLayers | 48.9 ms | 177 ms (3.63x) | 306 ms (6.25x) | 321 ms (6.56x) | 143 ms (2.92x) | 149 ms (3.06x) |
| Throughput | Workers=8, Workload=WindowFrame | 22.8 ms | 52.2 ms (2.29x) | 71.7 ms (3.14x) | 93.7 ms (4.10x) | 58.1 ms (2.54x) | 64.8 ms (2.83x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 63.5 ms | 185 ms (2.91x) | 140 ms (2.21x) | 192 ms (3.02x) | 103 ms (1.63x) | 183 ms (2.88x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 67.3 ms | 213 ms (3.16x) | 179 ms (2.66x) | 249 ms (3.70x) | 145 ms (2.16x) | 212 ms (3.15x) |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 34.1 ms | 345 us | 0 B | 1.00 |  |
| Case=all-states | SkiaSharp | 64.4 ms | 195 us | 0 B | 1.89 |  |
| Case=all-states | SkiaSharp VROOOM | 48.5 ms | 1.4 ms | 0 B | 1.42 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=all-states | SkiaSharp VROOOM Readback | 264 ms | 1.2 ms | 4.0 KB | 7.75 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=all-states | SkiaSharp llvmpipe | 53.0 ms | 1.1 ms | 0 B | 1.55 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | SkiaSharp llvmpipe Readback | 233 ms | 648 us | 4.0 KB | 6.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | SDM new | 512 us | 3.7 us | 16 B | 1.00 |  |
| Case=mississippi | SkiaSharp | 968 us | 2.4 us | 30 B | 1.89 |  |
| Case=mississippi | SkiaSharp VROOOM | 1.9 ms | 80.0 us | 61 B | 3.65 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=mississippi | SkiaSharp VROOOM Readback | 4.2 ms | 188 us | 153 B | 8.21 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=mississippi | SkiaSharp llvmpipe | 1.9 ms | 45.4 us | 42 B | 3.62 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | SkiaSharp llvmpipe Readback | 3.9 ms | 44.4 us | 148 B | 7.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | SDM new | 487 us | 16.7 us | 16 B | 1.00 |  |
| Case=utah | SkiaSharp | 761 us | 12.2 us | 21 B | 1.56 |  |
| Case=utah | SkiaSharp VROOOM | 2.4 ms | 83.6 us | 78 B | 4.87 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=utah | SkiaSharp VROOOM Readback | 5.6 ms | 313 us | 153 B | 11.54 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=utah | SkiaSharp llvmpipe | 1.9 ms | 19.2 us | 0 B | 3.96 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | SkiaSharp llvmpipe Readback | 4.7 ms | 296 us | 108 B | 9.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 450 us | 1.5 us | 0 B | 1.00 |  |
| Case=Decorated | SkiaSharp | 2.7 ms | 6.9 us | 4.1 KB | 6.03 |  |
| Case=Decorated | SkiaSharp VROOOM | 3.8 ms | 271 us | 4.1 KB | 8.48 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Decorated | SkiaSharp VROOOM Readback | 5.8 ms | 375 us | 4.2 KB | 12.77 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Decorated | SkiaSharp llvmpipe | 2.8 ms | 138 us | 4.1 KB | 6.31 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | SkiaSharp llvmpipe Readback | 3.7 ms | 111 us | 4.1 KB | 8.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | SDM new | 17.9 ms | 50.6 us | 2.2 MB | 1.00 |  |
| Case=Outlined | SkiaSharp | 43.1 ms | 59.4 us | 3.0 KB | 2.40 |  |
| Case=Outlined | SkiaSharp VROOOM | 82.6 ms | 3.9 ms | 3.7 KB | 4.60 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Outlined | SkiaSharp VROOOM Readback | 89.1 ms | 5.5 ms | 3.7 KB | 4.97 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Outlined | SkiaSharp llvmpipe | 59.9 ms | 2.7 ms | 3.7 KB | 3.34 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | SkiaSharp llvmpipe Readback | 56.1 ms | 1.6 ms | 3.0 KB | 3.13 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | SDM new | 417 us | 4.0 us | 12 B | 1.00 |  |
| Case=Plain | SkiaSharp | 2.2 ms | 11.8 us | 4.1 KB | 5.31 |  |
| Case=Plain | SkiaSharp VROOOM | 2.7 ms | 140 us | 4.1 KB | 6.40 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Plain | SkiaSharp VROOOM Readback | 3.8 ms | 69.4 us | 4.1 KB | 9.19 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Plain | SkiaSharp llvmpipe | 1.7 ms | 22.6 us | 4.1 KB | 4.17 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | SkiaSharp llvmpipe Readback | 2.8 ms | 79.3 us | 4.1 KB | 6.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | SDM new | 385 us | 2.7 us | 11 B | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 3.0 ms | 28.1 us | 4.1 KB | 7.91 |  |
| Case=RepeatedGlyphs | SkiaSharp VROOOM | 2.7 ms | 99.3 us | 4.1 KB | 7.08 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=RepeatedGlyphs | SkiaSharp VROOOM Readback | 4.1 ms | 69.5 us | 4.1 KB | 10.57 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=RepeatedGlyphs | SkiaSharp llvmpipe | 1.9 ms | 30.6 us | 4.1 KB | 4.98 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | SkiaSharp llvmpipe Readback | 2.9 ms | 95.7 us | 4.1 KB | 7.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.4 ms | 24.9 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SkiaSharp | 23.3 ms | 215 us | 16.4 KB | 3.66 |  |
| Case=DrawBeziers | SkiaSharp VROOOM | 51.0 ms | 2.7 ms | 16.4 KB | 8.00 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DrawBeziers | SkiaSharp VROOOM Readback | 47.7 ms | 589 us | 17.3 KB | 7.47 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DrawBeziers | SkiaSharp llvmpipe | 53.6 ms | 1.6 ms | 16.4 KB | 8.40 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | SkiaSharp llvmpipe Readback | 57.7 ms | 2.4 ms | 18.3 KB | 9.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | SDM new | 1.1 ms | 1.5 us | 28 B | 1.00 |  |
| Case=DrawPolygon | SkiaSharp | 4.9 ms | 32.5 us | 7.1 KB | 4.50 |  |
| Case=DrawPolygon | SkiaSharp VROOOM | 8.6 ms | 131 us | 7.3 KB | 7.98 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DrawPolygon | SkiaSharp VROOOM Readback | 10.8 ms | 378 us | 7.3 KB | 9.98 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DrawPolygon | SkiaSharp llvmpipe | 10.2 ms | 83.1 us | 7.3 KB | 9.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | SkiaSharp llvmpipe Readback | 11.2 ms | 405 us | 7.4 KB | 10.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | SDM new | 13.0 ms | 109 us | 332 B | 1.00 |  |
| Case=EllipseStressTest | SkiaSharp | 70.2 ms | 671 us | 1.6 KB | 5.41 |  |
| Case=EllipseStressTest | SkiaSharp VROOOM | 17.6 ms | 118 us | 912 B | 1.36 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=EllipseStressTest | SkiaSharp VROOOM Readback | 19.7 ms | 436 us | 456 B | 1.52 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=EllipseStressTest | SkiaSharp llvmpipe | 15.8 ms | 981 us | 365 B | 1.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | SkiaSharp llvmpipe Readback | 18.3 ms | 743 us | 456 B | 1.41 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | SDM new | 3.2 ms | 7.0 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | SkiaSharp | 8.2 ms | 35.4 us | 1016 B | 2.53 |  |
| Case=FillPathGradientBrush | SkiaSharp VROOOM | 4.4 ms | 23.1 us | 943 B | 1.36 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=FillPathGradientBrush | SkiaSharp VROOOM Readback | 6.5 ms | 301 us | 1006 B | 2.02 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=FillPathGradientBrush | SkiaSharp llvmpipe | 1.6 ms | 66.4 us | 832 B | 0.48 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | SkiaSharp llvmpipe Readback | 3.0 ms | 76.7 us | 895 B | 0.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | SDM new | 729 us | 2.5 us | 17 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 1.6 ms | 15.4 us | 34 B | 2.25 |  |
| Case=FillRectangle | SkiaSharp VROOOM | 7.2 ms | 61.3 us | 203 B | 9.85 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=FillRectangle | SkiaSharp VROOOM Readback | 8.9 ms | 282 us | 228 B | 12.18 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=FillRectangle | SkiaSharp llvmpipe | 6.9 ms | 108 us | 159 B | 9.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | SkiaSharp llvmpipe Readback | 8.5 ms | 178 us | 203 B | 11.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | SDM new | 285 us | 679 ns | 415 B | 1.00 |  |
| Case=FillWithPattern | SkiaSharp | 12.7 ms | 59.2 us | 493 B | 44.47 |  |
| Case=FillWithPattern | SkiaSharp VROOOM | 2.0 ms | 130 us | 233 B | 7.18 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=FillWithPattern | SkiaSharp VROOOM Readback | 3.5 ms | 175 us | 270 B | 12.29 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=FillWithPattern | SkiaSharp llvmpipe | 1.2 ms | 17.4 us | 220 B | 4.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | SkiaSharp llvmpipe Readback | 2.3 ms | 53.9 us | 255 B | 7.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 23.2 ms | 405 us | 56 B | 1.00 |  |
| - | SkiaSharp | 85.7 ms | 575 us | 88 B | 3.70 |  |
| - | SkiaSharp VROOOM | 115 ms | 3.1 ms | 88 B | 4.98 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| - | SkiaSharp VROOOM Readback | 134 ms | 3.1 ms | 4.4 KB | 5.76 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| - | SkiaSharp llvmpipe | 111 ms | 1.4 ms | 88 B | 4.81 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp llvmpipe Readback | 129 ms | 9.2 ms | 4.4 KB | 5.56 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 5.6 ms | 71.7 us | 123.5 KB | 1.00 | worst frame 20.63 ms, p99 20.63 ms, over 80 frames |
| Case=AnimationTick | SkiaSharp | 22.5 ms | 63.0 us | 17.1 KB | 4.03 | worst frame 29.36 ms, p99 29.36 ms, over 62 frames |
| Case=AnimationTick | SkiaSharp VROOOM | 12.4 ms | 394 us | 17.1 KB | 2.23 | worst frame 37.47 ms, p99 22.56 ms, over 120 frames; device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=AnimationTick | SkiaSharp VROOOM Readback | 17.2 ms | 65.5 us | 17.7 KB | 3.08 | worst frame 27.35 ms, p99 27.35 ms, over 58 frames; device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=AnimationTick | SkiaSharp llvmpipe | 11.8 ms | 386 us | 17.4 KB | 2.10 | worst frame 32.31 ms, p99 31.69 ms, over 130 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | SkiaSharp llvmpipe Readback | 18.5 ms | 483 us | 17.4 KB | 3.32 | worst frame 49.40 ms, p99 41.80 ms, over 104 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | SDM new | 7.3 ms | 49.6 us | 315.3 KB | 1.00 |  |
| Case=DataGrid | SkiaSharp | 10.7 ms | 104 us | 81.5 KB | 1.47 |  |
| Case=DataGrid | SkiaSharp VROOOM | 18.6 ms | 816 us | 81.7 KB | 2.54 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DataGrid | SkiaSharp VROOOM Readback | 25.3 ms | 1.7 ms | 82.1 KB | 3.45 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DataGrid | SkiaSharp llvmpipe | 12.9 ms | 923 us | 81.6 KB | 1.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | SkiaSharp llvmpipe Readback | 17.3 ms | 721 us | 81.7 KB | 2.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | SDM new | 264 us | 8.4 us | 21.8 KB | 1.00 |  |
| Case=DirtyRegion | SkiaSharp | 616 us | 416 ns | 2.8 KB | 2.33 |  |
| Case=DirtyRegion | SkiaSharp VROOOM | 838 us | 59.7 us | 2.8 KB | 3.17 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DirtyRegion | SkiaSharp VROOOM Readback | 4.5 ms | 164 us | 2.9 KB | 16.95 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=DirtyRegion | SkiaSharp llvmpipe | 1.2 ms | 53.8 us | 2.8 KB | 4.64 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | SkiaSharp llvmpipe Readback | 4.2 ms | 56.4 us | 2.9 KB | 15.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | SDM new | 8.7 ms | 237 us | 136.6 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SkiaSharp | 23.5 ms | 97.4 us | 17.7 KB | 2.70 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SkiaSharp VROOOM | 21.7 ms | 982 us | 17.6 KB | 2.49 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Effects | SkiaSharp VROOOM Readback | 24.5 ms | 622 us | 17.6 KB | 2.81 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Effects | SkiaSharp llvmpipe | 18.2 ms | 558 us | 17.4 KB | 2.09 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | SkiaSharp llvmpipe Readback | 25.8 ms | 2.2 ms | 17.9 KB | 2.96 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | SDM new | 12.0 ms | 66.1 us | 176.6 KB | 1.00 |  |
| Case=OpacityLayers | SkiaSharp | 71.5 ms | 662 us | 7.6 KB | 5.96 |  |
| Case=OpacityLayers | SkiaSharp VROOOM | 32.8 ms | 713 us | 6.5 KB | 2.74 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=OpacityLayers | SkiaSharp VROOOM Readback | 40.5 ms | 1.8 ms | 6.5 KB | 3.37 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=OpacityLayers | SkiaSharp llvmpipe | 31.3 ms | 1.6 ms | 6.5 KB | 2.61 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | SkiaSharp llvmpipe Readback | 35.1 ms | 910 us | 6.5 KB | 2.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | SDM new | 5.4 ms | 3.9 us | 122.2 KB | 1.00 |  |
| Case=WindowFrame-1080p | SkiaSharp | 22.9 ms | 566 us | 17.8 KB | 4.21 |  |
| Case=WindowFrame-1080p | SkiaSharp VROOOM | 12.1 ms | 276 us | 17.4 KB | 2.23 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrame-1080p | SkiaSharp VROOOM Readback | 21.9 ms | 1.2 ms | 17.6 KB | 4.03 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrame-1080p | SkiaSharp llvmpipe | 12.1 ms | 618 us | 17.4 KB | 2.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | SkiaSharp llvmpipe Readback | 21.0 ms | 1.6 ms | 17.5 KB | 3.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | SDM new | 13.2 ms | 356 us | 122.7 KB | 1.00 |  |
| Case=WindowFrame-4K | SkiaSharp | 78.4 ms | 241 us | 19.1 KB | 5.94 |  |
| Case=WindowFrame-4K | SkiaSharp VROOOM | 24.8 ms | 343 us | 18.0 KB | 1.88 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrame-4K | SkiaSharp VROOOM Readback | 49.1 ms | 368 us | 18.0 KB | 3.73 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrame-4K | SkiaSharp llvmpipe | 28.5 ms | 1.2 ms | 18.0 KB | 2.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | SkiaSharp llvmpipe Readback | 49.6 ms | 2.7 ms | 18.0 KB | 3.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | SDM new | 6.1 ms | 7.9 us | 126.6 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 36.6 ms | 122 us | 18.1 KB | 5.99 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp VROOOM | 16.7 ms | 382 us | 17.6 KB | 2.73 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrameZoom-1.25 | SkiaSharp VROOOM Readback | 29.3 ms | 651 us | 18.0 KB | 4.79 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrameZoom-1.25 | SkiaSharp llvmpipe | 19.6 ms | 323 us | 17.5 KB | 3.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | SkiaSharp llvmpipe Readback | 30.2 ms | 2.6 ms | 18.0 KB | 4.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | SDM new | 8.5 ms | 132 us | 126.7 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 51.8 ms | 263 us | 18.1 KB | 6.10 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp VROOOM | 24.2 ms | 968 us | 17.7 KB | 2.84 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrameZoom-1.5 | SkiaSharp VROOOM Readback | 43.6 ms | 3.1 ms | 18.0 KB | 5.13 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrameZoom-1.5 | SkiaSharp llvmpipe | 26.6 ms | 1.8 ms | 17.7 KB | 3.13 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | SkiaSharp llvmpipe Readback | 42.3 ms | 2.0 ms | 18.0 KB | 4.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | SDM new | 17.9 ms | 390 us | 69.5 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 86.4 ms | 259 us | 19.1 KB | 4.82 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp VROOOM | 33.5 ms | 1.9 ms | 18.0 KB | 1.87 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrameZoom-2.0 | SkiaSharp VROOOM Readback | 61.4 ms | 3.5 ms | 18.0 KB | 3.43 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=WindowFrameZoom-2.0 | SkiaSharp llvmpipe | 33.3 ms | 1.7 ms | 18.0 KB | 1.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | SkiaSharp llvmpipe Readback | 53.2 ms | 691 us | 18.0 KB | 2.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 293 us | 6.1 us | 289 B | 1.00 |  |
| Case=Crop | SkiaSharp | 544 us | 10.0 us | 184 B | 1.86 |  |
| Case=Crop | SkiaSharp VROOOM | 2.3 ms | 99.0 us | 1.4 KB | 7.83 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Crop | SkiaSharp VROOOM Readback | 4.4 ms | 260 us | 1.5 KB | 15.09 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Crop | SkiaSharp llvmpipe | 2.2 ms | 51.7 us | 1.4 KB | 7.44 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | SkiaSharp llvmpipe Readback | 3.7 ms | 189 us | 1.5 KB | 12.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | SDM new | 4.4 ms | 80.8 us | 524.1 KB | 1.00 |  |
| Case=Resize | SkiaSharp | 10.1 ms | 38.0 us | 435 B | 2.31 |  |
| Case=Resize | SkiaSharp VROOOM | 8.0 ms | 627 us | 1.6 KB | 1.82 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Resize | SkiaSharp VROOOM Readback | 6.4 ms | 10.9 us | 1.6 KB | 1.47 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Resize | SkiaSharp llvmpipe | 2.2 ms | 124 us | 1.4 KB | 0.51 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | SkiaSharp llvmpipe Readback | 3.7 ms | 107 us | 1.5 KB | 0.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | SDM new | 20.2 ms | 975 us | 274.6 KB | 1.00 |  |
| Case=Rotate | SkiaSharp | 73.2 ms | 554 us | 2.0 KB | 3.62 |  |
| Case=Rotate | SkiaSharp VROOOM | 14.5 ms | 184 us | 1.8 KB | 0.72 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Rotate | SkiaSharp VROOOM Readback | 31.2 ms | 345 us | 2.2 KB | 1.54 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Rotate | SkiaSharp llvmpipe | 15.5 ms | 273 us | 1.8 KB | 0.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | SkiaSharp llvmpipe Readback | 39.5 ms | 1.3 ms | 2.2 KB | 1.95 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | SDM new | 14.8 ms | 555 us | 181.3 KB | 1.00 |  |
| Case=Skew | SkiaSharp | 66.7 ms | 366 us | 2.0 KB | 4.51 |  |
| Case=Skew | SkiaSharp VROOOM | 15.5 ms | 229 us | 1.8 KB | 1.05 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Skew | SkiaSharp VROOOM Readback | 29.4 ms | 1.1 ms | 2.2 KB | 1.99 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Skew | SkiaSharp llvmpipe | 14.6 ms | 379 us | 1.8 KB | 0.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | SkiaSharp llvmpipe Readback | 32.8 ms | 499 us | 2.2 KB | 2.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 6.2 ms | 222 us | 5.5 KB | 1.00 |  |
| Case=Blur-1080p | SkiaSharp | 18.3 ms | 59.8 us | 104 B | 2.97 |  |
| Case=Blur-1080p | SkiaSharp VROOOM | 21.0 ms | 91.1 us | 104 B | 3.42 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Blur-1080p | SkiaSharp VROOOM Readback | 26.1 ms | 70.6 us | 1016 B | 4.24 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Blur-1080p | SkiaSharp llvmpipe | 16.2 ms | 572 us | 104 B | 2.62 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Blur-1080p | SkiaSharp llvmpipe Readback | 20.5 ms | 511 us | 1016 B | 3.34 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Blur-4K | SDM new | 22.6 ms | 459 us | 5.6 KB | 1.00 |  |
| Case=Blur-4K | SkiaSharp | 75.1 ms | 155 us | 1.7 KB | 3.32 |  |
| Case=Blur-4K | SkiaSharp VROOOM | 83.7 ms | 1.0 ms | 1.9 KB | 3.70 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Blur-4K | SkiaSharp VROOOM Readback | 99.4 ms | 844 us | 1.9 KB | 4.40 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Blur-4K | SkiaSharp llvmpipe | 57.3 ms | 1.1 ms | 1016 B | 2.53 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Blur-4K | SkiaSharp llvmpipe Readback | 76.6 ms | 375 us | 1.9 KB | 3.39 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-1080p | SDM new | 12.5 ms | 954 us | 676.7 KB | 1.00 |  |
| Case=Enlarge-1080p | SkiaSharp | 111 ms | 387 us | 3.3 KB | 8.88 |  |
| Case=Enlarge-1080p | SkiaSharp VROOOM | 74.3 ms | 6.1 ms | 1.9 KB | 5.93 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Enlarge-1080p | SkiaSharp VROOOM Readback | 72.0 ms | 2.4 ms | 1.9 KB | 5.74 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Enlarge-1080p | SkiaSharp llvmpipe | 15.7 ms | 184 us | 477 B | 1.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-1080p | SkiaSharp llvmpipe Readback | 22.4 ms | 970 us | 1.0 KB | 1.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-4K | SDM new | 44.0 ms | 1.6 ms | 1.3 MB | 1.00 |  |
| Case=Enlarge-4K | SkiaSharp | 448 ms | 1.1 ms | 3.3 KB | 10.19 |  |
| Case=Enlarge-4K | SkiaSharp VROOOM | 247 ms | 349 us | 3.7 KB | 5.60 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Enlarge-4K | SkiaSharp VROOOM Readback | 268 ms | 701 us | 3.7 KB | 6.09 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Enlarge-4K | SkiaSharp llvmpipe | 64.8 ms | 1.8 ms | 1.9 KB | 1.47 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Enlarge-4K | SkiaSharp llvmpipe Readback | 82.3 ms | 377 us | 1.9 KB | 1.87 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-1080p | SDM new | 18.1 ms | 477 us | 187.5 KB | 1.00 |  |
| Case=Rotate-1080p | SkiaSharp | 108 ms | 405 us | 3.3 KB | 5.95 |  |
| Case=Rotate-1080p | SkiaSharp VROOOM | 59.4 ms | 49.6 us | 1.0 KB | 3.29 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Rotate-1080p | SkiaSharp VROOOM Readback | 71.1 ms | 2.9 ms | 1.9 KB | 3.93 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Rotate-1080p | SkiaSharp llvmpipe | 16.5 ms | 234 us | 477 B | 0.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-1080p | SkiaSharp llvmpipe Readback | 23.2 ms | 787 us | 720 B | 1.28 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-4K | SDM new | 70.7 ms | 5.7 ms | 315.9 KB | 1.00 |  |
| Case=Rotate-4K | SkiaSharp | 433 ms | 564 us | 3.3 KB | 6.13 |  |
| Case=Rotate-4K | SkiaSharp VROOOM | 235 ms | 941 us | 3.7 KB | 3.33 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Rotate-4K | SkiaSharp VROOOM Readback | 252 ms | 296 us | 3.7 KB | 3.57 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Rotate-4K | SkiaSharp llvmpipe | 65.1 ms | 1.8 ms | 1.9 KB | 0.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate-4K | SkiaSharp llvmpipe Readback | 83.4 ms | 559 us | 1.9 KB | 1.18 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-1080p | SDM new | 9.8 ms | 85.0 us | 8.0 KB | 1.00 |  |
| Case=Shadow-1080p | SkiaSharp | 56.1 ms | 391 us | 940 B | 5.71 |  |
| Case=Shadow-1080p | SkiaSharp VROOOM | 26.8 ms | 403 us | 1.0 KB | 2.73 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Shadow-1080p | SkiaSharp VROOOM Readback | 38.5 ms | 2.2 ms | 1.0 KB | 3.92 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Shadow-1080p | SkiaSharp llvmpipe | 18.0 ms | 194 us | 568 B | 1.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-1080p | SkiaSharp llvmpipe Readback | 23.3 ms | 257 us | 1.0 KB | 2.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-4K | SDM new | 47.6 ms | 748 us | 8.9 KB | 1.00 |  |
| Case=Shadow-4K | SkiaSharp | 251 ms | 1.1 ms | 3.3 KB | 5.28 |  |
| Case=Shadow-4K | SkiaSharp VROOOM | 110 ms | 3.8 ms | 1.9 KB | 2.31 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Shadow-4K | SkiaSharp VROOOM Readback | 129 ms | 3.0 ms | 3.7 KB | 2.70 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Case=Shadow-4K | SkiaSharp llvmpipe | 74.8 ms | 1.0 ms | 1.9 KB | 1.57 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Shadow-4K | SkiaSharp llvmpipe Readback | 92.9 ms | 370 us | 1.9 KB | 1.95 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 9.8 ms | 621 us | 315.3 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SkiaSharp | 12.4 ms | 383 us | 81.3 KB | 1.26 |  |
| Workers=1, Workload=DataGrid | SkiaSharp VROOOM | 18.2 ms | 347 us | 81.3 KB | 1.86 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=DataGrid | SkiaSharp VROOOM Readback | 26.1 ms | 1.8 ms | 82.1 KB | 2.66 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=DataGrid | SkiaSharp llvmpipe | 13.0 ms | 535 us | 81.3 KB | 1.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | SkiaSharp llvmpipe Readback | 17.9 ms | 708 us | 81.6 KB | 1.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | SDM new | 5.4 ms | 148 us | 185 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 26.8 ms | 187 us | 9.3 KB | 4.92 |  |
| Workers=1, Workload=DrawScene | SkiaSharp VROOOM | 16.4 ms | 460 us | 8.7 KB | 3.02 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=DrawScene | SkiaSharp VROOOM Readback | 18.7 ms | 872 us | 8.8 KB | 3.44 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=DrawScene | SkiaSharp llvmpipe | 16.2 ms | 627 us | 8.8 KB | 2.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | SkiaSharp llvmpipe Readback | 17.7 ms | 332 us | 8.7 KB | 3.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | SDM new | 9.4 ms | 387 us | 136.5 KB | 1.00 |  |
| Workers=1, Workload=Effects | SkiaSharp | 25.1 ms | 344 us | 18.0 KB | 2.68 |  |
| Workers=1, Workload=Effects | SkiaSharp VROOOM | 21.3 ms | 809 us | 17.6 KB | 2.27 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=Effects | SkiaSharp VROOOM Readback | 28.4 ms | 1.6 ms | 17.9 KB | 3.04 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=Effects | SkiaSharp llvmpipe | 18.1 ms | 1.1 ms | 17.6 KB | 1.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | SkiaSharp llvmpipe Readback | 24.5 ms | 2.2 ms | 17.6 KB | 2.61 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | SDM new | 42.7 ms | 460 us | 372.2 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 69.6 ms | 2.3 ms | 6.4 KB | 1.63 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 12.5 ms | 182 us | 176.7 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 74.8 ms | 2.7 ms | 7.7 KB | 5.97 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp VROOOM | 44.9 ms | 2.4 ms | 5.6 KB | 3.58 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=OpacityLayers | SkiaSharp VROOOM Readback | 50.5 ms | 2.3 ms | 6.5 KB | 4.03 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=OpacityLayers | SkiaSharp llvmpipe | 28.4 ms | 582 us | 6.5 KB | 2.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | SkiaSharp llvmpipe Readback | 32.4 ms | 882 us | 6.5 KB | 2.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | SDM new | 6.1 ms | 131 us | 122.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp | 23.3 ms | 365 us | 18.2 KB | 3.85 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp VROOOM | 13.0 ms | 538 us | 17.4 KB | 2.15 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=WindowFrame | SkiaSharp VROOOM Readback | 19.2 ms | 925 us | 17.6 KB | 3.16 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=WindowFrame | SkiaSharp llvmpipe | 10.9 ms | 414 us | 17.4 KB | 1.80 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | SkiaSharp llvmpipe Readback | 16.9 ms | 876 us | 17.4 KB | 2.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SDM new | 18.5 ms | 860 us | 123.0 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 99.3 ms | 12.5 ms | 19.2 KB | 5.37 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp VROOOM | 27.7 ms | 1.6 ms | 17.1 KB | 1.50 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SkiaSharp VROOOM Readback | 47.0 ms | 475 us | 18.0 KB | 2.54 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SkiaSharp llvmpipe | 21.0 ms | 713 us | 17.7 KB | 1.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SkiaSharp llvmpipe Readback | 42.0 ms | 390 us | 18.0 KB | 2.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 20.2 ms | 654 us | 70.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 92.0 ms | 161 us | 19.2 KB | 4.55 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp VROOOM | 29.4 ms | 558 us | 18.0 KB | 1.46 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp VROOOM Readback | 55.7 ms | 1.1 ms | 18.0 KB | 2.76 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe | 25.9 ms | 409 us | 18.0 KB | 1.28 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe Readback | 48.7 ms | 1.0 ms | 18.0 KB | 2.41 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | SDM new | 79.1 ms | 5.4 ms | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SkiaSharp | 74.6 ms | 2.0 ms | 1.3 MB | 0.94 |  |
| Workers=16, Workload=DataGrid | SkiaSharp VROOOM | 218 ms | 14.4 ms | 1.3 MB | 2.76 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=DataGrid | SkiaSharp VROOOM Readback | 226 ms | 13.6 ms | 1.3 MB | 2.85 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=DataGrid | SkiaSharp llvmpipe | 143 ms | 15.4 ms | 1.3 MB | 1.81 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | SkiaSharp llvmpipe Readback | 157 ms | 5.7 ms | 1.3 MB | 1.98 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | SDM new | 75.2 ms | 584 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SkiaSharp | 139 ms | 17.0 ms | 278.3 KB | 1.85 |  |
| Workers=16, Workload=Effects | SkiaSharp VROOOM | 279 ms | 14.1 ms | 277.7 KB | 3.70 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=Effects | SkiaSharp VROOOM Readback | 334 ms | 2.9 ms | 277.7 KB | 4.44 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=Effects | SkiaSharp llvmpipe | 176 ms | 1.9 ms | 274.1 KB | 2.33 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | SkiaSharp llvmpipe Readback | 213 ms | 7.3 ms | 277.7 KB | 2.83 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | SDM new | 93.9 ms | 4.9 ms | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 328 ms | 2.9 ms | 94.2 KB | 3.50 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp VROOOM | 614 ms | 28.9 ms | 93.6 KB | 6.54 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=OpacityLayers | SkiaSharp VROOOM Readback | 623 ms | 9.6 ms | 93.6 KB | 6.64 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=OpacityLayers | SkiaSharp llvmpipe | 280 ms | 11.0 ms | 93.6 KB | 2.98 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | SkiaSharp llvmpipe Readback | 341 ms | 3.1 ms | 93.6 KB | 3.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | SDM new | 59.0 ms | 2.0 ms | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp | 108 ms | 3.6 ms | 278.0 KB | 1.82 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp VROOOM | 130 ms | 3.9 ms | 277.3 KB | 2.20 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=WindowFrame | SkiaSharp VROOOM Readback | 172 ms | 8.3 ms | 277.3 KB | 2.91 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=WindowFrame | SkiaSharp llvmpipe | 127 ms | 9.6 ms | 277.3 KB | 2.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | SkiaSharp llvmpipe Readback | 138 ms | 7.2 ms | 277.3 KB | 2.35 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SDM new | 120 ms | 5.5 ms | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 366 ms | 9.7 ms | 278.0 KB | 3.05 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp VROOOM | 289 ms | 2.8 ms | 277.3 KB | 2.41 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SkiaSharp VROOOM Readback | 490 ms | 25.7 ms | 277.3 KB | 4.09 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SkiaSharp llvmpipe | 249 ms | 7.6 ms | 277.3 KB | 2.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SkiaSharp llvmpipe Readback | 377 ms | 9.9 ms | 277.3 KB | 3.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 130 ms | 11.0 ms | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 414 ms | 5.2 ms | 278.0 KB | 3.18 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp VROOOM | 384 ms | 2.6 ms | 277.3 KB | 2.95 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp VROOOM Readback | 527 ms | 8.3 ms | 277.3 KB | 4.05 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe | 309 ms | 18.9 ms | 277.3 KB | 2.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe Readback | 461 ms | 14.9 ms | 277.3 KB | 3.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | SDM new | 13.3 ms | 1.1 ms | 630.5 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SkiaSharp | 16.2 ms | 1.2 ms | 163.0 KB | 1.22 |  |
| Workers=2, Workload=DataGrid | SkiaSharp VROOOM | 32.7 ms | 1.4 ms | 163.4 KB | 2.46 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=DataGrid | SkiaSharp VROOOM Readback | 42.6 ms | 1.2 ms | 163.4 KB | 3.20 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=DataGrid | SkiaSharp llvmpipe | 21.1 ms | 973 us | 163.0 KB | 1.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | SkiaSharp llvmpipe Readback | 27.5 ms | 1.2 ms | 163.1 KB | 2.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | SDM new | 7.8 ms | 856 us | 375 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 29.6 ms | 805 us | 17.3 KB | 3.80 |  |
| Workers=2, Workload=DrawScene | SkiaSharp VROOOM | 31.1 ms | 1.6 ms | 17.5 KB | 3.98 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=DrawScene | SkiaSharp VROOOM Readback | 36.5 ms | 1.2 ms | 17.5 KB | 4.68 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=DrawScene | SkiaSharp llvmpipe | 30.0 ms | 1.2 ms | 17.5 KB | 3.85 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | SkiaSharp llvmpipe Readback | 30.1 ms | 944 us | 17.5 KB | 3.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | SDM new | 13.5 ms | 759 us | 265.1 KB | 1.00 |  |
| Workers=2, Workload=Effects | SkiaSharp | 28.4 ms | 2.0 ms | 35.2 KB | 2.10 |  |
| Workers=2, Workload=Effects | SkiaSharp VROOOM | 40.6 ms | 529 us | 35.0 KB | 3.00 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=Effects | SkiaSharp VROOOM Readback | 50.1 ms | 1.3 ms | 35.0 KB | 3.70 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=Effects | SkiaSharp llvmpipe | 27.7 ms | 322 us | 35.0 KB | 2.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | SkiaSharp llvmpipe Readback | 32.9 ms | 309 us | 35.0 KB | 2.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | SDM new | 52.4 ms | 2.5 ms | 742.9 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 77.3 ms | 5.8 ms | 6.4 KB | 1.48 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 18.9 ms | 1.7 ms | 353.1 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 75.5 ms | 2.0 ms | 13.4 KB | 3.99 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp VROOOM | 70.4 ms | 911 us | 13.0 KB | 3.72 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=OpacityLayers | SkiaSharp VROOOM Readback | 77.5 ms | 2.3 ms | 13.0 KB | 4.10 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=OpacityLayers | SkiaSharp llvmpipe | 41.9 ms | 2.6 ms | 12.1 KB | 2.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | SkiaSharp llvmpipe Readback | 54.8 ms | 1.3 ms | 12.1 KB | 2.90 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | SDM new | 9.8 ms | 864 us | 244.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp | 26.7 ms | 1.3 ms | 35.3 KB | 2.74 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp VROOOM | 17.6 ms | 343 us | 34.7 KB | 1.80 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=WindowFrame | SkiaSharp VROOOM Readback | 24.9 ms | 554 us | 34.8 KB | 2.55 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=WindowFrame | SkiaSharp llvmpipe | 15.5 ms | 442 us | 34.6 KB | 1.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | SkiaSharp llvmpipe Readback | 21.9 ms | 775 us | 34.7 KB | 2.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SDM new | 29.3 ms | 922 us | 245.0 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 84.5 ms | 2.1 ms | 36.3 KB | 2.88 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp VROOOM | 31.7 ms | 482 us | 35.1 KB | 1.08 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SkiaSharp VROOOM Readback | 57.4 ms | 1.7 ms | 36.0 KB | 1.96 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SkiaSharp llvmpipe | 36.2 ms | 619 us | 35.1 KB | 1.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SkiaSharp llvmpipe Readback | 56.1 ms | 1.6 ms | 35.1 KB | 1.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 36.4 ms | 2.8 ms | 138.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 90.5 ms | 1.3 ms | 36.3 KB | 2.48 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp VROOOM | 47.6 ms | 3.2 ms | 35.1 KB | 1.31 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp VROOOM Readback | 71.2 ms | 2.1 ms | 36.0 KB | 1.95 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe | 49.1 ms | 2.1 ms | 35.1 KB | 1.35 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe Readback | 70.8 ms | 2.3 ms | 36.0 KB | 1.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | SDM new | 21.2 ms | 2.9 ms | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SkiaSharp | 19.4 ms | 943 us | 325.5 KB | 0.92 |  |
| Workers=4, Workload=DataGrid | SkiaSharp VROOOM | 52.5 ms | 2.0 ms | 326.8 KB | 2.48 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=DataGrid | SkiaSharp VROOOM Readback | 67.8 ms | 716 us | 326.8 KB | 3.20 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=DataGrid | SkiaSharp llvmpipe | 35.1 ms | 549 us | 325.9 KB | 1.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | SkiaSharp llvmpipe Readback | 45.0 ms | 687 us | 325.9 KB | 2.12 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | SDM new | 11.2 ms | 859 us | 429 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 33.8 ms | 2.1 ms | 34.2 KB | 3.01 |  |
| Workers=4, Workload=DrawScene | SkiaSharp VROOOM | 51.2 ms | 1.2 ms | 33.1 KB | 4.57 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=DrawScene | SkiaSharp VROOOM Readback | 59.5 ms | 1.7 ms | 34.9 KB | 5.30 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=DrawScene | SkiaSharp llvmpipe | 49.9 ms | 435 us | 34.0 KB | 4.45 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | SkiaSharp llvmpipe Readback | 51.6 ms | 993 us | 33.1 KB | 4.60 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | SDM new | 15.7 ms | 1.0 ms | 522.8 KB | 1.00 |  |
| Workers=4, Workload=Effects | SkiaSharp | 33.0 ms | 2.3 ms | 69.3 KB | 2.10 |  |
| Workers=4, Workload=Effects | SkiaSharp VROOOM | 72.8 ms | 1.7 ms | 70.1 KB | 4.65 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=Effects | SkiaSharp VROOOM Readback | 81.9 ms | 467 us | 70.1 KB | 5.23 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=Effects | SkiaSharp llvmpipe | 45.9 ms | 2.2 ms | 69.1 KB | 2.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | SkiaSharp llvmpipe Readback | 55.7 ms | 2.1 ms | 69.1 KB | 3.56 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | SDM new | 68.8 ms | 3.2 ms | 1.5 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 108 ms | 13.5 ms | 12.8 KB | 1.57 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 31.6 ms | 3.2 ms | 705.7 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 82.2 ms | 1.9 ms | 26.7 KB | 2.60 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp VROOOM | 135 ms | 3.4 ms | 26.1 KB | 4.25 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=OpacityLayers | SkiaSharp VROOOM Readback | 150 ms | 3.1 ms | 26.1 KB | 4.74 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=OpacityLayers | SkiaSharp llvmpipe | 73.7 ms | 852 us | 23.4 KB | 2.33 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | SkiaSharp llvmpipe Readback | 86.5 ms | 1.7 ms | 24.3 KB | 2.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | SDM new | 16.5 ms | 1.3 ms | 488.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp | 24.5 ms | 220 us | 69.5 KB | 1.49 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp VROOOM | 34.3 ms | 345 us | 69.3 KB | 2.08 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=WindowFrame | SkiaSharp VROOOM Readback | 39.1 ms | 538 us | 69.3 KB | 2.37 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=WindowFrame | SkiaSharp llvmpipe | 28.5 ms | 1.1 ms | 69.3 KB | 1.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | SkiaSharp llvmpipe Readback | 42.6 ms | 2.3 ms | 69.3 KB | 2.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SDM new | 36.3 ms | 2.7 ms | 489.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 91.3 ms | 2.7 ms | 70.5 KB | 2.52 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp VROOOM | 64.1 ms | 2.8 ms | 70.2 KB | 1.77 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SkiaSharp VROOOM Readback | 90.9 ms | 2.2 ms | 70.2 KB | 2.51 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SkiaSharp llvmpipe | 72.1 ms | 3.3 ms | 70.2 KB | 1.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SkiaSharp llvmpipe Readback | 111 ms | 3.5 ms | 72.0 KB | 3.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 28.7 ms | 2.8 ms | 276.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 108 ms | 729 us | 72.7 KB | 3.75 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp VROOOM | 89.6 ms | 3.3 ms | 70.2 KB | 3.12 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp VROOOM Readback | 134 ms | 2.4 ms | 72.0 KB | 4.65 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe | 91.5 ms | 1.9 ms | 70.2 KB | 3.19 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe Readback | 123 ms | 2.9 ms | 72.0 KB | 4.28 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | SDM new | 35.4 ms | 1.5 ms | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SkiaSharp | 47.3 ms | 2.5 ms | 651.1 KB | 1.34 |  |
| Workers=8, Workload=DataGrid | SkiaSharp VROOOM | 107 ms | 11.3 ms | 653.6 KB | 3.03 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=DataGrid | SkiaSharp VROOOM Readback | 128 ms | 6.8 ms | 653.6 KB | 3.61 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=DataGrid | SkiaSharp llvmpipe | 70.4 ms | 2.7 ms | 651.8 KB | 1.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | SkiaSharp llvmpipe Readback | 78.5 ms | 2.9 ms | 651.8 KB | 2.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | SDM new | 36.6 ms | 458 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | SkiaSharp | 74.9 ms | 3.5 ms | 138.8 KB | 2.05 |  |
| Workers=8, Workload=Effects | SkiaSharp VROOOM | 183 ms | 6.4 ms | 140.6 KB | 4.99 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=Effects | SkiaSharp VROOOM Readback | 168 ms | 5.4 ms | 140.6 KB | 4.60 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=Effects | SkiaSharp llvmpipe | 81.2 ms | 1.8 ms | 140.6 KB | 2.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | SkiaSharp llvmpipe Readback | 95.2 ms | 3.4 ms | 140.6 KB | 2.60 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | SDM new | 48.9 ms | 2.2 ms | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 177 ms | 863 us | 49.2 KB | 3.63 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp VROOOM | 306 ms | 25.8 ms | 48.6 KB | 6.25 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=OpacityLayers | SkiaSharp VROOOM Readback | 321 ms | 20.7 ms | 45.0 KB | 6.56 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=OpacityLayers | SkiaSharp llvmpipe | 143 ms | 10.0 ms | 48.6 KB | 2.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | SkiaSharp llvmpipe Readback | 149 ms | 4.0 ms | 48.6 KB | 3.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | SDM new | 22.8 ms | 3.1 ms | 977.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp | 52.2 ms | 479 us | 139.0 KB | 2.29 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp VROOOM | 71.7 ms | 4.7 ms | 136.9 KB | 3.14 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=WindowFrame | SkiaSharp VROOOM Readback | 93.7 ms | 2.9 ms | 138.7 KB | 4.10 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=WindowFrame | SkiaSharp llvmpipe | 58.1 ms | 2.1 ms | 137.8 KB | 2.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | SkiaSharp llvmpipe Readback | 64.8 ms | 4.1 ms | 138.7 KB | 2.83 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SDM new | 63.5 ms | 1.9 ms | 977.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 185 ms | 5.1 ms | 141.1 KB | 2.91 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp VROOOM | 140 ms | 17.4 ms | 140.4 KB | 2.21 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SkiaSharp VROOOM Readback | 192 ms | 10.3 ms | 140.4 KB | 3.02 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SkiaSharp llvmpipe | 103 ms | 2.7 ms | 140.4 KB | 1.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SkiaSharp llvmpipe Readback | 183 ms | 5.5 ms | 140.4 KB | 2.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 67.3 ms | 4.3 ms | 552.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 213 ms | 2.1 ms | 136.9 KB | 3.16 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp VROOOM | 179 ms | 9.3 ms | 140.4 KB | 2.66 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp VROOOM Readback | 249 ms | 22.4 ms | 140.4 KB | 3.70 | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe | 145 ms | 2.3 ms | 140.4 KB | 2.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp llvmpipe Readback | 212 ms | 8.6 ms | 140.4 KB | 3.15 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 102 | 150 | 189 | 1.47x | 1.85x | 315.3 KB | 315.1 KB | 1.00x |  |
| DataGrid | SkiaSharp | 80.7 | 124 | 206 | 1.53x | 2.55x | 81.3 KB | 81.4 KB | 1.09x |  |
| DataGrid | SkiaSharp VROOOM | 54.8 | 61.1 | 76.2 | 1.12x | 1.39x | 81.3 KB | 81.7 KB | 0.40x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| DataGrid | SkiaSharp VROOOM Readback | 38.3 | 47.0 | 59.0 | 1.23x | 1.54x | 82.1 KB | 81.7 KB | 0.31x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| DataGrid | SkiaSharp llvmpipe | 77.1 | 94.8 | 114 | 1.23x | 1.48x | 81.3 KB | 81.5 KB | 0.60x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | SkiaSharp llvmpipe Readback | 56.0 | 72.8 | 89.0 | 1.30x | 1.59x | 81.6 KB | 81.5 KB | 0.47x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | SDM new | 184 | 257 | 357 | 1.40x | 1.94x | 185 B | 107 B | 1.00x |  |
| DrawScene | SkiaSharp | 37.4 | 67.5 | 118 | 1.81x | 3.17x | 9.3 KB | 8.5 KB | 0.33x |  |
| DrawScene | SkiaSharp VROOOM | 60.9 | 64.4 | 78.1 | 1.06x | 1.28x | 8.7 KB | 8.3 KB | 0.22x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| DrawScene | SkiaSharp VROOOM Readback | 53.5 | 54.8 | 67.2 | 1.03x | 1.26x | 8.8 KB | 8.7 KB | 0.19x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| DrawScene | SkiaSharp llvmpipe | 61.8 | 66.6 | 80.1 | 1.08x | 1.30x | 8.8 KB | 8.5 KB | 0.22x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | SkiaSharp llvmpipe Readback | 56.3 | 66.4 | 77.5 | 1.18x | 1.38x | 8.7 KB | 8.3 KB | 0.22x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | SDM new | 107 | 148 | 255 | 1.38x | 2.39x | 136.5 KB | 130.7 KB | 1.00x |  |
| Effects | SkiaSharp | 39.8 | 70.4 | 121 | 1.77x | 3.05x | 18.0 KB | 17.3 KB | 0.48x |  |
| Effects | SkiaSharp VROOOM | 47.0 | 49.3 | 54.9 | 1.05x | 1.17x | 17.6 KB | 17.5 KB | 0.22x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Effects | SkiaSharp VROOOM Readback | 35.2 | 40.0 | 48.8 | 1.14x | 1.39x | 17.9 KB | 17.5 KB | 0.19x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| Effects | SkiaSharp llvmpipe | 55.2 | 72.3 | 87.1 | 1.31x | 1.58x | 17.6 KB | 17.3 KB | 0.34x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | SkiaSharp llvmpipe Readback | 40.9 | 60.8 | 71.8 | 1.49x | 1.76x | 17.6 KB | 17.3 KB | 0.28x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | SDM new | 23.4 | 38.2 | 58.2 | 1.63x | 2.48x | 372.2 KB | 371.4 KB | 1.00x |  |
| LoadResizeSave | SkiaSharp | 14.4 | 25.9 | 36.9 | 1.80x | 2.57x | 6.4 KB | 3.2 KB | 0.64x |  |
| OpacityLayers | SDM new | 79.8 | 106 | 126 | 1.33x | 1.58x | 176.7 KB | 176.4 KB | 1.00x |  |
| OpacityLayers | SkiaSharp | 13.4 | 26.5 | 48.6 | 1.98x | 3.64x | 7.7 KB | 6.7 KB | 0.38x |  |
| OpacityLayers | SkiaSharp VROOOM | 22.3 | 28.4 | 29.7 | 1.27x | 1.33x | 5.6 KB | 6.5 KB | 0.24x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| OpacityLayers | SkiaSharp VROOOM Readback | 19.8 | 25.8 | 26.7 | 1.30x | 1.35x | 6.5 KB | 6.5 KB | 0.21x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| OpacityLayers | SkiaSharp llvmpipe | 35.3 | 47.7 | 54.3 | 1.35x | 1.54x | 6.5 KB | 5.8 KB | 0.43x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | SkiaSharp llvmpipe Readback | 30.9 | 36.5 | 46.2 | 1.18x | 1.50x | 6.5 KB | 6.1 KB | 0.37x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | SDM new | 165 | 205 | 243 | 1.24x | 1.47x | 122.2 KB | 122.1 KB | 1.00x |  |
| WindowFrame | SkiaSharp | 42.8 | 74.8 | 163 | 1.75x | 3.81x | 18.2 KB | 17.4 KB | 0.67x |  |
| WindowFrame | SkiaSharp VROOOM | 76.7 | 114 | 117 | 1.48x | 1.52x | 17.4 KB | 17.3 KB | 0.48x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| WindowFrame | SkiaSharp VROOOM Readback | 52.2 | 80.2 | 102 | 1.54x | 1.96x | 17.6 KB | 17.3 KB | 0.42x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| WindowFrame | SkiaSharp llvmpipe | 91.8 | 129 | 140 | 1.41x | 1.53x | 17.4 KB | 17.3 KB | 0.58x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | SkiaSharp llvmpipe Readback | 59.1 | 91.2 | 93.8 | 1.54x | 1.59x | 17.4 KB | 17.3 KB | 0.39x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | SDM new | 54.1 | 68.2 | 110 | 1.26x | 2.04x | 123.0 KB | 122.4 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp | 10.1 | 23.7 | 43.8 | 2.35x | 4.35x | 19.2 KB | 17.6 KB | 0.40x |  |
| WindowFrame4K | SkiaSharp VROOOM | 36.1 | 63.0 | 62.4 | 1.74x | 1.73x | 17.1 KB | 17.6 KB | 0.57x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| WindowFrame4K | SkiaSharp VROOOM Readback | 21.3 | 34.8 | 44.0 | 1.64x | 2.07x | 18.0 KB | 17.6 KB | 0.40x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| WindowFrame4K | SkiaSharp llvmpipe | 47.6 | 55.3 | 55.5 | 1.16x | 1.17x | 17.7 KB | 17.6 KB | 0.50x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | SkiaSharp llvmpipe Readback | 23.8 | 35.7 | 35.9 | 1.50x | 1.51x | 18.0 KB | 18.0 KB | 0.33x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | SDM new | 49.5 | 54.9 | 139 | 1.11x | 2.82x | 70.1 KB | 69.0 KB | 1.00x |  |
| WindowFrameZoom2 | SkiaSharp | 10.9 | 22.1 | 37.2 | 2.04x | 3.42x | 19.2 KB | 18.2 KB | 0.27x |  |
| WindowFrameZoom2 | SkiaSharp VROOOM | 34.0 | 42.0 | 44.6 | 1.24x | 1.31x | 18.0 KB | 17.6 KB | 0.32x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| WindowFrameZoom2 | SkiaSharp VROOOM Readback | 17.9 | 28.1 | 30.0 | 1.56x | 1.67x | 18.0 KB | 18.0 KB | 0.21x | device: software (VROOOM (Vulkan Rust Out-of-Order Machine, W=64)), Vulkan |
| WindowFrameZoom2 | SkiaSharp llvmpipe | 38.7 | 40.7 | 43.7 | 1.05x | 1.13x | 18.0 KB | 17.6 KB | 0.31x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | SkiaSharp llvmpipe Readback | 20.5 | 28.3 | 32.5 | 1.38x | 1.59x | 18.0 KB | 18.0 KB | 0.23x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 165 | 205 | 243 | 350 | 271 | 62% | 37% | 27% | 10% |
| WindowFrame | SkiaSharp | 42.8 | 74.8 | 163 | 153 | 149 | 87% | 95% | 45% | 22% |
| WindowFrame | SkiaSharp VROOOM | 76.7 | 114 | 117 | 112 | 123 | 74% | 38% | 18% | 10% |
| WindowFrame | SkiaSharp VROOOM Readback | 52.2 | 80.2 | 102 | 85.3 | 93.2 | 77% | 49% | 20% | 11% |
| WindowFrame | SkiaSharp llvmpipe | 91.8 | 129 | 140 | 138 | 126 | 70% | 38% | 19% | 9% |
| WindowFrame | SkiaSharp llvmpipe Readback | 59.1 | 91.2 | 93.8 | 124 | 116 | 77% | 40% | 26% | 12% |
| WindowFrame4K | SDM new | 54.1 | 68.2 | 110 | 126 | 133 | 63% | 51% | 29% | 15% |
| WindowFrame4K | SkiaSharp | 10.1 | 23.7 | 43.8 | 43.2 | 43.7 | 118% | 109% | 54% | 27% |
| WindowFrame4K | SkiaSharp VROOOM | 36.1 | 63.0 | 62.4 | 57.0 | 55.4 | 87% | 43% | 20% | 10% |
| WindowFrame4K | SkiaSharp VROOOM Readback | 21.3 | 34.8 | 44.0 | 41.8 | 32.6 | 82% | 52% | 25% | 10% |
| WindowFrame4K | SkiaSharp llvmpipe | 47.6 | 55.3 | 55.5 | 77.3 | 64.4 | 58% | 29% | 20% | 8% |
| WindowFrame4K | SkiaSharp llvmpipe Readback | 23.8 | 35.7 | 35.9 | 43.7 | 42.5 | 75% | 38% | 23% | 11% |
| WindowFrameZoom2 | SDM new | 49.5 | 54.9 | 139 | 119 | 123 | 55% | 70% | 30% | 16% |
| WindowFrameZoom2 | SkiaSharp | 10.9 | 22.1 | 37.2 | 37.6 | 38.7 | 102% | 86% | 43% | 22% |
| WindowFrameZoom2 | SkiaSharp VROOOM | 34.0 | 42.0 | 44.6 | 44.8 | 41.7 | 62% | 33% | 16% | 8% |
| WindowFrameZoom2 | SkiaSharp VROOOM Readback | 17.9 | 28.1 | 30.0 | 32.1 | 30.4 | 78% | 42% | 22% | 11% |
| WindowFrameZoom2 | SkiaSharp llvmpipe | 38.7 | 40.7 | 43.7 | 55.0 | 51.7 | 53% | 28% | 18% | 8% |
| WindowFrameZoom2 | SkiaSharp llvmpipe Readback | 20.5 | 28.3 | 32.5 | 37.7 | 34.7 | 69% | 40% | 23% | 11% |
| DataGrid | SDM new | 102 | 150 | 189 | 226 | 202 | 74% | 46% | 28% | 12% |
| DataGrid | SkiaSharp | 80.7 | 124 | 206 | 169 | 214 | 77% | 64% | 26% | 17% |
| DataGrid | SkiaSharp VROOOM | 54.8 | 61.1 | 76.2 | 74.5 | 73.3 | 56% | 35% | 17% | 8% |
| DataGrid | SkiaSharp VROOOM Readback | 38.3 | 47.0 | 59.0 | 62.7 | 70.9 | 61% | 39% | 20% | 12% |
| DataGrid | SkiaSharp llvmpipe | 77.1 | 94.8 | 114 | 114 | 112 | 61% | 37% | 18% | 9% |
| DataGrid | SkiaSharp llvmpipe Readback | 56.0 | 72.8 | 89.0 | 102 | 102 | 65% | 40% | 23% | 11% |
| OpacityLayers | SDM new | 79.8 | 106 | 126 | 164 | 170 | 66% | 40% | 26% | 13% |
| OpacityLayers | SkiaSharp | 13.4 | 26.5 | 48.6 | 45.1 | 48.7 | 99% | 91% | 42% | 23% |
| OpacityLayers | SkiaSharp VROOOM | 22.3 | 28.4 | 29.7 | 26.2 | 26.1 | 64% | 33% | 15% | 7% |
| OpacityLayers | SkiaSharp VROOOM Readback | 19.8 | 25.8 | 26.7 | 24.9 | 25.7 | 65% | 34% | 16% | 8% |
| OpacityLayers | SkiaSharp llvmpipe | 35.3 | 47.7 | 54.3 | 55.9 | 57.2 | 68% | 38% | 20% | 10% |
| OpacityLayers | SkiaSharp llvmpipe Readback | 30.9 | 36.5 | 46.2 | 53.5 | 47.0 | 59% | 37% | 22% | 10% |
| Effects | SDM new | 107 | 148 | 255 | 219 | 213 | 69% | 60% | 26% | 12% |
| Effects | SkiaSharp | 39.8 | 70.4 | 121 | 107 | 115 | 89% | 76% | 34% | 18% |
| Effects | SkiaSharp VROOOM | 47.0 | 49.3 | 54.9 | 43.8 | 57.4 | 52% | 29% | 12% | 8% |
| Effects | SkiaSharp VROOOM Readback | 35.2 | 40.0 | 48.8 | 47.5 | 47.9 | 57% | 35% | 17% | 9% |
| Effects | SkiaSharp llvmpipe | 55.2 | 72.3 | 87.1 | 98.5 | 91.1 | 65% | 39% | 22% | 10% |
| Effects | SkiaSharp llvmpipe Readback | 40.9 | 60.8 | 71.8 | 84.1 | 75.1 | 74% | 44% | 26% | 11% |
| DrawScene | SDM new | 184 | 257 | 357 |  |  | 70% | 49% |  |  |
| DrawScene | SkiaSharp | 37.4 | 67.5 | 118 |  |  | 90% | 79% |  |  |
| DrawScene | SkiaSharp VROOOM | 60.9 | 64.4 | 78.1 |  |  | 53% | 32% |  |  |
| DrawScene | SkiaSharp VROOOM Readback | 53.5 | 54.8 | 67.2 |  |  | 51% | 31% |  |  |
| DrawScene | SkiaSharp llvmpipe | 61.8 | 66.6 | 80.1 |  |  | 54% | 32% |  |  |
| DrawScene | SkiaSharp llvmpipe Readback | 56.3 | 66.4 | 77.5 |  |  | 59% | 34% |  |  |
| LoadResizeSave | SDM new | 23.4 | 38.2 | 58.2 |  |  | 81% | 62% |  |  |
| LoadResizeSave | SkiaSharp | 14.4 | 25.9 | 36.9 |  |  | 90% | 64% |  |  |
