#nullable disable
using System.Linq;
using Quire.Controls.Core;
using Quire.Core;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree;

public static partial class MathNodeToStringTransformer
{
    [MirrorName("a")]
    private const string a_ = "NaN";

    [MirrorName("b")]
    private const string b_ = "i";

    private const string c = "j";

    private static bool b(MathNode node)
    {
        if (node != null && node.DescriptorName == "IDENTIFIER" && node.NodeInfo is IdentifierNodeInfo identifier)
        {
            return identifier.ValueSExpression == a_;
        }
        return false;
    }

    private static bool a(string text)
    {
        if (text.IsNotEmpty())
        {
            if (!text.EndsWith(b_))
            {
                return text.EndsWith(c);
            }
            return true;
        }
        return false;
    }

    private static bool a(MathNode node, ComboBoxCellDataType? dataType)
    {
        return dataType switch
        {
            ComboBoxCellDataType.Titles => node != null && node.DescriptorName == "STRING",
            ComboBoxCellDataType.Units => (node != null && node.DescriptorName == "IDENTIFIER") || (node != null && node.DescriptorName == "NUMERIC") || (node != null && node.DescriptorName == "STRING"),
            ComboBoxCellDataType.Values => (node != null && node.DescriptorName == "NUMERIC") || (node != null && node.DescriptorName == "STRING") || b(node),
            _ => false,
        };
    }

    private static string a(MathNode node, ComboBoxCellDataType? dataType, bool isNegated = false, bool isSubtrahend = false)
    {
        if (node == null || !dataType.HasValue)
        {
            return null;
        }

        // Mathcad keeps each case-section local in its own slot; declaring them up front stops Roslyn from reusing slots.
        string result = string.Empty;
        string text;
        string text3;
        string text6;
        string text7;
        string text4;
        string text5;
        if (node.ChildCount == 0 && node.CarriesValue)
        {
            text = null;
            if (a(node, dataType))
            {
                text = node.NodeInfoValueAsString;
            }

            result = (text != null && ((a(text) && !isNegated) || !isSubtrahend)) ? text : null;
        }
        else
        {
            switch (node.DescriptorName)
            {
                case "NEGATION":
                {
                    text3 = a(node.Children.First(), dataType, isNegated);
                    result = (text3 != null) ? (node.Descriptor.OperatorVisualRepresentation + text3) : null;
                    break;
                }
                case "SUBTRACTION":
                case "ADDITION":
                {
                    text6 = a(node.Children.First(), dataType, isNegated: true);
                    text7 = a(node.Children.Last(), dataType, isNegated: false, isSubtrahend: true);
                    result = (text6 != null && text7 != null) ? (text6 + node.Descriptor.OperatorVisualRepresentation + text7) : null;
                    break;
                }
                case "DIVISION":
                {
                    text4 = a(node.Children.First(), dataType, false, false);
                    text5 = a(node.Children.Last(), dataType, false, false);
                    result = (text4 != null && text5 != null) ? (text4 + node.Descriptor.OperatorVisualRepresentation + text5) : null;
                    break;
                }
                case "MULTIPLICATION":
                {
                    if (dataType == ComboBoxCellDataType.Titles)
                    {
                        result = null;
                        break;
                    }
                    {
                        string text2 = a(node, out var isImaginary);
                        result = (!isImaginary || !isNegated) ? text2 : null;
                    }
                    break;
                }
                default:
                    result = null;
                    break;
                case "PLACEHOLDER":
                    break;
            }
        }

        return result;
    }

    [MirrorStub]
    [MirrorBlocked("Re-verified with scratch builds: the guard-form and nested-form early exits both differ from Mathcad's single ldnull/ret site and its DevAssert condition layout")]
    private static string a(MathNode node, out bool hasImaginarySuffix) => throw MirrorStub.NotImplemented();

    private static (string value, bool isNegative, string imaginarySuffix) a(MathNode node)
    {
        (string, bool, string) result;
        result.Item2 = node.DescriptorName == "NEGATION";
        MathNode mathNode = result.Item2 ? node.Children[0] : node;
        string text = mathNode.ChildCount == 0 && mathNode.CarriesValue ? mathNode.NodeInfoValueAsString : null;
        bool flag = text.IsNotEmpty() && a(text);
        result.Item3 = flag ? text[text.Length - 1].ToString() : string.Empty;
        result.Item1 = flag ? text.Remove(text.Length - 1) : text;
        return result;
    }

    public static string TransformToTitleViewString(this MathNode mathNode)
    {
        return a(mathNode, ComboBoxCellDataType.Titles, false, false);
    }

    public static string TransformToUnitViewString(this MathNode mathNode)
    {
        return a(mathNode, ComboBoxCellDataType.Units, false, false);
    }

    public static string TransformToValueViewString(this MathNode mathNode)
    {
        return a(mathNode, ComboBoxCellDataType.Values, false, false);
    }

    [MirrorVerified("Release IL")]
    public static string TransformToViewStringByType(this MathNode mathNode, Nullable<ComboBoxCellDataType> dataType) => a(mathNode, dataType, false, false);
}
