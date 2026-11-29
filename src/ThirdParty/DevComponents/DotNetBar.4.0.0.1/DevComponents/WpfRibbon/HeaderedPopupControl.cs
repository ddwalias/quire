#nullable disable
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class HeaderedPopupControl
{
    [MirrorVerified("Release IL")]
    public HeaderedPopupControl() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HeaderProperty;

    [MirrorVerified("Release IL")]
    public object Header { get => base.GetValue(HeaderProperty); set => base.SetValue(HeaderProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HeaderTemplateProperty;

    [MirrorVerified("Release IL")]
    public DataTemplate HeaderTemplate { get => (DataTemplate)base.GetValue(HeaderTemplateProperty); set => base.SetValue(HeaderTemplateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HeaderTemplateSelectorProperty;

    [MirrorVerified("Release IL")]
    public DataTemplateSelector HeaderTemplateSelector { get => (DataTemplateSelector)base.GetValue(HeaderTemplateSelectorProperty); set => base.SetValue(HeaderTemplateSelectorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HasHeaderProperty;

    [MirrorVerified("Release IL")]
    public bool HasHeader => (bool)base.GetValue(HasHeaderProperty);

    [MirrorVerified("Release IL")]
    internal static readonly DependencyPropertyKey HasHeaderPropertyKey;

    [MirrorVerified("Release IL")]
    private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        HeaderedPopupControl headeredPopupControl = (HeaderedPopupControl)(object)d;
        ((DependencyObject)headeredPopupControl).SetValue(HasHeaderPropertyKey, (object)(e.NewValue != null));
        headeredPopupControl.OnHeaderChanged(e.OldValue, e.NewValue);
    }

    [MirrorVerified("Release IL")]
    protected virtual void OnHeaderChanged(object oldHeader, object newHeader)
    {
        if (oldHeader != null)
        {
            RemoveLogicalChild(oldHeader);
        }
        if (newHeader != null)
        {
            AddLogicalChild(newHeader);
        }
    }

    [MirrorVerified("Release IL")]
    static HeaderedPopupControl()
    {
                        HeaderProperty = HeaderedContentControl.HeaderProperty.AddOwner(typeof(HeaderedPopupControl), new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)OnHeaderChanged));
        HeaderTemplateProperty = HeaderedContentControl.HeaderTemplateProperty.AddOwner(typeof(HeaderedPopupControl));
        HasHeaderPropertyKey = DependencyProperty.RegisterReadOnly("HasHeader", typeof(bool), typeof(HeaderedPopupControl), new FrameworkPropertyMetadata((object)false));
        HasHeaderProperty = HasHeaderPropertyKey.DependencyProperty;
        HeaderTemplateSelectorProperty = HeaderedContentControl.HeaderTemplateSelectorProperty.AddOwner(typeof(HeaderedPopupControl), new FrameworkPropertyMetadata(null));
    }
}
