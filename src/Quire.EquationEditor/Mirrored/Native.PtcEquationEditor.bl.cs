using System;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Scoping;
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

    protected override NavigatorState bq()
    {
        MathNode startNode = a_;
        MathNode endNode = b_;
        MathNode insertionNode = d;
        if (startNode == endNode)
        {
            LinkedList<MathNodeAnalysisHandle> handles = h().b(startNode);
            startNode = handles.First.Value.Node;
            endNode = handles.Last.Value.Node;
        }

        MathNode startContainer = startNode.ContainerRoot;
        MathNode endContainer = endNode.ContainerRoot;
        MathNode container = endContainer;
        MathNode parent = container.Parent;
        int containerIndex = container.IndexInParent;
        if (insertionNode.IsPairNarySubElement)
        {
            bool shouldInsert = false;
            if (container.IsPairNary && c_ == Direction.Right)
            {
                shouldInsert = true;
            }

            if (parent.IsPairNary && container.IsInherentChildOfParent)
            {
                shouldInsert = true;
            }

            if (parent.Parent != null
                && parent.Parent.IsPairNary
                && parent.IsInherentChildOfParent
                && (Quire.EquationEditor.Tree.Scoping.LinearSegment.IsContinuousNaryChildren(startNode, endNode)
                    || (global::Quire.Native.PtcEquationEditor.bq.c(Direction.Left, container).f().Current == startNode
                        && global::Quire.Native.PtcEquationEditor.bq.c(Direction.Right, container).f().Current == endNode))
                && ((c_ == Direction.Right && global::Quire.Native.PtcEquationEditor.bq.c(Direction.Left, parent[0]).f().Current == startNode)
                    || (c_ == Direction.Left
                        && global::Quire.Native.PtcEquationEditor.bq.c(Direction.Right, parent[parent.ChildCount - 1]).f().Current == endNode)))
            {
                shouldInsert = true;
            }

            if (!shouldInsert)
            {
                return NavigatorState.Empty;
            }

            bf nextState = new bg(base.c_, c_, c_ == Direction.Left ? startNode : endNode, d, null);
            return nextState.a();
        }

        LinkedList<MathNodeAnalysisHandle> containerHandles = h().b(container);
        LinkedListNode<MathNodeAnalysisHandle> startHandle = h().c(containerHandles, startNode);
        LinkedListNode<MathNodeAnalysisHandle> endHandle = h().c(containerHandles, endNode);
        LinkedListNode<MathNodeAnalysisHandle> handleBeforeStart = null;
        LinkedList<MathNodeAnalysisHandle> selectedHandles = null;
        if (!Quire.EquationEditor.Tree.Scoping.LinearSegment.IsContinuousNaryChildren(startNode, endNode))
        {
            handleBeforeStart = startHandle.Previous;
            selectedHandles = h().a(containerHandles, startNode, endNode);
        }

        if (!a(c_, insertionNode))
        {
            bool foundAlternate = false;
            foreach (string alternate in insertionNode.Alternates)
            {
                MathNodeDescriptor descriptor = g().c(alternate);
                if (@as.a(DirectionOps.Opposite(c_), descriptor.Fixity))
                {
                    insertionNode = g().a(descriptor.DescriptorName, Array.Empty<MathNode>());
                    foundAlternate = true;
                    break;
                }
            }

            if (!foundAlternate)
            {
                return NavigatorState.Empty;
            }
        }

        MathNode replacement = startNode;
        bool replacementIsInsertionNode = false;
        if (startNode != endNode)
        {
            if (Quire.EquationEditor.Tree.Scoping.LinearSegment.IsContinuousNaryChildren(startNode, endNode))
            {
                int firstIndex = startContainer.IndexInParent;
                int childCount = endContainer.IndexInParent - firstIndex + 1;
                MathNode[] children = new MathNode[childCount];
                for (int i = 0; i < childCount; i++)
                {
                    children[i] = parent[i + firstIndex].Clone();
                }

                replacement = r.a_.a(parent.DescriptorName, children);
                if (replacement.DescriptorName == insertionNode.DescriptorName)
                {
                    replacementIsInsertionNode = true;
                }
            }
            else
            {
                replacement = ((a4)e()).a(selectedHandles, (aq)null, base.b_);
            }
        }

        if (insertionNode.IsNary)
        {
            if (insertionNode[0].IsPlaceholder)
            {
                if (replacementIsInsertionNode)
                {
                    insertionNode = replacement;
                }
                else
                {
                    insertionNode[0] = replacement;
                }
            }
        }
        else if (insertionNode.Fixity == Fixity.Special && insertionNode.PrimalChildPosition.HasValue)
        {
            if (insertionNode[insertionNode.PrimalChildPosition.Value].IsPlaceholder)
            {
                insertionNode[insertionNode.PrimalChildPosition.Value] = replacement;
            }
        }
        else
        {
            switch (c_)
            {
                case Direction.Right:
                    if (insertionNode[0].IsPlaceholder)
                    {
                        insertionNode[0] = replacement;
                    }

                    break;
                case Direction.Left:
                    if (insertionNode[insertionNode.ChildCount - 1].IsPlaceholder)
                    {
                        insertionNode[insertionNode.ChildCount - 1] = replacement;
                    }

                    break;
            }
        }

        c().a(insertionNode);
        if (Quire.EquationEditor.Tree.Scoping.LinearSegment.IsContinuousNaryChildren(startNode, endNode))
        {
            int firstIndex = startContainer.IndexInParent;
            int lastIndex = container.IndexInParent;
            parent.UpdateChildren(firstIndex, lastIndex - firstIndex + 1, insertionNode);
            MathNode equationRoot = parent.EquationRootNode;
            if (!d().a(ref equationRoot, base.b_, (MathNode)null, replacement))
            {
                return NavigatorState.Empty;
            }
        }
        else
        {
            LinkedListNode<MathNodeAnalysisHandle> currentHandle = startHandle;
            while (currentHandle != null)
            {
                LinkedListNode<MathNodeAnalysisHandle> removedHandle = currentHandle;
                currentHandle = currentHandle.Next;
                removedHandle.List.Remove(removedHandle);
                if (removedHandle == endHandle)
                {
                    break;
                }
            }

            if (handleBeforeStart == null)
            {
                containerHandles.AddFirst(new MathNodeAnalysisHandle(insertionNode, Fixity.None, Associativity.None));
            }
            else
            {
                containerHandles.AddAfter(handleBeforeStart, new MathNodeAnalysisHandle(insertionNode, Fixity.None, Associativity.None));
            }

            MathNode transformedContainer = e().a(containerHandles);
            _ = new RootMathNode(transformedContainer);
            c().a(transformedContainer);
            transformedContainer = e().a(transformedContainer, base.b_);
            parent[containerIndex] = transformedContainer;
            MathNode equationRoot = parent.EquationRootNode;
            if (!d().a(ref equationRoot, base.b_, (MathNode)null, replacement))
            {
                return NavigatorState.Empty;
            }
        }

        Fixity insertionFixity = a(insertionNode);
        if (insertionFixity == Fixity.Infix)
        {
            if (insertionNode.RestrictFromNavigation)
            {
                if (insertionNode[1].Fixity == Fixity.Outfix)
                {
                    return global::Quire.Native.PtcEquationEditor.bq.c(Direction.Left, insertionNode[1][0]).f();
                }

                return global::Quire.Native.PtcEquationEditor.bq.c(Direction.Left, insertionNode[1]).f();
            }

            if (insertionNode.Fixity == Fixity.Special)
            {
                if (c_ == Direction.Left)
                {
                    return global::Quire.Native.PtcEquationEditor.bq.c(Direction.Left, insertionNode[0]).f();
                }

                return global::Quire.Native.PtcEquationEditor.bq.c(Direction.Left, insertionNode[1]).f();
            }

            return new bq(insertionNode).b(c_);
        }

        if (insertionFixity == Fixity.Outfix)
        {
            if (insertionNode.Fixity == Fixity.Special)
            {
                List<MathNode> nodes = new(insertionNode.WalkSubTree());
                if (c_ != Direction.Left && insertionNode.PrimalChildPosition != insertionNode.ChildCount - 1)
                {
                    nodes.Reverse();
                }

                for (int index = 0; index < nodes.Count; index++)
                {
                        if (nodes[index].IsPlaceholder)
                    {
                            return global::Quire.Native.PtcEquationEditor.bq.c(Direction.Left, nodes[index]).f();
                    }
                }
            }

            return new NavigatorState(insertionNode, c_);
        }

        if (insertionFixity == Fixity.Prefix && c_ == Direction.Right)
        {
            return global::Quire.Native.PtcEquationEditor.bq.c(Direction.Right, insertionNode).f();
        }

        bq navigator;
        try
        {
            navigator = new bq(insertionNode);
        }
        catch (Exception exception)
        {
            DebugTools.FailAssertion(exception.Message);
            return NavigatorState.Empty;
        }

        return navigator.b(Direction.Right);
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
