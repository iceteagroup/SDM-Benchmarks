// Copyright (c) Ice Tea Group LLC.

using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// Set-up of the SkiaSharp case library, called by the Android harness (by reflection: Cases.Sdm has a class of the
/// same name) before any case runs. SkiaSharp draws on the calling thread; the font file is passed to the cases
/// through BENCH_FONT_FILE (Inputs.FontFile).
/// </summary>
public static class HostInit
{
	/// <summary>Returns a one-line description of the library.</summary>
	/// <param name="fontFile">The font file (read by the cases through Inputs.FontFile).</param>
	/// <returns>The SkiaSharp and native Skia versions.</returns>
	public static string Init(string fontFile)
	{
		SKGraphics.Init();   // Without it SkiaSharp 4 draws with SSE2 only on x64, as on the emulator.
		using var typeface = SKTypeface.FromFile(fontFile);
		return $"SkiaSharp {typeof(SKBitmap).Assembly.GetName().Version} (native {SkiaSharpVersion.Native}); typeface {typeface?.FamilyName ?? "NOT LOADED"} from {fontFile}";
	}
}
