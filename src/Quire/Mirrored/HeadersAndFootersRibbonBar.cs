#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class HeadersAndFootersRibbonBar
{
    public HeadersAndFootersRibbonBar() => InitializeComponent();

    private void FileButtonDropDown_OnPopupOpened(object sender, RoutedEventArgs e)
    {
        Part_HeadersAndFootersRibbonBar_FileName.GetBindingExpression(ButtonDropDown.IsCheckedProperty).UpdateTarget();
        Part_HeadersAndFootersRibbonBar_FilePath.GetBindingExpression(ButtonDropDown.IsCheckedProperty).UpdateTarget();
    }

    internal HeadersAndFootersRibbonBar Part_HeadersAndFootersRibbonBar;

    internal ButtonEx Part_HeadersAndFootersRibbonBar_Header;

    internal ButtonEx Part_HeadersAndFootersRibbonBar_Footer;

    internal ButtonEx Part_HeadersAndFootersRibbonBar_Options;

    internal ButtonEx Part_HeadersAndFootersRibbonBar_FileName;

    internal ButtonEx Part_HeadersAndFootersRibbonBar_FilePath;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/headersandfootersribbonbar.xaml", UriKind.Relative);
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
                Part_HeadersAndFootersRibbonBar = (HeadersAndFootersRibbonBar)target;
                break;
            case 2:
                Part_HeadersAndFootersRibbonBar_Header = (ButtonEx)target;
                break;
            case 3:
                Part_HeadersAndFootersRibbonBar_Footer = (ButtonEx)target;
                break;
            case 4:
                Part_HeadersAndFootersRibbonBar_Options = (ButtonEx)target;
                break;
            case 5:
                ((ButtonDropDown)target).PopupOpened += FileButtonDropDown_OnPopupOpened;
                break;
            case 6:
                Part_HeadersAndFootersRibbonBar_FileName = (ButtonEx)target;
                break;
            case 7:
                Part_HeadersAndFootersRibbonBar_FilePath = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
