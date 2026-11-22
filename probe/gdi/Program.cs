// GDI+ text-measuring probe (probe/README.md): records how System.Drawing.Common (GDI+) on Windows measures text, as
// exact float results in compact JSON, so that the SDM can be tuned to match.
//
//   GdiProbe smoothing <out.json>                 the font-smoothing settings (registry and SystemParametersInfo)
//   GdiProbe set-smoothing <type> <out.json>      SPI_SETFONTSMOOTHING on and SPI_SETFONTSMOOTHINGTYPE=<type>
//                                                 (1 standard, 2 ClearType) for the current user, before/after
//   GdiProbe env <out.json>                       Windows, GDI+ and runtime versions
//   GdiProbe measure <cases.json> <out.json> <label>
//                                                 the measurements (b)-(e) of probe/README.md
//
// Every measurement runs on a 96-dpi Graphics from a Bitmap, fonts in GraphicsUnit.Point, results in pixels.

using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Win32;

namespace GdiProbe;

internal static class Program
{
	private static readonly TextRenderingHint[] Hints =
	[
		TextRenderingHint.SystemDefault, TextRenderingHint.SingleBitPerPixelGridFit, TextRenderingHint.AntiAliasGridFit,
		TextRenderingHint.AntiAlias, TextRenderingHint.ClearTypeGridFit,
	];

	private static int Main(string[] args)
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		if (args.Length < 2)
		{
			Console.Error.WriteLine("usage: GdiProbe smoothing|set-smoothing|env|measure ...");
			return 2;
		}
		try
		{
			switch (args[0])
			{
				case "smoothing":
					WriteJson(args[1], w => Smoothing.Write(w));
					return 0;
				case "set-smoothing":
					WriteJson(args[2], w => Smoothing.Set(w, uint.Parse(args[1], CultureInfo.InvariantCulture)));
					return 0;
				case "env":
					WriteJson(args[1], Env.Write);
					return 0;
				case "measure":
					var cases = Cases.Load(args[1]);
					WriteJson(args[2], w => new Measure(cases, w).Run(args.Length > 3 ? args[3] : "run"));
					return 0;
				default:
					Console.Error.WriteLine($"unknown command {args[0]}");
					return 2;
			}
		}
		catch (Exception e)
		{
			Console.Error.WriteLine(e);
			return 1;
		}
	}

	// Writes to <path>.tmp and renames it; when the body throws, <path> holds {"error": ...} instead of a truncated file.
	private static void WriteJson(string path, Action<Utf8JsonWriter> body)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		string temp = path + ".tmp";
		var options = new JsonWriterOptions { Indented = false, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
		long length;
		try
		{
			using var stream = File.Create(temp);
			using var writer = new Utf8JsonWriter(stream, options);
			writer.WriteStartObject();
			body(writer);
			writer.WriteEndObject();
			writer.Flush();
			length = stream.Length;
		}
		catch (Exception e)
		{
			using (var stream = File.Create(path))
			using (var writer = new Utf8JsonWriter(stream, options))
			{
				writer.WriteStartObject();
				writer.WriteString("error", e.ToString());
				writer.WriteEndObject();
			}
			File.Delete(temp);
			throw;
		}
		File.Move(temp, path, overwrite: true);
		Console.WriteLine($"{path}: {length / 1024.0 / 1024.0:F1} MB");
	}

	internal static string HintName(TextRenderingHint hint) => hint.ToString();

	internal static IReadOnlyList<TextRenderingHint> AllHints => Hints;
}

/// <summary>The shared inputs (probe/cases.json).</summary>
internal sealed class Cases
{
	public required string[] Fonts { get; init; }
	public required string[] SymbolFonts { get; init; }
	public required float[] SizesPt { get; init; }
	public required string[] Strings { get; init; }
	public required string RangeText { get; init; }
	public required int[][] Ranges { get; init; }
	public required float[] RangeSizesPt { get; init; }
	public required string Paragraph { get; init; }
	public required int[] WrapWidths { get; init; }
	public required int WrapHeightMin { get; init; }
	public required int WrapHeightMax { get; init; }
	public required float[] WrapSizesPt { get; init; }
	public required string[] ScriptBaseFonts { get; init; }
	public required float ScriptSizePt { get; init; }
	public required string[] FallbackFonts { get; init; }
	public required Dictionary<string, string> Scripts { get; init; }

	public static Cases Load(string path) =>
		JsonSerializer.Deserialize<Cases>(File.ReadAllText(path), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			ReadCommentHandling = JsonCommentHandling.Skip,
		}) ?? throw new InvalidDataException(path);

	/// <summary>The (b) strings: the fixed strings, then each printable ASCII character.</summary>
	public List<string> TextStrings()
	{
		var list = new List<string>(Strings);
		for (int c = 0x20; c <= 0x7E; c++)
			list.Add(((char)c).ToString());
		return list;
	}

	/// <summary>The (b) strings of a symbol font: the fixed strings, then 0x20-0xFF, then U+F020-U+F0FF.</summary>
	public List<string> SymbolStrings()
	{
		var list = new List<string>(Strings);
		for (int c = 0x20; c <= 0xFF; c++)
			list.Add(((char)c).ToString());
		for (int c = 0xF020; c <= 0xF0FF; c++)
			list.Add(((char)c).ToString());
		return list;
	}
}

/// <summary>The measurements (b)-(e).</summary>
internal sealed class Measure(Cases cases, Utf8JsonWriter w)
{
	private readonly Bitmap _bitmap = CreateBitmap();
	private readonly HashSet<string> _families = new(StringComparer.OrdinalIgnoreCase);

	private static Bitmap CreateBitmap()
	{
		var bitmap = new Bitmap(64, 64, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
		bitmap.SetResolution(96, 96);
		return bitmap;
	}

	private static (string Name, StringFormat Format)[] Formats()
	{
		static StringFormat Trailing(StringFormat f)
		{
			var clone = (StringFormat)f.Clone();
			clone.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
			return clone;
		}
		return
		[
			("typographic", (StringFormat)StringFormat.GenericTypographic.Clone()),
			("typographic+trailing", Trailing(StringFormat.GenericTypographic)),
			("default", (StringFormat)StringFormat.GenericDefault.Clone()),
			("default+trailing", Trailing(StringFormat.GenericDefault)),
		];
	}

	public void Run(string label)
	{
		var total = Stopwatch.StartNew();
		w.WriteString("label", label);
		w.WriteString("started", DateTime.UtcNow.ToString("o"));
		w.WriteString("units", "pixels on a 96-dpi Bitmap Graphics; fonts in GraphicsUnit.Point");
		w.WriteStartObject("smoothing");
		Smoothing.Write(w);
		w.WriteEndObject();

		using (var g = Graphics.FromImage(_bitmap))
		{
			w.WriteNumber("dpiX", g.DpiX);
			w.WriteNumber("dpiY", g.DpiY);
			w.WriteString("pageUnit", g.PageUnit.ToString());
		}

		w.WriteStartArray("families");
		foreach (var family in FontFamily.Families)
		{
			_families.Add(family.Name);
			w.WriteStringValue(family.Name);
		}
		w.WriteEndArray();
		using (var installed = new InstalledFontCollection())
		{
			w.WriteNumber("installedFamilyCount", installed.Families.Length);
			foreach (var family in installed.Families)
				_families.Add(family.Name);
		}

		w.WriteStartObject("fontsPresent");
		foreach (var name in cases.Fonts.Concat(cases.ScriptBaseFonts).Concat(cases.FallbackFonts).Distinct())
			w.WriteBoolean(name, Exists(name));
		w.WriteEndObject();

		w.WriteStartArray("hints");
		foreach (var hint in Program.AllHints)
			w.WriteStringValue(Program.HintName(hint));
		w.WriteEndArray();
		w.WriteStartArray("formats");
		foreach (var (name, _) in Formats())
			w.WriteStringValue(name);
		w.WriteEndArray();
		w.WriteStartObject("strings");
		WriteStrings("text", cases.TextStrings());
		WriteStrings("symbol", cases.SymbolStrings());
		w.WriteEndObject();

		var timings = new Dictionary<string, double>();
		Time(timings, "metrics", FamilyMetrics);
		Time(timings, "strings", MeasureStrings);
		Time(timings, "ranges", MeasureRanges);
		Time(timings, "wrap", MeasureWrap);
		Time(timings, "scripts", MeasureScripts);

		w.WriteStartObject("timingsSeconds");
		foreach (var (k, v) in timings)
			w.WriteNumber(k, Math.Round(v, 2));
		w.WriteNumber("total", Math.Round(total.Elapsed.TotalSeconds, 2));
		w.WriteEndObject();
	}

	private void WriteStrings(string name, List<string> list)
	{
		w.WriteStartArray(name);
		foreach (var s in list)
			w.WriteStringValue(s);
		w.WriteEndArray();
	}

	private static void Time(Dictionary<string, double> timings, string name, Action action)
	{
		var sw = Stopwatch.StartNew();
		Console.WriteLine($"  {name}...");
		action();
		timings[name] = sw.Elapsed.TotalSeconds;
		Console.WriteLine($"  {name}: {sw.Elapsed.TotalSeconds:F1} s");
	}

	private bool Exists(string name)
	{
		if (!_families.Contains(name))
			return false;
		try
		{
			using var family = new FontFamily(name);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	private IEnumerable<string> Present(IEnumerable<string> names) => names.Where(Exists);

	/// <summary>Creates a font, or writes "error" and returns null (a family without the style, for example).</summary>
	private Font? CreateFont(string name, float sizePt, FontStyle style)
	{
		try
		{
			return new Font(name, sizePt, style, GraphicsUnit.Point);
		}
		catch (ArgumentException e)
		{
			w.WriteString("error", e.Message);
			return null;
		}
	}

	private static void WriteFontInfo(Utf8JsonWriter w, Font font, Graphics g)
	{
		w.WriteStartObject("fontInfo");
		w.WriteString("name", font.Name);
		w.WriteString("originalName", font.OriginalFontName);
		w.WriteString("style", font.Style.ToString());
		w.WriteNumber("sizeInPoints", font.SizeInPoints);
		w.WriteNumber("height", font.Height);
		w.WriteNumber("getHeightGraphics", font.GetHeight(g));
		w.WriteNumber("getHeight96", font.GetHeight(96));
		w.WriteNumber("gdiCharSet", font.GdiCharSet);
		w.WriteEndObject();
	}

	// (b) family metrics.
	private void FamilyMetrics()
	{
		w.WriteStartObject("familyMetrics");
		foreach (var name in Present(cases.Fonts.Concat(cases.ScriptBaseFonts).Concat(cases.FallbackFonts).Distinct()))
		{
			using var family = new FontFamily(name);
			w.WriteStartObject(name);
			foreach (var style in new[] { FontStyle.Regular, FontStyle.Bold, FontStyle.Italic, FontStyle.Bold | FontStyle.Italic })
				w.WriteBoolean("isStyleAvailable" + style.ToString().Replace(", ", ""), family.IsStyleAvailable(style));
			foreach (var style in new[] { FontStyle.Regular, FontStyle.Bold })
			{
				w.WriteStartObject(style.ToString());
				try
				{
					w.WriteNumber("emHeight", family.GetEmHeight(style));
					w.WriteNumber("cellAscent", family.GetCellAscent(style));
					w.WriteNumber("cellDescent", family.GetCellDescent(style));
					w.WriteNumber("lineSpacing", family.GetLineSpacing(style));
				}
				catch (Exception e)
				{
					w.WriteString("error", e.Message);
				}
				w.WriteEndObject();
			}
			w.WriteEndObject();
		}
		w.WriteEndObject();
	}

	// (b) MeasureString of the strings: per font, style, size, hint and format, the widths and heights in the order
	// of strings.text (or strings.symbol for a symbol font); "h" is one number when every height is the same.
	private void MeasureStrings()
	{
		var formats = Formats();
		var text = cases.TextStrings();
		var symbol = cases.SymbolStrings();
		var symbolFonts = new HashSet<string>(cases.SymbolFonts, StringComparer.OrdinalIgnoreCase);
		using var g = Graphics.FromImage(_bitmap);
		var widths = new float[symbol.Count];
		var heights = new float[symbol.Count];
		w.WriteStartArray("measureString");
		foreach (var name in Present(cases.Fonts))
		{
			bool isSymbol = symbolFonts.Contains(name);
			var strings = isSymbol ? symbol : text;
			foreach (var style in new[] { FontStyle.Regular, FontStyle.Bold })
			{
				foreach (var size in cases.SizesPt)
				{
					w.WriteStartObject();
					w.WriteString("font", name);
					w.WriteNumber("sizePt", size);
					w.WriteString("style", style.ToString());
					w.WriteString("strings", isSymbol ? "symbol" : "text");
					using var font = CreateFont(name, size, style);
					if (font != null)
					{
						WriteFontInfo(w, font, g);
						w.WriteStartObject("hints");
						foreach (var hint in Program.AllHints)
						{
							g.TextRenderingHint = hint;
							w.WriteStartObject(Program.HintName(hint));
							foreach (var (formatName, format) in formats)
							{
								for (int i = 0; i < strings.Count; i++)
								{
									var s = g.MeasureString(strings[i], font, PointF.Empty, format);
									widths[i] = s.Width;
									heights[i] = s.Height;
								}
								w.WriteStartObject(formatName);
								WriteFloats("w", widths, strings.Count, collapse: false);
								WriteFloats("h", heights, strings.Count, collapse: true);
								w.WriteEndObject();
							}
							w.WriteEndObject();
						}
						w.WriteEndObject();
					}
					w.WriteEndObject();
				}
			}
			w.Flush();
		}
		w.WriteEndArray();
	}

	private void WriteFloats(string name, float[] values, int count, bool collapse)
	{
		if (collapse && count > 0 && values.AsSpan(0, count).IndexOfAnyExcept(values[0]) < 0)
		{
			w.WriteNumber(name, values[0]);
			return;
		}
		w.WriteStartArray(name);
		for (int i = 0; i < count; i++)
			w.WriteNumberValue(values[i]);
		w.WriteEndArray();
	}

	// (c) MeasureCharacterRanges: the given ranges, then one range per character, layout rect 1000x100 at (0,0).
	private void MeasureRanges()
	{
		using var g = Graphics.FromImage(_bitmap);
		var text = cases.RangeText;
		var layout = new RectangleF(0, 0, 1000, 100);
		var sets = new (string Name, CharacterRange[] Ranges)[]
		{
			("given", cases.Ranges.Select(r => new CharacterRange(r[0], r[1])).ToArray()),
			("perChar", Enumerable.Range(0, text.Length).Select(i => new CharacterRange(i, 1)).ToArray()),
		};
		w.WriteStartObject("measureCharacterRangesInfo");
		w.WriteString("text", text);
		w.WriteStartArray("given");
		foreach (var r in cases.Ranges)
		{
			w.WriteStartArray();
			w.WriteNumberValue(r[0]);
			w.WriteNumberValue(r[1]);
			w.WriteEndArray();
		}
		w.WriteEndArray();
		w.WriteString("layout", "0,0,1000,100");
		w.WriteString("rects", "[x,y,width,height] of Region.GetBounds per range");
		w.WriteEndObject();
		w.WriteStartArray("measureCharacterRanges");
		foreach (var name in Present(cases.Fonts))
		{
			foreach (var size in cases.RangeSizesPt)
			{
				w.WriteStartObject();
				w.WriteString("font", name);
				w.WriteNumber("sizePt", size);
				using var font = CreateFont(name, size, FontStyle.Regular);
				if (font != null)
				{
					w.WriteStartObject("hints");
					foreach (var hint in Program.AllHints)
					{
						g.TextRenderingHint = hint;
						w.WriteStartObject(Program.HintName(hint));
						foreach (var (formatName, baseFormat) in new[] { ("default", StringFormat.GenericDefault), ("typographic", StringFormat.GenericTypographic) })
						{
							w.WriteStartObject(formatName);
							foreach (var (setName, ranges) in sets)
							{
								using var format = (StringFormat)baseFormat.Clone();
								w.WriteStartArray(setName);
								try
								{
									format.SetMeasurableCharacterRanges(ranges);
									var regions = g.MeasureCharacterRanges(text, font, layout, format);
									foreach (var region in regions)
									{
										var b = region.GetBounds(g);
										w.WriteStartArray();
										w.WriteNumberValue(b.X);
										w.WriteNumberValue(b.Y);
										w.WriteNumberValue(b.Width);
										w.WriteNumberValue(b.Height);
										w.WriteEndArray();
										region.Dispose();
									}
								}
								catch (Exception e)
								{
									w.WriteStringValue("error: " + e.Message);
								}
								w.WriteEndArray();
							}
							w.WriteEndObject();
						}
						w.WriteEndObject();
					}
					w.WriteEndObject();
				}
				w.WriteEndObject();
			}
		}
		w.WriteEndArray();
	}

	// (d) MeasureString with a layout size and charactersFitted/linesFilled: per font, size, width, hint and format,
	// arrays over the heights wrapHeightMin..wrapHeightMax (step 1 px).
	private void MeasureWrap()
	{
		using var g = Graphics.FromImage(_bitmap);
		int n = cases.WrapHeightMax - cases.WrapHeightMin + 1;
		var chars = new int[n];
		var lines = new int[n];
		var ws = new float[n];
		var hs = new float[n];
		w.WriteStartObject("wrapInfo");
		w.WriteString("paragraph", cases.Paragraph);
		w.WriteNumber("heightMin", cases.WrapHeightMin);
		w.WriteNumber("heightMax", cases.WrapHeightMax);
		w.WriteString("call", "MeasureString(paragraph, font, new SizeF(width, height), format, out charactersFitted, out linesFilled)");
		w.WriteEndObject();
		w.WriteStartArray("wrap");
		foreach (var name in Present(cases.Fonts))
		{
			foreach (var size in cases.WrapSizesPt)
			{
				w.WriteStartObject();
				w.WriteString("font", name);
				w.WriteNumber("sizePt", size);
				using var font = CreateFont(name, size, FontStyle.Regular);
				if (font != null)
				{
					w.WriteStartObject("widths");
					foreach (var width in cases.WrapWidths)
					{
						w.WriteStartObject(width.ToString(CultureInfo.InvariantCulture));
						foreach (var hint in Program.AllHints)
						{
							g.TextRenderingHint = hint;
							w.WriteStartObject(Program.HintName(hint));
							foreach (var (formatName, format) in new[] { ("default", StringFormat.GenericDefault), ("typographic", StringFormat.GenericTypographic) })
							{
								for (int i = 0; i < n; i++)
								{
									var s = g.MeasureString(cases.Paragraph, font, new SizeF(width, cases.WrapHeightMin + i), format, out chars[i], out lines[i]);
									ws[i] = s.Width;
									hs[i] = s.Height;
								}
								w.WriteStartObject(formatName);
								w.WriteStartArray("chars");
								foreach (var v in chars) w.WriteNumberValue(v);
								w.WriteEndArray();
								w.WriteStartArray("lines");
								foreach (var v in lines) w.WriteNumberValue(v);
								w.WriteEndArray();
								WriteFloats("w", ws, n, collapse: true);
								WriteFloats("h", hs, n, collapse: false);
								w.WriteEndObject();
							}
							w.WriteEndObject();
						}
						w.WriteEndObject();
					}
					w.WriteEndObject();
				}
				w.WriteEndObject();
			}
			w.Flush();
		}
		w.WriteEndArray();
	}

	// (e) Script fallback: the script strings in the base fonts (GDI+ falls back) and directly in the candidate
	// fallback fonts, at scriptSizePt, Regular, per hint, typographic and default; [width, height] per script key.
	private void MeasureScripts()
	{
		using var g = Graphics.FromImage(_bitmap);
		w.WriteStartObject("scripts");
		foreach (var (group, names) in new[] { ("base", cases.ScriptBaseFonts), ("fallback", cases.FallbackFonts) })
		{
			w.WriteStartArray(group);
			foreach (var name in names)
			{
				w.WriteStartObject();
				w.WriteString("font", name);
				w.WriteNumber("sizePt", cases.ScriptSizePt);
				if (!Exists(name))
				{
					w.WriteBoolean("missing", true);
					w.WriteEndObject();
					continue;
				}
				using var font = CreateFont(name, cases.ScriptSizePt, FontStyle.Regular);
				if (font != null)
				{
					WriteFontInfo(w, font, g);
					w.WriteStartObject("hints");
					foreach (var hint in Program.AllHints)
					{
						g.TextRenderingHint = hint;
						w.WriteStartObject(Program.HintName(hint));
						foreach (var (formatName, format) in new[] { ("typographic", StringFormat.GenericTypographic), ("default", StringFormat.GenericDefault) })
						{
							w.WriteStartObject(formatName);
							foreach (var (key, text) in cases.Scripts)
							{
								var s = g.MeasureString(text, font, PointF.Empty, format);
								w.WriteStartArray(key);
								w.WriteNumberValue(s.Width);
								w.WriteNumberValue(s.Height);
								w.WriteEndArray();
							}
							w.WriteEndObject();
						}
						w.WriteEndObject();
					}
					w.WriteEndObject();
				}
				w.WriteEndObject();
			}
			w.WriteEndArray();
		}
		w.WriteEndObject();
	}
}

/// <summary>The system font-smoothing settings: HKCU\Control Panel\Desktop and SystemParametersInfo.</summary>
internal static class Smoothing
{
	private const uint SPI_GETFONTSMOOTHING = 0x004A;
	private const uint SPI_SETFONTSMOOTHING = 0x004B;
	private const uint SPI_GETFONTSMOOTHINGTYPE = 0x200A;
	private const uint SPI_SETFONTSMOOTHINGTYPE = 0x200B;
	private const uint SPI_GETFONTSMOOTHINGCONTRAST = 0x200C;
	private const uint SPI_GETFONTSMOOTHINGORIENTATION = 0x2012;
	private const uint SPIF_UPDATEINIFILE = 0x01;
	private const uint SPIF_SENDCHANGE = 0x02;

	[DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
	private static extern bool SpiGet(uint action, uint uiParam, ref uint pvParam, uint winIni);

	[DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
	private static extern bool SpiSet(uint action, uint uiParam, IntPtr pvParam, uint winIni);

	[DllImport("kernel32.dll")]
	private static extern uint WTSGetActiveConsoleSessionId();

	public static void Write(Utf8JsonWriter w)
	{
		w.WriteStartObject("registry");
		try
		{
			using var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop");
			foreach (var name in new[] { "FontSmoothing", "FontSmoothingType", "FontSmoothingGamma", "FontSmoothingOrientation", "LogPixels", "Win8DpiScaling" })
			{
				var value = key?.GetValue(name);
				if (value == null)
					w.WriteNull(name);
				else
					w.WriteString(name, value.ToString());
			}
		}
		catch (Exception e)
		{
			w.WriteString("error", e.Message);
		}
		w.WriteEndObject();
		w.WriteStartObject("spi");
		Get(w, "SPI_GETFONTSMOOTHING", SPI_GETFONTSMOOTHING);
		Get(w, "SPI_GETFONTSMOOTHINGTYPE", SPI_GETFONTSMOOTHINGTYPE);
		Get(w, "SPI_GETFONTSMOOTHINGCONTRAST", SPI_GETFONTSMOOTHINGCONTRAST);
		Get(w, "SPI_GETFONTSMOOTHINGORIENTATION", SPI_GETFONTSMOOTHINGORIENTATION);
		w.WriteEndObject();
		w.WriteStartObject("session");
		w.WriteNumber("processSessionId", Process.GetCurrentProcess().SessionId);
		try
		{
			w.WriteNumber("activeConsoleSessionId", WTSGetActiveConsoleSessionId());
		}
		catch (Exception e)
		{
			w.WriteString("activeConsoleSessionId", "error " + e.GetType().Name);
		}
		w.WriteBoolean("userInteractive", Environment.UserInteractive);
		w.WriteString("userName", Environment.UserName);
		w.WriteEndObject();
	}

	private static void Get(Utf8JsonWriter w, string name, uint action)
	{
		uint value = 0;
		try
		{
			if (SpiGet(action, 0, ref value, 0))
				w.WriteNumber(name, value);
			else
				w.WriteString(name, $"error {Marshal.GetLastWin32Error()}");
		}
		catch (Exception e)
		{
			w.WriteString(name, "error " + e.GetType().Name);
		}
	}

	/// <summary>Turns font smoothing on and sets its type (1 standard, 2 ClearType), with SPIF_SENDCHANGE.</summary>
	public static void Set(Utf8JsonWriter w, uint type)
	{
		w.WriteStartObject("before");
		Write(w);
		w.WriteEndObject();
		w.WriteNumber("requestedType", type);
		bool on = SpiSet(SPI_SETFONTSMOOTHING, 1, IntPtr.Zero, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
		w.WriteBoolean("setFontSmoothingOk", on);
		if (!on)
			w.WriteNumber("setFontSmoothingError", Marshal.GetLastWin32Error());
		bool ok = SpiSet(SPI_SETFONTSMOOTHINGTYPE, 0, (IntPtr)type, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
		w.WriteBoolean("setFontSmoothingTypeOk", ok);
		if (!ok)
			w.WriteNumber("setFontSmoothingTypeError", Marshal.GetLastWin32Error());
		w.WriteStartObject("after");
		Write(w);
		w.WriteEndObject();
		uint now = 0;
		w.WriteBoolean("changed", SpiGet(SPI_GETFONTSMOOTHINGTYPE, 0, ref now, 0) && now == type);
	}
}

/// <summary>Windows, GDI+ and runtime versions.</summary>
internal static class Env
{
	public static void Write(Utf8JsonWriter w)
	{
		w.WriteString("osDescription", RuntimeInformation.OSDescription);
		w.WriteString("osVersion", Environment.OSVersion.VersionString);
		w.WriteString("framework", RuntimeInformation.FrameworkDescription);
		w.WriteString("processArchitecture", RuntimeInformation.ProcessArchitecture.ToString());
		w.WriteStartObject("windows");
		try
		{
			using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
			foreach (var name in new[] { "ProductName", "EditionID", "DisplayVersion", "CurrentBuild", "UBR", "BuildLabEx", "InstallationType" })
			{
				var value = key?.GetValue(name);
				if (value == null)
					w.WriteNull(name);
				else
					w.WriteString(name, value.ToString());
			}
		}
		catch (Exception e)
		{
			w.WriteString("error", e.Message);
		}
		w.WriteEndObject();

		var drawing = typeof(Graphics).Assembly;
		w.WriteString("systemDrawingCommon", drawing.GetName().Version?.ToString());
		w.WriteString("systemDrawingCommonInformational", FileVersionInfo.GetVersionInfo(drawing.Location).ProductVersion);

		// Load GDI+ and DirectWrite, then report the modules the process actually loaded.
		using (var bitmap = new Bitmap(4, 4))
		using (var g = Graphics.FromImage(bitmap))
		using (var font = new Font("Arial", 12))
			g.MeasureString("x", font);
		NativeLibrary.TryLoad("dwrite.dll", out _);
		w.WriteStartObject("modules");
		foreach (ProcessModule module in Process.GetCurrentProcess().Modules)
		{
			var file = Path.GetFileName(module.FileName).ToLowerInvariant();
			if (file is "gdiplus.dll" or "gdi32.dll" or "gdi32full.dll" or "dwrite.dll" or "user32.dll" or "win32u.dll" or "usp10.dll" or "uniscribe.dll" or "textshaping.dll" or "fontsub.dll" or "lpk.dll")
			{
				w.WriteStartObject(file);
				w.WriteString("path", module.FileName);
				w.WriteString("fileVersion", module.FileVersionInfo.FileVersion);
				w.WriteString("productVersion", module.FileVersionInfo.ProductVersion);
				w.WriteEndObject();
			}
		}
		w.WriteEndObject();
		w.WriteStartObject("smoothing");
		Smoothing.Write(w);
		w.WriteEndObject();
	}
}
