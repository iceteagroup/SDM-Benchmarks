# Notes on this run (January 1, 2027, Mac mini, Apple M1)

- **Hardware:** Mac mini (Macmini9,1), Apple M1, 8 CPU cores (4 performance, 4 efficiency), 8-core GPU, 16 GB memory, macOS 27.2.1 (26B131). The Metal driver is part of macOS. .NET 10.0.5 for every engine.
- **Measured with a build of commit 51cd9a5** (51cd9a5e2ec2d1bf9bc95fad5546768ce10ad5c2), made before the release. Its library code is the same as that of the released 4.2.1-beta.23 (a64b23e): between the two commits only tests/release-tests.txt differs. Raw data and logs may call it 4.2.1-pr37.1, the version number of that build. It was packed without the optional MCP server.
- **Control with the released package:** Processing and UiFrame ran once more with 4.2.1-beta.23 from nuget.org and SDM Full, 14:36:39 to about 14:38 EST. All 28 results are within 3% of the times of 51cd9a5 (0.98 to 1.01, geometric mean 1.00).
- **Times (EST):** drawing tests on the card 10:44:05 to 11:32:26, demos 11:33:20 to 11:47:49, CPU 11:48:53 to 12:17:08, control and moving shapes 14:36:37 to 14:48:38. SDM-Benchmarks is at 6dbfe41, for the control and the moving shapes at bdb7dbc.
- **Order:** one engine and one suite at a time, the engines one right after the other in each suite. In the demos every other round ran in reverse order.
- **The other libraries** are SkiaSharp 4.154.0 in the tests and 4.159.0 in the demos, ProGPU 0.1.0-preview.73, Magick.NET 15.0.0 and NetVips 3.2.0. They were measured again next to SDM.
- **Repeats:** cases with SDM / SkiaSharp between 0.92 and 1.09 in the first run, cases with a standard error above 5% (card) or 3% (CPU), and all of Processing and LargeImages ran twice more, the last time in reverse order. The report uses the median of the three. That is 23 cases on the card and 30 on the CPU. All others ran once.
- **A slow single run:** JpegEncode adobergb-icc.jpg at quality 90 took 8.84 ms in its only run, which is the value in the report. Two more runs gave 7.82 and 7.85 ms, SkiaSharp 7.97 and 7.96 ms.
- **The Effects test changed since the beta.21 round:** SDM's test now copies the backdrop with DrawImage. Its times (UiFrame and Throughput Effects) can't be compared with those in the 4.2.1-beta.21 folder.
- **"SDM drew on the CPU"** marks the tests where SDM did not use the card even in this mode.
- **The wait for the GPU** costs SDM a second small GPU operation, in the drawing tests and in the demos: SDM has no call that only waits. SkiaSharp and ProGPU wait without that.
- **No result:** MagicScaler, because its JPEG codec has no macOS build; ProGPU in LargeImages Blur and Shadow; SkiaSharp GPU in LoadResizeSave.
- **The Mac was idle.** Nobody used the keyboard or mouse. Before each run the script waited, at most 5 minutes, until no macOS service used more than 25% of a core. ANECompilerService ran during part of ProGPU's first UiFrame run. In the first of the three runs with moving shapes, backupd, mobileassetd and launchd were each seen busy once; the median of three runs limits the effect.
- **AuroraFireworks** on the GPU jumps between about 2.8 and 4.1 ms from round to round with SDM.
- **Least stable values with moving shapes** (slowest / fastest of three runs): SkiaSharp GPU 23% in DrawText Plain and 19% in DrawText Decorated, both copied back.

## Shapes drawn repeatedly

The normal tests draw the same scene again and again. SDM keeps the coverage of shapes it has drawn and reuses it in the next operation, so the normal times of FillPolygon, DrawText, DrawShapes and MapRender include that. With `BENCH_MOVING=1` no library can reuse a shape from the operation before. SkiaSharp GPU also gets slower in FillPolygon that way. These four suites ran that way with the released 4.2.1-beta.23 and SkiaSharp 4.154.0, three runs, the last in reverse order, median. The normal times are those of the main run.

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

