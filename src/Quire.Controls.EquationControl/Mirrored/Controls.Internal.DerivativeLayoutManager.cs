using System;
using System.Windows;
using Quire.EquationEditor.Tree;

namespace Quire.Controls.Internal;

public partial class DerivativeLayoutManager
{
    private const double EXPRESSION_LEFT_PADDING = 2d;

    public Rect OperatorSymbolRect => _operatorPartItems[0].Rect;

    public Rect VariableOperandRect => _childItems[0].Rect;

    public Rect OrderOperandRect => _childItems[1].Rect;

    public Rect ExpressionOperandRect => _childItems[2].Rect;

    public double DerivativeSymbolVerticalOffset { get; set; }

    public Point BaseOperandsOffset { get; set; }

    public DerivativeLayoutManager(LayoutItem[] childItems, LayoutItem[] operatorPartItems, MathNodeDescriptor descriptor)
        : base(childItems, operatorPartItems)
    {
        if (descriptor == null)
        {
            throw new NullReferenceException("descriptor is null");
        }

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
        Point location = new Point(0.0, 0.0);
        Point location2 = new Point(BaseOperandsOffset.X, BaseOperandsOffset.Y + DerivativeSymbolVerticalOffset);
        Point location3 = new Point(location2.X + VariableOperandRect.Width, BaseOperandsOffset.Y);
        double num = _operatorPartItems[0].TextBaselineOffset - _childItems[2].TextBaselineOffset;
        if (num < 0.0)
        {
            location.Y -= num;
            location2.Y -= num;
            location3.Y -= num;
            num = 0.0;
        }

        Point location4 = new Point(location.X + OperatorSymbolRect.Width + EXPRESSION_LEFT_PADDING, num);
        _operatorPartItems[0].Rect.Location = location;
        _childItems[0].Rect.Location = location2;
        _childItems[1].Rect.Location = location3;
        _childItems[2].Rect.Location = location4;
        _baseline = ExpressionOperandRect.Top + _childItems[2].TextBaselineOffset;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad declares .maxstack 3 where its IL needs 2 (checked on ConjugateLayoutManager); Roslyn computes the exact depth, so the header cannot match")]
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

        if (hitPoint.X < OperatorSymbolRect.Left)
        {
            childType = LayoutChildType.OperatorPart;
            childIndex = 0;
            childSideHit = Direction.Left;
            return;
        }

        Rect operandUnion = Rect.Union(VariableOperandRect, OrderOperandRect);
        if (hitPoint.X <= OperatorSymbolRect.Right)
        {
            if (operandUnion.Contains(hitPoint))
            {
                if (hitPoint.Y > OrderOperandRect.Bottom)
                {
                    childType = LayoutChildType.Child;
                    childIndex = 0;
                    if (hitPoint.X < VariableOperandRect.Left)
                    {
                        childSideHit = Direction.Left;
                        return;
                    }

                    if (hitPoint.X > VariableOperandRect.Right)
                    {
                        childSideHit = Direction.Right;
                        return;
                    }

                    if (hitPoint.Y < VariableOperandRect.Top)
                    {
                        childSideHit = Direction.Up;
                    }
                    else
                    {
                        childSideHit = Direction.Down;
                    }
                    return;
                }

                childType = LayoutChildType.Child;
                childIndex = 1;
                if (hitPoint.X < OrderOperandRect.Left)
                {
                    childSideHit = Direction.Left;
                    return;
                }

                if (hitPoint.X > OrderOperandRect.Right)
                {
                    childSideHit = Direction.Right;
                    return;
                }

                if (hitPoint.Y < OrderOperandRect.Top)
                {
                    childSideHit = Direction.Up;
                }
                else
                {
                    childSideHit = Direction.Down;
                }
            }
            else
            {
                childType = LayoutChildType.OperatorPart;
                childIndex = 0;
                childSideHit = Direction.Indeterminate;
            }

            return;
        }

        childType = LayoutChildType.Child;
        childIndex = 2;
        if (hitPoint.X < ExpressionOperandRect.Left)
        {
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X > ExpressionOperandRect.Right)
        {
            childSideHit = Direction.Right;
            return;
        }

        if (hitPoint.Y < ExpressionOperandRect.Top)
        {
            childSideHit = Direction.Up;
        }
        else
        {
            childSideHit = Direction.Down;
        }
    }
}
