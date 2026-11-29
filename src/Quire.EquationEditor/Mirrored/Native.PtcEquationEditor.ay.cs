#nullable disable
using System.Collections.Generic;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ay
{
    [MirrorName("a")]
    private List<NavigatorState> a_ = new List<NavigatorState>();

    public ay()
    {
    }

    // Mathcad's indexer getter is named b, which collides with the b() method as a C# property name.
    public NavigatorState b(int index)
    {
        return a_[index];
    }

    public bool c()
    {
        return a_.Count > 0;
    }

    public void a(IEnumerable<NavigatorState> states)
    {
        foreach (var state in states)
        {
            a_.Add(state);
        }
    }

    public NavigatorState a()
    {
        if (a_ == null || a_.Count == 0)
        {
            return NavigatorState.Empty;
        }

        var first = a_[0];
        if (first.Current.RestrictFromNavigation)
        {
            return bq.c(Direction.Right, first.Current[0]).f();
        }

        return a_[0];
    }
}
