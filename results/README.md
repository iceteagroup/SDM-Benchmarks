# System.Drawing.Managed benchmarks

These are the benchmark results for System.Drawing.Managed (SDM) 4.2, the fully managed System.Drawing (build
39d5e45). They compare it with GDI+ (System.Drawing.Common on Windows) and SkiaSharp. All runs used Release builds of
the same SDM DLL on cloud CI machines, on November 16, 2026. Each report lists its machine, OS and .NET version.

## How to read the numbers
- Each case shows the mean time per operation and, in brackets, the **ratio to the baseline**.
- **Baseline:** GDI+ on Windows, and SkiaSharp on Linux, macOS and Android.
- **A ratio below 1 means SDM is faster than the baseline**, and above 1 means slower.
- Compare ratios within one machine only. The absolute times of different machines can't be compared.
- "Allocated" is managed memory only. Native memory (GDI+, SkiaSharp) isn't counted in the speed reports; the
  Windows memory report and image measure total process memory.

## Files

| Platform | Machine | Image | Report |
|---|---|---|---|
| Windows x64 | Intel Xeon Platinum 8370C, 2 cores, Windows Server 2025 | `images/sdm-bench-windows.png` | `reports/windows/report.md` |
| Windows x64, memory | same | `images/sdm-memory-windows.png` | `reports/windows/memory-report.md` |
| Windows x64, Direct2D (WARP) | AMD EPYC 7763, 2 cores, Windows Server 2025, no GPU | `images/sdm-bench-direct2d.png` | `reports/windows-direct2d/report.md`, `memory-report.md` |
| Linux x64 | AMD EPYC 7763, 2 cores, Ubuntu | `images/sdm-bench-linux.png` | `reports/linux-x64/report.md` |
| Linux ARM64 | Arm Neoverse-N2, 2 cores, Ubuntu | `images/sdm-bench-linuxarm.png` | `reports/linux-arm64/report.md` |
| macOS ARM64 | Apple M2 Pro (virtual), 5 cores | `images/sdm-bench-macos.png` | `reports/macos/report.md` |
| Android | x86_64 emulator, Android 15, .NET 10 on Mono | `images/sdm-bench-android.png` | `reports/android/` |
| iOS | iOS 26.5 Simulator (iPhone 17 Pro) on an Apple M2 Pro (virtual, 5 cores), .NET 10 | `images/sdm-bench-ios.png` | `reports/ios/` |
| UI frames with WPF (single frame and 1-16 threads) | AMD EPYC 7763, 2 cores, Windows Server 2025, no GPU | `images/sdm-bench-uiframe-wpf.png`, `images/sdm-bench-uiframe-scaling-wpf.png` | `reports/uiframe/windows-wpf/report.md`, `check-compare.md` |
| UI frames (single frame and 1-16 threads) | Windows: AMD EPYC 9V45 (Direct2D run), Intel Xeon Platinum 8573C (Windows run); Linux x64 AMD EPYC 9V74; Linux ARM64 Neoverse-N2; macOS M2 Pro | `images/sdm-bench-uiframe-*.png`, `images/sdm-bench-uiframe-scaling-*.png` | `reports/uiframe/<platform>/` |

The Android folder has one report per build configuration:
- `default.md` / `default-rerun.md`: the default Release build (profiled AOT), measured twice. The image uses the
  rerun, because the first run includes start-up effects.
- `llvm.md`: full AOT with LLVM, the recommended Android setting.
- `fullaot.md`: full AOT without LLVM. It is not recommended, because it is slower than the default.
- `jit.md`: JIT only.
- `configs.md`: a side-by-side summary of all configurations.

The Android image shows the previous build's ratio in grey, before the Mono tuning, to show the improvement.

## Headlines
- **Windows:** SDM is faster than GDI+ in 46 of 47 cases.
- **Android:** with full AOT and LLVM, SDM beats SkiaSharp at load-resize-save (0.26×), every JPEG encode
  (0.44–0.75×), crop and multi-threaded image processing. Text and vector drawing are still about 2–5× slower than
  SkiaSharp there.
- **iOS (Simulator):** the default Release build is Mono AOT with LLVM; NativeAOT is clearly the fastest
  configuration for SDM (often 1.5–2× faster than Mono AOT). With NativeAOT, SDM beats SkiaSharp at load-resize-save
  (0.73×), every JPEG encode except two (0.67–1.05×), the map render (0.74×), crop, fills and the large/zoomed UI
  window frames (0.74–0.83×); text, image transforms, data grids and opacity layers stay 1.5–4× slower.

## Direct2D (WARP)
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

## UI frames (UiFrame suite)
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

## UI frames on several threads (Throughput suite)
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

## UI frames with WPF (software renderer)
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

## Caveats
- **Direct2D ran on WARP,** its software rasterizer, because GitHub's runners have no GPU. WARP runs on the CPU with
  its own threads, so its rows are not single-threaded and say little about Direct2D on a GPU.
  `tools/run-direct2d.ps1` runs the same comparison on a machine with a GPU.
- **The CI machines vary between runs.** Windows and Linux x64 ran on different CPUs this time than in earlier
  rounds, so the ratios aren't comparable with earlier published numbers.
  - On the same machine, this build and the previous one time the same: text 466 vs 467 µs, rotate 24.6 vs 25.1 ms.
  - Linux x64 earlier ran on a newer AMD EPYC 9V45 (Zen 5), where SDM's lead over SkiaSharp was larger.
- **Android ran on an x86_64 emulator,** because GitHub-hosted runners can't run ARM64 Android. Real ARM64 devices
  will differ.
- **iOS ran on the iOS Simulator,** on the Mac's Apple Silicon CPU (more cores, more power, no thermal limits than an
  iPhone): the SDM/SkiaSharp ratios are meaningful, the absolute times are not those of a phone. On the Apple Silicon
  simulator the iOS SDK always AOT-compiles, so the `default`, `jit` and `llvm` configurations are the same Mono AOT
  + LLVM build (0 methods JIT-compiled); `aot` is Mono AOT without LLVM, `interpreter` the Mono interpreter.
- **macOS runs on a virtual machine** with 5 cores, and its resize timings vary between runs.
