using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class DataMatrixFileAccessRibbonBar
{
    public DataMatrixFileAccessRibbonBar() => InitializeComponent();

    internal DataMatrixFileAccessRibbonBar Part_DataMatrixFileAccessRibbonBar;

    internal ButtonEx Part_DataMatrixFileAccessRibbonBar_DataFileName;

    internal ButtonEx Part_DataMatrixFileAccessRibbonBar_ReadExcel;

    internal ButtonEx Part_DataMatrixFileAccessRibbonBar_ExcelComponent_New;

    internal ButtonEx Part_DataMatrixFileAccessRibbonBar_ExcelComponent_InputExpression;

    internal ButtonEx Part_DataMatrixFileAccessRibbonBar_ExcelComponent_OutputExpression;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/datamatrixfileaccessribbonbar.xaml", UriKind.Relative);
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
                Part_DataMatrixFileAccessRibbonBar = (DataMatrixFileAccessRibbonBar)target;
                break;
            case 2:
                Part_DataMatrixFileAccessRibbonBar_DataFileName = (ButtonEx)target;
                break;
            case 3:
                Part_DataMatrixFileAccessRibbonBar_ReadExcel = (ButtonEx)target;
                break;
            case 4:
                Part_DataMatrixFileAccessRibbonBar_ExcelComponent_New = (ButtonEx)target;
                break;
            case 5:
                Part_DataMatrixFileAccessRibbonBar_ExcelComponent_InputExpression = (ButtonEx)target;
                break;
            case 6:
                Part_DataMatrixFileAccessRibbonBar_ExcelComponent_OutputExpression = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
