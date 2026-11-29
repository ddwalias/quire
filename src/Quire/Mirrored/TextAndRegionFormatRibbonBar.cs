#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class TextAndRegionFormatRibbonBar
{
    internal TextAndRegionFormatRibbonBar Part_TextAndRegionFormatRibbonBar;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_ToggleBullets;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_ToggleNumbering;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_IncreaseIndentation;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_DecreaseIndentation;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_AlignLeft;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_AlignCenter;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_AlignRight;

    internal ButtonEx Part_TextAndRegionFormatRibbonBar_AlignJustify;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/textandregionformatribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_TextAndRegionFormatRibbonBar = (TextAndRegionFormatRibbonBar)target;
                break;
            case 2:
                Part_TextAndRegionFormatRibbonBar_ToggleBullets = (ButtonEx)target;
                break;
            case 3:
                Part_TextAndRegionFormatRibbonBar_ToggleNumbering = (ButtonEx)target;
                break;
            case 4:
                Part_TextAndRegionFormatRibbonBar_IncreaseIndentation = (ButtonEx)target;
                break;
            case 5:
                Part_TextAndRegionFormatRibbonBar_DecreaseIndentation = (ButtonEx)target;
                break;
            case 6:
                Part_TextAndRegionFormatRibbonBar_AlignLeft = (ButtonEx)target;
                break;
            case 7:
                Part_TextAndRegionFormatRibbonBar_AlignCenter = (ButtonEx)target;
                break;
            case 8:
                Part_TextAndRegionFormatRibbonBar_AlignRight = (ButtonEx)target;
                break;
            case 9:
                Part_TextAndRegionFormatRibbonBar_AlignJustify = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
