// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Vortice.Direct2D1;
using Vortice.WIC;

namespace DrawingBenchmarks;

/// <summary>
/// The memory suite's cases for Direct2D (DrawText, MapRender) and WIC (LoadResizeSave, JpegDecode), the same workloads
/// as <c>SystemDrawing/MemoryCases.cs</c>. Every worker has its own D3D11 device and Direct2D device context; every
/// operation creates its own canvas (render-target texture, staging texture, CPU buffer), draws, reads the pixels back
/// and releases it, like the System.Drawing request that creates and disposes a Bitmap. On a GPU the textures live in
/// video memory, which the process counters do not see; on WARP they are process memory.
/// </summary>
public static class MemoryCases
{
	private static readonly Lazy<string[]> Photos = new(() => Directory.GetFiles(Path.Combine(Inputs.Root, "lrs"), "*.jpg").OrderBy(f => f, StringComparer.Ordinal).ToArray());
	private static readonly Lazy<byte[]> LargeJpeg = new(() => File.ReadAllBytes(Inputs.Jpeg("large.jpg")));
	private static readonly Lazy<MapScene> Map = new(Inputs.LoadMap);

	/// <summary>Returns the cases of this runner.</summary>
	/// <returns>The cases.</returns>
	public static IReadOnlyList<MemoryCase> All() => new List<MemoryCase>
	{
		new("WIC", "LoadResizeSave", () => new WicLoadResizeSave(), 16, "WIC decoder, IWICBitmapScaler HighQualityCubic to fit 150x150, WIC JPEG encoder q75; the eight LRS photos in turn"),
		new("WIC", "JpegDecode", () => new WicDecode(), 6, "WIC decoder on a memory stream of large.jpg, CopyPixels of the whole frame (full decode)"),
		new("Direct2D", "DrawText", () => new D2DTextWorker(), 40, "new 800x600 D3D11 texture target + staging texture, 26 lines of DirectWrite DrawText, read back into a new CPU buffer; one D3D11 device per worker (" + D2D.Info.Kind + ")"),
		new("Direct2D", "MapRender", () => new D2DMapWorker(), 8, "new 2000x1500 D3D11 texture target + staging texture, urban areas filled, roads stroked 1-3 px round, read back into a new CPU buffer; one D3D11 device per worker (" + D2D.Info.Kind + ")"),
	};

	private sealed class WicLoadResizeSave : IMemoryWorker
	{
		private readonly MemoryStream output = new();
		private readonly IWICImagingFactory wic = new();

		public void Run(int index)
		{
			string[] files = Photos.Value;
			this.output.SetLength(0);
			WicOps.LoadResizeSave(this.wic, files[index % files.Length], this.output);
		}

		public void Dispose()
		{
			this.output.Dispose();
			this.wic.Dispose();
		}
	}

	private sealed class WicDecode : IMemoryWorker
	{
		private readonly IWICImagingFactory wic = new();

		public void Run(int index) => WicOps.Decode(this.wic, LargeJpeg.Value);

		public void Dispose() => this.wic.Dispose();
	}

	private sealed class D2DTextWorker : IMemoryWorker
	{
		private readonly D2DCanvas canvas = new(1, 1);
		private readonly D2DText text = new();
		private readonly ID2D1SolidColorBrush black;

		public D2DTextWorker() => this.black = this.canvas.Context.CreateSolidColorBrush(D2D.Color(0xFF000000));

		public void Run(int index)
		{
			// A new canvas per request: target texture, staging texture and CPU buffer.
			this.canvas.Resize(Scenes.Width, Scenes.Height);
			var c = this.canvas.Begin();
			var lines = Scenes.TextLines;
			for (int i = 0; i < lines.Length; i++)
			{
				this.text.DrawLine(c, lines[i], 10, 10 + i * Scenes.LineHeight, this.black);
			}

			this.canvas.EndReadback();
			this.canvas.Resize(1, 1);
		}

		public void Dispose()
		{
			this.black.Dispose();
			this.text.Dispose();
			this.canvas.Dispose();
		}
	}

	private sealed class D2DMapWorker : IMemoryWorker
	{
		private readonly D2DCanvas canvas = new(1, 1);
		private readonly ID2D1PathGeometry1[] urban;
		private readonly (ID2D1SolidColorBrush Brush, float Width, ID2D1PathGeometry1 Path)[] roads;
		private readonly ID2D1SolidColorBrush urbanBrush;
		private readonly ID2D1StrokeStyle1 round;

		public D2DMapWorker()
		{
			var map = Map.Value;
			var c = this.canvas.Context;
			this.urban = map.Urban.Select(D2D.Path).ToArray();
			this.urbanBrush = c.CreateSolidColorBrush(D2D.Color(0xFFF0DCC8));
			var brushes = new[] { 1f, 2f, 3f }.ToDictionary(w => w, w => c.CreateSolidColorBrush(D2D.Color(w >= 3 ? 0xFFB22222 : w >= 2 ? 0xFFFF8C00 : 0xFF696969)));
			this.round = D2D.Factory.CreateStrokeStyle(new StrokeStyleProperties1 { StartCap = CapStyle.Round, EndCap = CapStyle.Round, DashCap = CapStyle.Round, LineJoin = LineJoin.Round, MiterLimit = 10 });
			this.roads = map.Roads.Where(r => r.Points.Length >= 4).Select(r => (brushes[r.Width], r.Width, D2D.Poly(r.Points, closed: false))).ToArray();
		}

		public void Run(int index)
		{
			var map = Map.Value;
			this.canvas.Resize(map.Width, map.Height);
			var c = this.canvas.Begin();
			foreach (var p in this.urban)
			{
				c.FillGeometry(p, this.urbanBrush);
			}

			foreach (var (brush, width, path) in this.roads)
			{
				c.DrawGeometry(path, brush, width, this.round);
			}

			this.canvas.EndReadback();
			this.canvas.Resize(1, 1);
		}

		public void Dispose()
		{
			foreach (var p in this.urban)
			{
				p.Dispose();
			}

			foreach (var r in this.roads)
			{
				r.Path.Dispose();
			}

			this.round.Dispose();
			this.canvas.Dispose();
		}
	}
}

/// <summary>
/// The Direct2D runner's case list: which (suite, method, parameters) combinations apply, and the cases that are
/// reported as not applicable (no faithful Direct2D equivalent) instead of being approximated.
/// </summary>
public static class D2DCases
{
	/// <summary>The cases without a faithful Direct2D equivalent: (suite, case, reason).</summary>
	public static readonly (string Suite, string Case, string Reason)[] NotApplicable =
	{
		("DrawShapes", "Case=FillPathGradientBrush", "not applicable: Direct2D has no path gradient brush (only linear and radial gradients); not approximated"),
	};

	/// <summary>
	/// Returns whether a benchmark method applies to the given parameters: in Throughput, Direct2D runs DrawScene and
	/// the UI workloads, WIC runs LoadResizeSave only, and BENCH_D2D_THREADING (per, shared or both; default both)
	/// selects the Direct2D threading modes.
	/// </summary>
	public static bool Applies(string suite, string method, IReadOnlyDictionary<string, object?> parameters)
	{
		if (suite == "Throughput" && parameters.TryGetValue("Workload", out var w))
		{
			bool scene = Equals(w, "DrawScene") || (w is string s && ThroughputCases.IsUi(s));
			if (!method.StartsWith("Direct2D", StringComparison.Ordinal))
			{
				return !scene;
			}

			string mode = (Environment.GetEnvironmentVariable("BENCH_D2D_THREADING") ?? "both").Trim().ToLowerInvariant();
			bool sharedMethod = method.StartsWith("Direct2D_SharedDevice", StringComparison.Ordinal);
			return scene && mode switch
			{
				"per" => !sharedMethod,
				"shared" => sharedMethod,
				"both" or "" => true,
				_ => throw new ArgumentException($"BENCH_D2D_THREADING must be per, shared or both (got '{mode}')."),
			};
		}

		return true;
	}

	/// <summary>Maps the Throughput method names (underscores as spaces) to the report columns.</summary>
	public static readonly (string Method, string Impl)[] ThreadingImpls =
	{
		("Direct2D PerDevice", "Direct2D (per device)"),
		("Direct2D PerDevice Readback", "Direct2D Readback (per device)"),
		("Direct2D SharedDevice", "Direct2D (shared device)"),
		("Direct2D SharedDevice Readback", "Direct2D Readback (shared device)"),
	};

	/// <summary>
	/// Completes the result rows of a run: the device in the note of every Direct2D row, and a "not applicable" row for
	/// each Direct2D variant of the cases above, for every suite of this run.
	/// </summary>
	public static void Finish(List<ResultRow> rows, string run)
	{
		foreach (var r in rows)
		{
			foreach (var (method, impl) in ThreadingImpls)
			{
				if (r.Impl == method)
				{
					r.Impl = impl;
				}
			}
		}

		string device = "device: " + D2D.Info.Kind + " (" + D2D.Info.Adapter + ")";
		foreach (var r in rows.Where(r => r.Impl.StartsWith("Direct2D", StringComparison.Ordinal)))
		{
			r.Note = r.Note == null ? device : r.Note + "; " + device;
		}

		foreach (var (suite, c, reason) in NotApplicable)
		{
			if (rows.Any(r => r.Suite == suite))
			{
				foreach (string impl in new[] { "Direct2D", "Direct2D Readback" })
				{
					rows.Add(new ResultRow { Suite = suite, Case = c, Impl = impl, Run = run, Note = reason });
				}
			}
		}
	}
}
