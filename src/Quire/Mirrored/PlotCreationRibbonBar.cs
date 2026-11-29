#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class PlotCreationRibbonBar
{
    public PlotCreationRibbonBar() => InitializeComponent();

    internal PlotCreationRibbonBar Part_PlotCreationRibbonBar;

    internal ButtonEx Part_PlotCreationRibbonBar_XYPlot;

    internal ButtonEx Part_PlotCreationRibbonBar_InsertPolarPlot;

    internal ButtonEx Part_PlotCreationRibbonBar_InsertContourPlot;

    internal ButtonEx Part_PlotCreationRibbonBar_Insert3DPlot;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_Line;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_Column;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_Bars;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_Stems;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_Waterfall;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_Errors;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_BoxPlot;

    internal ButtonEx Part_PlotCreationRibbonBar_TraceType_Effects;

    internal ButtonEx Part_PlotCreationRibbonBar_AddTrace;

    internal ButtonEx Part_PlotCreationRibbonBar_DeleteTrace;

    internal ButtonEx Part_PlotCreationRibbonBar_PlotLegend;

    internal NumberOfPointsComboBox numberOfPointsComboBox;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/plots/plotcreationribbonbar.xaml", UriKind.Relative);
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
                Part_PlotCreationRibbonBar = (PlotCreationRibbonBar)target;
                break;
            case 2:
                Part_PlotCreationRibbonBar_XYPlot = (ButtonEx)target;
                break;
            case 3:
                Part_PlotCreationRibbonBar_InsertPolarPlot = (ButtonEx)target;
                break;
            case 4:
                Part_PlotCreationRibbonBar_InsertContourPlot = (ButtonEx)target;
                break;
            case 5:
                Part_PlotCreationRibbonBar_Insert3DPlot = (ButtonEx)target;
                break;
            case 6:
                Part_PlotCreationRibbonBar_TraceType_Line = (ButtonEx)target;
                break;
            case 7:
                Part_PlotCreationRibbonBar_TraceType_Column = (ButtonEx)target;
                break;
            case 8:
                Part_PlotCreationRibbonBar_TraceType_Bars = (ButtonEx)target;
                break;
            case 9:
                Part_PlotCreationRibbonBar_TraceType_Stems = (ButtonEx)target;
                break;
            case 10:
                Part_PlotCreationRibbonBar_TraceType_Waterfall = (ButtonEx)target;
                break;
            case 11:
                Part_PlotCreationRibbonBar_TraceType_Errors = (ButtonEx)target;
                break;
            case 12:
                Part_PlotCreationRibbonBar_TraceType_BoxPlot = (ButtonEx)target;
                break;
            case 13:
                Part_PlotCreationRibbonBar_TraceType_Effects = (ButtonEx)target;
                break;
            case 14:
                Part_PlotCreationRibbonBar_AddTrace = (ButtonEx)target;
                break;
            case 15:
                Part_PlotCreationRibbonBar_DeleteTrace = (ButtonEx)target;
                break;
            case 16:
                Part_PlotCreationRibbonBar_PlotLegend = (ButtonEx)target;
                break;
            case 17:
                numberOfPointsComboBox = (NumberOfPointsComboBox)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
