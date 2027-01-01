# SDM 4.2.1-beta.21 on Windows x64 (Core i7-8700K, Radeon Pro WX 2100), December 31, 2026

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.21+79137395664598b9e1e440639a9838fe2d4b05f7; Ready: AMD Radeon Pro WX 2100 (Direct3D 12). The CPU is faster for every operation here.
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: AMD Radeon Pro WX 2100 (D3D12)
skia:     SkiaSharp 4.154.0.0, Ganesh; GPU: AMD Radeon Pro WX 2100 (Direct3D 12)
others:   SkiaSharp 4.154.0 (CPU, with SKGraphics.Init), GDI+ through System.Drawing.Common 8.0.0, Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0
machine:  Intel(R) Core(TM) i7-8700K CPU @ 3.70GHz, 12 logical cores, Microsoft Windows 11 Pro 10.0.26300
gpus:     AMD Radeon Pro WX 2100, driver 30.0.21002.46; Intel(R) UHD Graphics 630, driver 31.0.101.2141
runtime:  Microsoft.NETCore.App 11.0.0 (every engine)
commit:   0393577f63ff81875537c74a166d593c2dd8d568
run:      December 31, 2026, 12:05 to 13:44 EST, one suite and one engine at a time
demos:    SkiaSharp 4.159.0, SDM 4.2.1-beta.21, 1920 x 1080, .NET 11.0.0
```

Ratios are SDM time / other time: below 1, SDM is faster. NOTES.md has the conditions.

The report has two separate comparisons on different tests. Don't add them up.

- **A. On the CPU:** 95 tests. Every library draws on the processor.
- **B. On the graphics card:** 15 animated demos (B1), and the drawing tests again with every library on the graphics card (B2).

## A. On the CPU

| SDM against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| GDI+ | 91 | **89** | 87 | 3 | 1 |
| SkiaSharp | 95 | **82** | 82 | 6 | 7 |
| - without the 7 tests SkiaSharp draws differently | 88 | **76** | 76 | 6 | 6 |
| Magick.NET | 5 | **5** | 5 | 0 | 0 |
| NetVips | 5 | **5** | 5 | 0 | 0 |
| MagicScaler | 1 | **1** | 1 | 0 | 0 |

The 7 tests: DrawShapes FillPathGradientBrush and FillWithPattern, Processing Resize, LoadResizeSave, Throughput LoadResizeSave with 1, 2 and 4 workers.

### SDM CPU against SkiaSharp CPU: every test where SDM is more than 5% slower or within 5%

| Test | SDM | Other | SDM / other | |
|---|---:|---:|---:|---|
| Throughput Workers=2, Workload=WindowFrameZoom2 | 15.5 ms | 15.4 ms | 1.01 | within 5% |
| Throughput Workers=2, Workload=WindowFrame4K | 13.4 ms | 13.1 ms | 1.02 | within 5% |
| Throughput Workers=4, Workload=WindowFrame4K | 26.4 ms | 25.8 ms | 1.03 | within 5% |
| Throughput Workers=16, Workload=WindowFrame4K | 110.5 ms | 107.4 ms | 1.03 | within 5% |
| UiFrame DirtyRegion | 0.175 ms | 0.170 ms | 1.03 | within 5% |
| Throughput Workers=4, Workload=OpacityLayers | 14.4 ms | 13.7 ms | 1.05 | within 5% |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 128.6 ms | 115.7 ms | 1.11 |  |
| Throughput Workers=8, Workload=WindowFrame4K | 53.8 ms | 48.1 ms | 1.12 |  |
| Throughput Workers=4, Workload=WindowFrameZoom2 | 30.1 ms | 26.1 ms | 1.15 |  |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 61.5 ms | 50.3 ms | 1.22 |  |
| Throughput Workers=8, Workload=OpacityLayers | 30.3 ms | 23.6 ms | 1.28 |  |
| Throughput Workers=16, Workload=OpacityLayers | 60.8 ms | 46.3 ms | 1.31 |  |
| DrawShapes FillPathGradientBrush | 2.733 ms | 0.956 ms | 2.86 |  |

### SDM CPU against GDI+: every test where SDM is more than 5% slower or within 5%

| Test | SDM | Other | SDM / other | |
|---|---:|---:|---:|---|
| JpegEncode Image=mid-420-exif.jpg, Quality=90 | 13.6 ms | 14.3 ms | 0.95 | within 5% |
| JpegEncode Image=mid-420-exif.jpg, Quality=100 | 16.5 ms | 16.5 ms | 1.00 | within 5% |
| JpegEncode Image=adobergb-icc.jpg, Quality=100 | 10.0 ms | 9.868 ms | 1.01 | within 5% |
| DrawShapes FillPathGradientBrush | 2.733 ms | 2.587 ms | 1.06 |  |

## B. On the graphics card

SDM with `GpuMode.Full`: the graphics card draws the whole picture. An application has to switch this mode on.

### B1. The 15 demos at 1920 x 1080

Median over 5 rounds of the median frame time of each round, ms.

| Demo | SkiaSharp CPU | SkiaSharp GPU | SDM CPU (GpuMode.Off) | SDM Full (GpuMode.Full) | SDM CPU / SkiaSharp CPU | SDM Full / SkiaSharp GPU |
|---|---:|---:|---:|---:|---:|---:|
| AuroraFireworks | 40.23 | 6.97 | 10.75 | 6.65 | 0.27 | 0.95 |
| SkiaBreakout | 10.16 | 2.49 | 7.71 | 3.39 | 0.76 | 1.36 |
| NeonWaveform | 74.01 | 37.24 | 40.23 | 12.98 | 0.54 | 0.35 |
| FlowField | 11.41 | 68.16 | 7.18 | 3.80 | 0.63 | 0.06 |
| SkiaFlap | 5.30 | 1.76 | 2.15 | 2.48 | 0.41 | 1.41 |
| HyperWarp | 18.53 | 9.28 | 15.94 | 3.23 | 0.86 | 0.35 |
| KaleidoPaint | 15.15 | 21.05 | 9.28 | 9.76 | 0.61 | 0.46 |
| SkiaTris | 12.74 | 1.89 | 9.42 | 3.80 | 0.74 | 2.01 |
| SpiroHarmonograph | 42.47 | 18.16 | 29.28 | 13.71 | 0.69 | 0.75 |
| Skia2048 | 7.58 | 1.60 | 6.27 | 2.49 | 0.83 | 1.56 |
| SkiaSnake | 13.51 | 1.64 | 6.32 | 3.19 | 0.47 | 1.95 |
| LifeBloom | 43.98 | 12.38 | 26.61 | 6.09 | 0.61 | 0.49 |
| SkiaPong | 3.40 | 1.03 | 3.20 | 2.43 | 0.94 | 2.36 |
| GravityWells | 8.24 | 2.06 | 4.27 | 2.73 | 0.52 | 1.33 |
| SkiaAsteroids | 4.12 | 2.60 | 4.18 | 2.20 | 1.01 | 0.85 |

More than 5% faster / within 5% / more than 5% slower: SDM Full against SkiaSharp GPU **7 / 1 / 7**, SDM CPU against SkiaSharp CPU **14 / 1 / 0**. The four demos made of custom shaders are left out: SDM has none.

### B2. The drawing tests on the graphics card

| SDM Full against | Tests | SDM more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|
| SkiaSharp GPU, picture kept on the GPU | 69 | **12** | 1 | 56 |
| - one picture at a time | 36 | **8** | 1 | 27 |
| - several pictures at once (Throughput) | 33 | **4** | 0 | 29 |
| SkiaSharp GPU, picture copied back | 69 | **30** | 3 | 36 |
| - one picture at a time | 36 | **22** | 2 | 12 |
| - several pictures at once (Throughput) | 33 | **8** | 1 | 24 |
| ProGPU, picture kept on the GPU | 64 | **35** | 0 | 29 |
| - one picture at a time | 28 | **18** | 0 | 10 |
| - several pictures at once (Throughput) | 36 | **17** | 0 | 19 |
| ProGPU, picture copied back | 66 | **53** | 1 | 12 |
| - one picture at a time | 30 | **28** | 0 | 2 |
| - several pictures at once (Throughput) | 36 | **25** | 1 | 10 |

With the picture kept on the graphics card, SkiaSharp is ahead of SDM, most of all in large blurs, shadows and scaled images, and when several threads draw on the one graphics card.
When one picture at a time is drawn and copied into memory, SDM is ahead in 22 of 36.

**Read this with care.** With the picture kept on the GPU, SDM's time includes a second small GPU operation, because SDM has no call that only waits; SkiaSharp and ProGPU don't have that cost.
It weighs most in the small tests. In some tests SDM did the work on the CPU in this mode (see bench/README.md); they are marked CPU below when SDM is not faster. Without them:

- SDM Full against SkiaSharp GPU, picture kept on the GPU: SDM drew 2 of the 69 tests on the CPU. In the other 67: 11 faster, 1 within 5%, 55 slower.
- SDM Full against SkiaSharp GPU, picture copied back: SDM drew 10 of the 69 tests on the CPU. In the other 59: 21 faster, 3 within 5%, 35 slower.
- SDM Full against ProGPU, picture kept on the GPU: SDM drew 4 of the 64 tests on the CPU. In the other 60: 31 faster, 0 within 5%, 29 slower.
- SDM Full against ProGPU, picture copied back: SDM drew 9 of the 66 tests on the CPU. In the other 57: 44 faster, 1 within 5%, 12 slower.

ProGPU failed in FillPolygon all-states and DrawText Outlined, and with the picture kept on the GPU also in FillPolygon mississippi and DrawText Plain. These are not counted.

### SDM Full against SkiaSharp GPU, picture kept on the GPU: every test where SDM is more than 5% slower or within 5%

| Test | SDM | Other | SDM / other | |
|---|---:|---:|---:|---|
| UiFrame DataGrid | 3.452 ms | 3.354 ms | 1.03 | within 5% |
| Throughput Workers=1, Workload=DataGrid | 3.692 ms | 3.406 ms | 1.08 |  |
| UiFrame WindowFrame-4K | 3.442 ms | 2.985 ms | 1.15 |  |
| Throughput Workers=2, Workload=DataGrid | 17.1 ms | 13.9 ms | 1.23 |  |
| UiFrame WindowFrame-1080p | 3.208 ms | 2.503 ms | 1.28 |  |
| DrawShapes FillRectangle | 2.780 ms | 2.058 ms | 1.35 |  |
| MapRender  | 15.9 ms | 11.0 ms | 1.45 |  |
| DrawText Outlined | 24.5 ms | 16.8 ms | 1.46 |  |
| Throughput Workers=1, Workload=WindowFrame4K | 4.672 ms | 3.112 ms | 1.50 |  |
| UiFrame WindowFrameZoom-1.5 | 4.630 ms | 3.005 ms | 1.54 |  |
| Throughput Workers=1, Workload=WindowFrame | 4.420 ms | 2.594 ms | 1.70 |  |
| UiFrame AnimationTick | 3.402 ms | 1.906 ms | 1.78 |  |
| Throughput Workers=4, Workload=WindowFrame4K | 50.6 ms | 27.3 ms | 1.85 |  |
| Throughput Workers=4, Workload=WindowFrameZoom2 | 51.9 ms | 28.0 ms | 1.85 |  |
| DrawShapes FillWithPattern | 2.204 ms | 1.054 ms | 2.09 |  |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 126.8 ms | 57.3 ms | 2.22 |  |
| Throughput Workers=8, Workload=WindowFrame4K | 118.9 ms | 52.1 ms | 2.28 |  |
| DrawShapes EllipseStressTest | 3.286 ms | 1.406 ms | 2.34 |  |
| UiFrame WindowFrameZoom-2.0 | 6.145 ms | 2.597 ms | 2.37 |  |
| UiFrame OpacityLayers | 8.012 ms | 3.382 ms | 2.37 |  |
| Throughput Workers=1, Workload=OpacityLayers | 7.823 ms | 3.300 ms | 2.37 |  |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 258.5 ms | 108.6 ms | 2.38 |  |
| Throughput Workers=1, Workload=WindowFrameZoom2 | 6.386 ms | 2.652 ms | 2.41 |  |
| UiFrame DirtyRegion | 0.761 ms | 0.308 ms | 2.47 |  |
| Throughput Workers=4, Workload=WindowFrame | 49.7 ms | 20.1 ms | 2.48 |  |
| UiFrame WindowFrameZoom-1.25 | 5.019 ms | 1.996 ms | 2.51 |  |
| Throughput Workers=16, Workload=WindowFrame4K | 260.6 ms | 95.5 ms | 2.73 |  |
| Throughput Workers=4, Workload=Effects | 65.8 ms | 23.9 ms | 2.75 |  |
| Throughput Workers=8, Workload=WindowFrame | 119.7 ms | 42.3 ms | 2.83 |  |
| Throughput Workers=8, Workload=Effects | 133.1 ms | 45.7 ms | 2.91 |  |
| Throughput Workers=16, Workload=Effects | 264.0 ms | 84.1 ms | 3.14 |  |
| Throughput Workers=16, Workload=WindowFrame | 246.8 ms | 77.4 ms | 3.19 |  |
| Throughput Workers=2, Workload=DrawScene | 17.3 ms | 4.589 ms | 3.78 |  |
| LargeImages Enlarge-1080p | 7.439 ms | 1.951 ms | 3.81 |  |
| Throughput Workers=2, Workload=WindowFrame4K | 17.1 ms | 4.354 ms | 3.94 |  |
| Throughput Workers=1, Workload=Effects | 13.2 ms | 3.118 ms | 4.22 |  |
| LargeImages Enlarge-4K | 26.4 ms | 5.710 ms | 4.62 |  |
| Throughput Workers=2, Workload=WindowFrame | 17.0 ms | 3.665 ms | 4.63 |  |
| DrawShapes FillPathGradientBrush | 5.210 ms | 1.058 ms | 4.92 |  |
| Throughput Workers=2, Workload=WindowFrameZoom2 | 21.4 ms | 4.338 ms | 4.93 |  |
| LargeImages Rotate-1080p | 9.371 ms | 1.841 ms | 5.09 |  |
| UiFrame Effects | 13.4 ms | 2.326 ms | 5.75 |  |
| Throughput Workers=2, Workload=OpacityLayers | 29.8 ms | 5.040 ms | 5.92 |  |
| LargeImages Rotate-4K | 33.4 ms | 5.586 ms | 5.97 |  |
| Throughput Workers=4, Workload=OpacityLayers | 76.4 ms | 10.8 ms | 7.07 |  |
| Processing Skew | 8.830 ms | 1.208 ms | 7.31 |  |
| Processing Rotate | 10.2 ms | 1.241 ms | 8.23 |  |
| FillPolygon all-states | 17.3 ms | 1.918 ms | 9.01 |  CPU |
| Throughput Workers=8, Workload=OpacityLayers | 213.3 ms | 22.7 ms | 9.38 |  |
| Throughput Workers=2, Workload=Effects | 41.8 ms | 4.263 ms | 9.79 |  |
| Throughput Workers=16, Workload=OpacityLayers | 486.8 ms | 44.7 ms | 10.89 |  |
| Throughput Workers=4, Workload=DrawScene | 49.2 ms | 4.399 ms | 11.20 |  |
| Processing Resize | 13.1 ms | 1.113 ms | 11.80 |  |
| LargeImages Shadow-1080p | 19.5 ms | 1.610 ms | 12.13 |  |
| LargeImages Blur-1080p | 20.7 ms | 1.612 ms | 12.82 |  |
| LargeImages Blur-4K | 80.4 ms | 3.408 ms | 23.59 |  |
| LargeImages Shadow-4K | 80.1 ms | 3.306 ms | 24.24 |  |

### SDM Full against SkiaSharp GPU, picture copied back: every test where SDM is more than 5% slower or within 5%

| Test | SDM | Other | SDM / other | |
|---|---:|---:|---:|---|
| MapRender  | 25.1 ms | 24.9 ms | 1.01 | within 5% |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 135.5 ms | 130.1 ms | 1.04 | within 5% |
| Processing Skew | 15.4 ms | 14.6 ms | 1.05 | within 5% |
| Throughput Workers=16, Workload=WindowFrame4K | 259.5 ms | 245.5 ms | 1.06 |  |
| Throughput Workers=4, Workload=WindowFrameZoom2 | 70.4 ms | 65.1 ms | 1.08 |  |
| UiFrame OpacityLayers | 11.0 ms | 10.1 ms | 1.09 |  |
| Throughput Workers=2, Workload=WindowFrame4K | 34.5 ms | 31.4 ms | 1.10 |  |
| Throughput Workers=8, Workload=WindowFrame4K | 133.9 ms | 120.0 ms | 1.12 |  |
| Throughput Workers=1, Workload=OpacityLayers | 11.6 ms | 10.3 ms | 1.13 |  |
| Throughput Workers=2, Workload=WindowFrameZoom2 | 38.1 ms | 32.9 ms | 1.16 |  |
| DrawShapes EllipseStressTest | 2.853 ms | 2.447 ms | 1.17 |  |
| DrawShapes FillPathGradientBrush | 2.734 ms | 2.292 ms | 1.19 |  CPU |
| Throughput Workers=1, Workload=Effects | 11.1 ms | 9.315 ms | 1.19 |  |
| DrawText Plain | 1.960 ms | 1.584 ms | 1.24 |  |
| Throughput Workers=2, Workload=DataGrid | 33.5 ms | 26.3 ms | 1.28 |  |
| LargeImages Enlarge-1080p | 9.789 ms | 7.377 ms | 1.33 |  |
| UiFrame Effects | 11.0 ms | 8.112 ms | 1.35 |  |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 362.1 ms | 265.8 ms | 1.36 |  |
| LargeImages Enlarge-4K | 34.8 ms | 23.7 ms | 1.47 |  |
| LargeImages Rotate-1080p | 11.5 ms | 7.286 ms | 1.58 |  |
| Throughput Workers=4, Workload=WindowFrame4K | 103.8 ms | 64.7 ms | 1.60 |  |
| LargeImages Rotate-4K | 42.1 ms | 24.5 ms | 1.72 |  |
| Throughput Workers=4, Workload=Effects | 65.0 ms | 35.3 ms | 1.84 |  |
| Throughput Workers=4, Workload=WindowFrame | 64.8 ms | 32.5 ms | 1.99 |  |
| Throughput Workers=8, Workload=WindowFrame | 127.0 ms | 58.2 ms | 2.18 |  |
| Throughput Workers=8, Workload=Effects | 132.6 ms | 60.6 ms | 2.19 |  |
| Throughput Workers=16, Workload=WindowFrame | 258.8 ms | 104.3 ms | 2.48 |  |
| Throughput Workers=2, Workload=OpacityLayers | 34.0 ms | 12.9 ms | 2.64 |  |
| Throughput Workers=4, Workload=OpacityLayers | 64.0 ms | 24.1 ms | 2.65 |  |
| Throughput Workers=2, Workload=DrawScene | 17.1 ms | 6.251 ms | 2.74 |  |
| Throughput Workers=2, Workload=WindowFrame | 34.4 ms | 11.7 ms | 2.93 |  |
| Throughput Workers=2, Workload=Effects | 37.1 ms | 12.5 ms | 2.97 |  |
| Throughput Workers=16, Workload=Effects | 335.7 ms | 111.0 ms | 3.02 |  |
| LargeImages Shadow-1080p | 24.2 ms | 7.142 ms | 3.39 |  |
| LargeImages Shadow-4K | 99.5 ms | 25.2 ms | 3.95 |  |
| Throughput Workers=16, Workload=OpacityLayers | 445.6 ms | 96.8 ms | 4.60 |  |
| Throughput Workers=8, Workload=OpacityLayers | 236.1 ms | 42.2 ms | 5.60 |  |
| Throughput Workers=4, Workload=DrawScene | 48.8 ms | 7.747 ms | 6.30 |  |
| Processing Resize | 13.1 ms | 1.361 ms | 9.62 |  |

### SDM Full against ProGPU, picture kept on the GPU: every test where SDM is more than 5% slower or within 5%

| Test | SDM | Other | SDM / other | |
|---|---:|---:|---:|---|
| UiFrame WindowFrameZoom-1.25 | 5.019 ms | 4.609 ms | 1.09 |  |
| Throughput Workers=1, Workload=WindowFrame | 4.420 ms | 3.766 ms | 1.17 |  |
| DrawShapes DrawPolygon | 1.553 ms | 1.290 ms | 1.20 |  |
| LargeImages Enlarge-4K | 26.4 ms | 21.0 ms | 1.26 |  |
| LargeImages Enlarge-1080p | 7.439 ms | 5.866 ms | 1.27 |  |
| Throughput Workers=2, Workload=WindowFrame4K | 17.1 ms | 11.4 ms | 1.51 |  |
| Throughput Workers=2, Workload=WindowFrameZoom2 | 21.4 ms | 14.2 ms | 1.51 |  |
| LargeImages Rotate-4K | 33.4 ms | 20.6 ms | 1.62 |  |
| LargeImages Rotate-1080p | 9.371 ms | 5.785 ms | 1.62 |  |
| Throughput Workers=1, Workload=DrawScene | 3.815 ms | 2.292 ms | 1.66 |  |
| DrawShapes FillWithPattern | 2.204 ms | 1.269 ms | 1.74 |  |
| Throughput Workers=4, Workload=WindowFrameZoom2 | 51.9 ms | 28.5 ms | 1.82 |  |
| Throughput Workers=4, Workload=DataGrid | 48.7 ms | 23.8 ms | 2.05 |  |
| Throughput Workers=4, Workload=WindowFrame4K | 50.6 ms | 22.0 ms | 2.30 |  |
| Throughput Workers=8, Workload=WindowFrameZoom2 | 126.8 ms | 53.4 ms | 2.37 |  |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 258.5 ms | 105.1 ms | 2.46 |  |
| Throughput Workers=8, Workload=DataGrid | 114.9 ms | 45.2 ms | 2.54 |  |
| Throughput Workers=8, Workload=WindowFrame4K | 118.9 ms | 42.9 ms | 2.77 |  |
| Throughput Workers=2, Workload=WindowFrame | 17.0 ms | 5.902 ms | 2.87 |  |
| Throughput Workers=16, Workload=WindowFrame4K | 260.6 ms | 83.2 ms | 3.13 |  |
| Throughput Workers=16, Workload=DataGrid | 245.5 ms | 77.2 ms | 3.18 |  |
| Throughput Workers=2, Workload=DrawScene | 17.3 ms | 4.141 ms | 4.18 |  |
| Throughput Workers=4, Workload=WindowFrame | 49.7 ms | 11.5 ms | 4.34 |  |
| DrawShapes FillPathGradientBrush | 5.210 ms | 1.187 ms | 4.39 |  |
| DrawShapes DrawBeziers | 6.916 ms | 1.317 ms | 5.25 |  |
| Throughput Workers=8, Workload=WindowFrame | 119.7 ms | 22.3 ms | 5.37 |  |
| Processing Resize | 13.1 ms | 2.430 ms | 5.41 |  |
| Throughput Workers=4, Workload=DrawScene | 49.2 ms | 8.570 ms | 5.75 |  |
| Throughput Workers=16, Workload=WindowFrame | 246.8 ms | 42.9 ms | 5.75 |  |

### SDM Full against ProGPU, picture copied back: every test where SDM is more than 5% slower or within 5%

| Test | SDM | Other | SDM / other | |
|---|---:|---:|---:|---|
| Throughput Workers=4, Workload=WindowFrame4K | 103.8 ms | 107.3 ms | 0.97 | within 5% |
| Throughput Workers=2, Workload=WindowFrame | 34.4 ms | 30.5 ms | 1.13 |  |
| Throughput Workers=16, Workload=WindowFrameZoom2 | 362.1 ms | 311.3 ms | 1.16 |  |
| Throughput Workers=4, Workload=DataGrid | 65.3 ms | 52.4 ms | 1.25 |  |
| DrawShapes DrawBeziers | 8.070 ms | 5.985 ms | 1.35 |  |
| Throughput Workers=8, Workload=DataGrid | 124.3 ms | 92.1 ms | 1.35 |  |
| Throughput Workers=2, Workload=DrawScene | 17.1 ms | 10.1 ms | 1.70 |  |
| Throughput Workers=4, Workload=WindowFrame | 64.8 ms | 34.9 ms | 1.86 |  |
| Throughput Workers=8, Workload=WindowFrame | 127.0 ms | 56.2 ms | 2.26 |  |
| Throughput Workers=16, Workload=DataGrid | 258.1 ms | 111.4 ms | 2.32 |  |
| Throughput Workers=16, Workload=WindowFrame | 258.8 ms | 99.8 ms | 2.59 |  |
| Processing Resize | 13.1 ms | 3.621 ms | 3.62 |  |
| Throughput Workers=4, Workload=DrawScene | 48.8 ms | 12.9 ms | 3.79 |  |

# All results



## Overview

| Suite | Case | SDM new | SDM GPU | SDM Full | SDM Full Readback | GDI+ | ProGPU | ProGPU Readback | SkiaSharp | SkiaSharp GPU | SkiaSharp GPU Readback | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 486 ms | 484 ms (1.00x) |  |  | 1.60 s (3.30x) | 2.43 s (5.00x) |  | 1.01 s (2.07x) |  |  | 2.49 s (5.12x) | 546 ms (1.13x) | 961 ms (1.98x) |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 10.0 ms |  |  |  | 9.9 ms (0.99x) | 59.1 ms (5.90x) |  | 25.8 ms (2.58x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 7.2 ms |  |  |  | 8.3 ms (1.15x) | 28.7 ms (3.96x) |  | 18.3 ms (2.53x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 8.2 ms |  |  |  | 9.0 ms (1.09x) | 31.4 ms (3.83x) |  | 20.6 ms (2.51x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.9 ms |  |  |  | 25.4 ms (1.97x) | 80.5 ms (6.24x) |  | 37.8 ms (2.93x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 7.8 ms |  |  |  | 22.2 ms (2.85x) | 32.4 ms (4.15x) |  | 20.1 ms (2.58x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.5 ms |  |  |  | 22.9 ms (2.41x) | 37.5 ms (3.95x) |  | 23.4 ms (2.46x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 69.9 ms |  |  |  | 144 ms (2.06x) | 455 ms (6.50x) |  | 184 ms (2.63x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 46.9 ms |  |  |  | 131 ms (2.80x) | 193 ms (4.11x) |  | 118 ms (2.51x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 55.7 ms |  |  |  | 136 ms (2.44x) | 227 ms (4.08x) |  | 142 ms (2.55x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 132 ms |  |  |  | 153 ms (1.16x) | 758 ms (5.75x) |  | 352 ms (2.67x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 89.3 ms |  |  |  | 134 ms (1.50x) | 365 ms (4.08x) |  | 223 ms (2.50x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 103 ms |  |  |  | 138 ms (1.35x) | 432 ms (4.22x) |  | 276 ms (2.69x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 16.5 ms |  |  |  | 16.5 ms (1.00x) | 97.7 ms (5.93x) |  | 42.4 ms (2.58x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.7 ms |  |  |  | 13.5 ms (1.26x) | 46.3 ms (4.34x) |  | 29.0 ms (2.71x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 13.6 ms |  |  |  | 14.3 ms (1.05x) | 52.8 ms (3.87x) |  | 33.5 ms (2.46x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms |  |  |  | 3.0 ms (1.11x) | 14.9 ms (5.48x) |  | 6.6 ms (2.42x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.6 ms |  |  |  | 2.5 ms (1.55x) | 6.2 ms (3.88x) |  | 3.7 ms (2.32x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms |  |  |  | 2.7 ms (1.40x) | 7.2 ms (3.80x) |  | 4.4 ms (2.34x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 12.0 ms |  |  |  | 20.3 ms (1.69x) | 66.6 ms (5.54x) |  | 28.8 ms (2.40x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 7.1 ms |  |  |  | 18.1 ms (2.56x) | 29.2 ms (4.12x) |  | 18.0 ms (2.54x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 8.5 ms |  |  |  | 18.7 ms (2.21x) | 32.7 ms (3.87x) |  | 20.4 ms (2.41x) |  |  |  |  |  |
| JpegDecode | - | 152 ms |  |  |  | 177 ms (1.16x) | 963 ms (6.32x) |  | 278 ms (1.83x) |  |  |  |  |  |
| FillPolygon | Case=all-states | 17.3 ms |  | 17.3 ms (1.00x) | 17.9 ms (1.04x) | 24.2 ms (1.40x) | failed | failed | 22.6 ms (1.31x) | 1.9 ms (0.11x) | 114 ms (6.58x) |  |  |  |
| FillPolygon | Case=mississippi | 225 us |  | 738 us (3.28x) | 219 us (0.97x) | 585 us (2.60x) | failed | 12.7 ms (56.38x) | 362 us (1.61x) | 844 us (3.75x) | 3.8 ms (17.10x) |  |  |  |
| FillPolygon | Case=utah | 227 us |  | 730 us (3.22x) | 229 us (1.01x) | 643 us (2.83x) | 2.0 ms (8.65x) | 10.7 ms (47.11x) | 262 us (1.15x) | 1.0 ms (4.55x) | 2.7 ms (11.92x) |  |  |  |
| DrawText | Case=Decorated | 371 us |  | 944 us (2.54x) | 1.8 ms (4.88x) | 1.9 ms (5.21x) | 1.3 ms (3.63x) | 6.7 ms (17.98x) | 688 us (1.85x) | 1.1 ms (2.94x) | 2.9 ms (7.79x) |  |  |  |
| DrawText | Case=Outlined | 12.2 ms |  | 24.5 ms (2.01x) | 12.4 ms (1.02x) | 37.4 ms (3.08x) | failed | failed | 17.7 ms (1.46x) | 16.8 ms (1.38x) | 19.1 ms (1.57x) |  |  |  |
| DrawText | Case=Plain | 334 us |  | 896 us (2.69x) | 2.0 ms (5.87x) | 1.7 ms (5.06x) | failed | 5.2 ms (15.47x) | 550 us (1.65x) | 1.1 ms (3.32x) | 1.6 ms (4.75x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 331 us |  | 817 us (2.47x) | 1.7 ms (5.18x) | 1.2 ms (3.66x) | 1.3 ms (3.99x) | 6.5 ms (19.65x) | 570 us (1.72x) | 1.1 ms (3.29x) | 2.5 ms (7.43x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 3.2 ms |  | 6.9 ms (2.13x) | 8.1 ms (2.49x) | 8.3 ms (2.54x) | 1.3 ms (0.41x) | 6.0 ms (1.84x) | 8.3 ms (2.56x) | 13.7 ms (4.21x) | 14.8 ms (4.55x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 598 us |  | 1.6 ms (2.60x) | 2.7 ms (4.51x) | 1.4 ms (2.42x) | 1.3 ms (2.16x) | 5.6 ms (9.37x) | 1.7 ms (2.89x) | 2.5 ms (4.11x) | 3.7 ms (6.17x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 6.4 ms |  | 3.3 ms (0.52x) | 2.9 ms (0.45x) | 16.8 ms (2.64x) | 4.6 ms (0.72x) | 9.3 ms (1.46x) | 15.8 ms (2.49x) | 1.4 ms (0.22x) | 2.4 ms (0.38x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 2.7 ms |  | 5.2 ms (1.91x) | 2.7 ms (1.00x) | 2.6 ms (0.95x) | 1.2 ms (0.43x) | 5.9 ms (2.16x) | 956 us (0.35x) | 1.1 ms (0.39x) | 2.3 ms (0.84x) |  |  |  |
| DrawShapes | Case=FillRectangle | 615 us |  | 2.8 ms (4.52x) | 2.4 ms (3.92x) | 7.1 ms (11.58x) | 3.0 ms (4.92x) | 7.9 ms (12.81x) | 910 us (1.48x) | 2.1 ms (3.35x) | 3.3 ms (5.41x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 203 us |  | 2.2 ms (10.87x) | 208 us (1.03x) | 813 us (4.01x) | 1.3 ms (6.26x) | 5.9 ms (28.99x) | 1.4 ms (7.11x) | 1.1 ms (5.20x) | 2.3 ms (11.42x) |  |  |  |
| MapRender | - | 11.7 ms |  | 15.9 ms (1.36x) | 25.1 ms (2.15x) | 28.5 ms (2.44x) | 19.1 ms (1.64x) | 38.4 ms (3.29x) | 37.6 ms (3.22x) | 11.0 ms (0.94x) | 24.9 ms (2.14x) |  |  |  |
| UiFrame | Case=AnimationTick | 2.6 ms | 2.6 ms (1.02x) | 3.4 ms (1.31x) | 6.2 ms (2.37x) | 9.8 ms (3.78x) | 18.3 ms (7.01x) | 31.2 ms (11.98x) | 3.8 ms (1.48x) | 1.9 ms (0.73x) | 7.5 ms (2.88x) |  |  |  |
| UiFrame | Case=DataGrid | 2.5 ms | 2.5 ms (1.01x) | 3.5 ms (1.38x) | 6.3 ms (2.54x) | 11.1 ms (4.43x) | 11.3 ms (4.51x) | 30.8 ms (12.32x) | 3.3 ms (1.32x) | 3.4 ms (1.34x) | 9.9 ms (3.97x) |  |  |  |
| UiFrame | Case=DirtyRegion | 175 us | 177 us (1.01x) | 761 us (4.34x) | 183 us (1.04x) | 455 us (2.60x) | 1.4 ms (8.18x) | 22.3 ms (127.17x) | 170 us (0.97x) | 308 us (1.76x) | 6.5 ms (37.05x) |  |  |  |
| UiFrame | Case=Effects | 4.4 ms | 4.5 ms (1.01x) | 13.4 ms (3.01x) | 11.0 ms (2.46x) | 55.5 ms (12.48x) | 105 ms (23.57x) | 122 ms (27.52x) | 8.1 ms (1.82x) | 2.3 ms (0.52x) | 8.1 ms (1.82x) |  |  |  |
| UiFrame | Case=OpacityLayers | 7.8 ms | 7.8 ms (0.99x) | 8.0 ms (1.02x) | 11.0 ms (1.40x) | 39.7 ms (5.07x) | 129 ms (16.46x) | 142 ms (18.17x) | 9.0 ms (1.15x) | 3.4 ms (0.43x) | 10.1 ms (1.29x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 2.7 ms | 2.6 ms (0.99x) | 3.2 ms (1.20x) | 6.1 ms (2.28x) | 9.7 ms (3.64x) | 3.7 ms (1.38x) | 27.7 ms (10.39x) | 3.3 ms (1.23x) | 2.5 ms (0.94x) | 7.5 ms (2.83x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 8.5 ms | 8.6 ms (1.01x) | 3.4 ms (0.41x) | 13.3 ms (1.57x) | 28.7 ms (3.38x) | 5.9 ms (0.70x) | 59.4 ms (6.99x) | 10.4 ms (1.22x) | 3.0 ms (0.35x) | 28.1 ms (3.31x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 4.3 ms | 4.3 ms (1.01x) | 5.0 ms (1.17x) | 7.6 ms (1.77x) | 14.5 ms (3.40x) | 4.6 ms (1.08x) | 35.3 ms (8.26x) | 6.1 ms (1.42x) | 2.0 ms (0.47x) | 12.0 ms (2.81x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 6.1 ms | 6.0 ms (0.99x) | 4.6 ms (0.76x) | 10.5 ms (1.72x) | 19.9 ms (3.28x) | 5.4 ms (0.90x) | 44.4 ms (7.30x) | 8.0 ms (1.31x) | 3.0 ms (0.49x) | 15.5 ms (2.55x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 10.3 ms | 10.3 ms (1.00x) | 6.1 ms (0.60x) | 16.5 ms (1.61x) | 33.9 ms (3.30x) | 7.5 ms (0.73x) | 60.8 ms (5.92x) | 12.0 ms (1.17x) | 2.6 ms (0.25x) | 25.5 ms (2.48x) |  |  |  |
| Processing | Case=Crop | 116 us | 118 us (1.01x) | 119 us (1.02x) | 112 us (0.96x) | 9.1 ms (77.94x) | 15.4 ms (131.89x) | 16.6 ms (142.35x) | 738 us (6.34x) | 1.1 ms (9.76x) | 3.1 ms (26.92x) | 4.3 ms (37.08x) | 708 us (6.08x) |  |
| Processing | Case=Resize | 2.3 ms | 2.3 ms (1.00x) | 13.1 ms (5.73x) | 13.1 ms (5.71x) | 16.4 ms (7.16x) | 2.4 ms (1.06x) | 3.6 ms (1.58x) | 3.3 ms (1.45x) | 1.1 ms (0.49x) | 1.4 ms (0.59x) | 55.1 ms (24.05x) | 8.2 ms (3.57x) |  |
| Processing | Case=Rotate | 9.1 ms | 9.1 ms (1.01x) | 10.2 ms (1.12x) | 17.5 ms (1.93x) | 42.9 ms (4.72x) | 19.2 ms (2.11x) | 55.4 ms (6.10x) | 23.5 ms (2.58x) | 1.2 ms (0.14x) | 19.3 ms (2.13x) | 1.62 s (178.84x) | 60.9 ms (6.71x) |  |
| Processing | Case=Skew | 6.4 ms | 6.5 ms (1.01x) | 8.8 ms (1.38x) | 15.4 ms (2.40x) | 38.9 ms (6.06x) | 16.2 ms (2.53x) | 45.4 ms (7.07x) | 22.0 ms (3.43x) | 1.2 ms (0.19x) | 14.6 ms (2.28x) | 732 ms (114.05x) | 53.4 ms (8.33x) |  |
| LargeImages | Case=Blur-1080p | 3.4 ms | 3.6 ms (1.04x) | 20.7 ms (6.00x) | 3.4 ms (0.99x) |  |  |  | 25.4 ms (7.37x) | 1.6 ms (0.47x) | 7.9 ms (2.28x) |  |  |  |
| LargeImages | Case=Blur-4K | 14.1 ms | 14.1 ms (1.00x) | 80.4 ms (5.70x) | 14.1 ms (1.00x) |  |  |  | 134 ms (9.50x) | 3.4 ms (0.24x) | 24.4 ms (1.73x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 5.6 ms | 5.6 ms (1.00x) | 7.4 ms (1.34x) | 9.8 ms (1.76x) | 17.5 ms (3.14x) | 5.9 ms (1.05x) | 27.4 ms (4.92x) | 38.1 ms (6.83x) | 2.0 ms (0.35x) | 7.4 ms (1.32x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 24.8 ms | 25.0 ms (1.01x) | 26.4 ms (1.06x) | 34.8 ms (1.40x) | 69.1 ms (2.78x) | 21.0 ms (0.85x) | 75.2 ms (3.03x) | 152 ms (6.12x) | 5.7 ms (0.23x) | 23.7 ms (0.96x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 7.0 ms | 7.0 ms (1.00x) | 9.4 ms (1.34x) | 11.5 ms (1.65x) | 96.1 ms (13.71x) | 5.8 ms (0.83x) | 30.6 ms (4.37x) | 39.4 ms (5.62x) | 1.8 ms (0.26x) | 7.3 ms (1.04x) |  |  |  |
| LargeImages | Case=Rotate-4K | 28.6 ms | 28.5 ms (1.00x) | 33.4 ms (1.17x) | 42.1 ms (1.48x) | 378 ms (13.23x) | 20.6 ms (0.72x) | 92.9 ms (3.25x) | 150 ms (5.27x) | 5.6 ms (0.20x) | 24.5 ms (0.86x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 6.9 ms | 6.9 ms (1.01x) | 19.5 ms (2.85x) | 24.2 ms (3.53x) |  |  |  | 23.7 ms (3.45x) | 1.6 ms (0.23x) | 7.1 ms (1.04x) |  |  |  |
| LargeImages | Case=Shadow-4K | 29.0 ms | 28.9 ms (1.00x) | 80.1 ms (2.77x) | 99.5 ms (3.44x) |  |  |  | 121 ms (4.18x) | 3.3 ms (0.11x) | 25.2 ms (0.87x) |  |  |  |
| Throughput | Workers=1, Workload=DataGrid | 2.7 ms | 2.8 ms (1.04x) | 3.7 ms (1.39x) | 6.5 ms (2.44x) | 11.4 ms (4.28x) | 22.1 ms (8.28x) | 30.0 ms (11.26x) | 3.5 ms (1.33x) | 3.4 ms (1.28x) | 11.1 ms (4.16x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 3.1 ms | 3.1 ms (0.99x) | 3.8 ms (1.23x) | 3.6 ms (1.16x) | 8.2 ms (2.65x) | 2.3 ms (0.74x) | 8.1 ms (2.62x) | 6.4 ms (2.07x) | 4.0 ms (1.29x) | 5.2 ms (1.66x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 4.5 ms | 4.6 ms (1.02x) | 13.2 ms (2.89x) | 11.1 ms (2.45x) | 59.0 ms (12.97x) | 104 ms (22.92x) | 120 ms (26.32x) | 8.3 ms (1.83x) | 3.1 ms (0.69x) | 9.3 ms (2.05x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 29.7 ms | 31.4 ms (1.06x) | 30.0 ms (1.01x) | 29.5 ms (0.99x) | 72.1 ms (2.43x) | 159 ms (5.36x) | 161 ms (5.41x) | 63.7 ms (2.15x) |  |  |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 7.9 ms | 7.9 ms (1.00x) | 7.8 ms (0.99x) | 11.6 ms (1.46x) | 39.8 ms (5.01x) | 130 ms (16.43x) | 142 ms (17.89x) | 9.7 ms (1.23x) | 3.3 ms (0.42x) | 10.3 ms (1.29x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 2.9 ms | 2.9 ms (1.02x) | 4.4 ms (1.55x) | 6.2 ms (2.19x) | 9.9 ms (3.49x) | 3.8 ms (1.32x) | 27.3 ms (9.59x) | 3.5 ms (1.22x) | 2.6 ms (0.91x) | 8.0 ms (2.81x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 8.8 ms | 8.9 ms (1.01x) | 4.7 ms (0.53x) | 13.4 ms (1.52x) | 29.4 ms (3.33x) | 6.1 ms (0.69x) | 69.4 ms (7.88x) | 11.8 ms (1.34x) | 3.1 ms (0.35x) | 26.6 ms (3.02x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 10.4 ms | 10.4 ms (1.00x) | 6.4 ms (0.61x) | 16.6 ms (1.60x) | 34.2 ms (3.29x) | 7.6 ms (0.73x) | 61.4 ms (5.91x) | 13.6 ms (1.31x) | 2.7 ms (0.26x) | 27.0 ms (2.60x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 29.2 ms | 29.0 ms (0.99x) | 245 ms (8.42x) | 258 ms (8.85x) | 239 ms (8.19x) | 77.2 ms (2.65x) | 111 ms (3.82x) | 209 ms (7.17x) | 273 ms (9.37x) | 302 ms (10.36x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 40.3 ms | 39.7 ms (0.99x) | 264 ms (6.55x) | 336 ms (8.33x) | 258 ms (6.40x) | 454 ms (11.28x) | 434 ms (10.77x) | 77.2 ms (1.92x) | 84.1 ms (2.09x) | 111 ms (2.76x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 60.8 ms | 60.2 ms (0.99x) | 487 ms (8.01x) | 446 ms (7.33x) | 563 ms (9.27x) | 1.90 s (31.20x) | 2.02 s (33.27x) | 46.3 ms (0.76x) | 44.7 ms (0.74x) | 96.8 ms (1.59x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 32.4 ms | 32.0 ms (0.99x) | 247 ms (7.62x) | 259 ms (7.99x) | 190 ms (5.88x) | 42.9 ms (1.33x) | 99.8 ms (3.08x) | 58.5 ms (1.81x) | 77.4 ms (2.39x) | 104 ms (3.22x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 111 ms | 112 ms (1.01x) | 261 ms (2.36x) | 260 ms (2.35x) | 507 ms (4.58x) | 83.2 ms (0.75x) | 303 ms (2.74x) | 107 ms (0.97x) | 95.5 ms (0.86x) | 246 ms (2.22x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 129 ms | 127 ms (0.99x) | 259 ms (2.01x) | 362 ms (2.82x) | 594 ms (4.62x) | 105 ms (0.82x) | 311 ms (2.42x) | 116 ms (0.90x) | 109 ms (0.85x) | 266 ms (2.07x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 3.9 ms | 3.9 ms (1.01x) | 17.1 ms (4.40x) | 33.5 ms (8.64x) | 28.6 ms (7.37x) | 20.0 ms (5.15x) | 42.5 ms (10.97x) | 6.5 ms (1.68x) | 13.9 ms (3.58x) | 26.3 ms (6.77x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 3.2 ms | 3.2 ms (1.00x) | 17.3 ms (5.33x) | 17.1 ms (5.27x) | 18.4 ms (5.66x) | 4.1 ms (1.28x) | 10.1 ms (3.10x) | 6.5 ms (1.99x) | 4.6 ms (1.41x) | 6.3 ms (1.92x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 6.9 ms | 7.0 ms (1.02x) | 41.8 ms (6.08x) | 37.1 ms (5.40x) | 63.6 ms (9.27x) | 123 ms (17.91x) | 147 ms (21.41x) | 9.4 ms (1.37x) | 4.3 ms (0.62x) | 12.5 ms (1.82x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 30.9 ms | 31.1 ms (1.00x) | 30.9 ms (1.00x) | 30.7 ms (0.99x) | 113 ms (3.66x) | 181 ms (5.85x) | 174 ms (5.62x) | 66.1 ms (2.14x) |  |  |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 9.8 ms | 9.8 ms (1.00x) | 29.8 ms (3.03x) | 34.0 ms (3.45x) | 72.8 ms (7.39x) | 165 ms (16.80x) | 200 ms (20.34x) | 10.8 ms (1.09x) | 5.0 ms (0.51x) | 12.9 ms (1.31x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 3.9 ms | 3.9 ms (1.00x) | 17.0 ms (4.31x) | 34.4 ms (8.74x) | 22.8 ms (5.78x) | 5.9 ms (1.50x) | 30.5 ms (7.73x) | 4.5 ms (1.14x) | 3.7 ms (0.93x) | 11.7 ms (2.98x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 13.4 ms | 13.3 ms (0.99x) | 17.1 ms (1.28x) | 34.5 ms (2.58x) | 62.2 ms (4.63x) | 11.4 ms (0.85x) | 78.7 ms (5.87x) | 13.1 ms (0.98x) | 4.4 ms (0.32x) | 31.4 ms (2.34x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 15.5 ms | 15.6 ms (1.00x) | 21.4 ms (1.38x) | 38.1 ms (2.46x) | 72.7 ms (4.69x) | 14.2 ms (0.91x) | 82.1 ms (5.29x) | 15.4 ms (0.99x) | 4.3 ms (0.28x) | 32.9 ms (2.12x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 6.6 ms | 6.7 ms (1.01x) | 48.7 ms (7.36x) | 65.3 ms (9.87x) | 59.2 ms (8.94x) | 23.8 ms (3.59x) | 52.4 ms (7.92x) | 49.1 ms (7.43x) | 60.6 ms (9.16x) | 70.8 ms (10.71x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 3.4 ms | 3.3 ms (0.99x) | 49.2 ms (14.68x) | 48.8 ms (14.55x) | 38.4 ms (11.45x) | 8.6 ms (2.55x) | 12.9 ms (3.83x) | 6.9 ms (2.05x) | 4.4 ms (1.31x) | 7.7 ms (2.31x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 11.0 ms | 11.0 ms (1.00x) | 65.8 ms (5.97x) | 65.0 ms (5.90x) | 84.9 ms (7.70x) | 159 ms (14.39x) | 205 ms (18.63x) | 19.2 ms (1.74x) | 23.9 ms (2.17x) | 35.3 ms (3.20x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 32.8 ms | 32.6 ms (0.99x) | 32.7 ms (1.00x) | 33.4 ms (1.02x) | 196 ms (5.96x) | 228 ms (6.93x) | 226 ms (6.89x) | 69.3 ms (2.11x) |  |  |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 14.4 ms | 14.4 ms (1.00x) | 76.4 ms (5.30x) | 64.0 ms (4.44x) | 142 ms (9.83x) | 469 ms (32.53x) | 512 ms (35.52x) | 13.7 ms (0.95x) | 10.8 ms (0.75x) | 24.1 ms (1.67x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 7.4 ms | 7.4 ms (1.01x) | 49.7 ms (6.75x) | 64.8 ms (8.80x) | 46.5 ms (6.32x) | 11.5 ms (1.56x) | 34.9 ms (4.74x) | 13.4 ms (1.83x) | 20.1 ms (2.73x) | 32.5 ms (4.42x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 26.4 ms | 26.3 ms (0.99x) | 50.6 ms (1.91x) | 104 ms (3.92x) | 125 ms (4.73x) | 22.0 ms (0.83x) | 107 ms (4.06x) | 25.8 ms (0.97x) | 27.3 ms (1.03x) | 64.7 ms (2.45x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 30.1 ms | 30.2 ms (1.00x) | 51.9 ms (1.73x) | 70.4 ms (2.34x) | 147 ms (4.88x) | 28.5 ms (0.95x) | 106 ms (3.51x) | 26.1 ms (0.87x) | 28.0 ms (0.93x) | 65.1 ms (2.16x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 14.4 ms | 14.1 ms (0.98x) | 115 ms (8.00x) | 124 ms (8.65x) | 115 ms (8.00x) | 45.2 ms (3.14x) | 92.1 ms (6.41x) | 103 ms (7.16x) | 139 ms (9.68x) | 152 ms (10.59x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 19.7 ms | 19.8 ms (1.01x) | 133 ms (6.77x) | 133 ms (6.74x) | 140 ms (7.12x) | 265 ms (13.49x) | 288 ms (14.63x) | 37.3 ms (1.90x) | 45.7 ms (2.32x) | 60.6 ms (3.08x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 30.3 ms | 29.1 ms (0.96x) | 213 ms (7.04x) | 236 ms (7.80x) | 280 ms (9.25x) | 935 ms (30.88x) | 1.07 s (35.35x) | 23.6 ms (0.78x) | 22.7 ms (0.75x) | 42.2 ms (1.39x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 15.2 ms | 15.2 ms (1.00x) | 120 ms (7.90x) | 127 ms (8.38x) | 94.3 ms (6.22x) | 22.3 ms (1.47x) | 56.2 ms (3.71x) | 28.1 ms (1.86x) | 42.3 ms (2.79x) | 58.2 ms (3.84x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 53.8 ms | 53.5 ms (0.99x) | 119 ms (2.21x) | 134 ms (2.49x) | 258 ms (4.79x) | 42.9 ms (0.80x) | 170 ms (3.15x) | 48.1 ms (0.89x) | 52.1 ms (0.97x) | 120 ms (2.23x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 61.5 ms | 61.2 ms (1.00x) | 127 ms (2.06x) | 135 ms (2.20x) | 298 ms (4.85x) | 53.4 ms (0.87x) | 184 ms (3.00x) | 50.3 ms (0.82x) | 57.3 ms (0.93x) | 130 ms (2.12x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 486 ms | 381 us | 121.8 MB | 1.00 |  |
| - | SDM GPU | 484 ms | 707 us | 121.8 MB | 1.00 | CPU |
| - | GDI+ | 1.60 s | 382 us | 0 B | 3.30 |  |
| - | ProGPU | 2.43 s | 10.0 ms | 755.3 MB | 5.00 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 1.01 s | 532 us | 19.9 KB | 2.07 |  |
| - | SkiaSharp TargetSize | 522 ms | 586 us | 23.8 KB | 1.07 |  |
| - | Magick | 2.49 s | 1.5 ms | 112.0 KB | 5.12 |  |
| - | Magick SizeHint | 567 ms | 406 us | 122.4 KB | 1.17 |  |
| - | NetVips | 546 ms | 569 us | 66.3 KB | 1.13 |  |
| - | NetVips FullDecode | 686 ms | 1.4 ms | 85.3 KB | 1.41 |  |
| - | MagicScaler | 961 ms | 4.5 ms | 28.9 KB | 1.98 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 10.0 ms | 48.3 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | GDI+ | 9.9 ms | 50.9 us | 0 B | 0.99 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 59.1 ms | 202 us | 0 B | 5.90 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 25.8 ms | 56.5 us | 0 B | 2.58 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 7.2 ms | 19.9 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | GDI+ | 8.3 ms | 24.0 us | 0 B | 1.15 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 28.7 ms | 143 us | 0 B | 3.96 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 18.3 ms | 64.0 us | 0 B | 2.53 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 8.2 ms | 2.6 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | GDI+ | 9.0 ms | 4.1 us | 508 B | 1.09 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 31.4 ms | 23.9 us | 2.6 KB | 3.83 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 20.6 ms | 49.1 us | 0 B | 2.51 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.9 ms | 3.7 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | GDI+ | 25.4 ms | 52.5 us | 0 B | 1.97 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 80.5 ms | 67.5 us | 0 B | 6.24 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 37.8 ms | 79.9 us | 0 B | 2.93 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 7.8 ms | 15.1 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | GDI+ | 22.2 ms | 65.9 us | 1.2 KB | 2.85 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 32.4 ms | 17.2 us | 2.6 KB | 4.15 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 20.1 ms | 21.7 us | 0 B | 2.58 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 9.5 ms | 107 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | GDI+ | 22.9 ms | 61.1 us | 0 B | 2.41 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 37.5 ms | 3.6 us | 2.6 KB | 3.95 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.4 ms | 29.2 us | 0 B | 2.46 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 69.9 ms | 334 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | GDI+ | 144 ms | 398 us | 0 B | 2.06 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 455 ms | 3.6 ms | 0 B | 6.50 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 184 ms | 895 us | 0 B | 2.63 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 46.9 ms | 196 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | GDI+ | 131 ms | 114 us | 0 B | 2.80 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 193 ms | 723 us | 0 B | 4.11 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 118 ms | 206 us | 0 B | 2.51 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 55.7 ms | 117 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | GDI+ | 136 ms | 253 us | 0 B | 2.44 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 227 ms | 366 us | 0 B | 4.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 142 ms | 168 us | 0 B | 2.55 |  |
| Image=large.jpg, Quality=100 | SDM new | 132 ms | 573 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | GDI+ | 153 ms | 518 us | 0 B | 1.16 |  |
| Image=large.jpg, Quality=100 | ProGPU | 758 ms | 406 us | 0 B | 5.75 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=100 | SkiaSharp | 352 ms | 295 us | 0 B | 2.67 |  |
| Image=large.jpg, Quality=75 | SDM new | 89.3 ms | 685 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | GDI+ | 134 ms | 1.1 ms | 0 B | 1.50 |  |
| Image=large.jpg, Quality=75 | ProGPU | 365 ms | 634 us | 0 B | 4.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=75 | SkiaSharp | 223 ms | 142 us | 0 B | 2.50 |  |
| Image=large.jpg, Quality=90 | SDM new | 103 ms | 123 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | GDI+ | 138 ms | 421 us | 0 B | 1.35 |  |
| Image=large.jpg, Quality=90 | ProGPU | 432 ms | 664 us | 0 B | 4.22 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=large.jpg, Quality=90 | SkiaSharp | 276 ms | 683 us | 0 B | 2.69 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 16.5 ms | 137 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | GDI+ | 16.5 ms | 57.4 us | 990 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 97.7 ms | 181 us | 0 B | 5.93 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 42.4 ms | 69.7 us | 0 B | 2.58 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.7 ms | 10.8 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | GDI+ | 13.5 ms | 10.3 us | 868 B | 1.26 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 46.3 ms | 4.7 us | 2.6 KB | 4.34 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 29.0 ms | 29.9 us | 0 B | 2.71 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 13.6 ms | 143 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | GDI+ | 14.3 ms | 22.0 us | 923 B | 1.05 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 52.8 ms | 43.4 us | 2.5 KB | 3.87 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 33.5 ms | 68.7 us | 0 B | 2.46 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.7 ms | 7.4 us | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | GDI+ | 3.0 ms | 9.6 us | 472 B | 1.11 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 14.9 ms | 48.6 us | 1.9 KB | 5.48 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.6 ms | 98.3 us | 482 B | 2.42 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.6 ms | 13.8 us | 913.9 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | GDI+ | 2.5 ms | 1.8 us | 434 B | 1.55 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 6.2 ms | 63.1 us | 1.6 KB | 3.88 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.7 ms | 13.4 us | 433 B | 2.32 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.9 ms | 8.8 us | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | GDI+ | 2.7 ms | 11.3 us | 434 B | 1.40 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 7.2 ms | 4.0 us | 1.6 KB | 3.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.4 ms | 1.6 us | 433 B | 2.34 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 12.0 ms | 28.7 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | GDI+ | 20.3 ms | 43.8 us | 0 B | 1.69 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 66.6 ms | 77.8 us | 0 B | 5.54 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 28.8 ms | 133 us | 0 B | 2.40 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 7.1 ms | 33.5 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | GDI+ | 18.1 ms | 11.2 us | 0 B | 2.56 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 29.2 ms | 17.4 us | 2.6 KB | 4.12 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 18.0 ms | 49.3 us | 0 B | 2.54 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 8.5 ms | 72.3 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | GDI+ | 18.7 ms | 71.7 us | 0 B | 2.21 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 32.7 ms | 28.1 us | 2.6 KB | 3.87 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 20.4 ms | 59.5 us | 0 B | 2.41 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 152 ms | 594 us | 10.4 MB | 1.00 |  |
| - | GDI+ | 177 ms | 572 us | 0 B | 1.16 |  |
| - | ProGPU | 963 ms | 1.5 ms | 472.8 MB | 6.32 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 278 ms | 438 us | 0 B | 1.83 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 17.3 ms | 45.0 us | 0 B | 1.00 |  |
| Case=all-states | SDM Full | 17.3 ms | 57.3 us | 0 B | 1.00 | CPU |
| Case=all-states | SDM Full Readback | 17.9 ms | 251 us | 0 B | 1.04 | CPU |
| Case=all-states | GDI+ | 24.2 ms | 63.9 us | 0 B | 1.40 |  |
| Case=all-states | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=all-states | ProGPU Readback | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=all-states | SkiaSharp | 22.6 ms | 141 us | 0 B | 1.31 |  |
| Case=all-states | SkiaSharp GPU | 1.9 ms | 31.3 us | 0 B | 0.11 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=all-states | SkiaSharp GPU Readback | 114 ms | 1.8 ms | 0 B | 6.58 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=mississippi | SDM new | 225 us | 2.0 us | 0 B | 1.00 |  |
| Case=mississippi | SDM Full | 738 us | 8.8 us | 1.5 KB | 3.28 | GPU calls per operation: 2 |
| Case=mississippi | SDM Full Readback | 219 us | 214 ns | 182 B | 0.97 | CPU |
| Case=mississippi | GDI+ | 585 us | 487 ns | 0 B | 2.60 |  |
| Case=mississippi | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=mississippi | ProGPU Readback | 12.7 ms | 12.4 us | 7.6 MB | 56.38 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=mississippi | SkiaSharp | 362 us | 2.2 us | 0 B | 1.61 |  |
| Case=mississippi | SkiaSharp GPU | 844 us | 42.6 us | 0 B | 3.75 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=mississippi | SkiaSharp GPU Readback | 3.8 ms | 48.2 us | 0 B | 17.10 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=utah | SDM new | 227 us | 162 ns | 0 B | 1.00 |  |
| Case=utah | SDM Full | 730 us | 4.0 us | 1.5 KB | 3.22 | GPU calls per operation: 2 |
| Case=utah | SDM Full Readback | 229 us | 458 ns | 183 B | 1.01 | CPU |
| Case=utah | GDI+ | 643 us | 304 ns | 0 B | 2.83 |  |
| Case=utah | ProGPU | 2.0 ms | 2.3 us | 3.2 KB | 8.65 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=utah | ProGPU Readback | 10.7 ms | 48.4 us | 7.6 MB | 47.11 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=utah | SkiaSharp | 262 us | 201 ns | 0 B | 1.15 |  |
| Case=utah | SkiaSharp GPU | 1.0 ms | 8.9 us | 0 B | 4.55 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=utah | SkiaSharp GPU Readback | 2.7 ms | 3.1 us | 0 B | 11.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 371 us | 883 ns | 0 B | 1.00 |  |
| Case=Decorated | SDM Full | 944 us | 21.0 us | 6.7 KB | 2.54 | GPU calls per operation: 2 |
| Case=Decorated | SDM Full Readback | 1.8 ms | 5.0 us | 8.2 KB | 4.88 | GPU calls per operation: 1 |
| Case=Decorated | GDI+ | 1.9 ms | 7.5 us | 0 B | 5.21 |  |
| Case=Decorated | ProGPU | 1.3 ms | 150 us | 215.6 KB | 3.63 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Decorated | ProGPU Readback | 6.7 ms | 79.4 us | 3.9 MB | 17.98 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Decorated | SkiaSharp | 688 us | 2.0 us | 4.1 KB | 1.85 |  |
| Case=Decorated | SkiaSharp GPU | 1.1 ms | 5.2 us | 4.1 KB | 2.94 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Decorated | SkiaSharp GPU Readback | 2.9 ms | 15.4 us | 4.1 KB | 7.79 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Outlined | SDM new | 12.2 ms | 13.3 us | 2.2 MB | 1.00 |  |
| Case=Outlined | SDM Full | 24.5 ms | 68.9 us | 2.2 MB | 2.01 | GPU calls per operation: 2 |
| Case=Outlined | SDM Full Readback | 12.4 ms | 181 us | 2.2 MB | 1.02 | CPU |
| Case=Outlined | GDI+ | 37.4 ms | 75.0 us | 0 B | 3.08 |  |
| Case=Outlined | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Outlined | ProGPU Readback | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Outlined | SkiaSharp | 17.7 ms | 30.9 us | 2.7 KB | 1.46 |  |
| Case=Outlined | SkiaSharp GPU | 16.8 ms | 112 us | 2.6 KB | 1.38 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Outlined | SkiaSharp GPU Readback | 19.1 ms | 23.6 us | 2.6 KB | 1.57 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Plain | SDM new | 334 us | 187 ns | 0 B | 1.00 |  |
| Case=Plain | SDM Full | 896 us | 11.7 us | 6.6 KB | 2.69 | GPU calls per operation: 2 |
| Case=Plain | SDM Full Readback | 2.0 ms | 22.4 us | 8.1 KB | 5.87 | GPU calls per operation: 1 |
| Case=Plain | GDI+ | 1.7 ms | 1.0 us | 0 B | 5.06 |  |
| Case=Plain | ProGPU | failed |  |  |  | failed: no result; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Plain | ProGPU Readback | 5.2 ms | 10.2 us | 3.7 MB | 15.47 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Plain | SkiaSharp | 550 us | 535 ns | 4.1 KB | 1.65 |  |
| Case=Plain | SkiaSharp GPU | 1.1 ms | 2.3 us | 4.1 KB | 3.32 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Plain | SkiaSharp GPU Readback | 1.6 ms | 18.9 us | 4.1 KB | 4.75 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=RepeatedGlyphs | SDM new | 331 us | 258 ns | 0 B | 1.00 |  |
| Case=RepeatedGlyphs | SDM Full | 817 us | 3.5 us | 7.7 KB | 2.47 | GPU calls per operation: 2 |
| Case=RepeatedGlyphs | SDM Full Readback | 1.7 ms | 28.1 us | 9.1 KB | 5.18 | GPU calls per operation: 1 |
| Case=RepeatedGlyphs | GDI+ | 1.2 ms | 502 ns | 0 B | 3.66 |  |
| Case=RepeatedGlyphs | ProGPU | 1.3 ms | 20.3 us | 18.0 KB | 3.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=RepeatedGlyphs | ProGPU Readback | 6.5 ms | 5.4 us | 3.7 MB | 19.65 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=RepeatedGlyphs | SkiaSharp | 570 us | 1.2 us | 4.1 KB | 1.72 |  |
| Case=RepeatedGlyphs | SkiaSharp GPU | 1.1 ms | 12.0 us | 4.1 KB | 3.29 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=RepeatedGlyphs | SkiaSharp GPU Readback | 2.5 ms | 20.1 us | 4.1 KB | 7.43 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 3.2 ms | 2.9 us | 0 B | 1.00 |  |
| Case=DrawBeziers | SDM Full | 6.9 ms | 18.5 us | 1.9 KB | 2.13 | GPU calls per operation: 2 |
| Case=DrawBeziers | SDM Full Readback | 8.1 ms | 21.7 us | 3.6 KB | 2.49 | GPU calls per operation: 1 |
| Case=DrawBeziers | GDI+ | 8.3 ms | 17.8 us | 0 B | 2.54 |  |
| Case=DrawBeziers | ProGPU | 1.3 ms | 56.9 us | 134.4 KB | 0.41 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawBeziers | ProGPU Readback | 6.0 ms | 13.3 us | 3.8 MB | 1.84 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawBeziers | SkiaSharp | 8.3 ms | 30.0 us | 16.4 KB | 2.56 |  |
| Case=DrawBeziers | SkiaSharp GPU | 13.7 ms | 809 us | 16.4 KB | 4.21 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawBeziers | SkiaSharp GPU Readback | 14.8 ms | 354 us | 16.8 KB | 4.55 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawPolygon | SDM new | 598 us | 459 ns | 0 B | 1.00 |  |
| Case=DrawPolygon | SDM Full | 1.6 ms | 17.2 us | 1.6 KB | 2.60 | GPU calls per operation: 2 |
| Case=DrawPolygon | SDM Full Readback | 2.7 ms | 23.4 us | 3.2 KB | 4.51 | GPU calls per operation: 1 |
| Case=DrawPolygon | GDI+ | 1.4 ms | 2.2 us | 0 B | 2.42 |  |
| Case=DrawPolygon | ProGPU | 1.3 ms | 9.6 us | 48.7 KB | 2.16 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawPolygon | ProGPU Readback | 5.6 ms | 16.3 us | 3.7 MB | 9.37 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DrawPolygon | SkiaSharp | 1.7 ms | 3.4 us | 7.1 KB | 2.89 |  |
| Case=DrawPolygon | SkiaSharp GPU | 2.5 ms | 34.6 us | 7.1 KB | 4.11 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DrawPolygon | SkiaSharp GPU Readback | 3.7 ms | 22.4 us | 7.1 KB | 6.17 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=EllipseStressTest | SDM new | 6.4 ms | 16.3 us | 0 B | 1.00 |  |
| Case=EllipseStressTest | SDM Full | 3.3 ms | 49.2 us | 5.2 KB | 0.52 | GPU calls per operation: 2 |
| Case=EllipseStressTest | SDM Full Readback | 2.9 ms | 11.8 us | 6.8 KB | 0.45 | GPU calls per operation: 1 |
| Case=EllipseStressTest | GDI+ | 16.8 ms | 55.4 us | 0 B | 2.64 |  |
| Case=EllipseStressTest | ProGPU | 4.6 ms | 13.4 us | 305.5 KB | 0.72 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=EllipseStressTest | ProGPU Readback | 9.3 ms | 299 us | 4.0 MB | 1.46 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=EllipseStressTest | SkiaSharp | 15.8 ms | 27.2 us | 0 B | 2.49 |  |
| Case=EllipseStressTest | SkiaSharp GPU | 1.4 ms | 20.6 us | 0 B | 0.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=EllipseStressTest | SkiaSharp GPU Readback | 2.4 ms | 10.4 us | 0 B | 0.38 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillPathGradientBrush | SDM new | 2.7 ms | 8.9 us | 6.5 KB | 1.00 |  |
| Case=FillPathGradientBrush | SDM Full | 5.2 ms | 15.3 us | 8.1 KB | 1.91 | GPU calls per operation: 2 |
| Case=FillPathGradientBrush | SDM Full Readback | 2.7 ms | 12.2 us | 6.6 KB | 1.00 | CPU |
| Case=FillPathGradientBrush | GDI+ | 2.6 ms | 2.0 us | 438 B | 0.95 |  |
| Case=FillPathGradientBrush | ProGPU | 1.2 ms | 3.5 us | 5.3 KB | 0.43 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillPathGradientBrush | ProGPU Readback | 5.9 ms | 14.8 us | 3.7 MB | 2.16 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillPathGradientBrush | SkiaSharp | 956 us | 2.2 us | 857 B | 0.35 |  |
| Case=FillPathGradientBrush | SkiaSharp GPU | 1.1 ms | 42.0 us | 859 B | 0.39 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillPathGradientBrush | SkiaSharp GPU Readback | 2.3 ms | 25.8 us | 894 B | 0.84 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillRectangle | SDM new | 615 us | 4.0 us | 0 B | 1.00 |  |
| Case=FillRectangle | SDM Full | 2.8 ms | 34.3 us | 5.5 KB | 4.52 | GPU calls per operation: 2 |
| Case=FillRectangle | SDM Full Readback | 2.4 ms | 14.7 us | 6.9 KB | 3.92 | GPU calls per operation: 1 |
| Case=FillRectangle | GDI+ | 7.1 ms | 2.7 us | 0 B | 11.58 |  |
| Case=FillRectangle | ProGPU | 3.0 ms | 101 us | 607.0 KB | 4.92 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillRectangle | ProGPU Readback | 7.9 ms | 16.5 us | 4.3 MB | 12.81 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillRectangle | SkiaSharp | 910 us | 2.3 us | 0 B | 1.48 |  |
| Case=FillRectangle | SkiaSharp GPU | 2.1 ms | 6.4 us | 0 B | 3.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillRectangle | SkiaSharp GPU Readback | 3.3 ms | 76.3 us | 0 B | 5.41 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillWithPattern | SDM new | 203 us | 147 ns | 413 B | 1.00 |  |
| Case=FillWithPattern | SDM Full | 2.2 ms | 68.0 us | 2.0 KB | 10.87 | GPU calls per operation: 2 |
| Case=FillWithPattern | SDM Full Readback | 208 us | 815 ns | 590 B | 1.03 | CPU |
| Case=FillWithPattern | GDI+ | 813 us | 2.5 us | 45 B | 4.01 |  |
| Case=FillWithPattern | ProGPU | 1.3 ms | 4.4 us | 3.1 KB | 6.26 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillWithPattern | ProGPU Readback | 5.9 ms | 14.8 us | 3.7 MB | 28.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=FillWithPattern | SkiaSharp | 1.4 ms | 1.5 us | 225 B | 7.11 |  |
| Case=FillWithPattern | SkiaSharp GPU | 1.1 ms | 4.7 us | 220 B | 5.20 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=FillWithPattern | SkiaSharp GPU Readback | 2.3 ms | 59.8 us | 251 B | 11.42 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 11.7 ms | 83.1 us | 0 B | 1.00 |  |
| - | SDM Full | 15.9 ms | 33.8 us | 9.8 KB | 1.36 | GPU calls per operation: 3 |
| - | SDM Full Readback | 25.1 ms | 53.8 us | 13.5 KB | 2.15 | GPU calls per operation: 2 |
| - | GDI+ | 28.5 ms | 84.3 us | 0 B | 2.44 |  |
| - | ProGPU | 19.1 ms | 98.2 us | 3.3 MB | 1.64 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | ProGPU Readback | 38.4 ms | 146 us | 26.2 MB | 3.29 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| - | SkiaSharp | 37.6 ms | 252 us | 0 B | 3.22 |  |
| - | SkiaSharp GPU | 11.0 ms | 11.6 us | 0 B | 0.94 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| - | SkiaSharp GPU Readback | 24.9 ms | 34.9 us | 0 B | 2.14 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 2.6 ms | 20.4 us | 120.4 KB | 1.00 | worst frame 3.34 ms, p99 3.28 ms, over 289 frames |
| Case=AnimationTick | SDM GPU | 2.6 ms | 17.0 us | 120.4 KB | 1.02 | worst frame 3.49 ms, p99 3.42 ms, over 289 frames; CPU |
| Case=AnimationTick | SDM Full | 3.4 ms | 13.5 us | 87.9 KB | 1.31 | worst frame 6.11 ms, p99 6.05 ms, over 187 frames; GPU calls per operation: 2 |
| Case=AnimationTick | SDM Full Readback | 6.2 ms | 61.0 us | 90.7 KB | 2.37 | worst frame 13.16 ms, p99 13.14 ms, over 216 frames; GPU calls per operation: 1 |
| Case=AnimationTick | GDI+ | 9.8 ms | 78.4 us | 8.8 KB | 3.78 | worst frame 12.65 ms, p99 12.30 ms, over 122 frames |
| Case=AnimationTick | ProGPU | 18.3 ms | 2.2 ms | 254.1 KB | 7.01 | worst frame 27.50 ms, p99 27.50 ms, over 9 frames; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=AnimationTick | ProGPU Readback | 31.2 ms | 1.5 ms | 16.1 MB | 11.98 | worst frame 44.73 ms, p99 44.73 ms, over 35 frames; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=AnimationTick | SkiaSharp | 3.8 ms | 61.5 us | 17.1 KB | 1.48 | worst frame 4.68 ms, p99 4.50 ms, over 309 frames |
| Case=AnimationTick | SkiaSharp GPU | 1.9 ms | 35.2 us | 17.1 KB | 0.73 | worst frame 2.94 ms, p99 2.62 ms, over 769 frames; device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=AnimationTick | SkiaSharp GPU Readback | 7.5 ms | 94.3 us | 17.3 KB | 2.88 | worst frame 12.24 ms, p99 12.22 ms, over 156 frames; device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DataGrid | SDM new | 2.5 ms | 6.4 us | 319.2 KB | 1.00 |  |
| Case=DataGrid | SDM GPU | 2.5 ms | 28.1 us | 319.2 KB | 1.01 | CPU |
| Case=DataGrid | SDM Full | 3.5 ms | 89.6 us | 337.6 KB | 1.38 | GPU calls per operation: 2 |
| Case=DataGrid | SDM Full Readback | 6.3 ms | 9.8 us | 340.2 KB | 2.54 | GPU calls per operation: 1 |
| Case=DataGrid | GDI+ | 11.1 ms | 18.2 us | 52.2 KB | 4.43 |  |
| Case=DataGrid | ProGPU | 11.3 ms | 623 us | 3.5 MB | 4.51 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DataGrid | ProGPU Readback | 30.8 ms | 337 us | 19.3 MB | 12.32 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DataGrid | SkiaSharp | 3.3 ms | 4.4 us | 81.3 KB | 1.32 |  |
| Case=DataGrid | SkiaSharp GPU | 3.4 ms | 14.9 us | 81.3 KB | 1.34 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DataGrid | SkiaSharp GPU Readback | 9.9 ms | 517 us | 81.6 KB | 3.97 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DirtyRegion | SDM new | 175 us | 520 ns | 21.9 KB | 1.00 |  |
| Case=DirtyRegion | SDM GPU | 177 us | 187 ns | 21.9 KB | 1.01 | CPU |
| Case=DirtyRegion | SDM Full | 761 us | 5.7 us | 23.7 KB | 4.34 | GPU calls per operation: 2 |
| Case=DirtyRegion | SDM Full Readback | 183 us | 45 ns | 22.1 KB | 1.04 | CPU |
| Case=DirtyRegion | GDI+ | 455 us | 1.7 us | 1.5 KB | 2.60 |  |
| Case=DirtyRegion | ProGPU | 1.4 ms | 6.4 us | 56.8 KB | 8.18 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DirtyRegion | ProGPU Readback | 22.3 ms | 43.0 us | 15.9 MB | 127.17 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=DirtyRegion | SkiaSharp | 170 us | 548 ns | 2.8 KB | 0.97 |  |
| Case=DirtyRegion | SkiaSharp GPU | 308 us | 2.6 us | 2.8 KB | 1.76 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=DirtyRegion | SkiaSharp GPU Readback | 6.5 ms | 188 us | 3.0 KB | 37.05 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Effects | SDM new | 4.4 ms | 3.6 us | 138.5 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM GPU | 4.5 ms | 6.7 us | 138.4 KB | 1.01 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; CPU |
| Case=Effects | SDM Full | 13.4 ms | 109 us | 4.0 MB | 3.01 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; GPU calls per operation: 5 |
| Case=Effects | SDM Full Readback | 11.0 ms | 35.2 us | 4.0 MB | 2.46 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; GPU calls per operation: 4 |
| Case=Effects | GDI+ | 55.5 ms | 864 us | 11.5 KB | 12.48 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | ProGPU | 105 ms | 735 us | 15.3 MB | 23.57 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Effects | ProGPU Readback | 122 ms | 177 us | 31.1 MB | 27.52 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Effects | SkiaSharp | 8.1 ms | 49.4 us | 17.3 KB | 1.82 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SkiaSharp GPU | 2.3 ms | 35.7 us | 17.1 KB | 0.52 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Effects | SkiaSharp GPU Readback | 8.1 ms | 210 us | 17.3 KB | 1.82 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=OpacityLayers | SDM new | 7.8 ms | 20.5 us | 127.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM GPU | 7.8 ms | 15.7 us | 126.9 KB | 0.99 | CPU |
| Case=OpacityLayers | SDM Full | 8.0 ms | 69.2 us | 136.0 KB | 1.02 | GPU calls per operation: 26 |
| Case=OpacityLayers | SDM Full Readback | 11.0 ms | 92.2 us | 139.2 KB | 1.40 | GPU calls per operation: 25 |
| Case=OpacityLayers | GDI+ | 39.7 ms | 68.9 us | 11.4 KB | 5.07 |  |
| Case=OpacityLayers | ProGPU | 129 ms | 5.2 ms | 2.3 MB | 16.46 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=OpacityLayers | ProGPU Readback | 142 ms | 4.2 ms | 18.2 MB | 18.17 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=OpacityLayers | SkiaSharp | 9.0 ms | 74.4 us | 6.0 KB | 1.15 |  |
| Case=OpacityLayers | SkiaSharp GPU | 3.4 ms | 48.7 us | 5.7 KB | 0.43 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=OpacityLayers | SkiaSharp GPU Readback | 10.1 ms | 152 us | 5.9 KB | 1.29 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-1080p | SDM new | 2.7 ms | 17.6 us | 118.9 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM GPU | 2.6 ms | 8.2 us | 118.9 KB | 0.99 | CPU |
| Case=WindowFrame-1080p | SDM Full | 3.2 ms | 22.5 us | 86.5 KB | 1.20 | GPU calls per operation: 2 |
| Case=WindowFrame-1080p | SDM Full Readback | 6.1 ms | 67.2 us | 89.3 KB | 2.28 | GPU calls per operation: 1 |
| Case=WindowFrame-1080p | GDI+ | 9.7 ms | 52.0 us | 9.0 KB | 3.64 |  |
| Case=WindowFrame-1080p | ProGPU | 3.7 ms | 73.7 us | 254.0 KB | 1.38 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-1080p | ProGPU Readback | 27.7 ms | 50.0 us | 16.1 MB | 10.39 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-1080p | SkiaSharp | 3.3 ms | 5.9 us | 17.2 KB | 1.23 |  |
| Case=WindowFrame-1080p | SkiaSharp GPU | 2.5 ms | 58.9 us | 17.2 KB | 0.94 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-1080p | SkiaSharp GPU Readback | 7.5 ms | 146 us | 17.3 KB | 2.83 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-4K | SDM new | 8.5 ms | 21.6 us | 119.2 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM GPU | 8.6 ms | 26.8 us | 119.2 KB | 1.01 | CPU |
| Case=WindowFrame-4K | SDM Full | 3.4 ms | 54.3 us | 86.6 KB | 0.41 | GPU calls per operation: 2 |
| Case=WindowFrame-4K | SDM Full Readback | 13.3 ms | 21.0 us | 90.3 KB | 1.57 | GPU calls per operation: 1 |
| Case=WindowFrame-4K | GDI+ | 28.7 ms | 154 us | 9.8 KB | 3.38 |  |
| Case=WindowFrame-4K | ProGPU | 5.9 ms | 4.4 us | 254.1 KB | 0.70 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-4K | ProGPU Readback | 59.4 ms | 115 us | 63.5 MB | 6.99 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrame-4K | SkiaSharp | 10.4 ms | 4.1 us | 17.5 KB | 1.22 |  |
| Case=WindowFrame-4K | SkiaSharp GPU | 3.0 ms | 25.0 us | 17.2 KB | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrame-4K | SkiaSharp GPU Readback | 28.1 ms | 139 us | 18.1 KB | 3.31 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.25 | SDM new | 4.3 ms | 29.5 us | 123.3 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM GPU | 4.3 ms | 29.2 us | 123.3 KB | 1.01 | CPU |
| Case=WindowFrameZoom-1.25 | SDM Full | 5.0 ms | 161 us | 90.9 KB | 1.17 | GPU calls per operation: 2 |
| Case=WindowFrameZoom-1.25 | SDM Full Readback | 7.6 ms | 16.9 us | 94.3 KB | 1.77 | GPU calls per operation: 1 |
| Case=WindowFrameZoom-1.25 | GDI+ | 14.5 ms | 49.0 us | 9.2 KB | 3.40 |  |
| Case=WindowFrameZoom-1.25 | ProGPU | 4.6 ms | 86.4 us | 254.1 KB | 1.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 35.3 ms | 70.6 us | 25.0 MB | 8.26 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.1 ms | 4.2 us | 17.3 KB | 1.42 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU | 2.0 ms | 82.6 us | 17.2 KB | 0.47 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU Readback | 12.0 ms | 628 us | 17.5 KB | 2.81 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.5 | SDM new | 6.1 ms | 32.0 us | 123.4 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM GPU | 6.0 ms | 15.1 us | 123.4 KB | 0.99 | CPU |
| Case=WindowFrameZoom-1.5 | SDM Full | 4.6 ms | 145 us | 90.9 KB | 0.76 | GPU calls per operation: 2 |
| Case=WindowFrameZoom-1.5 | SDM Full Readback | 10.5 ms | 23.3 us | 94.2 KB | 1.72 | GPU calls per operation: 1 |
| Case=WindowFrameZoom-1.5 | GDI+ | 19.9 ms | 16.2 us | 9.4 KB | 3.28 |  |
| Case=WindowFrameZoom-1.5 | ProGPU | 5.4 ms | 44.5 us | 254.2 KB | 0.90 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 44.4 ms | 47.1 us | 35.9 MB | 7.30 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.0 ms | 2.9 us | 17.3 KB | 1.31 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU | 3.0 ms | 17.1 us | 17.2 KB | 0.49 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU Readback | 15.5 ms | 371 us | 17.5 KB | 2.55 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-2.0 | SDM new | 10.3 ms | 23.0 us | 65.6 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM GPU | 10.3 ms | 44.0 us | 65.7 KB | 1.00 | CPU |
| Case=WindowFrameZoom-2.0 | SDM Full | 6.1 ms | 104 us | 71.5 KB | 0.60 | GPU calls per operation: 2 |
| Case=WindowFrameZoom-2.0 | SDM Full Readback | 16.5 ms | 32.7 us | 75.0 KB | 1.61 | GPU calls per operation: 1 |
| Case=WindowFrameZoom-2.0 | GDI+ | 33.9 ms | 125 us | 9.7 KB | 3.30 |  |
| Case=WindowFrameZoom-2.0 | ProGPU | 7.5 ms | 8.9 us | 254.3 KB | 0.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 60.8 ms | 14.2 us | 63.5 MB | 5.92 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.0 ms | 17.0 us | 17.5 KB | 1.17 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU | 2.6 ms | 9.0 us | 17.2 KB | 0.25 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU Readback | 25.5 ms | 1.3 ms | 18.0 KB | 2.48 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 116 us | 662 ns | 328 B | 1.00 |  |
| Case=Crop | SDM GPU | 118 us | 269 ns | 328 B | 1.01 | CPU |
| Case=Crop | SDM Full | 119 us | 120 ns | 328 B | 1.02 | CPU |
| Case=Crop | SDM Full Readback | 112 us | 715 ns | 507 B | 0.96 | CPU |
| Case=Crop | GDI+ | 9.1 ms | 38.4 us | 0 B | 77.94 |  |
| Case=Crop | ProGPU | 15.4 ms | 133 us | 10.7 MB | 131.89 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Crop | ProGPU Readback | 16.6 ms | 17.4 us | 10.7 MB | 142.35 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Crop | SkiaSharp | 738 us | 1.6 us | 184 B | 6.34 |  |
| Case=Crop | SkiaSharp GPU | 1.1 ms | 29.2 us | 1.8 KB | 9.76 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Crop | SkiaSharp GPU Readback | 3.1 ms | 36.9 us | 1.8 KB | 26.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Crop | Magick | 4.3 ms | 3.1 us | 2.2 KB | 37.08 |  |
| Case=Crop | NetVips | 708 us | 333 ns | 2.1 KB | 6.08 |  |
| Case=Resize | SDM new | 2.3 ms | 41.3 us | 1.7 MB | 1.00 |  |
| Case=Resize | SDM GPU | 2.3 ms | 42.0 us | 1.7 MB | 1.00 | CPU |
| Case=Resize | SDM Full | 13.1 ms | 39.7 us | 3.6 KB | 5.73 | GPU calls per operation: 2 |
| Case=Resize | SDM Full Readback | 13.1 ms | 125 us | 4.2 KB | 5.71 | GPU calls per operation: 1 |
| Case=Resize | GDI+ | 16.4 ms | 27.4 us | 0 B | 7.16 |  |
| Case=Resize | ProGPU | 2.4 ms | 54.9 us | 689.1 KB | 1.06 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Resize | ProGPU Readback | 3.6 ms | 8.8 us | 2.0 MB | 1.58 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Resize | SkiaSharp | 3.3 ms | 10.8 us | 289 B | 1.45 |  |
| Case=Resize | SkiaSharp GPU | 1.1 ms | 21.7 us | 1.8 KB | 0.49 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Resize | SkiaSharp GPU Readback | 1.4 ms | 17.6 us | 1.8 KB | 0.59 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Resize | Magick | 55.1 ms | 136 us | 3.0 KB | 24.05 |  |
| Case=Resize | NetVips | 8.2 ms | 35.8 us | 2.5 KB | 3.57 |  |
| Case=Rotate | SDM new | 9.1 ms | 40.0 us | 460.8 KB | 1.00 |  |
| Case=Rotate | SDM GPU | 9.1 ms | 44.0 us | 460.8 KB | 1.01 | CPU |
| Case=Rotate | SDM Full | 10.2 ms | 118 us | 3.4 KB | 1.12 | GPU calls per operation: 2 |
| Case=Rotate | SDM Full Readback | 17.5 ms | 145 us | 6.4 KB | 1.93 | GPU calls per operation: 1 |
| Case=Rotate | GDI+ | 42.9 ms | 349 us | 0 B | 4.72 |  |
| Case=Rotate | ProGPU | 19.2 ms | 549 us | 22.2 MB | 2.11 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate | ProGPU Readback | 55.4 ms | 129 us | 66.7 MB | 6.10 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate | SkiaSharp | 23.5 ms | 90.6 us | 0 B | 2.58 |  |
| Case=Rotate | SkiaSharp GPU | 1.2 ms | 14.3 us | 1.8 KB | 0.14 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate | SkiaSharp GPU Readback | 19.3 ms | 766 us | 2.2 KB | 2.13 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate | Magick | 1.62 s | 2.7 ms | 0 B | 178.84 |  |
| Case=Rotate | NetVips | 60.9 ms | 584 us | 3.3 KB | 6.71 |  |
| Case=Skew | SDM new | 6.4 ms | 20.4 us | 458.1 KB | 1.00 |  |
| Case=Skew | SDM GPU | 6.5 ms | 61.6 us | 456.5 KB | 1.01 | CPU |
| Case=Skew | SDM Full | 8.8 ms | 45.5 us | 3.1 KB | 1.38 | GPU calls per operation: 2 |
| Case=Skew | SDM Full Readback | 15.4 ms | 264 us | 6.4 KB | 2.40 | GPU calls per operation: 1 |
| Case=Skew | GDI+ | 38.9 ms | 221 us | 0 B | 6.06 |  |
| Case=Skew | ProGPU | 16.2 ms | 547 us | 16.8 MB | 2.53 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Skew | ProGPU Readback | 45.4 ms | 522 us | 50.3 MB | 7.07 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Skew | SkiaSharp | 22.0 ms | 714 us | 0 B | 3.43 |  |
| Case=Skew | SkiaSharp GPU | 1.2 ms | 45.9 us | 1.8 KB | 0.19 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Skew | SkiaSharp GPU Readback | 14.6 ms | 583 us | 2.1 KB | 2.28 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Skew | Magick | 732 ms | 635 us | 0 B | 114.05 |  |
| Case=Skew | NetVips | 53.4 ms | 476 us | 3.1 KB | 8.33 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 3.4 ms | 7.2 us | 10.0 KB | 1.00 |  |
| Case=Blur-1080p | SDM GPU | 3.6 ms | 59.2 us | 10.4 KB | 1.04 | CPU |
| Case=Blur-1080p | SDM Full | 20.7 ms | 529 us | 2.3 KB | 6.00 | GPU calls per operation: 2 |
| Case=Blur-1080p | SDM Full Readback | 3.4 ms | 4.6 us | 10.5 KB | 0.99 | CPU |
| Case=Blur-1080p | SkiaSharp | 25.4 ms | 51.2 us | 0 B | 7.37 |  |
| Case=Blur-1080p | SkiaSharp GPU | 1.6 ms | 84.3 us | 296 B | 0.47 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-1080p | SkiaSharp GPU Readback | 7.9 ms | 146 us | 506 B | 2.28 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-4K | SDM new | 14.1 ms | 23.6 us | 10.7 KB | 1.00 |  |
| Case=Blur-4K | SDM GPU | 14.1 ms | 27.2 us | 10.8 KB | 1.00 | CPU |
| Case=Blur-4K | SDM Full | 80.4 ms | 1.6 ms | 4.9 KB | 5.70 | GPU calls per operation: 2 |
| Case=Blur-4K | SDM Full Readback | 14.1 ms | 23.2 us | 11.1 KB | 1.00 | CPU |
| Case=Blur-4K | SkiaSharp | 134 ms | 126 us | 0 B | 9.50 |  |
| Case=Blur-4K | SkiaSharp GPU | 3.4 ms | 3.9 us | 425 B | 0.24 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Blur-4K | SkiaSharp GPU Readback | 24.4 ms | 699 us | 0 B | 1.73 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-1080p | SDM new | 5.6 ms | 15.0 us | 1.8 MB | 1.00 |  |
| Case=Enlarge-1080p | SDM GPU | 5.6 ms | 14.1 us | 1.8 MB | 1.00 | CPU |
| Case=Enlarge-1080p | SDM Full | 7.4 ms | 76.0 us | 3.2 KB | 1.34 | GPU calls per operation: 2 |
| Case=Enlarge-1080p | SDM Full Readback | 9.8 ms | 12.2 us | 6.0 KB | 1.76 | GPU calls per operation: 1 |
| Case=Enlarge-1080p | GDI+ | 17.5 ms | 84.9 us | 0 B | 3.14 |  |
| Case=Enlarge-1080p | ProGPU | 5.9 ms | 21.9 us | 984 B | 1.05 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-1080p | ProGPU Readback | 27.4 ms | 608 us | 15.8 MB | 4.92 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-1080p | SkiaSharp | 38.1 ms | 34.4 us | 0 B | 6.83 |  |
| Case=Enlarge-1080p | SkiaSharp GPU | 2.0 ms | 6.8 us | 164 B | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-1080p | SkiaSharp GPU Readback | 7.4 ms | 23.0 us | 0 B | 1.32 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-4K | SDM new | 24.8 ms | 36.6 us | 3.5 MB | 1.00 |  |
| Case=Enlarge-4K | SDM GPU | 25.0 ms | 22.6 us | 3.5 MB | 1.01 | CPU |
| Case=Enlarge-4K | SDM Full | 26.4 ms | 29.5 us | 3.8 KB | 1.06 | GPU calls per operation: 2 |
| Case=Enlarge-4K | SDM Full Readback | 34.8 ms | 29.7 us | 7.3 KB | 1.40 | GPU calls per operation: 1 |
| Case=Enlarge-4K | GDI+ | 69.1 ms | 50.2 us | 0 B | 2.78 |  |
| Case=Enlarge-4K | ProGPU | 21.0 ms | 34.7 us | 1.7 KB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-4K | ProGPU Readback | 75.2 ms | 77.7 us | 63.3 MB | 3.03 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Enlarge-4K | SkiaSharp | 152 ms | 231 us | 0 B | 6.12 |  |
| Case=Enlarge-4K | SkiaSharp GPU | 5.7 ms | 8.0 us | 0 B | 0.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Enlarge-4K | SkiaSharp GPU Readback | 23.7 ms | 66.7 us | 0 B | 0.96 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-1080p | SDM new | 7.0 ms | 11.1 us | 402.9 KB | 1.00 |  |
| Case=Rotate-1080p | SDM GPU | 7.0 ms | 5.4 us | 402.9 KB | 1.00 | CPU |
| Case=Rotate-1080p | SDM Full | 9.4 ms | 94.3 us | 3.2 KB | 1.34 | GPU calls per operation: 2 |
| Case=Rotate-1080p | SDM Full Readback | 11.5 ms | 7.0 us | 5.9 KB | 1.65 | GPU calls per operation: 1 |
| Case=Rotate-1080p | GDI+ | 96.1 ms | 254 us | 0 B | 13.71 |  |
| Case=Rotate-1080p | ProGPU | 5.8 ms | 15.8 us | 1.1 KB | 0.83 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-1080p | ProGPU Readback | 30.6 ms | 1.2 ms | 15.8 MB | 4.37 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-1080p | SkiaSharp | 39.4 ms | 286 us | 0 B | 5.62 |  |
| Case=Rotate-1080p | SkiaSharp GPU | 1.8 ms | 2.3 us | 175 B | 0.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-1080p | SkiaSharp GPU Readback | 7.3 ms | 100 us | 0 B | 1.04 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-4K | SDM new | 28.6 ms | 31.5 us | 678.0 KB | 1.00 |  |
| Case=Rotate-4K | SDM GPU | 28.5 ms | 35.8 us | 678.1 KB | 1.00 | CPU |
| Case=Rotate-4K | SDM Full | 33.4 ms | 61.7 us | 4.2 KB | 1.17 | GPU calls per operation: 2 |
| Case=Rotate-4K | SDM Full Readback | 42.1 ms | 36.8 us | 7.3 KB | 1.48 | GPU calls per operation: 1 |
| Case=Rotate-4K | GDI+ | 378 ms | 564 us | 0 B | 13.23 |  |
| Case=Rotate-4K | ProGPU | 20.6 ms | 21.9 us | 1.7 KB | 0.72 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-4K | ProGPU Readback | 92.9 ms | 181 us | 63.3 MB | 3.25 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Case=Rotate-4K | SkiaSharp | 150 ms | 85.5 us | 0 B | 5.27 |  |
| Case=Rotate-4K | SkiaSharp GPU | 5.6 ms | 20.3 us | 0 B | 0.20 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Rotate-4K | SkiaSharp GPU Readback | 24.5 ms | 436 us | 0 B | 0.86 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-1080p | SDM new | 6.9 ms | 10.0 us | 12.9 KB | 1.00 |  |
| Case=Shadow-1080p | SDM GPU | 6.9 ms | 17.1 us | 13.0 KB | 1.01 | CPU |
| Case=Shadow-1080p | SDM Full | 19.5 ms | 102 us | 6.4 KB | 2.85 | GPU calls per operation: 4 |
| Case=Shadow-1080p | SDM Full Readback | 24.2 ms | 67.9 us | 49.8 KB | 3.53 | GPU calls per operation: 3 |
| Case=Shadow-1080p | SkiaSharp | 23.7 ms | 120 us | 0 B | 3.45 |  |
| Case=Shadow-1080p | SkiaSharp GPU | 1.6 ms | 30.1 us | 163 B | 0.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-1080p | SkiaSharp GPU Readback | 7.1 ms | 6.2 us | 0 B | 1.04 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-4K | SDM new | 29.0 ms | 77.6 us | 14.3 KB | 1.00 |  |
| Case=Shadow-4K | SDM GPU | 28.9 ms | 88.9 us | 14.3 KB | 1.00 | CPU |
| Case=Shadow-4K | SDM Full | 80.1 ms | 44.5 us | 8.2 KB | 2.77 | GPU calls per operation: 4 |
| Case=Shadow-4K | SDM Full Readback | 99.5 ms | 2.8 ms | 96.1 KB | 3.44 | GPU calls per operation: 3 |
| Case=Shadow-4K | SkiaSharp | 121 ms | 469 us | 0 B | 4.18 |  |
| Case=Shadow-4K | SkiaSharp GPU | 3.3 ms | 11.3 us | 0 B | 0.11 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Case=Shadow-4K | SkiaSharp GPU Readback | 25.2 ms | 1.2 ms | 0 B | 0.87 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 2.7 ms | 14.0 us | 319.1 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SDM GPU | 2.8 ms | 27.1 us | 319.1 KB | 1.04 | CPU |
| Workers=1, Workload=DataGrid | SDM Full | 3.7 ms | 21.2 us | 337.2 KB | 1.39 | GPU calls per operation: 2 |
| Workers=1, Workload=DataGrid | SDM Full Readback | 6.5 ms | 46.3 us | 340.3 KB | 2.44 | GPU calls per operation: 1 |
| Workers=1, Workload=DataGrid | GDI+ | 11.4 ms | 51.8 us | 51.9 KB | 4.28 |  |
| Workers=1, Workload=DataGrid | ProGPU | 22.1 ms | 289 us | 3.5 MB | 8.28 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DataGrid | ProGPU Readback | 30.0 ms | 279 us | 19.3 MB | 11.26 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DataGrid | SkiaSharp | 3.5 ms | 11.7 us | 81.3 KB | 1.33 |  |
| Workers=1, Workload=DataGrid | SkiaSharp GPU | 3.4 ms | 5.9 us | 81.3 KB | 1.28 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DataGrid | SkiaSharp GPU Readback | 11.1 ms | 368 us | 81.5 KB | 4.16 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DrawScene | SDM new | 3.1 ms | 8.5 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM GPU | 3.1 ms | 7.9 us | 0 B | 0.99 | CPU |
| Workers=1, Workload=DrawScene | SDM Full | 3.8 ms | 61.6 us | 4.7 KB | 1.23 | GPU calls per operation: 2 |
| Workers=1, Workload=DrawScene | SDM Full Readback | 3.6 ms | 57.5 us | 6.2 KB | 1.16 | GPU calls per operation: 1 |
| Workers=1, Workload=DrawScene | GDI+ | 8.2 ms | 9.7 us | 0 B | 2.65 |  |
| Workers=1, Workload=DrawScene | ProGPU | 2.3 ms | 104 us | 236.2 KB | 0.74 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DrawScene | ProGPU Readback | 8.1 ms | 209 us | 3.9 MB | 2.62 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=DrawScene | SkiaSharp | 6.4 ms | 54.9 us | 8.3 KB | 2.07 |  |
| Workers=1, Workload=DrawScene | SkiaSharp GPU | 4.0 ms | 73.1 us | 8.3 KB | 1.29 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=DrawScene | SkiaSharp GPU Readback | 5.2 ms | 46.9 us | 8.4 KB | 1.66 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=Effects | SDM new | 4.5 ms | 5.1 us | 138.4 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM GPU | 4.6 ms | 8.5 us | 138.7 KB | 1.02 | CPU |
| Workers=1, Workload=Effects | SDM Full | 13.2 ms | 47.1 us | 4.0 MB | 2.89 | GPU calls per operation: 5 |
| Workers=1, Workload=Effects | SDM Full Readback | 11.1 ms | 23.1 us | 4.0 MB | 2.45 | GPU calls per operation: 4 |
| Workers=1, Workload=Effects | GDI+ | 59.0 ms | 820 us | 11.5 KB | 12.97 |  |
| Workers=1, Workload=Effects | ProGPU | 104 ms | 490 us | 15.3 MB | 22.92 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=Effects | ProGPU Readback | 120 ms | 416 us | 31.1 MB | 26.32 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=Effects | SkiaSharp | 8.3 ms | 4.1 us | 17.3 KB | 1.83 |  |
| Workers=1, Workload=Effects | SkiaSharp GPU | 3.1 ms | 75.7 us | 17.1 KB | 0.69 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=Effects | SkiaSharp GPU Readback | 9.3 ms | 618 us | 17.3 KB | 2.05 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=LoadResizeSave | SDM new | 29.7 ms | 24.8 us | 436.7 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 31.4 ms | 359 us | 436.7 KB | 1.06 | CPU |
| Workers=1, Workload=LoadResizeSave | SDM Full | 30.0 ms | 89.8 us | 436.7 KB | 1.01 | CPU |
| Workers=1, Workload=LoadResizeSave | SDM Full Readback | 29.5 ms | 91.5 us | 436.7 KB | 0.99 | CPU |
| Workers=1, Workload=LoadResizeSave | GDI+ | 72.1 ms | 129 us | 0 B | 2.43 |  |
| Workers=1, Workload=LoadResizeSave | ProGPU | 159 ms | 874 us | 57.4 MB | 5.36 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 161 ms | 1.2 ms | 57.4 MB | 5.41 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 63.7 ms | 282 us | 4.8 KB | 2.15 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 7.9 ms | 23.7 us | 127.0 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM GPU | 7.9 ms | 25.6 us | 127.0 KB | 1.00 | CPU |
| Workers=1, Workload=OpacityLayers | SDM Full | 7.8 ms | 14.1 us | 136.0 KB | 0.99 | GPU calls per operation: 26 |
| Workers=1, Workload=OpacityLayers | SDM Full Readback | 11.6 ms | 47.7 us | 139.1 KB | 1.46 | GPU calls per operation: 25 |
| Workers=1, Workload=OpacityLayers | GDI+ | 39.8 ms | 163 us | 11.4 KB | 5.01 |  |
| Workers=1, Workload=OpacityLayers | ProGPU | 130 ms | 446 us | 2.3 MB | 16.43 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 142 ms | 3.7 ms | 18.2 MB | 17.89 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 9.7 ms | 86.0 us | 6.0 KB | 1.23 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU | 3.3 ms | 7.2 us | 5.8 KB | 0.42 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU Readback | 10.3 ms | 421 us | 5.9 KB | 1.29 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame | SDM new | 2.9 ms | 29.2 us | 118.9 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM GPU | 2.9 ms | 15.7 us | 118.9 KB | 1.02 | CPU |
| Workers=1, Workload=WindowFrame | SDM Full | 4.4 ms | 22.3 us | 86.5 KB | 1.55 | GPU calls per operation: 2 |
| Workers=1, Workload=WindowFrame | SDM Full Readback | 6.2 ms | 5.1 us | 89.3 KB | 2.19 | GPU calls per operation: 1 |
| Workers=1, Workload=WindowFrame | GDI+ | 9.9 ms | 68.5 us | 9.0 KB | 3.49 |  |
| Workers=1, Workload=WindowFrame | ProGPU | 3.8 ms | 63.9 us | 254.0 KB | 1.32 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 27.3 ms | 189 us | 16.1 MB | 9.59 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame | SkiaSharp | 3.5 ms | 20.8 us | 17.2 KB | 1.22 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU | 2.6 ms | 45.8 us | 17.2 KB | 0.91 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU Readback | 8.0 ms | 244 us | 17.3 KB | 2.81 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame4K | SDM new | 8.8 ms | 4.7 us | 119.2 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM GPU | 8.9 ms | 34.5 us | 119.2 KB | 1.01 | CPU |
| Workers=1, Workload=WindowFrame4K | SDM Full | 4.7 ms | 102 us | 86.6 KB | 0.53 | GPU calls per operation: 2 |
| Workers=1, Workload=WindowFrame4K | SDM Full Readback | 13.4 ms | 6.4 us | 90.3 KB | 1.52 | GPU calls per operation: 1 |
| Workers=1, Workload=WindowFrame4K | GDI+ | 29.4 ms | 10.0 us | 9.8 KB | 3.33 |  |
| Workers=1, Workload=WindowFrame4K | ProGPU | 6.1 ms | 7.6 us | 254.2 KB | 0.69 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 69.4 ms | 202 us | 63.5 MB | 7.88 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 11.8 ms | 51.2 us | 17.5 KB | 1.34 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU | 3.1 ms | 10.0 us | 17.2 KB | 0.35 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU Readback | 26.6 ms | 1.1 ms | 18.1 KB | 3.02 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 10.4 ms | 8.1 us | 65.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM GPU | 10.4 ms | 12.9 us | 65.7 KB | 1.00 | CPU |
| Workers=1, Workload=WindowFrameZoom2 | SDM Full | 6.4 ms | 82.3 us | 71.5 KB | 0.61 | GPU calls per operation: 2 |
| Workers=1, Workload=WindowFrameZoom2 | SDM Full Readback | 16.6 ms | 41.1 us | 75.4 KB | 1.60 | GPU calls per operation: 1 |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 34.2 ms | 102 us | 9.9 KB | 3.29 |  |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 7.6 ms | 10.5 us | 254.3 KB | 0.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 61.4 ms | 125 us | 63.5 MB | 5.91 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 13.6 ms | 88.5 us | 17.5 KB | 1.31 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU | 2.7 ms | 9.5 us | 17.2 KB | 0.26 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 27.0 ms | 1.3 ms | 18.1 KB | 2.60 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=DataGrid | SDM new | 29.2 ms | 347 us | 5.0 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM GPU | 29.0 ms | 66.1 us | 5.0 MB | 0.99 | CPU |
| Workers=16, Workload=DataGrid | SDM Full | 245 ms | 3.2 ms | 5.4 MB | 8.42 | GPU calls per operation: 32 |
| Workers=16, Workload=DataGrid | SDM Full Readback | 258 ms | 3.8 ms | 28.2 MB | 8.85 | GPU calls per operation: 16 |
| Workers=16, Workload=DataGrid | GDI+ | 239 ms | 1.4 ms | 834.5 KB | 8.19 |  |
| Workers=16, Workload=DataGrid | ProGPU | 77.2 ms | 5.9 ms | 55.4 MB | 2.65 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=DataGrid | ProGPU Readback | 111 ms | 6.7 ms | 308.5 MB | 3.82 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=DataGrid | SkiaSharp | 209 ms | 664 us | 1.3 MB | 7.17 |  |
| Workers=16, Workload=DataGrid | SkiaSharp GPU | 273 ms | 797 us | 1.3 MB | 9.37 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=DataGrid | SkiaSharp GPU Readback | 302 ms | 1.6 ms | 1.3 MB | 10.36 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=Effects | SDM new | 40.3 ms | 57.2 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM GPU | 39.7 ms | 127 us | 2.0 MB | 0.99 | CPU |
| Workers=16, Workload=Effects | SDM Full | 264 ms | 3.6 ms | 55.6 MB | 6.55 | GPU calls per operation: 80 |
| Workers=16, Workload=Effects | SDM Full Readback | 336 ms | 10.6 ms | 35.2 MB | 8.33 | GPU calls per operation: 64 |
| Workers=16, Workload=Effects | GDI+ | 258 ms | 2.3 ms | 152.7 KB | 6.40 |  |
| Workers=16, Workload=Effects | ProGPU | 454 ms | 10.5 ms | 244.1 MB | 11.28 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=Effects | ProGPU Readback | 434 ms | 3.5 ms | 497.2 MB | 10.77 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=Effects | SkiaSharp | 77.2 ms | 182 us | 275.6 KB | 1.92 |  |
| Workers=16, Workload=Effects | SkiaSharp GPU | 84.1 ms | 322 us | 275.3 KB | 2.09 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=Effects | SkiaSharp GPU Readback | 111 ms | 1.6 ms | 278.0 KB | 2.76 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=OpacityLayers | SDM new | 60.8 ms | 203 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM GPU | 60.2 ms | 333 us | 2.0 MB | 0.99 | CPU |
| Workers=16, Workload=OpacityLayers | SDM Full | 487 ms | 11.3 ms | 2.1 MB | 8.01 | GPU calls per operation: 416 |
| Workers=16, Workload=OpacityLayers | SDM Full Readback | 446 ms | 27.7 ms | 2.4 MB | 7.33 | GPU calls per operation: 400 |
| Workers=16, Workload=OpacityLayers | GDI+ | 563 ms | 2.0 ms | 168.7 KB | 9.27 |  |
| Workers=16, Workload=OpacityLayers | ProGPU | 1.90 s | 7.6 ms | 37.3 MB | 31.20 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 2.02 s | 12.7 ms | 290.5 MB | 33.27 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 46.3 ms | 330 us | 91.3 KB | 0.76 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU | 44.7 ms | 233 us | 91.9 KB | 0.74 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU Readback | 96.8 ms | 1.0 ms | 94.9 KB | 1.59 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame | SDM new | 32.4 ms | 39.0 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM GPU | 32.0 ms | 23.3 us | 1.9 MB | 0.99 | CPU |
| Workers=16, Workload=WindowFrame | SDM Full | 247 ms | 97.0 us | 1.5 MB | 7.62 | GPU calls per operation: 32 |
| Workers=16, Workload=WindowFrame | SDM Full Readback | 259 ms | 2.7 ms | 30.6 MB | 7.99 | GPU calls per operation: 16 |
| Workers=16, Workload=WindowFrame | GDI+ | 190 ms | 1.5 ms | 143.3 KB | 5.88 |  |
| Workers=16, Workload=WindowFrame | ProGPU | 42.9 ms | 287 us | 4.0 MB | 1.33 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 99.8 ms | 1.3 ms | 257.1 MB | 3.08 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame | SkiaSharp | 58.5 ms | 140 us | 274.9 KB | 1.81 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU | 77.4 ms | 333 us | 275.7 KB | 2.39 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU Readback | 104 ms | 1.4 ms | 277.6 KB | 3.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame4K | SDM new | 111 ms | 147 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM GPU | 112 ms | 203 us | 1.9 MB | 1.01 | CPU |
| Workers=16, Workload=WindowFrame4K | SDM Full | 261 ms | 8.3 ms | 1.5 MB | 2.36 | GPU calls per operation: 32 |
| Workers=16, Workload=WindowFrame4K | SDM Full Readback | 260 ms | 611 us | 30.6 MB | 2.35 | GPU calls per operation: 16 |
| Workers=16, Workload=WindowFrame4K | GDI+ | 507 ms | 1.7 ms | 144.0 KB | 4.58 |  |
| Workers=16, Workload=WindowFrame4K | ProGPU | 83.2 ms | 2.0 ms | 4.0 MB | 0.75 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 303 ms | 3.9 ms | 1016.5 MB | 2.74 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 107 ms | 2.9 ms | 279.0 KB | 0.97 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU | 95.5 ms | 142 us | 275.7 KB | 0.86 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU Readback | 246 ms | 569 us | 278.6 KB | 2.22 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 129 ms | 221 us | 1.0 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM GPU | 127 ms | 45.3 us | 1.0 MB | 0.99 | CPU |
| Workers=16, Workload=WindowFrameZoom2 | SDM Full | 259 ms | 1.7 ms | 1.3 MB | 2.01 | GPU calls per operation: 32 |
| Workers=16, Workload=WindowFrameZoom2 | SDM Full Readback | 362 ms | 14.0 ms | 36.5 MB | 2.82 | GPU calls per operation: 16 |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 594 ms | 777 us | 144.5 KB | 4.62 |  |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 105 ms | 247 us | 4.0 MB | 0.82 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 311 ms | 8.6 ms | 1016.5 MB | 2.42 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 116 ms | 269 us | 278.3 KB | 0.90 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU | 109 ms | 5.7 us | 277.6 KB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 266 ms | 3.2 ms | 277.6 KB | 2.07 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DataGrid | SDM new | 3.9 ms | 8.3 us | 638.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM GPU | 3.9 ms | 20.6 us | 638.4 KB | 1.01 | CPU |
| Workers=2, Workload=DataGrid | SDM Full | 17.1 ms | 32.8 us | 675.5 KB | 4.40 | GPU calls per operation: 4 |
| Workers=2, Workload=DataGrid | SDM Full Readback | 33.5 ms | 7.5 us | 681.5 KB | 8.64 | GPU calls per operation: 2 |
| Workers=2, Workload=DataGrid | GDI+ | 28.6 ms | 45.6 us | 104.9 KB | 7.37 |  |
| Workers=2, Workload=DataGrid | ProGPU | 20.0 ms | 200 us | 6.9 MB | 5.15 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DataGrid | ProGPU Readback | 42.5 ms | 991 us | 38.6 MB | 10.97 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DataGrid | SkiaSharp | 6.5 ms | 123 us | 162.7 KB | 1.68 |  |
| Workers=2, Workload=DataGrid | SkiaSharp GPU | 13.9 ms | 186 us | 162.9 KB | 3.58 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DataGrid | SkiaSharp GPU Readback | 26.3 ms | 189 us | 163.3 KB | 6.77 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DrawScene | SDM new | 3.2 ms | 15.9 us | 0 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM GPU | 3.2 ms | 3.2 us | 0 B | 1.00 | CPU |
| Workers=2, Workload=DrawScene | SDM Full | 17.3 ms | 11.7 us | 10.1 KB | 5.33 | GPU calls per operation: 4 |
| Workers=2, Workload=DrawScene | SDM Full Readback | 17.1 ms | 124 us | 13.2 KB | 5.27 | GPU calls per operation: 2 |
| Workers=2, Workload=DrawScene | GDI+ | 18.4 ms | 26.4 us | 0 B | 5.66 |  |
| Workers=2, Workload=DrawScene | ProGPU | 4.1 ms | 33.9 us | 472.6 KB | 1.28 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DrawScene | ProGPU Readback | 10.1 ms | 176 us | 7.8 MB | 3.10 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=DrawScene | SkiaSharp | 6.5 ms | 29.8 us | 16.8 KB | 1.99 |  |
| Workers=2, Workload=DrawScene | SkiaSharp GPU | 4.6 ms | 40.8 us | 16.7 KB | 1.41 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=DrawScene | SkiaSharp GPU Readback | 6.3 ms | 34.4 us | 16.7 KB | 1.92 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=Effects | SDM new | 6.9 ms | 8.3 us | 269.4 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM GPU | 7.0 ms | 20.7 us | 270.4 KB | 1.02 | CPU |
| Workers=2, Workload=Effects | SDM Full | 41.8 ms | 794 us | 7.9 MB | 6.08 | GPU calls per operation: 10 |
| Workers=2, Workload=Effects | SDM Full Readback | 37.1 ms | 995 us | 6.2 MB | 5.40 | GPU calls per operation: 8 |
| Workers=2, Workload=Effects | GDI+ | 63.6 ms | 249 us | 20.8 KB | 9.27 |  |
| Workers=2, Workload=Effects | ProGPU | 123 ms | 1.2 ms | 30.5 MB | 17.91 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=Effects | ProGPU Readback | 147 ms | 2.0 ms | 62.2 MB | 21.41 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=Effects | SkiaSharp | 9.4 ms | 29.3 us | 34.4 KB | 1.37 |  |
| Workers=2, Workload=Effects | SkiaSharp GPU | 4.3 ms | 35.0 us | 34.1 KB | 0.62 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=Effects | SkiaSharp GPU Readback | 12.5 ms | 724 us | 34.4 KB | 1.82 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=LoadResizeSave | SDM new | 30.9 ms | 99.6 us | 871.8 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM GPU | 31.1 ms | 48.2 us | 871.9 KB | 1.00 | CPU |
| Workers=2, Workload=LoadResizeSave | SDM Full | 30.9 ms | 17.6 us | 871.8 KB | 1.00 | CPU |
| Workers=2, Workload=LoadResizeSave | SDM Full Readback | 30.7 ms | 48.0 us | 871.8 KB | 0.99 | CPU |
| Workers=2, Workload=LoadResizeSave | GDI+ | 113 ms | 406 us | 0 B | 3.66 |  |
| Workers=2, Workload=LoadResizeSave | ProGPU | 181 ms | 2.1 ms | 114.8 MB | 5.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 174 ms | 643 us | 114.8 MB | 5.62 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 66.1 ms | 146 us | 7.3 KB | 2.14 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 9.8 ms | 39.3 us | 253.2 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM GPU | 9.8 ms | 11.7 us | 253.2 KB | 1.00 | CPU |
| Workers=2, Workload=OpacityLayers | SDM Full | 29.8 ms | 1.0 ms | 272.8 KB | 3.03 | GPU calls per operation: 52 |
| Workers=2, Workload=OpacityLayers | SDM Full Readback | 34.0 ms | 74.0 us | 293.9 KB | 3.45 | GPU calls per operation: 50 |
| Workers=2, Workload=OpacityLayers | GDI+ | 72.8 ms | 592 us | 22.7 KB | 7.39 |  |
| Workers=2, Workload=OpacityLayers | ProGPU | 165 ms | 7.1 ms | 4.6 MB | 16.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 200 ms | 12.2 ms | 36.2 MB | 20.34 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 10.8 ms | 55.1 us | 11.6 KB | 1.09 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU | 5.0 ms | 17.3 us | 11.5 KB | 0.51 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU Readback | 12.9 ms | 252 us | 11.6 KB | 1.31 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame | SDM new | 3.9 ms | 17.5 us | 237.8 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM GPU | 3.9 ms | 16.2 us | 237.8 KB | 1.00 | CPU |
| Workers=2, Workload=WindowFrame | SDM Full | 17.0 ms | 36.1 us | 173.5 KB | 4.31 | GPU calls per operation: 4 |
| Workers=2, Workload=WindowFrame | SDM Full Readback | 34.4 ms | 33.2 us | 179.7 KB | 8.74 | GPU calls per operation: 2 |
| Workers=2, Workload=WindowFrame | GDI+ | 22.8 ms | 27.0 us | 18.1 KB | 5.78 |  |
| Workers=2, Workload=WindowFrame | ProGPU | 5.9 ms | 162 us | 507.9 KB | 1.50 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 30.5 ms | 1.2 ms | 32.1 MB | 7.73 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame | SkiaSharp | 4.5 ms | 1.9 us | 34.4 KB | 1.14 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU | 3.7 ms | 59.9 us | 34.3 KB | 0.93 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU Readback | 11.7 ms | 489 us | 34.5 KB | 2.98 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame4K | SDM new | 13.4 ms | 52.8 us | 238.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM GPU | 13.3 ms | 18.5 us | 238.3 KB | 0.99 | CPU |
| Workers=2, Workload=WindowFrame4K | SDM Full | 17.1 ms | 58.2 us | 173.6 KB | 1.28 | GPU calls per operation: 4 |
| Workers=2, Workload=WindowFrame4K | SDM Full Readback | 34.5 ms | 54.4 us | 180.7 KB | 2.58 | GPU calls per operation: 2 |
| Workers=2, Workload=WindowFrame4K | GDI+ | 62.2 ms | 220 us | 19.9 KB | 4.63 |  |
| Workers=2, Workload=WindowFrame4K | ProGPU | 11.4 ms | 74.8 us | 508.2 KB | 0.85 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 78.7 ms | 144 us | 127.1 MB | 5.87 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 13.1 ms | 40.2 us | 34.7 KB | 0.98 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU | 4.4 ms | 23.8 us | 34.4 KB | 0.32 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU Readback | 31.4 ms | 100 us | 35.4 KB | 2.34 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 15.5 ms | 21.4 us | 131.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM GPU | 15.6 ms | 40.7 us | 131.2 KB | 1.00 | CPU |
| Workers=2, Workload=WindowFrameZoom2 | SDM Full | 21.4 ms | 2.7 ms | 144.0 KB | 1.38 | GPU calls per operation: 4 |
| Workers=2, Workload=WindowFrameZoom2 | SDM Full Readback | 38.1 ms | 57.3 us | 150.3 KB | 2.46 | GPU calls per operation: 2 |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 72.7 ms | 170 us | 20.1 KB | 4.69 |  |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 14.2 ms | 175 us | 508.7 KB | 0.91 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 82.1 ms | 202 us | 127.1 MB | 5.29 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 15.4 ms | 140 us | 34.8 KB | 0.99 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU | 4.3 ms | 23.1 us | 34.4 KB | 0.28 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 32.9 ms | 70.2 us | 35.4 KB | 2.12 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DataGrid | SDM new | 6.6 ms | 13.0 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM GPU | 6.7 ms | 13.6 us | 1.2 MB | 1.01 | CPU |
| Workers=4, Workload=DataGrid | SDM Full | 48.7 ms | 97.5 us | 1.3 MB | 7.36 | GPU calls per operation: 8 |
| Workers=4, Workload=DataGrid | SDM Full Readback | 65.3 ms | 149 us | 4.6 MB | 9.87 | GPU calls per operation: 4 |
| Workers=4, Workload=DataGrid | GDI+ | 59.2 ms | 295 us | 208.6 KB | 8.94 |  |
| Workers=4, Workload=DataGrid | ProGPU | 23.8 ms | 1.4 ms | 13.8 MB | 3.59 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DataGrid | ProGPU Readback | 52.4 ms | 1.9 ms | 77.1 MB | 7.92 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DataGrid | SkiaSharp | 49.1 ms | 34.3 us | 326.3 KB | 7.43 |  |
| Workers=4, Workload=DataGrid | SkiaSharp GPU | 60.6 ms | 725 us | 326.9 KB | 9.16 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DataGrid | SkiaSharp GPU Readback | 70.8 ms | 975 us | 326.9 KB | 10.71 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DrawScene | SDM new | 3.4 ms | 15.7 us | 0 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM GPU | 3.3 ms | 8.6 us | 0 B | 0.99 | CPU |
| Workers=4, Workload=DrawScene | SDM Full | 49.2 ms | 57.9 us | 42.3 KB | 14.68 | GPU calls per operation: 8 |
| Workers=4, Workload=DrawScene | SDM Full Readback | 48.8 ms | 96.9 us | 1.3 MB | 14.55 | GPU calls per operation: 4 |
| Workers=4, Workload=DrawScene | GDI+ | 38.4 ms | 68.3 us | 0 B | 11.45 |  |
| Workers=4, Workload=DrawScene | ProGPU | 8.6 ms | 47.1 us | 945.4 KB | 2.55 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DrawScene | ProGPU Readback | 12.9 ms | 120 us | 15.6 MB | 3.83 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.9 ms | 25.5 us | 33.3 KB | 2.05 |  |
| Workers=4, Workload=DrawScene | SkiaSharp GPU | 4.4 ms | 25.1 us | 33.3 KB | 1.31 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=DrawScene | SkiaSharp GPU Readback | 7.7 ms | 110 us | 33.4 KB | 2.31 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=Effects | SDM new | 11.0 ms | 35.4 us | 526.9 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM GPU | 11.0 ms | 35.3 us | 530.5 KB | 1.00 | CPU |
| Workers=4, Workload=Effects | SDM Full | 65.8 ms | 364 us | 10.1 MB | 5.97 | GPU calls per operation: 20 |
| Workers=4, Workload=Effects | SDM Full Readback | 65.0 ms | 203 us | 9.2 MB | 5.90 | GPU calls per operation: 16 |
| Workers=4, Workload=Effects | GDI+ | 84.9 ms | 516 us | 39.3 KB | 7.70 |  |
| Workers=4, Workload=Effects | ProGPU | 159 ms | 6.8 ms | 61.0 MB | 14.39 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=Effects | ProGPU Readback | 205 ms | 6.4 ms | 124.3 MB | 18.63 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=Effects | SkiaSharp | 19.2 ms | 95.1 us | 68.7 KB | 1.74 |  |
| Workers=4, Workload=Effects | SkiaSharp GPU | 23.9 ms | 98.4 us | 68.8 KB | 2.17 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=Effects | SkiaSharp GPU Readback | 35.3 ms | 522 us | 69.2 KB | 3.20 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=LoadResizeSave | SDM new | 32.8 ms | 102 us | 1.7 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM GPU | 32.6 ms | 107 us | 1.7 MB | 0.99 | CPU |
| Workers=4, Workload=LoadResizeSave | SDM Full | 32.7 ms | 49.3 us | 1.7 MB | 1.00 | CPU |
| Workers=4, Workload=LoadResizeSave | SDM Full Readback | 33.4 ms | 490 us | 1.7 MB | 1.02 | CPU |
| Workers=4, Workload=LoadResizeSave | GDI+ | 196 ms | 71.6 us | 0 B | 5.96 |  |
| Workers=4, Workload=LoadResizeSave | ProGPU | 228 ms | 4.4 ms | 229.6 MB | 6.93 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 226 ms | 4.8 ms | 229.6 MB | 6.89 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 69.3 ms | 60.4 us | 12.2 KB | 2.11 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 14.4 ms | 23.6 us | 506.2 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM GPU | 14.4 ms | 38.1 us | 506.4 KB | 1.00 | CPU |
| Workers=4, Workload=OpacityLayers | SDM Full | 76.4 ms | 5.4 ms | 545.5 KB | 5.30 | GPU calls per operation: 104 |
| Workers=4, Workload=OpacityLayers | SDM Full Readback | 64.0 ms | 1.2 ms | 594.8 KB | 4.44 | GPU calls per operation: 100 |
| Workers=4, Workload=OpacityLayers | GDI+ | 142 ms | 244 us | 46.1 KB | 9.83 |  |
| Workers=4, Workload=OpacityLayers | ProGPU | 469 ms | 8.8 ms | 9.3 MB | 32.53 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 512 ms | 11.4 ms | 72.6 MB | 35.52 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 13.7 ms | 50.0 us | 23.1 KB | 0.95 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU | 10.8 ms | 58.1 us | 23.0 KB | 0.75 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU Readback | 24.1 ms | 493 us | 23.5 KB | 1.67 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame | SDM new | 7.4 ms | 11.2 us | 475.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM GPU | 7.4 ms | 6.0 us | 475.6 KB | 1.01 | CPU |
| Workers=4, Workload=WindowFrame | SDM Full | 49.7 ms | 110 us | 369.1 KB | 6.75 | GPU calls per operation: 8 |
| Workers=4, Workload=WindowFrame | SDM Full Readback | 64.8 ms | 1.6 ms | 4.5 MB | 8.80 | GPU calls per operation: 4 |
| Workers=4, Workload=WindowFrame | GDI+ | 46.5 ms | 54.5 us | 35.8 KB | 6.32 |  |
| Workers=4, Workload=WindowFrame | ProGPU | 11.5 ms | 147 us | 1015.9 KB | 1.56 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 34.9 ms | 918 us | 64.3 MB | 4.74 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame | SkiaSharp | 13.4 ms | 125 us | 68.9 KB | 1.83 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU | 20.1 ms | 41.5 us | 68.9 KB | 2.73 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU Readback | 32.5 ms | 641 us | 69.4 KB | 4.42 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame4K | SDM new | 26.4 ms | 73.1 us | 476.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM GPU | 26.3 ms | 45.5 us | 476.5 KB | 0.99 | CPU |
| Workers=4, Workload=WindowFrame4K | SDM Full | 50.6 ms | 106 us | 369.1 KB | 1.91 | GPU calls per operation: 8 |
| Workers=4, Workload=WindowFrame4K | SDM Full Readback | 104 ms | 10.8 ms | 4.5 MB | 3.92 | GPU calls per operation: 4 |
| Workers=4, Workload=WindowFrame4K | GDI+ | 125 ms | 102 us | 39.9 KB | 4.73 |  |
| Workers=4, Workload=WindowFrame4K | ProGPU | 22.0 ms | 496 us | 1016.6 KB | 0.83 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 107 ms | 921 us | 254.1 MB | 4.06 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 25.8 ms | 466 us | 69.3 KB | 0.97 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU | 27.3 ms | 51.2 us | 69.3 KB | 1.03 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU Readback | 64.7 ms | 246 us | 70.9 KB | 2.45 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 30.1 ms | 143 us | 262.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM GPU | 30.2 ms | 85.1 us | 262.5 KB | 1.00 | CPU |
| Workers=4, Workload=WindowFrameZoom2 | SDM Full | 51.9 ms | 1.2 ms | 308.5 KB | 1.73 | GPU calls per operation: 8 |
| Workers=4, Workload=WindowFrameZoom2 | SDM Full Readback | 70.4 ms | 2.1 ms | 5.3 MB | 2.34 | GPU calls per operation: 4 |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 147 ms | 361 us | 39.5 KB | 4.88 |  |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 28.5 ms | 1.2 ms | 1017.5 KB | 0.95 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 106 ms | 559 us | 254.1 MB | 3.51 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 26.1 ms | 269 us | 69.2 KB | 0.87 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU | 28.0 ms | 1.3 ms | 69.4 KB | 0.93 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 65.1 ms | 446 us | 70.4 KB | 2.16 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=DataGrid | SDM new | 14.4 ms | 84.1 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM GPU | 14.1 ms | 63.6 us | 2.5 MB | 0.98 | CPU |
| Workers=8, Workload=DataGrid | SDM Full | 115 ms | 4.7 ms | 2.7 MB | 8.00 | GPU calls per operation: 16 |
| Workers=8, Workload=DataGrid | SDM Full Readback | 124 ms | 1.4 ms | 12.5 MB | 8.65 | GPU calls per operation: 8 |
| Workers=8, Workload=DataGrid | GDI+ | 115 ms | 251 us | 419.5 KB | 8.00 |  |
| Workers=8, Workload=DataGrid | ProGPU | 45.2 ms | 5.6 ms | 27.7 MB | 3.14 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=DataGrid | ProGPU Readback | 92.1 ms | 6.4 ms | 154.3 MB | 6.41 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=DataGrid | SkiaSharp | 103 ms | 512 us | 652.6 KB | 7.16 |  |
| Workers=8, Workload=DataGrid | SkiaSharp GPU | 139 ms | 695 us | 653.9 KB | 9.68 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=DataGrid | SkiaSharp GPU Readback | 152 ms | 1.9 ms | 654.9 KB | 10.59 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=Effects | SDM new | 19.7 ms | 54.1 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | SDM GPU | 19.8 ms | 91.9 us | 1.0 MB | 1.01 | CPU |
| Workers=8, Workload=Effects | SDM Full | 133 ms | 973 us | 24.5 MB | 6.77 | GPU calls per operation: 40 |
| Workers=8, Workload=Effects | SDM Full Readback | 133 ms | 571 us | 19.5 MB | 6.74 | GPU calls per operation: 32 |
| Workers=8, Workload=Effects | GDI+ | 140 ms | 2.7 ms | 78.6 KB | 7.12 |  |
| Workers=8, Workload=Effects | ProGPU | 265 ms | 8.4 ms | 122.0 MB | 13.49 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=Effects | ProGPU Readback | 288 ms | 10.8 ms | 248.6 MB | 14.63 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=Effects | SkiaSharp | 37.3 ms | 591 us | 137.6 KB | 1.90 |  |
| Workers=8, Workload=Effects | SkiaSharp GPU | 45.7 ms | 73.7 us | 137.4 KB | 2.32 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=Effects | SkiaSharp GPU Readback | 60.6 ms | 133 us | 138.6 KB | 3.08 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=OpacityLayers | SDM new | 30.3 ms | 1.6 ms | 1012.7 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM GPU | 29.1 ms | 108 us | 1012.7 KB | 0.96 | CPU |
| Workers=8, Workload=OpacityLayers | SDM Full | 213 ms | 132 us | 1.1 MB | 7.04 | GPU calls per operation: 208 |
| Workers=8, Workload=OpacityLayers | SDM Full Readback | 236 ms | 6.8 ms | 1.2 MB | 7.80 | GPU calls per operation: 200 |
| Workers=8, Workload=OpacityLayers | GDI+ | 280 ms | 492 us | 86.3 KB | 9.25 |  |
| Workers=8, Workload=OpacityLayers | ProGPU | 935 ms | 7.6 ms | 18.6 MB | 30.88 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 1.07 s | 15.5 ms | 145.2 MB | 35.35 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 23.6 ms | 14.2 us | 45.8 KB | 0.78 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU | 22.7 ms | 259 us | 46.0 KB | 0.75 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU Readback | 42.2 ms | 77.3 us | 46.0 KB | 1.39 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame | SDM new | 15.2 ms | 24.7 us | 951.4 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM GPU | 15.2 ms | 51.0 us | 951.4 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrame | SDM Full | 120 ms | 193 us | 763.4 KB | 7.90 | GPU calls per operation: 16 |
| Workers=8, Workload=WindowFrame | SDM Full Readback | 127 ms | 4.9 ms | 13.2 MB | 8.38 | GPU calls per operation: 8 |
| Workers=8, Workload=WindowFrame | GDI+ | 94.3 ms | 293 us | 71.6 KB | 6.22 |  |
| Workers=8, Workload=WindowFrame | ProGPU | 22.3 ms | 533 us | 2.0 MB | 1.47 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 56.2 ms | 357 us | 128.6 MB | 3.71 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame | SkiaSharp | 28.1 ms | 189 us | 138.0 KB | 1.86 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU | 42.3 ms | 120 us | 137.8 KB | 2.79 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU Readback | 58.2 ms | 226 us | 137.8 KB | 3.84 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame4K | SDM new | 53.8 ms | 50.7 us | 952.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM GPU | 53.5 ms | 75.4 us | 952.3 KB | 0.99 | CPU |
| Workers=8, Workload=WindowFrame4K | SDM Full | 119 ms | 340 us | 763.4 KB | 2.21 | GPU calls per operation: 16 |
| Workers=8, Workload=WindowFrame4K | SDM Full Readback | 134 ms | 793 us | 13.2 MB | 2.49 | GPU calls per operation: 8 |
| Workers=8, Workload=WindowFrame4K | GDI+ | 258 ms | 3.4 ms | 73.9 KB | 4.79 |  |
| Workers=8, Workload=WindowFrame4K | ProGPU | 42.9 ms | 307 us | 2.0 MB | 0.80 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 170 ms | 2.6 ms | 508.3 MB | 3.15 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 48.1 ms | 816 us | 138.0 KB | 0.89 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU | 52.1 ms | 274 us | 137.8 KB | 0.97 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU Readback | 120 ms | 1.4 ms | 140.8 KB | 2.23 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 61.5 ms | 147 us | 525.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM GPU | 61.2 ms | 137 us | 525.3 KB | 1.00 | CPU |
| Workers=8, Workload=WindowFrameZoom2 | SDM Full | 127 ms | 4.9 ms | 642.2 KB | 2.06 | GPU calls per operation: 16 |
| Workers=8, Workload=WindowFrameZoom2 | SDM Full Readback | 135 ms | 906 us | 15.7 MB | 2.20 | GPU calls per operation: 8 |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 298 ms | 136 us | 75.2 KB | 4.85 |  |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 53.4 ms | 808 us | 2.0 MB | 0.87 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 184 ms | 12.4 ms | 508.3 MB | 3.00 | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 50.3 ms | 399 us | 138.2 KB | 0.82 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU | 57.3 ms | 106 us | 138.1 KB | 0.93 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 130 ms | 1.2 ms | 141.8 KB | 2.12 | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 375 | 516 | 605 | 1.37x | 1.61x | 319.1 KB | 319.2 KB | 1.00x |  |
| DataGrid | SDM GPU | 361 | 513 | 598 | 1.42x | 1.65x | 319.1 KB | 319.2 KB | 0.99x | CPU |
| DataGrid | SDM Full | 271 | 117 | 82.1 | 0.43x | 0.30x | 337.2 KB | 343.2 KB | 0.14x | 1w GPU calls per operation: 2; 2w GPU calls per operation: 4; 4w GPU calls per operation: 8; 8w GPU calls per operation: 16; 16w GPU calls per operation: 32 |
| DataGrid | SDM Full Readback | 153 | 59.7 | 61.3 | 0.39x | 0.40x | 340.3 KB | 1.1 MB | 0.10x | 1w GPU calls per operation: 1; 2w GPU calls per operation: 2; 4w GPU calls per operation: 4; 8w GPU calls per operation: 8; 16w GPU calls per operation: 16 |
| DataGrid | GDI+ | 87.7 | 70.0 | 67.6 | 0.80x | 0.77x | 51.9 KB | 52.2 KB | 0.11x |  |
| DataGrid | ProGPU | 45.3 | 100 | 168 | 2.21x | 3.71x | 3.5 MB | 3.5 MB | 0.28x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DataGrid | ProGPU Readback | 33.3 | 47.0 | 76.3 | 1.41x | 2.29x | 19.3 MB | 19.3 MB | 0.13x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DataGrid | SkiaSharp | 283 | 306 | 81.4 | 1.08x | 0.29x | 81.3 KB | 81.6 KB | 0.13x |  |
| DataGrid | SkiaSharp GPU | 294 | 144 | 66.0 | 0.49x | 0.22x | 81.3 KB | 81.7 KB | 0.11x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DataGrid | SkiaSharp GPU Readback | 90.2 | 76.2 | 56.5 | 0.84x | 0.63x | 81.5 KB | 81.7 KB | 0.09x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DrawScene | SDM new | 322 | 616 | 1192 | 1.91x | 3.70x | 0 B | 0 B | 1.00x |  |
| DrawScene | SDM GPU | 326 | 618 | 1199 | 1.89x | 3.68x | 0 B | 0 B | 1.01x | CPU |
| DrawScene | SDM Full | 262 | 115 | 81.2 | 0.44x | 0.31x | 4.7 KB | 10.6 KB | 0.07x | 1w GPU calls per operation: 2; 2w GPU calls per operation: 4; 4w GPU calls per operation: 8 |
| DrawScene | SDM Full Readback | 278 | 117 | 82.0 | 0.42x | 0.29x | 6.2 KB | 324.9 KB | 0.07x | 1w GPU calls per operation: 1; 2w GPU calls per operation: 2; 4w GPU calls per operation: 4 |
| DrawScene | GDI+ | 122 | 109 | 104 | 0.89x | 0.86x | 0 B | 0 B | 0.09x |  |
| DrawScene | ProGPU | 436 | 483 | 467 | 1.11x | 1.07x | 236.2 KB | 236.3 KB | 0.39x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DrawScene | ProGPU Readback | 123 | 199 | 311 | 1.61x | 2.53x | 3.9 MB | 3.9 MB | 0.26x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| DrawScene | SkiaSharp | 156 | 310 | 582 | 1.99x | 3.74x | 8.3 KB | 8.3 KB | 0.49x |  |
| DrawScene | SkiaSharp GPU | 249 | 436 | 909 | 1.75x | 3.66x | 8.3 KB | 8.3 KB | 0.76x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| DrawScene | SkiaSharp GPU Readback | 194 | 320 | 516 | 1.65x | 2.67x | 8.4 KB | 8.3 KB | 0.43x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Effects | SDM new | 220 | 291 | 363 | 1.32x | 1.65x | 138.4 KB | 131.7 KB | 1.00x |  |
| Effects | SDM GPU | 216 | 287 | 364 | 1.33x | 1.69x | 138.7 KB | 132.6 KB | 1.00x | CPU |
| Effects | SDM Full | 76.0 | 47.9 | 60.8 | 0.63x | 0.80x | 4.0 MB | 2.5 MB | 0.17x | 1w GPU calls per operation: 5; 2w GPU calls per operation: 10; 4w GPU calls per operation: 20; 8w GPU calls per operation: 40; 16w GPU calls per operation: 80 |
| Effects | SDM Full Readback | 89.9 | 53.9 | 61.5 | 0.60x | 0.68x | 4.0 MB | 2.3 MB | 0.17x | 1w GPU calls per operation: 4; 2w GPU calls per operation: 8; 4w GPU calls per operation: 16; 8w GPU calls per operation: 32; 16w GPU calls per operation: 64 |
| Effects | GDI+ | 16.9 | 31.4 | 47.1 | 1.85x | 2.78x | 11.5 KB | 9.8 KB | 0.13x |  |
| Effects | ProGPU | 9.6 | 16.3 | 25.2 | 1.70x | 2.63x | 15.3 MB | 15.3 MB | 0.07x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Effects | ProGPU Readback | 8.4 | 13.6 | 19.5 | 1.63x | 2.33x | 31.1 MB | 31.1 MB | 0.05x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| Effects | SkiaSharp | 120 | 212 | 209 | 1.77x | 1.74x | 17.3 KB | 17.2 KB | 0.58x |  |
| Effects | SkiaSharp GPU | 321 | 469 | 167 | 1.46x | 0.52x | 17.1 KB | 17.2 KB | 0.46x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| Effects | SkiaSharp GPU Readback | 107 | 160 | 113 | 1.49x | 1.06x | 17.3 KB | 17.3 KB | 0.31x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| LoadResizeSave | SDM new | 33.7 | 64.7 | 122 | 1.92x | 3.62x | 436.7 KB | 435.5 KB | 1.00x |  |
| LoadResizeSave | SDM GPU | 31.9 | 64.4 | 123 | 2.02x | 3.85x | 436.7 KB | 435.5 KB | 1.01x | CPU |
| LoadResizeSave | SDM Full | 33.3 | 64.8 | 122 | 1.94x | 3.67x | 436.7 KB | 435.5 KB | 1.00x | CPU |
| LoadResizeSave | SDM Full Readback | 33.9 | 65.1 | 120 | 1.92x | 3.53x | 436.7 KB | 435.5 KB | 0.98x | CPU |
| LoadResizeSave | GDI+ | 13.9 | 17.6 | 20.4 | 1.27x | 1.47x | 0 B | 0 B | 0.17x |  |
| LoadResizeSave | ProGPU | 6.3 | 11.1 | 17.6 | 1.76x | 2.79x | 57.4 MB | 57.4 MB | 0.14x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| LoadResizeSave | ProGPU Readback | 6.2 | 11.5 | 17.7 | 1.85x | 2.84x | 57.4 MB | 57.4 MB | 0.15x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| LoadResizeSave | SkiaSharp | 15.7 | 30.2 | 57.8 | 1.93x | 3.68x | 4.8 KB | 3.0 KB | 0.47x |  |
| OpacityLayers | SDM new | 126 | 203 | 277 | 1.61x | 2.20x | 127.0 KB | 126.5 KB | 1.00x |  |
| OpacityLayers | SDM GPU | 126 | 203 | 277 | 1.61x | 2.20x | 127.0 KB | 126.6 KB | 1.00x | CPU |
| OpacityLayers | SDM Full | 128 | 67.0 | 52.4 | 0.52x | 0.41x | 136.0 KB | 136.4 KB | 0.19x | 1w GPU calls per operation: 26; 2w GPU calls per operation: 52; 4w GPU calls per operation: 104; 8w GPU calls per operation: 208; 16w GPU calls per operation: 416 |
| OpacityLayers | SDM Full Readback | 86.0 | 58.9 | 62.5 | 0.68x | 0.73x | 139.1 KB | 148.7 KB | 0.23x | 1w GPU calls per operation: 25; 2w GPU calls per operation: 50; 4w GPU calls per operation: 100; 8w GPU calls per operation: 200; 16w GPU calls per operation: 400 |
| OpacityLayers | GDI+ | 25.1 | 27.5 | 28.2 | 1.09x | 1.12x | 11.4 KB | 11.5 KB | 0.10x |  |
| OpacityLayers | ProGPU | 7.7 | 12.1 | 8.5 | 1.58x | 1.11x | 2.3 MB | 2.3 MB | 0.03x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| OpacityLayers | ProGPU Readback | 7.0 | 10.0 | 7.8 | 1.42x | 1.11x | 18.2 MB | 18.2 MB | 0.03x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| OpacityLayers | SkiaSharp | 103 | 186 | 291 | 1.81x | 2.83x | 6.0 KB | 5.8 KB | 1.05x |  |
| OpacityLayers | SkiaSharp GPU | 303 | 397 | 370 | 1.31x | 1.22x | 5.8 KB | 5.8 KB | 1.34x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| OpacityLayers | SkiaSharp GPU Readback | 97.5 | 155 | 166 | 1.59x | 1.70x | 5.9 KB | 5.9 KB | 0.60x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame | SDM new | 351 | 508 | 544 | 1.45x | 1.55x | 118.9 KB | 118.9 KB | 1.00x |  |
| WindowFrame | SDM GPU | 343 | 510 | 541 | 1.49x | 1.58x | 118.9 KB | 118.9 KB | 0.99x | CPU |
| WindowFrame | SDM Full | 226 | 118 | 80.5 | 0.52x | 0.36x | 86.5 KB | 92.3 KB | 0.15x | 1w GPU calls per operation: 2; 2w GPU calls per operation: 4; 4w GPU calls per operation: 8; 8w GPU calls per operation: 16; 16w GPU calls per operation: 32 |
| WindowFrame | SDM Full Readback | 160 | 58.1 | 61.8 | 0.36x | 0.39x | 89.3 KB | 1.1 MB | 0.11x | 1w GPU calls per operation: 1; 2w GPU calls per operation: 2; 4w GPU calls per operation: 4; 8w GPU calls per operation: 8; 16w GPU calls per operation: 16 |
| WindowFrame | GDI+ | 101 | 87.8 | 86.1 | 0.87x | 0.86x | 9.0 KB | 9.0 KB | 0.16x |  |
| WindowFrame | ProGPU | 266 | 339 | 349 | 1.28x | 1.32x | 254.0 KB | 254.0 KB | 0.64x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame | ProGPU Readback | 36.6 | 65.7 | 115 | 1.79x | 3.13x | 16.1 MB | 16.1 MB | 0.21x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame | SkiaSharp | 287 | 445 | 298 | 1.55x | 1.04x | 17.2 KB | 17.2 KB | 0.55x |  |
| WindowFrame | SkiaSharp GPU | 385 | 546 | 199 | 1.42x | 0.52x | 17.2 KB | 17.2 KB | 0.37x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame | SkiaSharp GPU Readback | 125 | 170 | 123 | 1.37x | 0.99x | 17.3 KB | 17.4 KB | 0.23x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame4K | SDM new | 113 | 149 | 151 | 1.31x | 1.33x | 119.2 KB | 119.1 KB | 1.00x |  |
| WindowFrame4K | SDM GPU | 113 | 150 | 152 | 1.34x | 1.35x | 119.2 KB | 119.1 KB | 1.01x | CPU |
| WindowFrame4K | SDM Full | 214 | 117 | 79.1 | 0.55x | 0.37x | 86.6 KB | 92.3 KB | 0.52x | 1w GPU calls per operation: 2; 2w GPU calls per operation: 4; 4w GPU calls per operation: 8; 8w GPU calls per operation: 16; 16w GPU calls per operation: 32 |
| WindowFrame4K | SDM Full Readback | 74.5 | 57.9 | 38.5 | 0.78x | 0.52x | 90.3 KB | 1.1 MB | 0.25x | 1w GPU calls per operation: 1; 2w GPU calls per operation: 2; 4w GPU calls per operation: 4; 8w GPU calls per operation: 8; 16w GPU calls per operation: 16 |
| WindowFrame4K | GDI+ | 34.0 | 32.2 | 32.0 | 0.95x | 0.94x | 9.8 KB | 10.0 KB | 0.21x |  |
| WindowFrame4K | ProGPU | 164 | 176 | 182 | 1.07x | 1.11x | 254.2 KB | 254.2 KB | 1.20x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame4K | ProGPU Readback | 14.4 | 25.4 | 37.3 | 1.77x | 2.59x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrame4K | SkiaSharp | 84.5 | 153 | 155 | 1.81x | 1.84x | 17.5 KB | 17.3 KB | 1.03x |  |
| WindowFrame4K | SkiaSharp GPU | 321 | 459 | 146 | 1.43x | 0.46x | 17.2 KB | 17.3 KB | 0.97x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrame4K | SkiaSharp GPU Readback | 37.5 | 63.7 | 61.9 | 1.70x | 1.65x | 18.1 KB | 17.7 KB | 0.41x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrameZoom2 | SDM new | 96.2 | 129 | 133 | 1.34x | 1.38x | 65.7 KB | 65.6 KB | 1.00x |  |
| WindowFrameZoom2 | SDM GPU | 96.1 | 128 | 132 | 1.34x | 1.38x | 65.7 KB | 65.6 KB | 1.00x | CPU |
| WindowFrameZoom2 | SDM Full | 157 | 93.5 | 77.1 | 0.60x | 0.49x | 71.5 KB | 77.1 KB | 0.58x | 1w GPU calls per operation: 2; 2w GPU calls per operation: 4; 4w GPU calls per operation: 8; 8w GPU calls per operation: 16; 16w GPU calls per operation: 32 |
| WindowFrameZoom2 | SDM Full Readback | 60.1 | 52.4 | 56.8 | 0.87x | 0.95x | 75.4 KB | 1.3 MB | 0.43x | 1w GPU calls per operation: 1; 2w GPU calls per operation: 2; 4w GPU calls per operation: 4; 8w GPU calls per operation: 8; 16w GPU calls per operation: 16 |
| WindowFrameZoom2 | GDI+ | 29.2 | 27.5 | 27.3 | 0.94x | 0.93x | 9.9 KB | 9.9 KB | 0.21x |  |
| WindowFrameZoom2 | ProGPU | 131 | 141 | 140 | 1.07x | 1.07x | 254.3 KB | 254.4 KB | 1.05x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrameZoom2 | ProGPU Readback | 16.3 | 24.4 | 37.9 | 1.50x | 2.33x | 63.5 MB | 63.5 MB | 0.29x | device: GPU (AMD Radeon Pro WX 2100), D3D12 |
| WindowFrameZoom2 | SkiaSharp | 73.7 | 130 | 153 | 1.76x | 2.08x | 17.5 KB | 17.3 KB | 1.15x |  |
| WindowFrameZoom2 | SkiaSharp GPU | 377 | 461 | 143 | 1.22x | 0.38x | 17.2 KB | 17.4 KB | 1.07x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 37.0 | 60.8 | 61.5 | 1.64x | 1.66x | 18.1 KB | 17.6 KB | 0.46x | device: GPU (AMD Radeon Pro WX 2100), Direct3D 12 |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 351 | 508 | 544 | 528 | 494 | 72% | 39% | 19% | 9% |
| WindowFrame | SDM GPU | 343 | 510 | 541 | 527 | 500 | 74% | 39% | 19% | 9% |
| WindowFrame | SDM Full | 226 | 118 | 80.5 | 66.8 | 64.8 | 26% | 9% | 4% | 2% |
| WindowFrame | SDM Full Readback | 160 | 58.1 | 61.8 | 63.0 | 61.8 | 18% | 10% | 5% | 2% |
| WindowFrame | GDI+ | 101 | 87.8 | 86.1 | 84.9 | 84.1 | 44% | 21% | 11% | 5% |
| WindowFrame | ProGPU | 266 | 339 | 349 | 359 | 373 | 64% | 33% | 17% | 9% |
| WindowFrame | ProGPU Readback | 36.6 | 65.7 | 115 | 142 | 160 | 90% | 78% | 49% | 27% |
| WindowFrame | SkiaSharp | 287 | 445 | 298 | 284 | 273 | 78% | 26% | 12% | 6% |
| WindowFrame | SkiaSharp GPU | 385 | 546 | 199 | 189 | 207 | 71% | 13% | 6% | 3% |
| WindowFrame | SkiaSharp GPU Readback | 125 | 170 | 123 | 137 | 153 | 68% | 25% | 14% | 8% |
| WindowFrame4K | SDM new | 113 | 149 | 151 | 149 | 145 | 66% | 33% | 16% | 8% |
| WindowFrame4K | SDM GPU | 113 | 150 | 152 | 150 | 143 | 67% | 34% | 17% | 8% |
| WindowFrame4K | SDM Full | 214 | 117 | 79.1 | 67.3 | 61.4 | 27% | 9% | 4% | 2% |
| WindowFrame4K | SDM Full Readback | 74.5 | 57.9 | 38.5 | 59.7 | 61.7 | 39% | 13% | 10% | 5% |
| WindowFrame4K | GDI+ | 34.0 | 32.2 | 32.0 | 31.0 | 31.6 | 47% | 24% | 11% | 6% |
| WindowFrame4K | ProGPU | 164 | 176 | 182 | 187 | 192 | 54% | 28% | 14% | 7% |
| WindowFrame4K | ProGPU Readback | 14.4 | 25.4 | 37.3 | 47.1 | 52.9 | 88% | 65% | 41% | 23% |
| WindowFrame4K | SkiaSharp | 84.5 | 153 | 155 | 166 | 149 | 90% | 46% | 25% | 11% |
| WindowFrame4K | SkiaSharp GPU | 321 | 459 | 146 | 154 | 167 | 71% | 11% | 6% | 3% |
| WindowFrame4K | SkiaSharp GPU Readback | 37.5 | 63.7 | 61.9 | 66.7 | 65.2 | 85% | 41% | 22% | 11% |
| WindowFrameZoom2 | SDM new | 96.2 | 129 | 133 | 130 | 124 | 67% | 35% | 17% | 8% |
| WindowFrameZoom2 | SDM GPU | 96.1 | 128 | 132 | 131 | 126 | 67% | 34% | 17% | 8% |
| WindowFrameZoom2 | SDM Full | 157 | 93.5 | 77.1 | 63.1 | 61.9 | 30% | 12% | 5% | 2% |
| WindowFrameZoom2 | SDM Full Readback | 60.1 | 52.4 | 56.8 | 59.0 | 44.2 | 44% | 24% | 12% | 5% |
| WindowFrameZoom2 | GDI+ | 29.2 | 27.5 | 27.3 | 26.9 | 27.0 | 47% | 23% | 11% | 6% |
| WindowFrameZoom2 | ProGPU | 131 | 141 | 140 | 150 | 152 | 54% | 27% | 14% | 7% |
| WindowFrameZoom2 | ProGPU Readback | 16.3 | 24.4 | 37.9 | 43.4 | 51.4 | 75% | 58% | 33% | 20% |
| WindowFrameZoom2 | SkiaSharp | 73.7 | 130 | 153 | 159 | 138 | 88% | 52% | 27% | 12% |
| WindowFrameZoom2 | SkiaSharp GPU | 377 | 461 | 143 | 140 | 147 | 61% | 9% | 5% | 2% |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 37.0 | 60.8 | 61.5 | 61.5 | 60.2 | 82% | 42% | 21% | 10% |
| DataGrid | SDM new | 375 | 516 | 605 | 557 | 549 | 69% | 40% | 19% | 9% |
| DataGrid | SDM GPU | 361 | 513 | 598 | 567 | 551 | 71% | 41% | 20% | 10% |
| DataGrid | SDM Full | 271 | 117 | 82.1 | 69.6 | 65.2 | 22% | 8% | 3% | 2% |
| DataGrid | SDM Full Readback | 153 | 59.7 | 61.3 | 64.3 | 62.0 | 19% | 10% | 5% | 3% |
| DataGrid | GDI+ | 87.7 | 70.0 | 67.6 | 69.6 | 67.0 | 40% | 19% | 10% | 5% |
| DataGrid | ProGPU | 45.3 | 100 | 168 | 177 | 207 | 111% | 93% | 49% | 29% |
| DataGrid | ProGPU Readback | 33.3 | 47.0 | 76.3 | 86.9 | 144 | 71% | 57% | 33% | 27% |
| DataGrid | SkiaSharp | 283 | 306 | 81.4 | 77.8 | 76.5 | 54% | 7% | 3% | 2% |
| DataGrid | SkiaSharp GPU | 294 | 144 | 66.0 | 57.5 | 58.6 | 25% | 6% | 2% | 1% |
| DataGrid | SkiaSharp GPU Readback | 90.2 | 76.2 | 56.5 | 52.6 | 53.0 | 42% | 16% | 7% | 4% |
| OpacityLayers | SDM new | 126 | 203 | 277 | 264 | 263 | 81% | 55% | 26% | 13% |
| OpacityLayers | SDM GPU | 126 | 203 | 277 | 275 | 266 | 81% | 55% | 27% | 13% |
| OpacityLayers | SDM Full | 128 | 67.0 | 52.4 | 37.5 | 32.9 | 26% | 10% | 4% | 2% |
| OpacityLayers | SDM Full Readback | 86.0 | 58.9 | 62.5 | 33.9 | 35.9 | 34% | 18% | 5% | 3% |
| OpacityLayers | GDI+ | 25.1 | 27.5 | 28.2 | 28.6 | 28.4 | 55% | 28% | 14% | 7% |
| OpacityLayers | ProGPU | 7.7 | 12.1 | 8.5 | 8.6 | 8.4 | 79% | 28% | 14% | 7% |
| OpacityLayers | ProGPU Readback | 7.0 | 10.0 | 7.8 | 7.5 | 7.9 | 71% | 28% | 13% | 7% |
| OpacityLayers | SkiaSharp | 103 | 186 | 291 | 339 | 346 | 90% | 71% | 41% | 21% |
| OpacityLayers | SkiaSharp GPU | 303 | 397 | 370 | 352 | 358 | 65% | 31% | 15% | 7% |
| OpacityLayers | SkiaSharp GPU Readback | 97.5 | 155 | 166 | 190 | 165 | 80% | 42% | 24% | 11% |
| Effects | SDM new | 220 | 291 | 363 | 407 | 397 | 66% | 41% | 23% | 11% |
| Effects | SDM GPU | 216 | 287 | 364 | 404 | 403 | 67% | 42% | 23% | 12% |
| Effects | SDM Full | 76.0 | 47.9 | 60.8 | 60.1 | 60.6 | 32% | 20% | 10% | 5% |
| Effects | SDM Full Readback | 89.9 | 53.9 | 61.5 | 60.3 | 47.7 | 30% | 17% | 8% | 3% |
| Effects | GDI+ | 16.9 | 31.4 | 47.1 | 57.2 | 62.1 | 93% | 70% | 42% | 23% |
| Effects | ProGPU | 9.6 | 16.3 | 25.2 | 30.2 | 35.2 | 85% | 66% | 39% | 23% |
| Effects | ProGPU Readback | 8.4 | 13.6 | 19.5 | 27.8 | 36.9 | 81% | 58% | 42% | 28% |
| Effects | SkiaSharp | 120 | 212 | 209 | 215 | 207 | 88% | 43% | 22% | 11% |
| Effects | SkiaSharp GPU | 321 | 469 | 167 | 175 | 190 | 73% | 13% | 7% | 4% |
| Effects | SkiaSharp GPU Readback | 107 | 160 | 113 | 132 | 144 | 75% | 26% | 15% | 8% |
| DrawScene | SDM new | 322 | 616 | 1192 |  |  | 96% | 93% |  |  |
| DrawScene | SDM GPU | 326 | 618 | 1199 |  |  | 95% | 92% |  |  |
| DrawScene | SDM Full | 262 | 115 | 81.2 |  |  | 22% | 8% |  |  |
| DrawScene | SDM Full Readback | 278 | 117 | 82.0 |  |  | 21% | 7% |  |  |
| DrawScene | GDI+ | 122 | 109 | 104 |  |  | 45% | 21% |  |  |
| DrawScene | ProGPU | 436 | 483 | 467 |  |  | 55% | 27% |  |  |
| DrawScene | ProGPU Readback | 123 | 199 | 311 |  |  | 81% | 63% |  |  |
| DrawScene | SkiaSharp | 156 | 310 | 582 |  |  | 99% | 93% |  |  |
| DrawScene | SkiaSharp GPU | 249 | 436 | 909 |  |  | 88% | 91% |  |  |
| DrawScene | SkiaSharp GPU Readback | 194 | 320 | 516 |  |  | 83% | 67% |  |  |
| LoadResizeSave | SDM new | 33.7 | 64.7 | 122 |  |  | 96% | 90% |  |  |
| LoadResizeSave | SDM GPU | 31.9 | 64.4 | 123 |  |  | 101% | 96% |  |  |
| LoadResizeSave | SDM Full | 33.3 | 64.8 | 122 |  |  | 97% | 92% |  |  |
| LoadResizeSave | SDM Full Readback | 33.9 | 65.1 | 120 |  |  | 96% | 88% |  |  |
| LoadResizeSave | GDI+ | 13.9 | 17.6 | 20.4 |  |  | 64% | 37% |  |  |
| LoadResizeSave | ProGPU | 6.3 | 11.1 | 17.6 |  |  | 88% | 70% |  |  |
| LoadResizeSave | ProGPU Readback | 6.2 | 11.5 | 17.7 |  |  | 93% | 71% |  |  |
| LoadResizeSave | SkiaSharp | 15.7 | 30.2 | 57.8 |  |  | 96% | 92% |  |  |
