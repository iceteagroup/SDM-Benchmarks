// Copyright (c) Ice Tea Group LLC.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks;

/// <summary>
/// Base of the drawing benchmarks: a 32bpp premultiplied canvas cleared to white before every operation, drawn
/// with antialiasing.
/// </summary>
public abstract class SdCanvasBenchmark : ISaveOutput
{
	/// <summary>Gets the canvas.</summary>
	protected Bitmap Canvas { get; private set; } = null!;

	/// <summary>Gets the antialiased Graphics of the canvas.</summary>
	protected Graphics G { get; private set; } = null!;

	/// <summary>Creates the canvas.</summary>
	protected void CreateCanvas(int width, int height)
	{
		this.Canvas = Sd.Canvas(width, height);
		this.G = Sd.Antialiased(this.Canvas);
	}

	/// <summary>Clears the canvas, and moves the scene with <see cref="Scenes.Moving"/>.</summary>
	protected void Begin()
	{
		this.G.Clear(Color.White);
		if (Scenes.Moving)
		{
			(float x, float y) = Scenes.Move();
			this.G.ResetTransform();
			this.G.TranslateTransform(x, y);
		}
	}

	/// <summary>Releases the canvas.</summary>
	[GlobalCleanup]
	public virtual void GlobalCleanup()
	{
		this.G?.Dispose();
		this.Canvas?.Dispose();
	}

	/// <inheritdoc/>
	public void SaveOutput(string path) => this.Canvas.Save(path, ImageFormat.Png);
}

/// <summary>
/// FillPolygon: fills US states from Natural Earth (every ring of a state in one even-odd path), antialiased, each
/// state in its own colour: all states on 7200x4800, Mississippi and Utah alone on 1000x1000.
/// </summary>
public class FillPolygon : SdCanvasBenchmark
{
	private GraphicsPath[] paths = Array.Empty<GraphicsPath>();
	private SolidBrush[] brushes = Array.Empty<SolidBrush>();

	/// <summary>Gets or sets the scene.</summary>
	[Params("all-states", "mississippi", "utah")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Builds the paths.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var scene = Inputs.LoadStates(this.Case);
		this.CreateCanvas(scene.Width, scene.Height);
		this.paths = scene.States.Select(Sd.Path).ToArray();
		this.brushes = scene.States.Select((_, i) => new SolidBrush(Sd.Argb(Scenes.Colors[i]))).ToArray();
	}

	/// <summary>FillPath per state.</summary>
	[Benchmark]
	public void SystemDrawing()
	{
		this.Begin();
		for (int i = 0; i < this.paths.Length; i++)
		{
			this.G.FillPath(this.brushes[i], this.paths[i]);
		}

		Sd.Finish(this.Canvas, this.G);
	}

#if BENCH_PROGPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void ProGPU_Readback() => Sd.WithReadback(this.SystemDrawing);
#elif BENCH_SDM_GPU
	/// <summary>The same operation with GpuMode.Full, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void SDM_Full_Readback() => Sd.WithReadback(this.SystemDrawing);
#endif
}

/// <summary>
/// DrawText: 26 lines of 60 characters at 16 px, antialiased, on 800x600: Plain, Decorated (underline and
/// strikeout), Outlined (glyph outlines filled and stroked 1 px) and RepeatedGlyphs (one glyph repeated).
/// </summary>
public class DrawText : SdCanvasBenchmark
{
	private Font font = null!;
	private FontFamily family = null!;
	private readonly SolidBrush brush = new(Color.Black);
	private readonly Pen pen = new(Color.DarkBlue, 1);

	/// <summary>Gets or sets the case.</summary>
	[Params("Plain", "Decorated", "Outlined", "RepeatedGlyphs")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Creates the font.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.CreateCanvas(Scenes.Width, Scenes.Height);
		this.G.TextRenderingHint = TextRenderingHint.AntiAlias;
		this.family = new FontFamily(Inputs.FontFamily);
		var style = this.Case == "Decorated" ? FontStyle.Underline | FontStyle.Strikeout : FontStyle.Regular;
		this.font = new Font(this.family, Scenes.FontPixels, style, GraphicsUnit.Pixel);
	}

	/// <summary>DrawString per line, or AddString + FillPath + DrawPath for the outlined case.</summary>
	[Benchmark]
	public void SystemDrawing()
	{
		this.Begin();
		var lines = this.Case == "RepeatedGlyphs" ? Scenes.RepeatedLines : Scenes.TextLines;
		if (this.Case == "Outlined")
		{
			using var path = new GraphicsPath();
			for (int i = 0; i < lines.Length; i++)
			{
				path.AddString(lines[i], this.family, (int)FontStyle.Regular, Scenes.FontPixels, new PointF(10, 10 + i * Scenes.LineHeight), StringFormat.GenericDefault);
			}

			this.G.FillPath(Brushes.Gold, path);
			this.G.DrawPath(this.pen, path);
			Sd.Finish(this.Canvas, this.G);
			return;
		}

		for (int i = 0; i < lines.Length; i++)
		{
			this.G.DrawString(lines[i], this.font, this.brush, 10, 10 + i * Scenes.LineHeight);
		}

		Sd.Finish(this.Canvas, this.G);
	}

#if BENCH_PROGPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void ProGPU_Readback() => Sd.WithReadback(this.SystemDrawing);
#elif BENCH_SDM_GPU
	/// <summary>The same operation with GpuMode.Full, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void SDM_Full_Readback() => Sd.WithReadback(this.SystemDrawing);
#endif
}

/// <summary>
/// Shape benchmarks on 800x600, antialiased: DrawPolygon (25 polygons, pen 3 px), DrawBeziers (100 cubic curves,
/// pen 3 px), FillRectangle (1,000 rectangles), FillWithPattern (a hatch brush over an ellipse covering the canvas),
/// FillPathGradientBrush (a six-colour path gradient on a hexagon), EllipseStressTest (500 translucent ellipses).
/// </summary>
public class DrawShapes : SdCanvasBenchmark
{
	private PointF[][] polygons = Array.Empty<PointF[]>();
	private SolidBrush[] brushes = Array.Empty<SolidBrush>();
	private SolidBrush[] translucent = Array.Empty<SolidBrush>();
	private Pen[] pens = Array.Empty<Pen>();

	/// <summary>Gets or sets the case.</summary>
	[Params("DrawPolygon", "DrawBeziers", "FillRectangle", "FillWithPattern", "FillPathGradientBrush", "EllipseStressTest")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Creates the canvas, pens and brushes.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.CreateCanvas(Scenes.Width, Scenes.Height);
		this.polygons = Scenes.Polygons.Select(Sd.Points).ToArray();
		this.brushes = Scenes.Colors.Select(c => new SolidBrush(Sd.Argb(c))).ToArray();
		this.translucent = Scenes.Colors.Select(c => new SolidBrush(Sd.Argb((c & 0xFFFFFF) | 0x80000000))).ToArray();
		this.pens = Scenes.Colors.Take(100).Select(c => new Pen(Sd.Argb(c), 3)).ToArray();
	}

	/// <summary>Draws the case.</summary>
	[Benchmark]
	public void SystemDrawing()
	{
		var g = this.G;
		this.Begin();
		switch (this.Case)
		{
			case "DrawPolygon":
				for (int i = 0; i < this.polygons.Length; i++)
				{
					g.DrawPolygon(this.pens[i], this.polygons[i]);
				}

				break;

			case "DrawBeziers":
				for (int i = 0; i < Scenes.Beziers.Length; i++)
				{
					var b = Scenes.Beziers[i];
					g.DrawBezier(this.pens[i], b[0], b[1], b[2], b[3], b[4], b[5], b[6], b[7]);
				}

				break;

			case "FillRectangle":
				for (int i = 0; i < Scenes.Rectangles.Length; i++)
				{
					var r = Scenes.Rectangles[i];
					g.FillRectangle(this.brushes[i], r[0], r[1], r[2], r[3]);
				}

				break;

			case "FillWithPattern":
			{
				using var hatch = new HatchBrush(HatchStyle.DiagonalCross, Color.DarkGreen, Color.LightYellow);
				g.FillEllipse(hatch, 10, 10, Scenes.Width - 20, Scenes.Height - 20);
				break;
			}

			case "FillPathGradientBrush":
			{
				var pts = Sd.Points(Scenes.Hexagon);
				using var brush = new PathGradientBrush(pts);
				brush.CenterColor = Sd.Argb(Scenes.HexagonCenter);
				brush.SurroundColors = Scenes.HexagonColors.Select(Sd.Argb).ToArray();
				g.FillPolygon(brush, pts);
				break;
			}

			default:
				for (int i = 0; i < Scenes.Ellipses.Length; i++)
				{
					var e = Scenes.Ellipses[i];
					g.FillEllipse(this.translucent[i], e[0], e[1], e[2], e[3]);
				}

				break;
		}

		Sd.Finish(this.Canvas, this.G);
	}

#if BENCH_PROGPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void ProGPU_Readback() => Sd.WithReadback(this.SystemDrawing);
#elif BENCH_SDM_GPU
	/// <summary>The same operation with GpuMode.Full, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void SDM_Full_Readback() => Sd.WithReadback(this.SystemDrawing);
#endif
}

/// <summary>
/// MapRender: a road map on 2000x1500 (Natural Earth 10 m urban areas filled, then roads stroked 1-3 px with round
/// joins and caps). A city-scale map scene built from Natural Earth data (see README.md).
/// </summary>
public class MapRender : SdCanvasBenchmark
{
	private GraphicsPath[] urban = Array.Empty<GraphicsPath>();
	private (Pen Pen, PointF[] Points)[] roads = Array.Empty<(Pen, PointF[])>();

	/// <summary>Builds the paths and pens.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var map = Inputs.LoadMap();
		this.CreateCanvas(map.Width, map.Height);
		this.urban = map.Urban.Select(Sd.Path).ToArray();
		var pens = new[] { 1f, 2f, 3f }.ToDictionary(w => w, w => new Pen(w >= 3 ? Color.Firebrick : w >= 2 ? Color.DarkOrange : Color.DimGray, w)
		{
			LineJoin = LineJoin.Round,
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
		});
		this.roads = map.Roads.Where(r => r.Points.Length >= 4).Select(r => (pens[r.Width], Sd.Points(r.Points))).ToArray();
	}

	/// <summary>FillPath per urban area, DrawLines per road.</summary>
	[Benchmark]
	public void SystemDrawing()
	{
		var g = this.G;
		this.Begin();
		using var urbanBrush = new SolidBrush(Color.FromArgb(255, 240, 220, 200));
		foreach (var p in this.urban)
		{
			g.FillPath(urbanBrush, p);
		}

		foreach (var (pen, pts) in this.roads)
		{
			g.DrawLines(pen, pts);
		}

		Sd.Finish(this.Canvas, this.G);
	}

#if BENCH_PROGPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void ProGPU_Readback() => Sd.WithReadback(this.SystemDrawing);
#elif BENCH_SDM_GPU
	/// <summary>The same operation with GpuMode.Full, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void SDM_Full_Readback() => Sd.WithReadback(this.SystemDrawing);
#endif
}

#if BENCH_SDM_SVG
/// <summary>
/// ComplexVector: renders samples/svg/4-stress.svg (our own scene: turbulence, 1,500 polygons, an 8,191-element tree
/// in nested clips, a mask) with the SDM SVG renderer. Stands in for the Ghostscript tiger. New SDM only; its
/// filters may run on several threads.
/// </summary>
public class ComplexVector : SdCanvasBenchmark
{
	private System.Drawing.Svg.SvgDocument document = null!;

	/// <summary>Parses the document.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		string file = System.IO.Path.Combine(AppContext.BaseDirectory, "4-stress.svg");
		this.document = System.Drawing.Svg.SvgDocument.Load(file);
		var size = this.document.Size;
		this.CreateCanvas((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height));
	}

	/// <summary>SvgDocument.Render onto the canvas.</summary>
	[Benchmark]
	public void SystemDrawing()
	{
		this.G.Clear(Color.White);
		this.document.Render(this.G, new RectangleF(0, 0, this.Canvas.Width, this.Canvas.Height));
	}
}
#endif
