# Process memory comparison

```
commit:   fcc6d96eb6cda5783961776bf88c426993821693
run:      GitHub Actions run 44000573442 (made before the repository moved to iceteagroup)
machine:  AMD EPYC 7763 64-Core Processor                , 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
display:  Microsoft Hyper-V Video (driver 10.0.26100.1150)
direct2d: WARP (BENCH_D2D_DEVICE=warp): Microsoft Basic Render Driver, vendor 0x1414 device 0x008c, driver 10.0.26100.33648, feature level Level_11_1
gdiplus:  10.0.26100.33648 (WinBuild.160101.0800)
d2d1:     10.0.26100.1 (WinBuild.160101.0800)
dotnet:   10.0.403
```

Microsoft Windows 10.0.26100, .NET 8.0.34, 2 logical cores, GC workstation, non-concurrent, 8187 MB available to the GC. One process per library, workload and worker count; MB = 2^20 bytes.

How to read it:

- **Process isolation.** The runner launches itself once per (library, workload, workers): libraries never share a
  process, a pool, a cache or a native heap. Each worker is a dedicated thread with its own objects (canvas, fonts,
  paths); only the immutable inputs (file bytes, geometry) are shared. One operation is one server request: it
  creates, uses and disposes its own images.
- **Start WS**: working set after the set-up, one warm-up operation and a full GC (runtime, library code and
  native modules, inputs, per-worker fonts and paths).
- **Peak WS / Peak private**: the highest values sampled every 10 ms by a background thread while the workers run.
  Working set = resident memory (Windows working set, Linux VmRSS). Private = Windows private bytes (commit charge,
  `PrivateMemorySize64`); on Linux the resident anonymous memory (`RssAnon` of /proc/self/status), which is what
  the process itself allocated and keeps in RAM (Linux has no per-process commit charge). Short spikes between two
  samples can be missed.
- **OS peak WS / OS peak private**: the operating system's own high-water marks for the whole process life (set-up
  included): Windows `PeakWorkingSet64` and `PeakPagedMemorySize64` (peak commit), Linux `VmHWM` (no peak private).
- **Peak managed**: highest `GC.GetTotalMemory(false)` sampled (managed objects including garbage not yet collected).
  **Managed alloc/op**: `GC.GetTotalAllocatedBytes` per operation. These two are all that BenchmarkDotNet's
  "Allocated" column sees; native libraries (GDI+, SkiaSharp, NetVips, Magick.NET, MagicScaler) and pooled
  memory (SDM's large-array pool) allocate mostly outside them, hence the process columns.
- **GC 0/1/2**: collections during the work phase.
- **Retention**: working set / private bytes / managed heap (`GC.GetTotalMemory(false)`) right after the last
  operation, then after idling (the server case: nothing forces a collection; a library's own timers may trim its
  pools, the GC only runs if something allocates), then after a forced full compacting GC (for reference: a pool
  that keeps its buffers keeps them across a GC too).
- **ms/op**: wall time of the work phase × workers / operations (the mean time one operation takes on one worker);
  **ops/s**: operations / wall time. Times are measured while the sampler runs and are less precise than the
  BenchmarkDotNet suites; use them to relate memory to throughput, not as the speed comparison.

Caveats: every library runs with its default memory settings (SDM's large-array pool with its default budget and
10 s idle release; GDI+, Skia, libvips and ImageMagick use the native heap and the C runtime keeps freed memory to
varying degrees). Single-threaded settings of the time suites apply (NetVips concurrency 1 and no operation cache,
Magick.NET one thread), so the workers are the only parallelism. The GC mode is the runner's (workstation, non-concurrent) unless `--server-gc true`.
Working sets of different machines and operating systems are not comparable; compare libraries within one table.

## LoadResizeSave

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 16 | 89.1 | 11.2 | 41 | **109** | **83** | 109 | 83 | 73 | 4.36 | 2/2/2 |
| GDI+ | 1 | 16 | 305.0 | 3.3 | 34 | **157** | **132** | 157 | 132 | 1 | 0.06 | 0/0/0 |
| WIC | 1 | 16 | 197.7 | 5.1 | 40 | **92** | **64** | 92 | 64 | 1 | 0.04 | 0/0/0 |
| SDM new | 4 | 64 | 256.5 | 15.6 | 41 | **278** | **253** | 278 | 253 | 235 | 3.79 | 4/3/3 |
| GDI+ | 4 | 64 | 1038.5 | 3.9 | 33 | **388** | **401** | 389 | 401 | 4 | 0.05 | 0/0/0 |
| WIC | 4 | 64 | 591.8 | 6.8 | 40 | **227** | **212** | 238 | 212 | 3 | 0.03 | 0/0/0 |
| SDM new | 16 | 256 | 970.4 | 16.5 | 41 | **851** | **837** | 851 | 837 | 819 | 3.47 | 9/5/4 |
| GDI+ | 16 | 256 | 4067.6 | 3.9 | 33 | **820** | **898** | 821 | 898 | 16 | 0.06 | 0/0/0 |
| WIC | 16 | 256 | 2357.6 | 6.8 | 40 | **687** | **685** | 687 | 685 | 11 | 0.04 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 109 / 83 / 73 | 38 / 11 / 1 | 38 / 11 / 1 | 34 / 8 / 0 |
| GDI+ | 1 | 34 / 10 / 1 | 34 / 10 / 1 | 34 / 10 / 1 | 34 / 10 / 0 |
| WIC | 1 | 41 / 13 / 1 | 41 / 13 / 1 | 40 / 12 / 1 | 40 / 12 / 0 |
| SDM new | 4 | 278 / 253 / 231 | 38 / 11 / 1 | 38 / 11 / 1 | 35 / 8 / 1 |
| GDI+ | 4 | 38 / 14 / 4 | 38 / 14 / 4 | 38 / 14 / 4 | 38 / 14 / 0 |
| WIC | 4 | 43 / 15 / 3 | 43 / 15 / 3 | 42 / 15 / 3 | 43 / 15 / 0 |
| SDM new | 16 | 850 / 836 / 819 | 40 / 14 / 1 | 40 / 13 / 1 | 36 / 9 / 1 |
| GDI+ | 16 | 49 / 26 / 16 | 42 / 26 / 16 | 34 / 26 / 16 | 42 / 27 / 0 |
| WIC | 16 | 52 / 29 / 11 | 52 / 29 / 11 | 52 / 29 / 11 | 52 / 24 / 1 |

- SDM new: new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn
- GDI+: new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn
- WIC: WIC decoder, IWICBitmapScaler HighQualityCubic to fit 150x150, WIC JPEG encoder q75; the eight LRS photos in turn

## JpegDecode

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 6 | 115.5 | 8.7 | 102 | **106** | **82** | 106 | 83 | 73 | 0.15 | 0/0/0 |
| GDI+ | 1 | 6 | 113.3 | 8.8 | 36 | **96** | **74** | 96 | 74 | 4 | 0.02 | 0/0/0 |
| WIC | 1 | 6 | 114.2 | 8.8 | 43 | **101** | **77** | 103 | 77 | 4 | 0.03 | 0/0/0 |
| SDM new | 4 | 24 | 329.9 | 12.1 | 102 | **314** | **291** | 314 | 291 | 281 | 8.69 | 0/0/0 |
| GDI+ | 4 | 24 | 345.1 | 11.6 | 36 | **272** | **255** | 273 | 255 | 5 | 0.02 | 0/0/0 |
| WIC | 4 | 24 | 339.2 | 11.8 | 43 | **274** | **258** | 278 | 258 | 5 | 0.02 | 0/0/0 |
| SDM new | 16 | 96 | 1259.8 | 12.7 | 102 | **1401** | **1384** | 1401 | 1384 | 1368 | 13.49 | 1/1/1 |
| GDI+ | 16 | 96 | 1380.7 | 11.6 | 36 | **947** | **983** | 953 | 983 | 6 | 0.02 | 0/0/0 |
| WIC | 16 | 96 | 1325.5 | 12.1 | 43 | **948** | **986** | 956 | 986 | 7 | 0.02 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 106 / 82 / 73 | 35 / 11 / 4 | 35 / 10 / 4 | 35 / 10 / 4 |
| GDI+ | 1 | 36 / 14 / 4 | 36 / 13 / 4 | 36 / 13 / 4 | 36 / 13 / 4 |
| WIC | 1 | 43 / 16 / 4 | 43 / 16 / 4 | 43 / 16 / 4 | 43 / 16 / 4 |
| SDM new | 4 | 314 / 291 / 281 | 36 / 11 / 4 | 36 / 11 / 4 | 35 / 11 / 4 |
| GDI+ | 4 | 37 / 14 / 5 | 37 / 14 / 5 | 37 / 14 / 5 | 37 / 14 / 4 |
| WIC | 4 | 43 / 16 / 5 | 43 / 16 / 5 | 43 / 16 / 5 | 43 / 16 / 4 |
| SDM new | 16 | 1401 / 1383 / 1368 | 37 / 13 / 4 | 37 / 13 / 4 | 37 / 13 / 4 |
| GDI+ | 16 | 39 / 16 / 6 | 39 / 16 / 6 | 39 / 17 / 6 | 39 / 17 / 4 |
| WIC | 16 | 46 / 20 / 7 | 46 / 19 / 7 | 46 / 19 / 7 | 46 / 19 / 4 |

- SDM new: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- GDI+: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- WIC: WIC decoder on a memory stream of large.jpg, CopyPixels of the whole frame (full decode)

## DrawText

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 40 | 1.4 | 713.4 | 47 | **47** | **20** | 48 | 21 | 6 | 0.02 | 0/0/0 |
| GDI+ | 1 | 40 | 2.4 | 411.1 | 34 | **36** | **13** | 36 | 13 | 0 | 0.00 | 0/0/0 |
| Direct2D | 1 | 40 | 2.8 | 362.1 | 48 | **57** | **31** | 58 | 32 | 4 | 1.83 | 19/19/19 |
| SDM new | 4 | 160 | 5.1 | 780.7 | 47 | **53** | **26** | 53 | 26 | 13 | 0.05 | 0/0/0 |
| GDI+ | 4 | 160 | 11.8 | 337.9 | 34 | **42** | **18** | 42 | 18 | 1 | 0.00 | 0/0/0 |
| Direct2D | 4 | 160 | 10.2 | 392.3 | 49 | **120** | **100** | 122 | 100 | 26 | 1.83 | 52/52/52 |
| SDM new | 16 | 640 | 18.0 | 890.0 | 47 | **80** | **53** | 80 | 53 | 41 | 0.06 | 1/1/1 |
| GDI+ | 16 | 640 | 46.4 | 344.9 | 34 | **65** | **41** | 65 | 41 | 1 | 0.00 | 0/0/0 |
| Direct2D | 16 | 640 | 40.6 | 394.4 | 58 | **378** | **372** | 381 | 372 | 122 | 1.83 | 40/40/40 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 47 / 20 / 6 | 46 / 19 / 6 | 46 / 18 / 6 | 46 / 18 / 3 |
| GDI+ | 1 | 34 / 11 / 0 | 34 / 11 / 0 | 34 / 11 / 0 | 34 / 11 / 0 |
| Direct2D | 1 | 57 / 31 / 4 | 54 / 27 / 4 | 54 / 27 / 4 | 51 / 23 / 0 |
| SDM new | 4 | 52 / 26 / 13 | 51 / 24 / 13 | 51 / 24 / 13 | 46 / 18 / 3 |
| GDI+ | 4 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| Direct2D | 4 | 99 / 76 / 2 | 77 / 54 / 2 | 77 / 54 / 2 | 76 / 52 / 0 |
| SDM new | 16 | 80 / 53 / 41 | 79 / 51 / 41 | 79 / 52 / 41 | 51 / 24 / 3 |
| GDI+ | 16 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| Direct2D | 16 | 297 / 284 / 28 | 232 / 219 / 28 | 232 / 219 / 28 | 208 / 196 / 1 |

- SDM new: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- GDI+: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- Direct2D: new 800x600 D3D11 texture target + staging texture, 26 lines of DirectWrite DrawText, read back into a new CPU buffer; one D3D11 device per worker (WARP)

## MapRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 8 | 57.2 | 17.5 | 94 | **106** | **84** | 106 | 84 | 71 | 2.15 | 0/0/0 |
| GDI+ | 1 | 8 | 42.7 | 23.4 | 55 | **66** | **46** | 66 | 46 | 17 | 0.01 | 0/0/0 |
| Direct2D | 1 | 8 | 44.0 | 22.7 | 93 | **207** | **181** | 207 | 181 | 74 | 11.46 | 2/2/2 |
| SDM new | 4 | 32 | 160.8 | 24.9 | 101 | **200** | **180** | 200 | 180 | 160 | 3.90 | 1/0/0 |
| GDI+ | 4 | 32 | 277.8 | 14.4 | 63 | **110** | **90** | 110 | 90 | 18 | 0.01 | 0/0/0 |
| Direct2D | 4 | 32 | 189.2 | 21.1 | 106 | **541** | **519** | 541 | 519 | 143 | 11.46 | 7/7/7 |
| SDM new | 16 | 128 | 544.6 | 29.4 | 137 | **435** | **415** | 436 | 416 | 393 | 3.88 | 5/4/1 |
| GDI+ | 16 | 128 | 1131.6 | 14.1 | 89 | **274** | **255** | 274 | 255 | 23 | 0.02 | 0/0/0 |
| Direct2D | 16 | 128 | 763.1 | 21.0 | 155 | **1763** | **1778** | 1763 | 1778 | 488 | 11.46 | 9/9/9 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 106 / 84 / 71 | 50 / 27 / 19 | 50 / 27 / 19 | 35 / 9 / 3 |
| GDI+ | 1 | 54 / 34 / 17 | 54 / 34 / 17 | 54 / 34 / 17 | 40 / 17 / 2 |
| Direct2D | 1 | 207 / 181 / 39 | 173 / 147 / 39 | 173 / 147 / 39 | 143 / 114 / 2 |
| SDM new | 4 | 200 / 179 / 138 | 55 / 31 / 24 | 55 / 31 / 24 | 40 / 15 / 8 |
| GDI+ | 4 | 64 / 44 / 18 | 64 / 44 / 18 | 64 / 44 / 18 | 49 / 27 / 2 |
| Direct2D | 4 | 530 / 504 / 40 | 392 / 366 / 40 | 392 / 366 / 40 | 378 / 349 / 2 |
| SDM new | 16 | 398 / 378 / 326 | 74 / 50 / 42 | 71 / 50 / 42 | 57 / 34 / 26 |
| GDI+ | 16 | 89 / 70 / 23 | 89 / 70 / 23 | 89 / 70 / 23 | 75 / 53 / 5 |
| Direct2D | 16 | 1648 / 1628 / 178 | 1396 / 1376 / 178 | 1396 / 1376 / 178 | 1369 / 1346 / 3 |

- SDM new: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- GDI+: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- Direct2D: new 2000x1500 D3D11 texture target + staging texture, urban areas filled, roads stroked 1-3 px round, read back into a new CPU buffer; one D3D11 device per worker (WARP)

