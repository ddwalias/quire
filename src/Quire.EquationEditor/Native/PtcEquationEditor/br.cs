#nullable disable
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class br
{
    [MirrorVerified("Release IL")]
    public br(NavigatorState navigatorState)
    {
        a_ = navigatorState;
        b = new s(a_.Current);
    }

    [MirrorVerified("Release IL")]
    public NavigatorState a()
    {
        MathNode node = b.a();
        return a_.ChangeCurrentAndMakeValid(node);
    }
}
