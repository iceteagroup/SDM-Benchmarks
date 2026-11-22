// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;

namespace DrawingBenchmarks;

/// <summary>
/// The memory suite's cases for System.Drawing (SDM or GDI+, whichever this runner was built against): every operation
/// is one server request that creates, uses and disposes its own images.
/// </summary>
public static class MemoryCases
{
	private static readonly Lazy<string[]> Photos = new(() => Directory.GetFiles(Path.Combine(Inputs.Root, "lrs"), "*.jpg").OrderBy(f => f, StringComparer.Ordinal).ToArray());
	private static readonly Lazy<byte[]> LargeJpeg = new(() => File.ReadAllBytes(Inputs.Jpeg("large.jpg")));
	private static readonly Lazy<MapScene> Map = new(Inputs.LoadMap);
#if BENCH_SDM_SVG
	private static readonly Lazy<byte[]> Svg = new(() => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "4-stress.svg")));
#endif

	/// <summary>Returns the cases of this runner, labelled <paramref name="label"/>.</summary>
	/// <param name="label">The library label ("SDM new", "GDI+").</param>
	/// <returns>The cases.</returns>
	public static IReadOnlyList<MemoryCase> All(string label)
	{
		var cases = new List<MemoryCase>
		{
			new(label, "LoadResizeSave", () => new LoadResizeSaveWorker(), 16, "new Bitmap(file), DrawImage HighQualityBicubic into a 24bpp thumbnail inside 150x150, Save JPEG q75; the eight LRS photos in turn"),
			new(label, "JpegDecode", () => new JpegDecodeWorker(), 6, "new Bitmap(stream) of large.jpg (5616x3744) + LockBits in the native format (full decode)"),
			new(label, "DrawText", () => new DrawTextWorker(), 40, "new 800x600 32bppPArgb bitmap, 26 lines of 60 characters at 16 px (antialiased DrawString)"),
			new(label, "MapRender", () => new MapRenderWorker(), 8, "new 2000x1500 32bppPArgb bitmap, urban areas filled, roads stroked 1-3 px with round joins and caps"),
		};
#if BENCH_SDM_SVG
		cases.Add(new(label, "SvgRender", () => new SvgWorker(), 3, "SvgDocument.Load of samples/svg/4-stress.svg and Render onto a new bitmap of its size"));
#endif
		return cases;
	}

	private sealed class LoadResizeSaveWorker : IMemoryWorker
	{
		private readonly MemoryStream output = new();

		public void Run(int index)
		{
			string[] files = Photos.Value;
			using var source = new Bitmap(files[index % files.Length]);
			var (w, h) = Inputs.FitInside(source.Width, source.Height);
			using var thumb = new Bitmap(w, h, PixelFormat.Format24bppRgb);
			using (var g = Graphics.FromImage(thumb))
			using (var attributes = new ImageAttributes())
			{
				g.InterpolationMode = InterpolationMode.HighQualityBicubic;
				g.PixelOffsetMode = PixelOffsetMode.HighQuality;
				g.CompositingMode = CompositingMode.SourceCopy;
				g.CompositingQuality = CompositingQuality.HighQuality;
				attributes.SetWrapMode(WrapMode.TileFlipXY);
				g.DrawImage(source, new Rectangle(0, 0, w, h), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
			}

			this.output.SetLength(0);
			Sd.SaveJpeg(thumb, this.output, 75);
		}

		public void Dispose() => this.output.Dispose();
	}

	private sealed class JpegDecodeWorker : IMemoryWorker
	{
		public void Run(int index)
		{
			using var ms = new MemoryStream(LargeJpeg.Value, writable: false);
			using var b = new Bitmap(ms);
			Sd.Touch(b);
		}

		public void Dispose()
		{
		}
	}

	private sealed class DrawTextWorker : IMemoryWorker
	{
		private readonly Font font = new(new FontFamily(Inputs.FontFamily), Scenes.FontPixels, FontStyle.Regular, GraphicsUnit.Pixel);
		private readonly SolidBrush brush = new(Color.Black);

		public void Run(int index)
		{
			using var canvas = Sd.Canvas(Scenes.Width, Scenes.Height);
			using var g = Sd.Antialiased(canvas);
			g.TextRenderingHint = TextRenderingHint.AntiAlias;
			g.Clear(Color.White);
			var lines = Scenes.TextLines;
			for (int i = 0; i < lines.Length; i++)
			{
				g.DrawString(lines[i], this.font, this.brush, 10, 10 + i * Scenes.LineHeight);
			}
		}

		public void Dispose()
		{
			this.font.Dispose();
			this.brush.Dispose();
		}
	}

	private sealed class MapRenderWorker : IMemoryWorker
	{
		private readonly GraphicsPath[] urban;
		private readonly (Pen Pen, PointF[] Points)[] roads;
		private readonly Pen[] pens;
		private readonly SolidBrush urbanBrush = new(Color.FromArgb(255, 240, 220, 200));

		public MapRenderWorker()
		{
			var map = Map.Value;
			this.urban = map.Urban.Select(Sd.Path).ToArray();
			var byWidth = new[] { 1f, 2f, 3f }.ToDictionary(w => w, w => new Pen(w >= 3 ? Color.Firebrick : w >= 2 ? Color.DarkOrange : Color.DimGray, w)
			{
				LineJoin = LineJoin.Round,
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
			});
			this.pens = byWidth.Values.ToArray();
			this.roads = map.Roads.Where(r => r.Points.Length >= 4).Select(r => (byWidth[r.Width], Sd.Points(r.Points))).ToArray();
		}

		public void Run(int index)
		{
			var map = Map.Value;
			using var canvas = Sd.Canvas(map.Width, map.Height);
			using var g = Sd.Antialiased(canvas);
			g.Clear(Color.White);
			foreach (var p in this.urban)
			{
				g.FillPath(this.urbanBrush, p);
			}

			foreach (var (pen, pts) in this.roads)
			{
				g.DrawLines(pen, pts);
			}
		}

		public void Dispose()
		{
			foreach (var p in this.urban)
			{
				p.Dispose();
			}

			foreach (var p in this.pens)
			{
				p.Dispose();
			}

			this.urbanBrush.Dispose();
		}
	}

#if BENCH_SDM_SVG
	private sealed class SvgWorker : IMemoryWorker
	{
		public void Run(int index)
		{
			var document = System.Drawing.Svg.SvgDocument.Load(new MemoryStream(Svg.Value, writable: false));
			var size = document.Size;
			using var canvas = Sd.Canvas((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height));
			using var g = Sd.Antialiased(canvas);
			g.Clear(Color.White);
			document.Render(g, new RectangleF(0, 0, canvas.Width, canvas.Height));
		}

		public void Dispose()
		{
		}
	}
#endif
}
