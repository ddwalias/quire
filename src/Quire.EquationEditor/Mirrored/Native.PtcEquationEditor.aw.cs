#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class aw
{
    [MirrorName("a")]
    public static readonly aw a__ = new aw();

    public static void a(LinkedListNode<MathNodeAnalysisHandle> node, LinkedList<MathNodeAnalysisHandle> handles)
    {
        var list = node.List;
        foreach (var handle in handles)
        {
            list.AddBefore(node, handle);
        }
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad's left/right/default selection has a 17-instruction branch layout; every idiomatic if and conditional form tested emits a different branch target or order.")]
    public static LinkedListNode<MathNodeAnalysisHandle> a(LinkedListNode<MathNodeAnalysisHandle> node, Direction direction)
    {
        throw MirrorStub.NotImplemented();
    }

    public LinkedList<MathNodeAnalysisHandle> a(LinkedList<MathNodeAnalysisHandle> handles, MathNode start, MathNode end)
    {
        var node = c(handles, start);
        var result = new LinkedList<MathNodeAnalysisHandle>();
        while (node != null)
        {
            result.AddLast(node.Value);
            if (node.Value.Node == end)
            {
                break;
            }

            node = node.Next;
        }

        return result;
    }

    public IList<IList<MathNode>> a(IList<MathNode> nodes)
    {
        List<IList<MathNode>> lines = new List<IList<MathNode>>();
        List<MathNode> currentLine = new List<MathNode>();
        lines.Add(currentLine);
        bool split = true;
        List<int> boundaries = new List<int>();
        MathNode firstNode = nodes.First();
        List<MathNode> containerNodes = new List<MathNode>();
        MathNode currentContainer = a(firstNode.GetNearestAncestor(a_.b ?? (a_.b = new Func<MathNode, bool>(a_.a__.a))), firstNode);
        if (currentContainer != null)
        {
            containerNodes.Add(currentContainer);
        }

        for (int index = 0; index < nodes.Count; index++)
        {
            MathNode node = nodes[index];
            if (currentContainer != null && !node.IsDescendentOf(currentContainer))
            {
                containerNodes = new List<MathNode>();
                currentContainer = null;
                if (DebugTools.DevAssert(boundaries.Count == 0 || boundaries[boundaries.Count - 1] != -1, null).Passed)
                {
                    boundaries.Add(-1);
                }
            }

            if (node.IsLineSplit)
            {
                split = true;
                boundaries.Add(1);
            }

            if (node.IsMonoLine)
            {
                if ((boundaries.Count == 0 || boundaries[boundaries.Count - 1] != -1) && (split || a(nodes, index + 1)))
                {
                    boundaries.Add(-1);
                }

                split = false;
            }

            boundaries.Count.Times(() =>
            {
                currentLine = new List<MathNode>();
                lines.Add(currentLine);
            });
            boundaries.Clear();
            currentLine.Add(node);
            MathNode container = a(node, (MathNode)null);
            if (container != null)
            {
                currentContainer = container;
                containerNodes.Add(currentContainer);
                if (DebugTools.DevAssert(boundaries.Count == 0 || boundaries[boundaries.Count - 1] != -1, null).Passed)
                {
                    boundaries.Add(-1);
                }
            }
        }

        return lines;
    }

    [Conditional("DEBUG")]
    private static void a(List<MathNode> nodes, MathNode node, MathNode end)
    {
        if (nodes.Count < 1)
        {
            return;
        }

        MathNode first = nodes[0];
        MathNode ancestor = node;
        int index = nodes.Count - 1;
        while (ancestor != null && index != 0)
        {
            if (ancestor == nodes[index])
            {
                index--;
            }

            ancestor = ancestor.Parent;
        }

        if (DebugTools.DevAssert(index == 0, null).Failed)
        {
            return;
        }

        MathNode commonAncestor = MathNode.Utilities.FindCommonAncestor(first, end);
        DebugTools.DevAssert(commonAncestor != first && commonAncestor != null, null);
    }

    private static MathNode a(MathNode node, MathNode containedNode)
    {
        if (node == null || node.Descriptor.LineSpan != LineSpan.Container)
        {
            return null;
        }

        MathNode firstNonContainer = a(node);
        if (firstNonContainer != null && (containedNode == null || containedNode == firstNonContainer || containedNode.IsDescendentOf(firstNonContainer)))
        {
            return node;
        }

        return null;
    }

    private static MathNode a(MathNode node)
    {
        int index = node.ChildCount - 1;
        while (0 <= index)
        {
            if (!node.IsContainerSlot(index))
            {
                return node.Children[index];
            }

            index--;
        }

        return null;
    }

    private static bool a(IList<MathNode> nodes, int index)
    {
        int count = nodes.Count;
        for (int current = index; current <= count; current++)
        {
            if (current == count || nodes[current].LineSpan == LineSpan.SplitLine)
            {
                return true;
            }

            if (nodes[current].LineSpan == LineSpan.MonoLine)
            {
                return false;
            }
        }

        return false;
    }

    public LinkedList<MathNodeAnalysisHandle> a(MathNode root, IEnumerable<MathNode> excludedNodes)
    {
        var result = new LinkedList<MathNodeAnalysisHandle>();
        f(result, root, new List<MathNode>(excludedNodes));
        return result;
    }

    public LinkedListNode<MathNodeAnalysisHandle> c(LinkedList<MathNodeAnalysisHandle> handles, MathNode node)
    {
        var current = handles.First;
        while (current != null)
        {
            if (current.Value.Node == node)
            {
                break;
            }

            current = current.Next;
        }

        return current;
    }

    public LinkedListNode<MathNodeAnalysisHandle> b(LinkedList<MathNodeAnalysisHandle> handles, MathNode node)
    {
        var current = c(handles, node);
        if (current != null)
        {
            return current;
        }

        for (current = handles.First; current != null; current = current.Next)
        {
            MathNode handleNode = current.Value.Node;
            for (int index = 0; index < handleNode.ChildCount; index++)
            {
                if (handleNode.IsContainerSlot(index) && (node == handleNode[index] || node.IsDescendentOf(handleNode[index])))
                {
                    return current;
                }
            }
        }

        return null;
    }

    public void a(LinkedList<MathNodeAnalysisHandle> handles, MathNode node)
    {
        var current = handles.First;
        while (current != null)
        {
            var next = current.Next;
            if (current.Value.Node == node)
            {
                handles.Remove(current);
            }

            current = next;
        }
    }

    public void a(LinkedListNode<MathNodeAnalysisHandle> node, out LinkedListNode<MathNodeAnalysisHandle> first, out LinkedListNode<MathNodeAnalysisHandle> last)
    {
        var current = b(node.Value.Node.Children[0]).First;
        first = null;
        last = null;
        while (current != null)
        {
            var added = node.List.AddBefore(node, current.Value);
            if (first == null)
            {
                first = added;
            }

            last = added;
            current = current.Next;
        }

        node.List.Remove(node);
    }

    private void f(LinkedList<MathNodeAnalysisHandle> handles, MathNode node, ICollection<MathNode> excludedNodes)
    {
        if (node != null)
        {
            switch (node.Fixity)
            {
                case Fixity.None:
                    a(handles, node, excludedNodes);
                    break;
                case Fixity.Infix:
                    e(handles, node, excludedNodes);
                    break;
                case Fixity.Prefix:
                case Fixity.Suffix:
                    d(handles, node, excludedNodes);
                    break;
                case Fixity.Outfix:
                    c(handles, node, excludedNodes);
                    break;
                case Fixity.Special:
                    b(handles, node, excludedNodes);
                    break;
                default:
                    throw new ArgumentException("N-Ary trees other than matrices not yet handled");
            }
        }
    }

    private void e(LinkedList<MathNodeAnalysisHandle> handles, MathNode node, ICollection<MathNode> excludedNodes)
    {
        bool leftExcluded = excludedNodes.Contains(node[0]);
        bool rightExcluded = excludedNodes.Contains(node[1]);
        bool leftContainer = !leftExcluded && node.IsContainerSlot(0);
        bool rightContainer = !rightExcluded && node.IsContainerSlot(1);
        if (leftContainer & rightContainer)
        {
            handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.None, Associativity.None));
        }
        else if (leftContainer)
        {
            handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Prefix, Associativity.None));
            f(handles, node.Children[1], excludedNodes);
        }
        else if (rightContainer)
        {
            f(handles, node.Children[0], excludedNodes);
            handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Suffix, Associativity.None));
        }
        else
        {
            f(handles, node.Children[0], excludedNodes);
            handles.AddLast(new MathNodeAnalysisHandle(node));
            f(handles, node.Children[1], excludedNodes);
        }
    }

    private void d(LinkedList<MathNodeAnalysisHandle> handles, MathNode node, ICollection<MathNode> excludedNodes)
    {
        if (excludedNodes.Contains(node[0]) ? false : node.IsContainerSlot(0))
        {
            handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.None, Associativity.None));
            return;
        }

        switch (node.Fixity)
        {
            case Fixity.Prefix:
                handles.AddLast(new MathNodeAnalysisHandle(node));
                f(handles, node.Children[0], excludedNodes);
                break;
            case Fixity.Suffix:
                f(handles, node.Children[0], excludedNodes);
                handles.AddLast(new MathNodeAnalysisHandle(node));
                break;
        }
    }

    private void c(LinkedList<MathNodeAnalysisHandle> handles, MathNode node, ICollection<MathNode> excludedNodes)
    {
        bool isFullContainer = node.IsFullContainer;
        for (int index = 0; index < node.ChildCount; index++)
        {
            isFullContainer &= !excludedNodes.Contains(node[index]);
            if (!isFullContainer)
            {
                break;
            }
        }

        if (isFullContainer)
        {
            handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.None, Associativity.None));
            return;
        }

        handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Outfix, Associativity.None));
        foreach (MathNode child in node.Children)
        {
            if (excludedNodes.Contains(child) || !child.IsInContainerSlot)
            {
                f(handles, child, excludedNodes);
            }
        }

        handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Outfix, Associativity.None));
    }

    public static Fixity a(MathNode node, ICollection<MathNode> excludedNodes)
    {
        if (node.Fixity != Fixity.Special)
        {
            throw new ArgumentException("Logic Error: Fixity of node must be Special", "node");
        }

        bool allContainerSlots = true;
        for (int index = 0; index < node.ChildCount; index++)
        {
            allContainerSlots &= node.IsContainerSlot(index);
            allContainerSlots &= !excludedNodes.Contains(node[index]);
            if (!allContainerSlots)
            {
                break;
            }
        }

        if (allContainerSlots)
        {
            return Fixity.None;
        }

        if (!node[0].IsInContainerSlot)
        {
            bool suffix = true;
            for (int index = 1; (index < node.ChildCount) & suffix; index++)
            {
                suffix &= node[index].IsInContainerSlot && !excludedNodes.Contains(node[index]);
            }

            if (suffix)
            {
                return Fixity.Suffix;
            }
        }

        if (!node[node.ChildCount - 1].IsInContainerSlot)
        {
            bool prefix = true;
            for (int index = 0; (index < node.ChildCount - 1) & prefix; index++)
            {
                prefix &= node[index].IsInContainerSlot && !excludedNodes.Contains(node[index]);
            }

            if (prefix)
            {
                return Fixity.Prefix;
            }
        }

        if (!node[0].IsInContainerSlot && !node[node.ChildCount - 1].IsInContainerSlot)
        {
            bool infix = true;
            for (int index = 1; (index < node.ChildCount - 1) & infix; index++)
            {
                infix &= node[index].IsInContainerSlot && !excludedNodes.Contains(node[index]);
            }

            if (infix)
            {
                return Fixity.Infix;
            }
        }

        return Fixity.Special;
    }

    private void b(LinkedList<MathNodeAnalysisHandle> handles, MathNode node, ICollection<MathNode> excludedNodes)
    {
        Fixity fixity = a(node, excludedNodes);
        switch (fixity)
        {
            case Fixity.None:
                handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.None, Associativity.None));
                return;
            case Fixity.Prefix:
                handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Prefix, Associativity.None));
                f(handles, node[node.ChildCount - 1], excludedNodes);
                return;
            case Fixity.Suffix:
                f(handles, node[0], excludedNodes);
                handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Suffix, Associativity.None));
                return;
            case Fixity.Infix:
                f(handles, node[0], excludedNodes);
                handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Infix, Associativity.None));
                f(handles, node[node.ChildCount - 1], excludedNodes);
                return;
        }

        int part = 0;
        for (int index = 0; index < node.ChildCount; index++)
        {
            if (part < node.NavigablePartCount && node.NavigablePartPositions[part] == index)
            {
                handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Special, Associativity.None));
                part++;
            }

            MathNode child = node[index];
            if (excludedNodes.Contains(child) || !child.IsInContainerSlot)
            {
                f(handles, child, excludedNodes);
            }
        }

        if (part < node.NavigablePartCount && node.NavigablePartPositions[part] == node.ChildCount)
        {
            handles.AddLast(new MathNodeAnalysisHandle(node, Fixity.Special, Associativity.None));
        }
    }

    private void a(LinkedList<MathNodeAnalysisHandle> handles, MathNode node, ICollection<MathNode> excludedNodes)
    {
        handles.AddLast(new MathNodeAnalysisHandle(node));
    }

    private sealed partial class a_
    {
        [MirrorName("a")]
        public static readonly a_ a__ = new a_();
        public static Func<MathNode, bool> b;

        internal bool a(MathNode node)
        {
            return node.LineSpan == LineSpan.Container;
        }
    }

    private sealed partial class b_
    {
        [MirrorName("a")]
        public List<MathNode> a_;
        public List<IList<MathNode>> b;
        public Action c;

        internal void a()
        {
            a_ = new List<MathNode>();
            b.Add(a_);
        }
    }
}
