using System;
using System.Windows;
using Quire.EquationEditor.Tree;

namespace Quire.Controls.Internal;

public partial class NthRootLayoutManager
{
    public Rect RootSymbolRect => _operatorPartItems[0].Rect;

    public Rect OverbarRect => _operatorPartItems[1].Rect;

    public Rect NthExprRect => _childItems[0].Rect;

    public Rect RootExprRect => _childItems[1].Rect;

    public NthRootLayoutManager(LayoutItem[] childItems, LayoutItem[] operatorPartItems)
        : base(childItems, operatorPartItems)
    {
        MathNodeDescriptor descriptor = DefaultDescriptorTable.Default["NTHROOT"];
        if (_childItems.Length != descriptor.ChildCount)
        {
            throw new ArgumentException("wrong number of child sizes", "childItems");
        }
    }

    public override void Arrange()
    {
        if (NthExprRect.Height > 0.5 * RootSymbolRect.Height)
        {
            _childItems[0].Rect.Location = new Point(0.0, 0.0);
            _operatorPartItems[0].Rect.Location = new Point(NthExprRect.Width - VisualNthRootOperatorNode.ROOT_SYMBOL_X_POS_ADJUSTMENT, NthExprRect.Height - VisualNthRootOperatorNode.ROOT_SYMBOL_Y_POS_ADJUSTMENT * RootSymbolRect.Height + VisualNthRootOperatorNode.NTH_EXPR_BOTTOM_PADDING);
        }
        else
        {
            _childItems[0].Rect.Location = new Point(0.0, VisualNthRootOperatorNode.ROOT_SYMBOL_Y_POS_ADJUSTMENT * RootSymbolRect.Height - NthExprRect.Height - 0.05 * RootSymbolRect.Height);
            _operatorPartItems[0].Rect.Location = new Point(NthExprRect.Width - VisualNthRootOperatorNode.ROOT_SYMBOL_X_POS_ADJUSTMENT, 0.0);
        }
        _operatorPartItems[1].Rect.Location = new Point(RootSymbolRect.Right - VisualNthRootOperatorNode.ROOT_SYMBOL_RIGHT_MARGIN, RootSymbolRect.Top);
        _childItems[1].Rect.Location = new Point(RootSymbolRect.Right, OverbarRect.Bottom + VisualNthRootOperatorNode.ROOT_EXPR_TOP_PADDING);
        _baseline = RootExprRect.Top + _childItems[1].TextBaselineOffset;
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

        if (hitPoint.X < 0.0 || hitPoint.X < NthExprRect.Left)
        {
            childType = LayoutChildType.OperatorPart;
            childIndex = 0;
            childSideHit = Direction.Left;
            return;
        }

        if (hitPoint.X > OverbarRect.Right)
        {
            childType = LayoutChildType.OperatorPart;
            childIndex = 1;
            childSideHit = Direction.Right;
            return;
        }

        childType = LayoutChildType.OperatorPart;
        childIndex = 0;
        childSideHit = Direction.Indeterminate;
    }
}
