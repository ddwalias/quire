#nullable disable
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ButtonPanel
{
    [MirrorVerified("Release IL")]
    public virtual ButtonPanel Copy(bool deepCopy) => CloningMachine.Clone(this, deepCopy);

    [MirrorVerified("Release IL")]
    private Size MeasureDefault(Size availableSize) => MeasureDefault(availableSize, true);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty OrientationProperty;

    [MirrorVerified("Release IL")]
    public eButtonPanelOrientation Orientation { get => (eButtonPanelOrientation)base.GetValue(OrientationProperty); set => base.SetValue(OrientationProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty FixedWidthProperty;

    [MirrorVerified("Release IL")]
    public double FixedWidth { get => (double)base.GetValue(FixedWidthProperty); set => base.SetValue(FixedWidthProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty FixedHeightProperty;

    [MirrorVerified("Release IL")]
    public double FixedHeight { get => (double)base.GetValue(FixedHeightProperty); set => base.SetValue(FixedHeightProperty, value); }

    [MirrorVerified("Release IL")]
    private bool IsDesignMode => DesignerProperties.GetIsInDesignMode(this);

    private bool m_AutoLayoutEnabled = true;

    private const double HeightClosenessFactor = 1.33;

    private int m_ButtonDropDownCount;

    private Size m_LastCalculatedSize;

    private Size m_RealCalculatedSize;

    [MirrorVerified("Release IL")]
    private List<Gallery> m_Galleries = new List<Gallery>();

    [MirrorVerified("Release IL")]
    private bool HasGallery => m_Galleries.Count > 0;

    private bool IsSecondMeasurePass
    {
        get
        {
            RibbonBar ribbonBar = TemplatedParent as RibbonBar;
            if (IsItemsHost && ribbonBar != null)
            {
                return ribbonBar.IsSecondMeasurePass;
            }

            return false;
        }
    }

    static ButtonPanel()
    {
        OrientationProperty = DependencyProperty.Register("Orientation", typeof(eButtonPanelOrientation), typeof(ButtonPanel), new FrameworkPropertyMetadata(eButtonPanelOrientation.Vertical, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        FixedWidthProperty = DependencyProperty.Register("FixedWidth", typeof(double), typeof(ButtonPanel), new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        FixedHeightProperty = DependencyProperty.Register("FixedHeight", typeof(double), typeof(ButtonPanel), new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(ButtonPanel), new FrameworkPropertyMetadata(KeyboardNavigationMode.Local));
        KeyboardNavigation.TabNavigationProperty.OverrideMetadata(typeof(ButtonPanel), new FrameworkPropertyMetadata(KeyboardNavigationMode.Local));
        Control.IsTabStopProperty.OverrideMetadata(typeof(ButtonPanel), new FrameworkPropertyMetadata(false));
    }

    public ButtonPanel() { }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0 && IsDesignMode)
        {
            return new Size(32.0, 24.0);
        }

        Size size;
        if (m_AutoLayoutEnabled)
        {
            size = MeasureAutoLayout(availableSize);
        }
        else
        {
            size = MeasureDefault(availableSize);
        }

        RibbonBar ribbonBar = TemplatedParent as RibbonBar;
        if (IsItemsHost && ribbonBar != null)
        {
            ribbonBar.LastPanelMeasureSize = size;
            m_LastCalculatedSize = size;
            if (size.Width > availableSize.Width)
            {
                ribbonBar.MeasureNeedCollapse = true;
            }
        }

        return size;
    }

    private Size MeasureDefault(Size availableSize, bool childrenMeasure)
    {
        m_ButtonDropDownCount = 0;
        Size size = new Size(0.0, 0.0);
        UIElementCollection internalChildren = InternalChildren;
        int count = internalChildren.Count;
        bool horizontal = Orientation == eButtonPanelOrientation.Horizontal;
        Size measureSize = GetMeasureSize(availableSize);
        Size infiniteSize = new Size(double.PositiveInfinity, double.PositiveInfinity);
        bool hasFiniteHeight = !double.IsPositiveInfinity(availableSize.Height) && !double.IsInfinity(availableSize.Height) && !double.IsNaN(availableSize.Height);
        Size lineLimit = horizontal ? measureSize : new Size(measureSize.Height, measureSize.Width);
        Size line = new Size(0.0, 0.0);
        for (int i = 0; i < count; i++)
        {
            UIElement child = internalChildren[i];
            if (child == null || child.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            if (child is ButtonDropDown buttonDropDown)
            {
                m_ButtonDropDownCount++;
                if (childrenMeasure && buttonDropDown.AutoSizeBag != null)
                {
                    buttonDropDown.AutoSizeBag.RestoreSettings();
                    buttonDropDown.AutoSizeBag = null;
                }
            }

            if (childrenMeasure)
            {
                if (child is Gallery)
                {
                    if ((child as Gallery).IsCollapsible)
                    {
                        ((Gallery)child).IsCollapsed = false;
                        child.Measure(new Size(infiniteSize.Width, availableSize.Height));
                    }
                    else
                    {
                        child.Measure(infiniteSize);
                    }
                }
                else
                {
                    child.Measure(infiniteSize);
                }
            }

            Size childSize = horizontal ? child.DesiredSize : new Size(child.DesiredSize.Height, child.DesiredSize.Width);
            childSize.Width = Math.Round(childSize.Width);
            childSize.Height = Math.Round(childSize.Height);
            if (LayoutHelpers.GreaterThan(line.Width + childSize.Width, lineLimit.Width))
            {
                size.Height += line.Height;
                size.Width = Math.Max(size.Width, line.Width);
                line = childSize;
                continue;
            }

            line.Width += childSize.Width;
            if (LayoutHelpers.GreaterThan(childSize.Height, line.Height))
            {
                line.Height = childSize.Height;
            }
        }

        size.Height += line.Height;
        size.Width = Math.Max(line.Width, size.Width);
        Size result = horizontal ? size : new Size(size.Height, size.Width);
        m_RealCalculatedSize = result;
        if (hasFiniteHeight)
        {
            result.Height = availableSize.Height;
        }

        return result;
    }

    private void CreatePropertyBag(ButtonDropDown b)
    {
        if (b.AutoSizeBag != null)
        {
            return;
        }

        ElementAutoSizeBag elementAutoSizeBag = AutoSizeBagFactory.CreateAutoSizeBag(b);
        elementAutoSizeBag.RecordSetting(b);
        b.AutoSizeBag = elementAutoSizeBag;
    }

    private Size MeasureAutoLayout(Size availableSize)
    {
        if (!IsSecondMeasurePass || (m_ButtonDropDownCount < 2 && !HasGallery))
        {
            return MeasureDefault(availableSize);
        }

        Size wideSize = new Size(1000.0, availableSize.Height);
        UIElementCollection internalChildren = InternalChildren;
        int lastIndex = internalChildren.Count - 1;
        double remainingHeight = availableSize.Height;
        int collapsedCount = 0;
        List<ButtonDropDown> smallButtons = new List<ButtonDropDown>(lastIndex);
        if (HasGallery)
        {
            foreach (Gallery gallery in m_Galleries)
            {
                if (RibbonBar.GetMinAutoSizeHint(gallery) == eAutoSizeHint.NoAutoSize || gallery.Visibility != Visibility.Visible || !double.IsNaN(gallery.Width))
                {
                    continue;
                }

                double spareWidth = availableSize.Width - DesiredSize.Width;
                double galleryWidth = gallery.DesiredSize.Width + spareWidth;
                if (gallery.MinWidth > 0.0)
                {
                    galleryWidth = Math.Max(galleryWidth, gallery.MinWidth);
                }
                else
                {
                    galleryWidth = Math.Max(galleryWidth, gallery.GetMinContainerWidth() + gallery.DesiredSize.Width - gallery.PanelWidth);
                }

                gallery.Measure(new Size(galleryWidth, availableSize.Height));
                Size size = MeasureDefault(availableSize, childrenMeasure: false);
                if (size.Width <= availableSize.Width || LayoutHelpers.IsClose(size.Width, availableSize.Width))
                {
                    return size;
                }
            }
        }

        for (int i = lastIndex; i >= 0; i--)
        {
            if (internalChildren[i] is not ButtonDropDown buttonDropDown)
            {
                internalChildren[i].Measure(wideSize);
                continue;
            }

            eAutoSizeHint minAutoSizeHint = RibbonBar.GetMinAutoSizeHint(buttonDropDown);
            if (minAutoSizeHint == eAutoSizeHint.NoAutoSize)
            {
                buttonDropDown.Measure(wideSize);
            }
            else if ((buttonDropDown.ImagePosition == eButtonImagePosition.Top || buttonDropDown.ImagePosition == eButtonImagePosition.Bottom) && buttonDropDown.HasImage && buttonDropDown.PartVisibility == eButtonPartVisibility.ImageAndHeader && buttonDropDown.HasHeader)
            {
                CreatePropertyBag(buttonDropDown);
                if (minAutoSizeHint == eAutoSizeHint.Small)
                {
                    smallButtons.Add(buttonDropDown);
                }

                buttonDropDown.ImagePosition = eButtonImagePosition.Left;
                buttonDropDown.UseSmallImage = true;
                if (buttonDropDown.ExpandPosition == eExpandPosition.Bottom || buttonDropDown.ExpandPosition == eExpandPosition.Top)
                {
                    buttonDropDown.ExpandPosition = eExpandPosition.Right;
                }

                buttonDropDown.Measure(wideSize);
                collapsedCount++;
                if (remainingHeight != double.PositiveInfinity)
                {
                    remainingHeight -= buttonDropDown.DesiredSize.Height;
                }

                if (collapsedCount == 3 || LayoutHelpers.GreaterThan(0.0, remainingHeight) || i == 0)
                {
                    collapsedCount = 0;
                    remainingHeight = availableSize.Height;
                    Size size = MeasureDefault(availableSize, childrenMeasure: false);
                    if (size.Width <= availableSize.Width || LayoutHelpers.IsClose(size.Width, availableSize.Width) || (i == 0 && smallButtons.Count == 0))
                    {
                        return size;
                    }
                }

                wideSize.Width++;
            }
            else if (minAutoSizeHint == eAutoSizeHint.Small && (buttonDropDown.ImagePosition == eButtonImagePosition.Left || buttonDropDown.ImagePosition == eButtonImagePosition.Right) && buttonDropDown.HasImage && buttonDropDown.PartVisibility == eButtonPartVisibility.ImageAndHeader && buttonDropDown.HasHeader)
            {
                smallButtons.Add(buttonDropDown);
            }
            else if (buttonDropDown is Gallery)
            {
                buttonDropDown.Measure(new Size(double.PositiveInfinity, wideSize.Height));
            }
            else
            {
                buttonDropDown.Measure(wideSize);
            }
        }

        if (HasGallery)
        {
            foreach (Gallery gallery in m_Galleries)
            {
                if (gallery.Visibility != Visibility.Visible || !gallery.IsCollapsible)
                {
                    continue;
                }

                gallery.IsCollapsed = true;
                gallery.Measure(wideSize);
                Size size = MeasureDefault(availableSize, childrenMeasure: false);
                if (size.Width <= availableSize.Width || LayoutHelpers.IsClose(size.Width, availableSize.Width))
                {
                    return size;
                }
            }
        }

        if (smallButtons.Count == 0)
        {
            return MeasureDefault(availableSize, childrenMeasure: false);
        }

        remainingHeight = availableSize.Height;
        collapsedCount = 0;
        lastIndex = smallButtons.Count - 1;
        for (int i = 0; i <= lastIndex; i++)
        {
            ButtonDropDown buttonDropDown = smallButtons[i];
            CreatePropertyBag(buttonDropDown);
            buttonDropDown.PartVisibility = eButtonPartVisibility.ImageOnly;
            buttonDropDown.Measure(wideSize);
            collapsedCount++;
            if (remainingHeight != double.PositiveInfinity)
            {
                remainingHeight -= buttonDropDown.DesiredSize.Height;
            }

            Size size = MeasureDefault(availableSize, childrenMeasure: false);
            if (size.Width <= availableSize.Width || LayoutHelpers.IsClose(size.Width, availableSize.Width) || i == lastIndex)
            {
                return size;
            }

            wideSize.Width++;
        }

        if (IsItemsHost && TemplatedParent is RibbonBar)
        {
            ((RibbonBar)TemplatedParent).MeasureNeedCollapse = true;
        }

        return m_LastCalculatedSize;
    }

    private Size GetMeasureSize(Size availableSize)
    {
        double fixedWidth = FixedWidth;
        double fixedHeight = FixedHeight;
        Size result = availableSize;
        if (!double.IsNaN(fixedWidth) && !LayoutHelpers.IsZero(fixedWidth))
        {
            result.Width = fixedWidth;
        }

        if (!double.IsNaN(fixedHeight) && !LayoutHelpers.IsZero(fixedHeight))
        {
            result.Height = fixedHeight;
        }

        return result;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count == 0 && IsDesignMode)
        {
            return finalSize;
        }

        return ArrangeInternal(new Rect(finalSize));
    }

    private bool GetResizeGallery(UIElement elem)
    {
        if (elem is Gallery && ((Gallery)elem).IsCollapsible && !((Gallery)elem).IsCollapsed)
        {
            return true;
        }

        return false;
    }

    protected virtual Size ArrangeInternal(Rect finalRect)
    {
        UIElementCollection internalChildren = InternalChildren;
        int lastIndex = internalChildren.Count - 1;
        Size size = finalRect.Size;
        bool horizontal = Orientation == eButtonPanelOrientation.Horizontal;
        Size lineSize = new Size(0.0, 0.0);
        int lineStart = 0;
        int lineEnd = 0;
        Point location = finalRect.Location;
        bool useLineSize = HorizontalAlignment == HorizontalAlignment.Stretch;
        if (VerticalAlignment == VerticalAlignment.Center)
        {
            location.Y += (size.Height - m_RealCalculatedSize.Height) / 2.0;
        }
        else if (VerticalAlignment == VerticalAlignment.Bottom)
        {
            location.Y += size.Height - m_RealCalculatedSize.Height;
        }

        for (int i = 0; i <= lastIndex; i++)
        {
            UIElement uIElement = internalChildren[i];
            if (uIElement == null)
            {
                continue;
            }

            Size childSize = new Size(Math.Round(uIElement.DesiredSize.Width), Math.Round(uIElement.DesiredSize.Height));
            if (GetResizeGallery(uIElement))
            {
                childSize.Height = size.Height;
            }

            if ((horizontal && LayoutHelpers.GreaterThan(lineSize.Width + childSize.Width, size.Width)) || (!horizontal && LayoutHelpers.GreaterThan(lineSize.Height + childSize.Height, size.Height)))
            {
                lineEnd = i - 1;
                if (!horizontal && lineEnd - lineStart == 0 && lineSize.Height * 1.33 >= size.Height)
                {
                    lineSize.Height = size.Height;
                }

                ArrangeSingleLine(location, lineStart, lineEnd, lineSize, horizontal, useLineSize);
                if (horizontal)
                {
                    location.Y += lineSize.Height;
                }
                else
                {
                    location.X += lineSize.Width;
                }

                lineStart = i;
                lineEnd = i;
                lineSize = new Size(0.0, 0.0);
            }

            if (horizontal)
            {
                lineSize.Width += childSize.Width;
                lineSize.Height = Math.Max(childSize.Height, lineSize.Height);
            }
            else
            {
                lineSize.Height += childSize.Height;
                lineSize.Width = Math.Max(childSize.Width, lineSize.Width);
            }
        }

        if (lineStart <= lastIndex)
        {
            if (!horizontal && lineEnd - lineStart == 0 && lineSize.Height * 1.33 >= size.Height)
            {
                lineSize.Height = size.Height;
            }

            ArrangeSingleLine(location, lineStart, lastIndex, lineSize, horizontal, useLineSize);
        }

        return size;
    }

    private void ArrangeSingleLine(Point currentLocation, int lineStart, int lineEnd, Size lineSize, bool horizontal, bool useLineSize)
    {
        UIElementCollection internalChildren = InternalChildren;
        for (int i = lineStart; i <= lineEnd; i++)
        {
            UIElement uIElement = internalChildren[i];
            if (uIElement == null)
            {
                continue;
            }

            Rect finalRect = Rect.Empty;
            if (horizontal)
            {
                finalRect = new Rect(currentLocation.X, currentLocation.Y, uIElement.DesiredSize.Width, useLineSize ? lineSize.Height : uIElement.DesiredSize.Height);
                if (GetResizeGallery(uIElement))
                {
                    finalRect.Height = lineSize.Height;
                }

                currentLocation.X += finalRect.Width;
            }
            else
            {
                finalRect = new Rect(currentLocation.X, currentLocation.Y, useLineSize ? lineSize.Width : uIElement.DesiredSize.Width, uIElement.DesiredSize.Height);
                if (lineEnd - lineStart == 0 && uIElement.DesiredSize.Height * 1.33 >= lineSize.Height)
                {
                    finalRect.Height = lineSize.Height;
                }

                if (GetResizeGallery(uIElement))
                {
                    finalRect.Height = lineSize.Height;
                }

                currentLocation.Y += finalRect.Height;
            }

            finalRect.Width = Math.Round(finalRect.Width);
            finalRect.Height = Math.Round(finalRect.Height);
            uIElement.Arrange(finalRect);
        }
    }

    protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
    {
        base.OnVisualChildrenChanged(visualAdded, visualRemoved);
        if (visualRemoved is ButtonDropDown)
        {
            ButtonDropDown buttonDropDown = visualRemoved as ButtonDropDown;
            if (buttonDropDown.AutoSizeBag != null)
            {
                buttonDropDown.AutoSizeBag.RestoreSettings();
                buttonDropDown.AutoSizeBag = null;
            }

            if (buttonDropDown is Gallery)
            {
                m_Galleries.Remove(buttonDropDown as Gallery);
            }
        }
        else if (visualAdded is Gallery)
        {
            m_Galleries.Add(visualAdded as Gallery);
        }
    }
}
