// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace DrawingBenchmarks;

/// <summary>
/// Entry point of every runner flavour.
/// <code>
/// DrawingBenchmarks run    --label "SDM new" --out dir [--filter glob ...]   run the suites, write dir/results-&lt;label&gt;.json
/// DrawingBenchmarks check  [--save dir] [filter]                             run every case once (sanity), optionally save outputs
/// DrawingBenchmarks loop   [--seconds n] filter                               repeat the matching cases (for a profiler)
/// DrawingBenchmarks report --out dir [--meta file] [--baseline impl] results.json ...   merge results into report.md and report.html
/// DrawingBenchmarks memory --out dir [--label L] [--libraries a,b] [--workloads a,b] [--workers 1,4,16] [--iterations n]
///                          [--idle 15,60] [--overlap n] [--server-gc true] [--meta file]   process memory suite (one child per case)
/// DrawingBenchmarks memory-report --out dir [--meta file] memory-*.json ...   merge memory results into memory-report.md/json
/// DrawingBenchmarks impeller-info                                             (impeller flavour) print the Impeller SDK and its GL device
/// DrawingBenchmarks sdmgpu-info                                               (sdmgpu flavour) print the SDM packages and the state of the GPU
/// DrawingBenchmarks progpu-info                                               (progpu flavour) print the ProGPU package and its device
/// DrawingBenchmarks skiagpu-info                                              (skiagpu flavour) print SkiaSharp and its GPU device
/// DrawingBenchmarks d2d-info                                                  (direct2d flavour) print the Direct2D device
/// DrawingBenchmarks wpf-info                                                  (wpf flavour) print the WPF runtime and rendering tier
/// DrawingBenchmarks wpf-window --out dir [--cases a,b] [--modes hardware,software,sdm] [--frames 300] [--warmup 60] [--capture dir]
///                                                                             (wpf flavour) on-screen frame times in a real WPF window
/// The sdmgpu flavour also takes --gpu off (run, check): SDM without its GPU package's acceleration, and --gpu full: whole pictures on the GPU.
/// </code>
/// </summary>
public static class Program
{
	/// <summary>Gets the flavour compiled into this runner.</summary>
	public static string Flavour =>
#if BENCH_SDM
		"sdm";
#elif BENCH_GDIPLUS
		"gdiplus";
#elif BENCH_DIRECT2D
		"direct2d";
#elif BENCH_WPF
		"wpf";
#elif BENCH_IMPELLER
		"impeller";
#elif BENCH_PROGPU
		"progpu";
#elif BENCH_SKIA_GPU
		"skiagpu";
#else
		"comparators";
#endif

	/// <summary>Runs the command (on an STA thread in the wpf flavour: WPF objects need one).</summary>
#if BENCH_WPF
	[STAThread]
#endif
	public static int Main(string[] args)
	{
		string cmd = args.Length > 0 ? args[0] : "help";
		var opts = Parse(args.Skip(1).ToArray(), out var rest);
		switch (cmd)
		{
			case "run":
			{
				string label = opts.GetValueOrDefault("label") ?? DefaultLabel();
				string outDir = Path.GetFullPath(opts.GetValueOrDefault("out") ?? "out");
				Setup.SingleThreaded();
#if BENCH_SDM_GPU
				SdmGpuInfo.Start(opts.GetValueOrDefault("gpu"));
				BenchConfig.JobId = "Bench-SDM-" + SdmGpuInfo.Kind;
				BenchConfig.Diagnoser = SdmGpuInfo.Usage;
				BenchConfig.CaseFilter = bc => SdmGpuInfo.Applies(bc.Descriptor.WorkloadMethod.Name);
				Console.WriteLine("SDM: " + SdmGpuInfo.Describe());
#endif
				var bdnArgs = new List<string>();
				var filters = rest.Count > 0 ? rest : new List<string> { "*" };
				bdnArgs.Add("--filter");
				bdnArgs.AddRange(filters);
#if BENCH_DIRECT2D
				BenchConfig.JobId = "Bench-D2D-" + D2D.Info.Kind;
				BenchConfig.CaseFilter = bc => D2DCases.Applies(
					bc.Descriptor.Type.Name,
					bc.Descriptor.WorkloadMethod.Name,
					bc.Parameters.Items.ToDictionary(p => p.Name, p => (object?)p.Value));
				Console.WriteLine("Direct2D device: " + D2D.Describe());
#endif
#if BENCH_IMPELLER
				BenchConfig.JobId = "Bench-Impeller-" + ImpellerInfo.Kind;
				BenchConfig.CaseFilter = bc => ImpellerCases.Applies(
					bc.Descriptor.Type.Name,
					bc.Parameters.Items.ToDictionary(p => p.Name, p => (object?)p.Value));
#endif
#if BENCH_PROGPU
				BenchConfig.JobId = "Bench-ProGPU-" + ProGpuInfo.Kind;
				Console.WriteLine("ProGPU: " + ProGpuInfo.Describe());
#endif
#if BENCH_SKIA_GPU
				BenchConfig.JobId = "Bench-Skia-" + SkiaGpuInfo.Kind;
				BenchConfig.CaseFilter = bc => SkiaGpuInfo.Applies(bc.Parameters.Items.ToDictionary(p => p.Name, p => (object?)p.Value));
				Console.WriteLine("SkiaSharp GPU: " + SkiaGpuInfo.Describe());
#endif
				var config = BenchConfig.Create(Path.Combine(outDir, "artifacts-" + Slug(label)));
				var summaries = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(bdnArgs.ToArray(), config).ToList();
				var rows = Results.FromSummaries(summaries, label);
				FrameStats.Annotate(rows);
#if BENCH_DIRECT2D
				D2DCases.Finish(rows, label);
#endif
#if BENCH_WPF
				WpfCases.Finish(rows);
#endif
#if BENCH_IMPELLER
				ImpellerCases.Finish(rows, label);
#endif
#if BENCH_PROGPU
				ProGpuInfo.Finish(rows);
#endif
#if BENCH_SDM_GPU
				SdmGpuInfo.Finish(rows);
#endif
#if BENCH_SKIA_GPU
				SkiaGpuInfo.Finish(rows);
#endif
#if BENCH_SYSTEM_DRAWING && !BENCH_ENCODER_PARAMETERS
				foreach (var r in rows.Where(r => r.Suite is "JpegEncode" or "LoadResizeSave"))
				{
					r.Note = "no EncoderParameters: saved at this SDM's default JPEG quality, not the requested one";
				}
#endif
				string file = Path.Combine(outDir, "results-" + Slug(label) + ".json");
				Results.Save(file, rows);
				Console.WriteLine($"Wrote {rows.Count} results to {file}");
				return rows.Count > 0 ? 0 : 1;
			}

			case "check":
				Setup.SingleThreaded();
#if BENCH_SDM_GPU
				SdmGpuInfo.Start(opts.GetValueOrDefault("gpu"));
#endif
				return Check(opts.GetValueOrDefault("save"), rest);

			case "loop":
				// Runs the matching cases over and over (for a sampling profiler such as dotnet-stack or dotnet-trace).
				Setup.SingleThreaded();
				var until = DateTime.UtcNow.AddSeconds(double.Parse(opts.GetValueOrDefault("seconds") ?? "30", System.Globalization.CultureInfo.InvariantCulture));
				while (DateTime.UtcNow < until)
				{
					if (Check(null, rest) != 0)
					{
						return 1;
					}
				}

				return 0;

			case "report":
			{
				string outDir = Path.GetFullPath(opts.GetValueOrDefault("out") ?? "out");
				Report.Baseline = opts.GetValueOrDefault("baseline") ?? Report.Baseline;
				Report.Write(outDir, rest, opts.GetValueOrDefault("meta"));
				Console.WriteLine($"Wrote {Path.Combine(outDir, "report.md")} and report.html");
				return 0;
			}

			case "memory":
				return MemorySuite.RunParent(MemoryCasesFor(opts), opts);

			case "memory-child":
				Setup.SingleThreaded();
				return MemorySuite.RunChild(MemoryCasesFor(opts), opts);

			case "memory-report":
			{
				string outDir = Path.GetFullPath(opts.GetValueOrDefault("out") ?? "out");
				MemorySuite.WriteReport(outDir, rest, opts.GetValueOrDefault("meta"));
				Console.WriteLine($"Wrote {Path.Combine(outDir, "memory-report.md")} and memory-report.json");
				return 0;
			}

#if BENCH_DIRECT2D
			case "d2d-info":
				// The device Direct2D renders on (BENCH_D2D_DEVICE), for the report meta.
				Console.WriteLine("direct2d: " + D2D.Describe());
				return 0;

#endif
#if BENCH_IMPELLER
			case "impeller-info":
				// The Impeller SDK and the OpenGL ES device it renders on, for the report meta.
				Console.WriteLine("impeller: " + ImpellerInfo.Describe());
				return 0;

#endif
#if BENCH_SDM_GPU
			case "sdmgpu-info":
				// The SDM packages and the GPU they use, for the report meta.
				SdmGpuInfo.Start("auto");
				Console.WriteLine("sdm:      " + SdmGpuInfo.Describe());
				return 0;

#endif
#if BENCH_SKIA_GPU
			case "skiagpu-info":
				// SkiaSharp and the device its GPU backend renders on, for the report meta.
				Console.WriteLine("skia:     " + SkiaGpuInfo.Describe());
				return 0;

#endif
#if BENCH_PROGPU
			case "progpu-info":
				// The ProGPU package and the adapter it renders on, for the report meta.
				Console.WriteLine("progpu:   " + ProGpuInfo.Describe());
				return 0;

#endif
#if BENCH_WPF
			case "wpf-info":
				Console.WriteLine("wpf:      " + WpfInfo.Describe());
				return 0;

			case "wpf-window":
				return WpfWindow.Run(opts);

#endif
			case "memory-list":
				foreach (var c in MemoryCasesFor(opts))
				{
					Console.WriteLine($"{c.Library} / {c.Workload} ({c.Iterations} ops per worker): {c.Note}");
				}

				return 0;

			default:
				Console.WriteLine("usage: DrawingBenchmarks run --label <name> --out <dir> [filters] | check [--save <dir>] [filters] | report --out <dir> [--meta <file>] <results.json>... | memory --out <dir> [options] | memory-report --out <dir> <memory-*.json>... | memory-list");
				return 2;
		}
	}

	/// <summary>Returns the memory suite's cases of this runner (System.Drawing ones carry the run label).</summary>
	private static IReadOnlyList<MemoryCase> MemoryCasesFor(IReadOnlyDictionary<string, string> opts) =>
#if BENCH_SYSTEM_DRAWING
		MemoryCases.All(opts.GetValueOrDefault("label") ?? DefaultLabel());
#else
		MemoryCases.All();
#endif

	private static string DefaultLabel() => Flavour switch
	{
		"sdm" => "SDM new",
		"gdiplus" => "GDI+",
		"direct2d" => "Direct2D",
		"wpf" => "WPF",
		"impeller" => "Impeller",
		"progpu" => "ProGPU",
		"skiagpu" => "SkiaSharp GPU",
		_ => "Comparators",
	};

	private static string Slug(string s) => new string(s.Select(c => char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : '-').ToArray());

	private static Dictionary<string, string> Parse(string[] args, out List<string> rest)
	{
		var d = new Dictionary<string, string>(StringComparer.Ordinal);
		rest = new List<string>();
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i].StartsWith("--", StringComparison.Ordinal) && i + 1 < args.Length)
			{
				d[args[i][2..]] = args[++i];
			}
			else
			{
				rest.Add(args[i]);
			}
		}

		return d;
	}

	/// <summary>
	/// Runs every benchmark case once outside BenchmarkDotNet and prints its time; with --save, writes each case's
	/// output (classes that implement <see cref="ISaveOutput"/>) so that the renderings can be compared by eye.
	/// </summary>
	private static int Check(string? saveDir, List<string> filters)
	{
		int failures = 0;
		var types = typeof(Program).Assembly.GetTypes()
			.Where(t => !t.IsAbstract && t.GetMethods().Any(m => m.GetCustomAttribute<BenchmarkAttribute>() != null))
			.OrderBy(t => t.Name, StringComparer.Ordinal);
		foreach (var type in types)
		{
			var paramProps = type.GetProperties().Where(p => p.GetCustomAttribute<ParamsAttribute>() != null).ToArray();
			var combos = new List<object?[]> { Array.Empty<object?>() };
			foreach (var p in paramProps)
			{
				var values = p.GetCustomAttribute<ParamsAttribute>()!.Values;
				combos = combos.SelectMany(c => values.Select(v => c.Append(v).ToArray())).ToList();
			}

			foreach (var method in type.GetMethods().Where(m => m.GetCustomAttribute<BenchmarkAttribute>() != null))
			{
				foreach (var combo in combos)
				{
					string name = $"{type.Name}.{method.Name}({string.Join(", ", combo)})";
					if (filters.Count > 0 && !filters.Any(f => name.Contains(f, StringComparison.OrdinalIgnoreCase)))
					{
						continue;
					}

					var parameters = paramProps.Select((p, i) => (p.Name, combo[i])).ToDictionary(x => x.Name, x => x.Item2);
					if (!ThroughputCases.Applies(type.Name, parameters))
					{
						continue;
					}

#if BENCH_DIRECT2D
					if (!D2DCases.Applies(type.Name, method.Name, parameters))
					{
						continue;
					}
#endif
#if BENCH_IMPELLER
					if (!ImpellerCases.Applies(type.Name, parameters))
					{
						continue;
					}
#endif

#if BENCH_SKIA_GPU
					if (!SkiaGpuInfo.Applies(parameters))
					{
						continue;
					}
#endif

					object instance = Activator.CreateInstance(type)!;
					for (int i = 0; i < paramProps.Length; i++)
					{
						paramProps[i].SetValue(instance, combo[i]);
					}

					try
					{
						Invoke<GlobalSetupAttribute>(type, instance, method.Name);

						// BENCH_REPEAT: extra untimed operations before the timed one (loop under a profiler: the samples then
						// come from the operation, not from the set-up), for at most BENCH_REPEAT_SECONDS.
						int repeat = int.TryParse(Environment.GetEnvironmentVariable("BENCH_REPEAT"), out int r) && r > 1 ? r : 1;
						double seconds = double.TryParse(Environment.GetEnvironmentVariable("BENCH_REPEAT_SECONDS"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double sec) && sec > 0 ? sec : double.MaxValue;
						var repeatClock = Stopwatch.StartNew();
						for (int i = 0; i < repeat && (i == 0 || repeatClock.Elapsed.TotalSeconds < seconds); i++)
						{
							method.Invoke(instance, null);
						}

						var sw = Stopwatch.StartNew();
						object? result = method.Invoke(instance, null);
						sw.Stop();
						if (saveDir != null && instance is ISaveOutput s)
						{
							Directory.CreateDirectory(saveDir);
							string file = Path.Combine(saveDir, Slug(name).Trim('-') + ".png");
							s.SaveOutput(file);
						}

						string shown = result is null or IDisposable ? string.Empty : $" -> {result}";
						string ws = Environment.GetEnvironmentVariable("BENCH_VERBOSE") == "1" ? $" [working set {Environment.WorkingSet >> 20} MB]" : string.Empty;
						Console.WriteLine($"ok   {sw.Elapsed.TotalMilliseconds,10:0.0} ms  {name}{shown}{ws}");
					}
					catch (Exception e)
					{
						failures++;
						var inner = e is TargetInvocationException { InnerException: { } ie } ? ie : e;
						Console.WriteLine($"FAIL {name}: {inner.GetType().Name}: {inner.Message}");
						if (Environment.GetEnvironmentVariable("BENCH_VERBOSE") == "1")
						{
							Console.WriteLine(inner);
						}
					}
					finally
					{
						try
						{
							Invoke<GlobalCleanupAttribute>(type, instance, method.Name);
						}
						catch (Exception)
						{
							// A failed case may not have set up everything; its failure is already reported.
						}

						FreeMemory();
					}
				}
			}
		}

		return failures == 0 ? 0 : 1;
	}

	/// <summary>Collects the garbage of a case (large canvases, native objects with finalizers) before the next one.</summary>
	private static void FreeMemory()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
	}

	private static void Invoke<T>(Type type, object instance, string target)
		where T : Attribute
	{
		foreach (var m in type.GetMethods())
		{
			var a = m.GetCustomAttribute<T>();
			if (a == null)
			{
				continue;
			}

			string[]? targets = a switch
			{
				GlobalSetupAttribute g => g.Targets,
				GlobalCleanupAttribute g => g.Targets,
				_ => null,
			};
			if (targets == null || targets.Length == 0 || targets.Contains(target))
			{
				m.Invoke(instance, null);
			}
		}
	}
}

/// <summary>
/// Implemented by benchmarks that can save their last output for a visual check (check --save).
/// </summary>
public interface ISaveOutput
{
	/// <summary>Saves the last output as PNG.</summary>
	void SaveOutput(string path);
}
