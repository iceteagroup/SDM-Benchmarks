// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks;

/// <summary>
/// UiFrame (README.md, "UI frame suite") for WPF, software path: every operation rebuilds the frame's
/// <see cref="DrawingVisual"/> content from the display list of <see cref="UiScenes"/> (RenderOpen and the
/// DrawingContext calls, as a WPF element's OnRender does), renders it into a <see cref="RenderTargetBitmap"/> of the
/// frame size (96 dpi, Pbgra32: WPF's software rasterizer, on the calling thread) and copies the pixels into a reused
/// buffer (CopyPixels): a bitmap in memory, like SDM's output.
/// <para>
/// Threading: WPF objects belong to the thread that created them, which must be a single-threaded apartment. The
/// benchmark method carries [STAThread], so BenchmarkDotNet's in-process toolchain runs the case (GlobalSetup, every
/// iteration and GlobalCleanup) on its own STA thread: no marshalling to another thread, so no overhead in the measured
/// time. RenderTargetBitmap.Render is synchronous and needs no running Dispatcher loop.
/// </para>
/// </summary>
public class UiFrame : ISaveOutput
{
	private UiScene scene = null!;
	private WpfUiPainter painter = null!;
	private WpfCanvas canvas = null!;
	private int frame;

	/// <summary>Gets or sets the case.</summary>
	[Params("WindowFrame-1080p", "WindowFrame-4K", "WindowFrameZoom-1.25", "WindowFrameZoom-1.5", "WindowFrameZoom-2.0", "OpacityLayers", "Effects", "DirtyRegion", "DataGrid", "AnimationTick")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Builds the scene, the painter and the target; DirtyRegion renders the full frame once.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.scene = UiScenes.Create(this.Case);
		this.painter = new WpfUiPainter(this.scene.Width, this.scene.Height);
		this.canvas = new WpfCanvas(this.scene.Width, this.scene.Height);
		if (this.Case == "DirtyRegion")
		{
			this.painter.Paint(this.scene);
			this.canvas.Render(this.painter.Root);
		}
	}

	/// <summary>One frame: rebuild the visual, render it into the RenderTargetBitmap, copy the pixels out.</summary>
	[Benchmark]
	[STAThread]
	public void WPF_Software()
	{
		switch (this.Case)
		{
			case "DirtyRegion":
				// RenderTargetBitmap.Render composites over what the bitmap holds: the dirty controls, clipped, over the last frame.
				this.painter.PaintDirty(this.scene, UiScenes.DirtyRect);
				this.canvas.Render(this.painter.Root);
				return;
			case "DataGrid":
				UiScenes.SetScroll(this.scene, this.frame++);
				break;
			case "AnimationTick":
			{
				UiScenes.SetAnimationFrame(this.scene, this.frame++);
				long t0 = Stopwatch.GetTimestamp();
				this.painter.Paint(this.scene);
				this.canvas.Render(this.painter.Root);
				FrameStats.Record("WPF_Software", Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
				return;
			}
		}

		this.painter.Paint(this.scene);
		this.canvas.Render(this.painter.Root);
	}

	/// <inheritdoc/>
	public void SaveOutput(string path) => this.canvas.SavePng(path);
}

/// <summary>
/// A RenderTargetBitmap of the frame size (96 dpi, Pbgra32) and the reused CPU buffer its pixels are copied into.
/// </summary>
internal sealed class WpfCanvas
{
	private readonly RenderTargetBitmap target;

	public WpfCanvas(int width, int height)
	{
		this.Width = width;
		this.Height = height;
		this.target = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
		this.Pixels = new byte[width * height * 4];
	}

	public int Width { get; }

	public int Height { get; }

	/// <summary>Gets the pixels (Pbgra32, Width * 4 bytes per row) of the last <see cref="Render"/>.</summary>
	public byte[] Pixels { get; }

	/// <summary>
	/// Renders the visual over the bitmap's content (a full frame starts with an opaque background, the equivalent of
	/// Graphics.Clear) and copies the pixels into <see cref="Pixels"/>.
	/// </summary>
	public void Render(Visual visual)
	{
		this.target.Render(visual);
		this.target.CopyPixels(this.Pixels, this.Width * 4, 0);
	}

	public void SavePng(string path) => Wpf.SavePng(this.Pixels, this.Width, this.Height, path);
}

/// <summary>
/// A DrawingVisual with grayscale text antialiasing (as the other engines draw text) and high-quality bitmap scaling
/// (the icons): the Visual-level equivalents of TextOptions.TextRenderingMode and RenderOptions.BitmapScalingMode.
/// </summary>
internal sealed class FrameVisual : DrawingVisual
{
	public FrameVisual()
	{
		this.VisualTextRenderingMode = TextRenderingMode.Grayscale;
		this.VisualBitmapScalingMode = BitmapScalingMode.HighQuality;
	}
}

/// <summary>
/// Paints <see cref="UiItem"/>s with WPF's DrawingContext into the content of DrawingVisuals under one ContainerVisual
/// (<see cref="Root"/>), rebuilt every frame as an element's OnRender does:
/// <list type="bullet">
/// <item>fills and strokes: DrawRectangle / DrawRoundedRectangle (the render data of a RectangleGeometry with radii),
/// the radial badge with DrawEllipse; SolidColorBrush, LinearGradientBrush and RadialGradientBrush (absolute mapping);
/// pens with a flat-capped 2-on 2-off DashStyle (in stroke widths) for the dashed focus rectangle;</item>
/// <item>text: FormattedText (Arial, or the BENCH_FONT_FILE font, at the same pixel sizes; pixelsPerDip 1) with
/// TextFormattingMode.Ideal, i.e. unhinted outlines at fractional positions, the same as Direct2D's natural measuring
/// mode and the AntiAlias text of SDM and GDI+ (Display would snap glyphs to the pixel grid like GDI ClearType text);
/// grayscale antialiasing (<see cref="FrameVisual"/>); the System.Drawing inset of 1/6 em is added to x;</item>
/// <item>icons: CroppedBitmaps of a frozen BitmapSource atlas, DrawImage with BitmapScalingMode.HighQuality;</item>
/// <item>clip: PushClip (RectangleGeometry, with radii for the rounded clip); transforms: PushTransform; groups:
/// PushClip of the group's bounds and PushOpacity, plus PushOpacityMask with a horizontal LinearGradientBrush for the
/// masked layers;</item>
/// <item>the drop shadow: a child DrawingVisual holding the panel's own fill with a DropShadowEffect (as a WPF Border
/// with an effect: the panel fill that follows the shadow item is drawn there, under the effect); the backdrop: a child
/// DrawingVisual that redraws the content painted so far (VisualBrushes of the drawing visuals, over the panel plus the
/// blur margin) under a BlurEffect, inside a ContainerVisual clipped to the rounded panel. Effects are pixel shaders: on a GPU on screen,
/// emulated by the software renderer in a RenderTargetBitmap. Blur radius = 3 sigma (WPF's radius is the kernel's
/// extent).</item>
/// </list>
/// Brushes, pens, geometries, transforms and bitmaps are frozen and cached (recreated when an item moves), as WPF
/// applications should.
/// </summary>
internal sealed class WpfUiPainter
{
	private readonly ContainerVisual root = new();
	private readonly int width;
	private readonly int height;
	private readonly Typeface typeface;
	private readonly CroppedBitmap[] icons = new CroppedBitmap[8];
	private readonly Dictionary<uint, SolidColorBrush> solids = new();
	private readonly Dictionary<(uint, float, bool), Pen> pens = new();
	private readonly Dictionary<UiItem, Brush> gradients = new();
	private readonly Dictionary<UiItem, ((float, float, float, float, float) Key, Geometry Geometry)> clips = new();
	private readonly Dictionary<UiItem, ((float, float, float, float) Key, Transform Transform)> transforms = new();
	private readonly Dictionary<UiItem, Effect> effects = new();
	private readonly Dictionary<FrameVisual, VisualBrush> visualBrushes = new();
	private readonly Stack<int> pushes = new();
	private readonly List<FrameVisual> drawn = new();
	private readonly RectangleGeometry frameClip;
	private int child;
	private DrawingContext dc = null!;

	public WpfUiPainter(int width, int height)
	{
		this.width = width;
		this.height = height;
		this.typeface = CreateTypeface();
		var atlas = Wpf.Frozen(BitmapSource.Create(256, 32, 96, 96, PixelFormats.Pbgra32, null, UiScenes.IconAtlas(), 256 * 4));
		for (int k = 0; k < this.icons.Length; k++)
		{
			this.icons[k] = Wpf.Frozen(new CroppedBitmap(atlas, new Int32Rect(k * 32, 0, 32, 32)));
		}

		this.frameClip = Wpf.Frozen(new RectangleGeometry(new Rect(0, 0, width, height)));
	}

	/// <summary>Gets the visual of the frame (rebuilt in place by <see cref="Paint"/>).</summary>
	public ContainerVisual Root => this.root;

	/// <summary>Rebuilds the full frame: an opaque white background (the clear), then every item.</summary>
	public void Paint(UiScene scene)
	{
		this.Begin();
		this.dc.DrawRectangle(this.Solid(0xFFFFFFFF), null, new Rect(0, 0, this.width, this.height));
		this.Paint(scene.Items, 0, scene.Items.Count);
		this.End();
	}

	/// <summary>Rebuilds the frame as the controls that intersect the dirty rectangle, clipped to it.</summary>
	public void PaintDirty(UiScene scene, (float X, float Y, float W, float H) r)
	{
		this.Begin();
		this.dc.PushClip(this.Clip(scene.Items[0], r.X, r.Y, r.W, r.H, 0, key: true));
		foreach (var e in scene.Elements)
		{
			if (e.Intersects(r.X, r.Y, r.W, r.H))
			{
				this.Paint(scene.Items, e.First, e.Count);
			}
		}

		this.dc.Pop();
		this.End();
	}

	/// <summary>Creates the typeface: BENCH_FONT_FILE when set (loaded from its folder), else the benchmark family.</summary>
	private static Typeface CreateTypeface()
	{
		FontFamily family;
		if (Environment.GetEnvironmentVariable("BENCH_FONT_FILE") is { Length: > 0 } file && File.Exists(file))
		{
			var full = Path.GetFullPath(file);
			var glyphs = new GlyphTypeface(new Uri(full));
			string name = glyphs.FamilyNames.TryGetValue(CultureInfo.GetCultureInfo("en-US"), out var n) ? n : System.Linq.Enumerable.First(glyphs.FamilyNames.Values);
			family = new FontFamily(new Uri(Path.GetDirectoryName(full) + Path.DirectorySeparatorChar), "./" + Path.GetFileName(full) + "#" + name);
		}
		else
		{
			family = new FontFamily(Inputs.FontFamily);
		}

		return new Typeface(family, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
	}

	private void Begin()
	{
		this.child = 0;
		this.drawn.Clear();
		this.dc = this.NextDrawing().RenderOpen();
	}

	private void End()
	{
		this.dc.Close();
		this.dc = null!;
		if (this.pushes.Count != 0)
		{
			throw new InvalidOperationException("Unbalanced display list.");
		}

		// Drop children of a previous structure (does not happen: a scene keeps its structure).
		while (this.root.Children.Count > this.child)
		{
			this.root.Children.RemoveAt(this.root.Children.Count - 1);
		}
	}

	/// <summary>Returns the next child as a plain drawing visual (reused from the previous frame when it is one).</summary>
	private FrameVisual NextDrawing()
	{
		var v = this.NextChild(static () => new FrameVisual(), static c => c is FrameVisual { Effect: null });
		this.drawn.Add(v);
		return v;
	}

	private T NextChild<T>(Func<T> create, Func<Visual, bool> reusable)
		where T : Visual
	{
		var children = this.root.Children;
		if (this.child < children.Count && reusable(children[this.child]))
		{
			return (T)children[this.child++];
		}

		var v = create();
		if (this.child < children.Count)
		{
			children[this.child] = v;
		}
		else
		{
			children.Add(v);
		}

		this.child++;
		return v;
	}

	private void Paint(List<UiItem> items, int first, int count)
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
					this.Fill(this.dc, it);
					break;
				case UiKind.Stroke:
				{
					var pen = this.Pen(it.C0, it.StrokeWidth, it.Dashed);
					if (it.R > 0)
					{
						this.dc.DrawRoundedRectangle(null, pen, new Rect(it.X, it.Y, it.W, it.H), it.R, it.R);
					}
					else
					{
						this.dc.DrawRectangle(null, pen, new Rect(it.X, it.Y, it.W, it.H));
					}

					break;
				}

				case UiKind.Line:
					this.dc.DrawLine(this.Pen(it.C0, it.StrokeWidth, false), new Point(it.X, it.Y), new Point(it.X + it.W, it.Y + it.H));
					break;
				case UiKind.Text:
					if (it.Text.Length > 0)
					{
						var text = new FormattedText(it.Text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, this.typeface, it.Size, this.Solid(it.C0), null, TextFormattingMode.Ideal, 1.0);
						this.dc.DrawText(text, new Point(it.X + it.Size / 6f, it.Y));
					}

					break;
				case UiKind.Icon:
					this.dc.DrawImage(this.icons[it.Icon], new Rect(it.X, it.Y, it.W, it.H));
					break;
				case UiKind.Clip:
					this.dc.PushClip(this.Clip(it, it.X, it.Y, it.W, it.H, it.R));
					this.pushes.Push(1);
					break;
				case UiKind.Transform:
					this.dc.PushTransform(this.Transform(it));
					this.pushes.Push(1);
					break;
				case UiKind.Layer:
					// The group's bounds as a clip first, so that the opacity layer is no larger than the group (Direct2D's
					// layer ContentBounds, SDM's offscreen bitmap of the group's size; a WPF element's layer is its bounds).
					this.dc.PushClip(this.Clip(it, it.X, it.Y, it.W, it.H, 0));
					this.dc.PushOpacity(it.Opacity);
					if (it.Mask)
					{
						this.dc.PushOpacityMask(this.MaskBrush(it));
						this.pushes.Push(3);
					}
					else
					{
						this.pushes.Push(2);
					}

					break;
				case UiKind.Unclip:
				case UiKind.Untransform:
				case UiKind.Unlayer:
					for (int n = this.pushes.Pop(); n > 0; n--)
					{
						this.dc.Pop();
					}

					break;
				case UiKind.Shadow:
				{
					// The panel fill that follows (same shape) is drawn under the effect, as on a WPF Border with a DropShadowEffect.
					var next = i + 1 < first + count ? items[i + 1] : null;
					bool merged = next is { Kind: UiKind.Fill, Hidden: false } && next.X == it.X && next.Y == it.Y && next.W == it.W && next.H == it.H && next.R == it.R;
					this.Shadow(it, merged ? next : null);
					if (merged)
					{
						i++;
					}

					break;
				}

				case UiKind.Backdrop:
					this.Backdrop(it);
					break;
			}
		}
	}

	private void Fill(DrawingContext c, UiItem it)
	{
		var brush = it.Brush == UiBrush.Solid ? this.Solid(it.C0) : this.Gradient(it);
		if (it.Brush == UiBrush.Radial && it.R * 2 >= it.W)
		{
			c.DrawEllipse(brush, null, new Point(it.X + it.W / 2, it.Y + it.H / 2), it.W / 2, it.H / 2);
		}
		else if (it.R > 0)
		{
			c.DrawRoundedRectangle(brush, null, new Rect(it.X, it.Y, it.W, it.H), it.R, it.R);
		}
		else
		{
			c.DrawRectangle(brush, null, new Rect(it.X, it.Y, it.W, it.H));
		}
	}

	/// <summary>Ends the current drawing visual, adds a child visual with the effect, and starts a new drawing visual.</summary>
	private void EffectChild(Action<DrawingContext> draw, Effect effect, Geometry? clip)
	{
		if (this.pushes.Count != 0)
		{
			throw new NotSupportedException("Effects are supported at the top level of the display list only.");
		}

		this.dc.Close();
		FrameVisual fx;
		if (clip == null)
		{
			fx = this.NextChild(static () => new FrameVisual(), static c => c is FrameVisual { Effect: not null });
		}
		else
		{
			var holder = this.NextChild(static () => new ContainerVisual { Children = { new FrameVisual() } }, static c => c is ContainerVisual { Clip: not null } and not DrawingVisual);
			holder.Clip = clip;
			fx = (FrameVisual)holder.Children[0];
		}

		if (!ReferenceEquals(fx.Effect, effect))
		{
			fx.Effect = effect;
		}

		using (var c = fx.RenderOpen())
		{
			draw(c);
		}

		this.dc = this.NextDrawing().RenderOpen();
	}

	private void Shadow(UiItem it, UiItem? fill)
	{
		if (!this.effects.TryGetValue(it, out var effect))
		{
			uint col = it.C0;
			double direction = Math.Atan2(-it.Dy, it.Dx) * 180 / Math.PI;
			effect = Wpf.Frozen(new DropShadowEffect
			{
				Color = Wpf.Color(col | 0xFF000000),
				Opacity = (col >> 24) / 255.0,
				BlurRadius = 3 * it.Sigma,
				ShadowDepth = Math.Sqrt(it.Dx * it.Dx + it.Dy * it.Dy),
				Direction = direction < 0 ? direction + 360 : direction,
			});
			this.effects[it] = effect;
		}

		this.EffectChild(
			c =>
			{
				if (fill != null)
				{
					this.Fill(c, fill);
				}
				else
				{
					// No panel follows: the shape itself casts the shadow (drawn in the shadow colour).
					c.DrawRoundedRectangle(this.Solid(it.C0 | 0xFF000000), null, new Rect(it.X, it.Y, it.W, it.H), it.R, it.R);
				}
			},
			effect,
			null);
	}

	private void Backdrop(UiItem it)
	{
		if (!this.effects.TryGetValue(it, out var effect))
		{
			effect = Wpf.Frozen(new BlurEffect { Radius = 3 * it.Sigma, KernelType = KernelType.Gaussian });
			this.effects[it] = effect;
		}

		// What is behind the panel: the drawing visuals painted so far, through VisualBrushes (the usual WPF acrylic
		// emulation), redrawn under the blur over the panel plus the blur margin. (Effect children before this one are not
		// included; in the Effects scene the shadowed panel does not overlap the backdrop.)
		double m = Math.Ceiling(3 * it.Sigma);
		var region = Rect.Intersect(new Rect(it.X - m, it.Y - m, it.W + 2 * m, it.H + 2 * m), new Rect(0, 0, this.width, this.height));
		var behind = this.drawn.ConvertAll(this.VisualBrush);
		var panel = this.Clip(it, it.X, it.Y, it.W, it.H, it.R, key: true);
		this.EffectChild(
			c =>
			{
				foreach (var b in behind)
				{
					c.DrawRectangle(b, null, region);
				}
			},
			effect,
			panel);
	}

	/// <summary>A VisualBrush that shows a visual at its own position (viewbox = viewport = the frame).</summary>
	private VisualBrush VisualBrush(FrameVisual v)
	{
		if (!this.visualBrushes.TryGetValue(v, out var b))
		{
			var frame = new Rect(0, 0, this.width, this.height);
			b = new VisualBrush(v)
			{
				ViewboxUnits = BrushMappingMode.Absolute,
				Viewbox = frame,
				ViewportUnits = BrushMappingMode.Absolute,
				Viewport = frame,
				Stretch = Stretch.Fill,
				TileMode = TileMode.None,
			};
			this.visualBrushes[v] = b;
		}

		return b;
	}

	private SolidColorBrush Solid(uint color)
	{
		if (!this.solids.TryGetValue(color, out var b))
		{
			b = Wpf.Frozen(new SolidColorBrush(Wpf.Color(color)));
			this.solids[color] = b;
		}

		return b;
	}

	private Pen Pen(uint color, float width, bool dashed)
	{
		if (!this.pens.TryGetValue((color, width, dashed), out var p))
		{
			p = new Pen(this.Solid(color), width);
			if (dashed)
			{
				p.DashStyle = new DashStyle(new double[] { 2, 2 }, 0);
				p.DashCap = PenLineCap.Flat;
			}

			p = Wpf.Frozen(p);
			this.pens[(color, width, dashed)] = p;
		}

		return p;
	}

	private Brush Gradient(UiItem it)
	{
		if (!this.gradients.TryGetValue(it, out var b))
		{
			var stops = new GradientStopCollection { new GradientStop(Wpf.Color(it.C0), 0), new GradientStop(Wpf.Color(it.C1), 1) };
			if (it.Brush == UiBrush.Linear)
			{
				b = new LinearGradientBrush(stops, new Point(it.X, it.Y), new Point(it.X, it.Y + it.H)) { MappingMode = BrushMappingMode.Absolute };
			}
			else
			{
				var centre = new Point(it.X + it.W / 2, it.Y + it.W / 2);
				b = new RadialGradientBrush(stops) { MappingMode = BrushMappingMode.Absolute, Center = centre, GradientOrigin = centre, RadiusX = it.W / 2, RadiusY = it.W / 2 };
			}

			b = Wpf.Frozen(b);
			this.gradients[it] = b;
		}

		return b;
	}

	/// <summary>The opacity mask of a masked layer: black, alpha 1 at the left edge to 0 at the right edge.</summary>
	private Brush MaskBrush(UiItem it)
	{
		if (!this.gradients.TryGetValue(it, out var b))
		{
			var stops = new GradientStopCollection { new GradientStop(Colors.Black, 0), new GradientStop(System.Windows.Media.Color.FromArgb(0, 0, 0, 0), 1) };
			b = Wpf.Frozen(new LinearGradientBrush(stops, new Point(it.X, it.Y), new Point(it.X + it.W, it.Y)) { MappingMode = BrushMappingMode.Absolute });
			this.gradients[it] = b;
		}

		return b;
	}

	/// <summary>
	/// Returns the clip geometry of an item (a RectangleGeometry, with radii when <paramref name="r"/> is positive),
	/// cached per item and recreated when it moves (the DataGrid rows). <paramref name="key"/> selects a second cache
	/// slot of the same item (the dirty rectangle, the backdrop's panel clip).
	/// </summary>
	private Geometry Clip(UiItem it, float x, float y, float w, float h, float r, bool key = false)
	{
		if (x == 0 && y == 0 && w == this.width && h == this.height && r <= 0)
		{
			return this.frameClip;
		}

		var slot = key ? this.Slot(it) : it;
		var k = (x, y, w, h, r);
		if (!this.clips.TryGetValue(slot, out var g) || g.Key != k)
		{
			g = (k, Wpf.Frozen(r > 0 ? new RectangleGeometry(new Rect(x, y, w, h), r, r) : new RectangleGeometry(new Rect(x, y, w, h))));
			this.clips[slot] = g;
		}

		return g.Geometry;
	}

	private readonly Dictionary<UiItem, UiItem> slots = new();

	private UiItem Slot(UiItem it)
	{
		if (!this.slots.TryGetValue(it, out var s))
		{
			s = new UiItem();
			this.slots[it] = s;
		}

		return s;
	}

	private Transform Transform(UiItem it)
	{
		var k = (it.Sx, it.Sy, it.Tx, it.Ty);
		if (!this.transforms.TryGetValue(it, out var t) || t.Key != k)
		{
			t = (k, Wpf.Frozen(new MatrixTransform(it.Sx, 0, 0, it.Sy, it.Tx, it.Ty)));
			this.transforms[it] = t;
		}

		return t.Transform;
	}
}
