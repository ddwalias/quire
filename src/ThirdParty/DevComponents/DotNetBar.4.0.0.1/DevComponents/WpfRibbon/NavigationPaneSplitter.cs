#nullable disable
using System.Windows;
using System;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class NavigationPaneSplitter
{
    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PanePanelProperty;

    [MirrorVerified("Release IL")]
    public NavigationPanePanel PanePanel { get => (NavigationPanePanel)base.GetValue(PanePanelProperty); set => base.SetValue(PanePanelProperty, value); }

    [MirrorVerified("Release IL")]
    private int _VisibleItemsCount = -1;

    [MirrorVerified("Release IL")]
    private Size _FirstElementSize;

    [MirrorVerified("Release IL")]
    private double _MinContentHeight;

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (PanePanel != null && PanePanel.FirstVisible != null && TemplatedParent is NavigationPane)
        {
            NavigationPane navigationPane = TemplatedParent as NavigationPane;
            _VisibleItemsCount = PanePanel.VisiblePaneItemCount;
            _FirstElementSize = PanePanel.FirstVisible.RenderSize;
            _MinContentHeight = navigationPane.MinimumContentHeight;
            CaptureMouse();
            e.Handled = true;
        }
        base.OnMouseLeftButtonDown(e);
    }

    [MirrorVerified("Release IL")]
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            Point position = e.GetPosition(this);
            double contentHeight = double.PositiveInfinity;
            NavigationPane navigationPane = TemplatedParent as NavigationPane;
            Size renderSize;
            if (navigationPane.SelectedContent is UIElement)
            {
                renderSize = ((UIElement)navigationPane.SelectedContent).RenderSize;
                contentHeight = renderSize.Height;
            }
            if (position.Y < 0.0)
            {
                if (PanePanel.LargeItemsCount < _VisibleItemsCount && contentHeight - _FirstElementSize.Height > _MinContentHeight && Math.Abs(position.Y) > _FirstElementSize.Height * 0.8)
                {
                    navigationPane.LargeItemsCount++;
                }
            }
            else if (PanePanel.LargeItemsCount > 0)
            {
                double y = position.Y;
                renderSize = RenderSize;
                if (y + renderSize.Height > _FirstElementSize.Height * 0.75)
                {
                    navigationPane.LargeItemsCount--;
                }
            }
        }
        base.OnMouseMove(e);
    }

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
            e.Handled = true;
        }
        base.OnMouseLeftButtonUp(e);
    }

    [MirrorVerified("Release IL")]
    static NavigationPaneSplitter()
    {
        PanePanelProperty = DependencyProperty.Register("PanePanel", typeof(NavigationPanePanel), typeof(NavigationPaneSplitter), new UIPropertyMetadata(null));
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationPaneSplitter), new FrameworkPropertyMetadata(typeof(NavigationPaneSplitter)));
    }
}
