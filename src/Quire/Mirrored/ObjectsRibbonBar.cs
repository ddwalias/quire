#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class ObjectsRibbonBar
{
    public ObjectsRibbonBar() => InitializeComponent();

    internal ObjectsRibbonBar Part_ObjectsRibbonBar;

    internal ButtonEx Part_ObjectsRibbonBar_OleObject_New;

    internal ButtonEx Part_ObjectsRibbonBar_OleObject_AutoResize;

    internal ButtonEx Part_ObjectsRibbonBar_OleObject_ResetObjectSize;

    internal ButtonEx Part_ObjectsRibbonBar_OleObject_UpdateLink;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/objectsribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_ObjectsRibbonBar = (ObjectsRibbonBar)target;
                break;
            case 2:
                Part_ObjectsRibbonBar_OleObject_New = (ButtonEx)target;
                break;
            case 3:
                Part_ObjectsRibbonBar_OleObject_AutoResize = (ButtonEx)target;
                break;
            case 4:
                Part_ObjectsRibbonBar_OleObject_ResetObjectSize = (ButtonEx)target;
                break;
            case 5:
                Part_ObjectsRibbonBar_OleObject_UpdateLink = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
