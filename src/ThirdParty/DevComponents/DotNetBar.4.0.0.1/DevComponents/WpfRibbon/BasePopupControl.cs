#nullable disable
using System.Windows;
using System.Windows.Input;
using System;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class BasePopupControl
{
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
    private static void OnMouseButtonDown(object sender, MouseButtonEventArgs e) => ((BasePopupControl)sender).InternalMouseButtonDown(e);

    [MirrorVerified("Release IL")]
    protected virtual void InternalMouseButtonDown(MouseButtonEventArgs e) => m_PopupHandler.ClosePopupOnMouseEvent(e);

    [MirrorVerified("Release IL")]
    private static void OnMouseButtonUp(object sender, MouseButtonEventArgs e) => ((BasePopupControl)sender).InternalMouseButtonUp(e);

    [MirrorVerified("Release IL")]
    protected virtual void InternalMouseButtonUp(MouseButtonEventArgs e) => m_PopupHandler.ClosePopupOnMouseEvent(e);

    [MirrorVerified("Release IL")]
    private static void OnLostMouseCapture(object sender, MouseEventArgs e) => ParentPopupControlImpl.OnLostMouseCapture(sender, e);

    [MirrorVerified("Release IL")]
    protected internal virtual void OnInternalMenuModeChanged(EventArgs e) { }

    [MirrorVerified("Release IL")]
    internal ButtonDropDown CurrentSelection => m_PopupHandler.CurrentSelection;

    [MirrorVerified("Release IL")]
    internal static readonly RoutedEvent IsSelectedChangedEvent;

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
    private static void OnIsSelectedChanged(object sender, RoutedPropertyChangedEventArgs<bool> e)
    {
        BasePopupControl popup = (BasePopupControl)sender;
        if (popup != null)
        {
            popup.OnSelectedChanged(sender, e);
        }
    }

    [MirrorVerified("Release IL")]
    bool IPopupParentControl.QueryMouseCapturePopupClose(DependencyObject sourceObject)
    {
        return true;
    }

    [MirrorVerified("Release IL")]
    public BasePopupControl()
    {
        m_PopupHandler = new ParentPopupControlImpl(this);
        m_PopupHandler.InternalMenuModeChanged += PopupHandlerMenuModeChanged;
    }

    [MirrorVerified("Release IL")]
    static BasePopupControl()
    {
        IsSelectedChangedEvent = EventManager.RegisterRoutedEvent("IsSelectedChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<bool>), typeof(BasePopupControl));
        EventManager.RegisterClassHandler(typeof(BasePopupControl), ButtonDropDown.PreviewClickInternalEvent, new RoutedEventHandler(OnButtonDropDownPreviewClick));
        EventManager.RegisterClassHandler(typeof(BasePopupControl), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseButtonDown));
        EventManager.RegisterClassHandler(typeof(BasePopupControl), Mouse.MouseUpEvent, new MouseButtonEventHandler(OnMouseButtonUp));
        EventManager.RegisterClassHandler(typeof(BasePopupControl), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
        EventManager.RegisterClassHandler(typeof(BasePopupControl), IsSelectedChangedEvent, new RoutedPropertyChangedEventHandler<bool>(OnIsSelectedChanged));
        InputMethod.IsInputMethodSuspendedProperty.OverrideMetadata(typeof(BasePopupControl), new FrameworkPropertyMetadata((object)true, FrameworkPropertyMetadataOptions.Inherits));
    }
}
