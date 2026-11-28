#nullable disable
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Globalization;
using System.Windows.Controls.Primitives;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonTabPanel
{
    [MirrorVerified("Release IL")]
    private int m_HorizontalOffset;

    [MirrorVerified("Release IL")]
    private bool m_RaiseTabsScrolledEvent;

    [MirrorVerified("Release IL")]
    private void SetScrollOffset(int offset)
    {
        m_HorizontalOffset = m_HorizontalOffset + offset;
        base.InvalidateArrange();
        UpdateScrollButtonVisibility();
        m_RaiseTabsScrolledEvent = true;
    }

    [MirrorVerified("Release IL")]
    private RepeatButton m_ScrollLeft;

    [MirrorVerified("Release IL")]
    private RepeatButton m_ScrollRight;

    [MirrorVerified("Release IL")]
    private void DestroyScrollButtons()
    {
        m_HorizontalOffset = 0;
        RemoveButton(m_ScrollLeft);
        RemoveButton(m_ScrollRight);
        m_ScrollRight = null;
        m_ScrollLeft = null;
    }

    [MirrorVerified("Release IL")]
    public RibbonTabPanel() { }

    [MirrorVerified("Release IL")]
    private bool IsScrollUsed => m_ScrollLeft != null;

    public static readonly DependencyProperty PanelAlignmentProperty;

    internal static readonly RoutedEvent TabsScrolledEvent;

    private int m_TabsCount;

    private double m_TabsSize;

    private double m_AvailableWidth;

    protected override int VisualChildrenCount
    {
        get
        {
            int count = base.VisualChildrenCount;
            if (IsScrollUsed)
            {
                count += 2;
            }
            return count;
        }
    }

    static RibbonTabPanel()
    {
        TabsScrolledEvent = EventManager.RegisterRoutedEvent("TabsScrolled", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(RibbonTabPanel));
        PanelAlignmentProperty = DependencyProperty.RegisterAttached("PanelAlignment", typeof(eTabElementAlignment), typeof(RibbonTabPanel), new FrameworkPropertyMetadata(eTabElementAlignment.Left, OnPanelAlignmentChanged), IsPanelAlignmentValid);
        KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(RibbonTabPanel), new FrameworkPropertyMetadata(KeyboardNavigationMode.Cycle));
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Size result = MeasureInternal(availableSize, 0.0);
        if (result.Width > availableSize.Width && m_TabsSize > 0.0)
        {
            double reduction = (m_TabsSize - (result.Width - availableSize.Width)) / m_TabsSize;
            result = MeasureInternal(availableSize, reduction);
        }
        if (result.Width - 1.0 > availableSize.Width)
        {
            CreateScrollButtons();
        }
        else
        {
            DestroyScrollButtons();
        }
        MeasureScrollButtons(availableSize);
        m_AvailableWidth = availableSize.Width;
        return result;
    }

    private Size MeasureInternal(Size availableSize, double reduction)
    {
        m_TabsCount = 0;
        m_TabsSize = 0.0;
        Size result = default;
        UIElementCollection children = InternalChildren;
        bool isReduced = !LayoutHelpers.IsZero(reduction);
        foreach (UIElement child in children)
        {
            if (child.Visibility != Visibility.Collapsed && child != m_ScrollLeft && child != m_ScrollRight)
            {
                Size childAvailableSize = availableSize;
                bool isTab = child is RibbonTab;
                if (isReduced & isTab)
                {
                    childAvailableSize = child.DesiredSize;
                    childAvailableSize.Width = Math.Round(childAvailableSize.Width);
                    childAvailableSize.Height = Math.Round(childAvailableSize.Height);
                    childAvailableSize.Width = Math.Max(RibbonTab.MinimumTabWidth, childAvailableSize.Width * reduction);
                }
                child.Measure(childAvailableSize);
                Size desiredSize = child.DesiredSize;
                desiredSize.Width = Math.Round(desiredSize.Width);
                desiredSize.Height = Math.Round(desiredSize.Height);
                if (result.Height < desiredSize.Height)
                {
                    result.Height = desiredSize.Height;
                }
                result.Width += desiredSize.Width;
                if (isTab)
                {
                    m_TabsCount++;
                    m_TabsSize += desiredSize.Width;
                }
            }
        }
        return result;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double left = m_HorizontalOffset;
        double right = finalSize.Width;
        foreach (UIElement child in InternalChildren)
        {
            if (child.Visibility != Visibility.Collapsed && child != m_ScrollLeft && child != m_ScrollRight)
            {
                eTabElementAlignment alignment = GetPanelAlignment(child);
                Size desiredSize = child.DesiredSize;
                if (alignment == eTabElementAlignment.Left)
                {
                    child.Arrange(new Rect(left, 0.0, desiredSize.Width, finalSize.Height));
                    left += desiredSize.Width;
                }
                else
                {
                    right -= desiredSize.Width;
                    child.Arrange(new Rect(right + (double)m_HorizontalOffset, 0.0, desiredSize.Width, finalSize.Height));
                }
            }
        }
        if (m_ScrollLeft != null)
        {
            m_ScrollLeft.Arrange(new Rect(0.0, 0.0, m_ScrollLeft.DesiredSize.Width, finalSize.Height));
        }
        if (m_ScrollRight != null)
        {
            m_ScrollRight.Arrange(new Rect(m_AvailableWidth - m_ScrollRight.DesiredSize.Width, 0.0, m_ScrollRight.DesiredSize.Width, finalSize.Height));
        }
        if (m_RaiseTabsScrolledEvent)
        {
            m_RaiseTabsScrolledEvent = false;
            RaiseEvent(new RoutedEventArgs(TabsScrolledEvent, this));
        }
        InvalidateContextGroupParent();
        return finalSize;
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        if (IsScrollUsed)
        {
            UpdateScrollButtonVisibility();
        }
        InvalidateContextGroupParent();
    }

    private void InvalidateContextGroupParent()
    {
        foreach (UIElement child in InternalChildren)
        {
            if (child is RibbonTab { ContextGroup: not null } ribbonTab)
            {
                (VisualTreeHelper.GetParent(ribbonTab.ContextGroup) as UIElement).InvalidateMeasure();
                break;
            }
        }
    }

    private void MeasureScrollButtons(Size availableSize)
    {
        if (m_ScrollLeft != null)
        {
            m_ScrollLeft.Measure(availableSize);
        }
        if (m_ScrollRight != null)
        {
            m_ScrollRight.Measure(availableSize);
        }
    }

    private void CreateScrollButtons()
    {
        if (m_ScrollLeft != null)
        {
            return;
        }
        m_ScrollLeft = new RepeatButton();
        m_ScrollLeft.Style = TryFindResource(new ComponentResourceKey(typeof(Ribbon), "RibbonScrollButton")) as Style;
        m_ScrollLeft.Tag = "LeftScroll";
        m_ScrollLeft.Click += ScrollLeft_Click;
        m_ScrollLeft.Visibility = Visibility.Collapsed;
        AddLogicalChild(m_ScrollLeft);
        AddVisualChild(m_ScrollLeft);
        m_ScrollRight = new RepeatButton();
        m_ScrollRight.Style = TryFindResource(new ComponentResourceKey(typeof(Ribbon), "RibbonScrollButton")) as Style;
        m_ScrollRight.Click += ScrollRight_Click;
        AddLogicalChild(m_ScrollRight);
        AddVisualChild(m_ScrollRight);
    }

    private void ScrollRight_Click(object sender, RoutedEventArgs e)
    {
        SetScrollOffset(-(int)Math.Ceiling(Math.Min(DesiredSize.Width, RenderSize.Width - (DesiredSize.Width + (double)m_HorizontalOffset))));
    }

    private void ScrollLeft_Click(object sender, RoutedEventArgs e)
    {
        SetScrollOffset((int)Math.Min(Math.Abs(m_HorizontalOffset), RenderSize.Width));
    }

    private void UpdateScrollButtonVisibility()
    {
        if (m_ScrollLeft != null && m_HorizontalOffset != 0)
        {
            m_ScrollLeft.Visibility = Visibility.Visible;
        }
        else
        {
            m_ScrollLeft.Visibility = Visibility.Collapsed;
        }
        Size size = RenderSize;
        double visibleWidth = size.Width + (double)m_HorizontalOffset;
        size = DesiredSize;
        if (visibleWidth <= size.Width)
        {
            m_ScrollRight.Visibility = Visibility.Collapsed;
        }
        else
        {
            m_ScrollRight.Visibility = Visibility.Visible;
        }
    }

    protected override Visual GetVisualChild(int index)
    {
        if (IsScrollUsed && index >= VisualChildrenCount - 2)
        {
            if (index == VisualChildrenCount - 1)
            {
                return m_ScrollRight;
            }
            return m_ScrollLeft;
        }
        return base.GetVisualChild(index);
    }

    private void RemoveButton(RepeatButton b)
    {
        if (b != null)
        {
            RemoveLogicalChild(b);
            RemoveVisualChild(b);
        }
    }

    [AttachedPropertyBrowsableForChildren]
    public static eTabElementAlignment GetPanelAlignment(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (eTabElementAlignment)element.GetValue(PanelAlignmentProperty);
    }

    public static void SetPanelAlignment(UIElement element, eTabElementAlignment part)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(PanelAlignmentProperty, part);
    }

    private static void OnPanelAlignmentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement reference && VisualTreeHelper.GetParent(reference) is RibbonTabPanel panel)
        {
            panel.InvalidateArrange();
        }
    }

    private static bool IsPanelAlignmentValid(object o)
    {
        eTabElementAlignment alignment = (eTabElementAlignment)o;
        if (alignment != eTabElementAlignment.Left && alignment != eTabElementAlignment.Right)
        {
            return false;
        }
        return true;
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        if (!WinApi.KeyValidated)
        {
            FormattedText text = new FormattedText("License not found. See registration message for activation details.", CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 9.0, Brushes.Maroon);
            dc.DrawText(text, new Point((RenderSize.Width - text.Width) / 2.0, (RenderSize.Height - text.Height) / 2.0));
        }
    }
}
