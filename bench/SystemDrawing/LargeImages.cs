// Copyright (c) Ice Tea Group LLC.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks;

/// <summary>
/// LargeImages: Rotate (7 degrees about the centre) and Enlarge (the top left quarter to the whole canvas), both
/// HighQualityBicubic, on 1080p and 4K canvases cleared to white. SDM also runs Blur (ImageEffects.GaussianBlur of the
/// canvas) and Shadow (ImageEffects.DropShadow of an ellipse); System.Drawing itself has neither.
/// </summary>
public class LargeImages : ISaveOutput
{
	private Bitmap source = null!;
	private Bitmap canvas = null!;
#if BENCH_SDM_EFFECTS
	private GraphicsPath ellipse = null!;
#endif

	/// <summary>Gets or sets the case.</summary>
#if BENCH_SDM_EFFECTS
	[Params("Rotate-1080p", "Rotate-4K", "Enlarge-1080p", "Enlarge-4K", "Blur-1080p", "Blur-4K", "Shadow-1080p", "Shadow-4K")]
#else
	[Params("Rotate-1080p", "Rotate-4K", "Enlarge-1080p", "Enlarge-4K")]
#endif
	public string Case { get; set; } = string.Empty;

	/// <summary>Scales the photo to the size of the canvas.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		var (w, h) = LargeImageCases.Size(this.Case);
		this.source = this.Photo(w, h);
		this.canvas = this.Photo(w, h);
#if BENCH_SDM_EFFECTS
		this.ellipse = new GraphicsPath();
		this.ellipse.AddEllipse(LargeImageCases.ShadowInset, LargeImageCases.ShadowInset, w - 2 * LargeImageCases.ShadowInset, h - 2 * LargeImageCases.ShadowInset);
#endif
	}

	/// <summary>Releases the bitmaps.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.source.Dispose();
		this.canvas.Dispose();
#if BENCH_SDM_EFFECTS
		this.ellipse.Dispose();
#endif
	}

	/// <summary>Runs the operation on the canvas.</summary>
	[Benchmark]
	public void SystemDrawing()
	{
		int w = this.canvas.Width, h = this.canvas.Height;
#if BENCH_SDM_EFFECTS
		if (LargeImageCases.Operation(this.Case) == "Blur")
		{
			ImageEffects.GaussianBlur(this.canvas, new Rectangle(0, 0, w, h), LargeImageCases.Sigma, BlurEdgeMode.Duplicate);
			Sd.Finish(this.canvas, null);
			return;
		}
#endif

		using var g = Graphics.FromImage(this.canvas);
		g.Clear(Color.White);
		g.InterpolationMode = InterpolationMode.HighQualityBicubic;
		switch (LargeImageCases.Operation(this.Case))
		{
			case "Rotate":
				g.TranslateTransform(w / 2f, h / 2f);
				g.RotateTransform(LargeImageCases.Angle);
				g.DrawImage(this.source, new Rectangle(-w / 2, -h / 2, w, h));
				break;
			case "Enlarge":
				g.DrawImage(this.source, new Rectangle(0, 0, w, h), 0, 0, w / 2, h / 2, GraphicsUnit.Pixel);
				break;
#if BENCH_SDM_EFFECTS
			case "Shadow":
				ImageEffects.DropShadow(g, this.ellipse, Color.Black, LargeImageCases.Sigma, new PointF(LargeImageCases.ShadowOffset, LargeImageCases.ShadowOffset));
				break;
#endif
			default:
				throw new NotSupportedException(this.Case);
		}

		Sd.Finish(this.canvas, g);
	}

#if BENCH_PROGPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void ProGPU_Readback() => Sd.WithReadback(this.SystemDrawing);
#elif BENCH_SDM_GPU
	/// <summary>The same operation with GpuMode.Full, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void SDM_Full_Readback() => Sd.WithReadback(this.SystemDrawing);
#endif

	/// <inheritdoc/>
	public void SaveOutput(string path) => this.canvas.Save(path, ImageFormat.Png);

	private Bitmap Photo(int w, int h)
	{
		var bitmap = Sd.Canvas(w, h);
		using var photo = new Bitmap(Inputs.ProcessingImage);
		using var g = Graphics.FromImage(bitmap);
		g.InterpolationMode = InterpolationMode.HighQualityBicubic;
		g.DrawImage(photo, new Rectangle(0, 0, w, h), 0, 0, photo.Width, photo.Height, GraphicsUnit.Pixel);
		Sd.Finish(bitmap, g);
		return bitmap;
	}
}
