#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class SourceRoutedEventArgs : System.Windows.RoutedEventArgs
{

    public eEventActionSource EventActionSource = eEventActionSource.Code;

    public SourceRoutedEventArgs()
    {
    }

    public SourceRoutedEventArgs(RoutedEvent e)
        : base(e)
    {
    }

    public SourceRoutedEventArgs(RoutedEvent e, object source)
        : base(e, source)
    {
    }
}
