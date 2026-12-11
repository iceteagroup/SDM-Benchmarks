// Copyright (c) Ice Tea Group LLC.

using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace DrawingBenchmarks;

#pragma warning disable SA1300, SA1310, SA1600 // Native names and fields mirror impeller.h, EGL and GLES.

/// <summary>
/// P/Invoke declarations of the Impeller standalone SDK (the single-header C API, <c>impeller.h</c>, of Flutter's
/// rendering engine), only the functions these benchmarks use. Handles are opaque pointers; every <c>...New</c> result
/// is released with the matching <c>...Release</c>. The library is found through <see cref="ImpellerLibrary"/>.
/// </summary>
internal static unsafe class Imp
{
	public const string Lib = "impeller";

	/// <summary>IMPELLER_VERSION of the header these declarations follow (variant 1, 1.4.0).</summary>
	public const uint Version = (1u << 29) | (1u << 22) | (4u << 12) | 0u;

	public enum FillType { NonZero, EvenOdd }

	public enum ClipOp { Difference, Intersect }

	public enum BlendMode { Clear, Source, Destination, SourceOver, DestinationOver, SourceIn, DestinationIn }

	public enum DrawStyle { Fill, Stroke, StrokeAndFill }

	public enum StrokeCap { Butt, Round, Square }

	public enum StrokeJoin { Miter, Round, Bevel }

	public enum Sampling { Nearest, Linear }

	public enum TileMode { Clamp, Repeat, Mirror, Decal }

	[StructLayout(LayoutKind.Sequential)]
	public struct Rect
	{
		public float X, Y, W, H;

		public Rect(float x, float y, float w, float h) => (this.X, this.Y, this.W, this.H) = (x, y, w, h);
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct Point
	{
		public float X, Y;

		public Point(float x, float y) => (this.X, this.Y) = (x, y);
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct ISize
	{
		public long W, H;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct Radii
	{
		public Point TopLeft, BottomLeft, TopRight, BottomRight;

		public static Radii All(float r) => new() { TopLeft = new(r, r), BottomLeft = new(r, r), TopRight = new(r, r), BottomRight = new(r, r) };
	}

	/// <summary>A colour: straight (not premultiplied) RGBA in 0..1, colour space 0 = sRGB.</summary>
	[StructLayout(LayoutKind.Sequential)]
	public struct Color
	{
		public float R, G, B, A;
		public int Space;

		/// <summary>Converts 0xAARRGGBB.</summary>
		public static Color From(uint argb) => new() { A = (argb >> 24) / 255f, R = ((argb >> 16) & 0xFF) / 255f, G = ((argb >> 8) & 0xFF) / 255f, B = (argb & 0xFF) / 255f };
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct TextureDescriptor
	{
		public int PixelFormat;
		public ISize Size;
		public uint MipCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct Mapping
	{
		public byte* Data;
		public ulong Length;
		public IntPtr OnRelease;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct TextDecoration
	{
		public int Types;
		public Color Color;
		public int Style;
		public float ThicknessMultiplier;
	}

	[DllImport(Lib)] public static extern uint ImpellerGetVersion();

	[DllImport(Lib)] public static extern IntPtr ImpellerContextCreateOpenGLESNew(uint version, delegate* unmanaged<byte*, IntPtr, IntPtr> proc, IntPtr userData);

	[DllImport(Lib)] public static extern void ImpellerContextRelease(IntPtr context);

	[DllImport(Lib)] public static extern IntPtr ImpellerSurfaceCreateWrappedFBONew(IntPtr context, ulong fbo, int format, ISize* size);

	[DllImport(Lib)] public static extern void ImpellerSurfaceRelease(IntPtr surface);

	[DllImport(Lib)] [return: MarshalAs(UnmanagedType.U1)] public static extern bool ImpellerSurfaceDrawDisplayList(IntPtr surface, IntPtr displayList);

	[DllImport(Lib)] public static extern void ImpellerPathRelease(IntPtr path);

	[DllImport(Lib)] public static extern IntPtr ImpellerPathBuilderNew();

	[DllImport(Lib)] public static extern void ImpellerPathBuilderRelease(IntPtr builder);

	[DllImport(Lib)] public static extern void ImpellerPathBuilderMoveTo(IntPtr builder, Point* p);

	[DllImport(Lib)] public static extern void ImpellerPathBuilderLineTo(IntPtr builder, Point* p);

	[DllImport(Lib)] public static extern void ImpellerPathBuilderCubicCurveTo(IntPtr builder, Point* c1, Point* c2, Point* end);

	[DllImport(Lib)] public static extern void ImpellerPathBuilderAddRoundedRect(IntPtr builder, Rect* rect, Radii* radii);

	[DllImport(Lib)] public static extern void ImpellerPathBuilderClose(IntPtr builder);

	[DllImport(Lib)] public static extern IntPtr ImpellerPathBuilderTakePathNew(IntPtr builder, FillType fill);

	[DllImport(Lib)] public static extern IntPtr ImpellerPaintNew();

	[DllImport(Lib)] public static extern void ImpellerPaintRelease(IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerPaintSetColor(IntPtr paint, Color* color);

	[DllImport(Lib)] public static extern void ImpellerPaintSetBlendMode(IntPtr paint, BlendMode mode);

	[DllImport(Lib)] public static extern void ImpellerPaintSetDrawStyle(IntPtr paint, DrawStyle style);

	[DllImport(Lib)] public static extern void ImpellerPaintSetStrokeCap(IntPtr paint, StrokeCap cap);

	[DllImport(Lib)] public static extern void ImpellerPaintSetStrokeJoin(IntPtr paint, StrokeJoin join);

	[DllImport(Lib)] public static extern void ImpellerPaintSetStrokeWidth(IntPtr paint, float width);

	[DllImport(Lib)] public static extern void ImpellerPaintSetColorSource(IntPtr paint, IntPtr source);

	[DllImport(Lib)] public static extern void ImpellerPaintSetImageFilter(IntPtr paint, IntPtr filter);

	[DllImport(Lib)] public static extern void ImpellerPaintSetMaskFilter(IntPtr paint, IntPtr filter);

	[DllImport(Lib)] public static extern IntPtr ImpellerTextureCreateWithContentsNew(IntPtr context, TextureDescriptor* descriptor, Mapping* contents, IntPtr userData);

	[DllImport(Lib)] public static extern IntPtr ImpellerTextureCreateWithOpenGLTextureHandleNew(IntPtr context, TextureDescriptor* descriptor, ulong handle);

	[DllImport(Lib)] public static extern void ImpellerTextureRelease(IntPtr texture);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawTexture(IntPtr builder, IntPtr texture, Point* point, Sampling sampling, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerColorSourceRelease(IntPtr source);

	[DllImport(Lib)] public static extern IntPtr ImpellerColorSourceCreateLinearGradientNew(Point* start, Point* end, uint count, Color* colors, float* stops, TileMode tile, IntPtr matrix);

	[DllImport(Lib)] public static extern IntPtr ImpellerColorSourceCreateRadialGradientNew(Point* center, float radius, uint count, Color* colors, float* stops, TileMode tile, IntPtr matrix);

	[DllImport(Lib)] public static extern IntPtr ImpellerColorSourceCreateSweepGradientNew(Point* center, float start, float end, uint count, Color* colors, float* stops, TileMode tile, IntPtr matrix);

	[DllImport(Lib)] public static extern IntPtr ImpellerColorSourceCreateImageNew(IntPtr texture, TileMode h, TileMode v, Sampling sampling, IntPtr matrix);

	[DllImport(Lib)] public static extern void ImpellerMaskFilterRelease(IntPtr filter);

	[DllImport(Lib)] public static extern IntPtr ImpellerMaskFilterCreateBlurNew(int style, float sigma);

	[DllImport(Lib)] public static extern void ImpellerImageFilterRelease(IntPtr filter);

	[DllImport(Lib)] public static extern IntPtr ImpellerImageFilterCreateBlurNew(float sx, float sy, TileMode tile);

	[DllImport(Lib)] public static extern void ImpellerDisplayListRelease(IntPtr list);

	[DllImport(Lib)] public static extern IntPtr ImpellerDisplayListBuilderNew(Rect* cull);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderRelease(IntPtr builder);

	[DllImport(Lib)] public static extern IntPtr ImpellerDisplayListBuilderCreateDisplayListNew(IntPtr builder);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderSave(IntPtr builder);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderSaveLayer(IntPtr builder, Rect* bounds, IntPtr paint, IntPtr backdrop);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderRestore(IntPtr builder);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderScale(IntPtr builder, float sx, float sy);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderTranslate(IntPtr builder, float tx, float ty);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderClipRect(IntPtr builder, Rect* rect, ClipOp op);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderClipRoundedRect(IntPtr builder, Rect* rect, Radii* radii, ClipOp op);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawPaint(IntPtr builder, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawLine(IntPtr builder, Point* from, Point* to, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawDashedLine(IntPtr builder, Point* from, Point* to, float on, float off, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawRect(IntPtr builder, Rect* rect, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawOval(IntPtr builder, Rect* rect, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawRoundedRect(IntPtr builder, Rect* rect, Radii* radii, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawPath(IntPtr builder, IntPtr path, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawParagraph(IntPtr builder, IntPtr paragraph, Point* point);

	[DllImport(Lib)] public static extern void ImpellerDisplayListBuilderDrawTextureRect(IntPtr builder, IntPtr texture, Rect* src, Rect* dst, Sampling sampling, IntPtr paint);

	[DllImport(Lib)] public static extern IntPtr ImpellerTypographyContextNew();

	[DllImport(Lib)] public static extern void ImpellerTypographyContextRelease(IntPtr context);

	[DllImport(Lib)] [return: MarshalAs(UnmanagedType.U1)] public static extern bool ImpellerTypographyContextRegisterFont(IntPtr context, Mapping* contents, IntPtr userData, byte* alias);

	[DllImport(Lib)] public static extern IntPtr ImpellerParagraphStyleNew();

	[DllImport(Lib)] public static extern void ImpellerParagraphStyleRelease(IntPtr style);

	[DllImport(Lib)] public static extern void ImpellerParagraphStyleSetForeground(IntPtr style, IntPtr paint);

	[DllImport(Lib)] public static extern void ImpellerParagraphStyleSetFontFamily(IntPtr style, byte* family);

	[DllImport(Lib)] public static extern void ImpellerParagraphStyleSetFontSize(IntPtr style, float size);

	[DllImport(Lib)] public static extern void ImpellerParagraphStyleSetTextDecoration(IntPtr style, TextDecoration* decoration);

	[DllImport(Lib)] public static extern IntPtr ImpellerParagraphBuilderNew(IntPtr typography);

	[DllImport(Lib)] public static extern void ImpellerParagraphBuilderRelease(IntPtr builder);

	[DllImport(Lib)] public static extern void ImpellerParagraphBuilderPushStyle(IntPtr builder, IntPtr style);

	[DllImport(Lib)] public static extern void ImpellerParagraphBuilderPopStyle(IntPtr builder);

	[DllImport(Lib)] public static extern void ImpellerParagraphBuilderAddText(IntPtr builder, byte* data, uint length);

	[DllImport(Lib)] public static extern IntPtr ImpellerParagraphBuilderBuildParagraphNew(IntPtr builder, float width);

	[DllImport(Lib)] public static extern void ImpellerParagraphRelease(IntPtr paragraph);

	[DllImport(Lib)] public static extern float ImpellerParagraphGetAlphabeticBaseline(IntPtr paragraph);

	[DllImport(Lib)] public static extern float ImpellerParagraphGetLongestLineWidth(IntPtr paragraph);

	/// <summary>Throws when a <c>...New</c> call returned null.</summary>
	public static IntPtr Check(IntPtr handle, string what) =>
		handle != IntPtr.Zero ? handle : throw new InvalidOperationException($"Impeller: {what} failed.");
}

/// <summary>
/// EGL 1.5 (headless: a 16x16 pbuffer, or the Mesa surfaceless platform) and the few OpenGL ES 3 functions used to make
/// the offscreen framebuffer Impeller draws into and to read it back. GLES functions are loaded through
/// eglGetProcAddress, like Impeller loads its own.
/// </summary>
internal static unsafe class Egl
{
	private const string Lib = "libEGL.so.1";

	public const int EGL_NONE = 0x3038, EGL_RED_SIZE = 0x3024, EGL_GREEN_SIZE = 0x3023, EGL_BLUE_SIZE = 0x3022, EGL_ALPHA_SIZE = 0x3021;
	public const int EGL_STENCIL_SIZE = 0x3026, EGL_DEPTH_SIZE = 0x3025, EGL_SURFACE_TYPE = 0x3033, EGL_PBUFFER_BIT = 0x0001;
	public const int EGL_RENDERABLE_TYPE = 0x3040, EGL_OPENGL_ES3_BIT = 0x0040, EGL_OPENGL_ES_API = 0x30A0;
	public const int EGL_CONTEXT_MAJOR_VERSION = 0x3098, EGL_WIDTH = 0x3057, EGL_HEIGHT = 0x3056;
	public const int EGL_VENDOR = 0x3053, EGL_VERSION = 0x3054, EGL_PLATFORM_SURFACELESS_MESA = 0x31DD;

	[DllImport(Lib)] public static extern IntPtr eglGetDisplay(IntPtr native);

	[DllImport(Lib)] public static extern uint eglInitialize(IntPtr display, int* major, int* minor);

	[DllImport(Lib)] public static extern uint eglTerminate(IntPtr display);

	[DllImport(Lib)] public static extern uint eglChooseConfig(IntPtr display, int* attribs, IntPtr* configs, int size, int* count);

	[DllImport(Lib)] public static extern uint eglBindAPI(int api);

	[DllImport(Lib)] public static extern IntPtr eglCreateContext(IntPtr display, IntPtr config, IntPtr share, int* attribs);

	[DllImport(Lib)] public static extern uint eglDestroyContext(IntPtr display, IntPtr context);

	[DllImport(Lib)] public static extern IntPtr eglCreatePbufferSurface(IntPtr display, IntPtr config, int* attribs);

	[DllImport(Lib)] public static extern uint eglDestroySurface(IntPtr display, IntPtr surface);

	[DllImport(Lib)] public static extern uint eglMakeCurrent(IntPtr display, IntPtr draw, IntPtr read, IntPtr context);

	[DllImport(Lib)] public static extern IntPtr eglQueryString(IntPtr display, int name);

	[DllImport(Lib)] public static extern int eglGetError();

	[DllImport(Lib)] public static extern IntPtr eglGetProcAddress(byte* name);

	/// <summary>The GL proc-address callback given to Impeller (user data unused).</summary>
	[UnmanagedCallersOnly]
	public static IntPtr ProcAddress(byte* name, IntPtr userData) => eglGetProcAddress(name);

	public static IntPtr Proc(string name)
	{
		byte[] bytes = System.Text.Encoding.ASCII.GetBytes(name + "\0");
		fixed (byte* p = bytes)
		{
			var f = eglGetProcAddress(p);
			return f != IntPtr.Zero ? f : throw new EntryPointNotFoundException("GL function not found: " + name);
		}
	}
}

/// <summary>The OpenGL ES 3 entry points used by <see cref="ImpellerCanvas"/>, loaded once per process.</summary>
internal static unsafe class Gl
{
	public const uint GL_FRAMEBUFFER = 0x8D40, GL_RENDERBUFFER = 0x8D41, GL_RGBA8 = 0x8058, GL_DEPTH24_STENCIL8 = 0x88F0;
	public const uint GL_COLOR_ATTACHMENT0 = 0x8CE0, GL_DEPTH_STENCIL_ATTACHMENT = 0x821A, GL_FRAMEBUFFER_COMPLETE = 0x8CD5;
	public const uint GL_RGBA = 0x1908, GL_UNSIGNED_BYTE = 0x1401, GL_RENDERER = 0x1F01, GL_VERSION = 0x1F02, GL_VENDOR = 0x1F00;
	public const uint GL_PACK_ALIGNMENT = 0x0D05, GL_TEXTURE_2D = 0x0DE1, GL_TEXTURE_MIN_FILTER = 0x2801, GL_TEXTURE_MAG_FILTER = 0x2800, GL_NEAREST = 0x2600;
	public const uint GL_READ_FRAMEBUFFER = 0x8CA8;

	public static readonly delegate* unmanaged<int, uint*, void> GenTextures = (delegate* unmanaged<int, uint*, void>)Egl.Proc("glGenTextures");
	public static readonly delegate* unmanaged<int, uint*, void> DeleteTextures = (delegate* unmanaged<int, uint*, void>)Egl.Proc("glDeleteTextures");
	public static readonly delegate* unmanaged<uint, uint, void> BindTexture = (delegate* unmanaged<uint, uint, void>)Egl.Proc("glBindTexture");
	public static readonly delegate* unmanaged<uint, uint, int, void> TexParameteri = (delegate* unmanaged<uint, uint, int, void>)Egl.Proc("glTexParameteri");
	public static readonly delegate* unmanaged<uint, int, uint, int, int, int, int, int, void> CopyTexImage2D = (delegate* unmanaged<uint, int, uint, int, int, int, int, int, void>)Egl.Proc("glCopyTexImage2D");

	public static readonly delegate* unmanaged<int, uint*, void> GenFramebuffers = (delegate* unmanaged<int, uint*, void>)Egl.Proc("glGenFramebuffers");
	public static readonly delegate* unmanaged<int, uint*, void> DeleteFramebuffers = (delegate* unmanaged<int, uint*, void>)Egl.Proc("glDeleteFramebuffers");
	public static readonly delegate* unmanaged<int, uint*, void> GenRenderbuffers = (delegate* unmanaged<int, uint*, void>)Egl.Proc("glGenRenderbuffers");
	public static readonly delegate* unmanaged<int, uint*, void> DeleteRenderbuffers = (delegate* unmanaged<int, uint*, void>)Egl.Proc("glDeleteRenderbuffers");
	public static readonly delegate* unmanaged<uint, uint, void> BindFramebuffer = (delegate* unmanaged<uint, uint, void>)Egl.Proc("glBindFramebuffer");
	public static readonly delegate* unmanaged<uint, uint, void> BindRenderbuffer = (delegate* unmanaged<uint, uint, void>)Egl.Proc("glBindRenderbuffer");
	public static readonly delegate* unmanaged<uint, uint, int, int, void> RenderbufferStorage = (delegate* unmanaged<uint, uint, int, int, void>)Egl.Proc("glRenderbufferStorage");
	public static readonly delegate* unmanaged<uint, uint, uint, uint, void> FramebufferRenderbuffer = (delegate* unmanaged<uint, uint, uint, uint, void>)Egl.Proc("glFramebufferRenderbuffer");
	public static readonly delegate* unmanaged<uint, uint> CheckFramebufferStatus = (delegate* unmanaged<uint, uint>)Egl.Proc("glCheckFramebufferStatus");
	public static readonly delegate* unmanaged<int, int, int, int, uint, uint, void*, void> ReadPixels = (delegate* unmanaged<int, int, int, int, uint, uint, void*, void>)Egl.Proc("glReadPixels");
	public static readonly delegate* unmanaged<uint, int, void> PixelStorei = (delegate* unmanaged<uint, int, void>)Egl.Proc("glPixelStorei");
	public static readonly delegate* unmanaged<void> Finish = (delegate* unmanaged<void>)Egl.Proc("glFinish");
	public static readonly delegate* unmanaged<uint, byte*> GetString = (delegate* unmanaged<uint, byte*>)Egl.Proc("glGetString");
	public static readonly delegate* unmanaged<uint> GetError = (delegate* unmanaged<uint>)Egl.Proc("glGetError");

	public static string String(uint name) => Marshal.PtrToStringAnsi((IntPtr)GetString(name)) ?? "?";
}

/// <summary>
/// Finds libimpeller: $IMPELLER_SDK (the folder extracted from impeller_sdk.zip, or its lib/ folder), else
/// lib/impeller/&lt;rid&gt;/lib next to the project (tools/get-impeller.sh downloads it there) or next to the runner.
/// </summary>
internal static class ImpellerLibrary
{
	private static string? found;
	private static int registered;

	/// <summary>Gets the path of the loaded library (after the first call).</summary>
	public static string Path => found ?? "not loaded";

	/// <summary>Installs the resolver (once, before the first Impeller call).</summary>
	public static void Register()
	{
		if (System.Threading.Interlocked.Exchange(ref registered, 1) != 0)
		{
			return;
		}

		NativeLibrary.SetDllImportResolver(typeof(Imp).Assembly, (name, asm, search) =>
		{
			if (name != Imp.Lib)
			{
				return IntPtr.Zero;
			}

			string file = OperatingSystem.IsWindows() ? "impeller.dll" : OperatingSystem.IsMacOS() ? "libimpeller.dylib" : "libimpeller.so";
			string arch = RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? "arm64" : "x64";
			string rid = (OperatingSystem.IsWindows() ? "windows-" : OperatingSystem.IsMacOS() ? "darwin-" : "linux-") + arch;
			string here = AppContext.BaseDirectory;
			var candidates = new System.Collections.Generic.List<string>();
			if (Environment.GetEnvironmentVariable("IMPELLER_SDK") is { Length: > 0 } sdk)
			{
				candidates.Add(System.IO.Path.Combine(sdk, "lib", file));
				candidates.Add(System.IO.Path.Combine(sdk, file));
			}

			candidates.Add(System.IO.Path.Combine(here, file));
			for (var dir = new DirectoryInfo(here); dir != null; dir = dir.Parent)
			{
				candidates.Add(System.IO.Path.Combine(dir.FullName, "lib", "impeller", rid, "lib", file));
			}

			foreach (string c in candidates)
			{
				if (File.Exists(c) && NativeLibrary.TryLoad(c, out var h))
				{
					found = c;
					return h;
				}
			}

			throw new DllNotFoundException(
				$"{file} not found: run tools/get-impeller.sh (downloads Flutter's impeller_sdk.zip into bench/lib/impeller/{rid}) or set IMPELLER_SDK. Looked in: " +
				string.Join(", ", candidates));
		});
	}
}
