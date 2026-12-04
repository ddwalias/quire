#nullable disable
using System.Windows;
using System.Windows.Input;
using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class ParentPopupControlImpl
{
    [MirrorVerified("Release IL")]
    private FrameworkElement m_Parent;

    [MirrorVerified("Release IL")]
    public ParentPopupControlImpl(FrameworkElement parent)
    {
        m_Parent = parent;
    }

    [MirrorVerified("Release IL")]
    public UIElement Parent => m_Parent;

    [MirrorVerified("Release IL")]
    public bool HasCapture => Mouse.Captured == m_Parent;

    [MirrorVerified("Release IL")]
    internal event EventHandler InternalMenuModeChanged;

    private ButtonDropDown m_CurrentSelection;

    private bool m_IsPopupMode;

    public ButtonDropDown CurrentSelection
    {
        get
        {
            return m_CurrentSelection;
        }
        set
        {
            bool hadKeyboardFocus = false;
            if (m_CurrentSelection != null)
            {
                hadKeyboardFocus = m_CurrentSelection.IsKeyboardFocused;
                m_CurrentSelection.IsSelected = false;
            }
            m_CurrentSelection = value;
            if (m_CurrentSelection != null)
            {
                m_CurrentSelection.IsSelected = true;
                if (hadKeyboardFocus)
                {
                    m_CurrentSelection.Focus();
                }
            }
        }
    }

    public bool IsPopupMode
    {
        get
        {
            return m_IsPopupMode;
        }
        set
        {
            if (m_IsPopupMode != value)
            {
                m_IsPopupMode = value;
                if (m_IsPopupMode)
                {
                    if (!IsVisualDescendant(m_Parent, Mouse.Captured as Visual) && !IsOnPopup(m_Parent) && !Mouse.Capture(m_Parent, CaptureMode.SubTree))
                    {
                        m_IsPopupMode = false;
                    }
                    else
                    {
                        OnInternalMenuModeChanged(EventArgs.Empty);
                    }
                }
                else
                {
                    if (CurrentSelection != null)
                    {
                        CurrentSelection.IsPopupOpen = false;
                        CurrentSelection = null;
                    }
                    OnInternalMenuModeChanged(EventArgs.Empty);
                    SetSuspendPopupAnimation(m_Parent as ItemsControl, null, suspend: false);
                    if (HasCapture)
                    {
                        Mouse.Capture(null);
                    }
                    RestorePreviousFocus();
                }
            }
        }
    }

    private bool IsKeyboardFocusWithin
    {
        get
        {
            UIElement parent = m_Parent;
            if (parent != null)
            {
                return parent.IsKeyboardFocusWithin;
            }
            return false;
        }
    }

    public static void OnButtonDropDownPreviewClick(object sender, RoutedEventArgs e)
    {
        IPopupParentControl popupParentControl = (IPopupParentControl)sender;
        if (e.OriginalSource is ButtonDropDown { StaysOpenOnClick: false } && popupParentControl != null && popupParentControl.IsPopupMode)
        {
            popupParentControl.IsPopupMode = false;
            if (!IsOnPopup(popupParentControl as UIElement))
            {
                e.Handled = true;
            }
        }
    }

    public void ClosePopupOnMouseEvent(MouseButtonEventArgs e)
    {
        if (!e.Handled && (e.ChangedButton == MouseButton.Left || e.ChangedButton == MouseButton.Right) && IsPopupMode && e.OriginalSource is FrameworkElement frameworkElement && (frameworkElement == m_Parent || (object)frameworkElement.TemplatedParent == m_Parent || frameworkElement.TemplatedParent is BasePopupControl))
        {
            IsPopupMode = false;
            e.Handled = true;
        }
    }

    private static bool IsIgnoredCaptureType(IInputElement o)
    {
        if (o is BasePopupControl || o is ButtonDropDown)
        {
            return true;
        }
        return false;
    }

    private static BasePopupControl GetBasePopupControl(FrameworkElement elem)
    {
        while (elem.Parent is FrameworkElement)
        {
            if (elem is BasePopupControl)
            {
                return elem as BasePopupControl;
            }
            elem = elem.Parent as FrameworkElement;
        }
        return null;
    }

    private static ButtonDropDown FindButtonDropDown(FrameworkElement elem)
    {
        while (elem.Parent is FrameworkElement)
        {
            if (elem.TemplatedParent is ButtonDropDown)
            {
                return elem.TemplatedParent as ButtonDropDown;
            }
            elem = elem.Parent as FrameworkElement;
        }
        do
        {
            if (elem == null)
            {
                break;
            }
            elem = VisualTreeHelper.GetParent(elem) as FrameworkElement;
            if (elem != null && elem.TemplatedParent is ButtonDropDown)
            {
                return elem.TemplatedParent as ButtonDropDown;
            }
        }
        while (elem != null);
        return null;
    }

    public void OnIsSelectedChanged(object sender, RoutedPropertyChangedEventArgs<bool> e)
    {
        ButtonDropDown buttonDropDown = e.OriginalSource as ButtonDropDown;
        if (buttonDropDown != null)
        {
            if (e.NewValue)
            {
                if (CurrentSelection != buttonDropDown && buttonDropDown.GetPopupParent() == Parent)
                {
                    bool wasPopupOpen = false;
                    if (CurrentSelection != null)
                    {
                        wasPopupOpen = CurrentSelection.IsPopupOpen;
                        CurrentSelection.IsPopupOpen = false;
                    }
                    CurrentSelection = buttonDropDown;
                    if (((CurrentSelection != null) & wasPopupOpen) && CurrentSelection.IsPopupOpen != wasPopupOpen)
                    {
                        CurrentSelection.IsPopupOpen = wasPopupOpen;
                    }
                }
            }
            else if (CurrentSelection == buttonDropDown)
            {
                CurrentSelection = null;
            }
            e.Handled = true;
        }
    }

    private void RestorePreviousFocus()
    {
        if (IsKeyboardFocusWithin)
        {
            Keyboard.Focus(null);
        }
        DependencyObject parent = m_Parent.Parent;
        if (parent != null)
        {
            DependencyObject focusScope = FocusManager.GetFocusScope(parent);
            if (focusScope != null)
            {
                IInputElement focusedElement = FocusManager.GetFocusedElement(focusScope);
                if (ContainsElement(focusedElement))
                {
                    FocusManager.SetFocusedElement(focusScope, null);
                }
            }
        }
    }

    private bool ContainsElement(IInputElement element)
    {
        if (element == m_Parent)
        {
            return true;
        }
        DependencyObject current = element as DependencyObject;
        ButtonDropDown buttonDropDown = element as ButtonDropDown;
        while (current != null)
        {
            if (buttonDropDown != null)
            {
                current = buttonDropDown.Parent;
            }
            if ((object)current == m_Parent)
            {
                return true;
            }
            if (current == null)
            {
                break;
            }
            buttonDropDown = current as ButtonDropDown;
            if (ItemsControl.ItemsControlFromItemContainer(current) == m_Parent)
            {
                return true;
            }
            if (buttonDropDown == null)
            {
                break;
            }
        }
        return false;
    }

    internal static void SetSuspendPopupAnimation(ItemsControl itemsCont, ButtonDropDown ignore, bool suspend)
    {
        if (itemsCont == null)
        {
            return;
        }
        int count = itemsCont.Items.Count;
        for (int i = 0; i < count; i++)
        {
            if (itemsCont.ItemContainerGenerator.ContainerFromIndex(i) is ButtonDropDown buttonDropDown && buttonDropDown != ignore && buttonDropDown.IsPopupAnimationSuspended != suspend)
            {
                buttonDropDown.IsPopupAnimationSuspended = suspend;
                if (!suspend)
                {
                    SetSuspendPopupAnimation(buttonDropDown, null, suspend);
                }
            }
        }
    }

    internal static bool IsLogicalDescendant(DependencyObject reference, DependencyObject node)
    {
        if (node == null || reference == null)
        {
            return false;
        }
        if (node == reference)
        {
            return true;
        }
        while (node != null)
        {
            node = LogicalTreeHelper.GetParent(node);
            if (node == reference)
            {
                return true;
            }
        }
        return false;
    }

    internal static bool IsVisualDescendant(DependencyObject reference, DependencyObject node)
    {
        if (node == reference)
        {
            return true;
        }
        while (node != null)
        {
            if (node is Popup { Parent: not null } popup)
            {
                node = popup.Parent;
            }
            else if (node is ContentControl && ((ContentControl)node).Name == "PART_PopupContent")
            {
                node = LogicalTreeHelper.GetParent(node);
                if (node != null && !(node is Popup))
                {
                    node = LogicalTreeHelper.GetParent(node);
                }
            }
            else
            {
                node = FindParent(node);
            }
            if (node == reference)
            {
                return true;
            }
        }
        return false;
    }

    private static DependencyObject FindParent(DependencyObject dpo)
    {
        if (dpo is RibbonBar { Parent: not null } ribbonBar)
        {
            return ribbonBar.Parent;
        }
        if (dpo is RibbonTab { Parent: not null } ribbonTab)
        {
            return ribbonTab.Parent;
        }
        Visual visual = dpo as Visual;
        ContentElement contentElement = ((visual == null) ? (dpo as ContentElement) : null);
        if (contentElement != null)
        {
            dpo = ContentOperations.GetParent(contentElement);
            if (dpo != null)
            {
                return dpo;
            }
            if (contentElement is FrameworkContentElement frameworkContentElement)
            {
                return frameworkContentElement.Parent;
            }
        }
        else if (visual != null)
        {
            return VisualTreeHelper.GetParent(visual);
        }
        return null;
    }

    internal static bool IsChildOf(UIElement parent, UIElement pc)
    {
        if (pc == null)
        {
            return false;
        }
        FrameworkElement frameworkElement = VisualTreeHelper.GetParent(pc) as FrameworkElement;
        while (frameworkElement != null && frameworkElement != null)
        {
            if (frameworkElement == parent)
            {
                return true;
            }
            frameworkElement = VisualTreeHelper.GetParent(frameworkElement) as FrameworkElement;
        }
        frameworkElement = VisualTreeHelper.GetParent(pc) as FrameworkElement;
        while (frameworkElement != null && frameworkElement != null)
        {
            if (frameworkElement == parent)
            {
                return true;
            }
            frameworkElement = LogicalTreeHelper.GetParent(frameworkElement) as FrameworkElement;
        }
        return false;
    }

    internal static bool IsOnPopup(UIElement pc)
    {
        if (pc == null)
        {
            return false;
        }
        for (FrameworkElement frameworkElement = VisualTreeHelper.GetParent(pc) as FrameworkElement; frameworkElement != null; frameworkElement = frameworkElement.Parent as FrameworkElement)
        {
            if (frameworkElement is Popup || frameworkElement.Parent is Popup)
            {
                return true;
            }
        }
        return false;
    }

    private void OnInternalMenuModeChanged(EventArgs e)
    {
        if (InternalMenuModeChanged != null)
        {
            InternalMenuModeChanged(this, e);
        }
    }

    internal void OnTooltipOpening(ToolTipEventArgs e)
    {
        if (CurrentSelection != null)
        {
            if (!IsVisualDescendant(e.OriginalSource as DependencyObject, CurrentSelection) || (e.OriginalSource == CurrentSelection && CurrentSelection.IsPopupOpen))
            {
                e.Handled = true;
            }
        }
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad branches the first Mouse.Captured == popupParentControl return to a shared exit at offset 243 (beq 243 at #5) and tests IInputElement with isinst where Roslyn tests FrameworkElement at #19; the method is four instructions longer (252 vs 248)")]
    public static void OnLostMouseCapture(object sender, MouseEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
