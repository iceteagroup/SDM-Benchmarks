// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace DrawingBenchmarks;

/// <summary>
/// Merges the result files of several runs into one Markdown and one HTML report: an overview (one row per suite and
/// case, one column per library, mean and ratio against the new SDM) and per-suite detail tables (every variant, with
/// error and allocated memory), plus, for the Throughput suite, the ops/s table and the Scaling table (frames per second
/// and parallel efficiency at every worker count).
/// </summary>
public static class Report
{
	/// <summary>Gets the baseline implementation of the ratios ("SDM new" unless report --baseline says otherwise).</summary>
	public static string Baseline { get; set; } = "SDM new";

	/// <summary>Overview columns, in order; other implementations appear only in the detail tables.</summary>
	private static readonly string[] Families =
	{
		"SDM new", "SDM GPU", "SDM Full", "SDM Full Readback", "SDM 4.2", "GDI+", "Direct2D", "Direct2D Readback", "Direct2D (per device)", "Direct2D Readback (per device)",
		"Direct2D (shared device)", "Direct2D Readback (shared device)", "WPF (software)", "WIC", "Impeller", "Impeller Readback", "ProGPU", "ProGPU Readback", "SkiaSharp", "SkiaSharp GPU", "SkiaSharp GPU Readback", "SkiaSharp VROOOM", "SkiaSharp VROOOM Readback", "SkiaSharp llvmpipe", "SkiaSharp llvmpipe Readback", "Magick", "NetVips", "MagicScaler",
	};

	/// <summary>Suite order of the report (unknown suites follow alphabetically).</summary>
	private static readonly string[] SuiteOrder =
	{
		"LoadResizeSave", "JpegEncode", "JpegDecode", "FillPolygon", "DrawText", "DrawShapes", "MapRender", "UiFrame", "ComplexVector", "Processing", "LargeImages", "GaussianBlur", "DetectEdges", "Throughput",
	};

	/// <summary>
	/// Writes report.md and report.html into <paramref name="outDir"/>.
	/// </summary>
	public static void Write(string outDir, IEnumerable<string> resultFiles, string? metaFile)
	{
		var rows = resultFiles.SelectMany(Results.Load).ToList();
		string meta = metaFile != null && File.Exists(metaFile) ? File.ReadAllText(metaFile).Trim() : string.Empty;
		Directory.CreateDirectory(outDir);

		var suites = rows.Select(r => r.Suite).Distinct()
			.OrderBy(s => Array.IndexOf(SuiteOrder, s) is int i && i >= 0 ? i : 100)
			.ThenBy(s => s, StringComparer.Ordinal)
			.ToList();
		var families = Families.Where(f => rows.Any(r => r.Impl == f)).ToList();

		// Overview.
		var overviewHead = new List<string> { "Suite", "Case" };
		overviewHead.AddRange(families);
		var overview = new List<string[]>();
		foreach (string suite in suites)
		{
			foreach (string c in Cases(rows, suite))
			{
				var cells = new List<string> { suite, c.Length == 0 ? "-" : c };
				double? baseMean = Find(rows, suite, c, Baseline)?.MeanNs;
				foreach (string f in families)
				{
					var r = Find(rows, suite, c, f);
					cells.Add(r == null ? "" : r.MeanNs == null ? (NotApplicable(r) ? "n/a" : "failed") : Time(r.MeanNs.Value) + Ratio(r.MeanNs, baseMean, f));
				}

				overview.Add(cells.ToArray());
			}
		}

		// Details.
		var details = new List<(string Suite, string[] Head, List<string[]> Rows)>();
		foreach (string suite in suites)
		{
			var list = new List<string[]>();
			foreach (string c in Cases(rows, suite))
			{
				double? baseMean = Find(rows, suite, c, Baseline)?.MeanNs;
				foreach (var r in rows.Where(r => r.Suite == suite && r.Case == c).OrderBy(r => ImplOrder(r.Impl)).ThenBy(r => r.Impl, StringComparer.Ordinal))
				{
					list.Add(new[]
					{
						c.Length == 0 ? "-" : c,
						r.Impl,
						r.MeanNs == null ? (NotApplicable(r) ? "n/a" : "failed") : Time(r.MeanNs.Value),
						r.ErrorNs == null ? "" : Time(r.ErrorNs.Value),
						r.AllocatedBytes == null ? "" : Bytes(r.AllocatedBytes.Value),
						r.MeanNs != null && baseMean != null ? (r.MeanNs.Value / baseMean.Value).ToString("0.00", CultureInfo.InvariantCulture) : "",
						r.Note ?? string.Empty,
					});
				}
			}

			details.Add((suite, new[] { "Case", "Implementation", "Mean", "StdErr", "Allocated", "Ratio vs " + Baseline, "Note" }, list));
		}

		// Concurrent throughput: ops/s = workers / mean, scaling against one worker, allocation per unit.
		var tp = rows.Where(r => r.Suite == "Throughput").ToList();
		if (tp.Count > 0)
		{
			var head = new[] { "Workload", "Implementation", "ops/s 1w", "ops/s 2w", "ops/s 4w", "scaling 2w", "scaling 4w", "alloc/unit 1w", "alloc/unit 4w", "ops/s vs baseline, 4w", "Note" };
			var list = new List<string[]>();
			var parsed = tp.Select(r => (Row: r, Workers: int.Parse(Param(r.Case, "Workers"), CultureInfo.InvariantCulture), Workload: Param(r.Case, "Workload"))).ToList();
			foreach (string workload in parsed.Select(p => p.Workload).Distinct().OrderBy(w => w, StringComparer.Ordinal))
			{
				double? Ops(string impl, int n)
				{
					var r = parsed.FirstOrDefault(p => p.Workload == workload && p.Workers == n && p.Row.Impl == impl).Row;
					return r?.MeanNs is double m ? n / (m / 1e9) : null;
				}

				string? Alloc(string impl, int n)
				{
					var r = parsed.FirstOrDefault(p => p.Workload == workload && p.Workers == n && p.Row.Impl == impl).Row;
					return r?.AllocatedBytes is long b ? Bytes(b / n) : null;
				}

				foreach (string impl in parsed.Where(p => p.Workload == workload).Select(p => p.Row.Impl).Distinct().OrderBy(ImplOrder))
				{
					double? o1 = Ops(impl, 1), o2 = Ops(impl, 2), o4 = Ops(impl, 4), b4 = Ops(Baseline, 4);
					string F(double? v) => v == null ? "failed" : v.Value.ToString(v.Value >= 100 ? "0" : "0.0", CultureInfo.InvariantCulture);
					string S(double? v) => v == null || o1 == null ? "" : (v.Value / o1.Value).ToString("0.00", CultureInfo.InvariantCulture) + "x";
					var noted = parsed.Where(p => p.Workload == workload && p.Row.Impl == impl && p.Row.Note != null).ToList();
					int total = parsed.Count(p => p.Workload == workload && p.Row.Impl == impl);
					string notes = noted.Count == total && noted.Select(p => p.Row.Note).Distinct().Count() == 1
						? noted[0].Row.Note!
						: string.Join("; ", noted.Select(p => $"{p.Workers}w {p.Row.Note}"));
					list.Add(new[]
					{
						workload, impl, F(o1), F(o2), F(o4), S(o2), S(o4), Alloc(impl, 1) ?? "", Alloc(impl, 4) ?? "",
						o4 != null && b4 != null ? (o4.Value / b4.Value).ToString("0.00", CultureInfo.InvariantCulture) + "x" : "",
						notes,
					});
				}
			}

			details.Add(("Throughput (concurrent workers)", head, list));
			details.Add(Scaling(parsed.Select(p => (p.Row, p.Workers, p.Workload)).ToList()));
		}

		File.WriteAllText(Path.Combine(outDir, "report.md"), Markdown(meta, overviewHead, overview, details));
		File.WriteAllText(Path.Combine(outDir, "report.html"), Html(meta, overviewHead, overview, details));
	}

	/// <summary>
	/// The Scaling table: per workload and implementation, frames (units) per second at every worker count, fps(n) =
	/// n / round time, and the parallel efficiency against one worker, fps(n) / (n * fps(1)): 100% is perfect scaling,
	/// 1/n means the workers ran one after the other.
	/// </summary>
	private static (string Suite, string[] Head, List<string[]> Rows) Scaling(List<(ResultRow Row, int Workers, string Workload)> parsed)
	{
		var ci = CultureInfo.InvariantCulture;
		var counts = parsed.Select(p => p.Workers).Distinct().OrderBy(n => n).ToList();
		var head = new List<string> { "Workload", "Implementation" };
		head.AddRange(counts.Select(n => $"fps {n}w"));
		head.AddRange(counts.Where(n => n > 1).Select(n => $"eff {n}w"));
		var list = new List<string[]>();
		var workloads = parsed.Select(p => p.Workload).Distinct()
			.OrderBy(w => ThroughputCases.IsUi(w) ? Array.IndexOf(ThroughputCases.UiWorkloads, w) : w == "DrawScene" ? 50 : 60)
			.ThenBy(w => w, StringComparer.Ordinal);
		foreach (string workload in workloads)
		{
			foreach (string impl in parsed.Where(p => p.Workload == workload).Select(p => p.Row.Impl).Distinct().OrderBy(ImplOrder).ThenBy(i => i, StringComparer.Ordinal))
			{
				double? Fps(int n) => parsed.FirstOrDefault(p => p.Workload == workload && p.Workers == n && p.Row.Impl == impl).Row?.MeanNs is double m ? n / (m / 1e9) : null;
				var fps = counts.ToDictionary(n => n, Fps);
				if (fps.Values.All(v => v == null))
				{
					continue;
				}

				var cells = new List<string> { workload, impl };
				bool measured(int n) => parsed.Any(p => p.Workload == workload && p.Workers == n && p.Row.Impl == impl);
				cells.AddRange(counts.Select(n => fps[n] is double v ? v.ToString(v >= 100 ? "0" : "0.0", ci) : measured(n) ? "failed" : ""));
				cells.AddRange(counts.Where(n => n > 1).Select(n => fps[n] is double v && fps[1] is double one ? (v / (n * one) * 100).ToString("0", ci) + "%" : ""));
				list.Add(cells.ToArray());
			}
		}

		return ("Scaling", head.ToArray(), list);
	}

	private static bool NotApplicable(ResultRow r) => r.Note != null && r.Note.StartsWith("not applicable", StringComparison.Ordinal);

	private static string Param(string c, string name)
	{
		foreach (string part in c.Split(", "))
		{
			if (part.StartsWith(name + "=", StringComparison.Ordinal))
			{
				return part[(name.Length + 1)..];
			}
		}

		return string.Empty;
	}

	private static IEnumerable<string> Cases(List<ResultRow> rows, string suite) =>
		rows.Where(r => r.Suite == suite).Select(r => r.Case).Distinct().OrderBy(c => c, StringComparer.Ordinal);

	private static ResultRow? Find(List<ResultRow> rows, string suite, string c, string impl) =>
		rows.FirstOrDefault(r => r.Suite == suite && r.Case == c && r.Impl == impl);

	private static int ImplOrder(string impl)
	{
		int i = Array.IndexOf(Families, impl);
		if (i < 0)
		{
			i = Array.FindIndex(Families, f => impl.StartsWith(f + " ", StringComparison.Ordinal));
		}

		return i < 0 ? 100 : i;
	}

	private static string Ratio(double? mean, double? baseline, string family) =>
		family == Baseline || mean == null || baseline == null ? string.Empty : $" ({(mean.Value / baseline.Value).ToString("0.00", CultureInfo.InvariantCulture)}x)";

	private static string Time(double ns)
	{
		var ci = CultureInfo.InvariantCulture;
		return ns switch
		{
			>= 1e9 => (ns / 1e9).ToString("0.00", ci) + " s",
			>= 1e6 => (ns / 1e6).ToString(ns >= 1e8 ? "0" : "0.0", ci) + " ms",
			>= 1e3 => (ns / 1e3).ToString(ns >= 1e5 ? "0" : "0.0", ci) + " us",
			_ => ns.ToString("0", ci) + " ns",
		};
	}

	private static string Bytes(long b)
	{
		var ci = CultureInfo.InvariantCulture;
		return b switch
		{
			>= 1 << 30 => (b / (double)(1 << 30)).ToString("0.00", ci) + " GB",
			>= 1 << 20 => (b / (double)(1 << 20)).ToString("0.0", ci) + " MB",
			>= 1 << 10 => (b / 1024.0).ToString("0.0", ci) + " KB",
			_ => b.ToString(ci) + " B",
		};
	}

	private static string Markdown(string meta, List<string> head, List<string[]> overview, List<(string Suite, string[] Head, List<string[]> Rows)> details)
	{
		var sb = new StringBuilder();
		sb.AppendLine("# System.Drawing.Managed benchmarks").AppendLine();
		sb.AppendLine("Mean time per operation; in brackets the ratio to the baseline, " + Baseline + " (below 1 = faster than the baseline). " +
			"Allocated memory is managed memory only (native allocations of SkiaSharp, Magick.NET, NetVips, MagicScaler, Direct2D, WIC, Impeller and ProGPU are not counted). " +
			"n/a: the library has no faithful equivalent of the case (see the note in the detail table). " +
			"See tests/System.Drawing.Benchmarks/README.md for the inputs and what each suite measures.").AppendLine();
		if (meta.Length > 0)
		{
			sb.AppendLine("```").AppendLine(meta).AppendLine("```").AppendLine();
		}

		sb.AppendLine("## Overview").AppendLine();
		Table(sb, head.ToArray(), overview);
		foreach (var d in details)
		{
			sb.AppendLine().AppendLine("## " + d.Suite).AppendLine();
			Table(sb, d.Head, d.Rows);
		}

		return sb.ToString();
	}

	private static void Table(StringBuilder sb, string[] head, List<string[]> rows)
	{
		static string Esc(string s) => s.Replace("|", "\\|", StringComparison.Ordinal);
		sb.AppendLine("| " + string.Join(" | ", head.Select(Esc)) + " |");
		sb.AppendLine("|" + string.Join("|", head.Select((_, i) => i < 2 ? "---" : "---:")) + "|");
		foreach (var r in rows)
		{
			sb.AppendLine("| " + string.Join(" | ", r.Select(Esc)) + " |");
		}
	}

	private static string Html(string meta, List<string> head, List<string[]> overview, List<(string Suite, string[] Head, List<string[]> Rows)> details)
	{
		var sb = new StringBuilder();
		sb.AppendLine("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
		sb.AppendLine("<title>SDM Benchmarks</title><style>");
		sb.AppendLine(":root{--bg:#fff;--fg:#1d1d1f;--muted:#6b6b70;--line:#e3e3e8;--head:#f5f5f7;--fast:#1a7f37;--slow:#b42318}");
		sb.AppendLine("@media (prefers-color-scheme: dark){:root:not([data-theme=\"light\"]){--bg:#161618;--fg:#ececf0;--muted:#a0a0a8;--line:#2e2e33;--head:#212125;--fast:#4ac26b;--slow:#ff7b72}}");
		sb.AppendLine(":root[data-theme=\"dark\"]{--bg:#161618;--fg:#ececf0;--muted:#a0a0a8;--line:#2e2e33;--head:#212125;--fast:#4ac26b;--slow:#ff7b72}");
		sb.AppendLine("body{background:var(--bg);color:var(--fg);font:14px/1.45 system-ui,sans-serif;margin:0 auto;max-width:1400px;padding:16px}");
		sb.AppendLine("p,pre{color:var(--muted)} pre{white-space:pre-wrap} .wrap{overflow-x:auto} table{border-collapse:collapse;margin:8px 0 24px;font-variant-numeric:tabular-nums}");
		sb.AppendLine("th,td{border-bottom:1px solid var(--line);padding:4px 10px;text-align:right;white-space:nowrap} th{background:var(--head);position:sticky;top:0}");
		sb.AppendLine("td:nth-child(-n+2),th:nth-child(-n+2){text-align:left} .f{color:var(--fast)} .s{color:var(--slow)}</style></head><body>");
		sb.AppendLine("<h1>System.Drawing.Managed benchmarks</h1>");
		sb.AppendLine("<p>Mean time per operation; in brackets the ratio to the baseline, " + WebUtility.HtmlEncode(Baseline) + ": red when that library is faster than the baseline (ratio below 1), green when the baseline is faster. Allocated memory is managed memory only.</p>");
		if (meta.Length > 0)
		{
			sb.Append("<pre>").Append(WebUtility.HtmlEncode(meta)).AppendLine("</pre>");
		}

		sb.AppendLine("<h2>Overview</h2>");
		HtmlTable(sb, head.ToArray(), overview);
		foreach (var d in details)
		{
			sb.Append("<h2>").Append(WebUtility.HtmlEncode(d.Suite)).AppendLine("</h2>");
			HtmlTable(sb, d.Head, d.Rows);
		}

		sb.AppendLine("</body></html>");
		return sb.ToString();
	}

	private static void HtmlTable(StringBuilder sb, string[] head, List<string[]> rows)
	{
		sb.Append("<div class=\"wrap\"><table><thead><tr>");
		foreach (string h in head)
		{
			sb.Append("<th>").Append(WebUtility.HtmlEncode(h)).Append("</th>");
		}

		sb.AppendLine("</tr></thead><tbody>");
		foreach (var r in rows)
		{
			sb.Append("<tr>");
			foreach (string c in r)
			{
				string cls = string.Empty;
				int open = c.LastIndexOf('(');
				if (open >= 0 && c.EndsWith("x)", StringComparison.Ordinal) &&
					double.TryParse(c.AsSpan(open + 1, c.Length - open - 3), NumberStyles.Float, CultureInfo.InvariantCulture, out double ratio))
				{
					cls = ratio < 1 ? " class=\"s\"" : " class=\"f\"";
				}

				sb.Append("<td").Append(cls).Append('>').Append(WebUtility.HtmlEncode(c)).Append("</td>");
			}

			sb.AppendLine("</tr>");
		}

		sb.AppendLine("</tbody></table></div>");
	}
}
