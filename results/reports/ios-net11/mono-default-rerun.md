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
runtime: .NET 10.0.16 (Mono), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build: MtouchLink= TrimMode=partial MtouchDebug= Optimize=true _IsPublishing= PublishReadyToRun= PublishTrimmed= MtouchUseLlvm=true PublishAot= BenchConfig=default Configuration=Release RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler= TargetFramework=net10.0-ios
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc: server False, latency Batch
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/0BB12509-D629-4E92-A7E3-7260C9805588/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= PublishReadyToRun= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 10.0.405
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/0BB12509-D629-4E92-A7E3-7260C9805588/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/0BB12509-D629-4E92-A7E3-7260C9805588/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 215 ms (0.69x) | 309 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 23.7 ms (1.11x) | 21.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 24.4 ms (1.67x) | 14.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 22.4 ms (1.42x) | 15.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 143 ms (4.09x) | 34.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 22.4 ms (1.45x) | 15.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 18.7 ms (0.80x) | 23.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 182 ms (1.07x) | 171 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 155 ms (1.66x) | 93.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 142 ms (1.13x) | 126 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 388 ms (0.92x) | 423 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 281 ms (1.49x) | 189 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 554 ms (2.02x) | 273 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 57.9 ms (1.55x) | 37.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 196 ms (8.97x) | 21.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 205 ms (7.69x) | 26.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 8.0 ms (1.38x) | 5.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 8.3 ms (2.22x) | 3.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 17.5 ms (3.47x) | 5.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 45.9 ms (1.83x) | 25.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 44.7 ms (2.94x) | 15.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 33.3 ms (2.27x) | 14.7 ms |
| JpegDecode | - | 560 ms (1.77x) | 317 ms |
| FillPolygon | Case=all-states | 172 ms (5.82x) | 29.5 ms |
| FillPolygon | Case=mississippi | 1.1 ms (2.96x) | 378 us |
| FillPolygon | Case=utah | 1.1 ms (3.42x) | 312 us |
| DrawText | Case=Decorated | 1.4 ms (2.12x) | 664 us |
| DrawText | Case=Outlined | 43.8 ms (2.42x) | 18.1 ms |
| DrawText | Case=Plain | 1.1 ms (2.18x) | 526 us |
| DrawText | Case=RepeatedGlyphs | 1.8 ms (1.80x) | 1.0 ms |
| DrawShapes | Case=DrawBeziers | 14.6 ms (2.17x) | 6.7 ms |
| DrawShapes | Case=DrawPolygon | 1.7 ms (1.08x) | 1.5 ms |
| DrawShapes | Case=EllipseStressTest | 38.4 ms (1.90x) | 20.2 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.4 ms (1.01x) | 3.3 ms |
| DrawShapes | Case=FillRectangle | 1.1 ms (0.60x) | 1.9 ms |
| DrawShapes | Case=FillWithPattern | 392 us (0.52x) | 758 us |
| MapRender | - | 52.0 ms (1.22x) | 42.8 ms |
| UiFrame | Case=AnimationTick | 14.0 ms (2.00x) | 7.0 ms |
| UiFrame | Case=DataGrid | 18.5 ms (3.10x) | 6.0 ms |
| UiFrame | Case=DirtyRegion | 632 us (2.53x) | 250 us |
| UiFrame | Case=Effects | 62.1 ms (2.40x) | 25.9 ms |
| UiFrame | Case=OpacityLayers | 53.3 ms (3.31x) | 16.1 ms |
| UiFrame | Case=WindowFrame-1080p | 12.9 ms (1.76x) | 7.3 ms |
| UiFrame | Case=WindowFrame-4K | 31.8 ms (1.32x) | 24.0 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 17.8 ms (1.44x) | 12.4 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 21.3 ms (1.33x) | 16.1 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 38.3 ms (1.41x) | 27.1 ms |
| ComplexVector | - | 1.14 s |  |
| Processing | Case=Crop | 614 us (0.59x) | 1.0 ms |
| Processing | Case=Resize | 73.3 ms (11.06x) | 6.6 ms |
| Processing | Case=Rotate | 295 ms (10.58x) | 27.9 ms |
| Processing | Case=Skew | 165 ms (5.95x) | 27.6 ms |
| GaussianBlur | - |  | 124 ms |
| Throughput | Workers=1, Workload=DrawScene | 36.2 ms (2.58x) | 14.0 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 77.3 ms (1.28x) | 60.4 ms |
| Throughput | Workers=2, Workload=DrawScene | 34.4 ms (2.27x) | 15.1 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 76.6 ms (0.55x) | 139 ms |
| Throughput | Workers=4, Workload=DrawScene | 50.3 ms (1.64x) | 30.7 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 120 ms (0.59x) | 205 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 215 ms | 11.8 ms | 25.1 MB | 0.69 |  |
| - | SkiaSharp | 309 ms | 28.4 ms | 7.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 220 ms | 10.0 ms | 7.4 KB | 0.71 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 23.7 ms | 1.4 ms | 5.0 MB | 1.11 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 21.4 ms | 1.1 ms | 448 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 24.4 ms | 2.7 ms | 4.9 MB | 1.67 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 14.6 ms | 1.9 ms | 436 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 22.4 ms | 1.2 ms | 4.9 MB | 1.42 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 15.8 ms | 726 us | 447 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 143 ms | 26.8 ms | 5.0 MB | 4.09 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 34.9 ms | 3.8 ms | 527 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 22.4 ms | 2.0 ms | 5.0 MB | 1.45 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 15.4 ms | 328 us | 444 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 18.7 ms | 1.4 ms | 4.9 MB | 0.80 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 23.2 ms | 2.5 ms | 458 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 182 ms | 32.8 ms | 30.7 MB | 1.07 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 171 ms | 16.4 ms | 750 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 155 ms | 34.1 ms | 30.7 MB | 1.66 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 93.9 ms | 5.2 ms | 528 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 142 ms | 26.4 ms | 30.6 MB | 1.13 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 126 ms | 6.3 ms | 544 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 388 ms | 23.7 ms | 60.3 MB | 0.92 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 423 ms | 40.6 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 281 ms | 11.9 ms | 60.3 MB | 1.49 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 189 ms | 6.4 ms | 641 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 554 ms | 175 ms | 60.6 MB | 2.02 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 273 ms | 32.0 ms | 750 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 57.9 ms | 10.0 ms | 8.1 MB | 1.55 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 37.4 ms | 3.1 ms | 472 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 196 ms | 100 ms | 8.2 MB | 8.97 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 21.8 ms | 2.2 ms | 457 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 205 ms | 53.2 ms | 8.2 MB | 7.69 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 26.7 ms | 3.1 ms | 453 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 8.0 ms | 715 us | 926.0 KB | 1.38 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 5.8 ms | 181 us | 424 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 8.3 ms | 1.7 ms | 925.0 KB | 2.22 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 3.7 ms | 203 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 17.5 ms | 3.6 ms | 929.7 KB | 3.47 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.0 ms | 405 us | 426 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 45.9 ms | 9.3 ms | 5.0 MB | 1.83 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 25.0 ms | 2.0 ms | 445 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 44.7 ms | 6.0 ms | 5.0 MB | 2.94 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 15.2 ms | 1.1 ms | 441 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 33.3 ms | 5.2 ms | 5.0 MB | 2.27 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 14.7 ms | 1.3 ms | 441 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 560 ms | 57.8 ms | 39.6 MB | 1.77 |  |
| - | SkiaSharp | 317 ms | 58.8 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 172 ms | 18.5 ms | 4.2 MB | 5.82 |  |
| Case=all-states | SkiaSharp | 29.5 ms | 2.6 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 1.1 ms | 220 us | 8.3 KB | 2.96 |  |
| Case=mississippi | SkiaSharp | 378 us | 41.3 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 1.1 ms | 230 us | 240 B | 3.42 |  |
| Case=utah | SkiaSharp | 312 us | 41.6 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 1.4 ms | 70.8 us | 7.3 KB | 2.12 |  |
| Case=Decorated | SkiaSharp | 664 us | 110 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 43.8 ms | 2.8 ms | 9.3 MB | 2.42 |  |
| Case=Outlined | SkiaSharp | 18.1 ms | 1.7 ms | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.1 ms | 73.8 us | 0 B | 2.18 |  |
| Case=Plain | SkiaSharp | 526 us | 46.7 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 1.8 ms | 160 us | 0 B | 1.80 |  |
| Case=RepeatedGlyphs | SkiaSharp | 1.0 ms | 428 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 14.6 ms | 1.5 ms | 274.7 KB | 2.17 |  |
| Case=DrawBeziers | SkiaSharp | 6.7 ms | 513 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.7 ms | 63.7 us | 21.8 KB | 1.08 |  |
| Case=DrawPolygon | SkiaSharp | 1.5 ms | 95.8 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 38.4 ms | 2.1 ms | 1.6 MB | 1.90 |  |
| Case=EllipseStressTest | SkiaSharp | 20.2 ms | 1.7 ms | 2 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.4 ms | 78.3 us | 6.8 KB | 1.01 |  |
| Case=FillPathGradientBrush | SkiaSharp | 3.3 ms | 174 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.1 ms | 121 us | 0 B | 0.60 |  |
| Case=FillRectangle | SkiaSharp | 1.9 ms | 245 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 392 us | 7.6 us | 9.1 KB | 0.52 |  |
| Case=FillWithPattern | SkiaSharp | 758 us | 39.0 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 52.0 ms | 4.4 ms | 2.5 MB | 1.22 |  |
| - | SkiaSharp | 42.8 ms | 3.0 ms | 83 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 14.0 ms | 981 us | 203.6 KB | 2.00 |  |
| Case=AnimationTick | SkiaSharp | 7.0 ms | 358 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 18.5 ms | 936 us | 336.8 KB | 3.10 |  |
| Case=DataGrid | SkiaSharp | 6.0 ms | 299 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 632 us | 21.4 us | 36.9 KB | 2.53 |  |
| Case=DirtyRegion | SkiaSharp | 250 us | 8.7 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 62.1 ms | 5.2 ms | 766.4 KB | 2.40 |  |
| Case=Effects | SkiaSharp | 25.9 ms | 952 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 53.3 ms | 3.4 ms | 366.4 KB | 3.31 |  |
| Case=OpacityLayers | SkiaSharp | 16.1 ms | 694 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 12.9 ms | 653 us | 201.5 KB | 1.76 |  |
| Case=WindowFrame-1080p | SkiaSharp | 7.3 ms | 391 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 31.8 ms | 888 us | 207.9 KB | 1.32 |  |
| Case=WindowFrame-4K | SkiaSharp | 24.0 ms | 3.0 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 17.8 ms | 970 us | 389.2 KB | 1.44 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 12.4 ms | 527 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 21.3 ms | 794 us | 404.4 KB | 1.33 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 16.1 ms | 588 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 38.3 ms | 2.8 ms | 427.0 KB | 1.41 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 27.1 ms | 1.8 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 1.14 s | 121 ms | 57.7 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 614 us | 94.0 us | 288 B | 0.59 |  |
| Case=Crop | SkiaSharp | 1.0 ms | 58.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 73.3 ms | 41.7 ms | 153.9 KB | 11.06 |  |
| Case=Resize | SkiaSharp | 6.6 ms | 975 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 295 ms | 70.0 ms | 169.1 KB | 10.58 |  |
| Case=Rotate | SkiaSharp | 27.9 ms | 2.5 ms | 266 B | 1.00 |  |
| Case=Skew | SDM new | 165 ms | 107 ms | 89.1 KB | 5.95 |  |
| Case=Skew | SkiaSharp | 27.6 ms | 3.4 ms | 266 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 124 ms | 6.8 ms | 375 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 36.2 ms | 11.5 ms | 355.6 KB | 2.58 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 14.0 ms | 1.2 ms | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 77.3 ms | 4.9 ms | 698.4 KB | 1.28 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 60.4 ms | 2.2 ms | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 34.4 ms | 1.3 ms | 711.2 KB | 2.27 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 15.1 ms | 786 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 76.6 ms | 5.6 ms | 1.3 MB | 0.55 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 139 ms | 38.7 ms | 5.1 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 50.3 ms | 3.4 ms | 1.4 MB | 1.64 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 30.7 ms | 6.3 ms | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 120 ms | 2.8 ms | 2.8 MB | 0.59 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 205 ms | 122 ms | 10.7 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 27.6 | 58.1 | 79.6 | 2.10x | 2.88x | 355.6 KB | 355.6 KB | 0.61x |  |
| DrawScene | SkiaSharp | 71.4 | 132 | 130 | 1.85x | 1.83x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 12.9 | 26.1 | 33.4 | 2.02x | 2.58x | 698.4 KB | 704.4 KB | 1.71x |  |
| LoadResizeSave | SkiaSharp | 16.6 | 14.4 | 19.6 | 0.87x | 1.18x | 2.5 KB | 2.7 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 27.6 | 58.1 | 79.6 | 105% | 72% |
| DrawScene | SkiaSharp | 71.4 | 132 | 130 | 93% | 46% |
| LoadResizeSave | SDM new | 12.9 | 26.1 | 33.4 | 101% | 65% |
| LoadResizeSave | SkiaSharp | 16.6 | 14.4 | 19.6 | 44% | 30% |
