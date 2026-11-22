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
build:    PublishTrimmed= MtouchDebug= Optimize=true MtouchLink= _IsPublishing= TrimMode=partial MtouchUseLlvm=false PublishAot= BenchConfig=aot Configuration=Release RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true TargetFramework=net10.0-ios
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd False, AdvSimd.Arm64 False
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/B9EE2A8C-0E7D-4AAB-8DB4-2B39144F38B2/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit:      0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=aot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=false PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
          built in 29 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 123M, executable 58 MB
          Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
          aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
          AOT compiler invocations: 59, of which with LLVM: 0
          executable sha256: 3f2659d620aa66ac
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/B9EE2A8C-0E7D-4AAB-8DB4-2B39144F38B2/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/B9EE2A8C-0E7D-4AAB-8DB4-2B39144F38B2/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 665 ms (1.85x) | 360 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 23.0 ms (1.78x) | 12.9 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 19.3 ms (2.68x) | 7.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 19.7 ms (2.17x) | 9.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 27.6 ms (1.25x) | 22.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 20.8 ms (2.32x) | 9.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 21.5 ms (1.78x) | 12.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 159 ms (1.65x) | 96.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 122 ms (2.32x) | 52.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 130 ms (1.77x) | 73.6 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 294 ms (1.64x) | 180 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 239 ms (2.52x) | 95.2 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 262 ms (2.10x) | 125 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 37.2 ms (1.75x) | 21.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 29.6 ms (2.61x) | 11.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 32.4 ms (2.19x) | 14.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 5.6 ms (1.50x) | 3.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 4.0 ms (2.19x) | 1.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 4.3 ms (1.88x) | 2.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 24.8 ms (1.62x) | 15.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 18.2 ms (2.54x) | 7.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 20.3 ms (2.25x) | 9.0 ms |
| JpegDecode | - | 540 ms (4.52x) | 119 ms |
| FillPolygon | Case=all-states | 38.0 ms (2.55x) | 14.9 ms |
| FillPolygon | Case=mississippi | 652 us (3.73x) | 175 us |
| FillPolygon | Case=utah | 628 us (4.33x) | 145 us |
| DrawText | Case=Decorated | 1.3 ms (3.97x) | 327 us |
| DrawText | Case=Outlined | 46.3 ms (5.61x) | 8.2 ms |
| DrawText | Case=Plain | 1.2 ms (4.88x) | 239 us |
| DrawText | Case=RepeatedGlyphs | 1.3 ms (5.72x) | 219 us |
| DrawShapes | Case=DrawBeziers | 13.3 ms (4.65x) | 2.9 ms |
| DrawShapes | Case=DrawPolygon | 2.2 ms (3.19x) | 699 us |
| DrawShapes | Case=EllipseStressTest | 36.1 ms (4.73x) | 7.6 ms |
| DrawShapes | Case=FillPathGradientBrush | 4.7 ms (2.83x) | 1.7 ms |
| DrawShapes | Case=FillRectangle | 1.3 ms (1.87x) | 685 us |
| DrawShapes | Case=FillWithPattern | 466 us (1.26x) | 370 us |
| MapRender | - | 53.5 ms (2.49x) | 21.5 ms |
| UiFrame | Case=AnimationTick | 13.3 ms (4.27x) | 3.1 ms |
| UiFrame | Case=DataGrid | 15.3 ms (7.64x) | 2.0 ms |
| UiFrame | Case=DirtyRegion | 955 us (8.05x) | 119 us |
| UiFrame | Case=Effects | 78.8 ms (5.10x) | 15.5 ms |
| UiFrame | Case=OpacityLayers | 111 ms (14.80x) | 7.5 ms |
| UiFrame | Case=WindowFrame-1080p | 14.0 ms (4.48x) | 3.1 ms |
| UiFrame | Case=WindowFrame-4K | 24.4 ms (2.42x) | 10.1 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 15.8 ms (2.95x) | 5.3 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 21.5 ms (3.16x) | 6.8 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 29.6 ms (2.21x) | 13.4 ms |
| ComplexVector | - | 428 ms |  |
| Processing | Case=Crop | 1.7 ms (4.10x) | 408 us |
| Processing | Case=Resize | 17.9 ms (6.17x) | 2.9 ms |
| Processing | Case=Rotate | 64.7 ms (6.46x) | 10.0 ms |
| Processing | Case=Skew | 61.2 ms (7.02x) | 8.7 ms |
| GaussianBlur | - |  | 68.0 ms |
| Throughput | Workers=1, Workload=DrawScene | 12.9 ms (4.02x) | 3.2 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 74.2 ms (2.68x) | 27.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 13.2 ms (3.57x) | 3.7 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 74.3 ms (2.50x) | 29.7 ms |
| Throughput | Workers=4, Workload=DrawScene | 18.4 ms (4.60x) | 4.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 88.0 ms (2.70x) | 32.5 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 665 ms | 12.8 ms | 81.8 MB | 1.85 |  |
| - | SkiaSharp | 360 ms | 4.1 ms | 12.5 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 278 ms | 765 us | 12.5 KB | 0.77 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 23.0 ms | 302 us | 163.7 KB | 1.78 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 12.9 ms | 108 us | 434 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 19.3 ms | 119 us | 144.9 KB | 2.68 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 7.2 ms | 76.2 us | 426 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 19.7 ms | 154 us | 144.9 KB | 2.17 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 9.1 ms | 212 us | 432 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 27.6 ms | 164 us | 188.7 KB | 1.25 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 22.1 ms | 384 us | 463 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 20.8 ms | 136 us | 144.9 KB | 2.32 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 9.0 ms | 164 us | 429 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 21.5 ms | 138 us | 163.7 KB | 1.78 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 12.0 ms | 281 us | 434 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 159 ms | 819 us | 6.2 MB | 1.65 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 96.6 ms | 828 us | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 122 ms | 476 us | 3.1 MB | 2.32 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 52.5 ms | 318 us | 491 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 130 ms | 1.6 ms | 3.1 MB | 1.77 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 73.6 ms | 457 us | 501 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 294 ms | 3.5 ms | 12.2 MB | 1.64 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 180 ms | 478 us | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 239 ms | 1.1 ms | 12.2 MB | 2.52 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 95.2 ms | 1.1 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 262 ms | 973 us | 12.2 MB | 2.10 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 125 ms | 945 us | 583 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 37.2 ms | 374 us | 388.0 KB | 1.75 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.3 ms | 419 us | 444 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 29.6 ms | 251 us | 331.4 KB | 2.61 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 11.3 ms | 71.6 us | 439 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 32.4 ms | 258 us | 388.0 KB | 2.19 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 14.8 ms | 226 us | 436 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 5.6 ms | 128 us | 20.9 KB | 1.50 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.7 ms | 22.6 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 4.0 ms | 37.3 us | 19.0 KB | 2.19 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.8 ms | 10.4 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 4.3 ms | 56.0 us | 19.6 KB | 1.88 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.3 ms | 14.5 us | 421 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 24.8 ms | 125 us | 163.7 KB | 1.62 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 15.3 ms | 138 us | 439 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 18.2 ms | 230 us | 130.3 KB | 2.54 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 7.2 ms | 32.7 us | 431 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 20.3 ms | 71.4 us | 144.9 KB | 2.25 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 9.0 ms | 116 us | 429 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 540 ms | 4.9 ms | 32.2 MB | 4.52 |  |
| - | SkiaSharp | 119 ms | 594 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 38.0 ms | 822 us | 4.2 MB | 2.55 |  |
| Case=all-states | SkiaSharp | 14.9 ms | 471 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 652 us | 7.0 us | 8.3 KB | 3.73 |  |
| Case=mississippi | SkiaSharp | 175 us | 1.9 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 628 us | 6.2 us | 240 B | 4.33 |  |
| Case=utah | SkiaSharp | 145 us | 1.7 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 1.3 ms | 9.0 us | 7.3 KB | 3.97 |  |
| Case=Decorated | SkiaSharp | 327 us | 29.3 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 46.3 ms | 319 us | 9.9 MB | 5.61 |  |
| Case=Outlined | SkiaSharp | 8.2 ms | 74.4 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 1.2 ms | 8.6 us | 0 B | 4.88 |  |
| Case=Plain | SkiaSharp | 239 us | 3.5 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 1.3 ms | 7.9 us | 0 B | 5.72 |  |
| Case=RepeatedGlyphs | SkiaSharp | 219 us | 1.5 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 13.3 ms | 182 us | 521.3 KB | 4.65 |  |
| Case=DrawBeziers | SkiaSharp | 2.9 ms | 18.6 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 2.2 ms | 21.3 us | 48.2 KB | 3.19 |  |
| Case=DrawPolygon | SkiaSharp | 699 us | 13.4 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 36.1 ms | 366 us | 1.6 MB | 4.73 |  |
| Case=EllipseStressTest | SkiaSharp | 7.6 ms | 104 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 4.7 ms | 71.5 us | 6.8 KB | 2.83 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.7 ms | 20.0 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.3 ms | 41.4 us | 0 B | 1.87 |  |
| Case=FillRectangle | SkiaSharp | 685 us | 8.4 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 466 us | 2.7 us | 9.1 KB | 1.26 |  |
| Case=FillWithPattern | SkiaSharp | 370 us | 1.5 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 53.5 ms | 701 us | 45.1 MB | 2.49 |  |
| - | SkiaSharp | 21.5 ms | 136 us | 82 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 13.3 ms | 29.4 us | 1.9 MB | 4.27 |  |
| Case=AnimationTick | SkiaSharp | 3.1 ms | 41.0 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 15.3 ms | 233 us | 1.8 MB | 7.64 |  |
| Case=DataGrid | SkiaSharp | 2.0 ms | 28.1 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 955 us | 4.8 us | 170.7 KB | 8.05 |  |
| Case=DirtyRegion | SkiaSharp | 119 us | 637 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 78.8 ms | 593 us | 10.5 MB | 5.10 |  |
| Case=Effects | SkiaSharp | 15.5 ms | 502 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 111 ms | 333 us | 14.1 MB | 14.80 |  |
| Case=OpacityLayers | SkiaSharp | 7.5 ms | 97.7 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 14.0 ms | 170 us | 2.7 MB | 4.48 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.1 ms | 45.5 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 24.4 ms | 126 us | 985.4 KB | 2.42 |  |
| Case=WindowFrame-4K | SkiaSharp | 10.1 ms | 105 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 15.8 ms | 348 us | 948.2 KB | 2.95 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 5.3 ms | 55.0 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 21.5 ms | 156 us | 966.1 KB | 3.16 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.8 ms | 88.2 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 29.6 ms | 392 us | 986.4 KB | 2.21 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 13.4 ms | 104 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 428 ms | 6.7 ms | 59.3 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 1.7 ms | 21.3 us | 296 B | 4.10 |  |
| Case=Crop | SkiaSharp | 408 us | 8.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 17.9 ms | 35.3 us | 185.5 KB | 6.17 |  |
| Case=Resize | SkiaSharp | 2.9 ms | 24.7 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 64.7 ms | 839 us | 34.2 KB | 6.46 |  |
| Case=Rotate | SkiaSharp | 10.0 ms | 175 us | 264 B | 1.00 |  |
| Case=Skew | SDM new | 61.2 ms | 721 us | 1.2 MB | 7.02 |  |
| Case=Skew | SkiaSharp | 8.7 ms | 138 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 68.0 ms | 844 us | 372 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 12.9 ms | 112 us | 382.0 KB | 4.02 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.2 ms | 34.5 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 74.2 ms | 1.7 ms | 703.7 KB | 2.68 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 27.7 ms | 177 us | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 13.2 ms | 69.6 us | 763.9 KB | 3.57 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.7 ms | 14.6 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 74.3 ms | 1.4 ms | 1.4 MB | 2.50 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 29.7 ms | 234 us | 5.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 18.4 ms | 1.2 ms | 1.5 MB | 4.60 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 4.0 ms | 67.7 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 88.0 ms | 2.6 ms | 4.1 MB | 2.70 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 32.5 ms | 370 us | 9.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 77.7 | 152 | 217 | 1.96x | 2.80x | 382.0 KB | 381.9 KB | 0.22x |  |
| DrawScene | SkiaSharp | 313 | 542 | 1000 | 1.73x | 3.20x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 13.5 | 26.9 | 45.5 | 2.00x | 3.38x | 703.7 KB | 1.0 MB | 0.37x |  |
| LoadResizeSave | SkiaSharp | 36.1 | 67.4 | 123 | 1.87x | 3.41x | 2.5 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 77.7 | 152 | 217 | 98% | 70% |
| DrawScene | SkiaSharp | 313 | 542 | 1000 | 87% | 80% |
| LoadResizeSave | SDM new | 13.5 | 26.9 | 45.5 | 100% | 84% |
| LoadResizeSave | SkiaSharp | 36.1 | 67.4 | 123 | 93% | 85% |
