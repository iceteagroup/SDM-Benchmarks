// Copyright (c) Ice Tea Group LLC.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;

namespace DrawingBenchmarks;

#if !BENCH_WPF
// The wpf flavour compiles this file for the Sd helpers of the on-screen SDM comparison; it has its own Setup.
/// <summary>
/// Process-wide set-up of the System.Drawing runners (SDM or GDI+).
/// </summary>
public static class Setup
{
	/// <summary>Gets a note on how single-threading was enforced, printed at start.</summary>
	public static string ThreadingNote { get; private set; } = string.Empty;

	/// <summary>
	/// The suites are single-threaded. GDI+ and the new SDM draw on the calling thread (the new SDM's SVG filters may
	/// use several threads; that suite is marked in the report). SDM 4.2 runs on a vendored imaging engine whose
	/// default configuration (a <c>Configuration</c> type with a static <c>Default</c> instance) is parallel: if that
	/// configuration is reachable, its MaxDegreeOfParallelism is set to 1.
	/// </summary>
	public static void SingleThreaded()
	{
		var asm = typeof(Bitmap).Assembly;
		foreach (var cfg in LoadableTypes(asm).Where(t => t.Name == "Configuration"))
		{
			var def = cfg.GetProperty("Default", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
			var mdop = cfg.GetProperty("MaxDegreeOfParallelism", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			if (def != null && mdop != null && mdop.CanWrite && mdop.PropertyType == typeof(int))
			{
				mdop.SetValue(def, 1);
				ThreadingNote = $"vendored engine {cfg.FullName}.Default.MaxDegreeOfParallelism = 1";
				break;
			}
		}

		Console.WriteLine($"System.Drawing implementation: {asm.GetName().Name} {asm.GetName().Version} ({asm.Location}) {ThreadingNote}");
	}

	private static Type[] LoadableTypes(Assembly asm)
	{
		try
		{
			return asm.GetTypes();
		}
		catch (ReflectionTypeLoadException e)
		{
			return e.Types.Where(t => t != null).ToArray()!;
		}
	}
}
#endif

/// <summary>
/// Helpers shared by the System.Drawing benchmarks.
/// </summary>
internal static class Sd
{
#if BENCH_ENCODER_PARAMETERS
	private static ImageCodecInfo? jpeg;

	/// <summary>Gets the JPEG encoder.</summary>
	public static ImageCodecInfo JpegCodec => jpeg ??= ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
#endif

	/// <summary>
	/// Saves an image as JPEG with the given quality: Image.Save(stream, codec, EncoderParameters). SDM 4.2 has no
	/// EncoderParameters: it saves with Image.Save(stream, ImageFormat.Jpeg) and its default quality, so only
	/// quality 75 is measured there (its default, see README.md) and other qualities throw.
	/// </summary>
	public static void SaveJpeg(Image image, System.IO.Stream stream, long quality)
	{
#if BENCH_ENCODER_PARAMETERS
		using var p = new EncoderParameters(1);
		p.Param[0] = new EncoderParameter(Encoder.Quality, quality);
		image.Save(stream, JpegCodec, p);
#else
		if (quality != 75)
		{
			throw new NotSupportedException("This System.Drawing has no EncoderParameters (JPEG quality); only its default quality is measured.");
		}

		image.Save(stream, ImageFormat.Jpeg);
#endif
	}

	/// <summary>Converts 0xAARRGGBB to a Color.</summary>
	public static Color Argb(uint c) => Color.FromArgb(unchecked((int)c));

	/// <summary>Converts a flat x,y array to points.</summary>
	public static PointF[] Points(float[] xy)
	{
		var p = new PointF[xy.Length / 2];
		for (int i = 0; i < p.Length; i++)
		{
			p[i] = new PointF(xy[2 * i], xy[2 * i + 1]);
		}

		return p;
	}

	/// <summary>Builds one path from rings (alternate fill mode).</summary>
	public static GraphicsPath Path(float[][] rings)
	{
		var path = new GraphicsPath(FillMode.Alternate);
		foreach (var r in rings)
		{
			if (r.Length >= 6)
			{
				path.AddPolygon(Points(r));
			}
		}

		return path;
	}

	/// <summary>Creates a 32bpp premultiplied canvas.</summary>
	public static Bitmap Canvas(int w, int h) => new Bitmap(w, h, PixelFormat.Format32bppPArgb);

	/// <summary>Creates an antialiased Graphics for a canvas.</summary>
	public static Graphics Antialiased(Image canvas)
	{
		var g = Graphics.FromImage(canvas);
		g.SmoothingMode = SmoothingMode.AntiAlias;
		g.PixelOffsetMode = PixelOffsetMode.HighQuality;
		return g;
	}

	/// <summary>
	/// Ends a drawing operation. SDM and GDI+ have drawn when the call returns, so this compiles to nothing for them.
	/// ProGPU only records: its frame is submitted with Graphics.Flush and completed with ProGpuInfo.WaitForGpu
	/// (draw-only), or, in the ProGPU_Readback benchmarks, with a LockBits of the whole canvas, which also
	/// copies the pixels into memory (what SDM and GDI+ produce). Without a Graphics (Bitmap.Clone) it always reads back.
	/// A WebGPU error or a lost GPU device fails the operation: ProGPU may go on without drawing anything.
	/// SDM with GpuMode.Full (run --gpu full) is completed in the same two ways (<see cref="SdmGpuInfo.Complete"/>).
	/// </summary>
	[System.Diagnostics.Conditional("BENCH_PROGPU")]
	[System.Diagnostics.Conditional("BENCH_SDM_GPU")]
	public static void Finish(Bitmap canvas, Graphics? g)
	{
#if BENCH_PROGPU
		if (readback || g == null)
		{
			var data = canvas.LockBits(new Rectangle(0, 0, canvas.Width, canvas.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
			canvas.UnlockBits(data);
		}
		else
		{
			g.Flush();
			ProGpuInfo.WaitForGpu(canvas.GpuTexture.Context);
		}

		ProGpuInfo.ThrowOnError(canvas.GpuTexture.Context);
#elif BENCH_SDM_GPU
		SdmGpuInfo.Complete(canvas, readback);
#endif
	}

#if BENCH_PROGPU || BENCH_SDM_GPU
	private static volatile bool readback;

	/// <summary>Runs an operation whose <see cref="Finish"/> (on any thread) reads the pixels back.</summary>
	public static void WithReadback(Action operation)
	{
		readback = true;
		try
		{
			operation();
		}
		finally
		{
			readback = false;
		}
	}

	/// <summary>Gets the name under which the running variant records its frame times.</summary>
#if BENCH_PROGPU
	public static string FrameKey => readback ? "ProGPU_Readback" : "SystemDrawing";
#else
	public static string FrameKey => readback ? "SDM_Full_Readback" : "SystemDrawing";
#endif
#else
	/// <summary>Gets the name under which the frame times are recorded.</summary>
	public static string FrameKey => "SystemDrawing";
#endif

	/// <summary>Forces a full decode of a bitmap (GDI+ decodes lazily) without a pixel format conversion.</summary>
	public static void Touch(Bitmap b)
	{
		var data = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, b.PixelFormat);
		b.UnlockBits(data);
	}
}
