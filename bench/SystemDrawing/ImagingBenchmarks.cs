// Copyright (c) Ice Tea Group LLC.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks;

/// <summary>
/// LoadResizeSave (after PhotoSauce's MemoryStress): for each photo of the set, load it, resize it to fit inside
/// 150x150 with high-quality bicubic resampling and save it as JPEG quality 75. Single-threaded; output to memory.
/// </summary>
public class LoadResizeSave : ISaveOutput
{
	private string[] files = Array.Empty<string>();
	private readonly MemoryStream output = new();

	/// <summary>Loads the file list.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.files = Inputs.LoadResizeSaveFiles;
	}

	/// <summary>Full decode, then DrawImage with HighQualityBicubic into the thumbnail, then JPEG q75.</summary>
	[Benchmark]
	public long SystemDrawing()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			using var source = new Bitmap(file);
			var (w, h) = Inputs.FitInside(source.Width, source.Height);
			using var thumb = new Bitmap(w, h, PixelFormat.Format24bppRgb);
			using (var g = Graphics.FromImage(thumb))
			using (var attributes = new ImageAttributes())
			{
				g.InterpolationMode = InterpolationMode.HighQualityBicubic;
				g.PixelOffsetMode = PixelOffsetMode.HighQuality;
				g.CompositingMode = CompositingMode.SourceCopy;
				g.CompositingQuality = CompositingQuality.HighQuality;
				attributes.SetWrapMode(WrapMode.TileFlipXY);
				g.DrawImage(source, new Rectangle(0, 0, w, h), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
			}

			this.output.SetLength(0);
			Sd.SaveJpeg(thumb, this.output, 75);
			total += this.output.Length;
		}

		return total;
	}

	/// <inheritdoc/>
	public void SaveOutput(string path) => File.WriteAllBytes(Path.ChangeExtension(path, ".jpg"), this.output.ToArray());
}

/// <summary>
/// JPEG encode: each test image is decoded once, then encoded at quality 75, 90 and 100 (4:2:0 subsampling, the
/// System.Drawing default).
/// </summary>
public class JpegEncode
{
	private Bitmap source = null!;
	private readonly MemoryStream output = new();

	/// <summary>Gets or sets the test image.</summary>
	[Params("large.jpg", "small-444.jpg", "mid-420-exif.jpg", "large-badrst-progressive.jpg", "adobergb-icc.jpg", "cmyk.jpg", "ycck.jpg")]
	public string Image { get; set; } = string.Empty;

	/// <summary>Gets or sets the quality (75 only for SDM 4.2, which cannot set one; see <see cref="Sd.SaveJpeg"/>).</summary>
#if BENCH_ENCODER_PARAMETERS
	[Params(75, 90, 100)]
#else
	[Params(75)]
#endif
	public int Quality { get; set; }

	/// <summary>Decodes the image.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.source = new Bitmap(Inputs.Jpeg(this.Image));
		Sd.Touch(this.source);
	}

	/// <summary>Releases the image.</summary>
	[GlobalCleanup]
	public void GlobalCleanup() => this.source.Dispose();

	/// <summary>Image.Save with the JPEG encoder and a quality parameter (see <see cref="Sd.SaveJpeg"/>).</summary>
	[Benchmark]
	public long SystemDrawing()
	{
		this.output.SetLength(0);
		Sd.SaveJpeg(this.source, this.output, this.Quality);
		return this.output.Length;
	}
}

/// <summary>
/// JPEG decode aggregate: decodes five images (small monochrome, mid 4:2:0 with EXIF, small 4:4:4, mid progressive
/// 4:2:0, huge 4:2:0 with EXIF) from memory.
/// </summary>
public class JpegDecode
{
	private byte[][] data = Array.Empty<byte[]>();

	/// <summary>Reads the files into memory.</summary>
	[GlobalSetup]
	public void GlobalSetup() => this.data = Array.ConvertAll(Inputs.DecodeImages, n => File.ReadAllBytes(Inputs.Jpeg(n)));

	/// <summary>new Bitmap(stream), forcing the full decode with LockBits in the native format.</summary>
	[Benchmark]
	public int SystemDrawing()
	{
		int pixels = 0;
		foreach (byte[] d in this.data)
		{
			using var ms = new MemoryStream(d, writable: false);
			using var b = new Bitmap(ms);
			Sd.Touch(b);
			pixels += b.Width * b.Height;
		}

		return pixels;
	}
}

/// <summary>
/// Processing on a 2048x1365 photo: Resize (to 512x341, HighQualityBicubic), Crop (centre 1024x683), Rotate (45°,
/// bilinear, onto the bounding box) and Skew (20° x, 10° y, bilinear). GaussianBlur and DetectEdges have no
/// System.Drawing API and are separate comparator-only suites.
/// </summary>
public class Processing : ISaveOutput
{
	private Bitmap source = null!;
	private Bitmap? last;

	/// <summary>Gets or sets the operation.</summary>
	[Params("Resize", "Crop", "Rotate", "Skew")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Decodes the photo.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.source = new Bitmap(Inputs.ProcessingImage);
		Sd.Touch(this.source);
	}

	/// <summary>Releases the photo.</summary>
	[GlobalCleanup]
	public void GlobalCleanup() => this.source.Dispose();

	/// <summary>Runs the operation; the result is a new bitmap.</summary>
	[Benchmark]
	public Bitmap SystemDrawing()
	{
		this.last?.Dispose();
		int w = this.source.Width, h = this.source.Height;
		switch (this.Case)
		{
			case "Resize":
			{
				var dst = new Bitmap(w / 4, h / 4, PixelFormat.Format32bppPArgb);
				using var g = Graphics.FromImage(dst);
				g.InterpolationMode = InterpolationMode.HighQualityBicubic;
				g.PixelOffsetMode = PixelOffsetMode.HighQuality;
				g.CompositingMode = CompositingMode.SourceCopy;
				g.DrawImage(this.source, new Rectangle(0, 0, dst.Width, dst.Height), 0, 0, w, h, GraphicsUnit.Pixel);
				Sd.Finish(dst, g);
				return this.last = dst;
			}

			case "Crop":
				this.last = this.source.Clone(new Rectangle(w / 4, h / 4, w / 2, h / 2), this.source.PixelFormat);
				Sd.Finish(this.last, null);
				return this.last;

			case "Rotate":
			{
				double r = Math.PI / 4;
				int bw = (int)Math.Ceiling(w * Math.Cos(r) + h * Math.Sin(r)), bh = (int)Math.Ceiling(w * Math.Sin(r) + h * Math.Cos(r));
				var dst = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb);
				using var g = Graphics.FromImage(dst);
				g.InterpolationMode = InterpolationMode.Bilinear;
				g.TranslateTransform(bw / 2f, bh / 2f);
				g.RotateTransform(45);
				g.DrawImage(this.source, -w / 2f, -h / 2f, w, h);
				Sd.Finish(dst, g);
				return this.last = dst;
			}

			default:
			{
				float sx = MathF.Tan(20 * MathF.PI / 180), sy = MathF.Tan(10 * MathF.PI / 180);
				int bw = (int)Math.Ceiling(w + h * sx), bh = (int)Math.Ceiling(h + w * sy);
				var dst = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb);
				using var g = Graphics.FromImage(dst);
				g.InterpolationMode = InterpolationMode.Bilinear;
				g.Transform = new Matrix(1, sy, sx, 1, 0, 0);
				g.DrawImage(this.source, 0, 0, w, h);
				Sd.Finish(dst, g);
				return this.last = dst;
			}
		}
	}

#if BENCH_PROGPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void ProGPU_Readback() => Sd.WithReadback(() => this.SystemDrawing());
#elif BENCH_SDM_GPU
	/// <summary>The same operation with GpuMode.Full, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void SDM_Full_Readback() => Sd.WithReadback(() => this.SystemDrawing());
#endif

	/// <inheritdoc/>
	public void SaveOutput(string path) => this.last?.Save(path, ImageFormat.Png);
}
