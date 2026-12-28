// Copyright (c) Ice Tea Group LLC.

using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace DrawingBenchmarks;

/// <summary>
/// The few calls of Metal and the Objective-C runtime that a Skia context on Metal needs: SkiaSharp takes the device and
/// the queue as plain handles.
/// </summary>
[SupportedOSPlatform("macos")]
internal static partial class Metal
{
	private const string ObjC = "/usr/lib/libobjc.A.dylib";
	private const string Framework = "/System/Library/Frameworks/Metal.framework/Metal";

	/// <summary>Returns the default GPU; the caller releases it.</summary>
	[LibraryImport(Framework, EntryPoint = "MTLCreateSystemDefaultDevice")]
	public static partial IntPtr CreateSystemDefaultDevice();

	/// <summary>Releases an object.</summary>
	[LibraryImport(ObjC, EntryPoint = "objc_release")]
	public static partial void Release(IntPtr instance);

	/// <summary>Creates a command queue; the caller releases it.</summary>
	public static IntPtr CreateQueue(IntPtr device) => Send(device, Selector("newCommandQueue"));

	/// <summary>Returns the name of a device.</summary>
	public static string DeviceName(IntPtr device)
	{
		using var pool = new AutoreleasePool();
		return Marshal.PtrToStringUTF8(Send(Send(device, Selector("name")), Selector("UTF8String"))) ?? string.Empty;
	}

	[LibraryImport(ObjC, EntryPoint = "sel_registerName", StringMarshalling = StringMarshalling.Utf8)]
	private static partial IntPtr Selector(string name);

	[LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
	private static partial IntPtr Send(IntPtr instance, IntPtr selector);

	[LibraryImport(ObjC, EntryPoint = "objc_autoreleasePoolPush")]
	private static partial IntPtr PoolPush();

	[LibraryImport(ObjC, EntryPoint = "objc_autoreleasePoolPop")]
	private static partial void PoolPop(IntPtr pool);

	/// <summary>
	/// Frees the temporary objects of Metal (command buffers, encoders) at the end of a block, as the run loop of an
	/// application does after every frame. Does nothing on the other systems.
	/// </summary>
	public readonly ref struct AutoreleasePool
	{
		private readonly IntPtr pool;

		public AutoreleasePool() => this.pool = OperatingSystem.IsMacOS() ? PoolPush() : IntPtr.Zero;

		public void Dispose()
		{
			if (OperatingSystem.IsMacOS())
			{
				PoolPop(this.pool);
			}
		}
	}
}
