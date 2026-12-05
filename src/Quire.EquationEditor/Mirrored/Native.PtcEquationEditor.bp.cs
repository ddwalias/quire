using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;

namespace Quire.Native.PtcEquationEditor;

internal partial class bp
{
    public bp(MathNode node, Direction nodeSide, Direction caretSide, Direction enterSide)
        : this(new NavigatorState(node, nodeSide, caretSide, enterSide))
    {
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public bp(NavigatorState state)
    {
        a_ = state.ChangeEnterSide(Direction.Indeterminate);
        if (state.EnterSide == Direction.Indeterminate)
        {
            state = state.ChangeEnterSide(state.CaretSide == Direction.Indeterminate ? state.NodeSide : state.CaretSide);
        }

        a_ = state;
    }



    private NavigatorState a(MathNode node, Direction direction)
    {
        MathNode adjacent = node.AdjacentSubexpression(direction);
        if (adjacent == null)
        {
            MathNode parent = node.Parent;
            if (parent.Fixity == Fixity.Suffix && direction == Direction.Right)
            {
                return bq.c(Direction.Right, parent).f();
            }

            if (parent.Fixity == Fixity.Prefix && direction == Direction.Left)
            {
                return bq.c(Direction.Left, parent).f();
            }

            return b(node.AdjacentSubexpressionRoot ?? node.Parent, direction);
        }

        if (adjacent.IsInContainerSlot)
        {
            return a(direction, adjacent);
        }

        return bq.c(direction, adjacent).f();
    }

    private NavigatorState a(Direction direction, MathNode node)
    {
        NavigatorState result = bq.c(direction, node.Parent).f();
        if (result.Current == node || result.Current.IsDescendentOf(node))
        {
            return a(node.Parent, direction);
        }

        return result;
    }

    private NavigatorState b(MathNode node, Direction direction)
    {
        if (node is RootMathNode || node == null)
        {
            return NavigatorState.Empty;
        }

        // Preserve Mathcad's branch order for its overloaded navigation helpers.
        NavigatorState result;
        if (node.IsInContainerSlot
            || node.Parent.IsContainerSlot(direction == Direction.Left ? 0 : node.Parent.ChildCount - 1))
        {
            result = a(direction, node);
        }
        else
        {
            result = a(node, direction);
        }
        if (result.Equals(NavigatorState.Empty))
        {
            return result;
        }

        if (!result.Current.AllowCaretOn(result.EnterSide))
        {
            MathNode adjacent = result.Current.AdjacentSubexpression(direction);
            if (adjacent != null)
            {
                result = bq.c(direction, adjacent).f();
            }
            else
            {
                result = NavigatorState.Empty;
            }
        }

        return result;
    }
}
