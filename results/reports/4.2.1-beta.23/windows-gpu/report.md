# SDM 4.2.1-beta.23 on Windows x64 (Core i7-8700K, Radeon Pro WX 2100), January 1, 2027

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu, measured with a build of commit 51cd9a5; the released 4.2.1-beta.23 (a64b23e) has the same library code
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73 (Direct3D 12)
skia:     SkiaSharp 4.154.0, Ganesh (Direct3D 12); demos: SkiaSharp 4.159.0
others:   SkiaSharp 4.154.0 (CPU, with SKGraphics.Init), GDI+ through System.Drawing.Common 8.0.0, Magick.NET 15.0.0, NetVips 3.2.0, MagicScaler 0.15.0
machine:  Intel Core i7-8700K, 12 logical cores, Windows 11 Pro; Radeon Pro WX 2100, driver 30.0.21002.46
runtime:  .NET 11.0.0 (every engine)
commit:   6dbfe41
```

Ratios are SDM time / other time: below 1, SDM is faster. NOTES.md has the conditions. There are two separate comparisons on different tests. Don't add them up.

## A. On the CPU

| SDM against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower | Geometric mean of SDM / other |
|---|---:|---:|---:|---:|---:|---:|
| SkiaSharp 4.154.0 | 95 | **82** | 82 | 4 | 9 | 0.50 |
| - without the tests SkiaSharp draws differently | 88 | **76** | 76 | 4 | 8 | 0.50 |
| GDI+ | 91 | **89** | 88 | 2 | 1 | 0.27 |
| Magick.NET 15.0.0 | 5 | **5** | 5 | 0 | 0 | 0.03 |
| NetVips 3.2.0 | 5 | **5** | 5 | 0 | 0 | 0.25 |
| MagicScaler 0.15.0 | 1 | **1** | 1 | 0 | 0 | 0.50 |

The tests SkiaSharp draws differently: DrawShapes FillPathGradientBrush and FillWithPattern, Processing Resize, LoadResizeSave, Throughput LoadResizeSave.

**More than 5% slower than SkiaSharp 4.154.0: 9**

| Test | SDM, ms | SkiaSharp 4.154.0, ms | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush | 2.766 | 0.969 | 2.85 |
| Throughput OpacityLayers, workers: 16 | 61.529 | 47.149 | 1.30 |
| Throughput OpacityLayers, workers: 8 | 29.645 | 23.955 | 1.24 |
| Throughput WindowFrameZoom2, workers: 8 | 62.769 | 52.770 | 1.19 |
| Throughput WindowFrameZoom2, workers: 4 | 30.367 | 25.929 | 1.17 |
| Throughput WindowFrame4K, workers: 8 | 54.937 | 48.256 | 1.14 |
| Throughput WindowFrameZoom2, workers: 16 | 126.8 | 117.5 | 1.08 |
| Throughput OpacityLayers, workers: 4 | 14.403 | 13.435 | 1.07 |
| UiFrame DirtyRegion | 0.179 | 0.169 | 1.06 |

**More than 5% slower than GDI+: 1**

| Test | SDM, ms | GDI+, ms | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush | 2.766 | 2.618 | 1.06 |

## B. On the graphics card

SDM with `GpuMode.Full`: the graphics card draws the whole picture. An application has to switch this mode on.

### B1. The 15 demos at 1920 x 1080

Milliseconds per frame, the median of 5 rounds' medians. On the graphics card:

| Demo | SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|
| FlowField | 2.40 | 68.09 | 0.04 |
| NeonWaveform | 8.33 | 37.45 | 0.22 |
| HyperWarp | 2.24 | 9.38 | 0.24 |
| LifeBloom | 3.10 | 12.04 | 0.26 |
| KaleidoPaint | 9.43 | 21.24 | 0.44 |
| SkiaAsteroids | 1.27 | 2.61 | 0.49 |
| SpiroHarmonograph | 10.87 | 18.76 | 0.58 |
| GravityWells | 1.44 | 2.11 | 0.68 |
| SkiaFlap | 1.51 | 2.11 | 0.72 |
| SkiaBreakout | 1.89 | 2.49 | 0.76 |
| SkiaSnake | 1.31 | 1.64 | 0.80 |
| SkiaTris | 1.59 | 1.90 | 0.84 |
| Skia2048 | 1.38 | 1.63 | 0.85 |
| SkiaPong | 0.97 | 1.07 | 0.91 |
| AuroraFireworks | 6.41 | 6.98 | 0.92 |
| **SDM faster / equal / slower** | | | **15 / 0 / 0** |

Both on the CPU:

| Demo | SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|
| AuroraFireworks | 10.79 | 40.10 | 0.27 |
| SkiaFlap | 2.18 | 5.48 | 0.40 |
| SkiaSnake | 6.21 | 13.60 | 0.46 |
| GravityWells | 4.26 | 8.60 | 0.50 |
| NeonWaveform | 39.63 | 74.98 | 0.53 |
| KaleidoPaint | 9.29 | 15.40 | 0.60 |
| LifeBloom | 27.02 | 44.21 | 0.61 |
| FlowField | 7.20 | 11.41 | 0.63 |
| SpiroHarmonograph | 29.00 | 42.88 | 0.68 |
| SkiaTris | 9.30 | 12.84 | 0.72 |
| SkiaBreakout | 7.89 | 10.03 | 0.79 |
| Skia2048 | 6.14 | 7.64 | 0.80 |
| HyperWarp | 16.14 | 18.59 | 0.87 |
| SkiaPong | 3.11 | 3.45 | 0.90 |
| SkiaAsteroids | 4.10 | 4.19 | 0.98 |
| **SDM faster / equal / slower** | | | **14 / 1 / 0** |

### B2. The drawing tests on the graphics card

"Kept" ends when the graphics card has finished the picture; "copied back" also copies the pixels into memory.

| SDM against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower | Geometric mean of SDM / other |
|---|---:|---:|---:|---:|---:|---:|
| SkiaSharp GPU, picture kept | 69 | **50** | 49 | 6 | 14 | 0.55 |
| - without the tests SkiaSharp draws differently | 66 | **50** | 49 | 6 | 11 | 0.52 |
| SkiaSharp GPU, picture copied back | 69 | **67** | 67 | 0 | 2 | 0.43 |
| - without the tests SkiaSharp draws differently | 66 | **66** | 66 | 0 | 0 | 0.42 |
| ProGPU, picture kept | 64 | **63** | 63 | 0 | 1 | 0.18 |
| ProGPU, picture copied back | 66 | **66** | 66 | 0 | 0 | 0.14 |

**Read these with care.** SDM keeps the coverage of filled paths and outlines that are drawn again in the same place, and these tests draw the same scene again and again. The first drawing of a shape is slower. NOTES.md of the Mac has times with a scene that moves in every frame.

SkiaSharp's short times on this graphics card jump between two levels, about 0.2 to 0.35 ms and 1.0 ms. Compared with SkiaSharp's fastest result of all runs, SDM is more than 5% faster in 40, within 5% in 7 and slower in 22 of the 69 tests (kept), and in 66, 1 and 2 (copied back).

**More than 5% slower than SkiaSharp GPU, picture kept: 14**

| Test | SDM, ms | SkiaSharp GPU, ms | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush | 0.705 | 0.260 | 2.71 |
| FillPolygon mississippi | 0.481 | 0.232 | 2.08 |
| DrawText Plain | 0.770 | 0.404 | 1.90 |
| DrawShapes EllipseStressTest | 1.608 | 0.847 | 1.90 |
| DrawShapes FillWithPattern | 0.520 | 0.281 | 1.85 |
| Processing Resize | 1.582 | 1.144 | 1.38 |
| FillPolygon all-states | 1.758 | 1.378 | 1.28 |
| DrawShapes FillRectangle | 1.315 | 1.156 | 1.14 |
| Throughput OpacityLayers, workers: 2 | 5.567 | 5.002 | 1.11 |
| UiFrame WindowFrameZoom-1.5 | 2.373 | 2.135 | 1.11 |
| UiFrame AnimationTick | 2.626 | 2.399 | 1.09 |
| UiFrame WindowFrame-1080p | 2.026 | 1.854 | 1.09 |
| UiFrame WindowFrameZoom-2.0 | 2.773 | 2.593 | 1.07 |
| Throughput OpacityLayers, workers: 1 | 3.532 | 3.332 | 1.06 |

**More than 5% slower than SkiaSharp GPU, picture copied back: 2**

| Test | SDM, ms | SkiaSharp GPU, ms | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush | 2.796 | 1.998 | 1.40 |
| Processing Resize | 1.700 | 1.407 | 1.21 |

**More than 5% slower than ProGPU, picture kept: 1**

| Test | SDM, ms | ProGPU, ms | SDM / other |
|---|---:|---:|---:|
| DrawText Decorated | 0.894 | 0.841 | 1.06 |

**More than 5% slower than ProGPU, picture copied back: none.**

ProGPU failed in FillPolygon all-states and DrawText Outlined, and with the picture kept also in FillPolygon mississippi and DrawText Plain. These are not counted.

# All results

Milliseconds per operation. An empty field: the library has no such test, or failed.

### On the CPU

| Test | SDM | SkiaSharp | GDI+ | Magick.NET | NetVips | MagicScaler |
|---|---:|---:|---:|---:|---:|---:|
| DrawShapes DrawBeziers | 3.278 | 8.251 | 8.310 |  |  |  |
| DrawShapes DrawPolygon | 0.604 | 1.729 | 1.442 |  |  |  |
| DrawShapes EllipseStressTest | 6.386 | 16.065 | 16.813 |  |  |  |
| DrawShapes FillPathGradientBrush | 2.766 | 0.969 | 2.618 |  |  |  |
| DrawShapes FillRectangle | 0.627 | 0.949 | 7.198 |  |  |  |
| DrawShapes FillWithPattern | 0.204 | 1.442 | 0.807 |  |  |  |
| DrawText Decorated | 0.379 | 0.688 | 1.970 |  |  |  |
| DrawText Outlined | 12.571 | 17.895 | 37.564 |  |  |  |
| DrawText Plain | 0.342 | 0.556 | 1.726 |  |  |  |
| DrawText RepeatedGlyphs | 0.341 | 0.574 | 1.251 |  |  |  |
| FillPolygon all-states | 17.036 | 22.515 | 25.016 |  |  |  |
| FillPolygon mississippi | 0.222 | 0.357 | 0.589 |  |  |  |
| FillPolygon utah | 0.230 | 0.263 | 0.656 |  |  |  |
| JpegDecode | 154.6 | 281.2 | 181.0 |  |  |  |
| JpegEncode adobergb-icc.jpg q100 | 9.852 | 25.804 | 9.882 |  |  |  |
| JpegEncode adobergb-icc.jpg q75 | 7.437 | 18.487 | 8.444 |  |  |  |
| JpegEncode adobergb-icc.jpg q90 | 8.450 | 20.567 | 8.928 |  |  |  |
| JpegEncode cmyk.jpg q100 | 13.331 | 39.359 | 24.949 |  |  |  |
| JpegEncode cmyk.jpg q75 | 7.903 | 20.273 | 22.752 |  |  |  |
| JpegEncode cmyk.jpg q90 | 9.755 | 23.821 | 22.600 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q100 | 70.009 | 188.5 | 145.0 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q75 | 46.885 | 118.5 | 134.4 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q90 | 55.374 | 143.9 | 137.5 |  |  |  |
| JpegEncode large.jpg q100 | 139.6 | 356.5 | 153.7 |  |  |  |
| JpegEncode large.jpg q75 | 89.552 | 226.2 | 134.4 |  |  |  |
| JpegEncode large.jpg q90 | 105.3 | 278.2 | 141.1 |  |  |  |
| JpegEncode mid-420-exif.jpg q100 | 16.836 | 42.686 | 16.540 |  |  |  |
| JpegEncode mid-420-exif.jpg q75 | 11.543 | 29.706 | 13.861 |  |  |  |
| JpegEncode mid-420-exif.jpg q90 | 13.083 | 33.597 | 14.591 |  |  |  |
| JpegEncode small-444.jpg q100 | 2.746 | 6.530 | 3.015 |  |  |  |
| JpegEncode small-444.jpg q75 | 1.531 | 3.771 | 2.560 |  |  |  |
| JpegEncode small-444.jpg q90 | 1.901 | 4.454 | 2.749 |  |  |  |
| JpegEncode ycck.jpg q100 | 11.304 | 29.471 | 20.368 |  |  |  |
| JpegEncode ycck.jpg q75 | 7.827 | 18.302 | 18.413 |  |  |  |
| JpegEncode ycck.jpg q90 | 8.654 | 21.557 | 19.124 |  |  |  |
| LargeImages Blur-1080p | 3.439 | 26.037 |  |  |  |  |
| LargeImages Blur-4K | 13.953 | 140.5 |  |  |  |  |
| LargeImages Enlarge-1080p | 5.585 | 38.167 | 17.673 |  |  |  |
| LargeImages Enlarge-4K | 24.853 | 153.7 | 70.286 |  |  |  |
| LargeImages Rotate-1080p | 7.033 | 38.631 | 96.553 |  |  |  |
| LargeImages Rotate-4K | 28.655 | 154.4 | 380.0 |  |  |  |
| LargeImages Shadow-1080p | 6.878 | 23.694 |  |  |  |  |
| LargeImages Shadow-4K | 28.776 | 120.6 |  |  |  |  |
| LoadResizeSave | 489.2 | 1023.0 | 1618.3 | 2508.7 | 550.3 | 969.4 |
| MapRender | 11.607 | 37.436 | 28.731 |  |  |  |
| Processing Crop | 0.117 | 0.723 | 9.039 | 4.461 | 0.700 |  |
| Processing Resize | 2.303 | 3.517 | 16.582 | 55.815 | 8.099 |  |
| Processing Rotate | 9.672 | 23.588 | 43.844 | 1639.0 | 59.110 |  |
| Processing Skew | 7.172 | 21.572 | 42.315 | 739.4 | 52.617 |  |
| Throughput DataGrid, workers: 1 | 2.647 | 3.494 | 11.450 |  |  |  |
| Throughput DrawScene, workers: 1 | 3.201 | 6.279 | 8.201 |  |  |  |
| Throughput Effects, workers: 1 | 4.595 | 8.360 | 59.861 |  |  |  |
| Throughput LoadResizeSave, workers: 1 | 31.352 | 64.458 | 72.687 |  |  |  |
| Throughput OpacityLayers, workers: 1 | 7.945 | 9.729 | 39.864 |  |  |  |
| Throughput WindowFrame, workers: 1 | 2.838 | 3.518 | 10.019 |  |  |  |
| Throughput WindowFrame4K, workers: 1 | 8.978 | 11.982 | 29.584 |  |  |  |
| Throughput WindowFrameZoom2, workers: 1 | 10.632 | 13.675 | 34.302 |  |  |  |
| Throughput DataGrid, workers: 16 | 30.139 | 205.4 | 238.4 |  |  |  |
| Throughput Effects, workers: 16 | 40.427 | 77.577 | 261.0 |  |  |  |
| Throughput OpacityLayers, workers: 16 | 61.529 | 47.149 | 563.3 |  |  |  |
| Throughput WindowFrame, workers: 16 | 32.731 | 62.285 | 188.3 |  |  |  |
| Throughput WindowFrame4K, workers: 16 | 110.4 | 108.0 | 507.7 |  |  |  |
| Throughput WindowFrameZoom2, workers: 16 | 126.8 | 117.5 | 591.8 |  |  |  |
| Throughput DataGrid, workers: 2 | 3.837 | 6.356 | 28.538 |  |  |  |
| Throughput DrawScene, workers: 2 | 3.215 | 6.415 | 18.422 |  |  |  |
| Throughput Effects, workers: 2 | 6.876 | 10.009 | 66.443 |  |  |  |
| Throughput LoadResizeSave, workers: 2 | 31.178 | 67.353 | 113.2 |  |  |  |
| Throughput OpacityLayers, workers: 2 | 9.841 | 11.030 | 74.419 |  |  |  |
| Throughput WindowFrame, workers: 2 | 3.913 | 4.473 | 22.869 |  |  |  |
| Throughput WindowFrame4K, workers: 2 | 13.364 | 13.254 | 61.873 |  |  |  |
| Throughput WindowFrameZoom2, workers: 2 | 15.735 | 15.319 | 72.744 |  |  |  |
| Throughput DataGrid, workers: 4 | 6.606 | 50.922 | 59.351 |  |  |  |
| Throughput DrawScene, workers: 4 | 3.320 | 6.815 | 38.083 |  |  |  |
| Throughput Effects, workers: 4 | 11.143 | 19.969 | 86.556 |  |  |  |
| Throughput LoadResizeSave, workers: 4 | 32.725 | 69.199 | 196.6 |  |  |  |
| Throughput OpacityLayers, workers: 4 | 14.403 | 13.435 | 140.7 |  |  |  |
| Throughput WindowFrame, workers: 4 | 7.938 | 13.860 | 46.640 |  |  |  |
| Throughput WindowFrame4K, workers: 4 | 26.344 | 25.744 | 125.0 |  |  |  |
| Throughput WindowFrameZoom2, workers: 4 | 30.367 | 25.929 | 145.6 |  |  |  |
| Throughput DataGrid, workers: 8 | 14.821 | 98.010 | 115.2 |  |  |  |
| Throughput Effects, workers: 8 | 20.762 | 37.759 | 141.9 |  |  |  |
| Throughput OpacityLayers, workers: 8 | 29.645 | 23.955 | 281.0 |  |  |  |
| Throughput WindowFrame, workers: 8 | 15.352 | 27.255 | 94.650 |  |  |  |
| Throughput WindowFrame4K, workers: 8 | 54.937 | 48.256 | 257.4 |  |  |  |
| Throughput WindowFrameZoom2, workers: 8 | 62.769 | 52.770 | 296.3 |  |  |  |
| UiFrame AnimationTick | 2.641 | 3.957 | 9.866 |  |  |  |
| UiFrame DataGrid | 2.535 | 3.339 | 11.281 |  |  |  |
| UiFrame DirtyRegion | 0.179 | 0.169 | 0.460 |  |  |  |
| UiFrame Effects | 4.428 | 8.128 | 59.512 |  |  |  |
| UiFrame OpacityLayers | 7.829 | 9.971 | 39.421 |  |  |  |
| UiFrame WindowFrame-1080p | 2.627 | 3.371 | 9.894 |  |  |  |
| UiFrame WindowFrame-4K | 8.548 | 10.962 | 29.325 |  |  |  |
| UiFrame WindowFrameZoom-1.25 | 4.302 | 6.031 | 14.653 |  |  |  |
| UiFrame WindowFrameZoom-1.5 | 6.059 | 8.101 | 20.604 |  |  |  |
| UiFrame WindowFrameZoom-2.0 | 10.187 | 12.104 | 34.113 |  |  |  |

### On the graphics card

| Test | SDM kept | SkiaSharp kept | ProGPU kept | SDM copied back | SkiaSharp copied back | ProGPU copied back |
|---|---:|---:|---:|---:|---:|---:|
| DrawShapes DrawBeziers | 0.845 | 13.941 | 1.300 | 1.286 | 15.924 | 6.025 |
| DrawShapes DrawPolygon | 0.447 | 2.581 | 1.281 | 0.817 | 4.028 | 6.008 |
| DrawShapes EllipseStressTest | 1.608 | 0.847 | 4.569 | 2.010 | 2.170 | 10.010 |
| DrawShapes FillPathGradientBrush | 0.705 | 0.260 | 1.173 | 2.796 | 1.998 | 6.314 |
| DrawShapes FillRectangle | 1.315 | 1.156 | 2.310 | 1.828 | 2.920 | 8.955 |
| DrawShapes FillWithPattern | 0.520 | 0.281 | 0.755 | 0.202 | 1.976 | 6.568 |
| DrawText Decorated | 0.894 | 1.118 | 0.841 | 1.229 | 2.067 | 6.930 |
| DrawText Outlined | 2.139 | 16.921 |  | 12.308 | 19.204 |  |
| DrawText Plain | 0.770 | 0.404 |  | 1.127 | 1.834 | 5.226 |
| DrawText RepeatedGlyphs | 0.823 | 1.044 | 1.238 | 1.177 | 2.585 | 6.630 |
| FillPolygon all-states | 1.758 | 1.378 |  | 45.598 | 112.5 |  |
| FillPolygon mississippi | 0.481 | 0.232 |  | 0.228 | 4.074 | 12.691 |
| FillPolygon utah | 0.463 | 0.988 | 1.958 | 0.230 | 4.048 | 10.629 |
| JpegDecode |  |  | 955.5 |  |  |  |
| JpegEncode adobergb-icc.jpg q100 |  |  | 59.265 |  |  |  |
| JpegEncode adobergb-icc.jpg q75 |  |  | 28.643 |  |  |  |
| JpegEncode adobergb-icc.jpg q90 |  |  | 31.668 |  |  |  |
| JpegEncode cmyk.jpg q100 |  |  | 82.062 |  |  |  |
| JpegEncode cmyk.jpg q75 |  |  | 32.700 |  |  |  |
| JpegEncode cmyk.jpg q90 |  |  | 37.849 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q100 |  |  | 453.1 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q75 |  |  | 202.8 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q90 |  |  | 229.3 |  |  |  |
| JpegEncode large.jpg q100 |  |  | 767.3 |  |  |  |
| JpegEncode large.jpg q75 |  |  | 367.3 |  |  |  |
| JpegEncode large.jpg q90 |  |  | 435.3 |  |  |  |
| JpegEncode mid-420-exif.jpg q100 |  |  | 98.680 |  |  |  |
| JpegEncode mid-420-exif.jpg q75 |  |  | 46.462 |  |  |  |
| JpegEncode mid-420-exif.jpg q90 |  |  | 52.974 |  |  |  |
| JpegEncode small-444.jpg q100 |  |  | 14.891 |  |  |  |
| JpegEncode small-444.jpg q75 |  |  | 6.140 |  |  |  |
| JpegEncode small-444.jpg q90 |  |  | 7.298 |  |  |  |
| JpegEncode ycck.jpg q100 |  |  | 67.231 |  |  |  |
| JpegEncode ycck.jpg q75 |  |  | 29.429 |  |  |  |
| JpegEncode ycck.jpg q90 |  |  | 33.547 |  |  |  |
| LargeImages Blur-1080p | 1.116 | 1.638 |  | 3.399 | 7.753 |  |
| LargeImages Blur-4K | 2.927 | 3.582 |  | 14.104 | 24.327 |  |
| LargeImages Enlarge-1080p | 1.031 | 1.958 | 5.877 | 3.257 | 6.897 | 28.193 |
| LargeImages Enlarge-4K | 3.033 | 5.714 | 21.018 | 12.508 | 23.528 | 94.333 |
| LargeImages Rotate-1080p | 1.004 | 1.881 | 5.787 | 3.177 | 7.371 | 30.586 |
| LargeImages Rotate-4K | 3.261 | 5.770 | 20.592 | 13.214 | 24.410 | 92.755 |
| LargeImages Shadow-1080p | 1.258 | 1.604 |  | 3.359 | 7.061 |  |
| LargeImages Shadow-4K | 2.740 | 3.327 |  | 12.018 | 23.034 |  |
| LoadResizeSave |  |  | 2428.5 |  |  |  |
| MapRender | 2.462 | 11.372 | 19.689 | 5.995 | 24.617 | 38.519 |
| Processing Crop | 0.117 | 1.076 | 15.366 | 0.113 | 3.157 | 16.683 |
| Processing Resize | 1.582 | 1.144 | 2.539 | 1.700 | 1.407 | 4.928 |
| Processing Rotate | 0.753 | 1.258 | 18.417 | 9.728 | 19.147 | 56.448 |
| Processing Skew | 0.766 | 1.231 | 15.542 | 8.088 | 14.797 | 44.722 |
| Throughput DataGrid, workers: 1 | 3.312 | 3.858 | 20.731 | 5.430 | 10.462 | 30.623 |
| Throughput DrawScene, workers: 1 | 0.992 | 4.146 | 2.460 | 1.446 | 5.148 | 7.561 |
| Throughput Effects, workers: 1 | 2.583 | 3.091 | 92.744 | 5.184 | 9.057 | 120.4 |
| Throughput LoadResizeSave, workers: 1 | 29.916 |  | 159.6 | 29.875 |  | 156.7 |
| Throughput OpacityLayers, workers: 1 | 3.532 | 3.332 | 128.7 | 6.816 | 9.773 | 141.9 |
| Throughput WindowFrame, workers: 1 | 2.154 | 2.590 | 3.998 | 4.551 | 8.198 | 27.401 |
| Throughput WindowFrame4K, workers: 1 | 2.465 | 3.072 | 6.082 | 12.417 | 26.453 | 59.730 |
| Throughput WindowFrameZoom2, workers: 1 | 2.818 | 2.689 | 7.670 | 13.236 | 26.940 | 61.871 |
| Throughput DataGrid, workers: 16 | 14.326 | 269.5 | 72.850 | 48.139 | 308.4 | 119.8 |
| Throughput Effects, workers: 16 | 23.678 | 83.423 | 449.0 | 56.560 | 114.3 | 424.7 |
| Throughput OpacityLayers, workers: 16 | 44.225 | 44.968 | 1848.3 | 83.365 | 94.148 | 2026.6 |
| Throughput WindowFrame, workers: 16 | 21.146 | 76.668 | 40.210 | 43.857 | 111.4 | 98.683 |
| Throughput WindowFrame4K, workers: 16 | 31.493 | 96.036 | 81.722 | 193.0 | 251.4 | 288.1 |
| Throughput WindowFrameZoom2, workers: 16 | 38.594 | 108.2 | 110.5 | 190.6 | 267.4 | 303.8 |
| Throughput DataGrid, workers: 2 | 4.713 | 11.329 | 13.167 | 8.287 | 25.498 | 42.003 |
| Throughput DrawScene, workers: 2 | 1.590 | 4.618 | 4.338 | 2.258 | 6.389 | 10.013 |
| Throughput Effects, workers: 2 | 4.082 | 5.199 | 118.8 | 9.081 | 12.298 | 137.5 |
| Throughput LoadResizeSave, workers: 2 | 30.741 |  | 175.0 | 31.437 |  | 175.6 |
| Throughput OpacityLayers, workers: 2 | 5.567 | 5.002 | 226.7 | 9.887 | 12.928 | 221.6 |
| Throughput WindowFrame, workers: 2 | 3.558 | 3.855 | 6.409 | 7.359 | 11.873 | 30.530 |
| Throughput WindowFrame4K, workers: 2 | 3.884 | 4.430 | 11.057 | 21.457 | 33.857 | 80.099 |
| Throughput WindowFrameZoom2, workers: 2 | 4.576 | 4.392 | 14.128 | 22.281 | 33.094 | 78.912 |
| Throughput DataGrid, workers: 4 | 4.843 | 65.050 | 25.788 | 13.650 | 69.947 | 53.855 |
| Throughput DrawScene, workers: 4 | 2.667 | 5.183 | 8.977 | 3.948 | 7.516 | 13.846 |
| Throughput Effects, workers: 4 | 7.409 | 23.610 | 166.8 | 15.371 | 33.888 | 187.7 |
| Throughput LoadResizeSave, workers: 4 | 32.534 |  | 215.7 | 32.897 |  | 230.5 |
| Throughput OpacityLayers, workers: 4 | 9.990 | 10.520 | 462.2 | 17.713 | 24.240 | 479.9 |
| Throughput WindowFrame, workers: 4 | 4.670 | 19.789 | 11.270 | 12.623 | 32.754 | 40.980 |
| Throughput WindowFrame4K, workers: 4 | 6.318 | 27.305 | 21.078 | 39.161 | 62.541 | 107.5 |
| Throughput WindowFrameZoom2, workers: 4 | 7.452 | 27.917 | 26.726 | 40.321 | 64.691 | 112.7 |
| Throughput DataGrid, workers: 8 | 7.593 | 136.2 | 46.154 | 24.390 | 149.0 | 67.501 |
| Throughput Effects, workers: 8 | 14.210 | 44.781 | 274.0 | 28.722 | 58.942 | 279.1 |
| Throughput OpacityLayers, workers: 8 | 19.976 | 22.656 | 936.8 | 33.359 | 41.879 | 997.3 |
| Throughput WindowFrame, workers: 8 | 8.097 | 41.723 | 22.789 | 22.620 | 56.809 | 59.218 |
| Throughput WindowFrame4K, workers: 8 | 11.042 | 50.989 | 42.654 | 75.348 | 124.2 | 174.9 |
| Throughput WindowFrameZoom2, workers: 8 | 13.917 | 57.481 | 56.056 | 76.452 | 133.6 | 183.0 |
| UiFrame AnimationTick | 2.626 | 2.399 | 22.610 | 4.532 | 7.628 | 30.287 |
| UiFrame DataGrid | 3.096 | 3.294 | 10.824 | 5.338 | 9.865 | 30.738 |
| UiFrame DirtyRegion | 0.646 | 0.841 | 1.434 | 0.183 | 6.896 | 22.271 |
| UiFrame Effects | 2.450 | 2.352 | 101.7 | 5.154 | 8.197 | 122.5 |
| UiFrame OpacityLayers | 3.422 | 3.297 | 130.3 | 6.750 | 9.413 | 133.0 |
| UiFrame WindowFrame-1080p | 2.026 | 1.854 | 3.735 | 4.523 | 7.460 | 27.557 |
| UiFrame WindowFrame-4K | 2.364 | 2.902 | 6.073 | 12.293 | 25.353 | 59.322 |
| UiFrame WindowFrameZoom-1.25 | 2.407 | 2.299 | 4.578 | 6.310 | 11.771 | 35.065 |
| UiFrame WindowFrameZoom-1.5 | 2.373 | 2.135 | 5.575 | 8.275 | 15.493 | 44.533 |
| UiFrame WindowFrameZoom-2.0 | 2.773 | 2.593 | 7.576 | 13.131 | 25.988 | 60.899 |
