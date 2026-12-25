// Copyright (c) Ice Tea Group LLC.

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;

namespace Sdm.GpuSpike;

/// <summary>
/// The operations on the GPU, from the public call to pixels the CPU can read: the counterparts of
/// <see cref="ImageEffects.GaussianBlur(Bitmap, Rectangle, float, BlurEdgeMode)"/>,
/// <see cref="ImageEffects.DropShadow"/> and a scaled or rotated <see cref="Graphics.DrawImage(Image, Rectangle)"/>.
/// </summary>
/// <remarks>The shaders follow SDM's own algorithms (GaussianBlur.cs, BlurPlan.cs, ImageSampler.cs).</remarks>
internal static unsafe class GpuOperations
{
	/// <summary>Whether the blur shader covers a radius: three boxes (from 2 on) whose integer sums fit 32 bits.</summary>
	public static bool SupportsBlur(float radius) => radius >= 2 && BoxSize(radius) <= 255;

	public static void Blur(GpuDevice gpu, Bitmap bitmap, float radius, BlurEdgeMode edge)
	{
		Rectangle all = new(0, 0, bitmap.Width, bitmap.Height);
		BitmapData data = bitmap.LockBits(all, ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
		GpuDevice.Job job = gpu.Rent();
		try
		{
			int w = all.Width, h = all.Height;
			job.Begin();
			job.Upload("source", (byte*)data.Scan0, data.Stride, w * 4, h);
			job.Create("plane", (long)w * h * 8);
			job.Create("result", (long)w * h * 4);
			BlurAxis(job, "blur", "x", radius, edge, w, h, false, "source", "plane");
			BlurAxis(job, "blur", "y", radius, edge, h, w, true, "plane", "result");
			job.Finish("result", (byte*)data.Scan0, data.Stride, w * 4, h);
		}
		finally
		{
			gpu.Return(job);
			bitmap.UnlockBits(data);
		}
	}

	/// <summary>ImageEffects.DropShadow with an identity transform and no clip, the alpha blurred on the GPU.</summary>
	public static void DropShadow(GpuDevice gpu, Graphics graphics, GraphicsPath shape, Color color, float radius, Point offset, Size target)
	{
		int pad = (3 * BoxSize(radius) / 2) + 2;
		RectangleF b = shape.GetBounds();
		Rectangle bounds = Rectangle.FromLTRB((int)MathF.Floor(b.Left) + offset.X - pad, (int)MathF.Floor(b.Top) + offset.Y - pad, (int)MathF.Ceiling(b.Right) + offset.X + pad, (int)MathF.Ceiling(b.Bottom) + offset.Y + pad);
		Rectangle region = Rectangle.Intersect(bounds, new Rectangle(-pad, -pad, target.Width + (2 * pad), target.Height + (2 * pad)));
		using Bitmap layer = new(region.Width, region.Height, PixelFormat.Format32bppPArgb);
		using (Graphics lg = Graphics.FromImage(layer))
		{
			lg.SmoothingMode = graphics.SmoothingMode;
			lg.TranslateTransform(offset.X - region.X, offset.Y - region.Y);
			lg.FillPath(Brushes.Black, shape);
		}

		int w = region.Width, h = region.Height, w4 = (w + 3) & ~3, h4 = (h + 3) & ~3;
		BitmapData data = layer.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
		byte[] alpha = System.Buffers.ArrayPool<byte>.Shared.Rent(w4 * h4);
		GpuDevice.Job job = gpu.Rent();
		try
		{
			Rows(h, y =>
			{
				byte* row = (byte*)data.Scan0 + ((long)y * data.Stride);
				Span<byte> a = alpha.AsSpan(y * w4, w4);
				a.Slice(w).Clear();
				for (int x = 0; x < w; x++)
				{
					a[x] = row[(x * 4) + 3];
				}
			});
			fixed (byte* a = alpha)
			{
				job.Begin();
				job.Upload("source", a, w4, w4, h);
				job.Create("plane", (long)w4 * h4 * 2);
				job.Create("result", (long)w4 * h4);
				BlurAxis(job, "blur-alpha", "x", radius, BlurEdgeMode.Transparent, w, h, false, "source", "plane");
				BlurAxis(job, "blur-alpha", "y", radius, BlurEdgeMode.Transparent, h, w, true, "plane", "result");
				job.Finish("result", a, w4, w4, h);
			}

			uint ca = color.A, r = Div255(color.R * ca), g = Div255(color.G * ca), bl = Div255(color.B * ca);
			Rows(h, y =>
			{
				uint* row = (uint*)((byte*)data.Scan0 + ((long)y * data.Stride));
				ReadOnlySpan<byte> a = alpha.AsSpan(y * w4, w);
				for (int x = 0; x < a.Length; x++)
				{
					uint c = a[x];
					row[x] = c == 0 ? 0 : (Div255(ca * c) << 24) | (Div255(r * c) << 16) | (Div255(g * c) << 8) | Div255(bl * c);
				}
			});
		}
		finally
		{
			gpu.Return(job);
			System.Buffers.ArrayPool<byte>.Shared.Return(alpha);
			layer.UnlockBits(data);
		}

		graphics.DrawImage(layer, region, 0, 0, w, h, GraphicsUnit.Pixel);
	}

	/// <summary>
	/// Draws an image into <paramref name="destination"/> under the transformation of <paramref name="graphics"/> (page
	/// unit pixel): the resampling on the GPU, the edges, the clip and the blending as an unscaled draw on the CPU.
	/// </summary>
	public static void DrawImage(GpuDevice gpu, Graphics graphics, Bitmap image, Rectangle destination, Size target)
	{
		using Matrix world = graphics.Transform;
		Matrix3x2 toDevice = new Matrix3x2((float)destination.Width / image.Width, 0, 0, (float)destination.Height / image.Height, destination.X, destination.Y) * world.MatrixElements;
		Matrix3x2.Invert(toDevice, out Matrix3x2 toSource);
		PointF[] corners = [Map(0, 0), Map(image.Width, 0), Map(image.Width, image.Height), Map(0, image.Height)];
		RectangleF clip;
		GraphicsState saved = graphics.Save();
		graphics.ResetTransform();
		clip = graphics.VisibleClipBounds;
		Rectangle region = Rectangle.Intersect(
			Rectangle.FromLTRB((int)MathF.Floor(corners.Min(p => p.X)), (int)MathF.Floor(corners.Min(p => p.Y)), (int)MathF.Ceiling(corners.Max(p => p.X)) + 1, (int)MathF.Ceiling(corners.Max(p => p.Y)) + 1),
			Rectangle.Intersect(new Rectangle(0, 0, target.Width, target.Height), Rectangle.FromLTRB((int)MathF.Floor(clip.Left), (int)MathF.Floor(clip.Top), (int)MathF.Ceiling(clip.Right), (int)MathF.Ceiling(clip.Bottom))));
		if (region.Width > 0 && region.Height > 0)
		{
			using Bitmap layer = new(region.Width, region.Height, PixelFormat.Format32bppPArgb);
			Resample(gpu, image, layer, Matrix3x2.CreateTranslation(region.X, region.Y) * toSource, graphics.InterpolationMode);
			if (toDevice.M12 == 0 && toDevice.M21 == 0)
			{
				// The rotated shader leaves the pixels outside the image transparent itself.
				graphics.SetClip(RectangleF.FromLTRB(corners[0].X, corners[0].Y, corners[2].X, corners[2].Y), CombineMode.Intersect);
			}

			graphics.DrawImage(layer, region, 0, 0, region.Width, region.Height, GraphicsUnit.Pixel);
		}

		graphics.Restore(saved);

		PointF Map(float x, float y)
		{
			Vector2 p = Vector2.Transform(new Vector2(x, y), toDevice);
			return new PointF(p.X, p.Y);
		}
	}

	/// <summary>Uploads the pixels of a bitmap and reads them back: the copies every operation pays for.</summary>
	public static void RoundTrip(GpuDevice gpu, Bitmap bitmap)
	{
		BitmapData data = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
		GpuDevice.Job job = gpu.Rent();
		job.Begin();
		job.Upload("source", (byte*)data.Scan0, data.Stride, bitmap.Width * 4, bitmap.Height);
		job.Finish("source", (byte*)data.Scan0, data.Stride, bitmap.Width * 4, bitmap.Height);
		gpu.Return(job);
		bitmap.UnlockBits(data);
	}

	private static void Resample(GpuDevice gpu, Bitmap image, Bitmap layer, Matrix3x2 m, InterpolationMode mode)
	{
		BitmapData source = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
		BitmapData result = layer.LockBits(new Rectangle(0, 0, layer.Width, layer.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
		GpuDevice.Job job = gpu.Rent();
		try
		{
			int sw = image.Width, sh = image.Height, w = layer.Width, h = layer.Height;
			bool bilinear = mode is InterpolationMode.Bilinear or InterpolationMode.Default or InterpolationMode.Low;
			bool prefilter = mode is InterpolationMode.HighQualityBicubic or InterpolationMode.High;
			float scaleX = prefilter ? Math.Max(1, MathF.Sqrt((m.M11 * m.M11) + (m.M21 * m.M21))) : 1;
			float scaleY = prefilter ? Math.Max(1, MathF.Sqrt((m.M12 * m.M12) + (m.M22 * m.M22))) : 1;
			if ((!bilinear && !prefilter && mode != InterpolationMode.Bicubic) || Math.Max(scaleX, scaleY) >= 8)
			{
				throw new NotSupportedException();
			}

			job.Begin();
			job.Upload("source", (byte*)source.Scan0, source.Stride, sw * 4, sh);
			job.Create("result", (long)w * h * 4);
			if (m.M12 == 0 && m.M21 == 0 && !bilinear)
			{
				(int[] firstX, float[] weightsX, int tapsX) = Taps(m.M31, m.M11, w, sw, scaleX);
				(int[] firstY, float[] weightsY, int tapsY) = Taps(m.M32, m.M22, h, sh, scaleY);
				job.Upload<uint>("scale-params", [(uint)sw, (uint)w, (uint)h, (uint)tapsX, (uint)tapsY, 0, 0, 0], uniform: true);
				job.Upload<int>("firstX", firstX);
				job.Upload<int>("firstY", firstY);
				job.Upload<float>("weightsX", weightsX);
				job.Upload<float>("weightsY", weightsY);
				job.Create("columns", (long)sw * h * 16);
				job.Dispatch("scale-columns:" + Pack, Groups(sw), Groups(h), "scale-params", "source", "firstY", "weightsY", "columns");
				job.Dispatch("scale-rows:" + Pack, Groups(w), Groups(h), "scale-params", "columns", "firstX", "weightsX", "result");
			}
			else
			{
				int reach = bilinear ? 2 : (int)MathF.Ceiling(2 * Math.Max(scaleX, scaleY) - 1e-3f);
				int[] whole = new int[h * 2];
				float[] fraction = new float[h * 2];
				for (int y = 0; y < h; y++)
				{
					double u = (y * (double)m.M21) + m.M31, v = (y * (double)m.M22) + m.M32;
					whole[y * 2] = (int)Math.Floor(u);
					whole[(y * 2) + 1] = (int)Math.Floor(v);
					fraction[y * 2] = (float)(u - Math.Floor(u));
					fraction[(y * 2) + 1] = (float)(v - Math.Floor(v));
				}

				float stepX = MathF.Round(m.M11 * 4096) / 4096, stepY = MathF.Round(m.M12 * 4096) / 4096;
				Span<uint> p = [(uint)sw, (uint)sh, (uint)w, (uint)h, Bits(stepX), Bits(stepY), Bits(scaleX), Bits(scaleY), Bits(m.M11 - stepX), Bits(m.M12 - stepY), 0, 0];
				job.Upload<uint>("rotate-params", p, uniform: true);
				job.Upload<int>("whole", whole);
				job.Upload<float>("fraction", fraction);
				job.Dispatch($"rotate:{Pack},TAPS={2 * reach},REACH={reach},BILINEAR={(bilinear ? "true" : "false")}", Groups(w), Groups(h), "rotate-params", "source", "whole", "fraction", "result");
			}

			job.Finish("result", (byte*)result.Scan0, result.Stride, w * 4, h);
		}
		finally
		{
			gpu.Return(job);
			layer.UnlockBits(result);
			image.UnlockBits(source);
		}
	}

	private const string Pack = "PACK=";

	private static uint Groups(int size) => (uint)((size + 7) / 8);

	private static uint Bits(float f) => BitConverter.SingleToUInt32Bits(f);

	private static uint Div255(uint v)
	{
		v += 128;
		return (v + (v >> 8)) >> 8;
	}

	/// <summary>One thread, as the same loops of ImageEffects.DropShadow: the comparison is of the blur alone.</summary>
	private static void Rows(int count, Action<int> body)
	{
		for (int y = 0; y < count; y++)
		{
			body(y);
		}
	}

	private static int BoxSize(float radius) => (int)Math.Floor((radius * 3.0 * Math.Sqrt(2.0 * Math.PI) / 4.0) + 0.5);

	/// <summary>Records one axis: <paramref name="lines"/> lines of <paramref name="length"/> pixels.</summary>
	private static void BlurAxis(GpuDevice.Job job, string shader, string id, float radius, BlurEdgeMode edge, int lines, int length, bool rows, string source, string result)
	{
		// Boxes of d, d and d pixels, or d, d and d + 1 for an even d (BlurPlan.FromBoxSize).
		int d = BoxSize(radius), half = d / 2;
		bool even = (d & 1) == 0;
		uint product = (uint)(d * d * (even ? d + 1 : d));

		// 8.8 fixed point as in SDM, or fewer bits when the sum of the three boxes would not fit 32 bits.
		int shift = 8;
		while ((ulong)product * 255 << shift > uint.MaxValue)
		{
			shift--;
		}

		float factor = (rows ? 1f / (1 << shift) : 1f) / product;
		Span<int> p = [lines, length, edge == BlurEdgeMode.Duplicate ? 1 : 0, shift, half, even ? half - 1 : half, half, 0, even ? half - 1 : half, half, half, 0, BitConverter.SingleToInt32Bits(factor), 0, 0, 0];
		job.Upload<int>("blur-" + id, p, uniform: true);
		int perInvocation = shader == "blur" ? 1 : 4;
		job.Dispatch($"{shader}:CORE=,ROWS={(rows ? "true" : "false")},EVEN={(even ? "true" : "false")}", (uint)((lines + (perInvocation * 64) - 1) / (perInvocation * 64)), 1, "blur-" + id, source, result);
	}

	/// <summary>
	/// The taps of one axis (ImageSampler.BuildTaps, bicubic): per output pixel the first texel and the weights, those
	/// outside the source left out (transparent).
	/// </summary>
	private static (int[] First, float[] Weights, int Taps) Taps(double origin, double step, int count, int size, float scale)
	{
		int taps = (int)MathF.Ceiling(4 * scale) + 1;
		int[] first = new int[count];
		float[] weights = new float[count * taps];
		double u = origin;
		for (int k = 0; k < count; k++, u += step)
		{
			int from = (int)Math.Floor(u - (2 * scale)) + 1, to = (int)Math.Floor(u + (2 * scale));
			float sum = 0;
			first[k] = Math.Clamp(from, 0, size - 1);
			for (int pass = 0; pass < 2; pass++)
			{
				for (int i = from; i <= to; i++)
				{
					float t = MathF.Abs((float)((i - u) / scale));
					float w = t < 1 ? (((1.5f * t) - 2.5f) * t * t) + 1 : t < 2 ? (((((-0.5f * t) + 2.5f) * t) - 4) * t) + 2 : 0;
					if (pass == 0)
					{
						sum += w;
					}
					else if (i >= 0 && i < size)
					{
						weights[(k * taps) + i - first[k]] = scale > 1 ? w / sum : w;
					}
				}
			}
		}

		return (first, weights, taps);
	}
}
