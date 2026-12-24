// Zero-dependency Windows system sensing:
// 1. Fullscreen app / game detector (SHQueryUserNotificationState + foreground window bounds)
// 2. WASAPI default playback peak meter via COM interop (no audio recording, no network)
using System;
using System.Runtime.InteropServices;
using System.Text;

static class FullscreenDetector
{
    [DllImport("shell32.dll")]
    static extern int SHQueryUserNotificationState(out QUERY_USER_NOTIFICATION_STATE pquns);

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    static extern IntPtr GetShellWindow();

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll")]
    static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

    enum QUERY_USER_NOTIFICATION_STATE
    {
        QUNS_NOT_PRESENT = 1,
        QUNS_BUSY = 2,
        QUNS_RUNNING_D3D_FULL_SCREEN = 3,
        QUNS_PRESENTATION_MODE = 4,
        QUNS_ACCEPTS_NOTIFICATIONS = 5,
        QUNS_QUIET_TIME = 6,
        QUNS_APP = 7
    }

    [StructLayout(LayoutKind.Sequential)]
    struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    struct MONITORINFO
    {
        public uint cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    static readonly StringBuilder classBuf = new StringBuilder(128);

    public static bool IsFullscreen(IntPtr ownHwnd)
    {
        try
        {
            QUERY_USER_NOTIFICATION_STATE state;
            if (SHQueryUserNotificationState(out state) == 0)
            {
                if (state == QUERY_USER_NOTIFICATION_STATE.QUNS_RUNNING_D3D_FULL_SCREEN ||
                    state == QUERY_USER_NOTIFICATION_STATE.QUNS_PRESENTATION_MODE)
                {
                    return true;
                }
            }

            IntPtr hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero || hwnd == ownHwnd || hwnd == GetShellWindow()) return false;

            classBuf.Length = 0;
            if (GetClassName(hwnd, classBuf, classBuf.Capacity) > 0)
            {
                string cls = classBuf.ToString();
                if (cls.Equals("Progman", StringComparison.OrdinalIgnoreCase) ||
                    cls.Equals("WorkerW", StringComparison.OrdinalIgnoreCase) ||
                    cls.IndexOf("Shell_TrayWnd", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cls.IndexOf("Shell_SecondaryTrayWnd", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return false;
                }
            }

            RECT appBounds;
            if (!GetWindowRect(hwnd, out appBounds)) return false;

            IntPtr mon = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
            if (mon == IntPtr.Zero) return false;
            MONITORINFO mi = new MONITORINFO();
            mi.cbSize = (uint)Marshal.SizeOf(mi);
            if (!GetMonitorInfo(mon, ref mi)) return false;

            return appBounds.Left <= mi.rcMonitor.Left &&
                   appBounds.Top <= mi.rcMonitor.Top &&
                   appBounds.Right >= mi.rcMonitor.Right &&
                   appBounds.Bottom >= mi.rcMonitor.Bottom;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

sealed class AudioMeter : IDisposable
{
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    class MMDeviceEnumeratorComObject { }

    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceEnumerator
    {
        [PreserveSig]
        int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IntPtr ppDevices);
        [PreserveSig]
        int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
    }

    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDevice
    {
        [PreserveSig]
        int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
    }

    [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioMeterInformation
    {
        [PreserveSig]
        int GetPeakValue(out float pfPeak);
    }

    IMMDeviceEnumerator enumerator;
    IAudioMeterInformation meter;
    int lastBindTick;
    bool disposed;

    void ReleaseMeter()
    {
        if (meter != null)
        {
            try { Marshal.ReleaseComObject(meter); } catch (Exception) { }
            meter = null;
        }
    }

    bool Bind()
    {
        ReleaseMeter();
        try
        {
            if (enumerator == null) enumerator = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
            IMMDevice dev;
            int hr = enumerator.GetDefaultAudioEndpoint(0, 1, out dev); // eRender, eMultimedia
            if (hr != 0 || dev == null) return false;
            try
            {
                object obj;
                Guid iid = typeof(IAudioMeterInformation).GUID;
                hr = dev.Activate(ref iid, 23, IntPtr.Zero, out obj); // CLSCTX_ALL
                if (hr != 0 || obj == null) return false;
                meter = (IAudioMeterInformation)obj;
                lastBindTick = Environment.TickCount;
                return true;
            }
            finally
            {
                try { Marshal.ReleaseComObject(dev); } catch (Exception) { }
            }
        }
        catch (Exception)
        {
            return false;
        }
    }

    public float SamplePeak()
    {
        if (disposed) return 0f;
        int now = Environment.TickCount;
        if (meter == null || unchecked(now - lastBindTick) > 60000)
        {
            if (!Bind()) return 0f;
        }
        try
        {
            float peak;
            int hr = meter.GetPeakValue(out peak);
            if (hr != 0)
            {
                ReleaseMeter();
                return 0f;
            }
            return peak < 0f ? 0f : (peak > 1f ? 1f : peak);
        }
        catch (Exception)
        {
            ReleaseMeter();
            return 0f;
        }
    }

    public void Dispose()
    {
        disposed = true;
        ReleaseMeter();
        if (enumerator != null)
        {
            try { Marshal.ReleaseComObject(enumerator); } catch (Exception) { }
            enumerator = null;
        }
    }
}
