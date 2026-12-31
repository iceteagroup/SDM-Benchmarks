# SDM 4.2.1-beta.20 on Windows x64 (Core i7-8700K, Radeon Pro WX 2100), December 30, 2026

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.20+07f8fb34184cfe029b1c3d8404c568c0a93b36b3; Ready: AMD Radeon Pro WX 2100 (Direct3D 12). The CPU is faster for every operation here.
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: AMD Radeon Pro WX 2100 (D3D12)
skia:     SkiaSharp 4.154.0.0, Ganesh; GPU: AMD Radeon Pro WX 2100 (Direct3D 12)
others:   SkiaSharp 4.154.0 (CPU, with SKGraphics.Init), GDI+ through System.Drawing.Common 8.0.0, Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0
machine:  Intel(R) Core(TM) i7-8700K CPU @ 3.70GHz, 12 logical cores, Microsoft Windows 11 Pro 10.0.26300
gpus:     AMD Radeon Pro WX 2100, driver 30.0.21002.46; Intel(R) UHD Graphics 630, driver 31.0.101.2141
runtime:  Microsoft.NETCore.App 11.0.0 (every engine)
commit:   5662ba41f614a6dfa7ecf1fcd35a3fbe7d72baee
run:      December 30, 2026, 21:07 to 23:25 EST, one suite and one engine at a time
demos:    SkiaSharp 4.159.0, SDM 4.2.1-beta.20, 1920 x 1080, .NET 11.0.0
```

Time ratios are SDM / other: below 1, SDM is faster. NOTES.md has the conditions.

This report has two separate comparisons, on different tests:

- **A. On the CPU:** 95 tests. SDM, SkiaSharp and GDI+ all draw on the processor.
- **B. On the graphics card:** 15 animated demos. SDM and SkiaSharp both draw whole frames on the GPU.

Section C compares SDM on the CPU with libraries on the GPU, for those who want it.

## A. On the CPU

| SDM on the CPU against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp (CPU) | 95 | **83** | 82 | 6 | 7 |
| SkiaSharp (CPU), without the 7 tests below | 88 | **77** | 76 | 6 | 6 |
| GDI+ | 91 | **89** | 87 | 4 | 0 |
| GDI+, without the 7 tests below | 84 | **83** | 81 | 3 | 0 |
| Magick.NET | 5 | **5** | 5 | 0 | 0 |
| NetVips | 5 | **5** | 5 | 0 | 0 |
| MagicScaler | 1 | **1** | 1 | 0 | 0 |

The 7 tests where SkiaSharp draws something different: DrawShapes FillPathGradientBrush and FillWithPattern, Processing Resize, LoadResizeSave, Throughput LoadResizeSave with 1, 2 and 4 workers.

"SDM faster" counts every ratio below 1, also within the 5% band. The first run alone gave 84 of 95 against SkiaSharp (CPU); Throughput WindowFrame4K with 2 workers changed side in the repeats.

### Where SDM (CPU) is not faster than SkiaSharp (CPU)

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=FillPathGradientBrush | 2.746 ms | 0.959 ms | 2.86 |
| Throughput Workers=16, Workload=OpacityLayers | 60.2 ms | 47.8 ms | 1.26 |
| Throughput Workers=16, Workload=WindowFrame4K | 111.8 ms | 110.4 ms | 1.01 |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 128.9 ms | 111.1 ms | 1.16 |
| Throughput Workers=2, Workload=WindowFrame4K | 13.7 ms | 13.4 ms | 1.02 |
| Throughput Workers=2, Workload=WindowFrameZoom2 | 15.9 ms | 15.4 ms | 1.03 |
| Throughput Workers=4, Workload=OpacityLayers | 14.5 ms | 14.1 ms | 1.03 |
| Throughput Workers=4, Workload=WindowFrameZoom2 | 30.0 ms | 26.7 ms | 1.12 |
| Throughput Workers=8, Workload=OpacityLayers | 28.9 ms | 23.9 ms | 1.21 |
| Throughput Workers=8, Workload=WindowFrame4K | 54.3 ms | 49.1 ms | 1.11 |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 62.2 ms | 51.8 ms | 1.20 |
| UiFrame Case=DirtyRegion | 0.176 ms | 0.169 ms | 1.04 |

### Where SDM (CPU) is not faster than GDI+

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=FillPathGradientBrush | 2.746 ms | 2.654 ms | 1.03 |
| JpegEncode Image=mid-420-exif.jpg, Quality=100 | 16.8 ms | 16.2 ms | 1.04 |

## B. On the graphics card: 15 animated demos at 1920 x 1080

Median over 5 rounds of the median frame time of each round, ms. The frame stays on the graphics card; the time ends when the GPU has finished it. SkiaSharp 4.159.0.

| Demo | SDM GPU (GpuMode.Full) | SkiaSharp GPU | SDM / SkiaSharp |
|---|---:|---:|---:|
| AuroraFireworks | 6.40 | 6.91 | 0.93 |
| SkiaBreakout | 4.64 | 2.48 | 1.87 |
| NeonWaveform | 14.40 | 37.40 | 0.39 |
| FlowField | 3.86 | 68.48 | 0.06 |
| SkiaFlap | 3.08 | 2.11 | 1.46 |
| HyperWarp | 3.96 | 9.33 | 0.42 |
| KaleidoPaint | 9.41 | 20.96 | 0.45 |
| SkiaTris | 5.11 | 1.92 | 2.66 |
| SpiroHarmonograph | 13.70 | 18.49 | 0.74 |
| Skia2048 | 2.65 | 1.62 | 1.64 |
| SkiaSnake | 3.62 | 1.64 | 2.21 |
| LifeBloom | 8.16 | 11.79 | 0.69 |
| SkiaPong | 2.70 | 1.12 | 2.41 |
| GravityWells | 2.79 | 2.14 | 1.30 |
| SkiaAsteroids | 2.58 | 2.59 | 1.00 |

SDM is faster in 7, within 5% in 1 and slower in 7. SDM leads mostly in the heavy scenes, SkiaSharp in the light ones. The four demos made of custom shaders are left out: SDM has none.

The demos were also run with SDM on the CPU. Those times are not in the table, because one weakness of SDM decides them: filling the whole window with a `PathGradientBrush` made from an ellipse takes SDM about 180 ms on the CPU (a linear gradient: 1.3 ms, both on a 4-core Linux machine). With it, SDM needed 163 to 656 ms per frame in 10 of the 15 demos on this PC and was slower than SkiaSharp on the CPU in 11 of 15.

## C. SDM on the CPU against libraries on the GPU

The drawing tests of A, with the other library on the graphics card. "Copied back" adds the copy of the pixels into memory, where SDM has them.

| SDM on the CPU against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp GPU, picture stays on the GPU | 69 | **28** | 27 | 4 | 38 |
| SkiaSharp GPU, picture copied back | 69 | **63** | 61 | 3 | 5 |
| ProGPU, picture stays on the GPU | 87 | **67** | 65 | 3 | 19 |
| ProGPU, picture copied back | 66 | **66** | 66 | 0 | 0 |

### Where SDM (CPU) is not faster than SkiaSharp GPU, picture stays on the GPU

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=EllipseStressTest | 6.352 ms | 1.421 ms | 4.47 |
| DrawShapes Case=FillPathGradientBrush | 2.746 ms | 0.213 ms | 12.92 |
| FillPolygon Case=all-states | 18.1 ms | 1.849 ms | 9.78 |
| LargeImages Case=Blur-1080p | 3.496 ms | 1.619 ms | 2.16 |
| LargeImages Case=Blur-4K | 14.1 ms | 3.398 ms | 4.14 |
| LargeImages Case=Enlarge-1080p | 5.585 ms | 1.965 ms | 2.84 |
| LargeImages Case=Enlarge-4K | 24.8 ms | 5.732 ms | 4.32 |
| LargeImages Case=Rotate-1080p | 7.027 ms | 1.835 ms | 3.83 |
| LargeImages Case=Rotate-4K | 28.5 ms | 5.671 ms | 5.03 |
| LargeImages Case=Shadow-1080p | 6.854 ms | 1.577 ms | 4.35 |
| LargeImages Case=Shadow-4K | 28.7 ms | 3.384 ms | 8.48 |
| MapRender  | 11.7 ms | 11.2 ms | 1.05 |
| Processing Case=Resize | 2.381 ms | 1.152 ms | 2.07 |
| Processing Case=Rotate | 9.607 ms | 1.261 ms | 7.62 |
| Processing Case=Skew | 7.163 ms | 1.221 ms | 5.87 |
| Throughput Workers=1, Workload=Effects | 4.710 ms | 3.045 ms | 1.55 |
| Throughput Workers=1, Workload=OpacityLayers | 8.024 ms | 3.503 ms | 2.29 |
| Throughput Workers=1, Workload=WindowFrame | 2.855 ms | 2.607 ms | 1.10 |
| Throughput Workers=1, Workload=WindowFrame4K | 8.879 ms | 3.102 ms | 2.86 |
| Throughput Workers=1, Workload=WindowFrameZoom2 | 10.5 ms | 2.652 ms | 3.96 |
| Throughput Workers=16, Workload=OpacityLayers | 60.2 ms | 44.5 ms | 1.35 |
| Throughput Workers=16, Workload=WindowFrame4K | 111.8 ms | 95.1 ms | 1.18 |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 128.9 ms | 107.6 ms | 1.20 |
| Throughput Workers=2, Workload=Effects | 6.889 ms | 4.204 ms | 1.64 |
| Throughput Workers=2, Workload=OpacityLayers | 9.982 ms | 4.801 ms | 2.08 |
| Throughput Workers=2, Workload=WindowFrame | 3.900 ms | 3.752 ms | 1.04 |
| Throughput Workers=2, Workload=WindowFrame4K | 13.7 ms | 3.502 ms | 3.93 |
| Throughput Workers=2, Workload=WindowFrameZoom2 | 15.9 ms | 4.151 ms | 3.83 |
| Throughput Workers=4, Workload=OpacityLayers | 14.5 ms | 9.840 ms | 1.48 |
| Throughput Workers=4, Workload=WindowFrameZoom2 | 30.0 ms | 28.6 ms | 1.05 |
| Throughput Workers=8, Workload=OpacityLayers | 28.9 ms | 23.2 ms | 1.24 |
| Throughput Workers=8, Workload=WindowFrame4K | 54.3 ms | 51.6 ms | 1.05 |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 62.2 ms | 57.3 ms | 1.08 |
| UiFrame Case=AnimationTick | 2.730 ms | 1.828 ms | 1.49 |
| UiFrame Case=Effects | 4.523 ms | 2.294 ms | 1.97 |
| UiFrame Case=OpacityLayers | 7.833 ms | 3.278 ms | 2.39 |
| UiFrame Case=WindowFrame-1080p | 2.651 ms | 1.848 ms | 1.43 |
| UiFrame Case=WindowFrame-4K | 8.545 ms | 2.977 ms | 2.87 |
| UiFrame Case=WindowFrameZoom-1.25 | 4.271 ms | 2.568 ms | 1.66 |
| UiFrame Case=WindowFrameZoom-1.5 | 6.036 ms | 2.926 ms | 2.06 |
| UiFrame Case=WindowFrameZoom-2.0 | 10.2 ms | 2.618 ms | 3.90 |

### Where SDM (CPU) is not faster than SkiaSharp GPU, picture copied back

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=EllipseStressTest | 6.352 ms | 2.470 ms | 2.57 |
| DrawShapes Case=FillPathGradientBrush | 2.746 ms | 2.350 ms | 1.17 |
| LargeImages Case=Enlarge-4K | 24.8 ms | 23.6 ms | 1.05 |
| LargeImages Case=Rotate-4K | 28.5 ms | 23.7 ms | 1.20 |
| LargeImages Case=Shadow-4K | 28.7 ms | 23.1 ms | 1.24 |
| Processing Case=Resize | 2.381 ms | 1.388 ms | 1.72 |

# All results



## Overview

| Suite | Case | SDM new | SDM GPU | GDI+ | ProGPU | ProGPU Readback | SkiaSharp | SkiaSharp GPU | SkiaSharp GPU Readback | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 485 ms | 488 ms (1.01x) | 1.60 s (3.30x) | 2.43 s (5.01x) |  | 1.00 s (2.06x) |  |  | 2.47 s (5.10x) | 513 ms (1.06x) | 952 ms (1.96x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 10.1 ms |  | 10.2 ms (1.01x) | 59.5 ms (5.89x) |  | 26.2 ms (2.59x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 7.3 ms |  | 8.4 ms (1.15x) | 27.9 ms (3.82x) |  | 18.5 ms (2.53x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 8.1 ms |  | 9.0 ms (1.12x) | 31.3 ms (3.89x) |  | 20.3 ms (2.52x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 14.1 ms |  | 24.9 ms (1.77x) | 80.0 ms (5.69x) |  | 37.8 ms (2.69x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 8.0 ms |  | 22.3 ms (2.79x) | 32.3 ms (4.05x) |  | 20.2 ms (2.53x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.4 ms |  | 22.6 ms (2.39x) | 37.9 ms (4.01x) |  | 24.0 ms (2.55x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 69.2 ms |  | 144 ms (2.09x) | 446 ms (6.45x) |  | 183 ms (2.64x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 45.0 ms |  | 132 ms (2.93x) | 191 ms (4.25x) |  | 119 ms (2.64x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 53.0 ms |  | 135 ms (2.55x) | 228 ms (4.30x) |  | 142 ms (2.69x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 130 ms |  | 155 ms (1.19x) | 755 ms (5.80x) |  | 352 ms (2.70x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 87.7 ms |  | 131 ms (1.49x) | 362 ms (4.13x) |  | 224 ms (2.55x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 105 ms |  | 138 ms (1.31x) | 431 ms (4.12x) |  | 275 ms (2.63x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 16.8 ms |  | 16.2 ms (0.97x) | 97.2 ms (5.78x) |  | 42.6 ms (2.54x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 11.5 ms |  | 13.6 ms (1.18x) | 46.4 ms (4.03x) |  | 29.0 ms (2.52x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 13.9 ms |  | 14.4 ms (1.04x) | 52.8 ms (3.81x) |  | 33.8 ms (2.44x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms |  | 3.0 ms (1.13x) | 15.6 ms (5.79x) |  | 6.4 ms (2.40x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.5 ms |  | 2.5 ms (1.67x) | 6.0 ms (3.99x) |  | 3.7 ms (2.47x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms |  | 2.7 ms (1.44x) | 7.2 ms (3.85x) |  | 4.4 ms (2.37x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 11.7 ms |  | 20.2 ms (1.73x) | 66.3 ms (5.67x) |  | 29.0 ms (2.48x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 7.0 ms |  | 18.2 ms (2.58x) | 29.1 ms (4.14x) |  | 18.2 ms (2.58x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 8.0 ms |  | 18.7 ms (2.33x) | 32.8 ms (4.08x) |  | 20.6 ms (2.56x) |  |  |  |  |  |
| JpegDecode | - | 155 ms |  | 177 ms (1.14x) | 954 ms (6.14x) |  | 279 ms (1.80x) |  |  |  |  |  |
| FillPolygon | Case=all-states | 18.1 ms |  | 24.1 ms (1.33x) | failed | failed | 22.5 ms (1.24x) | 1.8 ms (0.10x) | 112 ms (6.18x) |  |  |  |
| FillPolygon | Case=mississippi | 227 us |  | 585 us (2.58x) | failed | 12.6 ms (55.53x) | 361 us (1.59x) | 941 us (4.14x) | 4.0 ms (17.83x) |  |  |  |
| FillPolygon | Case=utah | 229 us |  | 647 us (2.83x) | 1.9 ms (8.24x) | 10.4 ms (45.65x) | 259 us (1.13x) | 959 us (4.19x) | 4.1 ms (17.81x) |  |  |  |
| DrawText | Case=Decorated | 383 us |  | 1.9 ms (5.08x) | 1.3 ms (3.31x) | 6.4 ms (16.76x) | 679 us (1.77x) | 1.2 ms (3.04x) | 1.8 ms (4.80x) |  |  |  |
| DrawText | Case=Outlined | 12.2 ms |  | 37.5 ms (3.06x) | failed | failed | 17.6 ms (1.44x) | 16.7 ms (1.36x) | 19.1 ms (1.56x) |  |  |  |
| DrawText | Case=Plain | 334 us |  | 1.7 ms (5.07x) | failed | 5.0 ms (14.83x) | 546 us (1.63x) | 394 us (1.18x) | 2.5 ms (7.43x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 331 us |  | 1.2 ms (3.68x) | 1.2 ms (3.61x) | 6.2 ms (18.78x) | 570 us (1.72x) | 384 us (1.16x) | 2.7 ms (8.08x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 3.2 ms |  | 8.2 ms (2.54x) | 1.3 ms (0.41x) | 5.8 ms (1.81x) | 8.4 ms (2.61x) | 13.5 ms (4.18x) | 15.3 ms (4.72x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 604 us |  | 1.5 ms (2.42x) | 850 us (1.41x) | 5.7 ms (9.51x) | 1.7 ms (2.87x) | 2.7 ms (4.39x) | 4.0 ms (6.54x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 6.4 ms |  | 16.6 ms (2.61x) | 4.6 ms (0.72x) | 9.6 ms (1.51x) | 16.1 ms (2.54x) | 1.4 ms (0.22x) | 2.5 ms (0.39x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 2.7 ms |  | 2.7 ms (0.97x) | 1.1 ms (0.42x) | 5.9 ms (2.15x) | 959 us (0.35x) | 213 us (0.08x) | 2.3 ms (0.86x) |  |  |  |
| DrawShapes | Case=FillRectangle | 622 us |  | 7.2 ms (11.53x) | 3.0 ms (4.79x) | 8.0 ms (12.88x) | 931 us (1.50x) | 2.3 ms (3.63x) | 3.1 ms (5.02x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 201 us |  | 810 us (4.02x) | 747 us (3.71x) | 6.0 ms (29.97x) | 1.4 ms (7.13x) | 307 us (1.53x) | 1.5 ms (7.57x) |  |  |  |
| MapRender | - | 11.7 ms |  | 28.4 ms (2.43x) | 19.3 ms (1.64x) | 37.1 ms (3.16x) | 37.1 ms (3.16x) | 11.2 ms (0.95x) | 24.9 ms (2.13x) |  |  |  |
| UiFrame | Case=AnimationTick | 2.7 ms | 2.6 ms (0.95x) | 9.8 ms (3.58x) | 17.4 ms (6.36x) | 28.1 ms (10.28x) | 3.7 ms (1.35x) | 1.8 ms (0.67x) | 7.9 ms (2.91x) |  |  |  |
| UiFrame | Case=DataGrid | 2.5 ms | 2.5 ms (1.00x) | 11.2 ms (4.47x) | 11.1 ms (4.43x) | 31.8 ms (12.67x) | 3.3 ms (1.32x) | 3.4 ms (1.35x) | 10.6 ms (4.22x) |  |  |  |
| UiFrame | Case=DirtyRegion | 176 us | 180 us (1.02x) | 456 us (2.59x) | 1.5 ms (8.48x) | 23.3 ms (132.21x) | 169 us (0.96x) | 314 us (1.78x) | 6.3 ms (35.59x) |  |  |  |
| UiFrame | Case=Effects | 4.5 ms | 4.4 ms (0.98x) | 59.0 ms (13.04x) | 98.2 ms (21.71x) | 122 ms (27.00x) | 8.0 ms (1.78x) | 2.3 ms (0.51x) | 8.0 ms (1.77x) |  |  |  |
| UiFrame | Case=OpacityLayers | 7.8 ms | 7.9 ms (1.00x) | 40.1 ms (5.12x) | 130 ms (16.54x) | 134 ms (17.10x) | 9.3 ms (1.19x) | 3.3 ms (0.42x) | 9.6 ms (1.22x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 2.7 ms | 2.6 ms (0.98x) | 9.6 ms (3.63x) | 3.6 ms (1.36x) | 28.5 ms (10.76x) | 3.6 ms (1.37x) | 1.8 ms (0.70x) | 8.0 ms (3.02x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 8.5 ms | 8.6 ms (1.00x) | 28.8 ms (3.36x) | 6.0 ms (0.70x) | 72.4 ms (8.47x) | 11.3 ms (1.32x) | 3.0 ms (0.35x) | 26.1 ms (3.05x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 4.3 ms | 4.2 ms (0.99x) | 14.4 ms (3.38x) | 4.4 ms (1.03x) | 36.5 ms (8.55x) | 6.0 ms (1.40x) | 2.6 ms (0.60x) | 12.3 ms (2.89x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.0 ms | 6.1 ms (1.01x) | 20.1 ms (3.34x) | 5.4 ms (0.90x) | 46.4 ms (7.68x) | 8.0 ms (1.32x) | 2.9 ms (0.48x) | 16.1 ms (2.66x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 10.2 ms | 10.6 ms (1.04x) | 33.8 ms (3.31x) | 7.6 ms (0.75x) | 64.8 ms (6.35x) | 12.0 ms (1.17x) | 2.6 ms (0.26x) | 27.1 ms (2.65x) |  |  |  |
| Processing | Case=Crop | 116 us | 125 us (1.08x) | 9.0 ms (77.47x) | 14.8 ms (127.10x) | 18.3 ms (157.43x) | 733 us (6.30x) | 1.1 ms (9.23x) | 3.0 ms (25.77x) | 4.3 ms (37.12x) | 710 us (6.10x) |  |
| Processing | Case=Resize | 2.4 ms | 2.2 ms (0.91x) | 16.5 ms (6.91x) | 2.5 ms (1.04x) | 4.0 ms (1.69x) | 3.4 ms (1.41x) | 1.2 ms (0.48x) | 1.4 ms (0.58x) | 60.1 ms (25.25x) | 8.0 ms (3.36x) |  |
| Processing | Case=Rotate | 9.6 ms | 9.0 ms (0.93x) | 42.7 ms (4.45x) | 17.8 ms (1.86x) | 53.0 ms (5.51x) | 23.0 ms (2.40x) | 1.3 ms (0.13x) | 18.3 ms (1.91x) | 1.62 s (168.94x) | 61.2 ms (6.37x) |  |
| Processing | Case=Skew | 7.2 ms | 6.4 ms (0.89x) | 41.5 ms (5.79x) | 18.3 ms (2.56x) | 42.1 ms (5.88x) | 19.9 ms (2.78x) | 1.2 ms (0.17x) | 14.9 ms (2.08x) | 732 ms (102.20x) | 53.1 ms (7.42x) |  |
| LargeImages | Case=Blur-1080p | 3.5 ms | 3.5 ms (1.01x) |  |  |  | 26.0 ms (7.43x) | 1.6 ms (0.46x) | 7.9 ms (2.27x) |  |  |  |
| LargeImages | Case=Blur-4K | 14.1 ms | 14.0 ms (1.00x) |  |  |  | 133 ms (9.42x) | 3.4 ms (0.24x) | 23.1 ms (1.64x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 5.6 ms | 5.6 ms (1.00x) | 17.9 ms (3.21x) | 5.9 ms (1.06x) | 29.7 ms (5.32x) | 38.3 ms (6.86x) | 2.0 ms (0.35x) | 7.3 ms (1.31x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 24.8 ms | 25.1 ms (1.01x) | 69.2 ms (2.79x) | 21.0 ms (0.85x) | 75.1 ms (3.03x) | 153 ms (6.17x) | 5.7 ms (0.23x) | 23.6 ms (0.95x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 7.0 ms | 7.0 ms (1.00x) | 96.9 ms (13.78x) | 5.6 ms (0.80x) | 29.4 ms (4.19x) | 41.8 ms (5.96x) | 1.8 ms (0.26x) | 7.3 ms (1.05x) |  |  |  |
| LargeImages | Case=Rotate-4K | 28.5 ms | 30.2 ms (1.06x) | 376 ms (13.20x) | 20.6 ms (0.72x) | 93.4 ms (3.28x) | 159 ms (5.57x) | 5.7 ms (0.20x) | 23.7 ms (0.83x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 6.9 ms | 6.9 ms (1.00x) |  |  |  | 23.2 ms (3.39x) | 1.6 ms (0.23x) | 7.2 ms (1.05x) |  |  |  |
| LargeImages | Case=Shadow-4K | 28.7 ms | 28.8 ms (1.00x) |  |  |  | 121 ms (4.20x) | 3.4 ms (0.12x) | 23.1 ms (0.81x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 2.7 ms | 2.8 ms (1.03x) | 11.3 ms (4.19x) | 20.9 ms (7.76x) | 30.2 ms (11.19x) | 3.5 ms (1.29x) | 3.6 ms (1.33x) | 10.4 ms (3.86x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 3.1 ms | 3.1 ms (1.00x) | 8.1 ms (2.62x) | 2.5 ms (0.80x) | 7.6 ms (2.47x) | 6.5 ms (2.10x) | 4.1 ms (1.33x) | 5.1 ms (1.66x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 4.7 ms | 4.6 ms (0.98x) | 62.2 ms (13.20x) | 90.9 ms (19.30x) | 119 ms (25.26x) | 8.3 ms (1.76x) | 3.0 ms (0.65x) | 9.0 ms (1.92x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 30.4 ms | 30.1 ms (0.99x) | 73.1 ms (2.41x) | 157 ms (5.16x) | 160 ms (5.26x) | 64.1 ms (2.11x) |  |  |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 8.0 ms | 7.9 ms (0.99x) | 39.8 ms (4.95x) | 130 ms (16.24x) | 141 ms (17.61x) | 9.4 ms (1.17x) | 3.5 ms (0.44x) | 10.1 ms (1.26x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 2.9 ms | 2.9 ms (1.03x) | 9.9 ms (3.47x) | 3.9 ms (1.37x) | 28.4 ms (9.94x) | 3.7 ms (1.28x) | 2.6 ms (0.91x) | 8.3 ms (2.92x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.9 ms | 8.9 ms (1.01x) | 29.3 ms (3.30x) | 6.1 ms (0.69x) | 72.4 ms (8.15x) | 11.8 ms (1.33x) | 3.1 ms (0.35x) | 28.3 ms (3.19x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 10.5 ms | 10.4 ms (1.00x) | 34.1 ms (3.25x) | 7.6 ms (0.73x) | 64.9 ms (6.18x) | 13.5 ms (1.28x) | 2.7 ms (0.25x) | 27.4 ms (2.61x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 29.2 ms | 28.8 ms (0.98x) | 241 ms (8.23x) | 84.0 ms (2.88x) | 112 ms (3.82x) | 210 ms (7.17x) | 273 ms (9.33x) | 304 ms (10.39x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 40.3 ms | 39.8 ms (0.99x) | 263 ms (6.53x) | 446 ms (11.07x) | 483 ms (12.00x) | 77.5 ms (1.92x) | 84.2 ms (2.09x) | 111 ms (2.76x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 60.2 ms | 60.8 ms (1.01x) | 561 ms (9.31x) | 1.88 s (31.28x) | 2.07 s (34.32x) | 47.8 ms (0.79x) | 44.5 ms (0.74x) | 96.1 ms (1.60x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 32.3 ms | 32.3 ms (1.00x) | 194 ms (6.02x) | 44.4 ms (1.38x) | 97.4 ms (3.02x) | 61.0 ms (1.89x) | 77.5 ms (2.40x) | 103 ms (3.19x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 112 ms | 112 ms (1.00x) | 512 ms (4.58x) | 80.8 ms (0.72x) | 304 ms (2.72x) | 110 ms (0.99x) | 95.1 ms (0.85x) | 244 ms (2.18x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 129 ms | 128 ms (0.99x) | 598 ms (4.64x) | 113 ms (0.87x) | 308 ms (2.39x) | 111 ms (0.86x) | 108 ms (0.83x) | 269 ms (2.09x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 3.9 ms | 3.8 ms (1.00x) | 28.7 ms (7.44x) | 15.1 ms (3.91x) | 41.7 ms (10.81x) | 6.2 ms (1.61x) | 12.8 ms (3.32x) | 27.3 ms (7.09x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 3.3 ms | 3.2 ms (0.97x) | 18.4 ms (5.63x) | 4.2 ms (1.28x) | 10.7 ms (3.29x) | 6.4 ms (1.97x) | 4.6 ms (1.43x) | 6.5 ms (1.98x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 6.9 ms | 6.9 ms (1.00x) | 65.7 ms (9.54x) | 120 ms (17.37x) | 144 ms (20.93x) | 9.4 ms (1.37x) | 4.2 ms (0.61x) | 12.9 ms (1.87x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 31.2 ms | 31.5 ms (1.01x) | 114 ms (3.66x) | 178 ms (5.71x) | 174 ms (5.58x) | 65.4 ms (2.09x) |  |  |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 10.0 ms | 10.1 ms (1.02x) | 74.0 ms (7.42x) | 232 ms (23.22x) | 235 ms (23.58x) | 11.5 ms (1.15x) | 4.8 ms (0.48x) | 13.8 ms (1.38x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.9 ms | 3.9 ms (1.01x) | 23.1 ms (5.91x) | 6.4 ms (1.64x) | 32.1 ms (8.24x) | 4.5 ms (1.14x) | 3.8 ms (0.96x) | 12.6 ms (3.22x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 13.7 ms | 13.6 ms (0.99x) | 61.3 ms (4.46x) | 10.1 ms (0.74x) | 74.5 ms (5.42x) | 13.4 ms (0.98x) | 3.5 ms (0.25x) | 31.3 ms (2.27x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 15.9 ms | 15.6 ms (0.98x) | 72.9 ms (4.58x) | 14.0 ms (0.88x) | 82.2 ms (5.17x) | 15.4 ms (0.97x) | 4.2 ms (0.26x) | 32.6 ms (2.05x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 6.6 ms | 6.6 ms (1.01x) | 59.4 ms (9.02x) | 25.2 ms (3.83x) | 50.9 ms (7.73x) | 52.0 ms (7.91x) | 59.8 ms (9.09x) | 68.8 ms (10.45x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 3.3 ms | 3.3 ms (1.00x) | 38.3 ms (11.53x) | 7.8 ms (2.36x) | 14.5 ms (4.37x) | 6.9 ms (2.08x) | 4.6 ms (1.37x) | 8.1 ms (2.45x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 11.0 ms | 11.1 ms (1.01x) | 86.6 ms (7.85x) | 157 ms (14.24x) | 190 ms (17.20x) | 19.6 ms (1.78x) | 23.8 ms (2.16x) | 33.9 ms (3.07x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 33.3 ms | 32.7 ms (0.98x) | 199 ms (5.97x) | 227 ms (6.82x) | 223 ms (6.71x) | 68.7 ms (2.06x) |  |  |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 14.5 ms | 14.7 ms (1.01x) | 144 ms (9.90x) | 459 ms (31.59x) | 519 ms (35.73x) | 14.1 ms (0.97x) | 9.8 ms (0.68x) | 25.1 ms (1.73x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 7.3 ms | 7.4 ms (1.01x) | 46.1 ms (6.28x) | 11.0 ms (1.50x) | 36.7 ms (4.99x) | 13.9 ms (1.89x) | 20.0 ms (2.72x) | 31.3 ms (4.26x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 26.6 ms | 26.9 ms (1.01x) | 126 ms (4.72x) | 19.9 ms (0.75x) | 107 ms (4.03x) | 26.6 ms (1.00x) | 27.5 ms (1.03x) | 63.1 ms (2.37x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 30.0 ms | 30.3 ms (1.01x) | 147 ms (4.90x) | 28.7 ms (0.96x) | 108 ms (3.61x) | 26.7 ms (0.89x) | 28.6 ms (0.95x) | 62.7 ms (2.09x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 14.5 ms | 14.4 ms (0.99x) | 115 ms (7.93x) | 44.7 ms (3.09x) | 72.3 ms (4.99x) | 104 ms (7.17x) | 138 ms (9.55x) | 151 ms (10.43x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 20.0 ms | 20.3 ms (1.01x) | 140 ms (7.01x) | 261 ms (13.05x) | 274 ms (13.69x) | 38.8 ms (1.94x) | 45.8 ms (2.29x) | 61.8 ms (3.09x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 28.9 ms | 28.8 ms (1.00x) | 283 ms (9.80x) | 949 ms (32.86x) | 1.03 s (35.70x) | 23.9 ms (0.83x) | 23.2 ms (0.80x) | 42.1 ms (1.46x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 15.4 ms | 15.2 ms (0.99x) | 94.7 ms (6.13x) | 22.5 ms (1.46x) | 58.1 ms (3.76x) | 28.7 ms (1.86x) | 42.0 ms (2.72x) | 56.5 ms (3.66x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 54.3 ms | 53.7 ms (0.99x) | 257 ms (4.73x) | 43.8 ms (0.81x) | 164 ms (3.01x) | 49.1 ms (0.90x) | 51.6 ms (0.95x) | 120 ms (2.21x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 62.2 ms | 61.7 ms (0.99x) | 297 ms (4.78x) | 52.8 ms (0.85x) | 193 ms (3.10x) | 51.8 ms (0.83x) | 57.3 ms (0.92x) | 124 ms (2.00x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 485 ms | 326 us | 121.8 MB | 1.00 |  |
| - | SDM GPU | 488 ms | 1.2 ms | 121.8 MB | 1.01 | CPU |
| - | GDI+ | 1.60 s | 2.2 ms | 0 B | 3.30 |  |
| - | ProGPU | 2.43 s | 4.7 ms | 755.3 MB | 5.01 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 1.00 s | 1.6 ms | 19.9 KB | 2.06 |  |
| - | SkiaSharp TargetSize | 517 ms | 475 us | 23.7 KB | 1.07 |  |
| - | Magick | 2.47 s | 958 us | 112.0 KB | 5.10 |  |
| - | Magick SizeHint | 555 ms | 2.7 ms | 122.3 KB | 1.14 |  |
| - | NetVips | 513 ms | 451 us | 66.1 KB | 1.06 |  |
| - | NetVips FullDecode | 670 ms | 3.6 ms | 84.9 KB | 1.38 |  |
| - | MagicScaler | 952 ms | 1.9 ms | 28.9 KB | 1.96 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 10.1 ms | 3.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 10.2 ms | 60.7 us | 0 B | 1.01 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 59.5 ms | 247 us | 0 B | 5.89 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 26.2 ms | 186 us | 0 B | 2.59 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 7.3 ms | 8.7 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 8.4 ms | 85.1 us | 0 B | 1.15 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 27.9 ms | 26.9 us | 0 B | 3.82 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 18.5 ms | 132 us | 0 B | 2.53 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 8.1 ms | 3.0 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 9.0 ms | 10.9 us | 697 B | 1.12 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 31.3 ms | 60.5 us | 2.6 KB | 3.89 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 20.3 ms | 14.9 us | 0 B | 2.52 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 14.1 ms | 110 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 24.9 ms | 17.1 us | 0 B | 1.77 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 80.0 ms | 50.5 us | 0 B | 5.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 37.8 ms | 69.5 us | 0 B | 2.69 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 8.0 ms | 18.5 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 22.3 ms | 66.4 us | 0 B | 2.79 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 32.3 ms | 57.8 us | 2.6 KB | 4.05 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 20.2 ms | 49.6 us | 0 B | 2.53 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 9.4 ms | 48.4 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 22.6 ms | 22.7 us | 1.2 KB | 2.39 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 37.9 ms | 226 us | 2.6 KB | 4.01 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 24.0 ms | 196 us | 0 B | 2.55 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 69.2 ms | 656 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 144 ms | 123 us | 0 B | 2.09 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 446 ms | 90.5 us | 0 B | 6.45 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 183 ms | 107 us | 0 B | 2.64 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 45.0 ms | 59.9 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 132 ms | 309 us | 0 B | 2.93 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 191 ms | 399 us | 0 B | 4.25 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 119 ms | 313 us | 0 B | 2.64 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 53.0 ms | 103 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 135 ms | 123 us | 0 B | 2.55 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 228 ms | 799 us | 0 B | 4.30 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 142 ms | 414 us | 0 B | 2.69 |  |
| Image=large.jpg, Quality=100 | SDM new | 130 ms | 122 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | GDI+ | 155 ms | 548 us | 0 B | 1.19 |  |
| Image=large.jpg, Quality=100 | ProGPU | 755 ms | 518 us | 0 B | 5.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=100 | SkiaSharp | 352 ms | 295 us | 0 B | 2.70 |  |
| Image=large.jpg, Quality=75 | SDM new | 87.7 ms | 75.1 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | GDI+ | 131 ms | 498 us | 0 B | 1.49 |  |
| Image=large.jpg, Quality=75 | ProGPU | 362 ms | 133 us | 0 B | 4.13 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=75 | SkiaSharp | 224 ms | 62.0 us | 0 B | 2.55 |  |
| Image=large.jpg, Quality=90 | SDM new | 105 ms | 149 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | GDI+ | 138 ms | 136 us | 0 B | 1.31 |  |
| Image=large.jpg, Quality=90 | ProGPU | 431 ms | 938 us | 0 B | 4.12 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=90 | SkiaSharp | 275 ms | 181 us | 0 B | 2.63 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 16.8 ms | 47.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 16.2 ms | 31.9 us | 0 B | 0.97 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 97.2 ms | 60.5 us | 0 B | 5.78 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 42.6 ms | 218 us | 0 B | 2.54 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 11.5 ms | 8.5 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 13.6 ms | 38.8 us | 0 B | 1.18 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 46.4 ms | 63.9 us | 2.6 KB | 4.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 29.0 ms | 6.1 us | 0 B | 2.52 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 13.9 ms | 129 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 14.4 ms | 34.5 us | 0 B | 1.04 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 52.8 ms | 195 us | 2.5 KB | 3.81 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 33.8 ms | 173 us | 0 B | 2.44 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.7 ms | 1.3 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 3.0 ms | 5.8 us | 434 B | 1.13 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 15.6 ms | 95.9 us | 1.9 KB | 5.79 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.4 ms | 5.2 us | 482 B | 2.40 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.5 ms | 1.2 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 2.5 ms | 7.4 us | 434 B | 1.67 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 6.0 ms | 2.2 us | 1.6 KB | 3.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.7 ms | 2.8 us | 433 B | 2.47 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.9 ms | 2.5 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 2.7 ms | 21.5 us | 434 B | 1.44 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 7.2 ms | 3.4 us | 1.6 KB | 3.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.4 ms | 4.8 us | 482 B | 2.37 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 11.7 ms | 134 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 20.2 ms | 9.5 us | 0 B | 1.73 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 66.3 ms | 277 us | 0 B | 5.67 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 29.0 ms | 50.5 us | 0 B | 2.48 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 7.0 ms | 12.6 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 18.2 ms | 12.0 us | 0 B | 2.58 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 29.1 ms | 80.8 us | 2.6 KB | 4.14 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 18.2 ms | 21.7 us | 0 B | 2.58 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 8.0 ms | 33.9 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 18.7 ms | 57.8 us | 0 B | 2.33 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 32.8 ms | 72.6 us | 2.6 KB | 4.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 20.6 ms | 64.3 us | 0 B | 2.56 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 155 ms | 1.7 ms | 10.4 MB | 1.00 |  |
| - | GDI+ | 177 ms | 711 us | 0 B | 1.14 |  |
| - | ProGPU | 954 ms | 1.3 ms | 472.8 MB | 6.14 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 279 ms | 839 us | 0 B | 1.80 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 18.1 ms | 373 us | 0 B | 1.00 |  |
| Case=all-states | GDI+ | 24.1 ms | 14.9 us | 0 B | 1.33 |  |
| Case=all-states | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=all-states | ProGPU Readback | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=all-states | SkiaSharp | 22.5 ms | 58.1 us | 0 B | 1.24 |  |
| Case=all-states | SkiaSharp GPU | 1.8 ms | 45.8 us | 0 B | 0.10 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=all-states | SkiaSharp GPU Readback | 112 ms | 135 us | 0 B | 6.18 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=mississippi | SDM new | 227 us | 1.5 us | 0 B | 1.00 |  |
| Case=mississippi | GDI+ | 585 us | 1.5 us | 0 B | 2.58 |  |
| Case=mississippi | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=mississippi | ProGPU Readback | 12.6 ms | 10.4 us | 7.6 MB | 55.53 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=mississippi | SkiaSharp | 361 us | 1.1 us | 0 B | 1.59 |  |
| Case=mississippi | SkiaSharp GPU | 941 us | 7.2 us | 0 B | 4.14 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=mississippi | SkiaSharp GPU Readback | 4.0 ms | 6.6 us | 0 B | 17.83 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=utah | SDM new | 229 us | 711 ns | 0 B | 1.00 |  |
| Case=utah | GDI+ | 647 us | 772 ns | 0 B | 2.83 |  |
| Case=utah | ProGPU | 1.9 ms | 2.7 us | 3.2 KB | 8.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=utah | ProGPU Readback | 10.4 ms | 40.4 us | 7.6 MB | 45.65 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=utah | SkiaSharp | 259 us | 609 ns | 0 B | 1.13 |  |
| Case=utah | SkiaSharp GPU | 959 us | 77.8 us | 0 B | 4.19 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=utah | SkiaSharp GPU Readback | 4.1 ms | 34.7 us | 0 B | 17.81 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 383 us | 4.1 us | 0 B | 1.00 |  |
| Case=Decorated | GDI+ | 1.9 ms | 6.0 us | 0 B | 5.08 |  |
| Case=Decorated | ProGPU | 1.3 ms | 131 us | 215.6 KB | 3.31 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Decorated | ProGPU Readback | 6.4 ms | 47.4 us | 3.9 MB | 16.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Decorated | SkiaSharp | 679 us | 561 ns | 4.1 KB | 1.77 |  |
| Case=Decorated | SkiaSharp GPU | 1.2 ms | 49.2 us | 4.1 KB | 3.04 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Decorated | SkiaSharp GPU Readback | 1.8 ms | 33.7 us | 4.1 KB | 4.80 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Outlined | SDM new | 12.2 ms | 19.9 us | 2.2 MB | 1.00 |  |
| Case=Outlined | GDI+ | 37.5 ms | 217 us | 0 B | 3.06 |  |
| Case=Outlined | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Outlined | ProGPU Readback | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Outlined | SkiaSharp | 17.6 ms | 20.0 us | 2.7 KB | 1.44 |  |
| Case=Outlined | SkiaSharp GPU | 16.7 ms | 152 us | 2.6 KB | 1.36 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Outlined | SkiaSharp GPU Readback | 19.1 ms | 41.3 us | 2.7 KB | 1.56 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Plain | SDM new | 334 us | 327 ns | 0 B | 1.00 |  |
| Case=Plain | GDI+ | 1.7 ms | 651 ns | 0 B | 5.07 |  |
| Case=Plain | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Plain | ProGPU Readback | 5.0 ms | 17.0 us | 3.7 MB | 14.83 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Plain | SkiaSharp | 546 us | 350 ns | 4.1 KB | 1.63 |  |
| Case=Plain | SkiaSharp GPU | 394 us | 7.1 us | 4.1 KB | 1.18 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Plain | SkiaSharp GPU Readback | 2.5 ms | 153 us | 4.1 KB | 7.43 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=RepeatedGlyphs | SDM new | 331 us | 435 ns | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | GDI+ | 1.2 ms | 1.3 us | 0 B | 3.68 |  |
| Case=RepeatedGlyphs | ProGPU | 1.2 ms | 8.9 us | 18.0 KB | 3.61 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=RepeatedGlyphs | ProGPU Readback | 6.2 ms | 95.1 us | 3.7 MB | 18.78 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=RepeatedGlyphs | SkiaSharp | 570 us | 1.7 us | 4.1 KB | 1.72 |  |
| Case=RepeatedGlyphs | SkiaSharp GPU | 384 us | 7.0 us | 4.1 KB | 1.16 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=RepeatedGlyphs | SkiaSharp GPU Readback | 2.7 ms | 18.4 us | 4.1 KB | 8.08 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 3.2 ms | 13.4 us | 0 B | 1.00 |  |
| Case=DrawBeziers | GDI+ | 8.2 ms | 18.2 us | 0 B | 2.54 |  |
| Case=DrawBeziers | ProGPU | 1.3 ms | 40.9 us | 134.4 KB | 0.41 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawBeziers | ProGPU Readback | 5.8 ms | 23.7 us | 3.8 MB | 1.81 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawBeziers | SkiaSharp | 8.4 ms | 86.9 us | 16.4 KB | 2.61 |  |
| Case=DrawBeziers | SkiaSharp GPU | 13.5 ms | 698 us | 16.4 KB | 4.18 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawBeziers | SkiaSharp GPU Readback | 15.3 ms | 355 us | 16.8 KB | 4.72 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawPolygon | SDM new | 604 us | 1.0 us | 0 B | 1.00 |  |
| Case=DrawPolygon | GDI+ | 1.5 ms | 10.0 us | 0 B | 2.42 |  |
| Case=DrawPolygon | ProGPU | 850 us | 151 us | 48.7 KB | 1.41 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawPolygon | ProGPU Readback | 5.7 ms | 7.9 us | 3.7 MB | 9.51 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawPolygon | SkiaSharp | 1.7 ms | 7.0 us | 7.1 KB | 2.87 |  |
| Case=DrawPolygon | SkiaSharp GPU | 2.7 ms | 4.9 us | 7.1 KB | 4.39 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawPolygon | SkiaSharp GPU Readback | 4.0 ms | 61.2 us | 7.2 KB | 6.54 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=EllipseStressTest | SDM new | 6.4 ms | 5.4 us | 0 B | 1.00 |  |
| Case=EllipseStressTest | GDI+ | 16.6 ms | 18.3 us | 0 B | 2.61 |  |
| Case=EllipseStressTest | ProGPU | 4.6 ms | 12.0 us | 305.5 KB | 0.72 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=EllipseStressTest | ProGPU Readback | 9.6 ms | 98.7 us | 4.0 MB | 1.51 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=EllipseStressTest | SkiaSharp | 16.1 ms | 65.9 us | 0 B | 2.54 |  |
| Case=EllipseStressTest | SkiaSharp GPU | 1.4 ms | 35.8 us | 0 B | 0.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=EllipseStressTest | SkiaSharp GPU Readback | 2.5 ms | 12.5 us | 0 B | 0.39 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillPathGradientBrush | SDM new | 2.7 ms | 8.2 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | GDI+ | 2.7 ms | 5.6 us | 376 B | 0.97 |  |
| Case=FillPathGradientBrush | ProGPU | 1.1 ms | 3.9 us | 5.3 KB | 0.42 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillPathGradientBrush | ProGPU Readback | 5.9 ms | 65.9 us | 3.7 MB | 2.15 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillPathGradientBrush | SkiaSharp | 959 us | 3.2 us | 855 B | 0.35 |  |
| Case=FillPathGradientBrush | SkiaSharp GPU | 213 us | 3.4 us | 832 B | 0.08 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillPathGradientBrush | SkiaSharp GPU Readback | 2.3 ms | 92.0 us | 868 B | 0.86 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillRectangle | SDM new | 622 us | 3.2 us | 0 B | 1.00 |  |
| Case=FillRectangle | GDI+ | 7.2 ms | 15.4 us | 0 B | 11.53 |  |
| Case=FillRectangle | ProGPU | 3.0 ms | 55.2 us | 606.9 KB | 4.79 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillRectangle | ProGPU Readback | 8.0 ms | 89.5 us | 4.3 MB | 12.88 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillRectangle | SkiaSharp | 931 us | 10.8 us | 0 B | 1.50 |  |
| Case=FillRectangle | SkiaSharp GPU | 2.3 ms | 20.6 us | 0 B | 3.63 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillRectangle | SkiaSharp GPU Readback | 3.1 ms | 28.3 us | 0 B | 5.02 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillWithPattern | SDM new | 201 us | 185 ns | 413 B | 1.00 |  |
| Case=FillWithPattern | GDI+ | 810 us | 2.0 us | 43 B | 4.02 |  |
| Case=FillWithPattern | ProGPU | 747 us | 3.1 us | 3.1 KB | 3.71 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillWithPattern | ProGPU Readback | 6.0 ms | 29.8 us | 3.7 MB | 29.97 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillWithPattern | SkiaSharp | 1.4 ms | 862 ns | 225 B | 7.13 |  |
| Case=FillWithPattern | SkiaSharp GPU | 307 us | 48.0 us | 202 B | 1.53 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillWithPattern | SkiaSharp GPU Readback | 1.5 ms | 18.5 us | 233 B | 7.57 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 11.7 ms | 65.7 us | 0 B | 1.00 |  |
| - | GDI+ | 28.4 ms | 74.3 us | 0 B | 2.43 |  |
| - | ProGPU | 19.3 ms | 58.4 us | 3.3 MB | 1.64 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | ProGPU Readback | 37.1 ms | 69.6 us | 26.2 MB | 3.16 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 37.1 ms | 177 us | 0 B | 3.16 |  |
| - | SkiaSharp GPU | 11.2 ms | 48.9 us | 0 B | 0.95 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| - | SkiaSharp GPU Readback | 24.9 ms | 65.3 us | 0 B | 2.13 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 2.7 ms | 14.8 us | 120.4 KB | 1.00 | worst frame 4.61 ms, p99 3.37 ms, over 289 frames |
| Case=AnimationTick | SDM GPU | 2.6 ms | 14.9 us | 120.4 KB | 0.95 | worst frame 3.65 ms, p99 3.36 ms, over 289 frames; CPU |
| Case=AnimationTick | GDI+ | 9.8 ms | 28.8 us | 8.8 KB | 3.58 | worst frame 12.14 ms, p99 11.33 ms, over 122 frames |
| Case=AnimationTick | ProGPU | 17.4 ms | 2.0 ms | 254.1 KB | 6.36 | worst frame 22.33 ms, p99 22.33 ms, over 9 frames; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=AnimationTick | ProGPU Readback | 28.1 ms | 2.4 ms | 16.1 MB | 10.28 | worst frame 44.13 ms, p99 44.13 ms, over 35 frames; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=AnimationTick | SkiaSharp | 3.7 ms | 77.5 us | 17.1 KB | 1.35 | worst frame 5.45 ms, p99 4.63 ms, over 362 frames |
| Case=AnimationTick | SkiaSharp GPU | 1.8 ms | 9.1 us | 17.1 KB | 0.67 | worst frame 2.56 ms, p99 2.52 ms, over 561 frames; device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=AnimationTick | SkiaSharp GPU Readback | 7.9 ms | 379 us | 17.3 KB | 2.91 | worst frame 12.39 ms, p99 12.37 ms, over 192 frames; device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DataGrid | SDM new | 2.5 ms | 11.8 us | 319.2 KB | 1.00 |  |
| Case=DataGrid | SDM GPU | 2.5 ms | 14.0 us | 319.2 KB | 1.00 | CPU |
| Case=DataGrid | GDI+ | 11.2 ms | 44.4 us | 52.2 KB | 4.47 |  |
| Case=DataGrid | ProGPU | 11.1 ms | 455 us | 3.5 MB | 4.43 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DataGrid | ProGPU Readback | 31.8 ms | 188 us | 19.3 MB | 12.67 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DataGrid | SkiaSharp | 3.3 ms | 5.7 us | 81.3 KB | 1.32 |  |
| Case=DataGrid | SkiaSharp GPU | 3.4 ms | 7.7 us | 81.3 KB | 1.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DataGrid | SkiaSharp GPU Readback | 10.6 ms | 462 us | 81.5 KB | 4.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DirtyRegion | SDM new | 176 us | 446 ns | 21.9 KB | 1.00 |  |
| Case=DirtyRegion | SDM GPU | 180 us | 273 ns | 21.9 KB | 1.02 | CPU |
| Case=DirtyRegion | GDI+ | 456 us | 757 ns | 1.5 KB | 2.59 |  |
| Case=DirtyRegion | ProGPU | 1.5 ms | 31.6 us | 56.7 KB | 8.48 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DirtyRegion | ProGPU Readback | 23.3 ms | 92.7 us | 15.9 MB | 132.21 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DirtyRegion | SkiaSharp | 169 us | 616 ns | 2.8 KB | 0.96 |  |
| Case=DirtyRegion | SkiaSharp GPU | 314 us | 3.8 us | 2.8 KB | 1.78 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DirtyRegion | SkiaSharp GPU Readback | 6.3 ms | 75.2 us | 3.0 KB | 35.59 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Effects | SDM new | 4.5 ms | 43.8 us | 138.3 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM GPU | 4.4 ms | 788 ns | 138.6 KB | 0.98 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; CPU |
| Case=Effects | GDI+ | 59.0 ms | 2.6 ms | 11.5 KB | 13.04 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | ProGPU | 98.2 ms | 1.2 ms | 15.3 MB | 21.71 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Effects | ProGPU Readback | 122 ms | 734 us | 31.1 MB | 27.00 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Effects | SkiaSharp | 8.0 ms | 19.3 us | 17.3 KB | 1.78 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SkiaSharp GPU | 2.3 ms | 8.3 us | 17.1 KB | 0.51 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Effects | SkiaSharp GPU Readback | 8.0 ms | 137 us | 17.3 KB | 1.77 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=OpacityLayers | SDM new | 7.8 ms | 13.9 us | 126.6 KB | 1.00 |  |
| Case=OpacityLayers | SDM GPU | 7.9 ms | 27.5 us | 126.5 KB | 1.00 | CPU |
| Case=OpacityLayers | GDI+ | 40.1 ms | 519 us | 11.4 KB | 5.12 |  |
| Case=OpacityLayers | ProGPU | 130 ms | 4.8 ms | 2.3 MB | 16.54 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=OpacityLayers | ProGPU Readback | 134 ms | 1.6 ms | 18.2 MB | 17.10 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=OpacityLayers | SkiaSharp | 9.3 ms | 171 us | 6.0 KB | 1.19 |  |
| Case=OpacityLayers | SkiaSharp GPU | 3.3 ms | 16.8 us | 5.7 KB | 0.42 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=OpacityLayers | SkiaSharp GPU Readback | 9.6 ms | 302 us | 5.9 KB | 1.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-1080p | SDM new | 2.7 ms | 9.7 us | 118.9 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM GPU | 2.6 ms | 6.6 us | 118.9 KB | 0.98 | CPU |
| Case=WindowFrame-1080p | GDI+ | 9.6 ms | 29.0 us | 9.0 KB | 3.63 |  |
| Case=WindowFrame-1080p | ProGPU | 3.6 ms | 10.9 us | 254.0 KB | 1.36 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-1080p | ProGPU Readback | 28.5 ms | 71.1 us | 16.1 MB | 10.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-1080p | SkiaSharp | 3.6 ms | 81.6 us | 17.2 KB | 1.37 |  |
| Case=WindowFrame-1080p | SkiaSharp GPU | 1.8 ms | 10.2 us | 17.2 KB | 0.70 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-1080p | SkiaSharp GPU Readback | 8.0 ms | 177 us | 17.3 KB | 3.02 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-4K | SDM new | 8.5 ms | 29.4 us | 119.2 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM GPU | 8.6 ms | 13.9 us | 119.2 KB | 1.00 | CPU |
| Case=WindowFrame-4K | GDI+ | 28.8 ms | 129 us | 9.8 KB | 3.36 |  |
| Case=WindowFrame-4K | ProGPU | 6.0 ms | 12.6 us | 254.1 KB | 0.70 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-4K | ProGPU Readback | 72.4 ms | 89.5 us | 63.5 MB | 8.47 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-4K | SkiaSharp | 11.3 ms | 280 us | 17.4 KB | 1.32 |  |
| Case=WindowFrame-4K | SkiaSharp GPU | 3.0 ms | 35.5 us | 17.2 KB | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-4K | SkiaSharp GPU Readback | 26.1 ms | 1.1 ms | 18.1 KB | 3.05 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.25 | SDM new | 4.3 ms | 33.8 us | 123.3 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM GPU | 4.2 ms | 8.5 us | 123.3 KB | 0.99 | CPU |
| Case=WindowFrameZoom-1.25 | GDI+ | 14.4 ms | 22.2 us | 9.2 KB | 3.38 |  |
| Case=WindowFrameZoom-1.25 | ProGPU | 4.4 ms | 32.0 us | 254.1 KB | 1.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 36.5 ms | 66.3 us | 25.0 MB | 8.55 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.0 ms | 21.3 us | 17.3 KB | 1.40 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU | 2.6 ms | 38.3 us | 17.2 KB | 0.60 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU Readback | 12.3 ms | 687 us | 17.5 KB | 2.89 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.5 | SDM new | 6.0 ms | 26.5 us | 123.4 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM GPU | 6.1 ms | 20.0 us | 123.5 KB | 1.01 | CPU |
| Case=WindowFrameZoom-1.5 | GDI+ | 20.1 ms | 76.0 us | 9.4 KB | 3.34 |  |
| Case=WindowFrameZoom-1.5 | ProGPU | 5.4 ms | 31.3 us | 254.2 KB | 0.90 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 46.4 ms | 43.0 us | 35.9 MB | 7.68 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.0 ms | 11.0 us | 17.3 KB | 1.32 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU | 2.9 ms | 17.8 us | 17.2 KB | 0.48 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU Readback | 16.1 ms | 429 us | 17.5 KB | 2.66 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-2.0 | SDM new | 10.2 ms | 22.9 us | 65.7 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM GPU | 10.6 ms | 138 us | 65.7 KB | 1.04 | CPU |
| Case=WindowFrameZoom-2.0 | GDI+ | 33.8 ms | 111 us | 9.9 KB | 3.31 |  |
| Case=WindowFrameZoom-2.0 | ProGPU | 7.6 ms | 77.3 us | 254.3 KB | 0.75 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 64.8 ms | 215 us | 63.5 MB | 6.35 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.0 ms | 21.1 us | 17.5 KB | 1.17 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU | 2.6 ms | 7.3 us | 17.2 KB | 0.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU Readback | 27.1 ms | 1.3 ms | 18.1 KB | 2.65 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 116 us | 203 ns | 328 B | 1.00 |  |
| Case=Crop | SDM GPU | 125 us | 1.4 us | 328 B | 1.08 | CPU |
| Case=Crop | GDI+ | 9.0 ms | 40.2 us | 0 B | 77.47 |  |
| Case=Crop | ProGPU | 14.8 ms | 16.2 us | 10.7 MB | 127.10 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Crop | ProGPU Readback | 18.3 ms | 48.5 us | 10.7 MB | 157.43 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Crop | SkiaSharp | 733 us | 1.2 us | 184 B | 6.30 |  |
| Case=Crop | SkiaSharp GPU | 1.1 ms | 52.3 us | 1.8 KB | 9.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Crop | SkiaSharp GPU Readback | 3.0 ms | 43.3 us | 1.8 KB | 25.77 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Crop | Magick | 4.3 ms | 12.4 us | 2.2 KB | 37.12 |  |
| Case=Crop | NetVips | 710 us | 712 ns | 2.1 KB | 6.10 |  |
| Case=Resize | SDM new | 2.4 ms | 10.4 us | 1.7 MB | 1.00 |  |
| Case=Resize | SDM GPU | 2.2 ms | 2.9 us | 1.7 MB | 0.91 | CPU |
| Case=Resize | GDI+ | 16.5 ms | 54.5 us | 0 B | 6.91 |  |
| Case=Resize | ProGPU | 2.5 ms | 103 us | 689.1 KB | 1.04 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Resize | ProGPU Readback | 4.0 ms | 135 us | 2.0 MB | 1.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Resize | SkiaSharp | 3.4 ms | 14.8 us | 289 B | 1.41 |  |
| Case=Resize | SkiaSharp GPU | 1.2 ms | 20.6 us | 1.8 KB | 0.48 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Resize | SkiaSharp GPU Readback | 1.4 ms | 18.7 us | 1.8 KB | 0.58 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Resize | Magick | 60.1 ms | 1.2 ms | 4.2 KB | 25.25 |  |
| Case=Resize | NetVips | 8.0 ms | 31.1 us | 2.5 KB | 3.36 |  |
| Case=Rotate | SDM new | 9.6 ms | 15.7 us | 473.8 KB | 1.00 |  |
| Case=Rotate | SDM GPU | 9.0 ms | 86.0 us | 461.3 KB | 0.93 | CPU |
| Case=Rotate | GDI+ | 42.7 ms | 125 us | 0 B | 4.45 |  |
| Case=Rotate | ProGPU | 17.8 ms | 37.0 us | 22.2 MB | 1.86 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate | ProGPU Readback | 53.0 ms | 175 us | 66.7 MB | 5.51 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate | SkiaSharp | 23.0 ms | 22.4 us | 0 B | 2.40 |  |
| Case=Rotate | SkiaSharp GPU | 1.3 ms | 16.1 us | 1.8 KB | 0.13 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate | SkiaSharp GPU Readback | 18.3 ms | 894 us | 2.2 KB | 1.91 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate | Magick | 1.62 s | 5.2 ms | 0 B | 168.94 |  |
| Case=Rotate | NetVips | 61.2 ms | 710 us | 4.8 KB | 6.37 |  |
| Case=Skew | SDM new | 7.2 ms | 18.0 us | 458.5 KB | 1.00 |  |
| Case=Skew | SDM GPU | 6.4 ms | 7.9 us | 455.6 KB | 0.89 | CPU |
| Case=Skew | GDI+ | 41.5 ms | 868 us | 0 B | 5.79 |  |
| Case=Skew | ProGPU | 18.3 ms | 829 us | 16.8 MB | 2.56 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Skew | ProGPU Readback | 42.1 ms | 110 us | 50.3 MB | 5.88 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Skew | SkiaSharp | 19.9 ms | 10.9 us | 0 B | 2.78 |  |
| Case=Skew | SkiaSharp GPU | 1.2 ms | 43.2 us | 1.8 KB | 0.17 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Skew | SkiaSharp GPU Readback | 14.9 ms | 434 us | 2.1 KB | 2.08 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Skew | Magick | 732 ms | 560 us | 0 B | 102.20 |  |
| Case=Skew | NetVips | 53.1 ms | 428 us | 3.3 KB | 7.42 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 3.5 ms | 50.6 us | 10.0 KB | 1.00 |  |
| Case=Blur-1080p | SDM GPU | 3.5 ms | 50.0 us | 10.3 KB | 1.01 | CPU |
| Case=Blur-1080p | SkiaSharp | 26.0 ms | 225 us | 0 B | 7.43 |  |
| Case=Blur-1080p | SkiaSharp GPU | 1.6 ms | 94.4 us | 296 B | 0.46 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-1080p | SkiaSharp GPU Readback | 7.9 ms | 71.4 us | 506 B | 2.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-4K | SDM new | 14.1 ms | 42.6 us | 10.7 KB | 1.00 |  |
| Case=Blur-4K | SDM GPU | 14.0 ms | 8.8 us | 11.0 KB | 1.00 | CPU |
| Case=Blur-4K | SkiaSharp | 133 ms | 76.5 us | 0 B | 9.42 |  |
| Case=Blur-4K | SkiaSharp GPU | 3.4 ms | 9.5 us | 429 B | 0.24 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-4K | SkiaSharp GPU Readback | 23.1 ms | 20.0 us | 0 B | 1.64 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-1080p | SDM new | 5.6 ms | 14.2 us | 1.8 MB | 1.00 |  |
| Case=Enlarge-1080p | SDM GPU | 5.6 ms | 5.6 us | 1.8 MB | 1.00 | CPU |
| Case=Enlarge-1080p | GDI+ | 17.9 ms | 142 us | 0 B | 3.21 |  |
| Case=Enlarge-1080p | ProGPU | 5.9 ms | 7.4 us | 984 B | 1.06 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-1080p | ProGPU Readback | 29.7 ms | 1.1 ms | 15.8 MB | 5.32 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-1080p | SkiaSharp | 38.3 ms | 126 us | 0 B | 6.86 |  |
| Case=Enlarge-1080p | SkiaSharp GPU | 2.0 ms | 10.2 us | 164 B | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-1080p | SkiaSharp GPU Readback | 7.3 ms | 82.1 us | 0 B | 1.31 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-4K | SDM new | 24.8 ms | 53.3 us | 3.5 MB | 1.00 |  |
| Case=Enlarge-4K | SDM GPU | 25.1 ms | 56.0 us | 3.5 MB | 1.01 | CPU |
| Case=Enlarge-4K | GDI+ | 69.2 ms | 75.7 us | 0 B | 2.79 |  |
| Case=Enlarge-4K | ProGPU | 21.0 ms | 19.3 us | 1.6 KB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-4K | ProGPU Readback | 75.1 ms | 104 us | 63.3 MB | 3.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-4K | SkiaSharp | 153 ms | 588 us | 0 B | 6.17 |  |
| Case=Enlarge-4K | SkiaSharp GPU | 5.7 ms | 5.4 us | 0 B | 0.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-4K | SkiaSharp GPU Readback | 23.6 ms | 18.4 us | 0 B | 0.95 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-1080p | SDM new | 7.0 ms | 4.7 us | 402.9 KB | 1.00 |  |
| Case=Rotate-1080p | SDM GPU | 7.0 ms | 1.2 us | 402.9 KB | 1.00 | CPU |
| Case=Rotate-1080p | GDI+ | 96.9 ms | 735 us | 0 B | 13.78 |  |
| Case=Rotate-1080p | ProGPU | 5.6 ms | 104 us | 1.1 KB | 0.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-1080p | ProGPU Readback | 29.4 ms | 1.6 ms | 15.8 MB | 4.19 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-1080p | SkiaSharp | 41.8 ms | 545 us | 0 B | 5.96 |  |
| Case=Rotate-1080p | SkiaSharp GPU | 1.8 ms | 4.0 us | 176 B | 0.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-1080p | SkiaSharp GPU Readback | 7.3 ms | 138 us | 0 B | 1.05 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-4K | SDM new | 28.5 ms | 11.3 us | 678.0 KB | 1.00 |  |
| Case=Rotate-4K | SDM GPU | 30.2 ms | 631 us | 678.0 KB | 1.06 | CPU |
| Case=Rotate-4K | GDI+ | 376 ms | 81.6 us | 0 B | 13.20 |  |
| Case=Rotate-4K | ProGPU | 20.6 ms | 25.5 us | 1.7 KB | 0.72 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-4K | ProGPU Readback | 93.4 ms | 164 us | 63.3 MB | 3.28 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-4K | SkiaSharp | 159 ms | 433 us | 0 B | 5.57 |  |
| Case=Rotate-4K | SkiaSharp GPU | 5.7 ms | 10.1 us | 0 B | 0.20 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-4K | SkiaSharp GPU Readback | 23.7 ms | 299 us | 0 B | 0.83 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-1080p | SDM new | 6.9 ms | 4.1 us | 12.9 KB | 1.00 |  |
| Case=Shadow-1080p | SDM GPU | 6.9 ms | 13.6 us | 13.0 KB | 1.00 | CPU |
| Case=Shadow-1080p | SkiaSharp | 23.2 ms | 53.1 us | 0 B | 3.39 |  |
| Case=Shadow-1080p | SkiaSharp GPU | 1.6 ms | 17.9 us | 163 B | 0.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-1080p | SkiaSharp GPU Readback | 7.2 ms | 3.9 us | 0 B | 1.05 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-4K | SDM new | 28.7 ms | 53.3 us | 14.3 KB | 1.00 |  |
| Case=Shadow-4K | SDM GPU | 28.8 ms | 44.7 us | 14.2 KB | 1.00 | CPU |
| Case=Shadow-4K | SkiaSharp | 121 ms | 273 us | 0 B | 4.20 |  |
| Case=Shadow-4K | SkiaSharp GPU | 3.4 ms | 37.2 us | 0 B | 0.12 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-4K | SkiaSharp GPU Readback | 23.1 ms | 37.0 us | 0 B | 0.81 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 2.7 ms | 29.4 us | 319.1 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SDM GPU | 2.8 ms | 60.6 us | 319.1 KB | 1.03 | CPU |
| Workers=1, Workload=DataGrid | GDI+ | 11.3 ms | 28.4 us | 51.9 KB | 4.19 |  |
| Workers=1, Workload=DataGrid | ProGPU | 20.9 ms | 288 us | 3.5 MB | 7.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DataGrid | ProGPU Readback | 30.2 ms | 248 us | 19.3 MB | 11.19 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DataGrid | SkiaSharp | 3.5 ms | 11.8 us | 81.3 KB | 1.29 |  |
| Workers=1, Workload=DataGrid | SkiaSharp GPU | 3.6 ms | 67.8 us | 81.3 KB | 1.33 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DataGrid | SkiaSharp GPU Readback | 10.4 ms | 267 us | 81.5 KB | 3.86 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DrawScene | SDM new | 3.1 ms | 1.7 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM GPU | 3.1 ms | 19.2 us | 0 B | 1.00 | CPU |
| Workers=1, Workload=DrawScene | GDI+ | 8.1 ms | 15.8 us | 0 B | 2.62 |  |
| Workers=1, Workload=DrawScene | ProGPU | 2.5 ms | 33.2 us | 236.3 KB | 0.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DrawScene | ProGPU Readback | 7.6 ms | 156 us | 3.9 MB | 2.47 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DrawScene | SkiaSharp | 6.5 ms | 66.4 us | 8.5 KB | 2.10 |  |
| Workers=1, Workload=DrawScene | SkiaSharp GPU | 4.1 ms | 19.3 us | 8.4 KB | 1.33 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DrawScene | SkiaSharp GPU Readback | 5.1 ms | 43.1 us | 8.4 KB | 1.66 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=Effects | SDM new | 4.7 ms | 48.5 us | 138.3 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM GPU | 4.6 ms | 7.2 us | 138.7 KB | 0.98 | CPU |
| Workers=1, Workload=Effects | GDI+ | 62.2 ms | 1.6 ms | 11.5 KB | 13.20 |  |
| Workers=1, Workload=Effects | ProGPU | 90.9 ms | 3.9 ms | 15.3 MB | 19.30 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=Effects | ProGPU Readback | 119 ms | 477 us | 31.1 MB | 25.26 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=Effects | SkiaSharp | 8.3 ms | 18.3 us | 17.3 KB | 1.76 |  |
| Workers=1, Workload=Effects | SkiaSharp GPU | 3.0 ms | 21.3 us | 17.1 KB | 0.65 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=Effects | SkiaSharp GPU Readback | 9.0 ms | 329 us | 17.3 KB | 1.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=LoadResizeSave | SDM new | 30.4 ms | 102 us | 436.7 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 30.1 ms | 192 us | 436.8 KB | 0.99 | CPU |
| Workers=1, Workload=LoadResizeSave | GDI+ | 73.1 ms | 443 us | 0 B | 2.41 |  |
| Workers=1, Workload=LoadResizeSave | ProGPU | 157 ms | 391 us | 57.4 MB | 5.16 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 160 ms | 704 us | 57.4 MB | 5.26 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 64.1 ms | 332 us | 4.8 KB | 2.11 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 8.0 ms | 20.2 us | 126.3 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM GPU | 7.9 ms | 7.4 us | 126.6 KB | 0.99 | CPU |
| Workers=1, Workload=OpacityLayers | GDI+ | 39.8 ms | 45.5 us | 11.4 KB | 4.95 |  |
| Workers=1, Workload=OpacityLayers | ProGPU | 130 ms | 866 us | 2.3 MB | 16.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 141 ms | 3.3 ms | 18.2 MB | 17.61 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 9.4 ms | 65.7 us | 6.0 KB | 1.17 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU | 3.5 ms | 43.4 us | 5.7 KB | 0.44 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU Readback | 10.1 ms | 268 us | 5.9 KB | 1.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame | SDM new | 2.9 ms | 23.4 us | 118.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM GPU | 2.9 ms | 11.5 us | 118.9 KB | 1.03 | CPU |
| Workers=1, Workload=WindowFrame | GDI+ | 9.9 ms | 4.0 us | 9.0 KB | 3.47 |  |
| Workers=1, Workload=WindowFrame | ProGPU | 3.9 ms | 80.2 us | 254.0 KB | 1.37 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 28.4 ms | 160 us | 16.1 MB | 9.94 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.7 ms | 57.6 us | 17.2 KB | 1.28 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU | 2.6 ms | 35.3 us | 17.2 KB | 0.91 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU Readback | 8.3 ms | 178 us | 17.3 KB | 2.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.9 ms | 38.8 us | 119.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM GPU | 8.9 ms | 25.1 us | 119.2 KB | 1.01 | CPU |
| Workers=1, Workload=WindowFrame4K | GDI+ | 29.3 ms | 50.4 us | 9.8 KB | 3.30 |  |
| Workers=1, Workload=WindowFrame4K | ProGPU | 6.1 ms | 16.8 us | 254.1 KB | 0.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 72.4 ms | 68.6 us | 63.5 MB | 8.15 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 11.8 ms | 35.9 us | 17.5 KB | 1.33 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU | 3.1 ms | 25.6 us | 17.2 KB | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU Readback | 28.3 ms | 165 us | 18.1 KB | 3.19 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 10.5 ms | 31.2 us | 65.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM GPU | 10.4 ms | 25.9 us | 65.7 KB | 1.00 | CPU |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 34.1 ms | 11.6 us | 9.9 KB | 3.25 |  |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 7.6 ms | 12.8 us | 254.3 KB | 0.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 64.9 ms | 196 us | 63.5 MB | 6.18 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 13.5 ms | 47.0 us | 17.5 KB | 1.28 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU | 2.7 ms | 14.3 us | 17.2 KB | 0.25 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 27.4 ms | 1.1 ms | 18.1 KB | 2.61 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=DataGrid | SDM new | 29.2 ms | 377 us | 5.0 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM GPU | 28.8 ms | 252 us | 5.0 MB | 0.98 | CPU |
| Workers=16, Workload=DataGrid | GDI+ | 241 ms | 1.3 ms | 834.5 KB | 8.23 |  |
| Workers=16, Workload=DataGrid | ProGPU | 84.0 ms | 18.1 ms | 55.4 MB | 2.88 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=DataGrid | ProGPU Readback | 112 ms | 5.2 ms | 308.5 MB | 3.82 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=DataGrid | SkiaSharp | 210 ms | 1000 us | 1.3 MB | 7.17 |  |
| Workers=16, Workload=DataGrid | SkiaSharp GPU | 273 ms | 1.6 ms | 1.3 MB | 9.33 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=DataGrid | SkiaSharp GPU Readback | 304 ms | 1.8 ms | 1.3 MB | 10.39 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=Effects | SDM new | 40.3 ms | 147 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM GPU | 39.8 ms | 63.5 us | 2.0 MB | 0.99 | CPU |
| Workers=16, Workload=Effects | GDI+ | 263 ms | 6.1 ms | 152.7 KB | 6.53 |  |
| Workers=16, Workload=Effects | ProGPU | 446 ms | 12.9 ms | 244.1 MB | 11.07 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=Effects | ProGPU Readback | 483 ms | 16.0 ms | 497.2 MB | 12.00 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=Effects | SkiaSharp | 77.5 ms | 479 us | 275.6 KB | 1.92 |  |
| Workers=16, Workload=Effects | SkiaSharp GPU | 84.2 ms | 128 us | 275.3 KB | 2.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=Effects | SkiaSharp GPU Readback | 111 ms | 2.6 ms | 278.0 KB | 2.76 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=OpacityLayers | SDM new | 60.2 ms | 196 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM GPU | 60.8 ms | 204 us | 2.0 MB | 1.01 | CPU |
| Workers=16, Workload=OpacityLayers | GDI+ | 561 ms | 484 us | 168.0 KB | 9.31 |  |
| Workers=16, Workload=OpacityLayers | ProGPU | 1.88 s | 27.7 ms | 37.2 MB | 31.28 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 2.07 s | 3.9 ms | 290.5 MB | 34.32 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 47.8 ms | 450 us | 91.1 KB | 0.79 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU | 44.5 ms | 218 us | 91.9 KB | 0.74 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU Readback | 96.1 ms | 1.6 ms | 93.9 KB | 1.60 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame | SDM new | 32.3 ms | 22.0 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM GPU | 32.3 ms | 62.3 us | 1.9 MB | 1.00 | CPU |
| Workers=16, Workload=WindowFrame | GDI+ | 194 ms | 4.8 ms | 143.3 KB | 6.02 |  |
| Workers=16, Workload=WindowFrame | ProGPU | 44.4 ms | 2.0 ms | 4.0 MB | 1.38 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 97.4 ms | 2.6 ms | 257.1 MB | 3.02 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame | SkiaSharp | 61.0 ms | 593 us | 276.0 KB | 1.89 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU | 77.5 ms | 200 us | 275.7 KB | 2.40 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU Readback | 103 ms | 1.4 ms | 277.6 KB | 3.19 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame4K | SDM new | 112 ms | 98.1 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM GPU | 112 ms | 97.0 us | 1.9 MB | 1.00 | CPU |
| Workers=16, Workload=WindowFrame4K | GDI+ | 512 ms | 6.2 ms | 142.6 KB | 4.58 |  |
| Workers=16, Workload=WindowFrame4K | ProGPU | 80.8 ms | 1.8 ms | 4.0 MB | 0.72 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 304 ms | 3.1 ms | 1016.5 MB | 2.72 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 110 ms | 527 us | 278.3 KB | 0.99 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU | 95.1 ms | 331 us | 275.7 KB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU Readback | 244 ms | 1.2 ms | 278.3 KB | 2.18 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 129 ms | 479 us | 1.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM GPU | 128 ms | 263 us | 1.0 MB | 0.99 | CPU |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 598 ms | 1.6 ms | 144.5 KB | 4.64 |  |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 113 ms | 2.1 ms | 4.0 MB | 0.87 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 308 ms | 3.2 ms | 1016.5 MB | 2.39 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 111 ms | 1.2 ms | 278.3 KB | 0.86 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU | 108 ms | 282 us | 277.6 KB | 0.83 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 269 ms | 2.0 ms | 277.6 KB | 2.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DataGrid | SDM new | 3.9 ms | 8.5 us | 638.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM GPU | 3.8 ms | 12.2 us | 638.2 KB | 1.00 | CPU |
| Workers=2, Workload=DataGrid | GDI+ | 28.7 ms | 28.7 us | 104.9 KB | 7.44 |  |
| Workers=2, Workload=DataGrid | ProGPU | 15.1 ms | 961 us | 6.9 MB | 3.91 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DataGrid | ProGPU Readback | 41.7 ms | 378 us | 38.6 MB | 10.81 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DataGrid | SkiaSharp | 6.2 ms | 16.3 us | 162.7 KB | 1.61 |  |
| Workers=2, Workload=DataGrid | SkiaSharp GPU | 12.8 ms | 206 us | 162.8 KB | 3.32 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DataGrid | SkiaSharp GPU Readback | 27.3 ms | 194 us | 163.1 KB | 7.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DrawScene | SDM new | 3.3 ms | 4.5 us | 0 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM GPU | 3.2 ms | 4.7 us | 0 B | 0.97 | CPU |
| Workers=2, Workload=DrawScene | GDI+ | 18.4 ms | 9.6 us | 0 B | 5.63 |  |
| Workers=2, Workload=DrawScene | ProGPU | 4.2 ms | 55.5 us | 472.6 KB | 1.28 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DrawScene | ProGPU Readback | 10.7 ms | 432 us | 7.8 MB | 3.29 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DrawScene | SkiaSharp | 6.4 ms | 9.6 us | 16.8 KB | 1.97 |  |
| Workers=2, Workload=DrawScene | SkiaSharp GPU | 4.6 ms | 41.4 us | 16.7 KB | 1.43 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DrawScene | SkiaSharp GPU Readback | 6.5 ms | 123 us | 16.7 KB | 1.98 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=Effects | SDM new | 6.9 ms | 7.5 us | 269.6 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM GPU | 6.9 ms | 4.8 us | 269.4 KB | 1.00 | CPU |
| Workers=2, Workload=Effects | GDI+ | 65.7 ms | 187 us | 20.8 KB | 9.54 |  |
| Workers=2, Workload=Effects | ProGPU | 120 ms | 482 us | 30.5 MB | 17.37 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=Effects | ProGPU Readback | 144 ms | 1.4 ms | 62.2 MB | 20.93 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=Effects | SkiaSharp | 9.4 ms | 16.0 us | 34.4 KB | 1.37 |  |
| Workers=2, Workload=Effects | SkiaSharp GPU | 4.2 ms | 13.3 us | 34.1 KB | 0.61 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=Effects | SkiaSharp GPU Readback | 12.9 ms | 678 us | 34.4 KB | 1.87 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=LoadResizeSave | SDM new | 31.2 ms | 93.4 us | 871.9 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM GPU | 31.5 ms | 212 us | 871.9 KB | 1.01 | CPU |
| Workers=2, Workload=LoadResizeSave | GDI+ | 114 ms | 390 us | 0 B | 3.66 |  |
| Workers=2, Workload=LoadResizeSave | ProGPU | 178 ms | 1.6 ms | 114.8 MB | 5.71 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 174 ms | 327 us | 114.8 MB | 5.58 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 65.4 ms | 209 us | 7.2 KB | 2.09 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 10.0 ms | 73.4 us | 252.0 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM GPU | 10.1 ms | 38.1 us | 252.0 KB | 1.02 | CPU |
| Workers=2, Workload=OpacityLayers | GDI+ | 74.0 ms | 724 us | 20.4 KB | 7.42 |  |
| Workers=2, Workload=OpacityLayers | ProGPU | 232 ms | 12.0 ms | 4.6 MB | 23.22 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 235 ms | 8.4 ms | 36.3 MB | 23.58 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 11.5 ms | 91.6 us | 11.3 KB | 1.15 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU | 4.8 ms | 95.9 us | 11.3 KB | 0.48 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU Readback | 13.8 ms | 502 us | 11.6 KB | 1.38 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame | SDM new | 3.9 ms | 16.5 us | 237.8 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM GPU | 3.9 ms | 22.6 us | 237.8 KB | 1.01 | CPU |
| Workers=2, Workload=WindowFrame | GDI+ | 23.1 ms | 123 us | 18.1 KB | 5.91 |  |
| Workers=2, Workload=WindowFrame | ProGPU | 6.4 ms | 117 us | 507.9 KB | 1.64 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 32.1 ms | 814 us | 32.1 MB | 8.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame | SkiaSharp | 4.5 ms | 16.4 us | 34.4 KB | 1.14 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU | 3.8 ms | 110 us | 34.3 KB | 0.96 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU Readback | 12.6 ms | 580 us | 34.5 KB | 3.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame4K | SDM new | 13.7 ms | 11.1 us | 238.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM GPU | 13.6 ms | 53.3 us | 238.2 KB | 0.99 | CPU |
| Workers=2, Workload=WindowFrame4K | GDI+ | 61.3 ms | 109 us | 19.3 KB | 4.46 |  |
| Workers=2, Workload=WindowFrame4K | ProGPU | 10.1 ms | 6.7 us | 508.2 KB | 0.74 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 74.5 ms | 747 us | 127.1 MB | 5.42 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 13.4 ms | 73.4 us | 34.7 KB | 0.98 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU | 3.5 ms | 50.7 us | 34.4 KB | 0.25 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU Readback | 31.3 ms | 77.4 us | 35.3 KB | 2.27 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 15.9 ms | 34.8 us | 131.0 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM GPU | 15.6 ms | 16.4 us | 131.0 KB | 0.98 | CPU |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 72.9 ms | 402 us | 19.8 KB | 4.58 |  |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 14.0 ms | 55.8 us | 508.6 KB | 0.88 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 82.2 ms | 95.9 us | 127.1 MB | 5.17 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 15.4 ms | 85.8 us | 34.7 KB | 0.97 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU | 4.2 ms | 10.7 us | 34.4 KB | 0.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 32.6 ms | 106 us | 35.3 KB | 2.05 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DataGrid | SDM new | 6.6 ms | 8.7 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM GPU | 6.6 ms | 11.9 us | 1.2 MB | 1.01 | CPU |
| Workers=4, Workload=DataGrid | GDI+ | 59.4 ms | 234 us | 209.8 KB | 9.02 |  |
| Workers=4, Workload=DataGrid | ProGPU | 25.2 ms | 2.4 ms | 13.8 MB | 3.83 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DataGrid | ProGPU Readback | 50.9 ms | 1.2 ms | 77.1 MB | 7.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DataGrid | SkiaSharp | 52.0 ms | 124 us | 326.1 KB | 7.91 |  |
| Workers=4, Workload=DataGrid | SkiaSharp GPU | 59.8 ms | 89.3 us | 326.0 KB | 9.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DataGrid | SkiaSharp GPU Readback | 68.8 ms | 659 us | 326.9 KB | 10.45 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DrawScene | SDM new | 3.3 ms | 1.0 us | 0 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM GPU | 3.3 ms | 701 ns | 0 B | 1.00 | CPU |
| Workers=4, Workload=DrawScene | GDI+ | 38.3 ms | 73.2 us | 0 B | 11.53 |  |
| Workers=4, Workload=DrawScene | ProGPU | 7.8 ms | 79.2 us | 945.3 KB | 2.36 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DrawScene | ProGPU Readback | 14.5 ms | 204 us | 15.6 MB | 4.37 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.9 ms | 34.7 us | 33.3 KB | 2.08 |  |
| Workers=4, Workload=DrawScene | SkiaSharp GPU | 4.6 ms | 79.6 us | 33.3 KB | 1.37 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DrawScene | SkiaSharp GPU Readback | 8.1 ms | 112 us | 33.4 KB | 2.45 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=Effects | SDM new | 11.0 ms | 17.7 us | 529.2 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM GPU | 11.1 ms | 8.3 us | 528.4 KB | 1.01 | CPU |
| Workers=4, Workload=Effects | GDI+ | 86.6 ms | 470 us | 39.3 KB | 7.85 |  |
| Workers=4, Workload=Effects | ProGPU | 157 ms | 4.8 ms | 61.0 MB | 14.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=Effects | ProGPU Readback | 190 ms | 6.3 ms | 124.3 MB | 17.20 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=Effects | SkiaSharp | 19.6 ms | 88.4 us | 68.7 KB | 1.78 |  |
| Workers=4, Workload=Effects | SkiaSharp GPU | 23.8 ms | 63.9 us | 68.8 KB | 2.16 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=Effects | SkiaSharp GPU Readback | 33.9 ms | 766 us | 69.2 KB | 3.07 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=LoadResizeSave | SDM new | 33.3 ms | 93.9 us | 1.7 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM GPU | 32.7 ms | 54.3 us | 1.7 MB | 0.98 | CPU |
| Workers=4, Workload=LoadResizeSave | GDI+ | 199 ms | 785 us | 0 B | 5.97 |  |
| Workers=4, Workload=LoadResizeSave | ProGPU | 227 ms | 2.7 ms | 229.6 MB | 6.82 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 223 ms | 1.5 ms | 229.6 MB | 6.71 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 68.7 ms | 53.3 us | 12.2 KB | 2.06 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 14.5 ms | 43.4 us | 504.7 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM GPU | 14.7 ms | 27.6 us | 504.6 KB | 1.01 | CPU |
| Workers=4, Workload=OpacityLayers | GDI+ | 144 ms | 957 us | 44.8 KB | 9.90 |  |
| Workers=4, Workload=OpacityLayers | ProGPU | 459 ms | 12.2 ms | 9.3 MB | 31.59 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 519 ms | 4.2 ms | 72.6 MB | 35.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 14.1 ms | 129 us | 22.9 KB | 0.97 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU | 9.8 ms | 18.7 us | 22.9 KB | 0.68 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU Readback | 25.1 ms | 955 us | 23.5 KB | 1.73 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame | SDM new | 7.3 ms | 14.3 us | 475.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM GPU | 7.4 ms | 20.1 us | 475.4 KB | 1.01 | CPU |
| Workers=4, Workload=WindowFrame | GDI+ | 46.1 ms | 51.1 us | 35.8 KB | 6.28 |  |
| Workers=4, Workload=WindowFrame | ProGPU | 11.0 ms | 111 us | 1016.0 KB | 1.50 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 36.7 ms | 756 us | 64.3 MB | 4.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame | SkiaSharp | 13.9 ms | 152 us | 68.8 KB | 1.89 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU | 20.0 ms | 152 us | 69.0 KB | 2.72 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU Readback | 31.3 ms | 1.2 ms | 69.4 KB | 4.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame4K | SDM new | 26.6 ms | 29.9 us | 476.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM GPU | 26.9 ms | 73.7 us | 476.6 KB | 1.01 | CPU |
| Workers=4, Workload=WindowFrame4K | GDI+ | 126 ms | 82.2 us | 38.6 KB | 4.72 |  |
| Workers=4, Workload=WindowFrame4K | ProGPU | 19.9 ms | 444 us | 1016.5 KB | 0.75 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 107 ms | 727 us | 254.1 MB | 4.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 26.6 ms | 349 us | 69.1 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU | 27.5 ms | 93.8 us | 69.1 KB | 1.03 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU Readback | 63.1 ms | 365 us | 70.7 KB | 2.37 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 30.0 ms | 77.4 us | 262.4 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM GPU | 30.3 ms | 62.5 us | 262.4 KB | 1.01 | CPU |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 147 ms | 605 us | 39.5 KB | 4.90 |  |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 28.7 ms | 1.1 ms | 1017.5 KB | 0.96 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 108 ms | 859 us | 254.1 MB | 3.61 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 26.7 ms | 236 us | 69.2 KB | 0.89 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU | 28.6 ms | 892 us | 69.4 KB | 0.95 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 62.7 ms | 120 us | 70.4 KB | 2.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=DataGrid | SDM new | 14.5 ms | 55.9 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM GPU | 14.4 ms | 137 us | 2.5 MB | 0.99 | CPU |
| Workers=8, Workload=DataGrid | GDI+ | 115 ms | 141 us | 419.5 KB | 7.93 |  |
| Workers=8, Workload=DataGrid | ProGPU | 44.7 ms | 2.5 ms | 27.7 MB | 3.09 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=DataGrid | ProGPU Readback | 72.3 ms | 5.2 ms | 154.2 MB | 4.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=DataGrid | SkiaSharp | 104 ms | 695 us | 654.5 KB | 7.17 |  |
| Workers=8, Workload=DataGrid | SkiaSharp GPU | 138 ms | 277 us | 653.9 KB | 9.55 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=DataGrid | SkiaSharp GPU Readback | 151 ms | 3.0 ms | 653.9 KB | 10.43 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=Effects | SDM new | 20.0 ms | 47.6 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | SDM GPU | 20.3 ms | 55.4 us | 1.0 MB | 1.01 | CPU |
| Workers=8, Workload=Effects | GDI+ | 140 ms | 811 us | 78.6 KB | 7.01 |  |
| Workers=8, Workload=Effects | ProGPU | 261 ms | 13.7 ms | 122.0 MB | 13.05 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=Effects | ProGPU Readback | 274 ms | 20.4 ms | 248.6 MB | 13.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=Effects | SkiaSharp | 38.8 ms | 814 us | 137.6 KB | 1.94 |  |
| Workers=8, Workload=Effects | SkiaSharp GPU | 45.8 ms | 174 us | 137.4 KB | 2.29 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=Effects | SkiaSharp GPU Readback | 61.8 ms | 208 us | 138.6 KB | 3.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=OpacityLayers | SDM new | 28.9 ms | 139 us | 1009.7 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM GPU | 28.8 ms | 193 us | 1009.7 KB | 1.00 | CPU |
| Workers=8, Workload=OpacityLayers | GDI+ | 283 ms | 1.4 ms | 86.3 KB | 9.80 |  |
| Workers=8, Workload=OpacityLayers | ProGPU | 949 ms | 5.9 ms | 18.6 MB | 32.86 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 1.03 s | 5.8 ms | 145.3 MB | 35.70 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 23.9 ms | 137 us | 45.8 KB | 0.83 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU | 23.2 ms | 703 us | 46.0 KB | 0.80 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU Readback | 42.1 ms | 546 us | 46.0 KB | 1.46 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame | SDM new | 15.4 ms | 9.4 us | 951.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM GPU | 15.2 ms | 54.4 us | 951.1 KB | 0.99 | CPU |
| Workers=8, Workload=WindowFrame | GDI+ | 94.7 ms | 359 us | 71.6 KB | 6.13 |  |
| Workers=8, Workload=WindowFrame | ProGPU | 22.5 ms | 995 us | 2.0 MB | 1.46 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 58.1 ms | 500 us | 128.6 MB | 3.76 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame | SkiaSharp | 28.7 ms | 99.1 us | 138.0 KB | 1.86 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU | 42.0 ms | 89.2 us | 137.8 KB | 2.72 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU Readback | 56.5 ms | 567 us | 137.8 KB | 3.66 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame4K | SDM new | 54.3 ms | 92.1 us | 952.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM GPU | 53.7 ms | 131 us | 952.0 KB | 0.99 | CPU |
| Workers=8, Workload=WindowFrame4K | GDI+ | 257 ms | 3.3 ms | 73.9 KB | 4.73 |  |
| Workers=8, Workload=WindowFrame4K | ProGPU | 43.8 ms | 2.5 ms | 2.0 MB | 0.81 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 164 ms | 4.8 ms | 508.3 MB | 3.01 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 49.1 ms | 1.4 ms | 138.0 KB | 0.90 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU | 51.6 ms | 172 us | 137.8 KB | 0.95 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU Readback | 120 ms | 1.1 ms | 140.8 KB | 2.21 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 62.2 ms | 65.9 us | 524.8 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM GPU | 61.7 ms | 119 us | 524.8 KB | 0.99 | CPU |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 297 ms | 353 us | 74.5 KB | 4.78 |  |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 52.8 ms | 74.5 us | 2.0 MB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 193 ms | 17.1 ms | 508.3 MB | 3.10 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 51.8 ms | 303 us | 138.0 KB | 0.83 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU | 57.3 ms | 58.2 us | 137.8 KB | 0.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 124 ms | 1.9 ms | 140.8 KB | 2.00 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 371 | 519 | 608 | 1.40x | 1.64x | 319.1 KB | 319.2 KB | 1.00x |  |
| DataGrid | SDM GPU | 359 | 521 | 603 | 1.45x | 1.68x | 319.1 KB | 319.2 KB | 0.99x | CPU |
| DataGrid | GDI+ | 88.6 | 69.7 | 67.4 | 0.79x | 0.76x | 51.9 KB | 52.4 KB | 0.11x |  |
| DataGrid | ProGPU | 47.8 | 133 | 159 | 2.78x | 3.32x | 3.5 MB | 3.5 MB | 0.26x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DataGrid | ProGPU Readback | 33.2 | 48.0 | 78.6 | 1.45x | 2.37x | 19.3 MB | 19.3 MB | 0.13x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DataGrid | SkiaSharp | 287 | 323 | 76.9 | 1.13x | 0.27x | 81.3 KB | 81.5 KB | 0.13x |  |
| DataGrid | SkiaSharp GPU | 279 | 156 | 66.9 | 0.56x | 0.24x | 81.3 KB | 81.5 KB | 0.11x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DataGrid | SkiaSharp GPU Readback | 96.0 | 73.1 | 58.1 | 0.76x | 0.61x | 81.5 KB | 81.7 KB | 0.10x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DrawScene | SDM new | 324 | 614 | 1204 | 1.89x | 3.71x | 0 B | 0 B | 1.00x |  |
| DrawScene | SDM GPU | 323 | 632 | 1200 | 1.95x | 3.71x | 0 B | 0 B | 1.00x | CPU |
| DrawScene | GDI+ | 124 | 109 | 104 | 0.88x | 0.84x | 0 B | 0 B | 0.09x |  |
| DrawScene | ProGPU | 408 | 479 | 510 | 1.17x | 1.25x | 236.3 KB | 236.3 KB | 0.42x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DrawScene | ProGPU Readback | 131 | 187 | 276 | 1.42x | 2.10x | 3.9 MB | 3.9 MB | 0.23x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DrawScene | SkiaSharp | 155 | 312 | 578 | 2.02x | 3.74x | 8.5 KB | 8.3 KB | 0.48x |  |
| DrawScene | SkiaSharp GPU | 244 | 431 | 876 | 1.76x | 3.59x | 8.4 KB | 8.3 KB | 0.73x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DrawScene | SkiaSharp GPU Readback | 196 | 309 | 491 | 1.58x | 2.51x | 8.4 KB | 8.3 KB | 0.41x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Effects | SDM new | 212 | 290 | 363 | 1.37x | 1.71x | 138.3 KB | 132.3 KB | 1.00x |  |
| Effects | SDM GPU | 216 | 289 | 360 | 1.34x | 1.67x | 138.7 KB | 132.1 KB | 0.99x | CPU |
| Effects | GDI+ | 16.1 | 30.4 | 46.2 | 1.89x | 2.87x | 11.5 KB | 9.8 KB | 0.13x |  |
| Effects | ProGPU | 11.0 | 16.7 | 25.5 | 1.52x | 2.32x | 15.3 MB | 15.3 MB | 0.07x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Effects | ProGPU Readback | 8.4 | 13.9 | 21.1 | 1.65x | 2.51x | 31.1 MB | 31.1 MB | 0.06x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Effects | SkiaSharp | 120 | 212 | 204 | 1.77x | 1.69x | 17.3 KB | 17.2 KB | 0.56x |  |
| Effects | SkiaSharp GPU | 328 | 476 | 168 | 1.45x | 0.51x | 17.1 KB | 17.2 KB | 0.46x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Effects | SkiaSharp GPU Readback | 111 | 155 | 118 | 1.40x | 1.07x | 17.3 KB | 17.3 KB | 0.33x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| LoadResizeSave | SDM new | 32.9 | 64.0 | 120 | 1.95x | 3.66x | 436.7 KB | 435.5 KB | 1.00x |  |
| LoadResizeSave | SDM GPU | 33.3 | 63.5 | 122 | 1.91x | 3.67x | 436.8 KB | 435.5 KB | 1.02x | CPU |
| LoadResizeSave | GDI+ | 13.7 | 17.5 | 20.1 | 1.28x | 1.47x | 0 B | 0 B | 0.17x |  |
| LoadResizeSave | ProGPU | 6.4 | 11.2 | 17.6 | 1.76x | 2.77x | 57.4 MB | 57.4 MB | 0.15x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| LoadResizeSave | ProGPU Readback | 6.3 | 11.5 | 17.9 | 1.83x | 2.87x | 57.4 MB | 57.4 MB | 0.15x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| LoadResizeSave | SkiaSharp | 15.6 | 30.6 | 58.2 | 1.96x | 3.73x | 4.8 KB | 3.0 KB | 0.48x |  |
| OpacityLayers | SDM new | 125 | 200 | 275 | 1.61x | 2.21x | 126.3 KB | 126.2 KB | 1.00x |  |
| OpacityLayers | SDM GPU | 126 | 197 | 272 | 1.56x | 2.16x | 126.6 KB | 126.1 KB | 0.99x | CPU |
| OpacityLayers | GDI+ | 25.2 | 27.0 | 27.8 | 1.07x | 1.11x | 11.4 KB | 11.2 KB | 0.10x |  |
| OpacityLayers | ProGPU | 7.7 | 8.6 | 8.7 | 1.12x | 1.14x | 2.3 MB | 2.3 MB | 0.03x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| OpacityLayers | ProGPU Readback | 7.1 | 8.5 | 7.7 | 1.20x | 1.09x | 18.2 MB | 18.2 MB | 0.03x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| OpacityLayers | SkiaSharp | 107 | 175 | 284 | 1.64x | 2.66x | 6.0 KB | 5.7 KB | 1.03x |  |
| OpacityLayers | SkiaSharp GPU | 285 | 417 | 406 | 1.46x | 1.42x | 5.7 KB | 5.7 KB | 1.48x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| OpacityLayers | SkiaSharp GPU Readback | 99.1 | 145 | 159 | 1.46x | 1.60x | 5.9 KB | 5.9 KB | 0.58x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame | SDM new | 350 | 513 | 545 | 1.46x | 1.55x | 118.9 KB | 118.9 KB | 1.00x |  |
| WindowFrame | SDM GPU | 340 | 509 | 541 | 1.50x | 1.59x | 118.9 KB | 118.9 KB | 0.99x | CPU |
| WindowFrame | GDI+ | 101 | 86.7 | 86.7 | 0.86x | 0.86x | 9.0 KB | 9.0 KB | 0.16x |  |
| WindowFrame | ProGPU | 256 | 313 | 364 | 1.22x | 1.42x | 254.0 KB | 254.0 KB | 0.67x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame | ProGPU Readback | 35.3 | 62.3 | 109 | 1.77x | 3.09x | 16.1 MB | 16.1 MB | 0.20x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame | SkiaSharp | 273 | 449 | 289 | 1.65x | 1.06x | 17.2 KB | 17.2 KB | 0.53x |  |
| WindowFrame | SkiaSharp GPU | 384 | 533 | 200 | 1.39x | 0.52x | 17.2 KB | 17.2 KB | 0.37x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame | SkiaSharp GPU Readback | 120 | 159 | 128 | 1.33x | 1.07x | 17.3 KB | 17.4 KB | 0.23x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame4K | SDM new | 113 | 145 | 150 | 1.29x | 1.33x | 119.2 KB | 119.0 KB | 1.00x |  |
| WindowFrame4K | SDM GPU | 112 | 147 | 149 | 1.32x | 1.33x | 119.2 KB | 119.1 KB | 0.99x | CPU |
| WindowFrame4K | GDI+ | 34.1 | 32.6 | 31.8 | 0.96x | 0.93x | 9.8 KB | 9.6 KB | 0.21x |  |
| WindowFrame4K | ProGPU | 164 | 197 | 201 | 1.20x | 1.23x | 254.1 KB | 254.1 KB | 1.34x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame4K | ProGPU Readback | 13.8 | 26.9 | 37.2 | 1.94x | 2.70x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame4K | SkiaSharp | 84.8 | 149 | 150 | 1.75x | 1.77x | 17.5 KB | 17.3 KB | 1.00x |  |
| WindowFrame4K | SkiaSharp GPU | 322 | 571 | 146 | 1.77x | 0.45x | 17.2 KB | 17.3 KB | 0.97x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame4K | SkiaSharp GPU Readback | 35.3 | 64.0 | 63.4 | 1.81x | 1.80x | 18.1 KB | 17.7 KB | 0.42x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrameZoom2 | SDM new | 95.3 | 126 | 133 | 1.32x | 1.40x | 65.7 KB | 65.6 KB | 1.00x |  |
| WindowFrameZoom2 | SDM GPU | 95.7 | 128 | 132 | 1.34x | 1.38x | 65.7 KB | 65.6 KB | 0.99x | CPU |
| WindowFrameZoom2 | GDI+ | 29.3 | 27.4 | 27.2 | 0.94x | 0.93x | 9.9 KB | 9.9 KB | 0.20x |  |
| WindowFrameZoom2 | ProGPU | 131 | 142 | 139 | 1.09x | 1.06x | 254.3 KB | 254.4 KB | 1.04x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrameZoom2 | ProGPU Readback | 15.4 | 24.3 | 36.9 | 1.58x | 2.39x | 63.5 MB | 63.5 MB | 0.28x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrameZoom2 | SkiaSharp | 74.3 | 130 | 150 | 1.75x | 2.01x | 17.5 KB | 17.3 KB | 1.12x |  |
| WindowFrameZoom2 | SkiaSharp GPU | 377 | 482 | 140 | 1.28x | 0.37x | 17.2 KB | 17.4 KB | 1.05x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 36.5 | 61.3 | 63.8 | 1.68x | 1.75x | 18.1 KB | 17.6 KB | 0.48x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 350 | 513 | 545 | 518 | 496 | 73% | 39% | 18% | 9% |
| WindowFrame | SDM GPU | 340 | 509 | 541 | 525 | 496 | 75% | 40% | 19% | 9% |
| WindowFrame | GDI+ | 101 | 86.7 | 86.7 | 84.5 | 82.4 | 43% | 21% | 10% | 5% |
| WindowFrame | ProGPU | 256 | 313 | 364 | 355 | 360 | 61% | 36% | 17% | 9% |
| WindowFrame | ProGPU Readback | 35.3 | 62.3 | 109 | 138 | 164 | 88% | 77% | 49% | 29% |
| WindowFrame | SkiaSharp | 273 | 449 | 289 | 279 | 262 | 82% | 26% | 13% | 6% |
| WindowFrame | SkiaSharp GPU | 384 | 533 | 200 | 190 | 206 | 69% | 13% | 6% | 3% |
| WindowFrame | SkiaSharp GPU Readback | 120 | 159 | 128 | 142 | 156 | 66% | 27% | 15% | 8% |
| WindowFrame4K | SDM new | 113 | 145 | 150 | 147 | 143 | 65% | 33% | 16% | 8% |
| WindowFrame4K | SDM GPU | 112 | 147 | 149 | 149 | 143 | 66% | 33% | 17% | 8% |
| WindowFrame4K | GDI+ | 34.1 | 32.6 | 31.8 | 31.1 | 31.2 | 48% | 23% | 11% | 6% |
| WindowFrame4K | ProGPU | 164 | 197 | 201 | 183 | 198 | 60% | 31% | 14% | 8% |
| WindowFrame4K | ProGPU Readback | 13.8 | 26.9 | 37.2 | 48.9 | 52.7 | 97% | 67% | 44% | 24% |
| WindowFrame4K | SkiaSharp | 84.8 | 149 | 150 | 163 | 145 | 88% | 44% | 24% | 11% |
| WindowFrame4K | SkiaSharp GPU | 322 | 571 | 146 | 155 | 168 | 89% | 11% | 6% | 3% |
| WindowFrame4K | SkiaSharp GPU Readback | 35.3 | 64.0 | 63.4 | 66.7 | 65.6 | 91% | 45% | 24% | 12% |
| WindowFrameZoom2 | SDM new | 95.3 | 126 | 133 | 129 | 124 | 66% | 35% | 17% | 8% |
| WindowFrameZoom2 | SDM GPU | 95.7 | 128 | 132 | 130 | 125 | 67% | 34% | 17% | 8% |
| WindowFrameZoom2 | GDI+ | 29.3 | 27.4 | 27.2 | 26.9 | 26.8 | 47% | 23% | 11% | 6% |
| WindowFrameZoom2 | ProGPU | 131 | 142 | 139 | 151 | 142 | 54% | 27% | 14% | 7% |
| WindowFrameZoom2 | ProGPU Readback | 15.4 | 24.3 | 36.9 | 41.5 | 52.0 | 79% | 60% | 34% | 21% |
| WindowFrameZoom2 | SkiaSharp | 74.3 | 130 | 150 | 155 | 144 | 88% | 50% | 26% | 12% |
| WindowFrameZoom2 | SkiaSharp GPU | 377 | 482 | 140 | 140 | 149 | 64% | 9% | 5% | 2% |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 36.5 | 61.3 | 63.8 | 64.4 | 59.4 | 84% | 44% | 22% | 10% |
| DataGrid | SDM new | 371 | 519 | 608 | 552 | 547 | 70% | 41% | 19% | 9% |
| DataGrid | SDM GPU | 359 | 521 | 603 | 557 | 556 | 73% | 42% | 19% | 10% |
| DataGrid | GDI+ | 88.6 | 69.7 | 67.4 | 69.6 | 66.5 | 39% | 19% | 10% | 5% |
| DataGrid | ProGPU | 47.8 | 133 | 159 | 179 | 190 | 139% | 83% | 47% | 25% |
| DataGrid | ProGPU Readback | 33.2 | 48.0 | 78.6 | 111 | 143 | 72% | 59% | 42% | 27% |
| DataGrid | SkiaSharp | 287 | 323 | 76.9 | 77.0 | 76.3 | 56% | 7% | 3% | 2% |
| DataGrid | SkiaSharp GPU | 279 | 156 | 66.9 | 57.8 | 58.7 | 28% | 6% | 3% | 1% |
| DataGrid | SkiaSharp GPU Readback | 96.0 | 73.1 | 58.1 | 52.9 | 52.7 | 38% | 15% | 7% | 3% |
| OpacityLayers | SDM new | 125 | 200 | 275 | 277 | 266 | 80% | 55% | 28% | 13% |
| OpacityLayers | SDM GPU | 126 | 197 | 272 | 278 | 263 | 78% | 54% | 28% | 13% |
| OpacityLayers | GDI+ | 25.2 | 27.0 | 27.8 | 28.3 | 28.5 | 54% | 28% | 14% | 7% |
| OpacityLayers | ProGPU | 7.7 | 8.6 | 8.7 | 8.4 | 8.5 | 56% | 28% | 14% | 7% |
| OpacityLayers | ProGPU Readback | 7.1 | 8.5 | 7.7 | 7.8 | 7.7 | 60% | 27% | 14% | 7% |
| OpacityLayers | SkiaSharp | 107 | 175 | 284 | 335 | 335 | 82% | 67% | 39% | 20% |
| OpacityLayers | SkiaSharp GPU | 285 | 417 | 406 | 345 | 359 | 73% | 36% | 15% | 8% |
| OpacityLayers | SkiaSharp GPU Readback | 99.1 | 145 | 159 | 190 | 166 | 73% | 40% | 24% | 10% |
| Effects | SDM new | 212 | 290 | 363 | 400 | 397 | 68% | 43% | 24% | 12% |
| Effects | SDM GPU | 216 | 289 | 360 | 395 | 402 | 67% | 42% | 23% | 12% |
| Effects | GDI+ | 16.1 | 30.4 | 46.2 | 57.1 | 60.8 | 95% | 72% | 44% | 24% |
| Effects | ProGPU | 11.0 | 16.7 | 25.5 | 30.6 | 35.9 | 76% | 58% | 35% | 20% |
| Effects | ProGPU Readback | 8.4 | 13.9 | 21.1 | 29.2 | 33.1 | 82% | 63% | 43% | 25% |
| Effects | SkiaSharp | 120 | 212 | 204 | 206 | 206 | 88% | 42% | 21% | 11% |
| Effects | SkiaSharp GPU | 328 | 476 | 168 | 175 | 190 | 72% | 13% | 7% | 4% |
| Effects | SkiaSharp GPU Readback | 111 | 155 | 118 | 130 | 144 | 70% | 27% | 15% | 8% |
| DrawScene | SDM new | 324 | 614 | 1204 |  |  | 95% | 93% |  |  |
| DrawScene | SDM GPU | 323 | 632 | 1200 |  |  | 98% | 93% |  |  |
| DrawScene | GDI+ | 124 | 109 | 104 |  |  | 44% | 21% |  |  |
| DrawScene | ProGPU | 408 | 479 | 510 |  |  | 59% | 31% |  |  |
| DrawScene | ProGPU Readback | 131 | 187 | 276 |  |  | 71% | 52% |  |  |
| DrawScene | SkiaSharp | 155 | 312 | 578 |  |  | 101% | 93% |  |  |
| DrawScene | SkiaSharp GPU | 244 | 431 | 876 |  |  | 88% | 90% |  |  |
| DrawScene | SkiaSharp GPU Readback | 196 | 309 | 491 |  |  | 79% | 63% |  |  |
| LoadResizeSave | SDM new | 32.9 | 64.0 | 120 |  |  | 97% | 91% |  |  |
| LoadResizeSave | SDM GPU | 33.3 | 63.5 | 122 |  |  | 95% | 92% |  |  |
| LoadResizeSave | GDI+ | 13.7 | 17.5 | 20.1 |  |  | 64% | 37% |  |  |
| LoadResizeSave | ProGPU | 6.4 | 11.2 | 17.6 |  |  | 88% | 69% |  |  |
| LoadResizeSave | ProGPU Readback | 6.3 | 11.5 | 17.9 |  |  | 92% | 72% |  |  |
| LoadResizeSave | SkiaSharp | 15.6 | 30.6 | 58.2 |  |  | 98% | 93% |  |  |
