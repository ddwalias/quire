#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MathcadWorksheetsRibbonBar
{
    public MathcadWorksheetsRibbonBar() => InitializeComponent();

    internal ButtonEx Part_MathcadWorksheets_IncludeReference;

    internal ButtonEx Part_MathcadWorksheets_CacheWorksheet;

    internal ButtonEx Part_MathcadWorksheets_Converter;

    internal ButtonEx Part_DocumentViewRibbonBar_ClearAnnotations;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathcadworksheetsribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_MathcadWorksheets_IncludeReference = (ButtonEx)target;
                break;
            case 2:
                Part_MathcadWorksheets_CacheWorksheet = (ButtonEx)target;
                break;
            case 3:
                Part_MathcadWorksheets_Converter = (ButtonEx)target;
                break;
            case 4:
                Part_DocumentViewRibbonBar_ClearAnnotations = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
