#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class PlotTraceStylesRibbonBar
{
    public PlotTraceStylesRibbonBar() => InitializeComponent();

    internal ColorPicker TraceColorPicker;

    internal ColorPicker SurfaceColorPicker;

    internal ButtonEx Part_PlotTraceStylesRibbonBar_Display_Background_Paper;

    internal ButtonEx Part_PlotTraceStylesRibbonBar_Display_Background_Transparent;

    internal ButtonEx Part_PlotTraceStylesRibbonBar_Display_Background_White;

    internal ButtonEx Part_PlotTraceStylesRibbonBar_Display_Background_Gray;

    internal ButtonEx Part_PlotTraceStylesRibbonBar_ShowContourValues;

    internal ButtonEx Part_PlotTraceStylesRibbonBar_PerspectiveCamera;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/plots/plottracestylesribbonbar.xaml", UriKind.Relative);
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
                TraceColorPicker = (ColorPicker)target;
                break;
            case 2:
                SurfaceColorPicker = (ColorPicker)target;
                break;
            case 3:
                Part_PlotTraceStylesRibbonBar_Display_Background_Paper = (ButtonEx)target;
                break;
            case 4:
                Part_PlotTraceStylesRibbonBar_Display_Background_Transparent = (ButtonEx)target;
                break;
            case 5:
                Part_PlotTraceStylesRibbonBar_Display_Background_White = (ButtonEx)target;
                break;
            case 6:
                Part_PlotTraceStylesRibbonBar_Display_Background_Gray = (ButtonEx)target;
                break;
            case 7:
                Part_PlotTraceStylesRibbonBar_ShowContourValues = (ButtonEx)target;
                break;
            case 8:
                Part_PlotTraceStylesRibbonBar_PerspectiveCamera = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
