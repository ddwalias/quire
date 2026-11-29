#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MathGroupingRibbonBar
{
    public MathGroupingRibbonBar() => InitializeComponent();

    internal MathGroupingRibbonBar Part_MathGroupingRibbonBar;

    internal ButtonDropDown mathGrouping;

    internal ButtonEx Part_MathGroupingRibbonBar_Expand;

    internal ButtonEx Part_MathGroupingRibbonBar_Decrease;

    internal ButtonEx Part_MathGroupingRibbonBar_All;

    internal ButtonEx Part_MathGroupingRibbonBar_Left;

    internal ButtonEx Part_MathGroupingRibbonBar_Right;

    internal ButtonEx Part_MathGroupingRibbonBar_Reverse;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathgroupingribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_MathGroupingRibbonBar = (MathGroupingRibbonBar)target;
                break;
            case 2:
                mathGrouping = (ButtonDropDown)target;
                break;
            case 3:
                Part_MathGroupingRibbonBar_Expand = (ButtonEx)target;
                break;
            case 4:
                Part_MathGroupingRibbonBar_Decrease = (ButtonEx)target;
                break;
            case 5:
                Part_MathGroupingRibbonBar_All = (ButtonEx)target;
                break;
            case 6:
                Part_MathGroupingRibbonBar_Left = (ButtonEx)target;
                break;
            case 7:
                Part_MathGroupingRibbonBar_Right = (ButtonEx)target;
                break;
            case 8:
                Part_MathGroupingRibbonBar_Reverse = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
