#nullable disable
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree;
using System.Collections.Generic;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bj
{
    partial class a_
    {
        [MirrorName("a")]
        public List<MathNode> a__;

        [MirrorName("b")]
        public List<MathNode> b_;

        [MirrorVerified("Release IL")]
        public a_() { }
    }

    partial class a_
    {
        [MirrorVerified("Release IL")]
        internal void b(MathNodeAnalysisHandle mathNodeAnalysisHandle) => a__.Add(mathNodeAnalysisHandle.Node);
    }

    partial class a_
    {
        [MirrorVerified("Release IL")]
        internal void a(MathNodeAnalysisHandle mathNodeAnalysisHandle) => b_.Add(mathNodeAnalysisHandle.Node);
    }

    private MathNode a(MathNode firstRoot, MathNode secondRoot, bool reverse)
    {
        a_ closure = new a_();
        LinkedList<MathNodeAnalysisHandle> firstHandles = h().b(firstRoot);
        LinkedList<MathNodeAnalysisHandle> secondHandles = h().b(secondRoot);
        closure.a__ = new List<MathNode>();
        firstHandles.Each(closure.b);
        closure.b_ = new List<MathNode>();
        secondHandles.Each(closure.a);
        if (reverse)
        {
            closure.a__.Reverse();
            closure.b_.Reverse();
        }

        int index = 0;
        while (index < closure.a__.Count)
        {
            if (index >= closure.b_.Count)
            {
                return closure.a__[index];
            }

            if (!closure.a__[index].IsEquivalentTo(closure.b_[index]))
            {
                return closure.a__[index];
            }

            index++;
        }

        return null;
    }

    protected override NavigatorState bq()
    {
        if (c == null)
        {
            return NavigatorState.Empty;
        }

        new RootMathNode(c);
        Direction direction = a__;
        MathNode containerRoot = b.ContainerRoot;
        MathNode originalContainer = containerRoot.Clone();
        MathNode parent = containerRoot.Parent;
        int indexInParent = containerRoot.IndexInParent;
        LinkedList<MathNodeAnalysisHandle> handles = h().b(containerRoot);
        LinkedListNode<MathNodeAnalysisHandle> insertionNode = h().c(handles, b);
        LinkedList<MathNodeAnalysisHandle> insertedHandles = h().b(c);
        LinkedListNode<MathNodeAnalysisHandle> first = insertedHandles.First;
        LinkedListNode<MathNodeAnalysisHandle> last = insertedHandles.Last;
        if (direction == Direction.Right)
        {
            for (int count = insertedHandles.Count; count > 0; count--)
            {
                LinkedListNode<MathNodeAnalysisHandle> handle = insertedHandles.Last;
                insertedHandles.RemoveLast();
                handles.AddAfter(insertionNode, handle);
            }
        }
        else if (direction == Direction.Left)
        {
            for (int count = insertedHandles.Count; count > 0; count--)
            {
                LinkedListNode<MathNodeAnalysisHandle> handle = insertedHandles.First;
                insertedHandles.RemoveFirst();
                handles.AddBefore(insertionNode, handle);
            }
        }
        else
        {
            throw new ArgumentException("Invalid insertion side");
        }

        aq options = new aq
        {
            d = false,
        };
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

        MathNode firstInserted = first.Value.Node;
        if (firstInserted.RootNode != parent.RootNode)
        {
            firstInserted = a(parent[indexInParent], originalContainer, false);
        }

        MathNode lastInserted = last.Value.Node;
        if (lastInserted.RootNode != parent.RootNode)
        {
            lastInserted = a(parent[indexInParent], originalContainer, true);
        }

        Quire.Native.PtcEquationEditor.bq navigator = Quire.Native.PtcEquationEditor.bq.c(Direction.Left, firstInserted);
        MathNode current = navigator.f().Current;
        while (current != null && current != lastInserted && !current.IsPlaceholder)
        {
            current = navigator.b(Direction.Right).Current;
        }

        if (current != null && current.IsPlaceholder)
        {
            return new NavigatorState(current);
        }

        return Quire.Native.PtcEquationEditor.bq.c(Direction.Right, lastInserted).f();
    }
}
