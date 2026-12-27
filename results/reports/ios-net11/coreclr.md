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
runtime: .NET 11.0.1 (CoreCLR), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported True, IsDynamicCodeCompiled False
build: BenchConfig=coreclr Configuration=Release TargetFramework=net11.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler= MtouchUseLlvm= PublishAot= PublishReadyToRun=true _IsPublishing= MtouchLink= PublishTrimmed= TrimMode=copy MtouchDebug= Optimize=true
simd: Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc: server False, latency Interactive
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/D82EC1A2-F720-4AC1-84AA-A69F9DBEDC8A/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 219 methods JIT-compiled in this process (11907 IL bytes, 66 ms)
build:    BenchConfig=coreclr Configuration=Release TargetFramework=net11.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm= PublishAot= PublishReadyToRun=true _IsPublishing= MtouchLink= PublishTrimmed=false TrimMode=copy MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 11.0.101
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/D82EC1A2-F720-4AC1-84AA-A69F9DBEDC8A/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/D82EC1A2-F720-4AC1-84AA-A69F9DBEDC8A/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 173 ms (0.42x) | 417 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.7 ms (0.67x) | 20.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 9.8 ms (0.91x) | 10.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 11.0 ms (0.90x) | 12.3 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 20.1 ms (0.72x) | 27.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 12.1 ms (0.90x) | 13.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 16.2 ms (0.93x) | 17.4 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 88.7 ms (0.69x) | 129 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 101 ms (1.15x) | 87.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 84.4 ms (0.62x) | 137 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 216 ms (1.10x) | 195 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 177 ms (1.83x) | 96.6 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 186 ms (1.45x) | 128 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 22.5 ms (0.83x) | 27.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 14.5 ms (0.92x) | 15.7 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 19.7 ms (0.94x) | 20.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.5 ms (0.63x) | 5.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.2 ms (0.98x) | 2.2 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.4 ms (0.88x) | 2.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 19.4 ms (0.67x) | 29.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 9.5 ms (0.78x) | 12.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 15.6 ms (1.02x) | 15.3 ms |
| JpegDecode | - | 275 ms (1.80x) | 153 ms |
| FillPolygon | Case=all-states | 26.9 ms (0.82x) | 32.8 ms |
| FillPolygon | Case=mississippi | 490 us (1.57x) | 313 us |
| FillPolygon | Case=utah | 376 us (1.67x) | 225 us |
| DrawText | Case=Decorated | 2.8 ms (6.94x) | 405 us |
| DrawText | Case=Outlined | 16.2 ms (1.01x) | 15.9 ms |
| DrawText | Case=Plain | 3.0 ms (8.61x) | 345 us |
| DrawText | Case=RepeatedGlyphs | 4.0 ms (9.43x) | 422 us |
| DrawShapes | Case=DrawBeziers | 9.3 ms (1.77x) | 5.3 ms |
| DrawShapes | Case=DrawPolygon | 1.1 ms (0.63x) | 1.8 ms |
| DrawShapes | Case=EllipseStressTest | 12.8 ms (1.14x) | 11.2 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.2 ms (1.01x) | 2.2 ms |
| DrawShapes | Case=FillRectangle | 1.4 ms (1.27x) | 1.1 ms |
| DrawShapes | Case=FillWithPattern | 268 us (0.57x) | 473 us |
| MapRender | - | 19.6 ms (0.68x) | 28.8 ms |
| UiFrame | Case=AnimationTick | 5.8 ms (1.24x) | 4.7 ms |
| UiFrame | Case=DataGrid | 15.0 ms (5.20x) | 2.9 ms |
| UiFrame | Case=DirtyRegion | 656 us (3.38x) | 194 us |
| UiFrame | Case=Effects | 17.2 ms (0.78x) | 22.1 ms |
| UiFrame | Case=OpacityLayers | 11.5 ms (1.16x) | 9.9 ms |
| UiFrame | Case=WindowFrame-1080p | 8.1 ms (1.71x) | 4.8 ms |
| UiFrame | Case=WindowFrame-4K | 11.1 ms (0.60x) | 18.4 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 7.3 ms (0.97x) | 7.5 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 10.5 ms (0.91x) | 11.5 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 14.3 ms (0.60x) | 23.8 ms |
| ComplexVector | - | 294 ms |  |
| Processing | Case=Crop | 121 us (0.23x) | 530 us |
| Processing | Case=Resize | 6.6 ms (2.04x) | 3.2 ms |
| Processing | Case=Rotate | 11.1 ms (0.76x) | 14.7 ms |
| Processing | Case=Skew | 12.9 ms (0.86x) | 15.0 ms |
| GaussianBlur | - |  | 106 ms |
| Throughput | Workers=1, Workload=DrawScene | 8.7 ms (2.21x) | 4.0 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 46.3 ms (1.39x) | 33.2 ms |
| Throughput | Workers=2, Workload=DrawScene | 11.8 ms (1.98x) | 5.9 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 61.7 ms (0.69x) | 89.3 ms |
| Throughput | Workers=4, Workload=DrawScene | 22.0 ms (1.95x) | 11.3 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 75.5 ms (1.18x) | 64.0 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 173 ms | 5.9 ms | 21.6 MB | 0.42 |  |
| - | SkiaSharp | 417 ms | 32.4 ms | 6.8 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 249 ms | 12.1 ms | 6.8 KB | 0.60 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.7 ms | 471 us | 4.9 MB | 0.67 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 20.4 ms | 2.1 ms | 337 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 9.8 ms | 293 us | 4.9 MB | 0.91 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 10.8 ms | 921 us | 337 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 11.0 ms | 196 us | 4.9 MB | 0.90 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 12.3 ms | 262 us | 336 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 20.1 ms | 1.1 ms | 4.9 MB | 0.72 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 27.7 ms | 387 us | 338 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 12.1 ms | 308 us | 4.9 MB | 0.90 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 13.4 ms | 641 us | 337 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 16.2 ms | 687 us | 4.9 MB | 0.93 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 17.4 ms | 1.1 ms | 337 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 88.7 ms | 6.3 ms | 30.6 MB | 0.69 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 129 ms | 6.6 ms | 342 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 101 ms | 18.6 ms | 30.6 MB | 1.15 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 87.9 ms | 12.6 ms | 340 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 84.4 ms | 9.9 ms | 30.6 MB | 0.62 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 137 ms | 14.3 ms | 342 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 216 ms | 15.0 ms | 60.2 MB | 1.10 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 195 ms | 5.0 ms | 348 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 177 ms | 11.0 ms | 60.2 MB | 1.83 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 96.6 ms | 726 us | 342 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 186 ms | 3.2 ms | 60.2 MB | 1.45 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 128 ms | 1.0 ms | 342 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 22.5 ms | 621 us | 8.1 MB | 0.83 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 27.2 ms | 537 us | 338 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 14.5 ms | 458 us | 8.1 MB | 0.92 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 15.7 ms | 842 us | 337 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 19.7 ms | 1.3 ms | 8.1 MB | 0.94 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 20.9 ms | 845 us | 337 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.5 ms | 59.6 us | 912.7 KB | 0.63 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 5.6 ms | 370 us | 336 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.2 ms | 156 us | 912.8 KB | 0.98 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.2 ms | 31.1 us | 336 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.4 ms | 48.4 us | 912.8 KB | 0.88 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.7 ms | 28.4 us | 336 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 19.4 ms | 1.7 ms | 4.9 MB | 0.67 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 29.1 ms | 4.6 ms | 338 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 9.5 ms | 363 us | 4.9 MB | 0.78 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 12.2 ms | 862 us | 336 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 15.6 ms | 976 us | 4.9 MB | 1.02 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 15.3 ms | 689 us | 337 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 275 ms | 22.1 ms | 10.1 MB | 1.80 |  |
| - | SkiaSharp | 153 ms | 3.3 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 26.9 ms | 2.3 ms | 1 B | 0.82 |  |
| Case=all-states | SkiaSharp | 32.8 ms | 2.9 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 490 us | 30.6 us | 0 B | 1.57 |  |
| Case=mississippi | SkiaSharp | 313 us | 50.7 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 376 us | 42.1 us | 0 B | 1.67 |  |
| Case=utah | SkiaSharp | 225 us | 10.6 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.8 ms | 227 us | 1.2 KB | 6.94 |  |
| Case=Decorated | SkiaSharp | 405 us | 40.2 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 16.2 ms | 778 us | 2.2 MB | 1.01 |  |
| Case=Outlined | SkiaSharp | 15.9 ms | 913 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 3.0 ms | 341 us | 0 B | 8.61 |  |
| Case=Plain | SkiaSharp | 345 us | 28.5 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 4.0 ms | 383 us | 0 B | 9.43 |  |
| Case=RepeatedGlyphs | SkiaSharp | 422 us | 11.9 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 9.3 ms | 773 us | 0 B | 1.77 |  |
| Case=DrawBeziers | SkiaSharp | 5.3 ms | 176 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.1 ms | 99.1 us | 0 B | 0.63 |  |
| Case=DrawPolygon | SkiaSharp | 1.8 ms | 102 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 12.8 ms | 411 us | 0 B | 1.14 |  |
| Case=EllipseStressTest | SkiaSharp | 11.2 ms | 1.0 ms | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.2 ms | 42.3 us | 6.4 KB | 1.01 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.2 ms | 93.1 us | 872 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.4 ms | 44.5 us | 0 B | 1.27 |  |
| Case=FillRectangle | SkiaSharp | 1.1 ms | 50.8 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 268 us | 5.9 us | 408 B | 0.57 |  |
| Case=FillWithPattern | SkiaSharp | 473 us | 12.8 us | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 19.6 ms | 858 us | 57 B | 0.68 |  |
| - | SkiaSharp | 28.8 ms | 1.1 ms | 90 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 5.8 ms | 81.3 us | 123.5 KB | 1.24 |  |
| Case=AnimationTick | SkiaSharp | 4.7 ms | 292 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 15.0 ms | 471 us | 316.0 KB | 5.20 |  |
| Case=DataGrid | SkiaSharp | 2.9 ms | 149 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 656 us | 42.6 us | 21.8 KB | 3.38 |  |
| Case=DirtyRegion | SkiaSharp | 194 us | 15.2 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 17.2 ms | 966 us | 134.7 KB | 0.78 |  |
| Case=Effects | SkiaSharp | 22.1 ms | 1.1 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 11.5 ms | 481 us | 177.3 KB | 1.16 |  |
| Case=OpacityLayers | SkiaSharp | 9.9 ms | 500 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 8.1 ms | 1.0 ms | 122.0 KB | 1.71 |  |
| Case=WindowFrame-1080p | SkiaSharp | 4.8 ms | 184 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 11.1 ms | 342 us | 122.0 KB | 0.60 |  |
| Case=WindowFrame-4K | SkiaSharp | 18.4 ms | 1.2 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 7.3 ms | 414 us | 126.3 KB | 0.97 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 7.5 ms | 390 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 10.5 ms | 625 us | 126.4 KB | 0.91 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 11.5 ms | 563 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 14.3 ms | 715 us | 68.7 KB | 0.60 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 23.8 ms | 1.8 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 294 ms | 27.8 ms | 13.0 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 121 us | 5.3 us | 288 B | 0.23 |  |
| Case=Crop | SkiaSharp | 530 us | 18.6 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 6.6 ms | 311 us | 157.1 KB | 2.04 |  |
| Case=Resize | SkiaSharp | 3.2 ms | 101 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 11.1 ms | 1.1 ms | 200.5 KB | 0.76 |  |
| Case=Rotate | SkiaSharp | 14.7 ms | 904 us | 273 B | 1.00 |  |
| Case=Skew | SDM new | 12.9 ms | 682 us | 104.4 KB | 0.86 |  |
| Case=Skew | SkiaSharp | 15.0 ms | 1.5 ms | 273 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 106 ms | 10.5 ms | 382 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 8.7 ms | 684 us | 45 B | 2.21 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 4.0 ms | 72.2 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 46.3 ms | 2.1 ms | 370.8 KB | 1.39 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 33.2 ms | 941 us | 2.4 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 11.8 ms | 216 us | 39 B | 1.98 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 5.9 ms | 254 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 61.7 ms | 10.5 ms | 741.5 KB | 0.69 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 89.3 ms | 26.7 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 22.0 ms | 1.7 ms | 75 B | 1.95 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 11.3 ms | 682 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 75.5 ms | 7.0 ms | 1.4 MB | 1.18 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 64.0 ms | 4.3 ms | 9.1 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 114 | 170 | 182 | 1.49x | 1.59x | 45 B | 18 B | 0.51x |  |
| DrawScene | SkiaSharp | 252 | 337 | 354 | 1.34x | 1.40x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 21.6 | 32.4 | 53.0 | 1.50x | 2.45x | 370.8 KB | 370.9 KB | 0.85x |  |
| LoadResizeSave | SkiaSharp | 30.1 | 22.4 | 62.5 | 0.74x | 2.08x | 2.4 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 114 | 170 | 182 | 74% | 40% |
| DrawScene | SkiaSharp | 252 | 337 | 354 | 67% | 35% |
| LoadResizeSave | SDM new | 21.6 | 32.4 | 53.0 | 75% | 61% |
| LoadResizeSave | SkiaSharp | 30.1 | 22.4 | 62.5 | 37% | 52% |
