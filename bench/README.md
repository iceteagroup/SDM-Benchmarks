<p align="center">
<a href="https://systemdrawing-nt.org"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/bench-dark.svg"><img src="../docs/images/banner/bench-light.svg" alt="One benchmark, ten engines: photos, shapes, text, maps and application windows, drawn by SDM and nine others." width="100%"></picture></a>
<br>
<a href="https://systemdrawing-nt.org/doom"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/doom-dark.svg"><img src="../docs/images/banner/doom-light.svg" alt="Doom" width="25%"></picture></a><a href="https://systemdrawing-nt.org/performance"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/performance-dark.svg"><img src="../docs/images/banner/performance-light.svg" alt="Performance" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/examples/svg/"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/examples-dark.svg"><img src="../docs/images/banner/examples-light.svg" alt="Examples" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/docs-dark.svg"><img src="../docs/images/banner/docs-light.svg" alt="Docs" width="25%"></picture></a>
</p>

# System.Drawing benchmarks

A BenchmarkDotNet suite of common imaging and drawing workloads (load-resize-save, JPEG encode and decode, polygon,
text and shape drawing, map rendering, image processing and filters, concurrent throughput, process memory), to show
where System.Drawing.Managed (SDM) stands against SkiaSharp, Magick.NET, NetVips, MagicScaler and
(on Windows) GDI+. No comparator library's source was read: every comparator is used as a black-box NuGet package
through its public API.

This is a test tool. It is never packed or shipped, and its inputs are downloaded by `prepare.py` into
`bench/inputs/` (git-ignored). No third-party data is committed.

## Layout

```
bench/
  System.Drawing.Benchmarks.csproj   one project, one runner per flavour (-p:BenchTarget=...)
  Directory.Build.props              per-flavour bin/obj (bin/<flavour>/...)
  Program.cs                         run | check | loop | report | memory | memory-report
  Infrastructure/                    inputs, scenes, job, worker pool, result export, report, memory suite (BCL + BenchmarkDotNet)
  SystemDrawing/                     the suites written against the System.Drawing API
  Comparators/                       the same suites for SkiaSharp, Magick.NET, NetVips, MagicScaler
  Direct2D/                          the same suites for Direct2D, DirectWrite and WIC (Windows)
  Wpf/                               the UI frame suites for WPF, and the on-screen measurement (Windows)
  Impeller/                          the drawing and UI frame suites for Impeller (C API through P/Invoke, OpenGL ES)
  SdmGpu/                            the SDM GPU runner: starts the GPU package, counts what it does (its suites are SystemDrawing/)
  SkiaGpu/                           the SkiaSharp GPU runner: device, canvas and Processing (its other suites are Comparators/)
  ProGpu/                            the ProGPU runner's device info (its suites are SystemDrawing/)
  prepare.py                         downloads and generates the inputs (Python 3 + Pillow)
  lib/                               the prebuilt SDM DLL under test (sdm/) and the SVG scene
  android/, ios/                     the same cases as Android and iOS apps
```

SDM and System.Drawing.Common define the same type names, so they cannot share an assembly. The project therefore
builds one runner per target from shared sources:

| Flavour | Build | Compiles | System.Drawing is |
|---|---|---|---|
| `sdmdll` | `-p:BenchTarget=sdmdll [-p:SdmDll=<path of the DLL>]` | `SystemDrawing/` | the prebuilt SDM DLL (default: `lib/sdm/`) |
| `gdiplus` | `-p:BenchTarget=gdiplus` | `SystemDrawing/` | System.Drawing.Common 8.0.0 (GDI+, Windows only at run time) |
| `comparators` | `-p:BenchTarget=comparators` | `Comparators/` | not referenced |
| `direct2d` | `-p:BenchTarget=direct2d` | `Direct2D/` | not referenced (Direct2D, DirectWrite, WIC; `net8.0-windows`, Windows only at run time) |
| `impeller` | `-p:BenchTarget=impeller` | `Impeller/` | not referenced (Impeller through its C API on OpenGL ES/EGL; Linux only at run time; `tools/get-impeller.sh` fetches the library) |
| `progpu` | `-p:BenchTarget=progpu` | `SystemDrawing/`, `ProGpu/` | ProGPU.System.Drawing.Common (WebGPU through wgpu-native; `net10.0`) |
| `sdmgpu` | `-p:BenchTarget=sdmgpu [-p:SdmPackageVersion=<version>]` | `SystemDrawing/`, `SdmGpu/` | SDM and its optional GPU package, both from nuget.org |
| `skiagpu` | `-p:BenchTarget=skiagpu` | the drawing suites of `Comparators/`, `SkiaGpu/` | not referenced (SkiaSharp on Direct3D 12, Metal or Vulkan; `net10.0`) |
| `wpf` | `-p:BenchTarget=wpf` | `Wpf/` (plus the System.Drawing UI painter for `wpf-window`) | the SDM DLL in `lib/sdm/`, used only by `wpf-window` (WPF; `net8.0-windows`, `UseWPF`, Windows only at run time) |

The project also has an `sdm` flavour, the default without `BenchTarget`, which builds SDM from source. It expects the
folders of the System.Drawing.Managed repository and is not used here: always pass `-p:BenchTarget`.

The System.Drawing suites are the same source for SDM and GDI+. Features missing from a target are compiled out: the SVG
suite needs SDM's `SvgDocument`.

Benchmark classes share a name across flavours (`LoadResizeSave`, `FillPolygon`, ...). A System.Drawing method is
named `SystemDrawing` and is reported under the run label (`SDM new`, `GDI+`); comparator methods are
named after the library, with a suffix for variants (`SkiaSharp TargetSize`, `Magick SizeHint`,
`NetVips FullDecode`).

## Suites

All suites are single-threaded except `Throughput`. NetVips runs with concurrency 1 and no operation cache, Magick.NET
with one thread. SkiaSharp gets `SKGraphics.Init()`: without it, SkiaSharp 4 draws with SSE2 only on x64. SDM's SVG filters can use several threads (only
`ComplexVector`). Drawing canvases are cleared to white before each operation; drawing is antialiased.

| Suite | What one operation does | Implementations |
|---|---|---|
| LoadResizeSave | For each of `Environment.ProcessorCount` photos (max 8): load, fit inside 150x150 (aspect kept), bicubic-class resampling, save JPEG q75 to memory, no metadata | System.Drawing (`DrawImage`, `HighQualityBicubic`); SkiaSharp (Mitchell) and `TargetSize` (`SKCodec` scaled decode); Magick (Catrom) and `SizeHint` (`jpeg:size`); NetVips (`Thumbnail`, shrink-on-load) and `FullDecode` (`Resize`, cubic); MagicScaler (always reduced decode) |
| JpegEncode | Encode one decoded image at quality 75/90/100, 4:2:0 | System.Drawing (`Image.Save` + `EncoderParameters`), SkiaSharp |
| JpegDecode | Decode five images from memory (small mono, mid 4:2:0 + EXIF, small 4:4:4, mid progressive, huge 4:2:0 + EXIF) | System.Drawing (`new Bitmap(stream)` + `LockBits`), SkiaSharp |
| FillPolygon | Fill US states (every ring of a state in one even-odd path, one colour per state): all states on 7200x4800; Mississippi, Utah alone on 1000x1000 | System.Drawing (`FillPath`), SkiaSharp, Impeller |
| DrawText | 26 lines x 60 characters at 16 px on 800x600: `Plain`, `Decorated` (underline + strikeout), `Outlined` (glyph paths filled and stroked 1 px), `RepeatedGlyphs` (one glyph) | System.Drawing, SkiaSharp (decorations drawn as rectangles from the font metrics), Impeller |
| DrawShapes | On 800x600: `DrawPolygon` (25 x 12 vertices, pen 3 px), `DrawBeziers` (100, pen 3 px), `FillRectangle` (1,000), `FillWithPattern` (diagonal-cross hatch in an ellipse), `FillPathGradientBrush` (6 colours on a hexagon), `EllipseStressTest` (500 translucent ellipses) | System.Drawing, SkiaSharp (no path gradient: a sweep gradient under a white radial centre), Impeller |
| MapRender | Road map on 2000x1500: urban areas filled, roads stroked 1-3 px, round joins and caps | System.Drawing, SkiaSharp, Impeller |
| UiFrame | One complete UI frame (see "UI frame suite" below): a control-heavy window at 1080p and 4K, zoomed 1.25/1.5/2.0, opacity layers, effects, a dirty-region repaint, a data grid, an animation tick | System.Drawing, SkiaSharp, Direct2D and Impeller (draw-only and readback) |
| ComplexVector | Render `lib/4-stress.svg` (our own scene) | SDM only (`SvgDocument.Render`) |
| Processing | On a 2048x1365 photo, producing a new image: `Resize` (to 1/4, bicubic), `Crop` (centre half), `Rotate` (45 degrees, bilinear), `Skew` (20/10 degrees, bilinear) | System.Drawing (`DrawImage` with transforms, `Bitmap.Clone`), SkiaSharp, Magick, NetVips |
| LargeImages | On 1920x1080 and 3840x2160 canvases, with the same photo scaled to that size: `Rotate` (7 degrees, bicubic), `Enlarge` (the top left quarter to the whole canvas, bicubic), `Blur` (the whole canvas, sigma 12), `Shadow` (of an ellipse, sigma 12) | SDM (`DrawImage`, `ImageEffects`), GDI+ and ProGPU (`Rotate` and `Enlarge` only: System.Drawing has no blur), SkiaSharp (Mitchell; blur and drop-shadow image filters, the blur filter created for each operation because Skia keeps the result of a filter over an image) |
| GaussianBlur | Sigma 3 on the same photo | SkiaSharp, Magick, NetVips (not run for SDM, whose `ImageEffects.GaussianBlur` is measured in `UiFrame` Effects; GDI+ has no blur) |
| DetectEdges | Each library's default edge operator | Magick (`Edge(1)`), NetVips (`Sobel`); SkiaSharp has no edge detector (a 3x3 convolution filter takes ~8 s on the CPU and is left out) |
| Throughput | One unit of work on each of N dedicated worker threads at once, every worker with its own objects. Units: `LoadResizeSave` of one 2892x2496 photo and `DrawScene` (100 translucent ellipses, 200 translucent rectangles, 25 stroked polygons, 8 text lines on 800x600), on 1, 2 and 4 workers; the UI workloads (one UiFrame frame per worker, see "UI throughput" below) on 1, 2, 4, 8 and 16 workers | System.Drawing, SkiaSharp, Direct2D (per device and shared device, draw-only and readback), WIC |

The map scene (MapRender) and the complex vector scene (ComplexVector) stand in for a city street map and the
Ghostscript tiger, the usual inputs of such workloads (see Substitutions below).

## Inputs, sources and licences

`prepare.py` (Python 3, Pillow) writes everything into the folder it is given (`bench/inputs`) and records it in `manifest.json`.
It is idempotent; delete a folder to rebuild it.

| Input | Source | Licence |
|---|---|---|
| 10 photos, `raw/nasa/*.jpg` (Kennedy Space Center wildlife series: KSC-2014-1679/1682/1683/1685, KSC-2012-6468/6470/6472/6474/6476/6478) | `https://images-assets.nasa.gov/image/<id>/<id>~orig.jpg` (via the images.nasa.gov API) | NASA imagery, public domain (US government work; NASA media usage guidelines) |
| US states | Natural Earth 10m admin-1 states and provinces, `https://raw.githubusercontent.com/nvkelso/natural-earth-vector/v5.1.2/geojson/ne_10m_admin_1_states_provinces.geojson` | Public domain (Natural Earth terms of use) |
| Road map | Natural Earth 10m roads and urban areas (same repository, `ne_10m_roads.geojson`, `ne_10m_urban_areas.geojson`) | Public domain |
| Complex vector scene | `lib/4-stress.svg` (from System.Drawing.Managed, generated by its `samples/generate.py`) | Ours |
| Fonts | DejaVu Sans from the system (`/usr/share/fonts/truetype/dejavu/`), Arial on Windows; `BENCH_FONT` overrides | System fonts, not redistributed |

Generated from those:

- `lrs/`: eight photos with the pixel sizes of eight originals of the USGS "Bee Heads" album (5256x3444,
  4994x3553, 4416x2976, 3831x3686, 3343x3134, 3182x3444, 2892x2496, 2244x2022; read from the album page), centre-cropped
  from the four 5616x3744 NASA originals and downscaled with Lanczos (no upscaling), q90 4:2:0 with the camera EXIF,
  every other one progressive.
- `jpeg/`: `large.jpg` (a 5616x3744 camera original, 4:4:4 q94), `small-444.jpg` (640x480 4:4:4),
  `mid-420-exif.jpg` (2048x1365 4:2:0 + EXIF), `mid-420-progressive.jpg` (2048x1365), `huge-420-exif.jpg`
  (7200x4800, upscaled, + EXIF), `small-mono.jpg` (640x480 greyscale), `large-badrst-progressive.jpg` (4000x2667
  progressive, restart interval 64, one RST marker renumbered out of sequence), `adobergb-icc.jpg` (1600x1067 with an
  ICC v2 profile built by `prepare.py` from the ICC specification with the Adobe RGB (1998) primaries), `cmyk.jpg`
  (Adobe CMYK, APP14 transform 0), `ycck.jpg` (Adobe YCCK, APP14 transform 2; colours checked against ImageMagick).
- `geo/us-states.json` (US states and DC, every ring, Aleutians wrapped across the antimeridian) and
  `geo/map-france.json` (roads and urban areas inside lon -5.5..10, lat 41..51.5).

### Substitutions

| Intended input | Used here | Why |
|---|---|---|
| USGS "Bee Heads" Flickr album (flickr.com/photos/usgsbiml/albums/72157633925491877) | Public-domain NASA photos resized to the album's original sizes | The Flickr image CDN refuses this machine's network range (HTTP 429 "CIDR range blocked"); Wikimedia Commons (which mirrors many USGS bee photos) refused too; www.usgs.gov returns 403 |
| A JPEG test corpus with special cases | Files generated from the NASA photos with the same characteristics | No public-domain corpus of such files was at hand; the special cases (CMYK, YCCK, ICC, bad RST) are generated |
| Paris city map (OpenStreetMap) | Natural Earth roads and urban areas of France | The Overpass API was unreachable from here; Natural Earth is public domain |
| Ghostscript tiger | `lib/4-stress.svg` | No clearly licensed copy of the tiger; ours is a heavier scene |

## Comparator packages and licences

Used only as benchmark dependencies of this never-shipped test project.

| Package | Version | Licence |
|---|---|---|
| BenchmarkDotNet | 0.15.8 | MIT |
| SkiaSharp, SkiaSharp.NativeAssets.Linux.NoDependencies | 4.154.0 | MIT (Skia: BSD-3-Clause) |
| Magick.NET-Q8-AnyCPU | 15.0.0 | Apache-2.0 (ImageMagick licence) |
| NetVips | 3.2.0 | MIT |
| NetVips.Native.linux-x64 / win-x64 | 8.18.7 | LGPL-3.0-or-later (libvips and bundled libraries) |
| PhotoSauce.MagicScaler | 0.15.0 | MIT |
| PhotoSauce.NativeCodecs.Libjpeg (Linux codec plug-in for MagicScaler) | 3.2.0-preview1 | MIT (libjpeg-turbo: IJG/BSD) |
| System.Drawing.Common (gdiplus flavour; the SDM flavours reference it with `ExcludeAssets="compile"`) | 8.0.0 | MIT |
| Vortice.Direct2D1 (with the Vortice.DirectWrite and Vortice.WIC namespaces), Vortice.Direct3D11, Vortice.DXGI (direct2d flavour) | 3.8.3 | MIT |
| ProGPU.System.Drawing.Common and its ProGPU.* dependencies (progpu flavour) | 0.1.0-preview.73 | MIT |
| Silk.NET.WebGPU.Extensions.WGPU (progpu flavour) | 2.23.0 | MIT |
| Pillow (prepare.py only) | 12.x | MIT-CMU |

## Running

`.github/workflows/bench.yml` runs a whole round on GitHub's runners (see the top-level README). By hand, from the
root of the repository:

```
python bench/prepare.py bench/inputs
export BENCH_INPUTS=$PWD/bench/inputs
dotnet build bench/System.Drawing.Benchmarks.csproj -c Release -p:BenchTarget=sdmdll
dotnet build bench/System.Drawing.Benchmarks.csproj -c Release -p:BenchTarget=comparators
dotnet bench/bin/sdmdll/Release/net8.0/DrawingBenchmarks.dll run --label "SDM new" --out out/sdm "*.FillPolygon.*"
dotnet bench/bin/comparators/Release/net8.0/DrawingBenchmarks.dll run --label Comparators --out out/comparators "*.FillPolygon.*"
dotnet bench/bin/sdmdll/Release/net8.0/DrawingBenchmarks.dll report --out out [--baseline "GDI+"] out/*/results-*.json
dotnet bench/bin/<flavour>/Release/net8.0/DrawingBenchmarks.dll check --save out/check [filter]   # each case once, outputs saved as PNG/JPEG
```

Run it on a quiet machine and do not build anything meanwhile.

Environment: `BENCH_INPUTS`, `BENCH_ITERATIONS` (5), `BENCH_WARMUP` (10), `BENCH_ITERATION_MS` (150).
`BENCH_MOVING=1` draws the scenes of FillPolygon, DrawText, DrawShapes and MapRender at another place in every operation,
less than a pixel away. Without it, a library can reuse what it kept of the same shape from the operation before.

The job (`Infrastructure/BenchConfig.cs`) runs in-process (the runner flavours are MSBuild properties that
BenchmarkDotNet's generated projects would not see) with 1 launch, 10 warm-up and 5 measured iterations of at least
150 ms, workstation non-concurrent GC.

`loop --seconds N <filter>` repeats the matching cases for a sampling profiler (`dotnet-stack report -p <pid>`,
`dotnet-trace`).

`check` is the sanity pass: it runs every case once, prints the time and the returned value (encoded sizes, pixel
counts), and with `--save` writes each drawing's canvas, so the outputs of the libraries can be compared by eye.

## Reading the report

- **Overview**: one row per suite and case, one column per library: mean time per operation and, in brackets, the
  ratio to the baseline (below 1 = faster than the baseline; SDM unless `--baseline` names another). Variants (`TargetSize`, `SizeHint`,
  `FullDecode`) are only in the detail tables.
- **Detail tables** per suite: every implementation with mean, standard error, allocated managed memory per
  operation, ratio and notes (failures).
- **Throughput**: ops/s at 1, 2 and 4 workers (workers / mean), the scaling factor (ops/s at N / ops/s at 1; 4.0x is
  perfect on 4 cores), allocation per unit of work, and ops/s against the baseline at 4 workers.
- **Scaling** (Throughput): per workload and implementation, frames (units) per second at every worker count,
  fps(n) = n / round time, and the parallel efficiency against one worker, fps(n) / (n x fps(1)). 100% is perfect
  scaling; 50% at 2 workers means two workers together draw no more than one. On a machine with C cores the best
  possible efficiency at n > C workers is about C / n (2-core CI runners: 25% at 8 workers, 12.5% at 16).
- Allocated memory is managed memory only: native allocations of SkiaSharp, Magick.NET, NetVips and MagicScaler are
  invisible, so their "0 B" does not mean they allocate nothing.
- Times from different machines are not comparable; compare ratios. The Windows job measures SDM, GDI+ and the
  comparators on the same runner.

## Windows (GDI+)

On Windows, `bench.yml` builds the `sdmdll`, `gdiplus` and `comparators` runners, runs every suite and the memory suite,
and writes the report with GDI+ as the baseline (`--baseline "GDI+"`).

## UI frame suite

`UiFrame` models what a WPF or Direct2D user interface draws per frame. Every case is one complete frame (the report
shows ms per frame; fps = 1000 / ms), painted from one display list (`Infrastructure/UiScene.cs`) that every engine
replays the way a retained-mode UI replays its render data: `SystemDrawing/UiFrame.cs` (SDM, GDI+),
`Comparators/UiFrame.cs` (SkiaSharp), `Direct2D/UiFrame.cs` (Direct2D, draw-only and readback) and `Wpf/UiFrame.cs`
(WPF, see "WPF"). The scenes are
built deterministically from a fixed layout. Text is Arial (or `BENCH_FONT_FILE`) at 9-14 px with grayscale
antialiasing everywhere (`TextRenderingHint.AntiAlias`, Direct2D grayscale, Skia antialiased; no ClearType), shapes
are antialiased, and resources (brushes, pens, fonts, paths, offscreen bitmaps, effects) are created once and reused,
as UI frameworks cache them.

| Case | What one frame is |
|---|---|
| `WindowFrame-1080p`, `WindowFrame-4K` | A window of about 300 items: title bar, toolbar of 20 buttons (rounded border, vertical gradient, label), tab strip, side tree of 30 items with 16 px icons scaled from a 32 px bitmap atlas, a form of 20 label and text box pairs (rounded, 1 px border, 12 px text), a card with a radial-gradient badge under a rounded-rectangle clip, a status bar, a 50% black modal overlay and a dialog on top. Every control is clipped to its bounds. At 4K the layout fills the larger window (same controls, larger panels) |
| `WindowFrameZoom-1.25`, `-1.5`, `-2.0` | The 1080p window under a scale transform on a canvas of the scaled size. SDM sets `Graphics.FractionalGridFitAdvances = true` where the property exists (SDM 4.2); GDI+, Skia and Direct2D draw as they normally do |
| `OpacityLayers` | Twelve cards of three nested semi-transparent groups (0.85, 0.75, 0.6) over stripes; two inner groups use a left-to-right opacity mask. Direct2D: `PushLayer` with an opacity, and an opacity brush (linear gradient) for the mask. System.Drawing: each group drawn into its own offscreen bitmap and composited with `DrawImage` and a `ColorMatrix` alpha (the standard GDI+ way); the mask multiplies the offscreen pixels by the fade (GDI+: a loop on `LockBits` pixels; SDM: `ImageEffects.ApplyOpacityMask` with a linear gradient brush, when the build has it). Skia: `SaveLayer` with an alpha paint, the mask as a `DstIn` gradient inside the layer |
| `Effects` | The window without its dialog, a panel with a drop shadow (sigma 12) and a panel with an acrylic-like backdrop (the window behind it blurred, sigma 14, under a translucent white tint). **Different implementations:** Direct2D uses its built-in Shadow effect (on a command list) and GaussianBlur effect (on a copy of the target region); GDI+ has no blur, so the shape or the copied region is blurred by a managed three-pass box blur (`BoxBlur`, a Gaussian approximation) on `LockBits` pixels; SDM uses its own effects API (`ImageEffects.DropShadow`, and `ImageEffects.GaussianBlur` with repeated edges for the backdrop, on a copy of the region made with `DrawImage`, which stays on the graphics card when the canvas is there; up to 4.2.1-beta.21 the copy was made through `LockBits`) when the SDM build has it (`BENCH_SDM_EFFECTS`), else the same `BoxBlur`; Skia uses a drop-shadow image filter and a `SaveLayer` backdrop blur. The report notes this on every Effects row |
| `DirtyRegion` | The full window is drawn once; one frame repaints only a 200x200 region around the hovered toolbar button: clip to the region, then repaint the controls that intersect it (without clearing the canvas) |
| `DataGrid` | 50 visible rows (plus the partly scrolled one) x 10 columns of 12 px text, every cell clipped, column hairlines, alternating row backgrounds, selected rows with a dashed focus rectangle. Every frame scrolls by 13 px, so the texts, row colours and selection change each frame and nothing can be cached between frames |
| `AnimationTick` | The 1080p window with the form panel sliding in (a translation that eases out over 60 frames); every operation is the next frame. The report gives the mean frame time and, in the note, the worst frame and the 99th percentile (over the second half of all frames run, so the JIT warm-up is excluded) |

The Direct2D readback variants read the whole frame back, as a server rendering UI images would.

### UI throughput

`Throughput` also has six UI workloads (not on Android): `WindowFrame` (1080p), `WindowFrame4K`, `WindowFrameZoom2`
(the 1080p window at scale 2.0), `DataGrid`, `OpacityLayers` and `Effects`, the UiFrame cases of the same name. One
operation is one round: every worker draws one frame of the workload at the same time, and the time is the wall time
of the round. They model an application that renders several windows (or a server that renders UI images) on several
threads.

- **Per-worker state.** Every worker has its own canvas or bitmap, Graphics or canvas object, painter (brushes, pens,
  fonts, paths, offscreen bitmaps, effects) and its own copy of the scene, so `DataGrid` scrolls to a new offset every
  frame on every worker, as in UiFrame. Only immutable data is shared (the inputs, the font files, the Direct2D and
  DirectWrite factories, and in Direct2D's shared-device mode the devices).
- **Worker counts.** 1, 2, 4, 8 and 16 for the UI workloads (`LoadResizeSave` and `DrawScene` stay at 1, 2 and 4).
  Cases with 8 or 16 workers run on a shorter BenchmarkDotNet job (`Bench-Heavy`: 4 warm-up and 3 measured
  iterations instead of 10 and 5; `BENCH_HEAVY_WARMUP` / `BENCH_HEAVY_ITERATIONS`), as one round is then 8 or 16
  frames: a 16-worker round of `WindowFrame4K` on GDI+ takes over half a second.
- **Oversubscription.** GitHub's runners have 2 cores (macOS: 5). With 8 and 16 workers there are 4 to 8 threads per
  core, so these rows measure how an engine behaves when oversubscribed (context switches, cache pressure, locks), not
  more parallelism; with perfect scaling the fps stays at the 2-worker level and the efficiency falls to 2 / n.
  The x64 runners' 2 logical cores are one physical core with simultaneous multithreading (an Azure 2-vCPU VM), so
  even 2 workers gain only what SMT gives (often nothing for SDM, whose single thread already keeps the core busy);
  the ARM64 runners have 2 physical cores, macOS 5 (virtual).
- **The GPU is shared.** Direct2D workers draw in parallel on the CPU side, but all of them render on the one GPU (or
  on WARP, which has its own thread pool), so the GPU work does not scale with the workers at all.
- **Correctness.** `check --save` saves one frame (worker 0 with one worker) per UI workload and engine,
  `throughput-<engine>-1--<workload>.png`, which `tools/compare-outputs.py` compares with SDM's (and GDI+'s) like the
  UiFrame frames; and for every worker count it compares every worker's last frame with worker 0's and prints
  `workers ... identical` or a `DIFF` line (a difference would mean state shared between threads).

Caveats: the scenes are equivalent, not identical: text is laid out by each engine (DirectWrite and Skia start a line
1/6 em to the right, the inset of System.Drawing's `StringFormat.GenericDefault`, and their baselines can differ by a
pixel), GDI+ draws the radial gradient with a `PathGradientBrush` on the circle, and the blurs of `Effects` are
different algorithms. `check --save` writes every frame, and `tools/compare-outputs.py` compares them in a contact sheet.

## Direct2D

The `direct2d` flavour (`Direct2D/`) measures Direct2D 1.1, DirectWrite and WIC through the Vortice bindings (3.8.3;
Vortice.Direct2D1 also carries the DirectWrite and WIC APIs, there are no separate packages). It is a separate
flavour (`net8.0-windows`, `EnableWindowsTargeting` so it also compiles on Linux) so that the cross-platform
`comparators` build is unchanged.

**What is measured.** Every drawing case draws the same scene as the System.Drawing case: the same geometry,
colours, pen widths, canvas size, text and font (Arial through DirectWrite, or the file in `BENCH_FONT_FILE`, loaded
into a custom DirectWrite font collection), antialiased (`AntialiasMode.PerPrimitive`, grayscale text). Each case
has its own D3D11 device (BGRA support), a Direct2D device and device context on it, and renders into a D3D11
texture (B8G8R8A8 premultiplied, the case's canvas size) bound as the context's target bitmap. Two variants:

| Variant | One operation |
|---|---|
| `Direct2D` (draw-only) | BeginDraw, Clear, the drawing, EndDraw, then a D3D11 Flush and a wait on an `Event` query (spin, then yield) until the device has finished: the time includes the GPU work, not only the command submission |
| `Direct2D Readback` | The same drawing and EndDraw, then CopyResource into a staging texture, Map (waits for the device), a copy of every row into a CPU buffer, Unmap: a bitmap in memory, which is what SDM and GDI+ produce |

Suites: FillPolygon (all states, Mississippi, Utah; one even-odd path geometry per state), DrawShapes (polygons and
Béziers as path geometries built per call, like SkiaSharp; rectangles; the hatch pattern as an 8x8 diagonal-cross
bitmap tiled by a nearest-neighbour bitmap brush, which is GDI+'s DiagonalCross; translucent ellipses), DrawText
(`Plain`: `DrawText` per line; `Decorated`: a text layout per line with underline and strikethrough; `Outlined`: the
glyph-run outline geometry of each line from `IDWriteFontFace.GetGlyphRunOutline`, filled gold and stroked 1 px;
`RepeatedGlyphs`), MapRender (round joins and caps through a stroke style), UiFrame (above) and Throughput
`DrawScene` and the UI workloads. Text lines
start 1/6 em to the right of x, the inset System.Drawing's `StringFormat.GenericDefault` adds, so that the glyphs land
in the same place.

**Images (WIC).** An extra group, reported as `WIC` (no GPU involved): LoadResizeSave (WIC decoder,
`IWICBitmapScaler` with `HighQualityCubic` to fit 150x150, WIC JPEG encoder at quality 0.75, no metadata), JpegDecode
(WIC decoder on a memory stream, `CopyPixels` of the whole frame) and JpegEncode (decoded once to 24bpp BGR, encoded at
75/90/100 with WIC's default 4:2:0), and Throughput `LoadResizeSave`.

**Throughput: two threading modes.** One multithreaded Direct2D factory (`D2D1_FACTORY_TYPE_MULTI_THREADED`) in
both; each mode has a draw-only and a readback variant, so Direct2D has four Throughput columns:

| Mode | Columns | What every worker has | What it models |
|---|---|---|---|
| Per device (`Direct2D_PerDevice`) | `Direct2D (per device)`, `Direct2D Readback (per device)` | its own D3D11 device, Direct2D device, device context and target | independent renderers (or processes) that share nothing but the GPU |
| Shared device (`Direct2D_SharedDevice`) | `Direct2D (shared device)`, `Direct2D Readback (shared device)` | its own device context and target on one D3D11 device and one Direct2D device shared by all workers | one application with several windows, the usual Direct2D design |

In the shared mode all workers submit through the device's one immediate context. Direct2D serializes its own use of
it with the factory lock; every direct D3D11 call of a worker (the event query and Flush of draw-only, the
CopyResource, Map and Unmap of the readback, the query polls) takes the same lock (`ID2D1Multithread::Enter/Leave`),
and the D3D11 device is multithread-protected (`ID3D11Multithread::SetMultithreadProtected`). The readback waits for
its copy with an event query outside the lock, so that Map does not hold the lock while the GPU finishes, and copies
the rows out with the lock released. Trade-offs: the shared device saves a device per window (memory, creation time,
one driver context) and lets windows share resources, but every flush is serialized on the lock and on the one
context, so CPU-side work after EndDraw scales worse; per-device contexts never wait for each other on the CPU side,
but each device costs memory and the driver still time-slices the one GPU. `BENCH_D2D_THREADING=per|shared|both`
(default `both`; the script's `-D2DThreading`) selects the modes.

**Not applicable** (reported as `n/a`, not approximated):

| Case | Why |
|---|---|
| DrawShapes `FillPathGradientBrush` | Direct2D has no path gradient brush (only linear and radial gradients) |
| ComplexVector, Processing, GaussianBlur, DetectEdges | Not part of the Direct2D runner (the SVG scene uses filters and a mask that Direct2D's SVG renderer does not support) |

**Device: WARP vs GPU.** `BENCH_D2D_DEVICE=hardware|warp|auto` (default `auto`: a GPU if there is one, else WARP;
`hardware` fails without a GPU). A "Microsoft Basic Render Driver" adapter, which a GPU-less VM exposes as hardware, is
software and does not count. `BENCH_D2D_ADAPTER` (part of the name) picks one of several GPUs; otherwise the
high-performance one is used. The device, adapter, driver version and feature level are printed (`d2d-info`), stored
in the report meta and in the note of every Direct2D row, and in the BenchmarkDotNet job id (`Bench-D2D-WARP`).
GitHub's runners have no GPU, so the published results measured **WARP**, Direct2D's software rasterizer: it runs on the CPU, on
its own pool of threads (so these rows are not single-threaded, unlike the rest of the suites), and says little about
Direct2D on a GPU.

**Memory suite.** `Direct2D` (DrawText, MapRender: a worker's own device; per operation a new target texture,
staging texture and CPU buffer, drawn and read back) and `WIC` (LoadResizeSave, JpegDecode). On a GPU the textures live
in video memory, which the process counters do not see; on WARP they are process memory.

**Correctness check.** `check --save <dir>` saves one PNG per case from the readback; `tools/run-windows-gpu.ps1` also saves the SDM
and GDI+ outputs, and `tools/compare-outputs.py` writes `check/compare.md` (per case the mean absolute difference and
the share of pixels differing by more than 32 and 96, Direct2D against SDM and GDI+, and SDM against GDI+ for scale)
and `check/contact-sheet.png` (SDM | GDI+ | Direct2D | difference). In the first round every case drew the same scene:
shapes and polygons differ by antialiasing only, text by hinting and about a pixel of placement (as much as SDM
differs from GDI+), and the hatch pattern because GDI+ and SDM filter it under antialiasing while the Direct2D bitmap
brush tiles it crisply.

**Runs.** No workflow in this repository runs Direct2D. On a Windows machine, `tools/run-windows-gpu.ps1` (formerly
`tools/run-direct2d.ps1`, which still works; see the top-level README) builds the runners, runs the suites, the memory
suite and the output check, and writes one report with GDI+ as the baseline.

**Reading the results.** Draw-only is the time Direct2D needs to get the scene into GPU memory, the right comparison
when the image goes to the screen or stays on the GPU. Readback is the comparison with SDM and GDI+ when the result is
needed in memory (to encode it, for example); on a GPU the copy over the bus can dominate small scenes. A ratio below
1 means faster than GDI+.

## ProGPU

The `progpu` flavour measures [ProGPU](https://github.com/wieslawsoltes/ProGPU), a GPU renderer for .NET on WebGPU
(wgpu-native: Direct3D 12, Vulkan or Metal), through its own replacement of System.Drawing.Common, the package
`ProGPU.System.Drawing.Common`. It compiles the same `SystemDrawing/` sources as SDM and GDI+, so all three run the same
calls. ProGPU's native scene API is not measured.

**What is timed.** SDM and GDI+ have drawn when a call returns. ProGPU only records the call, so its operations are
completed explicitly (`Sd.Finish`, compiled out for the other engines), in two variants:

| Variant | One operation |
|---|---|
| `ProGPU` (draw-only) | The drawing, then `Graphics.Flush()`, which submits it, and wgpu-native's blocking `DevicePoll`, which waits for the GPU |
| `ProGPU Readback` | The drawing, then `LockBits` of the whole canvas: the pixels in memory, which is what SDM and GDI+ produce |

ProGPU's own waits (`Graphics.Flush(FlushIntention.Sync)`, `WgpuContext.PollDevice(true)`, `WaitIdle`) sleep between
polls. On Windows such a sleep lasts until the next timer tick, so with them most cases took about 16 ms whatever they
drew (measured on a Radeon Pro WX 2100: 15.4 ms for a text page that `DevicePoll` reports done after 0.4 ms). The
benchmark leaves that sleep out; an application that calls `Flush(FlushIntention.Sync)` gets it. An operation with a WebGPU error or a lost GPU device is reported as failed.

The image suites (LoadResizeSave, JpegDecode, JpegEncode) end in memory anyway and have one variant. In UiFrame's
OpacityLayers and Effects the painter itself locks bitmaps within the frame, as it does for GDI+, so even the draw-only
variant reads pixels back there.

**Reading it.**

- ProGPU keeps the coverage of a path it has drawn and reuses it. FillPolygon, MapRender and UiFrame draw the same
  path objects every operation, so they show the repeated frame; the first one is much slower (on llvmpipe the first
  frame of `all-states` took over three minutes, later ones about 0.2 s).
- ProGPU targets .NET 10. Its scripts run every engine on the newest installed runtime (`DOTNET_ROLL_FORWARD=LatestMajor`;
  the report names it), so the times are not those of the .NET 8 reports.
- `progpu-info` prints the package version and the adapter; the adapter is also in every row's note and in the job id
  (`Bench-ProGPU-GPU` or `-software`). `PROGPU_WGPU_BACKEND` picks the graphics API. Without a GPU it runs on a
  software driver (Mesa's llvmpipe), which uses every core and says little about ProGPU on a GPU.
- No memory suite: GPU memory is invisible to the process counters.
- The outputs show the same scenes. Differences from SDM: ProGPU's text at 16 px sets slightly narrower lines, its
  hatch pattern is lighter, and its Bézier curves are flattened coarsely enough to show corners.

**Runs.** `tools/run-progpu.sh` (Linux) and `tools/run-progpu.ps1` (Windows, with GDI+) write `out/progpu/report.md`
with SDM on the CPU as the baseline. They also run the next two.

## SDM GPU and SkiaSharp GPU

**`SDM GPU`** is SDM with its optional package `IceTeaGroup.SystemDrawing-NT.Gpu` and `GpuAcceleration.Mode = GpuMode.Auto`.
The package takes over large blurs, drop shadows and images that are scaled, rotated or skewed, and only where it expects
the GPU of the computer to be faster; everything else is drawn by the CPU as before. Every result ends in memory, so
there is no readback variant. The runner waits for the package's own start (`WarmUp`) before it measures.

**`SDM Full`** (`--gpu full`) is the same package with `GpuMode.Full`: SDM records the drawing and the GPU draws the whole
picture. It is the column to compare with `SkiaSharp GPU` and `ProGPU`, and it has the same two variants:

| Variant | One operation |
|---|---|
| `SDM Full` | The drawing, then a wait for the GPU: a 256 x 256 part of the picture is drawn into another bitmap and one pixel of it is read. SDM has no call that only waits, so this includes a second GPU operation, which the waits of SkiaSharp and ProGPU don't have |
| `SDM Full Readback` | The drawing, then `LockBits` of the whole canvas: the pixels in memory |

SDM keeps a picture in memory even in this mode when its size is below 65,536 or above 16 million pixels (FillPolygon
`all-states` is 7200 x 4800) and when its pixels are read again and again after little drawing. The note of such a row is
`CPU`. The mode needs a GPU: it stops on a software driver.

- The same runner with `--gpu off` is the baseline `SDM new`, so both columns are the same released build. Before, the
  baseline of this comparison was the DLL in `lib/sdm/`.
- The note of every row says how many GPU calls one operation made, or `CPU` when the package left the work there.
- Only the suites with such operations have an `SDM GPU` column: UiFrame, Processing, LargeImages, LoadResizeSave and
  Throughput.
- The package does not count software renderers as GPUs. On llvmpipe the CPU does all the work, and the column
  shows only what having the package costs then.

**`SkiaSharp GPU`** is SkiaSharp with Skia's GPU backend Ganesh: a `GRContext` on Direct3D 12 on Windows (the adapter
Windows ranks fastest), on Metal on macOS (the default GPU) and on Vulkan elsewhere, through SkiaSharp's packages `SkiaSharp.Direct3D.Vortice` and
`SkiaSharp.Vulkan.SharpVk` (Metal needs none). It runs the same drawing code as the `SkiaSharp` column. Skia records, like ProGPU, so there
are the same two variants:

| Variant | One operation |
|---|---|
| `SkiaSharp GPU` (draw-only) | The drawing, then `SKSurface.Flush()` and `GRContext.Submit(true)`, which waits for the GPU |
| `SkiaSharp GPU Readback` | The drawing, then `SKSurface.ReadPixels` of the whole canvas into memory |

Each benchmark, and each Throughput worker, has a `GRContext` and a queue of its own. Skia keeps uploaded images and
glyphs between operations, so the times are those of a repeated frame. JPEG encoding, decoding and LoadResizeSave do not
use the GPU and are not run. `sdmgpu-info` and `skiagpu-info` print the versions and devices.

## Impeller

The `impeller` flavour (`Impeller/`) measures [Impeller](https://github.com/flutter/flutter/tree/master/engine/src/flutter/impeller),
Flutter's 2D renderer, through its standalone SDK: the single-header C API (`impeller.h`) that Flutter's CI publishes
as a prebuilt `impeller_sdk.zip` for every engine commit. There is no .NET package: `Impeller/Native.cs` declares the
functions used with P/Invoke (AvaloniaUI's NImpeller generates full bindings from the same header, but publishes no
package). `tools/get-impeller.sh [engine sha | stable]` downloads the SDK into `bench/lib/impeller/<platform>/`
(git-ignored; `IMPELLER_SDK` points the runner elsewhere). The pinned engine is Flutter stable's as of December 2026
(`95122026668d`, SDK API 1.4.0); the SDK has no API stability guarantee, so a new engine may need the declarations
updated.

**Backend.** Impeller needs a GPU API: Metal, Vulkan or OpenGL ES. The SDK can draw offscreen only through OpenGL ES (a
surface that wraps a framebuffer object; Vulkan needs a window swapchain, Metal a drawable), so the runner creates a
headless EGL context (a 16x16 pbuffer, or Mesa's surfaceless platform), an RGBA8 + depth24/stencil8 framebuffer of the
canvas size, an Impeller OpenGL ES context and a surface wrapping the framebuffer. It is Linux only (x64 and ARM64):
Windows has no OpenGL ES without ANGLE, and macOS would need the Metal path. The EGL default display is the GPU's
driver; `LIBGL_ALWAYS_SOFTWARE=1` selects Mesa's **llvmpipe**, a software rasterizer that runs on its own threads
(`LP_NUM_THREADS`, default one per core), so software rows are not single-threaded, like Direct2D on WARP. The renderer
string is printed (`impeller-info`), stored in every row's note and in the BenchmarkDotNet job id
(`Bench-Impeller-GPU` or `Bench-Impeller-software`). Impeller's own documentation says software rendering is for
testing only: llvmpipe numbers say little about Impeller on a GPU.

**What is measured.** Like Direct2D, two variants per case:

| Variant | One operation |
|---|---|
| `Impeller` (draw-only) | A new display list builder, a white DrawPaint, the scene recorded into it, the display list built and drawn on the surface (Impeller encodes the GPU commands), then `glFinish`: the time includes the CPU recording and the GPU work |
| `Impeller Readback` | The same, then `glReadPixels` of the whole frame into a CPU buffer, which is what SDM and GDI+ produce |

Paths, paints and colour sources are built once in the set-up where the other engines also cache them (FillPolygon,
MapRender), and per frame where they build them per frame (DrawShapes polygons and Béziers). Impeller always
antialiases. Suites:

- **FillPolygon**, **MapRender**, **DrawShapes**: the same scenes. The hatch pattern is the 8x8 diagonal-cross tile as
  an image colour source (repeat, nearest). `FillPathGradientBrush`: Impeller has no path gradient, so, like SkiaSharp,
  a sweep gradient through the six colours with a white radial gradient drawn over it (Impeller has no compose shader:
  the hexagon is drawn twice).
- **DrawText**: the font file (`Inputs.FontFile`, DejaVu Sans on Linux) registered in a typography context; one
  paragraph per line and frame (shaped and laid out by Impeller's text engine, no wrapping), drawn at the top of its
  line box. `Decorated`: the paragraph's underline; this SDK build ignores the line-through decoration, so the
  strikeout is a rectangle at the font's OS/2 strikeout position and size (SkiaSharp draws both as rectangles).
  `Outlined` is **not applicable**: the SDK has no API for glyph outlines.
- **UiFrame**: `ImpUiPainter` records the display list as `SkUiPainter` does: clips and transforms through
  Save/Restore, groups through SaveLayer with an alpha paint (the mask as a DstIn linear gradient), text as paragraphs
  (laid out every frame), icons with DrawTextureRect (linear), the drop shadow as the offset rounded rectangle with a
  normal blur mask filter, the backdrop as a SaveLayer with a blur backdrop filter inside the rounded clip. Impeller
  dashes lines only, so the data grid's dashed focus rectangle is four dashed lines. **DirtyRegion:** Impeller's surface
  is cleared on every draw (there is no load-preserving surface in the SDK), so the frame of the set-up is kept in a GL
  texture and drawn first, then the dirty controls clipped to the 200x200 rectangle: a full-frame GPU copy every
  frame, which is what a GL compositor without buffer age does.
- Not in the runner: Throughput (the SDK's OpenGL ES context is bound to the thread that created it), the image suites
  (Impeller has no codecs), ComplexVector and the memory suite (GPU memory is invisible to the process counters).

**Correctness check.** `check --save <dir>` saves every case's frame. Against SkiaSharp, in the first round, the UI
frames differed in 0.65-0.9% of the pixels by more than 32 (antialiasing and glyph rasterization; the frames are
otherwise the same), shapes, polygons and the map by antialiasing only (0-2%, Béziers 6% from a different curve
flattening of the 3 px strokes), text by glyph rasterization (Impeller draws unhinted glyphs from its atlas).

**Runs.** `tools/run-impeller.sh` (Linux; GPU if there is one, `LIBGL_ALWAYS_SOFTWARE=1` for llvmpipe, `SUITES` to
narrow) downloads the SDK, prepares the inputs, builds `impeller`, `sdmdll` and `comparators`, runs Impeller, SDM and
SkiaSharp on the same suites, writes `out/impeller/report.md` (baseline SDM new; columns SDM new, SkiaSharp, Impeller,
Impeller Readback) and saves every engine's frames under `out/impeller/check/`.

## WPF

The `wpf` flavour (`Wpf/`, `-p:BenchTarget=wpf`, `net8.0-windows` with `UseWPF`; `EnableWindowsTargeting` lets it
compile on Linux) compares SDM, which WPF-NT draws with, with real WPF. WPF does not draw through Direct2D: its
renderer (milcore, `wpfgfx_cor3.dll`) rasterizes on **Direct3D 9** when it presents to a window on a GPU, and with its
own **software rasterizer** otherwise, in particular always into a `RenderTargetBitmap`. So WPF has two paths here:

| Path | Where | What one frame is | Comparable with |
|---|---|---|---|
| Software, `WPF (software)` column | BenchmarkDotNet: UiFrame (every case) and the Throughput UI workloads | rebuild the frame's `DrawingVisual` content from the display list (`RenderOpen` and the `DrawingContext` calls, as an element's `OnRender` does), `RenderTargetBitmap.Render` (96 dpi, Pbgra32, the frame size) and `CopyPixels` into a reused buffer | SDM, GDI+ and `Direct2D Readback`: a bitmap in memory |
| Hardware and software on screen | `wpf-window`, a separate command (not BenchmarkDotNet); only the GPU script runs it | a real WPF window, re-rendered every frame (see below) | SDM drawn into a Bitmap and presented in the same kind of window |

**The painter** (`WpfUiPainter`) maps every display-list item to its WPF equivalent: fills and strokes with
`DrawRectangle` / `DrawRoundedRectangle` (the render data of a `RectangleGeometry` with radii; the scene has no free
paths, so no `StreamGeometry` is needed) and the radial badge with `DrawEllipse`; `SolidColorBrush`,
`LinearGradientBrush` and `RadialGradientBrush` in absolute coordinates; pens, the dashed focus rectangle with a
2-on 2-off `DashStyle` (in stroke widths, like the other engines) and flat dash caps; text with `FormattedText`
(Arial or `BENCH_FONT_FILE`, loaded from its folder, at the same pixel sizes, `pixelsPerDip` 1) in
**`TextFormattingMode.Ideal`**: unhinted glyph outlines at fractional positions, as Direct2D's natural measuring mode
and the `AntiAlias` text of SDM and GDI+ draw (`Display` would snap glyphs to the pixel grid like GDI's ClearType text),
with **grayscale** antialiasing (`TextRenderingMode.Grayscale` on the visuals) and the 1/6 em System.Drawing inset;
icons as `CroppedBitmap`s of a frozen `BitmapSource` atlas drawn with `BitmapScalingMode.HighQuality`; clips with
`PushClip` (a `RectangleGeometry`, with radii for the rounded clip), transforms with `PushTransform`, groups with
a `PushClip` of the group's bounds (so that the layer is no larger than the group, like Direct2D's layer content
bounds and SDM's offscreen bitmap) and `PushOpacity` and, for the masked layers, `PushOpacityMask` with a horizontal `LinearGradientBrush`. Brushes, pens,
geometries, transforms and bitmaps are frozen and cached (recreated when an item moves, as the DataGrid rows do), as
WPF applications should. **Effects** need a visual with an `Effect`: the drop shadow is a child `DrawingVisual` with
a `DropShadowEffect` that holds the panel's own fill (a WPF `Border` with an effect draws its background through the
effect; blur radius 3 sigma, depth and direction from the offset), and the backdrop is a child `DrawingVisual` with a
`BlurEffect` (radius 3 sigma) that redraws the content painted so far through `VisualBrush`es of the frame's drawing
visuals (the usual WPF acrylic emulation), inside a `ContainerVisual` clipped to the rounded panel. The frame is a
`ContainerVisual` of these children. WPF effects are pixel shaders: on a GPU when on screen, emulated by the software
renderer in a `RenderTargetBitmap`. `DirtyRegion` renders only the dirty controls, clipped, over the last frame
(`RenderTargetBitmap.Render` composites over what the bitmap holds).

**Threading.** WPF objects belong to the thread (and Dispatcher) that created them, and that thread must be a
single-threaded apartment. The UiFrame benchmark method is marked `[STAThread]`: BenchmarkDotNet's in-process
toolchain then runs the whole case (GlobalSetup, iterations, GlobalCleanup) on its own STA thread, so nothing is
marshalled between threads and the measured time has no dispatch overhead. `RenderTargetBitmap.Render` is synchronous
and needs no running Dispatcher loop. `check` runs on the main thread, which is `[STAThread]` in this flavour. In
Throughput every worker is a dedicated STA thread (`WorkerPool(n, sta: true)`) that creates its own scene, painter and
`RenderTargetBitmap` on that thread (its own Dispatcher); nothing WPF is shared between workers, and each worker's
frame is rasterized by WPF's software renderer on that worker's thread.

**On screen: `wpf-window`.** WPF uses the GPU only when it presents to a window, and then rasterizes on its own render
thread, paced by the display, so BenchmarkDotNet cannot measure it. `DrawingBenchmarks wpf-window --out <dir>
[--cases WindowFrame-1080p,DataGrid,AnimationTick,OpacityLayers,Effects] [--modes hardware,software,sdm]
[--frames 300] [--warmup 60] [--capture <dir>]` runs every mode in its own child process (the render mode is
process-wide):

| Mode | Engine row | What draws and presents |
|---|---|---|
| `hardware` | WPF hardware (on-screen) | WPF's default: milcore on Direct3D 9 when `RenderCapability.Tier >> 16` is 2 (recorded) |
| `software` | WPF software (on-screen) | `RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly`: WPF's software rasterizer on the render thread |
| `sdm` | SDM -> WriteableBitmap (on-screen) | SDM draws the frame into a Bitmap (the System.Drawing UI painter), `LockBits` and `WriteableBitmap.WritePixels` copy it into a `WriteableBitmap` that a `DrawingVisual` shows 1:1, presented by WPF's default (hardware) composition: how WPF-NT on SDM presents |

Per case a borderless window at (0, 0) shows the frame at one frame pixel per device pixel (any DPI scale is undone),
1920x1080 or as much as the screen allows (the actual size is recorded, with the DPI scale). `CompositionTarget.Rendering`
drives the loop, and every frame rebuilds the content (WPF: the display list replayed into the DrawingVisuals; DataGrid
scrolls by 13 px and AnimationTick advances, as in UiFrame). After 60 warm-up frames, 300 frames are measured:

- **fps and frame interval** (mean, p99, worst): `RenderingEventArgs.RenderingTime` deltas, i.e. what reached the
  screen. WPF is **vsync-locked**: on a 60 Hz display the interval cannot go below 16.7 ms however fast the frame is
  built, so fps only shows whether an engine keeps up with the refresh rate.
- **Build** (mean, p99, worst): the Stopwatch around the content rebuild in the Rendering handler. WPF: the
  `DrawingContext` replay (no rasterization: that happens later on the render thread). SDM: the whole rasterization of
  the frame plus the `WritePixels` copy.
- **Build + submit**: from the start of the handler until a Dispatcher operation queued at `Loaded` priority runs,
  i.e. after WPF's render pass on the UI thread has walked the visual tree and committed the changes to the render
  thread (for SDM, the dirty bitmap). **This is the comparable CPU cost per frame on the UI thread.** WPF's render
  thread (rasterization on Direct3D 9 or in software, and Present) cannot be timed without ETW and is not included;
  for WPF it shows only in the frame interval when it cannot keep up with the refresh rate. SDM's rasterization is
  entirely in Build.

The table goes to `wpf-window.md` in the report's style (the GPU script appends it to `report.md`); with `--capture`
one frame per mode and case is saved (WPF through a `RenderTargetBitmap` of the window's visual, SDM its bitmap) for a
visual check. **Requirements:** an interactive desktop session at the console. The command refuses to run in session
0 (a service) or without a desktop, and warns in a Remote Desktop session (WPF then renders without the local GPU)
and when the rendering tier is below 2. Do not use the machine while the windows run. GitHub's runners have no GPU,
so the published WPF results cover the software path only.

**Runs.** No workflow in this repository runs WPF. On a Windows machine with a GPU, `tools/run-windows-gpu.ps1` runs the WPF software path with the rest (`-Wpf yes|no`, default yes) and the
on-screen measurement (`-WpfWindow yes|no`, default yes) into `out/direct2d-gpu/wpf-window.md`.

**Caveats.** The software path is WPF's fallback renderer, the one used for `RenderTargetBitmap`, printing and
machines without a usable GPU; it is not how WPF normally draws a window on a GPU, which only `wpf-window` measures.
Text is laid out by WPF's own text stack (fonts, hinting off in Ideal mode), so glyphs differ from the other engines
by antialiasing and up to a pixel of placement; the blurs are WPF's shader blurs (3-sigma radius), not the same
algorithm as the other engines'.

## The SDM under test (`lib/sdm/`)

The workflow runs the System.Drawing benchmarks against a prebuilt `System.Drawing.Managed.dll`, stored in `lib/sdm/` with `BUILD.txt` (source branch, commit and SHA-256),
so that SDM, GDI+ and the comparators are measured on the same machine. Build it with
`dotnet build System.Drawing.Managed.csproj -c Release -f net8.0` in a System.Drawing.Managed checkout and copy the
DLL and the culture folders (`*/System.Drawing.Managed.resources.dll`). Run target: `-p:BenchTarget=sdmdll`.

## Android

BenchmarkDotNet does not run on Android, so `android/` holds a small harness app that runs the same case code:

```
android/
  Cases.Sdm/        SystemDrawing/*.cs (linked) against lib/sdm/System.Drawing.Managed.dll, like the sdmdll flavour
  Cases.Skia/       Comparators/*.cs (linked); only the SkiaSharp methods run (no Magick.NET, libvips or MagicScaler
                    native libraries on Android: BENCH_ANDROID skips their set-up)
  Shared/           CaseRunner.cs: the timer (below), ISaveOutput
  App/              net10.0-android app (com.sdmbench.android): copies the bundled inputs out of the APK, runs one
                    library and suite per start, reports to logcat (tag BENCH)
  LocalHost/        the same runner as a desktop console, to try the case libraries on a workstation
  run-device.sh     installs an APK on the adb device and runs every suite, SDM then SkiaSharp, one process each
  compare.py        configs.md: the build configurations side by side
```

The timer does what the desktop job does, without BenchmarkDotNet: per case a new instance, `[Params]`,
`[GlobalSetup]`, a warm-up (at least 10 operations and 1 s, or 3 operations and 5 s for slow cases), 5 measured
iterations of at least 150 ms (the operation repeated within one), mean and standard error of the iteration means,
`[GlobalCleanup]`; allocated bytes are the managed allocations of the measured iterations (all threads for
Throughput). Each case gives one `ROW {json}` logcat line in the `results-*.json` shape, so the desktop runner's
`report` command renders `report.md`. Both libraries draw text with DejaVu Sans from the inputs (registered with
`FontRegistry.AddFontFile` for SDM, `SKTypeface.FromFile` for SkiaSharp, through `BENCH_FONT_FILE`).

SkiaSharp 4.154.0 targets `net10.0-android` and `net9.0-android` only, so the app is `net10.0-android` (.NET 10
SDK, Mono runtime); the case libraries are `net10.0` and the SDM DLL stays `net8.0`. `-p:BenchConfig=` picks the
code generation: `default` (Release defaults: AOT with the SDK's startup profile only, everything else JIT-compiled
by Mono at run time), `fullaot` (`AndroidEnableProfiledAot=false`: every method precompiled, no LLVM), `llvm`
(`fullaot` through LLVM, `EnableLLVM=true`) or `jit` (`RunAOTCompilation=false`). Two more build `net11.0-android`, where
CoreCLR replaced Mono: `coreclr` (the Release defaults: ReadyToRun code and the JIT) and `nativeaot` (`PublishAot=true`,
built with `-p:_IsPublishing=true`; needs the Android NDK). They need the .NET 11 SDK: change `android/global.json`.

`.github/workflows/mobile.yml` (started by hand) runs the `default` (twice) and `llvm` configurations on the Android
emulator (x86_64) of a GitHub runner, not on a phone, and publishes them to `results/reports/android/`. The `fullaot`
and `jit` reports there are from an earlier round. Its platform `net11-android` runs `default`, `llvm`, `coreclr` and
`nativeaot` on one emulator, into `results/reports/android-net11/`.

On a phone: `dotnet build android/App -c Release -p:RuntimeIdentifier=android-arm64` (after copying the inputs,
DejaVuSans.ttf and 4-stress.svg into `android/App/Assets/inputs/`), then
`android/run-device.sh <apk> <out-dir> [suite ...]` with the phone on adb.

## iOS

`ios/` runs the Android harness's case code in a small UIKit app (BenchmarkDotNet does not run on iOS either):

```
ios/
  App/              net10.0-ios app (com.sdmbench.ios): references android/Cases.Sdm, android/Cases.Skia and
                    android/Shared/CaseRunner.cs; runs one library and suite per launch (launch arguments), writes
                    Documents/<lib>-<suite>.log and exits
  run-device.sh     installs the app on a simulator (xcrun simctl) or an iPhone (xcrun devicectl) and runs every
                    suite, SDM then SkiaSharp, one process each, reading the logs out of the app's data container
```

The cases, the timer and the result rows are the Android ones (see "Android" above), so the desktop runner's
`report` command renders `report.md` and `android/compare.py --platform iOS` writes `configs.md`. The case libraries
also compile the UiFrame suite (`SystemDrawing/UiFrame.cs`, `Comparators/UiFrame.cs`, `Infrastructure/UiScene.cs`):
`ios/run-device.sh` runs it, `android/run-device.sh` does not list it. `BENCH_ANDROID` stays defined for both phones (Throughput on
1, 2 and 4 workers, without the UI workloads; no Magick.NET, libvips or MagicScaler native set-up). The inputs are
bundled from `inputs/` (prepare.py's output plus `inputs/fonts/DejaVuSans.ttf`) and `lib/4-stress.svg`, and read in
place from the app bundle.

`-p:BenchConfig=` picks the code generation: `default` (the SDK's Release defaults), `interpreter`
(`UseInterpreter=true`), `aot` (Mono AOT without LLVM, as on a device; `_RunAotCompiler=true` forces it on the
simulator), `llvm` (`aot` with `MtouchUseLlvm=true`) or `nativeaot` (`PublishAot=true`, built with
`-p:_IsPublishing=true`). `coreclr` builds `net11.0-ios`, where CoreCLR replaced Mono; `-p:BenchFramework=net11.0` builds
`nativeaot` on .NET 11 too (both need the .NET 11 SDK, see `ios/global.json`, and Xcode 27). Each run reports its build settings and the runtime's view (Mono or NativeAOT, JIT or
interpreter or precompiled only) in `meta.txt`.

`.github/workflows/mobile.yml` (started by hand) runs the `default` (twice) and `nativeaot` configurations on the iOS
Simulator of a GitHub Mac runner and publishes them to `results/reports/ios/` (`configs.md` compares them). The other
configurations there, and `results/images/sdm-bench-ios.png`, are from an earlier round (iOS 26.5 Simulator,
iPhone 17 Pro, Apple M2 Pro). Its platform `net11-ios` compares .NET 10 (`default`, `nativeaot`) with .NET 11 (`coreclr`,
`nativeaot`) on two Macs, into `results/reports/ios-net11/`. What each configuration really
ran on the Apple Silicon simulator:

| Config | Code generation | Notes |
|---|---|---|
| `default` | Mono AOT + LLVM | the SDK forces AOT on iossimulator-arm64; 0 methods JIT-compiled |
| `jit` | Mono AOT + LLVM | `_RunAotCompiler=false` is overridden by the SDK: same as `default` |
| `llvm` | Mono AOT + LLVM | same as `default` |
| `aot` | Mono AOT without LLVM | about 2× slower than with LLVM |
| `nativeaot` | NativeAOT | the fastest for SDM, often 1.5–2× faster than Mono AOT |
| `interpreter` | Mono interpreter | 15–700× slower; only for reference |


### On an iPhone

Prerequisites: a Mac with Xcode (the version the .NET iOS workload asks for) and the .NET 10 SDK with
`dotnet workload install ios`; an Apple developer account signed in to Xcode (a free account works for your own
phone, with 7-day profiles); the iPhone in developer mode (Settings, Privacy & Security, Developer Mode), connected
and trusted; and a development certificate and provisioning profile for the bundle id `com.sdmbench.ios` (the
simplest: create an empty iOS app with that bundle id in Xcode, select your team, run it once on the phone, and Xcode
makes both). Then:

```
python3 bench/prepare.py bench/inputs
mkdir -p bench/inputs/fonts && cp DejaVuSans.ttf bench/inputs/fonts/     # DejaVu Sans 2.37, as on Linux
cd bench/ios
dotnet build App -c Release -p:RuntimeIdentifier=ios-arm64 \
  -p:CodesignKey="Apple Development: Your Name (TEAMID)" -p:CodesignProvision="iOS Team Provisioning Profile: com.sdmbench.ios"
xcrun devicectl list devices                                             # the phone's identifier
IOS_DEVICE=<identifier> ./run-device.sh App/bin/Release/net10.0-ios/ios-arm64/DrawingBenchmarks.iOS.app out/iphone
```

A device build is Mono full AOT (the SDK's default for `ios-arm64`; `-p:BenchConfig=llvm` adds LLVM, and
`-p:BenchConfig=nativeaot -p:_IsPublishing=true` builds NativeAOT). `run-device.sh` installs the app, launches it once
per suite and library with `xcrun devicectl device process launch`, polls `Documents/<lib>-<suite>.log` with
`xcrun devicectl device copy from --domain-type appDataContainer` until it prints `DONE`, and writes
`out/iphone/parts/*.json` and `out/iphone/logs/`. Then render the report:
`dotnet bench/bin/sdmdll/Release/net8.0/DrawingBenchmarks.dll report --out out/iphone --baseline SkiaSharp out/iphone/parts/*.json`.
Instead of the script, `dotnet build App -t:Run -c Release -p:RuntimeIdentifier=ios-arm64 -p:_DeviceName=<identifier>`
(plus the signing properties) installs and starts the app, but without launch arguments it only shows its window;
start a run with `xcrun devicectl device process launch --device <identifier> com.sdmbench.ios -run sdm-FillPolygon -lib sdm -suites FillPolygon`.
The logs are also in the Files app (On My iPhone, SDM bench) and in Finder's file sharing for the phone.
Keep the phone on power and cool, with the screen on (the app disables the idle timer), and run each configuration
twice: a phone throttles under sustained load, unlike the simulator.

## Memory suite (process level)

BenchmarkDotNet's "Allocated" column counts managed allocations only: GDI+, SkiaSharp, NetVips, Magick.NET and
MagicScaler allocate natively, and SDM rents its large buffers from the runtime's shared array pool, so it under-counts everyone. The
memory suite measures the whole process instead.

```
dotnet <runner>/DrawingBenchmarks.dll memory --out out/memory [--label "SDM new"] [--libraries a,b] [--workloads a,b]
       [--workers 1,4,16] [--iterations n] [--idle 15,60] [--overlap 4] [--server-gc true] [--meta meta.txt]
dotnet <runner>/DrawingBenchmarks.dll memory-report --out out [--meta meta.txt] out/memory/*/memory-*.json
dotnet <runner>/DrawingBenchmarks.dll memory-list        # the cases of this runner
```

- **One process per (library, workload, worker count).** The `memory` command re-launches the runner
  (`memory-child`) for every case, so libraries never share a process, pool or native heap. One child works at a time;
  up to `--overlap` (4) finished children idle meanwhile (they only sleep and read their own counters).
- **Workloads** (one operation = one server request that creates, uses and disposes its own images; each worker is a
  dedicated thread with its own fonts, paths and output stream; only immutable inputs are shared):
  `LoadResizeSave` (one photo of the `lrs/` set per operation, in turn, to 150 px, JPEG q75; each library as in the
  time suite, so NetVips and MagicScaler decode reduced), `JpegDecode` (`large.jpg`, 5616x3744, full decode),
  `DrawText` (26 lines on a new 800x600 canvas), `MapRender` (the road map on a new 2000x1500 canvas), `SvgRender`
  (`4-stress.svg`: SDM, Magick.NET, NetVips). Implementations: `SystemDrawing/MemoryCases.cs` (SDM, GDI+) and
  `Comparators/MemoryCases.cs` (SkiaSharp, Magick, NetVips, MagicScaler).
- **Per case**, after the set-up, one warm-up operation and a full GC (the "start" snapshot), N workers run
  `--iterations` operations each (default per workload: 16, 6, 40, 8, 3). A background thread samples every 10 ms the
  working set, the private bytes and the managed heap and keeps the peaks; the OS high-water marks are read too
  (Windows `PeakWorkingSet64` and `PeakPagedMemorySize64`; Linux `VmHWM`). Then: working set, private bytes and managed
  heap right after the work, after `--idle` seconds without forcing a GC (default 15 and 60 s: the server case, a
  pool that trims late or never shows here), and after a forced full compacting GC (for reference). Also GC counts,
  managed allocations per operation, ms per operation and ops/s.
- **Private bytes**: Windows `PrivateMemorySize64` (commit charge); Linux has no per-process commit charge, so the
  resident anonymous memory (`RssAnon` in /proc/self/status) stands in for it. Working set: Windows working set,
  Linux `VmRSS`.
- **Output**: `memory-<label>.json` per runner (one object per case), `memory-report.md` and `memory-report.json`
  (merged); the report explains every column and its caveats.
- **Defaults are the libraries' defaults**: SDM with the runtime's shared array pool, the
  native libraries with their allocators. The
  single-threaded settings of the time suites apply (the workers are the only parallelism). GC: the runner's
  workstation non-concurrent GC, or server GC with `--server-gc true`.
- **Time**: about 20 minutes on 4 cores for every runner with 1, 4 and 16 workers. Run it on a quiet machine: the
  ms/op columns are only there to relate memory to throughput.

`bench.yml` runs it on Windows only; by hand (after building the runners as above):

```
for r in sdmdll comparators; do dotnet bench/bin/$r/Release/net8.0/DrawingBenchmarks.dll memory --out out/memory/$r; done
dotnet bench/bin/comparators/Release/net8.0/DrawingBenchmarks.dll memory-report --out out out/memory/*/memory-*.json
```

The Windows job runs it after the time suites, unless it was started with a suite list.
