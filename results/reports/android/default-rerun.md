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
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=true EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
simd:     Vector128 accelerated False, Vector256 False, Vector<T> False (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=true EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
          AOT images: 65 libaot-*.so, 4.4 MB
            lib/x86_64/libaot-BenchCases.Sdm.dll.so 7 KB
            lib/x86_64/libaot-BenchCases.Skia.dll.so 8 KB
            lib/x86_64/libaot-System.Drawing.Managed.dll.so 212 KB
            lib/x86_64/libaot-SkiaSharp.dll.so 33 KB
dotnet:   SDK 10.0.404, net10.0-android, Mono runtime (see device runtime line)
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 219 ms (0.47x) | 467 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 44.0 ms (1.20x) | 36.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 35.6 ms (1.46x) | 24.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 38.7 ms (1.38x) | 28.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 51.8 ms (0.95x) | 54.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 38.4 ms (1.39x) | 27.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 42.4 ms (1.27x) | 33.4 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 284 ms (1.07x) | 265 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 236 ms (1.42x) | 166 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 355 ms (1.72x) | 206 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 572 ms (1.08x) | 530 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 456 ms (1.49x) | 307 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 508 ms (1.31x) | 388 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 71.9 ms (1.19x) | 60.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 58.0 ms (1.07x) | 54.1 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 64.1 ms (1.39x) | 46.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 10.2 ms (1.07x) | 9.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 7.2 ms (1.37x) | 5.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 8.1 ms (1.29x) | 6.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 46.5 ms (1.11x) | 41.8 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 36.4 ms (1.48x) | 24.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 39.0 ms (1.34x) | 29.1 ms |
| JpegDecode | - | 1.08 s (2.21x) | 491 ms |
| FillPolygon | Case=all-states | 38.9 ms (1.67x) | 23.3 ms |
| FillPolygon | Case=mississippi | 994 us (3.55x) | 280 us |
| FillPolygon | Case=utah | 1.0 ms (5.07x) | 200 us |
| DrawText | Case=Decorated | 2.1 ms (5.78x) | 357 us |
| DrawText | Case=Outlined | 47.3 ms (4.16x) | 11.4 ms |
| DrawText | Case=Plain | 1.9 ms (7.01x) | 273 us |
| DrawText | Case=RepeatedGlyphs | 2.1 ms (7.81x) | 269 us |
| DrawShapes | Case=DrawBeziers | 17.7 ms (3.71x) | 4.8 ms |
| DrawShapes | Case=DrawPolygon | 3.0 ms (2.76x) | 1.1 ms |
| DrawShapes | Case=EllipseStressTest | 38.8 ms (5.30x) | 7.3 ms |
| DrawShapes | Case=FillPathGradientBrush | 12.8 ms (5.95x) | 2.2 ms |
| DrawShapes | Case=FillRectangle | 2.0 ms (1.97x) | 1.0 ms |
| DrawShapes | Case=FillWithPattern | 876 us (1.98x) | 442 us |
| MapRender | - | 60.5 ms (1.73x) | 34.9 ms |
| ComplexVector | - | 675 ms |  |
| Processing | Case=Crop | 204 us (0.19x) | 1.1 ms |
| Processing | Case=Resize | 35.6 ms (7.46x) | 4.8 ms |
| Processing | Case=Rotate | 74.4 ms (2.38x) | 31.2 ms |
| Processing | Case=Skew | 69.2 ms (2.88x) | 24.0 ms |
| GaussianBlur | - |  | 29.0 ms |
| Throughput | Workers=1, Workload=DrawScene | 16.6 ms (5.06x) | 3.3 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 112 ms (1.43x) | 78.5 ms |
| Throughput | Workers=2, Workload=DrawScene | 25.3 ms (4.93x) | 5.1 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 164 ms (1.27x) | 129 ms |
| Throughput | Workers=4, Workload=DrawScene | 50.3 ms (4.74x) | 10.6 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 330 ms (1.31x) | 251 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 219 ms | 2.1 ms | 685.9 KB | 0.47 |  |
| - | SkiaSharp | 467 ms | 5.0 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 225 ms | 6.1 ms | 4.4 KB | 0.48 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 44.0 ms | 1.1 ms | 13.5 KB | 1.20 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 36.6 ms | 584 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 35.6 ms | 72.0 us | 13.5 KB | 1.46 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 24.4 ms | 381 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 38.7 ms | 270 us | 13.5 KB | 1.38 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 28.1 ms | 354 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 51.8 ms | 334 us | 13.5 KB | 0.95 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 54.7 ms | 622 us | 420 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 38.4 ms | 396 us | 13.5 KB | 1.39 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 27.7 ms | 379 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 42.4 ms | 492 us | 13.5 KB | 1.27 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 33.4 ms | 428 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 284 ms | 1.5 ms | 13.5 KB | 1.07 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 265 ms | 1.5 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 236 ms | 3.4 ms | 20.4 MB | 1.42 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 166 ms | 2.3 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 355 ms | 7.1 ms | 20.4 MB | 1.72 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 206 ms | 3.4 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 572 ms | 747 us | 40.2 MB | 1.08 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 530 ms | 14.9 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 456 ms | 2.4 ms | 40.2 MB | 1.49 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 307 ms | 2.0 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 508 ms | 742 us | 40.2 MB | 1.31 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 388 ms | 2.7 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 71.9 ms | 923 us | 48.5 KB | 1.19 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 60.3 ms | 514 us | 420 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 58.0 ms | 116 us | 48.5 KB | 1.07 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 54.1 ms | 4.1 ms | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 64.1 ms | 868 us | 48.5 KB | 1.39 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 46.1 ms | 541 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 10.2 ms | 127 us | 13.5 KB | 1.07 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 9.5 ms | 140 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 7.2 ms | 90.0 us | 13.5 KB | 1.37 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 5.2 ms | 121 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 8.1 ms | 112 us | 13.5 KB | 1.29 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 6.3 ms | 71.6 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 46.5 ms | 168 us | 13.5 KB | 1.11 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 41.8 ms | 406 us | 419 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 36.4 ms | 464 us | 13.5 KB | 1.48 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 24.7 ms | 328 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 39.0 ms | 501 us | 13.5 KB | 1.34 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 29.1 ms | 564 us | 418 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 1.08 s | 10.9 ms | 104.8 MB | 2.21 |  |
| - | SkiaSharp | 491 ms | 38.7 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 38.9 ms | 223 us | 3 B | 1.67 |  |
| Case=all-states | SkiaSharp | 23.3 ms | 430 us | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 994 us | 2.5 us | 0 B | 3.55 |  |
| Case=mississippi | SkiaSharp | 280 us | 699 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 1.0 ms | 18.9 us | 0 B | 5.07 |  |
| Case=utah | SkiaSharp | 200 us | 2.9 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.1 ms | 32.4 us | 1.2 KB | 5.78 |  |
| Case=Decorated | SkiaSharp | 357 us | 6.5 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 47.3 ms | 574 us | 2.3 MB | 4.16 |  |
| Case=Outlined | SkiaSharp | 11.4 ms | 39.7 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.9 ms | 44.7 us | 0 B | 7.01 |  |
| Case=Plain | SkiaSharp | 273 us | 6.0 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 2.1 ms | 31.8 us | 0 B | 7.81 |  |
| Case=RepeatedGlyphs | SkiaSharp | 269 us | 4.5 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 17.7 ms | 304 us | 246.6 KB | 3.71 |  |
| Case=DrawBeziers | SkiaSharp | 4.8 ms | 101 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 3.0 ms | 48.9 us | 26.4 KB | 2.76 |  |
| Case=DrawPolygon | SkiaSharp | 1.1 ms | 5.6 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 38.8 ms | 657 us | 3 B | 5.30 |  |
| Case=EllipseStressTest | SkiaSharp | 7.3 ms | 175 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 12.8 ms | 417 us | 6.6 KB | 5.95 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.2 ms | 4.4 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 2.0 ms | 17.3 us | 0 B | 1.97 |  |
| Case=FillRectangle | SkiaSharp | 1.0 ms | 16.1 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 876 us | 69.4 us | 416 B | 1.98 |  |
| Case=FillWithPattern | SkiaSharp | 442 us | 10.2 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 60.5 ms | 731 us | 1.6 MB | 1.73 |  |
| - | SkiaSharp | 34.9 ms | 289 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 675 ms | 5.4 ms | 10.5 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 204 us | 8.0 us | 296 B | 0.19 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 2.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 35.6 ms | 440 us | 145.2 KB | 7.46 |  |
| Case=Resize | SkiaSharp | 4.8 ms | 7.8 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 74.4 ms | 502 us | 33.9 KB | 2.38 |  |
| Case=Rotate | SkiaSharp | 31.2 ms | 106 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 69.2 ms | 865 us | 34.0 KB | 2.88 |  |
| Case=Skew | SkiaSharp | 24.0 ms | 37.6 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 29.0 ms | 573 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 16.6 ms | 367 us | 26.4 KB | 5.06 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.3 ms | 12.1 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 112 ms | 939 us | 389.7 KB | 1.43 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 78.5 ms | 1.2 ms | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 25.3 ms | 518 us | 52.8 KB | 4.93 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.1 ms | 20.9 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 164 ms | 5.2 ms | 780.1 KB | 1.27 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 129 ms | 3.0 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 50.3 ms | 326 us | 105.6 KB | 4.74 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 10.6 ms | 362 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 330 ms | 6.2 ms | 1.5 MB | 1.31 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 251 ms | 2.7 ms | 8.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 60.2 | 79.0 | 79.5 | 1.31x | 1.32x | 26.4 KB | 26.4 KB | 0.21x |  |
| DrawScene | SkiaSharp | 304 | 389 | 377 | 1.28x | 1.24x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 8.9 | 12.2 | 12.1 | 1.37x | 1.36x | 389.7 KB | 389.7 KB | 0.76x |  |
| LoadResizeSave | SkiaSharp | 12.7 | 15.4 | 15.9 | 1.21x | 1.25x | 2.2 KB | 2.2 KB | 1.00x |  |
