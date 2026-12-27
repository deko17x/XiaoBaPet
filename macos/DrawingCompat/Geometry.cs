using System;
using SkiaSharp;

namespace System.Drawing.Drawing2D
{
    public enum MatrixOrder { Prepend, Append }
    public enum CombineMode { Replace, Intersect, Union, Xor, Exclude, Complement }
    public enum LineCap { Flat, Square, Round }
    public enum LineJoin { Miter, Bevel, Round, MiterClipped }
    public enum FillMode { Alternate, Winding }
    public enum SmoothingMode { Default, HighSpeed, HighQuality, None, AntiAlias }
    public enum CompositingMode { SourceOver, SourceCopy }
    public enum CompositingQuality { Default, HighSpeed, HighQuality, GammaCorrected, AssumeLinear }
    public enum InterpolationMode { Default, Low, High, Bilinear, Bicubic, NearestNeighbor, HighQualityBilinear, HighQualityBicubic }
    public enum PixelOffsetMode { Default, HighSpeed, HighQuality, None, Half }

    public sealed class Matrix : IDisposable
    {
        internal SKMatrix Native;

        public Matrix() : this(SKMatrix.CreateIdentity()) { }
        public Matrix(float m11, float m12, float m21, float m22, float dx, float dy)
            : this(new SKMatrix { ScaleX = m11, SkewY = m12, SkewX = m21, ScaleY = m22, TransX = dx, TransY = dy, Persp2 = 1 }) { }
        internal Matrix(SKMatrix matrix) { Native = matrix; }

        public float OffsetX => Native.TransX;
        public float OffsetY => Native.TransY;
        public float[] Elements => new[] { Native.ScaleX, Native.SkewY, Native.SkewX, Native.ScaleY, OffsetX, OffsetY };
        public Matrix Clone() => new Matrix(Native);

        public void Invert()
        {
            if (!Native.TryInvert(out SKMatrix inverse)) throw new InvalidOperationException("The matrix is singular.");
            Native = inverse;
        }

        public void TransformPoints(PointF[] points)
        {
            for (int i = 0; i < points.Length; i++)
            {
                SKPoint mapped = Native.MapPoint(points[i].X, points[i].Y);
                points[i] = new PointF(mapped.X, mapped.Y);
            }
        }

        public void Dispose() { }
    }

    public sealed class GraphicsPath : IDisposable
    {
        internal SKPath Native { get; }
        private bool startsFigure = true;

        public GraphicsPath() : this(FillMode.Alternate) { }
        public GraphicsPath(FillMode fillMode)
        {
            Native = new SKPath { FillType = fillMode == FillMode.Winding ? SKPathFillType.Winding : SKPathFillType.EvenOdd };
        }

        public void StartFigure() => startsFigure = true;
        public void CloseFigure()
        {
            if (!startsFigure) Native.Close();
            startsFigure = true;
        }

        private void BeginSegment(float x, float y)
        {
            if (startsFigure)
            {
                Native.MoveTo(x, y);
                startsFigure = false;
            }
            else if (Native.LastPoint.X != x || Native.LastPoint.Y != y)
            {
                Native.LineTo(x, y);
            }
        }

        public void AddLine(PointF first, PointF last) => AddLine(first.X, first.Y, last.X, last.Y);
        public void AddLine(float x1, float y1, float x2, float y2)
        {
            BeginSegment(x1, y1);
            Native.LineTo(x2, y2);
        }

        public void AddBezier(PointF first, PointF control1, PointF control2, PointF last)
        {
            BeginSegment(first.X, first.Y);
            Native.CubicTo(control1.X, control1.Y, control2.X, control2.Y, last.X, last.Y);
        }

        public void AddArc(float x, float y, float width, float height, float startAngle, float sweepAngle)
        {
            Native.ArcTo(SKRect.Create(x, y, width, height), startAngle, sweepAngle, startsFigure);
            startsFigure = false;
        }

        public void AddEllipse(float x, float y, float width, float height)
        {
            Native.AddOval(SKRect.Create(x, y, width, height));
            startsFigure = true;
        }

        public void AddPath(GraphicsPath path, bool connect)
        {
            if (path.Native.IsEmpty) return;
            Native.AddPath(path.Native, connect && !startsFigure ? SKPathAddMode.Extend : SKPathAddMode.Append);
            startsFigure = path.startsFigure;
        }

        public GraphicsPath Clone()
        {
            var copy = new GraphicsPath(Native.FillType == SKPathFillType.Winding ? FillMode.Winding : FillMode.Alternate);
            copy.AddPath(this, false);
            return copy;
        }

        public void Dispose() => Native.Dispose();
    }

    public sealed class ColorBlend
    {
        public ColorBlend() : this(1) { }
        public ColorBlend(int count) { Colors = new Color[count]; Positions = new float[count]; }
        public Color[] Colors { get; set; }
        public float[] Positions { get; set; }
    }

    public sealed class Blend
    {
        public float[] Factors { get; set; }
        public float[] Positions { get; set; }
    }
}
