#nullable disable
using System.Windows.Media;
using System.Windows.Documents;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonBarPanel
{
    [MirrorVerified("Release IL")]
    protected override void OnInitialized(EventArgs e)
    {
        KeyboardNavigation.SetTabNavigation(this, (KeyboardNavigationMode)2);
        KeyboardNavigation.SetDirectionalNavigation(this, (KeyboardNavigationMode)2);
        base.OnInitialized(e);
    }

    [MirrorVerified("Release IL")]
    private int m_HorizontalOffset;

    [MirrorVerified("Release IL")]
    private void SetScrollOffset(int offset)
    {
        m_HorizontalOffset = m_HorizontalOffset + offset;
        base.InvalidateArrange();
        UpdateScrollButtonVisibility();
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
    private bool IsScrollUsed => m_ScrollLeft != null;

    partial class ResizeOrderComparer
    {
        [MirrorVerified("Release IL")]
        public int Compare(RibbonBar x, RibbonBar y) => x.ResizeOrderIndex - y.ResizeOrderIndex;

        [MirrorVerified("Release IL")]
        public ResizeOrderComparer() { }
    }

    private CollapsedRibbonBarControl[] m_CollapsedControls;

    private double m_AvailableWidth;

    private double m_Spacing = 2.0;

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

    static RibbonBarPanel()
    {
    }

    public RibbonBarPanel() { }

    protected override Size MeasureOverride(Size availableSize)
    {
        RestoreAllCollapsed();
        UIElementCollection children = InternalChildren;
        Size result = default;
        double totalWidth = 0.0;
        List<RibbonBar> bars = new List<RibbonBar>(children.Count);
        bool hasResizeOrder = false;
        Size unboundedWidth = new Size(double.PositiveInfinity, availableSize.Height);
        foreach (UIElement child in children)
        {
            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }
            child.Measure(unboundedWidth);
            Size desiredSize = child.DesiredSize;
            if (desiredSize.Height > result.Height)
            {
                result.Height = desiredSize.Height;
            }
            result.Width += desiredSize.Width + m_Spacing;
            if (child is RibbonBar)
            {
                RibbonBar ribbonBar = child as RibbonBar;
                bars.Add(ribbonBar);
                if (ribbonBar.ResizeOrderIndex != 0)
                {
                    hasResizeOrder = true;
                }
            }
        }
        totalWidth = result.Width;
        if (totalWidth > availableSize.Width)
        {
            double overflow = Math.Ceiling(totalWidth - availableSize.Width);
            if (hasResizeOrder)
            {
                bars.Sort(new ResizeOrderComparer());
            }
            for (int i = bars.Count - 1; i >= 0; i--)
            {
                RibbonBar bar = bars[i];
                if (bar.IsAutoSizeEnabled)
                {
                    bar.IsSecondMeasurePass = true;
                    Size barDesiredSize = bar.DesiredSize;
                    Size lastPanelMeasureSize = bar.LastPanelMeasureSize;
                    Size shrunkSize = new Size(Math.Max(24.0, barDesiredSize.Width - overflow), barDesiredSize.Height);
                    bar.Measure(shrunkSize);
                    if (bar.MeasureNeedCollapse)
                    {
                        bar.MeasureNeedCollapse = false;
                        bar.Measure(new Size(Math.Ceiling(bar.LastPanelMeasureSize.Width) + (barDesiredSize.Width - lastPanelMeasureSize.Width), unboundedWidth.Height));
                    }
                    bar.IsSecondMeasurePass = false;
                    if (LayoutHelpers.GreaterThan(barDesiredSize.Width, bar.DesiredSize.Width))
                    {
                        overflow -= barDesiredSize.Width - bar.DesiredSize.Width;
                    }
                    result.Width += bar.DesiredSize.Width - barDesiredSize.Width;
                    if (overflow < 0.0 || LayoutHelpers.IsClose(0.0, overflow))
                    {
                        break;
                    }
                }
            }
            if (LayoutHelpers.GreaterThan(overflow, 0.0))
            {
                m_CollapsedControls = new CollapsedRibbonBarControl[children.Count];
                for (int j = bars.Count - 1; j >= 0; j--)
                {
                    RibbonBar bar = bars[j];
                    Size barDesiredSize = bar.DesiredSize;
                    CollapsedRibbonBarControl collapsed = CollapseRibbonBar(bar);
                    collapsed.Measure(availableSize);
                    overflow -= barDesiredSize.Width - collapsed.DesiredSize.Width;
                    result.Width += collapsed.DesiredSize.Width - barDesiredSize.Width;
                    if (LayoutHelpers.GreaterThan(0.0, overflow))
                    {
                        break;
                    }
                }
            }
        }
        if (!double.IsInfinity(availableSize.Height) && !LayoutHelpers.IsZero(availableSize.Height))
        {
            result.Height = availableSize.Height;
        }
        if (result.Width > availableSize.Width)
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

    private CollapsedRibbonBarControl CollapseRibbonBar(RibbonBar bar)
    {
        bar.IsCollapsed = true;
        CollapsedRibbonBarControl control = new CollapsedRibbonBarControl();
        CollapsedRibbonBarButton button = control.CreateButton();
        button.Header = CreateCollapsedHeader(bar);
        button.Image = bar.CollapsedImage;
        int index = InternalChildren.IndexOf(bar);
        m_CollapsedControls[index] = control;
        Children.Remove(bar);
        Children.Insert(index, control);
        button.AttachedRibbonBar = bar;
        return control;
    }

    public void RestoreAllCollapsed()
    {
        if (m_CollapsedControls == null)
        {
            return;
        }
        CollapsedRibbonBarControl[] collapsedControls = m_CollapsedControls;
        int length = collapsedControls.Length;
        m_CollapsedControls = null;
        for (int i = 0; i < length; i++)
        {
            CollapsedRibbonBarControl control = collapsedControls[i];
            if (control != null)
            {
                CollapsedRibbonBarButton button = control.Header as CollapsedRibbonBarButton;
                RibbonBar attachedRibbonBar = button.AttachedRibbonBar;
                button.AttachedRibbonBar = null;
                if (button.IsPopupOpen)
                {
                    button.IsPopupOpen = false;
                }
                CollapsedRibbonBarPanel barPanel = button.CollapsedRibbonBarPanel;
                if (barPanel != null)
                {
                    barPanel.Children.Clear();
                }
                Children.Remove(control);
                Children.Insert(i, attachedRibbonBar);
                button.Header = null;
                button.Image = null;
                control.Header = null;
                attachedRibbonBar.IsCollapsed = false;
            }
        }
    }

    private object CreateCollapsedHeader(RibbonBar bar)
    {
        object header = bar.CollapsedHeader;
        if (header != null)
        {
            return header;
        }
        header = bar.Header;
        if (header == null)
        {
            return null;
        }
        if (!(header is string) && !(header is UIElement) && !(header is Inline))
        {
            return header;
        }
        TextBlock textBlock = new TextBlock();
        textBlock.TextWrapping = TextWrapping.Wrap;
        if (header is string)
        {
            textBlock.Inlines.Add((string)header);
        }
        else if (header is UIElement)
        {
            textBlock.Inlines.Add((UIElement)header);
        }
        else if (header is Inline)
        {
            textBlock.Inlines.Add((Inline)header);
        }
        return textBlock;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        UIElementCollection children = InternalChildren;
        double x = m_HorizontalOffset;
        int count = children.Count;
        for (int i = 0; i < count; i++)
        {
            UIElement element = children[i];
            if (m_CollapsedControls != null && m_CollapsedControls[i] != null)
            {
                element = m_CollapsedControls[i];
            }
            if (element.Visibility != Visibility.Collapsed)
            {
                Size desiredSize = element.DesiredSize;
                element.Arrange(new Rect(x, 0.0, desiredSize.Width, finalSize.Height));
                x += desiredSize.Width + m_Spacing;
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
        return finalSize;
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
        if (m_CollapsedControls == null || m_CollapsedControls[index] == null)
        {
            return base.GetVisualChild(index);
        }
        return m_CollapsedControls[index];
    }

    internal bool FocusFirstRibbonBar()
    {
        foreach (UIElement child in Children)
        {
            if (child.Visibility == Visibility.Visible && child.Focusable)
            {
                if (child is RibbonBar)
                {
                    return FocusHelpers.FocusFirstChild(child as RibbonBar);
                }
                return child.Focus();
            }
        }
        return false;
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        if (e.Property == RibbonTab.TabColorProperty)
        {
            foreach (UIElement child in Children)
            {
                RibbonTab.SetTabColor(child, (eRibbonTabColor)e.NewValue);
            }
        }
        base.OnPropertyChanged(e);
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        if (IsScrollUsed)
        {
            UpdateScrollButtonVisibility();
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

    private void RemoveButton(RepeatButton b)
    {
        if (b != null)
        {
            RemoveLogicalChild(b);
            RemoveVisualChild(b);
        }
    }
}
