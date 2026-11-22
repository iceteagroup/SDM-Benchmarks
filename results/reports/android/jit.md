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
build:    BenchConfig=jit Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=false AndroidEnableProfiledAot= EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=jit Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=false AndroidEnableProfiledAot= EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
          AOT images: 0 libaot-*.so, 0.0 MB
dotnet:   SDK 10.0.404, net10.0-android, Mono runtime (see device runtime line)
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 228 ms (0.47x) | 487 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 43.5 ms (1.19x) | 36.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 35.9 ms (1.46x) | 24.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 37.5 ms (1.33x) | 28.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 51.3 ms (0.93x) | 55.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 38.0 ms (1.36x) | 27.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 41.9 ms (1.27x) | 33.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 283 ms (1.05x) | 269 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 233 ms (1.42x) | 164 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 255 ms (1.24x) | 205 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 566 ms (0.97x) | 586 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 461 ms (1.42x) | 324 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 504 ms (1.26x) | 400 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 70.2 ms (1.14x) | 61.6 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 58.3 ms (1.45x) | 40.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 62.4 ms (1.33x) | 46.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 10.3 ms (1.09x) | 9.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 7.2 ms (1.41x) | 5.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 8.1 ms (1.28x) | 6.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 46.3 ms (1.12x) | 41.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 35.8 ms (1.43x) | 25.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 38.8 ms (1.36x) | 28.5 ms |
| JpegDecode | - | 1.09 s (2.86x) | 383 ms |
| FillPolygon | Case=all-states | 40.1 ms (1.68x) | 23.9 ms |
| FillPolygon | Case=mississippi | 1.1 ms (3.67x) | 288 us |
| FillPolygon | Case=utah | 1.0 ms (5.13x) | 198 us |
| DrawText | Case=Decorated | 2.0 ms (5.60x) | 353 us |
| DrawText | Case=Outlined | 47.7 ms (4.24x) | 11.3 ms |
| DrawText | Case=Plain | 1.9 ms (7.23x) | 262 us |
| DrawText | Case=RepeatedGlyphs | 2.1 ms (7.75x) | 266 us |
| DrawShapes | Case=DrawBeziers | 18.2 ms (4.08x) | 4.5 ms |
| DrawShapes | Case=DrawPolygon | 3.1 ms (2.85x) | 1.1 ms |
| DrawShapes | Case=EllipseStressTest | 39.1 ms (5.43x) | 7.2 ms |
| DrawShapes | Case=FillPathGradientBrush | 11.9 ms (5.49x) | 2.2 ms |
| DrawShapes | Case=FillRectangle | 1.9 ms (1.97x) | 975 us |
| DrawShapes | Case=FillWithPattern | 709 us (1.64x) | 434 us |
| MapRender | - | 61.5 ms (1.84x) | 33.4 ms |
| ComplexVector | - | 650 ms |  |
| Processing | Case=Crop | 199 us (0.18x) | 1.1 ms |
| Processing | Case=Resize | 33.9 ms (7.01x) | 4.8 ms |
| Processing | Case=Rotate | 74.1 ms (2.32x) | 31.9 ms |
| Processing | Case=Skew | 66.7 ms (2.72x) | 24.5 ms |
| GaussianBlur | - |  | 31.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 16.6 ms (3.29x) | 5.1 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 114 ms (1.45x) | 78.5 ms |
| Throughput | Workers=2, Workload=DrawScene | 24.9 ms (4.85x) | 5.1 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 162 ms (1.27x) | 128 ms |
| Throughput | Workers=4, Workload=DrawScene | 54.2 ms (5.41x) | 10.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 327 ms (1.30x) | 253 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 228 ms | 2.0 ms | 685.9 KB | 0.47 |  |
| - | SkiaSharp | 487 ms | 7.8 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 231 ms | 5.5 ms | 4.4 KB | 0.47 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 43.5 ms | 742 us | 13.5 KB | 1.19 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 36.7 ms | 400 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 35.9 ms | 664 us | 13.5 KB | 1.46 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 24.7 ms | 106 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 37.5 ms | 36.0 us | 13.5 KB | 1.33 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 28.1 ms | 92.9 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 51.3 ms | 671 us | 13.5 KB | 0.93 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 55.1 ms | 264 us | 420 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 38.0 ms | 553 us | 13.5 KB | 1.36 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 27.9 ms | 35.1 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 41.9 ms | 328 us | 13.5 KB | 1.27 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 33.1 ms | 102 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 283 ms | 2.8 ms | 13.5 KB | 1.05 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 269 ms | 4.3 ms | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 233 ms | 3.0 ms | 20.4 MB | 1.42 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 164 ms | 121 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 255 ms | 3.2 ms | 20.4 MB | 1.24 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 205 ms | 2.0 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 566 ms | 3.2 ms | 40.2 MB | 0.97 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 586 ms | 46.8 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 461 ms | 7.5 ms | 40.2 MB | 1.42 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 324 ms | 3.9 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 504 ms | 4.5 ms | 40.2 MB | 1.26 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 400 ms | 3.6 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 70.2 ms | 663 us | 48.5 KB | 1.14 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 61.6 ms | 1.2 ms | 420 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 58.3 ms | 860 us | 48.5 KB | 1.45 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 40.2 ms | 662 us | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 62.4 ms | 425 us | 48.5 KB | 1.33 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 46.8 ms | 679 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 10.3 ms | 140 us | 13.5 KB | 1.09 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 9.4 ms | 98.1 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 7.2 ms | 133 us | 13.5 KB | 1.41 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 5.1 ms | 10.1 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 8.1 ms | 110 us | 13.5 KB | 1.28 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 6.3 ms | 85.4 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 46.3 ms | 399 us | 13.5 KB | 1.12 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 41.4 ms | 98.3 us | 419 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 35.8 ms | 755 us | 13.5 KB | 1.43 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 25.0 ms | 409 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 38.8 ms | 666 us | 13.5 KB | 1.36 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 28.5 ms | 32.5 us | 418 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 1.09 s | 10.4 ms | 104.8 MB | 2.86 |  |
| - | SkiaSharp | 383 ms | 2.4 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 40.1 ms | 566 us | 3 B | 1.68 |  |
| Case=all-states | SkiaSharp | 23.9 ms | 235 us | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 1.1 ms | 26.8 us | 0 B | 3.67 |  |
| Case=mississippi | SkiaSharp | 288 us | 4.6 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 1.0 ms | 23.1 us | 0 B | 5.13 |  |
| Case=utah | SkiaSharp | 198 us | 2.6 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.0 ms | 3.6 us | 1.2 KB | 5.60 |  |
| Case=Decorated | SkiaSharp | 353 us | 7.3 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 47.7 ms | 630 us | 2.3 MB | 4.24 |  |
| Case=Outlined | SkiaSharp | 11.3 ms | 63.2 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.9 ms | 36.0 us | 0 B | 7.23 |  |
| Case=Plain | SkiaSharp | 262 us | 4.9 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 2.1 ms | 32.3 us | 0 B | 7.75 |  |
| Case=RepeatedGlyphs | SkiaSharp | 266 us | 5.5 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 18.2 ms | 266 us | 246.6 KB | 4.08 |  |
| Case=DrawBeziers | SkiaSharp | 4.5 ms | 8.8 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 3.1 ms | 8.8 us | 26.4 KB | 2.85 |  |
| Case=DrawPolygon | SkiaSharp | 1.1 ms | 19.6 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 39.1 ms | 1.0 ms | 3 B | 5.43 |  |
| Case=EllipseStressTest | SkiaSharp | 7.2 ms | 149 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 11.9 ms | 136 us | 6.6 KB | 5.49 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.2 ms | 23.7 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.9 ms | 44.8 us | 0 B | 1.97 |  |
| Case=FillRectangle | SkiaSharp | 975 us | 20.5 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 709 us | 19.2 us | 416 B | 1.64 |  |
| Case=FillWithPattern | SkiaSharp | 434 us | 9.6 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 61.5 ms | 720 us | 1.6 MB | 1.84 |  |
| - | SkiaSharp | 33.4 ms | 338 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 650 ms | 3.5 ms | 10.5 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 199 us | 4.2 us | 296 B | 0.18 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 18.6 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 33.9 ms | 669 us | 145.2 KB | 7.01 |  |
| Case=Resize | SkiaSharp | 4.8 ms | 33.9 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 74.1 ms | 1.4 ms | 33.9 KB | 2.32 |  |
| Case=Rotate | SkiaSharp | 31.9 ms | 370 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 66.7 ms | 924 us | 34.0 KB | 2.72 |  |
| Case=Skew | SkiaSharp | 24.5 ms | 388 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 31.9 ms | 735 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 16.6 ms | 323 us | 26.5 KB | 3.29 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 5.1 ms | 124 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 114 ms | 2.4 ms | 389.7 KB | 1.45 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 78.5 ms | 2.6 ms | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 24.9 ms | 286 us | 52.9 KB | 4.85 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.1 ms | 123 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 162 ms | 4.7 ms | 780.0 KB | 1.27 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 128 ms | 2.7 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 54.2 ms | 3.3 ms | 105.6 KB | 5.41 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 10.0 ms | 109 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 327 ms | 3.5 ms | 1.5 MB | 1.30 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 253 ms | 4.4 ms | 8.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 60.1 | 80.2 | 73.8 | 1.34x | 1.23x | 26.5 KB | 26.4 KB | 0.18x |  |
| DrawScene | SkiaSharp | 197 | 389 | 399 | 1.97x | 2.02x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 8.8 | 12.3 | 12.2 | 1.40x | 1.39x | 389.7 KB | 390.5 KB | 0.77x |  |
| LoadResizeSave | SkiaSharp | 12.7 | 15.6 | 15.8 | 1.23x | 1.24x | 2.2 KB | 2.2 KB | 1.00x |  |
