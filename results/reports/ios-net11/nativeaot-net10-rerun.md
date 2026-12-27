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
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/DE755370-48E6-4BBB-806D-8945E2EA186B/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm= PublishAot=true PublishReadyToRun= _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 10.0.405
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/DE755370-48E6-4BBB-806D-8945E2EA186B/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/DE755370-48E6-4BBB-806D-8945E2EA186B/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 205 ms (0.42x) | 493 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 17.6 ms (1.07x) | 16.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 14.0 ms (1.45x) | 9.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 14.3 ms (1.11x) | 12.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 22.9 ms (0.88x) | 26.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 14.5 ms (1.21x) | 12.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 17.1 ms (0.96x) | 17.8 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 119 ms (0.98x) | 121 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 79.4 ms (1.23x) | 64.7 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 88.3 ms (1.13x) | 78.4 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 254 ms (0.88x) | 288 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 171 ms (1.13x) | 151 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 219 ms (0.80x) | 273 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 27.0 ms (1.18x) | 22.9 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 22.5 ms (1.74x) | 13.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 20.4 ms (1.28x) | 16.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.3 ms (0.90x) | 4.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 3.2 ms (1.07x) | 2.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.3 ms (0.81x) | 4.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 17.3 ms (0.86x) | 20.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 13.8 ms (1.53x) | 9.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 14.4 ms (1.16x) | 12.4 ms |
| JpegDecode | - | 283 ms (1.20x) | 236 ms |
| FillPolygon | Case=all-states | 25.5 ms (0.92x) | 27.7 ms |
| FillPolygon | Case=mississippi | 496 us (1.78x) | 279 us |
| FillPolygon | Case=utah | 354 us (1.81x) | 195 us |
| DrawText | Case=Decorated | 519 us (1.24x) | 419 us |
| DrawText | Case=Outlined | 14.2 ms (1.47x) | 9.7 ms |
| DrawText | Case=Plain | 450 us (1.51x) | 298 us |
| DrawText | Case=RepeatedGlyphs | 461 us (1.74x) | 265 us |
| DrawShapes | Case=DrawBeziers | 6.2 ms (1.06x) | 5.8 ms |
| DrawShapes | Case=DrawPolygon | 990 us (1.07x) | 923 us |
| DrawShapes | Case=EllipseStressTest | 19.8 ms (1.58x) | 12.6 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.7 ms (1.13x) | 2.4 ms |
| DrawShapes | Case=FillRectangle | 697 us (0.81x) | 859 us |
| DrawShapes | Case=FillWithPattern | 238 us (0.34x) | 710 us |
| MapRender | - | 28.0 ms (0.64x) | 43.6 ms |
| UiFrame | Case=AnimationTick | 6.0 ms (1.26x) | 4.8 ms |
| UiFrame | Case=DataGrid | 9.5 ms (3.50x) | 2.7 ms |
| UiFrame | Case=DirtyRegion | 290 us (2.03x) | 143 us |
| UiFrame | Case=Effects | 11.4 ms (0.50x) | 22.8 ms |
| UiFrame | Case=OpacityLayers | 12.5 ms (1.14x) | 10.9 ms |
| UiFrame | Case=WindowFrame-1080p | 7.2 ms (0.96x) | 7.5 ms |
| UiFrame | Case=WindowFrame-4K | 14.4 ms (0.87x) | 16.5 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 7.7 ms (1.01x) | 7.6 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.3 ms (0.67x) | 10.9 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 16.3 ms (0.98x) | 16.7 ms |
| ComplexVector | - | 194 ms |  |
| Processing | Case=Crop | 110 us (0.20x) | 552 us |
| Processing | Case=Resize | 5.8 ms (1.50x) | 3.8 ms |
| Processing | Case=Rotate | 9.9 ms (0.60x) | 16.6 ms |
| Processing | Case=Skew | 8.2 ms (0.61x) | 13.5 ms |
| GaussianBlur | - |  | 82.1 ms |
| Throughput | Workers=1, Workload=DrawScene | 8.4 ms (0.66x) | 12.8 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 45.8 ms (0.97x) | 47.2 ms |
| Throughput | Workers=2, Workload=DrawScene | 5.7 ms (1.00x) | 5.7 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 37.9 ms (0.66x) | 57.6 ms |
| Throughput | Workers=4, Workload=DrawScene | 11.9 ms (0.82x) | 14.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 74.3 ms (0.75x) | 99.4 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 205 ms | 7.1 ms | 21.6 MB | 0.42 |  |
| - | SkiaSharp | 493 ms | 28.8 ms | 6.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 308 ms | 18.7 ms | 6.7 KB | 0.62 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 17.6 ms | 696 us | 4.9 MB | 1.07 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 16.5 ms | 521 us | 329 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 14.0 ms | 283 us | 4.9 MB | 1.45 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 9.6 ms | 509 us | 328 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 14.3 ms | 709 us | 4.9 MB | 1.11 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 12.9 ms | 261 us | 328 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 22.9 ms | 632 us | 4.9 MB | 0.88 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 26.1 ms | 604 us | 330 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 14.5 ms | 687 us | 4.9 MB | 1.21 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 12.0 ms | 318 us | 328 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 17.1 ms | 1.1 ms | 4.9 MB | 0.96 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 17.8 ms | 629 us | 329 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 119 ms | 5.4 ms | 30.6 MB | 0.98 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 121 ms | 7.0 ms | 334 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 79.4 ms | 3.1 ms | 30.6 MB | 1.23 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 64.7 ms | 1.6 ms | 332 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 88.3 ms | 2.0 ms | 30.6 MB | 1.13 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 78.4 ms | 1.6 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 254 ms | 12.6 ms | 60.2 MB | 0.88 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 288 ms | 9.3 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 171 ms | 4.6 ms | 60.2 MB | 1.13 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 151 ms | 5.6 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 219 ms | 8.5 ms | 60.2 MB | 0.80 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 273 ms | 25.1 ms | 340 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 27.0 ms | 1.6 ms | 8.1 MB | 1.18 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 22.9 ms | 1.0 ms | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 22.5 ms | 1.3 ms | 8.1 MB | 1.74 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 13.0 ms | 307 us | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 20.4 ms | 488 us | 8.1 MB | 1.28 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 16.0 ms | 360 us | 329 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.3 ms | 220 us | 912.8 KB | 0.90 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 4.8 ms | 316 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 3.2 ms | 104 us | 912.8 KB | 1.07 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.9 ms | 131 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.3 ms | 169 us | 912.8 KB | 0.81 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 4.1 ms | 251 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 17.3 ms | 253 us | 4.9 MB | 0.86 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 20.1 ms | 624 us | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 13.8 ms | 754 us | 4.9 MB | 1.53 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 9.0 ms | 126 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 14.4 ms | 637 us | 4.9 MB | 1.16 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 12.4 ms | 698 us | 328 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 283 ms | 30.0 ms | 10.1 MB | 1.20 |  |
| - | SkiaSharp | 236 ms | 30.3 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 25.5 ms | 2.1 ms | 2 B | 0.92 |  |
| Case=all-states | SkiaSharp | 27.7 ms | 1.2 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 496 us | 35.8 us | 0 B | 1.78 |  |
| Case=mississippi | SkiaSharp | 279 us | 23.1 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 354 us | 16.6 us | 0 B | 1.81 |  |
| Case=utah | SkiaSharp | 195 us | 12.2 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 519 us | 33.9 us | 1.2 KB | 1.24 |  |
| Case=Decorated | SkiaSharp | 419 us | 29.4 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 14.2 ms | 767 us | 2.2 MB | 1.47 |  |
| Case=Outlined | SkiaSharp | 9.7 ms | 232 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 450 us | 22.9 us | 0 B | 1.51 |  |
| Case=Plain | SkiaSharp | 298 us | 22.3 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 461 us | 14.7 us | 0 B | 1.74 |  |
| Case=RepeatedGlyphs | SkiaSharp | 265 us | 7.2 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.2 ms | 222 us | 0 B | 1.06 |  |
| Case=DrawBeziers | SkiaSharp | 5.8 ms | 598 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 990 us | 15.2 us | 0 B | 1.07 |  |
| Case=DrawPolygon | SkiaSharp | 923 us | 53.2 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 19.8 ms | 3.4 ms | 1 B | 1.58 |  |
| Case=EllipseStressTest | SkiaSharp | 12.6 ms | 398 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.7 ms | 285 us | 6.4 KB | 1.13 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 55.1 us | 864 B | 1.00 |  |
| Case=FillRectangle | SDM new | 697 us | 30.9 us | 0 B | 0.81 |  |
| Case=FillRectangle | SkiaSharp | 859 us | 35.0 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 238 us | 16.6 us | 408 B | 0.34 |  |
| Case=FillWithPattern | SkiaSharp | 710 us | 84.4 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 28.0 ms | 1.2 ms | 58 B | 0.64 |  |
| - | SkiaSharp | 43.6 ms | 2.3 ms | 83 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.0 ms | 279 us | 123.6 KB | 1.26 |  |
| Case=AnimationTick | SkiaSharp | 4.8 ms | 532 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 9.5 ms | 333 us | 315.1 KB | 3.50 |  |
| Case=DataGrid | SkiaSharp | 2.7 ms | 250 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 290 us | 7.5 us | 21.8 KB | 2.03 |  |
| Case=DirtyRegion | SkiaSharp | 143 us | 10.3 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 11.4 ms | 203 us | 134.8 KB | 0.50 |  |
| Case=Effects | SkiaSharp | 22.8 ms | 1.1 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 12.5 ms | 142 us | 176.9 KB | 1.14 |  |
| Case=OpacityLayers | SkiaSharp | 10.9 ms | 478 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 7.2 ms | 460 us | 122.0 KB | 0.96 |  |
| Case=WindowFrame-1080p | SkiaSharp | 7.5 ms | 671 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 14.4 ms | 407 us | 122.0 KB | 0.87 |  |
| Case=WindowFrame-4K | SkiaSharp | 16.5 ms | 648 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 7.7 ms | 282 us | 126.3 KB | 1.01 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 7.6 ms | 536 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 7.3 ms | 114 us | 126.3 KB | 0.67 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 10.9 ms | 873 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 16.3 ms | 638 us | 68.6 KB | 0.98 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 16.7 ms | 815 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 194 ms | 19.7 ms | 13.0 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 110 us | 5.3 us | 289 B | 0.20 |  |
| Case=Crop | SkiaSharp | 552 us | 31.6 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 5.8 ms | 467 us | 157.1 KB | 1.50 |  |
| Case=Resize | SkiaSharp | 3.8 ms | 148 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 9.9 ms | 1.6 ms | 201.5 KB | 0.60 |  |
| Case=Rotate | SkiaSharp | 16.6 ms | 1.1 ms | 265 B | 1.00 |  |
| Case=Skew | SDM new | 8.2 ms | 749 us | 104.3 KB | 0.61 |  |
| Case=Skew | SkiaSharp | 13.5 ms | 865 us | 265 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 82.1 ms | 2.0 ms | 374 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 8.4 ms | 877 us | 50 B | 0.66 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 12.8 ms | 744 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 45.8 ms | 2.4 ms | 370.9 KB | 0.97 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 47.2 ms | 2.2 ms | 2.3 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 5.7 ms | 319 us | 23 B | 1.00 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.7 ms | 217 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 37.9 ms | 1.2 ms | 741.5 KB | 0.66 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 57.6 ms | 6.9 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 11.9 ms | 1.1 ms | 38 B | 0.82 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 14.5 ms | 722 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 74.3 ms | 2.4 ms | 1.4 MB | 0.75 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 99.4 ms | 6.1 ms | 9.1 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 118 | 350 | 336 | 2.95x | 2.84x | 50 B | 9 B | 1.22x |  |
| DrawScene | SkiaSharp | 78.1 | 349 | 276 | 4.46x | 3.53x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 21.8 | 52.7 | 53.9 | 2.41x | 2.47x | 370.9 KB | 370.7 KB | 1.34x |  |
| LoadResizeSave | SkiaSharp | 21.2 | 34.7 | 40.2 | 1.64x | 1.90x | 2.3 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 118 | 350 | 336 | 148% | 71% |
| DrawScene | SkiaSharp | 78.1 | 349 | 276 | 223% | 88% |
| LoadResizeSave | SDM new | 21.8 | 52.7 | 53.9 | 121% | 62% |
| LoadResizeSave | SkiaSharp | 21.2 | 34.7 | 40.2 | 82% | 47% |
