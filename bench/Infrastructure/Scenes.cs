// Copyright (c) Ice Tea Group LLC.

using System;

namespace DrawingBenchmarks;

/// <summary>
/// Deterministic drawing scenes (fixed seed), identical for every implementation. Coordinates are canvas pixels;
/// colours are 0xAARRGGBB.
/// </summary>
public static class Scenes
{
	/// <summary>Canvas width of the shape and text benchmarks.</summary>
	public const int Width = 800;

	/// <summary>Canvas height of the shape and text benchmarks.</summary>
	public const int Height = 600;

	private static long moves;

	/// <summary>
	/// Gets whether every operation of FillPolygon, DrawText, DrawShapes and MapRender draws its scene at another place
	/// ($BENCH_MOVING = 1), so that no library can take a shape from an earlier operation.
	/// </summary>
	public static bool Moving { get; } = Environment.GetEnvironmentVariable("BENCH_MOVING") == "1";

	/// <summary>Returns the next place of the scene: less than a pixel away, and not used before.</summary>
	public static (float X, float Y) Move()
	{
		moves++;
		return ((float)(moves * 0.6180339887498949 % 1), (float)(moves * 0.7548776662466927 % 1));
	}

	/// <summary>The shape benchmark cases (DrawShapes suite).</summary>
	public static readonly string[] ShapeCases =
	{
		"DrawPolygon", "DrawBeziers", "FillRectangle", "FillWithPattern", "FillPathGradientBrush", "EllipseStressTest",
	};

	/// <summary>The text benchmark cases (DrawText suite).</summary>
	public static readonly string[] TextCases = { "Plain", "Decorated", "Outlined", "RepeatedGlyphs" };

	/// <summary>Text size in pixels.</summary>
	public const float FontPixels = 16f;

	/// <summary>Line advance of the text benchmarks, in pixels.</summary>
	public const float LineHeight = 22f;

	/// <summary>Gets 25 polygons of 12 vertices each, stroked 3 px wide.</summary>
	public static readonly float[][] Polygons = MakePolygons(25, 12);

	/// <summary>Gets 100 cubic Bézier curves (8 values each: start, two controls, end), stroked 3 px wide.</summary>
	public static readonly float[][] Beziers = MakeCurves(100);

	/// <summary>Gets 1,000 rectangles (x, y, w, h) at integer positions.</summary>
	public static readonly float[][] Rectangles = MakeRects(1000, integral: true, 5, 120);

	/// <summary>Gets 500 ellipses (x, y, w, h) at fractional positions.</summary>
	public static readonly float[][] Ellipses = MakeRects(500, integral: false, 10, 200);

	/// <summary>Gets one colour per shape (semi-transparent for the ellipses).</summary>
	public static readonly uint[] Colors = MakeColors(1000);

	/// <summary>Gets the hexagon filled by the path gradient benchmark (12 values).</summary>
	public static readonly float[] Hexagon = MakeHexagon(400, 300, 280);

	/// <summary>Gets the surround colours of the path gradient (one per hexagon vertex).</summary>
	public static readonly uint[] HexagonColors = { 0xFFE53935, 0xFFFDD835, 0xFF43A047, 0xFF00ACC1, 0xFF1E88E5, 0xFF8E24AA };

	/// <summary>Gets the centre colour of the path gradient.</summary>
	public const uint HexagonCenter = 0xFFFFFFFF;

	/// <summary>Gets 26 lines of English text, about 60 characters each.</summary>
	public static readonly string[] TextLines = MakeText();

	/// <summary>
	/// Gets the throughput suite's DrawScene: the first 100 translucent ellipses, the first 200 rectangles
	/// (translucent), the 25 polygons stroked 3 px and the first 8 text lines, on 800x600, antialiased.
	/// </summary>
	public static readonly (int Ellipses, int Rectangles, int TextLines) ThroughputScene = (100, 200, 8);

	/// <summary>Gets 26 lines of one repeated glyph.</summary>
	public static readonly string[] RepeatedLines = MakeRepeated();

	private static float[][] MakePolygons(int count, int vertices)
	{
		var rnd = new Rng(1);
		var r = new float[count][];
		for (int i = 0; i < count; i++)
		{
			float cx = rnd.Next(60, Width - 60), cy = rnd.Next(60, Height - 60), rad = rnd.Next(20, 140);
			r[i] = new float[vertices * 2];
			for (int v = 0; v < vertices; v++)
			{
				double a = v * 2 * Math.PI / vertices;
				float k = rad * rnd.Next(0.5f, 1f);
				r[i][2 * v] = cx + (float)Math.Cos(a) * k;
				r[i][2 * v + 1] = cy + (float)Math.Sin(a) * k;
			}
		}

		return r;
	}

	private static float[][] MakeCurves(int count)
	{
		var rnd = new Rng(2);
		var r = new float[count][];
		for (int i = 0; i < count; i++)
		{
			r[i] = new float[8];
			for (int j = 0; j < 8; j += 2)
			{
				r[i][j] = rnd.Next(0, Width);
				r[i][j + 1] = rnd.Next(0, Height);
			}
		}

		return r;
	}

	private static float[][] MakeRects(int count, bool integral, float min, float max)
	{
		var rnd = new Rng(integral ? 3u : 4u);
		var r = new float[count][];
		for (int i = 0; i < count; i++)
		{
			float w = rnd.Next(min, max), h = rnd.Next(min, max);
			float x = rnd.Next(-w / 2, Width - w / 2), y = rnd.Next(-h / 2, Height - h / 2);
			r[i] = integral ? new[] { MathF.Round(x), MathF.Round(y), MathF.Round(w), MathF.Round(h) } : new[] { x, y, w, h };
		}

		return r;
	}

	private static uint[] MakeColors(int count)
	{
		var rnd = new Rng(5);
		var c = new uint[count];
		for (int i = 0; i < count; i++)
		{
			c[i] = 0xFF000000u | (uint)rnd.Next(0, 0xFFFFFF);
		}

		return c;
	}

	private static float[] MakeHexagon(float cx, float cy, float r)
	{
		var p = new float[12];
		for (int i = 0; i < 6; i++)
		{
			double a = i * Math.PI / 3;
			p[2 * i] = cx + (float)(Math.Cos(a) * r);
			p[2 * i + 1] = cy + (float)(Math.Sin(a) * r);
		}

		return p;
	}

	private static string[] MakeText()
	{
		const string Source =
			"The quick brown fox jumps over the lazy dog while a benchmark measures how long it takes to draw every " +
			"glyph of this paragraph with antialiasing. Typography needs kerning, hinting and careful placement; the " +
			"renderer turns outlines into coverage, blends them over the canvas and repeats this for each line of text. " +
			"Sphinx of black quartz, judge my vow! Pack my box with five dozen liquor jugs. How vexingly quick daft " +
			"zebras jump. Numbers 0123456789 and punctuation (brackets), \"quotes\", commas; colons: dashes - and more. ";
		var lines = new string[26];
		int pos = 0;
		for (int i = 0; i < lines.Length; i++)
		{
			string s = string.Empty;
			while (s.Length < 60)
			{
				s += Source[pos % Source.Length];
				pos++;
			}

			lines[i] = s;
		}

		return lines;
	}

	private static string[] MakeRepeated()
	{
		var lines = new string[26];
		for (int i = 0; i < lines.Length; i++)
		{
			lines[i] = new string('e', 60);
		}

		return lines;
	}

	/// <summary>
	/// A small xorshift generator, so that every runtime produces the same scenes.
	/// </summary>
	private sealed class Rng
	{
		private uint state;

		public Rng(uint seed) => this.state = seed * 2654435761u + 1;

		public float Next(float min, float max) => min + (max - min) * (this.NextUInt() / (float)uint.MaxValue);

		public int Next(int min, int max) => min + (int)(this.NextUInt() % (uint)(max - min));

		private uint NextUInt()
		{
			uint x = this.state;
			x ^= x << 13;
			x ^= x >> 17;
			x ^= x << 5;
			return this.state = x;
		}
	}
}
