using Quire.EquationEditor.Tree;

namespace Quire.Controls.Internal;

internal partial class MatrixDisplayHelper
{
    private readonly MatrixNodeInfo _matrixNodeInfo;

    private TableSize _displaySize;

    public TableSize DisplaySize => _displaySize;

    // Mathcad adds the cgt results directly as integers; C# cannot emit a bool as an int without a branch.
    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("The constructor sums comparison results as integers (cgt used as an int); C# has no bool-to-int form without branches.")]
    public MatrixDisplayHelper(MatrixNodeInfo matrixNodeInfo)
    {
        _matrixNodeInfo = matrixNodeInfo;
        int rowOffset = _matrixNodeInfo.ViewportOffset.Row > 0 ? 1 : 0;
        int rowRemainder = _matrixNodeInfo.Remainder.Rows > 0 ? 1 : 0;
        int columnOffset = _matrixNodeInfo.ViewportOffset.Column > 0 ? 1 : 0;
        int columnRemainder = _matrixNodeInfo.Remainder.Columns > 0 ? 1 : 0;
        _displaySize = new TableSize(rowOffset + _matrixNodeInfo.ViewportSize.Rows + rowRemainder, columnOffset + _matrixNodeInfo.ViewportSize.Columns + columnRemainder);
    }

    public static bool MatrixNodeIsInResult(MathNode mathNode)
    {
        MathNode evaluation = mathNode.GetNearestAncestor("EVALUATION");
        if (evaluation != null)
        {
            return mathNode.PathFromAncestor(evaluation)[0] == 1;
        }

        return false;
    }

    // The nested negated tests are the shape whose Release IL puts the two shared "return true" blocks last, as Mathcad does.
    public bool ShowDownRightEllipsis(TableCoordinate cellPosition)
    {
        if (!(IsChildInFirstDisplayRow(cellPosition.Row) && HasRowOffset() && IsChildInFirstDisplayColumn(cellPosition.Column) && HasColumnOffset()))
        {
            if (!(IsChildInLastDisplayRow(cellPosition.Row) && HasRowRemainder() && IsChildInLastDisplayColumn(cellPosition.Column) && HasColumnRemainder()))
            {
                if (IsChildInLastDisplayRow(cellPosition.Row) && IsChildInLastDisplayColumn(cellPosition.Column) && HasTooManyRows())
                {
                    return HasTooManyColumns();
                }

                return false;
            }

            return true;
        }

        return true;
    }

    public bool ShowVerticalEllipsis(TableCoordinate cellPosition)
    {
        if (!(IsChildInFirstDisplayRow(cellPosition.Row) && IsChildInFirstDisplayColumn(cellPosition.Column) && HasRowOffset()))
        {
            if (!(IsChildInLastDisplayRow(cellPosition.Row) && IsChildInLastDisplayColumn(cellPosition.Column) && HasRowRemainder()))
            {
                if (IsChildInLastDisplayRow(cellPosition.Row) && IsChildInLastDisplayColumn(cellPosition.Column))
                {
                    return HasTooManyRows();
                }

                return false;
            }

            return true;
        }

        return true;
    }

    public bool ShowHorizontalEllipsis(TableCoordinate cellPosition)
    {
        if (!(IsChildInFirstDisplayColumn(cellPosition.Column) && IsChildInFirstDisplayRow(cellPosition.Row) && HasColumnOffset()))
        {
            if (!(IsChildInLastDisplayColumn(cellPosition.Column) && IsChildInLastDisplayRow(cellPosition.Row) && HasColumnRemainder()))
            {
                if (IsChildInLastDisplayColumn(cellPosition.Column) && IsChildInLastDisplayRow(cellPosition.Row))
                {
                    return HasTooManyColumns();
                }

                return false;
            }

            return true;
        }

        return true;
    }

    public bool ShowChildAsIs(TableCoordinate cellPosition)
    {
        return cellPosition.Row < DisplaySize.Rows && cellPosition.Column < DisplaySize.Columns;
    }

    public bool ShowEmptyCell(TableCoordinate cellPosition)
    {
        return (cellPosition.Row == 0 && HasRowOffset())
            || (cellPosition.Column == 0 && HasColumnOffset())
            || (cellPosition.Row == DisplaySize.Rows - 1 && (HasTooManyRows() || HasRowRemainder()))
            || (cellPosition.Column == DisplaySize.Columns - 1 && (HasTooManyColumns() || HasColumnRemainder()));
    }

    private static bool IsChildInFirstDisplayRow(int childRow)
    {
        return childRow == 0;
    }

    private static bool IsChildInFirstDisplayColumn(int childColumn)
    {
        return childColumn == 0;
    }

    private bool IsChildInLastDisplayRow(int childRow)
    {
        return childRow == DisplaySize.Rows - 1;
    }

    private bool IsChildInLastDisplayColumn(int childColumn)
    {
        return childColumn == DisplaySize.Columns - 1;
    }

    public bool HasRowOffset()
    {
        return _matrixNodeInfo.ViewportOffset.Row > 0;
    }

    public bool HasColumnOffset()
    {
        return _matrixNodeInfo.ViewportOffset.Column > 0;
    }

    private bool HasRowRemainder()
    {
        return _matrixNodeInfo.Remainder.Rows > 0;
    }

    private bool HasColumnRemainder()
    {
        return _matrixNodeInfo.Remainder.Columns > 0;
    }

    private bool HasTooManyRows()
    {
        return _matrixNodeInfo.ViewportSize.Rows > _displaySize.Rows;
    }

    private bool HasTooManyColumns()
    {
        return _matrixNodeInfo.ViewportSize.Columns > _displaySize.Columns;
    }
}
