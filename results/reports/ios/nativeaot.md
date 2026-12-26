# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   6bf3ad42e76730d577fd77318768f4fa3ae202a6
run:      https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52018129816
machine:  iOS Simulator, not an iPhone: iPhone 17 Pro, iOS-26-5
          mac:     VirtualMac2,1, Apple M1 (Virtual), 3 cores, 7 GB
          macos:   macOS 26.7.3, Xcode 26.6 Build version 17F113
device: iOS Simulator: sdm-bench (iPhone18,1), runtime 26.5 (23F77), on host VirtualMac2,1
ios: iOS 26.5
abi: process Arm64, OS Arm64, iOS 26.5.0
cpu: Apple M1 (Virtual), 3 logical cores (3 performance + 0 efficiency), memory 7 GB
runtime: .NET 10.0.16 (NativeAOT), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build: BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler= MtouchUseLlvm=true PublishAot=true _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc: server False, latency Interactive
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/ECF83BBF-E49F-4342-B618-2452C31F3CA2/data/Containers/Bundle/Application/CC15DC8B-9DB6-42C2-A7CA-7C36F9B50D27/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm=true PublishAot=true _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 11.0.101, net10.0-ios
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/ECF83BBF-E49F-4342-B618-2452C31F3CA2/data/Containers/Bundle/Application/CC15DC8B-9DB6-42C2-A7CA-7C36F9B50D27/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/ECF83BBF-E49F-4342-B618-2452C31F3CA2/data/Containers/Bundle/Application/CC15DC8B-9DB6-42C2-A7CA-7C36F9B50D27/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 618 ms (1.68x) | 367 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 18.6 ms (0.73x) | 25.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.8 ms (1.13x) | 10.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 15.3 ms (1.18x) | 13.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 27.4 ms (0.50x) | 54.5 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 13.1 ms (0.98x) | 13.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 18.0 ms (0.70x) | 25.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 116 ms (0.57x) | 202 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 99.5 ms (1.20x) | 82.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 98.1 ms (0.84x) | 117 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 243 ms (1.01x) | 241 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 204 ms (1.45x) | 140 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 234 ms (1.30x) | 181 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 30.9 ms (0.88x) | 35.1 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 27.1 ms (1.46x) | 18.6 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 27.2 ms (1.20x) | 22.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 6.8 ms (1.07x) | 6.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.5 ms (0.90x) | 2.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.1 ms (0.89x) | 3.5 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 20.1 ms (0.95x) | 21.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 15.6 ms (1.10x) | 14.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 16.5 ms (0.80x) | 20.7 ms |
| JpegDecode | - | 239 ms (0.93x) | 257 ms |
| FillPolygon | Case=all-states | 44.9 ms (1.04x) | 43.1 ms |
| FillPolygon | Case=mississippi | 592 us (1.61x) | 366 us |
| FillPolygon | Case=utah | 800 us (1.74x) | 461 us |
| DrawText | Case=Decorated | 707 us (1.08x) | 657 us |
| DrawText | Case=Outlined | 42.5 ms (1.79x) | 23.7 ms |
| DrawText | Case=Plain | 559 us (1.31x) | 426 us |
| DrawText | Case=RepeatedGlyphs | 670 us (1.24x) | 540 us |
| DrawShapes | Case=DrawBeziers | 13.8 ms (1.62x) | 8.5 ms |
| DrawShapes | Case=DrawPolygon | 1.6 ms (0.93x) | 1.7 ms |
| DrawShapes | Case=EllipseStressTest | 29.8 ms (2.35x) | 12.7 ms |
| DrawShapes | Case=FillPathGradientBrush | 5.6 ms (1.89x) | 2.9 ms |
| DrawShapes | Case=FillRectangle | 1.6 ms (0.86x) | 1.9 ms |
| DrawShapes | Case=FillWithPattern | 489 us (0.75x) | 654 us |
| MapRender | - | 29.5 ms (0.80x) | 36.8 ms |
| UiFrame | Case=AnimationTick | 6.3 ms (1.04x) | 6.1 ms |
| UiFrame | Case=DataGrid | 10.5 ms (3.56x) | 2.9 ms |
| UiFrame | Case=DirtyRegion | 284 us (1.62x) | 175 us |
| UiFrame | Case=Effects | 50.4 ms (1.86x) | 27.1 ms |
| UiFrame | Case=OpacityLayers | 14.6 ms (1.04x) | 14.1 ms |
| UiFrame | Case=WindowFrame-1080p | 6.7 ms (1.23x) | 5.5 ms |
| UiFrame | Case=WindowFrame-4K | 15.3 ms (0.80x) | 19.2 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 9.2 ms (0.95x) | 9.7 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 8.8 ms (0.58x) | 15.3 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 19.3 ms (0.89x) | 21.6 ms |
| ComplexVector | - | 554 ms |  |
| Processing | Case=Crop | 139 us (0.18x) | 779 us |
| Processing | Case=Resize | 24.4 ms (3.25x) | 7.5 ms |
| Processing | Case=Rotate | 30.5 ms (1.40x) | 21.8 ms |
| Processing | Case=Skew | 31.4 ms (1.39x) | 22.7 ms |
| GaussianBlur | - |  | 127 ms |
| Throughput | Workers=1, Workload=DrawScene | 12.9 ms (0.96x) | 13.4 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 60.4 ms (0.91x) | 66.0 ms |
| Throughput | Workers=2, Workload=DrawScene | 26.4 ms (2.25x) | 11.7 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 117 ms (1.97x) | 59.4 ms |
| Throughput | Workers=4, Workload=DrawScene | 27.2 ms (2.05x) | 13.3 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 104 ms (0.91x) | 113 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 618 ms | 313 ms | 21.6 MB | 1.68 |  |
| - | SkiaSharp | 367 ms | 7.1 ms | 6.7 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 259 ms | 10.6 ms | 6.7 KB | 0.70 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 18.6 ms | 1.4 ms | 4.9 MB | 0.73 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 25.6 ms | 2.1 ms | 329 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.8 ms | 815 us | 4.9 MB | 1.13 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 10.5 ms | 939 us | 329 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 15.3 ms | 1000 us | 4.9 MB | 1.18 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 13.0 ms | 449 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 27.4 ms | 2.0 ms | 4.9 MB | 0.50 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 54.5 ms | 4.4 ms | 332 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 13.1 ms | 628 us | 4.9 MB | 0.98 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 13.4 ms | 346 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 18.0 ms | 2.3 ms | 4.9 MB | 0.70 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 25.6 ms | 2.5 ms | 329 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 116 ms | 8.9 ms | 30.6 MB | 0.57 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 202 ms | 35.1 ms | 340 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 99.5 ms | 6.5 ms | 30.6 MB | 1.20 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 82.9 ms | 5.0 ms | 334 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 98.1 ms | 10.0 ms | 30.6 MB | 0.84 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 117 ms | 3.1 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 243 ms | 19.7 ms | 60.2 MB | 1.01 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 241 ms | 16.2 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 204 ms | 41.6 ms | 60.2 MB | 1.45 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 140 ms | 8.0 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 234 ms | 38.5 ms | 60.2 MB | 1.30 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 181 ms | 14.4 ms | 340 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 30.9 ms | 2.7 ms | 8.1 MB | 0.88 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 35.1 ms | 4.7 ms | 330 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 27.1 ms | 5.8 ms | 8.1 MB | 1.46 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 18.6 ms | 1.8 ms | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 27.2 ms | 1.9 ms | 8.1 MB | 1.20 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 22.6 ms | 1.4 ms | 330 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 6.8 ms | 912 us | 912.8 KB | 1.07 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.4 ms | 527 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.5 ms | 255 us | 912.8 KB | 0.90 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.8 ms | 280 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.1 ms | 177 us | 912.8 KB | 0.89 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 3.5 ms | 318 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 20.1 ms | 1.2 ms | 4.9 MB | 0.95 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 21.3 ms | 1.2 ms | 330 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 15.6 ms | 2.1 ms | 4.9 MB | 1.10 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 14.2 ms | 2.0 ms | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 16.5 ms | 1.4 ms | 4.9 MB | 0.80 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 20.7 ms | 1.9 ms | 329 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 239 ms | 3.5 ms | 10.1 MB | 0.93 |  |
| - | SkiaSharp | 257 ms | 22.1 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 44.9 ms | 6.7 ms | 4 B | 1.04 |  |
| Case=all-states | SkiaSharp | 43.1 ms | 5.5 ms | 4 B | 1.00 |  |
| Case=mississippi | SDM new | 592 us | 66.1 us | 0 B | 1.61 |  |
| Case=mississippi | SkiaSharp | 366 us | 59.9 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 800 us | 97.6 us | 0 B | 1.74 |  |
| Case=utah | SkiaSharp | 461 us | 164 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 707 us | 64.1 us | 1.2 KB | 1.08 |  |
| Case=Decorated | SkiaSharp | 657 us | 81.4 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 42.5 ms | 18.9 ms | 2.2 MB | 1.79 |  |
| Case=Outlined | SkiaSharp | 23.7 ms | 1.9 ms | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 559 us | 45.0 us | 0 B | 1.31 |  |
| Case=Plain | SkiaSharp | 426 us | 38.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 670 us | 84.7 us | 0 B | 1.24 |  |
| Case=RepeatedGlyphs | SkiaSharp | 540 us | 35.1 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 13.8 ms | 1.2 ms | 0 B | 1.62 |  |
| Case=DrawBeziers | SkiaSharp | 8.5 ms | 1.6 ms | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.6 ms | 142 us | 0 B | 0.93 |  |
| Case=DrawPolygon | SkiaSharp | 1.7 ms | 174 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 29.8 ms | 6.1 ms | 1 B | 2.35 |  |
| Case=EllipseStressTest | SkiaSharp | 12.7 ms | 563 us | 1 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 5.6 ms | 897 us | 6.4 KB | 1.89 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.9 ms | 91.1 us | 864 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.6 ms | 108 us | 0 B | 0.86 |  |
| Case=FillRectangle | SkiaSharp | 1.9 ms | 172 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 489 us | 40.5 us | 408 B | 0.75 |  |
| Case=FillWithPattern | SkiaSharp | 654 us | 31.7 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 29.5 ms | 1.7 ms | 58 B | 0.80 |  |
| - | SkiaSharp | 36.8 ms | 2.4 ms | 83 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.3 ms | 761 us | 123.5 KB | 1.04 |  |
| Case=AnimationTick | SkiaSharp | 6.1 ms | 422 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 10.5 ms | 616 us | 315.1 KB | 3.56 |  |
| Case=DataGrid | SkiaSharp | 2.9 ms | 95.8 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 284 us | 7.3 us | 21.8 KB | 1.62 |  |
| Case=DirtyRegion | SkiaSharp | 175 us | 11.5 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 50.4 ms | 1.4 ms | 134.7 KB | 1.86 |  |
| Case=Effects | SkiaSharp | 27.1 ms | 2.7 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 14.6 ms | 636 us | 176.9 KB | 1.04 |  |
| Case=OpacityLayers | SkiaSharp | 14.1 ms | 916 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 6.7 ms | 545 us | 122.0 KB | 1.23 |  |
| Case=WindowFrame-1080p | SkiaSharp | 5.5 ms | 312 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 15.3 ms | 1.9 ms | 122.0 KB | 0.80 |  |
| Case=WindowFrame-4K | SkiaSharp | 19.2 ms | 1.7 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 9.2 ms | 1.7 ms | 126.3 KB | 0.95 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 9.7 ms | 686 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 8.8 ms | 767 us | 126.3 KB | 0.58 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 15.3 ms | 785 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 19.3 ms | 3.6 ms | 68.6 KB | 0.89 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 21.6 ms | 1.3 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 554 ms | 108 ms | 13.0 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 139 us | 10.5 us | 289 B | 0.18 |  |
| Case=Crop | SkiaSharp | 779 us | 33.6 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 24.4 ms | 12.0 ms | 157.1 KB | 3.25 |  |
| Case=Resize | SkiaSharp | 7.5 ms | 288 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 30.5 ms | 8.1 ms | 202.8 KB | 1.40 |  |
| Case=Rotate | SkiaSharp | 21.8 ms | 2.2 ms | 266 B | 1.00 |  |
| Case=Skew | SDM new | 31.4 ms | 8.9 ms | 104.3 KB | 1.39 |  |
| Case=Skew | SkiaSharp | 22.7 ms | 3.0 ms | 265 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 127 ms | 12.2 ms | 374 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 12.9 ms | 1.5 ms | 55 B | 0.96 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 13.4 ms | 1.5 ms | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 60.4 ms | 8.4 ms | 371.0 KB | 0.91 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 66.0 ms | 9.7 ms | 2.3 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 26.4 ms | 5.2 ms | 67 B | 2.25 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 11.7 ms | 771 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 117 ms | 16.8 ms | 741.7 KB | 1.97 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 59.4 ms | 1.5 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 27.2 ms | 5.4 ms | 101 B | 2.05 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 13.3 ms | 1.3 ms | 33.2 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 104 ms | 12.5 ms | 1.4 MB | 0.91 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 113 ms | 12.2 ms | 9.2 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 77.6 | 75.7 | 147 | 0.97x | 1.89x | 55 B | 25 B | 0.49x |  |
| DrawScene | SkiaSharp | 74.4 | 170 | 301 | 2.29x | 4.04x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 16.6 | 17.1 | 38.6 | 1.03x | 2.33x | 371.0 KB | 370.8 KB | 1.10x |  |
| LoadResizeSave | SkiaSharp | 15.1 | 33.6 | 35.2 | 2.22x | 2.33x | 2.3 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 77.6 | 75.7 | 147 | 49% | 47% |
| DrawScene | SkiaSharp | 74.4 | 170 | 301 | 114% | 101% |
| LoadResizeSave | SDM new | 16.6 | 17.1 | 38.6 | 52% | 58% |
| LoadResizeSave | SkiaSharp | 15.1 | 33.6 | 35.2 | 111% | 58% |
