// Copyright (c) Ice Tea Group LLC.

using System;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using Vortice.Direct2D1;
using Vortice.DXGI;
using Vortice.Mathematics;
using D2DPixelFormat = Vortice.DCommon.PixelFormat;

namespace DrawingBenchmarks;

/// <summary>
/// Base of the Direct2D drawing benchmarks: a D3D11 texture target of the case's canvas size (B8G8R8A8 premultiplied),
/// cleared to white before every operation, drawn with per-primitive antialiasing. Every case has two variants:
/// <list type="bullet">
/// <item><c>Direct2D</c>: BeginDraw, the drawing, EndDraw, then a D3D11 flush and a wait on an event query until the
/// device has finished, so the time includes the GPU (or WARP) work and not only the command submission.</item>
/// <item><c>Direct2D_Readback</c>: the same drawing, EndDraw, then CopyResource into a staging texture, Map (which
/// waits for the device) and a copy of every row into a CPU buffer: a bitmap in memory, which is what System.Drawing
/// produces.</item>
/// </list>
/// </summary>
public abstract class D2DCanvasBenchmark : ISaveOutput
{
	/// <summary>Gets the canvas.</summary>
	protected D2DCanvas Canvas { get; private set; } = null!;

	/// <summary>Creates the canvas (and its device).</summary>
	protected void CreateCanvas(int width, int height) => this.Canvas = new D2DCanvas(width, height);

	/// <summary>Draws the scene (between BeginDraw/Clear and EndDraw).</summary>
	protected abstract void Draw(ID2D1DeviceContext c);

	/// <summary>Draw, EndDraw, flush and wait for the device.</summary>
	[Benchmark]
	public void Direct2D() => this.Frame(readback: false);

	/// <summary>Draw, EndDraw, copy to a staging texture, Map and read the pixels into a CPU buffer.</summary>
	[Benchmark]
	public void Direct2D_Readback() => this.Frame(readback: true);

	/// <summary>One operation: Begin (clear), draw, then end with a GPU wait or a readback.</summary>
	protected virtual void Frame(bool readback)
	{
		this.Draw(this.Canvas.Begin());
		this.End(readback);
	}

	/// <summary>Ends the drawing: a GPU wait or a readback.</summary>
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
/// FillPolygon: the US states (every ring of a state in one even-odd path geometry), each in its own colour: all states
/// on 7200x4800, Mississippi and Utah alone on 1000x1000.
/// </summary>
public class FillPolygon : D2DCanvasBenchmark
{
	private ID2D1PathGeometry1[] paths = Array.Empty<ID2D1PathGeometry1>();
	private ID2D1SolidColorBrush[] brushes = Array.Empty<ID2D1SolidColorBrush>();

	/// <summary>Gets or sets the scene.</summary>
	[Params("all-states", "mississippi", "utah")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Builds the geometries and brushes.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var scene = Inputs.LoadStates(this.Case);
		this.CreateCanvas(scene.Width, scene.Height);
		this.paths = scene.States.Select(D2D.Path).ToArray();
		this.brushes = scene.States.Select((_, i) => this.Canvas.Context.CreateSolidColorBrush(D2D.Color(Scenes.Colors[i]))).ToArray();
	}

	/// <inheritdoc/>
	protected override void Draw(ID2D1DeviceContext c)
	{
		for (int i = 0; i < this.paths.Length; i++)
		{
			c.FillGeometry(this.paths[i], this.brushes[i]);
		}
	}
}

/// <summary>
/// DrawText: 26 lines of 60 characters at 16 px, grayscale antialiased, on 800x600, with DirectWrite: Plain
/// (ID2D1RenderTarget.DrawText per line), Decorated (a text layout per line with underline and strikethrough),
/// Outlined (the glyph-run outline geometry of each line, filled gold and stroked dark blue 1 px) and RepeatedGlyphs.
/// </summary>
public class DrawText : D2DCanvasBenchmark
{
	private D2DText text = null!;
	private ID2D1SolidColorBrush black = null!;
	private ID2D1SolidColorBrush gold = null!;
	private ID2D1SolidColorBrush darkBlue = null!;

	/// <summary>Gets or sets the case.</summary>
	[Params("Plain", "Decorated", "Outlined", "RepeatedGlyphs")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Creates the text format, font face and brushes.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.CreateCanvas(Scenes.Width, Scenes.Height);
		this.text = new D2DText(underlineStrikeout: this.Case == "Decorated");
		this.black = this.Canvas.Context.CreateSolidColorBrush(D2D.Color(0xFF000000));
		this.gold = this.Canvas.Context.CreateSolidColorBrush(D2D.Color(0xFFFFD700));
		this.darkBlue = this.Canvas.Context.CreateSolidColorBrush(D2D.Color(0xFF00008B));
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		this.text?.Dispose();
		base.GlobalCleanup();
	}

	/// <inheritdoc/>
	protected override void Draw(ID2D1DeviceContext c)
	{
		var lines = this.Case == "RepeatedGlyphs" ? Scenes.RepeatedLines : Scenes.TextLines;
		if (this.Case == "Outlined")
		{
			for (int i = 0; i < lines.Length; i++)
			{
				using var outline = this.text.Outline(lines[i]);
				c.Transform = Matrix3x2.CreateTranslation(10 + this.text.Inset, 10 + i * Scenes.LineHeight + this.text.Ascent);
				c.FillGeometry(outline, this.gold);
				c.DrawGeometry(outline, this.darkBlue, 1f);
			}

			c.Transform = Matrix3x2.Identity;
			return;
		}

		for (int i = 0; i < lines.Length; i++)
		{
			this.text.DrawLine(c, lines[i], 10, 10 + i * Scenes.LineHeight, this.black);
		}
	}
}

/// <summary>
/// Shape benchmarks on 800x600: DrawPolygon (25 polygons, 3 px, miter joins), DrawBeziers (100 cubic curves, 3 px),
/// FillRectangle (1,000), FillWithPattern (Direct2D has no hatch brush: an 8x8 diagonal-cross bitmap tiled by a bitmap
/// brush with nearest-neighbour sampling, which is the GDI+ HatchStyle.DiagonalCross pattern, over an ellipse covering
/// the canvas) and EllipseStressTest (500 translucent ellipses). FillPathGradientBrush is not applicable: Direct2D has
/// no path gradient brush (see <see cref="D2DCases"/>).
/// </summary>
public class DrawShapes : D2DCanvasBenchmark
{
	private ID2D1SolidColorBrush[] fills = Array.Empty<ID2D1SolidColorBrush>();
	private ID2D1SolidColorBrush[] translucent = Array.Empty<ID2D1SolidColorBrush>();
	private ID2D1SolidColorBrush[] strokes = Array.Empty<ID2D1SolidColorBrush>();
	private ID2D1Bitmap1 hatchTile = null!;

	/// <summary>Gets or sets the case.</summary>
	[Params("DrawPolygon", "DrawBeziers", "FillRectangle", "FillWithPattern", "EllipseStressTest")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Creates the canvas, brushes and the hatch tile.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.CreateCanvas(Scenes.Width, Scenes.Height);
		var c = this.Canvas.Context;
		this.fills = Scenes.Colors.Select(x => c.CreateSolidColorBrush(D2D.Color(x))).ToArray();
		this.translucent = Scenes.Colors.Select(x => c.CreateSolidColorBrush(D2D.Color((x & 0xFFFFFF) | 0x80000000))).ToArray();
		this.strokes = Scenes.Colors.Take(100).Select(x => c.CreateSolidColorBrush(D2D.Color(x))).ToArray();

		// An 8x8 diagonal-cross tile (BGRA), like GDI+ HatchStyle.DiagonalCross: DarkGreen on LightYellow.
		var tile = new uint[64];
		for (int y = 0; y < 8; y++)
		{
			for (int x = 0; x < 8; x++)
			{
				tile[y * 8 + x] = x == y || x == 7 - y ? 0xFF006400u : 0xFFFFFFE0u;
			}
		}

		var handle = GCHandle.Alloc(tile, GCHandleType.Pinned);
		try
		{
			var props = new BitmapProperties1(new D2DPixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96, 96);
			this.hatchTile = c.CreateBitmap(new SizeI(8, 8), handle.AddrOfPinnedObject(), 32, props);
		}
		finally
		{
			handle.Free();
		}
	}

	/// <inheritdoc/>
	protected override void Draw(ID2D1DeviceContext c)
	{
		switch (this.Case)
		{
			case "DrawPolygon":
				for (int i = 0; i < Scenes.Polygons.Length; i++)
				{
					using var polygon = D2D.Poly(Scenes.Polygons[i], closed: true);
					c.DrawGeometry(polygon, this.strokes[i], 3f);
				}

				break;

			case "DrawBeziers":
				for (int i = 0; i < Scenes.Beziers.Length; i++)
				{
					var b = Scenes.Beziers[i];
					using var path = D2D.Factory.CreatePathGeometry();
					using (var sink = path.Open())
					{
						sink.BeginFigure(new Vector2(b[0], b[1]), FigureBegin.Hollow);
						sink.AddBezier(new BezierSegment { Point1 = new Vector2(b[2], b[3]), Point2 = new Vector2(b[4], b[5]), Point3 = new Vector2(b[6], b[7]) });
						sink.EndFigure(FigureEnd.Open);
						sink.Close();
					}

					c.DrawGeometry(path, this.strokes[i], 3f);
				}

				break;

			case "FillRectangle":
				for (int i = 0; i < Scenes.Rectangles.Length; i++)
				{
					var r = Scenes.Rectangles[i];
					c.FillRectangle(new Rect(r[0], r[1], r[2], r[3]), this.fills[i]);
				}

				break;

			case "FillWithPattern":
			{
				using var hatch = c.CreateBitmapBrush(this.hatchTile, new BitmapBrushProperties1(ExtendMode.Wrap, ExtendMode.Wrap, InterpolationMode.NearestNeighbor), null);
				float w = Scenes.Width - 20, h = Scenes.Height - 20;
				c.FillEllipse(new Ellipse(new Vector2(10 + w / 2, 10 + h / 2), w / 2, h / 2), hatch);
				break;
			}

			default:
				for (int i = 0; i < Scenes.Ellipses.Length; i++)
				{
					var e = Scenes.Ellipses[i];
					c.FillEllipse(new Ellipse(new Vector2(e[0] + e[2] / 2, e[1] + e[3] / 2), e[2] / 2, e[3] / 2), this.translucent[i]);
				}

				break;
		}
	}
}

/// <summary>
/// MapRender: the road map on 2000x1500 (urban areas filled, then the roads stroked 1-3 px with round joins and caps).
/// </summary>
public class MapRender : D2DCanvasBenchmark
{
	private ID2D1PathGeometry1[] urban = Array.Empty<ID2D1PathGeometry1>();
	private (ID2D1SolidColorBrush Brush, float Width, ID2D1PathGeometry1 Path)[] roads = Array.Empty<(ID2D1SolidColorBrush, float, ID2D1PathGeometry1)>();
	private ID2D1SolidColorBrush urbanBrush = null!;
	private ID2D1StrokeStyle1 round = null!;

	/// <summary>Builds the geometries, brushes and the round stroke style.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var map = Inputs.LoadMap();
		this.CreateCanvas(map.Width, map.Height);
		var c = this.Canvas.Context;
		this.urban = map.Urban.Select(D2D.Path).ToArray();
		this.urbanBrush = c.CreateSolidColorBrush(D2D.Color(0xFFF0DCC8));
		var brushes = new[] { 1f, 2f, 3f }.ToDictionary(w => w, w => c.CreateSolidColorBrush(D2D.Color(w >= 3 ? 0xFFB22222 : w >= 2 ? 0xFFFF8C00 : 0xFF696969)));
		this.round = D2D.Factory.CreateStrokeStyle(new StrokeStyleProperties1 { StartCap = CapStyle.Round, EndCap = CapStyle.Round, DashCap = CapStyle.Round, LineJoin = LineJoin.Round, MiterLimit = 10 });
		this.roads = map.Roads.Where(r => r.Points.Length >= 4).Select(r => (brushes[r.Width], r.Width, D2D.Poly(r.Points, closed: false))).ToArray();
	}

	/// <inheritdoc/>
	protected override void Draw(ID2D1DeviceContext c)
	{
		foreach (var p in this.urban)
		{
			c.FillGeometry(p, this.urbanBrush);
		}

		foreach (var (brush, width, path) in this.roads)
		{
			c.DrawGeometry(path, brush, width, this.round);
		}
	}
}
