# Output check

Per case: mean absolute difference (0-255, the largest of the R, G, B differences per pixel) / share of pixels differing by more than 32 / by more than 96. SDM vs GDI+ is the scale of ordinary antialiasing differences between two renderers of the same scene. LoadResizeSave compares the last thumbnail (JPEG, different resamplers). Throughput rows are the frame of one worker (case 1--<workload>).

| Suite | Case | Size | SkiaSharp vs SDM |
|---|---|---|---:|
| throughput | 1--datagrid | 1920x1080 | 7.84 / 6.76% / 3.43% |
| throughput | 1--effects | 1920x1080 | 2.02 / 1.99% / 0.69% |
| throughput | 1--opacitylayers | 1920x1080 | 1.90 / 1.46% / 0.37% |
| throughput | 1--windowframe | 1920x1080 | 1.36 / 1.20% / 0.25% |
| throughput | 1--windowframe4k | 3840x2160 | 0.38 / 0.33% / 0.07% |
| throughput | 1--windowframezoom2 | 3840x2160 | 1.11 / 0.98% / 0.38% |
| uiframe | animationtick | 1920x1080 | 1.31 / 1.16% / 0.24% |
| uiframe | datagrid | 1920x1080 | 7.84 / 6.76% / 3.43% |
| uiframe | dirtyregion | 1920x1080 | 1.36 / 1.22% / 0.25% |
| uiframe | effects | 1920x1080 | 2.02 / 1.99% / 0.69% |
| uiframe | opacitylayers | 1920x1080 | 1.90 / 1.46% / 0.37% |
| uiframe | windowframe-1080p | 1920x1080 | 1.36 / 1.20% / 0.25% |
| uiframe | windowframe-4k | 3840x2160 | 0.38 / 0.33% / 0.07% |
| uiframe | windowframezoom-1-25 | 2400x1350 | 1.23 / 1.05% / 0.26% |
| uiframe | windowframezoom-1-5 | 2880x1620 | 1.23 / 1.13% / 0.35% |
| uiframe | windowframezoom-2-0 | 3840x2160 | 1.11 / 0.98% / 0.38% |
