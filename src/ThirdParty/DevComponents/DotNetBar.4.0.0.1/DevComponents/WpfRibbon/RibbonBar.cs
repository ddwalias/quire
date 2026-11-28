#nullable disable
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonBar
{
    [MirrorVerified("Release IL")]
    public RibbonBar() { }

    [MirrorVerified("Release IL")]
    internal void InvokeLaunchDialog() => OnLaunchDialog();

    [MirrorVerified("Release IL")]
    protected override void OnInitialized(EventArgs e) => base.OnInitialized(e);

    [MirrorVerified("Release IL")]
    private void LauncherClick(object sender, RoutedEventArgs e)
    {
        OnLaunchDialog();
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    internal RibbonBar Copy(bool deepCopy) => CloningMachine.Clone(this, deepCopy);

    [MirrorVerified("Release IL")]
    public static DependencyProperty ResizeOrderIndexProperty;

    [MirrorVerified("Release IL")]
    public int ResizeOrderIndex { get => (int)base.GetValue(ResizeOrderIndexProperty); set => base.SetValue(ResizeOrderIndexProperty, value); }

    [MirrorVerified("Release IL")]
    public static DependencyProperty DialogLauncherVisibleProperty;

    [MirrorVerified("Release IL")]
    public Visibility DialogLauncherVisible { get => (Visibility)base.GetValue(DialogLauncherVisibleProperty); set => base.SetValue(DialogLauncherVisibleProperty, value); }

    [MirrorVerified("Release IL")]
    private bool m_IsCollapsed;

    [MirrorVerified("Release IL")]
    public bool IsCollapsed { get => m_IsCollapsed; internal set => m_IsCollapsed = value; }

    [MirrorVerified("Release IL")]
    public static DependencyProperty CollapsedImageProperty;

    [MirrorVerified("Release IL")]
    public object CollapsedImage { get => base.GetValue(CollapsedImageProperty); set => base.SetValue(CollapsedImageProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CollapsedHeaderProperty;

    [MirrorVerified("Release IL")]
    public object CollapsedHeader { get => base.GetValue(CollapsedHeaderProperty); set => base.SetValue(CollapsedHeaderProperty, value); }

    [MirrorVerified("Release IL")]
    private bool m_MeasureNeedCollapse;

    [MirrorVerified("Release IL")]
    internal bool MeasureNeedCollapse { get => m_MeasureNeedCollapse; set => m_MeasureNeedCollapse = value; }

    [MirrorVerified("Release IL")]
    private bool m_IsSecondMeasurePass;

    [MirrorVerified("Release IL")]
    internal bool IsSecondMeasurePass { get => m_IsSecondMeasurePass; set => m_IsSecondMeasurePass = value; }

    [MirrorVerified("Release IL")]
    private Size m_LastPanelMeasureSize;

    [MirrorVerified("Release IL")]
    internal Size LastPanelMeasureSize { get => m_LastPanelMeasureSize; set => m_LastPanelMeasureSize = value; }

    [MirrorVerified("Release IL")]
    public static DependencyProperty IsAutoSizeEnabledProperty;

    [MirrorVerified("Release IL")]
    public bool IsAutoSizeEnabled { get => (bool)base.GetValue(IsAutoSizeEnabledProperty); set => base.SetValue(IsAutoSizeEnabledProperty, value); }

    [MirrorVerified("Release IL")]
    private ButtonPanel m_ButtonPanel;

    [MirrorVerified("Release IL")]
    internal ButtonPanel ButtonPanel => m_ButtonPanel;

    public static RoutedEvent LaunchDialogEvent;

    public static readonly DependencyProperty MinAutoSizeHintProperty;

    private const string RibbonBarBorderName = "PART_RibbonBarBorder";

    private const string RibbonBarTitleName = "PART_RibbonBarTitle";

    private const string DialogLauncherButtonName = "PART_DialogLauncher";

    private const string RibbonBarPanelName = "PART_RibbonBarPanel";

    private RibbonBorder m_Border;

    private RibbonBorder m_Title;

    private ButtonDropDown m_DialogLauncherButton;

    public event RoutedEventHandler LaunchDialog
    {
        add
        {
            AddHandler(LaunchDialogEvent, value);
        }
        remove
        {
            RemoveHandler(LaunchDialogEvent, value);
        }
    }

    static RibbonBar()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RibbonBar), new FrameworkPropertyMetadata(typeof(RibbonBar)));
        LaunchDialogEvent = EventManager.RegisterRoutedEvent("LaunchDialog", RoutingStrategy.Direct, typeof(EventHandler), typeof(RibbonBar));
        DialogLauncherVisibleProperty = DependencyProperty.Register("DialogLauncherVisible", typeof(Visibility), typeof(RibbonBar), new PropertyMetadata(Visibility.Visible));
        ResizeOrderIndexProperty = DependencyProperty.Register("ResizeOrderIndex", typeof(int), typeof(RibbonBar), new PropertyMetadata(0));
        CollapsedImageProperty = DependencyProperty.Register("CollapsedImage", typeof(object), typeof(RibbonBar), new PropertyMetadata((PropertyChangedCallback)null));
        MinAutoSizeHintProperty = DependencyProperty.RegisterAttached("MinAutoSizeHint", typeof(eAutoSizeHint), typeof(RibbonBar), new FrameworkPropertyMetadata(eAutoSizeHint.Small, OnMinAutoSizeHintChanged), IsMinAutoSizeHintValid);
        CollapsedHeaderProperty = DependencyProperty.Register("CollapsedHeader", typeof(object), typeof(RibbonBar), new PropertyMetadata((PropertyChangedCallback)null));
        IsAutoSizeEnabledProperty = DependencyProperty.Register("IsAutoSizeEnabled", typeof(bool), typeof(RibbonBar), new PropertyMetadata(true));
        Control.IsTabStopProperty.OverrideMetadata(typeof(RibbonBar), new FrameworkPropertyMetadata(false));
        KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(RibbonBar), new FrameworkPropertyMetadata(KeyboardNavigationMode.Local));
        KeyboardNavigation.TabNavigationProperty.OverrideMetadata(typeof(RibbonBar), new FrameworkPropertyMetadata(KeyboardNavigationMode.Local));
    }

    protected virtual void OnLaunchDialog()
    {
        RoutedEventArgs e = new RoutedEventArgs();
        e.RoutedEvent = LaunchDialogEvent;
        RaiseEvent(e);
    }

    public override void OnApplyTemplate()
    {
        if (m_DialogLauncherButton != null)
        {
            m_DialogLauncherButton.Click -= LauncherClick;
        }
        m_DialogLauncherButton = GetTemplateChild("PART_DialogLauncher") as ButtonDropDown;
        m_Border = GetTemplateChild("PART_RibbonBarBorder") as RibbonBorder;
        m_Title = GetTemplateChild("PART_RibbonBarTitle") as RibbonBorder;
        m_ButtonPanel = GetTemplateChild("PART_RibbonBarPanel") as ButtonPanel;
        if (m_DialogLauncherButton != null)
        {
            m_DialogLauncherButton.Click += LauncherClick;
        }
        base.OnApplyTemplate();
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        if (m_Border != null)
        {
            m_Border.BorderState = eRibbonBarRenderingState.Hover;
        }
        if (m_Title != null)
        {
            m_Title.BorderState = eRibbonBarRenderingState.Hover;
        }
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        if (m_Border != null)
        {
            m_Border.BorderState = eRibbonBarRenderingState.Normal;
        }
        if (m_Title != null)
        {
            m_Title.BorderState = eRibbonBarRenderingState.Normal;
        }
        base.OnMouseLeave(e);
    }

    [AttachedPropertyBrowsableForChildren]
    public static eAutoSizeHint GetMinAutoSizeHint(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (eAutoSizeHint)element.GetValue(MinAutoSizeHintProperty);
    }

    public static void SetMinAutoSizeHint(UIElement element, eAutoSizeHint part)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(MinAutoSizeHintProperty, part);
    }

    private static void OnMinAutoSizeHintChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement reference && VisualTreeHelper.GetParent(reference) is ButtonPanel buttonPanel)
        {
            buttonPanel.InvalidateMeasure();
        }
    }

    private static bool IsMinAutoSizeHintValid(object o)
    {
        eAutoSizeHint hint = (eAutoSizeHint)o;
        if (hint != eAutoSizeHint.NoAutoSize && hint != eAutoSizeHint.Medium && hint != eAutoSizeHint.Small)
        {
            return false;
        }
        return true;
    }
}
