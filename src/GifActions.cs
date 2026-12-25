using System;
using System.Collections.Generic;

public sealed partial class Brain
{
    internal readonly Theater Stage=new Theater();
    static readonly string[] Songs={"sway","sing","guitar"};
    
    int song=-1,eights;
    double songQuietSince,songDelay,lastEight,rubStart=-1,rubMove=-1,autoStamp,nextIdle=-1;
    bool listening,wasListening,sadChecked,idlePlaying,automatic,rubDone;
    string previousIdle;
    double quickMusicUntil;
    public bool MusicAvailable {get{return MusicPlaying || Desk.Accessory==4 || T<quickMusicUntil;}}
    public double RubSeconds {get{return rubStart<0?0:rubDone?2.5:Math.Max(0,Math.Min(2.49,rubMove-rubStart));}}
    public void QuickAction(int item,int minutes){
        switch(item){
            case 0: DrawCard();break;
            case 1: Tease("ramen");break;
            case 2:
                bool available=MusicAvailable;
                if(!MusicPlaying && Desk.Accessory!=4)quickMusicUntil=T+30;
                if(available)SwitchSong();
                else{
                    CancelActs();lastPointer=-99;lastInputT=T;
                    Bubble("一起听歌吧♪",null,null,true);
                }
                break;
            case 3:
                if(PomoMode!=0)StopPomodoro();
                else StartPomodoro(minutes,minutes==45?10:5);
                break;
        }
    }
    // A mouse move over the pet still counts, even if MouseReturns is disabled.
    // Anchor to the beginning of the gesture, not the last pixel.
    int motionX,motionY;
    bool motionArmed;
    internal bool AllowMotion(int x,int y,int oldX,int oldY,double dpi){
        if(!Stage.Active){motionArmed=false;return true;}
        if(!motionArmed){motionX=oldX;motionY=oldY;motionArmed=true;}
        double dx=x-motionX,dy=y-motionY,r=12*dpi;
        if(dx*dx+dy*dy<r*r)return false;
        motionArmed=false;
        return true;
    }
    void SongInput(){
        songQuietSince=T;
        if(Stage.Music && Stage.Active)Stage.Dispose();
    }
    internal void SetCarried(bool heldUp){
        if(Desk.Carried==heldUp)return;
        if(heldUp){CancelActs();V.ClearParticles();}
        lastPointer=lastInputT=T;
        Desk.Carry(heldUp);
        if(!heldUp){earSprL.Impulse(18);earSprR.Impulse(18);}
    }
    public void SwitchSong(){
        if(!MusicAvailable)return;
        CancelActs();
        lastPointer=-99;lastInputT=T;
        listening=true;
        ChooseSong();
    }
    void ChooseSong(){
        int n=Rnd.Next(song<0?Songs.Length:Songs.Length-1);
        if(song>=0 && n>=song)n++;
        motionArmed=false;
        song=n;
        Stage.Play(Songs[n],T,0,true);
        songDelay=0;
    }
    void UpdateSong(){
        listening=Desk.Listening && !Acting && !Desk.Carried && !Desk.Landing;
        if(!listening || !MusicPlaying){
            songDelay=0;
            if(!listening && Stage.Music)Stage.Dispose();
            return;
        }
        if(Stage.Active || LocalMouseHeld || buttons!=0 || held.Count!=0){
            songQuietSince=T;
            return;
        }
        if(songDelay==0){
            songQuietSince=T;
            songDelay=Rnd.Next(50,71);
        }
        if(T-songQuietSince>=songDelay)ChooseSong();
    }
    internal static string Meal(int m){
        if(m>=420 && m<=540)return "早安！吃顿元气早餐吧~";
        if(m>=660 && m<=770)return "午饭时间到！别饿着啦~";
        if(m>=1050 && m<=1140)return "辛苦一天啦，吃顿好的！";
        if(m>=1260 && m<=1380)return "偷偷来口热腾腾夜宵~";
        return null;
    }
    static int Minute(){var d=DateTime.Now;return d.Hour*60+d.Minute;}
    void Clip(string id,string say,double seconds){
        CancelActs();
        lastInputT=T;
        Stage.Play(id,T,seconds,false);
        if(say!=null)Bubble(say,null,null,true);
    }
    public void DrawCard(){Tease(Names[Rnd.Next(Names.Length)]);}
    public void Tease(string name){
        switch(name){
            case "ramen":
                int pick=Rnd.Next(3);
                string msg=Meal(Minute())??"开动啦，吃顿好的！";
                if(pick==2){CancelActs();lastInputT=T;Stage.Play("eat_rice",T+.65,4,false);}
                else{
                    Trigger("ramen");
                    if(pick==1)Stage.Play("eat_noodle",T+2,4,false);
                }
                Bubble(msg,null,null,true);return;
            case "think":
                int book=Rnd.Next(3);
                if(book!=0){Clip(book==1?"read":"read_smirk","让我想想…",4);return;}
                break;
            case "celebrate":
                if(Rnd.Next(2)==1){Clip("cheer","加油加油！",3.8);return;}
                break;
            case "smile":
                if(Rnd.Next(2)==1){Clip("run_smile","嘿嘿，开心！",3.8);return;}
                break;
            case "cheer":Clip(name,"辛苦啦，继续加油！",3.8);return;
            case "pc_mouse":Clip(name,"我也来点两下~",4.2);return;
            case "night_scare":if(LateNight)Clip(name,"吓到了没有呀~",4);return;
            case "bow":Clip(name,"偷偷戴个蝴蝶结~",4);return;
            case "long_idle":Clip(name,"怎么不理我啦…",16.2);return;
            case "easter1":Clip(name,"谢谢你陪我！",3);return;
            case "easter2":Clip(name,"贴贴！",4);return;
        }
        Trigger(name,true);
    }
    void AutoPlay(string id){
        double stamp=lastInputT;
        Tease(id);
        autoStamp=lastInputT=stamp;
        automatic=idlePlaying=true;
    }
    internal static List<string> BuildIdlePool(int minute, bool lateNight){
        var pool=new List<string>{"tea","stretch","smile","think","pc_mouse","bow"};
        if(Meal(minute)!=null){pool.Add("ramen");pool.Add("ramen");}
        else if(minute>=540 && minute<1110)pool.Add("cheer");
        if(lateNight)pool.Add("night_scare");
        return pool;
    }
    void UpdateIdleAction(){
        bool music=MusicAvailable;
        if(wasListening && !music)lastInputT=T;
        wasListening=music;
        double quiet=T-lastInputT;
        if(automatic && (lastInputT!=autoStamp || music || !IdleActions || quiet>=150))CancelActs();
        if(!IdleActions || music || held.Count!=0 || buttons!=0 || LocalMouseHeld || quiet<5){
            sadChecked=false;
            nextIdle=-1;return;
        }
        if(nextIdle<0 || nextIdle<=lastInputT)nextIdle=lastInputT+Rnd.Next(50,71);
        if(Acting || queuedAct!=null || quiet>=150)return;
        if(quiet>=120){
            if(!sadChecked){sadChecked=true;AutoPlay("long_idle");}
            return;
        }
        // Prevent a second regular action in [90s, 120s) right before long_idle.
        if(quiet>=90 || T<nextIdle)return;
        nextIdle=T+Rnd.Next(50,71);
        var pool=BuildIdlePool(Minute(),LateNight);
        pool.RemoveAll(s=>s==previousIdle);
        previousIdle=previousIdle!="easter2" && Rnd.NextDouble()<.05?"easter2":pool[Rnd.Next(pool.Count)];
        AutoPlay(previousIdle);
    }
    void CheckRub(bool head,double speed){
        if(!head || T-rubMove>.28){rubStart=-1;rubDone=false;}
        if(!head || speed<.6 || speed>=48)return;
        rubMove=T;
        if(rubStart<0)rubStart=T;
        double progress=Math.Min(1,(T-rubStart)/2.5);
        if(!rubDone && progress>.04 && T-lastRubHeartT>=.53-.36*progress){
            lastRubHeartT=T;
            double px=Math.Max(104,Math.Min(336,curX+(Rnd.NextDouble()-.5)*46));
            V.Spawn("♥",Character.Heart,px,Math.Max(68,curY-6),.78+.28*progress,15+9*progress);
            earSprL.Impulse(-12-12*progress);earSprR.Impulse(-12-12*progress);
        }
        if(!rubDone && T-rubStart>=2.5){
            rubDone=true;Tease("easter2");
            for(int i=-1;i<=1;i++)V.Spawn("♥",Character.Heart,220+65*i,86+Math.Abs(i)*14,.95,25);
        }
    }
}

