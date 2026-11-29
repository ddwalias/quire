using System.Collections.Generic;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Scoping;

public partial class LinearSegment
{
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

    [MirrorStub]
    [MirrorBlocked("Mathcad calls the obfuscated HasNodes accessor b(); Quire property accessor is get_HasNodes")]
    public bool IsInSegment(MathNode node) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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
