using System.Diagnostics;

using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using MauiNt;
using MauiNt.Platform.Windowing;
using Microsoft.Maui.Controls.Shapes;
using GpuAcceleration = System.Drawing.GpuAcceleration;
using GpuMode = System.Drawing.GpuMode;
using SD = System.Drawing;

namespace GpuWindow;

// MauiNt.Tests <Off|Auto|Full> <width> <height> [check folder]: ms per frame of a MAUI window, from the change to the presented window.
static partial class Program
{
	static string s_mode = "", s_name = "";
	static string? s_check;
	static int s_width, s_height;
	static Window s_window = null!;
	static NtWindowHost s_host = null!;
	static readonly bool Software = Environment.GetEnvironmentVariable("SOFTWARE") == "1";

	[STAThread]
	static void Main(string[] args)
	{
		(s_mode, s_width, s_height, s_check) = (args[0], int.Parse(args[1]), int.Parse(args[2]), args.Length > 3 ? args[3] : null);
		if (Software)
			Engine.GetProperty("AllowSoftwareForTests", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static)!.SetValue(null, true);
		GpuAcceleration.Mode = Enum.Parse<GpuMode>(s_mode);
		if (s_mode != "Off")
			GpuAcceleration.WarmUp();
		MauiNtHost.Run(() => MauiApp.CreateBuilder().UseMauiApp<App>().Build(), []);
	}

	static Type Engine => typeof(GpuAcceleration).Assembly.GetType("System.Drawing.Gpu.GpuEngine")!;

	sealed class App : Application
	{
		protected override Window CreateWindow(IActivationState? state)
		{
			s_window = new Window(new ContentPage()) { Title = "GPU window test", X = 40, Y = 40, Width = 600, Height = 400 };
			Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(500), async () =>
			{
				try { await Test(); }
				catch (Exception e) { Console.WriteLine("FAILED " + e); }
				Environment.Exit(0);
			});
			return s_window;
		}
	}

	static ContentPage Page => (ContentPage)s_window.Page!;

	// Draws and presents what changed, now.
	static void Frame() => ((IPlatformWindowClient)s_host).RenderNow();

	static readonly FieldInfo OnGpu = typeof(NtWindowHost).GetField("_onGpu", BindingFlags.NonPublic | BindingFlags.Instance)!;

	static string Where() => OnGpu is null ? "?" : (bool)OnGpu.GetValue(s_host)! ? "gpu" : "memory";

	static async Task Test()
	{
		s_host = (NtWindowHost)((IWindow)s_window).Handler!.GetType().GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).Select(p => Try(p, ((IWindow)s_window).Handler!)).OfType<NtWindowHost>().FirstOrDefault()! ?? Host();
		var scale = s_host.Scale;
		s_window.Width = s_width / scale;
		s_window.Height = s_height / scale;
		await Task.Delay(400);
		Console.WriteLine($"# {s_mode} {s_host.PlatformWindow.ClientSize} scale {scale}; {s_host.PlatformWindow.GetType().Name}; {GpuAcceleration.Status}");

		// A window of labels that all change.
		var labels = new List<Label>();
		var grid = new Grid { Padding = 8, BackgroundColor = Colors.White };
		for (var c = 0; c < 8; c++)
			grid.ColumnDefinitions.Add(new(GridLength.Star));
		for (var r = 0; r < 34; r++)
		{
			grid.RowDefinitions.Add(new(22));
			for (var c = 0; c < 8; c++)
			{
				var label = new Label { Text = $"Row {r} col {c}", TextColor = Colors.Black, HeightRequest = 22, WidthRequest = 110 };
				labels.Add(label);
				grid.Add(label, c, r);
			}
		}
		await Show(grid);
		await Run("text", () => { frame++; var color = Color.FromHsv(frame % 360, 80, 50); foreach (var l in labels) l.TextColor = color; });

		// Cards with gradients, rounded corners and shadows that move.
		var cards = new List<Border>();
		var board = new Grid { Padding = 16, RowSpacing = 16, ColumnSpacing = 16, Background = new LinearGradientBrush([new(Color.FromRgb(24, 28, 48), 0), new(Color.FromRgb(60, 30, 80), 1)], new(0, 0), new(1, 1)) };
		for (var i = 0; i < 4; i++)
			board.ColumnDefinitions.Add(new(GridLength.Star));
		for (var i = 0; i < 3; i++)
			board.RowDefinitions.Add(new(GridLength.Star));
		for (var i = 0; i < 12; i++)
		{
			var card = new Border
			{
				StrokeShape = new RoundRectangle { CornerRadius = 14 }, Stroke = Color.FromHsv(i * 30, 60, 90), StrokeThickness = 1, Padding = 12,
				Background = new LinearGradientBrush([new(Color.FromHsv(i * 30, 60, 60), 0), new(Color.FromHsv(i * 30, 80, 30), 1)], new(0, 0), new(0, 1)),
				Content = new Label { Text = $"Sensor {i}\nAll values are fine", TextColor = Colors.White },
			};
			cards.Add(card);
			board.Add(card, i % 4, i / 4);
		}
		await Show(board);
		Action move = () => { frame++; for (var i = 0; i < 12; i++) cards[i].TranslationY = 6 * Math.Sin(frame * 0.1 + i); };
		await Run("gradient cards", move);
		foreach (var card in cards)
			card.Shadow = new Shadow { Brush = Brush.Black, Radius = 12, Offset = new(3, 6), Opacity = 0.5f };
		await Run("cards with shadows", move);

		// A page that fades: a layer of the whole window.
		await Run("fading page", () => { frame++; board.Opacity = 0.5 + 0.4 * Math.Sin(frame * 0.1); });
		board.Opacity = 1;

		// A drawing of the app itself.
		var drawing = new Bubbles();
		var view = new GraphicsView { Drawable = drawing, BackgroundColor = Color.FromRgb(8, 8, 20) };
		await Show(view);
		await Run("drawing", () => { drawing.Frame++; view.Invalidate(); });

		// A photo that zooms.
		var image = new Image { Source = ImageSource.FromStream(() => new MemoryStream(Photo())), Aspect = Aspect.AspectFill };
		await Show(image);
		await Task.Delay(1200);
		await Run("photo zoom", () => { frame++; image.Scale = 1 + frame % 60 * 0.01; });

		// Scrolling controls.
		var stack = new VerticalStackLayout { Padding = 12, Spacing = 8, BackgroundColor = Colors.White };
		for (var i = 0; i < 200; i++)
			stack.Add(new HorizontalStackLayout { Spacing = 16, Children = { new Label { Text = "Label " + i, WidthRequest = 120, TextColor = Colors.Black }, new Button { Text = "Button " + i, WidthRequest = 160 }, new Entry { Text = "Text " + i, WidthRequest = 260 }, new Microsoft.Maui.Controls.Switch { IsToggled = i % 2 == 0 }, new Slider { WidthRequest = 200, Value = i % 10 * 0.1 } } });
		var scroll = new ScrollView { Content = stack };
		await Show(scroll);
		double y = 0, step = 11;
		await Run("scroll controls", () => { y += step; if (y > 6000 || y < 1) step = -step; _ = scroll.ScrollToAsync(0, y, false); });

		// A caret: a small area.
		var caret = new BoxView { WidthRequest = 2, HeightRequest = 18, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Start, Margin = new(300, 300), Color = Colors.Black };
		await Show(new Grid { BackgroundColor = Colors.White, Children = { new Label { Text = "Text" }, caret } });
		await Run("caret", () => { frame++; caret.Color = (frame & 1) == 0 ? Colors.Black : Colors.White; });

		if (s_check is not null)
		{
			await Show(board);
			for (var i = 0; i < 30; i++)
			{
				s_window.Width = s_width / scale - 150 + i * 4;
				s_window.Height = s_height / scale - 150 + i * 3;
				move();
				await Task.Delay(10);
			}
			await Check("resized");
			using (var copy = (SD.Bitmap)s_host.LastFrame!.Clone()) { }
			cards[0].TranslationY = 9; Frame();
			await Check("after a read");
			GpuAcceleration.Mode = GpuMode.Off; move(); Frame(); await Check("mode off");
			GpuAcceleration.Mode = Enum.Parse<GpuMode>(s_mode); move(); Frame(); move(); Frame(); await Check("mode on again");
			if (s_mode != "Off")
			{
				move(); Frame();
				var engine = Engine.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
				Engine.GetMethod("LoseDeviceForTests", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.Invoke(engine, null);
				cards[0].TranslationY = -5; Frame();
				await Check("driver lost");
			}
		}
		Console.WriteLine("# " + GpuAcceleration.Status);
	}

	static object? Try(PropertyInfo p, object o) { try { return p.GetIndexParameters().Length == 0 ? p.GetValue(o) : null; } catch { return null; } }

	static NtWindowHost Host()
	{
		var type = typeof(NtWindowHost).Assembly.GetType("MauiNt.NtMauiApplication")!;
		for (var t = type; t is not null; t = t.BaseType)
			foreach (var p in t.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
				if (Try(p, null!) is NtMauiApplication app)
					return app.WindowHosts[0];
		throw new InvalidOperationException("No window host");
	}

	// The step of the animations.
	static int frame;

	static async Task Show(View content)
	{
		Page.Content = content;
		await Task.Delay(400);
	}

	static async Task Run(string name, Action change)
	{
		s_name = name;
		for (var i = 0; i < 20; i++) { change(); Frame(); }
		await Task.Delay(50);
		List<double> times = [], drawing = [];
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
		times.Sort();
		Console.WriteLine(FormattableString.Invariant($"{s_mode},{name},median {times[times.Count / 2]:0.00},p95 {times[times.Count * 95 / 100]:0.00},cpu {used:0.00},frames {times.Count},shown from gpu {gpu}"));
		// The same step in every mode, to compare their pictures too.
		frame = 1000;
		change();
		Frame();
		await Check(name);
	}

	// Compares the window on the screen with what MAUI-NT drew.
	static async Task Check(string name)
	{
		if (s_check is null)
			return;
		await Task.Delay(250);
		var place = Where();
		using var seen = Capture();
		if (seen is null) { Console.WriteLine($"CHECK {name}: no screen image"); return; }
		using var drawn = (SD.Bitmap)s_host.LastFrame!.Clone();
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

	sealed class Bubbles : IDrawable
	{
		public int Frame;
		public void Draw(ICanvas canvas, RectF s)
		{
			for (var i = 0; i < 300; i++)
			{
				float a = i * 0.37f + Frame * 0.02f, x = s.Width * (0.5f + 0.45f * MathF.Sin(a * 1.3f + i)), y = s.Height * (0.5f + 0.45f * MathF.Cos(a + i * 2));
				canvas.FillColor = Color.FromHsv(i * 7 % 360, 80, 100).WithAlpha(0.35f);
				canvas.FillCircle(x, y, 26);
				canvas.FillCircle(x, y, 12);
				canvas.StrokeColor = Colors.White.WithAlpha(0.4f);
				canvas.StrokeSize = 1.5f;
				canvas.DrawLine(x, y, x + 40, y + 25);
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
		var window = s_host.PlatformWindow;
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
