#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class CollapsedRibbonBarControl
{
    [MirrorVerified("Release IL")]
    public CollapsedRibbonBarControl() { }

    [MirrorVerified("Release IL")]
    internal CollapsedRibbonBarButton CreateButton()
    {
        CollapsedRibbonBarButton collapsedRibbonBarButton = new CollapsedRibbonBarButton();
        collapsedRibbonBarButton.Role = eButtonRole.DropDown;
        Header = collapsedRibbonBarButton;
        return collapsedRibbonBarButton;
    }

    [MirrorVerified("Release IL")]
    static CollapsedRibbonBarControl()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CollapsedRibbonBarControl), new FrameworkPropertyMetadata((object)typeof(CollapsedRibbonBarControl)));
    }
}
