using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Transform;

/// <summary>The Mathcad editor's result-tree interface formats its own result types; this formatter works on display
/// results only (<see cref="Format(IResultNode, ResultFormatOptions)"/>), so those members are not supported here.</summary>
public sealed partial class ResultFormatter
{
    NumberFormat IResultTreeFormatter.DisplayNumberFormat
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    MatrixFormat IResultTreeFormatter.ResultMatrixFormat
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    MathNode IResultTreeFormatter.Format(t result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(u result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(z result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(aa result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(w result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(x result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(y result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(IMatrixResultNode matrixResult) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatResult(v result) => throw new NotSupportedException();

    MathNode IResultTreeFormatter.FormatUnitMonomial(IEnumerable<Unit> units) => throw new NotSupportedException();
}
