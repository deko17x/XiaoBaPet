// Win32 layered-window renderer. ModelA07 handles the character geometry and keyboard reach.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

public sealed partial class DeskScene : IDisposable
{
    public bool Side, Square, KeyActive, LateNight;
    bool mirrored;
    public int Theme;       // 0=Classic Blue, 1=Sakura Pink, 2=Cream Pudding
    public int Accessory;   // 0=None(Default), 1=Camera, 2=OfficialSasumata, 3=BlueScarf, 4=Headphones
    public double MousePulse, M, K, B, S, L, R, X, Y, Clock, Scroll, Speed, Age;
    public int Buttons;
    public string ActionName = "";
    public Pose P = new Pose();
    public readonly bool[] Down = new bool[Keys.Drawn.Count];
    public double RasterScale = 1.0;
    public int PomoMode;
    public double PomoRemain, PomoTotal;

    Bitmap boardBmp, lampBmp, mouseDomeBmp;
    double cachedScale = -1, cachedLampScale = -1, cachedMouseScale = -1;
    int cachedLayout = -1, cachedLampSide = -1, cachedPlaneLayout = -1;

    // Color palette (Blue & PinkBlush exact-sampled from user's official 2D ref 小八.png & 3D renders)
    const uint Ink = 0x44211F, Blue = 0x7EA6C7, White = 0xFFFDFC, Edge = 0x365776;
    const uint PinkBlush = 0xFFC3D0, TonguePink = 0xFFA7B6, MouthCavity = 0x7A3038;
    // Official camera
    const uint CamTop = 0xF0F0EC, CamBody = 0x4A4B4D, CamRing = 0xEDEDEA, CamLens = 0x3D3E40, CamStrap = 0x82BED5;
    // Official sasumata
    const uint SasuBlue = 0x6DB6EC;
    // Hachiware matching blue scarf (clean plush blue matching user image #4, with white pom-pom)
    const uint ScarfBlue = 0x85B1D0, ScarfShade = 0x6E9BBA;
    // Hachiware mini desk lamp
    const uint LampBlue = 0x64C5F0, LampBlueHi = 0x92E1FF, LampBlueDark = 0x45A0CC, LampYellow = 0xF5D962;

    static readonly Dictionary<uint, SolidBrush> brushCache = new Dictionary<uint, SolidBrush>();
    static readonly Dictionary<int, SolidBrush> blushCache = new Dictionary<int, SolidBrush>();
    static readonly Dictionary<long, Pen> penCache = new Dictionary<long, Pen>();
    static readonly Dictionary<int, Font> fontCache = new Dictionary<int, Font>();
    static readonly StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

    const uint SleepBlue=0xBEF1FA;
    bool Suited { get { return LateNight; } }
    uint Fur { get { return Suited ? SleepBlue : White; } }

    static readonly GraphicsPath HappyEyePath = new Geo.PB().M(-13, 2).Q(-2, -7.2, 13, 1.5).Done();
    static readonly GraphicsPath SleepEyePath = new Geo.PB().M(-12, 0).Q(0, 7.5, 12, 0).Done();
    static readonly GraphicsPath YawnEyeArcPath = new Geo.PB().M(-12, 0.5).Q(0, -4.5, 12, 2.0).Done();
    // Clean curved white bottom crescent smile arc (matching 小八.jpg & 小八.png!)
    static readonly GraphicsPath EyeCrescentPath = new Geo.PB().M(-6.2, 5.2).Q(0, 9.0, 6.2, 5.2).Done();
    static readonly GraphicsPath SparkleStarPath = new Geo.PB()
        .M(0, -6).L(1.6, -1.6).L(6, 0).L(1.6, 1.6).L(0, 6).L(-1.6, 1.6).L(-6, 0).L(-1.6, -1.6).Close().Done();
    static readonly GraphicsPath OmegaMouthPath = new Geo.PB()
        .M(-14.5, 154).C(-11, 162, -0.5, 161, 0, 151).C(0.5, 161, 11, 162, 14.5, 154).Done();
    static readonly GraphicsPath PinchedOmegaPath = new Geo.PB()
        .M(-11.5, 154).C(-8.2, 160, 0, 159, 0, 151.5).C(0, 159, 8.2, 160, 11.5, 154).Done();
    static readonly GraphicsPath TonguePath = new Geo.PB().M(-9, 0).C(-10, 22, 10, 22, 9, 0).Close().Done();
    static readonly GraphicsPath MouseBtnPath = new Geo.PB()
        .M(1, 1).Q(13, -2, 27, 1).Q(31, 19, 24, 33).Q(20, 38, 12, 30).L(1, 30).Close().Done();
    static readonly GraphicsPath MouseTriPath = new Geo.PB().M(15, 28).L(22, 24).L(22, 32).Close().Done();
    static readonly GraphicsPath MouseGlossPath = new Geo.PB().M(-20, -20).Q(-18, -29, -11, -31).Done();
    // Open U-shaped sweat mark matching user's startled reference images
    static readonly GraphicsPath USweatPath = new Geo.PB().M(-3.6, -4).C(-4.2, 4.5, 4.2, 4.5, 3.6, -4).Done();
    static readonly GraphicsPath TearPoolLeft = new Geo.PB()
        .M(-10.5, 4.5).Q(-5, 10.5, 0, 9.2).Q(5.5, 10.5, 10.5, 4.5)
        .C(8.5, 12.2, -8.5, 12.2, -10.5, 4.5).Close().Done();

    static readonly Brush MouseShadowBrush = new SolidBrush(Geo.C(0x3E719A, 0.30));
    static readonly Brush KbdShadowBrush = new SolidBrush(Geo.C(0x477BA7, 0.28));
    static readonly Brush SnotBrush = new SolidBrush(Geo.C(0xD8F1FF, 0.80));
    static readonly Brush TearPoolBrush = new SolidBrush(Geo.C(0xB8E4FF, 0.78));
    static readonly Brush TearStreakBrush = new SolidBrush(Geo.C(0xC2EAFF, 0.62));
    static readonly Brush TearGlintBrush = new SolidBrush(Geo.C(0xFFFFFF, 0.88));

    static SolidBrush Br(uint rgb)
    {
        SolidBrush b;
        if (!brushCache.TryGetValue(rgb, out b)) { b = new SolidBrush(Geo.C(rgb)); brushCache[rgb] = b; }
        return b;
    }

    static SolidBrush BlushBr(double alpha)
    {
        int aq = (int)Math.Round(Clamp(alpha) * 16);
        SolidBrush b;
        if (!blushCache.TryGetValue(aq, out b)) { b = new SolidBrush(Geo.C(PinkBlush, aq / 16.0)); blushCache[aq] = b; }
        return b;
    }

    static Pen Pn(uint rgb, double width, LineCap startCap, LineCap endCap)
    {
        if (rgb == 0 || width <= 0) return null;
        int wq = (int)Math.Round(width * 20);
        long key = ((long)rgb << 24) | ((long)(wq & 0xFFFF) << 4) | (startCap == LineCap.Flat ? 1L : 0L) | (endCap == LineCap.Flat ? 2L : 0L);
        Pen p;
        if (!penCache.TryGetValue(key, out p))
        {
            p = new Pen(Geo.C(rgb), wq / 20f) { StartCap = startCap, EndCap = endCap, LineJoin = LineJoin.Round };
            penCache[key] = p;
        }
        return p;
    }
    static Pen Pn(uint rgb, double width) { return Pn(rgb, width, LineCap.Round, LineCap.Round); }

    static Font Fn(double size)
    {
        int sq = (int)Math.Round(size * 2);
        int k = sq;
        Font f;
        if (!fontCache.TryGetValue(k, out f))
        {
            f = new Font(Character.FontName, Math.Max(4f, sq / 2f), FontStyle.Bold, GraphicsUnit.Pixel);
            fontCache[k] = f;
        }
        return f;
    }

    static void FillEllipse(Graphics g, uint col, double cx, double cy, double rx, double ry)
    {
        g.FillEllipse(Br(col), (float)(cx - rx), (float)(cy - ry), (float)(rx * 2), (float)(ry * 2));
    }
    static void FillEllipse(Graphics g, Brush br, double cx, double cy, double rx, double ry)
    {
        g.FillEllipse(br, (float)(cx - rx), (float)(cy - ry), (float)(rx * 2), (float)(ry * 2));
    }
    static void DrawEllipse(Graphics g, uint col, double lw, double cx, double cy, double rx, double ry)
    {
        g.DrawEllipse(Pn(col, lw), (float)(cx - rx), (float)(cy - ry), (float)(rx * 2), (float)(ry * 2));
    }
    static void Box(Graphics g, double x, double y, double w, double h, double r, Brush fill, uint edge, double lw)
    {
        using (GraphicsPath gp = Geo.RoundedRect(x, y, w, h, r))
        {
            if (fill != null) g.FillPath(fill, gp);
            if (edge != 0 && lw > 0) g.DrawPath(Pn(edge, lw), gp);
        }
    }
    static void Line(Graphics g, double x1, double y1, double x2, double y2, uint col, double lw)
    {
        g.DrawLine(Pn(col, lw), (float)x1, (float)y1, (float)x2, (float)y2);
    }
    static void DrawText(Graphics g, string s, double cx, double cy, double size, uint col)
    {
        g.DrawString(s, Fn(size), Br(col), (float)cx, (float)cy, centerFmt);
    }

    static double Mix(double x, double y, double t) { return x + (y - x) * t; }
    static double Clamp(double x) { return x < 0 ? 0 : (x > 1 ? 1 : x); }

    double xx, yy, dx, tilt, ox, oy, kx, ky, r, hx, hy, turn, fx, m, k, b, s, t, mx, my;
    double act;
    Matrix planeMat;

    void LayoutDesk()
    {
        xx=Side?.86:.985; yy=Square?.67:.59;
        dx=Side?.49:0; tilt=Side?-.16:0;
        ox=Side?186:220; oy=Square?(Side?264:275):(Side?274:286);
        kx=13; ky=Square?68:70; r=.685;
        mx=-155+X*12; my=(Square?58:48)+Y*12;
        int plId = (Side ? 1 : 0) + (Square ? 2 : 0);
        if (planeMat == null || cachedPlaneLayout != plId)
        {
            if (planeMat != null) planeMat.Dispose();
            planeMat = new Matrix((float)xx, (float)tilt, (float)dx, (float)yy, (float)ox, (float)oy);
            cachedPlaneLayout = plId;
        }
    }

    public KeyDef Hit(PointF pt)
    {
        LayoutDesk();
        using (Matrix inv = planeMat.Clone())
        {
            inv.Invert();
            PointF[] arr = { pt };
            inv.TransformPoints(arr);
            double x = 220 - (arr[0].X - kx) / r, y = 226 - (arr[0].Y - ky) / r;
            foreach (var key in Keys.Drawn) if (key.Drawn >= 0 && x >= key.X && x <= key.X + key.W && y >= key.Y && y < key.Y + key.H) return key;
        }
        return null;
    }

    void Tile(Graphics g, KeyDef key, bool hot)
    {
        double x = key.X - 220, y = key.Y - 226, a = key.W, z = y + (hot ? 2 : 0);
        bool rose = key.Vk == 27 || key.Vk == 13 || key.Vk == 32, pale = key.Label.Length == 1;
        uint topCol = hot ? 0xF74B7Eu : (rose ? 0xFFB8CDu : (pale ? 0xFFFDF8u : 0xB8E2FFu));
        uint sideCol = hot ? 0xB93860u : (rose ? 0xDC839Eu : (pale ? 0xA3C2DEu : 0x699ACAu));
        if (Theme == 1 && !hot && !rose) { topCol = pale ? 0xFFF9FBu : 0xFFD4E2u; sideCol = pale ? 0xE2AFC0u : 0xDC8AA8u; }
        else if (Theme == 2 && !hot && !rose) { topCol = pale ? 0xFFFDF5u : 0xFFE6B3u; sideCol = pale ? 0xE0C99Au : 0xD9B46Fu; }

        Box(g,x,y,a,key.H+1,3,Br(sideCol),Edge,0.85);
        Box(g,x,z,a,key.H-2,3,Br(topCol),Edge,0.75);
        var labelState=g.Save();
        g.TranslateTransform((float)(x+a/2),(float)(z+key.H/2-1));
        if(mirrored) g.ScaleTransform(-1,1);
        Legend(g,key.Label,a,hot);
        g.Restore(labelState);
    }

    int outputW,outputH,boardTop;
    public void SetOutputSize(int w,int h)
    {
        if(w==outputW && h==outputH)return;
        outputW=w; outputH=h; cachedLayout=-1;
    }

    void EnsureBoardCache()
    {
        double sc = Math.Max(1.75, Math.Min(3.5, RasterScale));
        int id = (Side ? 1 : 0) + (Square ? 2 : 0) + (mirrored ? 4 : 0) + (Theme << 3);
        if (boardBmp != null && cachedLayout == id && Math.Abs(cachedScale - sc) < 0.02) return;

        if (boardBmp != null) { boardBmp.Dispose(); boardBmp = null; }
        cachedLayout = id; cachedScale = sc;

        int bw = (int)Math.Ceiling(440 * sc);
        int bh = (int)Math.Ceiling(240 * sc);
        boardBmp = new Bitmap(bw, bh, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);

        uint dTopA = Theme == 1 ? 0xFFEAF2u : (Theme == 2 ? 0xFFF8DCu : 0xE3F6FFu);
        uint dTopB = Theme == 1 ? 0xF7C1D4u : (Theme == 2 ? 0xFFE1A8u : 0xA6D6F3u);
        uint dSideA = Theme == 1 ? 0xEA9EB8u : (Theme == 2 ? 0xF2C779u : 0x86C5EAu);
        uint dSideB = Theme == 1 ? 0xCC7B98u : (Theme == 2 ? 0xD9A452u : 0x609AC9u);
        uint dRim = Theme == 1 ? 0xFFF7FAu : (Theme == 2 ? 0xFFFDF5u : 0xF1FBFFu);
        uint kTopA = Theme == 1 ? 0xFFD9E6u : (Theme == 2 ? 0xFFF1CCu : 0xB1D0E8u);
        uint kTopB = Theme == 1 ? 0xFFF5F8u : (Theme == 2 ? 0xFFFDF2u : 0xF2FCFFu);
        uint kSideA = Theme == 1 ? 0xD18FA7u : (Theme == 2 ? 0xC9A462u : 0x507DA3u);
        uint kSideB = Theme == 1 ? 0xEAB3C6u : (Theme == 2 ? 0xE6C98Au : 0x96B9DAu);

        using (Graphics g = Graphics.FromImage(boardBmp))
        {
            g.Clear(Color.Transparent);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            g.ScaleTransform((float)sc, (float)sc);
            g.TranslateTransform(0, -150);
            g.MultiplyTransform(planeMat);

            for (int i = 10; i >= 0; i -= 10)
            {
                RectangleF rect = Square ? new RectangleF(-193, 2 + i, 386, 134) : new RectangleF(-211, -22 + i, 422, 180);
                using (var br = new LinearGradientBrush(rect, Geo.C(i > 0 ? dSideA : dTopA), Geo.C(i > 0 ? dSideB : dTopB), 90f))
                {
                    if (Square) Box(g, -193, 2 + i, 386, 134, 29, br, Edge, 3.2);
                    else { g.FillEllipse(br, rect); g.DrawEllipse(Pn(Edge, 3.2), rect); }
                }
            }
            if (Square) Box(g, -186, 9, 372, 119, 23, null, dRim, 2);
            else DrawEllipse(g, dRim, 2, 0, 68, 204, 83);

            g.TranslateTransform((float)kx, (float)ky);
            g.ScaleTransform((float)-r, (float)-r);
            {
                Box(g, -208, -79, 416, 147, 23, KbdShadowBrush, 0, 0);
                using (var kbSide = new LinearGradientBrush(new RectangleF(-204, -68, 408, 142), Geo.C(kSideA), Geo.C(kSideB), 90f))
                    Box(g, -204, -68, 408, 142, 19, kbSide, Edge, 3);
                using (var kbTop = new LinearGradientBrush(new RectangleF(-204, -55, 408, 137), Geo.C(kTopA), Geo.C(kTopB), 90f))
                    Box(g, -204, -55, 408, 137, 19, kbTop, Edge, 3);
                Box(g, -198, -49, 396, 126, 14, Br(Theme == 1 ? 0xE6B6C7u : (Theme == 2 ? 0xDEC085u : 0x749CBBu)), 0xF1FCFF, 2);
                for (int i = Down.Length - 1; i >= 0; i--) Tile(g, Keys.Drawn[i], false);
            }
        }
        // Render legends once at high resolution. Keep only the display-sized layer.
        boardTop=0;
        if(outputW>0 && outputW<bw){
            boardTop=outputH*150/390;
            var small=new Bitmap(outputW,outputH-boardTop,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using(var target=Graphics.FromImage(small)){
                target.PixelOffsetMode=PixelOffsetMode.HighQuality;
                target.InterpolationMode=InterpolationMode.HighQualityBicubic;
                target.DrawImage(boardBmp,new RectangleF(0,150f*outputH/390-boardTop,outputW,240f*outputH/390));
            }
            boardBmp.Dispose();
            boardBmp=small;
        }
    }

    void DrawBoardAndMouse(Graphics g)
    {
        EnsureBoardCache();
        if(boardTop>0){
            float top=390f*boardTop/outputH;
            g.DrawImage(boardBmp,new RectangleF(0,top,440,390-top));
        }else g.DrawImage(boardBmp, new RectangleF(0, 150, 440, 240));

        GraphicsState st = g.Save();
        g.MultiplyTransform(planeMat);
        g.TranslateTransform((float)kx, (float)ky);
        g.ScaleTransform((float)-r, (float)-r);
        for (int i = Down.Length - 1; i >= 0; i--) if (Down[i]) Tile(g, Keys.Drawn[i], true);
        g.Restore(st);

        st = g.Save();
        g.MultiplyTransform(planeMat);
        g.TranslateTransform((float)mx, (float)my);
        g.ScaleTransform(.79f,1.1f);
        EnsureMouseDomeCache();
        if(MousePulse>.02){
            double pulse=MousePulse*(.65+.35*Math.Sin(Clock*15));
            DrawEllipse(g,0xFFF9D4,3+2*pulse,0,2,31+3*pulse,39+2*pulse);
        }
        FillEllipse(g, MouseShadowBrush, 3, 5, 32, 38);
        Box(g, -28, -33, 56, 72, 26, Br(0x74A6CCu), Edge, 2.6);
        if (mouseDomeBmp != null) g.DrawImage(mouseDomeBmp, -31f, -46f, 62f, 80f);
        for (int d = -1; d <= 1; d += 2)
        {
            GraphicsState sm = g.Save();
            g.ScaleTransform(d, 1);
            uint btnCol = (Buttons & (d > 0 ? 1 : 2)) != 0 ? 0xFF91A9u : MousePulse>.1 ? 0xFFDF92u : 0xD9EFFFU;
            g.FillPath(Br(btnCol), MouseBtnPath);
            g.DrawPath(Pn(Edge, 2), MouseBtnPath);
            g.FillPath(Br(0xFFB6C9u), MouseTriPath);
            g.Restore(sm);
        }
        Box(g, -5, -2, 10, 21, 5, Br((Buttons & 4) != 0 ? 0xFF91A9u : 0x79B4DAu), Edge, 2);
        for (int i = 3; i <= 15; i += 4) Line(g, -2, i + Scroll, 2, i + Scroll, White, 1.25);
        g.DrawPath(Pn(White, 3.5), MouseGlossPath);
        g.Restore(st);
    }

    void EnsureMouseDomeCache()
    {
        double sc = Math.Max(1.0, Math.Min(2.25, RasterScale));
        if (mouseDomeBmp != null && Math.Abs(cachedMouseScale - sc) < 0.02) return;
        if (mouseDomeBmp != null) { mouseDomeBmp.Dispose(); mouseDomeBmp = null; }
        cachedMouseScale = sc;
        int w = (int)Math.Ceiling(62 * sc), h = (int)Math.Ceiling(80 * sc);
        mouseDomeBmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(mouseDomeBmp))
        {
            g.Clear(Color.Transparent);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform((float)sc, (float)sc);
            g.TranslateTransform(31f, 46f);
            using (GraphicsPath gp = Geo.RoundedRect(-28, -43, 56, 74, 26))
            using (var pgb = new PathGradientBrush(gp))
            {
                pgb.CenterPoint = new PointF(-10, -24);
                pgb.CenterColor = Color.White;
                pgb.SurroundColors = new[] { Geo.C(0x83ADCFu) };
                g.FillPath(pgb, gp);
                g.DrawPath(Pn(Edge, 2.5), gp);
            }
        }
    }

    // 1. Rounded 3D Mini Hachiware Desk Lamp cached to offscreen bitmap
    void DrawDeskLamp(Graphics g)
    {
        if (!LateNight) { if(lampBmp!=null){lampBmp.Dispose();lampBmp=null;} return; }
        double sc = Math.Max(1.0, Math.Min(2.25, RasterScale));
        int sideKey = Side ? 1 : 0;
        if (lampBmp == null || cachedLampSide != sideKey || Math.Abs(cachedLampScale - sc) >= 0.02)
        {
            if (lampBmp != null) { lampBmp.Dispose(); lampBmp = null; }
            cachedLampSide = sideKey; cachedLampScale = sc;
            int w = (int)Math.Ceiling(160 * sc), h = (int)Math.Ceiling(170 * sc);
            lampBmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (Graphics lg = Graphics.FromImage(lampBmp))
            {
                lg.Clear(Color.Transparent);
                lg.SmoothingMode = SmoothingMode.AntiAlias;
                lg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                lg.CompositingQuality = CompositingQuality.HighQuality;
                lg.ScaleTransform((float)sc, (float)sc);
                lg.TranslateTransform(80f, 110f);
                lg.ScaleTransform(1.04f, 1.04f);
                PaintDeskLampVector(lg);
            }
        }
        float lampX=Side?385:55;
        g.DrawImage(lampBmp,lampX-80, (float)Rim(lampX)-144,160,170);
    }

    static void PaintDeskLampVector(Graphics g)
    {
        using (GraphicsPath glow = new GraphicsPath())
        {
            glow.AddEllipse(-76,-104,152,146);
            using (var pgb = new PathGradientBrush(glow))
            {
                pgb.InterpolationColors = new ColorBlend(4) {
                    Colors=new[]{Geo.C(0xFFBE49,0), Geo.C(0xFFD659,.32),Geo.C(0xFFE475,.85),Geo.C(0xFFF3A4,1)},
                    Positions=new[]{0f,.26f,.5f,1f}
                };
                
                g.FillPath(pgb, glow);
            }
        }

        // Rounded 3D trapezoidal sky-blue base with cylindrical gradient shading
        using (GraphicsPath baseShape = new Geo.PB()
            .M(-30, 14).Q(0, 20, 30, 14)
            .L(38, 34).Q(0, 44, -38, 34).Close().Done())
        using (var bg = new LinearGradientBrush(new RectangleF(-38, 12, 76, 34), Geo.C(LampBlueHi), Geo.C(LampBlueDark), 0f))
        {
            ColorBlend cb = new ColorBlend(3);
            cb.Colors = new[] { Geo.C(LampBlueHi), Geo.C(LampBlue), Geo.C(LampBlueDark) };
            cb.Positions = new[] { 0f, 0.42f, 1f };
            bg.InterpolationColors = cb;
            g.FillPath(bg, baseShape);
            g.DrawPath(Pn(Ink, 3.2), baseShape);
        }
        using (GraphicsPath baseTop = new Geo.PB().M(-30, 14).Q(0, 8, 30, 14).Q(0, 20, -30, 14).Close().Done())
        {
            g.FillPath(Br(0x8CDDFDu), baseTop);
            g.DrawPath(Pn(Ink, 2.2), baseTop);
        }

        // Turned curved pedestal column with smooth collar rings
        using (GraphicsPath col = new Geo.PB()
            .M(-10, 15).C(-11, 2, -8, -10, -7, -20)
            .L(7, -20).C(8, -10, 11, 2, 10, 15)
            .Q(0, 18, -10, 15).Close().Done())
        using (var cg = new LinearGradientBrush(new RectangleF(-11, -20, 22, 38), Geo.C(LampBlueHi), Geo.C(LampBlueDark), 0f))
        {
            g.FillPath(cg, col);
            g.DrawPath(Pn(Ink, 2.8), col);
        }
        using (GraphicsPath ring1 = new Geo.PB().M(-9, -2).Q(0, 1, 9, -2).Done())
        using (GraphicsPath ring2 = new Geo.PB().M(-8, 6).Q(0, 9, 8, 6).Done())
        {
            g.DrawPath(Pn(LampBlueDark, 2.0), ring1);
            g.DrawPath(Pn(LampBlueDark, 2.0), ring2);
        }

        // Tiny sitting Hachiware figure on right top of blue base
        GraphicsState mf = g.Save();
        g.TranslateTransform(18, 9);
        FillEllipse(g, White, 0, 2, 10.5, 9.5);
        DrawEllipse(g, Ink, 2.4, 0, 2, 10.5, 9.5);
        using (GraphicsPath miniCap = new Geo.PB()
            .M(-8.5, -2.5).L(-6.8, -9.8).Q(-2, -6.2, 0, -4.5).Q(2, -6.2, 6.8, -9.8).L(8.5, -2.5)
            .Q(0, -1, -8.5, -2.5).Close().Done())
        {
            g.FillPath(Br(Blue), miniCap);
            g.DrawPath(Pn(Ink, 2.0), miniCap);
        }
        FillEllipse(g, Ink, -3.5, 2, 1.5, 1.7);
        FillEllipse(g, Ink, 3.5, 2, 1.5, 1.7);
        FillEllipse(g, PinkBlush, -6.2, 4.2, 2.2, 1.4);
        FillEllipse(g, PinkBlush, 6.2, 4.2, 2.2, 1.4);
        Line(g, -1.8, 4.8, 1.8, 4.8, Ink, 1.2);
        g.Restore(mf);

        // Tiny white push-button switch under left side of shade
        Box(g, -25, -20, 5.5, 10, 2.2, Br(White), Ink, 2.2);

        // Curved 3D conical stained-glass lampshade
        using (GraphicsPath shade = new Geo.PB()
            .M(-26, -68).Q(0, -75, 26, -68)
            .L(41, -19).Q(0, -10, -41, -19).Close().Done())
        {
            g.FillPath(Br(0xFCF8EEu), shade);
            GraphicsState ss = g.Save();
            g.SetClip(shade);
            using (var sg = new LinearGradientBrush(new RectangleF(-42, -75, 84, 66), Geo.C(0xFFE890u), Geo.C(0xFFFECFu), 90f))
                g.FillRectangle(sg, -42, -75, 84, 66);
            FillEllipse(g, White, -28, -50, 12, 7);
            FillEllipse(g, White, 28, -46, 12, 7);
            using (GraphicsPath strip = new Geo.PB().M(-42, -28).Q(0, -21, 42, -28).L(42, -10).L(-42, -10).Close().Done())
                g.FillPath(Br(0xFFC356u), strip);
            using (GraphicsPath l1 = new Geo.PB().M(-20, -72).L(-28, -14).Done())
            using (GraphicsPath l2 = new Geo.PB().M(20, -72).L(28, -14).Done())
            using (GraphicsPath bLine = new Geo.PB().M(-42, -27).Q(0, -19, 42, -27).Done())
            {
                g.DrawPath(Pn(0x7DA0BAu, 1.3), l1);
                g.DrawPath(Pn(0x7DA0BAu, 1.3), l2);
                g.DrawPath(Pn(Ink, 1.6), bLine);
            }
            FillEllipse(g, 0xE6F7FFu, 0, -44, 18.5, 17.5);
            DrawEllipse(g, LampYellow, 4.0, 0, -44, 18.5, 17.5);
            DrawEllipse(g, Ink, 1.8, 0, -44, 20.2, 19.2);
            FillEllipse(g, White, 0, -43, 10.5, 9.5);
            DrawEllipse(g, Ink, 1.6, 0, -43, 10.5, 9.5);
            using (GraphicsPath eCap = new Geo.PB().M(-8.2, -47).L(-6.2, -53.5).Q(0, -48, 6.2, -53.5).L(8.2, -47).Close().Done())
            { g.FillPath(Br(Blue), eCap); g.DrawPath(Pn(Ink, 1.3), eCap); }
            FillEllipse(g, Ink, -3.2, -42.5, 1.4, 1.5);
            FillEllipse(g, Ink, 3.2, -42.5, 1.4, 1.5);
            FillEllipse(g, PinkBlush, -5.5, -40.5, 1.8, 1.2);
            FillEllipse(g, PinkBlush, 5.5, -40.5, 1.8, 1.2);
            g.Restore(ss);
            g.DrawPath(Pn(Ink, 3.2), shade);
        }
    }

    static void AddBarb(GraphicsPath path,double bx,double by,double tx,double ty,double bw)
    {
        double dx=tx-bx, dy=ty-by, length=Math.Sqrt(dx*dx+dy*dy);
        double nx=-dy/length*bw, ny=dx/length*bw;
        path.StartFigure();
        path.AddLine((float)(bx+nx),(float)(by+ny),(float)tx,(float)ty);
        path.AddLine((float)tx,(float)ty,(float)(bx-nx),(float)(by-ny));
        path.CloseFigure();
    }
    static GraphicsPath MakeBarbs()
    {
        var path=new GraphicsPath();
        for (int side = -1; side <= 1; side += 2)
        {
            AddBarb(path, side * 29, -46, side * 41, -40, 5.2);
            AddBarb(path, side * 27, -64, side * 39, -59, 5.0);
            AddBarb(path, side * 28, -82, side * 39, -78, 4.6);
            AddBarb(path, side * 22, -48, side * 12, -43, 4.6);
            AddBarb(path, side * 20, -64, side * 10, -60, 4.4);
            AddBarb(path, side * 21, -80, side * 12, -77, 4.2);
        }

        return path;
    }
    static readonly GraphicsPath Barbs=MakeBarbs();
    static readonly GraphicsPath ForkPath=new Geo.PB()
            .M(-32, -104).C(-20, -90, -20, -76, -26, -60)
            .C(-32, -42, -18, -26, 0, -26)
            .C(18, -26, 32, -42, 26, -60)
            .C(20, -76, 20, -90, 32, -104).Done();

    void DrawSasumataBehind(Graphics g)
    {
        if (Accessory != 2) return;
        GraphicsState st = g.Save();
        g.TranslateTransform(Side ? 358 : 380, Side ? 128 : 166);
        g.RotateTransform(9f);
        g.ScaleTransform(.85f,.85f);

        Line(g, 0, 116, 0, -24, Ink, 15.0);
        Line(g, 0, 116, 0, -24, SasuBlue, 8.2);
        Line(g, 0, 116, 0, 56, Ink, 15.2);
        Line(g, 0, 116, 0, 56, White, 8.4);

        g.FillPath(Br(White),Barbs);
        g.DrawPath(Pn(Ink,2.8),Barbs);
        g.DrawPath(Pn(Ink,15),ForkPath);
        g.DrawPath(Pn(SasuBlue,8.2),ForkPath);
        g.Restore(st);
    }

    // 3. Hachiware blue scarf (1:1 replica of user image #4 proportions + white pom-pom + clean plush blue!)
    void DrawHachiwareScarf(Graphics g)
    {
        if (Accessory != 3) return;

        using (GraphicsPath tail = new Geo.PB()
            .M(6, 207).L(38, 204).C(40, 212, 37, 218, 33, 223)
            .Q(22, 226, 12, 223).C(8, 218, 6, 212, 6, 207).Close().Done())
        {
            g.FillPath(Br(ScarfBlue), tail);
            g.DrawPath(Pn(Ink, 4.6), tail);
        }

        using (GraphicsPath band = new Geo.PB()
            .M(-98, 182).Q(-106, 188, -101, 197).Q(-106, 204, -95, 207)
            .Q(0, 224, 95, 207).Q(106, 204, 101, 197).Q(106, 188, 98, 182)
            .Q(0, 199, -98, 182).Close().Done())
        {
            g.FillPath(Br(ScarfBlue), band);
            using (GraphicsPath shade = new Geo.PB().M(-94, 202).Q(0, 218, 94, 202).Done())
                g.DrawPath(Pn(ScarfShade, 3.0), shade);
            g.DrawPath(Pn(Ink, 4.8), band);
        }

        // Iconic plump round WHITE POM-POM hanging clearly between the paws (1:1 user image #4!)
        FillEllipse(g, White, 22, 226, 12.2, 11.7);
        DrawEllipse(g, Ink, 4.4, 22, 226, 12.2, 11.7);
    }

    // 4. Complete Official Hachiware Retro Camera (1:1 from user's final 2 images!)
    void DrawOfficialCamera(Graphics g, double w, double h, bool showFlashTwinkle)
    {
        double hw = w / 2, hh = h / 2;
        double capH = h * 0.25;
        double r = Math.Min(8, h * 0.16);

        // Shutter button on top-left
        Box(g, -hw + w * 0.11, -hh - h * 0.15, w * 0.19, h * 0.19, 2.5, Br(CamTop), Ink, 3.0);

        // Main charcoal body + off-white top cap
        using (GraphicsPath body = Geo.RoundedRect(-hw, -hh, w, h, r))
        {
            g.FillPath(Br(CamBody), body);
            GraphicsState st = g.Save();
            g.SetClip(body);
            g.FillRectangle(Br(CamTop), (float)-hw - 2, (float)-hh - 2, (float)w + 4, (float)capH + 2);
            Line(g, -hw, -hh + capH, hw, -hh + capH, Ink, 2.8);
            // Left vertical panel accent line (exact detail from user's Image 11!)
            Line(g, -hw + w * 0.18, -hh + capH + h * 0.11, -hw + w * 0.18, hh - h * 0.11, Ink, 2.2);
            g.Restore(st);
            g.DrawPath(Pn(Ink, 3.6), body);
        }

        // Top-right small square viewfinder window on off-white cap
        Box(g, hw - w * 0.24, -hh + h * 0.05, w * 0.13, capH * 0.62, 1.5, Br(CamLens), Ink, 1.8);

        // Mid-left small white square + tiny white circular dot underneath
        double vy = -hh + capH + (h - capH) * 0.22;
        Box(g, -hw + w * 0.27, vy, w * 0.10, w * 0.09, 1.5, Br(CamLens), CamRing, 1.8);
        FillEllipse(g, CamTop, -hw + w * 0.32, vy + w * 0.18, w * 0.028, w * 0.028);

        // Right-of-center silver-ring lens
        double lx = hw * 0.20;
        double ly = -hh + capH + (h - capH) * 0.50;
        double lr = (h - capH) * 0.38;
        FillEllipse(g, CamRing, lx, ly, lr, lr);
        DrawEllipse(g, Ink, 2.6, lx, ly, lr, lr);
        FillEllipse(g, CamLens, lx, ly, lr * 0.64, lr * 0.64);
        DrawEllipse(g, Ink, 2.0, lx, ly, lr * 0.64, lr * 0.64);
        FillEllipse(g, White, lx - lr * 0.24, ly - lr * 0.24, lr * 0.16, lr * 0.16);

        // Tiny horizontal white dash to the right of lens
        Line(g, hw - w * 0.14, ly - lr * 0.35, hw - w * 0.08, ly - lr * 0.35, CamRing, 2.0);

        // Gentle brief twinkle on the tiny flash window (NO giant white circle!)
        if (showFlashTwinkle && P.Flash > 0.06)
        {
            double fxPos = hw - w * 0.175, fyPos = -hh + h * 0.13;
            double fa = Math.Min(0.62, P.Flash * 0.70);
            using (GraphicsPath glow = new GraphicsPath())
            {
                glow.AddEllipse((float)(fxPos - 14), (float)(fyPos - 14), 28, 28);
                using (var pgb = new PathGradientBrush(glow))
                {
                    pgb.CenterColor = Geo.C(0xFFF9D8u, fa);
                    pgb.SurroundColors = new[] { Geo.C(0xFFF9D8u, 0.0) };
                    g.FillPath(pgb, glow);
                }
            }
            GraphicsState sf = g.Save();
            g.TranslateTransform((float)fxPos, (float)fyPos);
            float ss = (float)(0.75 + P.Flash * 0.90);
            g.ScaleTransform(ss, ss);
            using (var sBr = new SolidBrush(Geo.C(0xFFFBE0u, Math.Min(1.0, P.Flash))))
                g.FillPath(sBr, SparkleStarPath);
            g.Restore(sf);
        }
    }

    static GraphicsPath StrapPath(double span){
        return new Geo.PB().M(43,-3).C(66,-5,71,-34,span,-27)
            .Q(span+4,-23,span-1,-13).C(77,-15,73,6,43,5).Close().Done();
    }
    static readonly GraphicsPath StrapUp=StrapPath(104), StrapDown=StrapPath(116), StrapSide=StrapPath(129);
    public double CameraHold;
    void DrawCamera(Graphics g,double grip,double scale,bool photo)
    {
        var st=g.Save();
        double x=torsoX+(Side?6:0), y=centre-6-(Side?4:6)*grip+1.3*Math.Sin(Clock*3)-P.CameraAngle;
        g.TranslateTransform((float)x,(float)y);
        if(Side)scale*=.86;
        g.RotateTransform((float)(turn*22+P.CameraAngle*.35));
        g.ScaleTransform((float)scale,(float)scale);
        for(int d=-1;d<=1;d+=2){
            var side=g.Save();
            g.ScaleTransform(d,1);
            var strap=grip>.25?StrapUp:Side?StrapSide:StrapDown;
            g.FillPath(Br(CamStrap),strap);g.DrawPath(Pn(Ink,4.6),strap);
            g.Restore(side);
        }
        DrawOfficialCamera(g,94,55,photo);
        if(grip>.25){
            for(int d=-1;d<=1;d+=2){
                var side=g.Save();g.ScaleTransform(d,1);
                double end=Mix(73,45,grip),drop=Mix(29,4,grip);
                using(var paw=new Geo.PB().M(103,-13).C(104,16,81,drop+19,end+10,drop+13)
                    .C(end-5,drop+10,end-5,drop-6,end+6,drop-6)
                    .Q(end+17,drop-3,70,-1).Q(86,-16,103,-13).Close().Done()){
                    g.FillPath(Br(Fur),paw);g.DrawPath(Pn(Ink,4.8),paw);
                }
                Line(g,69,-1,75,-4,Ink,3.5);
                g.Restore(side);
            }
        }
        g.Restore(st);
    }

    double Pulse(double lo, double hi) { return Clamp((Age - lo) * 7) * Clamp((hi - Age) * 7); }
    double Hop(double at, double duration) { return Math.Sin(Math.PI * Clamp((Age - at) / duration)); }

    void Cat(Graphics g)
    {
        string a = ActionName;
        bool blep = a == "blep";
        bool pet = a == "pet", smile = a == "smile", tear = a == "tear", yawn = a == "yawn";


        double wave = Math.Sin(Age * 7);
        double duration=pet?1.32:blep?1.44:tear?1.84:yawn?1.76:a=="think"?1.68:1.8;
        act=a==""?0:Pulse(0,duration);
        m = M * (1 - act); k = K * (1 - act); b = B * (1 - act); s = Math.Min(b, S); t = b - s;

        double z=depth*(1-act);
        centre=Rim(Side?185:220);
        double home=Side?185:220;
        double offset=Limit(lean*(1-act)-43*m,Side?23:45);
        torsoX=home+.89*offset;
        hx=home+offset;
        double rise=(Suited?55:33)*z*Unit;
        double bob=K*5.52+(1-K)*Math.Sin(Clock*3)*.92+P.BodyY*.5-rise+Rebound;
        turn=rotation*(1-act)*Math.PI/180 + P.BodyRot*.005 - .11*t - .06*m;
        if(Side)turn-=.095;
        turn+=a=="think"?.17*Pulse(.26,1.68):pet?.08*wave*act:blep?.09*act:smile?.06*wave*act:yawn?.085*P.Yawn:0;
        if(Accessory==1 || Accessory==3 || a=="photo")bob-=15;
        double origin=Math.Max(-7+Math.Abs(turn)*45,centre-570*Unit+bob+10*t+19*s);
        hy=origin+20;
        fx=(Side?12:0)+P.FaceX*.48;
        Chest(g,z);
        GraphicsState stBody=g.Save();
        g.TranslateTransform((float)hx,(float)(origin+460*Unit));
        g.RotateTransform((float)(turn*180/Math.PI));
        g.ScaleTransform((float)(Unit*(1+.5*(P.BodySX-1))),(float)(Unit*(1+.5*(P.BodySY-1))));
        g.TranslateTransform(-450,-460);
        double earL=P.EarL+P.EarLagL-(pet?.95*act:0);
        double earR=P.EarR+P.EarLagR-(pet?.90*act:0);
        double lift=Math.Max(0, Math.Min(40,(origin+12-Math.Abs(turn)*60)*2));
        Head(g,z,Math.Max(-lift,-earL*32),Math.Max(-lift,-earR*32)+(tear?26*act:0));
        g.TranslateTransform(450,388);
        g.ScaleTransform(2.6f,2.6f);
        g.TranslateTransform(0,-132);

        DrawHachiwareScarf(g);
        GraphicsState stFace=g.Save();
        g.TranslateTransform((float)(fx+Limit(offset*.08,5)),(float)(z*2.7+P.FaceY*.35));
        if(Suited){g.TranslateTransform(0,139);g.ScaleTransform(.875f,.92f);g.TranslateTransform(0,-137.5f);}
        double blushScale = 1.0 + 0.14 * Math.Max(0, P.Blush - 1);
        double blushAlpha = Clamp(0.55 + 0.45 * Math.Min(1.5, P.Blush));
        for (int d = -1; d <= 1; d += 2)
        {
            double x = d * 38.0;
            bool far = Side && d == 1;

            GraphicsState stBl = g.Save();
            g.TranslateTransform((float)(far ? 64 : d * 71), 160);
            g.RotateTransform((float)(d * 4.58));
            g.ScaleTransform((float)((far ? 0.78 : 1) * blushScale), (float)blushScale);
            FillEllipse(g, BlushBr(blushAlpha), 0, 0, 26, 19.2);
            for (double i = -1.5; i <= 1.5; i++)
                Line(g, i * 7.8 + 1.8, -5.2, i * 7.8 - 2.2, 5.2, Ink, 4.1);
            g.Restore(stBl);

            // Expressive eyebrows (authentic cute round dots at rest matching 小八.jpg & 小八.png!)
            if (tear && act > 0.15)
            {
                Line(g, x - d * 3.5, 107, x + d * 4.0, 109.5, Ink, 3.2);
            }
            else if (yawn && act > 0.15)
            {
                FillEllipse(g, Ink, x, 105, 2.4, 2.4);
            }
            else if (Math.Abs(P.BrowTilt) < 0.15 && a != "think" && P.Turbo < 0.35)
            {
                Line(g,x-1.8,98-d*.6,x+1.8,98+d*.6,Ink,4.6);
            }
            else
            {
                double browLift = P.BrowRaise * 5.5;
                double browTilt = a == "think" ? d * act * 4.5 : P.BrowTilt * d * 3.0;
                double browY = 103 - browLift;
                Line(g, x - 2.8 * P.BrowLen, browY - browTilt * 0.3, x + 2.8 * P.BrowLen, browY + browTilt * 0.5, Ink, 3.6);
            }

            // Eyes (larger, rounder, crisp white bottom crescent smile arc matching 小八.jpg & 小八.png!)
            double gx = X * 3.0 + P.LookX * 3.4;
            double gy = Y * 2.4 + P.LookY * 2.8;
            GraphicsState stEye = g.Save();
            g.TranslateTransform((float)(x + gx*.45), (float)(132 + gy*.55));

            bool winkRight = (a == "photo" && d == 1 && Pulse(0.22, 1.44) > 0.45);
            bool happyEye = (smile || pet ) && act > 0.25 || P.RubHeat > 0.30 || (blep && Pulse(0.55, 1.29) > 0.55) || winkRight;
            bool tearEye = (tear && act > 0.12) || P.EyeKind == Character.EyeTear;

            bool yawnEye = yawn && act > 0.15;
            bool sparkleEye = (P.Sparkle > 0.3 || P.EyeKind == Character.EyeSparkle) && !happyEye && !tearEye;

            if(yawnEye)
            {
                using(var lid=new Geo.PB().M(-13,-1).Q(0,8*P.Yawn,13,-1).Done())
                    g.DrawPath(Pn(Ink,4.5),lid);
                if(d>0 && P.Yawn>.55){
                    FillEllipse(g,0xB8E4FA,13,5,3.1,4);
                    DrawEllipse(g,Ink,1.3,13,5,3.1,4);
                }
            }
            else if (happyEye)
            {
                g.DrawPath(Pn(Ink, 5.2), HappyEyePath);
            }
            else if (s > 0.65)
            {
                g.DrawPath(Pn(Ink, 4.8), SleepEyePath);
            }
            else if (tearEye)
            {
                g.ScaleTransform(1f, 0.94f);
                FillEllipse(g, Ink, 0, 0, 15.6, 15.2);
                FillEllipse(g, White, 0.2, -3.8, 7.0, 5.8);
                g.DrawPath(Pn(White, 2.4), EyeCrescentPath);
                g.FillPath(TearPoolBrush, TearPoolLeft);
                using (GraphicsPath streak = new Geo.PB()
                    .M(d * 6.5, 11).C(d * 8.5, 18, d * 10.5, 23, d * 7.5, 27)
                    .C(d * 3.5, 28, d * 2.5, 22, d * 4.5, 11).Close().Done())
                {
                    g.FillPath(TearStreakBrush, streak);
                    FillEllipse(g, TearGlintBrush, d * 6.2, 17.5, 1.5, 2.3);
                }
            }
            else
            {
                double drowsySquint = P.Drowsy * 0.45;
                
                double eyeSY = Math.Max(0.10, (1 - s - drowsySquint) * P.Blink);
                g.ScaleTransform(1f, (float)eyeSY);
                FillEllipse(g, Ink, 0, 0, 16.0, 15.8);
                FillEllipse(g, White, 0.2 + X * 1.1 + P.LookX * 1.0, -3.6 + P.LookY * 0.7, 7.3, 6.3);
                if (sparkleEye)
                {
                    GraphicsState stSp = g.Save();
                    g.TranslateTransform(0, 5.2f);
                    float sp = (float)(0.86 + Math.Sin(Clock * 16) * 0.12);
                    g.ScaleTransform(sp, sp);
                    g.FillPath(Br(0xFFF6C2u), SparkleStarPath);
                    g.Restore(stSp);
                }
                else
                {
                    g.DrawPath(Pn(White, 2.6), EyeCrescentPath);
                }
            }
            g.Restore(stEye);
        }

        double tongue = blep ? Pulse(0.16,1.33) : 0;
        if (KeyActive) { g.DrawPath(Pn(Ink, 5.6), OmegaMouthPath); using(var chin=new Geo.PB().M(-4,172).Q(0,175,4,172).Done())g.DrawPath(Pn(Ink,4),chin); }
        else if (yawn && act > 0.16)
        {
            // 1:1 from user's image #2: ω upper lip + soft coral-pink oval open mouth (NOT dark cavity!)
            double yw = 6.2 * P.Yawn + 3, yh = 11.8 * P.Yawn + 2;
            using (GraphicsPath cav = new GraphicsPath())
            {
                cav.AddEllipse((float)-yw, 152, (float)(yw * 2), (float)(yh * 1.85));
                g.FillPath(Br(0xF6B4BCu), cav);
                g.DrawPath(Pn(Ink, 4.0), cav);
            }
            g.DrawPath(Pn(Ink, 4.8), PinchedOmegaPath);
            using (GraphicsPath ch = new Geo.PB().M(-5, 154 + yh * 2.0).Q(0, 156 + yh * 2.0, 5, 154 + yh * 2.0).Done())
                g.DrawPath(Pn(Ink, 3.2), ch);
        }
        else if (tear && act > 0.16)
        {
            g.DrawPath(Pn(Ink, 4.8), PinchedOmegaPath);
            Line(g, -4, 164, 4, 164, Ink, 3.2);
        }
        else if (P.Turbo > 0.65 && act == 0)
        {
            Line(g, -8, 155, 8, 155, Ink, 4.2);
        }
        else
        {
            if (tongue > 0.02)
            {
                GraphicsState stT = g.Save();
                g.TranslateTransform(0, 154);
                g.ScaleTransform(1f, (float)tongue);
                g.FillPath(Br(0xFFB8C0u), TonguePath);
                g.DrawPath(Pn(Ink, 4.0), TonguePath);
                Line(g, 0, 1, 0, 6, Ink, 2.8);
                g.Restore(stT);
            }
            else if (P.MouthOpen > 0.18 && act == 0)
            {
                FillEllipse(g, 0xFFB8C0u, 0, 156, 4.5, 3.0 + P.MouthOpen * 4.2);
                DrawEllipse(g, Ink, 3.2, 0, 156, 4.5, 3.0 + P.MouthOpen * 4.2);
            }
            g.DrawPath(Pn(Ink, 5.6), OmegaMouthPath);
            using (GraphicsPath chin = new Geo.PB().M(-5.2, 171 + tongue * 11).Q(0, 175 + tongue * 11, 5.2, 171 + tongue * 11).Done())
                g.DrawPath(Pn(Ink, 3.6), chin);
        }

        if (P.Turbo > 0.15 && act == 0)
        {
            double off = Math.Sin(Clock * 26) * 4;
            Line(g, -104, 178 + off, -110, 162 + off, 0x8BA9C2u, 2.8);
            Line(g, 104, 178 - off, 110, 162 - off, 0x8BA9C2u, 2.8);
        }

        g.Restore(stFace);



        if (s > 0.65)
        {
            double br = 6 + 5.5 * (0.5 + 0.5 * Math.Sin(Clock * 2.2));
            FillEllipse(g, SnotBrush, fx + 18, 156, br, br * 0.92);
            DrawEllipse(g, 0x5B93BAu, 2.0, fx + 18, 156, br, br * 0.92);
            FillEllipse(g, White, fx + 18 - br * 0.3, 156 - br * 0.3, br * 0.22, br * 0.18);
        }

        g.Restore(stBody);
    }

    double Rim(double px)
    {
        double q = 0;
        for (int i = 0; i < 5; i++) { double z = (px - ox - dx * q) / xx; q = Square ? 2 : 68 - 90 * Math.Sqrt(Math.Max(0, 1 - z * z / 44521)); }
        return oy + tilt * (px - ox - dx * q) / xx + yy * q;
    }

    void Paw(Graphics g, int d)
    {
        string a = ActionName;
        

        if((act<.01 || a=="pet" || a=="smile" || a=="yawn" || a=="tear") && b<.05){TypingPaw(g,d);return;}
        bool sl = d < 0;
        double hit = sl ? L : R, hand = sl ? m : 0;
        // Anchor resting shoulders wider on plump torso sides, paw tips curving gently inward (NO stiff vertical legs!)
        double home = hx + d * (Side ? 35 : 40);
        double shoulderHome = hx + d * (Side ? 43 : 50);
        double row = ky - r * ((sl ? P.ArmLY : P.ArmRY) - 226), col = kx - r * ((sl ? P.ArmLX : P.ArmRX) - 220);
        double tx = ox + xx * col + dx * row + d * (1 - hit) * 3, by = oy + tilt * col + yy * row;
        double ty = Mix(Math.Max(Rim(tx + d * 10) + 3, by - 22), by - 13, hit);
        double x = Mix(home, tx, k), y = Mix(Rim(home) + 2, ty, k);
        double sx = Mix(shoulderHome, Math.Max(hx-65,Math.Min(hx+65,tx+d*10)), k), sy = Mix(Rim(shoulderHome) - 6, Rim(sx) - 2, k);
        double cx = sl ? hx - (Side ? 35 : 47) : hx + 48, cy = sl ? hy + (Side ? 184 : 187) : Rim(cx) + 3;
        double nx = hx + (Side ? d * 40 + 10 : d * 45), ny = Rim(nx) + 6, ns = nx + d * (Side ? 19 : 20);
        x += t * (cx - x) + s * (nx - x); y += t * (cy - y) + s * (ny - y);
        sx += t * (cx + (sl ? (Side ? -17 : -14) : 8) - sx) + s * (ns - sx);
        sy += t * ((sl ? Math.Min(cy + (Side ? 28 : 24), Rim(cx - (Side ? 17 : 14)) - 8) : cy - 9) - sy) + s * (Rim(ns) - (Side ? 6 : 7) - sy);

        // Smooth short rounded mouse-holding left paw (ZERO 90-degree L-bend!)
        if (hand > 0.01)
        {
            double mbx = ox + xx * (mx + 2) + dx * (my + 2);
            double mby = oy + tilt * (mx + 2) + yy * (my + 2) - 9 + (Buttons != 0 ? 3 : 0);
            x = Mix(x, mbx, hand);
            y = Mix(y, mby, hand);
            sx = Mix(sx, hx - (Side ? 48 : 58), hand);
            sy = Mix(sy, Rim(sx) - 5, hand);
        }
        if (Side && Square && sl)
            sy = Math.Min(sy, hy + 241);
        if (sl) { double arc = 4 * t * (1 - t); x += arc * 12; sx -= arc * 5; }

        if (act > 0)
        {
            double ax = x, ay = y, nsx = sx, nsy = sy;
            bool overridePaw = true;

            if (a == "pet")
            {
                ax = hx + d * 42; ay = Rim(ax) + 4 - Math.Sin(Age * 8) * 2.5;
                nsx = hx + d * 48; nsy = Rim(nsx) - 6;
            }
            else if (a == "smile")
            {
                ax = hx + d * 56; ay = Rim(ax) + 4 - Math.Abs(Math.Sin(Age * 4.5 + d)) * 3.5;
                nsx = hx + d * 60; nsy = Rim(nsx) - 7;
            }
            else if (a == "tear")
            {
                ax = hx + d * 24; ay = Rim(ax) + 3 + Math.Sin(Clock * 20) * 0.8;
                nsx = hx + d * 38; nsy = Rim(nsx) - 7;
            }
            else if (a == "blep")
            {
                if (sl) { ax = hx - 42; ay = hy + 186; nsx = hx - 54; nsy = Rim(nsx) - 7; }
                else overridePaw = false;
            }
            else if (a == "think")
            {
                if (sl) { ax = hx - 46; ay = hy + 168; nsx = hx - 60; nsy = Rim(nsx) - 8; }
                else overridePaw = false;
            }
            else overridePaw = false;

            if (overridePaw) { sx = Mix(sx, nsx, act); sy = Mix(sy, nsy, act); x = Mix(x, ax, act); y = Mix(y, ay, act); }
        }

        double len = Math.Sqrt((x - sx) * (x - sx) + (y - sy) * (y - sy));
        double maxLen = hand > 0.4 ? 27 : 28 + k * 19;
        if (len > maxLen) { x = sx + (x - sx) * maxLen / len; y = sy + (y - sy) * maxLen / len; }

        double c1x, c1y, c2x, c2y;
        if (hand > 0.4)
        {
            // Gentle smooth outward arc — NO sharp L-shape corner!
            double dxp = x - sx, dyp = y - sy;
            c1x = sx + dxp * 0.35 - 3;
            c1y = sy + dyp * 0.32 + 2;
            c2x = sx + dxp * 0.72 - 2;
            c2y = sy + dyp * 0.72 + 1;
        }
        else
        {
            double rest = sl ? t : 0, f = sl ? Clamp(Math.Min(10 * t, 10 * (1 - t))) : 0;
            c1x = Mix(sx + d * (k + 3 * s + 4 * rest), sx + (x - sx) * 0.35, f);
            c1y = Mix(sy + (y - sy) * 0.55 + 3, sy + (y - sy) * 0.35, f);
            c2x = Mix((x + sx) / 2 + d * rest * 3, sx + (x - sx) * 0.7, f);
            c2y = Mix(y + s * 3 + k, sy + (y - sy) * 0.7, f);
        }

        using (GraphicsPath gp = new Geo.PB().M(sx, sy).C(c1x, c1y, c2x, c2y, x, y).Done())
        {
            double thick = 25.5 + t * 1.4 + (hand > 0.5 && Buttons != 0 ? 1.5 : 0);
            g.DrawPath(Pn(Ink, thick, LineCap.Flat, LineCap.Round), gp);
            g.DrawPath(Pn(Fur, thick - 10.6, LineCap.Round, LineCap.Round), gp);
        }
    }

    public void Render(Graphics g, Character ch, bool mirror)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.CompositingQuality=CompositingQuality.AssumeLinear;

        LayoutDesk();
        mirrored = mirror;

        GraphicsState stMirror = g.Save();
        if (mirror)
        {
            g.TranslateTransform(Character.W, 0);
            g.ScaleTransform(-1f, 1f);
        }

        if(Carried){
            CarriedPose(g,ch.HasBubble);
        }else if(ActionName=="tea" || ActionName=="ramen" || Listening){
            Companion08(g,Listening);
        }else if(ActionName=="celebrate" || ActionName=="stretch"){
            FullPose(g,ActionName=="celebrate",ch.HasBubble);
        }else{
        DrawDeskLamp(g);
        DrawSasumataBehind(g);
        Cat(g);
        DrawBoardAndMouse(g);
        bool photo=ActionName=="photo";
        double grip=photo ? act : CameraHold*(1-act)*(1-b);
        if(Accessory==1 || photo){
            double scale=Accessory==1 ? .76+.24*grip : act;
            if(scale>.01) DrawCamera(g,grip,scale,photo);
        }
        if((Accessory!=1 && !photo) || grip<=.25){
            Paw(g,-1);
            Paw(g,1);
        }

        if (s > 0.65)
        {
            DrawText(g, "z", hx + 120, 90 - Math.Sin(Clock * 2) * 3, 20, Edge);
            DrawText(g, "Z", hx + 138, 72 - Math.Sin(Clock * 2 - 0.6) * 4, 28, Edge);
        }



        }
        // Keep manual full-body poses visible while acknowledging mouse movement.
        if(MousePulse>.05 && (ActionName=="tea" || ActionName=="ramen" ||
            ActionName=="stretch" || ActionName=="celebrate"))
            DrawText(g,"✦",53+X*18,174+Y*45,12+MousePulse*15,0xFFBD50);
        ch.DrawParticles(g);
        g.Restore(stMirror);

        ch.DrawOverlay(g, PomoMode, PomoRemain, PomoTotal);
    }

    public void Dispose()
    {
        if (boardBmp != null) { boardBmp.Dispose(); boardBmp = null; }
        if (lampBmp != null) { lampBmp.Dispose(); lampBmp = null; }
        if (mouseDomeBmp != null) { mouseDomeBmp.Dispose(); mouseDomeBmp = null; }
        if (planeMat != null) { planeMat.Dispose(); planeMat = null; }
    }
}
