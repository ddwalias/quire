using System;
using System.Collections.Generic;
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

    protected override NavigatorState bq()
    {
        if (c == null)
        {
            return NavigatorState.Empty;
        }

        if (c.IsPairNarySubElement)
        {
            return a();
        }

        new RootMathNode(c);
        MathNode firstInserted;
        Direction direction = a_;
        MathNode containerRoot = b.ContainerRoot;
        MathNode parent = containerRoot.Parent;
        int indexInParent = containerRoot.IndexInParent;
        LinkedList<MathNodeAnalysisHandle> handles = h().b(containerRoot);
        LinkedListNode<MathNodeAnalysisHandle> insertionNode = h().c(handles, b);
        LinkedListNode<MathNodeAnalysisHandle> insertedNode;
        MathNodeAnalysisHandle insertedHandle;
        if (d.HasValue)
        {
            insertedHandle = new MathNodeAnalysisHandle(c, d.Value, Associativity.None);
        }
        else if (c.DescriptorName == "GROUPING")
        {
            insertedHandle = new MathNodeAnalysisHandle(c, Fixity.Prefix, Associativity.None);
        }
        else
        {
            if (c.IsUnary && c.HasContainerSlot)
            {
                insertedHandle = new MathNodeAnalysisHandle(c, Fixity.None, Associativity.None);
            }
            else
            {
                insertedHandle = new MathNodeAnalysisHandle(c);
            }
        }

        if (direction == Direction.Right)
        {
            insertedNode = handles.AddAfter(insertionNode, insertedHandle);
        }
        else if (direction == Direction.Left)
        {
            insertedNode = handles.AddBefore(insertionNode, insertedHandle);
        }
        else
        {
            throw new ArgumentException("Invalid direction");
        }

        aq options = new aq
        {
        };
        options.a = c;
        MathNode insertedRoot = e().a(handles, options, b_);
        if (insertedRoot == null)
        {
            return NavigatorState.Empty;
        }

        if (options.b.HasValue)
        {
            direction = options.b.Value;
        }

        parent[indexInParent] = insertedRoot;
        if (!d().b(ref parent, b_, c))
        {
            return NavigatorState.Empty;
        }

        firstInserted = insertedNode.Value.Node;
        if (firstInserted.RootNode == parent.RootNode || !b_.c())
        {
            return a(direction, firstInserted, d);
        }

        return b_.a();
    }

    private new NavigatorState a()
    {
        int childCount = c.Descriptor.ChildCount;
        int insertionIndex = -1;
        int parentInsertionIndex = -1;
        int splitIndex = -1;
        MathNode ancestor = null;
        bool useCurrentAncestor = false;
        if (b.DescriptorName == c.ParentPairNaryDescriptorName && a_ == Direction.Right && !b.HasLastElement)
        {
            ancestor = b;
            useCurrentAncestor = true;
        }

        bool usePreviousParent = false;
        if (ancestor == null)
        {
            MathNode parent = b.Parent;
            MathNode previousSibling = null;
            if (b.IsPlaceholder && parent.Family == OperatorFamily.Program && b.IndexInParent > 0)
            {
                previousSibling = parent[b.IndexInParent - 1];
            }

            if (previousSibling != null && previousSibling.IsPairNary && !previousSibling.HasLastElement)
            {
                ancestor = previousSibling;
                usePreviousParent = true;
            }
        }

        if (ancestor == null)
        {
            ancestor = b.GetNearestAncestor(c.ParentPairNaryDescriptorName);
        }

        if (ancestor == null)
        {
            return NavigatorState.Empty;
        }

        if (useCurrentAncestor | usePreviousParent)
        {
            insertionIndex = ancestor.ChildCount;
        }
        else if (ancestor != b)
        {
            int ancestorPathIndex = b.PathFromAncestor(ancestor)[0];
            if (ancestor.HasLastElement)
            {
                if (c.DescriptorName == ancestor.LastElementDescriptorName)
                {
                    return NavigatorState.Empty;
                }

                if (ancestorPathIndex == ancestor.ChildCount - 1)
                {
                    return NavigatorState.Empty;
                }
            }

            MathNode containerRoot = b.ContainerRoot;
            MathNode sourceParent = containerRoot.Parent;
            if (ancestor != sourceParent && ancestor != sourceParent.Parent)
            {
                return NavigatorState.Empty;
            }

            int containerIndex = containerRoot.IndexInParent;
            int sourceParentIndex = sourceParent.IndexInParent;
            bool canInsertLeft = Quire.Native.PtcEquationEditor.bq.a(Direction.Left, b) && (a_ == Direction.Left || b.IsPlaceholder);
            bool canInsertRight = Quire.Native.PtcEquationEditor.bq.a(Direction.Right, b) && (a_ == Direction.Right || b.IsPlaceholder);
            if (b == containerRoot && containerRoot.IsContainerSlot(containerRoot.ChildCount - 1) && !containerRoot.AllowCaretOnRight)
            {
                canInsertRight = a_ == Direction.Right;
            }

            if (!(canInsertLeft | canInsertRight))
            {
                return NavigatorState.Empty;
            }

            if (sourceParent.IsInherentChildOfParent)
            {
                splitIndex = containerIndex + (canInsertRight ? 1 : 0);
                if (splitIndex < sourceParent.ChildCount && splitIndex > 0)
                {
                    parentInsertionIndex = sourceParentIndex;
                }

                insertionIndex = sourceParentIndex + 1;
                if (splitIndex <= 0)
                {
                    insertionIndex = sourceParentIndex;
                }
            }

            if (sourceParent == ancestor)
            {
                insertionIndex = containerIndex + (canInsertRight ? 1 : 0);
            }
        }

        if (insertionIndex < 0)
        {
            return NavigatorState.Empty;
        }

        if (c.DescriptorName == ancestor.LastElementDescriptorName && insertionIndex < ancestor.ChildCount - 1)
        {
            return NavigatorState.Empty;
        }

        if ((c.DescriptorName == ancestor.MiddleElementDescriptorName || c.DescriptorName == ancestor.AlternateMiddleElementDescriptorName) && !ancestor.PairNaryNodeCoincideWithMiddleSubOperator(c.DescriptorName))
        {
            return NavigatorState.Empty;
        }

        MathNode[] children = new MathNode[childCount];
        for (int index = 0; index < childCount; index++)
        {
            children[index] = g().c();
        }

        if (parentInsertionIndex >= 0)
        {
            MathNode sourceNode = ancestor[parentInsertionIndex];
            children[childCount - 1] = sourceNode.SplitNode(splitIndex);
        }

        if (usePreviousParent)
        {
            ancestor.Parent.RemoveChildren(ancestor.IndexInParent + 1, 1);
        }

        ancestor.InsertChildren(insertionIndex, children);
        if (!d().a(ref ancestor, b_, null, false))
        {
            return NavigatorState.Empty;
        }

        if (c.DescriptorName == ancestor.AlternateMiddleElementDescriptorName)
        {
            ancestor.IsAlternateFormPairNary = true;
        }
        else if (c.DescriptorName == ancestor.MiddleElementDescriptorName)
        {
            ancestor.IsAlternateFormPairNary = false;
        }

        MathNode insertedNode = ancestor[insertionIndex];
        if (insertedNode.IsInherentChildOfParent && parentInsertionIndex < 0)
        {
            insertedNode = insertedNode[0];
        }

        return Quire.Native.PtcEquationEditor.bq.c(Direction.Left, insertedNode).f();
    }

    private new NavigatorState a(Direction direction, MathNode node, Fixity? originalFixity)
    {
        Direction outfixEnterSide = Direction.Indeterminate;
        if (node.Fixity == Fixity.Outfix && originalFixity.HasValue && originalFixity == Fixity.Suffix)
        {
            outfixEnterSide = Direction.Right;
        }
        else if (node.Fixity == Fixity.Outfix)
        {
            outfixEnterSide = Direction.Left;
        }

        bq navigator;
        Fixity fixity = node.Fixity;
        if (node.ConsiderAsPrefixInInsertion)
        {
            fixity = Fixity.Prefix;
        }

        switch (fixity)
        {
            case Fixity.Prefix:
            case Fixity.Suffix:
            {
                navigator = new bq(node);
                if (node.Children[0].IsPlaceholder)
                {
                    navigator = new bq(node.Children[0]);
                }
                else
                {
                    navigator.a(Direction.Right);
                }

                return navigator.f();
            }
            case Fixity.Infix:
            {
                if (node.RestrictFromNavigation)
                {
                    if (node[1].Fixity == Fixity.Outfix)
                    {
                        navigator = Quire.Native.PtcEquationEditor.bq.c(Direction.Left, node[1][0]);
                    }
                    else
                    {
                        navigator = Quire.Native.PtcEquationEditor.bq.c(Direction.Left, node[1]);
                    }
                }
                else
                {
                    navigator = new bq(node);
                    if (navigator.d(direction))
                    {
                        navigator.a(direction);
                    }
                }

                return navigator.f();
            }
            case Fixity.Outfix:
            {
                navigator = new bq(node, Direction.Indeterminate, outfixEnterSide);
                navigator.a(Direction.Right);
                return navigator.f();
            }
            case Fixity.Special:
                foreach (MathNode child in node.WalkSubTree())
                {
                    if (child.IsPlaceholder)
                    {
                        return Quire.Native.PtcEquationEditor.bq.c(Direction.Left, child).f();
                    }
                }

                return Quire.Native.PtcEquationEditor.bq.c(Direction.Left, node[0]).f();
            case Fixity.None:
                if (node.CarriesValue)
                {
                    return new NavigatorState(
                        node,
                        node.NodeInfoValueLength,
                        NavigatorState.DefaultCaretInsertionType(node, node.NodeInfoValueLength));
                }

                return Quire.Native.PtcEquationEditor.bq.c(Direction.Right, node).f();
            default:
                return Quire.Native.PtcEquationEditor.bq.c(direction, node).f();
        }
    }
}
