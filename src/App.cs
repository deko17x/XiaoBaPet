// Entry point: pure Win32 UpdateLayeredWindow + CreateDIBSection + GDI+ desktop pet (ZERO WPF, ZERO WinForms!).
// Uses native Win32 window, message loop, timers, Shell_NotifyIconW tray and on-demand CreatePopupMenu.
// Targets ultra-low RAM, 0 handle leaks, rock-solid always-on-top, crisp anti-aliased rendering and 30/60/120 FPS.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

static partial class Native
{
    public delegate IntPtr WndProcDelegate(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);
    public const int WS_POPUP = unchecked((int)0x80000000);
    public const int WS_EX_TOPMOST = 0x00000008;
    public const int WS_EX_TRANSPARENT = 0x00000020;
    public const int WS_EX_TOOLWINDOW = 0x00000080;
    public const int WS_EX_LAYERED = 0x00080000;
    public const int WS_EX_NOACTIVATE = 0x08000000;

    public const int GWL_EXSTYLE = -20;
    public const int GW_HWNDPREV = 3;
    public const int SW_HIDE = 0;
    public const int SW_SHOWNOACTIVATE = 4;
    public const int SW_SHOW = 5;

    public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
    public const uint SWP_NOSIZE = 0x0001;
    public const uint SWP_NOMOVE = 0x0002;
    public const uint SWP_NOACTIVATE = 0x0010;
    public const uint SWP_NOOWNERZORDER = 0x0200;

    public const uint WM_NULL = 0x0000;
    public const uint WM_DESTROY = 0x0002;
    public const uint WM_SETCURSOR = 0x0020;
    public const uint WM_DISPLAYCHANGE = 0x007E;
    public const uint WM_MOUSEMOVE = 0x0200;
    public const uint WM_LBUTTONDOWN = 0x0201;
    public const uint WM_LBUTTONUP = 0x0202;
    public const uint WM_RBUTTONDOWN = 0x0204;
    public const uint WM_RBUTTONUP = 0x0205;
    public const uint WM_MOUSEWHEEL = 0x020A;
    public const uint WM_CAPTURECHANGED = 0x0215;
    public const uint WM_TIMER = 0x0113;
    public const uint WM_DPICHANGED = 0x02E0;
    public const uint WM_APP = 0x8000;
    public const uint WM_APP_TRAY = WM_APP + 1;
    public const uint WM_APP_TOGGLE_CT = WM_APP + 2;

    public const int IDC_ARROW = 32512;
    public const int IDC_SIZENS = 32645;
    public const int MK_LBUTTON = 0x0001;
    public const int MK_RBUTTON = 0x0002;
    public const int VK_CONTROL = 0x11;
    public const int VK_MENU = 0x12;
    public const int VK_SHIFT = 0x10;
    public const int VK_RBUTTON = 0x02;

    public const uint MF_STRING = 0x00000000;
    public const uint MF_GRAYED = 0x00000001;
    public const uint MF_DISABLED = 0x00000002;
    public const uint MF_CHECKED = 0x00000008;
    public const uint MF_POPUP = 0x00000010;
    public const uint MF_SEPARATOR = 0x00000800;
    public const uint TPM_RIGHTBUTTON = 0x0002;
    public const uint TPM_NONOTIFY = 0x0080;
    public const uint TPM_RETURNCMD = 0x0100;
#if !MACOS
    public const uint NIF_MESSAGE = 0x00000001;
    public const uint NIF_ICON = 0x00000002;
    public const uint NIF_TIP = 0x00000004;
    public const uint NIM_ADD = 0x00000000;
    public const uint NIM_DELETE = 0x00000002;
    public const uint MONITOR_DEFAULTTONEAREST = 0x00000002;


    public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
    public delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);

    [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SetWindowsHookEx(int id, HookProc fn, IntPtr hMod, uint thread);
    [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr hh, int nCode, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] public static extern IntPtr GetModuleHandle(string name);
    [DllImport("kernel32.dll")] public static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")] public static extern bool SetProcessWorkingSetSizeEx(IntPtr hProcess, IntPtr minSize, IntPtr maxSize, uint flags);
    [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern short GetKeyState(int vk);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] public static extern int GetWindowLong(IntPtr h, int idx);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")] public static extern int SetWindowLong(IntPtr h, int idx, int val);
    [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr hWnd, int uCmd);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr hIcon);
    [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr hwnd);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] public static extern IntPtr SetCapture(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ReleaseCapture();
    [DllImport("user32.dll")] public static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);
    [DllImport("user32.dll")] public static extern IntPtr SetCursor(IntPtr hCursor);
    [DllImport("user32.dll")] public static extern IntPtr SetTimer(IntPtr hWnd, IntPtr nIDEvent, uint uElapse, IntPtr lpTimerFunc);
    [DllImport("user32.dll")] public static extern bool KillTimer(IntPtr hWnd, IntPtr uIDEvent);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern uint RegisterWindowMessage(string lpString);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] public static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern IntPtr CreateWindowEx(int dwExStyle, string lpClassName, string lpWindowName, int dwStyle,
        int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);
    [DllImport("user32.dll")] public static extern bool DestroyWindow(IntPtr hWnd);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);
    [DllImport("user32.dll")] public static extern bool TranslateMessage(ref MSG lpMsg);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr DispatchMessage(ref MSG lpMsg);
    [DllImport("user32.dll")] public static extern void PostQuitMessage(int nExitCode);

    [DllImport("user32.dll")] public static extern IntPtr CreatePopupMenu();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool AppendMenu(IntPtr hMenu, uint uFlags, UIntPtr uIDNewItem, string lpNewItem);
    [DllImport("user32.dll")] public static extern bool DestroyMenu(IntPtr hMenu);
    [DllImport("user32.dll")] public static extern uint TrackPopupMenuEx(IntPtr hMenu, uint fuFlags, int x, int y, IntPtr hwnd, IntPtr lptpm);

    [DllImport("user32.dll")] public static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);
    [DllImport("user32.dll")] public static extern IntPtr MonitorFromRect(ref RECT lprc, uint dwFlags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern bool Shell_NotifyIcon(uint dwMessage, ref NOTIFYICONDATA lpData);
    [DllImport("winmm.dll")] public static extern uint timeBeginPeriod(uint uPeriod);
    [DllImport("winmm.dll")] public static extern uint timeEndPeriod(uint uPeriod);

    [DllImport("gdi32.dll", SetLastError = true)] public static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    [DllImport("gdi32.dll", SetLastError = true)] public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO pbmi, uint iUsage, out IntPtr ppvBits, IntPtr hSection, uint dwOffset);
    [DllImport("gdi32.dll", SetLastError = true)] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
    [DllImport("gdi32.dll", SetLastError = true)] public static extern bool DeleteObject(IntPtr hObject);
    [DllImport("gdi32.dll", SetLastError = true)] public static extern bool DeleteDC(IntPtr hdc);
    [DllImport("gdi32.dll")] public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);
    [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
    [DllImport("user32.dll", SetLastError = true)] public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, uint crKey, ref BLENDFUNCTION pblend, uint dwFlags);

    [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] public struct SIZE { public int CX, CY; }
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] public struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam, lParam; public uint time; public POINT pt; }
    [StructLayout(LayoutKind.Sequential)] public struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
    [StructLayout(LayoutKind.Sequential)]
    public struct BITMAPINFOHEADER
    {
        public uint biSize; public int biWidth, biHeight; public short biPlanes, biBitCount;
        public uint biCompression, biSizeImage; public int biXPelsPerMeter, biYPelsPerMeter; public uint biClrUsed, biClrImportant;
    }
    [StructLayout(LayoutKind.Sequential)] public struct BITMAPINFO { public BITMAPINFOHEADER bmiHeader; public uint bmiColors; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct WNDCLASSEX
    {
        public uint cbSize, style;
        public WndProcDelegate lpfnWndProc;
        public int cbClsExtra, cbWndExtra;
        public IntPtr hInstance, hIcon, hCursor, hbrBackground;
        public string lpszMenuName, lpszClassName;
        public IntPtr hIconSm;
    }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct MONITORINFO
    {
        public uint cbSize;
        public RECT rcMonitor, rcWork;
        public uint dwFlags;
    }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct NOTIFYICONDATA
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uID, uFlags, uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string szTip;
        public uint dwState, dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string szInfo;
        public uint uTimeoutOrVersion;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string szInfoTitle;
        public uint dwInfoFlags;
        public Guid guidItem;
        public IntPtr hBalloonIcon;
    }
#endif
}
#if !MACOS

// Leak-free reusable top-down DIB section surface for UpdateLayeredWindow.
sealed class LayeredSurface : IDisposable
{
    IntPtr memDc, hBmp, oldBmp, bits;
    Bitmap bmp;
    int width, height;

    public int Width { get { return width; } }
    public int Height { get { return height; } }
    public Graphics Canvas { get; private set; }

    public void EnsureSize(int w, int h)
    {
        w = Math.Max(16, w); h = Math.Max(16, h);
        if (bmp != null && w == width && h == height) return;
        Release();
        width = w; height = h;

        var bi = new Native.BITMAPINFO();
        bi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(Native.BITMAPINFOHEADER));
        bi.bmiHeader.biWidth = w;
        bi.bmiHeader.biHeight = -h;
        bi.bmiHeader.biPlanes = 1;
        bi.bmiHeader.biBitCount = 32;
        bi.bmiHeader.biCompression = 0;

        memDc = Native.CreateCompatibleDC(IntPtr.Zero);
        hBmp = Native.CreateDIBSection(memDc, ref bi, 0, out bits, IntPtr.Zero, 0);
        if (hBmp == IntPtr.Zero || bits == IntPtr.Zero) { Release(); return; }
        oldBmp = Native.SelectObject(memDc, hBmp);
        bmp = new Bitmap(w, h, w * 4, PixelFormat.Format32bppPArgb, bits);
        Canvas=Graphics.FromImage(bmp);
    }

    public void Present(IntPtr hwnd, int x, int y, byte alpha)
    {
        if (memDc == IntPtr.Zero || bmp == null || hwnd == IntPtr.Zero) return;
        var dst = new Native.POINT { X = x, Y = y };
        var sz = new Native.SIZE { CX = width, CY = height };
        var src = new Native.POINT { X = 0, Y = 0 };
        var blend = new Native.BLENDFUNCTION { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = alpha, AlphaFormat = 1 };
        Native.UpdateLayeredWindow(hwnd, IntPtr.Zero, ref dst, ref sz, memDc, ref src, 0, ref blend, 2);
    }

    void Release()
    {
        if(Canvas!=null){ Canvas.Dispose(); Canvas=null; }
        if (bmp != null) { bmp.Dispose(); bmp = null; }
        if (memDc != IntPtr.Zero)
        {
            if (oldBmp != IntPtr.Zero) { Native.SelectObject(memDc, oldBmp); oldBmp = IntPtr.Zero; }
            Native.DeleteDC(memDc); memDc = IntPtr.Zero;
        }
        if (hBmp != IntPtr.Zero) { Native.DeleteObject(hBmp); hBmp = IntPtr.Zero; }
        bits = IntPtr.Zero;
    }

    public void Dispose() { Release(); }
}

#endif
sealed class Settings
{
    public int SettingsVer = 8;
    public bool Side, Square, Mirror;
    public double X = 200, Y = 200, Scale = 0.75, Opacity = 1.0;
    public bool TopMost = true, ClickThrough, AutoStart;
    public bool MouseReturns=true, IdleActions=true, Quick=true;
    public bool AutoHideFs = false, Audio = true, BreakRemind = true;
    public bool NightCompanion;
    public static bool NightAt(DateTime local)
    {
        int minute=local.Hour*60+local.Minute;
        return minute>=1320 || minute<330;
    }
    public int BubbleMode = 1, Fps = 60, Accessory = 0, Theme = 0, PomoFocusMin = 25;
    public long TodayKeys, TotalKeys, TodayClicks;
    public string TodayDate = "";

    readonly Dictionary<string, string> extra = new Dictionary<string, string>();
#if MACOS
    public static string Dir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", "XiaoBaPet"); } }
    public bool TestOnly;
#else
    public static string Dir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XiaoBaPet"); } }
#endif
    public static string FilePath { get { return Path.Combine(Dir, "settings.ini"); } }

    public static Settings Load()
    {
        Settings s = new Settings();
        int loadedVer = 0;
        try
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
            {
                int i = line.IndexOf('='); if (i < 0) continue;
                string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
                if (k == "ver") loadedVer = int.Parse(v, ci);
                else if (k == "side") s.Side = v == "1";
                else if (k == "square") s.Square = v == "1";
                else if (k == "mirror") s.Mirror = v == "1";
                else if (k == "x") s.X = double.Parse(v, ci);
                else if (k == "y") s.Y = double.Parse(v, ci);
                else if (k == "scale") s.Scale = double.Parse(v, ci);
                else if (k == "opacity") s.Opacity = Math.Max(0.4, Math.Min(1.0, double.Parse(v, ci)));
                else if (k == "topmost") s.TopMost = v == "1";
                else if (k == "clickthrough") s.ClickThrough = v == "1";
                else if (k == "autostart") s.AutoStart = v == "1";
                else if (k == "autohide_fs") s.AutoHideFs = v == "1";
                else if (k == "mouse_returns") s.MouseReturns = v=="1";
                else if (k == "quick_bar") s.Quick=v=="1";
                else if (k == "idle_actions") s.IdleActions = v=="1";
                else if (k == "audio") s.Audio = v == "1";
                else if (k == "break_remind") s.BreakRemind = v == "1";
                else if (k == "bubble") s.BubbleMode = int.Parse(v, ci);
                else if (k == "fps") s.Fps = int.Parse(v, ci);
                else if (k == "accessory") s.Accessory = int.Parse(v, ci);
                else if (k == "theme") s.Theme = int.Parse(v, ci);
                else if (k == "night_always") s.NightCompanion = v == "1";
                else if (k == "pomo_min") s.PomoFocusMin = int.Parse(v, ci);
                else if (k == "today_keys") s.TodayKeys = long.Parse(v, ci);
                else if (k == "total_keys") s.TotalKeys = long.Parse(v, ci);
                else if (k == "today_clicks") s.TodayClicks = long.Parse(v, ci);
                else if (k == "today_date") s.TodayDate = v;
                else s.extra[k] = v;
            }
        }
        catch (Exception) { }
        // One-time v8 upgrade: guarantee always-on-top stays visible over maximized/borderless apps.
        if (loadedVer < 8)
        {
            s.TopMost = true;
            s.AutoHideFs = false;
            s.SettingsVer = 8;
            s.Save();
        }
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        if (s.TodayDate != today) { s.TodayDate = today; s.TodayKeys = 0; s.TodayClicks = 0; }
        if (s.Fps != 30 && s.Fps != 60 && s.Fps != 120) s.Fps = 60;
        if (s.BubbleMode < 0 || s.BubbleMode > 2) s.BubbleMode = 1;
        if (s.Accessory < 0 || s.Accessory > 4) s.Accessory = 0;
        if (s.Theme < 0 || s.Theme > 2) s.Theme = 0;
        if (s.PomoFocusMin != 25 && s.PomoFocusMin != 45) s.PomoFocusMin = 25;
        return s;
    }

    public void Save()
    {
#if MACOS
        if (TestOnly) return;
#endif
        try
        {
            Directory.CreateDirectory(Dir);
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.Append("ver=").Append(SettingsVer).Append('\n');
            sb.Append("side=").Append(Side ? 1 : 0).Append('\n');
            sb.Append("square=").Append(Square ? 1 : 0).Append('\n');
            sb.Append("mirror=").Append(Mirror ? 1 : 0).Append('\n');
            sb.Append("x=").Append(X.ToString(ci)).Append('\n');
            sb.Append("y=").Append(Y.ToString(ci)).Append('\n');
            sb.Append("scale=").Append(Scale.ToString(ci)).Append('\n');
            sb.Append("opacity=").Append(Opacity.ToString(ci)).Append('\n');
            sb.Append("topmost=").Append(TopMost ? 1 : 0).Append('\n');
            sb.Append("clickthrough=").Append(ClickThrough ? 1 : 0).Append('\n');
            sb.Append("autostart=").Append(AutoStart ? 1 : 0).Append('\n');
            sb.Append("autohide_fs=").Append(AutoHideFs ? 1 : 0).Append('\n');
            sb.Append("mouse_returns=").Append(MouseReturns ? 1 : 0).AppendLine();
            sb.Append("quick_bar=").Append(Quick ? 1 : 0).AppendLine();
            sb.Append("idle_actions=").Append(IdleActions ? 1 : 0).AppendLine();
            sb.Append("audio=").Append(Audio ? 1 : 0).Append('\n');
            sb.Append("break_remind=").Append(BreakRemind ? 1 : 0).Append('\n');
            sb.Append("bubble=").Append(BubbleMode).Append('\n');
            sb.Append("fps=").Append(Fps).Append('\n');
            sb.Append("accessory=").Append(Accessory).Append('\n');
            sb.Append("theme=").Append(Theme).Append('\n');
            sb.Append("night_always=").Append(NightCompanion ? 1 : 0).Append('\n');
            sb.Append("pomo_min=").Append(PomoFocusMin).Append('\n');
            sb.Append("today_keys=").Append(TodayKeys).Append('\n');
            sb.Append("total_keys=").Append(TotalKeys).Append('\n');
            sb.Append("today_clicks=").Append(TodayClicks).Append('\n');
            sb.Append("today_date=").Append(TodayDate).Append('\n');
            foreach (KeyValuePair<string, string> kv in extra) sb.Append(kv.Key).Append('=').Append(kv.Value).Append('\n');
            File.WriteAllText(FilePath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception) { }
    }
}

sealed partial class PetWindow : IDisposable
{
    public readonly Brain Br;
    public readonly Settings St;
    public IntPtr Handle;
    public bool ClickThrough, HiddenByFullscreen, UserHidden, Visible;

    const int ID_HOLD = 2, ID_SLOW = 3, ID_STATS = 4, ID_DEBOUNCE = 5;
    const string ClassName = "XiaoBaPetWndClass";
    const double MinScale = 0.20, MaxScale = 2.50;

    readonly LayeredSurface surface = new LayeredSurface();
    readonly Stopwatch sw = new Stopwatch();
    readonly Native.WndProcDelegate keepWndProc;
#if !MACOS
    readonly Native.MonitorEnumProc keepMonEnum;
    readonly StringBuilder clsBuf = new StringBuilder(128);
#endif
#if MACOS
    IntPtr curArrow = IntPtr.Zero, curSizeNS;
    bool menuOpen;
    volatile int frameIntervalMs;
    double lastFrameSec, lastAudioSec;
#else
    readonly uint taskbarCreatedMsg;

    IntPtr curArrow, curSizeNS, trayIcon;
    bool trayAdded, menuOpen;
    volatile int frameIntervalMs;
    double lastFrameSec, lastAudioSec, lastTrimSec = -999;
    bool hiResTimerOn;
#endif

    AudioMeter audio;
#if !MACOS
    IntPtr hookK, hookM;
    Native.HookProc keepK, keepM;
#endif
    const uint FrameMessage=Native.WM_APP+3;
    readonly AutoResetEvent pacingChanged=new AutoResetEvent(false);
    Thread pacer;
    volatile bool stopping;
    int framePending;
    bool pointerMoved;
    int lastMouseX, lastMouseY;
    bool gotCursor;

    readonly List<Rectangle> monList = new List<Rectangle>();
    Rectangle[] screenBounds = new Rectangle[0];
    double scale;
    int winX, winY, winW, winH;

    // Gestures
    bool leftDown, dragging, rightHeld, resizing, changed;
    int startMouseX, startMouseY, startWinX, startWinY;
    double startScale, startDpi;
    int anchorMidX, anchorBottom;

    static readonly Font pctFont = new Font(Character.FontName, 11f, FontStyle.Bold, GraphicsUnit.Pixel);
    static readonly Brush pctBg = new SolidBrush(Geo.C(0x284964u, 0.90));
    static readonly StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

    // Menu command IDs
    const uint CMD_SHOW = 101, CMD_TOP = 102, CMD_THROUGH = 103, CMD_FS = 104;
    const uint CMD_ACT_BASE = 200;
    const uint CMD_POMO_25 = 301, CMD_POMO_45 = 302, CMD_POMO_STOP = 303, CMD_BREAK_TOGGLE = 304, CMD_BREAK_PREVIEW = 305;
    const uint CMD_SHAPE_OVAL = 401, CMD_SHAPE_SQ = 402, CMD_ANG_NORMAL = 403, CMD_ANG_SIDE = 404, CMD_MIRROR = 405, CMD_NIGHT = 406;
    const uint CMD_THEME_BASE = 420;
    const uint CMD_ACC_BASE = 440;
    const uint CMD_OP_BASE = 460;
    const uint CMD_AUDIO = 501, CMD_MOUSE_RETURN = 502, CMD_IDLE_ACTIONS = 503, CMD_BUBBLE_BASE = 510, CMD_FPS_BASE = 520;
    const uint CMD_STAT_RESET = 601;
    const uint CMD_AUTO = 701, CMD_ADMIN = 702, CMD_QUIT = 703;
    static readonly double[] OpVals = { 1.0, 0.85, 0.70, 0.55 };
    static readonly int[] FpsVals = { 30, 60, 120 };

    public PetWindow(Brain br, Settings st)
    {
        Br = br; St = st;
        scale = Bound(st.Scale);
        ClickThrough = st.ClickThrough;
#if MACOS
        keepWndProc = Dispatch;
#else
        keepWndProc = WndProc;
#endif
#if MACOS
        curSizeNS = (IntPtr)1;
#else
        keepMonEnum = EnumMonCb;
        taskbarCreatedMsg = Native.RegisterWindowMessage("TaskbarCreated");
        curArrow = Native.LoadCursor(IntPtr.Zero, (IntPtr)Native.IDC_ARROW);
        curSizeNS = Native.LoadCursor(IntPtr.Zero, (IntPtr)Native.IDC_SIZENS);
#endif

        ApplySettingsToBrain();
        RefreshScreens();

        Br.NormalizeScreenPoint = NormalizeScreenPoint;
        Br.ScreenToCanvas = ScreenToCanvas;
        Br.IsCanvasHit = IsCanvasHit;
        Br.ClickThroughState = ClickThrough;

#if MACOS
        Handle = Native.CreatePanel(keepWndProc, ClickThrough);
#else
        IntPtr hInst = Native.GetModuleHandle(null);
        trayIcon = LoadTrayIcon();
        var wc = new Native.WNDCLASSEX
        {
            cbSize = (uint)Marshal.SizeOf(typeof(Native.WNDCLASSEX)),
            lpfnWndProc = keepWndProc,
            hInstance = hInst,
            hIcon = trayIcon, hIconSm = trayIcon,
            hCursor = curArrow,
            lpszClassName = ClassName
        };
        Native.RegisterClassEx(ref wc);

        int exStyle = Native.WS_EX_LAYERED | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE;
        if (St.TopMost) exStyle |= Native.WS_EX_TOPMOST;
        if (ClickThrough) exStyle |= Native.WS_EX_TRANSPARENT;

        Handle = Native.CreateWindowEx(exStyle, ClassName, "XiaoBaPet", Native.WS_POPUP, 0, 0, 100, 100, IntPtr.Zero, IntPtr.Zero, hInst, IntPtr.Zero);
        if (Handle == IntPtr.Zero) throw new InvalidOperationException("CreateWindowEx failed");
#endif

        double dpi = GetDpiScale();
        winX = (int)Math.Round(st.X * dpi);
        winY = (int)Math.Round(st.Y * dpi);
        UpdatePixelSize(scale, true);
        ClampOnScreen();

#if MACOS
        SetTopMost(St.TopMost); hotkey = Native.Install();
#else
        AddTrayIcon();
        SetTopMost(St.TopMost);
        InstallHooks();
        hotkey=RegisterHotKey(Handle,71,0x4003,0x50);
#endif

        sw.Start();
        pacer=new Thread(PaceFrames){IsBackground=true,Name="Frame pacing"};
        pacer.Start();
        lastFrameSec = sw.Elapsed.TotalSeconds;
        SetFrameInterval(ActiveIntervalMs());
        Native.SetTimer(Handle, (IntPtr)ID_SLOW, 1000, IntPtr.Zero);
        Native.SetTimer(Handle, (IntPtr)ID_STATS, 120000, IntPtr.Zero);

        Visible = true;
        Native.ShowWindow(Handle, Native.SW_SHOWNOACTIVATE);
        RenderNow();
        EnsureTopMost(true);
    }

    static double Bound(double v) { return Math.Max(MinScale, Math.Min(MaxScale, v)); }

#if !MACOS
    double GetDpiScale()
    {
        try
        {
            if (Handle != IntPtr.Zero)
            {
                uint dpi = Native.GetDpiForWindow(Handle);
                if (dpi >= 72) return dpi / 96.0;
            }
        }
        catch (Exception) { }
        try
        {
            IntPtr hdc = Native.GetDC(IntPtr.Zero);
            if (hdc != IntPtr.Zero)
            {
                int lx = Native.GetDeviceCaps(hdc, 88);
                Native.ReleaseDC(IntPtr.Zero, hdc);
                if (lx >= 72) return lx / 96.0;
            }
        }
        catch (Exception) { }
        return 1.0;
    }

    public void RunLoop()
    {
        Native.MSG msg;
        while (Native.GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
        {
            Native.TranslateMessage(ref msg);
            Native.DispatchMessage(ref msg);
        }
    }

#endif
    IntPtr WndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (hwnd!=Handle && Handle!=IntPtr.Zero)return QuickProc(hwnd,msg,wParam,lParam);
#if !MACOS
        if (taskbarCreatedMsg != 0 && msg == taskbarCreatedMsg)
        {
            trayAdded = false;
            AddTrayIcon();
            return IntPtr.Zero;
        }
#endif
        switch (msg)
        {
            case FrameMessage:
                Interlocked.Exchange(ref framePending,0);
                OnFrameTick();
                return IntPtr.Zero;
            case 0x0312:
                if(wParam.ToInt64()==71)RandomCard();
                return IntPtr.Zero;
            case 0x208:
                RandomCard();return IntPtr.Zero;
            case Native.WM_TIMER:
                int id = unchecked((int)wParam.ToInt64());
                if(id==6 && pendingClick)SingleClick();
                else if (id == ID_HOLD) BeginResize();
                else if (id == ID_SLOW) OnSlowTick();
                else if (id == ID_STATS) { SyncStatsToSettings(); St.Save(); }
                else if (id == ID_DEBOUNCE) { Native.KillTimer(Handle, (IntPtr)ID_DEBOUNCE); UpdatePixelSize(scale, true); RenderNow(); }
                return IntPtr.Zero;

            case Native.WM_SETCURSOR:
                Native.SetCursor(resizing ? curSizeNS : curArrow);
                return (IntPtr)1;

            case Native.WM_LBUTTONDOWN:
                if (!rightHeld)
                {
                    Native.POINT p; Native.GetCursorPos(out p);
                    leftDown = true; dragging = false;
                    startMouseX = p.X; startMouseY = p.Y; startWinX = winX; startWinY = winY;
                    Native.SetCapture(Handle);
                }
                return IntPtr.Zero;

            case Native.WM_RBUTTONDOWN:
                if (!leftDown)
                {
                    Native.POINT p; Native.GetCursorPos(out p);
                    rightHeld = true; resizing = changed = false;
                    startMouseY = p.Y; startDpi = GetDpiScale(); startScale = scale;
                    anchorMidX = winX + winW / 2; anchorBottom = winY + winH;
                    Native.SetCapture(Handle);
                    Native.SetTimer(Handle, (IntPtr)ID_HOLD, 300, IntPtr.Zero);
                }
                return IntPtr.Zero;

            case Native.WM_MOUSEMOVE:
                {
                    Native.POINT p; Native.GetCursorPos(out p);
                    if (rightHeld && resizing && (Native.GetKeyState(Native.VK_RBUTTON) & 0x8000) != 0)
                    {
                        ResizeTo(p.Y);
                    }
                    else if (leftDown && (unchecked((int)wParam.ToInt64()) & Native.MK_LBUTTON) != 0)
                    {
                        int dx = p.X - startMouseX, dy = p.Y - startMouseY;
                        if (!dragging && Math.Abs(dx) + Math.Abs(dy) > 5){
                        dragging=true;HideQuick();pendingClick=false;Native.KillTimer(Handle,(IntPtr)6);
                        Br.SetCarried(true);Wake();
                    }
                        if (dragging) { winX = startWinX + dx; winY = startWinY + dy; RenderNow(); }
                    }
                }
                return IntPtr.Zero;

            case Native.WM_LBUTTONUP:
                if (leftDown)
                {
                    bool wasDrag = dragging;
                    if(wasDrag)Br.SetCarried(false);
                    leftDown = dragging = false;
                    Native.ReleaseCapture();
                    if (wasDrag)
                    {
                        pendingClick=false;Native.KillTimer(Handle,(IntPtr)6);
                        SnapToEdge(); ClampOnScreen(); RenderNow(); EnsureTopMost(true); St.Save();
                    }
                    else
                    {
                        Native.POINT p; Native.GetCursorPos(out p);
                        PointF cp = ScreenToCanvas(p.X, p.Y);
                        KeyDef key = Br.Stage.Active || Br.Desk.Listening ? null : Br.Desk.Hit(cp);
                        if (key != null) { pendingClick=false;Native.KillTimer(Handle,(IntPtr)6);Br.Poke(key); }
                        else if(pendingClick && Math.Abs(cp.X-clickPoint.X)<30 && Math.Abs(cp.Y-clickPoint.Y)<30)RandomCard();
                        else {
                            if(pendingClick)SingleClick();
                            clickPoint=cp;pendingClick=true;
                            Native.SetTimer(Handle,(IntPtr)6,GetDoubleClickTime(),IntPtr.Zero);
                        }
                        Wake();
                    }
                }
                return IntPtr.Zero;

            case Native.WM_RBUTTONUP:
                if (rightHeld)
                {
                    bool showMenu = !resizing;
                    if (resizing) { Native.POINT p; Native.GetCursorPos(out p); ResizeTo(p.Y); }
                    FinishRight();
                    if (showMenu) ShowContextMenu();
                }
                return IntPtr.Zero;

            case Native.WM_CAPTURECHANGED:
                if(dragging)Br.SetCarried(false);
                FinishRight();
                leftDown = dragging = false;
                return IntPtr.Zero;

            case Native.WM_MOUSEWHEEL:
                {
                    short delta = (short)((wParam.ToInt64() >> 16) & 0xFFFF);
                    bool modDown = (Native.GetKeyState(Native.VK_CONTROL) & 0x8000) != 0 || (Native.GetKeyState(Native.VK_MENU) & 0x8000) != 0 || (Native.GetKeyState(Native.VK_SHIFT) & 0x8000) != 0;
                    if (!rightHeld && !modDown && delta != 0)
                    {
                        double target = Bound(scale * (delta > 0 ? 1.08 : 1 / 1.08));
                        int midX = winX + winW / 2, bottom = winY + winH;
                        UpdatePixelSize(target, false);
                        winX = midX - winW / 2; winY = bottom - winH;
                        ClampOnScreen();
                        Native.SetTimer(Handle, (IntPtr)ID_DEBOUNCE, 160, IntPtr.Zero);
                        St.Scale = target; St.Save();
                        Br.WheelBounce(); Wake(); RenderNow();
                    }
                }
                return IntPtr.Zero;

            case Native.WM_DISPLAYCHANGE:
            case Native.WM_DPICHANGED:
                RefreshScreens();
                ClampOnScreen();
                RenderNow();
                EnsureTopMost(true);
                return IntPtr.Zero;

            case Native.WM_APP_TOGGLE_CT:
                SetClickThrough(!ClickThrough);
                return IntPtr.Zero;

            case Native.WM_APP_TRAY:
                {
                    uint lm = (uint)(lParam.ToInt64() & 0xFFFF);
                    if (lm == Native.WM_LBUTTONUP) { if (Visible) HidePet(); else ShowPet(); }
                    else if (lm == Native.WM_RBUTTONUP) ShowContextMenu();
                }
                return IntPtr.Zero;

            case Native.WM_DESTROY:
                Native.PostQuitMessage(0);
                return IntPtr.Zero;
        }
        return Native.DefWindowProc(hwnd, msg, wParam, lParam);
    }

    public void SetTopMost(bool on)
    {
        St.TopMost = on;
        if (Handle == IntPtr.Zero) return;
#if MACOS
        Native.Top(on);
#else
        Native.SetWindowPos(Handle, on ? Native.HWND_TOPMOST : Native.HWND_NOTOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE | Native.SWP_NOOWNERZORDER);
#endif
    }

#if !MACOS
    // Re-asserts TOPMOST Z-order only when a real visible window actually climbed above us (no flicker, no focus steal).
    void EnsureTopMost(bool force)
    {
        if (!St.TopMost || !Visible || menuOpen || Handle == IntPtr.Zero) return;
        if (force)
        {
            Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE | Native.SWP_NOOWNERZORDER);
            return;
        }
        IntPtr prev = Native.GetWindow(Handle, Native.GW_HWNDPREV);
        int hops = 0;
        while (prev != IntPtr.Zero && hops < 16)
        {
            if (prev!=quickWindow && Native.IsWindowVisible(prev))
            {
                Native.RECT rc;
                if (Native.GetWindowRect(prev, out rc) && (rc.Right - rc.Left) > 8 && (rc.Bottom - rc.Top) > 8)
                {
                    clsBuf.Length = 0;
                    int n = Native.GetClassName(prev, clsBuf, clsBuf.Capacity);
                    string cls = n > 0 ? clsBuf.ToString() : "";
                    if (cls != "#32768" && cls != "tooltips_class32" && cls != "NotifyIconOverflowWindow")
                    {
                        Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE | Native.SWP_NOOWNERZORDER);
                        return;
                    }
                }
            }
            prev = Native.GetWindow(prev, Native.GW_HWNDPREV);
            hops++;
        }
    }

#endif
    public void SetClickThrough(bool on)
    {
        FinishRight();
        if(on)HideQuick();
        ClickThrough = on; Br.ClickThroughState = on; St.ClickThrough = on; St.Save();
        if (Handle == IntPtr.Zero) return;
#if MACOS
        Native.Through(on);
#else
        int style = Native.GetWindowLong(Handle, Native.GWL_EXSTYLE);
        if (on) style |= Native.WS_EX_TRANSPARENT; else style &= ~Native.WS_EX_TRANSPARENT;
        Native.SetWindowLong(Handle, Native.GWL_EXSTYLE, style);
#endif
        EnsureTopMost(true);
    }

    public void ApplySettingsToBrain()
    {
        Br.Desk.Side = St.Side;
        Br.Desk.Square = St.Square;
        Br.Desk.Theme = St.Theme;
        Br.Desk.Accessory = St.Accessory;
        Br.BubbleMode = St.BubbleMode;
        Br.MouseReturns=St.MouseReturns; Br.IdleActions=St.IdleActions;
        Br.AudioEnabled = St.Audio;
        Br.BreakRemind = St.BreakRemind;
        Br.TodayKeys = St.TodayKeys;
        Br.TotalKeys = St.TotalKeys;
        Br.TodayClicks = St.TodayClicks;
        Br.Desk.LateNight = Br.LateNight = St.NightCompanion || Settings.NightAt(DateTime.Now);
        if (!St.Audio && audio != null) { audio.Dispose(); audio = null; }
    }

    public void SyncStatsToSettings()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        if (St.TodayDate != today) { St.TodayDate = today; Br.TodayKeys = 0; Br.TodayClicks = 0; }
        St.TodayKeys = Br.TodayKeys; St.TotalKeys = Br.TotalKeys; St.TodayClicks = Br.TodayClicks;
    }

#if !MACOS
    bool EnumMonCb(IntPtr hMon, IntPtr hdc, ref Native.RECT rc, IntPtr data)
    {
        monList.Add(new Rectangle(rc.Left, rc.Top, rc.Right - rc.Left, rc.Bottom - rc.Top));
        return true;
    }

    void RefreshScreens()
    {
        try
        {
            monList.Clear();
            Native.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, keepMonEnum, IntPtr.Zero);
            screenBounds = monList.ToArray();
        }
        catch (Exception) { }
    }

    Rectangle CurrentWorkArea()
    {
        var r = new Native.RECT { Left = winX, Top = winY, Right = winX + winW, Bottom = winY + winH };
        IntPtr mon = Native.MonitorFromRect(ref r, Native.MONITOR_DEFAULTTONEAREST);
        var mi = new Native.MONITORINFO { cbSize = (uint)Marshal.SizeOf(typeof(Native.MONITORINFO)) };
        if (mon != IntPtr.Zero && Native.GetMonitorInfo(mon, ref mi))
            return new Rectangle(mi.rcWork.Left, mi.rcWork.Top, mi.rcWork.Right - mi.rcWork.Left, mi.rcWork.Bottom - mi.rcWork.Top);
        return new Rectangle(0, 0, 1920, 1040);
    }

#endif
    PointF NormalizeScreenPoint(int x, int y)
    {
        var arr = screenBounds;
        for (int i = 0; i < arr.Length; i++)
            if (arr[i].Contains(x, y))
                return new PointF((float)(2.0 * (x - arr[i].Left) / Math.Max(1, arr[i].Width) - 1),
                                  (float)(2.0 * (y - arr[i].Top) / Math.Max(1, arr[i].Height) - 1));
        return new PointF(0, 0);
    }

    PointF ScreenToCanvas(int x, int y)
    {
        double sx = winW > 1 ? (double)winW / Character.W : 1;
        double cx = (x - winX) / sx;
        if (St.Mirror) cx = Character.W - cx;
        return new PointF((float)cx, (float)((y - winY) / sx));
    }

    bool IsCanvasHit(double cx, double cy)
    {
        if (cx < 0 || cy < 0 || cx > Character.W || cy > Character.H) return false;
        double dx = cx - Character.CX, dy = cy - 150;
        if (dx * dx + dy * dy <= 118 * 118) return true;
        return cy >= 195 && cy <= 360 && cx >= 24 && cx <= 416;
    }

    void UpdatePixelSize(double s, bool rebuildCache)
    {
        scale = s;
        double dpi = GetDpiScale();
        winW = Math.Max(48, (int)Math.Round(Character.W * s * dpi));
        winH = Math.Max(42, (int)Math.Round(Character.H * s * dpi));
        surface.EnsureSize(winW, winH);
        if (rebuildCache)
        {
            Br.Desk.SetOutputSize(winW,winH);
            Br.Desk.RasterScale = Math.Max(1.0, Math.Min(2.25, Math.Ceiling(s * dpi * 4) / 4));
        }
    }

    public void ClampOnScreen()
    {
        try
        {
            Rectangle area = CurrentWorkArea();
            winX = Math.Max(area.Left, Math.Min(winX, area.Right - winW));
            winY = Math.Max(area.Top, Math.Min(winY, area.Bottom - winH));
            double dpi = GetDpiScale();
            St.X = winX / dpi; St.Y = winY / dpi;
        }
        catch (Exception) { }
    }

    void SnapToEdge()
    {
        try
        {
            Rectangle area = CurrentWorkArea();
            int snap = (int)Math.Round(14 * GetDpiScale());
            if (Math.Abs(winX - area.Left) <= snap) winX = area.Left;
            else if (Math.Abs(winX - (area.Right - winW)) <= snap) winX = area.Right - winW;
            if (Math.Abs(winY - area.Top) <= snap) winY = area.Top;
            else if (Math.Abs(winY - (area.Bottom - winH)) <= snap) winY = area.Bottom - winH;
        }
        catch (Exception) { }
    }

    int ActiveIntervalMs() { return Math.Max(8, (int)Math.Round(1000.0 / St.Fps)); }
#if !MACOS
    void SetHiRes(bool on)
    {
        if (hiResTimerOn == on) return;
        hiResTimerOn = on;
        try { if (on) Native.timeBeginPeriod(1); else Native.timeEndPeriod(1); } catch (Exception) { }
    }
#endif
    // Only the window thread draws. Skip missed deadlines and coalesce queued frames.
    void PaceFrames()
    {
        double next=0;
        while(!stopping){
            int ms=frameIntervalMs;
            if(ms<=0){ pacingChanged.WaitOne(); next=0; continue; }
            double period=ms==17 ? 1000.0/60 : ms==8 ? 1000.0/120 : ms==33 ? 1000.0/30 : ms;
            double now=sw.Elapsed.TotalMilliseconds;
            if(next==0) next=now+period;
            int wait=(int)Math.Round(next-now);
            if(wait>0 && pacingChanged.WaitOne(wait)){next=0;continue;}
            if(stopping) break;
            if(Interlocked.Exchange(ref framePending,1)==0 &&
                !Native.PostMessage(Handle,FrameMessage,IntPtr.Zero,IntPtr.Zero))
                Interlocked.Exchange(ref framePending,0);
            now=sw.Elapsed.TotalMilliseconds;
            next+=period;
            if(next<=now) next=now+period;
        }
    }

    void SetFrameInterval(int ms)
    {
        if(frameIntervalMs==ms)return;
        SetHiRes(ms>0 && ms<=33);
        frameIntervalMs=ms;
        pacingChanged.Set();
    }

#if !MACOS
    void TrimWorkingSet(bool force)
    {
        double now = sw.Elapsed.TotalSeconds;
        if (!force && now - lastTrimSec < 30.0) return;
        lastTrimSec = now;
        try
        {
            GC.Collect(2, GCCollectionMode.Optimized, false);
            Native.SetProcessWorkingSetSizeEx(Native.GetCurrentProcess(), (IntPtr)(-1), (IntPtr)(-1), 0);
        }
        catch (Exception) { }
    }
#endif

    public void Wake()
    {
        if(!Visible)return;
        bool idle=frameIntervalMs>33;
        SetFrameInterval(ActiveIntervalMs());
        if(idle && Interlocked.Exchange(ref framePending,1)==0 &&
           !Native.PostMessage(Handle,FrameMessage,IntPtr.Zero,IntPtr.Zero))
            Interlocked.Exchange(ref framePending,0);
    }

    public void HidePet()
    {
        pendingClick=false;Native.KillTimer(Handle,(IntPtr)6);
        UserHidden = true; Visible = false;
        HideQuick();Native.ShowWindow(Handle, Native.SW_HIDE);
        SetFrameInterval(0);
        Br.Pause();
        TrimWorkingSet(false);
    }

    public void ShowPet()
    {
        UserHidden = false; HiddenByFullscreen = false; Visible = true;
        Native.ShowWindow(Handle, Native.SW_SHOWNOACTIVATE);
        ClampOnScreen(); Wake(); RenderNow(); EnsureTopMost(true);
    }

    void OnSlowTick()
    {
        GifClip.Trim(false);
        bool wantNight = St.NightCompanion || Settings.NightAt(DateTime.Now);
        if(St.TodayDate!=DateTime.Now.ToString("yyyy-MM-dd"))SyncStatsToSettings();
        if (Br.LateNight != wantNight) { Br.Desk.LateNight = Br.LateNight = wantNight; if (Visible) RenderNow(); }

        if (!St.AutoHideFs || UserHidden)
        {
            if (HiddenByFullscreen) { HiddenByFullscreen = false; if (!UserHidden) { Visible = true; Native.ShowWindow(Handle, Native.SW_SHOWNOACTIVATE); Wake(); RenderNow(); EnsureTopMost(true); } }
            EnsureTopMost(false);
            
            return;
        }
        bool fs = FullscreenDetector.IsFullscreen(Handle);
        if (fs && Visible) { HiddenByFullscreen = true; Visible = false; HideQuick();Native.ShowWindow(Handle, Native.SW_HIDE); SetFrameInterval(0); Br.Pause(); TrimWorkingSet(false); }
        else if (!fs && HiddenByFullscreen) { HiddenByFullscreen = false; Visible = true; Native.ShowWindow(Handle, Native.SW_SHOWNOACTIVATE); ClampOnScreen(); Wake(); RenderNow(); EnsureTopMost(true); }
        else EnsureTopMost(false);
    }

    // Optional one-shot frame interval sample. No input or audio data is stored.
    readonly List<double> intervals=Environment.GetEnvironmentVariable("XIAOBA_FRAME_CHECK")=="1" ? new List<double>(301) : null;
    void OnFrameTick()
    {
        if (!Visible) return;
        double now = sw.Elapsed.TotalSeconds;
        double dt = now - lastFrameSec;
        lastFrameSec = now;
        if (dt <= 0) return;
        if(intervals!=null && intervals.Count<300 && now>1 && frameIntervalMs==ActiveIntervalMs()){
            intervals.Add(dt*1000);
            if(intervals.Count==300){
                try { File.WriteAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"frames-ms.txt"),
                    intervals.ConvertAll(v=>v.ToString("F3",System.Globalization.CultureInfo.InvariantCulture))); }
                catch(IOException){} catch(UnauthorizedAccessException){}
            }
        }
        if (dt > 0.25) dt = 0.25;

        if (St.Audio && now - lastAudioSec >= 0.07)
        {
            double sampleDt=Math.Min(.25,now-lastAudioSec);
            lastAudioSec = now;
            if (audio == null) audio = new AudioMeter();
            Br.UpdateAudio(audio.SamplePeak(), sampleDt);
        }
        else if (!St.Audio)
        {
            Br.UpdateAudio(0f, dt);
        }

        Native.POINT p;
        if (Native.GetCursorPos(out p))
        {
            PointF cp = ScreenToCanvas(p.X, p.Y);
            bool on = cp.X >= 0 && cp.Y >= 0 && cp.X <= Character.W && cp.Y <= Character.H;
            Br.SetCursor(cp.X, cp.Y, on && !ClickThrough && !leftDown && !rightHeld && !menuOpen);
            bool moved=pointerMoved || (gotCursor && (lastMouseX != p.X || lastMouseY != p.Y));
            pointerMoved=false;
            if (moved && !leftDown && !rightHeld && Br.AllowMotion(p.X,p.Y,lastMouseX,lastMouseY,Br.Stage.Active?GetDpiScale():1))
            {
                Br.Post(new MouseEvt { Msg=0x200, X=p.X, Y=p.Y });
            }
            gotCursor = true; lastMouseX = p.X; lastMouseY = p.Y;
        }

        Br.LocalMouseHeld=leftDown || rightHeld;
        Br.Frame(dt);
        UpdateQuick(lastMouseX,lastMouseY);
        RenderNow(false);

        bool interactive = Fading || dragging || Br.Desk.Landing || Br.Acting || Br.Typing || resizing || (intervals!=null && intervals.Count<300);
        int targetMs = (interactive || Br.Busy) ? ActiveIntervalMs() : (Br.Desk.S > 0.7 ? 220 : 67);
        // Quiet listening pose only needs 30 FPS; interaction keeps the user's FPS.
        if(!interactive && Br.MusicPoseOnly)targetMs=Math.Max(targetMs,33);
        if(Br.Stage.Active && !Br.Stage.Transition && !resizing && !dragging && !Fading)targetMs=Math.Max(targetMs,33);
        SetFrameInterval(targetMs);
    }

    string lastGifKey;
    int lastGifFrame=-1,lastGifX,lastGifY,lastGifW,lastGifH;
    byte lastGifAlpha;
    bool lastGifMirror;
    public void RenderNow(){RenderNow(true);}
    void RenderNow(bool force)
    {
        Graphics g=surface.Canvas;
        if (g == null || Handle == IntPtr.Zero) return;
        byte alpha = (byte)Math.Round(Math.Max(0.4, Math.Min(1.0, St.Opacity)) * 255);
        bool meterOn = quickVisible && St.Quick && Br.RubSeconds > .08;
        bool steadyGif = !dragging && !resizing && !Fading && Br.Stage.Active && !Br.Stage.Transition
            && !Br.V.HasBubble && Br.PomoMode == 0 && !meterOn;
        int gifFrame = steadyGif ? Br.Stage.FrameAt(Br.T) : -1;
        if (!force && steadyGif && gifFrame >= 0
            && Br.Stage.Name == lastGifKey && gifFrame == lastGifFrame
            && winX == lastGifX && winY == lastGifY && winW == lastGifW && winH == lastGifH
            && alpha == lastGifAlpha && St.Mirror == lastGifMirror)
            return;
        {
            g.Clear(Color.Transparent);
            float sx = (float)winW / Character.W;
            float sy = (float)winH / Character.H;
            GraphicsState st = g.Save();
            g.ScaleTransform(sx, sy);
            if(dragging || !Br.Stage.Draw(g,Br.T,St.Mirror))Br.Desk.Render(g, Br.V, St.Mirror);
            else Br.V.DrawOverlay(g,Br.PomoMode,Br.PomoRemain,Br.PomoTotal);
            if(!dragging)Br.Stage.Cover(g,Br.T);
            if(meterOn)QuickBar.Meter(g,Br.RubSeconds,winW,(float)GetDpiScale());
            g.Restore(st);

            if (resizing)
            {
                string pct = Math.Round(scale * 100) + "%";
                float bw = 54, bh = 22, bx = (winW - bw) / 2f, by = 6;
                using (GraphicsPath gp = Geo.RoundedRect(bx, by, bw, bh, 6))
                {
                    g.FillPath(pctBg, gp);
                    g.DrawString(pct, pctFont, Brushes.White, new RectangleF(bx, by, bw, bh), centerFmt);
                }
            }
        }
        g.Flush();
        surface.Present(Handle, winX, winY, alpha);
        if (steadyGif && gifFrame >= 0) {
            lastGifKey = Br.Stage.Name; lastGifFrame = gifFrame;
            lastGifX = winX; lastGifY = winY; lastGifW = winW; lastGifH = winH;
            lastGifAlpha = alpha; lastGifMirror = St.Mirror;
        } else {
            lastGifKey = null; lastGifFrame = -1;
        }
    }

    // ---------------------------------------------------------------- low-level hooks
#if MACOS
    [DllImport("XiaoBaHost")] static extern uint GetDoubleClickTime();
#else
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint modifiers,uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
    [DllImport("user32.dll")] static extern uint GetDoubleClickTime();
#endif
    bool hotkey,pendingClick;
    PointF clickPoint;
    void SingleClick(){
        pendingClick=false;Native.KillTimer(Handle,(IntPtr)6);
        Br.Pet(clickPoint.X,clickPoint.Y);Wake();
    }
    void RandomCard(){
        pendingClick=false;Native.KillTimer(Handle,(IntPtr)6);
        if(!Visible)ShowPet();
        Br.Post(new Action(Br.DrawCard));Wake();
    }
#if !MACOS
    void InstallHooks()
    {
        keepK = KeyboardProc; keepM = MouseProc;
        IntPtr hmod = Native.GetModuleHandle(null);
        hookK = Native.SetWindowsHookEx(13, keepK, hmod, 0);
        hookM = Native.SetWindowsHookEx(14, keepM, hmod, 0);
    }

    IntPtr KeyboardProc(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && lParam != IntPtr.Zero)
        {
            int msg = unchecked((int)wParam.ToInt64());
            if (msg == 0x100 || msg == 0x104 || msg == 0x101 || msg == 0x105)
            {
                int vk = Marshal.ReadInt32(lParam, 0), scan = Marshal.ReadInt32(lParam, 4), flags = Marshal.ReadInt32(lParam, 8);
                if (vk == 0x48 && (Native.GetKeyState(Native.VK_CONTROL) & 0x8000) != 0 && (Native.GetKeyState(Native.VK_MENU) & 0x8000) != 0)
                {
                    if (msg == 0x100 || msg == 0x104) Native.PostMessage(Handle, Native.WM_APP_TOGGLE_CT, IntPtr.Zero, IntPtr.Zero);
                    return (IntPtr)1;
                }
                if (Visible)
                {
                    Br.Post(new KeyEvt { Vk = vk, Scan = scan, Flags = flags, Down = msg == 0x100 || msg == 0x104 });
                    Wake();
                }
            }
        }
        return Native.CallNextHookEx(hookK, nCode, wParam, lParam);
    }

    IntPtr MouseProc(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && lParam != IntPtr.Zero && Visible)
        {
            int msg = unchecked((int)wParam.ToInt64());
            if (msg == Native.WM_MOUSEMOVE)
            {
                // Coalesce motion to one update per frame, including a quick out-and-back.
                if (!pointerMoved) { pointerMoved=true; Wake(); }
            }
            else if (msg == 0x201 || msg == 0x202 || msg == 0x204 || msg == 0x205 || msg == 0x207 || msg == 0x208 || msg == 0x20a)
            {
                int x = Marshal.ReadInt32(lParam, 0);
                int y = Marshal.ReadInt32(lParam, 4);
                if(QuickHit(x,y)>=0 && (msg==0x201 || msg==0x204 || msg==0x207))return Native.CallNextHookEx(hookM,nCode,wParam,lParam);
                    int delta = msg == 0x20a ? (Marshal.ReadInt32(lParam, 8) >> 16) : 0;
                Br.Post(new MouseEvt { Msg = msg, X = x, Y = y, Delta = delta });
                Wake();
            }
        }
        return Native.CallNextHookEx(hookM, nCode, wParam, lParam);
    }

    // ---------------------------------------------------------------- gestures
#endif
    void BeginResize()
    {
        Native.KillTimer(Handle, (IntPtr)ID_HOLD);
        if (!rightHeld || (Native.GetKeyState(Native.VK_RBUTTON) & 0x8000) == 0) return;
        resizing = true;
        Native.SetCursor(curSizeNS);
        Native.POINT p; Native.GetCursorPos(out p);
        ResizeTo(p.Y);
    }

    void ResizeTo(int curY)
    {
        if (changed || Math.Abs(startMouseY - curY) >= 3 * startDpi)
        {
            double target = Bound(startScale + (startMouseY - curY) / (390.0 * startDpi));
            if (Math.Abs(target - scale) > 1e-6)
            {
                changed = true;
                UpdatePixelSize(target, false);
                winX = anchorMidX - winW / 2; winY = anchorBottom - winH;
                ClampOnScreen();
            }
        }
        RenderNow();
    }

    void FinishRight()
    {
        if (!rightHeld) return;
        Native.KillTimer(Handle, (IntPtr)ID_HOLD);
        rightHeld = resizing = false;
        Native.SetCursor(curArrow);
        Native.ReleaseCapture();
        if (changed)
        {
            UpdatePixelSize(scale, true);
            St.Scale = scale; ClampOnScreen(); St.Save();
            RenderNow();
        }
        changed = false;
    }

#if !MACOS
    // ---------------------------------------------------------------- native tray icon
    void AddTrayIcon()
    {
        if (trayAdded || Handle == IntPtr.Zero) return;
        if (trayIcon == IntPtr.Zero) trayIcon = LoadTrayIcon();
        var nid = new Native.NOTIFYICONDATA
        {
            cbSize = (uint)Marshal.SizeOf(typeof(Native.NOTIFYICONDATA)),
            hWnd = Handle,
            uID = 1,
            uFlags = Native.NIF_MESSAGE | Native.NIF_ICON | Native.NIF_TIP,
            uCallbackMessage = Native.WM_APP_TRAY,
            hIcon = trayIcon,
            szTip = "小八桌宠 GIF版 v1.0.1（长按右键上下拖缩放）"
        };
        trayAdded = Native.Shell_NotifyIcon(Native.NIM_ADD, ref nid);
    }

    void RemoveTrayIcon()
    {
        if (!trayAdded) return;
        var nid = new Native.NOTIFYICONDATA { cbSize = (uint)Marshal.SizeOf(typeof(Native.NOTIFYICONDATA)), hWnd = Handle, uID = 1 };
        Native.Shell_NotifyIcon(Native.NIM_DELETE, ref nid);
        trayAdded = false;
    }

    static IntPtr LoadTrayIcon()
    {
        try
        {
            byte[] png = Convert.FromBase64String(IconData.Png);
            using (var ms = new MemoryStream(png))
            using (var bmp = new Bitmap(ms)) return bmp.GetHicon();
        }
        catch (Exception) { return IntPtr.Zero; }
    }

#endif
    // ---------------------------------------------------------------- on-demand native popup menu
    static void AddItem(IntPtr m, uint id, string text, bool chk, bool disabled)
    {
        uint f = Native.MF_STRING | (chk ? Native.MF_CHECKED : 0) | (disabled ? (Native.MF_GRAYED | Native.MF_DISABLED) : 0);
        if(!Native.AppendMenu(m, f, (UIntPtr)id, text))throw new InvalidOperationException("菜单项创建失败");
    }
    readonly HashSet<IntPtr> unattached=new HashSet<IntPtr>();
    IntPtr NewPopup(){
        IntPtr h=Native.CreatePopupMenu();
        if(h==IntPtr.Zero)throw new InvalidOperationException("菜单创建失败");
        unattached.Add(h);
        return h;
    }
    internal static UIntPtr MenuHandle(IntPtr sub){
        return IntPtr.Size==4?new UIntPtr(unchecked((uint)sub.ToInt32())):new UIntPtr(unchecked((ulong)sub.ToInt64()));
    }
    void AddSub(IntPtr m, IntPtr sub, string text)
    {
        if(!Native.AppendMenu(m,Native.MF_POPUP,MenuHandle(sub),text))throw new InvalidOperationException("子菜单挂载失败");
        unattached.Remove(sub);
    }
    static void AddSep(IntPtr m) { if(!Native.AppendMenu(m, Native.MF_SEPARATOR, UIntPtr.Zero, null))throw new InvalidOperationException("菜单分隔符创建失败"); }

    void ShowContextMenu()
    {
        if (menuOpen) return;
        menuOpen = true;
        HideQuick();
        try
        {
            IntPtr root = NewPopup();
            IntPtr mFace = NewPopup();
            IntPtr mPomo = NewPopup();
            IntPtr mLook = NewPopup();
            IntPtr mShape = NewPopup();
            IntPtr mAngle = NewPopup();
            IntPtr mTheme = NewPopup();
            IntPtr mAcc = NewPopup();
            IntPtr mOp = NewPopup();
            IntPtr mComp = NewPopup();
            IntPtr mBubble = NewPopup();
            IntPtr mFps = NewPopup();
            IntPtr mStats = NewPopup();
            AddItem(root, CMD_SHOW, Visible ? "隐藏小八" : "显示小八", false, false);
            AddItem(root, CMD_TOP, "始终保持在最上方 (置顶)", St.TopMost, false);
            AddItem(root, CMD_THROUGH, "鼠标穿透 (Ctrl+Alt+H)", ClickThrough, false);
            AddItem(root, CMD_FS, "全屏游戏/视频自动隐身", St.AutoHideFs, false);
            AddSep(root);

            AddItem(mFace,950,hotkey?"随机逗逗    Ctrl+Alt+P":"随机逗逗    中键（热键占用）",false,false);
            AddSep(mFace);
            if(Br.MusicAvailable)AddItem(root,951,"点播一次听歌彩蛋",false,false);
            string[] actLabels = { "摸摸头", "想想或看书", "偷偷吐舌", "开心打气", "拍张照", "微笑或奔跑", "委屈泪眼", "打哈欠", "伸个大懒腰", "端热茶歇会儿", "干饭时间！" };
            for (int i = 0; i < Brain.Names.Length && i < actLabels.Length; i++)
            {
                if (Brain.Names[i] == "stretch") AddSep(mFace);
                AddItem(mFace, CMD_ACT_BASE + (uint)i, actLabels[i], false, false);
            }
            AddSub(root, mFace, "逗逗小八");
            AddItem(root,952,"悬浮快捷栏与蹭头进度",St.Quick,false);

            if (Br.PomoMode != 0)
            {
                int sec = Math.Max(0, (int)Math.Ceiling(Br.PomoRemain));
                string tag = Br.PomoMode == 1 ? "专注" : "休息";
                AddItem(mPomo, CMD_POMO_STOP, "停止番茄钟 (" + tag + "剩余 " + (sec / 60).ToString("D2") + ":" + (sec % 60).ToString("D2") + ")", true, false);
            }
            else
            {
                AddItem(mPomo, CMD_POMO_25, "开始番茄钟 (25分钟专注 / 5分钟休息)", false, false);
                AddItem(mPomo, CMD_POMO_45, "开始长专注 (45分钟专注 / 10分钟休息)", false, false);
            }
            AddItem(mPomo, CMD_BREAK_TOGGLE, "45分钟久坐提醒 (伸懒腰+热茶/拉面)", St.BreakRemind, false);
            AddSep(mPomo);
            AddItem(mPomo, CMD_BREAK_PREVIEW, "立刻预览休息提醒", false, false);
            AddSub(root, mPomo, "番茄钟与休息");

            AddItem(mShape, CMD_SHAPE_OVAL, "椭圆桌", !St.Square, false);
            AddItem(mShape, CMD_SHAPE_SQ, "圆角桌", St.Square, false);
            AddSub(mLook, mShape, "桌型");

            AddItem(mAngle, CMD_ANG_NORMAL, "微侧身", !St.Side, false);
            AddItem(mAngle, CMD_ANG_SIDE, "侧身", St.Side, false);
            AddSub(mLook, mAngle, "坐姿");

            AddItem(mLook, CMD_MIRROR, "水平镜像翻转", St.Mirror, false);

            string[] themes = { "经典蓝白", "樱花粉桌", "奶黄布丁" };
            for (int i = 0; i < themes.Length; i++) AddItem(mTheme, CMD_THEME_BASE + (uint)i, themes[i], St.Theme == i, false);
            AddSub(mLook, mTheme, "桌面主题");

            string[] accs = { "无（纯净经典）", "双爪捧复古相机", "蓝色带刺讨伐棒", "小八蓝针织围巾", "空闲时戴耳机听歌" };
            for (int i = 0; i < accs.Length; i++) AddItem(mAcc, CMD_ACC_BASE + (uint)i, accs[i], St.Accessory == i, false);
            AddSub(mLook, mAcc, "随身配饰");

            AddItem(mLook, CMD_NIGHT, "睡衣与台灯常开（关时自动 22:00–05:30）", St.NightCompanion, false);

            for (int i = 0; i < OpVals.Length; i++) AddItem(mOp, CMD_OP_BASE + (uint)i, ((int)(OpVals[i] * 100)) + "%", Math.Abs(St.Opacity - OpVals[i]) < 0.03, false);
            AddSub(mLook, mOp, "窗口透明度");
            AddSub(root, mLook, "外观与配饰");

            AddItem(mComp, CMD_AUDIO, "检测到音乐时抱手机听歌", St.Audio, false);
            string[] bubbles = { "关闭", "中日混合（推荐）", "纯中文" };
            for (int i = 0; i < bubbles.Length; i++) AddItem(mBubble, CMD_BUBBLE_BASE + (uint)i, bubbles[i], St.BubbleMode == i, false);
            AddItem(mComp,CMD_MOUSE_RETURN,"听歌时移动鼠标也回桌",St.MouseReturns,false);
            AddItem(mComp,CMD_IDLE_ACTIONS,"闲置约 1 分钟随机动作",St.IdleActions,false);
            AddSub(mComp, mBubble, "气泡提示");
            for (int i = 0; i < FpsVals.Length; i++) AddItem(mFps, CMD_FPS_BASE + (uint)i, FpsVals[i] + " FPS", St.Fps == FpsVals[i], false);
            AddSub(mComp, mFps, "帧率上限");
            AddSub(root, mComp, "陪伴与性能");

            AddItem(mStats, 0, "今日敲击 " + Br.TodayKeys + " 次 · 点击 " + Br.TodayClicks + " 次", false, true);
            AddItem(mStats, 0, "累计敲击 " + Br.TotalKeys + " 次（不记录任何按键内容）", false, true);
            AddSep(mStats);
            AddItem(mStats, CMD_STAT_RESET, "重置今日统计", false, false);
            AddSub(root, mStats, "今日统计");

            AddSep(root);
            AddItem(root, CMD_AUTO, "开机自启", St.AutoStart, false);
#if MACOS
            AddItem(root, CMD_ADMIN, "打开输入监控权限设置", false, false);
#else
            AddItem(root, CMD_ADMIN, "以管理员身份重启", false, false);
#endif
            AddItem(root, CMD_QUIT, "退出", false, false);

            Native.POINT pt; Native.GetCursorPos(out pt);
            Native.SetForegroundWindow(Handle);
            uint cmd = Native.TrackPopupMenuEx(root, Native.TPM_RETURNCMD | Native.TPM_RIGHTBUTTON | Native.TPM_NONOTIFY, pt.X, pt.Y, Handle, IntPtr.Zero);
            Native.PostMessage(Handle, Native.WM_NULL, IntPtr.Zero, IntPtr.Zero);
            if (cmd != 0) HandleMenuCmd(cmd);
        }
        catch(Exception ex){
            // A failed popup must never unwind through the native WndProc callback.
            try { File.WriteAllText(Path.Combine(Path.GetTempPath(),"xiaoba_menu_error.txt"),ex.ToString()); }
            catch(Exception) { }
        }
        finally
        {
            foreach(var h in unattached)Native.DestroyMenu(h);
            unattached.Clear();
            menuOpen = false;
            EnsureTopMost(true);
        }
    }

    void HandleMenuCmd(uint cmd)
    {
        if(cmd==952){St.Quick=!St.Quick;HideQuick();St.Save();Wake();}
        else if(cmd==950)RandomCard();
        else if(cmd==951){Br.Post(new Action(Br.SwitchSong));Wake();}
        else if (cmd == CMD_SHOW) { if (Visible) HidePet(); else ShowPet(); }
        else if (cmd == CMD_TOP) { SetTopMost(!St.TopMost); St.Save(); }
        else if (cmd == CMD_THROUGH) SetClickThrough(!ClickThrough);
        else if (cmd == CMD_FS) { St.AutoHideFs = !St.AutoHideFs; St.Save(); }
        else if (cmd >= CMD_ACT_BASE && cmd < CMD_ACT_BASE + Brain.Names.Length)
        {
            ShowPet();
            Br.Tease(Brain.Names[cmd - CMD_ACT_BASE]);
            Wake();
        }
        else if (cmd == CMD_POMO_25) { ShowPet(); St.PomoFocusMin = 25; Br.StartPomodoro(25, 5); St.Save(); Wake(); }
        else if (cmd == CMD_POMO_45) { ShowPet(); St.PomoFocusMin = 45; Br.StartPomodoro(45, 10); St.Save(); Wake(); }
        else if (cmd == CMD_POMO_STOP) { Br.StopPomodoro(); Wake(); RenderNow(); }
        else if (cmd == CMD_BREAK_TOGGLE) { St.BreakRemind = Br.BreakRemind = !St.BreakRemind; St.Save(); }
        else if (cmd == CMD_BREAK_PREVIEW) { ShowPet(); Br.TriggerBreakRoutine(); Wake(); }
        else if (cmd == CMD_SHAPE_OVAL || cmd == CMD_SHAPE_SQ) { St.Square = Br.Desk.Square = (cmd == CMD_SHAPE_SQ); St.Save(); RenderNow(); }
        else if (cmd == CMD_ANG_NORMAL || cmd == CMD_ANG_SIDE) { St.Side = Br.Desk.Side = (cmd == CMD_ANG_SIDE); St.Save(); RenderNow(); }
        else if (cmd == CMD_MIRROR) { St.Mirror = !St.Mirror; St.Save(); RenderNow(); }
        else if (cmd == CMD_NIGHT) { St.NightCompanion = !St.NightCompanion; SyncStatsToSettings(); ApplySettingsToBrain(); St.Save(); RenderNow(); }
        else if (cmd >= CMD_THEME_BASE && cmd < CMD_THEME_BASE + 3) { St.Theme = Br.Desk.Theme = (int)(cmd - CMD_THEME_BASE); St.Save(); RenderNow(); }
        else if (cmd >= CMD_ACC_BASE && cmd < CMD_ACC_BASE + 5) { St.Accessory = Br.Desk.Accessory = (int)(cmd - CMD_ACC_BASE); St.Save(); RenderNow(); }
        else if (cmd >= CMD_OP_BASE && cmd < CMD_OP_BASE + 4) { St.Opacity = OpVals[cmd - CMD_OP_BASE]; St.Save(); RenderNow(); }
        else if (cmd == CMD_MOUSE_RETURN) { Br.MouseReturns=St.MouseReturns=!St.MouseReturns; St.Save(); Wake(); }
        else if (cmd == CMD_IDLE_ACTIONS) { Br.IdleActions=St.IdleActions=!St.IdleActions; St.Save(); Wake(); }
        else if (cmd == CMD_AUDIO) { St.Audio = Br.AudioEnabled = !St.Audio; SyncStatsToSettings(); ApplySettingsToBrain(); St.Save(); }
        else if (cmd >= CMD_BUBBLE_BASE && cmd < CMD_BUBBLE_BASE + 3) { St.BubbleMode = Br.BubbleMode = (int)(cmd - CMD_BUBBLE_BASE); St.Save(); }
        else if (cmd >= CMD_FPS_BASE && cmd < CMD_FPS_BASE + 3) { St.Fps = FpsVals[cmd - CMD_FPS_BASE]; St.Save(); Wake(); }
        else if (cmd == CMD_STAT_RESET) { Br.TodayKeys = 0; Br.TodayClicks = 0; SyncStatsToSettings(); St.Save(); }
#if MACOS
        else if (cmd == CMD_AUTO) { St.AutoStart = Native.Login(St.AutoStart ? 0 : 1); St.Save(); }
#else
        else if (cmd == CMD_AUTO) { St.AutoStart = !St.AutoStart; App.SetAutoStart(St.AutoStart); St.Save(); }
#endif
#if MACOS
        else if (cmd == CMD_ADMIN) Native.Permissions();
#else
        else if (cmd == CMD_ADMIN)
        {
            try { Process.Start(new ProcessStartInfo(App.ExePath) { Verb = "runas", UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(App.ExePath) }); Native.DestroyWindow(Handle); }
            catch (Exception) { }
        }
#endif
        else if (cmd == CMD_QUIT) Native.DestroyWindow(Handle);
    }

    public void Dispose()
    {
        stopping=true;
        pacingChanged.Set();
        if(pacer!=null)pacer.Join();
        pacingChanged.Dispose();
        SetHiRes(false);
        if (Handle != IntPtr.Zero)
        {
            for (int id = 1; id <= 6; id++) Native.KillTimer(Handle, (IntPtr)id);
        }
#if !MACOS
        RemoveTrayIcon();
        if (trayIcon != IntPtr.Zero) { Native.DestroyIcon(trayIcon); trayIcon = IntPtr.Zero; }
        if (hookK != IntPtr.Zero) { Native.UnhookWindowsHookEx(hookK); hookK = IntPtr.Zero; }
        if (hookM != IntPtr.Zero) { Native.UnhookWindowsHookEx(hookM); hookM = IntPtr.Zero; }
#endif
        if (audio != null) { audio.Dispose(); audio = null; }
#if !MACOS
        if(hotkey)UnregisterHotKey(Handle,71);
#endif
        quickSurface.Dispose();
        Br.Stage.Dispose();GifClip.Trim(true);
        Br.Desk.Dispose();
        surface.Dispose();
        SyncStatsToSettings();
#if !MACOS
        if (Handle != IntPtr.Zero) { Native.DestroyWindow(Handle); Handle = IntPtr.Zero; }
#endif
    }
}

#if !MACOS
static class App
{
    public static string ExePath = System.Reflection.Assembly.GetEntryAssembly().Location;

    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            try { Native.SetProcessDpiAwarenessContext((IntPtr)(-4)); } catch (Exception) { }
            if (args.Length >= 1 && Tools.IsToolMode(args[0])) return Tools.Run(args);

            bool created;
            using (var mutex = new Mutex(true, "XiaoBaPet_SingleInstance_v1", out created))
            {
                if (!created)
                {
                    IntPtr h = Native.FindWindow(null, "XiaoBaPet");
                    if (h != IntPtr.Zero) Native.ShowWindow(h, Native.SW_SHOW);
                    return 0;
                }
                Settings st = Settings.Load();
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                    st.AutoStart = key != null && String.Equals((key.GetValue("XiaoBaPet") as string ?? "").Trim('"'), ExePath, StringComparison.OrdinalIgnoreCase);

                var br = new Brain();
                using (var win = new PetWindow(br, st))
                {
                    win.RunLoop();
                    win.SyncStatsToSettings();
                }
                st.Save();
            }
            return 0;
        }
        catch (Exception ex)
        {
            try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "xiaoba_fatal.txt"), ex.ToString()); } catch (Exception) { }
            return 1;
        }
    }

    public static void SetAutoStart(bool on)
    {
        try
        {
            using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
            {
                if (on) key.SetValue("XiaoBaPet", "\"" + ExePath + "\"");
                else key.DeleteValue("XiaoBaPet", false);
            }
        }
        catch (Exception) { }
    }
}


#endif
