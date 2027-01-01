# SDM 4.2.1-beta.23: one round on three computers, January 1, 2027

The packages IceTeaGroup.SystemDrawing-NT and IceTeaGroup.SystemDrawing-NT.Gpu. The numbers were measured with a build of commit 51cd9a5, shortly before the release. The released 4.2.1-beta.23 (a64b23e) has the same library code, and a control run of 28 tests with the package from nuget.org on the Mac matched within 3%.

Reports: [Windows](windows-gpu/report.md), [macOS](macos-m1/report.md), [Linux x64](linux-x64/report.md).

There are two separate comparisons, on different tests. Don't add them up. Ratios are SDM time / other time: below 1, SDM is faster.

## A. On the CPU: 95 tests

Every library draws on the processor.

| Computer | Compared with | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---|---:|---:|---:|---:|---:|
| Windows PC, Core i7-8700K | GDI+ | 91 | **89** | 88 | 2 | 1 |
| Windows PC, Core i7-8700K | SkiaSharp 4.154.0 | 95 | **82** | 82 | 4 | 9 |
| Mac mini, Apple M1 | SkiaSharp 4.154.0 | 95 | **83** | 77 | 10 | 8 |
| Linux x64, cloud VM, 4 CPUs | SkiaSharp 4.154.0 | 95 | **94** | 94 | 0 | 1 |
| Linux x64, cloud VM, 4 CPUs | SkiaSharp 3.119.1, an older version | 95 | **83** | 79 | 8 | 8 |

- **SkiaSharp 4 is slow on Linux x64.** Its older version 3.119.1 is up to 5.7 times as fast there, so the last row is the fairer one for Linux.
- "SDM faster" counts every test in which SDM took less time, however small the difference.
- In 7 of the 95 tests SkiaSharp draws something different. The reports name them and have the counts without them.
- The CPU results are about the same as those of beta.21. What changed in beta.23 is the graphics card.

## B. On the graphics card

SDM with `GpuMode.Full`: the graphics card draws the whole picture. An application has to switch this mode on. The Linux machine has no graphics card.

### B1. 15 animated demos

SDM and SkiaSharp 4.159.0, whole 1920 x 1080 frames that stay on the graphics card. Milliseconds per frame, the median of 5 rounds' medians. Equal means within 5%. With beta.21 and beta.22 it was 7 / 1 / 7 on
the PC and 4 / 2 / 9 on the Mac.

| Demo | PC: SDM | SkiaSharp | SDM / SkiaSharp | Mac: SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|---:|---:|---:|
| FlowField | 2.40 | 68.09 | 0.04 | 1.73 | 6.08 | 0.28 |
| NeonWaveform | 8.33 | 37.45 | 0.22 | 7.74 | 69.79 | 0.11 |
| HyperWarp | 2.24 | 9.38 | 0.24 | 2.06 | 3.61 | 0.57 |
| LifeBloom | 3.10 | 12.04 | 0.26 | 3.83 | 5.81 | 0.66 |
| KaleidoPaint | 9.43 | 21.24 | 0.44 | 6.49 | 11.29 | 0.57 |
| SkiaAsteroids | 1.27 | 2.61 | 0.49 | 1.42 | 3.77 | 0.38 |
| SpiroHarmonograph | 10.87 | 18.76 | 0.58 | 8.25 | 9.96 | 0.83 |
| GravityWells | 1.44 | 2.11 | 0.68 | 0.98 | 1.04 | 0.94 |
| SkiaFlap | 1.51 | 2.11 | 0.72 | 0.91 | 1.15 | 0.79 |
| SkiaBreakout | 1.89 | 2.49 | 0.76 | 1.53 | 1.82 | 0.84 |
| SkiaSnake | 1.31 | 1.64 | 0.80 | 0.71 | 0.84 | 0.85 |
| SkiaTris | 1.59 | 1.90 | 0.84 | 1.14 | 0.99 | 1.15 |
| Skia2048 | 1.38 | 1.63 | 0.85 | 0.80 | 0.96 | 0.83 |
| SkiaPong | 0.97 | 1.07 | 0.91 | 0.66 | 1.20 | 0.55 |
| AuroraFireworks | 6.41 | 6.98 | 0.92 | 2.87 | 4.29 | 0.67 |
| **SDM faster / equal / slower** | | | **15 / 0 / 0** | | | **14 / 0 / 1** |

Four more demos are left out because they are made of custom shaders, which SDM doesn't have.

The same demos with both libraries on the CPU (on Linux SDM is faster in all 15, see its report):

| Demo | PC: SDM | SkiaSharp | SDM / SkiaSharp | Mac: SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|---:|---:|---:|
| AuroraFireworks | 10.79 | 40.10 | 0.27 | 11.62 | 34.35 | 0.34 |
| SkiaFlap | 2.18 | 5.48 | 0.40 | 1.47 | 8.26 | 0.18 |
| SkiaSnake | 6.21 | 13.60 | 0.46 | 5.62 | 10.00 | 0.56 |
| GravityWells | 4.26 | 8.60 | 0.50 | 4.78 | 10.57 | 0.45 |
| NeonWaveform | 39.63 | 74.98 | 0.53 | 37.10 | 59.81 | 0.62 |
| KaleidoPaint | 9.29 | 15.40 | 0.60 | 8.07 | 13.84 | 0.58 |
| LifeBloom | 27.02 | 44.21 | 0.61 | 19.14 | 29.96 | 0.64 |
| FlowField | 7.20 | 11.41 | 0.63 | 4.74 | 7.31 | 0.65 |
| SpiroHarmonograph | 29.00 | 42.88 | 0.68 | 23.75 | 49.17 | 0.48 |
| SkiaTris | 9.30 | 12.84 | 0.72 | 7.32 | 9.77 | 0.75 |
| SkiaBreakout | 7.89 | 10.03 | 0.79 | 6.81 | 11.72 | 0.58 |
| Skia2048 | 6.14 | 7.64 | 0.80 | 4.53 | 7.51 | 0.60 |
| HyperWarp | 16.14 | 18.59 | 0.87 | 13.61 | 28.73 | 0.47 |
| SkiaPong | 3.11 | 3.45 | 0.90 | 3.56 | 3.31 | 1.08 |
| SkiaAsteroids | 4.10 | 4.19 | 0.98 | 4.17 | 3.86 | 1.08 |
| **SDM faster / equal / slower** | | | **14 / 1 / 0** | | | **13 / 0 / 2** |

### B2. The drawing tests on the graphics card

The drawing tests of A again, with every library on the graphics card. "Kept" ends when the graphics card has finished the picture; "copied back" also copies the pixels into memory. SkiaSharp 4.154.0,
ProGPU.System.Drawing.Common 0.1.0-preview.73.

| Computer | SDM against | Tests | more than 5% faster | within 5% | more than 5% slower | before (beta.21 / 22) |
|---|---|---:|---:|---:|---:|---:|
| Windows PC, Radeon Pro WX 2100 | SkiaSharp GPU, kept | 69 | 49 | 6 | 14 | 12 / 1 / 56 |
| | SkiaSharp GPU, copied back | 69 | 67 | 0 | 2 | 30 / 3 / 36 |
| | ProGPU, kept | 64 | 63 | 0 | 1 | 35 / 0 / 29 |
| | ProGPU, copied back | 66 | 66 | 0 | 0 | 53 / 1 / 12 |
| Mac mini, Apple M1 | SkiaSharp GPU, kept | 69 | 66 | 1 | 2 | 9 / 2 / 58 |
| | SkiaSharp GPU, copied back | 69 | 64 | 1 | 4 | 18 / 3 / 48 |
| | ProGPU, kept | 68 | 68 | 0 | 0 | 63 / 0 / 5 |
| | ProGPU, copied back | 68 | 68 | 0 | 0 | 64 / 1 / 3 |

- SkiaSharp's short times on the PC's graphics card jump between two levels. Against its fastest result of all runs, "kept" is 40 / 7 / 22 instead of 49 / 6 / 14.
- In 1 (kept) and 9 (copied back) of the 69 tests on the PC, SDM drew on the CPU.
- The Effects tests changed since beta.21: SDM now copies the background on the graphics card, as the SkiaSharp test does. Part of their gain comes from that.
- With the picture kept, SDM's time includes a second small GPU operation, because SDM has no call that only waits. SkiaSharp and ProGPU don't have that cost.
- ProGPU failed in some tests on the PC. Those aren't counted.

### Shapes that move

SDM keeps the coverage of paths and outlines that are drawn again in the same place, and the tests above draw the same scene again and again. That is normal for a window or a map that is redrawn, but the
first drawing of a shape is slower. So the 14 tests of FillPolygon, DrawText, DrawShapes and MapRender also ran on the Mac with `BENCH_MOVING=1`, where the scene moves by less than a pixel in every operation and no library can
reuse a shape. SDM is then faster than SkiaSharp in 12 of 14 with the picture kept (14 of 14 without moving), and in 12 of 14 copied back (the same as without moving). The tests that change most, in ms:

| Test on the Mac, picture kept | SDM, same place | SDM, moving | SkiaSharp, moving | SDM / SkiaSharp, same place | SDM / SkiaSharp, moving |
|---|---:|---:|---:|---:|---:|
| DrawText Outlined | 1.45 | 8.87 | 5.03 | 0.28 | **1.76** |
| DrawShapes FillPathGradientBrush | 0.58 | 0.61 | 0.57 | 0.93 | **1.07** |
| FillPolygon all-states | 2.91 | 11.8 | 15.1 | 0.83 | 0.78 |
| DrawShapes FillRectangle | 1.04 | 1.66 | 2.24 | 0.43 | 0.74 |
| MapRender | 1.79 | 5.05 | 9.01 | 0.21 | 0.56 |
| FillPolygon mississippi | 0.41 | 0.67 | 1.41 | 0.68 | 0.48 |
| FillPolygon utah | 0.34 | 0.41 | 1.33 | 0.58 | 0.31 |

All of them are in [the Mac's notes](macos-m1/NOTES.md). This was not measured on the PC.

## Not covered

Graphics cards other than these two, Linux with a graphics card, Direct2D, and phones. Linux ARM64, Android, iOS and WebAssembly have older reports in this repository.
Compare libraries on the same computer only, not the computers with each other.
