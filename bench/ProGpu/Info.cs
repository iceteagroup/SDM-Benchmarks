// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using ProGPU.Backend;
using Silk.NET.WebGPU.Extensions.WGPU;

namespace DrawingBenchmarks;

/// <summary>
/// The ProGPU package under test and the WebGPU adapter it renders on.
/// </summary>
public static class ProGpuInfo
{
	private static (string Adapter, string Backend)? device;
	private static Wgpu? wgpu;
	private static volatile string? error;

	static ProGpuInfo() => WgpuContext.OnWebGpuError += (type, message) => error ??= $"{type}: {message}";

	/// <summary>Gets the kind of device: "GPU", or "software" (Mesa llvmpipe, VROOOM, WARP, SwiftShader).</summary>
	public static string Kind =>
		new[] { "llvmpipe", "VROOOM", "Basic Render", "SwiftShader", "WARP" }.Any(s => Device.Adapter.Contains(s, StringComparison.OrdinalIgnoreCase)) ? "software" : "GPU";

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

	/// <summary>
	/// Waits until the GPU has finished everything submitted, with wgpu's own blocking wait. ProGPU's waits
	/// (Flush(FlushIntention.Sync), WgpuContext.PollDevice(true) and WaitIdle) sleep between polls, which on Windows
	/// lasts until the next 15.6 ms timer tick.
	/// </summary>
	public static unsafe void WaitForGpu(WgpuContext context)
	{
		if (wgpu == null)
		{
			if (!context.Wgpu.TryGetDeviceExtension(context.Device, out Wgpu extension))
			{
				throw new NotSupportedException("wgpu-native's DevicePoll is not available");
			}

			wgpu = extension;
		}

		wgpu.DevicePoll(context.Device, true, null);
	}

	/// <summary>
	/// Throws if WebGPU reported an error since the last call or the device is lost. ProGPU can go on after either
	/// without drawing anything, and IsDeviceLost alone does not show every loss.
	/// </summary>
	public static void ThrowOnError(WgpuContext context)
	{
		string? message = error;
		error = null;
		if (message != null || context.IsDeviceLost)
		{
			throw new InvalidOperationException("ProGPU: " + (message ?? "the GPU device is lost").ReplaceLineEndings(" "));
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
