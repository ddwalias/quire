using System;

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Quire.Controls.Core;
using Quire.Core;
using Quire.EquationEditor;
using Quire.EquationEditor.Equation;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Scoping;
using Quire.Matrices;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class n
{
    private new void a(MathNode node)
    {
        MathNode matrix;
        if (node.DescriptorName == "MATRIX")
        {
            matrix = a3().a(1, 1);
        }
        else
        {
            matrix = a3().a(new TableSize(1, 1), 0, new TableCoordinate(0, 0), new TableSize(1, 1), false, false, node.NodeInfo);
        }
        NavigatorState state = new NavigatorState(matrix[0]);
        MathNode.Utilities.ReplaceNode(node, matrix);
        b(state);
        a(state);
        base.a_.HookupMatrixFormatChanged(matrix);
    }

    public override bool u(string text)
    {
        if (ab().AreMatrixCellsInTypeover())
        {
            if (base.a_.CurrentOperatorMayBeReplaced)
            {
                base.a_.PrevStepForMultiKeyOpFailed = true;
            }
            return false;
        }

        if (!base.a_.IsReplacingPreviouseOperator && base.a_.CurrentOperatorMayBeReplaced)
        {
            base.a_.ReplaceDirectionForMultiKeyOp = ar(NavigatorState.Empty);
        }

        NavigatorState state = al().a(ab(), text);
        if (NavigatorState.Empty.Equals(state))
        {
            if (base.a_.CurrentOperatorMayBeReplaced)
            {
                base.a_.PrevStepForMultiKeyOpFailed = true;
            }
            return false;
        }

        b(state);
        a(state);
        base.a(state);
        if (text == "MATRIX" || (text == "OVERLOADED_BRACKET" && state.Current.Parent.DescriptorName == "MATRIX"))
        {
            base.a_.HookupMatrixFormatChanged(state.Current.Parent);
        }
        return true;
    }

    public override bool v(DelegateFunction0<MathNode> factory)
    {
        if (ab().AreMatrixCellsInTypeover())
        {
            return false;
        }

        NavigatorState state = al().a(ab(), factory);
        if (NavigatorState.Empty.Equals(state))
        {
            return false;
        }

        b(state);
        a(state);
        if (factory().DescriptorName == "MATRIX")
        {
            base.a_.HookupMatrixFormatChanged(state.Current.Parent);
        }
        return true;
    }

    private new NavigatorState a()
    {
        NavigatorState result;
        if (base.a_.EvaluationRoot != null && base.a_.EvaluationRoot.DescriptorName == "EVALUATION")
        {
            result = bq.c(Direction.Left, base.a_.EvaluationRoot[1]).f();
        }
        else
        {
            result = bq.c(Direction.Right, base.a_.EquationRoot).f();
        }
        return result;
    }

    protected override Direction ar(NavigatorState state)
    {
        Direction direction = Direction.Indeterminate;
        if (!ab().LeftNode.Equals(ab().RightNode) && global::Quire.Native.PtcEquationEditor.@as.a(ab().LeftNode.Descriptor.Fixity))
        {
            direction = Direction.Left;
        }
        else
        {
            direction = Direction.Right;
        }
        return direction;
    }

    public override void ad()
    {
        TypeoverState typeoverState = ab().Clone();
        bool isInNumericPartOfEvaluationResult = typeoverState.NavState.Current.IsInNumericPartOfEvaluationResult;
        IList<int> path = typeoverState.NavState.Current.PathFromEquationRoot();
        IList<int> leftPath = typeoverState.LeftNavigatorState.Current.PathFromEquationRoot();
        IList<int> rightPath = typeoverState.RightNavigatorState.Current.PathFromEquationRoot();
        base.ad();
        NavigatorState navigatorState;
        if (isInNumericPartOfEvaluationResult)
        {
            navigatorState = a();
        }
        else
        {
            navigatorState = typeoverState.NavState;
        }
        NavigatorState rightState = typeoverState.RightNavigatorState;
        NavigatorState leftState = typeoverState.LeftNavigatorState;
        if (NavigatorState.UpdateCurrentIfNeeded(path, ref navigatorState, base.a_.EquationRoot)
            && NavigatorState.UpdateCurrentIfNeeded(leftPath, ref leftState, base.a_.EquationRoot)
            && NavigatorState.UpdateCurrentIfNeeded(rightPath, ref rightState, base.a_.EquationRoot))
        {
            typeoverState = new TypeoverState(leftState, rightState, navigatorState, typeoverState.IncludePrimalChildren);
            a(typeoverState);
            i();
        }
        else
        {
            NavigatorState state = a();
            a(state);
        }
    }

    public override bool aa(FormattedString text, int index, IdLabels? labels)
    {
        a_ closure = new a_();
        closure.a__ = this;
        closure.b = text;
        closure.c = labels;
        closure.d = index;
        if (ab().AreMatrixCellsInTypeover())
        {
            return false;
        }

        NavigatorState state = al().a(ab(), new DelegateFunction0<MathNode>(closure.a));
        if (NavigatorState.Empty.Equals(state))
        {
            return false;
        }

        b(state);
        a(state);
        return true;
    }

    public override bool bh()
    {
        if (g() == null)
        {
            throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
        }

        MathNode matrix = ab().LeftNode.GetNearestAncestor("MATRIX");
        if (matrix == null)
        {
            return false;
        }

        int columns = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns;
        List<int> indices;
        int row = 0;
        if (ab().AreMatrixCellsInTypeover())
        {
            MathNode leftNode = ab().LeftNode;
            MathNode rightNode = ab().RightNode;
            matrix = MathNode.Utilities.FindCommonAncestor(leftNode, rightNode);
            int rows = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Rows;
            a(leftNode, rightNode, matrix, rows, columns, out int first, out int last);
            if ((decimal)first == -1m || (decimal)last == -1m)
            {
                return false;
            }

            DiscreteRect rectangle = MatrixHelper.RectFromCornerIndices(first, last, columns);
            indices = new List<int>(rectangle.Height + 1);
            for (int index = rectangle.Top; index <= rectangle.Bottom; index++)
            {
                indices.Add(index);
            }
        }
        else
        {
            MathNode cell = matrix[g().PathFromAncestor(matrix)[0]];
            int selectedRow = MatrixHelper.RowOf(cell.IndexInParent, columns);
            row = MatrixHelper.ColumnOf(cell.IndexInParent, columns);
            indices = new List<int>();
            indices.Add(selectedRow);
        }

        NavigatorState state = b(matrix, row, indices.ToArray());
        b(state);
        a(state);
        return true;
    }

    public override bool bi()
    {
        if (g() == null)
        {
            throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
        }

        MathNode matrix = ab().LeftNode.GetNearestAncestor("MATRIX");
        if (matrix == null)
        {
            return false;
        }

        int columns = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns;
        List<int> indices;
        int row = 0;
        if (ab().AreMatrixCellsInTypeover())
        {
            MathNode leftNode = ab().LeftNode;
            MathNode rightNode = ab().RightNode;
            matrix = MathNode.Utilities.FindCommonAncestor(leftNode, rightNode);
            int rows = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Rows;
            a(leftNode, rightNode, matrix, rows, columns, out int first, out int last);
            if ((decimal)first == -1m || (decimal)last == -1m)
            {
                return false;
            }

            DiscreteRect rectangle = MatrixHelper.RectFromCornerIndices(first, last, columns);
            indices = new List<int>(rectangle.Width + 1);
            for (int index = rectangle.Left; index <= rectangle.Right; index++)
            {
                indices.Add(index);
            }
        }
        else
        {
            MathNode cell = matrix[g().PathFromAncestor(matrix)[0]];
            row = MatrixHelper.RowOf(cell.IndexInParent, columns);
            int selectedColumn = MatrixHelper.ColumnOf(cell.IndexInParent, columns);
            indices = new List<int>();
            indices.Add(selectedColumn);
        }

        NavigatorState state = a(matrix, row, indices.ToArray());
        b(state);
        a(state);
        return true;
    }

    public override bool bj()
    {
        if (g() == null)
        {
            throw new InvalidOperationException("Logic Error: Current edit mode can't locate an edited MathNode");
        }

        MathNode matrix = ab().LeftNode.GetNearestAncestor("MATRIX");
        if (matrix == null)
        {
            return false;
        }

        List<int> indices;
        if (!ab().AreMatrixCellsInTypeover())
        {
            return base.bj();
        }

        MathNode leftNode = ab().LeftNode;
        MathNode rightNode = ab().RightNode;
        matrix = MathNode.Utilities.FindCommonAncestor(leftNode, rightNode);
        int columns = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns;
        int rows = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Rows;
        a(leftNode, rightNode, matrix, rows, columns, out int first, out int last);
        if ((decimal)first == -1m || (decimal)last == -1m)
        {
            return false;
        }

        DiscreteRect rectangle = MatrixHelper.RectFromCornerIndices(first, last, columns);
        indices = new List<int>(rectangle.Width * rectangle.Width);
        for (int row = rectangle.Top; row <= rectangle.Bottom; row++)
        {
            for (int column = rectangle.Left; column <= rectangle.Right; column++)
            {
                indices.Add(MatrixHelper.IndexOf(row, column, columns));
            }
        }

        a(matrix, indices.ToArray());
        NavigatorState state = new NavigatorState(matrix[indices[0]]);
        b(state);
        a(state);
        return true;
    }

    public override void a6()
    {
        if (!a5())
        {
            return;
        }

        MathNode leftNode = ab().LeftNode;
        MathNode rightNode = ab().RightNode;
        MathNode matrix = MathNode.Utilities.FindCommonAncestor(leftNode, rightNode);
        int columns = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns;
        int rows = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Rows;
        a(leftNode, rightNode, matrix, rows, columns, out int first, out int last);
        if ((decimal)first == -1m || (decimal)last == -1m)
        {
            return;
        }

        DiscreteRect rectangle = MatrixHelper.RectFromCornerIndices(first, last, columns);
        MathNode[] cells = new MathNode[(rectangle.Height + 1) * (rectangle.Width + 1)];
        int index = 0;
        for (int row = rectangle.Top; row <= rectangle.Bottom; row++)
        {
            for (int column = rectangle.Left; column <= rectangle.Right; column++)
            {
                cells[index++] = matrix[row * columns + column].Clone();
            }
        }

        MathNode selection = global::Quire.Native.PtcEquationEditor.r.a_.a(rectangle.Height + 1, rectangle.Width + 1, cells);
        WpfClipboard.Current.SetSExpression(selection.SExpression);
    }

    private new bool b()
    {
        MathNode leftNode = ab().LeftNode;
        MathNode rightNode = ab().RightNode;
        MathNode matrix = MathNode.Utilities.FindCommonAncestor(leftNode, rightNode);
        int rows = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Rows;
        int columns = ((MatrixNodeInfo)matrix.NodeInfo).FullSize.Columns;
        a(leftNode, rightNode, matrix, rows, columns, out int first, out int last);
        if ((decimal)first == -1m || (decimal)last == -1m)
        {
            return false;
        }

        DiscreteRect rectangle = MatrixHelper.RectFromCornerIndices(first, last, columns);
        bool fullWidth = rectangle.Left == 0;
        bool fullColumns = rectangle.Right == columns - 1;
        bool firstRow = rectangle.Top == 0;
        bool lastRow = rectangle.Bottom == rows - 1;
        if (fullWidth & fullColumns & firstRow & lastRow)
        {
            a(matrix);
        }
        else if (fullWidth & fullColumns)
        {
            List<int> selectedRows = new List<int>(rectangle.Height + 1);
            for (int row = rectangle.Top; row <= rectangle.Bottom; row++)
            {
                selectedRows.Add(row);
            }
            NavigatorState state = b(matrix, 0, selectedRows.ToArray());
            b(state);
            a(state);
        }
        else if (firstRow & lastRow)
        {
            List<int> selectedColumns = new List<int>(rectangle.Width + 1);
            for (int column = rectangle.Left; column <= rectangle.Right; column++)
            {
                selectedColumns.Add(column);
            }
            NavigatorState state = a(matrix, 0, selectedColumns.ToArray());
            b(state);
            a(state);
        }
        else
        {
            List<int> selectedCells = new List<int>(ab().MatrixCellsInTypeover);
            a(matrix, selectedCells.ToArray());
            int index = MatrixHelper.IndexOf(rectangle.Top, rectangle.Left, columns);
            NavigatorState state = new NavigatorState(matrix.Children[index]);
            b(state);
            a(state);
        }
        return true;
    }

    public override EquationEditModeEnum e() => EquationEditModeEnum.Typeover;

    public override NavigatorState f() => ab().NavState;

    public override string ba() => ab().SExpression;

    public override System.Collections.Generic.IList<MathNode> bb() => ab().TypeoverNodes;

    protected override MathNode g() => ab().LeftNode;

    public override bool a0() => false;

    public override void bc() => c();

    public new void c()
    {
        a(ab().NavState);
    }

    public override void k(Direction A_0) => c();

    public override void q(Direction A_0) => c();

    public override void am() => c();

    public override void an() => c();

    public override void ao() => c();

    public override void a9() => c();

    public override void ap() => c();

    public n(EquationModel model)
        : base(model)
    {
    }

    private void a(NavigatorState state)
    {
        c(state);
        a((TypeoverState)null);
        base.a1();
        av().t();
    }

    public override void a1()
    {
        if (ag().Equals(NavigatorState.Empty))
        {
            c(aa().q());
        }

        a((TypeoverState)null);
        base.a1();
    }

    public override void al(MathNode node, Direction first, Direction second)
    {
        if (!ab().AreMatrixCellsInTypeover())
        {
            c();
            return;
        }

        c();
        av().al(node, first, second);
    }

    public override bool j(Direction direction)
    {
        if (!ab().IsMatrixInTypeover() && ab().AreMatrixCellsInTypeover())
        {
            return b();
        }

        NavigatorState state = al().a(ab());
        if (state.Equals(NavigatorState.Empty))
        {
            return false;
        }

        b(state);
        a(state);
        return true;
    }

    [SkipLocalsInit]
    private void a(MathNode leftNode, MathNode rightNode, MathNode common, int rows, int columns, out int first, out int last)
    {
        first = leftNode.GetMatrixCellIndex(common);
        last = rightNode.GetMatrixCellIndex(common);
        // Mathcad compares the matrix cell index as a decimal; Release IL requires it.
        if ((decimal)first == -1m || (decimal)last == -1m)
        {
            if (leftNode.Equals(rightNode))
            {
                first = 0;
                last = rows * columns - 1;
            }
            else
            {
                DebugTools.FailAssertion(null, Array.Empty<object>());
            }
        }
    }

    public override bool w(MathNode node)
    {
        return false;
    }

    public override bool x(FormattedString text)
    {
        if (ab().AreMatrixCellsInTypeover())
        {
            return false;
        }

        NavigatorState state = al().a(ab(), text);
        if (NavigatorState.Empty.Equals(state))
        {
            return false;
        }

        b(state);
        a(state);
        return true;
    }

    public override bool bd()
    {
        if (p().Equals(NavigatorState.Empty))
        {
            return false;
        }

        if (!j(Direction.Right))
        {
            c();
        }

        return true;
    }

    public override bool be()
    {
        if (k().Equals(NavigatorState.Empty))
        {
            return false;
        }

        if (!j(Direction.Right))
        {
            c();
        }

        return true;
    }

    public override void r(Direction direction)
    {
        c();
    }

    public override void s()
    {
    }

    public override void ae()
    {
        c();
    }

    public override void af()
    {
        c();
    }

    public override void ag(MathNode node, Direction direction)
    {
        a1();
        av().ag(node, direction);
    }

    public override void t()
    {
        if (av() != this)
        {
            throw new InvalidOperationException("Logic Error: Model is not in TypeoverMode and we're notifying that we are in a new TypeoverState");
        }

        base.a();
    }

    public override bool bf(Direction direction, bool flag)
    {
        c();
        return false;
    }

    public override bool bg(Direction direction)
    {
        c();
        return false;
    }

    public override bool @as(IdLabels labels)
    {
        return false;
    }

    public override bool at()
    {
        return false;
    }

    public override bool a5()
    {
        return ab().AreMatrixCellsInTypeover();
    }

    public override bool a7()
    {
        if (a5())
        {
            a6();
            return j(Direction.Left);
        }

        return false;
    }

    protected override bool av(out MathNode node)
    {
        node = null;
        return false;
    }

    partial class a_
    {
        [MirrorVerified("Release IL")]
        public a_() { }

        [MirrorName("a")]
        public n a__;

        public FormattedString b;

        public IdLabels? c;

        public int d;

        internal MathNode a() => a__.a3().a(b, c, d);
    }
}
