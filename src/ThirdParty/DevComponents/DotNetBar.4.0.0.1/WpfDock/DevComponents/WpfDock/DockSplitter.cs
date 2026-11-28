#nullable disable
using System;
using System.ComponentModel;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Quire.DevComponents.WpfDock.Primitives;
using System.Windows;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockSplitter
{
    [MirrorVerified("Release IL")]
    public DockSplitter() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty OrientationProperty;

    [MirrorVerified("Release IL")]
    public Orientation Orientation { get => (Orientation)base.GetValue(OrientationProperty); set => base.SetValue(OrientationProperty, value); }

    [MirrorVerified("Release IL")]
    private UIElement m_LeftControl;

    [MirrorVerified("Release IL")]
    public UIElement LeftControl { get => m_LeftControl; internal set => m_LeftControl = value; }

    [MirrorVerified("Release IL")]
    private UIElement m_RightControl;

    [MirrorVerified("Release IL")]
    public UIElement RightControl { get => m_RightControl; internal set => m_RightControl = value; }

    private DockSplitterAdorner m_PreviewAdorner;

    private bool m_SplitterPreview;

    private int m_MinResizeOffset;

    private int m_MaxResizeOffset;

    static DockSplitter()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DockSplitter), new FrameworkPropertyMetadata(typeof(DockSplitter)));
        OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(DockSplitter), new FrameworkPropertyMetadata(Orientation.Vertical, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && e.ButtonState == MouseButtonState.Pressed)
        {
            StartSplitResize();
            e.Handled = true;
        }
        base.OnMouseDown(e);
    }

    private void StartSplitResize()
    {
        if (!Mouse.Capture(this))
        {
            return;
        }
        double num = 21.0;
        if (RightControl == null)
        {
            UIElement leftControl = LeftControl;
            UIElement uIElement = VisualTreeHelper.GetParent(leftControl) as UIElement;
            bool flag = uIElement is AutoHidePopup;
            DockSite dockSite = uIElement as DockSite;
            if (flag)
            {
                dockSite = ((AutoHidePopup)uIElement).DockWindow.GetDockSite();
            }
            Dock dock = DockSite.GetDock(leftControl);
            if (Orientation == Orientation.Horizontal)
            {
                m_MinResizeOffset = -(int)(leftControl.RenderSize.Height - num);
                if (dockSite != null)
                {
                    m_MaxResizeOffset = (int)(dockSite.DocumentRect.Height - num);
                }
                else if (uIElement != null)
                {
                    m_MaxResizeOffset = (int)(uIElement.RenderSize.Height - num);
                }
                if (dock == Dock.Bottom)
                {
                    int minResizeOffset = -m_MaxResizeOffset;
                    m_MaxResizeOffset = -m_MinResizeOffset;
                    m_MinResizeOffset = minResizeOffset;
                }
            }
            else
            {
                m_MinResizeOffset = -(int)(leftControl.RenderSize.Width - num);
                if (dockSite != null)
                {
                    m_MaxResizeOffset = (int)(dockSite.DocumentRect.Width - num);
                }
                else if (uIElement != null)
                {
                    m_MaxResizeOffset = (int)(uIElement.RenderSize.Width - num);
                }
                if (dock == Dock.Right)
                {
                    int minResizeOffset2 = -m_MaxResizeOffset;
                    m_MaxResizeOffset = -m_MinResizeOffset;
                    m_MinResizeOffset = minResizeOffset2;
                }
            }
        }
        else
        {
            UIElement leftControl2 = LeftControl;
            UIElement rightControl = RightControl;
            if (Orientation == Orientation.Vertical)
            {
                m_MinResizeOffset = -(int)(leftControl2.RenderSize.Width - num);
                m_MaxResizeOffset = (int)(rightControl.RenderSize.Width - num);
            }
            else
            {
                m_MinResizeOffset = -(int)(leftControl2.RenderSize.Height - num);
                m_MaxResizeOffset = (int)(rightControl.RenderSize.Height - num);
            }
        }
        m_PreviewAdorner = new DockSplitterAdorner(this);
        m_PreviewAdorner.PreviewBrush = TryFindResource(new ComponentResourceKey(typeof(DockSite), DockColors.DockSplitterPreviewBrush)) as Brush;
        AdornerLayer.GetAdornerLayer(this).Add(m_PreviewAdorner);
        m_SplitterPreview = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (m_SplitterPreview)
        {
            Point position = e.GetPosition(this);
            double num = ((Orientation == Orientation.Horizontal) ? position.Y : position.X);
            if (num < (double)m_MinResizeOffset)
            {
                num = m_MinResizeOffset;
            }
            else if (num > (double)m_MaxResizeOffset)
            {
                num = m_MaxResizeOffset;
            }
            m_PreviewAdorner.Offset = num;
        }
        base.OnMouseMove(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (m_SplitterPreview && (int)e.Key == 13)
        {
            ReleaseMouseCapture();
        }
        base.OnKeyUp(e);
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        if (m_SplitterPreview && e.LeftButton == MouseButtonState.Released)
        {
            ApplyResize();
            ReleaseMouseCapture();
        }
        base.OnMouseUp(e);
    }

    private void ApplyResize()
    {
        if (m_PreviewAdorner == null)
        {
            throw new InvalidOperationException("Splitter Preview Adorner null. Cannot apply resize");
        }
        double offset = m_PreviewAdorner.Offset;
        if (RightControl == null)
        {
            UIElement leftControl = LeftControl;
            Dock dock = DockSite.GetDock(leftControl);
            if (leftControl is SplitPanel && ((SplitPanel)leftControl).Parent is AutoHidePopup)
            {
                SplitPanel splitPanel = leftControl as SplitPanel;
                double popupSize = 0.0;
                double currentSize = ((dock == Dock.Bottom || dock == Dock.Top) ? splitPanel.Height : splitPanel.Width);
                if (dock == Dock.Bottom || dock == Dock.Right)
                {
                    popupSize = currentSize - offset;
                }
                else
                {
                    popupSize = currentSize + offset;
                }
                AutoHidePopup autoHidePopup = splitPanel.Parent as AutoHidePopup;
                if (dock == Dock.Top)
                {
                    splitPanel.Height = popupSize;
                    if (autoHidePopup.HasAnimatedProperties)
                    {
                        autoHidePopup.BeginAnimation(AutoHideAdorner.BottomProperty, null);
                    }
                    AutoHideAdorner.SetBottom(autoHidePopup, AutoHideAdorner.GetTop(autoHidePopup) + popupSize);
                }
                else if (dock == Dock.Bottom)
                {
                    splitPanel.Height = popupSize;
                    if (autoHidePopup.HasAnimatedProperties)
                    {
                        autoHidePopup.BeginAnimation(AutoHideAdorner.TopProperty, null);
                    }
                    AutoHideAdorner.SetTop(autoHidePopup, AutoHideAdorner.GetBottom(autoHidePopup) - popupSize);
                }
                else if (dock == Dock.Left)
                {
                    splitPanel.Width = popupSize;
                    if (autoHidePopup.HasAnimatedProperties)
                    {
                        autoHidePopup.BeginAnimation(AutoHideAdorner.RightProperty, null);
                    }
                    AutoHideAdorner.SetRight(autoHidePopup, AutoHideAdorner.GetLeft(autoHidePopup) + popupSize);
                }
                else if (dock == Dock.Right)
                {
                    splitPanel.Width = popupSize;
                    if (autoHidePopup.HasAnimatedProperties)
                    {
                        autoHidePopup.BeginAnimation(AutoHideAdorner.LeftProperty, null);
                    }
                    AutoHideAdorner.SetLeft(autoHidePopup, AutoHideAdorner.GetRight(autoHidePopup) - popupSize);
                }
            }
            else
            {
                double dockSize = DockSite.GetDockSize(leftControl);
                if (dock == Dock.Bottom || dock == Dock.Right)
                {
                    DockSite.SetDockSize(leftControl, dockSize - offset);
                }
                else
                {
                    DockSite.SetDockSize(leftControl, dockSize + offset);
                }
            }
        }
        else
        {
            UIElement leftControl2 = LeftControl;
            UIElement rightControl = RightControl;
            double scale = 1.0;
            Size leftSize = default;
            Size rightSize = default;
            Size relativeSize = SplitPanel.GetRelativeSize(leftControl2);
            Size relativeSize2 = SplitPanel.GetRelativeSize(rightControl);
            if (Orientation == Orientation.Vertical)
            {
                double leftWidth = leftControl2.RenderSize.Width + offset;
                scale = leftWidth / leftControl2.RenderSize.Width;
                leftSize = new Size(Math.Round(relativeSize.Width * scale), relativeSize.Height);
                double rightWidth = rightControl.RenderSize.Width - offset;
                scale = rightWidth / rightControl.RenderSize.Width;
                rightSize = new Size(Math.Round(relativeSize2.Width * scale), relativeSize2.Height);
            }
            else
            {
                double leftHeight = leftControl2.RenderSize.Height + offset;
                scale = leftHeight / leftControl2.RenderSize.Height;
                leftSize = new Size(relativeSize.Width, Math.Round(relativeSize.Height * scale));
                double rightHeight = rightControl.RenderSize.Height - offset;
                scale = rightHeight / rightControl.RenderSize.Height;
                rightSize = new Size(relativeSize2.Width, Math.Round(relativeSize2.Height * scale));
            }
            SplitPanel.SetRelativeSize(leftControl2, leftSize);
            SplitPanel.SetRelativeSize(rightControl, rightSize);
        }
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        if (m_SplitterPreview)
        {
            m_SplitterPreview = false;
            AdornerLayer.GetAdornerLayer(this).Remove(m_PreviewAdorner);
            m_PreviewAdorner.PreviewBrush = null;
            m_PreviewAdorner = null;
        }
        base.OnLostMouseCapture(e);
    }
}
