# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips and MagicScaler are not counted).

```
commit:   ce8017972dfafb4e1fac34b1aec3e46c492c53bc
machine:  Android emulator, not a phone: sdk_gphone64_x86_64 (x86_64, Android 15, API 35, google_apis system image), 2 vCPUs, 4 GB, KVM; 
          on GitHub ubuntu-latest, host: AMD EPYC 7763 64-Core Processor, 2 logical cores, 7 GB, Ubuntu 26.04.1 LTS
device:   Google sdk_gphone64_x86_64 (sdk_gphone64_x86_64, ranchu)
android:  Android 15, API 35
abi:      x86_64,arm64-v8a; process X64
cpu:      Android virtual processor, 2 logical cores
runtime:  .NET 10.0.15 (Mono), RID android-x64, dynamic code supported True
build:    BenchConfig=fullaot Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
simd:     Vector128 accelerated False, Vector256 False, Vector<T> False (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=fullaot Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
          AOT images: 65 libaot-*.so, 30.2 MB
            lib/x86_64/libaot-BenchCases.Sdm.dll.so 96 KB
            lib/x86_64/libaot-BenchCases.Skia.dll.so 156 KB
            lib/x86_64/libaot-System.Drawing.Managed.dll.so 7558 KB
            lib/x86_64/libaot-SkiaSharp.dll.so 194 KB
dotnet:   SDK 10.0.404, net10.0-android, Mono runtime (see device runtime line)
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 303 ms (0.64x) | 476 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 140 ms (3.63x) | 38.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 130 ms (5.14x) | 25.3 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 132 ms (4.67x) | 28.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 164 ms (2.96x) | 55.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 137 ms (4.74x) | 28.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 147 ms (4.24x) | 34.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 927 ms (3.44x) | 269 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 839 ms (5.10x) | 164 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 870 ms (4.25x) | 205 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 1.81 s (2.88x) | 630 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 1.61 s (5.13x) | 313 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 1.79 s (4.56x) | 394 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 235 ms (2.27x) | 104 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 208 ms (3.16x) | 66.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 217 ms (3.13x) | 69.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 30.8 ms (1.14x) | 27.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 24.7 ms (1.75x) | 14.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 26.9 ms (3.21x) | 8.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 151 ms (3.51x) | 43.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 132 ms (5.22x) | 25.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 137 ms (4.71x) | 29.0 ms |
| JpegDecode | - | 1.36 s (3.37x) | 403 ms |
| FillPolygon | Case=all-states | 41.4 ms (1.75x) | 23.6 ms |
| FillPolygon | Case=mississippi | 1.0 ms (3.44x) | 294 us |
| FillPolygon | Case=utah | 1.0 ms (5.04x) | 204 us |
| DrawText | Case=Decorated | 2.5 ms (6.87x) | 369 us |
| DrawText | Case=Outlined | 51.4 ms (4.30x) | 12.0 ms |
| DrawText | Case=Plain | 2.5 ms (9.24x) | 273 us |
| DrawText | Case=RepeatedGlyphs | 2.6 ms (9.28x) | 279 us |
| DrawShapes | Case=DrawBeziers | 29.8 ms (6.00x) | 5.0 ms |
| DrawShapes | Case=DrawPolygon | 3.3 ms (2.99x) | 1.1 ms |
| DrawShapes | Case=EllipseStressTest | 40.6 ms (5.29x) | 7.7 ms |
| DrawShapes | Case=FillPathGradientBrush | 13.1 ms (5.94x) | 2.2 ms |
| DrawShapes | Case=FillRectangle | 3.1 ms (2.94x) | 1.1 ms |
| DrawShapes | Case=FillWithPattern | 808 us (1.84x) | 438 us |
| MapRender | - | 64.7 ms (1.71x) | 37.8 ms |
| ComplexVector | - | 776 ms |  |
| Processing | Case=Crop | 321 us (0.28x) | 1.2 ms |
| Processing | Case=Resize | 240 ms (48.00x) | 5.0 ms |
| Processing | Case=Rotate | 125 ms (4.06x) | 30.9 ms |
| Processing | Case=Skew | 116 ms (4.80x) | 24.2 ms |
| GaussianBlur | - |  | 30.3 ms |
| Throughput | Workers=1, Workload=DrawScene | 17.9 ms (5.03x) | 3.6 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 214 ms (2.80x) | 76.3 ms |
| Throughput | Workers=2, Workload=DrawScene | 26.9 ms (5.03x) | 5.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 320 ms (2.47x) | 130 ms |
| Throughput | Workers=4, Workload=DrawScene | 56.1 ms (4.90x) | 11.4 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 647 ms (2.57x) | 252 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 303 ms | 4.9 ms | 685.9 KB | 0.64 |  |
| - | SkiaSharp | 476 ms | 11.7 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 234 ms | 6.8 ms | 4.4 KB | 0.49 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 140 ms | 1.7 ms | 13.5 KB | 3.63 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 38.7 ms | 1.0 ms | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 130 ms | 2.7 ms | 13.5 KB | 5.14 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 25.3 ms | 461 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 132 ms | 1.7 ms | 13.5 KB | 4.67 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 28.2 ms | 160 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 164 ms | 2.9 ms | 13.5 KB | 2.96 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 55.4 ms | 760 us | 420 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 137 ms | 2.5 ms | 13.5 KB | 4.74 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 28.9 ms | 612 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 147 ms | 1.9 ms | 13.5 KB | 4.24 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 34.6 ms | 1.2 ms | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 927 ms | 2.5 ms | 13.5 KB | 3.44 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 269 ms | 4.0 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 839 ms | 3.8 ms | 20.4 MB | 5.10 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 164 ms | 2.5 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 870 ms | 2.8 ms | 13.5 KB | 4.25 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 205 ms | 4.0 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 1.81 s | 11.2 ms | 48.6 KB | 2.88 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 630 ms | 35.6 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 1.61 s | 8.4 ms | 24.1 MB | 5.13 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 313 ms | 3.9 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 1.79 s | 102 ms | 48.6 KB | 4.56 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 394 ms | 3.3 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 235 ms | 4.8 ms | 48.5 KB | 2.27 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 104 ms | 2.3 ms | 423 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 208 ms | 3.3 ms | 48.5 KB | 3.16 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 66.0 ms | 2.9 ms | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 217 ms | 2.3 ms | 48.5 KB | 3.13 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 69.2 ms | 3.0 ms | 423 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 30.8 ms | 568 us | 13.5 KB | 1.14 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 27.0 ms | 2.8 ms | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 24.7 ms | 452 us | 13.5 KB | 1.75 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 14.1 ms | 2.8 ms | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 26.9 ms | 671 us | 13.5 KB | 3.21 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 8.4 ms | 1.7 ms | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 151 ms | 2.7 ms | 13.5 KB | 3.51 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 43.1 ms | 1.3 ms | 419 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 132 ms | 1.2 ms | 13.5 KB | 5.22 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 25.3 ms | 489 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 137 ms | 1.3 ms | 13.5 KB | 4.71 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 29.0 ms | 447 us | 418 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 1.36 s | 9.2 ms | 104.8 MB | 3.37 |  |
| - | SkiaSharp | 403 ms | 16.0 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 41.4 ms | 1.1 ms | 3 B | 1.75 |  |
| Case=all-states | SkiaSharp | 23.6 ms | 62.6 us | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 1.0 ms | 9.6 us | 0 B | 3.44 |  |
| Case=mississippi | SkiaSharp | 294 us | 6.1 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 1.0 ms | 39.3 us | 0 B | 5.04 |  |
| Case=utah | SkiaSharp | 204 us | 3.7 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.5 ms | 31.9 us | 1.2 KB | 6.87 |  |
| Case=Decorated | SkiaSharp | 369 us | 8.9 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 51.4 ms | 546 us | 2.4 MB | 4.30 |  |
| Case=Outlined | SkiaSharp | 12.0 ms | 220 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 2.5 ms | 142 us | 0 B | 9.24 |  |
| Case=Plain | SkiaSharp | 273 us | 829 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 2.6 ms | 45.9 us | 0 B | 9.28 |  |
| Case=RepeatedGlyphs | SkiaSharp | 279 us | 1.8 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 29.8 ms | 1.5 ms | 246.6 KB | 6.00 |  |
| Case=DrawBeziers | SkiaSharp | 5.0 ms | 113 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 3.3 ms | 75.4 us | 26.4 KB | 2.99 |  |
| Case=DrawPolygon | SkiaSharp | 1.1 ms | 5.2 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 40.6 ms | 809 us | 3 B | 5.29 |  |
| Case=EllipseStressTest | SkiaSharp | 7.7 ms | 189 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 13.1 ms | 243 us | 6.4 KB | 5.94 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.2 ms | 27.4 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 3.1 ms | 71.8 us | 0 B | 2.94 |  |
| Case=FillRectangle | SkiaSharp | 1.1 ms | 19.3 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 808 us | 1.9 us | 416 B | 1.84 |  |
| Case=FillWithPattern | SkiaSharp | 438 us | 2.6 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 64.7 ms | 581 us | 1.6 MB | 1.71 |  |
| - | SkiaSharp | 37.8 ms | 2.8 ms | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 776 ms | 1.8 ms | 10.5 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 321 us | 3.4 us | 296 B | 0.28 |  |
| Case=Crop | SkiaSharp | 1.2 ms | 34.4 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 240 ms | 77.0 us | 145.2 KB | 48.00 |  |
| Case=Resize | SkiaSharp | 5.0 ms | 47.1 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 125 ms | 1.8 ms | 33.9 KB | 4.06 |  |
| Case=Rotate | SkiaSharp | 30.9 ms | 411 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 116 ms | 1.8 ms | 34.0 KB | 4.80 |  |
| Case=Skew | SkiaSharp | 24.2 ms | 261 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 30.3 ms | 458 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 17.9 ms | 396 us | 26.5 KB | 5.03 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.6 ms | 68.3 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 214 ms | 3.2 ms | 389.7 KB | 2.80 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 76.3 ms | 106 us | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 26.9 ms | 257 us | 52.8 KB | 5.03 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.4 ms | 15.5 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 320 ms | 9.9 ms | 780.1 KB | 2.47 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 130 ms | 3.3 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 56.1 ms | 1.5 ms | 105.8 KB | 4.90 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 11.4 ms | 362 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 647 ms | 17.6 ms | 1.5 MB | 2.57 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 252 ms | 2.9 ms | 8.7 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 55.8 | 74.3 | 71.3 | 1.33x | 1.28x | 26.5 KB | 26.5 KB | 0.20x |  |
| DrawScene | SkiaSharp | 281 | 374 | 349 | 1.33x | 1.24x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 4.7 | 6.2 | 6.2 | 1.34x | 1.32x | 389.7 KB | 389.7 KB | 0.39x |  |
| LoadResizeSave | SkiaSharp | 13.1 | 15.4 | 15.9 | 1.18x | 1.21x | 2.2 KB | 2.2 KB | 1.00x |  |
