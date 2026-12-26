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
build: BenchConfig=default Configuration=Release TargetFramework=net10.0-android UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=true EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter= PublishReadyToRun= PublishAot=
simd: Vector128 accelerated False, Vector256 False, Vector<T> False (16 bytes); Sse41 False, Avx2 False, AdvSimd False
gc: server False, latency Batch
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-android RuntimeIdentifier=android-x64 UseMonoRuntime=true RunAOTCompilation=true AndroidEnableProfiledAot=true EnableLLVM= PublishTrimmed=true TrimMode=partial UseInterpreter= PublishReadyToRun= PublishAot=
dotnet:   SDK 10.0.405
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /data/user/0/com.sdmbench.android/files/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 162 ms (0.43x) | 378 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 30.0 ms (1.14x) | 26.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 25.0 ms (1.49x) | 16.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 26.2 ms (1.34x) | 19.6 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 36.9 ms (0.90x) | 41.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 26.1 ms (1.34x) | 19.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 29.3 ms (1.25x) | 23.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 202 ms (0.99x) | 205 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 155 ms (1.28x) | 121 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 173 ms (1.14x) | 152 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 393 ms (1.00x) | 394 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 311 ms (1.32x) | 236 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 350 ms (1.16x) | 301 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 50.4 ms (1.10x) | 45.7 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 41.7 ms (1.45x) | 28.7 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 44.9 ms (1.32x) | 34.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 7.2 ms (1.02x) | 7.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 5.0 ms (1.42x) | 3.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 5.6 ms (1.26x) | 4.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 33.1 ms (1.06x) | 31.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 24.8 ms (1.47x) | 16.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 26.8 ms (1.35x) | 19.8 ms |
| JpegDecode | - | 609 ms (2.10x) | 289 ms |
| FillPolygon | Case=all-states | 31.7 ms (1.39x) | 22.9 ms |
| FillPolygon | Case=mississippi | 907 us (2.99x) | 303 us |
| FillPolygon | Case=utah | 912 us (3.30x) | 277 us |
| DrawText | Case=Decorated | 1.4 ms (4.44x) | 322 us |
| DrawText | Case=Outlined | 31.8 ms (3.58x) | 8.9 ms |
| DrawText | Case=Plain | 1.3 ms (4.90x) | 267 us |
| DrawText | Case=RepeatedGlyphs | 1.5 ms (5.45x) | 267 us |
| DrawShapes | Case=DrawBeziers | 11.1 ms (3.30x) | 3.4 ms |
| DrawShapes | Case=DrawPolygon | 2.0 ms (2.42x) | 813 us |
| DrawShapes | Case=EllipseStressTest | 24.8 ms (4.40x) | 5.6 ms |
| DrawShapes | Case=FillPathGradientBrush | 6.0 ms (2.91x) | 2.1 ms |
| DrawShapes | Case=FillRectangle | 1.4 ms (1.81x) | 751 us |
| DrawShapes | Case=FillWithPattern | 507 us (1.64x) | 309 us |
| MapRender | - | 36.6 ms (1.44x) | 25.5 ms |
| ComplexVector | - | 347 ms |  |
| Processing | Case=Crop | 259 us (0.25x) | 1.1 ms |
| Processing | Case=Resize | 11.8 ms (2.72x) | 4.3 ms |
| Processing | Case=Rotate | 25.0 ms (0.94x) | 26.6 ms |
| Processing | Case=Skew | 22.9 ms (0.90x) | 25.5 ms |
| GaussianBlur | - |  | 23.4 ms |
| Throughput | Workers=1, Workload=DrawScene | 10.4 ms (3.95x) | 2.6 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 69.1 ms (1.12x) | 61.5 ms |
| Throughput | Workers=2, Workload=DrawScene | 10.8 ms (3.83x) | 2.8 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 71.0 ms (1.13x) | 62.9 ms |
| Throughput | Workers=4, Workload=DrawScene | 21.7 ms (3.95x) | 5.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 146 ms (1.14x) | 129 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 162 ms | 2.4 ms | 21.2 MB | 0.43 |  |
| - | SkiaSharp | 378 ms | 1.5 ms | 4.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 195 ms | 342 us | 4.4 KB | 0.52 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 30.0 ms | 313 us | 4.9 MB | 1.14 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 26.4 ms | 21.7 us | 418 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 25.0 ms | 103 us | 4.9 MB | 1.49 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 16.8 ms | 68.4 us | 417 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 26.2 ms | 282 us | 4.9 MB | 1.34 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 19.6 ms | 111 us | 417 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 36.9 ms | 319 us | 4.9 MB | 0.90 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 41.1 ms | 56.5 us | 419 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 26.1 ms | 299 us | 4.9 MB | 1.34 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 19.4 ms | 212 us | 417 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 29.3 ms | 232 us | 4.9 MB | 1.25 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.5 ms | 87.0 us | 418 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 202 ms | 4.2 ms | 30.6 MB | 0.99 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 205 ms | 179 us | 430 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 155 ms | 1.2 ms | 30.6 MB | 1.28 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 121 ms | 839 us | 423 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 173 ms | 2.3 ms | 30.6 MB | 1.14 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 152 ms | 351 us | 430 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 393 ms | 1.7 ms | 60.2 MB | 1.00 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 394 ms | 3.0 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 311 ms | 2.9 ms | 60.2 MB | 1.32 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 236 ms | 4.5 ms | 430 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 350 ms | 3.6 ms | 60.2 MB | 1.16 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 301 ms | 3.5 ms | 430 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 50.4 ms | 539 us | 8.1 MB | 1.10 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 45.7 ms | 243 us | 419 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 41.7 ms | 34.7 us | 8.1 MB | 1.45 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 28.7 ms | 256 us | 418 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 44.9 ms | 81.3 us | 8.1 MB | 1.32 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 34.1 ms | 60.6 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 7.2 ms | 84.9 us | 913.5 KB | 1.02 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 7.1 ms | 28.4 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 5.0 ms | 6.4 us | 913.5 KB | 1.42 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.5 ms | 5.1 us | 416 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 5.6 ms | 27.0 us | 913.5 KB | 1.26 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.5 ms | 29.9 us | 416 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 33.1 ms | 192 us | 4.9 MB | 1.06 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 31.1 ms | 174 us | 418 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 24.8 ms | 218 us | 4.9 MB | 1.47 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 16.9 ms | 203 us | 417 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 26.8 ms | 237 us | 4.9 MB | 1.35 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 19.8 ms | 43.6 us | 417 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 609 ms | 2.0 ms | 10.1 MB | 2.10 |  |
| - | SkiaSharp | 289 ms | 1.2 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 31.7 ms | 179 us | 2 B | 1.39 |  |
| Case=all-states | SkiaSharp | 22.9 ms | 330 us | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 907 us | 2.4 us | 0 B | 2.99 |  |
| Case=mississippi | SkiaSharp | 303 us | 1.5 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 912 us | 2.2 us | 0 B | 3.30 |  |
| Case=utah | SkiaSharp | 277 us | 718 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 1.4 ms | 20.6 us | 1.2 KB | 4.44 |  |
| Case=Decorated | SkiaSharp | 322 us | 1.3 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 31.8 ms | 291 us | 2.2 MB | 3.58 |  |
| Case=Outlined | SkiaSharp | 8.9 ms | 51.9 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.3 ms | 6.5 us | 0 B | 4.90 |  |
| Case=Plain | SkiaSharp | 267 us | 3.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 1.5 ms | 10.5 us | 0 B | 5.45 |  |
| Case=RepeatedGlyphs | SkiaSharp | 267 us | 548 ns | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 11.1 ms | 43.0 us | 1 B | 3.30 |  |
| Case=DrawBeziers | SkiaSharp | 3.4 ms | 6.1 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 2.0 ms | 2.1 us | 0 B | 2.42 |  |
| Case=DrawPolygon | SkiaSharp | 813 us | 2.3 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 24.8 ms | 30.6 us | 2 B | 4.40 |  |
| Case=EllipseStressTest | SkiaSharp | 5.6 ms | 36.6 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 6.0 ms | 47.3 us | 6.6 KB | 2.91 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.1 ms | 3.4 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.4 ms | 5.1 us | 0 B | 1.81 |  |
| Case=FillRectangle | SkiaSharp | 751 us | 8.4 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 507 us | 1.2 us | 424 B | 1.64 |  |
| Case=FillWithPattern | SkiaSharp | 309 us | 230 ns | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 36.6 ms | 485 us | 66 B | 1.44 |  |
| - | SkiaSharp | 25.5 ms | 176 us | 82 B | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 347 ms | 2.2 ms | 12.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 259 us | 1.7 us | 288 B | 0.25 |  |
| Case=Crop | SkiaSharp | 1.1 ms | 1000 ns | 184 B | 1.00 |  |
| Case=Resize | SDM new | 11.8 ms | 197 us | 153.5 KB | 2.72 |  |
| Case=Resize | SkiaSharp | 4.3 ms | 8.1 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 25.0 ms | 210 us | 168.6 KB | 0.94 |  |
| Case=Rotate | SkiaSharp | 26.6 ms | 19.6 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 22.9 ms | 179 us | 88.6 KB | 0.90 |  |
| Case=Skew | SkiaSharp | 25.5 ms | 286 us | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 23.4 ms | 341 us | 370 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 10.4 ms | 14.8 us | 43 B | 3.95 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 2.6 ms | 10.3 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 69.1 ms | 70.3 us | 375.4 KB | 1.12 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 61.5 ms | 573 us | 2.2 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 10.8 ms | 142 us | 40 B | 3.83 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 2.8 ms | 39.9 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 71.0 ms | 765 us | 751.0 KB | 1.13 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 62.9 ms | 489 us | 4.4 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 21.7 ms | 260 us | 87 B | 3.95 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 5.5 ms | 42.9 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 146 ms | 3.9 ms | 1.5 MB | 1.14 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 129 ms | 1.8 ms | 8.8 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 96.1 | 186 | 185 | 1.93x | 1.92x | 43 B | 21 B | 0.25x |  |
| DrawScene | SkiaSharp | 380 | 711 | 730 | 1.87x | 1.92x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 14.5 | 28.2 | 27.3 | 1.95x | 1.89x | 375.4 KB | 375.6 KB | 0.88x |  |
| LoadResizeSave | SkiaSharp | 16.3 | 31.8 | 31.1 | 1.95x | 1.91x | 2.2 KB | 2.2 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 96.1 | 186 | 185 | 96% | 48% |
| DrawScene | SkiaSharp | 380 | 711 | 730 | 94% | 48% |
| LoadResizeSave | SDM new | 14.5 | 28.2 | 27.3 | 97% | 47% |
| LoadResizeSave | SkiaSharp | 16.3 | 31.8 | 31.1 | 98% | 48% |
