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
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/FC6838E7-6573-4C78-92FA-3BD25AE9C58E/data/Containers/Bundle/Application/DA8831E4-ADF4-4794-B9A3-5DB5606E731A/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 11.0.101, net10.0-ios
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/FC6838E7-6573-4C78-92FA-3BD25AE9C58E/data/Containers/Bundle/Application/DA8831E4-ADF4-4794-B9A3-5DB5606E731A/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/FC6838E7-6573-4C78-92FA-3BD25AE9C58E/data/Containers/Bundle/Application/DA8831E4-ADF4-4794-B9A3-5DB5606E731A/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 255 ms (0.67x) | 380 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 37.1 ms (1.86x) | 20.0 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 22.2 ms (1.91x) | 11.6 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 28.0 ms (1.85x) | 15.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 38.6 ms (1.34x) | 28.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 29.7 ms (1.88x) | 15.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 28.3 ms (1.47x) | 19.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 167 ms (1.11x) | 151 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 221 ms (2.70x) | 81.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 164 ms (1.44x) | 114 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 278 ms (1.03x) | 270 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 214 ms (1.50x) | 143 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 213 ms (0.73x) | 292 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 122 ms (3.56x) | 34.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 30.7 ms (1.28x) | 23.9 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 229 ms (6.74x) | 34.0 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 6.1 ms (0.97x) | 6.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 4.5 ms (1.70x) | 2.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 5.2 ms (1.52x) | 3.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 31.1 ms (1.53x) | 20.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 28.4 ms (2.63x) | 10.8 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 30.7 ms (2.29x) | 13.4 ms |
| JpegDecode | - | 589 ms (2.87x) | 206 ms |
| FillPolygon | Case=all-states | 46.7 ms (1.05x) | 44.3 ms |
| FillPolygon | Case=mississippi | 719 us (1.71x) | 419 us |
| FillPolygon | Case=utah | 487 us (2.05x) | 238 us |
| DrawText | Case=Decorated | 998 us (2.18x) | 458 us |
| DrawText | Case=Outlined | 50.5 ms (3.54x) | 14.3 ms |
| DrawText | Case=Plain | 1.6 ms (4.47x) | 361 us |
| DrawText | Case=RepeatedGlyphs | 1.0 ms (2.81x) | 357 us |
| DrawShapes | Case=DrawBeziers | 10.8 ms (2.53x) | 4.2 ms |
| DrawShapes | Case=DrawPolygon | 1.6 ms (1.60x) | 981 us |
| DrawShapes | Case=EllipseStressTest | 31.2 ms (2.40x) | 13.0 ms |
| DrawShapes | Case=FillPathGradientBrush | 3.3 ms (0.77x) | 4.3 ms |
| DrawShapes | Case=FillRectangle | 819 us (0.92x) | 887 us |
| DrawShapes | Case=FillWithPattern | 495 us (0.84x) | 586 us |
| MapRender | - | 45.7 ms (1.31x) | 34.9 ms |
| UiFrame | Case=AnimationTick | 15.9 ms (2.96x) | 5.4 ms |
| UiFrame | Case=DataGrid | 13.6 ms (2.21x) | 6.2 ms |
| UiFrame | Case=DirtyRegion | 601 us (0.99x) | 610 us |
| UiFrame | Case=Effects | 150 ms (1.87x) | 80.4 ms |
| UiFrame | Case=OpacityLayers | 41.1 ms (1.67x) | 24.5 ms |
| UiFrame | Case=WindowFrame-1080p | 12.2 ms (1.51x) | 8.1 ms |
| UiFrame | Case=WindowFrame-4K | 27.0 ms (1.24x) | 21.8 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 20.4 ms (1.44x) | 14.2 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 18.2 ms (1.18x) | 15.4 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 30.4 ms (1.08x) | 28.2 ms |
| ComplexVector | - | 424 ms |  |
| Processing | Case=Crop | 247 us (0.29x) | 846 us |
| Processing | Case=Resize | 31.7 ms (6.97x) | 4.6 ms |
| Processing | Case=Rotate | 57.0 ms (3.24x) | 17.6 ms |
| Processing | Case=Skew | 31.5 ms (1.91x) | 16.5 ms |
| GaussianBlur | - |  | 105 ms |
| Throughput | Workers=1, Workload=DrawScene | 18.8 ms (0.87x) | 21.7 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 60.6 ms (1.22x) | 49.6 ms |
| Throughput | Workers=2, Workload=DrawScene | 27.8 ms (2.39x) | 11.6 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 74.5 ms (0.99x) | 75.3 ms |
| Throughput | Workers=4, Workload=DrawScene | 39.0 ms (1.36x) | 28.7 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 104 ms (0.69x) | 150 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 255 ms | 12.7 ms | 25.4 MB | 0.67 |  |
| - | SkiaSharp | 380 ms | 11.5 ms | 7.4 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 310 ms | 27.7 ms | 7.4 KB | 0.82 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 37.1 ms | 5.5 ms | 4.9 MB | 1.86 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 20.0 ms | 1.0 ms | 444 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 22.2 ms | 1.7 ms | 4.9 MB | 1.91 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 11.6 ms | 544 us | 438 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 28.0 ms | 2.2 ms | 4.9 MB | 1.85 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 15.2 ms | 369 us | 447 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 38.6 ms | 1.7 ms | 4.9 MB | 1.34 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 28.9 ms | 508 us | 471 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 29.7 ms | 3.1 ms | 5.0 MB | 1.88 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 15.7 ms | 406 us | 441 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 28.3 ms | 1.1 ms | 4.9 MB | 1.47 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 19.2 ms | 762 us | 452 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 167 ms | 7.2 ms | 30.7 MB | 1.11 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 151 ms | 9.0 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 221 ms | 78.5 ms | 30.7 MB | 2.70 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 81.9 ms | 5.4 ms | 528 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 164 ms | 7.8 ms | 30.7 MB | 1.44 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 114 ms | 4.4 ms | 544 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 278 ms | 21.1 ms | 60.5 MB | 1.03 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 270 ms | 13.9 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 214 ms | 14.3 ms | 60.3 MB | 1.50 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 143 ms | 5.4 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 213 ms | 9.7 ms | 60.5 MB | 0.73 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 292 ms | 64.5 ms | 750 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 122 ms | 24.3 ms | 8.2 MB | 3.56 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 34.3 ms | 350 us | 472 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 30.7 ms | 1.0 ms | 8.1 MB | 1.28 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 23.9 ms | 1.1 ms | 457 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 229 ms | 51.1 ms | 8.2 MB | 6.74 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 34.0 ms | 8.6 ms | 448 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 6.1 ms | 439 us | 917.0 KB | 0.97 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 6.3 ms | 733 us | 423 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 4.5 ms | 388 us | 919.6 KB | 1.70 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.6 ms | 160 us | 420 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 5.2 ms | 485 us | 919.5 KB | 1.52 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 3.4 ms | 153 us | 423 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 31.1 ms | 3.6 ms | 4.9 MB | 1.53 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 20.3 ms | 1.2 ms | 445 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 28.4 ms | 2.4 ms | 4.9 MB | 2.63 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 10.8 ms | 407 us | 443 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 30.7 ms | 1.1 ms | 4.9 MB | 2.29 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 13.4 ms | 649 us | 433 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 589 ms | 32.3 ms | 39.6 MB | 2.87 |  |
| - | SkiaSharp | 206 ms | 3.9 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 46.7 ms | 3.6 ms | 4.2 MB | 1.05 |  |
| Case=all-states | SkiaSharp | 44.3 ms | 7.9 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 719 us | 47.3 us | 8.3 KB | 1.71 |  |
| Case=mississippi | SkiaSharp | 419 us | 56.7 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 487 us | 14.6 us | 240 B | 2.05 |  |
| Case=utah | SkiaSharp | 238 us | 20.9 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 998 us | 56.9 us | 7.3 KB | 2.18 |  |
| Case=Decorated | SkiaSharp | 458 us | 33.5 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 50.5 ms | 4.9 ms | 9.3 MB | 3.54 |  |
| Case=Outlined | SkiaSharp | 14.3 ms | 1.3 ms | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.6 ms | 192 us | 0 B | 4.47 |  |
| Case=Plain | SkiaSharp | 361 us | 35.3 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 1.0 ms | 96.2 us | 0 B | 2.81 |  |
| Case=RepeatedGlyphs | SkiaSharp | 357 us | 26.1 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 10.8 ms | 1.2 ms | 274.7 KB | 2.53 |  |
| Case=DrawBeziers | SkiaSharp | 4.2 ms | 342 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.6 ms | 166 us | 21.8 KB | 1.60 |  |
| Case=DrawPolygon | SkiaSharp | 981 us | 43.7 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 31.2 ms | 2.1 ms | 1.6 MB | 2.40 |  |
| Case=EllipseStressTest | SkiaSharp | 13.0 ms | 760 us | 1 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 3.3 ms | 81.2 us | 6.8 KB | 0.77 |  |
| Case=FillPathGradientBrush | SkiaSharp | 4.3 ms | 704 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 819 us | 54.3 us | 0 B | 0.92 |  |
| Case=FillRectangle | SkiaSharp | 887 us | 74.6 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 495 us | 28.6 us | 9.1 KB | 0.84 |  |
| Case=FillWithPattern | SkiaSharp | 586 us | 36.2 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 45.7 ms | 2.6 ms | 2.5 MB | 1.31 |  |
| - | SkiaSharp | 34.9 ms | 2.5 ms | 84 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 15.9 ms | 2.3 ms | 202.1 KB | 2.96 |  |
| Case=AnimationTick | SkiaSharp | 5.4 ms | 371 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 13.6 ms | 1.3 ms | 337.9 KB | 2.21 |  |
| Case=DataGrid | SkiaSharp | 6.2 ms | 866 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 601 us | 25.6 us | 36.9 KB | 0.99 |  |
| Case=DirtyRegion | SkiaSharp | 610 us | 46.7 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 150 ms | 47.5 ms | 766.4 KB | 1.87 |  |
| Case=Effects | SkiaSharp | 80.4 ms | 10.0 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 41.1 ms | 3.3 ms | 357.9 KB | 1.67 |  |
| Case=OpacityLayers | SkiaSharp | 24.5 ms | 5.2 ms | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 12.2 ms | 1.3 ms | 200.2 KB | 1.51 |  |
| Case=WindowFrame-1080p | SkiaSharp | 8.1 ms | 887 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 27.0 ms | 3.7 ms | 204.7 KB | 1.24 |  |
| Case=WindowFrame-4K | SkiaSharp | 21.8 ms | 2.5 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 20.4 ms | 2.4 ms | 389.1 KB | 1.44 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 14.2 ms | 1.4 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 18.2 ms | 1.1 ms | 404.4 KB | 1.18 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 15.4 ms | 1.8 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 30.4 ms | 3.3 ms | 427.0 KB | 1.08 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 28.2 ms | 4.7 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 424 ms | 48.9 ms | 58.1 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 247 us | 11.9 us | 288 B | 0.29 |  |
| Case=Crop | SkiaSharp | 846 us | 62.2 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 31.7 ms | 6.8 ms | 153.9 KB | 6.97 |  |
| Case=Resize | SkiaSharp | 4.6 ms | 371 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 57.0 ms | 18.5 ms | 169.1 KB | 3.24 |  |
| Case=Rotate | SkiaSharp | 17.6 ms | 993 us | 266 B | 1.00 |  |
| Case=Skew | SDM new | 31.5 ms | 1.1 ms | 89.0 KB | 1.91 |  |
| Case=Skew | SkiaSharp | 16.5 ms | 958 us | 265 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 105 ms | 2.8 ms | 375 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 18.8 ms | 2.8 ms | 355.6 KB | 0.87 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 21.7 ms | 5.9 ms | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 60.6 ms | 2.0 ms | 636.8 KB | 1.22 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 49.6 ms | 3.1 ms | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 27.8 ms | 2.0 ms | 711.1 KB | 2.39 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 11.6 ms | 611 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 74.5 ms | 7.7 ms | 2.4 MB | 0.99 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 75.3 ms | 12.5 ms | 5.1 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 39.0 ms | 2.6 ms | 1.4 MB | 1.36 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 28.7 ms | 5.8 ms | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 104 ms | 8.0 ms | 2.8 MB | 0.69 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 150 ms | 59.2 ms | 10.7 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 53.1 | 72.0 | 103 | 1.36x | 1.93x | 355.6 KB | 355.5 KB | 0.74x |  |
| DrawScene | SkiaSharp | 46.0 | 172 | 139 | 3.75x | 3.02x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 16.5 | 26.9 | 38.5 | 1.63x | 2.34x | 636.8 KB | 705.2 KB | 1.45x |  |
| LoadResizeSave | SkiaSharp | 20.1 | 26.6 | 26.6 | 1.32x | 1.32x | 2.5 KB | 2.7 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 53.1 | 72.0 | 103 | 68% | 48% |
| DrawScene | SkiaSharp | 46.0 | 172 | 139 | 187% | 76% |
| LoadResizeSave | SDM new | 16.5 | 26.9 | 38.5 | 81% | 58% |
| LoadResizeSave | SkiaSharp | 20.1 | 26.6 | 26.6 | 66% | 33% |
