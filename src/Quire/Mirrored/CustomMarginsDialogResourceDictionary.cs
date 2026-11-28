#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Markup;

namespace Quire;

public partial class CustomMarginsDialogResourceDictionary
{
    public static readonly Type[] KeysOwnerTypes = new Type[1] { typeof(CustomMarginsDialogErrors) };

    public CustomMarginsDialogResourceDictionary()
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
        Uri resourceLocator = new Uri("/Quire;component/resources/custommarginsdialogresourcedictionary.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }
}
