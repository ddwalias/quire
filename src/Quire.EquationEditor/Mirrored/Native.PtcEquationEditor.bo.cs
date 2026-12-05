using Quire.EquationEditor.Tree;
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
}
