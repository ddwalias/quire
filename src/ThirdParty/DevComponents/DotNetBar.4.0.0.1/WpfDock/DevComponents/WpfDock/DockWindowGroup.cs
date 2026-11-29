#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Xml;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockWindowGroup
{
    [MirrorVerified("Release IL")]
    private void ButtonOptionsMouseRightButtonDown(object sender, MouseButtonEventArgs e) => e.Handled = true;

    [MirrorVerified("Release IL")]
    public DockSite GetDockSite() => DockSite.GetDockSite(this);

    [MirrorVerified("Release IL")]
    private void UpdateAllSelectedContent()
    {
        UpdateSelectedHeader();
        UpdateSelectedContent();
    }

    [MirrorVerified("Release IL")]
    internal ContentPresenter GetSelectedContentPresenter() => base.GetTemplateChild("PART_TabContentHost") as ContentPresenter;

    [MirrorVerified("Release IL")]
    protected override void OnSelectionChanged(SelectionChangedEventArgs e)
    {
        base.OnSelectionChanged(e);
        UpdateAllSelectedContent();
        UpdateZOrder();
        UpdateStateProperties();
        CommandManager.InvalidateRequerySuggested();
    }

    [MirrorVerified("Release IL")]
    private HeaderedContentControl GetSelectedItem() => base.SelectedItem as HeaderedContentControl;

    [MirrorVerified("Release IL")]
    protected override bool IsItemItsOwnContainerOverride(object item) => item is DockWindow;

    [MirrorVerified("Release IL")]
    protected override DependencyObject GetContainerForItemOverride() => new DockWindow();

    [MirrorVerified("Release IL")]
    public void AddDockWindow(DockWindow wnd) => base.Items.Add(wnd);

    [MirrorVerified("Release IL")]
    public void RemoveDockWindow(DockWindow wnd) => base.Items.Remove(wnd);

    [MirrorVerified("Release IL")]
    private UIElement m_InnerContent;

    [MirrorVerified("Release IL")]
    internal UIElement InnerContent => m_InnerContent;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedDockWindowProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedDockWindowPropertyKey;

    [MirrorVerified("Release IL")]
    public DockWindow SelectedDockWindow { get => (DockWindow)base.GetValue(SelectedDockWindowProperty); internal set => base.SetValue(SelectedDockWindowPropertyKey, value); }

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
    public static readonly DependencyProperty IsFloatingProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey IsFloatingPropertyKey;

    [MirrorVerified("Release IL")]
    public bool IsFloating { get => (bool)base.GetValue(IsFloatingProperty); internal set => base.SetValue(IsFloatingPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TabVisibilityProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey TabVisibilityPropertyKey;

    [MirrorVerified("Release IL")]
    public Visibility TabVisibility { get => (Visibility)base.GetValue(TabVisibilityProperty); internal set => base.SetValue(TabVisibilityPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanCloseProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey CanClosePropertyKey;

    [MirrorVerified("Release IL")]
    public bool CanClose { get => (bool)base.GetValue(CanCloseProperty); internal set => base.SetValue(CanClosePropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanAutoHideProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey CanAutoHidePropertyKey;

    [MirrorVerified("Release IL")]
    public bool CanAutoHide { get => (bool)base.GetValue(CanAutoHideProperty); internal set => base.SetValue(CanAutoHidePropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsAutoHideProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey IsAutoHidePropertyKey;

    [MirrorVerified("Release IL")]
    public bool IsAutoHide { get => (bool)base.GetValue(IsAutoHideProperty); internal set => base.SetValue(IsAutoHidePropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty OptionsMenuProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey OptionsMenuPropertyKey;

    [MirrorVerified("Release IL")]
    public Visibility OptionsMenu { get => (Visibility)base.GetValue(OptionsMenuProperty); internal set => base.SetValue(OptionsMenuPropertyKey, value); }

    [MirrorVerified("Release IL")]
    private eDockSide m_LastDockSide = eDockSide.Left;

    [MirrorVerified("Release IL")]
    private eDockSide m_LastDockReference = eDockSide.Left;

    [MirrorVerified("Release IL")]
    private string m_LastDockReferenceId = "";

    [MirrorVerified("Release IL")]
    private string m_Id = "";

    [MirrorVerified("Release IL")]
    public string Id => m_Id;

    [MirrorVerified("Release IL")]
    internal eDockSide LastDockSide { get => m_LastDockSide; set => m_LastDockSide = value; }

    [MirrorVerified("Release IL")]
    internal eDockSide LastDockReference { get => m_LastDockReference; set => m_LastDockReference = value; }

    [MirrorVerified("Release IL")]
    internal string LastDockReferenceId { get => m_LastDockReferenceId; set => m_LastDockReferenceId = value; }

    [MirrorVerified("Release IL")]
    private bool m_LastDockIsFullSizeDock;

    [MirrorVerified("Release IL")]
    internal bool LastDockIsFullSizeDock { get => m_LastDockIsFullSizeDock; set => m_LastDockIsFullSizeDock = value; }

    [MirrorVerified("Release IL")]
    private ContextMenu m_ContextMenuOptions;

    [MirrorVerified("Release IL")]
    internal ContextMenu OptionsContextMenu => m_ContextMenuOptions;

    [MirrorVerified("Release IL")]
    public IEnumerable<DockWindow> WindowItems => Enumerable.OfType<DockWindow>(ItemsTabSelector.ViewItems);

    [MirrorVerified("Release IL")]
    public int WindowsCount => base.Items.Count;

    [MirrorVerified("Release IL")]
    public DockWindow SelectedWindow { get => base.SelectedItem as DockWindow; set => base.SelectedItem = value; }

    [MirrorVerified("Release IL")]
    public IList<UIElement> ViewItems => Enumerable.ToList<UIElement>(Enumerable.OfType<UIElement>(base.Items));

    [MirrorVerified("Release IL")]
    public int SelectedViewIndex { get => base.SelectedIndex; set => base.SelectedIndex = value; }

    public static readonly DependencyProperty SelectedContentProperty;

    private static readonly DependencyPropertyKey SelectedContentPropertyKey;

    private const string PartTabContentPresenter = "PART_TabContentHost";

    private const string PartGroupCaption = "PART_GroupCaption";

    private const string PartButtonOptions = "OptionsButton";

    private const string PartContextMenuOptions = "OptionsMenu";

    private const string PartContextMenuWindowList = "WindowList";

    private const string PartTabPanel = "PART_TabPanel";

    private const string PartTabManager = "PART_TabManager";

    private const string PartInnerContent = "InnerContent";

    private UIElement m_GroupCaption;

    private Point m_MouseDownPoint;

    internal bool AutoHideGroup;

    private Panel m_TabPanel;

    private ITabManager m_TabManager;

    private Button m_ButtonOptions;

    private ContextMenu m_ContextMenuWindowsList;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object SelectedContent
    {
        get
        {
            return GetValue(SelectedContentProperty);
        }
        internal set
        {
            if (value != SelectedContent)
            {
                SetValue(SelectedContentPropertyKey, value);
            }
        }
    }

    internal bool CanFloat
    {
        get
        {
            if (SelectedItem is DockWindow)
            {
                return ((DockWindow)SelectedItem).CanFloat;
            }
            return true;
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public bool CanDockTop
    {
        get
        {
            if (SelectedItem is DockWindow)
            {
                return ((DockWindow)SelectedItem).CanDockTop;
            }
            return true;
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public bool CanDockBottom
    {
        get
        {
            if (SelectedItem is DockWindow)
            {
                return ((DockWindow)SelectedItem).CanDockBottom;
            }
            return true;
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public bool CanDockLeft
    {
        get
        {
            if (SelectedItem is DockWindow)
            {
                return ((DockWindow)SelectedItem).CanDockLeft;
            }
            return true;
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public bool CanDockRight
    {
        get
        {
            if (SelectedItem is DockWindow)
            {
                return ((DockWindow)SelectedItem).CanDockRight;
            }
            return true;
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public bool CanDockAsDocument
    {
        get
        {
            if (SelectedItem is DockWindow)
            {
                return ((DockWindow)SelectedItem).CanDockAsDocument;
            }
            return true;
        }
    }

    internal Rect FloatingRect
    {
        get
        {
            if (SelectedItem is DockWindow)
            {
                return ((DockWindow)SelectedItem).FloatingRect;
            }
            return new Rect(100.0, 100.0, 150.0, 200.0);
        }
        set
        {
            if (SelectedItem is DockWindow)
            {
                ((DockWindow)SelectedItem).FloatingRect = value;
            }
        }
    }

    internal int VisibleItemsCount
    {
        get
        {
            int count = 0;
            foreach (object item in (IEnumerable)Items)
            {
                FrameworkElement frameworkElement = item as FrameworkElement;
                if (frameworkElement != null && frameworkElement.Visibility == Visibility.Visible)
                {
                    count++;
                }
            }
            return count;
        }
    }

    internal bool IsMouseInsideTabPanel
    {
        get
        {
            if (m_TabPanel == null)
            {
                return false;
            }
            Point position = Mouse.GetPosition(m_TabPanel);
            Rect val = new Rect(0.0, 0.0, m_TabPanel.ActualWidth, m_TabPanel.ActualHeight);
            return val.Contains(position);
        }
    }

    [MirrorVerified("Release IL")]
    private ITabSelector ItemsTabSelector => m_TabManager != null ? m_TabManager : this;

    static DockWindowGroup()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DockWindowGroup), new FrameworkPropertyMetadata(typeof(DockWindowGroup)));
        SelectedContentPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContent", typeof(object), typeof(DockWindowGroup), new FrameworkPropertyMetadata(null));
        SelectedContentProperty = SelectedContentPropertyKey.DependencyProperty;
        SelectedContentTemplatePropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentTemplate", typeof(DataTemplate), typeof(DockWindowGroup), new FrameworkPropertyMetadata(null));
        SelectedContentTemplateProperty = SelectedContentTemplatePropertyKey.DependencyProperty;
        SelectedContentTemplateSelectorPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentTemplateSelector", typeof(DataTemplateSelector), typeof(DockWindowGroup), new FrameworkPropertyMetadata(null));
        SelectedContentTemplateSelectorProperty = SelectedContentTemplateSelectorPropertyKey.DependencyProperty;
        SelectedContentHeaderPropertyKey = DependencyProperty.RegisterReadOnly("SelectedContentHeader", typeof(object), typeof(DockWindowGroup), new FrameworkPropertyMetadata(null));
        SelectedContentHeaderProperty = SelectedContentHeaderPropertyKey.DependencyProperty;
        ContentTemplateProperty = DependencyProperty.Register("ContentTemplate", typeof(DataTemplate), typeof(DockWindowGroup), new FrameworkPropertyMetadata(null));
        ContentTemplateSelectorProperty = DependencyProperty.Register("ContentTemplateSelector", typeof(DataTemplateSelector), typeof(DockWindowGroup), new FrameworkPropertyMetadata(null));
        IsFloatingPropertyKey = DependencyProperty.RegisterReadOnly("IsFloating", typeof(bool), typeof(DockWindowGroup), new FrameworkPropertyMetadata(false));
        IsFloatingProperty = IsFloatingPropertyKey.DependencyProperty;
        TabVisibilityPropertyKey = DependencyProperty.RegisterReadOnly("TabVisibility", typeof(Visibility), typeof(DockWindowGroup), new FrameworkPropertyMetadata(Visibility.Visible, OnTabVisibilityChanged));
        TabVisibilityProperty = TabVisibilityPropertyKey.DependencyProperty;
        CanClosePropertyKey = DependencyProperty.RegisterReadOnly("CanClose", typeof(bool), typeof(DockWindowGroup), new FrameworkPropertyMetadata(false));
        CanCloseProperty = CanClosePropertyKey.DependencyProperty;
        CanAutoHidePropertyKey = DependencyProperty.RegisterReadOnly("CanAutoHide", typeof(bool), typeof(DockWindowGroup), new FrameworkPropertyMetadata(false));
        CanAutoHideProperty = CanAutoHidePropertyKey.DependencyProperty;
        IsAutoHidePropertyKey = DependencyProperty.RegisterReadOnly("IsAutoHide", typeof(bool), typeof(DockWindowGroup), new FrameworkPropertyMetadata(false));
        IsAutoHideProperty = IsAutoHidePropertyKey.DependencyProperty;
        OptionsMenuPropertyKey = DependencyProperty.RegisterReadOnly("OptionsMenu", typeof(Visibility), typeof(DockWindowGroup), new FrameworkPropertyMetadata(Visibility.Visible));
        OptionsMenuProperty = OptionsMenuPropertyKey.DependencyProperty;
        SelectedDockWindowPropertyKey = DependencyProperty.RegisterReadOnly("SelectedDockWindow", typeof(DockWindow), typeof(DockWindowGroup), new FrameworkPropertyMetadata(null));
        SelectedDockWindowProperty = SelectedDockWindowPropertyKey.DependencyProperty;
    }

    public DockWindowGroup()
    {
        m_Id = Guid.NewGuid().ToString();
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (m_GroupCaption != null)
        {
            m_GroupCaption.MouseLeftButtonDown -= GroupCaptionMouseLeftButtonDown;
            m_GroupCaption.MouseMove -= GroupCaptionMouseMove;
            m_GroupCaption.MouseLeave -= GroupCaptionMouseLeave;
        }
        if (m_ButtonOptions != null)
        {
            m_ButtonOptions.PreviewMouseLeftButtonDown -= ButtonOptionsMouseLeftButtonDown;
        }
        m_GroupCaption = GetTemplateChild("PART_GroupCaption") as UIElement;
        if (m_GroupCaption != null)
        {
            m_GroupCaption.MouseLeftButtonDown += GroupCaptionMouseLeftButtonDown;
            m_GroupCaption.MouseMove += GroupCaptionMouseMove;
            m_GroupCaption.MouseLeave += GroupCaptionMouseLeave;
        }
        m_InnerContent = null;
        m_ButtonOptions = GetTemplateChild("OptionsButton") as Button;
        if (m_ButtonOptions != null)
        {
            m_ButtonOptions.PreviewMouseLeftButtonDown += ButtonOptionsMouseLeftButtonDown;
            m_ButtonOptions.PreviewMouseRightButtonUp += ButtonOptionsMouseRightButtonDown;
        }
        m_ContextMenuOptions = GetTemplateChild("OptionsMenu") as ContextMenu;
        if (m_ContextMenuOptions != null)
        {
            m_ContextMenuOptions.Opened += ContextMenuOptionsOpened;
        }
        m_ContextMenuWindowsList = GetTemplateChild("WindowList") as ContextMenu;
        if (m_ContextMenuWindowsList != null)
        {
            m_ContextMenuWindowsList.Opened += ContextMenuWindowListOpened;
        }
        m_TabPanel = GetTemplateChild("PART_TabPanel") as Panel;
        m_TabManager = GetTemplateChild("PART_TabManager") as ITabManager;
        m_InnerContent = GetTemplateChild("InnerContent") as UIElement;
        UpdateAllSelectedContent();
    }

    private void ContextMenuWindowListOpened(object sender, RoutedEventArgs e)
    {
        if (DockSite.GetIsDocument(this))
        {
            LoadOpenDocumentsToMenu(m_ContextMenuWindowsList);
        }
    }

    private void ContextMenuOptionsOpened(object sender, RoutedEventArgs e)
    {
        DockSite dockSite = GetDockSite();
        if (dockSite == null)
        {
            return;
        }
        DockLocalization systemText = dockSite.SystemText;
        foreach (object item in (IEnumerable)m_ContextMenuOptions.Items)
        {
            if (!(item is MenuItem menuItem))
            {
                continue;
            }
            switch (menuItem.Name)
            {
            case "MenuOptionFloating":
                menuItem.Header = systemText.OptionsMenuFloatingText;
                if (SelectedDockWindow != null)
                {
                    menuItem.IsChecked = SelectedDockWindow.IsFloating;
                }
                break;
            case "MenuOptionDockable":
                menuItem.Header = systemText.OptionsMenuDockableText;
                if (SelectedDockWindow != null)
                {
                    menuItem.IsChecked = !SelectedDockWindow.IsFloating && !SelectedDockWindow.IsAutoHide && !DockSite.GetIsDocument(SelectedDockWindow);
                }
                break;
            case "MenuOptionTabbedDoc":
                menuItem.Header = systemText.OptionsMenuTabbedDocumentText;
                if (SelectedDockWindow != null)
                {
                    menuItem.Visibility = (SelectedDockWindow.CanDockAsDocument ? Visibility.Visible : Visibility.Collapsed);
                }
                if (DockSite.GetIsDocument(SelectedDockWindow))
                {
                    menuItem.IsChecked = true;
                }
                break;
            case "MenuOptionAutoHide":
                menuItem.Header = systemText.OptionsMenuAutoHideText;
                if (SelectedDockWindow != null)
                {
                    menuItem.IsChecked = SelectedDockWindow.IsAutoHide;
                }
                if (DockSite.GetIsDocument(this) || !SelectedDockWindow.CanAutoHide)
                {
                    menuItem.IsEnabled = false;
                }
                break;
            case "MenuOptionHide":
                menuItem.Header = systemText.OptionsMenuHideText;
                break;
            }
        }
    }

    private void LoadOpenDocumentsToMenu(ContextMenu parentMenu)
    {
        parentMenu.Items.Clear();
        foreach (object windowItem in WindowItems)
        {
            if (!(windowItem is HeaderedContentControl) || ((HeaderedContentControl)windowItem).Visibility != Visibility.Visible)
            {
                continue;
            }
            DockWindow dockWindow = windowItem as DockWindow;
            HeaderedContentControl headeredContentControl = windowItem as HeaderedContentControl;
            MenuItem menuItem = new MenuItem();
            if (dockWindow != null)
            {
                menuItem.Header = XamlClone(dockWindow.Header);
                menuItem.Icon = XamlClone(dockWindow.Image);
            }
            else
            {
                menuItem.Header = XamlClone(headeredContentControl.Header);
            }
            if (menuItem.Header == null)
            {
                continue;
            }
            parentMenu.Items.Add(menuItem);
            if (dockWindow != null)
            {
                if (dockWindow.IsSelected)
                {
                    menuItem.IsChecked = true;
                }
                menuItem.Command = DockWindow.SelectWindow;
                menuItem.CommandTarget = dockWindow;
            }
        }
    }

    internal static object XamlClone(object source)
    {
        if (source == null)
        {
            return null;
        }
        if (source is string)
        {
            return source.ToString();
        }
        if (source.GetType().IsValueType)
        {
            return source;
        }
        return XamlReader.Load(XmlReader.Create(new StringReader(XamlWriter.Save(source))));
    }

    private void ButtonOptionsMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        ContextMenu contextMenu = (DockSite.GetIsDocument(this) ? m_ContextMenuWindowsList : m_ContextMenuOptions);
        if (SelectedDockWindow != null && SelectedDockWindow.CustomOptionsMenu != null)
        {
            contextMenu = SelectedDockWindow.CustomOptionsMenu;
        }
        if (contextMenu != null)
        {
            e.Handled = true;
            contextMenu.PlacementTarget = m_ButtonOptions;
            contextMenu.Placement = PlacementMode.Bottom;
            contextMenu.IsOpen = true;
        }
    }

    private void GroupCaptionMouseLeave(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && !LayoutHelpers.IsEmpty(m_MouseDownPoint) && !AutoHideGroup)
        {
            m_MouseDownPoint = default;
            DockSite dockSite = GetDockSite();
            if (!dockSite.IsDockingInProgress)
            {
                dockSite.StartDockWindowDrag(this, dragSelectedTabOnly: false, eEventActionSource.Mouse);
            }
        }
    }

    private void GroupCaptionMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && !LayoutHelpers.IsEmpty(m_MouseDownPoint) && !AutoHideGroup)
        {
            Point position = e.GetPosition(this);
            if (Math.Abs(position.X - m_MouseDownPoint.X) >= 4.0 || Math.Abs(position.Y - m_MouseDownPoint.Y) >= 4.0)
            {
                m_MouseDownPoint = default;
                GetDockSite().StartDockWindowDrag(this, dragSelectedTabOnly: false, eEventActionSource.Mouse);
            }
        }
    }

    private void GroupCaptionMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2 && !e.Handled)
        {
            DockSite dockSite = GetDockSite();
            if (dockSite != null)
            {
                dockSite.FloatWindow(this);
            }
            m_MouseDownPoint = default;
        }
        else
        {
            m_MouseDownPoint = e.GetPosition(this);
        }
    }

    internal void UpdateSelectedContent()
    {
        if (SelectedIndex < 0)
        {
            if (!AutoHideGroup)
            {
                SelectedContent = null;
                SelectedDockWindow = null;
            }
        }
        else
        {
            HeaderedContentControl selectedItem = GetSelectedItem();
            if (selectedItem != null)
            {
                SelectedDockWindow = selectedItem as DockWindow;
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
    }

    internal void UpdateSelectedHeader()
    {
        if (SelectedIndex < 0)
        {
            if (!AutoHideGroup)
            {
                SelectedContentHeader = null;
            }
        }
        else
        {
            HeaderedContentControl selectedItem = GetSelectedItem();
            if (selectedItem != null)
            {
                SelectedContentHeader = GetHeaderCopy(selectedItem.Header);
            }
        }
    }

    internal object GetHeaderCopy(object p)
    {
        if (p == null)
        {
            return null;
        }
        if (p is string)
        {
            return p.ToString();
        }
        return XamlReader.Load(XmlReader.Create(new StringReader(XamlWriter.Save(p))));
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
    }

    private void OnGeneratorStatusChanged(object sender, EventArgs e)
    {
        if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
        {
            if (HasItems && SelectedIndex < 0)
            {
                SelectedIndex = 0;
            }
            UpdateAllSelectedContent();
            UpdateTabVisibility();
        }
    }

    internal void UpdateStateProperties()
    {
        bool canClose = false;
        if (SelectedDockWindow != null)
        {
            canClose = SelectedDockWindow.CanClose;
        }
        if (CanClose != canClose)
        {
            CanClose = canClose;
        }
        bool canAutoHide = false;
        if (SelectedDockWindow != null)
        {
            canAutoHide = SelectedDockWindow.CanAutoHide;
        }
        if (CanAutoHide != canAutoHide)
        {
            CanAutoHide = canAutoHide;
        }
        bool isAutoHide = false;
        if (SelectedDockWindow != null)
        {
            isAutoHide = SelectedDockWindow.IsAutoHide;
        }
        if (IsAutoHide != isAutoHide)
        {
            IsAutoHide = isAutoHide;
        }
        Visibility visibility = Visibility.Visible;
        if (SelectedDockWindow != null)
        {
            visibility = (SelectedDockWindow.OptionsMenu ? Visibility.Visible : Visibility.Collapsed);
        }
        if (OptionsMenu != visibility)
        {
            OptionsMenu = visibility;
        }
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        DockSite dockSite;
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
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (object resetItem in (IEnumerable)Items)
            {
                if (resetItem is DockWindow dockWindow)
                {
                    dockWindow.InvokeDockParentChanged();
                }
            }
        }
        if (e.NewItems != null)
        {
            foreach (object newItem in e.NewItems)
            {
                if (newItem is DockWindow dockWindow2)
                {
                    dockWindow2.InvokeDockParentChanged();
                }
            }
        }
        if (e.OldItems != null)
        {
            foreach (object oldItem in e.OldItems)
            {
                if (oldItem is DockWindow dockWindow3)
                {
                    dockWindow3.InvokeDockParentChanged();
                }
            }
        }
        UpdateZOrder();
        UpdateTabVisibility();
        dockSite = GetDockSite();
        if (dockSite != null)
        {
            dockSite.UpdateIsDocument(this);
        }
        base.OnItemsChanged(e);
    }

    public void UpdateTabVisibility()
    {
        if (ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
        {
            return;
        }
        Visibility visibility = Visibility.Visible;
        if (VisibleItemsCount <= 1 && !DockSite.GetIsDocument(this))
        {
            visibility = Visibility.Collapsed;
        }
        if (TabVisibility != visibility)
        {
            TabVisibility = visibility;
        }
    }

    private static void OnTabVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        foreach (object item in (IEnumerable)((DockWindowGroup)d).Items)
        {
            if (item is DockWindow dockWindow)
            {
                dockWindow.InvokeTabVisibilityChangedEvent();
            }
        }
    }

    public void UpdateVisibility()
    {
        if (VisibleItemsCount == 0)
        {
            Visibility = Visibility.Collapsed;
            if (Parent is SplitPanel)
            {
                ((SplitPanel)Parent).UpdateAutoVisibility();
            }
        }
        else if (Visibility != Visibility.Visible)
        {
            Visibility = Visibility.Visible;
            if (Parent is SplitPanel)
            {
                ((SplitPanel)Parent).UpdateAutoVisibility();
            }
        }
    }

    public void SelectDifferentTab()
    {
        if (ItemsTabSelector.SelectedViewIndex > 0)
        {
            SelectPreviousTab(cycle: true);
        }
        else if (ItemsTabSelector.ViewItems.Count > 1)
        {
            SelectNextTab(cycle: true);
        }
        else
        {
            ItemsTabSelector.SelectedViewIndex = -1;
        }
    }

    [MirrorVerified("Release IL")]
    internal bool SelectPreviousTab(bool cycle)
    {
        int index = -1;
        if (ItemsTabSelector.SelectedViewIndex <= 0)
        {
            if (cycle)
            {
                index = GetTabIndex(ItemsTabSelector.ViewItems.Count, -1);
            }
            else
            {
                return false;
            }
        }
        else
        {
            index = GetTabIndex(ItemsTabSelector.SelectedViewIndex, -1);
            if ((index < 0) & cycle)
            {
                index = GetTabIndex(ItemsTabSelector.ViewItems.Count, -1);
            }
        }

        if (index < 0)
        {
            return false;
        }

        ItemsTabSelector.SelectedViewIndex = index;
        return true;
    }

    [MirrorVerified("Release IL")]
    internal bool SelectNextTab(bool cycle)
    {
        int index = -1;
        if (ItemsTabSelector.SelectedViewIndex >= ItemsTabSelector.ViewItems.Count - 1)
        {
            if (cycle)
            {
                index = GetTabIndex(-1, 1);
            }
            else
            {
                return false;
            }
        }
        else
        {
            index = GetTabIndex(ItemsTabSelector.SelectedViewIndex, 1);
            if ((index < 0) & cycle)
            {
                index = GetTabIndex(-1, 1);
            }
        }

        if (index < 0)
        {
            return false;
        }

        ItemsTabSelector.SelectedViewIndex = index;
        return true;
    }

    private int GetTabIndex(int start, int direction)
    {
        int index = start;
        int limit = ItemsTabSelector.ViewItems.Count - 1;
        int step = 1;
        if (direction < 0)
        {
            limit = 0;
            step = -1;
            if (start <= 0)
            {
                return -1;
            }
        }
        else if (start >= limit)
        {
            return -1;
        }
        while (limit != index)
        {
            index += step;
            UIElement uIElement = ItemsTabSelector.ViewItems[index];
            if (uIElement != null && uIElement.Visibility == Visibility.Visible)
            {
                return index;
            }
        }
        return -1;
    }

    private void UpdateZOrder()
    {
        int num = Items.Count - 1;
        bool flag = true;
        for (int i = 0; i <= num; i++)
        {
            if (Items[i] is UIElement uIElement)
            {
                if (i == SelectedIndex)
                {
                    Panel.SetZIndex(uIElement, 10000);
                }
                else
                {
                    Panel.SetZIndex(uIElement, num - i);
                }
                if (flag && uIElement.Visibility == Visibility.Visible)
                {
                    Panel.SetZIndex(uIElement, 9999);
                    flag = false;
                }
            }
        }
    }

    internal void SelectFirstTab()
    {
        if (SelectedIndex == -1)
        {
            SelectNextTab(cycle: false);
        }
    }

    public void MoveCurrentTabToIndex(int index)
    {
        m_TabManager?.MoveCurrentTabToIndex(index);
    }

    public int GetTabIndexForWindow(DockWindow wnd)
    {
        return m_TabManager?.GetTabIndexForWindow(wnd) ?? Items.IndexOf(wnd);
    }
}
