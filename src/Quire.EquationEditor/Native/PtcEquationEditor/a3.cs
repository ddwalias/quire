#nullable disable
using System.Collections.Generic;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class a3
{
    [MirrorVerified("Release IL")]
    private readonly r b;

    static a3()
    {
        a_ = new a3(r.a_);
    }

    [MirrorVerified("Release IL")]
    public a3(r first)
    {
        b = first;
    }

    [MirrorVerified("Release IL")]
    public void a(MathNode node)
    {
        int[] indices = new int[node.Children.Count];
        for (int i = 0; i < indices.Length; i++)
        {
            indices[i] = i;
        }

        a(node, indices);
    }

    // Mathcad uses non-short-circuit & and | on the precomputed flags; the Release IL requires them.
    [MirrorVerified("Release IL")]
    public void a(MathNode node, IEnumerable<int> indices)
    {
        foreach (int index in indices)
        {
            MathNode child = node[index];
            a(child);
            bool isNotContainerSlot = !node.IsContainerSlot(index);
            bool isNotFullContainer = !child.IsFullContainer;
            bool hasLowerPrecedence = child.Precedence < node.Precedence;
            bool isSameInfixPrecedence = node.IsInfix && child.IsInfix && child.Precedence == node.Precedence && ((child.IndexInParent == 1 && node.Associativity == Associativity.Left) || (child.IndexInParent == 0 && node.Associativity == Associativity.Right));
            bool isEdgeContainerOperand = node.IsInfix && ((child.IndexInParent == 0 && (child.Fixity == Fixity.Suffix || child.IsContainerSlot(child.ChildCount - 1))) || (child.IndexInParent == 1 && (child.Fixity == Fixity.Prefix || child.IsContainerSlot(0))));
            if ((isNotContainerSlot & isNotFullContainer) && ((hasLowerPrecedence && !isEdgeContainerOperand) | isSameInfixPrecedence) && (!node.IsEvaluatable || !child.IsEvaluatable))
            {
                MathNode.Utilities.InsertAsParent(child, b.a(), 0);
            }
        }
    }
}
