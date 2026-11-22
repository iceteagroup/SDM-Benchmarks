// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Threading;

namespace DrawingBenchmarks;

/// <summary>
/// A fixed set of dedicated worker threads for the throughput suite: <see cref="Run"/> starts every worker on the
/// same work item and returns when all have finished, so one benchmark operation is one unit of work per worker.
/// Dedicated threads avoid thread-pool injection delays distorting the scaling.
/// </summary>
public sealed class WorkerPool : IDisposable
{
	private readonly Thread[] threads;
	private readonly AutoResetEvent[] start;
	private readonly CountdownEvent done;
	private Action<int>? work;
	private Exception? error;
	private volatile bool stopping;

	/// <summary>
	/// Starts <paramref name="workers"/> background threads; with <paramref name="sta"/> (Windows), single-threaded
	/// apartments, for WPF, whose objects belong to the thread (and its Dispatcher) that created them.
	/// </summary>
	public WorkerPool(int workers, bool sta = false)
	{
		this.start = new AutoResetEvent[workers];
		this.done = new CountdownEvent(workers);
		this.threads = new Thread[workers];
		for (int i = 0; i < workers; i++)
		{
			int index = i;
			this.start[i] = new AutoResetEvent(false);
			this.threads[i] = new Thread(() => this.Loop(index)) { IsBackground = true, Name = "bench-worker-" + i };
			if (sta)
			{
				this.threads[i].SetApartmentState(ApartmentState.STA);
			}

			this.threads[i].Start();
		}
	}

	/// <summary>Gets the number of workers.</summary>
	public int Count => this.threads.Length;

	/// <summary>Runs <paramref name="action"/>(workerIndex) on every worker and waits for all of them.</summary>
	public void Run(Action<int> action)
	{
		this.work = action;
		this.error = null;
		this.done.Reset();
		foreach (var e in this.start)
		{
			e.Set();
		}

		this.done.Wait();
		if (this.error != null)
		{
			throw new AggregateException(this.error);
		}
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		this.stopping = true;
		foreach (var e in this.start)
		{
			e.Set();
		}

		foreach (var t in this.threads)
		{
			t.Join();
		}

		foreach (var e in this.start)
		{
			e.Dispose();
		}

		this.done.Dispose();
	}

	private void Loop(int index)
	{
		while (true)
		{
			this.start[index].WaitOne();
			if (this.stopping)
			{
				return;
			}

			try
			{
				this.work!(index);
			}
			catch (Exception e)
			{
				this.error = e;
			}
			finally
			{
				this.done.Signal();
			}
		}
	}
}

/// <summary>
/// The workloads and worker counts of the Throughput suite. The UI workloads (one UiFrame frame per worker, see
/// <see cref="UiWorkloads"/>) run on 1, 2, 4, 8 and 16 workers; LoadResizeSave and DrawScene on 1, 2 and 4. With 8 and
/// 16 workers, BenchmarkDotNet uses a shorter schedule (BenchConfig: fewer warm-up and measured iterations), as one
/// round is then 8 or 16 frames.
/// </summary>
public static class ThroughputCases
{
	/// <summary>The UI workloads, in report order: names in the suite and the UiFrame case each one draws.</summary>
	public static readonly string[] UiWorkloads = { "WindowFrame", "WindowFrame4K", "WindowFrameZoom2", "DataGrid", "OpacityLayers", "Effects" };

	/// <summary>The largest worker count of LoadResizeSave and DrawScene.</summary>
	public const int MaxClassicWorkers = 4;

	/// <summary>Worker counts from this one up run on the shorter "heavy" schedule.</summary>
	public const int HeavyWorkers = 8;

	/// <summary>Returns whether <paramref name="workload"/> is one of the UI workloads.</summary>
	public static bool IsUi(string workload) => Array.IndexOf(UiWorkloads, workload) >= 0;

	/// <summary>Returns the UiFrame case (UiScenes.Create) of a UI workload.</summary>
	public static string UiCase(string workload) => workload switch
	{
		"WindowFrame" => "WindowFrame-1080p",
		"WindowFrame4K" => "WindowFrame-4K",
		"WindowFrameZoom2" => "WindowFrameZoom-2.0",
		_ => workload,
	};

	/// <summary>Returns the worker count of a Throughput case (0 for other suites).</summary>
	public static int Workers(string suite, IReadOnlyDictionary<string, object?> parameters) =>
		suite == "Throughput" && parameters.TryGetValue("Workers", out var w) && w is int n ? n : 0;

	/// <summary>Returns whether a case runs: in Throughput, more than 4 workers only for the UI workloads.</summary>
	public static bool Applies(string suite, IReadOnlyDictionary<string, object?> parameters)
	{
		int n = Workers(suite, parameters);
		return n <= MaxClassicWorkers || (parameters.TryGetValue("Workload", out var w) && w is string s && IsUi(s));
	}

	/// <summary>Returns whether a case runs on the shorter schedule (8 or 16 workers).</summary>
	public static bool Heavy(string suite, IReadOnlyDictionary<string, object?> parameters) => Workers(suite, parameters) >= HeavyWorkers;

	/// <summary>
	/// Check: compares the last frame of every worker with worker 0's (every worker drew the same frames, so with no
	/// shared state they must be identical) and prints the result.
	/// </summary>
	/// <param name="name">The case, for the printed line.</param>
	/// <param name="count">The number of workers.</param>
	/// <param name="frame">Returns worker i's frame; called once per worker, in order (worker 0's frame is copied, so the
	/// returned buffer may be reused).</param>
	public static void ReportWorkerFrames(string name, int count, Func<int, byte[]> frame)
	{
		if (count < 2)
		{
			return;
		}

		var a = (byte[])frame(0).Clone();
		var differing = new List<string>();
		for (int i = 1; i < count; i++)
		{
			int bytes = 0;
			var b = frame(i);
			if (a.Length != b.Length)
			{
				bytes = Math.Max(a.Length, b.Length);
			}
			else
			{
				for (int k = 0; k < a.Length; k++)
				{
					if (a[k] != b[k])
					{
						bytes++;
					}
				}
			}

			if (bytes > 0)
			{
				differing.Add($"worker {i}: {bytes} bytes");
			}
		}

		Console.WriteLine(differing.Count == 0
			? $"     workers  {name}: the {count} workers' frames are identical"
			: $"DIFF workers  {name}: frames differ from worker 0 ({string.Join(", ", differing)})");
	}
}
