#nullable disable
using System;
using System.Runtime.InteropServices;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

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

    [MirrorVerified("Release IL")]
    [DllImport("user32")]
    public static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);

    [MirrorVerified("Release IL")]
    [DllImport("user32")]
    public static extern int GetWindowLong(nint hWnd, int nIndex);

    [MirrorVerified("Release IL")]
    [DllImport("user32")]
    public static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

    [MirrorVerified("Release IL")]
    [DllImport("user32.dll")]
    public static extern nint GetSystemMenu(nint hWnd, bool bRevert);

    [MirrorVerified("Release IL")]
    [DllImport("user32.dll")]
    public static extern bool EnableMenuItem(nint hMenu, uint uIDEnableItem, uint uEnable);

    [MirrorVerified("Release IL")]
    [DllImport("user32.dll")]
    public static extern bool DeleteMenu(nint hMenu, uint uPosition, uint uFlags);

    [MirrorVerified("Release IL")]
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

    internal const uint MF_BYCOMMAND = 0u;

    internal const uint MF_GRAYED = 1u;

    internal static bool KeyValidated;

    // NESTED NOT FOUND: SetWindowPosParams

    // NESTED NOT FOUND: SysCommands

    // NESTED NOT FOUND: WindowHitTestRegions

    // NESTED NOT FOUND: WindowLongValues

    // NESTED NOT FOUND: WindowStyles

    // NESTED NOT FOUND: WindowsMessages
}
