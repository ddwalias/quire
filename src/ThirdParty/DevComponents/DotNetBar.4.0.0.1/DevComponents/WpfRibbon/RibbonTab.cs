#nullable disable
using System.Windows.Media;
using System.Windows.Controls.Primitives;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonTab
{
    [MirrorVerified("Release IL")]
    private RibbonTabBorder m_TabBorder;

    [MirrorVerified("Release IL")]
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        m_TabBorder = base.GetTemplateChild("PART_RibbonTabBorder") as RibbonTabBorder;
        UpdateBorderRenderState();
        UpdateTabBorderColorClass();
    }

    [MirrorVerified("Release IL")]
    private void OnColorChanged(eRibbonTabColor newValue) => UpdateTabBorderColorClass();

    [MirrorVerified("Release IL")]
    protected virtual void OnUnselected(RoutedEventArgs e) => RaiseSelectedEvents(false, e);

    [MirrorVerified("Release IL")]
    private void RaiseSelectedEvents(bool newValue, RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        UpdateBorderRenderState();
    }

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        UpdateBorderRenderState();
    }

    [MirrorVerified("Release IL")]
    protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnIsKeyboardFocusWithinChanged(e);
        UpdateBorderRenderState();
    }

    [MirrorVerified("Release IL")]
    public RibbonTab() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ContextGroupProperty;

    [MirrorVerified("Release IL")]
    public ContextGroup ContextGroup { get => (ContextGroup)base.GetValue(ContextGroupProperty); set => base.SetValue(ContextGroupProperty, value); }

    [MirrorVerified("Release IL")]
    internal Ribbon ParentRibbon => ItemsControl.ItemsControlFromItemContainer(this) as Ribbon;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ColorProperty;

    [MirrorVerified("Release IL")]
    public eRibbonTabColor Color { get => (eRibbonTabColor)base.GetValue(ColorProperty); set => base.SetValue(ColorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsSelectedProperty;

    [MirrorVerified("Release IL")]
    public bool IsSelected { get => (bool)base.GetValue(IsSelectedProperty); set => base.SetValue(IsSelectedProperty, value); }

    public static readonly DependencyProperty TabColorProperty;

    private const string RibbonTabBorderName = "PART_RibbonTabBorder";

    internal static int MinimumTabWidth;

    private bool m_IsMinimizedState;

    private bool m_IsRibbonMenuOpen;

    private bool RibbonKeyTipsEnabled
    {
        get
        {
            Ribbon ribbon = GetRibbon();
            if (ribbon != null)
            {
                return ribbon.ShowKeyTips;
            }
            return false;
        }
    }

    internal bool IsMinimizedState
    {
        get
        {
            return m_IsMinimizedState;
        }
        set
        {
            if (m_IsMinimizedState != value)
            {
                m_IsMinimizedState = value;
                UpdateBorderRenderState();
            }
        }
    }

    internal bool IsRibbonMenuOpen
    {
        get
        {
            return m_IsRibbonMenuOpen;
        }
        set
        {
            if (m_IsRibbonMenuOpen != value)
            {
                m_IsRibbonMenuOpen = value;
                UpdateBorderRenderState();
            }
        }
    }

    static RibbonTab()
    {
        MinimumTabWidth = 24;
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RibbonTab), new FrameworkPropertyMetadata(typeof(RibbonTab)));
        IsSelectedProperty = Selector.IsSelectedProperty.AddOwner(typeof(RibbonTab), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal, OnIsSelectedChanged));
        ContextGroupProperty = DependencyProperty.Register("ContextGroup", typeof(ContextGroup), typeof(RibbonTab), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.AffectsParentArrange, OnContextGroupChanged));
        ColorProperty = DependencyProperty.Register("Color", typeof(eRibbonTabColor), typeof(RibbonTab), new FrameworkPropertyMetadata(eRibbonTabColor.Default, FrameworkPropertyMetadataOptions.AffectsRender, OnColorChanged));
        TabColorProperty = DependencyProperty.RegisterAttached("TabColor", typeof(eRibbonTabColor), typeof(RibbonTab), new PropertyMetadata(eRibbonTabColor.Default));
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        if (IsSelected)
        {
            Ribbon parentRibbon = ParentRibbon;
            if (parentRibbon != null)
            {
                parentRibbon.SelectedContent = newContent;
            }
        }
        if (oldContent is UIElement)
        {
            SetTabColor((UIElement)oldContent, eRibbonTabColor.Default);
        }
        if (newContent is UIElement)
        {
            SetTabColor((UIElement)newContent, Color);
        }
    }

    protected override void OnAccessKey(AccessKeyEventArgs e)
    {
        Ribbon parentRibbon = ParentRibbon;
        if (!IsSelected)
        {
            if (parentRibbon != null && parentRibbon.IsMinimized && !parentRibbon.IsRibbonMenuOpen)
            {
                parentRibbon.IsRibbonMenuOpen = true;
            }
            IsSelected = true;
        }
        if (parentRibbon != null)
        {
            parentRibbon.EnterKeyTipsMode();
        }
        base.OnAccessKey(e);
    }

    private static void OnColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as RibbonTab).OnColorChanged((eRibbonTabColor)e.NewValue);
    }

    private void UpdateTabBorderColorClass()
    {
        if (m_TabBorder == null)
        {
            return;
        }
        eRibbonTabColor color = Color;
        if (color == eRibbonTabColor.Default)
        {
            m_TabBorder.ColorClass = RibbonColors.RibbonTabClass;
        }
        else
        {
            m_TabBorder.ColorClass = RibbonColors.RibbonTabClass + color;
        }
    }

    private static void OnContextGroupChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as RibbonTab).OnContextGroupChanged(e.OldValue as ContextGroup, e.NewValue as ContextGroup);
    }

    private void OnContextGroupChanged(ContextGroup oldGroup, ContextGroup newGroup)
    {
        if (oldGroup != null)
        {
            oldGroup.LinkedTabs.Remove(this);
        }
        if (newGroup != null)
        {
            newGroup.LinkedTabs.Add(this);
        }
    }

    private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        RibbonTab ribbonTab = d as RibbonTab;
        if ((bool)e.NewValue)
        {
            ribbonTab.OnSelected(new RoutedEventArgs(Selector.SelectedEvent, ribbonTab));
        }
        else
        {
            ribbonTab.OnUnselected(new RoutedEventArgs(Selector.UnselectedEvent, ribbonTab));
        }
        ribbonTab.UpdateBorderRenderState();
    }

    protected virtual void OnSelected(RoutedEventArgs e)
    {
        if (Content is UIElement)
        {
            UIElement content = (UIElement)Content;
            content.ClearValue(TabColorProperty);
            SetTabColor(content, Color);
        }
        RaiseSelectedEvents(newValue: true, e);
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (!e.Handled && e.NewFocus == this && !IsSelected)
        {
            IsSelected = true;
        }
    }

    protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && e.Source == this)
        {
            Ribbon ribbon = GetRibbon();
            if (ribbon != null && ribbon.AutoExpand)
            {
                ribbon.IsMinimized = !ribbon.IsMinimized;
                e.Handled = true;
            }
        }
        base.OnMouseDoubleClick(e);
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        if (!WinApi.KeyValidated)
        {
            return;
        }
        if (e.Source == this && (!IsSelected || (m_IsMinimizedState && !m_IsRibbonMenuOpen)))
        {
            if (!IsSelected)
            {
                IsSelected = true;
            }
            e.Handled = true;
            if (m_IsMinimizedState && !m_IsRibbonMenuOpen)
            {
                Ribbon ribbon = GetRibbon();
                if (ribbon != null)
                {
                    ribbon.IsRibbonMenuOpen = true;
                }
            }
        }
    }

    private Ribbon GetRibbon()
    {
        if (TemplatedParent is Ribbon)
        {
            return TemplatedParent as Ribbon;
        }
        if (Parent is Ribbon)
        {
            return Parent as Ribbon;
        }
        DependencyObject reference = this;
        while (reference != null)
        {
            reference = VisualTreeHelper.GetParent(reference);
            if (reference is Ribbon)
            {
                return reference as Ribbon;
            }
        }
        return null;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (IsSelected)
        {
            UpdateBorderRenderState();
        }
    }

    internal void UpdateBorderRenderState()
    {
        if (m_TabBorder == null)
        {
            return;
        }
        eRibbonTabRenderingState state = eRibbonTabRenderingState.Normal;
        if (IsKeyboardFocusWithin && RibbonKeyTipsEnabled)
        {
            state = eRibbonTabRenderingState.Focused;
        }
        else if (IsMouseOver)
        {
            if (IsSelected)
            {
                Rect bounds = new Rect(default(Point), RenderSize);
                if (m_IsMinimizedState)
                {
                    if (m_IsRibbonMenuOpen)
                    {
                        state = eRibbonTabRenderingState.Selected;
                    }
                    else if (bounds.Contains(Mouse.GetPosition(this)))
                    {
                        state = eRibbonTabRenderingState.Hover;
                    }
                }
                else if (bounds.Contains(Mouse.GetPosition(this)))
                {
                    state = eRibbonTabRenderingState.HoverSelected;
                }
                else
                {
                    state = eRibbonTabRenderingState.Selected;
                }
            }
            else
            {
                state = eRibbonTabRenderingState.Hover;
            }
        }
        else if (IsSelected && (!m_IsMinimizedState || m_IsRibbonMenuOpen))
        {
            state = eRibbonTabRenderingState.Selected;
        }
        if (m_TabBorder.TabState != state)
        {
            m_TabBorder.TabState = state;
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        Size result = base.MeasureOverride(constraint);
        if (Math.Ceiling(result.Width) < Math.Ceiling(constraint.Width) && ContextGroup != null && ContextGroup.Visibility == Visibility.Visible && ContextGroup.LinkedTabs.Count == 1)
        {
            ContextGroup.Measure(constraint);
            if (ContextGroup.DesiredSize.Width > result.Width)
            {
                result.Width = Math.Ceiling(ContextGroup.DesiredSize.Width);
            }
        }
        return result;
    }

    [AttachedPropertyBrowsableForChildren]
    public static eRibbonTabColor GetTabColor(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (eRibbonTabColor)element.GetValue(TabColorProperty);
    }

    public static void SetTabColor(UIElement element, eRibbonTabColor tabColor)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(TabColorProperty, tabColor);
    }
}
