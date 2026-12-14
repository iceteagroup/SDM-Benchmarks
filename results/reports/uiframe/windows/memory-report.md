# Process memory comparison

```
commit:  c7b221a6050b9b9358e6b321d6b0191bf6ddb39b
run:     GitHub Actions run 44017352126 (made before the repository moved to iceteagroup)
machine: INTEL(R) XEON(R) PLATINUM 8573C, 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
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
| SDM new | 1 | 16 | 87.4 | 11.4 | 41 | **109** | **83** | 109 | 83 | 73 | 4.36 | 2/2/2 |
| GDI+ | 1 | 16 | 305.4 | 3.3 | 33 | **157** | **131** | 157 | 131 | 1 | 0.06 | 0/0/0 |
| SkiaSharp | 1 | 16 | 156.9 | 6.4 | 38 | **156** | **134** | 158 | 134 | 1 | 0.03 | 0/0/0 |
| Magick | 1 | 16 | 369.1 | 2.7 | 38 | **144** | **119** | 144 | 119 | 2 | 0.09 | 0/0/0 |
| NetVips | 1 | 16 | 89.7 | 11.2 | 38 | **96** | **71** | 97 | 71 | 1 | 0.03 | 0/0/0 |
| MagicScaler | 1 | 16 | 156.6 | 6.4 | 45 | **97** | **70** | 97 | 70 | 2 | 0.06 | 0/0/0 |
| SDM new | 4 | 64 | 267.5 | 15.0 | 41 | **270** | **246** | 271 | 246 | 234 | 3.59 | 3/3/3 |
| GDI+ | 4 | 64 | 941.2 | 4.2 | 33 | **355** | **415** | 359 | 415 | 3 | 0.05 | 0/0/0 |
| SkiaSharp | 4 | 64 | 470.0 | 8.5 | 38 | **347** | **443** | 347 | 443 | 2 | 0.03 | 0/0/0 |
| Magick | 4 | 64 | 1250.5 | 3.2 | 38 | **306** | **329** | 307 | 329 | 5 | 0.08 | 0/0/0 |
| NetVips | 4 | 64 | 258.3 | 15.5 | 38 | **252** | **222** | 253 | 222 | 2 | 0.02 | 0/0/0 |
| MagicScaler | 4 | 64 | 456.0 | 8.8 | 45 | **244** | **217** | 244 | 217 | 5 | 0.06 | 0/0/0 |
| SDM new | 16 | 256 | 987.0 | 16.2 | 41 | **1001** | **987** | 1001 | 987 | 940 | 3.82 | 5/4/4 |
| GDI+ | 16 | 256 | 3782.3 | 4.2 | 34 | **898** | **1012** | 900 | 1012 | 14 | 0.05 | 0/0/0 |
| SkiaSharp | 16 | 256 | 1859.2 | 8.6 | 38 | **934** | **1480** | 944 | 1480 | 8 | 0.03 | 0/0/0 |
| Magick | 16 | 256 | 4980.9 | 3.2 | 38 | **868** | **1026** | 870 | 1026 | 23 | 0.09 | 0/0/0 |
| NetVips | 16 | 256 | 1006.1 | 15.9 | 38 | **780** | **735** | 780 | 735 | 9 | 0.03 | 0/0/0 |
| MagicScaler | 16 | 256 | 1767.2 | 9.1 | 45 | **781** | **755** | 781 | 755 | 16 | 0.06 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 109 / 83 / 73 | 38 / 11 / 1 | 38 / 11 / 1 | 34 / 9 / 0 |
| GDI+ | 1 | 34 / 10 / 1 | 34 / 10 / 1 | 34 / 10 / 1 | 34 / 10 / 0 |
| SkiaSharp | 1 | 39 / 15 / 1 | 39 / 15 / 1 | 39 / 15 / 1 | 39 / 15 / 0 |
| Magick | 1 | 41 / 16 / 2 | 40 / 16 / 2 | 40 / 16 / 2 | 40 / 16 / 0 |
| NetVips | 1 | 41 / 19 / 1 | 41 / 19 / 1 | 41 / 19 / 1 | 41 / 19 / 0 |
| MagicScaler | 1 | 46 / 19 / 2 | 46 / 19 / 2 | 46 / 19 / 2 | 46 / 19 / 1 |
| SDM new | 4 | 271 / 246 / 234 | 38 / 12 / 1 | 38 / 11 / 1 | 35 / 8 / 1 |
| GDI+ | 4 | 37 / 13 / 3 | 37 / 13 / 3 | 37 / 13 / 3 | 37 / 13 / 0 |
| SkiaSharp | 4 | 41 / 17 / 2 | 41 / 16 / 2 | 41 / 16 / 2 | 41 / 16 / 0 |
| Magick | 4 | 45 / 20 / 5 | 45 / 20 / 5 | 45 / 20 / 5 | 45 / 20 / 0 |
| NetVips | 4 | 44 / 22 / 2 | 44 / 22 / 2 | 43 / 20 / 2 | 43 / 20 / 0 |
| MagicScaler | 4 | 52 / 24 / 5 | 52 / 24 / 5 | 52 / 24 / 5 | 53 / 25 / 2 |
| SDM new | 16 | 1001 / 986 / 904 | 41 / 14 / 1 | 40 / 14 / 1 | 37 / 11 / 1 |
| GDI+ | 16 | 49 / 25 / 14 | 49 / 25 / 14 | 48 / 25 / 14 | 48 / 26 / 0 |
| SkiaSharp | 16 | 48 / 23 / 8 | 48 / 25 / 8 | 48 / 25 / 8 | 48 / 25 / 0 |
| Magick | 16 | 63 / 40 / 23 | 57 / 40 / 23 | 50 / 40 / 23 | 59 / 40 / 0 |
| NetVips | 16 | 57 / 34 / 9 | 54 / 33 / 9 | 53 / 31 / 9 | 53 / 31 / 0 |
| MagicScaler | 16 | 65 / 38 / 16 | 65 / 38 / 16 | 65 / 38 / 16 | 61 / 33 / 3 |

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
| SDM new | 1 | 6 | 114.4 | 8.7 | 103 | **107** | **83** | 107 | 84 | 73 | 0.15 | 0/0/0 |
| GDI+ | 1 | 6 | 117.6 | 8.5 | 36 | **96** | **74** | 97 | 74 | 4 | 0.03 | 0/0/0 |
| SkiaSharp | 1 | 6 | 200.0 | 5.0 | 40 | **121** | **99** | 121 | 99 | 4 | 0.04 | 0/0/0 |
| Magick | 1 | 6 | 251.4 | 4.0 | 41 | **102** | **79** | 102 | 79 | 5 | 0.05 | 0/0/0 |
| NetVips | 1 | 6 | 170.7 | 5.9 | 41 | **155** | **153** | 167 | 153 | 4 | 0.04 | 3/3/3 |
| SDM new | 4 | 24 | 355.3 | 11.3 | 103 | **314** | **291** | 314 | 291 | 281 | 8.69 | 0/0/0 |
| GDI+ | 4 | 24 | 333.4 | 12.0 | 36 | **263** | **256** | 269 | 256 | 5 | 0.02 | 0/0/0 |
| SkiaSharp | 4 | 24 | 629.6 | 6.4 | 41 | **354** | **340** | 360 | 340 | 5 | 0.03 | 0/0/0 |
| Magick | 4 | 24 | 842.5 | 4.7 | 41 | **280** | **263** | 281 | 263 | 5 | 0.04 | 0/0/0 |
| NetVips | 4 | 24 | 469.8 | 8.5 | 41 | **358** | **558** | 358 | 558 | 4 | 0.03 | 12/12/12 |
| SDM new | 16 | 96 | 1387.3 | 11.5 | 103 | **1328** | **1321** | 1328 | 1321 | 1304 | 12.83 | 1/1/1 |
| GDI+ | 16 | 96 | 1337.0 | 12.0 | 36 | **959** | **984** | 964 | 984 | 6 | 0.02 | 0/0/0 |
| SkiaSharp | 16 | 96 | 2579.7 | 6.2 | 41 | **1298** | **1311** | 1301 | 1311 | 8 | 0.04 | 0/0/0 |
| Magick | 16 | 96 | 3297.9 | 4.9 | 41 | **987** | **997** | 989 | 997 | 9 | 0.05 | 0/0/0 |
| NetVips | 16 | 96 | 1895.6 | 8.4 | 42 | **1265** | **2174** | 1281 | 2174 | 5 | 0.04 | 48/48/48 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 107 / 83 / 73 | 36 / 12 / 4 | 35 / 11 / 4 | 35 / 11 / 4 |
| GDI+ | 1 | 36 / 14 / 4 | 36 / 14 / 4 | 36 / 14 / 4 | 36 / 14 / 4 |
| SkiaSharp | 1 | 41 / 18 / 4 | 41 / 18 / 4 | 41 / 18 / 4 | 41 / 18 / 4 |
| Magick | 1 | 42 / 19 / 5 | 42 / 19 / 5 | 41 / 19 / 5 | 41 / 19 / 4 |
| NetVips | 1 | 42 / 19 / 4 | 41 / 20 / 4 | 41 / 20 / 4 | 41 / 20 / 4 |
| SDM new | 4 | 314 / 291 / 281 | 36 / 11 / 4 | 36 / 11 / 4 | 36 / 12 / 4 |
| GDI+ | 4 | 38 / 15 / 5 | 37 / 15 / 5 | 37 / 15 / 5 | 37 / 15 / 4 |
| SkiaSharp | 4 | 41 / 19 / 5 | 41 / 19 / 5 | 41 / 19 / 5 | 41 / 19 / 4 |
| Magick | 4 | 43 / 20 / 5 | 43 / 20 / 5 | 43 / 20 / 5 | 43 / 20 / 4 |
| NetVips | 4 | 44 / 21 / 4 | 43 / 23 / 4 | 43 / 24 / 4 | 41 / 19 / 4 |
| SDM new | 16 | 1327 / 1321 / 1304 | 37 / 13 / 4 | 37 / 13 / 4 | 37 / 13 / 4 |
| GDI+ | 16 | 40 / 17 / 6 | 40 / 17 / 6 | 40 / 17 / 6 | 40 / 17 / 4 |
| SkiaSharp | 16 | 45 / 22 / 8 | 45 / 22 / 8 | 45 / 22 / 8 | 45 / 22 / 4 |
| Magick | 16 | 48 / 24 / 9 | 48 / 24 / 9 | 48 / 25 / 9 | 48 / 25 / 4 |
| NetVips | 16 | 45 / 24 / 4 | 44 / 22 / 4 | 44 / 22 / 4 | 44 / 23 / 4 |

- SDM new: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- GDI+: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- SkiaSharp: SKBitmap.Decode(bytes) of large.jpg
- Magick: new MagickImage(bytes) of large.jpg (Q8)
- NetVips: Image.NewFromBuffer(large.jpg).CopyMemory() (full decode into memory)

## DrawText

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 40 | 1.2 | 816.7 | 48 | **47** | **21** | 48 | 22 | 6 | 0.02 | 0/0/0 |
| GDI+ | 1 | 40 | 3.0 | 338.9 | 35 | **36** | **13** | 36 | 13 | 0 | 0.00 | 0/0/0 |
| SkiaSharp | 1 | 40 | 1.3 | 749.5 | 40 | **41** | **18** | 41 | 18 | 1 | 0.00 | 0/0/0 |
| SDM new | 4 | 160 | 3.3 | 1224.1 | 48 | **53** | **26** | 53 | 26 | 13 | 0.05 | 0/0/0 |
| GDI+ | 4 | 160 | 12.0 | 333.0 | 35 | **42** | **19** | 42 | 19 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 4 | 160 | 3.0 | 1326.2 | 40 | **48** | **23** | 48 | 23 | 1 | 0.00 | 0/0/0 |
| SDM new | 16 | 640 | 15.2 | 1053.5 | 48 | **81** | **54** | 81 | 54 | 42 | 0.06 | 1/1/1 |
| GDI+ | 16 | 640 | 46.7 | 342.9 | 35 | **65** | **42** | 65 | 42 | 1 | 0.00 | 0/0/0 |
| SkiaSharp | 16 | 640 | 18.6 | 862.3 | 43 | **75** | **48** | 76 | 48 | 3 | 0.00 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 47 / 21 / 6 | 46 / 19 / 6 | 46 / 19 / 6 | 46 / 19 / 3 |
| GDI+ | 1 | 34 / 11 / 0 | 34 / 11 / 0 | 34 / 11 / 0 | 34 / 11 / 0 |
| SkiaSharp | 1 | 39 / 16 / 1 | 39 / 16 / 1 | 39 / 16 / 1 | 39 / 16 / 0 |
| SDM new | 4 | 53 / 26 / 13 | 51 / 25 / 13 | 51 / 24 / 13 | 46 / 18 / 3 |
| GDI+ | 4 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| SkiaSharp | 4 | 40 / 16 / 1 | 40 / 16 / 1 | 40 / 15 / 1 | 40 / 15 / 0 |
| SDM new | 16 | 81 / 54 / 42 | 80 / 53 / 42 | 80 / 52 / 42 | 52 / 24 / 3 |
| GDI+ | 16 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 1 | 35 / 11 / 0 |
| SkiaSharp | 16 | 47 / 19 / 3 | 47 / 19 / 3 | 47 / 19 / 3 | 47 / 19 / 0 |

- SDM new: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- GDI+: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- SkiaSharp: new 800x600 SKBitmap + SKCanvas, 26 lines of DrawText

## MapRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 8 | 58.9 | 17.0 | 95 | **106** | **84** | 106 | 84 | 71 | 2.15 | 0/0/0 |
| GDI+ | 1 | 8 | 47.9 | 20.9 | 55 | **66** | **46** | 66 | 46 | 17 | 0.01 | 0/0/0 |
| SkiaSharp | 1 | 8 | 55.0 | 18.2 | 63 | **74** | **52** | 74 | 52 | 17 | 0.01 | 0/0/0 |
| SDM new | 4 | 32 | 159.0 | 25.2 | 107 | **214** | **193** | 214 | 193 | 178 | 3.74 | 0/0/0 |
| GDI+ | 4 | 32 | 259.8 | 15.4 | 64 | **110** | **90** | 110 | 90 | 18 | 0.01 | 0/0/0 |
| SkiaSharp | 4 | 32 | 156.8 | 25.5 | 79 | **125** | **103** | 125 | 103 | 18 | 0.01 | 0/0/0 |
| SDM new | 16 | 128 | 567.7 | 28.2 | 149 | **432** | **413** | 432 | 413 | 390 | 3.83 | 4/3/1 |
| GDI+ | 16 | 128 | 1026.3 | 15.6 | 95 | **281** | **262** | 281 | 262 | 22 | 0.02 | 0/0/0 |
| SkiaSharp | 16 | 128 | 624.0 | 25.6 | 129 | **316** | **295** | 316 | 295 | 25 | 0.01 | 0/0/0 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 106 / 84 / 71 | 50 / 27 / 19 | 50 / 26 / 19 | 35 / 10 / 3 |
| GDI+ | 1 | 55 / 34 / 17 | 55 / 34 / 17 | 55 / 34 / 17 | 41 / 17 / 2 |
| SkiaSharp | 1 | 63 / 40 / 17 | 63 / 40 / 17 | 63 / 40 / 17 | 48 / 23 / 2 |
| SDM new | 4 | 214 / 193 / 178 | 55 / 32 / 24 | 55 / 32 / 24 | 41 / 15 / 8 |
| GDI+ | 4 | 64 / 44 / 18 | 64 / 44 / 18 | 64 / 44 / 18 | 50 / 27 / 2 |
| SkiaSharp | 4 | 79 / 56 / 18 | 79 / 56 / 18 | 78 / 56 / 18 | 64 / 38 / 3 |
| SDM new | 16 | 432 / 412 / 330 | 74 / 51 / 42 | 74 / 51 / 42 | 60 / 35 / 26 |
| GDI+ | 16 | 97 / 78 / 22 | 97 / 78 / 22 | 97 / 78 / 22 | 80 / 58 / 5 |
| SkiaSharp | 16 | 126 / 104 / 25 | 126 / 104 / 25 | 126 / 104 / 25 | 107 / 82 / 6 |

- SDM new: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- GDI+: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- SkiaSharp: new 2000x1500 SKBitmap + SKCanvas, paths filled and stroked

## SvgRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| SDM new | 1 | 3 | 638.8 | 1.6 | 84 | **145** | **112** | 145 | 112 | 97 | 23.16 | 0/0/0 |
| Magick | 1 | 3 | 442.6 | 2.3 | 47 | **77** | **54** | 78 | 54 | 2 | 0.10 | 0/0/0 |
| NetVips | 1 | 3 | 847.0 | 1.2 | 47 | **77** | **52** | 77 | 52 | 2 | 0.17 | 0/0/0 |
| SDM new | 4 | 12 | 1674.5 | 2.4 | 83 | **273** | **245** | 273 | 247 | 220 | 24.14 | 3/1/1 |
| Magick | 4 | 12 | 1726.1 | 2.3 | 47 | **83** | **59** | 84 | 60 | 2 | 0.09 | 0/0/0 |
| NetVips | 4 | 12 | 2585.1 | 1.5 | 47 | **166** | **151** | 167 | 151 | 2 | 0.14 | 2/2/2 |
| SDM new | 16 | 48 | 5516.3 | 2.9 | 83 | **670** | **648** | 671 | 648 | 623 | 27.13 | 8/4/4 |
| Magick | 16 | 48 | 6743.0 | 2.4 | 47 | **98** | **74** | 98 | 74 | 6 | 0.10 | 0/0/0 |
| NetVips | 16 | 48 | 10332.0 | 1.5 | 47 | **483** | **498** | 485 | 500 | 4 | 0.22 | 9/9/9 |

Retention (working set / private bytes / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
|---|---:|---:|---:|---:|---:|
| SDM new | 1 | 145 / 112 / 97 | 143 / 110 / 97 | 142 / 109 / 97 | 138 / 104 / 4 |
| Magick | 1 | 50 / 24 / 2 | 50 / 25 / 2 | 50 / 25 / 2 | 50 / 25 / 1 |
| NetVips | 1 | 49 / 23 / 2 | 49 / 23 / 2 | 48 / 21 / 2 | 47 / 20 / 1 |
| SDM new | 4 | 273 / 243 / 93 | 270 / 241 / 93 | 270 / 240 / 93 | 258 / 228 / 4 |
| Magick | 4 | 55 / 31 / 2 | 55 / 31 / 2 | 55 / 31 / 2 | 55 / 31 / 1 |
| NetVips | 4 | 55 / 30 / 2 | 55 / 30 / 2 | 51 / 25 / 2 | 51 / 28 / 1 |
| SDM new | 16 | 577 / 545 / 343 | 76 / 43 / 4 | 76 / 40 / 4 | 76 / 40 / 4 |
| Magick | 16 | 76 / 50 / 6 | 76 / 50 / 6 | 76 / 50 / 6 | 76 / 50 / 1 |
| NetVips | 16 | 88 / 65 / 4 | 60 / 33 / 4 | 60 / 33 / 4 | 60 / 36 / 1 |

- SDM new: SvgDocument.Load of samples/svg/4-stress.svg and Render onto a new bitmap of its size
- Magick: new MagickImage(svg bytes, format Svg): rasterized by Magick.NET's built-in SVG support
- NetVips: Image.NewFromBuffer(svg).CopyMemory() (libvips svgload)

