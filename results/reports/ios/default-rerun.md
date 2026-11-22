# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, SkiaSharp (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   038af41e6a7739397a875ae6981d19e2a89f40ff
machine:  iOS Simulator, not an iPhone: iPhone 17 Pro (com.apple.CoreSimulator.SimDeviceType.iPhone-17-Pro), iOS 26.5 (23F77), 916959FB-78BF-4CCA-B9BA-C98FC62590C9
          mac:     VirtualMac2,1, Apple M2 Pro (Virtual), 5 cores (5 P +  E), 14 GB, VM 1
          macos:   macOS 26.7.2 (25G332), runner image macos26 20261112.0504.1
          xcode:   Xcode 26.6 Build version 17F113 
          dotnet:  SDK 10.0.404; ios 26.5.10318/10.0.100 SDK 10.0.400  
          ios sdk: Microsoft.iOS.Sdk.net10.0_26.0 26.0.11017 Microsoft.iOS.Sdk.net10.0_26.5 26.5.10318 Microsoft.iOS.Sdk.net10.0_27.0 27.0.10539-xcode27.0 
device:   iOS Simulator: sdm-bench (iPhone18,1), runtime 26.5 (23F77), on host VirtualMac2,1
ios:      iOS 26.5
abi:      process Arm64, OS Arm64, iOS 26.5.0
cpu:      Apple M2 Pro (Virtual), 5 logical cores (5 performance + 0 efficiency), memory 14 GB
runtime:  .NET 10.0.15 (Mono), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build:    PublishTrimmed= MtouchDebug= Optimize=true MtouchLink= _IsPublishing= TrimMode=partial MtouchUseLlvm=true PublishAot= BenchConfig=default Configuration=Release RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler= TargetFramework=net10.0-ios
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/339744EB-C214-4A77-A78D-C59E5AA866F6/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit:      0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
          built in 145 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 138M, executable 75 MB
          Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
          aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
          AOT compiler invocations: 59, of which with LLVM: 59
          executable sha256: f25917f882f57573
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/339744EB-C214-4A77-A78D-C59E5AA866F6/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/339744EB-C214-4A77-A78D-C59E5AA866F6/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 311 ms (0.89x) | 350 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.0 ms (1.19x) | 11.0 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 9.6 ms (1.44x) | 6.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.3 ms (1.28x) | 8.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 14.4 ms (0.77x) | 18.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 10.3 ms (1.25x) | 8.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 11.0 ms (1.07x) | 10.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 77.6 ms (0.86x) | 90.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 62.9 ms (1.37x) | 46.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 67.3 ms (1.10x) | 61.3 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 155 ms (0.97x) | 160 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 120 ms (1.44x) | 83.9 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 132 ms (1.15x) | 114 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 20.9 ms (1.13x) | 18.5 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 16.0 ms (1.53x) | 10.4 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 17.2 ms (1.27x) | 13.5 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.6 ms (0.71x) | 3.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.9 ms (1.23x) | 1.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.1 ms (0.99x) | 2.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.0 ms (1.00x) | 13.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 10.5 ms (1.47x) | 7.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 11.9 ms (1.46x) | 8.1 ms |
| JpegDecode | - | 321 ms (2.82x) | 114 ms |
| FillPolygon | Case=all-states | 25.8 ms (1.74x) | 14.8 ms |
| FillPolygon | Case=mississippi | 310 us (1.75x) | 177 us |
| FillPolygon | Case=utah | 304 us (2.17x) | 140 us |
| DrawText | Case=Decorated | 593 us (2.16x) | 274 us |
| DrawText | Case=Outlined | 23.6 ms (3.03x) | 7.8 ms |
| DrawText | Case=Plain | 542 us (2.61x) | 208 us |
| DrawText | Case=RepeatedGlyphs | 604 us (2.68x) | 225 us |
| DrawShapes | Case=DrawBeziers | 5.7 ms (1.98x) | 2.9 ms |
| DrawShapes | Case=DrawPolygon | 896 us (1.43x) | 628 us |
| DrawShapes | Case=EllipseStressTest | 17.0 ms (2.43x) | 7.0 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.2 ms (1.40x) | 1.5 ms |
| DrawShapes | Case=FillRectangle | 543 us (0.92x) | 593 us |
| DrawShapes | Case=FillWithPattern | 262 us (0.75x) | 349 us |
| MapRender | - | 30.0 ms (1.39x) | 21.6 ms |
| UiFrame | Case=AnimationTick | 6.2 ms (2.11x) | 2.9 ms |
| UiFrame | Case=DataGrid | 8.6 ms (4.69x) | 1.8 ms |
| UiFrame | Case=DirtyRegion | 416 us (3.80x) | 110 us |
| UiFrame | Case=Effects | 37.2 ms (2.64x) | 14.1 ms |
| UiFrame | Case=OpacityLayers | 54.1 ms (8.31x) | 6.5 ms |
| UiFrame | Case=WindowFrame-1080p | 6.1 ms (2.03x) | 3.0 ms |
| UiFrame | Case=WindowFrame-4K | 12.6 ms (1.27x) | 9.9 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 8.2 ms (1.69x) | 4.8 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 9.1 ms (1.26x) | 7.2 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 13.9 ms (1.22x) | 11.4 ms |
| ComplexVector | - | 194 ms |  |
| Processing | Case=Crop | 79.9 us (0.20x) | 393 us |
| Processing | Case=Resize | 18.0 ms (6.75x) | 2.7 ms |
| Processing | Case=Rotate | 31.6 ms (3.11x) | 10.2 ms |
| Processing | Case=Skew | 28.9 ms (3.42x) | 8.4 ms |
| GaussianBlur | - |  | 62.4 ms |
| Throughput | Workers=1, Workload=DrawScene | 5.5 ms (1.63x) | 3.4 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 36.9 ms (1.31x) | 28.3 ms |
| Throughput | Workers=2, Workload=DrawScene | 6.1 ms (1.75x) | 3.5 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 35.9 ms (1.23x) | 29.1 ms |
| Throughput | Workers=4, Workload=DrawScene | 7.3 ms (1.84x) | 4.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 39.1 ms (1.11x) | 35.1 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 311 ms | 2.6 ms | 81.5 MB | 0.89 |  |
| - | SkiaSharp | 350 ms | 7.6 ms | 12.5 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 256 ms | 569 us | 12.5 KB | 0.73 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.0 ms | 246 us | 101.1 KB | 1.19 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 11.0 ms | 45.5 us | 432 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 9.6 ms | 24.2 us | 79.2 KB | 1.44 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.7 ms | 60.1 us | 425 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.3 ms | 33.3 us | 83.6 KB | 1.28 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.0 ms | 76.8 us | 430 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 14.4 ms | 323 us | 101.1 KB | 0.77 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 18.8 ms | 175 us | 453 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 10.3 ms | 61.3 us | 83.6 KB | 1.25 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 8.2 ms | 178 us | 427 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 11.0 ms | 46.4 us | 88.6 KB | 1.07 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.3 ms | 32.3 us | 433 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 77.6 ms | 2.2 ms | 3.1 MB | 0.86 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 90.6 ms | 1.1 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 62.9 ms | 561 us | 2.1 MB | 1.37 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 46.0 ms | 253 us | 472 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 67.3 ms | 308 us | 2.1 MB | 1.10 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 61.3 ms | 338 us | 501 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 155 ms | 4.5 ms | 12.2 MB | 0.97 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 160 ms | 2.5 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 120 ms | 1.7 ms | 6.1 MB | 1.44 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 83.9 ms | 1.3 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 132 ms | 1.2 ms | 6.1 MB | 1.15 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 114 ms | 769 us | 583 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 20.9 ms | 266 us | 260.7 KB | 1.13 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 18.5 ms | 199 us | 441 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 16.0 ms | 156 us | 218.3 KB | 1.53 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.4 ms | 24.5 us | 438 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 17.2 ms | 121 us | 237.1 KB | 1.27 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.5 ms | 195 us | 434 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.6 ms | 16.4 us | 17.0 KB | 0.71 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.7 ms | 71.0 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.9 ms | 28.8 us | 16.1 KB | 1.23 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.6 ms | 3.6 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.1 ms | 15.2 us | 16.3 KB | 0.99 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.1 ms | 52.3 us | 420 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.0 ms | 357 us | 94.3 KB | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 13.1 ms | 64.0 us | 435 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 10.5 ms | 119 us | 83.6 KB | 1.47 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 7.2 ms | 67.4 us | 431 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 11.9 ms | 230 us | 88.6 KB | 1.46 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.1 ms | 59.8 us | 427 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 321 ms | 3.8 ms | 32.2 MB | 2.82 |  |
| - | SkiaSharp | 114 ms | 1.2 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 25.8 ms | 313 us | 4.2 MB | 1.74 |  |
| Case=all-states | SkiaSharp | 14.8 ms | 106 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 310 us | 970 ns | 8.3 KB | 1.75 |  |
| Case=mississippi | SkiaSharp | 177 us | 3.0 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 304 us | 1.9 us | 240 B | 2.17 |  |
| Case=utah | SkiaSharp | 140 us | 1.2 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 593 us | 2.1 us | 7.3 KB | 2.16 |  |
| Case=Decorated | SkiaSharp | 274 us | 1.5 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 23.6 ms | 477 us | 9.8 MB | 3.03 |  |
| Case=Outlined | SkiaSharp | 7.8 ms | 96.0 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 542 us | 4.9 us | 0 B | 2.61 |  |
| Case=Plain | SkiaSharp | 208 us | 1.5 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 604 us | 12.5 us | 0 B | 2.68 |  |
| Case=RepeatedGlyphs | SkiaSharp | 225 us | 2.4 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 5.7 ms | 39.9 us | 521.3 KB | 1.98 |  |
| Case=DrawBeziers | SkiaSharp | 2.9 ms | 6.1 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 896 us | 6.2 us | 48.2 KB | 1.43 |  |
| Case=DrawPolygon | SkiaSharp | 628 us | 10.0 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 17.0 ms | 481 us | 1.6 MB | 2.43 |  |
| Case=EllipseStressTest | SkiaSharp | 7.0 ms | 60.5 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.2 ms | 40.0 us | 6.8 KB | 1.40 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.5 ms | 13.3 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 543 us | 13.4 us | 0 B | 0.92 |  |
| Case=FillRectangle | SkiaSharp | 593 us | 7.0 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 262 us | 6.2 us | 9.1 KB | 0.75 |  |
| Case=FillWithPattern | SkiaSharp | 349 us | 3.5 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 30.0 ms | 839 us | 45.0 MB | 1.39 |  |
| - | SkiaSharp | 21.6 ms | 641 us | 82 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.2 ms | 143 us | 1.8 MB | 2.11 |  |
| Case=AnimationTick | SkiaSharp | 2.9 ms | 14.1 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 8.6 ms | 186 us | 1.7 MB | 4.69 |  |
| Case=DataGrid | SkiaSharp | 1.8 ms | 18.1 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 416 us | 1.6 us | 170.5 KB | 3.80 |  |
| Case=DirtyRegion | SkiaSharp | 110 us | 401 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 37.2 ms | 836 us | 10.5 MB | 2.64 |  |
| Case=Effects | SkiaSharp | 14.1 ms | 93.6 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 54.1 ms | 198 us | 14.1 MB | 8.31 |  |
| Case=OpacityLayers | SkiaSharp | 6.5 ms | 112 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 6.1 ms | 113 us | 2.7 MB | 2.03 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.0 ms | 56.3 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 12.6 ms | 224 us | 985.4 KB | 1.27 |  |
| Case=WindowFrame-4K | SkiaSharp | 9.9 ms | 14.6 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 8.2 ms | 93.7 us | 948.1 KB | 1.69 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.8 ms | 28.5 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 9.1 ms | 78.0 us | 966.1 KB | 1.26 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 7.2 ms | 82.3 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 13.9 ms | 103 us | 986.4 KB | 1.22 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 11.4 ms | 136 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 194 ms | 1.6 ms | 59.4 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 79.9 us | 1.8 us | 296 B | 0.20 |  |
| Case=Crop | SkiaSharp | 393 us | 1.5 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 18.0 ms | 261 us | 171.2 KB | 6.75 |  |
| Case=Resize | SkiaSharp | 2.7 ms | 27.7 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 31.6 ms | 480 us | 34.2 KB | 3.11 |  |
| Case=Rotate | SkiaSharp | 10.2 ms | 76.4 us | 264 B | 1.00 |  |
| Case=Skew | SDM new | 28.9 ms | 707 us | 34.2 KB | 3.42 |  |
| Case=Skew | SkiaSharp | 8.4 ms | 51.1 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 62.4 ms | 643 us | 372 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 5.5 ms | 33.5 us | 381.9 KB | 1.63 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.4 ms | 50.1 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 36.9 ms | 322 us | 575.9 KB | 1.31 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 28.3 ms | 128 us | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 6.1 ms | 55.1 us | 763.9 KB | 1.75 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.5 ms | 63.8 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 35.9 ms | 492 us | 1.1 MB | 1.23 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 29.1 ms | 212 us | 5.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 7.3 ms | 16.1 us | 1.5 MB | 1.84 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 4.0 ms | 77.1 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 39.1 ms | 1.1 ms | 3.6 MB | 1.11 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 35.1 ms | 785 us | 9.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 182 | 327 | 547 | 1.80x | 3.01x | 381.9 KB | 381.9 KB | 0.54x |  |
| DrawScene | SkiaSharp | 295 | 573 | 1006 | 1.94x | 3.40x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 27.1 | 55.7 | 102 | 2.06x | 3.78x | 575.9 KB | 929.3 KB | 0.90x |  |
| LoadResizeSave | SkiaSharp | 35.4 | 68.6 | 114 | 1.94x | 3.22x | 2.5 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 182 | 327 | 547 | 90% | 75% |
| DrawScene | SkiaSharp | 295 | 573 | 1006 | 97% | 85% |
| LoadResizeSave | SDM new | 27.1 | 55.7 | 102 | 103% | 95% |
| LoadResizeSave | SkiaSharp | 35.4 | 68.6 | 114 | 97% | 81% |
