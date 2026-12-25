// Copyright (c) Ice Tea Group LLC.

using System;
using System.Linq;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace DrawingBenchmarks;

/// <summary>
/// The BenchmarkDotNet configuration shared by every runner flavour.
/// </summary>
public static class BenchConfig
{
	/// <summary>Gets or sets the job id (the Direct2D runner adds its device, e.g. Bench-D2D-WARP).</summary>
	public static string JobId { get; set; } = "Bench";

	/// <summary>Gets or sets an optional filter of the cases to run (the Direct2D runner drops the combinations that do not apply).</summary>
	public static Func<BenchmarkDotNet.Running.BenchmarkCase, bool>? CaseFilter { get; set; }

	/// <summary>Gets or sets an additional diagnoser (the SDM GPU runner counts the operations that ran on the GPU).</summary>
	public static IDiagnoser? Diagnoser { get; set; }

	/// <summary>
	/// Creates the configuration. The job runs in-process (the runner flavours are selected with MSBuild properties
	/// that BenchmarkDotNet's generated projects would not see) with a short schedule close to ShortRun: 1 launch,
	/// 10 warm-up and 5 measured iterations of at least 150 ms. Ten warm-ups let tiered JIT finish recompiling the hot loops; with 2, a case whose single call is near the iteration time is timed while still running unoptimised code.
	/// BENCH_ITERATIONS / BENCH_WARMUP / BENCH_ITERATION_MS override it. Throughput cases with 8 or 16 workers (one
	/// round is 8 or 16 frames on a 2-core CI runner) run on a second, shorter job: 4 warm-up and 3 measured iterations
	/// (BENCH_HEAVY_WARMUP / BENCH_HEAVY_ITERATIONS; never more than the main job). Cases that do not apply
	/// (<see cref="ThroughputCases.Applies"/>, <see cref="CaseFilter"/>) are dropped.
	/// </summary>
	public static IConfig Create(string artifacts)
	{
		int warmup = Env("BENCH_WARMUP", 10), iterations = Env("BENCH_ITERATIONS", 5);
		var job = Job.Default
			.WithToolchain(InProcessEmitToolchain.Instance)
			.WithLaunchCount(1)
			.WithWarmupCount(warmup)
			.WithIterationCount(iterations)
			.WithIterationTime(Perfolizer.Horology.TimeInterval.FromMilliseconds(Env("BENCH_ITERATION_MS", 150)))
			.WithGcServer(false)
			.WithGcConcurrent(false)
			.WithId(JobId);
		var heavy = job
			.WithWarmupCount(Math.Min(warmup, Env("BENCH_HEAVY_WARMUP", 4)))
			.WithIterationCount(Math.Min(iterations, Env("BENCH_HEAVY_ITERATIONS", 3)))
			.WithId(JobId + "-Heavy");

		var config = ManualConfig.CreateEmpty()
			.AddJob(job, heavy)
			.AddDiagnoser(MemoryDiagnoser.Default)
			.AddColumnProvider(DefaultColumnProviders.Instance)
			.AddLogger(ConsoleLogger.Default)
			.AddExporter(MarkdownExporter.GitHub)
			.WithArtifactsPath(artifacts)
			.WithOptions(ConfigOptions.DisableLogFile | ConfigOptions.JoinSummary | ConfigOptions.DisableOptimizationsValidator)
			.WithSummaryStyle(BenchmarkDotNet.Reports.SummaryStyle.Default.WithMaxParameterColumnWidth(40));
		if (Diagnoser != null)
		{
			config.AddDiagnoser(Diagnoser);
		}

		string heavyId = heavy.Id;
		config.AddFilter(new BenchmarkDotNet.Filters.SimpleFilter(bc =>
		{
			string suite = bc.Descriptor.Type.Name;
			var parameters = bc.Parameters.Items.ToDictionary(p => p.Name, p => (object?)p.Value);
			return ThroughputCases.Applies(suite, parameters)
				&& ThroughputCases.Heavy(suite, parameters) == (bc.Job.Id == heavyId)
				&& (CaseFilter == null || CaseFilter(bc));
		}));

		return config;
	}

	private static int Env(string name, int fallback) =>
		int.TryParse(Environment.GetEnvironmentVariable(name), out int v) && v > 0 ? v : fallback;
}
