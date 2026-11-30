using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Transform;

public partial class SExpressionToRlTransform
{
    public static readonly SExpressionToRlTransform Default = new SExpressionToRlTransform(SExpressionToMathNodeTransform.Default, MathNodeToRlTransformer.Default);

    private readonly MathNodeToRlTransformer b;

    private SExpressionToRlTransform(SExpressionToMathNodeTransform toMathNode, MathNodeToRlTransformer toRl)
    {
        a__ = toMathNode;
        b = toRl;
    }

    private string a(MathNode node)
    {
        if (node == null)
        {
            return "nil";
        }

        try
        {
            IList<string> list = b.TransformForAggregateWithReplacementScalingFactor(node, null);
            DebugTools.DevAssert(list.FirstOrDefault((string text) => text != null) == b.Transform(node), null);
            return list[0];
        }
        catch
        {
            return "nil";
        }
    }

    public string Transform(string sExpr)
    {
        MathNode node = a__.SafeTransform(sExpr);
        return a(node);
    }

    public string TransformIdSubNode(string sExpr)
    {
        MathNode node = global::Quire.EquationEditor.Tree.SExpressionHelperUtilites.a(sExpr);
        return a(node);
    }
}
