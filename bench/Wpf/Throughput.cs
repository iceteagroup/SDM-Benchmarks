// Copyright (c) Ice Tea Group LLC.

using System;
using BenchmarkDotNet.Attributes;

namespace DrawingBenchmarks;

/// <summary>
/// Concurrent throughput for WPF (software path): the UI workloads of the Throughput suite (one UiFrame frame per
/// worker, on 1, 2, 4, 8 and 16 workers). Every worker is a dedicated STA thread (<see cref="WorkerPool"/> with
/// sta = true) that creates its own scene, painter (visuals, frozen brushes, pens, geometries) and RenderTargetBitmap,
/// so all its WPF objects belong to its own Dispatcher; nothing is shared between workers. Each frame is rendered by
/// WPF's software rasterizer on the worker's thread (RenderTargetBitmap.Render) and copied out (CopyPixels).
/// LoadResizeSave and DrawScene are not measured for WPF.
/// </summary>
public class Throughput : ISaveOutput
{
	private WorkerPool pool = null!;
	private Worker[] workers = Array.Empty<Worker>();

	/// <summary>Gets or sets the number of parallel workers.</summary>
	[Params(1, 2, 4, 8, 16)]
	public int Workers { get; set; }

	/// <summary>Gets or sets the unit of work (the UI workloads only).</summary>
	[Params("WindowFrame", "WindowFrame4K", "WindowFrameZoom2", "DataGrid", "OpacityLayers", "Effects")]
	public string Workload { get; set; } = string.Empty;

	/// <summary>Starts the STA workers; each one builds its own WPF objects on its own thread.</summary>
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.pool = new WorkerPool(this.Workers, sta: true);
		this.workers = new Worker[this.Workers];
		string ui = ThroughputCases.UiCase(this.Workload);
		this.pool.Run(i => this.workers[i] = new Worker(ui));
	}

	/// <summary>Stops the workers.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.pool?.Dispose();
		this.workers = Array.Empty<Worker>();
	}

	/// <summary>One frame on every worker: rebuild the visual, RenderTargetBitmap.Render, CopyPixels.</summary>
	[Benchmark]
	public void WPF_Software() => this.pool.Run(i => this.workers[i].Frame());

	/// <summary>Check: compares every worker's last frame with worker 0's; with one worker saves the frame.</summary>
	public void SaveOutput(string path)
	{
		if (this.workers.Length == 0)
		{
			return;
		}

		ThroughputCases.ReportWorkerFrames($"WPF (software) {this.Workload} x{this.Workers}", this.Workers, i => this.workers[i].Canvas.Pixels);
		if (this.Workers == 1)
		{
			this.workers[0].Canvas.SavePng(path);
		}
	}

	/// <summary>Per-worker state, created on (and owned by) the worker's STA thread.</summary>
	private sealed class Worker
	{
		private readonly UiScene scene;
		private readonly WpfUiPainter painter;
		private int frame;

		public Worker(string uiCase)
		{
			this.scene = UiScenes.Create(uiCase);
			this.painter = new WpfUiPainter(this.scene.Width, this.scene.Height);
			this.Canvas = new WpfCanvas(this.scene.Width, this.scene.Height);
		}

		public WpfCanvas Canvas { get; }

		public void Frame()
		{
			if (this.scene.Grid != null)
			{
				UiScenes.SetScroll(this.scene, this.frame++);
			}

			this.painter.Paint(this.scene);
			this.Canvas.Render(this.painter.Root);
		}
	}
}
