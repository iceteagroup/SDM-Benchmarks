# Process memory comparison

```
commit:  b71d28db7c49fd83e9d6d3da328aa9b85461273f
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52749136791
machine: AMD EPYC 9V74 80-Core Processor, 4 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100 (AMD64)
sdm:     bench/lib/sdm (package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0, branch: main, commit: 7a8076c)
dotnet:  11.0.101
```

Microsoft Windows 10.0.26100, .NET 8.0.34, 4 logical cores, GC workstation, non-concurrent, 16379 MB available to the GC. One process per library, workload and worker count; MB = 2^20 bytes.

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
| SDM new | 1 | 16 | 64.1 | 15.6 | 43 | **180** | **162** | 180 | 170 | 146 | 16.29 | 8/8/8 |
| GDI+ | 1 | 16 | 245.3 | 4.1 | 33 | **158** | **131** | 158 | 131 | 1 | 0.05 | 0/0/0 |
| SkiaSharp | 1 | 16 | 125.8 | 7.9 | 38 | **154** | **134** | 158 | 134 | 1 | 0.03 | 0/0/0 |
| Magick | 1 | 16 | 301.7 | 3.3 | 39 | **144** | **119** | 145 | 119 | 2 | 0.08 | 0/0/0 |
| NetVips | 1 | 16 | 64.1 | 15.6 | 39 | **97** | **70** | 98 | 71 | 1 | 0.02 | 0/0/0 |
| MagicScaler | 1 | 16 | 114.2 | 8.8 | 45 | **98** | **70** | 98 | 70 | 2 | 0.05 | 0/0/0 |
| SDM new | 4 | 64 | 92.2 | 43.4 | 42 | **713** | **726** | 713 | 726 | 709 | 15.86 | 5/5/5 |
| GDI+ | 4 | 64 | 572.4 | 7.0 | 33 | **370** | **363** | 371 | 363 | 2 | 0.03 | 0/0/0 |
| SkiaSharp | 4 | 64 | 195.3 | 20.5 | 38 | **336** | **442** | 348 | 443 | 1 | 0.01 | 0/0/0 |
| Magick | 4 | 64 | 469.7 | 8.5 | 38 | **327** | **377** | 329 | 377 | 3 | 0.04 | 0/0/0 |
| NetVips | 4 | 64 | 93.8 | 42.7 | 39 | **251** | **222** | 252 | 222 | 1 | 0.01 | 0/0/0 |
| MagicScaler | 4 | 64 | 177.6 | 22.5 | 45 | **244** | **226** | 244 | 227 | 4 | 0.04 | 0/0/0 |
| SDM new | 16 | 256 | 386.0 | 41.4 | 43 | **1595** | **1614** | 1595 | 1614 | 1552 | 15.68 | 13/12/12 |
| GDI+ | 16 | 256 | 2219.4 | 7.2 | 33 | **846** | **920** | 849 | 920 | 10 | 0.04 | 0/0/0 |
| SkiaSharp | 16 | 256 | 765.3 | 20.9 | 38 | **1026** | **1494** | 1030 | 1494 | 4 | 0.01 | 0/0/0 |
| Magick | 16 | 256 | 1896.6 | 8.4 | 38 | **908** | **1067** | 912 | 1067 | 11 | 0.04 | 0/0/0 |
| NetVips | 16 | 256 | 367.1 | 43.6 | 39 | **816** | **786** | 818 | 786 | 5 | 0.02 | 0/0/0 |
| MagicScaler | 16 | 256 | 673.7 | 23.8 | 45 | **770** | **744** | 770 | 744 | 12 | 0.04 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 180 / 162 / 79 | 180 / 162 / 79 | 180 / 162 / 79 | 148 / 133 / 7 |
| GDI+ | 1 | 34 / 10 / 1 | 34 / 10 / 1 | 33 / 9 / 1 | 33 / 9 / 0 |
| SkiaSharp | 1 | 39 / 15 / 1 | 39 / 15 / 1 | 39 / 15 / 1 | 39 / 15 / 0 |
| Magick | 1 | 41 / 16 / 2 | 41 / 16 / 2 | 41 / 16 / 2 | 41 / 16 / 0 |
| NetVips | 1 | 42 / 18 / 1 | 42 / 18 / 1 | 41 / 18 / 1 | 41 / 18 / 0 |
| MagicScaler | 1 | 47 / 19 / 2 | 46 / 19 / 2 | 46 / 19 / 2 | 46 / 19 / 1 |
| SDM new | 4 | 713 / 726 / 709 | 713 / 726 / 709 | 713 / 726 / 709 | 674 / 679 / 21 |
| GDI+ | 4 | 37 / 12 / 2 | 37 / 12 / 2 | 37 / 12 / 2 | 37 / 12 / 0 |
| SkiaSharp | 4 | 40 / 16 / 1 | 40 / 16 / 1 | 40 / 16 / 1 | 40 / 15 / 0 |
| Magick | 4 | 43 / 17 / 3 | 43 / 17 / 3 | 42 / 17 / 3 | 43 / 17 / 0 |
| NetVips | 4 | 44 / 21 / 1 | 44 / 21 / 1 | 43 / 21 / 1 | 43 / 21 / 0 |
| MagicScaler | 4 | 52 / 24 / 4 | 52 / 24 / 4 | 52 / 23 / 4 | 53 / 24 / 2 |
| SDM new | 16 | 1595 / 1613 / 839 | 1596 / 1614 / 839 | 1595 / 1614 / 839 | 1507 / 1520 / 35 |
| GDI+ | 16 | 46 / 22 / 10 | 46 / 21 / 10 | 46 / 21 / 10 | 46 / 22 / 0 |
| SkiaSharp | 16 | 44 / 20 / 4 | 44 / 20 / 4 | 44 / 20 / 4 | 44 / 20 / 0 |
| Magick | 16 | 55 / 30 / 11 | 55 / 30 / 11 | 55 / 30 / 11 | 54 / 29 / 0 |
| NetVips | 16 | 54 / 33 / 5 | 52 / 30 / 5 | 50 / 30 / 5 | 50 / 30 / 0 |
| MagicScaler | 16 | 63 / 35 / 12 | 63 / 35 / 12 | 63 / 35 / 12 | 62 / 34 / 4 |

- SDM new: new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn
- GDI+: new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn
- SkiaSharp: SKBitmap.Decode(file), Resize (Mitchell), JPEG q75
- Magick: new MagickImage(file), Resize (Catrom), Strip, JPEG q75; one thread
- NetVips: Image.Thumbnail(file, 150) (shrink-on-load: a reduced decode), JpegsaveBuffer q75; concurrency 1, no operation cache
- MagicScaler: ProcessImage fitting 150x150 (always a reduced decode), JPEG q75

## JpegDecode

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 6 | 79.2 | 12.6 | 107 | **177** | **153** | 177 | 153 | 143 | 11.86 | 0/0/0 |
| GDI+ | 1 | 6 | 86.0 | 11.6 | 36 | **94** | **74** | 97 | 74 | 4 | 0.02 | 0/0/0 |
| SkiaSharp | 1 | 6 | 170.5 | 5.9 | 41 | **119** | **99** | 121 | 99 | 4 | 0.04 | 0/0/0 |
| Magick | 1 | 6 | 229.3 | 4.4 | 41 | **102** | **80** | 103 | 80 | 5 | 0.05 | 0/0/0 |
| NetVips | 1 | 6 | 109.6 | 9.1 | 42 | **161** | **153** | 167 | 153 | 4 | 0.03 | 3/3/3 |
| SDM new | 4 | 24 | 125.5 | 31.9 | 107 | **383** | **360** | 384 | 360 | 350 | 11.85 | 3/3/3 |
| GDI+ | 4 | 24 | 128.3 | 31.2 | 36 | **275** | **256** | 276 | 256 | 4 | 0.01 | 0/0/0 |
| SkiaSharp | 4 | 24 | 282.3 | 14.2 | 41 | **359** | **341** | 361 | 341 | 5 | 0.02 | 0/0/0 |
| Magick | 4 | 24 | 380.3 | 10.5 | 41 | **270** | **263** | 277 | 263 | 5 | 0.02 | 0/0/0 |
| NetVips | 4 | 24 | 170.5 | 23.5 | 42 | **413** | **557** | 437 | 557 | 4 | 0.01 | 12/12/12 |
| SDM new | 16 | 96 | 474.5 | 33.7 | 107 | **1216** | **1197** | 1217 | 1198 | 1182 | 11.85 | 6/6/6 |
| GDI+ | 16 | 96 | 507.8 | 31.5 | 36 | **923** | **983** | 945 | 983 | 5 | 0.01 | 0/0/0 |
| SkiaSharp | 16 | 96 | 1152.7 | 13.9 | 41 | **1289** | **1310** | 1293 | 1310 | 6 | 0.02 | 0/0/0 |
| Magick | 16 | 96 | 1472.2 | 10.9 | 42 | **985** | **996** | 991 | 996 | 7 | 0.03 | 0/0/0 |
| NetVips | 16 | 96 | 659.1 | 24.3 | 42 | **983** | **2172** | 1004 | 2173 | 4 | 0.02 | 47/47/47 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 177 / 153 / 143 | 177 / 153 / 143 | 177 / 153 / 143 | 168 / 143 / 4 |
| GDI+ | 1 | 36 / 14 / 4 | 36 / 14 / 4 | 36 / 13 / 4 | 36 / 13 / 4 |
| SkiaSharp | 1 | 41 / 18 / 4 | 41 / 18 / 4 | 41 / 18 / 4 | 41 / 18 / 4 |
| Magick | 1 | 42 / 19 / 5 | 42 / 19 / 5 | 42 / 19 / 5 | 42 / 19 / 4 |
| NetVips | 1 | 42 / 20 / 4 | 42 / 20 / 4 | 42 / 20 / 4 | 42 / 20 / 4 |
| SDM new | 4 | 382 / 359 / 346 | 382 / 359 / 346 | 382 / 358 / 346 | 360 / 335 / 4 |
| GDI+ | 4 | 37 / 15 / 4 | 37 / 14 / 4 | 37 / 14 / 4 | 37 / 14 / 4 |
| SkiaSharp | 4 | 42 / 19 / 5 | 41 / 19 / 5 | 41 / 19 / 5 | 41 / 19 / 4 |
| Magick | 4 | 44 / 20 / 5 | 44 / 20 / 5 | 44 / 20 / 5 | 43 / 20 / 4 |
| NetVips | 4 | 44 / 22 / 4 | 44 / 22 / 4 | 43 / 20 / 4 | 43 / 20 / 4 |
| SDM new | 16 | 1215 / 1195 / 1102 | 1214 / 1195 / 1102 | 1214 / 1195 / 1102 | 1147 / 1125 / 4 |
| GDI+ | 16 | 38 / 15 / 5 | 38 / 14 / 5 | 38 / 14 / 5 | 38 / 15 / 4 |
| SkiaSharp | 16 | 44 / 22 / 6 | 44 / 21 / 6 | 44 / 21 / 6 | 44 / 21 / 4 |
| Magick | 16 | 47 / 23 / 7 | 47 / 22 / 7 | 47 / 22 / 7 | 47 / 23 / 4 |
| NetVips | 16 | 48 / 29 / 4 | 47 / 33 / 4 | 46 / 22 / 4 | 46 / 22 / 4 |

- SDM new: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- GDI+: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- SkiaSharp: SKBitmap.Decode(bytes) of large.jpg
- Magick: new MagickImage(bytes) of large.jpg (Q8)
- NetVips: Image.NewFromBuffer(large.jpg).CopyMemory() (full decode into memory)

## DrawText

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 40 | 1.0 | 1035.2 | 53 | **54** | **23** | 54 | 23 | 6 | 0.05 | 0/0/0 |
| GDI+ | 1 | 40 | 2.0 | 505.3 | 35 | **37** | **13** | 37 | 13 | 0 | 0.00 | 0/0/0 |
| SkiaSharp | 1 | 40 | 0.9 | 1121.6 | 40 | **41** | **18** | 41 | 18 | 1 | 0.00 | 0/0/0 |
| SDM new | 4 | 160 | 1.8 | 2197.4 | 53 | **60** | **29** | 60 | 29 | 12 | 0.05 | 0/0/0 |
| GDI+ | 4 | 160 | 7.3 | 544.6 | 35 | **42** | **19** | 42 | 19 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 4 | 160 | 1.8 | 2232.5 | 41 | **48** | **23** | 48 | 24 | 1 | 0.00 | 0/0/0 |
| SDM new | 16 | 640 | 5.8 | 2763.5 | 52 | **85** | **54** | 85 | 54 | 36 | 0.05 | 1/1/1 |
| GDI+ | 16 | 640 | 30.4 | 526.7 | 35 | **66** | **42** | 66 | 42 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 16 | 640 | 9.5 | 1687.1 | 44 | **78** | **50** | 78 | 50 | 3 | 0.00 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 54 / 23 / 6 | 54 / 23 / 6 | 54 / 23 / 6 | 49 / 18 / 1 |
| GDI+ | 1 | 35 / 11 / 0 | 35 / 11 / 0 | 35 / 11 / 0 | 35 / 11 / 0 |
| SkiaSharp | 1 | 39 / 16 / 1 | 40 / 16 / 1 | 40 / 16 / 1 | 40 / 16 / 0 |
| SDM new | 4 | 60 / 29 / 12 | 61 / 29 / 12 | 61 / 29 / 12 | 50 / 18 / 1 |
| GDI+ | 4 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| SkiaSharp | 4 | 41 / 16 / 1 | 41 / 16 / 1 | 41 / 16 / 1 | 41 / 16 / 0 |
| SDM new | 16 | 84 / 53 / 36 | 85 / 53 / 36 | 85 / 53 / 36 | 54 / 22 / 1 |
| GDI+ | 16 | 36 / 12 / 1 | 36 / 12 / 1 | 36 / 11 / 1 | 36 / 11 / 0 |
| SkiaSharp | 16 | 48 / 20 / 3 | 48 / 20 / 3 | 48 / 20 / 3 | 48 / 20 / 0 |

- SDM new: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- GDI+: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- SkiaSharp: new 800x600 SKBitmap + SKCanvas, 26 lines of DrawText

## MapRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 8 | 34.8 | 28.8 | 79 | **95** | **71** | 95 | 71 | 53 | 2.20 | 0/0/0 |
| GDI+ | 1 | 8 | 31.3 | 32.0 | 55 | **66** | **46** | 66 | 46 | 17 | 0.01 | 0/0/0 |
| SkiaSharp | 1 | 8 | 39.3 | 25.5 | 64 | **75** | **53** | 75 | 53 | 17 | 0.01 | 0/0/0 |
| SDM new | 4 | 32 | 63.2 | 63.2 | 86 | **155** | **132** | 155 | 132 | 110 | 2.19 | 0/0/0 |
| GDI+ | 4 | 32 | 172.7 | 23.2 | 64 | **110** | **90** | 110 | 90 | 18 | 0.01 | 0/0/0 |
| SkiaSharp | 4 | 32 | 59.5 | 67.3 | 78 | **125** | **103** | 125 | 103 | 18 | 0.00 | 0/0/0 |
| SDM new | 16 | 128 | 207.9 | 76.9 | 122 | **389** | **369** | 389 | 369 | 338 | 2.19 | 1/1/1 |
| GDI+ | 16 | 128 | 700.9 | 22.8 | 90 | **275** | **256** | 275 | 256 | 22 | 0.01 | 0/0/0 |
| SkiaSharp | 16 | 128 | 209.7 | 76.3 | 119 | **307** | **286** | 307 | 286 | 24 | 0.00 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 95 / 71 / 53 | 95 / 71 / 53 | 95 / 71 / 53 | 81 / 54 / 3 |
| GDI+ | 1 | 55 / 34 / 17 | 55 / 34 / 17 | 55 / 34 / 17 | 40 / 17 / 2 |
| SkiaSharp | 1 | 63 / 41 / 17 | 63 / 41 / 17 | 63 / 41 / 17 | 49 / 24 / 2 |
| SDM new | 4 | 155 / 132 / 110 | 155 / 131 / 110 | 155 / 131 / 110 | 139 / 112 / 8 |
| GDI+ | 4 | 65 / 44 / 18 | 65 / 44 / 18 | 64 / 44 / 18 | 50 / 27 / 2 |
| SkiaSharp | 4 | 79 / 57 / 18 | 79 / 57 / 18 | 79 / 57 / 18 | 65 / 40 / 3 |
| SDM new | 16 | 388 / 369 / 338 | 389 / 369 / 338 | 389 / 369 / 338 | 365 / 339 / 26 |
| GDI+ | 16 | 92 / 72 / 22 | 91 / 72 / 22 | 91 / 71 / 22 | 77 / 54 / 5 |
| SkiaSharp | 16 | 117 / 95 / 24 | 117 / 95 / 24 | 117 / 95 / 24 | 97 / 72 / 6 |

- SDM new: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- GDI+: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- SkiaSharp: new 2000x1500 SKBitmap + SKCanvas, paths filled and stroked

## SvgRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 3 | 463.7 | 2.2 | 79 | **136** | **99** | 136 | 100 | 70 | 25.87 | 2/1/1 |
| Magick | 1 | 3 | 341.6 | 2.9 | 47 | **78** | **54** | 79 | 54 | 1 | 0.08 | 0/0/0 |
| NetVips | 1 | 3 | 656.4 | 1.5 | 48 | **79** | **53** | 79 | 53 | 2 | 0.14 | 0/0/0 |
| SDM new | 4 | 12 | 878.2 | 4.6 | 79 | **346** | **316** | 346 | 316 | 273 | 26.81 | 3/2/1 |
| Magick | 4 | 12 | 1353.1 | 3.0 | 47 | **84** | **60** | 85 | 60 | 2 | 0.08 | 0/0/0 |
| NetVips | 4 | 12 | 1079.2 | 3.7 | 48 | **171** | **157** | 173 | 157 | 2 | 0.06 | 2/2/2 |
| SDM new | 16 | 48 | 2416.5 | 6.6 | 79 | **1168** | **1153** | 1168 | 1153 | 1080 | 27.08 | 7/4/2 |
| Magick | 16 | 48 | 5443.2 | 2.9 | 47 | **100** | **76** | 101 | 76 | 6 | 0.09 | 0/0/0 |
| NetVips | 16 | 48 | 4233.8 | 3.8 | 47 | **494** | **509** | 494 | 509 | 3 | 0.10 | 9/9/9 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 136 / 99 / 28 | 137 / 100 / 28 | 137 / 99 / 28 | 115 / 78 / 9 |
| Magick | 1 | 49 / 23 / 1 | 49 / 23 / 1 | 49 / 23 / 1 | 49 / 23 / 1 |
| NetVips | 1 | 50 / 26 / 2 | 50 / 26 / 2 | 49 / 23 / 2 | 48 / 20 / 1 |
| SDM new | 4 | 346 / 316 / 273 | 346 / 316 / 273 | 346 / 316 / 273 | 299 / 263 / 21 |
| Magick | 4 | 56 / 31 / 2 | 56 / 31 / 2 | 56 / 31 / 2 | 56 / 31 / 1 |
| NetVips | 4 | 59 / 32 / 2 | 59 / 32 / 2 | 56 / 32 / 2 | 53 / 26 / 1 |
| SDM new | 16 | 1168 / 1153 / 1025 | 1169 / 1153 / 1025 | 1168 / 1153 / 1025 | 856 / 837 / 71 |
| Magick | 16 | 77 / 50 / 6 | 77 / 50 / 6 | 77 / 50 / 6 | 77 / 50 / 1 |
| NetVips | 16 | 88 / 61 / 3 | 60 / 34 / 3 | 60 / 34 / 3 | 59 / 32 / 1 |

- SDM new: SvgDocument.Load of samples/svg/4-stress.svg and Render onto a new bitmap of its size
- Magick: new MagickImage(svg bytes, format Svg): rasterized by Magick.NET's built-in SVG support
- NetVips: Image.NewFromBuffer(svg).CopyMemory() (libvips svgload)

