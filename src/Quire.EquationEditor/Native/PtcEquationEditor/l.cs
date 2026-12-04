#nullable disable
using Quire.Controls.Core;
using Quire.EquationEditor;
using Quire.EquationEditor.Equation;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class l : global::Quire.EquationEditor.Equation.EquationModel.b_
{
    [MirrorVerified("Release IL")]
    public l(Quire.EquationEditor.Equation.EquationModel model) : this(model, global::Quire.Native.PtcEquationEditor.f.a_) { }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorName("b")]
    private readonly global::Quire.Native.PtcEquationEditor.f b__;
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: base call stub, ordinal placeholder")]
    public l(global::Quire.EquationEditor.Equation.EquationModel A_0, global::Quire.Native.PtcEquationEditor.f A_1) : base(default(global::Quire.EquationEditor.Equation.EquationModel)) { }
    [MirrorVerified("Release IL")]
    public override EquationEditModeEnum e() => EquationEditModeEnum.Normal;

    [MirrorVerified("Release IL")]
    public override NavigatorState f() => ag();

    private new void b(NavigatorState state)
    {
        if (ag().Equals(state))
        {
            return;
        }

        base.a_.NavigatorState = state;
    }
    [MirrorVerified("Release IL")]
    protected override MathNode g() => ag().Current;

    [MirrorVerified("Release IL")]
    public override void h()
    {
        c(NavigatorState.Empty);
        base.h();
    }
    [MirrorVerified("Release IL")]
    public override void i()
    {
        c(NavigatorState.Empty);
        base.i();
    }
    public override bool j(global::Quire.Direction A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public override void k(global::Quire.Direction A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public override void m()
    {
        MathNode current = ag().Current;
        if (!ag().CaretPosition.HasValue)
        {
            return;
        }

        if (current.DescriptorName != "IDENTIFIER")
        {
            return;
        }

        b(ag().ToggleCaretInsertionType());
    }
    public override bool n()
    {
        bq navigator = new bq(ag());
        navigator.c(Direction.Right);
        if (navigator.e() != null && navigator.e().Family == OperatorFamily.Paren && navigator.c() == Direction.Right)
        {
            b(navigator.b(Direction.Right));
            return false;
        }

        return a("GROUPING", Fixity.Suffix);
    }
    public override bool o()
    {
        NavigatorState state = al().a(f().Current);
        if (state.Equals(NavigatorState.Empty))
        {
            return false;
        }

        base.b(state);
        b(state);
        return true;
    }
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: base call stub, ordinal placeholder")]
    public override bool p(global::Quire.Direction A_0) => base.p(A_0);
    private global::Quire.EquationEditor.Tree.MathNode a(global::Quire.EquationEditor.Tree.Navigation.NavigatorState A_0, global::Quire.Direction A_1, ref int A_2, ref int A_3) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private bool b(global::Quire.Direction A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void a(global::Quire.EquationEditor.Tree.Navigation.NavigatorState A_0, global::Quire.Direction A_1) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void a(global::Quire.Direction A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public override void q(global::Quire.Direction A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    public override void r(Direction direction)
    {
        if (ag().Current.CarriesValue)
        {
            b(bq.c(direction, ag().Current).f());
        }
    }
    [MirrorVerified("Release IL")]
    public override void s() { }

    [MirrorVerified("Release IL")]
    public override void t()
    {
        if (av() != this)
        {
            throw new InvalidOperationException("Logic Error: Model is not in NormalMode and we're notifying that we are in a new NavigatorState");
        }
        b();
    }
    private bool a(string A_0, global::System.Nullable<global::Quire.EquationEditor.Tree.Parsing.Fixity> A_1) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    public override bool u(string text) => a(text, null);
    [MirrorVerified("Release IL")]
    public override bool v(DelegateFunction0<MathNode> mathNodeFactory) => a(mathNodeFactory, null);
    public override bool w(global::Quire.EquationEditor.Tree.MathNode A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public virtual bool a(global::Quire.DelegateFunction0<global::Quire.EquationEditor.Tree.MathNode> A_0, global::System.Nullable<global::Quire.EquationEditor.Tree.Parsing.Fixity> A_1) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void a(global::Quire.EquationEditor.Tree.Navigation.NavigatorState A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private bool a() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: closure layout differs from Mathcad")]
    public override bool x(FormattedString A_0) => base.x(A_0);
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: closure layout differs from Mathcad")]
    public override bool y(InputControlTypes A_0) => base.y(A_0);
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: closure layout differs from Mathcad")]
    public override bool z(string A_0) => base.z(A_0);
    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    public override bool aa(FormattedString A_0, int A_1, IdLabels? A_2)
    {
        g_ closure = new g_();
        closure.a_ = this;
        closure.b = A_0;
        closure.c = A_2;
        closure.d = A_1;
        return a(new DelegateFunction0<MathNode>(closure.a), Fixity.None);
    }
    public bool a(global::Quire.EquationEditor.Tree.FormattedString A_0, int A_1, global::System.Nullable<global::Quire.Controls.Core.IdLabels> A_2, string[] A_3) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: base call stub, ordinal placeholder")]
    public override bool ab(global::Quire.EquationEditor.Tree.MathNode A_0) => base.ab(A_0);
    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    public override bool ac(MathNode mathNode) => ab(mathNode);

    [global::Quire.Mirror.MirrorBlocked("unfinished: base call stub, ordinal placeholder")]
    public override void ad() => base.ad();
    [MirrorVerified("Release IL")]
    public override void ae()
    {
        b(bq.c(Direction.Left, base.a_.EquationRoot).f());
    }
    [MirrorVerified("Release IL")]
    public override void af()
    {
        b(bq.c(Direction.Right, base.a_.EquationRoot).f());
    }
    [MirrorVerified("Release IL")]
    public override void ag(MathNode node, Direction direction)
    {
        b(new NavigatorState(node, direction));
    }
    [MirrorVerified("Release IL")]
    public override void ah()
    {
        if (!ag().ValueRange.HasValue)
        {
            return;
        }
        a(ag().CaretPosition.Value - 1);
    }
    [MirrorVerified("Release IL")]
    public override void ai()
    {
        if (!ag().ValueRange.HasValue)
        {
            return;
        }
        a(ag().CaretPosition.Value + 1);
        base.ai();
    }
    [MirrorVerified("Release IL")]
    public override void aj()
    {
        if (!ag().ValueRange.HasValue)
        {
            return;
        }
        a(ag().Current.NodeInfoValueLength);
    }
    [MirrorVerified("Release IL")]
    public override void ak()
    {
        if (!ag().ValueRange.HasValue)
        {
            return;
        }
        a(0);
    }
    private void a(int A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public override void al(global::Quire.EquationEditor.Tree.MathNode A_0, global::Quire.Direction A_1, global::Quire.Direction A_2) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    public override void am()
    {
        a(aa().b);
    }
    [MirrorVerified("Release IL")]
    public override void an()
    {
        a(aa().c);
    }
    [MirrorVerified("Release IL")]
    public override void ao()
    {
        a(aa().a);
    }
    private void a(global::Quire.Delegate1<global::Quire.EquationEditor.Tree.Navigation.NavigatorState> A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: base call stub, ordinal placeholder")]
    public override void ap() => base.ap();
    [MirrorVerified("Release IL")]
    protected override bool aq(Direction direction, MathNode node)
    {
        if (bq.b(ag().Current) && ag().Current.ContainerRoot.Parent == node)
        {
            return ag().WhatSideOfTheNodeIsTheCaret() == Direction.Left;
        }
        return false;
    }
    protected override Direction ar(NavigatorState state) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    public override bool @as(global::Quire.Controls.Core.IdLabels labels)
    {
        bool flag = base.@as(labels);
        if (flag)
        {
            NavigatorState state = ag();
            base.b(state);
            b(state);
        }
        return flag;
    }
    [MirrorVerified("Release IL")]
    public override bool at()
    {
        bool flag = base.at();
        if (flag)
        {
            NavigatorState state = ag();
            base.b(state);
            b(state);
        }
        return flag;
    }
    [MirrorVerified("Release IL")]
    public override bool au()
    {
        NavigatorState state = al().a(ag());
        if (state.Equals(NavigatorState.Empty))
        {
            return false;
        }
        base.b(state);
        b(state);
        return true;
    }
    [MirrorVerified("Release IL")]
    protected override bool av(out MathNode node)
    {
        node = null;
        try
        {
            bool flag = f().Current.DescriptorName == "STRING" && f().CaretPosition.HasValue;
            if (!f().Current.IsPlaceholder && !flag)
            {
                return false;
            }
            if (!base.av(out node))
            {
                return false;
            }
            if (flag && !node.CarriesValue)
            {
                return false;
            }
        }
        catch (Exception)
        {
            return false;
        }
        return true;
    }
    [MirrorVerified("Release IL")]
    public override bool aw()
    {
        if (!av(out var node))
        {
            return false;
        }
        NavigatorState state;
        if (f().Current.DescriptorName == "STRING")
        {
            state = al().a(f().Current, f().CaretPosition.Value, node.NodeInfoValueAsString);
        }
        else
        {
            if (!f().Current.IsNonLabeledIdDescendantAllowed)
            {
                node.ForceUnlabeledIdDescendantsToHaveLabelNone();
            }
            base.a_.HookupDescendantsMatrixFormatChanged(node);
            state = al().a(f().Current, node, global::Quire.Native.PtcEquationEditor.a1.b | global::Quire.Native.PtcEquationEditor.a1.c);
        }
        if (!state.Equals(NavigatorState.Empty))
        {
            base.b(state);
            b(state);
            return true;
        }
        return false;
    }
    [global::Quire.Mirror.MirrorOf("l+a, Ptc.EquationEditor")]
    private sealed partial class a_
    {
        [MirrorVerified("Release IL")]
        public a_() { }

        [MirrorVerified("Release IL")]
        [MirrorName("a")]
        public global::Quire.Native.PtcEquationEditor.l a__;

        public string b;

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode a() => a__.a3().a(b, global::System.Array.Empty<global::Quire.EquationEditor.Tree.MathNode>());
    }

    [global::Quire.Mirror.MirrorOf("l+b, Ptc.EquationEditor")]
    private sealed partial class b_
    {
        [MirrorVerified("Release IL")]
        public b_() { }

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("a")]
        public global::Quire.EquationEditor.Tree.MathNode a_;

        [MirrorVerified("Release IL")]
        internal bool a(global::Quire.EquationEditor.Tree.FunctionOperatorDescriptor A_0) => A_0.Name == a_.NodeInfoValueAsString;
    }

    [global::Quire.Mirror.MirrorOf("l+c, Ptc.EquationEditor")]
    private sealed partial class c
    {
        [MirrorVerified("Release IL")]
        public c() { }

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("a")]
        public global::Quire.Native.PtcEquationEditor.l a_;

        [MirrorVerified("Release IL")]
        public global::Quire.EquationEditor.Tree.LimitSideNodeInfo b;

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode a() => a_.a3().b("LIMIT_SIDE", b);
    }

    [global::Quire.Mirror.MirrorOf("l+d, Ptc.EquationEditor")]
    private sealed partial class d
    {
        [MirrorVerified("Release IL")]
        public d() { }

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("a")]
        public global::Quire.Native.PtcEquationEditor.l a_;

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("b")]
        public global::Quire.Controls.Core.InputControlTypes b_;

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode b() => a_.a3().a("ScriptableControl", b_);

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode a() => a_.a3().a(b_);
    }

    [global::Quire.Mirror.MirrorOf("l+e, Ptc.EquationEditor")]
    private sealed partial class e_
    {
        [MirrorVerified("Release IL")]
        public e_() { }

        [MirrorVerified("Release IL")]
        [MirrorName("a")]
        public global::Quire.Native.PtcEquationEditor.l a__;

        public string b;

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode a() => a__.a3().a(b);
    }

    [global::Quire.Mirror.MirrorOf("l+f, Ptc.EquationEditor")]
    private sealed partial class f_
    {
        [MirrorVerified("Release IL")]
        public f_() { }

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("a")]
        public string a_;

        [MirrorVerified("Release IL")]
        public global::Quire.Native.PtcEquationEditor.l.e_ b;

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode a() => b.a__.a3().a(a_);
    }

    [global::Quire.Mirror.MirrorOf("l+g, Ptc.EquationEditor")]
    private sealed partial class g_
    {
        [MirrorVerified("Release IL")]
        public g_() { }

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("a")]
        public global::Quire.Native.PtcEquationEditor.l a_;

        [MirrorVerified("Release IL")]
        public global::Quire.EquationEditor.Tree.FormattedString b;

        [MirrorVerified("Release IL")]
        public global::System.Nullable<global::Quire.Controls.Core.IdLabels> c;

        [MirrorVerified("Release IL")]
        public int d;

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode a() => a_.a3().a(b, c, d);
    }

    [global::Quire.Mirror.MirrorOf("l+h, Ptc.EquationEditor")]
    private sealed partial class h_
    {
        [MirrorVerified("Release IL")]
        public h_() { }

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("a")]
        public global::Quire.EquationEditor.Tree.MathNode[] a_;

        [MirrorVerified("Release IL")]
        public string[] b;

        [MirrorVerified("Release IL")]
        public global::Quire.Native.PtcEquationEditor.l c;

        [MirrorVerified("Release IL")]
        public global::Quire.EquationEditor.Tree.FormattedString d;

        [MirrorVerified("Release IL")]
        public global::System.Nullable<global::Quire.Controls.Core.IdLabels> e;

        [MirrorVerified("Release IL")]
        internal void a(int index)
        {
            a_[index] = global::Quire.Native.PtcEquationEditor.r.a_.a(b[index]);
        }

        [MirrorVerified("Release IL")]
        internal global::Quire.EquationEditor.Tree.MathNode a() => c.a3().a(global::Quire.Native.PtcEquationEditor.r.a_.a(d), e, a_);
    }

    [global::Quire.Mirror.MirrorOf("l+i, Ptc.EquationEditor")]
    private sealed partial class i_
    {
        [MirrorVerified("Release IL")]
        public i_() { }

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorName("a")]
        public global::Quire.EquationEditor.Tree.MathNode a_;

        [global::Quire.Mirror.MirrorStub]
        public global::Quire.EquationEditor.Tree.MathNode b;

        [global::Quire.Mirror.MirrorStub]
        public global::Quire.EquationEditor.Tree.MathNode c;

        [global::Quire.Mirror.MirrorStub]
        public global::Quire.Native.PtcEquationEditor.l d;

        [global::Quire.Mirror.MirrorStub]
        public global::Quire.Direction e;

        internal void a(global::Quire.EquationEditor.Tree.Navigation.NavigatorState A_0) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

}
