// Copyright (c) Ice Tea Group LLC.

using System;
using BenchmarkDotNet.Attributes;
using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// LargeImages for SkiaSharp (same cases as the System.Drawing suite): Rotate and Enlarge with the Mitchell cubic
/// filter, Blur as a blur image filter over the source image (clamped edges), Shadow as a drop-shadow image filter.
/// </summary>
public class LargeImages : CmpCanvasBenchmark
{
	private readonly SKSamplingOptions cubic = new(SKCubicResampler.Mitchell);
	private readonly SKPaint antialiased = new() { IsAntialias = true };
	private SKImage source = null!;
	private SKPaint blur = null!;
	private SKPaint shadow = null!;

	/// <summary>Gets or sets the case.</summary>
	[Params("Rotate-1080p", "Rotate-4K", "Enlarge-1080p", "Enlarge-4K", "Blur-1080p", "Blur-4K", "Shadow-1080p", "Shadow-4K")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Scales the photo to the size of the canvas.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var (w, h) = LargeImageCases.Size(this.Case);
		this.CreateCanvas(w, h);
		using var photo = SKBitmap.Decode(Inputs.ProcessingImage);
		using var scaled = photo.Resize(new SKImageInfo(w, h), this.cubic);
		this.source = SKImage.FromBitmap(scaled);
		this.blur = new SKPaint { ImageFilter = SKImageFilter.CreateBlur(LargeImageCases.Sigma, LargeImageCases.Sigma, SKShaderTileMode.Clamp) };
		this.shadow = new SKPaint { IsAntialias = true, ImageFilter = SKImageFilter.CreateDropShadowOnly(LargeImageCases.ShadowOffset, LargeImageCases.ShadowOffset, LargeImageCases.Sigma, LargeImageCases.Sigma, SKColors.Black) };
	}

	/// <inheritdoc/>
	public override void GlobalCleanup()
	{
		this.source?.Dispose();
		this.blur?.Dispose();
		this.shadow?.Dispose();
		base.GlobalCleanup();
	}

	/// <summary>Runs the operation on the canvas.</summary>
	[Benchmark]
	public void SkiaSharp()
	{
		int w = this.source.Width, h = this.source.Height;
		var c = this.BeginSkia();
		switch (LargeImageCases.Operation(this.Case))
		{
			case "Rotate":
				c.Save();
				c.Translate(w / 2f, h / 2f);
				c.RotateDegrees(LargeImageCases.Angle);
				c.DrawImage(this.source, -w / 2f, -h / 2f, this.cubic, this.antialiased);
				c.Restore();
				break;
			case "Enlarge":
				c.DrawImage(this.source, SKRect.Create(0, 0, w / 2, h / 2), SKRect.Create(0, 0, w, h), this.cubic, null);
				break;
			case "Blur":
				c.DrawImage(this.source, 0, 0, SKSamplingOptions.Default, this.blur);
				break;
			case "Shadow":
				c.DrawOval(SKRect.Create(LargeImageCases.ShadowInset, LargeImageCases.ShadowInset, w - 2 * LargeImageCases.ShadowInset, h - 2 * LargeImageCases.ShadowInset), this.shadow);
				break;
			default:
				throw new NotSupportedException(this.Case);
		}

		this.Finish();
	}

#if BENCH_SKIA_GPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="SkTarget"/>).</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => SkTarget.WithReadback(() => this.SkiaSharp());
#endif
}
