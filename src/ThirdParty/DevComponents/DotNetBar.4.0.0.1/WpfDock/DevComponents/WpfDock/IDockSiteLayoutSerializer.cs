#nullable disable
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial interface IDockSiteLayoutSerializer
{
    [MirrorVerified("Release IL")]
    string SaveLayout(DockSite ds);

    [MirrorVerified("Release IL")]
    void LoadLayout(DockSite ds, string layout);
}
