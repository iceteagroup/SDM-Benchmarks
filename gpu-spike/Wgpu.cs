// Copyright (c) Ice Tea Group LLC.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Sdm.GpuSpike;

/// <summary>The part of the C API of wgpu-native v29.0.1.1 (webgpu.h, wgpu.h) that the compute passes use.</summary>
internal static unsafe partial class Wgpu
{
	private const string Lib = "wgpu_native";

	public const ulong MapRead = 1, CopySrc = 4, CopyDst = 8, Uniform = 0x40, Storage = 0x80;

	[StructLayout(LayoutKind.Sequential)]
	public struct StringView
	{
		public byte* Data;
		public nuint Length;

		public override readonly string ToString() => this.Data == null ? "" : this.Length == nuint.MaxValue ? Marshal.PtrToStringUTF8((nint)this.Data) ?? "" : Encoding.UTF8.GetString(this.Data, (int)this.Length);
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct CallbackInfo
	{
		public nint Next;
		public int Mode;
		public nint Callback;
		public nint User1;
		public nint User2;
	}

	/// <summary>WGPUUncapturedErrorCallbackInfo: a callback info without a mode.</summary>
	[StructLayout(LayoutKind.Sequential)]
	public struct ErrorCallbackInfo
	{
		public nint Next;
		public nint Callback;
		public nint User1;
		public nint User2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct AdapterOptions
	{
		public nint Next;
		public int FeatureLevel;
		public int PowerPreference;
		public uint ForceFallback;
		public int Backend;
		public nint Surface;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct AdapterInfo
	{
		public nint Next;
		public StringView Vendor;
		public StringView Architecture;
		public StringView Device;
		public StringView Description;
		public int Backend;
		public int Type;
		public uint VendorId;
		public uint DeviceId;
		public uint SubgroupMin;
		public uint SubgroupMax;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct Limits
	{
		public nint Next;
		public fixed uint A[14];
		public ulong MaxUniformBufferBindingSize;
		public ulong MaxStorageBufferBindingSize;
		public fixed uint B[3];
		public ulong MaxBufferSize;
		public fixed uint C[12];
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct DeviceDescriptor
	{
		public nint Next;
		public StringView Label;
		public nuint FeatureCount;
		public nint Features;
		public Limits* Limits;
		public nint QueueNext;
		public StringView QueueLabel;
		public CallbackInfo Lost;
		public ErrorCallbackInfo Error;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct BufferDescriptor
	{
		public nint Next;
		public StringView Label;
		public ulong Usage;
		public ulong Size;
		public uint Mapped;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct WgslSource
	{
		public nint Next;
		public int SType;
		public StringView Code;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct ModuleDescriptor
	{
		public WgslSource* Next;
		public StringView Label;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct PipelineDescriptor
	{
		public nint Next;
		public StringView Label;
		public nint Layout;
		public nint StageNext;
		public nint Module;
		public StringView EntryPoint;
		public nuint ConstantCount;
		public nint Constants;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct BindGroupEntry
	{
		public nint Next;
		public uint Binding;
		public nint Buffer;
		public ulong Offset;
		public ulong Size;
		public nint Sampler;
		public nint TextureView;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct BindGroupDescriptor
	{
		public nint Next;
		public StringView Label;
		public nint Layout;
		public nuint Count;
		public BindGroupEntry* Entries;
	}

	[LibraryImport(Lib)] public static partial uint wgpuGetVersion();
	[LibraryImport(Lib)] public static partial nint wgpuCreateInstance(nint descriptor);
	[LibraryImport(Lib)] public static partial ulong wgpuInstanceRequestAdapter(nint instance, AdapterOptions* options, CallbackInfo callback);
	[LibraryImport(Lib)] public static partial void wgpuInstanceProcessEvents(nint instance);
	[LibraryImport(Lib)] public static partial int wgpuAdapterGetInfo(nint adapter, AdapterInfo* info);
	[LibraryImport(Lib)] public static partial int wgpuAdapterGetLimits(nint adapter, Limits* limits);
	[LibraryImport(Lib)] public static partial ulong wgpuAdapterRequestDevice(nint adapter, DeviceDescriptor* descriptor, CallbackInfo callback);
	[LibraryImport(Lib)] public static partial nint wgpuDeviceGetQueue(nint device);
	[LibraryImport(Lib)] public static partial nint wgpuDeviceCreateBuffer(nint device, BufferDescriptor* descriptor);
	[LibraryImport(Lib)] public static partial nint wgpuDeviceCreateShaderModule(nint device, ModuleDescriptor* descriptor);
	[LibraryImport(Lib)] public static partial nint wgpuDeviceCreateComputePipeline(nint device, PipelineDescriptor* descriptor);
	[LibraryImport(Lib)] public static partial nint wgpuComputePipelineGetBindGroupLayout(nint pipeline, uint group);
	[LibraryImport(Lib)] public static partial nint wgpuDeviceCreateBindGroup(nint device, BindGroupDescriptor* descriptor);
	[LibraryImport(Lib)] public static partial nint wgpuDeviceCreateCommandEncoder(nint device, nint descriptor);
	[LibraryImport(Lib)] public static partial nint wgpuCommandEncoderBeginComputePass(nint encoder, nint descriptor);
	[LibraryImport(Lib)] public static partial void wgpuComputePassEncoderSetPipeline(nint pass, nint pipeline);
	[LibraryImport(Lib)] public static partial void wgpuComputePassEncoderSetBindGroup(nint pass, uint index, nint group, nuint offsetCount, nint offsets);
	[LibraryImport(Lib)] public static partial void wgpuComputePassEncoderDispatchWorkgroups(nint pass, uint x, uint y, uint z);
	[LibraryImport(Lib)] public static partial void wgpuComputePassEncoderEnd(nint pass);
	[LibraryImport(Lib)] public static partial void wgpuComputePassEncoderRelease(nint pass);
	[LibraryImport(Lib)] public static partial void wgpuCommandEncoderCopyBufferToBuffer(nint encoder, nint source, ulong sourceOffset, nint target, ulong targetOffset, ulong size);
	[LibraryImport(Lib)] public static partial nint wgpuCommandEncoderFinish(nint encoder, nint descriptor);
	[LibraryImport(Lib)] public static partial void wgpuCommandEncoderRelease(nint encoder);
	[LibraryImport(Lib)] public static partial void wgpuCommandBufferRelease(nint commands);
	[LibraryImport(Lib)] public static partial void wgpuQueueWriteBuffer(nint queue, nint buffer, ulong offset, void* data, nuint size);
	[LibraryImport(Lib)] public static partial ulong wgpuQueueSubmitForIndex(nint queue, nuint count, nint* commands);
	[LibraryImport(Lib)] public static partial uint wgpuDevicePoll(nint device, uint wait, ulong* submission);
	[LibraryImport(Lib)] public static partial ulong wgpuBufferMapAsync(nint buffer, ulong mode, nuint offset, nuint size, CallbackInfo callback);
	[LibraryImport(Lib)] public static partial void* wgpuBufferGetConstMappedRange(nint buffer, nuint offset, nuint size);
	[LibraryImport(Lib)] public static partial void wgpuBufferUnmap(nint buffer);
	[LibraryImport(Lib)] public static partial void wgpuBufferRelease(nint buffer);
	[LibraryImport(Lib)] public static partial void wgpuBindGroupRelease(nint group);
	[LibraryImport(Lib)] public static partial void wgpuDeviceDestroy(nint device);
}
