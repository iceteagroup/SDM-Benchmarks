# System.Drawing.Managed benchmarks

Mean time per operation; in brackets the ratio to the baseline, GDI+ (below 1 = faster than the baseline). Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D and WIC are not counted). n/a: the library has no faithful equivalent of the case (see the note in the detail table). See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.

```
commit:   3e7806dd3e5c9875dc02f965685a48ac7d50b7f1
run:      GitHub Actions run 44168519320 (made before the repository moved to iceteagroup)
machine:  AMD EPYC 7763 64-Core Processor                , 2 logical cores, Microsoft Windows Server 2025 Datacenter 10.0.26100
display:  Microsoft Hyper-V Video (driver 10.0.26100.1150)
direct2d: WARP (BENCH_D2D_DEVICE=warp): Microsoft Basic Render Driver, vendor 0x1414 device 0x008c, driver 10.0.26100.33648, feature level Level_11_1
wpf:      WPF 8.0.0.0 (PresentationCore.dll), RenderCapability tier 2 (hardware acceleration), ProcessRenderMode Default; RenderTargetBitmap always renders in software
gdiplus:  10.0.26100.33648 (WinBuild.160101.0800)
d2d1:     10.0.26100.1 (WinBuild.160101.0800)
wpfgfx:   10,0,1126,37416 @Commit: e2f47b0110ed922f21a1522da67279133ce28f32
dotnet:   10.0.403
```

## Overview

| Suite | Case | SDM new | GDI+ | Direct2D | Direct2D Readback | Direct2D (per device) | Direct2D Readback (per device) | Direct2D (shared device) | Direct2D Readback (shared device) | WPF (software) | WIC |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| UiFrame | Case=AnimationTick | 6.3 ms (0.43x) | 14.6 ms | 9.2 ms (0.63x) | 9.9 ms (0.68x) |  |  |  |  | 33.2 ms (2.27x) |  |
| UiFrame | Case=DataGrid | 8.8 ms (0.63x) | 13.9 ms | 14.9 ms (1.07x) | 17.0 ms (1.22x) |  |  |  |  | 57.0 ms (4.09x) |  |
| UiFrame | Case=DirtyRegion | 428 us (0.73x) | 589 us | 1.1 ms (1.90x) | 3.2 ms (5.51x) |  |  |  |  | 2.2 ms (3.76x) |  |
| UiFrame | Case=Effects | 42.5 ms (0.92x) | 46.3 ms | 19.7 ms (0.43x) | 19.5 ms (0.42x) |  |  |  |  | 122 ms (2.64x) |  |
| UiFrame | Case=OpacityLayers | 24.0 ms (0.36x) | 66.8 ms | 25.0 ms (0.37x) | 25.1 ms (0.38x) |  |  |  |  | 77.0 ms (1.15x) |  |
| UiFrame | Case=WindowFrame-1080p | 5.7 ms (0.42x) | 13.5 ms | 8.1 ms (0.60x) | 9.2 ms (0.68x) |  |  |  |  | 25.4 ms (1.88x) |  |
| UiFrame | Case=WindowFrame-4K | 12.6 ms (0.31x) | 41.1 ms | 12.0 ms (0.29x) | 20.3 ms (0.49x) |  |  |  |  | 65.6 ms (1.60x) |  |
| UiFrame | Case=WindowFrameZoom-1.25 | 5.8 ms (0.27x) | 21.6 ms | 10.8 ms (0.50x) | 14.7 ms (0.68x) |  |  |  |  | 37.2 ms (1.72x) |  |
| UiFrame | Case=WindowFrameZoom-1.5 | 7.7 ms (0.27x) | 28.7 ms | 13.9 ms (0.48x) | 17.7 ms (0.62x) |  |  |  |  | 50.0 ms (1.74x) |  |
| UiFrame | Case=WindowFrameZoom-2.0 | 12.6 ms (0.25x) | 50.6 ms | 15.2 ms (0.30x) | 23.2 ms (0.46x) |  |  |  |  | 90.5 ms (1.79x) |  |
| Throughput | Workers=1, Workload=DataGrid | 10.8 ms (0.72x) | 14.9 ms |  |  | 16.1 ms (1.08x) | 21.0 ms (1.41x) | 15.7 ms (1.05x) | 20.6 ms (1.38x) | 67.1 ms (4.49x) |  |
| Throughput | Workers=1, Workload=DrawScene | 6.5 ms (0.59x) | 11.0 ms |  |  | 6.6 ms (0.60x) | 7.2 ms (0.66x) | 6.8 ms (0.62x) | 7.2 ms (0.65x) |  |  |
| Throughput | Workers=1, Workload=Effects | 42.1 ms (0.92x) | 45.9 ms |  |  | 18.9 ms (0.41x) | 21.0 ms (0.46x) | 18.5 ms (0.40x) | 21.1 ms (0.46x) | 136 ms (2.96x) |  |
| Throughput | Workers=1, Workload=LoadResizeSave | 43.2 ms (0.35x) | 123 ms |  |  |  |  |  |  |  | 87.6 ms (0.71x) |
| Throughput | Workers=1, Workload=OpacityLayers | 25.3 ms (0.39x) | 64.8 ms |  |  | 24.5 ms (0.38x) | 21.7 ms (0.34x) | 22.8 ms (0.35x) | 30.4 ms (0.47x) | 74.0 ms (1.14x) |  |
| Throughput | Workers=1, Workload=WindowFrame | 5.6 ms (0.40x) | 14.1 ms |  |  | 6.6 ms (0.47x) | 9.2 ms (0.65x) | 6.4 ms (0.45x) | 15.4 ms (1.10x) | 25.4 ms (1.80x) |  |
| Throughput | Workers=1, Workload=WindowFrame4K | 13.0 ms (0.32x) | 41.3 ms |  |  | 11.9 ms (0.29x) | 18.9 ms (0.46x) | 11.8 ms (0.29x) | 30.1 ms (0.73x) | 66.8 ms (1.62x) |  |
| Throughput | Workers=1, Workload=WindowFrameZoom2 | 11.9 ms (0.24x) | 50.1 ms |  |  | 14.5 ms (0.29x) | 22.3 ms (0.45x) | 14.5 ms (0.29x) | 30.2 ms (0.60x) | 94.2 ms (1.88x) |  |
| Throughput | Workers=16, Workload=DataGrid | 150 ms (0.31x) | 476 ms |  |  | 170 ms (0.36x) | 185 ms (0.39x) | 156 ms (0.33x) | 189 ms (0.40x) | 742 ms (1.56x) |  |
| Throughput | Workers=16, Workload=Effects | 574 ms (0.75x) | 763 ms |  |  | 298 ms (0.39x) | 307 ms (0.40x) | 273 ms (0.36x) | 305 ms (0.40x) | 1.67 s (2.19x) |  |
| Throughput | Workers=16, Workload=OpacityLayers | 351 ms (0.31x) | 1.12 s |  |  | 338 ms (0.30x) | 366 ms (0.33x) | 319 ms (0.28x) | 356 ms (0.32x) | 967 ms (0.86x) |  |
| Throughput | Workers=16, Workload=WindowFrame | 78.6 ms (0.24x) | 332 ms |  |  | 107 ms (0.32x) | 139 ms (0.42x) | 104 ms (0.31x) | 135 ms (0.41x) | 374 ms (1.12x) |  |
| Throughput | Workers=16, Workload=WindowFrame4K | 152 ms (0.19x) | 781 ms |  |  | 197 ms (0.25x) | 282 ms (0.36x) | 183 ms (0.23x) | 262 ms (0.34x) | 1.06 s (1.35x) |  |
| Throughput | Workers=16, Workload=WindowFrameZoom2 | 156 ms (0.17x) | 894 ms |  |  | 243 ms (0.27x) | 341 ms (0.38x) | 229 ms (0.26x) | 310 ms (0.35x) | 1.37 s (1.53x) |  |
| Throughput | Workers=2, Workload=DataGrid | 17.2 ms (0.31x) | 55.8 ms |  |  | 22.0 ms (0.39x) | 22.3 ms (0.40x) | 19.8 ms (0.36x) | 26.3 ms (0.47x) | 96.2 ms (1.73x) |  |
| Throughput | Workers=2, Workload=DrawScene | 10.0 ms (0.28x) | 35.5 ms |  |  | 16.2 ms (0.46x) | 15.6 ms (0.44x) | 12.2 ms (0.34x) | 15.6 ms (0.44x) |  |  |
| Throughput | Workers=2, Workload=Effects | 73.2 ms (0.75x) | 98.0 ms |  |  | 41.0 ms (0.42x) | 36.9 ms (0.38x) | 34.6 ms (0.35x) | 40.5 ms (0.41x) | 215 ms (2.19x) |  |
| Throughput | Workers=2, Workload=LoadResizeSave | 54.5 ms (0.24x) | 229 ms |  |  |  |  |  |  |  | 98.1 ms (0.43x) |
| Throughput | Workers=2, Workload=OpacityLayers | 46.0 ms (0.34x) | 133 ms |  |  | 46.9 ms (0.35x) | 42.9 ms (0.32x) | 40.8 ms (0.31x) | 49.8 ms (0.37x) | 121 ms (0.90x) |  |
| Throughput | Workers=2, Workload=WindowFrame | 9.8 ms (0.25x) | 39.5 ms |  |  | 13.1 ms (0.33x) | 17.1 ms (0.43x) | 12.8 ms (0.32x) | 25.5 ms (0.65x) | 44.7 ms (1.13x) |  |
| Throughput | Workers=2, Workload=WindowFrame4K | 20.3 ms (0.21x) | 97.5 ms |  |  | 31.1 ms (0.32x) | 33.8 ms (0.35x) | 23.5 ms (0.24x) | 40.5 ms (0.42x) | 128 ms (1.31x) |  |
| Throughput | Workers=2, Workload=WindowFrameZoom2 | 20.7 ms (0.19x) | 108 ms |  |  | 28.5 ms (0.26x) | 43.1 ms (0.40x) | 28.2 ms (0.26x) | 49.2 ms (0.45x) | 165 ms (1.53x) |  |
| Throughput | Workers=4, Workload=DataGrid | 34.9 ms (0.30x) | 116 ms |  |  | 39.0 ms (0.34x) | 47.2 ms (0.41x) | 38.7 ms (0.33x) | 51.3 ms (0.44x) | 189 ms (1.62x) |  |
| Throughput | Workers=4, Workload=DrawScene | 20.2 ms (0.27x) | 74.7 ms |  |  | 30.8 ms (0.41x) | 30.2 ms (0.40x) | 25.0 ms (0.33x) | 30.4 ms (0.41x) |  |  |
| Throughput | Workers=4, Workload=Effects | 147 ms (0.77x) | 192 ms |  |  | 71.6 ms (0.37x) | 89.9 ms (0.47x) | 68.9 ms (0.36x) | 82.1 ms (0.43x) | 416 ms (2.17x) |  |
| Throughput | Workers=4, Workload=LoadResizeSave | 107 ms (0.24x) | 453 ms |  |  |  |  |  |  |  | 187 ms (0.41x) |
| Throughput | Workers=4, Workload=OpacityLayers | 91.2 ms (0.32x) | 285 ms |  |  | 87.5 ms (0.31x) | 86.9 ms (0.31x) | 81.0 ms (0.28x) | 93.0 ms (0.33x) | 242 ms (0.85x) |  |
| Throughput | Workers=4, Workload=WindowFrame | 20.5 ms (0.25x) | 83.2 ms |  |  | 29.8 ms (0.36x) | 32.8 ms (0.39x) | 26.7 ms (0.32x) | 37.3 ms (0.45x) | 92.8 ms (1.11x) |  |
| Throughput | Workers=4, Workload=WindowFrame4K | 40.0 ms (0.20x) | 197 ms |  |  | 51.0 ms (0.26x) | 74.5 ms (0.38x) | 46.1 ms (0.23x) | 75.3 ms (0.38x) | 261 ms (1.33x) |  |
| Throughput | Workers=4, Workload=WindowFrameZoom2 | 41.1 ms (0.18x) | 223 ms |  |  | 67.5 ms (0.30x) | 89.9 ms (0.40x) | 59.1 ms (0.27x) | 85.5 ms (0.38x) | 332 ms (1.49x) |  |
| Throughput | Workers=8, Workload=DataGrid | 73.2 ms (0.30x) | 246 ms |  |  | 79.6 ms (0.32x) | 95.1 ms (0.39x) | 77.5 ms (0.32x) | 103 ms (0.42x) | 379 ms (1.54x) |  |
| Throughput | Workers=8, Workload=Effects | 291 ms (0.75x) | 386 ms |  |  | 155 ms (0.40x) | 161 ms (0.42x) | 139 ms (0.36x) | 155 ms (0.40x) | 841 ms (2.18x) |  |
| Throughput | Workers=8, Workload=OpacityLayers | 181 ms (0.32x) | 564 ms |  |  | 179 ms (0.32x) | 188 ms (0.33x) | 164 ms (0.29x) | 180 ms (0.32x) | 488 ms (0.87x) |  |
| Throughput | Workers=8, Workload=WindowFrame | 39.7 ms (0.24x) | 165 ms |  |  | 59.9 ms (0.36x) | 72.7 ms (0.44x) | 53.9 ms (0.33x) | 73.2 ms (0.44x) | 185 ms (1.12x) |  |
| Throughput | Workers=8, Workload=WindowFrame4K | 80.6 ms (0.21x) | 388 ms |  |  | 101 ms (0.26x) | 139 ms (0.36x) | 93.8 ms (0.24x) | 128 ms (0.33x) | 522 ms (1.34x) |  |
| Throughput | Workers=8, Workload=WindowFrameZoom2 | 85.4 ms (0.19x) | 448 ms |  |  | 131 ms (0.29x) | 167 ms (0.37x) | 121 ms (0.27x) | 154 ms (0.34x) | 669 ms (1.49x) |  |

## UiFrame

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Case=AnimationTick | SDM new | 6.3 ms | 513 us | 656.9 KB | 0.43 | worst frame 9.38 ms, p99 9.38 ms, over 71 frames |
| Case=AnimationTick | GDI+ | 14.6 ms | 484 us | 8.8 KB | 1.00 | worst frame 27.09 ms, p99 27.09 ms, over 80 frames |
| Case=AnimationTick | Direct2D | 9.2 ms | 769 us | 0 B | 0.63 | worst frame 56.03 ms, p99 47.83 ms, over 147 frames; device: WARP (Microsoft Basic Render Driver) |
| Case=AnimationTick | Direct2D Readback | 9.9 ms | 296 us | 0 B | 0.68 | worst frame 13.03 ms, p99 12.72 ms, over 147 frames; device: WARP (Microsoft Basic Render Driver) |
| Case=AnimationTick | WPF (software) | 33.2 ms | 2.2 ms | 505.6 KB | 2.27 | worst frame 56.06 ms, p99 56.06 ms, over 35 frames; RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=DataGrid | SDM new | 8.8 ms | 27.0 us | 1.4 MB | 0.63 |  |
| Case=DataGrid | GDI+ | 13.9 ms | 48.9 us | 51.9 KB | 1.00 |  |
| Case=DataGrid | Direct2D | 14.9 ms | 435 us | 24 B | 1.07 | device: WARP (Microsoft Basic Render Driver) |
| Case=DataGrid | Direct2D Readback | 17.0 ms | 173 us | 0 B | 1.22 | device: WARP (Microsoft Basic Render Driver) |
| Case=DataGrid | WPF (software) | 57.0 ms | 456 us | 2.4 MB | 4.09 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=DirtyRegion | SDM new | 428 us | 16.9 us | 144.7 KB | 0.73 |  |
| Case=DirtyRegion | GDI+ | 589 us | 11.8 us | 1.5 KB | 1.00 |  |
| Case=DirtyRegion | Direct2D | 1.1 ms | 3.8 us | 0 B | 1.90 | device: WARP (Microsoft Basic Render Driver) |
| Case=DirtyRegion | Direct2D Readback | 3.2 ms | 38.0 us | 7 B | 5.51 | device: WARP (Microsoft Basic Render Driver) |
| Case=DirtyRegion | WPF (software) | 2.2 ms | 23.7 us | 87.4 KB | 3.76 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=Effects | SDM new | 42.5 ms | 1.5 ms | 627.6 KB | 0.92 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | GDI+ | 46.3 ms | 1.2 ms | 9.3 KB | 1.00 | different implementations: System.Drawing has no blur, so a managed 3-pass box blur on LockBits pixels |
| Case=Effects | Direct2D | 19.7 ms | 1.5 ms | 165 B | 0.43 | different implementations: Direct2D built-in Shadow and GaussianBlur effects; device: WARP (Microsoft Basic Render Driver) |
| Case=Effects | Direct2D Readback | 19.5 ms | 133 us | 96 B | 0.42 | different implementations: Direct2D built-in Shadow and GaussianBlur effects; device: WARP (Microsoft Basic Render Driver) |
| Case=Effects | WPF (software) | 122 ms | 195 us | 499.5 KB | 2.64 | different implementations: WPF DropShadowEffect and BlurEffect (pixel shaders, run by the software renderer in a RenderTargetBitmap), the backdrop redrawn through VisualBrushes under the blur; RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=OpacityLayers | SDM new | 24.0 ms | 270 us | 13.9 MB | 0.36 |  |
| Case=OpacityLayers | GDI+ | 66.8 ms | 2.3 ms | 10.2 KB | 1.00 |  |
| Case=OpacityLayers | Direct2D | 25.0 ms | 1.7 ms | 89 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Case=OpacityLayers | Direct2D Readback | 25.1 ms | 164 us | 0 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Case=OpacityLayers | WPF (software) | 77.0 ms | 3.7 ms | 187.1 KB | 1.15 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=WindowFrame-1080p | SDM new | 5.7 ms | 171 us | 655.2 KB | 0.42 |  |
| Case=WindowFrame-1080p | GDI+ | 13.5 ms | 83.7 us | 8.8 KB | 1.00 |  |
| Case=WindowFrame-1080p | Direct2D | 8.1 ms | 535 us | 30 B | 0.60 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-1080p | Direct2D Readback | 9.2 ms | 14.0 us | 42 B | 0.68 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-1080p | WPF (software) | 25.4 ms | 753 us | 505.4 KB | 1.88 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=WindowFrame-4K | SDM new | 12.6 ms | 223 us | 655.1 KB | 0.31 |  |
| Case=WindowFrame-4K | GDI+ | 41.1 ms | 276 us | 8.7 KB | 1.00 |  |
| Case=WindowFrame-4K | Direct2D | 12.0 ms | 94.3 us | 48 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-4K | Direct2D Readback | 20.3 ms | 71.7 us | 89 B | 0.49 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrame-4K | WPF (software) | 65.6 ms | 365 us | 505.2 KB | 1.60 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=WindowFrameZoom-1.25 | SDM new | 5.8 ms | 30.4 us | 656.8 KB | 0.27 |  |
| Case=WindowFrameZoom-1.25 | GDI+ | 21.6 ms | 730 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.25 | Direct2D | 10.8 ms | 155 us | 0 B | 0.50 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.25 | Direct2D Readback | 14.7 ms | 90.2 us | 0 B | 0.68 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.25 | WPF (software) | 37.2 ms | 977 us | 505.4 KB | 1.72 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=WindowFrameZoom-1.5 | SDM new | 7.7 ms | 268 us | 659.6 KB | 0.27 |  |
| Case=WindowFrameZoom-1.5 | GDI+ | 28.7 ms | 71.3 us | 8.8 KB | 1.00 |  |
| Case=WindowFrameZoom-1.5 | Direct2D | 13.9 ms | 1.1 ms | 52 B | 0.48 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.5 | Direct2D Readback | 17.7 ms | 92.9 us | 78 B | 0.62 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-1.5 | WPF (software) | 50.0 ms | 1.1 ms | 505.4 KB | 1.74 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Case=WindowFrameZoom-2.0 | SDM new | 12.6 ms | 429 us | 599.6 KB | 0.25 |  |
| Case=WindowFrameZoom-2.0 | GDI+ | 50.6 ms | 1.3 ms | 9.0 KB | 1.00 |  |
| Case=WindowFrameZoom-2.0 | Direct2D | 15.2 ms | 145 us | 62 B | 0.30 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-2.0 | Direct2D Readback | 23.2 ms | 142 us | 104 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Case=WindowFrameZoom-2.0 | WPF (software) | 90.5 ms | 2.3 ms | 505.4 KB | 1.79 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |

## Throughput

| Case | Implementation | Mean | StdErr | Allocated | Ratio vs GDI+ | Note |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 10.8 ms | 381 us | 1.4 MB | 0.72 |  |
| Workers=1, Workload=DataGrid | GDI+ | 14.9 ms | 510 us | 51.9 KB | 1.00 |  |
| Workers=1, Workload=DataGrid | Direct2D (per device) | 16.1 ms | 119 us | 0 B | 1.08 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DataGrid | Direct2D Readback (per device) | 21.0 ms | 1.8 ms | 78 B | 1.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DataGrid | Direct2D (shared device) | 15.7 ms | 78.8 us | 32 B | 1.05 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DataGrid | Direct2D Readback (shared device) | 20.6 ms | 1.4 ms | 0 B | 1.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DataGrid | WPF (software) | 67.1 ms | 3.6 ms | 2.4 MB | 4.49 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=1, Workload=DrawScene | SDM new | 6.5 ms | 149 us | 25.0 KB | 0.59 |  |
| Workers=1, Workload=DrawScene | GDI+ | 11.0 ms | 18.0 us | 0 B | 1.00 |  |
| Workers=1, Workload=DrawScene | Direct2D (per device) | 6.6 ms | 19.7 us | 4.1 KB | 0.60 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | Direct2D Readback (per device) | 7.2 ms | 6.9 us | 4.1 KB | 0.66 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | Direct2D (shared device) | 6.8 ms | 20.3 us | 4.1 KB | 0.62 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=DrawScene | Direct2D Readback (shared device) | 7.2 ms | 12.0 us | 4.1 KB | 0.65 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | SDM new | 42.1 ms | 1.1 ms | 627.6 KB | 0.92 |  |
| Workers=1, Workload=Effects | GDI+ | 45.9 ms | 830 us | 9.4 KB | 1.00 |  |
| Workers=1, Workload=Effects | Direct2D (per device) | 18.9 ms | 176 us | 96 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | Direct2D Readback (per device) | 21.0 ms | 29.5 us | 185 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | Direct2D (shared device) | 18.5 ms | 118 us | 174 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | Direct2D Readback (shared device) | 21.1 ms | 37.7 us | 252 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=Effects | WPF (software) | 136 ms | 7.1 ms | 499.5 KB | 2.96 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=1, Workload=LoadResizeSave | SDM new | 43.2 ms | 863 us | 385.2 KB | 0.35 |  |
| Workers=1, Workload=LoadResizeSave | GDI+ | 123 ms | 2.1 ms | 352 B | 1.00 |  |
| Workers=1, Workload=LoadResizeSave | WIC | 87.6 ms | 2.1 ms | 5.4 KB | 0.71 |  |
| Workers=1, Workload=OpacityLayers | SDM new | 25.3 ms | 57.8 us | 13.9 MB | 0.39 |  |
| Workers=1, Workload=OpacityLayers | GDI+ | 64.8 ms | 1.5 ms | 10.2 KB | 1.00 |  |
| Workers=1, Workload=OpacityLayers | Direct2D (per device) | 24.5 ms | 2.3 ms | 0 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=OpacityLayers | Direct2D Readback (per device) | 21.7 ms | 35.6 us | 104 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=OpacityLayers | Direct2D (shared device) | 22.8 ms | 992 us | 104 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=OpacityLayers | Direct2D Readback (shared device) | 30.4 ms | 1.7 ms | 156 B | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=OpacityLayers | WPF (software) | 74.0 ms | 2.1 ms | 187.2 KB | 1.14 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=1, Workload=WindowFrame | SDM new | 5.6 ms | 186 us | 655.1 KB | 0.40 |  |
| Workers=1, Workload=WindowFrame | GDI+ | 14.1 ms | 227 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame | Direct2D (per device) | 6.6 ms | 88.1 us | 28 B | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | Direct2D Readback (per device) | 9.2 ms | 518 us | 0 B | 0.65 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | Direct2D (shared device) | 6.4 ms | 53.7 us | 28 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | Direct2D Readback (shared device) | 15.4 ms | 872 us | 48 B | 1.10 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame | WPF (software) | 25.4 ms | 518 us | 505.5 KB | 1.80 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=1, Workload=WindowFrame4K | SDM new | 13.0 ms | 271 us | 655.1 KB | 0.32 |  |
| Workers=1, Workload=WindowFrame4K | GDI+ | 41.3 ms | 67.0 us | 8.7 KB | 1.00 |  |
| Workers=1, Workload=WindowFrame4K | Direct2D (per device) | 11.9 ms | 171 us | 48 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | Direct2D Readback (per device) | 18.9 ms | 364 us | 156 B | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | Direct2D (shared device) | 11.8 ms | 185 us | 48 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | Direct2D Readback (shared device) | 30.1 ms | 126 us | 0 B | 0.73 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrame4K | WPF (software) | 66.8 ms | 163 us | 505.3 KB | 1.62 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=1, Workload=WindowFrameZoom2 | SDM new | 11.9 ms | 124 us | 599.6 KB | 0.24 |  |
| Workers=1, Workload=WindowFrameZoom2 | GDI+ | 50.1 ms | 1.3 ms | 8.8 KB | 1.00 |  |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D (per device) | 14.5 ms | 202 us | 69 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 22.3 ms | 1.1 ms | 89 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D (shared device) | 14.5 ms | 222 us | 57 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 30.2 ms | 83.6 us | 156 B | 0.60 | device: WARP (Microsoft Basic Render Driver) |
| Workers=1, Workload=WindowFrameZoom2 | WPF (software) | 94.2 ms | 2.2 ms | 505.5 KB | 1.88 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=16, Workload=DataGrid | SDM new | 150 ms | 1.3 ms | 23.1 MB | 0.31 |  |
| Workers=16, Workload=DataGrid | GDI+ | 476 ms | 1.9 ms | 830.0 KB | 1.00 |  |
| Workers=16, Workload=DataGrid | Direct2D (per device) | 170 ms | 10.1 ms | 624 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | Direct2D Readback (per device) | 185 ms | 6.0 ms | 624 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | Direct2D (shared device) | 156 ms | 3.8 ms | 624 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | Direct2D Readback (shared device) | 189 ms | 9.9 ms | 624 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=DataGrid | WPF (software) | 742 ms | 5.7 ms | 39.8 MB | 1.56 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=16, Workload=Effects | SDM new | 574 ms | 2.1 ms | 9.8 MB | 0.75 |  |
| Workers=16, Workload=Effects | GDI+ | 763 ms | 6.0 ms | 149.3 KB | 1.00 |  |
| Workers=16, Workload=Effects | Direct2D (per device) | 298 ms | 11.4 ms | 2.1 KB | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | Direct2D Readback (per device) | 307 ms | 12.1 ms | 2.1 KB | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | Direct2D (shared device) | 273 ms | 1.2 ms | 2.1 KB | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | Direct2D Readback (shared device) | 305 ms | 4.9 ms | 2.1 KB | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=Effects | WPF (software) | 1.67 s | 9.3 ms | 8.1 MB | 2.19 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=16, Workload=OpacityLayers | SDM new | 351 ms | 2.1 ms | 223.0 MB | 0.31 |  |
| Workers=16, Workload=OpacityLayers | GDI+ | 1.12 s | 4.5 ms | 164.4 KB | 1.00 |  |
| Workers=16, Workload=OpacityLayers | Direct2D (per device) | 338 ms | 9.8 ms | 624 B | 0.30 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | Direct2D Readback (per device) | 366 ms | 12.6 ms | 624 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | Direct2D (shared device) | 319 ms | 341 us | 624 B | 0.28 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | Direct2D Readback (shared device) | 356 ms | 12.7 ms | 624 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=OpacityLayers | WPF (software) | 967 ms | 2.8 ms | 3.0 MB | 0.86 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=16, Workload=WindowFrame | SDM new | 78.6 ms | 437 us | 10.2 MB | 0.24 |  |
| Workers=16, Workload=WindowFrame | GDI+ | 332 ms | 6.8 ms | 139.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame | Direct2D (per device) | 107 ms | 1.3 ms | 624 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | Direct2D Readback (per device) | 139 ms | 13.2 ms | 624 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | Direct2D (shared device) | 104 ms | 521 us | 624 B | 0.31 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | Direct2D Readback (shared device) | 135 ms | 7.1 ms | 624 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame | WPF (software) | 374 ms | 3.0 ms | 8.1 MB | 1.12 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=16, Workload=WindowFrame4K | SDM new | 152 ms | 6.8 ms | 10.2 MB | 0.19 |  |
| Workers=16, Workload=WindowFrame4K | GDI+ | 781 ms | 3.3 ms | 139.7 KB | 1.00 |  |
| Workers=16, Workload=WindowFrame4K | Direct2D (per device) | 197 ms | 15.2 ms | 624 B | 0.25 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | Direct2D Readback (per device) | 282 ms | 12.4 ms | 624 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | Direct2D (shared device) | 183 ms | 789 us | 624 B | 0.23 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | Direct2D Readback (shared device) | 262 ms | 11.0 ms | 624 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrame4K | WPF (software) | 1.06 s | 6.2 ms | 8.0 MB | 1.35 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=16, Workload=WindowFrameZoom2 | SDM new | 156 ms | 6.0 ms | 9.4 MB | 0.17 |  |
| Workers=16, Workload=WindowFrameZoom2 | GDI+ | 894 ms | 8.4 ms | 140.0 KB | 1.00 |  |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D (per device) | 243 ms | 6.1 ms | 624 B | 0.27 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 341 ms | 6.3 ms | 624 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D (shared device) | 229 ms | 1.3 ms | 624 B | 0.26 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 310 ms | 12.4 ms | 624 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=16, Workload=WindowFrameZoom2 | WPF (software) | 1.37 s | 6.8 ms | 8.0 MB | 1.53 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=2, Workload=DataGrid | SDM new | 17.2 ms | 57.7 us | 2.9 MB | 0.31 |  |
| Workers=2, Workload=DataGrid | GDI+ | 55.8 ms | 234 us | 103.8 KB | 1.00 |  |
| Workers=2, Workload=DataGrid | Direct2D (per device) | 22.0 ms | 1.5 ms | 0 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | Direct2D Readback (per device) | 22.3 ms | 103 us | 0 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | Direct2D (shared device) | 19.8 ms | 156 us | 78 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | Direct2D Readback (shared device) | 26.3 ms | 1.7 ms | 156 B | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DataGrid | WPF (software) | 96.2 ms | 686 us | 5.3 MB | 1.73 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=2, Workload=DrawScene | SDM new | 10.0 ms | 3.5 us | 50.1 KB | 0.28 |  |
| Workers=2, Workload=DrawScene | GDI+ | 35.5 ms | 132 us | 240 B | 1.00 |  |
| Workers=2, Workload=DrawScene | Direct2D (per device) | 16.2 ms | 627 us | 8.3 KB | 0.46 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | Direct2D Readback (per device) | 15.6 ms | 1.0 ms | 8.3 KB | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | Direct2D (shared device) | 12.2 ms | 34.7 us | 8.3 KB | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=DrawScene | Direct2D Readback (shared device) | 15.6 ms | 377 us | 8.2 KB | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | SDM new | 73.2 ms | 115 us | 1.2 MB | 0.75 |  |
| Workers=2, Workload=Effects | GDI+ | 98.0 ms | 1.1 ms | 18.5 KB | 1.00 |  |
| Workers=2, Workload=Effects | Direct2D (per device) | 41.0 ms | 2.7 ms | 348 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | Direct2D Readback (per device) | 36.9 ms | 49.2 us | 348 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | Direct2D (shared device) | 34.6 ms | 197 us | 348 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | Direct2D Readback (shared device) | 40.5 ms | 549 us | 348 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=Effects | WPF (software) | 215 ms | 454 us | 1.1 MB | 2.19 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=2, Workload=LoadResizeSave | SDM new | 54.5 ms | 77.1 us | 770.6 KB | 0.24 |  |
| Workers=2, Workload=LoadResizeSave | GDI+ | 229 ms | 5.5 ms | 704 B | 1.00 |  |
| Workers=2, Workload=LoadResizeSave | WIC | 98.1 ms | 234 us | 10.6 KB | 0.43 |  |
| Workers=2, Workload=OpacityLayers | SDM new | 46.0 ms | 16.7 us | 27.9 MB | 0.34 |  |
| Workers=2, Workload=OpacityLayers | GDI+ | 133 ms | 738 us | 21.4 KB | 1.00 |  |
| Workers=2, Workload=OpacityLayers | Direct2D (per device) | 46.9 ms | 2.9 ms | 156 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=OpacityLayers | Direct2D Readback (per device) | 42.9 ms | 103 us | 156 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=OpacityLayers | Direct2D (shared device) | 40.8 ms | 90.0 us | 156 B | 0.31 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=OpacityLayers | Direct2D Readback (shared device) | 49.8 ms | 1.3 ms | 156 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=OpacityLayers | WPF (software) | 121 ms | 245 us | 434.7 KB | 0.90 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=2, Workload=WindowFrame | SDM new | 9.8 ms | 59.4 us | 1.3 MB | 0.25 |  |
| Workers=2, Workload=WindowFrame | GDI+ | 39.5 ms | 330 us | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame | Direct2D (per device) | 13.1 ms | 283 us | 57 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | Direct2D Readback (per device) | 17.1 ms | 854 us | 62 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | Direct2D (shared device) | 12.8 ms | 50.9 us | 57 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | Direct2D Readback (shared device) | 25.5 ms | 1.4 ms | 104 B | 0.65 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame | WPF (software) | 44.7 ms | 55.4 us | 1.1 MB | 1.13 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=2, Workload=WindowFrame4K | SDM new | 20.3 ms | 93.7 us | 1.3 MB | 0.21 |  |
| Workers=2, Workload=WindowFrame4K | GDI+ | 97.5 ms | 2.4 ms | 17.3 KB | 1.00 |  |
| Workers=2, Workload=WindowFrame4K | Direct2D (per device) | 31.1 ms | 2.9 ms | 0 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | Direct2D Readback (per device) | 33.8 ms | 112 us | 156 B | 0.35 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | Direct2D (shared device) | 23.5 ms | 440 us | 104 B | 0.24 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | Direct2D Readback (shared device) | 40.5 ms | 2.0 ms | 156 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrame4K | WPF (software) | 128 ms | 67.3 us | 1.1 MB | 1.31 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=2, Workload=WindowFrameZoom2 | SDM new | 20.7 ms | 159 us | 1.2 MB | 0.19 |  |
| Workers=2, Workload=WindowFrameZoom2 | GDI+ | 108 ms | 894 us | 17.5 KB | 1.00 |  |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D (per device) | 28.5 ms | 80.1 us | 156 B | 0.26 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 43.1 ms | 1.9 ms | 156 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D (shared device) | 28.2 ms | 114 us | 156 B | 0.26 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 49.2 ms | 2.2 ms | 156 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=2, Workload=WindowFrameZoom2 | WPF (software) | 165 ms | 134 us | 1.1 MB | 1.53 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=4, Workload=DataGrid | SDM new | 34.9 ms | 204 us | 5.8 MB | 0.30 |  |
| Workers=4, Workload=DataGrid | GDI+ | 116 ms | 1.2 ms | 208.4 KB | 1.00 |  |
| Workers=4, Workload=DataGrid | Direct2D (per device) | 39.0 ms | 269 us | 156 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | Direct2D Readback (per device) | 47.2 ms | 2.4 ms | 0 B | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | Direct2D (shared device) | 38.7 ms | 634 us | 0 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | Direct2D Readback (shared device) | 51.3 ms | 1.7 ms | 156 B | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DataGrid | WPF (software) | 189 ms | 1.4 ms | 10.1 MB | 1.62 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=4, Workload=DrawScene | SDM new | 20.2 ms | 15.0 us | 100.1 KB | 0.27 |  |
| Workers=4, Workload=DrawScene | GDI+ | 74.7 ms | 759 us | 480 B | 1.00 |  |
| Workers=4, Workload=DrawScene | Direct2D (per device) | 30.8 ms | 2.4 ms | 16.6 KB | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | Direct2D Readback (per device) | 30.2 ms | 2.3 ms | 16.5 KB | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | Direct2D (shared device) | 25.0 ms | 124 us | 16.5 KB | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=DrawScene | Direct2D Readback (shared device) | 30.4 ms | 2.6 ms | 16.5 KB | 0.41 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | SDM new | 147 ms | 1.6 ms | 2.5 MB | 0.77 |  |
| Workers=4, Workload=Effects | GDI+ | 192 ms | 2.7 ms | 38.0 KB | 1.00 |  |
| Workers=4, Workload=Effects | Direct2D (per device) | 71.6 ms | 963 us | 696 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | Direct2D Readback (per device) | 89.9 ms | 8.3 ms | 696 B | 0.47 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | Direct2D (shared device) | 68.9 ms | 515 us | 384 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | Direct2D Readback (shared device) | 82.1 ms | 5.0 ms | 1008 B | 0.43 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=Effects | WPF (software) | 416 ms | 1.2 ms | 2.1 MB | 2.17 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=4, Workload=LoadResizeSave | SDM new | 107 ms | 285 us | 1.5 MB | 0.24 |  |
| Workers=4, Workload=LoadResizeSave | GDI+ | 453 ms | 4.8 ms | 2.3 KB | 1.00 |  |
| Workers=4, Workload=LoadResizeSave | WIC | 187 ms | 681 us | 21.1 KB | 0.41 |  |
| Workers=4, Workload=OpacityLayers | SDM new | 91.2 ms | 616 us | 55.8 MB | 0.32 |  |
| Workers=4, Workload=OpacityLayers | GDI+ | 285 ms | 4.6 ms | 41.8 KB | 1.00 |  |
| Workers=4, Workload=OpacityLayers | Direct2D (per device) | 87.5 ms | 2.2 ms | 312 B | 0.31 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=OpacityLayers | Direct2D Readback (per device) | 86.9 ms | 357 us | 624 B | 0.31 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=OpacityLayers | Direct2D (shared device) | 81.0 ms | 182 us | 312 B | 0.28 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=OpacityLayers | Direct2D Readback (shared device) | 93.0 ms | 2.8 ms | 0 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=OpacityLayers | WPF (software) | 242 ms | 798 us | 876.3 KB | 0.85 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=4, Workload=WindowFrame | SDM new | 20.5 ms | 222 us | 2.6 MB | 0.25 |  |
| Workers=4, Workload=WindowFrame | GDI+ | 83.2 ms | 2.0 ms | 35.2 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame | Direct2D (per device) | 29.8 ms | 1.6 ms | 104 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | Direct2D Readback (per device) | 32.8 ms | 261 us | 156 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | Direct2D (shared device) | 26.7 ms | 129 us | 104 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | Direct2D Readback (shared device) | 37.3 ms | 2.4 ms | 156 B | 0.45 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame | WPF (software) | 92.8 ms | 1.1 ms | 2.1 MB | 1.11 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=4, Workload=WindowFrame4K | SDM new | 40.0 ms | 758 us | 2.6 MB | 0.20 |  |
| Workers=4, Workload=WindowFrame4K | GDI+ | 197 ms | 5.3 ms | 35.6 KB | 1.00 |  |
| Workers=4, Workload=WindowFrame4K | Direct2D (per device) | 51.0 ms | 2.1 ms | 156 B | 0.26 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | Direct2D Readback (per device) | 74.5 ms | 3.6 ms | 312 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | Direct2D (shared device) | 46.1 ms | 242 us | 156 B | 0.23 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | Direct2D Readback (shared device) | 75.3 ms | 4.7 ms | 312 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrame4K | WPF (software) | 261 ms | 1.3 ms | 2.1 MB | 1.33 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=4, Workload=WindowFrameZoom2 | SDM new | 41.1 ms | 241 us | 2.3 MB | 0.18 |  |
| Workers=4, Workload=WindowFrameZoom2 | GDI+ | 223 ms | 4.8 ms | 35.9 KB | 1.00 |  |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D (per device) | 67.5 ms | 3.8 ms | 312 B | 0.30 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 89.9 ms | 388 us | 312 B | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D (shared device) | 59.1 ms | 385 us | 156 B | 0.27 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 85.5 ms | 4.6 ms | 312 B | 0.38 | device: WARP (Microsoft Basic Render Driver) |
| Workers=4, Workload=WindowFrameZoom2 | WPF (software) | 332 ms | 1.6 ms | 2.1 MB | 1.49 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=8, Workload=DataGrid | SDM new | 73.2 ms | 1.1 ms | 11.6 MB | 0.30 |  |
| Workers=8, Workload=DataGrid | GDI+ | 246 ms | 3.4 ms | 415.9 KB | 1.00 |  |
| Workers=8, Workload=DataGrid | Direct2D (per device) | 79.6 ms | 2.3 ms | 312 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | Direct2D Readback (per device) | 95.1 ms | 6.3 ms | 312 B | 0.39 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | Direct2D (shared device) | 77.5 ms | 1.9 ms | 312 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | Direct2D Readback (shared device) | 103 ms | 6.5 ms | 312 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=DataGrid | WPF (software) | 379 ms | 6.0 ms | 20.3 MB | 1.54 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=8, Workload=Effects | SDM new | 291 ms | 1.6 ms | 4.9 MB | 0.75 |  |
| Workers=8, Workload=Effects | GDI+ | 386 ms | 1.0 ms | 74.2 KB | 1.00 |  |
| Workers=8, Workload=Effects | Direct2D (per device) | 155 ms | 14.1 ms | 1.4 KB | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | Direct2D Readback (per device) | 161 ms | 11.7 ms | 768 B | 0.42 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | Direct2D (shared device) | 139 ms | 922 us | 768 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | Direct2D Readback (shared device) | 155 ms | 4.6 ms | 1.4 KB | 0.40 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=Effects | WPF (software) | 841 ms | 3.8 ms | 4.0 MB | 2.18 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=8, Workload=OpacityLayers | SDM new | 181 ms | 4.9 ms | 111.5 MB | 0.32 |  |
| Workers=8, Workload=OpacityLayers | GDI+ | 564 ms | 2.1 ms | 82.7 KB | 1.00 |  |
| Workers=8, Workload=OpacityLayers | Direct2D (per device) | 179 ms | 15.5 ms | 624 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | Direct2D Readback (per device) | 188 ms | 14.3 ms | 624 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | Direct2D (shared device) | 164 ms | 327 us | 624 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | Direct2D Readback (shared device) | 180 ms | 3.7 ms | 624 B | 0.32 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=OpacityLayers | WPF (software) | 488 ms | 2.5 ms | 1.6 MB | 0.87 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=8, Workload=WindowFrame | SDM new | 39.7 ms | 162 us | 5.1 MB | 0.24 |  |
| Workers=8, Workload=WindowFrame | GDI+ | 165 ms | 5.3 ms | 70.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame | Direct2D (per device) | 59.9 ms | 5.7 ms | 312 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | Direct2D Readback (per device) | 72.7 ms | 7.2 ms | 0 B | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | Direct2D (shared device) | 53.9 ms | 426 us | 156 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | Direct2D Readback (shared device) | 73.2 ms | 8.8 ms | 312 B | 0.44 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame | WPF (software) | 185 ms | 978 us | 4.1 MB | 1.12 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=8, Workload=WindowFrame4K | SDM new | 80.6 ms | 552 us | 5.1 MB | 0.21 |  |
| Workers=8, Workload=WindowFrame4K | GDI+ | 388 ms | 7.4 ms | 70.3 KB | 1.00 |  |
| Workers=8, Workload=WindowFrame4K | Direct2D (per device) | 101 ms | 7.1 ms | 312 B | 0.26 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | Direct2D Readback (per device) | 139 ms | 890 us | 624 B | 0.36 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | Direct2D (shared device) | 93.8 ms | 601 us | 312 B | 0.24 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | Direct2D Readback (shared device) | 128 ms | 2.2 ms | 624 B | 0.33 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrame4K | WPF (software) | 522 ms | 5.6 ms | 4.1 MB | 1.34 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| Workers=8, Workload=WindowFrameZoom2 | SDM new | 85.4 ms | 869 us | 4.7 MB | 0.19 |  |
| Workers=8, Workload=WindowFrameZoom2 | GDI+ | 448 ms | 1.4 ms | 70.0 KB | 1.00 |  |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D (per device) | 131 ms | 12.5 ms | 624 B | 0.29 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D Readback (per device) | 167 ms | 10.1 ms | 624 B | 0.37 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D (shared device) | 121 ms | 1.6 ms | 624 B | 0.27 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | Direct2D Readback (shared device) | 154 ms | 5.1 ms | 624 B | 0.34 | device: WARP (Microsoft Basic Render Driver) |
| Workers=8, Workload=WindowFrameZoom2 | WPF (software) | 669 ms | 9.7 ms | 4.1 MB | 1.49 | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |

## Throughput (concurrent workers)

| Workload | Implementation | ops/s 1w | ops/s 2w | ops/s 4w | scaling 2w | scaling 4w | alloc/unit 1w | alloc/unit 4w | ops/s vs baseline, 4w | Note |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| DataGrid | SDM new | 92.8 | 116 | 114 | 1.26x | 1.23x | 1.4 MB | 1.4 MB | 3.33x |  |
| DataGrid | GDI+ | 66.9 | 35.9 | 34.4 | 0.54x | 0.51x | 51.9 KB | 52.1 KB | 1.00x |  |
| DataGrid | Direct2D (per device) | 62.1 | 91.1 | 103 | 1.47x | 1.65x | 0 B | 39 B | 2.98x | device: WARP (Microsoft Basic Render Driver) |
| DataGrid | Direct2D Readback (per device) | 47.5 | 89.5 | 84.7 | 1.88x | 1.78x | 78 B | 0 B | 2.46x | device: WARP (Microsoft Basic Render Driver) |
| DataGrid | Direct2D (shared device) | 63.5 | 101 | 103 | 1.59x | 1.63x | 32 B | 0 B | 3.01x | device: WARP (Microsoft Basic Render Driver) |
| DataGrid | Direct2D Readback (shared device) | 48.6 | 76.1 | 77.9 | 1.57x | 1.60x | 0 B | 39 B | 2.27x | device: WARP (Microsoft Basic Render Driver) |
| DataGrid | WPF (software) | 14.9 | 20.8 | 21.2 | 1.39x | 1.42x | 2.4 MB | 2.5 MB | 0.62x | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| DrawScene | SDM new | 154 | 199 | 198 | 1.29x | 1.28x | 25.0 KB | 25.0 KB | 3.69x |  |
| DrawScene | GDI+ | 91.1 | 56.3 | 53.6 | 0.62x | 0.59x | 0 B | 120 B | 1.00x |  |
| DrawScene | Direct2D (per device) | 151 | 124 | 130 | 0.82x | 0.86x | 4.1 KB | 4.1 KB | 2.42x | device: WARP (Microsoft Basic Render Driver) |
| DrawScene | Direct2D Readback (per device) | 139 | 129 | 133 | 0.92x | 0.95x | 4.1 KB | 4.1 KB | 2.47x | device: WARP (Microsoft Basic Render Driver) |
| DrawScene | Direct2D (shared device) | 147 | 164 | 160 | 1.11x | 1.09x | 4.1 KB | 4.1 KB | 2.99x | device: WARP (Microsoft Basic Render Driver) |
| DrawScene | Direct2D Readback (shared device) | 139 | 128 | 132 | 0.92x | 0.95x | 4.1 KB | 4.1 KB | 2.46x | device: WARP (Microsoft Basic Render Driver) |
| Effects | SDM new | 23.7 | 27.3 | 27.2 | 1.15x | 1.14x | 627.6 KB | 628.1 KB | 1.30x |  |
| Effects | GDI+ | 21.8 | 20.4 | 20.8 | 0.94x | 0.96x | 9.4 KB | 9.5 KB | 1.00x |  |
| Effects | Direct2D (per device) | 52.8 | 48.8 | 55.9 | 0.92x | 1.06x | 96 B | 174 B | 2.68x | device: WARP (Microsoft Basic Render Driver) |
| Effects | Direct2D Readback (per device) | 47.6 | 54.2 | 44.5 | 1.14x | 0.93x | 185 B | 174 B | 2.13x | device: WARP (Microsoft Basic Render Driver) |
| Effects | Direct2D (shared device) | 54.1 | 57.8 | 58.1 | 1.07x | 1.07x | 174 B | 96 B | 2.79x | device: WARP (Microsoft Basic Render Driver) |
| Effects | Direct2D Readback (shared device) | 47.5 | 49.4 | 48.7 | 1.04x | 1.03x | 252 B | 252 B | 2.34x | device: WARP (Microsoft Basic Render Driver) |
| Effects | WPF (software) | 7.4 | 9.3 | 9.6 | 1.27x | 1.31x | 499.5 KB | 538.0 KB | 0.46x | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| LoadResizeSave | SDM new | 23.2 | 36.7 | 37.2 | 1.58x | 1.61x | 385.2 KB | 385.8 KB | 4.22x |  |
| LoadResizeSave | GDI+ | 8.1 | 8.7 | 8.8 | 1.08x | 1.09x | 352 B | 592 B | 1.00x |  |
| LoadResizeSave | WIC | 11.4 | 20.4 | 21.4 | 1.79x | 1.87x | 5.4 KB | 5.3 KB | 2.42x |  |
| OpacityLayers | SDM new | 39.5 | 43.5 | 43.9 | 1.10x | 1.11x | 13.9 MB | 13.9 MB | 3.12x |  |
| OpacityLayers | GDI+ | 15.4 | 15.0 | 14.0 | 0.97x | 0.91x | 10.2 KB | 10.5 KB | 1.00x |  |
| OpacityLayers | Direct2D (per device) | 40.9 | 42.7 | 45.7 | 1.04x | 1.12x | 0 B | 78 B | 3.25x | device: WARP (Microsoft Basic Render Driver) |
| OpacityLayers | Direct2D Readback (per device) | 46.0 | 46.6 | 46.0 | 1.01x | 1.00x | 104 B | 156 B | 3.28x | device: WARP (Microsoft Basic Render Driver) |
| OpacityLayers | Direct2D (shared device) | 43.9 | 49.0 | 49.4 | 1.12x | 1.13x | 104 B | 78 B | 3.52x | device: WARP (Microsoft Basic Render Driver) |
| OpacityLayers | Direct2D Readback (shared device) | 32.9 | 40.2 | 43.0 | 1.22x | 1.31x | 156 B | 0 B | 3.06x | device: WARP (Microsoft Basic Render Driver) |
| OpacityLayers | WPF (software) | 13.5 | 16.6 | 16.5 | 1.23x | 1.22x | 187.2 KB | 219.1 KB | 1.18x | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| WindowFrame | SDM new | 177 | 203 | 195 | 1.15x | 1.10x | 655.1 KB | 655.2 KB | 4.07x |  |
| WindowFrame | GDI+ | 71.0 | 50.6 | 48.1 | 0.71x | 0.68x | 8.7 KB | 8.8 KB | 1.00x |  |
| WindowFrame | Direct2D (per device) | 151 | 153 | 134 | 1.01x | 0.89x | 28 B | 26 B | 2.79x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | Direct2D Readback (per device) | 109 | 117 | 122 | 1.07x | 1.12x | 0 B | 39 B | 2.53x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | Direct2D (shared device) | 157 | 156 | 150 | 0.99x | 0.95x | 28 B | 26 B | 3.12x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | Direct2D Readback (shared device) | 64.8 | 78.4 | 107 | 1.21x | 1.66x | 48 B | 39 B | 2.23x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame | WPF (software) | 39.4 | 44.7 | 43.1 | 1.13x | 1.09x | 505.5 KB | 538.5 KB | 0.90x | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| WindowFrame4K | SDM new | 76.8 | 98.5 | 99.9 | 1.28x | 1.30x | 655.1 KB | 655.3 KB | 4.91x |  |
| WindowFrame4K | GDI+ | 24.2 | 20.5 | 20.3 | 0.85x | 0.84x | 8.7 KB | 8.9 KB | 1.00x |  |
| WindowFrame4K | Direct2D (per device) | 83.8 | 64.4 | 78.5 | 0.77x | 0.94x | 48 B | 39 B | 3.86x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | Direct2D Readback (per device) | 52.8 | 59.2 | 53.7 | 1.12x | 1.02x | 156 B | 78 B | 2.64x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | Direct2D (shared device) | 84.7 | 85.2 | 86.7 | 1.01x | 1.02x | 48 B | 39 B | 4.26x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | Direct2D Readback (shared device) | 33.3 | 49.3 | 53.1 | 1.48x | 1.60x | 0 B | 78 B | 2.61x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrame4K | WPF (software) | 15.0 | 15.7 | 15.3 | 1.05x | 1.02x | 505.3 KB | 544.5 KB | 0.75x | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |
| WindowFrameZoom2 | SDM new | 84.2 | 96.5 | 97.3 | 1.15x | 1.16x | 599.6 KB | 599.8 KB | 5.42x |  |
| WindowFrameZoom2 | GDI+ | 20.0 | 18.5 | 18.0 | 0.93x | 0.90x | 8.8 KB | 9.0 KB | 1.00x |  |
| WindowFrameZoom2 | Direct2D (per device) | 69.0 | 70.3 | 59.2 | 1.02x | 0.86x | 69 B | 78 B | 3.30x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | Direct2D Readback (per device) | 44.8 | 46.4 | 44.5 | 1.04x | 0.99x | 89 B | 78 B | 2.48x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | Direct2D (shared device) | 69.0 | 70.9 | 67.7 | 1.03x | 0.98x | 57 B | 39 B | 3.77x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | Direct2D Readback (shared device) | 33.1 | 40.7 | 46.8 | 1.23x | 1.41x | 156 B | 78 B | 2.61x | device: WARP (Microsoft Basic Render Driver) |
| WindowFrameZoom2 | WPF (software) | 10.6 | 12.1 | 12.0 | 1.14x | 1.13x | 505.5 KB | 537.8 KB | 0.67x | RenderTargetBitmap (WPF software rasterizer) + CopyPixels |

## Scaling

| Workload | Implementation | fps 1w | fps 2w | fps 4w | fps 8w | fps 16w | eff 2w | eff 4w | eff 8w | eff 16w |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| WindowFrame | SDM new | 177 | 203 | 195 | 201 | 204 | 57% | 28% | 14% | 7% |
| WindowFrame | GDI+ | 71.0 | 50.6 | 48.1 | 48.4 | 48.1 | 36% | 17% | 9% | 4% |
| WindowFrame | Direct2D (per device) | 151 | 153 | 134 | 134 | 149 | 51% | 22% | 11% | 6% |
| WindowFrame | Direct2D Readback (per device) | 109 | 117 | 122 | 110 | 115 | 54% | 28% | 13% | 7% |
| WindowFrame | Direct2D (shared device) | 157 | 156 | 150 | 149 | 154 | 50% | 24% | 12% | 6% |
| WindowFrame | Direct2D Readback (shared device) | 64.8 | 78.4 | 107 | 109 | 119 | 60% | 41% | 21% | 11% |
| WindowFrame | WPF (software) | 39.4 | 44.7 | 43.1 | 43.2 | 42.8 | 57% | 27% | 14% | 7% |
| WindowFrame4K | SDM new | 76.8 | 98.5 | 99.9 | 99.3 | 105 | 64% | 32% | 16% | 9% |
| WindowFrame4K | GDI+ | 24.2 | 20.5 | 20.3 | 20.6 | 20.5 | 42% | 21% | 11% | 5% |
| WindowFrame4K | Direct2D (per device) | 83.8 | 64.4 | 78.5 | 78.8 | 81.1 | 38% | 23% | 12% | 6% |
| WindowFrame4K | Direct2D Readback (per device) | 52.8 | 59.2 | 53.7 | 57.5 | 56.8 | 56% | 25% | 14% | 7% |
| WindowFrame4K | Direct2D (shared device) | 84.7 | 85.2 | 86.7 | 85.3 | 87.4 | 50% | 26% | 13% | 6% |
| WindowFrame4K | Direct2D Readback (shared device) | 33.3 | 49.3 | 53.1 | 62.3 | 61.1 | 74% | 40% | 23% | 11% |
| WindowFrame4K | WPF (software) | 15.0 | 15.7 | 15.3 | 15.3 | 15.1 | 52% | 26% | 13% | 6% |
| WindowFrameZoom2 | SDM new | 84.2 | 96.5 | 97.3 | 93.7 | 103 | 57% | 29% | 14% | 8% |
| WindowFrameZoom2 | GDI+ | 20.0 | 18.5 | 18.0 | 17.8 | 17.9 | 46% | 22% | 11% | 6% |
| WindowFrameZoom2 | Direct2D (per device) | 69.0 | 70.3 | 59.2 | 61.1 | 65.8 | 51% | 21% | 11% | 6% |
| WindowFrameZoom2 | Direct2D Readback (per device) | 44.8 | 46.4 | 44.5 | 48.0 | 46.9 | 52% | 25% | 13% | 7% |
| WindowFrameZoom2 | Direct2D (shared device) | 69.0 | 70.9 | 67.7 | 66.3 | 69.9 | 51% | 25% | 12% | 6% |
| WindowFrameZoom2 | Direct2D Readback (shared device) | 33.1 | 40.7 | 46.8 | 52.1 | 51.6 | 61% | 35% | 20% | 10% |
| WindowFrameZoom2 | WPF (software) | 10.6 | 12.1 | 12.0 | 12.0 | 11.7 | 57% | 28% | 14% | 7% |
| DataGrid | SDM new | 92.8 | 116 | 114 | 109 | 107 | 63% | 31% | 15% | 7% |
| DataGrid | GDI+ | 66.9 | 35.9 | 34.4 | 32.6 | 33.6 | 27% | 13% | 6% | 3% |
| DataGrid | Direct2D (per device) | 62.1 | 91.1 | 103 | 100 | 94.2 | 73% | 41% | 20% | 9% |
| DataGrid | Direct2D Readback (per device) | 47.5 | 89.5 | 84.7 | 84.1 | 86.5 | 94% | 45% | 22% | 11% |
| DataGrid | Direct2D (shared device) | 63.5 | 101 | 103 | 103 | 103 | 79% | 41% | 20% | 10% |
| DataGrid | Direct2D Readback (shared device) | 48.6 | 76.1 | 77.9 | 77.8 | 84.8 | 78% | 40% | 20% | 11% |
| DataGrid | WPF (software) | 14.9 | 20.8 | 21.2 | 21.1 | 21.6 | 70% | 35% | 18% | 9% |
| OpacityLayers | SDM new | 39.5 | 43.5 | 43.9 | 44.1 | 45.6 | 55% | 28% | 14% | 7% |
| OpacityLayers | GDI+ | 15.4 | 15.0 | 14.0 | 14.2 | 14.2 | 49% | 23% | 12% | 6% |
| OpacityLayers | Direct2D (per device) | 40.9 | 42.7 | 45.7 | 44.8 | 47.4 | 52% | 28% | 14% | 7% |
| OpacityLayers | Direct2D Readback (per device) | 46.0 | 46.6 | 46.0 | 42.6 | 43.7 | 51% | 25% | 12% | 6% |
| OpacityLayers | Direct2D (shared device) | 43.9 | 49.0 | 49.4 | 48.9 | 50.1 | 56% | 28% | 14% | 7% |
| OpacityLayers | Direct2D Readback (shared device) | 32.9 | 40.2 | 43.0 | 44.4 | 44.9 | 61% | 33% | 17% | 9% |
| OpacityLayers | WPF (software) | 13.5 | 16.6 | 16.5 | 16.4 | 16.5 | 61% | 31% | 15% | 8% |
| Effects | SDM new | 23.7 | 27.3 | 27.2 | 27.5 | 27.9 | 57% | 29% | 14% | 7% |
| Effects | GDI+ | 21.8 | 20.4 | 20.8 | 20.7 | 21.0 | 47% | 24% | 12% | 6% |
| Effects | Direct2D (per device) | 52.8 | 48.8 | 55.9 | 51.5 | 53.7 | 46% | 26% | 12% | 6% |
| Effects | Direct2D Readback (per device) | 47.6 | 54.2 | 44.5 | 49.6 | 52.0 | 57% | 23% | 13% | 7% |
| Effects | Direct2D (shared device) | 54.1 | 57.8 | 58.1 | 57.5 | 58.6 | 53% | 27% | 13% | 7% |
| Effects | Direct2D Readback (shared device) | 47.5 | 49.4 | 48.7 | 51.7 | 52.5 | 52% | 26% | 14% | 7% |
| Effects | WPF (software) | 7.4 | 9.3 | 9.6 | 9.5 | 9.6 | 63% | 33% | 16% | 8% |
| DrawScene | SDM new | 154 | 199 | 198 |  |  | 65% | 32% |  |  |
| DrawScene | GDI+ | 91.1 | 56.3 | 53.6 |  |  | 31% | 15% |  |  |
| DrawScene | Direct2D (per device) | 151 | 124 | 130 |  |  | 41% | 21% |  |  |
| DrawScene | Direct2D Readback (per device) | 139 | 129 | 133 |  |  | 46% | 24% |  |  |
| DrawScene | Direct2D (shared device) | 147 | 164 | 160 |  |  | 56% | 27% |  |  |
| DrawScene | Direct2D Readback (shared device) | 139 | 128 | 132 |  |  | 46% | 24% |  |  |
| LoadResizeSave | SDM new | 23.2 | 36.7 | 37.2 |  |  | 79% | 40% |  |  |
| LoadResizeSave | GDI+ | 8.1 | 8.7 | 8.8 |  |  | 54% | 27% |  |  |
| LoadResizeSave | WIC | 11.4 | 20.4 | 21.4 |  |  | 89% | 47% |  |  |
