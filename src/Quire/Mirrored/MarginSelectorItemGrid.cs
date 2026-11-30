using System.ComponentModel;
using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using Quire.Controls.Core;

namespace Quire;

public partial class MarginSelectorItemGrid
{
    public string Header
    {
        get => _header;
        set
        {
            if (value == _header)
            {
                return;
            }

            _header = value;
            OnPropertyChanged("Header");
        }
    }

    public global::System.Windows.Media.ImageSource ImageSource
    {
        get => _imageSource;
        set
        {
            if (value == _imageSource)
            {
                return;
            }

            _imageSource = value;
            OnPropertyChanged("ImageSource");
        }
    }

    protected virtual void OnPropertyChanged(string propertyName = default)
    {
        PropertyChanged?.Invoke(this, new global::System.ComponentModel.PropertyChangedEventArgs(propertyName));
    }

    private string _header;

    private ImageSource _imageSource;

    public static readonly DependencyProperty PageSizeUnitsProperty = DependencyProperty.Register("PageSizeUnits", typeof(PageSizeUnits), typeof(MarginSelectorItemGrid));

    public PageSizeUnits PageSizeUnits
    {
        get
        {
            return (PageSizeUnits)GetValue(PageSizeUnitsProperty);
        }
        set
        {
            SetValue(PageSizeUnitsProperty, value);
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public MarginSelectorItemGrid()
    {
        InitializeComponent();
    }

    internal MarginSelectorItemGrid _this;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/marginselectoritemgrid.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            _this = (MarginSelectorItemGrid)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }
}
