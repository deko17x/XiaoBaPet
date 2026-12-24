using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Paths compiled from A08 poses.svg. Keep geometry in the preview coordinate space.
public sealed partial class DeskScene {
    static void Music08(Graphics g,float tilt,float drop,float lift,float steam)
    {
        var s0=g.Save();
            Pivot08(g,407,992,tilt,drop);
            g.FillPath(Br(0x7fa8c5),Art08[0]);
            g.DrawPath(Pn(0x392327,20),Art08[0]);
            g.FillPath(Br(0xbde5f7),Art08[1]);
            g.DrawPath(Pn(0x392327,17),Art08[1]);
            g.FillPath(Br(0xd9a9a9),Art08[2]);
            g.DrawPath(Pn(0x392327,15),Art08[2]);
            g.FillPath(Br(0xd4ebf7),Art08[3]);
            g.DrawPath(Pn(0x392327,16),Art08[3]);
            g.FillPath(Br(0xb67579),Art08[4]);
            g.DrawPath(Pn(0x392327,17),Art08[4]);
            g.FillPath(Br(0xfffbfa),Art08[5]);
            g.DrawPath(Pn(0x392327,21),Art08[5]);
            g.DrawPath(Pn(0x392327,19),Art08[6]);
            g.FillPath(Br(0x7fa8c5),Art08[7]);
            g.DrawPath(Pn(0x392327,19),Art08[7]);
            g.FillPath(Br(0xb8767c),Art08[8]);
            g.DrawPath(Pn(0x392327,17),Art08[8]);
            g.FillPath(Br(0xc4e8f8),Art08[9]);
            g.DrawPath(Pn(0x392327,17),Art08[9]);
            g.FillPath(Br(0x72b7cb),Art08[10]);
            g.DrawPath(Pn(0x392327,17),Art08[10]);
            g.DrawPath(Pn(0xffffff,17),Art08[11]);
            FillEllipse(g,0xffffff,663,391,16,13);
            FillEllipse(g,0xffffff,708,389,15,13);
            var s1=g.Save();
                g.TranslateTransform(200f,645f);
                g.ScaleTransform(.97f,1.08f);
                var s2=g.Save();
                    g.TranslateTransform(0f,0f);
                    g.RotateTransform(-12f);
                    FillEllipse(g,0xfac4ce,0,0,45,32);
                    g.DrawPath(Pn(0x392327,8),Art08[12]);
                g.Restore(s2);
            g.Restore(s1);
            var s3=g.Save();
                g.TranslateTransform(580f,608f);
                g.ScaleTransform(1.13f,1.25f);
                var s4=g.Save();
                    g.TranslateTransform(0f,0f);
                    g.RotateTransform(-12f);
                    FillEllipse(g,0xfac4ce,0,0,45,32);
                    g.DrawPath(Pn(0x392327,8),Art08[12]);
                g.Restore(s4);
            g.Restore(s3);
            g.DrawPath(Pn(0x392327,10),Art08[13]);
            g.DrawPath(Pn(0x392327,13),Art08[14]);
            var s5=g.Save();
                g.TranslateTransform(3*lift,-17*lift);
                g.FillPath(Br(0x64c8f6),Art08[15]);
                g.DrawPath(Pn(0x392327,13),Art08[15]);
                g.FillPath(Br(0xfffbfa),Art08[16]);
                g.DrawPath(Pn(0x392327,10),Art08[16]);
                g.DrawPath(Pn(0x392327,8),Art08[17]);
                g.FillPath(Br(0xffffff),Art08[18]);
                g.FillPath(Br(0xffffff),Art08[19]);
                g.FillPath(Br(0xfffbfa),Art08[20]);
                g.DrawPath(Pn(0x392327,17),Art08[20]);
            g.Restore(s5);
        g.Restore(s0);
    }
    static void Tea08(Graphics g,float tilt,float drop,float lift,float steam)
    {
        var s0=g.Save();
            Pivot08(g,277,630,tilt,0);
            g.FillPath(Br(0x7fa8c5),Art08[21]);
            g.DrawPath(Pn(0x392327,13),Art08[21]);
            g.FillPath(Br(0xfffbfa),Art08[22]);
            g.DrawPath(Pn(0x392327,13),Art08[22]);
            g.DrawPath(Pn(0x392327,11),Art08[23]);
            g.FillPath(Br(0x7fa8c5),Art08[24]);
            g.DrawPath(Pn(0x392327,12),Art08[24]);
            g.DrawPath(Pn(0x392327,10),Art08[25]);
            var s1=g.Save();
                g.TranslateTransform(115f,299f);
                g.RotateTransform(9f);
                FillEllipse(g,0xfac4ce,0,0,45,32);
                g.DrawPath(Pn(0x392327,8),Art08[12]);
            g.Restore(s1);
            var s2=g.Save();
                g.TranslateTransform(379f,331f);
                g.RotateTransform(9f);
                FillEllipse(g,0xfac4ce,0,0,45,32);
                g.DrawPath(Pn(0x392327,8),Art08[12]);
            g.Restore(s2);
            g.DrawPath(Pn(0x392327,8),Art08[26]);
            g.DrawPath(Pn(0x392327,11),Art08[27]);
            var s3=g.Save();
                g.TranslateTransform(3*lift,-17*lift);
                g.FillPath(Br(0xfffbfa),Art08[28]);
                g.DrawPath(Pn(0x392327,12),Art08[28]);
                var s4=g.Save();
                    g.TranslateTransform(190f,439f);
                    g.FillPath(Glass08,Art08[29]);
                    g.DrawPath(Pn(0x392327,12),Art08[29]);
                    g.DrawPath(Pn(0x392327,8),Art08[30]);
                g.Restore(s4);
                var s5=g.Save();
                    g.TranslateTransform(129f,472f);
                    g.FillPath(Glass08,Art08[29]);
                    g.DrawPath(Pn(0x392327,12),Art08[29]);
                    g.DrawPath(Pn(0x392327,8),Art08[30]);
                g.Restore(s5);
                var s6=g.Save();
                    g.TranslateTransform(226f,480f);
                    g.FillPath(Glass08,Art08[29]);
                    g.DrawPath(Pn(0x392327,12),Art08[29]);
                    g.DrawPath(Pn(0x392327,8),Art08[30]);
                g.Restore(s6);
                g.DrawPath(Pn(0x392327,11),Art08[31]);
                g.FillPath(Br(0xfffbfa),Art08[32]);
                g.DrawPath(Pn(0x392327,13),Art08[32]);
            g.Restore(s3);
        g.Restore(s0);
    }
    static void Ramen08(Graphics g,float tilt,float drop,float lift,float steam)
    {
        var s0=g.Save();
            Pivot08(g,277,630,tilt,0);
            g.FillPath(Br(0x7fa8c5),Art08[21]);
            g.DrawPath(Pn(0x392327,13),Art08[21]);
            g.FillPath(Br(0xfffbfa),Art08[22]);
            g.DrawPath(Pn(0x392327,13),Art08[22]);
            g.DrawPath(Pn(0x392327,11),Art08[23]);
            g.FillPath(Br(0x7fa8c5),Art08[24]);
            g.DrawPath(Pn(0x392327,12),Art08[24]);
            g.DrawPath(Pn(0x392327,10),Art08[25]);
            var s1=g.Save();
                g.TranslateTransform(115f,299f);
                g.RotateTransform(9f);
                FillEllipse(g,0xfac4ce,0,0,45,32);
                g.DrawPath(Pn(0x392327,8),Art08[12]);
            g.Restore(s1);
            var s2=g.Save();
                g.TranslateTransform(379f,331f);
                g.RotateTransform(9f);
                FillEllipse(g,0xfac4ce,0,0,45,32);
                g.DrawPath(Pn(0x392327,8),Art08[12]);
            g.Restore(s2);
            g.DrawPath(Pn(0x392327,8),Art08[26]);
            g.DrawPath(Pn(0x392327,11),Art08[27]);
            var s3=g.Save();
                g.TranslateTransform(3*lift,-17*lift);
                g.FillPath(Br(0xfffbfa),Art08[28]);
                g.DrawPath(Pn(0x392327,12),Art08[28]);
                var s4=g.Save();
                    g.TranslateTransform(0,-13*steam);
                    g.DrawPath(Steam08(steam),Art08[33]);
                g.Restore(s4);
                g.FillPath(Br(0xbde1ef),Art08[34]);
                g.DrawPath(Pn(0x392327,10),Art08[34]);
                g.FillPath(Br(0xfff5e5),Art08[35]);
                g.DrawPath(Pn(0x392327,12),Art08[35]);
                g.DrawPath(Pn(0xe78672,10),Art08[36]);
                g.FillPath(Br(0xf2bf6f),Art08[37]);
                g.DrawPath(Pn(0x392327,10),Art08[37]);
                g.FillPath(Br(0x486058),Art08[38]);
                g.DrawPath(Pn(0x392327,8),Art08[38]);
                g.FillPath(Br(0xfffaf2),Art08[39]);
                g.DrawPath(Pn(0x392327,7),Art08[39]);
                FillEllipse(g,0xf4ae46,230,439,13,12);
                g.DrawPath(Pn(0xfff1b6,7),Art08[40]);
                FillEllipse(g,0x7da976,182,447,9,6);
                FillEllipse(g,0x83ac78,255,465,8,5);
                g.FillPath(Br(0xfffbfa),Art08[41]);
                g.DrawPath(Pn(0x392327,13),Art08[41]);
            g.Restore(s3);
        g.Restore(s0);
    }
    static readonly GraphicsPath[] Art08={
        new Geo.PB().M(620,885).C(721,864,793,848,782,915).Q(777,962,626,922).Close().Done(),
        new Geo.PB().M(158,315).C(119,18,658,-7,691,284).L(589,327).C(651,119,208,71,230,317).Close().Done(),
        new Geo.PB().M(184,294).C(187,90,450,61,572,208).C(430,107,216,135,230,303).Close().Done(),
        new Geo.PB().M(115,505).C(51,403,107,255,230,291).L(223,436).Close().Done(),
        new Geo.PB().M(128,470).C(77,391,146,270,212,291).L(181,444).Close().Done(),
        new Geo.PB().M(185,406).C(51,515,41,736,202,810).Q(231,959,380,974).Q(393,1040,440,1020).Q(516,1047,483,975).C(644,967,746,872,706,747).C(792,676,786,527,722,451).L(582,308).L(285,376).Close().Done(),
        new Geo.PB().M(380,966).L(381,978).M(432,969).Q(427,1001,442,1020).Done(),
        new Geo.PB().M(135,471).Q(156,431,183,413).Q(175,354,201,290).Q(251,284,304,342).Q(388,311,451,322).Q(497,248,538,231).Q(582,267,591,310).L(572,430).Q(454,452,357,397).Q(278,495,135,471).Close().Done(),
        new Geo.PB().M(597,274).C(490,381,541,522,696,482).L(657,273).Close().Done(),
        new Geo.PB().M(673,252).C(566,257,556,489,684,485).L(733,407).Close().Done(),
        new Geo.PB().M(673,260).C(578,273,600,495,695,481).C(788,464,777,248,673,260).Close().Done(),
        new Geo.PB().M(667,386).L(663,346).L(705,342).L(709,384).Done(),
        new Geo.PB().M(-17,-9).L(-25,8).M(4,-10).L(-4,10).M(24,-9).L(16,8).Done(),
        new Geo.PB().M(275,538).L(281,536).M(437,524).L(443,525).M(373,682).L(394,683).Done(),
        new Geo.PB().M(251,597).Q(279,584,307,585).M(433,572).Q(464,564,494,574).M(338,644).Q(352,663,376,654).L(377,627).Q(375,659,405,657).Q(420,657,427,644).Done(),
        new Geo.PB().M(302,718).Q(419,699,440,714).Q(453,732,476,875).Q(476,908,359,896).Q(338,895,289,743).Q(282,725,302,718).Close().Done(),
        new Geo.PB().M(318,739).L(349,735).L(356,765).L(327,769).Close().Done(),
        new Geo.PB().M(417,741).L(441,820).Done(),
        new Geo.PB().M(355,811).L(363,793).L(377,803).L(390,791).L(403,810).Q(379,836,355,811).Close().Done(),
        new Geo.PB().M(357,821).Q(377,833,407,818).Q(396,853,357,821).Done(),
        new Geo.PB().M(235,857).C(246,886,358,893,336,835).Q(330,815,263,838).M(530,810).Q(493,817,462,814).Q(424,810,436,853).C(441,877,523,865,565,833).Done(),
        new Geo.PB().M(448,524).C(479,552,546,483,562,530).C(582,607,482,584,445,570).Close().Done(),
        new Geo.PB().M(125,154).C(2,209,-12,398,80,454).Q(95,577,228,611).Q(242,657,277,640).Q(316,654,319,615).Q(488,607,479,481).L(480,465).C(569,392,561,262,472,195).Q(318,94,125,154).Close().Done(),
        new Geo.PB().M(278,616).L(277,639).Done(),
        new Geo.PB().M(106,172).L(144,142).C(162,91,192,44,211,55).Q(238,75,257,117).Q(295,113,351,127).C(438,50,444,70,462,185).L(472,201).C(402,247,320,219,268,165).C(218,208,147,200,106,172).Close().Done(),
        new Geo.PB().M(239,117).L(257,117).Done(),
        new Geo.PB().M(191,231).L(198,231).M(304,241).L(310,242).M(239,363).L(252,364).Done(),
        new Geo.PB().M(159,275).Q(181,266,202,272).M(296,283).Q(317,282,338,297).M(211,335).Q(239,355,244,318).Q(246,356,277,341).Done(),
        new Geo.PB().M(100,470).C(52,459,43,518,99,516).Done(),
        new Geo.PB().M(-49,0).Q(-49,-23,0,-23).Q(49,-22,48,0).L(39,73).Q(36,96,20,96).Q(-34,101,-37,84).Close().Done(),
        new Geo.PB().M(-41,1).Q(-3,21,40,2).Done(),
        new Geo.PB().M(143,474).L(143,443).M(234,485).L(235,451).Done(),
        new Geo.PB().M(313,507).C(271,483,256,542,307,547).Done(),
        new Geo.PB().M(120,429).Q(110,418,120,406).Q(130,394,120,383).M(170,420).Q(160,409,170,397).Q(180,385,170,374).M(225,425).Q(215,414,225,402).Q(235,390,225,379).Done(),
        new Geo.PB().M(150,547).L(150,572).Q(185,582,220,572).L(220,547).Close().Done(),
        new Geo.PB().M(74,467).Q(90,565,186,561).Q(277,562,294,467).Close().Done(),
        new Geo.PB().M(83,491).Q(175,544,284,491).Done(),
        new Geo.PB().M(75,468).C(71,421,290,420,294,466).C(295,510,77,513,75,468).Close().Done(),
        new Geo.PB().M(108,438).L(94,405).L(140,395).L(148,431).Close().Done(),
        new Geo.PB().M(213,461).C(192,449,208,402,242,419).C(276,439,245,467,213,461).Close().Done(),
        new Geo.PB().M(120,464).Q(135,447,150,464).Q(165,481,180,464).Q(195,447,210,464).M(138,478).Q(150,465,162,478).Q(174,491,186,478).Done(),
        new Geo.PB().M(326,490).C(277,465,263,528,319,532).Done()
    };
}
