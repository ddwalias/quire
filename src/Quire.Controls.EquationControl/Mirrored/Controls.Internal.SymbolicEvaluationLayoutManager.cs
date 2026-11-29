using System;
using System.Windows;
using Quire.EquationEditor.Tree;

namespace Quire.Controls.Internal;

public partial class SymbolicEvaluationLayoutManager
{
    internal const double SYMBOL_HORIZONTAL_PADDING = 4d;
    internal const double SYMBOL_VERTICAL_PADDING_ABOVE = -4d;

    public Rect ExpressionRect => _childItems[0].Rect;

    public Rect KeywordsRect => _childItems[1].Rect;

    public Rect ResultRect => _childItems[2].Rect;

    public Rect SymEvalSymbolRect => _operatorPartItems[0].Rect;

    public SymbolicEvaluationLayoutManager(LayoutItem[] childItems, LayoutItem[] operatorPartItems)
        : base(childItems, operatorPartItems)
    {
        MathNodeDescriptor descriptor = DefaultDescriptorTable.Default["SYMBOLIC_EVALUATION"];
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
        double baseline = Math.Max(Math.Max(ChildItems[0].TextBaselineOffset, OperatorPartItems[0].TextBaselineOffset), ChildItems[2].TextBaselineOffset);
        Point p1 = new Point(0.0, baseline - ChildItems[0].TextBaselineOffset);
        Point p2 = new Point(0.0, baseline - OperatorPartItems[0].TextBaselineOffset);
        Point p3 = new Point(0.0, baseline - ChildItems[2].TextBaselineOffset);
        Point p4 = new Point(0.0, p2.Y - ChildItems[1].Rect.Height - SYMBOL_VERTICAL_PADDING_ABOVE);
        if (p4.Y < 0.0)
        {
            p1.Y -= p4.Y;
            p2.Y -= p4.Y;
            p3.Y -= p4.Y;
            p4.Y = 0.0;
        }

        if (ChildItems[1].Rect.Width <= OperatorPartItems[0].Rect.Width)
        {
            p2.X = ChildItems[0].Rect.Width + SYMBOL_HORIZONTAL_PADDING;
            p3.X = p2.X + OperatorPartItems[0].Rect.Width + SYMBOL_HORIZONTAL_PADDING;
            p4.X = p2.X + (OperatorPartItems[0].Rect.Width - ChildItems[1].Rect.Width) / 2.0;
        }
        else
        {
            p4.X = ChildItems[0].Rect.Width + SYMBOL_HORIZONTAL_PADDING;
            p3.X = p4.X + ChildItems[1].Rect.Width + SYMBOL_HORIZONTAL_PADDING;
            p2.X = p4.X + (ChildItems[1].Rect.Width - OperatorPartItems[0].Rect.Width) / 2.0;
        }

        ChildItems[0].Rect.Location = p1;
        ChildItems[1].Rect.Location = p4;
        ChildItems[2].Rect.Location = p3;
        OperatorPartItems[0].Rect.Location = p2;
        _baseline = SymEvalSymbolRect.Top + OperatorPartItems[0].TextBaselineOffset;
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
        if (hitPoint.X < bounds.Left)
        {
            childType = LayoutChildType.Child;
            childIndex = 0;
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X > bounds.Right)
        {
            childType = LayoutChildType.Child;
            childIndex = 2;
            childSideHit = Direction.Right;
            return;
        }

        if (hitPoint.X >= ExpressionRect.Left && hitPoint.X <= ExpressionRect.Right)
        {
            childType = LayoutChildType.Child;
            childIndex = 0;
            childSideHit = hitPoint.Y < ExpressionRect.Top ? Direction.Up : Direction.Down;
            return;
        }

        if (hitPoint.X >= ResultRect.Left && hitPoint.X <= ResultRect.Right)
        {
            childType = LayoutChildType.Child;
            childIndex = 2;
            childSideHit = hitPoint.Y < ResultRect.Top ? Direction.Up : Direction.Down;
            return;
        }

        if (hitPoint.Y < KeywordsRect.Top && hitPoint.X >= KeywordsRect.Left && hitPoint.X <= KeywordsRect.Right)
        {
            childType = LayoutChildType.Child;
            childIndex = 1;
            childSideHit = Direction.Up;
            return;
        }

        if (hitPoint.Y > SymEvalSymbolRect.Bottom && hitPoint.X >= SymEvalSymbolRect.Left && hitPoint.X <= SymEvalSymbolRect.Right)
        {
            childType = LayoutChildType.OperatorPart;
            childIndex = 0;
            childSideHit = Direction.Down;
            return;
        }

        childType = LayoutChildType.OperatorPart;
        childIndex = 0;
        if (hitPoint.X < SymEvalSymbolRect.Left)
        {
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X > SymEvalSymbolRect.Right)
        {
            childSideHit = Direction.Right;
            return;
        }

        if (hitPoint.Y < SymEvalSymbolRect.Top)
        {
            childSideHit = Direction.Up;
        }
        else
        {
            childSideHit = Direction.Down;
        }
    }
}
