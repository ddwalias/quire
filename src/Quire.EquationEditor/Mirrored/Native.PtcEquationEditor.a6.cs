#nullable disable
using System;
using System.Linq;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Parsing.Panceaux;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class a6
{
    [MirrorName("a")]
    public static readonly a6 a__;

    [MirrorName("b")]
    private readonly r b_;

    private readonly a4 c;

    static a6()
    {
        a__ = new a6(r.a_, a4.b_);
    }

    public a6(r A_0, a4 A_1)
    {
        b_ = A_0 ?? r.a_;
        c = A_1 ?? a4.b_;
    }

    public MathNode a(MathNode containedRoot, ay navigation, params MathNode[] children)
    {
        if (containedRoot == null)
        {
            throw new ArgumentNullException("containedRoot");
        }

        if (!containedRoot.IsRooted)
        {
            throw new q(p.d);
        }

        if (containedRoot is RootMathNode)
        {
            return a(containedRoot.Children[0], navigation);
        }

        MathNode root = c.a(containedRoot, navigation, children);
        if (!a(ref root, navigation))
        {
            return null;
        }

        return root;
    }

    public MathNode a(MathNode containedRoot, aq options, ay navigation, params MathNode[] children)
    {
        if (containedRoot == null)
        {
            throw new ArgumentNullException("containedRoot");
        }

        if (!containedRoot.IsRooted)
        {
            throw new q(p.d);
        }

        if (containedRoot is RootMathNode)
        {
            return a(containedRoot.Children[0], options, navigation);
        }

        MathNode root = c.a(containedRoot, options, navigation, children);
        if (!a(ref root, navigation))
        {
            return null;
        }

        return root;
    }

    public NavigatorState a(NavigatorState state, ay navigation)
    {
        var current = state.Current;
        if (current == null)
        {
            return NavigatorState.Empty;
        }

        MathNode root = a(current);
        var isSameRoot = current == root;
        if (!a(ref root, navigation))
        {
            return NavigatorState.Empty;
        }

        if (isSameRoot && current != root)
        {
            state = state.ChangeCurrent(root);
        }

        return state;
    }

    public bool a(ref MathNode root, ay navigation, aq options = null, bool reparse = false)
    {
        MathNode equationRoot = a(root);
        var isSameRoot = root == equationRoot;
        if (reparse)
        {
            var reparsed = a(c.a(equationRoot, options, navigation));
            if (DebugTools.DevAssert(reparsed == equationRoot, null).Failed)
            {
                if (isSameRoot)
                {
                    root = reparsed;
                }
                else
                {
                    equationRoot = reparsed;
                }
            }
        }

        if (!isSameRoot)
        {
            return a(ref equationRoot, navigation);
        }

        return a(ref root, navigation);
    }

    public bool b(ref MathNode root, ay navigation, MathNode focus)
    {
        MathNode equationRoot = a(root);
        if (root == equationRoot)
        {
            return a(ref root, navigation, focus);
        }

        var before = equationRoot;
        var result = a(ref equationRoot, navigation);
        DebugTools.DevAssert(before == equationRoot, null);
        return result;
    }

    private static MathNode a(MathNode node)
    {
        var rootNode = node.RootNode;
        if (rootNode.DescriptorName != "ROOT")
        {
            return rootNode;
        }

        return node.EquationRootNode;
    }

    public bool a(ref MathNode root, ay navigation)
    {
        return a(ref root, navigation, (MathNode)null);
    }

    public bool a(ref MathNode root, ay navigation, MathNode focus)
    {
        return a(ref root, navigation, focus, null);
    }

    public bool a(ref MathNode root, ay navigation, MathNode focus, MathNode protectedNode)
    {
        return a(ref root, navigation, focus, protectedNode, 10);
    }

    private bool a(ref MathNode root, ay navigation, MathNode focus, MathNode protectedNode, int depth)
    {
        var closure = new a_();
        closure.a__ = this;
        closure.c = navigation;
        closure.h = protectedNode;
        if (depth < 0)
        {
            return false;
        }

        av panaceaux = root.e();
        if (panaceaux.b)
        {
            return true;
        }

        var visitor = new PanaceaVisitor();
        closure.b = null;
        closure.d = false;
        closure.e = false;
        closure.f = false;
        closure.g = root;
        visitor.ReparentChildHandler = closure.a;
        visitor.ReparentNodeHandler = closure.a;
        visitor.ReparentNodeAndPullOutChildHandler = closure.a;
        visitor.ReplaceChildDescriptorHandler = closure.a;
        visitor.ReplaceWithDefaultNodeHandler = closure.a;
        visitor.TransformToHandler = closure.a;
        visitor.ReplaceWithHandler = closure.a;
        visitor.BinaryMergeValueChildrenHandler = closure.a;
        visitor.ReplaceWithChildHandler = closure.a;
        visitor.AutoLabelIdDescendantHandler = closure.a;
        visitor.AutoLabelIdChildHandler = closure.a;
        visitor.PullOutAdjacentDescendantFromChildHandler = closure.a;
        visitor.InsertChildrenIntoParentHandler = closure.a;
        var anyVisited = false;
        var anyFailed = false;
        var sawFocus = false;
        au[] entries = panaceaux.c;
        for (var index = 0; index < entries.Length; index++)
        {
            au entry = entries[index];
            closure.b = entry.a;
            if (closure.b == focus)
            {
                sawFocus = true;
            }

            closure.d = false;
            if (entry.b == null)
            {
                anyFailed = true;
                continue;
            }

            anyVisited = true;
            entry.b.Accept(visitor);
            if (!closure.d)
            {
                anyFailed = true;
            }
        }

        root = closure.g;
        if (anyVisited & anyFailed)
        {
            closure.e = true;
        }

        if (closure.f)
        {
            if (closure.c.c())
            {
                c.a(closure.c.b(0).Current.ContainerRoot, closure.c);
            }
            else
            {
                c.a(root, closure.c);
            }
        }

        if (closure.e || (focus != null && !sawFocus && focus.Descriptor.HasPanaceaux))
        {
            return a(ref root, closure.c, null, closure.h, --depth);
        }

        if (closure.d)
        {
            return root.e().b;
        }

        return false;
    }

    partial class a_
    {
        [MirrorName("a")]
        public a6 a__;

        public MathNode b;

        public ay c;

        public bool d;

        public bool e;

        public bool f;

        public MathNode g;

        public MathNode h;

        internal void a(ReparentChild reparent)
        {
            var parent = a__.b_.a(reparent.NewParent, Array.Empty<MathNode>());
            MathNode.Utilities.InsertAsParent(b[reparent.ChildIndex], parent, reparent.IndexInNewParent);
            if (c.c())
            {
                for (var index = 0; index < c.d(); index++)
                {
                    if (c.b(index).Current == parent[reparent.IndexInNewParent])
                    {
                        var state = c.b(index).ChangeCurrent(parent);
                        c.a(index);
                        c.a(index, state);
                    }
                }
            }

            d = b.IsValid;
        }

        internal void a(ReparentNode reparent)
        {
            var parent = a__.b_.a(reparent.NewParent, Array.Empty<MathNode>());
            MathNode.Utilities.InsertAsParent(b, parent, reparent.IndexInNewParent);
            if (c.c())
            {
                for (var index = 0; index < c.d(); index++)
                {
                    if (c.b(index).Current == parent[reparent.IndexInNewParent])
                    {
                        var state = c.b(index).ChangeCurrent(parent);
                        c.a(index);
                        c.a(index, state);
                    }
                }
            }

            d = b.IsValid;
        }

        internal void a(ReparentNodeAndPullOutChild reparent)
        {
            var newParent = a__.b_.a(reparent.NewParent, Array.Empty<MathNode>());
            var parent = b.Parent;
            var indexInParent = b.IndexInParent;
            var extracted = b[reparent.ChildToExtractIndex];
            b[reparent.ChildToExtractIndex] = a__.b_.c();
            newParent[reparent.ParentIndexInNewParent] = b;
            newParent[reparent.ChildIndexInNewParent] = extracted;
            parent[indexInParent] = newParent;
            d = newParent.IsValid;
            if (!d)
            {
                e = true;
            }
        }

        [System.Runtime.CompilerServices.SkipLocalsInit]
        internal void a(ReplaceChildDescriptor replace)
        {
            b[replace.ChildIndex].Descriptor = a__.b_.c(replace.NewDescriptorName);
            d = b.IsValid;
            if (!d)
            {
                e = true;
            }
        }

        internal void a(ReplaceWithDefaultNode replace)
        {
            var childIndex = replace.ChildIndex;
            if (b.DefaultNodeOverrides.ContainsKey(childIndex))
            {
                b[childIndex] = a__.b_.a(b.DefaultNodeOverrides[childIndex], Array.Empty<MathNode>());
            }
            else
            {
                b[childIndex] = a__.b_.c();
            }

            d = b.IsValid;
            if (!d)
            {
                e = true;
            }
        }

        internal void a(TransformTo transform)
        {
            double before = b.Precedence;
            b.Descriptor = a__.b_.c(transform.MathNodeName);
            double after = b.Precedence;
            f = before != after;
            d = b.IsValid;
            if (!d)
            {
                e = true;
            }
        }

        internal void a(ReplaceWith replace)
        {
            _ = b.Precedence;
            var replacement = a__.b_.a(replace.MathNodeName, Array.Empty<MathNode>());
            if (!MathNode.Utilities.CopyChildren(b, replacement))
            {
                e = true;
            }
            else
            {
                var current = replacement[replacement.ChildCount - 1];
                foreach (var child in replacement.Children)
                {
                    if (child.IsPlaceholder)
                    {
                        current = child;
                        break;
                    }
                }

                c.a(new NavigatorState(current));
                MathNode.Utilities.ReplaceNode(b, replacement);
                if (b == g)
                {
                    g = replacement;
                }

                d = replacement.IsValid;
                if (!d)
                {
                    e = true;
                }
            }
        }

        internal void a(BinaryMergeValueChildren merge)
        {
            if (b.ChildCount != 2)
            {
                return;
            }

            if (!b[0].CarriesValue || !b[1].CarriesValue)
            {
                return;
            }

            var first = b[0].NodeInfo as IdentifierNodeInfo;
            var second = b[1].NodeInfo as IdentifierNodeInfo;
            FormattedString text = null;
            if (first != null)
            {
                text = first.Value.Clone();
                if (second != null)
                {
                    text.Append(second.Value);
                }
            }
            else if (second != null)
            {
                text = FormattedString.CreateEditable(((StringValueNodeInfo)b[0].NodeInfo).Value);
                text.Append(second.Value);
            }

            MathNode merged = null;
            if (text != null)
            {
                merged = a__.b_.a(text);
                if (merged == null)
                {
                    return;
                }
            }
            else
            {
                var firstText = (StringValueNodeInfo)b[0].NodeInfo;
                var secondText = (StringValueNodeInfo)b[1].NodeInfo;
                var joined = string.Concat(firstText.Value, secondText.Value);
                merged = a__.b_.b(joined);
                if (merged == null)
                {
                    return;
                }
            }

            c.a(new NavigatorState(merged, b[0].NodeInfoValueLength));
            MathNode.Utilities.ReplaceNode(b, merged);
            d = b.IsValid && b.Parent.IsValid;
        }

        internal void a(ReplaceWithChild replace)
        {
            if (b.ChildCount != 1)
            {
                return;
            }

            var child = b.Children[0];
            MathNode.Utilities.ReplaceNode(b, b.Children[0]);
            d = child.IsValid && child.Parent.IsValid;
        }

        internal void a(AutoLabelIdDescendant label)
        {
            b.Children[label.ChildIndex].AutoLabelIdDescendants(label.NewIdLabel);
            d = b.IsValid;
        }

        internal void a(AutoLabelIdChild label)
        {
            b.Children[label.ChildIndex].AutoLabelID();
            d = b.IsValid;
        }

        internal void a(PullOutAdjacentDescendantFromChild pullOut)
        {
            var child = b[pullOut.ChildIndex];
            if (child.Equals(h))
            {
                return;
            }

            var direction = Direction.Indeterminate;
            if (pullOut.ChildIndex == 0 && (b.Fixity == Fixity.Infix || b.Fixity == Fixity.Suffix))
            {
                direction = Direction.Right;
            }
            else if (pullOut.ChildIndex == b.Children.Count - 1 && (b.Fixity == Fixity.Infix || b.Fixity == Fixity.Prefix))
            {
                direction = Direction.Left;
            }

            if (direction == Direction.Indeterminate)
            {
                return;
            }

            var current = bq.c(direction, child).f().Current;
            if (current.Equals(child))
            {
                return;
            }

            b.Parent[b.IndexInParent] = child;
            current.Parent[current.IndexInParent] = b;
            MathNode.Utilities.InsertAsParent(b, a__.b_.a(), 0);
            b[pullOut.ChildIndex] = current;
            d = b.IsValid && child.IsValid;
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad lowers this two-case switch as an if chain with the switch temporary first; this compiler emits a jump table order and different local slots")]
        internal void a(InsertChildrenIntoParent insert) => throw MirrorStub.NotImplemented();
    }
}
