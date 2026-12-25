# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; software: llvmpipe (LLVM 20.1.2, 256 bits) (Vulkan)
cpu:      Intel(R) Xeon(R) Processor @ 2.10GHz (4 threads)
runtime:  Microsoft.NETCore.App 10.0.16 (every engine)
commit:   451dafcdd623c4163cea994b5e6c6838bbb329ca
```

## Overview

| Suite | Case | SDM new | ProGPU | ProGPU Readback | SkiaSharp |
|---|---|---:|---:|---:|---:|
| LoadResizeSave | - | 365 ms | 1.80 s (4.94x) |  | 786 ms (2.15x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.3 ms | 68.5 ms (5.16x) |  | 32.2 ms (2.43x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 9.5 ms | 33.5 ms (3.54x) |  | 22.5 ms (2.38x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.9 ms | 38.8 ms (3.57x) |  | 25.7 ms (2.36x) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 17.4 ms | 99.1 ms (5.69x) |  | 49.7 ms (2.86x) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.2 ms | 39.8 ms (3.90x) |  | 25.0 ms (2.46x) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.5 ms | 45.3 ms (3.62x) |  | 28.7 ms (2.29x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 89.1 ms | 539 ms (6.05x) |  | 232 ms (2.61x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 59.7 ms | 235 ms (3.93x) |  | 144 ms (2.41x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 71.1 ms | 272 ms (3.83x) |  | 182 ms (2.56x) |
| JpegEncode | Image=large.jpg, Quality=100 | 176 ms | 895 ms (5.07x) |  | 470 ms (2.66x) |
| JpegEncode | Image=large.jpg, Quality=75 | 115 ms | 431 ms (3.76x) |  | 296 ms (2.58x) |
| JpegEncode | Image=large.jpg, Quality=90 | 141 ms | 515 ms (3.66x) |  | 360 ms (2.56x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.0 ms | 115 ms (5.49x) |  | 53.2 ms (2.54x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 14.3 ms | 58.9 ms (4.12x) |  | 36.7 ms (2.56x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 17.3 ms | 63.1 ms (3.64x) |  | 41.5 ms (2.40x) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.5 ms | 17.8 ms (5.07x) |  | 8.2 ms (2.33x) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.9 ms | 7.3 ms (3.83x) |  | 4.7 ms (2.46x) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.4 ms | 8.6 ms (3.58x) |  | 5.6 ms (2.33x) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 14.7 ms | 82.9 ms (5.63x) |  | 36.7 ms (2.49x) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 9.6 ms | 35.6 ms (3.71x) |  | 22.6 ms (2.36x) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 10.9 ms | 39.5 ms (3.63x) |  | 25.9 ms (2.38x) |
| JpegDecode | - | 202 ms | 1.04 s (5.14x) |  | 337 ms (1.67x) |
| FillPolygon | Case=all-states | 36.1 ms | 193 ms (5.34x) | 447 ms (12.39x) | 67.8 ms (1.88x) |
| FillPolygon | Case=mississippi | 540 us | 5.9 ms (10.97x) | 16.2 ms (30.00x) | 1.1 ms (2.00x) |
| FillPolygon | Case=utah | 525 us | 7.2 ms (13.76x) | 15.5 ms (29.48x) | 793 us (1.51x) |
| DrawText | Case=Decorated | 456 us | 8.5 ms (18.69x) | 13.8 ms (30.18x) | 2.7 ms (5.97x) |
| DrawText | Case=Outlined | 19.0 ms | 219 ms (11.57x) | 248 ms (13.06x) | 43.8 ms (2.31x) |
| DrawText | Case=Plain | 413 us | 6.7 ms (16.16x) | 9.6 ms (23.26x) | 2.3 ms (5.62x) |
| DrawText | Case=RepeatedGlyphs | 385 us | 6.8 ms (17.61x) | 12.0 ms (31.18x) | 3.2 ms (8.27x) |
| DrawShapes | Case=DrawBeziers | 7.4 ms | 9.8 ms (1.32x) | 12.9 ms (1.74x) | 25.6 ms (3.46x) |
| DrawShapes | Case=DrawPolygon | 1.1 ms | 4.5 ms (3.97x) | 8.3 ms (7.31x) | 4.7 ms (4.11x) |
| DrawShapes | Case=EllipseStressTest | 13.8 ms | 43.4 ms (3.14x) | 46.3 ms (3.35x) | 71.8 ms (5.20x) |
| DrawShapes | Case=FillPathGradientBrush | 3.3 ms | 5.9 ms (1.82x) | 12.0 ms (3.71x) | 8.4 ms (2.57x) |
| DrawShapes | Case=FillRectangle | 801 us | 17.0 ms (21.23x) | 22.8 ms (28.44x) | 1.7 ms (2.16x) |
| DrawShapes | Case=FillWithPattern | 285 us | 6.0 ms (21.02x) | 12.2 ms (42.65x) | 13.0 ms (45.63x) |
| MapRender | - | 26.3 ms | 78.7 ms (2.99x) | 91.3 ms (3.47x) | 94.4 ms (3.59x) |
| UiFrame | Case=AnimationTick | 6.0 ms | 95.3 ms (15.97x) | 109 ms (18.22x) | 23.3 ms (3.91x) |
| UiFrame | Case=DataGrid | 7.3 ms | 53.7 ms (7.32x) | 69.6 ms (9.49x) | 10.5 ms (1.44x) |
| UiFrame | Case=DirtyRegion | 263 us | 3.1 ms (11.92x) | 21.0 ms (79.77x) | 636 us (2.42x) |
| UiFrame | Case=Effects | 10.5 ms | 98.9 ms (9.40x) | 137 ms (13.01x) | 24.8 ms (2.36x) |
| UiFrame | Case=OpacityLayers | 12.8 ms | 645 ms (50.26x) | 635 ms (49.43x) | 70.0 ms (5.45x) |
| UiFrame | Case=WindowFrame-1080p | 6.0 ms | 36.3 ms (6.02x) | 54.3 ms (9.01x) | 22.8 ms (3.79x) |
| UiFrame | Case=WindowFrame-4K | 19.5 ms | 90.8 ms (4.66x) | 156 ms (7.99x) | 78.9 ms (4.05x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 7.1 ms | 46.2 ms (6.54x) | 78.3 ms (11.08x) | 37.1 ms (5.25x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 9.2 ms | 64.0 ms (6.95x) | 99.4 ms (10.79x) | 53.1 ms (5.76x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 20.7 ms | 108 ms (5.20x) | 167 ms (8.07x) | 88.9 ms (4.29x) |
| Processing | Case=Crop | 310 us | 14.3 ms (46.26x) | 15.8 ms (51.10x) | 524 us (1.69x) |
| Processing | Case=Resize | 11.4 ms | 12.0 ms (1.06x) | 14.0 ms (1.22x) | 11.2 ms (0.98x) |
| Processing | Case=Rotate | 41.8 ms | 36.1 ms (0.86x) | 69.9 ms (1.67x) | 73.4 ms (1.76x) |
| Processing | Case=Skew | 33.2 ms | 31.7 ms (0.96x) | 54.1 ms (1.63x) | 69.2 ms (2.09x) |
| Throughput | Workers=1, Workload=DataGrid | 7.6 ms | 59.5 ms (7.80x) | 67.6 ms (8.87x) | 12.5 ms (1.64x) |
| Throughput | Workers=1, Workload=DrawScene | 5.1 ms | 16.7 ms (3.26x) | 21.3 ms (4.17x) | 28.0 ms (5.49x) |
| Throughput | Workers=1, Workload=Effects | 9.8 ms | 89.6 ms (9.12x) | 101 ms (10.30x) | 26.1 ms (2.66x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 42.6 ms | 162 ms (3.80x) | 161 ms (3.77x) | 65.5 ms (1.54x) |
| Throughput | Workers=1, Workload=OpacityLayers | 13.3 ms | 581 ms (43.85x) | 545 ms (41.08x) | 72.2 ms (5.44x) |
| Throughput | Workers=1, Workload=WindowFrame | 6.1 ms | 30.7 ms (5.07x) | 50.0 ms (8.26x) | 23.1 ms (3.82x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 16.8 ms | 79.0 ms (4.71x) | 122 ms (7.27x) | 83.8 ms (5.00x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 18.8 ms | 129 ms (6.86x) | 181 ms (9.65x) | 91.4 ms (4.87x) |
| Throughput | Workers=16, Workload=DataGrid | 54.2 ms | 538 ms (9.93x) | 712 ms (13.13x) | 76.6 ms (1.41x) |
| Throughput | Workers=16, Workload=Effects | 77.0 ms | 884 ms (11.47x) | 1.19 s (15.42x) | 112 ms (1.45x) |
| Throughput | Workers=16, Workload=OpacityLayers | 86.8 ms | 7.97 s (91.81x) | 8.20 s (94.54x) | 303 ms (3.50x) |
| Throughput | Workers=16, Workload=WindowFrame | 41.0 ms | 495 ms (12.07x) | 605 ms (14.74x) | 110 ms (2.68x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 112 ms | 1.26 s (11.23x) | 1.73 s (15.49x) | 360 ms (3.22x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 121 ms | 1.43 s (11.79x) | 2.06 s (17.01x) | 367 ms (3.04x) |
| Throughput | Workers=2, Workload=DataGrid | 8.2 ms | 86.9 ms (10.54x) | 98.3 ms (11.92x) | 14.8 ms (1.80x) |
| Throughput | Workers=2, Workload=DrawScene | 6.7 ms | 37.2 ms (5.55x) | 37.4 ms (5.58x) | 33.7 ms (5.02x) |
| Throughput | Workers=2, Workload=Effects | 12.5 ms | 121 ms (9.67x) | 165 ms (13.21x) | 28.5 ms (2.28x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 44.3 ms | 175 ms (3.95x) | 218 ms (4.92x) | 85.3 ms (1.92x) |
| Throughput | Workers=2, Workload=OpacityLayers | 17.8 ms | 1.01 s (56.96x) | 893 ms (50.21x) | 83.9 ms (4.72x) |
| Throughput | Workers=2, Workload=WindowFrame | 6.8 ms | 57.6 ms (8.52x) | 73.5 ms (10.86x) | 25.6 ms (3.78x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 26.7 ms | 132 ms (4.93x) | 194 ms (7.25x) | 84.3 ms (3.15x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 28.6 ms | 203 ms (7.10x) | 251 ms (8.77x) | 102 ms (3.57x) |
| Throughput | Workers=4, Workload=DataGrid | 13.5 ms | 132 ms (9.77x) | 170 ms (12.56x) | 19.1 ms (1.42x) |
| Throughput | Workers=4, Workload=DrawScene | 10.0 ms | 60.1 ms (6.00x) | 70.2 ms (7.02x) | 31.4 ms (3.14x) |
| Throughput | Workers=4, Workload=Effects | 20.4 ms | 207 ms (10.18x) | 273 ms (13.41x) | 32.7 ms (1.60x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 56.2 ms | 248 ms (4.40x) | 231 ms (4.11x) | 96.4 ms (1.72x) |
| Throughput | Workers=4, Workload=OpacityLayers | 17.3 ms | 1.91 s (110.17x) | 2.03 s (117.15x) | 73.9 ms (4.26x) |
| Throughput | Workers=4, Workload=WindowFrame | 13.0 ms | 121 ms (9.27x) | 148 ms (11.38x) | 31.1 ms (2.39x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 29.1 ms | 276 ms (9.50x) | 408 ms (14.03x) | 101 ms (3.48x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 26.5 ms | 414 ms (15.63x) | 533 ms (20.15x) | 104 ms (3.94x) |
| Throughput | Workers=8, Workload=DataGrid | 24.3 ms | 279 ms (11.48x) | 360 ms (14.84x) | 40.8 ms (1.68x) |
| Throughput | Workers=8, Workload=Effects | 33.6 ms | 433 ms (12.89x) | 509 ms (15.14x) | 78.2 ms (2.33x) |
| Throughput | Workers=8, Workload=OpacityLayers | 41.3 ms | 3.89 s (94.08x) | 4.23 s (102.39x) | 163 ms (3.96x) |
| Throughput | Workers=8, Workload=WindowFrame | 27.0 ms | 261 ms (9.69x) | 318 ms (11.80x) | 61.6 ms (2.28x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 51.8 ms | 598 ms (11.56x) | 800 ms (15.45x) | 184 ms (3.55x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 72.6 ms | 800 ms (11.02x) | 969 ms (13.36x) | 206 ms (2.85x) |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 365 ms | 7.9 ms | 66.0 MB | 1.00 |  |
| - | ProGPU | 1.80 s | 15.2 ms | 494.4 MB | 4.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 786 ms | 3.6 ms | 8.6 KB | 2.15 |  |
| - | SkiaSharp TargetSize | 466 ms | 1.8 ms | 12.5 KB | 1.28 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.3 ms | 76.1 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 68.5 ms | 201 us | 3.6 KB | 5.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 32.2 ms | 110 us | 1.4 KB | 2.43 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 9.5 ms | 74.2 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 33.5 ms | 106 us | 1.5 KB | 3.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 22.5 ms | 59.8 us | 344 B | 2.38 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.9 ms | 100 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 38.8 ms | 280 us | 2.6 KB | 3.57 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 25.7 ms | 65.1 us | 1.0 KB | 2.36 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 17.4 ms | 80.4 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 99.1 ms | 553 us | 5.7 KB | 5.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 49.7 ms | 329 us | 1.4 KB | 2.86 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.2 ms | 98.1 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 39.8 ms | 126 us | 2.6 KB | 3.90 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 25.0 ms | 106 us | 1.0 KB | 2.46 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 12.5 ms | 126 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 45.3 ms | 96.0 us | 2.6 KB | 3.62 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 28.7 ms | 108 us | 1.4 KB | 2.29 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 89.1 ms | 407 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 539 ms | 723 us | 5.7 KB | 6.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 232 ms | 1.3 ms | 4.6 KB | 2.61 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 59.7 ms | 348 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 235 ms | 1.7 ms | 5.7 KB | 3.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 144 ms | 715 us | 4.6 KB | 2.41 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 71.1 ms | 314 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 272 ms | 635 us | 5.7 KB | 3.83 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 182 ms | 2.0 ms | 4.6 KB | 2.56 |  |
| Image=large.jpg, Quality=100 | SDM new | 176 ms | 707 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | ProGPU | 895 ms | 4.5 ms | 5.7 KB | 5.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=100 | SkiaSharp | 470 ms | 3.2 ms | 4.6 KB | 2.66 |  |
| Image=large.jpg, Quality=75 | SDM new | 115 ms | 635 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | ProGPU | 431 ms | 946 us | 5.7 KB | 3.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=75 | SkiaSharp | 296 ms | 1.4 ms | 4.6 KB | 2.58 |  |
| Image=large.jpg, Quality=90 | SDM new | 141 ms | 689 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | ProGPU | 515 ms | 1.5 ms | 5.7 KB | 3.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=90 | SkiaSharp | 360 ms | 3.4 ms | 4.6 KB | 2.56 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 21.0 ms | 80.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 115 ms | 340 us | 5.7 KB | 5.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 53.2 ms | 532 us | 1.4 KB | 2.54 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 14.3 ms | 47.4 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 58.9 ms | 1.2 ms | 2.6 KB | 4.12 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 36.7 ms | 163 us | 1.4 KB | 2.56 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 17.3 ms | 60.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 63.1 ms | 186 us | 3.6 KB | 3.64 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 41.5 ms | 179 us | 1.4 KB | 2.40 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.5 ms | 19.7 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 17.8 ms | 82.6 us | 2.1 KB | 5.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 8.2 ms | 26.9 us | 479 B | 2.33 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.9 ms | 6.6 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 7.3 ms | 24.5 us | 1.7 KB | 3.83 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.7 ms | 84.1 us | 434 B | 2.46 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.4 ms | 6.2 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 8.6 ms | 5.6 us | 1.8 KB | 3.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.6 ms | 54.9 us | 479 B | 2.33 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 14.7 ms | 71.1 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 82.9 ms | 1.3 ms | 3.6 KB | 5.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 36.7 ms | 253 us | 1.4 KB | 2.49 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 9.6 ms | 58.1 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 35.6 ms | 121 us | 2.6 KB | 3.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 22.6 ms | 106 us | 961 B | 2.36 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 10.9 ms | 228 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 39.5 ms | 169 us | 2.6 KB | 3.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 25.9 ms | 110 us | 1.0 KB | 2.38 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 202 ms | 1.5 ms | 10.1 MB | 1.00 |  |
| - | ProGPU | 1.04 s | 9.6 ms | 472.8 MB | 5.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 337 ms | 7.2 ms | 1.5 KB | 1.67 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 36.1 ms | 246 us | 0 B | 1.00 |  |
| Case=all-states | ProGPU | 193 ms | 8.9 ms | 43.3 KB | 5.34 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | ProGPU Readback | 447 ms | 11.2 ms | 263.7 MB | 12.39 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | SkiaSharp | 67.8 ms | 342 us | 0 B | 1.88 |  |
| Case=mississippi | SDM new | 540 us | 8.8 us | 16 B | 1.00 |  |
| Case=mississippi | ProGPU | 5.9 ms | 144 us | 3.3 KB | 10.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | ProGPU Readback | 16.2 ms | 814 us | 7.6 MB | 30.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | SkiaSharp | 1.1 ms | 18.5 us | 30 B | 2.00 |  |
| Case=utah | SDM new | 525 us | 5.1 us | 14 B | 1.00 |  |
| Case=utah | ProGPU | 7.2 ms | 297 us | 3.3 KB | 13.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | ProGPU Readback | 15.5 ms | 394 us | 7.6 MB | 29.48 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | SkiaSharp | 793 us | 10.7 us | 22 B | 1.51 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 456 us | 5.3 us | 0 B | 1.00 |  |
| Case=Decorated | ProGPU | 8.5 ms | 547 us | 219.7 KB | 18.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | ProGPU Readback | 13.8 ms | 358 us | 3.9 MB | 30.18 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | SkiaSharp | 2.7 ms | 9.5 us | 4.1 KB | 5.97 |  |
| Case=Outlined | SDM new | 19.0 ms | 97.2 us | 2.2 MB | 1.00 |  |
| Case=Outlined | ProGPU | 219 ms | 8.1 ms | 1.9 MB | 11.57 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | ProGPU Readback | 248 ms | 4.2 ms | 5.6 MB | 13.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | SkiaSharp | 43.8 ms | 313 us | 3.1 KB | 2.31 |  |
| Case=Plain | SDM new | 413 us | 3.3 us | 12 B | 1.00 |  |
| Case=Plain | ProGPU | 6.7 ms | 245 us | 18.2 KB | 16.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | ProGPU Readback | 9.6 ms | 158 us | 3.7 MB | 23.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | SkiaSharp | 2.3 ms | 21.7 us | 4.1 KB | 5.62 |  |
| Case=RepeatedGlyphs | SDM new | 385 us | 3.0 us | 11 B | 1.00 |  |
| Case=RepeatedGlyphs | ProGPU | 6.8 ms | 82.9 us | 18.3 KB | 17.61 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | ProGPU Readback | 12.0 ms | 238 us | 3.7 MB | 31.18 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | SkiaSharp | 3.2 ms | 68.5 us | 4.1 KB | 8.27 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 7.4 ms | 199 us | 0 B | 1.00 |  |
| Case=DrawBeziers | ProGPU | 9.8 ms | 509 us | 134.4 KB | 1.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | ProGPU Readback | 12.9 ms | 324 us | 3.8 MB | 1.74 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | SkiaSharp | 25.6 ms | 184 us | 16.4 KB | 3.46 |  |
| Case=DrawPolygon | SDM new | 1.1 ms | 16.3 us | 28 B | 1.00 |  |
| Case=DrawPolygon | ProGPU | 4.5 ms | 346 us | 48.8 KB | 3.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | ProGPU Readback | 8.3 ms | 630 us | 3.7 MB | 7.31 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | SkiaSharp | 4.7 ms | 56.3 us | 7.1 KB | 4.11 |  |
| Case=EllipseStressTest | SDM new | 13.8 ms | 196 us | 405 B | 1.00 |  |
| Case=EllipseStressTest | ProGPU | 43.4 ms | 1.2 ms | 306.6 KB | 3.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | ProGPU Readback | 46.3 ms | 1.5 ms | 4.0 MB | 3.35 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | SkiaSharp | 71.8 ms | 727 us | 1.8 KB | 5.20 |  |
| Case=FillPathGradientBrush | SDM new | 3.3 ms | 10.5 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | ProGPU | 5.9 ms | 159 us | 5.4 KB | 1.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | ProGPU Readback | 12.0 ms | 729 us | 3.7 MB | 3.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | SkiaSharp | 8.4 ms | 24.2 us | 1.0 KB | 2.57 |  |
| Case=FillRectangle | SDM new | 801 us | 9.2 us | 20 B | 1.00 |  |
| Case=FillRectangle | ProGPU | 17.0 ms | 491 us | 606.9 KB | 21.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | ProGPU Readback | 22.8 ms | 1.1 ms | 4.3 MB | 28.44 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | SkiaSharp | 1.7 ms | 37.6 us | 38 B | 2.16 |  |
| Case=FillWithPattern | SDM new | 285 us | 5.8 us | 415 B | 1.00 |  |
| Case=FillWithPattern | ProGPU | 6.0 ms | 180 us | 3.0 KB | 21.02 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | ProGPU Readback | 12.2 ms | 588 us | 3.7 MB | 42.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | SkiaSharp | 13.0 ms | 23.8 us | 524 B | 45.63 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 26.3 ms | 114 us | 56 B | 1.00 |  |
| - | ProGPU | 78.7 ms | 4.1 ms | 3.3 MB | 2.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | ProGPU Readback | 91.3 ms | 1.9 ms | 26.2 MB | 3.47 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 94.4 ms | 1.2 ms | 88 B | 3.59 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.0 ms | 128 us | 126.8 KB | 1.00 | worst frame 24.70 ms, p99 24.70 ms, over 71 frames |
| Case=AnimationTick | ProGPU | 95.3 ms | 15.6 ms | 254.9 KB | 15.97 | worst frame 189.40 ms, p99 189.40 ms, over 9 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | ProGPU Readback | 109 ms | 17.4 ms | 16.1 MB | 18.22 | worst frame 213.26 ms, p99 213.26 ms, over 9 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | SkiaSharp | 23.3 ms | 177 us | 17.1 KB | 3.91 | worst frame 30.83 ms, p99 30.83 ms, over 54 frames |
| Case=DataGrid | SDM new | 7.3 ms | 40.9 us | 315.4 KB | 1.00 |  |
| Case=DataGrid | ProGPU | 53.7 ms | 2.2 ms | 3.5 MB | 7.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | ProGPU Readback | 69.6 ms | 1.7 ms | 19.3 MB | 9.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | SkiaSharp | 10.5 ms | 108 us | 81.6 KB | 1.44 |  |
| Case=DirtyRegion | SDM new | 263 us | 3.1 us | 22.3 KB | 1.00 |  |
| Case=DirtyRegion | ProGPU | 3.1 ms | 113 us | 56.8 KB | 11.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | ProGPU Readback | 21.0 ms | 569 us | 15.9 MB | 79.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | SkiaSharp | 636 us | 3.4 us | 2.8 KB | 2.42 |  |
| Case=Effects | SDM new | 10.5 ms | 78.5 us | 141.3 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | ProGPU | 98.9 ms | 2.7 ms | 15.3 MB | 9.40 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | ProGPU Readback | 137 ms | 2.4 ms | 31.1 MB | 13.01 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | SkiaSharp | 24.8 ms | 168 us | 17.8 KB | 2.36 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 12.8 ms | 80.1 us | 176.6 KB | 1.00 |  |
| Case=OpacityLayers | ProGPU | 645 ms | 41.9 ms | 2.3 MB | 50.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | ProGPU Readback | 635 ms | 31.3 ms | 18.2 MB | 49.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | SkiaSharp | 70.0 ms | 590 us | 7.7 KB | 5.45 |  |
| Case=WindowFrame-1080p | SDM new | 6.0 ms | 43.5 us | 125.5 KB | 1.00 |  |
| Case=WindowFrame-1080p | ProGPU | 36.3 ms | 1.5 ms | 255.9 KB | 6.02 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | ProGPU Readback | 54.3 ms | 553 us | 16.1 MB | 9.01 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | SkiaSharp | 22.8 ms | 81.2 us | 17.8 KB | 3.79 |  |
| Case=WindowFrame-4K | SDM new | 19.5 ms | 712 us | 126.0 KB | 1.00 |  |
| Case=WindowFrame-4K | ProGPU | 90.8 ms | 5.7 ms | 262.3 KB | 4.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | ProGPU Readback | 156 ms | 4.3 ms | 63.5 MB | 7.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | SkiaSharp | 78.9 ms | 244 us | 19.2 KB | 4.05 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 7.1 ms | 100 us | 129.6 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | ProGPU | 46.2 ms | 1.6 ms | 256.0 KB | 6.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 78.3 ms | 1.7 ms | 25.0 MB | 11.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 37.1 ms | 308 us | 18.2 KB | 5.25 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 9.2 ms | 36.6 us | 130.0 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | ProGPU | 64.0 ms | 1.6 ms | 258.1 KB | 6.95 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 99.4 ms | 4.9 ms | 35.9 MB | 10.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 53.1 ms | 355 us | 18.2 KB | 5.76 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 20.7 ms | 326 us | 69.6 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | ProGPU | 108 ms | 7.7 ms | 258.1 KB | 5.20 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 167 ms | 5.6 ms | 63.5 MB | 8.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 88.9 ms | 332 us | 19.2 KB | 4.29 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 310 us | 3.2 us | 289 B | 1.00 |  |
| Case=Crop | ProGPU | 14.3 ms | 107 us | 10.7 MB | 46.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | ProGPU Readback | 15.8 ms | 199 us | 10.7 MB | 51.10 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | SkiaSharp | 524 us | 17.4 us | 184 B | 1.69 |  |
| Case=Resize | SDM new | 11.4 ms | 123 us | 131.0 KB | 1.00 |  |
| Case=Resize | ProGPU | 12.0 ms | 530 us | 689.2 KB | 1.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | ProGPU Readback | 14.0 ms | 853 us | 2.0 MB | 1.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | SkiaSharp | 11.2 ms | 97.1 us | 453 B | 0.98 |  |
| Case=Rotate | SDM new | 41.8 ms | 236 us | 2.6 KB | 1.00 |  |
| Case=Rotate | ProGPU | 36.1 ms | 1.1 ms | 22.2 MB | 0.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | ProGPU Readback | 69.9 ms | 986 us | 66.7 MB | 1.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | SkiaSharp | 73.4 ms | 470 us | 2.0 KB | 1.76 |  |
| Case=Skew | SDM new | 33.2 ms | 201 us | 2.7 KB | 1.00 |  |
| Case=Skew | ProGPU | 31.7 ms | 1.4 ms | 16.8 MB | 0.96 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | ProGPU Readback | 54.1 ms | 1.2 ms | 50.3 MB | 1.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | SkiaSharp | 69.2 ms | 398 us | 2.0 KB | 2.09 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 7.6 ms | 55.0 us | 315.3 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | ProGPU | 59.5 ms | 2.8 ms | 3.5 MB | 7.80 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | ProGPU Readback | 67.6 ms | 1.6 ms | 19.3 MB | 8.87 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | SkiaSharp | 12.5 ms | 152 us | 81.3 KB | 1.64 |  |
| Workers=1, Workload=DrawScene | SDM new | 5.1 ms | 87.6 us | 200 B | 1.00 |  |
| Workers=1, Workload=DrawScene | ProGPU | 16.7 ms | 630 us | 236.9 KB | 3.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | ProGPU Readback | 21.3 ms | 712 us | 3.9 MB | 4.17 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | SkiaSharp | 28.0 ms | 670 us | 9.3 KB | 5.49 |  |
| Workers=1, Workload=Effects | SDM new | 9.8 ms | 65.0 us | 141.1 KB | 1.00 |  |
| Workers=1, Workload=Effects | ProGPU | 89.6 ms | 2.7 ms | 15.3 MB | 9.12 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | ProGPU Readback | 101 ms | 905 us | 31.1 MB | 10.30 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | SkiaSharp | 26.1 ms | 479 us | 17.8 KB | 2.66 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 42.6 ms | 319 us | 372.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | ProGPU | 162 ms | 3.3 ms | 57.4 MB | 3.80 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 161 ms | 828 us | 57.4 MB | 3.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 65.5 ms | 418 us | 4.3 KB | 1.54 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 13.3 ms | 255 us | 176.6 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | ProGPU | 581 ms | 25.5 ms | 2.3 MB | 43.85 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 545 ms | 19.1 ms | 18.2 MB | 41.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 72.2 ms | 1.6 ms | 7.7 KB | 5.44 |  |
| Workers=1, Workload=WindowFrame | SDM new | 6.1 ms | 89.4 us | 125.5 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | ProGPU | 30.7 ms | 846 us | 255.8 KB | 5.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 50.0 ms | 1.4 ms | 16.1 MB | 8.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | SkiaSharp | 23.1 ms | 45.9 us | 17.8 KB | 3.82 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 16.8 ms | 969 us | 126.8 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | ProGPU | 79.0 ms | 4.0 ms | 257.8 KB | 4.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 122 ms | 1.8 ms | 63.5 MB | 7.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 83.8 ms | 1.3 ms | 19.2 KB | 5.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 18.8 ms | 1.1 ms | 69.6 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 129 ms | 4.4 ms | 257.9 KB | 6.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 181 ms | 8.0 ms | 63.5 MB | 9.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 91.4 ms | 1.0 ms | 21.3 KB | 4.87 |  |
| Workers=16, Workload=DataGrid | SDM new | 54.2 ms | 1.8 ms | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | ProGPU | 538 ms | 5.5 ms | 55.4 MB | 9.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | ProGPU Readback | 712 ms | 27.7 ms | 308.5 MB | 13.13 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | SkiaSharp | 76.6 ms | 4.2 ms | 1.3 MB | 1.41 |  |
| Workers=16, Workload=Effects | SDM new | 77.0 ms | 8.2 ms | 2.1 MB | 1.00 |  |
| Workers=16, Workload=Effects | ProGPU | 884 ms | 34.5 ms | 244.1 MB | 11.47 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | ProGPU Readback | 1.19 s | 64.8 ms | 497.2 MB | 15.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | SkiaSharp | 112 ms | 2.5 ms | 278.3 KB | 1.45 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 86.8 ms | 11.3 ms | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | ProGPU | 7.97 s | 92.1 ms | 37.2 MB | 91.81 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 8.20 s | 234 ms | 290.4 MB | 94.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 303 ms | 5.0 ms | 94.2 KB | 3.50 |  |
| Workers=16, Workload=WindowFrame | SDM new | 41.0 ms | 3.4 ms | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | ProGPU | 495 ms | 5.4 ms | 4.0 MB | 12.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 605 ms | 15.2 ms | 257.1 MB | 14.74 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | SkiaSharp | 110 ms | 1.7 ms | 278.0 KB | 2.68 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 112 ms | 12.2 ms | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | ProGPU | 1.26 s | 3.1 ms | 4.0 MB | 11.23 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 1.73 s | 49.2 ms | 1016.5 MB | 15.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 360 ms | 6.5 ms | 278.0 KB | 3.22 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 121 ms | 8.2 ms | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 1.43 s | 31.5 ms | 4.0 MB | 11.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 2.06 s | 52.2 ms | 1016.5 MB | 17.01 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 367 ms | 1.1 ms | 278.0 KB | 3.04 |  |
| Workers=2, Workload=DataGrid | SDM new | 8.2 ms | 319 us | 630.5 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | ProGPU | 86.9 ms | 4.5 ms | 6.9 MB | 10.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | ProGPU Readback | 98.3 ms | 1.4 ms | 38.6 MB | 11.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | SkiaSharp | 14.8 ms | 724 us | 162.9 KB | 1.80 |  |
| Workers=2, Workload=DrawScene | SDM new | 6.7 ms | 86.4 us | 188 B | 1.00 |  |
| Workers=2, Workload=DrawScene | ProGPU | 37.2 ms | 2.5 ms | 474.3 KB | 5.55 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | ProGPU Readback | 37.4 ms | 1.2 ms | 7.8 MB | 5.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | SkiaSharp | 33.7 ms | 2.8 ms | 17.5 KB | 5.02 |  |
| Workers=2, Workload=Effects | SDM new | 12.5 ms | 260 us | 271.5 KB | 1.00 |  |
| Workers=2, Workload=Effects | ProGPU | 121 ms | 1.1 ms | 30.5 MB | 9.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | ProGPU Readback | 165 ms | 10.5 ms | 62.2 MB | 13.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | SkiaSharp | 28.5 ms | 1.8 ms | 35.2 KB | 2.28 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 44.3 ms | 1.2 ms | 743.1 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | ProGPU | 175 ms | 1.8 ms | 114.8 MB | 3.95 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 218 ms | 13.8 ms | 114.8 MB | 4.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 85.3 ms | 9.1 ms | 6.4 KB | 1.92 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 17.8 ms | 1.2 ms | 353.1 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | ProGPU | 1.01 s | 17.3 ms | 4.7 MB | 56.96 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 893 ms | 32.6 ms | 36.3 MB | 50.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 83.9 ms | 3.2 ms | 13.4 KB | 4.72 |  |
| Workers=2, Workload=WindowFrame | SDM new | 6.8 ms | 480 us | 250.8 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | ProGPU | 57.6 ms | 891 us | 509.6 KB | 8.52 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 73.5 ms | 1.1 ms | 32.1 MB | 10.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | SkiaSharp | 25.6 ms | 516 us | 34.9 KB | 3.78 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 26.7 ms | 1.6 ms | 251.6 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | ProGPU | 132 ms | 1.6 ms | 515.7 KB | 4.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 194 ms | 1.1 ms | 127.1 MB | 7.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 84.3 ms | 992 us | 36.3 KB | 3.15 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 28.6 ms | 3.5 ms | 138.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 203 ms | 6.1 ms | 515.8 KB | 7.10 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 251 ms | 5.5 ms | 127.1 MB | 8.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 102 ms | 3.9 ms | 36.3 KB | 3.57 |  |
| Workers=4, Workload=DataGrid | SDM new | 13.5 ms | 2.1 ms | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | ProGPU | 132 ms | 2.1 ms | 13.8 MB | 9.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | ProGPU Readback | 170 ms | 3.2 ms | 77.1 MB | 12.56 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | SkiaSharp | 19.1 ms | 328 us | 325.7 KB | 1.42 |  |
| Workers=4, Workload=DrawScene | SDM new | 10.0 ms | 510 us | 316 B | 1.00 |  |
| Workers=4, Workload=DrawScene | ProGPU | 60.1 ms | 2.2 ms | 946.6 KB | 6.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | ProGPU Readback | 70.2 ms | 2.1 ms | 15.6 MB | 7.02 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | SkiaSharp | 31.4 ms | 823 us | 34.2 KB | 3.14 |  |
| Workers=4, Workload=Effects | SDM new | 20.4 ms | 1.7 ms | 533.1 KB | 1.00 |  |
| Workers=4, Workload=Effects | ProGPU | 207 ms | 1.3 ms | 61.0 MB | 10.18 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | ProGPU Readback | 273 ms | 5.1 ms | 124.3 MB | 13.41 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | SkiaSharp | 32.7 ms | 3.0 ms | 69.3 KB | 1.60 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 56.2 ms | 768 us | 1.4 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | ProGPU | 248 ms | 10.4 ms | 229.6 MB | 4.40 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 231 ms | 7.4 ms | 229.6 MB | 4.11 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 96.4 ms | 11.2 ms | 10.7 KB | 1.72 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 17.3 ms | 1.1 ms | 705.0 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | ProGPU | 1.91 s | 96.7 ms | 9.3 MB | 110.17 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 2.03 s | 146 ms | 72.6 MB | 117.15 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 73.9 ms | 1.1 ms | 24.6 KB | 4.26 |  |
| Workers=4, Workload=WindowFrame | SDM new | 13.0 ms | 1.0 ms | 501.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | ProGPU | 121 ms | 3.8 ms | 1023.5 KB | 9.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 148 ms | 3.8 ms | 64.3 MB | 11.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | SkiaSharp | 31.1 ms | 1.4 ms | 69.1 KB | 2.39 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 29.1 ms | 1.7 ms | 502.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | ProGPU | 276 ms | 6.5 ms | 1023.5 KB | 9.50 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 408 ms | 23.1 ms | 254.1 MB | 14.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 101 ms | 5.3 ms | 70.5 KB | 3.48 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 26.5 ms | 1.9 ms | 276.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 414 ms | 28.2 ms | 1023.8 KB | 15.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 533 ms | 26.9 ms | 254.1 MB | 20.15 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 104 ms | 3.0 ms | 72.7 KB | 3.94 |  |
| Workers=8, Workload=DataGrid | SDM new | 24.3 ms | 1.5 ms | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | ProGPU | 279 ms | 10.5 ms | 27.7 MB | 11.48 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | ProGPU Readback | 360 ms | 8.8 ms | 154.2 MB | 14.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | SkiaSharp | 40.8 ms | 1.7 ms | 651.1 KB | 1.68 |  |
| Workers=8, Workload=Effects | SDM new | 33.6 ms | 836 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | ProGPU | 433 ms | 13.0 ms | 122.0 MB | 12.89 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | ProGPU Readback | 509 ms | 6.9 ms | 248.6 MB | 15.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | SkiaSharp | 78.2 ms | 10.1 ms | 138.8 KB | 2.33 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 41.3 ms | 3.8 ms | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | ProGPU | 3.89 s | 177 ms | 18.6 MB | 94.08 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 4.23 s | 190 ms | 145.2 MB | 102.39 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 163 ms | 5.7 ms | 49.2 KB | 3.96 |  |
| Workers=8, Workload=WindowFrame | SDM new | 27.0 ms | 822 us | 1003.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | ProGPU | 261 ms | 5.9 ms | 2.0 MB | 9.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 318 ms | 7.0 ms | 128.6 MB | 11.80 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | SkiaSharp | 61.6 ms | 980 us | 137.9 KB | 2.28 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 51.8 ms | 4.0 ms | 1002.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | ProGPU | 598 ms | 36.8 ms | 2.0 MB | 11.56 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 800 ms | 31.2 ms | 508.3 MB | 15.45 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 184 ms | 8.7 ms | 141.1 KB | 3.55 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 72.6 ms | 3.5 ms | 552.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 800 ms | 18.2 ms | 2.0 MB | 11.02 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 969 ms | 51.8 ms | 508.3 MB | 13.36 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 206 ms | 1.9 ms | 141.1 KB | 2.85 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 131 | 242 | 296 | 1.85x | 2.26x | 315.3 KB | 315.6 KB | 1.00x |  |
| DataGrid | ProGPU | 16.8 | 23.0 | 30.3 | 1.37x | 1.80x | 3.5 MB | 3.5 MB | 0.10x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | ProGPU Readback | 14.8 | 20.3 | 23.6 | 1.38x | 1.59x | 19.3 MB | 19.3 MB | 0.08x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | SkiaSharp | 79.8 | 135 | 209 | 1.69x | 2.62x | 81.3 KB | 81.4 KB | 0.71x |  |
| DrawScene | SDM new | 196 | 298 | 400 | 1.52x | 2.04x | 200 B | 79 B | 1.00x |  |
| DrawScene | ProGPU | 60.0 | 53.7 | 66.6 | 0.89x | 1.11x | 236.9 KB | 236.7 KB | 0.17x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | ProGPU Readback | 46.9 | 53.4 | 57.0 | 1.14x | 1.22x | 3.9 MB | 3.9 MB | 0.14x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | SkiaSharp | 35.7 | 59.3 | 127 | 1.66x | 3.56x | 9.3 KB | 8.5 KB | 0.32x |  |
| Effects | SDM new | 102 | 160 | 196 | 1.57x | 1.93x | 141.1 KB | 133.3 KB | 1.00x |  |
| Effects | ProGPU | 11.2 | 16.6 | 19.3 | 1.48x | 1.73x | 15.3 MB | 15.3 MB | 0.10x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | ProGPU Readback | 9.9 | 12.1 | 14.6 | 1.23x | 1.48x | 31.1 MB | 31.1 MB | 0.07x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | SkiaSharp | 38.3 | 70.2 | 122 | 1.83x | 3.20x | 17.8 KB | 17.3 KB | 0.62x |  |
| LoadResizeSave | SDM new | 23.5 | 45.1 | 71.1 | 1.92x | 3.03x | 372.3 KB | 371.2 KB | 1.00x |  |
| LoadResizeSave | ProGPU | 6.2 | 11.4 | 16.2 | 1.85x | 2.62x | 57.4 MB | 57.4 MB | 0.23x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | ProGPU Readback | 6.2 | 9.2 | 17.3 | 1.47x | 2.78x | 57.4 MB | 57.4 MB | 0.24x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | SkiaSharp | 15.3 | 23.5 | 41.5 | 1.54x | 2.72x | 4.3 KB | 2.7 KB | 0.58x |  |
| OpacityLayers | SDM new | 75.4 | 112 | 231 | 1.49x | 3.06x | 176.6 KB | 176.3 KB | 1.00x |  |
| OpacityLayers | ProGPU | 1.7 | 2.0 | 2.1 | 1.15x | 1.22x | 2.3 MB | 2.3 MB | 0.01x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | ProGPU Readback | 1.8 | 2.2 | 2.0 | 1.22x | 1.07x | 18.2 MB | 18.1 MB | 0.01x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | SkiaSharp | 13.9 | 23.8 | 54.1 | 1.72x | 3.91x | 7.7 KB | 6.2 KB | 0.23x |  |
| WindowFrame | SDM new | 165 | 296 | 307 | 1.79x | 1.86x | 125.5 KB | 125.4 KB | 1.00x |  |
| WindowFrame | ProGPU | 32.6 | 34.7 | 33.1 | 1.07x | 1.02x | 255.8 KB | 255.9 KB | 0.11x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | ProGPU Readback | 20.0 | 27.2 | 27.0 | 1.36x | 1.35x | 16.1 MB | 16.1 MB | 0.09x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | SkiaSharp | 43.3 | 78.1 | 129 | 1.81x | 2.97x | 17.8 KB | 17.3 KB | 0.42x |  |
| WindowFrame4K | SDM new | 59.6 | 74.8 | 138 | 1.26x | 2.31x | 126.8 KB | 125.5 KB | 1.00x |  |
| WindowFrame4K | ProGPU | 12.7 | 15.2 | 14.5 | 1.20x | 1.14x | 257.8 KB | 255.9 KB | 0.11x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | ProGPU Readback | 8.2 | 10.3 | 9.8 | 1.26x | 1.20x | 63.5 MB | 63.5 MB | 0.07x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | SkiaSharp | 11.9 | 23.7 | 39.5 | 1.99x | 3.31x | 19.2 KB | 17.6 KB | 0.29x |  |
| WindowFrameZoom2 | SDM new | 53.3 | 69.9 | 151 | 1.31x | 2.84x | 69.6 KB | 69.0 KB | 1.00x |  |
| WindowFrameZoom2 | ProGPU | 7.8 | 9.8 | 9.7 | 1.27x | 1.24x | 257.9 KB | 256.0 KB | 0.06x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | ProGPU Readback | 5.5 | 8.0 | 7.5 | 1.44x | 1.36x | 63.5 MB | 63.5 MB | 0.05x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | SkiaSharp | 10.9 | 19.6 | 38.3 | 1.79x | 3.51x | 21.3 KB | 18.2 KB | 0.25x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 165 | 296 | 307 | 297 | 390 | 90% | 46% | 22% | 15% |
| WindowFrame | ProGPU | 32.6 | 34.7 | 33.1 | 30.6 | 32.3 | 53% | 25% | 12% | 6% |
| WindowFrame | ProGPU Readback | 20.0 | 27.2 | 27.0 | 25.1 | 26.5 | 68% | 34% | 16% | 8% |
| WindowFrame | SkiaSharp | 43.3 | 78.1 | 129 | 130 | 145 | 90% | 74% | 38% | 21% |
| WindowFrame4K | SDM new | 59.6 | 74.8 | 138 | 154 | 143 | 63% | 58% | 32% | 15% |
| WindowFrame4K | ProGPU | 12.7 | 15.2 | 14.5 | 13.4 | 12.7 | 60% | 29% | 13% | 6% |
| WindowFrame4K | ProGPU Readback | 8.2 | 10.3 | 9.8 | 10.0 | 9.2 | 63% | 30% | 15% | 7% |
| WindowFrame4K | SkiaSharp | 11.9 | 23.7 | 39.5 | 43.5 | 44.4 | 99% | 83% | 46% | 23% |
| WindowFrameZoom2 | SDM new | 53.3 | 69.9 | 151 | 110 | 132 | 66% | 71% | 26% | 16% |
| WindowFrameZoom2 | ProGPU | 7.8 | 9.8 | 9.7 | 10.0 | 11.2 | 63% | 31% | 16% | 9% |
| WindowFrameZoom2 | ProGPU Readback | 5.5 | 8.0 | 7.5 | 8.3 | 7.8 | 72% | 34% | 19% | 9% |
| WindowFrameZoom2 | SkiaSharp | 10.9 | 19.6 | 38.3 | 38.8 | 43.6 | 89% | 88% | 44% | 25% |
| DataGrid | SDM new | 131 | 242 | 296 | 329 | 295 | 92% | 56% | 31% | 14% |
| DataGrid | ProGPU | 16.8 | 23.0 | 30.3 | 28.7 | 29.7 | 68% | 45% | 21% | 11% |
| DataGrid | ProGPU Readback | 14.8 | 20.3 | 23.6 | 22.2 | 22.5 | 69% | 40% | 19% | 9% |
| DataGrid | SkiaSharp | 79.8 | 135 | 209 | 196 | 209 | 85% | 65% | 31% | 16% |
| OpacityLayers | SDM new | 75.4 | 112 | 231 | 194 | 184 | 75% | 77% | 32% | 15% |
| OpacityLayers | ProGPU | 1.7 | 2.0 | 2.1 | 2.1 | 2.0 | 57% | 30% | 15% | 7% |
| OpacityLayers | ProGPU Readback | 1.8 | 2.2 | 2.0 | 1.9 | 2.0 | 61% | 27% | 13% | 7% |
| OpacityLayers | SkiaSharp | 13.9 | 23.8 | 54.1 | 48.9 | 52.7 | 86% | 98% | 44% | 24% |
| Effects | SDM new | 102 | 160 | 196 | 238 | 208 | 79% | 48% | 29% | 13% |
| Effects | ProGPU | 11.2 | 16.6 | 19.3 | 18.5 | 18.1 | 74% | 43% | 21% | 10% |
| Effects | ProGPU Readback | 9.9 | 12.1 | 14.6 | 15.7 | 13.5 | 61% | 37% | 20% | 9% |
| Effects | SkiaSharp | 38.3 | 70.2 | 122 | 102 | 143 | 92% | 80% | 33% | 23% |
| DrawScene | SDM new | 196 | 298 | 400 |  |  | 76% | 51% |  |  |
| DrawScene | ProGPU | 60.0 | 53.7 | 66.6 |  |  | 45% | 28% |  |  |
| DrawScene | ProGPU Readback | 46.9 | 53.4 | 57.0 |  |  | 57% | 30% |  |  |
| DrawScene | SkiaSharp | 35.7 | 59.3 | 127 |  |  | 83% | 89% |  |  |
| LoadResizeSave | SDM new | 23.5 | 45.1 | 71.1 |  |  | 96% | 76% |  |  |
| LoadResizeSave | ProGPU | 6.2 | 11.4 | 16.2 |  |  | 92% | 65% |  |  |
| LoadResizeSave | ProGPU Readback | 6.2 | 9.2 | 17.3 |  |  | 74% | 69% |  |  |
| LoadResizeSave | SkiaSharp | 15.3 | 23.5 | 41.5 |  |  | 77% | 68% |  |  |
