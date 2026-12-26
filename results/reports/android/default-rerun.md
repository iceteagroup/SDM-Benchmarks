# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   6bf3ad42e76730d577fd77318768f4fa3ae202a6
run:      https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52018127890
machine:  Android emulator, not a phone: sdk_gphone64_x86_64 (x86_64, Android 15, API 35, google_apis system image), 2 vCPUs, 4 GB, KVM;
          on GitHub ubuntu-24.04, host: AMD EPYC 9V74 80-Core Processor, 4 logical cores
device: Google sdk_gphone64_x86_64 (sdk_gphone64_x86_64, ranchu)
android: Android 15, API 35
abi: x86_64,arm64-v8a; process X64
cpu: Android virtual processor, 2 logical cores
runtime: .NET 10.0.16 (Mono), RID android-x64, dynamic code supported True
build: BenchConfig=default Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=true EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
simd: Vector128 accelerated False, Vector256 False, Vector<T> False (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc: server False, latency Batch
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=true EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter=
dotnet:   SDK 11.0.100, net10.0-android
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 220 ms (0.44x) | 501 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 40.3 ms (1.13x) | 35.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 33.2 ms (1.41x) | 23.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 35.9 ms (1.32x) | 27.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 49.4 ms (0.91x) | 54.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 36.2 ms (1.36x) | 26.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 40.1 ms (1.25x) | 32.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 264 ms (0.99x) | 265 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 207 ms (1.27x) | 162 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 229 ms (1.13x) | 203 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 524 ms (1.04x) | 506 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 405 ms (1.31x) | 310 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 464 ms (1.20x) | 386 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 66.7 ms (1.12x) | 59.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 54.5 ms (1.44x) | 37.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 59.4 ms (1.33x) | 44.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 9.7 ms (1.05x) | 9.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 6.7 ms (1.36x) | 4.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 7.6 ms (1.23x) | 6.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 45.0 ms (1.10x) | 40.8 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 34.1 ms (1.45x) | 23.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 37.1 ms (1.35x) | 27.5 ms |
| JpegDecode | - | 971 ms (2.34x) | 415 ms |
| FillPolygon | Case=all-states | 35.4 ms (1.71x) | 20.7 ms |
| FillPolygon | Case=mississippi | 992 us (3.76x) | 264 us |
| FillPolygon | Case=utah | 1.1 ms (5.08x) | 209 us |
| DrawText | Case=Decorated | 2.3 ms (7.00x) | 327 us |
| DrawText | Case=Outlined | 47.7 ms (4.16x) | 11.5 ms |
| DrawText | Case=Plain | 2.1 ms (8.29x) | 252 us |
| DrawText | Case=RepeatedGlyphs | 2.3 ms (8.74x) | 265 us |
| DrawShapes | Case=DrawBeziers | 17.1 ms (3.89x) | 4.4 ms |
| DrawShapes | Case=DrawPolygon | 2.8 ms (2.82x) | 996 us |
| DrawShapes | Case=EllipseStressTest | 37.1 ms (5.28x) | 7.0 ms |
| DrawShapes | Case=FillPathGradientBrush | 10.5 ms (4.43x) | 2.4 ms |
| DrawShapes | Case=FillRectangle | 1.9 ms (2.04x) | 933 us |
| DrawShapes | Case=FillWithPattern | 679 us (1.63x) | 416 us |
| MapRender | - | 51.9 ms (1.62x) | 32.1 ms |
| ComplexVector | - | 573 ms |  |
| Processing | Case=Crop | 202 us (0.19x) | 1.1 ms |
| Processing | Case=Resize | 19.4 ms (3.79x) | 5.1 ms |
| Processing | Case=Rotate | 38.1 ms (1.27x) | 29.9 ms |
| Processing | Case=Skew | 35.0 ms (1.41x) | 24.9 ms |
| GaussianBlur | - |  | 25.5 ms |
| Throughput | Workers=1, Workload=DrawScene | 15.4 ms (4.88x) | 3.2 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 106 ms (1.28x) | 82.4 ms |
| Throughput | Workers=2, Workload=DrawScene | 15.9 ms (4.70x) | 3.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 107 ms (1.12x) | 95.9 ms |
| Throughput | Workers=4, Workload=DrawScene | 31.7 ms (4.80x) | 6.6 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 214 ms (1.21x) | 177 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 220 ms | 1.7 ms | 21.2 MB | 0.44 |  |
| - | SkiaSharp | 501 ms | 2.4 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 233 ms | 429 us | 4.4 KB | 0.47 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 40.3 ms | 486 us | 4.9 MB | 1.13 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 35.7 ms | 87.3 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 33.2 ms | 416 us | 4.9 MB | 1.41 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 23.4 ms | 31.3 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 35.9 ms | 461 us | 4.9 MB | 1.32 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 27.1 ms | 44.2 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 49.4 ms | 343 us | 4.9 MB | 0.91 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 54.1 ms | 108 us | 420 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 36.2 ms | 199 us | 4.9 MB | 1.36 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 26.7 ms | 13.2 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 40.1 ms | 207 us | 4.9 MB | 1.25 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 32.0 ms | 63.7 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 264 ms | 2.1 ms | 30.6 MB | 0.99 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 265 ms | 858 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 207 ms | 1.6 ms | 30.6 MB | 1.27 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 162 ms | 497 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 229 ms | 2.0 ms | 30.6 MB | 1.13 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 203 ms | 3.0 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 524 ms | 1.5 ms | 60.2 MB | 1.04 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 506 ms | 568 us | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 405 ms | 1.1 ms | 60.2 MB | 1.31 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 310 ms | 4.0 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 464 ms | 2.7 ms | 60.2 MB | 1.20 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 386 ms | 1.2 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 66.7 ms | 805 us | 8.1 MB | 1.12 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 59.4 ms | 103 us | 420 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 54.5 ms | 619 us | 8.1 MB | 1.44 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 37.8 ms | 57.8 us | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 59.4 ms | 1.1 ms | 8.1 MB | 1.33 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 44.6 ms | 86.1 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 9.7 ms | 151 us | 913.5 KB | 1.05 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 9.3 ms | 15.4 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 6.7 ms | 61.8 us | 913.5 KB | 1.36 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.9 ms | 3.1 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 7.6 ms | 82.3 us | 913.5 KB | 1.23 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 6.2 ms | 41.4 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 45.0 ms | 661 us | 4.9 MB | 1.10 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 40.8 ms | 84.2 us | 419 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 34.1 ms | 264 us | 4.9 MB | 1.45 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 23.6 ms | 70.9 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 37.1 ms | 313 us | 4.9 MB | 1.35 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 27.5 ms | 55.2 us | 418 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 971 ms | 7.4 ms | 10.1 MB | 2.34 |  |
| - | SkiaSharp | 415 ms | 2.1 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 35.4 ms | 171 us | 2 B | 1.71 |  |
| Case=all-states | SkiaSharp | 20.7 ms | 131 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 992 us | 3.4 us | 0 B | 3.76 |  |
| Case=mississippi | SkiaSharp | 264 us | 1.1 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 1.1 ms | 375 ns | 0 B | 5.08 |  |
| Case=utah | SkiaSharp | 209 us | 698 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.3 ms | 55.4 us | 1.2 KB | 7.00 |  |
| Case=Decorated | SkiaSharp | 327 us | 2.6 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 47.7 ms | 472 us | 2.2 MB | 4.16 |  |
| Case=Outlined | SkiaSharp | 11.5 ms | 28.2 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 2.1 ms | 32.1 us | 0 B | 8.29 |  |
| Case=Plain | SkiaSharp | 252 us | 1.2 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 2.3 ms | 4.1 us | 0 B | 8.74 |  |
| Case=RepeatedGlyphs | SkiaSharp | 265 us | 1.9 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 17.1 ms | 424 us | 1 B | 3.89 |  |
| Case=DrawBeziers | SkiaSharp | 4.4 ms | 9.7 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 2.8 ms | 8.3 us | 0 B | 2.82 |  |
| Case=DrawPolygon | SkiaSharp | 996 us | 4.6 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 37.1 ms | 122 us | 3 B | 5.28 |  |
| Case=EllipseStressTest | SkiaSharp | 7.0 ms | 12.2 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 10.5 ms | 19.6 us | 6.6 KB | 4.43 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 2.0 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.9 ms | 6.5 us | 0 B | 2.04 |  |
| Case=FillRectangle | SkiaSharp | 933 us | 6.1 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 679 us | 6.2 us | 424 B | 1.63 |  |
| Case=FillWithPattern | SkiaSharp | 416 us | 602 ns | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 51.9 ms | 229 us | 68 B | 1.62 |  |
| - | SkiaSharp | 32.1 ms | 35.6 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 573 ms | 2.4 ms | 12.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 202 us | 322 ns | 288 B | 0.19 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 4.8 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 19.4 ms | 304 us | 153.5 KB | 3.79 |  |
| Case=Resize | SkiaSharp | 5.1 ms | 6.0 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 38.1 ms | 729 us | 168.6 KB | 1.27 |  |
| Case=Rotate | SkiaSharp | 29.9 ms | 109 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 35.0 ms | 598 us | 88.6 KB | 1.41 |  |
| Case=Skew | SkiaSharp | 24.9 ms | 166 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 25.5 ms | 161 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 15.4 ms | 102 us | 60 B | 4.88 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.2 ms | 11.7 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 106 ms | 379 us | 375.4 KB | 1.28 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 82.4 ms | 195 us | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 15.9 ms | 223 us | 1 B | 4.70 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.4 ms | 108 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 107 ms | 846 us | 751.1 KB | 1.12 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 95.9 ms | 6.9 ms | 4.4 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 31.7 ms | 330 us | 121 B | 4.80 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.6 ms | 95.0 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 214 ms | 1.5 ms | 1.5 MB | 1.21 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 177 ms | 2.6 ms | 8.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 64.9 | 126 | 126 | 1.94x | 1.94x | 60 B | 30 B | 0.21x |  |
| DrawScene | SkiaSharp | 317 | 593 | 605 | 1.87x | 1.91x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 9.5 | 18.7 | 18.7 | 1.97x | 1.97x | 375.4 KB | 376.3 KB | 0.82x |  |
| LoadResizeSave | SkiaSharp | 12.1 | 20.9 | 22.7 | 1.72x | 1.87x | 2.2 KB | 2.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 64.9 | 126 | 126 | 97% | 49% |
| DrawScene | SkiaSharp | 317 | 593 | 605 | 94% | 48% |
| LoadResizeSave | SDM new | 9.5 | 18.7 | 18.7 | 99% | 49% |
| LoadResizeSave | SkiaSharp | 12.1 | 20.9 | 22.7 | 86% | 47% |
