# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   6bf3ad42e76730d577fd77318768f4fa3ae202a6
run:      https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52018127890
machine:  Android emulator, not a phone: sdk_gphone64_x86_64 (x86_64, Android 15, API 35, google_apis system image), 2 vCPUs, 4 GB, KVM;
          on GitHub ubuntu-24.04, host: AMD EPYC 9V45 96-Core Processor, 4 logical cores
device: Google sdk_gphone64_x86_64 (sdk_gphone64_x86_64, ranchu)
android: Android 15, API 35
abi: x86_64,arm64-v8a; process X64
cpu: Android virtual processor, 2 logical cores
runtime: .NET 10.0.16 (Mono), RID android-x64, dynamic code supported True
build: BenchConfig=llvm Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM=true PublishTrimmed=true TrimMode=partial UseInterpreter=
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc: server False, latency Batch
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=llvm Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM=true PublishTrimmed=true TrimMode=partial UseInterpreter=
dotnet:   SDK 11.0.100, net10.0-android
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 78.9 ms (0.25x) | 319 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 15.4 ms (0.68x) | 22.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.9 ms (0.90x) | 13.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 12.8 ms (0.78x) | 16.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 20.0 ms (0.57x) | 34.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 13.5 ms (0.84x) | 16.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 14.5 ms (0.71x) | 20.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 101 ms (0.64x) | 159 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 73.2 ms (0.79x) | 92.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 81.7 ms (0.68x) | 121 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 198 ms (0.64x) | 310 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 137 ms (0.77x) | 179 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 159 ms (0.67x) | 238 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 24.9 ms (0.70x) | 35.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.8 ms (0.88x) | 21.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 24.5 ms (0.95x) | 25.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.7 ms (0.66x) | 5.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.4 ms (0.84x) | 2.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.7 ms (0.77x) | 3.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 18.5 ms (0.75x) | 24.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.9 ms (0.89x) | 13.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 13.6 ms (0.86x) | 15.7 ms |
| JpegDecode | - | 266 ms (1.07x) | 248 ms |
| FillPolygon | Case=all-states | 17.1 ms (1.14x) | 15.1 ms |
| FillPolygon | Case=mississippi | 371 us (2.79x) | 133 us |
| FillPolygon | Case=utah | 373 us (3.74x) | 99.8 us |
| DrawText | Case=Decorated | 548 us (2.82x) | 194 us |
| DrawText | Case=Outlined | 14.2 ms (2.01x) | 7.1 ms |
| DrawText | Case=Plain | 494 us (3.29x) | 150 us |
| DrawText | Case=RepeatedGlyphs | 554 us (3.70x) | 150 us |
| DrawShapes | Case=DrawBeziers | 6.3 ms (2.37x) | 2.7 ms |
| DrawShapes | Case=DrawPolygon | 1.0 ms (1.70x) | 593 us |
| DrawShapes | Case=EllipseStressTest | 13.7 ms (3.04x) | 4.5 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.4 ms (1.52x) | 1.6 ms |
| DrawShapes | Case=FillRectangle | 470 us (1.02x) | 462 us |
| DrawShapes | Case=FillWithPattern | 229 us (0.91x) | 251 us |
| MapRender | - | 18.3 ms (0.81x) | 22.5 ms |
| ComplexVector | - | 128 ms |  |
| Processing | Case=Crop | 70.9 us (0.11x) | 645 us |
| Processing | Case=Resize | 5.9 ms (1.79x) | 3.3 ms |
| Processing | Case=Rotate | 16.8 ms (0.77x) | 21.8 ms |
| Processing | Case=Skew | 14.7 ms (0.75x) | 19.7 ms |
| GaussianBlur | - |  | 17.1 ms |
| Throughput | Workers=1, Workload=DrawScene | 5.2 ms (2.75x) | 1.9 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 29.4 ms (0.58x) | 50.8 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.6 ms (2.71x) | 2.1 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 31.5 ms (0.62x) | 51.0 ms |
| Throughput | Workers=4, Workload=DrawScene | 11.7 ms (2.88x) | 4.1 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 61.7 ms (0.60x) | 103 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 78.9 ms | 923 us | 21.2 MB | 0.25 |  |
| - | SkiaSharp | 319 ms | 3.0 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 164 ms | 361 us | 4.4 KB | 0.51 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 15.4 ms | 148 us | 4.9 MB | 0.68 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 22.6 ms | 580 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.9 ms | 215 us | 4.9 MB | 0.90 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 13.2 ms | 54.9 us | 417 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 12.8 ms | 120 us | 4.9 MB | 0.78 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 16.3 ms | 176 us | 417 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 20.0 ms | 732 us | 4.9 MB | 0.57 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 34.8 ms | 678 us | 418 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 13.5 ms | 754 us | 4.9 MB | 0.84 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 16.1 ms | 113 us | 417 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 14.5 ms | 145 us | 4.9 MB | 0.71 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 20.5 ms | 1.4 ms | 417 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 101 ms | 937 us | 30.6 MB | 0.64 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 159 ms | 504 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 73.2 ms | 3.0 ms | 30.6 MB | 0.79 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 92.9 ms | 310 us | 423 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 81.7 ms | 990 us | 30.6 MB | 0.68 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 121 ms | 607 us | 423 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 198 ms | 2.6 ms | 60.2 MB | 0.64 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 310 ms | 2.1 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 137 ms | 1.2 ms | 60.2 MB | 0.77 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 179 ms | 1.4 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 159 ms | 1.4 ms | 60.2 MB | 0.67 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 238 ms | 6.8 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 24.9 ms | 221 us | 8.1 MB | 0.70 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 35.8 ms | 351 us | 418 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.8 ms | 94.5 us | 8.1 MB | 0.88 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 21.4 ms | 126 us | 417 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 24.5 ms | 1.0 ms | 8.1 MB | 0.95 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 25.8 ms | 383 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.7 ms | 40.1 us | 913.5 KB | 0.66 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 5.6 ms | 31.9 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.4 ms | 7.3 us | 913.5 KB | 0.84 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.8 ms | 6.6 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.7 ms | 16.9 us | 913.5 KB | 0.77 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 3.5 ms | 23.8 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 18.5 ms | 800 us | 4.9 MB | 0.75 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 24.6 ms | 249 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.9 ms | 331 us | 4.9 MB | 0.89 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 13.3 ms | 104 us | 417 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 13.6 ms | 154 us | 4.9 MB | 0.86 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 15.7 ms | 98.9 us | 417 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 266 ms | 2.2 ms | 10.1 MB | 1.07 |  |
| - | SkiaSharp | 248 ms | 6.0 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 17.1 ms | 124 us | 1 B | 1.14 |  |
| Case=all-states | SkiaSharp | 15.1 ms | 108 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 371 us | 5.0 us | 0 B | 2.79 |  |
| Case=mississippi | SkiaSharp | 133 us | 932 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 373 us | 5.6 us | 0 B | 3.74 |  |
| Case=utah | SkiaSharp | 99.8 us | 4.6 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 548 us | 3.0 us | 1.2 KB | 2.82 |  |
| Case=Decorated | SkiaSharp | 194 us | 465 ns | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 14.2 ms | 83.5 us | 2.2 MB | 2.01 |  |
| Case=Outlined | SkiaSharp | 7.1 ms | 26.9 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 494 us | 1.2 us | 0 B | 3.29 |  |
| Case=Plain | SkiaSharp | 150 us | 1.6 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 554 us | 8.0 us | 0 B | 3.70 |  |
| Case=RepeatedGlyphs | SkiaSharp | 150 us | 939 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.3 ms | 134 us | 0 B | 2.37 |  |
| Case=DrawBeziers | SkiaSharp | 2.7 ms | 11.4 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.0 ms | 2.9 us | 0 B | 1.70 |  |
| Case=DrawPolygon | SkiaSharp | 593 us | 2.3 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 13.7 ms | 188 us | 1 B | 3.04 |  |
| Case=EllipseStressTest | SkiaSharp | 4.5 ms | 145 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.4 ms | 24.0 us | 6.6 KB | 1.52 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.6 ms | 9.8 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 470 us | 2.4 us | 0 B | 1.02 |  |
| Case=FillRectangle | SkiaSharp | 462 us | 2.8 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 229 us | 575 ns | 424 B | 0.91 |  |
| Case=FillWithPattern | SkiaSharp | 251 us | 2.9 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 18.3 ms | 243 us | 65 B | 0.81 |  |
| - | SkiaSharp | 22.5 ms | 131 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 128 ms | 3.8 ms | 12.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 70.9 us | 425 ns | 288 B | 0.11 |  |
| Case=Crop | SkiaSharp | 645 us | 8.4 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 5.9 ms | 65.8 us | 153.5 KB | 1.79 |  |
| Case=Resize | SkiaSharp | 3.3 ms | 18.6 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 16.8 ms | 284 us | 168.6 KB | 0.77 |  |
| Case=Rotate | SkiaSharp | 21.8 ms | 102 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 14.7 ms | 169 us | 88.6 KB | 0.75 |  |
| Case=Skew | SkiaSharp | 19.7 ms | 110 us | 265 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 17.1 ms | 893 us | 369 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 5.2 ms | 20.6 us | 21 B | 2.75 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 1.9 ms | 19.4 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 29.4 ms | 53.8 us | 375.5 KB | 0.58 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 50.8 ms | 94.9 us | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.6 ms | 93.4 us | 0 B | 2.71 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 2.1 ms | 59.8 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 31.5 ms | 513 us | 750.9 KB | 0.62 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 51.0 ms | 122 us | 4.4 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 11.7 ms | 234 us | 46 B | 2.88 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 4.1 ms | 77.3 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 61.7 ms | 541 us | 1.5 MB | 0.60 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 103 ms | 689 us | 8.8 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 191 | 356 | 341 | 1.87x | 1.79x | 21 B | 11 B | 0.35x |  |
| DrawScene | SkiaSharp | 523 | 968 | 983 | 1.85x | 1.88x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 34.0 | 63.6 | 64.8 | 1.87x | 1.91x | 375.5 KB | 375.8 KB | 1.66x |  |
| LoadResizeSave | SkiaSharp | 19.7 | 39.2 | 39.0 | 1.99x | 1.98x | 2.2 KB | 2.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 191 | 356 | 341 | 94% | 45% |
| DrawScene | SkiaSharp | 523 | 968 | 983 | 92% | 47% |
| LoadResizeSave | SDM new | 34.0 | 63.6 | 64.8 | 93% | 48% |
| LoadResizeSave | SkiaSharp | 19.7 | 39.2 | 39.0 | 100% | 50% |
