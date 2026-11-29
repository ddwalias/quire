using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;

namespace Quire.EquationEditor;

public partial class MathNodeToVisualNodeMap
{
    private IDictionary<MathNode, IVisualMathNode> b;
    private IDictionary<IVisualMathNode, MathNode> c;
    private MathNode d;
    private IVisualMathNode e;

    public MathNode RootModelNode
    {
        get => d;
        private set => d = value;
    }

    public IVisualMathNode RootVisualNode
    {
        get => e;
        private set => e = value;
    }

    public MathNodeToVisualNodeMap(IVisualFactory factory, IEquationEditorSettings settings)
    {
        a_ = new j(factory, settings);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad calls the private RootModelNode setter as a(MathNode) with call; Quire property setter is set_RootModelNode")]
    public void Regenerate(MathNode equationRootNode, IMathFormat MathFormatToApply, bool overideLabelColor, object LabelIdFormatDictionary) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public MathNode AssociateNode(IVisualMathNode visual)
    {
        if (visual != null && c != null && c.ContainsKey(visual))
        {
            return c[visual];
        }

        return null;
    }

    public IVisualMathNode AssociateNode(MathNode modelNode)
    {
        if (modelNode != null && b != null && b.ContainsKey(modelNode))
        {
            return b[modelNode];
        }

        return null;
    }

    public IEnumerable<T> AllVisualNodesOfType<T>() where T : IVisualMathNode
    {
        return c.Keys.OfType<T>();
    }

    public List<List<IVisualMathNode>> AssociateNodesCollection(IList<IList<MathNode>> nodesToMap)
    {
        return nodesToMap.CollectAsList(a);
    }

    private List<IVisualMathNode> a(IList<MathNode> nodes)
    {
        return nodes.CollectAsList(AssociateNode);
    }
}
