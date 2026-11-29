#nullable disable
using System;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class FloatingWindow
{
    [MirrorVerified("Release IL")]
    public FloatingWindow()
    {
        base.WindowStyle = (WindowStyle)3;
        base.ShowInTaskbar = false;
    }

    [MirrorVerified("Release IL")]
    private DockSite m_DockSite;

    [MirrorVerified("Release IL")]
    public DockSite DockSite { get => m_DockSite; internal set => m_DockSite = value; }

    private Point m_MouseDownPoint;

    private bool m_WindowMove;

    private bool _SourceInitialized;

    private bool _CanClose;

    internal bool CanClose
    {
        get
        {
            return _CanClose;
        }
        set
        {
            if (_CanClose != value)
            {
                _CanClose = value;
                if (_SourceInitialized)
                {
                    UpdateCanClose();
                }
            }
        }
    }

    [MirrorVerified("Release IL")]
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        WindowInteropHelper interopHelper = new WindowInteropHelper(this);
        HwndSource.FromHwnd(interopHelper.Handle).AddHook(WindowMessageHandler);
        _SourceInitialized = true;
        UpdateCanClose();
        RemoveMinimizeMaximizeRestoreOptions();
    }

    private nint WindowMessageHandler(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        nint result = IntPtr.Zero;
        if (msg == 163)
        {
            result = WmNcLButtonDblClick(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 274)
        {
            result = WmSysCommand(hwnd, msg, wParam, lParam, ref handled);
        }
        return result;
    }

    private nint WmSysCommand(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        if (wParam == 61536)
        {
            int highWord = WinApi.HIWORD(lParam);
            if (Content is DockWindowGroup { SelectedDockWindow: not null } dockWindowGroup)
            {
                eEventActionSource actionSource = eEventActionSource.Mouse;
                if (highWord == 0 || highWord == -1)
                {
                    actionSource = eEventActionSource.Keyboard;
                }
                dockWindowGroup.SelectedDockWindow.Close(actionSource);
                handled = true;
            }
        }
        else if (wParam == 61458)
        {
            int highWord2 = WinApi.HIWORD(lParam);
            if (Content is DockWindowGroup { SelectedDockWindow: not null } || Content is SplitPanel)
            {
                eEventActionSource moveSource = eEventActionSource.Mouse;
                if (highWord2 == 0 || highWord2 == -1)
                {
                    moveSource = eEventActionSource.Keyboard;
                }
                if (moveSource == eEventActionSource.Mouse)
                {
                    m_WindowMove = true;
                    CaptureMouse();
                    handled = true;
                }
            }
        }
        return IntPtr.Zero;
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        m_MouseDownPoint = default;
        m_WindowMove = false;
        base.OnLostMouseCapture(e);
    }

    protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
    {
        if (m_WindowMove)
        {
            if (Mouse.Captured == this)
            {
                ReleaseMouseCapture();
            }
            else
            {
                m_WindowMove = false;
            }
        }
        base.OnPreviewMouseUp(e);
    }

    protected override void OnPreviewMouseMove(MouseEventArgs e)
    {
        if (Mouse.Captured == this && m_WindowMove)
        {
            if (LayoutHelpers.IsEmpty(m_MouseDownPoint))
            {
                m_MouseDownPoint = e.GetPosition(this);
            }
            else
            {
                Point position = e.GetPosition(this);
                if (Math.Abs(position.X - m_MouseDownPoint.X) > 0.0 || Math.Abs(position.Y - m_MouseDownPoint.Y) > 0.0)
                {
                    ReleaseMouseCapture();
                    DockWindowGroup dockWindowGroup = null;
                    if (Content is DockWindowGroup)
                    {
                        dockWindowGroup = Content as DockWindowGroup;
                    }
                    else if (Content is SplitPanel)
                    {
                        foreach (UIElement child in (Content as SplitPanel).Children)
                        {
                            if (child.Visibility == Visibility.Visible && child is DockWindowGroup)
                            {
                                dockWindowGroup = child as DockWindowGroup;
                                break;
                            }
                        }
                    }
                    m_DockSite.StartDockWindowDrag(dockWindowGroup, dragSelectedTabOnly: false, eEventActionSource.Mouse);
                }
            }
        }
        base.OnPreviewMouseMove(e);
    }

    private nint WmNcLButtonDblClick(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        handled = true;
        if (!m_DockSite.IsDockingInProgress)
        {
            m_DockSite.RestoreLastDockPosition(Content as DockWindowGroup, focusSelectedDockWindow: true);
        }
        return IntPtr.Zero;
    }

    protected override void OnClosed(EventArgs e)
    {
        if (m_DockSite != null)
        {
            m_DockSite.FloatingWindowClosed(this);
        }
        base.OnClosed(e);
    }

    [MirrorVerified("Release IL")]
    private void UpdateCanClose()
    {
        WindowInteropHelper interopHelper = new WindowInteropHelper(this);
        nint handle = interopHelper.Handle;
        if (handle == IntPtr.Zero)
        {
            return;
        }

        nint systemMenu = WinApi.GetSystemMenu(handle, bRevert: false);
        uint enableFlag = 0u;
        if (_CanClose)
        {
            enableFlag = 0u;
        }
        else
        {
            enableFlag = 1u;
        }

        WinApi.EnableMenuItem(systemMenu, 61536u, enableFlag);
    }

    private void RemoveMinimizeMaximizeRestoreOptions()
    {
        nint handle = new WindowInteropHelper(this).Handle;
        if (handle != IntPtr.Zero)
        {
            nint systemMenu = WinApi.GetSystemMenu(handle, bRevert: false);
            if (systemMenu != IntPtr.Zero)
            {
                WinApi.DeleteMenu(systemMenu, 61472u, 0u);
                WinApi.DeleteMenu(systemMenu, 61488u, 0u);
                WinApi.DeleteMenu(systemMenu, 61728u, 0u);
            }
        }
    }
}
