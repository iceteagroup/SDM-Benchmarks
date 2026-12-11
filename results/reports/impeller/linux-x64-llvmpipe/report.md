# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SDM new (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC and Impeller are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
impeller: Impeller standalone SDK (API 1.4.0, Flutter engine 95122026668d), OpenGL ES backend; software: llvmpipe (LLVM 20.1.2, 256 bits) (OpenGL ES 3.2 Mesa 25.2.8-0ubuntu0.24.04.5, Mesa); library from tools/get-impeller.sh
cpu: Intel(R) Xeon(R) Processor @ 2.10GHz (4 threads), cloud container, no GPU; SDM 4.2 build 39d5e45 (bench/lib/sdm), SkiaSharp 4.154.0
```

## Overview

| Suite | Case | SDM new | Impeller | Impeller Readback | SkiaSharp |
|---|---|---:|---:|---:|---:|
| FillPolygon | Case=all-states | 32.7 ms | 108 ms (3.31x) | 117 ms (3.59x) | 65.1 ms (1.99x) |
| FillPolygon | Case=mississippi | 494 us | 2.3 ms (4.68x) | 2.9 ms (5.92x) | 1.1 ms (2.14x) |
| FillPolygon | Case=utah | 527 us | 2.1 ms (3.89x) | 2.7 ms (5.21x) | 823 us (1.56x) |
| DrawText | Case=Decorated | 502 us | 4.1 ms (8.26x) | 4.6 ms (9.26x) | 3.0 ms (5.95x) |
| DrawText | Case=Outlined | 16.7 ms | n/a | n/a | 42.4 ms (2.54x) |
| DrawText | Case=Plain | 510 us | 3.0 ms (5.82x) | 3.2 ms (6.37x) | 2.4 ms (4.73x) |
| DrawText | Case=RepeatedGlyphs | 481 us | 3.3 ms (6.94x) | 3.4 ms (7.03x) | 3.3 ms (6.78x) |
| DrawShapes | Case=DrawBeziers | 6.8 ms | 4.9 ms (0.71x) | 4.4 ms (0.65x) | 23.5 ms (3.45x) |
| DrawShapes | Case=DrawPolygon | 1.2 ms | 1.1 ms (0.95x) | 1.4 ms (1.14x) | 4.5 ms (3.79x) |
| DrawShapes | Case=EllipseStressTest | 13.3 ms | 27.0 ms (2.03x) | 27.4 ms (2.06x) | 68.2 ms (5.13x) |
| DrawShapes | Case=FillPathGradientBrush | 2.8 ms | 2.4 ms (0.86x) | 2.6 ms (0.94x) | 7.8 ms (2.77x) |
| DrawShapes | Case=FillRectangle | 748 us | 12.3 ms (16.41x) | 13.4 ms (17.89x) | 1.6 ms (2.13x) |
| DrawShapes | Case=FillWithPattern | 283 us | 1.4 ms (5.12x) | 1.9 ms (6.82x) | 12.5 ms (44.12x) |
| MapRender | - | 30.9 ms | 32.4 ms (1.05x) | 35.7 ms (1.16x) | 87.6 ms (2.84x) |
| UiFrame | Case=AnimationTick | 6.2 ms | 11.1 ms (1.78x) | 12.2 ms (1.96x) | 23.2 ms (3.72x) |
| UiFrame | Case=DataGrid | 14.0 ms | 20.1 ms (1.44x) | 22.2 ms (1.58x) | 9.6 ms (0.69x) |
| UiFrame | Case=DirtyRegion | 372 us | 6.3 ms (16.99x) | 6.7 ms (18.04x) | 621 us (1.67x) |
| UiFrame | Case=Effects | 40.1 ms | 40.1 ms (1.00x) | 45.9 ms (1.15x) | 24.4 ms (0.61x) |
| UiFrame | Case=OpacityLayers | 28.0 ms | 75.7 ms (2.70x) | 80.7 ms (2.88x) | 74.1 ms (2.64x) |
| UiFrame | Case=WindowFrame-1080p | 6.7 ms | 10.1 ms (1.50x) | 12.3 ms (1.84x) | 22.2 ms (3.32x) |
| UiFrame | Case=WindowFrame-4K | 16.8 ms | 23.4 ms (1.40x) | 29.2 ms (1.74x) | 82.4 ms (4.91x) |
| UiFrame | Case=WindowFrameZoom-1.25 | 6.6 ms | 15.3 ms (2.31x) | 16.9 ms (2.54x) | 38.1 ms (5.74x) |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.4 ms | 19.2 ms (2.27x) | 22.0 ms (2.61x) | 50.6 ms (5.99x) |
| UiFrame | Case=WindowFrameZoom-2.0 | 13.4 ms | 27.7 ms (2.07x) | 35.5 ms (2.66x) | 86.9 ms (6.51x) |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 32.7 ms | 772 us | 322 B | 1.00 |  |
| Case=all-states | Impeller | 108 ms | 824 us | 960 B | 3.31 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=all-states | Impeller Readback | 117 ms | 323 us | 960 B | 3.59 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=all-states | SkiaSharp | 65.1 ms | 342 us | 480 B | 1.99 |  |
| Case=mississippi | SDM new | 494 us | 2.4 us | 4 B | 1.00 |  |
| Case=mississippi | Impeller | 2.3 ms | 57.4 us | 15 B | 4.68 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=mississippi | Impeller Readback | 2.9 ms | 28.2 us | 15 B | 5.92 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=mississippi | SkiaSharp | 1.1 ms | 23.1 us | 6 B | 2.14 |  |
| Case=utah | SDM new | 527 us | 16.3 us | 4 B | 1.00 |  |
| Case=utah | Impeller | 2.1 ms | 25.8 us | 12 B | 3.89 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=utah | Impeller Readback | 2.7 ms | 31.6 us | 15 B | 5.21 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=utah | SkiaSharp | 823 us | 21.9 us | 5 B | 1.56 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 502 us | 4.2 us | 1.2 KB | 1.00 |  |
| Case=Decorated | Impeller | 4.1 ms | 130 us | 32 B | 8.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=Decorated | Impeller Readback | 4.6 ms | 98.2 us | 33 B | 9.26 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=Decorated | SkiaSharp | 3.0 ms | 105 us | 4.1 KB | 5.95 |  |
| Case=Outlined | SDM new | 16.7 ms | 33.0 us | 2.4 MB | 1.00 |  |
| Case=Outlined | Impeller | n/a |  |  |  | not applicable: the Impeller SDK has no API for glyph outlines (text to path); not approximated |
| Case=Outlined | Impeller Readback | n/a |  |  |  | not applicable: the Impeller SDK has no API for glyph outlines (text to path); not approximated |
| Case=Outlined | SkiaSharp | 42.4 ms | 95.3 us | 2.4 KB | 2.54 |  |
| Case=Plain | SDM new | 510 us | 7.0 us | 4 B | 1.00 |  |
| Case=Plain | Impeller | 3.0 ms | 42.0 us | 19 B | 5.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=Plain | Impeller Readback | 3.2 ms | 33.9 us | 21 B | 6.37 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=Plain | SkiaSharp | 2.4 ms | 100 us | 4.1 KB | 4.73 |  |
| Case=RepeatedGlyphs | SDM new | 481 us | 5.1 us | 4 B | 1.00 |  |
| Case=RepeatedGlyphs | Impeller | 3.3 ms | 57.7 us | 20 B | 6.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=RepeatedGlyphs | Impeller Readback | 3.4 ms | 62.8 us | 20 B | 7.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=RepeatedGlyphs | SkiaSharp | 3.3 ms | 108 us | 4.1 KB | 6.78 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.8 ms | 63.7 us | 241.9 KB | 1.00 |  |
| Case=DrawBeziers | Impeller | 4.9 ms | 85.7 us | 0 B | 0.71 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DrawBeziers | Impeller Readback | 4.4 ms | 93.8 us | 40 B | 0.65 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DrawBeziers | SkiaSharp | 23.5 ms | 307 us | 16.4 KB | 3.45 |  |
| Case=DrawPolygon | SDM new | 1.2 ms | 16.2 us | 25.0 KB | 1.00 |  |
| Case=DrawPolygon | Impeller | 1.1 ms | 10.7 us | 7 B | 0.95 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DrawPolygon | Impeller Readback | 1.4 ms | 10.8 us | 9 B | 1.14 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DrawPolygon | SkiaSharp | 4.5 ms | 36.4 us | 7.1 KB | 3.79 |  |
| Case=EllipseStressTest | SDM new | 13.3 ms | 35.7 us | 94 B | 1.00 |  |
| Case=EllipseStressTest | Impeller | 27.0 ms | 392 us | 240 B | 2.03 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=EllipseStressTest | Impeller Readback | 27.4 ms | 770 us | 240 B | 2.06 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=EllipseStressTest | SkiaSharp | 68.2 ms | 729 us | 312 B | 5.13 |  |
| Case=FillPathGradientBrush | SDM new | 2.8 ms | 9.7 us | 6.4 KB | 1.00 |  |
| Case=FillPathGradientBrush | Impeller | 2.4 ms | 59.7 us | 16 B | 0.86 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=FillPathGradientBrush | Impeller Readback | 2.6 ms | 26.2 us | 17 B | 0.94 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=FillPathGradientBrush | SkiaSharp | 7.8 ms | 32.1 us | 865 B | 2.77 |  |
| Case=FillRectangle | SDM new | 748 us | 2.0 us | 4 B | 1.00 |  |
| Case=FillRectangle | Impeller | 12.3 ms | 298 us | 87 B | 16.41 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=FillRectangle | Impeller Readback | 13.4 ms | 197 us | 96 B | 17.89 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=FillRectangle | SkiaSharp | 1.6 ms | 30.7 us | 6 B | 2.13 |  |
| Case=FillWithPattern | SDM new | 283 us | 2.3 us | 402 B | 1.00 |  |
| Case=FillWithPattern | Impeller | 1.4 ms | 23.5 us | 0 B | 5.12 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=FillWithPattern | Impeller Readback | 1.9 ms | 55.3 us | 12 B | 6.82 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=FillWithPattern | SkiaSharp | 12.5 ms | 28.8 us | 244 B | 44.12 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 30.9 ms | 604 us | 1.5 MB | 1.00 |  |
| - | Impeller | 32.4 ms | 850 us | 240 B | 1.05 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| - | Impeller Readback | 35.7 ms | 539 us | 240 B | 1.16 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| - | SkiaSharp | 87.6 ms | 987 us | 568 B | 2.84 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SDM new | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.2 ms | 193 us | 657.0 KB | 1.00 | worst frame 11.63 ms, p99 11.24 ms, over 164 frames |
| Case=AnimationTick | Impeller | 11.1 ms | 106 us | 74 B | 1.78 | worst frame 17.11 ms, p99 16.94 ms, over 113 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=AnimationTick | Impeller Readback | 12.2 ms | 286 us | 96 B | 1.96 | worst frame 16.46 ms, p99 16.46 ms, over 88 frames; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=AnimationTick | SkiaSharp | 23.2 ms | 291 us | 17.3 KB | 3.72 | worst frame 30.89 ms, p99 30.89 ms, over 54 frames |
| Case=DataGrid | SDM new | 14.0 ms | 545 us | 1.4 MB | 1.00 |  |
| Case=DataGrid | Impeller | 20.1 ms | 306 us | 137 B | 1.44 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DataGrid | Impeller Readback | 22.2 ms | 198 us | 137 B | 1.58 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DataGrid | SkiaSharp | 9.6 ms | 113 us | 81.3 KB | 0.69 |  |
| Case=DirtyRegion | SDM new | 372 us | 4.7 us | 144.7 KB | 1.00 |  |
| Case=DirtyRegion | Impeller | 6.3 ms | 149 us | 44 B | 16.99 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DirtyRegion | Impeller Readback | 6.7 ms | 102 us | 48 B | 18.04 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=DirtyRegion | SkiaSharp | 621 us | 5.5 us | 2.8 KB | 1.67 |  |
| Case=Effects | SDM new | 40.1 ms | 395 us | 628.1 KB | 1.00 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | Impeller | 40.1 ms | 732 us | 240 B | 1.00 | different implementations: Impeller blur mask filter on the offset shape (drop shadow) and SaveLayer backdrop blur filter; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=Effects | Impeller Readback | 45.9 ms | 1.1 ms | 240 B | 1.15 | different implementations: Impeller blur mask filter on the offset shape (drop shadow) and SaveLayer backdrop blur filter; device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=Effects | SkiaSharp | 24.4 ms | 338 us | 17.2 KB | 0.61 | different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop) |
| Case=OpacityLayers | SDM new | 28.0 ms | 82.4 us | 13.9 MB | 1.00 |  |
| Case=OpacityLayers | Impeller | 75.7 ms | 1.5 ms | 480 B | 2.70 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=OpacityLayers | Impeller Readback | 80.7 ms | 2.1 ms | 480 B | 2.88 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=OpacityLayers | SkiaSharp | 74.1 ms | 1.8 ms | 6.1 KB | 2.64 |  |
| Case=WindowFrame-1080p | SDM new | 6.7 ms | 183 us | 655.2 KB | 1.00 |  |
| Case=WindowFrame-1080p | Impeller | 10.1 ms | 137 us | 80 B | 1.50 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrame-1080p | Impeller Readback | 12.3 ms | 87.8 us | 80 B | 1.84 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrame-1080p | SkiaSharp | 22.2 ms | 203 us | 17.2 KB | 3.32 |  |
| Case=WindowFrame-4K | SDM new | 16.8 ms | 464 us | 655.4 KB | 1.00 |  |
| Case=WindowFrame-4K | Impeller | 23.4 ms | 693 us | 137 B | 1.40 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrame-4K | Impeller Readback | 29.2 ms | 777 us | 240 B | 1.74 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrame-4K | SkiaSharp | 82.4 ms | 1.1 ms | 17.6 KB | 4.91 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 6.6 ms | 156 us | 656.9 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | Impeller | 15.3 ms | 233 us | 107 B | 2.31 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrameZoom-1.25 | Impeller Readback | 16.9 ms | 231 us | 107 B | 2.54 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 38.1 ms | 658 us | 17.3 KB | 5.74 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 8.4 ms | 35.6 us | 659.7 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | Impeller | 19.2 ms | 138 us | 120 B | 2.27 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrameZoom-1.5 | Impeller Readback | 22.0 ms | 514 us | 137 B | 2.61 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 50.6 ms | 280 us | 17.3 KB | 5.99 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 13.4 ms | 412 us | 599.9 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | Impeller | 27.7 ms | 557 us | 240 B | 2.07 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrameZoom-2.0 | Impeller Readback | 35.5 ms | 516 us | 240 B | 2.66 | device: software (llvmpipe (LLVM 20.1.2, 256 bits)), OpenGL ES, llvmpipe threads 4 (one per core) |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 86.9 ms | 627 us | 17.6 KB | 6.51 |  |
