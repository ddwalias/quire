#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class BeforeDockedRoutedEventArgs : Quire.DevComponents.WpfDock.DockRoutedEventArgs
{

    public readonly bool IsFloating;

    public readonly eDockSide DockSide = eDockSide.Left;

    public readonly DockWindowGroup ReferenceDockGroup;

    public BeforeDockedRoutedEventArgs(RoutedEvent e)
        : base(e)
    {
    }

    public BeforeDockedRoutedEventArgs(RoutedEvent e, object source)
        : base(e, source)
    {
    }

    public BeforeDockedRoutedEventArgs(RoutedEvent e, object source, object dockControl, eEventActionSource actionSource, bool isFloating, eDockSide dockSide, DockWindowGroup refGroup)
        : base(e, source, dockControl, actionSource)
    {
        IsFloating = isFloating;
        DockSide = dockSide;
        ReferenceDockGroup = refGroup;
    }
}
