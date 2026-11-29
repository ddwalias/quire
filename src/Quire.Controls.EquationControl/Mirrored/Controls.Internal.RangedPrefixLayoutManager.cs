using System;
using System.Windows;
using Quire.EquationEditor.Tree;

namespace Quire.Controls.Internal;

public partial class RangedPrefixLayoutManager
{
    private const double PRINCIPAL_LEFT_PADDING = 2d;
    private const double RANGEBOUND_VERTICAL_PADDING = 1d;
    private const double RANGEBOUND_HORIZONTAL_PADDING = 3d;

    public Rect LowerRangeBoundRect => _childItems[0].Rect;

    public Rect UpperRangeBoundRect => _childItems[1].Rect;

    public Rect PrincipalOperandRect => _childItems[2].Rect;

    public Rect OperatorSymbolRect => _operatorPartItems[0].Rect;

    public RangedPrefixLayoutManager(LayoutItem[] childItems, LayoutItem[] operatorPartItems)
        : base(childItems, operatorPartItems)
    {
        MathNodeDescriptor descriptor = DefaultDescriptorTable.Default["SUMMATION"];
        if (_childItems.Length != descriptor.ChildCount)
        {
            throw new ArgumentException("wrong number of child sizes", "childItems");
        }

        if (_operatorPartItems.Length != descriptor.NavigablePartCount)
        {
            throw new ArgumentException("wrong number of operator part sizes", "operatorPartItems");
        }
    }

    public override void Arrange()
    {
        double upperTop = ChildItems[2].TextBaselineOffset - _operatorPartItems[0].TextBaselineOffset - 1.0 - UpperRangeBoundRect.Height;
        if (upperTop < 0.0)
        {
            upperTop = 0.0;
        }

        Point p1 = new Point(0.0, upperTop);
        Point p2 = new Point(0.0, upperTop + UpperRangeBoundRect.Height + 1.0);
        Point p3 = new Point(0.0, p2.Y + OperatorSymbolRect.Height + 1.0);
        double rangeWidth = Math.Max(UpperRangeBoundRect.Width, LowerRangeBoundRect.Width);
        // Written as if/else: the equivalent conditional compiles to a different branch shape than Mathcad's IL.
        double operatorLeft;
        if (rangeWidth > OperatorSymbolRect.Width)
        {
            operatorLeft = rangeWidth + 6.0;
        }
        else
        {
            operatorLeft = OperatorSymbolRect.Width + 2.0;
        }

        p1.X = (operatorLeft - UpperRangeBoundRect.Width) / 2.0;
        p2.X = (operatorLeft - OperatorSymbolRect.Width) / 2.0;
        p3.X = (operatorLeft - LowerRangeBoundRect.Width) / 2.0;
        _childItems[0].Rect.Location = p3;
        _operatorPartItems[0].Rect.Location = p2;
        _childItems[1].Rect.Location = p1;
        double principalX = operatorLeft;
        double principalY = OperatorSymbolRect.Top + _operatorPartItems[0].TextBaselineOffset - _childItems[2].TextBaselineOffset;
        Point p8 = new Point(principalX, principalY);
        _childItems[2].Rect.Location = p8;
        _baseline = OperatorSymbolRect.Top + _operatorPartItems[0].TextBaselineOffset;
    }

    public override void FindClosestChild(Point hitPoint, out LayoutChildType childType, out int childIndex, out Direction childSideHit)
    {
        for (int i = 0; i < _childItems.Length; i++)
        {
            if (_childItems[i].Rect.Contains(hitPoint))
            {
                childType = LayoutChildType.Child;
                childIndex = i;
                childSideHit = Direction.Indeterminate;
                return;
            }
        }

        for (int j = 0; j < _operatorPartItems.Length; j++)
        {
            if (_operatorPartItems[j].Rect.Contains(hitPoint))
            {
                childType = LayoutChildType.OperatorPart;
                childIndex = j;
                childSideHit = Direction.Indeterminate;
                return;
            }
        }

        Rect bounds = new Rect(new Point(0.0, 0.0), DesiredSize);
        if (hitPoint.X < bounds.Left || (hitPoint.X < OperatorSymbolRect.Left && hitPoint.Y > UpperRangeBoundRect.Bottom && hitPoint.Y < LowerRangeBoundRect.Top))
        {
            childType = LayoutChildType.OperatorPart;
            childIndex = 0;
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X < UpperRangeBoundRect.Left && hitPoint.Y >= UpperRangeBoundRect.Top && hitPoint.Y <= UpperRangeBoundRect.Bottom)
        {
            childType = LayoutChildType.Child;
            childIndex = 1;
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X < LowerRangeBoundRect.Left && hitPoint.Y >= LowerRangeBoundRect.Top && hitPoint.Y <= LowerRangeBoundRect.Bottom)
        {
            childType = LayoutChildType.Child;
            childIndex = 0;
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.Y < UpperRangeBoundRect.Top && hitPoint.X >= UpperRangeBoundRect.Left && hitPoint.X <= UpperRangeBoundRect.Right)
        {
            childType = LayoutChildType.Child;
            childIndex = 1;
            childSideHit = Direction.Up;
            return;
        }

        if (hitPoint.Y > LowerRangeBoundRect.Bottom && hitPoint.X >= LowerRangeBoundRect.Left && hitPoint.X <= LowerRangeBoundRect.Right)
        {
            childType = LayoutChildType.Child;
            childIndex = 0;
            childSideHit = Direction.Down;
            return;
        }

        if (hitPoint.X > OperatorSymbolRect.Right && hitPoint.X <= PrincipalOperandRect.Left && hitPoint.Y > UpperRangeBoundRect.Bottom && hitPoint.Y < LowerRangeBoundRect.Top)
        {
            childType = LayoutChildType.Child;
            childIndex = 2;
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X > PrincipalOperandRect.Right && hitPoint.Y > UpperRangeBoundRect.Bottom && hitPoint.Y < LowerRangeBoundRect.Top)
        {
            childType = LayoutChildType.Child;
            childIndex = 2;
            childSideHit = Direction.Right;
            return;
        }

        childType = LayoutChildType.Child;
        childIndex = 2;
        if (hitPoint.X < PrincipalOperandRect.Left)
        {
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X > PrincipalOperandRect.Right)
        {
            childSideHit = Direction.Right;
            return;
        }

        if (hitPoint.Y < PrincipalOperandRect.Top)
        {
            childSideHit = Direction.Up;
        }
        else
        {
            childSideHit = Direction.Down;
        }
    }
}
