# Output check

Per case: mean absolute difference (0-255, the largest of the R, G, B differences per pixel) / share of pixels differing by more than 32 / by more than 96. SDM vs GDI+ is the scale of ordinary antialiasing differences between two renderers of the same scene. LoadResizeSave compares the last thumbnail (JPEG, different resamplers). Throughput rows are the frame of one worker (case 1--<workload>).

| Suite | Case | Size | SkiaSharp vs SDM |
|---|---|---|---:|
| throughput | 1--datagrid | 1920x1080 | 7.59 / 7.09% / 3.22% |
| throughput | 1--effects | 1920x1080 | 2.07 / 2.10% / 0.72% |
| throughput | 1--opacitylayers | 1920x1080 | 2.31 / 1.53% / 0.37% |
| throughput | 1--windowframe | 1920x1080 | 1.41 / 1.29% / 0.22% |
| throughput | 1--windowframe4k | 3840x2160 | 0.41 / 0.35% / 0.06% |
| throughput | 1--windowframezoom2 | 3840x2160 | 1.19 / 1.05% / 0.39% |
| uiframe | animationtick | 1920x1080 | 1.36 / 1.23% / 0.20% |
| uiframe | datagrid | 1920x1080 | 7.59 / 7.09% / 3.22% |
| uiframe | dirtyregion | 1920x1080 | 1.42 / 1.30% / 0.22% |
| uiframe | effects | 1920x1080 | 2.07 / 2.10% / 0.72% |
| uiframe | opacitylayers | 1920x1080 | 2.31 / 1.53% / 0.37% |
| uiframe | windowframe-1080p | 1920x1080 | 1.41 / 1.29% / 0.22% |
| uiframe | windowframe-4k | 3840x2160 | 0.41 / 0.35% / 0.06% |
| uiframe | windowframezoom-1-25 | 2400x1350 | 1.30 / 1.17% / 0.27% |
| uiframe | windowframezoom-1-5 | 2880x1620 | 1.25 / 1.12% / 0.31% |
| uiframe | windowframezoom-2-0 | 3840x2160 | 1.19 / 1.05% / 0.39% |
