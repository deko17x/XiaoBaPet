using System;
using System.Drawing;
using System.Drawing.Drawing2D;

public sealed partial class DeskScene
{
    static readonly LinearGradientBrush Glass08 = new LinearGradientBrush(
        new Point(0,0),new Point(0,80),Geo.C(0xfffafa),Geo.C(0xc3e4ec));
    static readonly Pen Vapor08 = new Pen(Geo.C(0xb0cbd4),7){StartCap=LineCap.Round,EndCap=LineCap.Round};
    static Pen Steam08(float alpha){
        Vapor08.Color=Color.FromArgb((int)(216*alpha),Geo.C(0xb0cbd4));
        return Vapor08;
    }
    static void Pivot08(Graphics g,float x,float y,float angle,float drop){
        g.TranslateTransform(x,y+drop);
        g.RotateTransform(angle);
        g.TranslateTransform(-x,-y);
    }
    public bool HandsFree;
    bool Headset { get { return Accessory==4 || P.MusicMix>.25; } }
    public bool Listening { get { return Headset && HandsFree && ActionName=="" && S<.25; } }
    static float Wave08(double time,double period){
        return (float)(.5-.5*Math.Cos(time*2*Math.PI/period));
    }
    void Companion08(Graphics g,bool music){
        var st=g.Save();
        float scale=music?.302f:.48f;
        FillEllipse(g,MouseShadowBrush,220,373,music?66:70,7);
        g.TranslateTransform(220,374);
        g.ScaleTransform(scale,scale);
        if(music){
            g.TranslateTransform(-424,-1030);
            float swing=(float)Math.Sin(Clock*2*Math.PI/1.9);
            Music08(g,swing*(swing>0?3:2),7*swing*swing+(float)P.Beat*2,Wave08(Clock,3.5),0);
        }else{
            g.TranslateTransform(-287,-645);
            float tilt=-2*Wave08(Age,3.2), lift=Wave08(Age,3.5);
            if(ActionName=="tea") Tea08(g,tilt,0,lift,0);
            else Ramen08(g,tilt,0,lift,Wave08(Age,2.4));
        }
        g.Restore(st);
    }
}
