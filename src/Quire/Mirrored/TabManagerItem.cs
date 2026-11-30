#nullable disable

using System.Windows;
using System.Windows.Input;

namespace Quire;

public partial class TabManagerItem
{
    public static readonly RoutedEvent TabManagerItemClickedEvent;

    public WindowTabTupleData WrappedItem => (WindowTabTupleData)DataContext;

    static TabManagerItem()
    {
        UIElement.FocusableProperty.OverrideMetadata(typeof(TabManagerItem), new FrameworkPropertyMetadata(false));
        TabManagerItemClickedEvent = EventManager.RegisterRoutedEvent("TabManagerItemClickedEvent", RoutingStrategy.Bubble, typeof(TabManagerItemClickedHandler), typeof(TabManagerItem));
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        TabManagerItemClickedEventArgs args = new TabManagerItemClickedEventArgs(TabManagerItemClickedEvent, this, e);
        RaiseEvent(args);
    }

    public TabManagerItem() { }
}
