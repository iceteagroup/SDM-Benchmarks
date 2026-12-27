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
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/5C99E30A-F572-4B20-8723-397F15924B56/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= PublishReadyToRun= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 10.0.405
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/5C99E30A-F572-4B20-8723-397F15924B56/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/47B35B56-92B4-4406-B965-D0B863AE8A11/data/Containers/Bundle/Application/5C99E30A-F572-4B20-8723-397F15924B56/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 319 ms (0.79x) | 402 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 20.5 ms (0.73x) | 28.0 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 18.7 ms (1.48x) | 12.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 20.8 ms (0.80x) | 26.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 37.7 ms (1.10x) | 34.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 21.3 ms (1.07x) | 19.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 44.9 ms (2.21x) | 20.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 240 ms (1.75x) | 138 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 302 ms (3.47x) | 87.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 271 ms (2.23x) | 122 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 286 ms (0.82x) | 348 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 227 ms (0.62x) | 368 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 256 ms (1.08x) | 238 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 162 ms (4.73x) | 34.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 68.1 ms (3.72x) | 18.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 78.4 ms (2.67x) | 29.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 13.6 ms (1.36x) | 10.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 6.8 ms (0.91x) | 7.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 13.2 ms (2.33x) | 5.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 22.9 ms (1.04x) | 22.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 17.4 ms (1.19x) | 14.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 21.1 ms (1.30x) | 16.3 ms |
| JpegDecode | - | 715 ms (1.14x) | 630 ms |
| FillPolygon | Case=all-states | 52.9 ms (1.70x) | 31.1 ms |
| FillPolygon | Case=mississippi | 689 us (2.13x) | 324 us |
| FillPolygon | Case=utah | 462 us (2.00x) | 231 us |
| DrawText | Case=Decorated | 1.3 ms (2.41x) | 543 us |
| DrawText | Case=Outlined | 41.3 ms (2.92x) | 14.2 ms |
| DrawText | Case=Plain | 971 us (2.38x) | 408 us |
| DrawText | Case=RepeatedGlyphs | 1.1 ms (3.05x) | 361 us |
| DrawShapes | Case=DrawBeziers | 12.3 ms (2.11x) | 5.8 ms |
| DrawShapes | Case=DrawPolygon | 2.0 ms (1.96x) | 1.0 ms |
| DrawShapes | Case=EllipseStressTest | 35.3 ms (2.28x) | 15.5 ms |
| DrawShapes | Case=FillPathGradientBrush | 4.4 ms (1.52x) | 2.9 ms |
| DrawShapes | Case=FillRectangle | 979 us (0.58x) | 1.7 ms |
| DrawShapes | Case=FillWithPattern | 386 us (0.51x) | 764 us |
| MapRender | - | 43.3 ms (0.15x) | 292 ms |
| UiFrame | Case=AnimationTick | 12.9 ms (2.12x) | 6.1 ms |
| UiFrame | Case=DataGrid | 14.8 ms (3.09x) | 4.8 ms |
| UiFrame | Case=DirtyRegion | 699 us (3.43x) | 204 us |
| UiFrame | Case=Effects | 90.6 ms (2.75x) | 33.0 ms |
| UiFrame | Case=OpacityLayers | 42.4 ms (2.63x) | 16.1 ms |
| UiFrame | Case=WindowFrame-1080p | 12.5 ms (2.01x) | 6.3 ms |
| UiFrame | Case=WindowFrame-4K | 22.5 ms (1.22x) | 18.4 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 18.1 ms (2.22x) | 8.2 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 17.7 ms (1.23x) | 14.4 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 32.6 ms (1.33x) | 24.5 ms |
| ComplexVector | - | 960 ms |  |
| Processing | Case=Crop | 255 us (0.37x) | 684 us |
| Processing | Case=Resize | 96.2 ms (20.22x) | 4.8 ms |
| Processing | Case=Rotate | 34.1 ms (1.86x) | 18.3 ms |
| Processing | Case=Skew | 179 ms (11.77x) | 15.2 ms |
| GaussianBlur | - |  | 107 ms |
| Throughput | Workers=1, Workload=DrawScene | 20.9 ms (1.58x) | 13.3 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 60.5 ms (1.11x) | 54.4 ms |
| Throughput | Workers=2, Workload=DrawScene | 29.2 ms (1.36x) | 21.5 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 68.8 ms (0.43x) | 161 ms |
| Throughput | Workers=4, Workload=DrawScene | 52.9 ms (2.30x) | 23.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 127 ms (0.84x) | 151 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 319 ms | 36.5 ms | 25.1 MB | 0.79 |  |
| - | SkiaSharp | 402 ms | 9.5 ms | 7.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 274 ms | 12.7 ms | 7.4 KB | 0.68 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 20.5 ms | 547 us | 4.9 MB | 0.73 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 28.0 ms | 3.5 ms | 461 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 18.7 ms | 737 us | 4.9 MB | 1.48 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 12.7 ms | 1.1 ms | 436 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 20.8 ms | 1.9 ms | 4.9 MB | 0.80 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 26.0 ms | 9.2 ms | 456 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 37.7 ms | 6.3 ms | 4.9 MB | 1.10 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 34.1 ms | 1.6 ms | 499 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 21.3 ms | 1.6 ms | 4.9 MB | 1.07 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 19.9 ms | 1.9 ms | 438 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 44.9 ms | 14.6 ms | 4.9 MB | 2.21 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 20.3 ms | 1.8 ms | 452 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 240 ms | 8.8 ms | 30.7 MB | 1.75 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 138 ms | 5.5 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 302 ms | 19.6 ms | 30.7 MB | 3.47 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 87.2 ms | 6.2 ms | 528 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 271 ms | 31.4 ms | 30.7 MB | 2.23 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 122 ms | 8.3 ms | 544 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 286 ms | 10.2 ms | 60.3 MB | 0.82 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 348 ms | 61.6 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 227 ms | 10.2 ms | 60.6 MB | 0.62 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 368 ms | 169 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 256 ms | 9.1 ms | 60.5 MB | 1.08 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 238 ms | 26.2 ms | 750 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 162 ms | 21.7 ms | 8.2 MB | 4.73 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 34.3 ms | 3.3 ms | 461 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 68.1 ms | 11.7 ms | 8.1 MB | 3.72 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 18.3 ms | 1.3 ms | 457 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 78.4 ms | 6.7 ms | 8.2 MB | 2.67 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 29.4 ms | 3.1 ms | 444 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 13.6 ms | 3.2 ms | 927.9 KB | 1.36 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 10.0 ms | 1.9 ms | 436 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 6.8 ms | 966 us | 926.3 KB | 0.91 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 7.5 ms | 455 us | 431 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 13.2 ms | 4.3 ms | 928.3 KB | 2.33 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 5.6 ms | 1.1 ms | 426 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 22.9 ms | 979 us | 4.9 MB | 1.04 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 22.0 ms | 2.0 ms | 445 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 17.4 ms | 708 us | 4.9 MB | 1.19 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 14.7 ms | 1.5 ms | 438 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 21.1 ms | 1.2 ms | 5.0 MB | 1.30 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 16.3 ms | 1.4 ms | 436 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 715 ms | 56.2 ms | 39.6 MB | 1.14 |  |
| - | SkiaSharp | 630 ms | 161 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 52.9 ms | 6.1 ms | 4.2 MB | 1.70 |  |
| Case=all-states | SkiaSharp | 31.1 ms | 2.2 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 689 us | 55.3 us | 8.3 KB | 2.13 |  |
| Case=mississippi | SkiaSharp | 324 us | 27.8 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 462 us | 13.2 us | 240 B | 2.00 |  |
| Case=utah | SkiaSharp | 231 us | 15.3 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 1.3 ms | 77.8 us | 7.3 KB | 2.41 |  |
| Case=Decorated | SkiaSharp | 543 us | 37.0 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 41.3 ms | 1.6 ms | 9.2 MB | 2.92 |  |
| Case=Outlined | SkiaSharp | 14.2 ms | 1.1 ms | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 971 us | 42.7 us | 0 B | 2.38 |  |
| Case=Plain | SkiaSharp | 408 us | 32.0 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 1.1 ms | 50.9 us | 0 B | 3.05 |  |
| Case=RepeatedGlyphs | SkiaSharp | 361 us | 23.3 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 12.3 ms | 935 us | 274.7 KB | 2.11 |  |
| Case=DrawBeziers | SkiaSharp | 5.8 ms | 841 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 2.0 ms | 146 us | 21.8 KB | 1.96 |  |
| Case=DrawPolygon | SkiaSharp | 1.0 ms | 30.2 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 35.3 ms | 2.9 ms | 1.6 MB | 2.28 |  |
| Case=EllipseStressTest | SkiaSharp | 15.5 ms | 1.3 ms | 1 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 4.4 ms | 178 us | 6.8 KB | 1.52 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.9 ms | 142 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 979 us | 53.2 us | 0 B | 0.58 |  |
| Case=FillRectangle | SkiaSharp | 1.7 ms | 208 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 386 us | 7.7 us | 9.1 KB | 0.51 |  |
| Case=FillWithPattern | SkiaSharp | 764 us | 90.1 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 43.3 ms | 3.0 ms | 2.5 MB | 0.15 |  |
| - | SkiaSharp | 292 ms | 109 ms | 84 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 12.9 ms | 514 us | 203.0 KB | 2.12 |  |
| Case=AnimationTick | SkiaSharp | 6.1 ms | 161 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 14.8 ms | 1.3 ms | 337.9 KB | 3.09 |  |
| Case=DataGrid | SkiaSharp | 4.8 ms | 386 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 699 us | 94.3 us | 37.0 KB | 3.43 |  |
| Case=DirtyRegion | SkiaSharp | 204 us | 4.0 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 90.6 ms | 25.6 ms | 766.3 KB | 2.75 |  |
| Case=Effects | SkiaSharp | 33.0 ms | 9.0 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 42.4 ms | 2.7 ms | 357.9 KB | 2.63 |  |
| Case=OpacityLayers | SkiaSharp | 16.1 ms | 1.7 ms | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 12.5 ms | 654 us | 202.1 KB | 2.01 |  |
| Case=WindowFrame-1080p | SkiaSharp | 6.3 ms | 158 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 22.5 ms | 2.3 ms | 210.4 KB | 1.22 |  |
| Case=WindowFrame-4K | SkiaSharp | 18.4 ms | 931 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 18.1 ms | 2.5 ms | 389.2 KB | 2.22 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 8.2 ms | 279 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 17.7 ms | 313 us | 404.4 KB | 1.23 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 14.4 ms | 1.2 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 32.6 ms | 3.9 ms | 427.0 KB | 1.33 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 24.5 ms | 819 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 960 ms | 114 ms | 57.7 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 255 us | 13.2 us | 288 B | 0.37 |  |
| Case=Crop | SkiaSharp | 684 us | 33.8 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 96.2 ms | 29.7 ms | 154.1 KB | 20.22 |  |
| Case=Resize | SkiaSharp | 4.8 ms | 146 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 34.1 ms | 1.2 ms | 169.1 KB | 1.86 |  |
| Case=Rotate | SkiaSharp | 18.3 ms | 398 us | 265 B | 1.00 |  |
| Case=Skew | SDM new | 179 ms | 83.9 ms | 89.0 KB | 11.77 |  |
| Case=Skew | SkiaSharp | 15.2 ms | 833 us | 265 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 107 ms | 6.2 ms | 375 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 20.9 ms | 694 us | 355.6 KB | 1.58 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 13.3 ms | 1.5 ms | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 60.5 ms | 1.4 ms | 558.6 KB | 1.11 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 54.4 ms | 2.6 ms | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 29.2 ms | 833 us | 711.2 KB | 1.36 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 21.5 ms | 1.5 ms | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 68.8 ms | 3.0 ms | 1.3 MB | 0.43 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 161 ms | 34.3 ms | 5.1 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 52.9 ms | 3.6 ms | 1.4 MB | 2.30 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 23.0 ms | 1.7 ms | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 127 ms | 5.8 ms | 2.8 MB | 0.84 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 151 ms | 26.1 ms | 10.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 47.7 | 68.4 | 75.6 | 1.43x | 1.58x | 355.6 KB | 355.6 KB | 0.43x |  |
| DrawScene | SkiaSharp | 75.4 | 93.0 | 174 | 1.23x | 2.31x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 16.5 | 29.1 | 31.6 | 1.76x | 1.91x | 558.6 KB | 704.8 KB | 1.19x |  |
| LoadResizeSave | SkiaSharp | 18.4 | 12.4 | 26.5 | 0.68x | 1.44x | 2.5 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 47.7 | 68.4 | 75.6 | 72% | 40% |
| DrawScene | SkiaSharp | 75.4 | 93.0 | 174 | 62% | 58% |
| LoadResizeSave | SDM new | 16.5 | 29.1 | 31.6 | 88% | 48% |
| LoadResizeSave | SkiaSharp | 18.4 | 12.4 | 26.5 | 34% | 36% |
