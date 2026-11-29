#nullable disable
using System.Linq;
using Quire.Controls.Core;
using Quire.Core;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree;

public static partial class MathNodeToStringTransformer
{
    [MirrorName("a")]
    private const string NaN = "NaN";

    [MirrorName("b")]
    private const string ImaginaryUnitI = "i";

    private const string ImaginaryUnitJ = "j";

    private static bool b(MathNode node)
    {
        if (node != null && node.DescriptorName == "IDENTIFIER" && node.NodeInfo is IdentifierNodeInfo identifier)
        {
            return identifier.ValueSExpression == NaN;
        }
        return false;
    }

    private static bool a(string text)
    {
        if (text.IsNotEmpty())
        {
            if (!text.EndsWith(ImaginaryUnitI))
            {
                return text.EndsWith(ImaginaryUnitJ);
            }
            return true;
        }
        return false;
    }

    [MirrorStub]
    [MirrorBlocked("Switch on a nullable enum stores GetValueOrDefault in a different local slot than Roslyn emits")]
    private static bool a(MathNode node, ComboBoxCellDataType? dataType) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Case-section locals and the string switch temp take different local slots than Roslyn emits")]
    private static string a(MathNode node, ComboBoxCellDataType? dataType, bool isNegated = false, bool isSubtrahend = false) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Mathcad uses long-form branch to the null return, which Roslyn does not emit for this layout")]
    private static string a(MathNode node, out bool hasImaginarySuffix) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Mathcad initializes the tuple local with initobj before the first use, which Roslyn elides for this assignment")]
    private static (string value, bool isNegative, string imaginarySuffix) a(MathNode node) => throw MirrorStub.NotImplemented();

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
