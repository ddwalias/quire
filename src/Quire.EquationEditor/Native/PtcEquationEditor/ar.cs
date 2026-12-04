#nullable disable
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Scoping;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ar
{
    [MirrorName("a")]
    public static readonly ar a_ = new ar((TypeoverState)null);

    [MirrorVerified("Release IL")]
    public ar() { }

    [MirrorVerified("Release IL")]
    public ar(NavigatorState navigatorState)
    {
        b_ = navigatorState;
    }

    [MirrorVerified("Release IL")]
    public ar(TypeoverState typeoverState)
    {
        c_ = typeoverState;
    }

    [MirrorVerified("Release IL")]
    public ar(al al)
    {
        d_ = al;
    }

    [MirrorVerified("Release IL")]
    public NavigatorState e() => b_.Value;

    [MirrorVerified("Release IL")]
    public bool d() => b_.HasValue;

    [MirrorVerified("Release IL")]
    public bool c() => c_ != null;

    [MirrorVerified("Release IL")]
    public bool b() => d_ != null;

    [MirrorVerified("Release IL")]
    public bool a()
    {
        if (!b_.HasValue && c_ == null)
        {
            return d_ == null;
        }

        return false;
    }
}
