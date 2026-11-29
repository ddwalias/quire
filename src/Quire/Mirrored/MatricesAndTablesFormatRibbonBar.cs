#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MatricesAndTablesFormatRibbonBar
{
    public MatricesAndTablesFormatRibbonBar() => InitializeComponent();

    internal MatricesAndTablesFormatRibbonBar matricesAndTablesFormatRibbonBar;

    internal ButtonEx showHideHeadings;

    internal ButtonEx collapseNestedMatrices;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/matricesandtablesformatribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                matricesAndTablesFormatRibbonBar = (MatricesAndTablesFormatRibbonBar)target;
                break;
            case 2:
                showHideHeadings = (ButtonEx)target;
                break;
            case 3:
                collapseNestedMatrices = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
