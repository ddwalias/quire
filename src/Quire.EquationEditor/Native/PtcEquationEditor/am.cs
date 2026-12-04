#nullable disable
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class am
{
    [MirrorVerified("Release IL")]
    public am(al segment)
    {
        a_ = new s(segment.LeftNode);
        b_ = new s(segment.RightNode);
        c = segment.c();
    }

    [MirrorVerified("Release IL")]
    public al b() => new al(a_.a(), b_.a(), c);

    [MirrorVerified("Release IL")]
    public al a()
    {
        MathNode leftNode = a_.b();
        MathNode rightNode = b_.b();
        if (leftNode == null || rightNode == null)
        {
            return null;
        }

        return new al(leftNode, rightNode, c);
    }
}
