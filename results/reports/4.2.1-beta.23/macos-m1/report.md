# SDM 4.2.1-beta.23 on macOS ARM64 (Mac mini, Apple M1), January 1, 2027

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu, built from commit 51cd9a5e2ec2d1bf9bc95fad5546768ce10ad5c2 and packed as 4.2.1-pr37.1; same library code as the released 4.2.1-beta.23+a64b23eafd16b422f071045826f06f2d48297f9d (see NOTES.md). SDM new = GPU off, SDM GPU = GPU on Auto, SDM Full = whole pictures on the GPU; Ready: Apple M1 (Metal)
          section B3 (moving) and the control: the released 4.2.1-beta.23 from nuget.org
skiagpu:  SkiaSharp 4.154.0, Ganesh; GPU: Apple M1 (Metal)
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73; GPU: Apple M1 (Metal)
others:   SkiaSharp 4.154.0 (CPU), Magick.NET 15.0.0, NetVips 3.2.0, MagicScaler 0.15.0 (failed: its JPEG codec has no macOS build); demos with SkiaSharp 4.159.0
machine:  Mac mini, Macmini9,1, Apple M1, 8 (4 Performance and 4 Efficiency), 16 GB, 8-core GPU (the driver is part of macOS)
runtime:  .NET 10.0.5 (every engine)
os:       macOS 27.2.1 (26B131), Arm64
commit:   6dbfe41 (SDM-Benchmarks); section B3 and the control: bdb7dbc
time:     2027-01-01 EST: drawing tests on the card 10:44:05 to 11:32:26, demos 11:33:20 to 11:47:49, CPU 11:48:53 to 12:17:08
```

Time ratios are SDM / other: below 1, SDM is faster. NOTES.md has the conditions.

## A. On the CPU

| Against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp (CPU) | 95 | **83** | 77 | 10 | 8 |
| Magick.NET | 5 | **5** | 5 | 0 | 0 |
| NetVips | 5 | **5** | 5 | 0 | 0 |

"SDM faster" counts every ratio below 1, also within the 5% band. MagicScaler has no macOS build of its JPEG codec, so it has no result.

### Where SDM (CPU) is not faster than SkiaSharp (CPU)

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush | 1.739 ms | 1.569 ms | 1.11 |
| FillPolygon utah | 0.147 ms | 0.134 ms | 1.10 |
| JpegDecode | 128.0 ms | 108.9 ms | 1.18 |
| JpegEncode adobergb-icc.jpg, 75 | 6.754 ms | 6.408 ms | 1.05 |
| JpegEncode adobergb-icc.jpg, 90 | 8.838 ms | 7.969 ms | 1.11 |
| JpegEncode large-badrst-progressive.jpg, 75 | 44.2 ms | 44.0 ms | 1.00 |
| JpegEncode large.jpg, 75 | 84.3 ms | 79.8 ms | 1.06 |
| JpegEncode mid-420-exif.jpg, 75 | 10.5 ms | 10.2 ms | 1.03 |
| JpegEncode ycck.jpg, 75 | 6.700 ms | 6.454 ms | 1.04 |
| Throughput 1, DataGrid | 1.558 ms | 1.492 ms | 1.04 |
| UiFrame DataGrid | 1.601 ms | 1.466 ms | 1.09 |
| UiFrame DirtyRegion | 0.099 ms | 0.094 ms | 1.05 |

## B. On the graphics card

### B1. 15 animated demos

Milliseconds per frame, 1920 x 1080: the median of 5 rounds of each round's median (180 measured frames after 60 to warm up), every other round in reverse order. SDM 4.2.1-beta.23 (a build of commit 51cd9a5, see NOTES.md) and SkiaSharp 4.159.0. SDM GPU is `GpuMode.Full`, SDM CPU is `GpuMode.Off`. Both GPU engines leave the frame on the GPU, and the time ends when the GPU has finished it. For SDM that wait includes a second small GPU operation (see NOTES.md). Ratios below 1 mean SDM is faster.

- **On the GPU:** SDM is more than 5% faster in 14 of the 15 demos, within 5% in 0 and more than 5% slower in 1.
- **On the CPU:** SDM is more than 5% faster in 13 of the 15 demos, within 5% in 0 and more than 5% slower in 2.

| Demo | SkiaSharp CPU | SDM CPU | SkiaSharp GPU | SDM GPU | SDM GPU / SkiaSharp GPU | SDM CPU / SkiaSharp CPU |
|---|---:|---:|---:|---:|---:|---:|
| AuroraFireworks | 34.35 | 11.62 | 4.29 | 2.87 | 0.67 | 0.34 |
| SkiaBreakout | 11.72 | 6.81 | 1.82 | 1.53 | 0.84 | 0.58 |
| NeonWaveform | 59.81 | 37.10 | 69.79 | 7.74 | 0.11 | 0.62 |
| FlowField | 7.31 | 4.74 | 6.08 | 1.73 | 0.28 | 0.65 |
| SkiaFlap | 8.26 | 1.47 | 1.15 | 0.91 | 0.79 | 0.18 |
| HyperWarp | 28.73 | 13.61 | 3.61 | 2.06 | 0.57 | 0.47 |
| KaleidoPaint | 13.84 | 8.07 | 11.29 | 6.49 | 0.57 | 0.58 |
| SkiaTris | 9.77 | 7.32 | 0.99 | 1.14 | 1.15 | 0.75 |
| SpiroHarmonograph | 49.17 | 23.75 | 9.96 | 8.25 | 0.83 | 0.48 |
| Skia2048 | 7.51 | 4.53 | 0.96 | 0.80 | 0.83 | 0.60 |
| SkiaSnake | 10.00 | 5.62 | 0.84 | 0.71 | 0.85 | 0.56 |
| LifeBloom | 29.96 | 19.14 | 5.81 | 3.83 | 0.66 | 0.64 |
| SkiaPong | 3.31 | 3.56 | 1.20 | 0.66 | 0.55 | 1.08 |
| GravityWells | 10.57 | 4.78 | 1.04 | 0.98 | 0.94 | 0.45 |
| SkiaAsteroids | 3.86 | 4.17 | 3.77 | 1.42 | 0.38 | 1.08 |

The four demos made of custom shaders are left out: SDM has none. The values of every round are in demos/r1 to r5, times.csv: engine, size, demo, average, median, 95th percentile. The engine sdmnew-Off is SDM on the CPU.

### B2. The drawing tests, whole pictures on the GPU

| Against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SkiaSharp GPU, picture stays on the GPU | 69 | **67** | 66 | 1 | 2 |
| SkiaSharp GPU, picture copied back | 69 | **64** | 64 | 1 | 4 |
| ProGPU, picture stays on the GPU | 68 | **68** | 68 | 0 | 0 |
| ProGPU, picture copied back | 68 | **68** | 68 | 0 | 0 |

#### Where SDM Full is not faster than SkiaSharp GPU, picture stays on the GPU

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| Processing Resize | 0.975 ms | 0.781 ms | 1.25 |
| Processing Rotate | 0.901 ms | 0.787 ms | 1.15 |


#### Where SDM Full is not faster than SkiaSharp GPU, picture copied back

| Test | SDM | Other | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush | 1.759 ms | 1.040 ms | 1.69 |
| DrawText Outlined | 6.851 ms | 5.384 ms | 1.27 |
| LargeImages Blur-1080p | 3.542 ms | 2.502 ms | 1.42 |
| LargeImages Blur-4K | 17.3 ms | 6.274 ms | 2.76 |
| Processing Resize | 0.996 ms | 0.949 ms | 1.05 |

### B3. The same tests with moving shapes

Times in milliseconds. "Normal" draws the same scene in every operation; "moving" (`BENCH_MOVING=1`) draws it less than a pixel further each time, so that nothing can be taken from the operation before.

- **The picture stays on the GPU, 14 tests:** SDM / SkiaSharp GPU normal: more than 5% faster in 14, within 5% in 0, more than 5% slower in 0. Moving: more than 5% faster in 12, within 5% in 0, more than 5% slower in 2.
- **The picture is copied back, 14 tests:** normal: more than 5% faster in 12, within 5% in 0, more than 5% slower in 2. Moving: more than 5% faster in 12, within 5% in 0, more than 5% slower in 2.

The picture stays on the GPU:

| Test | SDM normal | SDM moving | SkiaSharp normal | SkiaSharp moving | SDM / SkiaSharp, normal | SDM / SkiaSharp, moving |
|---|---:|---:|---:|---:|---:|---:|
| DrawShapes DrawBeziers | 0.758 | 0.766 | 6.543 | 6.586 | 0.12 | 0.12 |
| DrawShapes DrawPolygon | 0.333 | 0.329 | 1.430 | 1.417 | 0.23 | 0.23 |
| DrawShapes EllipseStressTest | 1.562 | 1.480 | 1.802 | 1.774 | 0.87 | 0.83 |
| DrawShapes FillPathGradientBrush | 0.581 | 0.608 | 0.627 | 0.568 | 0.93 | 1.07 |
| DrawShapes FillRectangle | 1.039 | 1.661 | 2.420 | 2.235 | 0.43 | 0.74 |
| DrawShapes FillWithPattern | 0.422 | 0.424 | 0.671 | 0.658 | 0.63 | 0.64 |
| DrawText Decorated | 0.608 | 0.610 | 1.053 | 1.042 | 0.58 | 0.59 |
| DrawText Outlined | 1.447 | 8.874 | 5.080 | 5.034 | 0.28 | 1.76 |
| DrawText Plain | 0.538 | 0.547 | 0.972 | 1.081 | 0.55 | 0.51 |
| DrawText RepeatedGlyphs | 0.594 | 0.594 | 1.076 | 1.089 | 0.55 | 0.55 |
| FillPolygon all-states | 2.909 | 11.8 | 3.486 | 15.1 | 0.83 | 0.78 |
| FillPolygon mississippi | 0.411 | 0.672 | 0.606 | 1.413 | 0.68 | 0.48 |
| FillPolygon utah | 0.336 | 0.412 | 0.579 | 1.329 | 0.58 | 0.31 |
| MapRender | 1.791 | 5.051 | 8.470 | 9.011 | 0.21 | 0.56 |
| **Geometric mean** | | | | | **0.46** | **0.55** |

The picture is copied back into memory:

| Test | SDM normal | SDM moving | SkiaSharp normal | SkiaSharp moving | SDM / SkiaSharp, normal | SDM / SkiaSharp, moving |
|---|---:|---:|---:|---:|---:|---:|
| DrawShapes DrawBeziers | 0.802 | 0.804 | 6.871 | 6.878 | 0.12 | 0.12 |
| DrawShapes DrawPolygon | 0.387 | 0.385 | 1.987 | 2.057 | 0.20 | 0.19 |
| DrawShapes EllipseStressTest | 1.649 | 1.668 | 2.455 | 2.436 | 0.67 | 0.68 |
| DrawShapes FillPathGradientBrush | 1.759 | 1.754 | 1.040 | 1.059 | 1.69 | 1.66 |
| DrawShapes FillRectangle | 1.070 | 1.706 | 2.573 | 2.425 | 0.42 | 0.70 |
| DrawShapes FillWithPattern | 0.135 | 0.131 | 1.224 | 1.125 | 0.11 | 0.12 |
| DrawText Decorated | 0.657 | 0.656 | 1.207 | 1.210 | 0.54 | 0.54 |
| DrawText Outlined | 6.851 | 7.196 | 5.384 | 5.338 | 1.27 | 1.35 |
| DrawText Plain | 0.596 | 0.603 | 1.291 | 1.373 | 0.46 | 0.44 |
| DrawText RepeatedGlyphs | 0.634 | 0.637 | 1.384 | 1.367 | 0.46 | 0.47 |
| FillPolygon all-states | 12.3 | 18.7 | 38.7 | 38.9 | 0.32 | 0.48 |
| FillPolygon mississippi | 0.166 | 0.170 | 1.423 | 2.068 | 0.12 | 0.08 |
| FillPolygon utah | 0.162 | 0.161 | 1.466 | 2.016 | 0.11 | 0.08 |
| MapRender | 2.712 | 5.963 | 10.4 | 10.9 | 0.26 | 0.55 |
| **Geometric mean** | | | | | **0.33** | **0.36** |

# All results (ms)

## On the CPU

| Test | SDM new | SkiaSharp | Magick | NetVips | SDM / SkiaSharp | |
|---|---:|---:|---:|---:|---:|---|
| DrawShapes DrawBeziers | 2.283 | 2.609 | - | - | 0.87 |  |
| DrawShapes DrawPolygon | 0.461 | 0.608 | - | - | 0.76 |  |
| DrawShapes EllipseStressTest | 4.249 | 6.959 | - | - | 0.61 |  |
| DrawShapes FillPathGradientBrush | 1.739 | 1.569 | - | - | 1.11 |  |
| DrawShapes FillRectangle | 0.474 | 0.557 | - | - | 0.85 |  |
| DrawShapes FillWithPattern | 0.123 | 0.359 | - | - | 0.34 |  |
| DrawText Decorated | 0.205 | 0.238 | - | - | 0.86 |  |
| DrawText Outlined | 6.782 | 8.207 | - | - | 0.83 |  |
| DrawText Plain | 0.185 | 0.191 | - | - | 0.97 |  |
| DrawText RepeatedGlyphs | 0.181 | 0.182 | - | - | 1.00 |  |
| FillPolygon all-states | 8.718 | 15.1 | - | - | 0.58 |  |
| FillPolygon mississippi | 0.143 | 0.170 | - | - | 0.84 |  |
| FillPolygon utah | 0.147 | 0.134 | - | - | 1.10 |  |
| JpegDecode | 128.0 | 108.9 | - | - | 1.18 |  |
| JpegEncode adobergb-icc.jpg, 100 | 9.514 | 11.0 | - | - | 0.87 |  |
| JpegEncode adobergb-icc.jpg, 75 | 6.754 | 6.408 | - | - | 1.05 |  |
| JpegEncode adobergb-icc.jpg, 90 | 8.838 | 7.969 | - | - | 1.11 |  |
| JpegEncode cmyk.jpg, 100 | 12.7 | 18.6 | - | - | 0.68 |  |
| JpegEncode cmyk.jpg, 75 | 7.518 | 7.895 | - | - | 0.95 |  |
| JpegEncode cmyk.jpg, 90 | 8.970 | 10.2 | - | - | 0.88 |  |
| JpegEncode large-badrst-progressive.jpg, 100 | 64.2 | 82.7 | - | - | 0.78 |  |
| JpegEncode large-badrst-progressive.jpg, 75 | 44.2 | 44.0 | - | - | 1.00 |  |
| JpegEncode large-badrst-progressive.jpg, 90 | 52.2 | 59.7 | - | - | 0.87 |  |
| JpegEncode large.jpg, 100 | 127.3 | 155.0 | - | - | 0.82 |  |
| JpegEncode large.jpg, 75 | 84.3 | 79.8 | - | - | 1.06 |  |
| JpegEncode large.jpg, 90 | 104.4 | 110.3 | - | - | 0.95 |  |
| JpegEncode mid-420-exif.jpg, 100 | 15.5 | 18.2 | - | - | 0.85 |  |
| JpegEncode mid-420-exif.jpg, 75 | 10.5 | 10.2 | - | - | 1.03 |  |
| JpegEncode mid-420-exif.jpg, 90 | 12.7 | 13.0 | - | - | 0.97 |  |
| JpegEncode small-444.jpg, 100 | 2.585 | 3.288 | - | - | 0.79 |  |
| JpegEncode small-444.jpg, 75 | 1.442 | 1.523 | - | - | 0.95 |  |
| JpegEncode small-444.jpg, 90 | 1.788 | 2.021 | - | - | 0.88 |  |
| JpegEncode ycck.jpg, 100 | 10.9 | 13.0 | - | - | 0.84 |  |
| JpegEncode ycck.jpg, 75 | 6.700 | 6.454 | - | - | 1.04 |  |
| JpegEncode ycck.jpg, 90 | 7.789 | 8.110 | - | - | 0.96 |  |
| LargeImages Blur-1080p | 3.745 | 49.2 | - | - | 0.08 |  |
| LargeImages Blur-4K | 18.2 | 199.0 | - | - | 0.09 |  |
| LargeImages Enlarge-1080p | 2.984 | 31.2 | - | - | 0.10 |  |
| LargeImages Enlarge-4K | 10.5 | 125.3 | - | - | 0.08 |  |
| LargeImages Rotate-1080p | 7.983 | 30.1 | - | - | 0.27 |  |
| LargeImages Rotate-4K | 32.0 | 122.5 | - | - | 0.26 |  |
| LargeImages Shadow-1080p | 4.884 | 43.7 | - | - | 0.11 |  |
| LargeImages Shadow-4K | 22.0 | 184.5 | - | - | 0.12 |  |
| LoadResizeSave | 370.4 | 455.3 | 1806.5 | 406.1 | 0.81 |  |
| MapRender | 7.639 | 19.6 | - | - | 0.39 |  |
| Processing Crop | 0.073 | 0.254 | 2.931 | 0.198 | 0.29 |  |
| Processing Resize | 2.446 | 2.552 | 33.4 | 5.538 | 0.96 |  |
| Processing Rotate | 3.987 | 8.766 | 593.5 | 28.1 | 0.45 |  |
| Processing Skew | 3.331 | 7.473 | 587.7 | 25.4 | 0.45 |  |
| Throughput 1, DataGrid | 1.558 | 1.492 | - | - | 1.04 |  |
| Throughput 1, DrawScene | 1.921 | 3.024 | - | - | 0.64 |  |
| Throughput 1, Effects | 2.703 | 14.0 | - | - | 0.19 |  |
| Throughput 1, LoadResizeSave | 24.2 | 26.0 | - | - | 0.93 |  |
| Throughput 1, OpacityLayers | 4.519 | 5.510 | - | - | 0.82 |  |
| Throughput 1, WindowFrame | 1.423 | 2.834 | - | - | 0.50 |  |
| Throughput 1, WindowFrame4K | 4.007 | 11.0 | - | - | 0.36 |  |
| Throughput 1, WindowFrameZoom2 | 5.148 | 12.5 | - | - | 0.41 |  |
| Throughput 16, DataGrid | 13.5 | 65.5 | - | - | 0.21 |  |
| Throughput 16, Effects | 23.7 | 67.8 | - | - | 0.35 |  |
| Throughput 16, OpacityLayers | 30.1 | 35.0 | - | - | 0.86 |  |
| Throughput 16, WindowFrame | 15.5 | 31.9 | - | - | 0.49 |  |
| Throughput 16, WindowFrame4K | 49.2 | 79.3 | - | - | 0.62 |  |
| Throughput 16, WindowFrameZoom2 | 60.7 | 91.6 | - | - | 0.66 |  |
| Throughput 2, DataGrid | 1.810 | 3.634 | - | - | 0.50 |  |
| Throughput 2, DrawScene | 1.979 | 3.131 | - | - | 0.63 |  |
| Throughput 2, Effects | 4.301 | 15.3 | - | - | 0.28 |  |
| Throughput 2, LoadResizeSave | 25.0 | 28.2 | - | - | 0.89 |  |
| Throughput 2, OpacityLayers | 5.647 | 6.160 | - | - | 0.92 |  |
| Throughput 2, WindowFrame | 1.685 | 3.503 | - | - | 0.48 |  |
| Throughput 2, WindowFrame4K | 5.544 | 14.1 | - | - | 0.39 |  |
| Throughput 2, WindowFrameZoom2 | 7.314 | 16.1 | - | - | 0.45 |  |
| Throughput 4, DataGrid | 2.989 | 16.1 | - | - | 0.19 |  |
| Throughput 4, DrawScene | 2.200 | 3.420 | - | - | 0.64 |  |
| Throughput 4, Effects | 6.378 | 19.6 | - | - | 0.32 |  |
| Throughput 4, LoadResizeSave | 26.6 | 30.4 | - | - | 0.88 |  |
| Throughput 4, OpacityLayers | 7.582 | 9.669 | - | - | 0.78 |  |
| Throughput 4, WindowFrame | 3.066 | 7.704 | - | - | 0.40 |  |
| Throughput 4, WindowFrame4K | 10.5 | 21.0 | - | - | 0.50 |  |
| Throughput 4, WindowFrameZoom2 | 13.0 | 23.4 | - | - | 0.56 |  |
| Throughput 8, DataGrid | 6.924 | 32.8 | - | - | 0.21 |  |
| Throughput 8, Effects | 12.7 | 33.5 | - | - | 0.38 |  |
| Throughput 8, OpacityLayers | 15.3 | 17.8 | - | - | 0.86 |  |
| Throughput 8, WindowFrame | 7.635 | 15.9 | - | - | 0.48 |  |
| Throughput 8, WindowFrame4K | 23.7 | 40.5 | - | - | 0.58 |  |
| Throughput 8, WindowFrameZoom2 | 28.6 | 45.9 | - | - | 0.62 |  |
| UiFrame AnimationTick | 1.511 | 2.851 | - | - | 0.53 |  |
| UiFrame DataGrid | 1.601 | 1.466 | - | - | 1.09 |  |
| UiFrame DirtyRegion | 0.099 | 0.094 | - | - | 1.05 |  |
| UiFrame Effects | 2.672 | 13.9 | - | - | 0.19 |  |
| UiFrame OpacityLayers | 4.503 | 5.418 | - | - | 0.83 |  |
| UiFrame WindowFrame-1080p | 1.428 | 2.813 | - | - | 0.51 |  |
| UiFrame WindowFrame-4K | 4.004 | 11.0 | - | - | 0.36 |  |
| UiFrame WindowFrameZoom-1.25 | 2.205 | 4.761 | - | - | 0.46 |  |
| UiFrame WindowFrameZoom-1.5 | 3.037 | 6.495 | - | - | 0.47 |  |
| UiFrame WindowFrameZoom-2.0 | 5.311 | 12.4 | - | - | 0.43 |  |

## The picture stays on the GPU

| Test | SDM Full | SkiaSharp GPU | ProGPU | SDM / SkiaSharp GPU | |
|---|---:|---:|---:|---:|---|
| DrawShapes DrawBeziers | 0.758 | 6.543 | 1.723 | 0.12 |  |
| DrawShapes DrawPolygon | 0.333 | 1.430 | 1.734 | 0.23 |  |
| DrawShapes EllipseStressTest | 1.562 | 1.802 | 7.622 | 0.87 |  |
| DrawShapes FillPathGradientBrush | 0.581 | 0.627 | 1.405 | 0.93 |  |
| DrawShapes FillRectangle | 1.039 | 2.420 | 3.063 | 0.43 |  |
| DrawShapes FillWithPattern | 0.422 | 0.671 | 1.410 | 0.63 |  |
| DrawText Decorated | 0.608 | 1.053 | 2.285 | 0.58 |  |
| DrawText Outlined | 1.447 | 5.080 | 18.5 | 0.28 |  |
| DrawText Plain | 0.538 | 0.972 | 1.909 | 0.55 |  |
| DrawText RepeatedGlyphs | 0.594 | 1.076 | 2.005 | 0.55 |  |
| FillPolygon all-states | 2.909 | 3.486 | 13.8 | 0.83 |  |
| FillPolygon mississippi | 0.411 | 0.606 | 1.446 | 0.68 |  |
| FillPolygon utah | 0.336 | 0.579 | 1.450 | 0.58 |  |
| LargeImages Blur-1080p | 0.901 | 1.482 | - | 0.61 |  |
| LargeImages Blur-4K | 1.490 | 2.427 | - | 0.61 |  |
| LargeImages Enlarge-1080p | 1.032 | 1.375 | 7.774 | 0.75 |  |
| LargeImages Enlarge-4K | 2.200 | 2.204 | 25.7 | 1.00 |  |
| LargeImages Rotate-1080p | 1.045 | 1.403 | 6.579 | 0.74 |  |
| LargeImages Rotate-4K | 2.142 | 2.283 | 24.5 | 0.94 |  |
| LargeImages Shadow-1080p | 1.052 | 1.532 | - | 0.69 |  |
| LargeImages Shadow-4K | 1.654 | 3.211 | - | 0.52 |  |
| MapRender | 1.791 | 8.470 | 10.5 | 0.21 |  |
| Processing Crop | 0.073 | 0.531 | 7.902 | 0.14 | SDM drew on the CPU |
| Processing Resize | 0.975 | 0.781 | 3.886 | 1.25 |  |
| Processing Rotate | 0.901 | 0.787 | 8.817 | 1.15 |  |
| Processing Skew | 0.818 | 0.902 | 6.425 | 0.91 |  |
| Throughput 1, DataGrid | 1.901 | 2.106 | 6.424 | 0.90 |  |
| Throughput 1, DrawScene | 0.846 | 2.209 | 3.599 | 0.38 |  |
| Throughput 1, Effects | 1.581 | 3.232 | 38.4 | 0.49 |  |
| Throughput 1, LoadResizeSave | 24.3 | - | 113.8 | - | SDM drew on the CPU |
| Throughput 1, OpacityLayers | 3.493 | 5.863 | 38.5 | 0.60 |  |
| Throughput 1, WindowFrame | 1.329 | 2.286 | 4.620 | 0.58 |  |
| Throughput 1, WindowFrame4K | 1.906 | 3.122 | 7.515 | 0.61 |  |
| Throughput 1, WindowFrameZoom2 | 2.224 | 3.342 | 9.963 | 0.67 |  |
| Throughput 16, DataGrid | 9.739 | 75.8 | 63.0 | 0.13 |  |
| Throughput 16, Effects | 11.8 | 32.0 | 158.7 | 0.37 |  |
| Throughput 16, OpacityLayers | 39.2 | 50.9 | 529.3 | 0.77 |  |
| Throughput 16, WindowFrame | 8.842 | 20.7 | 44.2 | 0.43 |  |
| Throughput 16, WindowFrame4K | 11.1 | 28.5 | 80.9 | 0.39 |  |
| Throughput 16, WindowFrameZoom2 | 13.5 | 29.7 | 86.8 | 0.46 |  |
| Throughput 2, DataGrid | 2.345 | 5.081 | 9.509 | 0.46 |  |
| Throughput 2, DrawScene | 1.281 | 2.847 | 6.629 | 0.45 |  |
| Throughput 2, Effects | 2.382 | 5.184 | 44.7 | 0.46 |  |
| Throughput 2, LoadResizeSave | 25.0 | - | 124.1 | - | SDM drew on the CPU |
| Throughput 2, OpacityLayers | 5.681 | 10.2 | 68.9 | 0.56 |  |
| Throughput 2, WindowFrame | 1.810 | 2.851 | 6.732 | 0.63 |  |
| Throughput 2, WindowFrame4K | 2.969 | 4.490 | 12.6 | 0.66 |  |
| Throughput 2, WindowFrameZoom2 | 3.509 | 4.941 | 16.5 | 0.71 |  |
| Throughput 4, DataGrid | 3.429 | 18.8 | 16.8 | 0.18 |  |
| Throughput 4, DrawScene | 2.210 | 3.888 | 11.8 | 0.57 |  |
| Throughput 4, Effects | 4.037 | 8.490 | 54.4 | 0.48 |  |
| Throughput 4, LoadResizeSave | 26.6 | - | 140.8 | - | SDM drew on the CPU |
| Throughput 4, OpacityLayers | 10.4 | 12.5 | 130.2 | 0.83 |  |
| Throughput 4, WindowFrame | 2.884 | 5.818 | 12.6 | 0.50 |  |
| Throughput 4, WindowFrame4K | 5.117 | 8.687 | 21.8 | 0.59 |  |
| Throughput 4, WindowFrameZoom2 | 6.141 | 9.729 | 28.2 | 0.63 |  |
| Throughput 8, DataGrid | 5.255 | 37.3 | 29.8 | 0.14 |  |
| Throughput 8, Effects | 6.897 | 19.3 | 88.0 | 0.36 |  |
| Throughput 8, OpacityLayers | 19.8 | 25.3 | 258.8 | 0.79 |  |
| Throughput 8, WindowFrame | 4.749 | 10.7 | 23.0 | 0.44 |  |
| Throughput 8, WindowFrame4K | 8.281 | 15.4 | 39.6 | 0.54 |  |
| Throughput 8, WindowFrameZoom2 | 8.581 | 17.8 | 47.5 | 0.48 |  |
| UiFrame AnimationTick | 1.339 | 2.087 | 7.645 | 0.64 |  |
| UiFrame DataGrid | 1.836 | 2.851 | 6.072 | 0.64 |  |
| UiFrame DirtyRegion | 0.393 | 0.863 | 1.921 | 0.46 |  |
| UiFrame Effects | 1.547 | 3.186 | 38.9 | 0.49 |  |
| UiFrame OpacityLayers | 3.427 | 5.966 | 37.7 | 0.57 |  |
| UiFrame WindowFrame-1080p | 1.315 | 2.450 | 4.454 | 0.54 |  |
| UiFrame WindowFrame-4K | 1.887 | 3.032 | 7.584 | 0.62 |  |
| UiFrame WindowFrameZoom-1.25 | 1.537 | 2.713 | 6.345 | 0.57 |  |
| UiFrame WindowFrameZoom-1.5 | 1.746 | 2.868 | 7.725 | 0.61 |  |
| UiFrame WindowFrameZoom-2.0 | 2.204 | 3.366 | 9.898 | 0.65 |  |

## The picture is copied back into memory

| Test | SDM Full Readback | SkiaSharp GPU Readback | ProGPU Readback | SDM / SkiaSharp GPU Readback | |
|---|---:|---:|---:|---:|---|
| DrawShapes DrawBeziers | 0.802 | 6.871 | 2.394 | 0.12 |  |
| DrawShapes DrawPolygon | 0.387 | 1.987 | 2.330 | 0.20 |  |
| DrawShapes EllipseStressTest | 1.649 | 2.455 | 7.285 | 0.67 |  |
| DrawShapes FillPathGradientBrush | 1.759 | 1.040 | 2.458 | 1.69 | SDM drew on the CPU |
| DrawShapes FillRectangle | 1.070 | 2.573 | 3.367 | 0.42 |  |
| DrawShapes FillWithPattern | 0.135 | 1.224 | 2.667 | 0.11 | SDM drew on the CPU |
| DrawText Decorated | 0.657 | 1.207 | 2.925 | 0.54 |  |
| DrawText Outlined | 6.851 | 5.384 | 17.3 | 1.27 | SDM drew on the CPU |
| DrawText Plain | 0.596 | 1.291 | 2.378 | 0.46 |  |
| DrawText RepeatedGlyphs | 0.634 | 1.384 | 2.623 | 0.46 |  |
| FillPolygon all-states | 12.3 | 38.7 | 128.7 | 0.32 |  |
| FillPolygon mississippi | 0.166 | 1.423 | 4.542 | 0.12 | SDM drew on the CPU |
| FillPolygon utah | 0.162 | 1.466 | 4.644 | 0.11 | SDM drew on the CPU |
| LargeImages Blur-1080p | 3.542 | 2.502 | - | 1.42 | SDM drew on the CPU |
| LargeImages Blur-4K | 17.3 | 6.274 | - | 2.76 |  |
| LargeImages Enlarge-1080p | 1.691 | 3.229 | 16.5 | 0.52 |  |
| LargeImages Enlarge-4K | 6.059 | 8.577 | 54.6 | 0.71 |  |
| LargeImages Rotate-1080p | 1.661 | 3.171 | 15.8 | 0.52 |  |
| LargeImages Rotate-4K | 5.899 | 8.215 | 53.2 | 0.72 |  |
| LargeImages Shadow-1080p | 1.677 | 2.498 | - | 0.67 |  |
| LargeImages Shadow-4K | 5.091 | 6.911 | - | 0.74 |  |
| MapRender | 2.712 | 10.4 | 19.4 | 0.26 |  |
| Processing Crop | 0.070 | 1.084 | 7.962 | 0.06 | SDM drew on the CPU |
| Processing Resize | 0.996 | 0.949 | 2.249 | 1.05 |  |
| Processing Rotate | 3.189 | 4.177 | 29.1 | 0.76 |  |
| Processing Skew | 2.678 | 3.727 | 22.6 | 0.72 |  |
| Throughput 1, DataGrid | 2.514 | 3.388 | 13.6 | 0.74 |  |
| Throughput 1, DrawScene | 0.890 | 2.676 | 3.943 | 0.33 |  |
| Throughput 1, Effects | 2.309 | 3.651 | 47.3 | 0.63 |  |
| Throughput 1, LoadResizeSave | 24.0 | - | 113.5 | - | SDM drew on the CPU |
| Throughput 1, OpacityLayers | 4.306 | 7.020 | 45.2 | 0.61 |  |
| Throughput 1, WindowFrame | 1.983 | 2.649 | 11.0 | 0.75 |  |
| Throughput 1, WindowFrame4K | 4.484 | 6.242 | 34.9 | 0.72 |  |
| Throughput 1, WindowFrameZoom2 | 4.860 | 6.403 | 37.1 | 0.76 |  |
| Throughput 16, DataGrid | 20.4 | 87.8 | 90.7 | 0.23 |  |
| Throughput 16, Effects | 20.8 | 37.1 | 187.7 | 0.56 |  |
| Throughput 16, OpacityLayers | 46.9 | 55.2 | 530.6 | 0.85 |  |
| Throughput 16, WindowFrame | 17.1 | 32.6 | 54.4 | 0.53 |  |
| Throughput 16, WindowFrame4K | 56.4 | 77.2 | 136.9 | 0.73 |  |
| Throughput 16, WindowFrameZoom2 | 55.7 | 78.8 | 151.3 | 0.71 |  |
| Throughput 2, DataGrid | 3.522 | 7.206 | 19.4 | 0.49 |  |
| Throughput 2, DrawScene | 1.401 | 3.275 | 5.666 | 0.43 |  |
| Throughput 2, Effects | 3.884 | 5.872 | 52.5 | 0.66 |  |
| Throughput 2, LoadResizeSave | 25.0 | - | 123.4 | - | SDM drew on the CPU |
| Throughput 2, OpacityLayers | 7.241 | 10.6 | 75.8 | 0.68 |  |
| Throughput 2, WindowFrame | 2.891 | 4.041 | 13.1 | 0.72 |  |
| Throughput 2, WindowFrame4K | 7.430 | 10.3 | 40.9 | 0.72 |  |
| Throughput 2, WindowFrameZoom2 | 7.799 | 10.9 | 42.1 | 0.72 |  |
| Throughput 4, DataGrid | 5.293 | 20.9 | 28.0 | 0.25 |  |
| Throughput 4, DrawScene | 2.535 | 3.928 | 8.074 | 0.65 |  |
| Throughput 4, Effects | 6.496 | 11.5 | 64.3 | 0.56 |  |
| Throughput 4, LoadResizeSave | 26.7 | - | 142.8 | - | SDM drew on the CPU |
| Throughput 4, OpacityLayers | 11.9 | 15.6 | 138.5 | 0.77 |  |
| Throughput 4, WindowFrame | 4.548 | 8.787 | 18.1 | 0.52 |  |
| Throughput 4, WindowFrame4K | 11.7 | 20.1 | 49.6 | 0.58 |  |
| Throughput 4, WindowFrameZoom2 | 12.1 | 20.6 | 53.8 | 0.59 |  |
| Throughput 8, DataGrid | 9.216 | 42.9 | 56.0 | 0.22 |  |
| Throughput 8, Effects | 10.9 | 20.1 | 110.6 | 0.54 |  |
| Throughput 8, OpacityLayers | 23.5 | 25.7 | 271.8 | 0.91 |  |
| Throughput 8, WindowFrame | 8.299 | 16.0 | 26.5 | 0.52 |  |
| Throughput 8, WindowFrame4K | 24.1 | 39.1 | 74.2 | 0.62 |  |
| Throughput 8, WindowFrameZoom2 | 24.6 | 39.1 | 82.0 | 0.63 |  |
| UiFrame AnimationTick | 1.943 | 2.430 | 16.1 | 0.80 |  |
| UiFrame DataGrid | 2.455 | 3.373 | 13.1 | 0.73 |  |
| UiFrame DirtyRegion | 0.099 | 1.479 | 8.710 | 0.07 | SDM drew on the CPU |
| UiFrame Effects | 2.275 | 3.590 | 47.7 | 0.63 |  |
| UiFrame OpacityLayers | 4.265 | 6.970 | 44.3 | 0.61 |  |
| UiFrame WindowFrame-1080p | 1.935 | 2.778 | 10.3 | 0.70 |  |
| UiFrame WindowFrame-4K | 4.464 | 6.121 | 32.9 | 0.73 |  |
| UiFrame WindowFrameZoom-1.25 | 2.581 | 3.918 | 15.6 | 0.66 |  |
| UiFrame WindowFrameZoom-1.5 | 3.239 | 4.386 | 20.6 | 0.74 |  |
| UiFrame WindowFrameZoom-2.0 | 4.802 | 6.337 | 35.2 | 0.76 |  |

## SDM on Auto (`GpuMode.Auto`) against SkiaSharp GPU, picture copied back

| Test | SDM GPU | SkiaSharp GPU Readback | SDM / SkiaSharp GPU Readback | |
|---|---:|---:|---:|---|
| LargeImages Blur-1080p | 3.713 | 2.502 | 1.48 | SDM drew on the CPU |
| LargeImages Blur-4K | 18.3 | 6.274 | 2.92 | SDM drew on the CPU |
| LargeImages Enlarge-1080p | 2.928 | 3.229 | 0.91 | SDM drew on the CPU |
| LargeImages Enlarge-4K | 10.5 | 8.577 | 1.23 | SDM drew on the CPU |
| LargeImages Rotate-1080p | 7.955 | 3.171 | 2.51 | SDM drew on the CPU |
| LargeImages Rotate-4K | 21.2 | 8.215 | 2.58 |  |
| LargeImages Shadow-1080p | 4.976 | 2.498 | 1.99 | SDM drew on the CPU |
| LargeImages Shadow-4K | 22.1 | 6.911 | 3.19 | SDM drew on the CPU |
| LoadResizeSave | 370.2 | - | - | SDM drew on the CPU |
| Processing Crop | 0.073 | 1.084 | 0.07 | SDM drew on the CPU |
| Processing Resize | 2.088 | 0.949 | 2.20 | SDM drew on the CPU |
| Processing Rotate | 3.980 | 4.177 | 0.95 | SDM drew on the CPU |
| Processing Skew | 3.345 | 3.727 | 0.90 | SDM drew on the CPU |
| Throughput 1, DataGrid | 1.572 | 3.388 | 0.46 | SDM drew on the CPU |
| Throughput 1, DrawScene | 1.918 | 2.676 | 0.72 | SDM drew on the CPU |
| Throughput 1, Effects | 2.720 | 3.651 | 0.74 | SDM drew on the CPU |
| Throughput 1, LoadResizeSave | 24.1 | - | - | SDM drew on the CPU |
| Throughput 1, OpacityLayers | 4.532 | 7.020 | 0.65 | SDM drew on the CPU |
| Throughput 1, WindowFrame | 1.435 | 2.649 | 0.54 | SDM drew on the CPU |
| Throughput 1, WindowFrame4K | 4.010 | 6.242 | 0.64 | SDM drew on the CPU |
| Throughput 1, WindowFrameZoom2 | 5.133 | 6.403 | 0.80 | SDM drew on the CPU |
| Throughput 16, DataGrid | 13.4 | 87.8 | 0.15 | SDM drew on the CPU |
| Throughput 16, Effects | 24.1 | 37.1 | 0.65 | SDM drew on the CPU |
| Throughput 16, OpacityLayers | 30.2 | 55.2 | 0.55 | SDM drew on the CPU |
| Throughput 16, WindowFrame | 15.4 | 32.6 | 0.47 | SDM drew on the CPU |
| Throughput 16, WindowFrame4K | 49.5 | 77.2 | 0.64 | SDM drew on the CPU |
| Throughput 16, WindowFrameZoom2 | 60.4 | 78.8 | 0.77 | SDM drew on the CPU |
| Throughput 2, DataGrid | 1.785 | 7.206 | 0.25 | SDM drew on the CPU |
| Throughput 2, DrawScene | 1.946 | 3.275 | 0.59 | SDM drew on the CPU |
| Throughput 2, Effects | 4.299 | 5.872 | 0.73 | SDM drew on the CPU |
| Throughput 2, LoadResizeSave | 25.1 | - | - | SDM drew on the CPU |
| Throughput 2, OpacityLayers | 5.667 | 10.6 | 0.53 | SDM drew on the CPU |
| Throughput 2, WindowFrame | 1.702 | 4.041 | 0.42 | SDM drew on the CPU |
| Throughput 2, WindowFrame4K | 5.555 | 10.3 | 0.54 | SDM drew on the CPU |
| Throughput 2, WindowFrameZoom2 | 7.234 | 10.9 | 0.67 | SDM drew on the CPU |
| Throughput 4, DataGrid | 2.974 | 20.9 | 0.14 | SDM drew on the CPU |
| Throughput 4, DrawScene | 2.194 | 3.928 | 0.56 | SDM drew on the CPU |
| Throughput 4, Effects | 6.393 | 11.5 | 0.56 |  |
| Throughput 4, LoadResizeSave | 26.6 | - | - | SDM drew on the CPU |
| Throughput 4, OpacityLayers | 7.652 | 15.6 | 0.49 | SDM drew on the CPU |
| Throughput 4, WindowFrame | 3.055 | 8.787 | 0.35 | SDM drew on the CPU |
| Throughput 4, WindowFrame4K | 10.3 | 20.1 | 0.51 | SDM drew on the CPU |
| Throughput 4, WindowFrameZoom2 | 13.2 | 20.6 | 0.64 | SDM drew on the CPU |
| Throughput 8, DataGrid | 6.956 | 42.9 | 0.16 | SDM drew on the CPU |
| Throughput 8, Effects | 12.8 | 20.1 | 0.64 | SDM drew on the CPU |
| Throughput 8, OpacityLayers | 15.5 | 25.7 | 0.60 | SDM drew on the CPU |
| Throughput 8, WindowFrame | 7.498 | 16.0 | 0.47 | SDM drew on the CPU |
| Throughput 8, WindowFrame4K | 23.5 | 39.1 | 0.60 | SDM drew on the CPU |
| Throughput 8, WindowFrameZoom2 | 29.1 | 39.1 | 0.74 | SDM drew on the CPU |
| UiFrame AnimationTick | 1.515 | 2.430 | 0.62 | SDM drew on the CPU |
| UiFrame DataGrid | 1.558 | 3.373 | 0.46 | SDM drew on the CPU |
| UiFrame DirtyRegion | 0.099 | 1.479 | 0.07 | SDM drew on the CPU |
| UiFrame Effects | 2.657 | 3.590 | 0.74 | SDM drew on the CPU |
| UiFrame OpacityLayers | 4.331 | 6.970 | 0.62 | SDM drew on the CPU |
| UiFrame WindowFrame-1080p | 1.436 | 2.778 | 0.52 | SDM drew on the CPU |
| UiFrame WindowFrame-4K | 4.002 | 6.121 | 0.65 | SDM drew on the CPU |
| UiFrame WindowFrameZoom-1.25 | 2.265 | 3.918 | 0.58 | SDM drew on the CPU |
| UiFrame WindowFrameZoom-1.5 | 3.024 | 4.386 | 0.69 | SDM drew on the CPU |
| UiFrame WindowFrameZoom-2.0 | 5.272 | 6.337 | 0.83 | SDM drew on the CPU |
