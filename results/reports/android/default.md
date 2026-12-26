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
| LoadResizeSave | - | 218 ms (0.44x) | 493 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 40.9 ms (1.14x) | 35.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 34.0 ms (1.45x) | 23.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 36.5 ms (1.35x) | 27.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 50.5 ms (0.94x) | 54.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 36.4 ms (1.36x) | 26.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 40.7 ms (1.27x) | 32.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 266 ms (1.00x) | 265 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 212 ms (1.32x) | 161 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 232 ms (1.16x) | 200 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 524 ms (1.03x) | 510 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 410 ms (1.35x) | 305 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 469 ms (1.21x) | 387 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 67.5 ms (1.13x) | 59.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 55.8 ms (1.47x) | 37.9 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 59.9 ms (1.35x) | 44.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 9.7 ms (1.05x) | 9.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 6.8 ms (1.37x) | 4.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 7.6 ms (1.23x) | 6.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 45.2 ms (1.10x) | 41.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 34.9 ms (1.47x) | 23.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 37.2 ms (1.35x) | 27.5 ms |
| JpegDecode | - | 968 ms (2.37x) | 408 ms |
| FillPolygon | Case=all-states | 35.2 ms (1.72x) | 20.5 ms |
| FillPolygon | Case=mississippi | 945 us (3.64x) | 260 us |
| FillPolygon | Case=utah | 958 us (4.64x) | 207 us |
| DrawText | Case=Decorated | 2.1 ms (6.39x) | 324 us |
| DrawText | Case=Outlined | 47.7 ms (4.12x) | 11.6 ms |
| DrawText | Case=Plain | 1.9 ms (7.69x) | 252 us |
| DrawText | Case=RepeatedGlyphs | 2.2 ms (8.53x) | 260 us |
| DrawShapes | Case=DrawBeziers | 17.0 ms (3.28x) | 5.2 ms |
| DrawShapes | Case=DrawPolygon | 2.8 ms (2.75x) | 1.0 ms |
| DrawShapes | Case=EllipseStressTest | 39.5 ms (5.62x) | 7.0 ms |
| DrawShapes | Case=FillPathGradientBrush | 10.6 ms (4.43x) | 2.4 ms |
| DrawShapes | Case=FillRectangle | 1.9 ms (2.07x) | 923 us |
| DrawShapes | Case=FillWithPattern | 696 us (1.58x) | 439 us |
| MapRender | - | 53.7 ms (1.66x) | 32.4 ms |
| ComplexVector | - | 588 ms |  |
| Processing | Case=Crop | 205 us (0.19x) | 1.1 ms |
| Processing | Case=Resize | 19.2 ms (3.71x) | 5.2 ms |
| Processing | Case=Rotate | 39.8 ms (1.33x) | 29.8 ms |
| Processing | Case=Skew | 35.6 ms (1.38x) | 25.8 ms |
| GaussianBlur | - |  | 24.8 ms |
| Throughput | Workers=1, Workload=DrawScene | 15.4 ms (4.78x) | 3.2 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 107 ms (1.27x) | 84.1 ms |
| Throughput | Workers=2, Workload=DrawScene | 16.1 ms (4.54x) | 3.6 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 109 ms (1.26x) | 86.3 ms |
| Throughput | Workers=4, Workload=DrawScene | 32.4 ms (4.97x) | 6.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 217 ms (1.26x) | 172 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 218 ms | 618 us | 21.2 MB | 0.44 |  |
| - | SkiaSharp | 493 ms | 1.6 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 234 ms | 1.1 ms | 4.3 KB | 0.47 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 40.9 ms | 423 us | 4.9 MB | 1.14 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 35.7 ms | 68.7 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 34.0 ms | 406 us | 4.9 MB | 1.45 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 23.6 ms | 92.4 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 36.5 ms | 262 us | 4.9 MB | 1.35 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 27.0 ms | 61.0 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 50.5 ms | 332 us | 4.9 MB | 0.94 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 54.0 ms | 123 us | 420 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 36.4 ms | 284 us | 4.9 MB | 1.36 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 26.8 ms | 62.7 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 40.7 ms | 456 us | 4.9 MB | 1.27 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 32.1 ms | 67.7 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 266 ms | 972 us | 30.6 MB | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 265 ms | 325 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 212 ms | 2.0 ms | 30.6 MB | 1.32 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 161 ms | 375 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 232 ms | 3.4 ms | 30.6 MB | 1.16 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 200 ms | 1.4 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 524 ms | 986 us | 60.2 MB | 1.03 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 510 ms | 923 us | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 410 ms | 1.7 ms | 60.2 MB | 1.35 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 305 ms | 470 us | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 469 ms | 2.5 ms | 60.2 MB | 1.21 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 387 ms | 1.9 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 67.5 ms | 531 us | 8.1 MB | 1.13 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 59.8 ms | 260 us | 420 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 55.8 ms | 677 us | 8.1 MB | 1.47 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 37.9 ms | 539 us | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 59.9 ms | 713 us | 8.1 MB | 1.35 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 44.4 ms | 93.4 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 9.7 ms | 88.1 us | 913.5 KB | 1.05 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 9.3 ms | 21.0 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 6.8 ms | 29.5 us | 913.5 KB | 1.37 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 4.9 ms | 3.7 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 7.6 ms | 89.8 us | 913.5 KB | 1.23 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 6.1 ms | 35.8 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 45.2 ms | 171 us | 4.9 MB | 1.10 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 41.0 ms | 242 us | 419 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 34.9 ms | 405 us | 4.9 MB | 1.47 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 23.7 ms | 219 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 37.2 ms | 341 us | 4.9 MB | 1.35 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 27.5 ms | 44.9 us | 418 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 968 ms | 6.5 ms | 10.1 MB | 2.37 |  |
| - | SkiaSharp | 408 ms | 4.5 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 35.2 ms | 222 us | 2 B | 1.72 |  |
| Case=all-states | SkiaSharp | 20.5 ms | 134 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 945 us | 2.8 us | 0 B | 3.64 |  |
| Case=mississippi | SkiaSharp | 260 us | 536 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 958 us | 6.5 us | 0 B | 4.64 |  |
| Case=utah | SkiaSharp | 207 us | 191 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.1 ms | 4.5 us | 1.2 KB | 6.39 |  |
| Case=Decorated | SkiaSharp | 324 us | 1.0 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 47.7 ms | 511 us | 2.2 MB | 4.12 |  |
| Case=Outlined | SkiaSharp | 11.6 ms | 38.1 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.9 ms | 3.1 us | 0 B | 7.69 |  |
| Case=Plain | SkiaSharp | 252 us | 721 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 2.2 ms | 12.9 us | 0 B | 8.53 |  |
| Case=RepeatedGlyphs | SkiaSharp | 260 us | 281 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 17.0 ms | 211 us | 1 B | 3.28 |  |
| Case=DrawBeziers | SkiaSharp | 5.2 ms | 186 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 2.8 ms | 9.0 us | 0 B | 2.75 |  |
| Case=DrawPolygon | SkiaSharp | 1.0 ms | 9.9 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 39.5 ms | 76.1 us | 3 B | 5.62 |  |
| Case=EllipseStressTest | SkiaSharp | 7.0 ms | 42.5 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 10.6 ms | 19.1 us | 6.6 KB | 4.43 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 4.9 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.9 ms | 7.0 us | 0 B | 2.07 |  |
| Case=FillRectangle | SkiaSharp | 923 us | 2.5 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 696 us | 7.4 us | 424 B | 1.58 |  |
| Case=FillWithPattern | SkiaSharp | 439 us | 1.4 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 53.7 ms | 194 us | 68 B | 1.66 |  |
| - | SkiaSharp | 32.4 ms | 71.7 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 588 ms | 3.1 ms | 12.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 205 us | 967 ns | 288 B | 0.19 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 10.4 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 19.2 ms | 257 us | 153.5 KB | 3.71 |  |
| Case=Resize | SkiaSharp | 5.2 ms | 13.2 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 39.8 ms | 1.1 ms | 168.6 KB | 1.33 |  |
| Case=Rotate | SkiaSharp | 29.8 ms | 52.5 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 35.6 ms | 583 us | 88.6 KB | 1.38 |  |
| Case=Skew | SkiaSharp | 25.8 ms | 365 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 24.8 ms | 416 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 15.4 ms | 47.0 us | 60 B | 4.78 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.2 ms | 33.6 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 107 ms | 649 us | 375.4 KB | 1.27 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 84.1 ms | 449 us | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 16.1 ms | 319 us | 60 B | 4.54 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.6 ms | 239 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 109 ms | 1.3 ms | 751.1 KB | 1.26 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 86.3 ms | 1.0 ms | 4.4 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 32.4 ms | 692 us | 121 B | 4.97 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.5 ms | 172 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 217 ms | 3.3 ms | 1.5 MB | 1.26 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 172 ms | 2.0 ms | 8.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 65.0 | 124 | 123 | 1.91x | 1.90x | 60 B | 30 B | 0.20x |  |
| DrawScene | SkiaSharp | 311 | 563 | 613 | 1.81x | 1.97x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 9.4 | 18.3 | 18.4 | 1.96x | 1.97x | 375.4 KB | 375.4 KB | 0.79x |  |
| LoadResizeSave | SkiaSharp | 11.9 | 23.2 | 23.2 | 1.95x | 1.95x | 2.2 KB | 2.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 65.0 | 124 | 123 | 95% | 47% |
| DrawScene | SkiaSharp | 311 | 563 | 613 | 91% | 49% |
| LoadResizeSave | SDM new | 9.4 | 18.3 | 18.4 | 98% | 49% |
| LoadResizeSave | SkiaSharp | 11.9 | 23.2 | 23.2 | 97% | 49% |
