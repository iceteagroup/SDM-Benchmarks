// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// UiFrame (README.md, "UI frame suite") for SkiaSharp: one complete frame per operation from the display list of
/// <see cref="UiScenes"/>, on a CPU raster canvas.
/// </summary>
public class UiFrame : CmpCanvasBenchmark
{
	private UiScene scene = null!;
	private SkUiPainter painter = null!;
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
		this.painter = new SkUiPainter(this.Sk);
		if (this.Case == "DirtyRegion")
		{
			this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, this.BeginSkia());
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
	public void SkiaSharp()
	{
		switch (this.Case)
		{
			case "DirtyRegion":
				this.painter.PaintDirty(this.scene, UiScenes.DirtyRect, this.Sk);
				this.Finish();
				return;
			case "DataGrid":
				UiScenes.SetScroll(this.scene, this.frame++);
				break;
			case "AnimationTick":
			{
				UiScenes.SetAnimationFrame(this.scene, this.frame++);
				long t0 = Stopwatch.GetTimestamp();
				this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, this.BeginSkia());
				this.Finish();
				FrameStats.Record(SkTarget.FrameKey, Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
				return;
			}
		}

		this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, this.BeginSkia());
		this.Finish();
	}

#if BENCH_SKIA_GPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="SkTarget"/>).</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => SkTarget.WithReadback(() => this.SkiaSharp());
#endif
}

/// <summary>
/// A throughput worker's own UI frame (<see cref="ThroughputCases.UiWorkloads"/>): bitmap, canvas, scene and painter,
/// set up as in <see cref="UiFrame"/>. DataGrid scrolls to a new offset every frame.
/// </summary>
internal sealed class SkUiWorker : IDisposable
{
	private readonly UiScene scene;
	private readonly SkTarget target;
	private readonly SKCanvas canvas;
	private readonly SkUiPainter painter;
	private readonly bool grid;
	private int frame;

	public SkUiWorker(string uiCase = "WindowFrame-1080p")
	{
		this.scene = UiScenes.Create(uiCase);
		this.grid = this.scene.Grid != null;
		this.target = new SkTarget(this.scene.Width, this.scene.Height);
		this.canvas = this.target.Canvas;
		this.painter = new SkUiPainter(this.canvas);
	}

	public void Frame()
	{
		if (this.grid)
		{
			UiScenes.SetScroll(this.scene, this.frame++);
		}

		this.canvas.Clear(SKColors.White);
		this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, this.canvas);
		this.target.Finish();
	}

	/// <summary>Returns a copy of the bitmap pixels.</summary>
	public byte[] Pixels() => this.target.Pixels();

	/// <summary>Saves the bitmap as PNG.</summary>
	public void Save(string path) => this.target.Save(path);

	public void Dispose()
	{
		this.painter.Dispose();
		this.target.Dispose();
	}
}

/// <summary>
/// Paints <see cref="UiItem"/>s with SkiaSharp: clips and transforms through Save/Restore, groups through SaveLayer
/// with an alpha paint (the mask as a DstIn gradient over the layer), text at the baseline with the System.Drawing inset
/// of 1/6 em, icons with linear sampling, the drop shadow with a drop-shadow image filter and the backdrop with a
/// SaveLayer backdrop blur. Paints, fonts and shaders are cached.
/// </summary>
internal sealed class SkUiPainter : IDisposable
{
	private readonly SKImage atlas;
	private readonly SKTypeface typeface;
	private readonly Dictionary<float, SKFont> fonts = new();
	private readonly Dictionary<UiItem, SKPaint> paints = new();
	private readonly SKPaint solid = new() { IsAntialias = true };
	private readonly SKPaint stroke = new() { IsAntialias = true, Style = SKPaintStyle.Stroke };
	private readonly SKPaint dashedStroke = new() { IsAntialias = true, Style = SKPaintStyle.Stroke, PathEffect = SKPathEffect.CreateDash(new[] { 2f, 2f }, 0) };
	private readonly SKPaint text = new() { IsAntialias = true };
	private readonly SKSamplingOptions linear = new(SKFilterMode.Linear, SKMipmapMode.None);

	public SkUiPainter(SKCanvas canvas)
	{
		uint[] px = UiScenes.IconAtlas();
		var info = new SKImageInfo(256, 32, SKColorType.Bgra8888, SKAlphaType.Premul);
		var handle = GCHandle.Alloc(px, GCHandleType.Pinned);
		try
		{
			using var pixmap = new SKPixmap(info, handle.AddrOfPinnedObject(), 256 * 4);
			this.atlas = SKImage.FromPixelCopy(pixmap);
		}
		finally
		{
			handle.Free();
		}

		this.typeface = Inputs.FontFile is { } f ? SKTypeface.FromFile(f) : SKTypeface.FromFamilyName(Inputs.FontFamily);
	}

	/// <summary>Repaints the controls that intersect the dirty rectangle, clipped to it.</summary>
	public void PaintDirty(UiScene scene, (float X, float Y, float W, float H) r, SKCanvas c)
	{
		c.Save();
		c.ClipRect(SKRect.Create(r.X, r.Y, r.W, r.H), SKClipOperation.Intersect, true);
		foreach (var e in scene.Elements)
		{
			if (e.Intersects(r.X, r.Y, r.W, r.H))
			{
				this.Paint(scene.Items, e.First, e.Count, c);
			}
		}

		c.Restore();
	}

	/// <summary>Paints items [first, first + count).</summary>
	public void Paint(List<UiItem> items, int first, int count, SKCanvas c)
	{
		for (int i = first; i < first + count; i++)
		{
			var it = items[i];
			if (it.Hidden)
			{
				continue;
			}

			var rect = SKRect.Create(it.X, it.Y, it.W, it.H);
			switch (it.Kind)
			{
				case UiKind.Fill:
				{
					SKPaint p;
					if (it.Brush == UiBrush.Solid)
					{
						p = this.solid;
						p.Color = new SKColor(it.C0);
					}
					else
					{
						p = this.Gradient(it);
					}

					if (it.Brush == UiBrush.Radial && it.R * 2 >= it.W)
					{
						c.DrawOval(rect, p);
					}
					else if (it.R > 0)
					{
						c.DrawRoundRect(rect, it.R, it.R, p);
					}
					else
					{
						c.DrawRect(rect, p);
					}

					break;
				}

				case UiKind.Stroke:
				{
					var p = it.Dashed ? this.dashedStroke : this.stroke;
					p.Color = new SKColor(it.C0);
					p.StrokeWidth = it.StrokeWidth;
					if (it.R > 0)
					{
						c.DrawRoundRect(rect, it.R, it.R, p);
					}
					else
					{
						c.DrawRect(rect, p);
					}

					break;
				}

				case UiKind.Line:
					this.stroke.Color = new SKColor(it.C0);
					this.stroke.StrokeWidth = it.StrokeWidth;
					c.DrawLine(it.X, it.Y, it.X + it.W, it.Y + it.H, this.stroke);
					break;
				case UiKind.Text:
				{
					var font = this.Font(it.Size);
					this.text.Color = new SKColor(it.C0);
					c.DrawText(it.Text, it.X + it.Size / 6f, it.Y - font.Metrics.Ascent, SKTextAlign.Left, font, this.text);
					break;
				}

				case UiKind.Icon:
					c.DrawImage(this.atlas, SKRect.Create(it.Icon * 32, 0, 32, 32), rect, this.linear, null);
					break;
				case UiKind.Clip:
					c.Save();
					if (it.R > 0)
					{
						using var rr = new SKRoundRect(rect, it.R);
						c.ClipRoundRect(rr, SKClipOperation.Intersect, true);
					}
					else
					{
						c.ClipRect(rect, SKClipOperation.Intersect, true);
					}

					break;
				case UiKind.Transform:
					c.Save();
					c.Translate(it.Tx, it.Ty);
					c.Scale(it.Sx, it.Sy);
					break;
				case UiKind.Layer:
					c.SaveLayer(rect, this.LayerPaint(it));
					this.layers.Push(it);
					break;
				case UiKind.Unlayer:
				{
					// The mask fades the layer's content (DstIn) before the layer is composited with its opacity.
					var layer = this.layers.Pop();
					if (layer.Mask)
					{
						c.DrawRect(SKRect.Create(layer.X, layer.Y, layer.W, layer.H), this.MaskPaint(layer));
					}

					c.Restore();
					break;
				}

				case UiKind.Unclip:
				case UiKind.Untransform:
					c.Restore();
					break;
				case UiKind.Shadow:
					c.DrawRoundRect(rect, it.R, it.R, this.Effect(it));
					break;
				case UiKind.Backdrop:
				{
					c.Save();
					using (var rr = new SKRoundRect(rect, it.R))
					{
						c.ClipRoundRect(rr, SKClipOperation.Intersect, true);
					}

					var rec = new SKCanvasSaveLayerRec { Bounds = rect, Backdrop = this.Effect(it).ImageFilter };
					c.SaveLayer(rec);
					c.Restore();
					c.Restore();
					break;
				}
			}

		}
	}

	public void Dispose()
	{
		foreach (var f in this.fonts.Values)
		{
			f.Dispose();
		}

		foreach (var p in this.paints.Values)
		{
			p.Dispose();
		}

		this.atlas.Dispose();
	}

	private readonly Stack<UiItem> layers = new();
	private readonly Dictionary<UiItem, SKPaint> masks = new();

	private SKFont Font(float size)
	{
		if (!this.fonts.TryGetValue(size, out var f))
		{
			f = new SKFont(this.typeface, size);
			this.fonts[size] = f;
		}

		return f;
	}

	private SKPaint Gradient(UiItem it)
	{
		if (!this.paints.TryGetValue(it, out var p))
		{
			var colors = new[] { new SKColor(it.C0), new SKColor(it.C1) };
			p = new SKPaint
			{
				IsAntialias = true,
				Shader = it.Brush == UiBrush.Linear
					? SKShader.CreateLinearGradient(new SKPoint(it.X, it.Y), new SKPoint(it.X, it.Y + it.H), colors, SKShaderTileMode.Clamp)
					: SKShader.CreateRadialGradient(new SKPoint(it.X + it.W / 2, it.Y + it.W / 2), it.W / 2, colors, SKShaderTileMode.Clamp),
			};
			this.paints[it] = p;
		}

		return p;
	}

	private SKPaint LayerPaint(UiItem it)
	{
		if (!this.paints.TryGetValue(it, out var p))
		{
			p = new SKPaint { Color = SKColors.Black.WithAlpha((byte)Math.Round(it.Opacity * 255)) };
			this.paints[it] = p;
		}

		return p;
	}

	private SKPaint MaskPaint(UiItem it)
	{
		if (!this.masks.TryGetValue(it, out var p))
		{
			p = new SKPaint
			{
				BlendMode = SKBlendMode.DstIn,
				Shader = SKShader.CreateLinearGradient(new SKPoint(it.X, it.Y), new SKPoint(it.X + it.W, it.Y), new[] { SKColors.Black, SKColors.Black.WithAlpha(0) }, SKShaderTileMode.Clamp),
			};
			this.masks[it] = p;
		}

		return p;
	}

	private SKPaint Effect(UiItem it)
	{
		if (!this.paints.TryGetValue(it, out var p))
		{
			p = it.Kind == UiKind.Shadow
				? new SKPaint { IsAntialias = true, Color = SKColors.Black, ImageFilter = SKImageFilter.CreateDropShadowOnly(it.Dx, it.Dy, it.Sigma, it.Sigma, new SKColor(it.C0)) }
				: new SKPaint { ImageFilter = SKImageFilter.CreateBlur(it.Sigma, it.Sigma, SKShaderTileMode.Clamp) };
			this.paints[it] = p;
		}

		return p;
	}
}
