# SDM benchmarks on macOS (Apple M1), December 27, 2026: SDM on the CPU and on the GPU

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-mac.1 (local build of commit 1632cdd, not released), both SDM columns; Ready: Apple M1 (Metal)
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: Apple M1 (Metal)
others:   SkiaSharp 4.154.0 (CPU), Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0
machine:  Apple M1, 8 cores (CPU), 8-core GPU, 16 GB, macOS 27.2.1
runtime:  .NET 10.0.5 (every engine)
commit:   f8cd89bfc0386f7857f73e999c8194c050e4d06c
```

## Notes on this run

- **SDM is a local, unreleased build:** 4.2.1-mac.1 from commit 1632cdd, which adds Metal support to the GPU package. "SDM new" is that build with the GPU off; "SDM GPU" is the same build in Auto mode, which uses the GPU only where it expects to be faster.
- **SDM used the GPU for one case, Rotate-4K** (bicubic rotation, one GPU call per operation). In Rotate-1080p about 1 operation in 100 went to the GPU. Every other case in the "SDM GPU" column ran on the CPU, so differences there are measurement noise.
- **Suites without an "SDM GPU" value** (JPEG, polygons, text, shapes, map) have no operation the package can take over and were not run in GPU mode.
- **ProGPU used the M1 GPU** (Metal). Its plain column leaves the frame on the GPU; "Readback" also copies the pixels to memory, which is where SDM's already are.
- **Two sessions:** SDM was measured from 17:13 to 17:21, the other libraries from 16:30 to 16:51 on the same Mac. Released SDM 4.2.1-beta.14, measured in the first session, averaged within 1% of this build on the CPU. Single cases differed by up to about 38% (Enlarge-1080p, Rotate-1080p and Resize were faster in the second session).
- **Not run on macOS:** SkiaSharp GPU (its Vulkan binding, SharpVk, rejects macOS), GDI+, Direct2D and WPF (Windows only), Impeller (the runner is Linux only).
- **MagicScaler failed:** its JPEG codec library (psjpeg) could not be loaded on this Mac.
- **The Mac was not fully idle.** Photos and Spotlight background processes were running. Suites ran one at a time.
- **SkiaSharp's blur was measured again:** the first measurement (806 us at 1080p, 3.6 ms at 4K) was wrong, because SkiaSharp blurred the image once and then only copied the stored result. The benchmark now makes it blur in every operation (SDM-Benchmarks commit 7e88d15). The Blur rows show the first run with it, from later the same day (21:20 EST) on the same Mac, with .NET 10.0.5; a second run gave 49.3 ms and 192 ms. Ratios compare it with SDM's earlier measurement.
- The process memory suite was not run.

### Large images, repeated

Mean of each run in ms. The tables below use run 1. The first attempt at run 2 was discarded and measured again, because other work on the Mac overlapped it.

| Case | CPU run 1 | CPU run 2 | CPU run 3 | GPU mode run 1 | GPU mode run 2 | GPU mode run 3 |
|---|---:|---:|---:|---:|---:|---:|
| Rotate-4K (on the GPU) | 32.3 | 32.2 | 33.5 | 23.2 | 24.0 | 24.1 |
| Rotate-1080p (almost all CPU) | 8.3 | 8.2 | 9.1 | 8.5 | 8.2 | 8.5 |
| Blur-4K (CPU) | 18.6 | 21.8 | 19.8 | 21.4 | 19.1 | 18.4 |

## Overview

| Suite | Case | SDM new | SDM GPU | ProGPU | ProGPU Readback | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 388 ms | 385 ms (0.99x) | 1.71 s (4.41x) |  | 457 ms (1.18x) | 1.81 s (4.67x) | 406 ms (1.05x) | failed |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 9.5 ms |  | 49.7 ms (5.21x) |  | 11.0 ms (1.15x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 6.8 ms |  | 24.9 ms (3.66x) |  | 6.4 ms (0.94x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 7.7 ms |  | 27.5 ms (3.55x) |  | 8.0 ms (1.03x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.5 ms |  | 73.5 ms (5.87x) |  | 18.6 ms (1.49x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 7.5 ms |  | 29.2 ms (3.89x) |  | 7.9 ms (1.05x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.0 ms |  | 34.0 ms (3.76x) |  | 10.2 ms (1.13x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 65.2 ms |  | 393 ms (6.03x) |  | 85.0 ms (1.30x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 43.9 ms |  | 172 ms (3.93x) |  | 44.2 ms (1.01x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 52.2 ms |  | 200 ms (3.83x) |  | 59.7 ms (1.14x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 131 ms |  | 659 ms (5.03x) |  | 155 ms (1.18x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 83.0 ms |  | 319 ms (3.84x) |  | 80.0 ms (0.96x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 102 ms |  | 372 ms (3.64x) |  | 111 ms (1.08x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 15.2 ms |  | 86.8 ms (5.69x) |  | 18.3 ms (1.20x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.6 ms |  | 40.3 ms (3.81x) |  | 10.2 ms (0.97x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 12.4 ms |  | 46.0 ms (3.71x) |  | 13.1 ms (1.06x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.6 ms |  | 12.9 ms (4.99x) |  | 3.3 ms (1.27x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.5 ms |  | 5.4 ms (3.63x) |  | 1.5 ms (1.03x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.8 ms |  | 6.2 ms (3.48x) |  | 2.1 ms (1.16x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 10.7 ms |  | 56.9 ms (5.32x) |  | 13.0 ms (1.22x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.6 ms |  | 25.6 ms (3.91x) |  | 6.4 ms (0.98x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.6 ms |  | 28.4 ms (3.72x) |  | 8.1 ms (1.06x) |  |  |  |
| JpegDecode | - | 133 ms |  | 656 ms (4.93x) |  | 109 ms (0.82x) |  |  |  |
| FillPolygon | Case=all-states | 14.5 ms |  | 12.2 ms (0.84x) | 132 ms (9.10x) | 15.2 ms (1.05x) |  |  |  |
| FillPolygon | Case=mississippi | 288 us |  | 1.4 ms (4.93x) | 4.5 ms (15.66x) | 171 us (0.59x) |  |  |  |
| FillPolygon | Case=utah | 259 us |  | 1.5 ms (5.89x) | 4.7 ms (18.08x) | 134 us (0.52x) |  |  |  |
| DrawText | Case=Decorated | 272 us |  | 1.8 ms (6.55x) | 2.9 ms (10.77x) | 239 us (0.88x) |  |  |  |
| DrawText | Case=Outlined | 10.0 ms |  | 17.6 ms (1.76x) | 17.3 ms (1.73x) | 8.2 ms (0.82x) |  |  |  |
| DrawText | Case=Plain | 242 us |  | 2.1 ms (8.48x) | 2.4 ms (9.71x) | 192 us (0.79x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 238 us |  | 1.9 ms (8.17x) | 2.4 ms (10.05x) | 182 us (0.76x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 5.7 ms |  | 1.6 ms (0.29x) | 2.3 ms (0.41x) | 2.6 ms (0.46x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 860 us |  | 1.9 ms (2.25x) | 2.3 ms (2.67x) | 612 us (0.71x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 9.5 ms |  | 8.3 ms (0.87x) | 7.3 ms (0.76x) | 7.0 ms (0.74x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 1.8 ms |  | 1.6 ms (0.88x) | 2.7 ms (1.53x) | 1.6 ms (0.88x) |  |  |  |
| DrawShapes | Case=FillRectangle | 453 us |  | 3.1 ms (6.79x) | 3.5 ms (7.67x) | 557 us (1.23x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 180 us |  | 1.5 ms (8.53x) | 2.6 ms (14.65x) | 368 us (2.04x) |  |  |  |
| MapRender | - | 14.2 ms |  | 10.5 ms (0.74x) | 19.6 ms (1.38x) | 19.6 ms (1.38x) |  |  |  |
| UiFrame | Case=AnimationTick | 2.8 ms | 2.8 ms (0.99x) | 9.0 ms (3.21x) | 17.2 ms (6.16x) | 2.9 ms (1.02x) |  |  |  |
| UiFrame | Case=DataGrid | 4.2 ms | 4.3 ms (1.03x) | 6.2 ms (1.46x) | 13.2 ms (3.13x) | 1.5 ms (0.34x) |  |  |  |
| UiFrame | Case=DirtyRegion | 148 us | 148 us (1.00x) | 2.1 ms (14.38x) | 8.7 ms (58.79x) | 97.0 us (0.66x) |  |  |  |
| UiFrame | Case=Effects | 4.1 ms | 4.5 ms (1.10x) | 36.7 ms (8.94x) | 47.0 ms (11.44x) | 14.1 ms (3.43x) |  |  |  |
| UiFrame | Case=OpacityLayers | 6.7 ms | 6.7 ms (0.99x) | 38.0 ms (5.64x) | 45.1 ms (6.69x) | 5.5 ms (0.82x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 2.7 ms | 2.7 ms (1.00x) | 5.0 ms (1.84x) | 10.6 ms (3.94x) | 2.8 ms (1.04x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 6.5 ms | 6.2 ms (0.96x) | 7.6 ms (1.16x) | 34.3 ms (5.26x) | 11.0 ms (1.68x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 3.3 ms | 3.1 ms (0.95x) | 6.4 ms (1.96x) | 15.5 ms (4.76x) | 4.9 ms (1.50x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 4.3 ms | 4.4 ms (1.01x) | 7.7 ms (1.77x) | 21.3 ms (4.91x) | 6.5 ms (1.51x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 8.0 ms | 7.4 ms (0.93x) | 9.9 ms (1.24x) | 36.5 ms (4.58x) | 12.5 ms (1.57x) |  |  |  |
| Processing | Case=Crop | 73.6 us | 74.4 us (1.01x) | 8.1 ms (110.63x) | 8.5 ms (115.10x) | 252 us (3.42x) | 2.9 ms (39.86x) | 196 us (2.66x) |  |
| Processing | Case=Resize | 2.0 ms | 2.6 ms (1.30x) | 3.9 ms (1.95x) | 2.2 ms (1.10x) | 2.6 ms (1.27x) | 33.7 ms (16.69x) | 5.6 ms (2.78x) |  |
| Processing | Case=Rotate | 4.1 ms | 4.1 ms (1.00x) | 8.8 ms (2.18x) | 29.2 ms (7.19x) | 8.8 ms (2.16x) | 587 ms (144.59x) | 28.1 ms (6.92x) |  |
| Processing | Case=Skew | 3.4 ms | 3.4 ms (1.00x) | 6.7 ms (1.97x) | 22.5 ms (6.58x) | 7.4 ms (2.18x) | 588 ms (172.12x) | 25.5 ms (7.48x) |  |
| LargeImages | Case=Blur-1080p | 4.0 ms | 3.9 ms (0.97x) |  |  | 49.3 ms (12.3x) |  |  |  |
| LargeImages | Case=Blur-4K | 18.6 ms | 21.4 ms (1.15x) |  |  | 195 ms (10.5x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 3.0 ms | 3.0 ms (1.00x) | 8.0 ms (2.66x) | 16.1 ms (5.34x) | 31.2 ms (10.34x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 12.8 ms | 12.0 ms (0.93x) | 26.0 ms (2.03x) | 55.0 ms (4.29x) | 125 ms (9.78x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 8.3 ms | 8.5 ms (1.02x) | 6.9 ms (0.83x) | 15.7 ms (1.89x) | 30.2 ms (3.63x) |  |  |  |
| LargeImages | Case=Rotate-4K | 32.3 ms | 23.2 ms (0.72x) | 24.8 ms (0.77x) | 53.4 ms (1.65x) | 122 ms (3.77x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 5.0 ms | 5.0 ms (0.98x) |  |  | 44.0 ms (8.73x) |  |  |  |
| LargeImages | Case=Shadow-4K | 23.2 ms | 23.1 ms (1.00x) |  |  | 183 ms (7.89x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 4.1 ms | 4.3 ms (1.05x) | 6.3 ms (1.54x) | 13.2 ms (3.22x) | 1.5 ms (0.36x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 3.0 ms | 3.0 ms (1.00x) | 3.9 ms (1.29x) | 4.0 ms (1.33x) | 3.0 ms (1.00x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 4.8 ms | 4.8 ms (1.00x) | 38.9 ms (8.06x) | 48.4 ms (10.04x) | 14.0 ms (2.89x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 27.9 ms | 27.7 ms (0.99x) | 116 ms (4.15x) | 116 ms (4.16x) | 25.9 ms (0.93x) |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 6.9 ms | 6.9 ms (1.00x) | 37.8 ms (5.47x) | 44.7 ms (6.46x) | 5.5 ms (0.80x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 3.3 ms | 3.3 ms (0.99x) | 5.0 ms (1.52x) | 10.9 ms (3.32x) | 2.8 ms (0.87x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 6.8 ms | 6.9 ms (1.01x) | 7.6 ms (1.11x) | 34.7 ms (5.08x) | 11.1 ms (1.63x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 7.3 ms | 7.2 ms (0.99x) | 9.7 ms (1.34x) | 36.5 ms (5.01x) | 12.9 ms (1.77x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 26.3 ms | 21.9 ms (0.83x) | 61.6 ms (2.34x) | 91.4 ms (3.48x) | 65.3 ms (2.48x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 28.6 ms | 28.4 ms (1.00x) | 164 ms (5.73x) | 197 ms (6.88x) | 67.6 ms (2.37x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 36.1 ms | 36.2 ms (1.00x) | 541 ms (14.99x) | 538 ms (14.92x) | 43.0 ms (1.19x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 19.5 ms | 19.2 ms (0.98x) | 43.7 ms (2.24x) | 49.5 ms (2.53x) | 31.8 ms (1.63x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 52.0 ms | 54.4 ms (1.05x) | 65.5 ms (1.26x) | 142 ms (2.73x) | 79.0 ms (1.52x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 61.4 ms | 60.8 ms (0.99x) | 77.7 ms (1.27x) | 150 ms (2.44x) | 91.8 ms (1.50x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 4.6 ms | 4.6 ms (1.00x) | 9.3 ms (2.03x) | 19.2 ms (4.20x) | 4.0 ms (0.88x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 3.1 ms | 3.1 ms (1.01x) | 6.4 ms (2.07x) | 5.4 ms (1.73x) | 3.1 ms (1.01x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 6.5 ms | 6.4 ms (1.00x) | 44.6 ms (6.91x) | 53.7 ms (8.31x) | 15.7 ms (2.43x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 28.5 ms | 28.4 ms (1.00x) | 126 ms (4.42x) | 125 ms (4.39x) | 28.2 ms (0.99x) |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 7.8 ms | 8.2 ms (1.04x) | 68.0 ms (8.67x) | 75.9 ms (9.68x) | 6.3 ms (0.80x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.6 ms | 3.7 ms (1.04x) | 6.7 ms (1.87x) | 13.1 ms (3.63x) | 3.6 ms (0.99x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 8.3 ms | 8.4 ms (1.01x) | 12.3 ms (1.48x) | 40.8 ms (4.90x) | 14.1 ms (1.69x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 9.4 ms | 9.4 ms (1.00x) | 15.7 ms (1.68x) | 44.9 ms (4.79x) | 16.2 ms (1.73x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 6.1 ms | 6.0 ms (0.98x) | 15.6 ms (2.54x) | 27.9 ms (4.55x) | 16.3 ms (2.66x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 3.3 ms | 3.3 ms (0.99x) | 11.9 ms (3.62x) | 8.1 ms (2.47x) | 3.4 ms (1.03x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 8.6 ms | 8.5 ms (1.00x) | 54.0 ms (6.30x) | 65.0 ms (7.59x) | 19.6 ms (2.29x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 36.9 ms | 29.8 ms (0.81x) | 164 ms (4.44x) | 146 ms (3.96x) | 33.8 ms (0.92x) |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 9.9 ms | 10.0 ms (1.01x) | 136 ms (13.68x) | 144 ms (14.58x) | 10.0 ms (1.00x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 5.2 ms | 5.3 ms (1.00x) | 12.3 ms (2.36x) | 18.6 ms (3.55x) | 8.3 ms (1.59x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 14.0 ms | 13.1 ms (0.93x) | 23.3 ms (1.66x) | 51.3 ms (3.66x) | 20.9 ms (1.49x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 17.0 ms | 16.2 ms (0.95x) | 27.2 ms (1.60x) | 58.4 ms (3.43x) | 23.4 ms (1.38x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 11.4 ms | 11.4 ms (1.00x) | 28.5 ms (2.49x) | 56.0 ms (4.90x) | 32.3 ms (2.83x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 15.9 ms | 16.0 ms (1.01x) | 90.9 ms (5.73x) | 110 ms (6.94x) | 33.1 ms (2.09x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 18.9 ms | 18.6 ms (0.98x) | 247 ms (13.04x) | 270 ms (14.26x) | 18.2 ms (0.96x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 10.4 ms | 10.3 ms (1.00x) | 23.1 ms (2.23x) | 29.8 ms (2.88x) | 15.8 ms (1.53x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 25.8 ms | 26.2 ms (1.02x) | 38.2 ms (1.48x) | 82.4 ms (3.20x) | 40.5 ms (1.57x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 30.6 ms | 30.6 ms (1.00x) | 46.6 ms (1.52x) | 83.9 ms (2.75x) | 46.1 ms (1.51x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 388 ms | 1.8 ms | 121.1 MB | 1.00 |  |
| - | SDM GPU | 385 ms | 953 us | 121.1 MB | 0.99 | CPU |
| - | ProGPU | 1.71 s | 2.2 ms | 755.3 MB | 4.41 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 457 ms | 975 us | 18.7 KB | 1.18 |  |
| - | SkiaSharp TargetSize | 368 ms | 69.0 us | 22.2 KB | 0.95 |  |
| - | Magick | 1.81 s | 2.3 ms | 116.9 KB | 4.67 |  |
| - | Magick SizeHint | 382 ms | 880 us | 127.3 KB | 0.99 |  |
| - | NetVips | 406 ms | 208 us | 64.5 KB | 1.05 |  |
| - | NetVips FullDecode | 522 ms | 767 us | 83.4 KB | 1.35 |  |
| - | MagicScaler | failed |  |  |  | failed: no result |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 9.5 ms | 13.4 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 49.7 ms | 67.1 us | 2.6 KB | 5.21 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 11.0 ms | 3.1 us | 653 B | 1.15 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.8 ms | 12.3 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 24.9 ms | 223 us | 1.5 KB | 3.66 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.4 ms | 1.3 us | 344 B | 0.94 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 7.7 ms | 48.3 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 27.5 ms | 84.9 us | 2.6 KB | 3.55 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.0 ms | 484 ns | 479 B | 1.03 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.5 ms | 2.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 73.5 ms | 1.2 ms | 3.6 KB | 5.87 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 18.6 ms | 1.7 us | 884 B | 1.49 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 7.5 ms | 7.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 29.2 ms | 573 ns | 2.6 KB | 3.89 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 7.9 ms | 173 ns | 479 B | 1.05 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 9.0 ms | 41.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 34.0 ms | 121 us | 2.6 KB | 3.76 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.2 ms | 2.1 us | 653 B | 1.13 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 65.2 ms | 269 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 393 ms | 1.8 ms | 5.7 KB | 6.03 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 85.0 ms | 71.3 us | 2.4 KB | 1.30 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 43.9 ms | 21.0 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 172 ms | 52.2 us | 5.7 KB | 3.93 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 44.2 ms | 15.4 us | 1.4 KB | 1.01 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 52.2 ms | 23.8 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 200 ms | 903 us | 5.7 KB | 3.83 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 59.7 ms | 10.3 us | 1.4 KB | 1.14 |  |
| Image=large.jpg, Quality=100 | SDM new | 131 ms | 1.6 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | ProGPU | 659 ms | 295 us | 5.7 KB | 5.03 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=100 | SkiaSharp | 155 ms | 76.6 us | 4.6 KB | 1.18 |  |
| Image=large.jpg, Quality=75 | SDM new | 83.0 ms | 40.6 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | ProGPU | 319 ms | 607 us | 5.7 KB | 3.84 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=75 | SkiaSharp | 80.0 ms | 120 us | 2.4 KB | 0.96 |  |
| Image=large.jpg, Quality=90 | SDM new | 102 ms | 219 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | ProGPU | 372 ms | 247 us | 5.7 KB | 3.64 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=90 | SkiaSharp | 111 ms | 30.5 us | 4.6 KB | 1.08 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 15.2 ms | 3.9 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 86.8 ms | 677 us | 3.6 KB | 5.69 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 18.3 ms | 58.6 us | 884 B | 1.20 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.6 ms | 1.9 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 40.3 ms | 8.4 us | 2.6 KB | 3.81 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.2 ms | 7.0 us | 632 B | 0.97 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 12.4 ms | 8.0 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 46.0 ms | 14.1 us | 2.6 KB | 3.71 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.1 ms | 1.2 us | 737 B | 1.06 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.6 ms | 1.2 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 12.9 ms | 8.3 us | 1.9 KB | 4.99 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.3 ms | 612 ns | 434 B | 1.27 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.5 ms | 689 ns | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 5.4 ms | 8.0 us | 1.7 KB | 3.63 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.5 ms | 781 ns | 383 B | 1.03 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.8 ms | 2.5 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 6.2 ms | 2.7 us | 1.7 KB | 3.48 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.1 ms | 30.3 us | 398 B | 1.16 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 10.7 ms | 621 ns | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 56.9 ms | 15.8 us | 2.6 KB | 5.32 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 13.0 ms | 861 ns | 732 B | 1.22 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 6.6 ms | 44.6 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 25.6 ms | 8.6 us | 2.2 KB | 3.91 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.4 ms | 269 ns | 479 B | 0.98 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.6 ms | 1.9 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 28.4 ms | 6.1 us | 2.6 KB | 3.72 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.1 ms | 2.6 us | 490 B | 1.06 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 133 ms | 214 us | 10.1 MB | 1.00 |  |
| - | ProGPU | 656 ms | 2.2 ms | 472.8 MB | 4.93 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 109 ms | 451 us | 1.5 KB | 0.82 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 14.5 ms | 18.8 us | 0 B | 1.00 |  |
| Case=all-states | ProGPU | 12.2 ms | 431 us | 43.3 KB | 0.84 | device: GPU (Apple M1), Metal |
| Case=all-states | ProGPU Readback | 132 ms | 248 us | 263.7 MB | 9.10 | device: GPU (Apple M1), Metal |
| Case=all-states | SkiaSharp | 15.2 ms | 12.9 us | 0 B | 1.05 |  |
| Case=mississippi | SDM new | 288 us | 4.4 us | 8 B | 1.00 |  |
| Case=mississippi | ProGPU | 1.4 ms | 3.4 us | 3.2 KB | 4.93 | device: GPU (Apple M1), Metal |
| Case=mississippi | ProGPU Readback | 4.5 ms | 3.1 us | 7.6 MB | 15.66 | device: GPU (Apple M1), Metal |
| Case=mississippi | SkiaSharp | 171 us | 558 ns | 5 B | 0.59 |  |
| Case=utah | SDM new | 259 us | 833 ns | 8 B | 1.00 |  |
| Case=utah | ProGPU | 1.5 ms | 25.5 us | 3.2 KB | 5.89 | device: GPU (Apple M1), Metal |
| Case=utah | ProGPU Readback | 4.7 ms | 6.3 us | 7.6 MB | 18.08 | device: GPU (Apple M1), Metal |
| Case=utah | SkiaSharp | 134 us | 77 ns | 4 B | 0.52 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 272 us | 1.1 us | 0 B | 1.00 |  |
| Case=Decorated | ProGPU | 1.8 ms | 160 us | 215.6 KB | 6.55 | device: GPU (Apple M1), Metal |
| Case=Decorated | ProGPU Readback | 2.9 ms | 5.1 us | 3.9 MB | 10.77 | device: GPU (Apple M1), Metal |
| Case=Decorated | SkiaSharp | 239 us | 743 ns | 4.1 KB | 0.88 |  |
| Case=Outlined | SDM new | 10.0 ms | 37.7 us | 2.2 MB | 1.00 |  |
| Case=Outlined | ProGPU | 17.6 ms | 80.8 us | 2.1 MB | 1.76 | device: GPU (Apple M1), Metal |
| Case=Outlined | ProGPU Readback | 17.3 ms | 23.7 us | 5.8 MB | 1.73 | device: GPU (Apple M1), Metal |
| Case=Outlined | SkiaSharp | 8.2 ms | 2.6 us | 2.3 KB | 0.82 |  |
| Case=Plain | SDM new | 242 us | 40 ns | 7 B | 1.00 |  |
| Case=Plain | ProGPU | 2.1 ms | 19.8 us | 18.0 KB | 8.48 | device: GPU (Apple M1), Metal |
| Case=Plain | ProGPU Readback | 2.4 ms | 1.2 us | 3.7 MB | 9.71 | device: GPU (Apple M1), Metal |
| Case=Plain | SkiaSharp | 192 us | 364 ns | 4.1 KB | 0.79 |  |
| Case=RepeatedGlyphs | SDM new | 238 us | 90 ns | 7 B | 1.00 |  |
| Case=RepeatedGlyphs | ProGPU | 1.9 ms | 26.4 us | 18.0 KB | 8.17 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | ProGPU Readback | 2.4 ms | 180 ns | 3.7 MB | 10.05 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SkiaSharp | 182 us | 106 ns | 4.1 KB | 0.76 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.7 ms | 56.0 us | 0 B | 1.00 |  |
| Case=DrawBeziers | ProGPU | 1.6 ms | 40.0 us | 134.4 KB | 0.29 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | ProGPU Readback | 2.3 ms | 1.5 us | 3.8 MB | 0.41 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | SkiaSharp | 2.6 ms | 3.2 us | 16.4 KB | 0.46 |  |
| Case=DrawPolygon | SDM new | 860 us | 123 ns | 23 B | 1.00 |  |
| Case=DrawPolygon | ProGPU | 1.9 ms | 22.1 us | 48.7 KB | 2.25 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | ProGPU Readback | 2.3 ms | 3.3 us | 3.7 MB | 2.67 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SkiaSharp | 612 us | 1.9 us | 7.0 KB | 0.71 |  |
| Case=EllipseStressTest | SDM new | 9.5 ms | 1.5 us | 243 B | 1.00 |  |
| Case=EllipseStressTest | ProGPU | 8.3 ms | 52.4 us | 305.6 KB | 0.87 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | ProGPU Readback | 7.3 ms | 6.6 us | 4.0 MB | 0.76 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SkiaSharp | 7.0 ms | 6.5 us | 114 B | 0.74 |  |
| Case=FillPathGradientBrush | SDM new | 1.8 ms | 281 ns | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | ProGPU | 1.6 ms | 2.8 us | 5.3 KB | 0.88 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | ProGPU Readback | 2.7 ms | 3.7 us | 3.7 MB | 1.53 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SkiaSharp | 1.6 ms | 46 ns | 870 B | 0.88 |  |
| Case=FillRectangle | SDM new | 453 us | 192 ns | 11 B | 1.00 |  |
| Case=FillRectangle | ProGPU | 3.1 ms | 37.0 us | 607.1 KB | 6.79 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | ProGPU Readback | 3.5 ms | 5.1 us | 4.3 MB | 7.67 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SkiaSharp | 557 us | 124 ns | 13 B | 1.23 |  |
| Case=FillWithPattern | SDM new | 180 us | 622 ns | 412 B | 1.00 |  |
| Case=FillWithPattern | ProGPU | 1.5 ms | 4.0 us | 3.1 KB | 8.53 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | ProGPU Readback | 2.6 ms | 486 ns | 3.7 MB | 14.65 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SkiaSharp | 368 us | 5.6 us | 200 B | 2.04 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 14.2 ms | 59.1 us | 56 B | 1.00 |  |
| - | ProGPU | 10.5 ms | 62.9 us | 3.3 MB | 0.74 | device: GPU (Apple M1), Metal |
| - | ProGPU Readback | 19.6 ms | 23.8 us | 26.2 MB | 1.38 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 19.6 ms | 31.1 us | 88 B | 1.38 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 2.8 ms | 24.4 us | 123.8 KB | 1.00 | worst frame 10.72 ms, p99 4.67 ms, over 131 frames |
| Case=AnimationTick | SDM GPU | 2.8 ms | 8.4 us | 123.8 KB | 0.99 | worst frame 3.91 ms, p99 3.84 ms, over 131 frames; CPU |
| Case=AnimationTick | ProGPU | 9.0 ms | 190 us | 271.7 KB | 3.21 | worst frame 20.46 ms, p99 18.65 ms, over 148 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | ProGPU Readback | 17.2 ms | 238 us | 16.1 MB | 6.16 | worst frame 24.90 ms, p99 24.90 ms, over 76 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | SkiaSharp | 2.9 ms | 1.4 us | 17.1 KB | 1.02 | worst frame 3.06 ms, p99 2.99 ms, over 428 frames |
| Case=DataGrid | SDM new | 4.2 ms | 5.4 us | 315.2 KB | 1.00 |  |
| Case=DataGrid | SDM GPU | 4.3 ms | 91.3 us | 315.2 KB | 1.03 | CPU |
| Case=DataGrid | ProGPU | 6.2 ms | 139 us | 3.5 MB | 1.46 | device: GPU (Apple M1), Metal |
| Case=DataGrid | ProGPU Readback | 13.2 ms | 83.0 us | 19.3 MB | 3.13 | device: GPU (Apple M1), Metal |
| Case=DataGrid | SkiaSharp | 1.5 ms | 1.6 us | 81.3 KB | 0.34 |  |
| Case=DirtyRegion | SDM new | 148 us | 47 ns | 21.8 KB | 1.00 |  |
| Case=DirtyRegion | SDM GPU | 148 us | 68 ns | 21.8 KB | 1.00 | CPU |
| Case=DirtyRegion | ProGPU | 2.1 ms | 9.8 us | 56.8 KB | 14.38 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | ProGPU Readback | 8.7 ms | 68.7 us | 15.9 MB | 58.79 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SkiaSharp | 97.0 us | 1.1 us | 2.8 KB | 0.66 |  |
| Case=Effects | SDM new | 4.1 ms | 4.5 us | 140.4 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM GPU | 4.5 ms | 218 us | 140.6 KB | 1.10 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; CPU |
| Case=Effects | ProGPU | 36.7 ms | 234 us | 15.3 MB | 8.94 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | ProGPU Readback | 47.0 ms | 56.5 us | 31.1 MB | 11.44 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | SkiaSharp | 14.1 ms | 32.5 us | 17.4 KB | 3.43 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 6.7 ms | 15.7 us | 176.4 KB | 1.00 |  |
| Case=OpacityLayers | SDM GPU | 6.7 ms | 24.3 us | 176.4 KB | 0.99 | CPU |
| Case=OpacityLayers | ProGPU | 38.0 ms | 70.7 us | 2.3 MB | 5.64 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | ProGPU Readback | 45.1 ms | 154 us | 18.2 MB | 6.69 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SkiaSharp | 5.5 ms | 1.3 us | 5.8 KB | 0.82 |  |
| Case=WindowFrame-1080p | SDM new | 2.7 ms | 9.6 us | 122.1 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM GPU | 2.7 ms | 10.8 us | 122.1 KB | 1.00 | CPU |
| Case=WindowFrame-1080p | ProGPU | 5.0 ms | 34.5 us | 254.0 KB | 1.84 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | ProGPU Readback | 10.6 ms | 26.9 us | 16.1 MB | 3.94 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SkiaSharp | 2.8 ms | 219 ns | 17.2 KB | 1.04 |  |
| Case=WindowFrame-4K | SDM new | 6.5 ms | 122 us | 122.2 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM GPU | 6.2 ms | 2.7 us | 122.2 KB | 0.96 | CPU |
| Case=WindowFrame-4K | ProGPU | 7.6 ms | 39.1 us | 254.2 KB | 1.16 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | ProGPU Readback | 34.3 ms | 40.4 us | 63.5 MB | 5.26 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SkiaSharp | 11.0 ms | 2.6 us | 17.4 KB | 1.68 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 3.3 ms | 49.3 us | 126.4 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM GPU | 3.1 ms | 12.4 us | 126.4 KB | 0.95 | CPU |
| Case=WindowFrameZoom-1.25 | ProGPU | 6.4 ms | 25.1 us | 254.0 KB | 1.96 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 15.5 ms | 4.1 us | 25.0 MB | 4.76 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.9 ms | 2.3 us | 17.2 KB | 1.50 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 4.3 ms | 14.6 us | 126.5 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM GPU | 4.4 ms | 20.6 us | 126.5 KB | 1.01 | CPU |
| Case=WindowFrameZoom-1.5 | ProGPU | 7.7 ms | 13.0 us | 254.1 KB | 1.77 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 21.3 ms | 21.9 us | 35.8 MB | 4.91 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.5 ms | 3.5 us | 17.3 KB | 1.51 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 8.0 ms | 165 us | 68.9 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM GPU | 7.4 ms | 7.7 us | 68.9 KB | 0.93 | CPU |
| Case=WindowFrameZoom-2.0 | ProGPU | 9.9 ms | 436 us | 254.4 KB | 1.24 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 36.5 ms | 42.6 us | 63.5 MB | 4.58 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.5 ms | 49.6 us | 17.5 KB | 1.57 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 73.6 us | 43 ns | 288 B | 1.00 |  |
| Case=Crop | SDM GPU | 74.4 us | 339 ns | 288 B | 1.01 | CPU |
| Case=Crop | ProGPU | 8.1 ms | 66.4 us | 10.7 MB | 110.63 | device: GPU (Apple M1), Metal |
| Case=Crop | ProGPU Readback | 8.5 ms | 94.6 us | 10.7 MB | 115.10 | device: GPU (Apple M1), Metal |
| Case=Crop | SkiaSharp | 252 us | 66 ns | 184 B | 3.42 |  |
| Case=Crop | Magick | 2.9 ms | 418 ns | 2.2 KB | 39.86 |  |
| Case=Crop | NetVips | 196 us | 110 ns | 2.1 KB | 2.66 |  |
| Case=Resize | SDM new | 2.0 ms | 9.9 us | 1.1 MB | 1.00 |  |
| Case=Resize | SDM GPU | 2.6 ms | 50.8 us | 1.1 MB | 1.30 | CPU |
| Case=Resize | ProGPU | 3.9 ms | 40.0 us | 689.0 KB | 1.95 | device: GPU (Apple M1), Metal |
| Case=Resize | ProGPU Readback | 2.2 ms | 3.9 us | 2.0 MB | 1.10 | device: GPU (Apple M1), Metal |
| Case=Resize | SkiaSharp | 2.6 ms | 5.0 us | 260 B | 1.27 |  |
| Case=Resize | Magick | 33.7 ms | 298 us | 3.0 KB | 16.69 |  |
| Case=Resize | NetVips | 5.6 ms | 36.7 us | 2.3 KB | 2.78 |  |
| Case=Rotate | SDM new | 4.1 ms | 4.8 us | 366.6 KB | 1.00 |  |
| Case=Rotate | SDM GPU | 4.1 ms | 4.3 us | 366.7 KB | 1.00 | CPU |
| Case=Rotate | ProGPU | 8.8 ms | 11.2 us | 22.2 MB | 2.18 | device: GPU (Apple M1), Metal |
| Case=Rotate | ProGPU Readback | 29.2 ms | 40.6 us | 66.7 MB | 7.19 | device: GPU (Apple M1), Metal |
| Case=Rotate | SkiaSharp | 8.8 ms | 5.4 us | 526 B | 2.16 |  |
| Case=Rotate | Magick | 587 ms | 1.8 ms | 5.9 KB | 144.59 |  |
| Case=Rotate | NetVips | 28.1 ms | 62.6 us | 2.9 KB | 6.92 |  |
| Case=Skew | SDM new | 3.4 ms | 2.9 us | 269.7 KB | 1.00 |  |
| Case=Skew | SDM GPU | 3.4 ms | 4.9 us | 294.8 KB | 1.00 | CPU |
| Case=Skew | ProGPU | 6.7 ms | 53.4 us | 16.8 MB | 1.97 | device: GPU (Apple M1), Metal |
| Case=Skew | ProGPU Readback | 22.5 ms | 17.8 us | 50.3 MB | 6.58 | device: GPU (Apple M1), Metal |
| Case=Skew | SkiaSharp | 7.4 ms | 5.1 us | 407 B | 2.18 |  |
| Case=Skew | Magick | 588 ms | 190 us | 5.9 KB | 172.12 |  |
| Case=Skew | NetVips | 25.5 ms | 29.6 us | 2.6 KB | 7.48 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 4.0 ms | 14.2 us | 8.1 KB | 1.00 |  |
| Case=Blur-1080p | SDM GPU | 3.9 ms | 39.2 us | 8.2 KB | 0.97 | CPU |
| Case=Blur-1080p | SkiaSharp | 49.3 ms | 27.0 us | 320 B | 12.3 | measured again, see the notes |
| Case=Blur-4K | SDM new | 18.6 ms | 146 us | 8.7 KB | 1.00 |  |
| Case=Blur-4K | SDM GPU | 21.4 ms | 812 us | 8.8 KB | 1.15 | CPU |
| Case=Blur-4K | SkiaSharp | 195 ms | 1.4 ms | 3.9 KB | 10.5 | measured again, see the notes |
| Case=Enlarge-1080p | SDM new | 3.0 ms | 5.1 us | 1.2 MB | 1.00 |  |
| Case=Enlarge-1080p | SDM GPU | 3.0 ms | 8.3 us | 1.2 MB | 1.00 | CPU |
| Case=Enlarge-1080p | ProGPU | 8.0 ms | 118 us | 984 B | 2.66 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | ProGPU Readback | 16.1 ms | 281 us | 15.8 MB | 5.34 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SkiaSharp | 31.2 ms | 17.9 us | 1.0 KB | 10.34 |  |
| Case=Enlarge-4K | SDM new | 12.8 ms | 448 us | 2.3 MB | 1.00 |  |
| Case=Enlarge-4K | SDM GPU | 12.0 ms | 41.8 us | 2.3 MB | 0.93 | CPU |
| Case=Enlarge-4K | ProGPU | 26.0 ms | 92.3 us | 1.7 KB | 2.03 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | ProGPU Readback | 55.0 ms | 103 us | 63.3 MB | 4.29 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SkiaSharp | 125 ms | 9.7 us | 3.7 KB | 9.78 |  |
| Case=Rotate-1080p | SDM new | 8.3 ms | 20.8 us | 292.8 KB | 1.00 |  |
| Case=Rotate-1080p | SDM GPU | 8.5 ms | 75.8 us | 293.6 KB | 1.02 | GPU calls per operation: 0.01 |
| Case=Rotate-1080p | ProGPU | 6.9 ms | 8.4 us | 1.1 KB | 0.83 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | ProGPU Readback | 15.7 ms | 22.5 us | 15.8 MB | 1.89 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SkiaSharp | 30.2 ms | 31.4 us | 1.0 KB | 3.63 |  |
| Case=Rotate-4K | SDM new | 32.3 ms | 280 us | 486.0 KB | 1.00 |  |
| Case=Rotate-4K | SDM GPU | 23.2 ms | 355 us | 36.8 KB | 0.72 | GPU calls per operation: 1 |
| Case=Rotate-4K | ProGPU | 24.8 ms | 40.0 us | 1.6 KB | 0.77 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | ProGPU Readback | 53.4 ms | 208 us | 63.3 MB | 1.65 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SkiaSharp | 122 ms | 10.6 us | 3.7 KB | 3.77 |  |
| Case=Shadow-1080p | SDM new | 5.0 ms | 7.0 us | 10.3 KB | 1.00 |  |
| Case=Shadow-1080p | SDM GPU | 5.0 ms | 14.3 us | 10.1 KB | 0.98 | CPU |
| Case=Shadow-1080p | SkiaSharp | 44.0 ms | 78.0 us | 1.0 KB | 8.73 |  |
| Case=Shadow-4K | SDM new | 23.2 ms | 205 us | 11.1 KB | 1.00 |  |
| Case=Shadow-4K | SDM GPU | 23.1 ms | 62.1 us | 11.1 KB | 1.00 | CPU |
| Case=Shadow-4K | SkiaSharp | 183 ms | 710 us | 3.7 KB | 7.89 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 4.1 ms | 59.5 us | 315.2 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SDM GPU | 4.3 ms | 126 us | 315.2 KB | 1.05 | CPU |
| Workers=1, Workload=DataGrid | ProGPU | 6.3 ms | 135 us | 3.5 MB | 1.54 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | ProGPU Readback | 13.2 ms | 100 us | 19.3 MB | 3.22 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.5 ms | 4.7 us | 81.3 KB | 0.36 |  |
| Workers=1, Workload=DrawScene | SDM new | 3.0 ms | 18.1 us | 143 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM GPU | 3.0 ms | 2.0 us | 122 B | 1.00 | CPU |
| Workers=1, Workload=DrawScene | ProGPU | 3.9 ms | 70.8 us | 236.3 KB | 1.29 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | ProGPU Readback | 4.0 ms | 39.4 us | 3.9 MB | 1.33 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.0 ms | 548 ns | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 4.8 ms | 82.3 us | 140.6 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM GPU | 4.8 ms | 29.1 us | 140.9 KB | 1.00 | CPU |
| Workers=1, Workload=Effects | ProGPU | 38.9 ms | 558 us | 15.3 MB | 8.06 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | ProGPU Readback | 48.4 ms | 476 us | 31.1 MB | 10.04 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SkiaSharp | 14.0 ms | 8.7 us | 17.4 KB | 2.89 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 27.9 ms | 95.1 us | 372.2 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 27.7 ms | 81.2 us | 372.2 KB | 0.99 | CPU |
| Workers=1, Workload=LoadResizeSave | ProGPU | 116 ms | 482 us | 57.4 MB | 4.15 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 116 ms | 747 us | 57.4 MB | 4.16 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 25.9 ms | 11.5 us | 3.0 KB | 0.93 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 6.9 ms | 11.8 us | 176.4 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM GPU | 6.9 ms | 4.0 us | 176.4 KB | 1.00 | CPU |
| Workers=1, Workload=OpacityLayers | ProGPU | 37.8 ms | 80.7 us | 2.3 MB | 5.47 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 44.7 ms | 286 us | 18.2 MB | 6.46 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 5.5 ms | 722 ns | 5.8 KB | 0.80 |  |
| Workers=1, Workload=WindowFrame | SDM new | 3.3 ms | 12.8 us | 122.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM GPU | 3.3 ms | 11.0 us | 122.1 KB | 0.99 | CPU |
| Workers=1, Workload=WindowFrame | ProGPU | 5.0 ms | 84.0 us | 254.0 KB | 1.52 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 10.9 ms | 8.9 us | 16.1 MB | 3.32 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SkiaSharp | 2.8 ms | 1.4 us | 17.2 KB | 0.87 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 6.8 ms | 18.3 us | 122.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM GPU | 6.9 ms | 3.2 us | 122.2 KB | 1.01 | CPU |
| Workers=1, Workload=WindowFrame4K | ProGPU | 7.6 ms | 28.5 us | 254.2 KB | 1.11 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 34.7 ms | 52.1 us | 63.5 MB | 5.08 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 11.1 ms | 27.5 us | 17.4 KB | 1.63 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 7.3 ms | 16.6 us | 68.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM GPU | 7.2 ms | 18.5 us | 68.9 KB | 0.99 | CPU |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 9.7 ms | 516 us | 254.3 KB | 1.34 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 36.5 ms | 25.0 us | 63.5 MB | 5.01 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 12.9 ms | 66.1 us | 17.5 KB | 1.77 |  |
| Workers=16, Workload=DataGrid | SDM new | 26.3 ms | 4.6 ms | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM GPU | 21.9 ms | 318 us | 4.9 MB | 0.83 | CPU |
| Workers=16, Workload=DataGrid | ProGPU | 61.6 ms | 7.2 ms | 55.4 MB | 2.34 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | ProGPU Readback | 91.4 ms | 3.6 ms | 308.5 MB | 3.48 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SkiaSharp | 65.3 ms | 267 us | 1.3 MB | 2.48 |  |
| Workers=16, Workload=Effects | SDM new | 28.6 ms | 26.5 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM GPU | 28.4 ms | 162 us | 2.0 MB | 1.00 | CPU |
| Workers=16, Workload=Effects | ProGPU | 164 ms | 1.2 ms | 244.0 MB | 5.73 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | ProGPU Readback | 197 ms | 9.6 ms | 497.2 MB | 6.88 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SkiaSharp | 67.6 ms | 415 us | 275.4 KB | 2.37 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 36.1 ms | 230 us | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM GPU | 36.2 ms | 144 us | 2.8 MB | 1.00 | CPU |
| Workers=16, Workload=OpacityLayers | ProGPU | 541 ms | 7.0 ms | 37.2 MB | 14.99 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 538 ms | 2.0 ms | 290.4 MB | 14.92 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 43.0 ms | 1.2 ms | 91.1 KB | 1.19 |  |
| Workers=16, Workload=WindowFrame | SDM new | 19.5 ms | 352 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM GPU | 19.2 ms | 75.9 us | 1.9 MB | 0.98 | CPU |
| Workers=16, Workload=WindowFrame | ProGPU | 43.7 ms | 431 us | 4.0 MB | 2.24 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 49.5 ms | 1.2 ms | 257.1 MB | 2.53 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SkiaSharp | 31.8 ms | 255 us | 274.8 KB | 1.63 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 52.0 ms | 250 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM GPU | 54.4 ms | 1.1 ms | 1.9 MB | 1.05 | CPU |
| Workers=16, Workload=WindowFrame4K | ProGPU | 65.5 ms | 611 us | 4.0 MB | 1.26 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 142 ms | 873 us | 1016.5 MB | 2.73 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 79.0 ms | 971 us | 275.9 KB | 1.52 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 61.4 ms | 849 us | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM GPU | 60.8 ms | 593 us | 1.1 MB | 0.99 | CPU |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 77.7 ms | 2.5 ms | 4.0 MB | 1.27 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 150 ms | 5.2 ms | 1016.5 MB | 2.44 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 91.8 ms | 512 us | 275.9 KB | 1.50 |  |
| Workers=2, Workload=DataGrid | SDM new | 4.6 ms | 4.0 us | 630.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM GPU | 4.6 ms | 17.1 us | 630.2 KB | 1.00 | CPU |
| Workers=2, Workload=DataGrid | ProGPU | 9.3 ms | 318 us | 6.9 MB | 2.03 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | ProGPU Readback | 19.2 ms | 92.8 us | 38.6 MB | 4.20 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SkiaSharp | 4.0 ms | 12.9 us | 162.6 KB | 0.88 |  |
| Workers=2, Workload=DrawScene | SDM new | 3.1 ms | 1.7 us | 125 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM GPU | 3.1 ms | 22.3 us | 94 B | 1.01 | CPU |
| Workers=2, Workload=DrawScene | ProGPU | 6.4 ms | 8.4 us | 472.6 KB | 2.07 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | ProGPU Readback | 5.4 ms | 10.3 us | 7.8 MB | 1.73 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.1 ms | 605 ns | 16.7 KB | 1.01 |  |
| Workers=2, Workload=Effects | SDM new | 6.5 ms | 9.0 us | 273.5 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM GPU | 6.4 ms | 18.6 us | 273.3 KB | 1.00 | CPU |
| Workers=2, Workload=Effects | ProGPU | 44.6 ms | 56.2 us | 30.5 MB | 6.91 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | ProGPU Readback | 53.7 ms | 383 us | 62.2 MB | 8.31 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SkiaSharp | 15.7 ms | 191 us | 34.5 KB | 2.43 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 28.5 ms | 9.5 us | 742.9 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM GPU | 28.4 ms | 9.7 us | 742.9 KB | 1.00 | CPU |
| Workers=2, Workload=LoadResizeSave | ProGPU | 126 ms | 321 us | 114.8 MB | 4.42 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 125 ms | 104 us | 114.8 MB | 4.39 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 28.2 ms | 5.2 us | 5.7 KB | 0.99 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 7.8 ms | 12.3 us | 352.3 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM GPU | 8.2 ms | 65.3 us | 352.4 KB | 1.04 | CPU |
| Workers=2, Workload=OpacityLayers | ProGPU | 68.0 ms | 1.4 ms | 4.6 MB | 8.67 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 75.9 ms | 1.8 ms | 36.3 MB | 9.68 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 6.3 ms | 5.5 us | 11.4 KB | 0.80 |  |
| Workers=2, Workload=WindowFrame | SDM new | 3.6 ms | 8.1 us | 244.1 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM GPU | 3.7 ms | 69.4 us | 244.1 KB | 1.04 | CPU |
| Workers=2, Workload=WindowFrame | ProGPU | 6.7 ms | 41.0 us | 507.9 KB | 1.87 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 13.1 ms | 20.2 us | 32.1 MB | 3.63 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SkiaSharp | 3.6 ms | 35.5 us | 34.3 KB | 0.99 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 8.3 ms | 4.8 us | 244.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM GPU | 8.4 ms | 41.9 us | 244.2 KB | 1.01 | CPU |
| Workers=2, Workload=WindowFrame4K | ProGPU | 12.3 ms | 159 us | 508.2 KB | 1.48 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 40.8 ms | 116 us | 127.1 MB | 4.90 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 14.1 ms | 15.0 us | 34.6 KB | 1.69 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 9.4 ms | 4.8 us | 137.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM GPU | 9.4 ms | 6.7 us | 137.7 KB | 1.00 | CPU |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 15.7 ms | 633 us | 508.2 KB | 1.68 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 44.9 ms | 1.3 ms | 127.1 MB | 4.79 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 16.2 ms | 11.3 us | 34.7 KB | 1.73 |  |
| Workers=4, Workload=DataGrid | SDM new | 6.1 ms | 39.4 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM GPU | 6.0 ms | 16.5 us | 1.2 MB | 0.98 | CPU |
| Workers=4, Workload=DataGrid | ProGPU | 15.6 ms | 549 us | 13.8 MB | 2.54 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | ProGPU Readback | 27.9 ms | 578 us | 77.1 MB | 4.55 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SkiaSharp | 16.3 ms | 39.0 us | 325.5 KB | 2.66 |  |
| Workers=4, Workload=DrawScene | SDM new | 3.3 ms | 1.4 us | 125 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM GPU | 3.3 ms | 2.3 us | 125 B | 0.99 | CPU |
| Workers=4, Workload=DrawScene | ProGPU | 11.9 ms | 70.2 us | 945.4 KB | 3.62 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | ProGPU Readback | 8.1 ms | 33.8 us | 15.6 MB | 2.47 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SkiaSharp | 3.4 ms | 11.3 us | 33.2 KB | 1.03 |  |
| Workers=4, Workload=Effects | SDM new | 8.6 ms | 8.4 us | 523.6 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM GPU | 8.5 ms | 50.0 us | 525.6 KB | 1.00 | CPU |
| Workers=4, Workload=Effects | ProGPU | 54.0 ms | 141 us | 61.0 MB | 6.30 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | ProGPU Readback | 65.0 ms | 353 us | 124.3 MB | 7.59 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SkiaSharp | 19.6 ms | 108 us | 69.3 KB | 2.29 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 36.9 ms | 250 us | 1.4 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM GPU | 29.8 ms | 19.3 us | 1.4 MB | 0.81 | CPU |
| Workers=4, Workload=LoadResizeSave | ProGPU | 164 ms | 8.3 ms | 229.6 MB | 4.44 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 146 ms | 255 us | 229.6 MB | 3.96 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 33.8 ms | 803 us | 10.3 KB | 0.92 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 9.9 ms | 37.1 us | 704.8 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM GPU | 10.0 ms | 11.7 us | 704.6 KB | 1.01 | CPU |
| Workers=4, Workload=OpacityLayers | ProGPU | 136 ms | 1.2 ms | 9.3 MB | 13.68 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 144 ms | 862 us | 72.6 MB | 14.58 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 10.0 ms | 33.2 us | 22.8 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM new | 5.2 ms | 11.6 us | 488.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM GPU | 5.3 ms | 2.2 us | 488.2 KB | 1.00 | CPU |
| Workers=4, Workload=WindowFrame | ProGPU | 12.3 ms | 30.4 us | 1015.7 KB | 2.36 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 18.6 ms | 110 us | 64.3 MB | 3.55 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SkiaSharp | 8.3 ms | 464 us | 68.6 KB | 1.59 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 14.0 ms | 354 us | 488.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM GPU | 13.1 ms | 17.9 us | 488.6 KB | 0.93 | CPU |
| Workers=4, Workload=WindowFrame4K | ProGPU | 23.3 ms | 158 us | 1016.3 KB | 1.66 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 51.3 ms | 580 us | 254.1 MB | 3.66 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 20.9 ms | 82.5 us | 69.0 KB | 1.49 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 17.0 ms | 832 us | 275.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM GPU | 16.2 ms | 814 us | 275.1 KB | 0.95 | CPU |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 27.2 ms | 2.1 ms | 1016.4 KB | 1.60 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 58.4 ms | 215 us | 254.1 MB | 3.43 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 23.4 ms | 56.7 us | 69.1 KB | 1.38 |  |
| Workers=8, Workload=DataGrid | SDM new | 11.4 ms | 65.0 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM GPU | 11.4 ms | 47.1 us | 2.5 MB | 1.00 | CPU |
| Workers=8, Workload=DataGrid | ProGPU | 28.5 ms | 2.3 ms | 27.7 MB | 2.49 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | ProGPU Readback | 56.0 ms | 1.3 ms | 154.3 MB | 4.90 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SkiaSharp | 32.3 ms | 215 us | 651.1 KB | 2.83 |  |
| Workers=8, Workload=Effects | SDM new | 15.9 ms | 75.9 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | SDM GPU | 16.0 ms | 369 us | 1.0 MB | 1.01 | CPU |
| Workers=8, Workload=Effects | ProGPU | 90.9 ms | 2.6 ms | 122.1 MB | 5.73 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | ProGPU Readback | 110 ms | 7.2 ms | 248.7 MB | 6.94 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SkiaSharp | 33.1 ms | 102 us | 137.5 KB | 2.09 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 18.9 ms | 176 us | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM GPU | 18.6 ms | 141 us | 1.4 MB | 0.98 | CPU |
| Workers=8, Workload=OpacityLayers | ProGPU | 247 ms | 8.9 ms | 18.6 MB | 13.04 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 270 ms | 5.6 ms | 145.1 MB | 14.26 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 18.2 ms | 68.3 us | 45.5 KB | 0.96 |  |
| Workers=8, Workload=WindowFrame | SDM new | 10.4 ms | 38.0 us | 976.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM GPU | 10.3 ms | 20.1 us | 976.5 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrame | ProGPU | 23.1 ms | 75.8 us | 2.0 MB | 2.23 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 29.8 ms | 276 us | 128.6 MB | 2.88 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SkiaSharp | 15.8 ms | 17.5 us | 137.4 KB | 1.53 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 25.8 ms | 138 us | 977.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM GPU | 26.2 ms | 403 us | 977.0 KB | 1.02 | CPU |
| Workers=8, Workload=WindowFrame4K | ProGPU | 38.2 ms | 2.9 ms | 2.0 MB | 1.48 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 82.4 ms | 1.4 ms | 508.3 MB | 3.20 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 40.5 ms | 230 us | 137.9 KB | 1.57 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 30.6 ms | 158 us | 550.6 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM GPU | 30.6 ms | 410 us | 550.6 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 46.6 ms | 1.4 ms | 2.0 MB | 1.52 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 83.9 ms | 2.9 ms | 508.3 MB | 2.75 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 46.1 ms | 264 us | 137.9 KB | 1.51 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 244 | 438 | 651 | 1.80x | 2.67x | 315.2 KB | 315.2 KB | 1.00x |  |
| DataGrid | SDM GPU | 232 | 438 | 662 | 1.88x | 2.85x | 315.2 KB | 315.2 KB | 1.02x | CPU |
| DataGrid | ProGPU | 158 | 216 | 256 | 1.36x | 1.62x | 3.5 MB | 3.5 MB | 0.39x | device: GPU (Apple M1), Metal |
| DataGrid | ProGPU Readback | 75.7 | 104 | 143 | 1.38x | 1.89x | 19.3 MB | 19.3 MB | 0.22x | device: GPU (Apple M1), Metal |
| DataGrid | SkiaSharp | 668 | 498 | 245 | 0.75x | 0.37x | 81.3 KB | 81.4 KB | 0.38x |  |
| DrawScene | SDM new | 330 | 644 | 1218 | 1.95x | 3.70x | 143 B | 31 B | 1.00x |  |
| DrawScene | SDM GPU | 331 | 638 | 1228 | 1.93x | 3.71x | 122 B | 31 B | 1.01x | CPU |
| DrawScene | ProGPU | 255 | 312 | 336 | 1.22x | 1.32x | 236.3 KB | 236.3 KB | 0.28x | device: GPU (Apple M1), Metal |
| DrawScene | ProGPU Readback | 248 | 373 | 492 | 1.50x | 1.98x | 3.9 MB | 3.9 MB | 0.40x | device: GPU (Apple M1), Metal |
| DrawScene | SkiaSharp | 331 | 639 | 1187 | 1.93x | 3.59x | 8.3 KB | 8.3 KB | 0.97x |  |
| Effects | SDM new | 207 | 310 | 467 | 1.49x | 2.25x | 140.6 KB | 130.9 KB | 1.00x |  |
| Effects | SDM GPU | 208 | 310 | 468 | 1.49x | 2.25x | 140.9 KB | 131.4 KB | 1.00x | CPU |
| Effects | ProGPU | 25.7 | 44.8 | 74.1 | 1.74x | 2.88x | 15.3 MB | 15.3 MB | 0.16x | device: GPU (Apple M1), Metal |
| Effects | ProGPU Readback | 20.6 | 37.3 | 61.5 | 1.80x | 2.98x | 31.1 MB | 31.1 MB | 0.13x | device: GPU (Apple M1), Metal |
| Effects | SkiaSharp | 71.6 | 127 | 204 | 1.78x | 2.84x | 17.4 KB | 17.3 KB | 0.44x |  |
| LoadResizeSave | SDM new | 35.8 | 70.1 | 108 | 1.96x | 3.02x | 372.2 KB | 371.1 KB | 1.00x |  |
| LoadResizeSave | SDM GPU | 36.1 | 70.4 | 134 | 1.95x | 3.71x | 372.2 KB | 371.1 KB | 1.24x | CPU |
| LoadResizeSave | ProGPU | 8.6 | 15.9 | 24.4 | 1.84x | 2.83x | 57.4 MB | 57.4 MB | 0.23x | device: GPU (Apple M1), Metal |
| LoadResizeSave | ProGPU Readback | 8.6 | 16.0 | 27.4 | 1.86x | 3.18x | 57.4 MB | 57.4 MB | 0.25x | device: GPU (Apple M1), Metal |
| LoadResizeSave | SkiaSharp | 38.5 | 71.0 | 118 | 1.84x | 3.07x | 3.0 KB | 2.6 KB | 1.09x |  |
| OpacityLayers | SDM new | 145 | 255 | 404 | 1.76x | 2.79x | 176.4 KB | 176.2 KB | 1.00x |  |
| OpacityLayers | SDM GPU | 145 | 245 | 402 | 1.69x | 2.77x | 176.4 KB | 176.2 KB | 0.99x | CPU |
| OpacityLayers | ProGPU | 26.4 | 29.4 | 29.5 | 1.11x | 1.12x | 2.3 MB | 2.3 MB | 0.07x | device: GPU (Apple M1), Metal |
| OpacityLayers | ProGPU Readback | 22.4 | 26.3 | 27.7 | 1.18x | 1.24x | 18.2 MB | 18.2 MB | 0.07x | device: GPU (Apple M1), Metal |
| OpacityLayers | SkiaSharp | 181 | 319 | 402 | 1.77x | 2.23x | 5.8 KB | 5.7 KB | 1.00x |  |
| WindowFrame | SDM new | 305 | 554 | 765 | 1.81x | 2.50x | 122.1 KB | 122.1 KB | 1.00x |  |
| WindowFrame | SDM GPU | 307 | 535 | 762 | 1.74x | 2.48x | 122.1 KB | 122.1 KB | 1.00x | CPU |
| WindowFrame | ProGPU | 201 | 297 | 324 | 1.48x | 1.62x | 254.0 KB | 253.9 KB | 0.42x | device: GPU (Apple M1), Metal |
| WindowFrame | ProGPU Readback | 91.9 | 153 | 215 | 1.66x | 2.34x | 16.1 MB | 16.1 MB | 0.28x | device: GPU (Apple M1), Metal |
| WindowFrame | SkiaSharp | 352 | 562 | 480 | 1.60x | 1.36x | 17.2 KB | 17.1 KB | 0.63x |  |
| WindowFrame4K | SDM new | 146 | 240 | 285 | 1.64x | 1.95x | 122.2 KB | 122.1 KB | 1.00x |  |
| WindowFrame4K | SDM GPU | 145 | 238 | 306 | 1.64x | 2.12x | 122.2 KB | 122.1 KB | 1.07x | CPU |
| WindowFrame4K | ProGPU | 132 | 162 | 172 | 1.23x | 1.31x | 254.2 KB | 254.1 KB | 0.60x | device: GPU (Apple M1), Metal |
| WindowFrame4K | ProGPU Readback | 28.8 | 49.1 | 78.0 | 1.70x | 2.70x | 63.5 MB | 63.5 MB | 0.27x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SkiaSharp | 90.0 | 142 | 191 | 1.58x | 2.12x | 17.4 KB | 17.3 KB | 0.67x |  |
| WindowFrameZoom2 | SDM new | 137 | 214 | 235 | 1.56x | 1.71x | 68.9 KB | 68.8 KB | 1.00x |  |
| WindowFrameZoom2 | SDM GPU | 138 | 213 | 246 | 1.54x | 1.78x | 68.9 KB | 68.8 KB | 1.05x | CPU |
| WindowFrameZoom2 | ProGPU | 103 | 127 | 147 | 1.24x | 1.43x | 254.3 KB | 254.1 KB | 0.63x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | ProGPU Readback | 27.4 | 44.6 | 68.5 | 1.63x | 2.50x | 63.5 MB | 63.5 MB | 0.29x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SkiaSharp | 77.4 | 124 | 171 | 1.60x | 2.20x | 17.5 KB | 17.3 KB | 0.73x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 305 | 554 | 765 | 772 | 820 | 91% | 63% | 32% | 17% |
| WindowFrame | SDM GPU | 307 | 535 | 762 | 774 | 833 | 87% | 62% | 31% | 17% |
| WindowFrame | ProGPU | 201 | 297 | 324 | 346 | 366 | 74% | 40% | 22% | 11% |
| WindowFrame | ProGPU Readback | 91.9 | 153 | 215 | 269 | 323 | 83% | 59% | 37% | 22% |
| WindowFrame | SkiaSharp | 352 | 562 | 480 | 505 | 503 | 80% | 34% | 18% | 9% |
| WindowFrame4K | SDM new | 146 | 240 | 285 | 310 | 307 | 82% | 49% | 26% | 13% |
| WindowFrame4K | SDM GPU | 145 | 238 | 306 | 305 | 294 | 82% | 53% | 26% | 13% |
| WindowFrame4K | ProGPU | 132 | 162 | 172 | 209 | 244 | 62% | 33% | 20% | 12% |
| WindowFrame4K | ProGPU Readback | 28.8 | 49.1 | 78.0 | 97.1 | 113 | 85% | 68% | 42% | 24% |
| WindowFrame4K | SkiaSharp | 90.0 | 142 | 191 | 198 | 202 | 79% | 53% | 27% | 14% |
| WindowFrameZoom2 | SDM new | 137 | 214 | 235 | 262 | 261 | 78% | 43% | 24% | 12% |
| WindowFrameZoom2 | SDM GPU | 138 | 213 | 246 | 262 | 263 | 77% | 45% | 24% | 12% |
| WindowFrameZoom2 | ProGPU | 103 | 127 | 147 | 172 | 206 | 62% | 36% | 21% | 13% |
| WindowFrameZoom2 | ProGPU Readback | 27.4 | 44.6 | 68.5 | 95.3 | 107 | 81% | 63% | 44% | 24% |
| WindowFrameZoom2 | SkiaSharp | 77.4 | 124 | 171 | 173 | 174 | 80% | 55% | 28% | 14% |
| DataGrid | SDM new | 244 | 438 | 651 | 700 | 608 | 90% | 67% | 36% | 16% |
| DataGrid | SDM GPU | 232 | 438 | 662 | 702 | 732 | 94% | 71% | 38% | 20% |
| DataGrid | ProGPU | 158 | 216 | 256 | 281 | 260 | 68% | 40% | 22% | 10% |
| DataGrid | ProGPU Readback | 75.7 | 104 | 143 | 143 | 175 | 69% | 47% | 24% | 14% |
| DataGrid | SkiaSharp | 668 | 498 | 245 | 247 | 245 | 37% | 9% | 5% | 2% |
| OpacityLayers | SDM new | 145 | 255 | 404 | 422 | 443 | 88% | 70% | 37% | 19% |
| OpacityLayers | SDM GPU | 145 | 245 | 402 | 430 | 442 | 84% | 69% | 37% | 19% |
| OpacityLayers | ProGPU | 26.4 | 29.4 | 29.5 | 32.4 | 29.6 | 56% | 28% | 15% | 7% |
| OpacityLayers | ProGPU Readback | 22.4 | 26.3 | 27.7 | 29.6 | 29.7 | 59% | 31% | 17% | 8% |
| OpacityLayers | SkiaSharp | 181 | 319 | 402 | 440 | 372 | 88% | 56% | 30% | 13% |
| Effects | SDM new | 207 | 310 | 467 | 504 | 560 | 75% | 56% | 30% | 17% |
| Effects | SDM GPU | 208 | 310 | 468 | 499 | 562 | 75% | 56% | 30% | 17% |
| Effects | ProGPU | 25.7 | 44.8 | 74.1 | 88.0 | 97.7 | 87% | 72% | 43% | 24% |
| Effects | ProGPU Readback | 20.6 | 37.3 | 61.5 | 72.6 | 81.4 | 90% | 74% | 44% | 25% |
| Effects | SkiaSharp | 71.6 | 127 | 204 | 241 | 237 | 89% | 71% | 42% | 21% |
| DrawScene | SDM new | 330 | 644 | 1218 |  |  | 98% | 92% |  |  |
| DrawScene | SDM GPU | 331 | 638 | 1228 |  |  | 96% | 93% |  |  |
| DrawScene | ProGPU | 255 | 312 | 336 |  |  | 61% | 33% |  |  |
| DrawScene | ProGPU Readback | 248 | 373 | 492 |  |  | 75% | 50% |  |  |
| DrawScene | SkiaSharp | 331 | 639 | 1187 |  |  | 97% | 90% |  |  |
| LoadResizeSave | SDM new | 35.8 | 70.1 | 108 |  |  | 98% | 76% |  |  |
| LoadResizeSave | SDM GPU | 36.1 | 70.4 | 134 |  |  | 97% | 93% |  |  |
| LoadResizeSave | ProGPU | 8.6 | 15.9 | 24.4 |  |  | 92% | 71% |  |  |
| LoadResizeSave | ProGPU Readback | 8.6 | 16.0 | 27.4 |  |  | 93% | 80% |  |  |
| LoadResizeSave | SkiaSharp | 38.5 | 71.0 | 118 |  |  | 92% | 77% |  |  |
