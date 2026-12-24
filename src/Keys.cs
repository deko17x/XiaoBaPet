// Keyboard layout drawn by the pet and the mapping from every Windows virtual key to it.
using System;
using System.Collections.Generic;

public enum KeyCat { Normal, Letter, Digit, Space, Enter, Backspace, Tab, Caps, Esc, Shift, Ctrl, Alt, Win, Arrow, Function, Nav, Numpad, Media, Other }

public sealed class KeyDef
{
    public int Vk; public bool Ext; public string Label = ""; public KeyCat Cat = KeyCat.Normal;
    public double X, Y, W, H;          // cap rectangle in canvas units (drawn keys only)
    public bool Left;                  // which paw types it
    public int Drawn = -1;             // index into Keys.Drawn, -1 for keys with no cap of their own
    public KeyDef Alias;               // undrawn keys borrow the paw position of a drawn key
    public int Group;                  // arrow direction (0-3) or F-key index (1-24)
    public double CX { get { return X + W / 2; } }
    public double CY { get { return Y + H / 2; } }
}

static class Keys
{
    public const double U = 17.3, KX = 25, KY = 178;    // unit, first cap's top-left
    public const int ExtBit = 0x10000;                // marker for extended keys in the table below
    public static readonly List<KeyDef> Drawn = new List<KeyDef>();
    static readonly Dictionary<long, KeyDef> map = new Dictionary<long, KeyDef>();

    static long Id(int vk, bool ext) { return (uint)vk | (ext ? 1L << 40 : 0); }

    static void Reg(KeyDef k, int code)
    {
        k.Vk = code & 0xFFFF; k.Ext = (code & ExtBit) != 0;
        map[Id(k.Vk, k.Ext)] = k;
    }

    static KeyDef Cap(double x, double y, double w, string label, KeyCat cat, params int[] codes)
    {
        var k = new KeyDef { Label = label, Cat = cat, X = KX + x * U + 1, Y = KY + y * 20.5 + 1, W = w * U - 2, H = 18.5 };
        k.Left = k.CX > 239; k.Drawn = Drawn.Count; Drawn.Add(k);
        foreach (int c in codes) Reg(k, c);
        return k;
    }

    static void Alias(KeyDef target, KeyCat cat, int group, params int[] codes)
    {
        var k = new KeyDef { Cat = cat, Alias = target, Group = group, Left = target != null ? target.Left : false };
        foreach (int c in codes) Reg(k, c);
    }

    static Keys()
    {

        Cap(0,0,1,"Esc",KeyCat.Esc,27);
        for(int i=0;i<12;i++)
        {
            double x=2+i+(i/4)*0.5;
            KeyDef f=Cap(x,0,1,"F"+(i+1),KeyCat.Function,112+i);
            f.Group=i+1;
            Alias(f,KeyCat.Function,13+i,124+i);
        }
        string[] rows={"`1234567890-=","QWERTYUIOP[]\\","ASDFGHJKL;'","ZXCVBNM,./"};
        double[] starts={0,1.5,1.75,2.25};
        int[][] oem={new[]{192,189,187},new[]{219,221,220},new[]{186,222},new[]{188,190,191}};
        for(int i=0;i<4;i++)
        {
            int j=0;
            for(int n=0;n<rows[i].Length;n++)
            {
                char c=rows[i][n];
                KeyCat cat=char.IsLetter(c)?KeyCat.Letter:char.IsDigit(c)?KeyCat.Digit:KeyCat.Normal;
                Cap(starts[i]+n,i+1,c==92?1.5:1,c.ToString(),cat,cat==KeyCat.Normal?oem[i][j++]:c);
            }
        }
        Cap(13,1,2,"Back",KeyCat.Backspace,8);
        Cap(0,2,1.5,"Tab",KeyCat.Tab,9);
        Cap(0,3,1.75,"Caps",KeyCat.Caps,20);
        Cap(12.75,3,2.25,"Enter",KeyCat.Enter,13);
        Cap(0,4,2.25,"Shift",KeyCat.Shift,16,160);
        Cap(12.25,4,2.75,"Shift",KeyCat.Shift,16|ExtBit,161);
        Cap(0,5,1.25,"Ctrl",KeyCat.Ctrl,17,162);
        Cap(1.25,5,1.25,"Win",KeyCat.Win,91);
        Cap(2.5,5,1.25,"Alt",KeyCat.Alt,18,164);
        Cap(3.75,5,6.25,"Space",KeyCat.Space,32);
        Cap(10,5,1.25,"Alt",KeyCat.Alt,18|ExtBit,165|ExtBit);
        Cap(11.25,5,1.25,"Win",KeyCat.Win,92);
        Cap(12.5,5,1.25,"Menu",KeyCat.Other,93);
        Cap(13.75,5,1.25,"Ctrl",KeyCat.Ctrl,17|ExtBit,163|ExtBit);
        string[] nav={"Prt","Scr","Pau","Ins","Hm","Pg↑","Del","End","Pg↓"};
        int[] vk={44,145,19,45,36,33,46,35,34};
        for(int i=0;i<9;i++) Cap(15.25+i%3,i/3,1,nav[i],i<3?KeyCat.Other:KeyCat.Nav,vk[i]|ExtBit);
        Cap(16.25,4,1,"↑",KeyCat.Arrow,38|ExtBit).Group=0;
        Cap(15.25,5,1,"←",KeyCat.Arrow,37|ExtBit).Group=1;
        Cap(17.25,5,1,"→",KeyCat.Arrow,39|ExtBit).Group=2;
        Cap(16.25,5,1,"↓",KeyCat.Arrow,40|ExtBit).Group=3;
        Cap(18.5,1,1,"Num",KeyCat.Numpad,144|ExtBit);
        Cap(19.5,1,1,"/",KeyCat.Numpad,111|ExtBit);
        Cap(20.5,1,1,"*",KeyCat.Numpad,106);
        Cap(21.5,1,1,"-",KeyCat.Numpad,109);
        Cap(21.5,2,1,"+",KeyCat.Numpad,107).H+=20.5;
        Cap(21.5,4,1,"Ent",KeyCat.Enter,13|ExtBit).H+=20.5;
        // With Num Lock off, non-extended navigation codes belong to this pad.
        int[] off={45,35,40,34,37,12,39,36,38,33};
        for(int i=0;i<10;i++) Cap(18.5+(i==0?0:(i-1)%3),i==0?5:4-(i-1)/3,i==0?2:1,i.ToString(),KeyCat.Numpad,off[i],96+i);
        Cap(20.5,5,1,".",KeyCat.Numpad,46,110);
        Alias(null, KeyCat.Media, 0, 0xAD | ExtBit, 0xAE | ExtBit, 0xAF | ExtBit, 0xB0 | ExtBit, 0xB1 | ExtBit, 0xB2 | ExtBit, 0xB3 | ExtBit);
        Alias(null, KeyCat.Other, 1, 0x5F | ExtBit);         // Sleep key -> yawn
        Alias(null, KeyCat.Other, 0, 0x15, 0x19, 0x1C, 0x1D, 0x1F, 0x5E | ExtBit, 0xA6 | ExtBit, 0xA7 | ExtBit, 0xA8 | ExtBit, 0xA9 | ExtBit, 0xAA | ExtBit, 0xAB | ExtBit, 0xAC | ExtBit, 0xB4 | ExtBit, 0xB5 | ExtBit, 0xB6 | ExtBit, 0xB7 | ExtBit);
    }

    public static bool IsIgnorable(int vk) { return vk == 0xE5 || vk == 0xE7 || vk == 0xFF || vk == 0; } // IME process key, packet, no key

    public static KeyDef Find(int vk, bool ext)
    {
        KeyDef k;
        if (map.TryGetValue(Id(vk, ext), out k)) return k;
        if (ext && map.TryGetValue(Id(vk, false), out k)) return k;
        if (!ext && map.TryGetValue(Id(vk, true), out k)) return k;
        return null;
    }
}
