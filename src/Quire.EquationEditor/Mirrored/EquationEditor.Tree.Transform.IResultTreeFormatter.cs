using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Transform;

public partial interface IResultTreeFormatter
{
    NumberFormat DisplayNumberFormat { get; set; }

    MatrixFormat ResultMatrixFormat { get; set; }

    internal MathNode Format(t result);

    internal MathNode FormatResult(u result);

    internal MathNode FormatResult(z result);

    internal MathNode FormatResult(aa result);

    internal MathNode FormatResult(w result);

    internal MathNode FormatResult(x result);

    internal MathNode FormatResult(y result);

    MathNode FormatResult(IMatrixResultNode matrixResult);

    internal MathNode FormatResult(v result);

    MathNode FormatUnitMonomial(IEnumerable<Unit> units);
}
