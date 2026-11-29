using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

using System.Windows.Controls;
using Quire.Controls.Core;

namespace Quire;

public partial class CalculationWarningRibbonBar
{
    public static readonly DependencyProperty WarningsTypesFilterProperty = DependencyProperty.Register(
        "WarningsTypesFilter",
        typeof(WarningsTypesToShow),
        typeof(CalculationWarningRibbonBar),
        new PropertyMetadata((object)WarningsTypesToShow.None));

    public CalculationWarningRibbonBar() => InitializeComponent();

    public WarningsTypesToShow WarningsTypesFilter
    {
        get
        {
            return (WarningsTypesToShow)GetValue(WarningsTypesFilterProperty);
        }
        set
        {
            SetValue(WarningsTypesFilterProperty, value);
        }
    }

    public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

    internal GroupPanel SystemRedefinitionWarningsGroup;

    internal GroupPanel UserRedefinitionWarningsGroup;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/calculationwarningribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                SystemRedefinitionWarningsGroup = (GroupPanel)target;
                break;
            case 2:
                UserRedefinitionWarningsGroup = (GroupPanel)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
