// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace DrawingBenchmarks;

/// <summary>
/// One measured benchmark of one runner, as stored in results-&lt;label&gt;.json and merged by the report.
/// </summary>
public sealed class ResultRow
{
	/// <summary>Gets or sets the suite (benchmark class name), e.g. LoadResizeSave.</summary>
	public string Suite { get; set; } = string.Empty;

	/// <summary>Gets or sets the case (parameter values), e.g. "Image=large.jpg, Quality=75"; empty without parameters.</summary>
	public string Case { get; set; } = string.Empty;

	/// <summary>Gets or sets the implementation: the run label for System.Drawing methods, else the method name.</summary>
	public string Impl { get; set; } = string.Empty;

	/// <summary>Gets or sets the run label (e.g. "SDM new", "SDM 4.2", "Comparators", "GDI+").</summary>
	public string Run { get; set; } = string.Empty;

	/// <summary>Gets or sets the mean time per operation in nanoseconds (null when the benchmark failed).</summary>
	public double? MeanNs { get; set; }

	/// <summary>Gets or sets the standard error of the mean in nanoseconds.</summary>
	public double? ErrorNs { get; set; }

	/// <summary>Gets or sets the managed bytes allocated per operation (native allocations are not seen).</summary>
	public long? AllocatedBytes { get; set; }

	/// <summary>Gets or sets a failure or note.</summary>
	public string? Note { get; set; }
}

/// <summary>
/// Converts BenchmarkDotNet summaries into <see cref="ResultRow"/>s and stores them.
/// </summary>
public static class Results
{
	private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

	/// <summary>
	/// Extracts the rows of the given summaries. A method named "SystemDrawing" is reported under the run label.
	/// </summary>
	public static List<ResultRow> FromSummaries(IEnumerable<Summary> summaries, string run)
	{
		var rows = new List<ResultRow>();
		foreach (var summary in summaries)
		{
			foreach (var bc in summary.BenchmarksCases)
			{
				var report = summary[bc];
				string method = bc.Descriptor.WorkloadMethod.Name;
				var row = new ResultRow
				{
					Suite = bc.Descriptor.Type.Name,
					Case = CaseName(bc),
					Impl = method == "SystemDrawing" ? run : method.Replace('_', ' '),
					Run = run,
				};
				var stats = report?.ResultStatistics;
				if (stats != null && report!.Success)
				{
					row.MeanNs = stats.Mean;
					row.ErrorNs = stats.StandardError;
					row.AllocatedBytes = report.GcStats.GetBytesAllocatedPerOperation(bc);
				}
				else
				{
					row.Note = "failed: " + (report?.ExecuteResults.SelectMany(r => r.Results).LastOrDefault(l => l.Contains("Exception", StringComparison.Ordinal)) ?? "no result");
				}

				rows.Add(row);
			}
		}

		return rows;
	}

	/// <summary>Gets the case name of a benchmark: its parameter values, e.g. "Image=large.jpg, Quality=75".</summary>
	public static string CaseName(BenchmarkCase bc) => string.Join(", ", bc.Parameters.Items.Select(p => $"{p.Name}={p.Value}"));

	/// <summary>Writes rows to a JSON file.</summary>
	public static void Save(string path, List<ResultRow> rows)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, JsonSerializer.Serialize(rows, Json));
	}

	/// <summary>Reads rows from a JSON file.</summary>
	public static List<ResultRow> Load(string path) =>
		JsonSerializer.Deserialize<List<ResultRow>>(File.ReadAllText(path)) ?? new List<ResultRow>();
}
