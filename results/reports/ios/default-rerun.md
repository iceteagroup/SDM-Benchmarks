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
runtime: .NET 10.0.12 (Mono), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build: PublishTrimmed= MtouchDebug= Optimize=true MtouchLink= _IsPublishing= TrimMode=partial MtouchUseLlvm=true PublishAot= BenchConfig=default Configuration=Release RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler= TargetFramework=net10.0-ios
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc: server False, latency Batch
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/FC6838E7-6573-4C78-92FA-3BD25AE9C58E/data/Containers/Bundle/Application/D033F25D-24B1-499E-9983-D221DFC42655/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 11.0.101, net10.0-ios
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/FC6838E7-6573-4C78-92FA-3BD25AE9C58E/data/Containers/Bundle/Application/D033F25D-24B1-499E-9983-D221DFC42655/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/FC6838E7-6573-4C78-92FA-3BD25AE9C58E/data/Containers/Bundle/Application/D033F25D-24B1-499E-9983-D221DFC42655/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 265 ms (0.48x) | 550 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 23.8 ms (1.54x) | 15.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 18.4 ms (1.98x) | 9.3 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 19.7 ms (1.79x) | 11.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 23.1 ms (0.83x) | 27.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 20.0 ms (1.70x) | 11.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 19.6 ms (1.25x) | 15.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 139 ms (1.08x) | 129 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 134 ms (1.57x) | 85.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 130 ms (1.46x) | 89.0 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 317 ms (1.36x) | 233 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 233 ms (1.74x) | 134 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 193 ms (1.23x) | 157 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 44.2 ms (1.40x) | 31.6 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 37.3 ms (2.21x) | 16.9 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 35.4 ms (1.59x) | 22.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 5.8 ms (1.13x) | 5.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 4.8 ms (1.99x) | 2.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 4.2 ms (1.18x) | 3.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 21.2 ms (1.20x) | 17.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 18.3 ms (1.89x) | 9.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 19.4 ms (1.69x) | 11.5 ms |
| JpegDecode | - | 413 ms (2.06x) | 200 ms |
| FillPolygon | Case=all-states | 46.7 ms (1.59x) | 29.3 ms |
| FillPolygon | Case=mississippi | 516 us (1.33x) | 389 us |
| FillPolygon | Case=utah | 451 us (1.54x) | 293 us |
| DrawText | Case=Decorated | 1.1 ms (2.32x) | 454 us |
| DrawText | Case=Outlined | 47.5 ms (4.14x) | 11.5 ms |
| DrawText | Case=Plain | 1.2 ms (3.76x) | 328 us |
| DrawText | Case=RepeatedGlyphs | 1.1 ms (3.21x) | 351 us |
| DrawShapes | Case=DrawBeziers | 11.0 ms (3.01x) | 3.6 ms |
| DrawShapes | Case=DrawPolygon | 1.6 ms (1.67x) | 970 us |
| DrawShapes | Case=EllipseStressTest | 36.9 ms (3.25x) | 11.3 ms |
| DrawShapes | Case=FillPathGradientBrush | 5.1 ms (2.12x) | 2.4 ms |
| DrawShapes | Case=FillRectangle | 826 us (0.97x) | 855 us |
| DrawShapes | Case=FillWithPattern | 410 us (0.81x) | 506 us |
| MapRender | - | 41.0 ms (0.86x) | 47.6 ms |
| UiFrame | Case=AnimationTick | 15.1 ms (2.29x) | 6.6 ms |
| UiFrame | Case=DataGrid | 14.7 ms (4.28x) | 3.4 ms |
| UiFrame | Case=DirtyRegion | 674 us (2.76x) | 244 us |
| UiFrame | Case=Effects | 63.7 ms (2.31x) | 27.5 ms |
| UiFrame | Case=OpacityLayers | 42.3 ms (3.30x) | 12.8 ms |
| UiFrame | Case=WindowFrame-1080p | 9.0 ms (1.49x) | 6.0 ms |
| UiFrame | Case=WindowFrame-4K | 33.8 ms (1.62x) | 20.9 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 18.3 ms (1.55x) | 11.8 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 23.0 ms (1.74x) | 13.3 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 27.8 ms (1.20x) | 23.2 ms |
| ComplexVector | - | 411 ms |  |
| Processing | Case=Crop | 212 us (0.31x) | 680 us |
| Processing | Case=Resize | 30.9 ms (5.54x) | 5.6 ms |
| Processing | Case=Rotate | 41.2 ms (1.94x) | 21.2 ms |
| Processing | Case=Skew | 49.2 ms (2.16x) | 22.8 ms |
| GaussianBlur | - |  | 109 ms |
| Throughput | Workers=1, Workload=DrawScene | 10.5 ms (1.47x) | 7.1 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 68.4 ms (1.30x) | 52.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 17.2 ms (1.29x) | 13.4 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 80.4 ms (0.94x) | 85.2 ms |
| Throughput | Workers=4, Workload=DrawScene | 46.5 ms (1.75x) | 26.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 139 ms (0.79x) | 176 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 265 ms | 15.8 ms | 25.4 MB | 0.48 |  |
| - | SkiaSharp | 550 ms | 85.3 ms | 7.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 255 ms | 9.4 ms | 7.4 KB | 0.46 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 23.8 ms | 1.4 ms | 4.9 MB | 1.54 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 15.5 ms | 230 us | 438 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 18.4 ms | 672 us | 4.9 MB | 1.98 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 9.3 ms | 99.0 us | 430 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 19.7 ms | 883 us | 4.9 MB | 1.79 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 11.0 ms | 98.8 us | 436 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 23.1 ms | 600 us | 4.9 MB | 0.83 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 27.8 ms | 1.5 ms | 471 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 20.0 ms | 816 us | 4.9 MB | 1.70 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 11.8 ms | 285 us | 433 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 19.6 ms | 894 us | 4.9 MB | 1.25 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 15.6 ms | 449 us | 441 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 139 ms | 6.1 ms | 30.7 MB | 1.08 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 129 ms | 5.8 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 134 ms | 2.7 ms | 30.7 MB | 1.57 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 85.3 ms | 6.2 ms | 528 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 130 ms | 5.0 ms | 30.6 MB | 1.46 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 89.0 ms | 1.2 ms | 544 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 317 ms | 20.7 ms | 60.3 MB | 1.36 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 233 ms | 8.7 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 233 ms | 9.5 ms | 60.3 MB | 1.74 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 134 ms | 8.1 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 193 ms | 15.5 ms | 60.3 MB | 1.23 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 157 ms | 4.5 ms | 750 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 44.2 ms | 3.9 ms | 8.2 MB | 1.40 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 31.6 ms | 1.1 ms | 461 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 37.3 ms | 2.1 ms | 8.1 MB | 2.21 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 16.9 ms | 747 us | 446 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 35.4 ms | 2.6 ms | 8.1 MB | 1.59 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 22.3 ms | 1.1 ms | 448 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 5.8 ms | 638 us | 915.7 KB | 1.13 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 5.2 ms | 129 us | 423 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 4.8 ms | 674 us | 917.4 KB | 1.99 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.4 ms | 74.8 us | 419 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 4.2 ms | 278 us | 915.0 KB | 1.18 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 3.6 ms | 179 us | 423 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 21.2 ms | 560 us | 4.9 MB | 1.20 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 17.6 ms | 129 us | 442 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 18.3 ms | 653 us | 4.9 MB | 1.89 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 9.7 ms | 303 us | 436 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 19.4 ms | 619 us | 4.9 MB | 1.69 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 11.5 ms | 349 us | 432 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 413 ms | 16.5 ms | 39.6 MB | 2.06 |  |
| - | SkiaSharp | 200 ms | 12.2 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 46.7 ms | 4.8 ms | 4.2 MB | 1.59 |  |
| Case=all-states | SkiaSharp | 29.3 ms | 3.0 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 516 us | 21.4 us | 8.3 KB | 1.33 |  |
| Case=mississippi | SkiaSharp | 389 us | 29.0 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 451 us | 18.9 us | 240 B | 1.54 |  |
| Case=utah | SkiaSharp | 293 us | 43.8 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 1.1 ms | 36.2 us | 7.3 KB | 2.32 |  |
| Case=Decorated | SkiaSharp | 454 us | 29.1 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 47.5 ms | 2.7 ms | 9.4 MB | 4.14 |  |
| Case=Outlined | SkiaSharp | 11.5 ms | 387 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.2 ms | 95.6 us | 0 B | 3.76 |  |
| Case=Plain | SkiaSharp | 328 us | 14.9 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 1.1 ms | 139 us | 0 B | 3.21 |  |
| Case=RepeatedGlyphs | SkiaSharp | 351 us | 16.1 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 11.0 ms | 512 us | 274.7 KB | 3.01 |  |
| Case=DrawBeziers | SkiaSharp | 3.6 ms | 131 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.6 ms | 35.5 us | 21.8 KB | 1.67 |  |
| Case=DrawPolygon | SkiaSharp | 970 us | 27.4 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 36.9 ms | 1.7 ms | 1.6 MB | 3.25 |  |
| Case=EllipseStressTest | SkiaSharp | 11.3 ms | 969 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 5.1 ms | 363 us | 6.8 KB | 2.12 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.4 ms | 187 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 826 us | 27.0 us | 0 B | 0.97 |  |
| Case=FillRectangle | SkiaSharp | 855 us | 24.0 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 410 us | 27.7 us | 9.1 KB | 0.81 |  |
| Case=FillWithPattern | SkiaSharp | 506 us | 23.8 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 41.0 ms | 3.2 ms | 2.5 MB | 0.86 |  |
| - | SkiaSharp | 47.6 ms | 7.8 ms | 83 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 15.1 ms | 2.0 ms | 206.2 KB | 2.29 |  |
| Case=AnimationTick | SkiaSharp | 6.6 ms | 782 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 14.7 ms | 1.2 ms | 337.1 KB | 4.28 |  |
| Case=DataGrid | SkiaSharp | 3.4 ms | 587 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 674 us | 63.8 us | 36.9 KB | 2.76 |  |
| Case=DirtyRegion | SkiaSharp | 244 us | 33.8 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 63.7 ms | 4.4 ms | 769.5 KB | 2.31 |  |
| Case=Effects | SkiaSharp | 27.5 ms | 3.2 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 42.3 ms | 5.5 ms | 357.9 KB | 3.30 |  |
| Case=OpacityLayers | SkiaSharp | 12.8 ms | 876 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 9.0 ms | 675 us | 200.6 KB | 1.49 |  |
| Case=WindowFrame-1080p | SkiaSharp | 6.0 ms | 531 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 33.8 ms | 4.8 ms | 206.1 KB | 1.62 |  |
| Case=WindowFrame-4K | SkiaSharp | 20.9 ms | 1.2 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 18.3 ms | 921 us | 389.2 KB | 1.55 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 11.8 ms | 1.6 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 23.0 ms | 2.5 ms | 404.4 KB | 1.74 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 13.3 ms | 1.8 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 27.8 ms | 365 us | 427.0 KB | 1.20 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 23.2 ms | 1.4 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 411 ms | 13.4 ms | 57.7 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 212 us | 24.6 us | 288 B | 0.31 |  |
| Case=Crop | SkiaSharp | 680 us | 45.3 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 30.9 ms | 3.8 ms | 200.3 KB | 5.54 |  |
| Case=Resize | SkiaSharp | 5.6 ms | 567 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 41.2 ms | 3.8 ms | 170.4 KB | 1.94 |  |
| Case=Rotate | SkiaSharp | 21.2 ms | 1.5 ms | 265 B | 1.00 |  |
| Case=Skew | SDM new | 49.2 ms | 6.7 ms | 89.0 KB | 2.16 |  |
| Case=Skew | SkiaSharp | 22.8 ms | 4.7 ms | 265 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 109 ms | 9.6 ms | 375 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 10.5 ms | 496 us | 355.6 KB | 1.47 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 7.1 ms | 808 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 68.4 ms | 4.3 ms | 636.8 KB | 1.30 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 52.7 ms | 1.3 ms | 2.4 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 17.2 ms | 1.1 ms | 711.1 KB | 1.29 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 13.4 ms | 1.8 ms | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 80.4 ms | 5.2 ms | 1.3 MB | 0.94 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 85.2 ms | 20.1 ms | 5.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 46.5 ms | 1.5 ms | 1.4 MB | 1.75 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 26.5 ms | 3.9 ms | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 139 ms | 10.1 ms | 3.0 MB | 0.79 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 176 ms | 35.1 ms | 10.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 95.4 | 116 | 86.0 | 1.22x | 0.90x | 355.6 KB | 355.6 KB | 0.57x |  |
| DrawScene | SkiaSharp | 140 | 149 | 151 | 1.06x | 1.07x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 14.6 | 24.9 | 28.8 | 1.70x | 1.97x | 636.8 KB | 756.1 KB | 1.27x |  |
| LoadResizeSave | SkiaSharp | 19.0 | 23.5 | 22.7 | 1.24x | 1.20x | 2.4 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 95.4 | 116 | 86.0 | 61% | 23% |
| DrawScene | SkiaSharp | 140 | 149 | 151 | 53% | 27% |
| LoadResizeSave | SDM new | 14.6 | 24.9 | 28.8 | 85% | 49% |
| LoadResizeSave | SkiaSharp | 19.0 | 23.5 | 22.7 | 62% | 30% |
