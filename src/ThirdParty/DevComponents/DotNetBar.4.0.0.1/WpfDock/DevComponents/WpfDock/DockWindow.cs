#nullable disable
using System;
using System.ComponentModel;
using System.Security;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockWindow
{
    [MirrorVerified("Release IL")]
    private Decorator m_TabBorder;

    [MirrorVerified("Release IL")]
    public override void OnApplyTemplate()
    {
        m_TabBorder = base.GetTemplateChild("TabBorder") as Decorator;
        base.OnApplyTemplate();
    }

    [MirrorVerified("Release IL")]
    public static readonly RoutedEvent TabVisibilityChangedEvent;

    [MirrorVerified("Release IL")]
    internal void InvokeTabVisibilityChangedEvent() => OnTabVisibilityChanged(new RoutedEventArgs(TabVisibilityChangedEvent));

    [MirrorVerified("Release IL")]
    protected virtual void OnTabVisibilityChanged(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private void StartTimer(DispatcherTimer timer)
    {
        timer.Interval = TimeSpan.FromMilliseconds(SystemParameters.MenuShowDelay * 2.5);
        timer.Start();
    }

    [MirrorVerified("Release IL")]
    private static void IsAutoHideChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((DockWindow)d).IsAutoHideChanged();

    [MirrorVerified("Release IL")]
    protected virtual void OnAutoHideChanged(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnActivated(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnDeactivated(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private static void OnAutoHideOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((DockWindow)d).OnAutoHideOpenChanged();

    [MirrorVerified("Release IL")]
    protected virtual void OnAutoHideOpenChanged(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private static void UpdateParentGroupState(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((DockWindow)d).UpdateParentGroupState();

    [MirrorVerified("Release IL")]
    public DockSite GetDockSite() => DockSite.GetDockSite(this);

    [MirrorVerified("Release IL")]
    protected virtual void OnUnselected(RoutedEventArgs e) => RaiseSelectedEvents(false, e);

    [MirrorVerified("Release IL")]
    private void RaiseSelectedEvents(bool newValue, RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private static void ImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((DockWindow)d).ImageSourceChanged();

    [MirrorVerified("Release IL")]
    public bool Close() => Close(eEventActionSource.Code);

    [MirrorVerified("Release IL")]
    protected virtual void OnClosed(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnClosing(CancelSourceRoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    internal void InvokeDockParentChanged() => OnDockParentChanged(new EventArgs());

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TabToolTipProperty;

    [MirrorVerified("Release IL")]
    public object TabToolTip { get => base.GetValue(TabToolTipProperty); set => base.SetValue(TabToolTipProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsSelectedProperty;

    [MirrorVerified("Release IL")]
    public bool IsSelected { get => (bool)base.GetValue(IsSelectedProperty); set => base.SetValue(IsSelectedProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanAutoHideProperty;

    [MirrorVerified("Release IL")]
    public bool CanAutoHide { get => (bool)base.GetValue(CanAutoHideProperty); set => base.SetValue(CanAutoHideProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanCloseProperty;

    [MirrorVerified("Release IL")]
    public bool CanClose { get => (bool)base.GetValue(CanCloseProperty); set => base.SetValue(CanCloseProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanDockAsDocumentProperty;

    [MirrorVerified("Release IL")]
    public bool CanDockAsDocument { get => (bool)base.GetValue(CanDockAsDocumentProperty); set => base.SetValue(CanDockAsDocumentProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanDockBottomProperty;

    [MirrorVerified("Release IL")]
    public bool CanDockBottom { get => (bool)base.GetValue(CanDockBottomProperty); set => base.SetValue(CanDockBottomProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanDockLeftProperty;

    [MirrorVerified("Release IL")]
    public bool CanDockLeft { get => (bool)base.GetValue(CanDockLeftProperty); set => base.SetValue(CanDockLeftProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanDockRightProperty;

    [MirrorVerified("Release IL")]
    public bool CanDockRight { get => (bool)base.GetValue(CanDockRightProperty); set => base.SetValue(CanDockRightProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanDockTopProperty;

    [MirrorVerified("Release IL")]
    public bool CanDockTop { get => (bool)base.GetValue(CanDockTopProperty); set => base.SetValue(CanDockTopProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanFloatProperty;

    [MirrorVerified("Release IL")]
    public bool CanFloat { get => (bool)base.GetValue(CanFloatProperty); set => base.SetValue(CanFloatProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CanTearOffProperty;

    [MirrorVerified("Release IL")]
    public bool CanTearOff { get => (bool)base.GetValue(CanTearOffProperty); set => base.SetValue(CanTearOffProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsAutoHideProperty;

    [MirrorVerified("Release IL")]
    public bool IsAutoHide { get => (bool)base.GetValue(IsAutoHideProperty); set => base.SetValue(IsAutoHideProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AutoHideOpenProperty;

    [MirrorVerified("Release IL")]
    public bool AutoHideOpen { get => (bool)base.GetValue(AutoHideOpenProperty); set => base.SetValue(AutoHideOpenProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty OptionsMenuProperty;

    [MirrorVerified("Release IL")]
    public bool OptionsMenu { get => (bool)base.GetValue(OptionsMenuProperty); set => base.SetValue(OptionsMenuProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomOptionsMenuProperty;

    [MirrorVerified("Release IL")]
    public ContextMenu CustomOptionsMenu { get => (ContextMenu)base.GetValue(CustomOptionsMenuProperty); set => base.SetValue(CustomOptionsMenuProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageProperty;

    [MirrorVerified("Release IL")]
    public object Image { get => base.GetValue(ImageProperty); set => base.SetValue(ImageProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageSourceProperty;

    [MirrorVerified("Release IL")]
    public string ImageSource { get => (string)base.GetValue(ImageSourceProperty); set => base.SetValue(ImageSourceProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty DescriptionProperty;

    [MirrorVerified("Release IL")]
    public string Description { get => (string)base.GetValue(DescriptionProperty); set => base.SetValue(DescriptionProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty FloatingRectProperty;

    [MirrorVerified("Release IL")]
    public Rect FloatingRect { get => (Rect)base.GetValue(FloatingRectProperty); set => base.SetValue(FloatingRectProperty, value); }

    [MirrorVerified("Release IL")]
    private string m_LastDockWindowGroupId = "";

    [MirrorVerified("Release IL")]
    internal string LastDockWindowGroupId { get => m_LastDockWindowGroupId; set => m_LastDockWindowGroupId = value; }

    [MirrorVerified("Release IL")]
    private Dock m_LastDock;

    [MirrorVerified("Release IL")]
    internal Dock LastDock { get => m_LastDock; set => m_LastDock = value; }

    [MirrorVerified("Release IL")]
    private DockWindowGroup m_LastDockWindowGroup;

    [MirrorVerified("Release IL")]
    internal DockWindowGroup LastDockWindowGroup { get => m_LastDockWindowGroup; set => m_LastDockWindowGroup = value; }

    [MirrorVerified("Release IL")]
    private Size m_LastDockedSize;

    [MirrorVerified("Release IL")]
    internal Size LastDockedSize { get => m_LastDockedSize; set => m_LastDockedSize = value; }

    [MirrorVerified("Release IL")]
    private Size m_LastAutoHideSize;

    [MirrorVerified("Release IL")]
    internal Size LastAutoHideSize { get => m_LastAutoHideSize; set => m_LastAutoHideSize = value; }

    [MirrorVerified("Release IL")]
    public event EventHandler DockParentChanged;

    partial class DockInfoStart
    {
        [MirrorVerified("Release IL")]
        public DockWindowGroup Group;

        [MirrorVerified("Release IL")]
        public bool DragSelectedTab;

        [MirrorVerified("Release IL")]
        public eEventActionSource Source;

        [MirrorVerified("Release IL")]
        public DockInfoStart(DockWindowGroup group, bool dragSelectedTab, eEventActionSource source)
        {
            Group = group;
            DragSelectedTab = dragSelectedTab;
            Source = source;
        }
    }

    public static RoutedCommand ToggleAutoHide;

    public static RoutedCommand OpenAutoHide;

    public static RoutedCommand CloseAutoHide;

    public static RoutedCommand CloseWindow;

    public static RoutedCommand FloatWindow;

    public static RoutedCommand ReDockWindow;

    public static RoutedCommand DockAsDocumentWindow;

    public static RoutedCommand SelectWindow;

    public static readonly RoutedEvent AutoHideChangedEvent;

    public static readonly RoutedEvent AutoHideOpenChangedEvent;

    public static readonly RoutedEvent ClosingEvent;

    public static readonly RoutedEvent ClosedEvent;

    public static readonly RoutedEvent ActivatedEvent;

    public static readonly RoutedEvent DeactivatedEvent;

    internal static Rect DefaultFloatingRect;

    private DispatcherTimer m_DelayOpenTimer;

    private Point m_MouseDownPoint;

    private bool m_DelayedAutoHide;

    private int i;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Bindable(false)]
    public DockWindowGroup ParentGroup
    {
        get
        {
            return Parent as DockWindowGroup;
        }
        set
        {
            if (ParentGroup == value)
            {
                return;
            }
            DockWindowGroup parentGroup = ParentGroup;
            if (parentGroup != null)
            {
                if (parentGroup.SelectedItem == this)
                {
                    parentGroup.SelectDifferentTab();
                }
                parentGroup.Items.Remove(this);
            }
            if (value != null)
            {
                value.Items.Add(this);
            }
        }
    }

    [Browsable(false)]
    [Bindable(false)]
    public bool IsFloating
    {
        get
        {
            if (Parent is DockWindowGroup)
            {
                return ((DockWindowGroup)Parent).IsFloating;
            }
            return false;
        }
    }

    public event RoutedEventHandler AutoHideChanged
    {
        add
        {
            AddHandler(AutoHideChangedEvent, value);
        }
        remove
        {
            RemoveHandler(AutoHideChangedEvent, value);
        }
    }

    public event RoutedEventHandler AutoHideOpenChanged
    {
        add
        {
            AddHandler(AutoHideOpenChangedEvent, value);
        }
        remove
        {
            RemoveHandler(AutoHideOpenChangedEvent, value);
        }
    }

    public event RoutedEventHandler TabVisibilityChanged
    {
        add
        {
            AddHandler(TabVisibilityChangedEvent, value);
        }
        remove
        {
            RemoveHandler(TabVisibilityChangedEvent, value);
        }
    }

    public event CancelSourceRoutedEventHandler Closing
    {
        add
        {
            AddHandler(ClosingEvent, value);
        }
        remove
        {
            RemoveHandler(ClosingEvent, value);
        }
    }

    public event RoutedEventHandler Closed
    {
        add
        {
            AddHandler(ClosedEvent, value);
        }
        remove
        {
            RemoveHandler(ClosedEvent, value);
        }
    }

    public event RoutedEventHandler Activated
    {
        add
        {
            AddHandler(ActivatedEvent, value);
        }
        remove
        {
            RemoveHandler(ActivatedEvent, value);
        }
    }

    public event RoutedEventHandler Deactivated
    {
        add
        {
            AddHandler(DeactivatedEvent, value);
        }
        remove
        {
            RemoveHandler(DeactivatedEvent, value);
        }
    }

    static DockWindow()
    {
        ToggleAutoHide = new RoutedCommand("ToggleAutoHide", typeof(DockWindow));
        OpenAutoHide = new RoutedCommand("OpenAutoHide", typeof(DockWindow));
        CloseAutoHide = new RoutedCommand("CloseAutoHide", typeof(DockWindow));
        CloseWindow = new RoutedCommand("Close", typeof(DockWindow));
        FloatWindow = new RoutedCommand("Float", typeof(DockWindow));
        ReDockWindow = new RoutedCommand("ReDock", typeof(DockWindow));
        DockAsDocumentWindow = new RoutedCommand("DockAsDocument", typeof(DockWindow));
        SelectWindow = new RoutedCommand("SelectWindow", typeof(DockWindow));
        DefaultFloatingRect = new Rect(100.0, 100.0, 150.0, 250.0);
        TabToolTipProperty = DependencyProperty.Register("TabToolTip", typeof(object), typeof(DockWindow), new UIPropertyMetadata(null));
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DockWindow), new FrameworkPropertyMetadata(typeof(DockWindow)));
        IsSelectedProperty = Selector.IsSelectedProperty.AddOwner(typeof(DockWindow), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal, OnIsSelectedChanged));
        ImageProperty = DependencyProperty.Register("Image", typeof(object), typeof(DockWindow), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));
        ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(string), typeof(DockWindow), new FrameworkPropertyMetadata(null, ImageSourceChanged));
        FloatingRectProperty = DependencyProperty.Register("FloatingRect", typeof(Rect), typeof(DockWindow), new FrameworkPropertyMetadata(DefaultFloatingRect));
        CanAutoHideProperty = DependencyProperty.Register("CanAutoHide", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanCloseProperty = DependencyProperty.Register("CanClose", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanDockAsDocumentProperty = DependencyProperty.Register("CanDockAsDocument", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanDockBottomProperty = DependencyProperty.Register("CanDockBottom", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanDockLeftProperty = DependencyProperty.Register("CanDockLeft", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanDockRightProperty = DependencyProperty.Register("CanDockRight", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanDockTopProperty = DependencyProperty.Register("CanDockTop", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanFloatProperty = DependencyProperty.Register("CanFloat", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        CanTearOffProperty = DependencyProperty.Register("CanTearOff", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true));
        IsAutoHideProperty = DependencyProperty.Register("IsAutoHide", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(false, IsAutoHideChanged));
        AutoHideOpenProperty = DependencyProperty.Register("AutoHideOpen", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(false, OnAutoHideOpenChanged));
        OptionsMenuProperty = DependencyProperty.Register("OptionsMenu", typeof(bool), typeof(DockWindow), new FrameworkPropertyMetadata(true, UpdateParentGroupState));
        CustomOptionsMenuProperty = DependencyProperty.Register("CustomOptionsMenu", typeof(ContextMenu), typeof(DockWindow), new FrameworkPropertyMetadata(null, UpdateParentGroupState));
        DescriptionProperty = DependencyProperty.Register("Description", typeof(string), typeof(DockWindow), new FrameworkPropertyMetadata((object)""));
        AutoHideChangedEvent = EventManager.RegisterRoutedEvent("AutoHideChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DockWindow));
        AutoHideOpenChangedEvent = EventManager.RegisterRoutedEvent("AutoHideOpenChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DockWindow));
        ClosingEvent = EventManager.RegisterRoutedEvent("Closing", RoutingStrategy.Bubble, typeof(CancelSourceRoutedEventHandler), typeof(DockWindow));
        ClosedEvent = EventManager.RegisterRoutedEvent("Closed", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DockWindow));
        ActivatedEvent = EventManager.RegisterRoutedEvent("Activated", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DockWindow));
        DeactivatedEvent = EventManager.RegisterRoutedEvent("Deactivated", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DockWindow));
        TabVisibilityChangedEvent = EventManager.RegisterRoutedEvent("TabVisibilityChanged", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(DockWindow));
    }

    public DockWindow()
    {
        Loaded += DockWindowLoaded;
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        if (IsAutoHide && !AutoHideOpen)
        {
            SetupOpenTimer();
        }
        base.OnMouseEnter(e);
    }

    private void SetupOpenTimer()
    {
        if (m_DelayOpenTimer == null)
        {
            m_DelayOpenTimer = new DispatcherTimer((DispatcherPriority)9);
            m_DelayOpenTimer.Tick += OnDelayPopupOpen;
        }
        else
        {
            m_DelayOpenTimer.Stop();
        }
        StartTimer(m_DelayOpenTimer);
    }

    private void OnDelayPopupOpen(object sender, EventArgs e)
    {
        StopTimer(ref m_DelayOpenTimer);
        AutoHideOpen = true;
    }

    private void StopTimer(ref DispatcherTimer timer)
    {
        if (timer != null)
        {
            timer.Stop();
            timer = null;
        }
    }

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        if (IsAutoHide)
        {
            StopTimer(ref m_DelayOpenTimer);
        }
        else if (e.LeftButton == MouseButtonState.Pressed && !LayoutHelpers.IsEmpty(m_MouseDownPoint) && m_TabBorder != null)
        {
            Rect tabBounds;
            // Release IL builds the Rect with newobj and stloc; an assignment inside the condition is the shape that emits it.
            if ((tabBounds = new Rect(m_TabBorder.RenderSize)).Contains(m_MouseDownPoint))
            {
                DockSite dockSite = GetDockSite();
                if (!dockSite.IsDockingInProgress)
                {
                    DockWindowGroup dockWindowGroup = Parent as DockWindowGroup;
                    Point position = e.GetPosition(this);
                    Rect layoutSlot = LayoutInformation.GetLayoutSlot(this);
                    double tabOffset = (DockSite.GetIsDocument(this) ? ActualHeight : 0.0);
                    if (dockWindowGroup != null && dockWindowGroup.IsMouseInsideTabPanel && dockWindowGroup.VisibleItemsCount > 1 && position.Y > layoutSlot.Y && position.Y < layoutSlot.Bottom && ((dockWindowGroup.Items.IndexOf(this) > 0 && position.X < tabOffset) || (dockWindowGroup.Items.IndexOf(this) < dockWindowGroup.Items.Count - 1 && position.X > tabOffset)))
                    {
                        int index = dockWindowGroup.Items.IndexOf(this);
                        dockWindowGroup.Items.Remove(this);
                        if (position.X < tabOffset)
                        {
                            index--;
                        }
                        else
                        {
                            index++;
                        }

                        dockWindowGroup.Items.Insert(index, this);
                        dockWindowGroup.SelectedItem = this;
                    }
                    else
                    {
                        m_MouseDownPoint = default;
                        bool dragSelectedTabOnly = true;
                        if (DockSite.GetIsDocument(this) && dockWindowGroup != null && dockWindowGroup.VisibleItemsCount == 1)
                        {
                            dragSelectedTabOnly = false;
                        }

                        if (dockSite.DockHintOverlay)
                        {
                            Dispatcher.BeginInvoke(DispatcherPriority.Render, new DispatcherOperationCallback(StartDockAfterRender), new DockInfoStart(dockWindowGroup, dragSelectedTabOnly, eEventActionSource.Mouse));
                        }
                        else
                        {
                            dockSite.StartDockWindowDrag(dockWindowGroup, dragSelectedTabOnly, eEventActionSource.Mouse);
                        }
                    }
                }
            }
        }

        base.OnMouseLeave(e);
    }

    [SecurityCritical]
    private object StartDockAfterRender(object arg)
    {
        DockSite dockSite = GetDockSite();
        DockInfoStart dockInfoStart = arg as DockInfoStart;
        dockSite.StartDockWindowDrag(dockInfoStart.Group, dockInfoStart.DragSelectedTab, dockInfoStart.Source);
        return null;
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        m_MouseDownPoint = default;
        base.OnMouseLeftButtonUp(e);
    }

    protected override void OnMouseRightButtonDown(MouseButtonEventArgs e)
    {
        if (!IsAutoHide && e.Source == this && !IsSelected)
        {
            IsSelected = true;
        }
        base.OnMouseRightButtonDown(e);
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        if (!WinApi.KeyValidated)
        {
            return;
        }
        if (!IsAutoHide && !IsSelected)
        {
            IsSelected = true;
            e.Handled = true;
        }
        else if (IsAutoHide && !e.Handled)
        {
            AutoHideOpen = !AutoHideOpen;
            e.Handled = true;
            StopTimer(ref m_DelayOpenTimer);
        }
        if (Content is UIElement && !IsKeyboardFocusWithin)
        {
            UpdateLayout();
            FocusContent();
        }
        if (!IsAutoHide && IsSelected)
        {
            if (e.ClickCount == 2)
            {
                DockSite dockSite = GetDockSite();
                if (dockSite != null && !dockSite.IsDockingInProgress && CanFloat)
                {
                    dockSite.FloatWindow(this, eEventActionSource.Mouse, raiseDockEvents: true);
                }
                m_MouseDownPoint = default;
            }
            else if (GetCanTearOff())
            {
                m_MouseDownPoint = e.GetPosition(this);
            }
            else
            {
                m_MouseDownPoint = default;
            }
        }
        else
        {
            m_MouseDownPoint = default;
        }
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

    private bool GetCanTearOff()
    {
        if (!CanTearOff)
        {
            return false;
        }
        if (DockSite.GetIsDocument(this))
        {
            return true;
        }
        if (Parent is DockWindowGroup)
        {
            return (Parent as DockWindowGroup).VisibleItemsCount > 1;
        }
        return false;
    }

    private void IsAutoHideChanged()
    {
        if (IsLoaded)
        {
            bool enableAnimation = !m_DelayedAutoHide;
            m_DelayedAutoHide = false;
            GetDockSite().SetAutoHide(this, IsAutoHide, eEventActionSource.Code, enableAnimation);
            StopTimer(ref m_DelayOpenTimer);
            OnAutoHideChanged(new RoutedEventArgs(AutoHideChangedEvent, this));
        }
        else
        {
            m_DelayedAutoHide = true;
        }
    }

    private void DockWindowLoaded(object sender, RoutedEventArgs e)
    {
        if (m_DelayedAutoHide)
        {
            IsAutoHideChanged();
        }
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad keeps the dead reads as ldfld i; ldc.i4.2; pop; pop; Roslyn Release drops the constant in every discard, tuple and deconstruction form tried")]
    private void OnAutoHideOpenChanged() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void UpdateParentGroupState()
    {
        if (ParentGroup != null)
        {
            ParentGroup.UpdateStateProperties();
        }
    }

    private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        DockWindow dockWindow = d as DockWindow;
        if ((bool)e.NewValue)
        {
            dockWindow.OnSelected(new RoutedEventArgs(Selector.SelectedEvent, dockWindow));
        }
        else
        {
            dockWindow.OnUnselected(new RoutedEventArgs(Selector.UnselectedEvent, dockWindow));
        }
    }

    protected virtual void OnSelected(RoutedEventArgs e)
    {
        RaiseSelectedEvents(newValue: true, e);
        if (DockSite.GetIsDocument(this) && VisualParent is IScrollInfo scrollInfo)
        {
            scrollInfo.MakeVisible(this, new Rect(RenderSize));
        }
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (!e.Handled && e.NewFocus == this && !IsSelected)
        {
            IsSelected = true;
        }
    }

    protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
    {
        if (IsKeyboardFocusWithin)
        {
            OnActivated(new RoutedEventArgs(ActivatedEvent, this));
        }
        else
        {
            OnDeactivated(new RoutedEventArgs(DeactivatedEvent, this));
        }
        base.OnIsKeyboardFocusWithinChanged(e);
    }

    protected override void OnHeaderChanged(object oldHeader, object newHeader)
    {
        if (IsInitialized && Parent is DockWindowGroup)
        {
            ((DockWindowGroup)Parent).UpdateSelectedHeader();
        }
        base.OnHeaderChanged(oldHeader, newHeader);
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        if (IsInitialized && Parent is DockWindowGroup)
        {
            ((DockWindowGroup)Parent).UpdateSelectedContent();
        }
        base.OnContentChanged(oldContent, newContent);
    }

    private void ImageSourceChanged()
    {
        string imageSource = ImageSource;
        if (imageSource == null || imageSource.Length == 0)
        {
            Image = null;
            return;
        }
        Image image = null;
        try
        {
            BitmapImage source = new BitmapImage(new Uri(imageSource, UriKind.RelativeOrAbsolute));
            image = new Image();
            image.Source = source;
            image.Stretch = Stretch.None;
        }
        catch
        {
            Image = null;
            return;
        }
        Image = image;
    }

    public bool Close(eEventActionSource actionSource)
    {
        if (Visibility == Visibility.Collapsed)
        {
            return false;
        }
        CancelSourceRoutedEventArgs e = new CancelSourceRoutedEventArgs(ClosingEvent, this);
        e.EventActionSource = actionSource;
        OnClosing(e);
        if (e.Cancel)
        {
            return false;
        }
        if (AutoHideOpen)
        {
            AutoHideOpen = false;
        }
        if (IsAutoHide)
        {
            IsAutoHide = false;
        }
        DockWindowGroup dockWindowGroup = Parent as DockWindowGroup;
        if (IsFloating && dockWindowGroup != null)
        {
            Window window = Window.GetWindow(this);
            if (window != null)
            {
                FloatingRect = new Rect(window.Left, window.Top, window.Width, window.Height);
            }
            DockSite dockSite = GetDockSite();
            if (dockSite != null)
            {
                dockSite.RestoreLastDockPosition(dockWindowGroup);
            }
        }
        Visibility = Visibility.Collapsed;
        if (dockWindowGroup != null)
        {
            dockWindowGroup.UpdateTabVisibility();
            if (dockWindowGroup.VisibleItemsCount == 0)
            {
                dockWindowGroup.UpdateVisibility();
            }
            else
            {
                dockWindowGroup.SelectDifferentTab();
            }
        }
        OnClosed(new RoutedEventArgs(ClosedEvent, this));
        return true;
    }

    public void Open()
    {
        if (Visibility == Visibility.Visible)
        {
            return;
        }
        Visibility = Visibility.Visible;
        DockWindowGroup parentGroup = ParentGroup;
        if (parentGroup != null)
        {
            parentGroup.UpdateVisibility();
            if (parentGroup.Visibility != Visibility.Visible)
            {
                parentGroup.Visibility = Visibility.Visible;
            }
            parentGroup.UpdateTabVisibility();
            int num = parentGroup.Items.IndexOf(this);
            if (num >= 0 && parentGroup.SelectedIndex != num)
            {
                parentGroup.SelectedIndex = num;
            }
        }
    }

    protected virtual void OnDockParentChanged(EventArgs e)
    {
        EventHandler dockParentChanged = DockParentChanged;
        if (dockParentChanged != null)
        {
            dockParentChanged(this, e);
        }
    }
}
