// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using SharpVk;
using SkiaSharp;
using Vortice.Direct3D;
using Vortice.Direct3D12;
using Vortice.DXGI;

namespace DrawingBenchmarks;

/// <summary>
/// Process-wide set-up of the SkiaSharp GPU runner.
/// </summary>
public static class Setup
{
	/// <summary>
	/// Skia records on the calling thread. SKGraphics.Init lets its CPU part (glyphs, paths, image codecs) use the vector
	/// instructions of the processor.
	/// </summary>
	public static void SingleThreaded() => SKGraphics.Init();
}

/// <summary>
/// SkiaSharp and the device its GPU backend renders on.
/// </summary>
public static class SkiaGpuInfo
{
	private static readonly Lazy<string> Adapter = new(() =>
	{
		using var context = new SkiaGpuContext();
		return context.Adapter;
	});

	/// <summary>Gets the graphics API: Direct3D 12 on Windows, Metal on macOS, Vulkan elsewhere.</summary>
	public static string Api => OperatingSystem.IsWindows() ? "Direct3D 12" : OperatingSystem.IsMacOS() ? "Metal" : "Vulkan";

	/// <summary>Gets the kind of device: "GPU", or "software" (Mesa llvmpipe, VROOOM, WARP).</summary>
	public static string Kind =>
		new[] { "llvmpipe", "VROOOM", "Basic Render" }.Any(s => Adapter.Value.Contains(s, StringComparison.OrdinalIgnoreCase)) ? "software" : "GPU";

	/// <summary>Describes the version and the device in one line.</summary>
	public static string Describe() => $"SkiaSharp {typeof(SKBitmap).Assembly.GetName().Version}, Ganesh; {Kind}: {Adapter.Value} ({Api})";

	/// <summary>Returns whether a case applies: LoadResizeSave does not draw on a canvas and is the same on the CPU.</summary>
	public static bool Applies(IReadOnlyDictionary<string, object?> parameters) =>
		!(parameters.TryGetValue("Workload", out object? w) && w is "LoadResizeSave");

	/// <summary>Names the rows after the GPU variants and adds the device to their notes.</summary>
	public static void Finish(List<ResultRow> rows)
	{
		string note = $"device: {Kind} ({Adapter.Value}), {Api}";
		foreach (var r in rows)
		{
			r.Impl = r.Impl.Replace("SkiaSharp", "SkiaSharp GPU", StringComparison.Ordinal);
			r.Note = r.Note == null ? note : r.Note + "; " + note;
		}
	}
}

/// <summary>
/// No memory suite: GPU memory is invisible to the process counters.
/// </summary>
internal static class MemoryCases
{
	/// <summary>Returns no cases.</summary>
	public static IReadOnlyList<MemoryCase> All() => Array.Empty<MemoryCase>();
}

/// <summary>
/// A Skia GPU context with its own device queue: Direct3D 12 on the adapter Windows ranks fastest, Metal on the
/// default GPU of a Mac, or the first Vulkan device.
/// </summary>
internal sealed class SkiaGpuContext : IDisposable
{
	private readonly GRContext context;
	private readonly List<IDisposable> owned = new();

	static SkiaGpuContext()
	{
		// SharpVk loads libdl.so, which exists only with the development packages of glibc.
		if (OperatingSystem.IsLinux())
		{
			NativeLibrary.SetDllImportResolver(typeof(Instance).Assembly, (name, _, _) => name == "libdl.so" ? NativeLibrary.Load("libdl.so.2") : IntPtr.Zero);
		}
	}

	public SkiaGpuContext() => this.context =
		OperatingSystem.IsWindows() ? this.CreateDirect3D() : OperatingSystem.IsMacOS() ? this.CreateMetal() : this.CreateVulkan();

	/// <summary>Gets the name of the adapter.</summary>
	public string Adapter { get; private set; } = string.Empty;

	/// <summary>Creates an offscreen surface on the GPU.</summary>
	public SKSurface CreateSurface(SKImageInfo info) =>
		SKSurface.Create(this.context, true, info) ?? throw new InvalidOperationException($"Skia: no GPU surface of {info.Width}x{info.Height}");

	/// <summary>
	/// Submits what was drawn and waits for the GPU; with <paramref name="pixels"/>, also copies the surface there.
	/// Throws when the device is lost: Skia then goes on without drawing.
	/// </summary>
	public void Finish(SKSurface surface, SKImageInfo info, IntPtr pixels)
	{
#pragma warning disable CA1416 // Does nothing on the other systems.
		using var pool = new Metal.AutoreleasePool();
#pragma warning restore CA1416
		if (pixels == IntPtr.Zero)
		{
			surface.Flush();
			this.context.Submit(true);
		}
		else if (!surface.ReadPixels(info, pixels, info.RowBytes, 0, 0))
		{
			throw new InvalidOperationException("Skia: ReadPixels failed");
		}

		if (this.context.IsAbandoned)
		{
			throw new InvalidOperationException("Skia: the GPU device is lost");
		}
	}

	public void Dispose()
	{
		this.context.Dispose();
		for (int i = this.owned.Count - 1; i >= 0; i--)
		{
			this.owned[i].Dispose();
		}
	}

	[SupportedOSPlatform("windows")]
	private GRContext CreateDirect3D()
	{
		var factory = this.Own(DXGI.CreateDXGIFactory1<IDXGIFactory6>());
		factory.EnumAdapterByGpuPreference(0, GpuPreference.HighPerformance, out IDXGIAdapter1? adapter).CheckError();
		this.Own(adapter!);
		this.Adapter = adapter!.Description1.Description;
		var device = this.Own(D3D12.D3D12CreateDevice<ID3D12Device2>(adapter, FeatureLevel.Level_11_0));
		var queue = this.Own(device.CreateCommandQueue(new CommandQueueDescription(CommandListType.Direct)));
		var backend = this.Own(new GRVorticeD3DBackendContext { Adapter = adapter, Device = device, Queue = queue });
		return GRContext.CreateDirect3D(backend) ?? throw new NotSupportedException("Skia: no Direct3D 12 context");
	}

	[SupportedOSPlatform("macos")]
	private GRContext CreateMetal()
	{
		using var pool = new Metal.AutoreleasePool();
		IntPtr device = Metal.CreateSystemDefaultDevice();
		if (device == IntPtr.Zero)
		{
			throw new NotSupportedException("Metal: no device");
		}

		this.Own(new MetalObject(device));
		this.Adapter = Metal.DeviceName(device);
		IntPtr queue = this.Own(new MetalObject(Metal.CreateQueue(device))).Handle;
		var backend = this.Own(new GRMtlBackendContext { DeviceHandle = device, QueueHandle = queue });
		return GRContext.CreateMetal(backend) ?? throw new NotSupportedException("Skia: no Metal context");
	}

	private GRContext CreateVulkan()
	{
		const uint version = (1 << 22) | (1 << 12);
		var instance = this.Own(Instance.Create(null, null, null, new ApplicationInfo { ApiVersion = new SharpVk.Version(1, 1, 0) }));
		var physical = instance.EnumeratePhysicalDevices().First();
		this.Adapter = physical.GetProperties().DeviceName;
		uint family = (uint)Array.FindIndex(physical.GetQueueFamilyProperties(), q => q.QueueFlags.HasFlag(QueueFlags.Graphics));
		var device = this.Own(physical.CreateDevice(new DeviceQueueCreateInfo { QueueFamilyIndex = family, QueuePriorities = new[] { 1f } }, null, null));
		GRSharpVkGetProcedureAddressDelegate proc = (name, i, d) =>
			d != null ? d.GetProcedureAddress(name) : i != null ? i.GetProcedureAddress(name) : instance.GetProcedureAddress(name);
		var extensions = this.Own(new GRVkExtensions());
		extensions.Initialize(proc, instance, physical);
		var backend = this.Own(new GRSharpVkBackendContext
		{
			VkInstance = instance,
			VkPhysicalDevice = physical,
			VkDevice = device,
			VkQueue = device.GetQueue(family, 0),
			GraphicsQueueIndex = family,
			MaxAPIVersion = version,
			GetProcedureAddress = proc,
			Extensions = extensions,
		});
		return GRContext.CreateVulkan(backend) ?? throw new NotSupportedException("Skia: no Vulkan context");
	}

	private T Own<T>(T item)
		where T : IDisposable
	{
		this.owned.Add(item);
		return item;
	}

	/// <summary>A Metal object that is released with the context.</summary>
	[SupportedOSPlatform("macos")]
	private sealed class MetalObject(IntPtr handle) : IDisposable
	{
		public IntPtr Handle => handle;

		public void Dispose() => Metal.Release(handle);
	}
}
