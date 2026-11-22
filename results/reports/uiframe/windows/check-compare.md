# Output check

Per case: mean absolute difference (0-255, the largest of the R, G, B differences per pixel) / share of pixels differing by more than 32 / by more than 96. SDM vs GDI+ is the scale of ordinary antialiasing differences between two renderers of the same scene. LoadResizeSave compares the last thumbnail (JPEG, different resamplers). Throughput rows are the frame of one worker (case 1--<workload>).

| Suite | Case | Size | SkiaSharp vs SDM | SDM vs GDI+ |
|---|---|---|---:|---:|
| throughput | 1--datagrid | 1920x1080 | 7.84 / 6.57% / 3.55% | 7.57 / 7.42% / 3.06% |
| throughput | 1--effects | 1920x1080 | 2.02 / 1.97% / 0.71% | 1.87 / 2.08% / 0.60% |
| throughput | 1--opacitylayers | 1920x1080 | 2.28 / 1.45% / 0.35% | 1.11 / 1.31% / 0.18% |
| throughput | 1--windowframe | 1920x1080 | 1.38 / 1.18% / 0.27% | 1.26 / 1.28% / 0.13% |
| throughput | 1--windowframe4k | 3840x2160 | 0.40 / 0.32% / 0.07% | 0.36 / 0.35% / 0.03% |
| throughput | 1--windowframezoom2 | 3840x2160 | 1.10 / 0.99% / 0.35% | 0.69 / 0.71% / 0.07% |
| uiframe | animationtick | 1920x1080 | 1.34 / 1.15% / 0.25% | 1.23 / 1.25% / 0.12% |
| uiframe | datagrid | 1920x1080 | 7.84 / 6.57% / 3.55% | 7.57 / 7.42% / 3.06% |
| uiframe | dirtyregion | 1920x1080 | 1.38 / 1.19% / 0.27% | 1.26 / 1.29% / 0.13% |
| uiframe | effects | 1920x1080 | 2.02 / 1.97% / 0.71% | 1.87 / 2.08% / 0.60% |
| uiframe | opacitylayers | 1920x1080 | 2.28 / 1.45% / 0.35% | 1.11 / 1.31% / 0.18% |
| uiframe | windowframe-1080p | 1920x1080 | 1.38 / 1.18% / 0.27% | 1.26 / 1.28% / 0.13% |
| uiframe | windowframe-4k | 3840x2160 | 0.40 / 0.32% / 0.07% | 0.36 / 0.35% / 0.03% |
| uiframe | windowframezoom-1-25 | 2400x1350 | 1.26 / 1.12% / 0.26% | 0.93 / 0.92% / 0.09% |
| uiframe | windowframezoom-1-5 | 2880x1620 | 1.21 / 1.15% / 0.29% | 1.11 / 1.07% / 0.22% |
| uiframe | windowframezoom-2-0 | 3840x2160 | 1.10 / 0.99% / 0.35% | 0.69 / 0.71% / 0.07% |
