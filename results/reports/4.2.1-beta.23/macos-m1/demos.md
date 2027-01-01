# 15 animated demos on macOS ARM64 (Mac mini, Apple M1), January 1, 2027

Milliseconds per frame, 1920 x 1080: the median of 5 rounds of each round's median (180 measured frames after 60 to warm up), every other round in reverse order. SDM 4.2.1-beta.23 (a build of commit 51cd9a5, see NOTES.md) and SkiaSharp 4.159.0. SDM GPU is `GpuMode.Full`, SDM CPU is `GpuMode.Off`. Both GPU engines leave the frame on the GPU, and the time ends when the GPU has finished it. For SDM that wait includes a second small GPU operation (see NOTES.md). Ratios below 1 mean SDM is faster.

- **On the GPU:** SDM is more than 5% faster in 14 of the 15 demos, within 5% in 0 and more than 5% slower in 1.
- **On the CPU:** SDM is more than 5% faster in 13 of the 15 demos, within 5% in 0 and more than 5% slower in 2.

| Demo | SkiaSharp CPU | SDM CPU | SkiaSharp GPU | SDM GPU | SDM GPU / SkiaSharp GPU | SDM CPU / SkiaSharp CPU |
|---|---:|---:|---:|---:|---:|---:|
| AuroraFireworks | 34.35 | 11.62 | 4.29 | 2.87 | 0.67 | 0.34 |
| SkiaBreakout | 11.72 | 6.81 | 1.82 | 1.53 | 0.84 | 0.58 |
| NeonWaveform | 59.81 | 37.10 | 69.79 | 7.74 | 0.11 | 0.62 |
| FlowField | 7.31 | 4.74 | 6.08 | 1.73 | 0.28 | 0.65 |
| SkiaFlap | 8.26 | 1.47 | 1.15 | 0.91 | 0.79 | 0.18 |
| HyperWarp | 28.73 | 13.61 | 3.61 | 2.06 | 0.57 | 0.47 |
| KaleidoPaint | 13.84 | 8.07 | 11.29 | 6.49 | 0.57 | 0.58 |
| SkiaTris | 9.77 | 7.32 | 0.99 | 1.14 | 1.15 | 0.75 |
| SpiroHarmonograph | 49.17 | 23.75 | 9.96 | 8.25 | 0.83 | 0.48 |
| Skia2048 | 7.51 | 4.53 | 0.96 | 0.80 | 0.83 | 0.60 |
| SkiaSnake | 10.00 | 5.62 | 0.84 | 0.71 | 0.85 | 0.56 |
| LifeBloom | 29.96 | 19.14 | 5.81 | 3.83 | 0.66 | 0.64 |
| SkiaPong | 3.31 | 3.56 | 1.20 | 0.66 | 0.55 | 1.08 |
| GravityWells | 10.57 | 4.78 | 1.04 | 0.98 | 0.94 | 0.45 |
| SkiaAsteroids | 3.86 | 4.17 | 3.77 | 1.42 | 0.38 | 1.08 |

The four demos made of custom shaders are left out: SDM has none. The values of every round are in demos/r1 to r5, times.csv: engine, size, demo, average, median, 95th percentile. The engine sdmnew-Off is SDM on the CPU.
