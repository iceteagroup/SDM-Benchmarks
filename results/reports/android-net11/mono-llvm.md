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
runtime: .NET 10.0.16 (Mono), RID android-x64, dynamic code supported True
build: BenchConfig=llvm Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM=true PublishTrimmed=true TrimMode=partial UseInterpreter= PublishReadyToRun= PublishAot=
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc: server False, latency Batch
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=llvm Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=false EnableLLVM=true PublishTrimmed=true TrimMode=partial UseInterpreter= PublishReadyToRun= PublishAot=
dotnet:   SDK 10.0.405
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 104 ms (0.28x) | 374 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 19.2 ms (0.74x) | 26.0 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 15.6 ms (0.93x) | 16.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 16.6 ms (0.86x) | 19.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 23.3 ms (0.58x) | 40.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 16.4 ms (0.76x) | 21.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 18.3 ms (0.80x) | 23.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 127 ms (0.64x) | 197 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 96.8 ms (0.80x) | 120 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 108 ms (0.72x) | 150 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 253 ms (0.67x) | 377 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 194 ms (0.82x) | 237 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 219 ms (0.75x) | 294 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 31.7 ms (0.72x) | 44.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 25.6 ms (0.94x) | 27.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 28.0 ms (0.85x) | 32.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.7 ms (0.69x) | 6.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 3.2 ms (0.92x) | 3.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.7 ms (0.85x) | 4.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 21.5 ms (0.71x) | 30.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 15.8 ms (0.93x) | 16.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 17.2 ms (0.88x) | 19.5 ms |
| JpegDecode | - | 344 ms (1.17x) | 293 ms |
| FillPolygon | Case=all-states | 25.0 ms (1.23x) | 20.3 ms |
| FillPolygon | Case=mississippi | 618 us (2.06x) | 300 us |
| FillPolygon | Case=utah | 631 us (2.23x) | 282 us |
| DrawText | Case=Decorated | 741 us (2.28x) | 325 us |
| DrawText | Case=Outlined | 17.9 ms (2.05x) | 8.7 ms |
| DrawText | Case=Plain | 687 us (2.59x) | 265 us |
| DrawText | Case=RepeatedGlyphs | 715 us (2.72x) | 262 us |
| DrawShapes | Case=DrawBeziers | 7.5 ms (2.22x) | 3.4 ms |
| DrawShapes | Case=DrawPolygon | 1.4 ms (1.70x) | 802 us |
| DrawShapes | Case=EllipseStressTest | 16.4 ms (2.93x) | 5.6 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.1 ms (1.50x) | 2.1 ms |
| DrawShapes | Case=FillRectangle | 814 us (1.13x) | 723 us |
| DrawShapes | Case=FillWithPattern | 335 us (1.10x) | 305 us |
| MapRender | - | 21.8 ms (0.88x) | 24.6 ms |
| ComplexVector | - | 150 ms |  |
| Processing | Case=Crop | 250 us (0.22x) | 1.1 ms |
| Processing | Case=Resize | 6.8 ms (1.56x) | 4.3 ms |
| Processing | Case=Rotate | 20.7 ms (0.81x) | 25.4 ms |
| Processing | Case=Skew | 18.1 ms (0.82x) | 22.0 ms |
| GaussianBlur | - |  | 23.0 ms |
| Throughput | Workers=1, Workload=DrawScene | 6.4 ms (2.50x) | 2.6 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 38.3 ms (0.64x) | 59.6 ms |
| Throughput | Workers=2, Workload=DrawScene | 6.6 ms (2.48x) | 2.7 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 41.0 ms (0.67x) | 61.5 ms |
| Throughput | Workers=4, Workload=DrawScene | 13.2 ms (2.45x) | 5.4 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 79.2 ms (0.64x) | 124 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 104 ms | 576 us | 21.2 MB | 0.28 |  |
| - | SkiaSharp | 374 ms | 1.6 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 194 ms | 783 us | 4.4 KB | 0.52 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 19.2 ms | 200 us | 4.9 MB | 0.74 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 26.0 ms | 192 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 15.6 ms | 278 us | 4.9 MB | 0.93 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 16.8 ms | 46.6 us | 417 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 16.6 ms | 44.4 us | 4.9 MB | 0.86 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 19.3 ms | 85.6 us | 417 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 23.3 ms | 197 us | 4.9 MB | 0.58 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 40.1 ms | 42.4 us | 419 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 16.4 ms | 37.3 us | 4.9 MB | 0.76 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 21.7 ms | 1.3 ms | 417 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 18.3 ms | 35.9 us | 4.9 MB | 0.80 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.0 ms | 103 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 127 ms | 1.7 ms | 30.6 MB | 0.64 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 197 ms | 245 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 96.8 ms | 1.6 ms | 30.6 MB | 0.80 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 120 ms | 1.4 ms | 423 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 108 ms | 1.4 ms | 30.6 MB | 0.72 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 150 ms | 438 us | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 253 ms | 1.4 ms | 60.2 MB | 0.67 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 377 ms | 621 us | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 194 ms | 1.2 ms | 60.2 MB | 0.82 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 237 ms | 2.9 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 219 ms | 653 us | 60.2 MB | 0.75 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 294 ms | 1.4 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 31.7 ms | 232 us | 8.1 MB | 0.72 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 44.4 ms | 368 us | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 25.6 ms | 237 us | 8.1 MB | 0.94 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 27.3 ms | 47.3 us | 418 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 28.0 ms | 452 us | 8.1 MB | 0.85 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 32.8 ms | 190 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.7 ms | 24.2 us | 913.5 KB | 0.69 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.8 ms | 45.7 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 3.2 ms | 32.3 us | 913.5 KB | 0.92 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.5 ms | 5.3 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.7 ms | 59.3 us | 913.5 KB | 0.85 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.3 ms | 2.2 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 21.5 ms | 176 us | 4.9 MB | 0.71 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 30.3 ms | 33.5 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 15.8 ms | 135 us | 4.9 MB | 0.93 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 16.9 ms | 75.6 us | 417 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 17.2 ms | 171 us | 4.9 MB | 0.88 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 19.5 ms | 36.0 us | 417 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 344 ms | 1.7 ms | 10.1 MB | 1.17 |  |
| - | SkiaSharp | 293 ms | 2.4 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 25.0 ms | 59.8 us | 2 B | 1.23 |  |
| Case=all-states | SkiaSharp | 20.3 ms | 641 us | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 618 us | 1.3 us | 0 B | 2.06 |  |
| Case=mississippi | SkiaSharp | 300 us | 1.9 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 631 us | 3.7 us | 0 B | 2.23 |  |
| Case=utah | SkiaSharp | 282 us | 730 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 741 us | 1.3 us | 1.2 KB | 2.28 |  |
| Case=Decorated | SkiaSharp | 325 us | 1.0 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 17.9 ms | 45.6 us | 2.2 MB | 2.05 |  |
| Case=Outlined | SkiaSharp | 8.7 ms | 6.1 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 687 us | 4.5 us | 0 B | 2.59 |  |
| Case=Plain | SkiaSharp | 265 us | 1.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 715 us | 1.2 us | 0 B | 2.72 |  |
| Case=RepeatedGlyphs | SkiaSharp | 262 us | 692 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 7.5 ms | 3.9 us | 0 B | 2.22 |  |
| Case=DrawBeziers | SkiaSharp | 3.4 ms | 3.1 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.4 ms | 1.9 us | 0 B | 1.70 |  |
| Case=DrawPolygon | SkiaSharp | 802 us | 3.6 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 16.4 ms | 30.3 us | 1 B | 2.93 |  |
| Case=EllipseStressTest | SkiaSharp | 5.6 ms | 36.0 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.1 ms | 7.0 us | 6.6 KB | 1.50 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.1 ms | 1.2 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 814 us | 1.6 us | 0 B | 1.13 |  |
| Case=FillRectangle | SkiaSharp | 723 us | 1.2 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 335 us | 763 ns | 424 B | 1.10 |  |
| Case=FillWithPattern | SkiaSharp | 305 us | 721 ns | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 21.8 ms | 34.4 us | 66 B | 0.88 |  |
| - | SkiaSharp | 24.6 ms | 97.7 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 150 ms | 1.7 ms | 12.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 250 us | 785 ns | 288 B | 0.22 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 4.6 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 6.8 ms | 49.3 us | 153.5 KB | 1.56 |  |
| Case=Resize | SkiaSharp | 4.3 ms | 3.5 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 20.7 ms | 304 us | 168.6 KB | 0.81 |  |
| Case=Rotate | SkiaSharp | 25.4 ms | 50.1 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 18.1 ms | 18.8 us | 88.6 KB | 0.82 |  |
| Case=Skew | SkiaSharp | 22.0 ms | 110 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 23.0 ms | 569 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 6.4 ms | 74.7 us | 26 B | 2.50 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 2.6 ms | 10.6 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 38.3 ms | 25.0 us | 375.5 KB | 0.64 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 59.6 ms | 51.4 us | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 6.6 ms | 116 us | 0 B | 2.48 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 2.7 ms | 6.0 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 41.0 ms | 1.4 ms | 750.9 KB | 0.67 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 61.5 ms | 317 us | 4.3 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 13.2 ms | 113 us | 1 B | 2.45 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 5.4 ms | 79.6 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 79.2 ms | 922 us | 1.5 MB | 0.64 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 124 ms | 648 us | 8.8 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 155 | 302 | 302 | 1.94x | 1.95x | 26 B | 0 B | 0.41x |  |
| DrawScene | SkiaSharp | 388 | 749 | 740 | 1.93x | 1.91x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 26.1 | 48.8 | 50.5 | 1.87x | 1.94x | 375.5 KB | 375.4 KB | 1.56x |  |
| LoadResizeSave | SkiaSharp | 16.8 | 32.5 | 32.4 | 1.94x | 1.93x | 2.2 KB | 2.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 155 | 302 | 302 | 97% | 49% |
| DrawScene | SkiaSharp | 388 | 749 | 740 | 96% | 48% |
| LoadResizeSave | SDM new | 26.1 | 48.8 | 50.5 | 93% | 48% |
| LoadResizeSave | SkiaSharp | 16.8 | 32.5 | 32.4 | 97% | 48% |
