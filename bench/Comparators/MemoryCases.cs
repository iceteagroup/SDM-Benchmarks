// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ImageMagick;
using PhotoSauce.MagicScaler;
using SkiaSharp;
using Vips = NetVips;

namespace DrawingBenchmarks;

/// <summary>
/// The memory suite's cases for the comparators, the same workloads as <c>SystemDrawing/MemoryCases.cs</c>: every
/// operation is one server request that creates, uses and disposes its own images. Each case runs in its own process.
/// </summary>
public static class MemoryCases
{
	private static readonly Lazy<string[]> Photos = new(() => Directory.GetFiles(System.IO.Path.Combine(Inputs.Root, "lrs"), "*.jpg").OrderBy(f => f, StringComparer.Ordinal).ToArray());
	private static readonly Lazy<byte[]> LargeJpeg = new(() => File.ReadAllBytes(Inputs.Jpeg("large.jpg")));
	private static readonly Lazy<MapScene> Map = new(Inputs.LoadMap);
	private static readonly Lazy<byte[]> Svg = new(() => File.ReadAllBytes(System.IO.Path.Combine(AppContext.BaseDirectory, "4-stress.svg")));

	/// <summary>Returns the cases of this runner.</summary>
	/// <returns>The cases.</returns>
	public static IReadOnlyList<MemoryCase> All()
	{
		var cases = new List<MemoryCase>();
		cases.Add(new("SkiaSharp", "LoadResizeSave", () => new SkLoadResizeSave(), 16, "SKBitmap.Decode(file), Resize (Mitchell), JPEG q75"));
		cases.Add(new("SkiaSharp", "JpegDecode", () => new SkDecode(), 6, "SKBitmap.Decode(bytes) of large.jpg"));
		cases.Add(new("SkiaSharp", "DrawText", () => new SkText(), 40, "new 800x600 SKBitmap + SKCanvas, 26 lines of DrawText"));
		cases.Add(new("SkiaSharp", "MapRender", () => new SkMap(), 8, "new 2000x1500 SKBitmap + SKCanvas, paths filled and stroked"));
		cases.Add(new("Magick", "LoadResizeSave", () => new MagickLoadResizeSave(), 16, "new MagickImage(file), Resize (Catrom), Strip, JPEG q75; one thread"));
		cases.Add(new("Magick", "JpegDecode", () => new MagickDecode(), 6, "new MagickImage(bytes) of large.jpg (Q8)"));
		cases.Add(new("Magick", "SvgRender", () => new MagickSvg(), 3, "new MagickImage(svg bytes, format Svg): rasterized by Magick.NET's built-in SVG support"));
		cases.Add(new("NetVips", "LoadResizeSave", () => new VipsLoadResizeSave(), 16, "Image.Thumbnail(file, 150) (shrink-on-load: a reduced decode), JpegsaveBuffer q75; concurrency 1, no operation cache"));
		cases.Add(new("NetVips", "JpegDecode", () => new VipsDecode(), 6, "Image.NewFromBuffer(large.jpg).CopyMemory() (full decode into memory)"));
		cases.Add(new("NetVips", "SvgRender", () => new VipsSvg(), 3, "Image.NewFromBuffer(svg).CopyMemory() (libvips svgload)"));
		cases.Add(new("MagicScaler", "LoadResizeSave", () => new MagicScalerLoadResizeSave(), 16, "ProcessImage fitting 150x150 (always a reduced decode), JPEG q75"));
		return cases;
	}

	private static SKTypeface SkTypeface() => Inputs.FontFile is { } f ? SKTypeface.FromFile(f) : SKTypeface.FromFamilyName(Inputs.FontFamily);

	private static uint RoadColor(float w) => w >= 3 ? 0xFFB22222 : w >= 2 ? 0xFFFF8C00 : 0xFF696969;

	private sealed class SkLoadResizeSave : IMemoryWorker
	{
		private readonly MemoryStream output = new();

		public void Run(int index)
		{
			string[] files = Photos.Value;
			using var bitmap = SKBitmap.Decode(files[index % files.Length]);
			var (w, h) = Inputs.FitInside(bitmap.Width, bitmap.Height);
			using var resized = bitmap.Resize(new SKImageInfo(w, h), new SKSamplingOptions(SKCubicResampler.Mitchell));
			this.output.SetLength(0);
			using var pixmap = resized.PeekPixels();
			pixmap.Encode(this.output, new SKJpegEncoderOptions(75, SKJpegEncoderDownsample.Downsample420, SKJpegEncoderAlphaOption.Ignore));
		}

		public void Dispose() => this.output.Dispose();
	}

	private sealed class SkDecode : IMemoryWorker
	{
		public void Run(int index)
		{
			using var bitmap = SKBitmap.Decode(LargeJpeg.Value);
		}

		public void Dispose()
		{
		}
	}

	private sealed class SkText : IMemoryWorker
	{
		private readonly SKFont font = new(SkTypeface(), Scenes.FontPixels);
		private readonly SKPaint paint = new() { IsAntialias = true, Color = SKColors.Black };

		public void Run(int index)
		{
			using var bitmap = new SKBitmap(new SKImageInfo(Scenes.Width, Scenes.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
			using var c = new SKCanvas(bitmap);
			c.Clear(SKColors.White);
			var lines = Scenes.TextLines;
			float ascent = this.font.Metrics.Ascent;
			for (int i = 0; i < lines.Length; i++)
			{
				c.DrawText(lines[i], 10, 10 + i * Scenes.LineHeight - ascent, SKTextAlign.Left, this.font, this.paint);
			}
		}

		public void Dispose()
		{
			this.font.Dispose();
			this.paint.Dispose();
		}
	}

	private sealed class SkMap : IMemoryWorker
	{
		private readonly SKPath[] urban;
		private readonly (SKPaint Paint, SKPath Path)[] roads;
		private readonly SKPaint urbanPaint = new() { IsAntialias = true, Color = Cmp.SkColor(0xFFF0DCC8) };

		public SkMap()
		{
			var map = Map.Value;
			this.urban = map.Urban.Select(Cmp.SkPath).ToArray();
			this.roads = map.Roads.Where(r => r.Points.Length >= 4).Select(r =>
			{
				var path = new SKPath();
				path.AddPoly(Cmp.SkPoints(r.Points), close: false);
				var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = r.Width, StrokeJoin = SKStrokeJoin.Round, StrokeCap = SKStrokeCap.Round, Color = Cmp.SkColor(RoadColor(r.Width)) };
				return (paint, path);
			}).ToArray();
		}

		public void Run(int index)
		{
			var map = Map.Value;
			using var bitmap = new SKBitmap(new SKImageInfo(map.Width, map.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
			using var c = new SKCanvas(bitmap);
			c.Clear(SKColors.White);
			foreach (var p in this.urban)
			{
				c.DrawPath(p, this.urbanPaint);
			}

			foreach (var (paint, path) in this.roads)
			{
				c.DrawPath(path, paint);
			}
		}

		public void Dispose()
		{
			foreach (var p in this.urban)
			{
				p.Dispose();
			}

			foreach (var (paint, path) in this.roads)
			{
				paint.Dispose();
				path.Dispose();
			}

			this.urbanPaint.Dispose();
		}
	}

	private sealed class MagickLoadResizeSave : IMemoryWorker
	{
		private readonly MemoryStream output = new();

		public void Run(int index)
		{
			string[] files = Photos.Value;
			using var image = new MagickImage(files[index % files.Length]);
			var (w, h) = Inputs.FitInside((int)image.Width, (int)image.Height);
			image.FilterType = FilterType.Catrom;
			image.Resize((uint)w, (uint)h);
			image.Strip();
			image.Quality = 75;
			this.output.SetLength(0);
			image.Write(this.output, MagickFormat.Jpeg);
		}

		public void Dispose() => this.output.Dispose();
	}

	private sealed class MagickDecode : IMemoryWorker
	{
		public void Run(int index)
		{
			using var image = new MagickImage(LargeJpeg.Value);
		}

		public void Dispose()
		{
		}
	}

	private sealed class MagickSvg : IMemoryWorker
	{
		public void Run(int index)
		{
			using var image = new MagickImage(Svg.Value, new MagickReadSettings { Format = MagickFormat.Svg, BackgroundColor = MagickColors.White });
			if (image.Width == 0)
			{
				throw new InvalidOperationException("empty SVG raster");
			}
		}

		public void Dispose()
		{
		}
	}

	private sealed class VipsLoadResizeSave : IMemoryWorker
	{
		public void Run(int index)
		{
			string[] files = Photos.Value;
			using var thumb = Vips.Image.Thumbnail(files[index % files.Length], 150, height: 150);
			_ = thumb.JpegsaveBuffer(q: 75, keep: Vips.Enums.ForeignKeep.None);
		}

		public void Dispose()
		{
		}
	}

	private sealed class VipsDecode : IMemoryWorker
	{
		public void Run(int index)
		{
			using var image = Vips.Image.NewFromBuffer(LargeJpeg.Value);
			using var decoded = image.CopyMemory();
		}

		public void Dispose()
		{
		}
	}

	private sealed class VipsSvg : IMemoryWorker
	{
		public void Run(int index)
		{
			using var image = Vips.Image.NewFromBuffer(Svg.Value);
			using var decoded = image.CopyMemory();
		}

		public void Dispose()
		{
		}
	}

	private sealed class MagicScalerLoadResizeSave : IMemoryWorker
	{
		private readonly MemoryStream output = new();
		private readonly ProcessImageSettings settings;

		public MagicScalerLoadResizeSave()
		{
			MagicScalerSetup.Configure();
			this.settings = new ProcessImageSettings
			{
				Width = 150,
				Height = 150,
				ResizeMode = CropScaleMode.Max,
				EncoderOptions = new JpegEncoderOptions(75, ChromaSubsampleMode.Subsample420, false),
			};
			this.settings.TrySetEncoderFormat(ImageMimeTypes.Jpeg);
		}

		public void Run(int index)
		{
			string[] files = Photos.Value;
			this.output.SetLength(0);
			MagicImageProcessor.ProcessImage(files[index % files.Length], this.output, this.settings);
		}

		public void Dispose() => this.output.Dispose();
	}
}
