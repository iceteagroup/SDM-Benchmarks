// Copyright (c) Ice Tea Group LLC.

using System;
using System.IO;
using System.Linq;
using BenchmarkDotNet.Attributes;
using SkiaSharp;

namespace DrawingBenchmarks;

/// <summary>
/// Concurrent throughput for SkiaSharp: the same units as the System.Drawing suite (LoadResizeSave of one 2892x2496
/// photo and DrawScene on 800x600 on 1, 2 or 4 workers; the UI workloads, one UiFrame frame per worker, on 1, 2, 4, 8
/// and 16 workers), every worker with its own objects (bitmap, canvas, scene and painter for the UI workloads).
/// </summary>
public class Throughput : ISaveOutput
{
	private WorkerPool pool = null!;
	private Worker[] workers = Array.Empty<Worker>();
	private Action<int> skia = null!;
#if !BENCH_ANDROID
	private SkUiWorker[] ui = Array.Empty<SkUiWorker>();
#endif

	/// <summary>Gets or sets the number of parallel workers.</summary>
#if BENCH_ANDROID
	[Params(1, 2, 4)]
#else
	[Params(1, 2, 4, 8, 16)]
#endif
	public int Workers { get; set; }

	/// <summary>Gets or sets the unit of work (the UI workloads, one UiFrame frame per worker, are not on Android).</summary>
#if BENCH_ANDROID
	[Params("LoadResizeSave", "DrawScene")]
#else
	[Params("LoadResizeSave", "DrawScene", "WindowFrame", "WindowFrame4K", "WindowFrameZoom2", "DataGrid", "OpacityLayers", "Effects")]
#endif
	public string Workload { get; set; } = string.Empty;

	/// <summary>Starts the workers and creates their objects.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.pool = new WorkerPool(this.Workers);
		this.workers = Enumerable.Range(0, this.Workers).Select(_ => new Worker()).ToArray();
		string photo = Inputs.ThroughputPhoto;
		bool lrs = this.Workload == "LoadResizeSave";
		this.skia = lrs ? i => this.workers[i].LoadResizeSaveSkia(photo) : i => this.workers[i].DrawSceneSkia();
#if !BENCH_ANDROID
		if (ThroughputCases.IsUi(this.Workload))
		{
			string uiCase = ThroughputCases.UiCase(this.Workload);
			this.ui = Enumerable.Range(0, this.Workers).Select(_ => new SkUiWorker(uiCase)).ToArray();
			this.skia = i => this.ui[i].Frame();
		}
#endif
	}

	/// <summary>Stops the workers and releases their objects.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.pool.Dispose();
		foreach (var w in this.workers)
		{
			w.Dispose();
		}

#if !BENCH_ANDROID
		foreach (var w in this.ui)
		{
			w.Dispose();
		}
#endif
	}

	/// <summary>SkiaSharp unit on every worker.</summary>
	[Benchmark]
	public void SkiaSharp() => this.pool.Run(this.skia);

#if BENCH_SKIA_GPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="SkTarget"/>).</summary>
	[Benchmark]
	public void SkiaSharp_Readback() => SkTarget.WithReadback(() => this.SkiaSharp());
#endif

	/// <summary>
	/// Check: compares every worker's last frame with worker 0's, and with one worker saves the frame (one frame per
	/// UI workload, to compare with the other engines).
	/// </summary>
	public void SaveOutput(string path)
	{
#if !BENCH_ANDROID
		if (this.ui.Length == 0)
		{
			return;
		}

		ThroughputCases.ReportWorkerFrames($"SkiaSharp {this.Workload} x{this.Workers}", this.ui.Length, i => this.ui[i].Pixels());
		if (this.Workers == 1)
		{
			this.ui[0].Save(path);
		}
#endif
	}

	/// <summary>Per-worker state: nothing is shared between workers.</summary>
	private sealed class Worker : IDisposable
	{
		private readonly MemoryStream output = new();
		private readonly SkTarget target = new(Scenes.Width, Scenes.Height);
		private readonly SKFont skFont;
		private readonly SKPaint[] skFills = Scenes.Colors.Select(c => new SKPaint { IsAntialias = true, Color = new SKColor((c & 0xFFFFFF) | 0x80000000) }).ToArray();
		private readonly SKPaint[] skStrokes = Scenes.Colors.Take(100).Select(c => new SKPaint { IsAntialias = true, Color = new SKColor(c), Style = SKPaintStyle.Stroke, StrokeWidth = 3 }).ToArray();
		private readonly SKPaint skText = new() { IsAntialias = true, Color = SKColors.Black };

		public Worker()
		{
			var typeface = Inputs.FontFile is { } f ? SKTypeface.FromFile(f) : SKTypeface.FromFamilyName(Inputs.FontFamily);
			this.skFont = new SKFont(typeface, Scenes.FontPixels);
		}

		public void LoadResizeSaveSkia(string file)
		{
			using var bitmap = SKBitmap.Decode(file);
			var (w, h) = Inputs.FitInside(bitmap.Width, bitmap.Height);
			using var resized = bitmap.Resize(new SKImageInfo(w, h), new SKSamplingOptions(SKCubicResampler.Mitchell));
			using var pixmap = resized.PeekPixels();
			this.output.SetLength(0);
			pixmap.Encode(this.output, new SKJpegEncoderOptions(75, SKJpegEncoderDownsample.Downsample420, SKJpegEncoderAlphaOption.Ignore));
		}

		public void DrawSceneSkia()
		{
			var s = Scenes.ThroughputScene;
			var c = this.target.Canvas;
			c.Clear(SKColors.White);
			for (int i = 0; i < s.Ellipses; i++)
			{
				var e = Scenes.Ellipses[i];
				c.DrawOval(SKRect.Create(e[0], e[1], e[2], e[3]), this.skFills[i]);
			}

			for (int i = 0; i < s.Rectangles; i++)
			{
				var r = Scenes.Rectangles[i];
				c.DrawRect(r[0], r[1], r[2], r[3], this.skFills[i]);
			}

			for (int i = 0; i < Scenes.Polygons.Length; i++)
			{
				using var path = new SKPath();
				path.AddPoly(Cmp.SkPoints(Scenes.Polygons[i]), close: true);
				c.DrawPath(path, this.skStrokes[i]);
			}

			float ascent = -this.skFont.Metrics.Ascent;
			for (int i = 0; i < s.TextLines; i++)
			{
				c.DrawText(Scenes.TextLines[i], 10, 10 + i * Scenes.LineHeight + ascent, SKTextAlign.Left, this.skFont, this.skText);
			}

			this.target.Finish();
		}

		public void Dispose() => this.target.Dispose();
	}
}
