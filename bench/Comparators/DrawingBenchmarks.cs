// Copyright (c) Ice Tea Group LLC.

using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// Base of the comparator drawing benchmarks: a SkiaSharp N32 premultiplied canvas, cleared to white before every
/// operation, drawn with antialiasing.
/// </summary>
public abstract class CmpCanvasBenchmark : ISaveOutput
{
	private SkTarget target = null!;

	/// <summary>Gets the Skia canvas.</summary>
	protected SKCanvas Sk => this.target.Canvas;

	/// <summary>Creates the canvas.</summary>
	protected void CreateCanvas(int width, int height) => this.target = new SkTarget(width, height);

	/// <summary>Clears the Skia canvas, moves the scene with <see cref="Scenes.Moving"/>, and returns it.</summary>
	protected SKCanvas BeginSkia()
	{
		this.Sk.Clear(SKColors.White);
		if (Scenes.Moving)
		{
			(float x, float y) = Scenes.Move();
			this.Sk.ResetMatrix();
			this.Sk.Translate(x, y);
		}

		return this.Sk;
	}

	/// <summary>Ends a drawing operation (<see cref="SkTarget.Finish"/>).</summary>
	protected void Finish() => this.target.Finish();

	/// <summary>Releases the canvas.</summary>
	[GlobalCleanup]
	public virtual void GlobalCleanup()
	{
		this.target?.Dispose();
	}

	/// <inheritdoc/>
	public void SaveOutput(string path) => this.target.Save(path);
}

/// <summary>
/// FillPolygon for the comparators (same scenes as the System.Drawing suite).
/// </summary>
public class FillPolygon : CmpCanvasBenchmark
{
	private SKPath[] skPaths = Array.Empty<SKPath>();
	private SKPaint[] skPaints = Array.Empty<SKPaint>();

	/// <summary>Gets or sets the scene.</summary>
	[Params("all-states", "mississippi", "utah")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Builds the paths.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var scene = Inputs.LoadStates(this.Case);
		this.CreateCanvas(scene.Width, scene.Height);
		this.skPaths = scene.States.Select(Cmp.SkPath).ToArray();
		this.skPaints = scene.States.Select((_, i) => new SKPaint { IsAntialias = true, Color = Cmp.SkColor(Scenes.Colors[i]) }).ToArray();
	}

	/// <summary>SkiaSharp DrawPath per state (even-odd).</summary>
	[Benchmark]
	public void SkiaSharp()
	{
		var c = this.BeginSkia();
		for (int i = 0; i < this.skPaths.Length; i++)
		{
			c.DrawPath(this.skPaths[i], this.skPaints[i]);
		}

		this.Finish();
	}

#if BENCH_SKIA_GPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="SkTarget"/>).</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => SkTarget.WithReadback(() => this.SkiaSharp());
#endif
}

/// <summary>
/// DrawText for the comparators: the same lines, 16 px, antialiased, one draw call per line.
/// </summary>
public class DrawText : CmpCanvasBenchmark
{
	private SKFont skFont = null!;
	private readonly SKPaint skText = new() { IsAntialias = true, Color = SKColors.Black };
	private readonly SKPaint skFill = new() { IsAntialias = true, Color = SKColors.Gold };
	private readonly SKPaint skStroke = new() { IsAntialias = true, Color = SKColors.DarkBlue, Style = SKPaintStyle.Stroke, StrokeWidth = 1 };

	/// <summary>Gets or sets the case.</summary>
	[Params("Plain", "Decorated", "Outlined", "RepeatedGlyphs")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Loads the font.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.CreateCanvas(Scenes.Width, Scenes.Height);
		var typeface = Inputs.FontFile is { } f ? SKTypeface.FromFile(f) : SKTypeface.FromFamilyName(Inputs.FontFamily);
		this.skFont = new SKFont(typeface, Scenes.FontPixels);
	}

	private string[] Lines => this.Case == "RepeatedGlyphs" ? Scenes.RepeatedLines : Scenes.TextLines;

	/// <summary>SkiaSharp DrawText per line (decorations as rectangles from the font metrics, outlines via GetTextPath).</summary>
	[Benchmark]
	public void SkiaSharp()
	{
		var c = this.BeginSkia();
		var lines = this.Lines;
		var m = this.skFont.Metrics;
		for (int i = 0; i < lines.Length; i++)
		{
			float x = 10, baseline = 10 + i * Scenes.LineHeight - m.Ascent;
			switch (this.Case)
			{
				case "Decorated":
				{
					c.DrawText(lines[i], x, baseline, SKTextAlign.Left, this.skFont, this.skText);
					float width = this.skFont.MeasureText(lines[i]);
					float t = m.UnderlineThickness ?? 1;
					c.DrawRect(x, baseline + (m.UnderlinePosition ?? 2), width, t, this.skText);
					c.DrawRect(x, baseline + (m.StrikeoutPosition ?? -5), width, m.StrikeoutThickness ?? t, this.skText);
					break;
				}

				case "Outlined":
				{
					using var path = this.skFont.GetTextPath(lines[i], new SKPoint(x, baseline));
					c.DrawPath(path, this.skFill);
					c.DrawPath(path, this.skStroke);
					break;
				}

				default:
					c.DrawText(lines[i], x, baseline, SKTextAlign.Left, this.skFont, this.skText);
					break;
			}
		}

		this.Finish();
	}

#if BENCH_SKIA_GPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="SkTarget"/>).</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => SkTarget.WithReadback(() => this.SkiaSharp());
#endif
}

/// <summary>
/// Shape benchmarks for the comparators (same scenes as the System.Drawing suite). SkiaSharp has no path gradient:
/// FillPathGradientBrush uses a sweep gradient through the six colours composed with a white radial centre.
/// </summary>
public class DrawShapes : CmpCanvasBenchmark
{
	private SKPaint[] skFill = Array.Empty<SKPaint>();
	private SKPaint[] skTranslucent = Array.Empty<SKPaint>();
	private SKPaint[] skStroke = Array.Empty<SKPaint>();
	private SKBitmap hatchTile = null!;

	/// <summary>Gets or sets the case.</summary>
	[Params("DrawPolygon", "DrawBeziers", "FillRectangle", "FillWithPattern", "FillPathGradientBrush", "EllipseStressTest")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Creates the canvas, paints and the hatch tile.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.CreateCanvas(Scenes.Width, Scenes.Height);
		this.skFill = Scenes.Colors.Select(c => new SKPaint { IsAntialias = true, Color = Cmp.SkColor(c) }).ToArray();
		this.skTranslucent = Scenes.Colors.Select(c => new SKPaint { IsAntialias = true, Color = Cmp.SkColor((c & 0xFFFFFF) | 0x80000000) }).ToArray();
		this.skStroke = Scenes.Colors.Take(100).Select(c => new SKPaint { IsAntialias = true, Color = Cmp.SkColor(c), Style = SKPaintStyle.Stroke, StrokeWidth = 3 }).ToArray();

		// An 8x8 diagonal-cross tile, like GDI+ HatchStyle.DiagonalCross.
		this.hatchTile = new SKBitmap(8, 8);
		for (int y = 0; y < 8; y++)
		{
			for (int x = 0; x < 8; x++)
			{
				this.hatchTile.SetPixel(x, y, x == y || x == 7 - y ? SKColors.DarkGreen : SKColors.LightYellow);
			}
		}
	}

	/// <summary>SkiaSharp.</summary>
	[Benchmark]
	public void SkiaSharp()
	{
		var c = this.BeginSkia();
		switch (this.Case)
		{
			case "DrawPolygon":
				for (int i = 0; i < Scenes.Polygons.Length; i++)
				{
					using var path = new SKPath();
					path.AddPoly(Cmp.SkPoints(Scenes.Polygons[i]), close: true);
					c.DrawPath(path, this.skStroke[i]);
				}

				break;

			case "DrawBeziers":
				for (int i = 0; i < Scenes.Beziers.Length; i++)
				{
					var b = Scenes.Beziers[i];
					using var path = new SKPath();
					path.MoveTo(b[0], b[1]);
					path.CubicTo(b[2], b[3], b[4], b[5], b[6], b[7]);
					c.DrawPath(path, this.skStroke[i]);
				}

				break;

			case "FillRectangle":
				for (int i = 0; i < Scenes.Rectangles.Length; i++)
				{
					var r = Scenes.Rectangles[i];
					c.DrawRect(r[0], r[1], r[2], r[3], this.skFill[i]);
				}

				break;

			case "FillWithPattern":
			{
				using var shader = SKShader.CreateBitmap(this.hatchTile, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
				using var paint = new SKPaint { IsAntialias = true, Shader = shader };
				c.DrawOval(new SKRect(10, 10, Scenes.Width - 10, Scenes.Height - 10), paint);
				break;
			}

			case "FillPathGradientBrush":
			{
				var pts = Cmp.SkPoints(Scenes.Hexagon);
				var colors = Scenes.HexagonColors.Select(Cmp.SkColor).Append(Cmp.SkColor(Scenes.HexagonColors[0])).ToArray();
				using var sweep = SKShader.CreateSweepGradient(new SKPoint(400, 300), colors);
				using var radial = SKShader.CreateRadialGradient(new SKPoint(400, 300), 280, new[] { SKColors.White, SKColors.White.WithAlpha(0) }, SKShaderTileMode.Clamp);
				using var shader = SKShader.CreateCompose(sweep, radial, SKBlendMode.SrcOver);
				using var paint = new SKPaint { IsAntialias = true, Shader = shader };
				using var path = new SKPath();
				path.AddPoly(pts, close: true);
				c.DrawPath(path, paint);
				break;
			}

			default:
				for (int i = 0; i < Scenes.Ellipses.Length; i++)
				{
					var e = Scenes.Ellipses[i];
					c.DrawOval(SKRect.Create(e[0], e[1], e[2], e[3]), this.skTranslucent[i]);
				}

				break;
		}

		this.Finish();
	}

#if BENCH_SKIA_GPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="SkTarget"/>).</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => SkTarget.WithReadback(() => this.SkiaSharp());
#endif
}

/// <summary>
/// MapRender for the comparators (same scene as the System.Drawing suite).
/// </summary>
public class MapRender : CmpCanvasBenchmark
{
	private SKPath[] skUrban = Array.Empty<SKPath>();
	private (SKPaint Paint, SKPath Path)[] skRoads = Array.Empty<(SKPaint, SKPath)>();

	/// <summary>Builds the paths.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var map = Inputs.LoadMap();
		this.CreateCanvas(map.Width, map.Height);
		this.skUrban = map.Urban.Select(Cmp.SkPath).ToArray();
		static uint Color(float w) => w >= 3 ? 0xFFB22222 : w >= 2 ? 0xFFFF8C00 : 0xFF696969;
		var roads = map.Roads.Where(r => r.Points.Length >= 4).ToArray();
		this.skRoads = roads.Select(r =>
		{
			var path = new SKPath();
			path.AddPoly(Cmp.SkPoints(r.Points), close: false);
			var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = r.Width, StrokeJoin = SKStrokeJoin.Round, StrokeCap = SKStrokeCap.Round, Color = Cmp.SkColor(Color(r.Width)) };
			return (paint, path);
		}).ToArray();
	}

	/// <summary>SkiaSharp.</summary>
	[Benchmark]
	public void SkiaSharp()
	{
		var c = this.BeginSkia();
		using var urban = new SKPaint { IsAntialias = true, Color = Cmp.SkColor(0xFFF0DCC8) };
		foreach (var p in this.skUrban)
		{
			c.DrawPath(p, urban);
		}

		foreach (var (paint, path) in this.skRoads)
		{
			c.DrawPath(path, paint);
		}

		this.Finish();
	}

#if BENCH_SKIA_GPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="SkTarget"/>).</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => SkTarget.WithReadback(() => this.SkiaSharp());
#endif
}
