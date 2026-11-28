#nullable disable
using System.Globalization;
using System.Text.RegularExpressions;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree;

public partial class StringToComboBoxMathTransformer
{
    [MirrorName("a")]
    protected static string a_;

    protected static string b;

    protected static readonly string c;

    protected static readonly string d;

    protected static readonly string e;

    protected static readonly string f;

    protected static readonly string g;

    protected static readonly string h;

    protected static readonly string i;

    protected static readonly string j;

    protected static readonly string k;

    protected virtual string SignExpr => a_;

    [MirrorStub]
    [MirrorBlocked("Mathcad calls Regex.Match on the new Regex with callvirt, which Roslyn emits as call for a new expression")]
    internal virtual bool bm(string A_0, out (bool isNegative, string number) A_1) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Mathcad calls Regex.Match on the new Regex with callvirt, which Roslyn emits as call for a new expression")]
    internal virtual bool a(string A_0, out (bool isNegative, string numerator, string denominator) A_1) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Mathcad calls Regex.Match on the new Regex with callvirt, which Roslyn emits as call for a new expression")]
    internal virtual bool bn(string A_0, out (bool isNegative, string real, bool isSubtraction, string imaginary) A_1) => throw MirrorStub.NotImplemented();

    public MathNode TransformStringToNumericMathTree(string value, bool parseNaNs)
    {
        MathNode node;
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        string trimmed = value.Trim();
        if (parseNaNs && double.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result) && double.IsNaN(result))
        {
            node = r.a_.b();
        }
        else if (bm(trimmed, out (bool, string) number))
        {
            node = r.a_.a(number.Item2, number.Item1);
        }
        else if (a(trimmed, out (bool, string, string) fraction))
        {
            node = r.a_.a(fraction.Item2, fraction.Item3, fraction.Item1);
        }
        else if (bn(trimmed, out (bool, string, bool, string) complex))
        {
            node = r.a_.a(complex.Item2, complex.Item1, complex.Item4, complex.Item3);
        }
        else
        {
            node = null;
        }
        return node;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    static StringToComboBoxMathTransformer()
    {
        a_ = "-";
        b = "[+-]";
        c = "(?:E" + b + "\\d+)?";
        d = "\\d+(?:\\.\\d*)?" + c + "|\\.\\d+" + c;
        e = "[ij]";
        f = "[ \\t]*";
        g = "NegationOperator";
        h = "numberStr";
        i = "realPart";
        j = "imaginaryPart";
        k = "operator";
    }
}
