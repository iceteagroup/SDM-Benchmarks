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
build:    PublishTrimmed= MtouchDebug= Optimize=true MtouchLink= _IsPublishing= TrimMode=partial MtouchUseLlvm=true PublishAot= BenchConfig=llvm Configuration=Release RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true TargetFramework=net10.0-ios
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/6C38F6B2-ED59-4634-A57A-117D0AB78326/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit:      0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=llvm Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
          built in 126 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 138M, executable 75 MB
          Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
          aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
          AOT compiler invocations: 59, of which with LLVM: 59
          executable sha256: c7aeb8c5f05b86a3
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/6C38F6B2-ED59-4634-A57A-117D0AB78326/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/6C38F6B2-ED59-4634-A57A-117D0AB78326/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 341 ms (0.93x) | 366 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.1 ms (1.11x) | 11.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 10.1 ms (1.48x) | 6.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 10.8 ms (1.27x) | 8.6 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 14.6 ms (0.74x) | 19.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 11.2 ms (1.28x) | 8.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 11.9 ms (1.06x) | 11.2 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 80.9 ms (0.92x) | 87.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 67.5 ms (1.34x) | 50.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 68.2 ms (1.03x) | 66.4 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 167 ms (1.01x) | 165 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 128 ms (1.47x) | 87.0 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 138 ms (1.20x) | 115 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.3 ms (1.12x) | 19.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 16.8 ms (1.56x) | 10.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 19.0 ms (1.43x) | 13.3 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms (0.76x) | 3.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.0 ms (1.09x) | 1.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.2 ms (1.00x) | 2.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 13.1 ms (0.93x) | 14.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 10.3 ms (1.49x) | 6.9 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 11.1 ms (1.27x) | 8.8 ms |
| JpegDecode | - | 311 ms (2.39x) | 130 ms |
| FillPolygon | Case=all-states | 26.8 ms (1.62x) | 16.5 ms |
| FillPolygon | Case=mississippi | 359 us (1.76x) | 203 us |
| FillPolygon | Case=utah | 325 us (2.08x) | 156 us |
| DrawText | Case=Decorated | 674 us (2.25x) | 300 us |
| DrawText | Case=Outlined | 25.3 ms (2.98x) | 8.5 ms |
| DrawText | Case=Plain | 635 us (2.79x) | 228 us |
| DrawText | Case=RepeatedGlyphs | 609 us (2.66x) | 229 us |
| DrawShapes | Case=DrawBeziers | 6.6 ms (2.40x) | 2.7 ms |
| DrawShapes | Case=DrawPolygon | 1.1 ms (1.64x) | 652 us |
| DrawShapes | Case=EllipseStressTest | 18.2 ms (2.52x) | 7.2 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.3 ms (1.46x) | 1.5 ms |
| DrawShapes | Case=FillRectangle | 620 us (1.06x) | 587 us |
| DrawShapes | Case=FillWithPattern | 275 us (0.79x) | 350 us |
| MapRender | - | 32.3 ms (1.63x) | 19.8 ms |
| UiFrame | Case=AnimationTick | 6.8 ms (2.46x) | 2.8 ms |
| UiFrame | Case=DataGrid | 9.4 ms (4.60x) | 2.0 ms |
| UiFrame | Case=DirtyRegion | 487 us (4.27x) | 114 us |
| UiFrame | Case=Effects | 41.8 ms (2.76x) | 15.2 ms |
| UiFrame | Case=OpacityLayers | 62.3 ms (8.92x) | 7.0 ms |
| UiFrame | Case=WindowFrame-1080p | 8.3 ms (2.73x) | 3.0 ms |
| UiFrame | Case=WindowFrame-4K | 15.7 ms (1.58x) | 10.0 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 8.9 ms (1.59x) | 5.6 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 11.1 ms (1.54x) | 7.2 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 15.9 ms (1.11x) | 14.3 ms |
| ComplexVector | - | 205 ms |  |
| Processing | Case=Crop | 79.1 us (0.19x) | 412 us |
| Processing | Case=Resize | 18.4 ms (6.64x) | 2.8 ms |
| Processing | Case=Rotate | 29.8 ms (2.51x) | 11.8 ms |
| Processing | Case=Skew | 30.1 ms (2.88x) | 10.5 ms |
| GaussianBlur | - |  | 67.7 ms |
| Throughput | Workers=1, Workload=DrawScene | 6.0 ms (1.57x) | 3.8 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 39.1 ms (1.32x) | 29.6 ms |
| Throughput | Workers=2, Workload=DrawScene | 6.7 ms (1.49x) | 4.5 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 36.3 ms (1.05x) | 34.4 ms |
| Throughput | Workers=4, Workload=DrawScene | 8.2 ms (1.20x) | 6.8 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 40.0 ms (1.06x) | 37.8 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 341 ms | 8.4 ms | 85.9 MB | 0.93 |  |
| - | SkiaSharp | 366 ms | 7.6 ms | 12.5 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 267 ms | 1.8 ms | 12.5 KB | 0.73 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.1 ms | 173 us | 101.1 KB | 1.11 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 11.8 ms | 183 us | 433 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 10.1 ms | 95.7 us | 83.6 KB | 1.48 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.8 ms | 64.5 us | 426 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 10.8 ms | 73.7 us | 88.6 KB | 1.27 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.6 ms | 108 us | 431 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 14.6 ms | 80.6 us | 109.0 KB | 0.74 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 19.7 ms | 162 us | 457 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 11.2 ms | 76.6 us | 88.6 KB | 1.28 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 8.8 ms | 78.0 us | 428 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 11.9 ms | 92.5 us | 94.3 KB | 1.06 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 11.2 ms | 167 us | 434 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 80.9 ms | 908 us | 3.1 MB | 0.92 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 87.6 ms | 1.7 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 67.5 ms | 1.5 ms | 2.1 MB | 1.34 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 50.3 ms | 428 us | 472 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 68.2 ms | 303 us | 2.1 MB | 1.03 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 66.4 ms | 523 us | 501 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 167 ms | 1.1 ms | 12.2 MB | 1.01 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 165 ms | 1.7 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 128 ms | 1.3 ms | 6.1 MB | 1.47 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 87.0 ms | 1.7 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 138 ms | 1.6 ms | 6.1 MB | 1.20 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 115 ms | 1.3 ms | 583 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 21.3 ms | 231 us | 291.0 KB | 1.12 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 19.0 ms | 161 us | 444 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 16.8 ms | 297 us | 218.3 KB | 1.56 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.8 ms | 145 us | 439 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 19.0 ms | 234 us | 237.1 KB | 1.43 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.3 ms | 223 us | 434 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.7 ms | 47.7 us | 17.1 KB | 0.76 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.6 ms | 76.4 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.0 ms | 8.7 us | 16.4 KB | 1.09 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.8 ms | 35.7 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.2 ms | 13.3 us | 16.5 KB | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.2 ms | 41.2 us | 420 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 13.1 ms | 119 us | 101.1 KB | 0.93 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 14.2 ms | 148 us | 435 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 10.3 ms | 65.4 us | 83.6 KB | 1.49 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.9 ms | 52.9 us | 431 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 11.1 ms | 104 us | 88.6 KB | 1.27 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.8 ms | 179 us | 428 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 311 ms | 5.4 ms | 32.2 MB | 2.39 |  |
| - | SkiaSharp | 130 ms | 910 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 26.8 ms | 586 us | 4.2 MB | 1.62 |  |
| Case=all-states | SkiaSharp | 16.5 ms | 150 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 359 us | 9.6 us | 8.3 KB | 1.76 |  |
| Case=mississippi | SkiaSharp | 203 us | 2.9 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 325 us | 1.4 us | 240 B | 2.08 |  |
| Case=utah | SkiaSharp | 156 us | 1.6 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 674 us | 7.0 us | 7.3 KB | 2.25 |  |
| Case=Decorated | SkiaSharp | 300 us | 1.4 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 25.3 ms | 357 us | 9.9 MB | 2.98 |  |
| Case=Outlined | SkiaSharp | 8.5 ms | 83.2 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 635 us | 7.4 us | 0 B | 2.79 |  |
| Case=Plain | SkiaSharp | 228 us | 1.9 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 609 us | 11.6 us | 0 B | 2.66 |  |
| Case=RepeatedGlyphs | SkiaSharp | 229 us | 3.7 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 6.6 ms | 92.6 us | 521.3 KB | 2.40 |  |
| Case=DrawBeziers | SkiaSharp | 2.7 ms | 19.3 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.1 ms | 15.2 us | 48.2 KB | 1.64 |  |
| Case=DrawPolygon | SkiaSharp | 652 us | 9.0 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 18.2 ms | 211 us | 1.6 MB | 2.52 |  |
| Case=EllipseStressTest | SkiaSharp | 7.2 ms | 127 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.3 ms | 36.1 us | 6.8 KB | 1.46 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.5 ms | 37.7 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 620 us | 9.8 us | 0 B | 1.06 |  |
| Case=FillRectangle | SkiaSharp | 587 us | 13.0 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 275 us | 1.6 us | 9.1 KB | 0.79 |  |
| Case=FillWithPattern | SkiaSharp | 350 us | 4.3 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 32.3 ms | 564 us | 45.0 MB | 1.63 |  |
| - | SkiaSharp | 19.8 ms | 340 us | 81 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.8 ms | 64.9 us | 1.8 MB | 2.46 |  |
| Case=AnimationTick | SkiaSharp | 2.8 ms | 16.1 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 9.4 ms | 352 us | 1.8 MB | 4.60 |  |
| Case=DataGrid | SkiaSharp | 2.0 ms | 41.4 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 487 us | 9.5 us | 170.5 KB | 4.27 |  |
| Case=DirtyRegion | SkiaSharp | 114 us | 2.0 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 41.8 ms | 1.3 ms | 10.5 MB | 2.76 |  |
| Case=Effects | SkiaSharp | 15.2 ms | 171 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 62.3 ms | 672 us | 14.1 MB | 8.92 |  |
| Case=OpacityLayers | SkiaSharp | 7.0 ms | 79.9 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 8.3 ms | 236 us | 2.7 MB | 2.73 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.0 ms | 85.1 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 15.7 ms | 193 us | 1.0 MB | 1.58 |  |
| Case=WindowFrame-4K | SkiaSharp | 10.0 ms | 138 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 8.9 ms | 171 us | 948.2 KB | 1.59 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 5.6 ms | 43.1 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 11.1 ms | 229 us | 966.1 KB | 1.54 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 7.2 ms | 142 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 15.9 ms | 172 us | 986.4 KB | 1.11 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 14.3 ms | 74.9 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 205 ms | 819 us | 58.2 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 79.1 us | 529 ns | 296 B | 0.19 |  |
| Case=Crop | SkiaSharp | 412 us | 9.0 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 18.4 ms | 949 us | 185.5 KB | 6.64 |  |
| Case=Resize | SkiaSharp | 2.8 ms | 28.0 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 29.8 ms | 221 us | 34.2 KB | 2.51 |  |
| Case=Rotate | SkiaSharp | 11.8 ms | 84.7 us | 265 B | 1.00 |  |
| Case=Skew | SDM new | 30.1 ms | 517 us | 34.2 KB | 2.88 |  |
| Case=Skew | SkiaSharp | 10.5 ms | 199 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 67.7 ms | 1.1 ms | 372 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 6.0 ms | 104 us | 381.9 KB | 1.57 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.8 ms | 103 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 39.1 ms | 448 us | 575.1 KB | 1.32 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 29.6 ms | 422 us | 2.5 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 6.7 ms | 179 us | 763.9 KB | 1.49 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 4.5 ms | 128 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 36.3 ms | 485 us | 1.2 MB | 1.05 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 34.4 ms | 603 us | 5.0 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 8.2 ms | 401 us | 1.5 MB | 1.20 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 6.8 ms | 609 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 40.0 ms | 898 us | 3.0 MB | 1.06 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 37.8 ms | 1.1 ms | 10.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 167 | 300 | 488 | 1.80x | 2.91x | 381.9 KB | 381.9 KB | 0.83x |  |
| DrawScene | SkiaSharp | 263 | 448 | 585 | 1.70x | 2.22x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 25.6 | 55.1 | 99.9 | 2.15x | 3.90x | 575.1 KB | 777.4 KB | 0.94x |  |
| LoadResizeSave | SkiaSharp | 33.7 | 58.1 | 106 | 1.72x | 3.13x | 2.5 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 167 | 300 | 488 | 90% | 73% |
| DrawScene | SkiaSharp | 263 | 448 | 585 | 85% | 56% |
| LoadResizeSave | SDM new | 25.6 | 55.1 | 99.9 | 108% | 98% |
| LoadResizeSave | SkiaSharp | 33.7 | 58.1 | 106 | 86% | 78% |
