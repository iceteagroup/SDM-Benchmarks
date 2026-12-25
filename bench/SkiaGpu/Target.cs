// Copyright (c) Ice Tea Group LLC.

using System;
using System.Runtime.InteropServices;
using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// The canvas of a SkiaSharp benchmark on the GPU: an offscreen surface of a <see cref="GRContext"/> of its own, so every
/// benchmark object and every throughput worker has its own context and queue.
/// </summary>
internal sealed class SkTarget : IDisposable
{
	private static volatile bool readback;
	private readonly SkiaGpuContext gpu = new();
	private readonly SKImageInfo info;
	private readonly SKSurface surface;
	private readonly IntPtr pixels;

	public SkTarget(int width, int height)
	{
		this.info = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
		this.surface = this.gpu.CreateSurface(this.info);
		this.pixels = Marshal.AllocHGlobal(this.info.BytesSize);
	}

	/// <summary>Gets the name under which the running variant records its frame times.</summary>
	public static string FrameKey => readback ? "SkiaSharp_Readback" : "SkiaSharp";

	/// <summary>Gets the canvas.</summary>
	public SKCanvas Canvas => this.surface.Canvas;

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

	/// <summary>
	/// Ends a drawing operation, which Skia has only recorded: submits it and waits until the GPU has finished
	/// (draw-only), or, in the readback variant, copies the whole canvas into memory.
	/// </summary>
	public void Finish() => this.gpu.Finish(this.surface, this.info, readback ? this.pixels : IntPtr.Zero);

	/// <summary>Returns a copy of the pixels.</summary>
	public byte[] Pixels()
	{
		this.gpu.Finish(this.surface, this.info, this.pixels);
		var copy = new byte[this.info.BytesSize];
		Marshal.Copy(this.pixels, copy, 0, copy.Length);
		return copy;
	}

	/// <summary>Saves the pixels as PNG.</summary>
	public void Save(string path)
	{
		this.gpu.Finish(this.surface, this.info, this.pixels);
		using var pixmap = new SKPixmap(this.info, this.pixels, this.info.RowBytes);
		using var data = pixmap.Encode(SKEncodedImageFormat.Png, 100);
		System.IO.File.WriteAllBytes(path, data!.ToArray());
	}

	public void Dispose()
	{
		this.surface.Dispose();
		this.gpu.Dispose();
		Marshal.FreeHGlobal(this.pixels);
	}
}
