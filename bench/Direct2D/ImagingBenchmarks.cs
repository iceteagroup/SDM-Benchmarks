// Copyright (c) Ice Tea Group LLC.

using System;
using System.IO;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using Vortice.WIC;
using WicPixelFormat = Vortice.WIC.PixelFormat;

namespace DrawingBenchmarks;

/// <summary>
/// LoadResizeSave with Windows Imaging Component (the codecs and scaler Direct2D uses; no GPU involved): for each
/// photo of the set, WIC decoder, IWICBitmapScaler to fit inside 150x150 with HighQualityCubic, JPEG encoder at
/// quality 75 into memory, no metadata.
/// </summary>
public class LoadResizeSave : ISaveOutput
{
	private string[] files = Array.Empty<string>();
	private readonly MemoryStream output = new();
	private IWICImagingFactory wic = null!;

	/// <summary>Loads the file list and creates the WIC factory.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.files = Inputs.LoadResizeSaveFiles;
		this.wic = new IWICImagingFactory();
	}

	/// <summary>Releases the factory.</summary>
	[GlobalCleanup]
	public void GlobalCleanup() => this.wic.Dispose();

	/// <summary>WIC decode, WIC scaler (HighQualityCubic), WIC JPEG encode q75.</summary>
	[Benchmark]
	public long WIC()
	{
		long total = 0;
		foreach (string file in this.files)
		{
			this.output.SetLength(0);
			WicOps.LoadResizeSave(this.wic, file, this.output);
			total += this.output.Length;
		}

		return total;
	}

	/// <inheritdoc/>
	public void SaveOutput(string path) => File.WriteAllBytes(Path.ChangeExtension(path, ".jpg"), this.output.ToArray());
}

/// <summary>
/// JPEG encode with WIC: each test image is decoded once (converted to 24bpp BGR, as GDI+ decodes it), then encoded at
/// quality 75, 90 and 100 (WIC's default 4:2:0 subsampling).
/// </summary>
public class JpegEncode
{
	private IWICImagingFactory wic = null!;
	private IWICBitmap source = null!;
	private readonly MemoryStream output = new();

	/// <summary>Gets or sets the test image.</summary>
	[Params("large.jpg", "small-444.jpg", "mid-420-exif.jpg", "large-badrst-progressive.jpg", "adobergb-icc.jpg", "cmyk.jpg", "ycck.jpg")]
	public string Image { get; set; } = string.Empty;

	/// <summary>Gets or sets the quality.</summary>
	[Params(75, 90, 100)]
	public int Quality { get; set; }

	/// <summary>Decodes the image into a WIC bitmap in memory.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.wic = new IWICImagingFactory();
		using var decoder = this.wic.CreateDecoderFromFileName(Inputs.Jpeg(this.Image), FileAccess.Read, DecodeOptions.CacheOnDemand);
		using var frame = decoder.GetFrame(0);
		using var converter = this.wic.CreateFormatConverter();
		converter.Initialize(frame, WicPixelFormat.Format24bppBGR).CheckError();
		this.source = this.wic.CreateBitmapFromSource(converter, BitmapCreateCacheOption.CacheOnLoad);
	}

	/// <summary>Releases the image.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.source.Dispose();
		this.wic.Dispose();
	}

	/// <summary>WIC JPEG encoder at the given quality.</summary>
	[Benchmark]
	public long WIC()
	{
		this.output.SetLength(0);
		Wic.SaveJpeg(this.wic, this.source, this.output, this.Quality);
		return this.output.Length;
	}
}

/// <summary>
/// JPEG decode aggregate with WIC: decodes the five images from memory (WIC decoder on a memory stream, CopyPixels of
/// the whole frame in its native format into a native buffer, which forces the full decode).
/// </summary>
public class JpegDecode
{
	private byte[][] data = Array.Empty<byte[]>();
	private IWICImagingFactory wic = null!;

	/// <summary>Reads the files into memory.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.data = Array.ConvertAll(Inputs.DecodeImages, n => File.ReadAllBytes(Inputs.Jpeg(n)));
		this.wic = new IWICImagingFactory();
	}

	/// <summary>Releases the factory.</summary>
	[GlobalCleanup]
	public void GlobalCleanup() => this.wic.Dispose();

	/// <summary>WIC decode of every image.</summary>
	[Benchmark]
	public int WIC()
	{
		int pixels = 0;
		foreach (byte[] d in this.data)
		{
			pixels += WicOps.Decode(this.wic, d);
		}

		return pixels;
	}
}

/// <summary>
/// The WIC operations shared by the time suites, the throughput suite and the memory suite.
/// </summary>
internal static class WicOps
{
	/// <summary>Decode, scale to fit inside 150x150 (HighQualityCubic), encode JPEG q75 into <paramref name="output"/>.</summary>
	public static void LoadResizeSave(IWICImagingFactory wic, string file, Stream output)
	{
		using var decoder = wic.CreateDecoderFromFileName(file, FileAccess.Read, DecodeOptions.CacheOnDemand);
		using var frame = decoder.GetFrame(0);
		var size = frame.Size;
		var (w, h) = Inputs.FitInside(size.Width, size.Height);
		using var scaler = wic.CreateBitmapScaler();
		scaler.Initialize(frame, (uint)w, (uint)h, BitmapInterpolationMode.HighQualityCubic);
		Wic.SaveJpeg(wic, scaler, output, 75);
	}

	/// <summary>Full decode of a JPEG in memory into a native buffer; returns the pixel count.</summary>
	public static unsafe int Decode(IWICImagingFactory wic, byte[] jpeg)
	{
		using var stream = new MemoryStream(jpeg, writable: false);
		using var decoder = wic.CreateDecoderFromStream(stream, DecodeOptions.CacheOnDemand);
		using var frame = decoder.GetFrame(0);
		var size = frame.Size;
		uint stride = WicPixelFormat.GetStride(frame.PixelFormat, (uint)size.Width);
		uint bytes = stride * (uint)size.Height;
		void* buffer = NativeMemory.Alloc(bytes);
		try
		{
			frame.CopyPixels(stride, bytes, (IntPtr)buffer);
		}
		finally
		{
			NativeMemory.Free(buffer);
		}

		return size.Width * size.Height;
	}
}
