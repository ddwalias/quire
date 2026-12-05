using System;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bl
{
    [MirrorName("a")]
    private readonly MathNode a_;

    [MirrorName("b")]
    private readonly MathNode b_;

    [MirrorName("c")]
    private readonly Direction c_;

    private readonly MathNode d;

    public bl(a5 analysis, MathNode startNode, MathNode endNode, Direction direction, MathNode insertionNode)
        : base(analysis)
    {
        a_ = startNode;
        b_ = endNode;
        c_ = direction;
        d = insertionNode;
    }

    public static bool a(Direction direction, MathNode node)
    {
        if (direction == Direction.Left)
        {
            return b(node);
        }

        if (direction == Direction.Right)
        {
            return c(node);
        }

        throw new ArgumentException("Pick a direction, left or right", "caretSide");
    }

    private new static bool c(MathNode node)
    {
        switch (a(node))
        {
            case Fixity.Suffix:
            case Fixity.Infix:
            case Fixity.Outfix:
                return true;
            case Fixity.None:
            case Fixity.Special:
                return false;
            case Fixity.Prefix:
                if (node.AllowCaretOnRight)
                {
                    return true;
                }

                return false;
            default:
                throw new InvalidOperationException("Logic Error: Cannot determine if scoped insertion on right is allowed; Unknown fixity");
        }
    }

    private new static bool b(MathNode node)
    {
        switch (a(node))
        {
            case Fixity.Prefix:
            case Fixity.Infix:
            case Fixity.Outfix:
                return true;
            case Fixity.None:
            case Fixity.Suffix:
            case Fixity.Special:
                return false;
            default:
                throw new InvalidOperationException("Logic Error: Cannot determine if scoped insertion on left is allowed; Unknown fixity");
        }
    }

    private static Fixity a(MathNode node)
    {
        Fixity fixity = node.Fixity;
        if (fixity == Fixity.Special)
        {
            if (node.PrimalChildPosition.HasValue)
            {
                fixity = Fixity.Outfix;
            }
            else if (node.ConsiderAsPrefixInInsertion)
            {
                fixity = Fixity.Prefix;
            }
            else
            {
                fixity = aw.a(node);
            }
        }

        return fixity;
    }
}
