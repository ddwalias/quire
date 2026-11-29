#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MathFormatWithDebugTab
{
    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Generated base is Fluent.RibbonTabItem; Mathcad derives from DevComponents.WpfRibbon.RibbonTab")]
    public MathFormatWithDebugTab() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::System.Diagnostics.Conditional("EQUATION_WRAPPING_DEBUG")]
    private void AddDebugBar()
    {
        _barsPannel.Children.Add(new MultiLineBinaryLinearNodeDebugFormat());
    }

    internal RibbonBarPanel _barsPannel;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathformatwithdebugtab.xaml", UriKind.Relative);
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
        if (connectionId == 1)
        {
            _barsPannel = (RibbonBarPanel)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }
}
