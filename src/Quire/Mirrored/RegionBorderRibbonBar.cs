#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class RegionBorderRibbonBar
{
    internal ButtonEx Part_RegionBorderRibbonBar_ShowBorder;

    internal ButtonEx Part_RegionBorderRibbonBar_SolveBlockLabels;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/regionborderribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_RegionBorderRibbonBar_ShowBorder = (ButtonEx)target;
                break;
            case 2:
                Part_RegionBorderRibbonBar_SolveBlockLabels = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
