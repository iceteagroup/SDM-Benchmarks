// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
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
	// Where SDM has the pixels of a bitmap, which its public API doesn't tell.
	private static readonly PropertyInfo Raster = typeof(Image).GetProperty("RasterForMetadata", BindingFlags.Instance | BindingFlags.NonPublic)!;
	private static readonly PropertyInfo Remote = Raster.PropertyType.GetProperty("Remote")!;

	private static bool ready, full;

	// Whether GpuMode.Full had the picture on the GPU at the end of an operation of the running case.
	private static volatile bool onGpu;

	/// <summary>Gets the diagnoser that counts the operations SDM ran on the GPU in each case.</summary>
	public static GpuUsage Usage { get; } = new();

	/// <summary>Gets "GPU" when SDM may use one in this process, else "CPU".</summary>
	public static string Kind => ready ? "GPU" : "CPU";

	/// <summary>
	/// Turns the GPU on (GpuMode.Auto, or GpuMode.Full for "full") and waits until it is measured and its shaders are compiled, unless
	/// <paramref name="mode"/> is "off". Without a usable GPU, SDM does all the work on the CPU.
	/// </summary>
	public static void Start(string? mode)
	{
		bool off = string.Equals(mode, "off", StringComparison.OrdinalIgnoreCase);
		full = string.Equals(mode, "full", StringComparison.OrdinalIgnoreCase);
		if (Environment.GetEnvironmentVariable("BENCH_SOFTWARE_GPU") == "1")
		{
			// To try the runner on a software Vulkan driver, which SDM otherwise refuses. Not for timing.
			typeof(GpuAcceleration).Assembly.GetType("System.Drawing.Gpu.GpuEngine")!.GetProperty("AllowSoftwareForTests")!.SetValue(null, true);
		}

		GpuAcceleration.Mode = off ? GpuMode.Off : full ? GpuMode.Full : GpuMode.Auto;
		ready = !off && GpuAcceleration.WarmUp();
		if (full && !ready)
		{
			throw new NotSupportedException("GpuMode.Full needs a GPU: " + GpuAcceleration.Status);
		}
	}

	/// <summary>
	/// Ends an operation with GpuMode.Full, which only records: with <paramref name="readback"/>, the pixels are copied into
	/// memory; else a 256 x 256 part of the picture is drawn into another one and read, which waits for the GPU to finish all of
	/// it. That part is work which SkiaSharp's and ProGPU's own waits don't have. In the other modes SDM has drawn already, and so
	/// it has when it kept the picture in memory.
	/// </summary>
	public static void Complete(Bitmap canvas, bool readback)
	{
		if (!full)
		{
			return;
		}

		bool remote = Remote.GetValue(Raster.GetValue(canvas)) != null;
		onGpu |= remote;
		if (readback)
		{
			canvas.UnlockBits(canvas.LockBits(new Rectangle(0, 0, canvas.Width, canvas.Height), ImageLockMode.ReadOnly, canvas.PixelFormat));
			return;
		}

		if (!remote)
		{
			return;
		}

		// A new one each time: a bitmap that is read again and again moves to memory.
		using var part = new Bitmap(256, 256, PixelFormat.Format32bppPArgb);
		using (var g = Graphics.FromImage(part))
		{
			g.DrawImageUnscaled(canvas, 0, 0);
		}

		_ = part.GetPixel(0, 0);
	}

	/// <summary>The readback variants are for GpuMode.Full only: in the other modes the pixels are in memory anyway.</summary>
	public static bool Applies(string method) => full || method != "SDM_Full_Readback";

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
				: Usage.PerOperation.TryGetValue((r.Suite, r.Case, r.Impl.EndsWith("Readback", StringComparison.Ordinal)), out double n) && n > 0 ? string.Create(CultureInfo.InvariantCulture, $"GPU calls per operation: {n:0.##}")
				: Usage.Pictures.Contains((r.Suite, r.Case, r.Impl.EndsWith("Readback", StringComparison.Ordinal))) ? "picture on the GPU"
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

		/// <summary>Gets the GPU operations per benchmark operation, by suite, case and whether the pixels were read back.</summary>
		public Dictionary<(string Suite, string Case, bool Readback), double> PerOperation { get; } = new();

		/// <summary>Gets the cases whose picture GpuMode.Full had on the GPU, by suite, case and whether the pixels were read back.</summary>
		public HashSet<(string Suite, string Case, bool Readback)> Pictures { get; } = new();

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
				onGpu = false;
			}
			else if (signal == HostSignal.AfterActualRun)
			{
				this.count = Completed() - this.before;
				if (onGpu)
				{
					var d = parameters.BenchmarkCase.Descriptor;
					this.Pictures.Add((d.Type.Name, Results.CaseName(parameters.BenchmarkCase), d.WorkloadMethod.Name.EndsWith("Readback", StringComparison.Ordinal)));
				}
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
				this.PerOperation[(results.BenchmarkCase.Descriptor.Type.Name, Results.CaseName(results.BenchmarkCase), results.BenchmarkCase.Descriptor.WorkloadMethod.Name.EndsWith("Readback", StringComparison.Ordinal))] = (double)this.count / operations;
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
