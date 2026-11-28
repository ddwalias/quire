#nullable disable
using System.ComponentModel;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockSiteDesignExtension
{
    [MirrorVerified("Release IL")]
    private DockSite _DockSite;

    [MirrorVerified("Release IL")]
    public DockSiteDesignExtension(DockSite dockSite)
    {
        _DockSite = dockSite;
    }

    public void StartWindowDrag(DockWindowGroup dockWindowGroup, bool dragSelectedTabOnly, eEventActionSource actionSource, IDockOperations dockOperations)
    {
        _DockSite.DockOperations = dockOperations;
        _DockSite.StartDockWindowDrag(dockWindowGroup, dragSelectedTabOnly, actionSource);
        _DockSite.AfterDocked += DockSiteAfterDocked;
    }

    private void DockSiteAfterDocked(object sender, DockRoutedEventArgs e)
    {
        _DockSite.DockOperations = null;
        _DockSite.AfterDocked -= DockSiteAfterDocked;
        _DockSite = null;
    }
}
