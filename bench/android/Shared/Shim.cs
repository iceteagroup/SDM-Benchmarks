// Copyright (c) Ice Tea Group LLC.

namespace DrawingBenchmarks;

/// <summary>
/// Implemented by benchmarks that can save their last output (the desktop runner defines it in Program.cs, which the
/// Android case libraries do not compile).
/// </summary>
public interface ISaveOutput
{
	/// <summary>Saves the last output as PNG.</summary>
	void SaveOutput(string path);
}

/// <summary>
/// The fields of the desktop runner's result row (Infrastructure/Results.cs, not compiled here) that
/// FrameStats.Annotate (Infrastructure/UiScene.cs, linked for the UiFrame suite) refers to; unused by the harnesses.
/// </summary>
public sealed class ResultRow
{
	/// <summary>Gets or sets the suite.</summary>
	public string Suite { get; set; } = string.Empty;

	/// <summary>Gets or sets the case.</summary>
	public string Case { get; set; } = string.Empty;

	/// <summary>Gets or sets the implementation.</summary>
	public string Impl { get; set; } = string.Empty;

	/// <summary>Gets or sets a note.</summary>
	public string? Note { get; set; }
}
