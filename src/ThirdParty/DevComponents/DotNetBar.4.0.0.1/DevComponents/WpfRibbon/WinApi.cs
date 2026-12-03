#nullable disable
using System.Runtime.InteropServices;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class WinApi
{
    [MirrorVerified("Release IL")]
    public static int LOWORD(int n) => (short)(n & 65535);

    [MirrorVerified("Release IL")]
    public static int HIWORD(int n) => (short)(n >> 16 & 65535);

    [MirrorVerified("Release IL")]
    public static int LOWORD(nint n) => LOWORD((int)(long)n);

    [MirrorVerified("Release IL")]
    public static int HIWORD(nint n) => HIWORD((int)(long)n);

    [MirrorVerified("Release IL")]
    public WinApi() { }

    internal static bool KeyValidated;

    public static bool IsGlassEnabled
    {
        get
        {
            if (Environment.OSVersion.Version.Major < 6)
            {
                return false;
            }

            return DwmIsCompositionEnabled();
        }
    }

    [DllImport("user32")]
    public static extern int SendMessage(nint hWnd, int Msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    public static extern int TrackPopupMenu(nint hMenu, uint uFlags, int x, int y, int nReserved, nint hWnd, nint prcRect);

    [DllImport("user32.dll")]
    public static extern nint GetSystemMenu(nint hWnd, bool bRevert);

    [DllImport("user32")]
    public static extern bool PostMessage(nint hWnd, int Msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    public static extern int SetWindowRgn(nint hWnd, nint hRgn, bool bRedraw);

    [DllImport("gdi32.dll")]
    public static extern nint CreateRoundRectRgn(int x1, int y1, int x2, int y2, int cx, int cy);

    [DllImport("gdi32.dll")]
    public static extern nint CreateRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);

    [DllImport("gdi32.dll")]
    public static extern int CombineRgn(nint hrgnDest, nint hrgnSrc1, nint hrgnSrc2, int fnCombineMode);

    [DllImport("user32")]
    public static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);

    [DllImport("user32")]
    public static extern int GetWindowLong(nint hWnd, int nIndex);

    [DllImport("user32")]
    public static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

    [DllImport("user32")]
    public static extern bool GetMonitorInfo(nint hMonitor, MONITORINFO lpmi);

    [DllImport("User32")]
    public static extern nint MonitorFromWindow(nint handle, int flags);

    [DllImport("dwmapi.dll")]
    public static extern int DwmDefWindowProc(nint hwnd, int msg, nint wParam, nint lParam, out nint plResult);

    [DllImport("user32")]
    public static extern bool GetWindowRect(nint hWnd, ref RECT r);

    [DllImport("gdi32.dll")]
    public static extern bool DeleteObject(nint hObject);

    [DllImport("dwmapi.dll", PreserveSig = false)]
    private static extern bool DwmIsCompositionEnabled();

    [DllImport("dwmapi.dll")]
    private static extern int DwmExtendFrameIntoClientArea(nint hWnd, ref MARGINS pMargins);

    public static void ExtendGlass(nint handle, int glassHeight)
    {
        MARGINS pMargins = default;
        pMargins.cxLeftWidth = 0;
        pMargins.cxRightWidth = 0;
        pMargins.cyTopHeight = glassHeight;
        pMargins.cyBottomHeight = 0;
        DwmExtendFrameIntoClientArea(handle, ref pMargins);
    }

    internal static void ValidateLicenseKey(string p)
    {
        if (p == "DAD80300DA22")
        {
            KeyValidated = true;
        }
        else
        {
            KeyValidated = false;
        }
    }

    public partial struct MARGINS
    {
        public int cxLeftWidth;

        public int cxRightWidth;

        public int cyTopHeight;

        public int cyBottomHeight;
    }

    public partial struct WINDOWPOS
    {
        public nint hwnd;

        public nint hwndInsertAfter;

        public int x;

        public int y;

        public int cx;

        public int cy;

        public int flags;
    }

    public partial struct NCCALCSIZE_PARAMS
    {
        public RECT rgrc0;

        public RECT rgrc1;

        public RECT rgrc2;

        public nint lppos;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public partial class MONITORINFO
    {
        [MirrorVerified("Release IL")]
        public MONITORINFO() { }

        public int cbSize = Marshal.SizeOf(typeof(MONITORINFO));

        public RECT rcMonitor;

        public RECT rcWork;

        public int dwFlags;
    }

    public partial struct MINMAXINFO
    {
        public POINT ptReserved;

        public POINT ptMaxSize;

        public POINT ptMaxPosition;

        public POINT ptMinTrackSize;

        public POINT ptMaxTrackSize;
    }

    partial struct RECT
    {
        [MirrorVerified("Release IL")]
        public int Left;

        [MirrorVerified("Release IL")]
        public int Top;

        [MirrorVerified("Release IL")]
        public int Right;

        [MirrorVerified("Release IL")]
        public int Bottom;

        [MirrorVerified("Release IL")]
        public RECT(int left_, int top_, int right_, int bottom_)
        {
            Left = left_;
            Top = top_;
            Right = right_;
            Bottom = bottom_;
        }

        public RECT(Rect r)
        {
            Left = (int)Math.Ceiling(r.Left);
            Top = (int)Math.Ceiling(r.Top);
            Right = (int)Math.Ceiling(r.Right);
            Bottom = (int)Math.Ceiling(r.Bottom);
        }

        public static RECT FromRectangle(Rect r) => new RECT((int)Math.Ceiling(r.Left), (int)Math.Ceiling(r.Top), (int)Math.Ceiling(r.Right), (int)Math.Ceiling(r.Bottom));

        public static implicit operator RECT(Rect rect) => new Rect(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);

        public override string ToString() => "Left=" + Left + ", Top=" + Top + ", Right=" + Right + ", Bottom=" + Bottom;

        [MirrorVerified("Release IL")]
        public Rect ToRectangle() => new Rect(Left, Top, Right - Left, Bottom - Top);

        [MirrorVerified("Release IL")]
        public override int GetHashCode() => Left ^ (Top << 13 | Top >> 19) ^ (Width << 26 | Width >> 6) ^ (Height << 7 | Height >> 25);

        [MirrorVerified("Release IL")]
        public static implicit operator Rect(RECT rect) => new Rect(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);

        [MirrorVerified("Release IL")]
        public int Height => Bottom - Top;

        [MirrorVerified("Release IL")]
        public int Width => Right - Left;

        [MirrorVerified("Release IL")]
        public Size Size => new Size(Width, Height);

        [MirrorVerified("Release IL")]
        public Point Location => new Point(Left, Top);
    }

    partial struct POINT
    {
        [MirrorVerified("Release IL")]
        public int x;

        [MirrorVerified("Release IL")]
        public int y;

        [MirrorVerified("Release IL")]
        public POINT(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
