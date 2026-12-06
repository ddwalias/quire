using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;
using Quire.Undo;

namespace Quire.EquationEditor.Tree;

public partial class LimitSideNodeInfo
{
    private static readonly IDictionary<LimitSide, string> b;
    private static IDictionary<string, LimitSide> c;

    [System.Runtime.CompilerServices.SkipLocalsInit]
    static LimitSideNodeInfo()
    {
        b = new Dictionary<LimitSide, string>
        {
            { LimitSide.TwoSided, "@TWO_SIDED" },
            { LimitSide.RightHandSide, "@RIGHT_HAND" },
            { LimitSide.LeftHandSide, "@LEFT_HAND" },
        };
        c = new Dictionary<string, LimitSide>
        {
            { "-", LimitSide.LeftHandSide },
            { "+", LimitSide.RightHandSide },
        };
        b.Each(a.a_.a__);
    }

    public override string ValueSExpression => b[Value];

    public new LimitSide Value
    {
        get => (LimitSide)base.Value;
        set => base.Value = value;
    }

    public static bool IsSExpressionOf(string sexp)
    {
        return b.Values.Contains(sexp);
    }

    public static bool IsValidInitializerString(string s)
    {
        return c.ContainsKey(s);
    }

    public LimitSideNodeInfo()
    {
        using (new CommandScope(new CompoundCommand()))
        {
            Value = LimitSide.TwoSided;
        }
    }

    public LimitSideNodeInfo(string limitSide)
    {
        using (new CommandScope(new CompoundCommand()))
        {
            Value = c[limitSide];
        }
    }

    public LimitSideNodeInfo(LimitSideNodeInfo other)
    {
        using (new CommandScope(new CompoundCommand()))
        {
            Value = other.Value;
        }
    }

    protected override object bk()
    {
        return new LimitSideNodeInfo(this);
    }

    public override bool IsEquivalentTo(INodeInfo other)
    {
        if (!(other is LimitSideNodeInfo))
        {
            return false;
        }

        return IsEquivalentTo((LimitSideNodeInfo)other);
    }

    public bool IsEquivalentTo(LimitSideNodeInfo other)
    {
        if (other == null)
        {
            return false;
        }

        return Value == other.Value;
    }

    partial class a
    {
        [MirrorName("a")]
        public static readonly a a_ = new();

        [MirrorName("a")]
        internal void a__(KeyValuePair<LimitSide, string> item)
        {
            c.Add(item.Value, item.Key);
        }
    }
}
