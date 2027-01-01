// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks;

#if !BENCH_WPF
/// <summary>
/// UiFrame (README.md, "UI frame suite"): one complete UI frame per operation, painted from the display list of
/// <see cref="UiScenes"/> with the System.Drawing API (SDM or GDI+).
/// </summary>
public class UiFrame : SdCanvasBenchmark
{
	private UiScene scene = null!;
	private SdUiPainter painter = null!;
	private int frame;

	/// <summary>Gets or sets the case.</summary>
	[Params("WindowFrame-1080p", "WindowFrame-4K", "WindowFrameZoom-1.25", "WindowFrameZoom-1.5", "WindowFrameZoom-2.0", "OpacityLayers", "Effects", "DirtyRegion", "DataGrid", "AnimationTick")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Builds the scene and the painter; DirtyRegion draws the full frame once.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.scene = UiScenes.Create(this.Case);
		this.CreateCanvas(this.scene.Width, this.scene.Height);
		this.G.TextRenderingHint = TextRenderingHint.AntiAlias;
		if (this.Case.StartsWith("WindowFrameZoom", StringComparison.Ordinal))
		{
			SdUiPainter.FractionalGridFit(this.G);
		}

		this.painter = new SdUiPainter(this.Canvas, this.G);
		if (this.Case == "DirtyRegion")
		{
			this.G.Clear(Color.White);
			this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count);
		}
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		this.painter?.Dispose();
		base.GlobalCleanup();
	}

	/// <summary>Paints one frame.</summary>
	[Benchmark]
	public void SystemDrawing()
	{
		switch (this.Case)
		{
			case "DirtyRegion":
				this.painter.PaintDirty(this.scene, UiScenes.DirtyRect);
				Sd.Finish(this.Canvas, this.G);
				return;
			case "DataGrid":
				UiScenes.SetScroll(this.scene, this.frame++);
				break;
			case "AnimationTick":
			{
				UiScenes.SetAnimationFrame(this.scene, this.frame++);
				long t0 = Stopwatch.GetTimestamp();
				this.G.Clear(Color.White);
				this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count);
				Sd.Finish(this.Canvas, this.G);
				FrameStats.Record(Sd.FrameKey, Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
				return;
			}
		}

		this.G.Clear(Color.White);
		this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count);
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
#endif

/// <summary>
/// A throughput worker's own UI frame (<see cref="ThroughputCases.UiWorkloads"/>): canvas, Graphics, scene and painter,
/// set up as in <see cref="UiFrame"/>. DataGrid scrolls to a new offset every frame.
/// </summary>
internal sealed class SdUiWorker : IDisposable
{
	private readonly UiScene scene;
	private readonly Bitmap canvas;
	private readonly Graphics g;
	private readonly SdUiPainter painter;
	private readonly bool grid;
	private int frame;

	public SdUiWorker(string uiCase = "WindowFrame-1080p")
	{
		this.scene = UiScenes.Create(uiCase);
		this.grid = this.scene.Grid != null;
		this.canvas = Sd.Canvas(this.scene.Width, this.scene.Height);
		this.g = Sd.Antialiased(this.canvas);
		this.g.TextRenderingHint = TextRenderingHint.AntiAlias;
		if (uiCase.StartsWith("WindowFrameZoom", StringComparison.Ordinal))
		{
			SdUiPainter.FractionalGridFit(this.g);
		}

		this.painter = new SdUiPainter(this.canvas, this.g);
	}

	public void Frame()
	{
		if (this.grid)
		{
			UiScenes.SetScroll(this.scene, this.frame++);
		}

		this.g.Clear(Color.White);
		this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count);
		Sd.Finish(this.canvas, this.g);
	}

	/// <summary>Returns a copy of the canvas pixels (32bpp premultiplied rows).</summary>
	public byte[] Pixels()
	{
		var data = this.canvas.LockBits(new Rectangle(0, 0, this.canvas.Width, this.canvas.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
		try
		{
			int row = this.canvas.Width * 4;
			var px = new byte[row * this.canvas.Height];
			for (int y = 0; y < this.canvas.Height; y++)
			{
				System.Runtime.InteropServices.Marshal.Copy(data.Scan0 + y * data.Stride, px, y * row, row);
			}

			return px;
		}
		finally
		{
			this.canvas.UnlockBits(data);
		}
	}

	/// <summary>Saves the canvas as PNG.</summary>
	public void Save(string path) => this.canvas.Save(path, ImageFormat.Png);

	public void Dispose()
	{
		this.painter.Dispose();
		this.g.Dispose();
		this.canvas.Dispose();
	}
}

/// <summary>
/// Paints <see cref="UiItem"/>s with System.Drawing: clips and transforms through Graphics.Save/Restore, rounded
/// rectangles as GraphicsPaths of four arcs, the radial gradient as a PathGradientBrush on the circle, icons with
/// DrawImage (HighQualityBilinear). Groups (layers) are drawn into an offscreen bitmap and composited with a ColorMatrix
/// alpha, the standard GDI+ way; the opacity mask multiplies the offscreen pixels by the fade. With SDM
/// (BENCH_SDM_EFFECTS) the mask, the shadows and the backdrop blur use SDM's own effects API
/// (System.Drawing.Imaging.ImageEffects: ApplyOpacityMask, DropShadow, GaussianBlur), as the comparators use their
/// libraries' built-in filters; GDI+ has no blur, so its shadows and backdrops use <see cref="BoxBlur"/> and its mask a
/// per-pixel loop, what a GDI+ application has to do itself. Brushes, pens, fonts, paths and offscreen bitmaps are
/// created once and reused, as a UI framework caches its resources.
/// </summary>
internal sealed class SdUiPainter : IDisposable
{
	private readonly Bitmap canvas;
	private readonly Bitmap atlas;
	private readonly FontFamily family = new(Inputs.FontFamily);
	private readonly Dictionary<float, Font> fonts = new();
	private readonly Dictionary<uint, SolidBrush> solids = new();
	private readonly Dictionary<(uint, float, bool), Pen> pens = new();
	private readonly Dictionary<UiItem, Brush> gradients = new();
	private readonly Dictionary<UiItem, (RectangleF Rect, GraphicsPath Path)> paths = new();
	private readonly Dictionary<UiItem, (Bitmap Bitmap, Graphics G)> offscreen = new();
#if BENCH_SDM_EFFECTS
	private readonly Dictionary<UiItem, Brush> masks = new();
#endif
	private readonly Stack<object> stack = new();
	private Graphics g;

	public SdUiPainter(Bitmap canvas, Graphics g)
	{
		this.canvas = canvas;
		this.g = g;
		g.InterpolationMode = InterpolationMode.HighQualityBilinear;
		uint[] px = UiScenes.IconAtlas();
		this.atlas = new Bitmap(256, 32, PixelFormat.Format32bppPArgb);
		var data = this.atlas.LockBits(new Rectangle(0, 0, 256, 32), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
		for (int y = 0; y < 32; y++)
		{
			System.Runtime.InteropServices.Marshal.Copy((int[])(object)px, y * 256, data.Scan0 + y * data.Stride, 256);
		}

		this.atlas.UnlockBits(data);
	}

	/// <summary>Sets Graphics.FractionalGridFitAdvances = true where the property exists (SDM 4.2).</summary>
	public static void FractionalGridFit(Graphics g) =>
		typeof(Graphics).GetProperty("FractionalGridFitAdvances")?.SetValue(g, true);

	/// <summary>Repaints the controls that intersect the dirty rectangle, clipped to it.</summary>
	public void PaintDirty(UiScene scene, (float X, float Y, float W, float H) r)
	{
		var state = this.g.Save();
		this.g.SetClip(new RectangleF(r.X, r.Y, r.W, r.H));
		foreach (var e in scene.Elements)
		{
			if (e.Intersects(r.X, r.Y, r.W, r.H))
			{
				this.Paint(scene.Items, e.First, e.Count);
			}
		}

		this.g.Restore(state);
	}

	/// <summary>Paints items [first, first + count).</summary>
	public void Paint(List<UiItem> items, int first, int count)
	{
		for (int i = first; i < first + count; i++)
		{
			var it = items[i];
			if (it.Hidden)
			{
				continue;
			}

			switch (it.Kind)
			{
				case UiKind.Fill:
					this.Fill(it);
					break;
				case UiKind.Stroke:
				{
					var pen = this.Pen(it.C0, it.StrokeWidth, it.Dashed);
					if (it.R > 0)
					{
						this.g.DrawPath(pen, this.Path(it));
					}
					else
					{
						this.g.DrawRectangle(pen, it.X, it.Y, it.W, it.H);
					}

					break;
				}

				case UiKind.Line:
					this.g.DrawLine(this.Pen(it.C0, it.StrokeWidth, false), it.X, it.Y, it.X + it.W, it.Y + it.H);
					break;
				case UiKind.Text:
					this.g.DrawString(it.Text, this.Font(it.Size), this.Solid(it.C0), it.X, it.Y);
					break;
				case UiKind.Icon:
					this.g.DrawImage(this.atlas, new RectangleF(it.X, it.Y, it.W, it.H), new RectangleF(it.Icon * 32, 0, 32, 32), GraphicsUnit.Pixel);
					break;
				case UiKind.Clip:
					this.stack.Push(this.g.Save());
					if (it.R > 0)
					{
						this.g.SetClip(this.Path(it), CombineMode.Intersect);
					}
					else
					{
						this.g.SetClip(new RectangleF(it.X, it.Y, it.W, it.H), CombineMode.Intersect);
					}

					break;
				case UiKind.Transform:
					this.stack.Push(this.g.Save());
					this.g.TranslateTransform(it.Tx, it.Ty);
					this.g.ScaleTransform(it.Sx, it.Sy);
					break;
				case UiKind.Unclip:
				case UiKind.Untransform:
					this.g.Restore((GraphicsState)this.stack.Pop());
					break;
				case UiKind.Layer:
					this.PushLayer(it);
					break;
				case UiKind.Unlayer:
					this.PopLayer();
					break;
				case UiKind.Shadow:
					this.Shadow(it);
					break;
				case UiKind.Backdrop:
					this.Backdrop(it);
					break;
			}
		}
	}

	public void Dispose()
	{
		foreach (var f in this.fonts.Values)
		{
			f.Dispose();
		}

		foreach (var (b, og) in this.offscreen.Values)
		{
			og.Dispose();
			b.Dispose();
		}

#if BENCH_SDM_EFFECTS
		foreach (var m in this.masks.Values)
		{
			m.Dispose();
		}

#endif
		this.atlas.Dispose();
	}

	private void Fill(UiItem it)
	{
		Brush brush = it.Brush == UiBrush.Solid ? this.Solid(it.C0) : this.Gradient(it);
		if (it.Brush == UiBrush.Radial && it.R * 2 >= it.W)
		{
			this.g.FillEllipse(brush, it.X, it.Y, it.W, it.H);
		}
		else if (it.R > 0)
		{
			this.g.FillPath(brush, this.Path(it));
		}
		else
		{
			this.g.FillRectangle(brush, it.X, it.Y, it.W, it.H);
		}
	}

	private void PushLayer(UiItem it)
	{
		if (!this.offscreen.TryGetValue(it, out var off))
		{
			var b = new Bitmap((int)Math.Ceiling(it.W), (int)Math.Ceiling(it.H), PixelFormat.Format32bppPArgb);
			var og = Sd.Antialiased(b);
			og.TextRenderingHint = TextRenderingHint.AntiAlias;
			og.InterpolationMode = InterpolationMode.HighQualityBilinear;
			off = (b, og);
			this.offscreen[it] = off;
		}

		off.G.ResetTransform();
		off.G.ResetClip();
		off.G.Clear(Color.Transparent);
		off.G.TranslateTransform(-it.X, -it.Y);
		this.stack.Push((this.g, it));
		this.g = off.G;
	}

	private void PopLayer()
	{
		var (parent, it) = ((Graphics, UiItem))this.stack.Pop();
		this.g = parent;
		var bitmap = this.offscreen[it].Bitmap;
		if (it.Mask)
		{
			ApplyMask(it, bitmap);
		}

		using var attributes = new ImageAttributes();
		attributes.SetColorMatrix(new ColorMatrix { Matrix33 = it.Opacity });
		this.g.DrawImage(bitmap, new Rectangle((int)it.X, (int)it.Y, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, attributes);
	}

#if BENCH_SDM_EFFECTS
	/// <summary>Multiplies the layer by the left-to-right fade (opaque to transparent), with SDM's ApplyOpacityMask.</summary>
	private void ApplyMask(UiItem it, Bitmap b)
	{
		if (!this.masks.TryGetValue(it, out var brush))
		{
			brush = new LinearGradientBrush(new PointF(0, 0), new PointF(b.Width, 0), Color.Black, Color.Transparent);
			this.masks[it] = brush;
		}

		ImageEffects.ApplyOpacityMask(b, new Rectangle(0, 0, b.Width, b.Height), brush);
	}
#else
	/// <summary>Multiplies every pixel (premultiplied) by the left-to-right fade.</summary>
	private static unsafe void ApplyMask(UiItem it, Bitmap b)
	{
		var data = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
		try
		{
			var alpha = new int[b.Width];
			for (int x = 0; x < b.Width; x++)
			{
				alpha[x] = (int)MathF.Round(UiScenes.MaskAlpha(x, b.Width) * 255);
			}

			for (int y = 0; y < b.Height; y++)
			{
				byte* row = (byte*)data.Scan0 + y * data.Stride;
				for (int x = 0; x < b.Width; x++)
				{
					int a = alpha[x];
					byte* p = row + x * 4;
					p[0] = (byte)((p[0] * a + 127) / 255);
					p[1] = (byte)((p[1] * a + 127) / 255);
					p[2] = (byte)((p[2] * a + 127) / 255);
					p[3] = (byte)((p[3] * a + 127) / 255);
				}
			}
		}
		finally
		{
			b.UnlockBits(data);
		}
	}
#endif

#if BENCH_SDM_EFFECTS
	/// <summary>Draws the blurred shadow of the rounded rectangle, offset, with SDM's DropShadow.</summary>
	private void Shadow(UiItem it) =>
		ImageEffects.DropShadow(this.g, this.Path(it), Sd.Argb(it.C0), it.Sigma, new PointF(it.Dx, it.Dy));
#else
	/// <summary>Draws the shape in the shadow colour into an offscreen bitmap with a 3-sigma margin, blurs it, draws it offset.</summary>
	private unsafe void Shadow(UiItem it)
	{
		int m = (int)Math.Ceiling(3 * it.Sigma);
		if (!this.offscreen.TryGetValue(it, out var off))
		{
			var b = new Bitmap((int)Math.Ceiling(it.W) + 2 * m, (int)Math.Ceiling(it.H) + 2 * m, PixelFormat.Format32bppPArgb);
			off = (b, Sd.Antialiased(b));
			this.offscreen[it] = off;
		}

		off.G.Clear(Color.Transparent);
		using (var path = RoundedPath(m, m, it.W, it.H, it.R))
		{
			off.G.FillPath(this.Solid(it.C0), path);
		}

		var data = off.Bitmap.LockBits(new Rectangle(0, 0, off.Bitmap.Width, off.Bitmap.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
		try
		{
			BoxBlur.Gaussian(new Span<byte>((void*)data.Scan0, data.Stride * data.Height), data.Width, data.Height, data.Stride, it.Sigma);
		}
		finally
		{
			off.Bitmap.UnlockBits(data);
		}

		this.g.DrawImage(off.Bitmap, new Rectangle((int)(it.X - m + it.Dx), (int)(it.Y - m + it.Dy), off.Bitmap.Width, off.Bitmap.Height));
	}
#endif

	/// <summary>Copies the canvas region behind the panel, blurs it and draws it back clipped to the panel.</summary>
	private unsafe void Backdrop(UiItem it)
	{
		var r = Rectangle.Intersect(new Rectangle((int)it.X, (int)it.Y, (int)Math.Ceiling(it.W), (int)Math.Ceiling(it.H)), new Rectangle(0, 0, this.canvas.Width, this.canvas.Height));
		if (!this.offscreen.TryGetValue(it, out var off))
		{
			var b = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppPArgb);
			off = (b, Graphics.FromImage(b));
			this.offscreen[it] = off;
		}

#if BENCH_SDM_EFFECTS
		// DrawImage copies on the graphics card when the canvas is there, as the comparators' snapshots do.
		using (var copy = Graphics.FromImage(off.Bitmap))
		{
			copy.CompositingMode = CompositingMode.SourceCopy;
			copy.DrawImage(this.canvas, new Rectangle(0, 0, r.Width, r.Height), r, GraphicsUnit.Pixel);
		}
#else
		this.g.Flush(FlushIntention.Sync);
		var src = this.canvas.LockBits(r, ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
		var dst = off.Bitmap.LockBits(new Rectangle(0, 0, r.Width, r.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
		try
		{
			for (int y = 0; y < r.Height; y++)
			{
				Buffer.MemoryCopy((byte*)src.Scan0 + y * src.Stride, (byte*)dst.Scan0 + y * dst.Stride, dst.Stride, r.Width * 4);
			}

			BoxBlur.Gaussian(new Span<byte>((void*)dst.Scan0, dst.Stride * dst.Height), r.Width, r.Height, dst.Stride, it.Sigma);
		}
		finally
		{
			off.Bitmap.UnlockBits(dst);
			this.canvas.UnlockBits(src);
		}
#endif

#if BENCH_SDM_EFFECTS
		// The edges repeat the nearest pixel, as BoxBlur's clamped edges and the comparators' clamp tile mode.
		ImageEffects.GaussianBlur(off.Bitmap, new Rectangle(0, 0, r.Width, r.Height), it.Sigma, BlurEdgeMode.Duplicate);
#endif

		var state = this.g.Save();
		this.g.SetClip(this.Path(it), CombineMode.Intersect);
		this.g.DrawImage(off.Bitmap, r);
		this.g.Restore(state);
	}

	private SolidBrush Solid(uint c)
	{
		if (!this.solids.TryGetValue(c, out var b))
		{
			b = new SolidBrush(Sd.Argb(c));
			this.solids[c] = b;
		}

		return b;
	}

	private Pen Pen(uint c, float width, bool dashed)
	{
		if (!this.pens.TryGetValue((c, width, dashed), out var p))
		{
			p = new Pen(Sd.Argb(c), width);
			if (dashed)
			{
				p.DashPattern = new[] { 2f, 2f };
			}

			this.pens[(c, width, dashed)] = p;
		}

		return p;
	}

	private Font Font(float size)
	{
		if (!this.fonts.TryGetValue(size, out var f))
		{
			f = new Font(this.family, size, FontStyle.Regular, GraphicsUnit.Pixel);
			this.fonts[size] = f;
		}

		return f;
	}

	private Brush Gradient(UiItem it)
	{
		if (!this.gradients.TryGetValue(it, out var b))
		{
			if (it.Brush == UiBrush.Linear)
			{
				b = new LinearGradientBrush(new RectangleF(it.X, it.Y, it.W, it.H), Sd.Argb(it.C0), Sd.Argb(it.C1), LinearGradientMode.Vertical) { WrapMode = WrapMode.TileFlipXY };
			}
			else
			{
				var circle = new GraphicsPath();
				circle.AddEllipse(it.X, it.Y, it.W, it.W);
				b = new PathGradientBrush(circle) { CenterColor = Sd.Argb(it.C0), SurroundColors = new[] { Sd.Argb(it.C1) }, CenterPoint = new PointF(it.X + it.W / 2, it.Y + it.W / 2) };
			}

			this.gradients[it] = b;
		}

		return b;
	}

	private GraphicsPath Path(UiItem it)
	{
		var rect = new RectangleF(it.X, it.Y, it.W, it.H);
		if (!this.paths.TryGetValue(it, out var p) || p.Rect != rect)
		{
			p.Path?.Dispose();
			p = (rect, RoundedPath(it.X, it.Y, it.W, it.H, it.R));
			this.paths[it] = p;
		}

		return p.Path;
	}

	private static GraphicsPath RoundedPath(float x, float y, float w, float h, float r)
	{
		var path = new GraphicsPath();
		if (r <= 0)
		{
			path.AddRectangle(new RectangleF(x, y, w, h));
			return path;
		}

		float d = Math.Min(2 * r, Math.Min(w, h));
		path.AddArc(x, y, d, d, 180, 90);
		path.AddArc(x + w - d, y, d, d, 270, 90);
		path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
		path.AddArc(x, y + h - d, d, d, 90, 90);
		path.CloseFigure();
		return path;
	}
}
