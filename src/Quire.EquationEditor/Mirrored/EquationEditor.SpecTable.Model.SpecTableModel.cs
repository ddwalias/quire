#nullable disable
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Quire.Calculation.Core;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.Mirror;
using Quire.PersistentDataObjects;
using Quire.Undo;

namespace Quire.EquationEditor.SpecTable.Model;

public partial class SpecTableModel
{
    [MirrorName("a")]
    internal const int a__ = 3;

    [MirrorName("b")]
    private readonly List<ISpecTableColumn> b__ = new();

    [MirrorName("c")]
    private readonly Dictionary<ISpecTableColumn, SpecTableCalculatableWrapper> c__ = new();

    public event global::Quire.Delegate1<IEquationModel> CellAdded;

    public event global::Quire.Delegate0 TableChanged;

    public event global::Quire.Delegate1<ISpecTableColumn> ColumnAdded;

    public event global::Quire.Delegate1<ISpecTableColumn> ColumnRemoved;

    public event global::Quire.Delegate0 RequestRemove;

    public event global::System.Action RequestClearSelection;

    public event global::System.Action<int, int> RequestAddSelection;

    public event global::System.Action RequestUpdateCellsVisibility;

    public event global::System.Action<bool> RestrictedReadonlyChanged;

    private bool m;

    private static readonly string n;

    private bool o;

    public global::System.Collections.Generic.List<ISpecTableColumn> Columns => b__;

    public int ColumnCount => b__.Count;

    internal int e()
    {
        if (b__.Count != 0)
        {
            return b__[0].DataCellCount;
        }

        return 1;
    }

    internal int d() => b__[0].CellCount;

    public string SExpression
    {
        // The Mathcad getter emits initlocals False for its cached method-group delegate.
        [global::System.Runtime.CompilerServices.SkipLocalsInit]
        get => "(@TABLE " + string.Join(
            " ",
            Columns.Select(k_.a ?? (k_.a = new global::System.Func<ISpecTableColumn, string>(SpecTableColumn.GetSExpression)))) + ")";
    }

    public bool IsRestrictedReadOnly => m;

    public bool IsEmpty => b__.All(l_.g ??= l_.a_.a);

    public bool InCustomInitialization
    {
        get
        {
            DebugTools.DevAssert(Columns == null || Columns.All(a), null);
            return o;
        }
        set
        {
            m_ closure = new();
            closure.a_ = value;
            if (o == closure.a_)
            {
                return;
            }

            o = closure.a_;
            if (Columns != null)
            {
                Columns.Each(closure.a);
            }
        }
    }

    static SpecTableModel()
    {
        n = "@PLACEHOLDER";
        DebugTools.DevAssert(
            n == global::Quire.EquationEditor.Tree.DefaultDescriptorTable.Default["PLACEHOLDER"].OperatorSExpName,
            null);
    }

    public bool IsExtraDataCellOrEmptyScale(IEquationModel cell)
    {
        if (cell == null)
        {
            return false;
        }

        if (!cell.EquationRoot.IsPlaceholder)
        {
            return false;
        }

        if (cell.Root.DescriptorName == "SPEC_TABLE_HEADER")
        {
            return false;
        }

        if (cell.Root.DescriptorName == "SPEC_TABLE_SCALING_CELL")
        {
            return true;
        }

        foreach (ISpecTableColumn column in b__)
        {
            for (int dataCellIndex = column.DataCellCount - 1; dataCellIndex > 0; dataCellIndex--)
            {
                IEquationModel dataCell = column.GetDataCell(dataCellIndex);
                if (!dataCell.EquationRoot.IsPlaceholder)
                {
                    break;
                }

                if (dataCell == cell)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public void RemoveEmptyColumns()
    {
        for (int columnIndex = ColumnCount - 1; columnIndex >= 0; columnIndex--)
        {
            if (GetColumn(columnIndex).IsEmpty)
            {
                h(0, columnIndex);
            }
        }
    }

    public bool IsRowEmpty(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= e() + 2)
        {
            return true;
        }

        foreach (ISpecTableColumn column in b__)
        {
            if (!column.GetCell(rowIndex).EquationRoot.IsPlaceholder)
            {
                return false;
            }
        }

        return true;
    }

    public bool IsColumnEmpty(int colIndex)
    {
        if (colIndex < 0 || colIndex >= ColumnCount)
        {
            return true;
        }

        return b__[colIndex].IsEmpty;
    }

    public ISpecTableColumn GetColumn(int i) => b__[i];

    public void AddColumnAtEnd()
    {
        if (ColumnCount == 0)
        {
            AddColumn(Direction.Right, 0, 0);
        }
        else
        {
            AddColumn(Direction.Right, e() - 1, ColumnCount - 1);
        }
    }

    public void AddRowAtEnd()
    {
        if (ColumnCount <= 0)
        {
            return;
        }

        a(Direction.Down, d() - 1, ColumnCount - 1, 0);
    }

    public void AddColumn(Direction direction, int activeRow, int activeColumn)
        => CommandBuffer.Execute(new b_(this, direction, activeRow, activeColumn));

    public void AddColumn(global::Quire.EquationEditor.IEquationModel cell, Direction direction)
    {
        if (cell.Mode == global::Quire.EquationEditor.EquationEditModeEnum.Typeover)
        {
            cell.CancelTypeover();
            return;
        }

        if (direction == Direction.Indeterminate)
        {
            if (cell.AtLeftEdge())
            {
                direction = Direction.Left;
            }
            else if (cell.AtRightEdge())
            {
                direction = Direction.Right;
            }
        }

        global::Quire.Discrete2DCoordinate coordinate = b(cell);
        AddColumn(direction, coordinate.First, coordinate.Second);
    }

    public void AddRow(global::Quire.EquationEditor.IEquationModel cell, Direction direction)
    {
        if (cell.Mode == global::Quire.EquationEditor.EquationEditModeEnum.Typeover)
        {
            cell.CancelTypeover();
            return;
        }

        if (direction == Direction.Indeterminate)
        {
            if (cell.AtLeftEdge())
            {
                direction = Direction.Up;
            }
            else if (cell.AtRightEdge())
            {
                direction = Direction.Down;
            }
        }

        global::Quire.Discrete2DCoordinate coordinate = b(cell);
        int rowIndex = coordinate.First;
        if (rowIndex >= 2)
        {
            a(direction, rowIndex, coordinate.Second, coordinate.Second);
        }
    }

    public ISpecTableMemento CreateMemento() => new SpecTableMemento(Columns);

    public SpecTableCalculatableWrapper GetColumnWrapper(ISpecTableColumn column)
    {
        c__.TryGetValue(column, out SpecTableCalculatableWrapper wrapper);
        return wrapper;
    }

    public global::System.Collections.Generic.IEnumerable<SpecTableCalculatableWrapper> GetWrappedColumns()
        => new n_(-2) { d_ = this };

    public void RemoveColumn(global::Quire.EquationEditor.IEquationModel cell)
    {
        global::Quire.Discrete2DCoordinate coordinate = b(cell);
        h(coordinate.First, coordinate.Second);
    }

    public void RemoveRow(global::Quire.EquationEditor.IEquationModel cell)
    {
        global::Quire.Discrete2DCoordinate coordinate = b(cell);
        i(coordinate.First, coordinate.Second);
    }

    public void HandleRemoveOrClearSelection(
        global::Quire.EquationEditor.IEquationModel equationModel,
        int cellIndexA,
        int cellIndexB,
        Direction direction)
    {
        global::Quire.DiscreteRect selection = global::Quire.Matrices.MatrixHelper.RectFromCornerIndices(
            cellIndexA,
            cellIndexB,
            ColumnCount);
        global::Quire.Discrete2DCoordinate coordinate = b(equationModel);

        if (selection.Top == 0 && selection.Bottom == d() - 1 && direction != Direction.Indeterminate)
        {
            if (ColumnCount != 1)
            {
                CommandBuffer.Execute(new i_(this, selection.Left, selection.Right, cellIndexA, cellIndexB, coordinate.First, direction == Direction.Left ? coordinate.Second - 1 : coordinate.Second));
            }
        }
        else if (selection.Left == 0
            && selection.Right == ColumnCount - 1
            && direction != Direction.Indeterminate)
        {
            if (e() > 1 && selection.Top > 1)
            {
                CommandBuffer.Execute(new j_(this, selection.Top, selection.Bottom, selection.Left, selection.Right, cellIndexA, cellIndexB, direction == Direction.Left ? coordinate.First - 1 : coordinate.First, coordinate.Second));
            }
        }
        else
        {
            CommandBuffer.Execute(new h_(this, selection.Top, selection.Bottom, selection.Left, selection.Right, cellIndexA, cellIndexB, equationModel));
        }
    }

    private void c(int requestedColumn, int cellRow)
    {
        int columnIndex = requestedColumn;
        if (columnIndex < 0)
        {
            columnIndex = 0;
        }

        if (columnIndex >= ColumnCount)
        {
            columnIndex = ColumnCount - 1;
        }

        IEquationModel equationModel = e(cellRow, columnIndex);
        f(equationModel);
        equationModel.MoveToRegionStart();
    }

    private void b(int columnIndex, int cellRow)
    {
        c(e(cellRow, columnIndex));
        this[columnIndex].RemoveDataCell(cellRow - 2);
    }

    private void a(int columnIndex, int cellRow)
    {
        int dataCellIndex = cellRow - 2;
        if (dataCellIndex < 0)
        {
            dataCellIndex = 0;
        }

        if (dataCellIndex >= e())
        {
            dataCellIndex = e() - 1;
        }

        IEquationModel dataCell = this[columnIndex].GetDataCell(dataCellIndex);
        f(dataCell);
        dataCell.MoveToRegionStart();
    }

    public void HandleOnDelete(global::Quire.EquationEditor.IEquationModel equationModel)
        => equationModel?.Delete(global::Quire.Direction.Right);

    public void HandleClearActiveCell(global::Quire.EquationEditor.IEquationModel equationModel)
        => equationModel?.ClearContent();

    public void HandleNavigateToLastCell()
    {
        global::Quire.Discrete2DCoordinate coordinate = default;
        coordinate.First = d() - 1;
        coordinate.Second = b__.Count - 1;
        a(coordinate, global::Quire.Direction.Right);
    }

    private void a(global::Quire.Direction direction)
    {
        if (IsEmpty)
        {
            RequestRemove.Invoke();
        }
    }

    internal void a(global::Quire.Direction direction, int activeRow, int activeColumn, int columnCount)
        => CommandBuffer.Execute(new c_(this, direction, activeRow, activeColumn, columnCount));

    private void i(int rowIndex, int activeColumn)
    {
        int dataRowIndex = rowIndex - 2;
        int dataCellCount = e();
        if (dataRowIndex < 0 || dataRowIndex >= dataCellCount)
        {
            return;
        }

        if (dataCellCount == 1)
        {
            if (IsRowEmpty(rowIndex))
            {
                return;
            }

            CommandBuffer.Execute(new f_(this, rowIndex, activeColumn));
            return;
        }

        CommandBuffer.Execute(new e_(this, rowIndex, activeColumn));
    }

    // Mathcad emits .initlocals False for this command dispatcher.
    [global::System.Runtime.CompilerServices.SkipLocalsInit]
    private void h(int rowIndex, int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= ColumnCount)
        {
            return;
        }

        if (rowIndex < 0 || rowIndex >= e() + 2)
        {
            rowIndex = 0;
        }

        if (ColumnCount == 1)
        {
            if (IsColumnEmpty(columnIndex))
            {
                return;
            }

            CommandBuffer.Execute(new g_(this, rowIndex, columnIndex));
            return;
        }

        CommandBuffer.Execute(new d_(this, rowIndex, columnIndex));
    }

    private void c()
    {
        for (int columnIndex = ColumnCount - 1; columnIndex >= 0; columnIndex--)
        {
            a(columnIndex);
        }
    }

    private void a(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= ColumnCount)
        {
            return;
        }

        foreach (IEquationModel equationModel in GetColumn(columnIndex))
        {
            c(equationModel);
        }

        ISpecTableColumn column = b__[columnIndex];
        b__.RemoveAt(columnIndex);
        b();
        b(column);
        e(column);
    }

    private void g(int rowIndex, int columnIndex) => f(rowIndex + 2, columnIndex);

    private void f(int rowIndex, int columnIndex) => f(b__[columnIndex].GetCell(rowIndex));

    private global::Quire.EquationEditor.IEquationModel a(
        global::Quire.Discrete2DCoordinate coordinate,
        global::Quire.Direction direction)
    {
        global::Quire.EquationEditor.IEquationModel equationModel = e(coordinate.First, coordinate.Second);
        if (equationModel == null)
        {
            return null;
        }

        equationModel.MoveToRegionExtreme(direction);
        f(equationModel);
        return equationModel;
    }

    private global::Quire.EquationEditor.IEquationModel e(int rowIndex, int columnIndex)
    {
        if (columnIndex >= b__.Count || columnIndex < 0)
        {
            return null;
        }

        return GetColumn(columnIndex).GetCell(rowIndex);
    }

    private global::Quire.Discrete2DCoordinate b(
        global::Quire.Discrete2DCoordinate coordinate,
        global::Quire.Direction direction)
    {
        global::Quire.Discrete2DCoordinate result = coordinate;
        switch (direction)
        {
            case global::Quire.Direction.Right:
                result.Second++;
                break;
            case global::Quire.Direction.Up:
                result.First--;
                break;
            case global::Quire.Direction.Left:
                result.Second--;
                break;
            case global::Quire.Direction.Down:
                result.First++;
                break;
        }

        if (result.Second < 0)
        {
            result.Second = b__.Count - 1;
            result.First--;
        }
        else if (result.Second >= b__.Count)
        {
            result.Second = 0;
            result.First++;
        }

        return result;
    }

    private global::Quire.EquationEditor.IEquationModel a(
        global::Quire.Direction direction,
        global::Quire.Discrete2DCoordinate coordinate)
    {
        global::Quire.Direction reverseDirection = global::Quire.Direction.Left;
        if (direction == global::Quire.Direction.Left)
        {
            reverseDirection = global::Quire.Direction.Right;
        }

        return a(b(coordinate, direction), reverseDirection);
    }

    private global::Quire.Discrete2DCoordinate b(global::Quire.EquationEditor.IEquationModel equationModel)
    {
        global::Quire.Discrete2DCoordinate coordinate = default;
        foreach (ISpecTableColumn column in b__)
        {
            coordinate.First = 0;
            foreach (global::Quire.EquationEditor.IEquationModel cell in column)
            {
                if (cell == equationModel)
                {
                    return coordinate;
                }

                coordinate.First++;
            }

            coordinate.Second++;
        }

        throw new global::System.ArgumentException("Cell not found", "cell");
    }

    public bool CanNavigationBetweenCells(
        global::Quire.EquationEditor.IEquationModel cell,
        global::Quire.Direction navigationDirection,
        bool isJumpNavigation)
    {
        if (cell == null)
        {
            return false;
        }

        if (!isJumpNavigation)
        {
            global::Quire.Discrete2DCoordinate coordinate = b(cell);
            global::Quire.Discrete2DCoordinate nextCoordinate = b(coordinate, navigationDirection);
            ISpecTableColumn firstColumn = GetColumn(0);
            if (nextCoordinate.Second < 0
                || nextCoordinate.Second >= b__.Count
                || nextCoordinate.First < 0
                || nextCoordinate.First >= firstColumn.CellCount)
            {
                return false;
            }

            return true;
        }

        return true;
    }

    public void HandleNavigationBetweenCells(
        global::Quire.EquationEditor.IEquationModel cell,
        global::Quire.Direction navigationDirection,
        bool isJumpNavigation)
    {
        global::Quire.Discrete2DCoordinate coordinate = b(cell);
        if (!isJumpNavigation)
        {
            a(navigationDirection, coordinate);
            return;
        }

        if ((navigationDirection == global::Quire.Direction.Right && coordinate.Second == b__.Count - 1)
            || (navigationDirection == global::Quire.Direction.Left && coordinate.Second == 0))
        {
            return;
        }

        a(navigationDirection, coordinate).MoveToRegionExtreme(navigationDirection);
    }

    public void HandleOnTraverseForward(global::Quire.EquationEditor.IEquationModel equationModel)
    {
        global::Quire.Discrete2DCoordinate coordinate = b(equationModel);
        if (!IsRestrictedReadOnly && coordinate.Second == b__.Count - 1 && coordinate.First == e() + 1)
        {
            AddRowAtEnd();
            coordinate.Second = 0;
            coordinate.First++;
            a(coordinate, global::Quire.Direction.Right);
        }
        else
        {
            a(global::Quire.Direction.Right, coordinate);
        }
    }

    public void HandleOnTraverseBackward(global::Quire.EquationEditor.IEquationModel equationModel)
    {
        global::Quire.Discrete2DCoordinate coordinate = b(equationModel);
        a(global::Quire.Direction.Left, coordinate).MoveToRegionStart();
    }

    public MathNode CreateMatrixFromTableCells(global::Quire.DiscreteRect selected)
    {
        MathNode[] cells = new MathNode[(selected.Height + 1) * (selected.Width + 1)];
        int cellIndex = 0;
        for (int rowIndex = selected.Top; rowIndex <= selected.Bottom; rowIndex++)
        {
            for (int columnIndex = selected.Left; columnIndex <= selected.Right; columnIndex++)
            {
                cells[cellIndex++] = e(rowIndex, columnIndex).Root.Children[0].Clone();
            }
        }

        return global::Quire.Native.PtcEquationEditor.r.a_.a(selected.Height + 1, selected.Width + 1, cells);
    }

    private CompoundCommand f()
    {
        CompoundCommand command = new();
        using (new CommandScope(command))
        {
            for (int rowIndex = d(); rowIndex > 2; rowIndex--)
            {
                if (IsRowEmpty(rowIndex))
                {
                    i(rowIndex, 0);
                }
            }
        }

        return command;
    }

    public static SpecTableModel DefinitionsListToSpecTableModel(List<MathNode> definitionsMathNodesList)
    {
        List<MathNode> definitions = definitionsMathNodesList.Where(l_.b_ ??= l_.a_.a).ToList();
        if (definitions.Count == 0)
        {
            return null;
        }

        return new SpecTableModel(definitions);
    }

    private SpecTableCalculatableWrapper g(ISpecTableColumn column)
    {
        b__.Add(column);
        return f(column);
    }

    private SpecTableCalculatableWrapper f(ISpecTableColumn column)
    {
        SpecTableCalculatableWrapper wrapper = new(column);
        c__[column] = wrapper;
        return wrapper;
    }

    private static bool a(IEnumerable<ISpecTableColumn> columns)
    {
        if (columns.IsNullOrEmpty())
        {
            return false;
        }

        foreach (ISpecTableColumn column in columns)
        {
            if (column == null)
            {
                return false;
            }

            if (column.Header.Root[0].DescriptorName != "IDENTIFIER")
            {
                return false;
            }
        }

        return true;
    }

    private void e(ISpecTableColumn column) => c__.Remove(column);

    private void d(ISpecTableColumn column)
    {
        if (ColumnAdded != null)
        {
            ColumnAdded(column);
        }

        b();
    }

    private void c(ISpecTableColumn column)
    {
        if (ColumnAdded != null)
        {
            ColumnAdded(column);
        }
    }

    private void e(IEquationModel equationModel)
    {
        d(equationModel);
        a(equationModel);
    }

    private void d(IEquationModel equationModel) => equationModel.RequestRemoveEquation += a;

    private void c(IEquationModel equationModel) => equationModel.RequestRemoveEquation -= a;

    private void a(IEquationModel equationModel)
    {
        if (CellAdded != null)
        {
            CellAdded(equationModel);
        }
    }

    private void b()
    {
        if (TableChanged != null)
        {
            TableChanged();
        }
    }

    private void b(ISpecTableColumn column)
    {
        if (ColumnRemoved != null)
        {
            ColumnRemoved(column);
        }
    }

    private void a()
    {
        if (RequestClearSelection != null)
        {
            RequestClearSelection();
        }
    }

    private void d(int firstCellIndex, int secondCellIndex)
    {
        if (RequestAddSelection != null)
        {
            RequestAddSelection(firstCellIndex, secondCellIndex);
        }
    }

    public void FireRequestUpdateCellsVisibility()
    {
        if (RequestUpdateCellsVisibility != null)
        {
            RequestUpdateCellsVisibility();
        }
    }

    public mathType[] GetColumnsRegionPersistentData()
    {
        IList<mathType> serializedColumns = new List<mathType>();
        foreach (ISpecTableColumn column in Columns)
        {
            mathType serializedColumn = new()
            {
                InnerXml = new XmlNode[] { column.EquationXmlNode },
                InnerXmlForXamlSerialization = new XmlNode[] { column.EquationXmlNode }
            };
            int resultRefId = ResultManager.Instance.CreateResultRefId(GetColumnWrapper(column));
            if (IResultManagerHelper.IsResultRefIdSpecified(resultRefId))
            {
                serializedColumn.resultRefSpecified = true;
                serializedColumn.resultRef = resultRefId;
            }

            serializedColumns.Add(serializedColumn);
        }

        return serializedColumns.ToArray();
    }

    public void SetColumnsRegionPersistentData(mathType[] columns)
    {
        c();
        foreach (mathType serializedColumn in columns)
        {
            ISpecTableColumn column = new SpecTableColumn(e, 0, InCustomInitialization)
            {
                EquationXmlNode = serializedColumn.InnerXml != null
                    ? serializedColumn.InnerXml[0]
                    : serializedColumn.InnerXmlForXamlSerialization[0]
            };
            column.SetRestrictedReadonly(IsRestrictedReadOnly);
            SpecTableCalculatableWrapper wrapper = g(column);
            if (serializedColumn.resultRefSpecified)
            {
                ResultManager.Instance.SetResultByRefId(serializedColumn.resultRef, wrapper);
            }

            d(column);
        }

        b();
    }

    public void RestoreMemento(SpecTableMemento modelMemento)
    {
        if (DebugTools.AssertNotNull(modelMemento, null).Failed)
        {
            return;
        }

        c();
        foreach (ISpecTableColumn column in modelMemento.RestoreData())
        {
            column.SetRestrictedReadonly(IsRestrictedReadOnly);
            g(column);
            d(column);
        }

        b();
    }

    public bool SubstituteAndCommitInputValue(
        string sExprId,
        string valueSExpr,
        string scalingSExpr,
        bool shouldMoveFocus = false)
    {
        if (valueSExpr.IsNullOrEmpty() || sExprId.IsNullOrEmpty())
        {
            return false;
        }

        return CommandBuffer.Execute(new a_(this, sExprId, valueSExpr, scalingSExpr, shouldMoveFocus));
    }

    public void Commit()
    {
        c__.Values.Each(l_.f ??= l_.a_.a);
    }

    [MirrorVerified("Release IL")]
    public SpecTableModel() : this(1, 1) { }

    [MirrorVerified("Release IL")]
    private static void f(IEquationModel equationModel) => equationModel.FireRequestFocus();

    [MirrorVerified("Release IL")]
    public void HandleNavigateToFirstCell() => a(Discrete2DCoordinate.Origin, Direction.Left);

    [MirrorVerified("Release IL")]
    public ISpecTableColumn this[int index] => GetColumn(index);

    public void HandleInputTagChanged(bool isInput) => a(isInput);

    private void a(bool isRestrictedReadonly)
    {
        if (m == isRestrictedReadonly)
        {
            return;
        }
        m = isRestrictedReadonly;
        foreach (ISpecTableColumn column in Columns)
        {
            column.SetRestrictedReadonly(m);
        }
        if (RestrictedReadonlyChanged != null)
        {
            RestrictedReadonlyChanged(m);
        }
    }

    partial class a_
    {
        public string Name => "CommitSpecTableColumnValue";

        internal a_(SpecTableModel model, string columnIdentifier, string valueExpression, string scalingExpression, bool shouldMoveFocus)
        {
            c = columnIdentifier;
            e = valueExpression;
            f = scalingExpression;
            g = shouldMoveFocus;
            d = model;
            a__ = null;

            List<ISpecTableColumn> columns = b();
            DebugTools.DevAssert(SpecTableModel.a((IEnumerable<ISpecTableColumn>)columns), null);
            b_ = a(columns);
        }

        private List<ISpecTableColumn> b()
            => d.Columns.Where(b).ToList();

        public bool Do()
        {
            List<ISpecTableColumn> columns = b();
            bool hadPartialFailure;
            bool success = a(columns, out hadPartialFailure);
            if (success)
            {
                a__ = d.f();
                foreach (ISpecTableColumn column in columns)
                {
                    d.GetColumnWrapper(column).Commit();
                }

                d.FireRequestUpdateCellsVisibility();
                if (g)
                {
                    d.HandleNavigateToFirstCell();
                }
            }
            else if (hadPartialFailure)
            {
                a();
            }

            return success;
        }

        public void Undo()
        {
            if (a__ != null)
            {
                a__.Undo();
            }

            a();
            d.FireRequestUpdateCellsVisibility();
        }

        [MirrorVerified("Release IL")]
        public void Redo() => Do();

        private static string[][] a(IList<ISpecTableColumn> columns)
        {
            string[][] expressions = new string[columns.Count][];
            for (int columnIndex = 0; columnIndex < columns.Count; columnIndex++)
            {
                ISpecTableColumn column = columns[columnIndex];
                string[] cellExpressions = new string[column.CellCount];
                for (int cellIndex = 0; cellIndex < cellExpressions.Length; cellIndex++)
                {
                    cellExpressions[cellIndex] = column.GetCell(cellIndex).EquationSExpression;
                }

                expressions[columnIndex] = cellExpressions;
            }

            return expressions;
        }

        private void a()
        {
            DebugTools.DevAssert(d.Columns.First().CellCount == b_.First().Length, null);
            List<ISpecTableColumn> columns = d.Columns.Where(a).ToList();
            DebugTools.DevAssert(columns.Count == b_.Length, null);
            for (int columnIndex = 0; columnIndex < b_.Length; columnIndex++)
            {
                ISpecTableColumn column = columns[columnIndex];
                string[] cellExpressions = b_[columnIndex];
                for (int cellIndex = 1; cellIndex < cellExpressions.Length; cellIndex++)
                {
                    column.GetCell(cellIndex).SetEquationSExpression(cellExpressions[cellIndex], isUserOperation: false);
                }

                d.GetColumnWrapper(column).Commit();
            }
        }

        private bool a(IList<ISpecTableColumn> columns, out bool hadPartialFailure)
        {
            bool success = true;
            bool changedAnyColumn = false;
            foreach (ISpecTableColumn column in columns)
            {
                if (!success)
                {
                    break;
                }

                int cellIndex = 0;
                success = column.GetDataCell(cellIndex).SetEquationSExpression(e, isUserOperation: false);
                if (success)
                {
                    changedAnyColumn = true;
                    success = column.ScalingFactor.SetEquationSExpressionWithAutoLabeling(
                        f.IsNullOrEmpty() ? SpecTableModel.n : f);
                    for (cellIndex++; (cellIndex < column.DataCellCount) & success; cellIndex++)
                    {
                        success = column.GetDataCell(cellIndex).SetEquationSExpression(
                            SpecTableModel.n,
                            isUserOperation: false);
                    }
                }
            }

            hadPartialFailure = !success & changedAnyColumn;
            DebugTools.DevAssert(!hadPartialFailure, null);
            return success;
        }

        private bool b(ISpecTableColumn column)
            => column.Header.GetDefinedIdentifierSExpressions().SingleOrDefault() == c;

        private bool a(ISpecTableColumn column)
            => column.Header.GetDefinedIdentifierSExpressions().SingleOrDefault() == c;
    }

    partial class b_
    {
        public string Name => "Insert Spec Table Column";

        public b_(SpecTableModel model, Direction direction, int activeRow, int activeColumn)
        {
            a = model;
            b = direction;
            c = activeRow < 0 ? 0 : activeRow;
            d = activeColumn;
        }

        public bool Do()
        {
            int dataCellCount = a.e();
            e = new SpecTableColumn(a.e, dataCellCount);
            f = a.b__.Count;
            if (d >= 0 && d < f)
            {
                switch (b)
                {
                    case Direction.Left:
                        f = d;
                        break;
                    case Direction.Right:
                    case Direction.Indeterminate:
                        f = d + 1;
                        break;
                    default:
                        DebugTools.FailAssertion(null, global::System.Array.Empty<object>());
                        break;
                }
            }

            a.b__.Insert(f, e);
            a.f(e);
            a.d(e);
            a.f(c, f);
            return true;
        }

        public void Undo()
        {
            ISpecTableColumn column = a.b__[f];
            a.b__.RemoveAt(f);
            a.e(column);
            a.b();
            a.f(c, d);
        }

        // Mathcad emits initlocals False for this command replay.
        [global::System.Runtime.CompilerServices.SkipLocalsInit]
        public void Redo()
        {
            a.b__.Insert(f, e);
            a.f(e);
            a.d(e);
            a.f(c, f);
        }
    }

    partial class c_
    {
        public string Name => "Insert Spec Table Row";

        public c_(SpecTableModel model, Direction direction, int activeRow, int activeColumn, int columnCount)
        {
            a = model;
            b = direction;
            c = activeRow;
            d = activeColumn < 0 ? 0 : activeColumn;
            e = columnCount;
        }

        public bool Do()
        {
            int rowIndex = c - 2;
            if (rowIndex < 0)
            {
                rowIndex = 0;
            }

            int rowToInsert = a.b__[0].CellCount - 2;
            if (rowIndex >= 0)
            {
                switch (b)
                {
                    case Direction.Up:
                        rowToInsert = rowIndex;
                        break;
                    case Direction.Down:
                    case Direction.Indeterminate:
                        rowToInsert = rowIndex + 1;
                        break;
                    default:
                        DebugTools.FailAssertion(null, global::System.Array.Empty<object>());
                        break;
                }
            }

            f = new CompoundCommand();
            using (new CommandScope(f))
            {
                foreach (ISpecTableColumn column in a.b__)
                {
                    column.InsertDataCell(rowToInsert);
                }
            }

            a.b();
            g = rowToInsert;
            a.g(g, e);
            return true;
        }

        public void Undo()
        {
            f.Undo();
            a.b();
            a.f(c, d);
        }

        public void Redo()
        {
            f.Redo();
            a.b();
            a.g(g, e);
        }
    }

    partial class d_
    {
        public string Name => "Delete Spec Table Column";

        public d_(SpecTableModel model, int selectedRow, int columnIndex)
        {
            a = model;
            b = selectedRow < 0 ? 0 : selectedRow;
            c = columnIndex;
        }

        // Mathcad emits .initlocals False for the value-type foreach enumerator.
        [global::System.Runtime.CompilerServices.SkipLocalsInit]
        public bool Do()
        {
            d = a.GetColumn(c);
            a.a(c);
            a.c(c, b);
            return true;
        }

        public void Undo()
        {
            a.b__.Insert(c, d);
            foreach (IEquationModel equationModel in d)
            {
                a.d(equationModel);
            }

            a.f(d);
            a.d(d);
            a.f(b, c);
        }

        [MirrorVerified("Release IL")]
        public void Redo() => Do();
    }

    partial class e_
    {
        public string Name => "Delete Spec Table Row";

        public e_(SpecTableModel model, int rowIndex, int activeColumn)
        {
            a = model;
            b = rowIndex;
            c = activeColumn < 0 ? 0 : activeColumn;
        }

        public bool Do()
        {
            d = new CompoundCommand();
            using (new CommandScope(d))
            {
                for (int columnIndex = 0; columnIndex < a.ColumnCount; columnIndex++)
                {
                    a.b(columnIndex, b);
                }
            }

            a.b();
            a.a(c, b);
            return true;
        }

        public void Undo()
        {
            d.Undo();
            a.b();
            a.f(b, c);
        }

        public void Redo()
        {
            d.Redo();
            a.b();
            a.a(c, b);
        }
    }

    partial class f_
    {
        public string Name => "Clear Spec Table Row";

        public f_(SpecTableModel model, int rowIndex, int activeColumn)
        {
            a = model;
            b = rowIndex;
            c = activeColumn < 0 ? 0 : activeColumn;
        }

        public bool Do()
        {
            d = new CompoundCommand();
            using (new CommandScope(d))
            {
                for (int columnIndex = 0; columnIndex < a.ColumnCount; columnIndex++)
                {
                    a.e(b, columnIndex).ClearContent();
                }
            }

            a.b();
            a.f(b, c);
            return true;
        }

        public void Undo()
        {
            d.Undo();
            a.b();
            a.f(b, c);
        }

        public void Redo()
        {
            d.Redo();
            a.b();
            a.f(b, c);
        }
    }

    partial class g_
    {
        public string Name => "Clear Spec Table Column";

        public g_(SpecTableModel model, int selectedRow, int columnIndex)
        {
            a = model;
            b = selectedRow < 0 ? 0 : selectedRow;
            c = columnIndex;
        }

        public bool Do()
        {
            d = new CompoundCommand();
            using (new CommandScope(d))
            {
                for (int rowIndex = 0; rowIndex < a.GetColumn(c).CellCount; rowIndex++)
                {
                    a.e(rowIndex, c).ClearContent();
                }
            }

            a.b();
            a.f(b, c);
            return true;
        }

        public void Undo()
        {
            d.Undo();
            a.b();
            a.f(b, c);
        }

        public void Redo()
        {
            d.Redo();
            a.b();
            a.f(b, c);
        }
    }

    partial class h_
    {
        public string Name => "Clear Selected Spec Table Columns";

        // Mathcad emits .initlocals False for this field-only constructor.
        [global::System.Runtime.CompilerServices.SkipLocalsInit]
        public h_(SpecTableModel model, int firstRow, int lastRow, int firstColumn, int lastColumn, int activeRow, int activeColumn, IEquationModel equationModel)
        {
            a = model;
            b = firstRow;
            c = lastRow;
            d = firstColumn;
            e = lastColumn;
            f = activeRow;
            g = activeColumn;
            h = equationModel;
        }

        public bool Do()
        {
            i = new CompoundCommand();
            using (new CommandScope(i))
            {
                for (int rowIndex = b; rowIndex <= c; rowIndex++)
                {
                    for (int columnIndex = d; columnIndex <= e; columnIndex++)
                    {
                        a.b__[columnIndex].GetCell(rowIndex).ClearContent();
                    }
                }
            }

            a.a();
            a.b();
            h.FireRequestFocus();
            return true;
        }

        public void Undo()
        {
            i.Undo();
            a.b();
            a.d(f, g);
        }

        public void Redo()
        {
            i.Redo();
            a.a();
            a.b();
            h.FireRequestFocus();
        }
    }

    partial class i_
    {
        public string Name => "Delete Selected Spec Table Columns";

        public i_(SpecTableModel model, int firstColumn, int lastColumn, int firstRow, int lastRow, int activeRow, int activeColumn)
        {
            a = model;
            b = firstColumn;
            c = lastColumn;
            d = firstRow;
            e = lastRow;
            f = activeRow;
            g = activeColumn;
        }

        public bool Do()
        {
            h = new List<ISpecTableColumn>();
            for (int columnIndex = b; columnIndex <= c; columnIndex++)
            {
                if (a.ColumnCount != 1)
                {
                    h.Add(a.GetColumn(b));
                    a.a(b);
                }
            }

            a.a();
            a.c(g, f);
            return true;
        }

        public void Undo()
        {
            for (int columnIndex = h.Count - 1; columnIndex >= 0; columnIndex--)
            {
                a.b__.Insert(b, h[columnIndex]);
                a.f(h[columnIndex]);
                a.c(h[columnIndex]);
                foreach (IEquationModel equationModel in h[columnIndex])
                {
                    a.d(equationModel);
                }
            }

            a.b();
            a.d(d, e);
        }

        [MirrorVerified("Release IL")]
        public void Redo() => Do();
    }

    partial class j_
    {
        public string Name => "Delete Selected Spec Table Row";

        // Mathcad emits .initlocals False for this field-only command constructor.
        [global::System.Runtime.CompilerServices.SkipLocalsInit]
        public j_(SpecTableModel model, int firstRow, int lastRow, int firstColumn, int lastColumn, int activeRow, int activeColumn, int insertionRow, int insertionColumn)
        {
            a = model;
            b = firstRow;
            c = lastRow;
            d = firstColumn;
            e = lastColumn;
            f = activeRow;
            g = activeColumn;
            h = insertionRow;
            i = insertionColumn;
        }

        public bool Do()
        {
            j = new CompoundCommand();
            using (new CommandScope(j))
            {
                for (int rowIndex = b; rowIndex <= c; rowIndex++)
                {
                    if (a.e() > 1)
                    {
                        for (int columnIndex = d; columnIndex <= e; columnIndex++)
                        {
                            a.b(columnIndex, b);
                        }
                    }
                }
            }

            a.a();
            a.b();
            a.a(i, h);
            return true;
        }

        public void Undo()
        {
            j.Undo();
            a.b();
            a.d(f, g);
        }

        public void Redo()
        {
            j.Redo();
            a.a();
            a.b();
            a.a(i, h);
        }
    }

    private static partial class k_
    {
        public static global::System.Func<ISpecTableColumn, string> a;
    }

    partial class l_
    {
        static l_() => a_ = new l_();

        [MirrorVerified("Release IL")]
        public l_() { }

        [MirrorVerified("Release IL")]
        internal void c() { }

        [MirrorVerified("Release IL")]
        internal void b() { }

        [MirrorVerified("Release IL")]
        internal void a() { }

        [MirrorVerified("Release IL")]
        internal void a(SpecTableCalculatableWrapper specTableCalculatableWrapper) => specTableCalculatableWrapper.Commit();

        [MirrorVerified("Release IL")]
        internal bool a(ISpecTableColumn specTableColumn) => specTableColumn.IsEmpty;

        internal bool a(MathNode mathNode) => mathNode.DescriptorName == "DEFINITION";
    }

    partial class m_
    {
        [MirrorVerified("Release IL")]
        public m_() { }

        internal void a(ISpecTableColumn column) => column.InCustomInitialization = a_;
    }

    private bool a(ISpecTableColumn column) => column.InCustomInitialization == o;


    [MirrorOf("Ptc.EquationEditor.SpecTable.Model.SpecTableModel+n, Ptc.EquationEditor")]
    private sealed partial class n_ :
        global::System.Collections.Generic.IEnumerable<SpecTableCalculatableWrapper>,
        global::System.Collections.IEnumerable,
        global::System.Collections.Generic.IEnumerator<SpecTableCalculatableWrapper>,
        global::System.Collections.IEnumerator,
        global::System.IDisposable
    {
        [MirrorName("a")]
        private int a_;

        [MirrorName("b")]
        private SpecTableCalculatableWrapper b_;

        [MirrorName("c")]
        private int c_;

        [MirrorName("d")]
        public SpecTableModel d_;

        [MirrorName("e")]
        private global::System.Collections.Generic.List<ISpecTableColumn>.Enumerator e_;

        public n_(int A_0)
        {
            a_ = A_0;
            c_ = global::System.Environment.CurrentManagedThreadId;
        }

        void global::System.IDisposable.Dispose()
        {
            int state = a_;
            if (state == -3 || state == 1)
            {
                try
                {
                }
                finally
                {
                    a();
                }
            }

            e_ = default;
            a_ = -2;
        }

        [global::Quire.Mirror.MirrorBlocked("Mathcad calls get_Columns directly on a field receiver and uses a fault handler; Roslyn emits callvirt and C# catch for a hand-written MoveNext")]
        bool global::System.Collections.IEnumerator.MoveNext()
            => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        [global::Quire.Mirror.MirrorBlocked("constrained. callvirt IDisposable.Dispose on a struct enumerator; Roslyn emits a direct call or a finally for using")]
        private void a() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        void global::System.Collections.IEnumerator.Reset()
            => throw new global::System.NotSupportedException();

        SpecTableCalculatableWrapper
            global::System.Collections.Generic.IEnumerator<SpecTableCalculatableWrapper>.Current
            => b_;

        object global::System.Collections.IEnumerator.Current
            => b_;

        global::System.Collections.Generic.IEnumerator<SpecTableCalculatableWrapper>
            global::System.Collections.Generic.IEnumerable<SpecTableCalculatableWrapper>.GetEnumerator()
        {
            n_ iterator;
            if (a_ == -2 && c_ == global::System.Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                iterator = this;
            }
            else
            {
                iterator = new n_(0);
                iterator.d_ = d_;
            }

            return iterator;
        }

        [global::Quire.Mirror.MirrorBlocked("Mathcad emits a direct call to the generic iterator implementation g(); Roslyn emits an interface callvirt")]
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
            => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }
}
