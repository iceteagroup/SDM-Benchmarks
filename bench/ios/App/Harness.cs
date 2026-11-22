// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using DrawingBenchmarks.Host;
using Foundation;
using UIKit;

namespace DrawingBenchmarks.Ios;

/// <summary>
/// The iOS side of a run: points the cases at the inputs in the app bundle (BENCH_INPUTS, BENCH_FONT,
/// BENCH_FONT_FILE), reports the device and build (META lines), initialises the case library and runs it with
/// <see cref="CaseRunner"/>. Every line goes to Documents/&lt;run&gt;.log (flushed per line, read by run-device.sh
/// through the app's data container) and to stdout; the run ends with DONE.
/// </summary>
public static class Harness
{
	private static readonly object Gate = new();
	private static StreamWriter? log;

	/// <summary>Gets the app's Documents folder (the results).</summary>
	public static string Documents =>
		NSFileManager.DefaultManager.GetUrls(NSSearchPathDirectory.DocumentDirectory, NSSearchPathDomain.User)[0].Path!;

	/// <summary>Describes the device (UIKit: call on the main thread).</summary>
	public static List<(string Key, string Value)> DeviceMeta()
	{
		var d = UIDevice.CurrentDevice;
		string? sim = Environment.GetEnvironmentVariable("SIMULATOR_MODEL_IDENTIFIER");
		var meta = new List<(string, string)>
		{
			("device", sim != null
				? $"iOS Simulator: {Environment.GetEnvironmentVariable("SIMULATOR_DEVICE_NAME")} ({sim}), runtime {Environment.GetEnvironmentVariable("SIMULATOR_RUNTIME_VERSION")} ({Environment.GetEnvironmentVariable("SIMULATOR_RUNTIME_BUILD_VERSION")}), on host {Sysctl("hw.model")}"
				: $"{d.Model} {Sysctl("hw.machine")} ({Sysctl("hw.model")})"),
			("ios", $"{d.SystemName} {d.SystemVersion}"),
		};
		return meta;
	}

	/// <summary>Runs the selected cases of one library; returns the process exit code.</summary>
	public static int Run(string run, RunnerOptions options, List<(string Key, string Value)> device)
	{
		int code = 0;
		try
		{
			string docs = Documents;
			Directory.CreateDirectory(docs);
			log = new StreamWriter(Path.Combine(docs, run + ".log"), append: false, new UTF8Encoding(false)) { AutoFlush = true };

			string inputs = Path.Combine(NSBundle.MainBundle.ResourcePath!, "inputs");
			string font = Path.Combine(inputs, "fonts", "DejaVuSans.ttf");
			Environment.SetEnvironmentVariable("BENCH_INPUTS", inputs);
			Environment.SetEnvironmentVariable("BENCH_FONT", "DejaVu Sans");
			Environment.SetEnvironmentVariable("BENCH_FONT_FILE", font);

			foreach (var (key, value) in device)
			{
				Meta(key, value);
			}

			WriteMeta();
			var cases = Assembly.Load(options.AssemblyName);
			Meta("library", CaseRunner.Init(cases, font));
			if (!File.Exists(Path.Combine(AppContext.BaseDirectory, "4-stress.svg")))
			{
				Line($"WARN 4-stress.svg not found in '{AppContext.BaseDirectory}'");
			}

			int n = CaseRunner.Run(cases, options, Line, s => Line("ERROR " + s));
			Line($"RAN {n} cases");
			Meta("jit", $"{System.Runtime.JitInfo.GetCompiledMethodCount()} methods JIT-compiled in this process ({System.Runtime.JitInfo.GetCompiledILBytes()} IL bytes, {System.Runtime.JitInfo.GetCompilationTime().TotalMilliseconds:0} ms)");
		}
		catch (Exception e)
		{
			Line("FATAL " + e.ToString().Replace('\n', ' '));
			code = 1;
		}
		finally
		{
			Line("DONE");
			lock (Gate)
			{
				log?.Dispose();
				log = null;
			}
		}

		return code;
	}

	private static void WriteMeta()
	{
		Meta("abi", $"process {RuntimeInformation.ProcessArchitecture}, OS {RuntimeInformation.OSArchitecture}, {RuntimeInformation.OSDescription}");
		long p0 = SysctlNumber("hw.perflevel0.logicalcpu"), p1 = SysctlNumber("hw.perflevel1.logicalcpu");
		string perf = p0 > 0 ? $" ({p0} performance + {p1} efficiency)" : string.Empty;
		Meta("cpu", $"{Cpu()}, {Environment.ProcessorCount} logical cores{perf}, memory {SysctlNumber("hw.memsize") / (1024 * 1024 * 1024)} GB");
		bool mono = Type.GetType("Mono.RuntimeStructs") != null || Type.GetType("Mono.Runtime") != null;
		string engine = mono ? "Mono" : RuntimeFeature.IsDynamicCodeSupported ? "CoreCLR" : "NativeAOT";
		// The feature switches the SDK sets (on iOS DynamicCodeSupport=false unless the interpreter is on), not
		// necessarily the code generation: the "jit" META line after the run counts the methods actually JIT-compiled.
		Meta("runtime", $"{RuntimeInformation.FrameworkDescription} ({engine}), RID {RuntimeInformation.RuntimeIdentifier}, " +
			$"RuntimeFeature.IsDynamicCodeSupported {RuntimeFeature.IsDynamicCodeSupported}, IsDynamicCodeCompiled {RuntimeFeature.IsDynamicCodeCompiled}");
		Meta("build", string.Join(" ", typeof(Harness).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Select(a => $"{a.Key}={a.Value}")));
		Meta("simd", $"Vector128 accelerated {System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated}, Vector256 {System.Runtime.Intrinsics.Vector256.IsHardwareAccelerated}, Vector<T> {System.Numerics.Vector.IsHardwareAccelerated} ({System.Numerics.Vector<byte>.Count} bytes); " +
			$"AdvSimd {System.Runtime.Intrinsics.Arm.AdvSimd.IsSupported}, AdvSimd.Arm64 {System.Runtime.Intrinsics.Arm.AdvSimd.Arm64.IsSupported}");
		Meta("gc", $"server {System.Runtime.GCSettings.IsServerGC}, latency {System.Runtime.GCSettings.LatencyMode}");
	}

	private static string Cpu() =>
		Sysctl("machdep.cpu.brand_string") is { Length: > 0 } brand ? brand : $"CPU name not available ({Sysctl("hw.machine")})";

	private static void Meta(string key, string value) => Line($"META {key}: {value}");

	private static void Line(string s)
	{
		lock (Gate)
		{
			log?.WriteLine(s);
			Console.WriteLine(s);
		}
	}

	[DllImport("/usr/lib/libSystem.dylib", EntryPoint = "sysctlbyname")]
	private static extern unsafe int SysctlByName(byte* name, void* oldp, nuint* oldlenp, void* newp, nuint newlen);

	/// <summary>Reads a string value of sysctl; empty when not available.</summary>
	private static string Sysctl(string name)
	{
		byte[]? v = SysctlRaw(name);
		return v == null ? string.Empty : Encoding.UTF8.GetString(v).TrimEnd('\0').Trim();
	}

	/// <summary>Reads a 32- or 64-bit integer value of sysctl; 0 when not available.</summary>
	private static long SysctlNumber(string name) =>
		SysctlRaw(name) is { } v ? v.Length == 4 ? BitConverter.ToInt32(v, 0) : v.Length == 8 ? BitConverter.ToInt64(v, 0) : 0 : 0;

	private static unsafe byte[]? SysctlRaw(string name)
	{
		byte[] key = Encoding.ASCII.GetBytes(name + "\0");
		fixed (byte* k = key)
		{
			nuint len = 0;
			if (SysctlByName(k, null, &len, null, 0) != 0 || len == 0)
			{
				return null;
			}

			byte[] buf = new byte[(int)len];
			fixed (byte* b = buf)
			{
				if (SysctlByName(k, b, &len, null, 0) != 0)
				{
					return null;
				}
			}

			return buf.AsSpan(0, (int)len).ToArray();
		}
	}
}
