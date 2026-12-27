using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Linq;

static partial class Native
{
    const string Host="XiaoBaHost";
    public struct POINT { public int X,Y; }
    [DllImport(Host)] public static extern void Init(bool test);
    [DllImport(Host)] public static extern nint CreatePanel(WndProcDelegate handler,bool through);
    [DllImport(Host)] public static extern nint QuickPanel();
    [DllImport(Host)] public static extern bool Install();
    [DllImport(Host)] public static extern void Run(bool test);
    [DllImport(Host)] public static extern void Top(bool on);
    [DllImport(Host)] public static extern void Through(bool on);
    [DllImport(Host)] public static extern void Permissions();
    [DllImport(Host)] public static extern bool Login(int change);
    [DllImport(Host)] public static extern void Present(nint panel,int x,int y,int w,int h,int alpha,nint pixels);
    [DllImport(Host)] public static extern void ShowWindow(nint h,int mode);
    [DllImport(Host)] public static extern void DestroyWindow(nint h);
    [DllImport(Host)] public static extern bool PostMessage(nint h,uint message,nint w,nint l);
    [DllImport(Host)] public static extern void SetTimer(nint h,nint id,uint ms,nint fn);
    [DllImport(Host)] public static extern void KillTimer(nint h,nint id);
    [DllImport(Host)] public static extern void SetCursor(nint resize);
    [DllImport(Host)] public static extern int GetKeyState(int key);
    [DllImport(Host)] public static extern bool GetCursorPos(out POINT pt);
    [DllImport(Host)] public static extern int Screen(int index,bool work,out Rectangle rect);
    [DllImport(Host)] public static extern nint CreatePopupMenu();
    [DllImport(Host)] public static extern bool AppendMenu(nint menu,uint flags,nuint id,[MarshalAs(UnmanagedType.LPUTF8Str)]string text);
    [DllImport(Host)] public static extern uint TrackPopupMenuEx(nint root,uint flags,int x,int y,nint h,nint spec);
    [DllImport(Host)] public static extern void DestroyMenu(nint menu);
    // AppKit routes drags to the panel that received mouseDown, without explicit capture.
    public static void SetCapture(nint h) {}
    public static void ReleaseCapture() {}
    public static void SetForegroundWindow(nint h) {}
    public static void PostQuitMessage(int code) => DestroyWindow(0);
    public static nint DefWindowProc(nint h,uint msg,nint w,nint l)=>0;
}
sealed class LayeredSurface : IDisposable
{
    Bitmap image;
    public Graphics Canvas {get; private set;}
    public void EnsureSize(int w,int h)
    {
        if(image?.Width==w && image.Height==h)return;
        Dispose();
        image=new Bitmap(w,h);
        Canvas=Graphics.FromImage(image);
    }
    public void Present(nint h,int x,int y,byte alpha)
    {
        Canvas.Flush();
        Native.Present(h,x,y,image.Width,image.Height,alpha,image.Native.GetPixels());
    }
    public void Dispose(){ Canvas?.Dispose(); image?.Dispose(); }
}
sealed class AudioMeter : IDisposable
{
    [DllImport("XiaoBaHost")] static extern float Peak();
    [DllImport("XiaoBaHost")] static extern void StopAudio();
    public float SamplePeak()=>Peak();
    public void Dispose()=>StopAudio();
}
static class FullscreenDetector
{
    [DllImport("XiaoBaHost")] public static extern bool IsFullscreen(nint h);
}
sealed partial class PetWindow
{
    // AppKit window coordinates are logical points, independent of Retina backing scale.
    double GetDpiScale()=>1;
    void EnsureTopMost(bool force){ if(force) Native.Top(St.TopMost); }
    void SetHiRes(bool on) {} // No Windows timer resolution or working set controls.
    void TrimWorkingSet(bool force) {}
    void RefreshScreens()
    {
        monList.Clear();
        for(int i=0;Native.Screen(i,false,out var r)>0;i++)monList.Add(r);
        screenBounds=monList.ToArray();
    }
    Rectangle CurrentWorkArea()
    {
        var center=new Point(winX+winW/2,winY+winH/2);
        double best=double.MaxValue;
        Rectangle area=Rectangle.Empty;
        for(int i=0;Native.Screen(i,true,out var r)>0;i++){
            double d=Math.Pow(center.X-Math.Clamp(center.X,r.Left,r.Right),2)+
                     Math.Pow(center.Y-Math.Clamp(center.Y,r.Top,r.Bottom),2);
            if(d<best){best=d;area=r;}
        }
        return area.IsEmpty?new Rectangle(0,0,winW,winH):area;
    }
    nint Dispatch(nint panel,uint msg,nint w,nint l)
    {
        if(msg==0x9000){
            if(Visible){ Br.Post(new KeyEvt { Vk=(int)w, Down=(l&1)!=0, Flags=(int)l>>1 }); Wake(); }
        } else if(msg==0x9001){
            if(!Visible)return 0;
            int m=(int)w;
            if(m==0x200){if(!pointerMoved){pointerMoved=true;Wake();}}
            else if(Native.GetCursorPos(out var p)){
                if(QuickHit(p.X,p.Y)>=0 && (m==0x201||m==0x204||m==0x207))return 0;
                Br.Post(new MouseEvt {Msg=m,X=p.X,Y=p.Y,Delta=(int)l});
                Wake();
            }
        } else if(msg==0x9002){ SyncStatsToSettings(); St.Save(); }
        else return WndProc(panel,msg,w,l);
        return 0;
    }
}
static class App
{
    static void Main(string[] args)
    {
        if(args.Length>0 && Tools.IsToolMode(args[0])){ Environment.ExitCode=Tools.Run(args);return; }
        bool test=args.Contains("--smoke");
        if(test || args.Contains("--resources")){
            var names=Assembly.GetExecutingAssembly().GetManifestResourceNames().Where(s=>s.EndsWith(".gif")).ToArray();
            if(names.Length!=15)throw new InvalidDataException("GIF count");
            foreach(string name in names){
                using var gif=new GifClip(Path.GetFileNameWithoutExtension(name));
                foreach(int ms in new[]{0,250,1000,100})if(gif.At(ms)==null)throw new InvalidDataException(name);
            }
            Console.WriteLine("GIF checks passed: "+names.Length);
            if(!test)return;
        }
        Native.Init(test);
        var st=test?new Settings{Audio=false}:Settings.Load();
        st.AutoStart=Native.Login(-1);
        using var win=new PetWindow(new Brain(),st);
        Native.Run(test);
        win.SyncStatsToSettings();
        if(!test)st.Save();
    }
    public static void SetAutoStart(bool on)=>Native.Login(on?1:0);
}
