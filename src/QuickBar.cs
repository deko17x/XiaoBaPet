using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

// Drawing and hit tests use the same DPI-independent coordinates.
static class QuickBar
{
    public const int W=340,H=59;
    // Width already includes DPI. Apply DPI only to the minimum sizes.
    const float GlyphFactor=1.30f/1.20f;
    public static float Scale(int width,float dpi){return Math.Max(.60f*dpi,1.20f*width/358f);}
    public static float MeterScale(int width,float dpi){
        return Math.Min(width/180f,Math.Max(.60f*dpi,1.25f*width/358f));
    }
    public static int Rise(float scale){return (int)Math.Round(58*scale);}
    static readonly int[] edge={8,83,157,244,332};
    static readonly string[] labels={"逗逗","干饭","切听歌","番茄钟"};
    public static int Hit(float x,float y){
        if(y<6 || y>=42)return -1;
        for(int i=0;i<4;i++)if(x>=edge[i] && x<edge[i+1])return i;
        return -1;
    }
    static void Pill(Graphics g,Color fill,Color edgeColor,float x,float y,float w,float h){
        using(var path=Geo.RoundedRect(x,y,w,h,h/2))
        using(var b=new SolidBrush(fill))
        using(var p=new Pen(edgeColor,1)){
            g.FillPath(b,path);
            if(edgeColor.A>0)g.DrawPath(p,path);
        }
    }
    static void Icon(Graphics g,int id,float x,float y){
        var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(GlyphFactor,GlyphFactor);
        using(var ink=new Pen(Color.FromArgb(52,48,65),1.35f))
        using(var dot=new SolidBrush(ink.Color)){
            ink.StartCap=ink.EndCap=LineCap.Round;
            if(id==0){
                g.RotateTransform(-19);
                using(var p=Geo.RoundedRect(-7,-7,14,14,3)){
                    g.FillPath(Brushes.AliceBlue,p);g.DrawPath(ink,p);
                }
                for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)
                    if(Math.Abs(i)==Math.Abs(j))g.FillEllipse(dot,i*3.6f-1.1f,j*3.6f-1.1f,2.2f,2.2f);
            }else if(id==1){
                g.FillPie(Brushes.Coral,-8,-7,16,14,0,180);g.DrawArc(ink,-8,-7,16,14,0,180);
                g.FillEllipse(Brushes.Wheat,-8,-3,16,5);g.DrawEllipse(ink,-8,-3,16,5);
                g.DrawLine(ink,-3,7,3,7);
                for(int i=-1;i<=1;i++)g.DrawBezier(ink,i*4,-4,i*4-3,-6,i*4+2,-6,i*4,-8);
            }else if(id==2){
                using(var p=new Pen(Color.SlateBlue,2)){
                    g.DrawLines(p,new[]{new Point(-3,5),new Point(-3,-5),new Point(6,-7),new Point(6,3)});
                    g.DrawLine(p,-3,-2,6,-4);
                }
                g.FillEllipse(Brushes.MediumSlateBlue,-9,2,7,6);g.FillEllipse(Brushes.MediumSlateBlue,0,0,7,6);
            }else{
                g.FillEllipse(Brushes.Tomato,-8,-5,16,13);g.DrawEllipse(ink,-8,-5,16,13);
                g.FillPolygon(Brushes.SeaGreen,new[]{new Point(-7,-7),new Point(-2,-6),new Point(0,-10),new Point(2,-6),new Point(7,-7),new Point(3,-3),new Point(-3,-3)});
                g.FillEllipse(Brushes.MistyRose,-5,-2,3,3);
            }
        }
        g.Restore(state);
    }
    public static void Paint(Graphics g,int hot,bool down,bool timer){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        for(int i=7;i>0;i--)Pill(g,Color.FromArgb(5,48,91,125),Color.Transparent,7-i,10-i,326+2*i,36+2*i);
        Pill(g,Color.FromArgb(253,255,255,255),Color.FromArgb(202,224,241),7,6,326,36);
        using(var f=new Font(Character.FontName,13*GlyphFactor,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var text=new SolidBrush(Color.FromArgb(46,64,89)))
        using(var pink=new SolidBrush(Color.FromArgb(194,55,94)))
        using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap}){
            for(int i=0;i<4;i++){
                int w=edge[i+1]-edge[i];
                if(hot==i)Pill(g,down?Color.FromArgb(195,224,248):Color.FromArgb(228,243,255),Color.Transparent,edge[i]+3,10,w-6,28);
                string label=i==3 && timer?"停止":labels[i];
                float mid=edge[i]+w/2f;
                Icon(g,i,mid-(3+label.Length*6.5f)*GlyphFactor,24);
                g.DrawString(label,f,timer && i==3?pink:text,new PointF(mid+11*GlyphFactor,24),fmt);
            }
        }
    }
    // Draw on the pet surface: the meter cannot intercept a stroke or drag.
    public static void Meter(Graphics g,double rub,int width,float dpi){
        if(rub<=.08)return;
        var state=g.Save();
        g.TranslateTransform(220,41);
        float k=MeterScale(width,dpi)*440f/width;
        g.ScaleTransform(k,k);
        g.TranslateTransform(-170,-61.5f);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        using(var small=new Font(Character.FontName,11.5f*1.30f/1.25f,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var pink=new SolidBrush(Color.FromArgb(194,55,94)))
        using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap}){
                Pill(g,Color.FromArgb(216,255,255,255),Color.FromArgb(255,168,188),82,49,176,25);
                g.DrawString("♥ 蹭头",small,pink,new PointF(111,61.5f),fmt);
                Pill(g,Color.FromArgb(255,227,233),Color.Transparent,137,58,75,7);
                float fill=(float)Math.Min(75,rub*30);
                using(var b=new LinearGradientBrush(new Rectangle(137,58,76,7),Color.FromArgb(255,101,148),Color.FromArgb(255,170,183),0f))
                using(var path=Geo.RoundedRect(137,58,fill,7,Math.Min(3.5,fill/2)))g.FillPath(b,path);
                g.DrawString(rub.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+"s",small,pink,new PointF(234,61.5f),fmt);
        }
        g.Restore(state);
    }
}

sealed partial class PetWindow
{
    readonly LayeredSurface quickSurface=new LayeredSurface();
    IntPtr quickWindow;
    Rectangle quickRect;
    float quickScale;
    bool quickVisible;
    int pressed=-1,lastHot=-2,lastPressed=-2;
    bool lastTimer;
    double hideAt,fadeStart,fadeFrom,fadeTarget;
    byte lastAlpha;
    bool Fading {get{return quickVisible && (lastAlpha!=255 || fadeTarget==0);}}
    double OpacityAt(double now){
        double u=Math.Min(1,Math.Max(0,(now-fadeStart)/(fadeTarget>0?.15:.20)));
        return fadeFrom+(fadeTarget-fadeFrom)*u*u*(3-2*u);
    }
    void HideQuick(){
        if(pressed>=0){pressed=-1;Native.ReleaseCapture();}
        if(quickVisible && quickWindow!=IntPtr.Zero)Native.ShowWindow(quickWindow,Native.SW_HIDE);
        quickVisible=false;hideAt=fadeFrom=fadeTarget=0;lastAlpha=0;
    }
    int QuickHit(int x,int y){
        return quickVisible?QuickBar.Hit((x-quickRect.Left)/quickScale,(y-quickRect.Top)/quickScale):-1;
    }
    void UpdateQuick(int x,int y){
        if(!Visible || !St.Quick || ClickThrough || leftDown || rightHeld || menuOpen || resizing){
            HideQuick();return;
        }
        double now=sw.Elapsed.TotalSeconds;
        bool over=x>=winX && y>=winY && x<winX+winW && y<winY+winH;
        bool inside=over || (quickVisible && quickRect.Contains(x,y)) || pressed>=0;
        if(inside)hideAt=now+.28;
        if(!quickVisible && !inside)return;
        double target=now<hideAt?1:0;
        if(target!=fadeTarget){
            double change=target==0?hideAt:now;
            fadeFrom=OpacityAt(change);fadeStart=change;fadeTarget=target;
        }
        double value=OpacityAt(now);
        if(target==0 && value<=0){HideQuick();return;}
        byte alpha=(byte)Math.Max(1,Math.Round(value*255));
        if(quickWindow==IntPtr.Zero){
#if MACOS
            quickWindow=Native.QuickPanel();
#else
            quickWindow=Native.CreateWindowEx(Native.WS_EX_LAYERED|Native.WS_EX_TOOLWINDOW|Native.WS_EX_NOACTIVATE,
                ClassName,"XiaoBa Quick",Native.WS_POPUP,0,0,1,1,Handle,IntPtr.Zero,Native.GetModuleHandle(null),IntPtr.Zero);
#endif
            if(quickWindow==IntPtr.Zero)return;
        }
        Rectangle area=CurrentWorkArea();
        quickScale=(float)Math.Min(QuickBar.Scale(winW,(float)GetDpiScale()),area.Width/(double)QuickBar.W);
        int w=(int)Math.Ceiling(QuickBar.W*quickScale),h=(int)Math.Ceiling(QuickBar.H*quickScale);
        int left=Math.Max(area.Left,Math.Min(winX+(winW-w)/2,area.Right-w));
        int top=winY-QuickBar.Rise(quickScale);
        if(top<area.Top)top=Math.Max(area.Top,Math.Min(winY+winH,area.Bottom-h));
        var bounds=new Rectangle(left,top,w,h);
        bool moved=bounds!=quickRect;
        quickRect=bounds;
        int hot=QuickBar.Hit((x-left)/quickScale,(y-top)/quickScale);
        bool timer=Br.PomoMode!=0;
        if(quickVisible && !moved && lastHot==hot && lastPressed==pressed && lastTimer==timer){
            if(alpha!=lastAlpha){quickSurface.Present(quickWindow,left,top,alpha);lastAlpha=alpha;}
            return;
        }
        quickSurface.EnsureSize(w,h);
        var g=quickSurface.Canvas;if(g==null)return;
        g.Clear(Color.Transparent);
        var saved=g.Save();
        g.ScaleTransform(quickScale,quickScale);
        QuickBar.Paint(g,hot,pressed==hot,timer);
        g.Restore(saved);g.Flush();
        quickSurface.Present(quickWindow,left,top,alpha);lastAlpha=alpha;
        lastHot=hot;lastPressed=pressed;lastTimer=timer;
        if(!quickVisible)Native.ShowWindow(quickWindow,Native.SW_SHOWNOACTIVATE);
        quickVisible=true;
    }
    IntPtr QuickProc(IntPtr h,uint msg,IntPtr w,IntPtr l){
        if(msg==0x21)return (IntPtr)3; // MA_NOACTIVATE
        if(msg==Native.WM_CAPTURECHANGED){pressed=-1;return IntPtr.Zero;}
        if(msg==Native.WM_RBUTTONUP){ShowContextMenu();return IntPtr.Zero;}
        if(msg==Native.WM_LBUTTONDOWN || msg==Native.WM_LBUTTONUP){
            int x=unchecked((short)l.ToInt64()),y=unchecked((short)(l.ToInt64()>>16));
            int hit=QuickBar.Hit(x/quickScale,y/quickScale);
            if(msg==Native.WM_LBUTTONDOWN){
                pressed=hit;
                if(hit>=0)Native.SetCapture(h);
            }else{
                int start=pressed;pressed=-1;
                if(start>=0)Native.ReleaseCapture();
                if(start>=0 && start==hit && quickVisible){
                    pendingClick=false;Native.KillTimer(Handle,(IntPtr)6);
                    Br.Post(new Action(delegate{Br.QuickAction(hit,St.PomoFocusMin);}));
                }
            }
            Wake();return IntPtr.Zero;
        }
        return Native.DefWindowProc(h,msg,w,l);
    }
}
