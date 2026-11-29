#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MathUnitsSettingsRibbonBar
{
    public MathUnitsSettingsRibbonBar() => InitializeComponent();

    internal MathUnitsSettingsRibbonBar _this;

    internal ButtonDropDown operatorsAndSymbolsUnits;

    internal ButtonDropDown Part_MathUnitRibbonBar_UnitDialog;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathunitssettingsribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (MathUnitsSettingsRibbonBar)target;
                break;
            case 2:
                operatorsAndSymbolsUnits = (ButtonDropDown)target;
                break;
            case 3:
                Part_MathUnitRibbonBar_UnitDialog = (ButtonDropDown)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
