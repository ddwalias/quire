#nullable disable
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class AutoHidePanel
{
    [MirrorVerified("Release IL")]
    public AutoHidePanel() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TabOrientationProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey TabOrientationPropertyKey;

    [MirrorVerified("Release IL")]
    public Orientation TabOrientation { get => (Orientation)base.GetValue(TabOrientationProperty); internal set => base.SetValue(TabOrientationPropertyKey, value); }

    public static readonly DependencyProperty IsBeginGroupProperty;

    static AutoHidePanel()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(AutoHidePanel), new FrameworkPropertyMetadata(typeof(AutoHidePanel)));
        TabOrientationPropertyKey = DependencyProperty.RegisterReadOnly("TabOrientation", typeof(Orientation), typeof(AutoHidePanel), new FrameworkPropertyMetadata(Orientation.Horizontal));
        TabOrientationProperty = TabOrientationPropertyKey.DependencyProperty;
        IsBeginGroupProperty = DependencyProperty.RegisterAttached("IsBeginGroup", typeof(bool), typeof(AutoHidePanel), new PropertyMetadata(false));
    }

    public static bool GetIsBeginGroup(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (bool)((DependencyObject)element).GetValue(IsBeginGroupProperty);
    }

    public static void SetIsBeginGroup(UIElement element, bool doc)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(IsBeginGroupProperty, doc);
    }
}
