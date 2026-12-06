#nullable disable
using Quire.Controls.Core;
using Quire.EquationEditor;
using Quire.Matrices;
using Quire.EquationEditor.Equation;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Scoping;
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
    [MirrorVerified("Release IL")]
    public override bool j(Direction direction)
    {
        MathNode outNode;
        if (!ag().Current.IsRooted)
        {
            return false;
        }

        NavigatorState a_ = ag();
        if (a_.Current.NoLogicOnlyVisual)
        {
            a_ = new NavigatorState(a_.Current.Parent);
        }

        ar ar2 = al().a(a_, direction, out outNode);
        if (ar2.c())
        {
            a(ar2.c_);
            i();
            av().t();
            return false;
        }

        if (!ar2.d())
        {
            return false;
        }

        NavigatorState a_2 = ar2.e();
        base.b(a_2);
        b(a_2);
        return true;
    }

    [MirrorVerified("Release IL")]
    public override void k(Direction direction)
    {
        NavigatorState navigatorState = ag();
        if (!DirectionOps.IsHorizontal(direction) || !navigatorState.Current.CarriesValue || !navigatorState.Current.HasCaretPositions || navigatorState.WhatSideOfTheNodeIsTheCaret() == direction)
        {
            a(direction);
            return;
        }

        if (navigatorState.CaretSide == Direction.Left)
        {
            b(navigatorState.ChangeValueRange(0));
            return;
        }

        if (navigatorState.CaretSide == Direction.Right)
        {
            b(navigatorState.ChangeValueRange(navigatorState.Current.NodeInfoValueLength));
            return;
        }

        int value = navigatorState.CaretPosition.Value;
        int nodeInfoValueLength = navigatorState.Current.NodeInfoValueLength;
        int step = direction == Direction.Left ? -1 : 1;
        int nextCaretPosition = value + step;
        if (nextCaretPosition == -1 || nextCaretPosition == nodeInfoValueLength + 1)
        {
            b(navigatorState.ChangeCaretSide(direction));
        }
        else if (navigatorState.Current.DescriptorName != "IDENTIFIER")
        {
            b(navigatorState.ChangeValueRange(nextCaretPosition));
        }
        else
        {
            b(navigatorState.ChangeValueRangeAndInsertionType(nextCaretPosition, NavigatorState.DefaultCaretInsertionType(navigatorState.Current, nextCaretPosition)));
        }
    }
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
    [MirrorVerified("Release IL")]
    public override bool p(Direction direction)
    {
        if (DirectionOps.IsHorizontal(direction))
        {
            return !base.a_.AtEdge(direction);
        }

        if (DirectionOps.IsVertical(direction))
        {
            int row = 0;
            int column = 0;
            MathNode mathNode = a(ag(), direction, ref row, ref column);
            while (mathNode != null)
            {
                int num = mathNode.ChildCount;
                int rowCount = mathNode.RowCount;
                if (rowCount > 1)
                {
                    num = rowCount;
                }

                MatrixNodeInfo matrixNodeInfo = mathNode.NodeInfo as MatrixNodeInfo;
                if (matrixNodeInfo != null)
                {
                    num = matrixNodeInfo.ActualSize.Rows;
                }

                if (row >= 0 && row < num)
                {
                    if (rowCount > 1)
                    {
                        if (mathNode.GetFirstChildIndexOfFollowingRow(row, direction) >= 0)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        return true;
                    }
                }

                NavigatorState a_ = mathNode.RestrictFromNavigation ? new NavigatorState(mathNode) : bq.c(Direction.Left, mathNode).f();
                mathNode = a(a_, direction, ref row, ref column);
            }
        }

        return false;
    }

    [MirrorVerified("Release IL")]
    private new MathNode a(NavigatorState state, Direction direction, ref int row, ref int column)
    {
        int step = direction == Direction.Up ? -1 : 1;
        MathNode current = state.Current;
        if (state.OperatorPartIndex.HasValue && state.CaretSide == Direction.Indeterminate && current.AllowVerticalNavigation && current.RowCount > 1)
        {
            int value = state.OperatorPartIndex.Value;
            row = current.NavigatablePartRows[value];
            row += step;
            return current;
        }

        MathNode nearestVerticalNavigatableAncestor = current.GetNearestVerticalNavigatableAncestor();
        if (nearestVerticalNavigatableAncestor == null)
        {
            return null;
        }

        int branchIndex = current.GetBranchIndexInAncestor(nearestVerticalNavigatableAncestor);
        row = branchIndex;
        if (nearestVerticalNavigatableAncestor.RowCount > 1)
        {
            row = nearestVerticalNavigatableAncestor.ChildrenRows[branchIndex];
        }

        column = 0;
        int columns = 1;
        MatrixNodeInfo matrixNodeInfo = nearestVerticalNavigatableAncestor.NodeInfo as MatrixNodeInfo;
        if (matrixNodeInfo != null)
        {
            columns = matrixNodeInfo.ActualSize.Columns;
            row = MatrixHelper.RowOf(branchIndex, columns);
            column = MatrixHelper.ColumnOf(branchIndex, columns);
        }

        row += step;
        return nearestVerticalNavigatableAncestor;
    }

    [MirrorVerified("Release IL")]
    private new bool b(Direction direction)
    {
        MathNode current = ag().Current;
        if (current.DescriptorName == "ScriptableControl")
        {
            if (!((InputScriptableWithInputNodeInfo)current.NodeInfo).IsInputsAreaShown)
            {
                if (direction == Direction.Right)
                {
                    b(bq.c(Direction.Right, current.EquationRootNode).f());
                    return true;
                }

                if (direction == Direction.Left)
                {
                    b(bq.c(Direction.Left, current.EquationRootNode).f());
                    return true;
                }
            }
        }
        else if (current.DescriptorName == "MATRIX" && ag().NodeSide == DirectionOps.Opposite(direction))
        {
            MatrixNodeInfo matrixNodeInfo = (MatrixNodeInfo)current.NodeInfo;
            if (!matrixNodeInfo.IsInResult)
            {
                if (direction == Direction.Right && matrixNodeInfo.ViewportOffset != new TableCoordinate(0, 0))
                {
                    b(bq.c(Direction.Left, current[MatrixHelper.IndexOf(matrixNodeInfo.ViewportOffset.Row, matrixNodeInfo.ViewportOffset.Column, matrixNodeInfo.FullSize.Columns)]).f());
                    return true;
                }

                if (direction == Direction.Left && matrixNodeInfo.Remainder != new TableSize(0, 0))
                {
                    b(bq.c(Direction.Right, current[MatrixHelper.IndexOf(matrixNodeInfo.ViewportOffset.Row + matrixNodeInfo.ViewportSize.Rows - 1, matrixNodeInfo.ViewportOffset.Column + matrixNodeInfo.ViewportSize.Columns - 1, matrixNodeInfo.FullSize.Columns)]).f());
                    return true;
                }
            }
        }

        return false;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: viewport branch layout differs by one byte in the RowOf guard body")]
    private new void a(NavigatorState state, Direction direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    private new void a(Direction direction)
    {
        NavigatorState a_ = ag();
        if (DirectionOps.IsHorizontal(direction))
        {
            if (b(direction))
            {
                return;
            }

            bq bq2 = new bq(ag());
            if (bq2.d(direction))
            {
                b(bq2.b(direction));
                a(a_, direction);
            }
        }
        else if (DirectionOps.IsVertical(direction))
        {
            int row = 0;
            int column = 0;
            MathNode mathNode = a(ag(), direction, ref row, ref column);
            while (mathNode != null)
            {
                int num = mathNode.ChildCount;
                int rowCount = mathNode.RowCount;
                if (rowCount > 1)
                {
                    num = rowCount;
                }

                MatrixNodeInfo matrixNodeInfo = mathNode.NodeInfo as MatrixNodeInfo;
                if (matrixNodeInfo != null)
                {
                    num = matrixNodeInfo.ActualSize.Rows;
                }

                if (row >= 0 && row < num)
                {
                    int childIndex = row;
                    if (rowCount > 1)
                    {
                        childIndex = mathNode.GetFirstChildIndexOfFollowingRow(row, direction);
                    }
                    else if (matrixNodeInfo != null)
                    {
                        childIndex = MatrixHelper.IndexOf(row, column, matrixNodeInfo.ActualSize.Columns);
                    }

                    if (childIndex != -1)
                    {
                        MathNode mathNode2 = mathNode[childIndex];
                        if (mathNode2.IsInherentChildOfParent)
                        {
                            mathNode2 = mathNode2[direction == Direction.Down ? 0 : mathNode2.ChildCount - 1];
                        }

                        b(bq.c(Direction.Left, mathNode2).f());
                        a(a_, direction);
                        break;
                    }
                }

                NavigatorState a_2 = mathNode.RestrictFromNavigation ? new NavigatorState(mathNode) : bq.c(Direction.Left, mathNode).f();
                mathNode = a(a_2, direction, ref row, ref column);
            }
        }
    }

    [MirrorVerified("Release IL")]
    public override void q(Direction direction)
    {
        bp navigator = new bp(ag());
        NavigatorState a_ = navigator.a(direction);
        if (a_.Equals(NavigatorState.Empty))
        {
            return;
        }

        b(a_);
    }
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
    [MirrorVerified("Release IL")]
    private new static void a(NavigatorState state)
    {
        MathNode current = state.Current;
        if (!current.IsPlaceholder)
        {
            throw new ArgumentException("The current node should be a placeholder");
        }

        MathNode parent = current.Parent.Parent;
        if (parent.DescriptorName != "APPLY")
        {
            return;
        }

        MathNode functionName = parent[0];
        if (functionName.NodeInfo is not IdentifierNodeInfo identifierNodeInfo || !identifierNodeInfo.HasNoLabel)
        {
            return;
        }

        if (DefaultDescriptorTable.Default.FunctionOperatorsList.Any((FunctionOperatorDescriptor functionOperatorDescriptor) => functionOperatorDescriptor.Name == functionName.NodeInfoValueAsString))
        {
            identifierNodeInfo.IdLabel = IdLabels.Keyword;
        }
    }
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
    [MirrorVerified("Release IL")]
    private new void a(int caretPosition)
    {
        if (caretPosition < 0 || caretPosition > ag().Current.NodeInfoValueLength)
        {
            return;
        }

        TextRange value = ag().ValueRange.Value;
        int startPosition = value.SelectionEnd == value.CaretPosition ? value.SelectionStart : value.SelectionEnd;
        TextRange selection = new TextRange(startPosition, caretPosition);
        b(ag().ChangeValueRange(selection));
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: MATRIX guard compares references with ceq; Roslyn emits bne.un")]
    public override void al(MathNode node, Direction nodeSide, Direction caretSide) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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

    [MirrorVerified("Release IL")]
    private new void a(Delegate1<NavigatorState> callback)
    {
        callback(ag());
        if (aa().r())
        {
            h();
            c();
        }
    }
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
    [MirrorVerified("Release IL")]
    protected override Direction ar(NavigatorState state)
    {
        Direction result = Direction.Indeterminate;
        if (state.Current.CarriesValue)
        {
            if (state.SelectionStart == 0 || state.CaretSide == Direction.Left)
            {
                if (!(state.Current.Parent == null || !(state.Current.Parent.DescriptorName == "SCALE") || state.Current.IndexInParent != 1 || state.Current.Parent[0].IsPlaceholder))
                {
                    result = Direction.Left;
                }
                else
                {
                    result = Direction.Right;
                }
            }
            else
            {
                result = Direction.Left;
            }
        }
        else if (state.CaretSide != Direction.Indeterminate)
        {
            result = DirectionOps.Opposite(state.CaretSide);
        }
        else if (state.NodeSide != Direction.Indeterminate)
        {
            result = DirectionOps.Opposite(state.NodeSide);
        }
        else if (state.Current.IsPlaceholder)
        {
            if (!(state.Current.Parent == null || !(state.Current.Parent.DescriptorName == "SCALE") || state.Current.IndexInParent != 1 || state.Current.Parent[0].IsPlaceholder))
            {
                result = Direction.Left;
            }
            else
            {
                result = Direction.Right;
            }
        }

        return result;
    }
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

        [MirrorVerified("Release IL")]
        [global::Quire.Mirror.MirrorName("a")]
        public MathNode a_;

        [MirrorVerified("Release IL")]
        public MathNode b;

        [MirrorVerified("Release IL")]
        public MathNode c;

        [MirrorVerified("Release IL")]
        public l d;

        [MirrorVerified("Release IL")]
        public Direction e;

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("unfinished: lambda calls aa() with callvirt; Mathcad uses call")]
        internal void a(NavigatorState state) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

}
