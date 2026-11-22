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
runtime:  .NET 10.0.15 (NativeAOT), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported False, IsDynamicCodeCompiled False
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler= MtouchUseLlvm=true PublishAot=true _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd True, AdvSimd.Arm64 True
gc:       server False, latency Interactive
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/2DBAE906-3F00-49E4-8AA0-629666CD1D77/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit:      0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=nativeaot Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm=true PublishAot=true _IsPublishing=true MtouchLink= PublishTrimmed=true TrimMode=full MtouchDebug= Optimize=true _SdkIsSimulator=true
          built in 29 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app  91M, executable 47 MB
          Mono AOT modules linked: 0; 
          aotdata files: 0; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libSystem.Globalization.Native.dylib libSystem.Security.Cryptography.Native.Apple.dylib libSystem.Net.Security.Native.dylib 
          AOT compiler invocations: 0, of which with LLVM: 0
          executable sha256: c629c742c042619a
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/2DBAE906-3F00-49E4-8AA0-629666CD1D77/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/2DBAE906-3F00-49E4-8AA0-629666CD1D77/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 285 ms (0.73x) | 389 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 9.6 ms (0.89x) | 10.8 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 6.4 ms (0.99x) | 6.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 7.2 ms (0.91x) | 7.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 13.5 ms (0.67x) | 20.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 7.1 ms (0.90x) | 7.9 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 8.4 ms (0.84x) | 10.0 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 63.1 ms (0.76x) | 83.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 46.0 ms (1.03x) | 44.7 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 54.2 ms (0.87x) | 61.9 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 133 ms (0.75x) | 177 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 90.3 ms (0.93x) | 97.4 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 111 ms (0.87x) | 129 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 16.4 ms (0.81x) | 20.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 12.6 ms (1.05x) | 11.9 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 14.2 ms (0.95x) | 14.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.7 ms (0.70x) | 3.9 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 1.5 ms (0.82x) | 1.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 1.9 ms (0.79x) | 2.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 10.5 ms (0.83x) | 12.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 6.2 ms (0.94x) | 6.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 7.1 ms (0.90x) | 8.0 ms |
| JpegDecode | - | 131 ms (1.15x) | 114 ms |
| FillPolygon | Case=all-states | 12.8 ms (0.89x) | 14.5 ms |
| FillPolygon | Case=mississippi | 278 us (1.54x) | 180 us |
| FillPolygon | Case=utah | 260 us (1.89x) | 138 us |
| DrawText | Case=Decorated | 386 us (1.50x) | 257 us |
| DrawText | Case=Outlined | 10.9 ms (1.42x) | 7.7 ms |
| DrawText | Case=Plain | 344 us (1.76x) | 196 us |
| DrawText | Case=RepeatedGlyphs | 368 us (1.78x) | 207 us |
| DrawShapes | Case=DrawBeziers | 4.4 ms (1.66x) | 2.6 ms |
| DrawShapes | Case=DrawPolygon | 754 us (1.17x) | 646 us |
| DrawShapes | Case=EllipseStressTest | 8.9 ms (1.27x) | 7.0 ms |
| DrawShapes | Case=FillPathGradientBrush | 1.4 ms (0.97x) | 1.5 ms |
| DrawShapes | Case=FillRectangle | 482 us (0.83x) | 579 us |
| DrawShapes | Case=FillWithPattern | 191 us (0.54x) | 351 us |
| MapRender | - | 14.7 ms (0.74x) | 20.0 ms |
| UiFrame | Case=AnimationTick | 3.8 ms (1.35x) | 2.8 ms |
| UiFrame | Case=DataGrid | 6.3 ms (4.08x) | 1.5 ms |
| UiFrame | Case=DirtyRegion | 251 us (2.66x) | 94.4 us |
| UiFrame | Case=Effects | 25.7 ms (1.89x) | 13.6 ms |
| UiFrame | Case=OpacityLayers | 22.7 ms (3.66x) | 6.2 ms |
| UiFrame | Case=WindowFrame-1080p | 4.3 ms (1.55x) | 2.8 ms |
| UiFrame | Case=WindowFrame-4K | 8.4 ms (0.82x) | 10.2 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 3.8 ms (0.81x) | 4.7 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 5.2 ms (0.83x) | 6.3 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 8.2 ms (0.74x) | 11.0 ms |
| ComplexVector | - | 75.7 ms |  |
| Processing | Case=Crop | 73.4 us (0.19x) | 397 us |
| Processing | Case=Resize | 6.4 ms (2.46x) | 2.6 ms |
| Processing | Case=Rotate | 17.4 ms (1.68x) | 10.4 ms |
| Processing | Case=Skew | 15.6 ms (1.79x) | 8.7 ms |
| GaussianBlur | - |  | 63.8 ms |
| Throughput | Workers=1, Workload=DrawScene | 3.5 ms (1.17x) | 3.0 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 29.2 ms (1.09x) | 26.7 ms |
| Throughput | Workers=2, Workload=DrawScene | 3.7 ms (1.05x) | 3.5 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 29.7 ms (1.03x) | 29.0 ms |
| Throughput | Workers=4, Workload=DrawScene | 4.4 ms (1.25x) | 3.5 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 32.3 ms (1.05x) | 30.7 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 285 ms | 3.1 ms | 1.8 MB | 0.73 |  |
| - | SkiaSharp | 389 ms | 3.2 ms | 11.6 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 291 ms | 3.5 ms | 11.6 KB | 0.75 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 9.6 ms | 69.7 us | 12.9 KB | 0.89 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 10.8 ms | 92.4 us | 328 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.4 ms | 140 us | 12.9 KB | 0.99 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.5 ms | 72.8 us | 328 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 7.2 ms | 112 us | 12.9 KB | 0.91 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 7.9 ms | 56.8 us | 328 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 13.5 ms | 137 us | 12.8 KB | 0.67 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.0 ms | 87.0 us | 329 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 7.1 ms | 129 us | 12.8 KB | 0.90 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 7.9 ms | 87.6 us | 328 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 8.4 ms | 91.2 us | 12.8 KB | 0.84 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.0 ms | 73.8 us | 328 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 63.1 ms | 525 us | 12.8 KB | 0.76 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 83.3 ms | 1.2 ms | 334 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 46.0 ms | 866 us | 12.8 KB | 1.03 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 44.7 ms | 238 us | 331 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 54.2 ms | 355 us | 12.8 KB | 0.87 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 61.9 ms | 1.2 ms | 332 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 133 ms | 3.1 ms | 47.3 KB | 0.75 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 177 ms | 1.5 ms | 340 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 90.3 ms | 842 us | 47.3 KB | 0.93 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 97.4 ms | 1.6 ms | 334 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 111 ms | 773 us | 47.3 KB | 0.87 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 129 ms | 1.9 ms | 334 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 16.4 ms | 62.0 us | 47.2 KB | 0.81 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 20.2 ms | 430 us | 329 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 12.6 ms | 109 us | 47.2 KB | 1.05 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 11.9 ms | 267 us | 328 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 14.2 ms | 173 us | 47.2 KB | 0.95 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 14.9 ms | 223 us | 329 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.7 ms | 83.8 us | 12.8 KB | 0.70 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.9 ms | 13.4 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 1.5 ms | 7.0 us | 12.8 KB | 0.82 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.8 ms | 41.6 us | 328 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 1.9 ms | 7.6 us | 12.8 KB | 0.79 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.4 ms | 14.2 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 10.5 ms | 305 us | 12.8 KB | 0.83 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 12.7 ms | 109 us | 329 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 6.2 ms | 46.5 us | 12.8 KB | 0.94 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.6 ms | 66.1 us | 328 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 7.1 ms | 69.6 us | 12.8 KB | 0.90 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.0 ms | 27.0 us | 328 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 131 ms | 1.2 ms | 764.0 KB | 1.15 |  |
| - | SkiaSharp | 114 ms | 575 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 12.8 ms | 165 us | 1 B | 0.89 |  |
| Case=all-states | SkiaSharp | 14.5 ms | 150 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 278 us | 4.3 us | 0 B | 1.54 |  |
| Case=mississippi | SkiaSharp | 180 us | 1.9 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 260 us | 1.3 us | 0 B | 1.89 |  |
| Case=utah | SkiaSharp | 138 us | 2.1 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 386 us | 5.9 us | 1.2 KB | 1.50 |  |
| Case=Decorated | SkiaSharp | 257 us | 1.6 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 10.9 ms | 75.9 us | 2.3 MB | 1.42 |  |
| Case=Outlined | SkiaSharp | 7.7 ms | 80.7 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 344 us | 1.3 us | 0 B | 1.76 |  |
| Case=Plain | SkiaSharp | 196 us | 989 ns | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 368 us | 1.9 us | 0 B | 1.78 |  |
| Case=RepeatedGlyphs | SkiaSharp | 207 us | 3.3 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 4.4 ms | 20.1 us | 241.9 KB | 1.66 |  |
| Case=DrawBeziers | SkiaSharp | 2.6 ms | 43.9 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 754 us | 5.1 us | 25.0 KB | 1.17 |  |
| Case=DrawPolygon | SkiaSharp | 646 us | 16.4 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 8.9 ms | 118 us | 0 B | 1.27 |  |
| Case=EllipseStressTest | SkiaSharp | 7.0 ms | 152 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 1.4 ms | 10.2 us | 6.4 KB | 0.97 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.5 ms | 17.5 us | 864 B | 1.00 |  |
| Case=FillRectangle | SDM new | 482 us | 10.4 us | 0 B | 0.83 |  |
| Case=FillRectangle | SkiaSharp | 579 us | 9.6 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 191 us | 862 ns | 400 B | 0.54 |  |
| Case=FillWithPattern | SkiaSharp | 351 us | 2.0 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 14.7 ms | 192 us | 1.5 MB | 0.74 |  |
| - | SkiaSharp | 20.0 ms | 277 us | 81 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 3.8 ms | 7.1 us | 655.4 KB | 1.35 |  |
| Case=AnimationTick | SkiaSharp | 2.8 ms | 17.0 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 6.3 ms | 83.4 us | 1.4 MB | 4.08 |  |
| Case=DataGrid | SkiaSharp | 1.5 ms | 8.7 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 251 us | 741 ns | 144.5 KB | 2.66 |  |
| Case=DirtyRegion | SkiaSharp | 94.4 us | 822 ns | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 25.7 ms | 103 us | 626.0 KB | 1.89 |  |
| Case=Effects | SkiaSharp | 13.6 ms | 80.8 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 22.7 ms | 582 us | 13.9 MB | 3.66 |  |
| Case=OpacityLayers | SkiaSharp | 6.2 ms | 77.5 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 4.3 ms | 60.6 us | 653.6 KB | 1.55 |  |
| Case=WindowFrame-1080p | SkiaSharp | 2.8 ms | 30.4 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 8.4 ms | 59.4 us | 653.6 KB | 0.82 |  |
| Case=WindowFrame-4K | SkiaSharp | 10.2 ms | 148 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 3.8 ms | 52.4 us | 655.3 KB | 0.81 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 4.7 ms | 52.5 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 5.2 ms | 63.2 us | 658.0 KB | 0.83 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 6.3 ms | 26.2 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 8.2 ms | 205 us | 598.1 KB | 0.74 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 11.0 ms | 107 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 75.7 ms | 1.1 ms | 8.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 73.4 us | 132 ns | 297 B | 0.19 |  |
| Case=Crop | SkiaSharp | 397 us | 1.1 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 6.4 ms | 47.3 us | 144.7 KB | 2.46 |  |
| Case=Resize | SkiaSharp | 2.6 ms | 33.2 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 17.4 ms | 354 us | 33.6 KB | 1.68 |  |
| Case=Rotate | SkiaSharp | 10.4 ms | 163 us | 264 B | 1.00 |  |
| Case=Skew | SDM new | 15.6 ms | 114 us | 33.7 KB | 1.79 |  |
| Case=Skew | SkiaSharp | 8.7 ms | 72.9 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 63.8 ms | 713 us | 372 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 3.5 ms | 40.0 us | 25.0 KB | 1.17 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.0 ms | 24.6 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 29.2 ms | 280 us | 384.9 KB | 1.09 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 26.7 ms | 244 us | 2.4 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 3.7 ms | 23.5 us | 50.1 KB | 1.05 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.5 ms | 97.3 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 29.7 ms | 585 us | 770.4 KB | 1.03 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 29.0 ms | 374 us | 4.7 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 4.4 ms | 82.1 us | 100.1 KB | 1.25 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 3.5 ms | 50.7 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 32.3 ms | 1.2 ms | 1.5 MB | 1.05 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 30.7 ms | 37.8 us | 9.3 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 287 | 547 | 906 | 1.91x | 3.16x | 25.0 KB | 25.0 KB | 0.80x |  |
| DrawScene | SkiaSharp | 336 | 576 | 1130 | 1.72x | 3.37x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 34.3 | 67.3 | 124 | 1.96x | 3.61x | 384.9 KB | 384.9 KB | 0.95x |  |
| LoadResizeSave | SkiaSharp | 37.4 | 69.0 | 130 | 1.85x | 3.48x | 2.4 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 287 | 547 | 906 | 95% | 79% |
| DrawScene | SkiaSharp | 336 | 576 | 1130 | 86% | 84% |
| LoadResizeSave | SDM new | 34.3 | 67.3 | 124 | 98% | 90% |
| LoadResizeSave | SkiaSharp | 37.4 | 69.0 | 130 | 92% | 87% |
