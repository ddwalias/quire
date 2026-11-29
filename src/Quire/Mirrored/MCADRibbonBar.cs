#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MCADRibbonBar
{
    internal ButtonEx Part_MCADRibbonBar_ToggleInputRegion;

    internal ButtonEx Part_MCADRibbonBar_ToggleOutputRegion;

    internal ButtonEx Part_MCADRibbonBar_OpenInputOutputDesignationWindow;

    internal ButtonEx Part_MCADRibbonBar_ShowInputOutputDesignation;

    internal ButtonEx Part_MCADRibbonBar_RequestToUpdateInputs;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mcadribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_MCADRibbonBar_ToggleInputRegion = (ButtonEx)target;
                break;
            case 2:
                Part_MCADRibbonBar_ToggleOutputRegion = (ButtonEx)target;
                break;
            case 3:
                Part_MCADRibbonBar_OpenInputOutputDesignationWindow = (ButtonEx)target;
                break;
            case 4:
                Part_MCADRibbonBar_ShowInputOutputDesignation = (ButtonEx)target;
                break;
            case 5:
                Part_MCADRibbonBar_RequestToUpdateInputs = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
