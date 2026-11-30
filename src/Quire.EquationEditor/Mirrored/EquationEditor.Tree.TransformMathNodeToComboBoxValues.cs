using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree;

public static partial class TransformMathNodeToComboBoxValues
{
    // Mathcad's fat header for this method has no InitLocals flag (it has no locals).
    [System.Runtime.CompilerServices.SkipLocalsInit]
    public static IList<string> TransformToViewStrings(MathNode mathNode)
    {
        if (!(mathNode.DescriptorName == "MATRIX"))
        {
            return null;
        }

        return mathNode.Children?.Select((MathNode node) => node.TransformToValueViewString()).ToList();
    }

    public static bool CanTransform(MathNode mathNode, ComboBoxCellDataType? dataType)
    {
        if (mathNode == null)
        {
            return false;
        }

        bool result;
        if (mathNode.DescriptorName == "MATRIX")
        {
            result = mathNode.Children.All((MathNode node) => node.TransformToValueViewString() != null);
        }
        else
        {
            result = mathNode.TransformToViewStringByType(dataType) != null;
        }

        return result;
    }

    public static MathNode SExpressionToMathNode(string expr)
    {
        return global::Quire.EquationEditor.Tree.Transform.SExpressionToMathNodeTransform.Default.Transform(expr);
    }
}
