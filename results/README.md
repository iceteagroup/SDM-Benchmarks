<p align="center">
<a href="https://systemdrawing-nt.org"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/results-dark.svg"><img src="../docs/images/banner/results-light.svg" alt="System.Drawing.Managed on Windows, Linux and macOS, measured December 2026: every platform, every number." width="100%"></picture></a>
<br>
<a href="https://systemdrawing-nt.org/doom"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/doom-dark.svg"><img src="../docs/images/banner/doom-light.svg" alt="Doom" width="25%"></picture></a><a href="https://systemdrawing-nt.org/performance"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/performance-dark.svg"><img src="../docs/images/banner/performance-light.svg" alt="Performance" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/examples/svg/"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/examples-dark.svg"><img src="../docs/images/banner/examples-light.svg" alt="Examples" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/docs-dark.svg"><img src="../docs/images/banner/docs-light.svg" alt="Docs" width="25%"></picture></a>
</p>

# System.Drawing.Managed benchmarks

The current numbers come from three rounds on GitHub's runners (`.github/workflows/bench.yml`, and `mobile.yml` for
Android and iOS), against GDI+
(System.Drawing.Common on Windows) and SkiaSharp:
- **Linux ARM64 and macOS:** System.Drawing.Managed (SDM) 4.2.1-beta.13 from nuget.org, December 26, 2026
  ([run 52015334875](https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52015334875)). It has the ARM64 vector
  code of December 20 and the faster blur and image rotation of December 26.
- **Android and iOS:** the same 4.2.1-beta.13 package, December 26, 2026, on the Android emulator
  ([run 52018127890](https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52018127890)) and the iOS Simulator
  ([run 52018129816](https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52018129816)).
- **Windows and Linux x64:** the same 4.2.1-beta.13 package, December 30, 2026
  ([run 52749136791](https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52749136791)), the first round in which
  SkiaSharp is set up with `SKGraphics.Init()`: see [SkiaSharp on x64](#skiasharp-on-x64).

Direct2D and WPF were not part of them: their numbers are from earlier rounds of SDM 4.2 (see
[Earlier rounds](#earlier-rounds)). Each report lists its machine, OS, SDM build and .NET version.

## How to read the numbers
- Each case shows the mean time per operation and, in brackets, the **ratio to the baseline**.
- **Baseline:** GDI+ on Windows, and SkiaSharp on Linux, macOS, Android and iOS.
- **A ratio below 1 means SDM is faster than the baseline**, and above 1 means slower.
- Compare ratios within one machine only. The absolute times of different machines can't be compared.
- "Allocated" is managed memory only. Native memory (GDI+, SkiaSharp) isn't counted in the speed reports; the
  Windows memory report measures total process memory.

## Files

| Platform | Machine | Report |
|---|---|---|
| Windows x64 | AMD EPYC 9V74, 4 cores, Windows Server 2025 | `reports/windows/report.md` |
| Windows x64, memory | same | `reports/windows/memory-report.md` |
| Linux x64 | Intel Xeon Platinum 8573C, 4 cores, Ubuntu 26.04 | `reports/linux-x64/report.md` |
| Linux ARM64 | Arm Neoverse-N2, 4 cores, Ubuntu 24.04 | `reports/linux-arm64/report.md` |
| macOS ARM64 | Apple M1 (virtual), 3 cores, macOS 26.7 | `reports/macos/report.md` |
| Android 15, default build | emulator (x86_64), 2 cores, on an AMD EPYC 9V74 | `reports/android/default.md`, `default-rerun.md` |
| Android 15, full AOT with LLVM | emulator (x86_64), 2 cores, on an AMD EPYC 9V45 | `reports/android/llvm.md` |
| iOS 26.5, default build | Simulator, on an Apple M1 (virtual), 3 cores | `reports/ios/default.md`, `default-rerun.md` |
| iOS 26.5, NativeAOT | Simulator, on an Apple M1 (virtual), 3 cores | `reports/ios/nativeaot.md` |

`configs.md` in the Android and iOS folders puts the configurations of this round side by side. The other phone
configurations were not run again and are from the November round (build 39d5e45): `fullaot.md` and `jit.md` for
Android, `aot.md`, `llvm.md`, `jit.md` and `interpreter.md` for iOS.

The images in `images/` and the reports in `reports/windows-direct2d/`, `reports/uiframe/`, `reports/wasm/` and
`reports/impeller/` are from earlier rounds and have not been redrawn for this one.

## Headlines
Counted over the overview rows of each report (one row per suite and case).
- **Windows:** SDM is faster than GDI+ in all 87 cases. It is faster than SkiaSharp in 74 of 87. SkiaSharp leads in image
  resize (3.0 vs 1.9 ms), DataGrid (1.8x) and DirtyRegion (1.75x), the 1080p window frame and AnimationTick (1.1-1.2x), the path gradient,
  for which it draws a substitute (1.3x), and one polygon (1.2x); OpacityLayers on 2 and 4 threads is about even.
- **Linux x64:** SDM is faster than SkiaSharp in 86 of 87 cases. SkiaSharp leads in image resize (4.4 vs 2.6 ms).
- **macOS (Apple M1):** SDM is faster than SkiaSharp in 49 of 87. SkiaSharp leads in text (1.2-2.0x), most shapes and
  polygons, image resize (5.8 vs 3.3 ms), JPEG decode, most JPEG encodes at quality 75, and the DataGrid, DirtyRegion and
  OpacityLayers UI frames.
- **Linux ARM64 (Neoverse-N2):** SDM is faster than SkiaSharp in 43 of 83 (32 on December 20). SkiaSharp leads in 18 of
  the 21 JPEG encodes and in the DataGrid and DirtyRegion UI frames; the 1080p frame is about even (1.06x), and SDM leads
  in the 4K and zoomed frames (0.67-0.76x). SkiaSharp's four Processing cases fail on this runner and are not counted.
- **Android, full AOT with LLVM** (the recommended setting): SDM is faster than SkiaSharp in 30 of 47 (27 in
  November): load-resize-save (0.25x), every JPEG encode (0.57-0.95x), the map render (0.81x), crop (0.11x), rotate and skew
  (0.75-0.77x) and multi-threaded image processing (0.58-0.62x). SkiaSharp leads in text (2.0-3.7x), most shapes and
  polygons (1.1-3.7x), DrawScene (2.7-2.9x), image resize (1.79x) and, narrowly, JPEG decode (1.07x).
- **Android, default Release build** (profiled AOT): SDM is faster in 4 of 47 (3 in November; second pass). Text is
  4-9x slower than SkiaSharp there. .NET's default Android build has no vector instructions for SDM's code.
- **iOS Simulator, NativeAOT** (the fastest configuration for SDM): SDM is faster than SkiaSharp in 24 of 57 (30 in
  November): 11 of the 21 JPEG encodes, JPEG decode (0.93x), the map render (0.80x), crop, flat and pattern fills, and
  the 4K and zoomed UI frames (0.58-0.95x). SkiaSharp leads in text (1.1-1.8x), most shapes and polygons, resize,
  rotate and skew (1.4-3.3x) and the other UI frames (1.04-3.6x). This configuration was measured once, on a noisy
  machine: see the caveats before comparing it with November.
- **iOS Simulator, default Release build** (Mono AOT with LLVM): SDM is faster in 11 of 57 in the first pass and 8 in
  the second (12 and 9 in November).
- **Effects** (drop shadow and backdrop blur) are now drawn with SDM's own `ImageEffects`; until December 20 the
  benchmark blurred with its own single-threaded box blur. SDM is faster than SkiaSharp there on every platform.

## Android on .NET 11: CoreCLR and NativeAOT against Mono
.NET 11 replaced Mono with CoreCLR on Android. The four builds ran one after the other on the same emulator (Intel Xeon
6975P-C host, December 26, 2026, SDM 4.2.1-beta.13,
[run 52023121987](https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52023121987)), so their times can be compared
directly. The table gives SDM's time divided by SkiaSharp's, as the geometric mean of the cases (below 1 = SDM faster).

| Work | Mono, default (.NET 10) | Mono, LLVM (.NET 10) | CoreCLR (.NET 11) | NativeAOT (.NET 11) |
|---|---:|---:|---:|---:|
| All 47 cases | 1.62 | 1.04 | 0.78 | 0.79 |
| Text | 4.54 | 2.40 | 1.53 | 1.73 |
| Shapes and polygons | 2.53 | 1.70 | 1.21 | 1.23 |
| Image resize | 2.74 | 1.58 | 1.23 | 1.05 |
| Rotate and skew | 0.92 | 0.82 | 0.60 | 0.60 |
| JPEG encode | 1.22 | 0.78 | 0.60 | 0.60 |
| JPEG decode | 2.11 | 1.17 | 0.67 | 0.65 |

SDM itself is about 2.1x as fast on CoreCLR as on the default Mono build; SkiaSharp's times stay the same. The emulator
offers no AVX2, so SDM ran its 128-bit code. Each build was measured once. Reports: `reports/android-net11/`
(`configs.md` puts the builds side by side).

## iOS on .NET 11: CoreCLR and NativeAOT against .NET 10
The same comparison on the iOS 27.2 Simulator, on two of GitHub's Macs (Apple M1, virtual, 3 cores; December 27, 2026,
SDM 4.2.1-beta.13, [run 52030561747](https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52030561747)). The table
gives SDM's time divided by SkiaSharp's, as the geometric mean of the cases and of both Macs (below 1 = SDM faster).

| Work | Mono, default (.NET 10) | NativeAOT (.NET 10) | CoreCLR (.NET 11) | NativeAOT (.NET 11) |
|---|---:|---:|---:|---:|
| All 57 cases | 1.72 | 1.06 | 1.20 | 0.99 |
| Text | 2.36 | 1.28 | 5.74 | 1.40 |
| Shapes and polygons | 1.55 | 1.30 | 1.19 | 1.08 |
| Image resize | 14.9 | 2.12 | 1.64 | 1.75 |
| Rotate and skew | 6.10 | 1.05 | 0.64 | 0.88 |
| JPEG encode | 1.69 | 1.06 | 0.99 | 0.95 |
| JPEG decode | 1.41 | 1.10 | 1.49 | 1.15 |
| UI frames | 2.01 | 1.06 | 1.38 | 0.96 |

- **Text on CoreCLR:** the Plain, Decorated and RepeatedGlyphs cases take 2.8-4.0 ms, against 0.4-0.5 ms with NativeAOT,
  on both Macs. The cause isn't known yet. On Android, CoreCLR doesn't show this.
- **Noise:** the Macs were busy, most of all during the Mono pass, so single cases vary a lot between them.

Reports: `reports/ios-net11/` (the second Mac's have `-rerun` in their names).

## SkiaSharp on x64
SkiaSharp 4 draws with SSE2 only on x64 until the application calls `SKGraphics.Init()`. The benchmarks did not call it
before December 30, 2026, so the x64 reports measured before that show SkiaSharp too slow: the earlier Windows and Linux x64 UI frame rounds,
the Direct2D, Impeller, VROOOM and ProGPU reports for x64, and perhaps the Android reports (an x86_64 emulator without AVX2). Of these only the
[Windows PC report](reports/progpu/windows-gpu-ec64e05/report.md) has new SkiaSharp numbers: SDM is faster in 84 of 95 tests there, not in 94. ARM64 (Linux, macOS, iOS) is not affected: on an Apple M1 the call changes nothing.

What it changes depends on the case. On the Windows PC, window frames and opacity layers became up to 2x as fast. With SkiaSharp 4.154.0 on one Linux x64 machine, a hatch pattern became 3x and a gradient 1.7x as fast; curves and
outlines gained nothing.

## UI frames (UiFrame suite)
One complete UI frame per operation, in ms (fps = 1000 / ms).

| Case | Windows: SDM | GDI+ | SkiaSharp | Linux x64: SDM | SkiaSharp | ARM64: SDM | SkiaSharp | macOS: SDM | SkiaSharp |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame 1080p | 3.2 | 9.8 | 2.6 | 4.5 | 13.0 | 4.0 | 3.8 | 3.3 | 3.6 |
| WindowFrame 4K | 6.0 | 30.4 | 7.3 | 9.3 | 44.6 | 7.5 | 11.2 | 10.4 | 14.7 |
| WindowFrameZoom 2.0 | 6.7 | 34.1 | 8.6 | 10.5 | 49.2 | 8.9 | 12.8 | 10.2 | 17.1 |
| OpacityLayers | 5.9 | 48.9 | 6.5 | 8.5 | 39.0 | 12.6 | 14.7 | 9.0 | 6.7 |
| Effects | 4.9 | 35.0 | 6.2 | 6.5 | 15.5 | 6.0 | 17.9 | 8.1 | 15.3 |
| DirtyRegion | 0.22 | 0.40 | 0.13 | 0.26 | 0.46 | 0.25 | 0.15 | 0.35 | 0.11 |
| DataGrid | 5.0 | 10.0 | 2.8 | 6.5 | 9.0 | 5.6 | 3.1 | 6.0 | 2.1 |
| AnimationTick | 3.3 | 10.1 | 2.9 | 4.6 | 14.3 | 4.3 | 3.9 | 3.7 | 3.8 |

- **Windows:** SDM is faster than GDI+ in every UI frame, by 1.8-8.3x. Against SkiaSharp it is faster in the 4K, zoomed,
  layer and effects frames, and slower at 1080p (3.2 vs 2.6 ms), in AnimationTick, DataGrid and DirtyRegion.
- **Linux x64:** SDM is faster than SkiaSharp in every UI frame, by 1.4x (DataGrid) to 4.8x (4K).
- **ARM64 and macOS:** SDM is faster in Effects and in the 4K and zoomed frames, and about even at 1080p and in
  AnimationTick. SkiaSharp leads in DataGrid and DirtyRegion on both, and in OpacityLayers on macOS.

## UI frames on several threads (Throughput suite)
Frames per second with 1 → 2 → 16 workers (each worker draws its own frame; the runners have 3-4 cores).

| fps, 1 → 2 → 16 workers | SDM | GDI+ | SkiaSharp |
|---|---:|---:|---:|
| WindowFrame, Windows | 306 → 589 → 562 | 102 → 89 → 83 | 376 → 694 → 224 |
| DataGrid, Windows | 199 → 371 → 397 | 100 → 73 → 68 | 325 → 505 → 59 |
| WindowFrame, Linux x64 | 216 → 422 → 384 | | 73 → 143 → 213 |
| WindowFrame, Linux ARM64 | 243 → 473 → 834 | | 259 → 493 → 881 |
| WindowFrame, macOS | 317 → 365 → 453 | | 208 → 373 → 250 |
| DataGrid, macOS | 133 → 342 → 323 | | 546 → 216 → 102 |

- **GDI+** loses throughput as soon as a second thread draws and never recovers (a process-wide lock).
- **SkiaSharp's** text-heavy DataGrid collapses with several threads on Windows (325 → 59 fps) and macOS
  (546 → 102 fps); SDM keeps its speed on every platform.

## Caveats
- **The runners changed.** The December rounds ran on 3-4 core runners (earlier rounds: 2 cores) and on
  different CPUs, so compare their ratios, not their times, with earlier rounds.
- **macOS runs on a virtual machine** (3 cores of an M1), and its resize timings vary between runs.
- **Android ran on an x86_64 emulator,** because GitHub-hosted runners can't run ARM64 Android. Real ARM64 devices
  will differ.
- **iOS ran on the iOS Simulator,** on a virtual Mac, not on an iPhone. The absolute times are not those of a phone,
  and this round is noisy: the Mac was a 3-core virtual M1 (November: an M2 Pro) and the two default passes differ by
  up to several times in single cases. Load-resize-save with NativeAOT (618 ms, 1.68x) is probably such an outlier, as
  the slower default build took 255-265 ms. Differences of a few cases to November say little.

# Earlier rounds
These sections are from the earlier rounds of SDM 4.2 (build 39d5e45, November and December 2026), on 2-core
runners, with the benchmark's own box blur for the Effects case. Their workflows are not in this repository.

### Direct2D (WARP)
The Direct2D round (run 44000573442) measures SDM, GDI+ and Direct2D, with WIC for the image suites, on one Windows
runner. The baseline is GDI+.
- **Draw-only:** of the 16 drawing cases where both run, SDM is faster than Direct2D in 13. Direct2D is ahead in 2:
  FillPolygon all-states (21.0 vs 21.6 ms) and Throughput DrawScene with one worker (6.7 vs 7.1 ms). DrawPolygon is a
  tie (1.9 ms).
- **Readback:** with the copy into memory, Direct2D is slower than SDM in every drawing case. For example, all-states
  is 52 ms against 22 ms for SDM.
- **Images:** the WIC encoder is the fastest JPEG encoder here, at 0.2–0.5× GDI+. SDM is faster at LoadResizeSave
  (99 ms, against 578 ms for WIC). JpegDecode is about even.
- **Not applicable:** FillPathGradientBrush, because Direct2D has no path gradient brush.
- **Output check:** every case draws the same scene. Shapes and polygons differ by antialiasing only. Text differs by
  hinting and about 1 px of placement, about as much as SDM differs from GDI+. GDI+ and SDM filter the hatch pattern,
  while Direct2D tiles it crisply.

### UI frames (UiFrame suite)
These runs measure the UiFrame suite (one complete UI frame per operation) and, new in this round, the same frames
drawn on 1 to 16 threads (next section). The runs were 44013330286 (Direct2D), 44017352126 (Windows) and 44012871425
(Linux and macOS). The reports are in `reports/uiframe/<platform>/`, and the images are
`images/sdm-bench-uiframe-*.png`. fps is 1000 / ms.

| Case (ms per frame, fps) | SDM | GDI+ | Direct2D (WARP) | Direct2D readback | SkiaSharp (Windows) | SDM / SkiaSharp (Linux x64, ARM64, macOS) |
|---|---:|---:|---:|---:|---:|---:|
| WindowFrame 1080p | 2.6 (385) | 7.4 (135) | 4.2 (238) | 4.8 | 5.9 | 0.40x, 1.48x, 1.50x |
| WindowFrame 4K | 5.5 (182) | 22.1 (45) | 9.4 (106) | 11.6 | 18.0 | 0.22x, 1.11x, 0.91x |
| WindowFrameZoom 2.0 | 6.7 | 25.3 | 13.9 | 14.2 | 19.7 | 0.23x, 1.00x, 0.93x |
| OpacityLayers | 11.1 | 37.7 | 15.4 | 16.0 | 23.1 | 0.67x, 2.47x, 3.56x |
| Effects | 24.2 | 27.9 | 13.1 | 13.8 | 11.6 | 3.30x, 2.30x, 2.00x |
| DirtyRegion | 0.21 | 0.32 | 0.44 | 1.6 | 0.20 | 1.03x, 2.46x, 2.67x |
| DataGrid | 4.5 | 8.0 | 6.3 | 7.3 | 4.4 | 1.48x, 2.69x, 3.61x |
| AnimationTick | 2.6 | 7.4 | 5.8 | 6.0 | 5.9 | 0.40x, 1.47x, 1.56x |

The SDM, GDI+ and Direct2D columns come from the Direct2D run (AMD EPYC 9V45). The SkiaSharp column comes from the
Windows run, on a different VM (Intel Xeon Platinum 8573C, where SDM is 5.8 ms and GDI+ 13.7 ms at 1080p): compare
it through the ratios in `reports/uiframe/windows/report.md`, not the absolute times.

- **Windows, against GDI+ and Direct2D on WARP:** SDM is faster in every UiFrame case except Effects. There,
  Direct2D's built-in blur effects (13 ms) beat the managed box blur that System.Drawing needs (24 ms).
- **Windows, against SkiaSharp:** SDM is faster in the 4K and zoom cases and about even at 1080p and in AnimationTick.
  SkiaSharp is faster in DataGrid, DirtyRegion, OpacityLayers and Effects.
- **Unix:** SDM is ahead of SkiaSharp on Linux x64 in the window, zoom, layer and animation cases. On ARM64 and macOS
  it is about even in the 4K and zoom cases (0.9-1.1x), and SkiaSharp leads in the rest.
- **Output check:** every engine drew the same frames. The pixel differences come from antialiasing and text hinting
  only (`reports/uiframe/windows-direct2d/check-compare.md`, `windows/check-compare.md`, and
  `<unix platform>/check-compare-skia.md`).

### UI frames on several threads (Throughput suite)
The Throughput suite now draws six UI workloads (WindowFrame 1080p, WindowFrame4K, WindowFrameZoom2, DataGrid,
OpacityLayers, Effects) on 1, 2, 4, 8 and 16 workers. Every worker has its own canvas, painter and scene, and one
round is one frame per worker. The report's **Scaling** section gives fps (workers / round time) and the parallel
efficiency against one worker, fps(n) / (n × fps(1)). The images are `images/sdm-bench-uiframe-scaling-*.png`
(Windows with Direct2D, Windows with SkiaSharp, Linux x64, Linux ARM64, macOS).

| fps, 1 → 2 → 16 workers | SDM | GDI+ | SkiaSharp | Direct2D per device / shared device (WARP) |
|---|---:|---:|---:|---:|
| WindowFrame, Windows (Direct2D run) | 399 → 395 → 380 | 132 → 99 → 100 | | 239 → 262 → 243 / 253 → 258 → 263 |
| WindowFrame4K, Windows (Direct2D run) | 174 → 181 → 191 | 45 → 40 → 42 | | 115 → 137 → 126 / 123 → 144 → 127 |
| WindowFrame, Windows (Windows run) | 157 → 177 → 168 | 73 → 57 → 56 | 168 → 194 → 139 | |
| WindowFrame, Linux x64 | 243 → 253 → 249 | | 106 → 160 → 149 | |
| WindowFrame, Linux ARM64 | 170 → 318 → 305 | | 260 → 486 → 468 | |
| WindowFrame, macOS (5 cores) | 231 → 461 → 823 | | 300 → 465 → 227 | |
| DataGrid, macOS (5 cores) | 160 → 237 → 371 | | 622 → 105 → 81 | |

- **Cores:** the x64 runners (Windows, Linux x64) have 2 vCPUs, which are one physical core with SMT. A second
  worker adds little there: SDM, which keeps the core busy with one thread, stays flat (efficiency about 50% at 2
  workers), and SkiaSharp gains 10-50%. The ARM64 runner has 2 real cores, and every engine doubles at 2 workers
  (88-102% efficiency). macOS has 5 (virtual) cores.
- **Oversubscription:** 8 and 16 workers are 4-8 threads per core on the 2-core runners. SDM, Direct2D and
  SkiaSharp keep their 2-worker fps there (efficiency close to the 2 / n bound), so they do not slow down when
  oversubscribed. On macOS SDM keeps gaining up to 16 workers (WindowFrame 823 fps, 3.6x one worker).
- **Contention:** GDI+ loses about a quarter of its fps as soon as a second thread draws (WindowFrame 132 → 99,
  DataGrid 126 → 73) and never recovers: GDI+ serializes much of its work on a process-wide lock. SkiaSharp's
  text-heavy DataGrid collapses with several threads on Windows (214 → 71 fps) and macOS (622 → 81 fps), while its
  other workloads scale; SDM's DataGrid scales on every platform.
- **Direct2D per device vs shared device (WARP):** draw-only, the two modes are within about 10% of each other with
  no consistent winner (16 workers: WindowFrame 243 vs 263 fps, WindowFrame4K 126 vs 127, OpacityLayers 78 vs 74),
  except DataGrid (160 vs 201). With readback the shared device is 5-30% ahead at 8 and 16 workers (WindowFrame 193
  vs 218, DataGrid 135 vs 175). Neither mode scales past the 2-worker level: WARP rasterizes on one thread pool for
  all devices, so it is the shared resource either way, and the shared device's lock around the flush, query and
  readback calls costs nothing measurable here. On a real GPU, `tools/run-direct2d.ps1 -D2DThreading
  per|shared|both` measures the same.
- **Correctness:** with 2-16 workers, every worker's last frame was identical to worker 0's for every engine, mode
  and workload (no `DIFF` line in the check logs), and the one-worker frames match the other engines' as closely as
  the UiFrame frames do. The Direct2D shared-device frames are identical to the per-device ones.
- **Cost on CI:** 8- and 16-worker cases run on a shorter job (4 warm-up and 3 measured iterations instead of 10 and
  5). The Direct2D run took 32 minutes, the Windows run 40, the Unix runs 10.

### UI frames with WPF (software renderer)
Run 44168519320 (`bench-wpf.yml`) measures UiFrame and the Throughput UI workloads for SDM, GDI+, Direct2D (WARP) and
WPF on one Windows runner, with GDI+ as the baseline. WPF renders through milcore: on screen on Direct3D 9, otherwise
with its own software rasterizer, never through Direct2D. The runner has no GPU, so the `WPF (software)` column is the
software path: every frame rebuilds the frame's DrawingVisual content from the display list, renders it into a
`RenderTargetBitmap` and copies the pixels out (`CopyPixels`), like SDM's bitmap output (bench/README.md, "WPF").

| Case (ms per frame) | SDM | GDI+ | Direct2D (WARP) | Direct2D readback | WPF (software) |
|---|---:|---:|---:|---:|---:|
| WindowFrame 1080p | 5.7 | 13.5 | 8.1 | 9.2 | 25.4 |
| WindowFrame 4K | 12.6 | 41.1 | 12.0 | 20.3 | 65.6 |
| WindowFrameZoom 2.0 | 12.6 | 50.6 | 15.2 | 23.2 | 90.5 |
| OpacityLayers | 24.0 | 66.8 | 25.0 | 25.1 | 77.0 |
| Effects | 42.5 | 46.3 | 19.7 | 19.5 | 122 |
| DirtyRegion | 0.43 | 0.59 | 1.1 | 3.2 | 2.2 |
| DataGrid | 8.8 | 13.9 | 14.9 | 17.0 | 57.0 |
| AnimationTick | 6.3 | 14.6 | 9.2 | 9.9 | 33.2 |

- **Software path:** WPF's software rasterizer is 1.2-4.1x slower than GDI+ here and 2.9-7.2x slower than SDM; the
  text-heavy DataGrid is its worst case. SDM's lead over Direct2D on WARP is as in the Direct2D round.
- **Threads** (1 → 2 → 16 workers, fps): WPF WindowFrame 39 → 45 → 43, DataGrid 15 → 21 → 22; SDM 177 → 203 → 204
  and 93 → 116 → 107. Every WPF worker is an STA thread with its own Dispatcher, visuals and `RenderTargetBitmap`;
  WPF keeps its 2-worker fps when oversubscribed (no lock contention like GDI+'s), at about a fifth of SDM's fps.
- **Output check:** WPF drew the same frames as the other engines: against SDM it differs as much as Direct2D does
  (mean difference 0.4-7.9, the same text antialiasing and placement differences), and against Direct2D by only
  0.03-0.7, as both lay text out with unhinted outlines at fractional positions. Every worker's frame was identical to
  worker 0's at every worker count.
- **Hardware:** WPF on a GPU draws on screen only, through Direct3D 9; this round has no GPU numbers.
  `tools/run-windows-gpu.ps1` (`-WpfWindow yes`, the default) measures real windows (WPF hardware, WPF software and SDM
  blitted into a WPF window through a WriteableBitmap) on a machine with a GPU, in `wpf-window.md`. The workflow runs
  that command once as a smoke test on the runner's Hyper-V display (it works there, but the numbers say nothing about a GPU).

### Caveats
- **Direct2D ran on WARP,** its software rasterizer, because GitHub's runners have no GPU. WARP runs on the CPU with
  its own threads, so its rows are not single-threaded and say little about Direct2D on a GPU.
  `tools/run-direct2d.ps1` runs the same comparison on a machine with a GPU.
- **The CI machines vary between runs.** Windows and Linux x64 ran on different CPUs this time than in earlier
  rounds, so the ratios aren't comparable with earlier published numbers.
  - On the same machine, this build and the previous one time the same: text 466 vs 467 µs, rotate 24.6 vs 25.1 ms.
  - Linux x64 earlier ran on a newer AMD EPYC 9V45 (Zen 5), where SDM's lead over SkiaSharp was larger.
- **iOS ran on the iOS Simulator,** on the Mac's Apple Silicon CPU (more cores, more power, no thermal limits than an
  iPhone): the SDM/SkiaSharp ratios are meaningful, the absolute times are not those of a phone. On the Apple Silicon
  simulator the iOS SDK always AOT-compiles, so the `default`, `jit` and `llvm` configurations are the same Mono AOT
  + LLVM build (0 methods JIT-compiled); `aot` is Mono AOT without LLVM, `interpreter` the Mono interpreter.
- **macOS runs on a virtual machine** with 5 cores, and its resize timings vary between runs.
