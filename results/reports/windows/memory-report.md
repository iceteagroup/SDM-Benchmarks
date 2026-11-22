# Process memory comparison

```
commit:  ce8017972dfafb4e1fac34b1aec3e46c492c53bc
machine: Intel(R) Xeon(R) Platinum 8370C CPU @ 2.80GHz, 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
gdiplus: 10.0.26100.33648 (WinBuild.160101.0800)
dotnet:  10.0.403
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
| SDM new | 1 | 16 | 88.3 | 11.3 | 39 | **107** | **83** | 107 | 83 | 73 | 4.36 | 2/2/2 |
| GDI+ | 1 | 16 | 287.6 | 3.5 | 33 | **157** | **132** | 157 | 132 | 1 | 0.06 | 0/0/0 |
| SkiaSharp | 1 | 16 | 155.0 | 6.5 | 41 | **154** | **135** | 161 | 135 | 1 | 0.03 | 0/0/0 |
| Magick | 1 | 16 | 403.7 | 2.5 | 40 | **145** | **118** | 147 | 118 | 2 | 0.09 | 0/0/0 |
| NetVips | 1 | 16 | 86.2 | 11.6 | 41 | **99** | **71** | 100 | 72 | 1 | 0.03 | 0/0/0 |
| MagicScaler | 1 | 16 | 144.7 | 6.9 | 47 | **100** | **70** | 100 | 71 | 2 | 0.06 | 0/0/0 |
| SDM new | 4 | 64 | 268.1 | 14.9 | 39 | **270** | **247** | 270 | 247 | 234 | 3.60 | 3/3/3 |
| GDI+ | 4 | 64 | 993.4 | 4.0 | 33 | **358** | **363** | 360 | 363 | 3 | 0.05 | 0/0/0 |
| SkiaSharp | 4 | 64 | 493.8 | 8.1 | 41 | **350** | **444** | 351 | 444 | 2 | 0.03 | 0/0/0 |
| Magick | 4 | 64 | 1394.2 | 2.9 | 40 | **310** | **329** | 311 | 329 | 6 | 0.08 | 0/0/0 |
| NetVips | 4 | 64 | 246.5 | 16.2 | 41 | **262** | **230** | 264 | 232 | 2 | 0.02 | 0/0/0 |
| MagicScaler | 4 | 64 | 453.7 | 8.8 | 47 | **246** | **217** | 246 | 217 | 4 | 0.06 | 0/0/0 |
| SDM new | 16 | 256 | 1067.6 | 15.0 | 39 | **919** | **934** | 943 | 934 | 891 | 3.99 | 8/7/5 |
| GDI+ | 16 | 256 | 3951.2 | 4.0 | 33 | **832** | **910** | 832 | 910 | 15 | 0.06 | 0/0/0 |
| SkiaSharp | 16 | 256 | 1954.5 | 8.2 | 41 | **1001** | **1450** | 1001 | 1450 | 9 | 0.03 | 0/0/0 |
| Magick | 16 | 256 | 5533.5 | 2.9 | 40 | **866** | **1022** | 867 | 1022 | 24 | 0.10 | 1/0/0 |
| NetVips | 16 | 256 | 980.8 | 16.3 | 41 | **795** | **747** | 795 | 747 | 9 | 0.03 | 0/0/0 |
| MagicScaler | 16 | 256 | 1727.0 | 9.3 | 47 | **756** | **730** | 756 | 730 | 16 | 0.06 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 107 / 83 / 73 | 36 / 11 / 1 | 36 / 11 / 1 | 32 / 8 / 0 |
| GDI+ | 1 | 34 / 10 / 1 | 34 / 10 / 1 | 33 / 10 / 1 | 33 / 10 / 0 |
| SkiaSharp | 1 | 42 / 16 / 1 | 42 / 16 / 1 | 40 / 13 / 1 | 40 / 13 / 0 |
| Magick | 1 | 43 / 16 / 2 | 43 / 16 / 2 | 41 / 14 / 2 | 41 / 14 / 0 |
| NetVips | 1 | 44 / 19 / 1 | 44 / 18 / 1 | 41 / 16 / 1 | 42 / 16 / 0 |
| MagicScaler | 1 | 48 / 19 / 2 | 49 / 19 / 2 | 44 / 15 / 2 | 44 / 16 / 1 |
| SDM new | 4 | 270 / 247 / 234 | 37 / 12 / 1 | 37 / 11 / 1 | 33 / 8 / 1 |
| GDI+ | 4 | 37 / 13 / 3 | 36 / 13 / 3 | 36 / 13 / 4 | 36 / 12 / 0 |
| SkiaSharp | 4 | 44 / 18 / 2 | 42 / 15 / 2 | 42 / 15 / 2 | 42 / 15 / 0 |
| Magick | 4 | 48 / 21 / 6 | 46 / 20 / 6 | 46 / 20 / 6 | 46 / 19 / 0 |
| NetVips | 4 | 47 / 22 / 2 | 47 / 23 / 2 | 44 / 18 / 2 | 44 / 18 / 0 |
| MagicScaler | 4 | 54 / 24 / 4 | 48 / 19 / 5 | 47 / 17 / 5 | 48 / 18 / 2 |
| SDM new | 16 | 877 / 861 / 650 | 39 / 14 / 1 | 39 / 13 / 1 | 35 / 9 / 1 |
| GDI+ | 16 | 49 / 25 / 15 | 49 / 25 / 15 | 49 / 25 / 15 | 49 / 25 / 0 |
| SkiaSharp | 16 | 49 / 23 / 9 | 49 / 23 / 9 | 50 / 23 / 9 | 50 / 23 / 1 |
| Magick | 16 | 65 / 39 / 3 | 60 / 39 / 3 | 53 / 39 / 3 | 53 / 41 / 1 |
| NetVips | 16 | 60 / 36 / 9 | 55 / 32 / 9 | 54 / 28 / 9 | 54 / 28 / 0 |
| MagicScaler | 16 | 60 / 30 / 16 | 60 / 30 / 16 | 60 / 30 / 16 | 64 / 33 / 3 |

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
| SDM new | 1 | 6 | 117.8 | 8.5 | 100 | **104** | **82** | 104 | 83 | 73 | 0.15 | 0/0/0 |
| GDI+ | 1 | 6 | 123.9 | 8.1 | 36 | **94** | **74** | 96 | 74 | 4 | 0.02 | 0/0/0 |
| SkiaSharp | 1 | 6 | 215.0 | 4.7 | 44 | **123** | **100** | 125 | 100 | 4 | 0.04 | 0/0/0 |
| Magick | 1 | 6 | 260.3 | 3.8 | 44 | **105** | **80** | 105 | 80 | 5 | 0.05 | 0/0/0 |
| NetVips | 1 | 6 | 165.8 | 6.0 | 44 | **165** | **154** | 170 | 154 | 4 | 0.04 | 3/3/3 |
| SDM new | 4 | 24 | 379.7 | 10.5 | 100 | **312** | **291** | 312 | 291 | 281 | 8.69 | 0/0/0 |
| GDI+ | 4 | 24 | 376.4 | 10.6 | 36 | **273** | **255** | 274 | 255 | 5 | 0.02 | 0/0/0 |
| SkiaSharp | 4 | 24 | 717.1 | 5.6 | 44 | **356** | **341** | 359 | 341 | 5 | 0.04 | 0/0/0 |
| Magick | 4 | 24 | 964.1 | 4.1 | 44 | **278** | **263** | 280 | 263 | 5 | 0.05 | 0/0/0 |
| NetVips | 4 | 24 | 487.5 | 8.2 | 44 | **316** | **557** | 337 | 557 | 4 | 0.03 | 12/12/12 |
| SDM new | 16 | 96 | 1461.8 | 10.9 | 100 | **1145** | **1128** | 1145 | 1128 | 1112 | 10.83 | 1/1/1 |
| GDI+ | 16 | 96 | 1518.2 | 10.5 | 36 | **926** | **983** | 931 | 983 | 6 | 0.02 | 0/0/0 |
| SkiaSharp | 16 | 96 | 2919.7 | 5.5 | 44 | **1311** | **1313** | 1311 | 1313 | 9 | 0.05 | 0/0/0 |
| Magick | 16 | 96 | 3840.1 | 4.2 | 44 | **982** | **997** | 984 | 997 | 10 | 0.06 | 0/0/0 |
| NetVips | 16 | 96 | 1908.8 | 8.4 | 44 | **999** | **2171** | 999 | 2171 | 5 | 0.05 | 47/47/47 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 104 / 82 / 73 | 33 / 11 / 4 | 33 / 11 / 4 | 33 / 11 / 4 |
| GDI+ | 1 | 36 / 13 / 4 | 36 / 13 / 4 | 36 / 13 / 4 | 36 / 13 / 4 |
| SkiaSharp | 1 | 44 / 19 / 4 | 44 / 19 / 5 | 42 / 17 / 5 | 42 / 17 / 4 |
| Magick | 1 | 44 / 19 / 5 | 45 / 19 / 5 | 42 / 18 / 5 | 42 / 18 / 4 |
| NetVips | 1 | 44 / 20 / 4 | 44 / 20 / 4 | 42 / 17 / 4 | 42 / 17 / 4 |
| SDM new | 4 | 312 / 291 / 281 | 34 / 12 / 4 | 34 / 11 / 4 | 34 / 11 / 4 |
| GDI+ | 4 | 37 / 14 / 5 | 37 / 14 / 5 | 37 / 14 / 5 | 37 / 14 / 4 |
| SkiaSharp | 4 | 44 / 19 / 5 | 45 / 19 / 5 | 42 / 17 / 5 | 42 / 17 / 4 |
| Magick | 4 | 46 / 20 / 5 | 44 / 18 / 6 | 44 / 18 / 6 | 44 / 18 / 4 |
| NetVips | 4 | 45 / 23 / 4 | 44 / 18 / 4 | 43 / 18 / 4 | 43 / 18 / 4 |
| SDM new | 16 | 1145 / 1128 / 1112 | 35 / 14 / 4 | 35 / 14 / 4 | 36 / 14 / 4 |
| GDI+ | 16 | 39 / 16 / 6 | 39 / 16 / 7 | 39 / 16 / 7 | 39 / 16 / 4 |
| SkiaSharp | 16 | 49 / 23 / 9 | 46 / 21 / 9 | 46 / 21 / 9 | 47 / 21 / 4 |
| Magick | 16 | 50 / 23 / 10 | 49 / 23 / 10 | 49 / 23 / 10 | 49 / 23 / 4 |
| NetVips | 16 | 49 / 25 / 5 | 46 / 23 / 5 | 46 / 23 / 5 | 46 / 20 / 4 |

- SDM new: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- GDI+: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- SkiaSharp: SKBitmap.Decode(bytes) of large.jpg
- Magick: new MagickImage(bytes) of large.jpg (Q8)
- NetVips: Image.NewFromBuffer(large.jpg).CopyMemory() (full decode into memory)

## DrawText

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 40 | 1.9 | 514.4 | 46 | **45** | **20** | 46 | 21 | 6 | 0.02 | 0/0/0 |
| GDI+ | 1 | 40 | 2.8 | 359.5 | 34 | **35** | **12** | 35 | 13 | 0 | 0.00 | 0/0/0 |
| SkiaSharp | 1 | 40 | 1.3 | 769.6 | 42 | **44** | **18** | 44 | 18 | 1 | 0.00 | 0/0/0 |
| SDM new | 4 | 160 | 5.1 | 781.8 | 46 | **51** | **26** | 51 | 26 | 13 | 0.05 | 0/0/0 |
| GDI+ | 4 | 160 | 11.6 | 345.3 | 34 | **41** | **18** | 41 | 18 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 4 | 160 | 3.4 | 1187.8 | 43 | **50** | **24** | 51 | 24 | 1 | 0.00 | 0/0/0 |
| SDM new | 16 | 640 | 18.1 | 885.3 | 46 | **79** | **53** | 79 | 53 | 42 | 0.06 | 1/1/1 |
| GDI+ | 16 | 640 | 45.9 | 348.8 | 34 | **65** | **42** | 65 | 42 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 16 | 640 | 21.5 | 745.5 | 45 | **79** | **50** | 79 | 50 | 3 | 0.00 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 45 / 20 / 6 | 44 / 19 / 6 | 44 / 18 / 6 | 44 / 18 / 3 |
| GDI+ | 1 | 33 / 11 / 0 | 33 / 11 / 0 | 33 / 11 / 0 | 33 / 11 / 0 |
| SkiaSharp | 1 | 42 / 16 / 1 | 42 / 16 / 1 | 40 / 14 / 1 | 40 / 14 / 0 |
| SDM new | 4 | 51 / 26 / 13 | 49 / 24 / 13 | 50 / 23 / 13 | 44 / 18 / 3 |
| GDI+ | 4 | 34 / 11 / 1 | 34 / 11 / 1 | 34 / 11 / 1 | 34 / 11 / 0 |
| SkiaSharp | 4 | 43 / 16 / 1 | 44 / 16 / 1 | 41 / 14 / 1 | 41 / 14 / 0 |
| SDM new | 16 | 79 / 53 / 42 | 78 / 51 / 42 | 78 / 52 / 42 | 50 / 24 / 3 |
| GDI+ | 16 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| SkiaSharp | 16 | 49 / 20 / 3 | 50 / 20 / 3 | 48 / 17 / 3 | 48 / 18 / 0 |

- SDM new: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- GDI+: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- SkiaSharp: new 800x600 SKBitmap + SKCanvas, 26 lines of DrawText

## MapRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 8 | 59.6 | 16.8 | 93 | **104** | **84** | 104 | 84 | 71 | 2.15 | 0/0/0 |
| GDI+ | 1 | 8 | 43.4 | 23.1 | 55 | **66** | **46** | 66 | 46 | 17 | 0.01 | 0/0/0 |
| SkiaSharp | 1 | 8 | 53.7 | 18.6 | 66 | **77** | **52** | 77 | 52 | 17 | 0.01 | 0/0/0 |
| SDM new | 4 | 32 | 164.4 | 24.3 | 105 | **193** | **174** | 193 | 174 | 155 | 3.60 | 1/0/0 |
| GDI+ | 4 | 32 | 247.1 | 16.2 | 63 | **110** | **90** | 110 | 90 | 18 | 0.01 | 0/0/0 |
| SkiaSharp | 4 | 32 | 164.9 | 24.3 | 81 | **126** | **102** | 126 | 102 | 18 | 0.01 | 0/0/0 |
| SDM new | 16 | 128 | 561.6 | 28.5 | 131 | **434** | **415** | 434 | 415 | 397 | 3.80 | 4/3/1 |
| GDI+ | 16 | 128 | 991.5 | 16.1 | 95 | **280** | **262** | 280 | 262 | 22 | 0.02 | 0/0/0 |
| SkiaSharp | 16 | 128 | 693.8 | 23.1 | 129 | **315** | **291** | 315 | 291 | 25 | 0.01 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 104 / 84 / 71 | 48 / 27 / 19 | 48 / 26 / 19 | 33 / 11 / 3 |
| GDI+ | 1 | 54 / 34 / 17 | 54 / 34 / 17 | 55 / 34 / 17 | 40 / 17 / 2 |
| SkiaSharp | 1 | 65 / 41 / 17 | 66 / 41 / 17 | 63 / 38 / 17 | 49 / 22 / 2 |
| SDM new | 4 | 193 / 173 / 128 | 53 / 31 / 24 | 53 / 31 / 24 | 38 / 14 / 8 |
| GDI+ | 4 | 64 / 44 / 18 | 64 / 44 / 18 | 64 / 44 / 18 | 49 / 27 / 2 |
| SkiaSharp | 4 | 80 / 55 / 18 | 80 / 55 / 18 | 77 / 52 / 18 | 63 / 35 / 3 |
| SDM new | 16 | 434 / 415 / 375 | 72 / 50 / 42 | 72 / 50 / 42 | 58 / 33 / 26 |
| GDI+ | 16 | 96 / 77 / 22 | 96 / 77 / 22 | 96 / 77 / 22 | 79 / 58 / 5 |
| SkiaSharp | 16 | 124 / 100 / 25 | 124 / 100 / 25 | 121 / 96 / 25 | 101 / 74 / 6 |

- SDM new: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- GDI+: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- SkiaSharp: new 2000x1500 SKBitmap + SKCanvas, paths filled and stroked

## SvgRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 3 | 531.3 | 1.9 | 82 | **142** | **110** | 142 | 110 | 93 | 23.14 | 1/0/0 |
| Magick | 1 | 3 | 451.6 | 2.2 | 49 | **80** | **54** | 81 | 54 | 2 | 0.10 | 0/0/0 |
| NetVips | 1 | 3 | 891.1 | 1.1 | 50 | **80** | **53** | 80 | 53 | 2 | 0.18 | 0/0/0 |
| SDM new | 4 | 12 | 1640.8 | 2.4 | 82 | **272** | **242** | 272 | 244 | 226 | 24.44 | 3/1/1 |
| Magick | 4 | 12 | 1771.1 | 2.3 | 49 | **85** | **59** | 85 | 59 | 2 | 0.09 | 0/0/0 |
| NetVips | 4 | 12 | 3069.1 | 1.3 | 49 | **167** | **151** | 167 | 151 | 2 | 0.18 | 2/2/2 |
| SDM new | 16 | 48 | 5101.2 | 3.1 | 82 | **606** | **576** | 606 | 580 | 500 | 27.22 | 11/4/4 |
| Magick | 16 | 48 | 7083.2 | 2.3 | 49 | **100** | **74** | 100 | 74 | 6 | 0.11 | 0/0/0 |
| NetVips | 16 | 48 | 12153.7 | 1.3 | 49 | **497** | **513** | 497 | 513 | 5 | 0.27 | 9/9/9 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 142 / 110 / 68 | 141 / 109 / 68 | 140 / 108 / 68 | 136 / 103 / 4 |
| Magick | 1 | 52 / 25 / 2 | 53 / 26 / 2 | 50 / 23 / 2 | 50 / 23 / 1 |
| NetVips | 1 | 52 / 24 / 2 | 51 / 21 / 2 | 49 / 19 / 2 | 49 / 19 / 1 |
| SDM new | 4 | 271 / 242 / 130 | 269 / 239 / 130 | 269 / 239 / 130 | 242 / 212 / 4 |
| Magick | 4 | 57 / 29 / 2 | 57 / 30 / 2 | 54 / 26 / 2 | 54 / 27 / 1 |
| NetVips | 4 | 58 / 31 / 2 | 59 / 31 / 2 | 54 / 27 / 2 | 54 / 29 / 1 |
| SDM new | 16 | 514 / 481 / 338 | 75 / 40 / 4 | 75 / 41 / 4 | 75 / 41 / 4 |
| Magick | 16 | 79 / 52 / 6 | 76 / 47 / 6 | 76 / 47 / 6 | 76 / 47 / 1 |
| NetVips | 16 | 95 / 70 / 5 | 66 / 40 / 5 | 66 / 41 / 5 | 67 / 42 / 1 |

- SDM new: SvgDocument.Load of samples/svg/4-stress.svg and Render onto a new bitmap of its size
- Magick: new MagickImage(svg bytes, format Svg): rasterized by Magick.NET's built-in SVG support
- NetVips: Image.NewFromBuffer(svg).CopyMemory() (libvips svgload)

