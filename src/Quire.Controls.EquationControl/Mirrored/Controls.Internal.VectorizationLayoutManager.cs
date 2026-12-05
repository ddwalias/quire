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

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("re-checked with three Release shapes: the decompiled source shares the left-result tail after the symbol-rectangle checks while Mathcad branches to its result blocks in a different order; while loops preserve the tail branches; foreach adds array/item/Rect locals and shifts the slots. Mathcad's .maxstack 3 header cannot be requested from C# when Roslyn computes 2.")]
    public override void FindClosestChild(Point hitPoint, out LayoutChildType childType, out int childIndex, out Direction childSideHit) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
