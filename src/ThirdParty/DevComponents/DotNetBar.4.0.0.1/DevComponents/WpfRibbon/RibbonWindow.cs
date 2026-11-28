#nullable disable
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;
using System.Runtime.InteropServices;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonWindow
{
    [MirrorVerified("Release IL")]
    private bool m_IsGlassEnabled;

    [MirrorVerified("Release IL")]
    public RibbonWindow()
    {
        m_IsGlassEnabled = GetGlassEnabled();
    }

    [MirrorVerified("Release IL")]
    private Thickness GetResizeBorderThickness() => new Thickness(5.0, 5.0, 5.0, 5.0);

    [MirrorVerified("Release IL")]
    private CornerRadius GetResizeCornerRadius() => new CornerRadius(6.0, 6.0, 6.0, 6.0);

    [MirrorVerified("Release IL")]
    private nint WmDwmCompositionChanged(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        m_IsGlassEnabled = GetGlassEnabled();
        UpdateWindowStyle();
        return nint.Zero;
    }

    [MirrorVerified("Release IL")]
    private nint WmEnterSizeMove(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        SizingWindow = true;
        return nint.Zero;
    }

    [MirrorVerified("Release IL")]
    private nint WmExitSizeMove(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        SizingWindow = false;
        UpdateRegion(true);
        return nint.Zero;
    }

    [MirrorVerified("Release IL")]
    private bool GetGlassEnabled() => WinApi.IsGlassEnabled;

    [MirrorVerified("Release IL")]
    private void OnEnableGlassChanged(bool oldValue, bool newValue) => UpdateWindowStyle();

    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size availableSize) => base.MeasureOverride(availableSize);

    [MirrorVerified("Release IL")]
    protected override Size ArrangeOverride(Size arrangeBounds) => base.ArrangeOverride(arrangeBounds);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty EnableGlassProperty;

    [MirrorVerified("Release IL")]
    public bool EnableGlass { get => (bool)base.GetValue(EnableGlassProperty); set => base.SetValue(EnableGlassProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsUsingGlassProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey IsUsingGlassPropertyKey;

    [MirrorVerified("Release IL")]
    public bool IsUsingGlass { get => (bool)base.GetValue(IsUsingGlassProperty); internal set => base.SetValue(IsUsingGlassPropertyKey, value); }

    private Ribbon m_RibbonControl;

    private bool m_SourceInitialized;

    private const string PartWindowBorder = "PART_WindowBorder";

    private const string PartWindowResizeGrip = "WindowResizeGrip";

    private WindowBorder m_Border;

    private bool m_SizingWindow;

    private ResizeGrip m_ResizeGrip;

    internal static double MaximizedGlassTopAdjustment;

    private bool m_CursorIsSet;

    internal static bool SiziningWindowInProgress;

    private WindowState m_PreviousWindowState;

    private bool SizingWindow
    {
        get
        {
            return m_SizingWindow;
        }
        set
        {
            m_SizingWindow = value;
            SiziningWindowInProgress = value;
        }
    }

    private bool IsGlassEnabled
    {
        get
        {
            if (m_IsGlassEnabled)
            {
                return EnableGlass;
            }
            return false;
        }
    }

    private double DpiMultiplier
    {
        get
        {
            double multiplier = 1.0;
            Point resolution = LayoutHelpers.GetResolution(this);
            if (resolution.Y != 96.0)
            {
                multiplier += (resolution.Y - 96.0) / 96.0;
            }
            return multiplier;
        }
    }

    public Ribbon RibbonControl
    {
        get
        {
            return m_RibbonControl;
        }
        set
        {
            m_RibbonControl = value;
            if (WindowState == WindowState.Maximized)
            {
                if (IsGlassEnabled)
                {
                    Thickness thickness = (Thickness)Ribbon.WindowBorderThicknessProperty.DefaultMetadata.DefaultValue;
                    m_RibbonControl.WindowBorderThickness = new Thickness(thickness.Left, thickness.Top + MaximizedGlassTopAdjustment, thickness.Right, thickness.Bottom);
                }
                m_PreviousWindowState = WindowState.Maximized;
            }
            UpdateGlass();
        }
    }

    static RibbonWindow()
    {
        MaximizedGlassTopAdjustment = 3.0;
        SiziningWindowInProgress = false;
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RibbonWindow), new FrameworkPropertyMetadata(typeof(RibbonWindow)));
        EnableGlassProperty = DependencyProperty.Register("EnableGlass", typeof(bool), typeof(RibbonWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender, EnableGlassChanged));
        IsUsingGlassPropertyKey = DependencyProperty.RegisterReadOnly("IsUsingGlass", typeof(bool), typeof(RibbonWindow), new FrameworkPropertyMetadata(false));
        IsUsingGlassProperty = IsUsingGlassPropertyKey.DependencyProperty;
    }

    public override void OnApplyTemplate()
    {
        m_Border = GetTemplateChild("PART_WindowBorder") as WindowBorder;
        m_ResizeGrip = GetTemplateChild("WindowResizeGrip") as ResizeGrip;
        if (IsGlassEnabled && m_RibbonControl != null && m_Border != null)
        {
            m_Border.TransparentMargin = new Thickness(0.0, m_RibbonControl.GetTitleChromeHeight(), 0.0, 0.0);
        }
        base.OnApplyTemplate();
    }

    protected override void OnPreviewMouseMove(MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Released && e.RightButton == MouseButtonState.Released)
        {
            Point position = e.GetPosition(this);
            WinApi.SizingCommand sizingCommand = GetSizingCommandFromPoint(position);
            if (sizingCommand == WinApi.SizingCommand.None)
            {
                if (Cursor != null && m_CursorIsSet)
                {
                    Cursor = null;
                    m_CursorIsSet = false;
                }
            }
            else
            {
                Cursor cursor = null;
                switch (sizingCommand)
                {
                    case WinApi.SizingCommand.North:
                    case WinApi.SizingCommand.South:
                        cursor = Cursors.SizeNS;
                        break;
                    case WinApi.SizingCommand.West:
                    case WinApi.SizingCommand.East:
                        cursor = Cursors.SizeWE;
                        break;
                    case WinApi.SizingCommand.NorthEast:
                        cursor = Cursors.SizeNESW;
                        break;
                    case WinApi.SizingCommand.NorthWest:
                        cursor = Cursors.SizeNWSE;
                        break;
                    case WinApi.SizingCommand.SouthEast:
                        cursor = Cursors.SizeNWSE;
                        break;
                    case WinApi.SizingCommand.SouthWest:
                        cursor = Cursors.SizeNESW;
                        break;
                }
                if (cursor != null)
                {
                    m_CursorIsSet = true;
                    Cursor = cursor;
                    e.Handled = true;
                }
            }
        }
        if (m_SizingWindow)
        {
            e.Handled = true;
        }
        base.OnPreviewMouseMove(e);
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        Point position = e.GetPosition(this);
        WinApi.SizingCommand sizingCommand = GetSizingCommandFromPoint(position);
        if (sizingCommand != WinApi.SizingCommand.None)
        {
            StartResize(sizingCommand);
            e.Handled = true;
        }
        base.OnPreviewMouseLeftButtonDown(e);
    }

    private WinApi.SizingCommand GetSizingCommandFromPoint(Point p)
    {
        if (WindowState != WindowState.Normal)
        {
            return WinApi.SizingCommand.None;
        }
        Rect rect = default;
        if (m_ResizeGrip != null && m_ResizeGrip.Visibility == Visibility.Visible && ResizeMode == ResizeMode.CanResizeWithGrip)
        {
            Point point = PointToScreen(p);
            point = m_ResizeGrip.PointFromScreen(point);
            rect = new Rect(m_ResizeGrip.RenderSize);
            if (rect.Contains(point))
            {
                if (FlowDirection == FlowDirection.RightToLeft)
                {
                    return WinApi.SizingCommand.SouthWest;
                }
                return WinApi.SizingCommand.SouthEast;
            }
        }
        Thickness resizeBorderThickness = GetResizeBorderThickness();
        Size size = new Size(ActualWidth, ActualHeight);
        rect = LayoutHelpers.DeflateRect(new Rect(0.0, 0.0, size.Width, size.Height), resizeBorderThickness);
        if (rect.Contains(p))
        {
            return WinApi.SizingCommand.None;
        }
        CornerRadius resizeCornerRadius = GetResizeCornerRadius();
        if (p.Y <= resizeBorderThickness.Top && p.Y >= 0.0 && p.X <= resizeCornerRadius.TopLeft && p.X >= 0.0)
        {
            return WinApi.SizingCommand.NorthWest;
        }
        if (p.Y < resizeCornerRadius.TopRight && p.X >= size.Width - resizeCornerRadius.TopRight)
        {
            return WinApi.SizingCommand.NorthEast;
        }
        if (p.Y >= size.Height - resizeCornerRadius.BottomLeft && p.Y <= size.Height && p.X <= resizeCornerRadius.BottomLeft && p.X >= 0.0)
        {
            return WinApi.SizingCommand.SouthWest;
        }
        if (p.Y >= size.Height - resizeCornerRadius.BottomRight && p.Y <= size.Height && p.X >= size.Width - resizeCornerRadius.BottomRight && p.X <= size.Width)
        {
            return WinApi.SizingCommand.SouthEast;
        }
        if (p.Y <= resizeBorderThickness.Top && p.Y >= 0.0)
        {
            return WinApi.SizingCommand.North;
        }
        if (p.X <= resizeBorderThickness.Left && p.X >= 0.0)
        {
            return WinApi.SizingCommand.West;
        }
        if (p.X >= size.Width - resizeBorderThickness.Right && p.X <= size.Width)
        {
            return WinApi.SizingCommand.East;
        }
        if (p.Y >= size.Height - resizeBorderThickness.Bottom && p.Y <= size.Height)
        {
            return WinApi.SizingCommand.South;
        }
        return WinApi.SizingCommand.None;
    }

    private void StartResize(WinApi.SizingCommand cmd)
    {
        if (Mouse.LeftButton == MouseButtonState.Pressed)
        {
            nint handle = new WindowInteropHelper(this).Handle;
            WinApi.SendMessage(handle, 274, (int)(61440 + cmd), 0);
            WinApi.SendMessage(handle, 514, 0, 0);
        }
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        m_SourceInitialized = true;
        WindowInteropHelper helper = new WindowInteropHelper(this);
        HwndSource.FromHwnd(helper.Handle).AddHook(WindowMessageHandler);
        UpdateWindowStyle();
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("handle local scheduling differs from Mathcad")]
    private void UpdateWindowStyle()
    {
        if (!m_SourceInitialized)
        {
            return;
        }
        if (IsGlassEnabled)
        {
            WindowInteropHelper helper = new WindowInteropHelper(this);
            nint handle = helper.Handle;
            WinApi.SetWindowRgn(handle, IntPtr.Zero, bRedraw: false);
            int windowLong = WinApi.GetWindowLong(handle, -16);
            if ((windowLong & 0x40000) == 0)
            {
                windowLong |= 0x40000;
                WinApi.SetWindowLong(handle, -16, windowLong);
                WinApi.SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0, 39);
            }
            if (WindowStyle == WindowStyle.None)
            {
                WindowStyle = WindowStyle.SingleBorderWindow;
            }
            UpdateGlass();
            IsUsingGlass = true;
            return;
        }
        if (WindowStyle != WindowStyle.None)
        {
            WindowStyle = WindowStyle.None;
        }
        WindowInteropHelper helper2 = new WindowInteropHelper(this);
        nint handle2 = helper2.Handle;
        HwndSource.FromHwnd(handle2).CompositionTarget.BackgroundColor = Colors.Black;
        if (m_RibbonControl != null && m_RibbonControl.IsUsingGlass)
        {
            m_RibbonControl.IsUsingGlass = false;
        }
        int windowLong2 = WinApi.GetWindowLong(handle2, -16);
        windowLong2 &= ~(windowLong2 & 0x40000);
        WinApi.SetWindowLong(handle2, -16, windowLong2);
        WinApi.SetWindowPos(handle2, IntPtr.Zero, 0, 0, 0, 0, 39);
        if (m_Border != null)
        {
            m_Border.TransparentMargin = new Thickness(0.0);
        }
        UpdateRegion(redraw: false);
        IsUsingGlass = false;
    }

    private void UpdateRegion(bool redraw)
    {
        if (IsGlassEnabled)
        {
            return;
        }
        nint handle = new WindowInteropHelper(this).Handle;
        int width = (int)Width + 1;
        int height = (int)Height + 1;
        if (handle != IntPtr.Zero)
        {
            WinApi.RECT r = default;
            WinApi.GetWindowRect(handle, ref r);
            width = r.Width + 1;
            height = r.Height + 1;
        }
        UpdateRegion(redraw, width, height);
    }

    private void UpdateRegion(bool redraw, int width, int height)
    {
        if (WindowState == WindowState.Minimized)
        {
            return;
        }
        nint handle = new WindowInteropHelper(this).Handle;
        nint region = IntPtr.Zero;
        if (WindowState != WindowState.Maximized)
        {
            region = WinApi.CreateRoundRectRgn(0, 0, width, height, 7, 7);
        }
        WinApi.SetWindowRgn(handle, region, redraw);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("branch layout differs from Mathcad")]
    private nint WindowMessageHandler(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        bool isCaptureChanged = msg == 533;
        nint result = IntPtr.Zero;
        if (msg == 5)
        {
            result = WmSize(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 562 || (msg == 533 && SizingWindow))
        {
            result = WmExitSizeMove(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 561)
        {
            result = WmEnterSizeMove(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 36)
        {
            result = WmGetMinMaxInfo(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 798)
        {
            result = WmDwmCompositionChanged(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 131)
        {
            result = WmNcCalcSize(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 132)
        {
            result = WmNcHitTest(hwnd, msg, wParam, lParam, ref handled);
        }
        return result;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("local scheduling differs from Mathcad")]
    private nint WmNcCalcSize(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        nint result = IntPtr.Zero;
        if (IsGlassEnabled)
        {
            if (wParam == IntPtr.Zero)
            {
                WinApi.RECT rect = (WinApi.RECT)Marshal.PtrToStructure(lParam, typeof(WinApi.RECT));
                Marshal.StructureToPtr(WinApi.RECT.FromRectangle(GetGlassClientRectangle(rect.ToRectangle())), lParam, fDeleteOld: false);
                result = IntPtr.Zero;
            }
            else
            {
                WinApi.NCCALCSIZE_PARAMS structure = (WinApi.NCCALCSIZE_PARAMS)Marshal.PtrToStructure(lParam, typeof(WinApi.NCCALCSIZE_PARAMS));
                WinApi.WINDOWPOS windowPos = (WinApi.WINDOWPOS)Marshal.PtrToStructure(structure.lppos, typeof(WinApi.WINDOWPOS));
                structure.rgrc1 = (structure.rgrc0 = WinApi.RECT.FromRectangle(GetGlassClientRectangle(new Rect((double)windowPos.x, (double)windowPos.y, (double)windowPos.cx, (double)windowPos.cy))));
                Marshal.StructureToPtr(structure, lParam, fDeleteOld: false);
                result = new IntPtr(1024);
            }
            handled = true;
        }
        return result;
    }

    protected virtual Rect GetGlassClientRectangle(Rect r)
    {
        int borderWidth = System.Windows.Forms.SystemInformation.FrameBorderSize.Width * System.Windows.Forms.SystemInformation.BorderMultiplierFactor;
        int borderHeight = System.Windows.Forms.SystemInformation.FrameBorderSize.Height * System.Windows.Forms.SystemInformation.BorderMultiplierFactor;
        double dpiMultiplier = DpiMultiplier;
        if (dpiMultiplier >= 1.5)
        {
            dpiMultiplier = 1.0 - Math.Abs(dpiMultiplier - 1.0);
            borderWidth = (int)(dpiMultiplier * (double)borderWidth);
            borderHeight = (int)(dpiMultiplier * (double)borderHeight);
        }
        r.X += (double)borderWidth;
        r.Width -= (double)(borderWidth * 2);
        r.Height -= (double)borderHeight;
        return r;
    }

    private nint WmGetMinMaxInfo(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        if (IsGlassEnabled)
        {
            return IntPtr.Zero;
        }
        WinApi.MINMAXINFO structure = (WinApi.MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(WinApi.MINMAXINFO));
        int flags = 2;
        nint monitor = WinApi.MonitorFromWindow(hwnd, flags);
        if (monitor != IntPtr.Zero)
        {
            WinApi.MONITORINFO monitorInfo = new WinApi.MONITORINFO();
            WinApi.GetMonitorInfo(monitor, monitorInfo);
            WinApi.RECT rcWork = monitorInfo.rcWork;
            WinApi.RECT rcMonitor = monitorInfo.rcMonitor;
            structure.ptMaxPosition.x = Math.Abs(rcWork.Left - rcMonitor.Left);
            structure.ptMaxPosition.y = Math.Abs(rcWork.Top - rcMonitor.Top) - 3;
            structure.ptMaxSize.x = Math.Abs(rcWork.Right - rcWork.Left);
            structure.ptMaxSize.y = Math.Abs(rcWork.Bottom - rcWork.Top) + ((rcMonitor.Height == rcWork.Height) ? 2 : 5);
            if (rcWork.Left > 0 && rcWork.Right - rcWork.Left > rcWork.Left)
            {
                return IntPtr.Zero;
            }
        }
        structure.ptMinTrackSize = new WinApi.POINT((int)((MinWidth > 0.0) ? MinWidth : 160.0), (int)((MinHeight > 0.0) ? MinHeight : 38.0));
        Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
        handled = true;
        return IntPtr.Zero;
    }

    private nint WmSizing(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        WinApi.RECT rect = (WinApi.RECT)Marshal.PtrToStructure(lParam, typeof(WinApi.RECT));
        UpdateRegion(redraw: true, rect.Width + 1, rect.Height + 1);
        return IntPtr.Zero;
    }

    private nint WmSize(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        int sizeType = wParam.ToInt32();
        if (sizeType == 2 || sizeType == 0)
        {
            UpdateRegion(redraw: true);
        }
        return IntPtr.Zero;
    }

    private nint WmNcHitTest(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        int x = WinApi.LOWORD(lParam);
        int y = WinApi.HIWORD(lParam);
        if (m_ResizeGrip != null && m_ResizeGrip.Visibility == Visibility.Visible && ResizeMode == ResizeMode.CanResizeWithGrip && WindowState == WindowState.Normal)
        {
            Point point = m_ResizeGrip.PointFromScreen(new Point((double)x, (double)y));
            Rect gripBounds = new Rect(m_ResizeGrip.RenderSize);
            if (gripBounds.Contains(point))
            {
                handled = true;
                return new IntPtr(1);
            }
        }
        if (!IsGlassEnabled)
        {
            return IntPtr.Zero;
        }
        PointFromScreen(new Point((double)x, (double)y));
        _ = System.Windows.Forms.SystemInformation.FrameBorderSize.Width;
        _ = System.Windows.Forms.SystemInformation.BorderMultiplierFactor;
        nint plResult = IntPtr.Zero;
        WinApi.DwmDefWindowProc(hwnd, msg, wParam, lParam, out plResult);
        int hitTest = plResult.ToInt32();
        if (hitTest == 8 || hitTest == 9 || hitTest == 20 || hitTest == 8 || hitTest == 21)
        {
            handled = true;
            return plResult;
        }
        handled = false;
        return IntPtr.Zero;
    }

    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (IsGlassEnabled && ((WindowState == WindowState.Maximized && m_PreviousWindowState == WindowState.Normal) || (WindowState == WindowState.Normal && m_PreviousWindowState == WindowState.Maximized)))
        {
            if (m_RibbonControl != null)
            {
                if (WindowState == WindowState.Maximized)
                {
                    m_RibbonControl.WindowBorderThickness = new Thickness(m_RibbonControl.WindowBorderThickness.Left, m_RibbonControl.WindowBorderThickness.Top + MaximizedGlassTopAdjustment, m_RibbonControl.WindowBorderThickness.Right, m_RibbonControl.WindowBorderThickness.Bottom);
                }
                else
                {
                    m_RibbonControl.WindowBorderThickness = new Thickness(m_RibbonControl.WindowBorderThickness.Left, m_RibbonControl.WindowBorderThickness.Top - MaximizedGlassTopAdjustment, m_RibbonControl.WindowBorderThickness.Right, m_RibbonControl.WindowBorderThickness.Bottom);
                }
            }
            UpdateGlass();
        }
        m_PreviousWindowState = WindowState;
    }

    internal void UpdateGlass()
    {
        if (!IsGlassEnabled && m_RibbonControl != null)
        {
            m_RibbonControl.IsUsingGlass = false;
        }
        else if (IsGlassEnabled && m_RibbonControl != null)
        {
            m_RibbonControl.IsUsingGlass = true;
        }
        if (!IsGlassEnabled || !m_SourceInitialized)
        {
            return;
        }
        int glassHeight = 0;
        double top = 27.0;
        if (m_RibbonControl == null || !m_RibbonControl.HasCaption)
        {
            glassHeight = System.Windows.Forms.SystemInformation.FrameBorderSize.Height * System.Windows.Forms.SystemInformation.BorderMultiplierFactor;
        }
        else
        {
            double dpiMultiplier = DpiMultiplier;
            top = m_RibbonControl.GetTitleChromeHeight() - 1.0;
            glassHeight = (int)Math.Ceiling(m_RibbonControl.GetTitleChromeHeight() * dpiMultiplier) - 1;
        }
        if (m_Border != null)
        {
            m_Border.TransparentMargin = new Thickness(0.0, top, 0.0, 0.0);
        }
        nint handle = new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(handle).CompositionTarget.BackgroundColor = Colors.Transparent;
        WinApi.ExtendGlass(handle, glassHeight);
    }

    private static void EnableGlassChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((RibbonWindow)d).OnEnableGlassChanged((bool)e.OldValue, (bool)e.NewValue);
    }

    private int GetSystemCaptionHeight()
    {
        return System.Windows.Forms.SystemInformation.FrameBorderSize.Height * System.Windows.Forms.SystemInformation.BorderMultiplierFactor + System.Windows.Forms.SystemInformation.CaptionHeight;
    }
}
