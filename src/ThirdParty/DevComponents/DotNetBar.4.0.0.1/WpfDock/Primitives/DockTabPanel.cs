#nullable disable
using System.Windows;
using System.Windows.Media;
using System;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Primitives;

public partial class DockTabPanel
{
    [MirrorVerified("Release IL")]
    private static void OnBorderBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((DockTabPanel)d).OnBorderBrushChanged();

    [MirrorVerified("Release IL")]
    private static void OnBorderInnerBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((DockTabPanel)d).OnBorderInnerBrushChanged();

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderInnerBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderInnerBrush { get => (Brush)base.GetValue(BorderInnerBrushProperty); set => base.SetValue(BorderInnerBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderBrush { get => (Brush)base.GetValue(BorderBrushProperty); set => base.SetValue(BorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BackgroundInnerProperty;

    [MirrorVerified("Release IL")]
    public Brush BackgroundInner { get => (Brush)base.GetValue(BackgroundInnerProperty); set => base.SetValue(BackgroundInnerProperty, value); }

    [MirrorVerified("Release IL")]
    private Size MeasureInternal(Size availableSize, double reduction)
    {
        m_TabsSize = 0.0;
        Size result = default;
        UIElementCollection internalChildren = InternalChildren;
        bool flag = !LayoutHelpers.IsZero(reduction);
        foreach (UIElement item in internalChildren)
        {
            if (item.Visibility != Visibility.Collapsed)
            {
                Size itemSize = availableSize;
                if (flag)
                {
                    itemSize = item.DesiredSize;
                    itemSize.Width = Math.Round(itemSize.Width);
                    itemSize.Height = Math.Round(itemSize.Height);
                    itemSize.Width = Math.Max(22.0, Math.Floor(itemSize.Width * reduction));
                }
                item.Measure(itemSize);
                Size desiredSize = item.DesiredSize;
                desiredSize.Width = Math.Round(desiredSize.Width);
                desiredSize.Height = Math.Round(desiredSize.Height);
                if (result.Height < desiredSize.Height)
                {
                    result.Height = desiredSize.Height;
                }
                result.Width += desiredSize.Width;
                m_TabsSize += desiredSize.Width;
            }
        }
        result.Width += m_Padding.Left + m_Padding.Right;
        result.Height += m_Padding.Top + m_Padding.Bottom;
        return result;
    }

    [MirrorVerified("Release IL")]
    private Rect GetSelectedItemBounds()
    {
        Rect result = default;
        foreach (UIElement child in Children)
        {
            if (child is DockWindow { IsSelected: not false })
            {
                result = LayoutInformation.GetLayoutSlot(child as FrameworkElement);
                break;
            }
        }
        return result;
    }

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static eDockTabElementAlignment GetPanelAlignment(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (eDockTabElementAlignment)((DependencyObject)element).GetValue(PanelAlignmentProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetPanelAlignment(UIElement element, eDockTabElementAlignment part)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        ((DependencyObject)element).SetValue(PanelAlignmentProperty, (object)part);
    }

    [MirrorVerified("Release IL")]
    private static void OnPanelAlignmentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement reference && VisualTreeHelper.GetParent(reference) is DockTabPanel dockTabPanel)
        {
            dockTabPanel.InvalidateArrange();
        }
    }

    [MirrorVerified("Release IL")]
    private static bool IsPanelAlignmentValid(object o)
    {
        eDockTabElementAlignment alignment = (eDockTabElementAlignment)o;
        if (alignment != eDockTabElementAlignment.Left && alignment != eDockTabElementAlignment.Right)
        {
            return false;
        }
        return true;
    }

    [MirrorVerified("Release IL")]
    private void OnBorderBrushChanged()
    {
        m_BorderPen = null;
        if (BorderBrush != null)
        {
            m_BorderPen = new Pen(BorderBrush, 1.0);
        }
    }

    [MirrorVerified("Release IL")]
    private void OnBorderInnerBrushChanged()
    {
        m_BorderInnerPen = null;
        if (BorderInnerBrush != null)
        {
            m_BorderInnerPen = new Pen(BorderInnerBrush, 1.0);
        }
    }

    [MirrorVerified("Release IL")]
    private static void OnTabSelected(object sender, RoutedEventArgs e)
    {
        if (sender is DockTabPanel)
        {
            ((DockTabPanel)sender).OnTabSelected(e.OriginalSource as DockWindow);
        }
    }

    [MirrorVerified("Release IL")]
    private void OnTabSelected(DockWindow dockWindow)
    {
        if (BackgroundInner != null)
        {
            InvalidateVisual();
        }
    }

    public static readonly DependencyProperty PanelAlignmentProperty;

    private double m_TabsSize;

    private double m_AvailableWidth;

    private Thickness m_Padding = new Thickness(3.0, 4.0, 3.0, 0.0);

    private Pen m_BorderPen;

    private Pen m_BorderInnerPen;

    [MirrorVerified("Release IL")]
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        Rect val = new Rect(RenderSize);
        Thickness padding = m_Padding;
        if (BackgroundInner != null)
        {
            Rect backgroundBounds = new Rect(val.X, val.Y, val.Width, padding.Top);
            dc.DrawRectangle(BackgroundInner, null, backgroundBounds);
        }
        Pen pen = null;
        if (m_BorderPen != null)
        {
            pen = m_BorderPen;
            val.Offset(0.5, 0.5);
            val.Width--;
            dc.DrawLine(pen, new Point(val.X, val.Y), new Point(val.Right, val.Y));
            dc.DrawLine(pen, new Point(val.X, val.Y + padding.Top), new Point(val.Right, val.Y + padding.Top));
        }
        if (m_BorderInnerPen != null)
        {
            pen = m_BorderInnerPen;
            Rect selectedItemBounds = GetSelectedItemBounds();
            val.Y--;
            dc.DrawLine(pen, new Point(val.X, val.Y + padding.Top), new Point(selectedItemBounds.X + 1.0, val.Y + padding.Top));
            dc.DrawLine(pen, new Point(selectedItemBounds.Right - 1.0, val.Y + padding.Top), new Point(val.Right, val.Y + padding.Top));
        }
    }

    [MirrorVerified("Release IL")]
    public DockTabPanel() { }

    static DockTabPanel()
    {
        PanelAlignmentProperty = DependencyProperty.RegisterAttached("PanelAlignment", typeof(eDockTabElementAlignment), typeof(DockTabPanel), new FrameworkPropertyMetadata(eDockTabElementAlignment.Left, OnPanelAlignmentChanged), IsPanelAlignmentValid);
        BorderInnerBrushProperty = DependencyProperty.Register("BorderInnerBrush", typeof(Brush), typeof(DockTabPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender, OnBorderInnerBrushChanged));
        BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(DockTabPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender, OnBorderBrushChanged));
        BackgroundInnerProperty = DependencyProperty.Register("BackgroundInner", typeof(Brush), typeof(DockTabPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(DockTabPanel), new FrameworkPropertyMetadata(KeyboardNavigationMode.Cycle));
        EventManager.RegisterClassHandler(typeof(DockTabPanel), Selector.SelectedEvent, new RoutedEventHandler(OnTabSelected));
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Size arrangeBounds = MeasureInternal(availableSize, 0.0);
        if (arrangeBounds.Width > availableSize.Width && m_TabsSize > 0.0)
        {
            double reduction = (m_TabsSize - (arrangeBounds.Width - availableSize.Width)) / m_TabsSize;
            arrangeBounds = MeasureInternal(availableSize, reduction);
        }
        m_AvailableWidth = availableSize.Width;
        LayoutHelpers.NormalizeMeasureBounds(ref arrangeBounds);
        return arrangeBounds;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double num = m_Padding.Left;
        double contentWidth = finalSize.Width - (m_Padding.Left + m_Padding.Right);
        double top = m_Padding.Top;
        double contentHeight = finalSize.Height - (m_Padding.Top + m_Padding.Bottom);
        foreach (UIElement internalChild in InternalChildren)
        {
            if (internalChild.Visibility != Visibility.Collapsed)
            {
                eDockTabElementAlignment panelAlignment = GetPanelAlignment(internalChild);
                Size desiredSize = internalChild.DesiredSize;
                if (panelAlignment == eDockTabElementAlignment.Left)
                {
                    internalChild.Arrange(new Rect(num, top, desiredSize.Width, contentHeight));
                    num += desiredSize.Width;
                }
                else
                {
                    contentWidth -= desiredSize.Width;
                    internalChild.Arrange(new Rect(contentWidth, top, desiredSize.Width, contentHeight));
                }
            }
        }
        return finalSize;
    }

}
