using System;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;

class Noor : Form
{
    [DllImport("user32.dll")]
    static extern IntPtr SetParent(IntPtr child, IntPtr parent);
    [DllImport("user32.dll")]
    static extern bool GetClientRect(IntPtr hwnd, out RECT r);
    [DllImport("user32.dll")]
    static extern bool IsWindow(IntPtr hwnd);
    struct RECT
    {
        public int x, y, w, h;
    }

    static Stopwatch clock = new Stopwatch();
    static Point start;
    static List<Noor> views = new List<Noor>();
    static Random rng = new Random();
    int W, H, C, L;
    IntPtr parent;
    bool economy;
    string[] names = "Beams|Binary Path|Black Hole|Bouncy Balls|Bubbles|Burn|Color Shift|Crumble|Decrypt|Error Correct|Expand|Fireworks|Highlight|Laser Etch|Matrix|Middle Out|Orbiting Volley|Overflow|Pour|Print|Rain|Random Sequence|Rings|Scattered|Slice|Slide|Smoke|Spotlights|Spray|Swarm|Sweep|Synth Grid|Thunderstorm|Unstable|VHS Tape|Waves|Wipe".Split('|');
    int[] order = new int[37];
    int index = 0, artIndex = 0;
    double epoch;
    const double PI = Math.PI;
    string[] fonts =
    {
        "Arabic Typesetting",
        "DecoType Thuluth",
        "Diwani Letter",
        "Traditional Arabic",
        "Aldhabi",
        "DecoType Naskh",
        "Sakkal Majalla"
    };
    int fontIndex, roundSlot;
    int[] deck;
    string[] blessings;
    static string[] Available(string[] candidates)
    {
        var found = new List<string>();
        foreach (string name in candidates)
        {
            try
            {
                using (var family = new FontFamily(name))
                    if (family.IsStyleAvailable(FontStyle.Regular))
                        found.Add(name);
            }
            catch (ArgumentException)
            {
            }
        }

        if (found.Count == 0)
            found.Add("Segoe UI");
        return found.ToArray();
    }

    void ChooseFont()
    {
        if (roundSlot >= deck.Length)
        {
            for (int i = 0; i < deck.Length; i++)
            {
                int j = rng.Next(i + 1);
                deck[i] = deck[j];
                deck[j] = i;
            }

            if (deck.Length > 1 && deck[0] == fontIndex)
            {
                int q = deck[0];
                deck[0] = deck[1];
                deck[1] = q;
            }

            roundSlot = 0;
        }

        fontIndex = deck[roundSlot++];
    }

    void Shuffle()
    {
        int prior = order[36];
        for (int i = 0; i < 37; i++)
        {
            int j = rng.Next(i + 1);
            order[i] = order[j];
            order[j] = i;
        }

        if (order[0] == prior)
        {
            order[0] = order[1];
            order[1] = prior;
        }
    }

    static double Sat(double x)
    {
        return Math.Max(0, Math.Min(1, x));
    }

    static double Ease(double x)
    {
        x = Sat(x);
        return x * x * (3 - 2 * x);
    }

    static Color Mix(Color a, Color b, double f)
    {
        return Color.FromArgb((int)(a.R + (b.R - a.R) * f), (int)(a.G + (b.G - a.G) * f), (int)(a.B + (b.B - a.B) * f));
    }

    static void Rosette(Graphics g, Pen p, float x, float y, float radius, int count)
    {
        PointF[] pts = new PointF[count * 2 + 1];
        for (int k = 0; k <= count * 2; k++)
        {
            double a = k * Math.PI / count, r = radius * (k % 2 == 0 ? 1 : .58);
            pts[k] = new PointF(x + (float)(r * Math.Cos(a)), y + (float)(r * Math.Sin(a)));
        }

        g.DrawLines(p, pts);
        for (int k = 0; k < count; k++)
            g.DrawLine(p, pts[k * 2], pts[((k + count / 2 - 1) % count) * 2]);
    }

    string[] palettes =
    {
        "Peacock Gold",
        "Sapphire Pearl",
        "Emerald Silk",
        "Damask Rose",
        "Amethyst",
        "Moonstone",
        "Amber Dusk",
        "Midnight Ice"
    };
    string[] scenes =
    {
        "Lanterns",
        "Celestial Atlas",
        "Arcades",
        "Silk Dunes",
        "Mosaic",
        "Lotus Court"
    };
    static readonly int[,] hues =
    {
        {
            0x020916,
            0x05343b,
            0xffd681,
            0xca862d,
            0x74ddcc
        },
        {
            0x030721,
            0x143768,
            0xe4f3ff,
            0x84acdb,
            0xffd899
        },
        {
            0x010f0d,
            0x0a4033,
            0xfae6aa,
            0xd1a152,
            0x73edd1
        },
        {
            0x150611,
            0x502038,
            0xffd6bd,
            0xe28b79,
            0xffbfcb
        },
        {
            0x0a061a,
            0x362058,
            0xecd4ff,
            0xc096e8,
            0xffd894
        },
        {
            0x06121a,
            0x1e394c,
            0xacf4ec,
            0x58bdbb,
            0xf7d4ac
        },
        {
            0x120909,
            0x462313,
            0xffdc96,
            0xf89f57,
            0xffbd8d
        },
        {
            0x030919,
            0x12224b,
            0xb9eaff,
            0x76abe0,
            0xb9afff
        }
    };
    int palette = -1, scene = -1;
    Queue<int> colors = new Queue<int>(), designs = new Queue<int>();
    Color metal, accent, shadow;
    int Pick(Queue<int> deck, int count, int prev)
    {
        if (deck.Count == 0)
        {
            int[] a = new int[count];
            for (int i = 0; i < count; i++)
            {
                int j = rng.Next(i + 1);
                a[i] = a[j];
                a[j] = i;
            }

            if (a[0] == prev)
            {
                a[0] = a[1];
                a[1] = prev;
            }

            foreach (int x in a)
                deck.Enqueue(x);
        }

        return deck.Dequeue();
    }

    // The active area is a view into ONE full-resolution, top-down DIB.
    // Compose everything off screen and present only once, even during fades.
    [StructLayout(LayoutKind.Sequential)]
    struct BitmapHeader
    {
        public int size, width, height;
        public short planes, bits;
        public int compression, bytes, xppm, yppm, used, important;
    }

    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc, ref BitmapHeader info, uint usage, out IntPtr pixels, IntPtr section, uint offset);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool GdiFlush();
    [DllImport("gdi32.dll")] static extern bool BitBlt(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, uint op);
    [DllImport("gdi32.dll")] static extern int SetStretchBltMode(IntPtr dc, int mode);
    [DllImport("gdi32.dll")] static extern bool StretchBlt(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, int sw, int sh, uint op);
    IntPtr surface, memoryDC, previousBitmap, pixelData;
    Bitmap frame;
    bool fullFrame;

    void OpenSurface()
    {
        var header = new BitmapHeader { size = 40, width = W, height = -H, planes = 1, bits = 32 };
        memoryDC = CreateCompatibleDC(IntPtr.Zero);
        surface = CreateDIBSection(memoryDC, ref header, 0, out pixelData, IntPtr.Zero, 0);
        if (surface == IntPtr.Zero || memoryDC == IntPtr.Zero)
            throw new OutOfMemoryException("Display buffer unavailable");
        previousBitmap = SelectObject(memoryDC, surface);
        frame = new Bitmap(C, H, W * 4, PixelFormat.Format32bppPArgb, IntPtr.Add(pixelData, L * 4));
    }

    void CloseSurface()
    {
        if (frame != null) { frame.Dispose(); frame = null; }
        if (memoryDC != IntPtr.Zero)
        {
            SelectObject(memoryDC, previousBitmap);
            DeleteDC(memoryDC);
            memoryDC = IntPtr.Zero;
        }
        if (surface != IntPtr.Zero) { DeleteObject(surface); surface = IntPtr.Zero; }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            stopping = true;
            CloseSurface();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (frame == null || ClientSize.Width == 0 || ClientSize.Height == 0)
            return;
        Rectangle clip = Rectangle.Intersect(ClientRectangle, e.ClipRectangle);
        if (clip.IsEmpty) return;
        IntPtr dc = e.Graphics.GetHdc();
        try
        {
            const uint Copy = 0x00CC0020;
            if (W == ClientSize.Width && H == ClientSize.Height)
                BitBlt(dc, clip.X, clip.Y, clip.Width, clip.Height, memoryDC, clip.X, clip.Y, Copy);
            else
            {
                int old = SetStretchBltMode(dc, 3);
                StretchBlt(dc, 0, 0, ClientSize.Width, ClientSize.Height, memoryDC, 0, 0, W, H, Copy);
                SetStretchBltMode(dc, old);
            }
            // Finish queued reads of this DIB before rendering the next frame.
            GdiFlush();
        }
        finally { e.Graphics.ReleaseHdc(dc); }
    }

    static Size RenderSize(int w, int h, bool low)
    {
        // Native through 4K and 5120 x 1440, including ultrawide side panels.
        // Power saving lowers cadence first. Reserve scaling for memory limits.
        double scale = Math.Min(1, Math.Sqrt((low ? 2304000.0 : 8847360.0) / w / h));
        return new Size(Math.Max(4, (int)Math.Round(w * scale)), Math.Max(4, (int)Math.Round(h * scale)));
    }

    [DllImport("kernel32.dll")] static extern bool GetPhysicallyInstalledSystemMemory(out ulong kilobytes);
    bool lowMemory;
    double resizeDue = -1;
    void Allocate(Size size)
    {
        W = size.Width;
        H = size.Height;
        C = Math.Max(4, Math.Min(W, (int)(H * 1.84)));
        L = (W - C) / 2;
        OpenSurface();
        current = new Artwork(W, H, fonts, blessings);
        spare = new Artwork(W, H, fonts, blessings);
    }

    void FitPreview()
    {
        resizeDue = -1;
        Size size = RenderSize(ClientSize.Width, ClientSize.Height, lowMemory);
        if (size.Width == W && size.Height == H) return;
        int face = current.face, id = current.effect;
        // A pending job owns only its old artwork. It cannot touch the DIB.
        preparing = null;
        entering = false;
        CloseSurface();
        Allocate(size);
        current.Build(palette, scene, face, artIndex, id);
        ActivateArtwork();
    }

    void Init(int w, int h)
    {
        ulong ram;
        lowMemory = GetPhysicallyInstalledSystemMemory(out ram) && ram <= 4UL * 1024 * 1024;
        economy = lowMemory || Environment.ProcessorCount <= 2 || SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Offline;
        fonts = Available(fonts);
        blessings = Available(new[] { "Arabic Typesetting", "Traditional Arabic", "Aldhabi" });
        roundSlot = fonts.Length;
        deck = new int[roundSlot];
        Size size = RenderSize(w, h, lowMemory);
        Allocate(size);
        MakeLights();
        Shuffle();
        fontIndex = rng.Next(fonts.Length);
        current.Build(Pick(colors, palettes.Length, -1), Pick(designs, scenes.Length, -1), fontIndex, 0, order[0]);
        ActivateArtwork();
    }

    static double F(double x)
    {
        return x - Math.Floor(x);
    }

    static double Sin(double x)
    {
        return Math.Sin(x);
    }

    static double Cos(double x)
    {
        return Math.Cos(x);
    }

    Color Gold(double a)
    {
        return Color.FromArgb((int)(Sat(a) * 255), metal);
    }

    Color Jade(double a)
    {
        return Color.FromArgb((int)(Sat(a) * 255), accent);
    }

    static void Dot(Graphics g, SolidBrush b, double x, double y, double r, Color c)
    {
        b.Color = c;
        g.FillEllipse(b, (float)(x - r), (float)(y - r), (float)(2 * r), (float)(2 * r));
    }

    static void Line(Graphics g, Pen p, double x, double y, double u, double v)
    {
        g.DrawLine(p, (float)x, (float)y, (float)u, (float)v);
    }

    static void Ring(Graphics g, Pen p, double x, double y, double r)
    {
        g.DrawEllipse(p, (float)(x - r), (float)(y - r), (float)(r * 2), (float)(r * 2));
    }

    static void Star(Graphics g, Pen p, double x, double y, double r)
    {
        Line(g, p, x - r, y, x + r, y);
        Line(g, p, x, y - 1.6 * r, x, y + 1.6 * r);
    }

    // The radial falloff is shared by all glows on this display.
    readonly int[] falloff = new int[1025];
    float lightScale;
    void MakeLights()
    {
        for (int i = 0; i <= 1024; i++)
        {
            double r = i / 1024.0;
            falloff[i] = (int)(256 * (.62 * Math.Exp(-6 * r) + .38 * Math.Exp(-37 * r)));
        }

    }

    unsafe void Bloom(double x, double y, double w, double h, double power, int tint)
    {
        if (power < .008)
            return;
        double cx = x * lightScale + C * .5, cy = y * lightScale + H * .5;
        w *= lightScale;
        h *= lightScale;
        if (w < 1 || h < 1)
            return;
        int x0 = Math.Max(0, (int)(cx - w)), x1 = Math.Min(C, (int)(cx + w) + 1);
        int y0 = Math.Max(0, (int)(cy - h)), y1 = Math.Min(H, (int)(cy + h) + 1);
        Color tone = tint == 0 ? metal : accent;
        int* live = (int*)pixelData + L;
        int red = (int)(tone.R * power), green = (int)(tone.G * power), blue = (int)(tone.B * power);
        double dx = 1024 / (w * w), dy = 1024 / (h * h);
        for (int j = y0; j < y1; j++)
        {
            double v = j - cy, baseR = v * v * dy;
            int offset = j * W;
            for (int i = x0; i < x1; i++)
            {
                double u = i - cx;
                int key = (int)(baseR + u * u * dx);
                if (key >= 1024)
                    continue;
                int a = falloff[key];
                if (a < 2)
                    continue;
                int pixel = live[offset + i], r = (pixel >> 16) & 255, g = (pixel >> 8) & 255, b = pixel & 255;
                r += ((255 - r) * red * a) >> 16;
                g += ((255 - g) * green * a) >> 16;
                b += ((255 - b) * blue * a) >> 16;
                live[offset + i] = unchecked((int)0xff000000) | (r << 16) | (g << 8) | b;
            }
        }
    }

    void Glint(Graphics g, Pen p, SolidBrush b, double x, double y, double size, double a)
    {
        if (a < .012)
            return;
        Bloom(x, y, 4 * size, 4 * size, a * .62, 0);
        p.Width = 1.3f;
        p.Color = Gold(a * .9);
        Star(g, p, x, y, size);
        double d = size * .36;
        p.Color = Jade(a * .65);
        Line(g, p, x - d, y - d, x + d, y + d);
        Line(g, p, x - d, y + d, x + d, y - d);
        Dot(g, b, x, y, size * .16, Color.FromArgb((int)(Sat(a) * 255), Color.White));
    }

    static void Arc(Graphics g, Pen p, double x, double y, double r, double start, double sweep)
    {
        g.DrawArc(p, (float)(x - r), (float)(y - r), (float)(2 * r), (float)(2 * r), (float)(start * 180 / PI), (float)(sweep * 180 / PI));
    }

    // Split each stroke at displaced midpoints. Generate the shape once per
    // discharge so the returning current follows the very same branches.
    class Bolt
    {
        public int cycle = -1;
        public PointF[] trunk = new PointF[65];
        public PointF[][] branches = new PointF[10][];
        public Bolt()
        {
            for (int i = 0; i < branches.Length; i++)
                branches[i] = new PointF[i % 2 == 0 ? 17 : 9];
        }

        static void Split(Random random, PointF[] points, int first, int last, float width)
        {
            if (last - first < 2)
                return;
            int mid = (first + last) / 2;
            PointF a = points[first], b = points[last];
            points[mid] = new PointF((a.X + b.X) * .5f + width * (float)(2 * random.NextDouble() - 1), (a.Y + b.Y) * .5f + width * .38f * (float)(2 * random.NextDouble() - 1));
            Split(random, points, first, mid, width * .61f);
            Split(random, points, mid, last, width * .61f);
        }

        public void Strike(int seed, int side, int round)
        {
            cycle = round;
            Random rnd = new Random(seed + round * 157 + side * 19);
            trunk[0] = new PointF(side * (385 + rnd.Next(310)), -461);
            trunk[64] = new PointF(side * (388 + rnd.Next(280)), 105 + rnd.Next(285));
            Split(rnd, trunk, 0, 64, 136);
            for (int i = 0; i < branches.Length; i++)
            {
                PointF[] branch = branches[i];
                PointF root = i % 2 == 0 ? trunk[6 + i * 5 + rnd.Next(7)] : branches[i - 1][rnd.Next(4, 13)];
                float len = i % 2 == 0 ? 95 + rnd.Next(135) : 36 + rnd.Next(55);
                branch[0] = root;
                branch[branch.Length - 1] = new PointF(root.X + (rnd.Next(2) == 0 ? 1 : -1) * len * .69f, root.Y + len * .74f);
                Split(rnd, branch, 0, branch.Length - 1, len * .23f);
            }
        }
    }

    Bolt[] lightning =
    {
        new Bolt(),
        new Bolt()
    };
    void Storm(Graphics g, Pen p, SolidBrush b, double t, double fade)
    {
        Rain(g, p, b, t, fade * .57, 88);
        for (int side = 0; side < 2; side++)
        {
            double z = t / 3.36 + side * .5 + .035, k = F(z);
            Bolt bolt = lightning[side];
            if (bolt.cycle != (int)z)
                bolt.Strike(173 + palette * 29 + scene * 71, side == 0 ? -1 : 1, (int)z);
            double pulse = Ease(k / .048) * (.85 + .15 * Math.Exp(-610 * (k - .155) * (k - .155)));
            double a = fade * pulse * (1 - Ease((k - .20) / .63));
            if (a < .012)
                continue;
            Color ice = Mix(accent, Color.White, .56);
            for (int i = 0; i < 65; i += 16)
            {
                PointF point = bolt.trunk[i];
                Bloom(point.X, point.Y, 146, 156, .22 * a, 1);
            }

            for (int i = 0; i < bolt.branches.Length; i++)
            {
                p.Width = i % 2 == 0 ? 1.75f : 1.12f;
                p.Color = Color.FromArgb((int)(a * (i % 2 == 0 ? 205 : 132)), ice);
                g.DrawLines(p, bolt.branches[i]);
            }

            p.Width = 17;
            p.Color = Jade(.12 * a);
            g.DrawLines(p, bolt.trunk);
            p.Width = 7;
            p.Color = Jade(.38 * a);
            g.DrawLines(p, bolt.trunk);
            p.Width = 2.8f;
            p.Color = Color.FromArgb((int)(a * 255), Color.White);
            g.DrawLines(p, bolt.trunk);
            PointF end = bolt.trunk[64];
            Glint(g, p, b, end.X, end.Y, 13, a);
            for (int i = 0; i < 16; i++)
            {
                double r = (30 + i % 5 * 13) * Ease(k * 2.8);
                Dot(g, b, end.X + r * Cos(i * 2.4), end.Y + r * Sin(i * 2.4) + 65 * k * k, 1.8, Gold(a));
            }
        }
    }

    void Rain(Graphics g, Pen p, SolidBrush b, double t, double fade, int count)
    {
        for (int i = 0; i < count; i++)
        {
            double v = .17 + .15 * F(i * .4783), k = F(i * .32817 + t * v), x = 1630 * (F(i * .61803) - .5) - 156 * k;
            double y = 905 * (k - .5), a = fade * Ease(k * 10) * Ease((1 - k) * 9);
            double len = 12 + (i % 7) * 3;
            p.Width = .85f + i % 3 * .36f;
            p.Color = Jade(a * (.16 + .073 * (i % 5)));
            Line(g, p, x, y, x + len * .17, y - len);
            if (i % 4 == 0)
                Dot(g, b, x, y, 1.45, Gold(.78 * a));
            if (k > .89 && i % 3 == 0)
            {
                double r = 1 + (k - .89) * 185;
                p.Color = Jade(fade * .52 * Sin((k - .89) * PI / .11));
                p.Width = 1;
                g.DrawEllipse(p, (float)(x - r), 397 - (float)r * .22f, (float)r * 2, (float)r * .44f);
            }
        }
    }

    // Reuse path storage for curved ribbons and waves.
    PointF[] ribbon = new PointF[65];
    struct Fleck
    {
        public int pos, dest, len;
        public float key;
    }

    // Artwork is built off the UI thread. Only complete scenes are ever
    // exposed to the animation loop. The two background arrays trade roles.
    sealed class Artwork
    {
        public readonly int[] pixels;
        public readonly List<Fleck> paths = new List<Fleck>();
        public int palette, scene, face, art, effect;
        public Color metal, shadow, accent;
        readonly int W, H;
        readonly string[] fonts, blessings;
        public int width, height;
        public int[] glyph;
        Bitmap moonGlow;

        public Artwork(int w, int h, string[] faces, string[] marks)
        {
            W = w;
            H = h;
            pixels = new int[w * h];
            // Store only painted pixels. Reserve typical capacity up front so
            // an animated frame need not wait for large array allocations.
            int area = Math.Min(w * h, h * h);
            glyph = new int[Math.Max(32, area / 7)];
            paths.Capacity = Math.Max(32, area / 32);
            fonts = faces;
            blessings = marks;
        }

        public unsafe void Build(int color, int design, int font, int text, int id)
        {
            palette = color;
            scene = design;
            face = font;
            art = text;
            effect = id;
            metal = Hue(2);
            shadow = Hue(3);
            accent = Hue(4);
            using (moonGlow = new Bitmap(64, 64, PixelFormat.Format32bppPArgb))
            fixed (int* ptr = pixels)
            using (Bitmap sky = new Bitmap(W, H, W * 4, PixelFormat.Format32bppPArgb, (IntPtr)ptr))
            {
                if (scene == 1)
                    MakeMoonGlow();
                Sky(sky);
            }
            MakeInk(art);
        }

        // Cache premultiplied coverage including antialiased edges, so a
        // dissolving inscription never needs a full-bitmap color transform.
        unsafe void ReadInk(Bitmap ink)
        {
            width = ink.Width;
            height = ink.Height;
            int written = 0;
            paths.Clear();
            BitmapData data = ink.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, ink.PixelFormat);
            try
            {
                for (int y = 0; y < height; y++)
                {
                    int* row = (int*)((byte*)data.Scan0 + y * data.Stride);
                    for (int x = 0; x < width;)
                    {
                        if ((uint)row[x] >> 24 == 0) { x++; continue; }
                        int first = x, start = written;
                        if (written + 6 > glyph.Length)
                            Array.Resize(ref glyph, glyph.Length * 2);
                        // Align the highlight samples vertically. This keeps
                        // the columns of Matrix light stable on sloped strokes.
                        do
                        {
                            glyph[written++] = row[x++];
                        }
                        while (x < width && x % 6 != 0 && ((uint)row[x] >> 24) != 0);
                        paths.Add(new Fleck {
                            pos = start, dest = y * W + first, len = x - first,
                            key = (float)LightPath(effect, (first / 6 * 6 + 3.0) / width, (double)y / height)
                        });
                    }
                }
            }
            finally { ink.UnlockBits(data); }
        }

        Color Hue(int i)
        {
            return Color.FromArgb(hues[palette, i] | unchecked((int)0xff000000));
        }

        Color Gold(double a)
        {
            return Color.FromArgb((int)(Sat(a) * 255), metal);
        }

        Color Jade(double a)
        {
            return Color.FromArgb((int)(Sat(a) * 255), accent);
        }

        void MakeMoonGlow()
        {
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    double u = x - 31.5, v = y - 31.5;
                    double r = (u * u + v * v) / 1024;
                    moonGlow.SetPixel(x, y, Color.FromArgb((int)(64 * (.62 * Math.Exp(-6 * r) + .38 * Math.Exp(-37 * r))), metal));
                }
        }

        // Render the illuminated hemisphere once when an atlas scene is selected.
        // Projected sunlight determines the terminator, including the two cusps.
        unsafe void Moon(Graphics g, float cx, float cy, float radius, int direction)
        {
            if (radius < 2)
                return;
            int size = Math.Min(512, Math.Max(32, (int)Math.Ceiling(radius * 2.3)));
            double phase = .46 + .11 * (palette % 3), sun = Math.Sqrt(1 - phase * phase) * direction;
            Color night = Mix(Hue(0), Hue(1), .29), rock = Mix(metal, Color.White, .54);
            using (Bitmap moon = new Bitmap(size, size, PixelFormat.Format32bppPArgb))
            {
                BitmapData data = moon.LockBits(new Rectangle(0, 0, size, size), ImageLockMode.WriteOnly, moon.PixelFormat);
                for (int j = 0; j < size; j++)
                {
                    int* row = (int*)((byte*)data.Scan0 + j * data.Stride);
                    double y = (2 * j + 1.0) / size - 1;
                    for (int i = 0; i < size; i++)
                    {
                        double x = (2 * i + 1.0) / size - 1, rr = x * x + y * y;
                        if (rr >= 1)
                            continue;
                        double z = Math.Sqrt(1 - rr);
                        double light = x * sun - y * .10 - phase * z;
                        double lit = Ease((light + .024) * 19);
                        double grain = ((i * 97 + j * 41 + i * j * 31 + (i ^ j) * 13) & 127) / 127.0;
                        double albedo = .966 + .034 * grain + .025 * Sin(36 * y + 9 * Sin(x * 13)) * Sin(63 * x + 17 * y);
                        double maria = Sin(6 * x + 3 * y) + Cos(9 * y - 3 * x) + .54 * Sin(17 * x + 8 * y) + .31 * Sin(27 * y + 4 * x) + grain * .35;
                        albedo -= .19 * Ease((maria - .24) * 1.4);
                        double silver = lit * (.58 + .42 * Math.Sqrt(Sat(light))) * albedo;
                        Color c = Mix(night, rock, Sat(silver + (.05 + .13 * (1 - z)) * albedo * (1 - lit)));
                        int a = (int)(255 * Sat((1 - rr) * size * .25));
                        row[i] = (a << 24) | ((a * c.R / 255) << 16) | ((a * c.G / 255) << 8) | (a * c.B / 255);
                    }
                }

                moon.UnlockBits(data);
                using (Graphics mg = Graphics.FromImage(moon))
                {
                    mg.SmoothingMode = SmoothingMode.AntiAlias;
                    Random random = new Random(7347);
                    using (Pen rim = new Pen(Color.FromArgb(63, Color.White)))
                    using (SolidBrush pit = new SolidBrush(Color.FromArgb(39, Hue(0))))
                    {
                        for (int i = 0; i < 98; i++)
                        {
                            float u = (float)random.NextDouble() * 2 - 1, v = (float)random.NextDouble() * 2 - 1;
                            float r = (float)(.006 + .054 * Math.Pow(random.NextDouble(), 4));
                            if (u * u + v * v > (1 - r * 1.5) * (1 - r * 1.5))
                                continue;
                            double depth = Math.Sqrt(1 - u * u - v * v);
                            if (u * sun - v * .10 - phase * depth < r)
                                continue;
                            float px = (u + 1) * size * .5f, py = (v + 1) * size * .5f, w = (float)(r * size * depth), h = r * size;
                            rim.Width = Math.Max(.45f, h * .12f);
                            mg.FillEllipse(pit, px - w / 2, py - h / 2, w, h);
                            mg.DrawArc(rim, px - w / 2, py - h / 2, w, h, direction < 0 ? -58 : 122, 116);
                        }
                    }
                }

                g.DrawImage(moonGlow, (float)(cx - 3.1 * radius), (float)(cy - 3.1 * radius), 6.2f * radius, 6.2f * radius);
                g.DrawImage(moon, cx - radius, cy - radius, 2 * radius, 2 * radius);
                using (Pen p = new Pen(Gold(.33), Math.Max(.65f, radius * .010f)))
                {
                    Ring(g, p, cx, cy, radius);
                    p.Color = Gold(.17);
                    Ring(g, p, cx, cy, radius * 1.13);
                }
            }
        }

        void Pattern(Graphics g, float s)
        {
            float wing = Math.Max(W * .18f, (W - 1.4f * s) / 2);
            using (Pen p = new Pen(Gold(.42), 1.5f))
            using (Pen q = new Pen(Jade(.21), 1.15f))
            {
                Random stars = new Random(141);
                if (scene == 1)
                {
                    using (SolidBrush point = new SolidBrush(metal))
                        for (int i = 0; i < 430; i++)
                        {
                            float x = stars.Next(W), y = stars.Next(H);
                            double k = stars.NextDouble(), a = (.14 + k * .55) * (.37 + .63 * Ease(Math.Abs(x - W * .5) / (.36 * W)));
                            if (i % 36 == 0)
                            {
                                float r = (float)(s * (.003 + .005 * k));
                                g.DrawImage(moonGlow, x - 4 * r, y - 4 * r, 8 * r, 8 * r);
                                p.Color = Gold(a);
                                Star(g, p, x, y, r);
                            }
                            else
                                Dot(g, point, x, y, s * (.00048 + .00105 * k), Gold(a));
                        }

                    p.Color = Gold(.35);
                }

                for (int side = 0; side < 2; side++)
                {
                    g.ResetTransform();
                    g.TranslateTransform(side * W, 0);
                    g.ScaleTransform(1 - 2 * side, 1);
                    float x = wing * .56f, y = H * .5f;
                    if (scene == 1)
                    {
                        float moonR = Math.Min(s * .098f, wing * .30f);
                        x = wing * .52f;
                        for (int i = 0; i < 5; i++)
                        {
                            float r = moonR * (1.44f + i * .39f);
                            q.Color = Jade(.18 - .024 * i);
                            Ring(g, q, x, y, r);
                            double a = i * 2.4;
                            Rosette(g, p, x + r * (float)Cos(a), y + r * (float)Sin(a), s * .009f, 8);
                        }

                        Moon(g, x, y, moonR, -1);
                    }

                    if (scene == 2)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            float X = wing * (.21f + .31f * j), Y = H * (j == 1 ? .092f : .21f);
                            for (int i = 0; i < 5; i++)
                            {
                                float r = wing * (.146f - i * .009f), top = Y + i * .012f * s;
                                using (GraphicsPath arch = new GraphicsPath())
                                {
                                    arch.AddLine(X - r, H * .964f, X - r, top + s * .23f);
                                    arch.AddBezier(X - r, top + s * .23f, X - r, top + s * .11f, X - r * .45f, top + s * .084f, X, top);
                                    arch.AddBezier(X, top, X + r * .45f, top + s * .084f, X + r, top + s * .11f, X + r, top + s * .23f);
                                    arch.AddLine(X + r, top + s * .23f, X + r, H * .964f);
                                    g.DrawPath(i == 0 ? p : q, arch);
                                }
                            }

                            for (int k = 0; k < 3; k++)
                                Rosette(g, k == 0 ? p : q, X, Y + .235f * s, wing * (.086f - .021f * k), 10);
                            g.DrawLine(p, X, Y + .33f * s, X, H * .83f);
                            Rosette(g, p, X, H * .84f, .013f * s, 8);
                        }
                    }

                    if (scene == 3)
                    {
                        for (int i = 0; i < 45; i++)
                        {
                            float a = i / 44f;
                            p.Color = Gold(.075 + .33 * (1 - a));
                            g.DrawBezier(i % 3 == 0 ? p : q, 0, H * (.29f + a * .63f), wing * .52f, H * (1.18f - a * .69f), wing * 1.07f, H * (.43f + a * .67f), W * .5f, H * .92f);
                        }

                        p.Color = Gold(.5);
                        Rosette(g, p, x, H * .25f, s * .064f, 12);
                        Ring(g, p, x, H * .25f, s * .082f);
                        for (int j = 1; j < 5; j++)
                            Ring(g, q, x, H * .25f, s * (.082 + j * .013));
                    }

                    if (scene == 4)
                    {
                        float r = s * .091f;
                        for (int j = -1; j < 10; j++)
                            for (int i = 0; i * r * 1.414 < wing * 1.2; i++)
                            {
                                float X = i * r * 1.414f, Y = j * r * 1.414f;
                                q.Color = Jade(.31 * Sat(1 - X / (wing * 1.2)));
                                Rosette(g, q, X, Y, r, 8);
                                if ((i + j) % 2 == 0)
                                    Rosette(g, q, X, Y, r * .62f, 8);
                            }

                        Rosette(g, p, x, y, s * .212f, 16);
                        Ring(g, p, x, y, s * .214f);
                        Rosette(g, p, x, y, s * .124f, 12);
                    }

                    if (scene == 5)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            g.ResetTransform();
                            g.TranslateTransform(side * W, 0);
                            g.ScaleTransform(1 - 2 * side, 1);
                            g.TranslateTransform(x, y);
                            float r = s * (.39f - .10f * k);
                            for (int j = 0; j < 24; j++)
                            {
                                g.DrawBezier(j % 3 == 0 ? p : q, 0, 0, -r * .32f, -r * .55f, r * .08f, -r * .7f, 0, -r);
                                g.DrawBezier(q, 0, 0, r * .32f, -r * .55f, -r * .08f, -r * .7f, 0, -r);
                                g.RotateTransform(15);
                            }

                            Ring(g, q, 0, 0, r);
                        }

                        Rosette(g, p, 0, 0, s * .1f, 12);
                        Ring(g, p, 0, 0, s * .11f);
                    }
                }

                g.ResetTransform();
            }
        }

        unsafe void Sky(Bitmap b)
        {
            BitmapData d = b.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, b.PixelFormat);
            int[] lut = new int[1025];
            for (int i = 0; i <= 1024; i++)
                lut[i] = Mix(Hue(0), Hue(1), i / 1024.0).ToArgb();
            double[] edge = new double[W];
            for (int i = 0; i < W; i++)
            {
                double a = i / (double)W - .5;
                edge[i] = 3 * a * a;
            }

            for (int y = 0; y < H; y++)
            {
                double v = y / (double)H - .5;
                double baseLight = 1 - 3 * v * v;
                int* line = (int*)((byte*)d.Scan0 + y * d.Stride);
                for (int x = 0; x < W; x++)
                {
                    double f = Math.Max(0, baseLight - edge[x]);
                    line[x] = lut[(int)(1024 * f * f)] + (((x * 73 + y * 53 + x * y * 7) >> 4) & 3) * 65793;
                }
            }

            b.UnlockBits(d);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float s = Math.Min(W, H), r = s * .094f;
                if (H > W * 1.12f)
                {
                    using (Pen p = new Pen(Gold(.39), 1.3f))
                    using (Pen q = new Pen(Jade(.24), 1))
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            g.ResetTransform();
                            g.TranslateTransform(W * .5f, k * H);
                            g.ScaleTransform(1, 1 - 2 * k);
                            float gap = (H - W * .86f) * .5f;
                            float radius = Math.Min(gap * .31f, W * .15f);
                            for (int j = -1; j <= 1; j++)
                            {
                                float x = j * W * .28f, y = gap * (j == 0 ? .53f : .32f), z = j == 0 ? radius : radius * .52f;
                                g.DrawLine(p, x, s * .032f, x, y - z);
                                if (scene == 1 && j == 0)
                                    Moon(g, x, y, z * .9f, k == 0 ? -1 : 1);
                                else
                                {
                                    Rosette(g, p, x, y, z, 8 + scene * 2);
                                    Rosette(g, q, x, y, z * .68f, 8);
                                }

                                Ring(g, q, x, y, z * 1.07);
                            }
                        }
                    }

                    g.ResetTransform();
                }
                else if (scene != 0)
                    Pattern(g, s);
                else
                    for (int side = 0; side < 2; side++)
                    {
                        g.ResetTransform();
                        g.TranslateTransform(side * W, 0);
                        g.ScaleTransform(1 - 2 * side, 1);
                        float wing = Math.Max(W * .18f, (W - 1.31f * H) / 2);
                        using (Pen p = new Pen(Color.FromArgb(46, accent), 1.1f))
                        using (Pen q = new Pen(Color.FromArgb(145, metal), 1.4f))
                        {
                            bool narrow = wing < H * .38f;
                            for (int a = narrow ? 1 : 0; a < (narrow ? 2 : 3); a++)
                            {
                                float x = wing * (.34f + a * .29f), y = H * (a == 1 ? .40f : .255f), z = Math.Min(H * .078f, wing * .24f) * (a == 1 ? 1 : .55f);
                                g.DrawLine(q, x, r * .34f, x, y - z);
                                for (float k = r * .65f; k < y - z; k += r * .36f)
                                    g.DrawEllipse(q, x - 2, k, 4, 4);
                                using (GraphicsPath circle = new GraphicsPath())
                                {
                                    circle.AddEllipse(x - z * 2, y - z * 2, z * 4, z * 4);
                                    using (PathGradientBrush glow = new PathGradientBrush(circle))
                                    {
                                        glow.CenterColor = Color.FromArgb(103, shadow);
                                        glow.SurroundColors = new[]
                                        {
                                            Color.Transparent
                                        };
                                        g.FillPath(glow, circle);
                                    }
                                }

                                Rosette(g, q, x, y, z, 12);
                                Rosette(g, q, x, y, z * .78f, 8);
                                Rosette(g, q, x, y, z * .51f, 8);
                                g.DrawEllipse(q, x - z, y - z, z * 2, z * 2);
                                Ring(g, q, x, y, z * .24);
                                Star(g, q, x, y, z * .12);
                                g.FillEllipse(Brushes.Cornsilk, x - 2, y - 2, 4, 4);
                                g.DrawLine(q, x, y + z, x, y + 1.51f * z);
                                Rosette(g, q, x, y + 1.6f * z, z * .11f, 8);
                            }

                            for (int j = 0; j < 4; j++)
                            {
                                float z = Math.Min(wing, H * .7f) * (.46f - j * .08f);
                                Rosette(g, p, wing * .63f, H * .97f, z, 16);
                            }
                        }
                    }

                g.ResetTransform();
                g.TranslateTransform(W / 2f, H / 2f);
                using (Pen halo = new Pen(Color.FromArgb(44, accent), 1))
                {
                    float R = s * .422f;
                    foreach (float f in new[]
                    {
                        .94f,
                        1f,
                        1.025f
                    }

                    )
                        g.DrawEllipse(halo, -R * f, -R * f, R * f * 2, R * f * 2);
                    for (int i = 0; i < 120; i++)
                    {
                        halo.Color = Color.FromArgb(i % 5 == 0 ? 100 : 48, metal);
                        g.DrawLine(halo, R * .95f, 0, R * (i % 5 == 0 ? .996f : .968f), 0);
                        if (i % 15 == 0)
                            Rosette(g, halo, R * 1.025f, 0, R * .035f, 8);
                        g.RotateTransform(3);
                    }

                    halo.Color = Color.FromArgb(13, accent);
                    Rosette(g, halo, 0, 0, R * .93f, 24);
                    // Fine interlocking arcs between the major marks of the medallion.
                    for (int i = 0; i < 24; i++)
                    {
                        halo.Color = Gold(.185);
                        g.DrawBezier(halo, R * .95f, 0, R * .925f, R * .037f, R * .912f, R * .082f, R * .902f, R * .119f);
                        g.DrawBezier(halo, R * .902f, R * .119f, R * .902f, R * .165f, R * .902f, R * .206f, R * .918f, R * .246f);
                        halo.Color = Jade(.28);
                        Ring(g, halo, R * .949, R * .125, R * .005);
                        g.RotateTransform(15);
                    }
                }

                g.ResetTransform();
                using (Pen p = new Pen(Color.FromArgb(30, accent), .85f))
                using (Pen gold = new Pen(Color.FromArgb(103, metal), 1f))
                {
                    for (int a = 0; a < 2; a++)
                        for (int c = 0; c < 2; c++)
                        {
                            g.ResetTransform();
                            g.TranslateTransform(a * W, c * H);
                            g.ScaleTransform(1 - a * 2, 1 - c * 2);
                            for (int j = 0; j < (scene == 1 ? 2 : 4); j++)
                                for (int i = 0; i < 5 - j; i++)
                                {
                                    p.Color = Color.FromArgb(34 - (i + j) * 7, accent);
                                    Rosette(g, p, i * r * 1.414f, j * r * 1.414f, r, 8);
                                }

                            Rosette(g, gold, 0, 0, r * 2, 12);
                            Rosette(g, gold, 0, 0, r * 1.51f, 12);
                            g.DrawEllipse(gold, -r * 1.74f, -r * 1.74f, r * 3.48f, r * 3.48f);
                            g.DrawLine(gold, r * .34f, r * .34f, W * .5f - r * .44f, r * .34f);
                            g.DrawLine(gold, r * .34f, r * .34f, r * .34f, H * .5f - r * .44f);
                        }

                    g.ResetTransform();
                    foreach (PointF q in new[]
                    {
                        new PointF(W / 2f, r * .34f),
                        new PointF(W / 2f, H - r * .34f),
                        new PointF(r * .34f, H / 2f),
                        new PointF(W - r * .34f, H / 2f)
                    }

                    )
                    {
                        Rosette(g, gold, q.X, q.Y, r * .2f, 8);
                        g.FillEllipse(Brushes.Wheat, q.X - 2, q.Y - 2, 4, 4);
                    }
                }
            }
        }

        void MakeInk(int i)
        {
            float scale = Math.Min(H / 1440f, W / (H > W * 1.12f && i == 0 ? 1500f : 2050f));
            int a = Math.Max(2, (int)((i == 0 ? 900 : 1780) * scale)), b = Math.Max(2, (int)(1200 * scale));
            using (Bitmap ink = new Bitmap(a, b, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(ink))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    DrawWord(g, fonts[face], i == 0 ? "الله" : "محمد", a * .025f, b * .04f, a * .95f, b * .54f);
                    // The small divider lives in the clear space between the two fitted paths.
                    if (b >= 160)
                    {
                        float u = b / 1200f;
                        using (Pen pen = new Pen(Gold(.66), Math.Max(.7f, u * 1.6f)))
                        {
                            for (int side = -1; side <= 1; side += 2)
                            {
                                float cx = a * .5f, cy = b * .622f;
                                Line(g, pen, cx + side * 24 * u, cy, cx + side * 133 * u, cy);
                                Line(g, pen, cx + side * 39 * u, cy - 5 * u, cx + side * 98 * u, cy - 5 * u);
                                Ring(g, pen, cx + side * 142 * u, cy, 3.4 * u);
                            }

                            Rosette(g, pen, a * .5f, b * .622f, u * 16, 8);
                        }
                    }

                    DrawWord(g, blessings[face % blessings.Length], i == 0 ? "ﷻ" : "ﷺ", a * .05f, b * .665f, a * .90f, b * .295f);
                }
                ReadInk(ink);
            }
        }

        void DrawWord(Graphics g, string familyName, string word, float x, float y, float w, float h)
        {
            using (FontFamily family = new FontFamily(familyName))
            using (GraphicsPath path = new GraphicsPath(FillMode.Winding))
            {
                path.AddString(word, family, 0, 2048, PointF.Empty, StringFormat.GenericTypographic);
                RectangleF r = path.GetBounds();
                float k = Math.Min(w / r.Width, h / r.Height);
                using (Matrix transform = new Matrix(k, 0, 0, k, x + (w - r.Width * k) / 2 - r.X * k, y + (h - r.Height * k) / 2 - r.Y * k))
                    path.Transform(transform);
                r = path.GetBounds();
                // Layer a fine dark relief and a pale lip behind the original glyph contour.
                float lip = Math.Max(.35f, Math.Min(W, H) / 1050f);
                using (Pen outline = new Pen(Color.FromArgb(106, Hue(0)), lip * 4.2f))
                {
                    outline.LineJoin = LineJoin.Round;
                    g.TranslateTransform(0, lip * 1.65f);
                    g.DrawPath(outline, path);
                    g.ResetTransform();
                    outline.Color = Color.FromArgb(162, Mix(metal, Color.White, .69));
                    outline.Width = lip * 1.65f;
                    g.DrawPath(outline, path);
                }

                using (LinearGradientBrush gold = new LinearGradientBrush(new PointF(r.Left, r.Top - 1), new PointF(r.Left + r.Height * .105f, r.Bottom + r.Width * .11f + 1), Color.White, Color.Gold))
                {
                    gold.WrapMode = WrapMode.TileFlipXY;
                    gold.InterpolationColors = new ColorBlend
                    {
                        Positions = new float[]
                        {
                            0,
                            .17f,
                            .34f,
                            .51f,
                            .644f,
                            .79f,
                            1
                        },
                        Colors = new Color[]
                        {
                            Mix(metal, Color.White, .72),
                            metal,
                            Mix(shadow, metal, .16),
                            metal,
                            Mix(metal, Color.White, .88),
                            metal,
                            shadow
                        }
                    };
                    g.FillPath(gold, path);
                }
            }
        }

    }

    static double LightPath(int id, double x, double y)
    {
        double a = x - .5, b = y - .5, r = Math.Sqrt(a * a + b * b), theta = Math.Atan2(b, a);
        switch (id)
        {
            case 0:
                return x + .13 * b;
            case 1:
                return F((int)(y * 12) * .43) * .36 + .64 * x;
            case 2:
                return .88 - r + .1 * Sin(3 * theta + 12 * r);
            case 3:
                return .55 * x + .45 * Math.Abs(Sin(10 * x)) - .12 * b;
            case 4:
                return 1 - y + .1 * Sin(x * 28);
            case 5:
                return 1 - y + .07 * Sin(x * 44) + .03 * Sin(x * 76);
            case 6:
                return .5 + .38 * Sin(6 * x + 3 * y);
            case 7:
                return .6 * y + .4 * F(Math.Floor(x * 34) * .73 + Math.Floor(y * 24) * .31);
            case 8:
                return .36 * F(Math.Floor(x * 21) * .29) + .64 * (1 - x);
            case 9:
                return Math.Abs(b) * 1.4 + .28 * F(Math.Floor(y * 30) * .618);
            case 10:
                return 1.5 * r;
            case 11:
                return Math.Sqrt(Math.Pow(Math.Abs(a) - .28, 2) + b * b) * 1.7;
            case 12:
                return .5 + .45 * Sin(theta);
            case 13:
                return .66 * (1 - x) + .34 * y;
            case 14:
                return .63 * y + .37 * F(Math.Floor(x * 44) * .618);
            case 15:
                return 2 * Math.Abs(a);
            case 16:
                return .5 + .45 * Sin(2 * theta + 3 * r);
            case 17:
                return .9 - y + .14 * Cos(8 * x);
            case 18:
                return .7 * y + .6 * Math.Abs(a);
            case 19:
                return (Math.Floor(y * 10) + 1 - x) * .1;
            case 20:
                return y + .22 * a;
            case 21:
                return F(Math.Floor(x * 14) * .33 + Math.Floor(y * 12) * .83);
            case 22:
                return .5 + .46 * Cos(14 * r);
            case 23:
                return .6 * F(Math.Floor(17 * x) * .42 + Math.Floor(y * 13) * .712) + .6 * r;
            case 24:
                return Math.Floor(y * 9) % 2 == 0 ? x : 1 - x;
            case 25:
                return 1 - x + .12 * Sin(24 * y);
            case 26:
                return 1 - y + .15 * Cos(x * 15 + y * 8);
            case 27:
                return .5 + .23 * Sin(x * 7) + .24 * Cos(y * 8);
            case 28:
                return .7 * (1 - y) + .3 * Sin(7 * x);
            case 29:
                return .5 + .42 * Sin(3 * theta + 8 * r);
            case 30:
                return .5 + theta / (2 * PI);
            case 31:
                return .77 * y + .2 * Math.Abs(a);
            case 32:
                return x + .1 * Sin(46 * y) + .049 * Cos(91 * y);
            case 33:
                return .5 + .32 * Sin(14 * x + 12 * y) + .15 * Cos(22 * y);
            case 34:
                return .86 * y + .13 * Sin(160 * y);
            case 35:
                return y + .11 * Sin(13 * x);
            default:
                return x + .22 * b;
        }
    }

    Artwork current, spare;
    Task preparing;
    const double BlendTime = 1.15;
    bool entering, refreshAll;
    int requestedStep;
    void ActivateArtwork()
    {
        metal = current.metal;
        shadow = current.shadow;
        accent = current.accent;
        palette = current.palette;
        scene = current.scene;
        artIndex = current.art;
        lightning[0].cycle = lightning[1].cycle = -1;
        refreshAll = true;
        if (demo)
            Text = "Noor    |    " + palettes[palette] + " / " + scenes[scene] + "    |    " +
                fonts[current.face] + "    |    " + names[current.effect] + "    |    Left / Right to change    |    Esc to close";
    }

    // All random choices stay on the UI thread. A worker only writes the
    // inactive artwork after the preceding dissolve has finished.
    void Prepare(int step)
    {
        if (step > 0 && index == order.Length - 1)
            Shuffle();
        int next = (index + step + order.Length) % order.Length;
        int design = Pick(designs, scenes.Length, scene);
        int color = Pick(colors, palettes.Length, palette);
        ChooseFont();
        int face = fontIndex, text = artIndex ^ 1, id = order[next];
        Artwork target = spare;
        pendingIndex = next;
        preparing = Task.Factory.StartNew(() => target.Build(color, design, face, text, id),
            System.Threading.CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
    }

    int pendingIndex;
    void Advance()
    {
        Artwork prior = current;
        current = spare;
        spare = prior;
        index = pendingIndex;
        preparing = null;
        entering = true;
        ActivateArtwork();
    }

    static unsafe void BlendRows(int[] from, int[] to, IntPtr dest, int begin, int end, uint weight)
    {
        // Two packed color lanes plus green, rounded to the nearest byte.
        fixed (int* source = from, target = to)
        {
            uint* output = (uint*)dest;
            const uint rb = 0x00ff00ff, green = 0x0000ff00;
            for (int i = begin; i < end; i++)
            {
                uint a = (uint)source[i], b = (uint)target[i];
                uint x = (a & rb) * (256 - weight) + (b & rb) * weight + 0x00800080;
                uint y = (a & green) * (256 - weight) + (b & green) * weight + 0x00008000;
                output[i] = 0xff000000 | ((x >> 8) & rb) | ((y >> 8) & green);
            }
        }
    }

    unsafe void Background(double t)
    {
        bool outgoing = t >= 16 - BlendTime && preparing != null && preparing.Status == TaskStatus.RanToCompletion;
        bool incoming = entering && t < BlendTime;
        fullFrame = outgoing || incoming || refreshAll;
        if (incoming || outgoing)
        {
            int[] from = outgoing ? current.pixels : spare.pixels;
            int[] to = outgoing ? spare.pixels : current.pixels;
            double phase = .5 + (outgoing ? t - 16 : t) / (2 * BlendTime);
            uint weight = (uint)Math.Round(256 * Ease(phase));
            int parts = !economy && W * H > 1500000 ? Math.Min(Environment.ProcessorCount, 6) : 1;
            if (parts == 1) BlendRows(from, to, pixelData, 0, W * H, weight);
            else Parallel.For(0, parts, part =>
                BlendRows(from, to, pixelData, part * H / parts * W, (part + 1) * H / parts * W, weight));
            refreshAll = true;
            return;
        }
        int* dst = (int*)pixelData;
        fixed (int* src = current.pixels)
        {
            if (refreshAll || W == C)
                CopyMemory((IntPtr)dst, (IntPtr)src, (UIntPtr)(W * H * 4));
            else
                for (int i = L; i < W * H; i += W)
                    CopyMemory((IntPtr)(dst + i), (IntPtr)(src + i), (UIntPtr)(C * 4));
        }
        refreshAll = false;
    }

    [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
    static extern void CopyMemory(IntPtr dst, IntPtr src, UIntPtr length);

    unsafe void Illuminate(int id, int left, int top, double time, double fade)
    {
        if (fade <= 0 || left < 0 || top < 0 || left + current.width > C || top + current.height > H)
            return;
        int* live = (int*)pixelData + top * W + L + left;
        double phase = F((time + .25) / 7.7) * 1.52 - .26;
        int opacity = (int)Math.Round(fade * 256);
        int targetR = id == 6 ? 121 : 255;
        fixed (int* ink = current.glyph)
        foreach (Fleck f in current.paths)
        {
            double q = 1 - Math.Abs(phase - f.key) * 6;
            int shine = q <= 0 ? 0 : (int)(Ease(q) * (id == 6 ? 139 : 108));
            int* pixel = live + f.dest;
            for (int j = 0; j < f.len; j++)
            {
                int c = ink[f.pos + j], a = (int)((uint)c >> 24);
                if (a == 255 && shine == 0 && opacity == 256) { pixel[j] = c; continue; }
                int r = (c >> 16) & 255, g = (c >> 8) & 255, b = c & 255;
                if (shine > 0)
                {
                    r += (((targetR * a / 255) - r) * shine) >> 8;
                    g += ((a - g) * shine) >> 8;
                    b += (((249 * a / 255) - b) * shine) >> 8;
                }
                int bg = pixel[j], remain = 256 - ((a * opacity + 127) / 255);
                r = Math.Min(255, (r * opacity + ((bg >> 16) & 255) * remain + 128) >> 8);
                g = Math.Min(255, (g * opacity + ((bg >> 8) & 255) * remain + 128) >> 8);
                b = Math.Min(255, (b * opacity + (bg & 255) * remain + 128) >> 8);
                pixel[j] = unchecked((int)0xff000000) | (r << 16) | (g << 8) | b;
            }
        }
    }

    void Render(double t)
    {
        int id = current.effect;
        Background(t);
        double fade = Ease(t / 1.2) * Ease((16 - t) / 1.2), tm = t * .44;
        float unit = Math.Min(H, W / 1.65f) / 1000f;
        lightScale = unit;
        int X = (int)((C - current.width) * .5 + unit * 8 * Sin(id * 2.4));
        int Y = (int)((H - current.height) * .5 + unit * 8 * Cos(id * 2.4));

        using (Graphics g = Graphics.FromImage(frame))
        using (Pen p = new Pen(Gold(.42), 1.8f))
        using (SolidBrush b = new SolidBrush(Gold(.5)))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(C * .5f, H * .5f);
            g.ScaleTransform(unit, unit);
            p.LineJoin = LineJoin.Round;
            p.StartCap = p.EndCap = LineCap.Round;
            for (int i = 0; i < 105; i++)
            {
                double x = 1760 * (F(i * .61803) - .5) + 7 * Sin(i + t * .32), y = 910 * (F(i * .4142 - t * .008) - .5), a = .26 + .25 * Sin(t + i);
                a *= fade * Ease((455 - Math.Abs(y)) / 65);
                Dot(g, b, x, y, 1 + i % 3 * .38, Gold(a));
                if (i % 11 == 0)
                    Glint(g, p, b, x, y, 5, a);
            }

            p.Color = Gold(.37 * fade);
            for (int i = 0; i < 12; i++)
            {
                double r = 2 * PI * i / 12 + tm * .07;
                double orbit = Math.Min(W, H) * .422 / unit;
                Dot(g, b, orbit * Cos(r), orbit * Sin(r), 2.4, Gold(.8 * fade));
            }

            switch (id)
            {
                case 0: // Shafts of light
                    for (int i = -4; i <= 4; i++)
                    {
                        double x = 164 * i + 62 * Sin(tm + i), dx = 79 * Sin(tm) - x * .31;
                        for (int j = 0; j < 12; j++)
                        {
                            double v = j / 12.0, u = (j + 1) / 12.0;
                            p.StartCap = p.EndCap = LineCap.Flat;
                            p.Width = (float)(8 + 32 * v);
                            p.Color = Gold(.067 * fade * Sin(PI * (v + .04)));
                            Line(g, p, x + dx * v, 842 * v - 421, x + dx * u, 842 * u - 421);
                        }

                        p.StartCap = p.EndCap = LineCap.Round;
                        p.Width = 1;
                        p.Color = Gold(.32 * fade);
                        Line(g, p, x, -421, x + dx, 421);
                        double k = F(t * .115 + i * .38);
                        Glint(g, p, b, x + dx * k, 842 * k - 421, 8, fade * Sin(PI * k));
                    }

                    break;
                case 1: // Binary paths
                    for (int i = 0; i < 5; i++)
                    {
                        double a = (i % 2 == 0 ? 1 : -1) * tm * .56 + i * 1.23, r = 342 + i * 24;
                        for (int j = 0; j < 25; j++)
                        {
                            double u = a - j * .048, x = r * Cos(u), y = r * Sin(u), v = fade * (1 - j / 25.0);
                            p.Width = 1.65f;
                            p.Color = i % 2 == 0 ? Jade(v) : Gold(v);
                            if ((i + j) % 3 == 0)
                                Ring(g, p, x, y, 3.6);
                            else
                                Line(g, p, x - 4 * Cos(u), y - 4 * Sin(u), x + 4 * Cos(u), y + 4 * Sin(u));
                        }

                        Glint(g, p, b, r * Cos(a + .047), r * Sin(a + .047), 7, fade);
                    }

                    break;
                case 2: // Spiral accretion disc
                    for (int j = 0; j < 5; j++)
                    {
                        for (int i = 0; i < 65; i++)
                        {
                            double k = F(i / 65.0 - t * .064), a = 8 * k + 2 * PI * j / 5 - tm, r = 103 + 613 * k;
                            double x = r * Cos(a), y = r * Sin(a) * .53 - 95 * k * Cos(a);
                            double a1 = fade * Sin(PI * k) * (.52 + .43 * Sin(i * 17));
                            Dot(g, b, x, y, 1.3 + i % 4 * .55, j % 2 == 0 ? Gold(a1) : Jade(a1));
                            if (i % 18 == 0)
                                Bloom(x, y, 30, 19, a1 * .7, 0);
                        }
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        p.Width = 1.25f;
                        p.Color = Gold(fade * (.23 - .05 * i));
                        g.DrawEllipse(p, -132 - 8 * i, -68 - 4 * i, 264 + 16 * i, 136 + 8 * i);
                    }

                    break;
                case 3: // Pearls and comet tails
                    for (int i = 0; i < 7; i++)
                    {
                        double z = t * .58 + i * 1.7, x = 686 * Sin(z * .56), y = 381 - 710 * Math.Abs(Sin(z));
                        for (int j = 1; j <= 20; j++)
                        {
                            double u = z - j * .016, a = 1 - j * .05;
                            p.Width = (float)(1 + 5 * a);
                            p.Color = Jade(fade * a * .52);
                            Line(g, p, 686 * Sin(u * .56), 381 - 710 * Math.Abs(Sin(u)), 686 * Sin((u + .016) * .56), 381 - 710 * Math.Abs(Sin(u + .016)));
                        }

                        Bloom(x, y, 57, 57, .64 * fade, 0);
                        Dot(g, b, x, y, 8, Gold(.96 * fade));
                        Dot(g, b, x - 2, y - 3, 3, Color.FromArgb((int)(240 * fade), Color.White));
                        Bloom(x, 384, 97, 14, fade * Ease(1 - Math.Abs(Sin(z)) * 3), 1);
                    }

                    break;
                case 4: // Thin film reflections
                    for (int i = 0; i < 35; i++)
                    {
                        double k = F(i * .274 + t * (.032 + .014 * F(i * .712))), a = fade * Ease(k * 8) * Ease((1 - k) * 8);
                        double x = 1530 * (F(i * .618) - .5) + 28 * Sin(i + tm), y = 907 * (.5 - k), r = 8 + i % 8 * 3.2;
                        double angle = -2.54 + .3 * Sin(i + tm);
                        p.Width = 1.1f;
                        p.Color = Jade(.32 * a);
                        Ring(g, p, x, y, r);
                        p.Color = Gold(.78 * a);
                        p.Width = 1.65f;
                        Arc(g, p, x, y, r * .89, angle, .76);
                        p.Color = Jade(.68 * a);
                        Arc(g, p, x, y, r * .95, angle + 2.61, 1.22);
                        Bloom(x - r * .46, y - r * .54, r * .92, r * .86, .36 * a, 0);
                        Dot(g, b, x + r * .8 * Cos(angle), y + r * .8 * Sin(angle), 1.85, Gold(a));
                    }

                    break;
                case 5: // Embers
                    for (int i = 0; i < 158; i++)
                    {
                        double k = F(.162 * t + i * .3484), x = 1490 * (F(i * .618) - .5) + 27 * Sin(k * 8 + i);
                        double y = 410 - k * (221 + 109 * Sin(x * .016 + tm)), a = fade * Ease(9 * k) * (1 - k);
                        if (i % 5 == 0)
                            Bloom(x, y, 32, 56, .48 * a, 0);
                        p.Width = (float)(1 + 2 * (1 - k));
                        p.Color = Gold(a);
                        Line(g, p, x, y, x + 3 * Sin(i), y + 9 * (1 - k));
                    }

                    break;
                case 6: // Iridescent ribbons
                    for (int j = 0; j < 7; j++)
                    {
                        p.Color = Color.FromArgb((int)(fade * (j == 3 ? 136 : 65)), Mix(accent, metal, .5 + .5 * Sin(j * .65 + tm)));
                        p.Width = j == 3 ? 2.1f : 1.15f;
                        for (int i = 0; i <= 64; i++)
                        {
                            double a = i * PI / 32, r = 390 + 10 * j + 27 * Sin(4 * a + tm + j * .48);
                            ribbon[i] = new PointF((float)(r * Cos(a)), (float)(r * Sin(a)));
                        }

                        g.DrawCurve(p, ribbon);
                    }

                    break;
                case 7: // Falling tesserae
                    for (int i = 0; i < 112; i++)
                    {
                        double k = F(i * .341 + t * .122), a = i * .78 + tm * .24, s = 7 * (1 - k);
                        double x = (420 + 95 * k) * Cos(a), y = 362 * Sin(a) + 119 * k * k;
                        p.Color = i % 3 == 0 ? Jade(fade * (1 - k)) : Gold(fade * (1 - k));
                        p.Width = (float)Math.Max(.35, s * .71);
                        Line(g, p, x, y, x + s * Cos(a + 5 * k), y + s * Sin(a + 5 * k));
                        if (i % 13 == 0)
                            Glint(g, p, b, x, y, 7, fade * (1 - k));
                    }

                    break;
                case 8: // Decrypt
                    for (int i = 0; i < 44; i++)
                    {
                        double a = i * PI / 22, r = 382 + 39 * Sin(i * 13 + tm), k = .5 + .5 * Sin(i * .72 + 2 * tm);
                        double x = r * Cos(a), y = r * Sin(a);
                        p.Width = 1.3f;
                        p.Color = Gold(fade * (.25 + .58 * k));
                        Rosette(g, p, (float)x, (float)y, (float)(9 + 5 * k), 4 + 2 * (i % 3));
                        if (k > .71)
                            Bloom(x, y, 43, 43, fade * (k - .71), 1);
                    }

                    break;
                case 9: // Realigning nodes
                    for (int i = 0; i < 48; i++)
                    {
                        double a = i * PI / 24, k = Math.Pow(.5 + .5 * Sin(a * 3 - tm), 4), r = 409 + 53 * k;
                        p.Width = 1.45f;
                        p.Color = Jade(fade * (1 - k) * .71);
                        Line(g, p, 385 * Cos(a), 385 * Sin(a), r * Cos(a), r * Sin(a));
                        p.Color = Gold(fade * (.4 + .5 * k));
                        Ring(g, p, r * Cos(a), r * Sin(a), 3 + 3 * k);
                        if (k > .65)
                            Glint(g, p, b, r * Cos(a), r * Sin(a), 7, fade * (k - .65) * 2.8);
                    }

                    break;
                case 10: // Expanding petal lattice
                    for (int j = 0; j < 4; j++)
                    {
                        double k = F(t * .095 + j * .25), v = fade * Sin(PI * k);
                        p.Color = j % 2 == 0 ? Gold(.5 * v) : Jade(.48 * v);
                        p.Width = 1.3f;
                        for (int i = 0; i <= 64; i++)
                        {
                            double a = i * PI / 32 + tm * .072, r = (156 + k * 434) * (1 + .096 * Cos(16 * a - tm));
                            ribbon[i] = new PointF((float)(r * Cos(a)), (float)(r * Sin(a)));
                        }

                        g.DrawCurve(p, ribbon);
                    }

                    break;
                case 11: // Fireworks with rising rockets, trailing sparks and gravity
                    for (int i = 0; i < 5; i++)
                    {
                        double z = t * .244 + i * .2, k = F(z), seed = i + 17 * Math.Floor(z);
                        double x = (i % 2 == 0 ? 1 : -1) * (397 + 236 * F(seed * .73)), y = -244 + 313 * F(seed * .618);
                        if (k < .21)
                        {
                            double v = k / .21, h = 390 + (y - 390) * (1 - (1 - v) * (1 - v));
                            p.Width = 1.7f;
                            p.Color = Gold(fade * .53);
                            Line(g, p, x, h, x, h + 51 * (1 - v));
                            Glint(g, p, b, x, h, 8, fade);
                            continue;
                        }

                        k = (k - .21) / .79;
                        double a0 = fade * (1 - Ease((k - .26) / .72));
                        Bloom(x, y, 156, 156, fade * .58 * (1 - Ease(k * 4)), 0);
                        for (int j = 0; j < 32; j++)
                        {
                            double a = PI * j / 16 + seed * .5 + .14 * Sin(j * 27), v = 107 + 92 * F(j * .618 + seed);
                            double r = (1 - Math.Pow(1 - k, 3)) * v, h = 154 * k * k;
                            double q = Math.Max(0, k - .086), prev = (1 - Math.Pow(1 - q, 3)) * v;
                            double sparkX = x + r * Cos(a), sparkY = y + r * Sin(a) + h;
                            p.Width = 1.55f;
                            p.Color = j % 3 == 0 ? Jade(.58 * a0) : Gold(.56 * a0);
                            Line(g, p, sparkX, sparkY, x + prev * Cos(a), y + prev * Sin(a) + 154 * q * q);
                            Dot(g, b, sparkX, sparkY, 1.5 + j % 3 * .43, Gold(a0 * (.74 + .25 * Sin(j + 37 * k))));
                            if (j % 7 == 0)
                                Bloom(sparkX, sparkY, 21, 21, .6 * a0, 0);
                        }
                    }

                    break;
                case 12: // Travelling highlights
                    for (int i = 0; i < 3; i++)
                    {
                        double a = t * .48 + 2 * PI * i / 3;
                        for (int j = 1; j <= 13; j++)
                        {
                            double v = 1 - j / 14.0;
                            p.Width = (float)(.9 + 2 * v);
                            p.Color = Gold(fade * v * .68);
                            Arc(g, p, 0, 0, 422, a - j * .039, .039);
                        }

                        Glint(g, p, b, 422 * Cos(a), 422 * Sin(a), 15 + 4 * Sin(i + tm), fade);
                    }

                    break;
                case 13: // Etched rays
                    for (int i = 0; i < 8; i++)
                    {
                        double a = i * PI / 4 + tm * .31, x = 410 * Cos(a), y = 410 * Sin(a);
                        for (int j = 0; j < 2; j++)
                        {
                            p.Width = j == 0 ? 7 : 1.3f;
                            p.Color = j == 0 ? Jade(.086 * fade) : Gold(.6 * fade);
                            Line(g, p, 765 * Cos(a + .37), 421 * Sin(a + .37), x, y);
                        }

                        Glint(g, p, b, x, y, 9, fade);
                        for (int j = 0; j < 6; j++)
                        {
                            double k = F(t * .89 + j * .1667);
                            Dot(g, b, x + 61 * k * Cos(j * 2.4), y + 61 * k * Sin(j * 2.4) + 42 * k * k, 1.7, Gold(fade * (1 - k)));
                        }
                    }

                    break;
                case 14: // Cascading glyphs
                    for (int i = 0; i < 28; i++)
                    {
                        double x = i * 54 - 729, y = 1040 * F(t * (.074 + i % 4 * .015) + i * .388) - 448;
                        for (int j = 0; j < 11; j++)
                        {
                            double u = y - j * 14, a = fade * (1 - j * .085) * Ease((446 - Math.Abs(u)) / 56);
                            if (a <= 0)
                                continue;
                            p.Width = 1.45f;
                            p.Color = j == 0 ? Gold(a) : Jade(a * .76);
                            if (j == 0)
                            {
                                Bloom(x, u, 19, 29, a * .59, 0);
                                Star(g, p, x, u, 3);
                            }
                            else if ((i + 3 * j) % 5 == 0)
                                Rosette(g, p, (float)x, (float)u, 4, 4);
                            else if ((i + j) % 2 == 0)
                                Ring(g, p, x, u, 2.6);
                            else
                                Line(g, p, x, u - 3, x, u + 3);
                        }
                    }

                    break;
                case 15: // Opening gates
                    for (int i = 0; i < 7; i++)
                    {
                        double k = F(i / 7.0 + t * .11);
                        for (int j = -1; j <= 1; j += 2)
                        {
                            float x = (float)(j * k * 740), h = (float)(331 * Sin(k * PI));
                            p.Color = Jade(.47 * fade * Sin(k * PI));
                            p.Width = 1.55f;
                            g.DrawBezier(p, x, -h, x - j * 106, -h * .56f, x - j * 106, h * .56f, x, h);
                            Glint(g, p, b, x - j * 79.5, 0, 8, fade * Sin(k * PI));
                        }
                    }

                    break;
                case 16: // Intersecting comet orbits
                    for (int i = 0; i < 6; i++)
                    {
                        double a = t * .69 + i * PI / 3;
                        for (int j = 1; j <= 22; j++)
                        {
                            double u = a - j * .017, k = 1 - j / 23.0;
                            p.Width = (float)(.72 + 3.7 * k * k);
                            p.Color = i % 2 == 0 ? Gold(fade * k) : Jade(fade * k);
                            Line(g, p, 559 * Cos(u), 308 * Sin(u * 2), 559 * Cos(u + .017), 308 * Sin(u * 2 + .034));
                        }

                        Glint(g, p, b, 559 * Cos(a), 308 * Sin(a * 2), 9, fade);
                    }

                    break;
                case 17: // Cascades
                    for (int i = 0; i < 150; i++)
                    {
                        double k = F(i * .3183 + t * .203), a = i * .89, v = fade * Ease(10 * k) * (1 - k);
                        double x = (i % 2 == 0 ? 1 : -1) * (371 + (249 + 77 * Sin(i)) * k), y = -147 + 562 * k * k + 47 * Sin(a + tm);
                        p.Width = 1.75f;
                        p.Color = Jade(v * .67);
                        Line(g, p, x, y, x + (i % 2 == 0 ? 1 : -1) * (4 + 6 * k), y + 27 * k);
                        Dot(g, b, x, y, 2.6 - k, Gold(v));
                        if (i % 8 == 0)
                            Bloom(x, y, 26, 34, .48 * v, 1);
                    }

                    break;
                case 18: // Pour
                    for (int i = 0; i < 155; i++)
                    {
                        double k = F(i * .14313 + t * .18), v = fade * Ease(9 * k) * Ease(8 * (1 - k));
                        double x = (i % 2 == 0 ? 1 : -1) * (564 - 166 * k + 24 * Sin(i) + 46 * Sin(k * 6 + tm)), y = 791 * k - 396;
                        Dot(g, b, x, y, 1 + i % 3, Gold(v));
                        if (i % 11 == 0)
                            Glint(g, p, b, x, y, 6, v * .84);
                    }

                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int i = 0; i <= 64; i++)
                        {
                            double k = i / 64.0;
                            ribbon[i] = new PointF((float)(side * (564 - 166 * k + 46 * Sin(k * 6 + tm))), (float)(791 * k - 396));
                        }

                        p.Color = Jade(fade * .42);
                        p.Width = 1.65f;
                        g.DrawCurve(p, ribbon);
                    }

                    break;
                case 19: // Illuminated print strokes
                    for (int i = 0; i < 21; i++)
                    {
                        double k = F(t * .117 - i * .037), y = i * 31 - 310;
                        for (int j = -1; j <= 1; j += 2)
                        {
                            double x = j * (451 + 181 * Ease(k * 4.5) * (1 + .25 * Sin(i * .68)));
                            p.Color = Gold(fade * (1 - k) * .55);
                            p.Width = 1.15f;
                            Line(g, p, j * 439, y, x, y);
                            if (k < .235)
                                Glint(g, p, b, x, y, 7, fade);
                            else
                                Rosette(g, p, (float)x, (float)y, 5, 4);
                        }
                    }

                    break;
                case 20: // Rain and ripples
                    Rain(g, p, b, t, fade, 164);
                    break;
                case 21: // Random sequence
                    for (int i = 0; i < 72; i++)
                    {
                        double a = PI * i / 36, k = Math.Pow(.5 + .5 * Sin(i * 715 + t * 1.65), 5), r = 407 + 21 * Sin(i * 17);
                        if (k > .03)
                            Glint(g, p, b, r * Cos(a), r * Sin(a), k * 10, fade * k);
                    }

                    break;
                case 22: // Interrupted ripples
                    for (int i = 0; i < 5; i++)
                    {
                        double k = F(t * .124 + i * .2), r = 65 + 503 * k, a = t * .27 + i * PI * .4;
                        p.Color = Jade(fade * .46 * Sin(k * PI));
                        p.Width = 1.35f;
                        Ring(g, p, 0, 0, r);
                        for (int j = 0; j < 3; j++)
                        {
                            a += 2 * PI / 3;
                            p.Color = Gold(fade * .77 * Sin(k * PI));
                            Arc(g, p, 0, 0, r + 5, a, .54);
                            Dot(g, b, (r + 5) * Cos(a), (r + 5) * Sin(a), 2.6, Gold(fade * Sin(k * PI)));
                        }
                    }

                    break;
                case 23: // Scattered constellations
                    for (int i = 0; i < 153; i++)
                    {
                        double k = .5 + .5 * Sin(tm + i % 3), a = i * 2.4;
                        double x = 402 * Cos(a) * (1 - k) + 1500 * (F(i * .731) - .5) * k, y = 402 * Sin(a) * (1 - k) + 780 * (F(i * .329) - .5) * k;
                        Dot(g, b, x, y, 1.45 + i % 3 * .55, i % 2 == 0 ? Gold(.76 * fade) : Jade(.69 * fade));
                        if (i % 10 == 0)
                            Glint(g, p, b, x, y, 7, fade * .84);
                    }

                    break;
                case 24: // Gilded segments
                    for (int i = 0; i < 24; i++)
                    {
                        double a = i * PI / 12 + tm * .1, r = 398 + 38 * Sin(i * 3 + tm * 2);
                        p.Width = 2.3f;
                        p.Color = Gold(.67 * fade);
                        Arc(g, p, 0, 0, r, a, .189);
                        p.Width = 1.2f;
                        p.Color = Jade(.53 * fade);
                        Arc(g, p, 0, 0, r + 8, a + .034, .121);
                        Dot(g, b, r * Cos(a), r * Sin(a), 2.9, Gold(.87 * fade));
                    }

                    break;
                case 25: // Sliding inlay
                    for (int i = -4; i <= 4; i++)
                        for (int j = -1; j <= 1; j += 2)
                        {
                            double x = j * (510 + 83 * Sin(tm + i * .59)), y = i * 71;
                            p.Width = 1.25f;
                            p.Color = Gold(.49 * fade);
                            Line(g, p, x, y, x + j * 131, y);
                            p.Color = Jade(.41 * fade);
                            Line(g, p, x + j * 24, y + 5, x + j * 95, y + 5);
                            Rosette(g, p, (float)(x + j * 145), (float)y, 9, 6);
                            Glint(g, p, b, x, y, 6, fade * (.72 + .26 * Cos(i + tm)));
                        }

                    break;
                case 26: // Drifting incense
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int i = 0; i < 15; i++)
                        {
                            double k = F(i / 15.0 + t * .064), x = side * (489 + 72 * Sin(k * 7 + tm) + 41 * Cos(k * 9 - tm));
                            double y = 388 - 775 * k;
                            Bloom(x, y, 71 + 85 * k, 90 + 54 * k, .132 * fade * Sin(PI * k), 1);
                        }

                        for (int j = 0; j < 4; j++)
                        {
                            for (int i = 0; i <= 64; i++)
                            {
                                double k = i / 64.0;
                                ribbon[i] = new PointF((float)(side * (489 + 72 * Sin(k * 7 + tm + j * .16) + 41 * Cos(k * 9 - tm) + 35 * k * Sin(tm + 9 * k + j * .52))), (float)(388 - 775 * k));
                            }

                            p.Color = Gold(.145 * fade);
                            p.Width = 1.15f;
                            g.DrawCurve(p, ribbon);
                        }
                    }

                    break;
                case 27: // Soft moving pools of light
                    for (int i = 0; i < 3; i++)
                    {
                        double x = 552 * Sin(tm + i * 2.09), y = 312 * Sin(2 * tm + i);
                        Bloom(x, y, 264, 246, fade * .37, i % 2);
                        Bloom(x, y, 117, 112, fade * .22, 0);
                        for (int j = 0; j < 9; j++)
                        {
                            double a = j * 2.4 + tm, r = 19 + j * 9;
                            Dot(g, b, x + r * Cos(a), y + r * Sin(a), 1.9, Gold(fade * (.48 + .32 * Sin(j + tm))));
                        }
                    }

                    break;
                case 28: // Fountain spray
                    for (int i = 0; i < 181; i++)
                    {
                        double k = F(i * .734 + t * .234), d = F(i * .618), v = fade * Ease(k * 12) * (1 - k * k);
                        double x = (i % 2 == 0 ? 1 : -1) * (362 + 301 * k * d), y = 370 - (432 + 240 * d) * 4 * k * (1 - k);
                        Dot(g, b, x, y, 2.95 - k * 1.56, i % 2 == 0 ? Gold(v) : Jade(v));
                        if (i % 9 == 0)
                            Bloom(x, y, 22, 27, .5 * v, 0);
                    }

                    break;
                case 29: // Fireflies
                    for (int i = 0; i < 162; i++)
                    {
                        double a = tm + i * .007 + Sin(i * 51) * .19 + i % 3 * 2.094, r = 406 + 41 * Sin(i + 3 * tm);
                        double x = r * Cos(a), y = r * Sin(a), v = fade * (.59 + .37 * Sin(i + tm * 4));
                        Dot(g, b, x, y, 1 + i % 3, Gold(v));
                        if (i % 5 == 0)
                            Bloom(x, y, 29, 29, .48 * v, 0);
                    }

                    break;
                case 30: // Sweeping sector
                    for (int i = 0; i < 38; i++)
                    {
                        double a = t * .49 - i * .011, v = 1 - i / 38.0;
                        p.Width = 3.2f;
                        p.Color = Jade(.23 * fade * v * v);
                        Line(g, p, (403 - 198 * v) * Cos(a), (403 - 198 * v) * Sin(a), 420 * Cos(a), 420 * Sin(a));
                    }

                    Glint(g, p, b, 420 * Cos(t * .49), 420 * Sin(t * .49), 13, fade);
                    break;
                case 31: // Perspective light grid
                    for (int i = -11; i <= 11; i++)
                    {
                        p.Width = 1.15f;
                        p.Color = Jade(.36 * fade);
                        Line(g, p, i * 22, 267, i * 72, 441);
                    }

                    for (int i = 0; i < 10; i++)
                    {
                        double k = F(t * .135 + i * .1), r = 242 + 550 * k * k, y = 267 + 174 * k * k;
                        p.Color = Jade(.62 * fade * Sin(k * PI));
                        p.Width = 1.45f;
                        Line(g, p, -r, y, r, y);
                        if (i % 2 == 0)
                            for (int side = -1; side <= 1; side += 2)
                                Glint(g, p, b, side * r * (5 + i % 6) / 11, y, 6, fade * Sin(k * PI));
                    }

                    Bloom(0, 267, 469, 26, .26 * fade, 0);
                    break;
                case 32: // Thunderstorm
                    Storm(g, p, b, t, fade);
                    break;
                case 33: // Pulsing filaments
                    for (int i = 0; i < 96; i++)
                    {
                        double a = i * PI / 48, k = Sin(a * 9 + tm * 3) * Sin(tm * 2), r = 404 + 25 * k;
                        p.Color = i % 4 == 0 ? Gold(.64 * fade) : Jade((.34 + .22 * k) * fade);
                        p.Width = 1.5f;
                        Line(g, p, r * Cos(a), r * Sin(a), (r + 17 + 8 * k) * Cos(a), (r + 17 + 8 * k) * Sin(a));
                        if (i % 4 == 0)
                            Dot(g, b, (r + 23 + 8 * k) * Cos(a), (r + 23 + 8 * k) * Sin(a), 2.4, Gold(fade));
                    }

                    break;
                case 34: // Analogue tracking
                    for (int i = 0; i < 34; i++)
                    {
                        double y = 860 * (F(t * .058 + i * .003) - .5), x = 34 * Sin(i * .21 + tm * 1.2), v = fade * Sin(i * PI / 34) * Ease((430 - Math.Abs(y)) / 76);
                        p.Width = 1;
                        p.Color = Jade(v * .22);
                        Line(g, p, x - 680, y, x + 680, y);
                        double u = 590 * Sin(i * 47 + tm * .45);
                        p.Color = Gold(v * .51);
                        Line(g, p, u, y, u + 37 + 49 * Sin(tm + i), y);
                    }

                    break;
                case 35: // Silk waves
                    for (int j = 0; j < 8; j++)
                    {
                        for (int i = 0; i <= 64; i++)
                        {
                            double x = i * 23.5 - 752, u = 293 + j * 12 + 43 * Sin(x * .01 + tm * 2 + j * .35) + 20 * Sin(x * .014 - tm);
                            ribbon[i] = new PointF((float)x, (float)u);
                            if ((i + j * 7) % 23 == 0 && j % 2 == 0)
                                Glint(g, p, b, x, u, 6, fade * .75);
                        }

                        p.Width = 1.4f;
                        p.Color = j % 3 == 0 ? Gold(.52 * fade) : Jade(.31 * fade);
                        g.DrawCurve(p, ribbon);
                    }

                    break;
                case 36: // Travelling sheen
                    double progress = F(t * .142);
                    for (int i = 0; i < 17; i++)
                    {
                        double x = (progress - .5) * 1700 - i * 4, v = fade * Sin(PI * progress);
                        p.Width = i == 0 ? 1.4f : 4;
                        p.Color = Gold(v * (i == 0 ? .84 : .24 * (1 - i / 17.0)));
                        Line(g, p, x - 135, 383, x + 135, -383);
                        if (i == 0)
                            for (int j = 0; j < 9; j++)
                            {
                                double k = F(t * .22 + j * .1111);
                                Glint(g, p, b, x - 135 + 270 * k, 383 - 766 * k, 7, v * Sin(PI * k));
                            }
                    }

                    break;
            }

        }
        Illuminate(id, X, Y, t, fade);
    }

    bool demo;
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!demo && clock.ElapsedMilliseconds > 1200 && parent == IntPtr.Zero && (Math.Abs(Cursor.Position.X - start.X) > 5 || Math.Abs(Cursor.Position.Y - start.Y) > 5))
            Application.Exit();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            if (parent != IntPtr.Zero)
            {
                cp.Style = (cp.Style & 0x7fffffff) | 0x40000000;
                cp.Parent = parent;
            }

            return cp;
        }
    }

    void Run(Rectangle bounds, IntPtr host)
    {
        parent = host;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        BackColor = Color.Black;
        SetStyle(ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        if (demo)
        {
            Text = "Noor - Preview";
            FormBorderStyle = FormBorderStyle.Sizable;
            ShowInTaskbar = true;
            KeyDown += (o, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
            };
            FormClosed += (o, e) => Application.ExitThread();
        }
        else if (host != IntPtr.Zero)
        {
            SetParent(Handle, host);
        }
        else
        {
            TopMost = true;
            KeyDown += (o, e) => Application.Exit();
            MouseDown += (o, e) => Application.Exit();
            MouseWheel += (o, e) => Application.Exit();
        }

        Bounds = bounds;
        Init(ClientSize.Width, ClientSize.Height);
        Render(2);
        Show();
        if (demo)
        {
            Activate();
            BringToFront();
            ClientSizeChanged += (o, e) => resizeDue = clock.Elapsed.TotalSeconds + .24;
            KeyDown += (o, e) =>
            {
                if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Left)
                    requestedStep = e.KeyCode == Keys.Right ? 1 : -1;
            };
        }
        StartFrames();
    }

    [DllImport("dwmapi.dll")] static extern int DwmFlush();
    [DllImport("gdi32.dll")] static extern int GetDeviceCaps(IntPtr dc, int index);
    volatile bool stopping;
    int outstanding;

    void StartFrames()
    {
        int hz;
        using (Graphics g = CreateGraphics())
        {
            IntPtr dc = g.GetHdc();
            try { hz = GetDeviceCaps(dc, 116); }
            finally { g.ReleaseHdc(dc); }
        }
        if (hz < 20 || hz > 500) hz = 60;
        int target = parent != IntPtr.Zero ? 12 : economy ? 30 : 60;
        int divisor = Math.Max(1, (int)Math.Round(hz / (double)target));
        // Wait off the UI thread for the desktop compositor. Do not queue
        // stale frames if drawing or Windows takes longer than a refresh.
        MethodInvoker tick = () =>
        {
            try { if (!stopping) Step(clock.Elapsed.TotalSeconds); }
            finally { System.Threading.Interlocked.Exchange(ref outstanding, 0); }
        };
        var pump = new System.Threading.Thread(() =>
        {
            int count = 0;
            bool sync = true;
            while (!stopping)
            {
                double startTime = clock.Elapsed.TotalMilliseconds;
                if (sync)
                {
                    int result = DwmFlush();
                    if (result != 0 || clock.Elapsed.TotalMilliseconds - startTime < .25)
                    {
                        if (++shortWaits > 5 || result != 0) sync = false;
                    }
                    else shortWaits = 0;
                    if (++count < divisor) continue;
                    count = 0;
                }
                if (!sync) System.Threading.Thread.Sleep((int)Math.Round(1000.0 / target));
                if (stopping) break;
                if (System.Threading.Interlocked.Exchange(ref outstanding, 1) != 0)
                {
                    // Retry at the next refresh rather than missing a second
                    // refresh after an unusually expensive frame.
                    count = divisor - 1;
                    continue;
                }
                try { BeginInvoke(tick); }
                catch (InvalidOperationException) { return; }
            }
        });
        pump.IsBackground = true;
        pump.Start();
    }

    int shortWaits;
    void Step(double now)
    {
        if (parent != IntPtr.Zero && !IsWindow(parent)) { Application.Exit(); return; }
        if (WindowState == FormWindowState.Minimized) return;
        if (resizeDue >= 0 && now >= resizeDue && ClientSize.Width > 0 && ClientSize.Height > 0)
            FitPreview();
        double t = now - epoch + 2;
        if (entering && t >= BlendTime) entering = false;
        if (!entering && preparing == null && (requestedStep != 0 || t >= 10))
        {
            Prepare(requestedStep == -1 ? -1 : 1);
        }
        if (preparing != null)
        {
            if (preparing.IsFaulted || preparing.IsCanceled)
            {
                // Keep the complete current frame if the system cannot build the next one.
                preparing = null;
                requestedStep = 0;
                epoch = now;
                t = 2;
            }
            else if (!preparing.IsCompleted && t >= 16 - BlendTime)
            {
                epoch += t - (16 - BlendTime);
                t = 16 - BlendTime;
            }
            else if (preparing.IsCompleted && (t >= 16 || requestedStep != 0))
            {
                bool manual = requestedStep != 0;
                requestedStep = 0;
                Advance();
                if (manual)
                {
                    entering = false;
                    epoch = now;
                    t = 2;
                }
                else
                {
                    epoch += 16;
                    t -= 16;
                    if (t >= BlendTime) { epoch = now + 2; t = 0; }
                }
            }
        }
        Render(t);
        if (fullFrame || ClientSize.Width != W || ClientSize.Height != H)
            Invalidate();
        else
            Invalidate(new Rectangle(L, 0, C, H));
        Update();
    }

    [DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")]
    static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [STAThread]
    static void Main(string[] args)
    {
        try
        {
            if (!SetProcessDpiAwarenessContext(new IntPtr(-4)))
                SetProcessDPIAware();
        }
        catch (EntryPointNotFoundException)
        {
            SetProcessDPIAware();
        }

        string mode = args.Length == 0 ? "demo" : args[0].ToLowerInvariant();
        if (mode == "demo" || mode.StartsWith("/c"))
        {
            Rectangle b = Screen.PrimaryScreen.WorkingArea;
            Noor win = new Noor();
            win.demo = true;
            win.Run(new Rectangle(b.X + b.Width / 10, b.Y + b.Height / 10, b.Width * 8 / 10, b.Height * 8 / 10), IntPtr.Zero);
            clock.Start();
            Application.Run();
            return;
        }

        if (mode.StartsWith("/p"))
        {
            long id;
            RECT r;
            if (!long.TryParse(mode.Length > 3 ? mode.Substring(3) : args.Length > 1 ? args[1] : "", out id) || !GetClientRect(new IntPtr(id), out r) || r.w < 1 || r.h < 1)
                return;
            new Noor().Run(new Rectangle(0, 0, r.w, r.h), new IntPtr(id));
        }
        else if (mode == "/s")
        {
            start = Cursor.Position;
            Cursor.Hide();
            foreach (Screen screen in Screen.AllScreens)
            {
                Noor n = new Noor();
                views.Add(n);
                n.Run(screen.Bounds, IntPtr.Zero);
            }
        }
        else
        {
            MessageBox.Show("Noor runs automatically. To preview, right-click Noor.scr and choose Test.", "Noor");
            return;
        }

        clock.Start();
        Application.Run();
        if (mode == "/s")
            Cursor.Show();
    }
}
