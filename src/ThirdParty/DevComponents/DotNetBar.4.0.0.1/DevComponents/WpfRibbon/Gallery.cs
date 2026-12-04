#nullable disable
using System;
using System.Collections;
using System.ComponentModel;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class Gallery
{
    [MirrorVerified("Release IL")]
    private void MenuItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e) => UpdateMenuItems();

    [MirrorVerified("Release IL")]
    private static void OnCategoryChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) { }

    [MirrorVerified("Release IL")]
    private bool _ImmediateLivePreview;

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        _ImmediateLivePreview = false;
        base.OnMouseLeave(e);
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty MenuItemsProperty;

    [MirrorVerified("Release IL")]
    public ObservableCollection<UIElement> MenuItems => (ObservableCollection<UIElement>)base.GetValue(MenuItemsProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsCollapsibleProperty;

    [MirrorVerified("Release IL")]
    public bool IsCollapsible { get => (bool)base.GetValue(IsCollapsibleProperty); set => base.SetValue(IsCollapsibleProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsResizeEnabledProperty;

    [MirrorVerified("Release IL")]
    public bool IsResizeEnabled { get => (bool)base.GetValue(IsResizeEnabledProperty); set => base.SetValue(IsResizeEnabledProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsCollapsedProperty;

    [MirrorVerified("Release IL")]
    public bool IsCollapsed { get => (bool)base.GetValue(IsCollapsedProperty); set => base.SetValue(IsCollapsedProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty MenuItemsVisibilityProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey MenuItemsVisibilityPropertyKey;

    [MirrorVerified("Release IL")]
    public Visibility MenuItemsVisibility { get => (Visibility)base.GetValue(MenuItemsVisibilityProperty); internal set => base.SetValue(MenuItemsVisibilityPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SuggestedContainerWidthProperty;

    [MirrorVerified("Release IL")]
    public double SuggestedContainerWidth { get => (double)base.GetValue(SuggestedContainerWidthProperty); set => base.SetValue(SuggestedContainerWidthProperty, value); }

    [MirrorVerified("Release IL")]
    private Panel m_ItemsPanel;

    [MirrorVerified("Release IL")]
    internal Panel InternalItemsPanel => m_ItemsPanel;

    [MirrorVerified("Release IL")]
    private GalleryScrollViewer m_Panel;

    [MirrorVerified("Release IL")]
    public GalleryScrollViewer GalleryScrollViewer => m_Panel;

    [MirrorVerified("Release IL")]
    internal bool ImmediateLivePreview { get => _ImmediateLivePreview; set => _ImmediateLivePreview = value; }

    public static readonly RoutedCommand DropDownGalleryCommand;

    private static readonly DependencyPropertyKey MenuItemsPropertyKey;

    public static readonly DependencyProperty CategoryProperty;

    private const string PartGalleryViewPanelName = "GalleryView";

    private const string PartItemsPanelName = "PART_ItemsPanel";

    private const string PartMenuItemsPanelName = "PART_MenuItemsPanel";

    private const string PartPopupContainerPanel = "PopupContainerPanel";

    private const string PartResizeThumbName = "GalleryPopupResizeThumb";

    private const string PartPopupScrollViewer = "PopupScrollViewer";

    private Panel m_MenuItemsPanel;

    private Panel m_PopupGalleryPanel;

    private Thumb m_ResizeThumb;

    private Size m_MinPopupPanelSize;

    private Size m_StartingPopupPanelSize;

    private ScrollViewer m_PopupScrollViewer;

    private double m_OldHeight = double.NaN;

    internal double PanelWidth
    {
        get
        {
            if (m_Panel != null)
            {
                Size desiredSize = m_Panel.DesiredSize;
                return desiredSize.Width;
            }
            return 0.0;
        }
    }

    static Gallery()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Gallery), new FrameworkPropertyMetadata(typeof(Gallery)));
        FrameworkElement.FocusVisualStyleProperty.OverrideMetadata(typeof(Gallery), new FrameworkPropertyMetadata(null));
        DropDownGalleryCommand = new RoutedCommand("DropDownGallery", typeof(GalleryScrollViewer));
        CommandManager.RegisterClassCommandBinding(typeof(Gallery), new CommandBinding(DropDownGalleryCommand, OnDropDownGalleryCommand, OnQueryDropDownGalleryCommand));
        IsCollapsibleProperty = DependencyProperty.Register("IsCollapsible", typeof(bool), typeof(Gallery), new FrameworkPropertyMetadata(true));
        SuggestedContainerWidthProperty = DependencyProperty.Register("SuggestedContainerWidth", typeof(double), typeof(Gallery), new FrameworkPropertyMetadata(200.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsParentMeasure));
        IsCollapsedProperty = DependencyProperty.Register("IsCollapsed", typeof(bool), typeof(Gallery), new FrameworkPropertyMetadata(false, OnIsCollapsedChanged));
        MenuItemsPropertyKey = DependencyProperty.RegisterReadOnly("MenuItems", typeof(ObservableCollection<UIElement>), typeof(Gallery), new FrameworkPropertyMetadata(null));
        MenuItemsProperty = MenuItemsPropertyKey.DependencyProperty;
        MenuItemsVisibilityPropertyKey = DependencyProperty.RegisterReadOnly("MenuItemsVisibility", typeof(Visibility), typeof(Gallery), new FrameworkPropertyMetadata(Visibility.Collapsed));
        MenuItemsVisibilityProperty = MenuItemsVisibilityPropertyKey.DependencyProperty;
        CategoryProperty = DependencyProperty.RegisterAttached("Category", typeof(string), typeof(Gallery), new PropertyMetadata((object)"", OnCategoryChanged));
        IsResizeEnabledProperty = DependencyProperty.Register("IsResizeEnabled", typeof(bool), typeof(Gallery), new FrameworkPropertyMetadata(true));
    }

    public Gallery()
    {
        SetValue(MenuItemsPropertyKey, new ObservableCollection<UIElement>());
        MenuItems.CollectionChanged += MenuItemsCollectionChanged;
    }

    public override void OnApplyTemplate()
    {
        if (m_MenuItemsPanel != null)
        {
            m_MenuItemsPanel.Children.Clear();
        }
        if (m_ResizeThumb != null)
        {
            m_ResizeThumb.DragDelta -= ResizeThumbDragDelta;
            m_ResizeThumb.DragStarted -= ResizeThumbDragStarted;
        }
        m_Panel = GetTemplateChild("GalleryView") as GalleryScrollViewer;
        m_ItemsPanel = GetTemplateChild("PART_ItemsPanel") as Panel;
        m_MenuItemsPanel = GetTemplateChild("PART_MenuItemsPanel") as Panel;
        m_PopupGalleryPanel = GetTemplateChild("PopupContainerPanel") as Panel;
        m_ResizeThumb = GetTemplateChild("GalleryPopupResizeThumb") as Thumb;
        m_PopupScrollViewer = GetTemplateChild("PopupScrollViewer") as ScrollViewer;
        if (m_ResizeThumb != null)
        {
            m_ResizeThumb.DragDelta += ResizeThumbDragDelta;
            m_ResizeThumb.DragStarted += ResizeThumbDragStarted;
        }
        UpdateMenuItems();
        base.OnApplyTemplate();
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        if (e.NewFocus == this && !IsCollapsed)
        {
            FocusHelpers.FocusFirstChild(this);
        }
        base.OnGotKeyboardFocus(e);
    }

    private void ResizeThumbDragStarted(object sender, DragStartedEventArgs e)
    {
        if (m_PopupGalleryPanel == null)
        {
            return;
        }
        m_StartingPopupPanelSize = new Size(Math.Ceiling(m_PopupScrollViewer.RenderSize.Width), Math.Ceiling(m_PopupScrollViewer.RenderSize.Height));
    }

    private void ResizeThumbDragDelta(object sender, DragDeltaEventArgs e)
    {
        if (m_PopupGalleryPanel == null)
        {
            return;
        }
        _ = m_PopupGalleryPanel;
        if (m_MinPopupPanelSize.Width == 0.0)
        {
            m_MinPopupPanelSize.Width = m_PopupScrollViewer.ActualWidth;
        }
        double width = Math.Ceiling(Math.Max(m_MinPopupPanelSize.Width, m_StartingPopupPanelSize.Width + e.HorizontalChange));
        double height = Math.Ceiling(Math.Max(m_MinPopupPanelSize.Height, m_PopupScrollViewer.ActualHeight + e.VerticalChange));
        if (m_PopupScrollViewer.Width != width || m_PopupScrollViewer.Height != height)
        {
            foreach (UIElement child in m_PopupGalleryPanel.Children)
            {
                if (child is GalleryWrapPanel galleryWrapPanel)
                {
                    galleryWrapPanel.Width = double.NaN;
                }
            }
            m_PopupScrollViewer.Width = width;
            m_PopupScrollViewer.Height = height;
            Popup.UpdateLayout();
        }
    }

    private void UpdateMenuItems()
    {
        if (MenuItems.Count == 0)
        {
            MenuItemsVisibility = Visibility.Collapsed;
        }
        else
        {
            MenuItemsVisibility = Visibility.Visible;
        }
        if (m_MenuItemsPanel == null)
        {
            return;
        }
        m_MenuItemsPanel.Children.Clear();
        foreach (UIElement menuItem in MenuItems)
        {
            m_MenuItemsPanel.Children.Add(menuItem);
        }
        m_MenuItemsPanel.InvalidateMeasure();
    }

    private static void OnQueryDropDownGalleryCommand(object target, CanExecuteRoutedEventArgs args)
    {
        bool canExecute = false;
        Gallery gallery = (Gallery)target;
        if (gallery.Popup != null)
        {
            canExecute = true;
        }
        if (gallery.Items.Count == 0)
        {
            canExecute = false;
        }
        args.CanExecute = canExecute;
    }

    protected override void HandleMouseDown(MouseButtonEventArgs e)
    {
        if (IsCollapsed)
        {
            base.HandleMouseDown(e);
        }
    }

    private static void OnDropDownGalleryCommand(object target, ExecutedRoutedEventArgs args)
    {
        if (args.Command == DropDownGalleryCommand)
        {
            ((Gallery)target).IsPopupOpen = true;
            args.Handled = true;
        }
    }

    protected override void OnPopupOpened(RoutedEventArgs e)
    {
        m_MinPopupPanelSize = default;
        m_StartingPopupPanelSize = default;
        if (m_ItemsPanel != null)
        {
            m_ItemsPanel.Width = m_ItemsPanel.ActualWidth;
            m_ItemsPanel.IsItemsHost = false;
        }
        if (m_PopupGalleryPanel != null)
        {
            GeneratePopupGalleryItems(m_PopupGalleryPanel);
        }
        if (m_ResizeThumb != null)
        {
            if (FlowDirection == FlowDirection.LeftToRight)
            {
                m_ResizeThumb.Cursor = Cursors.SizeNWSE;
            }
            else
            {
                m_ResizeThumb.Cursor = Cursors.SizeNESW;
            }
        }
        if (Popup != null && !IsCollapsed)
        {
            Popup.VerticalOffset = -ActualHeight;
        }
        base.OnPopupOpened(e);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad's first loop calls ArrayList.Add before GenerateNext (calls differ at #10), and the second loop's pattern cast is castclass ContentPresenter where Roslyn emits isinst UIElement")]
    private void GeneratePopupGalleryItems(Panel p) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected virtual Label CreateCategoryLabel(string cat)
    {
        Label label = new Label();
        if (cat == "" || cat == null)
        {
            cat = "No Category";
        }
        label.Content = cat;
        ((DependencyObject)label).SetValue(Control.BackgroundProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), RibbonColors.GalleryCategoryBackground)).ProvideValue(null));
        ((DependencyObject)label).SetValue(Control.ForegroundProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), RibbonColors.GalleryCategoryForeground)).ProvideValue(null));
        label.FontWeight = FontWeights.Bold;
        label.Margin = default;
        label.Padding = new Thickness(6.0, 1.0, 1.0, 1.0);
        return label;
    }

    protected virtual Separator CreateSeparator()
    {
        return new Separator
        {
            Padding = default,
            Margin = default
        };
    }

    protected override void OnPopupClosed(RoutedEventArgs e)
    {
        if (m_PopupGalleryPanel != null)
        {
            foreach (UIElement child in m_PopupGalleryPanel.Children)
            {
                if (child is WrapPanel)
                {
                    (child as WrapPanel).Children.Clear();
                }
            }
            m_PopupGalleryPanel.Children.Clear();
            m_PopupScrollViewer.Width = double.NaN;
            m_PopupScrollViewer.Height = double.NaN;
        }
        base.OnPopupClosed(e);
        if (m_ItemsPanel != null)
        {
            m_ItemsPanel.Width = double.NaN;
            m_ItemsPanel.IsItemsHost = true;
            _ = m_ItemsPanel.Children.Count;
        }
    }

    internal double GetMinContainerWidth()
    {
        if (Items.Count > 0)
        {
            foreach (object item in (IEnumerable)Items)
            {
                UIElement uIElement = item as UIElement;
                if (uIElement != null && uIElement.Visibility == Visibility.Visible)
                {
                    return uIElement.DesiredSize.Width * 2.0;
                }
            }
        }
        return 36.0;
    }

    [AttachedPropertyBrowsableForChildren]
    public static string GetCategory(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (string)((DependencyObject)element).GetValue(CategoryProperty);
    }

    public static void SetCategory(UIElement element, string category)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        ((DependencyObject)element).SetValue(CategoryProperty, category);
    }

    private static void OnIsCollapsedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Gallery gallery)
        {
            gallery.OnIsCollapsedChanged();
        }
    }

    private void OnIsCollapsedChanged()
    {
        if (IsCollapsed)
        {
            m_OldHeight = Height;
            Height = double.NaN;
        }
        else if (m_OldHeight != Height)
        {
            Height = m_OldHeight;
        }
    }
}
