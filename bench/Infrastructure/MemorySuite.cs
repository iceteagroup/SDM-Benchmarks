// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace DrawingBenchmarks;

/// <summary>One worker's own state for a memory case: <see cref="Run"/> is one operation (one request).</summary>
public interface IMemoryWorker : IDisposable
{
	/// <summary>Runs one operation; <paramref name="index"/> counts this worker's operations from 0.</summary>
	void Run(int index);
}

/// <summary>A (library, workload) pair of the memory suite.</summary>
/// <param name="Library">The library label (one process per library).</param>
/// <param name="Workload">The workload name (<see cref="MemorySuite.Workloads"/>).</param>
/// <param name="Create">Creates one worker (its own objects; immutable inputs may be shared).</param>
/// <param name="Iterations">The default number of operations per worker.</param>
/// <param name="Note">What the library does for this workload, shown under the tables.</param>
public sealed record MemoryCase(string Library, string Workload, Func<IMemoryWorker> Create, int Iterations, string Note);

/// <summary>
/// Process-level memory comparison (README.md, "Memory suite"). The parent (<c>memory</c>) launches this runner again
/// for every (library, workload, workers) combination (<c>memory-child</c>), so that no two libraries ever share a
/// process, and collects one <see cref="MemoryResult"/> per child; <c>memory-report</c> merges result files of several
/// runners into one Markdown table and one JSON file.
/// </summary>
public static class MemorySuite
{
	/// <summary>The workloads, in report order.</summary>
	public static readonly string[] Workloads = { "LoadResizeSave", "JpegDecode", "DrawText", "MapRender", "SvgRender" };

	/// <summary>The marker line a child prints when its work is done and it starts idling.</summary>
	private const string IdleMarker = "MEMORY-IDLE";

	private static readonly JsonSerializerOptions Json = new()
	{
		WriteIndented = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
	};

	/// <summary>
	/// Parent: runs every selected (library, workload, workers) combination in its own child process and writes
	/// memory-&lt;label&gt;.json and memory-report.md into --out.
	/// </summary>
	/// <param name="cases">The cases this runner provides.</param>
	/// <param name="opts">Command-line options.</param>
	/// <returns>The exit code: 0 when every child succeeded.</returns>
	public static int RunParent(IReadOnlyList<MemoryCase> cases, IReadOnlyDictionary<string, string> opts)
	{
		string outDir = Path.GetFullPath(opts.GetValueOrDefault("out") ?? "out");
		string label = opts.GetValueOrDefault("label") ?? (cases.Select(c => c.Library).Distinct().Count() == 1 ? cases[0].Library : "comparators");
		var libraries = List(opts, "libraries");
		var workloads = List(opts, "workloads");
		int[] workers = (opts.GetValueOrDefault("workers") ?? "1,4,16").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
		int overlap = int.Parse(opts.GetValueOrDefault("overlap") ?? "4", CultureInfo.InvariantCulture);
		int timeout = int.Parse(opts.GetValueOrDefault("timeout") ?? "1200", CultureInfo.InvariantCulture);
		string partsDir = Path.Combine(outDir, "memory-parts");
		Directory.CreateDirectory(partsDir);

		var selected = cases
			.Where(c => libraries == null || libraries.Contains(c.Library, StringComparer.OrdinalIgnoreCase))
			.Where(c => workloads == null || workloads.Contains(c.Workload, StringComparer.OrdinalIgnoreCase))
			.OrderBy(c => Array.IndexOf(Workloads, c.Workload))
			.ToList();
		if (selected.Count == 0)
		{
			Console.Error.WriteLine("memory: no case matches; this runner has: " + string.Join(", ", cases.Select(c => c.Library + "/" + c.Workload)));
			return 2;
		}

		// One child works at a time; up to `overlap` children may be idling meanwhile (they only sleep and sample their
		// own counters, so they neither use the CPU nor change the memory of the working child).
		var running = new List<(Process Process, string ResultFile, MemoryCase Case, int Workers)>();
		var idle = new ConcurrentDictionary<int, bool>();
		int failures = 0;
		foreach (var c in selected)
		{
			foreach (int n in workers)
			{
				// Wait until no child is working and fewer than `overlap` are idling.
				while (true)
				{
					running.RemoveAll(r => Reap(r.Process, r.Case, r.Workers, ref failures));
					bool working = running.Any(r => !idle.ContainsKey(r.Process.Id));
					if (!working && running.Count < Math.Max(1, overlap + 1))
					{
						break;
					}

					Thread.Sleep(100);
				}

				string file = Path.Combine(partsDir, $"{Slug(c.Library)}-{Slug(c.Workload)}-{n}.json");
				File.Delete(file);
				var p = StartChild(c, n, file, opts);
				int pid = p.Id;
				string tag = $"[{c.Library} {c.Workload} x{n}]";
				p.OutputDataReceived += (_, e) =>
				{
					if (e.Data == null)
					{
						return;
					}

					if (e.Data == IdleMarker)
					{
						idle[pid] = true;
					}

					Console.WriteLine($"{tag} {e.Data}");
				};
				p.ErrorDataReceived += (_, e) =>
				{
					if (e.Data != null)
					{
						Console.Error.WriteLine($"{tag} {e.Data}");
					}
				};
				p.BeginOutputReadLine();
				p.BeginErrorReadLine();
				running.Add((p, file, c, n));
			}
		}

		var deadline = DateTime.UtcNow.AddSeconds(timeout);
		foreach (var r in running)
		{
			if (!r.Process.WaitForExit(Math.Max(1, (int)(deadline - DateTime.UtcNow).TotalMilliseconds)))
			{
				r.Process.Kill(entireProcessTree: true);
			}

			Reap(r.Process, r.Case, r.Workers, ref failures);
		}

		var results = new List<MemoryResult>();
		foreach (var c in selected)
		{
			foreach (int n in workers)
			{
				string file = Path.Combine(partsDir, $"{Slug(c.Library)}-{Slug(c.Workload)}-{n}.json");
				results.Add(File.Exists(file)
					? JsonSerializer.Deserialize<MemoryResult>(File.ReadAllText(file), Json)!
					: new MemoryResult { Library = c.Library, Workload = c.Workload, Workers = n, Error = "the child process wrote no result (crashed or timed out)" });
			}
		}

		string json = Path.Combine(outDir, $"memory-{Slug(label)}.json");
		File.WriteAllText(json, JsonSerializer.Serialize(results, Json));
		WriteReport(outDir, new[] { json }, opts.GetValueOrDefault("meta"));
		Console.WriteLine($"Wrote {json} and {Path.Combine(outDir, "memory-report.md")}");
		return failures == 0 && results.All(r => r.Error == null) ? 0 : 1;
	}

	/// <summary>
	/// Child: runs one case on N dedicated worker threads, samples the process every 10 ms, idles, and writes one
	/// <see cref="MemoryResult"/> to --result.
	/// </summary>
	/// <param name="cases">The cases this runner provides.</param>
	/// <param name="opts">Command-line options.</param>
	/// <returns>The exit code.</returns>
	public static int RunChild(IReadOnlyList<MemoryCase> cases, IReadOnlyDictionary<string, string> opts)
	{
		string library = opts["library"];
		string workload = opts["workload"];
		int workers = int.Parse(opts["workers"], CultureInfo.InvariantCulture);
		string resultFile = opts["result"];
		double[] idleSeconds = (opts.GetValueOrDefault("idle") ?? "15,60").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => double.Parse(s, CultureInfo.InvariantCulture)).OrderBy(s => s).ToArray();
		var c = cases.Single(x => x.Library == library && x.Workload == workload);
		int iterations = opts.GetValueOrDefault("iterations") is { } it ? int.Parse(it, CultureInfo.InvariantCulture) : c.Iterations;

		var result = new MemoryResult
		{
			Library = library,
			Workload = workload,
			Workers = workers,
			Iterations = iterations,
			Note = c.Note,
			Gc = $"{(System.Runtime.GCSettings.IsServerGC ? "server" : "workstation")}, {(System.Runtime.GCSettings.LatencyMode == System.Runtime.GCLatencyMode.Batch ? "non-concurrent" : "concurrent")}",
			Os = RuntimeInformation.OSDescription,
			Runtime = RuntimeInformation.FrameworkDescription,
			ProcessorCount = Environment.ProcessorCount,
			GcAvailableBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
		};

		IMemoryWorker[] state = Array.Empty<IMemoryWorker>();
		try
		{
			// Set-up: inputs, fonts, paths. Then one warm-up operation, so that the library has loaded its code and
			// native modules before the start snapshot (the OS peaks include it).
			state = Enumerable.Range(0, workers).Select(_ => c.Create()).ToArray();
			state[0].Run(0);
			FullCollect();
			result.Start = Snapshot.Take();

			using var sampler = new Sampler();
			long allocated = GC.GetTotalAllocatedBytes(precise: true);
			int[] gcBefore = { GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2) };
			Exception? error = null;
			using var barrier = new Barrier(workers + 1);
			var threads = new Thread[workers];
			for (int w = 0; w < workers; w++)
			{
				int index = w;
				threads[w] = new Thread(() =>
				{
					barrier.SignalAndWait();
					try
					{
						for (int i = 0; i < iterations && Volatile.Read(ref error) == null; i++)
						{
							state[index].Run((index * 7) + i);
						}
					}
					catch (Exception e)
					{
						Interlocked.CompareExchange(ref error, e, null);
					}
				}, maxStackSize: 16 << 20) { IsBackground = true, Name = "memory-worker-" + w };
				threads[w].Start();
			}

			barrier.SignalAndWait();
			var sw = Stopwatch.StartNew();
			foreach (var t in threads)
			{
				t.Join();
			}

			sw.Stop();
			sampler.Stop();
			if (error != null)
			{
				throw new InvalidOperationException("an operation failed: " + error.GetType().Name + ": " + error.Message, error);
			}

			result.Seconds = sw.Elapsed.TotalSeconds;
			result.Operations = (long)workers * iterations;
			result.MsPerOp = sw.Elapsed.TotalMilliseconds * workers / result.Operations;
			result.OpsPerSecond = result.Operations / sw.Elapsed.TotalSeconds;
			result.AllocatedPerOp = (GC.GetTotalAllocatedBytes(precise: true) - allocated) / result.Operations;
			result.Gen0 = GC.CollectionCount(0) - gcBefore[0];
			result.Gen1 = GC.CollectionCount(1) - gcBefore[1];
			result.Gen2 = GC.CollectionCount(2) - gcBefore[2];
			result.PeakWorkingSet = sampler.PeakWorkingSet;
			result.PeakPrivate = sampler.PeakPrivate;
			result.PeakManaged = sampler.PeakManaged;
			result.Samples = sampler.Count;
			result.After = Snapshot.Take();
			result.OsPeakWorkingSet = Snapshot.OsPeakWorkingSet();
			result.OsPeakPrivate = Snapshot.OsPeakPrivate();

			// The server case: the work is over, nothing forces a collection, the library's own timers (if any) run.
			Console.WriteLine(IdleMarker);
			Console.Out.Flush();
			var idleClock = Stopwatch.StartNew();
			foreach (double s in idleSeconds)
			{
				var wait = TimeSpan.FromSeconds(s) - idleClock.Elapsed;
				if (wait > TimeSpan.Zero)
				{
					Thread.Sleep(wait);
				}

				var snap = Snapshot.Take();
				snap.Seconds = s;
				result.Idle.Add(snap);
			}

			// For reference: after a forced full, compacting collection (what a test harness would see).
			FullCollect();
			result.AfterFullGc = Snapshot.Take();
		}
		catch (Exception e)
		{
			result.Error = e.GetType().Name + ": " + e.Message;
			Console.Error.WriteLine(e);
		}
		finally
		{
			foreach (var s in state)
			{
				s.Dispose();
			}
		}

		File.WriteAllText(resultFile, JsonSerializer.Serialize(result, Json));
		return result.Error == null ? 0 : 1;
	}

	/// <summary>Merges result files into memory-report.md and memory-report.json in <paramref name="outDir"/>.</summary>
	/// <param name="outDir">The output folder.</param>
	/// <param name="files">memory-*.json files written by <see cref="RunParent"/>.</param>
	/// <param name="metaFile">An optional text file printed at the top (machine, commit).</param>
	public static void WriteReport(string outDir, IEnumerable<string> files, string? metaFile)
	{
		// memory-report.json is this method's own output (a glob over a run folder finds it too).
		var results = files.Where(f => !Path.GetFileName(f).Equals("memory-report.json", StringComparison.OrdinalIgnoreCase))
			.SelectMany(f => JsonSerializer.Deserialize<List<MemoryResult>>(File.ReadAllText(f), Json)!).ToList();
		Directory.CreateDirectory(outDir);
		File.WriteAllText(Path.Combine(outDir, "memory-report.json"), JsonSerializer.Serialize(results, Json));

		var md = new StringBuilder();
		md.AppendLine("# Process memory comparison").AppendLine();
		if (metaFile != null && File.Exists(metaFile))
		{
			md.AppendLine("```").AppendLine(File.ReadAllText(metaFile).Trim()).AppendLine("```").AppendLine();
		}

		var first = results.FirstOrDefault(r => r.Error == null) ?? results.FirstOrDefault();
		if (first != null)
		{
			md.AppendLine(CultureInfo.InvariantCulture, $"{first.Os}, {first.Runtime}, {first.ProcessorCount} logical cores, GC {first.Gc}, {Mb(first.GcAvailableBytes)} MB available to the GC. One process per library, workload and worker count; MB = 2^20 bytes.").AppendLine();
		}

		md.AppendLine(Legend).AppendLine();
		double[] idles = results.SelectMany(r => r.Idle.Select(i => i.Seconds)).Distinct().OrderBy(s => s).ToArray();
		foreach (string workload in Workloads.Concat(results.Select(r => r.Workload)).Distinct())
		{
			var rows = results.Where(r => r.Workload == workload)
				.OrderBy(r => r.Workers).ThenBy(r => LibraryOrder(r.Library)).ThenBy(r => r.Library, StringComparer.Ordinal).ToList();
			if (rows.Count == 0)
			{
				continue;
			}

			md.AppendLine(CultureInfo.InvariantCulture, $"## {workload}").AppendLine();
			md.AppendLine("Work phase (peaks sampled every 10 ms while the workers run):").AppendLine();
			md.AppendLine("| Library | Workers | Ops | ms/op | ops/s | Start WS | Peak WS | Peak private | OS peak WS | OS peak private | Peak managed | Managed alloc/op | GC 0/1/2 |");
			md.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
			foreach (var r in rows)
			{
				if (r.Error != null)
				{
					md.AppendLine(CultureInfo.InvariantCulture, $"| {r.Library} | {r.Workers} | failed: {Escape(r.Error)} | | | | | | | | | | |");
					continue;
				}

				md.AppendLine(CultureInfo.InvariantCulture, $"| {r.Library} | {r.Workers} | {r.Operations} | {r.MsPerOp:0.0} | {r.OpsPerSecond:0.0} | {Mb(r.Start?.WorkingSet)} | **{Mb(r.PeakWorkingSet)}** | **{Mb(r.PeakPrivate)}** | {Mb(r.OsPeakWorkingSet)} | {Mb(r.OsPeakPrivate)} | {Mb(r.PeakManaged)} | {Mb(r.AllocatedPerOp, 2)} | {r.Gen0}/{r.Gen1}/{r.Gen2} |");
			}

			md.AppendLine().AppendLine("Retention (working set / private bytes / managed heap, MB):").AppendLine();
			var head = new StringBuilder("| Library | Workers | Right after the work |");
			var sep = new StringBuilder("|---|---:|---:|");
			foreach (double s in idles)
			{
				head.Append(CultureInfo.InvariantCulture, $" After {s:0.#} s idle, no GC |");
				sep.Append("---:|");
			}

			head.Append(" After a forced full GC |");
			sep.Append("---:|");
			md.AppendLine(head.ToString()).AppendLine(sep.ToString());
			foreach (var r in rows.Where(r => r.Error == null))
			{
				var line = new StringBuilder();
				line.Append(CultureInfo.InvariantCulture, $"| {r.Library} | {r.Workers} | {Triple(r.After)} |");
				foreach (double s in idles)
				{
					line.Append(CultureInfo.InvariantCulture, $" {Triple(r.Idle.FirstOrDefault(i => i.Seconds == s))} |");
				}

				line.Append(CultureInfo.InvariantCulture, $" {Triple(r.AfterFullGc)} |");
				md.AppendLine(line.ToString());
			}

			var notes = rows.Where(r => !string.IsNullOrEmpty(r.Note)).Select(r => (r.Library, r.Note)).Distinct().ToList();
			if (notes.Count > 0)
			{
				md.AppendLine();
				foreach (var (lib, note) in notes)
				{
					md.AppendLine(CultureInfo.InvariantCulture, $"- {lib}: {note}");
				}
			}

			md.AppendLine();
		}

		File.WriteAllText(Path.Combine(outDir, "memory-report.md"), md.ToString());
	}

	/// <summary>The explanation of the columns, printed under the title of the report.</summary>
	private const string Legend = """
		How to read it:

		- **Process isolation.** The runner launches itself once per (library, workload, workers): libraries never share a
		  process, a pool, a cache or a native heap. Each worker is a dedicated thread with its own objects (canvas, fonts,
		  paths); only the immutable inputs (file bytes, geometry) are shared. One operation is one server request: it
		  creates, uses and disposes its own images.
		- **Start WS**: working set after the set-up, one warm-up operation and a full GC (runtime, library code and
		  native modules, inputs, per-worker fonts and paths).
		- **Peak WS / Peak private**: the highest values sampled every 10 ms by a background thread while the workers run.
		  Working set = resident memory (Windows working set, Linux VmRSS). Private = Windows private bytes (commit charge,
		  `PrivateMemorySize64`); on Linux the resident anonymous memory (`RssAnon` of /proc/self/status), which is what
		  the process itself allocated and keeps in RAM (Linux has no per-process commit charge). Short spikes between two
		  samples can be missed.
		- **OS peak WS / OS peak private**: the operating system's own high-water marks for the whole process life (set-up
		  included): Windows `PeakWorkingSet64` and `PeakPagedMemorySize64` (peak commit), Linux `VmHWM` (no peak private).
		- **Peak managed**: highest `GC.GetTotalMemory(false)` sampled (managed objects including garbage not yet collected).
		  **Managed alloc/op**: `GC.GetTotalAllocatedBytes` per operation. These two are all that BenchmarkDotNet's
		  "Allocated" column sees; native libraries (GDI+, SkiaSharp, NetVips, Magick.NET, MagicScaler) and pooled
		  memory (SDM's large-array pool) allocate mostly outside them, hence the process columns.
		- **GC 0/1/2**: collections during the work phase.
		- **Retention**: working set / private bytes / managed heap (`GC.GetTotalMemory(false)`) right after the last
		  operation, then after idling (the server case: nothing forces a collection; a library's own timers may trim its
		  pools, the GC only runs if something allocates), then after a forced full compacting GC (for reference: a pool
		  that keeps its buffers keeps them across a GC too).
		- **ms/op**: wall time of the work phase × workers / operations (the mean time one operation takes on one worker);
		  **ops/s**: operations / wall time. Times are measured while the sampler runs and are less precise than the
		  BenchmarkDotNet suites; use them to relate memory to throughput, not as the speed comparison.

		Caveats: every library runs with its default memory settings (SDM's large-array pool with its default budget and
		10 s idle release; GDI+, Skia, libvips and ImageMagick use the native heap and the C runtime keeps freed memory to
		varying degrees). Single-threaded settings of the time suites apply (NetVips concurrency 1 and no operation cache,
		Magick.NET one thread), so the workers are the only parallelism. The GC mode is the runner's (workstation, non-concurrent) unless `--server-gc true`.
		Working sets of different machines and operating systems are not comparable; compare libraries within one table.
		""";

	private static int LibraryOrder(string library)
	{
		string[] order = { "SDM new", "SDM 4.2", "GDI+", "Direct2D", "WIC", "SkiaSharp", "Magick", "NetVips", "MagicScaler" };
		int i = Array.FindIndex(order, o => library.StartsWith(o, StringComparison.Ordinal));
		return i < 0 ? 100 : i;
	}

	private static bool Reap(Process p, MemoryCase c, int workers, ref int failures)
	{
		if (!p.HasExited)
		{
			return false;
		}

		p.WaitForExit();
		if (p.ExitCode != 0)
		{
			failures++;
			Console.Error.WriteLine($"[{c.Library} {c.Workload} x{workers}] exited with {p.ExitCode}");
		}

		p.Dispose();
		return true;
	}

	private static Process StartChild(MemoryCase c, int workers, string resultFile, IReadOnlyDictionary<string, string> opts)
	{
		string host = Environment.ProcessPath ?? "dotnet";
		var psi = new ProcessStartInfo(host)
		{
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
		};

		// Started as "dotnet DrawingBenchmarks.dll": run the same assembly again.
		if (Path.GetFileNameWithoutExtension(host).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
		{
			psi.ArgumentList.Add(Assembly.GetEntryAssembly()!.Location);
		}

		foreach (string a in new[] { "memory-child", "--library", c.Library, "--workload", c.Workload, "--workers", workers.ToString(CultureInfo.InvariantCulture), "--result", resultFile })
		{
			psi.ArgumentList.Add(a);
		}

		foreach (string key in new[] { "label", "iterations", "idle" })
		{
			if (opts.GetValueOrDefault(key) is { } v)
			{
				psi.ArgumentList.Add("--" + key);
				psi.ArgumentList.Add(v);
			}
		}

		if (opts.GetValueOrDefault("server-gc") is "true" or "1")
		{
			psi.Environment["DOTNET_gcServer"] = "1";
			psi.Environment["DOTNET_gcConcurrent"] = "1";
		}

		return Process.Start(psi) ?? throw new InvalidOperationException("cannot start " + host);
	}

	private static void FullCollect()
	{
		GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
		GC.WaitForPendingFinalizers();
		GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
		Thread.Sleep(200);
	}

	private static string[]? List(IReadOnlyDictionary<string, string> opts, string key)
		=> opts.GetValueOrDefault(key) is { Length: > 0 } v ? v.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) : null;

	private static string Slug(string s) => new string(s.Select(c => char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : '-').ToArray());

	private static string Mb(long? bytes, int decimals = 0)
		=> bytes is long b ? (b / 1048576.0).ToString(decimals == 0 ? "0" : "0.00", CultureInfo.InvariantCulture) : "-";

	private static string Triple(Snapshot? s)
		=> s == null ? "-" : $"{Mb(s.WorkingSet)} / {Mb(s.Private)} / {Mb(s.Managed)}";

	private static string Escape(string s) => s.Replace("|", "/", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);
}

/// <summary>The result of one child process (one library, workload and worker count).</summary>
public sealed class MemoryResult
{
	/// <summary>Gets or sets the library label.</summary>
	public string Library { get; set; } = string.Empty;

	/// <summary>Gets or sets the workload.</summary>
	public string Workload { get; set; } = string.Empty;

	/// <summary>Gets or sets the number of parallel workers.</summary>
	public int Workers { get; set; }

	/// <summary>Gets or sets the operations per worker.</summary>
	public int Iterations { get; set; }

	/// <summary>Gets or sets the error, or null.</summary>
	public string? Error { get; set; }

	/// <summary>Gets or sets what the library does for this workload.</summary>
	public string? Note { get; set; }

	/// <summary>Gets or sets the GC mode.</summary>
	public string? Gc { get; set; }

	/// <summary>Gets or sets the operating system.</summary>
	public string? Os { get; set; }

	/// <summary>Gets or sets the .NET runtime.</summary>
	public string? Runtime { get; set; }

	/// <summary>Gets or sets the logical processor count.</summary>
	public int ProcessorCount { get; set; }

	/// <summary>Gets or sets the memory available to the GC (physical memory or the container/heap limit).</summary>
	public long GcAvailableBytes { get; set; }

	/// <summary>Gets or sets the wall time of the work phase.</summary>
	public double Seconds { get; set; }

	/// <summary>Gets or sets the operations run.</summary>
	public long Operations { get; set; }

	/// <summary>Gets or sets the mean time of one operation on one worker.</summary>
	public double MsPerOp { get; set; }

	/// <summary>Gets or sets the throughput.</summary>
	public double OpsPerSecond { get; set; }

	/// <summary>Gets or sets the managed bytes allocated per operation.</summary>
	public long AllocatedPerOp { get; set; }

	/// <summary>Gets or sets the Gen0 collections during the work.</summary>
	public int Gen0 { get; set; }

	/// <summary>Gets or sets the Gen1 collections during the work.</summary>
	public int Gen1 { get; set; }

	/// <summary>Gets or sets the Gen2 collections during the work.</summary>
	public int Gen2 { get; set; }

	/// <summary>Gets or sets the number of samples taken.</summary>
	public int Samples { get; set; }

	/// <summary>Gets or sets the sampled peak working set.</summary>
	public long PeakWorkingSet { get; set; }

	/// <summary>Gets or sets the sampled peak private bytes.</summary>
	public long PeakPrivate { get; set; }

	/// <summary>Gets or sets the sampled peak managed heap.</summary>
	public long PeakManaged { get; set; }

	/// <summary>Gets or sets the operating system's peak working set of the process.</summary>
	public long? OsPeakWorkingSet { get; set; }

	/// <summary>Gets or sets the operating system's peak private bytes (Windows peak commit).</summary>
	public long? OsPeakPrivate { get; set; }

	/// <summary>Gets or sets the snapshot after the set-up.</summary>
	public Snapshot? Start { get; set; }

	/// <summary>Gets or sets the snapshot right after the work.</summary>
	public Snapshot? After { get; set; }

	/// <summary>Gets the snapshots while idling.</summary>
	public List<Snapshot> Idle { get; init; } = new();

	/// <summary>Gets or sets the snapshot after a forced full GC.</summary>
	public Snapshot? AfterFullGc { get; set; }
}

/// <summary>Process memory at one moment.</summary>
public sealed class Snapshot
{
	/// <summary>Gets or sets the idle time of the snapshot (idle snapshots only).</summary>
	public double Seconds { get; set; }

	/// <summary>Gets or sets the working set (resident memory).</summary>
	public long WorkingSet { get; set; }

	/// <summary>Gets or sets the private bytes (Windows commit charge; Linux RssAnon).</summary>
	public long Private { get; set; }

	/// <summary>Gets or sets GC.GetTotalMemory(false).</summary>
	public long Managed { get; set; }

	/// <summary>Gets or sets the memory the GC has committed.</summary>
	public long GcCommitted { get; set; }

	/// <summary>Takes a snapshot of the current process.</summary>
	/// <returns>The snapshot.</returns>
	public static Snapshot Take()
	{
		var (ws, priv) = ProcessCounters.Read();
		return new Snapshot
		{
			WorkingSet = ws,
			Private = priv,
			Managed = GC.GetTotalMemory(false),
			GcCommitted = GC.GetGCMemoryInfo().TotalCommittedBytes,
		};
	}

	/// <summary>Returns the operating system's peak working set of this process.</summary>
	/// <returns>Bytes, or null when unknown.</returns>
	public static long? OsPeakWorkingSet()
	{
		if (OperatingSystem.IsLinux())
		{
			return ProcessCounters.ReadStatus("VmHWM");
		}

		using var p = Process.GetCurrentProcess();
		return p.PeakWorkingSet64;
	}

	/// <summary>Returns the operating system's peak private bytes (Windows peak commit) of this process.</summary>
	/// <returns>Bytes, or null when unknown (Linux).</returns>
	public static long? OsPeakPrivate()
	{
		if (!OperatingSystem.IsWindows())
		{
			return null;
		}

		using var p = Process.GetCurrentProcess();
		return p.PeakPagedMemorySize64;
	}
}

/// <summary>Reads the working set and private bytes of this process with little overhead.</summary>
internal static class ProcessCounters
{
	private static readonly byte[] Buffer = new byte[8192];
	private static readonly object Sync = new();
	private static Process? process;

	/// <summary>Reads (working set, private bytes).</summary>
	/// <returns>Bytes.</returns>
	public static (long WorkingSet, long Private) Read()
	{
		if (OperatingSystem.IsLinux())
		{
			lock (Sync)
			{
				int n = ReadProcStatus();
				return (Field(n, "VmRSS:"u8), Field(n, "RssAnon:"u8));
			}
		}

		lock (Sync)
		{
			process ??= Process.GetCurrentProcess();
			process.Refresh();
			return (process.WorkingSet64, process.PrivateMemorySize64);
		}
	}

	/// <summary>Reads one kB field of /proc/self/status.</summary>
	/// <param name="name">The field name without the colon.</param>
	/// <returns>Bytes.</returns>
	public static long ReadStatus(string name)
	{
		lock (Sync)
		{
			int n = ReadProcStatus();
			return Field(n, Encoding.ASCII.GetBytes(name + ":"));
		}
	}

	private static int ReadProcStatus()
	{
		using var handle = File.OpenHandle("/proc/self/status");
		int total = 0;
		int read;
		while (total < Buffer.Length && (read = RandomAccess.Read(handle, Buffer.AsSpan(total), total)) > 0)
		{
			total += read;
		}

		return total;
	}

	private static long Field(int length, ReadOnlySpan<byte> name)
	{
		var text = Buffer.AsSpan(0, length);
		int at = text.IndexOf(name);
		if (at < 0)
		{
			return 0;
		}

		long value = 0;
		for (int i = at + name.Length; i < text.Length && text[i] != (byte)'\n'; i++)
		{
			if (text[i] is >= (byte)'0' and <= (byte)'9')
			{
				value = (value * 10) + (text[i] - '0');
			}
		}

		return value * 1024;
	}
}

/// <summary>Samples the process every 10 ms on a background thread and keeps the peaks.</summary>
internal sealed class Sampler : IDisposable
{
	private readonly Thread thread;
	private volatile bool stop;

	/// <summary>Initializes a new instance of the <see cref="Sampler"/> class and starts sampling.</summary>
	public Sampler()
	{
		this.thread = new Thread(this.Loop) { IsBackground = true, Name = "memory-sampler", Priority = ThreadPriority.AboveNormal };
		this.thread.Start();
	}

	/// <summary>Gets the peak working set.</summary>
	public long PeakWorkingSet { get; private set; }

	/// <summary>Gets the peak private bytes.</summary>
	public long PeakPrivate { get; private set; }

	/// <summary>Gets the peak managed heap.</summary>
	public long PeakManaged { get; private set; }

	/// <summary>Gets the number of samples.</summary>
	public int Count { get; private set; }

	/// <summary>Stops sampling (after a last sample).</summary>
	public void Stop()
	{
		this.stop = true;
		this.thread.Join();
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		if (!this.stop)
		{
			this.Stop();
		}
	}

	private void Loop()
	{
		while (true)
		{
			bool last = this.stop;
			var (ws, priv) = ProcessCounters.Read();
			long managed = GC.GetTotalMemory(false);
			this.PeakWorkingSet = Math.Max(this.PeakWorkingSet, ws);
			this.PeakPrivate = Math.Max(this.PeakPrivate, priv);
			this.PeakManaged = Math.Max(this.PeakManaged, managed);
			this.Count++;
			if (last)
			{
				return;
			}

			Thread.Sleep(10);
		}
	}
}
