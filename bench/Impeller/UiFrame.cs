// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using BenchmarkDotNet.Attributes;
using Native = DrawingBenchmarks.Imp;

namespace DrawingBenchmarks;

/// <summary>
/// UiFrame (README.md, "UI frame suite") for Impeller: one complete frame per operation from the display list of
/// <see cref="UiScenes"/>, recorded into an Impeller display list and drawn on the GPU, in both variants (draw-only
/// with a GPU wait, and readback of the whole frame).
/// </summary>
public class UiFrame : ImpellerCanvasBenchmark
{
	private UiScene scene = null!;
	private ImpUiPainter painter = null!;
	private int frame;
	private IntPtr previous;

	/// <summary>Gets or sets the case.</summary>
	[Params("WindowFrame-1080p", "WindowFrame-4K", "WindowFrameZoom-1.25", "WindowFrameZoom-1.5", "WindowFrameZoom-2.0", "OpacityLayers", "Effects", "DirtyRegion", "DataGrid", "AnimationTick")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Builds the scene and the painter; DirtyRegion draws the full frame once.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.scene = UiScenes.Create(this.Case);
		this.CreateCanvas(this.scene.Width, this.scene.Height);
		this.painter = new ImpUiPainter(this.Canvas);
		if (this.Case == "DirtyRegion")
		{
			this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, this.Canvas.Begin());
			this.Canvas.EndAndWait();
			this.previous = this.Canvas.SnapshotTexture();
		}
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		this.painter?.Dispose();
		if (this.previous != IntPtr.Zero)
		{
			Native.ImpellerTextureRelease(this.previous);
		}

		base.GlobalCleanup();
	}

	/// <inheritdoc/>
	protected override void Frame(bool readback)
	{
		switch (this.Case)
		{
			case "DirtyRegion":
			{
				// Impeller's surface is cleared on every draw: the retained frame is drawn first (a GPU copy, what a
				// GL compositor without buffer age does), then the dirty controls clipped to the dirty rectangle.
				var dl = this.Canvas.Begin(clear: false);
				var origin = new Native.Point(0, 0);
				unsafe
				{
					// The GL texture is bottom-up: flip it vertically.
					Native.ImpellerDisplayListBuilderSave(dl);
					Native.ImpellerDisplayListBuilderTranslate(dl, 0, this.scene.Height);
					Native.ImpellerDisplayListBuilderScale(dl, 1, -1);
					Native.ImpellerDisplayListBuilderDrawTexture(dl, this.previous, &origin, Native.Sampling.Nearest, IntPtr.Zero);
					Native.ImpellerDisplayListBuilderRestore(dl);
				}

				this.painter.PaintDirty(this.scene, UiScenes.DirtyRect, dl);
				this.End(readback);
				return;
			}
			case "DataGrid":
				UiScenes.SetScroll(this.scene, this.frame++);
				break;
			case "AnimationTick":
			{
				UiScenes.SetAnimationFrame(this.scene, this.frame++);
				long t0 = Stopwatch.GetTimestamp();
				this.Draw(this.Canvas.Begin());
				this.End(readback);
				FrameStats.Record(readback ? "Impeller_Readback" : "Impeller", Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
				return;
			}
		}

		this.Draw(this.Canvas.Begin());
		this.End(readback);
	}

	/// <inheritdoc/>
	protected override void Draw(IntPtr dl) => this.painter.Paint(this.scene.Items, 0, this.scene.Items.Count, dl);
}

/// <summary>
/// Records <see cref="UiItem"/>s into an Impeller display list: clips and transforms through Save/Restore, groups
/// through SaveLayer with an alpha paint (the mask as a DstIn gradient over the layer), text as paragraphs at the
/// System.Drawing inset of 1/6 em, icons with DrawTextureRect (linear), the drop shadow as the offset rounded rectangle
/// with a normal blur mask filter, and the backdrop as a SaveLayer with a blur backdrop filter inside the rounded clip.
/// Paints and colour sources are cached; text is laid out every frame.
/// </summary>
internal sealed unsafe class ImpUiPainter : IDisposable
{
	private readonly IntPtr atlas;
	private readonly ImpText text = new();
	private readonly IntPtr solid = Native.ImpellerPaintNew();
	private readonly IntPtr stroke = ImpPaint.Stroke(0xFF000000, 1);
	private readonly Dictionary<UiItem, IntPtr> paints = new();
	private readonly Dictionary<UiItem, IntPtr> masks = new();
	private readonly Dictionary<UiItem, IntPtr> filters = new();
	private readonly Stack<UiItem> layers = new();

	public ImpUiPainter(ImpellerCanvas canvas)
	{
		this.atlas = canvas.CreateTexture(UiScenes.IconAtlas(), 256, 32);
	}

	/// <summary>Repaints the controls that intersect the dirty rectangle, clipped to it.</summary>
	public void PaintDirty(UiScene scene, (float X, float Y, float W, float H) r, IntPtr dl)
	{
		Native.ImpellerDisplayListBuilderSave(dl);
		var rect = new Native.Rect(r.X, r.Y, r.W, r.H);
		Native.ImpellerDisplayListBuilderClipRect(dl, &rect, Native.ClipOp.Intersect);
		foreach (var e in scene.Elements)
		{
			if (e.Intersects(r.X, r.Y, r.W, r.H))
			{
				this.Paint(scene.Items, e.First, e.Count, dl);
			}
		}

		Native.ImpellerDisplayListBuilderRestore(dl);
	}

	/// <summary>Paints items [first, first + count).</summary>
	public void Paint(List<UiItem> items, int first, int count, IntPtr dl)
	{
		for (int i = first; i < first + count; i++)
		{
			var it = items[i];
			if (it.Hidden)
			{
				continue;
			}

			var rect = new Native.Rect(it.X, it.Y, it.W, it.H);
			var radii = Native.Radii.All(it.R);
			switch (it.Kind)
			{
				case UiKind.Fill:
				{
					IntPtr p;
					if (it.Brush == UiBrush.Solid)
					{
						p = this.solid;
						ImpPaint.SetColor(p, it.C0);
					}
					else
					{
						p = this.Gradient(it);
					}

					if (it.Brush == UiBrush.Radial && it.R * 2 >= it.W)
					{
						Native.ImpellerDisplayListBuilderDrawOval(dl, &rect, p);
					}
					else if (it.R > 0)
					{
						Native.ImpellerDisplayListBuilderDrawRoundedRect(dl, &rect, &radii, p);
					}
					else
					{
						Native.ImpellerDisplayListBuilderDrawRect(dl, &rect, p);
					}

					break;
				}

				case UiKind.Stroke:
				{
					ImpPaint.SetColor(this.stroke, it.C0);
					Native.ImpellerPaintSetStrokeWidth(this.stroke, it.StrokeWidth);
					if (it.Dashed)
					{
						// 2 on, 2 off (in stroke widths) along the four edges: Impeller dashes lines only.
						float d = 2 * it.StrokeWidth;
						var a = new Native.Point(it.X, it.Y);
						var b = new Native.Point(it.X + it.W, it.Y);
						var c = new Native.Point(it.X + it.W, it.Y + it.H);
						var e = new Native.Point(it.X, it.Y + it.H);
						Native.ImpellerDisplayListBuilderDrawDashedLine(dl, &a, &b, d, d, this.stroke);
						Native.ImpellerDisplayListBuilderDrawDashedLine(dl, &b, &c, d, d, this.stroke);
						Native.ImpellerDisplayListBuilderDrawDashedLine(dl, &c, &e, d, d, this.stroke);
						Native.ImpellerDisplayListBuilderDrawDashedLine(dl, &e, &a, d, d, this.stroke);
					}
					else if (it.R > 0)
					{
						Native.ImpellerDisplayListBuilderDrawRoundedRect(dl, &rect, &radii, this.stroke);
					}
					else
					{
						Native.ImpellerDisplayListBuilderDrawRect(dl, &rect, this.stroke);
					}

					break;
				}

				case UiKind.Line:
				{
					ImpPaint.SetColor(this.stroke, it.C0);
					Native.ImpellerPaintSetStrokeWidth(this.stroke, it.StrokeWidth);
					var a = new Native.Point(it.X, it.Y);
					var b = new Native.Point(it.X + it.W, it.Y + it.H);
					Native.ImpellerDisplayListBuilderDrawLine(dl, &a, &b, this.stroke);
					break;
				}

				case UiKind.Text:
					this.text.Draw(dl, it.Text, it.X + it.Size / 6f, it.Y, it.Size, it.C0);
					break;
				case UiKind.Icon:
				{
					var src = new Native.Rect(it.Icon * 32, 0, 32, 32);
					Native.ImpellerDisplayListBuilderDrawTextureRect(dl, this.atlas, &src, &rect, Native.Sampling.Linear, IntPtr.Zero);
					break;
				}

				case UiKind.Clip:
					Native.ImpellerDisplayListBuilderSave(dl);
					if (it.R > 0)
					{
						Native.ImpellerDisplayListBuilderClipRoundedRect(dl, &rect, &radii, Native.ClipOp.Intersect);
					}
					else
					{
						Native.ImpellerDisplayListBuilderClipRect(dl, &rect, Native.ClipOp.Intersect);
					}

					break;
				case UiKind.Transform:
					Native.ImpellerDisplayListBuilderSave(dl);
					Native.ImpellerDisplayListBuilderTranslate(dl, it.Tx, it.Ty);
					Native.ImpellerDisplayListBuilderScale(dl, it.Sx, it.Sy);
					break;
				case UiKind.Layer:
					Native.ImpellerDisplayListBuilderSaveLayer(dl, &rect, this.LayerPaint(it), IntPtr.Zero);
					this.layers.Push(it);
					break;
				case UiKind.Unlayer:
				{
					// The mask fades the layer's content (DstIn) before the layer is composited with its opacity.
					var layer = this.layers.Pop();
					if (layer.Mask)
					{
						var lr = new Native.Rect(layer.X, layer.Y, layer.W, layer.H);
						Native.ImpellerDisplayListBuilderDrawRect(dl, &lr, this.MaskPaint(layer));
					}

					Native.ImpellerDisplayListBuilderRestore(dl);
					break;
				}

				case UiKind.Unclip:
				case UiKind.Untransform:
					Native.ImpellerDisplayListBuilderRestore(dl);
					break;
				case UiKind.Shadow:
				{
					// Drop shadow only: the shape offset by (Dx, Dy), blurred (sigma), in the shadow colour.
					var sr = new Native.Rect(it.X + it.Dx, it.Y + it.Dy, it.W, it.H);
					Native.ImpellerDisplayListBuilderDrawRoundedRect(dl, &sr, &radii, this.ShadowPaint(it));
					break;
				}

				case UiKind.Backdrop:
					Native.ImpellerDisplayListBuilderSave(dl);
					Native.ImpellerDisplayListBuilderClipRoundedRect(dl, &rect, &radii, Native.ClipOp.Intersect);
					Native.ImpellerDisplayListBuilderSaveLayer(dl, &rect, IntPtr.Zero, this.Blur(it));
					Native.ImpellerDisplayListBuilderRestore(dl);
					Native.ImpellerDisplayListBuilderRestore(dl);
					break;
			}
		}
	}

	public void Dispose()
	{
		foreach (var p in this.paints.Values)
		{
			Native.ImpellerPaintRelease(p);
		}

		foreach (var p in this.masks.Values)
		{
			Native.ImpellerPaintRelease(p);
		}

		foreach (var f in this.filters.Values)
		{
			Native.ImpellerImageFilterRelease(f);
		}

		Native.ImpellerPaintRelease(this.solid);
		Native.ImpellerPaintRelease(this.stroke);
		Native.ImpellerTextureRelease(this.atlas);
		this.text.Dispose();
	}

	private IntPtr Gradient(UiItem it)
	{
		if (!this.paints.TryGetValue(it, out var p))
		{
			var colors = stackalloc Native.Color[2] { Native.Color.From(it.C0), Native.Color.From(it.C1) };
			var stops = stackalloc float[2] { 0, 1 };
			IntPtr source;
			if (it.Brush == UiBrush.Linear)
			{
				var a = new Native.Point(it.X, it.Y);
				var b = new Native.Point(it.X, it.Y + it.H);
				source = Native.ImpellerColorSourceCreateLinearGradientNew(&a, &b, 2, colors, stops, Native.TileMode.Clamp, IntPtr.Zero);
			}
			else
			{
				var c = new Native.Point(it.X + it.W / 2, it.Y + it.W / 2);
				source = Native.ImpellerColorSourceCreateRadialGradientNew(&c, it.W / 2, 2, colors, stops, Native.TileMode.Clamp, IntPtr.Zero);
			}

			p = Native.ImpellerPaintNew();
			Native.ImpellerPaintSetColorSource(p, source);
			Native.ImpellerColorSourceRelease(source);
			this.paints[it] = p;
		}

		return p;
	}

	private IntPtr LayerPaint(UiItem it)
	{
		if (!this.paints.TryGetValue(it, out var p))
		{
			p = ImpPaint.Fill((uint)Math.Round(it.Opacity * 255) << 24);
			this.paints[it] = p;
		}

		return p;
	}

	private IntPtr MaskPaint(UiItem it)
	{
		if (!this.masks.TryGetValue(it, out var p))
		{
			var colors = stackalloc Native.Color[2] { Native.Color.From(0xFF000000), Native.Color.From(0x00000000) };
			var stops = stackalloc float[2] { 0, 1 };
			var a = new Native.Point(it.X, it.Y);
			var b = new Native.Point(it.X + it.W, it.Y);
			var source = Native.ImpellerColorSourceCreateLinearGradientNew(&a, &b, 2, colors, stops, Native.TileMode.Clamp, IntPtr.Zero);
			p = Native.ImpellerPaintNew();
			Native.ImpellerPaintSetColorSource(p, source);
			Native.ImpellerPaintSetBlendMode(p, Native.BlendMode.DestinationIn);
			Native.ImpellerColorSourceRelease(source);
			this.masks[it] = p;
		}

		return p;
	}

	private IntPtr ShadowPaint(UiItem it)
	{
		if (!this.paints.TryGetValue(it, out var p))
		{
			p = ImpPaint.Fill(it.C0);
			var blur = Native.ImpellerMaskFilterCreateBlurNew(0, it.Sigma);
			Native.ImpellerPaintSetMaskFilter(p, blur);
			Native.ImpellerMaskFilterRelease(blur);
			this.paints[it] = p;
		}

		return p;
	}

	private IntPtr Blur(UiItem it)
	{
		if (!this.filters.TryGetValue(it, out var f))
		{
			f = Native.ImpellerImageFilterCreateBlurNew(it.Sigma, it.Sigma, Native.TileMode.Clamp);
			this.filters[it] = f;
		}

		return f;
	}
}
