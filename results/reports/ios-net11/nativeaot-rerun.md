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
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/38D18E80-BD3C-4317-AD9C-F364A4274AA7/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net11.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm= PublishAot=true PublishReadyToRun= _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 11.0.101
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/38D18E80-BD3C-4317-AD9C-F364A4274AA7/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/38D18E80-BD3C-4317-AD9C-F364A4274AA7/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 190 ms (0.59x) | 323 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 20.2 ms (1.45x) | 14.0 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 8.1 ms (0.91x) | 8.9 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 11.3 ms (0.75x) | 15.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 20.4 ms (0.84x) | 24.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.4 ms (1.00x) | 10.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 14.8 ms (1.06x) | 13.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 88.0 ms (0.74x) | 120 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 76.7 ms (1.27x) | 60.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 70.0 ms (0.81x) | 86.1 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 216 ms (0.88x) | 245 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 137 ms (0.94x) | 145 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 182 ms (1.01x) | 181 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.5 ms (1.01x) | 21.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 13.7 ms (0.99x) | 13.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 16.4 ms (0.80x) | 20.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.3 ms (0.80x) | 4.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.3 ms (1.10x) | 2.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.1 ms (0.79x) | 2.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 19.3 ms (1.04x) | 18.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 8.4 ms (0.91x) | 9.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 9.9 ms (0.72x) | 13.8 ms |
| JpegDecode | - | 166 ms (0.93x) | 178 ms |
| FillPolygon | Case=all-states | 29.4 ms (1.27x) | 23.2 ms |
| FillPolygon | Case=mississippi | 462 us (1.36x) | 340 us |
| FillPolygon | Case=utah | 361 us (1.77x) | 204 us |
| DrawText | Case=Decorated | 525 us (1.59x) | 331 us |
| DrawText | Case=Outlined | 14.6 ms (1.40x) | 10.4 ms |
| DrawText | Case=Plain | 460 us (1.75x) | 263 us |
| DrawText | Case=RepeatedGlyphs | 464 us (1.74x) | 267 us |
| DrawShapes | Case=DrawBeziers | 7.7 ms (1.32x) | 5.8 ms |
| DrawShapes | Case=DrawPolygon | 1.2 ms (1.38x) | 887 us |
| DrawShapes | Case=EllipseStressTest | 10.5 ms (1.19x) | 8.9 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.4 ms (1.13x) | 2.1 ms |
| DrawShapes | Case=FillRectangle | 786 us (0.96x) | 816 us |
| DrawShapes | Case=FillWithPattern | 272 us (0.55x) | 491 us |
| MapRender | - | 27.8 ms (1.01x) | 27.4 ms |
| UiFrame | Case=AnimationTick | 3.5 ms (1.01x) | 3.5 ms |
| UiFrame | Case=DataGrid | 5.7 ms (2.82x) | 2.0 ms |
| UiFrame | Case=DirtyRegion | 202 us (1.57x) | 129 us |
| UiFrame | Case=Effects | 8.6 ms (0.54x) | 15.8 ms |
| UiFrame | Case=OpacityLayers | 9.6 ms (1.29x) | 7.5 ms |
| UiFrame | Case=WindowFrame-1080p | 4.0 ms (0.92x) | 4.3 ms |
| UiFrame | Case=WindowFrame-4K | 8.2 ms (0.51x) | 16.1 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 7.5 ms (0.98x) | 7.7 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.6 ms (0.79x) | 9.6 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 11.1 ms (0.72x) | 15.5 ms |
| ComplexVector | - | 129 ms |  |
| Processing | Case=Crop | 108 us (0.23x) | 465 us |
| Processing | Case=Resize | 3.8 ms (1.21x) | 3.2 ms |
| Processing | Case=Rotate | 9.7 ms (0.78x) | 12.5 ms |
| Processing | Case=Skew | 5.8 ms (0.52x) | 11.2 ms |
| GaussianBlur | - |  | 76.7 ms |
| Throughput | Workers=1, Workload=DrawScene | 6.6 ms (1.40x) | 4.7 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 36.0 ms (1.01x) | 35.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 7.4 ms (1.08x) | 6.9 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 45.6 ms (1.03x) | 44.3 ms |
| Throughput | Workers=4, Workload=DrawScene | 10.1 ms (0.98x) | 10.3 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 97.1 ms (1.30x) | 74.6 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 190 ms | 9.4 ms | 21.6 MB | 0.59 |  |
| - | SkiaSharp | 323 ms | 10.8 ms | 6.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 238 ms | 6.9 ms | 6.7 KB | 0.73 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 20.2 ms | 2.0 ms | 4.9 MB | 1.45 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 14.0 ms | 126 us | 329 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 8.1 ms | 268 us | 4.9 MB | 0.91 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.9 ms | 466 us | 328 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 11.3 ms | 941 us | 4.9 MB | 0.75 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 15.2 ms | 1.4 ms | 328 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 20.4 ms | 3.9 ms | 4.9 MB | 0.84 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 24.4 ms | 662 us | 330 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.4 ms | 281 us | 4.9 MB | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.4 ms | 191 us | 328 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 14.8 ms | 1.1 ms | 4.9 MB | 1.06 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 13.9 ms | 546 us | 329 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 88.0 ms | 2.9 ms | 30.6 MB | 0.74 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 120 ms | 1.8 ms | 334 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 76.7 ms | 9.8 ms | 30.6 MB | 1.27 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 60.6 ms | 2.5 ms | 332 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 70.0 ms | 1.5 ms | 30.6 MB | 0.81 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 86.1 ms | 4.7 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 216 ms | 12.9 ms | 60.2 MB | 0.88 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 245 ms | 17.1 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 137 ms | 13.2 ms | 60.2 MB | 0.94 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 145 ms | 7.7 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 182 ms | 14.6 ms | 60.2 MB | 1.01 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 181 ms | 10.3 ms | 340 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 21.5 ms | 987 us | 8.1 MB | 1.01 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.3 ms | 91.0 us | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 13.7 ms | 334 us | 8.1 MB | 0.99 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 13.8 ms | 107 us | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 16.4 ms | 480 us | 8.1 MB | 0.80 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 20.4 ms | 1.7 ms | 329 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.3 ms | 68.4 us | 912.7 KB | 0.80 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 4.1 ms | 62.6 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.3 ms | 112 us | 912.7 KB | 1.10 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.1 ms | 41.9 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.1 ms | 36.7 us | 912.7 KB | 0.79 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.7 ms | 105 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 19.3 ms | 1.1 ms | 4.9 MB | 1.04 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 18.5 ms | 548 us | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 8.4 ms | 127 us | 4.9 MB | 0.91 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 9.3 ms | 319 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 9.9 ms | 268 us | 4.9 MB | 0.72 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 13.8 ms | 654 us | 329 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 166 ms | 2.8 ms | 10.1 MB | 0.93 |  |
| - | SkiaSharp | 178 ms | 10.1 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 29.4 ms | 2.9 ms | 2 B | 1.27 |  |
| Case=all-states | SkiaSharp | 23.2 ms | 1.5 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 462 us | 36.1 us | 0 B | 1.36 |  |
| Case=mississippi | SkiaSharp | 340 us | 40.3 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 361 us | 29.5 us | 0 B | 1.77 |  |
| Case=utah | SkiaSharp | 204 us | 11.6 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 525 us | 73.2 us | 1.2 KB | 1.59 |  |
| Case=Decorated | SkiaSharp | 331 us | 20.9 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 14.6 ms | 571 us | 2.2 MB | 1.40 |  |
| Case=Outlined | SkiaSharp | 10.4 ms | 264 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 460 us | 17.7 us | 0 B | 1.75 |  |
| Case=Plain | SkiaSharp | 263 us | 13.0 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 464 us | 15.8 us | 0 B | 1.74 |  |
| Case=RepeatedGlyphs | SkiaSharp | 267 us | 7.2 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 7.7 ms | 227 us | 0 B | 1.32 |  |
| Case=DrawBeziers | SkiaSharp | 5.8 ms | 385 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.2 ms | 43.9 us | 0 B | 1.38 |  |
| Case=DrawPolygon | SkiaSharp | 887 us | 50.9 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 10.5 ms | 363 us | 0 B | 1.19 |  |
| Case=EllipseStressTest | SkiaSharp | 8.9 ms | 341 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.4 ms | 149 us | 6.4 KB | 1.13 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.1 ms | 120 us | 872 B | 1.00 |  |
| Case=FillRectangle | SDM new | 786 us | 32.1 us | 0 B | 0.96 |  |
| Case=FillRectangle | SkiaSharp | 816 us | 47.2 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 272 us | 9.4 us | 408 B | 0.55 |  |
| Case=FillWithPattern | SkiaSharp | 491 us | 16.7 us | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 27.8 ms | 1.5 ms | 57 B | 1.01 |  |
| - | SkiaSharp | 27.4 ms | 429 us | 90 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.5 ms | 37.6 us | 123.5 KB | 1.01 |  |
| Case=AnimationTick | SkiaSharp | 3.5 ms | 87.0 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 5.7 ms | 66.8 us | 315.1 KB | 2.82 |  |
| Case=DataGrid | SkiaSharp | 2.0 ms | 74.9 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 202 us | 1.2 us | 21.8 KB | 1.57 |  |
| Case=DirtyRegion | SkiaSharp | 129 us | 7.5 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 8.6 ms | 340 us | 134.6 KB | 0.54 |  |
| Case=Effects | SkiaSharp | 15.8 ms | 218 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 9.6 ms | 390 us | 176.9 KB | 1.29 |  |
| Case=OpacityLayers | SkiaSharp | 7.5 ms | 196 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.0 ms | 82.8 us | 122.0 KB | 0.92 |  |
| Case=WindowFrame-1080p | SkiaSharp | 4.3 ms | 327 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 8.2 ms | 129 us | 122.0 KB | 0.51 |  |
| Case=WindowFrame-4K | SkiaSharp | 16.1 ms | 457 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 7.5 ms | 841 us | 126.3 KB | 0.98 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 7.7 ms | 766 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 7.6 ms | 379 us | 126.3 KB | 0.79 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 9.6 ms | 397 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 11.1 ms | 506 us | 68.6 KB | 0.72 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 15.5 ms | 126 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 129 ms | 11.1 ms | 13.0 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 108 us | 5.6 us | 288 B | 0.23 |  |
| Case=Crop | SkiaSharp | 465 us | 12.2 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 3.8 ms | 218 us | 157.1 KB | 1.21 |  |
| Case=Resize | SkiaSharp | 3.2 ms | 37.3 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 9.7 ms | 178 us | 200.6 KB | 0.78 |  |
| Case=Rotate | SkiaSharp | 12.5 ms | 199 us | 273 B | 1.00 |  |
| Case=Skew | SDM new | 5.8 ms | 171 us | 104.3 KB | 0.52 |  |
| Case=Skew | SkiaSharp | 11.2 ms | 587 us | 272 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 76.7 ms | 1.4 ms | 382 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 6.6 ms | 699 us | 32 B | 1.40 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 4.7 ms | 278 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 36.0 ms | 1.3 ms | 370.7 KB | 1.01 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 35.7 ms | 1.6 ms | 2.3 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 7.4 ms | 651 us | 28 B | 1.08 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 6.9 ms | 97.0 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 45.6 ms | 1.1 ms | 741.4 KB | 1.03 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 44.3 ms | 345 us | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 10.1 ms | 420 us | 51 B | 0.98 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 10.3 ms | 134 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 97.1 ms | 11.2 ms | 1.4 MB | 1.30 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 74.6 ms | 5.8 ms | 9.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 151 | 269 | 397 | 1.77x | 2.62x | 32 B | 12 B | 1.02x |  |
| DrawScene | SkiaSharp | 212 | 291 | 388 | 1.37x | 1.83x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 27.8 | 43.8 | 41.2 | 1.58x | 1.48x | 370.7 KB | 370.7 KB | 0.77x |  |
| LoadResizeSave | SkiaSharp | 28.0 | 45.2 | 53.6 | 1.61x | 1.91x | 2.3 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 151 | 269 | 397 | 89% | 66% |
| DrawScene | SkiaSharp | 212 | 291 | 388 | 69% | 46% |
| LoadResizeSave | SDM new | 27.8 | 43.8 | 41.2 | 79% | 37% |
| LoadResizeSave | SkiaSharp | 28.0 | 45.2 | 53.6 | 81% | 48% |
