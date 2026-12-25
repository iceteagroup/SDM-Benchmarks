// Copyright (c) Ice Tea Group LLC.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using static Sdm.GpuSpike.Wgpu;

namespace Sdm.GpuSpike;

/// <summary>One device with its compute pipelines, shared by all threads, and the buffers of the jobs in flight.</summary>
internal sealed unsafe class GpuDevice
{
	private readonly nint device;
	private readonly nint queue;
	private readonly ConcurrentDictionary<string, (nint Pipeline, nint Layout)> pipelines = new();
	private readonly ConcurrentBag<Job> jobs = new();

	private GpuDevice(nint device, AdapterInfo info, Limits limits)
	{
		this.device = device;
		this.queue = wgpuDeviceGetQueue(device);
		this.Name = info.Device.ToString();
		this.Driver = info.Description.ToString();
		this.Backend = info.Backend switch { 4 => "D3D12", 5 => "Metal", 6 => "Vulkan", _ => $"backend {info.Backend}" };
		this.Type = info.Type switch { 1 => "discrete GPU", 2 => "integrated GPU", 3 => "software (CPU)", _ => "unknown type" };
		this.Limits = limits;
	}

	public string Name { get; }

	public string Driver { get; }

	public string Backend { get; }

	public string Type { get; }

	public Limits Limits { get; }

	/// <summary>The first error the device reported (validation, out of memory, loss), or null.</summary>
	public static string? Error { get; private set; }

	public static GpuDevice Create(string backend)
	{
		nint instance = wgpuCreateInstance(0);
		AdapterOptions options = new() { PowerPreference = 2, Backend = backend switch { "d3d12" => 4, "metal" => 5, "vulkan" => 6, _ => throw new ArgumentException(backend) } };
		nint adapter = 0;
		wgpuInstanceRequestAdapter(instance, &options, new CallbackInfo { Mode = 3, Callback = (nint)(delegate* unmanaged[Cdecl]<int, nint, StringView, nint, nint, void>)&OnObject, User1 = (nint)(&adapter) });
		wgpuInstanceProcessEvents(instance);
		if (adapter == 0)
		{
			throw new InvalidOperationException($"No {backend} adapter. {Error}");
		}

		AdapterInfo info;
		_ = wgpuAdapterGetInfo(adapter, &info);
		Limits limits;
		_ = wgpuAdapterGetLimits(adapter, &limits);
		limits.Next = 0;
		DeviceDescriptor descriptor = new() { Limits = &limits };
		descriptor.Lost = new CallbackInfo { Mode = 3, Callback = (nint)(delegate* unmanaged[Cdecl]<nint, int, StringView, nint, nint, void>)&OnError };
		descriptor.Error = new ErrorCallbackInfo { Callback = (nint)(delegate* unmanaged[Cdecl]<nint, int, StringView, nint, nint, void>)&OnError };
		nint device = 0;
		wgpuAdapterRequestDevice(adapter, &descriptor, new CallbackInfo { Mode = 3, Callback = (nint)(delegate* unmanaged[Cdecl]<int, nint, StringView, nint, nint, void>)&OnObject, User1 = (nint)(&device) });
		wgpuInstanceProcessEvents(instance);
		return device == 0 ? throw new InvalidOperationException($"No device. {Error}") : new GpuDevice(device, info, limits);
	}

	/// <summary>Takes the buffers of a finished job, or new ones.</summary>
	public Job Rent() => this.jobs.TryTake(out Job? job) ? job : new Job(this);

	public void Return(Job job) => this.jobs.Add(job);

	[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
	private static void OnObject(int status, nint handle, StringView message, nint user1, nint user2)
	{
		if (status != 1)
		{
			Error ??= message.ToString();
		}

		*(nint*)user1 = handle;
	}

	[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
	private static void OnError(nint device, int type, StringView message, nint user1, nint user2) => Error ??= $"{type}: {message}";

	[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
	private static void OnMapped(int status, StringView message, nint user1, nint user2)
	{
		if (status != 1)
		{
			Error ??= $"map {status}: {message}";
		}

		Volatile.Write(ref *(int*)user1, status);
	}

	private (nint Pipeline, nint Layout) Pipeline(string shader)
		=> this.pipelines.TryGetValue(shader, out (nint, nint) p) ? p : this.pipelines.GetOrAdd(shader, this.Compile);

	/// <summary>Compiles "name" or "name:KEY=value,KEY=value" (constants substituted in the text).</summary>
	private (nint Pipeline, nint Layout) Compile(string shader)
	{
		string[] parts = shader.Split(':');
		string text = Resource(parts[0] + ".wgsl");
		foreach (string define in parts.Length > 1 ? parts[1].Split(',') : [])
		{
			string[] kv = define.Split('=');
			text = text.Replace("$" + kv[0], kv[0] switch { "PACK" => Resource("pack.inc"), "CORE" => Resource("blur-core.inc"), _ => kv[1] });
		}

		fixed (byte* code = Encoding.UTF8.GetBytes(text))
		fixed (byte* main = "main"u8)
		{
			WgslSource source = new() { SType = 2, Code = new StringView { Data = code, Length = (nuint)Encoding.UTF8.GetByteCount(text) } };
			ModuleDescriptor module = new() { Next = &source };
			PipelineDescriptor pipeline = new() { Module = wgpuDeviceCreateShaderModule(this.device, &module), EntryPoint = new StringView { Data = main, Length = 4 } };
			nint p = wgpuDeviceCreateComputePipeline(this.device, &pipeline);
			return Error != null ? throw new InvalidOperationException(Error) : (p, wgpuComputePipelineGetBindGroupLayout(p, 0));
		}
	}

	private static string Resource(string name)
	{
		using StreamReader reader = new(typeof(GpuDevice).Assembly.GetManifestResourceStream(name)!);
		return reader.ReadToEnd();
	}

	/// <summary>The buffers of one operation (kept for the next one) and its command recording.</summary>
	internal sealed class Job(GpuDevice owner)
	{
		private readonly Dictionary<string, (nint Handle, ulong Size)> buffers = new();
		private readonly List<nint> groups = new();
		private nint encoder;

		public void Begin() => this.encoder = wgpuDeviceCreateCommandEncoder(owner.device, 0);

		/// <summary>Uploads rows of <paramref name="rowBytes"/> bytes to a buffer without the stride padding.</summary>
		public void Upload(string buffer, byte* data, int stride, int rowBytes, int rows)
		{
			nint b = this.Buffer(buffer, (ulong)rowBytes * (ulong)rows, Storage | CopyDst | CopySrc);
			if (stride == rowBytes)
			{
				wgpuQueueWriteBuffer(owner.queue, b, 0, data, (nuint)rowBytes * (nuint)rows);
				return;
			}

			for (int y = 0; y < rows; y++)
			{
				wgpuQueueWriteBuffer(owner.queue, b, (ulong)y * (ulong)rowBytes, data + ((long)y * stride), (nuint)rowBytes);
			}
		}

		public void Upload<T>(string buffer, ReadOnlySpan<T> data, bool uniform = false)
			where T : unmanaged
		{
			ulong size = (ulong)data.Length * (ulong)sizeof(T);
			fixed (T* p = data)
			{
				wgpuQueueWriteBuffer(owner.queue, this.Buffer(buffer, size, (uniform ? Uniform : Storage) | CopyDst), 0, p, (nuint)size);
			}
		}

		public void Create(string buffer, long bytes) => this.Buffer(buffer, (ulong)bytes, Storage | CopySrc | CopyDst);

		public void Dispatch(string shader, uint x, uint y, params ReadOnlySpan<string> bindings)
		{
			(nint pipeline, nint layout) = owner.Pipeline(shader);
			BindGroupEntry* entries = stackalloc BindGroupEntry[bindings.Length];
			for (int i = 0; i < bindings.Length; i++)
			{
				(nint handle, ulong size) = this.buffers[bindings[i]];
				entries[i] = new BindGroupEntry { Binding = (uint)i, Buffer = handle, Size = size };
			}

			BindGroupDescriptor descriptor = new() { Layout = layout, Count = (nuint)bindings.Length, Entries = entries };
			nint group = wgpuDeviceCreateBindGroup(owner.device, &descriptor);
			this.groups.Add(group);
			nint pass = wgpuCommandEncoderBeginComputePass(this.encoder, 0);
			wgpuComputePassEncoderSetPipeline(pass, pipeline);
			wgpuComputePassEncoderSetBindGroup(pass, 0, group, 0, 0);
			wgpuComputePassEncoderDispatchWorkgroups(pass, x, y, 1);
			wgpuComputePassEncoderEnd(pass);
			wgpuComputePassEncoderRelease(pass);
		}

		/// <summary>Submits the commands, waits, and copies the result to rows <paramref name="stride"/> bytes apart.</summary>
		public void Finish(string buffer, byte* target, int stride, int rowBytes, int rows)
		{
			ulong size = (ulong)rowBytes * (ulong)rows;
			nint read = this.Buffer("read", size, MapRead | CopyDst);
			wgpuCommandEncoderCopyBufferToBuffer(this.encoder, this.buffers[buffer].Handle, 0, read, 0, size);
			nint commands = wgpuCommandEncoderFinish(this.encoder, 0);
			ulong submission = wgpuQueueSubmitForIndex(owner.queue, 1, &commands);
			int mapped = 0;
			wgpuBufferMapAsync(read, 1, 0, (nuint)size, new CallbackInfo { Mode = 3, Callback = (nint)(delegate* unmanaged[Cdecl]<int, StringView, nint, nint, void>)&OnMapped, User1 = (nint)(&mapped) });

			// Another thread's poll may run this job's callback, just after this one returns.
			while (Volatile.Read(ref mapped) == 0)
			{
				_ = wgpuDevicePoll(owner.device, 1, &submission);
			}

			if (Error != null)
			{
				throw new InvalidOperationException(Error);
			}

			byte* source = (byte*)wgpuBufferGetConstMappedRange(read, 0, (nuint)size);
			if (stride == rowBytes)
			{
				System.Buffer.MemoryCopy(source, target, size, size);
			}
			else
			{
				for (int y = 0; y < rows; y++)
				{
					System.Buffer.MemoryCopy(source + ((long)y * rowBytes), target + ((long)y * stride), rowBytes, rowBytes);
				}
			}

			wgpuBufferUnmap(read);
			wgpuCommandBufferRelease(commands);
			wgpuCommandEncoderRelease(this.encoder);
			this.groups.ForEach(wgpuBindGroupRelease);
			this.groups.Clear();
		}

		private nint Buffer(string name, ulong size, ulong usage)
		{
			size = (size + 15) & ~15UL;
			if (this.buffers.TryGetValue(name, out (nint Handle, ulong Size) b))
			{
				if (b.Size >= size && (usage & Uniform) == 0 || b.Size == size)
				{
					return b.Handle;
				}

				wgpuBufferRelease(b.Handle);
			}

			BufferDescriptor descriptor = new() { Usage = usage, Size = size };
			nint handle = wgpuDeviceCreateBuffer(owner.device, &descriptor);
			this.buffers[name] = (handle, size);
			return handle;
		}
	}
}
