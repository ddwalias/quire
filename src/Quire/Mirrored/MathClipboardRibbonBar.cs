#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class MathClipboardRibbonBar
{
    public MathClipboardRibbonBar() => InitializeComponent();

    internal MathClipboardRibbonBar Part_MathClipboardRibbonBar;

    internal ButtonEx Part_MathClipboardRibbonBar_Cut;

    internal ButtonEx Part_MathClipboardRibbonBar_Copy;

    internal ButtonEx Part_MathClipboardRibbonBar_Paste;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathclipboardribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_MathClipboardRibbonBar = (MathClipboardRibbonBar)target;
                break;
            case 2:
                Part_MathClipboardRibbonBar_Cut = (ButtonEx)target;
                break;
            case 3:
                Part_MathClipboardRibbonBar_Copy = (ButtonEx)target;
                break;
            case 4:
                Part_MathClipboardRibbonBar_Paste = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
