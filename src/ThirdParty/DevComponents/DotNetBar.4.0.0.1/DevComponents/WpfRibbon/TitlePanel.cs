#nullable disable
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class TitlePanel
{
    [MirrorVerified("Release IL")]
    private double m_TitleChromeHeight;

    [MirrorVerified("Release IL")]
    private double GetContextGroupHeight() => m_TitleChromeHeight + 20.0;

    [MirrorVerified("Release IL")]
    public TitlePanel() { }

    [MirrorVerified("Release IL")]
    private double m_TabXPosition;

    [MirrorVerified("Release IL")]
    internal double TabXPosition { get => m_TabXPosition; set => m_TabXPosition = value; }

    [MirrorVerified("Release IL")]
    private double m_QatRightPosition;

    [MirrorVerified("Release IL")]
    internal double QatRightPosition { get => m_QatRightPosition; set => m_QatRightPosition = value; }

    [MirrorVerified("Release IL")]
    internal double TitleChromeHeight { get => m_TitleChromeHeight; set => m_TitleChromeHeight = value; }

    partial class RectWidthComparer
    {
        [MirrorVerified("Release IL")]
        public RectWidthComparer() { }

        [MirrorVerified("Release IL")]
        public int Compare(Rect x, Rect y) => (int)(x.Width - y.Width);
    }

    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size availableSize)
    {
        UIElementCollection internalChildren = InternalChildren;
        Size result = default;
        foreach (UIElement item in internalChildren)
        {
            if (item is ContextGroup contextGroup)
            {
                if (!contextGroup.IsOneTabVisible)
                {
                    if (contextGroup.Visibility != Visibility.Collapsed)
                    {
                        contextGroup.Visibility = Visibility.Collapsed;
                    }
                    continue;
                }
                if (contextGroup.Visibility != Visibility.Visible)
                {
                    contextGroup.Visibility = Visibility.Visible;
                }
                Size groupAvailableSize = new Size(0.0, Math.Min(GetContextGroupHeight(), availableSize.Height));
                foreach (RibbonTab linkedTab in contextGroup.LinkedTabs)
                {
                    groupAvailableSize.Width += linkedTab.DesiredSize.Width;
                }
                contextGroup.Measure(groupAvailableSize);
                Size groupSize = contextGroup.DesiredSize;
                result.Width += groupSize.Width;
                if (groupSize.Height > result.Height)
                {
                    result.Height = groupSize.Height;
                }
            }
            else
            {
                item.Measure(new Size(double.PositiveInfinity, availableSize.Height));
                result.Width += item.DesiredSize.Width;
                result.Height = Math.Max(item.DesiredSize.Height, result.Height);
            }
        }
        if (availableSize.Width < double.PositiveInfinity)
        {
            result.Width = availableSize.Width;
        }
        return result;
    }

    [MirrorVerified("Release IL")]
    private bool IsTabVisible(RibbonTab tab)
    {
        if (tab.Visibility != Visibility.Visible)
        {
            return false;
        }

        UIElement parent = VisualTreeHelper.GetParent(tab) as UIElement;
        if (parent != null && parent.Visibility != Visibility.Visible)
        {
            return false;
        }

        return true;
    }

    [MirrorVerified("Release IL")]
    protected override Size ArrangeOverride(Size finalSize)
    {
        UIElementCollection internalChildren = InternalChildren;
        Rect bounds = new Rect(finalSize);
        List<Rect> availableArea = new List<Rect>(internalChildren.Count * 2);
        availableArea.Add(bounds);
        List<UIElement> looseChildren = new List<UIElement>(internalChildren.Count);
        foreach (UIElement child in internalChildren)
        {
            ContextGroup contextGroup = child as ContextGroup;
            if (child.Visibility != Visibility.Visible)
            {
                continue;
            }
            if (contextGroup == null)
            {
                looseChildren.Add(child);
                continue;
            }
            Rect groupArea = default;
            foreach (RibbonTab linkedTab in contextGroup.LinkedTabs)
            {
                if (!IsTabVisible(linkedTab))
                {
                    continue;
                }
                Rect layoutSlot = LayoutInformation.GetLayoutSlot(linkedTab);
                layoutSlot.X -= m_QatRightPosition - m_TabXPosition;
                if (layoutSlot.X >= 0.0 && layoutSlot.Right <= bounds.Right)
                {
                    Rect tabArea = new Rect(layoutSlot.X, 0.0, layoutSlot.Width, GetContextGroupHeight());
                    if (groupArea.Width == 0.0)
                    {
                        groupArea = tabArea;
                    }
                    else
                    {
                        groupArea.Union(tabArea);
                    }
                }
            }
            if (!LayoutHelpers.IsEmpty(groupArea))
            {
                contextGroup.Arrange(groupArea);
                ExcludeArea(availableArea, groupArea);
            }
            else if (contextGroup.Visibility != Visibility.Hidden)
            {
                contextGroup.Visibility = Visibility.Hidden;
            }
        }
        availableArea.Sort(new RectWidthComparer());
        foreach (UIElement looseChild in looseChildren)
        {
            if (availableArea.Count == 0)
            {
                break;
            }
            if (looseChild.Visibility == Visibility.Visible)
            {
                looseChild.Arrange(availableArea[availableArea.Count - 1]);
                availableArea.RemoveAt(availableArea.Count - 1);
            }
        }
        return finalSize;
    }

    [MirrorVerified("Release IL")]
    private void ExcludeArea(List<Rect> availableArea, Rect tabsArea)
    {
        int i = 0;
        for (int num = availableArea.Count - 1; i <= num; i++)
        {
            Rect area = availableArea[i];
            if (!area.IntersectsWith(tabsArea))
            {
                continue;
            }
            Rect leftArea = new Rect(area.X, area.Y, Math.Max(0.0, tabsArea.X - area.X), area.Height);
            Rect rightArea = new Rect(tabsArea.Right, area.Y, Math.Max(0.0, area.Right - tabsArea.Right), area.Height);
            bool flag = false;
            if (LayoutHelpers.GreaterThan(leftArea.Width, 0.0) && !LayoutHelpers.IsZero(leftArea.Width))
            {
                availableArea[i] = leftArea;
                flag = true;
            }
            if (LayoutHelpers.GreaterThan(rightArea.Width, 0.0) && !LayoutHelpers.IsZero(rightArea.Width))
            {
                if (flag)
                {
                    availableArea.Add(rightArea);
                }
                else
                {
                    availableArea[i] = rightArea;
                }
            }
        }
    }
}
