#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Native.PtcEquationEditor;
using Quire.Mirror;
using Quire.Undo;

namespace Quire.EquationEditor.Tree.Transform;

public partial class XmcdToMathNodeTransform
{
    public static readonly XmcdToMathNodeTransform Default = new XmcdToMathNodeTransform();

    [MirrorVerified("Release IL")]
    public XmcdToMathNodeTransform() : this(null, null) { }

    internal XmcdToMathNodeTransform(r factory, Dictionary<string, UnitDescriptor> units)
    {
        a_ = units ?? DefaultUnitDescriptorTable.Instance;
        b_ = factory ?? r.a_;
    }

    public MathNode Transform(string xmcdSnippet)
    {
        using (new CommandScope("throw away"))
        {
            var document = new XmlDocument();
            var namespaces = new XmlNamespaceManager(document.NameTable);
            namespaces.AddNamespace("ml", "foo");
            namespaces.AddNamespace("u", "bar");
            var context = new XmlParserContext(null, namespaces, "en", XmlSpace.None);
            using (var reader = new XmlTextReader(xmcdSnippet, XmlNodeType.Element, context))
            {
                document.Load(reader);
            }

            return g(document.FirstChild);
        }
    }

    [MirrorVerified("Release IL")]
    public MathNode Transform(XmlNode node) => g(node);

    private MathNode g(XmlNode node)
    {
        switch (node.LocalName)
        {
            case "unitedValue":
                return f(node);
            case "real":
                return a(node, false);
            case "imag":
                return a(node, true);
            case "complex":
                return e(node);
            case "str":
            {
                var result = b_.a("STRING", Array.Empty<MathNode>());
                result.NodeInfo.SetValue(node.InnerText);
                return result;
            }
            case "unitMonomial":
                return BuildUnitMonomial(node);
            case "matrix":
                return d(node);
            default:
                return b_.c();
        }
    }

    private MathNode f(XmlNode node)
    {
        var scale = b_.a("SCALE", Array.Empty<MathNode>());
        var value = g(node.ChildNodes[0]);
        var unit = g(node.ChildNodes[1]);
        if (value.Precedence < scale.Precedence && !value.IsFullContainer)
        {
            var parentheses = b_.a();
            MathNode.Utilities.InsertAsParent(value, parentheses, 0);
            value = parentheses;
        }

        scale[0] = value;
        scale[1] = unit;
        return scale;
    }

    private MathNode a(XmlNode node, bool imaginary)
    {
        var text = node.InnerText;
        if (text.StartsWith("-"))
        {
            return b_.a("NEGATION", a(text.Substring(1), imaginary));
        }

        return a(text, imaginary);
    }

    private MathNode a(string text, bool imaginary)
    {
        if (imaginary)
        {
            text += "i";
        }

        var result = b_.b(text);
        if (!result.IsValid)
        {
            result = b_.a("EVALUATION_RESULT", Array.Empty<MathNode>());
        }

        result.NodeInfo.SetValue(text);
        return result;
    }

    private MathNode e(XmlNode node)
    {
        if (node.ChildNodes.Count == 1)
        {
            return g(node.ChildNodes[0]);
        }

        var real = g(node.ChildNodes[0]);
        var imaginary = g(node.ChildNodes[1]);
        if (imaginary.DescriptorName == "NEGATION")
        {
            return b_.a("SUBTRACTION", real, imaginary[0]);
        }

        return b_.a("ADDITION", real, imaginary);
    }

    private MathNode d(XmlNode node)
    {
        int rows = int.Parse(node.Attributes["rows"].Value, CultureInfo.InvariantCulture);
        int columns = int.Parse(node.Attributes["cols"].Value, CultureInfo.InvariantCulture);
        var childNodes = node.ChildNodes;
        var list = new List<MathNode>();
        foreach (XmlNode item in childNodes)
        {
            list.Add(g(item));
        }

        var children = new MathNode[list.Count];
        for (int i = 0; i < children.Length; i++)
        {
            children[a(i, rows, columns)] = list[i];
        }

        return b_.a(rows, columns, children);
    }

    private static int a(int index, int rows, int columns)
    {
        int row = index % rows;
        int column = index / rows;
        return row * columns + column;
    }

    private MathNode c(XmlNode node)
    {
        var unit = node.Attributes["unit"].Value;
        var symbol = a_[unit].Symbol;
        var result = b_.a("IDENTIFIER", Array.Empty<MathNode>());
        var info = (IdentifierNodeInfo)result.NodeInfo;
        info.Value = symbol;
        info.IdLabel = IdLabels.Unit;
        return result;
    }

    public MathNode BuildUnitMonomial(XmlNode unitMonomial)
    {
        MathNode numerator = null;
        MathNode denominator = null;
        foreach (XmlNode child in unitMonomial.ChildNodes)
        {
            int numeratorPower = a(child);
            int denominatorPower = b(child);
            int magnitude = Math.Abs(numeratorPower);
            var unit = c(child);
            if (magnitude != 1 || denominatorPower != 1)
            {
                unit = a(unit, magnitude, denominatorPower);
            }

            // Mathcad stores the comparison in a bool first, which compiles to clt/brfalse instead of bge.
            bool negative = numeratorPower < 0;
            if (negative)
            {
                denominator = a(denominator, unit);
            }
            else
            {
                numerator = a(numerator, unit);
            }
        }

        numerator = numerator ?? b_.b("1");
        if (denominator == null)
        {
            return numerator;
        }

        return b_.a("DIVISION", numerator, denominator);
    }

    private MathNode a(MathNode unit, int numerator, int denominator)
    {
        MathNode power;
        if (denominator == 1)
        {
            power = b_.b(numerator.ToString());
        }
        else
        {
            power = b_.a("DIVISION", b_.b(numerator.ToString()), b_.b(denominator.ToString()));
        }

        unit = b_.a("EXPONENTIATION", unit, power);
        return unit;
    }

    [MirrorVerified("Release IL")]
    private int b(XmlNode xmlNode) => a(xmlNode, "power-denominator", 1);

    [MirrorVerified("Release IL")]
    private int a(XmlNode xmlNode) => a(xmlNode, "power-numerator", 1);

    private MathNode a(MathNode product, MathNode factor)
    {
        if (product == null)
        {
            product = factor;
        }
        else
        {
            product = b_.a("MULTIPLICATION", product, factor);
        }

        return product;
    }

    private int a(XmlNode node, string name, int defaultValue)
    {
        int result;
        var attribute = node.Attributes[name];
        if (attribute == null || !int.TryParse(attribute.Value, out result))
        {
            result = defaultValue;
        }

        return result;
    }
}
