#nullable disable
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class Qat
{
    [MirrorVerified("Release IL")]
    private QatOverflowPanel m_OverflowPanel;

    [MirrorVerified("Release IL")]
    public override void OnApplyTemplate()
    {
        m_OverflowPanel = base.GetTemplateChild("PART_OverflowPanel") as QatOverflowPanel;
        base.OnApplyTemplate();
    }

    [MirrorVerified("Release IL")]
    internal static readonly DependencyPropertyKey IsOverflowItemPropertyKey;

    [MirrorVerified("Release IL")]
    internal static void SetIsOverflowItem(DependencyObject element, object value) => element.SetValue(IsOverflowItemPropertyKey, value);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsOverflowOpenProperty;

    [MirrorVerified("Release IL")]
    private object OpenPopupOnLoad(object arg)
    {
        base.CoerceValue(IsOverflowOpenProperty);
        return null;
    }

    [MirrorVerified("Release IL")]
    public Qat() { }

    [MirrorVerified("Release IL")]
    internal QatOverflowPanel OverflowPanel => m_OverflowPanel;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsAboveRibbonProperty;

    [MirrorVerified("Release IL")]
    internal static readonly DependencyPropertyKey IsAboveRibbonPropertyKey;

    [MirrorVerified("Release IL")]
    public bool IsAboveRibbon { get => (bool)base.GetValue(IsAboveRibbonProperty); internal set => base.SetValue(IsAboveRibbonPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HasOverflowItemsProperty;

    [MirrorVerified("Release IL")]
    internal static readonly DependencyPropertyKey HasOverflowItemsPropertyKey;

    [MirrorVerified("Release IL")]
    public bool HasOverflowItems { get => (bool)base.GetValue(HasOverflowItemsProperty); internal set => base.SetValue(HasOverflowItemsPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public bool IsOverflowOpen { get => (bool)base.GetValue(IsOverflowOpenProperty); set => base.SetValue(IsOverflowOpenProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsActiveProperty;

    [MirrorVerified("Release IL")]
    public bool IsActive { get => (bool)base.GetValue(IsActiveProperty); set => base.SetValue(IsActiveProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsGlassEnabledProperty;

    [MirrorVerified("Release IL")]
    public bool IsGlassEnabled { get => (bool)base.GetValue(IsGlassEnabledProperty); set => base.SetValue(IsGlassEnabledProperty, value); }

    public static readonly DependencyProperty IsOverflowItemProperty;

    private const string OverflowButtonName = "PART_OverflowButton";

    private const string OverflowPanelName = "PART_OverflowPanel";

    static Qat()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Qat), new FrameworkPropertyMetadata(typeof(Qat)));
        IsOverflowItemPropertyKey = DependencyProperty.RegisterAttachedReadOnly("IsOverflowItem", typeof(bool), typeof(Qat), new FrameworkPropertyMetadata(false));
        IsOverflowItemProperty = IsOverflowItemPropertyKey.DependencyProperty;
        HasOverflowItemsPropertyKey = DependencyProperty.RegisterReadOnly("HasOverflowItems", typeof(bool), typeof(Qat), new FrameworkPropertyMetadata(false));
        HasOverflowItemsProperty = HasOverflowItemsPropertyKey.DependencyProperty;
        IsOverflowOpenProperty = DependencyProperty.Register("IsOverflowOpen", typeof(bool), typeof(Qat), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsOverflowOpenChanged, CoerceIsOverflowOpen));
        IsAboveRibbonPropertyKey = DependencyProperty.RegisterReadOnly("IsAboveRibbon", typeof(bool), typeof(Qat), new FrameworkPropertyMetadata(true));
        IsAboveRibbonProperty = IsAboveRibbonPropertyKey.DependencyProperty;
        IsActiveProperty = Ribbon.IsActiveProperty.AddOwner(typeof(Qat), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
        IsGlassEnabledProperty = DependencyProperty.Register("IsGlassEnabled", typeof(bool), typeof(Qat), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));
        UIElement.FocusableProperty.OverrideMetadata(typeof(Qat), new FrameworkPropertyMetadata(true));
        Control.IsTabStopProperty.OverrideMetadata(typeof(Qat), new FrameworkPropertyMetadata(false));
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (object newItem in e.NewItems)
            {
                if (newItem is ButtonDropDown button)
                {
                    button.UseSmallImage = true;
                }
            }
        }
        else if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (object item in (IEnumerable)Items)
            {
                if (item is ButtonDropDown button)
                {
                    button.UseSmallImage = true;
                }
            }
        }
        base.OnItemsChanged(e);
    }

    public static bool GetIsOverflowItem(DependencyObject element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (bool)element.GetValue(IsOverflowItemProperty);
    }

    private void RegisterToOpenOnLoad()
    {
        Loaded += OpenOnLoad;
    }

    private void OpenOnLoad(object sender, RoutedEventArgs e)
    {
        base.Dispatcher.BeginInvoke(DispatcherPriority.Input, new DispatcherOperationCallback(OpenPopupOnLoad), null);
    }

    private static void OnIsOverflowOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        Qat qat = (Qat)d;
        if ((bool)e.NewValue)
        {
            ((IPopupParentControl)qat).IsPopupMode = true;
            qat.FocusOverflowPanel();
        }
        else
        {
            ((IPopupParentControl)qat).IsPopupMode = false;
        }
    }

    private void FocusOverflowPanel()
    {
        base.Dispatcher.BeginInvoke(DispatcherPriority.Input, new DispatcherOperationCallback(FocusOverflowPanel), null);
    }

    private object FocusOverflowPanel(object arg)
    {
        if (OverflowPanel != null)
        {
            OverflowPanel.Focus();
        }
        return null;
    }

    private static object CoerceIsOverflowOpen(DependencyObject d, object value)
    {
        if ((bool)value)
        {
            Qat qat = (Qat)d;
            if (!qat.IsLoaded)
            {
                qat.RegisterToOpenOnLoad();
                return false;
            }
        }
        return value;
    }

    protected internal override void OnInternalMenuModeChanged(EventArgs e)
    {
        if (!((IPopupParentControl)this).IsPopupMode && IsOverflowOpen)
        {
            IsOverflowOpen = false;
        }
    }
}
