# Process memory comparison

Edited for macOS: private bytes and the OS peaks are left out, because .NET reports them as 0 there. Peaks are sampled every 10 ms.

```
sdm:      IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-mac.3, an UNRELEASED local build of System.Drawing.Managed commit ec64e050befca41496349eb9ad6280e57028e194; measured with the GPU off
others:   SkiaSharp 4.154.0 (CPU), Magick.NET 15.0.0, NetVips 3.2.0 (libvips 8.18.7), MagicScaler 0.15.0 (failed: its JPEG codec has no macOS build)
machine:  Mac mini (Macmini9,1), Apple M1, 8 CPU cores (4 performance + 4 efficiency), 8-core GPU, 16 GB
os:       macOS 27.2.1 (26B131), Arm64
runtime:  .NET 10.0.5 (every engine)
commit:   a4ba4d331fa809de26f1e53848743d9511d5833a (SDM-Benchmarks)
time:     2026-12-28 09:18:13 to 09:28:09 EST
```

macOS 27.2.1, .NET 10.0.5, 8 logical cores, GC workstation, non-concurrent, 16384 MB available to the GC. One process per library, workload and worker count; MB = 2^20 bytes.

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

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak managed | Managed alloc/op | GC 0/1/2 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 16 | 55.0 | 18.2 | 68 | **175** | 92 | 16.86 | 9/9/9 |
| SkiaSharp | 1 | 16 | 59.6 | 16.8 | 136 | **202** | 1 | 0.02 | 0/0/0 |
| Magick | 1 | 16 | 229.1 | 4.4 | 121 | **214** | 1 | 0.07 | 0/0/0 |
| NetVips | 1 | 16 | 52.8 | 19.0 | 69 | **142** | 1 | 0.02 | 0/0/0 |
| MagicScaler | 1 | failed: DllNotFoundException: Unable to load shared library 'psjpeg' or one of its dependencies (no macOS build) |  |  |  |  |  |  |  |
| SDM new | 4 | 64 | 60.9 | 65.7 | 68 | **745** | 728 | 16.18 | 6/5/5 |
| SkiaSharp | 4 | 64 | 65.7 | 60.9 | 136 | **638** | 1 | 0.01 | 0/0/0 |
| Magick | 4 | 64 | 249.0 | 16.1 | 120 | **507** | 2 | 0.03 | 0/0/0 |
| NetVips | 4 | 64 | 58.3 | 68.6 | 69 | **332** | 1 | 0.02 | 0/0/0 |
| MagicScaler | 4 | failed: DllNotFoundException: Unable to load shared library 'psjpeg' or one of its dependencies (no macOS build) |  |  |  |  |  |  |  |
| SDM new | 16 | 256 | 166.1 | 96.3 | 68 | **1837** | 1949 | 15.81 | 12/11/11 |
| SkiaSharp | 16 | 256 | 184.8 | 86.6 | 136 | **2111** | 3 | 0.01 | 0/0/0 |
| Magick | 16 | 256 | 706.1 | 22.7 | 120 | **1381** | 6 | 0.04 | 1/0/0 |
| NetVips | 16 | 256 | 160.8 | 99.5 | 69 | **947** | 6 | 0.02 | 0/0/0 |
| MagicScaler | 16 | failed: DllNotFoundException: Unable to load shared library 'psjpeg' or one of its dependencies (no macOS build) |  |  |  |  |  |  |  |

Retention (working set / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
| --- | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 151 / 88 | 151 / 88 | 151 / 88 | 97 / 13 |
| SkiaSharp | 1 | 202 / 1 | 202 / 1 | 202 / 1 | 202 / 0 |
| Magick | 1 | 211 / 1 | 211 / 1 | 211 / 1 | 211 / 0 |
| NetVips | 1 | 139 / 1 | 139 / 1 | 139 / 1 | 139 / 0 |
| SDM new | 4 | 745 / 728 | 745 / 728 | 745 / 728 | 151 / 31 |
| SkiaSharp | 4 | 638 / 1 | 638 / 1 | 638 / 1 | 638 / 0 |
| Magick | 4 | 501 / 2 | 501 / 2 | 501 / 2 | 501 / 0 |
| NetVips | 4 | 323 / 1 | 323 / 1 | 323 / 1 | 323 / 0 |
| SDM new | 16 | 1131 / 1127 | 1131 / 1127 | 1130 / 1127 | 289 / 43 |
| SkiaSharp | 16 | 1776 / 3 | 1775 / 3 | 1775 / 3 | 1775 / 0 |
| Magick | 16 | 1363 / 4 | 1363 / 5 | 1363 / 5 | 1113 / 0 |
| NetVips | 16 | 920 / 6 | 919 / 6 | 919 / 6 | 919 / 0 |

- SDM new: new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn
- SkiaSharp: SKBitmap.Decode(file), Resize (Mitchell), JPEG q75
- Magick: new MagickImage(file), Resize (Catrom), Strip, JPEG q75; one thread
- NetVips: Image.Thumbnail(file, 150) (shrink-on-load: a reduced decode), JpegsaveBuffer q75; concurrency 1, no operation cache
- MagicScaler: ProcessImage fitting 150x150 (always a reduced decode), JPEG q75

## JpegDecode

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak managed | Managed alloc/op | GC 0/1/2 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 6 | 77.3 | 12.9 | 133 | **205** | 144 | 11.93 | 0/0/0 |
| SkiaSharp | 1 | 6 | 73.0 | 13.7 | 150 | **150** | 4 | 0.02 | 0/0/0 |
| Magick | 1 | 6 | 109.1 | 9.2 | 130 | **132** | 4 | 0.04 | 0/0/0 |
| NetVips | 1 | 6 | 78.3 | 12.8 | 204 | **206** | 4 | 0.03 | 3/3/3 |
| SDM new | 4 | 24 | 83.9 | 47.7 | 133 | **412** | 349 | 11.91 | 3/3/3 |
| SkiaSharp | 4 | 24 | 78.8 | 50.8 | 150 | **392** | 4 | 0.01 | 0/0/0 |
| Magick | 4 | 24 | 117.7 | 34.0 | 130 | **315** | 4 | 0.01 | 0/0/0 |
| NetVips | 4 | 24 | 96.1 | 41.6 | 204 | **616** | 4 | 0.01 | 12/12/12 |
| SDM new | 16 | 96 | 235.7 | 67.9 | 133 | **1255** | 1189 | 11.91 | 6/6/6 |
| SkiaSharp | 16 | 96 | 216.6 | 73.9 | 149 | **1360** | 5 | 0.01 | 0/0/0 |
| Magick | 16 | 96 | 331.5 | 48.3 | 129 | **1045** | 5 | 0.01 | 0/0/0 |
| NetVips | 16 | 96 | 262.0 | 61.1 | 204 | **2283** | 4 | 0.02 | 44/44/44 |

Retention (working set / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
| --- | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 204 / 144 | 204 / 144 | 204 / 144 | 67 / 4 |
| SkiaSharp | 1 | 150 / 4 | 150 / 4 | 150 / 4 | 150 / 4 |
| Magick | 1 | 132 / 4 | 132 / 4 | 132 / 4 | 132 / 4 |
| NetVips | 1 | 206 / 4 | 206 / 4 | 206 / 4 | 206 / 4 |
| SDM new | 4 | 412 / 346 | 412 / 346 | 412 / 346 | 69 / 4 |
| SkiaSharp | 4 | 392 / 4 | 392 / 4 | 392 / 4 | 392 / 4 |
| Magick | 4 | 314 / 4 | 314 / 4 | 314 / 4 | 314 / 4 |
| NetVips | 4 | 616 / 4 | 616 / 4 | 615 / 4 | 615 / 4 |
| SDM new | 16 | 1253 / 1171 | 1253 / 1171 | 1253 / 1171 | 82 / 4 |
| SkiaSharp | 16 | 1360 / 5 | 1360 / 5 | 1360 / 5 | 1360 / 4 |
| Magick | 16 | 1044 / 5 | 1044 / 5 | 1044 / 5 | 1044 / 4 |
| NetVips | 16 | 2282 / 4 | 2282 / 4 | 2281 / 4 | 2282 / 4 |

- SDM new: new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)
- SkiaSharp: SKBitmap.Decode(bytes) of large.jpg
- Magick: new MagickImage(bytes) of large.jpg (Q8)
- NetVips: Image.NewFromBuffer(large.jpg).CopyMemory() (full decode into memory)

## DrawText

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak managed | Managed alloc/op | GC 0/1/2 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 40 | 1.0 | 973.8 | 75 | **77** | 10 | 0.05 | 0/0/0 |
| SkiaSharp | 1 | 40 | 0.4 | 2356.3 | 71 | **72** | 1 | 0.00 | 0/0/0 |
| SDM new | 4 | 160 | 1.2 | 3235.5 | 75 | **84** | 17 | 0.05 | 0/0/0 |
| SkiaSharp | 4 | 160 | 0.7 | 5383.5 | 72 | **79** | 1 | 0.00 | 0/0/0 |
| SDM new | 16 | 640 | 4.0 | 3950.9 | 75 | **108** | 42 | 0.05 | 1/1/1 |
| SkiaSharp | 16 | 640 | 3.6 | 4461.5 | 72 | **123** | 3 | 0.00 | 0/0/0 |

Retention (working set / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
| --- | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 77 / 10 | 78 / 10 | 78 / 10 | 74 / 6 |
| SkiaSharp | 1 | 72 / 1 | 72 / 1 | 72 / 1 | 72 / 0 |
| SDM new | 4 | 84 / 17 | 84 / 17 | 84 / 17 | 74 / 6 |
| SkiaSharp | 4 | 79 / 1 | 79 / 1 | 79 / 1 | 79 / 0 |
| SDM new | 16 | 107 / 42 | 108 / 42 | 108 / 42 | 74 / 3 |
| SkiaSharp | 16 | 122 / 3 | 122 / 3 | 122 / 3 | 122 / 0 |

- SDM new: new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)
- SkiaSharp: new 800x600 SKBitmap + SKCanvas, 26 lines of DrawText

## MapRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak managed | Managed alloc/op | GC 0/1/2 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 8 | 19.0 | 52.6 | 98 | **116** | 56 | 2.22 | 0/0/0 |
| SkiaSharp | 1 | 8 | 23.9 | 41.9 | 105 | **105** | 18 | 0.01 | 0/0/0 |
| SDM new | 4 | 32 | 20.6 | 194.3 | 106 | **174** | 118 | 2.22 | 0/0/0 |
| SkiaSharp | 4 | 32 | 27.7 | 144.4 | 114 | **154** | 21 | 0.00 | 0/0/0 |
| SDM new | 16 | 128 | 61.0 | 262.5 | 137 | **409** | 373 | 2.22 | 1/1/1 |
| SkiaSharp | 16 | 128 | 78.2 | 204.7 | 162 | **358** | 32 | 0.00 | 0/0/0 |

Retention (working set / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
| --- | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 116 / 56 | 116 / 56 | 116 / 56 | 70 / 6 |
| SkiaSharp | 1 | 105 / 18 | 105 / 18 | 105 / 18 | 91 / 3 |
| SDM new | 4 | 174 / 118 | 174 / 118 | 174 / 118 | 78 / 15 |
| SkiaSharp | 4 | 154 / 21 | 154 / 21 | 154 / 21 | 140 / 4 |
| SDM new | 16 | 408 / 373 | 411 / 373 | 411 / 373 | 114 / 52 |
| SkiaSharp | 16 | 358 / 32 | 358 / 32 | 358 / 32 | 344 / 7 |

- SDM new: new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps
- SkiaSharp: new 2000x1500 SKBitmap + SKCanvas, paths filled and stroked

## SvgRender

Work phase (peaks sampled every 10 ms while the workers run):

| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak managed | Managed alloc/op | GC 0/1/2 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 3 | 257.7 | 3.9 | 115 | **171** | 90 | 25.87 | 1/1/1 |
| Magick | 1 | 3 | 206.8 | 4.8 | 113 | **116** | 1 | 0.07 | 0/0/0 |
| NetVips | 1 | 3 | 467.7 | 2.1 | 110 | **112** | 1 | 0.14 | 0/0/0 |
| SDM new | 4 | 12 | 278.3 | 14.4 | 116 | **406** | 350 | 27.11 | 1/1/1 |
| Magick | 4 | 12 | 788.4 | 5.1 | 112 | **119** | 2 | 0.07 | 0/0/0 |
| NetVips | 4 | 12 | 545.6 | 7.3 | 110 | **221** | 1 | 0.06 | 2/2/2 |
| SDM new | 16 | 48 | 754.7 | 21.2 | 116 | **1217** | 1255 | 27.06 | 6/3/2 |
| Magick | 16 | 48 | 3122.1 | 5.1 | 112 | **134** | 6 | 0.10 | 0/0/0 |
| NetVips | 16 | 48 | 1713.3 | 9.3 | 110 | **662** | 3 | 0.09 | 11/11/11 |

Retention (working set / managed heap, MB):

| Library | Workers | Right after the work | After 15 s idle, no GC | After 60 s idle, no GC | After a forced full GC |
| --- | ---: | ---: | ---: | ---: | ---: |
| SDM new | 1 | 162 / 39 | 163 / 39 | 163 / 39 | 143 / 11 |
| Magick | 1 | 115 / 1 | 115 / 1 | 115 / 1 | 115 / 1 |
| NetVips | 1 | 112 / 1 | 112 / 1 | 112 / 1 | 112 / 1 |
| SDM new | 4 | 406 / 350 | 407 / 350 | 407 / 350 | 194 / 27 |
| Magick | 4 | 116 / 2 | 116 / 2 | 116 / 2 | 116 / 1 |
| NetVips | 4 | 221 / 1 | 221 / 1 | 220 / 1 | 220 / 1 |
| SDM new | 16 | 1217 / 1255 | 1218 / 1255 | 1218 / 1255 | 431 / 73 |
| Magick | 16 | 126 / 6 | 126 / 6 | 126 / 6 | 126 / 1 |
| NetVips | 16 | 662 / 2 | 661 / 2 | 660 / 2 | 660 / 1 |

- SDM new: SvgDocument.Load of samples/svg/4-stress.svg and Render onto a new bitmap of its size
- Magick: new MagickImage(svg bytes, format Svg): rasterized by Magick.NET's built-in SVG support
- NetVips: Image.NewFromBuffer(svg).CopyMemory() (libvips svgload)

