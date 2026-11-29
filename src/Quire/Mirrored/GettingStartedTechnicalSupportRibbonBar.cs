#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class GettingStartedTechnicalSupportRibbonBar
{
    public GettingStartedTechnicalSupportRibbonBar() => InitializeComponent();

    internal ButtonEx Part_GettingStartedTechnicalSupportRibbonBar_SupportCenter;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/gettingstartedtechnicalsupportribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            Part_GettingStartedTechnicalSupportRibbonBar_SupportCenter = (ButtonEx)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }
}
