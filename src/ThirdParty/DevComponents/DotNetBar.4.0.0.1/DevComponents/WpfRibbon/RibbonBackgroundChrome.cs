#nullable disable
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonBackgroundChrome
{
    [MirrorVerified("Release IL")]
    private bool IsBrowserWindow(Window w) => w.ToString().Contains("RootBrowserWindow");

    [MirrorVerified("Release IL")]
    private static void WindowStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((RibbonBackgroundChrome)d).OnWindowStateChanged();

    [MirrorVerified("Release IL")]
    private void OnWindowStateChanged()
    {
        UpdateSystemButtonVisibility();
        UpdateTitleLabelAppearance();
        UpdateTotalChromeHeight();
    }

    [MirrorVerified("Release IL")]
    private static void IsGlassEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((RibbonBackgroundChrome)d).OnIsGlassEnabledChanged();

    [MirrorVerified("Release IL")]
    private void OnIsGlassEnabledChanged()
    {
        UpdateSystemButtonVisibility();
        UpdateTitleLabelAppearance();
        UpdateContextGroupGlassEffect();
        TitleChromeHeight = GetSystemCaptionHeight();
    }

    [MirrorVerified("Release IL")]
    private void OnTitleChromeHeightChanged(double d)
    {
        UpdateTotalChromeHeight();
        UpdateTitlePanelChromeHeight();
    }

    [MirrorVerified("Release IL")]
    private static void OnSystemButtonsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((RibbonBackgroundChrome)d).OnSystemButtonsChanged();

    [MirrorVerified("Release IL")]
    private void OnSystemButtonsChanged()
    {
        UpdateSystemButtonVisibility();
        UpdateTitleLabelAppearance();
    }

    [MirrorVerified("Release IL")]
    private bool SystemTitleElementsVisible => SystemButtons;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty QatRightPositionProperty;

    [MirrorVerified("Release IL")]
    public GridLength QatRightPosition { get => (GridLength)base.GetValue(QatRightPositionProperty); set => base.SetValue(QatRightPositionProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsActiveProperty;

    [MirrorVerified("Release IL")]
    public bool IsActive { get => (bool)base.GetValue(IsActiveProperty); set => base.SetValue(IsActiveProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty WindowStateProperty;

    [MirrorVerified("Release IL")]
    public WindowState WindowState { get => (WindowState)base.GetValue(WindowStateProperty); set => base.SetValue(WindowStateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsGlassEnabledProperty;

    [MirrorVerified("Release IL")]
    public bool IsGlassEnabled { get => (bool)base.GetValue(IsGlassEnabledProperty); set => base.SetValue(IsGlassEnabledProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TitleChromeHeightProperty;

    [MirrorVerified("Release IL")]
    public double TitleChromeHeight { get => (double)base.GetValue(TitleChromeHeightProperty); set => base.SetValue(TitleChromeHeightProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TotalTitleChromeHeightProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey TotalTitleChromeHeightPropertyKey;

    [MirrorVerified("Release IL")]
    public double TotalTitleChromeHeight { get => (double)base.GetValue(TotalTitleChromeHeightProperty); internal set => base.SetValue(TotalTitleChromeHeightPropertyKey, value); }

    [MirrorVerified("Release IL")]
    private double m_TabXPosition;

    [MirrorVerified("Release IL")]
    internal double TabXPosition { get => m_TabXPosition; set => m_TabXPosition = value; }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CloseButtonVisibilityProperty;

    [MirrorVerified("Release IL")]
    public Visibility CloseButtonVisibility { get => (Visibility)base.GetValue(CloseButtonVisibilityProperty); set => base.SetValue(CloseButtonVisibilityProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty RestoreButtonVisibilityProperty;

    [MirrorVerified("Release IL")]
    public Visibility RestoreButtonVisibility { get => (Visibility)base.GetValue(RestoreButtonVisibilityProperty); set => base.SetValue(RestoreButtonVisibilityProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty MinimizeButtonVisibilityProperty;

    [MirrorVerified("Release IL")]
    public Visibility MinimizeButtonVisibility { get => (Visibility)base.GetValue(MinimizeButtonVisibilityProperty); set => base.SetValue(MinimizeButtonVisibilityProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty MaximizeButtonVisibilityProperty;

    [MirrorVerified("Release IL")]
    public Visibility MaximizeButtonVisibility { get => (Visibility)base.GetValue(MaximizeButtonVisibilityProperty); set => base.SetValue(MaximizeButtonVisibilityProperty, value); }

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
    public static readonly DependencyProperty SystemButtonsProperty;

    [MirrorVerified("Release IL")]
    public bool SystemButtons { get => (bool)base.GetValue(SystemButtonsProperty); set => base.SetValue(SystemButtonsProperty, value); }

    private TextBlock m_TitleWindow;

    private ContextGroupCollection m_ConnectedCollection;

    private System.Windows.Controls.Button m_MinButton;

    private System.Windows.Controls.Button m_MaxButton;

    private System.Windows.Controls.Button m_CloseButton;

    private System.Windows.Controls.Button m_RestoreButton;

    private Image m_WindowIcon;

    private const string TitleBarElementName = "TitleBar";

    private const string TitleLabelName = "SysTitleLabel";

    private Point? _winMouseDown;

    static RibbonBackgroundChrome()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(typeof(RibbonBackgroundChrome)));
        QatRightPositionProperty = DependencyProperty.Register("QatRightPosition", typeof(GridLength), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(new GridLength(0.0), FrameworkPropertyMetadataOptions.AffectsArrange));
        TitleChromeHeightProperty = DependencyProperty.Register("TitleChromeHeight", typeof(double), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(28.0, FrameworkPropertyMetadataOptions.AffectsMeasure, OnTitleChromeHeightChanged));
        IsGlassEnabledProperty = DependencyProperty.Register("IsGlassEnabled", typeof(bool), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender, IsGlassEnabledChanged));
        SystemButtonsProperty = DependencyProperty.Register("SystemButtons", typeof(bool), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(true, OnSystemButtonsChanged));
        CloseButtonVisibilityProperty = DependencyProperty.Register("CloseButtonVisibility", typeof(Visibility), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(Visibility.Visible, FrameworkPropertyMetadataOptions.AffectsMeasure));
        RestoreButtonVisibilityProperty = DependencyProperty.Register("RestoreButtonVisibility", typeof(Visibility), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(Visibility.Visible, FrameworkPropertyMetadataOptions.AffectsMeasure));
        MinimizeButtonVisibilityProperty = DependencyProperty.Register("MinimizeButtonVisibility", typeof(Visibility), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(Visibility.Visible, FrameworkPropertyMetadataOptions.AffectsMeasure));
        MaximizeButtonVisibilityProperty = DependencyProperty.Register("MaximizeButtonVisibility", typeof(Visibility), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(Visibility.Visible, FrameworkPropertyMetadataOptions.AffectsMeasure));
        IsActiveProperty = Ribbon.IsActiveProperty.AddOwner(typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
        WindowStateProperty = DependencyProperty.Register("WindowState", typeof(WindowState), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(WindowState.Normal, WindowStateChanged));
        WindowBorderThicknessProperty = Ribbon.WindowBorderThicknessProperty.AddOwner(typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(new Thickness(3.0, 0.0, 3.0, 0.0), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender, WindowBorderThicknessChanged));
        HorizontalWindowBorderThicknessPropertyKey = DependencyProperty.RegisterReadOnly("HorizontalWindowBorderThickness", typeof(Thickness), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(default(Thickness)));
        HorizontalWindowBorderThicknessProperty = HorizontalWindowBorderThicknessPropertyKey.DependencyProperty;
        TotalTitleChromeHeightPropertyKey = DependencyProperty.RegisterReadOnly("TotalTitleChromeHeight", typeof(double), typeof(RibbonBackgroundChrome), new FrameworkPropertyMetadata(28.0));
        TotalTitleChromeHeightProperty = TotalTitleChromeHeightPropertyKey.DependencyProperty;
    }

    public RibbonBackgroundChrome()
    {
        HorizontalWindowBorderThickness = new Thickness(WindowBorderThickness.Left, 0.0, WindowBorderThickness.Right, 0.0);
        TitleChromeHeight = GetSystemCaptionHeight();
        UpdateTotalChromeHeight();
    }

    public override void OnApplyTemplate()
    {
        if (m_ConnectedCollection != null)
        {
            m_ConnectedCollection.CollectionChanged -= ContextGroupsChanged;
            m_ConnectedCollection = null;
        }
        if (m_MaxButton != null)
        {
            m_MaxButton.Click -= SysButtonClick;
            m_MaxButton = null;
        }
        if (m_MinButton != null)
        {
            m_MinButton.Click -= SysButtonClick;
            m_MinButton = null;
        }
        if (m_RestoreButton != null)
        {
            m_RestoreButton.Click -= SysButtonClick;
            m_RestoreButton = null;
        }
        if (m_CloseButton != null)
        {
            m_CloseButton.Click -= SysButtonClick;
            m_CloseButton = null;
        }
        m_MaxButton = GetTemplateChild("PART_SysMaximizeButton") as System.Windows.Controls.Button;
        m_MinButton = GetTemplateChild("PART_SysMinimizeButton") as System.Windows.Controls.Button;
        m_RestoreButton = GetTemplateChild("PART_SysRestoreButton") as System.Windows.Controls.Button;
        m_CloseButton = GetTemplateChild("PART_SysCloseButton") as System.Windows.Controls.Button;
        if (m_MaxButton != null)
        {
            m_MaxButton.Click += SysButtonClick;
        }
        if (m_MinButton != null)
        {
            m_MinButton.Click += SysButtonClick;
        }
        if (m_RestoreButton != null)
        {
            m_RestoreButton.Click += SysButtonClick;
        }
        if (m_CloseButton != null)
        {
            m_CloseButton.Click += SysButtonClick;
        }
        m_TitleWindow = GetTemplateChild("Part_WindowTitle") as TextBlock;
        if (m_TitleWindow != null)
        {
            UpdateTitlePanelChromeHeight();
            DependencyObject val = VisualTreeHelper.GetParent(this);
            Ribbon ribbon = null;
            while (val != null)
            {
                if (val is Ribbon)
                {
                    ribbon = val as Ribbon;
                    break;
                }
                if (val is Visual)
                {
                    val = VisualTreeHelper.GetParent(val);
                }
                else
                {
                    val = LogicalTreeHelper.GetParent(val);
                }
            }
            if (ribbon != null)
            {
                m_ConnectedCollection = ribbon.ContextGroups;
                LoadPanel(m_ConnectedCollection);
                m_ConnectedCollection.CollectionChanged += ContextGroupsChanged;
                UpdateContextGroupGlassEffect();
                System.Windows.Data.Binding binding = new System.Windows.Data.Binding("SystemButtons");
                binding.Source = ribbon;
                BindingOperations.SetBinding(this, SystemButtonsProperty, binding);
            }
        }
        Window window = Window.GetWindow(this);
        if (window != null)
        {
            System.Windows.Data.Binding binding2 = new System.Windows.Data.Binding("IsActive");
            binding2.Source = window;
            BindingOperations.SetBinding(this, IsActiveProperty, binding2);
            binding2 = new System.Windows.Data.Binding("WindowState");
            binding2.Source = window;
            BindingOperations.SetBinding(this, WindowStateProperty, binding2);
            m_WindowIcon = GetTemplateChild("WinIcon") as Image;
            if (m_WindowIcon != null)
            {
                binding2 = new System.Windows.Data.Binding("Icon");
                BindingOperations.SetBinding(m_WindowIcon, Image.SourceProperty, binding2);
            }
        }
        UpdateSystemButtonVisibility();
        base.OnApplyTemplate();
    }

    private bool IsSuitableSourceForDragMove(FrameworkElement elem)
    {
        if (!(elem is TextBlock) && !(elem.Name == "TitleBar"))
        {
            if (elem.Name == "SysTitleLabel")
            {
                return SystemTitleElementsVisible;
            }
            return false;
        }
        return true;
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        _winMouseDown = null;
        if (IsSuitableSourceForDragMove(e.OriginalSource as FrameworkElement))
        {
            e.Handled = StartWindowDragMove(handlingMouseDownEvent: true);
        }
        base.OnMouseLeftButtonDown(e);
    }

    protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!e.Handled && Mouse.LeftButton == MouseButtonState.Pressed && IsSuitableSourceForDragMove(e.OriginalSource as FrameworkElement))
        {
            e.Handled = StartWindowDragMove(handlingMouseDownEvent: false);
        }
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        _winMouseDown = null;
        base.OnMouseLeftButtonUp(e);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad's Rect, Point and Screen locals occupy different slots (first stloc at 11 where Roslyn uses 6 at #46); Roslyn allocates in declaration order")]
    private bool StartWindowDragMove(bool handlingMouseDownEvent) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
    {
        if (e.OriginalSource is FrameworkElement && ((FrameworkElement)e.OriginalSource).Name == "TitleBar" && SystemTitleElementsVisible)
        {
            Point position = e.GetPosition(this);
            position = PointToScreen(position);
            ShowTitleContextMenu(position);
            e.Handled = true;
        }
        base.OnMouseRightButtonUp(e);
    }

    private void ShowTitleContextMenu(Point screenPos)
    {
        Window window = Window.GetWindow(this);
        if (window != null)
        {
            nint handle = new WindowInteropHelper(window).Handle;
            byte[] bytes = BitConverter.GetBytes((int)screenPos.X);
            byte[] bytes2 = BitConverter.GetBytes((int)screenPos.Y);
            int lParam = BitConverter.ToInt32(new byte[4]
            {
                bytes[0],
                bytes[1],
                bytes2[0],
                bytes2[1]
            }, 0);
            WinApi.SendMessage(handle, 274, WinApi.TrackPopupMenu(WinApi.GetSystemMenu(handle, bRevert: false), 256u, (int)screenPos.X, (int)screenPos.Y, 0, handle, IntPtr.Zero), lParam);
        }
    }

    protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
    {
        if ((e.OriginalSource is FrameworkElement && ((FrameworkElement)e.OriginalSource).Name == "TitleBar") || IsMouseInContextGroup())
        {
            e.Handled = ToggleWindowState();
        }
        base.OnMouseDoubleClick(e);
    }

    private bool IsMouseInContextGroup()
    {
        if (m_TitleWindow != null && m_TitleWindow.Visibility == Visibility.Visible)
        {
            return m_TitleWindow.IsMouseOver;
        }
        return false;
    }

    private bool ToggleWindowState()
    {
        bool result = false;
        Window window = Window.GetWindow(this);
        if (window != null && window.ResizeMode != ResizeMode.NoResize && !IsBrowserWindow(window))
        {
            if (window.WindowState == WindowState.Normal)
            {
                window.WindowState = WindowState.Maximized;
                result = true;
            }
            else if (window.WindowState == WindowState.Maximized)
            {
                window.WindowState = WindowState.Normal;
                result = true;
            }
        }
        return result;
    }

    private void SysButtonClick(object sender, RoutedEventArgs e)
    {
        Window window = Window.GetWindow(this);
        if (window == null || IsBrowserWindow(window))
        {
            return;
        }
        if (sender == m_MinButton)
        {
            window.WindowState = WindowState.Minimized;
        }
        else if (sender == m_MaxButton)
        {
            window.WindowState = WindowState.Maximized;
        }
        else if (sender == m_RestoreButton)
        {
            window.WindowState = WindowState.Normal;
        }
        else if (sender == m_CloseButton)
        {
            window.Close();
        }
    }

    private void LoadPanel(ContextGroupCollection contextGroupCollection)
    {
        if (m_TitleWindow == null || contextGroupCollection == null)
        {
            return;
        }
        Window window = Window.GetWindow(this);
        if (window != null)
        {
            m_TitleWindow.IsHitTestVisible = false;
            if (IsGlassEnabled)
            {
                m_TitleWindow.SetResourceReference(TextBlock.ForegroundProperty, SystemColors.ActiveCaptionTextBrushKey);
            }
            else
            {
                m_TitleWindow.SetResourceReference(TextBlock.ForegroundProperty, new ComponentResourceKey(typeof(Ribbon), RibbonColors.WindowActiveTitleText));
            }
            m_TitleWindow.SnapsToDevicePixels = true;
            m_TitleWindow.Name = "SysTitleLabel";
            m_TitleWindow.FontSize = FontSize + 1.0;
            m_TitleWindow.Visibility = (SystemTitleElementsVisible ? Visibility.Visible : Visibility.Collapsed);
            System.Windows.Data.Binding binding = new System.Windows.Data.Binding("Title");
            binding.Source = window;
            BindingOperations.SetBinding(m_TitleWindow, TextBlock.TextProperty, binding);
            if (IsGlassEnabled)
            {
                OuterGlowBitmapEffect outerGlowBitmapEffect = new OuterGlowBitmapEffect();
                outerGlowBitmapEffect.GlowSize = 14.0;
                outerGlowBitmapEffect.GlowColor = Colors.White;
                outerGlowBitmapEffect.Opacity = 1.0;
                m_TitleWindow.BitmapEffect = outerGlowBitmapEffect;
            }
            UpdateContextGroupGlassEffect();
        }
    }

    private void UpdateTitleLabelAppearance()
    {
        if (m_TitleWindow == null)
        {
            return;
        }
        TextBlock textBlock = null;
        if (m_TitleWindow.Name == "SysTitleLabel")
        {
            textBlock = m_TitleWindow;
        }
        if (textBlock == null)
        {
            return;
        }
        textBlock.Visibility = (SystemTitleElementsVisible ? Visibility.Visible : Visibility.Collapsed);
        if (IsGlassEnabled)
        {
            textBlock.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, SystemColors.ActiveCaptionTextBrushKey);
            Window window = Window.GetWindow(this);
            bool flag = false;
            if (window != null)
            {
                flag = window.WindowState == WindowState.Maximized;
            }
            if (window != null)
            {
                if (flag)
                {
                    textBlock.BitmapEffect = null;
                    return;
                }
                OuterGlowBitmapEffect outerGlowBitmapEffect = new OuterGlowBitmapEffect();
                outerGlowBitmapEffect.GlowSize = 14.0;
                outerGlowBitmapEffect.GlowColor = Colors.White;
                outerGlowBitmapEffect.Opacity = 1.0;
                textBlock.BitmapEffect = outerGlowBitmapEffect;
            }
        }
        else
        {
            textBlock.BitmapEffect = null;
            textBlock.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, new ComponentResourceKey(typeof(Ribbon), RibbonColors.WindowActiveTitleText));
        }
    }

    private void UpdateContextGroupGlassEffect()
    {
        if (m_ConnectedCollection == null)
        {
            return;
        }
        foreach (ContextGroup item in m_ConnectedCollection)
        {
            item.IsGlassEnabled = IsGlassEnabled;
        }
    }

    internal void UpdateMinimalAppearance(bool newMin)
    {
        if (newMin)
        {
            if (m_WindowIcon != null && m_WindowIcon.Visibility != Visibility.Visible)
            {
                m_WindowIcon.Visibility = Visibility.Visible;
            }
        }
        else if (m_WindowIcon != null && m_WindowIcon.Visibility != Visibility.Collapsed)
        {
            m_WindowIcon.Visibility = Visibility.Collapsed;
        }
    }

    private void UpdateSystemButtonVisibility()
    {
        Window window = Window.GetWindow(this);
        if (window != null)
        {
            Visibility minimizeButtonVisibility = Visibility.Visible;
            Visibility maximizeButtonVisibility = Visibility.Visible;
            Visibility visibility = Visibility.Visible;
            Visibility closeButtonVisibility = Visibility.Visible;
            if (!SystemTitleElementsVisible)
            {
                minimizeButtonVisibility = Visibility.Collapsed;
                maximizeButtonVisibility = Visibility.Collapsed;
                visibility = Visibility.Collapsed;
                closeButtonVisibility = Visibility.Collapsed;
            }
            else if (IsGlassEnabled)
            {
                minimizeButtonVisibility = Visibility.Hidden;
                maximizeButtonVisibility = Visibility.Hidden;
                visibility = Visibility.Collapsed;
                closeButtonVisibility = Visibility.Hidden;
            }
            else if (IsBrowserWindow(window))
            {
                visibility = Visibility.Collapsed;
            }
            else
            {
                if (window.WindowState == WindowState.Maximized)
                {
                    maximizeButtonVisibility = Visibility.Collapsed;
                    visibility = Visibility.Visible;
                }
                else
                {
                    maximizeButtonVisibility = Visibility.Visible;
                    visibility = Visibility.Collapsed;
                }
                if (window.ResizeMode == ResizeMode.NoResize)
                {
                    maximizeButtonVisibility = Visibility.Collapsed;
                    minimizeButtonVisibility = Visibility.Collapsed;
                    visibility = Visibility.Collapsed;
                }
            }
            MaximizeButtonVisibility = maximizeButtonVisibility;
            RestoreButtonVisibility = visibility;
            MinimizeButtonVisibility = minimizeButtonVisibility;
            CloseButtonVisibility = closeButtonVisibility;
        }
        else
        {
            MaximizeButtonVisibility = Visibility.Collapsed;
            RestoreButtonVisibility = Visibility.Collapsed;
            MinimizeButtonVisibility = Visibility.Collapsed;
            CloseButtonVisibility = Visibility.Collapsed;
        }
    }

    private void ContextGroupsChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        ContextGroupCollection contextGroupCollection = sender as ContextGroupCollection;
        LoadPanel(contextGroupCollection);
    }

    private static void OnTitleChromeHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((RibbonBackgroundChrome)d).OnTitleChromeHeightChanged((double)e.NewValue);
    }

    private void UpdateTitlePanelChromeHeight()
    {
        if (m_TitleWindow != null)
        {
            m_TitleWindow.Height = TotalTitleChromeHeight - (double)(IsGlassEnabled ? 1 : 0);
            double num = 0.0;
            if (IsGlassEnabled)
            {
                Window window = Window.GetWindow(this);
                if (window != null && window.WindowState == WindowState.Maximized)
                {
                    num = RibbonWindow.MaximizedGlassTopAdjustment;
                }
            }
            m_TitleWindow.Margin = new Thickness(0.0, WindowBorderThickness.Top + num, 0.0, 0.0);
        }
    }

    private void UpdateTotalChromeHeight()
    {
        double num = 0.0;
        if (IsGlassEnabled)
        {
            Window window = Window.GetWindow(this);
            if (window != null && window.WindowState == WindowState.Maximized)
            {
                num = RibbonWindow.MaximizedGlassTopAdjustment;
            }
        }
        TotalTitleChromeHeight = TitleChromeHeight + WindowBorderThickness.Top + num;
    }

    private static void WindowBorderThicknessChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((RibbonBackgroundChrome)d).OnWindowBorderThicknessChanged((Thickness)e.NewValue);
    }

    private void OnWindowBorderThicknessChanged(Thickness t)
    {
        UpdateTotalChromeHeight();
        UpdateTitlePanelChromeHeight();
        HorizontalWindowBorderThickness = new Thickness(t.Left, 0.0, t.Right, 0.0);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad keeps an unused System.Drawing.Size local (maxstack 2, initlocals); Roslyn drops unused locals and emits maxstack 8 (header differs at #2)")]
    private int GetSystemCaptionHeight() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
