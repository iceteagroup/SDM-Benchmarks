// Copyright (c) Ice Tea Group LLC.

using System;

namespace DrawingBenchmarks;

/// <summary>
/// The cases of the LargeImages suite: operations on whole 1080p and 4K images, the kind of work that SDM's GPU package
/// takes over. The photo of the Processing suite, scaled to the canvas, is the source.
/// </summary>
public static class LargeImageCases
{
	/// <summary>The angle of the Rotate cases, in degrees.</summary>
	public const float Angle = 7;

	/// <summary>The standard deviation of the blurs and shadows, in pixels.</summary>
	public const float Sigma = 12;

	/// <summary>The offset of the shadow, in both directions.</summary>
	public const float ShadowOffset = 4;

	/// <summary>The distance of the ellipse that casts the shadow from the edges of the canvas.</summary>
	public const int ShadowInset = 40;

	/// <summary>Returns the size of the canvas and of the source image.</summary>
	public static (int Width, int Height) Size(string name) => name.EndsWith("-4K", StringComparison.Ordinal) ? (3840, 2160) : (1920, 1080);

	/// <summary>Returns the operation: Rotate, Enlarge, Blur or Shadow.</summary>
	public static string Operation(string name) => name.Split('-')[0];
}
