#nullable disable
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using Quire.EquationEditor;
using Quire.EquationEditor.Tree.Parsing;
using Quire.Controls.Core;
using Quire;
using Quire.Mirror;
using System.Collections.Generic;

namespace Quire.Native.PtcEquationEditor;

internal partial class j
{
    [MirrorName("a")]
    private readonly IVisualFactory a__;

    private readonly Dictionary<string, DelegateFunction0<IVisualMathNode>> b;

    private readonly Dictionary<string, a_> c;

    private readonly Dictionary<string, DelegateFunction1<IVisualMathNode, MathNode>> d;

    private readonly IEquationEditorSettings e;

    private static IFrameworkElementFacade f;

    public j(IVisualFactory visualFactory, IEquationEditorSettings settings)
    {
        a__ = visualFactory;
        e = settings;
        Dictionary<string, DelegateFunction0<IVisualMathNode>> nodeFactories = new();
        nodeFactories.Add("PLACEHOLDER", a__.CreatePlaceholderNode);
        nodeFactories.Add("RPLACEHOLDER", a__.CreatePlaceholderNode);
        nodeFactories.Add("RESULT", a__.CreateEmptyEvalResult);
        nodeFactories.Add("EMPTY_FUNCTION_NAME", a__.CreatePlaceholderNode);
        nodeFactories.Add("IDENTIFIER", a__.CreateIdNode);
        nodeFactories.Add("NUMERIC", a__.CreateNumericNode);
        nodeFactories.Add("STRING", a__.CreateStringNode);
        nodeFactories.Add("ComboBoxControl", a__.CreateComboBoxControl);
        nodeFactories.Add("DIVISION", a__.CreateDivNode);
        nodeFactories.Add("EXPONENTIATION", a__.CreateExponentNode);
        nodeFactories.Add("MATRIX_INDEX", a__.CreateSubscriptNode);
        nodeFactories.Add("MATRIX_TRANSPOSE", a__.CreateTransposeNode);
        nodeFactories.Add("MATRIX_ROW", a__.CreateMatrixRowNode);
        nodeFactories.Add("MATRIX_COLUMN", a__.CreateMatrixColNode);
        nodeFactories.Add("MATRIX_ROW_CONTENT", a__.CreateMatrixRowContentNode);
        nodeFactories.Add("MATRIX_COLUMN_CONTENT", a__.CreateMatrixColContentNode);
        nodeFactories.Add("GROUPING", a__.CreateGroupingNode);
        nodeFactories.Add("ABSOLUTEVALUE", a__.CreateAbsoluteValueNode);
        nodeFactories.Add("DETERMINANT", a__.CreateDeterminate);
        nodeFactories.Add("NTHROOT", a__.CreateNthRootNode);
        nodeFactories.Add("EVALUATION", a__.CreateEvaluationNode);
        nodeFactories.Add("DEFINITION", a__.CreateDefinitionNode);
        nodeFactories.Add("SYMBOLIC_EVALUATION", a__.CreateSymbolicEvaluationNode);
        nodeFactories.Add("SYMBOLIC_KEYWORD_STACK", a__.CreateSymKeywordStackNode);
        nodeFactories.Add("EVALUATION_RESULT", a__.CreateTextNode);
        nodeFactories.Add("ARGUMENT_LIST", a__.CreateGroupingNode);
        nodeFactories.Add("ARGUMENT_SEPARATOR", a__.CreateArgSeparatorNode);
        nodeFactories.Add("APPLY", a__.CreateApply);
        nodeFactories.Add("FUNCTION_DEFINITION", a__.CreateApply);
        nodeFactories.Add("MATRIX", a__.CreateMatrixNode);
        nodeFactories.Add("COLLAPSED_MATRIX", a__.CreateCollapsedMatrixNode);
        nodeFactories.Add("SPEC_TABLE_SCALING_CELL", a__.CreateGroupingNode);
        nodeFactories.Add("INTEGRAL", a__.CreateIntegralNode);
        nodeFactories.Add("DERIVATIVE", a__.CreateDerivativeNode);
        nodeFactories.Add("PARTIAL_DERIVATIVE", a__.CreatePartialDerivativeNode);
        nodeFactories.Add("SUMMATION", a__.CreateSummationNode);
        nodeFactories.Add("PRODUCT", a__.CreateProductNode);
        nodeFactories.Add("STEPRANGE", a__.CreateStepRangeNode);
        nodeFactories.Add("VECTORIZATION", a__.CreateVectorizationNode);
        nodeFactories.Add("CONJUGATE", a__.CreateConjugateNode);
        nodeFactories.Add("LIMIT", a__.CreateLimitNode);
        nodeFactories.Add("GRADIENT", a__.CreateGradientNode);
        nodeFactories.Add("PROGRAM", a__.CreateProgramNode);
        nodeFactories.Add("WHILE_LOOP", a__.CreateWhileLoopNode);
        nodeFactories.Add("FOR_LOOP", a__.CreateForLoopNode);
        nodeFactories.Add("BODY", a__.CreateBodyNode);
        nodeFactories.Add("BREAK", a__.CreateBreakNode);
        nodeFactories.Add("CONTINUE", a__.CreateContinueNode);
        nodeFactories.Add("RETURN", a__.CreateReturnNode);
        nodeFactories.Add("TRY", a__.CreateTryNode);
        nodeFactories.Add("LIMIT_SIDE", a__.CreateLimitSideNode);
        b = nodeFactories;
        d = new Dictionary<string, DelegateFunction1<IVisualMathNode, MathNode>>
        {
            { "IF", a__.CreateIfNode },
            { "LB_ADDITION", a__.CreateBiLinearBinaryNode },
            { "LB_SUBTRACTION", a__.CreateBiLinearBinaryNode },
            { "LB_MULTIPLICATION", a__.CreateBiLinearBinaryNode },
            { "LB_INLINE_DIVISION", a__.CreateBiLinearBinaryNode },
            { "ScriptableControl", a__.CreateInputControl }
        };
        Dictionary<string, a_> symbolMargins = new();
        foreach (MathNodeDescriptor descriptor in DefaultDescriptorTable.Default.Values)
        {
            if (descriptor.OperatorSymbol.HasValue && !d.ContainsKey(descriptor.DescriptorName))
            {
                symbolMargins.Add(descriptor.DescriptorName, new a_(descriptor.OperatorSymbol.Value, descriptor.OperatorSymbolMargin));
            }
        }
        c = symbolMargins;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL park after five measured forms: direct branch assignments, both ternary branch orders, explicit temporary, and as/is outfix checks. Roslyn either removes the binary-node temporary or assigns it after the outfix temporaries, changing the switch merge.")]
    private IVisualMathNode a(MathNode node, IDictionary<MathNode, IVisualMathNode> modelToViewMap, IMathFormat mathFormat, bool overrideLabelColor, object labelIdFormatDictionary) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    partial struct a_
    {
        [MirrorVerified("Release IL")]
        public readonly char a;

        [MirrorVerified("Release IL")]
        public readonly SymbolMargin b;

        [MirrorVerified("Release IL")]
        public a_(char symbol, SymbolMargin symbolMargin)
        {
            a = symbol;
            b = symbolMargin;
        }
    }
}
