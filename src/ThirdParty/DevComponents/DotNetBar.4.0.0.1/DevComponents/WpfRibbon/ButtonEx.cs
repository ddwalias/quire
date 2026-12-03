#nullable disable
using System.Windows;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ButtonEx
{
    [MirrorVerified("Release IL")]
    static ButtonEx()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ButtonEx), new FrameworkPropertyMetadata(typeof(ButtonEx)));
        IsDefaultProperty = DependencyProperty.Register("IsDefault", typeof(bool), typeof(ButtonEx), new FrameworkPropertyMetadata(false, OnIsDefaultChanged));
        IsCancelProperty = DependencyProperty.Register("IsCancel", typeof(bool), typeof(ButtonEx), new FrameworkPropertyMetadata(false, OnIsCancelChanged));
        EventManager.RegisterClassHandler(typeof(ButtonEx), ButtonDropDown.PreviewClickInternalEvent, new RoutedEventHandler(OnButtonDropDownPreviewClick));
        EventManager.RegisterClassHandler(typeof(ButtonEx), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseButtonDown));
        EventManager.RegisterClassHandler(typeof(ButtonEx), Mouse.MouseUpEvent, new MouseButtonEventHandler(OnMouseButtonUp));
        EventManager.RegisterClassHandler(typeof(ButtonEx), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
        EventManager.RegisterClassHandler(typeof(ButtonEx), BasePopupControl.IsSelectedChangedEvent, new RoutedPropertyChangedEventHandler<bool>(OnIsSelectedChanged));
        InputMethod.IsInputMethodSuspendedProperty.OverrideMetadata(typeof(ButtonEx), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));
    }

    [MirrorVerified("Release IL")]
    public ButtonEx()
    {
        m_PopupHandler = new ParentPopupControlImpl(this);
        m_PopupHandler.InternalMenuModeChanged += PopupHandlerMenuModeChanged;
    }

    [MirrorVerified("Release IL")]
    private void PopupHandlerMenuModeChanged(object sender, EventArgs e) => OnInternalMenuModeChanged(e);

    [MirrorVerified("Release IL")]
    protected override DependencyObject GetContainerForItemOverride() => new ButtonDropDown();

    [MirrorVerified("Release IL")]
    private ParentPopupControlImpl m_PopupHandler;

    [MirrorVerified("Release IL")]
    private void OnSelectedChanged(object sender, RoutedPropertyChangedEventArgs<bool> e) => m_PopupHandler.OnIsSelectedChanged(sender, e);

    [MirrorVerified("Release IL")]
    private static void OnButtonDropDownPreviewClick(object sender, RoutedEventArgs e) => ParentPopupControlImpl.OnButtonDropDownPreviewClick(sender, e);

    [MirrorVerified("Release IL")]
    private static void OnMouseButtonDown(object sender, MouseButtonEventArgs e) => ((ButtonEx)sender).InternalMouseButtonDown(e);

    [MirrorVerified("Release IL")]
    protected virtual void InternalMouseButtonDown(MouseButtonEventArgs e) => m_PopupHandler.ClosePopupOnMouseEvent(e);

    [MirrorVerified("Release IL")]
    private static void OnMouseButtonUp(object sender, MouseButtonEventArgs e) => ((ButtonEx)sender).InternalMouseButtonUp(e);

    [MirrorVerified("Release IL")]
    private static void OnLostMouseCapture(object sender, MouseEventArgs e) => ParentPopupControlImpl.OnLostMouseCapture(sender, e);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsCancelProperty;

    [MirrorVerified("Release IL")]
    public bool IsCancel { get => (bool)base.GetValue(IsCancelProperty); set => base.SetValue(IsCancelProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsDefaultProperty;

    [MirrorVerified("Release IL")]
    public bool IsDefault { get => (bool)base.GetValue(IsDefaultProperty); set => base.SetValue(IsDefaultProperty, value); }

    [MirrorVerified("Release IL")]
    internal ButtonDropDown CurrentSelection => m_PopupHandler.CurrentSelection;

    [MirrorVerified("Release IL")]
    bool IPopupParentControl.IsPopupMode
    {
        get
        {
            return m_PopupHandler.IsPopupMode;
        }
        set
        {
            m_PopupHandler.IsPopupMode = value;
        }
    }

    [MirrorVerified("Release IL")]
    bool IPopupParentControl.QueryMouseCapturePopupClose(DependencyObject sourceObject) => true;

    [MirrorVerified("Release IL")]
    private static void OnIsDefaultChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonEx element = d as ButtonEx;
        if ((bool)e.NewValue)
        {
            AccessKeyManager.Register("\r", element);
        }
        else
        {
            AccessKeyManager.Unregister("\r", element);
        }
    }

    [MirrorVerified("Release IL")]
    private static void OnIsCancelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonEx element = d as ButtonEx;
        if ((bool)e.NewValue)
        {
            AccessKeyManager.Register("\u001b", element);
        }
        else
        {
            AccessKeyManager.Unregister("\u001b", element);
        }
    }

    [MirrorVerified("Release IL")]
    protected override void SetPopupMode(bool popupMode)
    {
        IPopupParentControl popupParent = this;
        if (popupParent.IsPopupMode != popupMode)
        {
            popupParent.IsPopupMode = popupMode;
        }
    }

    [MirrorVerified("Release IL")]
    protected override bool IsItemItsOwnContainerOverride(object item)
    {
        if (item is ButtonDropDown)
        {
            return true;
        }
        return false;
    }

    [MirrorVerified("Release IL")]
    private static void OnIsSelectedChanged(object sender, RoutedPropertyChangedEventArgs<bool> e)
    {
        ButtonEx buttonEx = (ButtonEx)sender;
        if (buttonEx != null)
        {
            buttonEx.OnSelectedChanged(sender, e);
        }
    }

    [MirrorVerified("Release IL")]
    protected virtual void InternalMouseButtonUp(MouseButtonEventArgs e)
    {
        if (e.OriginalSource is FrameworkElement frameworkElement && (frameworkElement == this || (object)frameworkElement.TemplatedParent == this))
        {
            return;
        }
        m_PopupHandler.ClosePopupOnMouseEvent(e);
    }

    [MirrorVerified("Release IL")]
    protected internal virtual void OnInternalMenuModeChanged(EventArgs e)
    {
        if (!m_PopupHandler.IsPopupMode && IsPopupOpen)
        {
            IsPopupOpen = false;
        }
    }

    [MirrorVerified("Release IL")]
    protected override eButtonRenderingState GetBorderRenderState()
    {
        eButtonRenderingState state = base.GetBorderRenderState();
        if (IsKeyboardFocusWithin && (state == eButtonRenderingState.CheckedHover || state == eButtonRenderingState.Hover))
        {
            Rect rect = new Rect(default(Point), RenderSize);
            if ((!IsMouseOver || !rect.Contains(Mouse.GetPosition(this))) && !IsHighlighted)
            {
                state = eButtonRenderingState.Normal;
            }
        }
        return state;
    }
}
