// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace DrawingBenchmarks;

/// <summary>
/// The wpf-window command (bench/README.md, "WPF"): frame times of a real, on-screen WPF window, where WPF renders
/// through milcore on Direct3D 9 (hardware) or with its software rasterizer, and the same loop for SDM presenting its
/// bitmap through a WriteableBitmap. BenchmarkDotNet cannot measure this: on screen WPF rasterizes on its own render
/// thread, paced by the display (vsync).
/// <para>
/// Every mode runs in its own child process (the process render mode is process-wide): <c>hardware</c> (WPF's default:
/// Direct3D 9 when RenderCapability.Tier is 2), <c>software</c> (RenderOptions.ProcessRenderMode = SoftwareOnly) and
/// <c>sdm</c> (SDM draws the frame into a System.Drawing Bitmap; LockBits and WriteableBitmap.WritePixels copy it into
/// a WriteableBitmap that a DrawingVisual shows 1:1; WPF presents it with its default, hardware, composition: how
/// WPF-NT on SDM would present). Per case, a borderless window at (0, 0) of the frame size (1920x1080 device pixels,
/// or as much as the screen allows: recorded) hosts the frame's visual; CompositionTarget.Rendering drives it, and
/// every frame rebuilds the content (WPF: the DrawingVisuals of the display list, as OnRender does; DataGrid scrolls and
/// AnimationTick advances).
/// </para>
/// <para>
/// Measured per frame, after the warm-up frames: the frame interval (RenderingEventArgs.RenderingTime deltas: the
/// presented frame rate, capped by the refresh rate under vsync), the build time (the Stopwatch around the content
/// rebuild in the Rendering handler: WPF's DrawingContext replay, or SDM's drawing plus the WritePixels copy), and
/// build + submit (from the start of the handler until a Dispatcher operation queued at Loaded priority runs, i.e.
/// after WPF's render pass on the UI thread has walked the visual tree and committed the changes to the render thread).
/// WPF's render thread (rasterization on the GPU or in software, Present) is not observable without ETW, so it is not
/// measured; it shows only in the frame interval when it cannot keep up with the refresh rate.
/// </para>
/// </summary>
public static class WpfWindow
{
	private static readonly string[] DefaultCases = { "WindowFrame-1080p", "DataGrid", "AnimationTick", "OpacityLayers", "Effects" };

	/// <summary>Runs the command: the parent (all modes, one child each, then the report) or one mode (--mode).</summary>
	public static int Run(IReadOnlyDictionary<string, string> opts)
	{
		var cases = (opts.GetValueOrDefault("cases") ?? string.Join(",", DefaultCases)).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		int frames = int.Parse(opts.GetValueOrDefault("frames") ?? "300", CultureInfo.InvariantCulture);
		int warmup = int.Parse(opts.GetValueOrDefault("warmup") ?? "60", CultureInfo.InvariantCulture);
		string? capture = opts.GetValueOrDefault("capture");
		if (opts.GetValueOrDefault("mode") is { } mode)
		{
			return Child(mode, cases, frames, warmup, capture, opts.GetValueOrDefault("json") ?? throw new ArgumentException("--json is required with --mode"));
		}

		string outDir = Path.GetFullPath(opts.GetValueOrDefault("out") ?? "out");
		Directory.CreateDirectory(outDir);
		var modes = (opts.GetValueOrDefault("modes") ?? "hardware,software,sdm").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var env = Desktop.Check();
		foreach (string w in env.Warnings)
		{
			Console.WriteLine("WARNING: " + w);
		}

		if (env.Fatal != null)
		{
			Console.WriteLine("ERROR: " + env.Fatal);
			File.WriteAllText(Path.Combine(outDir, "wpf-window.md"), "## On-screen frames (wpf-window)\n\nNot measured: " + env.Fatal + "\n");
			return 1;
		}

		var results = new List<WindowResult>();
		int failures = 0;
		foreach (string m in modes)
		{
			string json = Path.Combine(outDir, $"wpf-window-{m}.json");
			File.Delete(json);
			var psi = new ProcessStartInfo(System.Environment.ProcessPath!) { UseShellExecute = false };
			if (Path.GetFileNameWithoutExtension(System.Environment.ProcessPath!).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
			{
				psi.ArgumentList.Add(typeof(WpfWindow).Assembly.Location);
			}

			foreach (string a in new[] { "wpf-window", "--mode", m, "--cases", string.Join(",", cases), "--frames", frames.ToString(CultureInfo.InvariantCulture), "--warmup", warmup.ToString(CultureInfo.InvariantCulture), "--json", json })
			{
				psi.ArgumentList.Add(a);
			}

			if (capture != null)
			{
				psi.ArgumentList.Add("--capture");
				psi.ArgumentList.Add(Path.GetFullPath(capture));
			}

			Console.WriteLine($"wpf-window: {m}");
			using var p = Process.Start(psi)!;
			p.WaitForExit();
			if (p.ExitCode != 0)
			{
				failures++;
				Console.WriteLine($"  {m} exited with {p.ExitCode}");
			}

			if (File.Exists(json))
			{
				results.AddRange(JsonSerializer.Deserialize<List<WindowResult>>(File.ReadAllText(json)) ?? new List<WindowResult>());
			}
		}

		string md = Markdown(results, env, frames, warmup);
		File.WriteAllText(Path.Combine(outDir, "wpf-window.md"), md);
		Console.WriteLine(md);
		Console.WriteLine($"Wrote {Path.Combine(outDir, "wpf-window.md")}");
		return failures == 0 && results.Count > 0 ? 0 : 1;
	}

	/// <summary>One mode: every case in its own window, results to a JSON file.</summary>
	private static int Child(string mode, string[] cases, int frames, int warmup, string? capture, string json)
	{
		if (mode is not ("hardware" or "software" or "sdm"))
		{
			throw new ArgumentException($"--mode must be hardware, software or sdm (got '{mode}').");
		}

		if (mode == "software")
		{
			RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
		}

		var results = new List<WindowResult>();
		var dispatcher = Dispatcher.CurrentDispatcher;
		int failures = 0;
		dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => Next(0)));
		Dispatcher.Run();

		void Next(int index)
		{
			if (index >= cases.Length)
			{
				dispatcher.BeginInvokeShutdown(DispatcherPriority.Background);
				return;
			}

			try
			{
				var session = new WindowSession(mode, cases[index], frames, warmup, capture);
				session.Start(result =>
				{
					results.Add(result);
					Console.WriteLine($"  {result.Engine} / {result.Case}: {result.Fps:0.0} fps, build {result.BuildMean:0.00} ms, build + submit {result.SubmitMean:0.00} ms{(result.Note.Length > 0 ? " (" + result.Note + ")" : string.Empty)}");
					if (result.Frames == 0)
					{
						failures++;
					}

					dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => Next(index + 1)));
				});
			}
			catch (Exception e)
			{
				failures++;
				Console.WriteLine($"FAIL {mode} / {cases[index]}: {e}");
				results.Add(new WindowResult { Engine = EngineName(mode), Mode = mode, Case = cases[index], Note = "failed: " + e.GetType().Name + ": " + e.Message });
				dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => Next(index + 1)));
			}
		}

		File.WriteAllText(json, JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
		return failures == 0 ? 0 : 1;
	}

	internal static string EngineName(string mode) => mode switch
	{
		"hardware" => "WPF hardware (on-screen)",
		"software" => "WPF software (on-screen)",
		_ => "SDM -> WriteableBitmap (on-screen)",
	};

	private static string Markdown(List<WindowResult> results, Desktop.Info env, int frames, int warmup)
	{
		var ci = CultureInfo.InvariantCulture;
		var sb = new StringBuilder();
		sb.AppendLine("## On-screen frames (wpf-window)").AppendLine();
		sb.AppendLine($"A real WPF window per case, {warmup} warm-up frames then {frames} measured frames, driven by CompositionTarget.Rendering; every frame rebuilds the content. " +
			"**fps** and **frame interval** are RenderingEventArgs.RenderingTime deltas: what reached the screen, capped by the refresh rate (vsync). " +
			"**Build** is the content rebuild in the Rendering handler (WPF: the DrawingContext replay of the display list; SDM: drawing the frame into its Bitmap plus the WritePixels copy into the WriteableBitmap). " +
			"**Build + submit** adds WPF's render pass on the UI thread (visual tree walk and commit to the render thread), until a Loaded-priority Dispatcher operation runs: the comparable CPU cost per frame. " +
			"WPF's render thread (rasterization on Direct3D 9 or in software, Present) is not included; it shows only in the frame interval when it cannot keep up with the refresh rate. " +
			"SDM presents through WPF's default (hardware) composition, as WPF-NT on SDM would; its rasterization is all in Build.").AppendLine();
		sb.AppendLine("```");
		sb.AppendLine($"session:  {env.Session}");
		sb.AppendLine($"display:  {env.Display}");
		foreach (var g in results.GroupBy(r => r.Mode))
		{
			var r0 = g.First();
			sb.AppendLine($"{g.Key,-9} {r0.Renderer}");
		}

		foreach (string w in env.Warnings)
		{
			sb.AppendLine("warning:  " + w);
		}

		sb.AppendLine("```").AppendLine();
		sb.AppendLine("| Engine | Case | Window (px) | fps | Frame interval mean / p99 / worst (ms) | Build mean / p99 / worst (ms) | Build + submit mean / p99 / worst (ms) | Note |");
		sb.AppendLine("|---|---|---|---:|---:|---:|---:|---|");
		string T(double a, double b, double c) => string.Create(ci, $"{a:0.00} / {b:0.00} / {c:0.00}");
		foreach (var r in results.OrderBy(r => Array.IndexOf(DefaultCases, r.Case) is int i && i >= 0 ? i : 100).ThenBy(r => r.Case, StringComparer.Ordinal).ThenBy(r => r.Mode switch { "hardware" => 0, "software" => 1, _ => 2 }))
		{
			if (r.Frames == 0)
			{
				sb.AppendLine($"| {r.Engine} | {r.Case} | | failed | | | | {r.Note.Replace("|", "\\|", StringComparison.Ordinal)} |");
				continue;
			}

			sb.AppendLine(string.Create(ci, $"| {r.Engine} | {r.Case} | {r.WindowWidth}x{r.WindowHeight} | {r.Fps:0.0} | {T(r.IntervalMean, r.IntervalP99, r.IntervalWorst)} | {T(r.BuildMean, r.BuildP99, r.BuildWorst)} | {T(r.SubmitMean, r.SubmitP99, r.SubmitWorst)} | {r.Note.Replace("|", "\\|", StringComparison.Ordinal)} |"));
		}

		return sb.ToString();
	}

	/// <summary>The interactive-session checks: a service session cannot show a window; RDP has no GPU path.</summary>
	internal static class Desktop
	{
		private const int SmRemoteSession = 0x1000;

		public static Info Check()
		{
			var warnings = new List<string>();
			string? fatal = null;
			int session = Process.GetCurrentProcess().SessionId;
			bool remote = GetSystemMetrics(SmRemoteSession) != 0;
			if (session == 0)
			{
				fatal = "running in session 0 (a service): there is no interactive desktop to show a window on. Run it from a logged-on desktop session.";
			}
			else if (!System.Environment.UserInteractive)
			{
				fatal = "the process is not interactive (no desktop). Run it from a logged-on desktop session.";
			}

			if (remote)
			{
				warnings.Add("this is a Remote Desktop session: WPF usually renders in software or through the remote display adapter, not on the local GPU. Run it at the machine's console for the hardware numbers.");
			}

			int tier = RenderCapability.Tier >> 16;
			if (tier < 2)
			{
				warnings.Add($"RenderCapability.Tier is {tier} (2 = hardware acceleration): the 'hardware' mode is not rendered on the GPU here.");
			}

			string display = $"{(int)SystemParameters.PrimaryScreenWidth}x{(int)SystemParameters.PrimaryScreenHeight} DIPs, {RefreshRate()} Hz, render tier {tier}";
			return new Info($"session {session}{(remote ? ", Remote Desktop" : ", console")}, interactive {System.Environment.UserInteractive}", display, warnings, fatal);
		}

		/// <summary>Returns the primary display's refresh rate (EnumDisplaySettings), or 0.</summary>
		public static int RefreshRate()
		{
			var mode = new DevMode { dmSize = (short)Marshal.SizeOf<DevMode>() };
			return EnumDisplaySettings(null, -1, ref mode) ? mode.dmDisplayFrequency : 0;
		}

		[DllImport("user32.dll")]
		private static extern int GetSystemMetrics(int index);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern bool EnumDisplaySettings(string? deviceName, int modeNum, ref DevMode devMode);

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct DevMode
		{
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmDeviceName;
			public short dmSpecVersion;
			public short dmDriverVersion;
			public short dmSize;
			public short dmDriverExtra;
			public int dmFields;
			public int dmPositionX;
			public int dmPositionY;
			public int dmDisplayOrientation;
			public int dmDisplayFixedOutput;
			public short dmColor;
			public short dmDuplex;
			public short dmYResolution;
			public short dmTTOption;
			public short dmCollate;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmFormName;
			public short dmLogPixels;
			public int dmBitsPerPel;
			public int dmPelsWidth;
			public int dmPelsHeight;
			public int dmDisplayFlags;
			public int dmDisplayFrequency;
			public int dmICMMethod;
			public int dmICMIntent;
			public int dmMediaType;
			public int dmDitherType;
			public int dmReserved1;
			public int dmReserved2;
			public int dmPanningWidth;
			public int dmPanningHeight;
		}

		public sealed record Info(string Session, string Display, List<string> Warnings, string? Fatal);
	}
}

/// <summary>One mode and case of wpf-window, as stored in the child's JSON.</summary>
public sealed class WindowResult
{
	public string Engine { get; set; } = string.Empty;

	public string Mode { get; set; } = string.Empty;

	public string Case { get; set; } = string.Empty;

	public string Renderer { get; set; } = string.Empty;

	public int WindowWidth { get; set; }

	public int WindowHeight { get; set; }

	public int Frames { get; set; }

	public double Fps { get; set; }

	public double IntervalMean { get; set; }

	public double IntervalP99 { get; set; }

	public double IntervalWorst { get; set; }

	public double BuildMean { get; set; }

	public double BuildP99 { get; set; }

	public double BuildWorst { get; set; }

	public double SubmitMean { get; set; }

	public double SubmitP99 { get; set; }

	public double SubmitWorst { get; set; }

	public string Note { get; set; } = string.Empty;
}

/// <summary>Hosts one visual as the content of a window.</summary>
internal sealed class VisualHost : FrameworkElement
{
	private readonly Visual child;

	public VisualHost(Visual child)
	{
		this.child = child;
		this.AddVisualChild(child);
	}

	protected override int VisualChildrenCount => 1;

	protected override Visual GetVisualChild(int index) => this.child;
}

/// <summary>One window, one case, one mode: the frame loop and its timings.</summary>
internal sealed class WindowSession
{
	private readonly string mode;
	private readonly string @case;
	private readonly int frames;
	private readonly int warmup;
	private readonly string? capture;
	private readonly UiScene scene;
	private readonly WpfUiPainter? painter;
	private readonly SdmPresenter? sdm;
	private readonly List<double> intervals = new();
	private readonly List<double> builds = new();
	private readonly List<double> submits = new();
	private readonly Window window;
	private readonly VisualHost host;
	private readonly DispatcherTimer watchdog;
	private Action<WindowResult> done = null!;
	private TimeSpan last = TimeSpan.MinValue;
	private int frame;
	private int seen;
	private bool finished;

	public WindowSession(string mode, string @case, int frames, int warmup, string? capture)
	{
		this.mode = mode;
		this.@case = @case;
		this.frames = frames;
		this.warmup = warmup;
		this.capture = capture;
		this.scene = UiScenes.Create(@case);
		Visual content;
		if (mode == "sdm")
		{
#if BENCH_WPF_SDM
			this.sdm = new SdmPresenter(this.scene);
			content = this.sdm.Visual;
#else
			throw new NotSupportedException("This runner was built without SDM.");
#endif
		}
		else
		{
			this.painter = new WpfUiPainter(this.scene.Width, this.scene.Height);
			this.painter.Paint(this.scene);
			content = this.painter.Root;
		}

		this.host = new VisualHost(content);
		this.window = new Window
		{
			Title = $"SDM-Benchmarks wpf-window: {mode} / {@case}",
			WindowStyle = WindowStyle.None,
			ResizeMode = ResizeMode.NoResize,
			ShowInTaskbar = true,
			Topmost = true,
			WindowStartupLocation = WindowStartupLocation.Manual,
			Left = 0,
			Top = 0,
			Width = 640,
			Height = 360,
			Background = Brushes.White,
			Content = this.host,
		};
		this.watchdog = new DispatcherTimer(TimeSpan.FromSeconds(15), DispatcherPriority.Normal, (_, _) => this.Finish("no frames for 15 s (is the window visible on an interactive desktop?)"), this.window.Dispatcher);
		this.watchdog.Stop();
	}

	public void Start(Action<WindowResult> onDone)
	{
		this.done = onDone;
		this.window.Show();
		// Size the window in device pixels: the frame's size, or as much as the screen allows, 1 frame pixel per device pixel.
		var source = PresentationSource.FromVisual(this.window)!;
		double scale = source.CompositionTarget!.TransformToDevice.M11;
		int screenW = (int)Math.Floor(SystemParameters.PrimaryScreenWidth * scale), screenH = (int)Math.Floor(SystemParameters.PrimaryScreenHeight * scale);
		this.Width = Math.Min(this.scene.Width, screenW);
		this.Height = Math.Min(this.scene.Height, screenH);
		this.Scale = scale;
		this.window.Width = this.Width / scale;
		this.window.Height = this.Height / scale;
		this.host.RenderTransform = new ScaleTransform(1 / scale, 1 / scale);
		this.window.Activate();
		CompositionTarget.Rendering += this.OnRendering;
		this.watchdog.Start();
	}

	private int Width { get; set; }

	private int Height { get; set; }

	private double Scale { get; set; }

	private void OnRendering(object? sender, EventArgs e)
	{
		var t = ((RenderingEventArgs)e).RenderingTime;
		if (t == this.last || this.finished)
		{
			return; // Rendering can be raised more than once per frame with the same time.
		}

		this.watchdog.Stop();
		this.watchdog.Start();
		bool measured = this.seen > this.warmup;
		if (measured && this.last != TimeSpan.MinValue)
		{
			this.intervals.Add((t - this.last).TotalMilliseconds);
		}

		this.last = t;
		this.seen++;
		long t0 = Stopwatch.GetTimestamp();
		if (this.scene.Grid != null)
		{
			UiScenes.SetScroll(this.scene, this.frame);
		}

		if (this.scene.Animated != null)
		{
			UiScenes.SetAnimationFrame(this.scene, this.frame);
		}

		this.frame++;
		if (this.sdm != null)
		{
			this.sdm.Frame(this.scene);
		}
		else
		{
			this.painter!.Paint(this.scene);
		}

		double build = Stopwatch.GetElapsedTime(t0).TotalMilliseconds;
		this.window.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
		{
			if (measured)
			{
				this.builds.Add(build);
				this.submits.Add(Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
			}

			if (this.intervals.Count >= this.frames)
			{
				this.Finish(null);
			}
		}));
	}

	private void Finish(string? error)
	{
		if (this.finished)
		{
			return;
		}

		this.finished = true;
		this.watchdog.Stop();
		CompositionTarget.Rendering -= this.OnRendering;
		var r = new WindowResult
		{
			Engine = WpfWindow.EngineName(this.mode),
			Mode = this.mode,
			Case = this.@case,
			WindowWidth = this.Width,
			WindowHeight = this.Height,
			Renderer = $"{WpfInfo.Describe()}; DPI scale {this.Scale.ToString("0.##", CultureInfo.InvariantCulture)}",
		};
		if (error != null || this.intervals.Count == 0)
		{
			r.Note = "failed: " + (error ?? "no frames");
		}
		else
		{
			r.Frames = this.intervals.Count;
			(r.IntervalMean, r.IntervalP99, r.IntervalWorst) = Stats(this.intervals);
			(r.BuildMean, r.BuildP99, r.BuildWorst) = Stats(this.builds);
			(r.SubmitMean, r.SubmitP99, r.SubmitWorst) = Stats(this.submits);
			r.Fps = 1000 / r.IntervalMean;
			var notes = new List<string>();
			if (this.Width < this.scene.Width || this.Height < this.scene.Height)
			{
				notes.Add($"frame {this.scene.Width}x{this.scene.Height} clipped to the screen");
			}

			if (this.capture != null)
			{
				notes.Add("captured: " + this.Capture());
			}

			r.Note = string.Join("; ", notes);
		}

		this.window.Close();
		this.done(r);
	}

	/// <summary>Saves the window's content: WPF modes through a RenderTargetBitmap of the visual (software), SDM its bitmap.</summary>
	private string Capture()
	{
		string file = Path.Combine(this.capture!, $"wpf-window-{this.mode}-{this.@case.ToLowerInvariant()}.png");
		if (this.sdm != null)
		{
			this.sdm.SavePng(file);
		}
		else
		{
			var c = new WpfCanvas(this.scene.Width, this.scene.Height);
			c.Render(this.painter!.Root);
			c.SavePng(file);
		}

		return Path.GetFileName(file);
	}

	private static (double Mean, double P99, double Worst) Stats(List<double> v)
	{
		var s = v.OrderBy(x => x).ToList();
		double p99 = s[(int)Math.Min(s.Count - 1, Math.Ceiling(s.Count * 0.99) - 1)];
		return (s.Average(), p99, s[^1]);
	}
}

#if BENCH_WPF_SDM
/// <summary>
/// SDM's side of wpf-window: the frame drawn by <see cref="SdUiPainter"/> into a 32bpp premultiplied SDM Bitmap
/// (cleared to white, as in UiFrame), then LockBits and WriteableBitmap.WritePixels into a Pbgra32 WriteableBitmap
/// drawn 1:1 by a DrawingVisual (nearest-neighbour, no scaling): WPF uploads the dirty bitmap and composites it.
/// </summary>
internal sealed class SdmPresenter
{
	private readonly System.Drawing.Bitmap canvas;
	private readonly System.Drawing.Graphics g;
	private readonly SdUiPainter painter;
	private readonly WriteableBitmap bitmap;
	private readonly int width;
	private readonly int height;

	public SdmPresenter(UiScene scene)
	{
		this.width = scene.Width;
		this.height = scene.Height;
		this.canvas = Sd.Canvas(this.width, this.height);
		this.g = Sd.Antialiased(this.canvas);
		this.g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
		this.painter = new SdUiPainter(this.canvas, this.g);
		this.bitmap = new WriteableBitmap(this.width, this.height, 96, 96, PixelFormats.Pbgra32, null);
		var v = new DrawingVisual();
		RenderOptions.SetBitmapScalingMode(v, BitmapScalingMode.NearestNeighbor);
		using (var dc = v.RenderOpen())
		{
			dc.DrawImage(this.bitmap, new Rect(0, 0, this.width, this.height));
		}

		this.Visual = v;
		this.Frame(scene);
	}

	public Visual Visual { get; }

	/// <summary>Draws the frame with SDM and copies it into the WriteableBitmap (marks it dirty for the next render).</summary>
	public void Frame(UiScene scene)
	{
		this.g.Clear(System.Drawing.Color.White);
		this.painter.Paint(scene.Items, 0, scene.Items.Count);
		var rect = new System.Drawing.Rectangle(0, 0, this.width, this.height);
		var data = this.canvas.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
		try
		{
			this.bitmap.WritePixels(new Int32Rect(0, 0, this.width, this.height), data.Scan0, data.Stride * this.height, data.Stride);
		}
		finally
		{
			this.canvas.UnlockBits(data);
		}
	}

	public void SavePng(string path)
	{
		var px = new byte[this.width * this.height * 4];
		this.bitmap.CopyPixels(px, this.width * 4, 0);
		Wpf.SavePng(px, this.width, this.height, path);
	}
}
#endif
