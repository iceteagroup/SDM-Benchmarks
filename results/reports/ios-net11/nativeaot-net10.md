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
runtime: .NET 10.0.16 (NativeAOT), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build: BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler= MtouchUseLlvm= PublishAot=true PublishReadyToRun= _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc: server False, latency Interactive
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/78FE260F-6DC9-4837-AF59-7F2E45255A35/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm= PublishAot=true PublishReadyToRun= _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 10.0.405
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/78FE260F-6DC9-4837-AF59-7F2E45255A35/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/78FE260F-6DC9-4837-AF59-7F2E45255A35/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 257 ms (0.73x) | 353 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 15.4 ms (0.56x) | 27.3 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 17.6 ms (1.56x) | 11.3 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 13.9 ms (1.04x) | 13.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 19.1 ms (0.77x) | 25.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 16.9 ms (1.16x) | 14.5 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 18.4 ms (1.15x) | 16.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 117 ms (0.77x) | 151 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 89.9 ms (1.09x) | 82.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 91.6 ms (0.76x) | 120 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 213 ms (0.85x) | 252 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 211 ms (1.33x) | 158 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 319 ms (1.56x) | 204 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 30.6 ms (0.96x) | 31.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 22.7 ms (1.39x) | 16.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 22.6 ms (1.03x) | 22.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.7 ms (0.91x) | 5.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.8 ms (1.04x) | 2.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.5 ms (0.93x) | 3.8 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 25.7 ms (1.08x) | 23.8 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 13.9 ms (1.44x) | 9.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 14.0 ms (1.20x) | 11.7 ms |
| JpegDecode | - | 213 ms (1.01x) | 211 ms |
| FillPolygon | Case=all-states | 32.9 ms (1.20x) | 27.4 ms |
| FillPolygon | Case=mississippi | 584 us (2.18x) | 268 us |
| FillPolygon | Case=utah | 460 us (2.59x) | 178 us |
| DrawText | Case=Decorated | 419 us (1.05x) | 398 us |
| DrawText | Case=Outlined | 13.0 ms (0.99x) | 13.2 ms |
| DrawText | Case=Plain | 360 us (1.29x) | 279 us |
| DrawText | Case=RepeatedGlyphs | 389 us (1.13x) | 343 us |
| DrawShapes | Case=DrawBeziers | 11.3 ms (3.02x) | 3.7 ms |
| DrawShapes | Case=DrawPolygon | 2.0 ms (1.99x) | 994 us |
| DrawShapes | Case=EllipseStressTest | 20.6 ms (1.86x) | 11.1 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.1 ms (1.30x) | 2.4 ms |
| DrawShapes | Case=FillRectangle | 888 us (1.10x) | 807 us |
| DrawShapes | Case=FillWithPattern | 287 us (0.59x) | 490 us |
| MapRender | - | 22.0 ms (0.67x) | 33.0 ms |
| UiFrame | Case=AnimationTick | 6.2 ms (0.95x) | 6.6 ms |
| UiFrame | Case=DataGrid | 11.6 ms (3.60x) | 3.2 ms |
| UiFrame | Case=DirtyRegion | 316 us (1.77x) | 179 us |
| UiFrame | Case=Effects | 23.7 ms (1.01x) | 23.6 ms |
| UiFrame | Case=OpacityLayers | 17.5 ms (1.45x) | 12.0 ms |
| UiFrame | Case=WindowFrame-1080p | 6.6 ms (1.23x) | 5.4 ms |
| UiFrame | Case=WindowFrame-4K | 10.9 ms (0.57x) | 19.1 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.9 ms (0.68x) | 8.6 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.7 ms (0.46x) | 16.7 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 15.7 ms (0.64x) | 24.6 ms |
| ComplexVector | - | 278 ms |  |
| Processing | Case=Crop | 182 us (0.23x) | 791 us |
| Processing | Case=Resize | 18.0 ms (2.96x) | 6.1 ms |
| Processing | Case=Rotate | 42.3 ms (2.59x) | 16.3 ms |
| Processing | Case=Skew | 19.1 ms (1.30x) | 14.7 ms |
| GaussianBlur | - |  | 98.4 ms |
| Throughput | Workers=1, Workload=DrawScene | 6.6 ms (1.11x) | 5.9 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 44.7 ms (1.16x) | 38.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 8.0 ms (0.96x) | 8.3 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 48.6 ms (0.96x) | 50.6 ms |
| Throughput | Workers=4, Workload=DrawScene | 15.4 ms (1.37x) | 11.2 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 83.3 ms (1.32x) | 62.9 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 257 ms | 22.0 ms | 21.6 MB | 0.73 |  |
| - | SkiaSharp | 353 ms | 3.1 ms | 6.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 279 ms | 13.4 ms | 6.7 KB | 0.79 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 15.4 ms | 886 us | 4.9 MB | 0.56 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 27.3 ms | 3.8 ms | 329 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 17.6 ms | 3.2 ms | 4.9 MB | 1.56 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 11.3 ms | 481 us | 328 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 13.9 ms | 837 us | 4.9 MB | 1.04 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 13.4 ms | 843 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 19.1 ms | 500 us | 4.9 MB | 0.77 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 25.0 ms | 363 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 16.9 ms | 1.9 ms | 4.9 MB | 1.16 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 14.5 ms | 602 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 18.4 ms | 2.3 ms | 4.9 MB | 1.15 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 16.0 ms | 669 us | 329 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 117 ms | 10.5 ms | 30.6 MB | 0.77 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 151 ms | 10.0 ms | 340 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 89.9 ms | 7.4 ms | 30.6 MB | 1.09 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 82.6 ms | 5.6 ms | 334 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 91.6 ms | 7.8 ms | 30.6 MB | 0.76 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 120 ms | 8.3 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 213 ms | 10.4 ms | 60.2 MB | 0.85 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 252 ms | 3.9 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 211 ms | 19.1 ms | 60.2 MB | 1.33 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 158 ms | 6.4 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 319 ms | 30.5 ms | 60.2 MB | 1.56 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 204 ms | 9.6 ms | 340 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 30.6 ms | 972 us | 8.1 MB | 0.96 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 31.8 ms | 846 us | 330 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 22.7 ms | 603 us | 8.1 MB | 1.39 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 16.4 ms | 357 us | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 22.6 ms | 2.6 ms | 8.1 MB | 1.03 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 22.0 ms | 650 us | 329 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.7 ms | 235 us | 912.8 KB | 0.91 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 5.1 ms | 105 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.8 ms | 212 us | 912.8 KB | 1.04 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.7 ms | 145 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.5 ms | 429 us | 912.8 KB | 0.93 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 3.8 ms | 206 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 25.7 ms | 2.9 ms | 4.9 MB | 1.08 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 23.8 ms | 3.1 ms | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 13.9 ms | 1.6 ms | 4.9 MB | 1.44 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 9.6 ms | 315 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 14.0 ms | 435 us | 4.9 MB | 1.20 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 11.7 ms | 227 us | 328 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 213 ms | 16.7 ms | 10.1 MB | 1.01 |  |
| - | SkiaSharp | 211 ms | 13.1 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 32.9 ms | 3.1 ms | 2 B | 1.20 |  |
| Case=all-states | SkiaSharp | 27.4 ms | 1.6 ms | 3 B | 1.00 |  |
| Case=mississippi | SDM new | 584 us | 60.6 us | 0 B | 2.18 |  |
| Case=mississippi | SkiaSharp | 268 us | 10.1 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 460 us | 55.0 us | 0 B | 2.59 |  |
| Case=utah | SkiaSharp | 178 us | 4.7 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 419 us | 12.7 us | 1.2 KB | 1.05 |  |
| Case=Decorated | SkiaSharp | 398 us | 23.7 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 13.0 ms | 773 us | 2.2 MB | 0.99 |  |
| Case=Outlined | SkiaSharp | 13.2 ms | 233 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 360 us | 13.2 us | 0 B | 1.29 |  |
| Case=Plain | SkiaSharp | 279 us | 18.6 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 389 us | 9.5 us | 0 B | 1.13 |  |
| Case=RepeatedGlyphs | SkiaSharp | 343 us | 53.8 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 11.3 ms | 1.6 ms | 1 B | 3.02 |  |
| Case=DrawBeziers | SkiaSharp | 3.7 ms | 152 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 2.0 ms | 150 us | 0 B | 1.99 |  |
| Case=DrawPolygon | SkiaSharp | 994 us | 71.0 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 20.6 ms | 3.0 ms | 1 B | 1.86 |  |
| Case=EllipseStressTest | SkiaSharp | 11.1 ms | 686 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.1 ms | 87.2 us | 6.4 KB | 1.30 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 138 us | 864 B | 1.00 |  |
| Case=FillRectangle | SDM new | 888 us | 69.5 us | 0 B | 1.10 |  |
| Case=FillRectangle | SkiaSharp | 807 us | 58.7 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 287 us | 25.9 us | 408 B | 0.59 |  |
| Case=FillWithPattern | SkiaSharp | 490 us | 17.2 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 22.0 ms | 735 us | 57 B | 0.67 |  |
| - | SkiaSharp | 33.0 ms | 1.7 ms | 82 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.2 ms | 272 us | 123.5 KB | 0.95 |  |
| Case=AnimationTick | SkiaSharp | 6.6 ms | 739 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 11.6 ms | 1.3 ms | 315.6 KB | 3.60 |  |
| Case=DataGrid | SkiaSharp | 3.2 ms | 274 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 316 us | 37.1 us | 21.8 KB | 1.77 |  |
| Case=DirtyRegion | SkiaSharp | 179 us | 11.1 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 23.7 ms | 4.0 ms | 134.7 KB | 1.01 |  |
| Case=Effects | SkiaSharp | 23.6 ms | 1.5 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 17.5 ms | 1.5 ms | 176.9 KB | 1.45 |  |
| Case=OpacityLayers | SkiaSharp | 12.0 ms | 1.1 ms | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 6.6 ms | 444 us | 122.0 KB | 1.23 |  |
| Case=WindowFrame-1080p | SkiaSharp | 5.4 ms | 355 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 10.9 ms | 497 us | 122.0 KB | 0.57 |  |
| Case=WindowFrame-4K | SkiaSharp | 19.1 ms | 1.0 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 5.9 ms | 497 us | 126.3 KB | 0.68 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 8.6 ms | 742 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 7.7 ms | 464 us | 126.3 KB | 0.46 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 16.7 ms | 858 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 15.7 ms | 1.8 ms | 68.6 KB | 0.64 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 24.6 ms | 1.8 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 278 ms | 43.9 ms | 13.0 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 182 us | 14.7 us | 289 B | 0.23 |  |
| Case=Crop | SkiaSharp | 791 us | 50.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 18.0 ms | 2.4 ms | 157.1 KB | 2.96 |  |
| Case=Resize | SkiaSharp | 6.1 ms | 1.1 ms | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 42.3 ms | 12.8 ms | 206.8 KB | 2.59 |  |
| Case=Rotate | SkiaSharp | 16.3 ms | 996 us | 265 B | 1.00 |  |
| Case=Skew | SDM new | 19.1 ms | 2.1 ms | 105.5 KB | 1.30 |  |
| Case=Skew | SkiaSharp | 14.7 ms | 1.2 ms | 265 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 98.4 ms | 2.1 ms | 374 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 6.6 ms | 440 us | 23 B | 1.11 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 5.9 ms | 337 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 44.7 ms | 680 us | 370.8 KB | 1.16 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 38.7 ms | 685 us | 2.3 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 8.0 ms | 332 us | 28 B | 0.96 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 8.3 ms | 865 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 48.6 ms | 1.7 ms | 741.6 KB | 0.96 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 50.6 ms | 2.4 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 15.4 ms | 903 us | 55 B | 1.37 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 11.2 ms | 364 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 83.3 ms | 4.2 ms | 1.4 MB | 1.32 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 62.9 ms | 2.1 ms | 9.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 151 | 249 | 260 | 1.65x | 1.72x | 23 B | 13 B | 0.73x |  |
| DrawScene | SkiaSharp | 168 | 240 | 356 | 1.43x | 2.11x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 22.4 | 41.2 | 48.0 | 1.84x | 2.15x | 370.8 KB | 370.8 KB | 0.76x |  |
| LoadResizeSave | SkiaSharp | 25.8 | 39.5 | 63.6 | 1.53x | 2.46x | 2.3 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 151 | 249 | 260 | 82% | 43% |
| DrawScene | SkiaSharp | 168 | 240 | 356 | 71% | 53% |
| LoadResizeSave | SDM new | 22.4 | 41.2 | 48.0 | 92% | 54% |
| LoadResizeSave | SkiaSharp | 25.8 | 39.5 | 63.6 | 77% | 62% |
