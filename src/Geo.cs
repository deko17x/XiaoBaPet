// Pure GDI+ geometry builder, easing curves, damped springs and tiny tween/coroutine helpers.
// Zero WPF dependency for ultra-low memory footprint (~15-25 MB).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

static class Geo
{
    public static Color C(uint rgb)
    {
        return Color.FromArgb(255, (int)((rgb >> 16) & 0xFF), (int)((rgb >> 8) & 0xFF), (int)(rgb & 0xFF));
    }
    public static Color C(uint rgb, double alpha)
    {
        int a = (int)Math.Round(Math.Max(0, Math.Min(1, alpha)) * 255);
        return Color.FromArgb(a, (int)((rgb >> 16) & 0xFF), (int)((rgb >> 8) & 0xFF), (int)(rgb & 0xFF));
    }
    public static Color C(Color c, double alpha)
    {
        int a = (int)Math.Round(Math.Max(0, Math.Min(1, alpha)) * 255);
        return Color.FromArgb(a, c.R, c.G, c.B);
    }

    // GDI+ path builder supporting Move, Line, Cubic Bezier, and exact Quadratic->Cubic Bezier conversion.
    public sealed class PB
    {
        readonly GraphicsPath gp = new GraphicsPath();
        PointF cur;
        bool hasCur;

        public PB M(double x, double y)
        {
            if (hasCur) gp.StartFigure();
            cur = new PointF((float)x, (float)y);
            hasCur = true;
            return this;
        }
        public PB L(double x, double y)
        {
            PointF p = new PointF((float)x, (float)y);
            gp.AddLine(cur, p);
            cur = p;
            return this;
        }
        public PB C(double ax, double ay, double bx, double by, double x, double y)
        {
            PointF c1 = new PointF((float)ax, (float)ay);
            PointF c2 = new PointF((float)bx, (float)by);
            PointF p = new PointF((float)x, (float)y);
            gp.AddBezier(cur, c1, c2, p);
            cur = p;
            return this;
        }
        public PB Q(double qx, double qy, double x, double y)
        {
            double c1x = cur.X + (2.0 / 3.0) * (qx - cur.X);
            double c1y = cur.Y + (2.0 / 3.0) * (qy - cur.Y);
            double c2x = x + (2.0 / 3.0) * (qx - x);
            double c2y = y + (2.0 / 3.0) * (qy - y);
            return C(c1x, c1y, c2x, c2y, x, y);
        }
        public PB Close()
        {
            gp.CloseFigure();
            hasCur = false;
            return this;
        }
        public GraphicsPath Done() { return gp; }
    }

    public static GraphicsPath RoundedRect(double x, double y, double w, double h, double r)
    {
        var gp = new GraphicsPath();
        float fx = (float)x, fy = (float)y, fw = (float)w, fh = (float)h;
        float fr = (float)Math.Max(0.5, Math.Min(r, Math.Min(w, h) * 0.5));
        float d = fr * 2f;
        gp.AddArc(fx, fy, d, d, 180, 90);
        gp.AddArc(fx + fw - d, fy, d, d, 270, 90);
        gp.AddArc(fx + fw - d, fy + fh - d, d, d, 0, 90);
        gp.AddArc(fx, fy + fh - d, d, d, 90, 90);
        gp.CloseFigure();
        return gp;
    }

    public static class Ease
    {
        public static float Linear(float t) { return t; }
        public static float Out(float t) { float u = 1 - t; return 1 - u * u * u; }
        public static float In(float t) { return t * t * t; }
        public static float InOut(float t) { return t < 0.5f ? 4 * t * t * t : 1 - (float)Math.Pow(-2 * t + 2, 3) / 2; }
        public static float OutBack(float t) { float c1 = 1.70158f, c3 = c1 + 1; return 1 + c3 * (float)Math.Pow(t - 1, 3) + c1 * (float)Math.Pow(t - 1, 2); }
        public static float Pulse(float t) { return (float)Math.Sin(t * Math.PI); }
    }
}

public sealed class Spring
{
    public double V;
    public double Vel;
    public Spring(double v) { V = v; }
    public double Step(double target, double stiffness, double damping, double dt)
    {
        double f = (target - V) * stiffness - Vel * damping;
        Vel += f * dt;
        V += Vel * dt;
        return V;
    }
    public void Impulse(double dv) { Vel += dv; }
}

public sealed class Ch { public float V; public Ch(float v) { V = v; } }

public sealed class Tween
{
    public Ch Ch; public float From, To, T, Dur; public Func<float, float> Ease = Geo.Ease.Linear; public bool Done;
    public float Value { get { float u = Dur <= 1e-6f ? 1 : Math.Min(1, T / Dur); return From + (To - From) * Ease(u); } }
}

public sealed class Tweens
{
    readonly Dictionary<Ch, Tween> map = new Dictionary<Ch, Tween>();
    public Tween To(Ch ch, float to, float dur, Func<float, float> ease)
    {
        Tween old; float from = map.TryGetValue(ch, out old) ? old.Value : ch.V;
        var t = new Tween { Ch = ch, From = from, To = to, T = 0, Dur = Math.Max(0, dur), Ease = ease ?? Geo.Ease.Linear };
        map[ch] = t; return t;
    }
    public bool Owns(Tween t) { Tween c; return map.TryGetValue(t.Ch, out c) && c == t; }
    public bool Owns(Ch ch) { Tween c; return map.TryGetValue(ch, out c); }
    public void Kill(Ch ch) { map.Remove(ch); }
    public void Clear() { map.Clear(); }
    public void Step(float dt)
    {
        List<Tween> done = null;
        foreach (Tween t in map.Values) { t.T += dt; t.Ch.V = t.Value; if (t.T >= t.Dur) { t.Done = true; done = done ?? new List<Tween>(); done.Add(t); } }
        if (done != null) foreach (Tween t in done) map.Remove(t.Ch);
    }
}

public sealed class Coro
{
    public IEnumerator<object> E; object cur; float wait; public bool Dead; public string Tag;
    public Coro(IEnumerator<object> e, string tag) { E = e; Tag = tag; Dead = !e.MoveNext(); cur = Dead ? null : e.Current; wait = (cur is float) ? (float)cur : 0; }
    public bool Step(float dt, Tweens tw)
    {
        if (Dead) return false;
        if (cur != null)
        {
            if (cur is float) { wait -= dt; if (wait > 0) return true; }
            else if (cur is Tween) { if (tw.Owns((Tween)cur)) return true; }
            else if (cur is Func<bool>) { if (!((Func<bool>)cur)()) return true; }
        }
        if (E.MoveNext()) { cur = E.Current; wait = (cur is float) ? (float)cur : 0; return true; }
        Dead = true; return false;
    }
}
