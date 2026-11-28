using System.ComponentModel;
using System;
using System.Windows;
using System.Windows.Markup;

namespace Quire;

public partial class DialogManagerResourceDictionary
{
    public const string AccessDeniedToBrowsePath = "AccessDeniedToBrowsePath";

    public DialogManagerResourceDictionary()
    {
        InitializeComponent();
    }

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/resources/dialogmanagerresourcedictionary.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }
}
