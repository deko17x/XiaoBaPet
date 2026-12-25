// Behaviour layer: zero WPF dependency. Turns keyboard/mouse/audio events into expressions,
// secondary springs, continuous head-rubbing, music groove, idle progression and CN/JP bubbles.
using System;
using System.Collections.Generic;
using System.Drawing;

public sealed class KeyEvt { public int Vk, Scan, Flags; public bool Down; }
public sealed class MouseEvt { public int Msg, X, Y, Delta; }

public sealed partial class Brain
{
    public Character V = new Character();
    public Pose P = new Pose();
    public Tweens Tw = new Tweens();
    public Random Rnd = new Random();
    public double T;
    public Action<string> Log;

    public int BubbleMode = 1;       // 0=off, 1=CN+JP mix, 2=CN only
    public bool AudioEnabled = true;
    public bool MouseReturns=true, IdleActions=true;
    public bool BreakRemind = true;
    public bool LateNight = false;

    public long TodayKeys, TotalKeys, TodayClicks;

    readonly Queue<object> q = new Queue<object>(); readonly object ql = new object();
    public void Post(object e) { lock (ql) q.Enqueue(e); }

    public void Key(int vk, int scan, int flags, bool down) { OnKey(new KeyEvt { Vk = vk, Scan = scan, Flags = flags, Down = down }); }
    public void Type(int vk, int flags, double holdSeconds) { Key(vk, 0, flags, true); hold = holdSeconds; holdVk = vk; holdFlags = flags; }
    double hold; int holdVk, holdFlags;

    public Ch BodyY = new Ch(0), BodyRot = new Ch(0), FaceRot = new Ch(0), FaceX = new Ch(0), FaceY = new Ch(0),
        EarL = new Ch(0), EarR = new Ch(0), EyeWide = new Ch(0), LookX = new Ch(0), LookY = new Ch(0),
        BrowRaise = new Ch(0), BrowTilt = new Ch(0), BrowLen = new Ch(0.68f),
        MouthOpen = new Ch(0), MouthWide = new Ch(1), MouthLine = new Ch(0), Blush = new Ch(1),
        Blep = new Ch(0), Sweat = new Ch(0), Flash = new Ch(0), Turbo = new Ch(0),
        TailAmp = new Ch(1), PropL = new Ch(0), PropR = new Ch(0);

    readonly Spring earSprL = new Spring(0), earSprR = new Spring(0);
    readonly Spring leanSpr = new Spring(0), tailSpr = new Spring(0);

    struct Tg { public Ch C; public float Target, Rate; }
    readonly List<Tg> tgs = new List<Tg>();
    void Tgt(Ch c, float target, float rate)
    {
        for (int i = 0; i < tgs.Count; i++) if (tgs[i].C == c) { Tg t = tgs[i]; t.Target = target; t.Rate = rate; tgs[i] = t; return; }
        tgs.Add(new Tg { C = c, Target = target, Rate = rate });
    }

    readonly List<Coro> acts = new List<Coro>();
    sealed class FaceOv
    {
        public bool On; public int Eye, Mouth;
        public float MouthOpen, MouthWide, MouthLine, EyeOpen, BrowRaise, BrowTilt, BrowLen, Blush, EarL, EarR, LookX, LookY, FaceRot, Lean, TailAmp;
    }
    FaceOv F = new FaceOv();
    int curEye = Character.EyeDot, curMouth = Character.MOmega;

    readonly HashSet<long> held = new HashSet<long>();
    readonly HashSet<int> poked = new HashSet<int>();
    readonly List<KeyDef> heldL = new List<KeyDef>(), heldR = new List<KeyDef>();
    readonly List<double> keyTimes = new List<double>(), backTimes = new List<double>(), globalClicks = new List<double>();
    readonly List<object[]> releaseQueue = new List<object[]>();
    KeyDef lastL, lastR, lastKeyPos;
    double lastKeyboard=-99, lastPointer=-99;
    double lastLT = -9, lastRT = -9, lastKeyT = -99, lastInputT = -0.001;
    bool lastWasL, shiftL, shiftR;
    int sinceEnter, burst;
    double activeAccum, lastBreakRemindT = -9999;

    readonly Dictionary<string, double> said = new Dictionary<string, double>();
    double lastBubbleT = -10;
    bool wasSleeping;

    // Direction 2: Pomodoro & gentle break routine state
    public int PomoMode;          // 0=Off, 1=Focus, 2=Break
    public double PomoRemain, PomoTotal;
    int pomoFocusSec = 1500, pomoBreakSec = 300;
    bool breakUseRamen;
    string queuedAct;
    double queuedAt;

    double squash, squashV, nod, nodV, blinkT, nextBlink, twL, twR, nextTwL, nextTwR, wanderX, wanderY, nextWander;
    double cursorChanged = -10;
    bool blinking, doubleBlink, hover;
    double curX, curY, glanceX, glanceY, glanceUntil, arrowUntil;
    int arrowDir;
    double rubHeat, lastRubHeartT = -10, lastRubBubbleT = -20;
    double armLX, armLY, armRX, armRY, armLPress, armRPress, blepUntil;
    double nextDrowsyYawn = 105;

    double musicActiveSec, musicMix, audioSmooth, beatEnv, prevPeak, lastNoteT = -10, musicBubbleT = -60;
    public bool MusicPlaying { get { return musicMix > 0.25; } }

    readonly double[] capUntil=new double[Keys.Drawn.Count];

    public readonly DeskScene Desk = new DeskScene();
    double lastMouse = -10, lastScroll = -10, mx, my, scroll;
    readonly double[] flashUntil = new double[3];
    int buttons;

    public Func<int, int, PointF> NormalizeScreenPoint;
    public Func<int, int, PointF> ScreenToCanvas;
    public Func<double, double, bool> IsCanvasHit;
    public bool ClickThroughState;

    public void MouseInput(int msg, double x, double y, int delta)
    {
        SongInput();
        lastPointer=T;
        if (msg == 0x202 || msg == 0x205 || msg == 0x208) { int up = 1 << ((msg - 0x201) / 3); if ((buttons & up) == 0) return; }
        if (msg == 0x20a) { scroll = Math.Sign(delta); lastScroll = T; }
        else if (msg >= 0x201 && msg <= 0x208)
        {
            int i = (msg - 0x201) / 3, flag = 1 << i;
            if ((msg - 0x201) % 3 == 0) { buttons |= flag; flashUntil[i] = T + 0.115; TodayClicks++; }
            else buttons &= ~flag;
        }
        lastInputT = lastMouse = T; mx = x; my = y;
    }

    public void UpdateAudio(float peak, double dt)
    {
        if (!AudioEnabled)
        {
            musicActiveSec = 0;
            musicMix = Smooth(musicMix, 0, dt, 0.15);
            audioSmooth = Smooth(audioSmooth, 0, dt, 0.15);
            beatEnv = Smooth(beatEnv, 0, dt, 0.12);
            prevPeak = 0;
            return;
        }
        audioSmooth = Smooth(audioSmooth, peak, dt, peak > audioSmooth ? 0.04 : 0.18);
        double rise = peak - prevPeak;
        prevPeak = peak;
        if (rise > 0.05 && peak > 0.08) beatEnv = Math.Min(1.0, beatEnv + rise * 4.2);
        beatEnv *= Math.Exp(-dt * 6.5);

        if (audioSmooth > 0.024) musicActiveSec = Math.Min(2,musicActiveSec+dt);
        else musicActiveSec = Math.Max(0, musicActiveSec - dt * 1.4);

        bool groove = musicActiveSec > 0.45 && (T - lastKeyT > 0.4 || held.Count == 0);
        musicMix = Smooth(musicMix, groove ? 1.0 : 0.0, dt, groove ? 0.25 : 0.35);

        if (musicMix > 0.55 && Desk.Listening && T - lastNoteT > (beatEnv > 0.45 ? 0.55 : 1.15))
        {
            lastNoteT = T;
            V.Spawn(Rnd.NextDouble() < 0.5 ? "♪" : "♫", Character.Note, 326 + Rnd.NextDouble() * 30, 74 + Rnd.NextDouble() * 24, 1.15, 20 + beatEnv * 4);
            if (T - musicBubbleT > 95 && Rnd.NextDouble() < 0.32)
            {
                musicBubbleT = T;
                Bubble("这首歌好好听~", "哼哼哼♪", "ひとりごつ♪");
            }
        }
    }

    public void ForceMusic(double mix, double beat)
    {
        musicMix = mix; beatEnv = beat; musicActiveSec = mix > 0.5 ? 2 : 0;
    }
    public void ForceRub(double heat) { rubHeat = heat; }

    static double Smooth(double a, double b, double dt, double tau) { return a + (b - a) * (1 - Math.Exp(-dt / tau)); }

    public bool LocalMouseHeld;
    void UpdateDesk(double dt)
    {
        if (held.Count > 0 || buttons != 0) lastInputT = T;
        double idle = (held.Count > 0 || buttons != 0) ? 0 : T - lastInputT;
        bool typing = T-lastKeyT<.18 || held.Count>0;
        bool mouseActive = buttons != 0 || T-lastMouse < .9;
        bool moving = !typing && mouseActive;
        var d = Desk;
        d.HandsFree = held.Count==0 && T-lastKeyboard>=3.5 &&
            (!MouseReturns || (buttons==0 && !LocalMouseHeld && T-lastPointer>=3.5));
        d.CameraHold=Smooth(d.CameraHold,d.Accessory==1 && !typing && !mouseActive && idle<30 && ActName()=="" ? 1 : 0,dt,.065);
        d.KeyActive = held.Count > 0 || T - lastKeyT < 0.65;
        d.Clock = T; d.P = P; d.Age = T - began; d.ActionName = ActName();
        d.M = Smooth(d.M, moving ? 1 : 0, dt, 0.065);
        d.K = Smooth(d.K, typing ? 1 : 0, dt, 0.048);
        if (MusicAvailable) idle=0;
        d.B = Smooth(d.B, !idlePlaying && idle >= 30 ? 1 : 0, dt, 0.16);
        d.S = Smooth(d.S, idle >= 180 ? 1 : 0, dt, 0.175);
        d.PomoMode = PomoMode; d.PomoRemain = PomoRemain; d.PomoTotal = PomoTotal;

        bool sleepingNow = d.S > 0.72;
        if (sleepingNow && !wasSleeping && Cool("sleep", 90))
            Bubble("Zzz…", "先眯一小会儿…", "すやぁ…", false);
        wasSleeping = sleepingNow;

        double drowsyTarget = (idle >= 150 && idle < 180 && acts.Count == 0) ? Math.Min(1, (idle - 150) / 25.0) : 0;
        P.Drowsy = Smooth(P.Drowsy, drowsyTarget, dt, 0.25);
        if (idle >= 153 && idle < 174 && acts.Count == 0 && T > nextDrowsyYawn)
        {
            nextDrowsyYawn = T + 20 + Rnd.NextDouble() * 10;
            double stamp=lastInputT;
            Trigger("yawn", true);
            lastInputT=stamp;
        }
        if (idle < 5) nextDrowsyYawn = T + 155;

        double sum = d.M + d.K + d.B; if (sum > 1) { d.M /= sum; d.K /= sum; d.B /= sum; }
        d.MousePulse=Math.Max(0, Math.Min(1, (.26-(T-lastMouse))/.18));
        d.X = Smooth(d.X, mouseActive ? mx : 0, dt, 0.075);
        d.Y = Smooth(d.Y, mouseActive ? my : 0.2, dt, 0.075);
        d.Buttons = buttons;
        for (int i = 0; i < 3; i++) if (T < flashUntil[i]) d.Buttons |= 1 << i;
        d.Scroll = T - lastScroll < 0.18 ? scroll * 2 : 0;
        d.R = Math.Max(heldR.Count > 0 ? 0.84 : 0, Math.Max(0, Math.Min(1, 1.6 - (T - lastRT) * 7)));
        d.L = Math.Max(heldL.Count > 0 ? 0.84 : 0, Math.Max(0, Math.Min(1, 1.6 - (T - lastLT) * 7)));
        d.Speed = Smooth(d.Speed, typing && burst > 1 ? 1 : 0, dt, 0.1);
        d.LateNight = LateNight;
        // Keep a short tap visible even when press and release arrive in one frame.
        var left = LastHeld(heldL) ?? (T-lastLT < .18 ? lastL : null);
        var right = LastHeld(heldR) ?? (T-lastRT < .18 ? lastR : null);
        // Two held keys on the same half can still share both paws.
        var pair = left==null ? heldR : right==null ? heldL : null;
        if(pair!=null && pair.Count>=2){
            var first=pair[pair.Count-2]; var second=pair[pair.Count-1];
            left=first.CX>second.CX?first:second;
            right=left==first?second:first;
            d.L=d.R=.9;
        }
        d.TrackKeys(typing ? left : null, typing ? right : null, dt);

    }

    public Brain()
    {
        armLX = 173; armLY = 181; armRX = 267; armRY = 181;
        nextBlink = 1.5; nextTwL = 3; nextTwR = 6; nextWander = 2;
    }

    void Drain()
    {
        while (true)
        {
            object e; lock (ql) { if (q.Count == 0) break; e = q.Dequeue(); }
            try
            {
                if(e is Action)((Action)e)();
                else if (e is KeyEvt) OnKey((KeyEvt)e);
                else if (e is MouseEvt) OnGlobalMouse((MouseEvt)e);
            }
            catch (Exception ex) { if (Log != null) Log("ev err " + ex.Message); }
        }
    }

    void OnKey(KeyEvt e)
    {
        SongInput();
        lastKeyboard=T;
        bool ext = (e.Flags & 1) != 0;
        if (e.Vk == 0x10 || e.Vk == 0xA0) shiftL = e.Down;
        if (e.Vk == 0xA1) shiftR = e.Down;

        long id = ((long)e.Vk << 1) | (ext ? 1L : 0L);
        KeyDef k = Keys.Find(e.Vk, ext);
        if (!e.Down)
        {
            if (held.Remove(id)) lastInputT = T;
            if (k != null)
            {
                KeyDef rel = k.Alias ?? k;
                if (k.Left) heldL.RemoveAll(delegate(KeyDef x) { return x == rel; });
                else heldR.RemoveAll(delegate(KeyDef x) { return x == rel; });
            }
            return;
        }
        if (Keys.IsIgnorable(e.Vk)) return;
        if (held.Contains(id)) return;
        held.Add(id);

        TodayKeys++;
        TotalKeys++;

        double idleBefore = T - lastInputT;
        CancelActs();
        lastInputT = T; lastKeyT = T;
        if (idleBefore > 3) { sinceEnter = 0; burst = 0; }
        keyTimes.Add(T); while (keyTimes.Count > 0 && T - keyTimes[0] > 2.0) keyTimes.RemoveAt(0);
        burst++;

        if (e.Vk >= 0x20 && e.Vk <= 0xDE) sinceEnter++;

        bool left = k != null ? k.Left : !lastWasL;
        KeyDef pos = k != null ? (k.Alias ?? k) : null;
        lastWasL = left; lastKeyPos = pos;
        if (left) { if (pos != null) { heldL.Add(pos); lastL = pos; } lastLT = T; }
        else { if (pos != null) { heldR.Add(pos); lastR = pos; } lastRT = T; }
        if (pos != null && pos.Drawn >= 0) capUntil[pos.Drawn] = T + 0.13;

        squashV -= 1.0 + Rnd.NextDouble() * 0.35;
        nodV += 68;

        earSprL.Impulse(left ? -18 : 8);
        earSprR.Impulse(left ? 8 : -18);
        leanSpr.Impulse(left ? -20 : 20);

        if (LateNight && Cool("latenight", 480))
            Bubble("穿好睡衣陪你啦~", "这么晚啦，早点睡哦…", "ねむいけど、がんばろ…", false);

        bool eight=(e.Vk==0x38 && !shiftL && !shiftR) || e.Vk==0x68;
        eights=eight?(T-lastEight<1.5?eights+1:1):0;
        lastEight=T;
        if(eights==3){eights=0;Tease("easter1");return;}
        if (TodayKeys==100 || TodayKeys==500 || TodayKeys%1000==0)
        {
            Tease("easter1");
            Bubble("今天敲满 " + TodayKeys + " 下啦！", "太能干啦！", "やったー！", true);
            return;
        }
        else if (Cps() > 7.2 && Cool("turbo", 45))
        {
            Bubble("好快好快！加油！", "哒哒哒冲呀！", "すごいっ！", false);
        }

        Special(k, e);
    }

    void Special(KeyDef k, KeyEvt e)
    {
        bool shift = shiftL || shiftR;
        switch (k != null ? k.Cat : KeyCat.Normal)
        {
            case KeyCat.Enter:
                if (sinceEnter >= 10 && Cool("enter", 28))
                {
                    Trigger("celebrate");
                    Bubble("搞定啦！", "太棒啦~", "やったー！");
                }
                else Tw.To(BodyY, -5, 0.09f, Geo.Ease.Out);
                sinceEnter = 0; break;
            case KeyCat.Backspace:
                backTimes.Add(T);
                backTimes.RemoveAll(delegate(double t) { return T - t > 2.5; });
                if (BackRecent() >= 5 && Cool("oops_tear", 16))
                {
                    Trigger("tear");
                    Bubble("又删掉啦…没事的重来！", "呜哇写错了", "なんとかなれー！");
                }
                else if (BackRecent() >= 3 && Cool("oops_blep", 20))
                    Trigger("blep", true);
                break;
            case KeyCat.Arrow:
                arrowDir = k.Group; arrowUntil = T + 0.7; break;
            case KeyCat.Function:
            case KeyCat.Caps:
                twL = twR = 1; break;
        }
        if (e.Vk == 0x2C && Cool("shot", 4)) { Trigger("photo"); Bubble("茄子~拍好啦！", "咔嚓！留念~", "パシャッ♪"); }
        else if (e.Vk == 0xBF && shift && Cool("qm", 8)) { Trigger("think"); Bubble("嗯？这是什么呀…", "原来如此？", "…ってコト！？"); }
        else if (e.Vk == 0x31 && shift && Cool("bang", 10)) { Trigger("celebrate"); Bubble("好厉害！", "冲呀！", "すごいっ！"); }
        else if (e.Vk == 0x38 && !shift && Cool("hachi", 25)) { Trigger("pet"); Bubble("叫我小八吗~", "嘿嘿♪", "えへへ♪"); }
    }

    void OnGlobalMouse(MouseEvt e)
    {
        bool leaveEgg=e.Msg==0x200 && (Stage.Name=="easter1" || (Stage.Name=="easter2" && !rubDone));
        if(Stage.Active && (leaveEgg || e.Msg==0x201 || e.Msg==0x204 || e.Msg==0x207 || e.Msg==0x20a))CancelActs();
        SongInput();
        if (listening && !ClickThroughState && ScreenToCanvas!=null && IsCanvasHit!=null){
            var pt=ScreenToCanvas(e.X,e.Y);
            if(IsCanvasHit(pt.X,pt.Y) && (e.Msg==0x200 || e.Msg==0x201 || e.Msg==0x204 || e.Msg==0x207))return;
        }
        if((e.Msg==0x202 || e.Msg==0x205 || e.Msg==0x208) && (buttons & (1<<((e.Msg-0x201)/3)))==0)return;
        lastPointer=T;
        if (e.Msg == 0x200)
        {
            if (NormalizeScreenPoint != null)
            {
                PointF np = NormalizeScreenPoint(e.X, e.Y);
                lastInputT = lastMouse = T; mx = np.X; my = np.Y;
            }
            return;
        }
        if (e.Msg == 0x202 || e.Msg == 0x205 || e.Msg == 0x208 || e.Msg == 0x20a)
        {
            PointF np = NormalizeScreenPoint != null ? NormalizeScreenPoint(e.X, e.Y) : new PointF(0, 0);
            MouseInput(e.Msg, np.X, np.Y, e.Delta);
            return;
        }
        if (e.Msg == 0x201 || e.Msg == 0x204 || e.Msg == 0x207)
        {
            PointF cp = ScreenToCanvas != null ? ScreenToCanvas(e.X, e.Y) : new PointF(e.X, e.Y);
            bool inside = !ClickThroughState && IsCanvasHit != null && IsCanvasHit(cp.X, cp.Y);
            if (!inside)
            {
                PointF np = NormalizeScreenPoint != null ? NormalizeScreenPoint(e.X, e.Y) : new PointF(0, 0);
                MouseInput(e.Msg, np.X, np.Y, 0);
                globalClicks.Add(T); while (globalClicks.Count > 0 && T - globalClicks[0] > 2.0) globalClicks.RemoveAt(0);
                if (!Desk.Listening && globalClicks.Count >= 6 && Cool("curious", 10))
                {
                    Trigger("think");
                    Bubble("嗯？这是在点什么呀？", "好忙呀~", "…ってコト！？");
                    return;
                }
                glanceX = cp.X; glanceY = cp.Y; glanceUntil = T + 0.8;
                twL = Math.Max(twL, 0.7); twR = Math.Max(twR, 0.7);
            }
        }
    }

    public void SetCursor(double x, double y, bool onStage)
    {
        double moveDist = Math.Abs(x - curX) + Math.Abs(y - curY);
        if (hover && moveDist > 0.25) cursorChanged = T;
        curX = x; curY = y;
        double dx = x - Character.CX, dy = y - Character.CY;
        bool over = onStage && dx * dx + dy * dy < Character.R * Character.R * 1.25;
        bool overHead = onStage && dx * dx < 95 * 95 && y >= 25 && y <= 145;
        CheckRub(overHead,moveDist);
        if (overHead && moveDist > 1.2 && moveDist < 48 && acts.Count == 0 && (T - lastKeyT > 0.5))
        {
            rubHeat = Math.Min(1.0, rubHeat + Math.Min(0.14, moveDist * 0.012));
            if(!Stage.Active)lastInputT=T;
            if (rubHeat > 0.72 && T - lastRubBubbleT > 18)
            {
                lastRubBubbleT = T;
                Bubble("嘿嘿好舒服~", "再摸摸~", "えへへ♪");
            }
        }
        if (hover != over) cursorChanged = T;
        hover = over;
    }

    public void Pet(double x, double y)
    {
        lastInputT = T; TodayClicks++;
        if (MusicAvailable && !Acting) { SwitchSong(); V.Spawn("♥", Character.Heart, Character.CX, 48, 1.05, 19); return; }
        rubHeat = Math.Max(rubHeat, 0.5);
        Trigger("pet");
        if (Rnd.NextDouble() < 0.65) Bubble("嘿嘿好舒服~", "再摸摸~", "えへへ♪");
    }

    public void Poke(KeyDef k)
    {
        lastKeyboard = lastInputT = lastKeyT = T; TodayClicks++; CancelActs();
        squashV -= 0.7;
        if (k.Left) { heldL.Add(k); lastL = k; lastLT = T; }
        else { heldR.Add(k); lastR = k; lastRT = T; }
        poked.Add(k.Drawn); releaseQueue.Add(new object[] { T + 0.16, k });
    }

    public void WheelBounce() { lastInputT = T; Tw.To(BodyY, -6, 0.07f, Geo.Ease.Out); }

    bool Cool(string name, double secs)
    {
        double last; if (said.TryGetValue(name, out last) && T - last < secs) return false;
        said[name] = T; return true;
    }

    public void Bubble(string cn1, string cn2, string jp) { Bubble(cn1, cn2, jp, false); }

    public void Bubble(string cn1, string cn2, string jp, bool force)
    {
        if (BubbleMode == 0) return;
        if (!force && T - lastBubbleT < 5.5) return;
        lastBubbleT = T;
        string pick;
        double r = Rnd.NextDouble();
        if (BubbleMode == 1 && !string.IsNullOrEmpty(jp) && r < 0.27) pick = jp;
        else if (!string.IsNullOrEmpty(cn2) && r > 0.62) pick = cn2;
        else pick = cn1;
        V.Say(pick, force ? 2.6 : 2.3);
    }

    public void SayForAction(string name, bool force)
    {
        switch (name)
        {
            case "pet": Bubble("嘿嘿好舒服~", "再摸摸~", "えへへ♪", force); break;
            case "think": Bubble("嗯？这是什么呀…", "原来如此？", "…ってコト！？", force); break;
            case "blep": Bubble("略略略~", "咦，手滑啦~", "てへっ♪", force); break;
            case "celebrate": Bubble("搞定啦！", "太棒啦~", "やったー！", force); break;
            case "photo": Bubble("茄子~拍好啦！", "咔嚓！留念~", "パシャッ♪", force); break;
            case "smile": Bubble("今天也要开心呀~", "有我陪着你呢！", "うれしいな♪", force); break;
            case "tear": Bubble("又删掉啦…没事的重来！", "呜哇写错了", "なんとかなれー！", force); break;
            case "yawn": Bubble("呼…有点困了…", "打个大哈欠~", "ふぁぁ…", force); break;
            case "stretch": Bubble("辛苦啦！伸个大懒腰~", "活动一下肩膀吧！", "うーんっ、おつかれさま♪", force); break;
            case "tea": Bubble("歇一会儿喝口热茶吧~", "喝口水润润喉~", "お茶にしよ♪", force); break;
            case "ramen": Bubble("休息时间！来碗拉面吧~", "干完这波吃顿好的！", "ラーメン食べよ♪", force); break;
        }
    }

    public void StartPomodoro(int focusMinutes, int breakMinutes)
    {
        pomoFocusSec = Math.Max(60, focusMinutes * 60);
        pomoBreakSec = Math.Max(60, breakMinutes * 60);
        PomoMode = 1;
        PomoTotal = pomoFocusSec;
        PomoRemain = pomoFocusSec;
        queuedAct = null;
        Trigger("smile");
        Bubble("开始专注 " + focusMinutes + " 分钟，我陪你！", "一起加油冲呀！", "がんばろー！", true);
    }

    public void StopPomodoro()
    {
        PomoMode = 0;
        PomoRemain = 0;
        PomoTotal = 0;
        queuedAct = null;
        Bubble("番茄钟先收起来啦~", "随时再叫我哦", "", true);
    }

    public void TriggerBreakRoutine()
    {
        string next = breakUseRamen ? "ramen" : "tea";
        breakUseRamen = !breakUseRamen;
        Trigger("stretch", true);
        queuedAct = next;
        queuedAt = T + 2.15;
    }

    public static readonly string[] Names = { "pet", "think", "blep", "celebrate", "photo", "smile", "tear", "yawn", "stretch", "tea", "ramen" };
    double began;
    public string ActName() { return acts.Count == 0 ? "" : acts[0].Tag; }
    public bool IsAct(string name) { return name == ActName(); }

    public void CancelActs()
    {
        motionArmed=false;automatic=idlePlaying=listening=false;
        Stage.Dispose();
        if (acts.Count == 0) return;
        armLX = P.ArmLX; armLY = P.ArmLY; armRX = P.ArmRX; armRY = P.ArmRY;
        BodyY.V = (float)P.BodyY;
        acts.Clear(); F.On = false; V.ClearParticles(); blepUntil = 0;
        Tw.Kill(BodyY); Tw.Kill(Flash); Flash.V = 0;
    }

    public void Trigger(string name) { Trigger(name, false); }

    public void Trigger(string name, bool withBubble)
    {
        if (Array.IndexOf(Names, name) < 0) return;
        CancelActs(); lastInputT = began = T;
        nextBlink = Math.Max(nextBlink, T + 2.05);
        nextTwL = Math.Max(nextTwL, T + 1.9); nextTwR = Math.Max(nextTwR, T + 1.9);
        F = new FaceOv { On = true, EyeOpen = 1, MouthWide = 1, BrowLen = 0.68f, Blush = 1, TailAmp = 1 };
        acts.Add(new Coro(Play(name), name));
        if (withBubble) SayForAction(name, true);
        if (Log != null) Log("act " + name);
    }

    IEnumerator<object> Play(string a)
    {
        switch (a)
        {
            case "smile":
                F.Eye = Character.EyeHappy; F.Blush = 1.35f; F.TailAmp = 1.5f;
                yield return 1.82f; break;
            case "pet":
                F.EarL = -1.0f; F.EarR = -0.95f; F.Lean = -3; F.Eye = Character.EyeHappy; F.Blush = 1.85f;
                Tw.To(BodyY, 4, 0.14f, Geo.Ease.InOut); yield return 0.14f;
                F.MouthOpen = 0.65f; F.MouthWide = 1.1f; F.TailAmp = 2.0f; F.EarL = -0.82f; F.EarR = -0.86f;
                Tw.To(BodyY, -3, 0.22f, Geo.Ease.OutBack); V.Spawn("♥", Character.Heart, 290, 52, 1.15, 22);
                yield return 0.26f; F.Lean = 2.5f;
                V.Spawn("♥", Character.Heart, 314, 74, 1.05, 16);
                yield return 0.34f; F.MouthOpen = 0.2f; F.Lean = -2; yield return 0.34f;
                F.MouthOpen = 0; F.Lean = 0; F.EarL = F.EarR = 0; yield return 0.24f; break;
            case "think":
                F.LookX = 0.9f; F.LookY = -0.8f; F.BrowTilt = 0.7f; yield return 0.16f;
                F.Lean = 6; F.FaceRot = 2.5f; F.MouthWide = 0.84f; F.EarL = -0.65f; F.EarR = 0.55f;
                V.Spawn("？", Character.QMark, 328, 66, 1.45, 30); yield return 0.72f;
                F.LookX = -0.7f; F.MouthWide = 1.05f; F.EarL = 0.4f; F.EarR = -0.15f; F.Lean = 3;
                yield return 0.52f; F.Lean = 0; F.FaceRot = 0; F.LookX = F.LookY = 0; yield return 0.32f; break;
            case "blep":
                F.EarL = 0.65f; F.LookX = -0.75f; F.LookY = 0.22f; F.Blush = 1.55f;
                yield return 0.16f; blepUntil = T + 0.92; F.TailAmp = 1.7f;
                F.Lean = 4f; F.MouthWide = 0.9f; F.LookX = -0.35f;
                yield return 0.44f; F.Eye = Character.EyeHappy; F.LookY = 0;
                V.Spawn("♪", Character.Note, 322, 74, 0.95, 22);
                yield return 0.26f; F.Lean = -2; F.EarR = 0.75f; F.EarL = -0.2f;
                yield return 0.36f; F.Eye = Character.EyeDot; yield return 0.22f; break;
            case "celebrate":
                F.EarL = F.EarR = -0.5f; F.Eye = Character.EyeSparkle; F.Blush = 1.7f;
                Tw.To(BodyY, 5, 0.13f, Geo.Ease.InOut); yield return 0.13f;
                F.MouthOpen = 1; F.MouthWide = 1.15f; F.TailAmp = 2.2f; F.Lean = -2; F.EarL = F.EarR = 0.85f;
                V.Spawn("✦", Character.Star, 84, 58, 1.1, 26); V.Spawn("✦", Character.Star, 354, 56, 0.98, 22);
                yield return 0.50f; squashV = -1.2; F.Lean = 2; twR = 1;
                V.Spawn("✦", Character.Star, 368, 92, 0.88, 18); yield return 0.38f;
                squashV = -0.7; F.Lean = 0; F.MouthOpen = 0.3f; yield return 0.36f; break;
            case "photo":
                F.LookX = 0.4f; F.LookY = 0.5f; F.Lean = -2; yield return 0.26f;
                F.LookX = F.LookY = 0; F.EarL = 0.6f; yield return 0.24f;
                // Gentle brief camera flash twinkle (no giant white circle!)
                Tw.To(Flash, 0.85f, 0.045f, Geo.Ease.Linear); Tw.To(BodyY, -3, 0.08f, Geo.Ease.Out);
                V.Spawn("✦", Character.Star, 314, 92, 0.85, 22); yield return 0.08f;
                Tw.To(Flash, 0, 0.22f, Geo.Ease.Out); F.Lean = 1;
                F.Eye = Character.EyeSparkle; F.MouthOpen = 0.45f; yield return 0.56f;
                F.Eye = Character.EyeDot; F.MouthOpen = 0; F.LookY = 0.7f; F.LookX = 0.4f; yield return 0.54f; break;
            case "tear":
                F.Eye = Character.EyeTear; F.BrowTilt = 0.95f; F.BrowRaise = 0.25f;
                F.EarL = -0.82f; F.EarR = -0.82f; F.Blush = 1.45f; F.Mouth = Character.MLine; F.MouthLine = -0.65f;
                yield return 0.48f; F.Lean = -1.8f; yield return 0.48f; F.Lean = 1.8f;
                yield return 0.48f; F.Lean = 0; yield return 0.42f; break;
            case "yawn":
                F.Eye = Character.EyeSleepy; F.Mouth = Character.MO; F.MouthOpen = 0.95f;
                F.EarL = -0.4f; F.EarR = -0.4f; F.Lean = -1;
                yield return 0.28f; F.Eye = Character.EyeSleep; yield return 0.82f;
                F.MouthOpen = 0.35f; F.Mouth = Character.MOmega; yield return 0.40f;
                F.Eye = Character.EyeDot; F.EarL = F.EarR = 0; yield return 0.28f; break;
            case "stretch":
                F.Eye = Character.EyeHappy; F.Blush = 1.45f; F.EarL = F.EarR = 0.65f; F.TailAmp = 1.7f;
                V.Spawn("♪", Character.Note, 326, 62, 1.15, 22);
                yield return 0.45f; F.Lean = -2.2f; yield return 0.72f; F.Lean = 2.2f;
                V.Spawn("✦", Character.Star, 92, 62, 1.0, 20);
                yield return 0.68f; F.Lean = 0; F.EarL = F.EarR = 0; yield return 0.30f; break;
            case "tea":
                F.Eye = Character.EyeHappy; F.Blush = 1.55f; F.TailAmp = 1.5f;
                V.Spawn("♪", Character.Note, 322, 68, 1.2, 20);
                yield return 1.0f; F.Lean = -1.6f; yield return 1.1f; F.Lean = 1.6f;
                yield return 0.8f; F.Lean = 0; yield return 0.30f; break;
            case "ramen":
                F.Eye = Character.EyeSparkle; F.Blush = 1.65f; F.MouthOpen = 0.55f; F.TailAmp = 2.0f;
                V.Spawn("✦", Character.Star, 86, 66, 1.1, 22); V.Spawn("✦", Character.Star, 350, 62, 1.05, 20);
                yield return 0.8f; squashV = -0.8; F.Lean = -2.0f; yield return 1.1f; F.Lean = 2.0f;
                V.Spawn("♪", Character.Note, 328, 72, 1.1, 22);
                yield return 1.1f; F.Lean = 0; F.MouthOpen = 0.2f; yield return 0.40f; break;
        }
    }

    static double Ease(double u) { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); }
    static double Lift(double t, double a, double b, double c, double d) { return Ease((t - a) / (b - a)) * (1 - Ease((t - c) / (d - c))); }
    static double Arc(double t, double start, double duration) { double u = (t - start) / duration; return u > 0 && u < 1 ? 4 * u * (1 - u) : 0; }

    void Gesture()
    {
        double t = T - began, u;
        P.BodyRot = BodyRot.V + leanSpr.V * 0.20;
        P.BrowSkew = P.Wink = P.Raise = P.CameraAngle = P.Tear = P.Yawn = P.Sparkle = 0;
        switch (ActName())
        {
            case "pet":
                u = Lift(t, 0, 0.18, 1.04, 1.32);
                P.FaceY -= 2.2 * u; P.BodySY -= 0.038 * u;
                P.FaceX += 3.8 * u * Math.Sin(9 * t);
                break;
            case "think":
                u = Lift(t, 0.21, 0.54, 1.35, 1.69);
                P.BrowSkew = 2.4 * u; P.FaceX -= 1.8 * u;
                P.Blink *= 1 - Lift(t, 0.81, 0.88, 0.9, 0.99);
                break;
            case "blep":
                u = Lift(t, 0.12, 0.38, 0.98, 1.4);
                P.FaceY += 1.8 * u; P.BrowSkew = -1.5 * u;
                P.BodyY -= 2.8 * Arc(t, 0.57, 0.53);
                break;
            case "celebrate":
                double jump = Arc(t, 0.13, 0.52), bounce = Arc(t, 0.69, 0.34);
                P.BodyY -= 18 * jump + 9 * bounce;
                P.BodySY += 0.048 * jump - 0.045 * Arc(t, 0, 0.13) - 0.028 * Arc(t, 0.63, 0.11);
                P.BodySX -= 0.030 * jump - 0.030 * Arc(t, 0, 0.13);
                P.Sparkle = Lift(t, 0.12, 0.26, 1.05, 1.34);
                P.Raise = Lift(t, 0.10, 0.24, 1.05, 1.28);
                P.FaceY -= 2.2 * jump;
                break;
            case "photo":
                P.Wink = Lift(t, 0.26, 0.38, 1.22, 1.44);
                P.CameraAngle = 6 * Lift(t, 0.22, 0.50, 1.15, 1.48);
                P.Sparkle = Lift(t, 0.52, 0.66, 1.10, 1.32);
                break;
            case "tear":
                u = Lift(t, 0, 0.18, 1.5, 1.8);
                P.Tear = u;
                P.FaceX += Math.Sin(t * 24) * 1.1 * u;
                P.BodySY -= 0.02 * u;
                break;
            case "yawn":
                u = Lift(t, 0.12, 0.38, 1.15, 1.55);
                P.Yawn = u;
                P.BodySY += 0.024 * u;
                P.BodySX -= 0.012 * u;
                break;
            case "stretch":
                u = Lift(t, 0, 0.32, 1.65, 2.15);
                P.BodySY += 0.055 * u;
                P.BodySX -= 0.025 * u;
                P.BodyY -= 6 * u;
                P.Raise = u;
                P.MouthOpen = 0.45 * u;
                break;
            case "tea":
                u = Lift(t, 0, 0.28, 2.75, 3.2);
                P.FaceY -= 1.5 * u;
                P.BodyRot += Math.Sin(t * 2.4) * 1.4 * u;
                break;
            case "ramen":
                u = Lift(t, 0, 0.25, 2.95, 3.4);
                P.BodyY -= Math.Abs(Math.Sin(t * 5.2)) * 3.5 * u;
                P.Sparkle = u;
                break;
        }
    }

    double Cps() { int n = 0; foreach (double t in keyTimes) if (T - t < 1.5) n++; return n / 1.5; }
    int BackRecent() { int n = 0; foreach (double t in backTimes) if (T - t < 2.0) n++; return n; }
    KeyDef LastHeld(List<KeyDef> l) { for (int i = l.Count - 1; i >= 0; i--) if (l[i] != null) return l[i]; return null; }

    public bool Typing { get { return T - lastKeyT < 0.32 || T - lastMouse < 0.35; } }
    public bool Busy { get { return held.Count>0 || buttons!=0 || T-lastMouse<1.45 || Desk.M>.005 || Desk.K>.005 || (Desk.CameraHold>.001 && Desk.CameraHold<.999) || (Desk.Accessory==4 && Desk.S<.25) || acts.Count > 0 || rubHeat > 0.03 || musicMix > 0.08 || V.HasActiveFx || T - lastKeyT < 0.55 || T - lastInputT < 0.45 || blinking || twL > 0.12 || twR > 0.12 || T - cursorChanged < 0.48 || Math.Abs(squashV) > 0.04 || Math.Abs(earSprL.Vel) > 0.05 || Math.Abs(earSprR.Vel) > 0.05; } }
    // Listening pose with no input, rubbing or action: safe to render at 30 FPS.
    public bool MusicPoseOnly { get { return Desk.Listening && !Stage.Active && acts.Count==0 && held.Count==0 && buttons==0 && !LocalMouseHeld && rubHeat<=0.03 && T-lastMouse>=1.45 && T-lastKeyT>=0.55 && T-lastInputT>=0.45 && T-cursorChanged>=0.48; } }
    public bool Acting { get { return acts.Count > 0 || (Stage.Active && !Stage.Music); } }

    public void Pause()
    {
        lock (ql) q.Clear();
        buttons = 0; Array.Clear(flashUntil, 0, 3);
        lastInputT = T; lastMouse = -10;
        held.Clear(); heldL.Clear(); heldR.Clear(); poked.Clear(); releaseQueue.Clear();
        rubStart=-1;rubMove=-1;rubDone=false;quickMusicUntil=0;GifClip.Trim(true);
        rubHeat = 0; musicMix = 0; musicActiveSec = 0; beatEnv = 0; queuedAct = null;
        CancelActs(); V.ClearAll(); hold = 0;
    }

    public void Frame(double dtIn)
    {
        // Equal spring steps avoid a near-zero final step when the timer runs late.
        int count=Math.Max(1,(int)Math.Ceiling(dtIn*30));
        float dt=(float)(dtIn/count);
        for(int i=1;i<count;i++) Step(dt,false);
        Step(dt,true);
        UpdateDesk(Math.Min(dtIn,.05));
        UpdateSong();
    }

    void Step(float dt, bool paint)
    {
        T += dt;
        if (hold > 0) { hold -= dt; if (hold <= 0) Key(holdVk, 0, holdFlags, false); }
        if(paint) Drain();
        for (int i = releaseQueue.Count - 1; i >= 0; i--)
            if (T >= (double)releaseQueue[i][0]) { KeyDef k = (KeyDef)releaseQueue[i][1]; heldL.Remove(k); heldR.Remove(k); poked.Remove(k.Drawn); releaseQueue.RemoveAt(i); }

        rubHeat = Math.Max(0, rubHeat - dt * 0.65);

        if (PomoMode != 0)
        {
            PomoRemain -= dt;
            if (PomoRemain <= 0)
            {
                if (PomoMode == 1)
                {
                    PomoMode = 2;
                    PomoTotal = pomoBreakSec;
                    PomoRemain = pomoBreakSec;
                    Tease("easter1");
                    queuedAct="break";queuedAt=T+3.8;
                }
                else
                {
                    PomoMode = 1;
                    PomoTotal = pomoFocusSec;
                    PomoRemain = pomoFocusSec;
                    queuedAct = null;
                    Tease("celebrate");
                    Bubble("休息好啦，继续加油！", "新一轮开始冲呀！", "がんばろー！", true);
                }
            }
        }
        else
        {
            if (BreakRemind && (T - lastKeyT < 2.5 || T - lastMouse < 2.5)) activeAccum += dt;
            if (BreakRemind && activeAccum >= 2700 && (T - lastInputT > 1.8) && (T - lastBreakRemindT > 1800) && acts.Count == 0)
            {
                activeAccum = 0; lastBreakRemindT = T;
                TriggerBreakRoutine();
            }
        }

        if (queuedAct != null && !Acting && T >= queuedAt)
        {
            string qa = queuedAct; queuedAct = null;
            if(qa=="break")TriggerBreakRoutine();else Tease(qa);
        }

        Stage.Tick(T);
        UpdateIdleAction();
        for (int i = 0; i < acts.Count; i++) acts[i].Step(dt, Tw);
        acts.RemoveAll(delegate(Coro c) { return c.Dead; });
        if (acts.Count == 0) { F.On = false; if(!Stage.Active)automatic=idlePlaying=false; }

        BaseTargets();
        StepArms(dt);
        StepCaps();
        foreach (Tg t in tgs) if (!Tw.Owns(t.C)) t.C.V += (t.Target - t.C.V) * (1 - (float)Math.Exp(-t.Rate * dt));
        tgs.Clear();
        Tw.Step(dt);

        squashV += (-squash * 380 - squashV * 16) * dt; squash += squashV * dt;
        nodV += (-nod * 460 - nodV * 15) * dt; nod += nodV * dt;
        twL *= Math.Exp(-dt * 7); twR *= Math.Exp(-dt * 7);
        earSprL.Step(EarL.V + twL * 0.85, 210, 14, dt);
        earSprR.Step(EarR.V + twR * 0.85, 210, 14, dt);
        leanSpr.Step(BodyRot.V, 160, 13, dt);
        tailSpr.Step(Math.Sin(tailPhase), 180, 12, dt);

        if (!F.On && T > nextBlink && !blinking) { blinking = true; blinkT = 0; nextBlink = T + 2.2 + Rnd.NextDouble() * 4.5 + (doubleBlink ? 0 : 0.25); doubleBlink = Rnd.NextDouble() < 0.18; }
        if (blinking) { blinkT += dt; if (blinkT >= 0.17) blinking = false; }
        double blink = !blinking ? 1 : Math.Min(1, blinkT < 0.07 ? 1 - blinkT / 0.07 : (blinkT - 0.07) / 0.10);
        int wantEye = F.On ? F.Eye : (rubHeat > 0.28 ? Character.EyeHappy : (Cps() > 6.2 ? Character.EyeSparkle : (P.Drowsy > 0.45 ? Character.EyeSleepy : Character.EyeDot)));
        int wantMouth = F.On ? F.Mouth : (Turbo.V > 0.55 ? Character.MLine : Character.MOmega);
        if (wantEye != curEye)
        {
            if (blink < 0.18 || (blinking && blinkT >= 0.07) || curEye == Character.EyeHappy || curEye == Character.EyeSleep || curEye == Character.EyeTear || curEye == Character.EyeSparkle || rubHeat > 0.28)
                curEye = wantEye;
            else if (!blinking) { blinking = true; blinkT = 0; }
        }
        if (wantMouth != curMouth) curMouth = wantMouth;
        if (T > nextWander) { nextWander = T + 1.8 + Rnd.NextDouble() * 2.8; wanderX = Rnd.NextDouble() * 1.1 - 0.55; wanderY = Rnd.NextDouble() * 0.8 - 0.35; if (Rnd.NextDouble() < 0.35) { wanderX = 0; wanderY = 0; } }
        if (T > nextTwL) { twL = 1; nextTwL = T + 3 + Rnd.NextDouble() * 7; }
        if (T > nextTwR) { twR = 1; nextTwR = T + 3 + Rnd.NextDouble() * 7; }

        Compose(blink, dt);
        Gesture();
        V.StepFx(dt);
    }

    void BaseTargets()
    {
        float cps = (float)Cps();
        double lx, ly;
        if (F.On) { lx = F.LookX; ly = F.LookY; }
        else if (arrowUntil > T) { lx = arrowDir == 1 ? -0.95 : (arrowDir == 2 ? 0.95 : 0); ly = arrowDir == 0 ? -0.9 : (arrowDir == 3 ? 0.9 : 0); }
        else if (glanceUntil > T) { lx = Math.Max(-1, Math.Min(1, (glanceX - Character.CX) / 220)); ly = Math.Max(-1, Math.Min(1, (glanceY - Character.CY) / 170)); }
        else if (T - lastKeyT < 0.45 && lastKeyPos != null) { lx = Math.Max(-0.7, Math.Min(0.7, (Character.CX - lastKeyPos.CX) / 200)); ly = 0.78; }
        else if (hover && T - lastKeyT > 0.6) { lx = Math.Max(-1, Math.Min(1, (curX - Character.CX) / 120)); ly = Math.Max(-1, Math.Min(1, (curY - Character.CY) / 100)); }
        else { lx = wanderX; ly = wanderY + 0.05; }

        Tgt(LookX, (float)lx, 10); Tgt(LookY, (float)ly, 10);
        Tgt(FaceX, (float)(lx * 6.0), 9); Tgt(FaceY, (float)(ly * 3.8), 9);
        Tgt(FaceRot, F.On ? F.FaceRot : (float)(lx * 4.0 + (hover ? Math.Sign(curX - Character.CX) * 3 : 0)), 7);

        Tgt(EyeWide, !F.On && hover ? 0.5f : 0, 9);
        Tgt(BrowRaise, F.On ? F.BrowRaise : (hover ? 0.4f : 0), 7);
        Tgt(BrowTilt, F.On ? F.BrowTilt : (cps > 4.5 ? -0.85f : (BackRecent() >= 3 ? 0.9f : 0)), 6);
        Tgt(BrowLen, F.On ? F.BrowLen : (cps > 4.5 ? 1.25f : 0.68f), 6);

        double idle = T - lastKeyT;
        if (F.On) { Tgt(MouthOpen, F.MouthOpen, 16); Tgt(MouthWide, F.MouthWide, 10); Tgt(MouthLine, 0, 10); }
        else { Tgt(MouthOpen, 0, 16); Tgt(MouthWide, 1, 10); Tgt(MouthLine, 0, 10); }

        Tgt(Blush, F.On ? F.Blush : (float)(1 + rubHeat * 0.85 + (hover ? 0.25 : 0)), 4);
        Tgt(Blep, blepUntil > T ? 1.2f : 0, 15);
        Tgt(Sweat, cps > 8.5 ? 0.72f : 0, 5);
        float earAirplane = (float)(-0.95 * rubHeat);
        Tgt(EarL, (float)Math.Min(1.3, F.On ? F.EarL : (rubHeat > 0.1 ? earAirplane : (hover ? 0.35f : 0))), 16);
        Tgt(EarR, (float)Math.Min(1.3, F.On ? F.EarR : (rubHeat > 0.1 ? earAirplane : (hover ? 0.35f : 0))), 16);

        double leanTarget;
        if (F.On) leanTarget = F.Lean;
        else if (rubHeat > 0.15) leanTarget = (curX - Character.CX) * 0.045 * rubHeat;
        else if (T - lastKeyT < 0.3) leanTarget = (lastWasL ? -1.8 : 1.8) * (0.55 + 0.65 * Turbo.V);
        else leanTarget = hover ? Math.Sign(curX - Character.CX) * 1.4 : 0;
        Tgt(BodyRot, (float)leanTarget, 7);

        Tgt(TailAmp, F.On ? F.TailAmp : (float)(rubHeat > 0.15 ? 2.15 : (musicMix > 0.3 ? 1.8 : (hover ? 1.9 : (cps > 3 ? 1.75 : 1.0)))), 3.5f);
        Tgt(Turbo, (float)Math.Max(0, Math.Min(1, (cps - 6.5) / 8)), 3.5f);
        Tgt(BodyY, 0, 10);
    }

    void StepArms(float dt)
    {
        double k = 1 - Math.Exp(-dt * 38), kp = 1 - Math.Exp(-dt * 42);
        bool awake = T - lastKeyT < 2;
        KeyDef tgt = LastHeld(heldL);
        double tx, ty, press;
        if (tgt != null) { tx = tgt.CX; ty = tgt.CY + 1; press = 1; }
        else if (T - lastLT < 0.12 && lastL != null) { tx = lastL.CX; ty = lastL.CY - 12; press = 0.1; }
        else { tx = 105; ty = (awake ? 180 : 184); press = 0; }
        armLX += (tx - armLX) * k; armLY += (ty - armLY) * k; armLPress += (press - armLPress) * kp;

        tgt = LastHeld(heldR);
        if (tgt != null) { tx = tgt.CX; ty = tgt.CY + 1; press = 1; }
        else if (T - lastRT < 0.12 && lastR != null) { tx = lastR.CX; ty = lastR.CY - 12; press = 0.1; }
        else { tx = 206; ty = (awake ? 180 : 184); press = 0; }
        armRX += (tx - armRX) * k; armRY += (ty - armRY) * k; armRPress += (press - armRPress) * kp;

        P.ArmLX = armLX; P.ArmLY = armLY; P.PressL = armLPress; P.PropL = PropL.V;
        P.ArmRX = armRX; P.ArmRY = armRY; P.PressR = armRPress; P.PropR = PropR.V;
    }

    void StepCaps()
    {
        foreach(long id in held){
            KeyDef key=Keys.Find((int)(id>>1),(id&1)!=0);
            if(key==null) continue;
            int index=(key.Alias??key).Drawn;
            if(index>=0) capUntil[index]=Math.Max(capUntil[index],T+.07);
        }
        foreach(int index in poked) capUntil[index]=Math.Max(capUntil[index],T+.07);
        for(int i=0;i<capUntil.Length;i++) Desk.Down[i]=T<capUntil[i];
    }

    double tailPhase;
    void Compose(double blink, double dt)
    {
        P.BodyY = BodyY.V;
        P.FaceX = FaceX.V;
        P.FaceY = FaceY.V + nod;
        P.FaceRot = FaceRot.V;
        double br = Math.Sin(T * 1.85) * 0.014;
        P.BodySY = (1 + br) * (1 + Math.Max(-0.07, Math.Min(0.07, squash)));
        P.BodySX = (1 - br * 0.65) * (1 - Math.Max(-0.07, Math.Min(0.07, squash)) * 0.60);
        P.EarL = Math.Max(-1.2, Math.Min(1.4, earSprL.V));
        P.EarR = Math.Max(-1.2, Math.Min(1.4, earSprR.V));
        P.EarLagL = Math.Max(-0.45, Math.Min(0.45, earSprL.Vel * 0.035));
        P.EarLagR = Math.Max(-0.45, Math.Min(0.45, earSprR.Vel * 0.035));
        P.Blink = blink * (F.On ? F.EyeOpen : 1);
        P.EyeKind = curEye;
        P.EyeWide = EyeWide.V;
        P.LookX = LookX.V; P.LookY = LookY.V;
        P.BrowRaise = BrowRaise.V; P.BrowTilt = BrowTilt.V; P.BrowLen = BrowLen.V;
        P.MouthOpen = held.Count > 0 || T - lastKeyT < 0.65 ? 0 : MouthOpen.V; P.MouthWide = MouthWide.V; P.MouthKind = curMouth; P.MouthLine = MouthLine.V;
        P.Blush = Blush.V; P.Blep = Blep.V; P.Sweat = Sweat.V; P.Flash = Flash.V; P.Turbo = Turbo.V;
        P.RubHeat = rubHeat;
        P.MusicMix = T<quickMusicUntil?1:musicMix;
        P.Beat = beatEnv;
        double speed = 0.45 + 0.55 * Math.Max(0, TailAmp.V - 1) + musicMix * 0.65;
        tailPhase += dt * 2 * Math.PI * speed;
        P.TailRot = tailSpr.V * 13 * Math.Min(1.35, TailAmp.V);
        P.TailWave = Math.Sin(tailPhase - 0.85) * Math.Min(1.35, TailAmp.V);
    }
}
