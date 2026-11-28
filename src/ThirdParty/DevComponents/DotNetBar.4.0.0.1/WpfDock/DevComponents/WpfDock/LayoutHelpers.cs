#nullable disable
using System;
using System.Windows;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

internal partial class LayoutHelpers
{
    [MirrorVerified("Release IL")]
    public static bool IsZero(double value) => Math.Abs(value) < 2.220446049250313E-15;

    [MirrorVerified("Release IL")]
    public static bool IsClose(double val1, double val2) => Math.Abs(val1 - val2) < 1.0;

    [MirrorVerified("Release IL")]
    public LayoutHelpers() { }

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
        return new Rect(r.Left + thick.Left, r.Top + thick.Top, Math.Max(0.0, (double)(r.Width - thick.Left - thick.Right)), Math.Max(0.0, (double)(r.Height - thick.Top - thick.Bottom)));
    }

    public static Size GetThicknessSize(Thickness t)
    {
        return new Size(t.Left + t.Right, t.Top + t.Bottom);
    }

    public static CornerRadius DeflateCornerRadius(CornerRadius cr, double d)
    {
        CornerRadius result = new CornerRadius(0.0);
        if (cr.BottomLeft > 0.0)
        {
            result.BottomLeft = Math.Max(0.0, cr.BottomLeft - d);
        }
        if (cr.BottomRight > 0.0)
        {
            result.BottomRight = Math.Max(0.0, cr.BottomRight - d);
        }
        if (cr.TopLeft > 0.0)
        {
            result.TopLeft = Math.Max(0.0, cr.TopLeft - d);
        }
        if (cr.TopRight > 0.0)
        {
            result.TopRight = Math.Max(0.0, cr.TopRight - d);
        }
        return result;
    }

    public static void CreateGeometry(StreamGeometryContext ctx, Rect rect, RadiusDescription rd)
    {
        Point startPoint = new Point(rect.X, rect.Y + rd.TopLeft.Y);
        Point point = new Point(rect.X + rd.TopLeft.X, rect.Y);
        Point point2 = new Point(rect.Right - rd.TopRight.X, rect.Y);
        Point point3 = new Point(rect.Right, rect.Y + rd.TopRight.Y);
        Point point4 = new Point(rect.Right, rect.Bottom - rd.BottomRight.Y);
        Point point5 = new Point(rect.Right - rd.BottomRight.X, rect.Bottom);
        Point point6 = new Point(rd.BottomLeft.X, rect.Bottom);
        Point point7 = new Point(rect.X, rect.Bottom - rd.BottomLeft.Y);
        if (startPoint.Y > point6.Y)
        {
            startPoint.Y = rect.Y + rect.Height / 2.0;
            point7.Y = startPoint.Y;
        }
        if (point.X > point2.X)
        {
            point.X = rect.X + rect.Width / 2.0;
            point2.X = point.X;
        }
        if (point3.Y > point4.Y)
        {
            point3.Y = rect.Y + rect.Height / 2.0;
            point4.Y = point3.Y;
        }
        if (point6.X > point5.X)
        {
            point6.X = rect.X + rect.Width / 2.0;
            point5.X = point6.X;
        }
        ctx.BeginFigure(startPoint, isFilled: true, isClosed: true);
        Size size = new Size(Math.Max(point.X - rect.X, 0.0), Math.Max(0.0, startPoint.Y - rect.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(point, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(point2, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, rect.Right - point2.X), Math.Max(0.0, point3.Y - rect.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(point3, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(point4, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, rect.Right - point5.X), Math.Max(0.0, rect.Bottom - point4.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(point5, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(point6, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, point6.X - rect.X), Math.Max(0.0, rect.Bottom - point7.Y));
        if (!IsZero(size))
        {
            ctx.ArcTo(point7, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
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
        Point point = new Point(0.0, 0.0);
        point = matrixTransform.Transform(point);
        Point point2 = new Point(96.0, 96.0);
        point2 = matrixTransform.Transform(point2);
        result.X = point2.X - point.X;
        result.Y = point2.Y - point.Y;
        return result;
    }

    public static Rect GetBounds(UIElement elem, UIElement referenceParent)
    {
        Point point = elem.PointToScreen(new Point(0.0, 0.0));
        point = referenceParent.PointFromScreen(point);
        Point location = point;
        return new Rect(location, new Size(Math.Ceiling(elem.RenderSize.Width), Math.Ceiling(elem.RenderSize.Height)));
    }

    internal static void NormalizeMeasureBounds(ref Size arrangeBounds)
    {
        if (double.IsPositiveInfinity(arrangeBounds.Width))
        {
            arrangeBounds.Width = 0.0;
        }
        if (double.IsPositiveInfinity(arrangeBounds.Height))
        {
            arrangeBounds.Height = 0.0;
        }
    }

    partial struct RadiusDescription
    {
        public Point TopLeft;

        public Point TopRight;

        public Point BottomLeft;

        public Point BottomRight;

        public RadiusDescription(CornerRadius rad, Thickness border, bool isOutterBorder)
        {
            double leftHalf = border.Left * 0.5;
            double rightHalf = border.Right * 0.5;
            double topHalf = border.Top * 0.5;
            double bottomHalf = border.Bottom * 0.5;
            TopLeft = new Point(0.0, 0.0);
            TopRight = new Point(0.0, 0.0);
            BottomLeft = new Point(0.0, 0.0);
            BottomRight = new Point(0.0, 0.0);
            if (isOutterBorder)
            {
                if (!IsZero(rad.TopLeft))
                {
                    TopLeft = new Point(rad.TopLeft + topHalf, rad.TopLeft + leftHalf);
                }
                if (!IsZero(rad.TopRight))
                {
                    TopRight = new Point(rad.TopRight + topHalf, rad.TopRight + rightHalf);
                }
                if (!IsZero(rad.BottomLeft))
                {
                    BottomLeft = new Point(rad.BottomLeft + bottomHalf, rad.BottomLeft + leftHalf);
                }
                if (!IsZero(rad.BottomRight))
                {
                    BottomRight = new Point(rad.BottomRight + bottomHalf, rad.BottomRight + rightHalf);
                }
            }
            else
            {
                TopLeft = new Point(Math.Max(0.0, rad.TopLeft - topHalf), Math.Max(0.0, rad.TopLeft - leftHalf));
                TopRight = new Point(Math.Max(0.0, rad.TopRight - topHalf), Math.Max(0.0, rad.TopRight - rightHalf));
                BottomLeft = new Point(Math.Max(0.0, rad.BottomLeft - bottomHalf), Math.Max(0.0, rad.BottomLeft - leftHalf));
                BottomRight = new Point(Math.Max(0.0, rad.BottomRight - bottomHalf), Math.Max(0.0, rad.BottomRight - rightHalf));
            }
        }
    }
}
