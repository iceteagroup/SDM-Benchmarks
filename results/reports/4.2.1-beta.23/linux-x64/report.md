# SDM 4.2.1-beta.23 on Linux x64, CPU only, January 1, 2027

```
sdm:      IceTeaGroup.SystemDrawing-NT, on the CPU, measured with a build of commit 51cd9a5; the released 4.2.1-beta.23 (a64b23e) has the same library code
others:   SkiaSharp 4.154.0 and 3.119.1 (CPU, with SKGraphics.Init), Magick.NET 15.0.0, NetVips 3.2.0, MagicScaler 0.15.0; demos: SkiaSharp 4.159.0
machine:  cloud virtual machine, Intel Xeon @ 2.30 GHz (family 6, model 167), 4 virtual CPUs, 15 GB, x86_64, no GPU
runtime:  .NET 10.0.16 (every engine)
commit:   6dbfe41
```

Ratios are SDM time / other time: below 1, SDM is faster.

## The drawing tests

| SDM against | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower | Geometric mean of SDM / other |
|---|---:|---:|---:|---:|---:|---:|
| SkiaSharp 4.154.0 | 95 | **94** | 94 | 0 | 1 | 0.34 |
| - without the tests SkiaSharp draws differently | 88 | **88** | 88 | 0 | 0 | 0.33 |
| SkiaSharp 3.119.1, an older version | 95 | **83** | 79 | 8 | 8 | 0.62 |
| - without the tests SkiaSharp draws differently | 88 | **78** | 74 | 8 | 6 | 0.61 |
| Magick.NET 15.0.0 | 5 | **5** | 5 | 0 | 0 | 0.06 |
| NetVips 3.2.0 | 5 | **5** | 5 | 0 | 0 | 0.43 |
| MagicScaler 0.15.0 | 1 | **1** | 1 | 0 | 0 | 0.81 |

The tests SkiaSharp draws differently: DrawShapes FillPathGradientBrush and FillWithPattern, Processing Resize, LoadResizeSave, Throughput LoadResizeSave.

**SkiaSharp 4 is slow on Linux x64.** Its older version 3.119.1 is up to 5.7 times as fast on this machine, so much of SDM's lead over 4.154.0 comes from that. The comparison with 3.119.1 is the fairer one.

**More than 5% slower than SkiaSharp 4.154.0: 1**

| Test | SDM, ms | SkiaSharp 4.154.0, ms | SDM / other |
|---|---:|---:|---:|
| Processing Resize | 4.205 | 2.286 | 1.84 |

**More than 5% slower than SkiaSharp 3.119.1, an older version: 8**

| Test | SDM, ms | SkiaSharp 3.119.1, ms | SDM / other |
|---|---:|---:|---:|
| DrawShapes FillPathGradientBrush | 2.771 | 1.099 | 2.52 |
| Processing Resize | 4.205 | 1.778 | 2.37 |
| DrawText Outlined | 11.625 | 7.815 | 1.49 |
| UiFrame DirtyRegion | 0.139 | 0.099 | 1.41 |
| Throughput OpacityLayers, workers: 2 | 10.716 | 9.461 | 1.13 |
| Throughput OpacityLayers, workers: 1 | 9.386 | 8.555 | 1.10 |
| Throughput OpacityLayers, workers: 8 | 34.619 | 32.109 | 1.08 |
| Throughput OpacityLayers, workers: 4 | 16.066 | 15.046 | 1.07 |

## The 15 demos at 1920 x 1080, both on the CPU

Milliseconds per frame, the median of 5 rounds' medians. They ran with SkiaSharp 4.159.0 only, so the warning about SkiaSharp 4 applies here too.

| Demo | SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|
| GravityWells | 3.16 | 39.31 | 0.08 |
| SkiaFlap | 2.11 | 22.14 | 0.10 |
| Skia2048 | 4.07 | 40.54 | 0.10 |
| SkiaPong | 1.80 | 16.41 | 0.11 |
| HyperWarp | 9.68 | 75.93 | 0.13 |
| KaleidoPaint | 7.75 | 49.58 | 0.16 |
| AuroraFireworks | 14.62 | 92.50 | 0.16 |
| SkiaAsteroids | 2.88 | 17.56 | 0.16 |
| SpiroHarmonograph | 23.53 | 123.15 | 0.19 |
| SkiaSnake | 5.64 | 27.99 | 0.20 |
| LifeBloom | 24.84 | 113.65 | 0.22 |
| NeonWaveform | 44.18 | 169.66 | 0.26 |
| SkiaBreakout | 9.58 | 31.73 | 0.30 |
| SkiaTris | 7.95 | 26.21 | 0.30 |
| FlowField | 7.94 | 16.07 | 0.49 |
| **SDM faster / equal / slower** | | | **15 / 0 / 0** |

## Conditions

- The packages were built from commit 51cd9a5 and carried the version 4.2.1-pr37.1, before the release. The released 4.2.1-beta.23 (a64b23e) has the same library code.
- FillPolygon, DrawText, DrawShapes, UiFrame, Processing, LargeImages and Throughput ran three times for SDM and both SkiaSharps, the last time in reverse order, and the report has the medians. The other suites, and all of Magick.NET, NetVips and MagicScaler, ran once.
- The virtual machine varies: in a few cases (WindowFrameZoom2, LargeImages) two runs of the same build differ by up to about 40%.
- demos/ has the times of each round: engine, size, demo, mean, median and 95th percentile of the frame in ms.

# All results

Milliseconds per operation. An empty field: the library has no such test.

### On the CPU

| Test | SDM | SkiaSharp 4.154.0 | SkiaSharp 3.119.1 | Magick.NET | NetVips | MagicScaler |
|---|---:|---:|---:|---:|---:|---:|
| ComplexVector | 97.075 |  |  |  |  |  |
| DetectEdges |  |  |  | 126.7 | 14.134 |  |
| DrawShapes DrawBeziers | 2.955 | 20.552 | 4.692 |  |  |  |
| DrawShapes DrawPolygon | 0.567 | 4.209 | 1.069 |  |  |  |
| DrawShapes EllipseStressTest | 5.894 | 47.809 | 8.968 |  |  |  |
| DrawShapes FillPathGradientBrush | 2.771 | 4.000 | 1.099 |  |  |  |
| DrawShapes FillRectangle | 0.556 | 1.347 | 0.752 |  |  |  |
| DrawShapes FillWithPattern | 0.177 | 3.469 | 0.847 |  |  |  |
| DrawText Decorated | 0.311 | 1.810 | 0.364 |  |  |  |
| DrawText Outlined | 11.625 | 36.849 | 7.815 |  |  |  |
| DrawText Plain | 0.278 | 1.492 | 0.292 |  |  |  |
| DrawText RepeatedGlyphs | 0.269 | 1.553 | 0.273 |  |  |  |
| FillPolygon all-states | 26.929 | 53.477 | 29.956 |  |  |  |
| FillPolygon mississippi | 0.291 | 0.787 | 0.326 |  |  |  |
| FillPolygon utah | 0.319 | 0.599 | 0.311 |  |  |  |
| GaussianBlur |  | 38.808 |  | 845.4 | 14.580 |  |
| JpegDecode | 155.3 | 270.1 | 263.7 |  |  |  |
| JpegEncode adobergb-icc.jpg q100 | 11.110 | 26.581 | 27.684 |  |  |  |
| JpegEncode adobergb-icc.jpg q75 | 7.700 | 19.654 | 20.248 |  |  |  |
| JpegEncode adobergb-icc.jpg q90 | 8.928 | 21.832 | 22.748 |  |  |  |
| JpegEncode cmyk.jpg q100 | 14.250 | 39.441 | 44.941 |  |  |  |
| JpegEncode cmyk.jpg q75 | 8.411 | 20.539 | 26.375 |  |  |  |
| JpegEncode cmyk.jpg q90 | 10.082 | 23.195 | 28.465 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q100 | 74.725 | 189.6 | 211.9 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q75 | 48.828 | 120.3 | 140.2 |  |  |  |
| JpegEncode large-badrst-progressive.jpg q90 | 55.396 | 145.0 | 168.8 |  |  |  |
| JpegEncode large.jpg q100 | 152.9 | 378.0 | 405.1 |  |  |  |
| JpegEncode large.jpg q75 | 91.793 | 240.2 | 260.6 |  |  |  |
| JpegEncode large.jpg q90 | 116.6 | 301.7 | 317.5 |  |  |  |
| JpegEncode mid-420-exif.jpg q100 | 18.106 | 44.316 | 46.922 |  |  |  |
| JpegEncode mid-420-exif.jpg q75 | 12.508 | 32.381 | 31.498 |  |  |  |
| JpegEncode mid-420-exif.jpg q90 | 14.879 | 35.270 | 36.055 |  |  |  |
| JpegEncode small-444.jpg q100 | 2.889 | 6.924 | 7.692 |  |  |  |
| JpegEncode small-444.jpg q75 | 1.570 | 3.755 | 4.483 |  |  |  |
| JpegEncode small-444.jpg q90 | 2.057 | 4.613 | 5.359 |  |  |  |
| JpegEncode ycck.jpg q100 | 13.058 | 31.407 | 33.372 |  |  |  |
| JpegEncode ycck.jpg q75 | 7.711 | 19.948 | 21.055 |  |  |  |
| JpegEncode ycck.jpg q90 | 8.882 | 22.685 | 23.752 |  |  |  |
| LargeImages Blur-1080p | 5.114 | 50.119 | 26.638 |  |  |  |
| LargeImages Blur-4K | 21.265 | 214.3 | 167.5 |  |  |  |
| LargeImages Enlarge-1080p | 10.552 | 26.393 | 19.969 |  |  |  |
| LargeImages Enlarge-4K | 30.624 | 106.2 | 79.619 |  |  |  |
| LargeImages Rotate-1080p | 12.890 | 28.464 | 21.082 |  |  |  |
| LargeImages Rotate-4K | 61.848 | 115.4 | 85.170 |  |  |  |
| LargeImages Shadow-1080p | 8.253 | 35.648 | 25.499 |  |  |  |
| LargeImages Shadow-4K | 41.465 | 183.8 | 148.1 |  |  |  |
| LoadResizeSave | 278.8 | 681.4 | 623.9 | 1361.7 | 356.8 | 343.0 |
| MapRender | 12.965 | 73.293 | 27.117 |  |  |  |
| Processing Crop | 0.223 | 0.367 | 0.359 | 2.551 | 0.684 |  |
| Processing Resize | 4.205 | 2.286 | 1.778 | 48.014 | 7.652 |  |
| Processing Rotate | 16.879 | 34.260 | 16.224 | 706.1 | 49.384 |  |
| Processing Skew | 13.295 | 35.905 | 19.607 | 630.9 | 41.019 |  |
| Throughput DataGrid, workers: 1 | 3.158 | 8.645 | 3.015 |  |  |  |
| Throughput DrawScene, workers: 1 | 2.776 | 18.246 | 3.919 |  |  |  |
| Throughput Effects, workers: 1 | 4.915 | 15.180 | 8.972 |  |  |  |
| Throughput LoadResizeSave, workers: 1 | 30.221 | 54.327 | 53.307 |  |  |  |
| Throughput OpacityLayers, workers: 1 | 9.386 | 33.840 | 8.555 |  |  |  |
| Throughput WindowFrame, workers: 1 | 3.110 | 11.659 | 3.746 |  |  |  |
| Throughput WindowFrame4K, workers: 1 | 11.102 | 41.168 | 11.437 |  |  |  |
| Throughput WindowFrameZoom2, workers: 1 | 12.562 | 47.391 | 19.841 |  |  |  |
| Throughput DataGrid, workers: 16 | 27.820 | 64.288 | 39.284 |  |  |  |
| Throughput Effects, workers: 16 | 44.847 | 88.073 | 75.340 |  |  |  |
| Throughput OpacityLayers, workers: 16 | 63.649 | 167.0 | 67.813 |  |  |  |
| Throughput WindowFrame, workers: 16 | 32.573 | 66.106 | 37.106 |  |  |  |
| Throughput WindowFrame4K, workers: 16 | 105.6 | 195.1 | 127.2 |  |  |  |
| Throughput WindowFrameZoom2, workers: 16 | 117.9 | 224.3 | 138.8 |  |  |  |
| Throughput DataGrid, workers: 2 | 3.501 | 10.938 | 5.525 |  |  |  |
| Throughput DrawScene, workers: 2 | 3.093 | 18.737 | 4.353 |  |  |  |
| Throughput Effects, workers: 2 | 6.676 | 16.600 | 10.395 |  |  |  |
| Throughput LoadResizeSave, workers: 2 | 32.076 | 62.283 | 53.947 |  |  |  |
| Throughput OpacityLayers, workers: 2 | 10.716 | 37.071 | 9.461 |  |  |  |
| Throughput WindowFrame, workers: 2 | 3.746 | 12.657 | 4.531 |  |  |  |
| Throughput WindowFrame4K, workers: 2 | 15.743 | 44.422 | 23.830 |  |  |  |
| Throughput WindowFrameZoom2, workers: 2 | 19.278 | 49.094 | 29.602 |  |  |  |
| Throughput DataGrid, workers: 4 | 5.171 | 13.399 | 8.536 |  |  |  |
| Throughput DrawScene, workers: 4 | 5.101 | 22.346 | 6.545 |  |  |  |
| Throughput Effects, workers: 4 | 11.440 | 21.054 | 16.316 |  |  |  |
| Throughput LoadResizeSave, workers: 4 | 41.883 | 83.278 | 87.446 |  |  |  |
| Throughput OpacityLayers, workers: 4 | 16.066 | 40.360 | 15.046 |  |  |  |
| Throughput WindowFrame, workers: 4 | 5.293 | 15.067 | 5.770 |  |  |  |
| Throughput WindowFrame4K, workers: 4 | 27.182 | 51.471 | 32.618 |  |  |  |
| Throughput WindowFrameZoom2, workers: 4 | 28.593 | 57.297 | 37.542 |  |  |  |
| Throughput DataGrid, workers: 8 | 10.412 | 33.135 | 17.998 |  |  |  |
| Throughput Effects, workers: 8 | 23.459 | 45.926 | 35.796 |  |  |  |
| Throughput OpacityLayers, workers: 8 | 34.619 | 82.582 | 32.109 |  |  |  |
| Throughput WindowFrame, workers: 8 | 12.892 | 34.045 | 15.862 |  |  |  |
| Throughput WindowFrame4K, workers: 8 | 51.145 | 103.7 | 65.305 |  |  |  |
| Throughput WindowFrameZoom2, workers: 8 | 63.560 | 115.3 | 79.243 |  |  |  |
| UiFrame AnimationTick | 2.757 | 11.705 | 3.027 |  |  |  |
| UiFrame DataGrid | 2.484 | 8.025 | 3.026 |  |  |  |
| UiFrame DirtyRegion | 0.139 | 0.378 | 0.099 |  |  |  |
| UiFrame Effects | 4.739 | 14.280 | 8.140 |  |  |  |
| UiFrame OpacityLayers | 7.835 | 33.388 | 7.927 |  |  |  |
| UiFrame WindowFrame-1080p | 3.018 | 10.682 | 3.018 |  |  |  |
| UiFrame WindowFrame-4K | 8.186 | 39.829 | 9.579 |  |  |  |
| UiFrame WindowFrameZoom-1.25 | 3.870 | 18.693 | 5.113 |  |  |  |
| UiFrame WindowFrameZoom-1.5 | 5.176 | 26.512 | 7.627 |  |  |  |
| UiFrame WindowFrameZoom-2.0 | 10.533 | 45.470 | 13.239 |  |  |  |
