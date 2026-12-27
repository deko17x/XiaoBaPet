using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Collections.Generic;
class Verify {
 [DllImport("user32.dll")] static extern int GetGuiResources(IntPtr process,int flag);
 static void Check(bool b,string s){if(!b)throw new Exception(s);}
 static void Advance(Brain b,double seconds){for(int n=0;n<Math.Round(seconds*30);n++)b.Frame(1.0/30);}
 static void Press(Brain b,int vk){b.Key(vk,0,0,true);b.Key(vk,0,0,false);Advance(b,.1);}
 static int Main(){
 try {
 foreach(int width in new[]{110,231,390}){
    var pet=new Brain();pet.Desk.Accessory=2;
    pet.LateNight=pet.Desk.LateNight=width==231;
    pet.Desk.SetOutputSize(width,(int)Math.Round(width*390/440.0));
    Advance(pet,.8);
    float scale=QuickBar.Scale(width,1.25f);
    float meter=QuickBar.MeterScale(width,1.25f);
    Check(scale>=.75f && meter*176<=width && meter*176>=106,"minimum width");
    if(width==231)Check(Math.Abs(scale*358/width-1.2)<.001 && Math.Abs(meter*358/width-1.25)<.001,"reference ratios");
    int frameWidth=(int)Math.Ceiling(QuickBar.W*scale)+20;
    int y=QuickBar.Rise(scale)+10;
    using(var img=new Bitmap(frameWidth,y+(int)Math.Round(width*390/440.0)+5)){
       using(var g=Graphics.FromImage(img)){
          g.Clear(Color.FromArgb(246,250,255));
          g.TranslateTransform((frameWidth-QuickBar.W*scale)/2,10);
          g.ScaleTransform(scale,scale);
          QuickBar.Paint(g,-1,false,false);
          g.ResetTransform();g.TranslateTransform((frameWidth-width)/2f,y);
          g.ScaleTransform(width/440f,width/440f);
          pet.Desk.Render(g,pet.V,false);
          QuickBar.Meter(g,.5,width,1.25f);
       }
       img.Save(width==231?"quick.png":width==110?"minimum.png":"reference.png",ImageFormat.Png);
    }
    pet.Desk.Dispose();
 }
#if !MACOS
 PetWindow.CheckQuickWindow();
#endif
 var qb=new Brain();
 int[] centers={45,120,200,285};
 for(int j=0;j<4;j++)Check(QuickBar.Hit(centers[j],24)==j,"button "+j);
 Check(QuickBar.Hit(170,60)<0 && QuickBar.Hit(2,23)<0,"outside buttons");
 qb.QuickAction(0,25);Check(qb.Acting,"random");
 qb.QuickAction(1,25);Check(qb.IsAct("ramen") || qb.Stage.Name=="eat_rice","meal");
 qb.QuickAction(2,25);Advance(qb,.5);Check(qb.Desk.Listening && !qb.Stage.Active,"quick headset");
 qb.QuickAction(2,25);Advance(qb,.5);Check(qb.Stage.Active && qb.Stage.Music,"quick song");
 Advance(qb,31);Check(!qb.Desk.Listening && qb.Desk.Accessory==0,"restore");
 foreach(int focus in new[]{25,45}){
    qb.QuickAction(3,focus);Check(qb.PomoMode==1 && qb.PomoRemain==focus*60,"timer");
    qb.QuickAction(3,focus);Check(qb.PomoMode==0,"stop");
 }
 for(int n=0;n<16;n++){qb.SetCursor(220+n%2*6,90,true);Advance(qb,.033);}
 Check(Math.Abs(qb.RubSeconds-.5)<.04,"progress");
 qb.SetCursor(0,0,false);Check(qb.RubSeconds==0,"reset");
 qb.Stage.Dispose();qb.Desk.Dispose();
 Console.WriteLine("quick bar 4 hits / actions / focus 25+45 / rub 0.5s / reset passed");
 var sim=new Brain();
 sim.IdleActions=false;
 Advance(sim,.6);sim.SetCarried(true);
 using(var strip=new Bitmap(660,195))
 using(var gg=Graphics.FromImage(strip)){
    gg.Clear(Color.FromArgb(243,248,253));
    for(int i=0;i<3;i++){
       Advance(sim,i==0?.133:.30);
       var state=gg.Save();gg.TranslateTransform(i*220,0);gg.ScaleTransform(.5f,.5f);
       sim.Desk.Render(gg,sim.V,false);gg.Restore(state);
    }
    strip.Save("drag.png",ImageFormat.Png);
 }
 sim.SetCarried(false);Advance(sim,.06);Check(sim.Desk.Rebound>5,"contact");
 Advance(sim,.13);Check(sim.Desk.Rebound<0,"bounce");
 Advance(sim,.35);Check(!sim.Desk.Landing && sim.Desk.Rebound==0,"settle");
 sim.ForceMusic(1,.7);sim.MouseReturns=false;Advance(sim,4);
 sim.SwitchSong();Advance(sim,.5);
 for(int i=1;i<15;i++)Check(!sim.AllowMotion(i,0,i-1,0,1.25),"jitter");
 Check(sim.Stage.Active && sim.AllowMotion(15,0,14,0,1.25),"accumulated motion");
 sim.Post(new MouseEvt{Msg=0x200,X=15,Y=0});Advance(sim,.1);
 Check(!sim.Stage.Active,"deliberate motion");
 sim.Tease("easter1");Advance(sim,.5);sim.Post(new MouseEvt{Msg=0x20a,Delta=120});Advance(sim,.1);
 Check(!sim.Stage.Active,"wheel cancels");
 sim.ForceMusic(0,0);sim.CancelActs();sim.V.ClearAll();Advance(sim,.8);
 for(int i=0;i<70;i++){sim.SetCursor(220+i%2*6,90,true);Advance(sim,.033);}
 Check(sim.V.HasParticles && sim.RubSeconds>2 && !sim.Stage.Active,"rub feedback");
 for(int i=0;i<9;i++){sim.SetCursor(220+i%2*6,90,true);Advance(sim,.033);}
 Check(sim.Stage.Name=="easter2","rub peak");
 sim.Post(new MouseEvt{Msg=0x200,X=90,Y=91});Advance(sim,.1);
 Check(sim.Stage.Name=="easter2","continued rubbing");
 sim.SetCursor(0,0,false);
 sim.Post(new MouseEvt{Msg=0x200,X=200,Y=201});Advance(sim,.1);
 Check(!sim.Acting,"leave egg");
 sim.Stage.Dispose();sim.Desk.Dispose();
 Console.WriteLine("drag contact / rebound / 15 px threshold at 125% / wheel / rub hearts passed");
 GifClip.Trim(true);
 var ids="cheer eat_rice eat_noodle guitar sing night_scare run_smile easter1 easter2 sway pc_mouse bow read_smirk read long_idle".Split();
 int[] ms={1690,1900,2900,5200,6800,2000,1800,1500,2000,1800,1440,1300,2400,800,5400};
 int[] counts={13,16,29,52,68,20,20,15,20,18,18,13,24,8,50};
 var times=new List<double>();
 var sw=new Stopwatch();
 using(var sheet=new Bitmap(660,468))
 using(var g=Graphics.FromImage(sheet)){
 g.Clear(Color.FromArgb(110,125,146));
 for(int i=0;i<ids.Length;i++){
 using(var c=new GifClip(ids[i])){
 Check(c.Period==ms[i],ids[i]);
 int count=0;
 for(int j=0;j<c.Period;j+=10){
 int prev=c.Index;sw.Restart();var frame=c.At(j);sw.Stop();
 if(j==0||prev!=c.Index){times.Add(sw.Elapsed.TotalMilliseconds);count++;}
 if(j==0)Check(frame.GetPixel(150,150).A>240 && frame.GetPixel(0,0).A==0,"mask");
 }
 Check(count==counts[i],"count "+ids[i]);c.At(0);
 }
 using(var t=new Theater()){
 t.Play(ids[i],0,4,false);
 using(var bmp=new Bitmap(440,390))
 using(var q=Graphics.FromImage(bmp)){
 t.Tick(.2);Check(!t.Draw(q,.2,false),"early");
 t.Tick(.27);Check(t.Draw(q,.27,false),"late");
 t.Cover(q,.27);
 t.Tick(.7);q.Clear(Color.Transparent);t.Draw(q,.7,false);
 g.DrawImage(bmp,i%5*132,i/5*117,132,117);
 if(i==2||i==3||i==5||i==10||i==13){
 int slot=i==2?0:i==3?1:i==5?2:i==10?3:4;
 t.Play(ids[i],1,4,false);t.Tick(1.26);t.Cover(q,1.26);
 g.DrawImage(bmp,slot*132,351,132,117);
 }
 for(int j=1;j<130;j++)t.Tick(1+j*.1);
 Check(!t.Active,"end");
 }
 }
 }
 sheet.Save("check.png",ImageFormat.Png);
 }
 times.Sort();Console.WriteLine("15 clips, {0} frames, decode p50/p95/max {1:F2}/{2:F2}/{3:F2} ms",times.Count,times[times.Count/2],times[(int)(times.Count*.95)],times[times.Count-1]);
 var b=new Brain();b.Rnd=new Random(42);
 Advance(b,49.0);Check(!b.Acting,"quiet before 50s");
 double firstIdle=49.0;
 while(!b.Acting && firstIdle<72.0){Advance(b,.25);firstIdle+=.25;}
 Check(b.Acting && firstIdle>=50.0 && firstIdle<=71.5,"idle ~1min "+firstIdle);
 Console.WriteLine("first idle={0:F2}s ({1})",firstIdle,b.Stage.Name!=""?b.Stage.Name:b.ActName());
 Advance(b,121.0-firstIdle);Check(b.Stage.Name=="long_idle","120");
 Advance(b,34.0);Check(!b.Stage.Active && b.P.Drowsy>0,"155");
 Advance(b,27.0);Check(b.Desk.S>.8,"182");
 Press(b,65);Press(b,56);Press(b,56);Press(b,104);Check(b.Stage.Name=="easter1","888");
 b.TodayKeys=99;Press(b,65);Check(b.Stage.Name=="easter1","100");
 b.CancelActs();
 for(int i=0;i<83;i++){b.SetCursor(220+i%2*6,90,true);Advance(b,.033);}
 Check(b.Stage.Name=="easter2","rub");
 b.CancelActs();b.ForceMusic(1,.5);Advance(b,39);
 Check(b.Desk.Listening && !b.Stage.Active,"phone first");
 b.MouseReturns=false;
 b.MouseInput(0x200,.4,.5,0);Advance(b,39);
 Check(b.Desk.Listening && !b.Stage.Active,"mouse restart");
 b.IsCanvasHit=delegate(double x,double y){return true;};
 b.ScreenToCanvas=delegate(int x,int y){return new PointF(220,110);};
 b.Post(new MouseEvt{Msg=0x200});Advance(b,39);
 Check(!b.Stage.Active,"hover resets song timer");
 string previous="";
 var seen=new HashSet<string>();double phone=0,clip=0;
 for(int cycle=0;cycle<10;cycle++){
    double wait=cycle==0?39:0;
    while(!b.Stage.Active && wait<71){Advance(b,1.0/30);wait+=1.0/30;}
    string name=b.Stage.Name;
    Check(wait>=49.96 && wait<=70.12 && name!="" && name!=previous,"quiet interval "+wait+" "+name);
    seen.Add(name);previous=name;phone+=wait;
    double duration=0;
    while(b.Stage.Active && duration<9){Advance(b,1.0/30);duration+=1.0/30;}
    double period=name=="sing"?6.8:name=="guitar"?5.2:1.8;
    Check(b.Desk.Listening && !b.Stage.Active && Math.Abs(duration-period-.54)<.08,"one loop "+duration);
    clip+=duration;
 }
 Check(seen.Count==3,"all three");
 Console.WriteLine("10 cycles, all three, phone share {0:F1}% including transitions as GIF",100*phone/(phone+clip));
 b.Pet(220,110);Advance(b,.8);Check(b.Stage.Active,"manual");
 b.MouseInput(0x200,.4,.5,0);Advance(b,.1);Check(!b.Stage.Active && b.Desk.Listening,"mouse cancels");
 b.SwitchSong();Advance(b,.8);Check(b.Stage.Active,"menu song");
 Press(b,65);Check(!b.Stage.Active,"return");
 b.ForceMusic(0,0);b.Desk.Accessory=4;Advance(b,95);
 Check(b.Desk.Listening && !b.Stage.Active,"silent headset");
 b.Desk.Accessory=0;b.StartPomodoro(25,5);b.PomoRemain=.05;Advance(b,.2);Check(b.Stage.Name=="easter1","pomo");
 b.Stage.Dispose();b.Desk.Dispose();
 Console.WriteLine("idle/sleep/music/888/rub/100/pomodoro passed");
 foreach(int m in new[]{420,540,660,770,1050,1140,1260,1380})Check(Brain.Meal(m)!=null,"meal boundary");
 foreach(int m in new[]{419,541,659,771,1049,1141,1259,1381})Check(Brain.Meal(m)==null,"outside meal");
 var lunchPool=Brain.BuildIdlePool(700,false);
 Check(lunchPool.FindAll(s=>s=="ramen").Count==2 && !lunchPool.Contains("cheer") && !lunchPool.Contains("night_scare"),"lunch pool 2x ramen");
 var workPool=Brain.BuildIdlePool(600,false);
 Check(workPool.Contains("cheer") && !workPool.Contains("ramen") && !workPool.Contains("night_scare"),"work pool cheer no ramen");
 var nightMealPool=Brain.BuildIdlePool(1380,true);
 Check(nightMealPool.FindAll(s=>s=="ramen").Count==2 && nightMealPool.Contains("night_scare"),"night meal pool");
 // Anti-back-to-back guard: no new pool action starts in [90s, 119.5s) before 120s long_idle.
 for(int seed=1;seed<=8;seed++){
  var g=new Brain();g.Rnd=new Random(seed);
  bool startedInGap=false,wasAct=false;
  while(g.T<119.5){
   Advance(g,.25);
   if(g.Acting && !wasAct && g.T>=90.0 && g.T<119.5)startedInGap=true;
   wasAct=g.Acting;
  }
  Check(!startedInGap,"no action in [90,120) seed "+seed);
  while(g.T<121.0)Advance(g,.25);
  Check(g.Stage.Name=="long_idle","long_idle after gap seed "+seed);
  g.Desk.Dispose();g.Stage.Dispose();
 }
 Console.WriteLine("idle pool weights / [90,120) anti-back-to-back passed");
 b=new Brain();b.Rnd=new Random(21);
 b.Tease("night_scare");Check(!b.Stage.Active,"daytime");
 b.LateNight=true;b.Tease("night_scare");Check(b.Stage.Active,"night");
 b.CancelActs();b.Post(new KeyEvt{Vk=0x50,Down=true});b.Post(new Action(b.DrawCard));Advance(b,.1);
 Check(b.Acting,"hotkey order");b.Key(0x50,0,0,false);Advance(b,.1);
 foreach(int n in new[]{500,1000}){b.TodayKeys=n-1;Press(b,65);Check(b.Stage.Name=="easter1","mile");}
 b.CancelActs();Advance(b,121);Check(b.Stage.Name=="long_idle","idle again");
 b.MouseInput(0x200,.2,.3,0);Advance(b,.1);Check(!b.Acting,"mouse long idle");
 b.Desk.Dispose();b.Stage.Dispose();
 Console.WriteLine("meal boundaries/night guard/hotkey queue/500/1000/idle interrupt passed");
#if !MACOS
 Check(PetWindow.MenuHandle(new IntPtr(unchecked((int)0xf1234567))).ToUInt64()==0xf1234567,"overflow");
#endif
 GifClip.Trim(true);
 var clock=Stopwatch.StartNew();
 int cold=GifClip.Decodes;
 using(var sampleClip=new GifClip("sing"))for(int j=0;j<6800;j+=100)sampleClip.At(j);
 double initial=clock.Elapsed.TotalMilliseconds;
 Check(GifClip.Decodes-cold==68 && GifClip.Cached==68,"cold 68");
 clock.Restart();
 using(var sampleClip=new GifClip("sing"))for(int j=0;j<6800;j+=100)sampleClip.At(j);
 double reuse=clock.Elapsed.TotalMilliseconds;
 Check(GifClip.Decodes-cold==68,"cache hit");
 using(var sampleClip=new GifClip("guitar"))for(int j=0;j<5200;j+=100)sampleClip.At(j);
 Check(GifClip.Cached==68,"bounded");
 sim.Pause();Check(GifClip.Cached==0,"purge on pause");
 Console.WriteLine("sing 68 frames incl. open: cold {0:F2} ms, cached {1:F2} ms; repeat decodes 0; cap/clear passed",initial,reuse);
 GifClip.Trim(true);
 using(var once=new GifClip("sing",0,true)){
 for(int j=0;j<6800;j+=100)once.At(j);
 Check(once.SingleFrame && GifClip.Cached==0,"single-frame music");
 }
 using(var meal=new GifClip("eat_noodle",4,false))Check(meal.SingleFrame && GifClip.Cached==0,"single-frame meal");
 using(var loop=new GifClip("eat_noodle",12,false))Check(!loop.SingleFrame && GifClip.Cached==1,"loop cached");
 GifClip.Trim(true);
 Console.WriteLine("one-shot single frame / loop cache split passed");
 using(var dedup=new Theater()){
  dedup.Play("eat_noodle",0,2.9,false);
  dedup.Tick(.7);
  int prev=-1,total=0,skipped=0;
  for(double t=.7;t<2.9;t+=1.0/30){
   dedup.Tick(t);
   if(dedup.Transition)continue;
   int f=dedup.FrameAt(t);
   total++;
   if(f==prev)skipped++;
   prev=f;
  }
  double pct=100.0*skipped/Math.Max(1,total);
  Check(total>50 && pct>=60.0,"dedup skip "+pct);
  Console.WriteLine("steady-GIF duplicate-frame skip: {0}/{1} ({2:F1}%)",skipped,total,pct);
 }
#if !MACOS
 var p=Process.GetCurrentProcess();int before=GetGuiResources(p.Handle,1);
 for(int i=0;i<1000;i++){
 var root=Native.CreatePopupMenu();
 for(int j=0;j<12;j++){
 var sub=Native.CreatePopupMenu();
 Check(Native.AppendMenu(root,Native.MF_POPUP,PetWindow.MenuHandle(sub),"测试"),"append");
 }
 Native.DestroyMenu(root);
 }
 int after=GetGuiResources(p.Handle,1);
 Console.WriteLine("1000 menu trees, USER delta "+(after-before));
 Check(after==before,"leak");
#endif
 return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}
 }
}

#if !MACOS
sealed partial class PetWindow
{
    // Test only: no system hooks, tray icon, settings writes or background thread.
    PetWindow(){
        Br=new Brain();St=new Settings();
        keepWndProc=WndProc;
        var module=Native.GetModuleHandle(null);
        var cls=new Native.WNDCLASSEX{
            cbSize=(uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(Native.WNDCLASSEX)),
            lpfnWndProc=keepWndProc,hInstance=module,lpszClassName=ClassName};
        Native.RegisterClassEx(ref cls);
        Handle=Native.CreateWindowEx(Native.WS_EX_TOOLWINDOW|Native.WS_EX_NOACTIVATE,ClassName,
            "QuickBar fixture",Native.WS_POPUP,0,0,1,1,IntPtr.Zero,IntPtr.Zero,module,IntPtr.Zero);
        if(Handle==IntPtr.Zero)throw new Exception("fixture");
    }
    public static void CheckQuickWindow(){
        using(var w=new PetWindow()){
            w.sw.Start();w.Visible=true;
            Rectangle area=w.CurrentWorkArea();
            w.winW=185;w.winH=164;w.winX=area.Right-185;w.winY=area.Top;
            w.UpdateQuick(w.winX+90,w.winY+50);
            if(!w.quickVisible || w.quickRect.Top<w.winY+w.winH || !area.Contains(w.quickRect))throw new Exception("top edge");
            if(Math.Abs(w.OpacityAt(w.fadeStart+.075)-.5)>.001 || w.OpacityAt(w.fadeStart+.151)<.999)throw new Exception("150 ms fade-in");
            w.winX=area.Left;w.winY=area.Bottom-w.winH;
            w.UpdateQuick(w.winX+80,w.winY+50);
            if(w.quickRect.Left!=area.Left || Math.Abs(w.quickRect.Width-w.quickScale*QuickBar.W)>1 || w.quickRect.Top+42*w.quickScale>w.winY || !area.Contains(w.quickRect))throw new Exception("bottom edge");
            w.winX=area.Left+(area.Width-w.winW)/2;
            w.UpdateQuick(w.winX+80,w.winY+50);
            if(Math.Abs(w.quickRect.Left+w.quickRect.Width/2-w.winX-w.winW/2)>1)throw new Exception("centering");
            int x=(int)(285*w.quickScale),y=(int)(24*w.quickScale);
            w.UpdateQuick(w.quickRect.Left+x,w.quickRect.Top+y);
            if(w.QuickHit(w.quickRect.Left+x,w.quickRect.Top+y)!=3)throw new Exception("screen hit");
            IntPtr pos=(IntPtr)((y<<16)|x);
            w.WndProc(w.quickWindow,Native.WM_LBUTTONDOWN,IntPtr.Zero,pos);
            w.WndProc(w.quickWindow,Native.WM_LBUTTONUP,IntPtr.Zero,pos);
            w.Br.Frame(.033);
            if(w.Br.PomoMode!=1)throw new Exception("timer click");
            w.ClickThrough=true;w.UpdateQuick(w.winX+60,w.winY+10);
            if(w.quickVisible)throw new Exception("click through");
            w.ClickThrough=false;w.St.Quick=false;w.UpdateQuick(w.winX+60,w.winY+10);
            if(w.quickVisible)throw new Exception("disable");
            w.St.Quick=true;w.UpdateQuick(w.winX+60,w.winY+10);
            w.fadeStart=w.sw.Elapsed.TotalSeconds-.5;
            w.hideAt=w.sw.Elapsed.TotalSeconds-.1;
            w.UpdateQuick(area.Right-1,area.Top);
            if(!w.quickVisible || Math.Abs(w.OpacityAt(w.fadeStart+.10)-.5)>.001)throw new Exception("200 ms fade-out");
            w.fadeStart=w.sw.Elapsed.TotalSeconds-.21;
            w.UpdateQuick(area.Right-1,area.Top);
            if(w.quickVisible)throw new Exception("leave");
            Console.WriteLine("native popup/edge placement/hit/click/pass-through/disable/hide passed");
        }
    }
}



#endif
