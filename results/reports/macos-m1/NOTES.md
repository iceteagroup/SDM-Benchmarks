# Notes on this run (December 28, 2026, Mac mini, Apple M1)

- **Hardware:** Mac mini (Macmini9,1), Apple M1, 8 CPU cores (4 performance, 4 efficiency), 8-core GPU, 16 GB memory, macOS 27.2.1 (26B131), .NET 10.0.5.
- **SDM is an unreleased local build:** 4.2.1-mac.3 from System.Drawing.Managed commit ec64e05.
- **Everything was measured anew.** One suite and one engine at a time; nothing is carried over from earlier rounds.
- **Repeats:** 38 cases ran twice more on every engine, the last time with the engines in reverse order. The report uses the median of the three runs for every library. The rule for choosing them and all values are in [repeats.md](repeats.md).
- **Background work:** Photos (about 70% of one core) and Spotlight (about 35%) ran before the measurements and almost throughout them, with a short dip around 08:31. Both were quiet again when checked after the run. The window system and a desktop app added about 30 to 35% of a core from about 08:43 to 08:47, during Throughput.
- **The Mac was in use during part of the third pass** (about 08:58 to 09:06): LargeImages, DrawShapes, Processing, DrawText and UiFrame. UiFrame was 5 to 32% slower there for SDM and SkiaSharp on the CPU, and faster on SkiaSharp's GPU column. The median of three limits the effect.
- **SkiaSharp GPU is the least stable column.** Many of its cases ran much faster while the screen was active, probably because the GPU then runs at a higher clock; this was not confirmed. Its cases outside the repeats were measured once.
- **JpegEncode ycck.jpg q75 and small-444.jpg q75 vary for SDM** by 16% and 12% between runs, so their ratios to SkiaSharp are uncertain.
- **"SDM GPU" is Auto mode.** Only LargeImages Rotate-1080p and Rotate-4K ran on the GPU; the other cases are marked CPU, so their differences from "SDM new" are measurement variation.
- **MagicScaler failed** (DllNotFoundException: psjpeg, its JPEG codec, has no macOS build), in the speed and the memory suites.
- **Memory:** [memory-report.md](memory-report.md) uses the working set. Private bytes and the OS peak are always 0 on macOS and are left out.
- **Pictures:** the 33 SDM pictures that also exist for commit 294316d are byte for byte the same.
