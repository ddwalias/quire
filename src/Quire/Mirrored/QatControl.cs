#nullable disable
#pragma warning disable

using System.ComponentModel;
using Quire.DevComponents.WpfRibbon;

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class QatControl
{
    public QatControl()
    {
        InitializeComponent();
    }

    internal ButtonDropDown Part_Qat_NewDocument;

    internal ButtonDropDown Part_Qat_OpenDocument;

    internal ButtonDropDown Part_Qat_SaveDocument;

    internal ButtonDropDown Part_Qat_Undo;

    internal ButtonDropDown Part_Qat_Redo;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/qatcontrol.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_Qat_NewDocument = (ButtonDropDown)target;
                break;
            case 2:
                Part_Qat_OpenDocument = (ButtonDropDown)target;
                break;
            case 3:
                Part_Qat_SaveDocument = (ButtonDropDown)target;
                break;
            case 4:
                Part_Qat_Undo = (ButtonDropDown)target;
                break;
            case 5:
                Part_Qat_Redo = (ButtonDropDown)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
