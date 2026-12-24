// Vector lettering from A07. Curves are built once and reused at every DPI.
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
public sealed partial class DeskScene
{
    static readonly Dictionary<string, GraphicsPath> Lettering = new Dictionary<string,GraphicsPath> {
        {"0", new Geo.PB().M(5,1).C(-0.4,0.9,-0.5,11.3,5,11.3).C(10.6,11.3,10.5,1,5,1).Close().Done()},
        {"1", new Geo.PB().M(2.4,3.6).L(5.5,1).L(5.5,11).M(2.4,11).L(8,11).Done()},
        {"2", new Geo.PB().M(1.3,3.1).C(4,-1.5,12,1.8,6.3,6.4).L(1.6,10.9).L(8.8,10.9).Done()},
        {"3", new Geo.PB().M(1.8,2).C(8,-1.4,11,4.4,4.6,5.8).C(11,5.4,9,14,1.4,10).Done()},
        {"4", new Geo.PB().M(5,1).L(1,7.8).L(9,7.8).M(7.4,4).L(7.4,11).Done()},
        {"5", new Geo.PB().M(8,1).L(2,1).L(1.7,5.9).C(11,2,10.2,14,1.6,10).Done()},
        {"6", new Geo.PB().M(7.7,1.1).C(0.3,0.8,-1,12.4,5.8,11).C(11,10,8.7,3,1.7,6.5).Done()},
        {"7", new Geo.PB().M(1,1.3).L(9,1.3).Q(4.8,7,4.5,11).Done()},
        {"8", new Geo.PB().M(5,5.8).C(0.5,5.6,0.5,1,5,1).C(9.5,1,9.6,5.8,5,5.8).C(-0.3,5.8,-0.3,11.3,5,11.3).C(10.3,11.3,10.3,5.8,5,5.8).Close().Done()},
        {"9", new Geo.PB().M(2,11).C(9,11,11.4,0.3,4.2,1).C(-0.8,1.8,1.2,9,8,5.7).Done()},
        {"A", new Geo.PB().M(0.6,11).Q(2.9,1,5,1).Q(7.1,1,9.4,11).M(2,7.5).Q(5,7,8,7.5).Done()},
        {"B", new Geo.PB().M(1.5,1.6).Q(8.4,-0.6,8.4,3.4).Q(8.4,6,3,6).Q(9.2,5.5,9,8.5).Q(9,12,1.5,11).Close().Done()},
        {"C", new Geo.PB().M(8.6,2.6).C(-0.6,-4,-2,16,8.9,10).Done()},
        {"D", new Geo.PB().M(1.5,1.3).C(11.6,-0.9,11.6,13,1.5,10.9).Close().Done()},
        {"E", new Geo.PB().M(8.4,1.3).Q(4,0.9,1.8,1.6).L(1.6,10.9).Q(5,11.5,8.6,11).M(2,6).L(7,6).Done()},
        {"F", new Geo.PB().M(1.6,11).L(1.8,1.5).Q(5,0.7,8.6,1.4).M(2,6).L(7,6).Done()},
        {"G", new Geo.PB().M(8.6,2.5).C(0.5,-3.3,-3.5,14.2,8.8,10.6).L(8.8,6.6).L(5.7,6.6).Done()},
        {"H", new Geo.PB().M(1.2,1.2).L(1.2,11).M(8.7,1).L(8.7,11).M(1.2,6.4).L(8.7,6).Done()},
        {"I", new Geo.PB().M(2,1).L(8,1).M(5,1).L(5,11).M(2,11).L(8,11).Done()},
        {"J", new Geo.PB().M(3,1).L(9,1).M(7.5,1).L(7.5,8).Q(7.3,13.5,1,10).Done()},
        {"K", new Geo.PB().M(1.5,1).L(1.5,11).M(8.5,1).L(2,6).L(8.8,11).Done()},
        {"L", new Geo.PB().M(1.8,1).Q(1,8,1.8,11).L(8.4,11).Done()},
        {"M", new Geo.PB().M(0.6,11).L(1.4,1.5).Q(1.8,0.1,5,7).Q(8.3,0.2,8.7,1.4).L(9.4,11).Done()},
        {"N", new Geo.PB().M(1.2,11).L(1.2,1.6).Q(1.5,-0.3,8.5,10.7).Q(9.2,11.8,8.8,1).Done()},
        {"O", new Geo.PB().M(5,1).C(-0.4,0.9,-0.5,11.3,5,11.3).C(10.6,11.3,10.5,1,5,1).Close().Done()},
        {"P", new Geo.PB().M(1.6,11).L(1.6,1.7).C(11.2,-1.6,11.7,9,2,7).Done()},
        {"Q", new Geo.PB().M(5,1).C(-0.4,0.9,-0.5,11.2,5,11.2).C(10.6,11.2,10.5,1,5,1).Close().M(6,8).L(9.2,11.4).Done()},
        {"R", new Geo.PB().M(1.6,11).L(1.6,1.6).C(11.2,-1.6,11.2,8,2,6.8).M(4.3,7).L(8.7,11).Done()},
        {"S", new Geo.PB().M(8.2,2).C(1,-2,-0.9,5.7,5,6).C(11.6,6.6,8.6,14,1.5,10).Done()},
        {"T", new Geo.PB().M(0.8,1.5).Q(5,0.9,9.2,1.5).M(5,1.5).L(5,11).Done()},
        {"U", new Geo.PB().M(1.2,1).L(1.2,7).C(1.2,13,8.8,13,8.8,7).L(8.8,1).Done()},
        {"V", new Geo.PB().M(1,1).Q(4.1,11,5,11).Q(5.9,11,9,1).Done()},
        {"W", new Geo.PB().M(0.5,1).Q(1.5,11,2.5,11).Q(3.5,11,5,6).Q(6.6,11,7.5,11).Q(8.4,11,9.5,1).Done()},
        {"X", new Geo.PB().M(1.5,1).L(8.5,11).M(8.6,1).L(1.4,11).Done()},
        {"Y", new Geo.PB().M(1,1).L(5,6).L(9,1).M(5,6).L(5,11).Done()},
        {"Z", new Geo.PB().M(1.3,1.4).Q(5,0.7,8.7,1.4).L(1.2,10.8).Q(4,11.3,8.8,11).Done()},
    };
    static readonly GraphicsPath KeyHeart = new Geo.PB().M(0,4).C(-10,-3,-3,-8,0,-4).C(4,-8,10,-3,0,4).Close().Done();
    static readonly Font KeyFont = new Font("Comic Sans MS",14,FontStyle.Bold,GraphicsUnit.Pixel);
    static void Legend(Graphics g,string label,double w,bool hot)
    {
        uint c=hot ? White : 0x375278u;
        GraphicsPath letter;
        if(Lettering.TryGetValue(label,out letter)){
            g.ScaleTransform(.92f,1.04f);
            g.TranslateTransform(-5,-6);
            g.DrawPath(Pn(c,2.5),letter);
        }else{
            if(label=="Space") {
                g.TranslateTransform(-34,0); g.DrawPath(Pn(c,1.6),KeyHeart);
                g.TranslateTransform(68,0); g.DrawPath(Pn(c,1.6),KeyHeart);
                g.TranslateTransform(-34,0);
            }
            float size=(float)System.Math.Min(1,(w-1)/(label.Length*9.6));
            g.ScaleTransform(size,System.Math.Min(1,size*1.4f));
            g.DrawString(label, KeyFont,Br(c),0,0,centerFmt);
        }
    }
}
