#nullable disable
using Quire.Calculation.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class w
{
    [MirrorName("a")]
    private double a_;

    public double Value
    {
        get => a_;
        set => a_ = value;
    }

    [MirrorVerified("Release IL")]
    public static y a(w A_0)
    {
        y y2 = new y();
        y2.RValue = A_0.Value;
        y2.IValue = 0.0;
        return y2;
    }

    [MirrorVerified("Release IL")]
    public override MathNode bo(IResultTreeFormatter A_0)
    {
        if (!A_0.DisplayNumberFormat.ComplexStyleIsPolar)
        {
            return A_0.FormatResult(this);
        }

        return A_0.FormatResult(a(this));
    }

    [MirrorVerified("Release IL")]
    public override t bp()
    {
        w w2 = new w();
        w2.Value = Value;
        return w2;
    }

    [MirrorVerified("Release IL")]
    public override void Accept(IResultNodeVisitor visitor) => visitor.Visit(this);

    [MirrorVerified("Release IL")]
    public w() { }
}
