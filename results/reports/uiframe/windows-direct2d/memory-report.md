# Process memory comparison

```
commit:   4ce5f6a0007e90dc82167557f9215df638323dee
run:      GitHub Actions run 44013330286 (made before the repository moved to iceteagroup)
machine:  AMD EPYC 9V45 96-Core Processor                , 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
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
| SDM new | 1 | 16 | 51.8 | 19.3 | 41 | **109** | **83** | 109 | 83 | 73 | 4.35 | 2/2/2 |
| GDI+ | 1 | 16 | 182.5 | 5.5 | 33 | **157** | **131** | 157 | 131 | 1 | 0.04 | 0/0/0 |
| WIC | 1 | 16 | 132.7 | 7.5 | 41 | **93** | **66** | 93 | 66 | 1 | 0.03 | 0/0/0 |
| SDM new | 4 | 64 | 151.3 | 26.4 | 41 | **272** | **249** | 272 | 249 | 227 | 3.72 | 4/3/3 |
| GDI+ | 4 | 64 | 532.5 | 7.5 | 33 | **351** | **372** | 358 | 372 | 2 | 0.03 | 0/0/0 |
| WIC | 4 | 64 | 366.4 | 10.9 | 41 | **228** | **222** | 239 | 222 | 2 | 0.02 | 0/0/0 |
| SDM new | 16 | 256 | 584.5 | 27.4 | 41 | **983** | **967** | 983 | 967 | 946 | 4.24 | 9/6/5 |
| GDI+ | 16 | 256 | 2108.2 | 7.6 | 33 | **933** | **1120** | 938 | 1120 | 8 | 0.03 | 0/0/0 |
| WIC | 16 | 256 | 1443.3 | 11.1 | 41 | **673** | **678** | 673 | 678 | 7 | 0.03 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 109 / 83 / 73 | 38 / 12 / 1 | 38 / 12 / 1 | 34 / 7 / 0 |
| GDI+ | 1 | 34 / 10 / 1 | 34 / 10 / 1 | 33 / 10 / 1 | 33 / 10 / 0 |
| WIC | 1 | 41 / 14 / 1 | 41 / 14 / 1 | 41 / 14 / 1 | 41 / 14 / 0 |
| SDM new | 4 | 272 / 249 / 227 | 39 / 12 / 1 | 39 / 11 / 1 | 35 / 8 / 1 |
| GDI+ | 4 | 37 / 13 / 2 | 37 / 13 / 2 | 37 / 13 / 2 | 36 / 12 / 0 |
| WIC | 4 | 43 / 15 / 2 | 43 / 15 / 2 | 43 / 15 / 2 | 43 / 15 / 0 |
| SDM new | 16 | 983 / 967 / 946 | 40 / 13 / 1 | 40 / 13 / 1 | 36 / 9 / 1 |
| GDI+ | 16 | 43 / 20 / 8 | 43 / 20 / 8 | 43 / 20 / 8 | 43 / 19 / 0 |
| WIC | 16 | 50 / 22 / 7 | 50 / 23 / 8 | 50 / 23 / 8 | 50 / 23 / 1 |

- SDM new: new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn
- GDI+: new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn
- WIC: WIC decoder, IWICBitmapScaler HighQualityCubic to fit 150x150, WIC JPEG encoder q75; the eight LRS photos in turn

## JpegDecode

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 6 | 60.0 | 16.7 | 103 | **106** | **83** | 106 | 84 | 73 | 0.14 | 0/0/0 |
| GDI+ | 1 | 6 | 69.9 | 14.3 | 36 | **95** | **74** | 96 | 74 | 4 | 0.02 | 0/0/0 |
| WIC | 1 | 6 | 70.5 | 14.2 | 45 | **104** | **78** | 105 | 79 | 4 | 0.02 | 0/0/0 |
| SDM new | 4 | 24 | 179.0 | 22.3 | 103 | **314** | **291** | 314 | 291 | 281 | 8.68 | 0/0/0 |
| GDI+ | 4 | 24 | 178.5 | 22.4 | 36 | **268** | **256** | 268 | 256 | 4 | 0.01 | 0/0/0 |
| WIC | 4 | 24 | 186.1 | 21.5 | 44 | **274** | **259** | 280 | 259 | 5 | 0.02 | 0/0/0 |
| SDM new | 16 | 96 | 688.8 | 23.2 | 103 | **1146** | **1127** | 1146 | 1127 | 1111 | 10.82 | 1/1/1 |
| GDI+ | 16 | 96 | 706.9 | 22.6 | 36 | **899** | **982** | 913 | 982 | 5 | 0.01 | 0/0/0 |
| WIC | 16 | 96 | 739.4 | 21.6 | 45 | **980** | **987** | 986 | 987 | 6 | 0.02 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 106 / 83 / 73 | 35 / 10 / 4 | 35 / 11 / 4 | 35 / 11 / 4 |
| GDI+ | 1 | 36 / 14 / 4 | 36 / 14 / 4 | 36 / 14 / 4 | 36 / 14 / 4 |
| WIC | 1 | 44 / 18 / 4 | 45 / 18 / 4 | 45 / 18 / 4 | 45 / 18 / 4 |
| SDM new | 4 | 314 / 291 / 281 | 36 / 11 / 4 | 36 / 11 / 4 | 36 / 12 / 4 |
| GDI+ | 4 | 37 / 14 / 4 | 37 / 14 / 4 | 37 / 14 / 4 | 37 / 14 / 4 |
| WIC | 4 | 45 / 17 / 5 | 45 / 17 / 5 | 45 / 17 / 5 | 45 / 17 / 4 |
| SDM new | 16 | 1145 / 1127 / 1111 | 37 / 14 / 4 | 37 / 13 / 4 | 37 / 13 / 4 |
| GDI+ | 16 | 38 / 14 / 5 | 38 / 14 / 5 | 38 / 14 / 5 | 38 / 15 / 4 |
| WIC | 16 | 47 / 20 / 6 | 47 / 21 / 6 | 47 / 21 / 6 | 47 / 21 / 4 |

- SDM new: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- GDI+: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- WIC: WIC decoder on a memory stream of large.jpg, CopyPixels of the whole frame (full decode)

## DrawText

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 40 | 0.7 | 1414.1 | 48 | **48** | **21** | 48 | 22 | 6 | 0.02 | 0/0/0 |
| GDI+ | 1 | 40 | 1.6 | 642.6 | 35 | **36** | **13** | 36 | 13 | 0 | 0.00 | 0/0/0 |
| Direct2D | 1 | 40 | 1.8 | 559.4 | 49 | **60** | **33** | 61 | 34 | 4 | 1.83 | 19/19/19 |
| SDM new | 4 | 160 | 2.3 | 1767.4 | 48 | **53** | **26** | 53 | 26 | 13 | 0.05 | 0/0/0 |
| GDI+ | 4 | 160 | 7.0 | 568.5 | 35 | **42** | **19** | 42 | 19 | 1 | 0.00 | 0/0/0 |
| Direct2D | 4 | 160 | 6.8 | 590.1 | 50 | **120** | **97** | 120 | 97 | 26 | 1.83 | 48/48/48 |
| SDM new | 16 | 640 | 9.3 | 1728.9 | 48 | **81** | **53** | 81 | 53 | 42 | 0.06 | 1/1/1 |
| GDI+ | 16 | 640 | 26.5 | 603.1 | 35 | **65** | **42** | 65 | 42 | 1 | 0.00 | 0/0/0 |
| Direct2D | 16 | 640 | 26.5 | 603.6 | 58 | **305** | **296** | 306 | 296 | 59 | 1.83 | 95/95/95 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 48 / 21 / 6 | 46 / 19 / 6 | 47 / 19 / 6 | 46 / 19 / 3 |
| GDI+ | 1 | 34 / 11 / 0 | 34 / 11 / 0 | 34 / 11 / 0 | 34 / 11 / 0 |
| Direct2D | 1 | 60 / 33 / 4 | 55 / 27 / 4 | 55 / 27 / 4 | 51 / 24 / 0 |
| SDM new | 4 | 53 / 26 / 13 | 51 / 24 / 13 | 52 / 24 / 13 | 46 / 18 / 3 |
| GDI+ | 4 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| Direct2D | 4 | 98 / 75 / 4 | 84 / 60 / 4 | 84 / 60 / 4 | 81 / 57 / 0 |
| SDM new | 16 | 81 / 53 / 42 | 79 / 51 / 42 | 79 / 53 / 42 | 51 / 25 / 3 |
| GDI+ | 16 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| Direct2D | 16 | 254 / 241 / 2 | 218 / 205 / 2 | 218 / 205 / 2 | 200 / 187 / 0 |

- SDM new: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- GDI+: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- Direct2D: new 800x600 D3D11 texture target + staging texture, 26 lines of DirectWrite DrawText, read back into a new CPU buffer; one D3D11 device per worker (WARP)

## MapRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 8 | 34.7 | 28.8 | 95 | **105** | **83** | 105 | 84 | 71 | 2.14 | 0/0/0 |
| GDI+ | 1 | 8 | 25.5 | 39.2 | 55 | **66** | **46** | 66 | 46 | 17 | 0.01 | 0/0/0 |
| Direct2D | 1 | 8 | 30.5 | 32.8 | 94 | **209** | **182** | 209 | 182 | 74 | 11.45 | 2/2/2 |
| SDM new | 4 | 32 | 96.6 | 41.4 | 102 | **213** | **192** | 213 | 192 | 177 | 3.69 | 0/0/0 |
| GDI+ | 4 | 32 | 164.5 | 24.3 | 64 | **110** | **90** | 110 | 90 | 18 | 0.01 | 0/0/0 |
| Direct2D | 4 | 32 | 128.5 | 31.1 | 108 | **494** | **469** | 494 | 469 | 166 | 11.45 | 9/9/9 |
| SDM new | 16 | 128 | 298.2 | 53.7 | 138 | **424** | **403** | 425 | 404 | 384 | 3.72 | 3/3/1 |
| GDI+ | 16 | 128 | 650.7 | 24.6 | 90 | **275** | **256** | 275 | 256 | 22 | 0.01 | 0/0/0 |
| Direct2D | 16 | 128 | 510.7 | 31.3 | 156 | **1376** | **1367** | 1376 | 1367 | 282 | 11.45 | 25/25/25 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 105 / 83 / 71 | 50 / 27 / 19 | 50 / 26 / 19 | 35 / 10 / 3 |
| GDI+ | 1 | 55 / 34 / 17 | 55 / 34 / 17 | 55 / 34 / 17 | 40 / 17 / 2 |
| Direct2D | 1 | 209 / 182 / 39 | 174 / 148 / 39 | 174 / 148 / 39 | 145 / 116 / 2 |
| SDM new | 4 | 213 / 192 / 177 | 56 / 32 / 24 | 56 / 33 / 24 | 41 / 16 / 8 |
| GDI+ | 4 | 65 / 44 / 18 | 65 / 44 / 18 | 64 / 44 / 18 | 50 / 27 / 2 |
| Direct2D | 4 | 494 / 469 / 166 | 425 / 400 / 166 | 425 / 400 / 166 | 400 / 371 / 2 |
| SDM new | 16 | 402 / 382 / 345 | 75 / 51 / 42 | 73 / 51 / 42 | 59 / 35 / 26 |
| GDI+ | 16 | 90 / 71 / 22 | 90 / 71 / 22 | 90 / 71 / 22 | 76 / 54 / 5 |
| Direct2D | 16 | 1234 / 1213 / 121 | 1028 / 1007 / 121 | 1028 / 1007 / 121 | 1002 / 979 / 3 |

- SDM new: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- GDI+: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- Direct2D: new 2000x1500 D3D11 texture target + staging texture, urban areas filled, roads stroked 1-3 px round, read back into a new CPU buffer; one D3D11 device per worker (WARP)

