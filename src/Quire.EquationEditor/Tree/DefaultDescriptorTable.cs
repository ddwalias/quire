#nullable disable
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Parsing.Panceaux;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree;

public partial class DefaultDescriptorTable
{
    private static partial class a_
    {
        public const int a = 10;
        public const int b = 10;
        public const int c = 11;
        public const int d = 20;
        public const int e = 20;
        public const int f = 21;
        public const int g = 30;
        public const int h = 40;
        public const int i = 41;
        public const int j = 50;
        public const int k = 51;
        public const int l = 70;
        public const int m = 71;
        public const int n = 72;
        private const int o = 80;
        public const int p = 80;
        public const int q = 80;
        public const int r = 80;
        public const int s = 80;
        public const int t = 80;
        public const int u = 80;
        public const int v = 81;
        public const int w = 90;
        public const int x = 90;
        public const int y = 100;
        public const int z = 100;
        public const int aa = 110;
        public const int ab = 110;
        public const int ac = 110;
        public const int ad = 110;
        public const int ae = 110;
        public const int af = 120;
        public const int ag = 120;
        public const int ah = 130;
        public const int ai = 130;
        public const int aj = 140;
        public const int ak = 140;
        public const int al = 141;
        public const int am = 142;
        public const int an = 143;
        public const int ao = 150;
        public const int ap = 150;
        public const int aq = 160;
        public const int ar = 160;
        public const int @as = 160;
        public const int at = 160;
        public const int au = 170;
        public const int av = 170;
        public const int aw = 180;
        public const int ax = 180;
        public const int ay = 180;
        public const int az = 180;
        public const int a0 = 180;
        public const int a1 = 190;
        public const int a2 = 190;
        public const int a3 = 200;
        public const int a4 = 200;
        public const int a5 = 200;
        public const int a6 = 200;
        public const int a7 = 200;
        public const int a8 = 290;
        public const int a9 = 290;
        public const int ba = 290;
        public const int bb = 290;
        public const int bc = 290;
        public const int bd = 290;
        public const int be = 299;
        public const int bf = 300;
        public const int bg = 300;
        public const int bh = 2147483647;
        public const int bi = 2147483647;
        public const int bj = 2147483647;
        public const int bk = 2147483647;
        public const int bl = 2147483647;
        public const int bm = 2147483647;
        public const int bn = 2147483647;
        public const int bo = 2147483647;
        public const int bp = 2147483647;
        public const int bq = 2147483647;
        public const int br = 2147483647;
        public const int bs = 2147483647;
        public const int bt = 2147483647;
        public const int bu = 2147483647;
        public const int bv = 2147483647;
    }

    private static partial class b_
    {
        public static System.Func<Quire.Native.PtcEquationEditor.r, Quire.EquationEditor.Tree.INodeInfo, Quire.EquationEditor.Tree.MathNode[], Quire.EquationEditor.Tree.MathNode> a;
        public static System.Func<Quire.Native.PtcEquationEditor.r, Quire.EquationEditor.Tree.INodeInfo, Quire.EquationEditor.Tree.MathNode[], Quire.EquationEditor.Tree.MathNode> b;
        public static System.Func<Quire.Native.PtcEquationEditor.r, Quire.EquationEditor.Tree.INodeInfo, Quire.EquationEditor.Tree.MathNode[], Quire.EquationEditor.Tree.MathNode> c;
    }


    [MirrorStub]
    [MirrorBlocked("Mathcad caches the table delegates in the b holder fields and builds the strings with string.Format; Roslyn emits <>O caches and interpolated strings")]
    private void f() => throw MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    private void e()
    {
        MathNodeDescriptorPiggyback mathNodeDescriptor = new MathNodeDescriptorPiggyback("ScriptableControl", "MATRIX");
        mathNodeDescriptor.ChildCount = 1;
        mathNodeDescriptor.IsNary = true;
        mathNodeDescriptor.NavigablePartCount = 2;
        mathNodeDescriptor.Fixity = Fixity.Outfix;
        mathNodeDescriptor.SetNavigablePartPositions(0, 1);
        mathNodeDescriptor.SetInherentChildren(1);
        mathNodeDescriptor.SetContainerSlots(new int[1]);
        mathNodeDescriptor.AllowVerticalNavigation = false;
        mathNodeDescriptor.SetNavigatablePartRows(0, 2);
        mathNodeDescriptor.SetChildrenRows(0, 1);
        mathNodeDescriptor.IsSkipGenerateVisual = true;
        mathNodeDescriptor.SetPrimalChildTypeoverExtendDirections(Direction.Left, Direction.Right);
        mathNodeDescriptor.Precedence = 200;
        mathNodeDescriptor.FirstElementDescriptorName = "ScriptableControl";
        mathNodeDescriptor.LastElementDescriptorName = "ScriptableControl";
        mathNodeDescriptor.SetPrimalChildTypeoverExtendDirections(Direction.Left, Direction.Right);
        mathNodeDescriptor.OperatorSExpName = "@ScriptableControl";
        mathNodeDescriptor.RestrictParent(new Rule("DEFINITION", 1));
        mathNodeDescriptor.RestrictParent(new Rule("ROOT", new int[1]));
        mathNodeDescriptor.AllowCaretOnLeft = false;
        mathNodeDescriptor.AllowCaretOnRight = false;
        mathNodeDescriptor.AllChildSlotsAreContainerSlots = true;
        mathNodeDescriptor.OperatorVisualRepresentation = "[]";
        mathNodeDescriptor.az = b_.c ??= new(r.c);
        mathNodeDescriptor.InfoType = typeof(InputScriptableWithInputNodeInfo);
        mathNodeDescriptor.XMLFormat = "scriptableControl";
        Add(mathNodeDescriptor);
    }

    private void d()
    {
    MathNodeDescriptor mathNodeDescriptor = new MathNodeDescriptor("LB_ADDITION");
    mathNodeDescriptor.RLFormat = "(op_add:0x{1:x8} {2} {3})";
    mathNodeDescriptor.SplitOposite = "ADDITION";
    mathNodeDescriptor.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor.OperatorSymbol = '\u002B';
    mathNodeDescriptor.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor.OperatorSExpName = "LB_+";
    mathNodeDescriptor.ChildCount = 2;
    mathNodeDescriptor.Fixity = Fixity.Infix;
    mathNodeDescriptor.Associativity = Associativity.None;
    mathNodeDescriptor.NavigablePartCount = 1;
    mathNodeDescriptor.SetNavigablePartPositions(1);
    mathNodeDescriptor.Precedence = 100;
    mathNodeDescriptor.OperatorVisualRepresentation = "+";
    Add(mathNodeDescriptor);
    MathNodeDescriptor mathNodeDescriptor2 = new MathNodeDescriptor("LB_SUBTRACTION");
    mathNodeDescriptor2.RLFormat = "(op_sub:0x{1:x8} {2} {3})";
    mathNodeDescriptor2.SplitOposite = "SUBTRACTION";
    mathNodeDescriptor2.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor2.OperatorSymbol = '\u002D';
    mathNodeDescriptor2.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor2.OperatorSExpName = "LB_-";
    mathNodeDescriptor2.ChildCount = 2;
    mathNodeDescriptor2.Fixity = Fixity.Infix;
    mathNodeDescriptor2.Associativity = Associativity.Left;
    mathNodeDescriptor2.NavigablePartCount = 1;
    mathNodeDescriptor2.SetNavigablePartPositions(1);
    mathNodeDescriptor2.Precedence = 100;
    mathNodeDescriptor2.OperatorVisualRepresentation = "-";
    Add(mathNodeDescriptor2);
    MathNodeDescriptor mathNodeDescriptor3 = new MathNodeDescriptor("LB_MULTIPLICATION");
    mathNodeDescriptor3.RLFormat = "(op_mult:0x{1:x8} {2} {3})";
    mathNodeDescriptor3.SplitOposite = "MULTIPLICATION";
    mathNodeDescriptor3.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor3.OperatorSymbol = '\u22C5';
    mathNodeDescriptor3.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor3.OperatorSExpName = "LB_*";
    mathNodeDescriptor3.ChildCount = 2;
    mathNodeDescriptor3.Fixity = Fixity.Infix;
    mathNodeDescriptor3.Associativity = Associativity.None;
    mathNodeDescriptor3.NavigablePartCount = 1;
    mathNodeDescriptor3.SetNavigablePartPositions(1);
    mathNodeDescriptor3.Precedence = 140;
    mathNodeDescriptor3.OperatorVisualRepresentation = "*";
    Add(mathNodeDescriptor3);
    MathNodeDescriptor mathNodeDescriptor4 = new MathNodeDescriptor("LB_INLINE_DIVISION");
    mathNodeDescriptor4.RLFormat = "(op_div:0x{1:x8} {2} {3})";
    mathNodeDescriptor4.SplitOposite = "INLINE_DIVISION";
    mathNodeDescriptor4.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor4.OperatorSExpName = "LB_÷";
    mathNodeDescriptor4.OperatorSymbol = '\u00F7';
    mathNodeDescriptor4.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor4.ChildCount = 2;
    mathNodeDescriptor4.Fixity = Fixity.Infix;
    mathNodeDescriptor4.Associativity = Associativity.Left;
    mathNodeDescriptor4.NavigablePartCount = 1;
    mathNodeDescriptor4.SetNavigablePartPositions(1);
    mathNodeDescriptor4.Precedence = 140;
    mathNodeDescriptor4.OperatorVisualRepresentation = "÷";
    Add(mathNodeDescriptor4);
    }

    public static readonly DefaultDescriptorTable Default;

    public static FormattedString ClearSymbolicFunctionOperator;

    static DefaultDescriptorTable()
    {
    ClearSymbolicFunctionOperator = FormattedString.CreateEditable("clear");
    ClearSymbolicFunctionOperator.Insert(ClearSymbolicFunctionOperator.Length, "sym", 1);
    Default = new DefaultDescriptorTable();
    }

    private DefaultDescriptorTable()
    {
    f();
    c();
    b();
    }

    private void c()
    {
    FunctionOperatorsList = new List<FunctionOperatorDescriptor>
    {
        new FunctionOperatorDescriptor
        {
            Name = "root",
            ArgumentCount = 2,
            RlFormat = "(op_root:0x{1:x8} (as_f8 mc_TOL) (lambda ({3}) {2}) {3})",
            ArgumentLabels = new List<IdLabels?>
            {
                null,
                IdLabels.Variable
            }
        },
        new FunctionOperatorDescriptor
        {
            Name = "root",
            ArgumentCount = 4,
            RlFormat = "(op_root_bracket:0x{1:x8} (as_f8 mc_TOL) (lambda ({3}) {2}) {4} {5})",
            ArgumentLabels = new List<IdLabels?>
            {
                null,
                IdLabels.Variable,
                null,
                null
            }
        },
        new FunctionOperatorDescriptor
        {
            Name = "if",
            ArgumentCount = 3,
            RlFormat = "(if:0x{1:x8} {2} {3} {4})"
        },
        new FunctionOperatorDescriptor
        {
            Name = "clear",
            ArgumentCount = -1,
            RlFormat = "(undefine:0x{1:x8} {2})",
            ArgumentLabels = new List<IdLabels?> { IdLabels.Variable }
        },
        new FunctionOperatorDescriptor
        {
            Name = "clear.sym",
            ArgumentCount = -1,
            RlFormat = "(undefine-symbolic:0x{1:x8} {2})",
            ArgumentLabels = new List<IdLabels?> { IdLabels.Variable }
        },
        new FunctionOperatorDescriptor
        {
            Name = ClearSymbolicFunctionOperator.ToString(),
            ArgumentCount = -1,
            RlFormat = "(undefine-symbolic:0x{1:x8} {2})",
            ArgumentLabels = new List<IdLabels?> { IdLabels.Variable }
        },
        new FunctionOperatorDescriptor
        {
            Name = "find",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Find",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "minerr",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Minerr",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "maximize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Maximize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "minimize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Minimize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "odesolve",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Odesolve",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "pdesolve",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Pdesolve",
            ArgumentCount = -1,
            RlFormat = null
        }
    };
    }

    [MirrorVerified("Release IL")]
    [System.Runtime.CompilerServices.SkipLocalsInit]
    private void b()
    {
        IDLabelMapDictionary = new Dictionary<string, IdLabels>
        {
            { "ORIGIN", IdLabels.System },
            { "TOL", IdLabels.System },
            { "CTOL", IdLabels.System },
            { "PRNCOLWIDTH", IdLabels.System },
            { "PRNPRECISION", IdLabels.System },
            { "CWD", IdLabels.System },
            { "Seed", IdLabels.System },
            { "in0", IdLabels.System },
            { "in1", IdLabels.System },
            { "in2", IdLabels.System },
            { "in3", IdLabels.System },
            { "in4", IdLabels.System },
            { "in5", IdLabels.System },
            { "in6", IdLabels.System },
            { "in7", IdLabels.System },
            { "in8", IdLabels.System },
            { "in9", IdLabels.System },
        };
    }

    [MirrorVerified("Release IL")]
    private Delegate0 a(params string[] names) => new c_ { a_ = this, b = new List<string>(names) }.a;

    private void a()
    {
    MathNodeDescriptor mathNodeDescriptor = base["RSCALE"];
    MathNodeDescriptor mathNodeDescriptor2 = base["MULTIPLICATION"];
    List<string> list = new List<string>();
    foreach (MathNodeDescriptor value in Values)
    {
        if (value.Precedence < mathNodeDescriptor2.Precedence && !value.HasContainerSlot)
        {
            list.Add(value.DescriptorName);
        }
    }
    mathNodeDescriptor.ProhibitChild(new Rule(1, list.ToArray()), new ReparentChild("GROUPING", 1));
    }

    partial class c_
    {
        [MirrorName("a")]
        public DefaultDescriptorTable a_;

        public List<string> b;

        [MirrorVerified("Release IL")]
        public c_() { }

        [MirrorStub]
        [MirrorBlocked("Mathcad calls get_Values with a non-virtual call on a field receiver, which Roslyn does not emit")]
        internal void a() => throw MirrorStub.NotImplemented();
    }
}
