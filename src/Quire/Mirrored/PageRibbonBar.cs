#nullable disable
#pragma warning disable

using Quire.DevComponents.WpfRibbon;

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.FunctionalitiesLimitation;
using Quire.Services;

namespace Quire;

public partial class PageRibbonBar
{
    public PageRibbonBar()
    {
        InitializeComponent();
    }

    private void A1A2PageSize_OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        bool flag = !FunctionalityService.Instance.IsFunctionalityEnabled(EnumFunctionalityKey.SetPageSizeCommand);
        if (sender is DropDownSelectorItem dropDownSelectorItem)
        {
            dropDownSelectorItem.OptionGroup = (flag ? string.Empty : "AllTheSame");
            dropDownSelectorItem.IsCheckable = !flag;
        }
    }

    internal PageRibbonBar _this;

    internal ButtonEx Part_Document_Page_Background_Paper;

    internal ButtonEx Part_Document_Page_Background_Gray;

    internal ButtonEx Part_Document_Page_Background_White;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/pageribbonbar.xaml", UriKind.Relative);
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
                _this = (PageRibbonBar)target;
                break;
            case 2:
                Part_Document_Page_Background_Paper = (ButtonEx)target;
                break;
            case 3:
                Part_Document_Page_Background_Gray = (ButtonEx)target;
                break;
            case 4:
                Part_Document_Page_Background_White = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
