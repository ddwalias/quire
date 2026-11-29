#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class StylesAndLabelsFormatRibbonBar
{
    private void OnDropDownClosedLabelSelection(object sender, EventArgs e)
    {
        Keyboard.Focus(null);
    }

    internal ComboBox LabelSelectionComboBox;

    internal ButtonEx Part_StylesAndLabelsFormatRibbonBar_Bold;

    internal ButtonEx Part_StylesAndLabelsFormatRibbonBar_Italic;

    internal ButtonEx Part_StylesAndLabelsFormatRibbonBar_Underline;

    internal ColorPicker LabelFontColorPicker;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/stylesandlabelsformatribbonbar.xaml", UriKind.Relative);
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
                LabelSelectionComboBox = (ComboBox)target;
                LabelSelectionComboBox.DropDownClosed += OnDropDownClosedLabelSelection;
                break;
            case 2:
                Part_StylesAndLabelsFormatRibbonBar_Bold = (ButtonEx)target;
                break;
            case 3:
                Part_StylesAndLabelsFormatRibbonBar_Italic = (ButtonEx)target;
                break;
            case 4:
                Part_StylesAndLabelsFormatRibbonBar_Underline = (ButtonEx)target;
                break;
            case 5:
                LabelFontColorPicker = (ColorPicker)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
