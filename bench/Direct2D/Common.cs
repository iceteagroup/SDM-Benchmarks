// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;
using Vortice.Direct2D1;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DirectWrite;
using Vortice.DXGI;
using Vortice.Mathematics;
using Vortice.WIC;
using D2DFactoryType = Vortice.Direct2D1.FactoryType;
using D2DPixelFormat = Vortice.DCommon.PixelFormat;
using DWriteFactoryType = Vortice.DirectWrite.FactoryType;
using FeatureLevel = Vortice.Direct3D.FeatureLevel;
using WicPixelFormat = Vortice.WIC.PixelFormat;

namespace DrawingBenchmarks;

/// <summary>
/// Process-wide set-up of the Direct2D runner.
/// </summary>
public static class Setup
{
	/// <summary>
	/// Direct2D draws on the calling thread, but its device does not: a GPU renders in parallel by nature, and WARP
	/// (the software rasterizer used when there is no GPU) runs its rasterization on its own pool of threads. Neither can
	/// be limited to one thread, so the Direct2D rows of the single-threaded suites are not single-threaded. WIC
	/// encodes and decodes on the calling thread.
	/// </summary>
	public static void SingleThreaded()
	{
		Console.WriteLine("Direct2D runner: " + D2D.Describe());
	}
}

/// <summary>
/// Which D3D11 device Direct2D renders on: BENCH_D2D_DEVICE = hardware (a real GPU, fails if there is none), warp
/// (the WARP software rasterizer) or auto (the default: a real GPU if there is one, else WARP). A "Microsoft Basic
/// Render Driver" adapter, which a GPU-less Windows VM exposes as hardware, is software and does not count as a GPU.
/// BENCH_D2D_ADAPTER (a substring of the adapter name) picks a GPU when there are several; otherwise the
/// high-performance one is used.
/// </summary>
public static class D2D
{
	private static readonly FeatureLevel[] Levels = { FeatureLevel.Level_11_1, FeatureLevel.Level_11_0, FeatureLevel.Level_10_1, FeatureLevel.Level_10_0 };
	private static readonly Lazy<ID2D1Factory1> FactoryLazy = new(() => D2D1.D2D1CreateFactory<ID2D1Factory1>(D2DFactoryType.MultiThreaded));
	private static readonly Lazy<IDWriteFactory5> DWriteLazy = new(() => DWrite.DWriteCreateFactory<IDWriteFactory5>(DWriteFactoryType.Shared));
	private static readonly Lazy<DeviceInfo> InfoLazy = new(Probe);
	private static readonly object Gate = new();

	/// <summary>Gets the process-wide multithreaded Direct2D factory (geometries, stroke styles, devices).</summary>
	public static ID2D1Factory1 Factory => FactoryLazy.Value;

	/// <summary>Gets the shared DirectWrite factory.</summary>
	public static IDWriteFactory5 DWriteFactory => DWriteLazy.Value;

	/// <summary>Gets the device that is used (resolved once per process).</summary>
	public static DeviceInfo Info => InfoLazy.Value;

	/// <summary>Gets a one-line description of the device, for the report meta.</summary>
	public static string Describe() => Info.ToString();

	/// <summary>
	/// Creates a new D3D11 device (BGRA support, for Direct2D) on the resolved adapter.
	/// </summary>
	public static ID3D11Device CreateDevice()
	{
		var info = Info;
		lock (Gate)
		{
			if (info.Warp)
			{
				D3D11.D3D11CreateDevice(IntPtr.Zero, DriverType.Warp, DeviceCreationFlags.BgraSupport, Levels, out ID3D11Device? warp).CheckError();
				return warp!;
			}

			using var adapter = FindAdapter(out _) ?? throw new InvalidOperationException("The GPU adapter disappeared.");
			D3D11.D3D11CreateDevice(adapter, DriverType.Unknown, DeviceCreationFlags.BgraSupport, Levels, out ID3D11Device? device).CheckError();
			return device!;
		}
	}

	private static DeviceInfo Probe()
	{
		string mode = (Environment.GetEnvironmentVariable("BENCH_D2D_DEVICE") ?? "auto").Trim().ToLowerInvariant();
		if (mode is not ("auto" or "hardware" or "warp" or ""))
		{
			throw new ArgumentException($"BENCH_D2D_DEVICE must be hardware, warp or auto (got '{mode}').");
		}

		if (mode != "warp")
		{
			using var adapter = FindAdapter(out string skipped);
			if (adapter != null)
			{
				var d = adapter.Description1;
				D3D11.D3D11CreateDevice(adapter, DriverType.Unknown, DeviceCreationFlags.BgraSupport, Levels, out ID3D11Device? device, out FeatureLevel level).CheckError();
				device!.Dispose();
				return new DeviceInfo(mode, false, d.Description.Trim(), d.VendorId, d.DeviceId, DriverVersion(adapter), level, (long)(ulong)d.DedicatedVideoMemory, skipped);
			}

			if (mode == "hardware")
			{
				throw new InvalidOperationException("BENCH_D2D_DEVICE=hardware, but there is no hardware GPU adapter (" + (skipped.Length > 0 ? skipped : "none found") + ").");
			}
		}

		D3D11.D3D11CreateDevice((IDXGIAdapter?)null!, DriverType.Warp, DeviceCreationFlags.BgraSupport, Levels, out ID3D11Device? warp, out FeatureLevel warpLevel).CheckError();
		using (warp)
		using (var dxgi = warp!.QueryInterface<IDXGIDevice>())
		using (var a = dxgi.GetAdapter())
		{
			var d = a.Description;
			return new DeviceInfo(mode, true, d.Description.Trim(), d.VendorId, d.DeviceId, DriverVersion(a), warpLevel, 0, string.Empty);
		}
	}

	/// <summary>Returns the GPU adapter to use, or null if there is none; <paramref name="skipped"/> lists software adapters.</summary>
	private static IDXGIAdapter1? FindAdapter(out string skipped)
	{
		var soft = new List<string>();
		var found = new List<IDXGIAdapter1>();
		using var factory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
		using var f6 = factory.QueryInterfaceOrNull<IDXGIFactory6>();
		for (uint i = 0; ; i++)
		{
			IDXGIAdapter1? a;
			if (f6 != null)
			{
				if (f6.EnumAdapterByGpuPreference(i, GpuPreference.HighPerformance, out IDXGIAdapter1? byPreference).Failure)
				{
					break;
				}

				a = byPreference;
			}
			else if (factory.EnumAdapters1(i, out a).Failure)
			{
				break;
			}

			if (a == null)
			{
				break;
			}

			var d = a.Description1;
			bool software = (d.Flags & AdapterFlags.Software) != 0 || (d.VendorId == 0x1414 && d.DeviceId == 0x8c);
			if (software)
			{
				soft.Add(d.Description.Trim() + " is software");
				a.Dispose();
				continue;
			}

			found.Add(a);
		}

		skipped = string.Join("; ", soft);
		string? want = Environment.GetEnvironmentVariable("BENCH_D2D_ADAPTER");
		var pick = string.IsNullOrWhiteSpace(want) ? found.FirstOrDefault() : found.FirstOrDefault(a => a.Description1.Description.Contains(want, StringComparison.OrdinalIgnoreCase));
		foreach (var a in found.Where(a => a != pick))
		{
			a.Dispose();
		}

		return pick;
	}

	private static string DriverVersion(IDXGIAdapter adapter)
	{
		try
		{
			if (adapter.CheckInterfaceSupport(typeof(IDXGIDevice), out long v))
			{
				return $"{(v >> 48) & 0xFFFF}.{(v >> 32) & 0xFFFF}.{(v >> 16) & 0xFFFF}.{v & 0xFFFF}";
			}
		}
		catch (SharpGen.Runtime.SharpGenException)
		{
		}

		return "unknown";
	}

	/// <summary>Converts 0xAARRGGBB to a Direct2D colour.</summary>
	public static Color4 Color(uint argb) =>
		new(((argb >> 16) & 0xFF) / 255f, ((argb >> 8) & 0xFF) / 255f, (argb & 0xFF) / 255f, (argb >> 24) / 255f);

	/// <summary>Builds one even-odd (alternate) path geometry from rings, every ring a closed filled figure.</summary>
	public static ID2D1PathGeometry1 Path(float[][] rings)
	{
		var geometry = Factory.CreatePathGeometry();
		using var sink = geometry.Open();
		sink.SetFillMode(Vortice.Direct2D1.FillMode.Alternate);
		foreach (var r in rings)
		{
			if (r.Length >= 6)
			{
				AddFigure(sink, r, closed: true);
			}
		}

		sink.Close();
		return geometry;
	}

	/// <summary>Builds a closed polygon or an open polyline geometry.</summary>
	public static ID2D1PathGeometry1 Poly(float[] xy, bool closed)
	{
		var geometry = Factory.CreatePathGeometry();
		using var sink = geometry.Open();
		AddFigure(sink, xy, closed);
		sink.Close();
		return geometry;
	}

	private static void AddFigure(ID2D1GeometrySink sink, float[] xy, bool closed)
	{
		var pts = new Vector2[xy.Length / 2 - 1];
		for (int i = 0; i < pts.Length; i++)
		{
			pts[i] = new Vector2(xy[2 * i + 2], xy[2 * i + 3]);
		}

		sink.BeginFigure(new Vector2(xy[0], xy[1]), closed ? FigureBegin.Filled : FigureBegin.Hollow);
		sink.AddLines(pts);
		sink.EndFigure(closed ? FigureEnd.Closed : FigureEnd.Open);
	}

	/// <summary>The device in use, as logged in the report meta.</summary>
	public sealed record DeviceInfo(string Mode, bool Warp, string Adapter, uint VendorId, uint DeviceId, string Driver, FeatureLevel Level, long VideoMemory, string Skipped)
	{
		/// <summary>Gets the short device kind: WARP or GPU.</summary>
		public string Kind => this.Warp ? "WARP" : "GPU";

		/// <inheritdoc/>
		public override string ToString()
		{
			string mem = this.VideoMemory > 0 ? $", {this.VideoMemory / (1 << 20)} MB dedicated" : string.Empty;
			string skipped = this.Skipped.Length > 0 ? $" (skipped: {this.Skipped})" : string.Empty;
			return $"{this.Kind} (BENCH_D2D_DEVICE={this.Mode}): {this.Adapter}, vendor 0x{this.VendorId:x4} device 0x{this.DeviceId:x4}, driver {this.Driver}, feature level {this.Level}{mem}{skipped}";
		}
	}
}

/// <summary>
/// One D3D11 device and one Direct2D device shared by several render targets (<see cref="D2DCanvas"/>), as in an
/// application with several windows: every canvas has its own device context and target, all of them render through
/// the same device and its one immediate context. Direct2D's multithreaded factory serializes its own use of that
/// context with the factory lock; every direct D3D11 call of a canvas (query, flush, copy, map) takes the same lock
/// (<see cref="ID2D1Multithread"/>.Enter/Leave), and the D3D11 device is multithread-protected
/// (<see cref="ID3D11Multithread"/>.SetMultithreadProtected) as well.
/// </summary>
public sealed class D2DSharedDevice : IDisposable
{
	private readonly ID2D1Multithread factoryLock;

	/// <summary>Creates the D3D11 device (on the resolved adapter) and the Direct2D device.</summary>
	public D2DSharedDevice()
	{
		this.Device = D2D.CreateDevice();
		// Vortice caches the immediate context wrapper per device: it is shared by every canvas and not disposed here.
		using (var mt = this.Device.ImmediateContext.QueryInterfaceOrNull<ID3D11Multithread>())
		{
			mt?.SetMultithreadProtected(true);
		}

		using (var dxgi = this.Device.QueryInterface<IDXGIDevice>())
		{
			this.Device2D = D2D.Factory.CreateDevice(dxgi);
		}

		this.factoryLock = D2D.Factory.QueryInterface<ID2D1Multithread>();
		if (!this.factoryLock.MultithreadProtected)
		{
			throw new InvalidOperationException("The Direct2D factory is not multithreaded.");
		}
	}

	/// <summary>Gets the shared D3D11 device.</summary>
	public ID3D11Device Device { get; }

	/// <summary>Gets the shared Direct2D device.</summary>
	public ID2D1Device Device2D { get; }

	/// <summary>Takes the Direct2D factory lock (before a direct D3D11 call on the shared immediate context).</summary>
	public void Enter() => this.factoryLock.Enter();

	/// <summary>Releases the Direct2D factory lock.</summary>
	public void Leave() => this.factoryLock.Leave();

	/// <inheritdoc/>
	public void Dispose()
	{
		this.factoryLock.Dispose();
		this.Device2D.Dispose();
		this.Device.Dispose();
	}
}

/// <summary>
/// One Direct2D render target: a D3D11 device and a Direct2D device (its own, or a <see cref="D2DSharedDevice"/>), a
/// device context on it (always its own), rendering into a B8G8R8A8 premultiplied D3D11 texture of the canvas size
/// (bound as the context's target bitmap), plus a staging texture and a CPU buffer for the readback, and an event
/// query to wait for the GPU.
/// </summary>
public sealed class D2DCanvas : IDisposable
{
	private readonly ID3D11DeviceContext immediate;
	private readonly ID2D1Device device2d;
	private readonly ID3D11Query query;
	private readonly D2DSharedDevice? shared;
	private ID3D11Texture2D target = null!;
	private ID3D11Texture2D? staging;
	private ID2D1Bitmap1 bitmap = null!;

	/// <summary>Creates a canvas of the given size on its own new device, or on <paramref name="shared"/>.</summary>
	public D2DCanvas(int width, int height, D2DSharedDevice? shared = null)
	{
		this.shared = shared;
		this.Device = shared?.Device ?? D2D.CreateDevice();
		this.immediate = this.Device.ImmediateContext;
		if (shared != null)
		{
			this.device2d = shared.Device2D;
		}
		else
		{
			using var dxgi = this.Device.QueryInterface<IDXGIDevice>();
			this.device2d = D2D.Factory.CreateDevice(dxgi);
		}

		this.Context = this.device2d.CreateDeviceContext(DeviceContextOptions.None);
		this.Context.AntialiasMode = AntialiasMode.PerPrimitive;
		this.Context.TextAntialiasMode = Vortice.Direct2D1.TextAntialiasMode.Grayscale;
		this.query = this.Device.CreateQuery(new QueryDescription(QueryType.Event, QueryFlags.None));
		this.Resize(width, height);
	}

	/// <summary>Gets the D3D11 device.</summary>
	public ID3D11Device Device { get; }

	/// <summary>Gets the Direct2D device context.</summary>
	public ID2D1DeviceContext Context { get; }

	/// <summary>Gets the canvas width.</summary>
	public int Width { get; private set; }

	/// <summary>Gets the canvas height.</summary>
	public int Height { get; private set; }

	/// <summary>Gets the CPU copy of the canvas (BGRA premultiplied, Width * 4 bytes per row) after <see cref="EndReadback"/>.</summary>
	public byte[] Pixels { get; private set; } = Array.Empty<byte>();

	/// <summary>(Re)creates the target texture and its bitmap; the staging texture and the CPU buffer are created by the first readback.</summary>
	public void Resize(int width, int height)
	{
		this.ReleaseTarget();
		this.Width = width;
		this.Height = height;
		var desc = new Texture2DDescription(Format.B8G8R8A8_UNorm, (uint)width, (uint)height, 1, 1, BindFlags.RenderTarget | BindFlags.ShaderResource, ResourceUsage.Default, CpuAccessFlags.None, 1, 0, ResourceOptionFlags.None);
		this.target = this.Device.CreateTexture2D(desc);
		using (var surface = this.target.QueryInterface<IDXGISurface>())
		{
			var props = new BitmapProperties1(new D2DPixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96, 96, BitmapOptions.Target | BitmapOptions.CannotDraw);
			this.bitmap = this.Context.CreateBitmapFromDxgiSurface(surface, props);
		}

		this.Context.Target = this.bitmap;
		this.Pixels = Array.Empty<byte>();
	}

	/// <summary>Gets the target bitmap (the texture the context draws into).</summary>
	public ID2D1Bitmap1 TargetBitmap => this.bitmap;

	/// <summary>BeginDraw and clear to white (unless <paramref name="clear"/> is false); returns the context.</summary>
	public ID2D1DeviceContext Begin(bool clear = true)
	{
		var c = this.Context;
		c.BeginDraw();
		c.Transform = Matrix3x2.Identity;
		if (clear)
		{
			c.Clear(new Color4(1f, 1f, 1f, 1f));
		}

		return c;
	}

	/// <summary>EndDraw, then flush the D3D11 context and wait (event query, spin/yield) until the GPU has finished.</summary>
	public void EndAndWait()
	{
		this.Context.EndDraw().CheckError();
		this.Enter();
		try
		{
			this.immediate.End(this.query);
			this.immediate.Flush();
		}
		finally
		{
			this.Leave();
		}

		this.Wait();
	}

	/// <summary>
	/// EndDraw, copy the target into the staging texture, Map (waits for the GPU), copy the rows into
	/// <see cref="Pixels"/>, Unmap. On a shared device the copy is followed by an event query, waited for outside the
	/// lock, so that Map does not block the other canvases while holding it.
	/// </summary>
	public void EndReadback()
	{
		this.Context.EndDraw().CheckError();
		if (this.staging == null)
		{
			// Created on first use, so that draw-only canvases (many workers at 4K) do not hold them.
			var stagingDesc = new Texture2DDescription(Format.B8G8R8A8_UNorm, (uint)this.Width, (uint)this.Height, 1, 1, BindFlags.None, ResourceUsage.Staging, CpuAccessFlags.Read, 1, 0, ResourceOptionFlags.None);
			this.staging = this.Device.CreateTexture2D(stagingDesc);
			this.Pixels = new byte[this.Width * this.Height * 4];
		}

		MappedSubresource map;
		this.Enter();
		try
		{
			this.immediate.CopyResource(this.staging, this.target);
			if (this.shared != null)
			{
				this.immediate.End(this.query);
				this.immediate.Flush();
			}
			else
			{
				map = this.immediate.Map(this.staging, 0, MapMode.Read, Vortice.Direct3D11.MapFlags.None);
				this.CopyRows(map);
				return;
			}
		}
		finally
		{
			this.Leave();
		}

		this.Wait();
		this.Enter();
		try
		{
			map = this.immediate.Map(this.staging, 0, MapMode.Read, Vortice.Direct3D11.MapFlags.None);
		}
		finally
		{
			this.Leave();
		}

		// The staging texture stays mapped while the other canvases use the context; only Map and Unmap need the lock.
		this.CopyRows(map, unmap: false);
		this.Enter();
		try
		{
			this.immediate.Unmap(this.staging, 0);
		}
		finally
		{
			this.Leave();
		}
	}

	private void CopyRows(MappedSubresource map, bool unmap = true)
	{
		try
		{
			int row = this.Width * 4;
			for (int y = 0; y < this.Height; y++)
			{
				Marshal.Copy(map.DataPointer + (nint)(y * (long)map.RowPitch), this.Pixels, y * row, row);
			}
		}
		finally
		{
			if (unmap)
			{
				this.immediate.Unmap(this.staging, 0);
			}
		}
	}

	/// <summary>Spins (and yields) until the event query has completed; on a shared device every poll takes the lock.</summary>
	private void Wait()
	{
		var spin = default(SpinWait);
		while (true)
		{
			this.Enter();
			bool done;
			try
			{
				done = this.immediate.IsDataAvailable(this.query);
			}
			finally
			{
				this.Leave();
			}

			if (done)
			{
				return;
			}

			spin.SpinOnce(-1);
		}
	}

	private void Enter() => this.shared?.Enter();

	private void Leave() => this.shared?.Leave();

	/// <summary>Reads the canvas back and saves it as PNG (WIC).</summary>
	public void SavePng(string path)
	{
		// The last operation may have been draw-only: draw nothing, read back what the target holds.
		this.Context.BeginDraw();
		this.EndReadback();
		Wic.SavePng(this.Pixels, this.Width, this.Height, path);
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		this.Context.Target = null;
		this.ReleaseTarget();
		this.query.Dispose();
		this.Context.Dispose();
		if (this.shared == null)
		{
			// On a shared device the immediate context wrapper is the device's, shared by all canvases.
			this.immediate.Dispose();
			this.device2d.Dispose();
			this.Device.Dispose();
		}
	}

	private void ReleaseTarget()
	{
		this.bitmap?.Dispose();
		this.staging?.Dispose();
		this.staging = null;
		this.target?.Dispose();
	}
}

/// <summary>
/// DirectWrite text: the benchmark font (Arial on Windows, see <see cref="Inputs.FontFamily"/>) at 16 px. With
/// BENCH_FONT_FILE set, the font is loaded from that file into a custom DirectWrite font collection.
/// </summary>
public sealed class D2DText : IDisposable
{
	private readonly IDWriteFontCollection? custom;

	/// <summary>Creates the text format and the font face (<paramref name="size"/> px, default the suites' 16 px).</summary>
	public D2DText(bool underlineStrikeout = false, float size = Scenes.FontPixels)
	{
		this.Size = size;
		var dw = D2D.DWriteFactory;
		string family = Inputs.FontFamily;
		IDWriteFontCollection collection;
		if (Environment.GetEnvironmentVariable("BENCH_FONT_FILE") is { Length: > 0 } file && File.Exists(file))
		{
			using var builder = dw.CreateFontSetBuilder();
			using var fontFile = dw.CreateFontFileReference(file);
			builder.AddFontFile(fontFile);
			using var set = builder.CreateFontSet();
			this.custom = dw.CreateFontCollectionFromFontSet(set);
			collection = this.custom;
			using var fam0 = collection.GetFontFamily(0);
			using var names = fam0.FamilyNames;
			family = names.GetString(0);
		}
		else
		{
			collection = dw.GetSystemFontCollection(false);
		}

		if (!collection.FindFamilyName(family, out uint index))
		{
			throw new InvalidOperationException($"DirectWrite: font family '{family}' not found.");
		}

		using (var fam = collection.GetFontFamily(index))
		using (var font = fam.GetFirstMatchingFont(FontWeight.Normal, FontStretch.Normal, Vortice.DirectWrite.FontStyle.Normal))
		{
			this.Face = font.CreateFontFace();
		}

		this.Format = dw.CreateTextFormat(family, collection, FontWeight.Normal, Vortice.DirectWrite.FontStyle.Normal, FontStretch.Normal, size, "en-us");
		this.Format.WordWrapping = WordWrapping.NoWrap;
		var m = this.Face.Metrics;
		this.Ascent = m.Ascent * size / m.DesignUnitsPerEm;
		this.UnderlineStrikeout = underlineStrikeout;
		if (this.custom == null)
		{
			collection.Dispose();
		}
	}

	/// <summary>Gets the text size in pixels.</summary>
	public float Size { get; }

	/// <summary>
	/// Gets the left inset of System.Drawing's DrawString and GraphicsPath.AddString with StringFormat.GenericDefault
	/// (1/6 em): added to the x of every Direct2D text line, so that the glyphs land where System.Drawing puts them.
	/// </summary>
	public float Inset => this.Size / 6f;

	/// <summary>Gets the text format (no wrapping).</summary>
	public IDWriteTextFormat Format { get; }

	/// <summary>Gets the font face (glyph outlines).</summary>
	public IDWriteFontFace Face { get; }

	/// <summary>Gets the ascent in pixels.</summary>
	public float Ascent { get; }

	/// <summary>Gets a value indicating whether lines are drawn with underline and strikethrough.</summary>
	public bool UnderlineStrikeout { get; }

	/// <summary>Draws one line with its top-left at (x, y), as DrawString does.</summary>
	public void DrawLine(ID2D1DeviceContext c, string text, float x, float y, ID2D1Brush brush)
	{
		if (this.UnderlineStrikeout)
		{
			using var layout = D2D.DWriteFactory.CreateTextLayout(text, this.Format, 4096, 256);
			var range = new TextRange(0, (uint)text.Length);
			layout.SetUnderline(true, range);
			layout.SetStrikethrough(true, range);
			c.DrawTextLayout(new Vector2(x + Inset, y), layout, brush, DrawTextOptions.None);
			return;
		}

		c.DrawText(text, this.Format, new Rect(x + Inset, y, 4096, 256), brush, DrawTextOptions.None);
	}

	/// <summary>
	/// The outline of one line as a path geometry (glyph indices and design advances from the font face, then
	/// IDWriteFontFace.GetGlyphRunOutline), with the baseline origin at (0, 0); the caller positions it.
	/// </summary>
	public ID2D1PathGeometry1 Outline(string text)
	{
		var codePoints = new uint[text.Length];
		for (int i = 0; i < text.Length; i++)
		{
			codePoints[i] = text[i];
		}

		ushort[] glyphs = this.Face.GetGlyphIndices(codePoints);
		var metrics = this.Face.GetDesignGlyphMetrics(glyphs, false);
		float scale = this.Size / this.Face.Metrics.DesignUnitsPerEm;
		var advances = new float[glyphs.Length];
		for (int i = 0; i < glyphs.Length; i++)
		{
			advances[i] = metrics[i].AdvanceWidth * scale;
		}

		var geometry = D2D.Factory.CreatePathGeometry();
		using var sink = geometry.Open();
		this.Face.GetGlyphRunOutline(this.Size, glyphs, advances, null!, false, false, sink);
		sink.Close();
		return geometry;
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		this.Format.Dispose();
		this.Face.Dispose();
		this.custom?.Dispose();
	}
}

/// <summary>
/// Windows Imaging Component helpers: JPEG encode at a quality, PNG save of a canvas.
/// </summary>
public static class Wic
{
	private static readonly Lazy<IWICImagingFactory> Shared = new(() => new IWICImagingFactory());

	/// <summary>Gets a shared WIC imaging factory (WIC factories are free-threaded).</summary>
	public static IWICImagingFactory Factory => Shared.Value;

	/// <summary>
	/// Encodes a bitmap source as JPEG into <paramref name="output"/>: ImageQuality = quality / 100, the encoder's
	/// default 4:2:0 chroma subsampling, no metadata. WriteSource converts the source format when needed.
	/// </summary>
	public static void SaveJpeg(IWICImagingFactory factory, IWICBitmapSource source, Stream output, int quality)
	{
		using var encoder = factory.CreateEncoder(ContainerFormat.Jpeg, output, BitmapEncoderCacheOption.NoCache);
		using var frame = encoder.CreateNewFrame(out var options);
		using (options)
		{
			options.Set("ImageQuality", quality / 100f);
			frame.Initialize(options).CheckError();
		}

		var size = source.Size;
		frame.SetSize((uint)size.Width, (uint)size.Height).CheckError();
		var format = WicPixelFormat.Format24bppBGR;
		frame.SetPixelFormat(ref format);
		frame.WriteSource(source).CheckError();
		frame.Commit();
		encoder.Commit();
	}

	/// <summary>Saves a BGRA buffer (opaque canvas) as PNG.</summary>
	public static void SavePng(byte[] bgra, int width, int height, string path)
	{
		Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path))!);
		using var file = File.Create(path);
		using var encoder = Factory.CreateEncoder(ContainerFormat.Png, file, BitmapEncoderCacheOption.NoCache);
		using var frame = encoder.CreateNewFrame(out var options);
		using (options)
		{
			frame.Initialize(options).CheckError();
		}

		frame.SetSize((uint)width, (uint)height).CheckError();
		var format = WicPixelFormat.Format32bppBGRA;
		frame.SetPixelFormat(ref format);
		frame.WritePixels((uint)height, (uint)(width * 4), bgra).CheckError();
		frame.Commit();
		encoder.Commit();
	}
}
