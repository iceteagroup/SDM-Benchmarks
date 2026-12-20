# Process memory comparison

```
commit:  e04b9485d32cf60aea3c83699fe42574f97be049
run:     https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/50648317916
machine: AMD EPYC 7763 64-Core Processor, 4 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100 (AMD64)
sdm:     bench/lib/sdm (branch: main, commit: 5d24eff)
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
| SDM new | 1 | 16 | 81.5 | 12.3 | 42 | **174** | **155** | 174 | 163 | 140 | 15.90 | 8/8/8 |
| GDI+ | 1 | 16 | 285.1 | 3.5 | 33 | **157** | **131** | 157 | 131 | 1 | 0.06 | 0/0/0 |
| SkiaSharp | 1 | 16 | 149.1 | 6.7 | 38 | **154** | **134** | 157 | 134 | 1 | 0.03 | 0/0/0 |
| Magick | 1 | 16 | 393.3 | 2.5 | 38 | **143** | **118** | 144 | 118 | 2 | 0.09 | 0/0/0 |
| NetVips | 1 | 16 | 77.2 | 13.0 | 38 | **96** | **71** | 97 | 71 | 1 | 0.02 | 0/0/0 |
| MagicScaler | 1 | 16 | 131.8 | 7.6 | 45 | **98** | **71** | 98 | 71 | 2 | 0.06 | 0/0/0 |
| SDM new | 4 | 64 | 121.8 | 32.9 | 42 | **711** | **723** | 711 | 723 | 705 | 15.79 | 5/5/5 |
| GDI+ | 4 | 64 | 680.5 | 5.9 | 33 | **343** | **395** | 352 | 395 | 3 | 0.04 | 0/0/0 |
| SkiaSharp | 4 | 64 | 234.9 | 17.0 | 38 | **339** | **442** | 347 | 443 | 1 | 0.01 | 0/0/0 |
| Magick | 4 | 64 | 609.5 | 6.6 | 37 | **312** | **330** | 315 | 330 | 3 | 0.04 | 0/0/0 |
| NetVips | 4 | 64 | 116.5 | 34.3 | 38 | **251** | **232** | 252 | 233 | 1 | 0.02 | 0/0/0 |
| MagicScaler | 4 | 64 | 209.2 | 19.1 | 45 | **243** | **216** | 243 | 216 | 4 | 0.05 | 0/0/0 |
| SDM new | 16 | 256 | 456.8 | 35.0 | 42 | **1986** | **2009** | 1986 | 2009 | 1915 | 15.67 | 12/8/8 |
| GDI+ | 16 | 256 | 2620.0 | 6.1 | 33 | **809** | **889** | 815 | 897 | 12 | 0.04 | 0/0/0 |
| SkiaSharp | 16 | 256 | 939.8 | 17.0 | 38 | **938** | **1421** | 953 | 1422 | 5 | 0.02 | 0/0/0 |
| Magick | 16 | 256 | 2444.3 | 6.5 | 37 | **878** | **1057** | 879 | 1057 | 13 | 0.05 | 0/0/0 |
| NetVips | 16 | 256 | 457.4 | 35.0 | 38 | **732** | **727** | 745 | 727 | 6 | 0.02 | 0/0/0 |
| MagicScaler | 16 | 256 | 807.4 | 19.8 | 45 | **761** | **735** | 761 | 735 | 13 | 0.05 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 174 / 155 / 74 | 174 / 155 / 74 | 174 / 155 / 74 | 145 / 127 / 2 |
| GDI+ | 1 | 33 / 10 / 1 | 33 / 10 / 1 | 33 / 10 / 1 | 33 / 10 / 0 |
| SkiaSharp | 1 | 38 / 15 / 1 | 38 / 15 / 1 | 38 / 15 / 1 | 38 / 15 / 0 |
| Magick | 1 | 40 / 16 / 2 | 40 / 15 / 2 | 40 / 15 / 2 | 40 / 15 / 0 |
| NetVips | 1 | 41 / 18 / 1 | 41 / 18 / 1 | 41 / 18 / 1 | 41 / 18 / 0 |
| MagicScaler | 1 | 47 / 19 / 2 | 47 / 19 / 2 | 47 / 19 / 2 | 47 / 19 / 1 |
| SDM new | 4 | 711 / 723 / 705 | 710 / 723 / 705 | 709 / 723 / 705 | 654 / 659 / 19 |
| GDI+ | 4 | 37 / 13 / 3 | 37 / 13 / 3 | 37 / 13 / 3 | 37 / 13 / 0 |
| SkiaSharp | 4 | 40 / 15 / 1 | 40 / 15 / 1 | 40 / 15 / 1 | 40 / 15 / 0 |
| Magick | 4 | 43 / 18 / 3 | 43 / 18 / 3 | 43 / 18 / 3 | 43 / 18 / 0 |
| NetVips | 4 | 43 / 21 / 1 | 42 / 19 / 1 | 42 / 20 / 1 | 42 / 20 / 0 |
| MagicScaler | 4 | 51 / 23 / 4 | 51 / 23 / 4 | 51 / 23 / 4 | 52 / 24 / 2 |
| SDM new | 16 | 1986 / 2008 / 1915 | 1985 / 2008 / 1915 | 1984 / 2008 / 1915 | 1931 / 1950 / 43 |
| GDI+ | 16 | 46 / 22 / 12 | 46 / 22 / 12 | 46 / 22 / 12 | 46 / 22 / 0 |
| SkiaSharp | 16 | 45 / 21 / 5 | 45 / 21 / 5 | 45 / 20 / 5 | 45 / 21 / 0 |
| Magick | 16 | 55 / 31 / 13 | 55 / 31 / 13 | 55 / 31 / 13 | 55 / 31 / 0 |
| NetVips | 16 | 53 / 31 / 6 | 51 / 30 / 6 | 49 / 28 / 6 | 49 / 28 / 0 |
| MagicScaler | 16 | 62 / 34 / 13 | 62 / 34 / 13 | 62 / 34 / 13 | 67 / 39 / 5 |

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
| SDM new | 1 | 6 | 115.9 | 8.6 | 107 | **177** | **153** | 177 | 153 | 143 | 11.87 | 0/0/0 |
| GDI+ | 1 | 6 | 106.6 | 9.4 | 36 | **96** | **74** | 96 | 74 | 4 | 0.02 | 0/0/0 |
| SkiaSharp | 1 | 6 | 203.7 | 4.9 | 40 | **120** | **99** | 121 | 99 | 4 | 0.04 | 0/0/0 |
| Magick | 1 | 6 | 329.0 | 3.0 | 40 | **101** | **79** | 102 | 79 | 5 | 0.07 | 0/0/0 |
| NetVips | 1 | 6 | 133.0 | 7.5 | 41 | **164** | **153** | 167 | 153 | 4 | 0.03 | 3/3/3 |
| SDM new | 4 | 24 | 153.6 | 26.0 | 107 | **383** | **360** | 384 | 360 | 350 | 11.85 | 3/3/3 |
| GDI+ | 4 | 24 | 165.2 | 24.2 | 36 | **265** | **256** | 276 | 256 | 4 | 0.01 | 0/0/0 |
| SkiaSharp | 4 | 24 | 354.1 | 11.3 | 40 | **359** | **341** | 361 | 341 | 5 | 0.02 | 0/0/0 |
| Magick | 4 | 24 | 535.8 | 7.5 | 41 | **269** | **263** | 273 | 263 | 5 | 0.03 | 0/0/0 |
| NetVips | 4 | 24 | 213.8 | 18.7 | 42 | **447** | **558** | 458 | 558 | 4 | 0.01 | 11/11/11 |
| SDM new | 16 | 96 | 606.3 | 26.4 | 107 | **1233** | **1214** | 1233 | 1214 | 1196 | 11.85 | 4/4/4 |
| GDI+ | 16 | 96 | 655.4 | 24.4 | 36 | **934** | **982** | 937 | 982 | 5 | 0.01 | 0/0/0 |
| SkiaSharp | 16 | 96 | 1407.9 | 11.4 | 40 | **1300** | **1310** | 1304 | 1310 | 6 | 0.02 | 0/0/0 |
| Magick | 16 | 96 | 2114.5 | 7.6 | 40 | **986** | **995** | 988 | 995 | 8 | 0.04 | 0/0/0 |
| NetVips | 16 | 96 | 852.5 | 18.8 | 41 | **1024** | **2173** | 1054 | 2173 | 5 | 0.02 | 42/42/42 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 177 / 153 / 143 | 177 / 153 / 143 | 177 / 153 / 143 | 167 / 142 / 4 |
| GDI+ | 1 | 36 / 13 / 4 | 36 / 13 / 4 | 36 / 13 / 4 | 36 / 13 / 4 |
| SkiaSharp | 1 | 41 / 18 / 4 | 41 / 18 / 4 | 40 / 18 / 4 | 40 / 18 / 4 |
| Magick | 1 | 41 / 19 / 5 | 41 / 19 / 5 | 41 / 19 / 5 | 41 / 19 / 4 |
| NetVips | 1 | 41 / 21 / 4 | 41 / 21 / 4 | 41 / 21 / 4 | 41 / 21 / 4 |
| SDM new | 4 | 382 / 358 / 346 | 382 / 358 / 346 | 382 / 358 / 346 | 360 / 335 / 4 |
| GDI+ | 4 | 37 / 14 / 4 | 37 / 14 / 4 | 37 / 14 / 4 | 37 / 14 / 4 |
| SkiaSharp | 4 | 41 / 18 / 5 | 41 / 18 / 5 | 41 / 18 / 5 | 41 / 18 / 4 |
| Magick | 4 | 43 / 20 / 5 | 43 / 19 / 5 | 43 / 19 / 5 | 43 / 19 / 4 |
| NetVips | 4 | 43 / 22 / 4 | 43 / 22 / 4 | 43 / 20 / 4 | 43 / 21 / 4 |
| SDM new | 16 | 1232 / 1213 / 1176 | 1232 / 1213 / 1176 | 1231 / 1213 / 1176 | 1150 / 1128 / 4 |
| GDI+ | 16 | 37 / 14 / 5 | 37 / 14 / 5 | 37 / 14 / 5 | 37 / 14 / 4 |
| SkiaSharp | 16 | 44 / 21 / 6 | 44 / 20 / 6 | 44 / 20 / 6 | 44 / 21 / 4 |
| Magick | 16 | 47 / 23 / 8 | 47 / 23 / 8 | 46 / 23 / 8 | 46 / 23 / 4 |
| NetVips | 16 | 47 / 25 / 5 | 46 / 26 / 5 | 45 / 25 / 5 | 45 / 26 / 4 |

- SDM new: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- GDI+: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- SkiaSharp: SKBitmap.Decode(bytes) of large.jpg
- Magick: new MagickImage(bytes) of large.jpg (Q8)
- NetVips: Image.NewFromBuffer(large.jpg).CopyMemory() (full decode into memory)

## DrawText

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 40 | 1.4 | 731.1 | 52 | **53** | **23** | 53 | 23 | 5 | 0.05 | 0/0/0 |
| GDI+ | 1 | 40 | 2.3 | 432.2 | 34 | **36** | **13** | 36 | 13 | 0 | 0.00 | 0/0/0 |
| SkiaSharp | 1 | 40 | 1.0 | 1005.9 | 39 | **41** | **17** | 41 | 17 | 1 | 0.00 | 0/0/0 |
| SDM new | 4 | 160 | 2.6 | 1539.8 | 52 | **59** | **29** | 59 | 29 | 12 | 0.05 | 0/0/0 |
| GDI+ | 4 | 160 | 9.2 | 432.9 | 34 | **42** | **18** | 42 | 18 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 4 | 160 | 1.8 | 2179.1 | 41 | **48** | **24** | 48 | 24 | 1 | 0.00 | 0/0/0 |
| SDM new | 16 | 640 | 10.6 | 1516.0 | 52 | **85** | **54** | 85 | 54 | 36 | 0.05 | 1/1/1 |
| GDI+ | 16 | 640 | 37.4 | 427.8 | 34 | **65** | **41** | 65 | 41 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 16 | 640 | 13.1 | 1216.8 | 43 | **77** | **49** | 77 | 49 | 3 | 0.00 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 53 / 23 / 5 | 54 / 22 / 6 | 54 / 22 / 6 | 49 / 17 / 1 |
| GDI+ | 1 | 34 / 11 / 0 | 34 / 11 / 0 | 34 / 10 / 0 | 34 / 11 / 0 |
| SkiaSharp | 1 | 39 / 15 / 1 | 39 / 15 / 1 | 39 / 15 / 1 | 39 / 15 / 0 |
| SDM new | 4 | 59 / 29 / 12 | 60 / 29 / 12 | 60 / 28 / 12 | 49 / 17 / 1 |
| GDI+ | 4 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| SkiaSharp | 4 | 41 / 16 / 1 | 41 / 16 / 1 | 41 / 16 / 1 | 41 / 16 / 0 |
| SDM new | 16 | 84 / 53 / 36 | 85 / 53 / 36 | 85 / 53 / 36 | 54 / 22 / 1 |
| GDI+ | 16 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| SkiaSharp | 16 | 47 / 19 / 3 | 47 / 19 / 3 | 47 / 19 / 3 | 47 / 19 / 0 |

- SDM new: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- GDI+: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- SkiaSharp: new 800x600 SKBitmap + SKCanvas, 26 lines of DrawText

## MapRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 8 | 45.3 | 22.1 | 78 | **94** | **71** | 94 | 71 | 53 | 2.20 | 0/0/0 |
| GDI+ | 1 | 8 | 38.7 | 25.9 | 55 | **66** | **46** | 66 | 46 | 17 | 0.01 | 0/0/0 |
| SkiaSharp | 1 | 8 | 50.4 | 19.8 | 63 | **74** | **52** | 74 | 52 | 17 | 0.01 | 0/0/0 |
| SDM new | 4 | 32 | 75.9 | 52.7 | 85 | **154** | **132** | 154 | 132 | 110 | 2.20 | 0/0/0 |
| GDI+ | 4 | 32 | 233.1 | 17.2 | 63 | **110** | **90** | 110 | 90 | 18 | 0.01 | 0/0/0 |
| SkiaSharp | 4 | 32 | 79.1 | 50.6 | 78 | **125** | **103** | 125 | 103 | 18 | 0.00 | 0/0/0 |
| SDM new | 16 | 128 | 271.3 | 59.0 | 121 | **389** | **369** | 389 | 370 | 336 | 2.19 | 1/1/1 |
| GDI+ | 16 | 128 | 923.8 | 17.3 | 89 | **274** | **255** | 274 | 255 | 22 | 0.02 | 0/0/0 |
| SkiaSharp | 16 | 128 | 313.1 | 51.1 | 118 | **305** | **284** | 305 | 284 | 24 | 0.01 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 94 / 71 / 53 | 95 / 71 / 53 | 95 / 71 / 53 | 80 / 54 / 3 |
| GDI+ | 1 | 54 / 34 / 17 | 55 / 34 / 17 | 54 / 34 / 17 | 40 / 17 / 2 |
| SkiaSharp | 1 | 62 / 40 / 17 | 62 / 40 / 17 | 62 / 40 / 17 | 48 / 23 / 2 |
| SDM new | 4 | 154 / 131 / 110 | 154 / 131 / 110 | 154 / 131 / 110 | 138 / 112 / 8 |
| GDI+ | 4 | 64 / 43 / 18 | 64 / 43 / 18 | 64 / 43 / 18 | 49 / 26 / 2 |
| SkiaSharp | 4 | 78 / 56 / 18 | 78 / 56 / 18 | 78 / 56 / 18 | 64 / 39 / 3 |
| SDM new | 16 | 389 / 369 / 336 | 389 / 369 / 336 | 388 / 369 / 336 | 364 / 339 / 26 |
| GDI+ | 16 | 89 / 70 / 22 | 89 / 70 / 22 | 89 / 70 / 22 | 75 / 53 / 5 |
| SkiaSharp | 16 | 118 / 96 / 24 | 118 / 96 / 24 | 118 / 96 / 24 | 98 / 73 / 6 |

- SDM new: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- GDI+: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- SkiaSharp: new 2000x1500 SKBitmap + SKCanvas, paths filled and stroked

## SvgRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 3 | 556.3 | 1.8 | 78 | **136** | **99** | 136 | 100 | 73 | 25.88 | 2/1/1 |
| Magick | 1 | 3 | 446.3 | 2.2 | 47 | **77** | **54** | 78 | 54 | 2 | 0.10 | 0/0/0 |
| NetVips | 1 | 3 | 852.1 | 1.2 | 47 | **77** | **52** | 77 | 52 | 2 | 0.18 | 0/0/0 |
| SDM new | 4 | 12 | 808.6 | 4.9 | 79 | **328** | **296** | 328 | 296 | 262 | 26.97 | 2/2/1 |
| Magick | 4 | 12 | 1748.5 | 2.3 | 46 | **82** | **59** | 83 | 60 | 3 | 0.10 | 0/0/0 |
| NetVips | 4 | 12 | 1431.5 | 2.8 | 46 | **170** | **156** | 171 | 156 | 2 | 0.09 | 2/2/2 |
| SDM new | 16 | 48 | 2982.5 | 5.4 | 79 | **1195** | **1184** | 1195 | 1184 | 1051 | 27.09 | 8/4/2 |
| Magick | 16 | 48 | 6916.4 | 2.3 | 46 | **100** | **77** | 101 | 77 | 7 | 0.12 | 0/0/0 |
| NetVips | 16 | 48 | 5693.6 | 2.8 | 46 | **493** | **510** | 495 | 510 | 3 | 0.13 | 9/9/9 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 136 / 99 / 28 | 136 / 99 / 28 | 136 / 99 / 28 | 117 / 80 / 9 |
| Magick | 1 | 49 / 25 / 2 | 49 / 25 / 2 | 49 / 24 / 2 | 49 / 25 / 1 |
| NetVips | 1 | 49 / 26 / 2 | 49 / 26 / 2 | 49 / 21 / 2 | 48 / 21 / 1 |
| SDM new | 4 | 328 / 296 / 262 | 328 / 296 / 262 | 328 / 295 / 262 | 280 / 248 / 23 |
| Magick | 4 | 54 / 30 / 3 | 54 / 30 / 3 | 54 / 30 / 3 | 54 / 30 / 1 |
| NetVips | 4 | 57 / 32 / 2 | 57 / 32 / 2 | 53 / 27 / 2 | 51 / 27 / 1 |
| SDM new | 16 | 1195 / 1184 / 1036 | 1196 / 1183 / 1036 | 1195 / 1183 / 1036 | 882 / 869 / 71 |
| Magick | 16 | 78 / 54 / 7 | 78 / 54 / 7 | 78 / 54 / 7 | 78 / 54 / 1 |
| NetVips | 16 | 91 / 68 / 3 | 59 / 34 / 3 | 59 / 34 / 3 | 58 / 33 / 1 |

- SDM new: SvgDocument.Load of samples/svg/4-stress.svg and Render onto a new bitmap of its size
- Magick: new MagickImage(svg bytes, format Svg): rasterized by Magick.NET's built-in SVG support
- NetVips: Image.NewFromBuffer(svg).CopyMemory() (libvips svgload)

