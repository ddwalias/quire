#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MathStyleRibbonBar
{
    public MathStyleRibbonBar() => InitializeComponent();

    internal MathStyleRibbonBar _this;

    internal ButtonEx Ribbon_Tab_Math_Equation_EquationBreak;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathstyleribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (MathStyleRibbonBar)target;
                break;
            case 2:
                Ribbon_Tab_Math_Equation_EquationBreak = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
