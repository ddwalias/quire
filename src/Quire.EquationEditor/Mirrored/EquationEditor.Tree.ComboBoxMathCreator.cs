using Quire.Controls.Core;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree;

public partial class ComboBoxMathCreator
{
    public static readonly ComboBoxMathCreator Default = new ComboBoxMathCreator(new StringToComboBoxMathTransformer());

    private readonly IStringToComboBoxMathTransformer a;

    public ComboBoxMathCreator(IStringToComboBoxMathTransformer transformer)
    {
        a = transformer;
    }

    public MathNode CreateStringMathNode(string value) => a.TransformStringMathNode(value);

    public MathNode CreateValueMath(string value) => a.TransformStringToNumericMathTree(value, true) ?? CreateStringMathNode(value);

    public MathNode CreateUnitMath(string value)
    {
        MathNode mathNode = a.TransformStringToNumericMathTree(value, parseNaNs: false) ?? (r.a_.b(value.Trim()) is MathNode mathNode2 && (mathNode2.DescriptorName == "IDENTIFIER" || mathNode2.DescriptorName == "PLACEHOLDER") ? mathNode2 : CreateStringMathNode(value));
        if (mathNode?.NodeInfo is IdentifierNodeInfo identifierNodeInfo)
        {
            identifierNodeInfo.IdLabel = IdLabels.Unit;
        }
        return mathNode;
    }
}
