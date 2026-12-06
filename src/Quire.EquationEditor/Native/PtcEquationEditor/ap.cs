#nullable disable
using Quire.EquationEditor;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Scoping;
using System.Collections.Generic;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ap
{
    [global::Quire.Mirror.MirrorName("a")]
    private readonly global::System.Collections.Generic.IEnumerable<global::Quire.Native.PtcEquationEditor.ap.a_> a__;
    [global::Quire.Mirror.MirrorName("b")]
    private readonly global::System.Collections.Generic.IEnumerable<global::Quire.Native.PtcEquationEditor.ap.a_> b__;
    [global::Quire.Mirror.MirrorName("c")]
    private readonly global::Quire.Native.PtcEquationEditor.a5 c__;
    [MirrorVerified("Release IL")]
    public ap(a5 A_0)
    {
        c__ = A_0 ?? a5.a_;
        a__ = b();
        b__ = a();
    }
    [MirrorVerified("Release IL")]
    private a5 c() => c__;
    private global::System.Collections.Generic.IEnumerable<global::Quire.Native.PtcEquationEditor.ap.a_> b() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private global::System.Collections.Generic.IEnumerable<global::Quire.Native.PtcEquationEditor.ap.a_> a() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    public void an(ao A_0) => a(a__, A_0);
    [MirrorVerified("Release IL")]
    public void am(ao A_0) => a(b__, A_0);
    [MirrorVerified("Release IL")]
    private static void a(IEnumerable<a_> A_0, ao A_1)
    {
        foreach (a_ item in A_0)
        {
            item(A_1);
            if (A_1.f)
            {
                break;
            }
        }
    }
    [MirrorVerified("Release IL")]
    private static void al(ao A_0)
    {
        if (A_0.b.Current == null)
        {
            A_0.f = true;
        }
    }

    [MirrorVerified("Release IL")]
    [System.Runtime.CompilerServices.SkipLocalsInit]
    private static void ak(ao A_0)
    {
        if (A_0.b.Current.DescriptorName != "LIMIT_SIDE")
        {
            return;
        }

        A_0.f = true;
        ((LimitSideNodeInfo)A_0.b.Current.NodeInfo).Value = LimitSideNodeInfo.LimitSide.TwoSided;
        A_0.d = new NavigatorState(A_0.b.Current);
    }

    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    private void aj(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private void ai(ao A_0)
    {
        if (!A_0.b.Current.IsPlaceholder)
        {
            return;
        }
        bq nextNavigator = new bq(A_0.b).c(Direction.Right);
        if (nextNavigator.e() != null && nextNavigator.e().DescriptorName == "SUBTRACTION")
        {
            A_0.f = true;
            A_0.d = a(A_0.b.Current, A_0.h, A_0.c, Direction.Right);
        }
    }

    [MirrorVerified("Release IL")]
    [System.Runtime.CompilerServices.SkipLocalsInit]
    private void ah(ao A_0)
    {
        if (A_0.b.Current.DescriptorName == "EMPTY_FUNCTION_NAME")
        {
            a(A_0.b.Current.Parent, A_0.c, A_0.h, ref A_0.d, ref A_0.f);
            if (!A_0.d.Equals(NavigatorState.Empty))
            {
                A_0.d = A_0.d.ChangeCaretSide(Direction.Left);
                A_0.d = A_0.d.ChangeNodeSide(Direction.Indeterminate);
            }

            A_0.f = true;
        }
    }

    private void ag(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    private NavigatorState b(MathNode A_0, Direction A_1)
    {
        MathNode parent = A_0.ContainerRoot.Parent;
        MatrixNodeInfo matrixNodeInfo = (MatrixNodeInfo)parent.NodeInfo;
        List<MathNode> otherChildren = new List<MathNode>();
        parent.Children.Each((MathNode mathNode2) =>
        {
            if (mathNode2 != A_0)
            {
                otherChildren.Add(mathNode2);
            }
        });
        int rows = matrixNodeInfo.FullSize.Columns == 1 ? matrixNodeInfo.FullSize.Rows - 1 : matrixNodeInfo.FullSize.Rows;
        int columns = matrixNodeInfo.FullSize.Rows == 1 ? matrixNodeInfo.FullSize.Columns - 1 : matrixNodeInfo.FullSize.Columns;
        MathNode mathNode;
        if (parent.DescriptorName == "MATRIX")
        {
            mathNode = c().e().a(rows, columns, otherChildren.ToArray());
        }
        else
        {
            mathNode = c().e().a(new TableSize(rows, columns), 0, new TableCoordinate(0, 0), new TableSize(rows, columns), false, false, matrixNodeInfo, otherChildren.ToArray());
        }
        MathNode.Utilities.ReplaceNode(parent, mathNode);
        if (mathNode.IsRooted)
        {
            (mathNode.RootNode as RootMathNode).FireMatrixDescendantAdded(mathNode);
        }

        int indexInParent = A_0.IndexInParent;
        int index = indexInParent - (A_1 == Direction.Left ? 1 : 0);
        index = Math.Min(Math.Max(index, 0), mathNode.ChildCount - 1);
        return bq.c(index < indexInParent ? Direction.Right : Direction.Left, mathNode.Children[index]).f();
    }
    [MirrorVerified("Release IL")]
    private bool a(MathNode A_0, Direction A_1)
    {
        if (A_1 != Direction.Left && A_1 != Direction.Right)
        {
            throw new InvalidOperationException("Trying to get edges in an unsupported direction.");
        }

        bool isAtEdge = A_1 == Direction.Left ? A_0.ContainerRoot.IndexInParent == 0 : A_0.ContainerRoot.IndexInParent == A_0.ContainerRoot.Parent.ChildCount - 1;
        LinkedList<MathNodeAnalysisHandle> handles = c().f().b(A_0.ContainerRoot);
        bool isFirstOrLastHandle = A_1 == Direction.Left ? A_0 == handles.First.Value.Node : A_0 == handles.Last.Value.Node;
        return isAtEdge & isFirstOrLastHandle;
    }
    private void af(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private void ae(ao A_0)
    {
        MathNode current = A_0.b.Current;
        if (current == null || !current.IsLeafOperator || A_0.b.CaretSide != Direction.Indeterminate)
        {
            return;
        }

        A_0.f = true;
        MathNode mathNode = c().e().c();
        MathNode.Utilities.ReplaceNode(current, mathNode);
        A_0.d = bq.c(Direction.Left, mathNode).f();
    }
    [MirrorVerified("Release IL")]
    private void ad(ao A_0)
    {
        MathNode current = A_0.b.Current;
        if (current == null || !current.ReplaceWithChildOnDelete.HasValue)
        {
            return;
        }

        A_0.f = true;
        if (b(current))
        {
            MathNode mathNode = current[current.ReplaceWithChildOnDelete.Value];
            MathNode.Utilities.ReplaceNode(current, mathNode);
            A_0.d = bq.c(Direction.Right, mathNode).f();
        }
        else
        {
            A_0.d = NavigatorState.Empty;
        }
    }
    [MirrorVerified("Release IL")]
    private void ac(ao A_0)
    {
        MathNode current = A_0.b.Current;
        if (current.ChildCount != 1 || !current.IsFullContainer || current.Fixity == Fixity.Outfix || current.IsNary)
        {
            return;
        }

        Fixity fixity = current.Fixity;
        if (!((A_0.b.CaretSide == Direction.Indeterminate || fixity != Fixity.Prefix || (A_0.b.CaretSide != Direction.Right && A_0.c != Direction.Left)) && (fixity != Fixity.Suffix || (A_0.b.CaretSide != Direction.Left && A_0.c != Direction.Right))))
        {
            return;
        }

        A_0.f = true;
        MathNode mathNode = current[0];
        MathNode.Utilities.ReplaceNode(current, mathNode);
        MathNode parent = mathNode.Parent;
        int indexInParent = mathNode.IndexInParent;
        c().b().a(parent);
        c().d().a(mathNode.EquationRootNode, A_0.h);
        A_0.d = bq.c(Direction.Left, parent[indexInParent]).f();
    }
    private void ab(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void aa(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private void z(ao A_0)
    {
        MathNode mathNode = A_0.b.Current;
        MathNode parent = mathNode.Parent;
        int operatorPartIndex = -1;
        if (A_0.b.OperatorPartIndex.HasValue)
        {
            operatorPartIndex = A_0.b.OperatorPartIndex.Value;
        }

        if (mathNode.IsPairNary)
        {
            if (A_0.b.CaretSide == A_0.c)
            {
                return;
            }

            A_0.f = true;
        }

        if (!mathNode.IsPairNary)
        {
            if (!parent.IsPairNary || !mathNode.IsInherentChildOfParent)
            {
                return;
            }

            if (A_0.b.CaretSide != A_0.c)
            {
                if (mathNode.ChildCount == 1 && mathNode[0].IsPlaceholder)
                {
                    A_0.f = true;
                }

                return;
            }

            operatorPartIndex = parent.ElementIndexOfChild(mathNode.IndexInParent);
            mathNode = parent;
        }

        if (!mathNode.IsPairNary)
        {
            return;
        }

        MathNode replacement = null;
        if (mathNode.AreAllChildrenEmpty() && A_0.b.CaretSide != Direction.Indeterminate && A_0.b.Current.IsPairNary)
        {
            A_0.f = true;
            replacement = c().e().c();
            MathNode.Utilities.ReplaceNode(mathNode, replacement);
            A_0.d = bq.c(Direction.Left, replacement).f();
            return;
        }

        if (operatorPartIndex < 0)
        {
            return;
        }

        if (operatorPartIndex == 0)
        {
            if (!mathNode.AreAllNonPrimalChildrenEmpty())
            {
                return;
            }

            A_0.f = true;
            if (mathNode.AreAllChildrenEmpty() && A_0.b.Current.IsInherentChildOfParent && A_0.b.CaretSide != A_0.c)
            {
                replacement = c().e().c();
                MathNode.Utilities.ReplaceNode(mathNode, replacement);
            }
            else
            {
                for (int childIndex = 0; childIndex < mathNode.ChildCount; childIndex++)
                {
                    if (mathNode.IsPrimalChild(childIndex))
                    {
                        if (replacement == null)
                        {
                            replacement = mathNode[childIndex];
                        }
                        else
                        {
                            replacement.MergeNode(mathNode[childIndex]);
                        }
                    }
                }

                MathNode.Utilities.ReplaceNode(mathNode, replacement);
                NavigatorState navigatorState = MathNode.Utilities.MergeWithPreviousProgram(replacement, A_0.c);
                if (!navigatorState.Equals(NavigatorState.Empty))
                {
                    A_0.d = navigatorState;
                    return;
                }

                if (!c().c().a(ref replacement, A_0.h, null, false))
                {
                    return;
                }
            }

            A_0.d = bq.c(Direction.Left, replacement).f();
            return;
        }

        A_0.f = true;
        int partPosition = mathNode.NavigablePartPositions[operatorPartIndex];
        bool isLastPart = mathNode.HasLastElement && partPosition == mathNode.ChildCount - 1;
        if (!isLastPart && !mathNode[partPosition].IsPlaceholder)
        {
            return;
        }

        Direction direction = DirectionOps.Opposite(A_0.c);
        MathNode target;
        if (A_0.b.Current.IsInherentChildOfParent && A_0.b.CaretSide != A_0.c)
        {
            mathNode.RemoveChildren(partPosition, isLastPart ? 1 : 2);
            int adjacentIndex = partPosition;
            if (A_0.c == Direction.Left)
            {
                adjacentIndex--;
            }

            if (adjacentIndex >= mathNode.ChildCount)
            {
                adjacentIndex = mathNode.ChildCount - 1;
                direction = Direction.Right;
            }

            target = mathNode[adjacentIndex];
            A_0.d = bq.c(direction, target).f();
            return;
        }

        int anotherIndex = partPosition + (!isLastPart ? 1 : 0);
        MathNode anotherNode = mathNode[anotherIndex];
        int previousIndex = partPosition - 1;
        MathNode previous = mathNode[previousIndex];
        int previousChildCount = previous.ChildCount;
        previous.MergeNode(anotherNode);
        mathNode.RemoveChildren(partPosition, isLastPart ? 1 : 2);
        replacement = previous;
        if (A_0.c == Direction.Left)
        {
            previousChildCount--;
        }

        target = replacement[previousChildCount];
        A_0.d = bq.c(direction, target).f();
    }
    private void y(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private void x(ao A_0)
    {
        if (A_0.b.CaretSide != Direction.Indeterminate)
        {
            return;
        }
        MathNode current = A_0.b.Current;
        A_0.g = current;
        a(current, A_0.c, A_0.h, ref A_0.d, ref A_0.f);
    }

    [MirrorVerified("Release IL")]
    private void w(ao A_0)
    {
        MathNode current = A_0.b.Current;
        if (current.DescriptorName != "ComboBoxControl")
        {
            return;
        }

        if (DirectionOps.Opposite(A_0.c) != A_0.b.CaretSide && A_0.b.CaretSide != Direction.Indeterminate)
        {
            return;
        }

        if (current.NodeInfo.IsEquivalentTo(new ComboBoxControlNodeInfo()))
        {
            MathNode mathNode = c().e().a("PLACEHOLDER", Array.Empty<MathNode>());
            MathNode.Utilities.ReplaceNode(current, mathNode);
            A_0.d = bq.c(A_0.c, mathNode).f();
        }
        else
        {
            A_0.a(new TypeoverState(current, current, A_0.b));
        }

        A_0.f = true;
    }
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    private void v(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs (IL field/branch order)")]
    private static void u(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    private void t(ao A_0)
    {
        aw analysis = c().f();
        LinkedList<MathNodeAnalysisHandle> a_ = analysis.b(A_0.b.Current.ContainerRoot);
        LinkedListNode<MathNodeAnalysisHandle> linkedListNode = aw.a(analysis.c(a_, A_0.b.Current), A_0.c);
        NavigatorState navigatorState = new bq(A_0.b).b(A_0.c);
        if (navigatorState.Current != null && linkedListNode != null && linkedListNode.Value.Node.NavigablePartCount > 0)
        {
            MathNode node = linkedListNode.Value.Node;
            int branchIndexInAncestor = navigatorState.Current.GetBranchIndexInAncestor(node);
            if (branchIndexInAncestor != -1 && node.IsContainerSlot(branchIndexInAncestor))
            {
                int value = 0;
                A_0.b = new NavigatorState(node, Direction.Indeterminate, value);
                return;
            }
        }
        A_0.b = navigatorState;
        if (A_0.b.Current != null && A_0.b.Current.NoLogicOnlyVisual)
        {
            A_0.b = new NavigatorState(A_0.b.Current.Parent);
        }
    }
    [MirrorVerified("Release IL")]
    private void s(ao A_0)
    {
        MathNode current = A_0.b.Current;
        if (current.Family != OperatorFamily.Program)
        {
            return;
        }

        if (A_0.c == A_0.b.CaretSide)
        {
            return;
        }

        MathNode onlyChild = null;
        for (int index = 0; index < current.ChildCount; index++)
        {
            if (!current.Children[index].IsPlaceholder)
            {
                if (onlyChild != null)
                {
                    return;
                }

                onlyChild = current.Children[index];
            }
        }

        if (A_0.b.CaretSide == Direction.Right && onlyChild != null)
        {
            return;
        }

        A_0.f = true;
        if (onlyChild == null)
        {
            onlyChild = c().e().c();
        }

        MathNode.Utilities.ReplaceNode(current, onlyChild);
        if (!c().c().a(ref onlyChild, A_0.h, null, false))
        {
            return;
        }

        A_0.d = bq.c(Direction.Left, onlyChild).f();
    }
    [MirrorVerified("Release IL")]
    private void r(ao A_0)
    {
        MathNode current = A_0.b.Current;
        MathNode parent;
        int indexInParent;
        if (current.Family != OperatorFamily.Program)
        {
            return;
        }

        parent = current.Parent;
        if (parent.Family != OperatorFamily.Program)
        {
            return;
        }

        if (A_0.b.CaretSide == Direction.Right || A_0.c == A_0.b.CaretSide)
        {
            return;
        }

        A_0.f = true;
        indexInParent = current.IndexInParent;
        parent.UpdateChildren(indexInParent, 1, current.Children.ToArray());
        A_0.d = bq.c(Direction.Left, parent[indexInParent]).f();
    }

    [MirrorVerified("Release IL")]
    private void q(ao A_0)
    {
        MathNode current = A_0.b.Current;
        if (!current.IsPlaceholder)
        {
            return;
        }

        MathNode parent = current.Parent;
        int indexInParent;
        if (parent.Family != OperatorFamily.Program)
        {
            return;
        }

        if (parent.ChildCount == 1)
        {
            if (parent.IsInherentChildOfParent)
            {
                return;
            }

            A_0.f = true;
            MathNode mathNode = c().e().c();
            MathNode.Utilities.ReplaceNode(parent, mathNode);
            A_0.d = new NavigatorState(mathNode);
            return;
        }

        A_0.f = true;
        indexInParent = current.IndexInParent;
        parent.RemoveChildren(indexInParent, 1);
        if (A_0.c == Direction.Right)
        {
            if (indexInParent < parent.ChildCount)
            {
                A_0.d = bq.c(Direction.Left, parent[indexInParent]).f();
            }
            else
            {
                A_0.d = bq.c(Direction.Right, parent[parent.ChildCount - 1]).f();
            }
        }
        else if (A_0.c == Direction.Left)
        {
            if (indexInParent > 0)
            {
                A_0.d = bq.c(Direction.Right, parent[indexInParent - 1]).f();
            }
            else
            {
                A_0.d = bq.c(Direction.Left, parent[0]).f();
            }
        }
    }
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    private void p(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void o(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private void n(ao A_0)
    {
        bool isLinearTypeover = a(A_0);
        bool isEvaluationTypeover = b(A_0);
        if (!isLinearTypeover && !isEvaluationTypeover)
        {
            return;
        }
        A_0.f = true;
        MathNode current = A_0.b.Current;
        MathNode mathNode;
        if (current.IsEvaluation)
        {
            mathNode = current;
        }
        else
        {
            mathNode = current.GetNearestEvaluationAncestor();
            if (isEvaluationTypeover && A_0.c == Direction.Right && mathNode.DescriptorName == "SYMBOLIC_EVALUATION" && current.GetBranchIndexInAncestor(mathNode) == mathNode.ChildCount - 1)
            {
                mathNode = mathNode.GetNearestEvaluationAncestor();
            }
        }
        MathNode node = c().f().b(mathNode).Last.Value.Node;
        LinearSegment linearSegment = new LinearSegment(mathNode, node);
        a(linearSegment);
        A_0.a(new TypeoverState(linearSegment, A_0.b, includePrimalChildren: true));
    }
    [MirrorVerified("Release IL")]
    private static void m(ao A_0)
    {
        if (A_0.b.Current.DescriptorName != "LIMIT_SIDE")
        {
            return;
        }
        A_0.f = true;
        A_0.a(null);
    }
    [MirrorVerified("Release IL")]
    private static void l(ao A_0)
    {
        NavigatorState navState = A_0.b;
        MathNode current = navState.Current;
        if (current.DescriptorName != "ComboBoxControl")
        {
            return;
        }

        if (navState.WhatSideOfTheNodeIsTheCaret() == A_0.c)
        {
            return;
        }

        A_0.a(new TypeoverState(current, current, navState));
        A_0.f = true;
    }
    [MirrorVerified("Release IL")]
    private static void k(ao A_0)
    {
        NavigatorState navState = A_0.b;
        MathNode current = navState.Current;
        if (!current.CarriesValue)
        {
            return;
        }

        if (navState.WhatSideOfTheNodeIsTheCaret() == A_0.c)
        {
            return;
        }

        A_0.f = true;
        A_0.a(new TypeoverState(current, current, navState));
    }
    [MirrorVerified("Release IL")]
    private void j(ao A_0)
    {
        MathNode stepRange = null;
        if (A_0.b.Current.DescriptorName == "STEPRANGE")
        {
            stepRange = A_0.b.Current;
        }
        else
        {
            NavigatorState neighbor = new bq(A_0.b).b(A_0.c);
            if (!neighbor.Equals(NavigatorState.Empty) && neighbor.Current.DescriptorName == "STEPRANGE")
            {
                stepRange = neighbor.Current;
            }
        }
        if (stepRange != null)
        {
            aw analysis = c().f();
            A_0.a(new TypeoverState(analysis.b(stepRange[0]).First.Value.Node, analysis.b(stepRange[2]).Last.Value.Node, A_0.b));
            A_0.f = true;
        }
    }
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    [MirrorVerified("Release IL")]
    private static void i(ao A_0)
    {
        bool isEmptyFunctionLeft = A_0.b.Current.DescriptorName == "EMPTY_FUNCTION_NAME" && A_0.c == Direction.Left;
        NavigatorState navigatorState = A_0.b;
        if (!(A_0.b.Current.DescriptorName == "ARGUMENT_LIST") || A_0.b.NodeSide == Direction.Indeterminate)
        {
            bq navigator = new bq(A_0.b);
            if (isEmptyFunctionLeft)
            {
                navigatorState = navigator.b(DirectionOps.Opposite(A_0.c));
            }
            else
            {
                navigatorState = navigator.b(A_0.c);
            }
            if (NavigatorState.Empty.Equals(navigatorState))
            {
                return;
            }
        }

        if (navigatorState.Current.DescriptorName == "ARGUMENT_LIST" && navigatorState.NodeSide != Direction.Indeterminate)
        {
            A_0.f = true;
            MathNode parent = navigatorState.Current.Parent;
            MathNode current = navigatorState.Current;
            if (isEmptyFunctionLeft)
            {
                A_0.a(new TypeoverState(A_0.b.Current, current, A_0.b));
            }
            else
            {
                A_0.a(new TypeoverState(parent, current, A_0.b));
            }
        }
    }
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    [MirrorVerified("Release IL")]
    private static void h(ao A_0)
    {
        NavigatorState navigatorState = A_0.b;
        bool isRightward = false;
        if (!(A_0.b.Current.DescriptorName == "MATRIX_INDEX"))
        {
            if (A_0.c == Direction.Right)
            {
                isRightward = true;
            }

            bq navigator = new bq(A_0.b);
            navigatorState = navigator.b(A_0.c);
            if (NavigatorState.Empty.Equals(navigatorState))
            {
                return;
            }
        }

        if (navigatorState.Current.DescriptorName == "MATRIX_INDEX")
        {
            A_0.f = true;
            MathNode current = navigatorState.Current;
            MathNode left = navigatorState.Current[0];
            if (isRightward)
            {
                A_0.a(new TypeoverState(current, current, A_0.b));
            }
            else
            {
                A_0.a(new TypeoverState(left, current, A_0.b));
            }
        }
    }
    [MirrorVerified("Release IL")]
    private static void g(ao A_0)
    {
        if (A_0.c != DirectionOps.Opposite(A_0.b.CaretSide))
        {
            return;
        }
        bq navigatorHelper = new bq(A_0.b);
        MathNode current = A_0.b.Current;
        MathNode mathNode = navigatorHelper.a(A_0.c);
        if (mathNode.ContainerRoot == current.ContainerRoot)
        {
            return;
        }
        A_0.f = true;
        LinearSegment linearSegment = new LinearSegment(current, current);
        a(linearSegment);
        A_0.a(new TypeoverState(linearSegment, A_0.b));
        if (current.Fixity == Fixity.Special && mathNode.IsDescendentOf(current))
        {
            int pathIndex = mathNode.PathFromAncestor(current)[0];
            if (pathIndex == current.PrimalChildPosition || current[pathIndex].IsInherentChildOfParent)
            {
                A_0.a().IncludePrimalChildren = true;
            }
        }
    }
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    private void f(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private static void e(ao A_0)
    {
        bq navigatorHelper = new bq(A_0.b);
        MathNode current = A_0.b.Current;
        MathNode mathNode = navigatorHelper.a(A_0.c);
        if (mathNode == null || mathNode.ContainerRoot == current.ContainerRoot)
        {
            return;
        }
        MathNode parent = mathNode.ContainerRoot.Parent;
        MathNode containerRoot = current.ContainerRoot;
        if (containerRoot.Parent.IsPrimalChild(containerRoot.IndexInParent))
        {
            containerRoot = containerRoot.Parent.ContainerRoot;
        }
        if (parent.ContainerRoot != containerRoot)
        {
            return;
        }
        A_0.f = true;
        if (parent.IsPairNary)
        {
            int num = mathNode.GetBranchIndexInAncestor(parent) / 2;
            if (num > 0)
            {
                A_0.a(new TypeoverState(new NavigatorState(parent, Direction.Indeterminate, num), bq.c(Direction.Right, mathNode).f(), A_0.b));
                return;
            }
        }
        LinearSegment linearSegment = new LinearSegment(parent, parent);
        a(linearSegment);
        A_0.a(new TypeoverState(linearSegment, A_0.b));
    }
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    private void d(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [global::Quire.Mirror.MirrorBlocked("unfinished: Release IL shape differs")]
    private void c(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private static void a(LinearSegment A_0)
    {
        if (A_0.RightNode.DescriptorName == "INTEGRAL")
        {
            int index = A_0.RightNode.ChildCount - 1;
            A_0.RightNode = A_0.RightNode[index];
        }
        if (A_0.LeftNode.Parent.DescriptorName == "INTEGRAL" && A_0.LeftNode.IndexInParent == A_0.LeftNode.Parent.ChildCount - 1)
        {
            A_0.LeftNode = A_0.LeftNode.Parent;
        }
    }

    private void a(global::Quire.EquationEditor.Tree.MathNode A_0, global::Quire.Direction A_1, global::Quire.Native.PtcEquationEditor.ay A_2, ref global::Quire.EquationEditor.Tree.Navigation.NavigatorState A_3, ref bool A_4) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private global::Quire.EquationEditor.Tree.Navigation.NavigatorState a(global::Quire.EquationEditor.Tree.MathNode A_0, global::Quire.Native.PtcEquationEditor.ay A_1, global::Quire.Direction A_2, global::Quire.Direction A_3) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    private bool b(MathNode mathNode)
    {
        int[] containerSlots = mathNode.ContainerSlots;
        foreach (int slot in containerSlots)
        {
            if (!mathNode.IsPrimalChild(slot))
            {
                MathNode other = c().e().a(c().e().a(mathNode.DescriptorName, slot), Array.Empty<MathNode>());
                if (!mathNode[slot].IsEquivalentTo(other))
                {
                    return false;
                }
            }
        }

        return true;
    }
    private static LinkedListNode<MathNodeAnalysisHandle> a(LinkedListNode<MathNodeAnalysisHandle> node, Direction direction)
    {
        LinkedListNode<MathNodeAnalysisHandle> current = aw.a(node, direction);
        if (current == null)
        {
            throw new InvalidOperationException("Logic Error: Walked off edge of container while putting nodes in typeover");
        }

        while (true)
        {
            LinkedListNode<MathNodeAnalysisHandle> next = aw.a(current, direction);
            if (next == null || (!next.Value.Node.RestrictFromNavigation && @as.a(DirectionOps.Opposite(direction), next)))
            {
                break;
            }

            current = next;
        }

        if (direction == Direction.Right)
        {
            LinkedListNode<MathNodeAnalysisHandle> next = aw.a(current, direction);
            if (next != null && next.Value.Node.Fixity == Fixity.Suffix)
            {
                current = next;
            }
        }

        return current;
    }
    private bool b(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public bool a(global::Quire.Native.PtcEquationEditor.ao A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private bool a(global::Quire.EquationEditor.Tree.MathNode A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [global::Quire.Mirror.MirrorOf("ap+a, Ptc.EquationEditor")]
    private delegate void a_(global::Quire.Native.PtcEquationEditor.ao A_0);
    [global::Quire.Mirror.MirrorOf("ap+b, Ptc.EquationEditor")]
    private static partial class b_
    {
        public static global::Quire.Native.PtcEquationEditor.ap.a_ a;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ b;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ c;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ d;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ e;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ f;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ g;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ h;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ i;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ j;
        public static global::Quire.Native.PtcEquationEditor.ap.a_ k;
    }

    [global::Quire.Mirror.MirrorOf("ap+c, Ptc.EquationEditor")]
    private sealed partial class c_
    {
        [global::Quire.Mirror.MirrorName("a")]
        public global::Quire.EquationEditor.Tree.MathNode a_;
        public global::System.Collections.Generic.List<global::Quire.EquationEditor.Tree.MathNode> b;
        internal void a(global::Quire.EquationEditor.Tree.MathNode A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    [global::Quire.Mirror.MirrorOf("ap+d, Ptc.EquationEditor")]
    private sealed partial class d_
    {
        [global::Quire.Mirror.MirrorName("a")]
        public int a_;
        public int b;
        internal bool a(int A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    [global::Quire.Mirror.MirrorOf("ap+e, Ptc.EquationEditor")]
    private sealed partial class e_ : global::System.Collections.Generic.IEnumerable<global::Quire.Native.PtcEquationEditor.ap.a_>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Quire.Native.PtcEquationEditor.ap.a_>, global::System.Collections.IEnumerator, global::System.IDisposable
    {
        [global::Quire.Mirror.MirrorName("a")]
        private int a_;
        [global::Quire.Mirror.MirrorName("b")]
        private global::Quire.Native.PtcEquationEditor.ap.a_ b_;
        private int c;
        [global::Quire.Mirror.MirrorName("d")]
        public global::Quire.Native.PtcEquationEditor.ap d_;
        public e_(int A_0) { }
        void global::System.IDisposable.Dispose() { }
        bool global::System.Collections.IEnumerator.MoveNext() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        void global::System.Collections.IEnumerator.Reset() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        global::System.Collections.Generic.IEnumerator<global::Quire.Native.PtcEquationEditor.ap.a_> global::System.Collections.Generic.IEnumerable<global::Quire.Native.PtcEquationEditor.ap.a_>.GetEnumerator() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
        global::Quire.Native.PtcEquationEditor.ap.a_ global::System.Collections.Generic.IEnumerator<global::Quire.Native.PtcEquationEditor.ap.a_>.Current { get => throw global::Quire.Mirror.MirrorStub.NotImplemented(); }
        object global::System.Collections.IEnumerator.Current { get => throw global::Quire.Mirror.MirrorStub.NotImplemented(); }
    }

}
