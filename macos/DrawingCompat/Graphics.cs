using SkiaSharp;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace System.Drawing.Drawing2D
{
    public record GraphicsState(int Count, CompositingMode Mode, InterpolationMode Sampling);
}

namespace System.Drawing
{

public sealed class Graphics : IDisposable
{
    readonly SKCanvas canvas;
    Graphics(Image image) => canvas = new SKCanvas(image.Native);
    public static Graphics FromImage(Image image) => new Graphics(image);
    public void Dispose() => canvas.Dispose();
    public void Clear(Color c) => canvas.Clear(DrawingColor.ToSkia(c));
    public void Flush() => canvas.Flush();
    public GraphicsState Save() => new(canvas.Save(), CompositingMode, InterpolationMode);
    public void Restore(GraphicsState state)
    {
        canvas.RestoreToCount(state.Count);
        CompositingMode = state.Mode;
        InterpolationMode = state.Sampling;
    }
    public Matrix Transform { get => new(canvas.TotalMatrix); set => canvas.SetMatrix(value.Native); }
    public void ResetTransform() => canvas.ResetMatrix();
    public void TranslateTransform(float x,float y) => canvas.Translate(x,y);
    public void ScaleTransform(float x,float y) => canvas.Scale(x,y);
    public void RotateTransform(float a) => canvas.RotateDegrees(a);
    public void MultiplyTransform(Matrix m) => canvas.Concat(ref m.Native);
    public void SetClip(GraphicsPath path, CombineMode mode=CombineMode.Replace)
        => canvas.ClipPath(path.Native, SKClipOperation.Intersect, true);

    public SmoothingMode SmoothingMode {get;set;}
    public CompositingMode CompositingMode {get;set;}
    public CompositingQuality CompositingQuality {get;set;}
    public InterpolationMode InterpolationMode {get;set;}
    public PixelOffsetMode PixelOffsetMode {get;set;}
    public Text.TextRenderingHint TextRenderingHint {get;set;}

    SKPaint Paint(Brush brush=null, Pen pen=null)
    {
        var p = new SKPaint {
            IsAntialias = SmoothingMode != SmoothingMode.None,
            BlendMode = CompositingMode == CompositingMode.SourceCopy ? SKBlendMode.Src : SKBlendMode.SrcOver,
            FilterQuality = InterpolationMode == InterpolationMode.NearestNeighbor ? SKFilterQuality.None : SKFilterQuality.High
        };
        brush?.Configure(p);
        if (pen != null) {
            p.Style=SKPaintStyle.Stroke;
            p.StrokeWidth=pen.Width;
            p.StrokeCap=Pen.ConvertCap(pen.StartCap);
            p.StrokeJoin=pen.SkiaJoin;
            p.Color=DrawingColor.ToSkia(pen.Color);
        }
        return p;
    }
    public void DrawImage(Image i,float x,float y,float w,float h) => DrawImage(i,new RectangleF(x,y,w,h));
    public void DrawImage(Image i, RectangleF r)
    {
        using var p=Paint();
        canvas.DrawBitmap(i.Native,SKRect.Create(r.X,r.Y,r.Width,r.Height),p);
    }
    public void FillPath(Brush b,GraphicsPath path) { using var p=Paint(b); canvas.DrawPath(path.Native,p); }
    public void DrawPath(Pen pen,GraphicsPath path) { using var p=Paint(null,pen); canvas.DrawPath(path.Native,p); }
    public void FillRectangle(Brush b,float x,float y,float w,float h) { using var p=Paint(b); canvas.DrawRect(x,y,w,h,p); }
    public void FillEllipse(Brush b,float x,float y,float w,float h) { using var p=Paint(b); canvas.DrawOval(SKRect.Create(x,y,w,h),p); }
    public void DrawEllipse(Pen pen,float x,float y,float w,float h) { using var p=Paint(null,pen); canvas.DrawOval(SKRect.Create(x,y,w,h),p); }
    public void DrawArc(Pen pen,float x,float y,float w,float h,float start,float sweep)
    { using var p=Paint(null,pen); canvas.DrawArc(SKRect.Create(x,y,w,h),start,sweep,false,p); }
    public void FillPie(Brush b,float x,float y,float w,float h,float start,float sweep)
    { using var p=Paint(b); canvas.DrawArc(SKRect.Create(x,y,w,h),start,sweep,true,p); }
    public void DrawLine(Pen pen,float x,float y,float u,float v)
    { using var p=Paint(null,pen); canvas.DrawLine(x,y,u,v,p); }
    public void DrawLines(Pen pen, Point[] points) => DrawLines(pen,Array.ConvertAll(points,v=>(PointF)v));
    public void DrawLines(Pen pen, PointF[] points)
    {
        using var p=Paint(null,pen);
        using var path=new SKPath();
        path.AddPoly(Array.ConvertAll(points,v=>new SKPoint(v.X,v.Y)),false);
        canvas.DrawPath(path,p);
    }
    public void FillEllipse(Brush b,RectangleF r)=>FillEllipse(b,r.X,r.Y,r.Width,r.Height);
    public void DrawEllipse(Pen p,RectangleF r)=>DrawEllipse(p,r.X,r.Y,r.Width,r.Height);
    public void FillPolygon(Brush b,Point[] points)=>FillPolygon(b,Array.ConvertAll(points,v=>(PointF)v));
    public void FillPolygon(Brush b,PointF[] points)
    {
        using var p=Paint(b);
        using var path=new SKPath();
        path.AddPoly(Array.ConvertAll(points,v=>new SKPoint(v.X,v.Y)),true);
        canvas.DrawPath(path,p);
    }
    public void DrawBezier(Pen pen,float x,float y,float a,float b,float c,float d,float u,float v)
    {
        using var p=Paint(null,pen);
        using var path=new SKPath();
        path.MoveTo(x,y);
        path.CubicTo(a,b,c,d,u,v);
        canvas.DrawPath(path,p);
    }

    static float Offset(StringAlignment a,float space) => a==StringAlignment.Center ? space/2 : a==StringAlignment.Far ? space : 0;
    public SizeF MeasureString(string s,Font f,int width=0,StringFormat fmt=null)
    {
        using var p=Paint();
        p.TextSize=f.Size;
        using var layout=new TextLayout(s,f,p,width,fmt??new());
        return new(layout.Width,layout.Height);
    }
    public void DrawString(string s,Font f,Brush b,PointF pt,StringFormat fmt=null)=>DrawString(s,f,b,pt.X,pt.Y,fmt);
    public void DrawString(string s,Font f,Brush b,float x,float y,StringFormat fmt=null)=>DrawString(s,f,b,new RectangleF(x,y,0,0),fmt);
    public void DrawString(string s,Font f,Brush b,RectangleF box,StringFormat fmt=null)
    {
        fmt??=new();
        using var p=Paint(b);
        p.TextSize=f.Size;
        p.IsAntialias=true;
        using var layout=new TextLayout(s,f,p,box.Width,fmt);
        float y=box.Y+Offset(fmt.LineAlignment,box.Height-layout.Height)+layout.Baseline;
        foreach(var line in layout.Lines) {
            float x=box.X+Offset(fmt.Alignment,box.Width-line.Width);
            foreach(var run in line.Runs) {
                p.Typeface=run.Typeface;
                canvas.DrawText(run.Text,x,y,p);
                x+=run.Width;
            }
            y+=layout.LineHeight;
        }
    }
}
}
