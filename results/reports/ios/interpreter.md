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
runtime:  .NET 10.0.15 (Mono), RID iossimulator-arm64, RuntimeFeature.IsDynamicCodeSupported True, IsDynamicCodeCompiled False
build:    BenchConfig=interpreter Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter=true MtouchInterpreter=all _RunAotCompiler= MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed= TrimMode=partial MtouchDebug= Optimize=true
simd:     Vector128 accelerated True, Vector256 False, Vector<T> True (16 bytes); AdvSimd False, AdvSimd.Arm64 False
gc:       server False, latency Batch
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/A3230B7F-1488-4191-9647-1CF1BA01BCA9/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit:      0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=interpreter Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter=true MtouchInterpreter=all _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
          built in 14 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app  61M, executable 0 MB
          Mono AOT modules linked: 1; 
          aotdata files: 1; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
          AOT compiler invocations: 1, of which with LLVM: 1
          executable sha256: ee58d9c3bdacea7d
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/A3230B7F-1488-4191-9647-1CF1BA01BCA9/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/A3230B7F-1488-4191-9647-1CF1BA01BCA9/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 7.18 s (21.17x) | 339 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 862 ms (69.04x) | 12.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 816 ms (125.47x) | 6.5 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 843 ms (102.81x) | 8.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 898 ms (46.85x) | 19.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 846 ms (103.77x) | 8.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 861 ms (82.96x) | 10.4 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 5.39 s (60.71x) | 88.7 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 5.18 s (113.75x) | 45.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 5.21 s (84.66x) | 61.5 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 10.81 s (66.83x) | 162 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 10.20 s (120.44x) | 84.7 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 10.52 s (90.39x) | 116 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 1.42 s (70.03x) | 20.3 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 1.33 s (130.05x) | 10.2 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 1.36 s (98.62x) | 13.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 178 ms (52.85x) | 3.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 156 ms (99.46x) | 1.6 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 156 ms (74.72x) | 2.1 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 916 ms (63.60x) | 14.4 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 841 ms (126.12x) | 6.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 871 ms (104.87x) | 8.3 ms |
| JpegDecode | - | 21.58 s (187.08x) | 115 ms |
| FillPolygon | Case=all-states | 223 ms (15.89x) | 14.0 ms |
| FillPolygon | Case=mississippi | 8.0 ms (47.59x) | 168 us |
| FillPolygon | Case=utah | 9.1 ms (69.35x) | 131 us |
| DrawText | Case=Decorated | 14.1 ms (41.74x) | 338 us |
| DrawText | Case=Outlined | 257 ms (32.62x) | 7.9 ms |
| DrawText | Case=Plain | 12.5 ms (48.86x) | 255 us |
| DrawText | Case=RepeatedGlyphs | 15.5 ms (61.74x) | 251 us |
| DrawShapes | Case=DrawBeziers | 102 ms (36.56x) | 2.8 ms |
| DrawShapes | Case=DrawPolygon | 18.5 ms (28.17x) | 658 us |
| DrawShapes | Case=EllipseStressTest | 302 ms (42.75x) | 7.1 ms |
| DrawShapes | Case=FillPathGradientBrush | 329 ms (216.31x) | 1.5 ms |
| DrawShapes | Case=FillRectangle | 18.0 ms (25.10x) | 717 us |
| DrawShapes | Case=FillWithPattern | 5.7 ms (16.61x) | 345 us |
| MapRender | - | 294 ms (14.79x) | 19.9 ms |
| UiFrame | Case=AnimationTick | 181 ms (53.39x) | 3.4 ms |
| UiFrame | Case=DataGrid | 143 ms (43.67x) | 3.3 ms |
| UiFrame | Case=DirtyRegion | 8.7 ms (47.48x) | 183 us |
| UiFrame | Case=Effects | 974 ms (65.61x) | 14.8 ms |
| UiFrame | Case=OpacityLayers | 1.74 s (262.66x) | 6.6 ms |
| UiFrame | Case=WindowFrame-1080p | 176 ms (47.79x) | 3.7 ms |
| UiFrame | Case=WindowFrame-4K | 444 ms (42.07x) | 10.6 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 250 ms (48.24x) | 5.2 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 310 ms (44.05x) | 7.0 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 441 ms (36.98x) | 11.9 ms |
| ComplexVector | - | 2.33 s |  |
| Processing | Case=Crop | 604 us (1.56x) | 387 us |
| Processing | Case=Resize | 1.86 s (713.22x) | 2.6 ms |
| Processing | Case=Rotate | 1.14 s (111.53x) | 10.2 ms |
| Processing | Case=Skew | 1.10 s (128.17x) | 8.6 ms |
| GaussianBlur | - |  | 67.9 ms |
| Throughput | Workers=1, Workload=DrawScene | 124 ms (37.81x) | 3.3 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 1.02 s (37.62x) | 27.1 ms |
| Throughput | Workers=2, Workload=DrawScene | 129 ms (36.42x) | 3.5 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 1.07 s (34.50x) | 31.0 ms |
| Throughput | Workers=4, Workload=DrawScene | 125 ms (31.51x) | 4.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 1.11 s (34.65x) | 32.2 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 7.18 s | 57.0 ms | 56.7 MB | 21.17 |  |
| - | SkiaSharp | 339 ms | 5.7 ms | 15.1 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 266 ms | 5.8 ms | 13.1 KB | 0.79 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 862 ms | 3.2 ms | 1.0 MB | 69.04 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 12.5 ms | 51.3 us | 434 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 816 ms | 4.4 ms | 1.0 MB | 125.47 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.5 ms | 29.5 us | 425 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 843 ms | 3.4 ms | 1.0 MB | 102.81 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 8.2 ms | 64.2 us | 430 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 898 ms | 4.7 ms | 1.0 MB | 46.85 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 19.2 ms | 110 us | 457 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 846 ms | 5.2 ms | 1.0 MB | 103.77 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 8.2 ms | 82.8 us | 427 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 861 ms | 4.4 ms | 1.0 MB | 82.96 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 10.4 ms | 36.0 us | 433 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 5.39 s | 25.6 ms | 6.2 MB | 60.71 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 88.7 ms | 1.4 ms | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 5.18 s | 49.9 ms | 6.2 MB | 113.75 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 45.6 ms | 233 us | 472 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 5.21 s | 37.3 ms | 6.2 MB | 84.66 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 61.5 ms | 448 us | 501 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 10.81 s | 21.1 ms | 12.2 MB | 66.83 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 162 ms | 721 us | 1.2 KB | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 10.20 s | 71.6 ms | 12.2 MB | 120.44 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 84.7 ms | 747 us | 1008 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 10.52 s | 69.7 ms | 12.2 MB | 90.39 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 116 ms | 2.7 ms | 1.0 KB | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 1.42 s | 19.1 ms | 1.7 MB | 70.03 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 20.3 ms | 470 us | 444 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 1.33 s | 8.3 ms | 1.7 MB | 130.05 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.2 ms | 101 us | 438 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 1.36 s | 4.0 ms | 1.7 MB | 98.62 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 13.7 ms | 279 us | 434 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 178 ms | 1.2 ms | 222.7 KB | 52.85 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.4 ms | 21.7 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 156 ms | 1.8 ms | 222.7 KB | 99.46 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.6 ms | 16.1 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 156 ms | 3.9 ms | 222.7 KB | 74.72 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.1 ms | 27.7 us | 420 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 916 ms | 28.1 ms | 1.0 MB | 63.60 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 14.4 ms | 353 us | 435 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 841 ms | 13.8 ms | 1.0 MB | 126.12 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.7 ms | 68.8 us | 430 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 871 ms | 16.0 ms | 1.0 MB | 104.87 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.3 ms | 110 us | 427 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 21.58 s | 119 ms | 65.6 MB | 187.08 |  |
| - | SkiaSharp | 115 ms | 2.7 ms | 2.0 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 223 ms | 208 us | 14 B | 15.89 |  |
| Case=all-states | SkiaSharp | 14.0 ms | 54.8 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 8.0 ms | 196 us | 0 B | 47.59 |  |
| Case=mississippi | SkiaSharp | 168 us | 763 ns | 0 B | 1.00 |  |
| Case=utah | SDM new | 9.1 ms | 163 us | 0 B | 69.35 |  |
| Case=utah | SkiaSharp | 131 us | 751 ns | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 14.1 ms | 72.8 us | 1.2 KB | 41.74 |  |
| Case=Decorated | SkiaSharp | 338 us | 2.4 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 257 ms | 4.7 ms | 4.4 MB | 32.62 |  |
| Case=Outlined | SkiaSharp | 7.9 ms | 172 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 12.5 ms | 40.2 us | 1 B | 48.86 |  |
| Case=Plain | SkiaSharp | 255 us | 2.7 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 15.5 ms | 345 us | 1 B | 61.74 |  |
| Case=RepeatedGlyphs | SkiaSharp | 251 us | 1.6 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 102 ms | 792 us | 246.6 KB | 36.56 |  |
| Case=DrawBeziers | SkiaSharp | 2.8 ms | 17.1 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 18.5 ms | 130 us | 26.4 KB | 28.17 |  |
| Case=DrawPolygon | SkiaSharp | 658 us | 7.6 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 302 ms | 1.9 ms | 14 B | 42.75 |  |
| Case=EllipseStressTest | SkiaSharp | 7.1 ms | 86.5 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 329 ms | 3.6 ms | 6.6 KB | 216.31 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.5 ms | 16.6 us | 890 B | 1.00 |  |
| Case=FillRectangle | SDM new | 18.0 ms | 208 us | 1 B | 25.10 |  |
| Case=FillRectangle | SkiaSharp | 717 us | 9.0 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 5.7 ms | 144 us | 416 B | 16.61 |  |
| Case=FillWithPattern | SkiaSharp | 345 us | 1.7 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 294 ms | 2.7 ms | 44.9 MB | 14.79 |  |
| - | SkiaSharp | 19.9 ms | 106 us | 81 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 181 ms | 3.6 ms | 3.3 MB | 53.39 |  |
| Case=AnimationTick | SkiaSharp | 3.4 ms | 86.3 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 143 ms | 490 us | 2.0 MB | 43.67 |  |
| Case=DataGrid | SkiaSharp | 3.3 ms | 25.1 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 8.7 ms | 59.4 us | 158.5 KB | 47.48 |  |
| Case=DirtyRegion | SkiaSharp | 183 us | 2.6 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 974 ms | 19.8 ms | 10.5 MB | 65.61 |  |
| Case=Effects | SkiaSharp | 14.8 ms | 218 us | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 1.74 s | 27.4 ms | 14.0 MB | 262.66 |  |
| Case=OpacityLayers | SkiaSharp | 6.6 ms | 85.5 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 176 ms | 1.8 ms | 4.7 MB | 47.79 |  |
| Case=WindowFrame-1080p | SkiaSharp | 3.7 ms | 148 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 444 ms | 2.3 ms | 2.0 MB | 42.07 |  |
| Case=WindowFrame-4K | SkiaSharp | 10.6 ms | 165 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 250 ms | 2.5 ms | 692.8 KB | 48.24 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 5.2 ms | 52.1 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 310 ms | 4.2 ms | 695.4 KB | 44.05 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 7.0 ms | 84.6 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 441 ms | 9.6 ms | 631.5 KB | 36.98 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 11.9 ms | 108 us | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 2.33 s | 37.4 ms | 15.7 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 604 us | 9.6 us | 296 B | 1.56 |  |
| Case=Crop | SkiaSharp | 387 us | 3.2 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 1.86 s | 26.0 ms | 327.0 KB | 713.22 |  |
| Case=Resize | SkiaSharp | 2.6 ms | 20.8 us | 216 B | 1.00 |  |
| Case=Rotate | SDM new | 1.14 s | 14.2 ms | 34.0 KB | 111.53 |  |
| Case=Rotate | SkiaSharp | 10.2 ms | 84.9 us | 264 B | 1.00 |  |
| Case=Skew | SDM new | 1.10 s | 23.7 ms | 3.6 MB | 128.17 |  |
| Case=Skew | SkiaSharp | 8.6 ms | 70.7 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 67.9 ms | 323 us | 900 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 124 ms | 727 us | 26.8 KB | 37.81 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 3.3 ms | 18.9 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 1.02 s | 6.0 ms | 1.2 MB | 37.62 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 27.1 ms | 146 us | 3.0 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 129 ms | 1.0 ms | 53.1 KB | 36.42 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 3.5 ms | 47.7 us | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 1.07 s | 15.7 ms | 2.5 MB | 34.50 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 31.0 ms | 109 us | 5.2 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 125 ms | 302 us | 106.0 KB | 31.51 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 4.0 ms | 10.9 us | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 1.11 s | 10.0 ms | 4.7 MB | 34.65 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 32.2 ms | 595 us | 10.1 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 8.1 | 15.5 | 32.0 | 1.92x | 3.96x | 26.8 KB | 26.5 KB | 0.03x |  |
| DrawScene | SkiaSharp | 306 | 566 | 1009 | 1.85x | 3.30x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 1.0 | 1.9 | 3.6 | 1.90x | 3.66x | 1.2 MB | 1.2 MB | 0.03x |  |
| LoadResizeSave | SkiaSharp | 36.9 | 64.4 | 124 | 1.75x | 3.37x | 3.0 KB | 2.5 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 8.1 | 15.5 | 32.0 | 96% | 99% |
| DrawScene | SkiaSharp | 306 | 566 | 1009 | 93% | 83% |
| LoadResizeSave | SDM new | 1.0 | 1.9 | 3.6 | 95% | 91% |
| LoadResizeSave | SkiaSharp | 36.9 | 64.4 | 124 | 87% | 84% |
