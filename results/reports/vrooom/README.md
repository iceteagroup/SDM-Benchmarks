<p align="center">
<a href="https://systemdrawing-nt.org"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../docs/images/banner/vrooom-dark.svg"><img src="../../../docs/images/banner/vrooom-light.svg" alt="SDM is faster than SkiaSharp on VROOOM, Google's Vulkan driver for the CPU, in 68 of 69 tests, measured December 26, 2026." width="100%"></picture></a>
<br>
<a href="https://systemdrawing-nt.org/doom"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../docs/images/banner/doom-dark.svg"><img src="../../../docs/images/banner/doom-light.svg" alt="Doom" width="25%"></picture></a><a href="https://systemdrawing-nt.org/performance"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../docs/images/banner/performance-dark.svg"><img src="../../../docs/images/banner/performance-light.svg" alt="Performance" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/examples/svg/"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../docs/images/banner/examples-dark.svg"><img src="../../../docs/images/banner/examples-light.svg" alt="Examples" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../docs/images/banner/docs-dark.svg"><img src="../../../docs/images/banner/docs-light.svg" alt="Docs" width="25%"></picture></a>
</p>

# SDM and VROOOM

[VROOOM](https://github.com/google/vrooom) is Google's Vulkan 1.4 driver that runs on the CPU. It is a driver, not a
drawing library, so SkiaSharp draws through it here, next to System.Drawing.Managed (SDM), SkiaSharp's own CPU renderer
and SkiaSharp on llvmpipe, Mesa's software Vulkan driver. No GPU is involved.

| Time per operation | SDM | SkiaSharp on VROOOM | SkiaSharp on llvmpipe | SkiaSharp on the CPU |
|---|--:|--:|--:|--:|
| Application window, 1080p | **5.4 ms** | 12.1 ms | 12.1 ms | 22.9 ms |
| Application window, 4K | **13.2 ms** | 24.8 ms | 28.5 ms | 78.4 ms |
| Page of text | **0.4 ms** | 2.7 ms | 1.7 ms | 2.2 ms |
| Map | **23.2 ms** | 115 ms | 111 ms | 85.7 ms |
| Gaussian blur, 4K | **22.6 ms** | 83.7 ms | 57.3 ms | 75.1 ms |
| Rotate, 4K | 70.7 ms | 235 ms | **65.1 ms** | 433 ms |

- **SDM is faster than SkiaSharp on VROOOM in 68 of 69 tests.** VROOOM wins the rotation of a smaller photo (14.5 ms
  against 20.2 ms), as long as the picture is not copied back into memory (31.2 ms with the copy).
- **VROOOM is slower than llvmpipe in 28 of the 36 single drawings**, most of all when it enlarges or rotates large
  images.
- **The pictures are practically the same** on VROOOM and llvmpipe.

The times of the two drivers leave out the copy of the pixels into memory; the [full report](linux-x64/report.md) has
both. Measured on December 26, 2026 with SDM 4.2.1-beta.12, SkiaSharp 4.154.0 and VROOOM commit 1115a79 on a shared cloud
machine (Linux x64, 4 threads), where times vary by up to 44 % between runs. VROOOM is new and changes daily.
