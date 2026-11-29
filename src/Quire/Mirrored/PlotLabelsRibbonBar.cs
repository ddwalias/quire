#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class PlotLabelsRibbonBar
{
    public PlotLabelsRibbonBar() => InitializeComponent();

    internal ButtonEx Part_PlotLabelsRibbonBar_PlotTitle;

    internal ButtonEx Part_PlotLabelsRibbonBar_AxisTitle;

    internal ButtonDropDown Part_PlotLabelsRibbonBar_Markers;

    internal ButtonDropDown Part_PlotMarkersRibbonBar_AddVerticalMarker;

    internal ButtonDropDown Part_PlotMarkersRibbonBar_AddHorizontalMarker;

    internal ButtonDropDown Part_PlotMarkersRibbonBar_Delete;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/plots/plotlabelsribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_PlotLabelsRibbonBar_PlotTitle = (ButtonEx)target;
                break;
            case 2:
                Part_PlotLabelsRibbonBar_AxisTitle = (ButtonEx)target;
                break;
            case 3:
                Part_PlotLabelsRibbonBar_Markers = (ButtonDropDown)target;
                break;
            case 4:
                Part_PlotMarkersRibbonBar_AddVerticalMarker = (ButtonDropDown)target;
                break;
            case 5:
                Part_PlotMarkersRibbonBar_AddHorizontalMarker = (ButtonDropDown)target;
                break;
            case 6:
                Part_PlotMarkersRibbonBar_Delete = (ButtonDropDown)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
