#nullable disable
using System.Collections.Generic;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial interface ITabSelector
{
    [MirrorVerified("Release IL")]
    int SelectedViewIndex { get; set; }

    [MirrorVerified("Release IL")]
    IList<UIElement> ViewItems { get; }
}
