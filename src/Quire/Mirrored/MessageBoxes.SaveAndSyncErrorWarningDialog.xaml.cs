#nullable disable

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Collections.Generic;
using System.Linq;

namespace Quire.MessageBoxes;

// The XAML-generated fields and the markup connectors live in this partial, which compiles after the main file: Mathcad's
// closure ordinals (Show is <Show>b__2_0) count only members declared before Show in the main file.
public partial class SaveAndSyncErrorWarningDialog
{
    private Image _image;
    private TabControl _tabControl;
    private ItemsControl _buttons;
    private bool _contentLoaded;

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/messageboxes/saveandsyncerrorwarningdialog.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _image = (Image)target;
                break;
            case 2:
                _tabControl = (TabControl)target;
                break;
            case 3:
                _buttons = (ItemsControl)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IStyleConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 4)
        {
            EventSetter eventSetter = new EventSetter();
            eventSetter.Event = ButtonBase.ClickEvent;
            eventSetter.Handler = new RoutedEventHandler(OnButtonClick);
            ((Style)target).Setters.Add(eventSetter);
        }
    }
}
