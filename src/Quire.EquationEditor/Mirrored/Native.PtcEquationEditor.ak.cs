#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Scoping;
using Quire.Mirror;
using Quire.Undo;

namespace Quire.Native.PtcEquationEditor;

internal partial class ak
{
    [MirrorName("a")]
    private readonly aw a__ = new aw();

    [MirrorName("b")]
    private readonly ax b_ = ax.a__;

    [MirrorName("c")]
    private readonly a4 c_ = a4.b_;

    [MirrorName("d")]
    private readonly NearestNeighborSelector d_ = new NearestNeighborSelector();

    [MirrorName("e")]
    private readonly an e_;

    [MirrorName("f")]
    private NavigatorState f_ = NavigatorState.Empty;

    [MirrorName("g")]
    private al g_;

    [MirrorName("h")]
    private readonly Stack<al> h_ = new Stack<al>();

    [MirrorName("i")]
    private bool i_;

    [MirrorName("j")]
    private bool j_;

    [SkipLocalsInit]
    public ak()
    {
        e_ = new an(a__);
    }

    public ak x()
    {
        var clone = new ak();
        clone.f_ = f_;
        clone.g_ = ((g_ != null) ? g_.a() : null);
        var saved = h_.ToArray();
        for (var index = saved.Length - 1; index >= 0; index--)
        {
            clone.h_.Push(saved[index].a());
        }

        clone.i_ = i_;
        clone.j_ = j_;
        return clone;
    }

    public ak c(MathNode root)
    {
        var clone = new ak();
        var path = new s(f_.Current);
        clone.f_ = f_.ChangeCurrent(path.b(root));
        clone.g_ = ((g_ != null) ? g_.b(root) : null);
        var saved = h_.ToArray();
        for (var index = saved.Length - 1; index >= 0; index--)
        {
            clone.h_.Push(saved[index].b(root));
        }

        clone.i_ = i_;
        clone.j_ = j_;
        return clone;
    }

    public string w()
    {
        if (!r())
        {
            return string.Empty;
        }

        using (new CommandScope(new CompoundCommand()))
        {
            if (LinearSegment.IsContinuousNaryChildren(g_.LeftNode, g_.RightNode))
            {
                var leftRoot = g_.LeftNode.ContainerRoot;
                var rightRoot = g_.RightNode.ContainerRoot;
                var parent = leftRoot.Parent;
                var indexInParent = leftRoot.IndexInParent;
                var count = rightRoot.IndexInParent - indexInParent + 1;
                var children = new MathNode[count];
                for (var index = 0; index < count; index++)
                {
                    children[index] = parent.Children[indexInParent + index].Clone();
                }

                return global::Quire.Native.PtcEquationEditor.r.a_.a(parent.DescriptorName, children).SExpression;
            }

            var containerRoot = g_.LeftNode.ContainerRoot;
            var leftPath = new s(g_.LeftNode, containerRoot);
            var rightPath = new s(g_.RightNode, containerRoot);
            var copy = containerRoot.Clone();
            new RootMathNode(copy);
            var nodes = a__.b(copy);
            var scoped = a__.a(nodes, leftPath.b(copy), rightPath.b(copy));
            return c_.a(scoped).SExpression;
        }
    }

    public Direction v()
    {
        if (g_ == null)
        {
            return Direction.Indeterminate;
        }

        return g_.d();
    }

    public void e(Direction direction)
    {
        if (direction == Direction.Indeterminate)
        {
            throw new ArgumentException("Left or Right please", "value");
        }

        if (g_ != null)
        {
            g_.a(DirectionOps.Opposite(direction));
        }
    }

    public Direction u()
    {
        if (g_ == null)
        {
            return Direction.Indeterminate;
        }

        return g_.c();
    }

    public MathNode t()
    {
        if (g_ != null)
        {
            return g_.LeftNode;
        }

        return null;
    }

    public MathNode s()
    {
        if (g_ != null)
        {
            return g_.RightNode;
        }

        return null;
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad calls LinearSegment.b(), a method sharing its name with the const field b; C# cannot declare both.")]
    public bool r() => throw MirrorStub.NotImplemented();

    private IList<MathNode> p()
    {
        if (!r())
        {
            return new MathNode[0];
        }

        var containerRoot = g_.LeftNode.ContainerRoot;
        LinkedList<MathNodeAnalysisHandle> nodes;
        if (o())
        {
            containerRoot = containerRoot.Parent;
            nodes = a__.a(containerRoot, containerRoot.Children);
        }
        else
        {
            nodes = a__.b(containerRoot);
        }

        var scoped = a__.a(nodes, g_.LeftNode, g_.RightNode);
        var result = new MathNode[scoped.Count];
        var entry = scoped.First;
        for (var index = 0; index < scoped.Count; index++)
        {
            result[index] = entry.Value.Node;
            entry = entry.Next;
        }

        return result;
    }

    private bool o()
    {
        if (r())
        {
            return LinearSegment.IsContinuousNaryChildren(g_.LeftNode, g_.RightNode);
        }

        return false;
    }

    public ScopedNodes n()
    {
        if (!o())
        {
            return new ScopedNodes(a__.a(p()));
        }

        return new ScopedNodes(new List<IList<MathNode>> { p() }, scopeAsSingleBlock: true);
    }

    public bool m()
    {
        if (g_.b())
        {
            return true;
        }

        foreach (var item in h_)
        {
            if (item.b())
            {
                return true;
            }
        }

        return false;
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad compares the segment's right node with ceq/brtrue after the left-node bne.un.s; Roslyn ends the || chain with beq.s.")]
    public bool l() => throw MirrorStub.NotImplemented();

    private bool a(MathNode first, MathNode last, List<MathNode> nodes)
    {
        if (last.AdjacentSubexpressionRoot == null || !last.AdjacentSubexpressionRoot.IsScopable)
        {
            return false;
        }

        if (first.IsScopeRoot || last.IsScopeRoot)
        {
            return false;
        }

        if ((v() == Direction.Right || last.RightAdjacentSubexpression(considerAssociativity: false) == null) && first.LeftAdjacentSubexpression(considerAssociativity: false) != null)
        {
            nodes.Insert(0, first.LeftAdjacentSubexpression(considerAssociativity: false));
            var segment = a(v(), nodes);
            g_ = segment;
            return true;
        }

        if ((v() == Direction.Left || first.LeftAdjacentSubexpression(considerAssociativity: false) == null) && last.RightAdjacentSubexpression(considerAssociativity: false) != null)
        {
            nodes.Add(last.RightAdjacentSubexpression(considerAssociativity: false));
            var segment = a(v(), nodes);
            g_ = segment;
            return true;
        }

        return false;
    }

    public void k()
    {
        if (!r())
        {
            return;
        }

        var direction = u();
        if (h_.Count > 0)
        {
            g_ = h_.Pop();
            g_.a(direction);
        }
        else if (i_)
        {
            g_ = null;
        }
        else if (j_)
        {
            c(u());
        }
        else
        {
            c(v());
        }
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad materializes the segment-changed test as ceq/ceq/br before brtrue; Roslyn branches directly.")]
    public void j() => throw MirrorStub.NotImplemented();

    public void e(NavigatorState state)
    {
        d(state);
        i_ = true;
        j();
    }

    public void i()
    {
        f_ = NavigatorState.Empty;
        g_ = null;
        h_.Clear();
        i_ = false;
        j_ = false;
    }

    private void d(NavigatorState state)
    {
        i();
        f_ = state;
    }

    private void a(NavigatorState state, bool flag)
    {
        i();
        f_ = state;
        j_ = flag;
    }

    public void a(ak source)
    {
        f_ = source.f_;
        g_ = ((source.g_ != null) ? source.g_.a() : null);
        var saved = source.h_.ToArray();
        for (var index = saved.Length - 1; index >= 0; index--)
        {
            h_.Push(saved[index].a());
        }

        i_ = source.i_;
        j_ = source.j_;
    }

    private void a(NavigatorState state, Direction direction)
    {
        a(state, j_);
        d(direction);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad keeps the float NodeInfoValueLength on the evaluation stack across the caret nullable temporaries; Roslyn evaluates the caret first.")]
    public void a(NavigatorState startState) => throw MirrorStub.NotImplemented();

    public void a(IMemento memento)
    {
        if (memento == null)
        {
            throw new ArgumentNullException("memento", "AAARRRGEHHH...We told you not to do that.");
        }

        var saved = memento as a_;
        if (saved == null)
        {
            return;
        }

        saved.a(this);
    }

    public bool b(MathNode node)
    {
        if (!r())
        {
            return false;
        }

        return g_.IsInSegment(node);
    }

    public Direction a(NavigatorState state, MathNode target, Direction direction)
    {
        d(state);
        return a(target, direction);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad materializes the do/while exit test (a == b || a != null && a.Equals(b)) as a bool before brfalse, and numbers the result local first.")]
    private Direction a(MathNode target, Direction direction) => throw MirrorStub.NotImplemented();

    private void d(Direction direction)
    {
        if (direction == Direction.Indeterminate)
        {
            throw new ArgumentException("pick a damn direction", "scopeDirection");
        }

        if (r())
        {
            throw new InvalidOperationException("An initial node is already selected");
        }

        var segmentDirection = DirectionOps.Opposite(direction);
        if (!j_)
        {
            segmentDirection = direction;
        }

        MathNode left = null;
        MathNode right = null;
        var nodes = a__.b(f_.Current.ContainerRoot);
        var entry = aw.a(a__.c(nodes, f_.Current), direction);
        if (f_.WhatSideOfTheNodeIsTheCaret() == DirectionOps.Opposite(direction) || f_.WhatSideOfTheNodeIsTheCaret() == Direction.Indeterminate)
        {
            if (entry == null && f_.Current.IsPlaceholder && b(direction))
            {
                return;
            }

            left = f_.Current;
            right = f_.Current;
        }
        else if (entry != null)
        {
            if (entry.Value.Node.IsScopingBoundary)
            {
                return;
            }

            left = entry.Value.Node;
            right = entry.Value.Node;
        }
        else
        {
            var parent = f_.Current.ContainerRoot.Parent;
            if (parent.IsRoot || parent.IsScopingBoundary)
            {
                return;
            }

            if (b(direction))
            {
                return;
            }

            left = parent;
            right = parent;
            nodes = a__.b(parent.ContainerRoot);
        }

        g_ = new al(left, right, segmentDirection);
        a(nodes, true);
    }

    private void a(LinkedList<MathNodeAnalysisHandle> nodes, bool expand)
    {
        var leftEntry = a__.c(nodes, g_.LeftNode);
        var rightEntry = a__.c(nodes, g_.RightNode);
        if (leftEntry == null || rightEntry == null)
        {
            throw new InvalidOperationException("Bad Developer: Logic error, linear list does not include scoped nodes");
        }

        do
        {
            if (!expand && g_.e() && g_.LeftNode.Fixity != Fixity.None)
            {
                c();
                return;
            }

            a(ref nodes, expand);
            leftEntry = a__.c(nodes, g_.LeftNode);
            rightEntry = a__.c(nodes, g_.RightNode);
            if (@as.a(Direction.Left, leftEntry))
            {
                var leftDirection = (expand ? Direction.Left : Direction.Right);
                var candidate = aw.a(leftEntry, leftDirection);
                while (candidate != null && @as.a(Direction.Left, candidate))
                {
                    if (candidate == rightEntry)
                    {
                        candidate = null;
                    }
                    else
                    {
                        candidate = aw.a(candidate, leftDirection);
                    }
                }

                if (candidate == null)
                {
                    c();
                    return;
                }

                g_.LeftNode = candidate.Value.Node;
            }

            if (@as.a(Direction.Right, rightEntry))
            {
                var rightDirection = (expand ? Direction.Right : Direction.Left);
                var candidate = aw.a(rightEntry, rightDirection);
                while (candidate != null && @as.a(Direction.Right, candidate))
                {
                    if (candidate == leftEntry)
                    {
                        candidate = null;
                    }
                    else
                    {
                        candidate = aw.a(candidate, rightDirection);
                    }
                }

                if (candidate == null)
                {
                    c();
                    return;
                }

                g_.RightNode = candidate.Value.Node;
            }
        }
        while ((g_.LeftNode.MustScopeParent && !a(g_.LeftNode.Parent)) || (g_.RightNode.MustScopeParent && !a(g_.RightNode.Parent)));
        if (g_.e() && !g_.LeftNode.IsScopable)
        {
            if (!expand)
            {
                c();
                return;
            }

            var direction = v();
            if (!j_)
            {
                direction = u();
            }

            var next = aw.a(a__.c(nodes, g_.GetNodeFromDirection(direction)), direction);
            if (next != null)
            {
                g_.SetNode(direction, next.Value.Node);
            }
            else
            {
                var parent = g_.LeftNode.ContainerRoot.Parent;
                if (parent.IsRoot)
                {
                    g_ = null;
                    return;
                }

                g_.a(parent);
                nodes = a__.b(parent.ContainerRoot);
            }

            a(nodes, expand);
        }
    }

    private void a(ref LinkedList<MathNodeAnalysisHandle> nodes, bool expand)
    {
        if (g_.LeftNode.MustScopeParent || g_.RightNode.MustScopeParent)
        {
            if (!expand)
            {
                al narrowed = null;
                if (g_.LeftNode.MustScopeParent && !a(g_.LeftNode.Parent))
                {
                    narrowed = new al(g_);
                    var entry = aw.a(a__.c(nodes, narrowed.LeftNode), Direction.Right);
                    if (entry != null)
                    {
                        narrowed.LeftNode = entry.Value.Node;
                    }
                }
                else if (g_.RightNode.MustScopeParent && !a(g_.RightNode.Parent))
                {
                    narrowed = new al(g_);
                    var entry = aw.a(a__.c(nodes, narrowed.RightNode), Direction.Left);
                    if (entry != null)
                    {
                        narrowed.RightNode = entry.Value.Node;
                    }
                }

                if (narrowed != null)
                {
                    g_ = narrowed;
                }
            }
            else
            {
                var parent = g_.LeftNode.Parent;
                al widened = null;
                if (g_.e())
                {
                    widened = new al(g_);
                    widened.a(parent);
                }
                else if (g_.LeftNode.MustScopeParent && !a(g_.LeftNode.Parent))
                {
                    widened = new al(g_);
                    if (widened.LeftNode == widened.LeftNode.ContainerRoot)
                    {
                        widened.a(parent);
                    }
                    else
                    {
                        widened.LeftNode = parent;
                    }
                }
                else if (g_.RightNode.MustScopeParent && !a(g_.RightNode.Parent))
                {
                    parent = g_.RightNode.Parent;
                    widened = new al(g_);
                    if (widened.RightNode == widened.RightNode.ContainerRoot)
                    {
                        widened.a(parent);
                    }
                    else
                    {
                        widened.RightNode = parent;
                    }
                }

                if (widened != null)
                {
                    if (parent.IsRoot)
                    {
                        throw new InvalidOperationException("Logic error: node w/ MustScopeParent has root as parent");
                    }

                    g_ = widened;
                    nodes = a__.b(g_.LeftNode.ContainerRoot);
                    a(ref nodes, expand);

                    // Mathcad ends this branch with its own ret.
                    return;
                }
            }
        }
    }

    private bool a(MathNode node)
    {
        return p().Contains(node);
    }

    private void c(Direction direction)
    {
        if (!r())
        {
            a(f_, direction);
            return;
        }

        h_.Clear();
        i_ = false;
        var nodes = a__.b(g_.LeftNode.ContainerRoot);
        var isSameDirection = g_.c() == direction;
        if (!j_)
        {
            isSameDirection = g_.d() == direction;
        }

        if (isSameDirection)
        {
            if (g_.e())
            {
                c();
                return;
            }

            var opposite = g_.GetNodeFromDirection(DirectionOps.Opposite(direction));
            if (a(direction))
            {
                return;
            }

            var entry = aw.a(a__.c(nodes, opposite), direction);
            g_.SetNode(DirectionOps.Opposite(direction), entry.Value.Node);
            a(nodes, false);
            return;
        }
        else
        {
            // Mathcad numbers these locals after the ones in the branch above.
            var edge = g_.GetNodeFromDirection(direction);
            var edgeEntry = a__.c(nodes, edge);
            LinkedListNode<MathNodeAnalysisHandle> next = null;
            if (edgeEntry != null)
            {
                next = aw.a(edgeEntry, direction);
            }

            if (next == null)
            {
                var parent = edge.ContainerRoot.Parent;
                if (parent.IsRoot || parent.IsScopingBoundary)
                {
                    return;
                }

                if (b(direction))
                {
                    return;
                }

                g_.a(parent);
                nodes = a__.b(parent.ContainerRoot);
                a(nodes, true);
                return;
            }

            if (next.Value.Node.IsScopingBoundary)
            {
                return;
            }

            g_.SetNode(direction, next.Value.Node);
            a(nodes, true);
        }
    }

    private bool b(Direction direction)
    {
        var node = f_.Current;
        if (r())
        {
            node = g_.GetNodeFromDirection(direction);
        }

        var containerRoot = node.ContainerRoot;
        var parent = containerRoot.Parent;
        if (parent.IsLinearNary)
        {
            var segmentDirection = DirectionOps.Opposite(direction);
            if (!j_)
            {
                segmentDirection = direction;
            }

            var nodes = a__.a(parent, parent.Children);
            if ((containerRoot.IndexInParent == parent.ChildCount - 1 && direction == Direction.Right) || (containerRoot.IndexInParent == 0 && direction == Direction.Left))
            {
                if (!parent.HasVisualRepresentation)
                {
                    parent = parent.Parent;
                }

                if (r())
                {
                    g_.a(parent);
                }
                else
                {
                    g_ = new al(parent, segmentDirection);
                }

                nodes = a__.b(parent.ContainerRoot);
                a(nodes, true);
                return true;
            }

            var current = containerRoot;
            if (r())
            {
                current = g_.GetNodeFromDirection(DirectionOps.Opposite(direction)).ContainerRoot;
            }

            var currentNodes = a__.b(current);
            int offset;
            if (direction == Direction.Left)
            {
                offset = -1;
            }
            else
            {
                offset = 1;
            }

            var neighborNodes = a__.b(parent[containerRoot.IndexInParent + offset]);
            MathNode left;
            MathNode right;
            if (direction == Direction.Left)
            {
                left = neighborNodes.First.Value.Node;
                right = currentNodes.Last.Value.Node;
            }
            else
            {
                left = currentNodes.First.Value.Node;
                right = neighborNodes.Last.Value.Node;
            }

            if (r())
            {
                g_.SetNode(Direction.Left, left);
                g_.SetNode(Direction.Right, right);
            }
            else
            {
                g_ = new al(left, right, segmentDirection);
            }

            a(nodes, true);
            return true;
        }

        return false;
    }

    private bool a(Direction direction)
    {
        if (LinearSegment.IsContinuousNaryChildren(g_.LeftNode, g_.RightNode))
        {
            var containerRoot = g_.GetNodeFromDirection(DirectionOps.Opposite(direction)).ContainerRoot;
            var parent = containerRoot.Parent;
            var nodes = a__.a(parent, parent.Children);
            int offset;
            if (direction == Direction.Left)
            {
                offset = -1;
            }
            else
            {
                offset = 1;
            }

            var neighborNodes = a__.b(parent[containerRoot.IndexInParent + offset]);
            if (direction == Direction.Left)
            {
                g_.SetNode(Direction.Right, neighborNodes.Last.Value.Node);
            }
            else
            {
                g_.SetNode(Direction.Left, neighborNodes.First.Value.Node);
            }

            a(nodes, true);
            return true;
        }

        return false;
    }

    private void c()
    {
        f_ = bq.c(g_.d(), g_.GetNodeFromDirection(g_.d())).f();
        g_ = null;
    }

    private al b(Direction direction, MathNode node)
    {
        bool neighborsShareParent;
        var neighbors = d_.SelectNeighbors(node, out neighborsShareParent);
        if (neighborsShareParent)
        {
            return b(direction, new MathNode[1] { node });
        }

        return b(direction, neighbors);
    }

    private al e(Direction direction, IList<MathNode> nodes)
    {
        if (nodes.Count == 1 && !nodes[0].IsScopable)
        {
            var node = nodes[0];
            if (node.IsEquationRoot)
            {
                return null;
            }

            var side = DirectionOps.Opposite(direction);
            if (node.AdjacentSubexpression(DirectionOps.Opposite(direction)) == null && node.AdjacentSubexpression(direction) != null)
            {
                side = direction;
            }

            if (side == Direction.Right)
            {
                return b(direction, nodes);
            }

            return c(direction, nodes);
        }

        return d(direction, nodes);
    }

    private al a(Direction direction, MathNode node)
    {
        return d(direction, new MathNode[1] { node });
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad materializes (nodes[0] is RootMathNode || nodes[0].IsScopingBoundary) as a bool before brfalse; Roslyn branches directly.")]
    private al d(Direction direction, IList<MathNode> nodes) => throw MirrorStub.NotImplemented();

    private al c(Direction direction, IList<MathNode> nodes)
    {
        var first = nodes[0];
        var left = first.LeftAdjacentSubexpression(considerAssociativity: false);
        if (left == null)
        {
            var root = first.AdjacentSubexpressionRoot ?? first.Parent;
            return a(direction, root);
        }

        var list = new List<MathNode>();
        list.Add(left);
        list.AddRange(nodes);
        return a(direction, list);
    }

    private al b(Direction direction, IList<MathNode> nodes)
    {
        var last = nodes[nodes.Count - 1];
        var right = last.RightAdjacentSubexpression(considerAssociativity: false);
        if (right == null)
        {
            var root = last.AdjacentSubexpressionRoot ?? last.Parent;
            return a(direction, root);
        }

        var list = new List<MathNode>(nodes);
        list.Add(right);
        return a(direction, list);
    }

    private NavigatorState b()
    {
        if (r())
        {
            return bq.c(u(), g_.GetNodeFromDirection(u())).f();
        }

        return q();
    }

    public NavigatorState a()
    {
        if (r())
        {
            return bq.c(v(), g_.GetNodeFromDirection(v())).f();
        }

        return q();
    }

    public void a(params int[] path)
    {
        if (!r())
        {
            return;
        }

        g_.Rebase(path);
        foreach (var item in h_)
        {
            item.Rebase(path);
        }
    }

    private partial class a_
    {
        [MirrorName("a")]
        private readonly am a__;

        private readonly List<am> b;

        private readonly br c;

        public a_(ak source)
        {
            if (source.g_ != null)
            {
                a__ = new am(source.g_);
            }

            c = new br(source.f_);
            b = new List<am>();
            foreach (var item in source.h_)
            {
                b.Add(new am(item));
            }

            b.Reverse();
        }

        public void a(ak target)
        {
            target.h_.Clear();
            foreach (var item in b)
            {
                var segment = item.a();
                if (segment == null)
                {
                    target.h_.Clear();
                    break;
                }

                target.h_.Push(segment);
            }

            target.f_ = c.a();
            if (a__ == null)
            {
                target.g_ = null;
            }
            else
            {
                target.g_ = a__.b();
            }
        }
    }
}
