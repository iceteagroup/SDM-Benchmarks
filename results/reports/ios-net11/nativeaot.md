# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   e3ee89414926cb01f417c8c61ec33328b462c94a
run:      https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52030561747
machine:  iOS Simulator, not an iPhone: iPhone-17-Pro, iOS-27-2
          mac:     VirtualMac2,1, Apple M1 (Virtual), 3 cores, 7 GB
          macos:   macOS 27.0.1, Xcode 27.2 Build version 27B52
device: iOS Simulator: sdm-bench (iPhone18,1), runtime 27.2 (24B8117), on host VirtualMac2,1
ios: iOS 27.2
abi: process Arm64, OS Arm64, iOS 27.2.0
cpu: Apple M1 (Virtual), 3 logical cores (3 performance + 0 efficiency), memory 7 GB
runtime: .NET 11.0.1 (NativeAOT), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build: BenchConfig=nativeaot Configuration=Release TargetFramework=net11.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler= MtouchUseLlvm= PublishAot=true PublishReadyToRun= _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc: server False, latency Interactive
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/66CB88E0-51CD-4D15-819A-BA7BD5ECD2E6/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net11.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm= PublishAot=true PublishReadyToRun= _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 11.0.101
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/66CB88E0-51CD-4D15-819A-BA7BD5ECD2E6/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/66CB88E0-51CD-4D15-819A-BA7BD5ECD2E6/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 136 ms (0.51x) | 265 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 16.7 ms (1.02x) | 16.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 10.2 ms (1.08x) | 9.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 13.2 ms (1.16x) | 11.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 21.5 ms (0.77x) | 27.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.9 ms (0.88x) | 12.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 14.7 ms (0.91x) | 16.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 85.0 ms (0.79x) | 107 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 75.8 ms (1.28x) | 59.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 70.2 ms (0.85x) | 82.3 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 158 ms (0.82x) | 192 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 119 ms (1.05x) | 113 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 135 ms (0.90x) | 151 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 23.7 ms (0.98x) | 24.1 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 15.7 ms (1.18x) | 13.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 17.5 ms (0.93x) | 18.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.7 ms (0.94x) | 3.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.8 ms (0.96x) | 1.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.5 ms (1.02x) | 2.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 19.9 ms (0.83x) | 24.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.6 ms (1.12x) | 10.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 13.3 ms (1.02x) | 13.0 ms |
| JpegDecode | - | 204 ms (1.41x) | 144 ms |
| FillPolygon | Case=all-states | 20.9 ms (0.89x) | 23.5 ms |
| FillPolygon | Case=mississippi | 303 us (1.19x) | 255 us |
| FillPolygon | Case=utah | 291 us (1.55x) | 188 us |
| DrawText | Case=Decorated | 462 us (0.83x) | 556 us |
| DrawText | Case=Outlined | 14.4 ms (1.09x) | 13.2 ms |
| DrawText | Case=Plain | 422 us (1.29x) | 327 us |
| DrawText | Case=RepeatedGlyphs | 527 us (1.85x) | 285 us |
| DrawShapes | Case=DrawBeziers | 7.4 ms (2.21x) | 3.3 ms |
| DrawShapes | Case=DrawPolygon | 1.1 ms (1.55x) | 720 us |
| DrawShapes | Case=EllipseStressTest | 9.2 ms (0.82x) | 11.2 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.1 ms (0.66x) | 3.1 ms |
| DrawShapes | Case=FillRectangle | 571 us (0.80x) | 714 us |
| DrawShapes | Case=FillWithPattern | 215 us (0.40x) | 534 us |
| MapRender | - | 22.6 ms (0.66x) | 34.1 ms |
| UiFrame | Case=AnimationTick | 3.6 ms (1.02x) | 3.5 ms |
| UiFrame | Case=DataGrid | 6.6 ms (3.46x) | 1.9 ms |
| UiFrame | Case=DirtyRegion | 207 us (1.89x) | 109 us |
| UiFrame | Case=Effects | 6.8 ms (0.43x) | 15.7 ms |
| UiFrame | Case=OpacityLayers | 8.3 ms (1.12x) | 7.4 ms |
| UiFrame | Case=WindowFrame-1080p | 4.0 ms (1.25x) | 3.2 ms |
| UiFrame | Case=WindowFrame-4K | 7.9 ms (0.60x) | 13.2 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 3.8 ms (0.58x) | 6.5 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 5.6 ms (0.67x) | 8.3 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 9.3 ms (0.64x) | 14.5 ms |
| ComplexVector | - | 131 ms |  |
| Processing | Case=Crop | 146 us (0.29x) | 503 us |
| Processing | Case=Resize | 9.3 ms (2.54x) | 3.6 ms |
| Processing | Case=Rotate | 19.3 ms (1.28x) | 15.1 ms |
| Processing | Case=Skew | 13.8 ms (1.22x) | 11.4 ms |
| GaussianBlur | - |  | 95.7 ms |
| Throughput | Workers=1, Workload=DrawScene | 5.4 ms (0.80x) | 6.8 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 36.3 ms (0.98x) | 37.2 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.7 ms (1.28x) | 4.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 46.2 ms (1.19x) | 38.7 ms |
| Throughput | Workers=4, Workload=DrawScene | 7.9 ms (0.98x) | 8.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 61.1 ms (1.12x) | 54.5 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 136 ms | 2.2 ms | 21.6 MB | 0.51 |  |
| - | SkiaSharp | 265 ms | 5.8 ms | 6.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 224 ms | 16.1 ms | 6.7 KB | 0.84 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 16.7 ms | 1.1 ms | 4.9 MB | 1.02 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 16.4 ms | 406 us | 329 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 10.2 ms | 762 us | 4.9 MB | 1.08 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 9.4 ms | 364 us | 328 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 13.2 ms | 468 us | 4.9 MB | 1.16 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 11.3 ms | 630 us | 328 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 21.5 ms | 1.5 ms | 4.9 MB | 0.77 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 27.8 ms | 580 us | 330 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.9 ms | 780 us | 4.9 MB | 0.88 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 12.4 ms | 191 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 14.7 ms | 341 us | 4.9 MB | 0.91 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 16.2 ms | 272 us | 329 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 85.0 ms | 3.3 ms | 30.6 MB | 0.79 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 107 ms | 1.8 ms | 334 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 75.8 ms | 7.4 ms | 30.6 MB | 1.28 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 59.1 ms | 1.9 ms | 332 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 70.2 ms | 1.1 ms | 30.6 MB | 0.85 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 82.3 ms | 1.6 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 158 ms | 4.1 ms | 60.2 MB | 0.82 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 192 ms | 2.9 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 119 ms | 8.0 ms | 60.2 MB | 1.05 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 113 ms | 6.1 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 135 ms | 4.8 ms | 60.2 MB | 0.90 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 151 ms | 3.8 ms | 334 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 23.7 ms | 1.1 ms | 8.1 MB | 0.98 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 24.1 ms | 786 us | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 15.7 ms | 306 us | 8.1 MB | 1.18 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 13.3 ms | 700 us | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 17.5 ms | 237 us | 8.1 MB | 0.93 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 18.9 ms | 484 us | 329 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.7 ms | 243 us | 912.7 KB | 0.94 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.9 ms | 114 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.8 ms | 32.6 us | 912.7 KB | 0.96 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.9 ms | 28.3 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.5 ms | 79.7 us | 912.7 KB | 1.02 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.5 ms | 61.6 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 19.9 ms | 2.1 ms | 4.9 MB | 0.83 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 24.0 ms | 837 us | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.6 ms | 793 us | 4.9 MB | 1.12 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 10.4 ms | 440 us | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 13.3 ms | 813 us | 4.9 MB | 1.02 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 13.0 ms | 397 us | 329 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 204 ms | 7.6 ms | 10.1 MB | 1.41 |  |
| - | SkiaSharp | 144 ms | 2.6 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 20.9 ms | 706 us | 1 B | 0.89 |  |
| Case=all-states | SkiaSharp | 23.5 ms | 1.5 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 303 us | 5.8 us | 0 B | 1.19 |  |
| Case=mississippi | SkiaSharp | 255 us | 12.1 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 291 us | 10.8 us | 0 B | 1.55 |  |
| Case=utah | SkiaSharp | 188 us | 6.1 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 462 us | 22.1 us | 1.2 KB | 0.83 |  |
| Case=Decorated | SkiaSharp | 556 us | 21.1 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 14.4 ms | 947 us | 2.2 MB | 1.09 |  |
| Case=Outlined | SkiaSharp | 13.2 ms | 972 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 422 us | 19.5 us | 0 B | 1.29 |  |
| Case=Plain | SkiaSharp | 327 us | 9.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 527 us | 45.4 us | 0 B | 1.85 |  |
| Case=RepeatedGlyphs | SkiaSharp | 285 us | 4.0 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 7.4 ms | 647 us | 0 B | 2.21 |  |
| Case=DrawBeziers | SkiaSharp | 3.3 ms | 112 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.1 ms | 65.4 us | 0 B | 1.55 |  |
| Case=DrawPolygon | SkiaSharp | 720 us | 23.6 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 9.2 ms | 43.9 us | 0 B | 0.82 |  |
| Case=EllipseStressTest | SkiaSharp | 11.2 ms | 911 us | 1 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.1 ms | 44.0 us | 6.4 KB | 0.66 |  |
| Case=FillPathGradientBrush | SkiaSharp | 3.1 ms | 207 us | 872 B | 1.00 |  |
| Case=FillRectangle | SDM new | 571 us | 5.9 us | 0 B | 0.80 |  |
| Case=FillRectangle | SkiaSharp | 714 us | 41.5 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 215 us | 8.1 us | 408 B | 0.40 |  |
| Case=FillWithPattern | SkiaSharp | 534 us | 55.0 us | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 22.6 ms | 1.2 ms | 57 B | 0.66 |  |
| - | SkiaSharp | 34.1 ms | 2.0 ms | 90 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.6 ms | 72.8 us | 123.5 KB | 1.02 |  |
| Case=AnimationTick | SkiaSharp | 3.5 ms | 68.8 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 6.6 ms | 155 us | 315.1 KB | 3.46 |  |
| Case=DataGrid | SkiaSharp | 1.9 ms | 40.1 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 207 us | 3.8 us | 21.8 KB | 1.89 |  |
| Case=DirtyRegion | SkiaSharp | 109 us | 1.3 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 6.8 ms | 174 us | 134.6 KB | 0.43 |  |
| Case=Effects | SkiaSharp | 15.7 ms | 41.3 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 8.3 ms | 174 us | 176.9 KB | 1.12 |  |
| Case=OpacityLayers | SkiaSharp | 7.4 ms | 80.0 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.0 ms | 120 us | 122.0 KB | 1.25 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.2 ms | 26.2 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 7.9 ms | 252 us | 122.0 KB | 0.60 |  |
| Case=WindowFrame-4K | SkiaSharp | 13.2 ms | 218 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 3.8 ms | 122 us | 126.3 KB | 0.58 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.5 ms | 175 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 5.6 ms | 72.4 us | 126.3 KB | 0.67 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 8.3 ms | 177 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 9.3 ms | 171 us | 68.6 KB | 0.64 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 14.5 ms | 327 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 131 ms | 8.1 ms | 13.0 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 146 us | 9.5 us | 289 B | 0.29 |  |
| Case=Crop | SkiaSharp | 503 us | 14.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 9.3 ms | 868 us | 150.9 KB | 2.54 |  |
| Case=Resize | SkiaSharp | 3.6 ms | 148 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 19.3 ms | 1.5 ms | 200.5 KB | 1.28 |  |
| Case=Rotate | SkiaSharp | 15.1 ms | 678 us | 273 B | 1.00 |  |
| Case=Skew | SDM new | 13.8 ms | 1.2 ms | 104.3 KB | 1.22 |  |
| Case=Skew | SkiaSharp | 11.4 ms | 619 us | 272 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 95.7 ms | 9.0 ms | 382 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 5.4 ms | 542 us | 23 B | 0.80 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 6.8 ms | 1.0 ms | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 36.3 ms | 301 us | 370.8 KB | 0.98 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 37.2 ms | 1.5 ms | 2.3 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.7 ms | 331 us | 35 B | 1.28 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 4.4 ms | 142 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 46.2 ms | 3.0 ms | 741.4 KB | 1.19 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 38.7 ms | 1.1 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 7.9 ms | 66.0 us | 37 B | 0.98 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 8.0 ms | 163 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 61.1 ms | 3.9 ms | 1.4 MB | 1.12 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 54.5 ms | 2.3 ms | 9.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 184 | 352 | 508 | 1.91x | 2.76x | 23 B | 9 B | 1.02x |  |
| DrawScene | SkiaSharp | 148 | 450 | 497 | 3.05x | 3.37x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 27.5 | 43.3 | 65.5 | 1.57x | 2.38x | 370.8 KB | 370.7 KB | 0.89x |  |
| LoadResizeSave | SkiaSharp | 26.9 | 51.7 | 73.4 | 1.92x | 2.73x | 2.3 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 184 | 352 | 508 | 96% | 69% |
| DrawScene | SkiaSharp | 148 | 450 | 497 | 152% | 84% |
| LoadResizeSave | SDM new | 27.5 | 43.3 | 65.5 | 79% | 59% |
| LoadResizeSave | SkiaSharp | 26.9 | 51.7 | 73.4 | 96% | 68% |
