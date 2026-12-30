# SDM benchmarks on Windows x64 (Core i7-8700K, Radeon Pro WX 2100), December 28, 2026

Mean time per operation; in brackets the ratio to the baseline, SDM new, which is SDM on the CPU (below 1 = faster than SDM). Allocated memory is managed memory only (native allocations of the other libraries are not counted). [bench/README.md](../../../../bench/README.md) explains the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-win.1 (local build of commit ec64e05, not released); Ready: AMD Radeon Pro WX 2100 (Direct3D 12). The CPU is faster for every operation here.
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: AMD Radeon Pro WX 2100 (D3D12)
skia:     SkiaSharp 4.154.0.0, Ganesh; GPU: AMD Radeon Pro WX 2100 (Direct3D 12)
others:   SkiaSharp 4.154.0 (CPU), GDI+ through System.Drawing.Common 8.0.0, Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0
machine:  Intel(R) Core(TM) i7-8700K CPU @ 3.70GHz, 6 cores, 12 threads, 32 GB, Microsoft Windows 11 Pro 10.0.26300
gpus:     AMD Radeon Pro WX 2100, driver 30.0.21002.46; Intel(R) UHD Graphics 630, driver 31.0.101.2141
runtime:  Microsoft.NETCore.App 11.0.0 (every engine)
commit:   a4ba4d331fa809de26f1e53848743d9511d5833a
run:      December 28, 2026, 08:26 to 09:08 EST, one suite at a time
```

**This SDM is an unreleased build** (4.2.1-win.1, built locally from commit ec64e05). No package on nuget.org has this version.

**The SkiaSharp (CPU) numbers of December 28 are too slow.** They were measured without `SKGraphics.Init()`, and SkiaSharp 4 draws with SSE2 only on x64
until that call. With it, SDM is faster in **84 of 95** tests, not 94: see [SkiaSharp measured again](#skiasharp-measured-again-december-30-2026). The tables
below still show the December 28 numbers.

## SkiaSharp measured again, December 30, 2026

The same PC, runtime (.NET 11.0.0), inputs, suites and order, with SkiaSharp on the CPU alone. SDM's times are those of December 28, as rounded in this report, so
both sides come from different days. Without the call, 94 of 95 tests repeated the December 28 times within 10%.

| SDM on the CPU against SkiaSharp (CPU) | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| 4.154.0 without the call | 95 | 94 | 94 | 0 | 1 |
| **4.154.0 with the call** | 95 | **84** | 82 | 5 | 8 |
| 4.154.0 with the call, without the 7 tests below | 88 | **78** | 76 | 5 | 7 |
| 4.154.0 with the call, without the 6 Effects tests | 89 | **78** | 76 | 5 | 8 |
| 3.119.1, an older version, with the call | 95 | **81** | 77 | 6 | 12 |

The call makes window frames and opacity layers up to 2x as fast. JPEG, LoadResizeSave and MapRender do not change. The tests where SkiaSharp 4.154.0 now leads:

| Test | SDM | SkiaSharp, Dec 28 | SkiaSharp with the call | SDM / SkiaSharp |
|---|---:|---:|---:|---:|
| DrawShapes FillPathGradientBrush (a substitute in SkiaSharp) | 2.72 ms | 2.16 ms | 0.96 ms | 2.83 |
| Throughput, 4 workers, OpacityLayers | 14.6 ms | 22.0 ms | 13.8 ms | 1.06 |
| Throughput, 8 workers, OpacityLayers | 28.6 ms | 36.5 ms | 24.1 ms | 1.19 |
| Throughput, 16 workers, OpacityLayers | 60.6 ms | 69.6 ms | 47.3 ms | 1.28 |
| Throughput, 4 workers, WindowFrame4K | 27.4 ms | 38.1 ms | 26.1 ms | 1.05 |
| Throughput, 8 workers, WindowFrame4K | 54.2 ms | 66.8 ms | 47.0 ms | 1.15 |
| Throughput, 16 workers, WindowFrame4K | 110.8 ms | 140.2 ms | 107.5 ms | 1.03 |
| Throughput, 2 workers, WindowFrameZoom2 | 15.5 ms | 26.6 ms | 15.0 ms | 1.03 |
| Throughput, 4 workers, WindowFrameZoom2 | 29.9 ms | 39.8 ms | 26.2 ms | 1.14 |
| Throughput, 8 workers, WindowFrameZoom2 | 62.0 ms | 79.2 ms | 51.7 ms | 1.20 |
| Throughput, 16 workers, WindowFrameZoom2 | 127.0 ms | 154.0 ms | 118.6 ms | 1.07 |

SkiaSharp on the GPU was measured again with the call too. The totals hardly move (SDM faster in 27 of 69 when the frame stays on the GPU, and in 63 of 69 with readback).

## Result, December 28

| SDM on the CPU against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp (CPU) | 95 | **94** | 94 | 0 | 1 |
| SkiaSharp (CPU), without the 7 tests below | 88 | **88** | 88 | 0 | 0 |
| SkiaSharp (CPU), without the 6 Effects tests | 89 | **88** | 88 | 0 | 1 |
| GDI+ | 91 | **89** | 88 | 2 | 1 |
| GDI+, without the 7 tests below | 84 | **83** | 82 | 2 | 0 |
| SkiaSharp GPU, frame stays on the GPU | 69 | **28** | 27 | 3 | 39 |
| SkiaSharp GPU Readback, pixels in memory | 69 | **61** | 61 | 3 | 5 |
| ProGPU, frame stays on the GPU | 87 | **67** | 67 | 0 | 20 |
| ProGPU Readback, pixels in memory | 66 | **66** | 66 | 0 | 0 |
| Magick.NET | 5 | **5** | 5 | 0 | 0 |
| NetVips | 5 | **5** | 5 | 0 | 0 |
| MagicScaler | 1 | **1** | 1 | 0 | 0 |

Counted from the unrounded means of the first run. A test counts only where both libraries have a result.

**The 7 tests where SkiaSharp draws something different:** DrawShapes FillPathGradientBrush (SkiaSharp has no path gradient and draws a substitute), DrawShapes FillWithPattern (SDM softens the hatch like GDI+, SkiaSharp's is crisp), Processing Resize and LoadResizeSave (SkiaSharp skips pixels, so fine detail is jagged), and Throughput LoadResizeSave with 1, 2 and 4 workers. The 6 Effects tests use different blur implementations.

### Where SDM is not faster

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush, SkiaSharp (CPU) | 2.73 ms | 2.17 ms | 1.26 |
| DrawShapes FillPathGradientBrush, GDI+ | 2.73 ms | 2.59 ms | 1.06 |
| JpegEncode Image=mid-420-exif.jpg, Quality=100, GDI+ | 16.13 ms | 15.97 ms | 1.01 |
| DrawShapes EllipseStressTest, SkiaSharp GPU Readback | 6.47 ms | 2.71 ms | 2.39 |
| DrawShapes FillPathGradientBrush, SkiaSharp GPU Readback | 2.73 ms | 2.53 ms | 1.08 |
| LargeImages Enlarge-4K, SkiaSharp GPU Readback | 24.76 ms | 23.72 ms | 1.04 |
| LargeImages Rotate-1080p, SkiaSharp GPU Readback | 7.00 ms | 6.99 ms | 1.00 |
| LargeImages Rotate-4K, SkiaSharp GPU Readback | 28.45 ms | 23.96 ms | 1.19 |
| LargeImages Shadow-1080p, SkiaSharp GPU Readback | 6.90 ms | 6.78 ms | 1.02 |
| LargeImages Shadow-4K, SkiaSharp GPU Readback | 28.60 ms | 23.25 ms | 1.23 |
| Processing Resize, SkiaSharp GPU Readback | 2.33 ms | 1.39 ms | 1.68 |

SkiaSharp GPU is faster than SDM in 41 of 69 tests, and ProGPU in 20 of 87, when the finished frame stays on the GPU. The overview below has each of them (ratios below 1).

## Notes on this run

- **SDM GPU did everything on the CPU.** The package found the CPU faster for every operation on this graphics card, so both SDM columns are the same code and their differences are measurement noise.
- **ProGPU failed** in FillPolygon all-states and DrawText Outlined (both variants), and in FillPolygon mississippi and DrawText Plain (draw-only). It lost the GPU device or reported errors, in both runs.
- **SkiaSharp GPU and ProGPU** leave the frame on the GPU. Their `Readback` columns also copy the pixels into memory, where those of the CPU libraries already are.
- **LoadResizeSave** compares each library's plain way. The faster options of the others are in the detail table: SkiaSharp TargetSize, Magick SizeHint and NetVips (its default shrinks while it decodes).
- **The PC was idle:** other programs together used less than 5% of one core during each suite.
- Not run: Direct2D, WPF and the process memory suite. An empty cell means not measured, or that the library has no such operation.

### Repeated tests

JpegEncode, DrawShapes and UiFrame were measured a second time for SDM, GDI+ and SkiaSharp (CPU), because they hold the closest results. No test changed sides. The tables use run 1. These are the closest ones, as SDM's time divided by the other's (below 1 = SDM is faster):

| Test, against | Run 1 | Run 2 |
|---|---:|---:|
| DrawShapes FillPathGradientBrush, SkiaSharp | 1.26 | 1.27 |
| DrawShapes FillPathGradientBrush, GDI+ | 1.06 | 1.06 |
| JpegEncode adobergb-icc.jpg, quality 100, GDI+ | 0.97 | 0.96 |
| JpegEncode mid-420-exif.jpg, quality 100, GDI+ | 1.01 | 1.02 |
| JpegEncode mid-420-exif.jpg, quality 90, GDI+ | 0.93 | 0.89 |

## Overview

| Suite | Case | SDM new | SDM GPU | GDI+ | ProGPU | ProGPU Readback | SkiaSharp | SkiaSharp GPU | SkiaSharp GPU Readback | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 479 ms | 480 ms (1.00x) | 1.59 s (3.32x) | 2.40 s (5.01x) |  | 1.05 s (2.18x) |  |  | 2.48 s (5.17x) | 512 ms (1.07x) | 950 ms (1.98x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 9.9 ms |  | 10.2 ms (1.03x) | 58.4 ms (5.91x) |  | 25.6 ms (2.58x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 7.1 ms |  | 8.6 ms (1.22x) | 28.1 ms (3.95x) |  | 18.2 ms (2.57x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 8.1 ms |  | 9.1 ms (1.13x) | 31.2 ms (3.87x) |  | 20.5 ms (2.54x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.8 ms |  | 25.2 ms (1.97x) | 80.3 ms (6.27x) |  | 37.4 ms (2.92x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.0 ms |  | 22.0 ms (2.73x) | 33.3 ms (4.14x) |  | 20.1 ms (2.50x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.1 ms |  | 22.5 ms (2.46x) | 37.4 ms (4.09x) |  | 23.4 ms (2.56x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 68.9 ms |  | 144 ms (2.09x) | 446 ms (6.47x) |  | 183 ms (2.65x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 45.1 ms |  | 131 ms (2.92x) | 191 ms (4.24x) |  | 117 ms (2.60x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 52.1 ms |  | 137 ms (2.63x) | 226 ms (4.35x) |  | 142 ms (2.73x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 130 ms |  | 154 ms (1.19x) | 752 ms (5.80x) |  | 356 ms (2.74x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 85.3 ms |  | 133 ms (1.56x) | 361 ms (4.23x) |  | 223 ms (2.62x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 108 ms |  | 138 ms (1.28x) | 437 ms (4.04x) |  | 274 ms (2.53x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 16.1 ms |  | 16.0 ms (0.99x) | 96.8 ms (6.00x) |  | 42.5 ms (2.63x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 12.4 ms |  | 13.5 ms (1.09x) | 46.1 ms (3.73x) |  | 29.3 ms (2.37x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 13.3 ms |  | 14.3 ms (1.08x) | 52.5 ms (3.95x) |  | 33.2 ms (2.50x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms |  | 3.0 ms (1.11x) | 14.7 ms (5.46x) |  | 6.5 ms (2.40x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.5 ms |  | 2.5 ms (1.67x) | 6.0 ms (3.99x) |  | 3.7 ms (2.41x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms |  | 2.6 ms (1.42x) | 7.1 ms (3.84x) |  | 4.4 ms (2.38x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 11.2 ms |  | 20.2 ms (1.79x) | 66.3 ms (5.89x) |  | 28.9 ms (2.56x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 7.4 ms |  | 18.3 ms (2.47x) | 29.0 ms (3.92x) |  | 17.9 ms (2.42x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.9 ms |  | 18.7 ms (2.36x) | 32.6 ms (4.11x) |  | 20.2 ms (2.55x) |  |  |  |  |  |
| JpegDecode | - | 152 ms |  | 179 ms (1.18x) | 950 ms (6.26x) |  | 279 ms (1.84x) |  |  |  |  |  |
| FillPolygon | Case=all-states | 17.5 ms |  | 24.1 ms (1.38x) | failed | failed | 25.4 ms (1.46x) | 1.8 ms (0.11x) | 120 ms (6.87x) |  |  |  |
| FillPolygon | Case=mississippi | 223 us |  | 582 us (2.61x) | failed | 12.7 ms (57.08x) | 378 us (1.69x) | 986 us (4.41x) | 2.8 ms (12.34x) |  |  |  |
| FillPolygon | Case=utah | 227 us |  | 651 us (2.86x) | 1.9 ms (8.31x) | 10.2 ms (44.93x) | 281 us (1.24x) | 1.0 ms (4.60x) | 3.9 ms (17.02x) |  |  |  |
| DrawText | Case=Decorated | 370 us |  | 1.9 ms (5.23x) | 1.0 ms (2.80x) | 6.4 ms (17.19x) | 756 us (2.04x) | 533 us (1.44x) | 2.6 ms (7.01x) |  |  |  |
| DrawText | Case=Outlined | 12.1 ms |  | 37.3 ms (3.09x) | failed | failed | 17.7 ms (1.47x) | 16.4 ms (1.36x) | 19.0 ms (1.57x) |  |  |  |
| DrawText | Case=Plain | 333 us |  | 1.7 ms (5.10x) | failed | 4.9 ms (14.76x) | 559 us (1.68x) | 819 us (2.46x) | 1.7 ms (5.07x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 334 us |  | 1.2 ms (3.64x) | 1.2 ms (3.73x) | 6.3 ms (18.97x) | 730 us (2.18x) | 385 us (1.15x) | 2.4 ms (7.24x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 3.3 ms |  | 8.1 ms (2.48x) | 1.6 ms (0.49x) | 5.7 ms (1.73x) | 8.5 ms (2.58x) | 14.0 ms (4.26x) | 16.6 ms (5.06x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 601 us |  | 1.4 ms (2.39x) | 1.3 ms (2.11x) | 5.7 ms (9.54x) | 1.7 ms (2.91x) | 2.7 ms (4.43x) | 3.9 ms (6.46x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 6.5 ms |  | 16.6 ms (2.56x) | 4.6 ms (0.70x) | 9.2 ms (1.42x) | 18.9 ms (2.92x) | 1.4 ms (0.22x) | 2.7 ms (0.42x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 2.7 ms |  | 2.6 ms (0.95x) | 1.4 ms (0.50x) | 6.1 ms (2.25x) | 2.2 ms (0.79x) | 1.1 ms (0.41x) | 2.5 ms (0.93x) |  |  |  |
| DrawShapes | Case=FillRectangle | 632 us |  | 7.1 ms (11.28x) | 3.2 ms (5.03x) | 8.0 ms (12.64x) | 992 us (1.57x) | 2.2 ms (3.43x) | 3.2 ms (5.12x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 206 us |  | 805 us (3.90x) | 1.1 ms (5.48x) | 6.0 ms (29.28x) | 2.5 ms (12.24x) | 1.1 ms (5.21x) | 2.0 ms (9.52x) |  |  |  |
| MapRender | - | 11.8 ms |  | 28.4 ms (2.41x) | 19.3 ms (1.64x) | 37.0 ms (3.14x) | 37.2 ms (3.16x) | 10.8 ms (0.91x) | 24.6 ms (2.09x) |  |  |  |
| UiFrame | Case=AnimationTick | 2.6 ms | 2.6 ms (1.01x) | 9.7 ms (3.74x) | 22.6 ms (8.72x) | 30.2 ms (11.64x) | 5.7 ms (2.19x) | 1.9 ms (0.75x) | 8.1 ms (3.12x) |  |  |  |
| UiFrame | Case=DataGrid | 2.5 ms | 2.5 ms (1.00x) | 11.1 ms (4.40x) | 11.6 ms (4.58x) | 32.0 ms (12.68x) | 3.6 ms (1.43x) | 3.3 ms (1.29x) | 8.9 ms (3.52x) |  |  |  |
| UiFrame | Case=DirtyRegion | 179 us | 180 us (1.01x) | 458 us (2.56x) | 1.4 ms (8.09x) | 23.1 ms (129.35x) | 205 us (1.15x) | 303 us (1.69x) | 6.8 ms (37.95x) |  |  |  |
| UiFrame | Case=Effects | 4.5 ms | 4.5 ms (1.01x) | 54.7 ms (12.18x) | 95.8 ms (21.33x) | 122 ms (27.25x) | 9.4 ms (2.10x) | 2.3 ms (0.52x) | 7.9 ms (1.76x) |  |  |  |
| UiFrame | Case=OpacityLayers | 7.9 ms | 8.0 ms (1.01x) | 39.0 ms (4.91x) | 126 ms (15.86x) | 129 ms (16.20x) | 17.3 ms (2.18x) | 3.2 ms (0.41x) | 9.4 ms (1.18x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 2.6 ms | 2.6 ms (0.98x) | 9.6 ms (3.62x) | 3.6 ms (1.36x) | 27.1 ms (10.24x) | 5.5 ms (2.07x) | 1.9 ms (0.73x) | 7.4 ms (2.81x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 8.5 ms | 8.5 ms (1.00x) | 28.9 ms (3.40x) | 6.0 ms (0.70x) | 62.9 ms (7.39x) | 18.7 ms (2.20x) | 1.7 ms (0.20x) | 27.5 ms (3.24x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 4.3 ms | 4.7 ms (1.10x) | 14.5 ms (3.39x) | 4.5 ms (1.07x) | 36.7 ms (8.61x) | 9.0 ms (2.12x) | 1.8 ms (0.42x) | 11.4 ms (2.66x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.0 ms | 6.0 ms (1.00x) | 20.3 ms (3.37x) | 5.5 ms (0.91x) | 46.3 ms (7.69x) | 12.5 ms (2.07x) | 3.0 ms (0.50x) | 15.6 ms (2.59x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 10.9 ms | 10.2 ms (0.93x) | 33.8 ms (3.10x) | 7.6 ms (0.69x) | 65.9 ms (6.04x) | 20.7 ms (1.90x) | 2.5 ms (0.23x) | 25.9 ms (2.38x) |  |  |  |
| Processing | Case=Crop | 115 us | 118 us (1.02x) | 9.0 ms (77.85x) | 15.2 ms (131.42x) | 16.7 ms (144.55x) | 734 us (6.36x) | 1.1 ms (9.22x) | 2.5 ms (21.99x) | 4.3 ms (37.32x) | 707 us (6.12x) |  |
| Processing | Case=Resize | 2.3 ms | 2.2 ms (0.94x) | 16.4 ms (7.03x) | 2.7 ms (1.16x) | 4.5 ms (1.94x) | 4.9 ms (2.10x) | 1.1 ms (0.49x) | 1.4 ms (0.59x) | 55.0 ms (23.58x) | 7.8 ms (3.35x) |  |
| Processing | Case=Rotate | 9.1 ms | 9.1 ms (1.00x) | 42.7 ms (4.67x) | 18.9 ms (2.07x) | 55.6 ms (6.08x) | 33.6 ms (3.68x) | 1.3 ms (0.14x) | 19.1 ms (2.09x) | 1.61 s (176.19x) | 59.4 ms (6.50x) |  |
| Processing | Case=Skew | 7.2 ms | 7.2 ms (1.00x) | 40.5 ms (5.61x) | 15.3 ms (2.12x) | 45.1 ms (6.24x) | 29.8 ms (4.12x) | 1.2 ms (0.17x) | 14.9 ms (2.06x) | 726 ms (100.47x) | 52.9 ms (7.32x) |  |
| LargeImages | Case=Blur-1080p | 3.5 ms | 3.6 ms (1.04x) |  |  |  | 29.7 ms (8.54x) | 1.6 ms (0.46x) | 7.1 ms (2.03x) |  |  |  |
| LargeImages | Case=Blur-4K | 14.0 ms | 13.9 ms (0.99x) |  |  |  | 148 ms (10.58x) | 3.4 ms (0.25x) | 25.1 ms (1.80x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 5.6 ms | 5.6 ms (1.00x) | 17.4 ms (3.13x) | 5.9 ms (1.06x) | 28.8 ms (5.18x) | 52.9 ms (9.53x) | 2.0 ms (0.35x) | 7.2 ms (1.30x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 24.8 ms | 24.8 ms (1.00x) | 69.2 ms (2.79x) | 21.0 ms (0.85x) | 75.5 ms (3.05x) | 212 ms (8.57x) | 5.7 ms (0.23x) | 23.7 ms (0.96x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 7.0 ms | 7.0 ms (1.00x) | 95.3 ms (13.61x) | 5.8 ms (0.83x) | 29.8 ms (4.26x) | 54.2 ms (7.75x) | 1.9 ms (0.27x) | 7.0 ms (1.00x) |  |  |  |
| LargeImages | Case=Rotate-4K | 28.5 ms | 28.5 ms (1.00x) | 381 ms (13.39x) | 20.7 ms (0.73x) | 89.4 ms (3.14x) | 217 ms (7.64x) | 5.7 ms (0.20x) | 24.0 ms (0.84x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 6.9 ms | 6.9 ms (1.00x) |  |  |  | 25.7 ms (3.72x) | 1.6 ms (0.23x) | 6.8 ms (0.98x) |  |  |  |
| LargeImages | Case=Shadow-4K | 28.6 ms | 28.7 ms (1.00x) |  |  |  | 126 ms (4.41x) | 3.3 ms (0.12x) | 23.2 ms (0.81x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 2.6 ms | 2.7 ms (1.03x) | 11.2 ms (4.29x) | 20.9 ms (8.00x) | 31.0 ms (11.85x) | 3.7 ms (1.43x) | 3.4 ms (1.32x) | 11.3 ms (4.30x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 3.2 ms | 3.2 ms (1.00x) | 8.1 ms (2.55x) | 2.4 ms (0.74x) | 7.7 ms (2.42x) | 7.6 ms (2.38x) | 4.1 ms (1.30x) | 5.1 ms (1.59x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 4.6 ms | 4.6 ms (0.99x) | 59.6 ms (12.99x) | 104 ms (22.77x) | 120 ms (26.20x) | 9.7 ms (2.12x) | 3.1 ms (0.68x) | 8.9 ms (1.95x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 30.4 ms | 29.5 ms (0.97x) | 71.4 ms (2.34x) | 158 ms (5.21x) | 161 ms (5.30x) | 64.5 ms (2.12x) |  |  |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 8.2 ms | 8.2 ms (1.00x) | 39.4 ms (4.82x) | 131 ms (15.98x) | 141 ms (17.27x) | 16.4 ms (2.00x) | 3.3 ms (0.40x) | 9.8 ms (1.20x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 2.9 ms | 2.8 ms (0.98x) | 9.8 ms (3.40x) | 4.0 ms (1.38x) | 28.4 ms (9.84x) | 5.7 ms (1.98x) | 2.7 ms (0.92x) | 8.5 ms (2.94x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.8 ms | 8.9 ms (1.00x) | 28.9 ms (3.27x) | 6.1 ms (0.69x) | 72.4 ms (8.19x) | 19.4 ms (2.19x) | 3.1 ms (0.35x) | 26.3 ms (2.97x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 10.8 ms | 10.4 ms (0.97x) | 34.3 ms (3.18x) | 8.1 ms (0.76x) | 65.0 ms (6.03x) | 22.1 ms (2.05x) | 2.7 ms (0.25x) | 27.0 ms (2.51x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 29.2 ms | 29.2 ms (1.00x) | 240 ms (8.22x) | 93.8 ms (3.21x) | 117 ms (4.01x) | 216 ms (7.40x) | 272 ms (9.30x) | 302 ms (10.36x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 40.0 ms | 39.4 ms (0.99x) | 261 ms (6.54x) | 473 ms (11.84x) | 434 ms (10.86x) | 91.0 ms (2.28x) | 84.4 ms (2.11x) | 110 ms (2.75x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 60.6 ms | 60.4 ms (1.00x) | 561 ms (9.25x) | 1.87 s (30.78x) | 2.03 s (33.48x) | 69.6 ms (1.15x) | 45.0 ms (0.74x) | 101 ms (1.66x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 32.1 ms | 32.1 ms (1.00x) | 189 ms (5.87x) | 44.6 ms (1.39x) | 101 ms (3.16x) | 72.3 ms (2.25x) | 77.7 ms (2.42x) | 105 ms (3.26x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 111 ms | 111 ms (1.00x) | 515 ms (4.65x) | 84.3 ms (0.76x) | 288 ms (2.60x) | 140 ms (1.27x) | 95.5 ms (0.86x) | 251 ms (2.27x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 127 ms | 126 ms (0.99x) | 593 ms (4.67x) | 107 ms (0.84x) | 311 ms (2.45x) | 154 ms (1.21x) | 109 ms (0.86x) | 275 ms (2.16x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 3.8 ms | 3.9 ms (1.01x) | 29.0 ms (7.53x) | 14.3 ms (3.71x) | 43.1 ms (11.19x) | 6.7 ms (1.74x) | 12.0 ms (3.11x) | 26.3 ms (6.84x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 3.2 ms | 3.3 ms (1.02x) | 18.4 ms (5.74x) | 4.2 ms (1.31x) | 10.8 ms (3.37x) | 7.7 ms (2.41x) | 4.7 ms (1.47x) | 6.3 ms (1.97x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 6.9 ms | 6.9 ms (1.00x) | 67.7 ms (9.80x) | 120 ms (17.35x) | 151 ms (21.84x) | 11.3 ms (1.63x) | 4.8 ms (0.70x) | 12.5 ms (1.81x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 30.9 ms | 30.5 ms (0.99x) | 112 ms (3.64x) | 185 ms (5.98x) | 182 ms (5.91x) | 66.1 ms (2.14x) |  |  |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 10.0 ms | 10.0 ms (1.00x) | 72.8 ms (7.26x) | 228 ms (22.77x) | 190 ms (18.96x) | 17.8 ms (1.78x) | 5.2 ms (0.52x) | 12.7 ms (1.27x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.9 ms | 3.9 ms (1.00x) | 22.9 ms (5.86x) | 6.1 ms (1.57x) | 31.6 ms (8.08x) | 6.6 ms (1.68x) | 4.0 ms (1.02x) | 12.0 ms (3.06x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 13.3 ms | 13.3 ms (1.00x) | 62.3 ms (4.70x) | 11.1 ms (0.84x) | 79.8 ms (6.01x) | 23.2 ms (1.75x) | 4.6 ms (0.34x) | 31.9 ms (2.40x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 15.5 ms | 15.4 ms (0.99x) | 72.4 ms (4.66x) | 14.0 ms (0.90x) | 84.2 ms (5.42x) | 26.6 ms (1.71x) | 4.3 ms (0.27x) | 33.4 ms (2.15x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 6.5 ms | 6.5 ms (1.00x) | 59.7 ms (9.11x) | 25.8 ms (3.93x) | 51.0 ms (7.79x) | 51.1 ms (7.80x) | 60.7 ms (9.27x) | 72.7 ms (11.10x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 3.3 ms | 3.4 ms (1.02x) | 38.2 ms (11.50x) | 7.8 ms (2.34x) | 13.9 ms (4.20x) | 8.2 ms (2.47x) | 4.4 ms (1.34x) | 7.1 ms (2.14x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 11.0 ms | 11.1 ms (1.01x) | 86.8 ms (7.92x) | 151 ms (13.76x) | 190 ms (17.37x) | 21.7 ms (1.98x) | 24.0 ms (2.19x) | 35.1 ms (3.21x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 32.5 ms | 32.1 ms (0.99x) | 195 ms (6.00x) | 224 ms (6.90x) | 228 ms (7.03x) | 69.4 ms (2.14x) |  |  |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 14.6 ms | 14.6 ms (1.00x) | 140 ms (9.61x) | 464 ms (31.85x) | 494 ms (33.95x) | 22.0 ms (1.51x) | 10.9 ms (0.75x) | 24.1 ms (1.65x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 7.3 ms | 7.4 ms (1.01x) | 46.8 ms (6.38x) | 11.2 ms (1.52x) | 35.1 ms (4.79x) | 16.4 ms (2.24x) | 19.9 ms (2.71x) | 31.3 ms (4.27x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 27.4 ms | 26.2 ms (0.96x) | 125 ms (4.56x) | 21.8 ms (0.80x) | 110 ms (4.00x) | 38.1 ms (1.39x) | 26.7 ms (0.98x) | 63.3 ms (2.31x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 29.9 ms | 30.4 ms (1.02x) | 148 ms (4.93x) | 26.8 ms (0.90x) | 118 ms (3.94x) | 39.8 ms (1.33x) | 27.9 ms (0.93x) | 66.6 ms (2.23x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 14.1 ms | 14.3 ms (1.01x) | 117 ms (8.30x) | 45.1 ms (3.19x) | 70.5 ms (4.99x) | 106 ms (7.47x) | 139 ms (9.82x) | 146 ms (10.34x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 19.8 ms | 20.1 ms (1.01x) | 151 ms (7.60x) | 248 ms (12.51x) | 285 ms (14.38x) | 41.9 ms (2.11x) | 45.7 ms (2.31x) | 58.6 ms (2.96x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 28.6 ms | 29.1 ms (1.01x) | 279 ms (9.75x) | 899 ms (31.38x) | 950 ms (33.16x) | 36.5 ms (1.27x) | 24.3 ms (0.85x) | 42.9 ms (1.50x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 15.3 ms | 15.2 ms (1.00x) | 94.3 ms (6.18x) | 25.9 ms (1.70x) | 57.3 ms (3.76x) | 34.0 ms (2.23x) | 42.0 ms (2.75x) | 59.5 ms (3.90x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 54.2 ms | 53.8 ms (0.99x) | 252 ms (4.66x) | 42.9 ms (0.79x) | 173 ms (3.20x) | 66.8 ms (1.23x) | 51.7 ms (0.95x) | 123 ms (2.27x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 62.0 ms | 61.0 ms (0.98x) | 298 ms (4.81x) | 53.2 ms (0.86x) | 180 ms (2.90x) | 79.2 ms (1.28x) | 57.4 ms (0.92x) | 127 ms (2.05x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 479 ms | 645 us | 121.8 MB | 1.00 |  |
| - | SDM GPU | 480 ms | 89.3 us | 121.8 MB | 1.00 | CPU |
| - | GDI+ | 1.59 s | 3.1 ms | 0 B | 3.32 |  |
| - | ProGPU | 2.40 s | 5.4 ms | 755.3 MB | 5.01 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 1.05 s | 15.7 ms | 19.7 KB | 2.18 |  |
| - | SkiaSharp TargetSize | 539 ms | 8.4 ms | 23.6 KB | 1.13 |  |
| - | Magick | 2.48 s | 4.1 ms | 111.8 KB | 5.17 |  |
| - | Magick SizeHint | 551 ms | 544 us | 122.2 KB | 1.15 |  |
| - | NetVips | 512 ms | 1.2 ms | 65.7 KB | 1.07 |  |
| - | NetVips FullDecode | 663 ms | 771 us | 83.8 KB | 1.38 |  |
| - | MagicScaler | 950 ms | 1.4 ms | 28.9 KB | 1.98 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 9.9 ms | 128 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 10.2 ms | 65.1 us | 645 B | 1.03 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 58.4 ms | 20.4 us | 2.6 KB | 5.91 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 25.6 ms | 95.4 us | 0 B | 2.58 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 7.1 ms | 15.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 8.6 ms | 49.4 us | 0 B | 1.22 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 28.1 ms | 81.8 us | 0 B | 3.95 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 18.2 ms | 71.0 us | 0 B | 2.57 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 8.1 ms | 3.3 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 9.1 ms | 5.0 us | 604 B | 1.13 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 31.2 ms | 19.2 us | 2.6 KB | 3.87 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 20.5 ms | 115 us | 0 B | 2.54 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.8 ms | 42.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 25.2 ms | 17.1 us | 0 B | 1.97 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 80.3 ms | 56.0 us | 0 B | 6.27 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 37.4 ms | 45.8 us | 0 B | 2.92 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 8.0 ms | 116 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 22.0 ms | 17.2 us | 1.2 KB | 2.73 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 33.3 ms | 427 us | 2.6 KB | 4.14 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 20.1 ms | 79.1 us | 0 B | 2.50 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 9.1 ms | 4.8 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 22.5 ms | 5.7 us | 0 B | 2.46 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 37.4 ms | 20.8 us | 2.6 KB | 4.09 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.4 ms | 28.5 us | 0 B | 2.56 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 68.9 ms | 559 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 144 ms | 131 us | 0 B | 2.09 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 446 ms | 226 us | 0 B | 6.47 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 183 ms | 151 us | 0 B | 2.65 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 45.1 ms | 28.1 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 131 ms | 225 us | 0 B | 2.92 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 191 ms | 100 us | 0 B | 4.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 117 ms | 49.7 us | 0 B | 2.60 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 52.1 ms | 250 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 137 ms | 222 us | 0 B | 2.63 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 226 ms | 384 us | 0 B | 4.35 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 142 ms | 432 us | 0 B | 2.73 |  |
| Image=large.jpg, Quality=100 | SDM new | 130 ms | 240 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | GDI+ | 154 ms | 156 us | 0 B | 1.19 |  |
| Image=large.jpg, Quality=100 | ProGPU | 752 ms | 445 us | 0 B | 5.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=100 | SkiaSharp | 356 ms | 2.3 ms | 0 B | 2.74 |  |
| Image=large.jpg, Quality=75 | SDM new | 85.3 ms | 35.0 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | GDI+ | 133 ms | 637 us | 0 B | 1.56 |  |
| Image=large.jpg, Quality=75 | ProGPU | 361 ms | 188 us | 0 B | 4.23 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=75 | SkiaSharp | 223 ms | 338 us | 0 B | 2.62 |  |
| Image=large.jpg, Quality=90 | SDM new | 108 ms | 175 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | GDI+ | 138 ms | 240 us | 0 B | 1.28 |  |
| Image=large.jpg, Quality=90 | ProGPU | 437 ms | 3.7 ms | 0 B | 4.04 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=90 | SkiaSharp | 274 ms | 96.4 us | 0 B | 2.53 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 16.1 ms | 5.4 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 16.0 ms | 19.4 us | 990 B | 0.99 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 96.8 ms | 176 us | 0 B | 6.00 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 42.5 ms | 20.0 us | 0 B | 2.63 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 12.4 ms | 144 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 13.5 ms | 43.8 us | 868 B | 1.09 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 46.1 ms | 11.9 us | 2.6 KB | 3.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 29.3 ms | 106 us | 0 B | 2.37 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 13.3 ms | 7.5 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 14.3 ms | 32.9 us | 923 B | 1.08 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 52.5 ms | 127 us | 2.6 KB | 3.95 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 33.2 ms | 119 us | 0 B | 2.50 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.7 ms | 12.4 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 3.0 ms | 1.6 us | 434 B | 1.11 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 14.7 ms | 47.2 us | 1.9 KB | 5.46 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.5 ms | 3.1 us | 482 B | 2.40 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.5 ms | 3.1 us | 913.9 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 2.5 ms | 18.2 us | 434 B | 1.67 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 6.0 ms | 4.3 us | 1.6 KB | 3.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.7 ms | 2.3 us | 433 B | 2.41 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.9 ms | 623 ns | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 2.6 ms | 5.8 us | 434 B | 1.42 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 7.1 ms | 3.1 us | 1.6 KB | 3.84 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.4 ms | 10.4 us | 433 B | 2.38 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 11.2 ms | 5.3 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 20.2 ms | 20.5 us | 0 B | 1.79 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 66.3 ms | 137 us | 0 B | 5.89 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 28.9 ms | 19.5 us | 0 B | 2.56 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 7.4 ms | 110 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 18.3 ms | 50.8 us | 0 B | 2.47 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 29.0 ms | 19.0 us | 2.6 KB | 3.92 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 17.9 ms | 17.5 us | 0 B | 2.42 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.9 ms | 46.1 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 18.7 ms | 40.9 us | 0 B | 2.36 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 32.6 ms | 72.4 us | 2.6 KB | 4.11 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 20.2 ms | 25.1 us | 0 B | 2.55 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 152 ms | 364 us | 10.4 MB | 1.00 |  |
| - | GDI+ | 179 ms | 1.5 ms | 0 B | 1.18 |  |
| - | ProGPU | 950 ms | 1.7 ms | 472.8 MB | 6.26 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 279 ms | 674 us | 0 B | 1.84 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 17.5 ms | 159 us | 0 B | 1.00 |  |
| Case=all-states | GDI+ | 24.1 ms | 36.2 us | 0 B | 1.38 |  |
| Case=all-states | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=all-states | ProGPU Readback | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=all-states | SkiaSharp | 25.4 ms | 36.3 us | 0 B | 1.46 |  |
| Case=all-states | SkiaSharp GPU | 1.8 ms | 56.2 us | 0 B | 0.11 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=all-states | SkiaSharp GPU Readback | 120 ms | 195 us | 0 B | 6.87 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=mississippi | SDM new | 223 us | 1.4 us | 0 B | 1.00 |  |
| Case=mississippi | GDI+ | 582 us | 141 ns | 0 B | 2.61 |  |
| Case=mississippi | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=mississippi | ProGPU Readback | 12.7 ms | 12.9 us | 7.6 MB | 57.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=mississippi | SkiaSharp | 378 us | 288 ns | 0 B | 1.69 |  |
| Case=mississippi | SkiaSharp GPU | 986 us | 4.4 us | 0 B | 4.41 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=mississippi | SkiaSharp GPU Readback | 2.8 ms | 37.0 us | 0 B | 12.34 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=utah | SDM new | 227 us | 40 ns | 0 B | 1.00 |  |
| Case=utah | GDI+ | 651 us | 4.1 us | 0 B | 2.86 |  |
| Case=utah | ProGPU | 1.9 ms | 2.1 us | 3.2 KB | 8.31 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=utah | ProGPU Readback | 10.2 ms | 36.2 us | 7.6 MB | 44.93 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=utah | SkiaSharp | 281 us | 1.3 us | 0 B | 1.24 |  |
| Case=utah | SkiaSharp GPU | 1.0 ms | 6.3 us | 0 B | 4.60 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=utah | SkiaSharp GPU Readback | 3.9 ms | 210 us | 0 B | 17.02 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 370 us | 1.1 us | 0 B | 1.00 |  |
| Case=Decorated | GDI+ | 1.9 ms | 3.3 us | 0 B | 5.23 |  |
| Case=Decorated | ProGPU | 1.0 ms | 47.2 us | 215.6 KB | 2.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Decorated | ProGPU Readback | 6.4 ms | 59.2 us | 3.9 MB | 17.19 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Decorated | SkiaSharp | 756 us | 8.5 us | 4.1 KB | 2.04 |  |
| Case=Decorated | SkiaSharp GPU | 533 us | 3.6 us | 4.1 KB | 1.44 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Decorated | SkiaSharp GPU Readback | 2.6 ms | 7.6 us | 4.1 KB | 7.01 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Outlined | SDM new | 12.1 ms | 20.7 us | 2.2 MB | 1.00 |  |
| Case=Outlined | GDI+ | 37.3 ms | 182 us | 0 B | 3.09 |  |
| Case=Outlined | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Outlined | ProGPU Readback | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Outlined | SkiaSharp | 17.7 ms | 108 us | 2.7 KB | 1.47 |  |
| Case=Outlined | SkiaSharp GPU | 16.4 ms | 26.4 us | 2.6 KB | 1.36 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Outlined | SkiaSharp GPU Readback | 19.0 ms | 34.3 us | 2.6 KB | 1.57 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Plain | SDM new | 333 us | 183 ns | 0 B | 1.00 |  |
| Case=Plain | GDI+ | 1.7 ms | 2.1 us | 0 B | 5.10 |  |
| Case=Plain | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Plain | ProGPU Readback | 4.9 ms | 17.6 us | 3.7 MB | 14.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Plain | SkiaSharp | 559 us | 330 ns | 4.1 KB | 1.68 |  |
| Case=Plain | SkiaSharp GPU | 819 us | 101 us | 4.1 KB | 2.46 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Plain | SkiaSharp GPU Readback | 1.7 ms | 15.5 us | 4.1 KB | 5.07 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=RepeatedGlyphs | SDM new | 334 us | 516 ns | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | GDI+ | 1.2 ms | 1.5 us | 0 B | 3.64 |  |
| Case=RepeatedGlyphs | ProGPU | 1.2 ms | 10.1 us | 18.0 KB | 3.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=RepeatedGlyphs | ProGPU Readback | 6.3 ms | 4.1 us | 3.7 MB | 18.97 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=RepeatedGlyphs | SkiaSharp | 730 us | 583 ns | 4.1 KB | 2.18 |  |
| Case=RepeatedGlyphs | SkiaSharp GPU | 385 us | 8.1 us | 4.1 KB | 1.15 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=RepeatedGlyphs | SkiaSharp GPU Readback | 2.4 ms | 14.1 us | 4.1 KB | 7.24 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 3.3 ms | 15.4 us | 0 B | 1.00 |  |
| Case=DrawBeziers | GDI+ | 8.1 ms | 22.1 us | 0 B | 2.48 |  |
| Case=DrawBeziers | ProGPU | 1.6 ms | 9.4 us | 134.4 KB | 0.49 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawBeziers | ProGPU Readback | 5.7 ms | 31.0 us | 3.8 MB | 1.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawBeziers | SkiaSharp | 8.5 ms | 133 us | 16.4 KB | 2.58 |  |
| Case=DrawBeziers | SkiaSharp GPU | 14.0 ms | 646 us | 16.4 KB | 4.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawBeziers | SkiaSharp GPU Readback | 16.6 ms | 668 us | 16.9 KB | 5.06 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawPolygon | SDM new | 601 us | 501 ns | 0 B | 1.00 |  |
| Case=DrawPolygon | GDI+ | 1.4 ms | 834 ns | 0 B | 2.39 |  |
| Case=DrawPolygon | ProGPU | 1.3 ms | 5.4 us | 48.7 KB | 2.11 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawPolygon | ProGPU Readback | 5.7 ms | 18.9 us | 3.7 MB | 9.54 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawPolygon | SkiaSharp | 1.7 ms | 18.4 us | 7.1 KB | 2.91 |  |
| Case=DrawPolygon | SkiaSharp GPU | 2.7 ms | 8.3 us | 7.1 KB | 4.43 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawPolygon | SkiaSharp GPU Readback | 3.9 ms | 40.4 us | 7.1 KB | 6.46 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=EllipseStressTest | SDM new | 6.5 ms | 2.4 us | 0 B | 1.00 |  |
| Case=EllipseStressTest | GDI+ | 16.6 ms | 6.0 us | 0 B | 2.56 |  |
| Case=EllipseStressTest | ProGPU | 4.6 ms | 6.0 us | 305.5 KB | 0.70 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=EllipseStressTest | ProGPU Readback | 9.2 ms | 107 us | 4.0 MB | 1.42 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=EllipseStressTest | SkiaSharp | 18.9 ms | 25.8 us | 0 B | 2.92 |  |
| Case=EllipseStressTest | SkiaSharp GPU | 1.4 ms | 24.8 us | 0 B | 0.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=EllipseStressTest | SkiaSharp GPU Readback | 2.7 ms | 44.9 us | 0 B | 0.42 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillPathGradientBrush | SDM new | 2.7 ms | 3.3 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | GDI+ | 2.6 ms | 3.0 us | 433 B | 0.95 |  |
| Case=FillPathGradientBrush | ProGPU | 1.4 ms | 7.1 us | 5.3 KB | 0.50 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillPathGradientBrush | ProGPU Readback | 6.1 ms | 34.1 us | 3.7 MB | 2.25 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillPathGradientBrush | SkiaSharp | 2.2 ms | 3.0 us | 886 B | 0.79 |  |
| Case=FillPathGradientBrush | SkiaSharp GPU | 1.1 ms | 3.7 us | 862 B | 0.41 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillPathGradientBrush | SkiaSharp GPU Readback | 2.5 ms | 40.5 us | 900 B | 0.93 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillRectangle | SDM new | 632 us | 4.9 us | 0 B | 1.00 |  |
| Case=FillRectangle | GDI+ | 7.1 ms | 8.5 us | 0 B | 11.28 |  |
| Case=FillRectangle | ProGPU | 3.2 ms | 6.4 us | 607.0 KB | 5.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillRectangle | ProGPU Readback | 8.0 ms | 43.8 us | 4.3 MB | 12.64 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillRectangle | SkiaSharp | 992 us | 898 ns | 0 B | 1.57 |  |
| Case=FillRectangle | SkiaSharp GPU | 2.2 ms | 81.8 us | 0 B | 3.43 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillRectangle | SkiaSharp GPU Readback | 3.2 ms | 89.0 us | 0 B | 5.12 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillWithPattern | SDM new | 206 us | 5.0 us | 413 B | 1.00 |  |
| Case=FillWithPattern | GDI+ | 805 us | 480 ns | 43 B | 3.90 |  |
| Case=FillWithPattern | ProGPU | 1.1 ms | 2.3 us | 3.1 KB | 5.48 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillWithPattern | ProGPU Readback | 6.0 ms | 50.5 us | 3.7 MB | 29.28 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillWithPattern | SkiaSharp | 2.5 ms | 5.1 us | 249 B | 12.24 |  |
| Case=FillWithPattern | SkiaSharp GPU | 1.1 ms | 15.8 us | 221 B | 5.21 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillWithPattern | SkiaSharp GPU Readback | 2.0 ms | 129 us | 234 B | 9.52 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 11.8 ms | 93.6 us | 0 B | 1.00 |  |
| - | GDI+ | 28.4 ms | 150 us | 0 B | 2.41 |  |
| - | ProGPU | 19.3 ms | 33.1 us | 3.3 MB | 1.64 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | ProGPU Readback | 37.0 ms | 52.4 us | 26.2 MB | 3.14 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 37.2 ms | 128 us | 0 B | 3.16 |  |
| - | SkiaSharp GPU | 10.8 ms | 43.3 us | 0 B | 0.91 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| - | SkiaSharp GPU Readback | 24.6 ms | 95.1 us | 0 B | 2.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 2.6 ms | 11.5 us | 123.5 KB | 1.00 | worst frame 3.53 ms, p99 3.31 ms, over 289 frames |
| Case=AnimationTick | SDM GPU | 2.6 ms | 29.4 us | 123.5 KB | 1.01 | worst frame 3.69 ms, p99 3.35 ms, over 289 frames; CPU |
| Case=AnimationTick | GDI+ | 9.7 ms | 13.1 us | 8.8 KB | 3.74 | worst frame 12.76 ms, p99 11.28 ms, over 122 frames |
| Case=AnimationTick | ProGPU | 22.6 ms | 3.7 ms | 254.1 KB | 8.72 | worst frame 35.14 ms, p99 35.14 ms, over 9 frames; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=AnimationTick | ProGPU Readback | 30.2 ms | 2.2 ms | 16.1 MB | 11.64 | worst frame 49.75 ms, p99 49.75 ms, over 35 frames; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=AnimationTick | SkiaSharp | 5.7 ms | 30.7 us | 17.1 KB | 2.19 | worst frame 8.10 ms, p99 6.96 ms, over 207 frames |
| Case=AnimationTick | SkiaSharp GPU | 1.9 ms | 4.1 us | 17.1 KB | 0.75 | worst frame 2.86 ms, p99 2.65 ms, over 697 frames; device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=AnimationTick | SkiaSharp GPU Readback | 8.1 ms | 243 us | 17.3 KB | 3.12 | worst frame 12.50 ms, p99 12.50 ms, over 156 frames; device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DataGrid | SDM new | 2.5 ms | 9.6 us | 315.2 KB | 1.00 |  |
| Case=DataGrid | SDM GPU | 2.5 ms | 4.4 us | 315.2 KB | 1.00 | CPU |
| Case=DataGrid | GDI+ | 11.1 ms | 18.2 us | 52.2 KB | 4.40 |  |
| Case=DataGrid | ProGPU | 11.6 ms | 606 us | 3.5 MB | 4.58 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DataGrid | ProGPU Readback | 32.0 ms | 631 us | 19.3 MB | 12.68 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DataGrid | SkiaSharp | 3.6 ms | 9.9 us | 81.3 KB | 1.43 |  |
| Case=DataGrid | SkiaSharp GPU | 3.3 ms | 18.7 us | 81.3 KB | 1.29 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DataGrid | SkiaSharp GPU Readback | 8.9 ms | 48.1 us | 81.5 KB | 3.52 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DirtyRegion | SDM new | 179 us | 336 ns | 21.8 KB | 1.00 |  |
| Case=DirtyRegion | SDM GPU | 180 us | 2.1 us | 21.8 KB | 1.01 | CPU |
| Case=DirtyRegion | GDI+ | 458 us | 975 ns | 1.5 KB | 2.56 |  |
| Case=DirtyRegion | ProGPU | 1.4 ms | 689 ns | 56.8 KB | 8.09 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DirtyRegion | ProGPU Readback | 23.1 ms | 68.6 us | 15.9 MB | 129.35 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DirtyRegion | SkiaSharp | 205 us | 487 ns | 2.8 KB | 1.15 |  |
| Case=DirtyRegion | SkiaSharp GPU | 303 us | 3.7 us | 2.8 KB | 1.69 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DirtyRegion | SkiaSharp GPU Readback | 6.8 ms | 16.1 us | 3.0 KB | 37.95 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Effects | SDM new | 4.5 ms | 5.8 us | 141.5 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM GPU | 4.5 ms | 14.1 us | 141.3 KB | 1.01 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; CPU |
| Case=Effects | GDI+ | 54.7 ms | 1.2 ms | 11.5 KB | 12.18 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | ProGPU | 95.8 ms | 1.8 ms | 15.3 MB | 21.33 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Effects | ProGPU Readback | 122 ms | 374 us | 31.1 MB | 27.25 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Effects | SkiaSharp | 9.4 ms | 26.9 us | 17.3 KB | 2.10 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SkiaSharp GPU | 2.3 ms | 21.0 us | 17.1 KB | 0.52 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Effects | SkiaSharp GPU Readback | 7.9 ms | 73.4 us | 17.2 KB | 1.76 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=OpacityLayers | SDM new | 7.9 ms | 19.9 us | 176.6 KB | 1.00 |  |
| Case=OpacityLayers | SDM GPU | 8.0 ms | 23.2 us | 176.6 KB | 1.01 | CPU |
| Case=OpacityLayers | GDI+ | 39.0 ms | 81.7 us | 11.4 KB | 4.91 |  |
| Case=OpacityLayers | ProGPU | 126 ms | 5.5 ms | 2.3 MB | 15.86 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=OpacityLayers | ProGPU Readback | 129 ms | 488 us | 18.2 MB | 16.20 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=OpacityLayers | SkiaSharp | 17.3 ms | 288 us | 6.2 KB | 2.18 |  |
| Case=OpacityLayers | SkiaSharp GPU | 3.2 ms | 27.6 us | 5.7 KB | 0.41 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=OpacityLayers | SkiaSharp GPU Readback | 9.4 ms | 337 us | 5.9 KB | 1.18 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-1080p | SDM new | 2.6 ms | 20.8 us | 122.1 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM GPU | 2.6 ms | 8.6 us | 122.1 KB | 0.98 | CPU |
| Case=WindowFrame-1080p | GDI+ | 9.6 ms | 5.2 us | 9.0 KB | 3.62 |  |
| Case=WindowFrame-1080p | ProGPU | 3.6 ms | 33.2 us | 254.0 KB | 1.36 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-1080p | ProGPU Readback | 27.1 ms | 148 us | 16.1 MB | 10.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-1080p | SkiaSharp | 5.5 ms | 48.3 us | 17.3 KB | 2.07 |  |
| Case=WindowFrame-1080p | SkiaSharp GPU | 1.9 ms | 5.5 us | 17.2 KB | 0.73 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-1080p | SkiaSharp GPU Readback | 7.4 ms | 126 us | 17.3 KB | 2.81 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-4K | SDM new | 8.5 ms | 18.6 us | 122.4 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM GPU | 8.5 ms | 23.6 us | 122.4 KB | 1.00 | CPU |
| Case=WindowFrame-4K | GDI+ | 28.9 ms | 114 us | 9.8 KB | 3.40 |  |
| Case=WindowFrame-4K | ProGPU | 6.0 ms | 4.4 us | 254.1 KB | 0.70 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-4K | ProGPU Readback | 62.9 ms | 118 us | 63.5 MB | 7.39 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-4K | SkiaSharp | 18.7 ms | 225 us | 17.6 KB | 2.20 |  |
| Case=WindowFrame-4K | SkiaSharp GPU | 1.7 ms | 3.3 us | 17.2 KB | 0.20 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-4K | SkiaSharp GPU Readback | 27.5 ms | 746 us | 18.1 KB | 3.24 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.25 | SDM new | 4.3 ms | 29.6 us | 126.5 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM GPU | 4.7 ms | 110 us | 126.5 KB | 1.10 | CPU |
| Case=WindowFrameZoom-1.25 | GDI+ | 14.5 ms | 48.6 us | 9.2 KB | 3.39 |  |
| Case=WindowFrameZoom-1.25 | ProGPU | 4.5 ms | 85.3 us | 254.1 KB | 1.07 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 36.7 ms | 117 us | 25.0 MB | 8.61 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 9.0 ms | 12.2 us | 17.4 KB | 2.12 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU | 1.8 ms | 101 us | 17.2 KB | 0.42 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU Readback | 11.4 ms | 808 us | 17.4 KB | 2.66 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.5 | SDM new | 6.0 ms | 10.3 us | 126.6 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM GPU | 6.0 ms | 11.0 us | 126.6 KB | 1.00 | CPU |
| Case=WindowFrameZoom-1.5 | GDI+ | 20.3 ms | 58.0 us | 9.4 KB | 3.37 |  |
| Case=WindowFrameZoom-1.5 | ProGPU | 5.5 ms | 36.7 us | 254.2 KB | 0.91 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 46.3 ms | 25.3 us | 35.9 MB | 7.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 12.5 ms | 17.2 us | 17.5 KB | 2.07 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU | 3.0 ms | 7.6 us | 17.2 KB | 0.50 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU Readback | 15.6 ms | 564 us | 17.5 KB | 2.59 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-2.0 | SDM new | 10.9 ms | 466 us | 69.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM GPU | 10.2 ms | 32.4 us | 69.1 KB | 0.93 | CPU |
| Case=WindowFrameZoom-2.0 | GDI+ | 33.8 ms | 177 us | 9.9 KB | 3.10 |  |
| Case=WindowFrameZoom-2.0 | ProGPU | 7.6 ms | 64.4 us | 254.3 KB | 0.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 65.9 ms | 583 us | 63.5 MB | 6.04 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 20.7 ms | 34.1 us | 17.7 KB | 1.90 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU | 2.5 ms | 30.8 us | 17.2 KB | 0.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU Readback | 25.9 ms | 1.5 ms | 18.1 KB | 2.38 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 115 us | 513 ns | 288 B | 1.00 |  |
| Case=Crop | SDM GPU | 118 us | 386 ns | 288 B | 1.02 | CPU |
| Case=Crop | GDI+ | 9.0 ms | 17.6 us | 0 B | 77.85 |  |
| Case=Crop | ProGPU | 15.2 ms | 8.1 us | 10.7 MB | 131.42 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Crop | ProGPU Readback | 16.7 ms | 61.3 us | 10.7 MB | 144.55 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Crop | SkiaSharp | 734 us | 1.4 us | 184 B | 6.36 |  |
| Case=Crop | SkiaSharp GPU | 1.1 ms | 60.5 us | 1.8 KB | 9.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Crop | SkiaSharp GPU Readback | 2.5 ms | 2.2 us | 1.8 KB | 21.99 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Crop | Magick | 4.3 ms | 7.1 us | 2.2 KB | 37.32 |  |
| Case=Crop | NetVips | 707 us | 1.6 us | 2.1 KB | 6.12 |  |
| Case=Resize | SDM new | 2.3 ms | 10.9 us | 1.6 MB | 1.00 |  |
| Case=Resize | SDM GPU | 2.2 ms | 7.6 us | 1.7 MB | 0.94 | CPU |
| Case=Resize | GDI+ | 16.4 ms | 11.6 us | 0 B | 7.03 |  |
| Case=Resize | ProGPU | 2.7 ms | 93.3 us | 689.1 KB | 1.16 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Resize | ProGPU Readback | 4.5 ms | 13.3 us | 2.0 MB | 1.94 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Resize | SkiaSharp | 4.9 ms | 40.1 us | 338 B | 2.10 |  |
| Case=Resize | SkiaSharp GPU | 1.1 ms | 9.2 us | 1.8 KB | 0.49 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Resize | SkiaSharp GPU Readback | 1.4 ms | 6.4 us | 1.8 KB | 0.59 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Resize | Magick | 55.0 ms | 180 us | 4.2 KB | 23.58 |  |
| Case=Resize | NetVips | 7.8 ms | 48.8 us | 2.5 KB | 3.35 |  |
| Case=Rotate | SDM new | 9.1 ms | 34.2 us | 460.2 KB | 1.00 |  |
| Case=Rotate | SDM GPU | 9.1 ms | 33.2 us | 460.2 KB | 1.00 | CPU |
| Case=Rotate | GDI+ | 42.7 ms | 128 us | 0 B | 4.67 |  |
| Case=Rotate | ProGPU | 18.9 ms | 596 us | 22.2 MB | 2.07 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate | ProGPU Readback | 55.6 ms | 80.0 us | 66.7 MB | 6.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate | SkiaSharp | 33.6 ms | 7.7 us | 0 B | 3.68 |  |
| Case=Rotate | SkiaSharp GPU | 1.3 ms | 20.9 us | 1.8 KB | 0.14 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate | SkiaSharp GPU Readback | 19.1 ms | 675 us | 2.2 KB | 2.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate | Magick | 1.61 s | 250 us | 0 B | 176.19 |  |
| Case=Rotate | NetVips | 59.4 ms | 346 us | 3.3 KB | 6.50 |  |
| Case=Skew | SDM new | 7.2 ms | 11.2 us | 459.0 KB | 1.00 |  |
| Case=Skew | SDM GPU | 7.2 ms | 12.4 us | 457.9 KB | 1.00 | CPU |
| Case=Skew | GDI+ | 40.5 ms | 1.1 ms | 0 B | 5.61 |  |
| Case=Skew | ProGPU | 15.3 ms | 294 us | 16.8 MB | 2.12 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Skew | ProGPU Readback | 45.1 ms | 333 us | 50.3 MB | 6.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Skew | SkiaSharp | 29.8 ms | 313 us | 0 B | 4.12 |  |
| Case=Skew | SkiaSharp GPU | 1.2 ms | 45.0 us | 1.8 KB | 0.17 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Skew | SkiaSharp GPU Readback | 14.9 ms | 653 us | 2.1 KB | 2.06 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Skew | Magick | 726 ms | 371 us | 0 B | 100.47 |  |
| Case=Skew | NetVips | 52.9 ms | 437 us | 3.3 KB | 7.32 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 3.5 ms | 38.4 us | 10.1 KB | 1.00 |  |
| Case=Blur-1080p | SDM GPU | 3.6 ms | 75.6 us | 10.1 KB | 1.04 | CPU |
| Case=Blur-1080p | SkiaSharp | 29.7 ms | 77.7 us | 0 B | 8.54 |  |
| Case=Blur-1080p | SkiaSharp GPU | 1.6 ms | 71.6 us | 296 B | 0.46 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-1080p | SkiaSharp GPU Readback | 7.1 ms | 137 us | 517 B | 2.03 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-4K | SDM new | 14.0 ms | 49.3 us | 10.6 KB | 1.00 |  |
| Case=Blur-4K | SDM GPU | 13.9 ms | 14.8 us | 10.6 KB | 0.99 | CPU |
| Case=Blur-4K | SkiaSharp | 148 ms | 1.5 ms | 0 B | 10.58 |  |
| Case=Blur-4K | SkiaSharp GPU | 3.4 ms | 11.7 us | 429 B | 0.25 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-4K | SkiaSharp GPU Readback | 25.1 ms | 870 us | 0 B | 1.80 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-1080p | SDM new | 5.6 ms | 6.0 us | 1.8 MB | 1.00 |  |
| Case=Enlarge-1080p | SDM GPU | 5.6 ms | 18.8 us | 1.8 MB | 1.00 | CPU |
| Case=Enlarge-1080p | GDI+ | 17.4 ms | 21.6 us | 0 B | 3.13 |  |
| Case=Enlarge-1080p | ProGPU | 5.9 ms | 9.9 us | 984 B | 1.06 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-1080p | ProGPU Readback | 28.8 ms | 1.5 ms | 15.8 MB | 5.18 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-1080p | SkiaSharp | 52.9 ms | 93.8 us | 0 B | 9.53 |  |
| Case=Enlarge-1080p | SkiaSharp GPU | 2.0 ms | 11.9 us | 165 B | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-1080p | SkiaSharp GPU Readback | 7.2 ms | 78.4 us | 0 B | 1.30 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-4K | SDM new | 24.8 ms | 41.9 us | 3.5 MB | 1.00 |  |
| Case=Enlarge-4K | SDM GPU | 24.8 ms | 72.3 us | 3.5 MB | 1.00 | CPU |
| Case=Enlarge-4K | GDI+ | 69.2 ms | 9.4 us | 0 B | 2.79 |  |
| Case=Enlarge-4K | ProGPU | 21.0 ms | 22.5 us | 1.6 KB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-4K | ProGPU Readback | 75.5 ms | 346 us | 63.3 MB | 3.05 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-4K | SkiaSharp | 212 ms | 234 us | 0 B | 8.57 |  |
| Case=Enlarge-4K | SkiaSharp GPU | 5.7 ms | 8.8 us | 0 B | 0.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-4K | SkiaSharp GPU Readback | 23.7 ms | 14.0 us | 0 B | 0.96 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-1080p | SDM new | 7.0 ms | 4.4 us | 402.3 KB | 1.00 |  |
| Case=Rotate-1080p | SDM GPU | 7.0 ms | 9.2 us | 402.4 KB | 1.00 | CPU |
| Case=Rotate-1080p | GDI+ | 95.3 ms | 47.7 us | 0 B | 13.61 |  |
| Case=Rotate-1080p | ProGPU | 5.8 ms | 8.0 us | 1.1 KB | 0.83 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-1080p | ProGPU Readback | 29.8 ms | 1.5 ms | 15.8 MB | 4.26 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-1080p | SkiaSharp | 54.2 ms | 450 us | 0 B | 7.75 |  |
| Case=Rotate-1080p | SkiaSharp GPU | 1.9 ms | 4.2 us | 176 B | 0.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-1080p | SkiaSharp GPU Readback | 7.0 ms | 84.0 us | 0 B | 1.00 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-4K | SDM new | 28.5 ms | 4.5 us | 677.6 KB | 1.00 |  |
| Case=Rotate-4K | SDM GPU | 28.5 ms | 23.7 us | 677.6 KB | 1.00 | CPU |
| Case=Rotate-4K | GDI+ | 381 ms | 2.9 ms | 0 B | 13.39 |  |
| Case=Rotate-4K | ProGPU | 20.7 ms | 4.4 us | 1.7 KB | 0.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-4K | ProGPU Readback | 89.4 ms | 865 us | 63.3 MB | 3.14 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-4K | SkiaSharp | 217 ms | 240 us | 0 B | 7.64 |  |
| Case=Rotate-4K | SkiaSharp GPU | 5.7 ms | 34.4 us | 0 B | 0.20 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-4K | SkiaSharp GPU Readback | 24.0 ms | 409 us | 0 B | 0.84 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-1080p | SDM new | 6.9 ms | 9.4 us | 12.8 KB | 1.00 |  |
| Case=Shadow-1080p | SDM GPU | 6.9 ms | 10.2 us | 12.9 KB | 1.00 | CPU |
| Case=Shadow-1080p | SkiaSharp | 25.7 ms | 43.7 us | 0 B | 3.72 |  |
| Case=Shadow-1080p | SkiaSharp GPU | 1.6 ms | 32.1 us | 164 B | 0.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-1080p | SkiaSharp GPU Readback | 6.8 ms | 23.0 us | 0 B | 0.98 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-4K | SDM new | 28.6 ms | 82.0 us | 14.1 KB | 1.00 |  |
| Case=Shadow-4K | SDM GPU | 28.7 ms | 42.9 us | 14.1 KB | 1.00 | CPU |
| Case=Shadow-4K | SkiaSharp | 126 ms | 155 us | 0 B | 4.41 |  |
| Case=Shadow-4K | SkiaSharp GPU | 3.3 ms | 9.3 us | 0 B | 0.12 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-4K | SkiaSharp GPU Readback | 23.2 ms | 54.8 us | 0 B | 0.81 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 2.6 ms | 20.0 us | 315.1 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SDM GPU | 2.7 ms | 21.0 us | 315.1 KB | 1.03 | CPU |
| Workers=1, Workload=DataGrid | GDI+ | 11.2 ms | 6.8 us | 51.9 KB | 4.29 |  |
| Workers=1, Workload=DataGrid | ProGPU | 20.9 ms | 311 us | 3.5 MB | 8.00 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DataGrid | ProGPU Readback | 31.0 ms | 391 us | 19.3 MB | 11.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DataGrid | SkiaSharp | 3.7 ms | 14.5 us | 81.3 KB | 1.43 |  |
| Workers=1, Workload=DataGrid | SkiaSharp GPU | 3.4 ms | 19.9 us | 81.3 KB | 1.32 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DataGrid | SkiaSharp GPU Readback | 11.3 ms | 429 us | 81.5 KB | 4.30 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DrawScene | SDM new | 3.2 ms | 5.8 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM GPU | 3.2 ms | 5.6 us | 0 B | 1.00 | CPU |
| Workers=1, Workload=DrawScene | GDI+ | 8.1 ms | 4.5 us | 0 B | 2.55 |  |
| Workers=1, Workload=DrawScene | ProGPU | 2.4 ms | 4.0 us | 236.3 KB | 0.74 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DrawScene | ProGPU Readback | 7.7 ms | 104 us | 3.9 MB | 2.42 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DrawScene | SkiaSharp | 7.6 ms | 4.4 us | 8.5 KB | 2.38 |  |
| Workers=1, Workload=DrawScene | SkiaSharp GPU | 4.1 ms | 10.9 us | 8.4 KB | 1.30 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DrawScene | SkiaSharp GPU Readback | 5.1 ms | 56.4 us | 8.4 KB | 1.59 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=Effects | SDM new | 4.6 ms | 16.9 us | 141.4 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM GPU | 4.6 ms | 12.9 us | 141.6 KB | 0.99 | CPU |
| Workers=1, Workload=Effects | GDI+ | 59.6 ms | 2.3 ms | 11.5 KB | 12.99 |  |
| Workers=1, Workload=Effects | ProGPU | 104 ms | 533 us | 15.3 MB | 22.77 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=Effects | ProGPU Readback | 120 ms | 278 us | 31.1 MB | 26.20 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=Effects | SkiaSharp | 9.7 ms | 23.8 us | 17.3 KB | 2.12 |  |
| Workers=1, Workload=Effects | SkiaSharp GPU | 3.1 ms | 28.9 us | 17.1 KB | 0.68 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=Effects | SkiaSharp GPU Readback | 8.9 ms | 179 us | 17.3 KB | 1.95 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=LoadResizeSave | SDM new | 30.4 ms | 54.9 us | 436.6 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 29.5 ms | 7.8 us | 436.6 KB | 0.97 | CPU |
| Workers=1, Workload=LoadResizeSave | GDI+ | 71.4 ms | 119 us | 0 B | 2.34 |  |
| Workers=1, Workload=LoadResizeSave | ProGPU | 158 ms | 495 us | 57.4 MB | 5.21 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 161 ms | 203 us | 57.4 MB | 5.30 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 64.5 ms | 64.5 us | 4.8 KB | 2.12 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 8.2 ms | 43.9 us | 176.6 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM GPU | 8.2 ms | 14.7 us | 176.6 KB | 1.00 | CPU |
| Workers=1, Workload=OpacityLayers | GDI+ | 39.4 ms | 59.8 us | 11.4 KB | 4.82 |  |
| Workers=1, Workload=OpacityLayers | ProGPU | 131 ms | 385 us | 2.3 MB | 15.98 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 141 ms | 4.1 ms | 18.2 MB | 17.27 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 16.4 ms | 107 us | 6.2 KB | 2.00 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU | 3.3 ms | 5.8 us | 5.8 KB | 0.40 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU Readback | 9.8 ms | 208 us | 5.9 KB | 1.20 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame | SDM new | 2.9 ms | 32.5 us | 122.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM GPU | 2.8 ms | 10.0 us | 122.1 KB | 0.98 | CPU |
| Workers=1, Workload=WindowFrame | GDI+ | 9.8 ms | 17.3 us | 9.0 KB | 3.40 |  |
| Workers=1, Workload=WindowFrame | ProGPU | 4.0 ms | 118 us | 254.0 KB | 1.38 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 28.4 ms | 155 us | 16.1 MB | 9.84 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame | SkiaSharp | 5.7 ms | 12.8 us | 17.3 KB | 1.98 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU | 2.7 ms | 58.9 us | 17.2 KB | 0.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU Readback | 8.5 ms | 251 us | 17.4 KB | 2.94 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.8 ms | 22.2 us | 122.4 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM GPU | 8.9 ms | 47.2 us | 122.4 KB | 1.00 | CPU |
| Workers=1, Workload=WindowFrame4K | GDI+ | 28.9 ms | 41.8 us | 9.8 KB | 3.27 |  |
| Workers=1, Workload=WindowFrame4K | ProGPU | 6.1 ms | 6.6 us | 254.1 KB | 0.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 72.4 ms | 102 us | 63.5 MB | 8.19 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 19.4 ms | 63.3 us | 17.7 KB | 2.19 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU | 3.1 ms | 30.8 us | 17.2 KB | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU Readback | 26.3 ms | 1.4 ms | 18.1 KB | 2.97 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 10.8 ms | 59.6 us | 69.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM GPU | 10.4 ms | 4.1 us | 69.1 KB | 0.97 | CPU |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 34.3 ms | 180 us | 9.9 KB | 3.18 |  |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 8.1 ms | 307 us | 254.3 KB | 0.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 65.0 ms | 113 us | 63.5 MB | 6.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 22.1 ms | 85.4 us | 17.8 KB | 2.05 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU | 2.7 ms | 27.3 us | 17.2 KB | 0.25 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 27.0 ms | 850 us | 18.1 KB | 2.51 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=DataGrid | SDM new | 29.2 ms | 48.7 us | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM GPU | 29.2 ms | 33.1 us | 4.9 MB | 1.00 | CPU |
| Workers=16, Workload=DataGrid | GDI+ | 240 ms | 459 us | 834.5 KB | 8.22 |  |
| Workers=16, Workload=DataGrid | ProGPU | 93.8 ms | 3.5 ms | 55.4 MB | 3.21 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=DataGrid | ProGPU Readback | 117 ms | 7.8 ms | 308.5 MB | 4.01 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=DataGrid | SkiaSharp | 216 ms | 289 us | 1.3 MB | 7.40 |  |
| Workers=16, Workload=DataGrid | SkiaSharp GPU | 272 ms | 1.1 ms | 1.3 MB | 9.30 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=DataGrid | SkiaSharp GPU Readback | 302 ms | 4.0 ms | 1.3 MB | 10.36 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=Effects | SDM new | 40.0 ms | 160 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM GPU | 39.4 ms | 128 us | 2.0 MB | 0.99 | CPU |
| Workers=16, Workload=Effects | GDI+ | 261 ms | 1.7 ms | 152.7 KB | 6.54 |  |
| Workers=16, Workload=Effects | ProGPU | 473 ms | 10.6 ms | 244.1 MB | 11.84 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=Effects | ProGPU Readback | 434 ms | 7.9 ms | 497.2 MB | 10.86 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=Effects | SkiaSharp | 91.0 ms | 398 us | 275.6 KB | 2.28 |  |
| Workers=16, Workload=Effects | SkiaSharp GPU | 84.4 ms | 204 us | 275.3 KB | 2.11 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=Effects | SkiaSharp GPU Readback | 110 ms | 3.7 ms | 278.0 KB | 2.75 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=OpacityLayers | SDM new | 60.6 ms | 221 us | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM GPU | 60.4 ms | 207 us | 2.8 MB | 1.00 | CPU |
| Workers=16, Workload=OpacityLayers | GDI+ | 561 ms | 2.1 ms | 168.0 KB | 9.25 |  |
| Workers=16, Workload=OpacityLayers | ProGPU | 1.87 s | 23.8 ms | 37.2 MB | 30.78 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 2.03 s | 24.2 ms | 290.4 MB | 33.48 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 69.6 ms | 474 us | 92.3 KB | 1.15 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU | 45.0 ms | 1.4 ms | 91.9 KB | 0.74 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU Readback | 101 ms | 806 us | 93.9 KB | 1.66 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame | SDM new | 32.1 ms | 8.7 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM GPU | 32.1 ms | 35.2 us | 1.9 MB | 1.00 | CPU |
| Workers=16, Workload=WindowFrame | GDI+ | 189 ms | 430 us | 143.3 KB | 5.87 |  |
| Workers=16, Workload=WindowFrame | ProGPU | 44.6 ms | 925 us | 4.0 MB | 1.39 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 101 ms | 3.6 ms | 257.1 MB | 3.16 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame | SkiaSharp | 72.3 ms | 432 us | 276.0 KB | 2.25 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU | 77.7 ms | 212 us | 275.7 KB | 2.42 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU Readback | 105 ms | 1.8 ms | 277.6 KB | 3.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame4K | SDM new | 111 ms | 36.6 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM GPU | 111 ms | 107 us | 1.9 MB | 1.00 | CPU |
| Workers=16, Workload=WindowFrame4K | GDI+ | 515 ms | 7.4 ms | 143.3 KB | 4.65 |  |
| Workers=16, Workload=WindowFrame4K | ProGPU | 84.3 ms | 1.5 ms | 4.0 MB | 0.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 288 ms | 2.3 ms | 1016.5 MB | 2.60 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 140 ms | 600 us | 278.3 KB | 1.27 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU | 95.5 ms | 300 us | 277.6 KB | 0.86 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU Readback | 251 ms | 5.1 ms | 277.6 KB | 2.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 127 ms | 203 us | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM GPU | 126 ms | 88.6 us | 1.1 MB | 0.99 | CPU |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 593 ms | 1.5 ms | 144.5 KB | 4.67 |  |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 107 ms | 2.7 ms | 4.0 MB | 0.84 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 311 ms | 2.1 ms | 1016.5 MB | 2.45 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 154 ms | 2.2 ms | 278.3 KB | 1.21 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU | 109 ms | 409 us | 277.6 KB | 0.86 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 275 ms | 943 us | 277.6 KB | 2.16 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DataGrid | SDM new | 3.8 ms | 5.1 us | 630.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM GPU | 3.9 ms | 52.4 us | 630.2 KB | 1.01 | CPU |
| Workers=2, Workload=DataGrid | GDI+ | 29.0 ms | 192 us | 104.9 KB | 7.53 |  |
| Workers=2, Workload=DataGrid | ProGPU | 14.3 ms | 1.3 ms | 6.9 MB | 3.71 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DataGrid | ProGPU Readback | 43.1 ms | 980 us | 38.6 MB | 11.19 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DataGrid | SkiaSharp | 6.7 ms | 39.7 us | 162.7 KB | 1.74 |  |
| Workers=2, Workload=DataGrid | SkiaSharp GPU | 12.0 ms | 214 us | 162.8 KB | 3.11 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DataGrid | SkiaSharp GPU Readback | 26.3 ms | 328 us | 163.5 KB | 6.84 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DrawScene | SDM new | 3.2 ms | 14.1 us | 0 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM GPU | 3.3 ms | 4.7 us | 0 B | 1.02 | CPU |
| Workers=2, Workload=DrawScene | GDI+ | 18.4 ms | 31.6 us | 0 B | 5.74 |  |
| Workers=2, Workload=DrawScene | ProGPU | 4.2 ms | 56.7 us | 472.6 KB | 1.31 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DrawScene | ProGPU Readback | 10.8 ms | 372 us | 7.8 MB | 3.37 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DrawScene | SkiaSharp | 7.7 ms | 10.6 us | 16.8 KB | 2.41 |  |
| Workers=2, Workload=DrawScene | SkiaSharp GPU | 4.7 ms | 26.9 us | 16.7 KB | 1.47 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DrawScene | SkiaSharp GPU Readback | 6.3 ms | 44.9 us | 16.7 KB | 1.97 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=Effects | SDM new | 6.9 ms | 9.4 us | 276.7 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM GPU | 6.9 ms | 8.5 us | 276.3 KB | 1.00 | CPU |
| Workers=2, Workload=Effects | GDI+ | 67.7 ms | 68.5 us | 20.8 KB | 9.80 |  |
| Workers=2, Workload=Effects | ProGPU | 120 ms | 740 us | 30.5 MB | 17.35 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=Effects | ProGPU Readback | 151 ms | 568 us | 62.2 MB | 21.84 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=Effects | SkiaSharp | 11.3 ms | 36.2 us | 34.5 KB | 1.63 |  |
| Workers=2, Workload=Effects | SkiaSharp GPU | 4.8 ms | 157 us | 34.1 KB | 0.70 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=Effects | SkiaSharp GPU Readback | 12.5 ms | 305 us | 34.4 KB | 1.81 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=LoadResizeSave | SDM new | 30.9 ms | 303 us | 871.7 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM GPU | 30.5 ms | 119 us | 871.7 KB | 0.99 | CPU |
| Workers=2, Workload=LoadResizeSave | GDI+ | 112 ms | 282 us | 0 B | 3.64 |  |
| Workers=2, Workload=LoadResizeSave | ProGPU | 185 ms | 2.1 ms | 114.8 MB | 5.98 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 182 ms | 2.4 ms | 114.8 MB | 5.91 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 66.1 ms | 149 us | 7.2 KB | 2.14 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 10.0 ms | 30.9 us | 352.6 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM GPU | 10.0 ms | 9.8 us | 352.6 KB | 1.00 | CPU |
| Workers=2, Workload=OpacityLayers | GDI+ | 72.8 ms | 207 us | 22.7 KB | 7.26 |  |
| Workers=2, Workload=OpacityLayers | ProGPU | 228 ms | 4.4 ms | 4.6 MB | 22.77 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 190 ms | 9.7 ms | 36.3 MB | 18.96 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 17.8 ms | 62.8 us | 11.8 KB | 1.78 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU | 5.2 ms | 104 us | 11.5 KB | 0.52 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU Readback | 12.7 ms | 150 us | 11.7 KB | 1.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame | SDM new | 3.9 ms | 14.0 us | 244.1 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM GPU | 3.9 ms | 14.9 us | 244.1 KB | 1.00 | CPU |
| Workers=2, Workload=WindowFrame | GDI+ | 22.9 ms | 19.7 us | 18.1 KB | 5.86 |  |
| Workers=2, Workload=WindowFrame | ProGPU | 6.1 ms | 45.8 us | 507.9 KB | 1.57 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 31.6 ms | 753 us | 32.1 MB | 8.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame | SkiaSharp | 6.6 ms | 12.0 us | 34.4 KB | 1.68 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU | 4.0 ms | 33.9 us | 34.3 KB | 1.02 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU Readback | 12.0 ms | 623 us | 34.5 KB | 3.06 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame4K | SDM new | 13.3 ms | 21.6 us | 244.6 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM GPU | 13.3 ms | 28.3 us | 244.6 KB | 1.00 | CPU |
| Workers=2, Workload=WindowFrame4K | GDI+ | 62.3 ms | 36.6 us | 19.6 KB | 4.70 |  |
| Workers=2, Workload=WindowFrame4K | ProGPU | 11.1 ms | 44.2 us | 508.3 KB | 0.84 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 79.8 ms | 632 us | 127.1 MB | 6.01 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 23.2 ms | 145 us | 35.0 KB | 1.75 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU | 4.6 ms | 39.2 us | 34.3 KB | 0.34 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU Readback | 31.9 ms | 68.8 us | 35.2 KB | 2.40 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 15.5 ms | 7.5 us | 138.0 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM GPU | 15.4 ms | 33.6 us | 138.0 KB | 0.99 | CPU |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 72.4 ms | 139 us | 19.8 KB | 4.66 |  |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 14.0 ms | 44.7 us | 508.7 KB | 0.90 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 84.2 ms | 688 us | 127.1 MB | 5.42 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 26.6 ms | 173 us | 35.0 KB | 1.71 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU | 4.3 ms | 40.9 us | 34.4 KB | 0.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 33.4 ms | 77.9 us | 35.2 KB | 2.15 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DataGrid | SDM new | 6.5 ms | 11.9 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM GPU | 6.5 ms | 12.4 us | 1.2 MB | 1.00 | CPU |
| Workers=4, Workload=DataGrid | GDI+ | 59.7 ms | 466 us | 209.8 KB | 9.11 |  |
| Workers=4, Workload=DataGrid | ProGPU | 25.8 ms | 2.5 ms | 13.8 MB | 3.93 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DataGrid | ProGPU Readback | 51.0 ms | 356 us | 77.1 MB | 7.79 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DataGrid | SkiaSharp | 51.1 ms | 346 us | 326.1 KB | 7.80 |  |
| Workers=4, Workload=DataGrid | SkiaSharp GPU | 60.7 ms | 212 us | 326.9 KB | 9.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DataGrid | SkiaSharp GPU Readback | 72.7 ms | 2.1 ms | 326.9 KB | 11.10 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DrawScene | SDM new | 3.3 ms | 4.5 us | 0 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM GPU | 3.4 ms | 4.7 us | 0 B | 1.02 | CPU |
| Workers=4, Workload=DrawScene | GDI+ | 38.2 ms | 58.1 us | 0 B | 11.50 |  |
| Workers=4, Workload=DrawScene | ProGPU | 7.8 ms | 48.8 us | 945.3 KB | 2.34 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DrawScene | ProGPU Readback | 13.9 ms | 427 us | 15.6 MB | 4.20 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DrawScene | SkiaSharp | 8.2 ms | 22.7 us | 33.4 KB | 2.47 |  |
| Workers=4, Workload=DrawScene | SkiaSharp GPU | 4.4 ms | 22.7 us | 33.3 KB | 1.34 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DrawScene | SkiaSharp GPU Readback | 7.1 ms | 99.2 us | 33.4 KB | 2.14 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=Effects | SDM new | 11.0 ms | 22.4 us | 542.0 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM GPU | 11.1 ms | 27.0 us | 542.2 KB | 1.01 | CPU |
| Workers=4, Workload=Effects | GDI+ | 86.8 ms | 306 us | 39.3 KB | 7.92 |  |
| Workers=4, Workload=Effects | ProGPU | 151 ms | 3.9 ms | 61.0 MB | 13.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=Effects | ProGPU Readback | 190 ms | 5.8 ms | 124.3 MB | 17.37 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=Effects | SkiaSharp | 21.7 ms | 243 us | 69.0 KB | 1.98 |  |
| Workers=4, Workload=Effects | SkiaSharp GPU | 24.0 ms | 104 us | 68.8 KB | 2.19 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=Effects | SkiaSharp GPU Readback | 35.1 ms | 668 us | 69.2 KB | 3.21 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=LoadResizeSave | SDM new | 32.5 ms | 98.2 us | 1.7 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM GPU | 32.1 ms | 54.9 us | 1.7 MB | 0.99 | CPU |
| Workers=4, Workload=LoadResizeSave | GDI+ | 195 ms | 532 us | 0 B | 6.00 |  |
| Workers=4, Workload=LoadResizeSave | ProGPU | 224 ms | 1.9 ms | 229.6 MB | 6.90 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 228 ms | 2.6 ms | 229.6 MB | 7.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 69.4 ms | 63.5 us | 12.1 KB | 2.14 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 14.6 ms | 13.8 us | 704.9 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM GPU | 14.6 ms | 56.2 us | 704.9 KB | 1.00 | CPU |
| Workers=4, Workload=OpacityLayers | GDI+ | 140 ms | 896 us | 45.4 KB | 9.61 |  |
| Workers=4, Workload=OpacityLayers | ProGPU | 464 ms | 8.2 ms | 9.3 MB | 31.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 494 ms | 17.2 ms | 72.6 MB | 33.95 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 22.0 ms | 62.3 us | 23.1 KB | 1.51 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU | 10.9 ms | 106 us | 22.9 KB | 0.75 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU Readback | 24.1 ms | 406 us | 23.5 KB | 1.65 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame | SDM new | 7.3 ms | 6.5 us | 488.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM GPU | 7.4 ms | 26.6 us | 488.2 KB | 1.01 | CPU |
| Workers=4, Workload=WindowFrame | GDI+ | 46.8 ms | 157 us | 35.8 KB | 6.38 |  |
| Workers=4, Workload=WindowFrame | ProGPU | 11.2 ms | 128 us | 1015.9 KB | 1.52 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 35.1 ms | 353 us | 64.3 MB | 4.79 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame | SkiaSharp | 16.4 ms | 139 us | 68.9 KB | 2.24 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU | 19.9 ms | 50.0 us | 68.9 KB | 2.71 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU Readback | 31.3 ms | 924 us | 69.4 KB | 4.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame4K | SDM new | 27.4 ms | 238 us | 489.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM GPU | 26.2 ms | 60.1 us | 489.1 KB | 0.96 | CPU |
| Workers=4, Workload=WindowFrame4K | GDI+ | 125 ms | 181 us | 39.2 KB | 4.56 |  |
| Workers=4, Workload=WindowFrame4K | ProGPU | 21.8 ms | 100 us | 1.0 MB | 0.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 110 ms | 840 us | 254.1 MB | 4.00 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 38.1 ms | 135 us | 69.6 KB | 1.39 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU | 26.7 ms | 57.8 us | 69.1 KB | 0.98 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU Readback | 63.3 ms | 199 us | 70.4 KB | 2.31 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 29.9 ms | 28.3 us | 276.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM GPU | 30.4 ms | 70.7 us | 276.1 KB | 1.02 | CPU |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 148 ms | 353 us | 39.5 KB | 4.93 |  |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 26.8 ms | 87.0 us | 1017.5 KB | 0.90 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 118 ms | 354 us | 254.1 MB | 3.94 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 39.8 ms | 258 us | 69.6 KB | 1.33 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU | 27.9 ms | 160 us | 69.4 KB | 0.93 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 66.6 ms | 175 us | 70.4 KB | 2.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=DataGrid | SDM new | 14.1 ms | 43.1 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM GPU | 14.3 ms | 11.5 us | 2.5 MB | 1.01 | CPU |
| Workers=8, Workload=DataGrid | GDI+ | 117 ms | 1.1 ms | 419.5 KB | 8.30 |  |
| Workers=8, Workload=DataGrid | ProGPU | 45.1 ms | 5.7 ms | 27.7 MB | 3.19 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=DataGrid | ProGPU Readback | 70.5 ms | 8.5 ms | 154.2 MB | 4.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=DataGrid | SkiaSharp | 106 ms | 2.5 ms | 654.5 KB | 7.47 |  |
| Workers=8, Workload=DataGrid | SkiaSharp GPU | 139 ms | 1.3 ms | 653.9 KB | 9.82 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=DataGrid | SkiaSharp GPU Readback | 146 ms | 2.2 ms | 653.9 KB | 10.34 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=Effects | SDM new | 19.8 ms | 39.6 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | SDM GPU | 20.1 ms | 37.2 us | 1.0 MB | 1.01 | CPU |
| Workers=8, Workload=Effects | GDI+ | 151 ms | 1.2 ms | 78.6 KB | 7.60 |  |
| Workers=8, Workload=Effects | ProGPU | 248 ms | 9.2 ms | 122.0 MB | 12.51 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=Effects | ProGPU Readback | 285 ms | 10.8 ms | 248.6 MB | 14.38 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=Effects | SkiaSharp | 41.9 ms | 282 us | 137.6 KB | 2.11 |  |
| Workers=8, Workload=Effects | SkiaSharp GPU | 45.7 ms | 20.4 us | 137.4 KB | 2.31 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=Effects | SkiaSharp GPU Readback | 58.6 ms | 2.8 ms | 138.6 KB | 2.96 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=OpacityLayers | SDM new | 28.6 ms | 132 us | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM GPU | 29.1 ms | 172 us | 1.4 MB | 1.01 | CPU |
| Workers=8, Workload=OpacityLayers | GDI+ | 279 ms | 675 us | 86.3 KB | 9.75 |  |
| Workers=8, Workload=OpacityLayers | ProGPU | 899 ms | 37.7 ms | 18.6 MB | 31.38 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 950 ms | 16.6 ms | 145.2 MB | 33.16 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 36.5 ms | 104 us | 46.1 KB | 1.27 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU | 24.3 ms | 417 us | 46.0 KB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU Readback | 42.9 ms | 199 us | 46.0 KB | 1.50 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame | SDM new | 15.3 ms | 35.1 us | 976.7 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM GPU | 15.2 ms | 12.3 us | 976.7 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrame | GDI+ | 94.3 ms | 181 us | 71.6 KB | 6.18 |  |
| Workers=8, Workload=WindowFrame | ProGPU | 25.9 ms | 1.8 ms | 2.0 MB | 1.70 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 57.3 ms | 944 us | 128.6 MB | 3.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame | SkiaSharp | 34.0 ms | 462 us | 138.0 KB | 2.23 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU | 42.0 ms | 119 us | 137.8 KB | 2.75 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU Readback | 59.5 ms | 185 us | 137.8 KB | 3.90 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame4K | SDM new | 54.2 ms | 67.7 us | 977.6 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM GPU | 53.8 ms | 72.5 us | 977.6 KB | 0.99 | CPU |
| Workers=8, Workload=WindowFrame4K | GDI+ | 252 ms | 1.2 ms | 73.9 KB | 4.66 |  |
| Workers=8, Workload=WindowFrame4K | ProGPU | 42.9 ms | 1.0 ms | 2.0 MB | 0.79 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 173 ms | 5.0 ms | 508.3 MB | 3.20 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 66.8 ms | 1.0 ms | 139.1 KB | 1.23 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU | 51.7 ms | 206 us | 137.8 KB | 0.95 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU Readback | 123 ms | 1.2 ms | 140.8 KB | 2.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 62.0 ms | 83.6 us | 552.2 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM GPU | 61.0 ms | 138 us | 552.2 KB | 0.98 | CPU |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 298 ms | 2.2 ms | 74.5 KB | 4.81 |  |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 53.2 ms | 327 us | 2.0 MB | 0.86 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 180 ms | 6.1 ms | 508.3 MB | 2.90 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 79.2 ms | 6.4 ms | 139.1 KB | 1.28 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU | 57.4 ms | 284 us | 137.8 KB | 0.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 127 ms | 344 us | 140.8 KB | 2.05 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 382 | 520 | 611 | 1.36x | 1.60x | 315.1 KB | 315.2 KB | 1.00x |  |
| DataGrid | SDM GPU | 373 | 514 | 611 | 1.38x | 1.64x | 315.1 KB | 315.2 KB | 1.00x | CPU |
| DataGrid | GDI+ | 89.1 | 69.0 | 67.0 | 0.77x | 0.75x | 51.9 KB | 52.4 KB | 0.11x |  |
| DataGrid | ProGPU | 47.8 | 140 | 155 | 2.93x | 3.25x | 3.5 MB | 3.5 MB | 0.25x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DataGrid | ProGPU Readback | 32.3 | 46.5 | 78.4 | 1.44x | 2.43x | 19.3 MB | 19.3 MB | 0.13x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DataGrid | SkiaSharp | 268 | 299 | 78.3 | 1.12x | 0.29x | 81.3 KB | 81.5 KB | 0.13x |  |
| DataGrid | SkiaSharp GPU | 290 | 167 | 65.9 | 0.58x | 0.23x | 81.3 KB | 81.7 KB | 0.11x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DataGrid | SkiaSharp GPU Readback | 88.9 | 75.9 | 55.0 | 0.85x | 0.62x | 81.5 KB | 81.7 KB | 0.09x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DrawScene | SDM new | 314 | 622 | 1204 | 1.98x | 3.83x | 0 B | 0 B | 1.00x |  |
| DrawScene | SDM GPU | 315 | 609 | 1175 | 1.93x | 3.73x | 0 B | 0 B | 0.98x | CPU |
| DrawScene | GDI+ | 123 | 108 | 105 | 0.88x | 0.85x | 0 B | 0 B | 0.09x |  |
| DrawScene | ProGPU | 422 | 476 | 514 | 1.13x | 1.22x | 236.3 KB | 236.3 KB | 0.43x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DrawScene | ProGPU Readback | 130 | 185 | 287 | 1.42x | 2.21x | 3.9 MB | 3.9 MB | 0.24x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DrawScene | SkiaSharp | 132 | 258 | 487 | 1.95x | 3.68x | 8.5 KB | 8.3 KB | 0.40x |  |
| DrawScene | SkiaSharp GPU | 241 | 423 | 901 | 1.75x | 3.74x | 8.4 KB | 8.3 KB | 0.75x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DrawScene | SkiaSharp GPU Readback | 198 | 316 | 562 | 1.60x | 2.84x | 8.4 KB | 8.3 KB | 0.47x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Effects | SDM new | 218 | 290 | 365 | 1.33x | 1.67x | 141.4 KB | 135.5 KB | 1.00x |  |
| Effects | SDM GPU | 219 | 288 | 360 | 1.31x | 1.64x | 141.6 KB | 135.5 KB | 0.99x | CPU |
| Effects | GDI+ | 16.8 | 29.6 | 46.1 | 1.76x | 2.75x | 11.5 KB | 9.8 KB | 0.13x |  |
| Effects | ProGPU | 9.6 | 16.7 | 26.5 | 1.74x | 2.77x | 15.3 MB | 15.3 MB | 0.07x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Effects | ProGPU Readback | 8.3 | 13.3 | 21.0 | 1.59x | 2.53x | 31.1 MB | 31.1 MB | 0.06x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Effects | SkiaSharp | 103 | 177 | 184 | 1.73x | 1.79x | 17.3 KB | 17.2 KB | 0.50x |  |
| Effects | SkiaSharp GPU | 320 | 413 | 166 | 1.29x | 0.52x | 17.1 KB | 17.2 KB | 0.46x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Effects | SkiaSharp GPU Readback | 112 | 160 | 114 | 1.43x | 1.02x | 17.3 KB | 17.3 KB | 0.31x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| LoadResizeSave | SDM new | 32.9 | 64.8 | 123 | 1.97x | 3.75x | 436.6 KB | 435.4 KB | 1.00x |  |
| LoadResizeSave | SDM GPU | 33.9 | 65.6 | 124 | 1.94x | 3.67x | 436.6 KB | 435.4 KB | 1.01x | CPU |
| LoadResizeSave | GDI+ | 14.0 | 17.8 | 20.6 | 1.27x | 1.47x | 0 B | 0 B | 0.17x |  |
| LoadResizeSave | ProGPU | 6.3 | 10.8 | 17.9 | 1.72x | 2.83x | 57.4 MB | 57.4 MB | 0.14x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| LoadResizeSave | ProGPU Readback | 6.2 | 11.0 | 17.5 | 1.77x | 2.83x | 57.4 MB | 57.4 MB | 0.14x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| LoadResizeSave | SkiaSharp | 15.5 | 30.2 | 57.7 | 1.95x | 3.72x | 4.8 KB | 3.0 KB | 0.47x |  |
| OpacityLayers | SDM new | 122 | 200 | 275 | 1.63x | 2.25x | 176.6 KB | 176.2 KB | 1.00x |  |
| OpacityLayers | SDM GPU | 122 | 200 | 275 | 1.64x | 2.25x | 176.6 KB | 176.2 KB | 1.00x | CPU |
| OpacityLayers | GDI+ | 25.4 | 27.5 | 28.6 | 1.08x | 1.13x | 11.4 KB | 11.4 KB | 0.10x |  |
| OpacityLayers | ProGPU | 7.7 | 8.8 | 8.6 | 1.15x | 1.13x | 2.3 MB | 2.3 MB | 0.03x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| OpacityLayers | ProGPU Readback | 7.1 | 10.5 | 8.1 | 1.49x | 1.14x | 18.2 MB | 18.2 MB | 0.03x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| OpacityLayers | SkiaSharp | 61.1 | 112 | 182 | 1.84x | 2.98x | 6.2 KB | 5.8 KB | 0.66x |  |
| OpacityLayers | SkiaSharp GPU | 302 | 385 | 367 | 1.27x | 1.21x | 5.8 KB | 5.7 KB | 1.34x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| OpacityLayers | SkiaSharp GPU Readback | 102 | 157 | 166 | 1.55x | 1.63x | 5.9 KB | 5.9 KB | 0.60x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame | SDM new | 347 | 512 | 545 | 1.48x | 1.57x | 122.1 KB | 122.1 KB | 1.00x |  |
| WindowFrame | SDM GPU | 353 | 512 | 542 | 1.45x | 1.53x | 122.1 KB | 122.1 KB | 0.99x | CPU |
| WindowFrame | GDI+ | 102 | 87.4 | 85.4 | 0.86x | 0.84x | 9.0 KB | 9.0 KB | 0.16x |  |
| WindowFrame | ProGPU | 252 | 327 | 359 | 1.30x | 1.42x | 254.0 KB | 254.0 KB | 0.66x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame | ProGPU Readback | 35.2 | 63.4 | 114 | 1.80x | 3.23x | 16.1 MB | 16.1 MB | 0.21x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame | SkiaSharp | 175 | 305 | 244 | 1.74x | 1.39x | 17.3 KB | 17.2 KB | 0.45x |  |
| WindowFrame | SkiaSharp GPU | 375 | 504 | 201 | 1.34x | 0.54x | 17.2 KB | 17.2 KB | 0.37x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame | SkiaSharp GPU Readback | 118 | 167 | 128 | 1.42x | 1.08x | 17.4 KB | 17.4 KB | 0.23x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame4K | SDM new | 113 | 151 | 146 | 1.33x | 1.29x | 122.4 KB | 122.3 KB | 1.00x |  |
| WindowFrame4K | SDM GPU | 113 | 150 | 153 | 1.34x | 1.36x | 122.4 KB | 122.3 KB | 1.04x | CPU |
| WindowFrame4K | GDI+ | 34.6 | 32.1 | 32.0 | 0.93x | 0.93x | 9.8 KB | 9.8 KB | 0.22x |  |
| WindowFrame4K | ProGPU | 164 | 180 | 184 | 1.10x | 1.12x | 254.1 KB | 256.5 KB | 1.26x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame4K | ProGPU Readback | 13.8 | 25.1 | 36.5 | 1.82x | 2.64x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame4K | SkiaSharp | 51.5 | 86.3 | 105 | 1.68x | 2.04x | 17.7 KB | 17.4 KB | 0.72x |  |
| WindowFrame4K | SkiaSharp GPU | 321 | 438 | 150 | 1.36x | 0.47x | 17.2 KB | 17.3 KB | 1.02x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame4K | SkiaSharp GPU Readback | 38.0 | 62.8 | 63.1 | 1.65x | 1.66x | 18.1 KB | 17.6 KB | 0.43x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrameZoom2 | SDM new | 92.8 | 129 | 134 | 1.39x | 1.44x | 69.1 KB | 69.0 KB | 1.00x |  |
| WindowFrameZoom2 | SDM GPU | 96.1 | 130 | 131 | 1.35x | 1.37x | 69.1 KB | 69.0 KB | 0.98x | CPU |
| WindowFrameZoom2 | GDI+ | 29.2 | 27.6 | 27.1 | 0.95x | 0.93x | 9.9 KB | 9.9 KB | 0.20x |  |
| WindowFrameZoom2 | ProGPU | 123 | 143 | 149 | 1.16x | 1.22x | 254.3 KB | 254.4 KB | 1.12x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrameZoom2 | ProGPU Readback | 15.4 | 23.8 | 33.9 | 1.54x | 2.21x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrameZoom2 | SkiaSharp | 45.3 | 75.2 | 101 | 1.66x | 2.22x | 17.8 KB | 17.4 KB | 0.75x |  |
| WindowFrameZoom2 | SkiaSharp GPU | 375 | 469 | 143 | 1.25x | 0.38x | 17.2 KB | 17.4 KB | 1.07x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 37.0 | 59.9 | 60.1 | 1.62x | 1.62x | 18.1 KB | 17.6 KB | 0.45x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 347 | 512 | 545 | 524 | 498 | 74% | 39% | 19% | 9% |
| WindowFrame | SDM GPU | 353 | 512 | 542 | 527 | 499 | 72% | 38% | 19% | 9% |
| WindowFrame | GDI+ | 102 | 87.4 | 85.4 | 84.9 | 84.8 | 43% | 21% | 10% | 5% |
| WindowFrame | ProGPU | 252 | 327 | 359 | 309 | 359 | 65% | 36% | 15% | 9% |
| WindowFrame | ProGPU Readback | 35.2 | 63.4 | 114 | 140 | 158 | 90% | 81% | 50% | 28% |
| WindowFrame | SkiaSharp | 175 | 305 | 244 | 235 | 221 | 87% | 35% | 17% | 8% |
| WindowFrame | SkiaSharp GPU | 375 | 504 | 201 | 190 | 206 | 67% | 13% | 6% | 3% |
| WindowFrame | SkiaSharp GPU Readback | 118 | 167 | 128 | 134 | 153 | 71% | 27% | 14% | 8% |
| WindowFrame4K | SDM new | 113 | 151 | 146 | 148 | 145 | 67% | 32% | 16% | 8% |
| WindowFrame4K | SDM GPU | 113 | 150 | 153 | 149 | 145 | 67% | 34% | 17% | 8% |
| WindowFrame4K | GDI+ | 34.6 | 32.1 | 32.0 | 31.7 | 31.1 | 46% | 23% | 11% | 6% |
| WindowFrame4K | ProGPU | 164 | 180 | 184 | 187 | 190 | 55% | 28% | 14% | 7% |
| WindowFrame4K | ProGPU Readback | 13.8 | 25.1 | 36.5 | 46.2 | 55.6 | 91% | 66% | 42% | 25% |
| WindowFrame4K | SkiaSharp | 51.5 | 86.3 | 105 | 120 | 114 | 84% | 51% | 29% | 14% |
| WindowFrame4K | SkiaSharp GPU | 321 | 438 | 150 | 155 | 167 | 68% | 12% | 6% | 3% |
| WindowFrame4K | SkiaSharp GPU Readback | 38.0 | 62.8 | 63.1 | 65.1 | 63.8 | 83% | 42% | 21% | 10% |
| WindowFrameZoom2 | SDM new | 92.8 | 129 | 134 | 129 | 126 | 69% | 36% | 17% | 8% |
| WindowFrameZoom2 | SDM GPU | 96.1 | 130 | 131 | 131 | 127 | 67% | 34% | 17% | 8% |
| WindowFrameZoom2 | GDI+ | 29.2 | 27.6 | 27.1 | 26.8 | 27.0 | 47% | 23% | 11% | 6% |
| WindowFrameZoom2 | ProGPU | 123 | 143 | 149 | 150 | 150 | 58% | 30% | 15% | 8% |
| WindowFrameZoom2 | ProGPU Readback | 15.4 | 23.8 | 33.9 | 44.4 | 51.4 | 77% | 55% | 36% | 21% |
| WindowFrameZoom2 | SkiaSharp | 45.3 | 75.2 | 101 | 101 | 104 | 83% | 55% | 28% | 14% |
| WindowFrameZoom2 | SkiaSharp GPU | 375 | 469 | 143 | 139 | 147 | 63% | 10% | 5% | 2% |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 37.0 | 59.9 | 60.1 | 62.9 | 58.3 | 81% | 41% | 21% | 10% |
| DataGrid | SDM new | 382 | 520 | 611 | 566 | 548 | 68% | 40% | 18% | 9% |
| DataGrid | SDM GPU | 373 | 514 | 611 | 560 | 548 | 69% | 41% | 19% | 9% |
| DataGrid | GDI+ | 89.1 | 69.0 | 67.0 | 68.2 | 66.7 | 39% | 19% | 10% | 5% |
| DataGrid | ProGPU | 47.8 | 140 | 155 | 177 | 171 | 146% | 81% | 46% | 22% |
| DataGrid | ProGPU Readback | 32.3 | 46.5 | 78.4 | 113 | 137 | 72% | 61% | 44% | 26% |
| DataGrid | SkiaSharp | 268 | 299 | 78.3 | 75.7 | 74.1 | 56% | 7% | 4% | 2% |
| DataGrid | SkiaSharp GPU | 290 | 167 | 65.9 | 57.6 | 58.9 | 29% | 6% | 2% | 1% |
| DataGrid | SkiaSharp GPU Readback | 88.9 | 75.9 | 55.0 | 54.7 | 52.9 | 43% | 15% | 8% | 4% |
| OpacityLayers | SDM new | 122 | 200 | 275 | 279 | 264 | 82% | 56% | 29% | 13% |
| OpacityLayers | SDM GPU | 122 | 200 | 275 | 275 | 265 | 82% | 56% | 28% | 14% |
| OpacityLayers | GDI+ | 25.4 | 27.5 | 28.6 | 28.6 | 28.5 | 54% | 28% | 14% | 7% |
| OpacityLayers | ProGPU | 7.7 | 8.8 | 8.6 | 8.9 | 8.6 | 57% | 28% | 15% | 7% |
| OpacityLayers | ProGPU Readback | 7.1 | 10.5 | 8.1 | 8.4 | 7.9 | 74% | 29% | 15% | 7% |
| OpacityLayers | SkiaSharp | 61.1 | 112 | 182 | 219 | 230 | 92% | 75% | 45% | 24% |
| OpacityLayers | SkiaSharp GPU | 302 | 385 | 367 | 329 | 356 | 64% | 30% | 14% | 7% |
| OpacityLayers | SkiaSharp GPU Readback | 102 | 157 | 166 | 186 | 159 | 77% | 41% | 23% | 10% |
| Effects | SDM new | 218 | 290 | 365 | 404 | 400 | 66% | 42% | 23% | 11% |
| Effects | SDM GPU | 219 | 288 | 360 | 399 | 406 | 66% | 41% | 23% | 12% |
| Effects | GDI+ | 16.8 | 29.6 | 46.1 | 53.1 | 61.2 | 88% | 69% | 40% | 23% |
| Effects | ProGPU | 9.6 | 16.7 | 26.5 | 32.3 | 33.8 | 87% | 69% | 42% | 22% |
| Effects | ProGPU Readback | 8.3 | 13.3 | 21.0 | 28.1 | 36.9 | 80% | 63% | 42% | 28% |
| Effects | SkiaSharp | 103 | 177 | 184 | 191 | 176 | 86% | 45% | 23% | 11% |
| Effects | SkiaSharp GPU | 320 | 413 | 166 | 175 | 190 | 64% | 13% | 7% | 4% |
| Effects | SkiaSharp GPU Readback | 112 | 160 | 114 | 137 | 146 | 71% | 25% | 15% | 8% |
| DrawScene | SDM new | 314 | 622 | 1204 |  |  | 99% | 96% |  |  |
| DrawScene | SDM GPU | 315 | 609 | 1175 |  |  | 97% | 93% |  |  |
| DrawScene | GDI+ | 123 | 108 | 105 |  |  | 44% | 21% |  |  |
| DrawScene | ProGPU | 422 | 476 | 514 |  |  | 56% | 30% |  |  |
| DrawScene | ProGPU Readback | 130 | 185 | 287 |  |  | 71% | 55% |  |  |
| DrawScene | SkiaSharp | 132 | 258 | 487 |  |  | 98% | 92% |  |  |
| DrawScene | SkiaSharp GPU | 241 | 423 | 901 |  |  | 88% | 93% |  |  |
| DrawScene | SkiaSharp GPU Readback | 198 | 316 | 562 |  |  | 80% | 71% |  |  |
| LoadResizeSave | SDM new | 32.9 | 64.8 | 123 |  |  | 99% | 94% |  |  |
| LoadResizeSave | SDM GPU | 33.9 | 65.6 | 124 |  |  | 97% | 92% |  |  |
| LoadResizeSave | GDI+ | 14.0 | 17.8 | 20.6 |  |  | 64% | 37% |  |  |
| LoadResizeSave | ProGPU | 6.3 | 10.8 | 17.9 |  |  | 86% | 71% |  |  |
| LoadResizeSave | ProGPU Readback | 6.2 | 11.0 | 17.5 |  |  | 88% | 71% |  |  |
| LoadResizeSave | SkiaSharp | 15.5 | 30.2 | 57.7 |  |  | 98% | 93% |  |  |
