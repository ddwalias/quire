#nullable disable
#pragma warning disable

using System;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Quire;

public partial class TextStyleComboBox
{

    private static bool _handleSelection;

    private object _lastValidTextStyle;

    public override void EndInit()
    {
        base.EndInit();
    }

    private void TextStylePreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is TextStyleComboBox textStyleComboBox)
        {
            _lastValidTextStyle = textStyleComboBox.SelectedValue;
        }
    }

    private void TextStylePreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is TextStyleComboBox textStyleComboBox)
        {
            UpdateTextStyleDataSource(textStyleComboBox);
        }
    }

    private void TextStylePreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is TextStyleComboBox textStyleComboBox && e != null && ((int)e.Key == 6 || (int)e.Key == 6))
        {
            UpdateTextStyleDataSource(textStyleComboBox);
            Keyboard.Focus(null);
            e.Handled = true;
        }
    }

    private void TextStyleComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is TextStyleComboBox textStyleComboBox && e != null && _handleSelection && e.AddedItems != null && e.AddedItems.Count > 0)
        {
            UpdateTextStyleDataSource(textStyleComboBox);
        }
    }

    private static void TextStyleComboBoxDropDownOpened(object sender, EventArgs e)
    {
        _handleSelection = true;
    }

    private static void TextStyleComboBoxDropDownClosed(object sender, EventArgs e)
    {
        _handleSelection = false;
        Keyboard.Focus(null);
    }

    private void UpdateTextStyleDataSource(TextStyleComboBox textStyleComboBox)
    {
        if (textStyleComboBox.SelectedValue != null)
        {
            BindingExpression bindingExpression = textStyleComboBox.GetBindingExpression(Selector.SelectedValueProperty);
            if (bindingExpression != null)
            {
                bindingExpression.UpdateSource();
            }

            _lastValidTextStyle = textStyleComboBox.SelectedValue;
        }
    }

}
