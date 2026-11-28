using System.Windows;

namespace Quire.DevComponents.WpfRibbon;

internal partial class PaneItemDescription
{
    private PaneItem _PaneItem;

    private object _Header;

    private bool _IsVisible = true;

    public PaneItem PaneItem
    {
        get
        {
            return _PaneItem;
        }
        set
        {
            if (_PaneItem != value)
            {
                _PaneItem = value;
            }
        }
    }

    public object Header
    {
        get
        {
            return _Header;
        }
        set
        {
            if (_Header != value)
            {
                _Header = value;
            }
        }
    }

    public bool IsVisible
    {
        get
        {
            return _IsVisible;
        }
        set
        {
            if (_IsVisible != value)
            {
                _IsVisible = value;
            }
        }
    }

    public PaneItemDescription(PaneItem paneItem)
    {
        PaneItem = paneItem;
        Header = CloningMachine.GetObjectCopy(paneItem.Header, deepCopy: false);
        IsVisible = paneItem.Visibility == Visibility.Visible;
    }
}
