using System;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bg
{
    [MirrorName("a")]
    private readonly Direction a_;
    private readonly MathNode b;
    private readonly MathNode c;
    private readonly Fixity? d;

    public bg(a5 analysis, Direction direction, MathNode existingNode, MathNode replacementNode, Fixity? fixity)
        : base(analysis)
    {
        if (existingNode == null)
        {
            throw new ArgumentNullException("existingNode");
        }

        a_ = direction;
        b = existingNode;
        c = replacementNode;
        d = fixity;
    }
}
