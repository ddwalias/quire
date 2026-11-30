#nullable disable
using System;
using Quire.Calculation.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ad
{
    [MirrorName("a")]
    private int a_;

    [MirrorName("b")]
    private int b_;

    [MirrorVerified("Release IL")]
    private IMatrixValueProxyWrapper c;

    [MirrorVerified("Release IL")]
    private Func<IValueProxyWrapper, IResultNode> d;

    public ad(IMatrixValueProxyWrapper matrixProxy, Func<IValueProxyWrapper, IResultNode> transformValueToResult)
    {
        a(matrixProxy);
        a(transformValueToResult);
        a((int)MatrixProxy.Rows);
        b((int)MatrixProxy.Cols);
    }

    public int Count => Rows * Columns;

    public TableSize Size => new TableSize
    {
        Rows = Rows,
        Columns = Columns
    };

    public int Columns => a_;

    [MirrorVerified("Release IL")]
    private void b(int valueValue) => a_ = valueValue;

    public int Rows => b_;

    [MirrorVerified("Release IL")]
    private void a(int valueValue) => b_ = valueValue;

    public IMatrixValueProxyWrapper MatrixProxy => c;

    [MirrorVerified("Release IL")]
    private void a(IMatrixValueProxyWrapper matrixValueProxyWrapper) => c = matrixValueProxyWrapper;

    public Func<IValueProxyWrapper, IResultNode> TransformValueToResult => d;

    [MirrorVerified("Release IL")]
    private void a(Func<IValueProxyWrapper, IResultNode> callback) => d = callback;

    public t a(int row, int column)
    {
        t t2 = (t)TransformValueToResult(MatrixProxy.Get((uint)row, (uint)column));
        if (t2 is v v2 && MatrixProxy.IsUniform)
        {
            t2 = v2.a();
        }

        return t2;
    }

    [MirrorVerified("Release IL")]
    private IResultNode b(int row, int column) => a(row, column);

    IResultNode IMatrixResultNode.this[int row, int column] => a(row, column);

    [MirrorVerified("Release IL")]
    public override MathNode bo(IResultTreeFormatter resultTreeFormatter) => resultTreeFormatter.FormatResult(this);

    public override t bp() => new ad(MatrixProxy, TransformValueToResult);

    [MirrorVerified("Release IL")]
    public override void Accept(IResultNodeVisitor visitor) => visitor.Visit(this);
}
