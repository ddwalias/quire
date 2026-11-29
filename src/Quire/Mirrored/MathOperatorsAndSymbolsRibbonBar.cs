#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class MathOperatorsAndSymbolsRibbonBar
{
    public MathOperatorsAndSymbolsRibbonBar() => InitializeComponent();

    private void FilterNonProgrammingOperators(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterExcludingCategoryKey(e, "ProgrammingCategory");
    }

    private void FilterProgrammingOperators(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "ProgrammingCategory");
    }

    private void FilterSymbolicOperators(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "SymbolicsCategory");
    }

    internal MathOperatorsAndSymbolsRibbonBar _this;

    internal ButtonDropDown operatorsAndSymbolsOperators;

    internal ButtonDropDown operatorsAndSymbolsSymbols;

    internal ButtonDropDown programmingOperatorsAndSymbolsOperators;

    internal ButtonDropDown operatorsAndSymbolsConstants;

    internal ButtonDropDown operatorsAndSymbolsSymbolics;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathoperatorsandsymbolsribbonbar.xaml", UriKind.Relative);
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
                _this = (MathOperatorsAndSymbolsRibbonBar)target;
                break;
            case 2:
                ((CollectionViewSource)target).Filter += FilterNonProgrammingOperators;
                break;
            case 3:
                ((CollectionViewSource)target).Filter += FilterProgrammingOperators;
                break;
            case 4:
                ((CollectionViewSource)target).Filter += FilterSymbolicOperators;
                break;
            case 5:
                operatorsAndSymbolsOperators = (ButtonDropDown)target;
                break;
            case 6:
                operatorsAndSymbolsSymbols = (ButtonDropDown)target;
                break;
            case 7:
                programmingOperatorsAndSymbolsOperators = (ButtonDropDown)target;
                break;
            case 8:
                operatorsAndSymbolsConstants = (ButtonDropDown)target;
                break;
            case 9:
                operatorsAndSymbolsSymbolics = (ButtonDropDown)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
