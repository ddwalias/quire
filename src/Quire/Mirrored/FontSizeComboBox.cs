#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Quire;

public partial class FontSizeComboBox
{

    private static bool _handleSelection;

    private object _lastValidFontSize;

    private const int TextMaxLength = 4;

    public override void EndInit()
    {
        base.EndInit();
        PreviewGotKeyboardFocus += FontSizeComboBoxPreviewGotKeyboardFocus;
        PreviewLostKeyboardFocus += FontSizePreviewLostKeyboardFocus;
        PreviewKeyDown += FontSizeComboBoxPreviewKeyDown;
        SelectionChanged += FontSizeComboBoxSelectionChanged;
        DropDownOpened += FontSizeComboBoxDropDownOpened;
        DropDownClosed += FontSizeComboBoxDropDownClosed;
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (GetTemplateChild("PART_EditableTextBox") is TextBox textBox)
        {
            textBox.MaxLength = 4;
        }
    }

    private void FontSizeComboBoxPreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is FontSizeComboBox)
        {
            _lastValidFontSize = Text;
        }
    }

    private void FontSizePreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is FontSizeComboBox fontSizeComboBox)
        {
            fontSizeComboBox.Tag = fontSizeComboBox.Text;
            UpdateTagFontSizeDataSource();
        }
    }

    private void FontSizeComboBoxPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is FontSizeComboBox fontSizeComboBox && e != null && ((int)e.Key == 6 || (int)e.Key == 6))
        {
            fontSizeComboBox.Tag = fontSizeComboBox.Text;
            UpdateTagFontSizeDataSource();
            Keyboard.Focus(null);
            e.Handled = true;
        }
    }

    private void FontSizeComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is FontSizeComboBox fontSizeComboBox && e != null && _handleSelection && e.AddedItems != null && e.AddedItems.Count > 0)
        {
            _handleSelection = false;
            fontSizeComboBox.Tag = fontSizeComboBox.SelectedValue;
            UpdateTagFontSizeDataSource();
            _handleSelection = true;
        }
    }

    private static void FontSizeComboBoxDropDownOpened(object sender, EventArgs e)
    {
        _handleSelection = true;
    }

    private static void FontSizeComboBoxDropDownClosed(object sender, EventArgs e)
    {
        _handleSelection = false;
        Keyboard.Focus(null);
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad materializes the BindingStatus comparison chain as a bool (ceq/ldc.i4.1) before branching; Roslyn branches on each comparison")]
    public void UpdateTagFontSizeDataSource() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
