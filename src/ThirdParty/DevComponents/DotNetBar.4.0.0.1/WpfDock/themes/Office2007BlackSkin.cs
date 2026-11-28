#nullable disable
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.themes;

public partial class Office2007BlackSkin
{
    [MirrorVerified("Release IL")]
    public Office2007BlackSkin()
    {
        InitializeComponent();
    }

    [MirrorVerified("Release IL")]
    private bool _contentLoaded;

    [MirrorVerified("Release IL")]
    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.DevComponents.WpfDock;component/themes/office2007blackskin.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [MirrorVerified("Release IL")]
    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }
}
