// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using BenchmarkDotNet.Analysers;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Engines;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Validators;

namespace DrawingBenchmarks;

/// <summary>
/// SDM's released packages under test, and what its optional GPU package does in this process.
/// </summary>
public static class SdmGpuInfo
{
	private static bool ready;

	/// <summary>Gets the diagnoser that counts the operations SDM ran on the GPU in each case.</summary>
	public static GpuUsage Usage { get; } = new();

	/// <summary>Gets "GPU" when SDM may use one in this process, else "CPU".</summary>
	public static string Kind => ready ? "GPU" : "CPU";

	/// <summary>
	/// Turns the GPU on (GpuMode.Auto) and waits until it is measured and its shaders are compiled, unless
	/// <paramref name="mode"/> is "off". Without a usable GPU, SDM does all the work on the CPU.
	/// </summary>
	public static void Start(string? mode)
	{
		bool off = string.Equals(mode, "off", StringComparison.OrdinalIgnoreCase);
		GpuAcceleration.Mode = off ? GpuMode.Off : GpuMode.Auto;
		ready = !off && GpuAcceleration.WarmUp();
	}

	/// <summary>Describes the package version and the state of the GPU in one line.</summary>
	public static string Describe()
	{
		string? version = typeof(GpuAcceleration).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
		return $"IceTeaGroup.SystemDrawing-NT and .Gpu {version}; {GpuAcceleration.Status}";
	}

	/// <summary>Adds to the note of every row how much of it ran on the GPU.</summary>
	public static void Finish(List<ResultRow> rows)
	{
		if (GpuAcceleration.Mode == GpuMode.Off)
		{
			return;
		}

		Console.WriteLine("SDM: " + Describe());
		foreach (var r in rows)
		{
			string note = !ready ? "no usable GPU: CPU"
				: Usage.PerOperation.TryGetValue((r.Suite, r.Case), out double n) && n > 0 ? string.Create(CultureInfo.InvariantCulture, $"GPU calls per operation: {n:0.##}")
				: "CPU";
			r.Note = r.Note == null ? note : r.Note + "; " + note;
		}
	}

	/// <summary>Gets the number of operations that ran on the GPU so far, from the status line.</summary>
	private static long Completed() =>
		Regex.Match(GpuAcceleration.Status, @"Operations on the GPU: (\d+)") is { Success: true } m ? long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 0;

	/// <summary>Counts SDM's GPU operations between the start and the end of the measured iterations of a case.</summary>
	public sealed class GpuUsage : IDiagnoser
	{
		private long before, count;

		/// <summary>Gets the GPU operations per benchmark operation, by suite and case.</summary>
		public Dictionary<(string Suite, string Case), double> PerOperation { get; } = new();

		/// <inheritdoc/>
		public IEnumerable<string> Ids => new[] { nameof(GpuUsage) };

		/// <inheritdoc/>
		public IEnumerable<IExporter> Exporters => Array.Empty<IExporter>();

		/// <inheritdoc/>
		public IEnumerable<IAnalyser> Analysers => Array.Empty<IAnalyser>();

		/// <inheritdoc/>
		public RunMode GetRunMode(BenchmarkCase benchmarkCase) => RunMode.NoOverhead;

		/// <inheritdoc/>
		public void Handle(HostSignal signal, DiagnoserActionParameters parameters)
		{
			if (signal == HostSignal.BeforeActualRun)
			{
				this.before = Completed();
			}
			else if (signal == HostSignal.AfterActualRun)
			{
				this.count = Completed() - this.before;
			}
		}

		/// <inheritdoc/>
		public IEnumerable<Metric> ProcessResults(DiagnoserResults results)
		{
			// Only the measured iterations: TotalOperations also has the warm-up.
			long operations = results.Measurements
				.Where(m => m.IterationMode == IterationMode.Workload && m.IterationStage == IterationStage.Actual)
				.Sum(m => m.Operations);
			if (operations > 0)
			{
				this.PerOperation[(results.BenchmarkCase.Descriptor.Type.Name, Results.CaseName(results.BenchmarkCase))] = (double)this.count / operations;
			}

			return Array.Empty<Metric>();
		}

		/// <inheritdoc/>
		public void DisplayResults(ILogger logger)
		{
		}

		/// <inheritdoc/>
		public IEnumerable<ValidationError> Validate(ValidationParameters validationParameters) => Array.Empty<ValidationError>();
	}
}
