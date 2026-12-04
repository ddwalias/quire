#nullable disable
using System.Collections.Generic;
using Quire.Calculation.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class v
{
    // Mathcad's field b and its private accessor b() share a name in IL; C# needs the field renamed.
    [MirrorName("b")]
    private IList<Unit> b_;

    public v()
    {
        a(new List<Unit>());
    }

    [MirrorVerified("Release IL")]
    public IList<Unit> Units => b_;

    [MirrorVerified("Release IL")]
    private void a(IList<Unit> units) => b_ = units;

    IResultNode IUnitedValueResultNode.Value
    {
        get => a();
        set => a((t)value);
    }

    [MirrorVerified("Release IL")]
    public void AddUnit(string canonicalName, int powerNumerator, int powerDenominator)
    {
        Units.Add(new Unit
        {
            CanonicalName = canonicalName,
            Symbol = DefaultUnitDescriptorTable.Instance[canonicalName].Symbol,
            PowerNumerator = powerNumerator,
            PowerDenominator = powerDenominator
        });
    }

    [MirrorVerified("Release IL")]
    public override MathNode bo(IResultTreeFormatter resultTreeFormatter) => resultTreeFormatter.FormatResult(this);

    [MirrorVerified("Release IL")]
    public override t bp()
    {
        v v2 = new v();
        v2.a(a().bp());
        v v3 = v2;
        foreach (Unit unit in Units)
        {
            v3.Units.Add(unit);
        }

        return v3;
    }

    [MirrorVerified("Release IL")]
    public override void Accept(IResultNodeVisitor visitor) => visitor.Visit(this);

    [MirrorVerified("Release IL")]
    public t a() => a_;

    [MirrorVerified("Release IL")]
    public void a(t t) => a_ = t;
}
