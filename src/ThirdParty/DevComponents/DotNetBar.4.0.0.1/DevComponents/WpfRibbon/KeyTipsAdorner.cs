#nullable disable
using System.Windows.Controls;
using System.Collections.Generic;
using System.Media;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Quire.DevComponents.WpfRibbon.KeyTips;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class KeyTipsAdorner
{
    [MirrorVerified("Release IL")]
    private Control m_RootControl;

    [MirrorVerified("Release IL")]
    public Control RootControl { get => m_RootControl; set => m_RootControl = value; }

    [MirrorVerified("Release IL")]
    private string m_KeyTipsStack = "";

    [MirrorVerified("Release IL")]
    private object m_ContextObject;

    [MirrorVerified("Release IL")]
    private List<UIElement> m_ActiveKeyTipElements = new List<UIElement>(50);

    [MirrorVerified("Release IL")]
    public string KeyTipsStack
    {
        get
        {
            return m_KeyTipsStack;
        }
        set
        {
            if (value == null)
            {
                value = "";
            }
            if (m_KeyTipsStack != value)
            {
                m_KeyTipsStack = value;
                InvalidateVisual();
            }
        }
    }

    [MirrorVerified("Release IL")]
    public object ContextObject
    {
        get
        {
            return m_ContextObject;
        }
        set
        {
            m_ContextObject = value;
            InvalidateVisual();
        }
    }

    [MirrorVerified("Release IL")]
    public KeyTipsAdorner(UIElement elem)
        : base(elem)
    {
        m_RootControl = elem as Control;
    }

    [MirrorVerified("Release IL")]
    protected override void OnRender(DrawingContext drawingContext)
    {
        KeyTipColors enabledColors = GetEnabledColors();
        KeyTipColors disabledColors = GetDisabledColors();
        m_ActiveKeyTipElements.Clear();
        KeyTipRenderInfo keyTipRenderInfo = new KeyTipRenderInfo();
        keyTipRenderInfo.EnabledColors = enabledColors;
        keyTipRenderInfo.DisabledColors = disabledColors;
        if (m_RootControl != null)
        {
            keyTipRenderInfo.Typeface = new Typeface(m_RootControl.FontFamily, m_RootControl.FontStyle, m_RootControl.FontWeight, m_RootControl.FontStretch);
            keyTipRenderInfo.FontSize = m_RootControl.FontSize;
        }
        else if (m_ContextObject is Control)
        {
            Control control = m_ContextObject as Control;
            keyTipRenderInfo.Typeface = new Typeface(control.FontFamily, control.FontStyle, control.FontWeight, control.FontStretch);
            keyTipRenderInfo.FontSize = control.FontSize;
        }
        else
        {
            keyTipRenderInfo.Typeface = new Typeface("Arial");
            keyTipRenderInfo.FontSize = 8.25;
        }
        keyTipRenderInfo.KeyTipsStack = KeyTipsStack;
        keyTipRenderInfo.Adorner = this;
        if (m_RootControl is Ribbon)
        {
            keyTipRenderInfo.UseSpecKeyTipPositioning = ((Ribbon)m_RootControl).UseSpecKeyTipPositioning;
            keyTipRenderInfo.RibbonMenuMode = ((Ribbon)m_RootControl).IsRibbonMenuOpen && m_ContextObject is RibbonTab;
        }
        keyTipRenderInfo.ActiveKeyTipsElements = m_ActiveKeyTipElements;
        KeyTipRenderer renderer = null;
        object target = m_RootControl;
        if (m_ContextObject != null)
        {
            target = m_ContextObject;
        }

        renderer = KeyTipRenderFactory.GetRenderer(target);
        if (renderer != null)
        {
            renderer.Render(drawingContext, target, keyTipRenderInfo);
        }
    }

    [MirrorVerified("Release IL")]
    private KeyTipColors GetDisabledColors()
    {
        KeyTipColors keyTipColors = new KeyTipColors();
        keyTipColors.Background = FindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.KeyTipsDisabledBackground)) as Brush;
        if (FindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.KeyTipsDisabledBorder)) is Brush brush)
        {
            keyTipColors.Border = new Pen(brush, 1.0);
            ((Freezable)keyTipColors.Border).Freeze();
        }
        keyTipColors.Foreground = FindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.KeyTipsDisabledForeground)) as Brush;
        return keyTipColors;
    }

    [MirrorVerified("Release IL")]
    private KeyTipColors GetEnabledColors()
    {
        KeyTipColors keyTipColors = new KeyTipColors();
        keyTipColors.Background = FindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.KeyTipsEnabledBackground)) as Brush;
        if (FindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.KeyTipsEnabledBorder)) is Brush brush)
        {
            keyTipColors.Border = new Pen(brush, 1.0);
            ((Freezable)keyTipColors.Border).Freeze();
        }
        keyTipColors.Foreground = FindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.KeyTipsEnabledForeground)) as Brush;
        return keyTipColors;
    }

    [MirrorVerified("Release IL")]
    internal bool ProcessTextInput(TextCompositionEventArgs e)
    {
        bool markAsHandled = e.Handled;
        bool result = ProcessKeyInput(GetInputText(e), ref markAsHandled);
        e.Handled = markAsHandled;
        return result;
    }

    [MirrorVerified("Release IL")]
    private string GetInputText(TextCompositionEventArgs e)
    {
        if (e.SystemText != "")
        {
            return e.SystemText;
        }
        return e.Text;
    }

    [MirrorVerified("Release IL")]
    private bool ProcessKeyInput(string textInput, ref bool markAsHandled)
    {
        string text = m_KeyTipsStack + textInput.ToUpper();
        bool flag = false;
        foreach (UIElement activeKeyTipElement in m_ActiveKeyTipElements)
        {
            string keyTip = Ribbon.GetKeyTip(activeKeyTipElement);
            if (keyTip == text)
            {
                markAsHandled = true;
                return ExecuteAction(activeKeyTipElement);
            }
            if (keyTip.StartsWith(text))
            {
                flag = true;
            }
        }
        if (flag)
        {
            KeyTipsStack = text;
            markAsHandled = true;
        }
        else
        {
            SystemSounds.Beep.Play();
        }
        return false;
    }

    [MirrorVerified("Release IL")]
    public bool ExecuteAction(UIElement elem)
    {
        if (elem is RibbonTab)
        {
            if (m_RootControl is Ribbon ribbon)
            {
                ribbon.ShowKeyTipsForContext(elem as RibbonTab);
            }
            else
            {
                RibbonTab ribbonTab = elem as RibbonTab;
                if (!ribbonTab.IsSelected)
                {
                    ribbonTab.IsSelected = true;
                }
                ContextObject = ribbonTab;
            }
            return false;
        }
        if (elem is ButtonDropDown)
        {
            ButtonDropDown buttonDropDown = elem as ButtonDropDown;
            if ((buttonDropDown.Role == eButtonRole.DropDown || buttonDropDown.Role == eButtonRole.SplitButton) && buttonDropDown.HasItems)
            {
                buttonDropDown.ClickHeader();
                return false;
            }
            buttonDropDown.InternalOnClick(userInitiated: true);
        }
        else if (elem is RibbonBar)
        {
            (elem as RibbonBar).InvokeLaunchDialog();
        }
        else
        {
            Ribbon ribbon2 = m_RootControl as Ribbon;
            AutomationPeer automationPeer = UIElementAutomationPeer.CreatePeerForElement(elem);
            if (ribbon2 != null && automationPeer != null && automationPeer.IsControlElement() && automationPeer.IsEnabled())
            {
                if (automationPeer.GetPattern(PatternInterface.ExpandCollapse) is IExpandCollapseProvider expandCollapseProvider)
                {
                    ribbon2.ShowKeyTips = false;
                    elem.Focus();
                    expandCollapseProvider.Expand();
                    return false;
                }
                if (automationPeer.GetPattern(PatternInterface.Toggle) is IToggleProvider toggleProvider)
                {
                    toggleProvider.Toggle();
                    return true;
                }
                if (automationPeer.GetPattern(PatternInterface.Invoke) is InvokePattern invokePattern)
                {
                    invokePattern.Invoke();
                }
            }
        }
        return true;
    }
}
