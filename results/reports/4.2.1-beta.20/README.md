# SDM 4.2.1-beta.20: one round on three computers, December 30 and 31, 2026

The released packages IceTeaGroup.SystemDrawing-NT and IceTeaGroup.SystemDrawing-NT.Gpu 4.2.1-beta.20 from nuget.org. Everything was measured anew.
There are two separate comparisons, on different tests. Don't add them up.

## A. On the CPU: 95 tests

Every library draws on the processor. SkiaSharp 4.154.0 with `SKGraphics.Init()`.

| Computer | Compared with | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---|---:|---:|---:|---:|---:|
| [Windows PC](windows-gpu/report.md), Core i7-8700K | GDI+ | 91 | **89** | 87 | 4 | 0 |
| Windows PC, Core i7-8700K | SkiaSharp | 95 | **83** | 82 | 6 | 7 |
| [Mac mini](macos-m1/report.md), Apple M1 | SkiaSharp | 95 | **83** | 78 | 10 | 7 |
| [Linux x64](linux-x64/report.md), cloud VM, 4 CPUs | SkiaSharp | 95 | **94** | 94 | 0 | 1 |
| Linux x64, cloud VM, 4 CPUs | SkiaSharp 3.119.1, an older version | 95 | **76** | 71 | 12 | 12 |

- **SkiaSharp 4 is slow on Linux x64.** Its older version 3.119.1 is up to 5.6 times as fast there, so the last row is the fairer one for Linux.
- "SDM faster" counts every test in which SDM took less time, however small the difference.
- In 7 of the 95 tests SkiaSharp draws something different. Without them, SDM is faster in 77 of 88 on the PC, 78 of 88 on the Mac, and on Linux 88 of 88 against 4.154.0
  and 71 of 88 against 3.119.1. The reports name them.

## B. On the graphics card: 15 animated demos

SDM (`GpuMode.Full`) and SkiaSharp 4.159.0 both draw whole 1920 x 1080 frames on the graphics card. Milliseconds per frame, median of 5 rounds; below 1, SDM is faster.

| Demo | Mac: SDM | SkiaSharp | SDM / SkiaSharp | PC: SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|---:|---:|---:|
| NeonWaveform | 9.15 | 69.98 | 0.13 | 14.40 | 37.40 | 0.39 |
| FlowField | 2.13 | 6.10 | 0.35 | 3.86 | 68.48 | 0.06 |
| KaleidoPaint | 5.84 | 11.40 | 0.51 | 9.41 | 20.96 | 0.45 |
| SkiaAsteroids | 2.27 | 3.58 | 0.63 | 2.58 | 2.59 | 1.00 |
| HyperWarp | 3.04 | 3.62 | 0.84 | 3.96 | 9.33 | 0.42 |
| LifeBloom | 5.45 | 5.86 | 0.93 | 8.16 | 11.79 | 0.69 |
| SpiroHarmonograph | 9.45 | 9.96 | 0.95 | 13.70 | 18.49 | 0.74 |
| AuroraFireworks | 4.24 | 4.08 | 1.04 | 6.40 | 6.91 | 0.93 |
| SkiaFlap | 1.73 | 1.15 | 1.50 | 3.08 | 2.11 | 1.46 |
| SkiaPong | 2.07 | 1.18 | 1.75 | 2.70 | 1.12 | 2.41 |
| GravityWells | 1.92 | 1.02 | 1.88 | 2.79 | 2.14 | 1.30 |
| SkiaBreakout | 3.34 | 1.75 | 1.91 | 4.64 | 2.48 | 1.87 |
| Skia2048 | 1.98 | 0.95 | 2.08 | 2.65 | 1.62 | 1.64 |
| SkiaTris | 3.42 | 0.95 | 3.60 | 5.11 | 1.92 | 2.66 |
| SkiaSnake | 3.22 | 0.80 | 4.03 | 3.62 | 1.64 | 2.21 |
| **SDM faster / equal / slower** | | | **7 / 1 / 7** | | | **7 / 1 / 7** |

Equal means within 5%. SDM leads mostly in the heavy scenes, SkiaSharp in the light ones. SkiaSharp's GPU times vary more between runs than the others.
The four demos made of custom shaders are left out, because SDM has none. The Linux machine has no graphics card.

**On the CPU, SDM is slow in these demos.** Filling a whole window with a `PathGradientBrush` made from an ellipse takes SDM about 180 ms there, so on the PC 10 of the 15 demos needed 163 to 656 ms
per frame. The 95 tests have only a small path gradient and don't show this.
