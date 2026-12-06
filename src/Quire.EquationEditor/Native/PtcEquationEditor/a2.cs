#nullable disable
using Quire.Mirror;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Navigation;
using System.Runtime.CompilerServices;

namespace Quire.Native.PtcEquationEditor;

internal partial class a2
{
    [MirrorName("a")]
    private readonly a5 a__;

    [MirrorName("b")]
    private readonly global::System.Collections.Generic.IEnumerable<a_> b__;

    [MirrorName("c")]
    private readonly global::System.Collections.Generic.IEnumerable<a_> c__;

    public a2(a5 descriptorFactory)
    {
        a__ = descriptorFactory ?? a5.a_;
        b__ = b();
        c__ = a();
    }

    private global::System.Collections.Generic.IEnumerable<a_> b()
    {
        yield return a;
        yield return c_.a ??= new a_(p);
        yield return c_.b ??= new a_(o);
        yield return c_.c ??= new a_(n);
        yield return m;
        yield return l;
        yield return k;
        yield return j;
        yield return i;
        yield return h;
        yield return g;
        yield return c_.d ??= new a_(f);
        yield return d;
        yield return e;
        yield return c;
        yield return b;
    }

    private global::System.Collections.Generic.IEnumerable<a_> a()
    {
        yield return q;
    }

    public NavigatorState a(MathNode node, MathNode insertedNode, MathNodeDescriptor descriptor, bool isOvertype)
    {
        return a(node, (NavigatorState?)null, insertedNode, descriptor, isOvertype);
    }

    public NavigatorState a(
        MathNode node,
        NavigatorState? navigatorState,
        MathNode descriptorNode,
        MathNodeDescriptor descriptor,
        bool isOvertype)
    {
        b_ state = new(a__, node, navigatorState, descriptorNode, isOvertype ? a1.b : a1.a)
        {
            h = descriptorNode is null ? null : descriptorNode.NodeInfo,
            g = descriptor
        };

        foreach (a_ handler in b__)
        {
            handler(state);
            if (state.j)
            {
                break;
            }
        }

        return state.i;
    }

    public NavigatorState a(MathNode node, MathNode descriptorNode, a1 flags)
    {
        b_ state = new(a__, node, null, descriptorNode, flags)
        {
            h = descriptorNode.NodeInfo,
            g = descriptorNode.Descriptor
        };

        foreach (a_ handler in c__)
        {
            handler(state);
            if (state.j)
            {
                break;
            }
        }

        return state.i;
    }

    [SkipLocalsInit]
    private static void p(b_ state)
    {
        if (state.b__.Descriptor == state.g
            && ((state.b__.NodeInfo == null && state.h == null)
                || (state.b__.NodeInfo != null && state.b__.NodeInfo.IsEquivalentTo(state.h))))
        {
            state.j = true;
        }
    }

    [SkipLocalsInit]
    private static void o(b_ state)
    {
        if (state.b__.CarriesValue && state.b__.Descriptor == state.g)
        {
            MathNode.Utilities.ReplaceNode(state.b__, state.d_);
            state.i = bq.c(Direction.Left, state.d_).f();
            state.j = true;
        }
    }

    private static void n(b_ state)
    {
        d_ closure = new();
        closure.a_ = state;
        global::System.Predicate<IMathNodeDescriptor> predicate = closure.a;
        MathNode replacement = closure.a_.c().a(closure.a_.g, predicate);
        if (replacement != null)
        {
            closure.a_.g = replacement.Descriptor;
        }
    }

    private static void f(b_ state)
    {
        if (!state.b__.IsPlaceholder || state.g.DescriptorName != "OVERLOADED_BRACKET")
        {
            return;
        }

        MathNode matrix = state.c().a("MATRIX", global::System.Array.Empty<MathNode>());
        MathNode.Utilities.ReplaceNode(state.b__, matrix);
        state.i = new NavigatorState(matrix[0]);
        state.j = true;
    }

    private void d(b_ state)
    {
        if (!state.b())
        {
            return;
        }

        MathNode node = state.b__;
        MathNodeDescriptor descriptor = state.g;
        if (!node.IsLeafOperator)
        {
            return;
        }

        if (descriptor.ChildCount == 0 && !descriptor.IsLeafOperator)
        {
            return;
        }

        state.j = true;
        MathNode replacement = state.c().a(descriptor.DescriptorName, global::System.Array.Empty<MathNode>());
        MathNode.Utilities.ReplaceNode(node, replacement);
        int parentPrecedence = replacement.Parent.Precedence;
        if (!replacement.IsInContainerSlot && parentPrecedence > replacement.Precedence)
        {
            MathNode parent = state.c().a();
            MathNode.Utilities.InsertAsParent(replacement, parent, 0);
        }
        else
        {
            a__.d().a(replacement.ContainerRoot, state.f);
        }

        if (replacement.NavigablePartCount > 1)
        {
            state.i = new NavigatorState(replacement, Direction.Indeterminate, Direction.Left);
        }
        else
        {
            state.i = new NavigatorState(replacement);
        }
    }

    private void b(b_ state)
    {
        if (state.b__.DescriptorName == "STEPRANGE")
        {
            if (state.c_.Value.NodeSide == Direction.Left)
            {
                MathNode descriptor = state.d_;
                if (!descriptor.IsInfix && descriptor.Alternates.Length != 0)
                {
                    string[] alternates = descriptor.Alternates;
                    foreach (string alternate in alternates)
                    {
                        if (a__.e().c(alternate).Fixity == Fixity.Infix)
                        {
                            descriptor = a__.e().a(alternate, global::System.Array.Empty<MathNode>());
                            break;
                        }
                    }
                }

                if (descriptor.IsInfix)
                {
                    MathNode binaryOperator = descriptor;
                    binaryOperator[0] = state.b__[0].Clone();
                    binaryOperator[1] = state.b__[1].Clone();
                    MathNode end = state.b__[2].Clone();
                    MathNode range = a__.e().a("RANGE", binaryOperator, end);
                    MathNode.Utilities.ReplaceNode(state.b__, range);
                    state.i = new bq(range[0]).f();
                }
                else
                {
                    state.i = state.c_.Value;
                }
            }
            else
            {
                state.i = state.c_.Value;
            }

            state.j = true;
        }
    }

    private void e(b_ state)
    {
        MathNode node = state.b__;
        MathNodeDescriptor descriptor = state.g;
        if (!node.IsLeafOperator)
        {
            return;
        }

        if (descriptor.ChildCount == 0 && !descriptor.IsLeafOperator)
        {
            return;
        }

        state.j = true;
        MathNode containerRoot = node.ContainerRoot;
        MathNode parent = containerRoot.Parent;
        int indexInParent = containerRoot.IndexInParent;
        global::System.Collections.Generic.LinkedList<MathNodeAnalysisHandle> handles = state.d().b(containerRoot);
        global::System.Collections.Generic.LinkedListNode<MathNodeAnalysisHandle> nodeHandle = state.d().c(handles, node);
        MathNode replacement = state.c().a(descriptor.DescriptorName, global::System.Array.Empty<MathNode>());
        nodeHandle.Value = new MathNodeAnalysisHandle(replacement);
        MathNode analyzedRoot = a__.d().a(handles, null, state.f);
        parent[indexInParent] = analyzedRoot;
        if (analyzedRoot == null || !a__.c().a(ref parent, state.f, null, false))
        {
            return;
        }

        replacement = nodeHandle.Value.Node;
        if (replacement.NavigablePartCount > 1)
        {
            state.i = new NavigatorState(replacement, Direction.Indeterminate, Direction.Left);
        }
        else
        {
            state.i = new NavigatorState(replacement);
        }
    }

    private void h(b_ state)
    {
        bool insertBefore = false;
        if (state.b__.Fixity == Fixity.Prefix && state.g.IsInfix)
        {
            state.j = true;
            insertBefore = true;
        }
        else if (state.b__.Fixity == Fixity.Suffix && state.g.IsInfix)
        {
            state.j = true;
        }
        else
        {
            return;
        }

        MathNode containerRoot = state.b__.ContainerRoot;
        MathNode parent = containerRoot.Parent;
        int indexInParent = containerRoot.IndexInParent;
        global::System.Collections.Generic.List<MathNode> containerChildren = new();
        int[] containerSlots = state.b__.ContainerSlots;
        foreach (int index in containerSlots)
        {
            containerChildren.Add(state.b__[index]);
        }

        global::System.Collections.Generic.LinkedList<MathNodeAnalysisHandle> handles = state.d().a(
            state.b__.ContainerRoot,
            (global::System.Collections.Generic.IEnumerable<MathNode>)containerChildren);
        global::System.Collections.Generic.LinkedListNode<MathNodeAnalysisHandle> nodeHandle = state.d().c(handles, state.b__);
        MathNode replacement = state.c().a(state.g.DescriptorName, global::System.Array.Empty<MathNode>());
        if (replacement.Descriptor.InfoType != null && replacement.Descriptor.InfoType.IsInstanceOfType(state.h))
        {
            replacement.NodeInfo = state.h;
        }

        nodeHandle.Value = new MathNodeAnalysisHandle(replacement);
        if (insertBefore)
        {
            handles.AddBefore(nodeHandle, new MathNodeAnalysisHandle(state.c().c()));
        }
        else
        {
            handles.AddAfter(nodeHandle, new MathNodeAnalysisHandle(state.c().c()));
        }

        MathNode analyzedRoot = a__.d().a(handles, null, state.f);
        parent[indexInParent] = analyzedRoot;
        if (analyzedRoot == null || !a__.c().a(ref parent, state.f, null, false))
        {
            return;
        }

        state.i = new NavigatorState(nodeHandle.Value.Node);
    }

    private void i(b_ state)
    {
        if (!state.b())
        {
            return;
        }

        int childIndex = 0;
        if (state.b__.Fixity == Fixity.Prefix && state.g.IsInfix)
        {
            state.j = true;
            childIndex = 1;
        }
        else if (state.b__.Fixity == Fixity.Suffix && state.g.IsInfix)
        {
            state.j = true;
        }
        else
        {
            return;
        }

        MathNode replacement = state.c().a(state.g.DescriptorName, global::System.Array.Empty<MathNode>());
        replacement[childIndex] = state.b__[0];
        MathNode.Utilities.ReplaceNode(state.b__, replacement);
        int parentPrecedence = replacement.Parent.Precedence;
        if (!replacement.IsInContainerSlot && parentPrecedence > replacement.Precedence)
        {
            MathNode parent = state.c().a();
            MathNode.Utilities.InsertAsParent(replacement, parent, 0);
        }
        else
        {
            a__.d().a(replacement.ContainerRoot, state.f);
        }

        state.i = new NavigatorState(replacement);
    }

    private void j(b_ state)
    {
        if (!state.b__.IsUnary
            || !state.b__.IsFullContainer
            || state.b__.DescriptorName == "GROUPING"
            || !state.g.IsInfix)
        {
            return;
        }

        state.j = true;
        MathNode replacement = state.c().a(state.g.DescriptorName, global::System.Array.Empty<MathNode>());
        MathNode.Utilities.ReplaceNode(state.b__, replacement);
        int childIndex = 1;
        if (state.b__.Fixity == Fixity.Suffix)
        {
            childIndex = 0;
        }

        replacement[childIndex] = state.b__[0];
        a__.b().a(replacement);
        a__.d().a(replacement.EquationRootNode, state.f);
        state.i = new NavigatorState(replacement);
    }

    private void l(b_ state)
    {
        if (state.b__.Fixity == Fixity.Infix
            && state.b__.Parent.DescriptorName == "RANGE"
            && (state.d_.DescriptorName == "STEPRANGE" || state.d_.DescriptorName == "ARGUMENT_SEPARATOR"))
        {
            MathNode stepRange;
            MathNode start = state.b__[0].Clone();
            MathNode step = state.b__[1].Clone();
            MathNode end = state.b__.Parent[1].Clone();
            if (state.d_.DescriptorName == "STEPRANGE")
            {
                stepRange = state.d_;
                stepRange[0] = start;
                stepRange[1] = step;
                stepRange[2] = end;
            }
            else
            {
                stepRange = a__.e().a("STEPRANGE", start, step, end);
            }

            MathNode.Utilities.ReplaceNode(state.b__.Parent, stepRange);
            state.i = new bq(stepRange, Direction.Indeterminate, Direction.Left).f();
            state.j = true;
        }
    }

    private void g(b_ state)
    {
        if (state.g.Fixity != Fixity.Outfix)
        {
            return;
        }

        state.j = true;
        MathNode navigationNode = state.d_;
        MathNode parent = state.b__;
        if (state.b__.IsInfix && !state.b__.IsScopingBoundary)
        {
            if (!parent.IsScopable)
            {
                while (parent.MustScopeParent)
                {
                    parent = parent.Parent;
                }

                if (!parent.IsScopable)
                {
                    return;
                }
            }

            ak navigator = new();
            navigator.a(new NavigatorState(parent));
            a0 command = new bl(a__, navigator.t(), navigator.s(), Direction.Left, state.d_.Clone());
            command.a();
            navigationNode = parent.Parent;
        }
        else
        {
            MathNode.Utilities.InsertAsParent(parent, navigationNode, 0);
            a__.c().a(navigationNode[0], state.f);
            a__.c().a(navigationNode.ContainerRoot, state.f);
            MathNode containerRoot = navigationNode.ContainerRoot;
            bool analyzed;
            if (containerRoot == navigationNode)
            {
                analyzed = a__.c().a(ref navigationNode, state.f);
            }
            else
            {
                analyzed = a__.c().a(ref containerRoot, state.f);
            }

            if (!analyzed)
            {
                return;
            }
        }

        switch (state.b__.Fixity)
        {
            case Fixity.None:
            case Fixity.Outfix:
                state.i = bq.c(Direction.Left, navigationNode[0]).f();
                return;
            case Fixity.Special:
                state.i = state.c_.Value;
                return;
        }

        if (parent.RestrictFromNavigation)
        {
            state.i = bq.c(Direction.Left, navigationNode[0]).f();
        }
        else
        {
            state.i = new NavigatorState(parent);
        }
    }

    private void c(b_ state)
    {
        if (state.b__.ChildCount == 0 && (state.g.ChildCount > 0 || state.g.IsLeafOperator))
        {
            state.j = true;
        }
        else
        {
            return;
        }

        MathNode containerRoot = state.b__.ContainerRoot;
        MathNode originalRoot = containerRoot.Clone();
        MathNode parent = containerRoot.Parent;
        int indexInParent = containerRoot.IndexInParent;
        global::System.Collections.Generic.LinkedList<MathNodeAnalysisHandle> handles = state.d().a(
            state.b__.ContainerRoot,
            (global::System.Collections.Generic.IEnumerable<MathNode>)a(state.b__, state.b__.Descriptor, state.g));
        global::System.Collections.Generic.LinkedListNode<MathNodeAnalysisHandle> nodeHandle = state.d().c(handles, state.b__);
        MathNode replacement;
        if (state.d_ != null)
        {
            replacement = state.d_;
        }
        else
        {
            replacement = state.c().a(state.g.DescriptorName, global::System.Array.Empty<MathNode>());
        }

        if (replacement.Descriptor.InfoType != null && replacement.Descriptor.InfoType.IsInstanceOfType(state.h))
        {
            replacement.NodeInfo = state.h;
        }

        if (!replacement.HasVisualRepresentation)
        {
            nodeHandle.Value = new MathNodeAnalysisHandle(replacement, Fixity.None, Associativity.None);
        }
        else
        {
            nodeHandle.Value = new MathNodeAnalysisHandle(replacement);
        }

        MathNode analyzedRoot = a__.d().a(handles, null, state.f);
        parent[indexInParent] = analyzedRoot;
        if (analyzedRoot == null || !a__.c().a(ref parent, state.f, null, false))
        {
            return;
        }

        analyzedRoot = parent[indexInParent];
        if (analyzedRoot.IsEquivalentTo(originalRoot))
        {
            return;
        }

        MathNode firstChild;
        switch (nodeHandle.Value.Node.Fixity)
        {
            case Fixity.Prefix:
                state.i = bq.c(Direction.Left, nodeHandle.Value.Node[0]).f();
                break;
            case Fixity.Infix:
                if (nodeHandle.Value.Node.RestrictFromNavigation)
                {
                    if (nodeHandle.Value.Node[1].RestrictFromNavigation)
                    {
                        state.i = bq.c(Direction.Left, nodeHandle.Value.Node[0]).f();
                    }
                    else if (nodeHandle.Value.Node[1].Fixity == Fixity.Outfix)
                    {
                        state.i = bq.c(Direction.Left, nodeHandle.Value.Node[1][0]).f();
                    }
                    else
                    {
                        state.i = bq.c(Direction.Left, nodeHandle.Value.Node[1]).f();
                    }
                }
                else if (new bq(nodeHandle.Value.Node).a(Direction.Left).IsPlaceholder
                    && nodeHandle.Value.Node.Descriptor.InitialChildPosition == 0)
                {
                    state.i = new bq(nodeHandle.Value.Node).b(Direction.Left);
                }
                else
                {
                    state.i = new bq(nodeHandle.Value.Node).b(Direction.Right);
                }

                break;
            case Fixity.Suffix:
                state.i = new bq(nodeHandle.Value.Node).b(Direction.Left);
                break;
            case Fixity.Outfix:
            case Fixity.Special:
            {
                firstChild = nodeHandle.Value.Node[0];
                foreach (MathNode item in nodeHandle.Value.Node.WalkSubTree())
                {
                    if (item.IsPlaceholder)
                    {
                        firstChild = item;
                        break;
                    }
                }

                state.i = bq.c(Direction.Left, firstChild).f();
                break;
            }
            case Fixity.None:
                state.i = bq.c(Direction.Right, nodeHandle.Value.Node).f();
                break;
        }
    }

    private void m(b_ state)
    {
        if (!state.b() || state.d_.IgnoreOperandsOnOvertype)
        {
            return;
        }

        MathNode node = state.b__;
        IMathNodeDescriptor descriptorToMatch;
        if (state.d_.Descriptor == state.g)
        {
            descriptorToMatch = state.d_;
        }
        else
        {
            descriptorToMatch = state.g;
        }

        if (!a(node, descriptorToMatch))
        {
            return;
        }

        state.j = true;
        NearestNeighborSelector neighborSelector = new();
        MathNode[] neighbors = neighborSelector.SelectNeighbors(node);
        MathNodeDescriptor originalDescriptor = node.Descriptor;
        node.Descriptor = state.g;
        if (node.Children.Count == 2 && (neighbors[0].Parent != node || neighbors[1].Parent != node))
        {
            MathNode parent = neighbors[0].Parent;
            MathNode.Utilities.ReplaceNode(parent, neighbors[0]);
            parent[1] = node[0];
            node[0] = parent;
            MathNode rightChild = parent[1];
            MathNode secondNeighbor = neighbors[1];
            MathNode.Utilities.ReplaceNode(node, node[0]);
            MathNode.Utilities.ReplaceNode(rightChild, node[1]);
            MathNode.Utilities.ReplaceNode(secondNeighbor, node);
            node[0] = rightChild;
            node[1] = secondNeighbor;
        }

        foreach (MathNode child in node.Children)
        {
            if (child.NoLogicOnlyVisual && child.IsUnary)
            {
                MathNode.Utilities.ReplaceNode(child, child[0]);
            }
        }

        a__.b().a(node, originalDescriptor.ContainerSlots);
        foreach (MathNode child in node.Children)
        {
            if (!child.IsInContainerSlot && child.Precedence < node.Precedence)
            {
                MathNode newParent = state.c().a();
                MathNode.Utilities.InsertAsParent(child, newParent, 0);
            }
        }

        bool isInContainerSlot = node.Parent.IsContainerSlot(node.IndexInParent);
        bool parentHasHigherPrecedence = node.Parent.Precedence > node.Precedence;
        if (!isInContainerSlot & parentHasHigherPrecedence)
        {
            MathNode.Utilities.InsertAsParent(node, state.c().a(), 0);
        }

        aq selection = new();
        selection.a = state.b__;
        try
        {
            a__.c().a(node.ContainerRoot, selection, state.f);
            a__.c().a(node.ContainerRoot.ContainerRoot, selection, state.f);
            state.i = new NavigatorState(node);
        }
        catch (global::System.Exception)
        {
            state.i = NavigatorState.Empty;
        }
    }

    private void k(b_ state)
    {
        MathNode node = state.b__;
        IMathNodeDescriptor descriptorToMatch;
        if (state.d_.Descriptor == state.g)
        {
            descriptorToMatch = state.d_;
        }
        else
        {
            descriptorToMatch = state.g;
        }

        if (!a(node, descriptorToMatch))
        {
            return;
        }

        state.j = true;
        MathNodeDescriptor originalDescriptor = node.Descriptor;
        node.Descriptor = state.g;
        node.NodeInfo = state.h;
        foreach (MathNode child in node.Children)
        {
            if (child.NoLogicOnlyVisual && child.IsUnary)
            {
                MathNode.Utilities.ReplaceNode(child, child[0]);
            }
        }

        a__.b().a(node, originalDescriptor.ContainerSlots);
        global::System.Collections.Generic.List<MathNode> navigableChildren = a(node, originalDescriptor, state.g);
        a__.c().a(node.ContainerRoot, state.f, navigableChildren.ToArray());
        state.i = new NavigatorState(node);
    }

    private static global::System.Collections.Generic.List<MathNode> a(
        MathNode node,
        MathNodeDescriptor originalDescriptor,
        MathNodeDescriptor replacementDescriptor)
    {
        global::System.Collections.Generic.List<MathNode> navigableChildren = new(replacementDescriptor.ChildCount);
        int[] containerSlots = replacementDescriptor.ContainerSlots;
        foreach (int index in containerSlots)
        {
            if (!originalDescriptor.IsContainerSlot(index) && index < originalDescriptor.ChildCount)
            {
                navigableChildren.Add(node[index]);
            }
        }

        return navigableChildren;
    }

    private void q(b_ state)
    {
        if (!state.b__.IsPlaceholder || state.d_ == null)
        {
            return;
        }

        state.j = true;
        MathNode parent = state.b__.ContainerRoot.Parent;
        int indexInParent = state.b__.ContainerRoot.IndexInParent;
        bq navigator = bq.d(new NavigatorState(state.b__));
        NavigatorState nextState = NavigatorState.Empty;
        if (navigator != null && navigator.d(Direction.Right))
        {
            nextState = navigator.b(Direction.Right);
        }

        MathNode root = state.b__.RootNode;
        MathNode.Utilities.ReplaceNode(state.b__, state.d_);
        if (state.b())
        {
            a__.b().a(root);
        }

        aq selection = new() { e = state.a() };
        if (a__.c().a(state.d_.ContainerRoot, selection, state.f) == null)
        {
            return;
        }

        if (!a__.c().a(ref root, state.f, null, false))
        {
            return;
        }

        if (nextState.Current == null)
        {
            state.i = bq.c(Direction.Right, parent[indexInParent]).f();
        }
        else
        {
            state.i = new bq(nextState).b(Direction.Left);
        }
    }

    private void a(b_ state)
    {
        MathNode insertedNode = state.d_;
        if (!insertedNode.IsPairNarySubElement && !insertedNode.IsPairNary)
        {
            return;
        }

        if (insertedNode.IsPairNarySubElement)
        {
            state.j = true;
        }

        MathNode node = state.b__;
        NavigatorState navigator = state.c_.HasValue ? state.c_.Value : new NavigatorState(node);
        if (!node.IsPairNary || navigator.CaretSide != Direction.Indeterminate)
        {
            return;
        }

        if (insertedNode.DescriptorName != node.DescriptorName)
        {
            if (insertedNode.ParentPairNaryDescriptorName != node.DescriptorName)
            {
                return;
            }
        }

        state.j = true;
        if (node.HasLastElement && navigator.NodeSide == Direction.Right)
        {
            if (node.PairNaryNodeCoincideWithMiddleSubOperator(insertedNode.DescriptorName))
            {
                node.InsertChildren(node.ChildCount - 1, state.c().c());
                state.i = new NavigatorState(node, Direction.Indeterminate, Direction.Right);
                node.IsAlternateFormPairNary = insertedNode.DescriptorName == node.AlternateMiddleElementDescriptorName;
            }
        }
        else if (navigator.OperatorPartIndex == 0)
        {
            if (node.PairNaryNodeCoincideWithMiddleSubOperator(insertedNode.DescriptorName))
            {
                MathNode parent = node.Parent;
                int indexInParent = node.IndexInParent;
                MathNode previousNode = null;
                int? operatorPartIndex = null;
                if (node.IndexInParent > 0)
                {
                    previousNode = parent[indexInParent - 1];
                    operatorPartIndex = previousNode.NavigablePartCount;
                }

                if (parent.Family == OperatorFamily.Program
                    && previousNode != null
                    && previousNode.DescriptorName == node.DescriptorName
                    && !previousNode.HasLastElement
                    && previousNode.PairNaryNodeCoincideWithMiddleSubOperator(insertedNode.DescriptorName))
                {
                    previousNode.MergeNode(node);
                    parent.RemoveChildren(indexInParent, 1);
                    state.i = new NavigatorState(previousNode, Direction.Indeterminate, operatorPartIndex);
                    previousNode.IsAlternateFormPairNary = insertedNode.DescriptorName == previousNode.AlternateMiddleElementDescriptorName;
                }
            }
        }
        else if (insertedNode.DescriptorName == node.FirstElementDescriptorName
            || insertedNode.DescriptorName == node.DescriptorName)
        {
            MathNode parent = node.Parent;
            if (parent.Family != OperatorFamily.Program)
            {
                parent = state.c().a("PROGRAM", global::System.Array.Empty<MathNode>());
                MathNode.Utilities.InsertAsParent(node, parent, 0);
            }

            int operatorPartIndex = navigator.OperatorPartIndex.Value;
            int splitIndex = node.NavigablePartPositions[operatorPartIndex];
            bool isAlternateForm = node.IsAlternateFormPairNary;
            MathNode splitNode = node.SplitNode(splitIndex);
            splitNode.IsAlternateFormPairNary = isAlternateForm;
            parent.InsertChildren(node.IndexInParent + 1, splitNode);
            state.i = new NavigatorState(splitNode, Direction.Indeterminate, Direction.Left);
        }
        else if (navigator.OperatorPartIndex > 0
            && (!node.HasLastElement || navigator.OperatorPartIndex < node.ElementsCount - 1)
            && insertedNode.DescriptorName
                == (node.IsAlternateFormPairNary ? node.MiddleElementDescriptorName : node.AlternateMiddleElementDescriptorName))
        {
            node.IsAlternateFormPairNary = !node.IsAlternateFormPairNary;
            state.i = navigator;
        }
    }

    private static bool a(IMathNodeDescriptor first, IMathNodeDescriptor second)
    {
        if (second.ChildCount != first.ChildCount)
        {
            return false;
        }

        if (second.Fixity != first.Fixity)
        {
            return false;
        }

        if (second.IsLeafOperator != first.IsLeafOperator)
        {
            return false;
        }

        if (first.Fixity == Fixity.Special)
        {
            if (first.ContainerSlots.Length != second.ContainerSlots.Length)
            {
                return false;
            }

            if (first.NavigablePartPositions.Length != second.NavigablePartPositions.Length)
            {
                return false;
            }

            for (int index = 0; index < first.ContainerSlots.Length; index++)
            {
                if (first.ContainerSlots[index] != second.ContainerSlots[index])
                {
                    return false;
                }
            }

            for (int index = 0; index < first.NavigablePartPositions.Length; index++)
            {
                if (first.NavigablePartPositions[index] != second.NavigablePartPositions[index])
                {
                    return false;
                }
            }
        }

        return true;
    }

    partial class d_
    {
        [MirrorName("a")]
        public b_ a_;

        internal bool a(IMathNodeDescriptor descriptor)
        {
            if (a2.a((IMathNodeDescriptor)a_.b__.Descriptor, descriptor))
            {
                return true;
            }

            if (a_.b__.Fixity == Fixity.Suffix && descriptor.IsInfix)
            {
                return true;
            }

            return false;
        }

        [MirrorVerified("Release IL")]
        public d_() { }
    }

    partial class b_
    {
        [MirrorName("a")]
        public readonly a5 a_;

        [MirrorName("b")]
        public readonly MathNode b__;

        [MirrorName("c")]
        public readonly NavigatorState? c_;

        [MirrorName("d")]
        public readonly MathNode d_;

        private readonly a1 e;
        public readonly ay f;
        public MathNodeDescriptor g;
        public INodeInfo h;
        public NavigatorState i;
        public bool j;

        public b_(a5 descriptorFactory, MathNode node, NavigatorState? navigatorState, MathNode descriptorNode, a1 flags)
        {
            a_ = descriptorFactory;
            b__ = node;
            c_ = navigatorState;
            d_ = descriptorNode;
            e = flags;
            f = new ay();
        }

        public bool b() => e.HasFlag(a1.b);

        public bool a() => !e.HasFlag(a1.c);

        [MirrorVerified("Release IL")]
        public aw d() => a_.f();

        [MirrorVerified("Release IL")]
        public r c() => a_.e();
    }

    private static partial class c_
    {
        public static a_ a;
        public static a_ b;
        public static a_ c;
        public static a_ d;
    }
}
