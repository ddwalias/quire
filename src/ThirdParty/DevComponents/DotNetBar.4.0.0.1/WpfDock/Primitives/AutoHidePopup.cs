#nullable disable
using System.Windows;
using System;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Primitives;

internal partial class AutoHidePopup
{
    [MirrorVerified("Release IL")]
    public AutoHidePopup()
    {
        base.ClipToBounds = true;
        base.Focusable = true;
    }

    [MirrorVerified("Release IL")]
    private void OptionsContextMenuClosed(object sender, RoutedEventArgs e) => base.Focus();

    [MirrorVerified("Release IL")]
    internal void AutoHideCloseAnimationCompleted(object sender, EventArgs e) => CleanupPopup();

    [MirrorVerified("Release IL")]
    private DockWindow m_DockWindow;

    [MirrorVerified("Release IL")]
    public DockWindow DockWindow { get => m_DockWindow; set => m_DockWindow = value; }

    [MirrorVerified("Release IL")]
    internal void CleanupPopup()
    {
        (Parent as AutoHideAdorner).Children.Remove(this);
        if (Children.Count > 0 && Children[0] is SplitPanel)
        {
            SplitPanel obj = Children[0] as SplitPanel;
            DockWindowGroup popupGroup = obj.Children[0] as DockWindowGroup;
            popupGroup.SelectedContent = null;
            popupGroup.SelectedContentHeader = null;
            popupGroup.SelectedDockWindow = null;
            obj.Children.Clear();
        }
        Children.Clear();
    }

    [MirrorVerified("Release IL")]
    private DockWindowGroup GetGroup()
    {
        if (Children.Count > 0 && Children[0] is SplitPanel)
        {
            return (Children[0] as SplitPanel).Children[0] as DockWindowGroup;
        }
        return null;
    }

    protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
    {
        if (!(bool)e.NewValue && DockWindow != null)
        {
            DockWindowGroup dockWindowGroup = GetGroup();
            if (dockWindowGroup != null && dockWindowGroup.OptionsContextMenu == Keyboard.FocusedElement && Keyboard.FocusedElement is ContextMenu)
            {
                dockWindowGroup.OptionsContextMenu.Closed += OptionsContextMenuClosed;
                return;
            }
            DockWindow.AutoHideOpen = false;
        }
        base.OnIsKeyboardFocusWithinChanged(e);
    }
}
