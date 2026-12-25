using System;
using System.Drawing;
using System.Drawing.Drawing2D;

public sealed partial class DeskScene
{
    // Original reference coordinate systems: 1091x1144 standing, 925x1170 airborne.
    // Leave the shoulder joins open. The paws pivot around them, not the face.
    const uint RefInk=0x392126, RefWhite=0xFFFBFC, RefBlue=0x7FA8C5;
    static void Outline(Graphics g,Geo.PB p,uint color,double pen)
    {
        using(var shape=p.Done()){
            g.FillPath(Br(color),shape);
            g.DrawPath(Pn(RefInk,pen),shape);
        }
    }
    static void Stroke(Graphics g,Geo.PB p,double width)
    {
        using(var shape=p.Done())g.DrawPath(Pn(RefInk,width),shape);
    }
    static void RefEye(Graphics g,int x,int y,bool air)
    {
        var st=g.Save();
        g.TranslateTransform(x,y);
        if(air)g.ScaleTransform(.84f,.84f);
        FillEllipse(g,RefInk,0,0,58,56);
        FillEllipse(g,White,0,-16,27,24);
        using(var shine=new Geo.PB().M(-28,24).Q(-3,33,27,24).C(22,42,-21,44,-28,24).Close().Done())
            g.FillPath(Br(White),shine);
        g.Restore(st);
    }
    static void Cheek(Graphics g,int x,int y,bool air)
    {
        var st=g.Save();
        g.TranslateTransform(x,y);
        if(air)g.ScaleTransform(.84f,.84f);
        FillEllipse(g,0xFBC6CF,0,0,93,63);
        for(int j=0;j<4;j++){
            double a=-57+j*39,h=(j==0||j==3)?15:23;
            Stroke(g,new Geo.PB().M(a+6,-h).Q(a-4,0,a-8,h),11);
        }
        g.Restore(st);
    }
    static void RefFace(Graphics g,bool air)
    {
        RefEye(g,air?337:373,air?439:428,air);
        RefEye(g,air?566:665,air?436:427,air);
        Cheek(g,air?249:236,air?522:516,air);
        Cheek(g,air?639:799,air?525:521,air);
        if(air){
            FillEllipse(g,RefInk,347,357,11,8);FillEllipse(g,RefInk,558,358,10,9);
            Outline(g,new Geo.PB().M(426,532).Q(461,514,492,532).C(494,615,424,616,426,532).Close(),0xFFC5CD,14);
            Stroke(g,new Geo.PB().M(399,516).Q(439,555,453,501).Q(466,553,507,516),15);
            Line(g,454,617,468,617,RefInk,13);
        }else{
            Line(g,390,296,401,292,RefInk,12);Line(g,649,298,661,302,RefInk,12);
            Stroke(g,new Geo.PB().M(463,526).C(479,551,523,549,518,506).C(517,548,560,554,577,535),16);
            Stroke(g,new Geo.PB().M(509,577).Q(524,591,543,580),12);
        }
    }
    static void ReferenceArms(Graphics g,bool air,double open)
    {
        for(int side=-1;side<=1;side+=2){
            var st=g.Save();
            g.TranslateTransform(air?452:525,0);g.ScaleTransform(side,1);
            g.TranslateTransform(air?257:367,air?699:747);
            g.RotateTransform((float)(35*(1-open)));
            if(air)
                Outline(g,new Geo.PB().M(-8,-29).C(30,-39,72,-86,90,-43).C(111,-3,41,32,8,40),RefWhite,24);
            else
                Outline(g,new Geo.PB().M(6,-28).C(34,-65,61,-77,84,-52).C(120,-13,46,51,7,60),RefWhite,16);
            g.Restore(st);
        }
    }
    static void Standing(Graphics g,double open)
    {
        Outline(g,new Geo.PB().M(253,970).C(187,971,117,952,128,1025).C(142,1113,266,1090,327,1024).Close(),RefBlue,16);
        var body=new Geo.PB().M(181,222).C(54,312,-18,538,96,687).L(158,808)
            .C(190,980,332,1046,449,1060).L(467,1113).L(525,1133).L(579,1113).L(601,1068)
            .C(758,1051,859,963,892,808).L(958,680).C(1048,561,1008,327,854,218).Q(527,113,181,222).Close();
        using(var shape=body.Done())g.FillPath(Br(RefWhite),shape);
        Stroke(g,new Geo.PB().M(181,222).C(54,312,-18,538,96,687),20);
        Stroke(g,new Geo.PB().M(854,218).C(1008,327,1048,561,958,680),20);
        Stroke(g,new Geo.PB().M(166,841).C(209,994,332,1046,449,1060).L(467,1113).L(525,1133).L(579,1113).L(601,1068).C(758,1051,859,963,889,831),19);
        Line(g,525,1075,525,1127,RefInk,19);
        Stroke(g,new Geo.PB().M(398,1116).Q(431,1109,467,1119).M(581,1116).Q(614,1110,638,1124),12);
        Outline(g,new Geo.PB().M(190,205).C(201,127,243,6,285,22).Q(345,39,410,116)
            .Q(518,88,624,121).Q(723,3,768,14).Q(833,33,850,204)
            .L(878,253).C(787,305,599,267,519,176).C(458,249,284,306,181,253).L(190,205),RefBlue,16);
        ReferenceArms(g,false,open);RefFace(g,false);
    }
    static void Airborne(Graphics g,double open,double lift,double kick=0)
    {
        var tail=g.Save();g.TranslateTransform(467,988);g.RotateTransform((float)((1-lift)*22));g.TranslateTransform(-467,-988);
        Outline(g,new Geo.PB().M(430,988).C(435,1057,352,1108,430,1141).C(488,1176,527,1082,504,989).Close(),RefBlue,24);
        g.Restore(tail);
        var body=new Geo.PB().M(166,246).C(28,342,44,562,132,640).L(190,738).Q(178,818,197,889)
            .C(88+6*kick,914+48*kick,132+35*kick,1007+57*kick,221,938).C(329,1023,583,1029,687,938)
            .C(776+35*kick,1007-57*kick,820+6*kick,914-48*kick,719,889).Q(734,810,718,738).L(775,640)
            .C(865,552,880,343,734,240).Q(450,152,166,246).Close();
        using(var shape=body.Done())g.FillPath(Br(RefWhite),shape);
        Stroke(g,new Geo.PB().M(166,246).C(28,342,44,562,132,640).M(775,640).C(865,552,880,343,734,240),25);
        Stroke(g,new Geo.PB().M(190,738).Q(178,818,197,889).C(88+6*kick,914+48*kick,132+35*kick,1007+57*kick,221,938)
            .C(329,1023,583,1029,687,938).C(776+35*kick,1007-57*kick,820+6*kick,914-48*kick,719,889).Q(734,810,718,738),25);
        Outline(g,new Geo.PB().M(187,224).Q(204,144,252,91).Q(294,111,351,179)
            .Q(449,154,553,180).Q(596,118,655,91).Q(688,138,710,213)
            .L(734,282).C(647,337,531,319,450,238).C(392,309,279,328,166,282).L(187,224),RefBlue,22);
        ReferenceArms(g,true,open);RefFace(g,true);
    }
    internal bool Carried;
    double pickedAt,landedAt=-10;
    internal void Carry(bool pick){
        if(pick==Carried)return;
        Carried=pick;
        if(pick)pickedAt=Clock;else landedAt=Clock;
    }
    internal bool Landing {get{return !Carried && Clock-landedAt<.46;}}
    internal double Rebound {
        get{
            if(!Landing)return 0;
            double t=Clock-landedAt;
            return 17*Math.Exp(-7.5*t)*Math.Sin(24*t);
        }
    }
    void CarriedPose(Graphics g,bool bubble){
        double t=Clock-pickedAt;
        double kick=Math.Sin(11*t), swing=5*Math.Sin(5*t)*Math.Exp(-.65*t)+1.6*Math.Sin(4*t);
        var st=g.Save();
        g.TranslateTransform(220,(float)((bubble?48:20)+3*Math.Sin(7*t)));
        g.RotateTransform((float)swing);
        float k=bubble?.275f:.296f;
        g.ScaleTransform(k,k);g.TranslateTransform(-452,0);
        Airborne(g,.78+.19*Math.Sin(6*t),.48+.46*Math.Sin(6.5*t),kick);
        g.Restore(st);
    }
    void FullPose(Graphics g,bool air,bool bubble)
    {
        double duration=air?1.36:2.15;
        double open=Clamp(Age/.26)*Clamp((duration-Age)/.28);
        double lift=air?Math.Max(Hop(.08,.61),.45*Hop(.71,.42)):0;
        double space=bubble?53:12;
        double h=air?1090:1140;
        double scale=(372-space-(air?34:0))/h;
        double foot=374-lift*34;
        FillEllipse(g,MouseShadowBrush,220,376,scale*(air?218-56*lift:172),6);
        var st=g.Save();
        g.TranslateTransform(220,(float)foot);
        if(!air)g.RotateTransform((float)(2.6*Math.Sin(Age*3.05)*open));
        double squash=air?.085*(Hop(0,.13)+Hop(.64,.12)+Hop(1.08,.15)):.032*(1-open);
        g.ScaleTransform((float)(scale*(1+squash*.55)),(float)(scale*(1-squash)));
        g.TranslateTransform(air?-452:-525,air?-1156:-1136);
        if(air)Airborne(g,open,lift);else Standing(g,open);
        g.Restore(st);
    }
}