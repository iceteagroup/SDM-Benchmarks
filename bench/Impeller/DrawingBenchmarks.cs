// Copyright (c) Ice Tea Group LLC.

using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using Native = DrawingBenchmarks.Imp;

namespace DrawingBenchmarks;

/// <summary>
/// Base of the Impeller drawing benchmarks: an offscreen <see cref="ImpellerCanvas"/>, cleared to white at the start of
/// every frame. Two methods, like Direct2D: <c>Impeller</c> (build the display list, draw it, wait for the GPU) and
/// <c>Impeller_Readback</c> (the same, then read the frame into memory, which is what SDM and GDI+ produce).
/// Impeller always antialiases (no per-paint switch).
/// </summary>
public abstract class ImpellerCanvasBenchmark : ISaveOutput
{
	/// <summary>Gets the canvas.</summary>
	protected ImpellerCanvas Canvas { get; private set; } = null!;

	/// <summary>Creates the canvas (and its GL and Impeller contexts).</summary>
	protected void CreateCanvas(int width, int height) => this.Canvas = new ImpellerCanvas(width, height);

	/// <summary>Records the scene into the display list builder.</summary>
	protected abstract void Draw(IntPtr dl);

	/// <summary>Build, draw and wait for the GPU.</summary>
	[Benchmark]
	public void Impeller() => this.Frame(readback: false);

	/// <summary>Build, draw and read the pixels back.</summary>
	[Benchmark]
	public void Impeller_Readback() => this.Frame(readback: true);

	/// <summary>One operation: Begin (clear), draw, then end with a GPU wait or a readback.</summary>
	protected virtual void Frame(bool readback)
	{
		this.Draw(this.Canvas.Begin());
		this.End(readback);
	}

	/// <summary>Ends the frame: a GPU wait or a readback.</summary>
	protected void End(bool readback)
	{
		if (readback)
		{
			this.Canvas.EndReadback();
		}
		else
		{
			this.Canvas.EndAndWait();
		}
	}

	/// <summary>Releases the canvas.</summary>
	[GlobalCleanup]
	public virtual void GlobalCleanup() => this.Canvas?.Dispose();

	/// <inheritdoc/>
	public void SaveOutput(string path) => this.Canvas.SavePng(path);
}

/// <summary>
/// FillPolygon: the US states (every ring of a state in one even-odd path), each in its own colour.
/// </summary>
public class FillPolygon : ImpellerCanvasBenchmark
{
	private IntPtr[] paths = Array.Empty<IntPtr>();
	private IntPtr[] paints = Array.Empty<IntPtr>();

	/// <summary>Gets or sets the scene.</summary>
	[Params("all-states", "mississippi", "utah")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Builds the paths and paints.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var scene = Inputs.LoadStates(this.Case);
		this.CreateCanvas(scene.Width, scene.Height);
		this.paths = scene.States.Select(ImpPaint.Rings).ToArray();
		this.paints = scene.States.Select((_, i) => ImpPaint.Fill(Scenes.Colors[i])).ToArray();
	}

	/// <inheritdoc/>
	protected override void Draw(IntPtr dl)
	{
		for (int i = 0; i < this.paths.Length; i++)
		{
			Native.ImpellerDisplayListBuilderDrawPath(dl, this.paths[i], this.paints[i]);
		}
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		foreach (var p in this.paths)
		{
			Native.ImpellerPathRelease(p);
		}

		foreach (var p in this.paints)
		{
			Native.ImpellerPaintRelease(p);
		}

		base.GlobalCleanup();
	}
}

/// <summary>
/// DrawText: the same lines at 16 px, one paragraph (shaped and laid out) per line and frame. Decorated uses the
/// paragraph's underline and line-through decorations. Outlined is not applicable (no glyph outline API).
/// </summary>
public class DrawText : ImpellerCanvasBenchmark
{
	private ImpText text = null!;

	/// <summary>Gets or sets the case.</summary>
	[Params("Plain", "Decorated", "Outlined", "RepeatedGlyphs")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Creates the canvas and registers the font.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		if (this.Case == "Outlined")
		{
			throw new NotSupportedException("Impeller has no API for glyph outlines (reported as not applicable).");
		}

		this.CreateCanvas(Scenes.Width, Scenes.Height);
		this.text = new ImpText();
	}

	/// <inheritdoc/>
	protected override void Draw(IntPtr dl)
	{
		var lines = this.Case == "RepeatedGlyphs" ? Scenes.RepeatedLines : Scenes.TextLines;
		bool decorated = this.Case == "Decorated";
		for (int i = 0; i < lines.Length; i++)
		{
			this.text.Draw(dl, lines[i], 10, 10 + i * Scenes.LineHeight, Scenes.FontPixels, 0xFF000000, decorated);
		}
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		this.text?.Dispose();
		base.GlobalCleanup();
	}
}

/// <summary>
/// DrawShapes (same scenes as the System.Drawing suite). FillPathGradientBrush: Impeller has no path gradient, so (like
/// SkiaSharp) a sweep gradient through the six colours with a white radial centre drawn over it.
/// </summary>
public unsafe class DrawShapes : ImpellerCanvasBenchmark
{
	private IntPtr[] fill = Array.Empty<IntPtr>();
	private IntPtr[] translucent = Array.Empty<IntPtr>();
	private IntPtr[] stroke = Array.Empty<IntPtr>();
	private IntPtr hatch;
	private IntPtr hatchPaint;
	private IntPtr sweepPaint;
	private IntPtr centrePaint;

	/// <summary>Gets or sets the case.</summary>
	[Params("DrawPolygon", "DrawBeziers", "FillRectangle", "FillWithPattern", "FillPathGradientBrush", "EllipseStressTest")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Creates the canvas, paints and the hatch tile.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.CreateCanvas(Scenes.Width, Scenes.Height);
		this.fill = Scenes.Colors.Select(ImpPaint.Fill).ToArray();
		this.translucent = Scenes.Colors.Select(c => ImpPaint.Fill((c & 0xFFFFFF) | 0x80000000)).ToArray();
		this.stroke = Scenes.Colors.Take(100).Select(c => ImpPaint.Stroke(c, 3)).ToArray();

		// An 8x8 diagonal-cross tile (DarkGreen on LightYellow), like GDI+ HatchStyle.DiagonalCross, repeated.
		var tile = new uint[64];
		for (int y = 0; y < 8; y++)
		{
			for (int x = 0; x < 8; x++)
			{
				tile[y * 8 + x] = x == y || x == 7 - y ? 0xFF006400 : 0xFFFFFFE0;
			}
		}

		this.hatch = this.Canvas.CreateTexture(tile, 8, 8);
		this.hatchPaint = Native.ImpellerPaintNew();
		var src = Native.ImpellerColorSourceCreateImageNew(this.hatch, Native.TileMode.Repeat, Native.TileMode.Repeat, Native.Sampling.Nearest, IntPtr.Zero);
		Native.ImpellerPaintSetColorSource(this.hatchPaint, src);
		Native.ImpellerColorSourceRelease(src);

		var colors = Scenes.HexagonColors.Append(Scenes.HexagonColors[0]).Select(Native.Color.From).ToArray();
		var stops = Enumerable.Range(0, colors.Length).Select(i => i / (float)(colors.Length - 1)).ToArray();
		var centre = new Native.Point(400, 300);
		fixed (Native.Color* c = colors)
		fixed (float* s = stops)
		{
			this.sweepPaint = Native.ImpellerPaintNew();
			var sweep = Native.ImpellerColorSourceCreateSweepGradientNew(&centre, 0, 360, (uint)colors.Length, c, s, Native.TileMode.Clamp, IntPtr.Zero);
			Native.ImpellerPaintSetColorSource(this.sweepPaint, sweep);
			Native.ImpellerColorSourceRelease(sweep);
		}

		var white = new[] { Native.Color.From(0xFFFFFFFF), Native.Color.From(0x00FFFFFF) };
		var wstops = new[] { 0f, 1f };
		fixed (Native.Color* c = white)
		fixed (float* s = wstops)
		{
			this.centrePaint = Native.ImpellerPaintNew();
			var radial = Native.ImpellerColorSourceCreateRadialGradientNew(&centre, 280, 2, c, s, Native.TileMode.Clamp, IntPtr.Zero);
			Native.ImpellerPaintSetColorSource(this.centrePaint, radial);
			Native.ImpellerColorSourceRelease(radial);
		}
	}

	/// <inheritdoc/>
	protected override void Draw(IntPtr dl)
	{
		switch (this.Case)
		{
			case "DrawPolygon":
				for (int i = 0; i < Scenes.Polygons.Length; i++)
				{
					var path = ImpPaint.Poly(Scenes.Polygons[i], closed: true);
					Native.ImpellerDisplayListBuilderDrawPath(dl, path, this.stroke[i]);
					Native.ImpellerPathRelease(path);
				}

				break;

			case "DrawBeziers":
				for (int i = 0; i < Scenes.Beziers.Length; i++)
				{
					var b = Scenes.Beziers[i];
					var pb = Native.ImpellerPathBuilderNew();
					var p0 = new Native.Point(b[0], b[1]);
					var p1 = new Native.Point(b[2], b[3]);
					var p2 = new Native.Point(b[4], b[5]);
					var p3 = new Native.Point(b[6], b[7]);
					Native.ImpellerPathBuilderMoveTo(pb, &p0);
					Native.ImpellerPathBuilderCubicCurveTo(pb, &p1, &p2, &p3);
					var path = Native.ImpellerPathBuilderTakePathNew(pb, Native.FillType.NonZero);
					Native.ImpellerPathBuilderRelease(pb);
					Native.ImpellerDisplayListBuilderDrawPath(dl, path, this.stroke[i]);
					Native.ImpellerPathRelease(path);
				}

				break;

			case "FillRectangle":
				for (int i = 0; i < Scenes.Rectangles.Length; i++)
				{
					var r = Scenes.Rectangles[i];
					var rect = new Native.Rect(r[0], r[1], r[2], r[3]);
					Native.ImpellerDisplayListBuilderDrawRect(dl, &rect, this.fill[i]);
				}

				break;

			case "FillWithPattern":
			{
				var rect = new Native.Rect(10, 10, Scenes.Width - 20, Scenes.Height - 20);
				Native.ImpellerDisplayListBuilderDrawOval(dl, &rect, this.hatchPaint);
				break;
			}

			case "FillPathGradientBrush":
			{
				var path = ImpPaint.Poly(Scenes.Hexagon, closed: true);
				Native.ImpellerDisplayListBuilderDrawPath(dl, path, this.sweepPaint);
				Native.ImpellerDisplayListBuilderDrawPath(dl, path, this.centrePaint);
				Native.ImpellerPathRelease(path);
				break;
			}

			default:
				for (int i = 0; i < Scenes.Ellipses.Length; i++)
				{
					var e = Scenes.Ellipses[i];
					var rect = new Native.Rect(e[0], e[1], e[2], e[3]);
					Native.ImpellerDisplayListBuilderDrawOval(dl, &rect, this.translucent[i]);
				}

				break;
		}
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		foreach (var p in this.fill.Concat(this.translucent).Concat(this.stroke))
		{
			Native.ImpellerPaintRelease(p);
		}

		Native.ImpellerPaintRelease(this.hatchPaint);
		Native.ImpellerPaintRelease(this.sweepPaint);
		Native.ImpellerPaintRelease(this.centrePaint);
		Native.ImpellerTextureRelease(this.hatch);
		base.GlobalCleanup();
	}
}

/// <summary>
/// MapRender: road map on 2000x1500, urban areas filled, roads stroked 1-3 px with round joins and caps.
/// </summary>
public class MapRender : ImpellerCanvasBenchmark
{
	private IntPtr urbanPaint;
	private IntPtr[] urban = Array.Empty<IntPtr>();
	private (IntPtr Paint, IntPtr Path)[] roads = Array.Empty<(IntPtr, IntPtr)>();

	/// <summary>Builds the paths.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var map = Inputs.LoadMap();
		this.CreateCanvas(map.Width, map.Height);
		this.urbanPaint = ImpPaint.Fill(0xFFF0DCC8);
		this.urban = map.Urban.Select(ImpPaint.Rings).ToArray();
		static uint Color(float w) => w >= 3 ? 0xFFB22222 : w >= 2 ? 0xFFFF8C00 : 0xFF696969;
		this.roads = map.Roads.Where(r => r.Points.Length >= 4)
			.Select(r => (ImpPaint.Stroke(Color(r.Width), r.Width, Native.StrokeJoin.Round, Native.StrokeCap.Round), ImpPaint.Poly(r.Points, closed: false)))
			.ToArray();
	}

	/// <inheritdoc/>
	protected override void Draw(IntPtr dl)
	{
		foreach (var p in this.urban)
		{
			Native.ImpellerDisplayListBuilderDrawPath(dl, p, this.urbanPaint);
		}

		foreach (var (paint, path) in this.roads)
		{
			Native.ImpellerDisplayListBuilderDrawPath(dl, path, paint);
		}
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		foreach (var p in this.urban)
		{
			Native.ImpellerPathRelease(p);
		}

		foreach (var (paint, path) in this.roads)
		{
			Native.ImpellerPaintRelease(paint);
			Native.ImpellerPathRelease(path);
		}

		Native.ImpellerPaintRelease(this.urbanPaint);
		base.GlobalCleanup();
	}
}
