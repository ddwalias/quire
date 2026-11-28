using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows;

namespace Quire.Controls;

public partial class FlexingStackPanel
{
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(FlexingStackPanel), new PropertyMetadata((object)Orientation.Horizontal));

    public static readonly DependencyProperty SizeTypeProperty = DependencyProperty.RegisterAttached("SizeType", typeof(SizeType), typeof(FlexingStackPanel), new PropertyMetadata((object)SizeType.FullSize));

    public global::System.Windows.Controls.Orientation Orientation
    {
        get => (global::System.Windows.Controls.Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static void SetSizeType(UIElement element, SizeType value)
    {
        element.SetValue(SizeTypeProperty, value);
    }

    public static SizeType GetSizeType(UIElement element)
    {
        return (SizeType)element.GetValue(SizeTypeProperty);
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad keeps the Where(...) result on the evaluation stack across statements (dup/ldloc without a local); Roslyn cannot emit that")]
    protected override Size MeasureOverride(Size availableSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private static T Max<T>(params T[] args)
    {
        return args.Max();
    }

    private static Size GetMinSize(IEnumerable<UIElement> children, bool isHorizontal)
    {
        Size result = default;
        foreach (FrameworkElement child in children)
        {
            if (child.Visibility != Visibility.Collapsed)
            {
                if (isHorizontal)
                {
                    result.Width += child.MinWidth;
                }
                else
                {
                    result.Height += child.MinHeight;
                }
            }
        }
        return result;
    }

    private static Size SubtractSize(Size size1, Size size2, bool isHorizontal)
    {
        if (isHorizontal)
        {
            if (size1.Width >= size2.Width)
            {
                size1.Width -= size2.Width;
            }
            else
            {
                size1.Width = 0.0;
            }
        }
        else if (size1.Height >= size2.Height)
        {
            size1.Height -= size2.Height;
        }
        else
        {
            size1.Height = 0.0;
        }
        return size1;
    }

    private static Size Measure(IEnumerable<UIElement> children, Size availableSize, bool isHorizontal)
    {
        Size result = default;
        foreach (UIElement child in children)
        {
            child.Measure(availableSize);
            Size desiredSize = child.DesiredSize;
            if (isHorizontal)
            {
                result.Height = Math.Max(result.Height, desiredSize.Height);
                result.Width += desiredSize.Width;
            }
            else
            {
                result.Height += desiredSize.Height;
                result.Width = Math.Max(result.Width, desiredSize.Width);
            }
            availableSize = SubtractSize(availableSize, desiredSize, isHorizontal);
        }
        return result;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Rect finalRect = new Rect(finalSize);
        bool flag = Orientation == Orientation.Horizontal;
        IEnumerable<UIElement> enumerable = InternalChildren.Cast<UIElement>();
        double strechLenght = GetStrechLenght(enumerable, finalSize, flag);
        double num = 0.0;
        foreach (UIElement item in enumerable)
        {
            if (flag)
            {
                finalRect.X += num;
                num = GetSizeType(item) == SizeType.Stretch ? strechLenght : item.DesiredSize.Width;
                finalRect.Width = num;
                finalRect.Height = item.DesiredSize.Height;
            }
            else
            {
                finalRect.Y += num;
                num = GetSizeType(item) == SizeType.Stretch ? strechLenght : item.DesiredSize.Height;
                finalRect.Height = num;
                finalRect.Width = item.DesiredSize.Width;
            }

            item.Arrange(finalRect);
        }

        return finalSize;
    }

    private double GetStrechLenght(IEnumerable<UIElement> children, Size finalSize, bool isHorizontal)
    {
        int num = children.Count((UIElement element) => GetSizeType(element) == SizeType.Stretch);
        IEnumerable<UIElement> source = children.Where((UIElement element) => GetSizeType(element) != SizeType.Stretch);
        if (isHorizontal)
        {
            return (finalSize.Width - source.Sum((UIElement element) =>
            {
                Size desiredSize = element.DesiredSize;
                return desiredSize.Width;
            })) / (double)num;
        }
        return (finalSize.Height - source.Sum((UIElement element) =>
        {
            Size desiredSize = element.DesiredSize;
            return desiredSize.Height;
        })) / (double)num;
    }

}
