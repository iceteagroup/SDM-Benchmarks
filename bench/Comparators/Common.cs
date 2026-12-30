// Copyright (c) Ice Tea Group LLC.

using System;
#if !BENCH_SKIA_GPU
using ImageMagick;
#endif
using SkiaSharp;

namespace DrawingBenchmarks;

#if !BENCH_SKIA_GPU
/// <summary>
/// Process-wide set-up of the comparator runner: every library is made single-threaded where it has a setting.
/// </summary>
public static class Setup
{
	/// <summary>
	/// NetVips: concurrency 1, operation cache off. Magick.NET: one thread. SkiaSharp and MagicScaler draw on the
	/// calling thread. SkiaSharp 4 uses the vector instructions of an x64 processor beyond SSE2 only after
	/// <see cref="SKGraphics.Init"/>.
	/// </summary>
	public static void SingleThreaded()
	{
		SKGraphics.Init();
		string vips;
		try
		{
			NetVips.NetVips.Concurrency = 1;
			NetVips.Cache.Max = 0;
			vips = $"{NetVips.NetVips.Version(0)}.{NetVips.NetVips.Version(1)}.{NetVips.NetVips.Version(2)}";
		}
		catch (DllNotFoundException)
		{
			// No native libvips for this platform (Linux ARM64): the other comparators still run.
			vips = "not available";
		}

		ResourceLimits.Thread = 1;
		Console.WriteLine(
			$"Comparators: SkiaSharp {Ver(typeof(SKBitmap))}, Magick.NET {Ver(typeof(MagickImage))}, NetVips {Ver(typeof(NetVips.Image))} (libvips {vips}), " +
			$"MagicScaler {Ver(typeof(PhotoSauce.MagicScaler.MagicImageProcessor))}");
	}

	private static string Ver(Type t) => t.Assembly.GetName().Version?.ToString() ?? "?";
}

/// <summary>
/// The canvas of a SkiaSharp benchmark: here a bitmap in memory, drawn by the CPU. The skiagpu flavour has its own
/// (SkiaGpu/Target.cs), a surface on the GPU.
/// </summary>
internal sealed class SkTarget : IDisposable
{
	private readonly SKBitmap bitmap;

	public SkTarget(int width, int height)
	{
		this.bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
		this.Canvas = new SKCanvas(this.bitmap);
	}

	/// <summary>Gets the name under which the frame times are recorded.</summary>
	public static string FrameKey => "SkiaSharp";

	/// <summary>Gets the canvas.</summary>
	public SKCanvas Canvas { get; }

	/// <summary>Ends a drawing operation. The CPU has drawn when a call returns.</summary>
	public void Finish() => this.Canvas.Flush();

	/// <summary>Returns a copy of the pixels.</summary>
	public byte[] Pixels() => this.bitmap.GetPixelSpan().ToArray();

	/// <summary>Saves the pixels as PNG.</summary>
	public void Save(string path)
	{
		using var data = this.bitmap.Encode(SKEncodedImageFormat.Png, 100);
		System.IO.File.WriteAllBytes(path, data.ToArray());
	}

	public void Dispose()
	{
		this.Canvas.Dispose();
		this.bitmap.Dispose();
	}
}
#endif

/// <summary>
/// Helpers shared by the comparator benchmarks.
/// </summary>
internal static class Cmp
{
	/// <summary>Converts 0xAARRGGBB to a Skia colour.</summary>
	public static SKColor SkColor(uint c) => new SKColor(c);

	/// <summary>Converts a flat x,y array to Skia points.</summary>
	public static SKPoint[] SkPoints(float[] xy)
	{
		var p = new SKPoint[xy.Length / 2];
		for (int i = 0; i < p.Length; i++)
		{
			p[i] = new SKPoint(xy[2 * i], xy[2 * i + 1]);
		}

		return p;
	}

	/// <summary>Builds one even-odd Skia path from rings.</summary>
	public static SKPath SkPath(float[][] rings)
	{
		var path = new SKPath { FillType = SKPathFillType.EvenOdd };
		foreach (var r in rings)
		{
			if (r.Length >= 6)
			{
				path.AddPoly(SkPoints(r), close: true);
			}
		}

		return path;
	}
}
