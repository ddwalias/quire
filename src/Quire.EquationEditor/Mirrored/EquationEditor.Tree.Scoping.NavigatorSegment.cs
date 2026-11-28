using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Scoping;

public partial class NavigatorSegment
{
    private NavigatorState b;

    public NavigatorSegment(NavigatorState leftState, NavigatorState rightState)
    {
        LeftNavigatorState = leftState;
        RightNavigatorState = rightState;
    }

    public NavigatorState RightNavigatorState
    {
        get => b;
        set => b = value;
    }

    public int? LeftOperatorPart => LeftNavigatorState.OperatorPartIndex;

    public int? RightOperatorPart => RightNavigatorState.OperatorPartIndex;

    public bool SegmentIsSingleNode
    {
        [SkipLocalsInit]
        get
        {
            if (LeftNode.DescriptorName == "INTEGRAL" && RightNode.Parent == LeftNode && RightNode.IndexInParent == LeftNode.ChildCount - 1)
            {
                return true;
            }

            return LeftNode == RightNode;
        }
    }

    [MirrorVerified("Release IL")]
    public NavigatorState LeftNavigatorState { get => a_; set => a_ = value; }

    public bool Linearizable
    {
        get
        {
            MathNode left = LeftNavigatorState.Current;
            MathNode right = RightNavigatorState.Current;
            if (left.ContainerRoot == right.ContainerRoot)
            {
                return true;
            }
            if (left.IsDescendentOf(right))
            {
                int branchIndex = left.GetBranchIndexInAncestor(right);
                if ((branchIndex == 0 || !right.IsContainerSlot(branchIndex - 1)) && RightNavigatorState.IsEquivalentTo(bq.c(Direction.Right, right).f()))
                {
                    return true;
                }
            }
            if (right.IsDescendentOf(left))
            {
                int branchIndex2 = right.GetBranchIndexInAncestor(left);
                if ((branchIndex2 == left.ChildCount - 1 || !left.IsContainerSlot(branchIndex2 + 1)) && LeftNavigatorState.IsEquivalentTo(bq.c(Direction.Left, left).f()))
                {
                    return true;
                }
            }
            return false;
        }
    }

    public MathNode LeftNode
    {
        get
        {
            MathNode node = LeftNavigatorState.Current;
            MathNode right = RightNavigatorState.Current;
            if (Linearizable)
            {
                if (node.ContainerRoot != right.ContainerRoot && node.IsDescendentOf(right))
                {
                    node = right;
                }
            }
            else if (!right.IsDescendentOf(node))
            {
                MathNode ancestor = MathNode.Utilities.FindCommonAncestor(node, right);
                node = ancestor[node.GetBranchIndexInAncestor(ancestor)];
                node = aw.a__.b(node).First.Value.Node;
            }
            return node;
        }
    }

    public MathNode RightNode
    {
        get
        {
            MathNode left = LeftNavigatorState.Current;
            MathNode node = RightNavigatorState.Current;
            if (Linearizable)
            {
                if (left.ContainerRoot != node.ContainerRoot && node.IsDescendentOf(left))
                {
                    node = left;
                }
            }
            else if (!left.IsDescendentOf(node))
            {
                MathNode ancestor = MathNode.Utilities.FindCommonAncestor(left, node);
                node = ancestor[node.GetBranchIndexInAncestor(ancestor)];
                node = aw.a__.b(node).Last.Value.Node;
            }
            return node;
        }
    }

    internal bool HasNodes => a();

    // The HasNodes getter is the obfuscated method a in the original.
    internal bool a()
    {
        if (!LeftNavigatorState.Equals(NavigatorState.Empty) && !RightNavigatorState.Equals(NavigatorState.Empty))
        {
            return !LeftNavigatorState.IsEquivalentTo(RightNavigatorState);
        }
        return false;
    }

    public static NavigatorSegment NavigatorSegmentFromLinearSegment(LinearSegment linearSegment)
    {
        return a(aw.a__, linearSegment);
    }

    internal static NavigatorSegment a(aw A_0, LinearSegment A_1)
    {
        if (A_1 == null)
        {
            return null;
        }
        MathNode leftNode = A_1.LeftNode;
        LinkedList<MathNodeAnalysisHandle> leftHandles = A_0.b(leftNode.ContainerRoot);
        NavigatorState leftState = a(A_0.c(leftHandles, leftNode), Direction.Left);
        MathNode rightNode = A_1.RightNode;
        LinkedList<MathNodeAnalysisHandle> rightHandles;
        if (rightNode.ContainerRoot == leftNode.ContainerRoot)
        {
            rightHandles = leftHandles;
        }
        else
        {
            rightHandles = A_0.b(rightNode.ContainerRoot);
        }
        NavigatorState rightState = a(A_0.c(rightHandles, rightNode), Direction.Right);
        return new NavigatorSegment(leftState, rightState);
    }

    public bool IsInSegment(MathNode node)
    {
        if (!a())
        {
            return false;
        }
        NavigatorState left = LeftNavigatorState;
        NavigatorState right = RightNavigatorState;
        if (LeftNode.RestrictFromNavigation && LeftNavigatorState.CaretSide == Direction.Indeterminate && LeftNode.IsInfix)
        {
            left = bq.c(Direction.Left, LeftNode[1]).f();
        }
        if (RightNode.RestrictFromNavigation && RightNavigatorState.CaretSide == Direction.Indeterminate && RightNode.IsInfix)
        {
            right = bq.c(Direction.Right, RightNode[0]).f();
        }
        if (node.NavigablePartCount > 0)
        {
            bq first = new bq(new NavigatorState(node, Direction.Indeterminate, (int?)0));
            bq last = new bq(new NavigatorState(node, Direction.Indeterminate, node.NavigablePartCount - 1));
            if (!first.f().IsEquivalentTo(left) && !first.a(left, Direction.Left))
            {
                return false;
            }
            if (!last.f().IsEquivalentTo(right) && !last.a(right, Direction.Right))
            {
                return false;
            }
        }
        else
        {
            bq start = bq.c(Direction.Left, node);
            bq end = bq.c(Direction.Right, node);
            if (node.RestrictFromNavigation)
            {
                if (LeftNavigatorState.IsEquivalentTo(new NavigatorState(node)))
                {
                    return true;
                }
                if (RightNavigatorState.IsEquivalentTo(new NavigatorState(node)))
                {
                    return true;
                }
                if (node.IsInfix)
                {
                    start = bq.c(Direction.Left, node[1]);
                    end = bq.c(Direction.Right, node[0]);
                }
            }
            if (!start.f().IsEquivalentTo(left) && !start.a(left, Direction.Left))
            {
                return false;
            }
            if (!end.f().IsEquivalentTo(right) && !end.a(right, Direction.Right))
            {
                return false;
            }
        }
        return true;
    }

    public int[] GetPartsOfOperatorInSegment(MathNode current)
    {
        List<int> parts = new List<int>();
        if (current.NavigablePartCount > 0 && !Linearizable && current == MathNode.Utilities.FindCommonAncestor(LeftNode, RightNode))
        {
            int first = 0;
            int last = current.NavigablePartCount - 1;
            if (current == RightNode && RightOperatorPart.HasValue)
            {
                last = RightOperatorPart.Value;
            }
            else if (current == LeftNode && LeftOperatorPart.HasValue)
            {
                first = LeftOperatorPart.Value;
            }
            for (int part = first; part <= last; part++)
            {
                if (current.NavigablePartPositions[part] > LeftNode.GetBranchIndexInAncestor(current) && current.NavigablePartPositions[part] <= RightNode.GetBranchIndexInAncestor(current))
                {
                    parts.Add(part);
                }
            }
        }
        return parts.ToArray();
    }

    internal LinearSegment a(aw A_0)
    {
        MathNode root = MathNode.Utilities.FindNearestCommonContainerRoot(LeftNavigatorState.Current, RightNavigatorState.Current);
        LinkedList<MathNodeAnalysisHandle> handles = A_0.b(root);
        LinkedListNode<MathNodeAnalysisHandle> leftHandle = A_0.b(handles, LeftNavigatorState.Current);
        LinkedListNode<MathNodeAnalysisHandle> rightHandle = A_0.b(handles, RightNavigatorState.Current);
        NavigatorState leftState = a(leftHandle, Direction.Left);
        if (!leftState.IsEquivalentTo(LeftNavigatorState))
        {
            return null;
        }
        NavigatorState rightState = a(rightHandle, Direction.Right);
        if (!rightState.IsEquivalentTo(RightNavigatorState))
        {
            return null;
        }
        return new LinearSegment(leftHandle.Value.Node, rightHandle.Value.Node);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad evaluates the infix-or-fixity test as ceq results joined into a bool before brtrue, a condition layout Roslyn does not emit")]
    private static NavigatorState a(LinkedListNode<MathNodeAnalysisHandle> A_0, Direction A_1) => throw MirrorStub.NotImplemented();
}
