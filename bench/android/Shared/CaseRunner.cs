// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks.Host;

/// <summary>Options of one run.</summary>
public sealed class RunnerOptions
{
	/// <summary>Gets or sets the library: "sdm" (System.Drawing cases, new SDM) or "skia" (SkiaSharp cases).</summary>
	public string Library { get; set; } = "sdm";

	/// <summary>Gets or sets the suites (benchmark class names) to run; empty runs all.</summary>
	public string[] Suites { get; set; } = Array.Empty<string>();

	/// <summary>Gets or sets an optional substring filter on "Suite.Method(params)".</summary>
	public string? CaseFilter { get; set; }

	/// <summary>Gets or sets the number of measured iterations (BenchmarkDotNet job of the desktop suite: 5).</summary>
	public int Iterations { get; set; } = 5;

	/// <summary>Gets or sets the minimum time of one measured iteration in milliseconds (desktop suite: 150).</summary>
	public int IterationMs { get; set; } = 150;

	/// <summary>Gets the run label: "SDM new" or "Comparators", as the desktop runners.</summary>
	public string RunLabel => this.Library == "sdm" ? "SDM new" : "Comparators";

	/// <summary>Gets the case library's assembly name.</summary>
	public string AssemblyName => this.Library == "sdm" ? "BenchCases.Sdm" : "BenchCases.Skia";
}

/// <summary>
/// Runs the benchmark cases of a case library without BenchmarkDotNet (which does not run on Android), the way its
/// in-process job runs them for the desktop suite: per case (benchmark class x parameter combination x method) a new
/// instance, [Params] set, [GlobalSetup], a warm-up, then <see cref="RunnerOptions.Iterations"/> measured iterations
/// of at least <see cref="RunnerOptions.IterationMs"/> each (the operation repeated within an iteration), mean and
/// standard error of the per-iteration means, [GlobalCleanup]. Warm-up: at least 10 operations and 1 s (or, for slow
/// cases, 3 operations and 5 s). Allocated bytes: managed allocations during the measured iterations, per operation
/// (all threads for Throughput). Every case gives one "ROW {json}" line in the shape of the desktop results-*.json.
/// </summary>
public static class CaseRunner
{
	/// <summary>Calls HostInit.Init(fontFile) of the case library and returns its description.</summary>
	public static string Init(Assembly cases, string fontFile) =>
		(string)cases.GetType("DrawingBenchmarks.HostInit", throwOnError: true)!.GetMethod("Init")!.Invoke(null, new object[] { fontFile })!;

	/// <summary>Runs the selected cases; <paramref name="info"/> receives the ROW and CASE lines.</summary>
	public static int Run(Assembly cases, RunnerOptions options, Action<string> info, Action<string> error)
	{
		bool sdm = options.Library == "sdm";
		int count = 0;
		var types = cases.GetTypes()
			.Where(t => !t.IsAbstract && t.GetMethods().Any(m => m.GetCustomAttribute<BenchmarkAttribute>() != null))
			.Where(t => options.Suites.Length == 0 || options.Suites.Contains(t.Name, StringComparer.Ordinal))
			.OrderBy(t => t.Name, StringComparer.Ordinal);
		foreach (var type in types)
		{
			var paramProps = type.GetProperties()
				.Where(p => p.GetCustomAttribute<ParamsAttribute>() != null)
				.OrderBy(p => p.Name, StringComparer.Ordinal)
				.ToArray();
			var combos = new List<object?[]> { Array.Empty<object?>() };
			foreach (var p in paramProps)
			{
				var values = p.GetCustomAttribute<ParamsAttribute>()!.Values;
				combos = combos.SelectMany(c => values.Select(v => c.Append(v).ToArray())).ToList();
			}

			var methods = type.GetMethods()
				.Where(m => m.GetCustomAttribute<BenchmarkAttribute>() != null)
				.Where(m => sdm ? m.Name == "SystemDrawing" : m.Name.StartsWith("SkiaSharp", StringComparison.Ordinal))
				.OrderBy(m => m.Name, StringComparer.Ordinal);
			foreach (var method in methods)
			{
				foreach (var combo in combos)
				{
					string caseName = string.Join(", ", paramProps.Select((p, i) => $"{p.Name}={Convert.ToString(combo[i], CultureInfo.InvariantCulture)}"));
					string id = $"{type.Name}.{method.Name}({caseName})";
					if (options.CaseFilter is { Length: > 0 } f && !id.Contains(f, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}

					var row = new Row
					{
						Suite = type.Name,
						Case = caseName,
						Impl = method.Name == "SystemDrawing" ? options.RunLabel : method.Name.Replace('_', ' '),
						Run = options.RunLabel,
					};
					RunCase(type, method, paramProps, combo, options, row, error);
					info("ROW " + row.ToJson());
					info(row.MeanNs is double mean
						? $"CASE {id}: mean {mean / 1e6:0.000} ms, stderr {row.ErrorNs / 1e6:0.000} ms, {row.Ops} ops"
						: $"CASE {id}: {row.Note}");
					count++;
				}
			}
		}

		return count;
	}

	private static void RunCase(Type type, MethodInfo method, PropertyInfo[] paramProps, object?[] combo, RunnerOptions options, Row row, Action<string> error)
	{
		object instance = Activator.CreateInstance(type)!;
		for (int i = 0; i < paramProps.Length; i++)
		{
			paramProps[i].SetValue(instance, combo[i]);
		}

		bool setUp = false;
		try
		{
			Invoke<GlobalSetupAttribute>(type, instance);
			setUp = true;
			Measure(Operation(method, instance), type.Name == "Throughput", options, row);
		}
		catch (Exception e)
		{
			var inner = e is TargetInvocationException { InnerException: { } ie } ? ie : e;
			row.MeanNs = null;
			row.ErrorNs = null;
			row.AllocatedBytes = null;
			row.Note = Truncate("failed: " + inner.GetType().Name + ": " + inner.Message.Replace('\n', ' '), 400);
			error($"{type.Name}.{method.Name}: {inner}".Replace('\n', ' '));
		}
		finally
		{
			Sink.Object = null;
			if (setUp)
			{
				try
				{
					Invoke<GlobalCleanupAttribute>(type, instance);
				}
				catch (Exception e)
				{
					error("cleanup failed: " + e.Message);
				}
			}

			FullCollect();
		}
	}

	/// <summary>A bound delegate for the benchmark method (no reflection call per operation).</summary>
	private static Action Operation(MethodInfo method, object instance)
	{
		if (method.ReturnType == typeof(void))
		{
			return method.CreateDelegate<Action>(instance);
		}

		if (method.ReturnType == typeof(int))
		{
			var f = method.CreateDelegate<Func<int>>(instance);
			return () => Sink.Int = f();
		}

		if (method.ReturnType == typeof(long))
		{
			var f = method.CreateDelegate<Func<long>>(instance);
			return () => Sink.Long = f();
		}

		if (!method.ReturnType.IsValueType)
		{
			// The returned object is kept until the next operation and not disposed, as BenchmarkDotNet does.
			var f = method.CreateDelegate<Func<object>>(instance);
			return () => Sink.Object = f();
		}

		return () => Sink.Object = method.Invoke(instance, null);
	}

	private static void Measure(Action op, bool allThreads, RunnerOptions options, Row row)
	{
		var sw = Stopwatch.StartNew();
		var warm = new List<double>();
		while (true)
		{
			long t0 = Stopwatch.GetTimestamp();
			op();
			warm.Add(Stopwatch.GetElapsedTime(t0).TotalMilliseconds * 1e6);
			double s = sw.Elapsed.TotalSeconds;
			if ((warm.Count >= 10 && s >= 1) || (warm.Count >= 3 && s >= 5))
			{
				break;
			}
		}

		double estimate = warm.Skip(warm.Count / 2).Average();
		int perIteration = Math.Max(1, (int)Math.Ceiling(options.IterationMs * 1e6 / Math.Max(estimate, 1)));
		FullCollect();

		long alloc0 = Allocated(allThreads);
		var means = new double[options.Iterations];
		for (int it = 0; it < means.Length; it++)
		{
			long t0 = Stopwatch.GetTimestamp();
			for (int k = 0; k < perIteration; k++)
			{
				op();
			}

			means[it] = Stopwatch.GetElapsedTime(t0).TotalMilliseconds * 1e6 / perIteration;
		}

		long alloc1 = Allocated(allThreads);
		double mean = means.Average();
		double sd = Math.Sqrt(means.Sum(m => (m - mean) * (m - mean)) / (means.Length - 1));
		row.MeanNs = mean;
		row.ErrorNs = sd / Math.Sqrt(means.Length);
		row.AllocatedBytes = alloc1 > 0 && alloc1 >= alloc0 ? (alloc1 - alloc0) / ((long)means.Length * perIteration) : null;
		row.Ops = means.Length * perIteration;
	}

	private static void FullCollect()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
	}

	private static long Allocated(bool allThreads) =>
		allThreads ? GC.GetTotalAllocatedBytes(precise: true) : GC.GetAllocatedBytesForCurrentThread();

	private static void Invoke<TAttribute>(Type type, object instance)
		where TAttribute : Attribute
	{
		foreach (var m in type.GetMethods().Where(m => m.GetCustomAttribute<TAttribute>() != null))
		{
			m.Invoke(instance, null);
		}
	}

	private static string Truncate(string s, int max) => s.Length <= max ? s : s[..max] + "...";

	/// <summary>Keeps the operation's result alive so that it is not optimised away.</summary>
	private static class Sink
	{
		public static int Int;
		public static long Long;
		public static object? Object;
	}

	/// <summary>One result row: ResultRow of the desktop runner, plus the number of measured operations.</summary>
	private sealed class Row
	{
		public string Suite { get; set; } = string.Empty;

		public string Case { get; set; } = string.Empty;

		public string Impl { get; set; } = string.Empty;

		public string Run { get; set; } = string.Empty;

		public double? MeanNs { get; set; }

		public double? ErrorNs { get; set; }

		public long? AllocatedBytes { get; set; }

		public string? Note { get; set; }

		public int Ops { get; set; }

		/// <summary>Writes the row as one line of JSON (Utf8JsonWriter: no reflection-based serialisation under trimming).</summary>
		public string ToJson()
		{
			using var ms = new MemoryStream();
			using (var w = new Utf8JsonWriter(ms))
			{
				w.WriteStartObject();
				w.WriteString("Suite", this.Suite);
				w.WriteString("Case", this.Case);
				w.WriteString("Impl", this.Impl);
				w.WriteString("Run", this.Run);
				Number(w, "MeanNs", this.MeanNs);
				Number(w, "ErrorNs", this.ErrorNs);
				Number(w, "AllocatedBytes", this.AllocatedBytes);
				if (this.Note != null)
				{
					w.WriteString("Note", this.Note);
				}
				else
				{
					w.WriteNull("Note");
				}

				w.WriteNumber("Ops", this.Ops);
				w.WriteEndObject();
			}

			return Encoding.UTF8.GetString(ms.ToArray());
		}

		private static void Number(Utf8JsonWriter w, string name, double? v)
		{
			if (v is double d && double.IsFinite(d))
			{
				w.WriteNumber(name, d);
			}
			else
			{
				w.WriteNull(name);
			}
		}
	}
}
