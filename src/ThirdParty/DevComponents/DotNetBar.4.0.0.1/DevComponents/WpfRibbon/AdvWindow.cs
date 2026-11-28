#nullable disable
using System.Windows.Media;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class AdvWindow
{
    [MirrorVerified("Release IL")]
    public AdvWindow()
    {
        base.WindowStyle = (WindowStyle)0;
    }

    [MirrorVerified("Release IL")]
    private Border _WindowBorder;

    [MirrorVerified("Release IL")]
    private ResizeGrip _ResizeGrip;

    [MirrorVerified("Release IL")]
    public override void OnApplyTemplate()
    {
        _WindowBorder = base.GetTemplateChild("PART_WindowBorder") as Border;
        _ResizeGrip = base.GetTemplateChild("WindowResizeGrip") as ResizeGrip;
        base.OnApplyTemplate();
    }

    [MirrorVerified("Release IL")]
    private Thickness GetResizeBorderThickness() => new Thickness(6.0, 6.0, 6.0, 6.0);

    [MirrorVerified("Release IL")]
    private CornerRadius GetResizeCornerRadius() => new CornerRadius(7.0, 7.0, 7.0, 7.0);

    [MirrorVerified("Release IL")]
    private void ExecuteCloseWindow(object sender, ExecutedRoutedEventArgs e)
    {
        base.Close();
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteCloseWindow(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

    [MirrorVerified("Release IL")]
    private void ExecuteMinimizeWindow(object sender, ExecutedRoutedEventArgs e)
    {
        base.WindowState = (WindowState)1;
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteMinimizeWindow(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = base.WindowState != (WindowState)1;

    [MirrorVerified("Release IL")]
    private void ExecuteMaximizeWindow(object sender, ExecutedRoutedEventArgs e)
    {
        base.WindowState = (WindowState)2;
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteMaximizeWindow(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = base.WindowState != (WindowState)2;

    [MirrorVerified("Release IL")]
    private void ExecuteRestoreWindow(object sender, ExecutedRoutedEventArgs e)
    {
        base.WindowState = (WindowState)0;
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private bool _SizingWindow;

    [MirrorVerified("Release IL")]
    private nint WmEnterSizeMove(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        _SizingWindow = true;
        return nint.Zero;
    }

    [MirrorVerified("Release IL")]
    private nint WmExitSizeMove(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        _SizingWindow = false;
        UpdateRegion(true);
        return nint.Zero;
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty EnableSystemCaptionMenuProperty;

    [MirrorVerified("Release IL")]
    public bool EnableSystemCaptionMenu { get => (bool)base.GetValue(EnableSystemCaptionMenuProperty); set => base.SetValue(EnableSystemCaptionMenuProperty, value); }

    public static RoutedCommand CloseWindow;

    public static RoutedCommand MinimizeWindow;

    public static RoutedCommand MaximizeWindow;

    public static RoutedCommand RestoreWindow;

    private bool _SourceInitialized;

    private const string PartWindowBorder = "PART_WindowBorder";

    private const string PartWindowResizeGrip = "WindowResizeGrip";

    private bool m_CursorIsSet;

    static AdvWindow()
    {
        CloseWindow = new RoutedCommand("CloseWindow", typeof(AdvWindow));
        MinimizeWindow = new RoutedCommand("MinimizeWindow", typeof(AdvWindow));
        MaximizeWindow = new RoutedCommand("MaximizeWindow", typeof(AdvWindow));
        RestoreWindow = new RoutedCommand("RestoreWindow", typeof(AdvWindow));
        EnableSystemCaptionMenuProperty = DependencyProperty.Register("EnableSystemCaptionMenu", typeof(bool), typeof(AdvWindow), new UIPropertyMetadata(true));
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(AdvWindow), new FrameworkPropertyMetadata(typeof(AdvWindow)));
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (e.OriginalSource is FrameworkElement && ((FrameworkElement)e.OriginalSource).Name == "WindowTitleText")
        {
            if (e.ClickCount == 2)
            {
                if (WindowState == WindowState.Maximized)
                {
                    RestoreWindow.Execute(null, null);
                }
                else if (WindowState == WindowState.Normal)
                {
                    MaximizeWindow.Execute(null, null);
                }
            }
            else
            {
                DragMove();
                e.Handled = true;
            }
        }
        else if (e.OriginalSource is FrameworkElement && ((FrameworkElement)e.OriginalSource).Name == "WinIcon")
        {
            if (e.ClickCount == 2)
            {
                CloseWindow.Execute(null, null);
            }
            else if (EnableSystemCaptionMenu)
            {
                FrameworkElement element = e.OriginalSource as FrameworkElement;
                Point screenPos = element.PointToScreen(new Point(0.0, element.ActualHeight));
                ShowTitleContextMenu(screenPos);
            }
            e.Handled = true;
        }
        base.OnMouseLeftButtonDown(e);
    }

    protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
    {
        if (EnableSystemCaptionMenu && e.OriginalSource is FrameworkElement && (((FrameworkElement)e.OriginalSource).Name == "WindowTitleText" || ((FrameworkElement)e.OriginalSource).Name == "WinIcon"))
        {
            Point position = e.GetPosition(this);
            position = PointToScreen(position);
            ShowTitleContextMenu(position);
            e.Handled = true;
        }
        base.OnMouseRightButtonUp(e);
    }

    private void ShowTitleContextMenu(Point screenPos)
    {
        nint handle = new WindowInteropHelper(this).Handle;
        byte[] x = BitConverter.GetBytes((int)screenPos.X);
        byte[] y = BitConverter.GetBytes((int)screenPos.Y);
        int lParam = BitConverter.ToInt32(new byte[4]
        {
            x[0],
            x[1],
            y[0],
            y[1]
        }, 0);
        WinApi.SendMessage(handle, 274, WinApi.TrackPopupMenu(WinApi.GetSystemMenu(handle, bRevert: false), 256u, (int)screenPos.X, (int)screenPos.Y, 0, handle, IntPtr.Zero), lParam);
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
        if (_SizingWindow)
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
        if (WindowState != WindowState.Normal || ResizeMode == ResizeMode.NoResize || ResizeMode == ResizeMode.CanMinimize)
        {
            return WinApi.SizingCommand.None;
        }
        Rect rect = default;
        if (_ResizeGrip != null && _ResizeGrip.Visibility == Visibility.Visible && ResizeMode == ResizeMode.CanResizeWithGrip)
        {
            Point point = PointToScreen(p);
            point = _ResizeGrip.PointFromScreen(point);
            rect = new Rect(_ResizeGrip.RenderSize);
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
        rect = LayoutHelpers.DeflateRect(new Rect(0.0, 0.0, Width, Height), resizeBorderThickness);
        if (rect.Contains(p))
        {
            return WinApi.SizingCommand.None;
        }
        CornerRadius resizeCornerRadius = GetResizeCornerRadius();
        if (p.Y <= resizeBorderThickness.Top && p.Y >= 0.0 && p.X <= resizeCornerRadius.TopLeft && p.X >= 0.0)
        {
            return WinApi.SizingCommand.NorthWest;
        }
        if (p.Y < resizeCornerRadius.TopRight && p.X >= Width - resizeCornerRadius.TopRight)
        {
            return WinApi.SizingCommand.NorthEast;
        }
        if (p.Y >= Height - resizeCornerRadius.BottomLeft && p.Y <= Height && p.X <= resizeCornerRadius.BottomLeft && p.X >= 0.0)
        {
            return WinApi.SizingCommand.SouthWest;
        }
        if (p.Y >= Height - resizeCornerRadius.BottomRight && p.Y <= Height && p.X >= Width - resizeCornerRadius.BottomRight && p.X <= Width)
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
        if (p.X >= Width - resizeBorderThickness.Right && p.X <= Width)
        {
            return WinApi.SizingCommand.East;
        }
        if (p.Y >= Height - resizeBorderThickness.Bottom && p.Y <= Height)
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

    protected override void OnInitialized(EventArgs e)
    {
        CommandBindings.Add(new CommandBinding(CloseWindow, ExecuteCloseWindow, CanExecuteCloseWindow));
        CommandBindings.Add(new CommandBinding(MinimizeWindow, ExecuteMinimizeWindow, CanExecuteMinimizeWindow));
        CommandBindings.Add(new CommandBinding(MaximizeWindow, ExecuteMaximizeWindow, CanExecuteMaximizeWindow));
        CommandBindings.Add(new CommandBinding(RestoreWindow, ExecuteRestoreWindow, CanExecuteRestoreWindow));
        base.OnInitialized(e);
    }

    private void CanExecuteRestoreWindow(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = WindowState != WindowState.Normal;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        _SourceInitialized = true;
        WindowInteropHelper helper = new WindowInteropHelper(this);
        HwndSource.FromHwnd(helper.Handle).AddHook(WindowMessageHandler);
        UpdateWindowStyle();
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("handle local scheduling differs from Mathcad")]
    private void UpdateWindowStyle()
    {
        if (_SourceInitialized)
        {
            if (WindowStyle != WindowStyle.None)
            {
                WindowStyle = WindowStyle.None;
            }
            WindowInteropHelper helper = new WindowInteropHelper(this);
            nint handle = helper.Handle;
            HwndSource.FromHwnd(handle).CompositionTarget.BackgroundColor = Colors.Black;
            int windowLong = WinApi.GetWindowLong(handle, -16);
            windowLong &= ~(windowLong & 0x40000);
            WinApi.SetWindowLong(handle, -16, windowLong);
            WinApi.SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0, 39);
            UpdateRegion(redraw: false);
        }
    }

    private void UpdateRegion(bool redraw)
    {
        nint handle = new WindowInteropHelper(this).Handle;
        int width = (int)Width + 1;
        int height = (int)Height + 1;
        if (SizeToContent != SizeToContent.Manual && SizeToContent == SizeToContent.WidthAndHeight)
        {
            height = (int)Math.Ceiling(ActualHeight) + 1;
            width = (int)Math.Ceiling(ActualWidth) + 1;
        }
        if (handle != IntPtr.Zero)
        {
            WinApi.RECT r = default;
            WinApi.GetWindowRect(handle, ref r);
            if (SizeToContent != SizeToContent.Manual)
            {
                if (SizeToContent == SizeToContent.Width)
                {
                    height = r.Height + 1;
                }
                else if (SizeToContent == SizeToContent.Height)
                {
                    width = r.Width + 1;
                }
            }
            else
            {
                width = r.Width + 1;
                height = r.Height + 1;
            }
        }
        UpdateRegion(redraw, width, height);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("handle kept on stack across branches in Mathcad")]
    private void UpdateRegion(bool redraw, int width, int height)
    {
        if (WindowState == WindowState.Minimized || _WindowBorder == null)
        {
            return;
        }
        CornerRadius cornerRadius = _WindowBorder.CornerRadius;
        if (cornerRadius.BottomLeft > 0.0)
        {
            cornerRadius.BottomLeft++;
        }
        if (cornerRadius.BottomRight > 0.0)
        {
            cornerRadius.BottomRight++;
        }
        if (cornerRadius.TopLeft > 0.0)
        {
            cornerRadius.TopLeft++;
        }
        if (cornerRadius.TopRight > 0.0)
        {
            cornerRadius.TopRight++;
        }
        nint handle = new WindowInteropHelper(this).Handle;
        nint region = IntPtr.Zero;
        if (WindowState != WindowState.Maximized)
        {
            if (cornerRadius.BottomLeft == cornerRadius.BottomRight && cornerRadius.BottomLeft == cornerRadius.TopLeft && cornerRadius.BottomLeft == cornerRadius.TopRight && cornerRadius.BottomLeft >= 1.0)
            {
                region = WinApi.CreateRoundRectRgn(0, 0, width, height, (int)cornerRadius.BottomLeft, (int)cornerRadius.BottomLeft);
            }
            else if (cornerRadius.BottomLeft >= 1.0 || cornerRadius.BottomRight >= 1.0 || cornerRadius.TopLeft >= 1.0 || cornerRadius.TopRight >= 1.0)
            {
                nint topLeft = IntPtr.Zero;
                nint topRight = IntPtr.Zero;
                nint bottomLeft = IntPtr.Zero;
                nint bottomRight = IntPtr.Zero;
                int right = width - (int)Math.Max(cornerRadius.TopRight, cornerRadius.BottomRight);
                int bottom = height - (int)Math.Max(Math.Max(cornerRadius.BottomLeft, cornerRadius.BottomRight), Math.Max(cornerRadius.TopLeft, cornerRadius.TopRight));
                topLeft = (((int)cornerRadius.TopLeft < 1) ? WinApi.CreateRectRgn(0, 0, right, bottom) : WinApi.CreateRoundRectRgn(0, 0, right, bottom, (int)cornerRadius.TopLeft, (int)cornerRadius.TopLeft));
                right = width - (int)Math.Max(cornerRadius.TopLeft, cornerRadius.BottomLeft);
                topRight = (((int)cornerRadius.TopRight < 1) ? WinApi.CreateRectRgn(width - right, 0, width, bottom) : WinApi.CreateRoundRectRgn(width - right, 0, width, bottom, (int)cornerRadius.TopRight, (int)cornerRadius.TopRight));
                right = width - (int)Math.Max(cornerRadius.TopRight, cornerRadius.BottomRight);
                bottom = height - (int)Math.Max(cornerRadius.TopLeft, cornerRadius.TopRight);
                bottomLeft = (((int)cornerRadius.BottomLeft < 1) ? WinApi.CreateRectRgn(0, height - bottom, right, height) : WinApi.CreateRoundRectRgn(0, height - bottom, right, height, (int)cornerRadius.BottomLeft, (int)cornerRadius.BottomLeft));
                right = width - (int)Math.Max(cornerRadius.TopLeft, cornerRadius.BottomLeft);
                bottomRight = (((int)cornerRadius.BottomRight < 1) ? WinApi.CreateRectRgn(width - right, height - bottom, width, height) : WinApi.CreateRoundRectRgn(width - right, height - bottom, width, height, (int)cornerRadius.BottomRight, (int)cornerRadius.BottomRight));
                region = WinApi.CreateRectRgn(0, 0, 0, 0);
                nint topRegion = WinApi.CreateRectRgn(0, 0, 0, 0);
                nint bottomRegion = WinApi.CreateRectRgn(0, 0, 0, 0);
                WinApi.CombineRgn(topRegion, topLeft, topRight, 2);
                WinApi.CombineRgn(bottomRegion, bottomLeft, bottomRight, 2);
                WinApi.CombineRgn(region, topRegion, bottomRegion, 2);
                WinApi.DeleteObject(topRegion);
                WinApi.DeleteObject(bottomRegion);
                WinApi.DeleteObject(topLeft);
                WinApi.DeleteObject(topRight);
                WinApi.DeleteObject(bottomLeft);
                WinApi.DeleteObject(bottomRight);
            }
        }
        WinApi.SetWindowRgn(handle, region, redraw);
    }

    private nint WindowMessageHandler(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        nint result = IntPtr.Zero;
        if (msg == 5)
        {
            result = WmSize(hwnd, msg, wParam, lParam, ref handled);
        }
        else if (msg == 562)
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
        else if (msg == 132)
        {
            result = WmNcHitTest(hwnd, msg, wParam, lParam, ref handled);
        }
        return result;
    }

    private nint WmGetMinMaxInfo(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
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
        if (_ResizeGrip != null && _ResizeGrip.Visibility == Visibility.Visible && ResizeMode == ResizeMode.CanResizeWithGrip && WindowState == WindowState.Normal)
        {
            Point point = _ResizeGrip.PointFromScreen(new Point((double)x, (double)y));
            Rect gripBounds = new Rect(_ResizeGrip.RenderSize);
            if (gripBounds.Contains(point))
            {
                handled = true;
                return new IntPtr(1);
            }
        }
        return IntPtr.Zero;
    }
}
