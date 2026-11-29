#nullable disable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Quire.Controls.Core.Dialogs;

namespace Quire.MessageBoxes;

public partial class SaveAndSyncErrorWarningDialog
{
    private SaveAndSyncErrorWarningDialog(Window ownerWindow, string caption, IEnumerable<ErrorWarningTabData> tabs)
        : base(ownerWindow, caption)
    {
        InitializeComponent();
        _tabControl.ItemsSource = tabs;
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        ((DependencyObject)this).ClearValue(Window.SizeToContentProperty);
        ((DependencyObject)this).ClearValue(FrameworkElement.MaxHeightProperty);
    }

    public static SaveAndSyncDialogResult Show(Window ownerWindow, string title, IEnumerable<ErrorWarningTabData> tabs)
    {
        SaveAndSyncErrorWarningDialog dialog = new SaveAndSyncErrorWarningDialog(ownerWindow, title, tabs);
        bool hasErrors = tabs.Any((ErrorWarningTabData item) => item.IsError);
        if (!hasErrors)
        {
            dialog.AddButton("SaveAndSync", SaveAndSyncDialogResult.SaveAndSync);
        }

        dialog.AddButton("SaveWithoutSync", SaveAndSyncDialogResult.SaveWithoutSync);
        dialog.AddButton("Cancel", SaveAndSyncDialogResult.Cancel);
        dialog.SetMessageImageAndButtons(null, hasErrors ? MessageBoxImage.Hand : MessageBoxImage.Exclamation, hasErrors ? "SaveWithoutSync" : "SaveAndSync", "Cancel");
        dialog.ShowDialog();
        if (!DebugTools.AssertNotNull(dialog.Result, null).Failed)
        {
            return dialog.Result.Value;
        }

        return SaveAndSyncDialogResult.None;
    }

    protected override TextBlock Message => null;

    protected override Image Image => _image;

    protected override ItemsControl Buttons => _buttons;
}
