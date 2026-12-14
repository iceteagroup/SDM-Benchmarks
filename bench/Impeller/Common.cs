// Copyright (c) Ice Tea Group LLC.

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace DrawingBenchmarks;

/// <summary>
/// Process-wide set-up of the Impeller runner.
/// </summary>
public static class Setup
{
	/// <summary>
	/// Impeller's OpenGL ES context can only be created and used on one thread (impeller.h): every benchmark draws on
	/// the calling thread. The GPU (or Mesa's llvmpipe in software) executes the commands; the measured time includes
	/// building the display list, Impeller's encoding and the GPU work up to glFinish.
	/// </summary>
	public static void SingleThreaded()
	{
		ImpellerLibrary.Register();
		Console.WriteLine("Impeller runner: " + ImpellerInfo.Describe());
	}
}

/// <summary>Describes the Impeller library and the OpenGL ES device it renders on, for the report meta.</summary>
public static class ImpellerInfo
{
	private static readonly Lazy<(string Renderer, string Version, string Vendor, bool Software)> Device = new(Probe);

	/// <summary>Gets "GPU" or "software" (llvmpipe, softpipe, SwiftShader).</summary>
	public static string Kind => Device.Value.Software ? "software" : "GPU";

	/// <summary>Gets the GL_RENDERER string.</summary>
	public static string Renderer => Device.Value.Renderer;

	/// <summary>Gets a one-line description.</summary>
	public static string Describe()
	{
		ImpellerLibrary.Register();
		var d = Device.Value;
		uint v = Imp.ImpellerGetVersion();
		string sdk = SdkVersion();
		return $"Impeller standalone SDK (API {(v >> 22) & 0x7F}.{(v >> 12) & 0x3FF}.{v & 0xFFF}{sdk}), OpenGL ES backend; " +
			$"{Kind}: {d.Renderer} ({d.Version}, {d.Vendor}); library {ImpellerLibrary.Path}";
	}

	private static string SdkVersion()
	{
		// tools/get-impeller.sh writes the Flutter engine commit next to the library.
		string lib = ImpellerLibrary.Path;
		string? dir = Path.GetDirectoryName(Path.GetDirectoryName(lib));
		string file = dir == null ? string.Empty : Path.Combine(dir, "ENGINE_SHA");
		return File.Exists(file) ? ", Flutter engine " + File.ReadAllText(file).Trim()[..Math.Min(12, File.ReadAllText(file).Trim().Length)] : string.Empty;
	}

	private static (string, string, string, bool) Probe()
	{
		using var gl = new EglContext();
		string renderer = Gl.String(Gl.GL_RENDERER);
		bool software = renderer.Contains("llvmpipe", StringComparison.OrdinalIgnoreCase)
			|| renderer.Contains("softpipe", StringComparison.OrdinalIgnoreCase)
			|| renderer.Contains("SwiftShader", StringComparison.OrdinalIgnoreCase);
		return (renderer, Gl.String(Gl.GL_VERSION), Gl.String(Gl.GL_VENDOR), software);
	}
}

/// <summary>
/// A headless EGL display and OpenGL ES 3 context (16x16 pbuffer, made current on the calling thread). The default
/// display is the GPU's driver; LIBGL_ALWAYS_SOFTWARE=1 (Mesa) selects llvmpipe. Without a default display (no X11 or
/// Wayland), the Mesa surfaceless platform is used.
/// </summary>
internal sealed unsafe class EglContext : IDisposable
{
	private readonly IntPtr display;
	private readonly IntPtr surface;
	private readonly IntPtr context;

	public EglContext()
	{
		this.display = Egl.eglGetDisplay(IntPtr.Zero);
		if (this.display == IntPtr.Zero || Egl.eglInitialize(this.display, null, null) == 0)
		{
			var getPlatformDisplay = (delegate* unmanaged<int, IntPtr, IntPtr*, IntPtr>)Egl.Proc("eglGetPlatformDisplayEXT");
			this.display = getPlatformDisplay(Egl.EGL_PLATFORM_SURFACELESS_MESA, IntPtr.Zero, null);
			if (this.display == IntPtr.Zero || Egl.eglInitialize(this.display, null, null) == 0)
			{
				throw new InvalidOperationException($"EGL: no display (error 0x{Egl.eglGetError():X}).");
			}
		}

		int* attribs = stackalloc int[]
		{
			Egl.EGL_RENDERABLE_TYPE, Egl.EGL_OPENGL_ES3_BIT, Egl.EGL_SURFACE_TYPE, Egl.EGL_PBUFFER_BIT,
			Egl.EGL_RED_SIZE, 8, Egl.EGL_GREEN_SIZE, 8, Egl.EGL_BLUE_SIZE, 8, Egl.EGL_ALPHA_SIZE, 8, Egl.EGL_STENCIL_SIZE, 8,
			Egl.EGL_NONE,
		};
		IntPtr config;
		int count;
		if (Egl.eglChooseConfig(this.display, attribs, &config, 1, &count) == 0 || count == 0)
		{
			throw new InvalidOperationException("EGL: no RGBA8 + stencil OpenGL ES 3 pbuffer config.");
		}

		Egl.eglBindAPI(Egl.EGL_OPENGL_ES_API);
		int* ctxAttribs = stackalloc int[] { Egl.EGL_CONTEXT_MAJOR_VERSION, 3, Egl.EGL_NONE };
		this.context = Egl.eglCreateContext(this.display, config, IntPtr.Zero, ctxAttribs);
		int* pbAttribs = stackalloc int[] { Egl.EGL_WIDTH, 16, Egl.EGL_HEIGHT, 16, Egl.EGL_NONE };
		this.surface = Egl.eglCreatePbufferSurface(this.display, config, pbAttribs);
		if (this.context == IntPtr.Zero || this.surface == IntPtr.Zero)
		{
			throw new InvalidOperationException($"EGL: context or pbuffer creation failed (error 0x{Egl.eglGetError():X}).");
		}

		this.MakeCurrent();
	}

	/// <summary>Makes the context current on the calling thread.</summary>
	public void MakeCurrent()
	{
		if (Egl.eglMakeCurrent(this.display, this.surface, this.surface, this.context) == 0)
		{
			throw new InvalidOperationException($"EGL: eglMakeCurrent failed (error 0x{Egl.eglGetError():X}).");
		}
	}

	public void Dispose()
	{
		Egl.eglMakeCurrent(this.display, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
		Egl.eglDestroySurface(this.display, this.surface);
		Egl.eglDestroyContext(this.display, this.context);
	}
}

/// <summary>
/// An offscreen Impeller canvas: an EGL context, an RGBA8 + depth24/stencil8 framebuffer object of the frame's size,
/// an Impeller OpenGL ES context and a surface wrapping the framebuffer. A frame is a display list: <see cref="Begin"/>
/// returns a new display list builder (cleared to white with DrawPaint), <see cref="EndAndWait"/> builds the display
/// list, draws it on the surface and waits for the GPU (glFinish), <see cref="EndReadback"/> also reads the pixels
/// into <see cref="Pixels"/> (glReadPixels, what SDM and GDI+ produce in memory).
/// </summary>
public sealed unsafe class ImpellerCanvas : IDisposable
{
	private readonly EglContext egl;
	private readonly IntPtr surface;
	private readonly IntPtr white;
	private uint fbo;
	private uint color;
	private uint depthStencil;
	private IntPtr builder;
	private readonly List<uint> textures = new();

	/// <summary>Initializes a new instance of the <see cref="ImpellerCanvas"/> class.</summary>
	public ImpellerCanvas(int width, int height)
	{
		ImpellerLibrary.Register();
		this.Width = width;
		this.Height = height;
		this.egl = new EglContext();
		uint id;
		Gl.GenFramebuffers(1, &id);
		this.fbo = id;
		Gl.GenRenderbuffers(1, &id);
		this.color = id;
		Gl.GenRenderbuffers(1, &id);
		this.depthStencil = id;
		Gl.BindRenderbuffer(Gl.GL_RENDERBUFFER, this.color);
		Gl.RenderbufferStorage(Gl.GL_RENDERBUFFER, Gl.GL_RGBA8, width, height);
		Gl.BindRenderbuffer(Gl.GL_RENDERBUFFER, this.depthStencil);
		Gl.RenderbufferStorage(Gl.GL_RENDERBUFFER, Gl.GL_DEPTH24_STENCIL8, width, height);
		Gl.BindFramebuffer(Gl.GL_FRAMEBUFFER, this.fbo);
		Gl.FramebufferRenderbuffer(Gl.GL_FRAMEBUFFER, Gl.GL_COLOR_ATTACHMENT0, Gl.GL_RENDERBUFFER, this.color);
		Gl.FramebufferRenderbuffer(Gl.GL_FRAMEBUFFER, Gl.GL_DEPTH_STENCIL_ATTACHMENT, Gl.GL_RENDERBUFFER, this.depthStencil);
		uint status = Gl.CheckFramebufferStatus(Gl.GL_FRAMEBUFFER);
		if (status != Gl.GL_FRAMEBUFFER_COMPLETE)
		{
			throw new InvalidOperationException($"GL: framebuffer {width}x{height} incomplete (0x{status:X}).");
		}

		this.Context = Imp.Check(Imp.ImpellerContextCreateOpenGLESNew(Imp.Version, &Egl.ProcAddress, IntPtr.Zero), "OpenGL ES context (API version mismatch?)");
		var size = new Imp.ISize { W = width, H = height };
		this.surface = Imp.Check(Imp.ImpellerSurfaceCreateWrappedFBONew(this.Context, this.fbo, 0, &size), "wrapped FBO surface");
		this.white = Imp.ImpellerPaintNew();
		var c = Imp.Color.From(0xFFFFFFFF);
		Imp.ImpellerPaintSetColor(this.white, &c);
	}

	/// <summary>Gets the Impeller context (textures are created on it).</summary>
	public IntPtr Context { get; }

	/// <summary>Gets the width.</summary>
	public int Width { get; }

	/// <summary>Gets the height.</summary>
	public int Height { get; }

	/// <summary>Gets the pixels of the last readback: RGBA, bottom-up rows (OpenGL order).</summary>
	public byte[] Pixels { get; private set; } = Array.Empty<byte>();

	/// <summary>Starts a frame: a new display list builder, cleared to white unless <paramref name="clear"/> is false.</summary>
	public IntPtr Begin(bool clear = true)
	{
		this.egl.MakeCurrent();
		this.builder = Imp.Check(Imp.ImpellerDisplayListBuilderNew(null), "display list builder");
		if (clear)
		{
			Imp.ImpellerDisplayListBuilderDrawPaint(this.builder, this.white);
		}

		return this.builder;
	}

	/// <summary>Builds the display list, draws it on the surface and waits for the GPU.</summary>
	public void EndAndWait()
	{
		this.Submit();
		Gl.Finish();
	}

	/// <summary>Builds and draws the display list, then reads the framebuffer into <see cref="Pixels"/>.</summary>
	public void EndReadback()
	{
		this.Submit();
		int bytes = this.Width * this.Height * 4;
		if (this.Pixels.Length != bytes)
		{
			this.Pixels = new byte[bytes];
		}

		Gl.BindFramebuffer(Gl.GL_FRAMEBUFFER, this.fbo);
		Gl.PixelStorei(Gl.GL_PACK_ALIGNMENT, 1);
		fixed (byte* p = this.Pixels)
		{
			Gl.ReadPixels(0, 0, this.Width, this.Height, Gl.GL_RGBA, Gl.GL_UNSIGNED_BYTE, p);
		}
	}

	/// <summary>Creates a texture from premultiplied 0xAARRGGBB pixels (a copy).</summary>
	public IntPtr CreateTexture(uint[] argb, int width, int height)
	{
		var rgba = new byte[argb.Length * 4];
		for (int i = 0; i < argb.Length; i++)
		{
			uint c = argb[i];
			rgba[4 * i] = (byte)(c >> 16);
			rgba[4 * i + 1] = (byte)(c >> 8);
			rgba[4 * i + 2] = (byte)c;
			rgba[4 * i + 3] = (byte)(c >> 24);
		}

		var desc = new Imp.TextureDescriptor { PixelFormat = 0, Size = new Imp.ISize { W = width, H = height }, MipCount = 1 };
		fixed (byte* p = rgba)
		{
			var map = new Imp.Mapping { Data = p, Length = (ulong)rgba.Length };
			return Imp.Check(Imp.ImpellerTextureCreateWithContentsNew(this.Context, &desc, &map, IntPtr.Zero), "texture");
		}
	}

	/// <summary>
	/// Copies the framebuffer into a new GL texture and wraps it as an Impeller texture (the retained previous frame of
	/// a partial repaint: Impeller's wrapped-FBO surface clears on every draw).
	/// </summary>
	public IntPtr SnapshotTexture()
	{
		this.egl.MakeCurrent();
		uint tex;
		Gl.GenTextures(1, &tex);
		Gl.BindTexture(Gl.GL_TEXTURE_2D, tex);
		Gl.TexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, (int)Gl.GL_NEAREST);
		Gl.TexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, (int)Gl.GL_NEAREST);
		Gl.BindFramebuffer(Gl.GL_FRAMEBUFFER, this.fbo);
		Gl.CopyTexImage2D(Gl.GL_TEXTURE_2D, 0, Gl.GL_RGBA8, 0, 0, this.Width, this.Height, 0);
		Gl.BindTexture(Gl.GL_TEXTURE_2D, 0);
		this.textures.Add(tex);
		var desc = new Imp.TextureDescriptor { PixelFormat = 0, Size = new Imp.ISize { W = this.Width, H = this.Height }, MipCount = 1 };
		return Imp.Check(Imp.ImpellerTextureCreateWithOpenGLTextureHandleNew(this.Context, &desc, tex), "texture from GL handle");
	}

	/// <summary>Reads the framebuffer and saves it as PNG.</summary>
	public void SavePng(string path)
	{
		this.egl.MakeCurrent();
		var keep = this.Pixels;
		this.Pixels = Array.Empty<byte>();
		this.builder = IntPtr.Zero;
		int bytes = this.Width * this.Height * 4;
		var px = new byte[bytes];
		Gl.BindFramebuffer(Gl.GL_FRAMEBUFFER, this.fbo);
		Gl.PixelStorei(Gl.GL_PACK_ALIGNMENT, 1);
		fixed (byte* p = px)
		{
			Gl.ReadPixels(0, 0, this.Width, this.Height, Gl.GL_RGBA, Gl.GL_UNSIGNED_BYTE, p);
		}

		this.Pixels = keep;
		Png.SaveRgba(px, this.Width, this.Height, path, bottomUp: true);
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		this.egl.MakeCurrent();
		Imp.ImpellerPaintRelease(this.white);
		Imp.ImpellerSurfaceRelease(this.surface);
		Imp.ImpellerContextRelease(this.Context);
		uint id = this.fbo;
		Gl.DeleteFramebuffers(1, &id);
		id = this.color;
		Gl.DeleteRenderbuffers(1, &id);
		id = this.depthStencil;
		Gl.DeleteRenderbuffers(1, &id);
		foreach (uint t in this.textures)
		{
			id = t;
			Gl.DeleteTextures(1, &id);
		}

		this.egl.Dispose();
	}

	private void Submit()
	{
		IntPtr list = Imp.Check(Imp.ImpellerDisplayListBuilderCreateDisplayListNew(this.builder), "display list");
		Imp.ImpellerDisplayListBuilderRelease(this.builder);
		this.builder = IntPtr.Zero;
		bool ok = Imp.ImpellerSurfaceDrawDisplayList(this.surface, list);
		Imp.ImpellerDisplayListRelease(list);
		if (!ok)
		{
			throw new InvalidOperationException("Impeller: ImpellerSurfaceDrawDisplayList failed.");
		}
	}
}

/// <summary>Small Impeller helpers: paints, paths, text.</summary>
internal static unsafe class ImpPaint
{
	/// <summary>A fill paint of one colour (0xAARRGGBB).</summary>
	public static IntPtr Fill(uint argb)
	{
		var p = Imp.ImpellerPaintNew();
		var c = Imp.Color.From(argb);
		Imp.ImpellerPaintSetColor(p, &c);
		return p;
	}

	/// <summary>A stroke paint.</summary>
	public static IntPtr Stroke(uint argb, float width, Imp.StrokeJoin join = Imp.StrokeJoin.Miter, Imp.StrokeCap cap = Imp.StrokeCap.Butt)
	{
		var p = Fill(argb);
		Imp.ImpellerPaintSetDrawStyle(p, Imp.DrawStyle.Stroke);
		Imp.ImpellerPaintSetStrokeWidth(p, width);
		Imp.ImpellerPaintSetStrokeJoin(p, join);
		Imp.ImpellerPaintSetStrokeCap(p, cap);
		return p;
	}

	/// <summary>Sets the colour of a paint.</summary>
	public static void SetColor(IntPtr paint, uint argb)
	{
		var c = Imp.Color.From(argb);
		Imp.ImpellerPaintSetColor(paint, &c);
	}

	/// <summary>A polyline or polygon path from flat x,y pairs.</summary>
	public static IntPtr Poly(float[] xy, bool closed, Imp.FillType fill = Imp.FillType.NonZero)
	{
		var b = Imp.ImpellerPathBuilderNew();
		AddPoly(b, xy, closed);
		var path = Imp.ImpellerPathBuilderTakePathNew(b, fill);
		Imp.ImpellerPathBuilderRelease(b);
		return path;
	}

	/// <summary>One even-odd path from rings (FillPolygon, urban areas).</summary>
	public static IntPtr Rings(float[][] rings)
	{
		var b = Imp.ImpellerPathBuilderNew();
		foreach (var r in rings)
		{
			if (r.Length >= 6)
			{
				AddPoly(b, r, closed: true);
			}
		}

		var path = Imp.ImpellerPathBuilderTakePathNew(b, Imp.FillType.EvenOdd);
		Imp.ImpellerPathBuilderRelease(b);
		return path;
	}

	private static void AddPoly(IntPtr b, float[] xy, bool closed)
	{
		var p = new Imp.Point(xy[0], xy[1]);
		Imp.ImpellerPathBuilderMoveTo(b, &p);
		for (int i = 2; i + 1 < xy.Length; i += 2)
		{
			p = new Imp.Point(xy[i], xy[i + 1]);
			Imp.ImpellerPathBuilderLineTo(b, &p);
		}

		if (closed)
		{
			Imp.ImpellerPathBuilderClose(b);
		}
	}
}

/// <summary>
/// Impeller's text: a typography context with the benchmark font registered under its family name, paragraph styles
/// per (size, colour, decoration), and one paragraph (shaping and layout, no wrapping) per line drawn. Decorated text
/// gets the paragraph's underline; the line-through decoration is not drawn by this SDK build, so the strikeout is a
/// rectangle at the font's OS/2 strikeout position and size (as the SkiaSharp suite draws both decorations).
/// </summary>
internal sealed unsafe class ImpText : IDisposable
{
	private const string Alias = "BenchFont";
	private static readonly byte[] AliasZ = Encoding.ASCII.GetBytes(Alias + "\0");
	private readonly IntPtr typography;
	private readonly GCHandle fontData;
	private readonly Dictionary<(float, uint, bool), (IntPtr Style, IntPtr Paint)> styles = new();
	private readonly float strikePosition;
	private readonly float strikeSize;

	public ImpText()
	{
		this.typography = Imp.Check(Imp.ImpellerTypographyContextNew(), "typography context");
		string file = Inputs.FontFile ?? throw new FileNotFoundException("Impeller needs a font file: set BENCH_FONT_FILE.");
		byte[] bytes = File.ReadAllBytes(file);
		(this.strikePosition, this.strikeSize) = Strikeout(bytes);
		this.fontData = GCHandle.Alloc(bytes, GCHandleType.Pinned);
		var map = new Imp.Mapping { Data = (byte*)this.fontData.AddrOfPinnedObject(), Length = (ulong)bytes.Length };
		fixed (byte* alias = AliasZ)
		{
			if (!Imp.ImpellerTypographyContextRegisterFont(this.typography, &map, IntPtr.Zero, alias))
			{
				throw new InvalidOperationException("Impeller: font registration failed: " + file);
			}
		}
	}

	/// <summary>Lays out one line and draws it with its top-left at (x, y) (the line box top: ascent above the baseline).</summary>
	public void Draw(IntPtr dl, string text, float x, float y, float size, uint argb, bool decorated = false)
	{
		var style = this.Style(size, argb, decorated);
		var pb = Imp.ImpellerParagraphBuilderNew(this.typography);
		Imp.ImpellerParagraphBuilderPushStyle(pb, style);
		int max = Encoding.UTF8.GetMaxByteCount(text.Length);
		Span<byte> utf8 = max <= 1024 ? stackalloc byte[max] : new byte[max];
		int n = Encoding.UTF8.GetBytes(text, utf8);
		fixed (byte* p = utf8)
		{
			Imp.ImpellerParagraphBuilderAddText(pb, p, (uint)n);
		}

		var paragraph = Imp.ImpellerParagraphBuilderBuildParagraphNew(pb, 1e6f);
		Imp.ImpellerParagraphBuilderRelease(pb);
		var at = new Imp.Point(x, y);
		Imp.ImpellerDisplayListBuilderDrawParagraph(dl, paragraph, &at);
		if (decorated)
		{
			float baseline = y + Imp.ImpellerParagraphGetAlphabeticBaseline(paragraph);
			var strike = new Imp.Rect(x, baseline - this.strikePosition * size, Imp.ImpellerParagraphGetLongestLineWidth(paragraph), Math.Max(1, this.strikeSize * size));
			Imp.ImpellerDisplayListBuilderDrawRect(dl, &strike, this.styles[(size, argb, decorated)].Paint);
		}

		Imp.ImpellerParagraphRelease(paragraph);
	}

	public void Dispose()
	{
		foreach (var (style, paint) in this.styles.Values)
		{
			Imp.ImpellerParagraphStyleRelease(style);
			Imp.ImpellerPaintRelease(paint);
		}

		Imp.ImpellerTypographyContextRelease(this.typography);
		this.fontData.Free();
	}

	/// <summary>Reads the OS/2 strikeout position and size, in ems, from a TrueType/OpenType font.</summary>
	private static (float Position, float Size) Strikeout(byte[] font)
	{
		static int U16(byte[] b, int o) => (b[o] << 8) | b[o + 1];
		static int S16(byte[] b, int o) => (short)U16(b, o);
		static int U32(byte[] b, int o) => (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
		int tables = U16(font, 4), head = -1, os2 = -1;
		for (int i = 0; i < tables; i++)
		{
			int rec = 12 + 16 * i;
			string tag = Encoding.ASCII.GetString(font, rec, 4);
			if (tag == "head")
			{
				head = U32(font, rec + 8);
			}
			else if (tag == "OS/2")
			{
				os2 = U32(font, rec + 8);
			}
		}

		if (head < 0 || os2 < 0)
		{
			return (0.26f, 0.05f);
		}

		float upm = U16(font, head + 18);
		return (S16(font, os2 + 28) / upm, S16(font, os2 + 26) / upm);
	}

	private IntPtr Style(float size, uint argb, bool decorated)
	{
		if (!this.styles.TryGetValue((size, argb, decorated), out var s))
		{
			var style = Imp.ImpellerParagraphStyleNew();
			var paint = ImpPaint.Fill(argb);
			Imp.ImpellerParagraphStyleSetForeground(style, paint);
			fixed (byte* alias = AliasZ)
			{
				Imp.ImpellerParagraphStyleSetFontFamily(style, alias);
			}

			Imp.ImpellerParagraphStyleSetFontSize(style, size);
			if (decorated)
			{
				// Underline (type 1), solid, in the text colour, the font's thickness.
				var d = new Imp.TextDecoration { Types = 1, Color = Imp.Color.From(argb), Style = 0, ThicknessMultiplier = 1 };
				Imp.ImpellerParagraphStyleSetTextDecoration(style, &d);
			}

			s = (style, paint);
			this.styles[(size, argb, decorated)] = s;
		}

		return s.Style;
	}
}

/// <summary>Writes PNG files (RGBA8, no filter, zlib) without an imaging library.</summary>
internal static class Png
{
	/// <summary>Saves RGBA pixels; <paramref name="bottomUp"/> flips OpenGL's row order.</summary>
	public static void SaveRgba(byte[] rgba, int width, int height, string path, bool bottomUp)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		using var raw = new MemoryStream();
		using (var z = new ZLibStream(raw, CompressionLevel.Fastest, leaveOpen: true))
		{
			for (int y = 0; y < height; y++)
			{
				int row = bottomUp ? height - 1 - y : y;
				z.WriteByte(0);
				z.Write(rgba, row * width * 4, width * 4);
			}
		}

		using var f = File.Create(path);
		f.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
		var ihdr = new byte[13];
		BigEndian(ihdr, 0, (uint)width);
		BigEndian(ihdr, 4, (uint)height);
		ihdr[8] = 8;
		ihdr[9] = 6;
		Chunk(f, "IHDR", ihdr);
		Chunk(f, "IDAT", raw.ToArray());
		Chunk(f, "IEND", Array.Empty<byte>());
	}

	private static void Chunk(Stream s, string type, byte[] data)
	{
		var len = new byte[4];
		BigEndian(len, 0, (uint)data.Length);
		s.Write(len);
		var td = Encoding.ASCII.GetBytes(type).Concat(data).ToArray();
		s.Write(td);
		var crc = new byte[4];
		BigEndian(crc, 0, Crc(td));
		s.Write(crc);
	}

	private static uint Crc(byte[] data)
	{
		uint c = 0xFFFFFFFF;
		foreach (byte b in data)
		{
			c ^= b;
			for (int k = 0; k < 8; k++)
			{
				c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
			}
		}

		return ~c;
	}

	private static void BigEndian(byte[] b, int o, uint v)
	{
		b[o] = (byte)(v >> 24);
		b[o + 1] = (byte)(v >> 16);
		b[o + 2] = (byte)(v >> 8);
		b[o + 3] = (byte)v;
	}
}

/// <summary>
/// The memory suite has no Impeller cases (its memory is mostly in the GPU driver, which the process counters do not
/// compare fairly with CPU renderers).
/// </summary>
public static class MemoryCases
{
	/// <summary>Returns no cases.</summary>
	public static IReadOnlyList<MemoryCase> All() => Array.Empty<MemoryCase>();
}

/// <summary>
/// The Impeller runner's result rows: the report column names, the device in the note of every row, and the cases
/// reported as not applicable instead of being approximated.
/// </summary>
public static class ImpellerCases
{
	/// <summary>The cases without a faithful Impeller equivalent: (suite, case, reason).</summary>
	public static readonly (string Suite, string Case, string Reason)[] NotApplicable =
	{
		("DrawText", "Case=Outlined", "not applicable: the Impeller SDK has no API for glyph outlines (text to path); not approximated"),
	};

	/// <summary>Completes the rows of a run.</summary>
	public static void Finish(List<ResultRow> rows, string run)
	{
		string device = "device: " + ImpellerInfo.Kind + " (" + ImpellerInfo.Renderer + "), OpenGL ES";
		if (ImpellerInfo.Kind == "software")
		{
			// llvmpipe rasterizes on its own threads (LP_NUM_THREADS, default: one per core), unlike the CPU engines.
			string threads = Environment.GetEnvironmentVariable("LP_NUM_THREADS") is { Length: > 0 } t ? t : Environment.ProcessorCount + " (one per core)";
			device += ", llvmpipe threads " + threads;
		}
		foreach (var r in rows.Where(r => r.Impl.StartsWith("Impeller", StringComparison.Ordinal)))
		{
			r.Note = r.Note == null ? device : r.Note + "; " + device;
		}

		foreach (var (suite, c, reason) in NotApplicable)
		{
			if (rows.Any(r => r.Suite == suite))
			{
				rows.RemoveAll(r => r.Suite == suite && r.Case == c);
				foreach (string impl in new[] { "Impeller", "Impeller Readback" })
				{
					rows.Add(new ResultRow { Suite = suite, Case = c, Impl = impl, Run = run, Note = reason });
				}
			}
		}
	}

	/// <summary>Returns whether a case runs (the not-applicable ones are skipped).</summary>
	public static bool Applies(string suite, IReadOnlyDictionary<string, object?> parameters) =>
		!(suite == "DrawText" && parameters.TryGetValue("Case", out var c) && Equals(c, "Outlined"));
}
