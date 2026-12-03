#nullable disable
using System;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class PaneItem
{
    [MirrorVerified("Release IL")]
    private bool _MouseLeftButtonDown;

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        _MouseLeftButtonDown = true;
        base.CaptureMouse();
        base.OnMouseLeftButtonDown(e);
    }

    [MirrorVerified("Release IL")]
    protected virtual void OnSelected(RoutedEventArgs e) => RaiseSelectedEvents(true, e);

    [MirrorVerified("Release IL")]
    protected virtual void OnUnselected(RoutedEventArgs e) => RaiseSelectedEvents(false, e);

    [MirrorVerified("Release IL")]
    private void RaiseSelectedEvents(bool newValue, RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private static void VisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PaneItem)d).VisibilityChanged();

    [MirrorVerified("Release IL")]
    private static void ImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PaneItem)d).ImageSourceChanged();

    [MirrorVerified("Release IL")]
    private static void ImageSmallSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PaneItem)d).ImageSmallSourceChanged();

    [MirrorVerified("Release IL")]
    private void ImageSmallSourceChanged() => ImageSmall = LoadImage(ImageSmallSource);

    [MirrorVerified("Release IL")]
    private static void SmallStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PaneItem)d).SmallStateChanged();

    [MirrorVerified("Release IL")]
    private void SmallStateChanged() => UpdateToolTip();

    [MirrorVerified("Release IL")]
    private static void PaneExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PaneItem)d).PaneExpandedChanged();

    [MirrorVerified("Release IL")]
    private void PaneExpandedChanged() => UpdateToolTip();

    [MirrorVerified("Release IL")]
    public PaneItem() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsSelectedProperty;

    [MirrorVerified("Release IL")]
    public bool IsSelected { get => (bool)base.GetValue(IsSelectedProperty); set => base.SetValue(IsSelectedProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageProperty;

    [MirrorVerified("Release IL")]
    public object Image { get => base.GetValue(ImageProperty); set => base.SetValue(ImageProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageSourceProperty;

    [MirrorVerified("Release IL")]
    public string ImageSource { get => (string)base.GetValue(ImageSourceProperty); set => base.SetValue(ImageSourceProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageSmallProperty;

    [MirrorVerified("Release IL")]
    public object ImageSmall { get => base.GetValue(ImageSmallProperty); set => base.SetValue(ImageSmallProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageSmallSourceProperty;

    [MirrorVerified("Release IL")]
    public string ImageSmallSource { get => (string)base.GetValue(ImageSmallSourceProperty); set => base.SetValue(ImageSmallSourceProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TitleProperty;

    [MirrorVerified("Release IL")]
    public string Title { get => (string)base.GetValue(TitleProperty); set => base.SetValue(TitleProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SmallStateProperty;

    [MirrorVerified("Release IL")]
    public bool SmallState { get => (bool)base.GetValue(SmallStateProperty); set => base.SetValue(SmallStateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PaneExpandedProperty;

    [MirrorVerified("Release IL")]
    public bool PaneExpanded { get => (bool)base.GetValue(PaneExpandedProperty); set => base.SetValue(PaneExpandedProperty, value); }

    private bool _ToolTipSet;

    static PaneItem()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PaneItem), new FrameworkPropertyMetadata(typeof(PaneItem)));
        UIElement.VisibilityProperty.OverrideMetadata(typeof(PaneItem), new FrameworkPropertyMetadata(VisibilityChanged));
        IsSelectedProperty = Selector.IsSelectedProperty.AddOwner(typeof(PaneItem), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal, OnIsSelectedChanged));
        ImageProperty = DependencyProperty.Register("Image", typeof(object), typeof(PaneItem), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));
        ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(string), typeof(PaneItem), new FrameworkPropertyMetadata(null, ImageSourceChanged));
        ImageSmallProperty = DependencyProperty.Register("ImageSmall", typeof(object), typeof(PaneItem), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));
        ImageSmallSourceProperty = DependencyProperty.Register("ImageSmallSource", typeof(string), typeof(PaneItem), new FrameworkPropertyMetadata(null, ImageSmallSourceChanged));
        TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(PaneItem), new FrameworkPropertyMetadata(null));
        SmallStateProperty = DependencyProperty.Register("SmallState", typeof(bool), typeof(PaneItem), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsParentArrange, SmallStateChanged));
        PaneExpandedProperty = DependencyProperty.Register("PaneExpanded", typeof(bool), typeof(PaneItem), new FrameworkPropertyMetadata(true, PaneExpandedChanged));
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad initializes the Rect local with newobj plus stloc; Roslyn emits an in-place ctor call for every local assignment form tried")]
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        PaneItem paneItem = d as PaneItem;
        if ((bool)e.NewValue)
        {
            paneItem.OnSelected(new RoutedEventArgs(Selector.SelectedEvent, paneItem));
        }
        else
        {
            paneItem.OnUnselected(new RoutedEventArgs(Selector.UnselectedEvent, paneItem));
        }
    }

    private void VisibilityChanged()
    {
        NavigationPane navigationPane = Parent as NavigationPane;
        if (navigationPane != null)
        {
            navigationPane.UpdateItemsState();
        }
        navigationPane.ItemVisibilityChanged(this);
    }

    private void ImageSourceChanged()
    {
        Image = LoadImage(ImageSource);
        if (ImageSmall == null && Image != null)
        {
            ImageSmall = LoadImage(ImageSource);
            if (ImageSmall is Image)
            {
                Image image = (Image)ImageSmall;
                image.Stretch = Stretch.Fill;
                image.Width = 16.0;
                image.Height = 16.0;
            }
        }
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad keeps the dead image=null store and a different try-local layout; Roslyn drops the store and reorders slots")]
    private Image LoadImage(string imageSource) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        if (IsInitialized && Parent is NavigationPane)
        {
            ((NavigationPane)Parent).UpdateSelectedContent();
        }
        base.OnContentChanged(oldContent, newContent);
    }

    protected override void OnHeaderChanged(object oldHeader, object newHeader)
    {
        if (IsInitialized && Parent is NavigationPane)
        {
            ((NavigationPane)Parent).UpdateSelectedHeader();
        }
        base.OnHeaderChanged(oldHeader, newHeader);
    }

    public bool FocusContent()
    {
        if (!IsKeyboardFocusWithin && Content is UIElement)
        {
            UpdateLayout();
            ((UIElement)Content).MoveFocus(new TraversalRequest((FocusNavigationDirection)2));
        }
        return true;
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (!e.Handled && e.NewFocus == this && !IsSelected)
        {
            IsSelected = true;
        }
    }

    private void UpdateToolTip()
    {
        if ((SmallState || !PaneExpanded) && ToolTip == null && Header is string)
        {
            ToolTip = Header.ToString();
            _ToolTipSet = true;
        }
        else if (_ToolTipSet)
        {
            ToolTip = null;
        }
    }
}
