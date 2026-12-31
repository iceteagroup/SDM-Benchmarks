# Notes on this run (December 31, 2026, Mac mini, Apple M1)

The run has two parts: **A** on the CPU with SDM 4.2.1-beta.21, and **B** on the graphics card with SDM 4.2.1-beta.22. The hardware, macOS and .NET are the same for both.

## Part A: CPU, SDM 4.2.1-beta.21

- **Hardware:** Mac mini (Macmini9,1), Apple M1, 8 CPU cores (4 performance, 4 efficiency), 8-core GPU, 16 GB memory, macOS 27.2.1 (26B131). The Metal driver is part of macOS. .NET 10.0.5 for every engine.
- **SDM is the released build:** IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.21 (commit 7913739) from nuget.org. SDM-Benchmarks is at 0393577, with its benchmarks unchanged.
- **Times (EST):** SkiaSharp, SkiaSharp GPU, ProGPU, Magick.NET and NetVips 12:04:27 to 12:27:33; SDM 12:28:57 to 12:36:31; repeats of all of them 12:36:31 to 12:56:00.
- **Order:** the packages of SDM appeared on nuget.org while the other libraries were being measured, so SDM's first run came after theirs, not between them. In the repeats the engines ran one right after the other in each suite.
- **SDM's whole-picture mode does not work on Macs in this version.** `GpuMode.Full` does not start on Metal: a shader has a field named `half`, which is a type in Metal, so it does not compile. "SDM Full" ended with that error in all 8 suites. It is fixed in beta.22, see part B.
- **Everything was measured anew,** one suite and one engine at a time. The suites are those of tools/run-progpu.sh, started by a script of our own because that one reads /proc/cpuinfo. Magick.NET and NetVips were added. The script's last step, saving pictures to compare by eye, was not run.
- **Repeats:** 31 cases ran twice more on every engine, the last time with the engines in reverse order. The report uses the median of the three runs for every library. Repeated were cases with SDM / SkiaSharp between 0.92 and 1.09 on the CPU in the first run, cases with a standard error above 3% (CPU) or 5% (GPU), and all of Processing and LargeImages.
- **The Mac was idle.** There was no keyboard or mouse input from about 23 hours before the start until the end. No build, backup or update ran during a measurement; SDM was built between the two parts of the first run.
- **Background work:** Photos analysis used about 57 s of CPU time over the 52 minutes, some 37 s of it between about 12:54 and 12:55:30, during the third run of Processing and DrawText. The median of three runs limits the effect. The Claude desktop app and its session, which started the run, used about 8 s.
- **The least stable values** (slowest / fastest of the three runs): SkiaSharp GPU up to 43% (DrawText Decorated), SDM CPU 36% in Processing Resize (2.05 to 2.79 ms) and 25 to 28% in JpegEncode ycck.jpg. Cases outside the repeats were measured once.
- **"SDM GPU" is Auto mode,** and it does start on Metal. LargeImages Rotate-4K ran on the GPU, and Throughput Effects with 8 workers sent about 8 in 100 operations to it. Everything else ran on the CPU, so its differences from "SDM new" are measurement variation.
- **MagicScaler failed,** because its JPEG codec has no macOS build.

## Part B: graphics card, SDM 4.2.1-beta.22

- **SDM is the released build:** IceTeaGroup.SystemDrawing-NT and .Gpu 4.2.1-beta.22 (commit 41471bd) from nuget.org. It is beta.21 with the shader fixed. The benchmarks are the same ones, at 0393577. SkiaSharp GPU (4.154.0 in the tests, 4.159.0 in the demos) and ProGPU were measured again next to SDM.
- **Times (EST):** first run of the 8 suites 14:01:33 to 14:22:38, repeats to 14:37:05, 5 rounds of the 15 demos to 14:50:59. SDM Full, SkiaSharp GPU and ProGPU ran one right after the other in each suite. Nothing failed.
- **A first start was thrown away.** It began at 13:51:01 and was stopped after two minutes, because other tests had been running on the Mac between 13:42 and about 14:00. Everything was then measured from the beginning, with a load average of 0.82 and no simulator or build running.
- **Repeats:** 23 cases ran twice more on all three engines, the last time in reverse order, and the report uses the median: SDM Full / SkiaSharp GPU between 0.92 and 1.09, a standard error above 5%, and all of Processing and LargeImages.
- **"SDM kept the picture in memory"** marks the rows where SDM drew on the CPU even in this mode: 5 of 72 tests where the picture stays on the GPU, and 13 of 72 where it is copied back. The report gives the counts with and without them.
- **The wait for the GPU** costs SDM a second small GPU operation, in the drawing tests and in the demos: SDM has no call that only waits, so a 256 x 256 part of the picture is drawn into another one and a pixel of it is read. SkiaSharp and ProGPU wait without that. It weighs most in the shortest tests. How long it takes was not measured.
- **Nobody used the Mac.** Photos analysis used about 74 s of CPU time between 14:06 and 14:11, during the first run of UiFrame, Processing and LargeImages. Processing and LargeImages were measured three times, UiFrame mostly once.
- **Least stable values** (slowest / fastest of three runs): SkiaSharp GPU 52% in DrawText Decorated and 33% in Processing Resize. In the demos, the five rounds of an engine differ by a few percent at most, except one round of SDM CPU in SkiaBreakout (7.8 instead of 6.8 ms).
- **SkiaSharp GPU in NeonWaveform** takes 69 ms, more than SkiaSharp on the CPU (60 ms). It was the same in the beta.20 round. The cause was not looked into.
- **Compared with beta.20 on this Mac,** SDM's GPU mode is slower in several demos (LifeBloom 5.45 to 7.75 ms, KaleidoPaint 5.84 to 7.15, HyperWarp 3.04 to 3.64, AuroraFireworks 4.24 to 4.82) and faster in three (SkiaSnake 3.22 to 2.53, SkiaBreakout 3.34 to 2.91, SkiaTris 3.42 to 3.22). SkiaSharp GPU's times did not change.
- **SDM on the CPU is reported for the demos again.** It was left out in the beta.20 round, because it was very slow there.
