using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class DocumentRegionsRibbonBar
{
    public DocumentRegionsRibbonBar() => InitializeComponent();

    internal DocumentRegionsRibbonBar Part_DocumentRegionsRibbonBar;

    internal ButtonEx Part_DocumentRegionsRibbonBar_Area;

    internal ButtonEx Part_DocumentRegionsRibbonBar_TextBlock;

    internal ButtonEx Part_DocumentRegionsRibbonBar_TextBox;

    internal ButtonEx Part_DocumentRegionsRibbonBar_Image;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/documentregionsribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_DocumentRegionsRibbonBar = (DocumentRegionsRibbonBar)target;
                break;
            case 2:
                Part_DocumentRegionsRibbonBar_Area = (ButtonEx)target;
                break;
            case 3:
                Part_DocumentRegionsRibbonBar_TextBlock = (ButtonEx)target;
                break;
            case 4:
                Part_DocumentRegionsRibbonBar_TextBox = (ButtonEx)target;
                break;
            case 5:
                Part_DocumentRegionsRibbonBar_Image = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
