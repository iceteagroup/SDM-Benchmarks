// Copyright (c) Ice Tea Group LLC.

using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Sdm.GpuSpike;

// GpuSpike check|bench [--backend d3d12|vulkan|metal] [--out <folder>] [--cases <text>] [--seconds <n>]
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string Option(string name, string fallback) => Array.IndexOf(args, "--" + name) is int i and >= 0 ? args[i + 1] : fallback;
string backend = Option("backend", OperatingSystem.IsWindows() ? "d3d12" : OperatingSystem.IsMacOS() ? "metal" : "vulkan");
string filter = Option("cases", "");
double seconds = double.Parse(Option("seconds", "2"));

Stopwatch start = Stopwatch.StartNew();
GpuDevice gpu = GpuDevice.Create(backend);
double initialization = start.Elapsed.TotalMilliseconds;
uint version = Wgpu.wgpuGetVersion();
StringBuilder report = new();
Line($"GPU: {gpu.Name} ({gpu.Type}), {gpu.Backend}, driver: {gpu.Driver}");
Line($"CPU: {CpuName()}, {Environment.ProcessorCount} logical processors; {RuntimeInformation.OSDescription}; {RuntimeInformation.FrameworkDescription}");
Line($"SDM: {Option("sdm", "aee7e18")}; wgpu-native {version >> 24}.{(version >> 16) & 255}.{(version >> 8) & 255}.{version & 255}");
Line($"Device creation (cold): {initialization:F0} ms");

List<Case> cases = Cases().Where(c => c.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
return args.FirstOrDefault() switch
{
	"check" => Check(),
	"bench" => Bench(),
	_ => throw new ArgumentException("check or bench"),
};

int Check()
{
	Line("");
	Line("| Case | Pixels that differ | Largest difference (levels) | Over black | Over white |");
	Line("|---|---:|---:|---:|---:|");
	bool good = true;
	foreach (Case c in cases.Where(c => c.Compare))
	{
		(double share, int max, int black, int white) = Difference(c);
		good &= max <= 1;
		Line($"| {c.Name} | {share:P3} | {max} | {black} | {white} |");
	}

	Save("check");
	Console.WriteLine(good ? "PASS: at most one level per channel" : "FAIL");
	return good ? 0 : 1;
}

int Bench()
{
	StringBuilder raw = new("case,path,threads,sample_ms\n");
	Line("");
	Line("One request at a time (medians), then four at once. First: the first call on this device, with the shader compilation.");
	Line("");
	Line("| Case | CPU ms | GPU ms | Speedup | First ms | Max error | 4 at once: CPU/s | GPU/s | CPU p95 | GPU p95 | Decision |");
	Line("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|");
	foreach (Case c in cases)
	{
		using Surface s = c.Create();
		Stopwatch first = Stopwatch.StartNew();
		c.Gpu(gpu, s);
		double cold = first.Elapsed.TotalMilliseconds;

		// Alternating batches, so that a change of clock speed or load hits both.
		List<double> cpu = new(), gpuTimes = new();
		Batch(() => c.Cpu(s), null, 0.3);
		Batch(() => c.Gpu(gpu, s), null, 0.3);
		for (int round = 0; round < 4; round++)
		{
			Batch(() => c.Cpu(s), cpu, seconds / 4);
			Batch(() => c.Gpu(gpu, s), gpuTimes, seconds / 4);
		}

		(double cpuRate, List<double> cpu4) = Concurrent(c, 4, x => c.Cpu(x));
		(double gpuRate, List<double> gpu4) = Concurrent(c, 4, x => c.Gpu(gpu, x));
		foreach ((string path, int n, List<double> l) in new[] { ("cpu", 1, cpu), ("gpu", 1, gpuTimes), ("cpu", 4, cpu4), ("gpu", 4, gpu4) })
		{
			l.ForEach(t => raw.Append($"{c.Name},{path},{n},{t:F4}\n"));
		}

		double a = At(cpu, 0.5), b = At(gpuTimes, 0.5);
		int max = c.Compare ? Difference(c).Max : 0;
		string decision = gpu.Type.StartsWith("software") ? "software driver" : a / b >= 2 && max <= 1 ? "pass" : "no";
		Line($"| {c.Name} | {a:F2} | {b:F2} | {a / b:F2}x | {cold:F0} | {max} | {cpuRate:F1} | {gpuRate:F1} | {At(cpu4, 0.95):F1} | {At(gpu4, 0.95):F1} | {decision} |");
	}

	Save("bench");
	if (Option("out", "") is { Length: > 0 } folder)
	{
		File.WriteAllText(Path.Combine(folder, "samples.csv"), raw.ToString());
	}

	return 0;
}

void Batch(Action action, List<double>? times, double duration)
{
	Stopwatch total = Stopwatch.StartNew();
	int n = 0;
	while (total.Elapsed.TotalSeconds < duration || n < 3)
	{
		long t = Stopwatch.GetTimestamp();
		action();
		times?.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds);
		n++;
	}
}

(double Rate, List<double> Times) Concurrent(Case c, int threads, Action<Surface> action)
{
	List<double> all = new();
	using Barrier barrier = new(threads + 1);
	Thread[] workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
	{
		using Surface s = c.Create();
		action(s);
		barrier.SignalAndWait();
		List<double> times = new();
		Batch(() => action(s), times, seconds / 2);
		lock (all)
		{
			all.AddRange(times);
		}
	})).ToArray();
	foreach (Thread t in workers)
	{
		t.Start();
	}

	barrier.SignalAndWait();
	Stopwatch total = Stopwatch.StartNew();
	foreach (Thread t in workers)
	{
		t.Join();
	}

	return (all.Count / total.Elapsed.TotalSeconds, all);
}

double At(List<double> times, double q)
{
	List<double> sorted = times.Order().ToList();
	return sorted[(int)Math.Min(sorted.Count - 1, sorted.Count * q)];
}

(double Share, int Max, int Black, int White) Difference(Case c)
{
	using Surface a = c.Create(), b = c.Create();
	c.Cpu(a);
	c.Gpu(gpu, b);
	byte[] x = Bytes(a.Target), y = Bytes(b.Target);
	int max = 0, black = 0, white = 0, count = 0;
	for (int i = 0; i < x.Length; i += 4)
	{
		bool differs = false;
		for (int k = 0; k < 4; k++)
		{
			int d = Math.Abs(x[i + k] - y[i + k]);
			differs |= d != 0;
			max = Math.Max(max, d);
			if (k < 3)
			{
				// Premultiplied over black is the colour itself; over white, plus the uncovered part.
				black = Math.Max(black, d);
				white = Math.Max(white, Math.Abs(x[i + k] + 255 - x[i + 3] - (y[i + k] + 255 - y[i + 3])));
			}
		}

		count += differs ? 1 : 0;
	}

	return ((double)count / (x.Length / 4), max, black, white);
}

byte[] Bytes(Bitmap b)
{
	BitmapData d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
	byte[] bytes = new byte[b.Width * b.Height * 4];
	for (int y = 0; y < b.Height; y++)
	{
		Marshal.Copy(d.Scan0 + (y * d.Stride), bytes, y * b.Width * 4, b.Width * 4);
	}

	b.UnlockBits(d);
	return bytes;
}

void Line(string text)
{
	Console.WriteLine(text);
	report.Append(text).Append('\n');
}

void Save(string name)
{
	if (Option("out", "") is { Length: > 0 } folder)
	{
		Directory.CreateDirectory(folder);
		File.WriteAllText(Path.Combine(folder, name + ".md"), report.ToString());
	}
}

string CpuName()
{
	if (OperatingSystem.IsWindows())
	{
		return Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "?";
	}

	return File.Exists("/proc/cpuinfo") ? File.ReadLines("/proc/cpuinfo").FirstOrDefault(l => l.StartsWith("model name"))?.Split(':')[1].Trim() ?? "?" : "?";
}

static IEnumerable<Case> Cases()
{
	(string Name, int W, int H)[] sizes = [("256x256", 256, 256), ("512x512", 512, 512), ("1080p", 1920, 1080), ("4K", 3840, 2160)];
	foreach ((string name, int w, int h) in sizes)
	{
		foreach (float r in new[] { 4f, 12f, 24f, 64f })
		{
			yield return new Case($"Blur r={r} {name}", () => Surface.Copy(w, h), s => ImageEffects.GaussianBlur(s.Target, s.All, r, BlurEdgeMode.Duplicate), (g, s) => GpuOperations.Blur(g, s.Target, r, BlurEdgeMode.Duplicate));
		}
	}

	yield return new Case("Blur r=24 transparent edge 1080p", () => Surface.Copy(1920, 1080), s => ImageEffects.GaussianBlur(s.Target, s.All, 24, BlurEdgeMode.Transparent), (g, s) => GpuOperations.Blur(g, s.Target, 24, BlurEdgeMode.Transparent));
	foreach ((string name, int w, int h) in sizes[2..])
	{
		GraphicsPath path = new();
		path.AddRectangle(new Rectangle(w / 8, h / 8, w * 3 / 4, h * 3 / 4));
		Color color = Color.FromArgb(120, 20, 30, 60);
		yield return new Case($"Drop shadow r=24 {name}", () => Surface.Draw(8, 8, w, h), s => ImageEffects.DropShadow(s.Graphics, path, color, 24, new PointF(0, 8)), (g, s) => GpuOperations.DropShadow(g, s.Graphics, path, color, 24, new Point(0, 8), s.All.Size));
	}

	foreach ((string name, int w, int h) in sizes[1..])
	{
		yield return Draw($"Rotate bicubic {name}", w, h, w, h, InterpolationMode.HighQualityBicubic, 15);
		yield return Draw($"Rotate bilinear {name}", w, h, w, h, InterpolationMode.Bilinear, 15);
	}

	yield return Draw("Rotate bicubic, 400x300 clip of 4K", 3840, 2160, 3840, 2160, InterpolationMode.HighQualityBicubic, 15, new Rectangle(1700, 900, 400, 300));
	yield return Draw("Enlarge bicubic 540p to 1080p", 960, 540, 1920, 1080, InterpolationMode.HighQualityBicubic, 0);
	yield return Draw("Enlarge bicubic 1080p to 4K", 1920, 1080, 3840, 2160, InterpolationMode.HighQualityBicubic, 0);
	yield return Draw("Shrink bicubic 4K to 1080p", 3840, 2160, 1920, 1080, InterpolationMode.HighQualityBicubic, 0);
	yield return Draw("Shrink bicubic 12 MP to 1600x1200", 4000, 3000, 1600, 1200, InterpolationMode.HighQualityBicubic, 0);

	// The least a GPU path costs (both copies, no shader) against the draws that need no resampling.
	foreach ((string name, int w, int h) in sizes[2..])
	{
		yield return new Case($"1:1 draw {name} (GPU: copies only)", () => Surface.Draw(w, h, w, h), s => s.Graphics.DrawImage(s.Source!, s.All), (g, s) => GpuOperations.RoundTrip(g, s.Source!)) { Compare = false };
		ImageAttributes fade = new();
		fade.SetColorMatrix(new ColorMatrix { Matrix33 = 0.6f });
		yield return new Case($"Opacity layer {name} (GPU: copies only)", () => Surface.Draw(w, h, w, h), s => s.Graphics.DrawImage(s.Source!, s.All, 0, 0, w, h, GraphicsUnit.Pixel, fade), (g, s) => GpuOperations.RoundTrip(g, s.Source!)) { Compare = false };
	}

	static Case Draw(string name, int sw, int sh, int w, int h, InterpolationMode mode, float angle, Rectangle? clip = null)
	{
		void Run(Surface s, Action draw)
		{
			Graphics g = s.Graphics;
			g.InterpolationMode = mode;
			if (clip is { } c)
			{
				g.SetClip(c);
			}

			g.TranslateTransform(w / 2f, h / 2f);
			g.RotateTransform(angle);
			g.TranslateTransform(-w / 2f, -h / 2f);
			draw();
			g.ResetTransform();
		}

		Rectangle to = new(0, 0, w, h);
		return new Case(name, () => Surface.Draw(sw, sh, w, h), s => Run(s, () => s.Graphics.DrawImage(s.Source!, to)), (g, s) => Run(s, () => GpuOperations.DrawImage(g, s.Graphics, s.Source!, to, to.Size)));
	}
}

/// <summary>One workload: the SDM call and its GPU counterpart, on a surface of its own per thread.</summary>
internal sealed record Case(string Name, Func<Surface> Create, Action<Surface> Cpu, Action<GpuDevice, Surface> Gpu)
{
	/// <summary>Gets whether both paths draw the same picture (false: the GPU side only copies).</summary>
	public bool Compare { get; init; } = true;
}

internal sealed class Surface : IDisposable
{
	private static readonly Dictionary<(int, int), Bitmap> Pictures = new();

	private Surface(Bitmap target, Bitmap? source)
	{
		this.Target = target;
		this.Source = source;
		this.Graphics = Graphics.FromImage(target);
	}

	public Bitmap Target { get; }

	public Bitmap? Source { get; }

	public Graphics Graphics { get; }

	public Rectangle All => new(0, 0, this.Target.Width, this.Target.Height);

	/// <summary>A target that holds the test picture (effects in place).</summary>
	public static Surface Copy(int width, int height) => new(Clone(width, height), null);

	/// <summary>An empty target and the test picture as the source.</summary>
	public static Surface Draw(int sourceWidth, int sourceHeight, int width, int height) => new(new Bitmap(width, height, PixelFormat.Format32bppPArgb), Clone(sourceWidth, sourceHeight));

	public void Dispose()
	{
		this.Graphics.Dispose();
		this.Target.Dispose();
		this.Source?.Dispose();
	}

	private static Bitmap Clone(int width, int height)
	{
		lock (Pictures)
		{
			if (!Pictures.TryGetValue((width, height), out Bitmap? picture))
			{
				Pictures[(width, height)] = picture = Picture(width, height);
			}

			return picture.Clone(new Rectangle(0, 0, width, height), PixelFormat.Format32bppPArgb);
		}
	}

	/// <summary>Translucent gradients, shapes and fine text-like detail, with transparent parts.</summary>
	private static Bitmap Picture(int width, int height)
	{
		Bitmap b = new(width, height, PixelFormat.Format32bppPArgb);
		using Graphics g = Graphics.FromImage(b);
		using LinearGradientBrush back = new(new Rectangle(0, 0, width, height), Color.FromArgb(0, 0, 0, 128), Color.Orange, 30f);
		g.FillRectangle(back, 0, 0, width, height);
		Random random = new(1);
		g.SmoothingMode = SmoothingMode.AntiAlias;
		for (int i = 0; i < 300; i++)
		{
			using SolidBrush brush = new(Color.FromArgb(random.Next(60, 256), random.Next(256), random.Next(256), random.Next(256)));
			g.FillEllipse(brush, random.Next(width), random.Next(height), random.Next(2, Math.Max(3, width / 8)), random.Next(2, Math.Max(3, height / 8)));
		}

		using Pen pen = new(Color.Black, 1);
		for (int i = 0; i < 200; i++)
		{
			g.DrawLine(pen, random.Next(width), random.Next(height), random.Next(width), random.Next(height));
		}

		return b;
	}
}
