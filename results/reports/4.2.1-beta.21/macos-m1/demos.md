# 15 animated demos on macOS ARM64 (Mac mini, Apple M1), December 31, 2026

Milliseconds per frame, 1920 x 1080: the median of 5 rounds of each round's median (180 measured frames after 60 to warm up), every other round in reverse order. SDM 4.2.1-beta.22 and SkiaSharp 4.159.0. SDM GPU is `GpuMode.Full`, SDM CPU is `GpuMode.Off`. Both GPU engines leave the frame on the GPU, and the time ends when the GPU has finished it. For SDM that wait includes a second small GPU operation (see NOTES.md). Ratios below 1 mean SDM is faster.

- **On the GPU:** SDM is more than 5% faster in 4 of the 15 demos, within 5% in 2 and more than 5% slower in 9.
- **On the CPU:** SDM is more than 5% faster in 13, within 5% in 0 and more than 5% slower in 2.

| Demo | SkiaSharp CPU | SDM CPU | SkiaSharp GPU | SDM GPU | SDM GPU / SkiaSharp GPU | SDM CPU / SkiaSharp CPU |
|---|---:|---:|---:|---:|---:|---:|
| AuroraFireworks | 34.32 | 12.02 | 4.18 | 4.82 | 1.15 | 0.35 |
| SkiaBreakout | 11.66 | 6.78 | 1.75 | 2.91 | 1.66 | 0.58 |
| NeonWaveform | 59.65 | 37.06 | 69.17 | 9.23 | 0.13 | 0.62 |
| FlowField | 7.33 | 4.69 | 6.11 | 2.27 | 0.37 | 0.64 |
| SkiaFlap | 8.27 | 1.48 | 1.14 | 1.86 | 1.63 | 0.18 |
| HyperWarp | 28.72 | 13.67 | 3.62 | 3.64 | 1.01 | 0.48 |
| KaleidoPaint | 13.84 | 7.96 | 11.44 | 7.15 | 0.63 | 0.58 |
| SkiaTris | 9.79 | 7.47 | 0.95 | 3.22 | 3.39 | 0.76 |
| SpiroHarmonograph | 49.10 | 23.82 | 9.98 | 10.10 | 1.01 | 0.49 |
| Skia2048 | 7.52 | 4.58 | 0.95 | 2.10 | 2.21 | 0.61 |
| SkiaSnake | 9.96 | 5.77 | 0.81 | 2.53 | 3.12 | 0.58 |
| LifeBloom | 29.85 | 19.00 | 5.91 | 7.75 | 1.31 | 0.64 |
| SkiaPong | 3.32 | 3.65 | 1.22 | 2.15 | 1.76 | 1.10 |
| GravityWells | 10.52 | 4.81 | 1.02 | 2.09 | 2.05 | 0.46 |
| SkiaAsteroids | 3.86 | 4.20 | 3.67 | 2.36 | 0.64 | 1.09 |

The four demos made of custom shaders are left out: SDM has none. The values of every round are in demos/r1 to r5, times.csv: engine, size, demo, average, median, 95th percentile. The engine sdmnew-Off is SDM on the CPU.
