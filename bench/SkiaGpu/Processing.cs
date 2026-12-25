// Copyright (c) Ice Tea Group LLC.

using System;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// Processing for SkiaSharp on the GPU: the operations of Comparators/ImagingBenchmarks.cs, each onto a new surface on
/// the GPU. Skia uploads the photo once and keeps the texture.
/// </summary>
public class Processing : ISaveOutput
{
	private SkiaGpuContext gpu = null!;
	private SKImage source = null!;
	private IntPtr pixels;
	private SKImageInfo last;

	/// <summary>Gets or sets the operation.</summary>
	[Params("Resize", "Crop", "Rotate", "Skew")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Decodes the photo.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.gpu = new SkiaGpuContext();
		using var b = SKBitmap.Decode(Inputs.ProcessingImage);
		this.source = SKImage.FromBitmap(b);

		// Room for the largest result (Rotate, Skew), read back.
		this.pixels = Marshal.AllocHGlobal(4 * (b.Width + b.Height) * (b.Width + b.Height));
	}

	/// <summary>Releases the photo and the device.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.source.Dispose();
		this.gpu.Dispose();
		Marshal.FreeHGlobal(this.pixels);
	}

	/// <summary>Draws the result on the GPU and waits for it.</summary>
	[Benchmark]
	public void SkiaSharp() => this.Run(IntPtr.Zero);

	/// <summary>The same operation, with the result copied into memory.</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => this.Run(this.pixels);

	/// <inheritdoc/>
	public void SaveOutput(string path)
	{
		this.Run(this.pixels);
		using var pixmap = new SKPixmap(this.last, this.pixels, this.last.RowBytes);
		using var data = pixmap.Encode(SKEncodedImageFormat.Png, 100);
		System.IO.File.WriteAllBytes(path, data!.ToArray());
	}

	private void Run(IntPtr result)
	{
		int w = this.source.Width, h = this.source.Height;
		var linear = new SKSamplingOptions(SKFilterMode.Linear);
		using var paint = new SKPaint { IsAntialias = true };
		switch (this.Case)
		{
			case "Resize":
				this.Draw(w / 4, h / 4, result, c => c.DrawImage(this.source, SKRect.Create(0, 0, w, h), SKRect.Create(0, 0, w / 4, h / 4), new SKSamplingOptions(SKCubicResampler.Mitchell), null));
				break;
			case "Crop":
				this.Draw(w / 2, h / 2, result, c => c.DrawImage(this.source, SKRect.Create(w / 4, h / 4, w / 2, h / 2), SKRect.Create(0, 0, w / 2, h / 2), SKSamplingOptions.Default, null));
				break;
			case "Rotate":
			{
				double rad = Math.PI / 4;
				int bw = (int)Math.Ceiling(w * Math.Cos(rad) + h * Math.Sin(rad)), bh = (int)Math.Ceiling(w * Math.Sin(rad) + h * Math.Cos(rad));
				this.Draw(bw, bh, result, c =>
				{
					c.Translate(bw / 2f, bh / 2f);
					c.RotateDegrees(45);
					c.DrawImage(this.source, -w / 2f, -h / 2f, linear, paint);
				});
				break;
			}

			default:
			{
				float sx = MathF.Tan(20 * MathF.PI / 180), sy = MathF.Tan(10 * MathF.PI / 180);
				this.Draw((int)Math.Ceiling(w + h * sx), (int)Math.Ceiling(h + w * sy), result, c =>
				{
					c.SetMatrix(new SKMatrix(1, sx, 0, sy, 1, 0, 0, 0, 1));
					c.DrawImage(this.source, 0, 0, linear, paint);
				});
				break;
			}
		}
	}

	private void Draw(int width, int height, IntPtr result, Action<SKCanvas> draw)
	{
		this.last = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
		using var surface = this.gpu.CreateSurface(this.last);
		surface.Canvas.Clear(SKColors.Transparent);
		draw(surface.Canvas);
		this.gpu.Finish(surface, this.last, result);
	}
}
