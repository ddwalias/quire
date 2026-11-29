#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MathRegionsRibbonBar
{
    public MathRegionsRibbonBar() => InitializeComponent();

    internal MathRegionsRibbonBar Part_MathRegionsRibbonBar;

    internal ButtonEx Part_MathRegionsRibbonBar_AddMath;

    internal ButtonEx Part_MathRegionsRibbonBar_AddSolveBlock;

    internal ButtonDropDown Part_MathRegionsRibbonBar_ChartComponent;

    internal ButtonEx Part_MathRegionsRibbonBar_ChartComponent_New;

    internal ButtonEx Part_MathRegionsRibbonBar_ChartComponent_XAxis;

    internal ButtonEx Part_MathRegionsRibbonBar_ChartComponent_YAxis;

    internal ButtonEx Part_MathRegionsRibbonBar_AddTextBlock;

    internal ButtonEx Part_MathRegionsRibbonBar_AddTextBox;

    internal ButtonEx Part_MathRegionsRibbonBar_AddImage;

    internal ButtonEx Part_MathRegionsRibbonBar_DeleteRegion;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathregionsribbonbar.xaml", UriKind.Relative);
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
                Part_MathRegionsRibbonBar = (MathRegionsRibbonBar)target;
                break;
            case 2:
                Part_MathRegionsRibbonBar_AddMath = (ButtonEx)target;
                break;
            case 3:
                Part_MathRegionsRibbonBar_AddSolveBlock = (ButtonEx)target;
                break;
            case 4:
                Part_MathRegionsRibbonBar_ChartComponent = (ButtonDropDown)target;
                break;
            case 5:
                Part_MathRegionsRibbonBar_ChartComponent_New = (ButtonEx)target;
                break;
            case 6:
                Part_MathRegionsRibbonBar_ChartComponent_XAxis = (ButtonEx)target;
                break;
            case 7:
                Part_MathRegionsRibbonBar_ChartComponent_YAxis = (ButtonEx)target;
                break;
            case 8:
                Part_MathRegionsRibbonBar_AddTextBlock = (ButtonEx)target;
                break;
            case 9:
                Part_MathRegionsRibbonBar_AddTextBox = (ButtonEx)target;
                break;
            case 10:
                Part_MathRegionsRibbonBar_AddImage = (ButtonEx)target;
                break;
            case 11:
                Part_MathRegionsRibbonBar_DeleteRegion = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
