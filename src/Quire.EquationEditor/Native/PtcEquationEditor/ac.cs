#nullable disable
using System.Collections.Generic;
using Quire.Calculation.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ac
{
    [MirrorName("a")]
    private readonly IList<t> a_;

    [MirrorVerified("Release IL")]
    private int b;

    public ac(int rows, int columns)
    {
        a(columns);
        a_ = new List<t>(rows * columns);
        for (int i = 0; i < rows * columns; i++)
        {
            a_.Add(null);
        }
    }

    public int Count => a_.Count;

    public TableSize Size => new TableSize
    {
        Rows = Rows,
        Columns = Columns
    };

    public int Columns => b;

    [MirrorVerified("Release IL")]
    private void a(int index) => b = index;

    public int Rows => Count / Columns;

    [MirrorVerified("Release IL")]
    public t a(int row, int column) => a_[row * Columns + column];

    [MirrorVerified("Release IL")]
    public void a(int row, int column, t value) => a_[row * Columns + column] = value;

    [MirrorStub]
    [MirrorBlocked("Mathcad's IMatrixResultNode get calls its method b(int, int), which shares the name of the field b; C# cannot declare both")]
    IResultNode IMatrixResultNode.this[int row, int column] { get => throw global::Quire.Mirror.MirrorStub.NotImplemented(); }

    public void SetElementAt(int row, int column, IResultNode element)
    {
        a(row, column, (t)element);
    }

    public override t bp()
    {
        ac copy = new ac(Rows, Columns);
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                copy.a(row, column, a(row, column));
            }
        }

        return copy;
    }

    [MirrorVerified("Release IL")]
    public override MathNode bo(IResultTreeFormatter resultTreeFormatter) => resultTreeFormatter.FormatResult(this);

    [MirrorVerified("Release IL")]
    public override void Accept(IResultNodeVisitor visitor) => visitor.Visit(this);
}
