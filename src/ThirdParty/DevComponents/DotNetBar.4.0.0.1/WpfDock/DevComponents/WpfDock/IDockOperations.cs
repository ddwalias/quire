#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial interface IDockOperations
{
    [MirrorVerified("Release IL")]
    void BeginDockOperation(bool isFloatWindowOperation);

    [MirrorVerified("Release IL")]
    DockWindowGroup TearOffSelectedDockWindow(DockWindowGroup currentGroup);

    [MirrorVerified("Release IL")]
    void DockWindow(DockWindowGroup dragDockWindowGroup, eDockSide dockSide, bool fullSize);

    [MirrorVerified("Release IL")]
    void DockWindow(DockWindowGroup dragDockWindowGroup, UIElement mouseOverElement, eDockSide dockSide);

    [MirrorVerified("Release IL")]
    void FloatWindow(DockWindowGroup dragDockWindowGroup, Rect floatingRect);

    [MirrorVerified("Release IL")]
    void EndDockOperation();
}
