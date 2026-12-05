#nullable disable
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Scoping;
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class bb
{
    [MirrorVerified("Release IL")]
    [System.Runtime.CompilerServices.SkipLocalsInit]
    public bb(a5 owner, LinearSegment segmentToReplace, MathNode newNode, a1 kind) : base(owner)
    {
        if (segmentToReplace == null)
        {
            throw new System.ArgumentNullException("segmentToReplace");
        }

        if (newNode == null)
        {
            throw new System.ArgumentNullException("newNode");
        }

        a_ = segmentToReplace;
        b = newNode;
        c = kind;
        a(true);
    }

    [MirrorVerified("Release IL")]
    private bool d;

    [MirrorVerified("Release IL")]
    public bool a() => d;

    [MirrorVerified("Release IL")]
    public void a(bool flag) => d = flag;
}
