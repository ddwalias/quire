using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class CalculationOptionsRibbonBar
{
    public CalculationOptionsRibbonBar() => InitializeComponent();

    internal CalculationOptionsRibbonBar Part_CalculationOptionsRibbonBar;

    internal ButtonEx Part_CalculationOptionsRibbonBar_ApproximateEquality;

    internal ButtonEx Part_CalculationOptionsRibbonBar_UseOriginInStrings;

    internal ButtonEx Part_CalculationOptionsRibbonBar_StrictSingularityChecking;

    internal ButtonEx Part_CalculationOptionsRibbonBar_MultiThreading;

    internal ButtonEx Part_CalculationOptionsRibbonBar_UnitsAndConstantsInSymbolics;

    internal ButtonEx Part_CalculationOptionsRibbonBar_BinOctHexMode;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/calculationoptionsribbonbar.xaml", UriKind.Relative);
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
                Part_CalculationOptionsRibbonBar = (CalculationOptionsRibbonBar)target;
                break;
            case 2:
                Part_CalculationOptionsRibbonBar_ApproximateEquality = (ButtonEx)target;
                break;
            case 3:
                Part_CalculationOptionsRibbonBar_UseOriginInStrings = (ButtonEx)target;
                break;
            case 4:
                Part_CalculationOptionsRibbonBar_StrictSingularityChecking = (ButtonEx)target;
                break;
            case 5:
                Part_CalculationOptionsRibbonBar_MultiThreading = (ButtonEx)target;
                break;
            case 6:
                Part_CalculationOptionsRibbonBar_UnitsAndConstantsInSymbolics = (ButtonEx)target;
                break;
            case 7:
                Part_CalculationOptionsRibbonBar_BinOctHexMode = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
