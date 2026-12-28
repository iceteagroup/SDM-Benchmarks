// Copyright (c) Ice Tea Group LLC.

// Times SDM on the CPU and with its GPU package on an iPhone (temporary: .github/workflows/gpu-iphone.yml).
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using Foundation;
using UIKit;

UIApplication.Main(args, null, typeof(AppDelegate));

[Register("AppDelegate")]
public class AppDelegate : UIApplicationDelegate
{
	public override bool FinishedLaunching(UIApplication app, NSDictionary? options) => true;
}

[Register("SceneDelegate")]
public class SceneDelegate : UIResponder, IUIWindowSceneDelegate
{
	[Export("window")]
	public UIWindow? Window { get; set; }

	[Export("scene:willConnectToSession:options:")]
	public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions options)
	{
		Window = new UIWindow((UIWindowScene)scene) { RootViewController = new UIViewController() };
		Window.MakeKeyAndVisible();
		UIApplication.SharedApplication.IdleTimerDisabled = true;
		string[] a = NSProcessInfo.ProcessInfo.Arguments;
		new Thread(() => { int code = 0; try { Probe.Run(Array.IndexOf(a, "-force") >= 0); } catch (Exception e) { Probe.Log("FAILED " + e); code = 1; } Probe.Log("DONE"); Environment.Exit(code); }, 16 << 20).Start();
	}
}

static class Probe
{
	static readonly string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "probe.log");
	public static void Log(string s) { Console.WriteLine(s); File.AppendAllText(file, s + "\n"); }

	public static void Run(bool force)
	{
		File.Delete(file);
		Assembly gpu = typeof(GpuAcceleration).Assembly;
		NativeLibrary.SetDllImportResolver(gpu, (name, _, _) => name == "wgpu_native" ? NativeLibrary.Load(Path.Combine(NSBundle.MainBundle.PrivateFrameworksPath!, "wgpu_native.framework", "wgpu_native")) : 0);
		// Every operation that has a shader on the GPU, whatever its speed.
		if (force) gpu.GetType("System.Drawing.Gpu.GpuEngine")!.GetProperty("ForceForTests", BindingFlags.Static | BindingFlags.Public)!.SetValue(null, true);
		Log($"{RuntimeInformation.FrameworkDescription} iOS {UIDevice.CurrentDevice.SystemVersion}, {Environment.ProcessorCount} cores, dynamic code {System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported}, force {force}, thermal {NSProcessInfo.ProcessInfo.ThermalState}");
		GpuAcceleration.Mode = GpuMode.Auto;
		Stopwatch w = Stopwatch.StartNew();
		GpuAcceleration.WarmUp();
		Log($"started in {w.ElapsedMilliseconds} ms: {GpuAcceleration.Status}");
		foreach (Size size in new[] { new Size(1024, 1024), new Size(1920, 1080), new Size(3840, 2160) })
		{
			using Bitmap photo = Picture(size), target = Picture(size);
			Measure("blur 12", size, () => ImageEffects.GaussianBlur(target, new Rectangle(Point.Empty, size), 12));
			Measure("shadow 12", size, () => Draw(target, InterpolationMode.Default, g => { using GraphicsPath p = new(); p.AddEllipse(40, 40, size.Width - 80, size.Height - 80); ImageEffects.DropShadow(g, p, Color.Black, 12, new PointF(4, 4)); }));
			Measure("enlarge x2", size, () => Draw(target, InterpolationMode.HighQualityBicubic, g => g.DrawImage(photo, new Rectangle(Point.Empty, size), 0, 0, size.Width / 2, size.Height / 2, GraphicsUnit.Pixel)));
			Measure("rotate", size, () => Draw(target, InterpolationMode.HighQualityBicubic, g => Rotated(g, photo)));
			Measure("rotate bilinear", size, () => Draw(target, InterpolationMode.Bilinear, g => Rotated(g, photo)));
		}
		Log(GpuAcceleration.Status + $" thermal {NSProcessInfo.ProcessInfo.ThermalState}");
		Type e = gpu.GetType("System.Drawing.Gpu.GpuEngine")!;
		Log("speeds: " + e.GetField("speed", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(e.GetProperty("Instance")!.GetValue(null)));
	}

	static void Measure(string name, Size size, Action op)
	{
		double[] t = new double[2];
		foreach (GpuMode mode in new[] { GpuMode.Off, GpuMode.Auto })
		{
			GpuAcceleration.Mode = mode;
			double[] runs = new double[12];
			for (int i = 0; i < 12; i++) { Stopwatch w = Stopwatch.StartNew(); op(); runs[i] = w.Elapsed.TotalMilliseconds; }
			Array.Sort(runs, 5, 7);
			t[mode == GpuMode.Off ? 0 : 1] = runs[8];
		}
		Log($"{name,-16} {size.Width}x{size.Height,-5} CPU {t[0],7:0.0} ms   GPU mode {t[1],7:0.0} ms   {t[0] / t[1],5:0.00}x");
	}

	static Bitmap Picture(Size s) { Bitmap b = new(s.Width, s.Height, PixelFormat.Format32bppPArgb); using Graphics g = Graphics.FromImage(b); g.Clear(Color.SteelBlue); g.FillEllipse(Brushes.Gold, s.Width / 8, s.Height / 8, s.Width / 2, s.Height / 2); return b; }
	static void Draw(Bitmap b, InterpolationMode m, Action<Graphics> d) { using Graphics g = Graphics.FromImage(b); g.InterpolationMode = m; d(g); }
	static void Rotated(Graphics g, Bitmap p) { g.TranslateTransform(p.Width / 2F, p.Height / 2F); g.RotateTransform(7); g.DrawImage(p, new Rectangle(-p.Width / 2, -p.Height / 2, p.Width, p.Height)); }
}
