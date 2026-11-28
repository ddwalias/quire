#nullable disable
#pragma warning disable

using System;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Quire;

public partial class FontFamilyComboBox
{

    private static bool _handleSelection;

    private object _lastValidFontFamily;

    public override void EndInit()
    {
        base.EndInit();
        PreviewGotKeyboardFocus += FontFamilyPreviewGotKeyboardFocus;
        PreviewLostKeyboardFocus += FontFamilyPreviewLostKeyboardFocus;
        PreviewKeyDown += FontFamilyPreviewKeyDown;
        SelectionChanged += FontFamilyComboBoxSelectionChanged;
        DropDownOpened += FontFamilyComboBoxDropDownOpened;
        DropDownClosed += FontFamilyComboBoxDropDownClosed;
    }

    private void FontFamilyPreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is FontFamilyComboBox fontFamilyComboBox)
        {
            _lastValidFontFamily = fontFamilyComboBox.SelectedValue;
        }
    }

    private void FontFamilyPreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is FontFamilyComboBox fontFamilyComboBox)
        {
            UpdateFontFamilyDataSource(fontFamilyComboBox);
        }
    }

    private void FontFamilyPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is FontFamilyComboBox fontFamilyComboBox && e != null && ((int)e.Key == 6 || (int)e.Key == 6))
        {
            UpdateFontFamilyDataSource(fontFamilyComboBox);
            Keyboard.Focus(null);
            e.Handled = true;
        }
    }

    private void FontFamilyComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is FontFamilyComboBox fontFamilyComboBox && e != null && _handleSelection && e.AddedItems != null && e.AddedItems.Count > 0)
        {
            UpdateFontFamilyDataSource(fontFamilyComboBox);
        }
    }

    private static void FontFamilyComboBoxDropDownOpened(object sender, EventArgs e)
    {
        _handleSelection = true;
    }

    private static void FontFamilyComboBoxDropDownClosed(object sender, EventArgs e)
    {
        _handleSelection = false;
        Keyboard.Focus(null);
    }

    private void UpdateFontFamilyDataSource(FontFamilyComboBox fontFamilyComboBox)
    {
        if (fontFamilyComboBox.SelectedValue != null)
        {
            BindingExpression bindingExpression = fontFamilyComboBox.GetBindingExpression(Selector.SelectedValueProperty);
            if (bindingExpression != null)
            {
                bindingExpression.UpdateSource();
            }

            _lastValidFontFamily = fontFamilyComboBox.SelectedValue;
        }
        else
        {
            fontFamilyComboBox.Text = _lastValidFontFamily?.ToString() ?? string.Empty;
        }
    }

}
