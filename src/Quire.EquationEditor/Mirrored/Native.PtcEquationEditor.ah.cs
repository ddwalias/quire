#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Transform;
using Quire.Matrices;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ah
{
    [MirrorName("a")]
    public const string a_ = "i";

    [MirrorName("b")]
    public const string b_ = "j";

    [MirrorName("c")]
    private readonly r c_;

    [MirrorName("d")]
    private bool d_;

    [MirrorName("e")]
    private NumberFormat e_;

    [MirrorName("f")]
    private MatrixFormat f_;

    internal ah(r A_0)
    {
        c_ = A_0 ?? r.a_;
        DisplayNumberFormat = new NumberFormat();
        ResultMatrixFormat = new MatrixFormat();
    }

    object ICloneable.Clone()
    {
        return a();
    }

    public ah a()
    {
        var clone = new ah(c_);
        clone.DisplayNumberFormat = DisplayNumberFormat.Clone();
        clone.ResultMatrixFormat = ResultMatrixFormat.Clone();
        return clone;
    }

    public NumberFormat DisplayNumberFormat
    {
        get
        {
            return e_;
        }

        set
        {
            e_ = value;
        }
    }

    public MatrixFormat ResultMatrixFormat
    {
        get
        {
            return f_;
        }

        set
        {
            f_ = value;
        }
    }

    public MathNode FormatResult(u result)
    {
        return c_.a("RESULT", Array.Empty<MathNode>());
    }

    public MathNode FormatResult(z result)
    {
        return a(result.Value);
    }

    public MathNode FormatResult(aa result)
    {
        return a(result.Description);
    }

    public MathNode FormatResult(w result)
    {
        return f(result.Value);
    }

    public MathNode FormatResult(x result)
    {
        return c(result.Value);
    }

    public MathNode FormatResult(y result)
    {
        return c(result.RValue, result.IValue);
    }

    public MathNode FormatResult(IMatrixResultNode matrixResult)
    {
        if (!d_)
        {
            return a(matrixResult);
        }

        return b(matrixResult);
    }

    public MathNode FormatResult(v result)
    {
        var value = Format(result.a());
        var units = FormatUnitMonomial(result.Units);
        var scale = c_.a("SCALE", Array.Empty<MathNode>());
        if (value.Precedence < scale.Precedence && !value.IsFullContainer)
        {
            var grouping = c_.a();
            MathNode.Utilities.InsertAsParent(value, grouping, 0);
            value = grouping;
        }

        scale[0] = value;
        scale[1] = units;
        return scale;
    }

    private MathNode b(IMatrixResultNode matrix)
    {
        var info = new StringValueNodeInfo
        {
            Value = string.Format("[{0} {1} {2}]", matrix.Rows, '×', matrix.Columns)
        };
        return c_.b("COLLAPSED_MATRIX", info);
    }

    private MathNode a(IMatrixResultNode matrix)
    {
        var originalFormat = ResultMatrixFormat;
        var format = MatrixFormat.GetFormatAdjustedForActualMatrixSize(matrix.Size, ResultMatrixFormat);
        var nodes = new MathNode[format.Size.Rows * format.Size.Columns];
        if (format.CollapseNestedMatrices)
        {
            d_ = true;
        }

        for (var row = 0; row < format.Size.Rows; row++)
        {
            for (var column = 0; column < format.Size.Columns; column++)
            {
                var sourceRow = row + format.Offset.Row;
                var sourceColumn = column + format.Offset.Column;
                var element = (t)matrix[sourceRow, sourceColumn];
                var index = MatrixHelper.IndexOf(row, column, format.Size.Columns);
                var nestedFormat = format.NestedMatrixFormats[sourceRow, sourceColumn];
                var isNested = nestedFormat != format.NestedMatrixFormats.EmptyPosition;
                if (isNested)
                {
                    ResultMatrixFormat = nestedFormat;
                }

                nodes[index] = Format(element);
                if (isNested)
                {
                    ResultMatrixFormat = originalFormat;
                }
            }
        }

        if (format.CollapseNestedMatrices)
        {
            d_ = false;
        }

        return c_.a(format.Size, format.Origin, format.Offset, new TableSize(matrix.Rows, matrix.Columns), true, format.ShowIndices, nodes);
    }

    private MathNode a(string text)
    {
        var node = c_.a("STRING", Array.Empty<MathNode>());
        ((StringValueNodeInfo)node.NodeInfo).Value = text;
        return node;
    }

    private MathNode f(double value)
    {
        if (DisplayNumberFormat.ShouldBeDisplayedAsZero(value))
        {
            value = 0.0;
        }

        if (value < 0.0)
        {
            var magnitude = f(-value);
            if (MathNode.Utilities.NodeValueIsZero(magnitude))
            {
                return magnitude;
            }

            return c_.a("NEGATION", magnitude);
        }

        if (double.IsNaN(value))
        {
            return c_.b();
        }

        switch (DisplayNumberFormat.NumberStyle)
        {
            case NumberFormat.NumberStyles.Scientific:
                return f(value, 1);
            case NumberFormat.NumberStyles.Engineering:
                return f(value, 3);
            case NumberFormat.NumberStyles.Percent:
                return b(value);
            case NumberFormat.NumberStyles.Decimal:
                return c(value, DisplayNumberFormat.RadixStyle);
            default:
                return a(value, DisplayNumberFormat.RadixStyle);
        }
    }

    private MathNode e(double value)
    {
        if (DisplayNumberFormat.ShouldBeDisplayedAsScientific(value))
        {
            return f(value, 1);
        }

        return d(value);
    }

    private MathNode d(double value)
    {
        return c_.b(a(value));
    }

    private MathNode c(double value)
    {
        if (DisplayNumberFormat.ShouldBeDisplayedAsZero(value))
        {
            value = 0.0;
        }

        if (value < 0.0)
        {
            var magnitude = c(-value);
            if (MathNode.Utilities.NodeValueIsZero(magnitude))
            {
                return magnitude;
            }

            return c_.a("NEGATION", magnitude);
        }

        var suffix = ((DisplayNumberFormat.ComplexStyle == NumberFormat.ComplexStyles.CartesianJ) ? "j" : "i");
        switch (DisplayNumberFormat.NumberStyle)
        {
            case NumberFormat.NumberStyles.Scientific:
                return a(value, 1, suffix, NumberFormat.RadixStyles.Decimal);
            case NumberFormat.NumberStyles.Engineering:
                return a(value, 3, suffix, NumberFormat.RadixStyles.Decimal);
            case NumberFormat.NumberStyles.Percent:
                return a(value, suffix);
            case NumberFormat.NumberStyles.Decimal:
                return a(value, suffix, DisplayNumberFormat.RadixStyle);
            default:
                return b(value, suffix, DisplayNumberFormat.RadixStyle);
        }
    }

    private MathNode f(double value, int step)
    {
        var exponent = 0;
        if (value != 0.0)
        {
            exponent = (int)Math.Floor(Math.Log10(value) / (double)step) * step;
        }

        var mantissa = value / Math.Pow(10.0, exponent);
        if (DisplayNumberFormat.ExponentStyle == NumberFormat.ExponentStyles.MultiplyByBaseToAPower)
        {
            return d(mantissa, exponent);
        }

        return e(mantissa, exponent);
    }

    private MathNode e(double mantissa, int exponent)
    {
        var sign = ((exponent < 0) ? "-" : "+");
        var magnitude = Math.Abs(exponent);
        var digits = magnitude.ToString();
        if (magnitude < 10)
        {
            digits = "00" + digits;
        }
        else if (magnitude < 100)
        {
            digits = "0" + digits;
        }

        var text = mantissa.ToString(a(DisplayNumberFormat.DecimalPlaces.Value), CultureInfo.InvariantCulture);
        if (double.Parse(text, CultureInfo.InvariantCulture) == 0.0)
        {
            return c_.b(text);
        }

        return c_.b(text + "E" + sign + digits);
    }

    private MathNode d(double mantissa, int exponent)
    {
        return MathNode.Utilities.a(mantissa.ToString(a(DisplayNumberFormat.DecimalPlaces.Value), CultureInfo.InvariantCulture), exponent, c_);
    }

    private MathNode b(double value, string suffix, NumberFormat.RadixStyles? radix)
    {
        if (DisplayNumberFormat.ShouldBeDisplayedAsScientific(value))
        {
            return a(value, 1, suffix, radix);
        }

        return a(value, suffix, radix);
    }

    private MathNode a(double value, string suffix, NumberFormat.RadixStyles? radix)
    {
        var text = ((radix == NumberFormat.RadixStyles.Decimal) ? value.ToString(a(DisplayNumberFormat.DecimalPlaces.Value), CultureInfo.InvariantCulture) : b(value, radix));
        if ((radix == NumberFormat.RadixStyles.Decimal) ? (double.Parse(text, CultureInfo.InvariantCulture) == 0.0) : text.Substring(0, text.Length - 1).Equals("0"))
        {
            return c_.b(text);
        }

        return c_.b(text + suffix);
    }

    private MathNode a(double value, int step, string suffix, NumberFormat.RadixStyles? radix = NumberFormat.RadixStyles.Decimal)
    {
        return MathNode.Utilities.a((radix == NumberFormat.RadixStyles.Decimal) ? f(value, step) : a(value, radix), suffix, DisplayNumberFormat.ExponentStyle.Value, c_, false);
    }

    private MathNode c(double real, double imaginary)
    {
        DisplayNumberFormat.ApplyComplexThreshold(ref real, ref imaginary);
        if (!DisplayNumberFormat.ComplexStyleIsPolar)
        {
            return b(real, imaginary);
        }

        return a(real, imaginary);
    }

    private MathNode b(double real, double imaginary)
    {
        if (imaginary == 0.0)
        {
            return f(real);
        }

        if (real == 0.0)
        {
            return c(imaginary);
        }

        var realPart = f(real);
        var imaginaryPart = c(Math.Abs(imaginary));
        if (MathNode.Utilities.NodeValueIsZero(imaginaryPart))
        {
            return realPart;
        }

        if (MathNode.Utilities.NodeValueIsZero(realPart))
        {
            if (!(imaginary < 0.0))
            {
                return imaginaryPart;
            }

            return c_.a("NEGATION", imaginaryPart);
        }

        return c_.a((imaginary < 0.0) ? "SUBTRACTION" : "ADDITION", realPart, imaginaryPart);
    }

    private MathNode a(double real, double imaginary)
    {
        var magnitude = Math.Sqrt(real * real + imaginary * imaginary);
        var angle = Math.Atan2(imaginary, real);
        var turns = angle / Math.PI;
        var degrees = turns * 180.0;
        var magnitudeNode = f(magnitude);
        if (MathNode.Utilities.NodeValueIsZero(magnitudeNode))
        {
            return magnitudeNode;
        }

        MathNode angleNode;
        if (DisplayNumberFormat.ComplexStyle == NumberFormat.ComplexStyles.PolarRadians)
        {
            angleNode = f(angle);
        }
        else if (DisplayNumberFormat.ComplexStyle == NumberFormat.ComplexStyles.PolarPiRadians)
        {
            angleNode = c_.a("SCALE", f(turns), c_.a("π", IdLabels.Constant));
        }
        else
        {
            angleNode = c_.a("DEGREE", f(degrees));
        }

        return c_.a("POLAR", magnitudeNode, angleNode);
    }

    private MathNode b(double value)
    {
        var text = (value * 100.0).ToString(a(DisplayNumberFormat.DecimalPlaces.Value), CultureInfo.InvariantCulture);
        return c_.a("PERCENT", c_.b(text));
    }

    private MathNode a(double value, string suffix)
    {
        var text = (value * 100.0).ToString(a(DisplayNumberFormat.DecimalPlaces.Value), CultureInfo.InvariantCulture);
        if (double.Parse(text, CultureInfo.InvariantCulture) == 0.0)
        {
            return c_.b(text);
        }

        return c_.a("PERCENT", c_.b(text + suffix));
    }

    [MirrorVerified("Release IL")]
    public MathNode FormatUnitMonomial(IEnumerable<Unit> units)
    {
        MathNode numerator = null;
        MathNode denominator = null;
        foreach (Unit unit in units)
        {
            MathNode identifier = c_.a("IDENTIFIER", Array.Empty<MathNode>());
            IdentifierNodeInfo info = (IdentifierNodeInfo)identifier.NodeInfo;
            info.Value = unit.Symbol;
            info.IdLabel = IdLabels.Unit;
            int power = Math.Abs(unit.PowerNumerator);
            if (power != 1 || unit.PowerDenominator != 1)
            {
                identifier = a(identifier, power, unit.PowerDenominator);
            }
            bool isNegative = unit.PowerNumerator < 0;
            if (isNegative)
            {
                denominator = a(denominator, identifier);
            }
            else
            {
                numerator = a(numerator, identifier);
            }
        }
        numerator = numerator ?? c_.b("1");
        if (denominator == null)
        {
            return numerator;
        }
        return c_.a("DIVISION", new MathNode[] { numerator, denominator });
    }

    private MathNode a(MathNode node, int numerator, int denominator)
    {
        MathNode exponent;
        if (denominator == 1)
        {
            exponent = c_.b(numerator.ToString());
        }
        else
        {
            exponent = c_.a("DIVISION", c_.b(numerator.ToString()), c_.b(denominator.ToString()));
        }

        node = c_.a("EXPONENTIATION", node, exponent);
        return node;
    }

    private MathNode a(MathNode product, MathNode factor)
    {
        if (product == null)
        {
            product = factor;
        }
        else
        {
            product = c_.a("MULTIPLICATION", product, factor);
        }

        return product;
    }

    private string a(double value)
    {
        var text = value.ToString(a(DisplayNumberFormat.DecimalPlaces.Value), CultureInfo.InvariantCulture);
        if (DisplayNumberFormat.DecimalPlaces == -1 && text.Contains("E"))
        {
            text = value.ToString(a(15), CultureInfo.InvariantCulture);
        }

        return text;
    }

    private string a(int places)
    {
        var format = "G";
        if (places == -1)
        {
            format = "R";
        }
        else if (DisplayNumberFormat.ShowTrailingDecimalZeros)
        {
            format = "0." + new string('0', places);
        }
        else
        {
            format = "0." + new string('#', places);
        }

        return format;
    }

    private MathNode c(double value, NumberFormat.RadixStyles? radix)
    {
        MathNode result;
        if (radix.HasValue && radix.GetValueOrDefault() == NumberFormat.RadixStyles.Decimal)
        {
            result = d(value);
        }
        else
        {
            result = c_.b(b(value, radix));
        }

        return result;
    }

    private string b(double value, NumberFormat.RadixStyles? radix)
    {
        switch (radix)
        {
            case NumberFormat.RadixStyles.Binary:
                return c(value, 2) + "b";
            case NumberFormat.RadixStyles.Octal:
                return c(value, 8) + "o";
            case NumberFormat.RadixStyles.Hexadecimal:
                return c(value, 16) + "h";
            default:
                DebugTools.FailAssertionDoNotThrow("RadixStyle is {0} and not recognized", radix);
                return null;
        }
    }

    private string c(double value, int radix)
    {
        var whole = Math.Truncate(value);
        var fraction = value - whole;
        var fractionText = a(fraction, radix);
        if (fractionText.Equals("1"))
        {
            whole++;
        }

        var wholeText = b(whole, radix);
        if (fractionText.IsNullOrEmpty() || fractionText.Length < 3)
        {
            return wholeText;
        }

        return wholeText + "." + fractionText.Substring(2);
    }

    private string b(double value, int radix)
    {
        var text = value.ToString(a(0), CultureInfo.InvariantCulture);
        var digits = new StringBuilder();
        var isNegative = text.IsNotEmpty() && text[0].Equals('-');
        if (isNegative)
        {
            text = XmlNodeToMathNodeTransform.RemoveMinusSignFromString(text);
        }

        var number = BigInteger.Parse(text);
        while (number > 0L)
        {
            var remainder = number % radix;
            digits.Insert(0, Convert.ToString((int)remainder, radix));
            number /= (BigInteger)radix;
        }

        var result = ((digits.Length > 0) ? digits.ToString() : "0");
        if (radix == 16 && result.IsNotEmpty() && char.IsLetter(result[0]))
        {
            result = "0" + result;
        }

        if (isNegative)
        {
            result = "-" + result;
        }

        return result;
    }

    private string a(double fraction, int radix)
    {
        var template = a(DisplayNumberFormat.DecimalPlaces.Value);
        var builder = new StringBuilder(template);
        var position = template.IndexOf('.') + 1;
        for (var place = 0; place < DisplayNumberFormat.DecimalPlaces; place++)
        {
            fraction *= (double)radix;
            var digit = (int)fraction;
            if (position < builder.Length)
            {
                builder[position++] = Convert.ToString(digit, radix)[0];
            }

            fraction -= (double)digit;
        }

        if ((int)(fraction * (double)radix) >= radix / 2)
        {
            builder = a(builder, radix);
        }

        if (builder[0] == '1')
        {
            return "1";
        }

        if (!DisplayNumberFormat.ShowTrailingDecimalZeros)
        {
            return builder.ToString().TrimEnd('0');
        }

        return builder.ToString();
    }

    private StringBuilder a(StringBuilder digits, int radix)
    {
        var carry = 1;
        var index = digits.Length - 1;
        while (index >= 0 && carry > 0)
        {
            if (digits[index] != '.')
            {
                var sum = Convert.ToInt32(digits[index].ToString(), radix) + carry;
                if (sum == radix)
                {
                    digits[index] = '0';
                    carry = 1;
                }
                else
                {
                    digits[index] = Convert.ToChar(Convert.ToString(sum, radix));
                    carry = 0;
                }
            }

            index--;
        }

        return digits;
    }

    private MathNode a(double value, NumberFormat.RadixStyles? radix)
    {
        switch (radix)
        {
            case NumberFormat.RadixStyles.Decimal:
                return e(value);
            case NumberFormat.RadixStyles.Binary:
                return a(value, radix, 2, "b");
            case NumberFormat.RadixStyles.Octal:
                return a(value, radix, 8, "o");
            case NumberFormat.RadixStyles.Hexadecimal:
                return a(value, radix, 16, "h");
            default:
                DebugTools.FailAssertionDoNotThrow("RadixStyle is {0} and not recognized", radix);
                return null;
        }
    }

    private MathNode a(double value, NumberFormat.RadixStyles? radix, int numberBase, string suffix)
    {
        if (!DisplayNumberFormat.ShouldBeDisplayedAsScientific(value))
        {
            return c(value, radix);
        }

        var exponent = 0;
        if (value != 0.0)
        {
            exponent = (int)Math.Floor(Math.Log(value, numberBase) / 1.0);
        }

        var exponentText = b(exponent, numberBase);
        var mantissa = value / Math.Pow(numberBase, exponent);
        var mantissaText = b(mantissa, radix);
        return a(mantissa, mantissaText, exponent, exponentText, suffix);
    }

    private MathNode a(double mantissa, string mantissaText, int exponent, string exponentText, string suffix)
    {
        var mantissaNode = c_.b(mantissaText);
        if (mantissa == 0.0)
        {
            return mantissaNode;
        }

        if (exponent == 0)
        {
            return mantissaNode;
        }

        if (exponent == 1)
        {
            return c_.a("MULTIPLICATION", mantissaNode, c_.b("10" + suffix));
        }

        MathNode power;
        if (exponent > 1)
        {
            power = c_.b(exponentText + suffix);
        }
        else
        {
            power = c_.a("NEGATION", c_.b(XmlNodeToMathNodeTransform.RemoveMinusSignFromString(exponentText) + suffix));
        }

        return c_.a("MULTIPLICATION", mantissaNode, c_.a("EXPONENTIATION", c_.b("10" + suffix), power));
    }
}
