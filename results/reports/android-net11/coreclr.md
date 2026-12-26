# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   49ced82ab9bdf29e7b4f490d31ed717e64064801
run:      https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52023121987
machine:  Android emulator, not a phone: sdk_gphone64_x86_64 (x86_64, Android 15, API 35), 2 vCPUs, 4 GB, KVM;
          on GitHub ubuntu-24.04, host: Intel(R) Xeon(R) 6975P-C, 4 logical cores
device: Google sdk_gphone64_x86_64 (sdk_gphone64_x86_64, ranchu)
android: Android 15, API 35
abi: x86_64,arm64-v8a; process X64
cpu: Android virtual processor, 2 logical cores
runtime: .NET 11.0.1 (CoreCLR), RID android-x64, dynamic code supported True
build: BenchConfig=coreclr Configuration=Release TargetFramework=net11.0-android UseMonoRuntime= RunAOTCompilation=false AndroidEnableProfiledAot= EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter= PublishReadyToRun=true PublishAot=
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); Sse41 True, Avx2 False, AdvSimd False
gc: server False, latency NoGCRegion
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=coreclr Configuration=Release TargetFramework=net11.0-android RuntimeIdentifier=android-x64 UseMonoRuntime= RunAOTCompilation=false AndroidEnableProfiledAot= EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter= PublishReadyToRun=true PublishAot=
dotnet:   SDK 11.0.101
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 89.4 ms (0.24x) | 380 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 15.0 ms (0.57x) | 26.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.2 ms (0.67x) | 16.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 12.5 ms (0.64x) | 19.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 19.1 ms (0.49x) | 39.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 12.5 ms (0.66x) | 19.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 14.5 ms (0.64x) | 22.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 99.2 ms (0.51x) | 196 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 71.7 ms (0.60x) | 120 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 80.8 ms (0.55x) | 146 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 202 ms (0.52x) | 387 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 144 ms (0.62x) | 233 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 169 ms (0.57x) | 294 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 24.3 ms (0.55x) | 44.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.4 ms (0.69x) | 26.9 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.4 ms (0.61x) | 33.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.8 ms (0.58x) | 6.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.3 ms (0.68x) | 3.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.8 ms (0.66x) | 4.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 16.9 ms (0.56x) | 29.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.2 ms (0.67x) | 16.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 13.0 ms (0.67x) | 19.4 ms |
| JpegDecode | - | 196 ms (0.67x) | 293 ms |
| FillPolygon | Case=all-states | 19.6 ms (0.85x) | 23.0 ms |
| FillPolygon | Case=mississippi | 369 us (1.24x) | 298 us |
| FillPolygon | Case=utah | 379 us (1.39x) | 273 us |
| DrawText | Case=Decorated | 421 us (1.38x) | 305 us |
| DrawText | Case=Outlined | 17.1 ms (1.93x) | 8.9 ms |
| DrawText | Case=Plain | 372 us (1.46x) | 255 us |
| DrawText | Case=RepeatedGlyphs | 364 us (1.44x) | 254 us |
| DrawShapes | Case=DrawBeziers | 5.5 ms (1.70x) | 3.3 ms |
| DrawShapes | Case=DrawPolygon | 949 us (1.18x) | 804 us |
| DrawShapes | Case=EllipseStressTest | 11.4 ms (2.07x) | 5.5 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.0 ms (1.47x) | 2.0 ms |
| DrawShapes | Case=FillRectangle | 549 us (0.86x) | 639 us |
| DrawShapes | Case=FillWithPattern | 218 us (0.71x) | 306 us |
| MapRender | - | 16.9 ms (0.64x) | 26.4 ms |
| ComplexVector | - | 123 ms |  |
| Processing | Case=Crop | 247 us (0.22x) | 1.1 ms |
| Processing | Case=Resize | 5.3 ms (1.22x) | 4.3 ms |
| Processing | Case=Rotate | 17.2 ms (0.63x) | 27.4 ms |
| Processing | Case=Skew | 14.7 ms (0.58x) | 25.6 ms |
| GaussianBlur | - |  | 25.0 ms |
| Throughput | Workers=1, Workload=DrawScene | 4.4 ms (1.76x) | 2.5 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 40.3 ms (0.66x) | 61.0 ms |
| Throughput | Workers=2, Workload=DrawScene | 4.4 ms (1.73x) | 2.6 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 41.2 ms (0.63x) | 65.4 ms |
| Throughput | Workers=4, Workload=DrawScene | 9.3 ms (1.79x) | 5.2 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 83.7 ms (0.66x) | 126 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 89.4 ms | 1.3 ms | 21.2 MB | 0.24 |  |
| - | SkiaSharp | 380 ms | 3.9 ms | 4.1 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 194 ms | 333 us | 4.1 KB | 0.51 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 15.0 ms | 284 us | 4.9 MB | 0.57 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 26.4 ms | 140 us | 338 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.2 ms | 251 us | 4.9 MB | 0.67 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 16.8 ms | 60.0 us | 337 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 12.5 ms | 250 us | 4.9 MB | 0.64 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 19.4 ms | 104 us | 337 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 19.1 ms | 315 us | 4.9 MB | 0.49 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 39.2 ms | 131 us | 339 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 12.5 ms | 276 us | 4.9 MB | 0.66 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 19.1 ms | 126 us | 337 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 14.5 ms | 335 us | 4.9 MB | 0.64 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 22.6 ms | 102 us | 337 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 99.2 ms | 1.2 ms | 30.6 MB | 0.51 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 196 ms | 506 us | 348 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 71.7 ms | 2.3 ms | 30.6 MB | 0.60 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 120 ms | 643 us | 342 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 80.8 ms | 1.3 ms | 30.6 MB | 0.55 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 146 ms | 320 us | 342 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 202 ms | 1.9 ms | 60.2 MB | 0.52 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 387 ms | 1.9 ms | 348 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 144 ms | 1.8 ms | 60.2 MB | 0.62 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 233 ms | 447 us | 348 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 169 ms | 2.0 ms | 60.2 MB | 0.57 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 294 ms | 546 us | 348 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 24.3 ms | 498 us | 8.1 MB | 0.55 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 44.3 ms | 90.8 us | 339 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.4 ms | 483 us | 8.1 MB | 0.69 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 26.9 ms | 71.1 us | 338 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.4 ms | 395 us | 8.1 MB | 0.61 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 33.4 ms | 161 us | 338 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.8 ms | 39.3 us | 912.6 KB | 0.58 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.7 ms | 7.8 us | 336 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.3 ms | 39.7 us | 912.6 KB | 0.68 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.4 ms | 5.7 us | 336 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.8 ms | 42.5 us | 912.6 KB | 0.66 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.3 ms | 12.0 us | 336 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 16.9 ms | 233 us | 4.9 MB | 0.56 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 29.9 ms | 157 us | 338 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.2 ms | 254 us | 4.9 MB | 0.67 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 16.7 ms | 76.6 us | 337 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 13.0 ms | 266 us | 4.9 MB | 0.67 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 19.4 ms | 124 us | 337 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 196 ms | 995 us | 10.1 MB | 0.67 |  |
| - | SkiaSharp | 293 ms | 2.3 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 19.6 ms | 137 us | 1 B | 0.85 |  |
| Case=all-states | SkiaSharp | 23.0 ms | 72.4 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 369 us | 1.8 us | 0 B | 1.24 |  |
| Case=mississippi | SkiaSharp | 298 us | 789 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 379 us | 549 ns | 0 B | 1.39 |  |
| Case=utah | SkiaSharp | 273 us | 713 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 421 us | 6.5 us | 1.2 KB | 1.38 |  |
| Case=Decorated | SkiaSharp | 305 us | 1.6 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 17.1 ms | 169 us | 2.2 MB | 1.93 |  |
| Case=Outlined | SkiaSharp | 8.9 ms | 29.6 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 372 us | 2.0 us | 0 B | 1.46 |  |
| Case=Plain | SkiaSharp | 255 us | 3.0 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 364 us | 1.7 us | 0 B | 1.44 |  |
| Case=RepeatedGlyphs | SkiaSharp | 254 us | 946 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.5 ms | 30.4 us | 0 B | 1.70 |  |
| Case=DrawBeziers | SkiaSharp | 3.3 ms | 17.7 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 949 us | 1.8 us | 0 B | 1.18 |  |
| Case=DrawPolygon | SkiaSharp | 804 us | 5.9 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 11.4 ms | 101 us | 0 B | 2.07 |  |
| Case=EllipseStressTest | SkiaSharp | 5.5 ms | 28.5 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.0 ms | 5.2 us | 6.4 KB | 1.47 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.0 ms | 9.1 us | 864 B | 1.00 |  |
| Case=FillRectangle | SDM new | 549 us | 2.7 us | 0 B | 0.86 |  |
| Case=FillRectangle | SkiaSharp | 639 us | 4.1 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 218 us | 1.1 us | 408 B | 0.71 |  |
| Case=FillWithPattern | SkiaSharp | 306 us | 3.8 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 16.9 ms | 153 us | 57 B | 0.64 |  |
| - | SkiaSharp | 26.4 ms | 222 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 123 ms | 4.5 ms | 12.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 247 us | 3.0 us | 288 B | 0.22 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 5.3 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 5.3 ms | 447 us | 156.9 KB | 1.22 |  |
| Case=Resize | SkiaSharp | 4.3 ms | 8.5 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 17.2 ms | 323 us | 200.1 KB | 0.63 |  |
| Case=Rotate | SkiaSharp | 27.4 ms | 252 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 14.7 ms | 98.5 us | 104.2 KB | 0.58 |  |
| Case=Skew | SkiaSharp | 25.6 ms | 107 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 25.0 ms | 723 us | 369 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 4.4 ms | 49.7 us | 25 B | 1.76 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 2.5 ms | 6.1 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 40.3 ms | 111 us | 370.9 KB | 0.66 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 61.0 ms | 219 us | 2.9 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 4.4 ms | 29.1 us | 19 B | 1.73 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 2.6 ms | 40.8 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 41.2 ms | 267 us | 741.0 KB | 0.63 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 65.4 ms | 4.1 ms | 4.2 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 9.3 ms | 409 us | 42 B | 1.79 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 5.2 ms | 58.5 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 83.7 ms | 988 us | 1.4 MB | 0.66 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 126 ms | 788 us | 9.8 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 226 | 451 | 431 | 2.00x | 1.91x | 25 B | 10 B | 0.56x |  |
| DrawScene | SkiaSharp | 398 | 778 | 772 | 1.96x | 1.94x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 24.8 | 48.5 | 47.8 | 1.95x | 1.92x | 370.9 KB | 370.6 KB | 1.51x |  |
| LoadResizeSave | SkiaSharp | 16.4 | 30.6 | 31.7 | 1.87x | 1.94x | 2.9 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 226 | 451 | 431 | 100% | 48% |
| DrawScene | SkiaSharp | 398 | 778 | 772 | 98% | 49% |
| LoadResizeSave | SDM new | 24.8 | 48.5 | 47.8 | 98% | 48% |
| LoadResizeSave | SkiaSharp | 16.4 | 30.6 | 31.7 | 93% | 48% |
