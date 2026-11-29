using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class CalculationErrorTracingRibbonBar
{
    public CalculationErrorTracingRibbonBar() => InitializeComponent();

    internal CalculationErrorTracingRibbonBar Part_CalculationErrorTracingRibbonBar;

    internal ButtonEx Part_CalculationErrorTracingRibbonBar_First;

    internal ButtonEx Part_CalculationErrorTracingRibbonBar_Previous;

    internal ButtonEx Part_CalculationErrorTracingRibbonBar_Next;

    internal ButtonEx Part_CalculationErrorTracingRibbonBar_Last;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/calculationerrortracingribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_CalculationErrorTracingRibbonBar = (CalculationErrorTracingRibbonBar)target;
                break;
            case 2:
                Part_CalculationErrorTracingRibbonBar_First = (ButtonEx)target;
                break;
            case 3:
                Part_CalculationErrorTracingRibbonBar_Previous = (ButtonEx)target;
                break;
            case 4:
                Part_CalculationErrorTracingRibbonBar_Next = (ButtonEx)target;
                break;
            case 5:
                Part_CalculationErrorTracingRibbonBar_Last = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
