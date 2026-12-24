// Pure GDI+ Pose state, shared constants, FX particles, upright speech bubble and Pomodoro badge.
// Zero WPF / WinForms objects: minimal RAM, zero layout overhead, quantized GDI+ brush/pen caches.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

public sealed class Pose
{
    public double Wink, BrowSkew, Raise, CameraAngle;
    public double BodyY, BodyRot, BodySX = 1, BodySY = 1;
    public double FaceX, FaceY, FaceRot;
    public double EarL, EarR, EarLagL, EarLagR;
    public double Blink = 1, EyeWide, EyeScale = 1, LookX, LookY;
    public double BrowRaise, BrowTilt, BrowLen = 0.68;
    public double MouthOpen, MouthWide = 1, MouthLine;
    public double Blush = 1, TailRot, TailWave, Blep, Sweat, Flash, Turbo;
    public double RubHeat, MusicMix, Beat, Drowsy, Yawn, Tear, Sparkle;
    public int EyeKind, MouthKind;
    public double ArmLX = 150, ArmLY = 205, ArmRX = 290, ArmRY = 205, PressL, PressR, ArmShowL = 1, ArmShowR = 1, PropL, PropR;
}

public sealed class Character
{
    public const int W = 440, H = 390;
    public const double CX = 220, CY = 135, R = 96;
    public const int EyeDot = 0, EyeHappy = 1, EyeSleep = 2, EyeWide = 3, EyeSleepy = 4, EyeDizzy = 5, EyeSparkle = 6, EyeTear = 7;
    public const int MOmega = 0, MLine = 1, MO = 2, MBig = 3;

    public static readonly Color Outline = Geo.C(0x3B2423);
    public static readonly Color Note = Geo.C(0x3E8FC4);
    public static readonly Color Heart = Geo.C(0xF27A93);
    public static readonly Color Bang = Geo.C(0xE0553D);
    public static readonly Color QMark = Geo.C(0x5B7FBF);
    public static readonly Color Zed = Geo.C(0x8FA6B8);
    public static readonly Color Star = Geo.C(0xF2B84B);
    public static readonly Color TearCol = Geo.C(0x64B5E8);
    public const string FontName = "Microsoft YaHei UI";

    sealed class Fx
    {
        public string Text;
        public Color Col;
        public double Age, Life, X, Y, Vy, Vx;
        public float Size;
    }

    readonly List<Fx> fxs = new List<Fx>();
    static readonly Random rng = new Random();
    static readonly Dictionary<int, Font> fxFontCache = new Dictionary<int, Font>();
    static readonly Dictionary<uint, SolidBrush> alphaBrushCache = new Dictionary<uint, SolidBrush>();
    static readonly Dictionary<int, Pen> bubblePenCache = new Dictionary<int, Pen>();
    static readonly StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
    static readonly StringFormat bubbleFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.None };

    static readonly SolidBrush badgeBg = new SolidBrush(Geo.C(0xFFFDF8u, 0.94));
    static readonly SolidBrush badgeFg = new SolidBrush(Geo.C(0x3B2423u));
    static readonly SolidBrush badgeTomato = new SolidBrush(Geo.C(0xE86358u));
    static readonly SolidBrush badgeLeaf = new SolidBrush(Geo.C(0x6BB56Du));
    static readonly SolidBrush badgeTea = new SolidBrush(Geo.C(0x89BE70u));
    static readonly SolidBrush badgeRingBg = new SolidBrush(Geo.C(0xE8DFD3u));
    static readonly Pen badgePen = new Pen(Geo.C(0x3B2423u), 2.0f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
    static readonly Pen badgeFocusArc = new Pen(Geo.C(0xE86358u), 2.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
    static readonly Pen badgeBreakArc = new Pen(Geo.C(0x6BB56Du), 2.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
    static readonly Pen badgeTrackArc = new Pen(Geo.C(0xE8DFD3u), 2.6f);

    string bubbleText;
    double bubbleAge, bubbleLife;

    public bool HasActiveFx { get { return fxs.Count > 0 || bubbleText != null; } }
    public bool HasParticles { get { return fxs.Count > 0; } }
    public bool HasBubble { get { return bubbleText != null; } }

    static Font GetFxFont(float size)
    {
        int k = (int)Math.Round(size * 2);
        Font f;
        if (!fxFontCache.TryGetValue(k, out f))
        {
            f = new Font(FontName, Math.Max(8f, k / 2f), FontStyle.Bold, GraphicsUnit.Pixel);
            fxFontCache[k] = f;
        }
        return f;
    }

    static SolidBrush AlphaBrush(Color col, double alpha)
    {
        int aq = (int)Math.Round(Clamp(alpha, 0, 1) * 16);
        uint key = ((uint)aq << 24) | ((uint)col.R << 16) | ((uint)col.G << 8) | (uint)col.B;
        SolidBrush b;
        if (!alphaBrushCache.TryGetValue(key, out b))
        {
            int a = (int)Math.Round(aq * 255.0 / 16.0);
            b = new SolidBrush(Color.FromArgb(a, col.R, col.G, col.B));
            if(alphaBrushCache.Count>=128){
                foreach(var old in alphaBrushCache.Values) old.Dispose();
                alphaBrushCache.Clear();
            }
            alphaBrushCache[key] = b;
        }
        return b;
    }

    static Pen BubblePen(double alpha)
    {
        int aq = (int)Math.Round(Clamp(alpha, 0, 1) * 16);
        Pen p;
        if (!bubblePenCache.TryGetValue(aq, out p))
        {
            int a = (int)Math.Round(aq * 255.0 / 16.0);
            p = new Pen(Color.FromArgb(a, 0x3B, 0x24, 0x23), 2.5f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            bubblePenCache[aq] = p;
        }
        return p;
    }

    static double Clamp(double v, double a, double b) { return v < a ? a : (v > b ? b : v); }

    public void Spawn(string text, Color color, double x, double y, double life, double size)
    {
        if (fxs.Count > 14) fxs.RemoveAt(0);
        fxs.Add(new Fx
        {
            Text = text,
            Col = color,
            Age = 0,
            Life = life,
            X = x,
            Y = y,
            Vy = -24 - rng.NextDouble() * 8,
            Vx = rng.NextDouble() * 14 - 7,
            Size = (float)size
        });
    }

    public void Say(string text, double seconds)
    {
        if (string.IsNullOrEmpty(text)) { bubbleText = null; return; }
        bubbleText = text;
        bubbleAge = 0;
        bubbleLife = Math.Max(0.8, seconds);
    }

    public void StepFx(double dt)
    {
        if (bubbleText != null)
        {
            bubbleAge += dt;
            if (bubbleAge >= bubbleLife) bubbleText = null;
        }
        for (int i = fxs.Count - 1; i >= 0; i--)
        {
            Fx f = fxs[i];
            f.Age += dt;
            if (f.Age >= f.Life) { fxs.RemoveAt(i); continue; }
            f.Y += f.Vy * dt;
            f.X += f.Vx * dt;
            f.Vy *= (1 - dt * 0.85);
        }
    }

    // Clears only floating symbols so typing never wipes an active speech bubble.
    public void ClearParticles() { fxs.Clear(); }
    public void ClearAll() { fxs.Clear(); bubbleText = null; }
    public void ClearFx() { ClearAll(); }

    // Drawn inside mirrored space so FX tracks character side/head accurately.
    public void DrawParticles(Graphics g)
    {
        for (int i = 0; i < fxs.Count; i++)
        {
            Fx f = fxs[i];
            double u = f.Age / f.Life;
            double a = u < 0.12 ? u / 0.12 : (u > 0.55 ? Clamp((1 - u) / 0.45, 0, 1) : 1);
            if (a <= 0.02) continue;
            Font font = GetFxFont(f.Size);
            SolidBrush br = AlphaBrush(f.Col, a);
            g.DrawString(f.Text, font, br, (float)f.X, (float)f.Y, centerFmt);
        }
    }

    // Drawn upright OUTSIDE mirrored transform so Chinese/Japanese text is always readable.
    public void DrawOverlay(Graphics g,int mode,double remain,double total)
    {
        if(mode==0 && bubbleText==null)return;
        var saved=g.Save();
        float scale;
        using(var m=g.Transform){
            scale=m.Elements[0];
            g.ResetTransform();
            g.TranslateTransform((float)Math.Round(m.OffsetX),(float)Math.Round(m.OffsetY));
        }
        g.PixelOffsetMode=PixelOffsetMode.Default;
        int width=(int)Math.Round(W*scale);
        int size=Math.Max(width<165?10:13,(int)Math.Round(17*scale));
        int occupied=0;
        if(mode!=0){
            float factor=size/14f;
            g.ScaleTransform(factor,factor);
            DrawPomodoroBadge(g,mode,remain,total);
            occupied=(int)Math.Ceiling(84*factor);
            g.ScaleTransform(1/factor,1/factor);
        }
        DrawBubble(g,width,size,occupied);
        g.Restore(saved);
    }

    void DrawBubble(Graphics g,int width,int size,int occupied)
    {
        if (bubbleText == null) return;
        double t = bubbleAge / bubbleLife;
        double alpha = t > 0.80 ? Clamp((1 - t) / 0.20, 0, 1) : 1.0;
        if(alpha<=.02)return;
        bool stack=occupied>0 && width-occupied<size*8;
        Font bubbleFont=GetFxFont(size);
        int limit=Math.Max(32,Math.Min(size*16,width-(stack?0:occupied)-22));
        SizeF sz=g.MeasureString(bubbleText,bubbleFont,limit,bubbleFmt);
        double w=Math.Ceiling(sz.Width)+14,h=Math.Ceiling(sz.Height)+6;
        double left=width-w-4,top=3+(stack?Math.Ceiling(size*2.15):0);
        double r=Math.Min(11,h*.45),rr=left+w,b=top+h;
        double tailX=Math.Round(left+w*.39);
        using (GraphicsPath gp = new Geo.PB()
            .M(left + r, top)
            .L(rr - r, top).Q(rr, top, rr, top + r)
            .L(rr, b - r).Q(rr, b, rr - r, b)
            .L(tailX + 7, b).L(tailX - 3, b + 9).L(tailX - 5, b).L(left + r, b)
            .Q(left, b, left, b - r)
            .L(left, top + r).Q(left, top, left + r, top)
            .Close().Done())
        {
            g.FillPath(AlphaBrush(Geo.C(0xFFFDF8u), 0.96 * alpha), gp);
            g.DrawPath(BubblePen(alpha), gp);
            RectangleF tr = new RectangleF((float)left, (float)top, (float)w, (float)h);
            g.DrawString(bubbleText, bubbleFont, AlphaBrush(Outline, alpha), tr, bubbleFmt);
        }
    }

    // Compact upright Pomodoro capsule at top-left (outside mirror transform).
    public void DrawPomodoroBadge(Graphics g, int pomoMode, double remainSec, double totalSec)
    {
        if (pomoMode == 0) return;
        int sec = Math.Max(0, (int)Math.Ceiling(remainSec));
        string txt = (sec / 60).ToString("D2") + ":" + (sec % 60).ToString("D2");
        float frac = totalSec > 1 ? (float)Clamp(remainSec / totalSec, 0, 1) : 1f;

        Font badgeFont=GetFxFont(14);
        float bx = 3f, by = 3f, bw = 78f, bh = 26f;
        using (GraphicsPath gp = Geo.RoundedRect(bx, by, bw, bh, bh * 0.5))
        {
            g.FillPath(badgeBg, gp);
            g.DrawPath(badgePen, gp);
        }

        // Mini tomato (Focus=1) or tea cup dot (Break=2) with circular progress ring
        float cx = bx + 15.5f, cy = by + bh * 0.5f, rr = 8.2f;
        g.DrawEllipse(badgeTrackArc, cx - rr, cy - rr, rr * 2, rr * 2);
        g.DrawArc(pomoMode == 1 ? badgeFocusArc : badgeBreakArc, cx - rr, cy - rr, rr * 2, rr * 2, -90f, 360f * frac);
        if (pomoMode == 1)
        {
            g.FillEllipse(badgeTomato, cx - 4.4f, cy - 3.4f, 8.8f, 7.6f);
            g.FillEllipse(badgeLeaf, cx - 2.0f, cy - 5.6f, 4.0f, 2.8f);
        }
        else
        {
            g.FillEllipse(badgeTea, cx - 4.2f, cy - 3.6f, 8.4f, 7.4f);
        }

        g.DrawString(txt, badgeFont, badgeFg, new RectangleF(bx + 24f, by, bw - 27f, bh), centerFmt);
    }
}
