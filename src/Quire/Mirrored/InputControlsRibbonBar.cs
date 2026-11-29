#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class InputControlsRibbonBar
{
    public InputControlsRibbonBar() => InitializeComponent();

    internal ButtonDropDown Part_InputControlsRibbonBar_BasicControls;

    internal ButtonEx Part_InputControlsRibbonBar_BasicControls_ComboBox;

    internal ButtonDropDown Part_InputControlsRibbonBar_AdvancedControls;

    internal ButtonEx Part_InputControlsRibbonBar_ScriptableControls_ListBox;

    internal ButtonEx Part_InputControlsRibbonBar_ScriptableControls_CheckBox;

    internal ButtonEx Part_InputControlsRibbonBar_ScriptableControls_TextBox;

    internal ButtonEx Part_InputControlsRibbonBar_ScriptableControls_RadioButton;

    internal ButtonEx Part_InputControlsRibbonBar_ScriptableControls_Slider;

    internal ButtonEx Part_InputControlsRibbonBar_ScriptableControls_Button;

    internal ButtonEx Part_InputControlsRibbonBar_EditInputControl;

    internal ButtonEx Part_InputControlsRibbonBar_ShowLhsOfDefinition;

    internal ButtonEx Part_InputControlsRibbonBar_CollapseLhsOfDefinition;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/inputcontrolsribbonbar.xaml", UriKind.Relative);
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
                Part_InputControlsRibbonBar_BasicControls = (ButtonDropDown)target;
                break;
            case 2:
                Part_InputControlsRibbonBar_BasicControls_ComboBox = (ButtonEx)target;
                break;
            case 3:
                Part_InputControlsRibbonBar_AdvancedControls = (ButtonDropDown)target;
                break;
            case 4:
                Part_InputControlsRibbonBar_ScriptableControls_ListBox = (ButtonEx)target;
                break;
            case 5:
                Part_InputControlsRibbonBar_ScriptableControls_CheckBox = (ButtonEx)target;
                break;
            case 6:
                Part_InputControlsRibbonBar_ScriptableControls_TextBox = (ButtonEx)target;
                break;
            case 7:
                Part_InputControlsRibbonBar_ScriptableControls_RadioButton = (ButtonEx)target;
                break;
            case 8:
                Part_InputControlsRibbonBar_ScriptableControls_Slider = (ButtonEx)target;
                break;
            case 9:
                Part_InputControlsRibbonBar_ScriptableControls_Button = (ButtonEx)target;
                break;
            case 10:
                Part_InputControlsRibbonBar_EditInputControl = (ButtonEx)target;
                break;
            case 11:
                Part_InputControlsRibbonBar_ShowLhsOfDefinition = (ButtonEx)target;
                break;
            case 12:
                Part_InputControlsRibbonBar_CollapseLhsOfDefinition = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
