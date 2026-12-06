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
    [MirrorVerified("Release IL")]
    public l(global::Quire.EquationEditor.Equation.EquationModel model, global::Quire.Native.PtcEquationEditor.f helper) : base(model)
    {
        b__ = helper ?? global::Quire.Native.PtcEquationEditor.f.a_;
    }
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
    [MirrorVerified("Release IL")]
    private bool a(string text, Fixity? fixity)
    {
        a_ closure = new a_();
        closure.a__ = this;
        closure.b = text;
        return a(new DelegateFunction0<MathNode>(closure.a), fixity);
    }
    [MirrorVerified("Release IL")]
    public override bool u(string text) => a(text, null);
    [MirrorVerified("Release IL")]
    public override bool v(DelegateFunction0<MathNode> mathNodeFactory) => a(mathNodeFactory, null);
    [MirrorVerified("Release IL")]
    public override bool w(MathNode mathNode)
    {
        Direction direction = ag().WhatSideOfTheNodeIsTheCaret();
        if (direction == Direction.Indeterminate)
        {
            if (!ag().Current.IsPlaceholder)
            {
                return false;
            }

            direction = Direction.Left;
        }

        NavigatorState a_ = al().a(direction, ag().Current, mathNode);
        if (a_.Equals(NavigatorState.Empty))
        {
            return false;
        }

        base.b(a_);
        b(a_);
        base.a(a_);
        return true;
    }
    [MirrorVerified("Release IL")]
    public virtual bool a(DelegateFunction0<MathNode> mathNodeFactory, Fixity? fixity)
    {
        NavigatorState a_;
        MathNode mathNode = mathNodeFactory();
        bool isDefinition = mathNode.DescriptorName == "DEFINITION" || mathNode.DescriptorName == "GLOBAL_DEFINITION";
        bool isInSameFamily = ag().Current.IsInSameFamily(mathNode);
        NavigatorState navigatorState = ag();
        if (isDefinition && a())
        {
            navigatorState = bq.c(Direction.Right, base.a_.EquationRoot).f();
        }

        if (navigatorState.Current.NoLogicOnlyVisual)
        {
            navigatorState = new NavigatorState(navigatorState.Current.Parent);
        }

        if (!base.a_.IsReplacingPreviouseOperator && base.a_.CurrentOperatorMayBeReplaced)
        {
            base.a_.ReplaceDirectionForMultiKeyOp = ar(navigatorState);
        }

        string equationSExpression = base.a_.EquationSExpression;
        if (base.a_.IsReplacingPreviouseOperator && !base.a_.PrevStepForMultiKeyOpFailed)
        {
            if (base.a_.ReplaceDirectionForMultiKeyOp == Direction.Indeterminate)
            {
                a_ = al().a(false, navigatorState.Current, mathNodeFactory);
            }
            else
            {
                MathNode replacedNode = new bq(navigatorState).a(base.a_.ReplaceDirectionForMultiKeyOp);
                al().a(false, replacedNode, mathNodeFactory);
                a_ = navigatorState;
            }
        }
        else if (navigatorState.Current.DistinctNodeEdges && navigatorState.CaretPosition.HasValue)
        {
            a_ = NavigatorState.Empty;
        }
        else if (navigatorState.Current.CarriesValue && navigatorState.Current.HasCaretPositions && !navigatorState.Current.DistinctNodeEdges)
        {
            int selectionStart = navigatorState.SelectionStart ?? (-1);
            int selectionEnd = navigatorState.SelectionEnd ?? (-1);
            a_ = al().a(navigatorState.Current, selectionStart, selectionEnd, mathNodeFactory, fixity);
            if (!a_.Equals(NavigatorState.Empty) && mathNode.DescriptorName == "GROUPING" && a_.Current.IsPlaceholder)
            {
                a(a_);
            }
        }
        else
        {
            if (((navigatorState.WhatSideOfTheNodeIsTheCaret() == Direction.Indeterminate) & isInSameFamily) && !mathNode.IsPairNary)
            {
                return false;
            }

            if (navigatorState.WhatSideOfTheNodeIsTheCaret() == Direction.Indeterminate && (navigatorState.NodeSide == Direction.Indeterminate || (ag().Current.Fixity == Fixity.Special && ag().NodeSide != Direction.Indeterminate)))
            {
                bool parenthesizeOperands = false;
                if (base.a_.Settings != null)
                {
                    parenthesizeOperands = base.a_.Settings.ParenthesizeOperands;
                }

                a_ = al().a(parenthesizeOperands, navigatorState.Current, ag(), mathNodeFactory);
                if (!a_.Equals(NavigatorState.Empty) && a_.Current.RestrictFromNavigation)
                {
                    a_ = bq.c(Direction.Left, a_.Current[1]).f();
                }
            }
            else if (navigatorState.Current.Family != OperatorFamily.Paren && navigatorState.Current.Fixity == Fixity.Outfix && mathNode.Fixity == Fixity.Outfix && navigatorState.Current.Descriptor.IsNary == mathNode.Descriptor.IsNary)
            {
                a_ = al().a(false, navigatorState.Current, mathNodeFactory);
                a_ = new NavigatorState(a_.Current, a_.CaretSide, navigatorState.NodeSide, a_.EnterSide);
            }
            else
            {
                Direction direction = navigatorState.WhatSideOfTheNodeIsTheCaret();
                MathNode current = navigatorState.Current;
                if (current.DescriptorName == "ScriptableControl")
                {
                    direction = Direction.Left;
                    new bq(navigatorState).b(navigatorState.NodeSide);
                }
                else if (direction == Direction.Indeterminate)
                {
                    NavigatorState navigatorState2 = new bq(navigatorState).b(navigatorState.NodeSide);
                    current = navigatorState2.Current;
                    direction = navigatorState2.WhatSideOfTheNodeIsTheCaret();
                    if (direction == Direction.Indeterminate)
                    {
                        direction = DirectionOps.Opposite(navigatorState.NodeSide);
                    }
                }

                a_ = al().b(direction, current, mathNodeFactory, fixity);
            }
        }

        if (a_.Equals(NavigatorState.Empty))
        {
            if (base.a_.CurrentOperatorMayBeReplaced)
            {
                base.a_.PrevStepForMultiKeyOpFailed = true;
            }

            return false;
        }

        base.b(a_);
        b(a_);
        base.a(a_);
        if (base.a_.EquationSExpression.Equals(equationSExpression))
        {
            return false;
        }

        if (mathNode.DescriptorName == "MATRIX" || mathNode.DescriptorName == "ScriptableControl1")
        {
            base.a_.HookupMatrixFormatChanged(a_.Current.Parent);
        }

        return true;
    }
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
    [MirrorVerified("Release IL")]
    private new bool a()
    {
        bool result = false;
        MathNode current = ag().Current;
        MathNode parent = current.ContainerRoot.Parent;
        if (current.CarriesValue && current.HasCaretPositions && ag().CaretPosition == current.NodeInfoValueLength && current == bq.c(Direction.Right, current.ContainerRoot).e() && ((parent.IsInfix && current.ContainerRoot.IndexInParent == 1) || parent.Fixity == Fixity.Outfix))
        {
            bq navigator = new bq(ag());
            while (navigator.d(Direction.Right))
            {
                NavigatorState navigatorState = navigator.b(Direction.Right);
                current = navigatorState.Current;
                parent = current.ContainerRoot.Parent;
                if (navigatorState.NodeSide != Direction.Right && (navigatorState.CaretSide != Direction.Right || current != bq.c(Direction.Right, current.ContainerRoot).e() || (!current.ContainerRoot.IsEquationRoot && (!parent.IsInfix || current.ContainerRoot.IndexInParent != 1) && parent.Fixity != Fixity.Outfix)))
                {
                    break;
                }
            }

            if (!navigator.d(Direction.Right))
            {
                result = true;
            }
        }

        return result;
    }
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: LIMIT_SIDE section and shared return order; Roslyn places the return-false block before the LIMIT body")]
    public override bool x(FormattedString input) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("unfinished: ComboBox case stores Empty before reading Current; Roslyn cannot spill Current first")]
    public override bool y(InputControlTypes inputControlType) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    [MirrorVerified("Release IL")]
    public override bool z(string text)
    {
        e_ closure = new e_();
        closure.a__ = this;
        closure.b = text;
        NavigatorState empty = NavigatorState.Empty;
        if (!ag().Current.CarriesValue || (ag().Current.ExplicitValue && !ag().CaretPosition.HasValue))
        {
            Direction direction = ag().WhatSideOfTheNodeIsTheCaret() != Direction.Right ? Direction.Left : Direction.Right;
            empty = al().a(direction, ag().Current, new DelegateFunction0<MathNode>(closure.a));
        }
        else if (ag().Current.ExplicitValue)
        {
            empty = al().b(ag().Current, ag().CaretPosition.Value, closure.b);
        }
        else
        {
            f_ nodeTextClosure = new f_();
            nodeTextClosure.b = closure;
            if (ag().Current.NodeInfo is IdentifierNodeInfo identifierNodeInfo)
            {
                if (!identifierNodeInfo.Value.IsSimpleString)
                {
                    return false;
                }

                nodeTextClosure.a_ = identifierNodeInfo.Value.Text;
            }
            else
            {
                StringValueNodeInfo stringValueNodeInfo = (StringValueNodeInfo)ag().Current.NodeInfo;
                nodeTextClosure.a_ = stringValueNodeInfo.Value;
            }

            int value = ag().CaretPosition.Value;
            empty = al().a(false, ag().Current, new DelegateFunction0<MathNode>(nodeTextClosure.a));
            if (!empty.Equals(NavigatorState.Empty))
            {
                if (string.IsNullOrEmpty(nodeTextClosure.b.b) && !string.IsNullOrEmpty(nodeTextClosure.a_) && value == nodeTextClosure.a_.Length)
                {
                    empty = new NavigatorState(empty.Current, Direction.Right);
                }
                else
                {
                    empty = empty.ChangeValueRange(value);
                }
                if (!string.IsNullOrEmpty(nodeTextClosure.b.b))
                {
                    NavigatorState navigatorState = al().a(empty.Current, value, nodeTextClosure.b.b);
                    if (!navigatorState.Equals(NavigatorState.Empty))
                    {
                        empty = navigatorState;
                    }
                }
            }
        }

        if (empty.Equals(NavigatorState.Empty))
        {
            return false;
        }

        base.b(empty);
        b(empty);
        return true;
    }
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
    [MirrorVerified("Release IL")]
    public new bool a(FormattedString text, int caretPosition, IdLabels? labels, string[] names)
    {
        MathNode[] nodes = new MathNode[names.Length];
        names.Length.Times((int index) =>
        {
            nodes[index] = global::Quire.Native.PtcEquationEditor.r.a_.a(names[index]);
        });
        return a(() => a3().a(global::Quire.Native.PtcEquationEditor.r.a_.a(text), labels, nodes), Fixity.None);
    }
    [MirrorVerified("Release IL")]
    public override bool ab(MathNode child)
    {
        MathNode current = f().Current;
        bool isRootPlaceholder = false;
        MathNode target;
        MathNode nearestAncestor = current.GetNearestAncestor("SYMBOLIC_KEYWORD_STACK");
        if (nearestAncestor != null)
        {
            if (current.IsPlaceholder)
            {
                target = current;
            }
            else
            {
                NavigatorState navigatorState = c(Direction.Indeterminate);
                if (navigatorState.Equals(NavigatorState.Empty))
                {
                    return false;
                }

                target = navigatorState.Current;
            }
        }
        else
        {
            MathNode evaluation = current.DescriptorName == "SYMBOLIC_EVALUATION" ? current : null;
            if (evaluation == null)
            {
                evaluation = current.GetNearestAncestor("SYMBOLIC_EVALUATION");
                while (evaluation != null && current.GetBranchIndexInAncestor(evaluation) != 0)
                {
                    evaluation = evaluation.GetNearestAncestor("SYMBOLIC_EVALUATION");
                }
            }

            MathNode definition = current.DescriptorName == "DEFINITION" || current.DescriptorName == "GLOBAL_DEFINITION" ? current : current.GetNearestAncestor("DEFINITION") ?? current.GetNearestAncestor("GLOBAL_DEFINITION");
            if (definition != null && (current == definition || current.GetBranchIndexInAncestor(definition) == 0))
            {
                evaluation = MathNode.Utilities.GetEvaluationNodes(base.a_.EquationRoot).EmptyIfNull().FirstOrDefault();
            }

            if (evaluation != null && evaluation.DescriptorName != "SYMBOLIC_EVALUATION")
            {
                evaluation = null;
            }

            if (evaluation != null)
            {
                nearestAncestor = evaluation[1];
                if (nearestAncestor.ChildCount == 1 && nearestAncestor[0].IsPlaceholder)
                {
                    target = nearestAncestor[0];
                }
                else
                {
                    nearestAncestor.InsertChildren(0, a3().c());
                    target = nearestAncestor[0];
                }
            }
            else
            {
                isRootPlaceholder = current.IsPlaceholder && current.IsEquationRoot;
                NavigatorState navigatorState2 = k();
                if (navigatorState2.Equals(NavigatorState.Empty))
                {
                    return false;
                }

                evaluation = navigatorState2.Current.GetNearestAncestor("SYMBOLIC_EVALUATION");
                target = evaluation[1][0];
            }
        }

        NavigatorState result = al().a(Direction.Left, target, child);
        if (result.Equals(NavigatorState.Empty))
        {
            return false;
        }

        if (isRootPlaceholder)
        {
            result = new NavigatorState(result.Current.EquationRootNode[0]);
        }

        base.b(result);
        b(result);
        base.a(result);
        return true;
    }
    [global::Quire.Mirror.MirrorStub]
    [MirrorVerified("Release IL")]
    public override bool ac(MathNode mathNode) => ab(mathNode);

    [MirrorVerified("Release IL")]
    public override void ad()
    {
        NavigatorState navigatorState = ag();
        int index = 1;
        MathNode nearestAncestor = navigatorState.Current.GetNearestAncestor("RSCALE");
        if (nearestAncestor != null && navigatorState.Current.PathFromAncestor(nearestAncestor)[0] == 0)
        {
            index = 0;
        }

        base.ad();
        if (navigatorState.Current.EquationRootNode == base.a_.EquationRoot)
        {
            c(navigatorState);
            return;
        }

        if (base.a_.EvaluationRoot == null || base.a_.EvaluationRoot.DescriptorName != "EVALUATION")
        {
            throw new InvalidOperationException("Logic Error: root should be an Evaluation node");
        }

        MathNode current = navigatorState.Current;
        MathNode equationRootNode = current.EquationRootNode;
        MathNode mathNode = base.a_.EvaluationRoot[1][index];
        if (equationRootNode.DescriptorName == "MATRIX" && mathNode.DescriptorName == "MATRIX")
        {
            if (current.IsEquationRoot)
            {
                b(navigatorState.ChangeCurrent(mathNode));
                return;
            }

            MathNode mathNode2 = equationRootNode;
            MathNode mathNode3 = mathNode;
            IList<int> path;
            bool flag = true;
            do
            {
                MatrixNodeInfo matrixNodeInfo = mathNode2.NodeInfo as MatrixNodeInfo;
                int matrixCellIndex = current.GetMatrixCellIndex(mathNode2);
                int row = matrixCellIndex / matrixNodeInfo.ViewportSize.Columns + matrixNodeInfo.ViewportOffset.Row;
                int column = matrixCellIndex % matrixNodeInfo.ViewportSize.Columns + matrixNodeInfo.ViewportOffset.Column;
                path = current.PathFromAncestor(mathNode2[matrixCellIndex]);
                mathNode2 = mathNode2[matrixCellIndex];
                if (!(mathNode3.NodeInfo is MatrixNodeInfo matrixNodeInfo2))
                {
                    flag = false;
                    break;
                }

                int clampedRow = row - matrixNodeInfo2.ViewportOffset.Row;
                if (clampedRow >= matrixNodeInfo2.ViewportSize.Rows - 1)
                {
                    clampedRow = matrixNodeInfo2.ViewportSize.Rows - 1;
                }

                if (clampedRow < 0)
                {
                    clampedRow = 0;
                }

                int clampedColumn = column - matrixNodeInfo2.ViewportOffset.Column;
                if (clampedColumn >= matrixNodeInfo2.ViewportSize.Columns - 1)
                {
                    clampedColumn = matrixNodeInfo2.ViewportSize.Columns - 1;
                }

                if (clampedColumn < 0)
                {
                    clampedColumn = 0;
                }

                mathNode3 = mathNode3[clampedRow * matrixNodeInfo2.ViewportSize.Columns + clampedColumn];
                if (clampedRow + matrixNodeInfo2.ViewportOffset.Row != row || clampedColumn + matrixNodeInfo2.ViewportOffset.Column != column)
                {
                    flag = false;
                    break;
                }
            }
            while (mathNode2.DescriptorName == "MATRIX" && current != mathNode2);
            if (current.DescriptorName == "MATRIX")
            {
                b(navigatorState.ChangeCurrent(mathNode3));
            }
            else if (flag && mathNode2.SExpression == mathNode3.SExpression)
            {
                b(navigatorState.ChangeCurrent(mathNode3.NodeFromPath(path)));
            }
            else
            {
                b(bq.c(Direction.Left, mathNode3).f());
            }
        }
        else
        {
            b(bq.c(Direction.Right, mathNode).f());
        }
    }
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
    [MirrorVerified("Release IL")]
    public override void ap()
    {
        a(aa().e);
    }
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
