#nullable disable
using System.Collections.Generic;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;
using Quire.Undo;

namespace Quire.Native.PtcEquationEditor;

internal partial class a0
{
    [MirrorName("a")]
    private ar a_;

    [MirrorName("b")]
    protected readonly ay b_ = new ay();

    [MirrorName("c")]
    protected readonly a5 c_;

    public a0(a5 analysis)
    {
        c_ = analysis ?? a5.a_;
    }

    public ar b()
    {
        CompoundCommand command = new CompoundCommand();
        bool succeeded;
        using (new CommandScope(command, canUndoTreeOperations: true))
        {
            succeeded = br();
        }

        if (!succeeded)
        {
            command.Undo();
            bs();
        }

        return a_;
    }

    public ar a()
    {
        if (!br())
        {
            bs();
        }

        return a_;
    }

    protected MathNode a(LinkedList<MathNodeAnalysisHandle> handles, aq options)
    {
        b_.a(f().a(handles, options));
        MathNode node = e().a(handles);
        if (node == null)
        {
            return null;
        }

        if (!node.IsRooted)
        {
            new RootMathNode(node.EquationRootNode);
        }

        return node;
    }
}
