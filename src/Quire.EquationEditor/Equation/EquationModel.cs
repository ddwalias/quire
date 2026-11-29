using System;
#nullable disable
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Scoping;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Equation;

public partial class EquationModel
{
    [MirrorVerified("Release IL")]
    private NavigatorState q;

    [MirrorVerified("Release IL")]
    private void ac() => FireExpressionValueChanged(q, false);

    [MirrorVerified("Release IL")]
    public EquationModel Clone() => new EquationModel(this);

    [MirrorVerified("Release IL")]
    public bool AtLeftEdge() => AtEdge(Direction.Left);

    [MirrorVerified("Release IL")]
    public bool AtRightEdge() => AtEdge(Direction.Right);

    [MirrorVerified("Release IL")]
    public void HandleInputTagChanged(bool isInput) => IsRestrictedReadOnly = isInput;

    [MirrorVerified("Release IL")]
    internal b_ o;

    [MirrorVerified("Release IL")]
    private bool z() => o.a0();

    [MirrorVerified("Release IL")]
    public bool CanCopy() => o.a5();

    [MirrorVerified("Release IL")]
    public bool CanCut() => CanCopy();

    [MirrorVerified("Release IL")]
    public bool CanPaste() => o.d();

    [MirrorVerified("Release IL")]
    public void SelectTo(MathNode node, Direction nodeSide, Direction dragDirection) => o.al(node, nodeSide, dragDirection);

    [MirrorVerified("Release IL")]
    public void Clear() => Clear(false);

    [MirrorVerified("Release IL")]
    public void MoveLeft() => o.z();

    [MirrorVerified("Release IL")]
    public void MoveLeftByTerm() => o.v();

    [MirrorVerified("Release IL")]
    public void MoveRight() => o.y();

    [MirrorVerified("Release IL")]
    public void MoveRightByTerm() => o.u();

    [MirrorVerified("Release IL")]
    public void MoveUp() => o.x();

    [MirrorVerified("Release IL")]
    public void MoveDown() => o.w();

    [MirrorVerified("Release IL")]
    public void JumpToNode(MathNode newNode, Direction caretSide) => o.ag(newNode, caretSide);

    [MirrorVerified("Release IL")]
    public void ExpandScope() => o.ao();

    [MirrorVerified("Release IL")]
    public void CancelScope() => o.a2();

    [MirrorVerified("Release IL")]
    public void ScopeLeft() => o.am();

    [MirrorVerified("Release IL")]
    public void ScopeRight() => o.an();

    [MirrorVerified("Release IL")]
    public void SelectLeft() => o.ah();

    [MirrorVerified("Release IL")]
    public void SelectRight() => o.ai();

    [MirrorVerified("Release IL")]
    public void SelectToEnd() => o.aj();

    [MirrorVerified("Release IL")]
    public void SelectToStart() => o.ak();

    [MirrorVerified("Release IL")]
    public void CancelTypeover() => o.bc();

    [MirrorVerified("Release IL")]
    public void ToggleSubscript() => o.m();

    [MirrorVerified("Release IL")]
    public void MoveToCurrentExpressionStart() => o.r();

    [MirrorVerified("Release IL")]
    public void MoveToCurrentExpressionEnd() => o.q();

    [MirrorVerified("Release IL")]
    public void MoveToOppositeSide() => o.s();

    [MirrorVerified("Release IL")]
    public void SetCurrentOperatorMayBeReplaced(bool currentOperatorMayBeReplaced) => CurrentOperatorMayBeReplaced = currentOperatorMayBeReplaced;

    [MirrorVerified("Release IL")]
    public void MoveToRegionStart() => o.ae();

    [MirrorVerified("Release IL")]
    public void MoveToRegionEnd() => o.af();

    [MirrorVerified("Release IL")]
    public void FullyContractScope() => o.a9();

    [MirrorVerified("Release IL")]
    public void FullyExpandScope() => o.ap();

    [MirrorVerified("Release IL")]
    public void ContractScope() => o.a8();

    [MirrorVerified("Release IL")]
    public bool CanNavigate(Direction direction) => o.p(direction);

    [MirrorVerified("Release IL")]
    public void MoveToCurrentExpressionExtreme(Direction direction) => o.r(direction);

    [MirrorVerified("Release IL")]
    public void FireSynchEvents() => o.t();

    [MirrorVerified("Release IL")]
    internal EquationModel(r first, ax second) : this(first, second, null, null, null) { }

    [MirrorVerified("Release IL")]
    private bool i() => o.j();

    [MirrorVerified("Release IL")]
    private bool h() => o.bi();

    [MirrorVerified("Release IL")]
    private bool g() => o.a4();

    [MirrorVerified("Release IL")]
    private bool f() => o.bj();

    [MirrorVerified("Release IL")]
    private bool e() => o.au();

    [MirrorVerified("Release IL")]
    private bool a() => o.at();

    [MirrorVerified("Release IL")]
    private EngineError ax;

    [MirrorVerified("Release IL")]
    public EngineError Error => ax;

    [MirrorVerified("Release IL")]
    private IList<EngineRedefInfo> ay;

    [MirrorVerified("Release IL")]
    public IList<EngineRedefInfo> EngineWarnings { get => ay; set => ay = value; }

    [MirrorVerified("Release IL")]
    public EquationEditModeEnum Mode => o.e();

    [MirrorVerified("Release IL")]
    private bool az;

    [MirrorVerified("Release IL")]
    public bool IsReplacingPreviouseOperator { get => az; set => az = value; }

    [MirrorVerified("Release IL")]
    private bool a0;

    [MirrorVerified("Release IL")]
    public bool CurrentOperatorMayBeReplaced { get => a0; set => a0 = value; }

    [MirrorVerified("Release IL")]
    private Direction a1;

    [MirrorVerified("Release IL")]
    public Direction ReplaceDirectionForMultiKeyOp { get => a1; set => a1 = value; }

    [MirrorVerified("Release IL")]
    private bool a2;

    [MirrorVerified("Release IL")]
    public bool PrevStepForMultiKeyOpFailed { get => a2; set => a2 = value; }

    [MirrorVerified("Release IL")]
    private IResultNode a4;

    [MirrorVerified("Release IL")]
    public IResultNode EngineResultForSerialization { get => a4; set => a4 = value; }

    [MirrorVerified("Release IL")]
    private MathNode x;

    [MirrorVerified("Release IL")]
    public MathNode ErrorNode { get => x; set => x = value; }

    [MirrorVerified("Release IL")]
    internal TypeoverState p;

    [MirrorVerified("Release IL")]
    public TypeoverState CurrentTypeoverState => p;

    [MirrorVerified("Release IL")]
    private bool a7;

    [MirrorVerified("Release IL")]
    public bool IsModified { get => a7; set => a7 = value; }

    [MirrorVerified("Release IL")]
    public string ScopedSExpression => o.ay();

    [MirrorVerified("Release IL")]
    public Direction ScopeSide => o.ax();

    [MirrorVerified("Release IL")]
    private bool ba;

    [MirrorVerified("Release IL")]
    public bool IsMathFormatHandledLocally { get => ba; set => ba = value; }

    [MirrorVerified("Release IL")]
    private bool bc;

    [MirrorVerified("Release IL")]
    public bool OverrideIdLabelByResolvedForDefinitionLhs { get => bc; set => bc = value; }

    [MirrorVerified("Release IL")]
    public string TypeoverSExpression => o.ba();

    [MirrorVerified("Release IL")]
    public ScopedNodes ScopedNodesByLines => o.az();

    [MirrorVerified("Release IL")]
    public IList<MathNode> TypeoverNodes => o.bb();

    partial class b_
    {
        [MirrorVerified("Release IL")]
        public virtual Direction ax() => Direction.Indeterminate;

        [MirrorVerified("Release IL")]
        public virtual string ay() => null;

        [MirrorVerified("Release IL")]
        public virtual string ba() => null;

        [MirrorVerified("Release IL")]
        public void z() => k(Direction.Left);

        [MirrorVerified("Release IL")]
        public void y() => k(Direction.Right);

        [MirrorVerified("Release IL")]
        public void x() => k(Direction.Up);

        [MirrorVerified("Release IL")]
        public void w() => k(Direction.Down);

        [MirrorVerified("Release IL")]
        public void v() => q(Direction.Left);

        [MirrorVerified("Release IL")]
        public void u() => q(Direction.Right);

        [MirrorVerified("Release IL")]
        public void r() => r(Direction.Left);

        [MirrorVerified("Release IL")]
        public void q() => r(Direction.Right);

        [MirrorVerified("Release IL")]
        public virtual void a8() { }

        [MirrorVerified("Release IL")]
        public virtual void ap() { }

        [MirrorVerified("Release IL")]
        public virtual void a9() { }

        [MirrorVerified("Release IL")]
        public virtual void a2() => throw new InvalidOperationException("You need to call BeginScope before actually scoping in a direction");

        [MirrorVerified("Release IL")]
        public virtual void ah() { }

        [MirrorVerified("Release IL")]
        public virtual void ai() { }

        [MirrorVerified("Release IL")]
        public virtual void ak() { }

        [MirrorVerified("Release IL")]
        public virtual void aj() { }

        [MirrorVerified("Release IL")]
        public virtual void bc() => throw new InvalidOperationException("not in typeover mode");

        [MirrorVerified("Release IL")]
        public virtual bool x(FormattedString formattedString) => false;

        [MirrorVerified("Release IL")]
        public virtual bool z(string text) => false;

        [MirrorVerified("Release IL")]
        public virtual bool y(InputControlTypes inputControlTypes) => false;

        [MirrorVerified("Release IL")]
        public virtual bool a4(FindReplaceQuery findReplaceQuery) => false;

        [MirrorVerified("Release IL")]
        public virtual bool aa(FormattedString formattedString, int index, Nullable<IdLabels> idLabels) => false;

        [MirrorVerified("Release IL")]
        public virtual bool au() => false;

        [MirrorVerified("Release IL")]
        public virtual bool n() => false;

        [MirrorVerified("Release IL")]
        public virtual bool a5() => false;

        [MirrorVerified("Release IL")]
        public virtual void a6() { }

        [MirrorVerified("Release IL")]
        public virtual bool a7() => false;

        [MirrorVerified("Release IL")]
        public virtual bool aw() => false;

        [MirrorVerified("Release IL")]
        public virtual bool l() => false;

        [MirrorVerified("Release IL")]
        public virtual bool o() => false;

        [MirrorVerified("Release IL")]
        public virtual void m() { }

        [MirrorVerified("Release IL")]
        protected virtual bool aq(Direction directionArg, MathNode mathNode) => false;

        [MirrorVerified("Release IL")]
        public virtual bool p(Direction directionArg) => true;

        [MirrorVerified("Release IL")]
        public virtual bool ab(MathNode mathNode) => false;

        [MirrorVerified("Release IL")]
        public virtual bool ac(MathNode mathNode) => false;

        [MirrorVerified("Release IL")]
        public virtual bool a3(FindReplaceQuery findReplaceQuery) => false;
    }

    partial class e_
    {
        [MirrorVerified("Release IL")]
        private bool h;

        [MirrorVerified("Release IL")]
        public bool b() => h;

        [MirrorVerified("Release IL")]
        public void a(bool flag) => h = flag;
    }

    partial class f_
    {
        [MirrorName("a")]
        public static readonly f_ a_;

        [MirrorName("b")]
        public static Func<MathNode, bool> b_;

        public static Func<MathNode, bool> c;

        public static Func<(RedefinitionWarning parsedWarning, MathNode warningNode), bool> d;

        public static Func<IdLabels?, bool> e;

        static f_()
        {
            a_ = new f_();
        }

        [MirrorVerified("Release IL")]
        public f_() { }

        [MirrorVerified("Release IL")]
        internal bool b(MathNode mathNode) => !mathNode.IsReadonly;

        [MirrorVerified("Release IL")]
        internal bool a(MathNode mathNode) => mathNode.IsReadonly;

        [MirrorVerified("Release IL")]
        internal bool a((RedefinitionWarning parsedWarning, MathNode warningNode) args) => args.warningNode != null;

        [MirrorVerified("Release IL")]
        internal bool a(IdLabels? label) => label.HasValue;
    }

    partial class g_
    {
        [MirrorVerified("Release IL")]
        public g_() { }
    }

    partial class h_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public MathNode b;

        [MirrorVerified("Release IL")]
        public h_() { }

        [MirrorVerified("Release IL")]
        internal bool a()
        {
            a_.s__[0] = b;
            return true;
        }
    }

    partial class i_
    {
        [MirrorName("a")]
        public MathNode a_;

        public h_ b;

        [MirrorVerified("Release IL")]
        public i_() { }

        [MirrorVerified("Release IL")]
        internal void a()
        {
            b.a_.s__[0] = a_;
        }
    }

    partial class j_
    {
        [MirrorVerified("Release IL")]
        public j_() { }
    }

    partial class k_
    {
        [MirrorName("a")]
        public IdLabelToStringConverter a_;

        public Func<string, IdLabels?> b;

        [MirrorVerified("Release IL")]
        public k_() { }

        [MirrorVerified("Release IL")]
        internal IdLabels? a(string value) => (IdLabels?)a_.ConvertBack(value, typeof(IdLabels), null, null);
    }

    partial class l_
    {
        [MirrorVerified("Release IL")]
        public l_() { }
    }

    partial class m_
    {
        [MirrorName("a")]
        public EquationModel a_;

        [MirrorName("b")]
        public System.Windows.Visibility b_;

        [MirrorVerified("Release IL")]
        public m_() { }

        [MirrorStub]
        [MirrorBlocked("Mathcad calls the private setter a(Visibility) with call; a property set on a field receiver is emitted as callvirt set_VisibleLhsOfDefinition")]
        internal void b() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        [MirrorStub]
        [MirrorBlocked("Mathcad calls the private setter a(Visibility) with call; a property set on a field receiver is emitted as callvirt set_VisibleLhsOfDefinition")]
        internal bool a() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    partial class n_
    {
        [MirrorVerified("Release IL")]
        public n_() { }
    }

    partial class o_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public FindReplaceQuery b;

        [MirrorVerified("Release IL")]
        public o_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.a4(b);
    }

    partial class p_
    {
        [MirrorVerified("Release IL")]
        public p_() { }
    }

    partial class q_
    {
        [MirrorVerified("Release IL")]
        public q_() { }
    }

    partial class r_
    {
        [MirrorVerified("Release IL")]
        public r_() { }
    }

    partial class s_
    {
        [MirrorVerified("Release IL")]
        public s_() { }
    }

    partial class t_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public MathNode b;

        [MirrorVerified("Release IL")]
        public t_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.ac(b);
    }

    partial class u_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public MathNode b;

        [MirrorVerified("Release IL")]
        public u_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.w(b);
    }

    partial class v_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public Direction b;

        [MirrorVerified("Release IL")]
        public v_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.a(b);
    }

    partial class w_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public Direction b;

        [MirrorVerified("Release IL")]
        public w_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.bg(b);
    }

    partial class x_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public FormattedString b;

        [MirrorVerified("Release IL")]
        public x_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.x(b);
    }

    partial class y_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public FormattedString b;

        public IdLabels? c;

        [MirrorVerified("Release IL")]
        public y_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.a(b, c);
    }

    partial class z_
    {
        [MirrorName("a")]
        public EquationModel a_;

        public MathNode b;

        [MirrorVerified("Release IL")]
        public z_() { }

        [MirrorVerified("Release IL")]
        internal bool a() => a_.o.ab(b);
    }

    partial class aa_
    {
        [MirrorVerified("Release IL")]
        public aa_() { }
    }

    partial class ab_
    {
        [MirrorVerified("Release IL")]
        public ab_() { }
    }

    partial class ac_
    {
        [MirrorVerified("Release IL")]
        public ac_() { }
    }

    partial class ad_
    {
        [MirrorVerified("Release IL")]
        public ad_() { }
    }

    partial class ae_
    {
        [MirrorVerified("Release IL")]
        public ae_() { }
    }

    partial class af_
    {
        [MirrorVerified("Release IL")]
        public af_() { }
    }

    partial class ag_
    {
        [MirrorVerified("Release IL")]
        public ag_() { }
    }

    partial class ah_
    {
        [MirrorVerified("Release IL")]
        public ah_() { }
    }

    partial class ai_
    {
        [MirrorVerified("Release IL")]
        public ai_() { }
    }

    partial class a_
    {
        partial class b_
        {
            [MirrorVerified("Release IL")]
            public b_() { }
        }
    }

    partial class a_
    {
        partial class c
        {
            [MirrorVerified("Release IL")]
            public c() { }
        }
    }

    partial class a_
    {
        partial class d
        {
            [MirrorVerified("Release IL")]
            public d() { }
        }
    }

    partial class a_
    {
        partial class e
        {
            [MirrorVerified("Release IL")]
            public e() { }
        }
    }

    partial class c_
    {
        partial class a_
        {
            [MirrorVerified("Release IL")]
            public a_() { }
        }
    }
}
