# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-mac.3, an UNRELEASED local build of System.Drawing.Managed commit ec64e050befca41496349eb9ad6280e57028e194; SDM new = GPU off, SDM GPU = GPU on Auto; Ready: Apple M1 (Metal)
skiagpu:  SkiaSharp 4.154.0, Ganesh; GPU: Apple M1 (Metal)
progpu:   ProGPU.System.Drawing.Common 0.1.0-preview.73+9e5e8055947688edf39dc86d6a3ad93f5db9649f; GPU: Apple M1 (Metal)
others:   SkiaSharp 4.154.0 (CPU), Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0 (failed: its JPEG codec has no macOS build)
machine:  Mac mini (Macmini9,1), Apple M1, 8 CPU cores (4 performance + 4 efficiency), 8-core GPU, 16 GB
os:       macOS 27.2.1 (26B131), Arm64
runtime:  .NET 10.0.5 (every engine)
commit:   a4ba4d331fa809de26f1e53848743d9511d5833a (SDM-Benchmarks)
time:     main run 2026-12-28 08:20:21 to 08:51:34 EST; repeats 08:52:12 to 09:16:24 EST, same day
```

## Summary

**SDM here is an unreleased local build** (4.2.1-mac.3). No NuGet package contains these speeds yet.

Ratios in this section are SDM time / other library's time, so **below 1 means SDM is faster**. (The tables below it show the inverse: other library / SDM.)

| Comparison | Cases | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---:|---:|---:|---:|---:|
| SDM CPU against SkiaSharp CPU, all cases | 95 | 84 | 78 | 8 | 9 |
| - without the 7 cases SkiaSharp draws differently | 88 | 78 | 72 | 8 | 8 |
| - all cases without the 6 Effects cases | 89 | 78 | 72 | 8 | 9 |
| SDM CPU against SkiaSharp GPU, picture copied back to memory | 69 | 57 | 55 | 2 | 12 |
| SDM CPU against SkiaSharp GPU, picture stays on the GPU | 69 | 40 | 40 | 0 | 29 |
| SDM GPU mode against SkiaSharp GPU, picture copied back to memory | 55 | 45 | 44 | 2 | 9 |
| SDM GPU mode against SkiaSharp GPU, picture stays on the GPU | 55 | 30 | 30 | 0 | 25 |

"SDM GPU" is Auto mode: SDM used the GPU in 2 of its 59 cases (LargeImages Rotate-1080p and Rotate-4K) and the CPU in the rest.

### Where SDM is slower

Against SkiaSharp on the CPU (11 cases, SDM on the CPU):

| Case | SDM, ms | SkiaSharp, ms | Ratio |
|---|---:|---:|---:|
| JpegDecode | 128.4 | 108.8 | 1.18 |
| JpegEncode ycck.jpg, q75 | 7.387 | 6.573 | 1.12 |
| DrawShapes FillPathGradientBrush | 1.741 | 1.568 | 1.11 |
| FillPolygon utah | 0.148 | 0.1337 | 1.11 |
| UiFrame DirtyRegion | 0.1012 | 0.09367 | 1.08 |
| UiFrame DataGrid | 1.562 | 1.465 | 1.07 |
| Throughput x1, DataGrid | 1.579 | 1.485 | 1.06 |
| JpegEncode small-444.jpg, q75 | 1.617 | 1.524 | 1.06 |
| JpegEncode large.jpg, q75 | 83.85 | 79.69 | 1.05 |
| JpegEncode adobergb-icc.jpg, q75 | 6.704 | 6.402 | 1.05 |
| JpegEncode mid-420-exif.jpg, q75 | 10.59 | 10.49 | 1.01 |

Against SkiaSharp on the GPU, picture copied back to memory (12 cases, SDM on the CPU):

| Case | SDM, ms | SkiaSharp, ms | Ratio |
|---|---:|---:|---:|
| LargeImages Rotate-4K | 32.39 | 8.046 | 4.03 |
| LargeImages Shadow-4K | 22.29 | 6.873 | 3.24 |
| LargeImages Blur-4K | 18.25 | 6.157 | 2.96 |
| LargeImages Rotate-1080p | 8.308 | 3.066 | 2.71 |
| DrawShapes EllipseStressTest | 4.282 | 2.385 | 1.80 |
| LargeImages Shadow-1080p | 4.901 | 2.73 | 1.79 |
| DrawShapes FillPathGradientBrush | 1.741 | 1.026 | 1.70 |
| Processing Resize | 1.965 | 1.202 | 1.63 |
| LargeImages Blur-1080p | 3.804 | 2.632 | 1.45 |
| DrawText Outlined | 6.753 | 5.084 | 1.33 |
| LargeImages Enlarge-4K | 10.48 | 8.258 | 1.27 |
| Processing Rotate | 3.987 | 3.765 | 1.06 |

Against SkiaSharp on the GPU, picture stays on the GPU (29 cases, SDM on the CPU):

| Case | SDM, ms | SkiaSharp, ms | Ratio |
|---|---:|---:|---:|
| LargeImages Rotate-4K | 32.39 | 3.649 | 8.88 |
| LargeImages Blur-4K | 18.25 | 2.633 | 6.93 |
| LargeImages Shadow-4K | 22.29 | 3.476 | 6.41 |
| LargeImages Rotate-1080p | 8.308 | 1.453 | 5.72 |
| Processing Rotate | 3.987 | 0.8558 | 4.66 |
| Processing Skew | 3.317 | 0.9204 | 3.60 |
| LargeImages Enlarge-4K | 10.48 | 3.382 | 3.10 |
| LargeImages Shadow-1080p | 4.901 | 1.656 | 2.96 |
| DrawShapes FillPathGradientBrush | 1.741 | 0.6216 | 2.80 |
| Processing Resize | 1.965 | 0.7291 | 2.69 |
| LargeImages Blur-1080p | 3.804 | 1.414 | 2.69 |
| FillPolygon all-states | 9.016 | 3.512 | 2.57 |
| DrawShapes EllipseStressTest | 4.282 | 1.791 | 2.39 |
| LargeImages Enlarge-1080p | 2.934 | 1.434 | 2.05 |
| Throughput x16, WindowFrameZoom2 | 59.44 | 32.45 | 1.83 |
| Throughput x16, WindowFrame4K | 49.95 | 29.03 | 1.72 |
| UiFrame WindowFrameZoom-2.0 | 5.389 | 3.249 | 1.66 |
| Throughput x8, WindowFrameZoom2 | 29.35 | 18.07 | 1.62 |
| Throughput x1, WindowFrameZoom2 | 5.233 | 3.353 | 1.56 |
| Throughput x8, WindowFrame4K | 23.62 | 15.73 | 1.50 |
| Throughput x2, WindowFrameZoom2 | 7.467 | 5.065 | 1.47 |
| Throughput x4, WindowFrame4K | 12.55 | 8.637 | 1.45 |
| DrawText Outlined | 6.753 | 4.79 | 1.41 |
| Throughput x1, WindowFrame4K | 4.029 | 2.892 | 1.39 |
| Throughput x4, WindowFrameZoom2 | 13.23 | 9.712 | 1.36 |
| UiFrame WindowFrame-4K | 4.071 | 3.119 | 1.31 |
| Throughput x2, WindowFrame4K | 5.606 | 4.359 | 1.29 |
| Throughput x1, OpacityLayers | 4.692 | 3.841 | 1.22 |
| UiFrame WindowFrameZoom-1.5 | 3.102 | 2.746 | 1.13 |

### Cases where SkiaSharp draws something different

- **DrawShapes FillPathGradientBrush:** SkiaSharp has no path gradient, so it draws a substitute.
- **DrawShapes FillWithPattern:** SDM softens the hatch as GDI+ does; SkiaSharp draws it crisp.
- **Processing Resize:** SkiaSharp skips pixels when it reduces the image, so fine detail is jagged.
- **LoadResizeSave, and Throughput LoadResizeSave with 1, 2 and 4 workers:** the same, and stronger.

The two DrawShapes differences are visible in this round's pictures. The benchmark saves no SkiaSharp picture for the resizing cases, so those were seen with the same code on Linux, not on this Mac.

The 6 Effects cases (UiFrame, and Throughput with 1 to 16 workers) use each library's own blur; see the note at UiFrame Effects. They stay in the counts unless a row says otherwise.

### Run conditions

- 38 close or noisy cases were run three times on every engine, and the report uses the median ([repeats.md](repeats.md)). All other values come from one run.
- **SkiaSharp's GPU times vary a lot on this Mac:** in the repeated cases, the slowest of the three runs was typically 17% slower than the fastest, and up to 2.3 times as slow (2.7 times with readback). Read those ratios as rough.
- The Mac had background work throughout. See [NOTES.md](NOTES.md).

## Overview

| Suite | Case | SDM new | SDM GPU | ProGPU | ProGPU Readback | SkiaSharp | SkiaSharp GPU | SkiaSharp GPU Readback | Magick | NetVips | MagicScaler |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| LoadResizeSave | - | 379 ms | 370 ms (0.98x) | 1.70 s (4.49x) |  | 457 ms (1.21x) |  |  | 1.82 s (4.81x) | 406 ms (1.07x) | failed |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 9.4 ms |  | 49.5 ms (5.28x) |  | 11.0 ms (1.17x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 6.7 ms |  | 24.3 ms (3.63x) |  | 6.4 ms (0.96x) |  |  |  |  |  |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 7.7 ms |  | 27.0 ms (3.51x) |  | 8.1 ms (1.05x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 12.6 ms |  | 71.6 ms (5.68x) |  | 18.6 ms (1.48x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 7.5 ms |  | 29.2 ms (3.88x) |  | 7.9 ms (1.05x) |  |  |  |  |  |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 9.1 ms |  | 32.8 ms (3.59x) |  | 10.3 ms (1.12x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 63.5 ms |  | 396 ms (6.23x) |  | 83.4 ms (1.31x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 43.3 ms |  | 169 ms (3.91x) |  | 44.0 ms (1.02x) |  |  |  |  |  |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 51.1 ms |  | 197 ms (3.85x) |  | 60.1 ms (1.17x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=100 | 128 ms |  | 665 ms (5.20x) |  | 155 ms (1.21x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=75 | 83.8 ms |  | 322 ms (3.84x) |  | 79.7 ms (0.95x) |  |  |  |  |  |
| JpegEncode | Image=large.jpg, Quality=90 | 102 ms |  | 377 ms (3.71x) |  | 111 ms (1.09x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 15.7 ms |  | 82.1 ms (5.24x) |  | 18.2 ms (1.16x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 10.6 ms |  | 41.1 ms (3.88x) |  | 10.5 ms (0.99x) |  |  |  |  |  |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 12.5 ms |  | 45.8 ms (3.68x) |  | 13.0 ms (1.04x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.6 ms |  | 12.9 ms (4.99x) |  | 3.3 ms (1.27x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.6 ms |  | 5.4 ms (3.34x) |  | 1.5 ms (0.94x) |  |  |  |  |  |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.8 ms |  | 6.3 ms (3.52x) |  | 2.0 ms (1.13x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=100 | 10.8 ms |  | 56.9 ms (5.28x) |  | 13.0 ms (1.21x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=75 | 7.4 ms |  | 26.0 ms (3.51x) |  | 6.6 ms (0.89x) |  |  |  |  |  |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.7 ms |  | 28.9 ms (3.76x) |  | 8.1 ms (1.05x) |  |  |  |  |  |
| JpegDecode | - | 128 ms |  | 646 ms (5.03x) |  | 109 ms (0.85x) |  |  |  |  |  |
| FillPolygon | Case=all-states | 9.0 ms |  | 12.2 ms (1.35x) | 129 ms (14.35x) | 15.1 ms (1.67x) | 3.5 ms (0.39x) | 40.1 ms (4.45x) |  |  |  |
| FillPolygon | Case=mississippi | 144 us |  | 1.5 ms (10.65x) | 4.5 ms (31.15x) | 170 us (1.19x) | 593 us (4.13x) | 1.0 ms (7.07x) |  |  |  |
| FillPolygon | Case=utah | 148 us |  | 1.6 ms (10.51x) | 4.6 ms (31.02x) | 134 us (0.90x) | 546 us (3.69x) | 1.4 ms (9.52x) |  |  |  |
| DrawText | Case=Decorated | 206 us |  | 2.1 ms (10.29x) | 2.9 ms (14.11x) | 238 us (1.15x) | 447 us (2.17x) | 1.6 ms (7.60x) |  |  |  |
| DrawText | Case=Outlined | 6.8 ms |  | 16.9 ms (2.51x) | 17.3 ms (2.56x) | 8.2 ms (1.22x) | 4.8 ms (0.71x) | 5.1 ms (0.75x) |  |  |  |
| DrawText | Case=Plain | 185 us |  | 2.0 ms (10.67x) | 2.6 ms (14.06x) | 190 us (1.03x) | 869 us (4.69x) | 831 us (4.48x) |  |  |  |
| DrawText | Case=RepeatedGlyphs | 182 us |  | 1.9 ms (10.43x) | 2.6 ms (14.48x) | 182 us (1.00x) | 973 us (5.35x) | 1.4 ms (7.69x) |  |  |  |
| DrawShapes | Case=DrawBeziers | 2.2 ms |  | 1.8 ms (0.80x) | 2.3 ms (1.04x) | 2.6 ms (1.16x) | 6.2 ms (2.78x) | 6.6 ms (2.94x) |  |  |  |
| DrawShapes | Case=DrawPolygon | 486 us |  | 1.9 ms (3.94x) | 2.3 ms (4.68x) | 607 us (1.25x) | 1.5 ms (3.05x) | 2.1 ms (4.39x) |  |  |  |
| DrawShapes | Case=EllipseStressTest | 4.3 ms |  | 7.6 ms (1.78x) | 7.2 ms (1.68x) | 6.9 ms (1.62x) | 1.8 ms (0.42x) | 2.4 ms (0.56x) |  |  |  |
| DrawShapes | Case=FillPathGradientBrush | 1.7 ms |  | 1.5 ms (0.86x) | 2.7 ms (1.55x) | 1.6 ms (0.90x) | 622 us (0.36x) | 1.0 ms (0.59x) |  |  |  |
| DrawShapes | Case=FillRectangle | 467 us |  | 2.7 ms (5.79x) | 3.5 ms (7.43x) | 553 us (1.18x) | 2.2 ms (4.70x) | 2.2 ms (4.72x) |  |  |  |
| DrawShapes | Case=FillWithPattern | 125 us |  | 1.5 ms (11.63x) | 2.6 ms (20.94x) | 358 us (2.86x) | 619 us (4.94x) | 1.2 ms (9.50x) |  |  |  |
| MapRender | - | 7.7 ms |  | 10.4 ms (1.37x) | 19.5 ms (2.54x) | 20.9 ms (2.73x) | 8.5 ms (1.11x) | 10.2 ms (1.33x) |  |  |  |
| UiFrame | Case=AnimationTick | 1.5 ms | 1.5 ms (0.99x) | 7.4 ms (4.78x) | 16.6 ms (10.74x) | 2.9 ms (1.86x) | 1.8 ms (1.16x) | 2.5 ms (1.62x) |  |  |  |
| UiFrame | Case=DataGrid | 1.6 ms | 1.6 ms (1.00x) | 6.1 ms (3.90x) | 13.1 ms (8.40x) | 1.5 ms (0.94x) | 2.9 ms (1.85x) | 3.0 ms (1.92x) |  |  |  |
| UiFrame | Case=DirtyRegion | 101 us | 99.7 us (0.99x) | 2.0 ms (19.69x) | 8.7 ms (86.10x) | 93.7 us (0.93x) | 640 us (6.32x) | 1.3 ms (12.96x) |  |  |  |
| UiFrame | Case=Effects | 2.7 ms | 2.7 ms (1.00x) | 36.5 ms (13.67x) | 46.6 ms (17.46x) | 13.9 ms (5.22x) | 2.9 ms (1.10x) | 3.8 ms (1.41x) |  |  |  |
| UiFrame | Case=OpacityLayers | 4.7 ms | 4.6 ms (0.98x) | 38.1 ms (8.18x) | 44.9 ms (9.64x) | 5.5 ms (1.18x) | 6.3 ms (1.35x) | 6.0 ms (1.29x) |  |  |  |
| UiFrame | Case=WindowFrame-1080p | 1.5 ms | 1.5 ms (0.99x) | 4.9 ms (3.32x) | 10.5 ms (7.14x) | 2.9 ms (1.98x) | 2.3 ms (1.60x) | 2.6 ms (1.79x) |  |  |  |
| UiFrame | Case=WindowFrame-4K | 4.1 ms | 4.1 ms (0.99x) | 7.5 ms (1.85x) | 34.0 ms (8.35x) | 11.0 ms (2.69x) | 3.1 ms (0.77x) | 5.7 ms (1.41x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 2.2 ms | 2.2 ms (1.00x) | 6.2 ms (2.82x) | 15.3 ms (6.94x) | 4.8 ms (2.15x) | 2.6 ms (1.16x) | 3.3 ms (1.48x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 3.1 ms | 3.1 ms (1.00x) | 7.7 ms (2.48x) | 21.2 ms (6.83x) | 6.8 ms (2.18x) | 2.7 ms (0.89x) | 3.9 ms (1.26x) |  |  |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 5.4 ms | 5.3 ms (0.99x) | 9.4 ms (1.74x) | 36.5 ms (6.77x) | 12.5 ms (2.32x) | 3.2 ms (0.60x) | 6.0 ms (1.11x) |  |  |  |
| ComplexVector | - | 60.9 ms |  |  |  |  |  |  |  |  |  |
| Processing | Case=Crop | 73.6 us | 73.7 us (1.00x) | 7.9 ms (107.21x) | 8.1 ms (109.56x) | 254 us (3.45x) | 506 us (6.87x) | 995 us (13.52x) | 2.9 ms (39.53x) | 199 us (2.70x) |  |
| Processing | Case=Resize | 2.0 ms | 2.2 ms (1.14x) | 4.0 ms (2.02x) | 2.2 ms (1.12x) | 2.6 ms (1.30x) | 729 us (0.37x) | 1.2 ms (0.61x) | 33.2 ms (16.91x) | 5.6 ms (2.85x) |  |
| Processing | Case=Rotate | 4.0 ms | 4.0 ms (1.00x) | 8.7 ms (2.19x) | 29.1 ms (7.29x) | 8.9 ms (2.23x) | 856 us (0.21x) | 3.8 ms (0.94x) | 589 ms (147.65x) | 28.2 ms (7.06x) |  |
| Processing | Case=Skew | 3.3 ms | 3.4 ms (1.02x) | 6.6 ms (1.98x) | 22.5 ms (6.78x) | 7.6 ms (2.28x) | 920 us (0.28x) | 3.4 ms (1.01x) | 588 ms (177.15x) | 25.4 ms (7.67x) |  |
| LargeImages | Case=Blur-1080p | 3.8 ms | 3.8 ms (0.99x) |  |  | 49.8 ms (13.09x) | 1.4 ms (0.37x) | 2.6 ms (0.69x) |  |  |  |
| LargeImages | Case=Blur-4K | 18.2 ms | 18.3 ms (1.01x) |  |  | 201 ms (11.00x) | 2.6 ms (0.14x) | 6.2 ms (0.34x) |  |  |  |
| LargeImages | Case=Enlarge-1080p | 2.9 ms | 2.9 ms (0.99x) | 8.0 ms (2.72x) | 16.1 ms (5.50x) | 31.2 ms (10.65x) | 1.4 ms (0.49x) | 3.0 ms (1.04x) |  |  |  |
| LargeImages | Case=Enlarge-4K | 10.5 ms | 10.7 ms (1.02x) | 25.9 ms (2.47x) | 54.4 ms (5.19x) | 127 ms (12.11x) | 3.4 ms (0.32x) | 8.3 ms (0.79x) |  |  |  |
| LargeImages | Case=Rotate-1080p | 8.3 ms | 8.3 ms (0.99x) | 6.9 ms (0.84x) | 15.9 ms (1.91x) | 30.1 ms (3.63x) | 1.5 ms (0.17x) | 3.1 ms (0.37x) |  |  |  |
| LargeImages | Case=Rotate-4K | 32.4 ms | 22.1 ms (0.68x) | 24.6 ms (0.76x) | 53.1 ms (1.64x) | 122 ms (3.76x) | 3.6 ms (0.11x) | 8.0 ms (0.25x) |  |  |  |
| LargeImages | Case=Shadow-1080p | 4.9 ms | 4.9 ms (1.01x) |  |  | 44.3 ms (9.04x) | 1.7 ms (0.34x) | 2.7 ms (0.56x) |  |  |  |
| LargeImages | Case=Shadow-4K | 22.3 ms | 22.3 ms (1.00x) |  |  | 184 ms (8.23x) | 3.5 ms (0.16x) | 6.9 ms (0.31x) |  |  |  |
| GaussianBlur | - |  |  |  |  | 61.9 ms |  |  | 882 ms | 14.5 ms |  |
| DetectEdges | - |  |  |  |  |  |  |  | 103 ms | 10.9 ms |  |
| Throughput | Workers=1, Workload=DataGrid | 1.6 ms | 1.6 ms (1.00x) | 6.3 ms (4.00x) | 13.1 ms (8.32x) | 1.5 ms (0.94x) | 2.0 ms (1.26x) | 3.0 ms (1.93x) |  |  |  |
| Throughput | Workers=1, Workload=DrawScene | 1.9 ms | 1.9 ms (1.01x) | 3.9 ms (2.04x) | 3.8 ms (1.99x) | 3.0 ms (1.55x) | 2.2 ms (1.15x) | 2.6 ms (1.33x) |  |  |  |
| Throughput | Workers=1, Workload=Effects | 2.8 ms | 2.7 ms (1.00x) | 37.1 ms (13.51x) | 47.2 ms (17.15x) | 13.9 ms (5.07x) | 3.1 ms (1.14x) | 3.1 ms (1.14x) |  |  |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 24.0 ms | 24.2 ms (1.00x) | 114 ms (4.76x) | 115 ms (4.80x) | 26.1 ms (1.08x) |  |  |  |  |  |
| Throughput | Workers=1, Workload=OpacityLayers | 4.7 ms | 5.1 ms (1.09x) | 38.2 ms (8.15x) | 45.1 ms (9.60x) | 5.5 ms (1.18x) | 3.8 ms (0.82x) | 7.3 ms (1.56x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame | 1.4 ms | 1.5 ms (1.01x) | 4.9 ms (3.42x) | 10.9 ms (7.56x) | 2.9 ms (2.00x) | 2.4 ms (1.65x) | 2.7 ms (1.87x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 4.0 ms | 4.2 ms (1.03x) | 7.6 ms (1.88x) | 34.4 ms (8.55x) | 11.1 ms (2.76x) | 2.9 ms (0.72x) | 5.8 ms (1.45x) |  |  |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 5.2 ms | 5.5 ms (1.05x) | 9.9 ms (1.90x) | 36.7 ms (7.02x) | 12.7 ms (2.42x) | 3.4 ms (0.64x) | 6.1 ms (1.17x) |  |  |  |
| Throughput | Workers=16, Workload=DataGrid | 13.6 ms | 14.1 ms (1.04x) | 61.3 ms (4.51x) | 90.6 ms (6.65x) | 67.1 ms (4.93x) | 75.8 ms (5.57x) | 88.9 ms (6.53x) |  |  |  |
| Throughput | Workers=16, Workload=Effects | 23.5 ms | 24.7 ms (1.05x) | 163 ms (6.94x) | 200 ms (8.50x) | 69.2 ms (2.94x) | 32.2 ms (1.37x) | 38.4 ms (1.63x) |  |  |  |
| Throughput | Workers=16, Workload=OpacityLayers | 30.1 ms | 30.4 ms (1.01x) | 539 ms (17.94x) | 530 ms (17.62x) | 37.6 ms (1.25x) | 51.3 ms (1.71x) | 56.0 ms (1.86x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame | 15.5 ms | 15.7 ms (1.01x) | 44.1 ms (2.84x) | 50.4 ms (3.25x) | 33.3 ms (2.15x) | 20.8 ms (1.34x) | 33.5 ms (2.16x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 50.0 ms | 49.7 ms (0.99x) | 83.1 ms (1.66x) | 157 ms (3.15x) | 81.7 ms (1.64x) | 29.0 ms (0.58x) | 79.2 ms (1.59x) |  |  |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 59.4 ms | 60.2 ms (1.01x) | 73.9 ms (1.24x) | 140 ms (2.36x) | 94.9 ms (1.60x) | 32.5 ms (0.55x) | 79.9 ms (1.34x) |  |  |  |
| Throughput | Workers=2, Workload=DataGrid | 1.8 ms | 1.9 ms (1.04x) | 9.6 ms (5.27x) | 19.3 ms (10.55x) | 3.9 ms (2.12x) | 5.1 ms (2.79x) | 7.4 ms (4.04x) |  |  |  |
| Throughput | Workers=2, Workload=DrawScene | 2.0 ms | 2.0 ms (1.00x) | 6.5 ms (3.24x) | 5.4 ms (2.72x) | 3.1 ms (1.57x) | 3.1 ms (1.53x) | 3.3 ms (1.65x) |  |  |  |
| Throughput | Workers=2, Workload=Effects | 4.4 ms | 4.3 ms (0.99x) | 44.2 ms (10.16x) | 52.3 ms (12.03x) | 15.4 ms (3.53x) | 5.2 ms (1.20x) | 5.2 ms (1.18x) |  |  |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 25.0 ms | 25.1 ms (1.00x) | 124 ms (4.96x) | 124 ms (4.95x) | 28.2 ms (1.13x) |  |  |  |  |  |
| Throughput | Workers=2, Workload=OpacityLayers | 5.9 ms | 6.1 ms (1.02x) | 71.4 ms (12.03x) | 76.6 ms (12.91x) | 6.8 ms (1.15x) | 10.4 ms (1.75x) | 12.0 ms (2.03x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame | 1.7 ms | 1.8 ms (1.04x) | 6.7 ms (3.94x) | 13.2 ms (7.73x) | 3.6 ms (2.10x) | 2.8 ms (1.62x) | 4.0 ms (2.33x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 5.6 ms | 5.8 ms (1.03x) | 12.5 ms (2.24x) | 40.5 ms (7.22x) | 14.2 ms (2.53x) | 4.4 ms (0.78x) | 10.7 ms (1.91x) |  |  |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 7.5 ms | 7.7 ms (1.03x) | 15.5 ms (2.07x) | 43.8 ms (5.86x) | 16.4 ms (2.19x) | 5.1 ms (0.68x) | 11.1 ms (1.48x) |  |  |  |
| Throughput | Workers=4, Workload=DataGrid | 3.0 ms | 3.1 ms (1.04x) | 16.3 ms (5.44x) | 27.9 ms (9.30x) | 16.4 ms (5.47x) | 19.3 ms (6.41x) | 21.9 ms (7.29x) |  |  |  |
| Throughput | Workers=4, Workload=DrawScene | 2.1 ms | 2.1 ms (1.01x) | 12.2 ms (5.75x) | 8.2 ms (3.88x) | 3.4 ms (1.60x) | 3.9 ms (1.85x) | 4.0 ms (1.90x) |  |  |  |
| Throughput | Workers=4, Workload=Effects | 6.5 ms | 6.7 ms (1.03x) | 55.4 ms (8.56x) | 65.1 ms (10.06x) | 19.8 ms (3.06x) | 8.6 ms (1.33x) | 11.2 ms (1.73x) |  |  |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 26.5 ms | 26.6 ms (1.01x) | 143 ms (5.40x) | 142 ms (5.36x) | 30.5 ms (1.15x) |  |  |  |  |  |
| Throughput | Workers=4, Workload=OpacityLayers | 8.0 ms | 9.9 ms (1.24x) | 137 ms (17.22x) | 140 ms (17.59x) | 9.8 ms (1.23x) | 13.8 ms (1.73x) | 15.7 ms (1.97x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame | 3.2 ms | 3.4 ms (1.06x) | 12.3 ms (3.88x) | 17.8 ms (5.63x) | 7.8 ms (2.45x) | 5.6 ms (1.78x) | 8.6 ms (2.70x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 12.5 ms | 11.1 ms (0.89x) | 22.8 ms (1.82x) | 49.5 ms (3.95x) | 21.1 ms (1.68x) | 8.6 ms (0.69x) | 20.6 ms (1.64x) |  |  |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 13.2 ms | 15.7 ms (1.19x) | 27.0 ms (2.04x) | 53.3 ms (4.03x) | 23.8 ms (1.80x) | 9.7 ms (0.73x) | 21.1 ms (1.59x) |  |  |  |
| Throughput | Workers=8, Workload=DataGrid | 6.9 ms | 7.6 ms (1.10x) | 29.5 ms (4.28x) | 49.5 ms (7.19x) | 32.8 ms (4.76x) | 37.8 ms (5.49x) | 43.2 ms (6.27x) |  |  |  |
| Throughput | Workers=8, Workload=Effects | 12.9 ms | 13.2 ms (1.03x) | 92.7 ms (7.21x) | 110 ms (8.59x) | 35.3 ms (2.75x) | 16.8 ms (1.31x) | 19.8 ms (1.54x) |  |  |  |
| Throughput | Workers=8, Workload=OpacityLayers | 15.7 ms | 15.6 ms (0.99x) | 268 ms (17.05x) | 267 ms (17.02x) | 18.2 ms (1.16x) | 24.3 ms (1.55x) | 26.0 ms (1.66x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame | 7.6 ms | 7.8 ms (1.02x) | 22.8 ms (2.99x) | 26.6 ms (3.48x) | 16.4 ms (2.15x) | 10.6 ms (1.38x) | 16.2 ms (2.13x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 23.6 ms | 24.6 ms (1.04x) | 43.5 ms (1.84x) | 77.7 ms (3.29x) | 42.4 ms (1.80x) | 15.7 ms (0.67x) | 39.9 ms (1.69x) |  |  |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 29.3 ms | 31.2 ms (1.06x) | 48.9 ms (1.67x) | 80.5 ms (2.74x) | 47.5 ms (1.62x) | 18.1 ms (0.62x) | 40.3 ms (1.37x) |  |  |  |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 379 ms | 1.5 ms | 121.5 MB | 1.00 |  |
| - | SDM GPU | 370 ms | 745 us | 121.6 MB | 0.98 | CPU |
| - | ProGPU | 1.70 s | 1.9 ms | 755.3 MB | 4.49 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 457 ms | 1.6 ms | 18.7 KB | 1.21 |  |
| - | SkiaSharp TargetSize | 368 ms | 78.1 us | 22.2 KB | 0.97 |  |
| - | Magick | 1.82 s | 6.2 ms | 116.9 KB | 4.81 |  |
| - | Magick SizeHint | 384 ms | 1.3 ms | 127.3 KB | 1.01 |  |
| - | NetVips | 406 ms | 584 us | 64.5 KB | 1.07 |  |
| - | NetVips FullDecode | 521 ms | 513 us | 83.4 KB | 1.38 |  |
| - | MagicScaler | failed |  |  |  | failed: no result |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 9.4 ms | 382 ns | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=100 | ProGPU | 49.5 ms | 17.9 us | 2.6 KB | 5.28 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 11.0 ms | 1.0 us | 653 B | 1.17 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.7 ms | 18.1 us | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 24.3 ms | 19.6 us | 1.5 KB | 3.63 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.4 ms | 340 ns | 344 B | 0.96 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 7.7 ms | 637 ns | 4.9 MB | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 27.0 ms | 17.1 us | 2.4 KB | 3.51 | device: GPU (Apple M1), Metal |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.1 ms | 14.2 us | 521 B | 1.05 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 12.6 ms | 1.4 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | ProGPU | 71.6 ms | 356 us | 3.6 KB | 5.68 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 18.6 ms | 8.5 us | 884 B | 1.48 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 7.5 ms | 34.2 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | ProGPU | 29.2 ms | 5.2 us | 2.6 KB | 3.88 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 7.9 ms | 30.5 us | 510 B | 1.05 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 9.1 ms | 30.5 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | ProGPU | 32.8 ms | 5.1 us | 2.6 KB | 3.59 | device: GPU (Apple M1), Metal |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.3 ms | 4.3 us | 653 B | 1.12 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 63.5 ms | 43.5 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | ProGPU | 396 ms | 2.0 ms | 5.7 KB | 6.23 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 83.4 ms | 128 us | 2.4 KB | 1.31 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 43.3 ms | 19.2 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 169 ms | 105 us | 6.7 KB | 3.91 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 44.0 ms | 3.1 us | 1.4 KB | 1.02 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 51.1 ms | 186 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | ProGPU | 197 ms | 19.9 us | 5.7 KB | 3.85 | device: GPU (Apple M1), Metal |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 60.1 ms | 57.4 us | 2.4 KB | 1.17 |  |
| Image=large.jpg, Quality=100 | SDM new | 128 ms | 362 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | ProGPU | 665 ms | 3.2 ms | 5.7 KB | 5.20 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=100 | SkiaSharp | 155 ms | 8.3 us | 4.6 KB | 1.21 |  |
| Image=large.jpg, Quality=75 | SDM new | 83.8 ms | 23.3 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=75 | ProGPU | 322 ms | 1.2 ms | 5.7 KB | 3.84 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=75 | SkiaSharp | 79.7 ms | 4.4 us | 2.4 KB | 0.95 |  |
| Image=large.jpg, Quality=90 | SDM new | 102 ms | 384 us | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=90 | ProGPU | 377 ms | 1.4 ms | 5.7 KB | 3.71 | device: GPU (Apple M1), Metal |
| Image=large.jpg, Quality=90 | SkiaSharp | 111 ms | 152 us | 4.6 KB | 1.09 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 15.7 ms | 2.5 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | ProGPU | 82.1 ms | 11.1 us | 3.6 KB | 5.24 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 18.2 ms | 2.2 us | 884 B | 1.16 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.6 ms | 825 ns | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 41.1 ms | 3.4 us | 2.6 KB | 3.88 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.5 ms | 32.2 us | 632 B | 0.99 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 12.5 ms | 1.6 us | 8.1 MB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 45.8 ms | 91.3 us | 2.8 KB | 3.68 | device: GPU (Apple M1), Metal |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.0 ms | 895 ns | 859 B | 1.04 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.6 ms | 359 ns | 913.7 KB | 1.00 |  |
| Image=small-444.jpg, Quality=100 | ProGPU | 12.9 ms | 4.3 us | 1.9 KB | 4.99 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.3 ms | 720 ns | 434 B | 1.27 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.6 ms | 701 ns | 914.0 KB | 1.00 |  |
| Image=small-444.jpg, Quality=75 | ProGPU | 5.4 ms | 14.8 us | 1.7 KB | 3.34 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.5 ms | 560 ns | 392 B | 0.94 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.8 ms | 240 ns | 913.8 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | ProGPU | 6.3 ms | 26.3 us | 1.7 KB | 3.52 | device: GPU (Apple M1), Metal |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.0 ms | 318 ns | 398 B | 1.13 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 10.8 ms | 49.0 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | ProGPU | 56.9 ms | 8.2 us | 2.6 KB | 5.28 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 13.0 ms | 4.0 us | 704 B | 1.21 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 7.4 ms | 202 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=75 | ProGPU | 26.0 ms | 47.7 us | 2.4 KB | 3.51 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.6 ms | 391 ns | 521 B | 0.89 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.7 ms | 6.8 us | 4.9 MB | 1.00 |  |
| Image=ycck.jpg, Quality=90 | ProGPU | 28.9 ms | 20.3 us | 2.8 KB | 3.76 | device: GPU (Apple M1), Metal |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.1 ms | 615 ns | 510 B | 1.05 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 128 ms | 477 us | 10.4 MB | 1.00 |  |
| - | ProGPU | 646 ms | 587 us | 472.8 MB | 5.03 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 109 ms | 123 us | 1.5 KB | 0.85 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 9.0 ms | 6.1 us | 0 B | 1.00 |  |
| Case=all-states | ProGPU | 12.2 ms | 340 us | 43.3 KB | 1.35 | device: GPU (Apple M1), Metal |
| Case=all-states | ProGPU Readback | 129 ms | 319 us | 263.7 MB | 14.35 | device: GPU (Apple M1), Metal |
| Case=all-states | SkiaSharp | 15.1 ms | 5.6 us | 0 B | 1.67 |  |
| Case=all-states | SkiaSharp GPU | 3.5 ms | 114 us | 0 B | 0.39 | device: GPU (Apple M1), Metal |
| Case=all-states | SkiaSharp GPU Readback | 40.1 ms | 44.0 us | 996 B | 4.45 | device: GPU (Apple M1), Metal |
| Case=mississippi | SDM new | 144 us | 226 ns | 4 B | 1.00 |  |
| Case=mississippi | ProGPU | 1.5 ms | 14.4 us | 3.2 KB | 10.65 | device: GPU (Apple M1), Metal |
| Case=mississippi | ProGPU Readback | 4.5 ms | 2.8 us | 7.6 MB | 31.15 | device: GPU (Apple M1), Metal |
| Case=mississippi | SkiaSharp | 170 us | 393 ns | 5 B | 1.19 |  |
| Case=mississippi | SkiaSharp GPU | 593 us | 8.8 us | 12 B | 4.13 | device: GPU (Apple M1), Metal |
| Case=mississippi | SkiaSharp GPU Readback | 1.0 ms | 41.4 us | 25 B | 7.07 | device: GPU (Apple M1), Metal |
| Case=utah | SDM new | 148 us | 74 ns | 4 B | 1.00 |  |
| Case=utah | ProGPU | 1.6 ms | 6.6 us | 3.2 KB | 10.51 | device: GPU (Apple M1), Metal |
| Case=utah | ProGPU Readback | 4.6 ms | 2.0 us | 7.6 MB | 31.02 | device: GPU (Apple M1), Metal |
| Case=utah | SkiaSharp | 134 us | 16 ns | 4 B | 0.90 |  |
| Case=utah | SkiaSharp GPU | 546 us | 9.3 us | 10 B | 3.69 | device: GPU (Apple M1), Metal |
| Case=utah | SkiaSharp GPU Readback | 1.4 ms | 28.7 us | 28 B | 9.52 | device: GPU (Apple M1), Metal |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 206 us | 844 ns | 0 B | 1.00 |  |
| Case=Decorated | ProGPU | 2.1 ms | 127 us | 215.6 KB | 10.29 | device: GPU (Apple M1), Metal |
| Case=Decorated | ProGPU Readback | 2.9 ms | 1.1 us | 3.9 MB | 14.11 | device: GPU (Apple M1), Metal |
| Case=Decorated | SkiaSharp | 238 us | 17 ns | 4.1 KB | 1.15 |  |
| Case=Decorated | SkiaSharp GPU | 447 us | 17.3 us | 4.1 KB | 2.17 | device: GPU (Apple M1), Metal |
| Case=Decorated | SkiaSharp GPU Readback | 1.6 ms | 2.6 us | 4.1 KB | 7.60 | device: GPU (Apple M1), Metal |
| Case=Outlined | SDM new | 6.8 ms | 2.3 us | 2.2 MB | 1.00 |  |
| Case=Outlined | ProGPU | 16.9 ms | 99.3 us | 2.1 MB | 2.51 | device: GPU (Apple M1), Metal |
| Case=Outlined | ProGPU Readback | 17.3 ms | 91.0 us | 5.8 MB | 2.56 | device: GPU (Apple M1), Metal |
| Case=Outlined | SkiaSharp | 8.2 ms | 14.4 us | 2.3 KB | 1.22 |  |
| Case=Outlined | SkiaSharp GPU | 4.8 ms | 17.7 us | 2.3 KB | 0.71 | device: GPU (Apple M1), Metal |
| Case=Outlined | SkiaSharp GPU Readback | 5.1 ms | 13.4 us | 2.3 KB | 0.75 | device: GPU (Apple M1), Metal |
| Case=Plain | SDM new | 185 us | 22 ns | 0 B | 1.00 |  |
| Case=Plain | ProGPU | 2.0 ms | 94.8 us | 18.0 KB | 10.67 | device: GPU (Apple M1), Metal |
| Case=Plain | ProGPU Readback | 2.6 ms | 2.8 us | 3.7 MB | 14.06 | device: GPU (Apple M1), Metal |
| Case=Plain | SkiaSharp | 190 us | 31 ns | 4.1 KB | 1.03 |  |
| Case=Plain | SkiaSharp GPU | 869 us | 58.5 us | 4.1 KB | 4.69 | device: GPU (Apple M1), Metal |
| Case=Plain | SkiaSharp GPU Readback | 831 us | 33.8 us | 4.1 KB | 4.48 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SDM new | 182 us | 26 ns | 5 B | 1.00 |  |
| Case=RepeatedGlyphs | ProGPU | 1.9 ms | 134 us | 18.0 KB | 10.43 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | ProGPU Readback | 2.6 ms | 5.3 us | 3.7 MB | 14.48 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SkiaSharp | 182 us | 26 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SkiaSharp GPU | 973 us | 11.7 us | 4.1 KB | 5.35 | device: GPU (Apple M1), Metal |
| Case=RepeatedGlyphs | SkiaSharp GPU Readback | 1.4 ms | 25.9 us | 4.1 KB | 7.69 | device: GPU (Apple M1), Metal |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 2.2 ms | 237 ns | 0 B | 1.00 |  |
| Case=DrawBeziers | ProGPU | 1.8 ms | 101 us | 134.3 KB | 0.80 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | ProGPU Readback | 2.3 ms | 3.7 us | 3.8 MB | 1.04 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | SkiaSharp | 2.6 ms | 734 ns | 16.4 KB | 1.16 |  |
| Case=DrawBeziers | SkiaSharp GPU | 6.2 ms | 28.7 us | 16.4 KB | 2.78 | device: GPU (Apple M1), Metal |
| Case=DrawBeziers | SkiaSharp GPU Readback | 6.6 ms | 3.4 us | 16.6 KB | 2.94 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SDM new | 486 us | 4.7 us | 11 B | 1.00 |  |
| Case=DrawPolygon | ProGPU | 1.9 ms | 12.0 us | 48.7 KB | 3.94 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | ProGPU Readback | 2.3 ms | 1.3 us | 3.7 MB | 4.68 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SkiaSharp | 607 us | 187 ns | 7.0 KB | 1.25 |  |
| Case=DrawPolygon | SkiaSharp GPU | 1.5 ms | 12.1 us | 7.0 KB | 3.05 | device: GPU (Apple M1), Metal |
| Case=DrawPolygon | SkiaSharp GPU Readback | 2.1 ms | 18.6 us | 7.1 KB | 4.39 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SDM new | 4.3 ms | 21.6 us | 76 B | 1.00 |  |
| Case=EllipseStressTest | ProGPU | 7.6 ms | 80.1 us | 305.4 KB | 1.78 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | ProGPU Readback | 7.2 ms | 23.1 us | 4.0 MB | 1.68 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SkiaSharp | 6.9 ms | 2.9 us | 0 B | 1.62 |  |
| Case=EllipseStressTest | SkiaSharp GPU | 1.8 ms | 9.8 us | 0 B | 0.42 | device: GPU (Apple M1), Metal |
| Case=EllipseStressTest | SkiaSharp GPU Readback | 2.4 ms | 14.0 us | 28 B | 0.56 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SDM new | 1.7 ms | 4.4 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | ProGPU | 1.5 ms | 41.5 us | 5.3 KB | 0.86 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | ProGPU Readback | 2.7 ms | 4.6 us | 3.7 MB | 1.55 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SkiaSharp | 1.6 ms | 18 ns | 870 B | 0.90 |  |
| Case=FillPathGradientBrush | SkiaSharp GPU | 622 us | 5.2 us | 843 B | 0.36 | device: GPU (Apple M1), Metal |
| Case=FillPathGradientBrush | SkiaSharp GPU Readback | 1.0 ms | 36.2 us | 853 B | 0.59 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SDM new | 467 us | 290 ns | 19 B | 1.00 |  |
| Case=FillRectangle | ProGPU | 2.7 ms | 190 us | 606.8 KB | 5.79 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | ProGPU Readback | 3.5 ms | 1.8 us | 4.3 MB | 7.43 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SkiaSharp | 553 us | 81 ns | 15 B | 1.18 |  |
| Case=FillRectangle | SkiaSharp GPU | 2.2 ms | 55.9 us | 50 B | 4.70 | device: GPU (Apple M1), Metal |
| Case=FillRectangle | SkiaSharp GPU Readback | 2.2 ms | 182 us | 46 B | 4.72 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SDM new | 125 us | 71 ns | 411 B | 1.00 |  |
| Case=FillWithPattern | ProGPU | 1.5 ms | 45.4 us | 3.1 KB | 11.63 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | ProGPU Readback | 2.6 ms | 2.6 us | 3.7 MB | 20.94 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SkiaSharp | 358 us | 58 ns | 200 B | 2.86 |  |
| Case=FillWithPattern | SkiaSharp GPU | 619 us | 6.4 us | 202 B | 4.94 | device: GPU (Apple M1), Metal |
| Case=FillWithPattern | SkiaSharp GPU Readback | 1.2 ms | 12.1 us | 217 B | 9.50 | device: GPU (Apple M1), Metal |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 7.7 ms | 5.4 us | 56 B | 1.00 |  |
| - | ProGPU | 10.4 ms | 77.9 us | 3.3 MB | 1.37 | device: GPU (Apple M1), Metal |
| - | ProGPU Readback | 19.5 ms | 21.8 us | 26.2 MB | 2.54 | device: GPU (Apple M1), Metal |
| - | SkiaSharp | 20.9 ms | 132 us | 88 B | 2.73 |  |
| - | SkiaSharp GPU | 8.5 ms | 5.2 us | 88 B | 1.11 | device: GPU (Apple M1), Metal |
| - | SkiaSharp GPU Readback | 10.2 ms | 82.0 us | 376 B | 1.33 | device: GPU (Apple M1), Metal |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 1.5 ms | 5.3 us | 123.5 KB | 1.00 | worst frame 1.88 ms, p99 1.72 ms, over 425 frames |
| Case=AnimationTick | SDM GPU | 1.5 ms | 6.8 us | 123.5 KB | 0.99 | worst frame 1.79 ms, p99 1.71 ms, over 425 frames; CPU |
| Case=AnimationTick | ProGPU | 7.4 ms | 268 us | 268.1 KB | 4.78 | worst frame 16.11 ms, p99 15.52 ms, over 110 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | ProGPU Readback | 16.6 ms | 212 us | 16.1 MB | 10.74 | worst frame 24.80 ms, p99 24.80 ms, over 76 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | SkiaSharp | 2.9 ms | 11.4 us | 17.1 KB | 1.86 | worst frame 3.03 ms, p99 2.94 ms, over 428 frames |
| Case=AnimationTick | SkiaSharp GPU | 1.8 ms | 125 us | 17.1 KB | 1.16 | worst frame 3.08 ms, p99 2.80 ms, over 1203 frames; device: GPU (Apple M1), Metal |
| Case=AnimationTick | SkiaSharp GPU Readback | 2.5 ms | 133 us | 17.2 KB | 1.62 | worst frame 3.43 ms, p99 3.23 ms, over 708 frames; device: GPU (Apple M1), Metal |
| Case=DataGrid | SDM new | 1.6 ms | 2.7 us | 315.1 KB | 1.00 |  |
| Case=DataGrid | SDM GPU | 1.6 ms | 5.8 us | 315.1 KB | 1.00 | CPU |
| Case=DataGrid | ProGPU | 6.1 ms | 192 us | 3.5 MB | 3.90 | device: GPU (Apple M1), Metal |
| Case=DataGrid | ProGPU Readback | 13.1 ms | 53.6 us | 19.3 MB | 8.40 | device: GPU (Apple M1), Metal |
| Case=DataGrid | SkiaSharp | 1.5 ms | 2.1 us | 81.3 KB | 0.94 |  |
| Case=DataGrid | SkiaSharp GPU | 2.9 ms | 37.3 us | 81.3 KB | 1.85 | device: GPU (Apple M1), Metal |
| Case=DataGrid | SkiaSharp GPU Readback | 3.0 ms | 11.4 us | 81.3 KB | 1.92 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SDM new | 101 us | 38 ns | 21.8 KB | 1.00 |  |
| Case=DirtyRegion | SDM GPU | 99.7 us | 30 ns | 21.8 KB | 0.99 | CPU |
| Case=DirtyRegion | ProGPU | 2.0 ms | 14.1 us | 56.8 KB | 19.69 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | ProGPU Readback | 8.7 ms | 70.1 us | 15.9 MB | 86.10 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SkiaSharp | 93.7 us | 66 ns | 2.8 KB | 0.93 |  |
| Case=DirtyRegion | SkiaSharp GPU | 640 us | 38.7 us | 2.8 KB | 6.32 | device: GPU (Apple M1), Metal |
| Case=DirtyRegion | SkiaSharp GPU Readback | 1.3 ms | 379 ns | 2.8 KB | 12.96 | device: GPU (Apple M1), Metal |
| Case=Effects | SDM new | 2.7 ms | 6.6 us | 140.5 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels |
| Case=Effects | SDM GPU | 2.7 ms | 3.3 us | 140.4 KB | 1.00 | different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels; CPU |
| Case=Effects | ProGPU | 36.5 ms | 136 us | 15.3 MB | 13.67 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | ProGPU Readback | 46.6 ms | 50.9 us | 31.1 MB | 17.46 | different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels; device: GPU (Apple M1), Metal |
| Case=Effects | SkiaSharp | 13.9 ms | 4.6 us | 17.2 KB | 5.22 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=Effects | SkiaSharp GPU | 2.9 ms | 290 us | 17.0 KB | 1.10 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (Apple M1), Metal |
| Case=Effects | SkiaSharp GPU Readback | 3.8 ms | 56.8 us | 17.1 KB | 1.41 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop); device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SDM new | 4.7 ms | 19.1 us | 176.4 KB | 1.00 |  |
| Case=OpacityLayers | SDM GPU | 4.6 ms | 17.8 us | 176.4 KB | 0.98 | CPU |
| Case=OpacityLayers | ProGPU | 38.1 ms | 181 us | 2.3 MB | 8.18 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | ProGPU Readback | 44.9 ms | 183 us | 18.2 MB | 9.64 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SkiaSharp | 5.5 ms | 24.7 us | 5.8 KB | 1.18 |  |
| Case=OpacityLayers | SkiaSharp GPU | 6.3 ms | 75.5 us | 5.8 KB | 1.35 | device: GPU (Apple M1), Metal |
| Case=OpacityLayers | SkiaSharp GPU Readback | 6.0 ms | 489 us | 5.8 KB | 1.29 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SDM new | 1.5 ms | 7.0 us | 122.1 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM GPU | 1.5 ms | 7.0 us | 122.1 KB | 0.99 | CPU |
| Case=WindowFrame-1080p | ProGPU | 4.9 ms | 21.6 us | 254.0 KB | 3.32 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | ProGPU Readback | 10.5 ms | 4.8 us | 16.1 MB | 7.14 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SkiaSharp | 2.9 ms | 990 ns | 17.2 KB | 1.98 |  |
| Case=WindowFrame-1080p | SkiaSharp GPU | 2.3 ms | 19.7 us | 17.2 KB | 1.60 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-1080p | SkiaSharp GPU Readback | 2.6 ms | 31.2 us | 17.2 KB | 1.79 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SDM new | 4.1 ms | 11.7 us | 122.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM GPU | 4.1 ms | 11.5 us | 122.1 KB | 0.99 | CPU |
| Case=WindowFrame-4K | ProGPU | 7.5 ms | 20.6 us | 254.2 KB | 1.85 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | ProGPU Readback | 34.0 ms | 32.7 us | 63.5 MB | 8.35 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SkiaSharp | 11.0 ms | 2.8 us | 17.4 KB | 2.69 |  |
| Case=WindowFrame-4K | SkiaSharp GPU | 3.1 ms | 37.1 us | 17.2 KB | 0.77 | device: GPU (Apple M1), Metal |
| Case=WindowFrame-4K | SkiaSharp GPU Readback | 5.7 ms | 4.4 us | 17.3 KB | 1.41 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SDM new | 2.2 ms | 10.1 us | 126.4 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM GPU | 2.2 ms | 9.5 us | 126.4 KB | 1.00 | CPU |
| Case=WindowFrameZoom-1.25 | ProGPU | 6.2 ms | 142 us | 254.0 KB | 2.82 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | ProGPU Readback | 15.3 ms | 12.2 us | 25.0 MB | 6.94 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.8 ms | 589 ns | 17.2 KB | 2.15 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU | 2.6 ms | 13.5 us | 17.2 KB | 1.16 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.25 | SkiaSharp GPU Readback | 3.3 ms | 92.1 us | 17.2 KB | 1.48 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SDM new | 3.1 ms | 245 ns | 126.5 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM GPU | 3.1 ms | 16.1 us | 126.4 KB | 1.00 | CPU |
| Case=WindowFrameZoom-1.5 | ProGPU | 7.7 ms | 20.2 us | 254.1 KB | 2.48 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | ProGPU Readback | 21.2 ms | 24.2 us | 35.8 MB | 6.83 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.8 ms | 150 us | 17.2 KB | 2.18 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU | 2.7 ms | 16.6 us | 17.2 KB | 0.89 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-1.5 | SkiaSharp GPU Readback | 3.9 ms | 52.9 us | 17.2 KB | 1.26 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SDM new | 5.4 ms | 12.4 us | 68.8 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM GPU | 5.3 ms | 14.6 us | 68.8 KB | 0.99 | CPU |
| Case=WindowFrameZoom-2.0 | ProGPU | 9.4 ms | 736 us | 254.4 KB | 1.74 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | ProGPU Readback | 36.5 ms | 38.0 us | 63.5 MB | 6.77 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.5 ms | 5.0 us | 17.5 KB | 2.32 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU | 3.2 ms | 48.7 us | 17.2 KB | 0.60 | device: GPU (Apple M1), Metal |
| Case=WindowFrameZoom-2.0 | SkiaSharp GPU Readback | 6.0 ms | 4.7 us | 17.3 KB | 1.11 | device: GPU (Apple M1), Metal |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 60.9 ms | 347 us | 13.0 MB | 1.00 |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 73.6 us | 20 ns | 288 B | 1.00 |  |
| Case=Crop | SDM GPU | 73.7 us | 6 ns | 288 B | 1.00 | CPU |
| Case=Crop | ProGPU | 7.9 ms | 3.8 us | 10.7 MB | 107.21 | device: GPU (Apple M1), Metal |
| Case=Crop | ProGPU Readback | 8.1 ms | 5.4 us | 10.7 MB | 109.56 | device: GPU (Apple M1), Metal |
| Case=Crop | SkiaSharp | 254 us | 1.2 us | 184 B | 3.45 |  |
| Case=Crop | SkiaSharp GPU | 506 us | 18.3 us | 1.6 KB | 6.87 | device: GPU (Apple M1), Metal |
| Case=Crop | SkiaSharp GPU Readback | 995 us | 21.5 us | 1.6 KB | 13.52 | device: GPU (Apple M1), Metal |
| Case=Crop | Magick | 2.9 ms | 1.5 us | 2.2 KB | 39.53 |  |
| Case=Crop | NetVips | 199 us | 311 ns | 2.1 KB | 2.70 |  |
| Case=Resize | SDM new | 2.0 ms | 8.8 us | 1.1 MB | 1.00 |  |
| Case=Resize | SDM GPU | 2.2 ms | 21.8 us | 1.1 MB | 1.14 | CPU |
| Case=Resize | ProGPU | 4.0 ms | 20.7 us | 689.1 KB | 2.02 | device: GPU (Apple M1), Metal |
| Case=Resize | ProGPU Readback | 2.2 ms | 3.4 us | 2.0 MB | 1.12 | device: GPU (Apple M1), Metal |
| Case=Resize | SkiaSharp | 2.6 ms | 1.3 us | 260 B | 1.30 |  |
| Case=Resize | SkiaSharp GPU | 729 us | 4.8 us | 1.6 KB | 0.37 | device: GPU (Apple M1), Metal |
| Case=Resize | SkiaSharp GPU Readback | 1.2 ms | 10.9 us | 1.6 KB | 0.61 | device: GPU (Apple M1), Metal |
| Case=Resize | Magick | 33.2 ms | 1.9 us | 3.0 KB | 16.91 |  |
| Case=Resize | NetVips | 5.6 ms | 15.6 us | 2.3 KB | 2.85 |  |
| Case=Rotate | SDM new | 4.0 ms | 1.6 us | 364.7 KB | 1.00 |  |
| Case=Rotate | SDM GPU | 4.0 ms | 5.0 us | 366.3 KB | 1.00 | CPU |
| Case=Rotate | ProGPU | 8.7 ms | 16.4 us | 22.2 MB | 2.19 | device: GPU (Apple M1), Metal |
| Case=Rotate | ProGPU Readback | 29.1 ms | 53.2 us | 66.7 MB | 7.29 | device: GPU (Apple M1), Metal |
| Case=Rotate | SkiaSharp | 8.9 ms | 1.2 us | 546 B | 2.23 |  |
| Case=Rotate | SkiaSharp GPU | 856 us | 5.0 us | 1.6 KB | 0.21 | device: GPU (Apple M1), Metal |
| Case=Rotate | SkiaSharp GPU Readback | 3.8 ms | 3.4 us | 1.7 KB | 0.94 | device: GPU (Apple M1), Metal |
| Case=Rotate | Magick | 589 ms | 2.5 ms | 6.2 KB | 147.65 |  |
| Case=Rotate | NetVips | 28.2 ms | 26.4 us | 3.0 KB | 7.06 |  |
| Case=Skew | SDM new | 3.3 ms | 1.0 us | 295.7 KB | 1.00 |  |
| Case=Skew | SDM GPU | 3.4 ms | 3.5 us | 292.0 KB | 1.02 | CPU |
| Case=Skew | ProGPU | 6.6 ms | 41.0 us | 16.8 MB | 1.98 | device: GPU (Apple M1), Metal |
| Case=Skew | ProGPU Readback | 22.5 ms | 7.8 us | 50.3 MB | 6.78 | device: GPU (Apple M1), Metal |
| Case=Skew | SkiaSharp | 7.6 ms | 20.8 us | 418 B | 2.28 |  |
| Case=Skew | SkiaSharp GPU | 920 us | 6.6 us | 1.6 KB | 0.28 | device: GPU (Apple M1), Metal |
| Case=Skew | SkiaSharp GPU Readback | 3.4 ms | 52.2 us | 1.7 KB | 1.01 | device: GPU (Apple M1), Metal |
| Case=Skew | Magick | 588 ms | 237 us | 5.9 KB | 177.15 |  |
| Case=Skew | NetVips | 25.4 ms | 17.8 us | 2.6 KB | 7.67 |  |

## LargeImages

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Blur-1080p | SDM new | 3.8 ms | 12.0 us | 8.1 KB | 1.00 |  |
| Case=Blur-1080p | SDM GPU | 3.8 ms | 18.9 us | 8.1 KB | 0.99 | CPU |
| Case=Blur-1080p | SkiaSharp | 49.8 ms | 119 us | 296 B | 13.09 |  |
| Case=Blur-1080p | SkiaSharp GPU | 1.4 ms | 77.2 us | 296 B | 0.37 | device: GPU (Apple M1), Metal |
| Case=Blur-1080p | SkiaSharp GPU Readback | 2.6 ms | 8.3 us | 338 B | 0.69 | device: GPU (Apple M1), Metal |
| Case=Blur-4K | SDM new | 18.2 ms | 36.9 us | 8.7 KB | 1.00 |  |
| Case=Blur-4K | SDM GPU | 18.3 ms | 43.5 us | 8.9 KB | 1.01 | CPU |
| Case=Blur-4K | SkiaSharp | 201 ms | 1.1 ms | 4.8 KB | 11.00 |  |
| Case=Blur-4K | SkiaSharp GPU | 2.6 ms | 31.1 us | 325 B | 0.14 | device: GPU (Apple M1), Metal |
| Case=Blur-4K | SkiaSharp GPU Readback | 6.2 ms | 21.4 us | 462 B | 0.34 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SDM new | 2.9 ms | 8.0 us | 1.2 MB | 1.00 |  |
| Case=Enlarge-1080p | SDM GPU | 2.9 ms | 1.4 us | 1.2 MB | 0.99 | CPU |
| Case=Enlarge-1080p | ProGPU | 8.0 ms | 44.0 us | 984 B | 2.72 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | ProGPU Readback | 16.1 ms | 157 us | 15.8 MB | 5.50 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SkiaSharp | 31.2 ms | 29.5 us | 1.2 KB | 10.65 |  |
| Case=Enlarge-1080p | SkiaSharp GPU | 1.4 ms | 2.8 us | 147 B | 0.49 | device: GPU (Apple M1), Metal |
| Case=Enlarge-1080p | SkiaSharp GPU Readback | 3.0 ms | 62.3 us | 174 B | 1.04 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SDM new | 10.5 ms | 83.2 us | 2.4 MB | 1.00 |  |
| Case=Enlarge-4K | SDM GPU | 10.7 ms | 109 us | 2.4 MB | 1.02 | CPU |
| Case=Enlarge-4K | ProGPU | 25.9 ms | 39.9 us | 1.8 KB | 2.47 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | ProGPU Readback | 54.4 ms | 45.0 us | 63.3 MB | 5.19 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SkiaSharp | 127 ms | 748 us | 4.7 KB | 12.11 |  |
| Case=Enlarge-4K | SkiaSharp GPU | 3.4 ms | 93.1 us | 191 B | 0.32 | device: GPU (Apple M1), Metal |
| Case=Enlarge-4K | SkiaSharp GPU Readback | 8.3 ms | 7.7 us | 362 B | 0.79 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SDM new | 8.3 ms | 88.6 us | 292.8 KB | 1.00 |  |
| Case=Rotate-1080p | SDM GPU | 8.3 ms | 51.7 us | 292.5 KB | 0.99 | GPU calls per operation: 0.01 |
| Case=Rotate-1080p | ProGPU | 6.9 ms | 8.7 us | 994 B | 0.84 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | ProGPU Readback | 15.9 ms | 121 us | 15.8 MB | 1.91 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SkiaSharp | 30.1 ms | 4.4 us | 1.2 KB | 3.63 |  |
| Case=Rotate-1080p | SkiaSharp GPU | 1.5 ms | 14.4 us | 138 B | 0.17 | device: GPU (Apple M1), Metal |
| Case=Rotate-1080p | SkiaSharp GPU Readback | 3.1 ms | 55.0 us | 174 B | 0.37 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SDM new | 32.4 ms | 99.0 us | 486.0 KB | 1.00 |  |
| Case=Rotate-4K | SDM GPU | 22.1 ms | 51.9 us | 37.0 KB | 0.68 | GPU calls per operation: 1 |
| Case=Rotate-4K | ProGPU | 24.6 ms | 25.3 us | 984 B | 0.76 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | ProGPU Readback | 53.1 ms | 66.5 us | 63.3 MB | 1.64 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SkiaSharp | 122 ms | 10.9 us | 4.7 KB | 3.76 |  |
| Case=Rotate-4K | SkiaSharp GPU | 3.6 ms | 82.9 us | 178 B | 0.11 | device: GPU (Apple M1), Metal |
| Case=Rotate-4K | SkiaSharp GPU Readback | 8.0 ms | 30.7 us | 362 B | 0.25 | device: GPU (Apple M1), Metal |
| Case=Shadow-1080p | SDM new | 4.9 ms | 7.7 us | 10.4 KB | 1.00 |  |
| Case=Shadow-1080p | SDM GPU | 4.9 ms | 8.0 us | 10.4 KB | 1.01 | CPU |
| Case=Shadow-1080p | SkiaSharp | 44.3 ms | 160 us | 1.2 KB | 9.04 |  |
| Case=Shadow-1080p | SkiaSharp GPU | 1.7 ms | 2.0 us | 145 B | 0.34 | device: GPU (Apple M1), Metal |
| Case=Shadow-1080p | SkiaSharp GPU Readback | 2.7 ms | 14.7 us | 162 B | 0.56 | device: GPU (Apple M1), Metal |
| Case=Shadow-4K | SDM new | 22.3 ms | 25.7 us | 11.1 KB | 1.00 |  |
| Case=Shadow-4K | SDM GPU | 22.3 ms | 30.4 us | 11.1 KB | 1.00 | CPU |
| Case=Shadow-4K | SkiaSharp | 184 ms | 1.2 ms | 4.7 KB | 8.23 |  |
| Case=Shadow-4K | SkiaSharp GPU | 3.5 ms | 24.6 us | 171 B | 0.16 | device: GPU (Apple M1), Metal |
| Case=Shadow-4K | SkiaSharp GPU Readback | 6.9 ms | 25.8 us | 339 B | 0.31 | device: GPU (Apple M1), Metal |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 61.9 ms | 382 us | 376 B |  |  |
| - | Magick | 882 ms | 111 us | 5.3 KB |  |  |
| - | NetVips | 14.5 ms | 10.5 us | 1.8 KB |  |  |

## DetectEdges

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | Magick | 103 ms | 451 us | 1.7 KB |  |  |
| - | NetVips | 10.9 ms | 6.3 us | 1.1 KB |  |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 1.6 ms | 11.2 us | 315.1 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | SDM GPU | 1.6 ms | 5.7 us | 315.1 KB | 1.00 | CPU |
| Workers=1, Workload=DataGrid | ProGPU | 6.3 ms | 141 us | 3.5 MB | 4.00 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | ProGPU Readback | 13.1 ms | 54.0 us | 19.3 MB | 8.32 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.5 ms | 5.6 us | 81.3 KB | 0.94 |  |
| Workers=1, Workload=DataGrid | SkiaSharp GPU | 2.0 ms | 25.9 us | 81.3 KB | 1.26 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DataGrid | SkiaSharp GPU Readback | 3.0 ms | 3.8 us | 81.3 KB | 1.93 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SDM new | 1.9 ms | 2.5 us | 62 B | 1.00 |  |
| Workers=1, Workload=DrawScene | SDM GPU | 1.9 ms | 5.6 us | 62 B | 1.01 | CPU |
| Workers=1, Workload=DrawScene | ProGPU | 3.9 ms | 38.8 us | 236.3 KB | 2.04 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | ProGPU Readback | 3.8 ms | 2.3 us | 3.9 MB | 1.99 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.0 ms | 10.2 us | 8.3 KB | 1.55 |  |
| Workers=1, Workload=DrawScene | SkiaSharp GPU | 2.2 ms | 121 us | 8.3 KB | 1.15 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=DrawScene | SkiaSharp GPU Readback | 2.6 ms | 39.5 us | 8.3 KB | 1.33 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SDM new | 2.8 ms | 6.0 us | 140.8 KB | 1.00 |  |
| Workers=1, Workload=Effects | SDM GPU | 2.7 ms | 1.5 us | 140.8 KB | 1.00 | CPU |
| Workers=1, Workload=Effects | ProGPU | 37.1 ms | 226 us | 15.3 MB | 13.51 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | ProGPU Readback | 47.2 ms | 131 us | 31.1 MB | 17.15 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SkiaSharp | 13.9 ms | 6.3 us | 17.5 KB | 5.07 |  |
| Workers=1, Workload=Effects | SkiaSharp GPU | 3.1 ms | 176 us | 17.1 KB | 1.14 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=Effects | SkiaSharp GPU Readback | 3.1 ms | 110 us | 17.1 KB | 1.14 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | SDM new | 24.0 ms | 2.1 us | 436.1 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 24.2 ms | 119 us | 436.2 KB | 1.00 | CPU |
| Workers=1, Workload=LoadResizeSave | ProGPU | 114 ms | 381 us | 57.4 MB | 4.76 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 115 ms | 430 us | 57.4 MB | 4.80 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 26.1 ms | 109 us | 3.0 KB | 1.08 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 4.7 ms | 2.8 us | 176.4 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | SDM GPU | 5.1 ms | 43.8 us | 176.4 KB | 1.09 | CPU |
| Workers=1, Workload=OpacityLayers | ProGPU | 38.2 ms | 140 us | 2.3 MB | 8.15 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | ProGPU Readback | 45.1 ms | 210 us | 18.2 MB | 9.60 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | SkiaSharp | 5.5 ms | 364 ns | 5.8 KB | 1.18 |  |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU | 3.8 ms | 45.6 us | 5.7 KB | 0.82 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=OpacityLayers | SkiaSharp GPU Readback | 7.3 ms | 39.6 us | 5.7 KB | 1.56 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SDM new | 1.4 ms | 901 ns | 122.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | SDM GPU | 1.5 ms | 472 ns | 122.1 KB | 1.01 | CPU |
| Workers=1, Workload=WindowFrame | ProGPU | 4.9 ms | 40.4 us | 254.0 KB | 3.42 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | ProGPU Readback | 10.9 ms | 18.0 us | 16.1 MB | 7.56 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SkiaSharp | 2.9 ms | 23.7 us | 17.2 KB | 2.00 |  |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU | 2.4 ms | 16.3 us | 17.2 KB | 1.65 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame | SkiaSharp GPU Readback | 2.7 ms | 26.6 us | 17.2 KB | 1.87 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SDM new | 4.0 ms | 855 ns | 122.1 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | SDM GPU | 4.2 ms | 2.2 us | 122.1 KB | 1.03 | CPU |
| Workers=1, Workload=WindowFrame4K | ProGPU | 7.6 ms | 32.7 us | 254.2 KB | 1.88 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | ProGPU Readback | 34.4 ms | 135 us | 63.5 MB | 8.55 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SkiaSharp | 11.1 ms | 14.2 us | 17.4 KB | 2.76 |  |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU | 2.9 ms | 93.7 us | 17.2 KB | 0.72 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrame4K | SkiaSharp GPU Readback | 5.8 ms | 7.5 us | 17.3 KB | 1.45 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 5.2 ms | 13.0 us | 68.8 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | SDM GPU | 5.5 ms | 43.3 us | 68.8 KB | 1.05 | CPU |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU | 9.9 ms | 431 us | 254.3 KB | 1.90 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | ProGPU Readback | 36.7 ms | 77.5 us | 63.5 MB | 7.02 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp | 12.7 ms | 7.5 us | 17.5 KB | 2.42 |  |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU | 3.4 ms | 40.4 us | 17.2 KB | 0.64 | device: GPU (Apple M1), Metal |
| Workers=1, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 6.1 ms | 9.7 us | 17.3 KB | 1.17 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SDM new | 13.6 ms | 47.4 us | 4.9 MB | 1.00 |  |
| Workers=16, Workload=DataGrid | SDM GPU | 14.1 ms | 34.2 us | 4.9 MB | 1.04 | CPU |
| Workers=16, Workload=DataGrid | ProGPU | 61.3 ms | 6.9 ms | 55.4 MB | 4.51 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | ProGPU Readback | 90.6 ms | 5.2 ms | 308.5 MB | 6.65 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SkiaSharp | 67.1 ms | 39.4 us | 1.3 MB | 4.93 |  |
| Workers=16, Workload=DataGrid | SkiaSharp GPU | 75.8 ms | 124 us | 1.3 MB | 5.57 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=DataGrid | SkiaSharp GPU Readback | 88.9 ms | 235 us | 1.3 MB | 6.53 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SDM new | 23.5 ms | 135 us | 2.0 MB | 1.00 |  |
| Workers=16, Workload=Effects | SDM GPU | 24.7 ms | 210 us | 2.0 MB | 1.05 | CPU |
| Workers=16, Workload=Effects | ProGPU | 163 ms | 1.9 ms | 244.0 MB | 6.94 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | ProGPU Readback | 200 ms | 7.8 ms | 497.2 MB | 8.50 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SkiaSharp | 69.2 ms | 683 us | 275.4 KB | 2.94 |  |
| Workers=16, Workload=Effects | SkiaSharp GPU | 32.2 ms | 37.4 us | 273.9 KB | 1.37 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=Effects | SkiaSharp GPU Readback | 38.4 ms | 462 us | 273.9 KB | 1.63 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SDM new | 30.1 ms | 82.1 us | 2.8 MB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | SDM GPU | 30.4 ms | 234 us | 2.8 MB | 1.01 | CPU |
| Workers=16, Workload=OpacityLayers | ProGPU | 539 ms | 7.2 ms | 37.2 MB | 17.94 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 530 ms | 5.5 ms | 290.3 MB | 17.62 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 37.6 ms | 1.1 ms | 91.1 KB | 1.25 |  |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU | 51.3 ms | 770 us | 91.2 KB | 1.71 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU Readback | 56.0 ms | 244 us | 91.2 KB | 1.86 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SDM new | 15.5 ms | 129 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame | SDM GPU | 15.7 ms | 76.8 us | 1.9 MB | 1.01 | CPU |
| Workers=16, Workload=WindowFrame | ProGPU | 44.1 ms | 504 us | 4.0 MB | 2.84 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | ProGPU Readback | 50.4 ms | 519 us | 257.1 MB | 3.25 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SkiaSharp | 33.3 ms | 411 us | 274.8 KB | 2.15 |  |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU | 20.8 ms | 65.2 us | 274.4 KB | 1.34 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame | SkiaSharp GPU Readback | 33.5 ms | 62.3 us | 274.7 KB | 2.16 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SDM new | 50.0 ms | 313 us | 1.9 MB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | SDM GPU | 49.7 ms | 348 us | 1.9 MB | 0.99 | CPU |
| Workers=16, Workload=WindowFrame4K | ProGPU | 83.1 ms | 3.7 ms | 4.0 MB | 1.66 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | ProGPU Readback | 157 ms | 8.9 ms | 1016.5 MB | 3.15 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SkiaSharp | 81.7 ms | 502 us | 275.9 KB | 1.64 |  |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU | 29.0 ms | 257 us | 274.7 KB | 0.58 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrame4K | SkiaSharp GPU Readback | 79.2 ms | 35.7 us | 275.7 KB | 1.59 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 59.4 ms | 784 us | 1.1 MB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | SDM GPU | 60.2 ms | 280 us | 1.1 MB | 1.01 | CPU |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU | 73.9 ms | 1.9 ms | 4.0 MB | 1.24 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | ProGPU Readback | 140 ms | 3.1 ms | 1016.5 MB | 2.36 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp | 94.9 ms | 765 us | 275.9 KB | 1.60 |  |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU | 32.5 ms | 320 us | 274.7 KB | 0.55 | device: GPU (Apple M1), Metal |
| Workers=16, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 79.9 ms | 1.3 ms | 275.7 KB | 1.34 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SDM new | 1.8 ms | 1.7 us | 630.2 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | SDM GPU | 1.9 ms | 5.5 us | 630.2 KB | 1.04 | CPU |
| Workers=2, Workload=DataGrid | ProGPU | 9.6 ms | 360 us | 6.9 MB | 5.27 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | ProGPU Readback | 19.3 ms | 116 us | 38.6 MB | 10.55 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SkiaSharp | 3.9 ms | 25.7 us | 162.6 KB | 2.12 |  |
| Workers=2, Workload=DataGrid | SkiaSharp GPU | 5.1 ms | 21.7 us | 162.6 KB | 2.79 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DataGrid | SkiaSharp GPU Readback | 7.4 ms | 34.5 us | 162.7 KB | 4.04 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SDM new | 2.0 ms | 124 ns | 75 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM GPU | 2.0 ms | 294 ns | 75 B | 1.00 | CPU |
| Workers=2, Workload=DrawScene | ProGPU | 6.5 ms | 29.4 us | 472.6 KB | 3.24 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | ProGPU Readback | 5.4 ms | 18.6 us | 7.8 MB | 2.72 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.1 ms | 431 ns | 16.7 KB | 1.57 |  |
| Workers=2, Workload=DrawScene | SkiaSharp GPU | 3.1 ms | 24.7 us | 16.6 KB | 1.53 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=DrawScene | SkiaSharp GPU Readback | 3.3 ms | 19.3 us | 16.6 KB | 1.65 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SDM new | 4.4 ms | 3.2 us | 271.8 KB | 1.00 |  |
| Workers=2, Workload=Effects | SDM GPU | 4.3 ms | 2.8 us | 271.6 KB | 0.99 | CPU |
| Workers=2, Workload=Effects | ProGPU | 44.2 ms | 27.8 us | 30.5 MB | 10.16 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | ProGPU Readback | 52.3 ms | 55.9 us | 62.2 MB | 12.03 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SkiaSharp | 15.4 ms | 14.5 us | 34.5 KB | 3.53 |  |
| Workers=2, Workload=Effects | SkiaSharp GPU | 5.2 ms | 8.0 us | 34.2 KB | 1.20 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=Effects | SkiaSharp GPU Readback | 5.2 ms | 9.6 us | 34.2 KB | 1.18 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | SDM new | 25.0 ms | 5.9 us | 871.4 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM GPU | 25.1 ms | 21.9 us | 871.4 KB | 1.00 | CPU |
| Workers=2, Workload=LoadResizeSave | ProGPU | 124 ms | 692 us | 114.8 MB | 4.96 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | ProGPU Readback | 124 ms | 605 us | 114.8 MB | 4.95 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 28.2 ms | 8.1 us | 5.7 KB | 1.13 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 5.9 ms | 1.1 us | 352.3 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | SDM GPU | 6.1 ms | 26.4 us | 352.3 KB | 1.02 | CPU |
| Workers=2, Workload=OpacityLayers | ProGPU | 71.4 ms | 1.3 ms | 4.6 MB | 12.03 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | ProGPU Readback | 76.6 ms | 1.0 ms | 36.3 MB | 12.91 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | SkiaSharp | 6.8 ms | 139 us | 11.4 KB | 1.15 |  |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU | 10.4 ms | 44.7 us | 11.4 KB | 1.75 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=OpacityLayers | SkiaSharp GPU Readback | 12.0 ms | 104 us | 11.5 KB | 2.03 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SDM new | 1.7 ms | 490 ns | 244.1 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | SDM GPU | 1.8 ms | 1.2 us | 244.1 KB | 1.04 | CPU |
| Workers=2, Workload=WindowFrame | ProGPU | 6.7 ms | 129 us | 507.9 KB | 3.94 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | ProGPU Readback | 13.2 ms | 87.4 us | 32.1 MB | 7.73 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SkiaSharp | 3.6 ms | 4.3 us | 34.3 KB | 2.10 |  |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU | 2.8 ms | 30.0 us | 34.3 KB | 1.62 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame | SkiaSharp GPU Readback | 4.0 ms | 7.6 us | 34.3 KB | 2.33 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SDM new | 5.6 ms | 3.4 us | 244.2 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | SDM GPU | 5.8 ms | 6.1 us | 244.2 KB | 1.03 | CPU |
| Workers=2, Workload=WindowFrame4K | ProGPU | 12.5 ms | 102 us | 513.5 KB | 2.24 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | ProGPU Readback | 40.5 ms | 101 us | 127.1 MB | 7.22 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SkiaSharp | 14.2 ms | 45.2 us | 34.6 KB | 2.53 |  |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU | 4.4 ms | 28.8 us | 34.3 KB | 0.78 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrame4K | SkiaSharp GPU Readback | 10.7 ms | 80.9 us | 34.5 KB | 1.91 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 7.5 ms | 2.4 us | 137.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | SDM GPU | 7.7 ms | 3.3 us | 137.5 KB | 1.03 | CPU |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU | 15.5 ms | 742 us | 513.2 KB | 2.07 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | ProGPU Readback | 43.8 ms | 59.8 us | 127.1 MB | 5.86 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp | 16.4 ms | 28.1 us | 34.7 KB | 2.19 |  |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU | 5.1 ms | 18.6 us | 34.3 KB | 0.68 | device: GPU (Apple M1), Metal |
| Workers=2, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 11.1 ms | 19.6 us | 34.5 KB | 1.48 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SDM new | 3.0 ms | 1.8 us | 1.2 MB | 1.00 |  |
| Workers=4, Workload=DataGrid | SDM GPU | 3.1 ms | 4.1 us | 1.2 MB | 1.04 | CPU |
| Workers=4, Workload=DataGrid | ProGPU | 16.3 ms | 1.1 ms | 13.8 MB | 5.44 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | ProGPU Readback | 27.9 ms | 631 us | 77.1 MB | 9.30 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SkiaSharp | 16.4 ms | 17.8 us | 325.5 KB | 5.47 |  |
| Workers=4, Workload=DataGrid | SkiaSharp GPU | 19.3 ms | 34.4 us | 325.5 KB | 6.41 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DataGrid | SkiaSharp GPU Readback | 21.9 ms | 247 us | 325.6 KB | 7.29 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SDM new | 2.1 ms | 3.8 us | 75 B | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM GPU | 2.1 ms | 4.8 us | 75 B | 1.01 | CPU |
| Workers=4, Workload=DrawScene | ProGPU | 12.2 ms | 39.3 us | 945.4 KB | 5.75 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | ProGPU Readback | 8.2 ms | 53.8 us | 15.6 MB | 3.88 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SkiaSharp | 3.4 ms | 36.0 us | 33.2 KB | 1.60 |  |
| Workers=4, Workload=DrawScene | SkiaSharp GPU | 3.9 ms | 37.2 us | 33.2 KB | 1.85 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=DrawScene | SkiaSharp GPU Readback | 4.0 ms | 8.2 us | 33.2 KB | 1.90 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SDM new | 6.5 ms | 5.6 us | 524.4 KB | 1.00 |  |
| Workers=4, Workload=Effects | SDM GPU | 6.7 ms | 7.2 us | 522.1 KB | 1.03 | CPU |
| Workers=4, Workload=Effects | ProGPU | 55.4 ms | 219 us | 61.0 MB | 8.56 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | ProGPU Readback | 65.1 ms | 230 us | 124.3 MB | 10.06 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SkiaSharp | 19.8 ms | 69.3 us | 68.7 KB | 3.06 |  |
| Workers=4, Workload=Effects | SkiaSharp GPU | 8.6 ms | 89.3 us | 68.4 KB | 1.33 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=Effects | SkiaSharp GPU Readback | 11.2 ms | 74.2 us | 68.4 KB | 1.73 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | SDM new | 26.5 ms | 45.5 us | 1.7 MB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM GPU | 26.6 ms | 62.2 us | 1.7 MB | 1.01 | CPU |
| Workers=4, Workload=LoadResizeSave | ProGPU | 143 ms | 196 us | 229.6 MB | 5.40 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | ProGPU Readback | 142 ms | 241 us | 229.6 MB | 5.36 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 30.5 ms | 14.4 us | 10.3 KB | 1.15 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 8.0 ms | 4.7 us | 704.6 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | SDM GPU | 9.9 ms | 35.5 us | 704.6 KB | 1.24 | CPU |
| Workers=4, Workload=OpacityLayers | ProGPU | 137 ms | 3.0 ms | 9.3 MB | 17.22 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | ProGPU Readback | 140 ms | 3.7 ms | 72.6 MB | 17.59 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | SkiaSharp | 9.8 ms | 8.2 us | 22.8 KB | 1.23 |  |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU | 13.8 ms | 40.6 us | 22.8 KB | 1.73 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=OpacityLayers | SkiaSharp GPU Readback | 15.7 ms | 87.0 us | 22.9 KB | 1.97 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SDM new | 3.2 ms | 17.2 us | 488.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | SDM GPU | 3.4 ms | 4.5 us | 488.2 KB | 1.06 | CPU |
| Workers=4, Workload=WindowFrame | ProGPU | 12.3 ms | 51.6 us | 1015.7 KB | 3.88 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | ProGPU Readback | 17.8 ms | 33.7 us | 64.3 MB | 5.63 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SkiaSharp | 7.8 ms | 14.0 us | 68.6 KB | 2.45 |  |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU | 5.6 ms | 10.6 us | 68.6 KB | 1.78 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame | SkiaSharp GPU Readback | 8.6 ms | 34.4 us | 68.7 KB | 2.70 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SDM new | 12.5 ms | 51.7 us | 488.5 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | SDM GPU | 11.1 ms | 26.4 us | 488.5 KB | 0.89 | CPU |
| Workers=4, Workload=WindowFrame4K | ProGPU | 22.8 ms | 620 us | 1016.1 KB | 1.82 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | ProGPU Readback | 49.5 ms | 235 us | 254.1 MB | 3.95 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SkiaSharp | 21.1 ms | 77.4 us | 69.0 KB | 1.68 |  |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU | 8.6 ms | 36.6 us | 68.7 KB | 0.69 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrame4K | SkiaSharp GPU Readback | 20.6 ms | 59.7 us | 69.0 KB | 1.64 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 13.2 ms | 5.7 us | 275.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | SDM GPU | 15.7 ms | 389 us | 275.1 KB | 1.19 | CPU |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU | 27.0 ms | 1.4 ms | 1016.4 KB | 2.04 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | ProGPU Readback | 53.3 ms | 18.1 us | 254.1 MB | 4.03 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp | 23.8 ms | 71.9 us | 69.1 KB | 1.80 |  |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU | 9.7 ms | 25.5 us | 68.7 KB | 0.73 | device: GPU (Apple M1), Metal |
| Workers=4, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 21.1 ms | 133 us | 69.0 KB | 1.59 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SDM new | 6.9 ms | 10.6 us | 2.5 MB | 1.00 |  |
| Workers=8, Workload=DataGrid | SDM GPU | 7.6 ms | 102 us | 2.5 MB | 1.10 | CPU |
| Workers=8, Workload=DataGrid | ProGPU | 29.5 ms | 2.0 ms | 27.7 MB | 4.28 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | ProGPU Readback | 49.5 ms | 3.4 ms | 154.3 MB | 7.19 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SkiaSharp | 32.8 ms | 89.5 us | 651.1 KB | 4.76 |  |
| Workers=8, Workload=DataGrid | SkiaSharp GPU | 37.8 ms | 132 us | 651.0 KB | 5.49 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=DataGrid | SkiaSharp GPU Readback | 43.2 ms | 300 us | 651.0 KB | 6.27 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SDM new | 12.9 ms | 73.5 us | 1.0 MB | 1.00 |  |
| Workers=8, Workload=Effects | SDM GPU | 13.2 ms | 45.8 us | 1.0 MB | 1.03 | CPU |
| Workers=8, Workload=Effects | ProGPU | 92.7 ms | 4.4 ms | 122.1 MB | 7.21 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | ProGPU Readback | 110 ms | 3.4 ms | 248.7 MB | 8.59 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SkiaSharp | 35.3 ms | 628 us | 137.5 KB | 2.75 |  |
| Workers=8, Workload=Effects | SkiaSharp GPU | 16.8 ms | 112 us | 136.8 KB | 1.31 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=Effects | SkiaSharp GPU Readback | 19.8 ms | 209 us | 136.8 KB | 1.54 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SDM new | 15.7 ms | 56.0 us | 1.4 MB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | SDM GPU | 15.6 ms | 76.9 us | 1.4 MB | 0.99 | CPU |
| Workers=8, Workload=OpacityLayers | ProGPU | 268 ms | 4.8 ms | 18.6 MB | 17.05 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 267 ms | 5.1 ms | 145.2 MB | 17.02 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 18.2 ms | 92.2 us | 45.6 KB | 1.16 |  |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU | 24.3 ms | 1.5 ms | 45.6 KB | 1.55 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU Readback | 26.0 ms | 296 us | 45.8 KB | 1.66 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SDM new | 7.6 ms | 85.7 us | 976.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | SDM GPU | 7.8 ms | 27.9 us | 976.2 KB | 1.02 | CPU |
| Workers=8, Workload=WindowFrame | ProGPU | 22.8 ms | 104 us | 2.0 MB | 2.99 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | ProGPU Readback | 26.6 ms | 376 us | 128.6 MB | 3.48 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SkiaSharp | 16.4 ms | 68.7 us | 137.3 KB | 2.15 |  |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU | 10.6 ms | 12.8 us | 137.1 KB | 1.38 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame | SkiaSharp GPU Readback | 16.2 ms | 130 us | 137.3 KB | 2.13 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SDM new | 23.6 ms | 207 us | 977.1 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | SDM GPU | 24.6 ms | 122 us | 977.0 KB | 1.04 | CPU |
| Workers=8, Workload=WindowFrame4K | ProGPU | 43.5 ms | 1.3 ms | 2.0 MB | 1.84 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | ProGPU Readback | 77.7 ms | 4.1 ms | 508.3 MB | 3.29 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SkiaSharp | 42.4 ms | 135 us | 137.9 KB | 1.80 |  |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU | 15.7 ms | 101 us | 137.3 KB | 0.67 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrame4K | SkiaSharp GPU Readback | 39.9 ms | 122 us | 137.8 KB | 1.69 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 29.3 ms | 36.0 us | 550.7 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | SDM GPU | 31.2 ms | 607 us | 550.6 KB | 1.06 | CPU |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU | 48.9 ms | 1.8 ms | 2.0 MB | 1.67 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | ProGPU Readback | 80.5 ms | 2.1 ms | 508.3 MB | 2.74 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp | 47.5 ms | 446 us | 137.9 KB | 1.62 |  |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU | 18.1 ms | 101 us | 137.3 KB | 0.62 | device: GPU (Apple M1), Metal |
| Workers=8, Workload=WindowFrameZoom2 | SkiaSharp GPU Readback | 40.3 ms | 403 us | 137.8 KB | 1.37 | device: GPU (Apple M1), Metal |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 633 | 1095 | 1331 | 1.73x | 2.10x | 315.1 KB | 315.1 KB | 1.00x |  |
| DataGrid | SDM GPU | 633 | 1049 | 1281 | 1.66x | 2.03x | 315.1 KB | 315.1 KB | 0.96x | CPU |
| DataGrid | ProGPU | 158 | 208 | 245 | 1.31x | 1.55x | 3.5 MB | 3.5 MB | 0.18x | device: GPU (Apple M1), Metal |
| DataGrid | ProGPU Readback | 76.1 | 104 | 143 | 1.36x | 1.88x | 19.3 MB | 19.3 MB | 0.11x | device: GPU (Apple M1), Metal |
| DataGrid | SkiaSharp | 673 | 518 | 243 | 0.77x | 0.36x | 81.3 KB | 81.4 KB | 0.18x |  |
| DataGrid | SkiaSharp GPU | 501 | 392 | 208 | 0.78x | 0.41x | 81.3 KB | 81.4 KB | 0.16x | device: GPU (Apple M1), Metal |
| DataGrid | SkiaSharp GPU Readback | 328 | 271 | 183 | 0.83x | 0.56x | 81.3 KB | 81.4 KB | 0.14x | device: GPU (Apple M1), Metal |
| DrawScene | SDM new | 520 | 1004 | 1884 | 1.93x | 3.62x | 62 B | 18 B | 1.00x |  |
| DrawScene | SDM GPU | 517 | 1004 | 1875 | 1.94x | 3.63x | 62 B | 18 B | 0.99x | CPU |
| DrawScene | ProGPU | 255 | 309 | 328 | 1.21x | 1.29x | 236.3 KB | 236.3 KB | 0.17x | device: GPU (Apple M1), Metal |
| DrawScene | ProGPU Readback | 262 | 369 | 485 | 1.41x | 1.85x | 3.9 MB | 3.9 MB | 0.26x | device: GPU (Apple M1), Metal |
| DrawScene | SkiaSharp | 335 | 639 | 1179 | 1.91x | 3.52x | 8.3 KB | 8.3 KB | 0.63x |  |
| DrawScene | SkiaSharp GPU | 451 | 655 | 1020 | 1.45x | 2.26x | 8.3 KB | 8.3 KB | 0.54x | device: GPU (Apple M1), Metal |
| DrawScene | SkiaSharp GPU Readback | 390 | 608 | 994 | 1.56x | 2.55x | 8.3 KB | 8.3 KB | 0.53x | device: GPU (Apple M1), Metal |
| Effects | SDM new | 364 | 460 | 618 | 1.26x | 1.70x | 140.8 KB | 131.1 KB | 1.00x |  |
| Effects | SDM GPU | 365 | 465 | 600 | 1.27x | 1.65x | 140.8 KB | 130.5 KB | 0.97x | CPU |
| Effects | ProGPU | 26.9 | 45.2 | 72.2 | 1.68x | 2.68x | 15.3 MB | 15.3 MB | 0.12x | device: GPU (Apple M1), Metal |
| Effects | ProGPU Readback | 21.2 | 38.2 | 61.4 | 1.80x | 2.90x | 31.1 MB | 31.1 MB | 0.10x | device: GPU (Apple M1), Metal |
| Effects | SkiaSharp | 71.7 | 130 | 202 | 1.81x | 2.82x | 17.5 KB | 17.2 KB | 0.33x |  |
| Effects | SkiaSharp GPU | 320 | 382 | 465 | 1.20x | 1.46x | 17.1 KB | 17.1 KB | 0.75x | device: GPU (Apple M1), Metal |
| Effects | SkiaSharp GPU Readback | 319 | 388 | 358 | 1.22x | 1.12x | 17.1 KB | 17.1 KB | 0.58x | device: GPU (Apple M1), Metal |
| LoadResizeSave | SDM new | 41.6 | 79.9 | 151 | 1.92x | 3.63x | 436.1 KB | 435.6 KB | 1.00x |  |
| LoadResizeSave | SDM GPU | 41.4 | 79.6 | 150 | 1.92x | 3.63x | 436.2 KB | 435.6 KB | 0.99x | CPU |
| LoadResizeSave | ProGPU | 8.7 | 16.1 | 28.0 | 1.84x | 3.20x | 57.4 MB | 57.4 MB | 0.19x | device: GPU (Apple M1), Metal |
| LoadResizeSave | ProGPU Readback | 8.7 | 16.1 | 28.2 | 1.86x | 3.25x | 57.4 MB | 57.4 MB | 0.19x | device: GPU (Apple M1), Metal |
| LoadResizeSave | SkiaSharp | 38.3 | 70.9 | 131 | 1.85x | 3.42x | 3.0 KB | 2.6 KB | 0.87x |  |
| OpacityLayers | SDM new | 213 | 337 | 502 | 1.58x | 2.36x | 176.4 KB | 176.1 KB | 1.00x |  |
| OpacityLayers | SDM GPU | 195 | 330 | 404 | 1.70x | 2.07x | 176.4 KB | 176.1 KB | 0.80x | CPU |
| OpacityLayers | ProGPU | 26.2 | 28.0 | 29.2 | 1.07x | 1.12x | 2.3 MB | 2.3 MB | 0.06x | device: GPU (Apple M1), Metal |
| OpacityLayers | ProGPU Readback | 22.2 | 26.1 | 28.6 | 1.18x | 1.29x | 18.2 MB | 18.1 MB | 0.06x | device: GPU (Apple M1), Metal |
| OpacityLayers | SkiaSharp | 181 | 294 | 408 | 1.62x | 2.25x | 5.8 KB | 5.7 KB | 0.81x |  |
| OpacityLayers | SkiaSharp GPU | 260 | 192 | 291 | 0.74x | 1.12x | 5.7 KB | 5.7 KB | 0.58x | device: GPU (Apple M1), Metal |
| OpacityLayers | SkiaSharp GPU Readback | 136 | 166 | 256 | 1.22x | 1.88x | 5.7 KB | 5.7 KB | 0.51x | device: GPU (Apple M1), Metal |
| WindowFrame | SDM new | 694 | 1169 | 1262 | 1.68x | 1.82x | 122.1 KB | 122.0 KB | 1.00x |  |
| WindowFrame | SDM GPU | 685 | 1126 | 1191 | 1.64x | 1.74x | 122.1 KB | 122.0 KB | 0.94x | CPU |
| WindowFrame | ProGPU | 203 | 297 | 325 | 1.46x | 1.60x | 254.0 KB | 253.9 KB | 0.26x | device: GPU (Apple M1), Metal |
| WindowFrame | ProGPU Readback | 91.9 | 151 | 224 | 1.65x | 2.44x | 16.1 MB | 16.1 MB | 0.18x | device: GPU (Apple M1), Metal |
| WindowFrame | SkiaSharp | 348 | 558 | 514 | 1.60x | 1.48x | 17.2 KB | 17.1 KB | 0.41x |  |
| WindowFrame | SkiaSharp GPU | 420 | 724 | 708 | 1.72x | 1.69x | 17.2 KB | 17.1 KB | 0.56x | device: GPU (Apple M1), Metal |
| WindowFrame | SkiaSharp GPU Readback | 372 | 502 | 468 | 1.35x | 1.26x | 17.2 KB | 17.2 KB | 0.37x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SDM new | 248 | 357 | 319 | 1.44x | 1.28x | 122.1 KB | 122.1 KB | 1.00x |  |
| WindowFrame4K | SDM GPU | 240 | 347 | 359 | 1.44x | 1.49x | 122.1 KB | 122.1 KB | 1.13x | CPU |
| WindowFrame4K | ProGPU | 132 | 160 | 175 | 1.21x | 1.33x | 254.2 KB | 254.0 KB | 0.55x | device: GPU (Apple M1), Metal |
| WindowFrame4K | ProGPU Readback | 29.0 | 49.4 | 80.8 | 1.70x | 2.78x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SkiaSharp | 90.0 | 141 | 190 | 1.57x | 2.11x | 17.4 KB | 17.3 KB | 0.60x |  |
| WindowFrame4K | SkiaSharp GPU | 346 | 459 | 463 | 1.33x | 1.34x | 17.2 KB | 17.2 KB | 1.45x | device: GPU (Apple M1), Metal |
| WindowFrame4K | SkiaSharp GPU Readback | 171 | 187 | 194 | 1.09x | 1.14x | 17.3 KB | 17.2 KB | 0.61x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SDM new | 191 | 268 | 302 | 1.40x | 1.58x | 68.8 KB | 68.8 KB | 1.00x |  |
| WindowFrameZoom2 | SDM GPU | 183 | 261 | 255 | 1.43x | 1.39x | 68.8 KB | 68.8 KB | 0.84x | CPU |
| WindowFrameZoom2 | ProGPU | 101 | 129 | 148 | 1.28x | 1.48x | 254.3 KB | 254.1 KB | 0.49x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | ProGPU Readback | 27.2 | 45.7 | 75.1 | 1.68x | 2.76x | 63.5 MB | 63.5 MB | 0.25x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SkiaSharp | 79.0 | 122 | 168 | 1.55x | 2.13x | 17.5 KB | 17.3 KB | 0.56x |  |
| WindowFrameZoom2 | SkiaSharp GPU | 298 | 395 | 412 | 1.32x | 1.38x | 17.2 KB | 17.2 KB | 1.36x | device: GPU (Apple M1), Metal |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 163 | 181 | 190 | 1.11x | 1.16x | 17.3 KB | 17.2 KB | 0.63x | device: GPU (Apple M1), Metal |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 694 | 1169 | 1262 | 1048 | 1031 | 84% | 45% | 19% | 9% |
| WindowFrame | SDM GPU | 685 | 1126 | 1191 | 1030 | 1017 | 82% | 43% | 19% | 9% |
| WindowFrame | ProGPU | 203 | 297 | 325 | 350 | 363 | 73% | 40% | 22% | 11% |
| WindowFrame | ProGPU Readback | 91.9 | 151 | 224 | 301 | 317 | 82% | 61% | 41% | 22% |
| WindowFrame | SkiaSharp | 348 | 558 | 514 | 488 | 481 | 80% | 37% | 18% | 9% |
| WindowFrame | SkiaSharp GPU | 420 | 724 | 708 | 758 | 771 | 86% | 42% | 23% | 11% |
| WindowFrame | SkiaSharp GPU Readback | 372 | 502 | 468 | 493 | 478 | 68% | 31% | 17% | 8% |
| WindowFrame4K | SDM new | 248 | 357 | 319 | 339 | 320 | 72% | 32% | 17% | 8% |
| WindowFrame4K | SDM GPU | 240 | 347 | 359 | 325 | 322 | 72% | 37% | 17% | 8% |
| WindowFrame4K | ProGPU | 132 | 160 | 175 | 184 | 193 | 60% | 33% | 17% | 9% |
| WindowFrame4K | ProGPU Readback | 29.0 | 49.4 | 80.8 | 103 | 102 | 85% | 70% | 44% | 22% |
| WindowFrame4K | SkiaSharp | 90.0 | 141 | 190 | 189 | 196 | 78% | 53% | 26% | 14% |
| WindowFrame4K | SkiaSharp GPU | 346 | 459 | 463 | 509 | 551 | 66% | 33% | 18% | 10% |
| WindowFrame4K | SkiaSharp GPU Readback | 171 | 187 | 194 | 200 | 202 | 55% | 28% | 15% | 7% |
| WindowFrameZoom2 | SDM new | 191 | 268 | 302 | 273 | 269 | 70% | 40% | 18% | 9% |
| WindowFrameZoom2 | SDM GPU | 183 | 261 | 255 | 257 | 266 | 71% | 35% | 18% | 9% |
| WindowFrameZoom2 | ProGPU | 101 | 129 | 148 | 164 | 216 | 64% | 37% | 20% | 13% |
| WindowFrameZoom2 | ProGPU Readback | 27.2 | 45.7 | 75.1 | 99.4 | 114 | 84% | 69% | 46% | 26% |
| WindowFrameZoom2 | SkiaSharp | 79.0 | 122 | 168 | 168 | 169 | 77% | 53% | 27% | 13% |
| WindowFrameZoom2 | SkiaSharp GPU | 298 | 395 | 412 | 443 | 493 | 66% | 35% | 19% | 10% |
| WindowFrameZoom2 | SkiaSharp GPU Readback | 163 | 181 | 190 | 199 | 200 | 55% | 29% | 15% | 8% |
| DataGrid | SDM new | 633 | 1095 | 1331 | 1161 | 1176 | 86% | 53% | 23% | 12% |
| DataGrid | SDM GPU | 633 | 1049 | 1281 | 1053 | 1136 | 83% | 51% | 21% | 11% |
| DataGrid | ProGPU | 158 | 208 | 245 | 271 | 261 | 66% | 39% | 21% | 10% |
| DataGrid | ProGPU Readback | 76.1 | 104 | 143 | 162 | 177 | 68% | 47% | 27% | 15% |
| DataGrid | SkiaSharp | 673 | 518 | 243 | 244 | 239 | 38% | 9% | 5% | 2% |
| DataGrid | SkiaSharp GPU | 501 | 392 | 208 | 211 | 211 | 39% | 10% | 5% | 3% |
| DataGrid | SkiaSharp GPU Readback | 328 | 271 | 183 | 185 | 180 | 41% | 14% | 7% | 3% |
| OpacityLayers | SDM new | 213 | 337 | 502 | 509 | 532 | 79% | 59% | 30% | 16% |
| OpacityLayers | SDM GPU | 195 | 330 | 404 | 512 | 526 | 85% | 52% | 33% | 17% |
| OpacityLayers | ProGPU | 26.2 | 28.0 | 29.2 | 29.9 | 29.7 | 54% | 28% | 14% | 7% |
| OpacityLayers | ProGPU Readback | 22.2 | 26.1 | 28.6 | 29.9 | 30.2 | 59% | 32% | 17% | 9% |
| OpacityLayers | SkiaSharp | 181 | 294 | 408 | 439 | 426 | 81% | 56% | 30% | 15% |
| OpacityLayers | SkiaSharp GPU | 260 | 192 | 291 | 329 | 312 | 37% | 28% | 16% | 7% |
| OpacityLayers | SkiaSharp GPU Readback | 136 | 166 | 256 | 307 | 286 | 61% | 47% | 28% | 13% |
| Effects | SDM new | 364 | 460 | 618 | 622 | 680 | 63% | 43% | 21% | 12% |
| Effects | SDM GPU | 365 | 465 | 600 | 604 | 648 | 64% | 41% | 21% | 11% |
| Effects | ProGPU | 26.9 | 45.2 | 72.2 | 86.3 | 98.0 | 84% | 67% | 40% | 23% |
| Effects | ProGPU Readback | 21.2 | 38.2 | 61.4 | 72.4 | 79.9 | 90% | 72% | 43% | 24% |
| Effects | SkiaSharp | 71.7 | 130 | 202 | 227 | 231 | 91% | 70% | 39% | 20% |
| Effects | SkiaSharp GPU | 320 | 382 | 465 | 476 | 497 | 60% | 36% | 19% | 10% |
| Effects | SkiaSharp GPU Readback | 319 | 388 | 358 | 405 | 417 | 61% | 28% | 16% | 8% |
| DrawScene | SDM new | 520 | 1004 | 1884 |  |  | 96% | 91% |  |  |
| DrawScene | SDM GPU | 517 | 1004 | 1875 |  |  | 97% | 91% |  |  |
| DrawScene | ProGPU | 255 | 309 | 328 |  |  | 61% | 32% |  |  |
| DrawScene | ProGPU Readback | 262 | 369 | 485 |  |  | 70% | 46% |  |  |
| DrawScene | SkiaSharp | 335 | 639 | 1179 |  |  | 95% | 88% |  |  |
| DrawScene | SkiaSharp GPU | 451 | 655 | 1020 |  |  | 73% | 57% |  |  |
| DrawScene | SkiaSharp GPU Readback | 390 | 608 | 994 |  |  | 78% | 64% |  |  |
| LoadResizeSave | SDM new | 41.6 | 79.9 | 151 |  |  | 96% | 91% |  |  |
| LoadResizeSave | SDM GPU | 41.4 | 79.6 | 150 |  |  | 96% | 91% |  |  |
| LoadResizeSave | ProGPU | 8.7 | 16.1 | 28.0 |  |  | 92% | 80% |  |  |
| LoadResizeSave | ProGPU Readback | 8.7 | 16.1 | 28.2 |  |  | 93% | 81% |  |  |
| LoadResizeSave | SkiaSharp | 38.3 | 70.9 | 131 |  |  | 92% | 85% |  |  |
