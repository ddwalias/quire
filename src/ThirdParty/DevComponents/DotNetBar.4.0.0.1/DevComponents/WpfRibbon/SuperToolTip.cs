#nullable disable
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class SuperToolTip
{
    [MirrorVerified("Release IL")]
    public SuperToolTip() { }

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
    public static readonly DependencyProperty FooterImageProperty;

    [MirrorVerified("Release IL")]
    public object FooterImage { get => base.GetValue(FooterImageProperty); set => base.SetValue(FooterImageProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty FooterProperty;

    [MirrorVerified("Release IL")]
    public object Footer { get => base.GetValue(FooterProperty); set => base.SetValue(FooterProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty FooterTemplateProperty;

    [MirrorVerified("Release IL")]
    public DataTemplate FooterTemplate { get => (DataTemplate)base.GetValue(FooterTemplateProperty); set => base.SetValue(FooterTemplateProperty, value); }

    [MirrorVerified("Release IL")]
    public DataTemplateSelector FooterTemplateSelector { get => (DataTemplateSelector)base.GetValue(HeaderTemplateSelectorProperty); set => base.SetValue(HeaderTemplateSelectorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HasFooterProperty;

    [MirrorVerified("Release IL")]
    public bool HasFooter => (bool)base.GetValue(HasFooterProperty);

    [MirrorVerified("Release IL")]
    internal static readonly DependencyPropertyKey HasHeaderPropertyKey;

    [MirrorVerified("Release IL")]
    internal static readonly DependencyPropertyKey HasFooterPropertyKey;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty FooterTemplateSelectorProperty;

    [MirrorVerified("Release IL")]
    private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        SuperToolTip superToolTip = (SuperToolTip)(object)d;
        ((DependencyObject)superToolTip).SetValue(HasHeaderPropertyKey, (object)(e.NewValue != null));
        superToolTip.OnHeaderChanged(e.OldValue, e.NewValue);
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
    private static void OnFooterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        SuperToolTip superToolTip = (SuperToolTip)(object)d;
        ((DependencyObject)superToolTip).SetValue(HasFooterPropertyKey, (object)(e.NewValue != null));
        superToolTip.OnFooterChanged(e.OldValue, e.NewValue);
    }

    [MirrorVerified("Release IL")]
    protected virtual void OnFooterChanged(object oldFooter, object newFooter)
    {
        if (oldFooter != null)
        {
            RemoveLogicalChild(oldFooter);
        }
        if (newFooter != null)
        {
            AddLogicalChild(newFooter);
        }
    }

    [MirrorVerified("Release IL")]
    static SuperToolTip()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SuperToolTip), new FrameworkPropertyMetadata((object)typeof(SuperToolTip)));
        HeaderProperty = HeaderedContentControl.HeaderProperty.AddOwner(typeof(SuperToolTip), new FrameworkPropertyMetadata((object)null, (PropertyChangedCallback)OnHeaderChanged));
        HeaderTemplateProperty = HeaderedContentControl.HeaderTemplateProperty.AddOwner(typeof(SuperToolTip));
        HasHeaderPropertyKey = DependencyProperty.RegisterReadOnly("HasHeader", typeof(bool), typeof(SuperToolTip), new FrameworkPropertyMetadata((object)false));
        HasHeaderProperty = HasHeaderPropertyKey.DependencyProperty;
        HeaderTemplateSelectorProperty = HeaderedContentControl.HeaderTemplateSelectorProperty.AddOwner(typeof(SuperToolTip), new FrameworkPropertyMetadata(null));
        FooterProperty = DependencyProperty.Register("Footer", typeof(object), typeof(SuperToolTip), new PropertyMetadata((object)null, (PropertyChangedCallback)OnFooterChanged));
        FooterTemplateProperty = DependencyProperty.Register("FooterTemplate", typeof(DataTemplate), typeof(SuperToolTip), new PropertyMetadata((PropertyChangedCallback)null));
        HasFooterPropertyKey = DependencyProperty.RegisterReadOnly("HasFooter", typeof(bool), typeof(SuperToolTip), new FrameworkPropertyMetadata((object)false));
        HasFooterProperty = HasFooterPropertyKey.DependencyProperty;
        FooterTemplateSelectorProperty = DependencyProperty.Register("FooterTemplateSelector", typeof(DataTemplateSelector), typeof(SuperToolTip), new FrameworkPropertyMetadata(null));
        FooterImageProperty = DependencyProperty.Register("FooterImage", typeof(object), typeof(SuperToolTip), new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
    }
}
