#nullable disable
using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Controls.Primitives;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class NavigationPane
{
    [MirrorVerified("Release IL")]
    private static void OnLicenseKeyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((NavigationPane)d).OnLicenseKeyChanged();

    [MirrorVerified("Release IL")]
    private void OnLicenseKeyChanged() => WinApi.ValidateLicenseKey(LicenseKey);

    [MirrorVerified("Release IL")]
    protected virtual void OnExpanded(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnCollapsed(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnPopupOpened(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnPopupClosed(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnBeforeCustomizeDialogEvent(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    public static readonly RoutedEvent PopupOpenedEvent;

    [MirrorVerified("Release IL")]
    private void InternalPopupOpened(object sender, EventArgs e) => OnPopupOpened(new RoutedEventArgs(PopupOpenedEvent, this));

    [MirrorVerified("Release IL")]
    private static void OnLostMouseCapture(object sender, MouseEventArgs e) => ((NavigationPane)sender).SystemLostMouseCapture(e);

    [MirrorVerified("Release IL")]
    private static void MouseDownOutsideCapturedElement(object sender, MouseButtonEventArgs e) => ((NavigationPane)sender).MouseDownOutsideCapturedElement(e);

    [MirrorVerified("Release IL")]
    protected override void OnSelectionChanged(SelectionChangedEventArgs e)
    {
        base.OnSelectionChanged(e);
        UpdateAllSelectedContent();
        CommandManager.InvalidateRequerySuggested();
    }

    [MirrorVerified("Release IL")]
    private void UpdateAllSelectedContent()
    {
        UpdateSelectedHeader();
        UpdateSelectedContent();
    }

    [MirrorVerified("Release IL")]
    internal ContentPresenter GetSelectedContentPresenter() => base.GetTemplateChild("PART_PaneContentHost") as ContentPresenter;

    [MirrorVerified("Release IL")]
    private HeaderedContentControl GetSelectedItem() => base.SelectedItem as HeaderedContentControl;

    [MirrorVerified("Release IL")]
    private static void IsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((NavigationPane)d).IsExpandedChanged(e);

    [MirrorVerified("Release IL")]
    private static void LargeItemsCountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((NavigationPane)d).LargeItemsCountChanged(e);

    [MirrorVerified("Release IL")]
    private void LargeItemsCountChanged(DependencyPropertyChangedEventArgs e) => UpdateItemsState();

    [MirrorVerified("Release IL")]
    protected override bool IsItemItsOwnContainerOverride(object item) => item is PaneItem;

    [MirrorVerified("Release IL")]
    protected override DependencyObject GetContainerForItemOverride() => new PaneItem();

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LicenseKeyProperty;

    [MirrorVerified("Release IL")]
    public string LicenseKey { get => (string)base.GetValue(LicenseKeyProperty); set => base.SetValue(LicenseKeyProperty, value); }

    [MirrorVerified("Release IL")]
    private NavigationPanePanel _ItemsPanel;

    [MirrorVerified("Release IL")]
    public NavigationPanePanel InternalItemsPanel => _ItemsPanel;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedPaneItemProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedPaneItemPropertyKey;

    [MirrorVerified("Release IL")]
    public PaneItem SelectedPaneItem { get => (PaneItem)base.GetValue(SelectedPaneItemProperty); internal set => base.SetValue(SelectedPaneItemPropertyKey, value); }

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
    public static readonly DependencyProperty SelectedContentHeaderProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedContentHeaderPropertyKey;

    [MirrorVerified("Release IL")]
    public object SelectedContentHeader { get => base.GetValue(SelectedContentHeaderProperty); internal set => base.SetValue(SelectedContentHeaderPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ContentTemplateProperty;

    [MirrorVerified("Release IL")]
    public DataTemplate ContentTemplate { get => (DataTemplate)base.GetValue(ContentTemplateProperty); set => base.SetValue(ContentTemplateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ContentTemplateSelectorProperty;

    [MirrorVerified("Release IL")]
    public DataTemplateSelector ContentTemplateSelector { get => (DataTemplateSelector)base.GetValue(ContentTemplateSelectorProperty); set => base.SetValue(ContentTemplateSelectorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ExpandedWidthProperty;

    [MirrorVerified("Release IL")]
    public double ExpandedWidth { get => (double)base.GetValue(ExpandedWidthProperty); set => base.SetValue(ExpandedWidthProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CollapsedWidthProperty;

    [MirrorVerified("Release IL")]
    public double CollapsedWidth { get => (double)base.GetValue(CollapsedWidthProperty); set => base.SetValue(CollapsedWidthProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LargeItemsCountProperty;

    [MirrorVerified("Release IL")]
    public int LargeItemsCount { get => (int)base.GetValue(LargeItemsCountProperty); set => base.SetValue(LargeItemsCountProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsExpandedProperty;

    [MirrorVerified("Release IL")]
    public bool IsExpanded { get => (bool)base.GetValue(IsExpandedProperty); set => base.SetValue(IsExpandedProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SystemTextProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SystemTextPropertyKey;

    [MirrorVerified("Release IL")]
    public NavigationPaneLocalization SystemText { get => (NavigationPaneLocalization)base.GetValue(SystemTextProperty); internal set => base.SetValue(SystemTextPropertyKey, value); }

    private const string PartPaneContentPresenter = "PART_PaneContentHost";

    private const string PartItemsPanel = "PART_ItemPanel";

    private const string PartPopup = "PART_Popup";

    private const string PartPopupToggle = "PART_PopupToggle";

    private Popup _Popup;

    private ToggleButton _PopupToggle;

    public static RoutedCommand Collapse;

    public static RoutedCommand Expand;

    public static readonly RoutedEvent ExpandedEvent;

    public static readonly RoutedEvent CollapsedEvent;

    public static readonly RoutedEvent PopupClosedEvent;

    public static readonly RoutedEvent BeforeCustomizeDialogEvent;

    private bool _ReTakeMouseCapture;

    private double _ActualExpandedWidth = double.NaN;

    public static readonly string SystemShowMoreButtonsMenuItem;

    public static readonly string SystemShowFewerButtonsMenuItem;

    public static readonly string SystemNavPaneOptionMenuItem;

    public static readonly string SystemAddRemoveMenuItem;

    internal double MinimumContentHeight
    {
        get
        {
            if (SelectedContent is FrameworkElement && ((FrameworkElement)SelectedContent).MinHeight > 0.0)
            {
                return ((FrameworkElement)SelectedContent).MinHeight;
            }
            if (_ItemsPanel != null && _ItemsPanel.FirstVisible != null)
            {
                Size val = _ItemsPanel.FirstVisible.RenderSize;
                if (val.Height > 0.0)
                {
                    val = _ItemsPanel.FirstVisible.RenderSize;
                    return val.Height / 2.0;
                }
                val = _ItemsPanel.FirstVisible.DesiredSize;
                if (val.Height > 0.0)
                {
                    val = _ItemsPanel.FirstVisible.DesiredSize;
                    return val.Height / 2.0;
                }
            }
            return double.NaN;
        }
    }

    private bool IsPopupOpen
    {
        get
        {
            if (_Popup != null)
            {
                return _Popup.IsOpen;
            }
            return false;
        }
    }

    public event RoutedEventHandler Expanded
    {
        add
        {
            AddHandler(ExpandedEvent, value);
        }
        remove
        {
            RemoveHandler(ExpandedEvent, value);
        }
    }

    public event RoutedEventHandler Collapsed
    {
        add
        {
            AddHandler(CollapsedEvent, value);
        }
        remove
        {
            RemoveHandler(CollapsedEvent, value);
        }
    }

    public event RoutedEventHandler PopupOpened
    {
        add
        {
            AddHandler(PopupOpenedEvent, value);
        }
        remove
        {
            RemoveHandler(PopupOpenedEvent, value);
        }
    }

    public event RoutedEventHandler PopupClosed
    {
        add
        {
            AddHandler(PopupClosedEvent, value);
        }
        remove
        {
            RemoveHandler(PopupClosedEvent, value);
        }
    }

    public event RoutedEventHandler BeforeCustomizeDialog
    {
        add
        {
            AddHandler(BeforeCustomizeDialogEvent, value);
        }
        remove
        {
            RemoveHandler(BeforeCustomizeDialogEvent, value);
        }
    }

    static NavigationPane()
    {
        Collapse = new RoutedCommand("Collapse", typeof(NavigationPane));
        Expand = new RoutedCommand("Expand", typeof(NavigationPane));
        LicenseKeyProperty = DependencyProperty.Register("LicenseKey", typeof(string), typeof(NavigationPane), new FrameworkPropertyMetadata((object)"", OnLicenseKeyChanged));
        SystemShowMoreButtonsMenuItem = "SystemShowMoreButtonsMenuItem";
        SystemShowFewerButtonsMenuItem = "SystemShowFewerButtonsMenuItem";
        SystemNavPaneOptionMenuItem = "SystemNavPaneOptionMenuItem";
        SystemAddRemoveMenuItem = "SystemAddRemoveMenuItem";
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationPane), new FrameworkPropertyMetadata(typeof(NavigationPane)));
        SelectedContentPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContent", typeof(object), typeof(NavigationPane), new FrameworkPropertyMetadata(null));
        SelectedContentProperty = SelectedContentPropertyKey.DependencyProperty;
        SelectedContentTemplatePropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentTemplate", typeof(DataTemplate), typeof(NavigationPane), new FrameworkPropertyMetadata(null));
        SelectedContentTemplateProperty = SelectedContentTemplatePropertyKey.DependencyProperty;
        SelectedContentTemplateSelectorPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentTemplateSelector", typeof(DataTemplateSelector), typeof(NavigationPane), new FrameworkPropertyMetadata(null));
        SelectedContentTemplateSelectorProperty = SelectedContentTemplateSelectorPropertyKey.DependencyProperty;
        SelectedContentHeaderPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentHeader", typeof(object), typeof(NavigationPane), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
        SelectedContentHeaderProperty = SelectedContentHeaderPropertyKey.DependencyProperty;
        ContentTemplateProperty = DependencyProperty.Register("ContentTemplate", typeof(DataTemplate), typeof(NavigationPane), new FrameworkPropertyMetadata(null));
        ContentTemplateSelectorProperty = DependencyProperty.Register("ContentTemplateSelector", typeof(DataTemplateSelector), typeof(NavigationPane), new FrameworkPropertyMetadata(null));
        SelectedPaneItemPropertyKey = DependencyProperty.RegisterReadOnly("SelectedPaneItem", typeof(PaneItem), typeof(NavigationPane), new FrameworkPropertyMetadata(null));
        SelectedPaneItemProperty = SelectedPaneItemPropertyKey.DependencyProperty;
        IsExpandedProperty = DependencyProperty.Register("IsExpanded", typeof(bool), typeof(NavigationPane), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsParentArrange, IsExpandedChanged));
        LargeItemsCountProperty = DependencyProperty.Register("LargeItemsCount", typeof(int), typeof(NavigationPane), new FrameworkPropertyMetadata(3, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange, LargeItemsCountChanged));
        SystemTextPropertyKey = DependencyProperty.RegisterReadOnly("SystemText", typeof(NavigationPaneLocalization), typeof(NavigationPane), new FrameworkPropertyMetadata(null));
        SystemTextProperty = SystemTextPropertyKey.DependencyProperty;
        ExpandedWidthProperty = DependencyProperty.Register("ExpandedWidth", typeof(double), typeof(NavigationPane), new FrameworkPropertyMetadata(double.NaN));
        CollapsedWidthProperty = DependencyProperty.Register("CollapsedWidth", typeof(double), typeof(NavigationPane), new FrameworkPropertyMetadata(33.0));
        EventManager.RegisterClassHandler(typeof(NavigationPane), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
        EventManager.RegisterClassHandler(typeof(NavigationPane), Mouse.PreviewMouseDownOutsideCapturedElementEvent, new MouseButtonEventHandler(MouseDownOutsideCapturedElement));
        ExpandedEvent = EventManager.RegisterRoutedEvent("Expanded", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NavigationPane));
        CollapsedEvent = EventManager.RegisterRoutedEvent("Collapsed", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NavigationPane));
        PopupOpenedEvent = EventManager.RegisterRoutedEvent("PopupOpened", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NavigationPane));
        PopupClosedEvent = EventManager.RegisterRoutedEvent("PopupClosed", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NavigationPane));
        BeforeCustomizeDialogEvent = EventManager.RegisterRoutedEvent("BeforeCustomizeDialog", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NavigationPane));
    }

    public NavigationPane()
    {
        SystemText = new NavigationPaneLocalization();
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_PopupToggle != null)
        {
            _PopupToggle.Click -= PopupToggleClick;
        }
        if (_Popup != null)
        {
            _Popup.Opened -= InternalPopupOpened;
        }
        _ItemsPanel = GetTemplateChild("PART_ItemPanel") as NavigationPanePanel;
        _Popup = GetTemplateChild("PART_Popup") as Popup;
        if (_Popup != null)
        {
            _Popup.Opened += InternalPopupOpened;
        }
        _PopupToggle = GetTemplateChild("PART_PopupToggle") as ToggleButton;
        if (_PopupToggle != null)
        {
            _PopupToggle.Click += PopupToggleClick;
        }
        UpdateAllSelectedContent();
    }

    private void PopupToggleClick(object sender, RoutedEventArgs e)
    {
        if (_Popup == null)
        {
            return;
        }
        if (_PopupToggle.IsChecked == true)
        {
            _Popup.Placement = PlacementMode.Right;
            _Popup.PlacementTarget = _PopupToggle;
            if (ExpandedWidth != double.NaN)
            {
                _Popup.Width = ExpandedWidth;
            }
            else if (_ActualExpandedWidth != double.NaN)
            {
                _Popup.Width = _ActualExpandedWidth;
            }
            _Popup.Height = _PopupToggle.RenderSize.Height + _ItemsPanel.RenderSize.Height - _ItemsPanel.SmallItemsHeight + 16.0;
            _Popup.IsOpen = true;
            if (!Mouse.Capture(this, CaptureMode.SubTree))
            {
                _Popup.IsOpen = false;
            }
            else
            {
                _Popup.Closed += InternalPopupClosed;
            }
        }
        else
        {
            _Popup.IsOpen = false;
        }
    }

    private void InternalPopupClosed(object sender, EventArgs e)
    {
        if (_PopupToggle != null)
        {
            _PopupToggle.IsChecked = false;
        }
        if (_Popup != null)
        {
            _Popup.Closed -= InternalPopupClosed;
        }
        if (IsMouseCaptured)
        {
            Mouse.Capture(null);
        }
        OnPopupClosed(new RoutedEventArgs(PopupClosedEvent, this));
    }

    private void SystemLostMouseCapture(MouseEventArgs e)
    {
        if (!IsPopupOpen)
        {
            return;
        }
        if (Mouse.Captured != this)
        {
            if (Mouse.Captured == null && _ReTakeMouseCapture)
            {
                Mouse.Capture(this, CaptureMode.SubTree);
                _ReTakeMouseCapture = false;
            }
            else if (Mouse.Captured != null && IgnoreMouseCapture(Mouse.Captured))
            {
                _ReTakeMouseCapture = true;
            }
            else
            {
                ClosePopup();
            }
        }
    }

    private bool IgnoreMouseCapture(IInputElement p)
    {
        if (p is PaneItem && Items.Contains(p))
        {
            return true;
        }
        if (GetTemplateChild("PopupBorder") is UIElement parent && p is UIElement && ParentPopupControlImpl.IsChildOf(parent, p as UIElement))
        {
            return true;
        }
        return false;
    }

    protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
    {
        if (IsPopupOpen)
        {
            Point position = e.GetPosition(this);
            Rect val = new Rect(RenderSize);
            if (val.Contains(position))
            {
                ClosePopup();
            }
        }
        base.OnPreviewMouseDown(e);
    }

    private void MouseDownOutsideCapturedElement(MouseButtonEventArgs e)
    {
        if (IsPopupOpen)
        {
            ClosePopup();
        }
    }

    private void ClosePopup()
    {
        if (_Popup == null)
        {
            return;
        }
        _Popup.IsOpen = false;
    }

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        PropertyInfo property = (this).GetType().GetProperty("CanSelectMultiple", BindingFlags.Instance | BindingFlags.NonPublic);
        if (property != null)
        {
            property.SetValue(this, false, null);
        }
        ItemContainerGenerator.StatusChanged += OnGeneratorStatusChanged;
        CommandBindings.Add(new CommandBinding(Collapse, ExecuteCollapseCommand));
        CommandBindings.Add(new CommandBinding(Expand, ExecuteExpandCommand));
    }

    private void ExecuteCollapseCommand(object sender, ExecutedRoutedEventArgs e)
    {
        if (IsExpanded)
        {
            IsExpanded = false;
        }
        e.Handled = true;
    }

    private void ExecuteExpandCommand(object sender, ExecutedRoutedEventArgs e)
    {
        if (!IsExpanded)
        {
            IsExpanded = true;
        }
        e.Handled = true;
    }

    private void OnGeneratorStatusChanged(object sender, EventArgs e)
    {
        if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
        {
            if (HasItems && SelectedIndex < 0)
            {
                SelectedIndex = 0;
            }
            UpdateItemsState();
            UpdateAllSelectedContent();
        }
    }

    internal void UpdateSelectedContent()
    {
        if (SelectedIndex < 0)
        {
            SelectedContent = null;
            SelectedPaneItem = null;
            return;
        }
        HeaderedContentControl selectedItem = GetSelectedItem();
        if (selectedItem != null)
        {
            SelectedPaneItem = selectedItem as PaneItem;
            SelectedContent = selectedItem.Content;
            ContentPresenter selectedContentPresenter = GetSelectedContentPresenter();
            if (selectedContentPresenter != null)
            {
                selectedContentPresenter.HorizontalAlignment = HorizontalAlignment.Stretch;
                selectedContentPresenter.VerticalAlignment = VerticalAlignment.Stretch;
            }
            if (selectedItem.ContentTemplate != null || selectedItem.ContentTemplateSelector != null)
            {
                SelectedContentTemplate = selectedItem.ContentTemplate;
                SelectedContentTemplateSelector = selectedItem.ContentTemplateSelector;
            }
            else
            {
                SelectedContentTemplate = ContentTemplate;
                SelectedContentTemplateSelector = ContentTemplateSelector;
            }
        }
    }

    internal void UpdateSelectedHeader()
    {
        if (SelectedIndex < 0)
        {
            SelectedContentHeader = null;
            return;
        }
        HeaderedContentControl selectedItem = GetSelectedItem();
        if (selectedItem != null)
        {
            SelectedContentHeader = CloningMachine.GetObjectCopy(selectedItem.Header, deepCopy: false);
        }
        PaneItem paneItem = selectedItem as PaneItem;
        if (selectedItem != null && paneItem.Title != null)
        {
            SelectedContentHeader = paneItem.Title;
        }
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        if (SelectedIndex == -1 && Items.Count > 0 && ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
        {
            foreach (object item in (IEnumerable)Items)
            {
                if (item is UIElement)
                {
                    if ((item as UIElement).Visibility == Visibility.Visible)
                    {
                        SelectedItem = item;
                        break;
                    }
                    continue;
                }
                SelectedItem = item;
                break;
            }
        }
        UpdateItemsState();
        base.OnItemsChanged(e);
    }

    internal void UpdateItemsState()
    {
        int num = LargeItemsCount;
        bool isExpanded = IsExpanded;
        for (int i = 0; i < Items.Count; i++)
        {
            PaneItem paneItem = Items[i] as PaneItem;
            if (paneItem == null)
            {
                paneItem = ItemContainerGenerator.ContainerFromIndex(i) as PaneItem;
            }
            if (paneItem == null)
            {
                continue;
            }
            if (paneItem.PaneExpanded != isExpanded)
            {
                paneItem.PaneExpanded = isExpanded;
            }
            if (paneItem.Visibility != Visibility.Collapsed)
            {
                if (num > 0)
                {
                    paneItem.SmallState = false;
                    num--;
                }
                else
                {
                    paneItem.SmallState = true;
                }
            }
        }
    }

    private void IsExpandedChanged(DependencyPropertyChangedEventArgs e)
    {
        if (IsExpanded)
        {
            Width = ExpandedWidth;
            ExpandedWidth = double.NaN;
            OnExpanded(new RoutedEventArgs(ExpandedEvent, this));
        }
        else
        {
            ExpandedWidth = Width;
            _ActualExpandedWidth = ActualWidth;
            Width = CollapsedWidth;
            OnCollapsed(new RoutedEventArgs(CollapsedEvent, this));
        }
        UpdateItemsState();
    }

    public void ShowOptionsDialog()
    {
        RoutedEventArgs e = new RoutedEventArgs(BeforeCustomizeDialogEvent, this);
        OnBeforeCustomizeDialogEvent(e);
        if (e.Handled)
        {
            return;
        }
        NavigationPaneCustomizeDialog navigationPaneCustomizeDialog = new NavigationPaneCustomizeDialog();
        navigationPaneCustomizeDialog.Initialize(this);
        Window window = Window.GetWindow(this);
        if (window != null)
        {
            navigationPaneCustomizeDialog.Owner = window;
        }
        navigationPaneCustomizeDialog.ShowDialog();
    }

    internal void ItemVisibilityChanged(PaneItem paneItem)
    {
        if (paneItem.IsSelected && paneItem.Visibility != Visibility.Visible)
        {
            foreach (object item in (IEnumerable)Items)
            {
                PaneItem paneItem2 = item as PaneItem;
                if (paneItem2 != null && paneItem2.Visibility == Visibility.Visible)
                {
                    paneItem2.IsSelected = true;
                    break;
                }
            }
        }
    }
}
