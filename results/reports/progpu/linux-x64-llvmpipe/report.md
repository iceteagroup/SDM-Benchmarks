# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; software: llvmpipe (LLVM 20.1.2, 256 bits) (Vulkan)
cpu:      Intel(R) Xeon(R) Processor @ 2.10GHz (4 threads)
runtime:  Microsoft.NETCore.App 10.0.16 (every engine)
commit:   9dcc902fcfb711ea405162949773c5fda2829975
```

## Overview

| Suite | Case | SDM new | ProGPU | ProGPU Readback | SkiaSharp |
|---|---|---:|---:|---:|---:|
| LoadResizeSave | - | 343 ms | 1.83 s (5.34x) |  | 795 ms (2.32x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.2 ms | 69.8 ms (5.27x) |  | 32.6 ms (2.46x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 9.7 ms | 33.7 ms (3.49x) |  | 23.1 ms (2.39x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.5 ms | 38.0 ms (3.62x) |  | 25.7 ms (2.45x) |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 17.9 ms | 99.0 ms (5.53x) |  | 49.0 ms (2.74x) |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.1 ms | 39.4 ms (3.88x) |  | 24.9 ms (2.46x) |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.5 ms | 45.6 ms (3.65x) |  | 30.0 ms (2.40x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 89.3 ms | 536 ms (6.00x) |  | 232 ms (2.60x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 60.9 ms | 245 ms (4.02x) |  | 148 ms (2.43x) |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 71.0 ms | 275 ms (3.88x) |  | 179 ms (2.53x) |
| JpegEncode | Image=large.jpg, Quality=100 | 181 ms | 916 ms (5.07x) |  | 446 ms (2.47x) |
| JpegEncode | Image=large.jpg, Quality=75 | 120 ms | 439 ms (3.67x) |  | 282 ms (2.36x) |
| JpegEncode | Image=large.jpg, Quality=90 | 145 ms | 518 ms (3.56x) |  | 344 ms (2.37x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.1 ms | 117 ms (5.55x) |  | 52.8 ms (2.50x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 13.8 ms | 55.3 ms (4.01x) |  | 36.3 ms (2.63x) |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 17.1 ms | 63.9 ms (3.73x) |  | 41.9 ms (2.44x) |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.6 ms | 17.9 ms (4.96x) |  | 8.1 ms (2.25x) |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.0 ms | 7.5 ms (3.77x) |  | 4.5 ms (2.29x) |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.5 ms | 8.8 ms (3.52x) |  | 5.4 ms (2.16x) |
| JpegEncode | Image=ycck.jpg, Quality=100 | 15.2 ms | 81.2 ms (5.34x) |  | 36.4 ms (2.40x) |
| JpegEncode | Image=ycck.jpg, Quality=75 | 9.9 ms | 35.4 ms (3.58x) |  | 22.9 ms (2.31x) |
| JpegEncode | Image=ycck.jpg, Quality=90 | 10.8 ms | 40.6 ms (3.76x) |  | 25.5 ms (2.36x) |
| JpegDecode | - | 203 ms | 1.03 s (5.06x) |  | 321 ms (1.58x) |
| FillPolygon | Case=all-states | 38.0 ms | 166 ms (4.36x) | 509 ms (13.38x) | 69.0 ms (1.81x) |
| FillPolygon | Case=mississippi | 568 us | 8.9 ms (15.58x) | 17.1 ms (30.07x) | 1.0 ms (1.80x) |
| FillPolygon | Case=utah | 579 us | 9.4 ms (16.29x) | 19.3 ms (33.38x) | 809 us (1.40x) |
| DrawText | Case=Decorated | 449 us | 12.6 ms (28.05x) | 12.6 ms (27.97x) | 2.8 ms (6.28x) |
| DrawText | Case=Outlined | 18.3 ms | 217 ms (11.89x) | 234 ms (12.79x) | 43.0 ms (2.35x) |
| DrawText | Case=Plain | 414 us | 7.6 ms (18.46x) | 9.6 ms (23.32x) | 2.2 ms (5.38x) |
| DrawText | Case=RepeatedGlyphs | 398 us | 7.1 ms (17.87x) | 10.4 ms (26.04x) | 3.0 ms (7.49x) |
| DrawShapes | Case=DrawBeziers | 6.7 ms | 8.5 ms (1.27x) | 10.8 ms (1.61x) | 24.2 ms (3.60x) |
| DrawShapes | Case=DrawPolygon | 1.2 ms | 5.4 ms (4.68x) | 6.8 ms (5.83x) | 4.6 ms (4.00x) |
| DrawShapes | Case=EllipseStressTest | 13.3 ms | 39.0 ms (2.93x) | 38.8 ms (2.92x) | 68.4 ms (5.14x) |
| DrawShapes | Case=FillPathGradientBrush | 3.2 ms | 6.9 ms (2.16x) | 9.6 ms (3.00x) | 7.9 ms (2.47x) |
| DrawShapes | Case=FillRectangle | 707 us | 15.6 ms (22.05x) | 21.0 ms (29.65x) | 1.5 ms (2.16x) |
| DrawShapes | Case=FillWithPattern | 288 us | 7.4 ms (25.59x) | 10.4 ms (36.12x) | 12.6 ms (43.72x) |
| MapRender | - | 24.0 ms | 71.4 ms (2.97x) | 82.6 ms (3.44x) | 90.9 ms (3.78x) |
| UiFrame | Case=AnimationTick | 5.8 ms | 76.6 ms (13.25x) | 118 ms (20.45x) | 22.9 ms (3.96x) |
| UiFrame | Case=DataGrid | 7.1 ms | 43.6 ms (6.15x) | 59.8 ms (8.43x) | 11.1 ms (1.56x) |
| UiFrame | Case=DirtyRegion | 253 us | 3.4 ms (13.31x) | 21.0 ms (83.02x) | 626 us (2.47x) |
| UiFrame | Case=Effects | 10.0 ms | 101 ms (10.08x) | 106 ms (10.61x) | 25.1 ms (2.50x) |
| UiFrame | Case=OpacityLayers | 13.2 ms | 548 ms (41.35x) | 542 ms (40.93x) | 71.8 ms (5.42x) |
| UiFrame | Case=WindowFrame-1080p | 5.5 ms | 37.5 ms (6.84x) | 49.9 ms (9.11x) | 22.3 ms (4.08x) |
| UiFrame | Case=WindowFrame-4K | 15.8 ms | 74.2 ms (4.69x) | 139 ms (8.80x) | 80.0 ms (5.05x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.5 ms | 49.4 ms (7.57x) | 68.0 ms (10.42x) | 37.0 ms (5.68x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.8 ms | 60.1 ms (6.85x) | 97.4 ms (11.10x) | 51.5 ms (5.88x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 18.1 ms | 94.8 ms (5.24x) | 152 ms (8.42x) | 88.1 ms (4.87x) |
| Processing | Case=Crop | 295 us | 13.4 ms (45.46x) | 13.5 ms (45.75x) | 495 us (1.68x) |
| Processing | Case=Resize | 10.7 ms | 10.5 ms (0.98x) | 11.7 ms (1.09x) | 10.2 ms (0.95x) |
| Processing | Case=Rotate | 40.5 ms | 31.3 ms (0.77x) | 68.6 ms (1.69x) | 72.7 ms (1.79x) |
| Processing | Case=Skew | 33.1 ms | 27.3 ms (0.82x) | 56.3 ms (1.70x) | 65.5 ms (1.98x) |
| Throughput | Workers=1, Workload=DataGrid | 10.5 ms | 51.3 ms (4.91x) | 70.8 ms (6.78x) | 11.4 ms (1.09x) |
| Throughput | Workers=1, Workload=DrawScene | 5.3 ms | 22.3 ms (4.17x) | 25.1 ms (4.71x) | 27.4 ms (5.13x) |
| Throughput | Workers=1, Workload=Effects | 12.3 ms | 97.2 ms (7.91x) | 104 ms (8.42x) | 24.6 ms (2.00x) |
| Throughput | Workers=1, Workload=LoadResizeSave | 44.8 ms | 161 ms (3.59x) | 165 ms (3.67x) | 65.2 ms (1.45x) |
| Throughput | Workers=1, Workload=OpacityLayers | 13.4 ms | 531 ms (39.73x) | 553 ms (41.37x) | 69.9 ms (5.23x) |
| Throughput | Workers=1, Workload=WindowFrame | 6.4 ms | 36.5 ms (5.71x) | 46.2 ms (7.22x) | 22.6 ms (3.53x) |
| Throughput | Workers=1, Workload=WindowFrame4K | 21.1 ms | 74.1 ms (3.52x) | 120 ms (5.67x) | 80.9 ms (3.84x) |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 24.0 ms | 95.0 ms (3.96x) | 159 ms (6.60x) | 89.2 ms (3.72x) |
| Throughput | Workers=16, Workload=DataGrid | 73.6 ms | 580 ms (7.89x) | 589 ms (8.00x) | 77.2 ms (1.05x) |
| Throughput | Workers=16, Workload=Effects | 95.1 ms | 946 ms (9.94x) | 1.13 s (11.91x) | 125 ms (1.32x) |
| Throughput | Workers=16, Workload=OpacityLayers | 87.8 ms | 7.59 s (86.49x) | 8.08 s (91.96x) | 362 ms (4.12x) |
| Throughput | Workers=16, Workload=WindowFrame | 56.1 ms | 554 ms (9.88x) | 667 ms (11.90x) | 112 ms (1.99x) |
| Throughput | Workers=16, Workload=WindowFrame4K | 126 ms | 1.18 s (9.40x) | 1.50 s (11.92x) | 363 ms (2.89x) |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 157 ms | 1.53 s (9.78x) | 1.76 s (11.25x) | 428 ms (2.73x) |
| Throughput | Workers=2, Workload=DataGrid | 13.9 ms | 76.9 ms (5.55x) | 95.1 ms (6.86x) | 13.5 ms (0.97x) |
| Throughput | Workers=2, Workload=DrawScene | 6.6 ms | 36.6 ms (5.52x) | 47.8 ms (7.20x) | 27.5 ms (4.14x) |
| Throughput | Workers=2, Workload=Effects | 13.9 ms | 161 ms (11.64x) | 185 ms (13.33x) | 27.7 ms (2.00x) |
| Throughput | Workers=2, Workload=LoadResizeSave | 48.8 ms | 198 ms (4.06x) | 183 ms (3.76x) | 80.0 ms (1.64x) |
| Throughput | Workers=2, Workload=OpacityLayers | 15.9 ms | 963 ms (60.54x) | 1.04 s (65.38x) | 77.8 ms (4.89x) |
| Throughput | Workers=2, Workload=WindowFrame | 8.0 ms | 68.8 ms (8.57x) | 88.6 ms (11.05x) | 23.9 ms (2.98x) |
| Throughput | Workers=2, Workload=WindowFrame4K | 22.2 ms | 151 ms (6.83x) | 206 ms (9.29x) | 86.4 ms (3.90x) |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 30.4 ms | 202 ms (6.66x) | 271 ms (8.93x) | 98.9 ms (3.26x) |
| Throughput | Workers=4, Workload=DataGrid | 14.4 ms | 167 ms (11.61x) | 184 ms (12.83x) | 19.3 ms (1.35x) |
| Throughput | Workers=4, Workload=DrawScene | 7.3 ms | 62.7 ms (8.64x) | 74.4 ms (10.27x) | 28.5 ms (3.94x) |
| Throughput | Workers=4, Workload=Effects | 23.4 ms | 259 ms (11.07x) | 280 ms (11.97x) | 31.3 ms (1.34x) |
| Throughput | Workers=4, Workload=LoadResizeSave | 57.1 ms | 216 ms (3.78x) | 265 ms (4.64x) | 86.9 ms (1.52x) |
| Throughput | Workers=4, Workload=OpacityLayers | 17.2 ms | 1.92 s (111.63x) | 2.05 s (118.79x) | 75.8 ms (4.40x) |
| Throughput | Workers=4, Workload=WindowFrame | 12.6 ms | 134 ms (10.65x) | 148 ms (11.73x) | 27.0 ms (2.15x) |
| Throughput | Workers=4, Workload=WindowFrame4K | 30.5 ms | 295 ms (9.67x) | 376 ms (12.32x) | 85.6 ms (2.81x) |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 33.6 ms | 375 ms (11.15x) | 444 ms (13.21x) | 107 ms (3.18x) |
| Throughput | Workers=8, Workload=DataGrid | 31.2 ms | 278 ms (8.91x) | 307 ms (9.85x) | 42.7 ms (1.37x) |
| Throughput | Workers=8, Workload=Effects | 42.3 ms | 457 ms (10.82x) | 595 ms (14.09x) | 71.5 ms (1.69x) |
| Throughput | Workers=8, Workload=OpacityLayers | 47.5 ms | 3.73 s (78.53x) | 3.94 s (83.07x) | 165 ms (3.48x) |
| Throughput | Workers=8, Workload=WindowFrame | 22.0 ms | 254 ms (11.58x) | 286 ms (13.03x) | 65.9 ms (3.00x) |
| Throughput | Workers=8, Workload=WindowFrame4K | 62.7 ms | 604 ms (9.63x) | 778 ms (12.40x) | 192 ms (3.06x) |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 60.6 ms | 703 ms (11.60x) | 953 ms (15.71x) | 213 ms (3.52x) |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 343 ms | 1.4 ms | 66.0 MB | 1.00 |  |
| - | ProGPU | 1.83 s | 16.5 ms | 494.4 MB | 5.34 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 795 ms | 3.3 ms | 8.6 KB | 2.32 |  |
| - | SkiaSharp TargetSize | 473 ms | 2.4 ms | 12.5 KB | 1.38 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.2 ms | 83.4 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 69.8 ms | 392 us | 3.6 KB | 5.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 32.6 ms | 358 us | 1.4 KB | 2.46 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 9.7 ms | 15.8 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 33.7 ms | 87.1 us | 1.5 KB | 3.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 23.1 ms | 70.2 us | 344 B | 2.39 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.5 ms | 41.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 38.0 ms | 109 us | 2.6 KB | 3.62 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 25.7 ms | 169 us | 1.0 KB | 2.45 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 17.9 ms | 57.6 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 99.0 ms | 555 us | 3.6 KB | 5.53 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 49.0 ms | 185 us | 1.4 KB | 2.74 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.1 ms | 33.1 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 39.4 ms | 189 us | 2.6 KB | 3.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 24.9 ms | 91.4 us | 1.0 KB | 2.46 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 12.5 ms | 91.4 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 45.6 ms | 166 us | 2.6 KB | 3.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 30.0 ms | 483 us | 1.4 KB | 2.40 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 89.3 ms | 164 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 536 ms | 1.9 ms | 5.7 KB | 6.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 232 ms | 673 us | 4.6 KB | 2.60 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 60.9 ms | 264 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 245 ms | 4.7 ms | 5.7 KB | 4.02 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 148 ms | 623 us | 4.6 KB | 2.43 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 71.0 ms | 469 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 275 ms | 1.2 ms | 5.7 KB | 3.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 179 ms | 1.7 ms | 4.6 KB | 2.53 |  |
| Image=large.jpg, Quality=100 | SDM new | 181 ms | 1.2 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | ProGPU | 916 ms | 3.6 ms | 5.7 KB | 5.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=100 | SkiaSharp | 446 ms | 674 us | 4.6 KB | 2.47 |  |
| Image=large.jpg, Quality=75 | SDM new | 120 ms | 463 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | ProGPU | 439 ms | 1.3 ms | 5.7 KB | 3.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=75 | SkiaSharp | 282 ms | 215 us | 4.6 KB | 2.36 |  |
| Image=large.jpg, Quality=90 | SDM new | 145 ms | 1.1 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | ProGPU | 518 ms | 1.3 ms | 5.7 KB | 3.56 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=large.jpg, Quality=90 | SkiaSharp | 344 ms | 872 us | 4.6 KB | 2.37 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 21.1 ms | 78.0 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 117 ms | 1.5 ms | 5.7 KB | 5.55 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 52.8 ms | 169 us | 1.4 KB | 2.50 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 13.8 ms | 46.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 55.3 ms | 153 us | 2.6 KB | 4.01 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 36.3 ms | 191 us | 1.4 KB | 2.63 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 17.1 ms | 123 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 63.9 ms | 738 us | 3.6 KB | 3.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 41.9 ms | 191 us | 1.4 KB | 2.44 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.6 ms | 21.0 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 17.9 ms | 113 us | 2.1 KB | 4.96 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 8.1 ms | 11.8 us | 479 B | 2.25 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.0 ms | 10.0 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 7.5 ms | 42.9 us | 1.7 KB | 3.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.5 ms | 28.2 us | 434 B | 2.29 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.5 ms | 18.9 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 8.8 ms | 22.8 us | 1.8 KB | 3.52 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.4 ms | 33.7 us | 479 B | 2.16 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 15.2 ms | 43.7 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 81.2 ms | 322 us | 3.6 KB | 5.34 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 36.4 ms | 110 us | 1.4 KB | 2.40 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 9.9 ms | 105 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 35.4 ms | 198 us | 2.6 KB | 3.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 22.9 ms | 126 us | 1.0 KB | 2.31 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 10.8 ms | 80.7 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 40.6 ms | 185 us | 2.6 KB | 3.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 25.5 ms | 26.7 us | 1.0 KB | 2.36 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 203 ms | 1.0 ms | 10.1 MB | 1.00 |  |
| - | ProGPU | 1.03 s | 14.7 ms | 472.8 MB | 5.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 321 ms | 1.9 ms | 1.5 KB | 1.58 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 38.0 ms | 545 us | 0 B | 1.00 |  |
| Case=all-states | ProGPU | 166 ms | 615 us | 43.3 KB | 4.36 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | ProGPU Readback | 509 ms | 8.9 ms | 263.7 MB | 13.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=all-states | SkiaSharp | 69.0 ms | 1.2 ms | 0 B | 1.81 |  |
| Case=mississippi | SDM new | 568 us | 7.0 us | 15 B | 1.00 |  |
| Case=mississippi | ProGPU | 8.9 ms | 233 us | 3.6 KB | 15.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | ProGPU Readback | 17.1 ms | 493 us | 7.6 MB | 30.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=mississippi | SkiaSharp | 1.0 ms | 2.4 us | 30 B | 1.80 |  |
| Case=utah | SDM new | 579 us | 30.6 us | 14 B | 1.00 |  |
| Case=utah | ProGPU | 9.4 ms | 402 us | 3.6 KB | 16.29 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | ProGPU Readback | 19.3 ms | 1.6 ms | 7.6 MB | 33.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=utah | SkiaSharp | 809 us | 1.7 us | 27 B | 1.40 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 449 us | 6.4 us | 0 B | 1.00 |  |
| Case=Decorated | ProGPU | 12.6 ms | 948 us | 219.7 KB | 28.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | ProGPU Readback | 12.6 ms | 287 us | 3.9 MB | 27.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Decorated | SkiaSharp | 2.8 ms | 37.6 us | 4.1 KB | 6.28 |  |
| Case=Outlined | SDM new | 18.3 ms | 96.4 us | 2.2 MB | 1.00 |  |
| Case=Outlined | ProGPU | 217 ms | 1.7 ms | 1.9 MB | 11.89 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | ProGPU Readback | 234 ms | 2.3 ms | 5.6 MB | 12.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Outlined | SkiaSharp | 43.0 ms | 96.6 us | 3.1 KB | 2.35 |  |
| Case=Plain | SDM new | 414 us | 2.2 us | 12 B | 1.00 |  |
| Case=Plain | ProGPU | 7.6 ms | 92.6 us | 18.2 KB | 18.46 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | ProGPU Readback | 9.6 ms | 90.9 us | 3.7 MB | 23.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Plain | SkiaSharp | 2.2 ms | 6.6 us | 4.1 KB | 5.38 |  |
| Case=RepeatedGlyphs | SDM new | 398 us | 3.2 us | 12 B | 1.00 |  |
| Case=RepeatedGlyphs | ProGPU | 7.1 ms | 98.3 us | 18.2 KB | 17.87 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | ProGPU Readback | 10.4 ms | 223 us | 3.7 MB | 26.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=RepeatedGlyphs | SkiaSharp | 3.0 ms | 13.3 us | 4.1 KB | 7.49 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.7 ms | 51.2 us | 0 B | 1.00 |  |
| Case=DrawBeziers | ProGPU | 8.5 ms | 90.4 us | 134.4 KB | 1.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | ProGPU Readback | 10.8 ms | 226 us | 3.8 MB | 1.61 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawBeziers | SkiaSharp | 24.2 ms | 453 us | 16.4 KB | 3.60 |  |
| Case=DrawPolygon | SDM new | 1.2 ms | 8.1 us | 28 B | 1.00 |  |
| Case=DrawPolygon | ProGPU | 5.4 ms | 123 us | 48.8 KB | 4.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | ProGPU Readback | 6.8 ms | 215 us | 3.7 MB | 5.83 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DrawPolygon | SkiaSharp | 4.6 ms | 45.4 us | 7.1 KB | 4.00 |  |
| Case=EllipseStressTest | SDM new | 13.3 ms | 135 us | 332 B | 1.00 |  |
| Case=EllipseStressTest | ProGPU | 39.0 ms | 1.1 ms | 306.6 KB | 2.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | ProGPU Readback | 38.8 ms | 505 us | 4.0 MB | 2.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=EllipseStressTest | SkiaSharp | 68.4 ms | 728 us | 1.8 KB | 5.14 |  |
| Case=FillPathGradientBrush | SDM new | 3.2 ms | 3.7 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | ProGPU | 6.9 ms | 210 us | 5.5 KB | 2.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | ProGPU Readback | 9.6 ms | 364 us | 3.7 MB | 3.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillPathGradientBrush | SkiaSharp | 7.9 ms | 37.1 us | 1.0 KB | 2.47 |  |
| Case=FillRectangle | SDM new | 707 us | 16.8 us | 107 B | 1.00 |  |
| Case=FillRectangle | ProGPU | 15.6 ms | 240 us | 607.0 KB | 22.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | ProGPU Readback | 21.0 ms | 1.4 ms | 4.3 MB | 29.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillRectangle | SkiaSharp | 1.5 ms | 4.2 us | 33 B | 2.16 |  |
| Case=FillWithPattern | SDM new | 288 us | 1.1 us | 415 B | 1.00 |  |
| Case=FillWithPattern | ProGPU | 7.4 ms | 286 us | 3.2 KB | 25.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | ProGPU Readback | 10.4 ms | 290 us | 3.7 MB | 36.12 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=FillWithPattern | SkiaSharp | 12.6 ms | 91.6 us | 496 B | 43.72 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 24.0 ms | 42.9 us | 56 B | 1.00 |  |
| - | ProGPU | 71.4 ms | 1.0 ms | 3.3 MB | 2.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | ProGPU Readback | 82.6 ms | 2.0 ms | 26.2 MB | 3.44 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| - | SkiaSharp | 90.9 ms | 542 us | 88 B | 3.78 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 5.8 ms | 163 us | 126.7 KB | 1.00 | worst frame 15.43 ms, p99 11.00 ms, over 120 frames |
| Case=AnimationTick | ProGPU | 76.6 ms | 13.3 ms | 254.9 KB | 13.25 | worst frame 198.49 ms, p99 198.49 ms, over 9 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | ProGPU Readback | 118 ms | 18.0 ms | 16.1 MB | 20.45 | worst frame 223.82 ms, p99 223.82 ms, over 20 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=AnimationTick | SkiaSharp | 22.9 ms | 173 us | 17.1 KB | 3.96 | worst frame 35.41 ms, p99 35.41 ms, over 62 frames |
| Case=DataGrid | SDM new | 7.1 ms | 104 us | 315.4 KB | 1.00 |  |
| Case=DataGrid | ProGPU | 43.6 ms | 1.4 ms | 3.5 MB | 6.15 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | ProGPU Readback | 59.8 ms | 478 us | 19.3 MB | 8.43 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DataGrid | SkiaSharp | 11.1 ms | 88.6 us | 81.6 KB | 1.56 |  |
| Case=DirtyRegion | SDM new | 253 us | 3.3 us | 22.3 KB | 1.00 |  |
| Case=DirtyRegion | ProGPU | 3.4 ms | 107 us | 56.9 KB | 13.31 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | ProGPU Readback | 21.0 ms | 723 us | 15.9 MB | 83.02 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=DirtyRegion | SkiaSharp | 626 us | 2.0 us | 2.8 KB | 2.47 |  |
| Case=Effects | SDM new | 10.0 ms | 252 us | 141.0 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | ProGPU | 101 ms | 2.5 ms | 15.3 MB | 10.08 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | ProGPU Readback | 106 ms | 1.9 ms | 31.1 MB | 10.61 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Effects | SkiaSharp | 25.1 ms | 188 us | 17.8 KB | 2.50 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 13.2 ms | 308 us | 176.6 KB | 1.00 |  |
| Case=OpacityLayers | ProGPU | 548 ms | 12.4 ms | 2.3 MB | 41.35 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | ProGPU Readback | 542 ms | 9.0 ms | 18.2 MB | 40.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=OpacityLayers | SkiaSharp | 71.8 ms | 508 us | 7.7 KB | 5.42 |  |
| Case=WindowFrame-1080p | SDM new | 5.5 ms | 48.3 us | 125.5 KB | 1.00 |  |
| Case=WindowFrame-1080p | ProGPU | 37.5 ms | 1.0 ms | 255.9 KB | 6.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | ProGPU Readback | 49.9 ms | 2.2 ms | 16.1 MB | 9.11 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-1080p | SkiaSharp | 22.3 ms | 147 us | 17.8 KB | 4.08 |  |
| Case=WindowFrame-4K | SDM new | 15.8 ms | 176 us | 125.9 KB | 1.00 |  |
| Case=WindowFrame-4K | ProGPU | 74.2 ms | 3.8 ms | 258.0 KB | 4.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | ProGPU Readback | 139 ms | 4.7 ms | 63.5 MB | 8.80 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrame-4K | SkiaSharp | 80.0 ms | 184 us | 19.2 KB | 5.05 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 6.5 ms | 46.9 us | 129.9 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | ProGPU | 49.4 ms | 588 us | 256.0 KB | 7.57 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 68.0 ms | 1.7 ms | 25.0 MB | 10.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 37.0 ms | 157 us | 18.2 KB | 5.68 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 8.8 ms | 14.6 us | 130.0 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | ProGPU | 60.1 ms | 735 us | 256.0 KB | 6.85 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 97.4 ms | 2.3 ms | 35.9 MB | 11.10 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 51.5 ms | 169 us | 18.2 KB | 5.88 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 18.1 ms | 365 us | 69.5 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | ProGPU | 94.8 ms | 3.3 ms | 262.3 KB | 5.24 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 152 ms | 3.5 ms | 63.5 MB | 8.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 88.1 ms | 217 us | 19.2 KB | 4.87 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 295 us | 3.5 us | 289 B | 1.00 |  |
| Case=Crop | ProGPU | 13.4 ms | 111 us | 10.7 MB | 45.46 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | ProGPU Readback | 13.5 ms | 172 us | 10.7 MB | 45.75 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Crop | SkiaSharp | 495 us | 14.7 us | 184 B | 1.68 |  |
| Case=Resize | SDM new | 10.7 ms | 99.5 us | 131.0 KB | 1.00 |  |
| Case=Resize | ProGPU | 10.5 ms | 299 us | 688.7 KB | 0.98 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | ProGPU Readback | 11.7 ms | 492 us | 2.0 MB | 1.09 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Resize | SkiaSharp | 10.2 ms | 41.1 us | 435 B | 0.95 |  |
| Case=Rotate | SDM new | 40.5 ms | 186 us | 2.6 KB | 1.00 |  |
| Case=Rotate | ProGPU | 31.3 ms | 447 us | 22.2 MB | 0.77 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | ProGPU Readback | 68.6 ms | 1.1 ms | 66.7 MB | 1.69 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Rotate | SkiaSharp | 72.7 ms | 631 us | 2.0 KB | 1.79 |  |
| Case=Skew | SDM new | 33.1 ms | 168 us | 2.7 KB | 1.00 |  |
| Case=Skew | ProGPU | 27.3 ms | 679 us | 16.8 MB | 0.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | ProGPU Readback | 56.3 ms | 1.2 ms | 50.3 MB | 1.70 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Case=Skew | SkiaSharp | 65.5 ms | 63.6 us | 2.0 KB | 1.98 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 10.5 ms | 629 us | 315.3 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | ProGPU | 51.3 ms | 2.7 ms | 3.5 MB | 4.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | ProGPU Readback | 70.8 ms | 2.0 ms | 19.3 MB | 6.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DataGrid | SkiaSharp | 11.4 ms | 294 us | 81.3 KB | 1.09 |  |
| Workers=1, Workload=DrawScene | SDM new | 5.3 ms | 74.6 us | 227 B | 1.00 |  |
| Workers=1, Workload=DrawScene | ProGPU | 22.3 ms | 1.3 ms | 237.0 KB | 4.17 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | ProGPU Readback | 25.1 ms | 1.2 ms | 3.9 MB | 4.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=DrawScene | SkiaSharp | 27.4 ms | 456 us | 9.0 KB | 5.13 |  |
| Workers=1, Workload=Effects | SDM new | 12.3 ms | 870 us | 140.8 KB | 1.00 |  |
| Workers=1, Workload=Effects | ProGPU | 97.2 ms | 3.6 ms | 15.3 MB | 7.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | ProGPU Readback | 104 ms | 1.8 ms | 31.1 MB | 8.42 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=Effects | SkiaSharp | 24.6 ms | 70.3 us | 17.8 KB | 2.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 44.8 ms | 785 us | 372.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | ProGPU | 161 ms | 2.3 ms | 57.4 MB | 3.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 165 ms | 825 us | 57.4 MB | 3.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 65.2 ms | 189 us | 4.1 KB | 1.45 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 13.4 ms | 235 us | 176.8 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | ProGPU | 531 ms | 17.2 ms | 2.3 MB | 39.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 553 ms | 8.3 ms | 18.2 MB | 41.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 69.9 ms | 291 us | 7.7 KB | 5.23 |  |
| Workers=1, Workload=WindowFrame | SDM new | 6.4 ms | 48.0 us | 125.5 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | ProGPU | 36.5 ms | 591 us | 255.8 KB | 5.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 46.2 ms | 318 us | 16.1 MB | 7.22 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame | SkiaSharp | 22.6 ms | 71.6 us | 17.7 KB | 3.53 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 21.1 ms | 403 us | 126.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | ProGPU | 74.1 ms | 3.7 ms | 257.8 KB | 3.52 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 120 ms | 488 us | 63.5 MB | 5.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 80.9 ms | 357 us | 19.2 KB | 3.84 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 24.0 ms | 2.2 ms | 70.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 95.0 ms | 2.2 ms | 257.9 KB | 3.96 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 159 ms | 6.4 ms | 63.5 MB | 6.60 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 89.2 ms | 361 us | 21.3 KB | 3.72 |  |
| Workers=16, Workload=DataGrid | SDM new | 73.6 ms | 3.1 ms | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | ProGPU | 580 ms | 21.6 ms | 55.4 MB | 7.89 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | ProGPU Readback | 589 ms | 12.2 ms | 308.5 MB | 8.00 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=DataGrid | SkiaSharp | 77.2 ms | 1.3 ms | 1.3 MB | 1.05 |  |
| Workers=16, Workload=Effects | SDM new | 95.1 ms | 6.3 ms | 2.1 MB | 1.00 |  |
| Workers=16, Workload=Effects | ProGPU | 946 ms | 27.9 ms | 244.1 MB | 9.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | ProGPU Readback | 1.13 s | 50.0 ms | 497.2 MB | 11.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=Effects | SkiaSharp | 125 ms | 7.7 ms | 278.3 KB | 1.32 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 87.8 ms | 5.1 ms | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | ProGPU | 7.59 s | 264 ms | 37.2 MB | 86.49 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 8.08 s | 156 ms | 290.4 MB | 91.96 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 362 ms | 15.4 ms | 94.2 KB | 4.12 |  |
| Workers=16, Workload=WindowFrame | SDM new | 56.1 ms | 4.2 ms | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | ProGPU | 554 ms | 12.7 ms | 4.0 MB | 9.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 667 ms | 13.6 ms | 257.1 MB | 11.90 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame | SkiaSharp | 112 ms | 1.7 ms | 278.0 KB | 1.99 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 126 ms | 6.3 ms | 2.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | ProGPU | 1.18 s | 14.1 ms | 4.0 MB | 9.40 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 1.50 s | 41.1 ms | 1016.5 MB | 11.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 363 ms | 10.5 ms | 278.0 KB | 2.89 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 157 ms | 2.1 ms | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 1.53 s | 25.8 ms | 4.0 MB | 9.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 1.76 s | 40.0 ms | 1016.5 MB | 11.25 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 428 ms | 1.6 ms | 278.0 KB | 2.73 |  |
| Workers=2, Workload=DataGrid | SDM new | 13.9 ms | 1.3 ms | 631.0 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | ProGPU | 76.9 ms | 2.3 ms | 6.9 MB | 5.55 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | ProGPU Readback | 95.1 ms | 2.9 ms | 38.6 MB | 6.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DataGrid | SkiaSharp | 13.5 ms | 180 us | 162.9 KB | 0.97 |  |
| Workers=2, Workload=DrawScene | SDM new | 6.6 ms | 386 us | 188 B | 1.00 |  |
| Workers=2, Workload=DrawScene | ProGPU | 36.6 ms | 1.1 ms | 474.3 KB | 5.52 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | ProGPU Readback | 47.8 ms | 1.7 ms | 7.8 MB | 7.20 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=DrawScene | SkiaSharp | 27.5 ms | 246 us | 17.6 KB | 4.14 |  |
| Workers=2, Workload=Effects | SDM new | 13.9 ms | 682 us | 272.8 KB | 1.00 |  |
| Workers=2, Workload=Effects | ProGPU | 161 ms | 8.0 ms | 30.5 MB | 11.64 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | ProGPU Readback | 185 ms | 6.5 ms | 62.2 MB | 13.33 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=Effects | SkiaSharp | 27.7 ms | 624 us | 34.8 KB | 2.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 48.8 ms | 2.7 ms | 743.1 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | ProGPU | 198 ms | 6.3 ms | 114.8 MB | 4.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 183 ms | 2.8 ms | 114.8 MB | 3.76 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 80.0 ms | 6.3 ms | 6.4 KB | 1.64 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 15.9 ms | 741 us | 352.8 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | ProGPU | 963 ms | 78.9 ms | 4.7 MB | 60.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 1.04 s | 13.1 ms | 36.3 MB | 65.38 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 77.8 ms | 4.1 ms | 13.4 KB | 4.89 |  |
| Workers=2, Workload=WindowFrame | SDM new | 8.0 ms | 186 us | 250.9 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | ProGPU | 68.8 ms | 2.3 ms | 509.6 KB | 8.57 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 88.6 ms | 3.1 ms | 32.1 MB | 11.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame | SkiaSharp | 23.9 ms | 88.7 us | 35.3 KB | 2.98 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 22.2 ms | 954 us | 251.4 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | ProGPU | 151 ms | 6.4 ms | 515.7 KB | 6.83 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 206 ms | 2.4 ms | 127.1 MB | 9.29 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 86.4 ms | 1.7 ms | 36.3 KB | 3.90 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 30.4 ms | 669 us | 138.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 202 ms | 8.6 ms | 515.8 KB | 6.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 271 ms | 12.1 ms | 127.1 MB | 8.93 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 98.9 ms | 2.2 ms | 36.3 KB | 3.26 |  |
| Workers=4, Workload=DataGrid | SDM new | 14.4 ms | 2.3 ms | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | ProGPU | 167 ms | 1.6 ms | 13.8 MB | 11.61 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | ProGPU Readback | 184 ms | 7.2 ms | 77.1 MB | 12.83 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DataGrid | SkiaSharp | 19.3 ms | 496 us | 325.6 KB | 1.35 |  |
| Workers=4, Workload=DrawScene | SDM new | 7.3 ms | 508 us | 500 B | 1.00 |  |
| Workers=4, Workload=DrawScene | ProGPU | 62.7 ms | 973 us | 949.0 KB | 8.64 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | ProGPU Readback | 74.4 ms | 2.6 ms | 15.6 MB | 10.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=DrawScene | SkiaSharp | 28.5 ms | 322 us | 34.2 KB | 3.94 |  |
| Workers=4, Workload=Effects | SDM new | 23.4 ms | 1.2 ms | 537.7 KB | 1.00 |  |
| Workers=4, Workload=Effects | ProGPU | 259 ms | 7.6 ms | 61.0 MB | 11.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | ProGPU Readback | 280 ms | 14.4 ms | 124.3 MB | 11.97 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=Effects | SkiaSharp | 31.3 ms | 637 us | 69.3 KB | 1.34 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 57.1 ms | 2.4 ms | 1.5 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | ProGPU | 216 ms | 7.7 ms | 229.6 MB | 3.78 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 265 ms | 10.7 ms | 229.6 MB | 4.64 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 86.9 ms | 6.2 ms | 10.7 KB | 1.52 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 17.2 ms | 561 us | 705.2 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | ProGPU | 1.92 s | 59.7 ms | 9.3 MB | 111.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 2.05 s | 24.3 ms | 72.6 MB | 118.79 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 75.8 ms | 2.6 ms | 24.6 KB | 4.40 |  |
| Workers=4, Workload=WindowFrame | SDM new | 12.6 ms | 1.4 ms | 501.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | ProGPU | 134 ms | 1.7 ms | 1023.5 KB | 10.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 148 ms | 1.3 ms | 64.3 MB | 11.73 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame | SkiaSharp | 27.0 ms | 798 us | 69.5 KB | 2.15 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 30.5 ms | 2.0 ms | 502.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | ProGPU | 295 ms | 11.4 ms | 1023.5 KB | 9.67 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 376 ms | 7.0 ms | 254.1 MB | 12.32 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 85.6 ms | 1.6 ms | 70.5 KB | 2.81 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 33.6 ms | 2.1 ms | 276.0 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 375 ms | 7.8 ms | 1023.8 KB | 11.15 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 444 ms | 5.2 ms | 254.1 MB | 13.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 107 ms | 6.4 ms | 72.7 KB | 3.18 |  |
| Workers=8, Workload=DataGrid | SDM new | 31.2 ms | 3.1 ms | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | ProGPU | 278 ms | 10.4 ms | 27.7 MB | 8.91 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | ProGPU Readback | 307 ms | 3.9 ms | 154.2 MB | 9.85 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=DataGrid | SkiaSharp | 42.7 ms | 2.6 ms | 651.1 KB | 1.37 |  |
| Workers=8, Workload=Effects | SDM new | 42.3 ms | 4.2 ms | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | ProGPU | 457 ms | 11.4 ms | 122.0 MB | 10.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | ProGPU Readback | 595 ms | 15.6 ms | 248.6 MB | 14.09 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=Effects | SkiaSharp | 71.5 ms | 1.5 ms | 138.8 KB | 1.69 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 47.5 ms | 2.9 ms | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | ProGPU | 3.73 s | 42.2 ms | 18.6 MB | 78.53 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 3.94 s | 55.1 ms | 145.2 MB | 83.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 165 ms | 4.5 ms | 49.2 KB | 3.48 |  |
| Workers=8, Workload=WindowFrame | SDM new | 22.0 ms | 2.5 ms | 1003.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | ProGPU | 254 ms | 7.0 ms | 2.0 MB | 11.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 286 ms | 7.3 ms | 128.6 MB | 13.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame | SkiaSharp | 65.9 ms | 828 us | 139.0 KB | 3.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 62.7 ms | 2.2 ms | 1005.2 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | ProGPU | 604 ms | 22.2 ms | 2.0 MB | 9.63 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 778 ms | 21.5 ms | 508.3 MB | 12.40 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 192 ms | 11.8 ms | 141.1 KB | 3.06 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 60.6 ms | 5.2 ms | 552.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 703 ms | 4.5 ms | 2.0 MB | 11.60 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 953 ms | 40.6 ms | 508.3 MB | 15.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 213 ms | 11.4 ms | 141.1 KB | 3.52 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 95.7 | 144 | 278 | 1.51x | 2.91x | 315.3 KB | 315.3 KB | 1.00x |  |
| DataGrid | ProGPU | 19.5 | 26.0 | 24.0 | 1.34x | 1.23x | 3.5 MB | 3.5 MB | 0.09x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | ProGPU Readback | 14.1 | 21.0 | 21.7 | 1.49x | 1.54x | 19.3 MB | 19.3 MB | 0.08x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DataGrid | SkiaSharp | 88.1 | 148 | 207 | 1.68x | 2.35x | 81.3 KB | 81.4 KB | 0.74x |  |
| DrawScene | SDM new | 187 | 301 | 552 | 1.61x | 2.95x | 227 B | 125 B | 1.00x |  |
| DrawScene | ProGPU | 44.9 | 54.7 | 63.8 | 1.22x | 1.42x | 237.0 KB | 237.3 KB | 0.12x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | ProGPU Readback | 39.8 | 41.9 | 53.7 | 1.05x | 1.35x | 3.9 MB | 3.9 MB | 0.10x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| DrawScene | SkiaSharp | 36.5 | 72.8 | 140 | 1.99x | 3.84x | 9.0 KB | 8.5 KB | 0.25x |  |
| Effects | SDM new | 81.3 | 144 | 171 | 1.77x | 2.10x | 140.8 KB | 134.4 KB | 1.00x |  |
| Effects | ProGPU | 10.3 | 12.4 | 15.4 | 1.20x | 1.50x | 15.3 MB | 15.3 MB | 0.09x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | ProGPU Readback | 9.7 | 10.8 | 14.3 | 1.12x | 1.48x | 31.1 MB | 31.1 MB | 0.08x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| Effects | SkiaSharp | 40.7 | 72.1 | 128 | 1.77x | 3.14x | 17.8 KB | 17.3 KB | 0.75x |  |
| LoadResizeSave | SDM new | 22.3 | 41.0 | 70.0 | 1.84x | 3.14x | 372.3 KB | 371.5 KB | 1.00x |  |
| LoadResizeSave | ProGPU | 6.2 | 10.1 | 18.5 | 1.62x | 2.98x | 57.4 MB | 57.4 MB | 0.26x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | ProGPU Readback | 6.1 | 10.9 | 15.1 | 1.80x | 2.49x | 57.4 MB | 57.4 MB | 0.22x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| LoadResizeSave | SkiaSharp | 15.3 | 25.0 | 46.0 | 1.63x | 3.00x | 4.1 KB | 2.7 KB | 0.66x |  |
| OpacityLayers | SDM new | 74.8 | 126 | 232 | 1.68x | 3.10x | 176.8 KB | 176.3 KB | 1.00x |  |
| OpacityLayers | ProGPU | 1.9 | 2.1 | 2.1 | 1.10x | 1.10x | 2.3 MB | 2.3 MB | 0.01x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | ProGPU Readback | 1.8 | 1.9 | 2.0 | 1.06x | 1.08x | 18.2 MB | 18.2 MB | 0.01x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| OpacityLayers | SkiaSharp | 14.3 | 25.7 | 52.8 | 1.80x | 3.69x | 7.7 KB | 6.2 KB | 0.23x |  |
| WindowFrame | SDM new | 156 | 249 | 318 | 1.60x | 2.03x | 125.5 KB | 125.4 KB | 1.00x |  |
| WindowFrame | ProGPU | 27.4 | 29.1 | 29.9 | 1.06x | 1.09x | 255.8 KB | 255.9 KB | 0.09x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | ProGPU Readback | 21.7 | 22.6 | 27.1 | 1.04x | 1.25x | 16.1 MB | 16.1 MB | 0.09x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame | SkiaSharp | 44.3 | 83.7 | 148 | 1.89x | 3.35x | 17.7 KB | 17.4 KB | 0.47x |  |
| WindowFrame4K | SDM new | 47.4 | 90.2 | 131 | 1.90x | 2.77x | 126.1 KB | 125.7 KB | 1.00x |  |
| WindowFrame4K | ProGPU | 13.5 | 13.2 | 13.6 | 0.98x | 1.01x | 257.8 KB | 255.9 KB | 0.10x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | ProGPU Readback | 8.4 | 9.7 | 10.6 | 1.16x | 1.27x | 63.5 MB | 63.5 MB | 0.08x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrame4K | SkiaSharp | 12.4 | 23.1 | 46.7 | 1.87x | 3.78x | 19.2 KB | 17.6 KB | 0.36x |  |
| WindowFrameZoom2 | SDM new | 41.6 | 65.9 | 119 | 1.58x | 2.86x | 70.1 KB | 69.0 KB | 1.00x |  |
| WindowFrameZoom2 | ProGPU | 10.5 | 9.9 | 10.7 | 0.94x | 1.01x | 257.9 KB | 256.0 KB | 0.09x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | ProGPU Readback | 6.3 | 7.4 | 9.0 | 1.17x | 1.43x | 63.5 MB | 63.5 MB | 0.08x | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), Vulkan |
| WindowFrameZoom2 | SkiaSharp | 11.2 | 20.2 | 37.4 | 1.80x | 3.34x | 21.3 KB | 18.2 KB | 0.31x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 156 | 249 | 318 | 364 | 285 | 80% | 51% | 29% | 11% |
| WindowFrame | ProGPU | 27.4 | 29.1 | 29.9 | 31.5 | 28.9 | 53% | 27% | 14% | 7% |
| WindowFrame | ProGPU Readback | 21.7 | 22.6 | 27.1 | 28.0 | 24.0 | 52% | 31% | 16% | 7% |
| WindowFrame | SkiaSharp | 44.3 | 83.7 | 148 | 121 | 143 | 94% | 84% | 34% | 20% |
| WindowFrame4K | SDM new | 47.4 | 90.2 | 131 | 127 | 127 | 95% | 69% | 34% | 17% |
| WindowFrame4K | ProGPU | 13.5 | 13.2 | 13.6 | 13.2 | 13.5 | 49% | 25% | 12% | 6% |
| WindowFrame4K | ProGPU Readback | 8.4 | 9.7 | 10.6 | 10.3 | 10.7 | 58% | 32% | 15% | 8% |
| WindowFrame4K | SkiaSharp | 12.4 | 23.1 | 46.7 | 41.6 | 44.1 | 94% | 95% | 42% | 22% |
| WindowFrameZoom2 | SDM new | 41.6 | 65.9 | 119 | 132 | 102 | 79% | 71% | 40% | 15% |
| WindowFrameZoom2 | ProGPU | 10.5 | 9.9 | 10.7 | 11.4 | 10.4 | 47% | 25% | 14% | 6% |
| WindowFrameZoom2 | ProGPU Readback | 6.3 | 7.4 | 9.0 | 8.4 | 9.1 | 58% | 36% | 17% | 9% |
| WindowFrameZoom2 | SkiaSharp | 11.2 | 20.2 | 37.4 | 37.5 | 37.4 | 90% | 83% | 42% | 21% |
| DataGrid | SDM new | 95.7 | 144 | 278 | 256 | 218 | 75% | 73% | 33% | 14% |
| DataGrid | ProGPU | 19.5 | 26.0 | 24.0 | 28.8 | 27.6 | 67% | 31% | 18% | 9% |
| DataGrid | ProGPU Readback | 14.1 | 21.0 | 21.7 | 26.0 | 27.2 | 74% | 38% | 23% | 12% |
| DataGrid | SkiaSharp | 88.1 | 148 | 207 | 187 | 207 | 84% | 59% | 27% | 15% |
| OpacityLayers | SDM new | 74.8 | 126 | 232 | 168 | 182 | 84% | 78% | 28% | 15% |
| OpacityLayers | ProGPU | 1.9 | 2.1 | 2.1 | 2.1 | 2.1 | 55% | 28% | 14% | 7% |
| OpacityLayers | ProGPU Readback | 1.8 | 1.9 | 2.0 | 2.0 | 2.0 | 53% | 27% | 14% | 7% |
| OpacityLayers | SkiaSharp | 14.3 | 25.7 | 52.8 | 48.4 | 44.2 | 90% | 92% | 42% | 19% |
| Effects | SDM new | 81.3 | 144 | 171 | 189 | 168 | 89% | 53% | 29% | 13% |
| Effects | ProGPU | 10.3 | 12.4 | 15.4 | 17.5 | 16.9 | 60% | 38% | 21% | 10% |
| Effects | ProGPU Readback | 9.7 | 10.8 | 14.3 | 13.4 | 14.1 | 56% | 37% | 17% | 9% |
| Effects | SkiaSharp | 40.7 | 72.1 | 128 | 112 | 128 | 89% | 79% | 34% | 20% |
| DrawScene | SDM new | 187 | 301 | 552 |  |  | 81% | 74% |  |  |
| DrawScene | ProGPU | 44.9 | 54.7 | 63.8 |  |  | 61% | 36% |  |  |
| DrawScene | ProGPU Readback | 39.8 | 41.9 | 53.7 |  |  | 53% | 34% |  |  |
| DrawScene | SkiaSharp | 36.5 | 72.8 | 140 |  |  | 100% | 96% |  |  |
| LoadResizeSave | SDM new | 22.3 | 41.0 | 70.0 |  |  | 92% | 78% |  |  |
| LoadResizeSave | ProGPU | 6.2 | 10.1 | 18.5 |  |  | 81% | 74% |  |  |
| LoadResizeSave | ProGPU Readback | 6.1 | 10.9 | 15.1 |  |  | 90% | 62% |  |  |
| LoadResizeSave | SkiaSharp | 15.3 | 25.0 | 46.0 |  |  | 81% | 75% |  |  |
