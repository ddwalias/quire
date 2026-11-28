#nullable disable
using System.Windows;
using System.Windows.Media;
using System;
using System.Windows.Controls;
using System.Windows.Documents;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Primitives;

internal partial class AutoHideAdorner
{
    [MirrorVerified("Release IL")]
    public AutoHideAdorner(DockSite adornedElement) : base(adornedElement) { }

    [MirrorVerified("Release IL")]
    protected override Visual GetVisualChild(int index) => Children[index];

    [MirrorVerified("Release IL")]
    internal static bool IsDoubleFiniteOrNaN(object o) => !double.IsInfinity((double)o);

    [MirrorVerified("Release IL")]
    internal static bool IsDoubleFiniteOrNaN(double d) => !double.IsInfinity(d);

    [MirrorVerified("Release IL")]
    protected override int VisualChildrenCount => Children.Count;

    [MirrorVerified("Release IL")]
    private static void PositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement reference && VisualTreeHelper.GetParent(reference) is AutoHideAdorner autoHideAdorner)
        {
            autoHideAdorner.InvalidateArrange();
        }
    }

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static double GetTop(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (double)((DependencyObject)element).GetValue(TopProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetTop(UIElement element, double length)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(TopProperty, (object)length);
    }

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static double GetLeft(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (double)((DependencyObject)element).GetValue(LeftProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetLeft(UIElement element, double length)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(LeftProperty, (object)length);
    }

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static double GetRight(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (double)((DependencyObject)element).GetValue(RightProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetRight(UIElement element, double length)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(RightProperty, (object)length);
    }

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static double GetBottom(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (double)((DependencyObject)element).GetValue(BottomProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetBottom(UIElement element, double length)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(BottomProperty, (object)length);
    }

    [MirrorVerified("Release IL")]
    public UIElementCollection Children
    {
        get
        {
            if (m_Children == null)
            {
                m_Children = new UIElementCollection(this, this);
            }

            return m_Children;
        }
    }
}
