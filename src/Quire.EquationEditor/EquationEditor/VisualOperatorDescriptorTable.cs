#nullable disable
using System;
using System.Windows.Markup;
using Quire.Mirror;

namespace Quire.EquationEditor;

public partial class VisualOperatorDescriptorTable
{
    [MirrorName("a")]
    private bool a_;

    public VisualOperatorDescriptorTable()
    {
        InitializeComponent();
    }

    public void InitializeComponent()
    {
        if (a_)
        {
            return;
        }
        a_ = true;
        Uri resourceLocator = new Uri("/Quire.EquationEditor;component/visualoperatordescriptortable.xaml", UriKind.Relative);
        global::System.Windows.Application.LoadComponent(this, resourceLocator);
    }

    void IComponentConnector.Connect(int connectionId, object target)
    {
        a_ = true;
    }

    [MirrorVerified("Release IL")]
    internal Delegate a(Type type, string text) => Delegate.CreateDelegate(type, this, text);
}
