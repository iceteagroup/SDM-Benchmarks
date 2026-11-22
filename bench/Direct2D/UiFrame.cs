// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using Vortice;
using Vortice.Direct2D1;
using Vortice.Direct2D1.Effects;
using Vortice.DXGI;
using Vortice.Mathematics;
using BenchmarkDotNet.Attributes;
using D2DPixelFormat = Vortice.DCommon.PixelFormat;

namespace DrawingBenchmarks;

/// <summary>
/// UiFrame (README.md, "UI frame suite") for Direct2D: one complete frame per operation from the display list of
/// <see cref="UiScenes"/>, in both variants (draw-only with a GPU wait, and readback of the whole frame).
/// </summary>
public class UiFrame : D2DCanvasBenchmark
{
	private UiScene scene = null!;
	private D2DUiPainter painter = null!;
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
		this.painter = new D2DUiPainter(this.Canvas);
		if (this.Case == "DirtyRegion")
		{
			this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, this.Canvas.Begin());
			this.Canvas.EndAndWait();
		}
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		this.painter?.Dispose();
		base.GlobalCleanup();
	}

	/// <inheritdoc/>
	protected override void Frame(bool readback)
	{
		switch (this.Case)
		{
			case "DirtyRegion":
				this.painter.PaintDirty(this.scene, UiScenes.DirtyRect, this.Canvas.Begin(clear: false));
				this.End(readback);
				return;
			case "DataGrid":
				UiScenes.SetScroll(this.scene, this.frame++);
				break;
			case "AnimationTick":
			{
				UiScenes.SetAnimationFrame(this.scene, this.frame++);
				long t0 = Stopwatch.GetTimestamp();
				this.Draw(this.Canvas.Begin());
				this.End(readback);
				FrameStats.Record(readback ? "Direct2D_Readback" : "Direct2D", Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
				return;
			}
		}

		this.Draw(this.Canvas.Begin());
		this.End(readback);
	}

	/// <inheritdoc/>
	protected override void Draw(ID2D1DeviceContext c) => this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, c);
}

/// <summary>
/// Paints <see cref="UiItem"/>s with Direct2D: axis-aligned clips (PushAxisAlignedClip) and a layer with a rounded
/// geometric mask for the rounded clip, transforms on the context, groups as layers (PushLayer with an opacity, and an
/// opacity brush for the mask), text through DirectWrite (the System.Drawing inset of 1/6 em added), icons with
/// DrawBitmap (linear), the drop shadow with the built-in Shadow effect on a command list, and the backdrop as a copy of
/// the target region through the built-in GaussianBlur effect. Brushes, formats, geometries and effects are cached.
/// </summary>
internal sealed class D2DUiPainter : IDisposable
{
	private static readonly RawRectF Infinite = new(-1e7f, -1e7f, 1e7f, 1e7f);
	private readonly D2DCanvas canvas;
	private readonly ID2D1DeviceContext dc;
	private readonly ID2D1Bitmap1 atlas;
	private readonly ID2D1StrokeStyle1 dashed;
	private readonly Dictionary<uint, ID2D1SolidColorBrush> solids = new();
	private readonly Dictionary<float, D2DText> texts = new();
	private readonly Dictionary<UiItem, ID2D1Brush> gradients = new();
	private readonly Dictionary<UiItem, ID2D1Geometry> geometries = new();
	private readonly Dictionary<UiItem, (ID2D1Bitmap1? Bitmap, ID2D1Effect Effect)> effects = new();
	private readonly Stack<(char Kind, Matrix3x2 Transform)> stack = new();

	public D2DUiPainter(D2DCanvas canvas)
	{
		this.canvas = canvas;
		this.dc = canvas.Context;
		uint[] px = UiScenes.IconAtlas();
		var handle = GCHandle.Alloc(px, GCHandleType.Pinned);
		try
		{
			var props = new BitmapProperties1(new D2DPixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96, 96);
			this.atlas = this.dc.CreateBitmap(new SizeI(256, 32), handle.AddrOfPinnedObject(), 256 * 4, props);
		}
		finally
		{
			handle.Free();
		}

		this.dashed = D2D.Factory.CreateStrokeStyle(new StrokeStyleProperties1 { DashStyle = DashStyle.Custom, MiterLimit = 10 }, new[] { 2f, 2f });
	}

	/// <summary>Repaints the controls that intersect the dirty rectangle, clipped to it.</summary>
	public void PaintDirty(UiScene scene, (float X, float Y, float W, float H) r, ID2D1DeviceContext c)
	{
		c.PushAxisAlignedClip(new RawRectF(r.X, r.Y, r.X + r.W, r.Y + r.H), AntialiasMode.PerPrimitive);
		foreach (var e in scene.Elements)
		{
			if (e.Intersects(r.X, r.Y, r.W, r.H))
			{
				this.Paint(scene.Items, e.First, e.Count, c);
			}
		}

		c.PopAxisAlignedClip();
	}

	/// <summary>Paints items [first, first + count).</summary>
	public void Paint(List<UiItem> items, int first, int count, ID2D1DeviceContext c)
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
					this.Fill(c, it);
					break;
				case UiKind.Stroke:
				{
					var brush = this.Solid(it.C0);
					var style = it.Dashed ? this.dashed : null;
					if (it.R > 0)
					{
						c.DrawRoundedRectangle(new RoundedRectangle(new System.Drawing.RectangleF(it.X, it.Y, it.W, it.H), it.R, it.R), brush, it.StrokeWidth, style!);
					}
					else
					{
						c.DrawRectangle(new RawRectF(it.X, it.Y, it.X + it.W, it.Y + it.H), brush, it.StrokeWidth, style!);
					}

					break;
				}

				case UiKind.Line:
					c.DrawLine(new Vector2(it.X, it.Y), new Vector2(it.X + it.W, it.Y + it.H), this.Solid(it.C0), it.StrokeWidth, null!);
					break;
				case UiKind.Text:
				{
					var t = this.Text(it.Size);
					c.DrawText(it.Text, t.Format, new Rect(it.X + t.Inset, it.Y, 4096, 512), this.Solid(it.C0), DrawTextOptions.None);
					break;
				}

				case UiKind.Icon:
					c.DrawBitmap(this.atlas, new Rect(it.X, it.Y, it.W, it.H), 1f, Vortice.Direct2D1.BitmapInterpolationMode.Linear, new Rect(it.Icon * 32, 0, 32, 32));
					break;
				case UiKind.Clip:
					if (it.R > 0)
					{
						var p = new LayerParameters1
						{
							ContentBounds = Infinite,
							GeometricMask = this.Geometry(it),
							MaskAntialiasMode = AntialiasMode.PerPrimitive,
							MaskTransform = Matrix3x2.Identity,
							Opacity = 1,
						};
						c.PushLayer(ref p, null!);
						this.stack.Push(('L', default));
					}
					else
					{
						c.PushAxisAlignedClip(new RawRectF(it.X, it.Y, it.X + it.W, it.Y + it.H), AntialiasMode.PerPrimitive);
						this.stack.Push(('A', default));
					}

					break;
				case UiKind.Transform:
				{
					var current = c.Transform;
					this.stack.Push(('T', current));
					c.Transform = Matrix3x2.CreateScale(it.Sx, it.Sy) * Matrix3x2.CreateTranslation(it.Tx, it.Ty) * current;
					break;
				}

				case UiKind.Layer:
				{
					var p = new LayerParameters1
					{
						ContentBounds = new RawRectF(it.X, it.Y, it.X + it.W, it.Y + it.H),
						MaskAntialiasMode = AntialiasMode.PerPrimitive,
						MaskTransform = Matrix3x2.Identity,
						Opacity = it.Opacity,
						OpacityBrush = it.Mask ? this.MaskBrush(it) : null!,
					};
					c.PushLayer(ref p, null!);
					this.stack.Push(('L', default));
					break;
				}

				case UiKind.Unclip:
				case UiKind.Untransform:
				case UiKind.Unlayer:
				{
					var (kind, transform) = this.stack.Pop();
					switch (kind)
					{
						case 'A':
							c.PopAxisAlignedClip();
							break;
						case 'L':
							c.PopLayer();
							break;
						default:
							c.Transform = transform;
							break;
					}

					break;
				}

				case UiKind.Shadow:
					this.Shadow(c, it);
					break;
				case UiKind.Backdrop:
					this.Backdrop(c, it);
					break;
			}
		}
	}

	public void Dispose()
	{
		foreach (var t in this.texts.Values)
		{
			t.Dispose();
		}

		foreach (var (b, e) in this.effects.Values)
		{
			e.Dispose();
			b?.Dispose();
		}

		foreach (var g in this.geometries.Values)
		{
			g.Dispose();
		}

		// Every device resource holds its device: all of them are released, so that the device is freed.
		foreach (var b in this.solids.Values)
		{
			b.Dispose();
		}

		foreach (var b in this.gradients.Values)
		{
			b.Dispose();
		}

		this.dashed.Dispose();
		this.atlas.Dispose();
	}

	private void Fill(ID2D1DeviceContext c, UiItem it)
	{
		ID2D1Brush brush = it.Brush == UiBrush.Solid ? this.Solid(it.C0) : this.Gradient(it);
		if (it.Brush == UiBrush.Radial && it.R * 2 >= it.W)
		{
			c.FillEllipse(new Ellipse(new Vector2(it.X + it.W / 2, it.Y + it.H / 2), it.W / 2, it.H / 2), brush);
		}
		else if (it.R > 0)
		{
			c.FillRoundedRectangle(new RoundedRectangle(new System.Drawing.RectangleF(it.X, it.Y, it.W, it.H), it.R, it.R), brush);
		}
		else
		{
			c.FillRectangle(new Rect(it.X, it.Y, it.W, it.H), brush);
		}
	}

	/// <summary>The drop shadow: the shape drawn into a command list, through the Shadow effect, drawn offset.</summary>
	private void Shadow(ID2D1DeviceContext c, UiItem it)
	{
		if (!this.effects.TryGetValue(it, out var fx))
		{
			uint col = it.C0;
			fx = (null, new Shadow(c)
			{
				BlurStandardDeviation = it.Sigma,
				Color = new Vector4(((col >> 16) & 0xFF) / 255f, ((col >> 8) & 0xFF) / 255f, (col & 0xFF) / 255f, (col >> 24) / 255f),
				Optimization = ShadowOptimization.Balanced,
			});
			this.effects[it] = fx;
		}

		using var list = c.CreateCommandList();
		var target = c.Target;
		c.Target = list;
		c.FillRoundedRectangle(new RoundedRectangle(new System.Drawing.RectangleF(it.X, it.Y, it.W, it.H), it.R, it.R), this.Solid(0xFF000000));
		c.Target = target;
		target?.Dispose();
		list.Close().CheckError();
		fx.Effect.SetInput(0, list, true);
		c.DrawImage(fx.Effect, new Vector2(it.Dx, it.Dy), InterpolationMode.Linear, CompositeMode.SourceOver);
		fx.Effect.SetInput(0, null!, true);
	}

	/// <summary>The backdrop: the target region copied into a bitmap, through the GaussianBlur effect (hard border), under a rounded clip.</summary>
	private void Backdrop(ID2D1DeviceContext c, UiItem it)
	{
		int x = (int)it.X, y = (int)it.Y, w = (int)Math.Ceiling(it.W), h = (int)Math.Ceiling(it.H);
		if (!this.effects.TryGetValue(it, out var fx))
		{
			var props = new BitmapProperties1(new D2DPixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96, 96, BitmapOptions.None);
			var bmp = c.CreateBitmap(new SizeI(w, h), props);
			var blur = new GaussianBlur(c) { StandardDeviation = it.Sigma, BorderMode = BorderMode.Hard, Optimization = GaussianBlurOptimization.Balanced };
			blur.SetInput(0, bmp, true);
			fx = (bmp, blur);
			this.effects[it] = fx;
		}

		fx.Bitmap!.CopyFromBitmap(new System.Drawing.Point(0, 0), this.canvas.TargetBitmap, new System.Drawing.Rectangle(x, y, w, h)).CheckError();
		var p = new LayerParameters1
		{
			ContentBounds = Infinite,
			GeometricMask = this.Geometry(it),
			MaskAntialiasMode = AntialiasMode.PerPrimitive,
			MaskTransform = Matrix3x2.Identity,
			Opacity = 1,
		};
		c.PushLayer(ref p, null!);
		c.DrawImage(fx.Effect, new Vector2(x, y), InterpolationMode.Linear, CompositeMode.SourceOver);
		c.PopLayer();
	}

	private ID2D1SolidColorBrush Solid(uint color)
	{
		if (!this.solids.TryGetValue(color, out var b))
		{
			b = this.dc.CreateSolidColorBrush(D2D.Color(color));
			this.solids[color] = b;
		}

		return b;
	}

	private D2DText Text(float size)
	{
		if (!this.texts.TryGetValue(size, out var t))
		{
			t = new D2DText(size: size);
			this.texts[size] = t;
		}

		return t;
	}

	private ID2D1Brush Gradient(UiItem it)
	{
		if (!this.gradients.TryGetValue(it, out var b))
		{
			using var stops = this.dc.CreateGradientStopCollection(new[] { new GradientStop(0, D2D.Color(it.C0)), new GradientStop(1, D2D.Color(it.C1)) });
			b = it.Brush == UiBrush.Linear
				? this.dc.CreateLinearGradientBrush(new LinearGradientBrushProperties(new Vector2(it.X, it.Y), new Vector2(it.X, it.Y + it.H)), stops)
				: this.dc.CreateRadialGradientBrush(new RadialGradientBrushProperties(new Vector2(it.X + it.W / 2, it.Y + it.W / 2), Vector2.Zero, it.W / 2, it.W / 2), stops);
			this.gradients[it] = b;
		}

		return b;
	}

	/// <summary>The opacity brush of a masked layer: black, alpha 1 at the left edge to 0 at the right edge.</summary>
	private ID2D1Brush MaskBrush(UiItem it)
	{
		if (!this.gradients.TryGetValue(it, out var b))
		{
			using var stops = this.dc.CreateGradientStopCollection(new[] { new GradientStop(0, new Color4(0, 0, 0, 1)), new GradientStop(1, new Color4(0, 0, 0, 0)) });
			b = this.dc.CreateLinearGradientBrush(new LinearGradientBrushProperties(new Vector2(it.X, it.Y), new Vector2(it.X + it.W, it.Y)), stops);
			this.gradients[it] = b;
		}

		return b;
	}

	private ID2D1Geometry Geometry(UiItem it)
	{
		if (!this.geometries.TryGetValue(it, out var g))
		{
			g = D2D.Factory.CreateRoundedRectangleGeometry(new RoundedRectangle(new System.Drawing.RectangleF(it.X, it.Y, it.W, it.H), it.R, it.R));
			this.geometries[it] = g;
		}

		return g;
	}
}
