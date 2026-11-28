#nullable disable
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

internal partial class DockHintWindow
{
    [MirrorVerified("Release IL")]
    internal UIElement GetElementToAdorn() => base.GetTemplateChild("PART_ContentPresenter") as UIElement;

    [MirrorVerified("Release IL")]
    public DockHintWindow() { }

    [MirrorVerified("Release IL")]
    internal AdornerLayer GetAdornerLayer()
    {
        if (GetTemplateChild("PART_ContentPresenter") is Visual visual)
        {
            return AdornerLayer.GetAdornerLayer(visual);
        }

        return null;
    }
}
