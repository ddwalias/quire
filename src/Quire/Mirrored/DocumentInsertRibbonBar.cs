using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class DocumentInsertRibbonBar
{
    public DocumentInsertRibbonBar() => InitializeComponent();

    internal DocumentInsertRibbonBar Part_DocumentInsertRibbonBar;

    internal ButtonEx Part_DocumentInsertRibbonBar_SeparateRegions_Vertically;

    internal ButtonEx Part_DocumentInsertRibbonBar_SeparateRegions_Horizontally;

    internal ButtonEx Part_DocumentInsertRibbonBar_InsertPageBreak;

    internal ButtonEx Part_DocumentInsertRibbonBar_InsertSpace_Line;

    internal ButtonEx Part_DocumentInsertRibbonBar_InsertSpace_Page;

    internal ButtonEx Part_DocumentInsertRibbonBar_DeleteSpace;

    internal ButtonEx Part_DocumentInsertRibbonBar_DeletePage;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/documentinsertribbonbar.xaml", UriKind.Relative);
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
                Part_DocumentInsertRibbonBar = (DocumentInsertRibbonBar)target;
                break;
            case 2:
                Part_DocumentInsertRibbonBar_SeparateRegions_Vertically = (ButtonEx)target;
                break;
            case 3:
                Part_DocumentInsertRibbonBar_SeparateRegions_Horizontally = (ButtonEx)target;
                break;
            case 4:
                Part_DocumentInsertRibbonBar_InsertPageBreak = (ButtonEx)target;
                break;
            case 5:
                Part_DocumentInsertRibbonBar_InsertSpace_Line = (ButtonEx)target;
                break;
            case 6:
                Part_DocumentInsertRibbonBar_InsertSpace_Page = (ButtonEx)target;
                break;
            case 7:
                Part_DocumentInsertRibbonBar_DeleteSpace = (ButtonEx)target;
                break;
            case 8:
                Part_DocumentInsertRibbonBar_DeletePage = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
