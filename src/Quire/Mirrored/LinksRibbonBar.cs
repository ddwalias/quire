#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class LinksRibbonBar
{
    public LinksRibbonBar() => InitializeComponent();

    internal LinksRibbonBar Part_LinksRibbonBar;

    internal ButtonEx Part_LinksRibbonBar_LinkButton;

    internal ButtonEx Part_LinksRibbonBar_RemoveLinksButton;

    internal ButtonEx Part_LinksRibbonBar_Tag;

    internal ButtonEx Part_LinksRibbonBar_RemoveTag;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/linksribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_LinksRibbonBar = (LinksRibbonBar)target;
                break;
            case 2:
                Part_LinksRibbonBar_LinkButton = (ButtonEx)target;
                break;
            case 3:
                Part_LinksRibbonBar_RemoveLinksButton = (ButtonEx)target;
                break;
            case 4:
                Part_LinksRibbonBar_Tag = (ButtonEx)target;
                break;
            case 5:
                Part_LinksRibbonBar_RemoveTag = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
