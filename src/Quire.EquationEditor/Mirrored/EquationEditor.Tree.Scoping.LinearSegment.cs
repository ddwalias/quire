using System.Collections.Generic;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Scoping;

public partial class LinearSegment
{
    // Mathcad stores the node array before the Object constructor runs; a field initializer reproduces that order.
    private readonly Quire.Native.PtcEquationEditor.s[] c = new Quire.Native.PtcEquationEditor.s[2];

    [MirrorVerified("Release IL")]
    public LinearSegment()
    {
    }

    [MirrorVerified("Release IL")]
    [System.Runtime.CompilerServices.SkipLocalsInit]
    public LinearSegment(MathNode leftNode, MathNode rightNode)
    {
        if (leftNode == null)
        {
            throw new System.ArgumentNullException("leftNode", "must specify a valid left node");
        }

        if (rightNode == null)
        {
            throw new System.ArgumentNullException("rightNode", "must specify a valid right node");
        }

        LeftNode = leftNode;
        RightNode = rightNode;
    }

    [MirrorName("b")]
    private const int b_ = 1;

    public MathNode LeftNode
    {
        get => c[0].b();
        set
        {
            if (value == null)
            {
                throw new System.ArgumentNullException("value", "must specify a valid left node");
            }

            c[0] = new Quire.Native.PtcEquationEditor.s(value);
        }
    }

    public MathNode RightNode
    {
        get => c[1].b();
        set
        {
            if (value == null)
            {
                throw new System.ArgumentNullException("value", "must specify a valid right node");
            }

            c[1] = new Quire.Native.PtcEquationEditor.s(value);
        }
    }

    public bool IsInSegment(MathNode node)
    {
        // Mathcad's HasNodes accessor is the private b(); the IL calls it instead of a property getter.
        if (!b())
        {
            return false;
        }

        LinkedList<MathNodeAnalysisHandle> handles = a();
        return a(node, handles);
    }

    internal bool b()
    {
        if (LeftNode != null)
        {
            return RightNode != null;
        }

        return false;
    }

    [MirrorVerified("Release IL")]
    protected bool a(MathNode node, LinkedList<MathNodeAnalysisHandle> handles)
    {
        if (node == null)
        {
            return false;
        }

        if (aw.a__.c(handles, node) == null)
        {
            if (node is RootMathNode)
            {
                return false;
            }

            MathNode parent = node.GetContainerRoot(nonPrimalChildAsContainer: true).Parent;
            return a(parent, handles);
        }

        return true;
    }

    [MirrorVerified("Release IL")]
    protected LinkedList<MathNodeAnalysisHandle> a()
    {
        MathNode containerRoot = LeftNode.ContainerRoot;
        aw analysis = aw.a__;
        LinkedList<MathNodeAnalysisHandle> handles;
        if (IsContinuousNaryChildren(LeftNode, RightNode))
        {
            containerRoot = containerRoot.Parent;
            handles = analysis.a(containerRoot, containerRoot.Children);
        }
        else
        {
            handles = analysis.b(containerRoot);
        }

        return analysis.a(handles, LeftNode, RightNode);
    }
}
