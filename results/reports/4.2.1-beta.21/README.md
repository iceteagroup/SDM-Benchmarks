# SDM 4.2.1-beta.21 and beta.22: one round on three computers, December 31, 2026

The released packages IceTeaGroup.SystemDrawing-NT and IceTeaGroup.SystemDrawing-NT.Gpu. Everything was measured with 4.2.1-beta.21, except the Mac's graphics card, which was measured with
4.2.1-beta.22: beta.21 can't draw whole pictures on the graphics card of a Mac, and beta.22 differs from it only in the fix for that, one shader file.

There are two separate comparisons, on different tests. Don't add them up.

## A. On the CPU: 95 tests

Every library draws on the processor. SkiaSharp 4.154.0 with `SKGraphics.Init()`.

| Computer | Compared with | Tests | SDM faster | more than 5% faster | within 5% | more than 5% slower |
|---|---|---:|---:|---:|---:|---:|
| [Windows PC](windows-gpu/report.md), Core i7-8700K | GDI+ | 91 | **89** | 87 | 3 | 1 |
| Windows PC, Core i7-8700K | SkiaSharp | 95 | **82** | 82 | 6 | 7 |
| [Mac mini](macos-m1/report.md), Apple M1 | SkiaSharp | 95 | **84** | 78 | 11 | 6 |
| [Linux x64](linux-x64/report.md), cloud VM, 4 CPUs | SkiaSharp | 95 | **94** | 94 | 0 | 1 |
| Linux x64, cloud VM, 4 CPUs | SkiaSharp 3.119.1, an older version | 95 | **86** | 77 | 11 | 7 |

- **SkiaSharp 4 is slow on Linux x64.** Its older version 3.119.1 is up to 5.8 times as fast there, so the last row is the fairer one for Linux.
- "SDM faster" counts every test in which SDM took less time, however small the difference.
- In 7 of the 95 tests SkiaSharp draws something different. Without them, SDM is faster in 76 of 88 on the PC, 78 of 88 on the Mac, and on Linux in 88 of 88 against 4.154.0 and 81 of 88 against
  3.119.1. The reports name them.

## B. On the graphics card

SDM with `GpuMode.Full`: the graphics card draws the whole picture. An application has to switch this mode on. The Linux machine has no graphics card.

### B1. 15 animated demos

SDM and SkiaSharp 4.159.0, whole 1920 x 1080 frames that stay on the graphics card. Milliseconds per frame, the median of 5 rounds' medians; below 1, SDM is faster. Equal means within 5%.

| Demo | PC: SDM | SkiaSharp | SDM / SkiaSharp | Mac: SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|---:|---:|---:|
| FlowField | 3.80 | 68.16 | 0.06 | 2.27 | 6.11 | 0.37 |
| HyperWarp | 3.23 | 9.28 | 0.35 | 3.64 | 3.62 | 1.01 |
| NeonWaveform | 12.98 | 37.24 | 0.35 | 9.23 | 69.17 | 0.13 |
| KaleidoPaint | 9.76 | 21.05 | 0.46 | 7.15 | 11.44 | 0.63 |
| LifeBloom | 6.09 | 12.38 | 0.49 | 7.75 | 5.91 | 1.31 |
| SpiroHarmonograph | 13.71 | 18.16 | 0.75 | 10.10 | 9.98 | 1.01 |
| SkiaAsteroids | 2.20 | 2.60 | 0.85 | 2.36 | 3.67 | 0.64 |
| AuroraFireworks | 6.65 | 6.97 | 0.95 | 4.82 | 4.18 | 1.15 |
| GravityWells | 2.73 | 2.06 | 1.33 | 2.09 | 1.02 | 2.05 |
| SkiaBreakout | 3.39 | 2.49 | 1.36 | 2.91 | 1.75 | 1.66 |
| SkiaFlap | 2.48 | 1.76 | 1.41 | 1.86 | 1.14 | 1.63 |
| Skia2048 | 2.49 | 1.60 | 1.56 | 2.10 | 0.95 | 2.21 |
| SkiaSnake | 3.19 | 1.64 | 1.95 | 2.53 | 0.81 | 3.12 |
| SkiaTris | 3.80 | 1.89 | 2.01 | 3.22 | 0.95 | 3.39 |
| SkiaPong | 2.43 | 1.03 | 2.36 | 2.15 | 1.22 | 1.76 |
| **SDM faster / equal / slower** | | | **7 / 1 / 7** | | | **4 / 2 / 9** |

SDM leads mostly in the heavy scenes, SkiaSharp in the light ones. In SkiaSharp, NeonWaveform on the Mac and FlowField and KaleidoPaint on the PC take longer on the graphics card than on the CPU.
Four more demos are left out because they are made of custom shaders, which SDM doesn't have.

The same demos with both libraries on the CPU:

| Demo | PC: SDM | SkiaSharp | SDM / SkiaSharp | Mac: SDM | SkiaSharp | SDM / SkiaSharp |
|---|---:|---:|---:|---:|---:|---:|
| AuroraFireworks | 10.75 | 40.23 | 0.27 | 12.02 | 34.32 | 0.35 |
| SkiaFlap | 2.15 | 5.30 | 0.41 | 1.48 | 8.27 | 0.18 |
| SkiaSnake | 6.32 | 13.51 | 0.47 | 5.77 | 9.96 | 0.58 |
| GravityWells | 4.27 | 8.24 | 0.52 | 4.81 | 10.52 | 0.46 |
| NeonWaveform | 40.23 | 74.01 | 0.54 | 37.06 | 59.65 | 0.62 |
| LifeBloom | 26.61 | 43.98 | 0.61 | 19.00 | 29.85 | 0.64 |
| KaleidoPaint | 9.28 | 15.15 | 0.61 | 7.96 | 13.84 | 0.58 |
| FlowField | 7.18 | 11.41 | 0.63 | 4.69 | 7.33 | 0.64 |
| SpiroHarmonograph | 29.28 | 42.47 | 0.69 | 23.82 | 49.10 | 0.49 |
| SkiaTris | 9.42 | 12.74 | 0.74 | 7.47 | 9.79 | 0.76 |
| SkiaBreakout | 7.71 | 10.16 | 0.76 | 6.78 | 11.66 | 0.58 |
| Skia2048 | 6.27 | 7.58 | 0.83 | 4.58 | 7.52 | 0.61 |
| HyperWarp | 15.94 | 18.53 | 0.86 | 13.67 | 28.72 | 0.48 |
| SkiaPong | 3.20 | 3.40 | 0.94 | 3.65 | 3.32 | 1.10 |
| SkiaAsteroids | 4.18 | 4.12 | 1.01 | 4.20 | 3.86 | 1.09 |
| **SDM faster / equal / slower** | | | **14 / 1 / 0** | | | **13 / 0 / 2** |

### B2. The drawing tests on the graphics card

The drawing tests of A again, with every library on the graphics card. "Kept" ends when the graphics card has finished the picture; "copied back" also copies the pixels into memory. SkiaSharp 4.154.0,
ProGPU.System.Drawing.Common 0.1.0-preview.73.

| Computer | SDM against | Tests | more than 5% faster | within 5% | more than 5% slower |
|---|---|---:|---:|---:|---:|
| Windows PC, Radeon Pro WX 2100 | SkiaSharp GPU, kept | 69 | 12 | 1 | 56 |
| | SkiaSharp GPU, copied back | 69 | 30 | 3 | 36 |
| | ProGPU, kept | 64 | 35 | 0 | 29 |
| | ProGPU, copied back | 66 | 53 | 1 | 12 |
| Mac mini, Apple M1 | SkiaSharp GPU, kept | 69 | 9 | 2 | 58 |
| | SkiaSharp GPU, copied back | 69 | 18 | 3 | 48 |
| | ProGPU, kept | 68 | 63 | 0 | 5 |
| | ProGPU, copied back | 68 | 64 | 1 | 3 |

- **SkiaSharp GPU is ahead of SDM in most of these tests**, SDM is ahead of ProGPU.
- With the picture kept, SDM's time includes a second small GPU operation, because SDM has no call that only waits. SkiaSharp and ProGPU don't have that cost. It weighs most in the short tests; how much
  was not measured.
- In 2 to 10 tests of each row SDM kept the picture in memory and drew on the CPU. The reports have the counts without them.
- ProGPU failed in some tests on the PC. Those aren't counted.

## Not covered

Graphics cards other than these two, Linux with a graphics card, Direct2D, and phones. Linux ARM64, Android, iOS and WebAssembly have older reports in this repository.
Compare libraries on the same computer only, not the computers with each other.
