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
library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/4F3CD081-6AC6-467B-B6F9-56290BFFF1C9/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
jit: 219 methods JIT-compiled in this process (11907 IL bytes, 52 ms)
build:    BenchConfig=coreclr Configuration=Release TargetFramework=net11.0-ios RuntimeIdentifier=iossimulator-arm64 UseMonoRuntime=false UseInterpreter= MtouchInterpreter= _RunAotCompiler=false MtouchUseLlvm= PublishAot= PublishReadyToRun=true _IsPublishing= MtouchLink= PublishTrimmed=false TrimMode=copy MtouchDebug= Optimize=true _SdkIsSimulator=true
dotnet:   SDK 11.0.101
libs:     library: SkiaSharp 4.154.0.0 (native 154.0); typeface DejaVu Sans from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/4F3CD081-6AC6-467B-B6F9-56290BFFF1C9/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
libs:     library: System.Drawing.Managed 4.0.0.0; font DejaVu Sans registered from /Users/runner/Library/Developer/CoreSimulator/Devices/44BD7956-AF96-422C-8480-312D087F6FC0/data/Containers/Bundle/Application/4F3CD081-6AC6-467B-B6F9-56290BFFF1C9/DrawingBenchmarks.iOS.app/inputs/fonts/DejaVuSans.ttf
sdm:      package: IceTeaGroup.SystemDrawing-NT 4.2.1-beta.13 (nuget.org), lib/net8.0 branch: main commit: 7a8076c
```

## Overview

| Suite | Case | SDM new | SkiaSharp |
|---|---|---:|---:|
| LoadResizeSave | - | 187 ms (0.52x) | 357 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=100 | 13.8 ms (0.94x) | 14.7 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=75 | 9.8 ms (0.79x) | 12.4 ms |
| JpegEncode | Image=adobergb-icc.jpg, Quality=90 | 11.0 ms (1.05x) | 10.5 ms |
| JpegEncode | Image=cmyk.jpg, Quality=100 | 19.3 ms (0.93x) | 20.8 ms |
| JpegEncode | Image=cmyk.jpg, Quality=75 | 11.3 ms (1.05x) | 10.7 ms |
| JpegEncode | Image=cmyk.jpg, Quality=90 | 12.8 ms (0.90x) | 14.3 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=100 | 96.7 ms (0.87x) | 112 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=75 | 103 ms (1.50x) | 68.6 ms |
| JpegEncode | Image=large-badrst-progressive.jpg, Quality=90 | 112 ms (1.53x) | 72.8 ms |
| JpegEncode | Image=large.jpg, Quality=100 | 202 ms (0.88x) | 228 ms |
| JpegEncode | Image=large.jpg, Quality=75 | 134 ms (1.11x) | 121 ms |
| JpegEncode | Image=large.jpg, Quality=90 | 179 ms (1.16x) | 154 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=100 | 22.1 ms (0.93x) | 23.8 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=75 | 14.4 ms (1.10x) | 13.1 ms |
| JpegEncode | Image=mid-420-exif.jpg, Quality=90 | 24.2 ms (1.53x) | 15.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=100 | 3.5 ms (0.92x) | 3.8 ms |
| JpegEncode | Image=small-444.jpg, Quality=75 | 2.5 ms (1.17x) | 2.1 ms |
| JpegEncode | Image=small-444.jpg, Quality=90 | 2.9 ms (1.07x) | 2.7 ms |
| JpegEncode | Image=ycck.jpg, Quality=100 | 17.8 ms (1.05x) | 17.0 ms |
| JpegEncode | Image=ycck.jpg, Quality=75 | 10.0 ms (1.22x) | 8.2 ms |
| JpegEncode | Image=ycck.jpg, Quality=90 | 12.4 ms (1.27x) | 9.7 ms |
| JpegDecode | - | 194 ms (1.24x) | 157 ms |
| FillPolygon | Case=all-states | 25.5 ms (1.07x) | 23.8 ms |
| FillPolygon | Case=mississippi | 429 us (1.38x) | 310 us |
| FillPolygon | Case=utah | 381 us (1.61x) | 237 us |
| DrawText | Case=Decorated | 2.9 ms (8.35x) | 352 us |
| DrawText | Case=Outlined | 17.1 ms (1.76x) | 9.7 ms |
| DrawText | Case=Plain | 3.0 ms (11.30x) | 264 us |
| DrawText | Case=RepeatedGlyphs | 3.1 ms (12.09x) | 254 us |
| DrawShapes | Case=DrawBeziers | 9.2 ms (2.27x) | 4.0 ms |
| DrawShapes | Case=DrawPolygon | 1.4 ms (1.41x) | 990 us |
| DrawShapes | Case=EllipseStressTest | 11.8 ms (1.18x) | 10.0 ms |
| DrawShapes | Case=FillPathGradientBrush | 2.6 ms (1.29x) | 2.0 ms |
| DrawShapes | Case=FillRectangle | 1.6 ms (2.12x) | 767 us |
| DrawShapes | Case=FillWithPattern | 259 us (0.52x) | 496 us |
| MapRender | - | 26.1 ms (0.92x) | 28.3 ms |
| UiFrame | Case=AnimationTick | 8.5 ms (1.34x) | 6.4 ms |
| UiFrame | Case=DataGrid | 17.1 ms (5.57x) | 3.1 ms |
| UiFrame | Case=DirtyRegion | 801 us (4.37x) | 183 us |
| UiFrame | Case=Effects | 22.3 ms (0.92x) | 24.3 ms |
| UiFrame | Case=OpacityLayers | 12.7 ms (1.10x) | 11.5 ms |
| UiFrame | Case=WindowFrame-1080p | 8.0 ms (1.75x) | 4.6 ms |
| UiFrame | Case=WindowFrame-4K | 15.9 ms (1.13x) | 14.1 ms |
| UiFrame | Case=WindowFrameZoom-1.25 | 8.0 ms (1.16x) | 6.9 ms |
| UiFrame | Case=WindowFrameZoom-1.5 | 12.0 ms (1.09x) | 11.0 ms |
| UiFrame | Case=WindowFrameZoom-2.0 | 14.3 ms (0.71x) | 20.1 ms |
| ComplexVector | - | 301 ms |  |
| Processing | Case=Crop | 103 us (0.17x) | 619 us |
| Processing | Case=Resize | 6.7 ms (1.33x) | 5.1 ms |
| Processing | Case=Rotate | 8.3 ms (0.51x) | 16.4 ms |
| Processing | Case=Skew | 8.5 ms (0.50x) | 17.0 ms |
| GaussianBlur | - |  | 106 ms |
| Throughput | Workers=1, Workload=DrawScene | 7.3 ms (1.51x) | 4.8 ms |
| Throughput | Workers=1, Workload=LoadResizeSave | 37.7 ms (0.99x) | 38.0 ms |
| Throughput | Workers=2, Workload=DrawScene | 7.2 ms (0.84x) | 8.5 ms |
| Throughput | Workers=2, Workload=LoadResizeSave | 50.5 ms (1.17x) | 43.1 ms |
| Throughput | Workers=4, Workload=DrawScene | 14.7 ms (1.02x) | 14.4 ms |
| Throughput | Workers=4, Workload=LoadResizeSave | 89.3 ms (1.20x) | 74.6 ms |

## LoadResizeSave

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 187 ms | 11.5 ms | 21.6 MB | 0.52 |  |
| - | SkiaSharp | 357 ms | 18.6 ms | 6.8 KB | 1.00 |  |
| - | SkiaSharp TargetSize | 266 ms | 17.3 ms | 6.8 KB | 0.75 |  |

## JpegEncode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=100 | SDM new | 13.8 ms | 810 us | 4.9 MB | 0.94 |  |
| Image=adobergb-icc.jpg, Quality=100 | SkiaSharp | 14.7 ms | 357 us | 337 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 9.8 ms | 362 us | 4.9 MB | 0.79 |  |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 12.4 ms | 1.5 ms | 336 B | 1.00 |  |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 11.0 ms | 173 us | 4.9 MB | 1.05 |  |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 10.5 ms | 272 us | 336 B | 1.00 |  |
| Image=cmyk.jpg, Quality=100 | SDM new | 19.3 ms | 1.5 ms | 4.9 MB | 0.93 |  |
| Image=cmyk.jpg, Quality=100 | SkiaSharp | 20.8 ms | 558 us | 337 B | 1.00 |  |
| Image=cmyk.jpg, Quality=75 | SDM new | 11.3 ms | 983 us | 4.9 MB | 1.05 |  |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 10.7 ms | 187 us | 336 B | 1.00 |  |
| Image=cmyk.jpg, Quality=90 | SDM new | 12.8 ms | 846 us | 4.9 MB | 0.90 |  |
| Image=cmyk.jpg, Quality=90 | SkiaSharp | 14.3 ms | 1.2 ms | 337 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SDM new | 96.7 ms | 5.9 ms | 30.6 MB | 0.87 |  |
| Image=large-badrst-progressive.jpg, Quality=100 | SkiaSharp | 112 ms | 1.9 ms | 342 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 103 ms | 7.0 ms | 30.6 MB | 1.50 |  |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 68.6 ms | 1.5 ms | 340 B | 1.00 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SDM new | 112 ms | 11.3 ms | 30.6 MB | 1.53 |  |
| Image=large-badrst-progressive.jpg, Quality=90 | SkiaSharp | 72.8 ms | 1.0 ms | 342 B | 1.00 |  |
| Image=large.jpg, Quality=100 | SDM new | 202 ms | 7.3 ms | 60.2 MB | 0.88 |  |
| Image=large.jpg, Quality=100 | SkiaSharp | 228 ms | 9.1 ms | 348 B | 1.00 |  |
| Image=large.jpg, Quality=75 | SDM new | 134 ms | 7.1 ms | 60.2 MB | 1.11 |  |
| Image=large.jpg, Quality=75 | SkiaSharp | 121 ms | 7.9 ms | 342 B | 1.00 |  |
| Image=large.jpg, Quality=90 | SDM new | 179 ms | 14.3 ms | 60.2 MB | 1.16 |  |
| Image=large.jpg, Quality=90 | SkiaSharp | 154 ms | 8.0 ms | 348 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=100 | SDM new | 22.1 ms | 245 us | 8.1 MB | 0.93 |  |
| Image=mid-420-exif.jpg, Quality=100 | SkiaSharp | 23.8 ms | 368 us | 337 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 14.4 ms | 183 us | 8.1 MB | 1.10 |  |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 13.1 ms | 354 us | 337 B | 1.00 |  |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 24.2 ms | 2.5 ms | 8.1 MB | 1.53 |  |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 15.8 ms | 159 us | 337 B | 1.00 |  |
| Image=small-444.jpg, Quality=100 | SDM new | 3.5 ms | 95.8 us | 912.7 KB | 0.92 |  |
| Image=small-444.jpg, Quality=100 | SkiaSharp | 3.8 ms | 31.4 us | 336 B | 1.00 |  |
| Image=small-444.jpg, Quality=75 | SDM new | 2.5 ms | 211 us | 912.7 KB | 1.17 |  |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 2.1 ms | 51.8 us | 336 B | 1.00 |  |
| Image=small-444.jpg, Quality=90 | SDM new | 2.9 ms | 206 us | 912.7 KB | 1.07 |  |
| Image=small-444.jpg, Quality=90 | SkiaSharp | 2.7 ms | 104 us | 336 B | 1.00 |  |
| Image=ycck.jpg, Quality=100 | SDM new | 17.8 ms | 902 us | 4.9 MB | 1.05 |  |
| Image=ycck.jpg, Quality=100 | SkiaSharp | 17.0 ms | 364 us | 337 B | 1.00 |  |
| Image=ycck.jpg, Quality=75 | SDM new | 10.0 ms | 756 us | 4.9 MB | 1.22 |  |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 8.2 ms | 164 us | 336 B | 1.00 |  |
| Image=ycck.jpg, Quality=90 | SDM new | 12.4 ms | 912 us | 4.9 MB | 1.27 |  |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 9.7 ms | 116 us | 336 B | 1.00 |  |

## JpegDecode

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 194 ms | 7.2 ms | 10.1 MB | 1.24 |  |
| - | SkiaSharp | 157 ms | 1.8 ms | 1.5 KB | 1.00 |  |

## FillPolygon

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=all-states | SDM new | 25.5 ms | 2.1 ms | 2 B | 1.07 |  |
| Case=all-states | SkiaSharp | 23.8 ms | 1.5 ms | 2 B | 1.00 |  |
| Case=mississippi | SDM new | 429 us | 22.4 us | 0 B | 1.38 |  |
| Case=mississippi | SkiaSharp | 310 us | 23.0 us | 0 B | 1.00 |  |
| Case=utah | SDM new | 381 us | 9.3 us | 0 B | 1.61 |  |
| Case=utah | SkiaSharp | 237 us | 14.9 us | 0 B | 1.00 |  |

## DrawText

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Decorated | SDM new | 2.9 ms | 123 us | 1.2 KB | 8.35 |  |
| Case=Decorated | SkiaSharp | 352 us | 11.6 us | 4.1 KB | 1.00 |  |
| Case=Outlined | SDM new | 17.1 ms | 1.5 ms | 2.2 MB | 1.76 |  |
| Case=Outlined | SkiaSharp | 9.7 ms | 266 us | 2.2 KB | 1.00 |  |
| Case=Plain | SDM new | 3.0 ms | 58.0 us | 0 B | 11.30 |  |
| Case=Plain | SkiaSharp | 264 us | 7.1 us | 4.1 KB | 1.00 |  |
| Case=RepeatedGlyphs | SDM new | 3.1 ms | 162 us | 0 B | 12.09 |  |
| Case=RepeatedGlyphs | SkiaSharp | 254 us | 2.7 us | 4.1 KB | 1.00 |  |

## DrawShapes

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=DrawBeziers | SDM new | 9.2 ms | 600 us | 0 B | 2.27 |  |
| Case=DrawBeziers | SkiaSharp | 4.0 ms | 266 us | 16.4 KB | 1.00 |  |
| Case=DrawPolygon | SDM new | 1.4 ms | 95.7 us | 0 B | 1.41 |  |
| Case=DrawPolygon | SkiaSharp | 990 us | 92.7 us | 7.0 KB | 1.00 |  |
| Case=EllipseStressTest | SDM new | 11.8 ms | 158 us | 0 B | 1.18 |  |
| Case=EllipseStressTest | SkiaSharp | 10.0 ms | 754 us | 0 B | 1.00 |  |
| Case=FillPathGradientBrush | SDM new | 2.6 ms | 115 us | 6.4 KB | 1.29 |  |
| Case=FillPathGradientBrush | SkiaSharp | 2.0 ms | 112 us | 872 B | 1.00 |  |
| Case=FillRectangle | SDM new | 1.6 ms | 117 us | 0 B | 2.12 |  |
| Case=FillRectangle | SkiaSharp | 767 us | 45.2 us | 0 B | 1.00 |  |
| Case=FillWithPattern | SDM new | 259 us | 22.4 us | 408 B | 0.52 |  |
| Case=FillWithPattern | SkiaSharp | 496 us | 35.4 us | 192 B | 1.00 |  |

## MapRender

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 26.1 ms | 720 us | 58 B | 0.92 |  |
| - | SkiaSharp | 28.3 ms | 524 us | 90 B | 1.00 |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 8.5 ms | 833 us | 123.6 KB | 1.34 |  |
| Case=AnimationTick | SkiaSharp | 6.4 ms | 363 us | 17.1 KB | 1.00 |  |
| Case=DataGrid | SDM new | 17.1 ms | 1.4 ms | 315.9 KB | 5.57 |  |
| Case=DataGrid | SkiaSharp | 3.1 ms | 229 us | 81.3 KB | 1.00 |  |
| Case=DirtyRegion | SDM new | 801 us | 81.3 us | 21.8 KB | 4.37 |  |
| Case=DirtyRegion | SkiaSharp | 183 us | 19.7 us | 2.8 KB | 1.00 |  |
| Case=Effects | SDM new | 22.3 ms | 1.9 ms | 134.7 KB | 0.92 |  |
| Case=Effects | SkiaSharp | 24.3 ms | 1.9 ms | 17.0 KB | 1.00 |  |
| Case=OpacityLayers | SDM new | 12.7 ms | 941 us | 177.3 KB | 1.10 |  |
| Case=OpacityLayers | SkiaSharp | 11.5 ms | 678 us | 5.6 KB | 1.00 |  |
| Case=WindowFrame-1080p | SDM new | 8.0 ms | 336 us | 122.0 KB | 1.75 |  |
| Case=WindowFrame-1080p | SkiaSharp | 4.6 ms | 250 us | 17.1 KB | 1.00 |  |
| Case=WindowFrame-4K | SDM new | 15.9 ms | 966 us | 122.0 KB | 1.13 |  |
| Case=WindowFrame-4K | SkiaSharp | 14.1 ms | 418 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | SDM new | 8.0 ms | 219 us | 126.3 KB | 1.16 |  |
| Case=WindowFrameZoom-1.25 | SkiaSharp | 6.9 ms | 512 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | SDM new | 12.0 ms | 696 us | 126.4 KB | 1.09 |  |
| Case=WindowFrameZoom-1.5 | SkiaSharp | 11.0 ms | 315 us | 17.1 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | SDM new | 14.3 ms | 597 us | 68.7 KB | 0.71 |  |
| Case=WindowFrameZoom-2.0 | SkiaSharp | 20.1 ms | 1.9 ms | 17.1 KB | 1.00 |  |

## ComplexVector

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SDM new | 301 ms | 26.8 ms | 13.0 MB |  |  |

## Processing

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=Crop | SDM new | 103 us | 3.8 us | 288 B | 0.17 |  |
| Case=Crop | SkiaSharp | 619 us | 54.7 us | 184 B | 1.00 |  |
| Case=Resize | SDM new | 6.7 ms | 324 us | 157.1 KB | 1.33 |  |
| Case=Resize | SkiaSharp | 5.1 ms | 967 us | 192 B | 1.00 |  |
| Case=Rotate | SDM new | 8.3 ms | 690 us | 200.4 KB | 0.51 |  |
| Case=Rotate | SkiaSharp | 16.4 ms | 675 us | 273 B | 1.00 |  |
| Case=Skew | SDM new | 8.5 ms | 595 us | 104.4 KB | 0.50 |  |
| Case=Skew | SkiaSharp | 17.0 ms | 1.4 ms | 273 B | 1.00 |  |

## GaussianBlur

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| - | SkiaSharp | 106 ms | 5.0 ms | 382 B | 1.00 |  |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs SkiaSharp | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DrawScene | SDM new | 7.3 ms | 329 us | 25 B | 1.51 |  |
| Workers=1, Workload=DrawScene | SkiaSharp | 4.8 ms | 173 us | 8.3 KB | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | SDM new | 37.7 ms | 240 us | 370.9 KB | 0.99 |  |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 38.0 ms | 732 us | 2.3 KB | 1.00 |  |
| Workers=2, Workload=DrawScene | SDM new | 7.2 ms | 492 us | 2 B | 0.84 |  |
| Workers=2, Workload=DrawScene | SkiaSharp | 8.5 ms | 779 us | 16.6 KB | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | SDM new | 50.5 ms | 4.0 ms | 742.7 KB | 1.17 |  |
| Workers=2, Workload=LoadResizeSave | SkiaSharp | 43.1 ms | 2.5 ms | 4.5 KB | 1.00 |  |
| Workers=4, Workload=DrawScene | SDM new | 14.7 ms | 1.1 ms | 75 B | 1.02 |  |
| Workers=4, Workload=DrawScene | SkiaSharp | 14.4 ms | 941 us | 33.1 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | SDM new | 89.3 ms | 12.5 ms | 1.4 MB | 1.20 |  |
| Workers=4, Workload=LoadResizeSave | SkiaSharp | 74.6 ms | 4.4 ms | 9.0 KB | 1.00 |  |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 137 | 279 | 273 | 2.03x | 1.98x | 25 B | 18 B | 0.98x |  |
| DrawScene | SkiaSharp | 207 | 235 | 277 | 1.13x | 1.34x | 8.3 KB | 8.3 KB | 1.00x |  |
| LoadResizeSave | SDM new | 26.5 | 39.6 | 44.8 | 1.49x | 1.69x | 370.9 KB | 370.9 KB | 0.84x |  |
| LoadResizeSave | SkiaSharp | 26.3 | 46.4 | 53.6 | 1.76x | 2.04x | 2.3 KB | 2.3 KB | 1.00x |  |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | eff 2w | eff 4w |
|---|---|---:|---:|---:|---:|---:|
| DrawScene | SDM new | 137 | 279 | 273 | 101% | 50% |
| DrawScene | SkiaSharp | 207 | 235 | 277 | 57% | 33% |
| LoadResizeSave | SDM new | 26.5 | 39.6 | 44.8 | 75% | 42% |
| LoadResizeSave | SkiaSharp | 26.3 | 46.4 | 53.6 | 88% | 51% |
