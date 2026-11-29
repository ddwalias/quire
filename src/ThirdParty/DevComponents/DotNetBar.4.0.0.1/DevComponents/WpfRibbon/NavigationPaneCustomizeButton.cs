#nullable disable
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System;
using System.Collections.Generic;
using System.Windows.Controls.Primitives;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class NavigationPaneCustomizeButton
{
    [MirrorVerified("Release IL")]
    protected override void OnPreviewMouseRightButtonUp(MouseButtonEventArgs e)
    {
        e.Handled = true;
        base.OnPreviewMouseRightButtonUp(e);
    }

    [MirrorVerified("Release IL")]
    private void MenuItemSelectPaneClick(object sender, RoutedEventArgs e) => ((sender as MenuItem).Tag as PaneItem).IsSelected = true;

    [MirrorVerified("Release IL")]
    private void CustomizeMenuOpened(object sender, RoutedEventArgs e) => IsCustomizeMenuOpen = true;

    [MirrorVerified("Release IL")]
    private void ShowNavPaneOptions(object sender, RoutedEventArgs e) => GetNavigationPane().ShowOptionsDialog();

    [MirrorVerified("Release IL")]
    public NavigationPaneCustomizeButton() { }

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey IsCustomizeMenuOpenPropertyKey;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsCustomizeMenuOpenProperty;

    [MirrorVerified("Release IL")]
    public bool IsCustomizeMenuOpen { get => (bool)base.GetValue(IsCustomizeMenuOpenProperty); internal set => base.SetValue(IsCustomizeMenuOpenPropertyKey, value); }

    [MirrorVerified("Release IL")]
    protected override void OnClick()
    {
        ContextMenu = FindResource(new ComponentResourceKey(typeof(NavigationPane), "NavPaneCustomizeContextMenu")) as ContextMenu;
        SetupContextMenu();
        if (ContextMenu != null)
        {
            ContextMenu.IsOpen = true;
        }
        base.OnClick();
    }

    [MirrorVerified("Release IL")]
    private void SetupContextMenu()
    {
        ContextMenu contextMenu = ContextMenu;
        if (contextMenu == null)
        {
            return;
        }
        NavigationPane navigationPane = GetNavigationPane();
        if (navigationPane == null)
        {
            return;
        }
        contextMenu.Closed += CustomizeMenuClosed;
        contextMenu.Opened += CustomizeMenuOpened;
        contextMenu.PlacementTarget = this;
        contextMenu.Placement = PlacementMode.Right;
        contextMenu.VerticalOffset = ActualHeight / 2.0;
        foreach (MenuItem menuItem in contextMenu.Items)
        {
            if (menuItem.Header == null)
            {
                continue;
            }
            if ((string)menuItem.Header == NavigationPane.SystemAddRemoveMenuItem)
            {
                menuItem.Name = NavigationPane.SystemAddRemoveMenuItem;
                menuItem.Header = navigationPane.SystemText.AddRemoveButtons;
                menuItem.Items.Clear();
                foreach (object entry in navigationPane.Items)
                {
                    if (entry is PaneItem paneItem)
                    {
                        MenuItem paneMenuItem = new MenuItem();
                        paneMenuItem.Style = TryFindResource(new ComponentResourceKey(typeof(Ribbon), "FlatMenuItem")) as Style;
                        paneMenuItem.Header = CloningMachine.GetObjectCopy(paneItem.Header, deepCopy: false);
                        paneMenuItem.Icon = CloningMachine.GetObjectCopy((paneItem.ImageSmall != null) ? paneItem.ImageSmall : paneItem.Image, deepCopy: false);
                        paneMenuItem.IsChecked = paneItem.Visibility == Visibility.Visible;
                        paneMenuItem.Tag = paneItem;
                        paneMenuItem.Click += ShowHidePaneItemClick;
                        menuItem.Items.Add(paneMenuItem);
                    }
                }
            }
            else if ((string)menuItem.Header == NavigationPane.SystemShowMoreButtonsMenuItem)
            {
                menuItem.Name = NavigationPane.SystemShowMoreButtonsMenuItem;
                menuItem.Header = navigationPane.SystemText.ShowMoreButtons;
                menuItem.Click += ShowMoreButtonsClick;
                menuItem.IsEnabled = navigationPane.Items.Count > navigationPane.LargeItemsCount;
            }
            else if ((string)menuItem.Header == NavigationPane.SystemShowFewerButtonsMenuItem)
            {
                menuItem.Name = NavigationPane.SystemShowFewerButtonsMenuItem;
                menuItem.Header = navigationPane.SystemText.ShowFewerButtons;
                menuItem.Click += ShowFewerButtonsClick;
                menuItem.IsEnabled = navigationPane.LargeItemsCount > 0;
            }
            else if ((string)menuItem.Header == NavigationPane.SystemNavPaneOptionMenuItem)
            {
                menuItem.Name = NavigationPane.SystemNavPaneOptionMenuItem;
                menuItem.Header = navigationPane.SystemText.NavigationPaneOptions;
                menuItem.Click += ShowNavPaneOptions;
            }
        }
        bool separatorAdded = false;
        foreach (object entry in navigationPane.Items)
        {
            if (entry is not PaneItem overflowPane)
            {
                break;
            }

            Rect layoutSlot = LayoutInformation.GetLayoutSlot(overflowPane);
            if (layoutSlot.X < -100.0)
            {
                MenuItem overflowMenuItem = new MenuItem();
                overflowMenuItem.Style = TryFindResource(new ComponentResourceKey(typeof(Ribbon), "FlatMenuItem")) as Style;
                overflowMenuItem.Tag = overflowPane;
                overflowMenuItem.Header = CloningMachine.GetObjectCopy(overflowPane.Header, deepCopy: false);
                overflowMenuItem.Icon = CloningMachine.GetObjectCopy((overflowPane.ImageSmall != null) ? overflowPane.ImageSmall : overflowPane.Image, deepCopy: false);
                overflowMenuItem.IsChecked = overflowPane.IsSelected;
                overflowMenuItem.Click += MenuItemSelectPaneClick;
                if (!separatorAdded)
                {
                    Separator separator = new Separator();
                    separator.Style = TryFindResource(new ComponentResourceKey(typeof(Ribbon), "FlatSeparator")) as Style;
                    contextMenu.Items.Add(separator);
                    separatorAdded = true;
                }

                contextMenu.Items.Add(overflowMenuItem);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private void ShowMoreButtonsClick(object sender, RoutedEventArgs e)
    {
        GetNavigationPane().LargeItemsCount++;
    }

    [MirrorVerified("Release IL")]
    private void ShowFewerButtonsClick(object sender, RoutedEventArgs e)
    {
        GetNavigationPane().LargeItemsCount--;
    }

    [MirrorVerified("Release IL")]
    private NavigationPane GetNavigationPane()
    {
        if (Parent is NavigationPanePanel)
        {
            return ((NavigationPanePanel)(object)Parent).TemplatedParent as NavigationPane;
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    private void CustomizeMenuClosed(object sender, RoutedEventArgs e)
    {
        IsCustomizeMenuOpen = false;
        ContextMenu contextMenu = sender as ContextMenu;
        contextMenu.Closed -= CustomizeMenuClosed;
        contextMenu.Opened -= CustomizeMenuOpened;
        List<object> list = new List<object>();
        foreach (object entry in contextMenu.Items)
        {
            if (entry is MenuItem menuItem)
            {
                if (menuItem.Name == NavigationPane.SystemAddRemoveMenuItem)
                {
                    menuItem.Header = NavigationPane.SystemAddRemoveMenuItem;
                    menuItem.Items.Clear();
                }
                else if (menuItem.Name == NavigationPane.SystemShowMoreButtonsMenuItem)
                {
                    menuItem.Header = NavigationPane.SystemShowMoreButtonsMenuItem;
                    menuItem.Click -= ShowMoreButtonsClick;
                }
                else if (menuItem.Name == NavigationPane.SystemShowFewerButtonsMenuItem)
                {
                    menuItem.Header = NavigationPane.SystemShowFewerButtonsMenuItem;
                    menuItem.Click -= ShowFewerButtonsClick;
                }
                else if (menuItem.Name == NavigationPane.SystemNavPaneOptionMenuItem)
                {
                    menuItem.Header = NavigationPane.SystemNavPaneOptionMenuItem;
                    menuItem.Click -= ShowNavPaneOptions;
                }
                else if (menuItem.Tag is PaneItem)
                {
                    list.Add(menuItem);
                }
            }
            else if (entry is Separator)
            {
                list.Add(entry);
            }
        }
        foreach (object staleItem in list)
        {
            contextMenu.Items.Remove(staleItem);
        }
    }

    [MirrorVerified("Release IL")]
    private void ShowHidePaneItemClick(object sender, RoutedEventArgs e)
    {
        MenuItem obj = sender as MenuItem;
        PaneItem paneItem = obj.Tag as PaneItem;
        if (obj.IsChecked)
        {
            paneItem.Visibility = Visibility.Collapsed;
        }
        else
        {
            paneItem.Visibility = Visibility.Visible;
        }
    }

    [MirrorVerified("Release IL")]
    static NavigationPaneCustomizeButton()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationPaneCustomizeButton), new FrameworkPropertyMetadata((object)typeof(NavigationPaneCustomizeButton)));
        IsCustomizeMenuOpenPropertyKey = DependencyProperty.RegisterReadOnly("IsCustomizeMenuOpen", typeof(bool), typeof(NavigationPaneCustomizeButton), new PropertyMetadata((object)false));
        IsCustomizeMenuOpenProperty = IsCustomizeMenuOpenPropertyKey.DependencyProperty;
    }
}
