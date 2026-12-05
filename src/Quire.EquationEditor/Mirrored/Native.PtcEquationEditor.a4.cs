#nullable disable
using System;
using System.Collections.Generic;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class a4
{
    [MirrorName("a")]
    private static readonly MathNodeDescriptor a_ = new MathNodeDescriptor("DUMMY");

    [MirrorName("b")]
    public static readonly a4 b_ = new a4();

    [MirrorName("c")]
    private readonly at c_;

    [MirrorName("d")]
    private readonly aw d_;

    public a4(at analysis, aw tree)
    {
        c_ = analysis;
        d_ = tree;
    }

    public a4() : this(at.c__, aw.a__) { }

    public static MathNode a() => new MathNode(a_, Array.Empty<MathNode>());

    public MathNode a(MathNode node, ay analysis, params MathNode[] nodes)
    {
        if (node.IsRoot)
        {
            node = node[0];
        }

        MathNode placeholder = a();
        MathNode.Utilities.ReplaceNode(node, placeholder);
        new RootMathNode(node);
        MathNode result = a(d_.b(node, nodes), null, analysis);
        MathNode.Utilities.ReplaceNode(placeholder, result);
        return result;
    }

    public MathNode a(MathNode node, aq options, ay analysis, params MathNode[] nodes)
    {
        if (node.IsRoot)
        {
            node = node[0];
        }

        MathNode placeholder = a();
        MathNode.Utilities.ReplaceNode(node, placeholder);
        new RootMathNode(node);
        MathNode result = a(d_.b(node, nodes), options, analysis);
        MathNode.Utilities.ReplaceNode(placeholder, result);
        return result;
    }

    public MathNode a(LinkedList<MathNodeAnalysisHandle> handles, aq options, ay analysis)
    {
        analysis.a(c_.a(handles, options));
        MathNode node = a(handles);
        if (node == null)
        {
            return null;
        }

        if (!node.IsRooted)
        {
            new RootMathNode(node.EquationRootNode);
        }

        return node;
    }

    public MathNode a(LinkedList<MathNodeAnalysisHandle> handles)
    {
        handles.AddFirst(new MathNodeAnalysisHandle(a(), Fixity.None, Associativity.None));
        handles.AddLast(new MathNodeAnalysisHandle(a(), Fixity.None, Associativity.None));
        LinkedListNode<MathNodeAnalysisHandle> current = handles.First.Next;
        while (current != null && current.Value.Node.Descriptor != a_)
        {
            MathNodeAnalysisHandle currentHandle = current.Value;
            MathNodeAnalysisHandle previousHandle = current.Previous.Value;
            MathNodeAnalysisHandle nextHandle = current.Next.Value;
            if (currentHandle.EffectiveFixity == Fixity.None)
            {
                double previousPrecedence = previousHandle.Node.Precedence;
                double nextPrecedence = nextHandle.Node.Precedence;
                if (nextHandle.EffectiveFixity == Fixity.Prefix)
                {
                    nextPrecedence = 2147483647.0;
                }

                if (previousPrecedence < nextPrecedence)
                {
                    c(ref current);
                    continue;
                }

                if (previousPrecedence > nextPrecedence)
                {
                    switch (previousHandle.EffectiveFixity)
                    {
                        case Fixity.None:
                            a(ref current);
                            continue;
                        case Fixity.Prefix:
                            d(ref current);
                            continue;
                        case Fixity.Infix:
                            b(ref current);
                            continue;
                    }
                }
                else
                {
                    switch (previousHandle.EffectiveFixity)
                    {
                        case Fixity.None:
                            c(ref current);
                            continue;
                        case Fixity.Prefix:
                            d(ref current);
                            continue;
                        case Fixity.Infix:
                            switch (previousHandle.EffectiveAssociativity)
                            {
                                case Associativity.None:
                                    e(ref current);
                                    continue;
                                case Associativity.Left:
                                    if (nextHandle.EffectiveFixity == Fixity.Infix && nextHandle.EffectiveAssociativity == Associativity.Left)
                                    {
                                        b(ref current);
                                    }
                                    else
                                    {
                                        e(ref current);
                                    }

                                    continue;
                                case Associativity.Right:
                                    if ((nextHandle.EffectiveFixity == Fixity.Infix && nextHandle.EffectiveAssociativity == Associativity.Right) || nextHandle.EffectiveFixity == Fixity.Suffix)
                                    {
                                        c(ref current);
                                    }
                                    else
                                    {
                                        e(ref current);
                                    }

                                    continue;
                            }

                            break;
                    }
                }
            }

            if (currentHandle.EffectiveFixity == Fixity.Suffix)
            {
                h(ref current);
            }
            else if (nextHandle.EffectiveFixity == Fixity.None || nextHandle.EffectiveFixity == Fixity.Prefix)
            {
                c(ref current);
            }
            else if (current.Value.Node.Descriptor == a_)
            {
                f(ref current);
            }
            else
            {
                g(ref current);
            }
        }

        if (current == null)
        {
            return null;
        }

        return handles.First.Next.Value.Node;
    }

    private void h(ref LinkedListNode<MathNodeAnalysisHandle> current)
    {
        LinkedListNode<MathNodeAnalysisHandle> node = current;
        LinkedListNode<MathNodeAnalysisHandle> previous = node.Previous;
        node.List.Remove(previous);
        current = node;
        current.Value = new MathNodeAnalysisHandle(current.Value.Node, Fixity.None, Associativity.None);
        node.Value.Node[0] = previous.Value.Node;
    }

    private void d(ref LinkedListNode<MathNodeAnalysisHandle> current)
    {
        LinkedListNode<MathNodeAnalysisHandle> previous = current.Previous;
        LinkedListNode<MathNodeAnalysisHandle> next = previous.Next;
        previous.List.Remove(next);
        current = previous;
        current.Value = new MathNodeAnalysisHandle(current.Value.Node, Fixity.None, Associativity.None);
        int index = previous.Value.Node.ChildCount - 1;
        previous.Value.Node[index] = next.Value.Node;
    }

    private void b(ref LinkedListNode<MathNodeAnalysisHandle> current)
    {
        LinkedListNode<MathNodeAnalysisHandle> previous = current.Previous;
        LinkedListNode<MathNodeAnalysisHandle> beforePrevious = previous.Previous;
        LinkedListNode<MathNodeAnalysisHandle> next = previous.Next;
        previous.List.Remove(beforePrevious);
        previous.List.Remove(next);
        current = previous;
        current.Value = new MathNodeAnalysisHandle(current.Value.Node, Fixity.None, Associativity.None);
        previous.Value.Node[0] = beforePrevious.Value.Node;
        int index = previous.Value.Node.ChildCount - 1;
        previous.Value.Node[index] = next.Value.Node;
    }

}
