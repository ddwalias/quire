#nullable disable
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class LayoutHelpers
{
    [MirrorVerified("Release IL")]
    public static bool IsZero(double value) => Math.Abs(value) < 2.220446049250313E-15;

    [MirrorVerified("Release IL")]
    public static bool IsClose(double val1, double val2) => Math.Abs(val1 - val2) < 1.0;

    [MirrorVerified("Release IL")]
    public LayoutHelpers() { }

    public partial struct RadiusDescription
    {
        public Point TopLeft;

        public Point TopRight;

        public Point BottomLeft;

        public Point BottomRight;

        public RadiusDescription(CornerRadius rad, Thickness border, bool isOutterBorder)
        {
            double left = border.Left * 0.5;
            double right = border.Right * 0.5;
            double top = border.Top * 0.5;
            double bottom = border.Bottom * 0.5;
            TopLeft = new Point(0.0, 0.0);
            TopRight = new Point(0.0, 0.0);
            BottomLeft = new Point(0.0, 0.0);
            BottomRight = new Point(0.0, 0.0);
            if (isOutterBorder)
            {
                if (!IsZero(rad.TopLeft))
                {
                    TopLeft = new Point(rad.TopLeft + top, rad.TopLeft + left);
                }
                if (!IsZero(rad.TopRight))
                {
                    TopRight = new Point(rad.TopRight + top, rad.TopRight + right);
                }
                if (!IsZero(rad.BottomLeft))
                {
                    BottomLeft = new Point(rad.BottomLeft + bottom, rad.BottomLeft + left);
                }
                if (!IsZero(rad.BottomRight))
                {
                    BottomRight = new Point(rad.BottomRight + bottom, rad.BottomRight + right);
                }
            }
            else
            {
                TopLeft = new Point(Math.Max(0.0, rad.TopLeft - top), Math.Max(0.0, rad.TopLeft - left));
                TopRight = new Point(Math.Max(0.0, rad.TopRight - top), Math.Max(0.0, rad.TopRight - right));
                BottomLeft = new Point(Math.Max(0.0, rad.BottomLeft - bottom), Math.Max(0.0, rad.BottomLeft - left));
                BottomRight = new Point(Math.Max(0.0, rad.BottomRight - bottom), Math.Max(0.0, rad.BottomRight - right));
            }
        }
    }

    public static Size AddHorizontal(Size size1, Size size2)
    {
        size1.Width += size2.Width;
        if (size2.Height > size1.Height)
        {
            size1.Height = size2.Height;
        }
        return size1;
    }

    public static Size AddVertical(Size size1, Size size2)
    {
        size1.Height += size2.Height;
        if (size2.Width > size1.Width)
        {
            size1.Width = size2.Width;
        }
        return size1;
    }

    public static bool GreaterThan(double value1, double value2)
    {
        if (value1 > value2)
        {
            return !IsClose(value1, value2);
        }
        return false;
    }

    public static bool IsZero(Size size)
    {
        if (IsZero(size.Width))
        {
            return IsZero(size.Height);
        }
        return false;
    }

    public static Rect DeflateRect(Rect r, Thickness thick)
    {
        // The explicit double casts are required: the IL has conv.r8 after each subtraction.
        return new Rect(r.Left + thick.Left, r.Top + thick.Top, Math.Max(0.0, (double)(r.Width - thick.Left - thick.Right)), Math.Max(0.0, (double)(r.Height - thick.Top - thick.Bottom)));
    }

    public static Size GetThicknessSize(Thickness t)
    {
        return new Size(t.Left + t.Right, t.Top + t.Bottom);
    }

    public static void CreateGeometry(StreamGeometryContext ctx, Rect rect, RadiusDescription rd)
    {
        Point startPoint = new Point(rect.X, rect.Y + rd.TopLeft.Y);
        Point topLeft = new Point(rect.X + rd.TopLeft.X, rect.Y);
        Point topRight = new Point(rect.Right - rd.TopRight.X, rect.Y);
        Point rightTop = new Point(rect.Right, rect.Y + rd.TopRight.Y);
        Point rightBottom = new Point(rect.Right, rect.Bottom - rd.BottomRight.Y);
        Point bottomRight = new Point(rect.Right - rd.BottomRight.X, rect.Bottom);
        Point bottomLeft = new Point(rd.BottomLeft.X, rect.Bottom);
        Point leftBottom = new Point(rect.X, rect.Bottom - rd.BottomLeft.Y);
        if (startPoint.Y > bottomLeft.Y)
        {
            startPoint.Y = rect.Y + rect.Height / 2.0;
            leftBottom.Y = startPoint.Y;
        }
        if (topLeft.X > topRight.X)
        {
            topLeft.X = rect.X + rect.Width / 2.0;
            topRight.X = topLeft.X;
        }
        if (rightTop.Y > rightBottom.Y)
        {
            rightTop.Y = rect.Y + rect.Height / 2.0;
            rightBottom.Y = rightTop.Y;
        }
        if (bottomLeft.X > bottomRight.X)
        {
            bottomLeft.X = rect.X + rect.Width / 2.0;
            bottomRight.X = bottomLeft.X;
        }
        ctx.BeginFigure(startPoint, isFilled: true, isClosed: true);
        Size size = new Size(Math.Max(topLeft.X - rect.X, 0.0), Math.Max(0.0, startPoint.Y - rect.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(topLeft, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(topRight, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, rect.Right - topRight.X), Math.Max(0.0, rightTop.Y - rect.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(rightTop, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(rightBottom, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, rect.Right - bottomRight.X), Math.Max(0.0, rect.Bottom - rightBottom.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(bottomRight, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(bottomLeft, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, bottomLeft.X - rect.X), Math.Max(0.0, rect.Bottom - leftBottom.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(leftBottom, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
    }

    public static bool IsThicknessValid(object value)
    {
        Thickness thickness = (Thickness)value;
        if (thickness.Left >= 0.0 && thickness.Right >= 0.0 && thickness.Top >= 0.0 && thickness.Bottom >= 0.0)
        {
            if (double.IsNaN(thickness.Left) || double.IsNaN(thickness.Right) || double.IsNaN(thickness.Top) || double.IsNaN(thickness.Bottom))
            {
                return false;
            }
            if (double.IsPositiveInfinity(thickness.Left) || double.IsPositiveInfinity(thickness.Right) || double.IsPositiveInfinity(thickness.Top) || double.IsPositiveInfinity(thickness.Bottom))
            {
                return false;
            }
            if (!double.IsNegativeInfinity(thickness.Left) && !double.IsNegativeInfinity(thickness.Right) && !double.IsNegativeInfinity(thickness.Top) && !double.IsNegativeInfinity(thickness.Bottom))
            {
                return true;
            }
        }
        return false;
    }

    public static bool IsEmpty(Thickness t)
    {
        if (IsThicknessValid(t))
        {
            if (IsZero(t.Bottom) && IsZero(t.Left) && IsZero(t.Right) && IsZero(t.Top))
            {
                return true;
            }
            return false;
        }
        return true;
    }

    public static bool IsEmpty(Rect r)
    {
        if (!IsZero(r.Width) || !IsZero(r.Height))
        {
            return r.IsEmpty;
        }
        return true;
    }

    public static bool IsEmpty(Size s)
    {
        if (!IsZero(s.Width) || !IsZero(s.Height))
        {
            return s.IsEmpty;
        }
        return true;
    }

    public static bool IsEmpty(Point p)
    {
        if (IsZero(p.X))
        {
            return IsZero(p.Y);
        }
        return false;
    }

    public static Point GetResolution(Visual visual)
    {
        Point result = new Point(120.0, 120.0);
        PresentationSource presentationSource = PresentationSource.FromVisual(visual);
        if (presentationSource == null)
        {
            return result;
        }
        MatrixTransform matrixTransform = new MatrixTransform(presentationSource.CompositionTarget.TransformToDevice);
        Point origin = new Point(0.0, 0.0);
        origin = matrixTransform.Transform(origin);
        Point unit = new Point(96.0, 96.0);
        unit = matrixTransform.Transform(unit);
        result.X = unit.X - origin.X;
        result.Y = unit.Y - origin.Y;
        return result;
    }

    public static FrameworkElement GetElementAt(FrameworkElement elem, Point screenLocation)
    {
        if (elem is ItemsControl)
        {
            return GetElementAt(elem as ItemsControl, screenLocation);
        }
        if (elem is Panel)
        {
            return GetElementAt(elem as Panel, screenLocation);
        }
        return null;
    }

    public static FrameworkElement GetElementAt(ItemsControl ic, Point screenLocation)
    {
        foreach (object item in (IEnumerable)ic.Items)
        {
            if (!(item is FrameworkElement))
            {
                continue;
            }
            FrameworkElement element = item as FrameworkElement;
            Point location = element.PointFromScreen(screenLocation);
            Rect bounds = new Rect(element.RenderSize);
            if (!bounds.Contains(location))
            {
                continue;
            }
            if (element is ButtonDropDown)
            {
                return element;
            }
            if (element is Panel)
            {
                FrameworkElement found = GetElementAt(element as Panel, screenLocation);
                if (found != null)
                {
                    return found;
                }
                continue;
            }
            if (element is ItemsControl)
            {
                FrameworkElement found = GetElementAt(element as ItemsControl, screenLocation);
                if (found != null)
                {
                    return found;
                }
                continue;
            }
            return element;
        }
        return null;
    }

    public static FrameworkElement GetElementAt(Panel panel, Point screenLocation)
    {
        foreach (UIElement child in panel.Children)
        {
            Point location = child.PointFromScreen(screenLocation);
            Rect bounds = new Rect(child.RenderSize);
            if (!bounds.Contains(location))
            {
                continue;
            }
            if (child is ButtonDropDown)
            {
                return child as FrameworkElement;
            }
            if (child is Panel)
            {
                FrameworkElement found = GetElementAt(child as Panel, screenLocation);
                if (found != null)
                {
                    return found;
                }
                continue;
            }
            if (child is ItemsControl)
            {
                FrameworkElement found = GetElementAt(child as ItemsControl, screenLocation);
                if (found != null)
                {
                    return found;
                }
                continue;
            }
            return child as FrameworkElement;
        }
        return null;
    }
}
