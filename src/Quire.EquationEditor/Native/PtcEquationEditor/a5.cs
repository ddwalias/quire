#nullable disable
using Quire.Mirror;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class a5
{
    [MirrorVerified("Release IL")]
    private at g;

    [MirrorVerified("Release IL")]
    public void a(at first) => g = first;

    [MirrorVerified("Release IL")]
    public a5() { }

    [MirrorVerified("Release IL")]
    public void a(aw aw) => b_ = aw;

    [MirrorVerified("Release IL")]
    public void a(r r) => c_ = r;

    [MirrorVerified("Release IL")]
    public void a(a4 a4) => d_ = a4;

    [MirrorVerified("Release IL")]
    public void a(a6 a6) => e_ = a6;

    [MirrorVerified("Release IL")]
    public void a(a3 a3) => f_ = a3;

    [MirrorVerified("Release IL")]
    public r e() => c_ ?? r.a_;

    [MirrorVerified("Release IL")]
    public a4 d() => d_ ?? a4.b_;

    [MirrorVerified("Release IL")]
    public a6 c() => e_ ?? a6.a__;

    [MirrorVerified("Release IL")]
    public a3 b() => f_ ?? a3.a_;

    [MirrorVerified("Release IL")]
    public at a() => g ?? at.c__;

    [MirrorVerified("Release IL")]
    public aw f() => b_ ?? aw.a__;

    [MirrorVerified("Release IL")]
    public static a5 b(r r)
    {
        if (r == null)
        {
            return a_;
        }

        var result = new a5();
        result.a(r);
        result.a(new at(result.e()));
        result.a(aw.a__);
        result.a(new a4(result.a(), result.f()));
        result.a(new a6(result.e(), result.d()));
        result.a(new a3(result.e()));
        return result;
    }

    static a5()
    {
        a_ = new a5();
    }
}
