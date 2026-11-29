#nullable disable
using System.Windows;
using System.Windows.Controls;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Markup;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class NavigationPaneCustomizeDialog
{
    [MirrorVerified("Release IL")]
    public NavigationPaneCustomizeDialog()
    {
        InitializeComponent();
    }

    [MirrorVerified("Release IL")]
    private bool _DataChanged;

    [MirrorVerified("Release IL")]
    private void CheckedChanged(object sender, RoutedEventArgs e) => _DataChanged = true;

    [MirrorVerified("Release IL")]
    private bool _Reordered;

    [MirrorVerified("Release IL")]
    private void ResetItems(object sender, RoutedEventArgs e)
    {
        Initialize(NavigationPane);
        _Reordered = false;
        _DataChanged = false;
    }

    [MirrorVerified("Release IL")]
    private PaneItemDescriptionList GetPaneItemDescriptionList() => PaneItems.ItemsSource as PaneItemDescriptionList;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty NavigationPaneProperty = DependencyProperty.Register("NavigationPane", typeof(NavigationPane), typeof(NavigationPaneCustomizeDialog), new UIPropertyMetadata(null));

    [MirrorVerified("Release IL")]
    public NavigationPane NavigationPane { get => (NavigationPane)base.GetValue(NavigationPaneProperty); set => base.SetValue(NavigationPaneProperty, value); }

    [MirrorVerified("Release IL")]
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        nint handle = new WindowInteropHelper(this).Handle;
        int windowLong = WinApi.GetWindowLong(handle, -20);
        WinApi.SetWindowLong(handle, -20, windowLong | 1);
        WinApi.SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0, 39);
        _DataChanged = false;
        _Reordered = false;
    }

    [MirrorVerified("Release IL")]
    public void Initialize(NavigationPane np)
    {
        NavigationPane = np;
        PaneItemDescriptionList itemsSource = new PaneItemDescriptionList(np);
        PaneItems.ItemsSource = itemsSource;
        if (!np.Items.CanSort)
        {
            ButtonMoveDown.IsEnabled = false;
            ButtonMoveUp.IsEnabled = false;
        }
    }

    [MirrorVerified("Release IL")]
    private void OkButtonClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        if (_DataChanged)
        {
            PaneItemDescriptionList paneItemDescriptionList = GetPaneItemDescriptionList();
            NavigationPane navigationPane = NavigationPane;
            if (_Reordered)
            {
                for (int i = 0; i < paneItemDescriptionList.Count; i++)
                {
                    PaneItemDescription paneItemDescription = paneItemDescriptionList[i];
                    if (i != navigationPane.Items.IndexOf(paneItemDescription.PaneItem))
                    {
                        navigationPane.Items.Remove(paneItemDescription.PaneItem);
                        navigationPane.Items.Insert(i, paneItemDescription.PaneItem);
                    }
                }
            }
            foreach (PaneItemDescription item in paneItemDescriptionList)
            {
                item.PaneItem.Visibility = item.IsVisible ? Visibility.Visible : Visibility.Collapsed;
            }
        }
        Close();
    }

    [MirrorVerified("Release IL")]
    private void MoveItemUp(object sender, RoutedEventArgs e)
    {
        if (PaneItems.SelectedIndex <= 0)
        {
            return;
        }

        PaneItemDescriptionList paneItemDescriptionList = GetPaneItemDescriptionList();
        PaneItemDescription item = paneItemDescriptionList[PaneItems.SelectedIndex];
        int selectedIndex = PaneItems.SelectedIndex;
        paneItemDescriptionList.RemoveAt(selectedIndex);
        selectedIndex--;
        paneItemDescriptionList.Insert(selectedIndex, item);
        PaneItems.SelectedIndex = selectedIndex;
        _Reordered = true;
        _DataChanged = true;
    }

    [MirrorVerified("Release IL")]
    private void MoveItemDown(object sender, RoutedEventArgs e)
    {
        if (PaneItems.SelectedIndex < 0 || PaneItems.SelectedIndex >= PaneItems.Items.Count - 1)
        {
            return;
        }

        PaneItemDescriptionList paneItemDescriptionList = GetPaneItemDescriptionList();
        PaneItemDescription item = paneItemDescriptionList[PaneItems.SelectedIndex];
        int selectedIndex = PaneItems.SelectedIndex;
        paneItemDescriptionList.RemoveAt(selectedIndex);
        selectedIndex++;
        paneItemDescriptionList.Insert(selectedIndex, item);
        PaneItems.SelectedIndex = selectedIndex;
        _Reordered = true;
        _DataChanged = true;
    }
}
