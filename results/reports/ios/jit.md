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
build:    PublishTrimmed= MtouchDebug= Optimize=true MtouchLink= _IsPublishing= TrimMode=partial MtouchUseLlvm=true PublishAot= BenchConfig=jit Configuration=Release RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=false TargetFramework=net10.0-ios
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/B5A5C1A7-1EB7-424E-AAF0-DD07CB38663B/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit:      0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=jit Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
          built in 126 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 138M, executable 75 MB
          Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
          aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
          AOT compiler invocations: 59, of which with LLVM: 59
          executable sha256: 89dcddadc5d99f98
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/B5A5C1A7-1EB7-424E-AAF0-DD07CB38663B/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/B5A5C1A7-1EB7-424E-AAF0-DD07CB38663B/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 499 ms (1.23x) | 407 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.6 ms (1.09x) | 12.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 10.5 ms (1.46x) | 7.2 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 11.5 ms (1.31x) | 8.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 15.1 ms (0.74x) | 20.4 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 11.4 ms (1.25x) | 9.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.2 ms (0.99x) | 12.4 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 87.2 ms (0.96x) | 91.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 67.5 ms (1.26x) | 53.5 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 76.1 ms (1.15x) | 66.2 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 178 ms (1.02x) | 175 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 139 ms (1.55x) | 89.6 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 157 ms (1.30x) | 120 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 22.5 ms (1.07x) | 21.1 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 17.9 ms (1.52x) | 11.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 19.6 ms (1.38x) | 14.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.1 ms (0.86x) | 3.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.4 ms (1.39x) | 1.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.5 ms (1.14x) | 2.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 14.3 ms (1.05x) | 13.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 11.2 ms (1.52x) | 7.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 11.9 ms (1.33x) | 8.9 ms |
| JpegDecode | - | 319 ms (2.48x) | 128 ms |
| FillPolygon | Case=all-states | 29.2 ms (1.99x) | 14.7 ms |
| FillPolygon | Case=mississippi | 362 us (2.07x) | 175 us |
| FillPolygon | Case=utah | 315 us (2.30x) | 137 us |
| DrawText | Case=Decorated | 619 us (2.17x) | 286 us |
| DrawText | Case=Outlined | 24.8 ms (3.00x) | 8.3 ms |
| DrawText | Case=Plain | 559 us (2.50x) | 224 us |
| DrawText | Case=RepeatedGlyphs | 589 us (2.69x) | 219 us |
| DrawShapes | Case=DrawBeziers | 6.2 ms (2.10x) | 2.9 ms |
| DrawShapes | Case=DrawPolygon | 985 us (1.40x) | 704 us |
| DrawShapes | Case=EllipseStressTest | 18.0 ms (2.15x) | 8.3 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.1 ms (1.23x) | 1.7 ms |
| DrawShapes | Case=FillRectangle | 580 us (0.88x) | 658 us |
| DrawShapes | Case=FillWithPattern | 267 us (0.72x) | 372 us |
| MapRender | - | 32.6 ms (1.58x) | 20.6 ms |
| UiFrame | Case=AnimationTick | 7.0 ms (2.29x) | 3.0 ms |
| UiFrame | Case=DataGrid | 9.9 ms (5.26x) | 1.9 ms |
| UiFrame | Case=DirtyRegion | 493 us (3.83x) | 129 us |
| UiFrame | Case=Effects | 40.2 ms (2.60x) | 15.5 ms |
| UiFrame | Case=OpacityLayers | 61.4 ms (8.23x) | 7.5 ms |
| UiFrame | Case=WindowFrame-1080p | 6.6 ms (1.97x) | 3.3 ms |
| UiFrame | Case=WindowFrame-4K | 14.0 ms (1.26x) | 11.1 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 7.5 ms (1.37x) | 5.5 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 10.7 ms (1.51x) | 7.1 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 15.4 ms (1.26x) | 12.3 ms |
| ComplexVector | - | 207 ms |  |
| Processing | Case=Crop | 85.8 us (0.20x) | 434 us |
| Processing | Case=Resize | 18.9 ms (6.93x) | 2.7 ms |
| Processing | Case=Rotate | 33.9 ms (2.76x) | 12.3 ms |
| Processing | Case=Skew | 28.3 ms (2.83x) | 10.0 ms |
| GaussianBlur | - |  | 69.6 ms |
| Throughput | Workers=1, Workload=DrawScene | 6.9 ms (2.00x) | 3.4 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 39.7 ms (1.42x) | 27.9 ms |
| Throughput | Workers=2, Workload=DrawScene | 8.4 ms (2.32x) | 3.6 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 41.5 ms (1.32x) | 31.6 ms |
| Throughput | Workers=4, Workload=DrawScene | 9.3 ms (2.05x) | 4.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 47.7 ms (1.32x) | 36.1 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 499 ms | 26.4 ms | 73.2 MB | 1.23 |  |
| - | SkiaSharp | 407 ms | 2.2 ms | 12.5 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 308 ms | 1.6 ms | 12.5 KB | 0.76 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.6 ms | 302 us | 109.1 KB | 1.09 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 12.5 ms | 213 us | 433 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 10.5 ms | 209 us | 83.6 KB | 1.46 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 7.2 ms | 65.8 us | 426 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 11.5 ms | 160 us | 88.6 KB | 1.31 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.8 ms | 92.0 us | 432 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 15.1 ms | 364 us | 109.0 KB | 0.74 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.4 ms | 160 us | 463 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 11.4 ms | 236 us | 88.6 KB | 1.25 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 9.1 ms | 93.2 us | 429 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 12.2 ms | 191 us | 94.3 KB | 0.99 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 12.4 ms | 394 us | 435 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 87.2 ms | 1.3 ms | 3.1 MB | 0.96 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 91.1 ms | 1.6 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 67.5 ms | 509 us | 2.1 MB | 1.26 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 53.5 ms | 774 us | 491 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 76.1 ms | 2.1 ms | 2.1 MB | 1.15 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 66.2 ms | 1.7 ms | 544 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 178 ms | 3.5 ms | 12.2 MB | 1.02 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 175 ms | 2.8 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 139 ms | 2.6 ms | 6.1 MB | 1.55 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 89.6 ms | 1.5 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 157 ms | 1.2 ms | 12.2 MB | 1.30 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 120 ms | 1.4 ms | 583 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 22.5 ms | 600 us | 291.0 KB | 1.07 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.1 ms | 334 us | 444 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 17.9 ms | 285 us | 237.1 KB | 1.52 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 11.8 ms | 116 us | 439 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 19.6 ms | 420 us | 260.7 KB | 1.38 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 14.1 ms | 75.1 us | 436 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.1 ms | 88.1 us | 17.5 KB | 0.86 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.6 ms | 48.0 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.4 ms | 69.5 us | 16.6 KB | 1.39 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.7 ms | 49.7 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.5 ms | 21.9 us | 16.9 KB | 1.14 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.2 ms | 41.3 us | 420 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 14.3 ms | 283 us | 109.0 KB | 1.05 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 13.7 ms | 182 us | 437 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 11.2 ms | 241 us | 88.6 KB | 1.52 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 7.3 ms | 75.0 us | 431 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 11.9 ms | 53.2 us | 88.6 KB | 1.33 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.9 ms | 145 us | 429 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 319 ms | 10.4 ms | 32.2 MB | 2.48 |  |
| - | SkiaSharp | 128 ms | 2.7 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 29.2 ms | 453 us | 4.2 MB | 1.99 |  |
| Case=all-states | SkiaSharp | 14.7 ms | 109 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 362 us | 6.9 us | 8.3 KB | 2.07 |  |
| Case=mississippi | SkiaSharp | 175 us | 2.4 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 315 us | 4.7 us | 240 B | 2.30 |  |
| Case=utah | SkiaSharp | 137 us | 2.4 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 619 us | 7.7 us | 7.3 KB | 2.17 |  |
| Case=Decorated | SkiaSharp | 286 us | 3.2 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 24.8 ms | 219 us | 9.9 MB | 3.00 |  |
| Case=Outlined | SkiaSharp | 8.3 ms | 80.3 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 559 us | 5.3 us | 0 B | 2.50 |  |
| Case=Plain | SkiaSharp | 224 us | 3.7 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 589 us | 6.6 us | 0 B | 2.69 |  |
| Case=RepeatedGlyphs | SkiaSharp | 219 us | 5.1 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.2 ms | 166 us | 521.3 KB | 2.10 |  |
| Case=DrawBeziers | SkiaSharp | 2.9 ms | 84.0 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 985 us | 12.0 us | 48.2 KB | 1.40 |  |
| Case=DrawPolygon | SkiaSharp | 704 us | 5.5 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 18.0 ms | 264 us | 1.6 MB | 2.15 |  |
| Case=EllipseStressTest | SkiaSharp | 8.3 ms | 228 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.1 ms | 32.5 us | 6.8 KB | 1.23 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.7 ms | 41.9 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 580 us | 7.1 us | 0 B | 0.88 |  |
| Case=FillRectangle | SkiaSharp | 658 us | 12.4 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 267 us | 2.4 us | 9.1 KB | 0.72 |  |
| Case=FillWithPattern | SkiaSharp | 372 us | 2.4 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 32.6 ms | 248 us | 45.1 MB | 1.58 |  |
| - | SkiaSharp | 20.6 ms | 512 us | 81 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 7.0 ms | 24.1 us | 1.8 MB | 2.29 |  |
| Case=AnimationTick | SkiaSharp | 3.0 ms | 20.5 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 9.9 ms | 78.2 us | 1.8 MB | 5.26 |  |
| Case=DataGrid | SkiaSharp | 1.9 ms | 12.4 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 493 us | 3.9 us | 170.5 KB | 3.83 |  |
| Case=DirtyRegion | SkiaSharp | 129 us | 1.7 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 40.2 ms | 354 us | 10.5 MB | 2.60 |  |
| Case=Effects | SkiaSharp | 15.5 ms | 248 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 61.4 ms | 560 us | 14.1 MB | 8.23 |  |
| Case=OpacityLayers | SkiaSharp | 7.5 ms | 287 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 6.6 ms | 62.6 us | 2.7 MB | 1.97 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.3 ms | 88.9 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 14.0 ms | 326 us | 985.4 KB | 1.26 |  |
| Case=WindowFrame-4K | SkiaSharp | 11.1 ms | 126 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 7.5 ms | 113 us | 948.2 KB | 1.37 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 5.5 ms | 196 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 10.7 ms | 118 us | 966.1 KB | 1.51 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 7.1 ms | 20.8 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 15.4 ms | 168 us | 986.4 KB | 1.26 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 12.3 ms | 305 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 207 ms | 2.9 ms | 58.2 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 85.8 us | 2.1 us | 296 B | 0.20 |  |
| Case=Crop | SkiaSharp | 434 us | 9.8 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 18.9 ms | 129 us | 190.6 KB | 6.93 |  |
| Case=Resize | SkiaSharp | 2.7 ms | 34.0 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 33.9 ms | 826 us | 34.2 KB | 2.76 |  |
| Case=Rotate | SkiaSharp | 12.3 ms | 231 us | 265 B | 1.00 |  |
| Case=Skew | SDM new | 28.3 ms | 171 us | 34.2 KB | 2.83 |  |
| Case=Skew | SkiaSharp | 10.0 ms | 212 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 69.6 ms | 280 us | 372 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 6.9 ms | 93.7 us | 381.9 KB | 2.00 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.4 ms | 83.2 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 39.7 ms | 624 us | 829.3 KB | 1.42 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 27.9 ms | 276 us | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 8.4 ms | 74.8 us | 763.9 KB | 2.32 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.6 ms | 60.7 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 41.5 ms | 1.3 ms | 1.2 MB | 1.32 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 31.6 ms | 525 us | 5.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 9.3 ms | 545 us | 1.5 MB | 2.05 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 4.5 ms | 317 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 47.7 ms | 1.7 ms | 3.0 MB | 1.32 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 36.1 ms | 381 us | 9.9 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 146 | 238 | 431 | 1.63x | 2.95x | 381.9 KB | 381.9 KB | 0.49x |  |
| DrawScene | SkiaSharp | 292 | 553 | 883 | 1.90x | 3.03x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 25.2 | 48.1 | 83.8 | 1.91x | 3.33x | 829.3 KB | 757.3 KB | 0.76x |  |
| LoadResizeSave | SkiaSharp | 35.9 | 63.4 | 111 | 1.77x | 3.09x | 2.5 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 146 | 238 | 431 | 82% | 74% |
| DrawScene | SkiaSharp | 292 | 553 | 883 | 95% | 76% |
| LoadResizeSave | SDM new | 25.2 | 48.1 | 83.8 | 96% | 83% |
| LoadResizeSave | SkiaSharp | 35.9 | 63.4 | 111 | 88% | 77% |
