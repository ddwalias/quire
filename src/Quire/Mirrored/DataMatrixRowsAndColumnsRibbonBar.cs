using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class DataMatrixRowsAndColumnsRibbonBar
{
    public DataMatrixRowsAndColumnsRibbonBar() => InitializeComponent();

    internal ButtonEx Part_DataMatrixRowsAndColumnsRibbonBar_DeleteRow;

    internal ButtonEx Part_DataMatrixRowsAndColumnsRibbonBar_DeleteColumn;

    internal ButtonEx Part_DataMatrixRowsAndColumnsRibbonBar_ClearCells;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/datamatrixrowsandcolumnsribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_DataMatrixRowsAndColumnsRibbonBar_DeleteRow = (ButtonEx)target;
                break;
            case 2:
                Part_DataMatrixRowsAndColumnsRibbonBar_DeleteColumn = (ButtonEx)target;
                break;
            case 3:
                Part_DataMatrixRowsAndColumnsRibbonBar_ClearCells = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
