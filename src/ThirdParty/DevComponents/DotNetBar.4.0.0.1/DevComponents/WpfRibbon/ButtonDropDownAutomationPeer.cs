#nullable disable
using System.Windows;
using System.Windows.Automation.Peers;
using System;
using System.Windows.Automation;
using System.Windows.Automation.Provider;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ButtonDropDownAutomationPeer
{
    [MirrorVerified("Release IL")]
    public ButtonDropDownAutomationPeer(ButtonDropDown owner) : base(owner) { }

    [MirrorVerified("Release IL")]
    protected override AutomationControlType GetAutomationControlTypeCore() => (AutomationControlType)0;

    [MirrorVerified("Release IL")]
    void IExpandCollapseProvider.Collapse()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }
        ButtonDropDown buttonDropDown = (ButtonDropDown)Owner;
        if (!buttonDropDown.HasItems)
        {
            throw new InvalidOperationException("Operation cannot be performed");
        }
        buttonDropDown.IsPopupOpen = false;
    }

    [MirrorVerified("Release IL")]
    void IExpandCollapseProvider.Expand()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }
        ButtonDropDown buttonDropDown = (ButtonDropDown)Owner;
        if (!buttonDropDown.HasItems)
        {
            throw new InvalidOperationException("Operation cannot be performed");
        }
        buttonDropDown.OpenPopup();
    }

    [MirrorVerified("Release IL")]
    void IInvokeProvider.Invoke()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }
        ButtonDropDown buttonDropDown = (ButtonDropDown)Owner;
        if (buttonDropDown.Role == eButtonRole.SplitButton || (buttonDropDown.Role == eButtonRole.MenuItem && !buttonDropDown.HasItems))
        {
            buttonDropDown.InternalOnClick(userInitiated: false);
        }
        else
        {
            buttonDropDown.ClickHeader();
        }
    }

    [MirrorVerified("Release IL")]
    void IToggleProvider.Toggle()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }
        ButtonDropDown buttonDropDown = (ButtonDropDown)Owner;
        if (!buttonDropDown.IsCheckable)
        {
            throw new InvalidOperationException("Operation cannot be performed.");
        }
        buttonDropDown.IsChecked = !buttonDropDown.IsChecked;
    }

    [MirrorVerified("Release IL")]
    internal void RaiseExpandCollapseAutomationEvent(bool oldValue, bool newValue)
    {
        RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, oldValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed, newValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed);
    }

    [MirrorVerified("Release IL")]
    ExpandCollapseState IExpandCollapseProvider.ExpandCollapseState
    {
        get
        {
            ExpandCollapseState result = ExpandCollapseState.Collapsed;
            ButtonDropDown buttonDropDown = (ButtonDropDown)Owner;
            if (!buttonDropDown.HasItems)
            {
                return ExpandCollapseState.LeafNode;
            }
            if (buttonDropDown.IsPopupOpen)
            {
                result = ExpandCollapseState.Expanded;
            }
            return result;
        }
    }

    [MirrorVerified("Release IL")]
    ToggleState IToggleProvider.ToggleState
    {
        get
        {
            if (!((ButtonDropDown)Owner).IsChecked)
            {
                return ToggleState.Off;
            }
            return ToggleState.On;
        }
    }
}
