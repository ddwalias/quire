#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class MathFormatRibbonBar
{
    public MathFormatRibbonBar() => InitializeComponent();

    internal FontSizeComboBox fontSizeDropDown;

    internal ColorPicker FontColorPicker;

    internal ColorPicker HighlightColorPicker;

    internal ButtonEx Part_MathFormatRibbonBar_ClearFormat;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathformatribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                fontSizeDropDown = (FontSizeComboBox)target;
                break;
            case 2:
                FontColorPicker = (ColorPicker)target;
                break;
            case 3:
                HighlightColorPicker = (ColorPicker)target;
                break;
            case 4:
                Part_MathFormatRibbonBar_ClearFormat = (ButtonEx)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
