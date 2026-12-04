#nullable disable
using Quire.DevComponents.WpfRibbon.themes;
using System.Windows.Threading;
using System.Windows.Documents;
using System.Windows.Data;
using System.Windows.Controls.Primitives;
using System.Text;
using System.Security.Permissions;
using System.Security;
using System.Reflection;
using System.Collections.Specialized;
using System.Collections.Generic;
using System.Collections;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class Ribbon
{
    [MirrorVerified("Release IL")]
    static Ribbon()
    {
        ToggleRibbonMinimize = new RoutedCommand("ToggleRibbonMinimize", typeof(Ribbon));
        _IsLivePreviewActive = false;
        s_ShowKeyboardCues = null;
        SystemAddToQatMenuItem = "SystemAddToQatMenuItem";
        SystemRemoveFromQatMenuItem = "SystemRemoveFromQatMenuItem";
        SystemCustomizeQatMenuItem = "SystemCustomizeQatMenuItem";
        SystemQatChangePlacementMenuItem = "SystemQatChangePlacementName";
        SystemQatMinMaxRibbonMenuItem = "SystemQatMinMaxRibbonMenuItem";
        SysQatCustomizeContextMenu = "SystemQatCustomizeContextMenu";
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Ribbon), new FrameworkPropertyMetadata(typeof(Ribbon)));
        WindowBorderThicknessProperty = DependencyProperty.Register("WindowBorderThickness", typeof(Thickness), typeof(Ribbon), new FrameworkPropertyMetadata(new Thickness(3.0, 0.0, 3.0, 0.0), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange, WindowBorderThicknessChanged));
        HorizontalWindowBorderThicknessPropertyKey = DependencyProperty.RegisterReadOnly("HorizontalWindowBorderThickness", typeof(Thickness), typeof(Ribbon), new FrameworkPropertyMetadata(default(Thickness)));
        HorizontalWindowBorderThicknessProperty = HorizontalWindowBorderThicknessPropertyKey.DependencyProperty;
        ApplicationMenuProperty = DependencyProperty.Register("ApplicationMenu", typeof(UIElement), typeof(Ribbon), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnApplicationMenuChanged));
        QuickAccessToolbarProperty = DependencyProperty.Register("QuickAccessToolbar", typeof(UIElement), typeof(Ribbon), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnQuickAccessToolbarChanged));
        IsQuickAccessToolbarBelowProperty = DependencyProperty.Register("IsQuickAccessToolbarBelow", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender, OnIsQuickAccessToolbarBelowChanged));
        SelectedContentPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContent", typeof(object), typeof(Ribbon), new FrameworkPropertyMetadata(null));
        SelectedContentProperty = SelectedContentPropertyKey.DependencyProperty;
        IsRibbonMenuOpenProperty = DependencyProperty.Register("IsRibbonMenuOpen", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(false, IsRibbonMenuOpenChanged));
        IsMinimizedProperty = DependencyProperty.Register("IsMinimized", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(false, IsMinimizedChanged));
        AutoExpandProperty = DependencyProperty.Register("AutoExpand", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(true));
        CanDialogCustomizeQatProperty = DependencyProperty.Register("CanDialogCustomizeQat", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(true));
        CanChangeQatPlacementProperty = DependencyProperty.Register("CanChangeQatPlacement", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(true));
        UseSpecKeyTipPositioningProperty = DependencyProperty.Register("UseSpecKeyTipPositioning", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(true));
        AutoHideRibbonContentProperty = DependencyProperty.Register("AutoHideRibbonContent", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(true));
        AutoHideTriggerSizeProperty = DependencyProperty.Register("AutoHideTriggerSize", typeof(Size), typeof(Ribbon), new FrameworkPropertyMetadata(new Size(300.0, 250.0)));
        IsActiveProperty = DependencyProperty.Register("IsActive", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(true));
        SystemButtonsProperty = DependencyProperty.Register("SystemButtons", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(true));
        LicenseKeyProperty = DependencyProperty.Register("LicenseKey", typeof(string), typeof(Ribbon), new FrameworkPropertyMetadata("", OnLicenseKeyChanged));
        SelectedContentTemplatePropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentTemplate", typeof(DataTemplate), typeof(Ribbon), new FrameworkPropertyMetadata(null));
        SelectedContentTemplateProperty = SelectedContentTemplatePropertyKey.DependencyProperty;
        SelectedContentTemplateSelectorPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentTemplateSelector", typeof(DataTemplateSelector), typeof(Ribbon), new FrameworkPropertyMetadata(null));
        SelectedContentTemplateSelectorProperty = SelectedContentTemplateSelectorPropertyKey.DependencyProperty;
        ContentTemplateProperty = DependencyProperty.Register("ContentTemplate", typeof(DataTemplate), typeof(Ribbon), new FrameworkPropertyMetadata(null));
        ContentTemplateSelectorProperty = DependencyProperty.Register("ContentTemplateSelector", typeof(DataTemplateSelector), typeof(Ribbon), new FrameworkPropertyMetadata(null));
        ContextGroupsPropertyKey = DependencyProperty.RegisterReadOnly("ContextGroups", typeof(ContextGroupCollection), typeof(Ribbon), new FrameworkPropertyMetadata(new ContextGroupCollection()));
        ContextGroupsProperty = ContextGroupsPropertyKey.DependencyProperty;
        IsUsingGlassPropertyKey = DependencyProperty.RegisterReadOnly("IsUsingGlass", typeof(bool), typeof(Ribbon), new FrameworkPropertyMetadata(false));
        IsUsingGlassProperty = IsUsingGlassPropertyKey.DependencyProperty;
        KeyTipProperty = DependencyProperty.RegisterAttached("KeyTip", typeof(string), typeof(Ribbon), new PropertyMetadata("", KeyTipChanged));
        IsCustomizableProperty = DependencyProperty.RegisterAttached("IsCustomizable", typeof(bool), typeof(Ribbon), new PropertyMetadata(false, IsCustomizableChanged));
        IsCustomizableContextSetProperty = DependencyProperty.RegisterAttached("IsCustomizableContextSet", typeof(bool), typeof(Ribbon), new PropertyMetadata(false));
        ElementRoleProperty = DependencyProperty.RegisterAttached("ElementRole", typeof(eElementRole), typeof(Ribbon), new PropertyMetadata(eElementRole.Default));
        EventManager.RegisterClassHandler(typeof(Ribbon), RibbonTabPanel.TabsScrolledEvent, new RoutedEventHandler(OnTabsScrolled));
        EventManager.RegisterClassHandler(typeof(Ribbon), Mouse.MouseWheelEvent, new MouseWheelEventHandler(OnMouseWheel));
        EventManager.RegisterClassHandler(typeof(Ribbon), ButtonDropDown.PreviewClickInternalEvent, new RoutedEventHandler(OnButtonDropDownPreviewClick));
        EventManager.RegisterClassHandler(typeof(Ribbon), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseButtonDown));
        EventManager.RegisterClassHandler(typeof(Ribbon), Mouse.PreviewMouseDownEvent, new MouseButtonEventHandler(OnPreviewMouseButtonDown));
        EventManager.RegisterClassHandler(typeof(Ribbon), Mouse.MouseUpEvent, new MouseButtonEventHandler(OnMouseButtonUp));
        EventManager.RegisterClassHandler(typeof(Ribbon), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
        EventManager.RegisterClassHandler(typeof(Ribbon), BasePopupControl.IsSelectedChangedEvent, new RoutedPropertyChangedEventHandler<bool>(OnPopupIsSelectedChanged));
        EventManager.RegisterClassHandler(typeof(Ribbon), ButtonDropDown.CheckedEvent, new RoutedEventHandler(OnButtonDropDownCheckedClick));
        EventManager.RegisterClassHandler(typeof(Ribbon), ButtonDropDown.UncheckedEvent, new RoutedEventHandler(OnButtonDropDownUnCheckedClick));
        FocusManager.IsFocusScopeProperty.OverrideMetadata(typeof(Ribbon), new FrameworkPropertyMetadata(true));
        InputMethod.IsInputMethodSuspendedProperty.OverrideMetadata(typeof(Ribbon), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));
        // The original binds the virtual-key code 90 (Z) cast to Key; Key.Z has a different value.
        CommandManager.RegisterClassInputBinding(typeof(Ribbon), new KeyBinding(ToggleRibbonMinimize, (Key)90, (ModifierKeys)2));
        EventManager.RegisterClassHandler(typeof(Ribbon), AccessKeyManager.AccessKeyPressedEvent, new AccessKeyPressedEventHandler(OnAccessKeyPressed));
        BeforeRemoveFromQatEvent = EventManager.RegisterRoutedEvent("BeforeRemoveFromQat", RoutingStrategy.Direct, typeof(QatOperationEventHandler), typeof(Ribbon));
        AfterRemoveFromQatEvent = EventManager.RegisterRoutedEvent("AfterRemoveFromQat", RoutingStrategy.Direct, typeof(QatOperationEventHandler), typeof(Ribbon));
        BeforeAddToQatEvent = EventManager.RegisterRoutedEvent("BeforeAddToQat", RoutingStrategy.Direct, typeof(QatOperationAddEventHandler), typeof(Ribbon));
        AfterAddToQatEvent = EventManager.RegisterRoutedEvent("AfterAddToQat", RoutingStrategy.Direct, typeof(QatOperationAddEventHandler), typeof(Ribbon));
        BeforeCustomizeQatDialogEvent = EventManager.RegisterRoutedEvent("BeforeCustomizeQatDialog", RoutingStrategy.Direct, typeof(QatDialogEventHandler), typeof(Ribbon));
        AfterCustomizeQatDialogEvent = EventManager.RegisterRoutedEvent("AfterCustomizeQatDialog", RoutingStrategy.Direct, typeof(QatDialogEventHandler), typeof(Ribbon));
        LivePreviewEnabledProperty = DependencyProperty.RegisterAttached("LivePreviewEnabled", typeof(bool), typeof(Ribbon), new PropertyMetadata(false));
        LivePreviewEvent = EventManager.RegisterRoutedEvent("LivePreview", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Ribbon));
        UndoLivePreviewEvent = EventManager.RegisterRoutedEvent("UndoLivePreview", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Ribbon));
        EnterLivePreviewEvent = EventManager.RegisterRoutedEvent("EnterLivePreview", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Ribbon));
        ExitLivePreviewEvent = EventManager.RegisterRoutedEvent("ExitLivePreview", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Ribbon));
    }

    [MirrorVerified("Release IL")]
    private void Popup_Opened(object sender, EventArgs e) { }

    [MirrorVerified("Release IL")]
    private void UpdatePanelBorderSelectedTabRect() => UpdatePanelBorderSelectedTabRect(true);

    [MirrorVerified("Release IL")]
    private object InvokeUpdateBorderAfterRender(object args)
    {
        UpdatePanelBorderSelectedTabRect(false);
        return null;
    }

    [MirrorVerified("Release IL")]
    internal ContentPresenter GetSelectedContentPresenter() => base.GetTemplateChild("PART_TabContentHost") as ContentPresenter;

    [MirrorVerified("Release IL")]
    protected override void OnSelectionChanged(SelectionChangedEventArgs e)
    {
        base.OnSelectionChanged(e);
        UpdateSelectedContent();
        CommandManager.InvalidateRequerySuggested();
    }

    [MirrorVerified("Release IL")]
    protected override void OnVisualParentChanged(DependencyObject oldParent)
    {
        SetupRibbonWindow();
        base.OnVisualParentChanged(oldParent);
    }

    [MirrorVerified("Release IL")]
    private RibbonTab GetSelectedTabItem() => base.SelectedItem as RibbonTab;

    [MirrorVerified("Release IL")]
    private static void OnLicenseKeyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((Ribbon)d).OnLicenseKeyChanged();

    [MirrorVerified("Release IL")]
    private void OnLicenseKeyChanged() => WinApi.ValidateLicenseKey(LicenseKey);

    [MirrorVerified("Release IL")]
    public static void InitLK(string lk) => WinApi.ValidateLicenseKey(lk);

    [MirrorVerified("Release IL")]
    private void OnIsMinimizedChanged(bool oldValue, bool newValue) => UpdateMinimizedContentState();

    [MirrorVerified("Release IL")]
    private static void KeyTipChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) { }

    [MirrorVerified("Release IL")]
    private static void IsCustomizableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) { }

    [MirrorVerified("Release IL")]
    protected override void OnContextMenuClosing(ContextMenuEventArgs e)
    {
        HandleContextMenuClosing(e);
        base.OnContextMenuClosing(e);
    }

    [MirrorVerified("Release IL")]
    private void ContextMenuMinMaxRibbonClick(object sender, RoutedEventArgs e) => ToggleRibbonMinimized();

    [MirrorVerified("Release IL")]
    private void ContextMenuQatChangePlacementClick(object sender, RoutedEventArgs e) => ChangeQatPlacement();

    [MirrorVerified("Release IL")]
    private void ContextMenuCustomizeQatClick(object sender, RoutedEventArgs e) => OnQatDialogCustomize();

    [MirrorVerified("Release IL")]
    internal void ToggleRibbonMinimized() => IsMinimized = !IsMinimized;

    [MirrorVerified("Release IL")]
    private void ToggleRibbonMinimizeExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        ToggleRibbonMinimized();
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void ToggleRibbonMinimizeCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = AutoExpand;
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    protected virtual void OnAfterCustomizeQatDialog(QatDialogEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private void OnBeforeCustomizeQatDialog(QatDialogEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    internal void ChangeQatPlacement() => IsQuickAccessToolbarBelow = !IsQuickAccessToolbarBelow;

    [MirrorVerified("Release IL")]
    protected virtual void OnAfterAddToQat(QatOperationAddEventArgs qe) => base.RaiseEvent(qe);

    [MirrorVerified("Release IL")]
    protected virtual void OnBeforeAddToQat(QatOperationAddEventArgs qe) => base.RaiseEvent(qe);

    [MirrorVerified("Release IL")]
    protected virtual void OnAfterRemoveFromQat(QatOperationEventArgs oe) => base.RaiseEvent(oe);

    [MirrorVerified("Release IL")]
    protected virtual void OnBeforeRemoveFromQat(QatOperationEventArgs oe) => base.RaiseEvent(oe);

    [MirrorVerified("Release IL")]
    public ResourceDictionary CreateColorScheme(eRibbonVisualStyle baseColorTable, Color baseColor) => CreateColorScheme(GetColorTable(baseColorTable), baseColor);

    [MirrorVerified("Release IL")]
    private static ColorFactory GetColorFactory(Color baseColor) => new ColorBlendFactory(baseColor);

    [MirrorVerified("Release IL")]
    private static void OnButtonDropDownUnCheckedClick(object sender, RoutedEventArgs e) => ((Ribbon)sender).SyncChecked(e.Source as ButtonDropDown);

    [MirrorVerified("Release IL")]
    private ParentPopupControlImpl m_PopupHandler;

    [MirrorVerified("Release IL")]
    private void OnSelectedChanged(object sender, RoutedPropertyChangedEventArgs<bool> e) => m_PopupHandler.OnIsSelectedChanged(sender, e);

    [MirrorVerified("Release IL")]
    private static void OnButtonDropDownPreviewClick(object sender, RoutedEventArgs e) => ParentPopupControlImpl.OnButtonDropDownPreviewClick(sender, e);

    [MirrorVerified("Release IL")]
    private static void OnMouseButtonDown(object sender, MouseButtonEventArgs e) => ((Ribbon)sender).InternalMouseButtonDown(e);

    [MirrorVerified("Release IL")]
    private static void OnPreviewMouseButtonDown(object sender, MouseButtonEventArgs e) => ((Ribbon)sender).InternalPreviewMouseButtonDown(e);

    [MirrorVerified("Release IL")]
    private static void OnMouseButtonUp(object sender, MouseButtonEventArgs e) => ((Ribbon)sender).InternalMouseButtonUp(e);

    [MirrorVerified("Release IL")]
    protected virtual void InternalMouseButtonUp(MouseButtonEventArgs e) => m_PopupHandler.ClosePopupOnMouseEvent(e);

    [MirrorVerified("Release IL")]
    private static void OnLostMouseCapture(object sender, MouseEventArgs e) => ParentPopupControlImpl.OnLostMouseCapture(sender, e);

    [MirrorVerified("Release IL")]
    private bool IsDesignMode => DesignerProperties.GetIsInDesignMode(this);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SystemButtonsProperty;

    [MirrorVerified("Release IL")]
    public bool SystemButtons { get => (bool)base.GetValue(SystemButtonsProperty); set => base.SetValue(SystemButtonsProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LicenseKeyProperty;

    [MirrorVerified("Release IL")]
    public string LicenseKey { get => (string)base.GetValue(LicenseKeyProperty); set => base.SetValue(LicenseKeyProperty, value); }

    [MirrorVerified("Release IL")]
    public bool IsActive { get => (bool)base.GetValue(RibbonBackgroundChrome.IsActiveProperty); set => base.SetValue(RibbonBackgroundChrome.IsActiveProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ApplicationMenuProperty;

    [MirrorVerified("Release IL")]
    public UIElement ApplicationMenu { get => (UIElement)base.GetValue(ApplicationMenuProperty); set => base.SetValue(ApplicationMenuProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty QuickAccessToolbarProperty;

    [MirrorVerified("Release IL")]
    public UIElement QuickAccessToolbar { get => (UIElement)base.GetValue(QuickAccessToolbarProperty); set => base.SetValue(QuickAccessToolbarProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsQuickAccessToolbarBelowProperty;

    [MirrorVerified("Release IL")]
    public bool IsQuickAccessToolbarBelow { get => (bool)base.GetValue(IsQuickAccessToolbarBelowProperty); set => base.SetValue(IsQuickAccessToolbarBelowProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty WindowBorderThicknessProperty;

    [MirrorVerified("Release IL")]
    public Thickness WindowBorderThickness { get => (Thickness)base.GetValue(WindowBorderThicknessProperty); set => base.SetValue(WindowBorderThicknessProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HorizontalWindowBorderThicknessProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey HorizontalWindowBorderThicknessPropertyKey;

    [MirrorVerified("Release IL")]
    public Thickness HorizontalWindowBorderThickness { get => (Thickness)base.GetValue(HorizontalWindowBorderThicknessProperty); internal set => base.SetValue(HorizontalWindowBorderThicknessPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedContentProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedContentPropertyKey;

    [MirrorVerified("Release IL")]
    public object SelectedContent { get => base.GetValue(SelectedContentProperty); internal set => base.SetValue(SelectedContentPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedContentTemplateProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedContentTemplatePropertyKey;

    [MirrorVerified("Release IL")]
    public DataTemplate SelectedContentTemplate { get => (DataTemplate)base.GetValue(SelectedContentTemplateProperty); internal set => base.SetValue(SelectedContentTemplatePropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedContentTemplateSelectorProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedContentTemplateSelectorPropertyKey;

    [MirrorVerified("Release IL")]
    public DataTemplateSelector SelectedContentTemplateSelector { get => (DataTemplateSelector)base.GetValue(SelectedContentTemplateSelectorProperty); internal set => base.SetValue(SelectedContentTemplateSelectorPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ContentTemplateProperty;

    [MirrorVerified("Release IL")]
    public DataTemplate ContentTemplate { get => (DataTemplate)base.GetValue(ContentTemplateProperty); set => base.SetValue(ContentTemplateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ContentTemplateSelectorProperty;

    [MirrorVerified("Release IL")]
    public DataTemplateSelector ContentTemplateSelector { get => (DataTemplateSelector)base.GetValue(ContentTemplateSelectorProperty); set => base.SetValue(ContentTemplateSelectorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ContextGroupsProperty;

    [MirrorVerified("Release IL")]
    public ContextGroupCollection ContextGroups => (ContextGroupCollection)base.GetValue(ContextGroupsProperty);

    [MirrorVerified("Release IL")]
    private RibbonLocalization m_SystemText = new RibbonLocalization();

    [MirrorVerified("Release IL")]
    public RibbonLocalization SystemText => m_SystemText;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AutoExpandProperty;

    [MirrorVerified("Release IL")]
    public bool AutoExpand { get => (bool)base.GetValue(AutoExpandProperty); set => base.SetValue(AutoExpandProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanDialogCustomizeQatProperty;

    [MirrorVerified("Release IL")]
    public bool CanDialogCustomizeQat { get => (bool)base.GetValue(CanDialogCustomizeQatProperty); set => base.SetValue(CanDialogCustomizeQatProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanChangeQatPlacementProperty;

    [MirrorVerified("Release IL")]
    public bool CanChangeQatPlacement { get => (bool)base.GetValue(CanChangeQatPlacementProperty); set => base.SetValue(CanChangeQatPlacementProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AutoHideRibbonContentProperty;

    [MirrorVerified("Release IL")]
    public bool AutoHideRibbonContent { get => (bool)base.GetValue(AutoHideRibbonContentProperty); set => base.SetValue(AutoHideRibbonContentProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AutoHideTriggerSizeProperty;

    [MirrorVerified("Release IL")]
    public Size AutoHideTriggerSize { get => (Size)base.GetValue(AutoHideTriggerSizeProperty); set => base.SetValue(AutoHideTriggerSizeProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty UseSpecKeyTipPositioningProperty;

    [MirrorVerified("Release IL")]
    public bool UseSpecKeyTipPositioning { get => (bool)base.GetValue(UseSpecKeyTipPositioningProperty); set => base.SetValue(UseSpecKeyTipPositioningProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsRibbonMenuOpenProperty;

    [MirrorVerified("Release IL")]
    public bool IsRibbonMenuOpen { get => (bool)base.GetValue(IsRibbonMenuOpenProperty); set => base.SetValue(IsRibbonMenuOpenProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsMinimizedProperty;

    [MirrorVerified("Release IL")]
    public bool IsMinimized { get => (bool)base.GetValue(IsMinimizedProperty); set => base.SetValue(IsMinimizedProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsUsingGlassProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey IsUsingGlassPropertyKey;

    [MirrorVerified("Release IL")]
    public bool IsUsingGlass { get => (bool)base.GetValue(IsUsingGlassProperty); internal set => base.SetValue(IsUsingGlassPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public string QuickAccessToolbarLayout { get => GetQatLayoutDescription(); set => SetQatLayoutDescription(value); }

    [MirrorVerified("Release IL")]
    private static bool _IsLivePreviewActive;

    [MirrorVerified("Release IL")]
    internal static bool IsLivePreviewActive => _IsLivePreviewActive;

    private static readonly DependencyPropertyKey ContextGroupsPropertyKey;

    public static readonly DependencyProperty KeyTipProperty;

    public static readonly DependencyProperty IsCustomizableProperty;

    public static readonly DependencyProperty ElementRoleProperty;

    public static readonly DependencyProperty IsCustomizableContextSetProperty;

    public static RoutedCommand ToggleRibbonMinimize;

    public static readonly RoutedEvent BeforeRemoveFromQatEvent;

    public static readonly RoutedEvent AfterRemoveFromQatEvent;

    public static readonly RoutedEvent BeforeAddToQatEvent;

    public static readonly RoutedEvent AfterAddToQatEvent;

    public static readonly RoutedEvent BeforeCustomizeQatDialogEvent;

    public static readonly RoutedEvent AfterCustomizeQatDialogEvent;

    public static readonly DependencyProperty IsActiveProperty;

    public static readonly DependencyProperty LivePreviewEnabledProperty;

    public static readonly RoutedEvent LivePreviewEvent;

    public static readonly RoutedEvent UndoLivePreviewEvent;

    public static readonly RoutedEvent EnterLivePreviewEvent;

    public static readonly RoutedEvent ExitLivePreviewEvent;

    private const string PartTabContentPresenter = "PART_TabContentHost";

    private const string PartRibbonPanelBorderName = "PART_RibbonPanelBorder";

    private const string PartQatPresenter = "PART_QAT";

    private const string PartAppMenuPresenter = "PART_ApplicationMenu";

    private const string PartQatBelowContainer = "PART_RibbonQatBelowBorder";

    private const string PartRibbonContentPanel = "PART_RCP";

    private const string PartPopup = "PART_Popup";

    private const string PartRibbonContentBorder = "PART_RibbonPanelBorder";

    private const string PartRibbonPopupBorder = "PART_RibbonPopupBorder";

    private const string QatRibbonBarNamePart = "SysQatButton_";

    private RibbonBorder m_PanelBorder;

    private ContentPresenter m_QatPresenter;

    private ContentPresenter m_AppMenuPresenter;

    private Decorator m_QatBelowContainer;

    private RibbonContentPanel m_RibbonContentPanel;

    private Popup m_Popup;

    private RibbonBorder m_ContentBorder;

    private RibbonBorder m_PopupBorder;

    private bool m_ShowKeyTips;

    private KeyTipsAdorner m_KeyTipsAdorner;

    private Delegate m_EnterMenuModeDelegate;

    private static FieldInfo s_ShowKeyboardCues;

    public static readonly string SystemAddToQatMenuItem;

    public static readonly string SystemRemoveFromQatMenuItem;

    public static readonly string SystemCustomizeQatMenuItem;

    public static readonly string SystemQatChangePlacementMenuItem;

    public static readonly string SystemQatMinMaxRibbonMenuItem;

    public static readonly string SysQatCustomizeContextMenu;

    protected override IEnumerator LogicalChildren
    {
        get
        {
            ArrayList arrayList = new ArrayList();
            IEnumerator logicalChildren = base.LogicalChildren;
            while (logicalChildren.MoveNext())
            {
                arrayList.Add(logicalChildren.Current);
            }
            if (ApplicationMenu != null)
            {
                arrayList.Add(ApplicationMenu);
            }
            if (QuickAccessToolbar != null)
            {
                arrayList.Add(QuickAccessToolbar);
            }
            arrayList.AddRange(ContextGroups);
            return arrayList.GetEnumerator();
        }
    }

    internal bool IsBelowMinimumSize
    {
        get
        {
            if (HasItems && AutoHideRibbonContent)
            {
                Window window = Window.GetWindow(this);
                if (window != null && !IsDesignMode && window.ActualWidth > 0.0)
                {
                    if (window.ActualWidth <= AutoHideTriggerSize.Width || window.ActualHeight <= AutoHideTriggerSize.Height)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

    internal UIElement PopupBorderContent
    {
        get
        {
            if (m_PopupBorder != null)
            {
                return m_PopupBorder.Child;
            }
            return m_PopupBorder;
        }
    }

    internal bool HasCaption
    {
        get
        {
            if (m_AppMenuPresenter == null && m_QatPresenter == null)
            {
                return false;
            }
            return true;
        }
    }

    internal bool ShowKeyTips
    {
        get
        {
            return m_ShowKeyTips;
        }
        set
        {
            if (m_ShowKeyTips == value)
            {
                return;
            }
            m_ShowKeyTips = value;
            if (m_ShowKeyTips)
            {
                if (!IsKeyboardFocusWithin && SelectedItem is RibbonTab ribbonTab)
                {
                    ribbonTab.Focus();
                }
                m_KeyTipsAdorner = new KeyTipsAdorner(this);
                AdornerLayer.GetAdornerLayer(this).Add(m_KeyTipsAdorner);
            }
            else
            {
                if (m_KeyTipsAdorner.ContextObject is RibbonTab && m_KeyTipsAdorner.ContextObject != SelectedItem)
                {
                    (m_KeyTipsAdorner.ContextObject as RibbonTab).UpdateBorderRenderState();
                    UpdatePanelBorderSelectedTabRect();
                }
                AdornerLayer.GetAdornerLayer(this).Remove(m_KeyTipsAdorner);
                m_KeyTipsAdorner = null;
            }
            if (SelectedItem is RibbonTab)
            {
                ((RibbonTab)SelectedItem).UpdateBorderRenderState();
            }
        }
    }

    bool IPopupParentControl.IsPopupMode
    {
        get
        {
            return m_PopupHandler.IsPopupMode;
        }
        set
        {
            m_PopupHandler.IsPopupMode = value;
            if (!value && IsRibbonMenuOpen)
            {
                IsRibbonMenuOpen = false;
            }
        }
    }

    public event QatDialogEventHandler BeforeCustomizeQatDialog
    {
        add
        {
            AddHandler(BeforeCustomizeQatDialogEvent, value);
        }
        remove
        {
            RemoveHandler(BeforeCustomizeQatDialogEvent, value);
        }
    }

    public event QatDialogEventHandler AfterCustomizeQatDialog
    {
        add
        {
            AddHandler(AfterCustomizeQatDialogEvent, value);
        }
        remove
        {
            RemoveHandler(AfterCustomizeQatDialogEvent, value);
        }
    }

    public event QatOperationEventHandler BeforeRemoveFromQat
    {
        add
        {
            AddHandler(BeforeRemoveFromQatEvent, value);
        }
        remove
        {
            RemoveHandler(BeforeRemoveFromQatEvent, value);
        }
    }

    public event QatOperationEventHandler AfterRemoveFromQat
    {
        add
        {
            AddHandler(AfterRemoveFromQatEvent, value);
        }
        remove
        {
            RemoveHandler(AfterRemoveFromQatEvent, value);
        }
    }

    public event QatOperationAddEventHandler BeforeAddToQat
    {
        add
        {
            AddHandler(BeforeAddToQatEvent, value);
        }
        remove
        {
            RemoveHandler(BeforeAddToQatEvent, value);
        }
    }

    public event QatOperationAddEventHandler AfterAddToQat
    {
        add
        {
            AddHandler(AfterAddToQatEvent, value);
        }
        remove
        {
            RemoveHandler(AfterAddToQatEvent, value);
        }
    }

    public event RoutedEventHandler LivePreview
    {
        add
        {
            AddHandler(LivePreviewEvent, value);
        }
        remove
        {
            RemoveHandler(LivePreviewEvent, value);
        }
    }

    public event RoutedEventHandler UndoLivePreview
    {
        add
        {
            AddHandler(UndoLivePreviewEvent, value);
        }
        remove
        {
            RemoveHandler(UndoLivePreviewEvent, value);
        }
    }

    public event RoutedEventHandler EnterLivePreview
    {
        add
        {
            AddHandler(EnterLivePreviewEvent, value);
        }
        remove
        {
            RemoveHandler(EnterLivePreviewEvent, value);
        }
    }

    public event RoutedEventHandler ExitLivePreview
    {
        add
        {
            AddHandler(ExitLivePreviewEvent, value);
        }
        remove
        {
            RemoveHandler(ExitLivePreviewEvent, value);
        }
    }

    public Ribbon()
    {
        m_PopupHandler = new ParentPopupControlImpl(this);
        m_PopupHandler.InternalMenuModeChanged += PopupHandlerInternalMenuModeChanged;
        ContextGroupCollection contextGroupCollection = new ContextGroupCollection();
        base.SetValue(ContextGroupsPropertyKey, contextGroupCollection);
        HorizontalWindowBorderThickness = new Thickness(WindowBorderThickness.Left, 0.0, WindowBorderThickness.Right, 0.0);
        InputManager.Current.PostProcessInput += InternalPostProcessInput;
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        m_PanelBorder = GetTemplateChild("PART_RibbonPanelBorder") as RibbonBorder;
        m_QatPresenter = GetTemplateChild("PART_QAT") as ContentPresenter;
        m_AppMenuPresenter = GetTemplateChild("PART_ApplicationMenu") as ContentPresenter;
        m_QatBelowContainer = GetTemplateChild("PART_RibbonQatBelowBorder") as Decorator;
        m_RibbonContentPanel = GetTemplateChild("PART_RCP") as RibbonContentPanel;
        m_Popup = GetTemplateChild("PART_Popup") as Popup;
        m_ContentBorder = GetTemplateChild("PART_RibbonPanelBorder") as RibbonBorder;
        m_PopupBorder = GetTemplateChild("PART_RibbonPopupBorder") as RibbonBorder;
        OnIsQuickAccessToolbarBelowChanged(!IsQuickAccessToolbarBelow, IsQuickAccessToolbarBelow);
        UpdateSelectedContent();
        Window window = Window.GetWindow(this);
        if (window != null)
        {
            SetupWindowBinding(window);
        }
        m_Popup.Opened += Popup_Opened;
        if (IsMinimized)
        {
            UpdateMinimizedContentState();
        }
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        if (ApplicationMenu is ApplicationMenu)
        {
            ApplicationMenu applicationMenu = ApplicationMenu as ApplicationMenu;
            if (applicationMenu.IsPopupOpen)
            {
                applicationMenu.IsPopupOpen = false;
            }
        }
        base.OnRenderSizeChanged(sizeInfo);
    }

    private static void OnTabsScrolled(object sender, RoutedEventArgs e)
    {
        if (sender is Ribbon ribbon)
        {
            ribbon.UpdatePanelBorderSelectedTabRect();
        }
    }

    private void UpdatePanelBorderSelectedTabRect(bool invokeAfterRenderIfNeeded)
    {
        if (m_PanelBorder != null)
        {
            RibbonTab selectedTabItem = GetSelectedTabItem();
            if (selectedTabItem == null)
            {
                m_PanelBorder.SelectedTabRect = default;
            }
            else if (selectedTabItem.IsArrangeValid && selectedTabItem.Parent == this)
            {
                Rect layoutSlot = LayoutInformation.GetLayoutSlot(selectedTabItem);
                layoutSlot.Location = selectedTabItem.PointToScreen(new Point(0.0, 0.0));
                layoutSlot.Location = m_PanelBorder.PointFromScreen(layoutSlot.Location);
                layoutSlot.Inflate(-2.0, 0.0);
                m_PanelBorder.SelectedTabRect = layoutSlot;
            }
            else if (invokeAfterRenderIfNeeded)
            {
                base.Dispatcher.BeginInvoke(DispatcherPriority.Render, new DispatcherOperationCallback(InvokeUpdateBorderAfterRender), null);
            }
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (m_PanelBorder != null)
        {
            if (IsBelowMinimumSize)
            {
                if (m_PanelBorder.Visibility == Visibility.Visible)
                {
                    m_PanelBorder.Visibility = Visibility.Collapsed;
                }
            }
            else if (HasItems)
            {
                if (IsMinimized)
                {
                    if (m_PanelBorder.Visibility == Visibility.Visible)
                    {
                        m_PanelBorder.Visibility = Visibility.Collapsed;
                    }
                }
                else if (m_PanelBorder.Visibility != Visibility.Visible)
                {
                    m_PanelBorder.Visibility = Visibility.Visible;
                }
            }
        }
        return base.MeasureOverride(constraint);
    }

    protected override Size ArrangeOverride(Size arrangeBounds)
    {
        Size result = base.ArrangeOverride(arrangeBounds);
        UpdatePanelBorderSelectedTabRect();
        return result;
    }

    private void UpdateSelectedContent()
    {
        if (SelectedIndex < 0)
        {
            SelectedContent = null;
            base.ClearValue(RibbonTab.TabColorProperty);
        }
        else
        {
            RibbonTab selectedTabItem = GetSelectedTabItem();
            if (selectedTabItem != null)
            {
                SelectedContent = selectedTabItem.Content;
                ContentPresenter selectedContentPresenter = GetSelectedContentPresenter();
                if (selectedContentPresenter != null)
                {
                    selectedContentPresenter.HorizontalAlignment = selectedTabItem.HorizontalContentAlignment;
                    selectedContentPresenter.VerticalAlignment = selectedTabItem.VerticalContentAlignment;
                }
                if (selectedTabItem.ContentTemplate != null || selectedTabItem.ContentTemplateSelector != null)
                {
                    SelectedContentTemplate = selectedTabItem.ContentTemplate;
                    SelectedContentTemplateSelector = selectedTabItem.ContentTemplateSelector;
                }
                else
                {
                    SelectedContentTemplate = ContentTemplate;
                    SelectedContentTemplateSelector = ContentTemplateSelector;
                }
                if (ShowKeyTips && m_KeyTipsAdorner != null && m_KeyTipsAdorner.ContextObject is RibbonTab && m_KeyTipsAdorner.ContextObject != selectedTabItem)
                {
                    ShowKeyTips = false;
                }
                RibbonTab.SetTabColor(this, selectedTabItem.Color);
            }
            else
            {
                base.ClearValue(RibbonTab.TabColorProperty);
            }
        }
        UpdatePanelBorderSelectedTabRect();
    }

    protected override void OnInitialized(EventArgs e)
    {
        LoadCommonStyles();
        base.OnInitialized(e);
        PropertyInfo property = (this).GetType().GetProperty("CanSelectMultiple", BindingFlags.Instance | BindingFlags.NonPublic);
        if (property != null)
        {
            property.SetValue(this, false, null);
        }
        ItemContainerGenerator.StatusChanged += OnGeneratorStatusChanged;
        SetupRibbonWindow();
        SetupEnterMenuMode();
    }

    private void SetupRibbonWindow()
    {
        Window window = Window.GetWindow(this);
        if (window != null && window is RibbonWindow && ((RibbonWindow)window).RibbonControl != this)
        {
            ((RibbonWindow)window).RibbonControl = this;
            window.CommandBindings.Add(new CommandBinding(ToggleRibbonMinimize, ToggleRibbonMinimizeExecuted, ToggleRibbonMinimizeCanExecute));
            window.InputBindings.Add(new KeyBinding(ToggleRibbonMinimize, Key.F1, ModifierKeys.Control));
        }
    }

    private void OnGeneratorStatusChanged(object sender, EventArgs e)
    {
        if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
        {
            if (HasItems && SelectedIndex < 0)
            {
                SelectedItem = FindNextTabItem(-1, 1);
            }
            UpdateSelectedContent();
        }
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);
        if (e.Action == NotifyCollectionChangedAction.Remove && SelectedIndex == -1)
        {
            int num = e.OldStartingIndex + 1;
            if (num > Items.Count)
            {
                num = 0;
            }
            RibbonTab ribbonTab = FindNextTabItem(num, -1);
            if (ribbonTab != null)
            {
                ribbonTab.IsSelected = true;
            }
        }
    }

    private RibbonTab FindNextTabItem(int startIndex, int direction)
    {
        if (direction != 0)
        {
            int num = startIndex;
            for (int i = 0; i < Items.Count; i++)
            {
                num += direction;
                if (num >= Items.Count)
                {
                    num = 0;
                }
                else if (num < 0)
                {
                    num = Items.Count - 1;
                }
                if (Items[num] is RibbonTab ribbonTab && ribbonTab.IsEnabled && ribbonTab.Visibility == Visibility.Visible)
                {
                    return ribbonTab;
                }
            }
        }
        return null;
    }

    private static void OnApplicationMenuChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Ribbon)d).OnApplicationMenuChanged(e.OldValue as UIElement, e.NewValue as UIElement);
    }

    private void OnApplicationMenuChanged(UIElement oldValue, UIElement newValue)
    {
        if (oldValue != null)
        {
            RemoveLogicalChild(oldValue);
        }
        if (newValue != null)
        {
            AddLogicalChild(newValue);
        }
    }

    private static void OnQuickAccessToolbarChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Ribbon)d).OnQuickAccessToolbarChanged(e.OldValue as UIElement, e.NewValue as UIElement);
    }

    private void OnQuickAccessToolbarChanged(UIElement oldValue, UIElement newValue)
    {
        if (oldValue != null)
        {
            RemoveLogicalChild(oldValue);
            if (oldValue is Qat target)
            {
                BindingOperations.ClearBinding(target, Qat.IsActiveProperty);
            }
        }
        if (newValue != null)
        {
            AddLogicalChild(newValue);
            if (newValue is Qat target2)
            {
                Binding binding = new Binding("IsActive");
                binding.Source = this;
                BindingOperations.SetBinding(target2, Qat.IsActiveProperty, binding);
            }
        }
    }

    private static void OnIsQuickAccessToolbarBelowChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Ribbon)d).OnIsQuickAccessToolbarBelowChanged((bool)e.OldValue, (bool)e.NewValue);
    }

    public void SetupWindowBinding(Window w)
    {
        Binding binding = new Binding("IsActive");
        binding.Source = w;
        BindingOperations.SetBinding(this, IsActiveProperty, binding);
    }

    private void OnIsQuickAccessToolbarBelowChanged(bool oldValue, bool newValue)
    {
        if (m_QatPresenter == null || m_QatBelowContainer == null || m_RibbonContentPanel == null)
        {
            return;
        }
        if (newValue)
        {
            m_RibbonContentPanel.Children.Remove(m_QatPresenter);
            m_QatBelowContainer.Child = m_QatPresenter;
            m_QatBelowContainer.Visibility = Visibility.Visible;
            if (m_QatPresenter.Content is Qat)
            {
                ((Qat)m_QatPresenter.Content).IsAboveRibbon = false;
            }
        }
        else if (m_QatBelowContainer.Child == m_QatPresenter)
        {
            m_QatBelowContainer.Child = null;
            m_QatBelowContainer.Visibility = Visibility.Hidden;
            m_RibbonContentPanel.Children.Add(m_QatPresenter);
            if (m_QatPresenter.Content is Qat)
            {
                ((Qat)m_QatPresenter.Content).IsAboveRibbon = true;
            }
        }
    }

    private static void OnMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is Ribbon ribbon && !e.Handled && !ribbon.IsKeyboardFocusWithin)
        {
            ribbon.SelectTabMouseWheel(e);
        }
    }

    private void SelectTabMouseWheel(MouseWheelEventArgs e)
    {
        Point position = Mouse.GetPosition(this);
        Rect bounds = new Rect(RenderSize);
        if (bounds.Contains(position))
        {
            if (e.Delta < 0)
            {
                e.Handled = SelectNextTab();
            }
            else
            {
                e.Handled = SelectPreviousTab();
            }
        }
    }

    private bool SelectPreviousTab()
    {
        if (SelectedIndex <= 0)
        {
            return false;
        }
        int ribbonTabIndex = GetRibbonTabIndex(SelectedIndex, -1);
        if (ribbonTabIndex < 0)
        {
            return false;
        }
        SelectedIndex = ribbonTabIndex;
        return true;
    }

    private bool SelectNextTab()
    {
        if (SelectedIndex >= Items.Count - 1)
        {
            return false;
        }
        int ribbonTabIndex = GetRibbonTabIndex(SelectedIndex, 1);
        if (ribbonTabIndex < 0)
        {
            return false;
        }
        SelectedIndex = ribbonTabIndex;
        return true;
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad has one instruction fewer on the early-return paths (bgt.s at #19, Mathcad 25 vs Roslyn 26); the while and early-return forms tried do not change it")]
    private int GetRibbonTabIndex(int start, int direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private static void WindowBorderThicknessChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Ribbon)d).OnWindowBorderThicknessChanged((Thickness)e.NewValue);
    }

    private void OnWindowBorderThicknessChanged(Thickness t)
    {
        HorizontalWindowBorderThickness = new Thickness(t.Left, 0.0, t.Right, 0.0);
    }

    internal static void LoadCommonStyles()
    {
        if (Application.Current != null && !Application.Current.Resources.Contains(RibbonColors.CaptionBackground))
        {
            Application.Current.Resources.MergedDictionaries.Add(new CommonStyles());
        }
    }

    private bool ShouldSerializeAutoHideTriggerSize()
    {
        Size autoHideTriggerSize = AutoHideTriggerSize;
        if (autoHideTriggerSize.Width == 300.0)
        {
            autoHideTriggerSize = AutoHideTriggerSize;
            return autoHideTriggerSize.Height != 250.0;
        }
        return true;
    }

    private static void IsMinimizedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as Ribbon).OnIsMinimizedChanged((bool)e.OldValue, (bool)e.NewValue);
    }

    private void UpdateMinimizedContentState()
    {
        if (m_Popup == null || m_ContentBorder == null || m_PopupBorder == null)
        {
            return;
        }
        if (IsMinimized)
        {
            UIElement child = m_ContentBorder.Child;
            m_ContentBorder.Child = null;
            m_PopupBorder.Child = child;
        }
        else
        {
            if (IsRibbonMenuOpen)
            {
                IsRibbonMenuOpen = false;
            }
            UIElement child2 = m_PopupBorder.Child;
            m_PopupBorder.Child = null;
            m_ContentBorder.Child = child2;
        }
        foreach (object item in (IEnumerable)Items)
        {
            if (item is RibbonTab)
            {
                ((RibbonTab)item).IsMinimizedState = IsMinimized;
            }
        }
        InvalidateMeasure();
    }

    private static void IsRibbonMenuOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as Ribbon).OnIsRibbonMenuOpenChanged((bool)e.OldValue, (bool)e.NewValue);
    }

    private void OnIsRibbonMenuOpenChanged(bool oldValue, bool newValue)
    {
        foreach (object item in (IEnumerable)Items)
        {
            if (item is RibbonTab)
            {
                ((RibbonTab)item).IsRibbonMenuOpen = newValue;
            }
        }
        if (newValue)
        {
            ((IPopupParentControl)this).IsPopupMode = true;
        }
        InvalidateMeasure();
    }

    internal double GetTitleChromeHeight()
    {
        if (m_RibbonContentPanel != null)
        {
            return m_RibbonContentPanel.BackgroundChrome.TotalTitleChromeHeight;
        }
        return 0.0;
    }

    public static string GetKeyTip(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (string)element.GetValue(KeyTipProperty);
    }

    public static void SetKeyTip(UIElement element, string keytip)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        if (keytip != null)
        {
            keytip = keytip.ToUpper();
        }
        element.SetValue(KeyTipProperty, keytip);
    }

    public static bool GetIsCustomizable(FrameworkElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (bool)element.GetValue(IsCustomizableProperty);
    }

    public static void SetIsCustomizable(FrameworkElement element, bool value)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(IsCustomizableProperty, value);
    }

    public static eElementRole GetElementRole(FrameworkElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (eElementRole)element.GetValue(ElementRoleProperty);
    }

    public static void SetElementRole(FrameworkElement element, eElementRole value)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(ElementRoleProperty, value);
    }

    public static bool GetLivePreviewEnabled(FrameworkElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (bool)element.GetValue(LivePreviewEnabledProperty);
    }

    public static void SetLivePreviewEnabled(FrameworkElement element, bool value)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(LivePreviewEnabledProperty, value);
    }

    internal static bool GetIsCustomizableContextSet(FrameworkElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (bool)element.GetValue(IsCustomizableContextSetProperty);
    }

    internal static void SetIsCustomizableContextSet(FrameworkElement element, bool value)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(IsCustomizableContextSetProperty, value);
    }

    protected override void OnPreviewMouseRightButtonUp(MouseButtonEventArgs e)
    {
        if (GetIsCustomizable(this) && e.Source != this && !e.Handled && e.Source != null && e.Source is FrameworkElement)
        {
            FrameworkElement frameworkElement = e.Source as FrameworkElement;
            if (frameworkElement is RibbonBar || frameworkElement is Qat || (frameworkElement is ApplicationMenu && ((ApplicationMenu)frameworkElement).IsPopupOpen))
            {
                FrameworkElement elementAt = LayoutHelpers.GetElementAt(frameworkElement, frameworkElement.PointToScreen(e.GetPosition(frameworkElement)));
                if (elementAt != null)
                {
                    frameworkElement = elementAt;
                }
            }
            else if (frameworkElement is ApplicationMenu && !((ApplicationMenu)frameworkElement).IsPopupOpen)
            {
                frameworkElement = null;
            }
            if (frameworkElement != null && frameworkElement.ContextMenu == null && GetIsCustomizable(frameworkElement))
            {
                if (frameworkElement is ButtonDropDown && ((ButtonDropDown)frameworkElement).IsPopupOpen)
                {
                    ((ButtonDropDown)frameworkElement).IsPopupOpen = false;
                }
                if (!frameworkElement.IsEnabled)
                {
                    ContextMenuService.SetShowOnDisabled(frameworkElement, value: true);
                }
                ContextMenu customizeContextMenu = GetCustomizeContextMenu();
                SetupCustomizeContextMenu(customizeContextMenu, frameworkElement);
                frameworkElement.ContextMenu = customizeContextMenu;
                SetIsCustomizableContextSet(frameworkElement, value: true);
            }
        }
        base.OnPreviewMouseRightButtonUp(e);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Roslyn normalizes the !AutoExpand conditional and emits one fewer conditional branch than Mathcad (23 vs 24); both if and ternary forms tried")]
    private void SetupCustomizeContextMenu(ContextMenu cm, FrameworkElement elem) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public bool IsElementOnQat(FrameworkElement elem)
    {
        ItemsControl itemsControl = QuickAccessToolbar as ItemsControl;
        if (elem != null && itemsControl != null && itemsControl.Items.Contains(elem))
        {
            return true;
        }
        ButtonDropDown buttonDropDown = elem as ButtonDropDown;
        if (elem == null || QuickAccessToolbar == null || !(QuickAccessToolbar is ItemsControl) || (elem.Name == "" && buttonDropDown == null) || (elem.Name == "" && buttonDropDown != null && buttonDropDown.Command == null))
        {
            return false;
        }
        foreach (object item in (IEnumerable)itemsControl.Items)
        {
            if (item is FrameworkElement frameworkElement && ((frameworkElement.Name != "" && (frameworkElement.Name == elem.Name || frameworkElement.Name == "SysQatButton_" + elem.Name)) || (frameworkElement is ButtonDropDown && buttonDropDown != null && buttonDropDown.Command != null && ((ButtonDropDown)frameworkElement).Command == buttonDropDown.Command)))
            {
                return true;
            }
        }
        return false;
    }

    private void HandleContextMenuClosing(ContextMenuEventArgs e)
    {
        if (e.Source != null && e.Source is FrameworkElement)
        {
            FrameworkElement frameworkElement = e.Source as FrameworkElement;
            if (GetIsCustomizableContextSet(frameworkElement))
            {
                _ = frameworkElement.ContextMenu;
                frameworkElement.ContextMenu = null;
            }
        }
    }

    private ContextMenu GetCustomizeContextMenu()
    {
        ContextMenu contextMenu = FindResource(new ComponentResourceKey(typeof(Ribbon), "QatCustomizeContextMenu")) as ContextMenu;
        if (contextMenu != null && (contextMenu.Name == "" || contextMenu.Name == null))
        {
            contextMenu.Name = SysQatCustomizeContextMenu;
            foreach (object item in (IEnumerable)contextMenu.Items)
            {
                if (item is MenuItem menuItem)
                {
                    if ((string)menuItem.Header == SystemAddToQatMenuItem)
                    {
                        menuItem.Name = SystemAddToQatMenuItem;
                        menuItem.Header = SystemText.QatAddItemText;
                        menuItem.Click += ContextMenuAddToQatClick;
                    }
                    else if ((string)menuItem.Header == SystemCustomizeQatMenuItem)
                    {
                        menuItem.Name = SystemCustomizeQatMenuItem;
                        menuItem.Header = SystemText.QatCustomizeText;
                        menuItem.Click += ContextMenuCustomizeQatClick;
                    }
                    else if ((string)menuItem.Header == SystemQatChangePlacementMenuItem)
                    {
                        menuItem.Name = SystemQatChangePlacementMenuItem;
                        menuItem.Header = SystemText.QatPlaceBelowRibbonText;
                        menuItem.Click += ContextMenuQatChangePlacementClick;
                    }
                    else if ((string)menuItem.Header == SystemQatMinMaxRibbonMenuItem)
                    {
                        menuItem.Name = SystemQatMinMaxRibbonMenuItem;
                        menuItem.Header = SystemText.MinimizeRibbonText;
                        menuItem.Click += ContextMenuMinMaxRibbonClick;
                    }
                    else if ((string)menuItem.Header == SystemRemoveFromQatMenuItem)
                    {
                        menuItem.Name = SystemRemoveFromQatMenuItem;
                        menuItem.Header = SystemText.QatRemoveItemText;
                        menuItem.Click += ContextMenuRemoveFromQatClick;
                    }
                }
            }
        }
        return contextMenu;
    }

    private void ContextMenuRemoveFromQatClick(object sender, RoutedEventArgs e)
    {
        ContextMenu contextMenu = ((MenuItem)sender).Parent as ContextMenu;
        RemoveFromQat(contextMenu.PlacementTarget);
    }

    private void ContextMenuAddToQatClick(object sender, RoutedEventArgs e)
    {
        ContextMenu contextMenu = ((MenuItem)sender).Parent as ContextMenu;
        AddToQat(contextMenu.PlacementTarget);
    }

    internal void OnQatDialogCustomize()
    {
        QatDialogEventArgs e = new QatDialogEventArgs(BeforeCustomizeQatDialogEvent, this);
        OnBeforeCustomizeQatDialog(e);
        e = new QatDialogEventArgs(AfterCustomizeQatDialogEvent, this);
        OnAfterCustomizeQatDialog(e);
    }

    [MirrorVerified("Release IL")]
    private string GetQatLayoutDescription()
    {
        ItemsControl obj = QuickAccessToolbar as ItemsControl;
        if (obj == null)
        {
            throw new InvalidOperationException("Ribbon.QuickAccessToolbar property must be set to an ItemsControl so layout can be saved.");
        }
        StringBuilder stringBuilder = new StringBuilder();
        if (IsQuickAccessToolbarBelow)
        {
            stringBuilder.Append("1");
        }
        else
        {
            stringBuilder.Append("0");
        }
        foreach (object item in (IEnumerable)obj.Items)
        {
            FrameworkElement frameworkElement = item as FrameworkElement;
            if (frameworkElement.Name == "SysQatButton_")
            {
                throw new InvalidOperationException("RibbonBar control was added to Quick Access Toolbar but it did not have unique name set.");
            }
            if (frameworkElement.Name != "" && frameworkElement.Name != null)
            {
                stringBuilder.Append("," + frameworkElement.Name);
                continue;
            }
            throw new InvalidOperationException("Cannot serialize layout for element of type " + item.GetType().ToString() + " becouse Name is not assigned");
        }
        return stringBuilder.ToString();
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Only difference is the out var parentTab slot: Mathcad has one fewer local before it (ldloca 9 vs 10 at #74); the rest of the method matches")]
    private void SetQatLayoutDescription(string layoutDesc) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private FrameworkElement FindControlByName(string name)
    {
        FrameworkElement frameworkElement = null;
        if (ApplicationMenu is ApplicationMenu)
        {
            frameworkElement = Utility.FindByName(((ItemsControl)ApplicationMenu).Items, name);
            if (frameworkElement != null)
            {
                return frameworkElement;
            }
            frameworkElement = Utility.FindByName(((ApplicationMenu)ApplicationMenu).AppItems, name);
            if (frameworkElement != null)
            {
                return frameworkElement;
            }
            frameworkElement = Utility.FindByName(((ApplicationMenu)ApplicationMenu).MruItems, name);
            if (frameworkElement != null)
            {
                return frameworkElement;
            }
        }
        frameworkElement = Utility.FindByName(Items, name);
        return frameworkElement;
    }

    private RibbonBar GetRibbonBar(string name, out RibbonTab parentTab)
    {
        parentTab = null;
        foreach (object item in (IEnumerable)Items)
        {
            if (!(item is RibbonTab { Content: Panel content } ribbonTab))
            {
                continue;
            }
            foreach (UIElement child in content.Children)
            {
                if (child is RibbonBar && ((RibbonBar)child).Name == name)
                {
                    parentTab = ribbonTab;
                    return (RibbonBar)child;
                }
            }
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad stores and reloads the ItemCopy local (stloc then ldloc) where Roslyn emits dup; the explicit local form is already used")]
    public object CreateQatItemCopy(object element) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public void AddToQat(object element)
    {
        if (!(QuickAccessToolbar is ItemsControl itemsControl))
        {
            throw new InvalidOperationException("Ribbon.QuickAccessToolbar property must be set to an ItemsControl so items can be added.");
        }
        if (IsElementOnQat(element as FrameworkElement))
        {
            return;
        }
        object obj = CreateQatItemCopy(element);
        if (obj == null)
        {
            return;
        }
        if (itemsControl.Items.Count > 0 && itemsControl.Items[itemsControl.Items.Count - 1] is QatCustomizeButton)
        {
            itemsControl.Items.Insert(itemsControl.Items.Count - 1, obj);
        }
        else
        {
            itemsControl.Items.Add(obj);
        }
        QatOperationAddEventArgs e = new QatOperationAddEventArgs(element, AfterAddToQatEvent, element);
        e.ItemCopy = obj;
        OnAfterAddToQat(e);
    }

    private ButtonDropDown GetRibbonBarQatCopy(RibbonBar ribbonBar)
    {
        ContextMenu contextMenu = ribbonBar.ContextMenu;
        ribbonBar.ContextMenu = null;
        RibbonBar ribbonBar2 = ribbonBar.Copy(deepCopy: true);
        ribbonBar.ContextMenu = contextMenu;
        ribbonBar2.Height = ribbonBar.RenderSize.Height;
        ButtonDropDown buttonDropDown = new ButtonDropDown();
        buttonDropDown.Name = "SysQatButton_" + ribbonBar2.Name;
        buttonDropDown.ExpandVisibility = eExpandVisibility.Hidden;
        buttonDropDown.Items.Add(ribbonBar2);
        buttonDropDown.PopupType = eDropDownType.Popup;
        buttonDropDown.Role = eButtonRole.DropDown;
        buttonDropDown.Header = ribbonBar.Header;
        if (ribbonBar.CollapsedImage != null)
        {
            buttonDropDown.Image = CloningMachine.GetObjectCopy(ribbonBar.CollapsedImage, deepCopy: false);
            buttonDropDown.UseSmallImage = true;
            buttonDropDown.PartVisibility = eButtonPartVisibility.ImageOnly;
        }
        return buttonDropDown;
    }

    private ButtonDropDown GetButtonDropDownQatCopy(ButtonDropDown b)
    {
        ButtonDropDown buttonDropDown = b.Copy(deepCopy: true);
        if (buttonDropDown.Role == eButtonRole.MenuItem)
        {
            buttonDropDown.Role = eButtonRole.SplitButton;
        }
        bool flag = b.Image != null;
        if (!flag && b.Command != null)
        {
            if (b.Command is IButtonDropDownCommandExtender)
            {
                flag = ((IButtonDropDownCommandExtender)b.Command).ImageSource != null || ((IButtonDropDownCommandExtender)b.Command).ImageSmallSource != null;
            }
            else
            {
                IButtonDropDownCommandExtender exender = RibbonCommandManager.GetExender(b.Command);
                if (exender != null)
                {
                    flag = exender.ImageSource != null || exender.ImageSmallSource != null;
                }
            }
        }
        if (flag)
        {
            buttonDropDown.PartVisibility = eButtonPartVisibility.ImageOnly;
            if (b.Image is Image && (((Image)b.Image).RenderSize.Width > 16.0 || ((Image)b.Image).RenderSize.Height > 16.0))
            {
                buttonDropDown.UseSmallImage = true;
            }
        }
        if (buttonDropDown.IsExpandVisible == Visibility.Visible && buttonDropDown.ExpandPosition != eExpandPosition.Right)
        {
            buttonDropDown.ExpandPosition = eExpandPosition.Right;
        }
        buttonDropDown.ImagePosition = eButtonImagePosition.Left;
        return buttonDropDown;
    }

    internal bool CanAddToQat(object element)
    {
        if (element is FrameworkElement)
        {
            if (!(QuickAccessToolbar is ItemsControl itemsControl))
            {
                return false;
            }
            if (itemsControl.Items.Contains(element))
            {
                return false;
            }
            return GetIsCustomizable(element as FrameworkElement);
        }
        return false;
    }

    public void RemoveFromQat(object element)
    {
        if (!(QuickAccessToolbar is ItemsControl itemsControl))
        {
            throw new InvalidOperationException("Ribbon.QuickAccessToolbar property must be set to an ItemsControl so items can be removed.");
        }
        QatOperationEventArgs e = new QatOperationEventArgs(element, BeforeRemoveFromQatEvent, element);
        e.Source = this;
        OnBeforeRemoveFromQat(e);
        if (e.Cancel)
        {
            return;
        }
        itemsControl.Items.Remove(element);
        e = new QatOperationEventArgs(element, AfterRemoveFromQatEvent, element);
        OnAfterRemoveFromQat(e);
    }

    private bool CanRemoveFromQat(object element)
    {
        if (element != null && QuickAccessToolbar != null && QuickAccessToolbar is ItemsControl)
        {
            return ((ItemsControl)QuickAccessToolbar).Items.Contains(element);
        }
        return false;
    }

    private static void OnAccessKeyPressed(object sender, AccessKeyPressedEventArgs e)
    {
        if (!Keyboard.IsKeyDown(Key.LeftAlt) && !Keyboard.IsKeyDown(Key.RightAlt))
        {
            e.Scope = sender;
            e.Handled = true;
        }
    }

    private void SetupEnterMenuMode()
    {
        if (m_EnterMenuModeDelegate != null)
        {
            return;
        }
        Type typeFromHandle = typeof(KeyboardNavigation);
        if (typeFromHandle.GetProperty("Current", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null, null) is KeyboardNavigation keyboardNavigation)
        {
            new UIPermission(UIPermissionWindow.AllWindows).Assert();
            try
            {
                EventInfo eventInfo = typeFromHandle.GetEvent("EnterMenuMode", BindingFlags.Instance | BindingFlags.NonPublic);
                Type eventHandlerType = eventInfo.EventHandlerType;
                MethodInfo method = typeof(Ribbon).GetMethod("xeom", BindingFlags.Instance | BindingFlags.NonPublic);
                Delegate handler = Delegate.CreateDelegate(eventHandlerType, this, method);
                object[] parameters = new object[1] { handler };
                m_EnterMenuModeDelegate = handler;
                eventInfo.GetAddMethod(nonPublic: true).Invoke(keyboardNavigation, parameters);
            }
            finally
            {
                CodeAccessPermission.RevertAssert();
            }
        }
    }

    internal bool EnterKeyTipsMode()
    {
        if (SelectedItem is RibbonTab ribbonTab)
        {
            ribbonTab.Focus();
            ShowKeyTips = true;
            return true;
        }
        return false;
    }

    private bool xeom(object sender, EventArgs e)
    {
        Window window = Window.GetWindow(this);
        if (window != null && !window.IsActive)
        {
            return false;
        }
        if (Mouse.Captured == null && !ShowKeyTips)
        {
            if (EnterKeyTipsMode())
            {
                return true;
            }
        }
        else if (ShowKeyTips)
        {
            RestorePreviousFocus();
        }
        else if (ApplicationMenu != null && ApplicationMenu is ApplicationMenu)
        {
            ApplicationMenu applicationMenu = ApplicationMenu as ApplicationMenu;
            if (applicationMenu.IsPopupOpen)
            {
                applicationMenu.IsPopupOpen = false;
            }
        }
        return false;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!e.Handled)
        {
            if (Keyboard.FocusedElement is RibbonTab)
            {
                if (e.Key == Key.Down)
                {
                    if (SelectedContent != null && SelectedContent is RibbonBarPanel)
                    {
                        RibbonBarPanel ribbonBarPanel = (RibbonBarPanel)SelectedContent;
                        e.Handled = ribbonBarPanel.FocusFirstRibbonBar();
                        ShowKeyTips = false;
                    }
                }
                else if (e.Key == Key.Up && QuickAccessToolbar is ItemsControl)
                {
                    e.Handled = FocusHelpers.FocusFirstChild(QuickAccessToolbar as ItemsControl);
                    ShowKeyTips = false;
                }
            }
            if (e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Up || e.Key == Key.Tab || e.Key == Key.Back)
            {
                ShowKeyTips = false;
            }
            if (e.Key == Key.Escape)
            {
                if (m_KeyTipsAdorner != null && m_KeyTipsAdorner.ContextObject != null && SelectedItem is RibbonTab)
                {
                    m_KeyTipsAdorner.ContextObject = null;
                    m_KeyTipsAdorner.KeyTipsStack = "";
                    ((RibbonTab)SelectedItem).Focus();
                    e.Handled = true;
                }
                else
                {
                    RestorePreviousFocus();
                    e.Handled = true;
                }
                if (IsMinimized && IsRibbonMenuOpen)
                {
                    IsRibbonMenuOpen = false;
                }
            }
        }
    }

    protected override void OnTextInput(TextCompositionEventArgs e)
    {
        base.OnTextInput(e);
        if (!e.Handled && m_KeyTipsAdorner != null && m_KeyTipsAdorner.ProcessTextInput(e))
        {
            RestorePreviousFocus();
        }
    }

    private UIElement GetElementWithKeyTip(string s)
    {
        if (s == null || s.Length == 0)
        {
            return null;
        }
        s = s.ToUpper();
        foreach (object item in (IEnumerable)Items)
        {
            if (item is UIElement { IsEnabled: not false, IsVisible: not false } uIElement && GetKeyTip(uIElement) == s)
            {
                return uIElement;
            }
        }
        if (ApplicationMenu != null && GetKeyTip(ApplicationMenu) == s)
        {
            return ApplicationMenu;
        }
        return null;
    }

    private void RestorePreviousFocus()
    {
        if (IsKeyboardFocusWithin)
        {
            Keyboard.Focus(null);
        }
        DependencyObject parent = Parent;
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

    private bool ContainsElement(IInputElement elem)
    {
        if (elem == this)
        {
            return true;
        }
        DependencyObject parent;
        MenuItem menuItem = elem as MenuItem;
        while (menuItem != null)
        {
            parent = menuItem.Parent;
            if (parent == null)
            {
                parent = ItemsControl.ItemsControlFromItemContainer(menuItem);
            }
            if (parent == this)
            {
                return true;
            }
            menuItem = parent as MenuItem;
        }
        return false;
    }

    protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
    {
        if (!(bool)e.NewValue)
        {
            ShowKeyTips = false;
        }
        base.OnIsKeyboardFocusWithinChanged(e);
    }

    internal void ShowKeyTipsForContext(RibbonTab contextObject)
    {
        if (IsMinimized)
        {
            ShowKeyTips = false;
            if (!contextObject.IsSelected)
            {
                contextObject.IsSelected = true;
            }
            if (!contextObject.IsFocused)
            {
                contextObject.Focus();
            }
            if (IsMinimized && !IsRibbonMenuOpen)
            {
                IsRibbonMenuOpen = true;
            }
            RibbonTab contextObject2 = SelectedItem as RibbonTab;
            KeyTipsAdorner keyTipsAdorner = new KeyTipsAdorner(m_PopupBorder.Child);
            keyTipsAdorner.RootControl = this;
            AdornerLayer.GetAdornerLayer(m_PopupBorder.Child).Add(keyTipsAdorner);
            keyTipsAdorner.ContextObject = contextObject2;
            m_KeyTipsAdorner = keyTipsAdorner;
        }
        else
        {
            ShowKeyTips = true;
            if (!contextObject.IsSelected)
            {
                contextObject.IsSelected = true;
                contextObject.Focus();
            }
            if (m_KeyTipsAdorner != null)
            {
                m_KeyTipsAdorner.ContextObject = contextObject;
            }
        }
    }

    private void InternalPostProcessInput(object sender, ProcessInputEventArgs e)
    {
        if (e.StagingItem.Input.RoutedEvent == TextCompositionManager.TextInputEvent && (Keyboard.Modifiers & ModifierKeys.Alt) != ModifierKeys.None)
        {
            TextCompositionEventArgs e2 = e.StagingItem.Input as TextCompositionEventArgs;
            if (e2.SystemText != "")
            {
                if (m_KeyTipsAdorner != null)
                {
                    m_KeyTipsAdorner.ProcessTextInput(e2);
                    return;
                }
                UIElement elementWithKeyTip = GetElementWithKeyTip(e2.SystemText);
                if (elementWithKeyTip != null)
                {
                    EnterKeyTipsMode();
                    if (m_KeyTipsAdorner != null)
                    {
                        if (elementWithKeyTip is RibbonTab)
                        {
                            ShowKeyTipsForContext(elementWithKeyTip as RibbonTab);
                        }
                        else
                        {
                            m_KeyTipsAdorner.ExecuteAction(elementWithKeyTip);
                        }
                    }
                    e2.Handled = true;
                }
            }
        }
    }

    private Key GetKey(KeyEventArgs e)
    {
        if (e.Key != Key.System)
        {
            return e.Key;
        }
        return e.SystemKey;
    }

    public void ChangeColorScheme(eRibbonVisualStyle colorTable)
    {
        if (Application.Current == null)
        {
            return;
        }
        ResourceDictionary colorTable2 = GetColorTable(colorTable);
        MergeDictionary(colorTable2);
    }

    public void ChangeColorScheme(eRibbonVisualStyle baseColorTable, Color baseColor)
    {
        if (Application.Current == null)
        {
            return;
        }
        ResourceDictionary rd = CreateColorScheme(baseColorTable, baseColor);
        MergeDictionary(rd);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad reads Application.Current.Resources with a different call and branch layout than Roslyn; direct, local and null-initialized forms tried")]
    private void MergeDictionary(ResourceDictionary rd) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public static void SetColorScheme(eRibbonVisualStyle colorTable)
    {
        if (Application.Current == null)
        {
            return;
        }
        MergeStaticDictionary(GetColorTable(colorTable));
    }

    public static void SetColorScheme(eRibbonVisualStyle baseColorTable, Color baseColor)
    {
        if (Application.Current == null)
        {
            return;
        }
        MergeStaticDictionary(CreateColorScheme(GetColorTable(baseColorTable), baseColor));
    }

    private static void MergeStaticDictionary(ResourceDictionary rd)
    {
        ResourceDictionary resourceDictionary = null;
        if (Application.Current == null)
        {
            return;
        }
        resourceDictionary = Application.Current.Resources;
        foreach (ResourceDictionary mergedDictionary in resourceDictionary.MergedDictionaries)
        {
            if (mergedDictionary is BlackSkin || mergedDictionary is BlueSkin)
            {
                resourceDictionary.MergedDictionaries.Remove(mergedDictionary);
                break;
            }
        }
        resourceDictionary.MergedDictionaries.Add(rd);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad keeps the dead null initializer of an unused local; Roslyn drops unused stores, as for RibbonBackgroundChrome.GetSystemCaptionHeight")]
    private static ResourceDictionary GetColorTable(eRibbonVisualStyle colorTable) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private static ResourceDictionary CreateColorScheme(ResourceDictionary rd, Color baseColor)
    {
        ColorFactory colorFactory = GetColorFactory(baseColor);
        foreach (object key in rd.Keys)
        {
            object obj = null;
            if (key is ComponentResourceKey)
            {
                string text = (key as ComponentResourceKey).ResourceId.ToString();
                if (text.StartsWith(RibbonColors.ButtonClass) && !text.StartsWith(RibbonColors.ButtonWithBackgroundClass))
                {
                    continue;
                }
            }
            obj = rd[key];
            if (obj is SolidColorBrush)
            {
                SolidColorBrush solidColorBrush = obj as SolidColorBrush;
                solidColorBrush.Color = colorFactory.GetColor(solidColorBrush.Color);
            }
            else if (obj is LinearGradientBrush)
            {
                foreach (GradientStop gradientStop in (obj as LinearGradientBrush).GradientStops)
                {
                    gradientStop.Color = colorFactory.GetColor(gradientStop.Color);
                }
            }
            else
            {
                if (!(obj is RadialGradientBrush))
                {
                    continue;
                }
                foreach (GradientStop gradientStop2 in (obj as RadialGradientBrush).GradientStops)
                {
                    gradientStop2.Color = colorFactory.GetColor(gradientStop2.Color);
                }
            }
        }
        return rd;
    }

    private static void OnButtonDropDownCheckedClick(object sender, RoutedEventArgs e)
    {
        Ribbon ribbon = (Ribbon)sender;
        if (e.Source is ButtonDropDown)
        {
            ribbon.SyncChecked(e.Source as ButtonDropDown);
        }
        else if (e.OriginalSource is ButtonDropDown)
        {
            ribbon.SyncChecked(e.OriginalSource as ButtonDropDown);
        }
    }

    private void SyncChecked(ButtonDropDown button)
    {
        if (button == null || button.Name == "" || !IsElementOnQat(button) || button.Command is ButtonDropDownCommand)
        {
            return;
        }
        foreach (ButtonDropDown allInstance in GetAllInstances(button.Name))
        {
            if (allInstance != button)
            {
                allInstance.IsChecked = button.IsChecked;
            }
        }
    }

    public List<ButtonDropDown> GetAllInstances(string name)
    {
        List<ButtonDropDown> list = new List<ButtonDropDown>();
        if (name.Length == 0)
        {
            return list;
        }
        if (QuickAccessToolbar is ItemsControl ic)
        {
            FindAllInstances(ic, name, list);
        }
        FindAllInstances(this, name, list);
        return list;
    }

    private void FindAllInstances(ItemsControl ic, string name, List<ButtonDropDown> list)
    {
        foreach (object item in (IEnumerable)ic.Items)
        {
            if (item is ButtonDropDown buttonDropDown)
            {
                if (buttonDropDown.Name == name)
                {
                    list.Add(buttonDropDown);
                }
                else if (buttonDropDown.Name.StartsWith("SysQatButton_") && buttonDropDown.Items.Count > 0 && buttonDropDown.Items[0] is RibbonBar)
                {
                    FindAllInstances(buttonDropDown.Items[0] as RibbonBar, name, list);
                }
            }
            else if (item is ItemsControl)
            {
                FindAllInstances(item as ItemsControl, name, list);
            }
            else if (item is Panel)
            {
                FindAllInstances(item as Panel, name, list);
            }
        }
    }

    private void FindAllInstances(Panel p, string name, List<ButtonDropDown> list)
    {
        foreach (UIElement child in p.Children)
        {
            if (child is ButtonDropDown buttonDropDown && buttonDropDown.Name == name)
            {
                list.Add(buttonDropDown);
            }
            else if (child is ItemsControl)
            {
                FindAllInstances(child as ItemsControl, name, list);
            }
            else if (child is Panel)
            {
                FindAllInstances(child as Panel, name, list);
            }
        }
    }

    internal static void SetIsLivePreviewActive(FrameworkElement elem, bool active)
    {
        if (_IsLivePreviewActive != active)
        {
            _IsLivePreviewActive = active;
            if (elem != null)
            {
                if (_IsLivePreviewActive)
                {
                    elem.RaiseEvent(new RoutedEventArgs(EnterLivePreviewEvent, elem));
                }
                else
                {
                    elem.RaiseEvent(new RoutedEventArgs(ExitLivePreviewEvent, elem));
                }
            }
        }
    }

    private static void OnPopupIsSelectedChanged(object sender, RoutedPropertyChangedEventArgs<bool> e)
    {
        Ribbon ribbon = (Ribbon)sender;
        if (ribbon != null)
        {
            ribbon.OnSelectedChanged(sender, e);
        }
    }

    protected virtual void InternalMouseButtonDown(MouseButtonEventArgs e)
    {
        if (ShowKeyTips)
        {
            ShowKeyTips = false;
        }
        m_PopupHandler.ClosePopupOnMouseEvent(e);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad's first conditional branch on the OriginalSource cast has the opposite sense to Roslyn's; direct as-cast and local forms tried")]
    private void InternalPreviewMouseButtonDown(MouseButtonEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void PopupHandlerInternalMenuModeChanged(object sender, EventArgs e)
    {
        if (!m_PopupHandler.IsPopupMode && IsRibbonMenuOpen)
        {
            IsRibbonMenuOpen = false;
        }
    }

    internal static void ShowKeyboardCues(DependencyObject obj, bool value)
    {
        if (s_ShowKeyboardCues == null)
        {
            s_ShowKeyboardCues = typeof(KeyboardNavigation).GetField("ShowKeyboardCuesProperty", BindingFlags.Static | BindingFlags.NonPublic);
        }
        if (s_ShowKeyboardCues != null && obj != null)
        {
            DependencyProperty cues = s_ShowKeyboardCues.GetValue(null) as DependencyProperty;
            obj.SetValue(cues, true);
        }
    }

    bool IPopupParentControl.QueryMouseCapturePopupClose(DependencyObject sourceObject)
    {
        return true;
    }

}
