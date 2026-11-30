#nullable disable
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class GalleryWrapPanel
{
    [MirrorVerified("Release IL")]
    protected override UIElementCollection CreateUIElementCollection(FrameworkElement logicalParent) => new UIElementCollection(this, null);

    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size constraint)
    {
        if (double.IsPositiveInfinity(constraint.Width))
        {
            Gallery gallery = null;
            if (TemplatedParent is Gallery)
            {
                gallery = TemplatedParent as Gallery;
            }
            else if (Parent is Panel && ((Panel)Parent).TemplatedParent is Gallery)
            {
                gallery = ((Panel)Parent).TemplatedParent as Gallery;
            }
            else if (TemplatedParent is ItemsPresenter itemsPresenter && itemsPresenter.TemplatedParent is Gallery)
            {
                gallery = itemsPresenter.TemplatedParent as Gallery;
            }
            if (gallery != null)
            {
                if (gallery.IsCollapsed)
                {
                    constraint.Width = 200.0;
                }
                else
                {
                    constraint.Width = gallery.InternalItemsPanel.ActualWidth + 20.0;
                }
            }
        }
        return base.MeasureOverride(constraint);
    }

    [MirrorVerified("Release IL")]
    protected override Size ArrangeOverride(Size finalSize)
    {
        Size result = base.ArrangeOverride(finalSize);
        if (double.IsNaN(Width) && (!(Parent is Panel) || double.IsNaN(((Panel)Parent).Width)))
        {
            Width = finalSize.Width + 2.0;
        }
        return result;
    }

    [MirrorVerified("Release IL")]
    public GalleryWrapPanel() { }
}
