// Copyright (c) Ice Tea Group LLC.

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Android.Content;
using Android.OS;
using Android.Util;
using Environment = System.Environment;
using DrawingBenchmarks.Host;

namespace DrawingBenchmarks.Droid;

/// <summary>
/// The Android side of a run: copies the bundled inputs out of the APK, points the cases at them (BENCH_INPUTS,
/// BENCH_FONT, BENCH_FONT_FILE), reports the device and build (META lines), initialises the case library and runs it
/// with <see cref="CaseRunner"/>. Everything goes to logcat under the tag BENCH.
/// </summary>
public static class Harness
{
	/// <summary>The logcat tag.</summary>
	public const string Tag = "BENCH";

	/// <summary>Runs the selected cases of one library.</summary>
	public static void Run(Context context, RunnerOptions options)
	{
		string inputs = Path.Combine(context.FilesDir!.AbsolutePath, "inputs");
		CopyAssets(context, "inputs", inputs);
		string font = Path.Combine(inputs, "fonts", "DejaVuSans.ttf");
		Environment.SetEnvironmentVariable("BENCH_INPUTS", inputs);
		Environment.SetEnvironmentVariable("BENCH_FONT", "DejaVu Sans");
		Environment.SetEnvironmentVariable("BENCH_FONT_FILE", font);

		WriteMeta();
		var cases = Assembly.Load(options.AssemblyName);
		Meta("library", CaseRunner.Init(cases, font));

		// ComplexVector reads 4-stress.svg next to the application (AppContext.BaseDirectory), as on the desktop.
		if (options.Library == "sdm")
		{
			try
			{
				string svg = Path.Combine(AppContext.BaseDirectory, "4-stress.svg");
				if (!File.Exists(svg))
				{
					Directory.CreateDirectory(AppContext.BaseDirectory);
					File.Copy(Path.Combine(inputs, "4-stress.svg"), svg);
				}
			}
			catch (Exception e)
			{
				Log.Warn(Tag, $"4-stress.svg not copied to '{AppContext.BaseDirectory}': {e.Message}");
			}
		}

		int n = CaseRunner.Run(cases, options, s => Log.Info(Tag, s), s => Log.Error(Tag, s));
		Log.Info(Tag, $"RAN {n} cases");
	}

	/// <summary>Copies the bundled inputs out of the APK (once per install): the cases read them by path.</summary>
	private static void CopyAssets(Context context, string assetDir, string target)
	{
		var assets = context.Assets!;
		string marker = Path.Combine(target, ".copied");
#pragma warning disable CA1422 // GetPackageInfo(string, int): fine for this purpose on every API level.
		string stamp = context.PackageManager!.GetPackageInfo(context.PackageName!, 0)!.LastUpdateTime.ToString(CultureInfo.InvariantCulture);
#pragma warning restore CA1422
		if (File.Exists(marker) && File.ReadAllText(marker) == stamp)
		{
			return;
		}

		void Copy(string asset, string dest)
		{
			string[] children = assets.List(asset) ?? Array.Empty<string>();
			if (children.Length == 0)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
				using var src = assets.Open(asset);
				using var dst = File.Create(dest);
				src.CopyTo(dst);
				return;
			}

			foreach (string c in children)
			{
				Copy(asset + "/" + c, Path.Combine(dest, c));
			}
		}

		Copy(assetDir, target);
		File.WriteAllText(marker, stamp);
	}

	private static void WriteMeta()
	{
		Meta("device", $"{Build.Manufacturer} {Build.Model} ({Build.Product}, {Build.Hardware})");
		Meta("android", $"Android {Build.VERSION.Release}, API {(int)Build.VERSION.SdkInt}");
		Meta("abi", $"{string.Join(",", Build.SupportedAbis ?? Array.Empty<string>())}; process {RuntimeInformation.ProcessArchitecture}");
		Meta("cpu", $"{Cpu()}, {Environment.ProcessorCount} logical cores");
		bool mono = Type.GetType("Mono.RuntimeStructs") != null || Type.GetType("Mono.Runtime") != null;
		string engine = mono ? "Mono" : System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported ? "CoreCLR" : "NativeAOT";
		Meta("runtime", $"{RuntimeInformation.FrameworkDescription} ({engine}), RID {RuntimeInformation.RuntimeIdentifier}, dynamic code supported {System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported}");
		Meta("build", string.Join(" ", typeof(Harness).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Select(a => $"{a.Key}={a.Value}")));
		Meta("simd", $"Vector128 accelerated {System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated}, Vector256 {System.Runtime.Intrinsics.Vector256.IsHardwareAccelerated}, Vector<T> {System.Numerics.Vector.IsHardwareAccelerated} ({System.Numerics.Vector<byte>.Count} bytes); " +
			$"Sse41 {System.Runtime.Intrinsics.X86.Sse41.IsSupported}, Avx2 {System.Runtime.Intrinsics.X86.Avx2.IsSupported}, AdvSimd {System.Runtime.Intrinsics.Arm.AdvSimd.IsSupported}");
		Meta("gc", $"server {System.Runtime.GCSettings.IsServerGC}, latency {System.Runtime.GCSettings.LatencyMode}");
	}

	private static string Cpu()
	{
		try
		{
			foreach (string line in File.ReadLines("/proc/cpuinfo"))
			{
				int colon = line.IndexOf(':');
				if (colon > 0 && line[..colon].Trim() is "model name" or "Hardware")
				{
					return line[(colon + 1)..].Trim();
				}
			}
		}
		catch (Exception)
		{
		}

		return "CPU name not available";
	}

	private static void Meta(string key, string value) => Log.Info(Tag, $"META {key}: {value}");
}
