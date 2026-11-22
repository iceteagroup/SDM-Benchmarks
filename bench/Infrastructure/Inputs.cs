// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DrawingBenchmarks;

/// <summary>
/// Locates the benchmark inputs prepared by prepare.py (tests/.cache/bench/) and turns the vector data into canvas
/// coordinates shared by every implementation, so that each library draws exactly the same geometry.
/// </summary>
public static class Inputs
{
	private static string? root;

	/// <summary>
	/// Gets the input folder: $BENCH_INPUTS, or tests/.cache/bench found by walking up from the current directory and
	/// from the application folder.
	/// </summary>
	public static string Root => root ??= FindRoot();

	/// <summary>
	/// Gets the number of photos in the LoadResizeSave set: Environment.ProcessorCount (as in the original benchmark),
	/// at most the 8 photos prepared.
	/// </summary>
	public static int LoadResizeSaveCount => Math.Clamp(Environment.ProcessorCount, 1, 8);

	/// <summary>
	/// Gets the photos of the LoadResizeSave set (full paths).
	/// </summary>
	public static string[] LoadResizeSaveFiles =>
		Directory.GetFiles(Path.Combine(Root, "lrs"), "*.jpg").OrderBy(f => f, StringComparer.Ordinal).Take(LoadResizeSaveCount).ToArray();

	/// <summary>
	/// Gets the photo of the throughput suite's LoadResizeSave unit (2892x2496, baseline): every worker processes it.
	/// </summary>
	public static string ThroughputPhoto =>
		Directory.GetFiles(Path.Combine(Root, "lrs"), "07-*.jpg").Single();

	/// <summary>
	/// Gets the JPEG encode cases: name and file (decoded once, then encoded).
	/// </summary>
	public static readonly string[] EncodeImages =
	{
		"large.jpg", "small-444.jpg", "mid-420-exif.jpg", "large-badrst-progressive.jpg", "adobergb-icc.jpg", "cmyk.jpg", "ycck.jpg",
	};

	/// <summary>
	/// Gets the five images of the aggregate decode benchmark.
	/// </summary>
	public static readonly string[] DecodeImages =
	{
		"small-mono.jpg", "mid-420-exif.jpg", "small-444.jpg", "mid-420-progressive.jpg", "huge-420-exif.jpg",
	};

	/// <summary>
	/// Gets the photo used by the processing benchmarks (2048x1365).
	/// </summary>
	public static string ProcessingImage => Jpeg("mid-420-exif.jpg");

	/// <summary>
	/// Returns the full path of a JPEG test image.
	/// </summary>
	public static string Jpeg(string name) => Path.Combine(Root, "jpeg", name);

	/// <summary>
	/// Gets the font family used by the text benchmarks: $BENCH_FONT, else Arial on Windows and macOS and DejaVu Sans on Linux.
	/// </summary>
	public static string FontFamily =>
		Environment.GetEnvironmentVariable("BENCH_FONT") is { Length: > 0 } f ? f : (OperatingSystem.IsWindows() || OperatingSystem.IsMacOS() ? "Arial" : "DejaVu Sans");

	/// <summary>
	/// Gets the font file used where a library needs a file (SkiaSharp), or null to use the system family:
	/// $BENCH_FONT_FILE (the Android harness ships DejaVu Sans with its inputs), else the system's.
	/// </summary>
	public static string? FontFile
	{
		get
		{
			if (Environment.GetEnvironmentVariable("BENCH_FONT_FILE") is { Length: > 0 } file && File.Exists(file))
			{
				return file;
			}

			string[] candidates = OperatingSystem.IsWindows()
				? new[] { @"C:\Windows\Fonts\arial.ttf" }
				: OperatingSystem.IsMacOS()
					? new[] { "/System/Library/Fonts/Supplemental/Arial.ttf", "/Library/Fonts/Arial.ttf" }
					: new[] { "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf" };
			return candidates.FirstOrDefault(File.Exists);
		}
	}

	/// <summary>
	/// Computes the LoadResizeSave target size: the longest side becomes <paramref name="max"/>, aspect ratio kept.
	/// </summary>
	public static (int Width, int Height) FitInside(int width, int height, int max = 150)
	{
		if (width >= height)
		{
			return (max, Math.Max(1, (int)Math.Round(height * (double)max / width)));
		}

		return (Math.Max(1, (int)Math.Round(width * (double)max / height)), max);
	}

	/// <summary>
	/// Loads one FillPolygon case: "all-states" (7200x4800), "mississippi" or "utah" (1000x1000). Each state is a list
	/// of rings, each ring a flat x0,y0,x1,y1,... array in canvas pixels.
	/// </summary>
	public static PolygonScene LoadStates(string scene)
	{
		using var doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root, "geo", "us-states.json")));
		var states = new List<(string Name, List<double[]> Rings)>();
		foreach (var s in doc.RootElement.EnumerateArray())
		{
			string name = s.GetProperty("name").GetString()!;
			if (scene != "all-states" && !string.Equals(name, scene, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			var rings = new List<double[]>();
			foreach (var ring in s.GetProperty("rings").EnumerateArray())
			{
				var pts = new double[ring.GetArrayLength() * 2];
				int i = 0;
				foreach (var p in ring.EnumerateArray())
				{
					pts[i++] = p[0].GetDouble();
					pts[i++] = p[1].GetDouble();
				}

				rings.Add(pts);
			}

			states.Add((name, rings));
		}

		if (states.Count == 0)
		{
			throw new InvalidOperationException("Unknown state scene " + scene);
		}

		int w = scene == "all-states" ? 7200 : 1000, h = scene == "all-states" ? 4800 : 1000;
		var all = states.SelectMany(s => s.Rings);
		var project = Projection(all, w, h);
		return new PolygonScene(w, h, states.Select(s => s.Rings.Select(project).ToArray()).ToArray());
	}

	/// <summary>
	/// Loads the road map (Natural Earth roads and urban areas, see README.md) on a 2000x1500 canvas.
	/// </summary>
	public static MapScene LoadMap()
	{
		using var doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root, "geo", "map-france.json")));
		var box = doc.RootElement.GetProperty("box").EnumerateArray().Select(e => e.GetDouble()).ToArray();
		var roads = new List<(float Width, double[] Points)>();
		foreach (var r in doc.RootElement.GetProperty("roads").EnumerateArray())
		{
			roads.Add((r.GetProperty("w").GetSingle(), Flatten(r.GetProperty("pts"))));
		}

		var urban = new List<List<double[]>>();
		foreach (var poly in doc.RootElement.GetProperty("urban").EnumerateArray())
		{
			urban.Add(poly.EnumerateArray().Select(Flatten).ToList());
		}

		const int W = 2000, H = 1500;
		var frame = new[] { new[] { box[0], box[1], box[2], box[3] } };
		var project = Projection(frame, W, H);
		return new MapScene(
			W,
			H,
			urban.Select(p => p.Select(project).ToArray()).ToArray(),
			roads.Select(r => new MapRoad(r.Width, project(r.Points))).ToArray());
	}

	private static double[] Flatten(JsonElement pts)
	{
		var a = new double[pts.GetArrayLength() * 2];
		int i = 0;
		foreach (var p in pts.EnumerateArray())
		{
			a[i++] = p[0].GetDouble();
			a[i++] = p[1].GetDouble();
		}

		return a;
	}

	/// <summary>
	/// An equirectangular projection (x scaled by cos of the mid latitude) that fits the rings' bounds into the canvas
	/// with a 2% margin.
	/// </summary>
	private static Func<double[], float[]> Projection(IEnumerable<double[]> rings, int width, int height)
	{
		double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
		foreach (var r in rings)
		{
			for (int i = 0; i < r.Length; i += 2)
			{
				minX = Math.Min(minX, r[i]);
				maxX = Math.Max(maxX, r[i]);
				minY = Math.Min(minY, r[i + 1]);
				maxY = Math.Max(maxY, r[i + 1]);
			}
		}

		double kx = Math.Cos((minY + maxY) / 2 * Math.PI / 180);
		double sw = (maxX - minX) * kx, sh = maxY - minY;
		double scale = Math.Min(width * 0.96 / sw, height * 0.96 / sh);
		double ox = (width - sw * scale) / 2, oy = (height - sh * scale) / 2;
		return r =>
		{
			var o = new float[r.Length];
			for (int i = 0; i < r.Length; i += 2)
			{
				o[i] = (float)(ox + (r[i] - minX) * kx * scale);
				o[i + 1] = (float)(oy + (maxY - r[i + 1]) * scale);
			}

			return o;
		};
	}

	private static string FindRoot()
	{
		string? env = Environment.GetEnvironmentVariable("BENCH_INPUTS");
		if (!string.IsNullOrEmpty(env))
		{
			return Path.GetFullPath(env);
		}

		foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
		{
			for (var d = new DirectoryInfo(start); d != null; d = d.Parent)
			{
				string c = Path.Combine(d.FullName, "tests", ".cache", "bench");
				if (File.Exists(Path.Combine(c, "manifest.json")))
				{
					return c;
				}

				c = Path.Combine(d.FullName, ".cache", "bench");
				if (File.Exists(Path.Combine(c, "manifest.json")))
				{
					return c;
				}
			}
		}

		throw new DirectoryNotFoundException("Benchmark inputs not found: run prepare.py or set BENCH_INPUTS.");
	}
}

/// <summary>
/// A polygon scene: canvas size and, per state, its rings as flat x,y arrays.
/// </summary>
public sealed record PolygonScene(int Width, int Height, float[][][] States);

/// <summary>
/// A road of the map scene: stroke width in pixels and a flat x,y polyline.
/// </summary>
public sealed record MapRoad(float Width, float[] Points);

/// <summary>
/// The map scene: urban areas (rings per area) filled first, then the roads stroked.
/// </summary>
public sealed record MapScene(int Width, int Height, float[][][] Urban, MapRoad[] Roads);
