using Quire.DevComponents.WpfRibbon;
using System.ComponentModel;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;

namespace Quire;

public partial class ApplicationMenuControl
{
    public ApplicationMenuControl()
    {
        InitializeComponent();
        AddHandler(ButtonDropDown.PopupOpenedEvent, new RoutedEventHandler(KeepTooltipOnTopWhenButtonPopupOpened));
    }

    private void KeepTooltipOnTopWhenButtonPopupOpened(object sender, RoutedEventArgs args)
    {
        ButtonDropDown buttonDropDown = args.Source as ButtonDropDown;
        if (DebugTools.AssertNotNull(buttonDropDown, null).Failed)
        {
            return;
        }

        if (buttonDropDown == this)
        {
            return;
        }
        ToolTip tooltip = buttonDropDown.ToolTip as ToolTip;
        if (DebugTools.AssertNotNull(tooltip, null).Failed)
        {
            return;
        }
        Popup popup = buttonDropDown.Popup;
        if (DebugTools.AssertNotNull(popup, null).Failed)
        {
            return;
        }
        EventHandler openedHandler = null;
        openedHandler = delegate
        {
            if (tooltip.IsOpen)
            {
                tooltip.IsOpen = false;
                tooltip.IsOpen = true;
            }
            popup.Opened -= openedHandler;
        };
        DebugTools.DevAssert(!popup.IsOpen, null);
        popup.Opened += openedHandler;
    }

    internal ButtonDropDown Part_ApplicationMenu_NewDocument;

    internal ButtonDropDown Part_ApplicationMenu_NewDocumentFromMyTemplates;

    internal ButtonDropDown Part_ApplicationMenu_NewDocumentFromSharedTemplates;

    internal ButtonDropDown Part_ApplicationMenu_NewDocumentFromBuiltInTemplates;

    internal ButtonDropDown Part_ApplicationMenu_OpenFromMyTemplates;

    internal ButtonDropDown Part_ApplicationMenu_OpenDocumentFromSharedTemplates;

    internal ButtonDropDown Part_ApplicationMenu_SaveDocumentAs;

    internal ButtonDropDown Part_ApplicationMenu_SaveDocumentAsMcdx;

    internal ButtonDropDown Part_ApplicationMenu_SaveDocumentAsMctx;

    internal ButtonDropDown Part_ApplicationMenu_SaveDocumentAsRtf;

    internal ButtonDropDown Part_ApplicationMenu_SaveDocumentAsXps;

    internal ButtonDropDown Part_ApplicationMenu_SaveDocumentAsPdf;

    internal ButtonDropDown Part_ApplicationMenu_PrintDocument;

    internal ButtonDropDown Part_ApplicationMenu_Winchill;

    internal ButtonDropDown Part_ApplicationMenu_WCWorkgroupManagerCheckOut;

    internal ButtonDropDown Part_ApplicationMenu_WCWorkgroupManagerUndoCheckOut;

    internal ButtonDropDown Part_ApplicationMenu_WCWorkgroupManagerWorkgroupManager;

    internal ButtonDropDown Part_ApplicationMenu_WCWorkgroupManagerServerManager;

    internal ButtonDropDown Part_ApplicationMenu_WCWorkgroupManagerEventManager;

    internal ButtonDropDown Part_ApplicationMenu_WCWorkgroupManagerWorkgroupManagerHelp;

    internal ButtonDropDown Part_ApplicationMenu_CloseFile;

    internal ButtonDropDown Part_ApplicationMenu_MathcadOptions;

    internal ButtonDropDown Part_ApplicationMenu_AboutMathcad;

    internal ButtonDropDown Part_ApplicationMenu_Exit;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/applicationmenucontrol.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_ApplicationMenu_NewDocument = (ButtonDropDown)target;
                break;
            case 2:
                Part_ApplicationMenu_NewDocumentFromMyTemplates = (ButtonDropDown)target;
                break;
            case 3:
                Part_ApplicationMenu_NewDocumentFromSharedTemplates = (ButtonDropDown)target;
                break;
            case 4:
                Part_ApplicationMenu_NewDocumentFromBuiltInTemplates = (ButtonDropDown)target;
                break;
            case 5:
                Part_ApplicationMenu_OpenFromMyTemplates = (ButtonDropDown)target;
                break;
            case 6:
                Part_ApplicationMenu_OpenDocumentFromSharedTemplates = (ButtonDropDown)target;
                break;
            case 7:
                Part_ApplicationMenu_SaveDocumentAs = (ButtonDropDown)target;
                break;
            case 8:
                Part_ApplicationMenu_SaveDocumentAsMcdx = (ButtonDropDown)target;
                break;
            case 9:
                Part_ApplicationMenu_SaveDocumentAsMctx = (ButtonDropDown)target;
                break;
            case 10:
                Part_ApplicationMenu_SaveDocumentAsRtf = (ButtonDropDown)target;
                break;
            case 11:
                Part_ApplicationMenu_SaveDocumentAsXps = (ButtonDropDown)target;
                break;
            case 12:
                Part_ApplicationMenu_SaveDocumentAsPdf = (ButtonDropDown)target;
                break;
            case 13:
                Part_ApplicationMenu_PrintDocument = (ButtonDropDown)target;
                break;
            case 14:
                Part_ApplicationMenu_Winchill = (ButtonDropDown)target;
                break;
            case 15:
                Part_ApplicationMenu_WCWorkgroupManagerCheckOut = (ButtonDropDown)target;
                break;
            case 16:
                Part_ApplicationMenu_WCWorkgroupManagerUndoCheckOut = (ButtonDropDown)target;
                break;
            case 17:
                Part_ApplicationMenu_WCWorkgroupManagerWorkgroupManager = (ButtonDropDown)target;
                break;
            case 18:
                Part_ApplicationMenu_WCWorkgroupManagerServerManager = (ButtonDropDown)target;
                break;
            case 19:
                Part_ApplicationMenu_WCWorkgroupManagerEventManager = (ButtonDropDown)target;
                break;
            case 20:
                Part_ApplicationMenu_WCWorkgroupManagerWorkgroupManagerHelp = (ButtonDropDown)target;
                break;
            case 21:
                Part_ApplicationMenu_CloseFile = (ButtonDropDown)target;
                break;
            case 22:
                Part_ApplicationMenu_MathcadOptions = (ButtonDropDown)target;
                break;
            case 23:
                Part_ApplicationMenu_AboutMathcad = (ButtonDropDown)target;
                break;
            case 24:
                Part_ApplicationMenu_Exit = (ButtonDropDown)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
