// Copyright (c) Ice Tea Group LLC.

using System;
using System.Drawing.Text;
using System.Linq;

namespace DrawingBenchmarks;

/// <summary>
/// Set-up of the SDM case library, called by the Android harness (by reflection: Cases.Skia has a class of the same
/// name) before any case runs.
/// </summary>
public static class HostInit
{
	/// <summary>
	/// Registers the benchmark font with SDM (FontRegistry) and applies the desktop runner's set-up.
	/// </summary>
	/// <param name="fontFile">The font file shared with SkiaSharp (DejaVu Sans, as on Linux).</param>
	/// <returns>A one-line description of the library.</returns>
	public static string Init(string fontFile)
	{
		var families = FontRegistry.AddFontFile(fontFile);
		Setup.SingleThreaded();
		var asm = typeof(System.Drawing.Bitmap).Assembly;
		return $"{asm.GetName().Name} {asm.GetName().Version}; font {string.Join(", ", families.Select(f => f.Name))} registered from {fontFile}";
	}
}
