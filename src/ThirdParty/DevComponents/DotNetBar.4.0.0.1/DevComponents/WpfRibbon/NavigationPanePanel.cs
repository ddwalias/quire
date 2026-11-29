#nullable disable
using System.Windows;
using System.Windows.Media;
using System;
using System.ComponentModel;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class NavigationPanePanel
{
    [MirrorVerified("Release IL")]
    public NavigationPanePanel()
    {
        base.ClipToBounds = true;
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SmallItemsHeightProperty;

    [MirrorVerified("Release IL")]
    public double SmallItemsHeight { get => (double)base.GetValue(SmallItemsHeightProperty); set => base.SetValue(SmallItemsHeightProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LargeItemsCountProperty;

    [MirrorVerified("Release IL")]
    public int LargeItemsCount { get => (int)base.GetValue(LargeItemsCountProperty); set => base.SetValue(LargeItemsCountProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty EnableCustomizationProperty;

    [MirrorVerified("Release IL")]
    public bool EnableCustomization { get => (bool)base.GetValue(EnableCustomizationProperty); set => base.SetValue(EnableCustomizationProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SmallItemsBackgroundProperty;

    [MirrorVerified("Release IL")]
    public Brush SmallItemsBackground { get => (Brush)base.GetValue(SmallItemsBackgroundProperty); set => base.SetValue(SmallItemsBackgroundProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PaneExpandedProperty;

    [MirrorVerified("Release IL")]
    public bool PaneExpanded { get => (bool)base.GetValue(PaneExpandedProperty); set => base.SetValue(PaneExpandedProperty, value); }

    [MirrorVerified("Release IL")]
    private NavigationPaneCustomizeButton _CustomizeButton;

    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size availableSize)
    {
        UIElementCollection internalChildren = InternalChildren;
        Size largeAvailableSize = availableSize;
        if (largeAvailableSize.Width != double.PositiveInfinity)
        {
            largeAvailableSize.Width = Math.Ceiling(largeAvailableSize.Width);
        }
        if (largeAvailableSize.Height != double.PositiveInfinity)
        {
            largeAvailableSize.Height = Math.Ceiling(largeAvailableSize.Height);
        }
        Size smallAvailableSize = new Size(largeAvailableSize.Width, SmallItemsHeight);
        Size result = new Size(0.0, SmallItemsHeight);
        int largeItemsLeft = LargeItemsCount;
        double smallItemsWidth = 0.0;
        bool paneExpanded = PaneExpanded;
        foreach (UIElement child in internalChildren)
        {
            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }
            if (largeItemsLeft == 0)
            {
                child.Measure(smallAvailableSize);
                if (paneExpanded)
                {
                    smallItemsWidth += Math.Ceiling(child.DesiredSize.Width);
                }
            }
            else
            {
                child.Measure(largeAvailableSize);
                Size largeDesiredSize = child.DesiredSize;
                largeItemsLeft--;
                result.Height += largeDesiredSize.Height;
                result.Width = Math.Max(result.Width, Math.Ceiling(largeDesiredSize.Width));
            }
        }
        if (EnableCustomization)
        {
            NavigationPaneCustomizeButton navigationPaneCustomize = GetNavigationPaneCustomize();
            navigationPaneCustomize.Measure(new Size(largeAvailableSize.Width, SmallItemsHeight));
            smallItemsWidth += navigationPaneCustomize.DesiredSize.Width;
        }
        else
        {
            DestroyNavigationPaneCustomize();
        }
        if (smallItemsWidth > result.Width)
        {
            smallItemsWidth = result.Width;
        }
        result.Width = Math.Max(result.Width, smallItemsWidth);
        return result;
    }

    [MirrorVerified("Release IL")]
    protected override Size ArrangeOverride(Size finalSize)
    {
        UIElementCollection internalChildren = InternalChildren;
        int largeItemsLeft = LargeItemsCount;
        double smallItemsHeight = SmallItemsHeight;
        Point smallItemsPosition = new Point(finalSize.Width, finalSize.Height - smallItemsHeight);
        Point largeItemsPosition = new Point(0.0, 0.0);
        bool paneExpanded = PaneExpanded;
        double availableWidth = finalSize.Width;
        if (EnableCustomization)
        {
            NavigationPaneCustomizeButton customizeButton = GetNavigationPaneCustomize();
            customizeButton.Arrange(new Rect(new Point(finalSize.Width - customizeButton.DesiredSize.Width, smallItemsPosition.Y), new Size(customizeButton.DesiredSize.Width, smallItemsHeight)));
            availableWidth -= customizeButton.DesiredSize.Width;
        }

        double arrangedWidth = 0.0;
        double neededWidth = arrangedWidth;
        for (int i = 0; i < internalChildren.Count; i++)
        {
            UIElement child = internalChildren[i];
            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            if (largeItemsLeft == 0)
            {
                if (neededWidth + child.DesiredSize.Width > availableWidth)
                {
                    break;
                }

                neededWidth += child.DesiredSize.Width;
            }
            else
            {
                largeItemsLeft--;
            }
        }

        smallItemsPosition.X = availableWidth - neededWidth;
        bool overflowed = false;
        largeItemsLeft = LargeItemsCount;
        for (int j = 0; j < internalChildren.Count; j++)
        {
            UIElement item = internalChildren[j];
            if (item.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            if (largeItemsLeft == 0)
            {
                if (paneExpanded)
                {
                    if (overflowed || arrangedWidth + item.DesiredSize.Width > availableWidth)
                    {
                        item.Arrange(new Rect(-1000.0, 0.0, item.DesiredSize.Width, item.DesiredSize.Height));
                        overflowed = true;
                    }
                    else
                    {
                        item.Arrange(new Rect(smallItemsPosition, new Size(item.DesiredSize.Width, smallItemsHeight)));
                        smallItemsPosition.X += item.DesiredSize.Width;
                        arrangedWidth += item.DesiredSize.Width;
                    }
                }
                else
                {
                    item.Arrange(new Rect(-1000.0, 0.0, item.DesiredSize.Width, smallItemsHeight));
                }
            }
            else
            {
                item.Arrange(new Rect(largeItemsPosition, new Size(finalSize.Width, item.DesiredSize.Height)));
                largeItemsPosition.Y += item.DesiredSize.Height;
                largeItemsLeft--;
            }
        }

        return finalSize;
    }

    [MirrorVerified("Release IL")]
    private NavigationPaneCustomizeButton GetNavigationPaneCustomize()
    {
        if (_CustomizeButton == null)
        {
            NavigationPaneCustomizeButton navigationPaneCustomizeButton = new NavigationPaneCustomizeButton();
            navigationPaneCustomizeButton.Content = "C";
            AddLogicalChild(navigationPaneCustomizeButton);
            AddVisualChild(navigationPaneCustomizeButton);
            _CustomizeButton = navigationPaneCustomizeButton;
        }
        return _CustomizeButton;
    }

    [MirrorVerified("Release IL")]
    private void DestroyNavigationPaneCustomize()
    {
        NavigationPaneCustomizeButton customizeButton = _CustomizeButton;
        if (customizeButton == null)
        {
            return;
        }

        _CustomizeButton = null;
        RemoveLogicalChild(customizeButton);
        RemoveVisualChild(customizeButton);
    }

    [MirrorVerified("Release IL")]
    protected override Visual GetVisualChild(int index)
    {
        if (EnableCustomization && index == VisualChildrenCount - 1)
        {
            return GetNavigationPaneCustomize();
        }
        return base.GetVisualChild(index);
    }

    [MirrorVerified("Release IL")]
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        Brush smallItemsBackground = SmallItemsBackground;
        if (smallItemsBackground != null)
        {
            Rect rectangle = new Rect(0.0, RenderSize.Height - SmallItemsHeight, RenderSize.Width, SmallItemsHeight);
            if (rectangle.Width > 0.0 && rectangle.Height > 0.0)
            {
                dc.DrawRectangle(smallItemsBackground, null, rectangle);
            }
        }
    }

    [MirrorVerified("Release IL")]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public int VisiblePaneItemCount
    {
        get
        {
            int num = 0;
            foreach (UIElement child in Children)
            {
                if (child.Visibility == Visibility.Visible)
                {
                    num++;
                }
            }
            return num;
        }
    }

    [MirrorVerified("Release IL")]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public UIElement FirstVisible
    {
        get
        {
            foreach (UIElement child in Children)
            {
                if (child.Visibility == Visibility.Visible)
                {
                    return child;
                }
            }
            return null;
        }
    }

    [MirrorVerified("Release IL")]
    protected override int VisualChildrenCount
    {
        get
        {
            int num = base.VisualChildrenCount;
            if (EnableCustomization)
            {
                num++;
            }
            return num;
        }
    }

    [MirrorVerified("Release IL")]
    static NavigationPanePanel()
    {
        LargeItemsCountProperty = DependencyProperty.Register("LargeItemsCount", typeof(int), typeof(NavigationPanePanel), new FrameworkPropertyMetadata((object)3, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsParentArrange));
        EnableCustomizationProperty = DependencyProperty.Register("EnableCustomization", typeof(bool), typeof(NavigationPanePanel), new FrameworkPropertyMetadata((object)true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
        SmallItemsHeightProperty = DependencyProperty.Register("SmallItemsHeight", typeof(double), typeof(NavigationPanePanel), new FrameworkPropertyMetadata((object)30.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsParentArrange));
        SmallItemsBackgroundProperty = DependencyProperty.Register("SmallItemsBackground", typeof(Brush), typeof(NavigationPanePanel), new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        PaneExpandedProperty = DependencyProperty.Register("PaneExpanded", typeof(bool), typeof(NavigationPanePanel), new FrameworkPropertyMetadata((object)true));
    }
}
