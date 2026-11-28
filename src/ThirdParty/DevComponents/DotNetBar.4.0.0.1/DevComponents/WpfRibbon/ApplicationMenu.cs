#nullable disable
using System.Windows.Threading;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using System.Collections.Specialized;
using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ApplicationMenu
{
    [MirrorVerified("Release IL")]
    protected override void ClearChildMouseHighlight()
    {
        base.ClearChildMouseHighlight();
        ClearChildMouseHighlight(AppItems);
        ClearChildMouseHighlight(MruItems);
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty MruItemsProperty;

    [MirrorVerified("Release IL")]
    public ObservableCollection<object> MruItems => (ObservableCollection<object>)base.GetValue(MruItemsProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AppItemsProperty;

    [MirrorVerified("Release IL")]
    public ObservableCollection<object> AppItems => (ObservableCollection<object>)base.GetValue(AppItemsProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HasAppItemsProperty;

    [MirrorVerified("Release IL")]
    public bool HasAppItems => (bool)base.GetValue(HasAppItemsProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HasMruItemsProperty;

    [MirrorVerified("Release IL")]
    public bool HasMruItems => (bool)base.GetValue(HasMruItemsProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty MruItemTemplateProperty;

    [MirrorVerified("Release IL")]
    public DataTemplate MruItemTemplate { get => (DataTemplate)base.GetValue(MruItemTemplateProperty); set => base.SetValue(MruItemTemplateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AppItemTemplateProperty;

    [MirrorVerified("Release IL")]
    public DataTemplate AppItemTemplate { get => (DataTemplate)base.GetValue(AppItemTemplateProperty); set => base.SetValue(AppItemTemplateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty MruItemTemplateSelectorProperty;

    [MirrorVerified("Release IL")]
    public DataTemplateSelector MruItemTemplateSelector { get => (DataTemplateSelector)base.GetValue(MruItemTemplateSelectorProperty); set => base.SetValue(MruItemTemplateSelectorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AppItemTemplateSelectorProperty;

    [MirrorVerified("Release IL")]
    public DataTemplateSelector AppItemTemplateSelector { get => (DataTemplateSelector)base.GetValue(AppItemTemplateSelectorProperty); set => base.SetValue(AppItemTemplateSelectorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty DoubleClickCloseProperty;

    [MirrorVerified("Release IL")]
    public bool DoubleClickClose { get => (bool)base.GetValue(DoubleClickCloseProperty); set => base.SetValue(DoubleClickCloseProperty, value); }

    private static readonly DependencyPropertyKey MruItemsPropertyKey;

    private static readonly DependencyPropertyKey AppItemsPropertyKey;

    private static readonly DependencyPropertyKey HasMruItemsPropertyKey;

    private static readonly DependencyPropertyKey HasAppItemsPropertyKey;

    static ApplicationMenu()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ApplicationMenu), new FrameworkPropertyMetadata(typeof(ApplicationMenu)));
        FrameworkElement.FocusVisualStyleProperty.OverrideMetadata(typeof(ApplicationMenu), new FrameworkPropertyMetadata(null));
        MruItemsPropertyKey = DependencyProperty.RegisterReadOnly("MruItems", typeof(ObservableCollection<object>), typeof(ApplicationMenu), new PropertyMetadata(new ObservableCollection<object>()));
        MruItemsProperty = MruItemsPropertyKey.DependencyProperty;
        HasMruItemsPropertyKey = DependencyProperty.RegisterReadOnly("HasMruItems", typeof(bool), typeof(ApplicationMenu), new PropertyMetadata(false));
        HasMruItemsProperty = HasMruItemsPropertyKey.DependencyProperty;
        AppItemsPropertyKey = DependencyProperty.RegisterReadOnly("AppItems", typeof(ObservableCollection<object>), typeof(ApplicationMenu), new PropertyMetadata(new ObservableCollection<object>()));
        AppItemsProperty = AppItemsPropertyKey.DependencyProperty;
        HasAppItemsPropertyKey = DependencyProperty.RegisterReadOnly("HasAppItems", typeof(bool), typeof(ApplicationMenu), new PropertyMetadata(false));
        HasAppItemsProperty = HasAppItemsPropertyKey.DependencyProperty;
        MruItemTemplateProperty = DependencyProperty.Register("MruItemTemplate", typeof(DataTemplate), typeof(ApplicationMenu), new FrameworkPropertyMetadata(null));
        MruItemTemplateSelectorProperty = DependencyProperty.Register("MruItemTemplateSelector", typeof(DataTemplateSelector), typeof(ApplicationMenu), new FrameworkPropertyMetadata(null));
        AppItemTemplateProperty = DependencyProperty.Register("AppItemTemplate", typeof(DataTemplate), typeof(ApplicationMenu), new FrameworkPropertyMetadata(null));
        AppItemTemplateSelectorProperty = DependencyProperty.Register("AppItemTemplateSelector", typeof(DataTemplateSelector), typeof(ApplicationMenu), new FrameworkPropertyMetadata(null));
        DoubleClickCloseProperty = DependencyProperty.Register("DoubleClickClose", typeof(bool), typeof(ApplicationMenu), new FrameworkPropertyMetadata(true));
    }

    public ApplicationMenu()
    {
        ObservableCollection<object> items = new ObservableCollection<object>();
        items.CollectionChanged += MruItemsCollectionChanged;
        base.SetValue(MruItemsPropertyKey, items);
        items = new ObservableCollection<object>();
        items.CollectionChanged += AppItemsCollectionChanged;
        base.SetValue(AppItemsPropertyKey, items);
    }

    private void AppItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Reset)
        {
            if (AppItems.Count == 0 && HasAppItems)
            {
                base.SetValue(HasAppItemsPropertyKey, false);
            }
            else if (AppItems.Count > 0 && !HasAppItems)
            {
                base.SetValue(HasAppItemsPropertyKey, true);
            }
        }
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            SetRole(AppItems, eElementRole.AppMenuApplicationCommand);
            foreach (object item in AppItems)
            {
                AddLogicalChild(item);
            }
        }
        else
        {
            if (e.OldItems != null)
            {
                SetRole(e.OldItems, eElementRole.Default);
                foreach (object oldItem in e.OldItems)
                {
                    RemoveLogicalChild(oldItem);
                }
            }
            if (e.NewItems != null)
            {
                SetRole(e.NewItems, eElementRole.AppMenuApplicationCommand);
                foreach (object newItem in e.NewItems)
                {
                    AddLogicalChild(newItem);
                }
            }
        }
    }

    private void MruItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Reset)
        {
            if (MruItems.Count == 0 && HasMruItems)
            {
                base.SetValue(HasMruItemsPropertyKey, false);
            }
            else if (MruItems.Count > 0 && !HasMruItems)
            {
                base.SetValue(HasMruItemsPropertyKey, true);
            }
        }
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            SetRole(MruItems, eElementRole.AppMenuMruItem);
            foreach (object item in MruItems)
            {
                AddLogicalChild(item);
            }
        }
        else
        {
            if (e.OldItems != null)
            {
                SetRole(e.OldItems, eElementRole.Default);
                foreach (object oldItem in e.OldItems)
                {
                    RemoveLogicalChild(oldItem);
                }
            }
            if (e.NewItems != null)
            {
                SetRole(e.NewItems, eElementRole.AppMenuMruItem);
                foreach (object newItem in e.NewItems)
                {
                    AddLogicalChild(newItem);
                }
            }
        }
    }

    private void SetRole(IList col, eElementRole role)
    {
        foreach (object item in col)
        {
            if (item is FrameworkElement element)
            {
                Ribbon.SetElementRole(element, role);
            }
        }
    }

    protected override void OnPopupOpened(RoutedEventArgs e)
    {
        base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new DispatcherOperationCallback(ShowCuesAfterRender), null);
        base.OnPopupOpened(e);
    }

    private object ShowCuesAfterRender(object arg)
    {
        Popup popup = Popup;
        if (popup != null)
        {
            Ribbon.ShowKeyboardCues(popup, value: true);
        }
        return null;
    }

    protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
    {
        if (DoubleClickClose && e.ChangedButton == MouseButton.Left)
        {
            Point position = e.GetPosition(this);
            Rect bounds = new Rect(RenderSize);
            if (bounds.Contains(position))
            {
                Window window = Window.GetWindow(this);
                if (window != null)
                {
                    window.Close();
                }
            }
        }
        base.OnMouseDoubleClick(e);
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        ButtonDropDown openButton = GetOpenButton();
        if (openButton != null)
        {
            if (!new Rect(openButton.Popup.RenderSize).Contains(e.GetPosition(openButton.Popup)))
            {
                openButton.IsPopupOpen = false;
            }
        }
    }

    private ButtonDropDown GetOpenButton()
    {
        foreach (object item in (IEnumerable)Items)
        {
            if (item is ButtonDropDown button && button.IsPopupOpen)
            {
                return button;
            }
        }
        return null;
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            SetRole(Items, eElementRole.AppMenuDocumentCommand);
        }
        else
        {
            if (e.NewItems != null)
            {
                SetRole(e.NewItems, eElementRole.AppMenuDocumentCommand);
            }
            if (e.OldItems != null)
            {
                SetRole(e.OldItems, eElementRole.Default);
            }
        }
        base.OnItemsChanged(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled)
        {
            return;
        }
        Key key = e.Key;
        bool handled = false;
        if (FlowDirection == FlowDirection.RightToLeft)
        {
            if (key == Key.Right)
            {
                key = Key.Left;
            }
            else if (key == Key.Left)
            {
                key = Key.Right;
            }
        }
        if (key == Key.Left || key == Key.Right)
        {
            if (IsPopupOpen && HighlightedChild == null)
            {
                ((UIElement)Items[0]).Focus();
                handled = true;
            }
            if (!handled && HighlightedChild != null)
            {
                ButtonDropDown highlightedChild = HighlightedChild;
                if (Items.Contains(highlightedChild))
                {
                    if (MruItems.Count > 0)
                    {
                        FocusFirstItem(MruItems);
                        handled = true;
                    }
                }
                else if (MruItems.Contains(highlightedChild) && Items.Count > 0)
                {
                    FocusFirstItem(Items);
                    handled = true;
                }
            }
        }
        if (handled)
        {
            e.Handled = true;
        }
    }

    private void FocusFirstItem(IEnumerable en)
    {
        foreach (object item in en)
        {
            if (item is ButtonDropDown button && button.Visibility == Visibility.Visible)
            {
                button.Focus();
                break;
            }
        }
    }
}
