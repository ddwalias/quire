#nullable disable
using System;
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
}
