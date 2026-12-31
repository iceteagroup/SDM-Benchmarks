# SDM 4.2.1-beta.21 (CPU) and 4.2.1-beta.22 (graphics card) on macOS ARM64 (Mac mini, Apple M1), December 31, 2026

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.21+79137395664598b9e1e440639a9838fe2d4b05f7, released packages from nuget.org; SDM new = GPU off, SDM GPU = GPU on Auto; Ready: Apple M1 (Metal). Faster here than the CPU: bicubic rotation from 0.39 megapixels.
skiagpu:  SkiaSharp 4.154.0, Ganesh; GPU: Apple M1 (Metal)
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: Apple M1 (Metal)
others:   SkiaSharp 4.154.0 (CPU), Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0 (failed: its JPEG codec has no macOS build)
machine:  Mac mini, Macmini9,1, Apple M1, 8 (4 Performance and 4 Efficiency), 16 GB, 8-core GPU (Metal 4; the driver is part of macOS)
runtime:  .NET 10.0.5 (every engine)
os:       macOS 27.2.1 (26B131), Arm64
commit:   0393577f63ff81875537c74a166d593c2dd8d568 (SDM-Benchmarks)
time:     2026-12-31 EST: other libraries 12:04:27 to 12:27:33, SDM 12:28:57 to 12:36:31, repeats of all 12:36:31 to 12:56:00

part B:   IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.22+41471bda49371224ad6643bb97637a452a7c5f6e from nuget.org, GpuMode.Full; demos with SkiaSharp 4.159.0; 14:01:33 to 14:50:59
```

Time ratios in sections A to C are SDM / other: below 1, SDM is faster. NOTES.md has the conditions.

- **A. On the CPU:** 95 tests on SDM 4.2.1-beta.21. SDM and SkiaSharp both draw on the processor.
- **B. On the graphics card:** 15 demos and 72 drawing tests on SDM 4.2.1-beta.22. SDM, SkiaSharp and ProGPU all draw whole pictures on the GPU.

Section C compares SDM on the CPU with libraries on the GPU, for those who want it.

## A. On the CPU (SDM 4.2.1-beta.21)

| SDM on the CPU against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp (CPU) | 95 | **84** | 78 | 11 | 6 |
| SkiaSharp (CPU), without the 7 tests below | 88 | **78** | 73 | 10 | 5 |
| Magick.NET | 5 | **5** | 5 | 0 | 0 |
| NetVips | 5 | **5** | 5 | 0 | 0 |

The 7 tests where SkiaSharp draws something different: DrawShapes FillPathGradientBrush and FillWithPattern, Processing Resize, LoadResizeSave, Throughput LoadResizeSave with 1, 2 and 4 workers.

"SDM faster" counts every ratio below 1, also within the 5% band. MagicScaler has no macOS build of its JPEG codec, so it has no result.

### Where SDM (CPU) is not faster than SkiaSharp (CPU)

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=FillPathGradientBrush | 1.749 ms | 1.571 ms | 1.11 |
| DrawText Case=RepeatedGlyphs | 0.185 ms | 0.182 ms | 1.02 |
| FillPolygon Case=utah | 0.147 ms | 0.134 ms | 1.10 |
| JpegDecode  | 129.7 ms | 108.7 ms | 1.19 |
| JpegEncode Image=adobergb-icc.jpg, Quality=75 | 6.833 ms | 6.414 ms | 1.07 |
| JpegEncode Image=large.jpg, Quality=75 | 95.2 ms | 79.8 ms | 1.19 |
| JpegEncode Image=mid-420-exif.jpg, Quality=75 | 10.5 ms | 10.2 ms | 1.02 |
| JpegEncode Image=ycck.jpg, Quality=75 | 6.558 ms | 6.462 ms | 1.01 |
| Throughput Workers=1, Workload=DataGrid | 1.552 ms | 1.494 ms | 1.04 |
| UiFrame Case=DataGrid | 1.538 ms | 1.457 ms | 1.06 |
| UiFrame Case=DirtyRegion | 0.098 ms | 0.094 ms | 1.05 |

## B. On the graphics card (SDM 4.2.1-beta.22)

4.2.1-beta.21 could not draw whole pictures on a Mac's GPU: one of its shaders did not compile on Metal. 4.2.1-beta.22 is beta.21 with that fixed, so this part, and only this part, uses beta.22. SkiaSharp GPU and ProGPU were measured again next to it.

### B1. 15 animated demos

Milliseconds per frame, 1920 x 1080: the median of 5 rounds of each round's median (180 measured frames after 60 to warm up), every other round in reverse order. SDM 4.2.1-beta.22 and SkiaSharp 4.159.0. SDM GPU is `GpuMode.Full`, SDM CPU is `GpuMode.Off`. Both GPU engines leave the frame on the GPU, and the time ends when the GPU has finished it. For SDM that wait includes a second small GPU operation (see NOTES.md). Ratios below 1 mean SDM is faster.

- **On the GPU:** SDM is more than 5% faster in 4 of the 15 demos, within 5% in 2 and more than 5% slower in 9.
- **On the CPU:** SDM is more than 5% faster in 13, within 5% in 0 and more than 5% slower in 2.

| Demo | SkiaSharp CPU | SDM CPU | SkiaSharp GPU | SDM GPU | SDM GPU / SkiaSharp GPU | SDM CPU / SkiaSharp CPU |
|---|---:|---:|---:|---:|---:|---:|
| AuroraFireworks | 34.32 | 12.02 | 4.18 | 4.82 | 1.15 | 0.35 |
| SkiaBreakout | 11.66 | 6.78 | 1.75 | 2.91 | 1.66 | 0.58 |
| NeonWaveform | 59.65 | 37.06 | 69.17 | 9.23 | 0.13 | 0.62 |
| FlowField | 7.33 | 4.69 | 6.11 | 2.27 | 0.37 | 0.64 |
| SkiaFlap | 8.27 | 1.48 | 1.14 | 1.86 | 1.63 | 0.18 |
| HyperWarp | 28.72 | 13.67 | 3.62 | 3.64 | 1.01 | 0.48 |
| KaleidoPaint | 13.84 | 7.96 | 11.44 | 7.15 | 0.63 | 0.58 |
| SkiaTris | 9.79 | 7.47 | 0.95 | 3.22 | 3.39 | 0.76 |
| SpiroHarmonograph | 49.10 | 23.82 | 9.98 | 10.10 | 1.01 | 0.49 |
| Skia2048 | 7.52 | 4.58 | 0.95 | 2.10 | 2.21 | 0.61 |
| SkiaSnake | 9.96 | 5.77 | 0.81 | 2.53 | 3.12 | 0.58 |
| LifeBloom | 29.85 | 19.00 | 5.91 | 7.75 | 1.31 | 0.64 |
| SkiaPong | 3.32 | 3.65 | 1.22 | 2.15 | 1.76 | 1.10 |
| GravityWells | 10.52 | 4.81 | 1.02 | 2.09 | 2.05 | 0.46 |
| SkiaAsteroids | 3.86 | 4.20 | 3.67 | 2.36 | 0.64 | 1.09 |

### B2. The drawing tests, whole pictures on the GPU

"SDM Full" is `GpuMode.Full`. In "stays on the GPU" the time ends when the GPU has finished; "copied back" adds the copy of the pixels into memory. SDM has no call that only waits for the GPU, so its "stays on the GPU" time includes a second small GPU operation, which the other two don't have.

In some tests SDM keeps the picture in memory and draws it on the CPU even in this mode. Those rows are marked, and the counts are given with and without them.

| SDM Full against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp GPU, picture stays on the GPU | 69 | **11** | 9 | 2 | 58 |
| SkiaSharp GPU, picture stays on the GPU, only tests SDM drew on the GPU | 67 | **10** | 8 | 2 | 57 |
| SkiaSharp GPU, picture copied back | 69 | **21** | 18 | 3 | 48 |
| SkiaSharp GPU, picture copied back, only tests SDM drew on the GPU | 59 | **15** | 12 | 3 | 44 |
| ProGPU, picture stays on the GPU | 68 | **63** | 63 | 0 | 5 |
| ProGPU, picture stays on the GPU, only tests SDM drew on the GPU | 63 | **58** | 58 | 0 | 5 |
| ProGPU, picture copied back | 68 | **64** | 64 | 1 | 3 |
| ProGPU, picture copied back, only tests SDM drew on the GPU | 57 | **53** | 53 | 1 | 3 |

#### Where SDM Full is not faster than SkiaSharp GPU, picture stays on the GPU (58)

| Test | SDM Full, ms | Other, ms | SDM / other | |
|---|---:|---:|---:|---|
| Processing Resize | 10.3 | 0.752 | 13.64 |  |
| Processing Rotate | 7.722 | 0.777 | 9.93 |  |
| Processing Skew | 7.203 | 0.886 | 8.13 |  |
| LargeImages Rotate-4K | 17.8 | 2.284 | 7.80 |  |
| LargeImages Enlarge-4K | 15.3 | 2.209 | 6.90 |  |
| LargeImages Blur-4K | 15.3 | 2.406 | 6.34 |  |
| LargeImages Shadow-4K | 18.2 | 3.204 | 5.67 |  |
| DrawShapes FillPathGradientBrush | 2.948 | 0.606 | 4.87 |  |
| Throughput 16, Effects | 135.2 | 31.8 | 4.26 |  |
| Throughput 4, Effects | 35.8 | 9.726 | 3.68 |  |
| Throughput 2, Effects | 18.3 | 4.999 | 3.67 |  |
| Throughput 8, Effects | 69.2 | 19.7 | 3.52 |  |
| LargeImages Rotate-1080p | 4.786 | 1.387 | 3.45 |  |
| LargeImages Shadow-1080p | 4.958 | 1.515 | 3.27 |  |
| DrawText Outlined | 16.1 | 5.036 | 3.19 |  |
| LargeImages Enlarge-1080p | 4.158 | 1.393 | 2.98 |  |
| Throughput 1, Effects | 9.414 | 3.175 | 2.97 |  |
| Throughput 16, WindowFrameZoom2 | 82.8 | 29.9 | 2.77 |  |
| LargeImages Blur-1080p | 4.125 | 1.497 | 2.76 |  |
| UiFrame Effects | 8.917 | 3.258 | 2.74 |  |
| Throughput 4, WindowFrameZoom2 | 25.6 | 9.774 | 2.62 |  |
| Throughput 4, DrawScene | 10.3 | 4.009 | 2.57 |  |
| FillPolygon all-states | 8.758 | 3.412 | 2.57 | SDM kept the picture in memory |
| Throughput 2, WindowFrameZoom2 | 12.9 | 5.053 | 2.55 |  |
| Throughput 8, WindowFrameZoom2 | 44.5 | 17.9 | 2.48 |  |
| DrawShapes EllipseStressTest | 4.297 | 1.789 | 2.40 |  |
| Throughput 4, OpacityLayers | 28.2 | 13.0 | 2.17 |  |
| UiFrame WindowFrameZoom-2.0 | 6.419 | 2.980 | 2.15 |  |
| Throughput 8, OpacityLayers | 52.7 | 25.4 | 2.07 |  |
| Throughput 16, WindowFrame4K | 57.0 | 28.0 | 2.04 |  |
| Throughput 16, OpacityLayers | 100.4 | 50.9 | 1.97 |  |
| FillPolygon utah | 1.147 | 0.595 | 1.93 |  |
| Throughput 1, WindowFrameZoom2 | 6.548 | 3.397 | 1.93 |  |
| Throughput 8, WindowFrame | 20.2 | 10.6 | 1.91 |  |
| Throughput 16, WindowFrame | 39.3 | 20.8 | 1.89 |  |
| Throughput 2, WindowFrame | 5.270 | 2.811 | 1.88 |  |
| Throughput 4, WindowFrame | 10.4 | 5.874 | 1.77 |  |
| Throughput 4, WindowFrame4K | 15.1 | 8.651 | 1.75 |  |
| Throughput 2, DrawScene | 5.158 | 2.972 | 1.74 |  |
| UiFrame WindowFrameZoom-1.5 | 4.271 | 2.532 | 1.69 |  |
| Throughput 2, WindowFrame4K | 7.503 | 4.466 | 1.68 |  |
| Throughput 8, WindowFrame4K | 26.4 | 15.7 | 1.68 |  |
| FillPolygon mississippi | 0.988 | 0.611 | 1.62 |  |
| UiFrame WindowFrameZoom-1.25 | 3.406 | 2.386 | 1.43 |  |
| Throughput 2, OpacityLayers | 14.5 | 10.2 | 1.42 |  |
| DrawShapes FillWithPattern | 0.976 | 0.714 | 1.37 |  |
| UiFrame AnimationTick | 2.704 | 2.085 | 1.30 |  |
| MapRender | 11.2 | 8.796 | 1.27 |  |
| UiFrame WindowFrame-4K | 3.640 | 3.075 | 1.18 |  |
| Throughput 1, DataGrid | 2.555 | 2.168 | 1.18 |  |
| Throughput 1, WindowFrame4K | 3.661 | 3.113 | 1.18 |  |
| UiFrame WindowFrame-1080p | 2.601 | 2.238 | 1.16 |  |
| Throughput 1, WindowFrame | 2.699 | 2.364 | 1.14 |  |
| UiFrame DirtyRegion | 0.702 | 0.619 | 1.13 |  |
| UiFrame OpacityLayers | 6.857 | 6.136 | 1.12 |  |
| Throughput 1, DrawScene | 2.563 | 2.296 | 1.12 |  |
| Throughput 1, OpacityLayers | 6.871 | 6.175 | 1.11 |  |
| UiFrame DataGrid | 2.526 | 2.324 | 1.09 |  |

#### Where SDM Full is not faster than SkiaSharp GPU, picture copied back (48)

| Test | SDM Full, ms | Other, ms | SDM / other | |
|---|---:|---:|---:|---|
| Processing Resize | 10.8 | 0.949 | 11.40 |  |
| Throughput 16, Effects | 119.9 | 36.1 | 3.33 |  |
| Throughput 8, Effects | 62.1 | 19.5 | 3.19 |  |
| LargeImages Blur-4K | 18.4 | 6.323 | 2.90 | SDM kept the picture in memory |
| LargeImages Shadow-4K | 19.9 | 7.012 | 2.83 |  |
| Throughput 2, Effects | 15.7 | 5.862 | 2.69 |  |
| Throughput 4, DrawScene | 10.5 | 4.023 | 2.61 |  |
| LargeImages Rotate-4K | 20.7 | 8.121 | 2.55 |  |
| Throughput 1, Effects | 8.551 | 3.408 | 2.51 |  |
| Processing Skew | 8.793 | 3.508 | 2.51 |  |
| Throughput 4, Effects | 31.2 | 13.1 | 2.38 |  |
| Processing Rotate | 9.689 | 4.152 | 2.33 |  |
| Throughput 8, OpacityLayers | 60.4 | 25.9 | 2.33 |  |
| LargeImages Enlarge-4K | 18.2 | 8.469 | 2.14 |  |
| UiFrame Effects | 8.268 | 3.865 | 2.14 |  |
| Throughput 16, OpacityLayers | 113.1 | 55.5 | 2.04 |  |
| Throughput 4, OpacityLayers | 31.4 | 15.6 | 2.02 |  |
| LargeImages Shadow-1080p | 5.484 | 2.856 | 1.92 |  |
| Throughput 8, WindowFrameZoom2 | 70.4 | 38.8 | 1.82 |  |
| Throughput 16, WindowFrameZoom2 | 141.1 | 79.1 | 1.78 |  |
| DrawShapes EllipseStressTest | 4.282 | 2.409 | 1.78 |  |
| Throughput 4, WindowFrameZoom2 | 35.6 | 20.5 | 1.74 |  |
| Throughput 2, WindowFrameZoom2 | 18.0 | 10.8 | 1.67 |  |
| LargeImages Rotate-1080p | 5.273 | 3.167 | 1.66 |  |
| DrawShapes FillPathGradientBrush | 1.734 | 1.054 | 1.64 | SDM kept the picture in memory |
| Throughput 2, DrawScene | 5.145 | 3.216 | 1.60 |  |
| UiFrame WindowFrameZoom-1.5 | 5.807 | 3.794 | 1.53 |  |
| Throughput 8, WindowFrame | 24.1 | 16.2 | 1.49 |  |
| UiFrame WindowFrameZoom-2.0 | 8.921 | 6.009 | 1.48 |  |
| Throughput 2, WindowFrame | 6.029 | 4.063 | 1.48 |  |
| LargeImages Enlarge-1080p | 4.609 | 3.205 | 1.44 |  |
| Throughput 4, WindowFrame | 12.4 | 8.654 | 1.43 |  |
| Throughput 1, WindowFrameZoom2 | 9.057 | 6.358 | 1.42 |  |
| Throughput 16, WindowFrame | 46.6 | 33.1 | 1.41 |  |
| UiFrame WindowFrameZoom-1.25 | 4.392 | 3.204 | 1.37 |  |
| Throughput 16, WindowFrame4K | 104.2 | 76.3 | 1.37 |  |
| LargeImages Blur-1080p | 3.542 | 2.661 | 1.33 | SDM kept the picture in memory |
| Throughput 8, WindowFrame4K | 51.9 | 39.4 | 1.32 |  |
| Throughput 2, OpacityLayers | 15.5 | 11.9 | 1.30 |  |
| Throughput 4, WindowFrame4K | 25.8 | 20.3 | 1.27 |  |
| DrawText Outlined | 6.806 | 5.398 | 1.26 | SDM kept the picture in memory |
| Throughput 2, WindowFrame4K | 12.7 | 10.3 | 1.23 |  |
| UiFrame AnimationTick | 3.233 | 2.637 | 1.23 |  |
| Throughput 1, WindowFrame | 3.273 | 2.700 | 1.21 |  |
| UiFrame WindowFrame-1080p | 3.150 | 2.624 | 1.20 |  |
| MapRender | 11.9 | 10.7 | 1.12 |  |
| Throughput 1, OpacityLayers | 7.592 | 7.130 | 1.06 |  |
| UiFrame OpacityLayers | 7.520 | 7.078 | 1.06 |  |

#### Where SDM Full is not faster than ProGPU, picture stays on the GPU (5)

| Test | SDM Full, ms | Other, ms | SDM / other | |
|---|---:|---:|---:|---|
| DrawShapes DrawBeziers | 4.724 | 1.716 | 2.75 |  |
| Processing Resize | 10.3 | 3.894 | 2.64 |  |
| DrawShapes FillPathGradientBrush | 2.948 | 1.459 | 2.02 |  |
| Processing Skew | 7.203 | 6.576 | 1.10 |  |
| MapRender | 11.2 | 10.5 | 1.07 |  |

#### Where SDM Full is not faster than ProGPU, picture copied back (4)

| Test | SDM Full, ms | Other, ms | SDM / other | |
|---|---:|---:|---:|---|
| Processing Resize | 10.8 | 2.266 | 4.78 |  |
| DrawShapes DrawBeziers | 4.710 | 2.412 | 1.95 |  |
| Throughput 4, DrawScene | 10.5 | 8.008 | 1.31 |  |
| Throughput 16, WindowFrameZoom2 | 141.1 | 137.1 | 1.03 |  |

## C. SDM on the CPU against libraries on the GPU (SDM 4.2.1-beta.21)

The drawing tests of A, with the other library on the graphics card. "Copied back" adds the copy of the pixels into memory, where SDM has them.

| SDM on the CPU against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp GPU, picture stays on the GPU | 69 | **41** | 41 | 0 | 28 |
| SkiaSharp GPU, picture copied back | 69 | **58** | 58 | 0 | 11 |
| ProGPU, picture stays on the GPU | 91 | **87** | 87 | 0 | 4 |
| ProGPU, picture copied back | 68 | **67** | 67 | 0 | 1 |

### Where SDM (CPU) is not faster than SkiaSharp GPU, picture stays on the GPU

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=EllipseStressTest | 4.206 ms | 1.775 ms | 2.37 |
| DrawShapes Case=FillPathGradientBrush | 1.749 ms | 0.617 ms | 2.83 |
| DrawText Case=Outlined | 6.783 ms | 5.056 ms | 1.34 |
| FillPolygon Case=all-states | 8.677 ms | 3.494 ms | 2.48 |
| LargeImages Case=Blur-1080p | 3.673 ms | 1.483 ms | 2.48 |
| LargeImages Case=Blur-4K | 18.2 ms | 2.434 ms | 7.50 |
| LargeImages Case=Enlarge-1080p | 2.934 ms | 1.420 ms | 2.07 |
| LargeImages Case=Enlarge-4K | 10.6 ms | 2.224 ms | 4.75 |
| LargeImages Case=Rotate-1080p | 7.998 ms | 1.398 ms | 5.72 |
| LargeImages Case=Rotate-4K | 32.2 ms | 2.288 ms | 14.06 |
| LargeImages Case=Shadow-1080p | 4.878 ms | 1.534 ms | 3.18 |
| LargeImages Case=Shadow-4K | 22.0 ms | 3.219 ms | 6.83 |
| Processing Case=Resize | 2.470 ms | 0.763 ms | 3.24 |
| Processing Case=Rotate | 3.977 ms | 0.829 ms | 4.80 |
| Processing Case=Skew | 3.344 ms | 0.889 ms | 3.76 |
| Throughput Workers=1, Workload=WindowFrame4K | 4.003 ms | 3.028 ms | 1.32 |
| Throughput Workers=1, Workload=WindowFrameZoom2 | 5.151 ms | 3.382 ms | 1.52 |
| Throughput Workers=16, Workload=WindowFrame4K | 49.2 ms | 28.5 ms | 1.73 |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 59.2 ms | 30.1 ms | 1.97 |
| Throughput Workers=2, Workload=WindowFrame4K | 5.545 ms | 4.290 ms | 1.29 |
| Throughput Workers=2, Workload=WindowFrameZoom2 | 7.320 ms | 4.998 ms | 1.46 |
| Throughput Workers=4, Workload=WindowFrame4K | 10.3 ms | 8.706 ms | 1.19 |
| Throughput Workers=4, Workload=WindowFrameZoom2 | 13.0 ms | 9.776 ms | 1.33 |
| Throughput Workers=8, Workload=WindowFrame4K | 23.4 ms | 15.4 ms | 1.52 |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 28.7 ms | 18.0 ms | 1.60 |
| UiFrame Case=WindowFrame-4K | 3.985 ms | 3.117 ms | 1.28 |
| UiFrame Case=WindowFrameZoom-1.5 | 3.036 ms | 2.874 ms | 1.06 |
| UiFrame Case=WindowFrameZoom-2.0 | 5.297 ms | 3.345 ms | 1.58 |

### Where SDM (CPU) is not faster than SkiaSharp GPU, picture copied back

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=EllipseStressTest | 4.206 ms | 2.402 ms | 1.75 |
| DrawShapes Case=FillPathGradientBrush | 1.749 ms | 1.049 ms | 1.67 |
| DrawText Case=Outlined | 6.783 ms | 5.407 ms | 1.25 |
| LargeImages Case=Blur-1080p | 3.673 ms | 2.685 ms | 1.37 |
| LargeImages Case=Blur-4K | 18.2 ms | 6.311 ms | 2.89 |
| LargeImages Case=Enlarge-4K | 10.6 ms | 8.555 ms | 1.23 |
| LargeImages Case=Rotate-1080p | 7.998 ms | 3.185 ms | 2.51 |
| LargeImages Case=Rotate-4K | 32.2 ms | 8.261 ms | 3.89 |
| LargeImages Case=Shadow-1080p | 4.878 ms | 2.879 ms | 1.69 |
| LargeImages Case=Shadow-4K | 22.0 ms | 6.933 ms | 3.17 |
| Processing Case=Resize | 2.470 ms | 0.952 ms | 2.59 |

### Where SDM (CPU) is not faster than ProGPU, picture stays on the GPU

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes Case=DrawBeziers | 2.243 ms | 1.734 ms | 1.29 |
| DrawShapes Case=FillPathGradientBrush | 1.749 ms | 1.446 ms | 1.21 |
| LargeImages Case=Rotate-1080p | 7.998 ms | 6.582 ms | 1.22 |
| LargeImages Case=Rotate-4K | 32.2 ms | 24.4 ms | 1.32 |

### Where SDM (CPU) is not faster than ProGPU, picture copied back

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| Processing Case=Resize | 2.470 ms | 2.260 ms | 1.09 |

# All results of parts A and C (SDM 4.2.1-beta.21)

The ratios in these tables are the other way round: other library / SDM new, so above 1, SDM is faster. "SDM new" is SDM on the CPU, "SDM GPU" is SDM with `GpuMode.Auto`.

## Overview

| Suite | Case | SDM new | SDM GPU | ProGPU | ProGPU Readback | SkiaSharp | SkiaSharp GPU | SkiaSharp GPU Readback | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 372 ms | 370 ms (0.99x) | 1.70 s (4.56x) |  | 456 ms (1.22x) |  |  | 1.81 s (4.86x) | 406 ms (1.09x) | failed |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 9.6 ms |  | 49.5 ms (5.17x) |  | 11.0 ms (1.15x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 6.8 ms |  | 24.3 ms (3.56x) |  | 6.4 ms (0.94x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 7.8 ms |  | 26.9 ms (3.47x) |  | 8.0 ms (1.03x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.8 ms |  | 71.2 ms (5.55x) |  | 18.6 ms (1.45x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 7.6 ms |  | 28.7 ms (3.80x) |  | 7.9 ms (1.05x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.1 ms |  | 32.8 ms (3.63x) |  | 10.2 ms (1.13x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 64.4 ms |  | 386 ms (5.99x) |  | 82.7 ms (1.28x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 43.8 ms |  | 170 ms (3.88x) |  | 44.1 ms (1.01x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 50.8 ms |  | 198 ms (3.89x) |  | 59.7 ms (1.17x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 128 ms |  | 659 ms (5.17x) |  | 155 ms (1.22x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 95.2 ms |  | 318 ms (3.34x) |  | 79.8 ms (0.84x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 102 ms |  | 373 ms (3.66x) |  | 110 ms (1.08x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 15.3 ms |  | 82.2 ms (5.38x) |  | 18.2 ms (1.19x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.5 ms |  | 40.3 ms (3.86x) |  | 10.2 ms (0.98x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 12.4 ms |  | 45.1 ms (3.65x) |  | 13.0 ms (1.05x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.6 ms |  | 12.9 ms (4.97x) |  | 3.3 ms (1.27x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.4 ms |  | 5.3 ms (3.66x) |  | 1.5 ms (1.05x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.8 ms |  | 6.2 ms (3.43x) |  | 2.0 ms (1.11x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 10.7 ms |  | 57.1 ms (5.34x) |  | 13.0 ms (1.22x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.6 ms |  | 25.6 ms (3.91x) |  | 6.5 ms (0.99x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.7 ms |  | 28.5 ms (3.71x) |  | 8.1 ms (1.06x) |  |  |  |  |  |
| JpegDecode | - | 130 ms |  | 651 ms (5.02x) |  | 109 ms (0.84x) |  |  |  |  |  |
| FillPolygon | Case=all-states | 8.7 ms |  | 12.0 ms (1.38x) | 130 ms (15.04x) | 15.1 ms (1.74x) | 3.5 ms (0.40x) | 39.9 ms (4.59x) |  |  |  |
| FillPolygon | Case=mississippi | 143 us |  | 1.5 ms (10.16x) | 4.6 ms (31.77x) | 170 us (1.19x) | 593 us (4.14x) | 1.5 ms (10.71x) |  |  |  |
| FillPolygon | Case=utah | 147 us |  | 1.4 ms (9.62x) | 4.6 ms (31.48x) | 134 us (0.91x) | 612 us (4.17x) | 1.4 ms (9.52x) |  |  |  |
| DrawText | Case=Decorated | 204 us |  | 2.2 ms (10.76x) | 2.9 ms (14.33x) | 239 us (1.17x) | 1.1 ms (5.21x) | 1.5 ms (7.54x) |  |  |  |
| DrawText | Case=Outlined | 6.8 ms |  | 18.5 ms (2.73x) | 17.3 ms (2.55x) | 8.2 ms (1.21x) | 5.1 ms (0.75x) | 5.4 ms (0.80x) |  |  |  |
| DrawText | Case=Plain | 176 us |  | 2.0 ms (11.60x) | 2.7 ms (15.07x) | 191 us (1.08x) | 1.1 ms (5.98x) | 1.4 ms (7.92x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 185 us |  | 2.0 ms (10.71x) | 2.7 ms (14.57x) | 182 us (0.98x) | 1.1 ms (5.79x) | 1.4 ms (7.36x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 2.2 ms |  | 1.7 ms (0.77x) | 2.4 ms (1.07x) | 2.6 ms (1.17x) | 6.6 ms (2.92x) | 6.9 ms (3.06x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 464 us |  | 1.8 ms (3.83x) | 2.4 ms (5.08x) | 607 us (1.31x) | 1.4 ms (3.05x) | 2.0 ms (4.39x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 4.2 ms |  | 8.1 ms (1.92x) | 7.3 ms (1.74x) | 6.9 ms (1.65x) | 1.8 ms (0.42x) | 2.4 ms (0.57x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 1.7 ms |  | 1.4 ms (0.83x) | 2.7 ms (1.55x) | 1.6 ms (0.90x) | 617 us (0.35x) | 1.0 ms (0.60x) |  |  |  |
| DrawShapes | Case=FillRectangle | 473 us |  | 3.2 ms (6.69x) | 3.5 ms (7.46x) | 558 us (1.18x) | 2.5 ms (5.22x) | 2.6 ms (5.49x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 123 us |  | 1.4 ms (11.74x) | 2.6 ms (21.31x) | 359 us (2.91x) | 645 us (5.22x) | 1.2 ms (9.77x) |  |  |  |
| MapRender | - | 7.7 ms |  | 10.7 ms (1.39x) | 19.8 ms (2.59x) | 19.5 ms (2.55x) | 8.9 ms (1.16x) | 10.8 ms (1.40x) |  |  |  |
| UiFrame | Case=AnimationTick | 1.5 ms | 1.5 ms (1.00x) | 10.1 ms (6.75x) | 17.0 ms (11.29x) | 2.9 ms (1.90x) | 2.2 ms (1.45x) | 2.7 ms (1.80x) |  |  |  |
| UiFrame | Case=DataGrid | 1.5 ms | 1.6 ms (1.01x) | 6.1 ms (3.97x) | 13.3 ms (8.64x) | 1.5 ms (0.95x) | 2.9 ms (1.88x) | 3.5 ms (2.26x) |  |  |  |
| UiFrame | Case=DirtyRegion | 98.1 us | 99.1 us (1.01x) | 1.9 ms (19.58x) | 8.6 ms (87.47x) | 93.6 us (0.95x) | 845 us (8.62x) | 1.9 ms (19.68x) |  |  |  |
| UiFrame | Case=Effects | 2.7 ms | 2.7 ms (1.01x) | 38.4 ms (14.34x) | 47.1 ms (17.60x) | 13.9 ms (5.21x) | 3.2 ms (1.20x) | 3.3 ms (1.23x) |  |  |  |
| UiFrame | Case=OpacityLayers | 4.4 ms | 4.4 ms (0.99x) | 38.0 ms (8.58x) | 44.9 ms (10.15x) | 5.4 ms (1.22x) | 6.2 ms (1.41x) | 7.1 ms (1.60x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 1.4 ms | 1.5 ms (1.01x) | 5.1 ms (3.54x) | 10.7 ms (7.45x) | 2.8 ms (1.97x) | 2.5 ms (1.75x) | 2.7 ms (1.91x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 4.0 ms | 4.0 ms (1.00x) | 7.6 ms (1.90x) | 34.7 ms (8.70x) | 11.0 ms (2.75x) | 3.1 ms (0.78x) | 6.1 ms (1.54x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 2.2 ms | 2.2 ms (1.01x) | 6.4 ms (2.95x) | 15.8 ms (7.32x) | 4.8 ms (2.20x) | 2.6 ms (1.22x) | 3.9 ms (1.81x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 3.0 ms | 3.0 ms (1.00x) | 7.7 ms (2.53x) | 21.8 ms (7.20x) | 6.5 ms (2.14x) | 2.9 ms (0.95x) | 4.4 ms (1.46x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 5.3 ms | 5.3 ms (1.00x) | 10.0 ms (1.88x) | 37.3 ms (7.04x) | 12.4 ms (2.35x) | 3.3 ms (0.63x) | 6.5 ms (1.23x) |  |  |  |
| Processing | Case=Crop | 73.2 us | 73.8 us (1.01x) | 8.0 ms (109.02x) | 8.0 ms (109.12x) | 253 us (3.46x) | 548 us (7.48x) | 1.1 ms (14.78x) | 2.9 ms (40.03x) | 204 us (2.79x) |  |
| Processing | Case=Resize | 2.5 ms | 2.0 ms (0.82x) | 3.9 ms (1.58x) | 2.3 ms (0.92x) | 2.6 ms (1.03x) | 763 us (0.31x) | 952 us (0.39x) | 33.7 ms (13.65x) | 5.5 ms (2.24x) |  |
| Processing | Case=Rotate | 4.0 ms | 4.0 ms (1.00x) | 8.9 ms (2.25x) | 29.9 ms (7.51x) | 8.8 ms (2.22x) | 829 us (0.21x) | 4.2 ms (1.06x) | 586 ms (147.46x) | 28.2 ms (7.08x) |  |
| Processing | Case=Skew | 3.3 ms | 3.3 ms (1.00x) | 6.6 ms (1.98x) | 22.9 ms (6.86x) | 7.5 ms (2.24x) | 889 us (0.27x) | 3.7 ms (1.11x) | 588 ms (175.80x) | 25.3 ms (7.57x) |  |
| LargeImages | Case=Blur-1080p | 3.7 ms | 3.7 ms (1.01x) |  |  | 49.2 ms (13.40x) | 1.5 ms (0.40x) | 2.7 ms (0.73x) |  |  |  |
| LargeImages | Case=Blur-4K | 18.2 ms | 18.3 ms (1.01x) |  |  | 198 ms (10.86x) | 2.4 ms (0.13x) | 6.3 ms (0.35x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 2.9 ms | 2.9 ms (0.99x) | 7.8 ms (2.65x) | 16.8 ms (5.74x) | 31.2 ms (10.65x) | 1.4 ms (0.48x) | 3.2 ms (1.10x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 10.6 ms | 10.4 ms (0.98x) | 25.7 ms (2.43x) | 55.0 ms (5.21x) | 125 ms (11.88x) | 2.2 ms (0.21x) | 8.6 ms (0.81x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 8.0 ms | 8.0 ms (1.00x) | 6.6 ms (0.82x) | 15.9 ms (1.99x) | 30.1 ms (3.76x) | 1.4 ms (0.17x) | 3.2 ms (0.40x) |  |  |  |
| LargeImages | Case=Rotate-4K | 32.2 ms | 21.2 ms (0.66x) | 24.4 ms (0.76x) | 53.7 ms (1.67x) | 122 ms (3.79x) | 2.3 ms (0.07x) | 8.3 ms (0.26x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 4.9 ms | 4.8 ms (0.99x) |  |  | 43.7 ms (8.96x) | 1.5 ms (0.31x) | 2.9 ms (0.59x) |  |  |  |
| LargeImages | Case=Shadow-4K | 22.0 ms | 21.9 ms (1.00x) |  |  | 184 ms (8.36x) | 3.2 ms (0.15x) | 6.9 ms (0.32x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 1.6 ms | 1.6 ms (1.01x) | 6.1 ms (3.92x) | 13.6 ms (8.73x) | 1.5 ms (0.96x) | 2.2 ms (1.44x) | 3.4 ms (2.19x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 1.9 ms | 1.9 ms (0.99x) | 3.8 ms (1.99x) | 3.9 ms (2.05x) | 3.0 ms (1.55x) | 2.3 ms (1.19x) | 2.7 ms (1.38x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 2.7 ms | 2.8 ms (1.06x) | 38.4 ms (14.32x) | 47.8 ms (17.85x) | 14.0 ms (5.21x) | 3.2 ms (1.19x) | 3.7 ms (1.37x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 24.2 ms | 24.2 ms (1.00x) | 114 ms (4.71x) | 114 ms (4.73x) | 26.0 ms (1.07x) |  |  |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 4.5 ms | 4.6 ms (1.01x) | 38.0 ms (8.38x) | 45.2 ms (9.96x) | 5.5 ms (1.21x) | 6.0 ms (1.33x) | 7.1 ms (1.57x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 1.4 ms | 1.4 ms (1.01x) | 5.1 ms (3.59x) | 11.0 ms (7.74x) | 2.8 ms (2.01x) | 2.4 ms (1.68x) | 2.7 ms (1.92x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 4.0 ms | 4.0 ms (1.00x) | 7.5 ms (1.89x) | 35.0 ms (8.74x) | 11.0 ms (2.75x) | 3.0 ms (0.76x) | 6.2 ms (1.55x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 5.2 ms | 5.2 ms (1.01x) | 9.6 ms (1.87x) | 37.2 ms (7.23x) | 12.5 ms (2.43x) | 3.4 ms (0.66x) | 6.3 ms (1.23x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 13.5 ms | 13.6 ms (1.01x) | 62.4 ms (4.63x) | 90.7 ms (6.73x) | 65.5 ms (4.86x) | 75.0 ms (5.56x) | 87.8 ms (6.51x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 23.7 ms | 23.4 ms (0.99x) | 162 ms (6.84x) | 186 ms (7.86x) | 66.9 ms (2.82x) | 31.6 ms (1.33x) | 36.1 ms (1.52x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 29.9 ms | 30.0 ms (1.00x) | 525 ms (17.54x) | 546 ms (18.25x) | 36.2 ms (1.21x) | 50.5 ms (1.69x) | 55.2 ms (1.84x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 15.5 ms | 15.4 ms (1.00x) | 44.5 ms (2.88x) | 49.9 ms (3.23x) | 31.8 ms (2.06x) | 20.7 ms (1.34x) | 32.9 ms (2.13x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 49.2 ms | 49.6 ms (1.01x) | 75.3 ms (1.53x) | 134 ms (2.72x) | 79.4 ms (1.61x) | 28.5 ms (0.58x) | 76.5 ms (1.55x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 59.2 ms | 60.4 ms (1.02x) | 103 ms (1.74x) | 134 ms (2.26x) | 92.1 ms (1.56x) | 30.1 ms (0.51x) | 76.1 ms (1.29x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 1.8 ms | 1.8 ms (0.98x) | 9.6 ms (5.23x) | 19.3 ms (10.54x) | 3.6 ms (1.96x) | 5.1 ms (2.78x) | 7.1 ms (3.86x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 2.0 ms | 2.0 ms (1.00x) | 6.7 ms (3.36x) | 5.4 ms (2.74x) | 3.1 ms (1.58x) | 3.0 ms (1.51x) | 3.1 ms (1.59x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 4.3 ms | 4.3 ms (1.00x) | 44.9 ms (10.49x) | 53.6 ms (12.52x) | 15.4 ms (3.59x) | 5.3 ms (1.23x) | 5.9 ms (1.39x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 25.1 ms | 25.0 ms (1.00x) | 126 ms (5.02x) | 124 ms (4.96x) | 28.2 ms (1.13x) |  |  |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 5.6 ms | 5.8 ms (1.03x) | 69.2 ms (12.27x) | 74.7 ms (13.24x) | 6.2 ms (1.10x) | 10.3 ms (1.82x) | 12.1 ms (2.15x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 1.7 ms | 1.7 ms (1.00x) | 6.7 ms (3.95x) | 13.1 ms (7.78x) | 3.5 ms (2.04x) | 2.9 ms (1.70x) | 4.1 ms (2.40x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 5.5 ms | 5.6 ms (1.00x) | 12.4 ms (2.24x) | 41.0 ms (7.39x) | 14.0 ms (2.52x) | 4.3 ms (0.77x) | 10.3 ms (1.87x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 7.3 ms | 7.4 ms (1.01x) | 16.7 ms (2.28x) | 41.4 ms (5.65x) | 16.1 ms (2.20x) | 5.0 ms (0.68x) | 10.8 ms (1.48x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 3.0 ms | 3.0 ms (1.01x) | 16.2 ms (5.42x) | 27.5 ms (9.24x) | 16.1 ms (5.39x) | 18.8 ms (6.30x) | 21.4 ms (7.17x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 2.2 ms | 2.2 ms (1.01x) | 11.8 ms (5.40x) | 8.1 ms (3.72x) | 3.4 ms (1.56x) | 4.1 ms (1.86x) | 4.0 ms (1.83x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 6.3 ms | 6.4 ms (1.00x) | 56.1 ms (8.84x) | 63.9 ms (10.07x) | 19.5 ms (3.08x) | 9.8 ms (1.55x) | 13.1 ms (2.06x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 26.7 ms | 26.6 ms (1.00x) | 143 ms (5.35x) | 144 ms (5.38x) | 30.5 ms (1.14x) |  |  |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 7.7 ms | 7.7 ms (1.00x) | 138 ms (17.93x) | 142 ms (18.49x) | 9.6 ms (1.26x) | 13.2 ms (1.72x) | 15.6 ms (2.03x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 3.1 ms | 3.1 ms (1.00x) | 12.5 ms (4.09x) | 18.2 ms (5.93x) | 7.6 ms (2.48x) | 5.8 ms (1.90x) | 8.8 ms (2.88x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 10.3 ms | 10.3 ms (1.00x) | 22.8 ms (2.21x) | 49.8 ms (4.83x) | 20.9 ms (2.02x) | 8.7 ms (0.84x) | 20.1 ms (1.95x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 13.0 ms | 13.0 ms (1.00x) | 29.0 ms (2.24x) | 54.3 ms (4.18x) | 23.3 ms (1.80x) | 9.8 ms (0.75x) | 20.5 ms (1.58x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 6.9 ms | 7.0 ms (1.02x) | 28.5 ms (4.14x) | 50.1 ms (7.27x) | 32.7 ms (4.75x) | 37.3 ms (5.42x) | 43.0 ms (6.23x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 12.8 ms | 12.7 ms (1.00x) | 91.6 ms (7.18x) | 108 ms (8.44x) | 33.3 ms (2.61x) | 18.9 ms (1.48x) | 19.6 ms (1.53x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 15.3 ms | 15.4 ms (1.01x) | 265 ms (17.26x) | 266 ms (17.33x) | 18.1 ms (1.18x) | 25.4 ms (1.66x) | 25.5 ms (1.67x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 7.6 ms | 7.6 ms (1.00x) | 23.1 ms (3.02x) | 28.8 ms (3.77x) | 15.9 ms (2.08x) | 10.6 ms (1.39x) | 16.0 ms (2.09x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 23.4 ms | 23.3 ms (1.00x) | 41.8 ms (1.78x) | 73.5 ms (3.14x) | 40.4 ms (1.72x) | 15.4 ms (0.66x) | 39.6 ms (1.69x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 28.7 ms | 28.7 ms (1.00x) | 46.9 ms (1.63x) | 78.9 ms (2.75x) | 46.1 ms (1.61x) | 18.0 ms (0.63x) | 39.4 ms (1.37x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 372 ms | 1.5 ms | 121.6 MB | 1.00 |  |
| - | SDM GPU | 370 ms | 199 us | 121.6 MB | 0.99 | CPU |
| - | ProGPU | 1.70 s | 634 us | 755.3 MB | 4.56 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 456 ms | 82.9 us | 18.7 KB | 1.22 |  |
| - | SkiaSharp TargetSize | 368 ms | 18.6 us | 22.3 KB | 0.99 |  |
| - | Magick | 1.81 s | 638 us | 117.0 KB | 4.86 |  |
| - | Magick SizeHint | 382 ms | 45.2 us | 127.3 KB | 1.03 |  |
| - | NetVips | 406 ms | 122 us | 64.7 KB | 1.09 |  |
| - | NetVips FullDecode | 522 ms | 593 us | 83.7 KB | 1.40 |  |
| - | MagicScaler | failed |  |  |  | failed: no result |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 9.6 ms | 1.4 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 49.5 ms | 21.0 us | 2.6 KB | 5.17 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 11.0 ms | 6.3 us | 653 B | 1.15 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.8 ms | 9.4 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 24.3 ms | 16.0 us | 1.5 KB | 3.56 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.4 ms | 835 ns | 344 B | 0.94 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 7.8 ms | 37.7 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 26.9 ms | 4.2 us | 2.2 KB | 3.47 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.0 ms | 1.0 us | 510 B | 1.03 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.8 ms | 3.6 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 71.2 ms | 58.3 us | 3.6 KB | 5.55 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 18.6 ms | 4.1 us | 884 B | 1.45 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 7.6 ms | 8.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 28.7 ms | 12.3 us | 2.8 KB | 3.80 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 7.9 ms | 3.0 us | 510 B | 1.05 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 9.1 ms | 35.3 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 32.8 ms | 8.5 us | 2.6 KB | 3.63 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.2 ms | 5.0 us | 653 B | 1.13 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 64.4 ms | 4.1 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 386 ms | 178 us | 5.7 KB | 5.99 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 82.7 ms | 12.2 us | 2.4 KB | 1.28 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 43.8 ms | 163 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 170 ms | 425 us | 6.7 KB | 3.88 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 44.1 ms | 11.1 us | 1.4 KB | 1.01 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 50.8 ms | 24.2 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 198 ms | 56.0 us | 5.7 KB | 3.89 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 59.7 ms | 20.3 us | 1.4 KB | 1.17 |  |
| Image=large.jpg, Quality=100 | SDM new | 128 ms | 444 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | ProGPU | 659 ms | 193 us | 5.7 KB | 5.17 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=100 | SkiaSharp | 155 ms | 41.6 us | 4.6 KB | 1.22 |  |
| Image=large.jpg, Quality=75 | SDM new | 95.2 ms | 43.1 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | ProGPU | 318 ms | 86.8 us | 5.7 KB | 3.34 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=75 | SkiaSharp | 79.8 ms | 33.1 us | 2.4 KB | 0.84 |  |
| Image=large.jpg, Quality=90 | SDM new | 102 ms | 320 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | ProGPU | 373 ms | 160 us | 5.7 KB | 3.66 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=90 | SkiaSharp | 110 ms | 7.7 us | 5.5 KB | 1.08 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 15.3 ms | 14.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 82.2 ms | 49.5 us | 3.6 KB | 5.38 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 18.2 ms | 2.7 us | 884 B | 1.19 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.5 ms | 1.1 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 40.3 ms | 3.9 us | 2.8 KB | 3.86 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.2 ms | 2.3 us | 632 B | 0.98 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 12.4 ms | 1.0 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 45.1 ms | 21.6 us | 2.6 KB | 3.65 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.0 ms | 2.3 us | 788 B | 1.05 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.6 ms | 10.0 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 12.9 ms | 12.0 us | 1.9 KB | 4.97 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.3 ms | 170 ns | 434 B | 1.27 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.4 ms | 556 ns | 914.0 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 5.3 ms | 8.7 us | 1.7 KB | 3.66 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.5 ms | 1.2 us | 392 B | 1.05 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.8 ms | 681 ns | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 6.2 ms | 2.0 us | 1.7 KB | 3.43 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.0 ms | 303 ns | 398 B | 1.11 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 10.7 ms | 1.1 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 57.1 ms | 30.2 us | 2.6 KB | 5.34 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 13.0 ms | 1.3 us | 704 B | 1.22 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 6.6 ms | 24.7 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 25.6 ms | 11.6 us | 2.2 KB | 3.91 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.5 ms | 1.4 us | 510 B | 0.99 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.7 ms | 15.3 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 28.5 ms | 8.3 us | 2.8 KB | 3.71 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.1 ms | 2.1 us | 510 B | 1.06 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 130 ms | 403 us | 10.4 MB | 1.00 |  |
| - | ProGPU | 651 ms | 914 us | 472.8 MB | 5.02 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 109 ms | 55.0 us | 1.5 KB | 0.84 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 8.7 ms | 12.5 us | 0 B | 1.00 |  |
| Case=all-states | ProGPU | 12.0 ms | 730 us | 43.3 KB | 1.38 | device: GPU (Apple M1), Metal |
| Case=all-states | ProGPU Readback | 130 ms | 116 us | 263.7 MB | 15.04 | device: GPU (Apple M1), Metal |
| Case=all-states | SkiaSharp | 15.1 ms | 4.4 us | 0 B | 1.74 |  |
| Case=all-states | SkiaSharp GPU | 3.5 ms | 95.1 us | 0 B | 0.40 | device: GPU (Apple M1), Metal |
| Case=all-states | SkiaSharp GPU Readback | 39.9 ms | 118 us | 996 B | 4.59 | device: GPU (Apple M1), Metal |
| Case=mississippi | SDM new | 143 us | 420 ns | 4 B | 1.00 |  |
| Case=mississippi | ProGPU | 1.5 ms | 2.4 us | 3.1 KB | 10.16 | device: GPU (Apple M1), Metal |
| Case=mississippi | ProGPU Readback | 4.6 ms | 19.0 us | 7.6 MB | 31.77 | device: GPU (Apple M1), Metal |
| Case=mississippi | SkiaSharp | 170 us | 161 ns | 5 B | 1.19 |  |
| Case=mississippi | SkiaSharp GPU | 593 us | 6.6 us | 12 B | 4.14 | device: GPU (Apple M1), Metal |
| Case=mississippi | SkiaSharp GPU Readback | 1.5 ms | 33.0 us | 28 B | 10.71 | device: GPU (Apple M1), Metal |
| Case=utah | SDM new | 147 us | 196 ns | 4 B | 1.00 |  |
| Case=utah | ProGPU | 1.4 ms | 13.2 us | 3.1 KB | 9.62 | device: GPU (Apple M1), Metal |
| Case=utah | ProGPU Readback | 4.6 ms | 8.0 us | 7.6 MB | 31.48 | device: GPU (Apple M1), Metal |
| Case=utah | SkiaSharp | 134 us | 16 ns | 4 B | 0.91 |  |
| Case=utah | SkiaSharp GPU | 612 us | 4.7 us | 0 B | 4.17 | device: GPU (Apple M1), Metal |
| Case=utah | SkiaSharp GPU Readback | 1.4 ms | 10.8 us | 18 B | 9.52 | device: GPU (Apple M1), Metal |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 204 us | 61 ns | 0 B | 1.00 |  |
| Case=Decorated | ProGPU | 2.2 ms | 58.2 us | 215.6 KB | 10.76 | device: GPU (Apple M1), Metal |
| Case=Decorated | ProGPU Readback | 2.9 ms | 415 ns | 3.9 MB | 14.33 | device: GPU (Apple M1), Metal |
| Case=Decorated | SkiaSharp | 239 us | 1.0 us | 4.1 KB | 1.17 |  |
| Case=Decorated | SkiaSharp GPU | 1.1 ms | 103 us | 4.1 KB | 5.21 | device: GPU (Apple M1), Metal |
| Case=Decorated | SkiaSharp GPU Readback | 1.5 ms | 38.1 us | 4.1 KB | 7.54 | device: GPU (Apple M1), Metal |
| Case=Outlined | SDM new | 6.8 ms | 2.7 us | 2.2 MB | 1.00 |  |
| Case=Outlined | ProGPU | 18.5 ms | 158 us | 2.1 MB | 2.73 | device: GPU (Apple M1), Metal |
| Case=Outlined | ProGPU Readback | 17.3 ms | 56.9 us | 5.8 MB | 2.55 | device: GPU (Apple M1), Metal |
| Case=Outlined | SkiaSharp | 8.2 ms | 2.5 us | 2.3 KB | 1.21 |  |
| Case=Outlined | SkiaSharp GPU | 5.1 ms | 5.6 us | 2.3 KB | 0.75 | device: GPU (Apple M1), Metal |
| Case=Outlined | SkiaSharp GPU Readback | 5.4 ms | 11.9 us | 2.3 KB | 0.80 | device: GPU (Apple M1), Metal |
| Case=Plain | SDM new | 176 us | 642 ns | 5 B | 1.00 |  |
| Case=Plain | ProGPU | 2.0 ms | 10.1 us | 18.0 KB | 11.60 | device: GPU (Apple M1), Metal |
| Case=Plain | ProGPU Readback | 2.7 ms | 5.2 us | 3.7 MB | 15.07 | device: GPU (Apple M1), Metal |
| Case=Plain | SkiaSharp | 191 us | 46 ns | 4.1 KB | 1.08 |  |
| Case=Plain | SkiaSharp GPU | 1.1 ms | 29.8 us | 4.1 KB | 5.98 | device: GPU (Apple M1), Metal |
| Case=Plain | SkiaSharp GPU Readback | 1.4 ms | 11.9 us | 4.1 KB | 7.92 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SDM new | 185 us | 102 ns | 5 B | 1.00 |  |
| Case=RepeatedGlyphs | ProGPU | 2.0 ms | 16.5 us | 18.0 KB | 10.71 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | ProGPU Readback | 2.7 ms | 3.6 us | 3.7 MB | 14.57 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SkiaSharp | 182 us | 84 ns | 4.1 KB | 0.98 |  |
| Case=RepeatedGlyphs | SkiaSharp GPU | 1.1 ms | 52.5 us | 4.1 KB | 5.79 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SkiaSharp GPU Readback | 1.4 ms | 23.9 us | 4.1 KB | 7.36 | device: GPU (Apple M1), Metal |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 2.2 ms | 2.3 us | 0 B | 1.00 |  |
| Case=DrawBeziers | ProGPU | 1.7 ms | 84.8 us | 134.3 KB | 0.77 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | ProGPU Readback | 2.4 ms | 1.7 us | 3.8 MB | 1.07 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | SkiaSharp | 2.6 ms | 2.1 us | 16.4 KB | 1.17 |  |
| Case=DrawBeziers | SkiaSharp GPU | 6.6 ms | 23.4 us | 16.4 KB | 2.92 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | SkiaSharp GPU Readback | 6.9 ms | 5.8 us | 16.6 KB | 3.06 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SDM new | 464 us | 677 ns | 11 B | 1.00 |  |
| Case=DrawPolygon | ProGPU | 1.8 ms | 6.8 us | 48.7 KB | 3.83 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | ProGPU Readback | 2.4 ms | 2.8 us | 3.7 MB | 5.08 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SkiaSharp | 607 us | 235 ns | 7.0 KB | 1.31 |  |
| Case=DrawPolygon | SkiaSharp GPU | 1.4 ms | 15.6 us | 7.1 KB | 3.05 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SkiaSharp GPU Readback | 2.0 ms | 40.9 us | 7.0 KB | 4.39 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SDM new | 4.2 ms | 1.4 us | 76 B | 1.00 |  |
| Case=EllipseStressTest | ProGPU | 8.1 ms | 40.4 us | 305.6 KB | 1.92 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | ProGPU Readback | 7.3 ms | 3.4 us | 4.0 MB | 1.74 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SkiaSharp | 6.9 ms | 2.8 us | 114 B | 1.65 |  |
| Case=EllipseStressTest | SkiaSharp GPU | 1.8 ms | 13.0 us | 36 B | 0.42 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SkiaSharp GPU Readback | 2.4 ms | 33.0 us | 38 B | 0.57 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SDM new | 1.7 ms | 2.4 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | ProGPU | 1.4 ms | 20.7 us | 5.3 KB | 0.83 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | ProGPU Readback | 2.7 ms | 3.4 us | 3.7 MB | 1.55 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SkiaSharp | 1.6 ms | 264 ns | 870 B | 0.90 |  |
| Case=FillPathGradientBrush | SkiaSharp GPU | 617 us | 8.3 us | 847 B | 0.35 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SkiaSharp GPU Readback | 1.0 ms | 10.4 us | 832 B | 0.60 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SDM new | 473 us | 57 ns | 18 B | 1.00 |  |
| Case=FillRectangle | ProGPU | 3.2 ms | 31.7 us | 607.0 KB | 6.69 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | ProGPU Readback | 3.5 ms | 6.3 us | 4.3 MB | 7.46 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SkiaSharp | 558 us | 152 ns | 13 B | 1.18 |  |
| Case=FillRectangle | SkiaSharp GPU | 2.5 ms | 12.1 us | 38 B | 5.22 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SkiaSharp GPU Readback | 2.6 ms | 21.0 us | 1 B | 5.49 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SDM new | 123 us | 136 ns | 411 B | 1.00 |  |
| Case=FillWithPattern | ProGPU | 1.4 ms | 1.5 us | 3.0 KB | 11.74 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | ProGPU Readback | 2.6 ms | 1.7 us | 3.7 MB | 21.31 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SkiaSharp | 359 us | 159 ns | 201 B | 2.91 |  |
| Case=FillWithPattern | SkiaSharp GPU | 645 us | 13.5 us | 192 B | 5.22 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SkiaSharp GPU Readback | 1.2 ms | 15.0 us | 192 B | 9.77 | device: GPU (Apple M1), Metal |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 7.7 ms | 9.0 us | 56 B | 1.00 |  |
| - | ProGPU | 10.7 ms | 101 us | 3.3 MB | 1.39 | device: GPU (Apple M1), Metal |
| - | ProGPU Readback | 19.8 ms | 46.8 us | 26.2 MB | 2.59 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 19.5 ms | 7.6 us | 88 B | 2.55 |  |
| - | SkiaSharp GPU | 8.9 ms | 24.6 us | 88 B | 1.16 | device: GPU (Apple M1), Metal |
| - | SkiaSharp GPU Readback | 10.8 ms | 17.8 us | 376 B | 1.40 | device: GPU (Apple M1), Metal |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 1.5 ms | 617 ns | 120.4 KB | 1.00 | worst frame 1.76 ms, p99 1.68 ms, over 425 frames |
| Case=AnimationTick | SDM GPU | 1.5 ms | 205 ns | 120.4 KB | 1.00 | worst frame 1.77 ms, p99 1.68 ms, over 425 frames; CPU |
| Case=AnimationTick | ProGPU | 10.1 ms | 134 us | 274.9 KB | 6.75 | worst frame 19.32 ms, p99 18.04 ms, over 232 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | ProGPU Readback | 17.0 ms | 196 us | 16.1 MB | 11.29 | worst frame 24.30 ms, p99 24.30 ms, over 76 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | SkiaSharp | 2.9 ms | 1.7 us | 17.1 KB | 1.90 | worst frame 3.01 ms, p99 2.93 ms, over 436 frames |
| Case=AnimationTick | SkiaSharp GPU | 2.2 ms | 120 us | 17.1 KB | 1.45 | worst frame 4.48 ms, p99 3.16 ms, over 1208 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | SkiaSharp GPU Readback | 2.7 ms | 29.8 us | 17.2 KB | 1.80 | worst frame 3.85 ms, p99 3.65 ms, over 694 frames; device: GPU (Apple M1), Metal |
| Case=DataGrid | SDM new | 1.5 ms | 1.7 us | 319.1 KB | 1.00 |  |
| Case=DataGrid | SDM GPU | 1.6 ms | 900 ns | 319.1 KB | 1.01 | CPU |
| Case=DataGrid | ProGPU | 6.1 ms | 143 us | 3.5 MB | 3.97 | device: GPU (Apple M1), Metal |
| Case=DataGrid | ProGPU Readback | 13.3 ms | 117 us | 19.3 MB | 8.64 | device: GPU (Apple M1), Metal |
| Case=DataGrid | SkiaSharp | 1.5 ms | 3.5 us | 81.3 KB | 0.95 |  |
| Case=DataGrid | SkiaSharp GPU | 2.9 ms | 81.5 us | 81.3 KB | 1.88 | device: GPU (Apple M1), Metal |
| Case=DataGrid | SkiaSharp GPU Readback | 3.5 ms | 5.9 us | 81.3 KB | 2.26 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SDM new | 98.1 us | 168 ns | 21.9 KB | 1.00 |  |
| Case=DirtyRegion | SDM GPU | 99.1 us | 71 ns | 21.9 KB | 1.01 | CPU |
| Case=DirtyRegion | ProGPU | 1.9 ms | 15.8 us | 56.8 KB | 19.58 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | ProGPU Readback | 8.6 ms | 5.6 us | 15.9 MB | 87.47 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SkiaSharp | 93.6 us | 62 ns | 2.8 KB | 0.95 |  |
| Case=DirtyRegion | SkiaSharp GPU | 845 us | 38.1 us | 2.8 KB | 8.62 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SkiaSharp GPU Readback | 1.9 ms | 36.6 us | 2.8 KB | 19.68 | device: GPU (Apple M1), Metal |
| Case=Effects | SDM new | 2.7 ms | 3.3 us | 138.0 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM GPU | 2.7 ms | 4.4 us | 138.0 KB | 1.01 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; CPU |
| Case=Effects | ProGPU | 38.4 ms | 77.9 us | 15.3 MB | 14.34 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | ProGPU Readback | 47.1 ms | 113 us | 31.1 MB | 17.60 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | SkiaSharp | 13.9 ms | 3.2 us | 17.4 KB | 5.21 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SkiaSharp GPU | 3.2 ms | 17.6 us | 17.1 KB | 1.20 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (Apple M1), Metal |
| Case=Effects | SkiaSharp GPU Readback | 3.3 ms | 21.9 us | 17.0 KB | 1.23 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SDM new | 4.4 ms | 1.7 us | 126.7 KB | 1.00 |  |
| Case=OpacityLayers | SDM GPU | 4.4 ms | 6.0 us | 126.7 KB | 0.99 | CPU |
| Case=OpacityLayers | ProGPU | 38.0 ms | 208 us | 2.3 MB | 8.58 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | ProGPU Readback | 44.9 ms | 184 us | 18.2 MB | 10.15 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SkiaSharp | 5.4 ms | 1.8 us | 5.8 KB | 1.22 |  |
| Case=OpacityLayers | SkiaSharp GPU | 6.2 ms | 48.2 us | 5.7 KB | 1.41 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SkiaSharp GPU Readback | 7.1 ms | 4.9 us | 5.8 KB | 1.60 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SDM new | 1.4 ms | 1.2 us | 118.9 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM GPU | 1.5 ms | 3.5 us | 118.9 KB | 1.01 | CPU |
| Case=WindowFrame-1080p | ProGPU | 5.1 ms | 15.2 us | 254.0 KB | 3.54 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | ProGPU Readback | 10.7 ms | 6.0 us | 16.1 MB | 7.45 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SkiaSharp | 2.8 ms | 2.3 us | 17.2 KB | 1.97 |  |
| Case=WindowFrame-1080p | SkiaSharp GPU | 2.5 ms | 5.8 us | 17.2 KB | 1.75 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SkiaSharp GPU Readback | 2.7 ms | 19.5 us | 17.2 KB | 1.91 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SDM new | 4.0 ms | 3.8 us | 119.0 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM GPU | 4.0 ms | 3.4 us | 119.0 KB | 1.00 | CPU |
| Case=WindowFrame-4K | ProGPU | 7.6 ms | 29.7 us | 254.2 KB | 1.90 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | ProGPU Readback | 34.7 ms | 61.7 us | 63.5 MB | 8.70 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SkiaSharp | 11.0 ms | 2.4 us | 17.4 KB | 2.75 |  |
| Case=WindowFrame-4K | SkiaSharp GPU | 3.1 ms | 18.0 us | 17.2 KB | 0.78 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SkiaSharp GPU Readback | 6.1 ms | 96.6 us | 17.3 KB | 1.54 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SDM new | 2.2 ms | 415 ns | 123.2 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM GPU | 2.2 ms | 6.9 us | 123.2 KB | 1.01 | CPU |
| Case=WindowFrameZoom-1.25 | ProGPU | 6.4 ms | 49.1 us | 254.0 KB | 2.95 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 15.8 ms | 11.7 us | 25.0 MB | 7.32 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.8 ms | 851 ns | 17.2 KB | 2.20 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU | 2.6 ms | 40.6 us | 17.2 KB | 1.22 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU Readback | 3.9 ms | 16.6 us | 17.2 KB | 1.81 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SDM new | 3.0 ms | 1.1 us | 123.3 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM GPU | 3.0 ms | 6.9 us | 123.3 KB | 1.00 | CPU |
| Case=WindowFrameZoom-1.5 | ProGPU | 7.7 ms | 19.1 us | 254.1 KB | 2.53 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 21.8 ms | 22.1 us | 35.8 MB | 7.20 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.5 ms | 3.1 us | 17.2 KB | 2.14 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU | 2.9 ms | 20.5 us | 17.1 KB | 0.95 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU Readback | 4.4 ms | 17.6 us | 17.2 KB | 1.46 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SDM new | 5.3 ms | 2.0 us | 65.4 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM GPU | 5.3 ms | 6.6 us | 65.4 KB | 1.00 | CPU |
| Case=WindowFrameZoom-2.0 | ProGPU | 10.0 ms | 447 us | 254.4 KB | 1.88 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 37.3 ms | 49.0 us | 63.5 MB | 7.04 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.4 ms | 4.2 us | 17.5 KB | 2.35 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU | 3.3 ms | 21.5 us | 17.2 KB | 0.63 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU Readback | 6.5 ms | 17.1 us | 17.3 KB | 1.23 | device: GPU (Apple M1), Metal |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 73.2 us | 288 ns | 328 B | 1.00 |  |
| Case=Crop | SDM GPU | 73.8 us | 310 ns | 328 B | 1.01 | CPU |
| Case=Crop | ProGPU | 8.0 ms | 11.6 us | 10.7 MB | 109.02 | device: GPU (Apple M1), Metal |
| Case=Crop | ProGPU Readback | 8.0 ms | 1.3 us | 10.7 MB | 109.12 | device: GPU (Apple M1), Metal |
| Case=Crop | SkiaSharp | 253 us | 1.1 us | 184 B | 3.46 |  |
| Case=Crop | SkiaSharp GPU | 548 us | 19.4 us | 1.6 KB | 7.48 | device: GPU (Apple M1), Metal |
| Case=Crop | SkiaSharp GPU Readback | 1.1 ms | 20.4 us | 1.6 KB | 14.78 | device: GPU (Apple M1), Metal |
| Case=Crop | Magick | 2.9 ms | 2.0 us | 2.2 KB | 40.03 |  |
| Case=Crop | NetVips | 204 us | 246 ns | 2.1 KB | 2.79 |  |
| Case=Resize | SDM new | 2.5 ms | 16.7 us | 1.1 MB | 1.00 |  |
| Case=Resize | SDM GPU | 2.0 ms | 27.6 us | 1.1 MB | 0.82 | CPU |
| Case=Resize | ProGPU | 3.9 ms | 58.5 us | 689.1 KB | 1.58 | device: GPU (Apple M1), Metal |
| Case=Resize | ProGPU Readback | 2.3 ms | 3.3 us | 2.0 MB | 0.92 | device: GPU (Apple M1), Metal |
| Case=Resize | SkiaSharp | 2.6 ms | 77 ns | 260 B | 1.03 |  |
| Case=Resize | SkiaSharp GPU | 763 us | 3.6 us | 1.6 KB | 0.31 | device: GPU (Apple M1), Metal |
| Case=Resize | SkiaSharp GPU Readback | 952 us | 3.8 us | 1.6 KB | 0.39 | device: GPU (Apple M1), Metal |
| Case=Resize | Magick | 33.7 ms | 14.7 us | 3.0 KB | 13.65 |  |
| Case=Resize | NetVips | 5.5 ms | 1.8 us | 2.3 KB | 2.24 |  |
| Case=Rotate | SDM new | 4.0 ms | 2.8 us | 366.3 KB | 1.00 |  |
| Case=Rotate | SDM GPU | 4.0 ms | 6.1 us | 367.1 KB | 1.00 | CPU |
| Case=Rotate | ProGPU | 8.9 ms | 6.4 us | 22.2 MB | 2.25 | device: GPU (Apple M1), Metal |
| Case=Rotate | ProGPU Readback | 29.9 ms | 43.7 us | 66.7 MB | 7.51 | device: GPU (Apple M1), Metal |
| Case=Rotate | SkiaSharp | 8.8 ms | 38.2 us | 526 B | 2.22 |  |
| Case=Rotate | SkiaSharp GPU | 829 us | 1.2 us | 1.6 KB | 0.21 | device: GPU (Apple M1), Metal |
| Case=Rotate | SkiaSharp GPU Readback | 4.2 ms | 10.7 us | 1.7 KB | 1.06 | device: GPU (Apple M1), Metal |
| Case=Rotate | Magick | 586 ms | 1.0 ms | 5.9 KB | 147.46 |  |
| Case=Rotate | NetVips | 28.2 ms | 44.4 us | 2.9 KB | 7.08 |  |
| Case=Skew | SDM new | 3.3 ms | 8.2 us | 297.6 KB | 1.00 |  |
| Case=Skew | SDM GPU | 3.3 ms | 735 ns | 297.4 KB | 1.00 | CPU |
| Case=Skew | ProGPU | 6.6 ms | 31.7 us | 16.8 MB | 1.98 | device: GPU (Apple M1), Metal |
| Case=Skew | ProGPU Readback | 22.9 ms | 45.9 us | 50.3 MB | 6.86 | device: GPU (Apple M1), Metal |
| Case=Skew | SkiaSharp | 7.5 ms | 4.2 us | 407 B | 2.24 |  |
| Case=Skew | SkiaSharp GPU | 889 us | 7.4 us | 1.6 KB | 0.27 | device: GPU (Apple M1), Metal |
| Case=Skew | SkiaSharp GPU Readback | 3.7 ms | 7.3 us | 1.7 KB | 1.11 | device: GPU (Apple M1), Metal |
| Case=Skew | Magick | 588 ms | 187 us | 5.9 KB | 175.80 |  |
| Case=Skew | NetVips | 25.3 ms | 19.0 us | 2.6 KB | 7.57 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 3.7 ms | 2.9 us | 8.1 KB | 1.00 |  |
| Case=Blur-1080p | SDM GPU | 3.7 ms | 5.7 us | 8.2 KB | 1.01 | CPU |
| Case=Blur-1080p | SkiaSharp | 49.2 ms | 21.0 us | 296 B | 13.40 |  |
| Case=Blur-1080p | SkiaSharp GPU | 1.5 ms | 16.2 us | 296 B | 0.40 | device: GPU (Apple M1), Metal |
| Case=Blur-1080p | SkiaSharp GPU Readback | 2.7 ms | 5.2 us | 342 B | 0.73 | device: GPU (Apple M1), Metal |
| Case=Blur-4K | SDM new | 18.2 ms | 20.1 us | 8.7 KB | 1.00 |  |
| Case=Blur-4K | SDM GPU | 18.3 ms | 7.8 us | 9.2 KB | 1.01 | CPU |
| Case=Blur-4K | SkiaSharp | 198 ms | 1.0 ms | 4.5 KB | 10.86 |  |
| Case=Blur-4K | SkiaSharp GPU | 2.4 ms | 18.7 us | 368 B | 0.13 | device: GPU (Apple M1), Metal |
| Case=Blur-4K | SkiaSharp GPU Readback | 6.3 ms | 15.6 us | 469 B | 0.35 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SDM new | 2.9 ms | 4.0 us | 1.2 MB | 1.00 |  |
| Case=Enlarge-1080p | SDM GPU | 2.9 ms | 6.2 us | 1.2 MB | 0.99 | CPU |
| Case=Enlarge-1080p | ProGPU | 7.8 ms | 26.5 us | 984 B | 2.65 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | ProGPU Readback | 16.8 ms | 308 us | 15.8 MB | 5.74 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SkiaSharp | 31.2 ms | 5.4 us | 1.2 KB | 10.65 |  |
| Case=Enlarge-1080p | SkiaSharp GPU | 1.4 ms | 2.5 us | 154 B | 0.48 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SkiaSharp GPU Readback | 3.2 ms | 10.1 us | 112 B | 1.10 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SDM new | 10.6 ms | 29.3 us | 2.4 MB | 1.00 |  |
| Case=Enlarge-4K | SDM GPU | 10.4 ms | 37.5 us | 2.4 MB | 0.98 | CPU |
| Case=Enlarge-4K | ProGPU | 25.7 ms | 23.9 us | 984 B | 2.43 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | ProGPU Readback | 55.0 ms | 103 us | 63.3 MB | 5.21 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SkiaSharp | 125 ms | 97.6 us | 3.7 KB | 11.88 |  |
| Case=Enlarge-4K | SkiaSharp GPU | 2.2 ms | 1.4 us | 176 B | 0.21 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SkiaSharp GPU Readback | 8.6 ms | 7.0 us | 304 B | 0.81 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SDM new | 8.0 ms | 17.3 us | 293.2 KB | 1.00 |  |
| Case=Rotate-1080p | SDM GPU | 8.0 ms | 2.7 us | 284.6 KB | 1.00 | CPU |
| Case=Rotate-1080p | ProGPU | 6.6 ms | 5.9 us | 1.1 KB | 0.82 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | ProGPU Readback | 15.9 ms | 76.2 us | 15.8 MB | 1.99 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SkiaSharp | 30.1 ms | 3.5 us | 1.0 KB | 3.76 |  |
| Case=Rotate-1080p | SkiaSharp GPU | 1.4 ms | 4.7 us | 112 B | 0.17 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SkiaSharp GPU Readback | 3.2 ms | 51.0 us | 132 B | 0.40 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SDM new | 32.2 ms | 122 us | 493.9 KB | 1.00 |  |
| Case=Rotate-4K | SDM GPU | 21.2 ms | 65.5 us | 36.4 KB | 0.66 | GPU calls per operation: 1 |
| Case=Rotate-4K | ProGPU | 24.4 ms | 10.1 us | 984 B | 0.76 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | ProGPU Readback | 53.7 ms | 62.0 us | 63.3 MB | 1.67 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SkiaSharp | 122 ms | 28.9 us | 3.7 KB | 3.79 |  |
| Case=Rotate-4K | SkiaSharp GPU | 2.3 ms | 2.9 us | 112 B | 0.07 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SkiaSharp GPU Readback | 8.3 ms | 27.6 us | 322 B | 0.26 | device: GPU (Apple M1), Metal |
| Case=Shadow-1080p | SDM new | 4.9 ms | 8.1 us | 10.5 KB | 1.00 |  |
| Case=Shadow-1080p | SDM GPU | 4.8 ms | 952 ns | 10.4 KB | 0.99 | CPU |
| Case=Shadow-1080p | SkiaSharp | 43.7 ms | 22.8 us | 1.2 KB | 8.96 |  |
| Case=Shadow-1080p | SkiaSharp GPU | 1.5 ms | 4.3 us | 112 B | 0.31 | device: GPU (Apple M1), Metal |
| Case=Shadow-1080p | SkiaSharp GPU Readback | 2.9 ms | 32.6 us | 137 B | 0.59 | device: GPU (Apple M1), Metal |
| Case=Shadow-4K | SDM new | 22.0 ms | 31.0 us | 11.1 KB | 1.00 |  |
| Case=Shadow-4K | SDM GPU | 21.9 ms | 21.4 us | 11.1 KB | 1.00 | CPU |
| Case=Shadow-4K | SkiaSharp | 184 ms | 633 us | 4.3 KB | 8.36 |  |
| Case=Shadow-4K | SkiaSharp GPU | 3.2 ms | 1.4 us | 174 B | 0.15 | device: GPU (Apple M1), Metal |
| Case=Shadow-4K | SkiaSharp GPU Readback | 6.9 ms | 2.6 us | 293 B | 0.32 | device: GPU (Apple M1), Metal |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 1.6 ms | 4.3 us | 319.1 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SDM GPU | 1.6 ms | 5.5 us | 319.1 KB | 1.01 | CPU |
| Workers=1, Workload=DataGrid | ProGPU | 6.1 ms | 122 us | 3.5 MB | 3.92 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | ProGPU Readback | 13.6 ms | 107 us | 19.3 MB | 8.73 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.5 ms | 4.2 us | 81.3 KB | 0.96 |  |
| Workers=1, Workload=DataGrid | SkiaSharp GPU | 2.2 ms | 61.2 us | 81.3 KB | 1.44 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | SkiaSharp GPU Readback | 3.4 ms | 15.3 us | 81.3 KB | 2.19 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SDM new | 1.9 ms | 6.6 us | 62 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM GPU | 1.9 ms | 523 ns | 62 B | 0.99 | CPU |
| Workers=1, Workload=DrawScene | ProGPU | 3.8 ms | 65.4 us | 236.3 KB | 1.99 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | ProGPU Readback | 3.9 ms | 3.1 us | 3.9 MB | 2.05 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.0 ms | 1.0 us | 8.3 KB | 1.55 |  |
| Workers=1, Workload=DrawScene | SkiaSharp GPU | 2.3 ms | 25.7 us | 8.3 KB | 1.19 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SkiaSharp GPU Readback | 2.7 ms | 11.3 us | 8.3 KB | 1.38 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SDM new | 2.7 ms | 1.0 us | 137.9 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM GPU | 2.8 ms | 39.6 us | 138.0 KB | 1.06 | CPU |
| Workers=1, Workload=Effects | ProGPU | 38.4 ms | 84.7 us | 15.3 MB | 14.32 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | ProGPU Readback | 47.8 ms | 90.2 us | 31.1 MB | 17.85 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SkiaSharp | 14.0 ms | 728 ns | 17.4 KB | 5.21 |  |
| Workers=1, Workload=Effects | SkiaSharp GPU | 3.2 ms | 4.3 us | 17.1 KB | 1.19 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SkiaSharp GPU Readback | 3.7 ms | 74.6 us | 17.1 KB | 1.37 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | SDM new | 24.2 ms | 28.0 us | 436.1 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 24.2 ms | 26.7 us | 436.1 KB | 1.00 | CPU |
| Workers=1, Workload=LoadResizeSave | ProGPU | 114 ms | 278 us | 57.4 MB | 4.71 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 114 ms | 202 us | 57.4 MB | 4.73 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 26.0 ms | 3.8 us | 3.0 KB | 1.07 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 4.5 ms | 3.5 us | 126.7 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM GPU | 4.6 ms | 18.3 us | 126.7 KB | 1.01 | CPU |
| Workers=1, Workload=OpacityLayers | ProGPU | 38.0 ms | 141 us | 2.3 MB | 8.38 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 45.2 ms | 173 us | 18.2 MB | 9.96 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 5.5 ms | 25.2 us | 5.8 KB | 1.21 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU | 6.0 ms | 33.7 us | 5.7 KB | 1.33 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU Readback | 7.1 ms | 13.3 us | 5.8 KB | 1.57 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SDM new | 1.4 ms | 1.6 us | 118.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM GPU | 1.4 ms | 4.6 us | 118.9 KB | 1.01 | CPU |
| Workers=1, Workload=WindowFrame | ProGPU | 5.1 ms | 104 us | 254.0 KB | 3.59 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 11.0 ms | 10.5 us | 16.1 MB | 7.74 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SkiaSharp | 2.8 ms | 319 ns | 17.2 KB | 2.01 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU | 2.4 ms | 32.7 us | 17.2 KB | 1.68 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU Readback | 2.7 ms | 27.7 us | 17.2 KB | 1.92 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SDM new | 4.0 ms | 1.0 us | 119.0 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM GPU | 4.0 ms | 1.3 us | 119.0 KB | 1.00 | CPU |
| Workers=1, Workload=WindowFrame4K | ProGPU | 7.5 ms | 16.4 us | 254.2 KB | 1.89 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 35.0 ms | 84.0 us | 63.5 MB | 8.74 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 11.0 ms | 2.6 us | 17.4 KB | 2.75 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU | 3.0 ms | 1.3 us | 17.2 KB | 0.76 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU Readback | 6.2 ms | 10.1 us | 17.3 KB | 1.55 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 5.2 ms | 1.2 us | 65.4 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM GPU | 5.2 ms | 12.0 us | 65.4 KB | 1.01 | CPU |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 9.6 ms | 538 us | 254.3 KB | 1.87 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 37.2 ms | 70.8 us | 63.5 MB | 7.23 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 12.5 ms | 7.1 us | 17.5 KB | 2.43 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU | 3.4 ms | 10.3 us | 17.2 KB | 0.66 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 6.3 ms | 9.5 us | 17.3 KB | 1.23 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SDM new | 13.5 ms | 26.3 us | 5.0 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM GPU | 13.6 ms | 34.8 us | 5.0 MB | 1.01 | CPU |
| Workers=16, Workload=DataGrid | ProGPU | 62.4 ms | 7.4 ms | 55.4 MB | 4.63 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | ProGPU Readback | 90.7 ms | 4.3 ms | 308.5 MB | 6.73 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SkiaSharp | 65.5 ms | 160 us | 1.3 MB | 4.86 |  |
| Workers=16, Workload=DataGrid | SkiaSharp GPU | 75.0 ms | 213 us | 1.3 MB | 5.56 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SkiaSharp GPU Readback | 87.8 ms | 96.3 us | 1.3 MB | 6.51 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SDM new | 23.7 ms | 124 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM GPU | 23.4 ms | 93.5 us | 2.0 MB | 0.99 | CPU |
| Workers=16, Workload=Effects | ProGPU | 162 ms | 6.7 ms | 244.1 MB | 6.84 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | ProGPU Readback | 186 ms | 1.3 ms | 497.2 MB | 7.86 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SkiaSharp | 66.9 ms | 651 us | 275.4 KB | 2.82 |  |
| Workers=16, Workload=Effects | SkiaSharp GPU | 31.6 ms | 99.1 us | 273.9 KB | 1.33 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SkiaSharp GPU Readback | 36.1 ms | 101 us | 273.9 KB | 1.52 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SDM new | 29.9 ms | 123 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM GPU | 30.0 ms | 309 us | 2.0 MB | 1.00 | CPU |
| Workers=16, Workload=OpacityLayers | ProGPU | 525 ms | 16.3 ms | 37.3 MB | 17.54 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 546 ms | 10.0 ms | 290.3 MB | 18.25 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 36.2 ms | 172 us | 91.1 KB | 1.21 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU | 50.5 ms | 246 us | 90.5 KB | 1.69 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU Readback | 55.2 ms | 356 us | 91.0 KB | 1.84 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SDM new | 15.5 ms | 90.0 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM GPU | 15.4 ms | 60.6 us | 1.9 MB | 1.00 | CPU |
| Workers=16, Workload=WindowFrame | ProGPU | 44.5 ms | 32.3 us | 4.0 MB | 2.88 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 49.9 ms | 319 us | 257.1 MB | 3.23 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SkiaSharp | 31.8 ms | 149 us | 274.8 KB | 2.06 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU | 20.7 ms | 21.4 us | 274.3 KB | 1.34 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU Readback | 32.9 ms | 96.2 us | 274.7 KB | 2.13 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SDM new | 49.2 ms | 63.7 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM GPU | 49.6 ms | 364 us | 1.9 MB | 1.01 | CPU |
| Workers=16, Workload=WindowFrame4K | ProGPU | 75.3 ms | 5.0 ms | 4.0 MB | 1.53 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 134 ms | 1.0 ms | 1016.5 MB | 2.72 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 79.4 ms | 622 us | 275.9 KB | 1.61 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU | 28.5 ms | 27.4 us | 274.7 KB | 0.58 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU Readback | 76.5 ms | 988 us | 275.7 KB | 1.55 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 59.2 ms | 301 us | 1.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM GPU | 60.4 ms | 91.5 us | 1.0 MB | 1.02 | CPU |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 103 ms | 805 us | 4.0 MB | 1.74 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 134 ms | 1.9 ms | 1016.5 MB | 2.26 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 92.1 ms | 443 us | 275.9 KB | 1.56 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU | 30.1 ms | 814 us | 274.7 KB | 0.51 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 76.1 ms | 472 us | 275.7 KB | 1.29 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SDM new | 1.8 ms | 1.5 us | 638.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM GPU | 1.8 ms | 852 ns | 638.2 KB | 0.98 | CPU |
| Workers=2, Workload=DataGrid | ProGPU | 9.6 ms | 610 us | 7.0 MB | 5.23 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | ProGPU Readback | 19.3 ms | 78.6 us | 38.6 MB | 10.54 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SkiaSharp | 3.6 ms | 11.6 us | 162.6 KB | 1.96 |  |
| Workers=2, Workload=DataGrid | SkiaSharp GPU | 5.1 ms | 6.7 us | 162.6 KB | 2.78 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SkiaSharp GPU Readback | 7.1 ms | 7.5 us | 162.7 KB | 3.86 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SDM new | 2.0 ms | 1.2 us | 75 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM GPU | 2.0 ms | 673 ns | 75 B | 1.00 | CPU |
| Workers=2, Workload=DrawScene | ProGPU | 6.7 ms | 56.1 us | 472.6 KB | 3.36 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | ProGPU Readback | 5.4 ms | 7.2 us | 7.8 MB | 2.74 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.1 ms | 539 ns | 16.7 KB | 1.58 |  |
| Workers=2, Workload=DrawScene | SkiaSharp GPU | 3.0 ms | 20.7 us | 16.6 KB | 1.51 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SkiaSharp GPU Readback | 3.1 ms | 9.8 us | 16.6 KB | 1.59 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SDM new | 4.3 ms | 2.0 us | 265.9 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM GPU | 4.3 ms | 2.7 us | 266.1 KB | 1.00 | CPU |
| Workers=2, Workload=Effects | ProGPU | 44.9 ms | 200 us | 30.5 MB | 10.49 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | ProGPU Readback | 53.6 ms | 242 us | 62.2 MB | 12.52 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SkiaSharp | 15.4 ms | 14.1 us | 34.5 KB | 3.59 |  |
| Workers=2, Workload=Effects | SkiaSharp GPU | 5.3 ms | 39.0 us | 34.2 KB | 1.23 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SkiaSharp GPU Readback | 5.9 ms | 8.6 us | 34.2 KB | 1.39 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | SDM new | 25.1 ms | 7.5 us | 871.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM GPU | 25.0 ms | 7.3 us | 871.6 KB | 1.00 | CPU |
| Workers=2, Workload=LoadResizeSave | ProGPU | 126 ms | 607 us | 114.8 MB | 5.02 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 124 ms | 196 us | 114.8 MB | 4.96 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 28.2 ms | 8.6 us | 5.7 KB | 1.13 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 5.6 ms | 1.8 us | 253.0 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM GPU | 5.8 ms | 3.9 us | 253.0 KB | 1.03 | CPU |
| Workers=2, Workload=OpacityLayers | ProGPU | 69.2 ms | 1.4 ms | 4.6 MB | 12.27 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 74.7 ms | 1.7 ms | 36.3 MB | 13.24 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 6.2 ms | 3.3 us | 11.4 KB | 1.10 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU | 10.3 ms | 22.8 us | 11.5 KB | 1.82 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU Readback | 12.1 ms | 50.6 us | 11.5 KB | 2.15 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SDM new | 1.7 ms | 942 ns | 237.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM GPU | 1.7 ms | 793 ns | 237.7 KB | 1.00 | CPU |
| Workers=2, Workload=WindowFrame | ProGPU | 6.7 ms | 19.6 us | 507.9 KB | 3.95 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 13.1 ms | 26.3 us | 32.1 MB | 7.78 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SkiaSharp | 3.5 ms | 2.7 us | 34.3 KB | 2.04 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU | 2.9 ms | 34.9 us | 34.2 KB | 1.70 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU Readback | 4.1 ms | 12.4 us | 34.3 KB | 2.40 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SDM new | 5.5 ms | 3.4 us | 237.9 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM GPU | 5.6 ms | 3.0 us | 237.9 KB | 1.00 | CPU |
| Workers=2, Workload=WindowFrame4K | ProGPU | 12.4 ms | 48.1 us | 508.2 KB | 2.24 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 41.0 ms | 63.7 us | 127.1 MB | 7.39 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 14.0 ms | 12.7 us | 34.6 KB | 2.52 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU | 4.3 ms | 51.5 us | 34.3 KB | 0.77 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU Readback | 10.3 ms | 14.9 us | 34.5 KB | 1.87 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 7.3 ms | 2.7 us | 130.7 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM GPU | 7.4 ms | 1.1 us | 130.7 KB | 1.01 | CPU |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 16.7 ms | 430 us | 508.5 KB | 2.28 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 41.4 ms | 288 us | 127.1 MB | 5.65 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 16.1 ms | 12.8 us | 34.7 KB | 2.20 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU | 5.0 ms | 24.5 us | 34.3 KB | 0.68 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 10.8 ms | 12.5 us | 34.5 KB | 1.48 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SDM new | 3.0 ms | 13.3 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM GPU | 3.0 ms | 274 ns | 1.2 MB | 1.01 | CPU |
| Workers=4, Workload=DataGrid | ProGPU | 16.2 ms | 996 us | 13.8 MB | 5.42 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | ProGPU Readback | 27.5 ms | 525 us | 77.1 MB | 9.24 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SkiaSharp | 16.1 ms | 22.2 us | 325.5 KB | 5.39 |  |
| Workers=4, Workload=DataGrid | SkiaSharp GPU | 18.8 ms | 27.3 us | 325.5 KB | 6.30 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SkiaSharp GPU Readback | 21.4 ms | 152 us | 325.6 KB | 7.17 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SDM new | 2.2 ms | 1.8 us | 75 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM GPU | 2.2 ms | 5.4 us | 75 B | 1.01 | CPU |
| Workers=4, Workload=DrawScene | ProGPU | 11.8 ms | 14.6 us | 945.4 KB | 5.40 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | ProGPU Readback | 8.1 ms | 74.0 us | 15.6 MB | 3.72 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SkiaSharp | 3.4 ms | 4.7 us | 33.2 KB | 1.56 |  |
| Workers=4, Workload=DrawScene | SkiaSharp GPU | 4.1 ms | 27.4 us | 33.2 KB | 1.86 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SkiaSharp GPU Readback | 4.0 ms | 18.7 us | 33.1 KB | 1.83 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SDM new | 6.3 ms | 7.7 us | 510.8 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM GPU | 6.4 ms | 6.5 us | 511.9 KB | 1.00 | CPU |
| Workers=4, Workload=Effects | ProGPU | 56.1 ms | 405 us | 61.0 MB | 8.84 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | ProGPU Readback | 63.9 ms | 256 us | 124.3 MB | 10.07 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SkiaSharp | 19.5 ms | 77.0 us | 68.7 KB | 3.08 |  |
| Workers=4, Workload=Effects | SkiaSharp GPU | 9.8 ms | 69.5 us | 68.4 KB | 1.55 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SkiaSharp GPU Readback | 13.1 ms | 93.5 us | 68.5 KB | 2.06 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | SDM new | 26.7 ms | 24.2 us | 1.7 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM GPU | 26.6 ms | 63.4 us | 1.7 MB | 1.00 | CPU |
| Workers=4, Workload=LoadResizeSave | ProGPU | 143 ms | 168 us | 229.6 MB | 5.35 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 144 ms | 203 us | 229.6 MB | 5.38 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 30.5 ms | 8.1 us | 10.4 KB | 1.14 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 7.7 ms | 18.5 us | 505.9 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM GPU | 7.7 ms | 8.4 us | 505.9 KB | 1.00 | CPU |
| Workers=4, Workload=OpacityLayers | ProGPU | 138 ms | 1.6 ms | 9.3 MB | 17.93 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 142 ms | 1.4 ms | 72.6 MB | 18.49 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 9.6 ms | 10.4 us | 22.8 KB | 1.26 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU | 13.2 ms | 48.9 us | 22.8 KB | 1.72 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU Readback | 15.6 ms | 170 us | 22.9 KB | 2.03 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SDM new | 3.1 ms | 2.2 us | 475.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM GPU | 3.1 ms | 10.1 us | 475.5 KB | 1.00 | CPU |
| Workers=4, Workload=WindowFrame | ProGPU | 12.5 ms | 54.8 us | 1015.7 KB | 4.09 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 18.2 ms | 97.1 us | 64.3 MB | 5.93 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SkiaSharp | 7.6 ms | 30.1 us | 68.6 KB | 2.48 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU | 5.8 ms | 2.9 us | 68.6 KB | 1.90 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU Readback | 8.8 ms | 56.7 us | 68.7 KB | 2.88 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SDM new | 10.3 ms | 3.8 us | 475.8 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM GPU | 10.3 ms | 1.6 us | 475.8 KB | 1.00 | CPU |
| Workers=4, Workload=WindowFrame4K | ProGPU | 22.8 ms | 265 us | 1016.3 KB | 2.21 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 49.8 ms | 35.7 us | 254.1 MB | 4.83 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 20.9 ms | 21.6 us | 69.0 KB | 2.02 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU | 8.7 ms | 14.7 us | 68.7 KB | 0.84 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU Readback | 20.1 ms | 89.1 us | 69.0 KB | 1.95 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 13.0 ms | 3.8 us | 261.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM GPU | 13.0 ms | 2.5 us | 261.6 KB | 1.00 | CPU |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 29.0 ms | 111 us | 1016.4 KB | 2.24 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 54.3 ms | 108 us | 254.1 MB | 4.18 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 23.3 ms | 28.9 us | 69.1 KB | 1.80 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU | 9.8 ms | 8.1 us | 68.7 KB | 0.75 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 20.5 ms | 55.7 us | 69.0 KB | 1.58 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SDM new | 6.9 ms | 8.8 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM GPU | 7.0 ms | 66.3 us | 2.5 MB | 1.02 | CPU |
| Workers=8, Workload=DataGrid | ProGPU | 28.5 ms | 1.2 ms | 27.7 MB | 4.14 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | ProGPU Readback | 50.1 ms | 3.1 ms | 154.2 MB | 7.27 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SkiaSharp | 32.7 ms | 90.0 us | 651.1 KB | 4.75 |  |
| Workers=8, Workload=DataGrid | SkiaSharp GPU | 37.3 ms | 186 us | 651.0 KB | 5.42 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SkiaSharp GPU Readback | 43.0 ms | 583 us | 651.0 KB | 6.23 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SDM new | 12.8 ms | 51.4 us | 1017.5 KB | 1.00 |  |
| Workers=8, Workload=Effects | SDM GPU | 12.7 ms | 68.4 us | 1017.4 KB | 1.00 | GPU calls per operation: 0.08 |
| Workers=8, Workload=Effects | ProGPU | 91.6 ms | 3.2 ms | 122.1 MB | 7.18 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | ProGPU Readback | 108 ms | 2.8 ms | 248.6 MB | 8.44 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SkiaSharp | 33.3 ms | 388 us | 137.5 KB | 2.61 |  |
| Workers=8, Workload=Effects | SkiaSharp GPU | 18.9 ms | 597 us | 136.8 KB | 1.48 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SkiaSharp GPU Readback | 19.6 ms | 545 us | 136.8 KB | 1.53 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SDM new | 15.3 ms | 20.5 us | 1011.8 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM GPU | 15.4 ms | 52.0 us | 1011.7 KB | 1.01 | CPU |
| Workers=8, Workload=OpacityLayers | ProGPU | 265 ms | 7.3 ms | 18.5 MB | 17.26 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 266 ms | 6.9 ms | 145.2 MB | 17.33 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 18.1 ms | 133 us | 45.5 KB | 1.18 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU | 25.4 ms | 62.2 us | 45.6 KB | 1.66 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU Readback | 25.5 ms | 129 us | 45.6 KB | 1.67 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SDM new | 7.6 ms | 25.5 us | 950.9 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM GPU | 7.6 ms | 13.2 us | 950.9 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrame | ProGPU | 23.1 ms | 47.9 us | 2.0 MB | 3.02 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 28.8 ms | 276 us | 128.6 MB | 3.77 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SkiaSharp | 15.9 ms | 83.6 us | 137.3 KB | 2.08 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU | 10.6 ms | 46.8 us | 137.2 KB | 1.39 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU Readback | 16.0 ms | 247 us | 137.3 KB | 2.09 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SDM new | 23.4 ms | 103 us | 951.7 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM GPU | 23.3 ms | 48.8 us | 951.8 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrame4K | ProGPU | 41.8 ms | 933 us | 2.0 MB | 1.78 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 73.5 ms | 2.3 ms | 508.3 MB | 3.14 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 40.4 ms | 112 us | 137.9 KB | 1.72 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU | 15.4 ms | 9.2 us | 137.3 KB | 0.66 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU Readback | 39.6 ms | 180 us | 137.8 KB | 1.69 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 28.7 ms | 130 us | 523.5 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM GPU | 28.7 ms | 226 us | 523.5 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 46.9 ms | 1.6 ms | 2.0 MB | 1.63 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 78.9 ms | 986 us | 508.3 MB | 2.75 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 46.1 ms | 164 us | 137.9 KB | 1.61 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU | 18.0 ms | 59.5 us | 137.3 KB | 0.63 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 39.4 ms | 245 us | 137.8 KB | 1.37 | device: GPU (Apple M1), Metal |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 644 | 1095 | 1343 | 1.70x | 2.08x | 319.1 KB | 319.1 KB | 1.00x |  |
| DataGrid | SDM GPU | 639 | 1119 | 1332 | 1.75x | 2.08x | 319.1 KB | 319.1 KB | 0.99x | CPU |
| DataGrid | ProGPU | 164 | 209 | 248 | 1.27x | 1.51x | 3.5 MB | 3.5 MB | 0.18x | device: GPU (Apple M1), Metal |
| DataGrid | ProGPU Readback | 73.8 | 104 | 145 | 1.41x | 1.97x | 19.3 MB | 19.3 MB | 0.11x | device: GPU (Apple M1), Metal |
| DataGrid | SkiaSharp | 669 | 559 | 249 | 0.84x | 0.37x | 81.3 KB | 81.4 KB | 0.19x |  |
| DataGrid | SkiaSharp GPU | 447 | 394 | 213 | 0.88x | 0.48x | 81.3 KB | 81.4 KB | 0.16x | device: GPU (Apple M1), Metal |
| DataGrid | SkiaSharp GPU Readback | 294 | 284 | 187 | 0.97x | 0.64x | 81.3 KB | 81.4 KB | 0.14x | device: GPU (Apple M1), Metal |
| DrawScene | SDM new | 520 | 1011 | 1830 | 1.94x | 3.52x | 62 B | 18 B | 1.00x |  |
| DrawScene | SDM GPU | 525 | 1015 | 1813 | 1.93x | 3.45x | 62 B | 18 B | 0.99x | CPU |
| DrawScene | ProGPU | 262 | 301 | 339 | 1.15x | 1.30x | 236.3 KB | 236.3 KB | 0.19x | device: GPU (Apple M1), Metal |
| DrawScene | ProGPU Readback | 254 | 369 | 493 | 1.45x | 1.94x | 3.9 MB | 3.9 MB | 0.27x | device: GPU (Apple M1), Metal |
| DrawScene | SkiaSharp | 336 | 638 | 1173 | 1.90x | 3.49x | 8.3 KB | 8.3 KB | 0.64x |  |
| DrawScene | SkiaSharp GPU | 438 | 669 | 986 | 1.53x | 2.25x | 8.3 KB | 8.3 KB | 0.54x | device: GPU (Apple M1), Metal |
| DrawScene | SkiaSharp GPU Readback | 377 | 635 | 999 | 1.68x | 2.65x | 8.3 KB | 8.3 KB | 0.55x | device: GPU (Apple M1), Metal |
| Effects | SDM new | 373 | 467 | 631 | 1.25x | 1.69x | 137.9 KB | 127.7 KB | 1.00x |  |
| Effects | SDM GPU | 353 | 465 | 630 | 1.32x | 1.78x | 138.0 KB | 128.0 KB | 1.00x | 1w CPU; 2w CPU; 4w CPU; 8w GPU calls per operation: 0.08; 16w CPU |
| Effects | ProGPU | 26.1 | 44.6 | 71.3 | 1.71x | 2.74x | 15.3 MB | 15.3 MB | 0.11x | device: GPU (Apple M1), Metal |
| Effects | ProGPU Readback | 20.9 | 37.3 | 62.6 | 1.79x | 3.00x | 31.1 MB | 31.1 MB | 0.10x | device: GPU (Apple M1), Metal |
| Effects | SkiaSharp | 71.6 | 130 | 205 | 1.82x | 2.86x | 17.4 KB | 17.2 KB | 0.32x |  |
| Effects | SkiaSharp GPU | 314 | 379 | 406 | 1.21x | 1.29x | 17.1 KB | 17.1 KB | 0.64x | device: GPU (Apple M1), Metal |
| Effects | SkiaSharp GPU Readback | 273 | 336 | 306 | 1.23x | 1.12x | 17.1 KB | 17.1 KB | 0.49x | device: GPU (Apple M1), Metal |
| LoadResizeSave | SDM new | 41.4 | 79.7 | 150 | 1.93x | 3.62x | 436.1 KB | 435.5 KB | 1.00x |  |
| LoadResizeSave | SDM GPU | 41.4 | 79.9 | 150 | 1.93x | 3.64x | 436.1 KB | 435.7 KB | 1.00x | CPU |
| LoadResizeSave | ProGPU | 8.8 | 15.9 | 28.0 | 1.81x | 3.18x | 57.4 MB | 57.4 MB | 0.19x | device: GPU (Apple M1), Metal |
| LoadResizeSave | ProGPU Readback | 8.8 | 16.1 | 27.9 | 1.84x | 3.18x | 57.4 MB | 57.4 MB | 0.19x | device: GPU (Apple M1), Metal |
| LoadResizeSave | SkiaSharp | 38.5 | 70.9 | 131 | 1.84x | 3.41x | 3.0 KB | 2.6 KB | 0.88x |  |
| OpacityLayers | SDM new | 221 | 355 | 521 | 1.61x | 2.36x | 126.7 KB | 126.5 KB | 1.00x |  |
| OpacityLayers | SDM GPU | 218 | 346 | 519 | 1.58x | 2.38x | 126.7 KB | 126.5 KB | 1.00x | CPU |
| OpacityLayers | ProGPU | 26.3 | 28.9 | 29.0 | 1.10x | 1.10x | 2.3 MB | 2.3 MB | 0.06x | device: GPU (Apple M1), Metal |
| OpacityLayers | ProGPU Readback | 22.1 | 26.8 | 28.2 | 1.21x | 1.27x | 18.2 MB | 18.1 MB | 0.05x | device: GPU (Apple M1), Metal |
| OpacityLayers | SkiaSharp | 182 | 323 | 415 | 1.77x | 2.27x | 5.8 KB | 5.7 KB | 0.80x |  |
| OpacityLayers | SkiaSharp GPU | 166 | 194 | 303 | 1.17x | 1.82x | 5.7 KB | 5.7 KB | 0.58x | device: GPU (Apple M1), Metal |
| OpacityLayers | SkiaSharp GPU Readback | 141 | 165 | 256 | 1.17x | 1.82x | 5.8 KB | 5.7 KB | 0.49x | device: GPU (Apple M1), Metal |
| WindowFrame | SDM new | 706 | 1184 | 1305 | 1.68x | 1.85x | 118.9 KB | 118.9 KB | 1.00x |  |
| WindowFrame | SDM GPU | 699 | 1181 | 1311 | 1.69x | 1.88x | 118.9 KB | 118.9 KB | 1.00x | CPU |
| WindowFrame | ProGPU | 197 | 300 | 320 | 1.52x | 1.62x | 254.0 KB | 253.9 KB | 0.24x | device: GPU (Apple M1), Metal |
| WindowFrame | ProGPU Readback | 91.2 | 152 | 220 | 1.67x | 2.41x | 16.1 MB | 16.1 MB | 0.17x | device: GPU (Apple M1), Metal |
| WindowFrame | SkiaSharp | 352 | 579 | 527 | 1.65x | 1.50x | 17.2 KB | 17.2 KB | 0.40x |  |
| WindowFrame | SkiaSharp GPU | 419 | 699 | 686 | 1.67x | 1.64x | 17.2 KB | 17.1 KB | 0.53x | device: GPU (Apple M1), Metal |
| WindowFrame | SkiaSharp GPU Readback | 368 | 492 | 453 | 1.34x | 1.23x | 17.2 KB | 17.2 KB | 0.35x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SDM new | 250 | 361 | 388 | 1.44x | 1.55x | 119.0 KB | 118.9 KB | 1.00x |  |
| WindowFrame4K | SDM GPU | 250 | 360 | 388 | 1.44x | 1.55x | 119.0 KB | 118.9 KB | 1.00x | CPU |
| WindowFrame4K | ProGPU | 133 | 161 | 175 | 1.21x | 1.32x | 254.2 KB | 254.1 KB | 0.45x | device: GPU (Apple M1), Metal |
| WindowFrame4K | ProGPU Readback | 28.6 | 48.8 | 80.3 | 1.71x | 2.81x | 63.5 MB | 63.5 MB | 0.21x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SkiaSharp | 91.0 | 143 | 192 | 1.57x | 2.11x | 17.4 KB | 17.3 KB | 0.49x |  |
| WindowFrame4K | SkiaSharp GPU | 330 | 466 | 459 | 1.41x | 1.39x | 17.2 KB | 17.2 KB | 1.19x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SkiaSharp GPU Readback | 161 | 193 | 199 | 1.20x | 1.24x | 17.3 KB | 17.2 KB | 0.51x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SDM new | 194 | 273 | 308 | 1.41x | 1.59x | 65.4 KB | 65.4 KB | 1.00x |  |
| WindowFrameZoom2 | SDM GPU | 193 | 272 | 308 | 1.41x | 1.60x | 65.4 KB | 65.4 KB | 1.00x | CPU |
| WindowFrameZoom2 | ProGPU | 104 | 120 | 138 | 1.15x | 1.33x | 254.3 KB | 254.1 KB | 0.45x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | ProGPU Readback | 26.9 | 48.4 | 73.7 | 1.80x | 2.74x | 63.5 MB | 63.5 MB | 0.24x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SkiaSharp | 80.0 | 124 | 171 | 1.55x | 2.14x | 17.5 KB | 17.3 KB | 0.56x |  |
| WindowFrameZoom2 | SkiaSharp GPU | 296 | 400 | 409 | 1.35x | 1.38x | 17.2 KB | 17.2 KB | 1.33x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 158 | 185 | 195 | 1.17x | 1.23x | 17.3 KB | 17.2 KB | 0.63x | device: GPU (Apple M1), Metal |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 706 | 1184 | 1305 | 1048 | 1035 | 84% | 46% | 19% | 9% |
| WindowFrame | SDM GPU | 699 | 1181 | 1311 | 1046 | 1040 | 85% | 47% | 19% | 9% |
| WindowFrame | ProGPU | 197 | 300 | 320 | 346 | 360 | 76% | 41% | 22% | 11% |
| WindowFrame | ProGPU Readback | 91.2 | 152 | 220 | 278 | 321 | 83% | 60% | 38% | 22% |
| WindowFrame | SkiaSharp | 352 | 579 | 527 | 504 | 503 | 82% | 37% | 18% | 9% |
| WindowFrame | SkiaSharp GPU | 419 | 699 | 686 | 756 | 774 | 83% | 41% | 23% | 12% |
| WindowFrame | SkiaSharp GPU Readback | 368 | 492 | 453 | 500 | 486 | 67% | 31% | 17% | 8% |
| WindowFrame4K | SDM new | 250 | 361 | 388 | 341 | 325 | 72% | 39% | 17% | 8% |
| WindowFrame4K | SDM GPU | 250 | 360 | 388 | 343 | 322 | 72% | 39% | 17% | 8% |
| WindowFrame4K | ProGPU | 133 | 161 | 175 | 191 | 213 | 61% | 33% | 18% | 10% |
| WindowFrame4K | ProGPU Readback | 28.6 | 48.8 | 80.3 | 109 | 120 | 85% | 70% | 48% | 26% |
| WindowFrame4K | SkiaSharp | 91.0 | 143 | 192 | 198 | 202 | 79% | 53% | 27% | 14% |
| WindowFrame4K | SkiaSharp GPU | 330 | 466 | 459 | 521 | 562 | 71% | 35% | 20% | 11% |
| WindowFrame4K | SkiaSharp GPU Readback | 161 | 193 | 199 | 202 | 209 | 60% | 31% | 16% | 8% |
| WindowFrameZoom2 | SDM new | 194 | 273 | 308 | 279 | 270 | 70% | 40% | 18% | 9% |
| WindowFrameZoom2 | SDM GPU | 193 | 272 | 308 | 278 | 265 | 71% | 40% | 18% | 9% |
| WindowFrameZoom2 | ProGPU | 104 | 120 | 138 | 171 | 156 | 58% | 33% | 21% | 9% |
| WindowFrameZoom2 | ProGPU Readback | 26.9 | 48.4 | 73.7 | 101 | 119 | 90% | 69% | 47% | 28% |
| WindowFrameZoom2 | SkiaSharp | 80.0 | 124 | 171 | 174 | 174 | 78% | 54% | 27% | 14% |
| WindowFrameZoom2 | SkiaSharp GPU | 296 | 400 | 409 | 445 | 532 | 68% | 35% | 19% | 11% |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 158 | 185 | 195 | 203 | 210 | 58% | 31% | 16% | 8% |
| DataGrid | SDM new | 644 | 1095 | 1343 | 1161 | 1187 | 85% | 52% | 23% | 12% |
| DataGrid | SDM GPU | 639 | 1119 | 1332 | 1142 | 1179 | 88% | 52% | 22% | 12% |
| DataGrid | ProGPU | 164 | 209 | 248 | 280 | 257 | 64% | 38% | 21% | 10% |
| DataGrid | ProGPU Readback | 73.8 | 104 | 145 | 160 | 176 | 70% | 49% | 27% | 15% |
| DataGrid | SkiaSharp | 669 | 559 | 249 | 244 | 244 | 42% | 9% | 5% | 2% |
| DataGrid | SkiaSharp GPU | 447 | 394 | 213 | 214 | 213 | 44% | 12% | 6% | 3% |
| DataGrid | SkiaSharp GPU Readback | 294 | 284 | 187 | 186 | 182 | 48% | 16% | 8% | 4% |
| OpacityLayers | SDM new | 221 | 355 | 521 | 522 | 535 | 80% | 59% | 30% | 15% |
| OpacityLayers | SDM GPU | 218 | 346 | 519 | 518 | 533 | 79% | 59% | 30% | 15% |
| OpacityLayers | ProGPU | 26.3 | 28.9 | 29.0 | 30.2 | 30.5 | 55% | 28% | 14% | 7% |
| OpacityLayers | ProGPU Readback | 22.1 | 26.8 | 28.2 | 30.1 | 29.3 | 60% | 32% | 17% | 8% |
| OpacityLayers | SkiaSharp | 182 | 323 | 415 | 443 | 441 | 89% | 57% | 30% | 15% |
| OpacityLayers | SkiaSharp GPU | 166 | 194 | 303 | 315 | 317 | 59% | 46% | 24% | 12% |
| OpacityLayers | SkiaSharp GPU Readback | 141 | 165 | 256 | 313 | 290 | 59% | 45% | 28% | 13% |
| Effects | SDM new | 373 | 467 | 631 | 627 | 675 | 63% | 42% | 21% | 11% |
| Effects | SDM GPU | 353 | 465 | 630 | 629 | 683 | 66% | 45% | 22% | 12% |
| Effects | ProGPU | 26.1 | 44.6 | 71.3 | 87.3 | 98.8 | 86% | 68% | 42% | 24% |
| Effects | ProGPU Readback | 20.9 | 37.3 | 62.6 | 74.3 | 85.9 | 89% | 75% | 44% | 26% |
| Effects | SkiaSharp | 71.6 | 130 | 205 | 240 | 239 | 91% | 71% | 42% | 21% |
| Effects | SkiaSharp GPU | 314 | 379 | 406 | 424 | 506 | 60% | 32% | 17% | 10% |
| Effects | SkiaSharp GPU Readback | 273 | 336 | 306 | 408 | 443 | 62% | 28% | 19% | 10% |
| DrawScene | SDM new | 520 | 1011 | 1830 |  |  | 97% | 88% |  |  |
| DrawScene | SDM GPU | 525 | 1015 | 1813 |  |  | 97% | 86% |  |  |
| DrawScene | ProGPU | 262 | 301 | 339 |  |  | 57% | 32% |  |  |
| DrawScene | ProGPU Readback | 254 | 369 | 493 |  |  | 73% | 49% |  |  |
| DrawScene | SkiaSharp | 336 | 638 | 1173 |  |  | 95% | 87% |  |  |
| DrawScene | SkiaSharp GPU | 438 | 669 | 986 |  |  | 76% | 56% |  |  |
| DrawScene | SkiaSharp GPU Readback | 377 | 635 | 999 |  |  | 84% | 66% |  |  |
| LoadResizeSave | SDM new | 41.4 | 79.7 | 150 |  |  | 96% | 90% |  |  |
| LoadResizeSave | SDM GPU | 41.4 | 79.9 | 150 |  |  | 97% | 91% |  |  |
| LoadResizeSave | ProGPU | 8.8 | 15.9 | 28.0 |  |  | 90% | 80% |  |  |
| LoadResizeSave | ProGPU Readback | 8.8 | 16.1 | 27.9 |  |  | 92% | 79% |  |  |
| LoadResizeSave | SkiaSharp | 38.5 | 70.9 | 131 |  |  | 92% | 85% |  |  |

# All results of part B (SDM 4.2.1-beta.22)

## The picture stays on the GPU

Milliseconds.

| Test | SDM Full | SkiaSharp GPU | ProGPU | SDM / SkiaSharp GPU | SDM / ProGPU | |
|---|---:|---:|---:|---:|---:|---|
| DrawShapes DrawBeziers | 4.724 | 6.558 | 1.716 | 0.72 | 2.75 |  |
| DrawShapes DrawPolygon | 1.340 | 1.364 | 1.596 | 0.98 | 0.84 |  |
| DrawShapes EllipseStressTest | 4.297 | 1.789 | 8.018 | 2.40 | 0.54 |  |
| DrawShapes FillPathGradientBrush | 2.948 | 0.606 | 1.459 | 4.87 | 2.02 |  |
| DrawShapes FillRectangle | 1.832 | 2.466 | 3.080 | 0.74 | 0.59 |  |
| DrawShapes FillWithPattern | 0.976 | 0.714 | 1.445 | 1.37 | 0.68 |  |
| DrawText Decorated | 0.933 | 1.019 | 2.175 | 0.92 | 0.43 |  |
| DrawText Outlined | 16.1 | 5.036 | 18.4 | 3.19 | 0.87 |  |
| DrawText Plain | 0.831 | 1.103 | 2.080 | 0.75 | 0.40 |  |
| DrawText RepeatedGlyphs | 0.920 | 1.179 | 2.042 | 0.78 | 0.45 |  |
| FillPolygon all-states | 8.758 | 3.412 | 11.6 | 2.57 | 0.75 | SDM kept the picture in memory |
| FillPolygon mississippi | 0.988 | 0.611 | 1.458 | 1.62 | 0.68 |  |
| FillPolygon utah | 1.147 | 0.595 | 1.447 | 1.93 | 0.79 |  |
| LargeImages Blur-1080p | 4.125 | 1.497 | - | 2.76 | - |  |
| LargeImages Blur-4K | 15.3 | 2.406 | - | 6.34 | - |  |
| LargeImages Enlarge-1080p | 4.158 | 1.393 | 7.771 | 2.98 | 0.54 |  |
| LargeImages Enlarge-4K | 15.3 | 2.209 | 25.7 | 6.90 | 0.59 |  |
| LargeImages Rotate-1080p | 4.786 | 1.387 | 6.599 | 3.45 | 0.73 |  |
| LargeImages Rotate-4K | 17.8 | 2.284 | 24.4 | 7.80 | 0.73 |  |
| LargeImages Shadow-1080p | 4.958 | 1.515 | - | 3.27 | - |  |
| LargeImages Shadow-4K | 18.2 | 3.204 | - | 5.67 | - |  |
| MapRender | 11.2 | 8.796 | 10.5 | 1.27 | 1.07 |  |
| Processing Crop | 0.075 | 0.496 | 7.956 | 0.15 | 0.01 | SDM kept the picture in memory |
| Processing Resize | 10.3 | 0.752 | 3.894 | 13.64 | 2.64 |  |
| Processing Rotate | 7.722 | 0.777 | 8.998 | 9.93 | 0.86 |  |
| Processing Skew | 7.203 | 0.886 | 6.576 | 8.13 | 1.10 |  |
| Throughput 1, DataGrid | 2.555 | 2.168 | 6.206 | 1.18 | 0.41 |  |
| Throughput 1, DrawScene | 2.563 | 2.296 | 3.865 | 1.12 | 0.66 |  |
| Throughput 1, Effects | 9.414 | 3.175 | 38.8 | 2.97 | 0.24 |  |
| Throughput 1, LoadResizeSave | 24.1 | - | 113.3 | - | 0.21 | SDM kept the picture in memory |
| Throughput 1, OpacityLayers | 6.871 | 6.175 | 38.0 | 1.11 | 0.18 |  |
| Throughput 1, WindowFrame | 2.699 | 2.364 | 5.135 | 1.14 | 0.53 |  |
| Throughput 1, WindowFrame4K | 3.661 | 3.113 | 7.726 | 1.18 | 0.47 |  |
| Throughput 1, WindowFrameZoom2 | 6.548 | 3.397 | 10.7 | 1.93 | 0.61 |  |
| Throughput 16, DataGrid | 36.7 | 75.1 | 61.9 | 0.49 | 0.59 |  |
| Throughput 16, Effects | 135.2 | 31.8 | 152.0 | 4.26 | 0.89 |  |
| Throughput 16, OpacityLayers | 100.4 | 50.9 | 542.2 | 1.97 | 0.19 |  |
| Throughput 16, WindowFrame | 39.3 | 20.8 | 44.5 | 1.89 | 0.88 |  |
| Throughput 16, WindowFrame4K | 57.0 | 28.0 | 83.5 | 2.04 | 0.68 |  |
| Throughput 16, WindowFrameZoom2 | 82.8 | 29.9 | 87.2 | 2.77 | 0.95 |  |
| Throughput 2, DataGrid | 5.221 | 5.245 | 9.931 | 1.00 | 0.53 |  |
| Throughput 2, DrawScene | 5.158 | 2.972 | 6.538 | 1.74 | 0.79 |  |
| Throughput 2, Effects | 18.3 | 4.999 | 44.7 | 3.67 | 0.41 |  |
| Throughput 2, LoadResizeSave | 25.0 | - | 123.7 | - | 0.20 | SDM kept the picture in memory |
| Throughput 2, OpacityLayers | 14.5 | 10.2 | 64.3 | 1.42 | 0.22 |  |
| Throughput 2, WindowFrame | 5.270 | 2.811 | 6.896 | 1.88 | 0.76 |  |
| Throughput 2, WindowFrame4K | 7.503 | 4.466 | 12.6 | 1.68 | 0.59 |  |
| Throughput 2, WindowFrameZoom2 | 12.9 | 5.053 | 17.2 | 2.55 | 0.75 |  |
| Throughput 4, DataGrid | 10.5 | 18.8 | 16.4 | 0.56 | 0.64 |  |
| Throughput 4, DrawScene | 10.3 | 4.009 | 11.7 | 2.57 | 0.88 |  |
| Throughput 4, Effects | 35.8 | 9.726 | 54.9 | 3.68 | 0.65 |  |
| Throughput 4, LoadResizeSave | 26.6 | - | 142.2 | - | 0.19 | SDM kept the picture in memory |
| Throughput 4, OpacityLayers | 28.2 | 13.0 | 130.9 | 2.17 | 0.22 |  |
| Throughput 4, WindowFrame | 10.4 | 5.874 | 12.5 | 1.77 | 0.84 |  |
| Throughput 4, WindowFrame4K | 15.1 | 8.651 | 22.6 | 1.75 | 0.67 |  |
| Throughput 4, WindowFrameZoom2 | 25.6 | 9.774 | 30.1 | 2.62 | 0.85 |  |
| Throughput 8, DataGrid | 17.4 | 37.6 | 29.3 | 0.46 | 0.60 |  |
| Throughput 8, Effects | 69.2 | 19.7 | 88.4 | 3.52 | 0.78 |  |
| Throughput 8, OpacityLayers | 52.7 | 25.4 | 268.0 | 2.07 | 0.20 |  |
| Throughput 8, WindowFrame | 20.2 | 10.6 | 23.6 | 1.91 | 0.86 |  |
| Throughput 8, WindowFrame4K | 26.4 | 15.7 | 40.9 | 1.68 | 0.64 |  |
| Throughput 8, WindowFrameZoom2 | 44.5 | 17.9 | 47.7 | 2.48 | 0.93 |  |
| UiFrame AnimationTick | 2.704 | 2.085 | 10.6 | 1.30 | 0.26 |  |
| UiFrame DataGrid | 2.526 | 2.324 | 6.335 | 1.09 | 0.40 |  |
| UiFrame DirtyRegion | 0.702 | 0.619 | 1.910 | 1.13 | 0.37 |  |
| UiFrame Effects | 8.917 | 3.258 | 36.9 | 2.74 | 0.24 |  |
| UiFrame OpacityLayers | 6.857 | 6.136 | 37.9 | 1.12 | 0.18 |  |
| UiFrame WindowFrame-1080p | 2.601 | 2.238 | 4.107 | 1.16 | 0.63 |  |
| UiFrame WindowFrame-4K | 3.640 | 3.075 | 7.709 | 1.18 | 0.47 |  |
| UiFrame WindowFrameZoom-1.25 | 3.406 | 2.386 | 6.388 | 1.43 | 0.53 |  |
| UiFrame WindowFrameZoom-1.5 | 4.271 | 2.532 | 7.677 | 1.69 | 0.56 |  |
| UiFrame WindowFrameZoom-2.0 | 6.419 | 2.980 | 9.797 | 2.15 | 0.66 |  |

## The picture is copied back into memory

Milliseconds.

| Test | SDM Full | SkiaSharp GPU | ProGPU | SDM / SkiaSharp GPU | SDM / ProGPU | |
|---|---:|---:|---:|---:|---:|---|
| DrawShapes DrawBeziers | 4.710 | 6.866 | 2.412 | 0.69 | 1.95 |  |
| DrawShapes DrawPolygon | 1.315 | 2.040 | 2.394 | 0.64 | 0.55 |  |
| DrawShapes EllipseStressTest | 4.282 | 2.409 | 7.150 | 1.78 | 0.60 |  |
| DrawShapes FillPathGradientBrush | 1.734 | 1.054 | 2.715 | 1.64 | 0.64 | SDM kept the picture in memory |
| DrawShapes FillRectangle | 1.807 | 2.599 | 3.558 | 0.70 | 0.51 |  |
| DrawShapes FillWithPattern | 0.135 | 1.224 | 2.660 | 0.11 | 0.05 | SDM kept the picture in memory |
| DrawText Decorated | 0.916 | 1.531 | 2.909 | 0.60 | 0.32 |  |
| DrawText Outlined | 6.806 | 5.398 | 17.3 | 1.26 | 0.39 | SDM kept the picture in memory |
| DrawText Plain | 0.860 | 1.362 | 2.415 | 0.63 | 0.36 |  |
| DrawText RepeatedGlyphs | 0.904 | 1.394 | 2.461 | 0.65 | 0.37 |  |
| FillPolygon all-states | 8.734 | 39.8 | 129.8 | 0.22 | 0.07 | SDM kept the picture in memory |
| FillPolygon mississippi | 0.164 | 1.468 | 4.535 | 0.11 | 0.04 | SDM kept the picture in memory |
| FillPolygon utah | 0.159 | 1.522 | 4.695 | 0.10 | 0.03 | SDM kept the picture in memory |
| LargeImages Blur-1080p | 3.542 | 2.661 | - | 1.33 | - | SDM kept the picture in memory |
| LargeImages Blur-4K | 18.4 | 6.323 | - | 2.90 | - | SDM kept the picture in memory |
| LargeImages Enlarge-1080p | 4.609 | 3.205 | 16.8 | 1.44 | 0.27 |  |
| LargeImages Enlarge-4K | 18.2 | 8.469 | 55.0 | 2.14 | 0.33 |  |
| LargeImages Rotate-1080p | 5.273 | 3.167 | 15.9 | 1.66 | 0.33 |  |
| LargeImages Rotate-4K | 20.7 | 8.121 | 53.5 | 2.55 | 0.39 |  |
| LargeImages Shadow-1080p | 5.484 | 2.856 | - | 1.92 | - |  |
| LargeImages Shadow-4K | 19.9 | 7.012 | - | 2.83 | - |  |
| MapRender | 11.9 | 10.7 | 19.7 | 1.12 | 0.61 |  |
| Processing Crop | 0.071 | 1.108 | 7.994 | 0.06 | 0.01 | SDM kept the picture in memory |
| Processing Resize | 10.8 | 0.949 | 2.266 | 11.40 | 4.78 |  |
| Processing Rotate | 9.689 | 4.152 | 30.1 | 2.33 | 0.32 |  |
| Processing Skew | 8.793 | 3.508 | 23.0 | 2.51 | 0.38 |  |
| Throughput 1, DataGrid | 3.089 | 3.408 | 13.5 | 0.91 | 0.23 |  |
| Throughput 1, DrawScene | 2.574 | 2.670 | 3.812 | 0.96 | 0.68 |  |
| Throughput 1, Effects | 8.551 | 3.408 | 47.5 | 2.51 | 0.18 |  |
| Throughput 1, LoadResizeSave | 24.1 | - | 113.3 | - | 0.21 | SDM kept the picture in memory |
| Throughput 1, OpacityLayers | 7.592 | 7.130 | 44.6 | 1.06 | 0.17 |  |
| Throughput 1, WindowFrame | 3.273 | 2.700 | 11.0 | 1.21 | 0.30 |  |
| Throughput 1, WindowFrame4K | 6.141 | 6.184 | 35.0 | 0.99 | 0.18 |  |
| Throughput 1, WindowFrameZoom2 | 9.057 | 6.358 | 37.1 | 1.42 | 0.24 |  |
| Throughput 16, DataGrid | 43.6 | 87.9 | 90.1 | 0.50 | 0.48 |  |
| Throughput 16, Effects | 119.9 | 36.1 | 186.1 | 3.33 | 0.64 |  |
| Throughput 16, OpacityLayers | 113.1 | 55.5 | 522.7 | 2.04 | 0.22 |  |
| Throughput 16, WindowFrame | 46.6 | 33.1 | 51.1 | 1.41 | 0.91 |  |
| Throughput 16, WindowFrame4K | 104.2 | 76.3 | 137.0 | 1.37 | 0.76 |  |
| Throughput 16, WindowFrameZoom2 | 141.1 | 79.1 | 137.1 | 1.78 | 1.03 |  |
| Throughput 2, DataGrid | 5.775 | 7.483 | 18.8 | 0.77 | 0.31 |  |
| Throughput 2, DrawScene | 5.145 | 3.216 | 5.428 | 1.60 | 0.95 |  |
| Throughput 2, Effects | 15.7 | 5.862 | 53.4 | 2.69 | 0.29 |  |
| Throughput 2, LoadResizeSave | 25.0 | - | 123.2 | - | 0.20 | SDM kept the picture in memory |
| Throughput 2, OpacityLayers | 15.5 | 11.9 | 74.3 | 1.30 | 0.21 |  |
| Throughput 2, WindowFrame | 6.029 | 4.063 | 13.1 | 1.48 | 0.46 |  |
| Throughput 2, WindowFrame4K | 12.7 | 10.3 | 41.0 | 1.23 | 0.31 |  |
| Throughput 2, WindowFrameZoom2 | 18.0 | 10.8 | 41.7 | 1.67 | 0.43 |  |
| Throughput 4, DataGrid | 11.3 | 21.4 | 27.1 | 0.53 | 0.42 |  |
| Throughput 4, DrawScene | 10.5 | 4.023 | 8.008 | 2.61 | 1.31 |  |
| Throughput 4, Effects | 31.2 | 13.1 | 63.2 | 2.38 | 0.49 |  |
| Throughput 4, LoadResizeSave | 26.7 | - | 142.0 | - | 0.19 | SDM kept the picture in memory |
| Throughput 4, OpacityLayers | 31.4 | 15.6 | 141.2 | 2.02 | 0.22 |  |
| Throughput 4, WindowFrame | 12.4 | 8.654 | 18.3 | 1.43 | 0.68 |  |
| Throughput 4, WindowFrame4K | 25.8 | 20.3 | 50.2 | 1.27 | 0.51 |  |
| Throughput 4, WindowFrameZoom2 | 35.6 | 20.5 | 53.7 | 1.74 | 0.66 |  |
| Throughput 8, DataGrid | 22.6 | 43.5 | 50.9 | 0.52 | 0.44 |  |
| Throughput 8, Effects | 62.1 | 19.5 | 108.3 | 3.19 | 0.57 |  |
| Throughput 8, OpacityLayers | 60.4 | 25.9 | 268.5 | 2.33 | 0.22 |  |
| Throughput 8, WindowFrame | 24.1 | 16.2 | 27.7 | 1.49 | 0.87 |  |
| Throughput 8, WindowFrame4K | 51.9 | 39.4 | 72.7 | 1.32 | 0.71 |  |
| Throughput 8, WindowFrameZoom2 | 70.4 | 38.8 | 77.3 | 1.82 | 0.91 |  |
| UiFrame AnimationTick | 3.233 | 2.637 | 17.0 | 1.23 | 0.19 |  |
| UiFrame DataGrid | 3.046 | 3.420 | 13.3 | 0.89 | 0.23 |  |
| UiFrame DirtyRegion | 0.099 | 1.270 | 8.513 | 0.08 | 0.01 | SDM kept the picture in memory |
| UiFrame Effects | 8.268 | 3.865 | 47.5 | 2.14 | 0.17 |  |
| UiFrame OpacityLayers | 7.520 | 7.078 | 44.5 | 1.06 | 0.17 |  |
| UiFrame WindowFrame-1080p | 3.150 | 2.624 | 10.4 | 1.20 | 0.30 |  |
| UiFrame WindowFrame-4K | 6.128 | 6.166 | 34.7 | 0.99 | 0.18 |  |
| UiFrame WindowFrameZoom-1.25 | 4.392 | 3.204 | 15.1 | 1.37 | 0.29 |  |
| UiFrame WindowFrameZoom-1.5 | 5.807 | 3.794 | 21.3 | 1.53 | 0.27 |  |
| UiFrame WindowFrameZoom-2.0 | 8.921 | 6.009 | 36.0 | 1.48 | 0.25 |  |
