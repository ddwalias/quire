#nullable disable

using System.ComponentModel;
using System.Runtime.CompilerServices;
using Quire.DevComponents.WpfDock;

namespace Quire;

public partial class WindowTabTupleData : INotifyPropertyChanged
{
    private int _order;

    public DockWindow Wnd { get; private set; }

    public string Header => Wnd.Header as string;

    public int Order
    {
        get
        {
            return _order;
        }
        set
        {
            if (_order == value)
            {
                return;
            }

            _order = value;
            OnPropertyChanged("Order");
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public WindowTabTupleData(DockWindow wnd, int order)
    {
        Wnd = wnd;
        Order = order;
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
