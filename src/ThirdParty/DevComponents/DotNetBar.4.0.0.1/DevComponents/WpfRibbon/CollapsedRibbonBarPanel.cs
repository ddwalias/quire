#nullable disable
using System.Windows;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class CollapsedRibbonBarPanel
{
    [MirrorVerified("Release IL")]
    public CollapsedRibbonBarPanel() { }

    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size availableSize)
    {
        Children.Clear();
        CollapsedRibbonBarButton button = TemplatedParent as CollapsedRibbonBarButton;
        if (button != null && button.AttachedRibbonBar != null)
        {
            RibbonBar ribbonBar = button.AttachedRibbonBar;
            Children.Add(ribbonBar);
            ribbonBar.Measure(new Size(double.PositiveInfinity, ribbonBar.DesiredSize.Height));
            return ribbonBar.DesiredSize;
        }

        return base.MeasureOverride(availableSize);
    }

    [MirrorVerified("Release IL")]
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count != 1)
        {
            return finalSize;
        }
        (Children[0] as RibbonBar).Arrange(new Rect(finalSize));
        return finalSize;
    }

    [MirrorVerified("Release IL")]
    protected override UIElementCollection CreateUIElementCollection(FrameworkElement logicalParent)
    {
        return new UIElementCollection(this, (TemplatedParent == null) ? logicalParent : null);
    }
}
