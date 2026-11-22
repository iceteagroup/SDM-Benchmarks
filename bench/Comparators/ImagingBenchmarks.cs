// Copyright (c) Ice Tea Group LLC.

using System;
using System.IO;
using BenchmarkDotNet.Attributes;
using ImageMagick;
using PhotoSauce.MagicScaler;
using SkiaSharp;
using Vips = NetVips;

namespace DrawingBenchmarks;

/// <summary>
/// LoadResizeSave (after PhotoSauce's MemoryStress) for the comparators: load each photo, fit it inside 150x150
/// with bicubic-class resampling, save JPEG quality 75 to memory. Variants with "TargetSize"/"SizeHint" (and the
/// NetVips thumbnail and MagicScaler, which always do it) decode at a reduced size (JPEG DCT scaling) first.
/// </summary>
public class LoadResizeSave
{
	private string[] files = Array.Empty<string>();
	private readonly MemoryStream output = new();

	/// <summary>Loads the file list and registers the MagicScaler JPEG codec (libjpeg-turbo) off Windows.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.files = Inputs.LoadResizeSaveFiles;
#if !BENCH_ANDROID
		MagicScalerSetup.Configure();
#endif
	}

	/// <summary>SkiaSharp: SKBitmap.Decode, Resize (Mitchell cubic), encode q75.</summary>
	[Benchmark]
	public long SkiaSharp()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			using var bitmap = SKBitmap.Decode(file);
			var (w, h) = Inputs.FitInside(bitmap.Width, bitmap.Height);
			using var resized = bitmap.Resize(new SKImageInfo(w, h), new SKSamplingOptions(SKCubicResampler.Mitchell));
			total += this.SaveSkia(resized);
		}

		return total;
	}

	/// <summary>SkiaSharp: SKCodec decode at the closest supported reduced scale, then Resize and encode.</summary>
	[Benchmark]
	public long SkiaSharp_TargetSize()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			using var codec = SKCodec.Create(file);
			var full = codec.Info;
			var (w, h) = Inputs.FitInside(full.Width, full.Height);
			var scaled = codec.GetScaledDimensions((float)w / full.Width);
			if (scaled.Width < w || scaled.Height < h)
			{
				scaled = new SKSizeI(full.Width, full.Height);
			}

			var info = new SKImageInfo(scaled.Width, scaled.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
			using var bitmap = new SKBitmap(info);
			codec.GetPixels(info, bitmap.GetPixels());
			using var resized = bitmap.Resize(new SKImageInfo(w, h), new SKSamplingOptions(SKCubicResampler.Mitchell));
			total += this.SaveSkia(resized);
		}

		return total;
	}

	/// <summary>Magick.NET: full decode, Resize with the Catmull-Rom (bicubic) filter, JPEG q75.</summary>
	[Benchmark]
	public long Magick()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			using var image = new MagickImage(file);
			total += this.SaveMagick(image);
		}

		return total;
	}

	/// <summary>Magick.NET: jpeg:size read hint (reduced decode), then Resize and save.</summary>
	[Benchmark]
	public long Magick_SizeHint()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			var settings = new MagickReadSettings();
			settings.SetDefine(MagickFormat.Jpeg, "size", "150x150");
			using var image = new MagickImage(file, settings);
			total += this.SaveMagick(image);
		}

		return total;
	}

	/// <summary>NetVips: Image.Thumbnail (shrink-on-load), JPEG q75.</summary>
	[Benchmark]
	public long NetVips()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			using var thumb = Vips.Image.Thumbnail(file, 150, height: 150);
			total += thumb.JpegsaveBuffer(q: 75, keep: Vips.Enums.ForeignKeep.None).Length;
		}

		return total;
	}

	/// <summary>NetVips: full sequential decode, Resize (cubic kernel), JPEG q75.</summary>
	[Benchmark]
	public long NetVips_FullDecode()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			using var image = Vips.Image.NewFromFile(file, access: Vips.Enums.Access.Sequential);
			var (w, _) = Inputs.FitInside(image.Width, image.Height);
			using var resized = image.Resize((double)w / image.Width, kernel: Vips.Enums.Kernel.Cubic);
			total += resized.JpegsaveBuffer(q: 75, keep: Vips.Enums.ForeignKeep.None).Length;
		}

		return total;
	}

	/// <summary>MagicScaler: ProcessImage fitting 150x150 (it always decodes at a reduced size when it can), q75.</summary>
	[Benchmark]
	public long MagicScaler()
	{
		long total = 0;
		var settings = new ProcessImageSettings
		{
			Width = 150,
			Height = 150,
			ResizeMode = CropScaleMode.Max,
			EncoderOptions = new JpegEncoderOptions(75, ChromaSubsampleMode.Subsample420, false),
		};
		settings.TrySetEncoderFormat(ImageMimeTypes.Jpeg);
		foreach (string file in this.files)
		{
			this.output.SetLength(0);
			MagicImageProcessor.ProcessImage(file, this.output, settings);
			total += this.output.Length;
		}

		return total;
	}

	private long SaveSkia(SKBitmap bitmap)
	{
		this.output.SetLength(0);
		using var pixmap = bitmap.PeekPixels();
		pixmap.Encode(this.output, new SKJpegEncoderOptions(75, SKJpegEncoderDownsample.Downsample420, SKJpegEncoderAlphaOption.Ignore));
		return this.output.Length;
	}

	private long SaveMagick(MagickImage image)
	{
		var (w, h) = Inputs.FitInside((int)image.Width, (int)image.Height);
		image.FilterType = FilterType.Catrom;
		image.Resize((uint)w, (uint)h);
		image.Strip();
		image.Quality = 75;
		this.output.SetLength(0);
		image.Write(this.output, MagickFormat.Jpeg);
		return this.output.Length;
	}
}

/// <summary>
/// Registers MagicScaler's libjpeg-turbo codec plug-in where Windows Imaging Component is not available.
/// </summary>
internal static class MagicScalerSetup
{
	private static bool done;

	/// <summary>Configures the codecs once.</summary>
	public static void Configure()
	{
		if (done)
		{
			return;
		}

		done = true;
		if (!OperatingSystem.IsWindows())
		{
			CodecManager.Configure(codecs => PhotoSauce.NativeCodecs.Libjpeg.CodecCollectionExtensions.UseLibjpeg(codecs));
		}
	}
}

/// <summary>
/// JPEG encode for the comparators: each image decoded once, encoded at quality 75/90/100 with 4:2:0 subsampling.
/// </summary>
public class JpegEncode
{
	private SKBitmap skBitmap = null!;
	private SKJpegEncoderOptions skOptions;
	private readonly MemoryStream output = new();

	/// <summary>Gets or sets the test image.</summary>
	[Params("large.jpg", "small-444.jpg", "mid-420-exif.jpg", "large-badrst-progressive.jpg", "adobergb-icc.jpg", "cmyk.jpg", "ycck.jpg")]
	public string Image { get; set; } = string.Empty;

	/// <summary>Gets or sets the quality.</summary>
	[Params(75, 90, 100)]
	public int Quality { get; set; }

	/// <summary>Decodes the image.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		string file = Inputs.Jpeg(this.Image);
		this.skBitmap = SKBitmap.Decode(file);
		this.skOptions = new SKJpegEncoderOptions(this.Quality, SKJpegEncoderDownsample.Downsample420, SKJpegEncoderAlphaOption.Ignore);
	}

	/// <summary>Releases the image.</summary>
	[GlobalCleanup]
	public void GlobalCleanup() => this.skBitmap.Dispose();

	/// <summary>SkiaSharp SKPixmap.Encode, 4:2:0.</summary>
	[Benchmark]
	public long SkiaSharp()
	{
		this.output.SetLength(0);
		using var pixmap = this.skBitmap.PeekPixels();
		pixmap.Encode(this.output, this.skOptions);
		return this.output.Length;
	}
}

/// <summary>
/// JPEG decode aggregate for the comparators: the same five images, decoded from memory.
/// </summary>
public class JpegDecode
{
	private byte[][] data = Array.Empty<byte[]>();

	/// <summary>Reads the files into memory.</summary>
	[GlobalSetup]
	public void GlobalSetup() => this.data = Array.ConvertAll(Inputs.DecodeImages, n => File.ReadAllBytes(Inputs.Jpeg(n)));

	/// <summary>SkiaSharp SKBitmap.Decode.</summary>
	[Benchmark]
	public int SkiaSharp()
	{
		int pixels = 0;
		foreach (byte[] d in this.data)
		{
			using var bitmap = SKBitmap.Decode(d);
			pixels += bitmap.Width * bitmap.Height;
		}

		return pixels;
	}
}

/// <summary>
/// Processing for the comparators on the same 2048x1365 photo: Resize (512x341, bicubic-class), Crop (centre
/// 1024x683), Rotate (45°, bilinear where selectable) and Skew (20°/10°). Every operation produces a new image.
/// </summary>
public class Processing
{
	private SKImage skImage = null!;
	private MagickImage magick = null!;
	private Vips.Image vips = null!;

	/// <summary>Gets or sets the operation.</summary>
	[Params("Resize", "Crop", "Rotate", "Skew")]
	public string Case { get; set; } = string.Empty;

	/// <summary>Decodes the photo with every library.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		string file = Inputs.ProcessingImage;
		using (var b = SKBitmap.Decode(file))
		{
			this.skImage = SKImage.FromBitmap(b);
		}

#if !BENCH_ANDROID
		// Android: no Magick.NET or libvips native library (only the SkiaSharp methods run there).
		this.magick = new MagickImage(file);
		using var v = Vips.Image.NewFromFile(file);
		this.vips = v.CopyMemory();
#endif
	}

	/// <summary>Releases the images.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.skImage.Dispose();
		this.magick?.Dispose();
		this.vips?.Dispose();
	}

	/// <summary>SkiaSharp: draw onto a new surface with a transform or an image filter.</summary>
	[Benchmark]
	public int SkiaSharp()
	{
		int w = this.skImage.Width, h = this.skImage.Height;
		var linear = new SKSamplingOptions(SKFilterMode.Linear);
		switch (this.Case)
		{
			case "Resize":
			{
				using var dst = new SKBitmap(w / 4, h / 4);
				this.skImage.ScalePixels(dst.PeekPixels(), new SKSamplingOptions(SKCubicResampler.Mitchell));
				return dst.Width;
			}

			case "Crop":
			{
				using var dst = new SKBitmap(w / 2, h / 2);
				using var canvas = new SKCanvas(dst);
				canvas.DrawImage(this.skImage, SKRect.Create(w / 4, h / 4, w / 2, h / 2), SKRect.Create(0, 0, w / 2, h / 2), SKSamplingOptions.Default, null);
				return dst.Width;
			}

			case "Rotate":
			{
				double rad = Math.PI / 4;
				int bw = (int)Math.Ceiling(w * Math.Cos(rad) + h * Math.Sin(rad)), bh = (int)Math.Ceiling(w * Math.Sin(rad) + h * Math.Cos(rad));
				using var dst = new SKBitmap(bw, bh);
				using var canvas = new SKCanvas(dst);
				canvas.Clear(SKColors.Transparent);
				canvas.Translate(bw / 2f, bh / 2f);
				canvas.RotateDegrees(45);
				using var paint = new SKPaint { IsAntialias = true };
				canvas.DrawImage(this.skImage, -w / 2f, -h / 2f, linear, paint);
				return dst.Width;
			}

			default:
			{
				float sx = MathF.Tan(20 * MathF.PI / 180), sy = MathF.Tan(10 * MathF.PI / 180);
				int bw = (int)Math.Ceiling(w + h * sx), bh = (int)Math.Ceiling(h + w * sy);
				using var dst = new SKBitmap(bw, bh);
				using var canvas = new SKCanvas(dst);
				canvas.Clear(SKColors.Transparent);
				canvas.SetMatrix(new SKMatrix(1, sx, 0, sy, 1, 0, 0, 0, 1));
				using var paint = new SKPaint { IsAntialias = true };
				canvas.DrawImage(this.skImage, 0, 0, linear, paint);
				return dst.Width;
			}

		}
	}

	/// <summary>Magick.NET on a clone.</summary>
	[Benchmark]
	public int Magick()
	{
		using var m = (MagickImage)this.magick.Clone();
		uint w = m.Width, h = m.Height;
		switch (this.Case)
		{
			case "Resize": m.FilterType = FilterType.Catrom; m.Resize(w / 4, h / 4); break;
			case "Crop": m.Crop(new MagickGeometry((int)w / 4, (int)h / 4, w / 2, h / 2)); break;
			case "Rotate": m.Rotate(45); break;
			default: m.Shear(20, 10); break;
		}

		return (int)m.Width;
	}

	/// <summary>NetVips, evaluated into memory.</summary>
	[Benchmark]
	public int NetVips()
	{
		int w = this.vips.Width, h = this.vips.Height;
		using Vips.Image r = this.Case switch
		{
			"Resize" => this.vips.Resize(0.25, kernel: Vips.Enums.Kernel.Cubic),
			"Crop" => this.vips.Crop(w / 4, h / 4, w / 2, h / 2),
			"Rotate" => this.vips.Rotate(45),
			_ => this.vips.Affine(new double[] { 1, Math.Tan(20 * Math.PI / 180), Math.Tan(10 * Math.PI / 180), 1 }),
		};
		using var m = r.CopyMemory();
		return m.Width;
	}
}

/// <summary>
/// Base of the filter suites (comparators only: System.Drawing has no blur or edge-detection API): the 2048x1365
/// photo decoded by every library.
/// </summary>
public abstract class FilterBenchmark
{
	/// <summary>Gets the Skia image.</summary>
	protected SKImage SkImage { get; private set; } = null!;

	/// <summary>Gets the Magick image.</summary>
	protected MagickImage MagickImage { get; private set; } = null!;

	/// <summary>Gets the NetVips image (in memory).</summary>
	protected Vips.Image VipsImage { get; private set; } = null!;

	/// <summary>Decodes the photo with every library.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		string file = Inputs.ProcessingImage;
		using (var b = SKBitmap.Decode(file))
		{
			this.SkImage = SKImage.FromBitmap(b);
		}

#if !BENCH_ANDROID
		// Android: no Magick.NET or libvips native library (only the SkiaSharp methods run there).
		this.MagickImage = new MagickImage(file);
		using var v = Vips.Image.NewFromFile(file);
		this.VipsImage = v.CopyMemory();
#endif
	}

	/// <summary>Releases the images.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.SkImage.Dispose();
		this.MagickImage?.Dispose();
		this.VipsImage?.Dispose();
	}
}

/// <summary>
/// GaussianBlur, sigma 3, on the 2048x1365 photo (comparators only).
/// </summary>
public class GaussianBlur : FilterBenchmark
{
	/// <summary>SkiaSharp blur image filter (sigma 3).</summary>
	[Benchmark]
	public int SkiaSharp()
	{
		using var dst = new SKBitmap(this.SkImage.Width, this.SkImage.Height);
		using var canvas = new SKCanvas(dst);
		using var filter = SKImageFilter.CreateBlur(3, 3);
		using var paint = new SKPaint { ImageFilter = filter };
		canvas.DrawImage(this.SkImage, 0, 0, SKSamplingOptions.Default, paint);
		return dst.Width;
	}

	/// <summary>Magick.NET GaussianBlur(radius auto, sigma 3).</summary>
	[Benchmark]
	public int Magick()
	{
		using var m = (MagickImage)this.MagickImage.Clone();
		m.GaussianBlur(0, 3);
		return (int)m.Width;
	}

	/// <summary>NetVips Gaussblur(3).</summary>
	[Benchmark]
	public int NetVips()
	{
		using var r = this.VipsImage.Gaussblur(3);
		using var m = r.CopyMemory();
		return m.Width;
	}
}

/// <summary>
/// DetectEdges on the 2048x1365 photo (comparators only; each library's default edge operator: Magick.NET Edge(1),
/// NetVips Sobel()). SkiaSharp has no edge detector (a 3x3 matrix-convolution image filter takes about 8 s on the
/// CPU and is left out).
/// </summary>
public class DetectEdges : FilterBenchmark
{
	/// <summary>Magick.NET Edge(1).</summary>
	[Benchmark]
	public int Magick()
	{
		using var m = (MagickImage)this.MagickImage.Clone();
		m.Edge(1);
		return (int)m.Width;
	}

	/// <summary>NetVips Sobel().</summary>
	[Benchmark]
	public int NetVips()
	{
		using var r = this.VipsImage.Sobel();
		using var m = r.CopyMemory();
		return m.Width;
	}
}
