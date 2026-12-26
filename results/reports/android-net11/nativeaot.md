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
runtime: .NET 11.0.1 (NativeAOT), RID android-x64, dynamic code supported False
build: BenchConfig=nativeaot Configuration=Release TargetFramework=net11.0-android UseMonoRuntime= RunAOTCompilation=false AndroidEnableProfiledAot= EnableLLVM= PublishTrimmed=true TrimMode=full UseInterpreter= PublishReadyToRun= PublishAot=true
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); Sse41 True, Avx2 False, AdvSimd False
gc: server False, latency NoGCRegion
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net11.0-android RuntimeIdentifier=android-x64 UseMonoRuntime= RunAOTCompilation=false AndroidEnableProfiledAot= EnableLLVM= PublishTrimmed=true TrimMode=full UseInterpreter= PublishReadyToRun= PublishAot=true
dotnet:   SDK 11.0.101
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 80.9 ms (0.22x) | 369 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 14.8 ms (0.59x) | 25.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.0 ms (0.67x) | 16.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 12.4 ms (0.65x) | 18.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 19.1 ms (0.48x) | 39.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 12.4 ms (0.66x) | 18.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 14.4 ms (0.64x) | 22.7 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 96.9 ms (0.50x) | 194 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 71.2 ms (0.59x) | 120 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 79.3 ms (0.55x) | 144 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 200 ms (0.54x) | 372 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 137 ms (0.60x) | 230 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 161 ms (0.57x) | 281 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 23.4 ms (0.56x) | 41.9 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.0 ms (0.68x) | 26.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.0 ms (0.64x) | 31.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.8 ms (0.57x) | 6.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.3 ms (0.67x) | 3.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.7 ms (0.65x) | 4.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 16.7 ms (0.57x) | 29.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.0 ms (0.67x) | 16.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 12.7 ms (0.66x) | 19.3 ms |
| JpegDecode | - | 188 ms (0.65x) | 289 ms |
| FillPolygon | Case=all-states | 20.0 ms (0.93x) | 21.5 ms |
| FillPolygon | Case=mississippi | 378 us (1.22x) | 309 us |
| FillPolygon | Case=utah | 380 us (1.35x) | 282 us |
| DrawText | Case=Decorated | 454 us (1.53x) | 297 us |
| DrawText | Case=Outlined | 18.0 ms (2.05x) | 8.8 ms |
| DrawText | Case=Plain | 415 us (1.68x) | 247 us |
| DrawText | Case=RepeatedGlyphs | 418 us (1.70x) | 246 us |
| DrawShapes | Case=DrawBeziers | 5.7 ms (1.76x) | 3.3 ms |
| DrawShapes | Case=DrawPolygon | 963 us (1.20x) | 801 us |
| DrawShapes | Case=EllipseStressTest | 11.6 ms (2.07x) | 5.6 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.1 ms (1.51x) | 2.0 ms |
| DrawShapes | Case=FillRectangle | 580 us (0.89x) | 653 us |
| DrawShapes | Case=FillWithPattern | 217 us (0.72x) | 303 us |
| MapRender | - | 17.9 ms (0.73x) | 24.4 ms |
| ComplexVector | - | 122 ms |  |
| Processing | Case=Crop | 263 us (0.25x) | 1.0 ms |
| Processing | Case=Resize | 4.5 ms (1.05x) | 4.3 ms |
| Processing | Case=Rotate | 14.1 ms (0.59x) | 24.1 ms |
| Processing | Case=Skew | 12.9 ms (0.61x) | 21.1 ms |
| GaussianBlur | - |  | 20.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 4.5 ms (1.81x) | 2.5 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 37.2 ms (0.63x) | 59.4 ms |
| Throughput | Workers=2, Workload=DrawScene | 4.5 ms (1.77x) | 2.6 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 38.5 ms (0.61x) | 63.1 ms |
| Throughput | Workers=4, Workload=DrawScene | 9.3 ms (1.80x) | 5.2 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 76.3 ms (0.62x) | 124 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 80.9 ms | 926 us | 21.2 MB | 0.22 |  |
| - | SkiaSharp | 369 ms | 864 us | 4.1 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 184 ms | 418 us | 4.1 KB | 0.50 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 14.8 ms | 256 us | 4.9 MB | 0.59 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 25.2 ms | 5.2 us | 330 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.0 ms | 257 us | 4.9 MB | 0.67 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 16.5 ms | 69.0 us | 329 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 12.4 ms | 288 us | 4.9 MB | 0.65 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 18.9 ms | 93.9 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 19.1 ms | 295 us | 4.9 MB | 0.48 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 39.3 ms | 68.3 us | 331 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 12.4 ms | 311 us | 4.9 MB | 0.66 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 18.8 ms | 46.2 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 14.4 ms | 272 us | 4.9 MB | 0.64 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 22.7 ms | 79.0 us | 329 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 96.9 ms | 1.3 ms | 30.6 MB | 0.50 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 194 ms | 177 us | 340 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 71.2 ms | 2.0 ms | 30.6 MB | 0.59 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 120 ms | 183 us | 334 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 79.3 ms | 1.2 ms | 30.6 MB | 0.55 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 144 ms | 112 us | 334 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 200 ms | 6.1 ms | 60.2 MB | 0.54 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 372 ms | 513 us | 340 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 137 ms | 1.7 ms | 60.2 MB | 0.60 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 230 ms | 1.3 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 161 ms | 1.6 ms | 60.2 MB | 0.57 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 281 ms | 942 us | 340 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 23.4 ms | 363 us | 8.1 MB | 0.56 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 41.9 ms | 103 us | 331 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.0 ms | 404 us | 8.1 MB | 0.68 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 26.4 ms | 138 us | 330 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.0 ms | 411 us | 8.1 MB | 0.64 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 31.2 ms | 103 us | 330 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.8 ms | 35.6 us | 912.7 KB | 0.57 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.7 ms | 20.3 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.3 ms | 38.9 us | 912.8 KB | 0.67 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.4 ms | 11.4 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.7 ms | 39.4 us | 912.7 KB | 0.65 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.2 ms | 9.6 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 16.7 ms | 247 us | 4.9 MB | 0.57 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 29.4 ms | 140 us | 330 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.0 ms | 281 us | 4.9 MB | 0.67 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 16.4 ms | 30.8 us | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 12.7 ms | 243 us | 4.9 MB | 0.66 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 19.3 ms | 88.7 us | 329 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 188 ms | 1.1 ms | 10.1 MB | 0.65 |  |
| - | SkiaSharp | 289 ms | 825 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 20.0 ms | 72.0 us | 1 B | 0.93 |  |
| Case=all-states | SkiaSharp | 21.5 ms | 105 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 378 us | 645 ns | 0 B | 1.22 |  |
| Case=mississippi | SkiaSharp | 309 us | 1.4 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 380 us | 570 ns | 0 B | 1.35 |  |
| Case=utah | SkiaSharp | 282 us | 1.7 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 454 us | 308 ns | 1.2 KB | 1.53 |  |
| Case=Decorated | SkiaSharp | 297 us | 4.3 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 18.0 ms | 200 us | 2.2 MB | 2.05 |  |
| Case=Outlined | SkiaSharp | 8.8 ms | 31.5 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 415 us | 682 ns | 0 B | 1.68 |  |
| Case=Plain | SkiaSharp | 247 us | 3.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 418 us | 1.5 us | 0 B | 1.70 |  |
| Case=RepeatedGlyphs | SkiaSharp | 246 us | 1.6 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.7 ms | 4.1 us | 0 B | 1.76 |  |
| Case=DrawBeziers | SkiaSharp | 3.3 ms | 4.5 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 963 us | 2.2 us | 0 B | 1.20 |  |
| Case=DrawPolygon | SkiaSharp | 801 us | 5.8 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 11.6 ms | 23.4 us | 0 B | 2.07 |  |
| Case=EllipseStressTest | SkiaSharp | 5.6 ms | 28.9 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.1 ms | 2.4 us | 6.4 KB | 1.51 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.0 ms | 2.5 us | 872 B | 1.00 |  |
| Case=FillRectangle | SDM new | 580 us | 4.6 us | 0 B | 0.89 |  |
| Case=FillRectangle | SkiaSharp | 653 us | 3.2 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 217 us | 1.4 us | 408 B | 0.72 |  |
| Case=FillWithPattern | SkiaSharp | 303 us | 1.0 us | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 17.9 ms | 35.9 us | 57 B | 0.73 |  |
| - | SkiaSharp | 24.4 ms | 37.8 us | 89 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 122 ms | 1.0 ms | 12.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 263 us | 5.9 us | 290 B | 0.25 |  |
| Case=Crop | SkiaSharp | 1.0 ms | 2.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 4.5 ms | 16.4 us | 156.9 KB | 1.05 |  |
| Case=Resize | SkiaSharp | 4.3 ms | 3.9 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 14.1 ms | 209 us | 200.1 KB | 0.59 |  |
| Case=Rotate | SkiaSharp | 24.1 ms | 38.0 us | 273 B | 1.00 |  |
| Case=Skew | SDM new | 12.9 ms | 206 us | 104.2 KB | 0.61 |  |
| Case=Skew | SkiaSharp | 21.1 ms | 10.6 us | 273 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 20.9 ms | 162 us | 377 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 4.5 ms | 8.0 us | 0 B | 1.81 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 2.5 ms | 5.7 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 37.2 ms | 166 us | 370.6 KB | 0.63 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 59.4 ms | 354 us | 2.1 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 4.5 ms | 52.4 us | 20 B | 1.77 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 2.6 ms | 16.0 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 38.5 ms | 295 us | 741.4 KB | 0.61 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 63.1 ms | 1.2 ms | 4.2 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 9.3 ms | 246 us | 40 B | 1.80 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 5.2 ms | 36.0 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 76.3 ms | 921 us | 1.4 MB | 0.62 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 124 ms | 292 us | 10.1 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 222 | 440 | 430 | 1.98x | 1.93x | 0 B | 10 B | 0.55x |  |
| DrawScene | SkiaSharp | 402 | 779 | 775 | 1.94x | 1.93x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 26.9 | 51.9 | 52.4 | 1.93x | 1.95x | 370.6 KB | 370.6 KB | 1.62x |  |
| LoadResizeSave | SkiaSharp | 16.8 | 31.7 | 32.3 | 1.88x | 1.92x | 2.1 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 222 | 440 | 430 | 99% | 48% |
| DrawScene | SkiaSharp | 402 | 779 | 775 | 97% | 48% |
| LoadResizeSave | SDM new | 26.9 | 51.9 | 52.4 | 97% | 49% |
| LoadResizeSave | SkiaSharp | 16.8 | 31.7 | 32.3 | 94% | 48% |
