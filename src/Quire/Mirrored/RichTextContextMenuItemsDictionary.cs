#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.Controls.Text;

namespace Quire;

public partial class RichTextContextMenuItemsDictionary
{
    public static readonly Type[] KeysOwnerTypes = new Type[3]
    {
        typeof(HyperlinkMenuItemsKeys),
        typeof(SpellCheckMenuItemsKeys),
        typeof(TextMenuItemCommands)
    };

    public RichTextContextMenuItemsDictionary()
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
        Uri resourceLocator = new Uri("/Quire;component/resources/richtextcontextmenuitemsdictionary.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }
}
