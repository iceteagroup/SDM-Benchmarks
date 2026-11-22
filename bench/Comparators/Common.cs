// Copyright (c) Ice Tea Group LLC.

using System;
using ImageMagick;
using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// Process-wide set-up of the comparator runner: every library is made single-threaded where it has a setting.
/// </summary>
public static class Setup
{
	/// <summary>
	/// NetVips: concurrency 1, operation cache off. Magick.NET: one thread. SkiaSharp and MagicScaler draw on the
	/// calling thread.
	/// </summary>
	public static void SingleThreaded()
	{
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
