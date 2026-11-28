#nullable disable
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial interface ITabManager
{
    [MirrorVerified("Release IL")]
    void MoveCurrentTabToIndex(int targetId);

    [MirrorVerified("Release IL")]
    int GetTabIndexForWindow(DockWindow wnd);
}
