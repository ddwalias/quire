using System;
using System.Windows;
using Quire.EquationEditor.Tree;

namespace Quire.Controls.Internal;

public partial class VectorizationLayoutManager
{
    private const double OPERATOR_SYMBOL_BOTTOM_PADDING = 4d;

    public VectorizationLayoutManager(LayoutItem[] childItems, LayoutItem[] operatorPartItems)
        : base(childItems, operatorPartItems)
    {
        MathNodeDescriptor descriptor = DefaultDescriptorTable.Default["VECTORIZATION"];
        if (_childItems.Length != descriptor.ChildCount)
        {
            throw new ArgumentException("wrong number of child sizes", "childItems");
        }

        if (_operatorPartItems.Length != descriptor.NavigablePartCount)
        {
            throw new ArgumentException("wrong number of operator part sizes", "operatorPartItems");
        }
    }

    public Rect OperatorSymbolRect => _operatorPartItems[0].Rect;

    public Rect VectorizedExprRect => _childItems[0].Rect;

    public override void Arrange()
    {
        _operatorPartItems[0].Rect.Location = new Point(0.0, 0.0);
        _childItems[0].Rect.Location = new Point((_operatorPartItems[0].Rect.Width - _childItems[0].Rect.Width) / 2.0, OPERATOR_SYMBOL_BOTTOM_PADDING);
        _baseline = VectorizedExprRect.Top + _childItems[0].TextBaselineOffset;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Four Release shapes measured: decompiled nested rectangles, equivalent while loops, foreach loops, and the established indexed-loop/|| body. The indexed body matches Mathcad's instructions, locals, and branches; only .maxstack differs (Mathcad 3, Roslyn 2), which C# source cannot set.")]
    public override void FindClosestChild(Point hitPoint, out LayoutChildType childType, out int childIndex, out Direction childSideHit) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
