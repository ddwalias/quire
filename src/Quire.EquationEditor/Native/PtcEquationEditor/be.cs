#nullable disable
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Scoping;
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class be
{
    [MirrorVerified("Release IL")]
    public be(a5 owner, NavigatorSegment segmentToReplace, MathNode newNode) : base(owner)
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
        a(true);
    }

    [MirrorVerified("Release IL")]
    private bool c;

    [MirrorVerified("Release IL")]
    public bool a() => c;

    [MirrorVerified("Release IL")]
    public void a(bool flag) => c = flag;
}
