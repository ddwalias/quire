using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class DocumentViewRibbonBar
{
    public DocumentViewRibbonBar() => InitializeComponent();

    internal ButtonEx _pageModeCheckButton;

    internal ButtonEx _draftModeCheckButton;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/documentviewribbonbar.xaml", UriKind.Relative);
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
                _pageModeCheckButton = (ButtonEx)target;
                break;
            case 2:
                _draftModeCheckButton = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
