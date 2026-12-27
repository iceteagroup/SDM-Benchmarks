# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   b27bda60704cfee51738295bca4504ac0c1ebd39
run:      https://github.com/iceteagroup/SDM-Benchmarks/actions/runs/52026592677
machine:  iOS Simulator, not an iPhone: iPhone-17-Pro, iOS-27-2
          mac:     VirtualMac2,1, Apple M1 (Virtual), 3 cores, 7 GB
          macos:   macOS 27.0.1, Xcode 27.2 Build version 27B52
device: iOS Simulator: sdm-bench (iPhone18,1), runtime 27.2 (24B8117), on host VirtualMac2,1
ios: iOS 27.2
abi: process Arm64, OS Arm64, iOS 27.2.0
cpu: Apple M1 (Virtual), 3 logical cores (3 performance + 0 efficiency), memory 7 GB
runtime: .NET 10.0.16 (Mono), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build: MtouchLink= TrimMode=partial MtouchDebug= Optimize=true _IsPublishing= PublishReadyToRun= PublishTrimmed= MtouchUseLlvm=true PublishAot= BenchConfig=default Configuration=Release RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler= TargetFramework=net10.0-ios
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc: server False, latency Batch
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/21E91994-78E3-4A35-A551-E338CE9BA384/data/Containers/Bundle/Application/5E7A25C5-4B64-4E0E-A7EA-A7803F862DB5/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= PublishReadyToRun= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 10.0.405
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/21E91994-78E3-4A35-A551-E338CE9BA384/data/Containers/Bundle/Application/5E7A25C5-4B64-4E0E-A7EA-A7803F862DB5/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/21E91994-78E3-4A35-A551-E338CE9BA384/data/Containers/Bundle/Application/5E7A25C5-4B64-4E0E-A7EA-A7803F862DB5/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 159 ms (0.62x) | 256 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 17.1 ms (0.99x) | 17.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 14.0 ms (1.66x) | 8.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 14.3 ms (1.28x) | 11.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 20.4 ms (0.30x) | 68.6 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 16.8 ms (0.62x) | 27.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 16.3 ms (0.39x) | 41.8 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 100 ms (0.89x) | 113 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 106 ms (1.30x) | 81.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 83.3 ms (0.94x) | 88.5 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 270 ms (1.37x) | 197 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 428 ms (2.42x) | 177 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 848 ms (5.74x) | 148 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 45.9 ms (1.69x) | 27.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 28.1 ms (1.81x) | 15.5 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 32.4 ms (1.41x) | 22.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 4.3 ms (0.78x) | 5.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 35.1 ms (14.33x) | 2.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 3.9 ms (1.21x) | 3.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 17.8 ms (0.97x) | 18.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 13.5 ms (1.70x) | 7.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 14.6 ms (1.22x) | 11.9 ms |
| JpegDecode | - | 431 ms (1.76x) | 245 ms |
| FillPolygon | Case=all-states | 41.2 ms (1.76x) | 23.3 ms |
| FillPolygon | Case=mississippi | 433 us (1.54x) | 281 us |
| FillPolygon | Case=utah | 362 us (1.83x) | 198 us |
| DrawText | Case=Decorated | 820 us (2.29x) | 358 us |
| DrawText | Case=Outlined | 33.8 ms (3.31x) | 10.2 ms |
| DrawText | Case=Plain | 744 us (2.71x) | 275 us |
| DrawText | Case=RepeatedGlyphs | 828 us (2.76x) | 300 us |
| DrawShapes | Case=DrawBeziers | 9.2 ms (2.53x) | 3.6 ms |
| DrawShapes | Case=DrawPolygon | 1.2 ms (1.41x) | 849 us |
| DrawShapes | Case=EllipseStressTest | 29.4 ms (2.90x) | 10.1 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.2 ms (1.31x) | 2.4 ms |
| DrawShapes | Case=FillRectangle | 659 us (0.86x) | 765 us |
| DrawShapes | Case=FillWithPattern | 386 us (0.51x) | 754 us |
| MapRender | - | 30.7 ms (1.12x) | 27.5 ms |
| UiFrame | Case=AnimationTick | 8.3 ms (2.20x) | 3.8 ms |
| UiFrame | Case=DataGrid | 9.8 ms (4.26x) | 2.3 ms |
| UiFrame | Case=DirtyRegion | 369 us (2.22x) | 166 us |
| UiFrame | Case=Effects | 17.5 ms (0.94x) | 18.6 ms |
| UiFrame | Case=OpacityLayers | 22.5 ms (2.74x) | 8.2 ms |
| UiFrame | Case=WindowFrame-1080p | 6.5 ms (1.84x) | 3.5 ms |
| UiFrame | Case=WindowFrame-4K | 13.0 ms (0.93x) | 14.0 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 7.3 ms (1.06x) | 6.9 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 10.3 ms (1.05x) | 9.8 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 15.1 ms (0.92x) | 16.3 ms |
| ComplexVector | - | 434 ms |  |
| Processing | Case=Crop | 135 us (0.23x) | 584 us |
| Processing | Case=Resize | 17.5 ms (4.94x) | 3.5 ms |
| Processing | Case=Rotate | 36.9 ms (3.03x) | 12.2 ms |
| Processing | Case=Skew | 25.1 ms (2.49x) | 10.0 ms |
| GaussianBlur | - |  | 77.8 ms |
| Throughput | Workers=1, Workload=DrawScene | 6.7 ms (1.74x) | 3.9 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 40.4 ms (1.28x) | 31.5 ms |
| Throughput | Workers=2, Workload=DrawScene | 10.7 ms (3.03x) | 3.5 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 49.9 ms (1.53x) | 32.6 ms |
| Throughput | Workers=4, Workload=DrawScene | 21.0 ms (3.07x) | 6.8 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 78.4 ms (1.45x) | 53.9 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 159 ms | 898 us | 25.4 MB | 0.62 |  |
| - | SkiaSharp | 256 ms | 2.3 ms | 7.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 196 ms | 6.4 ms | 7.4 KB | 0.77 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 17.1 ms | 241 us | 4.9 MB | 0.99 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 17.2 ms | 1.7 ms | 434 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 14.0 ms | 581 us | 4.9 MB | 1.66 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 8.4 ms | 223 us | 427 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 14.3 ms | 366 us | 4.9 MB | 1.28 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 11.1 ms | 512 us | 436 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 20.4 ms | 1.0 ms | 5.0 MB | 0.30 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 68.6 ms | 6.5 ms | 527 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 16.8 ms | 1.1 ms | 4.9 MB | 0.62 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 27.1 ms | 2.2 ms | 453 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 16.3 ms | 269 us | 4.9 MB | 0.39 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 41.8 ms | 8.1 ms | 480 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 100 ms | 6.0 ms | 30.7 MB | 0.89 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 113 ms | 8.5 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 106 ms | 5.8 ms | 30.6 MB | 1.30 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 81.1 ms | 10.4 ms | 491 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 83.3 ms | 1.1 ms | 30.6 MB | 0.94 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 88.5 ms | 6.2 ms | 544 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 270 ms | 27.0 ms | 60.5 MB | 1.37 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 197 ms | 6.2 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 428 ms | 163 ms | 60.3 MB | 2.42 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 177 ms | 33.5 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 848 ms | 364 ms | 60.3 MB | 5.74 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 148 ms | 3.4 ms | 750 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 45.9 ms | 14.8 ms | 8.2 MB | 1.69 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 27.2 ms | 1.5 ms | 461 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 28.1 ms | 3.8 ms | 8.2 MB | 1.81 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 15.5 ms | 840 us | 446 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 32.4 ms | 5.2 ms | 8.1 MB | 1.41 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 22.9 ms | 1.5 ms | 444 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 4.3 ms | 17.8 us | 916.1 KB | 0.78 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 5.5 ms | 776 us | 427 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 35.1 ms | 12.2 ms | 925.3 KB | 14.33 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.4 ms | 287 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 3.9 ms | 766 us | 922.3 KB | 1.21 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 3.2 ms | 222 us | 424 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 17.8 ms | 820 us | 4.9 MB | 0.97 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 18.3 ms | 858 us | 445 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 13.5 ms | 640 us | 4.9 MB | 1.70 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 7.9 ms | 68.9 us | 449 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 14.6 ms | 422 us | 5.0 MB | 1.22 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 11.9 ms | 1.3 ms | 432 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 431 ms | 17.8 ms | 39.6 MB | 1.76 |  |
| - | SkiaSharp | 245 ms | 73.6 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 41.2 ms | 4.4 ms | 4.2 MB | 1.76 |  |
| Case=all-states | SkiaSharp | 23.3 ms | 1.9 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 433 us | 41.6 us | 8.3 KB | 1.54 |  |
| Case=mississippi | SkiaSharp | 281 us | 26.6 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 362 us | 9.4 us | 240 B | 1.83 |  |
| Case=utah | SkiaSharp | 198 us | 13.3 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 820 us | 43.8 us | 7.3 KB | 2.29 |  |
| Case=Decorated | SkiaSharp | 358 us | 23.1 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 33.8 ms | 1.1 ms | 9.3 MB | 3.31 |  |
| Case=Outlined | SkiaSharp | 10.2 ms | 58.3 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 744 us | 16.2 us | 0 B | 2.71 |  |
| Case=Plain | SkiaSharp | 275 us | 11.8 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 828 us | 17.0 us | 0 B | 2.76 |  |
| Case=RepeatedGlyphs | SkiaSharp | 300 us | 30.0 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 9.2 ms | 467 us | 274.7 KB | 2.53 |  |
| Case=DrawBeziers | SkiaSharp | 3.6 ms | 143 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.2 ms | 60.6 us | 21.8 KB | 1.41 |  |
| Case=DrawPolygon | SkiaSharp | 849 us | 47.5 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 29.4 ms | 2.9 ms | 1.6 MB | 2.90 |  |
| Case=EllipseStressTest | SkiaSharp | 10.1 ms | 985 us | 1 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.2 ms | 232 us | 6.8 KB | 1.31 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 330 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 659 us | 41.7 us | 0 B | 0.86 |  |
| Case=FillRectangle | SkiaSharp | 765 us | 45.2 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 386 us | 42.2 us | 9.1 KB | 0.51 |  |
| Case=FillWithPattern | SkiaSharp | 754 us | 130 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 30.7 ms | 1.4 ms | 2.5 MB | 1.12 |  |
| - | SkiaSharp | 27.5 ms | 1.3 ms | 82 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 8.3 ms | 627 us | 201.2 KB | 2.20 |  |
| Case=AnimationTick | SkiaSharp | 3.8 ms | 245 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 9.8 ms | 561 us | 334.3 KB | 4.26 |  |
| Case=DataGrid | SkiaSharp | 2.3 ms | 94.4 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 369 us | 13.1 us | 36.9 KB | 2.22 |  |
| Case=DirtyRegion | SkiaSharp | 166 us | 14.0 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 17.5 ms | 2.9 ms | 338.3 KB | 0.94 |  |
| Case=Effects | SkiaSharp | 18.6 ms | 1.1 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 22.5 ms | 265 us | 346.9 KB | 2.74 |  |
| Case=OpacityLayers | SkiaSharp | 8.2 ms | 135 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 6.5 ms | 122 us | 198.3 KB | 1.84 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.5 ms | 184 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 13.0 ms | 46.2 us | 202.1 KB | 0.93 |  |
| Case=WindowFrame-4K | SkiaSharp | 14.0 ms | 946 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 7.3 ms | 52.1 us | 389.1 KB | 1.06 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.9 ms | 393 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 10.3 ms | 439 us | 404.3 KB | 1.05 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 9.8 ms | 434 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 15.1 ms | 53.2 us | 427.0 KB | 0.92 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 16.3 ms | 685 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 434 ms | 8.9 ms | 57.7 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 135 us | 5.3 us | 288 B | 0.23 |  |
| Case=Crop | SkiaSharp | 584 us | 45.5 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 17.5 ms | 2.3 ms | 153.9 KB | 4.94 |  |
| Case=Resize | SkiaSharp | 3.5 ms | 122 us | 248 B | 1.00 |  |
| Case=Rotate | SDM new | 36.9 ms | 10.8 ms | 169.3 KB | 3.03 |  |
| Case=Rotate | SkiaSharp | 12.2 ms | 622 us | 265 B | 1.00 |  |
| Case=Skew | SDM new | 25.1 ms | 2.6 ms | 89.0 KB | 2.49 |  |
| Case=Skew | SkiaSharp | 10.0 ms | 445 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 77.8 ms | 3.0 ms | 372 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 6.7 ms | 135 us | 355.6 KB | 1.74 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.9 ms | 128 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 40.4 ms | 1.2 ms | 544.2 KB | 1.28 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 31.5 ms | 1.5 ms | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 10.7 ms | 860 us | 711.1 KB | 3.03 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.5 ms | 17.3 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 49.9 ms | 1.8 ms | 1.1 MB | 1.53 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 32.6 ms | 158 us | 4.9 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 21.0 ms | 3.2 ms | 1.4 MB | 3.07 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.8 ms | 71.3 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 78.4 ms | 6.2 ms | 3.8 MB | 1.45 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 53.9 ms | 4.1 ms | 9.7 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 150 | 187 | 191 | 1.25x | 1.28x | 355.6 KB | 355.6 KB | 0.33x |  |
| DrawScene | SkiaSharp | 259 | 567 | 587 | 2.19x | 2.26x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 24.7 | 40.0 | 51.1 | 1.62x | 2.06x | 544.2 KB | 972.3 KB | 0.69x |  |
| LoadResizeSave | SkiaSharp | 31.7 | 61.4 | 74.2 | 1.93x | 2.34x | 2.5 KB | 2.4 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 150 | 187 | 191 | 63% | 32% |
| DrawScene | SkiaSharp | 259 | 567 | 587 | 109% | 57% |
| LoadResizeSave | SDM new | 24.7 | 40.0 | 51.1 | 81% | 52% |
| LoadResizeSave | SkiaSharp | 31.7 | 61.4 | 74.2 | 97% | 58% |
