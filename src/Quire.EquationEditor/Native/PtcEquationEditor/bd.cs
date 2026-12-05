#nullable disable
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Scoping;
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bd
{
    [MirrorVerified("Release IL")]
    public bd(a5 owner, NavigatorSegment segmentToRemove) : base(owner)
    {
        if (segmentToRemove == null)
        {
            throw new System.ArgumentNullException("segmentToRemove");
        }

        a_ = segmentToRemove;
        a(true);
        a(NavigatorState.Empty);
    }

    [MirrorVerified("Release IL")]
    private NavigatorState c;

    [MirrorVerified("Release IL")]
    public NavigatorState a() => c;

    [MirrorVerified("Release IL")]
    public void a(NavigatorState navigatorState) => c = navigatorState;

    [MirrorVerified("Release IL")]
    public bool b() => b_;

    [MirrorVerified("Release IL")]
    public void a(bool flag) => b_ = flag;
}
