// Copyright (c) Ice Tea Group LLC.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks;

/// <summary>
/// Concurrent throughput: one operation runs one unit of work on each of N dedicated worker threads at the same time,
/// every worker with its own objects (only immutable inputs are shared). Units: LoadResizeSave of one 2892x2496 photo
/// (to 150 px, JPEG q75) and DrawScene (<see cref="Scenes.ThroughputScene"/> on its own 800x600 canvas), on 1, 2 and 4
/// workers; and the UI workloads (<see cref="ThroughputCases.UiWorkloads"/>: one UiFrame frame per worker, every
/// worker with its own canvas, Graphics, scene and painter; DataGrid scrolls every frame) on 1, 2, 4, 8 and 16 workers
/// (not on Android). The report turns the mean into frames (units) per second (workers / mean), the scaling against
/// one worker, and allocated bytes per unit.
/// </summary>
public class Throughput : ISaveOutput
{
	private WorkerPool pool = null!;
	private Worker[] workers = Array.Empty<Worker>();
	private Action<int> unit = null!;
#if !BENCH_ANDROID
	private SdUiWorker[] ui = Array.Empty<SdUiWorker>();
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
		this.unit = this.Workload == "LoadResizeSave"
			? i => this.workers[i].LoadResizeSave(photo)
			: i => this.workers[i].DrawScene();
#if !BENCH_ANDROID
		if (ThroughputCases.IsUi(this.Workload))
		{
			string uiCase = ThroughputCases.UiCase(this.Workload);
			this.ui = Enumerable.Range(0, this.Workers).Select(_ => new SdUiWorker(uiCase)).ToArray();
			this.unit = i => this.ui[i].Frame();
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

	/// <summary>One unit of work on every worker, concurrently.</summary>
	[Benchmark]
	public void SystemDrawing() => this.pool.Run(this.unit);

#if BENCH_PROGPU
	/// <summary>The same operation, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void ProGPU_Readback() => Sd.WithReadback(this.SystemDrawing);
#elif BENCH_SDM_GPU
	/// <summary>The same operation with GpuMode.Full, completed by reading the pixels back into memory (<see cref="Sd.Finish"/>).</summary>
	[Benchmark]
	public void SDM_Full_Readback() => Sd.WithReadback(this.SystemDrawing);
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

		ThroughputCases.ReportWorkerFrames($"SystemDrawing {this.Workload} x{this.Workers}", this.ui.Length, i => this.ui[i].Pixels());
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
		private readonly Bitmap canvas = Sd.Canvas(Scenes.Width, Scenes.Height);
		private readonly Graphics g;
		private readonly Font font = new(Inputs.FontFamily, Scenes.FontPixels, FontStyle.Regular, GraphicsUnit.Pixel);
		private readonly SolidBrush[] fills = Scenes.Colors.Select(c => new SolidBrush(Sd.Argb((c & 0xFFFFFF) | 0x80000000))).ToArray();
		private readonly Pen[] pens = Scenes.Colors.Take(100).Select(c => new Pen(Sd.Argb(c), 3)).ToArray();
		private readonly PointF[][] polygons = Scenes.Polygons.Select(Sd.Points).ToArray();
		private readonly SolidBrush text = new(Color.Black);

		public Worker()
		{
			this.g = Sd.Antialiased(this.canvas);
			this.g.TextRenderingHint = TextRenderingHint.AntiAlias;
		}

		public void LoadResizeSave(string file)
		{
			using var source = new Bitmap(file);
			var (w, h) = Inputs.FitInside(source.Width, source.Height);
			using var thumb = new Bitmap(w, h, PixelFormat.Format24bppRgb);
			using (var tg = Graphics.FromImage(thumb))
			using (var attributes = new ImageAttributes())
			{
				tg.InterpolationMode = InterpolationMode.HighQualityBicubic;
				tg.PixelOffsetMode = PixelOffsetMode.HighQuality;
				tg.CompositingMode = CompositingMode.SourceCopy;
				attributes.SetWrapMode(WrapMode.TileFlipXY);
				tg.DrawImage(source, new Rectangle(0, 0, w, h), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
			}

			this.output.SetLength(0);
			Sd.SaveJpeg(thumb, this.output, 75);
		}

		public void DrawScene()
		{
			var s = Scenes.ThroughputScene;
			this.g.Clear(Color.White);
			for (int i = 0; i < s.Ellipses; i++)
			{
				var e = Scenes.Ellipses[i];
				this.g.FillEllipse(this.fills[i], e[0], e[1], e[2], e[3]);
			}

			for (int i = 0; i < s.Rectangles; i++)
			{
				var r = Scenes.Rectangles[i];
				this.g.FillRectangle(this.fills[i], r[0], r[1], r[2], r[3]);
			}

			for (int i = 0; i < this.polygons.Length; i++)
			{
				this.g.DrawPolygon(this.pens[i], this.polygons[i]);
			}

			for (int i = 0; i < s.TextLines; i++)
			{
				this.g.DrawString(Scenes.TextLines[i], this.font, this.text, 10, 10 + i * Scenes.LineHeight);
			}

			Sd.Finish(this.canvas, this.g);
		}

		public void Dispose()
		{
			this.g.Dispose();
			this.canvas.Dispose();
			this.font.Dispose();
		}
	}
}
