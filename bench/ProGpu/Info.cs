// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;

namespace DrawingBenchmarks;

/// <summary>
/// The ProGPU package under test and the WebGPU adapter it renders on.
/// </summary>
public static class ProGpuInfo
{
	private static (string Adapter, string Backend)? device;

	/// <summary>Gets the kind of device: "GPU", or "software" (Mesa llvmpipe, WARP, SwiftShader).</summary>
	public static string Kind =>
		new[] { "llvmpipe", "Basic Render", "SwiftShader", "WARP" }.Any(s => Device.Adapter.Contains(s, StringComparison.OrdinalIgnoreCase)) ? "software" : "GPU";

	/// <summary>Gets the adapter name and the graphics API of the context that System.Drawing uses.</summary>
	public static (string Adapter, string Backend) Device
	{
		get
		{
			if (device == null)
			{
				using var b = new Bitmap(16, 16, PixelFormat.Format32bppPArgb);
				using var g = Graphics.FromImage(b);
				g.Clear(Color.White);
				g.Flush(FlushIntention.Sync);
				var context = b.GpuTexture.Context;
				device = (context.AdapterName, context.AdapterBackendType.ToString());
			}

			return device.Value;
		}
	}

	/// <summary>Describes the package version and the device in one line.</summary>
	public static string Describe()
	{
		string? version = typeof(Bitmap).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
		return $"ProGPU.System.Drawing.Common {version}; {Kind}: {Device.Adapter} ({Device.Backend})";
	}

	/// <summary>Adds the device to the note of every row.</summary>
	public static void Finish(List<ResultRow> rows)
	{
		string note = $"device: {Kind} ({Device.Adapter}), {Device.Backend}";
		foreach (var r in rows)
		{
			r.Note = r.Note == null ? note : r.Note + "; " + note;
		}
	}
}
