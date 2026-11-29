#nullable disable
using System.Windows;
using Quire.DevComponents.WpfDock.Primitives;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

internal partial class DragWindow
{
    [MirrorVerified("Release IL")]
    public DragWindow() { }

    internal Point DisplayOffset;

    internal Size FloatingSize;

    static DragWindow()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DragWindow), new FrameworkPropertyMetadata(typeof(DragWindow)));
    }
}
