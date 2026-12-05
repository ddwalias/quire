using System;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bj
{
    [MirrorName("a")]
    private readonly Direction a__;

    private readonly MathNode b;
    private readonly MathNode c;

    public bj(a5 analysis, Direction direction, MathNode existingNode, MathNode replacementNode)
        : base(analysis)
    {
        if (existingNode == null)
        {
            throw new ArgumentNullException("existingNode");
        }

        a__ = direction;
        b = existingNode;
        c = replacementNode;
    }
}
