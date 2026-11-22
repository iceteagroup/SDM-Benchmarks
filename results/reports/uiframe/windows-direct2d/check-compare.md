# Output check

Per case: mean absolute difference (0-255, the largest of the R, G, B differences per pixel) / share of pixels differing by more than 32 / by more than 96. SDM vs GDI+ is the scale of ordinary antialiasing differences between two renderers of the same scene. LoadResizeSave compares the last thumbnail (JPEG, different resamplers). Throughput rows are the frame of one worker (case 1--<workload>).

| Suite | Case | Size | Direct2D vs SDM | Direct2D shared vs per device | Direct2D vs GDI+ | SDM vs GDI+ |
|---|---|---|---:|---:|---:|---:|
| drawshapes | drawbeziers | 800x600 | 16.03 / 16.45% / 6.22% |  | 3.42 / 2.19% / 0.17% | 13.91 / 15.14% / 4.87% |
| drawshapes | drawpolygon | 800x600 | 4.05 / 4.23% / 1.63% |  | 0.71 / 0.32% / 0.00% | 3.38 / 3.81% / 1.19% |
| drawshapes | ellipsestresstest | 800x600 | 0.32 / 0.00% / 0.00% |  | 0.39 / 0.00% / 0.00% | 0.19 / 0.00% / 0.00% |
| drawshapes | fillpathgradientbrush | Direct2D: not applicable |  |  |  |  |
| drawshapes | fillrectangle | 800x600 | 0.00 / 0.00% / 0.00% |  | 0.00 / 0.00% / 0.00% | 0.00 / 0.00% / 0.00% |
| drawshapes | fillwithpattern | 800x600 | 21.67 / 27.79% / 0.00% |  | 21.67 / 27.79% / 0.00% | 0.20 / 0.00% / 0.00% |
| drawtext | decorated | 800x600 | 33.33 / 22.03% / 15.90% |  | 40.52 / 26.27% / 17.87% | 29.44 / 22.65% / 15.61% |
| drawtext | outlined | 800x600 | 29.75 / 21.43% / 13.72% |  | 28.21 / 19.76% / 12.74% | 15.66 / 14.85% / 6.43% |
| drawtext | plain | 800x600 | 24.26 / 15.88% / 10.91% |  | 26.52 / 17.70% / 12.32% | 19.86 / 15.23% / 9.71% |
| drawtext | repeatedglyphs | 800x600 | 27.92 / 19.45% / 12.35% |  | 33.50 / 22.27% / 15.89% | 29.63 / 22.01% / 14.78% |
| fillpolygon | all-states | 7200x4800 | 0.03 / 0.01% / 0.00% |  | 0.04 / 0.02% / 0.00% | 0.01 / 0.00% / 0.00% |
| fillpolygon | mississippi | 1000x1000 | 0.04 / 0.01% / 0.00% |  | 0.06 / 0.02% / 0.00% | 0.02 / 0.00% / 0.00% |
| fillpolygon | utah | 1000x1000 | 0.07 / 0.08% / 0.00% |  | 0.07 / 0.08% / 0.00% | 0.00 / 0.00% / 0.00% |
| loadresizesave | - | 150x107 | 1.19 / 0.00% / 0.00% |  | 2.55 / 0.02% / 0.00% | 2.62 / 0.02% / 0.00% |
| maprender | - | 2000x1500 | 5.07 / 4.94% / 2.13% |  | 0.98 / 0.56% / 0.00% | 4.22 / 4.52% / 1.58% |
| throughput | 1--datagrid | 1920x1080 | 7.71 / 6.71% / 3.49% | 0.00 / 0.00% / 0.00% | 7.06 / 6.54% / 3.01% | 7.57 / 7.42% / 3.06% |
| throughput | 1--effects | 1920x1080 | 2.05 / 2.01% / 0.71% | 0.00 / 0.00% / 0.00% | 1.47 / 1.28% / 0.59% | 1.87 / 2.08% / 0.60% |
| throughput | 1--opacitylayers | 1920x1080 | 1.32 / 1.44% / 0.37% | 0.00 / 0.00% / 0.00% | 1.15 / 0.94% / 0.34% | 1.11 / 1.31% / 0.18% |
| throughput | 1--windowframe | 1920x1080 | 1.37 / 1.22% / 0.26% | 0.00 / 0.00% / 0.00% | 0.93 / 1.05% / 0.21% | 1.26 / 1.28% / 0.13% |
| throughput | 1--windowframe4k | 3840x2160 | 0.39 / 0.33% / 0.07% | 0.00 / 0.00% / 0.00% | 0.26 / 0.29% / 0.06% | 0.36 / 0.35% / 0.03% |
| throughput | 1--windowframezoom2 | 3840x2160 | 1.21 / 1.10% / 0.42% | 0.00 / 0.00% / 0.00% | 1.05 / 1.06% / 0.45% | 0.69 / 0.71% / 0.07% |
| uiframe | animationtick | 1920x1080 | 1.34 / 1.19% / 0.25% |  | 0.90 / 1.02% / 0.20% | 1.23 / 1.25% / 0.12% |
| uiframe | datagrid | 1920x1080 | 7.71 / 6.71% / 3.49% |  | 7.06 / 6.54% / 3.01% | 7.57 / 7.42% / 3.06% |
| uiframe | dirtyregion | 1920x1080 | 1.37 / 1.23% / 0.26% |  | 0.93 / 1.05% / 0.21% | 1.26 / 1.29% / 0.13% |
| uiframe | effects | 1920x1080 | 2.05 / 2.01% / 0.71% |  | 1.47 / 1.28% / 0.59% | 1.87 / 2.08% / 0.60% |
| uiframe | opacitylayers | 1920x1080 | 1.32 / 1.44% / 0.37% |  | 1.15 / 0.94% / 0.34% | 1.11 / 1.31% / 0.18% |
| uiframe | windowframe-1080p | 1920x1080 | 1.37 / 1.22% / 0.26% |  | 0.93 / 1.05% / 0.21% | 1.26 / 1.28% / 0.13% |
| uiframe | windowframe-4k | 3840x2160 | 0.39 / 0.33% / 0.07% |  | 0.26 / 0.29% / 0.06% | 0.36 / 0.35% / 0.03% |
| uiframe | windowframezoom-1-25 | 2400x1350 | 1.26 / 1.11% / 0.28% |  | 0.97 / 0.94% / 0.27% | 0.93 / 0.92% / 0.09% |
| uiframe | windowframezoom-1-5 | 2880x1620 | 1.20 / 1.12% / 0.30% |  | 1.20 / 1.09% / 0.39% | 1.11 / 1.07% / 0.22% |
| uiframe | windowframezoom-2-0 | 3840x2160 | 1.21 / 1.10% / 0.42% |  | 1.05 / 1.06% / 0.45% | 0.69 / 0.71% / 0.07% |
