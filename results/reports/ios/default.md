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
library:  System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/1A01119B-4A1F-4E3A-A9EF-9DF359E3682D/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit:      0 methods JIT-compiled in this process (0 IL bytes, 0 ms)
build:    BenchConfig=default Configuration=Release TargetFramework=net10.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=true UseInterpreter= MtouchInterpreter= _RunAotCompiler=true MtouchUseLlvm=true PublishAot= _IsPublishing= MtouchLink= PublishTrimmed=true TrimMode=partial MtouchDebug= Optimize=true _SdkIsSimulator=true
          built in 145 s from App/bin/Release/net10.0-ios/iossimulator-arm64/DrawingBenchmarks.iOS.app; app 138M, executable 75 MB
          Mono AOT modules linked: 59; mono_aot_module_BenchCases_Sdm_info mono_aot_module_BenchCases_Skia_info mono_aot_module_SkiaSharp_info mono_aot_module_System_Drawing_Managed_info 
          aotdata files: 59; dylibs: libSystem.Native.dylib libSystem.IO.Compression.Native.dylib libmono-component-debugger.dylib libmono-component-hot_reload.dylib libSystem.Globalization.Native.dylib libmonosgen-2.0.dylib libmono-component-marshal-ilgen.dylib libSystem.Security.Cryptography.Native.Apple.dylib libmono-component-diagnostics_tracing.dylib libSystem.Net.Security.Native.dylib libxamarin-dotnet.dylib 
          AOT compiler invocations: 59, of which with LLVM: 59
          executable sha256: f25917f882f57573
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/1A01119B-4A1F-4E3A-A9EF-9DF359E3682D/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/916959FB-78BF-4CCA-B9BA-C98FC62590C9/data/Containers/Bundle/Application/1A01119B-4A1F-4E3A-A9EF-9DF359E3682D/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      branch: 4.2 commit: 39d5e45
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 412 ms (0.98x) | 419 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 12.6 ms (0.96x) | 13.1 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 11.7 ms (1.58x) | 7.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 11.6 ms (1.29x) | 9.0 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 15.2 ms (0.72x) | 21.2 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 11.1 ms (1.22x) | 9.1 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.3 ms (1.11x) | 11.1 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 87.1 ms (0.96x) | 90.8 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 71.0 ms (1.37x) | 51.9 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 74.4 ms (1.08x) | 69.0 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 177 ms (1.06x) | 167 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 143 ms (1.59x) | 90.0 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 152 ms (1.17x) | 129 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 21.7 ms (1.03x) | 21.1 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 18.6 ms (1.56x) | 12.0 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 18.4 ms (1.20x) | 15.4 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 2.9 ms (0.79x) | 3.7 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.0 ms (1.15x) | 1.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.3 ms (0.99x) | 2.3 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 12.9 ms (0.82x) | 15.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 10.7 ms (1.40x) | 7.6 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 11.3 ms (1.20x) | 9.5 ms |
| JpegDecode | - | 358 ms (2.71x) | 132 ms |
| FillPolygon | Case=all-states | 29.2 ms (1.74x) | 16.8 ms |
| FillPolygon | Case=mississippi | 366 us (1.74x) | 210 us |
| FillPolygon | Case=utah | 341 us (2.26x) | 151 us |
| DrawText | Case=Decorated | 746 us (2.52x) | 297 us |
| DrawText | Case=Outlined | 28.1 ms (2.94x) | 9.6 ms |
| DrawText | Case=Plain | 644 us (2.82x) | 229 us |
| DrawText | Case=RepeatedGlyphs | 701 us (3.00x) | 234 us |
| DrawShapes | Case=DrawBeziers | 7.2 ms (2.54x) | 2.8 ms |
| DrawShapes | Case=DrawPolygon | 1.1 ms (1.47x) | 742 us |
| DrawShapes | Case=EllipseStressTest | 21.2 ms (2.82x) | 7.5 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.3 ms (1.36x) | 1.7 ms |
| DrawShapes | Case=FillRectangle | 652 us (0.85x) | 763 us |
| DrawShapes | Case=FillWithPattern | 293 us (0.73x) | 400 us |
| MapRender | - | 37.5 ms (1.51x) | 24.8 ms |
| UiFrame | Case=AnimationTick | 13.5 ms (2.86x) | 4.7 ms |
| UiFrame | Case=DataGrid | 15.3 ms (4.66x) | 3.3 ms |
| UiFrame | Case=DirtyRegion | 781 us (3.53x) | 221 us |
| UiFrame | Case=Effects | 54.7 ms (2.47x) | 22.1 ms |
| UiFrame | Case=OpacityLayers | 103 ms (7.43x) | 13.8 ms |
| UiFrame | Case=WindowFrame-1080p | 10.5 ms (2.07x) | 5.1 ms |
| UiFrame | Case=WindowFrame-4K | 29.2 ms (1.90x) | 15.3 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 13.9 ms (1.64x) | 8.5 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 19.9 ms (1.87x) | 10.6 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 23.2 ms (1.09x) | 21.3 ms |
| ComplexVector | - | 240 ms |  |
| Processing | Case=Crop | 104 us (0.23x) | 450 us |
| Processing | Case=Resize | 22.8 ms (7.33x) | 3.1 ms |
| Processing | Case=Rotate | 34.2 ms (2.68x) | 12.8 ms |
| Processing | Case=Skew | 32.8 ms (3.38x) | 9.7 ms |
| GaussianBlur | - |  | 98.6 ms |
| Throughput | Workers=1, Workload=DrawScene | 9.9 ms (0.88x) | 11.2 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 49.5 ms (1.02x) | 48.4 ms |
| Throughput | Workers=2, Workload=DrawScene | 27.8 ms (1.85x) | 15.0 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 73.4 ms (0.49x) | 149 ms |
| Throughput | Workers=4, Workload=DrawScene | 42.1 ms (1.83x) | 23.0 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 86.7 ms (0.96x) | 90.0 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 412 ms | 7.7 ms | 72.3 MB | 0.98 |  |
| - | SkiaSharp | 419 ms | 7.9 ms | 12.5 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 315 ms | 4.8 ms | 12.5 KB | 0.75 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 12.6 ms | 105 us | 101.1 KB | 0.96 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 13.1 ms | 311 us | 434 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 11.7 ms | 407 us | 94.4 KB | 1.58 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 7.4 ms | 22.1 us | 426 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 11.6 ms | 141 us | 94.4 KB | 1.29 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 9.0 ms | 137 us | 431 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 15.2 ms | 249 us | 109.0 KB | 0.72 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 21.2 ms | 245 us | 457 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 11.1 ms | 190 us | 88.6 KB | 1.22 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 9.1 ms | 95.1 us | 429 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 12.3 ms | 250 us | 94.3 KB | 1.11 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 11.1 ms | 187 us | 434 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 87.1 ms | 2.5 ms | 3.1 MB | 0.96 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 90.8 ms | 924 us | 583 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 71.0 ms | 1.4 ms | 2.1 MB | 1.37 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 51.9 ms | 208 us | 491 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 74.4 ms | 1.4 ms | 3.1 MB | 1.08 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 69.0 ms | 447 us | 501 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 177 ms | 4.6 ms | 12.2 MB | 1.06 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 167 ms | 5.0 ms | 750 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 143 ms | 2.3 ms | 6.1 MB | 1.59 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 90.0 ms | 1.1 ms | 528 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 152 ms | 3.1 ms | 12.2 MB | 1.17 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 129 ms | 1.2 ms | 583 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 21.7 ms | 195 us | 291.0 KB | 1.03 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 21.1 ms | 380 us | 448 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 18.6 ms | 47.7 us | 237.1 KB | 1.56 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 12.0 ms | 225 us | 441 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 18.4 ms | 316 us | 237.1 KB | 1.20 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 15.4 ms | 98.6 us | 438 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 2.9 ms | 37.2 us | 17.4 KB | 0.79 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.7 ms | 53.0 us | 421 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.0 ms | 27.2 us | 16.3 KB | 1.15 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.8 ms | 44.1 us | 418 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.3 ms | 19.0 us | 16.6 KB | 0.99 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.3 ms | 66.2 us | 421 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 12.9 ms | 266 us | 94.3 KB | 0.82 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 15.7 ms | 174 us | 439 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 10.7 ms | 178 us | 88.6 KB | 1.40 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 7.6 ms | 87.6 us | 432 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 11.3 ms | 285 us | 94.3 KB | 1.20 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 9.5 ms | 107 us | 429 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 358 ms | 3.6 ms | 32.2 MB | 2.71 |  |
| - | SkiaSharp | 132 ms | 784 us | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 29.2 ms | 344 us | 4.2 MB | 1.74 |  |
| Case=all-states | SkiaSharp | 16.8 ms | 259 us | 1 B | 1.00 |  |
| Case=mississippi | SDM new | 366 us | 9.5 us | 8.3 KB | 1.74 |  |
| Case=mississippi | SkiaSharp | 210 us | 2.8 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 341 us | 7.4 us | 240 B | 2.26 |  |
| Case=utah | SkiaSharp | 151 us | 1.7 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 746 us | 8.9 us | 7.3 KB | 2.52 |  |
| Case=Decorated | SkiaSharp | 297 us | 5.9 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 28.1 ms | 425 us | 9.9 MB | 2.94 |  |
| Case=Outlined | SkiaSharp | 9.6 ms | 171 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 644 us | 18.2 us | 0 B | 2.82 |  |
| Case=Plain | SkiaSharp | 229 us | 3.6 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 701 us | 12.2 us | 0 B | 3.00 |  |
| Case=RepeatedGlyphs | SkiaSharp | 234 us | 5.7 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 7.2 ms | 133 us | 521.3 KB | 2.54 |  |
| Case=DrawBeziers | SkiaSharp | 2.8 ms | 81.0 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.1 ms | 12.1 us | 48.2 KB | 1.47 |  |
| Case=DrawPolygon | SkiaSharp | 742 us | 13.0 us | 7.2 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 21.2 ms | 208 us | 1.6 MB | 2.82 |  |
| Case=EllipseStressTest | SkiaSharp | 7.5 ms | 341 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.3 ms | 33.7 us | 6.8 KB | 1.36 |  |
| Case=FillPathGradientBrush | SkiaSharp | 1.7 ms | 41.1 us | 888 B | 1.00 |  |
| Case=FillRectangle | SDM new | 652 us | 38.0 us | 0 B | 0.85 |  |
| Case=FillRectangle | SkiaSharp | 763 us | 26.3 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 293 us | 3.1 us | 9.1 KB | 0.73 |  |
| Case=FillWithPattern | SkiaSharp | 400 us | 6.0 us | 184 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 37.5 ms | 578 us | 45.2 MB | 1.51 |  |
| - | SkiaSharp | 24.8 ms | 507 us | 82 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 13.5 ms | 1.3 ms | 1.7 MB | 2.86 |  |
| Case=AnimationTick | SkiaSharp | 4.7 ms | 205 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 15.3 ms | 1.3 ms | 1.8 MB | 4.66 |  |
| Case=DataGrid | SkiaSharp | 3.3 ms | 320 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 781 us | 92.5 us | 170.5 KB | 3.53 |  |
| Case=DirtyRegion | SkiaSharp | 221 us | 21.4 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 54.7 ms | 6.7 ms | 10.1 MB | 2.47 |  |
| Case=Effects | SkiaSharp | 22.1 ms | 1.6 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 103 ms | 2.5 ms | 14.1 MB | 7.43 |  |
| Case=OpacityLayers | SkiaSharp | 13.8 ms | 1.3 ms | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 10.5 ms | 690 us | 2.6 MB | 2.07 |  |
| Case=WindowFrame-1080p | SkiaSharp | 5.1 ms | 561 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 29.2 ms | 2.2 ms | 985.4 KB | 1.90 |  |
| Case=WindowFrame-4K | SkiaSharp | 15.3 ms | 615 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 13.9 ms | 1.8 ms | 948.2 KB | 1.64 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 8.5 ms | 928 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 19.9 ms | 2.4 ms | 966.1 KB | 1.87 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 10.6 ms | 1.4 ms | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 23.2 ms | 1.5 ms | 986.4 KB | 1.09 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 21.3 ms | 1.8 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 240 ms | 6.7 ms | 58.9 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 104 us | 1.7 us | 296 B | 0.23 |  |
| Case=Crop | SkiaSharp | 450 us | 6.8 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 22.8 ms | 338 us | 208.2 KB | 7.33 |  |
| Case=Resize | SkiaSharp | 3.1 ms | 51.5 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 34.2 ms | 208 us | 34.2 KB | 2.68 |  |
| Case=Rotate | SkiaSharp | 12.8 ms | 198 us | 265 B | 1.00 |  |
| Case=Skew | SDM new | 32.8 ms | 770 us | 34.2 KB | 3.38 |  |
| Case=Skew | SkiaSharp | 9.7 ms | 234 us | 264 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 98.6 ms | 8.3 ms | 372 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 9.9 ms | 857 us | 382.0 KB | 0.88 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 11.2 ms | 252 us | 8.5 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 49.5 ms | 2.3 ms | 934.2 KB | 1.02 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 48.4 ms | 4.5 ms | 2.6 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 27.8 ms | 713 us | 764.0 KB | 1.85 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 15.0 ms | 2.3 ms | 17.0 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 73.4 ms | 3.5 ms | 1.9 MB | 0.49 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 149 ms | 35.9 ms | 5.2 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 42.1 ms | 6.4 ms | 1.5 MB | 1.83 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 23.0 ms | 5.0 ms | 33.9 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 86.7 ms | 6.3 ms | 3.3 MB | 0.96 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 90.0 ms | 21.4 ms | 10.3 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 101 | 71.9 | 95.1 | 0.71x | 0.94x | 382.0 KB | 382.0 KB | 0.55x |  |
| DrawScene | SkiaSharp | 89.2 | 133 | 174 | 1.49x | 1.95x | 8.5 KB | 8.5 KB | 1.00x |  |
| LoadResizeSave | SDM new | 20.2 | 27.2 | 46.1 | 1.35x | 2.29x | 934.2 KB | 833.1 KB | 1.04x |  |
| LoadResizeSave | SkiaSharp | 20.7 | 13.4 | 44.5 | 0.65x | 2.15x | 2.6 KB | 2.6 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 101 | 71.9 | 95.1 | 36% | 24% |
| DrawScene | SkiaSharp | 89.2 | 133 | 174 | 75% | 49% |
| LoadResizeSave | SDM new | 20.2 | 27.2 | 46.1 | 67% | 57% |
| LoadResizeSave | SkiaSharp | 20.7 | 13.4 | 44.5 | 32% | 54% |
