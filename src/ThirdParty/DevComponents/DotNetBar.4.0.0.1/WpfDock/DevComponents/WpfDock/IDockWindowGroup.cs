#nullable disable
using System.Collections.Generic;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial interface IDockWindowGroup
{
    [MirrorVerified("Release IL")]
    IEnumerable<DockWindow> WindowItems { get; }

    [MirrorVerified("Release IL")]
    int WindowsCount { get; }

    [MirrorVerified("Release IL")]
    DockWindow SelectedWindow { get; set; }

    [MirrorVerified("Release IL")]
    event SelectionChangedEventHandler SelectionChanged;

    [MirrorVerified("Release IL")]
    void AddDockWindow(DockWindow wnd);

    [MirrorVerified("Release IL")]
    void RemoveDockWindow(DockWindow wnd);

    [MirrorVerified("Release IL")]
    void MoveCurrentTabToIndex(int index);

    [MirrorVerified("Release IL")]
    int GetTabIndexForWindow(DockWindow wnd);

    [MirrorVerified("Release IL")]
    void SelectDifferentTab();
}
