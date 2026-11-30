#nullable disable
using System.Windows;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class QatOverflowPanel
{
    [MirrorVerified("Release IL")]
    protected override UIElementCollection CreateUIElementCollection(FrameworkElement logicalParent)
    {
        return new UIElementCollection(this, (TemplatedParent == null) ? logicalParent : null);
    }

    [MirrorVerified("Release IL")]
    public QatOverflowPanel() { }
}
