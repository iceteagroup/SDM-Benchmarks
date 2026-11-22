// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace DrawingBenchmarks;

/// <summary>
/// Process-wide set-up of the WPF runner.
/// </summary>
public static class Setup
{
	/// <summary>
	/// WPF draws on the calling thread: a <see cref="RenderTargetBitmap"/> is rasterized by WPF's software renderer
	/// (milcore) on the thread that calls Render, so the WPF rows are single-threaded. On screen, rasterization happens
	/// on WPF's render thread instead (see the wpf-window command).
	/// </summary>
	public static void SingleThreaded()
	{
		Console.WriteLine("WPF runner: " + WpfInfo.Describe());
	}
}

/// <summary>Describes the WPF runtime for the report meta.</summary>
public static class WpfInfo
{
	/// <summary>Gets a one-line description: PresentationCore version, rendering tier, process render mode.</summary>
	public static string Describe()
	{
		var asm = typeof(Visual).Assembly;
		int tier = RenderCapability.Tier >> 16;
		string tierText = tier switch
		{
			0 => "tier 0 (no hardware acceleration)",
			1 => "tier 1 (partial hardware acceleration)",
			_ => $"tier {tier} (hardware acceleration)",
		};
		return $"WPF {asm.GetName().Version} ({Path.GetFileName(asm.Location)}), RenderCapability {tierText}, ProcessRenderMode {RenderOptions.ProcessRenderMode}; RenderTargetBitmap always renders in software";
	}
}

/// <summary>Small WPF helpers: colours, frozen resources, PNG output.</summary>
internal static class Wpf
{
	/// <summary>Converts 0xAARRGGBB to a WPF colour (sRGB).</summary>
	public static Color Color(uint argb) => System.Windows.Media.Color.FromArgb((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb);

	/// <summary>Freezes a freezable (thread-agnostic, no change notifications) and returns it.</summary>
	public static T Frozen<T>(T f)
		where T : Freezable
	{
		f.Freeze();
		return f;
	}

	/// <summary>Saves Pbgra32 pixels (opaque frame) as PNG with WPF's PNG encoder.</summary>
	public static void SavePng(byte[] pbgra, int width, int height, string path)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		var source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, pbgra, width * 4);
		var encoder = new PngBitmapEncoder();
		encoder.Frames.Add(BitmapFrame.Create(source));
		using var file = File.Create(path);
		encoder.Save(file);
	}

	/// <summary>Shuts down the calling thread's Dispatcher, if it has one (a benchmark or worker thread at its end).</summary>
	public static void ShutdownDispatcher()
	{
		var d = Dispatcher.FromThread(System.Threading.Thread.CurrentThread);
		if (d != null && !d.HasShutdownStarted)
		{
			d.InvokeShutdown();
		}
	}
}

/// <summary>
/// The memory suite has no WPF cases (the WPF flavour runs UiFrame, the Throughput UI workloads and wpf-window).
/// </summary>
public static class MemoryCases
{
	/// <summary>Returns no cases.</summary>
	public static IReadOnlyList<MemoryCase> All() => Array.Empty<MemoryCase>();
}

/// <summary>The WPF runner's result rows: the report column name and the notes.</summary>
public static class WpfCases
{
	/// <summary>The report column of the WPF software rows.</summary>
	public const string Impl = "WPF (software)";

	/// <summary>Renames the WPF rows (method WPF_Software) to <see cref="Impl"/> and notes the renderer.</summary>
	public static void Finish(List<ResultRow> rows)
	{
		foreach (var r in rows.Where(r => r.Impl == "WPF Software"))
		{
			r.Impl = Impl;
			const string how = "RenderTargetBitmap (WPF software rasterizer) + CopyPixels";
			r.Note = r.Note == null ? how : r.Note + "; " + how;
		}
	}
}
