#nullable disable
#pragma warning disable

using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using DevComponents.WpfRibbon;
using Quire.Controls.Core;
using Quire.Controls.Worksheet;
using Quire.FunctionalitiesLimitation;
using Quire.Wpf;

namespace Quire;

public partial class TextStylesRibbonBar
{
    internal Gallery Gallery;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/textstylesribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 2)
        {
            Gallery = (Gallery)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IStyleConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            ((ButtonEx)target).ContextMenuOpening += StyleButtonOnContextMenuOpening;
            ((ButtonEx)target).Checked += ButtonDropDown_OnChecked;
        }
    }
}
