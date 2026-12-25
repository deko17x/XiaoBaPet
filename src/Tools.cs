// Pure GDI+ offscreen visual verification tool modes:
// --desk-check, --sheet, --anim, --props
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;

static class Tools
{
    static readonly CultureInfo inv = CultureInfo.InvariantCulture;
    static void Tap(Brain b, int vk, int flags) { b.Type(vk, flags, 0.035); }

    sealed class Script
    {
        public List<KeyValuePair<double, Action>> Steps = new List<KeyValuePair<double, Action>>();
        public Script At(double t, Action a) { Steps.Add(new KeyValuePair<double, Action>(t, a)); return this; }
    }
    sealed class Scenario { public Script S = new Script(); public double Until = 1.5; public double[] Grabs; public Action<Brain> Each; }

    static Dictionary<string, Func<Scenario>> MakeScenarios()
    {
        var d = new Dictionary<string, Func<Scenario>>();
        d["idle"] = delegate { return new Scenario { Until = 2.0 }; };
        d["typing"] = delegate { return new Scenario { Until = 1.02 }; };
        d["turbo"] = delegate { return new Scenario { Until = 1.35 }; };
        d["rub"] = delegate { return new Scenario { Until = 0.85, Each = delegate(Brain b) { b.ForceRub(0.85); } }; };
        d["music"] = delegate { return new Scenario { Until = 0.90, Each = delegate(Brain b) { b.ForceMusic(1.0, 0.72); } }; };
        d["mini"] = delegate { return new Scenario { Until = 0.55 }; };
        double[] times = { 0.51, 0.77, 0.52, 0.435, 0.57, 0.75, 0.72, 0.65, 0.85, 0.90, 0.95 };
        for (int i = 0; i < Brain.Names.Length; i++)
        {
            double duration = times[i];
            d[Brain.Names[i]] = delegate { return new Scenario { Until = duration }; };
        }
        return d;
    }

    static double[] Range(double a, double b, double step)
    {
        List<double> l = new List<double>();
        for (double t = a; t < b; t += step) l.Add(t);
        return l.ToArray();
    }

    static void Populate(string name, Scenario sc, Brain b)
    {
        switch (name)
        {
            case "typing": Typ(b, sc, "HELLOWORLD", 0.12, 0.10, 0); break;
            case "turbo": Typ(b, sc, "THEQUICKBROWNFOXJUMPSOVERTHELAZYDOG", 0.08, 0.04, 0); break;
            case "rub":
                sc.S.At(0.25, delegate { b.V.Spawn("♥", Character.Heart, 250, 52, 1.1, 22); b.V.Say("嘿嘿好舒服~", 2.2); });
                break;
            case "music":
                sc.S.At(0.25, delegate { b.V.Spawn("♪", Character.Note, 330, 74, 1.2, 24); b.V.Say("ひとりごつ♪", 2.2); });
                break;
            case "tear":
                sc.S.At(0.05, delegate { b.Trigger("tear"); b.V.Say("又删掉啦…没事的重来！", 2.2); });
                break;
            case "mini":
                b.Desk.RasterScale = 0.45;
                sc.S.At(0.25, delegate { b.Key(65, 0, 0, true); });
                break;
            case "idle":
                break;
            default:
                sc.S.At(0.05, delegate { b.Trigger(name, true); });
                break;
        }
    }

    static void Typ(Brain b, Scenario sc, string s, double t0, double interval, int flags)
    {
        for (int i = 0; i < s.Length; i++) { int vk = s[i]; double t = t0 + i * interval; sc.S.At(t, delegate { Tap(b, vk, flags); }); }
    }

    static Bitmap Grab(Brain b, double scale)
    {
        int w = (int)Math.Ceiling(Character.W * scale);
        int h = (int)Math.Ceiling(Character.H * scale);
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
        b.Desk.RasterScale = Math.Max(1.0, scale * 1.5);
        b.Desk.SetOutputSize(w,h);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Transparent);
            g.ScaleTransform((float)scale, (float)scale);
            b.Desk.Render(g, b.V, false);
        }
        return bmp;
    }

    static string CaptionFor(string name)
    {
        int index = Array.IndexOf(Brain.Names, name);
        if (index >= 0) return new[] { "摸摸头", "歪头想想", "偷偷吐舌", "开心到跳", "拍张照", "眯眼微笑", "委屈泪眼", "打哈欠", "伸个大懒腰", "端热茶歇会儿", "端碗拉面！" }[index];
        if (name == "rub") return "连续rua头(飞机耳)";
        if (name == "music") return "听歌戴耳机摇摆";
        if (name == "mini") return "小尺寸全键盘";
        if (name == "typing") return "打字联动";
        if (name == "turbo") return "高速暴走";
        return name;
    }

    static List<Bitmap> Run(string name, Scenario sc, double scale, List<string> labels)
    {
        var b = new Brain();
        Populate(name, sc, b);
        sc.S.Steps.Sort(delegate(KeyValuePair<double, Action> a, KeyValuePair<double, Action> c) { return a.Key.CompareTo(c.Key); });
        int i = 0; List<double> grabs = new List<double>(sc.Grabs ?? new double[] { sc.Until - 0.0005 });
        List<Bitmap> frames = new List<Bitmap>();
        for (double t = 0; t < sc.Until; t += 1.0 / 60)
        {
            while (i < sc.S.Steps.Count && sc.S.Steps[i].Key <= t) { sc.S.Steps[i].Value(); i++; }
            if (sc.Each != null) sc.Each(b);
            b.Frame(1.0 / 60);
            if (grabs.Count > 0 && b.T >= grabs[0]) { grabs.RemoveAt(0); frames.Add(Grab(b, scale)); labels.Add(CaptionFor(name)); }
        }
        b.Desk.Dispose();
        return frames;
    }

    static void Sheet(string path, List<Bitmap> frames, List<string> labels, int cols)
    {
        int fw = frames[0].Width, fh = frames[0].Height;
        int cw = fw, chh = fh + 24;
        int rows = (frames.Count + cols - 1) / cols;
        using (var canvas = new Bitmap(cols * cw, rows * chh, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(canvas))
        using (var bg = new SolidBrush(Color.FromArgb(0xE3, 0xEC, 0xF3)))
        using (var font = new Font("Microsoft YaHei", 13f, FontStyle.Regular, GraphicsUnit.Pixel))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            for (int i = 0; i < frames.Count; i++)
            {
                int x = (i % cols) * cw, y = (i / cols) * chh;
                g.FillRectangle(bg, x + 2, y + 24, cw - 4, chh - 26);
                g.DrawImage(frames[i], x + 2, y + 24, cw - 4, chh - 26);
                g.DrawString(labels[i], font, Brushes.Black, x + 6, y + 4);
                frames[i].Dispose();
            }
            canvas.Save(path, ImageFormat.Png);
        }
    }

    public static bool IsToolMode(string a) { return a=="--camera" || a == "--small" || a == "--looks" || a == "--desk-check" || a == "--sheet" || a == "--anim" || a == "--props"; }
    static void Check(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    static void Advance(Brain b, double seconds) { for (int i = 0; i < Math.Round(60 * seconds); i++) b.Frame(1.0 / 60); }

    static void CheckKeys()
    {
        Check(Keys.Drawn.Count == 104, "104 caps");
        var b=new Brain();
        b.BubbleMode=0;
        Advance(b,.4);
        foreach(KeyDef key in Keys.Drawn)
        {
            Check(Keys.Find(key.Vk,key.Ext)==key && key.Label.Length>0,"map "+key.Label);
            b.Key(key.Vk,0,key.Ext?1:0,true);
            Advance(b,.1);
            Check(b.Desk.KeyActive && b.Desk.P.MouthOpen==0,"mouth "+key.Label);
            foreach(KeyDef other in Keys.Drawn)
                Check(b.Desk.Down[other.Drawn]==(other==key),"switch "+key.Label);
            b.Key(key.Vk,0,key.Ext?1:0,false);
            Advance(b,.15);
            Check(!b.Desk.Down[key.Drawn],"release "+key.Label);
        }
        for(int i=65;i<=90;i++) Check(Keys.Find(i,false).Label==((char)i).ToString(),"letter");
        Check(Keys.Find(13,false)!=Keys.Find(13,true),"Enter");
        Check(Keys.Find(37,false)==Keys.Find(100,false) && Keys.Find(37,true).Cat==KeyCat.Arrow,"Num Lock");
        b.Poke(Keys.Find(97,false)); Advance(b,.05);
        Check(!b.Desk.Down[Keys.Find(49,false).Drawn] && b.Desk.Down[Keys.Find(97,false).Drawn],"pad click");
        Advance(b,.35);
        b.Key(162,29,0,true); b.Key(163,29,1,true);
        Advance(b,.1);
        Check(b.Desk.Down[Keys.Find(162,false).Drawn] && b.Desk.Down[Keys.Find(163,true).Drawn],"two Ctrl");
        b.Key(162,29,0,false); b.Key(163,29,1,false);
        for(int i=0;i<70;i++)
        {
            int vk=65+i%26;
            b.Key(vk,0,0,true); Advance(b,.035);
            b.Key(vk,0,0,false); Advance(b,.035);
            Check(b.Desk.KeyActive && b.Desk.P.MouthOpen==0,"burst");
        }
        Advance(b,1);
        Check(!b.Desk.KeyActive && b.Desk.P.MouthOpen<.18,"after burst");
        b.Desk.Dispose();
    }

    static void DeskCheck(string output)
    {
        CheckKeys();
        // The slowest idle frame can contain a down/up pair and a pointer move.
        var input=new Brain();
        input.NormalizeScreenPoint=delegate(int x,int y){return new PointF(x/1000f,y/1000f);};
        input.ForceMusic(1,.7);
        Advance(input,.5);
        input.Post(new MouseEvt{Msg=0x200,X=1,Y=1});
        input.Frame(.22);
        Check(!input.Desk.Listening && input.Desk.MousePulse>.95,"one pixel wakes listening");
        Advance(input,3.45);Check(!input.Desk.Listening,"mouse cooldown");Advance(input,.1);
        Check(input.Desk.Listening,"music restored");
        foreach(KeyDef cap in Keys.Drawn){
            input.Post(new KeyEvt{Vk=cap.Vk,Flags=cap.Ext?1:0,Down=true});
            input.Post(new KeyEvt{Vk=cap.Vk,Flags=cap.Ext?1:0,Down=false});
            input.Post(new MouseEvt{Msg=0x200,X=1,Y=1});
            input.Frame(.22);
            Check(input.Desk.Down[cap.Drawn] && input.Desk.MousePulse>.95 && !input.Desk.Listening,"fast tap + mouse "+cap.Label);
            Advance(input,.16);
            Check(!input.Desk.Down[cap.Drawn],"released "+cap.Label);
        }
        input.Key(65,0,0,true);
        for(int j=0;j<60;j++){
            input.Post(new MouseEvt{Msg=0x200,X=j,Y=0});
            input.Frame(.016);
            Check(input.Desk.Down[Keys.Find(65,false).Drawn] && input.Desk.MousePulse>.95,"simultaneous input");
        }
        Check(input.Desk.X>.03,"track pointer while holding key");
        input.Desk.Dispose();
        var music=new Brain();
        Check(music.MouseReturns && new Settings().MouseReturns,"default mouse return");
        music.MouseReturns=false;
        music.Desk.Accessory=4;
        Advance(music,.6);
        Check(music.Desk.Listening,"manual headset");
        music.Key(65,0,0,true);Advance(music,.18);
        Check(!music.Desk.Listening && music.Desk.KeyActive,"phone down");
        music.Key(65,0,0,false);Advance(music,3.55);
        Check(music.Desk.Listening,"phone back");
        for(int i=0;i<18;i++){
            music.MouseInput(0x200,i*.02,.5,0);
            music.SetCursor(200+i*2,90,true);
            music.Post(new MouseEvt{Msg=0x201});
            music.Post(new MouseEvt{Msg=0x202});
            music.Post(new MouseEvt{Msg=0x20a,Delta=120});
            Advance(music,.05);
            Check(music.Desk.Listening,"mouse must not interrupt listening");
        }
        music.Pet(220,120);Advance(music,.1);
        Check(music.Desk.Listening,"pet while listening");
        music.Key(65,0,0,true);Advance(music,4);
        Check(!music.Desk.Listening,"held key keeps desk open");
        music.Key(65,0,0,false);Advance(music,3.45);Check(!music.Desk.Listening,"long release cooldown");Advance(music,.1);
        Check(music.Desk.Listening,"release long key");
        var autoMusic=new Brain();
        autoMusic.MouseReturns=false;
        autoMusic.ForceMusic(1,.7);
        Advance(autoMusic,.25);
        Check(autoMusic.Desk.Listening,"automatic headset");
        autoMusic.Key(65,0,0,true);Advance(autoMusic,.12);
        autoMusic.Key(65,0,0,false);
        for(int i=0;i<36;i++){
            autoMusic.MouseInput(0x200,.1*i,.2,0);Advance(autoMusic,.1);
            if(i<34)Check(!autoMusic.Desk.Listening,"short typing pause");
        }
        Check(autoMusic.Desk.Listening,"mouse cannot delay automatic return");
        autoMusic.MouseReturns=true;
        autoMusic.MouseInput(0x200,-.4,.6,0); Advance(autoMusic,.35);
        Check(!autoMusic.Desk.Listening && autoMusic.Desk.M>.9,"mouse returns enabled");
        Advance(autoMusic,3.1);
        Check(!autoMusic.Desk.Listening,"await mouse idle");
        autoMusic.Key(65,0,0,true);autoMusic.Key(65,0,0,false);Advance(autoMusic,3.45);
        Check(!autoMusic.Desk.Listening,"key resets mouse cooldown");
        autoMusic.MouseInput(0x201,0,0,0);Advance(autoMusic,4);
        Check(!autoMusic.Desk.Listening,"held mouse");
        autoMusic.MouseInput(0x202,0,0,0);Advance(autoMusic,3.45);
        Check(!autoMusic.Desk.Listening,"mouse up cooldown");Advance(autoMusic,.1);
        Check(autoMusic.Desk.Listening,"resume after mouse");
        Advance(autoMusic,181);
        Check(autoMusic.Desk.Listening && !autoMusic.Acting,"music takes priority");
        autoMusic.ForceMusic(0,0);Advance(autoMusic,.5);
        Check(!autoMusic.Desk.Listening && autoMusic.Desk.S<.01 && autoMusic.Desk.B<.01,"awake after music");
        Advance(autoMusic,49);
        Check(!autoMusic.Acting,"quiet before 50s after music");
        double postMusicWait=49;
        while(!autoMusic.Acting && postMusicWait<72){Advance(autoMusic,.25);postMusicWait+=.25;}
        Check(autoMusic.Acting && postMusicWait>=50 && postMusicWait<=71.5,"idle timer after music "+postMusicWait);
        autoMusic.Key(71,0,0,true);Advance(autoMusic,.1);
        Check(!autoMusic.Acting && autoMusic.Desk.KeyActive,"key cancels idle pose");
        autoMusic.Desk.Dispose();
        var idle=new Brain();
        Advance(idle,49.0);Check(!idle.Acting,"before idle timeout");
        double idleElapsed=49.0;
        while(!idle.Acting && idleElapsed<72.0){Advance(idle,.25);idleElapsed+=.25;}
        Check(idle.Acting && idleElapsed>=50.0 && idleElapsed<=71.5,"idle ~1 minute "+idleElapsed);
        var first=idle.ActName()+idle.Stage.Name;
        Advance(idle,121.0-idleElapsed);Check(idle.Stage.Name=="long_idle" && idle.ActName()+idle.Stage.Name!=first,"long_idle at 120s");
        Advance(idle,61.0);Check(idle.Desk.S>.8,"sleep after idle actions");
        idle.MouseInput(0x200,.3,.3,0);
        double wakeWait=0;
        while(!idle.Acting && wakeWait<72.0){Advance(idle,.25);wakeWait+=.25;}
        Check(idle.Acting && wakeWait>=50.0 && wakeWait<=71.5,"wake and idle "+wakeWait);
        idle.MouseInput(0x200,.6,.4,0);Advance(idle,.1);
        Check(!idle.Acting,"mouse cancels random pose immediately");
        Advance(idle,.45);
        Check(!idle.Acting && idle.Desk.M>.9,"mouse cancels random pose");
        idle.IdleActions=false;Advance(idle,72.0);
        Check(!idle.Acting,"idle off");
        idle.Desk.Dispose();
        music.Trigger("tea",true);Advance(music,.4);
        Check(!music.Desk.Listening && music.ActName()=="tea","tea interrupts music");
        Advance(music,3.5);
        Check(music.Desk.Listening,"resume after tea");
        music.Trigger("ramen",true);Advance(music,.55);
        Check(!music.Desk.Listening && music.ActName()=="ramen","ramen interrupts music");
        Advance(music,3.6);
        Check(music.Desk.Listening,"resume after ramen");
        music.Desk.Dispose();
        foreach(int minute in new[]{0,329,330,720,1319,1320,1439})
            Check(Settings.NightAt(DateTime.Today.AddMinutes(minute))==(minute>=1320 || minute<330),"night "+minute);
        var images = new List<Bitmap>();
        var labels = new List<string>();
        for (int i = 0; i < 4; i++)
        {
            var b = new Brain(); var d = b.Desk;
            d.RasterScale = 1.25; d.Side = (i % 2) == 1; d.Square = i >= 2;
            foreach(var cap in Keys.Drawn)Check(d.Hit(d.KeyCenter(cap))==cap,"hit "+cap.Label);
            Check(d.KeyCenter(Keys.Find(32,false)).Y<d.KeyCenter(Keys.Find(116,false)).Y,"keyboard direction");
            Action<string> grab = delegate(string name) { labels.Add(name); images.Add(Grab(b, 0.72)); };
            Advance(b, 0.55); grab("纯净搭桌");
            b.Key(65, 0, 0, true); b.Key(75, 0, 0, true); Advance(b, 0.2);
            Check(d.Down[Keys.Find(65, false).Drawn] && d.Down[Keys.Find(75, false).Drawn] && d.L > .8 && d.R > .8 && d.K > 0.9, "two keys");
            grab("双键按住");
            b.Key(65, 0, 0, false); b.Key(75, 0, 0, false); Advance(b, 0.9);
            b.MouseInput(0x201, 0.4, 0.6, 0); Advance(b, 1.1);
            Check(d.M > 0.95 && d.Buttons == 1, "drag"); grab("左键拖动");
            b.MouseInput(0x202, 0.4, 0.5, 0); b.MouseInput(0x208, 0, 0, 0); Advance(b, 1.3);
            Advance(b,31.0); Check(!b.Acting,"quiet before chin");
            Check(d.B > 0.99 && d.S < 0.01, "chin"); grab("托腮");
            Advance(b,150.0); Check(d.S > 0.99, "sleep"); grab("小睡(鼻涕泡)");
            b.Desk.Dispose();
        }
        Sheet(output, images, labels, 5);
    }

    static void PropsCheck(string output)
    {
        var images = new List<Bitmap>();
        var labels = new List<string>();
        string[] title =
        {
            "经典蓝白·双爪捧相机", "樱花粉桌·带刺讨伐棒", "奶黄布丁·小八蓝围巾",
            "经典蓝白·软萌耳机", "深夜陪伴·猫耳睡衣与台灯", "深夜陪伴·睡衣与蓝围巾",
            "番茄钟专注中 (24:30)", "久坐提醒·伸懒腰+气泡", "休息时间·端拉面 & 端热茶"
        };
        int[] themes = { 0, 1, 2, 0, 0, 1, 0, 2, 1 };
        int[] accs = { 1, 2, 3, 4, 0, 3, 0, 0, 0 };
        bool[] moons = { false, false, false, false, true, true, false, false, false };
        for (int i = 0; i < title.Length; i++)
        {
            var b = new Brain();
            b.Desk.Theme = themes[i];
            b.Desk.Accessory = accs[i];
            b.LateNight = moons[i]; 
            if (i == 6) { b.PomoMode = 1; b.PomoTotal = 1500; b.PomoRemain = 1470; Advance(b, 0.55); }
            else if (i == 7) { b.Trigger("stretch", true); Advance(b, 0.85); }
            else if (i == 8) { b.Trigger("ramen", true); Advance(b, 0.90); }
            else Advance(b, 0.55);
            images.Add(Grab(b, 0.80));
            labels.Add(title[i]);
            b.Desk.Dispose();
        }
        Sheet(output, images, labels, 3);
    }

    public static int Run(string[] args)
    {
        string mode = args[0];
        if(mode=="--camera"){
            var shots=new List<Bitmap>();var titles=new List<string>();
            for(int i=0;i<6;i++){
                var b=new Brain();b.Desk.Accessory=1;
                b.Desk.Side=i==1;b.Desk.Square=i==1;b.LateNight=i==2;
                Advance(b,.65);Check(b.Desk.CameraHold>.99,"camera ready");
                if(i==3)b.Key(65,0,0,true);
                if(i==4)b.MouseInput(0x200,.3,.4,0);
                if(i==5)b.Trigger("photo",true);
                Advance(b,i==5?.68:.45);
                if(i==3 || i==4)Check(b.Desk.CameraHold<.01,"camera down");
                shots.Add(Grab(b,1));titles.Add(new[]{"双爪捧持","侧身方桌","深夜睡衣","按键","鼠标","拍照"}[i]);
                b.Desk.Dispose();
            }
            Sheet(args[1],shots,titles,3);return 0;
        }
        if (mode == "--desk-check") { DeskCheck(args[1]); return 0; }
        if(mode=="--small")
        {
            var shots=new List<Bitmap>();
            var labels=new List<string>();
            for(int i=0;i<12;i++){
                var b=new Brain();b.BubbleMode=0;b.Desk.Accessory=i<4?i+1:i>=6 && i<=7?4:i%4;
                b.LateNight=i<4 || i%4<2 || i==7;b.Desk.Side=i%2==1;b.Desk.Square=i>=8;
                Advance(b,.6); if(i>=8){ b.PomoMode=1;b.PomoTotal=1500;b.PomoRemain=1460;b.V.Say("辛苦啦！伸个大懒腰~",2.5); }
                if(i>=4){b.Key(i<8?116:97,0,0,true);Advance(b,.36);}
                shots.Add(Grab(b,.56));labels.Add(i<4?"待机":i<8?"F5":"数字区 1");
                b.Desk.Dispose();
            }
            Sheet(args[1],shots,labels,4);return 0;
        }
        if(mode=="--looks")
        {
            var shots=new List<Bitmap>();
            var labels=new List<string>();
            for(int i=0;i<6;i++){
                var b=new Brain(); b.BubbleMode=0;
                b.LateNight=i>=3;
                
                b.Desk.RasterScale=1.2;
                Advance(b,.5);
                b.Key(new[]{32,71,116}[i%3],0,0,true); Advance(b,.42);
                shots.Add(Grab(b,1.1)); b.Desk.Dispose();
                labels.Add(new[]{"日常 · 空格","日常 · G","日常 · F5","睡衣 · 空格","睡衣 · G","睡衣 · F5"}[i]);
            }
            Sheet(args[1],shots,labels,3); return 0;
        }
        if (mode == "--props") { PropsCheck(args[1]); return 0; }
        if (mode == "--sheet")
        {
            string outp = args[1];
            double scale = args.Length > 2 ? double.Parse(args[2], inv) : 0.75;
            int cols = args.Length > 3 ? int.Parse(args[3], inv) : 4;
            string filter = args.Length > 4 ? args[4] : null;
            List<Bitmap> frames = new List<Bitmap>(); List<string> labels = new List<string>();
            var map = MakeScenarios();
            if (filter != null)
            {
                foreach (string name in filter.Split(','))
                {
                    string key = name.Trim();
                    if (map.ContainsKey(key)) frames.AddRange(Run(key, map[key](), scale, labels));
                }
            }
            else
            {
                foreach (KeyValuePair<string, Func<Scenario>> kv in map) frames.AddRange(Run(kv.Key, kv.Value(), scale, labels));
            }
            Sheet(outp, frames, labels, cols);
            return 0;
        }
        if (mode == "--anim")
        {
            string name = args[1], outp = args[2];
            int cols = args.Length > 3 ? int.Parse(args[3], inv) : 4;
            double scale = args.Length > 4 ? double.Parse(args[4], inv) : 0.65;
            List<string> labels = new List<string>();
            var scenario = MakeScenarios()[name]();
            if (Array.IndexOf(Brain.Names, name) >= 0) { scenario.Until = 1.85; scenario.Grabs = Range(0.05, 1.80, 0.15); }
            var frames = Run(name, scenario, scale, labels);
            Sheet(outp, frames, labels, cols);
            return 0;
        }
        Console.WriteLine("unknown tool mode");
        return 2;
    }
}

