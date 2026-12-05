#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using Quire.Controls.Core;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Transform;

public partial class MathNodeToSExpressionTransform
{
    public static readonly MathNodeToSExpressionTransform Default;

    public static readonly string IdLabelToken;

    public static readonly string Numol;

    public static readonly string Genfit;

    public static readonly string Polyroots;

    public static readonly string IntegralSexp;

    public static readonly string AlgoSexp;

    public static readonly string ScaleSexpFormat;

    public static readonly string AlgoSexpFormat;

    [System.Runtime.CompilerServices.SkipLocalsInit]
    static MathNodeToSExpressionTransform()
    {
        Default = new MathNodeToSExpressionTransform();
        IdLabelToken = "@LABEL";
        Numol = "numol";
        Genfit = "genfit";
        Polyroots = "polyroots";
        IntegralSexp = "@INTEGRAL";
        AlgoSexp = "@ALGO";
        ScaleSexpFormat = "(@SCALE {0} {1})";
        AlgoSexpFormat = " (@ALGO {0})";
    }

    [MirrorName("a")]
    private readonly Dictionary<string, string> a_;

    [MirrorName("b")]
    private readonly Dictionary<string, DelegateFunction2<string, MathNode, DelegateFunction1<string, MathNode>>> b_;

    [MirrorName("c")]
    private bool c_;

    public bool ShowResolvedIdLabels
    {
        get => c_;
        set => c_ = value;
    }

    private static Dictionary<string, string> a()
    {
        Dictionary<string, string> formats = new Dictionary<string, string>();
        foreach (MathNodeDescriptor descriptor in DefaultDescriptorTable.Default.Values)
        {
            string format = string.Empty;
            if (!string.IsNullOrEmpty(descriptor.SExpFormat))
            {
                format = descriptor.SExpFormat;
            }
            else
            {
                int childCount = descriptor.ChildCount;
                switch (childCount)
                {
                    case 0:
                        if (descriptor.CarriesValue)
                        {
                            format = "{1}{2}";
                        }
                        else
                        {
                            format = "{0}{2}";
                        }
                        break;
                    case 1:
                        format = "({0}{2} {3})";
                        break;
                    case 2:
                        format = "({0}{2} {3} {4})";
                        break;
                    case 3:
                        format = "({0}{2} {3} {4} {5})";
                        break;
                    case 4:
                        format = "({0}{2} {3} {4} {5} {6})";
                        break;
                }
            }
            formats.Add(descriptor.DescriptorName, format);
        }
        return formats;
    }

    // Mathcad clears initlocals on the methods marked SkipLocalsInit.
    [System.Runtime.CompilerServices.SkipLocalsInit]
    private static Dictionary<string, DelegateFunction2<string, MathNode, DelegateFunction1<string, MathNode>>> a(MathNodeToSExpressionTransform A_0)
    {
        return new Dictionary<string, DelegateFunction2<string, MathNode, DelegateFunction1<string, MathNode>>>
        {
            { "MATRIX", A_0.d },
            { "PROGRAM", A_0.b },
            { "BODY", A_0.b },
            { "IF", A_0.b },
            { "SYMBOLIC_KEYWORD_STACK", A_0.b },
            { "ComboBoxControl", A_0.a },
            { "ScriptableControl", A_0.c }
        };
    }

    public MathNodeToSExpressionTransform()
    {
        a_ = a();
        b_ = a(this);
        ShowResolvedIdLabels = false;
    }

    public MathNodeToSExpressionTransform(Dictionary<string, string> formatMap, Dictionary<string, DelegateFunction2<string, MathNode, DelegateFunction1<string, MathNode>>> specialCaseMap)
    {
        a_ = formatMap;
        b_ = specialCaseMap;
        ShowResolvedIdLabels = false;
    }

    [MirrorVerified("Release IL")]
    public string Transform(MathNode node) => Transform(node, null);

    public string Transform(MathNode node, DelegateFunction1<string, MathNode> labelGenerator)
    {
        if (node == null)
        {
            throw new ArgumentNullException("node");
        }
        if (node.NoLogicOnlyVisual && node.IsUnary)
        {
            node = node[0];
        }
        string result;
        if (b_.ContainsKey(node.DescriptorName))
        {
            result = b_[node.DescriptorName](node, labelGenerator);
        }
        else
        {
            string format = a_[node.DescriptorName];
            object[] args = new object[node.Children.Count + 3];
            args[0] = node.OperatorSExpName;
            args[1] = b(node);
            args[2] = e(node, labelGenerator);
            int index = 3;
            foreach (MathNode child in node.Children)
            {
                args[index] = Transform(child, labelGenerator);
                index++;
            }
            result = string.Format(format, args);
        }
        if (node.Algorithm != string.Empty)
        {
            result = b(node, result);
        }
        return a(node, result);
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private string b(MathNode A_0, string A_1)
    {
        if (A_0.DescriptorName == "INTEGRAL" && !A_0.Algorithm.StartsWith("autoSelect"))
        {
            A_1 = A_1.Substring(0, A_1.Length - 1) + a(A_0) + ")";
        }
        else if ((A_1.ToLower() == Numol || A_1.ToLower() == Genfit || A_1.ToLower() == Polyroots) && ((IdentifierNodeInfo)A_0.NodeInfo).HasNoLabel)
        {
            A_1 = "(" + A_1 + a(A_0) + ")";
        }
        return A_1;
    }

    private string b(MathNode A_0)
    {
        if (!(A_0.NodeInfo is ValueNodeInfo valueNodeInfo))
        {
            return string.Empty;
        }
        return valueNodeInfo.ValueSExpression;
    }

    private string e(MathNode A_0, DelegateFunction1<string, MathNode> A_1)
    {
        string result = string.Empty;
        if (A_1 != null)
        {
            string label = A_1(A_0);
            if (!string.IsNullOrEmpty(label))
            {
                result = " :" + label;
            }
        }
        return result;
    }

    [MirrorVerified("Release IL")]
    private string d(MathNode node, DelegateFunction1<string, MathNode> labelGenerator)
    {
        string format = "({0}{1} {2} {3}{4})";
        var builder = new StringBuilder();
        string prefix = e(node, labelGenerator);
        foreach (MathNode child in node.Children)
        {
            builder.Append(" " + Transform(child, labelGenerator));
        }
        TableSize size = ((MatrixNodeInfo)node.NodeInfo).ActualSize;
        return string.Format(format, node.OperatorSExpName, prefix, size.Rows, size.Columns, builder);
    }

    [MirrorVerified("Release IL")]
    private string c(MathNode node, DelegateFunction1<string, MathNode> labelGenerator)
    {
        string format = "({0}{1} {2} {3}{4} {5})";
        var builder = new StringBuilder();
        string prefix = e(node, labelGenerator);
        foreach (MathNode child in node.Children)
        {
            builder.Append(" " + Transform(child, labelGenerator));
        }
        string value = string.Empty;
        IInputControlNodeInfo input = node.NodeInfo as IInputControlNodeInfo;
        if (input != null)
        {
            value = input.ValueSExpression;
        }
        TableSize size = ((MatrixNodeInfo)node.NodeInfo).ActualSize;
        return string.Format(format, node.OperatorSExpName, prefix, size.Rows, size.Columns, builder, value);
    }

    private string b(MathNode A_0, DelegateFunction1<string, MathNode> A_1)
    {
        string format = "({0}{1}{2})";
        StringBuilder children = new StringBuilder();
        string label = e(A_0, A_1);
        foreach (MathNode child in A_0.Children)
        {
            children.Append(" " + Transform(child, A_1));
        }
        string name = (A_0.IsAlternateFormPairNary ? A_0.AlternateOperatorSExpName : A_0.OperatorSExpName);
        return string.Format(format, name, label, children);
    }

    private string a(MathNode A_0, DelegateFunction1<string, MathNode> A_1)
    {
        return ComboBoxInputControlDataToSExpressionTransform.Transform((A_0.NodeInfo as IComboBoxControlNodeInfo)?.Value);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad pushes the (@LABEL) format literal before computing the label (stored in a local) and algorithm (stored in a local), then loads both; the natural form computes the label first, so the first instruction differs")]
    private string a(MathNode A_0, string A_1) => throw MirrorStub.NotImplemented();

    private string a(MathNode A_0)
    {
        if (A_0.Algorithm != string.Empty && !A_0.Algorithm.StartsWith("autoSelect"))
        {
            return string.Format(AlgoSexpFormat, A_0.AlgorithmSExpression);
        }
        return string.Empty;
    }
}
