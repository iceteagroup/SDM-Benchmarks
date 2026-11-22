// Copyright (c) Ice Tea Group LLC.

using System;
using System.IO;
using System.Linq;
using System.Numerics;
using BenchmarkDotNet.Attributes;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using Vortice.WIC;

namespace DrawingBenchmarks;

/// <summary>
/// Concurrent throughput for Direct2D and WIC: the same units as the System.Drawing suite (DrawScene on 1, 2 or 4
/// workers, the UI workloads, one UiFrame frame per worker, on 1, 2, 4, 8 and 16 workers), in two threading modes, each
/// with a draw-only and a readback variant:
/// <list type="bullet">
/// <item><c>Direct2D_PerDevice</c>: every worker has its own D3D11 device, Direct2D device and device context, all
/// created from the one multithreaded Direct2D factory: independent renderers that share nothing but the factory (and
/// the GPU).</item>
/// <item><c>Direct2D_SharedDevice</c>: one D3D11 device and one Direct2D device (<see cref="D2DSharedDevice"/>) for
/// all workers, each worker with its own device context and target: one application with several windows. All workers
/// submit through the device's one immediate context, under the factory lock.</item>
/// </list>
/// LoadResizeSave: WIC, every worker with its own WIC factory. Direct2D runs only DrawScene and the UI workloads, WIC
/// only LoadResizeSave; BENCH_D2D_THREADING=per|shared|both selects the modes (<see cref="D2DCases.Applies"/>).
/// </summary>
public class Throughput : ISaveOutput
{
	private WorkerPool pool = null!;
	private Worker[] workers = Array.Empty<Worker>();
	private D2DSharedDevice? shared;
	private Action<int> draw = null!;
	private Action<int> readback = null!;
	private Action<int> lrs = null!;

	/// <summary>Gets or sets the number of parallel workers.</summary>
	[Params(1, 2, 4, 8, 16)]
	public int Workers { get; set; }

	/// <summary>Gets or sets the unit of work.</summary>
	[Params("LoadResizeSave", "DrawScene", "WindowFrame", "WindowFrame4K", "WindowFrameZoom2", "DataGrid", "OpacityLayers", "Effects")]
	public string Workload { get; set; } = string.Empty;

	/// <summary>Starts the workers; each one creates its own device (and WIC factory).</summary>
	[GlobalSetup(Targets = new[] { nameof(Direct2D_PerDevice), nameof(Direct2D_PerDevice_Readback), nameof(WIC) })]
	public void SetupPerDevice() => this.Setup(sharedDevice: false);

	/// <summary>Starts the workers on one shared device.</summary>
	[GlobalSetup(Targets = new[] { nameof(Direct2D_SharedDevice), nameof(Direct2D_SharedDevice_Readback) })]
	public void SetupSharedDevice() => this.Setup(sharedDevice: true);

	/// <summary>Stops the workers and releases their objects.</summary>
	[GlobalCleanup]
	public void GlobalCleanup()
	{
		this.pool?.Dispose();
		foreach (var w in this.workers)
		{
			w.Dispose();
		}

		this.workers = Array.Empty<Worker>();
		this.shared?.Dispose();
		this.shared = null;
	}

	/// <summary>Per device: draw, EndDraw, flush and wait, on every worker.</summary>
	[Benchmark]
	public void Direct2D_PerDevice() => this.pool.Run(this.draw);

	/// <summary>Per device: draw and read back into a CPU buffer, on every worker.</summary>
	[Benchmark]
	public void Direct2D_PerDevice_Readback() => this.pool.Run(this.readback);

	/// <summary>Shared device: draw, EndDraw, flush and wait, on every worker.</summary>
	[Benchmark]
	public void Direct2D_SharedDevice() => this.pool.Run(this.draw);

	/// <summary>Shared device: draw and read back into a CPU buffer, on every worker.</summary>
	[Benchmark]
	public void Direct2D_SharedDevice_Readback() => this.pool.Run(this.readback);

	/// <summary>LoadResizeSave on every worker with WIC.</summary>
	[Benchmark]
	public void WIC() => this.pool.Run(this.lrs);

	/// <summary>
	/// Check: compares every worker's frame (read back) with worker 0's, and with one worker saves the frame (one
	/// frame per UI workload, to compare with the other engines).
	/// </summary>
	public void SaveOutput(string path)
	{
		if (!ThroughputCases.IsUi(this.Workload) || this.workers.Length == 0)
		{
			return;
		}

		ThroughputCases.ReportWorkerFrames($"Direct2D ({(this.shared != null ? "shared" : "per")} device) {this.Workload} x{this.Workers}", this.Workers, i => this.workers[i].ReadBack());
		if (this.Workers == 1)
		{
			this.workers[0].Save(path);
		}
	}

	private void Setup(bool sharedDevice)
	{
		this.pool = new WorkerPool(this.Workers);
		bool scene = this.Workload == "DrawScene";
		string? ui = ThroughputCases.IsUi(this.Workload) ? ThroughputCases.UiCase(this.Workload) : null;
		if (sharedDevice && (scene || ui != null))
		{
			this.shared = new D2DSharedDevice();
		}

		this.workers = Enumerable.Range(0, this.Workers).Select(_ => new Worker(scene, ui, this.shared)).ToArray();
		string photo = Inputs.ThroughputPhoto;
		this.draw = ui != null ? i => this.workers[i].UiFrame(readback: false) : i => this.workers[i].DrawScene(readback: false);
		this.readback = ui != null ? i => this.workers[i].UiFrame(readback: true) : i => this.workers[i].DrawScene(readback: true);
		this.lrs = i => this.workers[i].LoadResizeSave(photo);
	}

	/// <summary>
	/// Per-worker state: nothing is shared between workers but the Direct2D and DirectWrite factories (and, in the
	/// shared-device mode, the D3D11 and Direct2D devices). The UI scene is the worker's own (DataGrid scrolls it).
	/// </summary>
	private sealed class Worker : IDisposable
	{
		private readonly MemoryStream output = new();
		private readonly IWICImagingFactory wic = new();
		private readonly D2DCanvas? canvas;
		private readonly D2DText? text;
		private readonly ID2D1SolidColorBrush[] fills = Array.Empty<ID2D1SolidColorBrush>();
		private readonly ID2D1SolidColorBrush[] strokes = Array.Empty<ID2D1SolidColorBrush>();
		private readonly ID2D1SolidColorBrush? black;
		private readonly UiScene? ui;
		private readonly D2DUiPainter? painter;
		private int frame;

		public Worker(bool scene, string? uiCase, D2DSharedDevice? shared)
		{
			if (uiCase != null)
			{
				this.ui = UiScenes.Create(uiCase);
				this.canvas = new D2DCanvas(this.ui.Width, this.ui.Height, shared);
				this.painter = new D2DUiPainter(this.canvas);
				return;
			}

			if (!scene)
			{
				return;
			}

			this.canvas = new D2DCanvas(Scenes.Width, Scenes.Height, shared);
			var c = this.canvas.Context;
			this.text = new D2DText();
			var s = Scenes.ThroughputScene;
			this.fills = Scenes.Colors.Take(Math.Max(s.Ellipses, s.Rectangles)).Select(x => c.CreateSolidColorBrush(D2D.Color((x & 0xFFFFFF) | 0x80000000))).ToArray();
			this.strokes = Scenes.Colors.Take(100).Select(x => c.CreateSolidColorBrush(D2D.Color(x))).ToArray();
			this.black = c.CreateSolidColorBrush(D2D.Color(0xFF000000));
		}

		public void LoadResizeSave(string file)
		{
			this.output.SetLength(0);
			WicOps.LoadResizeSave(this.wic, file, this.output);
		}

		public void UiFrame(bool readback)
		{
			if (this.ui!.Grid != null)
			{
				UiScenes.SetScroll(this.ui, this.frame++);
			}

			this.painter!.Paint(this.ui!.Items, 0, this.ui.Items.Count, this.canvas!.Begin());
			if (readback)
			{
				this.canvas.EndReadback();
			}
			else
			{
				this.canvas.EndAndWait();
			}
		}

		/// <summary>Reads the target back (after a draw-only frame too) and returns the canvas's pixel buffer.</summary>
		public byte[] ReadBack()
		{
			this.canvas!.Context.BeginDraw();
			this.canvas.EndReadback();
			return this.canvas.Pixels;
		}

		public void Save(string path) => this.canvas!.SavePng(path);

		public void DrawScene(bool readback)
		{
			var s = Scenes.ThroughputScene;
			var c = this.canvas!.Begin();
			for (int i = 0; i < s.Ellipses; i++)
			{
				var e = Scenes.Ellipses[i];
				c.FillEllipse(new Ellipse(new Vector2(e[0] + e[2] / 2, e[1] + e[3] / 2), e[2] / 2, e[3] / 2), this.fills[i]);
			}

			for (int i = 0; i < s.Rectangles; i++)
			{
				var r = Scenes.Rectangles[i];
				c.FillRectangle(new Rect(r[0], r[1], r[2], r[3]), this.fills[i]);
			}

			for (int i = 0; i < Scenes.Polygons.Length; i++)
			{
				using var polygon = D2D.Poly(Scenes.Polygons[i], closed: true);
				c.DrawGeometry(polygon, this.strokes[i], 3f);
			}

			for (int i = 0; i < s.TextLines; i++)
			{
				this.text!.DrawLine(c, Scenes.TextLines[i], 10, 10 + i * Scenes.LineHeight, this.black!);
			}

			if (readback)
			{
				this.canvas.EndReadback();
			}
			else
			{
				this.canvas.EndAndWait();
			}
		}

		public void Dispose()
		{
			foreach (var b in this.fills.Concat(this.strokes))
			{
				b.Dispose();
			}

			this.black?.Dispose();
			this.text?.Dispose();
			this.painter?.Dispose();
			this.canvas?.Dispose();
			this.wic.Dispose();
		}
	}
}
