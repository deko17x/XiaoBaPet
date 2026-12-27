using System;
using System.Drawing.Drawing2D;
using SkiaSharp;

namespace System.Drawing
{
    internal static class DrawingColor
    {
        public static SKColor ToSkia(Color color) => new SKColor(color.R, color.G, color.B, color.A);

        public static Color Interpolate(Color from, Color to, float factor)
        {
            return Color.FromArgb(
                (int)MathF.Round(from.A + (to.A - from.A) * factor),
                (int)MathF.Round(from.R + (to.R - from.R) * factor),
                (int)MathF.Round(from.G + (to.G - from.G) * factor),
                (int)MathF.Round(from.B + (to.B - from.B) * factor));
        }
    }

    public abstract class Brush : IDisposable
    {
        internal abstract void Configure(SKPaint paint);
        public virtual void Dispose() { }
    }

    public sealed class SolidBrush : Brush
    {
        public SolidBrush(Color color) { Color = color; }
        public Color Color { get; set; }
        internal override void Configure(SKPaint paint) => paint.Color = DrawingColor.ToSkia(Color);
    }

    public static class Brushes
    {
        public static Brush White { get; } = new SolidBrush(Color.White);
        public static Brush AliceBlue { get; } = new SolidBrush(Color.AliceBlue);
        public static Brush Black { get; } = new SolidBrush(Color.Black);
        public static Brush Coral { get; } = new SolidBrush(Color.Coral);
        public static Brush MediumSlateBlue { get; } = new SolidBrush(Color.MediumSlateBlue);
        public static Brush MistyRose { get; } = new SolidBrush(Color.MistyRose);
        public static Brush SeaGreen { get; } = new SolidBrush(Color.SeaGreen);
        public static Brush Tomato { get; } = new SolidBrush(Color.Tomato);
        public static Brush Wheat { get; } = new SolidBrush(Color.Wheat);
    }

    public sealed class Pen : IDisposable
    {
        public Pen(Color color, float width = 1f) { Color = color; Width = width; }
        public Color Color { get; set; }
        public float Width { get; set; }
        public LineCap StartCap { get; set; }
        public LineCap EndCap { get; set; }
        public LineJoin LineJoin { get; set; }
        internal static SKStrokeCap ConvertCap(LineCap cap) => cap switch
        {
            LineCap.Round => SKStrokeCap.Round,
            LineCap.Square => SKStrokeCap.Square,
            _ => SKStrokeCap.Butt
        };
        internal SKStrokeJoin SkiaJoin => LineJoin switch
        {
            LineJoin.Round => SKStrokeJoin.Round,
            LineJoin.Bevel => SKStrokeJoin.Bevel,
            _ => SKStrokeJoin.Miter
        };

        public void Dispose() { }
    }
}

namespace System.Drawing.Drawing2D
{
    public abstract class GradientBrush : Brush
    {
        private SKShader shader;

        protected abstract SKShader MakeShader();

        internal override void Configure(SKPaint paint)
        {
            shader ??= MakeShader();
            paint.Color = SKColors.White;
            paint.Shader = shader;
        }

        protected void InvalidateShader()
        {
            shader?.Dispose();
            shader = null;
        }

        public override void Dispose() => InvalidateShader();
    }

    public sealed class LinearGradientBrush : GradientBrush
    {
        private readonly SKPoint from;
        private readonly SKPoint to;
        private readonly SKColor[] endpoints;
        private ColorBlend interpolationColors;

        public LinearGradientBrush(Point a,Point b,Color c,Color d)
        {
            from=new SKPoint(a.X,a.Y);
            to=new SKPoint(b.X,b.Y);
            endpoints=new[]{DrawingColor.ToSkia(c),DrawingColor.ToSkia(d)};
        }
        public LinearGradientBrush(RectangleF bounds, Color color1, Color color2, float angle)
        {
            SKPoint direction = new SKPoint(MathF.Cos(angle * MathF.PI / 180f), MathF.Sin(angle * MathF.PI / 180f));
            SKPoint center = new SKPoint(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
            float radius = (MathF.Abs(direction.X) * bounds.Width + MathF.Abs(direction.Y) * bounds.Height) / 2;
            from = new SKPoint(center.X - radius * direction.X, center.Y - radius * direction.Y);
            to = new SKPoint(center.X + radius * direction.X, center.Y + radius * direction.Y);
            endpoints = new[] { DrawingColor.ToSkia(color1), DrawingColor.ToSkia(color2) };
        }

        public ColorBlend InterpolationColors
        {
            get => interpolationColors;
            set { interpolationColors = value; InvalidateShader(); }
        }

        protected override SKShader MakeShader()
        {
            SKColor[] colors = interpolationColors == null ? endpoints : Array.ConvertAll(interpolationColors.Colors, DrawingColor.ToSkia);
            return SKShader.CreateLinearGradient(from, to, colors, interpolationColors?.Positions, SKShaderTileMode.Clamp);
        }
    }

    public sealed class PathGradientBrush : GradientBrush
    {
        private readonly SKRect bounds;
        private PointF centerPoint;
        private Color centerColor = Color.White;
        private Color[] surroundColors = new[] { Color.Black };
        private ColorBlend interpolationColors;
        private Blend blend;

        public PathGradientBrush(GraphicsPath path)
        {
            bounds = path.Native.TightBounds;
            centerPoint = new PointF(bounds.MidX, bounds.MidY);
        }

        public PointF CenterPoint
        {
            get => centerPoint;
            set { centerPoint = value; InvalidateShader(); }
        }
        public Color CenterColor
        {
            get => centerColor;
            set { centerColor = value; InvalidateShader(); }
        }
        public Color[] SurroundColors
        {
            get => (Color[])surroundColors.Clone();
            set { surroundColors = (Color[])value.Clone(); InvalidateShader(); }
        }
        public ColorBlend InterpolationColors
        {
            get => interpolationColors;
            set { interpolationColors = value; InvalidateShader(); }
        }
        public Blend Blend
        {
            get => blend;
            set { blend = value; InvalidateShader(); }
        }

        public void SetBlendTriangularShape(float focus, float scale = 1f)
        {
            if (focus < 0 || focus > 1 || scale < 0 || scale > 1) throw new ArgumentOutOfRangeException();
            Blend = focus switch
            {
                0 => new Blend { Positions = new[] { 0f, 1f }, Factors = new[] { scale, 0f } },
                1 => new Blend { Positions = new[] { 0f, 1f }, Factors = new[] { 0f, scale } },
                _ => new Blend { Positions = new[] { 0f, focus, 1f }, Factors = new[] { 0f, scale, 0f } }
            };
        }

        protected override SKShader MakeShader()
        {
            Color surround = surroundColors[0];
            Color[] colors = interpolationColors?.Colors ?? (blend == null
                ? new[] { surround, centerColor }
                : Array.ConvertAll(blend.Factors, factor => DrawingColor.Interpolate(surround, centerColor, factor)));
            float[] positions = interpolationColors?.Positions ?? blend?.Positions ?? new[] { 0f, 1f };
            var skColors = new SKColor[colors.Length];
            var skPositions = new float[positions.Length];
            // GDI+ orders path stops from edge to center. Skia orders them from center to edge.
            for (int i = 0; i < colors.Length; i++)
            {
                int reverse = colors.Length - 1 - i;
                skColors[i] = DrawingColor.ToSkia(colors[reverse]);
                skPositions[i] = 1f - positions[reverse];
            }

            float rx = MathF.Max(bounds.Width / 2, 0.001f);
            float ry = MathF.Max(bounds.Height / 2, 0.001f);
            SKMatrix ellipse = SKMatrix.CreateScaleTranslation(rx, ry, bounds.MidX, bounds.MidY);
            var focalPoint = new SKPoint((centerPoint.X - bounds.MidX) / rx, (centerPoint.Y - bounds.MidY) / ry);
            return focalPoint.X == 0 && focalPoint.Y == 0
                ? SKShader.CreateRadialGradient(SKPoint.Empty, 1, skColors, skPositions, SKShaderTileMode.Clamp, ellipse)
                : SKShader.CreateTwoPointConicalGradient(focalPoint, 0, SKPoint.Empty, 1, skColors, skPositions, SKShaderTileMode.Clamp, ellipse);
        }
    }
}
