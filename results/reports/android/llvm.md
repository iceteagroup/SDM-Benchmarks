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
build:    BenchConfig=llvm Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM=true PublishTrimmed=true TrimMode=partial UseInterpreter=
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=llvm Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM=true PublishTrimmed=true TrimMode=partial UseInterpreter=
          AOT images: 65 libaot-*.so, 22.5 MB
            lib/x86_64/libaot-BenchCases.Sdm.dll.so 91 KB
            lib/x86_64/libaot-BenchCases.Skia.dll.so 145 KB
            lib/x86_64/libaot-System.Drawing.Managed.dll.so 4764 KB
            lib/x86_64/libaot-SkiaSharp.dll.so 184 KB
dotnet:   SDK 10.0.404, net10.0-android, Mono runtime (see device runtime line)
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 121 ms (0.26x) | 472 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 21.1 ms (0.62x) | 34.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 16.5 ms (0.68x) | 24.1 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 18.5 ms (0.67x) | 27.5 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 38.3 ms (0.75x) | 51.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 17.5 ms (0.44x) | 40.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 21.2 ms (0.66x) | 32.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 148 ms (0.58x) | 255 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 113 ms (0.70x) | 162 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 129 ms (0.64x) | 202 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 296 ms (0.60x) | 492 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 215 ms (0.69x) | 310 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 248 ms (0.63x) | 394 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 34.7 ms (0.59x) | 59.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 26.5 ms (0.67x) | 39.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 29.4 ms (0.65x) | 45.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 5.3 ms (0.57x) | 9.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 3.3 ms (0.66x) | 5.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.8 ms (0.62x) | 6.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 22.9 ms (0.58x) | 39.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 16.4 ms (0.67x) | 24.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 18.2 ms (0.66x) | 27.6 ms |
| JpegDecode | - | 504 ms (1.34x) | 378 ms |
| FillPolygon | Case=all-states | 30.4 ms (1.25x) | 24.4 ms |
| FillPolygon | Case=mississippi | 714 us (2.50x) | 285 us |
| FillPolygon | Case=utah | 697 us (3.59x) | 194 us |
| DrawText | Case=Decorated | 1.6 ms (4.59x) | 358 us |
| DrawText | Case=Outlined | 24.7 ms (2.12x) | 11.7 ms |
| DrawText | Case=Plain | 1.0 ms (3.90x) | 258 us |
| DrawText | Case=RepeatedGlyphs | 1.0 ms (3.95x) | 262 us |
| DrawShapes | Case=DrawBeziers | 11.9 ms (2.42x) | 4.9 ms |
| DrawShapes | Case=DrawPolygon | 2.0 ms (1.83x) | 1.1 ms |
| DrawShapes | Case=EllipseStressTest | 24.5 ms (3.28x) | 7.5 ms |
| DrawShapes | Case=FillPathGradientBrush | 4.1 ms (1.82x) | 2.2 ms |
| DrawShapes | Case=FillRectangle | 994 us (1.00x) | 991 us |
| DrawShapes | Case=FillWithPattern | 419 us (0.97x) | 430 us |
| MapRender | - | 42.1 ms (1.16x) | 36.3 ms |
| ComplexVector | - | 253 ms |  |
| Processing | Case=Crop | 136 us (0.12x) | 1.1 ms |
| Processing | Case=Resize | 18.2 ms (3.70x) | 4.9 ms |
| Processing | Case=Rotate | 59.8 ms (1.90x) | 31.4 ms |
| Processing | Case=Skew | 54.7 ms (2.31x) | 23.6 ms |
| GaussianBlur | - |  | 30.8 ms |
| Throughput | Workers=1, Workload=DrawScene | 9.6 ms (2.84x) | 3.4 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 55.0 ms (0.71x) | 77.0 ms |
| Throughput | Workers=2, Workload=DrawScene | 16.3 ms (3.05x) | 5.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 82.7 ms (0.66x) | 126 ms |
| Throughput | Workers=4, Workload=DrawScene | 32.4 ms (3.09x) | 10.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 163 ms (0.65x) | 251 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 121 ms | 1.8 ms | 685.9 KB | 0.26 |  |
| - | SkiaSharp | 472 ms | 5.5 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 228 ms | 5.4 ms | 4.4 KB | 0.48 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 21.1 ms | 336 us | 13.5 KB | 0.62 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 34.2 ms | 40.3 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 16.5 ms | 378 us | 13.5 KB | 0.68 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 24.1 ms | 361 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 18.5 ms | 777 us | 13.5 KB | 0.67 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 27.5 ms | 346 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 38.3 ms | 2.1 ms | 13.5 KB | 0.75 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 51.3 ms | 97.2 us | 420 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 17.5 ms | 102 us | 13.5 KB | 0.44 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 40.1 ms | 1.4 ms | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 21.2 ms | 683 us | 13.5 KB | 0.66 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 32.2 ms | 411 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 148 ms | 1.4 ms | 20.4 MB | 0.58 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 255 ms | 3.0 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 113 ms | 2.1 ms | 20.4 MB | 0.70 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 162 ms | 231 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 129 ms | 2.5 ms | 20.4 MB | 0.64 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 202 ms | 3.3 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 296 ms | 5.4 ms | 40.2 MB | 0.60 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 492 ms | 3.7 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 215 ms | 3.6 ms | 40.2 MB | 0.69 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 310 ms | 3.0 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 248 ms | 4.0 ms | 40.2 MB | 0.63 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 394 ms | 4.6 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 34.7 ms | 483 us | 48.5 KB | 0.59 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 59.2 ms | 1.7 ms | 420 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 26.5 ms | 542 us | 48.5 KB | 0.67 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 39.4 ms | 581 us | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 29.4 ms | 427 us | 48.5 KB | 0.65 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 45.2 ms | 571 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 5.3 ms | 102 us | 13.5 KB | 0.57 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 9.2 ms | 288 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 3.3 ms | 62.5 us | 13.5 KB | 0.66 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 5.0 ms | 12.6 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.8 ms | 5.7 us | 13.5 KB | 0.62 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 6.1 ms | 61.1 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 22.9 ms | 35.3 us | 13.5 KB | 0.58 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 39.6 ms | 570 us | 419 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 16.4 ms | 327 us | 13.5 KB | 0.67 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 24.3 ms | 380 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 18.2 ms | 413 us | 13.5 KB | 0.66 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 27.6 ms | 380 us | 418 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 504 ms | 4.8 ms | 104.8 MB | 1.34 |  |
| - | SkiaSharp | 378 ms | 3.1 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 30.4 ms | 240 us | 2 B | 1.25 |  |
| Case=all-states | SkiaSharp | 24.4 ms | 296 us | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 714 us | 14.7 us | 0 B | 2.50 |  |
| Case=mississippi | SkiaSharp | 285 us | 2.1 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 697 us | 2.8 us | 0 B | 3.59 |  |
| Case=utah | SkiaSharp | 194 us | 890 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 1.6 ms | 20.3 us | 1.2 KB | 4.59 |  |
| Case=Decorated | SkiaSharp | 358 us | 8.8 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 24.7 ms | 467 us | 2.3 MB | 2.12 |  |
| Case=Outlined | SkiaSharp | 11.7 ms | 200 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.0 ms | 25.6 us | 0 B | 3.90 |  |
| Case=Plain | SkiaSharp | 258 us | 1.0 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 1.0 ms | 18.5 us | 0 B | 3.95 |  |
| Case=RepeatedGlyphs | SkiaSharp | 262 us | 6.1 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 11.9 ms | 90.7 us | 246.6 KB | 2.42 |  |
| Case=DrawBeziers | SkiaSharp | 4.9 ms | 93.0 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 2.0 ms | 39.0 us | 26.4 KB | 1.83 |  |
| Case=DrawPolygon | SkiaSharp | 1.1 ms | 3.0 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 24.5 ms | 106 us | 2 B | 3.28 |  |
| Case=EllipseStressTest | SkiaSharp | 7.5 ms | 208 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 4.1 ms | 89.0 us | 6.6 KB | 1.82 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.2 ms | 45.8 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 994 us | 19.2 us | 0 B | 1.00 |  |
| Case=FillRectangle | SkiaSharp | 991 us | 15.7 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 419 us | 13.2 us | 416 B | 0.97 |  |
| Case=FillWithPattern | SkiaSharp | 430 us | 2.7 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 42.1 ms | 639 us | 1.6 MB | 1.16 |  |
| - | SkiaSharp | 36.3 ms | 609 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 253 ms | 3.2 ms | 10.5 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 136 us | 2.0 us | 296 B | 0.12 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 22.6 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 18.2 ms | 151 us | 145.2 KB | 3.70 |  |
| Case=Resize | SkiaSharp | 4.9 ms | 19.3 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 59.8 ms | 1.4 ms | 33.9 KB | 1.90 |  |
| Case=Rotate | SkiaSharp | 31.4 ms | 444 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 54.7 ms | 1.5 ms | 34.0 KB | 2.31 |  |
| Case=Skew | SkiaSharp | 23.6 ms | 30.3 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 30.8 ms | 288 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 9.6 ms | 134 us | 26.4 KB | 2.84 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.4 ms | 65.6 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 55.0 ms | 315 us | 389.7 KB | 0.71 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 77.0 ms | 1.2 ms | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 16.3 ms | 661 us | 52.9 KB | 3.05 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.4 ms | 150 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 82.7 ms | 2.7 ms | 782.5 KB | 0.66 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 126 ms | 2.3 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 32.4 ms | 728 us | 105.6 KB | 3.09 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 10.5 ms | 104 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 163 ms | 5.4 ms | 1.5 MB | 0.65 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 251 ms | 2.5 ms | 8.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 104 | 122 | 123 | 1.17x | 1.18x | 26.4 KB | 26.4 KB | 0.32x |  |
| DrawScene | SkiaSharp | 297 | 373 | 381 | 1.26x | 1.28x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 18.2 | 24.2 | 24.5 | 1.33x | 1.35x | 389.7 KB | 389.9 KB | 1.54x |  |
| LoadResizeSave | SkiaSharp | 13.0 | 15.9 | 15.9 | 1.23x | 1.23x | 2.2 KB | 2.2 KB | 1.00x |  |
