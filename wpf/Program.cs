using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfNt.Platform.Diagnostics;
using WpfNt.Platform.Windowing;
using GpuAcceleration = System.Drawing.GpuAcceleration;
using GpuMode = System.Drawing.GpuMode;
using SD = System.Drawing;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace GpuWindow;

// GpuWindow <Off|Auto|Full> <width> <height> [check folder]: ms per frame of a WPF window, from the change to the presented window.
static partial class Program
{
	static string s_mode = "";
	static string? s_check;
	static int s_width, s_height;
	static Window s_wpf = null!;
	static PresentationSource s_source = null!;
	static IPlatformWindow s_window = null!;
	static Action s_renderNow = null!;
	static readonly bool Software = Environment.GetEnvironmentVariable("SOFTWARE") == "1";
	static readonly string? Only = Environment.GetEnvironmentVariable("ONLY");
	const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;

	[STAThread]
	static void Main(string[] args)
	{
		(s_mode, s_width, s_height, s_check) = (args[0], int.Parse(args[1]), int.Parse(args[2]), args.Length > 3 ? args[3] : null);
		if (Software)
			Engine.GetProperty("AllowSoftwareForTests", Any)!.SetValue(null, true);
		GpuAcceleration.Mode = Enum.Parse<GpuMode>(s_mode);
		if (s_mode != "Off")
			GpuAcceleration.WarmUp();
		s_wpf = new Window { Title = "GPU window test", Left = 40, Top = 40, Width = 600, Height = 400, WindowStartupLocation = WindowStartupLocation.Manual, Content = new Grid() };
		var started = false;
		s_wpf.ContentRendered += async (_, _) =>
		{
			if (started) return;
			started = true;
			await Task.Delay(300);
			try { await Test(); }
			catch (Exception e) { Console.WriteLine("FAILED " + e); }
			Environment.Exit(0);
		};
		new Application().Run(s_wpf);
	}

	static Type Engine => typeof(GpuAcceleration).Assembly.GetType("System.Drawing.Gpu.GpuEngine")!;

	// Draws and presents what changed, now.
	static void Frame() => s_renderNow();

	static object? Field(object? o, string name)
	{
		for (var t = o?.GetType(); t is not null; t = t.BaseType)
			if (t.GetField(name, Any | BindingFlags.DeclaredOnly) is { } f) return f.GetValue(o);
		return null;
	}

	// Backends without a frame in memory show the one of the GPU: X11 drops its own, the others say so.
	static string Where() => Field(s_window, "_onGpu") is bool on ? on ? "gpu" : "memory" : Field(s_window, "_presenter") is not null && Field(s_window, "_frame") is null ? "gpu" : "memory";

	static double s_scale = 1;

	static void Size(double width, double height)
	{
		// Of the client area, in pixels.
		var content = (FrameworkElement)s_wpf.Content;
		s_wpf.Width = s_wpf.ActualWidth - s_window.ClientSize.Width / s_scale + width / s_scale;
		s_wpf.Height = s_wpf.ActualHeight - s_window.ClientSize.Height / s_scale + height / s_scale;
	}

	static async Task Test()
	{
		s_source = PresentationSource.FromVisual(s_wpf)!;
		s_window = (IPlatformWindow)Field(s_source, "_window")!;
		s_renderNow = ((IPlatformWindowClient)s_source).RenderNow;
		s_scale = s_window.Scale;
		s_wpf.Content = new Grid();
		await Task.Delay(100);
		Size(s_width, s_height);
		await Task.Delay(400);
		Console.WriteLine($"# {s_mode} {s_window.ClientSize} scale {s_scale}; {s_window.GetType().Name}; {GpuAcceleration.Status}");

		// A window of labels that all change.
		var labels = new List<TextBlock>();
		var grid = new Grid { Background = Brushes.White };
		for (var c = 0; c < 8; c++) grid.ColumnDefinitions.Add(new());
		for (var r = 0; r < 34; r++)
		{
			grid.RowDefinitions.Add(new() { Height = new(22) });
			for (var c = 0; c < 8; c++)
			{
				var label = new TextBlock { Text = $"Row {r} col {c}", Margin = new(8, 2, 0, 0) };
				Grid.SetRow(label, r); Grid.SetColumn(label, c);
				labels.Add(label); grid.Children.Add(label);
			}
		}
		await Show(grid);
		await Run("text", () => { frame++; grid.Background = Frozen(Hsv(frame % 360, .1, 1)); });
		await Run("recolored text", () => { frame++; var brush = Frozen(Hsv(frame % 360, .8, .5)); foreach (var l in labels) l.Foreground = brush; });

		// Cards with gradients, rounded corners and shadows that move.
		var cards = new List<Border>();
		var board = new Grid { Background = new LinearGradientBrush(Color.FromRgb(24, 28, 48), Color.FromRgb(60, 30, 80), new Point(0, 0), new Point(1, 1)) };
		for (var i = 0; i < 4; i++) board.ColumnDefinitions.Add(new());
		for (var i = 0; i < 3; i++) board.RowDefinitions.Add(new());
		for (var i = 0; i < 12; i++)
		{
			var card = new Border
			{
				CornerRadius = new(14), BorderBrush = Frozen(Hsv(i * 30, .6, .9)), BorderThickness = new(1), Padding = new(12), Margin = new(12), RenderTransform = new TranslateTransform(),
				Background = i % 3 == 2 ? new RadialGradientBrush(Hsv(i * 30, .6, .6), Hsv(i * 30, .8, .3)) : new LinearGradientBrush(Hsv(i * 30, .6, .6), Hsv(i * 30, .8, .3), 90),
				Child = new TextBlock { Text = $"Sensor {i}\nAll values are fine", Foreground = Brushes.White },
			};
			Grid.SetColumn(card, i % 4); Grid.SetRow(card, i / 4);
			cards.Add(card); board.Children.Add(card);
		}
		await Show(board);
		Action move = () => { frame++; for (var i = 0; i < 12; i++) ((TranslateTransform)cards[i].RenderTransform).Y = 6 * Math.Sin(frame * 0.1 + i); };
		await Run("gradient cards", move);
		foreach (var card in cards)
			card.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 24, Direction = 300, ShadowDepth = 7, Opacity = 0.5 };
		await Run("cards with shadows", move);

		// A page that fades: a layer of the whole window.
		await Run("fading page", () => { frame++; board.Opacity = 0.5 + 0.4 * Math.Sin(frame * 0.1); });
		board.Opacity = 1;

		// An opacity mask, a blurred element and clips.
		var masked = new Border { Background = new LinearGradientBrush(Colors.Orange, Colors.Navy, 20), Margin = new(30), OpacityMask = new LinearGradientBrush(Colors.Black, Colors.Transparent, 90) };
		var blurred = new TextBlock { Text = "Blurred text", FontSize = 90, Effect = new BlurEffect { Radius = 14 }, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Foreground = Brushes.White, RenderTransform = new TranslateTransform() };
		var clipped = new Ellipse { Fill = new RadialGradientBrush(Colors.Lime, Colors.DarkGreen), Width = 260, Height = 260, Clip = new RectangleGeometry(new Rect(20, 30, 200, 190), 40, 40), RenderTransform = new RotateTransform() };
		await Show(new Grid { Background = Brushes.Black, Children = { masked, blurred, clipped } });
		await Run("mask and blur", () => { frame++; ((TranslateTransform)blurred.RenderTransform).X = 60 * Math.Sin(frame * .1); ((RotateTransform)clipped.RenderTransform).Angle = frame % 360; ((LinearGradientBrush)masked.OpacityMask).EndPoint = new(0, .6 + .3 * Math.Sin(frame * .1)); });

		// A drawing of the app itself.
		var bubbles = new Bubbles();
		await Show(bubbles);
		await Run("drawing", () => { frame++; bubbles.InvalidateVisual(); });

		// A photo that zooms.
		var photo = BitmapFrame.Create(new MemoryStream(Photo()), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
		var image = new Image { Source = photo, Stretch = Stretch.UniformToFill, RenderTransform = new ScaleTransform(), RenderTransformOrigin = new(.5, .5) };
		await Show(image);
		await Task.Delay(300);
		await Run("photo zoom", () => { frame++; var z = (ScaleTransform)image.RenderTransform; z.ScaleX = z.ScaleY = 1 + frame % 60 * 0.01; });

		// Tiled images.
		var small = new TransformedBitmap(photo, new ScaleTransform(.03, .03));
		var tiles = new ImageBrush(small) { TileMode = TileMode.FlipXY, ViewportUnits = BrushMappingMode.Absolute, Viewport = new(0, 0, 90, 60), Transform = new TranslateTransform() };
		await Show(new Border { Background = tiles });
		await Run("image tiles", () => { frame++; ((TranslateTransform)tiles.Transform).X = frame % 90; });

		// Scrolling controls.
		var stack = new StackPanel { Margin = new(12) };
		for (var i = 0; i < 200; i++)
			stack.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Margin = new(0, 4, 0, 4), Children = { new TextBlock { Text = "Label " + i, Width = 120 }, new Button { Content = "Button " + i, Width = 160 }, new TextBox { Text = "Text " + i, Width = 260, Margin = new(12, 0, 12, 0) }, new CheckBox { IsChecked = i % 2 == 0, Content = "Check" }, new Slider { Width = 200, Value = i % 10 } } });
		var scroll = new ScrollViewer { Content = stack, Background = Brushes.White };
		await Show(scroll);
		double y = 0, step = 11;
		await Run("scroll controls", () => { y += step; if (y > 4000 || y < 1) step = -step; scroll.ScrollToVerticalOffset(y); }, () => { y = 990; step = 11; });

		// A caret: a small area.
		var caret = new Border { Width = 2, Height = 18, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new(300, 300, 0, 0), Background = Brushes.Black };
		await Show(new Grid { Background = Brushes.White, Children = { new TextBlock { Text = "Text" }, caret } });
		await Run("caret", () => { frame++; caret.Background = (frame & 1) == 0 ? Brushes.Black : Brushes.White; });

		if (s_check is not null && Only is null)
		{
			await Show(board);
			for (var i = 0; i < 30; i++)
			{
				Size(s_width - 150 + i * 4, s_height - 150 + i * 3);
				move();
				await Task.Delay(10);
			}
			await Check("resized");
			Drawn().Dispose();
			((TranslateTransform)cards[0].RenderTransform).Y = 9; Frame();
			await Check("after a read");
			GpuAcceleration.Mode = GpuMode.Off; move(); Frame(); await Check("mode off");
			GpuAcceleration.Mode = Enum.Parse<GpuMode>(s_mode); move(); Frame(); move(); Frame(); await Check("mode on again");
			var tip = new System.Windows.Controls.Primitives.Popup { PlacementTarget = board, Placement = System.Windows.Controls.Primitives.PlacementMode.Center, Child = new Border { Background = Brushes.Yellow, Width = 200, Height = 80 }, IsOpen = true };
			move(); Frame(); await Task.Delay(100); tip.IsOpen = false; await Task.Delay(200);
			await Check("after a popup");
			if (s_mode != "Off")
			{
				move(); Frame();
				var engine = Engine.GetProperty("Instance", Any)!.GetValue(null)!;
				Engine.GetMethod("LoseDeviceForTests", Any)!.Invoke(engine, null);
				((TranslateTransform)cards[0].RenderTransform).Y = -5; Frame();
				await Check("driver lost");
			}
		}
		Console.WriteLine("# " + GpuAcceleration.Status);
	}

	// The step of the animations.
	static int frame;

	static Brush Frozen(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }

	static Color Hsv(double h, double s, double v)
	{
		double F(double n) { var k = (n + h / 60) % 6; return v - v * s * Math.Max(0, Math.Min(Math.Min(k, 4 - k), 1)); }
		return Color.FromRgb((byte)(255 * F(5)), (byte)(255 * F(3)), (byte)(255 * F(1)));
	}

	static async Task Show(UIElement content)
	{
		s_wpf.Content = content;
		await Task.Delay(400);
	}

	static async Task Run(string name, Action change, Action? restart = null)
	{
		if (Only is not null && !Only.Split(',').Contains(name)) return;
		for (var i = 0; i < 20; i++) { change(); Frame(); }
		await Task.Delay(50);
		List<double> times = [];
		long drawn = RenderStatistics.RenderTicks, shown = RenderStatistics.PresentTicks, frames = RenderStatistics.Frames;
		int gpu = 0;
		var cpu = Process.GetCurrentProcess().TotalProcessorTime;
		var total = Stopwatch.StartNew();
		while (total.ElapsedMilliseconds < (Software || s_check is not null ? 500 : 2500) || times.Count < 10)
		{
			change();
			var t = Stopwatch.GetTimestamp();
			Frame();
			times.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds);
			if (Where() == "gpu") gpu++;
			if (times.Count % 8 == 0) await Task.Delay(1);
		}
		var used = (Process.GetCurrentProcess().TotalProcessorTime - cpu).TotalMilliseconds / times.Count;
		var n = Math.Max(1, RenderStatistics.Frames - frames);
		double draw = 1000.0 * (RenderStatistics.RenderTicks - drawn) / Stopwatch.Frequency / n, present = 1000.0 * (RenderStatistics.PresentTicks - shown) / Stopwatch.Frequency / n;
		times.Sort();
		Console.WriteLine(FormattableString.Invariant($"{s_mode},{name},median {times[times.Count / 2]:0.00},p95 {times[times.Count * 95 / 100]:0.00},cpu {used:0.00},drawing thread {draw:0.00}+{present:0.00},frames {times.Count},shown from gpu {gpu}"));
		// The same step in every mode, to compare their pictures too.
		frame = 1000; restart?.Invoke();
		change(); Frame();
		await Check(name);
	}

	static SD.Bitmap Drawn()
	{
		var target = typeof(Visual).Assembly.GetTypes().First(t => t.Name == "WindowRenderTargetResource");
		object?[] a = [s_window.Surface, null, 0, 0];
		if (!(bool)target.GetMethod("TryCopyFrame", Any)!.Invoke(null, a)!) throw new InvalidOperationException("No frame");
		var pixels = (byte[])a[1]!;
		return New((int)a[2]!, (int)a[3]!, (p, stride) => { for (var y = 0; y < (int)a[3]!; y++) Marshal.Copy(pixels, y * (int)a[2]! * 4, p + y * stride, (int)a[2]! * 4); });
	}

	// Compares the window on the screen with what WPF NT drew.
	static async Task Check(string name)
	{
		if (s_check is null)
			return;
		await Task.Delay(250);
		var place = Where();
		using var seen = Capture();
		if (seen is null) { Console.WriteLine($"CHECK {name}: no screen image"); return; }
		using var drawn = Drawn();
		long sum = 0, bad = 0, n = 0;
		int w = Math.Min(seen.Width, drawn.Width), h = Math.Min(seen.Height, drawn.Height), top = Math.Max(0, seen.Height - drawn.Height);
		for (var y = 0; y < h; y += 3)
			for (var x = 0; x < w; x += 3)
			{
				SD.Color a = seen.GetPixel(x, y + top), b = drawn.GetPixel(x, y);
				var d = Math.Max(Math.Abs(a.R - b.R), Math.Max(Math.Abs(a.G - b.G), Math.Abs(a.B - b.B)));
				sum += d; n++; if (d > 24) bad++;
			}
		Console.WriteLine(FormattableString.Invariant($"CHECK {s_mode} {name}: shown from {place}, screen {seen.Width}x{seen.Height} drawn {drawn.Width}x{drawn.Height}, mean difference {sum / (double)n:0.00}, over 24: {100.0 * bad / n:0.00}%"));
		Directory.CreateDirectory(s_check);
		var file = System.IO.Path.Combine(s_check, $"{s_mode}-{name.Replace(' ', '-')}");
		seen.Save(file + "-window.png", SD.Imaging.ImageFormat.Png);
		drawn.Save(file + "-drawn.png", SD.Imaging.ImageFormat.Png);
	}

	sealed class Bubbles : FrameworkElement
	{
		protected override void OnRender(DrawingContext d)
		{
			d.DrawRectangle(Frozen(Color.FromRgb(8, 8, 20)), null, new(0, 0, ActualWidth, ActualHeight));
			var pen = new Pen(Frozen(Color.FromArgb(100, 255, 255, 255)), 1.5);
			for (var i = 0; i < 300; i++)
			{
				double a = i * 0.37 + frame * 0.02, x = ActualWidth * (0.5 + 0.45 * Math.Sin(a * 1.3 + i)), y = ActualHeight * (0.5 + 0.45 * Math.Cos(a + i * 2));
				var c = Hsv(i * 7 % 360, .8, 1); c.A = 90;
				var brush = Frozen(c);
				d.DrawEllipse(brush, null, new(x, y), 26, 26);
				d.DrawEllipse(brush, null, new(x, y), 12, 12);
				d.DrawLine(pen, new(x, y), new(x + 40, y + 25));
			}
		}
	}

	static byte[] Photo()
	{
		var was = GpuAcceleration.Mode; GpuAcceleration.Mode = GpuMode.Off;
		using var photo = new SD.Bitmap(3000, 2000, PixelFormat.Format24bppRgb);
		using (var g = SD.Graphics.FromImage(photo))
		{
			using var b = new SD.Drawing2D.LinearGradientBrush(new SD.Rectangle(0, 0, 3000, 2000), SD.Color.Orange, SD.Color.Navy, 30f);
			g.FillRectangle(b, 0, 0, 3000, 2000);
			var r = new Random(3);
			for (var i = 0; i < 900; i++) { using var q = new SD.SolidBrush(SD.Color.FromArgb(r.Next(256), r.Next(256), r.Next(256))); g.FillEllipse(q, r.Next(3000), r.Next(2000), r.Next(20, 120), r.Next(20, 120)); }
		}
		using var stream = new MemoryStream();
		photo.Save(stream, SD.Imaging.ImageFormat.Png);
		GpuAcceleration.Mode = was;
		return stream.ToArray();
	}

}

static unsafe partial class Program
{
	// ── The window as the screen shows it ───────────────────────────────────

	static SD.Bitmap? Capture()
	{
		var window = s_window;
		var size = window.ClientSize;
		if (OperatingSystem.IsWindows())
		{
			POINT origin = default; ClientToScreen(window.Handle, ref origin);
			nint screen = GetDC(0), memory = CreateCompatibleDC(screen), bitmap = CreateCompatibleBitmap(screen, size.Width, size.Height), old = SelectObject(memory, bitmap);
			BitBlt(memory, 0, 0, size.Width, size.Height, screen, origin.X, origin.Y, 0x00CC0020);
			SelectObject(memory, old);
			var header = stackalloc int[10] { 40, size.Width, -size.Height, 1 | 32 << 16, 0, 0, 0, 0, 0, 0 };
			var result = New(size.Width, size.Height, (p, stride) => GetDIBits(memory, bitmap, 0, (uint)size.Height, p, header, 0));
			DeleteObject(bitmap); DeleteDC(memory); ReleaseDC(0, screen);
			return result;
		}
		if (OperatingSystem.IsMacOS())
		{
			var ns = (nint)window.GetType().GetField("_window", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(window)!;
			nint image = CGWindowListCreateImage(new CGRect { X = double.PositiveInfinity, Y = double.PositiveInfinity }, 8, (uint)objc_msgSend(ns, sel_registerName("windowNumber")), 1);
			if (image == 0) return null;
			int w = (int)CGImageGetWidth(image), h = (int)CGImageGetHeight(image), from = (int)CGImageGetBytesPerRow(image);
			var p = CFDataGetBytePtr(CGDataProviderCopyData(CGImageGetDataProvider(image)));
			return New(w, h, (to, stride) => { for (var y = 0; y < h; y++) Buffer.MemoryCopy(p + y * from, (byte*)to + y * stride, stride, w * 4); });
		}
		// X11: the window. Wayland: the screen of the compositor, which runs in Xvfb.
		var wayland = window.GetType().Name == "WaylandWindow";
		nint display = XOpenDisplay(null); XSync(display, 0);
		if (wayland) size = new(1280, 900);
		nint shot = XGetImage(display, wayland ? XDefaultRootWindow(display) : window.Handle, 0, 0, (uint)size.Width, (uint)size.Height, ulong.MaxValue, 2);
		if (shot == 0) return null;
		var seen = New(size.Width, size.Height, (p, stride) => { for (var y = 0; y < size.Height; y++) for (var x = 0; x < size.Width; x++) ((uint*)((byte*)p + y * stride))[x] = (uint)XGetPixel(shot, x, y); });
		XCloseDisplay(display);
		return seen;
	}

	delegate void Fill(nint pixels, int stride);

	static SD.Bitmap New(int width, int height, Fill fill)
	{
		var bitmap = new SD.Bitmap(width, height, PixelFormat.Format32bppRgb);
		var data = bitmap.LockBits(new SD.Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
		fill(data.Scan0, data.Stride);
		bitmap.UnlockBits(data);
		return bitmap;
	}

	struct POINT { public int X, Y; }
	struct CGRect { public double X, Y, W, H; }
	const string CG = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics", CF = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
	[DllImport("user32")] static extern int ClientToScreen(nint w, ref POINT p);
	[DllImport("user32")] static extern nint GetDC(nint w);
	[DllImport("user32")] static extern int ReleaseDC(nint w, nint dc);
	[DllImport("gdi32")] static extern nint CreateCompatibleDC(nint dc);
	[DllImport("gdi32")] static extern nint CreateCompatibleBitmap(nint dc, int w, int h);
	[DllImport("gdi32")] static extern nint SelectObject(nint dc, nint o);
	[DllImport("gdi32")] static extern int BitBlt(nint dc, int x, int y, int w, int h, nint s, int sx, int sy, uint rop);
	[DllImport("gdi32")] static extern int GetDIBits(nint dc, nint b, uint start, uint lines, nint bits, int* info, uint usage);
	[DllImport("gdi32")] static extern int DeleteObject(nint o);
	[DllImport("gdi32")] static extern int DeleteDC(nint dc);
	[DllImport(CG)] static extern nint CGWindowListCreateImage(CGRect r, uint list, uint window, uint options);
	[DllImport(CG)] static extern nint CGImageGetWidth(nint i);
	[DllImport(CG)] static extern nint CGImageGetHeight(nint i);
	[DllImport(CG)] static extern nint CGImageGetBytesPerRow(nint i);
	[DllImport(CG)] static extern nint CGImageGetDataProvider(nint i);
	[DllImport(CG)] static extern nint CGDataProviderCopyData(nint i);
	[DllImport(CF)] static extern byte* CFDataGetBytePtr(nint d);
	[DllImport("/usr/lib/libobjc.A.dylib")] static extern nint sel_registerName(string n);
	[DllImport("/usr/lib/libobjc.A.dylib")] static extern nint objc_msgSend(nint o, nint s);
	[DllImport("libX11.so.6")] static extern nint XOpenDisplay(string? n);
	[DllImport("libX11.so.6")] static extern int XCloseDisplay(nint d);
	[DllImport("libX11.so.6")] static extern int XSync(nint d, int x);
	[DllImport("libX11.so.6")] static extern nint XDefaultRootWindow(nint d);
	[DllImport("libX11.so.6")] static extern nint XGetImage(nint d, nint w, int x, int y, uint cx, uint cy, ulong planes, int format);
	[DllImport("libX11.so.6")] static extern ulong XGetPixel(nint i, int x, int y);
}
