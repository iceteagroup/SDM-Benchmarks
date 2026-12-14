# SDM-Benchmarks

These are the benchmarks for **System.Drawing.Managed (SDM)**, the fully managed System.Drawing. They compare it with
GDI+ (System.Drawing.Common on Windows), SkiaSharp, Impeller (Flutter's renderer), Magick.NET, NetVips and MagicScaler on Windows,
Linux x64/ARM64, macOS, Android and iOS.

## Latest results
`results/` holds the latest full round, SDM 4.2 (build 39d5e45, November 2026):

| Platform | Image | Report |
|---|---|---|
| Windows x64, speed (vs GDI+ and SkiaSharp) | [image](results/images/sdm-bench-windows.png) | [report](results/reports/windows/report.md) |
| Windows x64, process memory | [image](results/images/sdm-memory-windows.png) | [report](results/reports/windows/memory-report.md) |
| UI frames, Windows x64 (SDM, GDI+, Direct2D on WARP) | [image](results/images/sdm-bench-uiframe-windows.png) | [report](results/reports/uiframe/windows-direct2d/report.md) |
| UI frames, Windows x64 (SDM, GDI+, Direct2D on WARP, WPF software renderer) | [image](results/images/sdm-bench-uiframe-wpf.png), [1-16 threads](results/images/sdm-bench-uiframe-scaling-wpf.png) | [report](results/reports/uiframe/windows-wpf/report.md) |
| UI frames, Windows x64 (SDM, GDI+, SkiaSharp) | [image](results/images/sdm-bench-uiframe-windows-skia.png) | [report](results/reports/uiframe/windows/report.md) |
| UI frames, Linux x64 / Linux ARM64 / macOS (vs SkiaSharp) | [x64](results/images/sdm-bench-uiframe-linux.png), [ARM64](results/images/sdm-bench-uiframe-linuxarm.png), [macOS](results/images/sdm-bench-uiframe-macos.png) | [x64](results/reports/uiframe/linux-x64/report.md), [ARM64](results/reports/uiframe/linux-arm64/report.md), [macOS](results/reports/uiframe/macos/report.md) |
| UI frames on 1-16 threads, Windows x64 (fps and efficiency) | [SDM, GDI+, Direct2D per/shared device](results/images/sdm-bench-uiframe-scaling-windows.png), [SDM, GDI+, SkiaSharp](results/images/sdm-bench-uiframe-scaling-windows-skia.png) | Scaling section of the [Direct2D](results/reports/uiframe/windows-direct2d/report.md) and [Windows](results/reports/uiframe/windows/report.md) reports |
| UI frames on 1-16 threads, Linux x64 / Linux ARM64 / macOS | [x64](results/images/sdm-bench-uiframe-scaling-linux.png), [ARM64](results/images/sdm-bench-uiframe-scaling-linuxarm.png), [macOS](results/images/sdm-bench-uiframe-scaling-macos.png) | Scaling section of the reports above |
| Windows x64, vs Direct2D on WARP (no GPU) | [image](results/images/sdm-bench-direct2d.png) | [report](results/reports/windows-direct2d/report.md), [memory](results/reports/windows-direct2d/memory-report.md) |
| Linux x64 (vs SkiaSharp) | [image](results/images/sdm-bench-linux.png) | [report](results/reports/linux-x64/report.md) |
| Linux ARM64 (vs SkiaSharp) | [image](results/images/sdm-bench-linuxarm.png) | [report](results/reports/linux-arm64/report.md) |
| macOS ARM64 (vs SkiaSharp) | [image](results/images/sdm-bench-macos.png) | [report](results/reports/macos/report.md) |
| Android, emulator (vs SkiaSharp) | [image](results/images/sdm-bench-android.png) | [reports](results/reports/android/) |
| iOS, Simulator on Apple Silicon (vs SkiaSharp) | [image](results/images/sdm-bench-ios.png) | [reports](results/reports/ios/) |
| Impeller (Flutter's renderer) on Mesa llvmpipe, software, Linux x64 (vs SDM and SkiaSharp; December 2026, not the SDM round) | - | [report](results/reports/impeller/linux-x64-llvmpipe/report.md) |

[results/README.md](results/README.md) explains how to read the ratios, the machines used and the caveats.

## Layout
- `bench/`: the benchmark project. [bench/README.md](bench/README.md) covers the suites, inputs, licences and how to
  run it.
  - `System.Drawing.Benchmarks.csproj`: the BenchmarkDotNet suites and the process-memory suite. It builds one
    runner per target: `sdmdll` (the SDM DLL under test), `gdiplus` (System.Drawing.Common, Windows only) and
    `comparators` (the other libraries), `direct2d` (Direct2D, DirectWrite and WIC, Windows only), `wpf` (WPF,
    Windows only) and `impeller` (Impeller, Flutter's renderer, through its C API on OpenGL ES; Linux only).
  - `lib/sdm/`: the prebuilt SDM DLL under test, with `BUILD.txt` (branch, commit and SHA-256).
  - `prepare.py`: downloads and generates the inputs into `bench/inputs` (needs Python with Pillow).
  - `android/`: the Android app, plus a desktop host that runs the same cases.
- `wasm/`: 13 drawing scenarios run with GDI+, SDM on native .NET and SDM compiled to WebAssembly (AOT) in headless
  Chromium; `run.ps1` runs all three on one Windows machine and writes `out/report.md`. `lib/sdm/` is its own SDM DLL.
- `.github/workflows/`: the CI jobs. Each uploads its report as an artifact.
  - `bench-windows.yml`: SDM, GDI+ and the other libraries, plus the memory suite.
  - `bench-unix.yml`: Linux x64, Linux ARM64 and macOS.
  - `bench-android.yml`: an Android emulator, in four build configurations.
  - `bench-direct2d.yml`: SDM, GDI+ and Direct2D on one Windows runner (WARP, no GPU there).
  - `bench-wpf.yml`: UiFrame and the Throughput UI workloads for SDM, GDI+, Direct2D (WARP) and WPF (software).
  - `bench-wasm.yml`: `wasm/run.ps1`: GDI+ vs SDM native vs SDM WebAssembly AOT in Chromium, with a screenshot.
- `tools/`: `get-impeller.sh` (downloads Flutter's prebuilt Impeller SDK), `run-impeller.sh` (Impeller vs SDM and
  SkiaSharp on a Linux machine, GPU or llvmpipe), `run-windows-gpu.ps1` (the Direct2D and WPF comparison on your own GPU; `run-direct2d.ps1` is its former
  name) and `compare-outputs.py`.
- `results/`: the images and markdown reports of the latest round.

## Running a new round
1. Build SDM in Release (`dotnet build -c Release -f net8.0 System.Drawing.Managed.csproj`) and copy
   `System.Drawing.Managed.dll` and its culture folders (`de`, `es`, `fr`, `it`, `pt`, `tr`) into `bench/lib/sdm/`.
   Update `BUILD.txt`.
2. Push.
   - A change under `bench/` starts the Windows job. The Linux/macOS and Android jobs start when their workflow file
     changes (Android also on `bench/android/**`).
   - All three can also be started by hand from the Actions tab.
3. Download the artifacts and copy the `report.md` files (and the Windows `memory-report.md`) into `results/reports/`.

To run locally: `python bench/prepare.py bench/inputs`, then build the runner, for example
`dotnet build bench/System.Drawing.Benchmarks.csproj -c Release -p:BenchTarget=sdmdll`, and run
`dotnet bench/bin/sdmdll/Release/net8.0/DrawingBenchmarks.dll run --label "SDM new" --out out "*.DrawText.*"`
with `BENCH_INPUTS` set to the inputs folder. See bench/README.md, "Running".

## Direct2D and WPF on your GPU
`tools/run-windows-gpu.ps1` runs SDM, GDI+, Direct2D (with WIC for the image suites) and WPF on a Windows machine with
a GPU and writes one report with GDI+ as the baseline, then measures real on-screen WPF windows (Direct3D 9 and
software) against SDM presented in the same kind of window. `tools/run-direct2d.ps1`, its former name, still runs it
with the same options. bench/README.md, "Direct2D" and "WPF", explain what is measured.

```
powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1
powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites DrawText,MapRender -Memory no -WpfWindow no
powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites Throughput -Memory no -D2DThreading shared
powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites UiFrame -Memory no
powershell -ExecutionPolicy Bypass -File tools\run-windows-gpu.ps1 -Suites none -Memory no -SkipCheck
```

The last line runs only the on-screen WPF measurement.

- **Needs** the .NET 8 SDK (`winget install Microsoft.DotNet.SDK.8`, which includes the Windows Desktop runtime that
  WPF needs) and Python 3. The script looks for Python as
  `py -3` (the Windows launcher) first, then `python`, and installs Pillow itself if it is missing
  (`<python> -m pip install --user pillow`; pip is only called that way, so `pip` need not be on PATH). If neither
  `py` nor `python` exists, install Python with `winget install Python.Python.3.12` and reopen the terminal.
- **Options:** `-Suites` (default: LoadResizeSave JpegEncode JpegDecode FillPolygon DrawText DrawShapes MapRender
  UiFrame Throughput), `-Memory yes|no|only` (the process memory suite; default yes), `-Device hardware|auto|warp` (default
  hardware: fails if there is no GPU), `-Adapter <part of the GPU name>` with several GPUs,
  `-D2DThreading per|shared|both` (the Direct2D threading modes of Throughput, default both: see below),
  `-Wpf yes|no` (WPF's software path in UiFrame, Throughput and the check; default yes), `-WpfWindow yes|no` (the
  on-screen measurement; default yes), `-SkipCheck` (no output comparison).
- **Output:** `out/direct2d-gpu/`: `report.md`/`report.html` (the meta lists the GPU, driver version and Windows
  version), `memory-report.md`, `check/compare.md` with `check/contact-sheet.png` (the outputs side by side), and
  `wpf-window.md` (also appended to `report.md`) with one captured frame per engine and case in `wpf-window-capture/`.
- **Reading it:** the `Direct2D` column is draw-only (drawing, EndDraw, GPU flush and wait), `Direct2D Readback` adds
  the copy of the pixels into memory (what SDM and GDI+ produce). The path gradient case is `n/a`: Direct2D has no
  path gradient brush. The CI job (`bench-direct2d.yml`) measures WARP, Direct2D's software rasterizer, because
  GitHub's runners have no GPU.
- **WPF:** WPF renders through milcore on Direct3D 9 on screen, or with its own software rasterizer; not through
  Direct2D. The `WPF (software)` column renders each frame into a `RenderTargetBitmap` (the software rasterizer) and
  copies the pixels out, like SDM's bitmap. The on-screen table (`wpf-window.md`) has three rows per case: WPF hardware,
  WPF software (`RenderMode.SoftwareOnly`) and SDM drawing into a Bitmap that is blitted into a WPF window through a
  `WriteableBitmap` (how WPF-NT on SDM presents). WPF is vsync-locked, so the on-screen fps caps at the refresh rate;
  the comparable number is **build + submit**, the UI thread's time per frame (WPF: replaying the display list into the
  visuals and committing them to the render thread; SDM: drawing the whole frame and copying it). WPF's render-thread
  rasterization is not in that number; it shows in the frame interval when it cannot keep up. It needs an interactive
  desktop session at the console (not a service; Remote Desktop renders without the local GPU) and takes a few
  minutes: leave the machine alone while the windows flash by.
- **Threads:** Throughput runs the UI workloads (WindowFrame, WindowFrame4K, WindowFrameZoom2, DataGrid, OpacityLayers,
  Effects) on 1, 2, 4, 8 and 16 workers, each worker drawing its own frames. Direct2D runs in two modes: **per device**
  (every worker its own D3D11 device, Direct2D device and context: independent renderers) and **shared device** (one
  D3D11 and one Direct2D device, a device context and target per worker: one application with several windows; every
  direct D3D11 call goes through the Direct2D factory lock). Either way all workers render on the one GPU. The
  report's Scaling table gives fps (workers / round time) and the parallel efficiency, fps(n) / (n x fps(1)), per
  engine; with more workers than cores the efficiency is bounded by cores / workers. See `bench/README.md`, "UI
  throughput" and "Direct2D".

## Impeller
`tools/run-impeller.sh` runs Impeller (Flutter's 2D renderer, through the standalone SDK's C API that Flutter publishes
as a prebuilt `impeller_sdk.zip`) against SDM and SkiaSharp on Linux and writes `out/impeller/report.md`. Impeller
needs a GPU API; the runner draws offscreen through OpenGL ES on a headless EGL context, so it uses the GPU when the
machine has one and Mesa's llvmpipe (software) otherwise (`LIBGL_ALWAYS_SOFTWARE=1` forces it). The suites are
UiFrame, DrawShapes, DrawText, FillPolygon and MapRender, each in a draw-only and a readback variant like Direct2D.
bench/README.md, "Impeller", lists what is measured and what is not applicable.

```
tools/run-impeller.sh
LIBGL_ALWAYS_SOFTWARE=1 SUITES="UiFrame" tools/run-impeller.sh
```

## UI frame suite
`UiFrame` measures what a WPF or Direct2D UI draws per frame: a window of about 300 controls at 1080p and 4K, the same
window zoomed (1.25, 1.5, 2.0), nested opacity layers with a mask, a drop shadow and a blurred (acrylic-like)
backdrop, a 200x200 dirty-region repaint, a scrolling 50x10 data grid and one frame of a slide-in animation (with
the worst frame in the report note). Every engine (SDM, GDI+, SkiaSharp, Direct2D, WPF) replays the same display list.
The report shows ms per frame; fps is 1000 / ms. A 1080p window frame takes 3.9 ms with SDM (about 256 fps)
on GitHub's Windows runner, against 11.7 ms for GDI+ (85 fps) and 4.6 ms for Direct2D on WARP (217 fps). bench/README.md, "UI frame suite", describes each case and the
caveats (the Effects blurs are different implementations: System.Drawing has no blur API).

## The NT family

| Project | What it is | Website | Source |
|---|---|---|---|
| SystemDrawing-NT | System.Drawing, fully managed: the drawing engine under the other three | [system-drawing.org](https://system-drawing.org) | [iceteagrouplab/System.Drawing.Managed](https://github.com/iceteagrouplab/System.Drawing.Managed) |
| WinForms-NT | Windows Forms on every platform | [winforms-nt.org](https://winforms-nt.org) | [iceteagroup/WinForms-NT](https://github.com/iceteagroup/WinForms-NT) |
| WPF-NT | WPF on every platform | [wpf-nt.org](https://wpf-nt.org) | [iceteagroup/WPF-NT](https://github.com/iceteagroup/WPF-NT) |
| MAUI-NT | .NET MAUI on every platform, every control drawn | [maui-nt.org](https://maui-nt.org) | [iceteagroup/MAUI-NT](https://github.com/iceteagroup/MAUI-NT) |

Tools for each framework:

| | WinForms-NT | WPF-NT | MAUI-NT |
|---|---|---|---|
| Visual designer | [WinForms-NT-Designer](https://github.com/iceteagroup/WinForms-NT-Designer) | [WPF-NT-Designer](https://github.com/iceteagroup/WPF-NT-Designer) | [MAUI-NT-Designer](https://github.com/iceteagroup/MAUI-NT-Designer) |
| PDF viewer | [WinForms-NT.PdfViewer](https://github.com/iceteagroup/WinForms-NT.PdfViewer) | [WPF-NT.PdfViewer](https://github.com/iceteagroup/WPF-NT.PdfViewer) | [MAUI-NT.PdfViewer](https://github.com/iceteagroup/MAUI-NT.PdfViewer) |

Benchmarks of the drawing engine: **SDM-Benchmarks** (this repository).

## Authors

Created by **Gianluca Pivato** ([Ice Tea Group](https://iceteagroup.com)), developed together with **Claude**
(Anthropic's AI model). See [AUTHORS.md](AUTHORS.md).

## License

MIT, Copyright (c) Ice Tea Group LLC: see [LICENSE.txt](LICENSE.txt). The compared libraries and the benchmark inputs
keep their own licenses: see [bench/README.md](bench/README.md).
