#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class FontFormatRibbonBar
{
    public FontFormatRibbonBar() => InitializeComponent();

    private void ChangeFontSize(DelegateFunction1<double, double> impl)
    {
        if (fontSizeDropDown.Text != null && FontSizeValidationRule.ValidateFontSizeStringInput(fontSizeDropDown.Text, CultureInfo.InvariantCulture, out var fontSize))
        {
            double num = impl(fontSize);
            fontSizeDropDown.Tag = num.ToString(CultureInfo.InvariantCulture);
            fontSizeDropDown.UpdateTagFontSizeDataSource();
        }
    }

    private void IncreaseFontSize(object sender, RoutedEventArgs e)
    {
        ChangeFontSize((double input) => ++input);
    }

    private void DecreaseFontSize(object sender, RoutedEventArgs e)
    {
        ChangeFontSize((double input) => --input);
    }

    internal FontSizeComboBox fontSizeDropDown;

    internal ButtonEx Part_TextFormatRibbonBar_ClearFormat;

    internal ColorPicker FontColorPicker;

    internal ColorPicker HighlightColorPicker;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/fontformatribbonbar.xaml", UriKind.Relative);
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
                Part_TextFormatRibbonBar_ClearFormat = (ButtonEx)target;
                break;
            case 3:
                FontColorPicker = (ColorPicker)target;
                break;
            case 4:
                HighlightColorPicker = (ColorPicker)target;
                break;
            case 5:
                ((ButtonEx)target).Click += IncreaseFontSize;
                break;
            case 6:
                ((ButtonEx)target).Click += DecreaseFontSize;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
