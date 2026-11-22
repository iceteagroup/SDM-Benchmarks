# GDI+ vs System.Drawing.Managed native vs System.Drawing.Managed in the browser

Machine: INTEL(R) XEON(R) PLATINUM 8573C, 2 logical cores, Microsoft Windows NT 10.0.26100.0; .NET SDK 11.0.100; gdiplus.dll 10.0.26100.33822 (WinBuild.160101.0800); SDM branch: 42/wasm, commit: c876342.
Browser: headless Chromium, WebAssembly AOT, SIMD on (ProcessorCount=1, OS=Browser, Vector128=True).

Median ms per operation. GDI+ and SDM native: one thread, DOTNET_TieredCompilation=0, fastest median of 3 runs.
GDI+ cannot load SVG (n/a). The metafile case on GDI+ includes taking the reference HDC.

| Case | GDI+ | SDM native | SDM WASM AOT | AOT vs GDI+ |
|---|---:|---:|---:|---:|
| Draw scene 800x600 | 5.4 | 4.1 | 7.5 | 1.4× |
| Draw text (60 lines) | 8.0 | 1.7 | 4.6 | 0.6× |
| Fill 1000 rectangles | 6.5 | 0.8 | 2.0 | 0.3× |
| Encode PNG 2000x1500 | 54 | 47 | 144 | 2.6× |
| Decode PNG 2000x1500 | 41 | 41 | 66 | 1.6× |
| Encode JPEG 2000x1500 | 8.0 | 13 | 44 | 5.5× |
| Decode JPEG 2000x1500 | 35 | 11 | 48 | 1.4× |
| Resize 2000x1500 to 400x300 bicubic | 36 | 9.7 | 31 | 0.8× |
| Rotate 2000x1500 by 30 degrees | 148 | 30 | 79 | 0.5× |
| SVG 2-mandala at 800x600 | n/a | 24 | 64 | n/a |
| SVG 3-dashboard at 800x600 | n/a | 30 | 68 | n/a |
| SVG 4-stress at 800x600 | n/a | 233 | 434 | n/a |
| Metafile record and play | 2.6 | 2.3 | 5.8 | 2.3× |
| **Total of the 10 cases all three ran** | **345** | **161** | **432** | **1.3×** |
