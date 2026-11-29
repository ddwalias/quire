#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class PlotAxesRibbonBar
{
    public PlotAxesRibbonBar() => InitializeComponent();

    internal PlotAxesRibbonBar Part_PlotAxesRibbonBar;

    internal ButtonEx Part_PlotAxesRibbonBar_ToggleLogScaling;

    internal ButtonEx Part_PlotAxesRibbonBar_CrossedAtOrigin;

    internal ButtonEx Part_PlotAxesRibbonBar_ShowTicks;

    internal ButtonEx Part_PlotAxesRibbonBar_ShowValues;

    internal ButtonEx Part_PlotAxesRibbonBar_ShowGridLines;

    internal ButtonDropDown Part_PlotAxesRibbonBar_GridLineColor;

    internal ColorPicker GridLineColorPicker;

    internal ButtonEx Part_PlotAxesRibbonBar_ShowAxisExpressions;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/plots/plotaxesribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_PlotAxesRibbonBar = (PlotAxesRibbonBar)target;
                break;
            case 2:
                Part_PlotAxesRibbonBar_ToggleLogScaling = (ButtonEx)target;
                break;
            case 3:
                Part_PlotAxesRibbonBar_CrossedAtOrigin = (ButtonEx)target;
                break;
            case 4:
                Part_PlotAxesRibbonBar_ShowTicks = (ButtonEx)target;
                break;
            case 5:
                Part_PlotAxesRibbonBar_ShowValues = (ButtonEx)target;
                break;
            case 6:
                Part_PlotAxesRibbonBar_ShowGridLines = (ButtonEx)target;
                break;
            case 7:
                Part_PlotAxesRibbonBar_GridLineColor = (ButtonDropDown)target;
                break;
            case 8:
                GridLineColorPicker = (ColorPicker)target;
                break;
            case 9:
                Part_PlotAxesRibbonBar_ShowAxisExpressions = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
