<p align="center">
<a href="https://systemdrawing-nt.org"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/gpu-spike-dark.svg"><img src="../docs/images/banner/gpu-spike-light.svg" alt="SDM, now on the GPU: blur, shadow, resize and rotation, with the released package IceTeaGroup.SystemDrawing-NT.Gpu." width="100%"></picture></a>
<br>
<a href="https://systemdrawing-nt.org/doom"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/doom-dark.svg"><img src="../docs/images/banner/doom-light.svg" alt="Doom" width="25%"></picture></a><a href="https://systemdrawing-nt.org/performance"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/performance-dark.svg"><img src="../docs/images/banner/performance-light.svg" alt="Performance" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/examples/svg/"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/examples-dark.svg"><img src="../docs/images/banner/examples-light.svg" alt="Examples" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/"><picture><source media="(prefers-color-scheme: dark)" srcset="../docs/images/banner/docs-dark.svg"><img src="../docs/images/banner/docs-light.svg" alt="Docs" width="25%"></picture></a>
</p>

# SDM on the GPU

GPU acceleration for SDM is released: the NuGet package
[IceTeaGroup.SystemDrawing-NT.Gpu](https://www.nuget.org/packages/IceTeaGroup.SystemDrawing-NT.Gpu) runs large blurs,
shadows, resizes and rotations on the GPU where that is faster than the CPU. Its
[README](https://github.com/iceteagroup/System.Drawing.Managed/blob/main/Gpu/README.md) shows how to turn it on, and the
[Windows report](../results/reports/progpu/windows-gpu/report.md) has its benchmark results.

This folder holds the measuring program from before the release. It does not use the package. It answers one question per
operation: is a GPU at least twice as fast as SDM's own CPU path, from the public call to pixels the CPU can read? It
loads [wgpu-native](https://github.com/gfx-rs/wgpu-native) v29.0.1.1 (MIT or Apache-2.0) through P/Invoke and runs WGSL
compute shaders on Direct3D 12 (Vulkan and Metal also start).

```powershell
powershell -ExecutionPolicy Bypass -File tools\run-gpu-spike.ps1
```

The script downloads wgpu-native (checked by SHA-256), builds, compares the pixels of both paths, then measures. The
report goes to `out/gpu-spike/`: `meta.txt`, `check.md`, `bench.md` and every sample in `samples.csv`. Nothing else should run
on the machine.

## What is measured

- **CPU**: the SDM call (`ImageEffects.GaussianBlur`, `ImageEffects.DropShadow`, `Graphics.DrawImage`) of the DLL in `lib/`,
  which draws large images on several threads.
- **GPU**: the same result on the same bitmap: upload, shader, waiting, readback and, for `DropShadow` and `DrawImage`, the
  shape, the edges, the clip and the blending on the CPU. Buffers and pipelines are kept between calls; the first call and
  the device creation are reported separately.
- **1:1 draws and opacity layers**: only the two copies on the GPU side. When those alone take longer than the CPU draw, no
  shader can win.
- Medians of alternating batches with one request, then throughput and 95th percentile latency with four at once.
- **Pass**: at least 2x with one request and at most one level of difference per channel. Results of a software driver
  (WARP, llvmpipe) check the pixels only.

## Shaders

Written from SDM's own algorithms (`GaussianBlur.cs`, `BlurPlan.cs`, `ImageSampler.cs`), not from another renderer.

- `blur.wgsl`, `blur-alpha.wgsl`: the three box blurs in integers, all in one sweep per axis.
- `scale-columns.wgsl`, `scale-rows.wgsl`: unrotated bicubic resampling with the weights computed on the CPU.
- `rotate.wgsl`: rotated bicubic and bilinear resampling.

Not covered (this program throws; the released package uses the CPU): blur radii below 2 and above about 136, reductions of 8
times or more, wrap modes and colour matrices.
