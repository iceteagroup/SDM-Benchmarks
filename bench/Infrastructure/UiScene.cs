// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DrawingBenchmarks;

/// <summary>The kinds of <see cref="UiItem"/>.</summary>
public enum UiKind
{
	/// <summary>Fill a (rounded) rectangle with <see cref="UiItem.Brush"/>.</summary>
	Fill,

	/// <summary>Stroke a (rounded) rectangle.</summary>
	Stroke,

	/// <summary>A line from (X, Y) to (X + W, Y + H).</summary>
	Line,

	/// <summary>One line of text, top-left at (X, Y), <see cref="UiItem.Size"/> px.</summary>
	Text,

	/// <summary>Icon <see cref="UiItem.Icon"/> of the 32x32 atlas, scaled into (X, Y, W, H).</summary>
	Icon,

	/// <summary>Intersect the clip with the (rounded) rectangle; popped by <see cref="Unclip"/>.</summary>
	Clip,

	/// <summary>Restore the clip.</summary>
	Unclip,

	/// <summary>Multiply the transform by scale (Sx, Sy) then translate (Tx, Ty); popped by <see cref="Untransform"/>.</summary>
	Transform,

	/// <summary>Restore the transform.</summary>
	Untransform,

	/// <summary>Start a group drawn with <see cref="UiItem.Opacity"/> (and the horizontal fade mask when <see cref="UiItem.Mask"/>), bounds (X, Y, W, H).</summary>
	Layer,

	/// <summary>Composite the group.</summary>
	Unlayer,

	/// <summary>A drop shadow of the rounded rectangle: colour C0, blur <see cref="UiItem.Sigma"/>, offset (Dx, Dy).</summary>
	Shadow,

	/// <summary>Blur what is behind the rounded rectangle (sigma <see cref="UiItem.Sigma"/>), an acrylic-like backdrop.</summary>
	Backdrop,
}

/// <summary>The paint of a fill.</summary>
public enum UiBrush
{
	/// <summary>Colour C0.</summary>
	Solid,

	/// <summary>Vertical linear gradient from C0 (top edge) to C1 (bottom edge).</summary>
	Linear,

	/// <summary>Radial gradient from C0 (centre) to C1 (radius W / 2) filling a circle (W = H, R = W / 2).</summary>
	Radial,
}

/// <summary>
/// One drawing command of a UI frame: the same display list is painted by every engine (System.Drawing, Direct2D,
/// SkiaSharp), the way a retained-mode UI (WPF, a Direct2D UI) replays its render data every frame. Coordinates are
/// pixels of the 1x frame; colours are 0xAARRGGBB.
/// </summary>
public sealed class UiItem
{
	/// <summary>Gets or sets the kind.</summary>
	public UiKind Kind { get; set; }

	/// <summary>Gets or sets the left edge.</summary>
	public float X { get; set; }

	/// <summary>Gets or sets the top edge.</summary>
	public float Y { get; set; }

	/// <summary>Gets or sets the width.</summary>
	public float W { get; set; }

	/// <summary>Gets or sets the height.</summary>
	public float H { get; set; }

	/// <summary>Gets or sets the corner radius (0: square corners).</summary>
	public float R { get; set; }

	/// <summary>Gets or sets the brush of a fill.</summary>
	public UiBrush Brush { get; set; }

	/// <summary>Gets or sets the first colour.</summary>
	public uint C0 { get; set; }

	/// <summary>Gets or sets the second colour (gradients).</summary>
	public uint C1 { get; set; }

	/// <summary>Gets or sets the stroke width.</summary>
	public float StrokeWidth { get; set; } = 1;

	/// <summary>Gets or sets a value indicating whether the stroke is dashed (2 on, 2 off, in stroke widths).</summary>
	public bool Dashed { get; set; }

	/// <summary>Gets or sets the text.</summary>
	public string Text { get; set; } = string.Empty;

	/// <summary>Gets or sets the text size in pixels.</summary>
	public float Size { get; set; }

	/// <summary>Gets or sets the icon index.</summary>
	public int Icon { get; set; }

	/// <summary>Gets or sets the horizontal scale of a transform.</summary>
	public float Sx { get; set; } = 1;

	/// <summary>Gets or sets the vertical scale of a transform.</summary>
	public float Sy { get; set; } = 1;

	/// <summary>Gets or sets the horizontal translation of a transform.</summary>
	public float Tx { get; set; }

	/// <summary>Gets or sets the vertical translation of a transform.</summary>
	public float Ty { get; set; }

	/// <summary>Gets or sets the opacity of a layer.</summary>
	public float Opacity { get; set; } = 1;

	/// <summary>Gets or sets a value indicating whether a layer is masked by a left-to-right fade (alpha 1 to 0).</summary>
	public bool Mask { get; set; }

	/// <summary>Gets or sets the blur standard deviation of a shadow or backdrop.</summary>
	public float Sigma { get; set; }

	/// <summary>Gets or sets the horizontal shadow offset.</summary>
	public float Dx { get; set; }

	/// <summary>Gets or sets the vertical shadow offset.</summary>
	public float Dy { get; set; }

	/// <summary>Gets or sets a value indicating whether the item is skipped (and, for a push, everything up to its pop).</summary>
	public bool Hidden { get; set; }

	/// <inheritdoc/>
	public override string ToString() => $"{this.Kind} {this.X},{this.Y} {this.W}x{this.H}";
}

/// <summary>A control of a frame: a balanced run of items with its bounds (for dirty-region repaints).</summary>
public readonly record struct UiElement(int First, int Count, float X, float Y, float W, float H)
{
	/// <summary>Returns whether the element intersects a rectangle.</summary>
	public bool Intersects(float x, float y, float w, float h) => this.X < x + w && x < this.X + this.W && this.Y < y + h && y < this.Y + this.H;
}

/// <summary>A frame: its size, display list and controls.</summary>
public sealed class UiScene
{
	/// <summary>Creates an empty scene.</summary>
	public UiScene(int width, int height)
	{
		this.Width = width;
		this.Height = height;
	}

	/// <summary>Gets the frame width.</summary>
	public int Width { get; }

	/// <summary>Gets the frame height.</summary>
	public int Height { get; }

	/// <summary>Gets the display list.</summary>
	public List<UiItem> Items { get; } = new();

	/// <summary>Gets the controls, in paint order.</summary>
	public List<UiElement> Elements { get; } = new();

	/// <summary>Gets or sets the item whose transform the AnimationTick case animates.</summary>
	public UiItem? Animated { get; set; }

	/// <summary>Gets or sets the DataGrid state (null for other scenes).</summary>
	public UiGrid? Grid { get; set; }
}

/// <summary>The rows and cells of the DataGrid scene, updated in place per frame.</summary>
public sealed class UiGrid
{
	/// <summary>Gets the row height.</summary>
	public const float RowHeight = 20;

	/// <summary>Gets the number of visible rows.</summary>
	public const int VisibleRows = 50;

	/// <summary>Gets the number of columns.</summary>
	public const int Columns = 10;

	/// <summary>Gets the total number of data rows.</summary>
	public const int DataRows = 2000;

	/// <summary>Returns whether a data row is selected (every 50th: one or two rows of every view).</summary>
	public static bool Selected(int dataRow) => dataRow % 50 == 20;

	/// <summary>Gets the per-row items: background, selection, cells (clip, text, unclip per column).</summary>
	public List<(UiItem Background, UiItem Selection, UiItem Focus, UiItem[] Clips, UiItem[] Texts)> Rows { get; } = new();

	/// <summary>Gets the cell texts of every data row.</summary>
	public string[][] Data { get; } = new string[DataRows][];

	/// <summary>Gets the top of the first row.</summary>
	public float Top { get; set; }

	/// <summary>Gets the left edges of the columns (Columns + 1 values).</summary>
	public float[] ColumnX { get; } = new float[Columns + 1];
}

/// <summary>
/// The UI frame scenes (README.md, "UI frame suite"), built deterministically from a fixed layout: the same display
/// list for every engine.
/// </summary>
public static class UiScenes
{
	/// <summary>The UiFrame cases.</summary>
	public static readonly string[] Cases =
	{
		"WindowFrame-1080p", "WindowFrame-4K", "WindowFrameZoom-1.25", "WindowFrameZoom-1.5", "WindowFrameZoom-2.0",
		"OpacityLayers", "Effects", "DirtyRegion", "DataGrid", "AnimationTick",
	};

	/// <summary>The window background.</summary>
	public const uint WindowBackground = 0xFFF3F3F3;

	/// <summary>The dirty region of the DirtyRegion case: 200x200 around the hovered toolbar button.</summary>
	public static readonly (float X, float Y, float W, float H) DirtyRect = (150, 0, 200, 200);

	/// <summary>The number of frames of the AnimationTick slide-in.</summary>
	public const int AnimationFrames = 60;

	private static readonly string[] Words =
	{
		"File", "Edit", "View", "Save", "Open", "Close", "Print", "Export", "Import", "Undo", "Redo", "Cut", "Copy", "Paste",
		"Find", "Replace", "Zoom", "Grid", "Layers", "Help", "Name", "Address", "City", "Country", "Phone", "Email", "Notes",
		"Status", "Owner", "Created", "Modified", "Priority", "Budget", "Region", "Account", "Invoice", "Total", "Tax",
	};

	/// <summary>
	/// Builds the scene of a case. Zoom cases are the 1080p window under a scale transform on a canvas of the scaled size.
	/// </summary>
	public static UiScene Create(string @case)
	{
		switch (@case)
		{
			case "WindowFrame-1080p":
			case "DirtyRegion":
				return Window(1920, 1080, hovered: @case == "DirtyRegion");
			case "WindowFrame-4K":
				return Window(3840, 2160);
			case "AnimationTick":
				return Window(1920, 1080, animated: true);
			case "OpacityLayers":
				return OpacityLayers();
			case "Effects":
				return Effects();
			case "DataGrid":
				return DataGrid();
			default:
				if (@case.StartsWith("WindowFrameZoom-", StringComparison.Ordinal))
				{
					float s = float.Parse(@case["WindowFrameZoom-".Length..], CultureInfo.InvariantCulture);
					return Zoomed(Window(1920, 1080), s);
				}

				throw new ArgumentException("Unknown UiFrame case " + @case);
		}
	}

	/// <summary>Gets the zoom factor of a case (1 for the others).</summary>
	public static float Zoom(string @case) =>
		@case.StartsWith("WindowFrameZoom-", StringComparison.Ordinal) ? float.Parse(@case["WindowFrameZoom-".Length..], CultureInfo.InvariantCulture) : 1;

	/// <summary>Sets the AnimationTick frame (0..59): the form panel slides in from the right, easing out.</summary>
	public static void SetAnimationFrame(UiScene scene, int frame)
	{
		float t = (frame % AnimationFrames) / (float)(AnimationFrames - 1);
		scene.Animated!.Tx = 240 * (1 - t) * (1 - t);
	}

	/// <summary>Scrolls the DataGrid to a pixel offset: rows, texts, row colours and the selection follow.</summary>
	public static void SetScroll(UiScene scene, int frame)
	{
		var g = scene.Grid!;
		// A different offset every frame (13 px per frame, wrapping), so that nothing can be cached between frames.
		int px = (frame * 13 + 7) % (int)((UiGrid.DataRows - UiGrid.VisibleRows - 2) * UiGrid.RowHeight);
		int first = px / (int)UiGrid.RowHeight;
		float shift = px % (int)UiGrid.RowHeight;
		for (int i = 0; i < g.Rows.Count; i++)
		{
			int dataRow = first + i;
			var (bg, sel, focus, clips, texts) = g.Rows[i];
			float y = g.Top + i * UiGrid.RowHeight - shift;
			bg.Y = y;
			bg.C0 = dataRow % 2 == 0 ? 0xFFFFFFFF : 0xFFF5F8FC;
			sel.Y = y;
			sel.Hidden = !UiGrid.Selected(dataRow);
			focus.Y = y + 1.5f;
			focus.Hidden = !UiGrid.Selected(dataRow);
			for (int c = 0; c < UiGrid.Columns; c++)
			{
				clips[c].Y = y;
				texts[c].Y = y + 3;
				texts[c].Text = g.Data[dataRow][c];
				texts[c].C0 = UiGrid.Selected(dataRow) ? 0xFFFFFFFF : 0xFF202020;
			}
		}
	}

	/// <summary>
	/// The 8 icons of the tree, 32x32 each side by side (256x32), premultiplied BGRA as 0xAARRGGBB words: simple
	/// shapes (disc, square, diamond, ring, ...) in eight colours with one pixel of soft edge.
	/// </summary>
	public static uint[] IconAtlas()
	{
		uint[] colors = { 0xFF1E88E5, 0xFFE53935, 0xFF43A047, 0xFFFDD835, 0xFF8E24AA, 0xFFFB8C00, 0xFF00ACC1, 0xFF6D4C41 };
		var px = new uint[256 * 32];
		for (int k = 0; k < 8; k++)
		{
			for (int y = 0; y < 32; y++)
			{
				for (int x = 0; x < 32; x++)
				{
					float cx = x + 0.5f - 16, cy = y + 0.5f - 16;
					float d = (k % 4) switch
					{
						0 => MathF.Sqrt(cx * cx + cy * cy) - 13,                                    // disc
						1 => MathF.Max(MathF.Abs(cx), MathF.Abs(cy)) - 12,                           // square
						2 => MathF.Abs(cx) + MathF.Abs(cy) - 15,                                     // diamond
						_ => MathF.Abs(MathF.Sqrt(cx * cx + cy * cy) - 10) - 4,                      // ring
					};
					if (k >= 4 && MathF.Abs(cx) < 2.5f)
					{
						d = MathF.Max(d, 1); // a slot through the second four
					}

					float a = Math.Clamp(0.5f - d, 0, 1);
					uint c = colors[k];
					uint A = (uint)MathF.Round(a * 255);
					uint R = (uint)MathF.Round(((c >> 16) & 0xFF) * a), G = (uint)MathF.Round(((c >> 8) & 0xFF) * a), B = (uint)MathF.Round((c & 0xFF) * a);
					px[y * 256 + k * 32 + x] = (A << 24) | (R << 16) | (G << 8) | B;
				}
			}
		}

		return px;
	}

	/// <summary>Returns the opacity mask of a masked layer at pixel column <paramref name="x"/> of <paramref name="width"/>.</summary>
	public static float MaskAlpha(int x, float width) => Math.Clamp(1 - (x + 0.5f) / width, 0, 1);

	private static UiScene Zoomed(UiScene inner, float s)
	{
		var scene = new UiScene((int)MathF.Round(inner.Width * s), (int)MathF.Round(inner.Height * s));
		scene.Items.Add(new UiItem { Kind = UiKind.Transform, Sx = s, Sy = s });
		scene.Items.AddRange(inner.Items);
		scene.Items.Add(new UiItem { Kind = UiKind.Untransform });
		scene.Elements.Add(new UiElement(0, scene.Items.Count, 0, 0, scene.Width, scene.Height));
		return scene;
	}

	/// <summary>
	/// The window: title bar, toolbar of 20 gradient buttons with labels, tab strip, side tree of 30 items with icons, a
	/// form panel of 20 label and text box pairs, a card with a radial badge under a rounded clip, a status bar, a 50%
	/// black modal overlay and a dialog on top. Every control is clipped to its bounds. About 300 items.
	/// </summary>
	private static UiScene Window(int w, int h, bool hovered = false, bool animated = false)
	{
		var b = new Builder(new UiScene(w, h));
		b.Begin(0, 0, w, h);
		b.Fill(0, 0, w, h, WindowBackground);
		b.End();

		// Title bar with caption buttons.
		b.Begin(0, 0, w, 32);
		b.Clip(0, 0, w, 32);
		b.Fill(0, 0, w, 32, 0xFF2B579A);
		b.Text("Benchmark Studio - Quarterly report.sdm", 12, 9, 12, 0xFFFFFFFF);
		for (int i = 0; i < 3; i++)
		{
			float x = w - 138 + i * 46;
			b.Line(x + 18, 16.5f, 10, 0, 0xFFFFFFFF, 1);
		}

		b.Unclip();
		b.End();

		// Toolbar: 20 buttons, rounded border, vertical gradient, short label.
		b.Begin(0, 32, w, 40);
		b.Fill(0, 32, w, 40, 0xFFF8F8F8);
		b.Line(0, 71.5f, w, 0, 0xFFD0D0D0, 1);
		b.End();
		for (int i = 0; i < 20; i++)
		{
			float x = 8 + i * 70, y = 37;
			bool hot = hovered && i == 3;
			b.Begin(x, y, 64, 30);
			b.Clip(x, y, 64, 30);
			b.Fill(x, y, 64, 30, hot ? 0xFFE5F1FB : 0xFFFFFFFF, hot ? 0xFFCCE4F7 : 0xFFE1E6EE, 4, UiBrush.Linear);
			b.Stroke(x + 0.5f, y + 0.5f, 63, 29, 4, hot ? 0xFF0078D7 : 0xFF8A9BB0, 1);
			b.Text(Words[3 + i], x + 8, y + 8, 11, 0xFF1F1F1F);
			b.Unclip();
			b.End();
		}

		// Tab strip.
		b.Begin(272, 76, w - 280, 28);
		b.Clip(272, 76, w - 280, 28);
		for (int i = 0; i < 6; i++)
		{
			float x = 272 + i * 124;
			b.Fill(x, 76, 120, 28, i == 0 ? 0xFFFFFFFF : 0xFFE8E8E8, 0, 4);
			b.Stroke(x + 0.5f, 76.5f, 119, 27, 4, 0xFFC8C8C8, 1);
			b.Text(Words[20 + i] + " details", x + 12, 83, 12, i == 0 ? 0xFF000000 : 0xFF505050);
		}

		b.Unclip();
		b.End();

		// Side tree: 30 items, 16 px icons scaled from the 32 px atlas, indented by level, one selected.
		float treeBottom = h - 24;
		b.Begin(0, 72, 264, treeBottom - 72);
		b.Fill(0, 72, 264, treeBottom - 72, 0xFFFAFAFA);
		b.Line(263.5f, 72, 0, treeBottom - 72, 0xFFD0D0D0, 1);
		b.End();
		for (int i = 0; i < 30; i++)
		{
			float y = 80 + i * 24, x = 8 + (i % 3) * 16;
			b.Begin(0, y, 263, 24);
			b.Clip(0, y, 263, 24);
			if (i == 4)
			{
				b.Fill(0, y, 263, 24, 0xFFCCE4F7);
			}

			b.Icon(i % 8, x, y + 4, 16);
			b.Text($"{Words[(i * 7) % Words.Length]} {i + 1:00}", x + 22, y + 5, 12, 0xFF1F1F1F);
			b.Unclip();
			b.End();
		}

		// Form panel (the AnimationTick slide-in panel): 20 label + text box pairs in two columns.
		float px = 280, py = 112, pw = Math.Min(860, w - 600), ph = 560;
		if (animated)
		{
			b.Scene.Animated = b.Transform(0, 0);
		}

		b.Begin(px, py, pw + (animated ? 240 : 0), ph);
		b.Clip(px, py, pw, ph);
		b.Fill(px, py, pw, ph, 0xFFFFFFFF, 0, 6);
		b.Stroke(px + 0.5f, py + 0.5f, pw - 1, ph - 1, 6, 0xFFD6D6D6, 1);
		b.Text("Customer", px + 16, py + 12, 14, 0xFF000000);
		b.Unclip();
		b.End();
		for (int i = 0; i < 20; i++)
		{
			float cx = px + 16 + (i / 10) * (pw / 2), cy = py + 48 + (i % 10) * 50;
			float tw = pw / 2 - 150;
			b.Begin(cx, cy, pw / 2 - 24, 30);
			b.Clip(cx, cy, pw / 2 - 24, 30);
			b.Text(Words[20 + (i % 18)] + ":", cx, cy + 7, 12, 0xFF333333);
			b.Fill(cx + 110, cy + 2, tw, 26, 0xFFFFFFFF, 0, 3);
			b.Stroke(cx + 110.5f, cy + 2.5f, tw - 1, 25, 3, i == 2 ? 0xFF0078D7 : 0xFFABADB3, 1);
			b.Clip(cx + 112, cy + 3, tw - 4, 24);
			b.Text($"{Words[(i * 5) % Words.Length]} value {1000 + i * 37}", cx + 116, cy + 8, 12, 0xFF000000);
			b.Unclip();
			b.Unclip();
			b.End();
		}

		if (animated)
		{
			b.Untransform();
		}

		// A card with a radial-gradient badge, under a rounded-rectangle clip (the badge is cut by the corner).
		float kx = w - 300, ky = 112;
		b.Begin(kx, ky, 280, 180);
		b.Clip(kx, ky, 280, 180, 12);
		b.Fill(kx, ky, 280, 180, 0xFFFFFFFF, 0xFFE3ECF7, 0, UiBrush.Linear);
		b.Fill(kx + 236, ky - 20, 64, 64, 0xFFFF7043, 0xFFB71C1C, 32, UiBrush.Radial);
		b.Text("7", kx + 255, ky + 8, 14, 0xFFFFFFFF);
		b.Text("Open tasks", kx + 16, ky + 16, 14, 0xFF000000);
		b.Text("3 due today, 4 this week", kx + 16, ky + 44, 12, 0xFF505050);
		b.Unclip();
		b.End();

		// Status bar.
		b.Begin(0, h - 24, w, 24);
		b.Clip(0, h - 24, w, 24);
		b.Fill(0, h - 24, w, 24, 0xFF007ACC);
		b.Text("Ready", 8, h - 18, 11, 0xFFFFFFFF);
		b.Text("Ln 12, Col 40", w - 300, h - 18, 11, 0xFFFFFFFF);
		b.Text("UTF-8   100%", w - 150, h - 18, 11, 0xFFFFFFFF);
		b.Unclip();
		b.End();

		// Modal overlay and dialog.
		b.Begin(0, 0, w, h);
		b.Fill(0, 0, w, h, 0x80000000);
		b.End();
		float dx = (w - 480) / 2f, dy = (h - 240) / 2f;
		b.Begin(dx, dy, 480, 240);
		b.Clip(dx, dy, 480, 240);
		b.Fill(dx, dy, 480, 240, 0xFFFFFFFF, 0, 8);
		b.Stroke(dx + 0.5f, dy + 0.5f, 479, 239, 8, 0xFF8A8A8A, 1);
		b.Text("Save changes?", dx + 24, dy + 20, 14, 0xFF000000);
		b.Text("The report has unsaved changes. Save them before closing?", dx + 24, dy + 60, 12, 0xFF333333);
		b.Text("Your changes are lost if you do not save them.", dx + 24, dy + 82, 12, 0xFF333333);
		for (int i = 0; i < 2; i++)
		{
			float bx = dx + 480 - 220 + i * 104, by = dy + 240 - 52;
			b.Fill(bx, by, 96, 32, i == 0 ? 0xFF2B88D8 : 0xFFFFFFFF, i == 0 ? 0xFF0063B1 : 0xFFE6E6E6, 4, UiBrush.Linear);
			b.Stroke(bx + 0.5f, by + 0.5f, 95, 31, 4, 0xFF5A5A5A, 1);
			b.Text(i == 0 ? "Save" : "Don't save", bx + 18, by + 9, 12, i == 0 ? 0xFFFFFFFF : 0xFF000000);
		}

		b.Unclip();
		b.End();
		return b.Scene;
	}

	/// <summary>
	/// Twelve cards of three nested semi-transparent groups (0.85, 0.75, 0.6) over a striped background; two of the
	/// inner groups use a left-to-right opacity mask instead.
	/// </summary>
	private static UiScene OpacityLayers()
	{
		var b = new Builder(new UiScene(1920, 1080));
		b.Begin(0, 0, 1920, 1080);
		b.Fill(0, 0, 1920, 1080, WindowBackground);
		for (int i = 0; i < 40; i++)
		{
			b.Fill(i * 48, 0, 24, 1080, i % 2 == 0 ? 0xFF90CAF9 : 0xFFFFCC80);
		}

		b.End();
		for (int r = 0; r < 3; r++)
		{
			for (int c = 0; c < 4; c++)
			{
				int n = r * 4 + c;
				float x = 40 + c * 470, y = 40 + r * 340, w = 430, h = 310;
				b.Begin(x, y, w, h);
				b.Layer(x, y, w, h, 0.85f);
				b.Fill(x, y, w, h, 0xFFFFFFFF, 0, 10);
				b.Text($"Card {n + 1}: {Words[n + 20]}", x + 16, y + 12, 14, 0xFF000000);
				b.Fill(x + 16, y + 40, w - 32, 8, 0xFF43A047, 0xFF1B5E20, 4, UiBrush.Linear);
				b.Layer(x + 20, y + 60, w - 40, h - 80, 0.75f, mask: n == 5 || n == 10);
				b.Fill(x + 20, y + 60, w - 40, h - 80, 0xFF1E88E5, 0xFF0D47A1, 8, UiBrush.Linear);
				b.Text("Nested group, opacity 0.75", x + 36, y + 72, 12, 0xFFFFFFFF);
				b.Layer(x + 50, y + 100, w - 100, h - 150, 0.6f);
				b.Fill(x + 50, y + 100, w - 100, h - 150, 0xFFFFF59D, 0xFFF57F17, 6, UiBrush.Linear);
				b.Fill(x + w - 130, y + 120, 60, 60, 0xFFFFFFFF, 0xFFE53935, 30, UiBrush.Radial);
				b.Text("Innermost, opacity 0.6", x + 70, y + 110, 12, 0xFF000000);
				b.Stroke(x + 50.5f, y + 100.5f, w - 101, h - 151, 6, 0xFF000000, 2);
				b.Unlayer();
				b.Unlayer();
				b.Unlayer();
				b.End();
			}
		}

		return b.Scene;
	}

	/// <summary>
	/// The 1080p window without its overlay and dialog, a panel with a drop shadow and a panel with a blurred backdrop
	/// (acrylic-like: the window behind it blurred, under a translucent white tint).
	/// </summary>
	private static UiScene Effects()
	{
		var window = Window(1920, 1080);
		var b = new Builder(new UiScene(1920, 1080));
		// The window without the overlay and the dialog (its last two controls).
		var keep = window.Elements.Take(window.Elements.Count - 2).ToList();
		foreach (var e in keep)
		{
			b.Scene.Elements.Add(e with { First = b.Scene.Items.Count });
			b.Scene.Items.AddRange(window.Items.Skip(e.First).Take(e.Count));
		}

		b.Begin(330, 300, 520, 360);
		b.Shadow(330, 300, 520, 340, 10, 0x80000000, 12, 0, 10);
		b.Fill(330, 300, 520, 340, 0xFFFFFFFF, 0, 10);
		b.Text("Drop shadow", 354, 324, 14, 0xFF000000);
		b.Text("A panel lifted off the window by a blurred shadow.", 354, 356, 12, 0xFF333333);
		b.End();

		b.Begin(1000, 80, 640, 440);
		b.Backdrop(1000, 80, 640, 440, 12, 14);
		b.Fill(1000, 80, 640, 440, 0x99FFFFFF, 0, 12);
		b.Stroke(1000.5f, 80.5f, 639, 439, 12, 0x66FFFFFF, 1);
		b.Text("Acrylic panel", 1024, 104, 14, 0xFF000000);
		b.Text("The window behind this panel is blurred and tinted.", 1024, 136, 12, 0xFF202020);
		b.End();
		return b.Scene;
	}

	/// <summary>A data grid: header, 50 visible rows of 10 cells of 12 px text, hairlines, alternating rows, a selected row with a dashed focus rectangle.</summary>
	private static UiScene DataGrid()
	{
		var scene = new UiScene(1920, 1080);
		var b = new Builder(scene);
		var g = new UiGrid { Top = 40 };
		scene.Grid = g;
		float colW = 188;
		for (int c = 0; c <= UiGrid.Columns; c++)
		{
			g.ColumnX[c] = 20 + c * colW;
		}

		var rnd = new Random(42);
		for (int r = 0; r < UiGrid.DataRows; r++)
		{
			var row = new string[UiGrid.Columns];
			row[0] = (r + 1).ToString(CultureInfo.InvariantCulture);
			for (int c = 1; c < UiGrid.Columns; c++)
			{
				row[c] = c % 3 == 0
					? (rnd.Next(100, 99999) / 100.0).ToString("N2", CultureInfo.InvariantCulture)
					: Words[rnd.Next(Words.Length)] + " " + Words[rnd.Next(Words.Length)];
			}

			g.Data[r] = row;
		}

		float right = g.ColumnX[UiGrid.Columns];
		float bodyTop = g.Top, bodyH = UiGrid.VisibleRows * UiGrid.RowHeight;
		b.Begin(0, 0, 1920, 1080);
		b.Fill(0, 0, 1920, 1080, WindowBackground);
		// Header.
		b.Fill(20, 18, right - 20, 22, 0xFFEFEFEF, 0xFFDADADA, 0, UiBrush.Linear);
		for (int c = 0; c < UiGrid.Columns; c++)
		{
			b.Text(c == 0 ? "#" : Words[20 + c], g.ColumnX[c] + 6, 22, 12, 0xFF000000);
		}

		// Body, clipped to the visible rows.
		b.Clip(20, bodyTop, right - 20, bodyH);
		for (int i = 0; i <= UiGrid.VisibleRows; i++)
		{
			var bg = b.Fill(20, 0, right - 20, UiGrid.RowHeight, 0xFFFFFFFF);
			var sel = b.Fill(20, 0, right - 20, UiGrid.RowHeight, 0xFF0078D7);
			var clips = new UiItem[UiGrid.Columns];
			var texts = new UiItem[UiGrid.Columns];
			for (int c = 0; c < UiGrid.Columns; c++)
			{
				clips[c] = b.Clip(g.ColumnX[c], 0, colW - 1, UiGrid.RowHeight);
				texts[c] = b.Text(string.Empty, g.ColumnX[c] + 6, 0, 12, 0xFF202020);
				b.Unclip();
			}

			var focus = b.Stroke(21.5f, 0, right - 23, UiGrid.RowHeight - 3, 0, 0xFFFFFFFF, 1, dashed: true);
			g.Rows.Add((bg, sel, focus, clips, texts));
		}

		// Hairlines.
		for (int c = 0; c <= UiGrid.Columns; c++)
		{
			b.Line(g.ColumnX[c] - 0.5f, bodyTop, 0, bodyH, 0xFFD8D8D8, 1);
		}

		b.Unclip();
		b.Stroke(19.5f, 17.5f, right - 19, bodyH + 23, 0, 0xFF9E9E9E, 1);
		b.End();
		SetScroll(scene, 0);
		return scene;
	}

	/// <summary>Builds display lists.</summary>
	private sealed class Builder
	{
		private int first;
		private (float X, float Y, float W, float H) bounds;

		public Builder(UiScene scene) => this.Scene = scene;

		public UiScene Scene { get; }

		public void Begin(float x, float y, float w, float h)
		{
			this.first = this.Scene.Items.Count;
			this.bounds = (x, y, w, h);
		}

		public void End() => this.Scene.Elements.Add(new UiElement(this.first, this.Scene.Items.Count - this.first, this.bounds.X, this.bounds.Y, this.bounds.W, this.bounds.H));

		public UiItem Fill(float x, float y, float w, float h, uint color) => this.Add(new UiItem { Kind = UiKind.Fill, X = x, Y = y, W = w, H = h, C0 = color });

		public UiItem Fill(float x, float y, float w, float h, uint c0, uint c1, float r, UiBrush brush = UiBrush.Solid) =>
			this.Add(new UiItem { Kind = UiKind.Fill, X = x, Y = y, W = w, H = h, C0 = c0, C1 = c1, R = r, Brush = brush });

		public UiItem Stroke(float x, float y, float w, float h, float r, uint color, float width, bool dashed = false) =>
			this.Add(new UiItem { Kind = UiKind.Stroke, X = x, Y = y, W = w, H = h, R = r, C0 = color, StrokeWidth = width, Dashed = dashed });

		public UiItem Line(float x, float y, float w, float h, uint color, float width) =>
			this.Add(new UiItem { Kind = UiKind.Line, X = x, Y = y, W = w, H = h, C0 = color, StrokeWidth = width });

		public UiItem Text(string text, float x, float y, float size, uint color) =>
			this.Add(new UiItem { Kind = UiKind.Text, Text = text, X = x, Y = y, Size = size, C0 = color });

		public UiItem Icon(int icon, float x, float y, float size) =>
			this.Add(new UiItem { Kind = UiKind.Icon, Icon = icon, X = x, Y = y, W = size, H = size });

		public UiItem Clip(float x, float y, float w, float h, float r = 0) =>
			this.Add(new UiItem { Kind = UiKind.Clip, X = x, Y = y, W = w, H = h, R = r });

		public UiItem Unclip() => this.Add(new UiItem { Kind = UiKind.Unclip });

		public UiItem Transform(float tx, float ty) => this.Add(new UiItem { Kind = UiKind.Transform, Tx = tx, Ty = ty });

		public UiItem Untransform() => this.Add(new UiItem { Kind = UiKind.Untransform });

		public UiItem Layer(float x, float y, float w, float h, float opacity, bool mask = false) =>
			this.Add(new UiItem { Kind = UiKind.Layer, X = x, Y = y, W = w, H = h, Opacity = opacity, Mask = mask });

		public UiItem Unlayer() => this.Add(new UiItem { Kind = UiKind.Unlayer });

		public UiItem Shadow(float x, float y, float w, float h, float r, uint color, float sigma, float dx, float dy) =>
			this.Add(new UiItem { Kind = UiKind.Shadow, X = x, Y = y, W = w, H = h, R = r, C0 = color, Sigma = sigma, Dx = dx, Dy = dy });

		public UiItem Backdrop(float x, float y, float w, float h, float r, float sigma) =>
			this.Add(new UiItem { Kind = UiKind.Backdrop, X = x, Y = y, W = w, H = h, R = r, Sigma = sigma });

		private UiItem Add(UiItem item)
		{
			this.Scene.Items.Add(item);
			return item;
		}
	}
}

/// <summary>
/// A managed Gaussian blur approximation (three box blurs per axis, Kovesi's box sizes) on premultiplied BGRA pixels:
/// what a System.Drawing application has to do itself, as System.Drawing has no blur API. Edges are clamped.
/// </summary>
public static class BoxBlur
{
	/// <summary>Blurs <paramref name="px"/> (width x height, <paramref name="stride"/> bytes per row) in place.</summary>
	public static void Gaussian(Span<byte> px, int width, int height, int stride, float sigma)
	{
		int[] boxes = Boxes(sigma);
		byte[] tmp = System.Buffers.ArrayPool<byte>.Shared.Rent(Math.Max(width, height) * 4);
		try
		{
			foreach (int r in boxes)
			{
				for (int y = 0; y < height; y++)
				{
					Pass(px.Slice(y * stride), width, 4, r, tmp);
				}

				for (int x = 0; x < width; x++)
				{
					Pass(px.Slice(x * 4), height, stride, r, tmp);
				}
			}
		}
		finally
		{
			System.Buffers.ArrayPool<byte>.Shared.Return(tmp);
		}
	}

	private static int[] Boxes(float sigma)
	{
		const int N = 3;
		double wIdeal = Math.Sqrt(12 * sigma * sigma / N + 1);
		int wl = (int)Math.Floor(wIdeal);
		if (wl % 2 == 0)
		{
			wl--;
		}

		int wu = wl + 2;
		double mIdeal = (12 * sigma * sigma - N * wl * wl - 4 * N * wl - 3 * N) / (-4.0 * wl - 4);
		int m = (int)Math.Round(mIdeal);
		return Enumerable.Range(0, N).Select(i => ((i < m ? wl : wu) - 1) / 2).ToArray();
	}

	/// <summary>One box pass of radius r along a line of n pixels, <paramref name="step"/> bytes apart.</summary>
	private static void Pass(Span<byte> line, int n, int step, int r, byte[] tmp)
	{
		for (int i = 0; i < n; i++)
		{
			int o = i * step;
			tmp[i * 4] = line[o];
			tmp[i * 4 + 1] = line[o + 1];
			tmp[i * 4 + 2] = line[o + 2];
			tmp[i * 4 + 3] = line[o + 3];
		}

		int win = 2 * r + 1;
		for (int ch = 0; ch < 4; ch++)
		{
			int sum = 0;
			for (int k = -r; k <= r; k++)
			{
				sum += tmp[Math.Clamp(k, 0, n - 1) * 4 + ch];
			}

			for (int i = 0; i < n; i++)
			{
				line[i * step + ch] = (byte)((sum + win / 2) / win);
				sum += tmp[Math.Min(i + r + 1, n - 1) * 4 + ch] - tmp[Math.Max(i - r, 0) * 4 + ch];
			}
		}
	}
}

/// <summary>
/// Per-frame times of the AnimationTick case, to report the worst frame next to the mean (BenchmarkDotNet only gives
/// the mean of whole iterations).
/// </summary>
public static class FrameStats
{
	private static readonly ConcurrentDictionary<string, List<double>> Frames = new();

	/// <summary>Records one frame time (milliseconds) of an implementation.</summary>
	public static void Record(string impl, double ms) => Frames.GetOrAdd(impl, _ => new List<double>()).Add(ms);

	/// <summary>
	/// Adds "mean frame / worst frame" to the AnimationTick rows: over the second half of the recorded frames (the
	/// measured iterations and the end of the warm-up; the first half holds the pilot and JIT warm-up).
	/// </summary>
	public static void Annotate(List<ResultRow> rows)
	{
		foreach (var r in rows.Where(r => r.Suite == "UiFrame" && r.Case == "Case=Effects"))
		{
			string how = r.Impl.StartsWith("Direct2D", StringComparison.Ordinal)
				? "different implementations: Direct2D built-in Shadow and GaussianBlur effects"
				: r.Impl.StartsWith("WPF", StringComparison.Ordinal)
				? "different implementations: WPF DropShadowEffect and BlurEffect (pixel shaders, run by the software renderer in a RenderTargetBitmap), the backdrop redrawn through VisualBrushes under the blur"
				: r.Impl.StartsWith("Impeller", StringComparison.Ordinal)
				? "different implementations: Impeller blur mask filter on the offset shape (drop shadow) and SaveLayer backdrop blur filter"
				: r.Impl.StartsWith("SkiaSharp", StringComparison.Ordinal)
					? "different implementations: Skia drop-shadow image filter and backdrop blur (SaveLayer backdrop)"
					: r.Impl.StartsWith("GDI", StringComparison.Ordinal) || r.Impl.StartsWith("ProGPU", StringComparison.Ordinal)
					? "different implementations: the System.Drawing API has no blur, so a managed 3-pass box blur on LockBits pixels"
					: "different implementations: SDM's ImageEffects (DropShadow, GaussianBlur) where the SDM build has them, else the managed 3-pass box blur on LockBits pixels";
			r.Note = r.Note == null ? how : r.Note + "; " + how;
		}

		foreach (var r in rows.Where(r => r.Suite == "UiFrame" && r.Case == "Case=AnimationTick"))
		{
			// System.Drawing rows carry the run label as Impl; the other methods are named after the implementation.
			if ((!Frames.TryGetValue(r.Impl.Replace(' ', '_'), out var list) && !Frames.TryGetValue("SystemDrawing", out list)) || list.Count < 4)
			{
				continue;
			}

			var tail = list.Skip(list.Count / 2).ToList();
			tail.Sort();
			double p99 = tail[(int)Math.Min(tail.Count - 1, Math.Ceiling(tail.Count * 0.99) - 1)];
			string note = string.Create(CultureInfo.InvariantCulture, $"worst frame {tail[^1]:0.00} ms, p99 {p99:0.00} ms, over {tail.Count} frames");
			r.Note = r.Note == null ? note : r.Note + "; " + note;
		}
	}
}
