using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bo
{
    [MirrorName("a")]
    private readonly MathNode a__;

    private readonly int b;
    private readonly int c;
    private readonly FormattedString d;

    public bo(a5 analysis, MathNode node, int start, int end, FormattedString insertion)
        : base(analysis)
    {
        a__ = node;
        b = start;
        c = end;
        d = insertion;
    }

    private NavigatorState a()
    {
        StringValueNodeInfo nodeInfo = a__.NodeInfo as StringValueNodeInfo;
        if (nodeInfo == null)
        {
            throw new InvalidOperationException("Logic Error: NodeInfo was not a StringValueNodeInfo");
        }

        string prefix = nodeInfo.Value.Substring(0, b);
        string suffix = nodeInfo.Value.Substring(c);
        string value = string.Concat(prefix, d, suffix);
        if (nodeInfo.Value == value)
        {
            return NavigatorState.Empty;
        }

        nodeInfo.Value = value;
        MathNode node;
        if (a__.IsValid)
        {
            node = a__;
        }
        else
        {
            node = g().b(value);
            if (node == null || !node.IsValid)
            {
                return NavigatorState.Empty;
            }

            MathNode.Utilities.ReplaceNode(a__, node);
        }

        if (!d().a(ref node, b_, null, false))
        {
            return NavigatorState.Empty;
        }

        Quire.Native.PtcEquationEditor.bq navigator = Quire.Native.PtcEquationEditor.bq.c(Direction.Left, node);
        int valueLength = b + d.Length;
        int nodeValueLength = node.NodeInfoValueLength;
        if (valueLength > nodeValueLength)
        {
            valueLength = nodeValueLength;
        }

        NavigatorState state = navigator.f();
        if (state.Current != null && state.Current.CarriesValue)
        {
            state = state.ChangeValueRange(valueLength);
        }

        return state;
    }
}
