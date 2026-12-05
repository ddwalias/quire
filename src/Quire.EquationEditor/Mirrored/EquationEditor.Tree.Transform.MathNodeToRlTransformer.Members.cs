using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Quire.Controls.Core;
using Quire.Core;
using Quire.Matrices;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Transform;

public partial class MathNodeToRlTransformer
{
    protected readonly Stack<string> ac = new Stack<string>();

    private readonly Dictionary<string, PositionsToLabel> ad = new Dictionary<string, PositionsToLabel>
    {
        {
            "FUNCTION_DEFINITION",
            new PositionsToLabel(new int[2] { 0, 1 }, j__)
        },
        {
            "DEFINITION",
            new PositionsToLabel(new int[1], j__)
        },
        {
            "GLOBAL_DEFINITION",
            new PositionsToLabel(new int[1], j__)
        },
        {
            "LOCAL_ASSIGNMENT",
            new PositionsToLabel(new int[1], j__)
        },
        {
            "DERIVATIVE",
            new PositionsToLabel(new int[1], j__)
        },
        {
            "PARTIAL_DERIVATIVE",
            new PositionsToLabel(new int[1], j__)
        },
        {
            "INTEGRAL",
            new PositionsToLabel(new int[1] { 3 }, j__)
        },
        {
            "FOR_LOOP",
            new PositionsToLabel(new int[1], j__)
        }
    };

    [System.Runtime.CompilerServices.SkipLocalsInit]
    static MathNodeToRlTransformer()
    {
        a__ = new r(DefaultDescriptorTable.Default, "PLACEHOLDER", "GROUPING");
        b__ = "ui_result";
        c__ = "ui_scale";
        d__ = "*";
        e__ = "(define {0} {1})";
        f__ = "(eval_range_loops {0})";
        g__ = "(define-eval:0x{0:x8} {1} {2}{3})";
        h__ = "(op_apply:0x{1:x8} {2} {3})";
        i__ = (string)new IdLabelToStringConverter().Convert(IdLabels.Variable, typeof(string), null, null);
        j__ = i__;
        t_ = new string[5] { "numol", "genfit", "maximize", "minimize", "polyroots" };
        u_ = new Dictionary<string, int>
        {
            { "", 0 },
            { "autoSelect-adaptive", 0 },
            { "autoSelect-infiniteLimit", 0 },
            { "romberg", 1 },
            { "adaptive", 2 },
            { "infiniteLimit", 3 },
            { "singularEndpoint", 4 }
        };
        v_ = new Dictionary<string, int>
        {
            { "", 0 },
            { "polynomial", 1 },
            { "centralDifferences", 2 },
            { "5PointDifferences", 3 }
        };
        w_ = new Dictionary<string, int>
        {
            { "", 0 },
            { "levenbergMarquardt", 1 }
        };
        x_ = new Dictionary<string, int>
        {
            { "", 0 },
            { "companionMatrix", 1 }
        };
        y_ = new Dictionary<string, string>
        {
            { "", "smart" },
            { "autoSelect-linear", "smart" },
            { "autoSelect-nonlinearLevenbergMarquardt", "smart" },
            { "autoSelect-nonlinearConjugateGradient", "smart" },
            { "autoSelect-nonlinearInteriorPoint", "smart" },
            { "autoSelect-nonlinearActiveSet", "smart" },
            { "linear", "linear" },
            { "nonlinearLevenbergMarquardt", "levmar" },
            { "nonlinearConjugateGradient", "conjgrad" },
            { "nonlinearSQP", "sqp" },
            { "nonlinearInteriorPoint", "interpoint" },
            { "nonlinearActiveSet", "activeset" }
        };
        z_ = new Dictionary<string, string>
        {
            { "multiStart", "mstart" },
            { "optimize", "optim" }
        };
        Default = new MathNodeToRlTransformer();
    }

    protected string LabelForNoLabel => a();

    // Mathcad's LabelForNoLabel getter is the method a.
    protected string a()
    {
        if (ac.Count > 0)
        {
            return ac.Peek();
        }

        return string.Empty;
    }

    private static string d(string text)
    {
        text = text.Replace("\\", "\\\\");
        text = text.Replace("\"", "\\\"");
        return text;
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad concatenates four object operands through String.Concat(ReadOnlySpan<object>) over an InlineArray4; Roslyn lowers the same four operands to Concat(object, object, object, object)")]
    public static string EscapeIdentifier(string oldVal) => throw MirrorStub.NotImplemented();

    public static string UnescapeIdentifier(string oldVal)
    {
        var text = "";
        var length = oldVal.Length;
        for (var index = 0; index < length; index++)
        {
            var ch = oldVal[index];
            if (ch == '_')
            {
                if (index + 3 >= length || oldVal[index + 3] != '_' || !Uri.IsHexDigit(oldVal[index + 1]) || !Uri.IsHexDigit(oldVal[index + 2]))
                {
                    return oldVal;
                }

                // Mathcad boxes the char through string.Concat(object, object).
                text = string.Concat(text, (object)Convert.ToChar(int.Parse(oldVal.Substring(index + 1, 2), NumberStyles.HexNumber)));
                index += 3;
            }
            else
            {
                text = string.Concat(text, (object)ch);
            }
        }

        return text;
    }

    internal static string c(string text)
    {
        if (text.StartsWith("op_"))
        {
            return text;
        }

        return UnescapeIdentifier(text.StartsWith("mc_") ? text.Remove(0, "mc_".Length) : text);
    }

    private static Dictionary<string, string> b()
    {
        var dictionary = new Dictionary<string, string> { { "RESULT", string.Empty } };
        foreach (var descriptor in DefaultDescriptorTable.Default.Values)
        {
            if (!string.IsNullOrEmpty(descriptor.RLFormat))
            {
                dictionary.Add(descriptor.DescriptorName, descriptor.RLFormat);
            }
        }

        return dictionary;
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private static Dictionary<string, DelegateFunction1<string, MathNode>> a(MathNodeToRlTransformer transformer)
    {
        return new Dictionary<string, DelegateFunction1<string, MathNode>>
        {
            { "DEFINITION", transformer.aa },
            { "GLOBAL_DEFINITION", transformer.y },
            { "LOCAL_ASSIGNMENT", transformer.z },
            { "DERIVATIVE", transformer.t },
            { "PARTIAL_DERIVATIVE", transformer.u },
            { "INTEGRAL", transformer.s },
            { "MATRIX", transformer.e },
            { "RSCALE", transformer.x },
            { "SYMBOLIC_KEYWORD_STACK", transformer.d },
            { "SUMMATION", transformer.w },
            { "PRODUCT", transformer.v },
            { "NTHROOT", transformer.q },
            { "APPLY", transformer.m },
            { "MATRIX_INDEX", transformer.p },
            { "MATRIX_ROW", transformer.n },
            { "MATRIX_COLUMN", transformer.o },
            { "PROGRAM", transformer.c },
            { "BODY", transformer.c },
            { "IF", transformer.b },
            { "GREATER_THAN", transformer.a },
            { "LESS_THAN", transformer.a },
            { "GREATER_THAN_OR_EQUAL_TO", transformer.a },
            { "LESS_THAN_OR_EQUAL_TO", transformer.a },
            { "EQUAL_TO", transformer.a },
            { "NOT_EQUAL_TO", transformer.a },
            { "LIMIT", transformer.r },
            { "ComboBoxControl", transformer.j },
            { "ScriptableControl", transformer.i },
            { "GRADIENT", transformer.g }
        };
    }

    public MathNodeToRlTransformer()
    {
        aa_ = b();
        ab = a(this);
        ac.Push(d__);
    }

    public MathNodeToRlTransformer(Dictionary<string, string> nodeNameToRlFormat, Dictionary<string, DelegateFunction1<string, MathNode>> specialCaseMap)
    {
        aa_ = nodeNameToRlFormat;
        ab = specialCaseMap;
        ac.Push(d__);
    }

    public string ApplyRlParams(string rl, MathNodeToRlTransformerParams rlParams)
    {
        rl = rl.Replace("{mc_script}{VARIABLE}", rlParams.HasError ? "nil" : "mc_script{VARIABLE}");
        return rl.Replace("{HANDLE}", rlParams.Handle.ToString());
    }

    public static int GetRlCount(MathNode rootNode)
    {
        var evaluationNodes = MathNode.Utilities.GetEvaluationNodes(rootNode);
        if (evaluationNodes == null)
        {
            return 1;
        }

        var evaluationCount = evaluationNodes.Last().DescriptorName == "EVALUATION" ? 1 : 0;
        var otherCount = evaluationNodes.Count - evaluationCount;
        var isDefinition = rootNode.DescriptorName == "DEFINITION";
        var isFunctionDefinition = isDefinition && rootNode[0].DescriptorName == "FUNCTION_DEFINITION";
        return 1 + otherCount + evaluationCount * (3 + ((isDefinition && !isFunctionDefinition) ? 1 : 0)) + (isFunctionDefinition ? 1 : 0) + ((isDefinition && !isFunctionDefinition && otherCount > 0) ? 1 : 0);
    }

    private static IDictionary<MathNode, int> a(IList<MathNode> evaluationNodes)
    {
        if (evaluationNodes == null || evaluationNodes.Count < 1)
        {
            return null;
        }

        var equationRootNode = evaluationNodes[0].EquationRootNode;
        var dictionary = new Dictionary<MathNode, int>(evaluationNodes.Count);
        var isDefinition = equationRootNode.DescriptorName == "DEFINITION";
        var isFunctionDefinition = isDefinition && equationRootNode[0].DescriptorName == "FUNCTION_DEFINITION";
        var isGlobalFunctionDefinition = equationRootNode.DescriptorName == "GLOBAL_DEFINITION" && equationRootNode[0].DescriptorName == "FUNCTION_DEFINITION";
        var startsSymbolic = evaluationNodes.First().DescriptorName == "SYMBOLIC_EVALUATION";
        var endsWithEvaluation = evaluationNodes.Last().DescriptorName == "EVALUATION";
        var endsWithControl = evaluationNodes.Last().DescriptorName == "ScriptableControl";
        var firstRl = 1 + (isFunctionDefinition ? 1 : 0) + (((isDefinition && !isFunctionDefinition) & startsSymbolic) ? 1 : 0) + ((isGlobalFunctionDefinition & startsSymbolic) ? 1 : 0);
        var index = 0;
        var rlIndex = firstRl;
        while (index < evaluationNodes.Count && evaluationNodes[index].DescriptorName == "SYMBOLIC_EVALUATION")
        {
            dictionary.Add(evaluationNodes[index++], rlIndex++);
        }

        if (endsWithEvaluation)
        {
            dictionary.Add(evaluationNodes[index], rlIndex + 2);
        }

        if (endsWithControl)
        {
            dictionary.Add(evaluationNodes[index], rlIndex);
        }

        return dictionary;
    }

    protected MathNode a(object value)
    {
        if (value == null)
        {
            return a__.a("PLACEHOLDER", Array.Empty<MathNode>());
        }

        var info = new StringValueNodeInfo
        {
            Value = value.ToString()
        };
        if (double.TryParse(value.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out _))
        {
            return a__.b("NUMERIC", info);
        }

        return a__.b("STRING", info);
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public void Transform(MathNode node, IList<string> rlList)
    {
        if (node.DescriptorName == "ScriptableControl" || (node.ChildCount > 1 && node.Children[1].DescriptorName == "ScriptableControl"))
        {
            rlList.Add(string.Format("(fragment {0})", string.Format("(subscript:0x{0:x8}", 1) + " " + string.Format("mc_script{{*}}:0x{0:x8}", 2) + " " + string.Format("(string \"out\"{{}}:0x{0:x8}))", 3)));
        }
    }

    private string a(MathNode node, string format, IDictionary<string, PositionsToLabel> specialCaseForNoLabel = null)
    {
        var values = new List<object>();
        if (!node.CarriesValue)
        {
            values.Add(string.Empty);
        }
        else if (node.IsLiteral)
        {
            var text = node.NodeInfoValueAsString;
            if (l__)
            {
                var trimmed = text.Trim();
                text = trimmed.IsWrappedWithQuotes(StringExtension.QuotesType.Any) ? trimmed.Substring(1, trimmed.Length - 2) : text;
            }

            values.Add(d(text));
        }
        else
        {
            values.Add(EscapeIdentifier(node.NodeInfoValueAsString) + GetLabelRLSuffix(node));
        }

        values.Add(node.RLID);
        foreach (var child in node.Children)
        {
            values.Add(Transform(child, specialCaseForNoLabel));
        }

        return string.Format(format, values.ToArray());
    }

    private string d(MathNode node, string label)
    {
        ac.Push(label);
        var result = Transform(node);
        ac.Pop();
        return result;
    }

    [MirrorVerified("Release IL")]
    public string GetLabelRLSuffix(MathNode node) => GetLabelRLSuffix(node, a());

    private string c(MathNode node, string body)
    {
        string unused;
        return a(node, body, out unused);
    }

    private string a(MathNode node, string body, out string result)
    {
        DebugTools.DevAssert(node.DescriptorName == "FUNCTION_DEFINITION", null);
        var child = node[1];
        result = Transform(child);
        return string.Format(aa_[node.DescriptorName], node.RLID, result, body);
    }

    private bool a(IList<MathNode> evaluationNodes, bool isWithinSolveBlock)
    {
        if (isWithinSolveBlock && evaluationNodes.IsNotEmpty() && evaluationNodes.Count > 1 && evaluationNodes[1].DescriptorName == "EVALUATION")
        {
            var evaluationCount = evaluationNodes.Last().DescriptorName == "EVALUATION" ? 1 : 0;
            if (evaluationNodes.Count - evaluationCount == 1 && evaluationCount == 1)
            {
                return true;
            }
        }

        return false;
    }

    [MirrorVerified("Release IL")]
    private IEnumerable<string> a(IList<MathNode> evaluationNodes, MathNode node, int index, string variable, bool isWithinSolveBlock = false)
    {
        string resultName = string.Format("{0}{1}", b__, index);
        string text;
        var lines = new List<string>(4);
        MathNode first = node[0];
        if (node.DescriptorName == "ScriptableControl")
        {
            if (((IInputScriptableWithInputNodeInfo)node.NodeInfo).IsInputsExists)
            {
                text = string.Format("(fragment {0})", string.Concat(new[]
                {
                    string.Format("(define:0x{0:x8}", 1), " ",
                    string.Format("(subscript:0x{0:x8}", 2), " ",
                    string.Format("mc_script{{VARIABLE}}:0x{0:x8}", 3), " ",
                    string.Format("(string \"input\"{{}}:0x{0:x8})", 4),
                })) + string.Format(" {0}))", h(node));
                lines.Add(text);
            }

            return lines;
        }

        if (first.IsEvaluation)
        {
            if (node.DescriptorName == "EVALUATION")
            {
                text = string.Format("(progn:0x{0:x8} ,%-)", 65535u);
            }
            else
            {
                text = string.Format("{0}{1}", b__, index - 1);
            }
        }
        else
        {
            text = Transform(first, (IDictionary<string, PositionsToLabel>)null);
            if (node.EquationRootNode.DescriptorName != "DEFINITION")
            {
                text = string.Format(f__, text);
            }
            else if (variable != null && node.DescriptorName == "SYMBOLIC_EVALUATION")
            {
                lines.Add(string.Format("(%undefine-subscripts {0})", variable));
            }
        }

        if (node.DescriptorName == "SYMBOLIC_EVALUATION")
        {
            MathNode symbolic = node[1];
            lines.Add(string.Format("(define-only-symbolic:0x{0:x8} {1} {2} {3})", node.RLID, resultName, text, Transform(symbolic, (IDictionary<string, PositionsToLabel>)null)));
            if (a(evaluationNodes, isWithinSolveBlock))
            {
                lines.Add(ae);
            }

            return lines;
        }

        string label = variable ?? resultName;
        lines.Add(string.Format(e__, label, text));
        string value = Transform(node[1], (IDictionary<string, PositionsToLabel>)null).Trim();
        string scale;
        if (string.IsNullOrEmpty(value))
        {
            if (!a(evaluationNodes, isWithinSolveBlock))
            {
                lines.Add("nil");
            }

            scale = string.Empty;
        }
        else
        {
            value = a(variable, value);
            lines.Add(string.Format(e__, c__, value));
            scale = c__;
        }

        if (variable != null)
        {
            lines.Add(string.Format("(eval:0x{0:x8} (numeric (eval_range_loops {1})) {2})", node.RLID, variable, scale));
        }
        else
        {
            lines.Add(string.Format("(eval:0x{0:x8} (numeric {1}) {2})", node.RLID, resultName, scale));
        }

        if (variable != null)
        {
            string bindings = string.Format("(%bindings-range-looped {0})", variable);
            lines.Add(string.Format("(eval:0x{0:x8} (numeric {1}) {2})", node.RLID, bindings, scale));
        }

        return lines;
    }

    private static string a(string variable, string rl)
    {
        if (variable.IsNullOrEmpty() || rl.IsNullOrEmpty())
        {
            return rl;
        }

        // Mathcad declares the result ahead of the variable list, so it takes local slot 0.
        string text;
        var variables = b(variable);
        text = variables != null && variables.IsNotEmpty() ? a(variables, rl) : null;
        if (!DebugTools.AssertNotNull(text, null).Passed)
        {
            return rl;
        }

        return text;
    }

    internal static string a(List<string> variables, string rl)
    {
        string result = null;
        if (variables.IsNullOrEmpty() || rl.IsNullOrEmpty())
        {
            return rl;
        }

        var joined = string.Join("|", variables);
        var pattern = $"{"mc_"}((?:{joined}){{(?:{i__}|\\*)}})";
        var replacement = "den_$1";
        try
        {
            result = Regex.Replace(rl, pattern, replacement);
        }
        catch
        {
        }

        return result;
    }

    internal static List<string> b(string rl)
    {
        if (rl.IsNullOrEmpty())
        {
            return null;
        }

        var first = $"{'\u0086'}{'\u208A'}";
        var second = $"{'\u0087'}{'\u208A'}";
        var matches = Regex.Matches(rl, $"{"den_"}(?<{"Variable"}>(?:\\w|\\.|{first}|{second})*)(?:{{{i__}}})");
        var variables = new List<string>(matches.Count);
        for (var index = 0; index < matches.Count; index++)
        {
            var match = matches[index];
            variables.Add(match.Groups["Variable"].Value);
        }

        return variables;
    }

    private string x(MathNode node)
    {
        var scaleNode = node[1];
        if (k__ != null && !scaleNode.IsEquivalentTo(k__))
        {
            scaleNode = k__;
        }

        return Transform(scaleNode);
    }

    [MirrorVerified("Release IL")]
    private string w(MathNode node)
    {
        string sigmaFormat = "(op_sigmasum:0x{1:x8} {4})";
        string rangeFormat = "(op_rangesum:0x{1:x8} (lambda ({2}) {4}) (no-loop {2}))";
        string rangeOfFormat = "(op_rangesum:0x{1:x8} (lambda ({3}) {6}) (no-loop (op_range2:0x{2:x8} {4} {5})))";
        MathNode first = node[0];
        MathNode second = node[1];
        MathNode third = node[2];
        if (first.IsPlaceholder && second.IsPlaceholder)
        {
            return a(node, sigmaFormat, null);
        }
        if (first.DescriptorName != "LOCAL_RANGE_VAR_DEF")
        {
            return a(node, rangeFormat, null);
        }
        MathNode rangeVariable = first;
        MathNode lower = rangeVariable[0];
        MathNode upper = rangeVariable[1];
        return string.Format(rangeOfFormat, string.Empty, node.RLID, rangeVariable.RLID, Transform(lower), Transform(upper), Transform(second), Transform(third));
    }

    [MirrorVerified("Release IL")]
    private string v(MathNode node)
    {
        string sigmaFormat = "(op_sigmaproduct:0x{1:x8} {4})";
        string rangeFormat = "(op_rangeproduct:0x{1:x8} (lambda ({2}) {4}) (no-loop {2}))";
        string rangeOfFormat = "(op_rangeproduct:0x{1:x8} (lambda ({3}) {6}) (no-loop (op_range2:0x{2:x8} {4} {5})))";
        MathNode first = node[0];
        MathNode second = node[1];
        MathNode third = node[2];
        if (first.IsPlaceholder && second.IsPlaceholder)
        {
            return a(node, sigmaFormat, null);
        }
        if (first.DescriptorName != "LOCAL_RANGE_VAR_DEF")
        {
            return a(node, rangeFormat, null);
        }
        MathNode rangeVariable = first;
        MathNode lower = rangeVariable[0];
        MathNode upper = rangeVariable[1];
        return string.Format(rangeOfFormat, string.Empty, node.RLID, rangeVariable.RLID, Transform(lower), Transform(upper), Transform(second), Transform(third));
    }

    private string u(MathNode node)
    {
        return a(node, "pderiv");
    }

    private string t(MathNode node)
    {
        return a(node, "deriv");
    }

    private string a(MathNode node, string name)
    {
        var singleFormat = "(op_" + name + "_1:0x{1:x8} (lambda ({2}) {4}) {2})";
        var nthFormat = "(op_" + name + "_n:0x{1:x8} (lambda ({2}) {4}) {3} {2})";
        var order = node[1];
        return a(node, order.IsPlaceholder ? singleFormat : nthFormat, null);
    }

    private string s(MathNode node)
    {
        var integralFormat = node.Algorithm.IsNotEmpty() ? $"(op_integral:0x{{1:x8}} mc_TOL (lambda ({{5}}) {{4}}) {{2}} {{3}} (unboxed {u_[node.Algorithm]}))" : "(op_integral:0x{1:x8} mc_TOL (lambda ({5}) {4}) {2} {3} (unboxed 0))";
        var indefiniteFormat = "(op_indef_integral:0x{1:x8} (lambda ({5}) {4}) {5})";
        var lowerBound = node[0];
        var upperBound = node[1];
        if (lowerBound.IsPlaceholder && upperBound.IsPlaceholder)
        {
            return a(node, indefiniteFormat, null);
        }

        return a(node, integralFormat, null);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad keeps the LimitSideNodeInfo receiver on the stack across the string.Empty initializer of the label local; a C# switch initializes the label first")]
    private string r(MathNode node) => throw MirrorStub.NotImplemented();

    private string q(MathNode node)
    {
        var squareRootFormat = "(op_sqrt:0x{1:x8} {3})";
        var format = "(op_rootn:0x{1:x8} {2} {3})";
        if (node[0].IsPlaceholder)
        {
            format = squareRootFormat;
        }

        return a(node, format, null);
    }

    [MirrorVerified("Release IL")]
    private string o(MathNode node)
    {
        return string.Format("(op_matcol:0x{1:x8} {2} {3})", string.Empty, node.RLID, Transform(node[0], (IDictionary<string, PositionsToLabel>)null), d(node[1], d__));
    }

    [MirrorStub]
    [MirrorBlocked("string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers")]
    private string n(MathNode node) => throw MirrorStub.NotImplemented();

    private bool l(MathNode node)
    {
        if (node.Children[0].NodeInfo != null)
        {
            return t_.Contains(node.Children[0].NodeInfoValueAsString.ToLower());
        }

        return false;
    }

    private string i(MathNode node)
    {
        if (!node.IsEquationRoot)
        {
            return $"(named-component:0x{1:x8} {{mc_script}}{{VARIABLE}} {{HANDLE}} %@ )";
        }

        return $"(eval (named-component:0x{node.RLID:x8} {{mc_script}}{{VARIABLE}} {{HANDLE}} %@ 0))";
    }

    [MirrorVerified("Release IL")]
    private string h(MathNode node)
    {
        string format = "(op_matrix:0x{1:x8} (unboxed {2}) (unboxed {3}) (list{4}))";
        var builder = new StringBuilder();
        int rows = 1;
        int columns = ((MatrixNodeInfo)node.NodeInfo).FullSize.Columns;
        foreach (MathNode child in MatrixHelper.SwapRowsColumns(rows, columns, node.Children.ToArray()))
        {
            builder.Append(" " + Transform(child));
        }
        return string.Format(format, string.Empty, node.RLID, rows, columns, builder);
    }

    [MirrorVerified("Release IL")]
    private string g(MathNode node)
    {
        if (DebugTools.DevAssert(node?.Children != null && node.Children.Count == node.Descriptor.ChildCount).Failed)
        {
            return $"{"nil"}:0x{node.RLID:x8}";
        }
        if (!node[0].IsPlaceholder)
        {
            return $"(op_apply:0x{node.RLID:x8} mc_nabla{{FUNCTION}}:0x{node.RLID:x8} {Transform(node[0])} {Transform(node[1])})";
        }
        return $"(op_apply:0x{node.RLID:x8} mc_nabla{{FUNCTION}}:0x{node.RLID:x8} {Transform(node[1])})";
    }

    [MirrorVerified("Release IL")]
    private string e(MathNode node)
    {
        string format = "(op_matrix:0x{1:x8} (unboxed {2}) (unboxed {3}) (list{4}))";
        var builder = new StringBuilder();
        int rows = ((MatrixNodeInfo)node.NodeInfo).FullSize.Rows;
        int columns = ((MatrixNodeInfo)node.NodeInfo).FullSize.Columns;
        foreach (MathNode child in MatrixHelper.SwapRowsColumns(rows, columns, node.Children.ToArray()))
        {
            builder.Append(" " + Transform(child));
        }
        return string.Format(format, string.Empty, node.RLID, rows, columns, builder);
    }

    private string d(MathNode node)
    {
        var format = "({2})";
        var builder = new StringBuilder();
        if (node.ChildCount > 1 || !node[0].IsPlaceholder)
        {
            foreach (var child in node.Children)
            {
                builder.Append(((builder.Length == 0) ? "" : " ") + Transform(child));
            }
        }

        return string.Format(format, string.Empty, node.RLID, builder);
    }

    private string c(MathNode node)
    {
        var format = "(do:0x{1:x8}{2})";
        var builder = new StringBuilder();
        foreach (var child in node.Children)
        {
            if (!child.IsPlaceholder)
            {
                builder.Append(" " + Transform(child));
            }
        }

        if (builder.Length == 0)
        {
            builder.Append(" " + Transform(node.Children[0]));
        }

        return string.Format(format, string.Empty, node.RLID, builder);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad keeps the alternate-form index, the first loop index and the InlineArray5 format temp in local slots 2, 7 and 6; the natural scoping of the nodes loop and the two format branches assigns different slots (first difference at the first loop index store)")]
    private string b(MathNode node) => throw MirrorStub.NotImplemented();

    private void a(MathNode node, Stack<string> operators, Stack<string> operands)
    {
        operators.Push(string.Format(node.RLFormat, string.Empty, node.RLID));
        operands.Push(Transform(node[1]));
        if (node[0].Group == MathNodeGroups.Comparison)
        {
            a(node[0], operators, operands);
        }
        else
        {
            operands.Push(Transform(node[0]));
        }
    }
}
