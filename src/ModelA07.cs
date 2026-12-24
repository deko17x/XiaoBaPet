using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// A07 coordinates. Head and body pivot independently above the back rim.
public sealed partial class DeskScene
{
    const double Unit=.46;
    double depth, lean, rotation, centre, torsoX;
    readonly double[] tipX={149,291}, tipY={269,269};

    public PointF KeyCenter(KeyDef key)
    {
        LayoutDesk();
        double u=kx-r*(key.CX-220),v=ky-r*(key.CY-226);
        return new PointF((float)(ox+xx*u+dx*v),(float)(oy+tilt*u+yy*v));
    }
    static double Depth(KeyDef key)
    {
        return key==null ? 0 : Clamp((Keys.KY+112.75-key.CY)/102.5);
    }
    static double Limit(double x,double bound){return Math.Max(-bound,Math.Min(bound,x));}
    public void TrackKeys(KeyDef left,KeyDef right,double dt)
    {
        LayoutDesk();
        PointF a=left==null ? PointF.Empty : KeyCenter(left);
        PointF c=right==null ? PointF.Empty : KeyCenter(right);
        double focus=left!=null && right!=null ? (a.X+c.X)*.5 : left!=null?a.X:right!=null?c.X:ox;
        double z=Math.Max(Depth(left),Depth(right)), f=1-Math.Exp(-dt*20);
        z=z*z*(3-2*z);
        depth=Mix(depth,z,f);
        lean=Mix(lean,Limit((focus-ox)*.44,45),f);
        rotation=Mix(rotation,Limit((focus-ox)*.063,6)*z,1-Math.Exp(-dt*14));
        double home=Side?185:220;
        for(int i=0;i<2;i++){
            int d=i*2-1;
            PointF p=i==0?a:c;
            double x=home+lean*.8+d*70;
            double y=Rim(x)+.5;
            if(!p.IsEmpty){x=p.X;y=p.Y-38*Unit;}
            tipX[i]=Mix(tipX[i],x,1-Math.Exp(-dt*24));
            tipY[i]=Mix(tipY[i],y,1-Math.Exp(-dt*24));
        }
    }

    static readonly GraphicsPath Trunk=new Geo.PB().M(266,463).C(267,515,238,546,250,710)
        .Q(450,767,650,710).C(658,547,638,516,634,463).Close().Done();
    static readonly GraphicsPath Opening=new Geo.PB().M(162,398).C(164,261,286,179,452,179)
        .C(615,179,737,272,737,401).C(737,514,609,573,451,573).C(294,573,160,513,162,398).Close().Done();
    static readonly GraphicsPath Fringe=new Geo.PB().M(231,250).C(280,199,362,179,452,179)
        .Q(597,178,670,253).Q(557,304,456,210).Q(353,301,231,250).Close().Done();

    void Chest(Graphics g,double z)
    {
        var st=g.Save();
        g.TranslateTransform((float)torsoX,(float)(centre-578*Unit));
        g.ScaleTransform((float)Unit,(float)Unit);
        var body=g.Save();
        double far=Clamp((z-.648)/.352);
        double width=(.79+.21*Clamp(z*3))*1.05*(1+.04*far*far*(3-2*far));
        g.ScaleTransform((float)width,1);
        g.TranslateTransform(-450,0);
        g.FillPath(Br(Fur),Trunk);
        g.DrawPath(Pn(Ink,15),Trunk);
        g.Restore(body);
        if(Suited && z>.84){
            FillEllipse(g,White,0,562,9,9);
            DrawEllipse(g,Ink,6,0,561,10,10);
        }
        g.Restore(st);
    }

    Geo.PB Crown(Geo.PB p,double l,double rEar)
    {
        if(Suited)return p.Q(158,244,222,199).Q(232,111+l,273,59+l).Q(286,44+l,302,57+l)
            .L(378,123).Q(456,106,531,123).L(610,55+rEar).Q(630,37+rEar,642,64+rEar)
            .Q(670,117+rEar,680,194).Q(745,241,775,320);
        return p.Q(158,245,230,211).Q(238,119+l,273,68+l).Q(281,53+l,299,66+l)
            .Q(338,90+l,374,135).Q(453,106,530,132).Q(564,90+rEar,611,60+rEar)
            .Q(627,48+rEar,637,69+rEar).Q(660,114+rEar,671,204).Q(748,253,775,320);
    }

    static readonly LinearGradientBrush HeadSky=new LinearGradientBrush(new RectangleF(145,-25,620,330),Geo.C(0x92bad8),Geo.C(0x79a6cd),83f);
    static readonly GraphicsPath HairLine=new Geo.PB().M(204,243).C(284,288,396,265,459,190).C(524,267,644,288,703,239).Done();
    static readonly GraphicsPath HairClip=new Geo.PB().M(204,243).L(145,246).L(145,-50).L(780,-50).L(780,238).L(703,239)
        .C(644,288,524,267,459,190).C(396,265,284,288,204,243).Close().Done();
    void Head(Graphics g,double z,double l,double er)
    {
        var st=g.Save();
        g.TranslateTransform(450,346);
        g.ScaleTransform(.951f,1.043f);
        g.TranslateTransform(-450,-350);
        double bend=Suited?584:584-42*Clamp((z-.08)*4);
        using(var outline=Crown(new Geo.PB().M(260,551).C(157,519,91,407,135,293),l,er)
                .C(810,450,731,519,640,551).Done())
        using(var chin=new Geo.PB().M(640,551).C(550,bend,350,bend,260,551).Done()){
            using(var fill=(GraphicsPath)outline.Clone()){
                fill.AddPath(chin,true);fill.CloseFigure();g.FillPath(Br(Fur),fill);
            }
            g.DrawPath(Pn(Ink,16),outline);
            if(Suited || z<=0)g.DrawPath(Pn(Ink,16),chin);
            else if(z<.25){
                using(var pen=new Pen(Color.FromArgb(Suited?255:(int)(255*Clamp(1-4*z)),Geo.C(Ink)),16)){
                    pen.StartCap=pen.EndCap=LineCap.Round;g.DrawPath(pen,chin);
                }
            }
        }
        var sky=HeadSky;
        {
            if(Suited){
                g.FillPath(Br(White),Opening);g.DrawPath(Pn(Ink,13),Opening);
                g.FillPath(sky,Fringe);g.DrawPath(Pn(Ink,13),Fringe);
            }else{
                using(var cap=Crown(new Geo.PB().M(135,293),l,er).Done())
                {
                    var clip=g.Save();
                    g.SetClip(HairClip,CombineMode.Intersect);g.FillPath(sky,cap);
                    g.Restore(clip);g.DrawPath(Pn(Ink,16),cap);g.DrawPath(Pn(Ink,16),HairLine);
                }
            }
        }
        g.Restore(st);
    }

    void TypingPaw(Graphics g,int d)
    {
        int i=d<0?0:1;
        double x=tipX[i],y=tipY[i];
        if(i==0){
            x=Mix(x,ox+xx*mx+dx*my,m);
            y=Mix(y,oy+tilt*mx+yy*my-15+(Buttons!=0?2:0),m);
        }
        double reach=Clamp((y-Rim(x))/36);
        double sx=hx+Limit(x+14.7*d*reach-hx,Side?69:79);
        double sy=Rim(sx)-6;
        if(Side)sy=Math.Min(sy,centre+turn*(sx-hx)-1);
        double length=Math.Min(150,Math.Max(27,Math.Sqrt((x-sx)*(x-sx)+(y-sy)*(y-sy))/Unit));
        double gap=12+reach*9;
        var st=g.Save();
        g.TranslateTransform((float)x,(float)y);
        g.RotateTransform((float)(Math.Atan2(sx-x,Math.Max(14,y-sy))*180/Math.PI));
        g.ScaleTransform((float)(Unit*d),(float)Unit);
        using(var paw=new Geo.PB().M(-gap,-length+3).C(-39,-length+12,-53,18,-15,31)
                .C(14,41,44,21,40,-11).Q(39,-length*.85,gap,-length+2).Done()){
            g.FillPath(Br(Fur),paw);g.DrawPath(Pn(Ink,14),paw);
        }
        g.Restore(st);
    }
}