#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Collections;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class ExtendedCommands
{
    public ExtendedCommands()
    {
        InitializeComponent();
    }

    public void RegisterCommands()
    {
        foreach (ICommand key in Keys)
        {
            RibbonCommandManager.Connect(key, (IButtonDropDownCommandExtender)this[key]);
        }
    }

    internal ExtendedCommands _this;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/extendedcommands.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            _this = (ExtendedCommands)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }
}
