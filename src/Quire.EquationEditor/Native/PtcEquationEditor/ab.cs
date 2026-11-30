#nullable disable
using Quire.Calculation.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ab
{
    [MirrorName("a")]
    private readonly u a_ = new u();

    [MirrorName("b")]
    private int b_;

    [MirrorVerified("Release IL")]
    private int c;

    [MirrorVerified("Release IL")]
    private TableCoordinate d;

    [MirrorVerified("Release IL")]
    private IEagerMatrixResultNode e;

    [MirrorStub]
    [MirrorBlocked("Mathcad's constructor header has initlocals with a local that its instructions never use; Roslyn emits no local for this body")]
    public ab(int rows, int columns, TableCoordinate viewportOffset, TableSize viewportSize)
    {
    }

    public int Count => Rows * Columns;

    public TableSize Size => new TableSize
    {
        Rows = Rows,
        Columns = Columns
    };

    public int Rows => b_;

    [MirrorVerified("Release IL")]
    private void b(int valueValue) => b_ = valueValue;

    public int Columns => c;

    [MirrorVerified("Release IL")]
    private void a(int index) => c = index;

    public TableCoordinate ViewportOffset => d;

    [MirrorVerified("Release IL")]
    private void a(TableCoordinate tableCoordinate) => d = tableCoordinate;

    public IEagerMatrixResultNode Viewport => e;

    [MirrorVerified("Release IL")]
    private void a(IEagerMatrixResultNode eagerMatrixResultNode) => e = eagerMatrixResultNode;

    public t a(int row, int column)
    {
        row -= ViewportOffset.Row;
        column -= ViewportOffset.Column;
        if (row < 0 || column < 0 || row >= Viewport.Rows || column >= Viewport.Columns)
        {
            return a_;
        }

        return (t)Viewport[row, column];
    }

    [MirrorVerified("Release IL")]
    private IResultNode b(int row, int column) => a(row, column);

    IResultNode IMatrixResultNode.this[int row, int column] => a(row, column);

    [MirrorVerified("Release IL")]
    public override MathNode bo(IResultTreeFormatter resultTreeFormatter) => resultTreeFormatter.FormatResult(this);

    public override t bp()
    {
        ab copy = new ab(Rows, Columns, ViewportOffset, Viewport.Size);
        ac source = (ac)Viewport;
        ac target = (ac)copy.Viewport;
        for (int row = 0; row < Viewport.Rows; row++)
        {
            for (int column = 0; column < Viewport.Columns; column++)
            {
                target.a(row, column, source.a(row, column));
            }
        }

        return copy;
    }

    [MirrorVerified("Release IL")]
    public override void Accept(IResultNodeVisitor visitor) => visitor.Visit(this);
}
