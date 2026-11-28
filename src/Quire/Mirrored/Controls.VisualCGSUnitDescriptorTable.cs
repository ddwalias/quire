#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Markup;

namespace Quire.Controls;

public partial class VisualCGSUnitDescriptorTable
{
    public static readonly VisualCGSUnitDescriptorTable Instance = new VisualCGSUnitDescriptorTable();

    public VisualCGSUnitDescriptorTable()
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
        Uri resourceLocator = new Uri("/Quire;component/systemunit/visualcgsunitdescriptortable.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }
}
