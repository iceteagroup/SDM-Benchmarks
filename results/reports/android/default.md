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
| LoadResizeSave | - | 575 ms (0.54x) | 1.07 s |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 45.3 ms (1.22x) | 37.1 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 38.4 ms (1.46x) | 26.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 40.1 ms (1.38x) | 29.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 53.6 ms (0.98x) | 54.6 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 39.1 ms (1.34x) | 29.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 46.8 ms (1.38x) | 33.8 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 293 ms (1.08x) | 273 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 239 ms (1.40x) | 171 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 262 ms (1.26x) | 208 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 1.30 s (2.48x) | 525 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 1.56 s (4.81x) | 324 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 1.96 s (4.84x) | 404 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 76.5 ms (1.24x) | 61.6 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 96.9 ms (2.44x) | 39.6 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 95.9 ms (2.02x) | 47.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 16.7 ms (1.76x) | 9.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 14.4 ms (2.71x) | 5.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 13.3 ms (2.03x) | 6.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 47.9 ms (0.77x) | 62.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 36.9 ms (1.50x) | 24.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 39.8 ms (1.37x) | 29.1 ms |
| JpegDecode | - | 1.13 s (2.24x) | 504 ms |
| FillPolygon | Case=all-states | 41.7 ms (1.71x) | 24.4 ms |
| FillPolygon | Case=mississippi | 1.0 ms (3.56x) | 292 us |
| FillPolygon | Case=utah | 1.0 ms (5.05x) | 198 us |
| DrawText | Case=Decorated | 2.1 ms (5.82x) | 365 us |
| DrawText | Case=Outlined | 48.6 ms (4.22x) | 11.5 ms |
| DrawText | Case=Plain | 2.8 ms (10.26x) | 274 us |
| DrawText | Case=RepeatedGlyphs | 2.1 ms (7.85x) | 273 us |
| DrawShapes | Case=DrawBeziers | 19.1 ms (3.99x) | 4.8 ms |
| DrawShapes | Case=DrawPolygon | 3.0 ms (2.63x) | 1.1 ms |
| DrawShapes | Case=EllipseStressTest | 40.6 ms (5.28x) | 7.7 ms |
| DrawShapes | Case=FillPathGradientBrush | 12.6 ms (5.59x) | 2.2 ms |
| DrawShapes | Case=FillRectangle | 2.1 ms (1.97x) | 1.1 ms |
| DrawShapes | Case=FillWithPattern | 689 us (1.54x) | 448 us |
| MapRender | - | 62.3 ms (1.79x) | 34.8 ms |
| ComplexVector | - | 671 ms |  |
| Processing | Case=Crop | 195 us (0.17x) | 1.1 ms |
| Processing | Case=Resize | 34.9 ms (7.17x) | 4.9 ms |
| Processing | Case=Rotate | 74.3 ms (2.25x) | 33.0 ms |
| Processing | Case=Skew | 68.4 ms (2.75x) | 24.9 ms |
| GaussianBlur | - |  | 30.5 ms |
| Throughput | Workers=1, Workload=DrawScene | 24.2 ms (7.41x) | 3.3 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 112 ms (1.41x) | 78.9 ms |
| Throughput | Workers=2, Workload=DrawScene | 24.8 ms (4.88x) | 5.1 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 166 ms (1.29x) | 129 ms |
| Throughput | Workers=4, Workload=DrawScene | 49.3 ms (4.53x) | 10.9 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 326 ms (1.27x) | 256 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 575 ms | 71.1 ms | 685.9 KB | 0.54 |  |
| - | SkiaSharp | 1.07 s | 130 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 540 ms | 44.8 ms | 4.4 KB | 0.50 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 45.3 ms | 960 us | 13.5 KB | 1.22 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 37.1 ms | 634 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 38.4 ms | 2.3 ms | 13.5 KB | 1.46 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 26.2 ms | 922 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 40.1 ms | 1.1 ms | 13.5 KB | 1.38 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 29.1 ms | 512 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 53.6 ms | 1.3 ms | 13.5 KB | 0.98 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 54.6 ms | 174 us | 420 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 39.1 ms | 1.0 ms | 13.5 KB | 1.34 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 29.2 ms | 840 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 46.8 ms | 2.7 ms | 13.5 KB | 1.38 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 33.8 ms | 528 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 293 ms | 5.0 ms | 13.5 KB | 1.08 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 273 ms | 4.1 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 239 ms | 5.2 ms | 20.4 MB | 1.40 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 171 ms | 3.2 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 262 ms | 4.7 ms | 20.4 MB | 1.26 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 208 ms | 3.4 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 1.30 s | 155 ms | 48.6 KB | 2.48 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 525 ms | 8.7 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 1.56 s | 218 ms | 24.1 MB | 4.81 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 324 ms | 4.4 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 1.96 s | 201 ms | 48.6 KB | 4.84 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 404 ms | 4.0 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 76.5 ms | 1.8 ms | 48.5 KB | 1.24 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 61.6 ms | 1.2 ms | 420 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 96.9 ms | 360 us | 48.5 KB | 2.44 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 39.6 ms | 101 us | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 95.9 ms | 12.7 ms | 48.5 KB | 2.02 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 47.3 ms | 957 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 16.7 ms | 823 us | 13.5 KB | 1.76 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 9.5 ms | 26.4 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 14.4 ms | 475 us | 13.5 KB | 2.71 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 5.3 ms | 128 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 13.3 ms | 332 us | 13.5 KB | 2.03 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 6.6 ms | 166 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 47.9 ms | 913 us | 13.5 KB | 0.77 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 62.2 ms | 2.4 ms | 420 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 36.9 ms | 577 us | 13.5 KB | 1.50 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 24.6 ms | 148 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 39.8 ms | 1.0 ms | 13.5 KB | 1.37 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 29.1 ms | 659 us | 418 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 1.13 s | 15.9 ms | 104.8 MB | 2.24 |  |
| - | SkiaSharp | 504 ms | 74.6 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 41.7 ms | 1.6 ms | 3 B | 1.71 |  |
| Case=all-states | SkiaSharp | 24.4 ms | 452 us | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 1.0 ms | 40.2 us | 0 B | 3.56 |  |
| Case=mississippi | SkiaSharp | 292 us | 6.6 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 1.0 ms | 7.3 us | 0 B | 5.05 |  |
| Case=utah | SkiaSharp | 198 us | 3.1 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.1 ms | 86.5 us | 1.2 KB | 5.82 |  |
| Case=Decorated | SkiaSharp | 365 us | 8.1 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 48.6 ms | 823 us | 2.3 MB | 4.22 |  |
| Case=Outlined | SkiaSharp | 11.5 ms | 33.2 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 2.8 ms | 144 us | 0 B | 10.26 |  |
| Case=Plain | SkiaSharp | 274 us | 8.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 2.1 ms | 33.2 us | 0 B | 7.85 |  |
| Case=RepeatedGlyphs | SkiaSharp | 273 us | 9.4 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 19.1 ms | 743 us | 246.6 KB | 3.99 |  |
| Case=DrawBeziers | SkiaSharp | 4.8 ms | 183 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 3.0 ms | 38.7 us | 26.4 KB | 2.63 |  |
| Case=DrawPolygon | SkiaSharp | 1.1 ms | 37.6 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 40.6 ms | 1.4 ms | 3 B | 5.28 |  |
| Case=EllipseStressTest | SkiaSharp | 7.7 ms | 219 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 12.6 ms | 417 us | 6.6 KB | 5.59 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.2 ms | 27.8 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 2.1 ms | 108 us | 0 B | 1.97 |  |
| Case=FillRectangle | SkiaSharp | 1.1 ms | 4.5 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 689 us | 2.5 us | 416 B | 1.54 |  |
| Case=FillWithPattern | SkiaSharp | 448 us | 16.5 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 62.3 ms | 1.8 ms | 1.6 MB | 1.79 |  |
| - | SkiaSharp | 34.8 ms | 171 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 671 ms | 6.5 ms | 10.5 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 195 us | 348 ns | 296 B | 0.17 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 4.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 34.9 ms | 861 us | 145.2 KB | 7.17 |  |
| Case=Resize | SkiaSharp | 4.9 ms | 44.7 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 74.3 ms | 614 us | 33.9 KB | 2.25 |  |
| Case=Rotate | SkiaSharp | 33.0 ms | 493 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 68.4 ms | 1.4 ms | 34.0 KB | 2.75 |  |
| Case=Skew | SkiaSharp | 24.9 ms | 321 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 30.5 ms | 1.1 ms | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 24.2 ms | 245 us | 26.5 KB | 7.41 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.3 ms | 5.1 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 112 ms | 1.6 ms | 389.7 KB | 1.41 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 78.9 ms | 1.9 ms | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 24.8 ms | 446 us | 52.9 KB | 4.88 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.1 ms | 54.0 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 166 ms | 11.4 ms | 784.1 KB | 1.29 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 129 ms | 2.4 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 49.3 ms | 430 us | 105.8 KB | 4.53 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 10.9 ms | 603 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 326 ms | 7.5 ms | 1.5 MB | 1.27 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 256 ms | 6.1 ms | 8.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 41.4 | 80.5 | 81.2 | 1.94x | 1.96x | 26.5 KB | 26.5 KB | 0.22x |  |
| DrawScene | SkiaSharp | 307 | 393 | 368 | 1.28x | 1.20x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 9.0 | 12.0 | 12.3 | 1.34x | 1.37x | 389.7 KB | 389.9 KB | 0.79x |  |
| LoadResizeSave | SkiaSharp | 12.7 | 15.6 | 15.6 | 1.23x | 1.23x | 2.2 KB | 2.2 KB | 1.00x |  |
