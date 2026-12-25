using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Reflection;

[assembly: AssemblyVersion("1.0.1.0")]
[assembly: AssemblyProduct("小八桌宠 GIF版")]

sealed class GifClip : IDisposable
{
    const int N=300;
    static readonly byte[] mask=MakeMask();
    readonly Stream stream;
    readonly Image source;
    readonly int[] ends;
    // UI-thread only. The largest original loop is 68 frames (23.35 MiB).
    const int Limit=68;
    sealed class Entry {
        public Bitmap Image;
        public LinkedListNode<Entry>[] Owner;
        public int Frame;
    }
    static readonly Dictionary<string,LinkedListNode<Entry>[]> clips=new Dictionary<string,LinkedListNode<Entry>[]>();
    static readonly LinkedList<Entry> recent=new LinkedList<Entry>();
    static readonly byte[] pixels=new byte[N*N*4];
    readonly LinkedListNode<Entry>[] slots;
    static long used;
    internal static int Cached {get{return recent.Count;}}
    internal static int Decodes;
    internal static void Trim(bool force){
        if(!force && System.Diagnostics.Stopwatch.GetTimestamp()-used<90L*System.Diagnostics.Stopwatch.Frequency)return;
        while(recent.Count>0){
            var item=recent.First.Value;
            item.Owner[item.Frame]=null;
            item.Image.Dispose();
            recent.RemoveFirst();
        }
    }
    public readonly string Name;
    public int Period { get { return ends[ends.Length-1]; } }
    public int Index=-1;
    // One-shot clips keep only the current frame; looping clips use the shared cache.
    Bitmap single;
    internal bool SingleFrame {get{return single!=null;}}
    public GifClip(string name):this(name,0,false){}
    public GifClip(string name,double seconds,bool music)
    {
        Name=name;
        stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name+".gif");
        try {
            source=Image.FromStream(stream);
            ends=new int[source.GetFrameCount(FrameDimension.Time)];
            if(!clips.TryGetValue(name,out slots))clips[name]=slots=new LinkedListNode<Entry>[ends.Length];
            byte[] delays=source.GetPropertyItem(0x5100).Value;
            int sum=0;
            for(int i=0;i<ends.Length;i++)
                ends[i]=sum+=Math.Max(10,10*BitConverter.ToInt32(delays,i*4));
            if(music || (seconds>0 && seconds<Period*.0015))
                single=new Bitmap(N,N,PixelFormat.Format32bppPArgb);
            At(0);
        } catch { Dispose(); throw; }
    }
    // Separable Gaussian on a rounded rectangle, zero outside the image.
    static byte[] MakeMask()
    {
        double[] a=new double[N*N],b=new double[N*N],k=new double[81];
        double sum=0;
        for(int j=-40;j<=40;j++) sum+=k[j+40]=Math.Exp(-.5*j*j/(9.6*9.6));
        for(int y=0;y<N;y++) for(int x=0;x<N;x++){
            double u=Math.Max(0,Math.Abs(x+.5-150)-63),v=Math.Max(0,Math.Abs(y+.5-150)-63);
            if(u*u+v*v<=66*66)a[y*N+x]=255;
        }
        for(int pass=0;pass<2;pass++){
            for(int y=0;y<N;y++) for(int x=0;x<N;x++){
                double z=0;
                for(int j=Math.Max(-40,-x);j<=Math.Min(40,N-1-x);j++)z+=k[j+40]*a[y*N+x+j];
                b[x*N+y]=z/sum;
            }
            var tmp=a;a=b;b=tmp;
        }
        return Array.ConvertAll(a,v=>(byte)Math.Round(v));
    }
    public int FrameAt(int ms)
    {
        int n=0;
        while(n+1<ends.Length && ms>=ends[n])n++;
        return n;
    }
    public Bitmap At(int ms)
    {
        int n=FrameAt(ms);
        used=System.Diagnostics.Stopwatch.GetTimestamp();
        if(single!=null && n==Index)return single;
        var node=single!=null?null:slots[n];
        if(node!=null){
            if(recent.First!=node){recent.Remove(node);recent.AddFirst(node);}
            Index=n;
            return node.Value.Image;
        }
        source.SelectActiveFrame(FrameDimension.Time,n);
        if(single!=null)node=null;
        else if(recent.Count>=Limit){
            node=recent.Last;
            recent.RemoveLast();
            node.Value.Owner[node.Value.Frame]=null;
        }else node=new LinkedListNode<Entry>(new Entry{Image=new Bitmap(N,N,PixelFormat.Format32bppPArgb)});
        Bitmap frame=single??node.Value.Image;
        try {
        using(var g=Graphics.FromImage(frame)){
            g.CompositingMode=CompositingMode.SourceCopy;
            bool exact=source.Width==N && source.Height==N;
            g.InterpolationMode=exact?InterpolationMode.NearestNeighbor:InterpolationMode.HighQualityBilinear;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.DrawImage(source,0,0,N,N);
        }
        var data=frame.LockBits(new Rectangle(0,0,N,N),ImageLockMode.ReadWrite,frame.PixelFormat);
        try {
            Marshal.Copy(data.Scan0,pixels,0,pixels.Length);
            for(int i=0;i<mask.Length;i++){
                int m=mask[i];if(m==255)continue;
                for(int p=i*4;p<i*4+4;p++)pixels[p]=(byte)((pixels[p]*m+127)/255);
            }
            Marshal.Copy(pixels,0,data.Scan0,pixels.Length);
        } finally {frame.UnlockBits(data);}
        } catch {if(single==null)frame.Dispose();throw;}
        if(single!=null){Index=n;Decodes++;return single;}
        node.Value.Owner=slots;node.Value.Frame=n;slots[n]=node;
        recent.AddFirst(node);Decodes++;
        Index=n;
        return frame;
    }
    public void Dispose(){ if(single!=null){single.Dispose();single=null;} if(source!=null)source.Dispose(); if(stream!=null)stream.Dispose(); }
}

sealed class Theater : IDisposable
{
    GifClip current,next;
    double start,peak,end,zero,until;
    string kind;
    bool swapped;
    static readonly Font NoteFont=new Font("Segoe UI Symbol",54,FontStyle.Regular,GraphicsUnit.Pixel);
    public bool Active {get{return current!=null || kind!=null;}}
    public bool Transition {get{return kind!=null;}}
    public bool Music {get;private set;}
    public string Name {get{return next!=null?next.Name:current!=null?current.Name:"";}}
    public int FrameAt(double t){
        if(current==null)return -1;
        int ms=(int)(Math.Max(0,Math.Min(t,until-.000001)-zero)*1000%current.Period);
        return current.FrameAt(ms);
    }
    static string Curtain(string id){
        switch(id){
            case "eat_noodle":case "eat_rice":return "steam";
            case "sway":case "sing":case "guitar":return "notes";
            case "read":case "read_smirk":return "page";
            case "night_scare":return "dim";
            default:return "glow";
        }
    }
    void Begin(string style,double t){
        kind=style;start=t;end=t+(style=="steam"?.60:.54);
        peak=t+(end-t)*.44;swapped=false;
    }
    public void Play(string id,double t,double seconds,bool music){
        GifClip ready=id==null?null:new GifClip(id,seconds,music);
        if(next!=null)next.Dispose();
        next=ready;Music=music;
        Begin(music?"notes":Curtain(id),t);
        if(ready!=null){
            double period=ready.Period*.001;
            // Music surprises always run for one original loop.
            until=music?peak+period:
                seconds<=0?double.PositiveInfinity:peak+Math.Max(1,Math.Round(seconds/period))*period;
        }
    }
    public void Tick(double t){
        if(kind!=null && !swapped && t>=peak){
            if(current!=null)current.Dispose();
            current=next;next=null;zero=peak;swapped=true;
        }
        if(t>=end)kind=null;
        if(kind==null && current!=null && t>=until-(Curtain(current.Name)=="steam"?.60:.54)*.44)
            Begin(Curtain(current.Name),until-(Curtain(current.Name)=="steam"?.60:.54)*.44);
    }
    public bool Draw(Graphics g,double t,bool mirror){
        if(current==null)return false;
        int ms=(int)(Math.Max(0,Math.Min(t,until-.000001)-zero)*1000%current.Period);
        var s=g.Save();
        if(mirror){g.TranslateTransform(440,0);g.ScaleTransform(-1,1);}
        g.InterpolationMode=InterpolationMode.Bilinear;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(current.At(ms),47,27,346,346);
        g.Restore(s);return true;
    }
    static void Mist(Graphics g,float x,float y,float w,float h,Color color,double opacity){
        using(var p=new GraphicsPath()){
            p.AddEllipse(x-w/2,y-h/2,w,h);
            using(var b=new PathGradientBrush(p)){
                b.CenterColor=Color.FromArgb((int)(245*opacity),color);
                b.SurroundColors=new[]{Color.FromArgb(0,color)};
                b.SetBlendTriangularShape(1);
                b.Blend=new Blend{Positions=new[]{0f,.16f,.37f,1f},Factors=new[]{0f,.43f,.92f,1f}};
                g.FillPath(b,p);
            }
        }
    }
    public void Cover(Graphics g,double t){
        if(kind==null || t<=start)return;
        float u=(float)Math.Min(1,(t-start)/(end-start));
        double v=Math.Sin(Math.PI*.5*Math.Min(1,Math.Min(u/.40,(1-u)/.52)));
        var s=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
        float x=220+490*(u-.44f);
        if(kind=="steam"){
            float y=208-330*(u-.44f);
            Mist(g,220,y,435,350,Color.FloralWhite,v);
            for(int i=0;i<5;i++)Mist(g,85+67*i+(float)Math.Sin(6*u+i)*15,y+35*(i%2)-25,185,216,Color.FromArgb(255,253,248),v*.91);
        }else if(kind=="dim"){
            Mist(g,220,195,440,390,Color.FromArgb(38,44,68),v);
        }else if(kind=="page"){
            Mist(g,x,194,437,380,Color.FromArgb(255,252,244),v);
            using(var pen=new Pen(Color.FromArgb((int)(140*v),176,158,132),3))
                for(int i=-1;i<=1;i++)g.DrawBezier(pen,x+i*12,57,x-60+i*12,146,x+52+i*12,220,x+i*12,333);
        }else if(kind=="notes"){
            Mist(g,x,192,440,380,Color.FromArgb(224,242,255),v);
            using(var b=new SolidBrush(Color.FromArgb((int)(240*v),83,147,199)))
                for(int i=-2;i<=2;i++)g.DrawString(i%2==0?"♪":"♫",NoteFont,b,x+i*69-28,154+(float)Math.Sin(i+u*6)*72);
        }else{
            Mist(g,220,195,430,380,Color.FromArgb(250,252,255),v);
            Mist(g,x,192,150,370,Color.Cornsilk,v*.86);
            using(var pen=new Pen(Color.FromArgb((int)(230*v),242,194,96),3))
                for(int i=-1;i<=1;i++){float a=x+i*85,b=195+i*67;g.DrawLine(pen,a-8,b,a+8,b);g.DrawLine(pen,a,b-11,a,b+11);}
        }
        g.Restore(s);
    }
    public void Dispose(){
        if(current!=null)current.Dispose();if(next!=null)next.Dispose();
        current=next=null;kind=null;Music=false;
    }
}
