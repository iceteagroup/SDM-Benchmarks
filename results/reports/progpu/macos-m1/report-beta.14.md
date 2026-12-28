# SDM benchmarks on macOS (Apple M1), December 27, 2026: SDM on the CPU

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.14+7e6ce755b8aaaf20436c6d8133e20cb3cdf7e943; Not available, the CPU does the work: only Windows and Linux are supported.
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: Apple M1 (Metal)
others:   SkiaSharp 4.154.0 (CPU), Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0
machine:  Apple M1, 8 cores (CPU), 8-core GPU, 16 GB, macOS 27.2.1
runtime:  .NET 10.0.5 (every engine)
commit:   f8cd89bfc0386f7857f73e999c8194c050e4d06c
```

## Notes on this run

- **There are no SDM GPU numbers.** The GPU package 4.2.1-beta.14 supports only Windows and Linux. "SDM new" is SDM on the CPU, run with the package's GPU mode off.
- **ProGPU used the M1 GPU** (Metal). Its plain column leaves the frame on the GPU; "Readback" also copies the pixels to memory, which is where SDM's already are.
- **Not run on macOS:** SkiaSharp GPU (its Vulkan binding, SharpVk, rejects macOS), GDI+, Direct2D and WPF (Windows only), Impeller (the runner is Linux only).
- **MagicScaler failed:** its JPEG codec library (psjpeg) could not be loaded on this Mac.
- **The Mac was not fully idle.** Photos and Spotlight background processes were using about one CPU core when checked before and during the run. Suites ran one at a time. The cases with 4 or more workers are the most affected.
- **SkiaSharp's blur was measured again:** the first measurement (806 us at 1080p, 3.6 ms at 4K) was wrong, because SkiaSharp blurred the image once and then only copied the stored result. The benchmark now makes it blur in every operation (SDM-Benchmarks commit 7e88d15). The Blur rows show the first run with it, from later the same day (21:20 EST) on the same Mac, with .NET 10.0.5; a second run gave 49.3 ms and 192 ms. Ratios compare it with SDM's earlier measurement.
- The process memory suite was not run.

## Overview

| Suite | Case | SDM new | ProGPU | ProGPU Readback | SkiaSharp | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 382 ms | 1.71 s (4.47x) |  | 457 ms (1.20x) | 1.81 s (4.74x) | 406 ms (1.06x) | failed |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 9.4 ms | 49.7 ms (5.30x) |  | 11.0 ms (1.17x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 6.8 ms | 24.9 ms (3.64x) |  | 6.4 ms (0.94x) |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 7.9 ms | 27.5 ms (3.49x) |  | 8.0 ms (1.01x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.8 ms | 73.5 ms (5.76x) |  | 18.6 ms (1.46x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 7.4 ms | 29.2 ms (3.94x) |  | 7.9 ms (1.06x) |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 8.9 ms | 34.0 ms (3.79x) |  | 10.2 ms (1.14x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 66.2 ms | 393 ms (5.94x) |  | 85.0 ms (1.28x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 44.3 ms | 172 ms (3.89x) |  | 44.2 ms (1.00x) |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 52.3 ms | 200 ms (3.82x) |  | 59.7 ms (1.14x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 128 ms | 659 ms (5.14x) |  | 155 ms (1.21x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 82.2 ms | 319 ms (3.87x) |  | 80.0 ms (0.97x) |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 101 ms | 372 ms (3.70x) |  | 111 ms (1.10x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 15.5 ms | 86.8 ms (5.60x) |  | 18.3 ms (1.18x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.8 ms | 40.3 ms (3.75x) |  | 10.2 ms (0.95x) |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 12.3 ms | 46.0 ms (3.72x) |  | 13.1 ms (1.06x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.6 ms | 12.9 ms (4.99x) |  | 3.3 ms (1.27x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.4 ms | 5.4 ms (3.70x) |  | 1.5 ms (1.05x) |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.8 ms | 6.2 ms (3.48x) |  | 2.1 ms (1.16x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 10.7 ms | 56.9 ms (5.31x) |  | 13.0 ms (1.21x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.5 ms | 25.6 ms (3.96x) |  | 6.4 ms (0.99x) |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.8 ms | 28.4 ms (3.65x) |  | 8.1 ms (1.04x) |  |  |  |
| JpegDecode | - | 135 ms | 656 ms (4.87x) |  | 109 ms (0.81x) |  |  |  |
| FillPolygon | Case=all-states | 14.3 ms | 12.2 ms (0.85x) | 132 ms (9.29x) | 15.2 ms (1.07x) |  |  |  |
| FillPolygon | Case=mississippi | 282 us | 1.4 ms (5.04x) | 4.5 ms (16.03x) | 171 us (0.61x) |  |  |  |
| FillPolygon | Case=utah | 263 us | 1.5 ms (5.80x) | 4.7 ms (17.79x) | 134 us (0.51x) |  |  |  |
| DrawText | Case=Decorated | 262 us | 1.8 ms (6.79x) | 2.9 ms (11.16x) | 239 us (0.91x) |  |  |  |
| DrawText | Case=Outlined | 9.9 ms | 17.6 ms (1.77x) | 17.3 ms (1.74x) | 8.2 ms (0.82x) |  |  |  |
| DrawText | Case=Plain | 238 us | 2.1 ms (8.65x) | 2.4 ms (9.90x) | 192 us (0.81x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 236 us | 1.9 ms (8.26x) | 2.4 ms (10.16x) | 182 us (0.77x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 5.6 ms | 1.6 ms (0.29x) | 2.3 ms (0.42x) | 2.6 ms (0.47x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 874 us | 1.9 ms (2.21x) | 2.3 ms (2.62x) | 612 us (0.70x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 9.7 ms | 8.3 ms (0.85x) | 7.3 ms (0.75x) | 7.0 ms (0.72x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 1.8 ms | 1.6 ms (0.88x) | 2.7 ms (1.53x) | 1.6 ms (0.88x) |  |  |  |
| DrawShapes | Case=FillRectangle | 455 us | 3.1 ms (6.78x) | 3.5 ms (7.65x) | 557 us (1.22x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 183 us | 1.5 ms (8.39x) | 2.6 ms (14.41x) | 368 us (2.01x) |  |  |  |
| MapRender | - | 14.0 ms | 10.5 ms (0.75x) | 19.6 ms (1.40x) | 19.6 ms (1.40x) |  |  |  |
| UiFrame | Case=AnimationTick | 3.3 ms | 9.0 ms (2.73x) | 17.2 ms (5.24x) | 2.9 ms (0.87x) |  |  |  |
| UiFrame | Case=DataGrid | 4.2 ms | 6.2 ms (1.46x) | 13.2 ms (3.14x) | 1.5 ms (0.35x) |  |  |  |
| UiFrame | Case=DirtyRegion | 149 us | 2.1 ms (14.22x) | 8.7 ms (58.14x) | 97.0 us (0.65x) |  |  |  |
| UiFrame | Case=Effects | 4.0 ms | 36.7 ms (9.19x) | 47.0 ms (11.75x) | 14.1 ms (3.52x) |  |  |  |
| UiFrame | Case=OpacityLayers | 6.7 ms | 38.0 ms (5.70x) | 45.1 ms (6.77x) | 5.5 ms (0.83x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 2.7 ms | 5.0 ms (1.85x) | 10.6 ms (3.97x) | 2.8 ms (1.05x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 6.3 ms | 7.6 ms (1.20x) | 34.3 ms (5.46x) | 11.0 ms (1.75x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 3.1 ms | 6.4 ms (2.07x) | 15.5 ms (5.04x) | 4.9 ms (1.59x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 4.2 ms | 7.7 ms (1.85x) | 21.3 ms (5.12x) | 6.5 ms (1.57x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 7.5 ms | 9.9 ms (1.32x) | 36.5 ms (4.89x) | 12.5 ms (1.68x) |  |  |  |
| Processing | Case=Crop | 73.9 us | 8.1 ms (110.17x) | 8.5 ms (114.62x) | 252 us (3.41x) | 2.9 ms (39.69x) | 196 us (2.65x) |  |
| Processing | Case=Resize | 2.9 ms | 3.9 ms (1.38x) | 2.2 ms (0.77x) | 2.6 ms (0.90x) | 33.7 ms (11.78x) | 5.6 ms (1.96x) |  |
| Processing | Case=Rotate | 4.0 ms | 8.8 ms (2.23x) | 29.2 ms (7.35x) | 8.8 ms (2.21x) | 587 ms (147.86x) | 28.1 ms (7.08x) |  |
| Processing | Case=Skew | 3.3 ms | 6.7 ms (2.02x) | 22.5 ms (6.74x) | 7.4 ms (2.24x) | 588 ms (176.48x) | 25.5 ms (7.67x) |  |
| LargeImages | Case=Blur-1080p | 4.4 ms |  |  | 49.3 ms (11.13x) |  |  |  |
| LargeImages | Case=Blur-4K | 19.5 ms |  |  | 195 ms (10.04x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 4.8 ms | 8.0 ms (1.67x) | 16.1 ms (3.36x) | 31.2 ms (6.50x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 12.0 ms | 26.0 ms (2.16x) | 55.0 ms (4.57x) | 125 ms (10.40x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 12.0 ms | 6.9 ms (0.57x) | 15.7 ms (1.31x) | 30.2 ms (2.51x) |  |  |  |
| LargeImages | Case=Rotate-4K | 34.1 ms | 24.8 ms (0.73x) | 53.4 ms (1.57x) | 122 ms (3.58x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 5.2 ms |  |  | 44.0 ms (8.51x) |  |  |  |
| LargeImages | Case=Shadow-4K | 24.3 ms |  |  | 183 ms (7.55x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 3.9 ms | 6.3 ms (1.62x) | 13.2 ms (3.39x) | 1.5 ms (0.38x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 3.0 ms | 3.9 ms (1.30x) | 4.0 ms (1.33x) | 3.0 ms (1.00x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 4.7 ms | 38.9 ms (8.34x) | 48.4 ms (10.39x) | 14.0 ms (2.99x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 27.5 ms | 116 ms (4.21x) | 116 ms (4.22x) | 25.9 ms (0.94x) |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 6.8 ms | 37.8 ms (5.57x) | 44.7 ms (6.58x) | 5.5 ms (0.82x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 3.2 ms | 5.0 ms (1.55x) | 10.9 ms (3.39x) | 2.8 ms (0.89x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 6.7 ms | 7.6 ms (1.13x) | 34.7 ms (5.14x) | 11.1 ms (1.65x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 7.2 ms | 9.7 ms (1.35x) | 36.5 ms (5.07x) | 12.9 ms (1.79x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 21.5 ms | 61.6 ms (2.87x) | 91.4 ms (4.26x) | 65.3 ms (3.04x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 32.1 ms | 164 ms (5.10x) | 197 ms (6.12x) | 67.6 ms (2.10x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 36.0 ms | 541 ms (15.02x) | 538 ms (14.95x) | 43.0 ms (1.19x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 19.2 ms | 43.7 ms (2.27x) | 49.5 ms (2.57x) | 31.8 ms (1.66x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 51.9 ms | 65.5 ms (1.26x) | 142 ms (2.73x) | 79.0 ms (1.52x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 60.8 ms | 77.7 ms (1.28x) | 150 ms (2.46x) | 91.8 ms (1.51x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 4.5 ms | 9.3 ms (2.07x) | 19.2 ms (4.29x) | 4.0 ms (0.90x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 3.1 ms | 6.4 ms (2.08x) | 5.4 ms (1.74x) | 3.1 ms (1.01x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 6.4 ms | 44.6 ms (6.97x) | 53.7 ms (8.38x) | 15.7 ms (2.45x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 28.5 ms | 126 ms (4.42x) | 125 ms (4.39x) | 28.2 ms (0.99x) |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 8.2 ms | 68.0 ms (8.24x) | 75.9 ms (9.20x) | 6.3 ms (0.76x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.8 ms | 6.7 ms (1.80x) | 13.1 ms (3.48x) | 3.6 ms (0.95x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 8.2 ms | 12.3 ms (1.50x) | 40.8 ms (4.96x) | 14.1 ms (1.71x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 9.3 ms | 15.7 ms (1.69x) | 44.9 ms (4.82x) | 16.2 ms (1.74x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 5.9 ms | 15.6 ms (2.62x) | 27.9 ms (4.70x) | 16.3 ms (2.75x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 3.3 ms | 11.9 ms (3.62x) | 8.1 ms (2.47x) | 3.4 ms (1.03x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 9.0 ms | 54.0 ms (6.02x) | 65.0 ms (7.25x) | 19.6 ms (2.19x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 29.9 ms | 164 ms (5.48x) | 146 ms (4.88x) | 33.8 ms (1.13x) |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 10.0 ms | 136 ms (13.52x) | 144 ms (14.40x) | 10.0 ms (0.99x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 5.2 ms | 12.3 ms (2.36x) | 18.6 ms (3.55x) | 8.3 ms (1.59x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 12.8 ms | 23.3 ms (1.82x) | 51.3 ms (4.01x) | 20.9 ms (1.64x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 14.9 ms | 27.2 ms (1.83x) | 58.4 ms (3.93x) | 23.4 ms (1.58x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 11.2 ms | 28.5 ms (2.54x) | 56.0 ms (4.99x) | 32.3 ms (2.88x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 15.6 ms | 90.9 ms (5.81x) | 110 ms (7.05x) | 33.1 ms (2.12x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 18.2 ms | 247 ms (13.54x) | 270 ms (14.81x) | 18.2 ms (1.00x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 12.2 ms | 23.1 ms (1.90x) | 29.8 ms (2.44x) | 15.8 ms (1.30x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 25.6 ms | 38.2 ms (1.49x) | 82.4 ms (3.22x) | 40.5 ms (1.58x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 30.3 ms | 46.6 ms (1.54x) | 83.9 ms (2.77x) | 46.1 ms (1.52x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 382 ms | 307 us | 120.9 MB | 1.00 |  |
| - | ProGPU | 1.71 s | 2.2 ms | 755.3 MB | 4.47 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 457 ms | 975 us | 18.7 KB | 1.20 |  |
| - | SkiaSharp TargetSize | 368 ms | 69.0 us | 22.2 KB | 0.96 |  |
| - | Magick | 1.81 s | 2.3 ms | 116.9 KB | 4.74 |  |
| - | Magick SizeHint | 382 ms | 880 us | 127.3 KB | 1.00 |  |
| - | NetVips | 406 ms | 208 us | 64.5 KB | 1.06 |  |
| - | NetVips FullDecode | 522 ms | 767 us | 83.4 KB | 1.37 |  |
| - | MagicScaler | failed |  |  |  | failed: no result |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 9.4 ms | 704 ns | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 49.7 ms | 67.1 us | 2.6 KB | 5.30 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 11.0 ms | 3.1 us | 653 B | 1.17 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.8 ms | 43.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 24.9 ms | 223 us | 1.5 KB | 3.64 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.4 ms | 1.3 us | 344 B | 0.94 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 7.9 ms | 16.8 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 27.5 ms | 84.9 us | 2.6 KB | 3.49 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.0 ms | 484 ns | 479 B | 1.01 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.8 ms | 128 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 73.5 ms | 1.2 ms | 3.6 KB | 5.76 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 18.6 ms | 1.7 us | 884 B | 1.46 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 7.4 ms | 1.0 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 29.2 ms | 573 ns | 2.6 KB | 3.94 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 7.9 ms | 173 ns | 479 B | 1.06 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 8.9 ms | 2.6 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 34.0 ms | 121 us | 2.6 KB | 3.79 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.2 ms | 2.1 us | 653 B | 1.14 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 66.2 ms | 974 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 393 ms | 1.8 ms | 5.7 KB | 5.94 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 85.0 ms | 71.3 us | 2.4 KB | 1.28 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 44.3 ms | 7.7 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 172 ms | 52.2 us | 5.7 KB | 3.89 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 44.2 ms | 15.4 us | 1.4 KB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 52.3 ms | 234 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 200 ms | 903 us | 5.7 KB | 3.82 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 59.7 ms | 10.3 us | 1.4 KB | 1.14 |  |
| Image=large.jpg, Quality=100 | SDM new | 128 ms | 80.8 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | ProGPU | 659 ms | 295 us | 5.7 KB | 5.14 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=100 | SkiaSharp | 155 ms | 76.6 us | 4.6 KB | 1.21 |  |
| Image=large.jpg, Quality=75 | SDM new | 82.2 ms | 13.8 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | ProGPU | 319 ms | 607 us | 5.7 KB | 3.87 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=75 | SkiaSharp | 80.0 ms | 120 us | 2.4 KB | 0.97 |  |
| Image=large.jpg, Quality=90 | SDM new | 101 ms | 24.8 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | ProGPU | 372 ms | 247 us | 5.7 KB | 3.70 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=90 | SkiaSharp | 111 ms | 30.5 us | 4.6 KB | 1.10 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 15.5 ms | 1.1 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 86.8 ms | 677 us | 3.6 KB | 5.60 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 18.3 ms | 58.6 us | 884 B | 1.18 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.8 ms | 147 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 40.3 ms | 8.4 us | 2.6 KB | 3.75 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.2 ms | 7.0 us | 632 B | 0.95 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 12.3 ms | 1.6 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 46.0 ms | 14.1 us | 2.6 KB | 3.72 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.1 ms | 1.2 us | 737 B | 1.06 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.6 ms | 224 ns | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 12.9 ms | 8.3 us | 1.9 KB | 4.99 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.3 ms | 612 ns | 434 B | 1.27 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.4 ms | 152 ns | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 5.4 ms | 8.0 us | 1.7 KB | 3.70 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.5 ms | 781 ns | 383 B | 1.05 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.8 ms | 995 ns | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 6.2 ms | 2.7 us | 1.7 KB | 3.48 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.1 ms | 30.3 us | 398 B | 1.16 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 10.7 ms | 5.9 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 56.9 ms | 15.8 us | 2.6 KB | 5.31 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 13.0 ms | 861 ns | 732 B | 1.21 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 6.5 ms | 425 ns | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 25.6 ms | 8.6 us | 2.2 KB | 3.96 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.4 ms | 269 ns | 479 B | 0.99 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.8 ms | 45.2 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 28.4 ms | 6.1 us | 2.6 KB | 3.65 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.1 ms | 2.6 us | 490 B | 1.04 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 135 ms | 393 us | 10.1 MB | 1.00 |  |
| - | ProGPU | 656 ms | 2.2 ms | 472.8 MB | 4.87 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 109 ms | 451 us | 1.5 KB | 0.81 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 14.3 ms | 44.3 us | 0 B | 1.00 |  |
| Case=all-states | ProGPU | 12.2 ms | 431 us | 43.3 KB | 0.85 | device: GPU (Apple M1), Metal |
| Case=all-states | ProGPU Readback | 132 ms | 248 us | 263.7 MB | 9.29 | device: GPU (Apple M1), Metal |
| Case=all-states | SkiaSharp | 15.2 ms | 12.9 us | 0 B | 1.07 |  |
| Case=mississippi | SDM new | 282 us | 44 ns | 8 B | 1.00 |  |
| Case=mississippi | ProGPU | 1.4 ms | 3.4 us | 3.2 KB | 5.04 | device: GPU (Apple M1), Metal |
| Case=mississippi | ProGPU Readback | 4.5 ms | 3.1 us | 7.6 MB | 16.03 | device: GPU (Apple M1), Metal |
| Case=mississippi | SkiaSharp | 171 us | 558 ns | 5 B | 0.61 |  |
| Case=utah | SDM new | 263 us | 3.0 us | 7 B | 1.00 |  |
| Case=utah | ProGPU | 1.5 ms | 25.5 us | 3.2 KB | 5.80 | device: GPU (Apple M1), Metal |
| Case=utah | ProGPU Readback | 4.7 ms | 6.3 us | 7.6 MB | 17.79 | device: GPU (Apple M1), Metal |
| Case=utah | SkiaSharp | 134 us | 77 ns | 4 B | 0.51 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 262 us | 67 ns | 0 B | 1.00 |  |
| Case=Decorated | ProGPU | 1.8 ms | 160 us | 215.6 KB | 6.79 | device: GPU (Apple M1), Metal |
| Case=Decorated | ProGPU Readback | 2.9 ms | 5.1 us | 3.9 MB | 11.16 | device: GPU (Apple M1), Metal |
| Case=Decorated | SkiaSharp | 239 us | 743 ns | 4.1 KB | 0.91 |  |
| Case=Outlined | SDM new | 9.9 ms | 2.9 us | 2.2 MB | 1.00 |  |
| Case=Outlined | ProGPU | 17.6 ms | 80.8 us | 2.1 MB | 1.77 | device: GPU (Apple M1), Metal |
| Case=Outlined | ProGPU Readback | 17.3 ms | 23.7 us | 5.8 MB | 1.74 | device: GPU (Apple M1), Metal |
| Case=Outlined | SkiaSharp | 8.2 ms | 2.6 us | 2.3 KB | 0.82 |  |
| Case=Plain | SDM new | 238 us | 62 ns | 7 B | 1.00 |  |
| Case=Plain | ProGPU | 2.1 ms | 19.8 us | 18.0 KB | 8.65 | device: GPU (Apple M1), Metal |
| Case=Plain | ProGPU Readback | 2.4 ms | 1.2 us | 3.7 MB | 9.90 | device: GPU (Apple M1), Metal |
| Case=Plain | SkiaSharp | 192 us | 364 ns | 4.1 KB | 0.81 |  |
| Case=RepeatedGlyphs | SDM new | 236 us | 982 ns | 7 B | 1.00 |  |
| Case=RepeatedGlyphs | ProGPU | 1.9 ms | 26.4 us | 18.0 KB | 8.26 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | ProGPU Readback | 2.4 ms | 180 ns | 3.7 MB | 10.16 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SkiaSharp | 182 us | 106 ns | 4.1 KB | 0.77 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.6 ms | 62.1 us | 0 B | 1.00 |  |
| Case=DrawBeziers | ProGPU | 1.6 ms | 40.0 us | 134.4 KB | 0.29 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | ProGPU Readback | 2.3 ms | 1.5 us | 3.8 MB | 0.42 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | SkiaSharp | 2.6 ms | 3.2 us | 16.4 KB | 0.47 |  |
| Case=DrawPolygon | SDM new | 874 us | 3.5 us | 21 B | 1.00 |  |
| Case=DrawPolygon | ProGPU | 1.9 ms | 22.1 us | 48.7 KB | 2.21 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | ProGPU Readback | 2.3 ms | 3.3 us | 3.7 MB | 2.62 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SkiaSharp | 612 us | 1.9 us | 7.0 KB | 0.70 |  |
| Case=EllipseStressTest | SDM new | 9.7 ms | 1.4 us | 243 B | 1.00 |  |
| Case=EllipseStressTest | ProGPU | 8.3 ms | 52.4 us | 305.6 KB | 0.85 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | ProGPU Readback | 7.3 ms | 6.6 us | 4.0 MB | 0.75 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SkiaSharp | 7.0 ms | 6.5 us | 114 B | 0.72 |  |
| Case=FillPathGradientBrush | SDM new | 1.8 ms | 601 ns | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | ProGPU | 1.6 ms | 2.8 us | 5.3 KB | 0.88 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | ProGPU Readback | 2.7 ms | 3.7 us | 3.7 MB | 1.53 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SkiaSharp | 1.6 ms | 46 ns | 870 B | 0.88 |  |
| Case=FillRectangle | SDM new | 455 us | 150 ns | 11 B | 1.00 |  |
| Case=FillRectangle | ProGPU | 3.1 ms | 37.0 us | 607.1 KB | 6.78 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | ProGPU Readback | 3.5 ms | 5.1 us | 4.3 MB | 7.65 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SkiaSharp | 557 us | 124 ns | 13 B | 1.22 |  |
| Case=FillWithPattern | SDM new | 183 us | 58 ns | 412 B | 1.00 |  |
| Case=FillWithPattern | ProGPU | 1.5 ms | 4.0 us | 3.1 KB | 8.39 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | ProGPU Readback | 2.6 ms | 486 ns | 3.7 MB | 14.41 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SkiaSharp | 368 us | 5.6 us | 200 B | 2.01 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 14.0 ms | 57.5 us | 56 B | 1.00 |  |
| - | ProGPU | 10.5 ms | 62.9 us | 3.3 MB | 0.75 | device: GPU (Apple M1), Metal |
| - | ProGPU Readback | 19.6 ms | 23.8 us | 26.2 MB | 1.40 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 19.6 ms | 31.1 us | 88 B | 1.40 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.3 ms | 68.6 us | 123.8 KB | 1.00 | worst frame 3.84 ms, p99 3.82 ms, over 131 frames |
| Case=AnimationTick | ProGPU | 9.0 ms | 190 us | 271.7 KB | 2.73 | worst frame 20.46 ms, p99 18.65 ms, over 148 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | ProGPU Readback | 17.2 ms | 238 us | 16.1 MB | 5.24 | worst frame 24.90 ms, p99 24.90 ms, over 76 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | SkiaSharp | 2.9 ms | 1.4 us | 17.1 KB | 0.87 | worst frame 3.06 ms, p99 2.99 ms, over 428 frames |
| Case=DataGrid | SDM new | 4.2 ms | 10.8 us | 315.3 KB | 1.00 |  |
| Case=DataGrid | ProGPU | 6.2 ms | 139 us | 3.5 MB | 1.46 | device: GPU (Apple M1), Metal |
| Case=DataGrid | ProGPU Readback | 13.2 ms | 83.0 us | 19.3 MB | 3.14 | device: GPU (Apple M1), Metal |
| Case=DataGrid | SkiaSharp | 1.5 ms | 1.6 us | 81.3 KB | 0.35 |  |
| Case=DirtyRegion | SDM new | 149 us | 582 ns | 21.8 KB | 1.00 |  |
| Case=DirtyRegion | ProGPU | 2.1 ms | 9.8 us | 56.8 KB | 14.22 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | ProGPU Readback | 8.7 ms | 68.7 us | 15.9 MB | 58.14 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SkiaSharp | 97.0 us | 1.1 us | 2.8 KB | 0.65 |  |
| Case=Effects | SDM new | 4.0 ms | 7.6 us | 140.5 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | ProGPU | 36.7 ms | 234 us | 15.3 MB | 9.19 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | ProGPU Readback | 47.0 ms | 56.5 us | 31.1 MB | 11.75 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | SkiaSharp | 14.1 ms | 32.5 us | 17.4 KB | 3.52 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 6.7 ms | 15.6 us | 176.4 KB | 1.00 |  |
| Case=OpacityLayers | ProGPU | 38.0 ms | 70.7 us | 2.3 MB | 5.70 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | ProGPU Readback | 45.1 ms | 154 us | 18.2 MB | 6.77 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SkiaSharp | 5.5 ms | 1.3 us | 5.8 KB | 0.83 |  |
| Case=WindowFrame-1080p | SDM new | 2.7 ms | 2.5 us | 122.1 KB | 1.00 |  |
| Case=WindowFrame-1080p | ProGPU | 5.0 ms | 34.5 us | 254.0 KB | 1.85 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | ProGPU Readback | 10.6 ms | 26.9 us | 16.1 MB | 3.97 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SkiaSharp | 2.8 ms | 219 ns | 17.2 KB | 1.05 |  |
| Case=WindowFrame-4K | SDM new | 6.3 ms | 9.1 us | 122.1 KB | 1.00 |  |
| Case=WindowFrame-4K | ProGPU | 7.6 ms | 39.1 us | 254.2 KB | 1.20 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | ProGPU Readback | 34.3 ms | 40.4 us | 63.5 MB | 5.46 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SkiaSharp | 11.0 ms | 2.6 us | 17.4 KB | 1.75 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 3.1 ms | 739 ns | 126.4 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | ProGPU | 6.4 ms | 25.1 us | 254.0 KB | 2.07 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 15.5 ms | 4.1 us | 25.0 MB | 5.04 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.9 ms | 2.3 us | 17.2 KB | 1.59 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 4.2 ms | 9.9 us | 126.5 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | ProGPU | 7.7 ms | 13.0 us | 254.1 KB | 1.85 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 21.3 ms | 21.9 us | 35.8 MB | 5.12 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.5 ms | 3.5 us | 17.3 KB | 1.57 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 7.5 ms | 8.8 us | 68.9 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | ProGPU | 9.9 ms | 436 us | 254.4 KB | 1.32 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 36.5 ms | 42.6 us | 63.5 MB | 4.89 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.5 ms | 49.6 us | 17.5 KB | 1.68 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 73.9 us | 32 ns | 288 B | 1.00 |  |
| Case=Crop | ProGPU | 8.1 ms | 66.4 us | 10.7 MB | 110.17 | device: GPU (Apple M1), Metal |
| Case=Crop | ProGPU Readback | 8.5 ms | 94.6 us | 10.7 MB | 114.62 | device: GPU (Apple M1), Metal |
| Case=Crop | SkiaSharp | 252 us | 66 ns | 184 B | 3.41 |  |
| Case=Crop | Magick | 2.9 ms | 418 ns | 2.2 KB | 39.69 |  |
| Case=Crop | NetVips | 196 us | 110 ns | 2.1 KB | 2.65 |  |
| Case=Resize | SDM new | 2.9 ms | 9.9 us | 1.1 MB | 1.00 |  |
| Case=Resize | ProGPU | 3.9 ms | 40.0 us | 689.0 KB | 1.38 | device: GPU (Apple M1), Metal |
| Case=Resize | ProGPU Readback | 2.2 ms | 3.9 us | 2.0 MB | 0.77 | device: GPU (Apple M1), Metal |
| Case=Resize | SkiaSharp | 2.6 ms | 5.0 us | 260 B | 0.90 |  |
| Case=Resize | Magick | 33.7 ms | 298 us | 3.0 KB | 11.78 |  |
| Case=Resize | NetVips | 5.6 ms | 36.7 us | 2.3 KB | 1.96 |  |
| Case=Rotate | SDM new | 4.0 ms | 5.1 us | 366.4 KB | 1.00 |  |
| Case=Rotate | ProGPU | 8.8 ms | 11.2 us | 22.2 MB | 2.23 | device: GPU (Apple M1), Metal |
| Case=Rotate | ProGPU Readback | 29.2 ms | 40.6 us | 66.7 MB | 7.35 | device: GPU (Apple M1), Metal |
| Case=Rotate | SkiaSharp | 8.8 ms | 5.4 us | 526 B | 2.21 |  |
| Case=Rotate | Magick | 587 ms | 1.8 ms | 5.9 KB | 147.86 |  |
| Case=Rotate | NetVips | 28.1 ms | 62.6 us | 2.9 KB | 7.08 |  |
| Case=Skew | SDM new | 3.3 ms | 3.4 us | 296.8 KB | 1.00 |  |
| Case=Skew | ProGPU | 6.7 ms | 53.4 us | 16.8 MB | 2.02 | device: GPU (Apple M1), Metal |
| Case=Skew | ProGPU Readback | 22.5 ms | 17.8 us | 50.3 MB | 6.74 | device: GPU (Apple M1), Metal |
| Case=Skew | SkiaSharp | 7.4 ms | 5.1 us | 407 B | 2.24 |  |
| Case=Skew | Magick | 588 ms | 190 us | 5.9 KB | 176.48 |  |
| Case=Skew | NetVips | 25.5 ms | 29.6 us | 2.6 KB | 7.67 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 4.4 ms | 85.5 us | 8.0 KB | 1.00 |  |
| Case=Blur-1080p | SkiaSharp | 49.3 ms | 27.0 us | 320 B | 11.13 | measured again, see the notes |
| Case=Blur-4K | SDM new | 19.5 ms | 166 us | 8.7 KB | 1.00 |  |
| Case=Blur-4K | SkiaSharp | 195 ms | 1.4 ms | 3.9 KB | 10.04 | measured again, see the notes |
| Case=Enlarge-1080p | SDM new | 4.8 ms | 324 us | 1.1 MB | 1.00 |  |
| Case=Enlarge-1080p | ProGPU | 8.0 ms | 118 us | 984 B | 1.67 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | ProGPU Readback | 16.1 ms | 281 us | 15.8 MB | 3.36 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SkiaSharp | 31.2 ms | 17.9 us | 1.0 KB | 6.50 |  |
| Case=Enlarge-4K | SDM new | 12.0 ms | 314 us | 2.3 MB | 1.00 |  |
| Case=Enlarge-4K | ProGPU | 26.0 ms | 92.3 us | 1.7 KB | 2.16 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | ProGPU Readback | 55.0 ms | 103 us | 63.3 MB | 4.57 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SkiaSharp | 125 ms | 9.7 us | 3.7 KB | 10.40 |  |
| Case=Rotate-1080p | SDM new | 12.0 ms | 493 us | 281.2 KB | 1.00 |  |
| Case=Rotate-1080p | ProGPU | 6.9 ms | 8.4 us | 1.1 KB | 0.57 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | ProGPU Readback | 15.7 ms | 22.5 us | 15.8 MB | 1.31 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SkiaSharp | 30.2 ms | 31.4 us | 1.0 KB | 2.51 |  |
| Case=Rotate-4K | SDM new | 34.1 ms | 965 us | 493.4 KB | 1.00 |  |
| Case=Rotate-4K | ProGPU | 24.8 ms | 40.0 us | 1.6 KB | 0.73 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | ProGPU Readback | 53.4 ms | 208 us | 63.3 MB | 1.57 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SkiaSharp | 122 ms | 10.6 us | 3.7 KB | 3.58 |  |
| Case=Shadow-1080p | SDM new | 5.2 ms | 31.1 us | 10.2 KB | 1.00 |  |
| Case=Shadow-1080p | SkiaSharp | 44.0 ms | 78.0 us | 1.0 KB | 8.51 |  |
| Case=Shadow-4K | SDM new | 24.3 ms | 631 us | 11.5 KB | 1.00 |  |
| Case=Shadow-4K | SkiaSharp | 183 ms | 710 us | 3.7 KB | 7.55 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 3.9 ms | 6.0 us | 315.2 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | ProGPU | 6.3 ms | 135 us | 3.5 MB | 1.62 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | ProGPU Readback | 13.2 ms | 100 us | 19.3 MB | 3.39 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.5 ms | 4.7 us | 81.3 KB | 0.38 |  |
| Workers=1, Workload=DrawScene | SDM new | 3.0 ms | 11.1 us | 100 B | 1.00 |  |
| Workers=1, Workload=DrawScene | ProGPU | 3.9 ms | 70.8 us | 236.3 KB | 1.30 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | ProGPU Readback | 4.0 ms | 39.4 us | 3.9 MB | 1.33 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.0 ms | 548 ns | 8.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM new | 4.7 ms | 5.7 us | 141.0 KB | 1.00 |  |
| Workers=1, Workload=Effects | ProGPU | 38.9 ms | 558 us | 15.3 MB | 8.34 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | ProGPU Readback | 48.4 ms | 476 us | 31.1 MB | 10.39 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SkiaSharp | 14.0 ms | 8.7 us | 17.4 KB | 2.99 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 27.5 ms | 105 us | 372.2 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | ProGPU | 116 ms | 482 us | 57.4 MB | 4.21 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 116 ms | 747 us | 57.4 MB | 4.22 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 25.9 ms | 11.5 us | 3.0 KB | 0.94 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 6.8 ms | 32.1 us | 176.4 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | ProGPU | 37.8 ms | 80.7 us | 2.3 MB | 5.57 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 44.7 ms | 286 us | 18.2 MB | 6.58 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 5.5 ms | 722 ns | 5.8 KB | 0.82 |  |
| Workers=1, Workload=WindowFrame | SDM new | 3.2 ms | 1.0 us | 122.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | ProGPU | 5.0 ms | 84.0 us | 254.0 KB | 1.55 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 10.9 ms | 8.9 us | 16.1 MB | 3.39 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SkiaSharp | 2.8 ms | 1.4 us | 17.2 KB | 0.89 |  |
| Workers=1, Workload=WindowFrame4K | SDM new | 6.7 ms | 1.3 us | 122.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | ProGPU | 7.6 ms | 28.5 us | 254.2 KB | 1.13 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 34.7 ms | 52.1 us | 63.5 MB | 5.14 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 11.1 ms | 27.5 us | 17.4 KB | 1.65 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 7.2 ms | 12.8 us | 68.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 9.7 ms | 516 us | 254.3 KB | 1.35 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 36.5 ms | 25.0 us | 63.5 MB | 5.07 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 12.9 ms | 66.1 us | 17.5 KB | 1.79 |  |
| Workers=16, Workload=DataGrid | SDM new | 21.5 ms | 98.3 us | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | ProGPU | 61.6 ms | 7.2 ms | 55.4 MB | 2.87 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | ProGPU Readback | 91.4 ms | 3.6 ms | 308.5 MB | 4.26 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SkiaSharp | 65.3 ms | 267 us | 1.3 MB | 3.04 |  |
| Workers=16, Workload=Effects | SDM new | 32.1 ms | 408 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | ProGPU | 164 ms | 1.2 ms | 244.0 MB | 5.10 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | ProGPU Readback | 197 ms | 9.6 ms | 497.2 MB | 6.12 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SkiaSharp | 67.6 ms | 415 us | 275.4 KB | 2.10 |  |
| Workers=16, Workload=OpacityLayers | SDM new | 36.0 ms | 267 us | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | ProGPU | 541 ms | 7.0 ms | 37.2 MB | 15.02 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 538 ms | 2.0 ms | 290.4 MB | 14.95 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 43.0 ms | 1.2 ms | 91.1 KB | 1.19 |  |
| Workers=16, Workload=WindowFrame | SDM new | 19.2 ms | 30.6 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | ProGPU | 43.7 ms | 431 us | 4.0 MB | 2.27 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 49.5 ms | 1.2 ms | 257.1 MB | 2.57 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SkiaSharp | 31.8 ms | 255 us | 274.8 KB | 1.66 |  |
| Workers=16, Workload=WindowFrame4K | SDM new | 51.9 ms | 474 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | ProGPU | 65.5 ms | 611 us | 4.0 MB | 1.26 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 142 ms | 873 us | 1016.5 MB | 2.73 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 79.0 ms | 971 us | 275.9 KB | 1.52 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 60.8 ms | 204 us | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 77.7 ms | 2.5 ms | 4.0 MB | 1.28 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 150 ms | 5.2 ms | 1016.5 MB | 2.46 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 91.8 ms | 512 us | 275.9 KB | 1.51 |  |
| Workers=2, Workload=DataGrid | SDM new | 4.5 ms | 2.9 us | 630.4 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | ProGPU | 9.3 ms | 318 us | 6.9 MB | 2.07 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | ProGPU Readback | 19.2 ms | 92.8 us | 38.6 MB | 4.29 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SkiaSharp | 4.0 ms | 12.9 us | 162.6 KB | 0.90 |  |
| Workers=2, Workload=DrawScene | SDM new | 3.1 ms | 272 ns | 125 B | 1.00 |  |
| Workers=2, Workload=DrawScene | ProGPU | 6.4 ms | 8.4 us | 472.6 KB | 2.08 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | ProGPU Readback | 5.4 ms | 10.3 us | 7.8 MB | 1.74 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.1 ms | 605 ns | 16.7 KB | 1.01 |  |
| Workers=2, Workload=Effects | SDM new | 6.4 ms | 6.7 us | 273.9 KB | 1.00 |  |
| Workers=2, Workload=Effects | ProGPU | 44.6 ms | 56.2 us | 30.5 MB | 6.97 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | ProGPU Readback | 53.7 ms | 383 us | 62.2 MB | 8.38 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SkiaSharp | 15.7 ms | 191 us | 34.5 KB | 2.45 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 28.5 ms | 22.7 us | 742.9 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | ProGPU | 126 ms | 321 us | 114.8 MB | 4.42 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 125 ms | 104 us | 114.8 MB | 4.39 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 28.2 ms | 5.2 us | 5.7 KB | 0.99 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 8.2 ms | 224 us | 352.4 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | ProGPU | 68.0 ms | 1.4 ms | 4.6 MB | 8.24 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 75.9 ms | 1.8 ms | 36.3 MB | 9.20 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 6.3 ms | 5.5 us | 11.4 KB | 0.76 |  |
| Workers=2, Workload=WindowFrame | SDM new | 3.8 ms | 74.9 us | 244.1 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | ProGPU | 6.7 ms | 41.0 us | 507.9 KB | 1.80 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 13.1 ms | 20.2 us | 32.1 MB | 3.48 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SkiaSharp | 3.6 ms | 35.5 us | 34.3 KB | 0.95 |  |
| Workers=2, Workload=WindowFrame4K | SDM new | 8.2 ms | 15.5 us | 244.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | ProGPU | 12.3 ms | 159 us | 508.2 KB | 1.50 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 40.8 ms | 116 us | 127.1 MB | 4.96 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 14.1 ms | 15.0 us | 34.6 KB | 1.71 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 9.3 ms | 7.0 us | 137.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 15.7 ms | 633 us | 508.2 KB | 1.69 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 44.9 ms | 1.3 ms | 127.1 MB | 4.82 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 16.2 ms | 11.3 us | 34.7 KB | 1.74 |  |
| Workers=4, Workload=DataGrid | SDM new | 5.9 ms | 4.9 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | ProGPU | 15.6 ms | 549 us | 13.8 MB | 2.62 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | ProGPU Readback | 27.9 ms | 578 us | 77.1 MB | 4.70 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SkiaSharp | 16.3 ms | 39.0 us | 325.5 KB | 2.75 |  |
| Workers=4, Workload=DrawScene | SDM new | 3.3 ms | 4.0 us | 125 B | 1.00 |  |
| Workers=4, Workload=DrawScene | ProGPU | 11.9 ms | 70.2 us | 945.4 KB | 3.62 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | ProGPU Readback | 8.1 ms | 33.8 us | 15.6 MB | 2.47 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SkiaSharp | 3.4 ms | 11.3 us | 33.2 KB | 1.03 |  |
| Workers=4, Workload=Effects | SDM new | 9.0 ms | 396 us | 524.9 KB | 1.00 |  |
| Workers=4, Workload=Effects | ProGPU | 54.0 ms | 141 us | 61.0 MB | 6.02 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | ProGPU Readback | 65.0 ms | 353 us | 124.3 MB | 7.25 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SkiaSharp | 19.6 ms | 108 us | 69.3 KB | 2.19 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 29.9 ms | 16.8 us | 1.4 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | ProGPU | 164 ms | 8.3 ms | 229.6 MB | 5.48 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 146 ms | 255 us | 229.6 MB | 4.88 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 33.8 ms | 803 us | 10.3 KB | 1.13 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 10.0 ms | 13.6 us | 704.7 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | ProGPU | 136 ms | 1.2 ms | 9.3 MB | 13.52 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 144 ms | 862 us | 72.6 MB | 14.40 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 10.0 ms | 33.2 us | 22.8 KB | 0.99 |  |
| Workers=4, Workload=WindowFrame | SDM new | 5.2 ms | 893 ns | 488.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | ProGPU | 12.3 ms | 30.4 us | 1015.7 KB | 2.36 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 18.6 ms | 110 us | 64.3 MB | 3.55 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SkiaSharp | 8.3 ms | 464 us | 68.6 KB | 1.59 |  |
| Workers=4, Workload=WindowFrame4K | SDM new | 12.8 ms | 38.0 us | 488.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | ProGPU | 23.3 ms | 158 us | 1016.3 KB | 1.82 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 51.3 ms | 580 us | 254.1 MB | 4.01 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 20.9 ms | 82.5 us | 69.0 KB | 1.64 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 14.9 ms | 34.3 us | 275.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 27.2 ms | 2.1 ms | 1016.4 KB | 1.83 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 58.4 ms | 215 us | 254.1 MB | 3.93 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 23.4 ms | 56.7 us | 69.1 KB | 1.58 |  |
| Workers=8, Workload=DataGrid | SDM new | 11.2 ms | 28.8 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | ProGPU | 28.5 ms | 2.3 ms | 27.7 MB | 2.54 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | ProGPU Readback | 56.0 ms | 1.3 ms | 154.3 MB | 4.99 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SkiaSharp | 32.3 ms | 215 us | 651.1 KB | 2.88 |  |
| Workers=8, Workload=Effects | SDM new | 15.6 ms | 44.9 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | ProGPU | 90.9 ms | 2.6 ms | 122.1 MB | 5.81 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | ProGPU Readback | 110 ms | 7.2 ms | 248.7 MB | 7.05 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SkiaSharp | 33.1 ms | 102 us | 137.5 KB | 2.12 |  |
| Workers=8, Workload=OpacityLayers | SDM new | 18.2 ms | 140 us | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | ProGPU | 247 ms | 8.9 ms | 18.6 MB | 13.54 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 270 ms | 5.6 ms | 145.1 MB | 14.81 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 18.2 ms | 68.3 us | 45.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM new | 12.2 ms | 1.3 ms | 976.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | ProGPU | 23.1 ms | 75.8 us | 2.0 MB | 1.90 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 29.8 ms | 276 us | 128.6 MB | 2.44 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SkiaSharp | 15.8 ms | 17.5 us | 137.4 KB | 1.30 |  |
| Workers=8, Workload=WindowFrame4K | SDM new | 25.6 ms | 78.5 us | 977.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | ProGPU | 38.2 ms | 2.9 ms | 2.0 MB | 1.49 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 82.4 ms | 1.4 ms | 508.3 MB | 3.22 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 40.5 ms | 230 us | 137.9 KB | 1.58 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 30.3 ms | 144 us | 550.6 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 46.6 ms | 1.4 ms | 2.0 MB | 1.54 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 83.9 ms | 2.9 ms | 508.3 MB | 2.77 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 46.1 ms | 264 us | 137.9 KB | 1.52 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 257 | 447 | 672 | 1.74x | 2.62x | 315.2 KB | 315.2 KB | 1.00x |  |
| DataGrid | ProGPU | 158 | 216 | 256 | 1.36x | 1.62x | 3.5 MB | 3.5 MB | 0.38x | device: GPU (Apple M1), Metal |
| DataGrid | ProGPU Readback | 75.7 | 104 | 143 | 1.38x | 1.89x | 19.3 MB | 19.3 MB | 0.21x | device: GPU (Apple M1), Metal |
| DataGrid | SkiaSharp | 668 | 498 | 245 | 0.75x | 0.37x | 81.3 KB | 81.4 KB | 0.36x |  |
| DrawScene | SDM new | 331 | 647 | 1218 | 1.96x | 3.69x | 100 B | 31 B | 1.00x |  |
| DrawScene | ProGPU | 255 | 312 | 336 | 1.22x | 1.32x | 236.3 KB | 236.3 KB | 0.28x | device: GPU (Apple M1), Metal |
| DrawScene | ProGPU Readback | 248 | 373 | 492 | 1.50x | 1.98x | 3.9 MB | 3.9 MB | 0.40x | device: GPU (Apple M1), Metal |
| DrawScene | SkiaSharp | 331 | 639 | 1187 | 1.93x | 3.59x | 8.3 KB | 8.3 KB | 0.97x |  |
| Effects | SDM new | 214 | 312 | 446 | 1.46x | 2.08x | 141.0 KB | 131.2 KB | 1.00x |  |
| Effects | ProGPU | 25.7 | 44.8 | 74.1 | 1.74x | 2.88x | 15.3 MB | 15.3 MB | 0.17x | device: GPU (Apple M1), Metal |
| Effects | ProGPU Readback | 20.6 | 37.3 | 61.5 | 1.80x | 2.98x | 31.1 MB | 31.1 MB | 0.14x | device: GPU (Apple M1), Metal |
| Effects | SkiaSharp | 71.6 | 127 | 204 | 1.78x | 2.84x | 17.4 KB | 17.3 KB | 0.46x |  |
| LoadResizeSave | SDM new | 36.3 | 70.2 | 134 | 1.93x | 3.68x | 372.2 KB | 371.1 KB | 1.00x |  |
| LoadResizeSave | ProGPU | 8.6 | 15.9 | 24.4 | 1.84x | 2.83x | 57.4 MB | 57.4 MB | 0.18x | device: GPU (Apple M1), Metal |
| LoadResizeSave | ProGPU Readback | 8.6 | 16.0 | 27.4 | 1.86x | 3.18x | 57.4 MB | 57.4 MB | 0.20x | device: GPU (Apple M1), Metal |
| LoadResizeSave | SkiaSharp | 38.5 | 71.0 | 118 | 1.84x | 3.07x | 3.0 KB | 2.6 KB | 0.89x |  |
| OpacityLayers | SDM new | 147 | 242 | 399 | 1.65x | 2.71x | 176.4 KB | 176.2 KB | 1.00x |  |
| OpacityLayers | ProGPU | 26.4 | 29.4 | 29.5 | 1.11x | 1.12x | 2.3 MB | 2.3 MB | 0.07x | device: GPU (Apple M1), Metal |
| OpacityLayers | ProGPU Readback | 22.4 | 26.3 | 27.7 | 1.18x | 1.24x | 18.2 MB | 18.2 MB | 0.07x | device: GPU (Apple M1), Metal |
| OpacityLayers | SkiaSharp | 181 | 319 | 402 | 1.77x | 2.23x | 5.8 KB | 5.7 KB | 1.01x |  |
| WindowFrame | SDM new | 312 | 533 | 764 | 1.71x | 2.45x | 122.1 KB | 122.1 KB | 1.00x |  |
| WindowFrame | ProGPU | 201 | 297 | 324 | 1.48x | 1.62x | 254.0 KB | 253.9 KB | 0.42x | device: GPU (Apple M1), Metal |
| WindowFrame | ProGPU Readback | 91.9 | 153 | 215 | 1.66x | 2.34x | 16.1 MB | 16.1 MB | 0.28x | device: GPU (Apple M1), Metal |
| WindowFrame | SkiaSharp | 352 | 562 | 480 | 1.60x | 1.36x | 17.2 KB | 17.1 KB | 0.63x |  |
| WindowFrame4K | SDM new | 148 | 243 | 313 | 1.64x | 2.11x | 122.2 KB | 122.1 KB | 1.00x |  |
| WindowFrame4K | ProGPU | 132 | 162 | 172 | 1.23x | 1.31x | 254.2 KB | 254.1 KB | 0.55x | device: GPU (Apple M1), Metal |
| WindowFrame4K | ProGPU Readback | 28.8 | 49.1 | 78.0 | 1.70x | 2.70x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SkiaSharp | 90.0 | 142 | 191 | 1.58x | 2.12x | 17.4 KB | 17.3 KB | 0.61x |  |
| WindowFrameZoom2 | SDM new | 139 | 215 | 269 | 1.55x | 1.94x | 68.9 KB | 68.8 KB | 1.00x |  |
| WindowFrameZoom2 | ProGPU | 103 | 127 | 147 | 1.24x | 1.43x | 254.3 KB | 254.1 KB | 0.55x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | ProGPU Readback | 27.4 | 44.6 | 68.5 | 1.63x | 2.50x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SkiaSharp | 77.4 | 124 | 171 | 1.60x | 2.20x | 17.5 KB | 17.3 KB | 0.63x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 312 | 533 | 764 | 655 | 832 | 85% | 61% | 26% | 17% |
| WindowFrame | ProGPU | 201 | 297 | 324 | 346 | 366 | 74% | 40% | 22% | 11% |
| WindowFrame | ProGPU Readback | 91.9 | 153 | 215 | 269 | 323 | 83% | 59% | 37% | 22% |
| WindowFrame | SkiaSharp | 352 | 562 | 480 | 505 | 503 | 80% | 34% | 18% | 9% |
| WindowFrame4K | SDM new | 148 | 243 | 313 | 312 | 308 | 82% | 53% | 26% | 13% |
| WindowFrame4K | ProGPU | 132 | 162 | 172 | 209 | 244 | 62% | 33% | 20% | 12% |
| WindowFrame4K | ProGPU Readback | 28.8 | 49.1 | 78.0 | 97.1 | 113 | 85% | 68% | 42% | 24% |
| WindowFrame4K | SkiaSharp | 90.0 | 142 | 191 | 198 | 202 | 79% | 53% | 27% | 14% |
| WindowFrameZoom2 | SDM new | 139 | 215 | 269 | 264 | 263 | 77% | 48% | 24% | 12% |
| WindowFrameZoom2 | ProGPU | 103 | 127 | 147 | 172 | 206 | 62% | 36% | 21% | 13% |
| WindowFrameZoom2 | ProGPU Readback | 27.4 | 44.6 | 68.5 | 95.3 | 107 | 81% | 63% | 44% | 24% |
| WindowFrameZoom2 | SkiaSharp | 77.4 | 124 | 171 | 173 | 174 | 80% | 55% | 28% | 14% |
| DataGrid | SDM new | 257 | 447 | 672 | 713 | 746 | 87% | 66% | 35% | 18% |
| DataGrid | ProGPU | 158 | 216 | 256 | 281 | 260 | 68% | 40% | 22% | 10% |
| DataGrid | ProGPU Readback | 75.7 | 104 | 143 | 143 | 175 | 69% | 47% | 24% | 14% |
| DataGrid | SkiaSharp | 668 | 498 | 245 | 247 | 245 | 37% | 9% | 5% | 2% |
| OpacityLayers | SDM new | 147 | 242 | 399 | 438 | 444 | 82% | 68% | 37% | 19% |
| OpacityLayers | ProGPU | 26.4 | 29.4 | 29.5 | 32.4 | 29.6 | 56% | 28% | 15% | 7% |
| OpacityLayers | ProGPU Readback | 22.4 | 26.3 | 27.7 | 29.6 | 29.7 | 59% | 31% | 17% | 8% |
| OpacityLayers | SkiaSharp | 181 | 319 | 402 | 440 | 372 | 88% | 56% | 30% | 13% |
| Effects | SDM new | 214 | 312 | 446 | 511 | 498 | 73% | 52% | 30% | 15% |
| Effects | ProGPU | 25.7 | 44.8 | 74.1 | 88.0 | 97.7 | 87% | 72% | 43% | 24% |
| Effects | ProGPU Readback | 20.6 | 37.3 | 61.5 | 72.6 | 81.4 | 90% | 74% | 44% | 25% |
| Effects | SkiaSharp | 71.6 | 127 | 204 | 241 | 237 | 89% | 71% | 42% | 21% |
| DrawScene | SDM new | 331 | 647 | 1218 |  |  | 98% | 92% |  |  |
| DrawScene | ProGPU | 255 | 312 | 336 |  |  | 61% | 33% |  |  |
| DrawScene | ProGPU Readback | 248 | 373 | 492 |  |  | 75% | 50% |  |  |
| DrawScene | SkiaSharp | 331 | 639 | 1187 |  |  | 97% | 90% |  |  |
| LoadResizeSave | SDM new | 36.3 | 70.2 | 134 |  |  | 97% | 92% |  |  |
| LoadResizeSave | ProGPU | 8.6 | 15.9 | 24.4 |  |  | 92% | 71% |  |  |
| LoadResizeSave | ProGPU Readback | 8.6 | 16.0 | 27.4 |  |  | 93% | 80% |  |  |
| LoadResizeSave | SkiaSharp | 38.5 | 71.0 | 118 |  |  | 92% | 77% |  |  |
