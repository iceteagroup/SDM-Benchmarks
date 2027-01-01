# Conditions of the Windows run

- January 1, 2027, EST, about 10:45 to 13:03: suites, demos, repeats.
- The packages were built from commit 51cd9a5 and carried the version 4.2.1-pr37.1, before the release. The released 4.2.1-beta.23 (a64b23e) has the same library code: between the two commits only a list of test results changed.
- SDM-Benchmarks 6dbfe41, .NET 11.0.0 for every engine. Core i7-8700K, Radeon Pro WX 2100 (driver 30.0.21002.46), Windows 11 Pro. The PC was not used during the run and not locked.
- Median of three runs: all FillPolygon, DrawText, DrawShapes, MapRender, UiFrame and Processing cases on the graphics card, the close Throughput cases and the close CPU cases. The rest ran once. Noisy, but far from 1 and not repeated: Throughput DataGrid with 4, 8 and 16 workers and WindowFrame with 8.
- SkiaSharp's short times on the graphics card jump between two levels, about 0.2 to 0.35 ms and 1.0 ms. The report says what changes with its fastest times.
- SDM keeps the coverage of shapes that are drawn again in the same place. The first drawing of a shape is slower than these times.
- The Effects tests changed since the report for beta.21: SDM now copies the background on the graphics card, as the SkiaSharp test does. Their older times don't compare.
- ProGPU has no result in 6 cases: FillPolygon all-states and DrawText Outlined in both ways, DrawText Plain and FillPolygon mississippi kept.
- "SDM GPU" in results-merged.json is GpuMode.Auto. On this PC it decides that the CPU is faster, so its times are those of the CPU.
- Demos: 5 rounds, every other round in reverse order, no failed round. demos/ has the times of each round: engine, size, demo, mean, median and 95th percentile of the frame in ms.
