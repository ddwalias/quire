using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;
using Quire.Controls.Core;
using Quire.Core;
using Quire.Matrices;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Transform;

public partial class MathNodeToXmlTransform
{
    public XmlNode Transform(MathNode node)
    {
        var document = new XmlDocument();
        return b(document, node);
    }

    public void TransformChildNodes(XmlNode parent, MathNode node)
    {
        var childNodes = ConvertChildNodes(parent.OwnerDocument, node);
        AppendChildNodes(parent, childNodes);
    }

    public void AppendChildNodes(XmlNode parent, XmlNode[] childNodes)
    {
        foreach (var childNode in childNodes)
        {
            if (childNode != null)
            {
                parent.AppendChild(childNode);
            }
        }
    }

    public static XmlNode TransformDefaultNode(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        return a(node.Descriptor.XMLFormat, transformer, document, node);
    }

    public static XmlNode TransformLineBreakGeneral(MathNodeToXmlTransform transformed, XmlDocument document, MathNode node)
    {
        var element = TransformOperatorNode(transformed, document, node) as XmlElement;
        DebugTools.DevAssert(a(node, element), null);
        return element;
    }

    public static XmlNode TransformLineBreakAddition(MathNodeToXmlTransform transformed, XmlDocument document, MathNode node)
    {
        node.Descriptor.XMLFormat = DefaultDescriptorTable.Default["ADDITION"].XMLFormat;
        return TransformLineBreakGeneral(transformed, document, node);
    }

    public static XmlNode TransformLineBreakSubtraction(MathNodeToXmlTransform transformed, XmlDocument document, MathNode node)
    {
        node.Descriptor.XMLFormat = DefaultDescriptorTable.Default["SUBTRACTION"].XMLFormat;
        return TransformLineBreakGeneral(transformed, document, node);
    }

    public static XmlNode TransformLineBreakMultiplication(MathNodeToXmlTransform transformed, XmlDocument document, MathNode node)
    {
        node.Descriptor.XMLFormat = DefaultDescriptorTable.Default["MULTIPLICATION"].XMLFormat;
        return TransformLineBreakGeneral(transformed, document, node);
    }

    public static XmlNode TransformLineBreakInlineDivision(MathNodeToXmlTransform transformed, XmlDocument document, MathNode node)
    {
        var element = TransformInlineDivision(transformed, document, node) as XmlElement;
        DebugTools.DevAssert(a(node, element), null);
        return element;
    }

    public static XmlNode TransformRScaleNode(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var result = a(document, "result");
        foreach (var child in node.Children)
        {
            transformer.a(document, result, child);
        }

        return result;
    }

    public static void TransformArgumentSeparator(MathNodeToXmlTransform transformer, XmlNode parent, MathNode node)
    {
        foreach (var child in node.Children)
        {
            if (child.DescriptorName == "ARGUMENT_SEPARATOR")
            {
                TransformArgumentSeparator(transformer, parent, node.Children[0]);
            }
            else
            {
                var xmlNode = transformer.b(parent.OwnerDocument, child);
                parent.AppendChild(xmlNode);
            }
        }
    }

    public static XmlNode TransformNegationNode(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        XmlNode result;
        // The IL compares the constant first (ldc.i4.1 before ChildCount), so the literal is written on the left.
        if (1 == node.ChildCount)
        {
            var child = node.Children[0];
            if ("NUMERIC" == child.DescriptorName)
            {
                result = e(transformer, document, child);
                result.InnerText = string.Format("-{0}", result.InnerText);
            }
            else
            {
                result = TransformOperatorNode(transformer, document, node);
            }
        }
        else
        {
            result = TransformOperatorNode(transformer, document, node);
        }

        return result;
    }

    public XmlNode Transform(MathNode node, MathNode resultScalingFactor)
    {
        c__ = resultScalingFactor;
        return Transform(node);
    }

    public static readonly MathNodeToXmlTransform Default = new MathNodeToXmlTransform();

    static MathNodeToXmlTransform()
    {
        a__ = new r(DefaultDescriptorTable.Default, "PLACEHOLDER", "GROUPING");
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private static Dictionary<string, MathNodeToXmlNodeTransformation> a()
    {
        return new Dictionary<string, MathNodeToXmlNodeTransformation>
        {
            { "PLACEHOLDER", a_.a ?? (a_.a = new MathNodeToXmlNodeTransformation(TransformPlaceholderNode)) },
            { "EMPTY_FUNCTION_NAME", a_.a ?? (a_.a = new MathNodeToXmlNodeTransformation(TransformPlaceholderNode)) },
            { "IDENTIFIER", a_.b ?? (a_.b = new MathNodeToXmlNodeTransformation(h)) },
            { "NUMERIC", a_.c ?? (a_.c = new MathNodeToXmlNodeTransformation(e)) },
            { "DEFINITION", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "GLOBAL_DEFINITION", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "EVALUATION", a_.e ?? (a_.e = new MathNodeToXmlNodeTransformation(TransformEvaluation)) },
            { "SYMBOLIC_EVALUATION", a_.f ?? (a_.f = new MathNodeToXmlNodeTransformation(TransformSymbolicEvaluation)) },
            { "GROUPING", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "ARGUMENT_LIST", a_.g ?? (a_.g = new MathNodeToXmlNodeTransformation(TransformArgumentsList)) },
            { "APPLY", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "FUNCTION_DEFINITION", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "LB_ADDITION", a_.h ?? (a_.h = new MathNodeToXmlNodeTransformation(TransformLineBreakAddition)) },
            { "LB_INLINE_DIVISION", a_.i ?? (a_.i = new MathNodeToXmlNodeTransformation(TransformLineBreakInlineDivision)) },
            { "LB_MULTIPLICATION", a_.j ?? (a_.j = new MathNodeToXmlNodeTransformation(TransformLineBreakMultiplication)) },
            { "LB_SUBTRACTION", a_.k ?? (a_.k = new MathNodeToXmlNodeTransformation(TransformLineBreakSubtraction)) },
            { "MULTIPLICATION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "ADDITION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "DIVISION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "EQUAL_TO", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "EXCLUSIVE_OR", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "FACTORIAL", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "GREATER_THAN", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "GREATER_THAN_OR_EQUAL_TO", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "LESS_THAN", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "LESS_THAN_OR_EQUAL_TO", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "LOGICAL_OR", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "LOGICAL_NOT", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "LOGICAL_AND", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "NEGATION", a_.m ?? (a_.m = new MathNodeToXmlNodeTransformation(TransformNegationNode)) },
            { "NOT_EQUAL_TO", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "EXPONENTIATION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "NTHROOT", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "SUBTRACTION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "OP_PLACEHOLDER", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "MATRIX", a_.n ?? (a_.n = new MathNodeToXmlNodeTransformation(TransformMatrix)) },
            { "COLLAPSED_MATRIX", a_.o ?? (a_.o = new MathNodeToXmlNodeTransformation(g)) },
            { "MATRIX_INDEX", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "MATRIX_TRANSPOSE", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "MATRIX_ROW", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "MATRIX_COLUMN", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "ARGUMENT_SEPARATOR", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "RSCALE", a_.p ?? (a_.p = new MathNodeToXmlNodeTransformation(TransformRScaleNode)) },
            { "RPLACEHOLDER", null },
            { "SCALE", a_.q ?? (a_.q = new MathNodeToXmlNodeTransformation(TransformScaleNode)) },
            { "RESULT", null },
            { "PERCENT", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "EVALUATION_RESULT", a_.c ?? (a_.c = new MathNodeToXmlNodeTransformation(e)) },
            { "INLINE_DIVISION", a_.r ?? (a_.r = new MathNodeToXmlNodeTransformation(TransformInlineDivision)) },
            { "RANGE", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "STEPRANGE", a_.s ?? (a_.s = new MathNodeToXmlNodeTransformation(TransformStepRange)) },
            { "STRING", a_.t ?? (a_.t = new MathNodeToXmlNodeTransformation(TransformStr)) },
            { "CROSSPRODUCT", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "SUMMATION", a_.u ?? (a_.u = new MathNodeToXmlNodeTransformation(f)) },
            { "PRODUCT", a_.u ?? (a_.u = new MathNodeToXmlNodeTransformation(f)) },
            { "ABSOLUTEVALUE", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "DETERMINANT", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "INTEGRAL", a_.v ?? (a_.v = new MathNodeToXmlNodeTransformation(TransformIntegralNode)) },
            { "DERIVATIVE", a_.w ?? (a_.w = new MathNodeToXmlNodeTransformation(TransformDerivativeNode)) },
            { "PARTIAL_DERIVATIVE", a_.w ?? (a_.w = new MathNodeToXmlNodeTransformation(TransformDerivativeNode)) },
            { "LIMIT", a_.x ?? (a_.x = new MathNodeToXmlNodeTransformation(TransformLimitNode)) },
            { "GRADIENT", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "POLAR", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "VECTORIZATION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "CONJUGATE", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "PRIME", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "DEGREE", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "CONVOLUTION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "CIRCCONVOLUTION", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "LOCAL_ASSIGNMENT", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "PROGRAM", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "WHILE_LOOP", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "FOR_LOOP", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "BODY", b("program") },
            { "CONTINUE", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "BREAK", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "RETURN", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "IF", a_.y ?? (a_.y = new MathNodeToXmlNodeTransformation(d)) },
            { "TRY", a_.d ?? (a_.d = new MathNodeToXmlNodeTransformation(TransformDefaultNode)) },
            { "ELEMENT_OF", a_.l ?? (a_.l = new MathNodeToXmlNodeTransformation(TransformOperatorNode)) },
            { "ComboBoxControl", a_.z ?? (a_.z = new MathNodeToXmlNodeTransformation(a)) },
            { "ScriptableControl", a_.aa ?? (a_.aa = new MathNodeToXmlNodeTransformation(c)) },
            { "InputControlInputField", a_.ab ?? (a_.ab = new MathNodeToXmlNodeTransformation(b)) }
        };
    }

    public MathNodeToXmlTransform()
        : this(a())
    {
    }

    public MathNodeToXmlTransform(Dictionary<string, MathNodeToXmlNodeTransformation> formatMap)
    {
        b__ = formatMap;
    }

    private XmlNode b(XmlDocument document, MathNode node)
    {
        // Mathcad keeps the dictionary entry in a temporary that takes local slot 0, ahead of the return slot.
        MathNodeToXmlNodeTransformation transformation;
        try
        {
            if (node == null)
            {
                return a(document, "placeholder");
            }

            transformation = b__[node.DescriptorName];
            return transformation == null ? null : transformation.Invoke(this, document, node);
        }
        catch (Exception innerException)
        {
            throw new TranformNodeException(innerException, document, node);
        }
    }

    public XmlNode[] ConvertChildNodes(XmlDocument document, MathNode node)
    {
        var nodes = new XmlNode[node.Children.Count];
        var index = 0;
        foreach (var child in node.Children)
        {
            var current = child;
            if (current.NoLogicOnlyVisual && current.IsUnary)
            {
                current = current[0];
            }

            nodes[index++] = b(document, current);
        }

        return nodes;
    }

    private static XmlElement a(XmlDocument document, string name, XmlNode parent)
    {
        var element = a(document, name);
        parent.AppendChild(element);
        return element;
    }

    private static MathNodeToXmlNodeTransformation b(string elementName)
    {
        var closure = new b_();
        closure.a_ = elementName;
        return closure.a;
    }

    private static XmlNode a(string elementName, MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var element = a(document, elementName);
        if (node.NodeInfo is StringValueNodeInfo info && !string.IsNullOrEmpty(info.Value))
        {
            var text = document.CreateTextNode(info.Value);
            element.InsertAfter(text, null);
        }

        if (node.Children.Count > 0)
        {
            transformer.TransformChildNodes(element, node);
        }

        return element;
    }

    private static XmlNode h(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        if (!(node.NodeInfo is IdentifierNodeInfo info))
        {
            throw new InvalidOperationException("Logic Error: Attempting to transform an identifier which doesn't have valid id info");
        }

        var element = a(document, node.Descriptor.XMLFormat);
        if (info.IdLabel.HasValue)
        {
            element.SetAttribute("labels", (string)new IdLabelToStringConverter().Convert(info.IdLabel, typeof(string), true, null));
        }
        else if (info.ResolvedIdLabel != IdLabels.None)
        {
            element.SetAttribute("labels", (string)new IdLabelToStringConverter().Convert(info.ResolvedIdLabel, typeof(string), true, null));
            element.SetAttribute("label-is-contextual", XmlConvert.ToString(value: true));
        }

        var algorithms = new string[9] { "odesolve", "pdesolve", "numol", "genfit", "find", "minerr", "maximize", "minimize", "polyroots" };
        if (info.Value.IsSimpleString)
        {
            var text = document.CreateTextNode(info.Value.Text);
            element.InsertAfter(text, null);
            if (algorithms.Contains(info.Value.Text.ToLower()))
            {
                element.SetAttribute("algorithm", node.AlgorithmSExpression);
            }
        }
        else
        {
            element.InnerXml = info.Value.XmlString;
        }

        element.SetAttribute("xml:space", "preserve");
        return element;
    }

    public static XmlNode TransformOperatorNode(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        XmlElement element;
        if ((node.Parent == null || MathNode.Utilities.HasParent(node, "RSCALE")) && 2 == node.ChildCount && node.Children[1].DescriptorName == "NUMERIC" && a(node.Children[1]))
        {
            element = a(document, "complex");
            transformer.TransformChildNodes(element, node);
            if (node.DescriptorName == "SUBTRACTION")
            {
                element.ChildNodes[1].InnerText = string.Format("-{0}", element.ChildNodes[1].InnerText);
            }
        }
        else
        {
            element = a(document, "apply");
            var operatorElement = a(document, node.Descriptor.XMLFormat);
            element.AppendChild(operatorElement);
            transformer.TransformChildNodes(element, node);
        }

        return element;
    }

    public static XmlNode TransformArgumentsList(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var name = node.Parent.DescriptorName == "APPLY" ? "sequence" : "boundVars";
        var element = a(document, name);
        if (node.Children[0].DescriptorName == "ARGUMENT_SEPARATOR")
        {
            TransformArgumentSeparator(transformer, element, node.Children[0]);
        }
        else
        {
            var child = transformer.b(document, node.Children[0]);
            if (name == "sequence")
            {
                return child;
            }

            element.AppendChild(child);
        }

        return element;
    }

    public static XmlNode TransformMatrix(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var info = (MatrixNodeInfo)node.NodeInfo;
        var rows = info.ActualSize.Rows;
        var columns = info.ActualSize.Columns;
        var element = a(document, node.Descriptor.XMLFormat);
        element.SetAttribute("rows", rows.ToString());
        element.SetAttribute("cols", columns.ToString());
        if (!info.IsInResult && info.IsResized)
        {
            var display = a(document, "display", element);
            if (info.ViewportOffset != new TableCoordinate(0, 0))
            {
                display.SetAttribute("offset", info.ViewportOffset.ToString());
            }

            if (info.ViewportSize != info.FullSize)
            {
                display.SetAttribute("size", info.ViewportSize.ToString());
            }
        }

        var elements = transformer.ConvertChildNodes(document, node);
        transformer.AppendChildNodes(element, MatrixHelper.SwapRowsColumns(rows, columns, elements));
        return element;
    }

    private static XmlNode g(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var element = a(document, "matrix");
        element.SetAttribute("rows", "1");
        element.SetAttribute("cols", "1");
        var placeholder = a(document, "placeholder");
        element.AppendChild(placeholder);
        return element;
    }

    private static bool b(MathNode node)
    {
        // Single exit through one local: Release IL shares one return slot across both branches.
        bool result;
        if (node.ChildCount > 0)
        {
            result = node.Children[0].DescriptorName == "SCALE";
        }
        else
        {
            result = false;
        }

        return result;
    }

    private static bool a(MathNode node, string descriptorName)
    {
        var found = false;
        foreach (var child in node.Children)
        {
            if (!found)
            {
                found = child.DescriptorName == descriptorName;
                if (!found)
                {
                    found = a(child, descriptorName);
                }
            }
        }

        return found;
    }

    private void a(XmlDocument document, XmlNode parent, MathNode node)
    {
        var child = b(document, node);
        if (child != null)
        {
            parent.AppendChild(child);
        }
    }

    private static bool a(MathNode node, XmlElement element)
    {
        var result = false;
        if (element != null && element.FirstChild is XmlElement first && first.LocalName == node.Descriptor.XMLFormat)
        {
            first.SetAttribute("split", XmlConvert.ToString(value: true));
            result = true;
        }

        return result;
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad's null-coalescing throw leaves no pop, which C# cannot emit")]
    public static XmlNode TransformInlineDivision(MathNodeToXmlTransform transformed, XmlDocument document, MathNode node) => throw MirrorStub.NotImplemented();

    public static XmlNode TransformEvaluation(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var result = TransformDefaultNode(transformer, document, node);
        if (transformer.c__ != null)
        {
            var unitOverride = a(document, "unitOverride");
            if (transformer.c__.IsPlaceholder)
            {
                unitOverride.AppendChild(a(document, "placeholder"));
            }
            else
            {
                var scalingFactor = transformer.b(document, transformer.c__);
                unitOverride.AppendChild(scalingFactor);
            }

            if (result.ChildNodes.Count > 1)
            {
                result.RemoveChild(result.LastChild);
            }

            result.InsertAfter(unitOverride, result.ChildNodes[0]);
        }
        else if (node.ChildCount > 1)
        {
            var second = node.Children[1];
            if ("RSCALE" == second.DescriptorName && second.ChildCount > 1 && !a(second, "RPLACEHOLDER"))
            {
                a(document, result);
            }
        }

        return result;
    }

    public static XmlNode TransformSymbolicEvaluation(MathNodeToXmlTransform transformer, XmlDocument document, MathNode symEvalNode)
    {
        if (symEvalNode.DescriptorName != "SYMBOLIC_EVALUATION")
        {
            throw new InvalidOperationException("logic error: attempted to transform a MathNode which isn't a symbolic evaluation as a symbolic evaluation!");
        }

        var element = a(document, "symEval");
        transformer.a(document, symEvalNode[0], element);
        foreach (var child in symEvalNode[1].Children)
        {
            var command = a(document, "command");
            element.AppendChild(command);
            transformer.a(document, child, command);
        }

        if (symEvalNode[2].DescriptorName != "RESULT")
        {
            var symResult = a(document, "symResult");
            element.AppendChild(symResult);
            transformer.a(document, symEvalNode[2], symResult);
        }

        return element;
    }

    private static void a(XmlDocument document, XmlNode evaluation)
    {
        var result = evaluation.LastChild;
        var scalingFactor = result.LastChild;
        var unitOverride = a(document, "unitOverride");
        result.RemoveChild(scalingFactor);
        unitOverride.AppendChild(scalingFactor);
        evaluation.InsertAfter(unitOverride, evaluation.ChildNodes[0]);
    }

    public static XmlNode TransformStr(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var element = a(document, "str");
        element.SetAttribute("xml:space", "preserve");
        element.InnerText = node.NodeInfoValueAsString;
        return element;
    }

    private XmlNode a(XmlDocument document, MathNode node, XmlNode parent)
    {
        return parent.AppendChild(b(document, node));
    }

    public static XmlNode TransformIntegralNode(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var body = node.Children[3];
        var variable = node.Children[2];
        var lowerBound = transformer.a(document, true, node.Children[0]);
        var upperBound = transformer.a(document, false, node.Children[1]);
        XmlNode[] bounds;
        if (node.Algorithm != string.Empty)
        {
            var algorithm = a(document, "algorithm");
            algorithm.InnerText = node.Algorithm;
            bounds = new XmlNode[3] { lowerBound, upperBound, algorithm };
        }
        else
        {
            bounds = new XmlNode[2] { lowerBound, upperBound };
        }

        return a(document, transformer, "integral", body, variable, bounds);
    }

    public static XmlNode TransformDerivativeNode(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var body = node.Children[0];
        var variable = node.Children[2];
        var degree = transformer.a(document, node.Children[1]);
        return a(document, transformer, node.Descriptor.XMLFormat, body, variable, new XmlNode[1] { degree });
    }

    public static XmlNode TransformLimitNode(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var element = a(document, "limit");
        var side = (LimitSideNodeInfo)node.Children[2].NodeInfo;
        if (side.Value != LimitSideNodeInfo.LimitSide.TwoSided)
        {
            var direction = side.Value == LimitSideNodeInfo.LimitSide.LeftHandSide ? "left" : "right";
            element.SetAttribute("direction", direction);
        }

        var variable = (XmlElement)transformer.b(document, node.Children[0]);
        var target = (XmlElement)transformer.b(document, node.Children[1]);
        var body = (XmlElement)transformer.b(document, node.Children[3]);
        return a(document, element, variable, body, new XmlElement[1] { target });
    }

    public static XmlNode TransformStepRange(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var range = a(document, "range");
        var sequence = a(document, "sequence");
        var first = transformer.b(document, node.Children[0]) as XmlElement;
        var second = transformer.b(document, node.Children[1]) as XmlElement;
        var last = transformer.b(document, node.Children[2]) as XmlElement;
        sequence.AppendChild(first);
        sequence.AppendChild(second);
        range.AppendChild(sequence);
        range.AppendChild(last);
        return range;
    }

    private XmlNode a(XmlDocument document, bool isLowerBound, MathNode node)
    {
        var name = isLowerBound ? "lowerBound" : "upperBound";
        var element = a(document, name);
        a(document, node, element);
        return element;
    }

    private XmlNode a(XmlDocument document, MathNode node)
    {
        var element = a(document, "degree");
        a(document, node, element);
        return element;
    }

    private static XmlNode f(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        MathNode variable = null;
        XmlNode lowerBound = null;
        var upperBound = transformer.a(document, false, node[1]);
        var body = node[2];
        var bounds = new List<XmlNode>();
        var format = node.Descriptor.XMLFormat;
        if (node[0].DescriptorName == "LOCAL_RANGE_VAR_DEF")
        {
            variable = node[0][0];
            lowerBound = transformer.a(document, true, node[0][1]);
            bounds.Add(lowerBound);
        }
        else
        {
            variable = node[0];
        }

        bounds.Add(upperBound);
        return a(document, transformer, format, variable, body, bounds.ToArray());
    }

    private static XmlNode a(XmlDocument document, MathNodeToXmlTransform transformer, string format, MathNode variable, MathNode body, IEnumerable<XmlNode> bounds)
    {
        XmlNode apply = a(document, "apply");
        a(document, format, apply);
        var lambda = a(document, "lambda", apply);
        var boundVars = a(document, "boundVars", lambda);
        transformer.a(document, variable, boundVars);
        transformer.a(document, body, lambda);
        if (bounds != null)
        {
            foreach (var bound in bounds)
            {
                apply.AppendChild(bound);
            }
        }

        return apply;
    }

    private static XmlElement a(XmlDocument document, XmlElement operatorElement, XmlElement variable, XmlElement body, IEnumerable<XmlNode> bounds)
    {
        var closure = new c_();
        var lambda = a(document, "lambda");
        a(document, "boundVars", lambda).AppendChild(variable);
        lambda.AppendChild(body);
        closure.a_ = a(document, "apply");
        closure.a_.AppendChild(operatorElement);
        closure.a_.AppendChild(lambda);
        bounds.Each(closure.a);
        return closure.a_;
    }

    private static bool a(MathNode node)
    {
        var value = node.NodeInfoValueAsString;
        return value.EndsWith("i") || value.EndsWith("j");
    }

    public static bool IsBaseNumericNode(MathNode node)
    {
        var closure = new d_();
        if (node.DescriptorName != "NUMERIC")
        {
            return false;
        }

        closure.a_ = node.NodeInfoValueAsString;
        return new string[6] { "b", "B", "h", "H", "o", "O" }.Any(closure.a);
    }

    public static bool IsCapitalBaseNumericNode(MathNode node)
    {
        var closure = new e_();
        if (node.DescriptorName != "NUMERIC")
        {
            return false;
        }

        closure.a_ = node.NodeInfoValueAsString;
        return new string[3] { "B", "H", "O" }.Any(closure.a);
    }

    private static string a(string baseSymbol)
    {
        return baseSymbol switch
        {
            "b" => "2",
            "o" => "8",
            "h" => "16",
            _ => null,
        };
    }

    private static XmlNode e(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        if (!a(node) && !IsBaseNumericNode(node))
        {
            return a("real", transformer, document, node);
        }

        var value = node.NodeInfoValueAsString;
        XmlElement element;
        if (a(node))
        {
            element = a(document, "imag");
            element.SetAttribute("symbol", value.Substring(value.Length - 1));
        }
        else
        {
            element = a(document, "real");
            if (IsCapitalBaseNumericNode(node))
            {
                element.InnerText = value;
                return element;
            }

            var baseValue = a(value.Substring(value.Length - 1));
            DebugTools.AssertNotNull(baseValue, "Cannot convert Base symbol to Number (baseValue is null)");
            element.SetAttribute("base", baseValue);
        }

        if (value != string.Empty)
        {
            element.InnerText = value.Substring(0, value.Length - 1);
        }

        return element;
    }

    private static XmlNode d(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var element = a(document, "if");
        a(transformer, document, element, node, 0);
        if (node.ChildCount > 2)
        {
            for (var index = 2; index < node.ChildCount; index += 2)
            {
                if (index == node.ChildCount - 1)
                {
                    var elseElement = a(document, "else");
                    transformer.a(document, node.Children[index], elseElement);
                    element.AppendChild(elseElement);
                }
                else
                {
                    var name = node.IsAlternateFormPairNary ? "alsoif" : "elseif";
                    var branch = a(document, name);
                    a(transformer, document, branch, node, index);
                    element.AppendChild(branch);
                }
            }
        }

        return element;
    }

    private static XmlNode c(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        if (!(node.NodeInfo is IInputControlNodeInfo { Value: InputScriptableControlDataWithInputs data } info))
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
            return null;
        }

        XmlElement element = null;
        a(document, ref element, data, info);
        a(document, element, data, node);
        if (data.IsInputsExists)
        {
            var inputField = b(transformer, document, node);
            if (inputField.ChildNodes.Count > 1 || (inputField.ChildNodes.Count == 1 && inputField.FirstChild.LocalName != "placeholder"))
            {
                a(document, "PiggybackNode", element).InnerXml = inputField.OuterXml;
            }
        }

        return element;
    }

    private static void a(XmlDocument document, ref XmlElement element, InputScriptableControlDataWithInputs data, IInputControlNodeInfo info)
    {
        // The cast locals are declared ahead of the switch so they take Mathcad's slots 0-3, before the switch temporary.
        ListBoxScriptableControlData listBox;
        RadioButtonScriptableControlData radioButton;
        SliderScriptableControlData slider;
        TextBoxScriptableControlData textBox;
        switch (info.InputControlType)
        {
            case InputControlTypes.ListBoxScriptableControl:
            {
                listBox = data as ListBoxScriptableControlData;
                element = a(document, "ListBoxScriptableControl");
                element.SetAttribute("Sort", XmlConvert.ToString(listBox.Sort));
                element.SetAttribute("FlowDirection", listBox.FlowDirection.ToString());
                element.SetAttribute("Count", listBox.Count.ToString());
                break;
            }
            case InputControlTypes.CheckBoxScriptableControl:
                element = a(document, "CheckBoxScriptableControl");
                element.SetAttribute("FlowDirection", ((CheckBoxScriptableControlData)data).FlowDirection.ToString());
                break;
            case InputControlTypes.ButtonScriptableControl:
                element = a(document, "ButtonScriptableControl");
                break;
            case InputControlTypes.RadioButtonScriptableControl:
            {
                radioButton = data as RadioButtonScriptableControlData;
                element = a(document, "RadioButtonScriptableControl");
                element.SetAttribute("FlowDirection", radioButton.FlowDirection.ToString());
                element.SetAttribute("Orientation", radioButton.Orientation.ToString());
                break;
            }
            case InputControlTypes.SliderScriptableControl:
            {
                element = a(document, "SliderScriptableControl");
                slider = data as SliderScriptableControlData;
                element.SetAttribute("Orientation", slider.Orientation.ToString());
                element.SetAttribute("Minimum", slider.Minimum.ToString());
                element.SetAttribute("Maximum", slider.Maximum.ToString());
                element.SetAttribute("ShowMinMax", slider.ShowMinMax.ToString());
                element.SetAttribute("Invert", slider.Invert.ToString());
                element.SetAttribute("TickPlacement", slider.TickPlacement.ToString());
                element.SetAttribute("TickFrequency", slider.TickFrequency.ToString());
                element.SetAttribute("IsSnapToTickEnabled", XmlConvert.ToString(slider.IsSnapToTickEnabled));
                element.SetAttribute("Border", XmlConvert.ToString(slider.Border));
                element.SetAttribute("LargeChange", slider.LargeChange.ToString());
                element.SetAttribute("SmallChange", slider.SmallChange.ToString());
                break;
            }
            case InputControlTypes.TextBoxScriptableControl:
            {
                element = a(document, "TextBoxScriptableControl");
                textBox = data as TextBoxScriptableControlData;
                element.SetAttribute("TextAlignment", textBox.TextAlignment.ToString());
                element.SetAttribute("AcceptsReturn", XmlConvert.ToString(textBox.AcceptsReturn));
                element.SetAttribute("ReadOnly", XmlConvert.ToString(textBox.IsReadOnly));
                element.SetAttribute("Border", XmlConvert.ToString(textBox.Border));
                break;
            }
            case InputControlTypes.ComboBoxControl:
                break;
        }
    }

    private static XmlNode b(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var info = (MatrixNodeInfo)node.NodeInfo;
        var rows = info.ActualSize.Rows;
        var columns = info.ActualSize.Columns;
        var element = a(document, "inputControlInputField");
        element.SetAttribute("rows", rows.ToString());
        element.SetAttribute("cols", columns.ToString());
        var elements = transformer.ConvertChildNodes(document, node);
        transformer.AppendChildNodes(element, MatrixHelper.SwapRowsColumns(rows, columns, elements));
        return element;
    }

    private static void a(XmlDocument document, XmlElement element, IInputScriptableControlDataWithInputs data, MathNode node)
    {
        var closure = new f_();
        closure.a = document;
        element.SetAttribute("SelectedIndex", data.SelectedValueIndex.ToString(CultureInfo.InvariantCulture));
        element.SetAttribute("Script", data.Script);
        element.SetAttribute("EngineType", data.EngineType.ToString());
        element.SetAttribute("ScriptObjectControlName", data.ScriptObjectControlName);
        element.SetAttribute("IsNeedsCalculate", XmlConvert.ToString(data.IsNeedsCalculate));
        element.SetAttribute("Foreground", data.Foreground);
        element.SetAttribute("Background", data.Background);
        element.SetAttribute("FontSize", data.FontSize.ToString(CultureInfo.InvariantCulture));
        if (data is IInputResizableControlData resizable)
        {
            element.SetAttribute("Width", ((int)resizable.Width).ToString());
            element.SetAttribute("Height", ((int)resizable.Height).ToString());
        }

        if (data is IInputControlDataWithValues withValues && withValues.Values.IsNotEmpty())
        {
            var valuesClosure = new g_();
            valuesClosure.b = closure;
            valuesClosure.a_ = a(valuesClosure.b.a, "vals", element);
            withValues.Values.Each(valuesClosure.a);
        }

        if (data is IInputScriptableControlDataWithInputs inputs && data.IsInputsExists)
        {
            element.SetAttribute("IsInputFieldShown", XmlConvert.ToString(data.IsInputsAreaShown));
            element.SetAttribute("IsEvaluation", XmlConvert.ToString(data.IsInputsExists));
            element.SetAttribute("InputFieldSExpression", inputs.InputFieldSExpression);
        }

        if (data.RL.IsNotEmpty())
        {
            element.SetAttribute("RL", Convert.ToBase64String(Encoding.UTF8.GetBytes(data.RL)));
        }
        else if (data.HasCalculatedValue)
        {
            var calculatedClosure = new h_();
            calculatedClosure.b = closure;
            calculatedClosure.a_ = a(calculatedClosure.b.a, "calcs", element);
            data.SelectedCalculatedValue.Each(calculatedClosure.a);
        }
    }

    private static MathNode a(object value)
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

    private static XmlNode a(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
    {
        var closure = new i();
        closure.a = document;
        closure.b = transformer;
        if (!(node.NodeInfo is IComboBoxControlNodeInfo info && info.Value is { } data))
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
            return null;
        }

        var element = a(closure.a, "ComboBoxControl");
        element.SetAttribute("rows", data.Rows.ToString());
        element.SetAttribute("cols", data.Cols.ToString());
        element.SetAttribute("SelectedRow", data.SelectedRowId.ToString());
        element.SetAttribute("ComboBoxPrefix", data.TableTitle);
        if (data.Titles.IsNotEmpty())
        {
            var titlesClosure = new j();
            titlesClosure.b = closure;
            titlesClosure.a_ = a(titlesClosure.b.a, "ComboBoxRowNames", element);
            data.Titles.Each(titlesClosure.a);
        }

        if (data.Units.IsNotEmpty())
        {
            var unitsClosure = new k();
            unitsClosure.b = closure;
            unitsClosure.a_ = a(unitsClosure.b.a, "ComboBoxScaleFactors", element);
            data.Units.Each(unitsClosure.a);
        }

        if (data.Values.IsNotEmpty())
        {
            var valuesClosure = new l();
            valuesClosure.b = closure;
            valuesClosure.a_ = a(valuesClosure.b.a, "ComboBoxValues", element);
            data.Values.Each(valuesClosure.a);
        }

        return element;
    }

    private static void a(MathNodeToXmlTransform transformer, XmlDocument document, XmlElement parent, MathNode node, int index)
    {
        var test = a(document, "test");
        transformer.a(document, node.Children[index], test);
        parent.AppendChild(test);
        var then = a(document, "then");
        transformer.a(document, node.Children[index + 1], then);
        parent.AppendChild(then);
    }

    partial class TranformNodeException
    {
        public TranformNodeException(Exception innerException, XmlDocument document, MathNode node)
            : base("TransformNode failed", innerException)
        {
            xmlDocument = document;
            mathNode = node;
        }
    }

    partial class b_
    {
        internal XmlNode a(MathNodeToXmlTransform transformer, XmlDocument document, MathNode node)
        {
            return MathNodeToXmlTransform.a(a_, transformer, document, node);
        }
    }

    partial class c_
    {
        internal void a(XmlNode child)
        {
            a_.AppendChild(child);
        }
    }

    partial class d_
    {
        internal bool a(string suffix)
        {
            return a_.EndsWith(suffix);
        }
    }

    partial class e_
    {
        internal bool a(string suffix)
        {
            return a_.EndsWith(suffix);
        }
    }

    partial class g_
    {
        internal void a(string text)
        {
            MathNodeToXmlTransform.a(b.a, "val", a_).InnerText = text;
        }
    }

    partial class h_
    {
        internal void a(object value)
        {
            MathNodeToXmlTransform.a(b.a, "calc", a_).InnerText = value?.ToString();
        }
    }

    partial class j
    {
        internal void a(string text)
        {
            MathNodeToXmlTransform.a(b.a, "rowName", a_).InnerText = text;
        }
    }

    partial class k
    {
        internal void a(MathNode node)
        {
            a_.AppendChild(b.b.b(b.a, node));
        }
    }

    partial class l
    {
        internal void a(MathNode node)
        {
            a_.AppendChild(b.b.b(b.a, node));
        }
    }
}
