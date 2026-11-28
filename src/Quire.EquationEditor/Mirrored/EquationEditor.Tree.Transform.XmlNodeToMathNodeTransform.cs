#nullable disable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Xml;
using System.Xml.Linq;
using Quire.Controls.Core;
using Quire.Core;
using Quire.Matrices;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;
using Quire.PersistentDataObjects;
using Quire.Xml;

namespace Quire.EquationEditor.Tree.Transform;

public partial class XmlNodeToMathNodeTransform
{
    [MirrorName("a")]
    private readonly Regex a__ = new Regex("^(?<sign>-?)(?<magnitude>[0-9]*(?:\\.[0-9]*)?)$");

    [MirrorName("d")]
    private int d__ = 211;

    public static readonly string[] NumberSetStrings = new string[4]
    {
        'ℂ'.ToString(),
        'ℚ'.ToString(),
        'ℝ'.ToString(),
        'ℤ'.ToString()
    };

    public static readonly XmlNodeToMathNodeTransform Default = new XmlNodeToMathNodeTransform(a(), r.a_);

    [MirrorName("g")]
    private static Dictionary<string, string> g_;

    [MirrorName("m")]
    private readonly Dictionary<string, string> m_;

    [MirrorName("n")]
    private readonly r n_;

    private Func<string, IdLabels?> q = (b_.a ??= new Func<string, IdLabels?>(a));

    static XmlNodeToMathNodeTransform()
    {
        g_ = new Dictionary<string, string>
        {
            { "autoSelect", "" },
            { "adams/bdf (auto)", "" },
            { "fixed", "fixed" },
            { "adaptive", "adaptive" },
            { "radau", "radau" },
            { "polynomial", "polynomial" },
            { "central-diff", "centralDifferences" },
            { "5-pt-diff", "" },
            { "r-5-pt-diff", "5PointDifferences" },
            { "romberg", "romberg" },
            { "infinite", "infiniteLimit" },
            { "limit-end-points", "singularEndpoint" },
            { "linear", "linear" },
            { "conjugate", "nonlinearConjugateGradient" },
            { "newton", "nonlinearSQP" },
            { "levenberg", "nonlinearLevenbergMarquardt" },
            { "levenberg-marquardt", "levenbergMarquardt" },
            { "optimized levenberg-marquardt", "" },
            { "companion-matrix", "companionMatrix" }
        };
    }

    private static Dictionary<string, string> a()
    {
        var dictionary = new Dictionary<string, string>();
        foreach (var descriptor in DefaultDescriptorTable.Default.Values)
        {
            if (!string.IsNullOrEmpty(descriptor.XMLFormat))
            {
                dictionary.Add(descriptor.XMLFormat, descriptor.DescriptorName);
            }
        }

        dictionary.Add("result", "RESULT");
        dictionary.Add("vectorSum", "SUMMATION");
        dictionary.Add("ifThen", "IF");
        return dictionary;
    }

    [SkipLocalsInit]
    internal XmlNodeToMathNodeTransform(Dictionary<string, string> descriptorNames, r creator)
    {
        m_ = descriptorNames ?? a();
        n_ = creator ?? r.a_;
    }

    private string k(string xmlName)
    {
        if (!m_.ContainsKey(xmlName))
        {
            return null;
        }

        return m_[xmlName];
    }

    private MathNodeDescriptor a(string xmlName, bool split = false, string descriptorName = null)
    {
        split = f_ ? false : split;
        if (descriptorName == null)
        {
            descriptorName = k(xmlName);
        }
        else
        {
            DebugTools.DevAssert(xmlName == null, null);
        }

        var descriptor = descriptorName.IsNotEmpty() ? n_.c(descriptorName) : null;
        return (split && descriptor != null && descriptor.SplitOposite != null ? n_.c(descriptor.SplitOposite) : null) ?? descriptor;
    }

    private static void j(string elementName)
    {
        throw new NotImplementedException(elementName + " functionality  is not implemented. currently (until Prime supports this functionality) this will go to Mathcad14Serializer class (DeserializeRegion function) and will be converted to an Image Region")
        {
            Data = { { "ElementName", elementName } }
        };
    }

    public MathNode Transform(XmlNode xmlMathRegionNode, WorksheetXmlTransformArgs worksheetXmlTransformArgs, int adjustMaxRecursionDepthBy = 0)
    {
        e_ = 0;
        d__ = 211 + adjustMaxRecursionDepthBy;
        var node = n((XmlElement)xmlMathRegionNode, worksheetXmlTransformArgs);
        if (node != null && !node.IsRooted)
        {
            node = new RootMathNode(node);
        }

        return node;
    }

    public MathNode TransformToEditable(XmlNode xmlMathRegionNode, WorksheetXmlTransformArgs worksheetXmlTransformArgs, int adjustMaxRecursionDepthBy = 0)
    {
        var node = Transform(xmlMathRegionNode, worksheetXmlTransformArgs, adjustMaxRecursionDepthBy);
        node.MakeEditable();
        return node;
    }

    private MathNode m(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var data = (ListBoxScriptableControlData)InputControlDataCreator.Create("ScriptableControl", InputControlTypes.ListBoxScriptableControl);
        data.Sort = bool.Parse(element.GetAttribute("Sort"));
        data.Count = int.Parse(element.GetAttribute("Count"));
        data.FlowDirection = (FlowDirection)Enum.Parse(typeof(FlowDirection), element.GetAttribute("FlowDirection"));
        var piggyback = a(data, element, args);
        if (piggyback != null)
        {
            return piggyback;
        }

        return n_.a("ScriptableControl", InputControlTypes.ListBoxScriptableControl, data, null);
    }

    private MathNode l(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var data = (CheckBoxScriptableControlData)InputControlDataCreator.Create("ScriptableControl", InputControlTypes.CheckBoxScriptableControl);
        data.FlowDirection = (FlowDirection)Enum.Parse(typeof(FlowDirection), element.GetAttribute("FlowDirection"));
        var piggyback = a(data, element, args);
        if (piggyback != null)
        {
            return piggyback;
        }

        return n_.a("ScriptableControl", InputControlTypes.CheckBoxScriptableControl, data, null);
    }

    private MathNode k(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var data = (TextBoxScriptableControlData)InputControlDataCreator.Create("ScriptableControl", InputControlTypes.TextBoxScriptableControl);
        data.TextAlignment = (TextAlignment)Enum.Parse(typeof(TextAlignment), element.GetAttribute("TextAlignment"));
        data.AcceptsReturn = bool.Parse(element.GetAttribute("AcceptsReturn"));
        var attribute = element.GetAttribute("Border");
        if (attribute.IsNotEmpty())
        {
            data.Border = bool.Parse(attribute);
        }

        attribute = element.GetAttribute("ReadOnly");
        if (attribute.IsNotEmpty())
        {
            data.IsReadOnly = bool.Parse(attribute);
        }

        var piggyback = a(data, element, args);
        if (piggyback != null)
        {
            return piggyback;
        }

        return n_.a("ScriptableControl", InputControlTypes.TextBoxScriptableControl, data, null);
    }

    private MathNode j(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var data = (SliderScriptableControlData)InputControlDataCreator.Create("ScriptableControl", InputControlTypes.SliderScriptableControl);
        data.IsSnapToTickEnabled = bool.Parse(element.GetAttribute("IsSnapToTickEnabled"));
        var attribute = element.GetAttribute("Border");
        if (attribute.IsNotEmpty())
        {
            data.Border = bool.Parse(attribute);
        }

        data.Minimum = double.Parse(element.GetAttribute("Minimum"), CultureInfo.InvariantCulture);
        data.Maximum = double.Parse(element.GetAttribute("Maximum"), CultureInfo.InvariantCulture);
        if (element.HasAttribute("ShowMinMax"))
        {
            data.ShowMinMax = bool.Parse(element.GetAttribute("ShowMinMax"));
        }

        if (element.HasAttribute("Invert"))
        {
            data.Invert = bool.Parse(element.GetAttribute("Invert"));
        }

        data.TickFrequency = double.Parse(element.GetAttribute("TickFrequency"), CultureInfo.InvariantCulture);
        data.LargeChange = double.Parse(element.GetAttribute("LargeChange"), CultureInfo.InvariantCulture);
        data.SmallChange = double.Parse(element.GetAttribute("SmallChange"), CultureInfo.InvariantCulture);
        data.Orientation = (Orientation)Enum.Parse(typeof(Orientation), element.GetAttribute("Orientation"));
        data.TickPlacement = (TickPlacement)Enum.Parse(typeof(TickPlacement), element.GetAttribute("TickPlacement"));
        var piggyback = a(data, element, args);
        if (piggyback != null)
        {
            return piggyback;
        }

        return n_.a("ScriptableControl", InputControlTypes.SliderScriptableControl, data, null);
    }

    private MathNode i(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var data = (ButtonScriptableControlData)InputControlDataCreator.Create("ScriptableControl", InputControlTypes.ButtonScriptableControl);
        var piggyback = a(data, element, args);
        if (piggyback != null)
        {
            return piggyback;
        }

        return n_.a("ScriptableControl", InputControlTypes.ButtonScriptableControl, data, null);
    }

    private MathNode h(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var data = (RadioButtonScriptableControlData)InputControlDataCreator.Create("ScriptableControl", InputControlTypes.RadioButtonScriptableControl);
        data.FlowDirection = (FlowDirection)Enum.Parse(typeof(FlowDirection), element.GetAttribute("FlowDirection"));
        data.Orientation = (Orientation)Enum.Parse(typeof(Orientation), element.GetAttribute("Orientation"));
        var piggyback = a(data, element, args);
        if (piggyback != null)
        {
            return piggyback;
        }

        return n_.a("ScriptableControl", InputControlTypes.RadioButtonScriptableControl, data, null);
    }

    private MathNode a(IInputScriptableControlDataWithInputs data, XmlElement element, WorksheetXmlTransformArgs args)
    {
        MathNode result = null;
        data.Script = element.GetAttribute("Script");
        data.ScriptObjectControlName = element.GetAttribute("ScriptObjectControlName");
        var attribute = element.GetAttribute("InputFieldSExpression");
        if (attribute.IsNotEmpty())
        {
            data.InputFieldSExpression = attribute;
        }

        attribute = element.GetAttribute("RL");
        if (attribute.IsNotEmpty())
        {
            data.RL = Encoding.UTF8.GetString(Convert.FromBase64String(attribute));
        }

        attribute = element.GetAttribute("Foreground");
        if (attribute.IsNotEmpty())
        {
            data.Foreground = attribute;
        }

        attribute = element.GetAttribute("Background");
        if (attribute.IsNotEmpty())
        {
            data.Background = attribute;
        }

        attribute = element.GetAttribute("FontSize");
        if (attribute.IsNotEmpty())
        {
            data.FontSize = double.Parse(attribute, CultureInfo.InvariantCulture);
        }

        data.OutputFieldSize = b(element.ParentNode);
        data.SelectedValueIndex = double.Parse(element.GetAttribute("SelectedIndex"), CultureInfo.InvariantCulture);
        attribute = element.GetAttribute("IsInputFieldShown");
        if (attribute.IsNotEmpty())
        {
            data.IsInputsAreaShown = bool.Parse(attribute);
        }

        attribute = element.GetAttribute("IsNeedsCalculate");
        if (attribute.IsNotEmpty())
        {
            data.IsNeedsCalculate = bool.Parse(attribute);
        }

        attribute = element.GetAttribute("IsEvaluation");
        if (attribute.IsNotEmpty())
        {
            data.IsInputsExists = bool.Parse(attribute);
        }

        if (data is IInputResizableControlData resizable)
        {
            resizable.Width = int.Parse(element.GetAttribute("Width"));
            resizable.Height = int.Parse(element.GetAttribute("Height"));
        }

        data.EngineType = (InputControlEngineTypes)Enum.Parse(typeof(InputControlEngineTypes), element.GetAttribute("EngineType"));
        var values = new Collection<string>();
        var calculated = new List<object>();
        object[] inputsResultValue = null;
        foreach (XmlNode childNode in element.ChildNodes)
        {
            var child = childNode as XmlElement;
            switch (child?.LocalName)
            {
                case "vals":
                    foreach (var valueNode in child.ChildNodes)
                    {
                        values.Add(((XmlElement)valueNode).InnerText);
                    }

                    break;
                case "calcs":
                    foreach (XmlElement calcNode in child.ChildNodes)
                    {
                        object value = calcNode.InnerText;
                        if (double.TryParse(value.ToString(), out var number))
                        {
                            value = number;
                        }

                        calculated.Add(value);
                    }

                    data.SelectedCalculatedValue = calculated;
                    break;
                case "PiggybackNode":
                    inputsResultValue = new object[child.ChildNodes[0].ChildNodes.Count];
                    result = a((XmlElement)child.ChildNodes[0], data, args);
                    break;
            }
        }

        data.InputsResultValue = inputsResultValue;
        if (data is IInputControlDataWithValues withValues)
        {
            if (values.Count == 0 && withValues.Count > 0)
            {
                withValues.Values = new Collection<string>(new string[withValues.Count]);
            }
            else
            {
                withValues.Values = values;
            }
        }

        DebugTools.AssertNotNull(data, null);
        return result;
    }

    [SkipLocalsInit]
    private Size b(XmlNode parent)
    {
        if (parent?.FirstChild == null || parent.FirstChild.LocalName != "matrix")
        {
            return new Size(0.0, 1.0);
        }

        return new Size(int.Parse(parent.FirstChild.Attributes["cols"].Value), int.Parse(parent.FirstChild.Attributes["rows"].Value));
    }

    private MathNode a(XmlElement element, IInputScriptableControlDataWithInputs data, WorksheetXmlTransformArgs args)
    {
        var table = new af(element);
        return n_.a(new TableSize(1, table.a()), 0, new TableCoordinate(0, 0), new TableSize(1, table.a()), false, false, new InputScriptableWithInputNodeInfo(data), MatrixHelper.SwapRowsColumns(table.a(), 1, a(element.ChildNodes, 0, args)));
    }

    private MathNode g(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var rows = int.Parse(element.GetAttribute("rows"), CultureInfo.InvariantCulture);
        var cols = int.Parse(element.GetAttribute("cols"), CultureInfo.InvariantCulture);
        var selectedRow = int.Parse(element.GetAttribute("SelectedRow"), CultureInfo.InvariantCulture);
        var prefix = element.GetAttribute("ComboBoxPrefix");
        IList<string> titles = null;
        List<MathNode> values = null;
        List<MathNode> units = null;
        foreach (XmlNode childNode in element.ChildNodes)
        {
            var child = childNode as XmlElement;
            bool previous;
            switch (child?.LocalName)
            {
                case "ComboBoxRowNames":
                    titles = child.ChildNodes.Cast<XmlElement>().Select(c_.b ?? (c_.b = c_.a_.a)).ToList();
                    break;
                case "ComboBoxScaleFactors":
                    units = c(child.ChildNodes, args);
                    break;
                case "ComboBoxValues":
                {
                    previous = o;
                    o = true;
                    try
                    {
                        values = c(child.ChildNodes, args);
                    }
                    finally
                    {
                        o = previous;
                    }

                    break;
                }
            }
        }

        var data = ComboBoxInputControlData.a(rows, cols, selectedRow, prefix, titles, units, values);
        DebugTools.AssertNotNull(data, null);
        return n_.a(new ComboBoxControlNodeInfo(data));
    }

    private List<MathNode> c(XmlNodeList nodes, WorksheetXmlTransformArgs args)
    {
        var list = new List<MathNode>();
        foreach (XmlElement node in nodes)
        {
            var item = n(node, args);
            list.Add(item);
        }

        return list;
    }

    private bool i(string text)
    {
        return text.EndsWith("B") || text.EndsWith("O") || text.EndsWith("H");
    }

    private void a(string numberBase, out string suffix)
    {
        suffix = "";
        suffix = numberBase switch
        {
            "2" => "b",
            "8" => "o",
            "16" => "h",
            _ => suffix,
        };
    }

    private MathNode h(string text)
    {
        var parts = text.ToUpper().Split(new string[1] { "E" }, StringSplitOptions.RemoveEmptyEntries);
        DebugTools.DevAssert(parts.Length == 2, null);
        return MathNode.Utilities.a(parts[0], int.Parse(parts[1]), n_);
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad calls Match with callvirt on the new Regex, which this C# compiler emits as call")]
    private static bool g(string text) => throw MirrorStub.NotImplemented();

    [SkipLocalsInit]
    private static void a(ref string text, out int numberBase)
    {
        numberBase = 10;
        if (text.Length > 1)
        {
            if (text.EndsWith("b", false, CultureInfo.InvariantCulture))
            {
                numberBase = 2;
            }
            else if (text.EndsWith("o", false, CultureInfo.InvariantCulture))
            {
                numberBase = 8;
            }
            else if (text.EndsWith("h", false, CultureInfo.InvariantCulture))
            {
                numberBase = 16;
            }

            if (numberBase != 10)
            {
                text = text.TrimEnd(text[text.Length - 1]);
            }
        }
    }

    private static double a(string text, int numberBase)
    {
        var result = 0.0;
        var negative = text[0].Equals('-');
        if (negative)
        {
            text = text.Substring(1);
        }

        int integerDigits;
        int fractionDigits;
        var point = text.IndexOf('.');
        if (point != -1)
        {
            integerDigits = point;
            fractionDigits = text.Length - point - 1;
        }
        else
        {
            integerDigits = text.Length;
            fractionDigits = 0;
        }

        for (var power = integerDigits - 1; power >= 0; power--)
        {
            var digit = int.Parse(text[integerDigits - power - 1].ToString(), NumberStyles.HexNumber);
            result += digit * Math.Pow(numberBase, power);
        }

        for (var position = 1; position <= fractionDigits; position++)
        {
            var digit = int.Parse(text[point + position].ToString(), NumberStyles.HexNumber);
            result += digit * Math.Pow(numberBase, -position);
        }

        if (!negative)
        {
            return result;
        }

        return -result;
    }

    private static bool a(double value, string text)
    {
        if (!(value < 0.0))
        {
            if (value == 0.0)
            {
                return text[0].Equals('-');
            }

            return false;
        }

        return true;
    }

    private static bool f(string text)
    {
        return !text.IsNullOrEmpty() && text[0].Equals('-');
    }

    public static bool IsMC14Document(XmlNode node)
    {
        return node.NamespaceURI == "http://schemas.mathsoft.com/math30";
    }

    public static string RemoveMinusSignFromString(string text)
    {
        if ((AssertionE)DebugTools.DevAssert(text[0].Equals('-'), "This number should be negative with a minus sign in the start.") == AssertionE.Passed)
        {
            text = text.Substring(1);
        }

        return text;
    }

    private MathNode f(XmlElement element, WorksheetXmlTransformArgs args)
    {
        if (!IsMC14Document(element))
        {
            return e(element, args);
        }

        MathNode result = null;
        if (element.LocalName == "define" && element.ChildNodes.Count == 2)
        {
            var left = element.ChildNodes[0] as XmlElement;
            if (left != null)
            {
                var right = element.ChildNodes[1] as XmlElement;
                if (right != null)
                {
                    var unwrappedLeft = ScrapWrappingParenthesesFromExpression(left);
                    if (unwrappedLeft != null)
                    {
                        left = unwrappedLeft;
                    }

                    var unwrappedRight = ScrapWrappingParenthesesFromExpression(right);
                    if (unwrappedRight != null)
                    {
                        right = unwrappedRight;
                    }

                    string functionName;
                    if (left.LocalName == "id" && right.LocalName == "id")
                    {
                        var leftNode = n(left, args);
                        var rightNode = n(right, args);
                        if (leftNode.IsEquivalentTo(rightNode))
                        {
                            var keyword = FormattedString.CreateEditable("clear");
                            keyword.Insert(keyword.Length, "sym", 1);
                            var keywordNode = n_.a(keyword);
                            result = n_.a(keywordNode, IdLabels.Keyword, leftNode);
                        }
                        else
                        {
                            result = n_.a("DEFINITION", leftNode, rightNode);
                        }
                    }

                    if (result == null && element.FirstChild.LocalName == "function" && element.FirstChild.FirstChild.LocalName == "id")
                    {
                        functionName = element.FirstChild.FirstChild.InnerText;
                        if (functionName != null && d(functionName))
                        {
                            var arguments = new List<MathNode>();
                            arguments.AddRange(a(element.FirstChild.LastChild.ChildNodes, 0, args));
                            arguments.Add(n(element.LastChild as XmlElement, args));
                            result = n_.a("EVALUATION", n_.a(n_.b(functionName), IdLabels.Function, arguments.ToArray()));
                        }
                    }
                }
            }
        }

        if (result == null)
        {
            result = e(element, args);
        }

        if (result.Children.Count > 0 && (result.DescriptorName == "DEFINITION" || result.DescriptorName == "LOCAL_ASSIGNMENT"))
        {
            result.Children[0].AutoLabelIdDescendants(IdLabels.Variable);
        }

        return result;
    }

    public static XmlElement ScrapWrappingParenthesesFromExpression(XmlElement originalElement)
    {
        var element = originalElement;
        while (element != null && element.LocalName == "parens" && element.ChildNodes.Count == 1)
        {
            element = element.FirstChild as XmlElement;
        }

        return element;
    }

    private MathNode e(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var descriptor = a(element.LocalName, false, null);
        if (descriptor == null)
        {
            j(element.LocalName);
        }

        if (!element.HasChildNodes)
        {
            return n_.a(descriptor.DescriptorName, Array.Empty<MathNode>());
        }

        if (element.ChildNodes.Count == 1 && element.FirstChild.NodeType == XmlNodeType.Text)
        {
            if (element.Attributes["labels"] != null || element.Attributes["label"] != null)
            {
                var value = (element.Attributes["labels"] != null ? element.Attributes["labels"].Value : element.Attributes["label"].Value).Split(' ')[0];
                var label = (IdLabels)new IdLabelToStringConverter().ConvertBack(value, typeof(IdLabels), true, null);
                return n_.a(element.InnerText, label);
            }

            return n_.b(element.InnerText);
        }

        var childNodes = element.ChildNodes;
        var children = new List<MathNode>(childNodes.Count);
        q = (b_.b ??= new Func<string, IdLabels?>(b));
        var first = element.FirstChild as XmlElement;
        XmlElement unwrapped;
        if (IsMC14Document(element))
        {
            unwrapped = ScrapWrappingParenthesesFromExpression(first);
            if (unwrapped != null)
            {
                first = unwrapped;
            }
        }

        children.Add(n(first, args));
        q = (b_.a ??= new Func<string, IdLabels?>(a));
        for (var index = 1; index < childNodes.Count; index++)
        {
            a(args, childNodes, index, children);
        }

        var nodes = children.ToArray();
        return n_.a(descriptor.DescriptorName, nodes);
    }

    private void a(WorksheetXmlTransformArgs args, XmlNodeList nodes, int index, List<MathNode> children)
    {
        var node = nodes[index];
        var child = n((XmlElement)node, args);
        if (child != null)
        {
            children.Add(child);
        }
    }

    private MathNode d(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var descriptor = a(element.LocalName, false, null);
        if (descriptor == null)
        {
            j(element.LocalName);
        }

        if (!element.HasChildNodes)
        {
            throw new ArgumentException("Empty identifiers are not legal");
        }

        IdentifierNodeInfo info;
        if (IsMC14Document(element))
        {
            var text = b(element);
            info = new IdentifierNodeInfo(text)
            {
                IdLabel = a(element, text.Text)
            };
        }
        else
        {
            var text = c(element);
            info = a(element, text);
        }

        var node = n_.b(descriptor.DescriptorName, info);
        if (info.algorithm != string.Empty)
        {
            node.a(info.algorithm);
        }

        return node;
    }

    private static IdentifierNodeInfo a(XmlElement element, FormattedString text)
    {
        var info = new IdentifierNodeInfo(text);
        try
        {
            IdLabels? idLabel = null;
            if (element.Attributes["labels"] != null || element.Attributes["label"] != null)
            {
                var value = (element.Attributes["labels"] != null ? element.Attributes["labels"].Value : element.Attributes["label"].Value).Split(' ')[0];
                idLabel = (IdLabels?)new IdLabelToStringConverter().ConvertBack(value, typeof(IdLabels), true, null);
            }

            var contextual = element.Attributes["label-is-contextual"];
            var unresolved = !idLabel.HasValue || (contextual == null || !XmlConvert.ToBoolean(contextual.Value));
            if (unresolved)
            {
                info.IdLabel = idLabel;
            }
            else
            {
                info.ResolvedIdLabel = idLabel.Value;
            }

            var algorithm = element.Attributes["algorithm"];
            if (algorithm != null)
            {
                info.algorithm = algorithm.Value;
            }
        }
        catch (Exception innerException)
        {
            throw new InvalidOperationException(string.Format("Error in CreateIdentifierInfoNodeFromPrimeXml:\n element: '{0}'\n idNodeInfo.'{1}'", (element != null) ? element.OuterXml : "null", info), innerException);
        }

        return info;
    }

    private static FormattedString c(XmlElement element)
    {
        var spans = element.GetElementsByTagName("Span", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
        if (spans.Count != 0)
        {
            if (spans[0].ChildNodes[0].NodeType == XmlNodeType.Text)
            {
                spans[0].ChildNodes[0].Value = spans[0].ChildNodes[0].Value.Trim();
            }

            return FormattedString.CreateReadOnlyFromXmlString(spans[0].OuterXml);
        }

        if (element.FirstChild is XmlText)
        {
            return FormattedString.CreateReadOnly(element.FirstChild.Value);
        }

        return FormattedString.CreateReadOnly();
    }

    private static FormattedString b(XmlElement element)
    {
        var source = e(element.FirstChild.Value);
        var subscript = element.Attributes["subscript"];
        var subscriptDepth = 0;
        var stringToInsert = string.Empty;
        if (subscript != null)
        {
            if (string.IsNullOrEmpty(subscript.Value))
            {
                stringToInsert = ".";
            }
            else
            {
                stringToInsert = subscript.Value.Replace(' ', '_');
                subscriptDepth = 1;
            }
        }

        var text = FormattedString.CreateEditable(source);
        text.Insert(text.Length, stringToInsert, subscriptDepth);
        return text;
    }

    private static string e(string name)
    {
        return (name switch
        {
            "svd" => "svdold",
            "svd2" => "svd",
            "fullfact" => "fullfact2",
            "fractfact" => "fractfact2",
            "boxwilson" => "boxwilson2",
            _ => name,
        }).Replace(' ', '_');
    }

    private IdLabels? a(XmlElement element, string text)
    {
        var value = element.FirstChild.Value;
        return a(q(value), a((XmlNode)element, text));
    }

    private static IdLabels? a(XmlNode node, string text)
    {
        var module = node.Attributes["module"];
        if (module != null)
        {
            return a(module.Value, text);
        }

        return null;
    }

    private MathNode a(string descriptorName, XmlNodeList nodes, int start, WorksheetXmlTransformArgs args)
    {
        var children = a(nodes, start, args);
        return n_.a(descriptorName, children);
    }

    private MathNode a(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var postfix = element.GetAttribute("fixity").Equals("postfix");
        var function = n((XmlElement)element.FirstChild, args);
        if (function.DescriptorName == "PLACEHOLDER")
        {
            function = n_.a("EMPTY_FUNCTION_NAME", Array.Empty<MathNode>());
        }

        var arguments = a(element.ChildNodes, 1, args);
        var argumentList = n_.a(arguments);
        if (postfix && arguments.Length == 1)
        {
            var scaled = new MathNode[2]
            {
                arguments[0],
                function
            };
            return n_.a("SCALE", scaled);
        }
        else
        {
            var nodes = new MathNode[2] { function, argumentList };
            return n_.a("APPLY", nodes);
        }
    }

    private MathNode k(XmlNode node, WorksheetXmlTransformArgs args)
    {
        MathNode[] children = null;
        if (node.FirstChild.LocalName != "integral")
        {
            return null;
        }

        if ("lambda" == node.ChildNodes[1].LocalName)
        {
            var bounds = a(node);
            children = a(node.ChildNodes[1].ChildNodes, bounds, args).ToArray();
        }

        var integral = n_.a("INTEGRAL", children);
        if (node.LastChild.LocalName == "algorithm")
        {
            integral.Algorithm = node.LastChild.InnerText;
        }

        return integral;
    }

    private static XmlNode[] a(XmlNode node)
    {
        XmlNode lower = null;
        XmlNode upper = null;
        if (IsMC14Document(node))
        {
            if (node.SelectSingleNode("ml:bounds", XmlWorksheetData.Mathcad14NameSpaceManager) != null)
            {
                lower = node.SelectSingleNode("ml:bounds/*[1]", XmlWorksheetData.Mathcad14NameSpaceManager);
                upper = node.SelectSingleNode("ml:bounds/*[2]", XmlWorksheetData.Mathcad14NameSpaceManager);
            }
        }
        else
        {
            lower = node.SelectSingleNode("ml:lowerBound/*", XmlWorksheetData.McdxNameSpaceManager);
            upper = node.SelectSingleNode("ml:upperBound/*", XmlWorksheetData.McdxNameSpaceManager);
        }

        return new XmlNode[2] { lower, upper };
    }

    private MathNode j(XmlNode node, WorksheetXmlTransformArgs args)
    {
        MathNode[] children = null;
        string descriptorName;
        var localName = node.FirstChild.LocalName;
        switch (localName)
        {
            case "derivative":
                descriptorName = "DERIVATIVE";
                if (IsMC14Document(node) && DebugTools.AssertNotNull(args.MathPresentation, null).Passed)
                {
                    var style = node.FirstChild.Attributes?["style"] != null ? node.FirstChild.Attributes["style"].Value : "default";
                    if (style == "partial" || (style == "default" && args.MathPresentation.getDerivativeStyle == presentationMathRenderingOperatorsDerivative.partial))
                    {
                        descriptorName = "PARTIAL_DERIVATIVE";
                    }
                }

                break;
            case "partDerivative":
                descriptorName = "PARTIAL_DERIVATIVE";
                break;
            default:
                DebugTools.FailAssertion(null, Array.Empty<object>());
                return null;
        }

        if (node.ChildNodes.Count >= 2 && node.ChildNodes[1].LocalName == "lambda")
        {
            var degree = node.ChildNodes.Count == 3 && node.ChildNodes[2].LocalName == "degree" ? node.ChildNodes[2].ChildNodes[0] : null;
            children = a(node.ChildNodes[1].ChildNodes, degree, args).ToArray();
        }

        return n_.a(descriptorName, children);
    }

    private MathNode i(XmlNode node, WorksheetXmlTransformArgs args)
    {
        if (node.FirstChild.LocalName != "limit")
        {
            return null;
        }

        var children = h(node, args);
        return n_.a("LIMIT", children.ToArray());
    }

    private List<MathNode> h(XmlNode node, WorksheetXmlTransformArgs args)
    {
        var list = new List<MathNode>();
        if (node.ChildNodes.Count != 3 || "lambda" != node.ChildNodes[1].LocalName)
        {
            return list;
        }

        list.AddRange(b(node.ChildNodes[1].ChildNodes, args));
        list.Insert(1, n((XmlElement)node.ChildNodes[2], args));
        var side = new LimitSideNodeInfo();
        if (node.FirstChild.Attributes != null && node.FirstChild.Attributes.GetNamedItem("direction") != null)
        {
            side.Value = node.FirstChild.Attributes.GetNamedItem("direction").Value == "right" ? LimitSideNodeInfo.LimitSide.RightHandSide : LimitSideNodeInfo.LimitSide.LeftHandSide;
        }

        list.Insert(2, n_.b("LIMIT_SIDE", side));
        return list;
    }

    private MathNode g(XmlNode node, WorksheetXmlTransformArgs args)
    {
        var children = new MathNode[3];
        children[0] = n_.c();
        children[1] = n_.c();
        children[2] = n((XmlElement)node.ChildNodes[1], args);
        return n_.a("SUMMATION", children);
    }

    private MathNode f(XmlNode node, WorksheetXmlTransformArgs args)
    {
        var descriptor = a(node.FirstChild.LocalName, false, null);
        MathNode[] children = null;
        if (node.ChildNodes[1] != null && "lambda" == node.ChildNodes[1].LocalName)
        {
            var variables = b(node.ChildNodes[1].ChildNodes, args);
            var bounds = a(node);
            var lower = bounds[0];
            var upper = bounds[1];
            var upperNode = n(upper as XmlElement, args);
            if (lower != null)
            {
                var lowerNode = n(lower as XmlElement, args);
                var rangeVariable = new MathNode[2]
                {
                    variables[0],
                    lowerNode
                };
                var definition = n_.a("LOCAL_RANGE_VAR_DEF", rangeVariable);
                children = new MathNode[3]
                {
                    definition,
                    upperNode,
                    variables[1]
                };
            }
            else
            {
                children = new MathNode[3]
                {
                    variables[0],
                    upperNode,
                    variables[1]
                };
            }
        }

        return n_.a(descriptor.DescriptorName, children);
    }

    private MathNode e(XmlNode node, WorksheetXmlTransformArgs args)
    {
        var descriptor = a(node.LocalName, false, null);
        var childNodes = node.ChildNodes;
        var list = new List<MathNode>();
        list.AddRange(c(node, args));
        var isAlternateFormPairNary = false;
        for (var index = 2; index < childNodes.Count; index++)
        {
            if (childNodes[index].LocalName == "else")
            {
                list.Add(n((XmlElement)childNodes[index].FirstChild, args));
                continue;
            }

            if (childNodes[index].LocalName == "alsoif")
            {
                isAlternateFormPairNary = true;
            }

            list.AddRange(c(childNodes[index], args));
        }

        var result = n_.a(descriptor.DescriptorName, list.ToArray());
        result.IsAlternateFormPairNary = isAlternateFormPairNary;
        return result;
    }

    private bool a(XmlElement element)
    {
        var xElement = XmlHelper.XmlNodeToXElement(element);
        if (IsMC14Document(element) && xElement != null)
        {
            return MC14MathConversionValidation.IsValidGradientExpression(xElement);
        }

        return false;
    }

    private MathNode d(XmlNode node, WorksheetXmlTransformArgs args)
    {
        var descriptor = n_.c("GRADIENT");
        MathNode result = null;
        if (descriptor != null)
        {
            var children = new MathNode[descriptor.ChildCount];
            var index = n((XmlElement)node.ChildNodes[0], args);
            if (index != null && index.DescriptorName == "MATRIX_INDEX" && index.ChildCount == 2 && index.Children[0].NodeInfoValueAsString == descriptor.OperatorSymbol.ToString())
            {
                children[0] = index.Children[1];
                children[1] = n((XmlElement)node.ChildNodes[1], args);
                result = n_.a("GRADIENT", children);
            }
        }

        if (result == null)
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }

        return result;
    }

    [SkipLocalsInit]
    private List<MathNode> c(XmlNode node, WorksheetXmlTransformArgs args)
    {
        return new List<MathNode>
        {
            n((XmlElement)node.ChildNodes[0].FirstChild, args),
            n((XmlElement)node.ChildNodes[1].FirstChild, args)
        };
    }

    private List<MathNode> a(XmlNodeList nodes, XmlNode[] bounds, WorksheetXmlTransformArgs args)
    {
        var list = a(bounds, args);
        var reversed = b(nodes, args);
        reversed.Reverse();
        list.AddRange(reversed);
        return list;
    }

    private List<MathNode> a(XmlNodeList nodes, XmlNode degree, WorksheetXmlTransformArgs args)
    {
        var item = n(degree as XmlElement, args);
        var list = b(nodes, args);
        list.Insert(1, item);
        return list;
    }

    private List<MathNode> a(XmlNode[] nodes, WorksheetXmlTransformArgs args)
    {
        return new List<MathNode>(2)
        {
            n(nodes[0] as XmlElement, args),
            n(nodes[1] as XmlElement, args)
        };
    }

    private List<MathNode> b(XmlNodeList nodes, WorksheetXmlTransformArgs args)
    {
        var list = new List<MathNode>(2);
        if (args.NameSpaceManager == XmlWorksheetData.Mathcad14NameSpaceManager && nodes[0].LocalName == "boundVars" && nodes[0].FirstChild.LocalName == "parens" && nodes[0].FirstChild.FirstChild.LocalName == "id")
        {
            list.Add(n(nodes[0].FirstChild.FirstChild as XmlElement, args));
        }
        else
        {
            list.Add(n(nodes[0].FirstChild as XmlElement, args));
        }

        list.Add(n(nodes[1] as XmlElement, args));
        return list;
    }

    private MathNode a(XmlNodeList nodes, WorksheetXmlTransformArgs args)
    {
        var children = a(nodes, 0, args);
        return n_.a(children);
    }

    private MathNode b(XmlNode node, WorksheetXmlTransformArgs args)
    {
        var scale = n_.a("RSCALE", Array.Empty<MathNode>());
        if (AssertionE.Failed == (AssertionE)DebugTools.DevAssert(node != null && node.FirstChild != null, null))
        {
            return scale;
        }

        if (IsMC14Document(node))
        {
            if (node.FirstChild.LocalName == "id" && node.FirstChild.InnerXml == "%")
            {
                scale[1] = n_.a("APPLY", n_.a("PERCENT", n_.b("1")));
            }
            else
            {
                var unit = a(node, args);
                b(unit);
                scale[1] = unit;
            }
        }
        else
        {
            var unit = a(node, args);
            a(unit);
            scale[1] = unit;
        }

        return scale;
    }

    private MathNode a(XmlNode node, WorksheetXmlTransformArgs args)
    {
        return n((XmlElement)node.FirstChild, args);
    }

    private static void b(MathNode node)
    {
        if (node.DescriptorName.Equals("IDENTIFIER"))
        {
            ((IdentifierNodeInfo)node.NodeInfo).IdLabel = IdLabels.None;
        }

        foreach (var child in node.Children)
        {
            b(child);
        }
    }

    private static void a(MathNode node)
    {
        if (node.DescriptorName.Equals("IDENTIFIER") && ((IdentifierNodeInfo)node.NodeInfo).IdLabel == IdLabels.None && ((IdentifierNodeInfo)node.NodeInfo).ResolvedIdLabel == IdLabels.None)
        {
            ((IdentifierNodeInfo)node.NodeInfo).ResolvedIdLabel = IdLabels.Unit;
        }

        foreach (var child in node.Children)
        {
            a(child);
        }
    }

    [SkipLocalsInit]
    private static bool d(string name)
    {
        return name == "WRITERGB" || name == "WRITE_HLS" || name == "WRITE_HSV" || name == "WRITEBMP" || name == "WRITEPRN"
            || name == "WRITEBIN" || name == "WRITERAW" || name == "WRITEWAV" || name == "APPENDPRN";
    }

    private static IdLabels? c(string text)
    {
        var number = int.Parse(text, CultureInfo.InvariantCulture);
        if (1 != number)
        {
            return null;
        }

        return IdLabels.Constant;
    }

    private static IdLabels? b(string name)
    {
        switch (name)
        {
            case "Find":
            case "root":
            case "Minerr":
            case "Minimize":
            case "Maximize":
            case "Odesolve":
            case "Pdesolve":
            case "if":
                return IdLabels.Keyword;
            case "CTOL":
            case "ORIGIN":
            case "TOL":
            case "CWD":
            case "PRNCOLWIDTH":
            case "PRNCOLPRECISION":
                return IdLabels.System;
            default:
                return null;
        }
    }

    private static IdLabels? a(string name)
    {
        switch (name)
        {
            case "Find":
            case "root":
            case "Minerr":
            case "Minimize":
            case "Maximize":
            case "Odesolve":
            case "Pdesolve":
            case "if":
                return IdLabels.Keyword;
            default:
                return null;
        }
    }

    private static IdLabels? a(params IdLabels?[] labels)
    {
        IdLabels? result = null;
        foreach (var label in labels)
        {
            if (!result.HasValue)
            {
                result = label;
            }
            else if (result != label && label.HasValue)
            {
                result = null;
                break;
            }
        }

        return result;
    }

    private static IdLabels? a(string module, string text)
    {
        switch (module)
        {
            case "unit":
                return IdLabels.Unit;
            case "mc":
                switch (text)
                {
                    case "∞":
                    case "e":
                    case "π":
                    case "γ":
                    case "NaN":
                        return IdLabels.Constant;
                    default:
                        return IdLabels.Function;
                }
            case "user":
                return IdLabels.Function;
            default:
                return null;
        }
    }

    private MathNode n(XmlElement element, WorksheetXmlTransformArgs args)
    {
        if (++e_ > d__)
        {
            e_ = 0;
            throw new EquationXmlParseErrorException("Maximum Recursion Depth Exceeded", EquationXmlParseErrorException.ErrorCodes.MaxRecursionDepthExceeded);
        }

        MathNode result = null;
        try
        {
            if (element == null)
            {
                result = n_.c();
            }
            else
            {
                switch (element.LocalName)
                {
                    case "result":
                        break;
                    case "unitOverride":
                        result = b((XmlNode)element, args);
                        break;
                    case "sequence":
                    {
                        var nodes = a(element.ChildNodes, 0, args);
                        MathNode swapped;
                        if (IsMC14Document(element) && element.PreviousSibling != null && element.PreviousSibling.LocalName == "id" && (element.PreviousSibling.InnerText.Equals("WRITEEXCEL") || element.PreviousSibling.InnerText.Equals("WRITECSV")))
                        {
                            swapped = nodes[1];
                            nodes[1] = nodes[0];
                            nodes[0] = swapped;
                        }

                        if (IsMC14Document(element) && element.ParentNode != null && element.ParentNode.LocalName == "for" && element == element.ParentNode.FirstChild.NextSibling)
                        {
                            result = n_.a(1, nodes.Length, nodes);
                            break;
                        }

                        MathNode separated;
                        switch (nodes.Length)
                        {
                            case 0:
                                separated = n_.a("ARGUMENT_SEPARATOR", Array.Empty<MathNode>());
                                break;
                            case 1:
                            case 2:
                                separated = n_.a("ARGUMENT_SEPARATOR", nodes);
                                break;
                            default:
                            {
                                separated = n_.a("ARGUMENT_SEPARATOR", nodes[0], nodes[1]);
                                for (var index = 2; index < nodes.Length; index++)
                                {
                                    separated = n_.a("ARGUMENT_SEPARATOR", separated, nodes[index]);
                                }

                                break;
                            }
                        }

                        result = separated;
                        break;
                    }
                    case "boundVars":
                        result = a(element.ChildNodes, args);
                        break;
                    case "unitedValue":
                        result = n_.a("SCALE", n(element.ChildNodes[0] as XmlElement, args), n(element.ChildNodes[1] as XmlElement, args));
                        break;
                    case "matrix":
                        var table = new af(element);
                        var rows = table.b();
                        var cols = table.a();
                        var isDisplay = element.FirstChild.LocalName == "display";
                        var start = isDisplay ? 1 : 0;
                        result = n_.a(rows, cols, MatrixHelper.SwapRowsColumns(cols, rows, a(element.ChildNodes, start, args)));
                        if (isDisplay)
                        {
                            var display = (XmlElement)element.FirstChild;
                            var info = (MatrixNodeInfo)result.NodeInfo;
                            if (display.HasAttribute("offset"))
                            {
                                info.ViewportOffset = (TableCoordinate)new TableCoordinateConverter().ConvertFromString(display.GetAttribute("offset"));
                            }

                            if (display.HasAttribute("size"))
                            {
                                info.ViewportSize = (TableSize)new TableSizeConverter().ConvertFromString(display.GetAttribute("size"));
                            }
                        }

                        break;
                    case "provenance":
                        result = n(element.LastChild as XmlElement, args);
                        break;
                    case "real":
                        try
                        {
                            result = a(element, false);
                        }
                        catch (FormatException)
                        {
                            result = c(element, args);
                        }

                        break;
                    case "mixed":
                    {
                        if (element.ChildNodes.Count == 3)
                        {
                            var fraction = new MathNode[2];
                            fraction[0] = n((XmlElement)element.ChildNodes[1].FirstChild, args);
                            fraction[1] = n((XmlElement)element.ChildNodes[2].FirstChild, args);
                            var division = n_.a("DIVISION", fraction);
                            fraction[0] = n((XmlElement)element.ChildNodes[0].FirstChild, args);
                            fraction[1] = division;
                            result = n_.a("ADDITION", fraction);
                            break;
                        }

                        throw new NotImplementedException("The MathNode Mixed with less than 3 children is not implemented.");
                    }
                    case "ComboBoxControl":
                        result = g(element, args);
                        break;
                    case "CheckBoxScriptableControl":
                        result = l(element, args);
                        break;
                    case "ListBoxScriptableControl":
                        result = m(element, args);
                        break;
                    case "ButtonScriptableControl":
                        result = i(element, args);
                        break;
                    case "RadioButtonScriptableControl":
                        result = h(element, args);
                        break;
                    case "SliderScriptableControl":
                        result = j(element, args);
                        break;
                    case "TextBoxScriptableControl":
                        result = k(element, args);
                        break;
                    case "str":
                        result = n_.a(element.InnerText);
                        break;
                    case "unitMonomial":
                        result = XmcdToMathNodeTransform.Default.BuildUnitMonomial(element);
                        break;
                    case "integral":
                        j(element.LocalName);
                        break;
                    case "id":
                        result = d(element, args);
                        break;
                    case "chem":
                        j(element.LocalName);
                        break;
                    case "range":
                        f_ = IsMC14Document(element);
                        try
                        {
                            if (element.FirstChild.LocalName == "sequence")
                            {
                                var stepRange = new MathNode[3];
                                stepRange[0] = n((XmlElement)element.FirstChild.FirstChild, args);
                                stepRange[1] = n((XmlElement)element.FirstChild.LastChild, args);
                                stepRange[2] = n((XmlElement)element.LastChild, args);
                                result = n_.a("STEPRANGE", stepRange);
                            }
                            else
                            {
                                result = a("RANGE", element.ChildNodes, 0, args);
                            }
                        }
                        finally
                        {
                            f_ = false;
                        }

                        break;
                    case "imag":
                        result = a(element, true);
                        break;
                    case "complex":
                    {
                        if (element.ChildNodes.Count < 2)
                        {
                            result = a((XmlNode)element, args);
                            break;
                        }

                        var parts = new MathNode[2];
                        var imaginary = (XmlElement)element.LastChild;
                        var positive = true;
                        if (imaginary != null)
                        {
                            var text = imaginary.InnerText;
                            text.TrimStart(null);
                            if (text.StartsWith("-"))
                            {
                                positive = false;
                                imaginary.InnerText = text.Substring(1);
                            }
                        }

                        parts[0] = n((XmlElement)element.FirstChild, args);
                        parts[1] = n((XmlElement)element.LastChild, args);
                        result = positive ? n_.a("ADDITION", parts) : n_.a("SUBTRACTION", parts);
                        break;
                    }
                    case "numol":
                        result = n_.b(element.LocalName);
                        if (IsMC14Document(element) && element.HasAttribute("method") && element.GetAttribute("method") != "5-pt-diff")
                        {
                            result.Algorithm = g_[element.GetAttribute("method")];
                        }

                        break;
                    case "polyroots":
                        result = n_.b(element.LocalName);
                        if (IsMC14Document(element) && element.HasAttribute("method") && element.GetAttribute("method") != "laguerre")
                        {
                            result.Algorithm = g_[element.GetAttribute("method")];
                        }

                        break;
                    case "genfit":
                        result = n_.b(element.LocalName);
                        if (IsMC14Document(element) && element.HasAttribute("method") && element.GetAttribute("method") != "optimized levenberg-marquardt")
                        {
                            result.Algorithm = g_[element.GetAttribute("method")];
                        }

                        break;
                    case "Odesolve":
                    case "Pdesolve":
                        result = n_.a(element.LocalName, IdLabels.Keyword);
                        if (IsMC14Document(element) && element.HasAttribute("method") && element.GetAttribute("method") != "5-pt-diff" && element.GetAttribute("method") != "adams/bdf (auto)")
                        {
                            result.Algorithm = g_[element.GetAttribute("method")];
                        }

                        break;
                    case "Minerr":
                    case "Maximize":
                    case "Minimize":
                    case "Find":
                        result = n_.a(element.LocalName, IdLabels.Keyword);
                        if (IsMC14Document(element) && element.HasAttribute("method") && !element.GetAttribute("auto-method").Equals("true"))
                        {
                            var algorithm = g_[element.GetAttribute("method")];
                            if (element.ParentNode?.ParentNode?.ParentNode is XmlElement math && math.LocalName.Equals("math") && math.GetAttribute("optimize").Equals("true"))
                            {
                                algorithm += "-optimize";
                            }

                            result.Algorithm = algorithm;
                        }

                        break;
                    case "define":
                    case "globalDefine":
                    case "localDefine":
                        result = f(element, args);
                        break;
                    case "parens":
                        var parent = element.ParentNode;
                        var inner = element.FirstChild as XmlElement;
                        if (parent != null && "apply" == parent.LocalName && "indexer" == parent.FirstChild.LocalName && inner != null && inner.NextSibling == null && "sequence" == inner.LocalName)
                        {
                            result = c(inner, args);
                        }
                        else
                        {
                            result = c(element, args);
                        }

                        break;
                    case "symResult":
                        result = n((XmlElement)element.FirstChild, args);
                        break;
                    case "otherwise":
                        if (IsMC14Document(element))
                        {
                            var body = n((XmlElement)element.FirstChild, args);
                            result = n_.a("IF", n_.c(), n_.c(), body);
                        }

                        break;
                    default:
                        result = c(element, args);
                        break;
                }
            }
        }
        finally
        {
            e_--;
        }

        MathNode.Utilities.a(result, n_);
        return result;
    }

    private MathNode a(XmlElement element, bool imaginary)
    {
        MathNode node;
        var text = element.InnerText;
        var baseAttribute = element.GetAttribute("base");
        var symbol = imaginary ? element.GetAttribute("symbol") : string.Empty;
        var numberBase = 10;
        if (!string.IsNullOrEmpty(baseAttribute))
        {
            numberBase = int.Parse(baseAttribute);
        }

        if (numberBase == 10)
        {
            a(ref text, out numberBase);
        }

        if (numberBase == 10)
        {
            var match = a__.Match(text);
            if (match.Success)
            {
                node = n_.b(match.Groups["magnitude"].Value + symbol);
                if (match.Groups["sign"].Value == "-")
                {
                    node = n_.a("NEGATION", node);
                }

                return node;
            }

            if (i(text))
            {
                if (f(text))
                {
                    text = RemoveMinusSignFromString(text);
                    node = n_.a("NEGATION", n_.b(text));
                }
                else
                {
                    node = n_.b(text);
                }

                return node;
            }
        }

        if (numberBase != 10)
        {
            a(baseAttribute, out var suffix);
            if (f(text))
            {
                text = RemoveMinusSignFromString(text);
                node = n_.a("NEGATION", n_.b(text + suffix + symbol));
            }
            else
            {
                node = n_.b(text + suffix + symbol);
            }
        }
        else
        {
            var parsed = double.TryParse(text, out var number);
            var scientific = g(text);
            if (!parsed && !scientific)
            {
                DebugTools.FailAssertion("Unable to parse as a real element '{0}'", text);
                return n_.a(text + symbol);
            }

            var negative = a(number, text);
            if (negative)
            {
                text = RemoveMinusSignFromString(text);
            }

            if (scientific)
            {
                var value = h(text);
                node = imaginary ? MathNode.Utilities.a(value, symbol, NumberFormat.ExponentStyles.MultiplyByBaseToAPower, n_, o) : value;
                if (negative)
                {
                    node = n_.a("NEGATION", node);
                }
            }
            else
            {
                if (double.IsNaN(number))
                {
                    return n_.b(text + symbol);
                }

                if (negative)
                {
                    node = n_.a("NEGATION", n_.b(text + symbol));
                }
                else
                {
                    node = n_.b(text + symbol);
                }
            }
        }

        return node;
    }

    private MathNode b(XmlElement element, WorksheetXmlTransformArgs args)
    {
        var closure = new d_();
        closure.a_ = element;
        var first = closure.a_.FirstChild as XmlElement;
        var localName = first.LocalName;
        var split = string.Compare(true.ToString(), first.GetAttribute("split"), true) == 0;
        MathNodeDescriptor descriptor = null;
        switch (localName)
        {
            case "div":
                var inline = string.Compare(true.ToString(), first.GetAttribute("inline"), true) == 0;
                descriptor = a(null, split, inline ? "INLINE_DIVISION" : "DIVISION");
                break;
            case "vectorSum":
                return g((XmlNode)closure.a_, args);
            case "integral":
                var integral = k((XmlNode)closure.a_, args);
                var integralElement = closure.a_.FirstChild as XmlElement;
                if (integralElement != null && IsMC14Document(closure.a_) && integralElement.HasAttribute("algorithm"))
                {
                    integral.Algorithm = integralElement.GetAttribute("auto-algorithm").Equals("true") ? string.Empty : g_[integralElement.GetAttribute("algorithm")];
                }

                return integral;
            case "derivative":
            case "partDerivative":
                return j((XmlNode)closure.a_, args);
            case "conjugate":
                var conjugated = new MathNode[1];
                conjugated[0] = n((XmlElement)closure.a_.ChildNodes[1], args);
                return n_.a("CONJUGATE", conjugated);
            case "summation":
            case "product":
                return f((XmlNode)closure.a_, args);
            case "limit":
                return i((XmlNode)closure.a_, args);
            case "sqrt":
                var radicand = new MathNode[2];
                radicand[0] = n_.c();
                radicand[1] = n((XmlElement)closure.a_.ChildNodes[1], args);
                return n_.a("NTHROOT", radicand);
            case "mult":
                var percentIndex = 0;
                if (closure.a_.ChildNodes[1] != null && closure.a_.ChildNodes[1].InnerText == "%")
                {
                    percentIndex = 1;
                }

                if (closure.a_.ChildNodes[2] != null && closure.a_.ChildNodes[2].InnerText == "%")
                {
                    percentIndex = 2;
                }

                if (percentIndex > 0)
                {
                    var operand = new MathNode[1];
                    operand[0] = n((XmlElement)closure.a_.ChildNodes[3 - percentIndex], args);
                    return n_.a("PERCENT", operand);
                }

                descriptor = a(localName, split);
                break;
            case "id":
                if (closure.a_.GetAttribute("fixity").Equals("infix") && first.InnerText == "∈" && closure.a_.ChildNodes.Count == 3 && NumberSetStrings.Any(closure.a))
                {
                    descriptor = n_.c("ELEMENT_OF");
                }

                break;
            default:
                descriptor = a(localName, split);
                break;
        }

        if (descriptor != null && descriptor.ChildCount > 0 && descriptor.DescriptorName != "APPLY")
        {
            var result = a(descriptor.DescriptorName, closure.a_.ChildNodes, 1, args);
            if (IsMC14Document(closure.a_) && result.DescriptorName == "EQUAL_TO" && result[0].SExpression == "assume" && closure.a_.ParentNode != null)
            {
                if (closure.a_.ParentNode.LocalName == "command" || (closure.a_.ParentNode.LocalName == "sequence" && closure.a_.ParentNode.ParentNode is { } grandParent && grandParent.LocalName == "command"))
                {
                    var target = result[0];
                    result[0] = n_.b("ALL");
                    result = n_.a("ARGUMENT_SEPARATOR", target, result);
                }
            }

            return result;
        }

        if (a(closure.a_))
        {
            return d((XmlNode)closure.a_, args);
        }

        return null;
    }

    private MathNode c(XmlElement element, WorksheetXmlTransformArgs args)
    {
        if (element.ChildNodes.Count == 1 && element.FirstChild.NodeType == XmlNodeType.Text)
        {
            if (element.Attributes["labels"] != null || element.Attributes["label"] != null)
            {
                var value = (element.Attributes["labels"] != null ? element.Attributes["labels"].Value : element.Attributes["label"].Value).Split(' ')[0];
                var label = (IdLabels)new IdLabelToStringConverter().ConvertBack(value, typeof(IdLabels), true, null);
                return n_.a(element.InnerText, label);
            }

            return n_.b(element.InnerText);
        }

        var descriptor = a(element.LocalName, false, null);
        if (descriptor == null)
        {
            j(element.LocalName);
        }

        if (!element.HasChildNodes)
        {
            return n_.a(descriptor.DescriptorName, Array.Empty<MathNode>());
        }

        if (descriptor.DescriptorName == "APPLY" && element.FirstChild != null)
        {
            var unitOverride = b(element, args);
            if (unitOverride != null)
            {
                return unitOverride;
            }
        }

        if (descriptor.DescriptorName == "APPLY")
        {
            return a(element, args);
        }

        if (descriptor.DescriptorName == "IF" && !IsMC14Document(element))
        {
            return e((XmlNode)element, args);
        }

        if (element.LocalName == "symEval")
        {
            var nodes = a(element.ChildNodes, 0, args);
            var hasResult = element.LastChild.LocalName == "symResult";
            var count = nodes.Length - (hasResult ? 2 : 1);
            var keywords = new MathNode[count];
            for (var index = 0; index < count; index++)
            {
                keywords[index] = nodes[index + 1];
            }

            var stack = n_.a("SYMBOLIC_KEYWORD_STACK", keywords);
            if (!hasResult)
            {
                return n_.a(descriptor.DescriptorName, nodes[0], stack);
            }

            return n_.a(descriptor.DescriptorName, nodes[0], stack, nodes[nodes.Length - 1]);
        }

        return a(descriptor.DescriptorName, element.ChildNodes, 0, args);
    }

    private MathNode[] a(XmlNodeList nodes, int start, WorksheetXmlTransformArgs args)
    {
        var list = new List<MathNode>(nodes.Count - start);
        for (var xmlNode = nodes.Item(start); xmlNode != null; xmlNode = xmlNode.NextSibling)
        {
            MathNode node;
            var provenance = xmlNode.LocalName == "provenance" && IsMC14Document((XmlElement)xmlNode);
            if (provenance)
            {
                xmlNode = xmlNode.LastChild;
            }

            if (xmlNode.LocalName == "otherwise" && IsMC14Document((XmlElement)xmlNode))
            {
                var ifChildren = new List<MathNode>();
                if (xmlNode.ParentNode?.LocalName == "program" || (provenance && xmlNode.ParentNode?.ParentNode?.LocalName == "program"))
                {
                    var pending = new List<MathNode>();
                    int index;
                    for (index = list.Count - 1; index >= 0; index--)
                    {
                        var previous = list[index];
                        if (previous.DescriptorName != "IF" || previous.ChildCount > previous.FirstElementDescriptor.ChildCount)
                        {
                            break;
                        }
                    }

                    if (index < list.Count)
                    {
                        pending.AddRange(list.GetRange(index + 1, list.Count - index - 1));
                        list.RemoveRange(index + 1, list.Count - index - 1);
                    }

                    for (var pendingIndex = 0; pendingIndex < pending.Count; pendingIndex++)
                    {
                        ifChildren.Add(pending[pendingIndex][0].Clone());
                        ifChildren.Add(pending[pendingIndex][1].Clone());
                    }
                }

                if (ifChildren.Count == 0)
                {
                    ifChildren.Add(n_.c());
                    ifChildren.Add(n_.a("BODY", Array.Empty<MathNode>()));
                }

                var otherwise = n((XmlElement)xmlNode.FirstChild, args);
                otherwise = n_.a("BODY", otherwise);
                ifChildren.Add(otherwise);
                node = n_.a("IF", ifChildren.ToArray());
                if (node.ChildCount > node.FirstElementDescriptor.ChildCount + node.LastElementDescriptor.ChildCount)
                {
                    node.IsAlternateFormPairNary = true;
                }
            }
            else if (xmlNode.LocalName == "command")
            {
                node = n((XmlElement)xmlNode.FirstChild, args);
            }
            else if (provenance && xmlNode.LocalName == "sequence")
            {
                var sequence = a(xmlNode.ChildNodes, 0, args);
                list.AddRange(sequence);
                node = null;
            }
            else
            {
                node = n((XmlElement)xmlNode, args);
            }

            if (node != null)
            {
                list.Add(node);
            }

            if (provenance)
            {
                xmlNode = xmlNode.ParentNode;
            }
        }

        return list.ToArray();
    }

    partial class c_
    {
        static c_()
        {
            a_ = new c_();
        }
    }

    partial class d_
    {
        internal bool a(string text) => text == a_.ChildNodes[2].InnerText;
    }
}
