using System;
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

    public MathNode RootModelNode => d;

    public IVisualMathNode RootVisualNode => e;

    public MathNodeToVisualNodeMap(IVisualFactory factory, IEquationEditorSettings settings)
    {
        a_ = new j(factory, settings);
    }

    // Mathcad's property setters are the private methods a(...); Regenerate calls them with call, not set_*.
    private void a(MathNode value) => d = value;

    private void a(IVisualMathNode value) => e = value;

    public void Regenerate(MathNode equationRootNode, IMathFormat MathFormatToApply, bool overideLabelColor, object LabelIdFormatDictionary)
    {
        if (equationRootNode == null)
        {
            throw new ArgumentNullException("equationRootNode");
        }
        a(equationRootNode);
        a(a_.Transform(equationRootNode, ref b, MathFormatToApply, overideLabelColor, LabelIdFormatDictionary));
        c = new Dictionary<IVisualMathNode, MathNode>(b.Count);
        foreach (KeyValuePair<MathNode, IVisualMathNode> item in b)
        {
            if (item.Key.IsMonoLine)
            {
                item.Value.IsMonoLine = item.Key.IsMonoLine;
            }
            c[item.Value] = item.Key;
        }
    }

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
