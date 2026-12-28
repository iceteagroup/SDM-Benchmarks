# Repeated cases

Mean of each run, in ms. **The report uses the median of the three runs, for every library.** Run 1 is the main run; run 3 had the engines in reverse order.

A case was repeated on all engines when, in run 1:

- SDM and SkiaSharp on the CPU were close (SDM/SkiaSharp 0.92 to 1.09), or
- one of those two had a standard error above 3%, or SDM GPU or SkiaSharp GPU one above 5%, or
- it belongs to Processing or LargeImages, which were unstable in an earlier round.

That is 38 cases. Spread = slowest run / fastest run - 1.

## UiFrame

| Case | Library | Run 1 | Run 2 | Run 3 | Median | Spread |
|---|---|---:|---:|---:|---:|---:|
| AnimationTick | SDM new | 1.53 | 1.547 | 1.664 | 1.547 | 9% |
| AnimationTick | SkiaSharp | 2.867 | 2.878 | 3.106 | 2.878 | 8% |
| AnimationTick | SDM GPU | 1.535 | 1.538 | 1.659 | 1.538 | 8% |
| AnimationTick | SkiaSharp GPU | 2.018 | 1.791 | 1.188 | 1.791 | 70% |
| AnimationTick | SkiaSharp GPU Readback | 2.51 | 2.589 | 2.22 | 2.51 | 17% |
| AnimationTick | ProGPU | 7.863 | 7.3 | 7.398 | 7.398 | 8% |
| AnimationTick | ProGPU Readback | 16.61 | 15.8 | 17.27 | 16.61 | 9% |
| DataGrid | SDM new | 1.562 | 1.557 | 1.715 | 1.562 | 10% |
| DataGrid | SkiaSharp | 1.462 | 1.465 | 1.589 | 1.465 | 9% |
| DataGrid | SDM GPU | 1.551 | 1.565 | 2.05 | 1.565 | 32% |
| DataGrid | SkiaSharp GPU | 2.959 | 2.894 | 1.8 | 2.894 | 64% |
| DataGrid | SkiaSharp GPU Readback | 2.999 | 3 | 3.208 | 3 | 7% |
| DataGrid | ProGPU | 5.928 | 6.093 | 6.464 | 6.093 | 9% |
| DataGrid | ProGPU Readback | 13.02 | 13.12 | 15.22 | 13.12 | 17% |
| DirtyRegion | SDM new | 0.1012 | 0.1002 | 0.1066 | 0.1012 | 6% |
| DirtyRegion | SkiaSharp | 0.09367 | 0.09351 | 0.1009 | 0.09367 | 8% |
| DirtyRegion | SDM GPU | 0.09834 | 0.09971 | 0.1108 | 0.09971 | 13% |
| DirtyRegion | SkiaSharp GPU | 0.7449 | 0.6396 | 0.3347 | 0.6396 | 123% |
| DirtyRegion | SkiaSharp GPU Readback | 1.312 | 1.297 | 1.495 | 1.312 | 15% |
| DirtyRegion | ProGPU | 2.027 | 1.993 | 1.946 | 1.993 | 4% |
| DirtyRegion | ProGPU Readback | 8.715 | 8.489 | 9.093 | 8.715 | 7% |
| Effects | SDM new | 2.652 | 2.669 | 3.224 | 2.669 | 22% |
| Effects | SkiaSharp | 13.93 | 13.93 | 15.03 | 13.93 | 8% |
| Effects | SDM GPU | 2.658 | 2.663 | 3.32 | 2.663 | 25% |
| Effects | SkiaSharp GPU | 2.926 | 3.25 | 1.725 | 2.926 | 88% |
| Effects | SkiaSharp GPU Readback | 3.761 | 3.841 | 2.709 | 3.761 | 42% |
| Effects | ProGPU | 36.48 | 36.37 | 39.28 | 36.48 | 8% |
| Effects | ProGPU Readback | 46.6 | 46.5 | 49.94 | 46.6 | 7% |
| OpacityLayers | SDM new | 4.66 | 4.662 | 5.167 | 4.662 | 11% |
| OpacityLayers | SkiaSharp | 5.417 | 5.5 | 5.887 | 5.5 | 9% |
| OpacityLayers | SDM GPU | 4.554 | 4.548 | 5.091 | 4.554 | 12% |
| OpacityLayers | SkiaSharp GPU | 6.273 | 6.342 | 3.682 | 6.273 | 72% |
| OpacityLayers | SkiaSharp GPU Readback | 6.019 | 7.285 | 4.495 | 6.019 | 62% |
| OpacityLayers | ProGPU | 38.13 | 38.08 | 38.68 | 38.13 | 2% |
| OpacityLayers | ProGPU Readback | 44.84 | 44.93 | 45.92 | 44.93 | 2% |

## JpegEncode

| Case | Library | Run 1 | Run 2 | Run 3 | Median | Spread |
|---|---|---:|---:|---:|---:|---:|
| Image=adobergb-icc.jpg, Quality=75 | SDM new | 6.692 | 6.704 | 6.821 | 6.704 | 2% |
| Image=adobergb-icc.jpg, Quality=75 | SkiaSharp | 6.402 | 6.506 | 6.394 | 6.402 | 2% |
| Image=adobergb-icc.jpg, Quality=75 | ProGPU | 24.24 | 24.32 | 25.98 | 24.32 | 7% |
| Image=adobergb-icc.jpg, Quality=90 | SDM new | 7.679 | 7.657 | 7.844 | 7.679 | 2% |
| Image=adobergb-icc.jpg, Quality=90 | SkiaSharp | 7.958 | 8.077 | 8.102 | 8.077 | 2% |
| Image=adobergb-icc.jpg, Quality=90 | ProGPU | 26.89 | 26.96 | 28.81 | 26.96 | 7% |
| Image=cmyk.jpg, Quality=75 | SDM new | 7.421 | 7.53 | 7.579 | 7.53 | 2% |
| Image=cmyk.jpg, Quality=75 | SkiaSharp | 7.887 | 7.984 | 7.919 | 7.919 | 1% |
| Image=cmyk.jpg, Quality=75 | ProGPU | 29.19 | 28.72 | 29.25 | 29.19 | 2% |
| Image=large-badrst-progressive.jpg, Quality=75 | SDM new | 43.26 | 43.1 | 43.57 | 43.26 | 1% |
| Image=large-badrst-progressive.jpg, Quality=75 | SkiaSharp | 43.99 | 44.27 | 43.93 | 43.99 | 1% |
| Image=large-badrst-progressive.jpg, Quality=75 | ProGPU | 168.8 | 169.3 | 172.3 | 169.3 | 2% |
| Image=large.jpg, Quality=75 | SDM new | 83.5 | 83.85 | 84.47 | 83.85 | 1% |
| Image=large.jpg, Quality=75 | SkiaSharp | 79.69 | 80.28 | 79.61 | 79.69 | 1% |
| Image=large.jpg, Quality=75 | ProGPU | 322.3 | 320.7 | 323.3 | 322.3 | 1% |
| Image=mid-420-exif.jpg, Quality=75 | SDM new | 10.47 | 10.59 | 11.21 | 10.59 | 7% |
| Image=mid-420-exif.jpg, Quality=75 | SkiaSharp | 10.49 | 10.51 | 10.17 | 10.49 | 3% |
| Image=mid-420-exif.jpg, Quality=75 | ProGPU | 41.05 | 40.37 | 41.13 | 41.05 | 2% |
| Image=mid-420-exif.jpg, Quality=90 | SDM new | 12.4 | 12.46 | 13.07 | 12.46 | 5% |
| Image=mid-420-exif.jpg, Quality=90 | SkiaSharp | 12.99 | 12.98 | 12.96 | 12.98 | 0% |
| Image=mid-420-exif.jpg, Quality=90 | ProGPU | 45.98 | 45.26 | 45.81 | 45.81 | 2% |
| Image=small-444.jpg, Quality=75 | SDM new | 1.447 | 1.62 | 1.617 | 1.617 | 12% |
| Image=small-444.jpg, Quality=75 | SkiaSharp | 1.524 | 1.525 | 1.524 | 1.524 | 0% |
| Image=small-444.jpg, Quality=75 | ProGPU | 5.412 | 5.317 | 5.396 | 5.396 | 2% |
| Image=ycck.jpg, Quality=75 | SDM new | 6.495 | 7.51 | 7.387 | 7.387 | 16% |
| Image=ycck.jpg, Quality=75 | SkiaSharp | 6.441 | 6.573 | 6.613 | 6.573 | 3% |
| Image=ycck.jpg, Quality=75 | ProGPU | 26.09 | 25.62 | 25.95 | 25.95 | 2% |
| Image=ycck.jpg, Quality=90 | SDM new | 7.629 | 7.824 | 7.687 | 7.687 | 3% |
| Image=ycck.jpg, Quality=90 | SkiaSharp | 8.091 | 8.246 | 8.095 | 8.095 | 2% |
| Image=ycck.jpg, Quality=90 | ProGPU | 28.48 | 29.01 | 28.92 | 28.92 | 2% |

## Throughput

| Case | Library | Run 1 | Run 2 | Run 3 | Median | Spread |
|---|---|---:|---:|---:|---:|---:|
| Workers=1, Workload=DataGrid | SDM new | 1.557 | 1.579 | 1.586 | 1.579 | 2% |
| Workers=1, Workload=DataGrid | SkiaSharp | 1.485 | 1.483 | 1.5 | 1.485 | 1% |
| Workers=1, Workload=DataGrid | SDM GPU | 1.584 | 1.581 | 1.558 | 1.581 | 2% |
| Workers=1, Workload=DataGrid | SkiaSharp GPU | 2.441 | 1.961 | 1.994 | 1.994 | 24% |
| Workers=1, Workload=DataGrid | SkiaSharp GPU Readback | 3.052 | 3.047 | 2.999 | 3.047 | 2% |
| Workers=1, Workload=DataGrid | ProGPU | 6.324 | 6.317 | 6.006 | 6.317 | 5% |
| Workers=1, Workload=DataGrid | ProGPU Readback | 13.22 | 13.11 | 13.14 | 13.14 | 1% |
| Workers=1, Workload=DrawScene | SDM new | 1.953 | 1.91 | 1.922 | 1.922 | 2% |
| Workers=1, Workload=DrawScene | SkiaSharp | 2.985 | 2.964 | 3.019 | 2.985 | 2% |
| Workers=1, Workload=DrawScene | SDM GPU | 1.996 | 1.934 | 1.902 | 1.934 | 5% |
| Workers=1, Workload=DrawScene | SkiaSharp GPU | 2.216 | 2.098 | 2.359 | 2.216 | 12% |
| Workers=1, Workload=DrawScene | SkiaSharp GPU Readback | 2.54 | 2.703 | 2.564 | 2.564 | 6% |
| Workers=1, Workload=DrawScene | ProGPU | 3.927 | 4.051 | 3.875 | 3.927 | 5% |
| Workers=1, Workload=DrawScene | ProGPU Readback | 3.997 | 3.815 | 3.812 | 3.815 | 5% |
| Workers=1, Workload=Effects | SDM new | 2.794 | 2.75 | 2.739 | 2.75 | 2% |
| Workers=1, Workload=Effects | SkiaSharp | 13.94 | 13.93 | 14.44 | 13.94 | 4% |
| Workers=1, Workload=Effects | SDM GPU | 2.786 | 2.74 | 2.725 | 2.74 | 2% |
| Workers=1, Workload=Effects | SkiaSharp GPU | 3.128 | 2.436 | 3.221 | 3.128 | 32% |
| Workers=1, Workload=Effects | SkiaSharp GPU Readback | 3.941 | 2.721 | 3.135 | 3.135 | 45% |
| Workers=1, Workload=Effects | ProGPU | 37.15 | 36.63 | 37.99 | 37.15 | 4% |
| Workers=1, Workload=Effects | ProGPU Readback | 47.18 | 46.62 | 47.95 | 47.18 | 3% |
| Workers=1, Workload=LoadResizeSave | SDM new | 24.92 | 24.05 | 24.03 | 24.05 | 4% |
| Workers=1, Workload=LoadResizeSave | SkiaSharp | 26.08 | 25.96 | 26.23 | 26.08 | 1% |
| Workers=1, Workload=LoadResizeSave | SDM GPU | 24.16 | 24.08 | 24.49 | 24.16 | 2% |
| Workers=1, Workload=LoadResizeSave | ProGPU | 114.4 | 114.8 | 114.4 | 114.4 | 0% |
| Workers=1, Workload=LoadResizeSave | ProGPU Readback | 117.1 | 115.5 | 114.7 | 115.5 | 2% |
| Workers=2, Workload=Effects | SDM new | 4.352 | 4.559 | 4.336 | 4.352 | 5% |
| Workers=2, Workload=Effects | SkiaSharp | 15.41 | 15.36 | 15.37 | 15.37 | 0% |
| Workers=2, Workload=Effects | SDM GPU | 4.432 | 4.298 | 4.3 | 4.3 | 3% |
| Workers=2, Workload=Effects | SkiaSharp GPU | 4.957 | 5.351 | 5.232 | 5.232 | 8% |
| Workers=2, Workload=Effects | SkiaSharp GPU Readback | 5.167 | 5.151 | 5.131 | 5.151 | 1% |
| Workers=2, Workload=Effects | ProGPU | 44.43 | 44.12 | 44.22 | 44.22 | 1% |
| Workers=2, Workload=Effects | ProGPU Readback | 53.03 | 52.33 | 52.32 | 52.33 | 1% |
| Workers=8, Workload=OpacityLayers | SDM new | 15.7 | 15.72 | 15.67 | 15.7 | 0% |
| Workers=8, Workload=OpacityLayers | SkiaSharp | 19.36 | 18.04 | 18.22 | 18.22 | 7% |
| Workers=8, Workload=OpacityLayers | SDM GPU | 16.53 | 15.49 | 15.61 | 15.61 | 7% |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU | 24.35 | 24.72 | 21.51 | 24.35 | 15% |
| Workers=8, Workload=OpacityLayers | SkiaSharp GPU Readback | 26.25 | 26.02 | 24.97 | 26.02 | 5% |
| Workers=8, Workload=OpacityLayers | ProGPU | 267.7 | 275.8 | 263.4 | 267.7 | 5% |
| Workers=8, Workload=OpacityLayers | ProGPU Readback | 261.2 | 267.2 | 269.6 | 267.2 | 3% |
| Workers=16, Workload=OpacityLayers | SDM new | 30.2 | 30 | 30.07 | 30.07 | 1% |
| Workers=16, Workload=OpacityLayers | SkiaSharp | 40.6 | 37.6 | 37.21 | 37.6 | 9% |
| Workers=16, Workload=OpacityLayers | SDM GPU | 31.76 | 30.42 | 30.39 | 30.42 | 5% |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU | 49.63 | 51.33 | 51.82 | 51.33 | 4% |
| Workers=16, Workload=OpacityLayers | SkiaSharp GPU Readback | 56.74 | 55.78 | 56.03 | 56.03 | 2% |
| Workers=16, Workload=OpacityLayers | ProGPU | 526.8 | 539.3 | 542.7 | 539.3 | 3% |
| Workers=16, Workload=OpacityLayers | ProGPU Readback | 515.3 | 532.8 | 529.8 | 529.8 | 3% |

## LargeImages

| Case | Library | Run 1 | Run 2 | Run 3 | Median | Spread |
|---|---|---:|---:|---:|---:|---:|
| Enlarge-1080p | SDM new | 2.937 | 2.934 | 2.922 | 2.934 | 1% |
| Enlarge-1080p | SkiaSharp | 31.2 | 31.48 | 31.24 | 31.24 | 1% |
| Enlarge-1080p | SDM GPU | 2.902 | 2.906 | 2.893 | 2.902 | 0% |
| Enlarge-1080p | SkiaSharp GPU | 1.423 | 1.465 | 1.434 | 1.434 | 3% |
| Enlarge-1080p | SkiaSharp GPU Readback | 3.031 | 3.048 | 3.107 | 3.048 | 3% |
| Enlarge-1080p | ProGPU | 7.988 | 7.973 | 7.13 | 7.973 | 12% |
| Enlarge-1080p | ProGPU Readback | 16.21 | 16.14 | 15.89 | 16.14 | 2% |
| Enlarge-4K | SDM new | 10.78 | 10.43 | 10.48 | 10.48 | 3% |
| Enlarge-4K | SkiaSharp | 125.2 | 126.9 | 127.1 | 126.9 | 2% |
| Enlarge-4K | SDM GPU | 10.72 | 12.62 | 10.58 | 10.72 | 19% |
| Enlarge-4K | SkiaSharp GPU | 2.801 | 3.382 | 3.811 | 3.382 | 36% |
| Enlarge-4K | SkiaSharp GPU Readback | 8.412 | 8.158 | 8.258 | 8.258 | 3% |
| Enlarge-4K | ProGPU | 25.87 | 26.06 | 25.9 | 25.9 | 1% |
| Enlarge-4K | ProGPU Readback | 54.28 | 54.38 | 54.49 | 54.38 | 0% |
| Rotate-1080p | SDM new | 8.308 | 8.27 | 8.415 | 8.308 | 2% |
| Rotate-1080p | SkiaSharp | 30.08 | 30.25 | 30.13 | 30.13 | 1% |
| Rotate-1080p | SDM GPU | 8.342 | 8.251 | 8.089 | 8.251 | 3% |
| Rotate-1080p | SkiaSharp GPU | 1.453 | 1.478 | 1.43 | 1.453 | 3% |
| Rotate-1080p | SkiaSharp GPU Readback | 3.036 | 3.145 | 3.066 | 3.066 | 4% |
| Rotate-1080p | ProGPU | 6.808 | 6.94 | 7.31 | 6.94 | 7% |
| Rotate-1080p | ProGPU Readback | 16.02 | 15.9 | 15.74 | 15.9 | 2% |
| Rotate-4K | SDM new | 32.39 | 33.29 | 31.71 | 32.39 | 5% |
| Rotate-4K | SkiaSharp | 121.8 | 122.2 | 121.8 | 121.8 | 0% |
| Rotate-4K | SDM GPU | 21.89 | 22.05 | 22.43 | 22.05 | 2% |
| Rotate-4K | SkiaSharp GPU | 3.199 | 3.649 | 3.884 | 3.649 | 21% |
| Rotate-4K | SkiaSharp GPU Readback | 7.991 | 8.058 | 8.046 | 8.046 | 1% |
| Rotate-4K | ProGPU | 24.63 | 24.66 | 24.59 | 24.63 | 0% |
| Rotate-4K | ProGPU Readback | 53.07 | 52.9 | 53.2 | 53.07 | 1% |
| Blur-1080p | SDM new | 3.804 | 3.975 | 3.773 | 3.804 | 5% |
| Blur-1080p | SkiaSharp | 49.78 | 50 | 49.62 | 49.78 | 1% |
| Blur-1080p | SDM GPU | 3.781 | 4.005 | 3.709 | 3.781 | 8% |
| Blur-1080p | SkiaSharp GPU | 1.414 | 1.198 | 1.54 | 1.414 | 29% |
| Blur-1080p | SkiaSharp GPU Readback | 2.632 | 2.688 | 2.567 | 2.632 | 5% |
| Blur-4K | SDM new | 18.25 | 18.98 | 18.15 | 18.25 | 5% |
| Blur-4K | SkiaSharp | 197.9 | 202 | 200.6 | 200.6 | 2% |
| Blur-4K | SDM GPU | 18.33 | 18.7 | 18.34 | 18.34 | 2% |
| Blur-4K | SkiaSharp GPU | 2.607 | 2.705 | 2.633 | 2.633 | 4% |
| Blur-4K | SkiaSharp GPU Readback | 6.157 | 6.138 | 6.206 | 6.157 | 1% |
| Shadow-1080p | SDM new | 4.901 | 4.991 | 4.891 | 4.901 | 2% |
| Shadow-1080p | SkiaSharp | 44.6 | 44.3 | 43.67 | 44.3 | 2% |
| Shadow-1080p | SDM GPU | 4.946 | 5.04 | 4.924 | 4.946 | 2% |
| Shadow-1080p | SkiaSharp GPU | 1.656 | 1.515 | 1.674 | 1.656 | 11% |
| Shadow-1080p | SkiaSharp GPU Readback | 2.73 | 2.493 | 2.746 | 2.73 | 10% |
| Shadow-4K | SDM new | 21.97 | 22.62 | 22.29 | 22.29 | 3% |
| Shadow-4K | SkiaSharp | 181.5 | 185.3 | 183.5 | 183.5 | 2% |
| Shadow-4K | SDM GPU | 22.21 | 22.75 | 22.29 | 22.29 | 2% |
| Shadow-4K | SkiaSharp GPU | 3.092 | 3.476 | 3.528 | 3.476 | 14% |
| Shadow-4K | SkiaSharp GPU Readback | 6.773 | 6.909 | 6.873 | 6.873 | 2% |

## DrawShapes

| Case | Library | Run 1 | Run 2 | Run 3 | Median | Spread |
|---|---|---:|---:|---:|---:|---:|
| EllipseStressTest | SDM new | 4.282 | 4.284 | 4.249 | 4.282 | 1% |
| EllipseStressTest | SkiaSharp | 6.941 | 6.932 | 6.929 | 6.932 | 0% |
| EllipseStressTest | SkiaSharp GPU | 1.857 | 1.645 | 1.791 | 1.791 | 13% |
| EllipseStressTest | SkiaSharp GPU Readback | 2.314 | 2.466 | 2.385 | 2.385 | 7% |
| EllipseStressTest | ProGPU | 8.285 | 7.611 | 7.225 | 7.611 | 15% |
| EllipseStressTest | ProGPU Readback | 7.236 | 7.211 | 7.179 | 7.211 | 1% |
| FillRectangle | SDM new | 0.4753 | 0.4672 | 0.4667 | 0.4672 | 2% |
| FillRectangle | SkiaSharp | 0.5623 | 0.5527 | 0.5528 | 0.5528 | 2% |
| FillRectangle | SkiaSharp GPU | 2.198 | 2.077 | 2.346 | 2.198 | 13% |
| FillRectangle | SkiaSharp GPU Readback | 2.151 | 2.203 | 2.609 | 2.203 | 21% |
| FillRectangle | ProGPU | 3.154 | 2.704 | 2.675 | 2.704 | 18% |
| FillRectangle | ProGPU Readback | 3.455 | 3.483 | 3.469 | 3.469 | 1% |

## Processing

| Case | Library | Run 1 | Run 2 | Run 3 | Median | Spread |
|---|---|---:|---:|---:|---:|---:|
| Crop | SDM new | 0.07388 | 0.07355 | 0.07358 | 0.07358 | 0% |
| Crop | SkiaSharp | 0.2504 | 0.2536 | 0.2535 | 0.2535 | 1% |
| Crop | SDM GPU | 0.07363 | 0.07371 | 0.07401 | 0.07371 | 1% |
| Crop | SkiaSharp GPU | 0.3117 | 0.5056 | 0.5515 | 0.5056 | 77% |
| Crop | SkiaSharp GPU Readback | 0.9949 | 1.241 | 0.6319 | 0.9949 | 96% |
| Crop | ProGPU | 7.9 | 7.889 | 7.863 | 7.889 | 0% |
| Crop | ProGPU Readback | 8.062 | 8.006 | 8.13 | 8.062 | 2% |
| Crop | Magick | 2.953 | 2.907 | 2.909 | 2.909 | 2% |
| Crop | NetVips | 0.1968 | 0.2004 | 0.1987 | 0.1987 | 2% |
| Resize | SDM new | 1.996 | 1.965 | 1.964 | 1.965 | 2% |
| Resize | SkiaSharp | 2.552 | 2.565 | 2.55 | 2.552 | 1% |
| Resize | SDM GPU | 2.54 | 2.219 | 2.232 | 2.232 | 14% |
| Resize | SkiaSharp GPU | 0.7629 | 0.6504 | 0.7291 | 0.7291 | 17% |
| Resize | SkiaSharp GPU Readback | 1.202 | 1.235 | 1.125 | 1.202 | 10% |
| Resize | ProGPU | 3.933 | 4.039 | 3.973 | 3.973 | 3% |
| Resize | ProGPU Readback | 2.206 | 2.255 | 2.209 | 2.209 | 2% |
| Resize | Magick | 33.12 | 33.22 | 34.37 | 33.22 | 4% |
| Resize | NetVips | 5.513 | 5.606 | 5.608 | 5.606 | 2% |
| Rotate | SDM new | 3.987 | 4.066 | 3.948 | 3.987 | 3% |
| Rotate | SkiaSharp | 8.835 | 9.002 | 8.892 | 8.892 | 2% |
| Rotate | SDM GPU | 3.98 | 4.038 | 3.984 | 3.984 | 1% |
| Rotate | SkiaSharp GPU | 0.8627 | 0.8558 | 0.8463 | 0.8558 | 2% |
| Rotate | SkiaSharp GPU Readback | 3.774 | 3.765 | 3.727 | 3.765 | 1% |
| Rotate | ProGPU | 8.695 | 8.846 | 8.733 | 8.733 | 2% |
| Rotate | ProGPU Readback | 28.88 | 29.44 | 29.08 | 29.08 | 2% |
| Rotate | Magick | 583 | 594 | 588.6 | 588.6 | 2% |
| Rotate | NetVips | 28.03 | 28.15 | 28.17 | 28.15 | 1% |
| Skew | SDM new | 3.317 | 3.39 | 3.317 | 3.317 | 2% |
| Skew | SkiaSharp | 7.473 | 7.634 | 7.57 | 7.57 | 2% |
| Skew | SDM GPU | 3.328 | 3.371 | 3.389 | 3.371 | 2% |
| Skew | SkiaSharp GPU | 0.9527 | 0.8583 | 0.9204 | 0.9204 | 11% |
| Skew | SkiaSharp GPU Readback | 3.358 | 3.391 | 3.218 | 3.358 | 5% |
| Skew | ProGPU | 6.371 | 6.605 | 6.579 | 6.579 | 4% |
| Skew | ProGPU Readback | 22.3 | 22.54 | 22.5 | 22.5 | 1% |
| Skew | Magick | 587.7 | 598.8 | 587.5 | 587.7 | 2% |
| Skew | NetVips | 25.38 | 25.76 | 25.43 | 25.43 | 2% |

## DrawText

| Case | Library | Run 1 | Run 2 | Run 3 | Median | Spread |
|---|---|---:|---:|---:|---:|---:|
| Plain | SDM new | 0.1847 | 0.1853 | 0.1862 | 0.1853 | 1% |
| Plain | SkiaSharp | 0.19 | 0.1909 | 0.1902 | 0.1902 | 0% |
| Plain | SkiaSharp GPU | 0.9669 | 0.4162 | 0.8695 | 0.8695 | 132% |
| Plain | SkiaSharp GPU Readback | 1.532 | 0.8309 | 0.5738 | 0.8309 | 167% |
| Plain | ProGPU | 2.186 | 1.61 | 1.977 | 1.977 | 36% |
| Plain | ProGPU Readback | 2.33 | 2.68 | 2.605 | 2.605 | 15% |
| RepeatedGlyphs | SDM new | 0.1859 | 0.1804 | 0.1819 | 0.1819 | 3% |
| RepeatedGlyphs | SkiaSharp | 0.1847 | 0.1819 | 0.1816 | 0.1819 | 2% |
| RepeatedGlyphs | SkiaSharp GPU | 0.973 | 0.6917 | 0.9896 | 0.973 | 43% |
| RepeatedGlyphs | SkiaSharp GPU Readback | 1.471 | 1.182 | 1.399 | 1.399 | 24% |
| RepeatedGlyphs | ProGPU | 1.896 | 2.352 | 1.866 | 1.896 | 26% |
| RepeatedGlyphs | ProGPU Readback | 2.372 | 3.199 | 2.634 | 2.634 | 35% |
