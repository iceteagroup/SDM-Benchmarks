using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Gpu;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Platform;
using System.Windows.Forms.Platform.Cocoa;
using System.Windows.Forms.Platform.Mac;

// MacSmoke <Off|Auto|Full> <width> <height> [check folder]: ms per frame, from the change to the presented window.
internal static unsafe class Program
{
    [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")] static extern nint CGWindowListCreateImage(CGRect r, uint list, uint window, uint options);
    [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")] static extern nint CGImageGetWidth(nint i);
    [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")] static extern nint CGImageGetHeight(nint i);
    [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")] static extern nint CGImageGetBytesPerRow(nint i);
    [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")] static extern nint CGImageGetDataProvider(nint i);
    [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")] static extern nint CGDataProviderCopyData(nint i);
    [DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")] static extern byte* CFDataGetBytePtr(nint d);

    sealed class View : Control
    {
        public Action<Graphics, int, Size>? Scene; public int Frame;
        public View() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.OptimizedDoubleBuffer, true); DoubleBuffered = false; }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) => Scene?.Invoke(e.Graphics, Frame, ClientSize);
    }

    static readonly Font Small = new("Arial", 10), Big = new("Arial", 22);
    static Bitmap photo = null!;

    static readonly Dictionary<string, Action<Graphics, int, Size>> Scenes = new()
    {
        ["app window"] = (g, f, s) =>
        {
            g.Clear(Color.WhiteSmoke); g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillRectangle(Brushes.SteelBlue, 0, 0, s.Width, 40); g.DrawString("Customers " + f, Big, Brushes.White, 10, 2);
            for (int y = 50, i = f; y < s.Height; y += 22, i++)
            {
                if ((i & 1) == 0) g.FillRectangle(Brushes.White, 0, y, s.Width, 22);
                for (int x = 8, c = 0; x < s.Width; x += 160, c++) g.DrawString($"Row {i} col {c}", Small, Brushes.Black, x, y + 3);
                g.DrawLine(Pens.LightGray, 0, y, s.Width, y);
            }
        },
        ["dashboard"] = (g, f, s) =>
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush b = new(new Rectangle(0, 0, s.Width, s.Height), Color.FromArgb(24, 28, 48), Color.FromArgb(60, 30, 80), 60F)) g.FillRectangle(b, 0, 0, s.Width, s.Height);
            for (int i = 0; i < 12; i++)
            {
                RectangleF card = new(20 + i % 4 * (s.Width - 20) / 4F, 20 + i / 4 * (s.Height - 20) / 3F, (s.Width - 100) / 4F, (s.Height - 80) / 3F);
                g.BlurRadius = 10; using (SolidBrush sh = new(Color.FromArgb(120, 0, 0, 0))) g.FillRoundedRectangle(sh, new RectangleF(card.X + 3, card.Y + 6, card.Width, card.Height), new SizeF(24, 24)); g.BlurRadius = 0;
                using (SolidBrush b = new(Color.FromArgb(230, 40, 44, 70))) g.FillRoundedRectangle(b, card, new SizeF(24, 24));
                using Pen p = new(Color.FromHsv(i * 30), 2.5F);
                PointF last = default;
                for (int k = 0; k <= 40; k++) { PointF q = new(card.X + 10 + k * (card.Width - 20) / 40, card.Y + card.Height * (0.6F + 0.25F * MathF.Sin((k + f + i * 9) * 0.25F))); if (k > 0) g.DrawLine(p, last, q); last = q; }
                g.DrawString($"Sensor {i}: {f}", Small, Brushes.White, card.X + 10, card.Y + 8);
            }
        },
        ["glow"] = (g, f, s) =>
        {
            g.Clear(Color.FromArgb(8, 8, 20)); g.SmoothingMode = SmoothingMode.AntiAlias; g.AdditiveBlending = true;
            for (int i = 0; i < 150; i++)
            {
                float a = i * 0.37F + f * 0.02F, x = s.Width * (0.5F + 0.45F * MathF.Sin(a * 1.3F + i)), y = s.Height * (0.5F + 0.45F * MathF.Cos(a + i * 2));
                using SolidBrush b = new(Color.FromArgb(150, Color.FromHsv(i * 7 % 360)));
                g.BlurRadius = 8; g.FillEllipse(b, x - 14, y - 14, 28, 28); g.BlurRadius = 0; g.FillEllipse(b, x - 6, y - 6, 12, 12);
            }
        },
        ["photo zoom"] = (g, f, s) =>
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic; float z = 1 + f % 60 * 0.01F;
            g.DrawImage(photo, new RectangleF(-(z - 1) * s.Width / 2 - 1, -(z - 1) * s.Height / 2 - 1, s.Width * z + 2, s.Height * z + 2));
        },
        ["photo zoom, caption"] = (g, f, s) => { Scenes!["photo zoom"](g, f, s); g.DrawString("Frame " + f, Big, Brushes.White, 20, 20); },
    };


    [STAThread]
    static int Main(string[] args)
    {
        string mode = args[0]; int w = int.Parse(args[1]), h = int.Parse(args[2]); string? check = args.Length > 3 ? args[3] : null;
        GpuMode m = Enum.Parse<GpuMode>(mode);
        GpuAcceleration.Mode = m;
        if (m != GpuMode.Off) GpuAcceleration.WarmUp();
        MacPlatform platform = new(); Application.SetPlatform(platform);
        float scale = platform.GetScreens().First(s => s.Primary).Scale;
        photo = new Bitmap(3000, 2000, PixelFormat.Format24bppRgb);
        using (Graphics g = Graphics.FromImage(photo)) { using LinearGradientBrush b = new(new Rectangle(0, 0, 3000, 2000), Color.Orange, Color.Navy, 30F); g.FillRectangle(b, 0, 0, 3000, 2000); Random r = new(3); for (int i = 0; i < 900; i++) { using SolidBrush q = new(Color.FromArgb(r.Next(256), r.Next(256), r.Next(256))); g.FillEllipse(q, r.Next(3000), r.Next(2000), r.Next(20, 120), r.Next(20, 120)); } }
        using Form form = new() { FormBorderStyle = Enum.Parse<FormBorderStyle>(Environment.GetEnvironmentVariable("BORDER") ?? "Sizable"), StartPosition = FormStartPosition.Manual, Location = new Point(0, 30), ClientSize = new Size((int)(w / scale), (int)(h / scale)), Text = "GPU window test" };
        View view = new() { Dock = DockStyle.Fill };
        form.Controls.Add(view); form.Show(); Pump(500);
        MacWindow window = platform.Windows.First(x => x.Kind == PlatformWindowKind.Normal);
        FieldInfo? onGpu = typeof(MacWindow).GetField("_onGpu", BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo? later = typeof(MacWindow).GetField("_presentWhenVisible", BindingFlags.NonPublic | BindingFlags.Instance);
        string Where() => later?.GetValue(window) is true ? "nothing, window not visible" : onGpu?.GetValue(window) is true ? "gpu" : "memory";
        Console.WriteLine($"# {mode} {w}x{h} scale {scale}; {GpuAcceleration.Status}");
        foreach (var (name, scene) in Scenes)
        {
            view.Scene = scene; Run(name, () => { view.Frame++; view.Invalidate(); view.Update(); });
            Check(name, form, window, check, mode);
        }

        // A caret: a small area painted again.
        view.Scene = Scenes["app window"]; view.Frame = 0; view.Invalidate(); view.Update();
        Action<Graphics, int, Size> all = Scenes["app window"];
        view.Scene = (g, f, s) => { g.FillRectangle((f & 1) == 0 ? Brushes.Black : Brushes.White, 300, 300, 2, 18); };
        Run("caret", () => { view.Frame++; view.Invalidate(new Rectangle(300, 300, 2, 18)); view.Update(); });
        Check("caret", form, window, check, mode);

        // Scrolling real controls.
        form.Controls.Remove(view);
        Panel panel = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
        for (int i = 0; i < 300; i++)
        {
            panel.Controls.Add(new Label { Text = "Label " + i, Location = new Point(20, i * 40 + 8), AutoSize = true });
            panel.Controls.Add(new Button { Text = "Button " + i, Bounds = new Rectangle(200, i * 40 + 4, 160, 30) });
            panel.Controls.Add(new TextBox { Text = "Text " + i, Bounds = new Rectangle(400, i * 40 + 6, 300, 26) });
        }
        form.Controls.Add(panel); Pump(300);
        int pos = 0, step = 11;
        Run("scroll controls", () => { pos += step; if (pos > 9000 || pos < 1) step = -step; panel.AutoScrollPosition = new Point(0, pos); panel.Update(); Application.DoEvents(); });
        Check("scroll", form, window, check, mode);

        // Resizing, hiding and showing.
        if (check != null)
        {
            form.Controls.Remove(panel); form.Controls.Add(view); view.Scene = Scenes["dashboard"];
            for (int i = 0; i < 40; i++) { form.ClientSize = new Size((int)(w / scale) - 200 + i * 4, (int)(h / scale) - 200 + i * 3); view.Frame++; view.Invalidate(); Application.DoEvents(); }
            Check("resized", form, window, check, mode);
            using (Bitmap b = new(form.Width, form.Height)) form.DrawToBitmap(b, new Rectangle(Point.Empty, form.Size));
            view.Frame++; view.Invalidate(new Rectangle(0, 0, 200, 100)); view.Update();
            Check("after a read", form, window, check, mode);
            form.Hide(); Pump(200); form.Show(); Pump(300); Check("shown again", form, window, check, mode);
            // From the GPU to memory and back while the window is open.
            GpuAcceleration.Mode = GpuMode.Off; view.Scene = Scenes["app window"]; view.Frame++; view.Invalidate(); view.Update(); Check("mode off", form, window, check, mode);
            GpuAcceleration.Mode = m; view.Scene = Scenes["dashboard"]; view.Frame++; view.Invalidate(); view.Update(); Check("mode on again", form, window, check, mode);
            // The driver fails while the only copy is on the GPU.
            if (m != GpuMode.Off)
            {
                view.Frame++; view.Invalidate(); view.Update();
                object engine = typeof(GpuAcceleration).Assembly.GetType("System.Drawing.Gpu.GpuEngine")!.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
                engine.GetType().GetMethod("LoseDeviceForTests", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.Invoke(engine, null);
                view.Invalidate(new Rectangle(0, 0, 50, 50)); view.Update();
                Check("driver lost", form, window, check, mode);
            }
        }
        Console.WriteLine("# " + GpuAcceleration.Status);
        return 0;

        void Run(string name, Action frame)
        {
            for (int i = 0; i < 20; i++) frame();
            Application.DoEvents();
            List<double> times = new(); TimeSpan cpu = Process.GetCurrentProcess().TotalProcessorTime; Stopwatch total = Stopwatch.StartNew(); int onGpuFrames = 0;
            while (total.ElapsedMilliseconds < 2500 || times.Count < 10)
            {
                long t = Stopwatch.GetTimestamp(); frame(); times.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds); if (Where() == "gpu") onGpuFrames++;
                if (times.Count % 8 == 0) Application.DoEvents();
            }
            double avg = total.Elapsed.TotalMilliseconds / times.Count, used = (Process.GetCurrentProcess().TotalProcessorTime - cpu).TotalMilliseconds / times.Count; times.Sort();
            Console.WriteLine($"{mode},{w}x{h},{name},avg {avg:0.00},median {times[times.Count / 2]:0.00},p95 {times[times.Count * 95 / 100]:0.00},cpu {used:0.00},frames {times.Count},shown from gpu {onGpuFrames}");
        }

        // Compares the window on the screen with what the form drew.
        void Check(string name, Form f, MacWindow win, string? folder, string tag)
        {
            if (folder == null) return;
            string place = Where(); Pump(150);
            nint ns = win.NativeHandle; uint id = (uint)ObjC.Send(ns, "windowNumber");
            nint image = CGWindowListCreateImage(new CGRect(double.PositiveInfinity, double.PositiveInfinity, 0, 0), 8, id, 1);
            if (image == 0) { Console.WriteLine($"CHECK {name}: no screen image"); return; }
            int iw = (int)CGImageGetWidth(image), ih = (int)CGImageGetHeight(image), stride = (int)CGImageGetBytesPerRow(image); byte* p = CFDataGetBytePtr(CGDataProviderCopyData(CGImageGetDataProvider(image)));
            using Bitmap raw = new(iw, ih, stride, PixelFormat.Format32bppPArgb, (nint)p); using Bitmap seen = OnWhite(raw);
            object top = typeof(Form).Assembly.GetTypes().First(t => t.Name == "NTTopLevelWindow");
            Bitmap? drawn = null;
            foreach (object? sink in new[] { typeof(MacWindow).GetProperty("Sink", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(win) })
                drawn = sink!.GetType().GetField("_surface", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(sink) as Bitmap;
            using Bitmap own = (Bitmap)drawn!.Clone(); using Bitmap copy = OnWhite(own);
            long sum = 0, bad = 0, n = 0; int cw = Math.Min(iw, copy.Width), ch = Math.Min(ih, copy.Height);
            for (int y = 0; y < ch; y += 3) for (int x = 0; x < cw; x += 3) { Color a = seen.GetPixel(x, y), b = copy.GetPixel(x, y); int d = Math.Max(Math.Abs(a.R - b.R), Math.Max(Math.Abs(a.G - b.G), Math.Abs(a.B - b.B))); sum += d; n++; if (d > 24) bad++; }
            Console.WriteLine($"CHECK {tag} {name}: shown from {place}, screen {iw}x{ih} drawn {copy.Width}x{copy.Height}, mean difference {sum / (double)n:0.00}, over 24: {100.0 * bad / n:0.00}%");
            // The rounded corners, with their transparency.
            int worst = 0, clear = 0; foreach ((int X, int Y) c in new[] { (0, 0), (Math.Min(iw, own.Width) - 24, 0), (0, Math.Min(ih, own.Height) - 24), (Math.Min(iw, own.Width) - 24, Math.Min(ih, own.Height) - 24) })
                for (int y = 0; y < 24; y++) for (int x = 0; x < 24; x++) { Color a = raw.GetPixel(c.X + x, c.Y + y), b = own.GetPixel(c.X + x, c.Y + y), v = seen.GetPixel(c.X + x, c.Y + y), d = copy.GetPixel(c.X + x, c.Y + y); if (b.A == 0) clear++; worst = Math.Max(worst, Math.Max(Math.Abs(a.A - b.A), Math.Max(Math.Abs(v.R - d.R), Math.Abs(v.B - d.B)))); }
            Console.WriteLine($"  corners: largest difference {worst}, see-through pixels {clear}");
            Directory.CreateDirectory(folder); string file = Path.Combine(folder, $"{tag}-{name.Replace(' ', '-').Replace(",", "")}");
            seen.Save(file + "-screen.png", ImageFormat.Png); if (bad * 100 > n) copy.Save(file + "-drawn.png", ImageFormat.Png);
        }

        static Bitmap OnWhite(Bitmap b)
        {
            Bitmap r = new(b.Width, b.Height, PixelFormat.Format32bppRgb); GpuMode was = GpuAcceleration.Mode; GpuAcceleration.Mode = GpuMode.Off;
            using (Graphics g = Graphics.FromImage(r)) { g.Clear(Color.White); g.DrawImageUnscaled(b, 0, 0); }
            GpuAcceleration.Mode = was; return r;
        }

        static void Pump(int ms) { Stopwatch s = Stopwatch.StartNew(); while (s.ElapsedMilliseconds < ms) { Application.DoEvents(); Thread.Sleep(5); } }
    }
}

internal static class ColorHelp
{
    extension(Color)
    {
        public static Color FromHsv(float h)
        {
            float x = 1 - MathF.Abs(h / 60 % 2 - 1); (float r, float g, float b) = ((int)(h / 60) % 6) switch { 0 => (1F, x, 0F), 1 => (x, 1F, 0F), 2 => (0F, 1F, x), 3 => (0F, x, 1F), 4 => (x, 0F, 1F), _ => (1F, 0F, x) };
            return Color.FromArgb((int)(r * 255), (int)(g * 255), (int)(b * 255));
        }
    }
}
