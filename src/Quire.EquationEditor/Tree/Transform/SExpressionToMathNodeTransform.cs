#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using Quire.Controls.Core;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree.Transform;

public partial class SExpressionToMathNodeTransform
{
    public static readonly SExpressionToMathNodeTransform Default = new SExpressionToMathNodeTransform(a(), r.a_);

    [MirrorName("a")]
    private readonly Dictionary<string, string> a_;

    [MirrorName("b")]
    private readonly r b_;

    private static Dictionary<string, string> a()
    {
        Dictionary<string, string> names = new Dictionary<string, string>();
        foreach (MathNodeDescriptor descriptor in DefaultDescriptorTable.Default.Values)
        {
            if (!string.IsNullOrEmpty(descriptor.OperatorSExpName))
            {
                names.Add(descriptor.OperatorSExpName, descriptor.DescriptorName);
            }
            if (!string.IsNullOrEmpty(descriptor.AlternateOperatorSExpName))
            {
                names.Add(descriptor.AlternateOperatorSExpName, descriptor.DescriptorName);
            }
        }
        return names;
    }

    internal SExpressionToMathNodeTransform(Dictionary<string, string> A_0, r A_1)
    {
        a_ = A_0;
        b_ = A_1;
    }

    public MathNode Transform(string sExpression)
    {
        SExpressionParser parser = new SExpressionParser
        {
            SExpression = sExpression
        };
        if (!parser.IsValid)
        {
            throw new InvalidSExpression(parser.ReasonInvalid);
        }
        return f(parser.Parsed);
    }

    public MathNode SafeTransform(string sExpression)
    {
        try
        {
            return Transform(sExpression);
        }
        catch
        {
            return null;
        }
    }

    private MathNodeDescriptor a(string A_0)
    {
        if (a_.ContainsKey(A_0))
        {
            string name = a_[A_0];
            return b_.c(name);
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    internal MathNode f(ParsedSExpression parsedSExpression) => e(parsedSExpression);

    private MathNode e(ParsedSExpression A_0)
    {
        if (!A_0.IsValid)
        {
            throw new InvalidSExpression("Logic Error: ParsedSExpression is Invalid");
        }
        MathNode node;
        if (A_0.HasValue)
        {
            node = d(A_0);
        }
        else
        {
            node = c(A_0);
        }
        if (node == null)
        {
            return null;
        }
        try
        {
            if (!string.IsNullOrEmpty(A_0.Label) && node.Label == string.Empty)
            {
                node.Label = A_0.Label;
            }
        }
        catch (MathNodeInvalidLabelException inner)
        {
            throw new InvalidSExpression(SExpressionParser.UnParse(A_0), inner);
        }
        return node;
    }

    private MathNode d(ParsedSExpression A_0)
    {
        string value = A_0.Value;
        if (A_0.IsString)
        {
            return b_.a(value);
        }
        if (a_.ContainsKey(value))
        {
            return b_.a(a_[value], Array.Empty<MathNode>());
        }
        if (LimitSideNodeInfo.IsSExpressionOf(value))
        {
            LimitSideNodeInfo info = new LimitSideNodeInfo(value);
            return b_.b("LIMIT_SIDE", info);
        }
        return b_.b(value);
    }

    private MathNode c(ParsedSExpression A_0)
    {
        List<ParsedSExpression> list = A_0.SExpList;
        if (list.Count == 1)
        {
            return e(list[0]);
        }
        ParsedSExpression first = list[0];
        if (first.HasList)
        {
            throw new InvalidSExpression(string.Format("MathNode s-expressions must have a value not a list as the 1st atom of a multi-atom list: {0}", SExpressionParser.UnParse(A_0)));
        }
        string value = first.Value;
        if (value == MathNodeToSExpressionTransform.IdLabelToken)
        {
            if (list.Count == 3)
            {
                return a(list[1], list[2]);
            }
            if (list.Count == 4)
            {
                return a(list[1], list[2], list[3]);
            }
            throw new InvalidSExpression(string.Format("ID label operator has wrong number of operands: {0}", SExpressionParser.UnParse(A_0)));
        }
        if (value == "@ID")
        {
            return b(A_0);
        }
        if (value.Contains("ComboBoxControl"))
        {
            return a(value, A_0);
        }
        if (value.Contains("ScriptableControl"))
        {
            return a(value, A_0, a(list.GetRange(3, list.Count - 4)));
        }
        if (value.ToLower() == MathNodeToSExpressionTransform.Numol || value.ToLower() == MathNodeToSExpressionTransform.Genfit || value.ToLower() == MathNodeToSExpressionTransform.Polyroots)
        {
            return a(A_0);
        }
        string algorithm = string.Empty;
        if (value == MathNodeToSExpressionTransform.IntegralSexp && list.Last().HasList && list.Last().SExpList[0].Value == MathNodeToSExpressionTransform.AlgoSexp)
        {
            algorithm = list.Last().SExpList[1].Value;
            list.RemoveAt(list.Count - 1);
        }
        MathNode[] children = a(list.GetRange(1, list.Count - 1));
        if (!a_.ContainsKey(value))
        {
            throw new InvalidSExpression(string.Format("Unknown operator name in s-expression: {0}", SExpressionParser.UnParse(A_0)));
        }
        try
        {
            string name = a_[value];
            MathNode node = b_.a(name, children);
            if (algorithm != string.Empty)
            {
                node.Algorithm = algorithm;
            }
            if (value == node.AlternateOperatorSExpName)
            {
                node.IsAlternateFormPairNary = true;
            }
            return node;
        }
        catch (ArgumentException inner)
        {
            throw new InvalidSExpression(string.Format("Could not create node for s-expression: {0}", SExpressionParser.UnParse(A_0)), inner);
        }
    }

    private MathNode b(ParsedSExpression A_0)
    {
        // A named transform gives the callvirt that Mathcad emits; a new-expression receiver is emitted as call.
        var transform = new ParsedSExpressionToInlineTransform();
        FormattedString formatted = FormattedString.CreateEditable(transform.Transform(A_0));
        MathNode identifier = b_.a(formatted);
        if (identifier == null)
        {
            throw new InvalidSExpression(string.Format("Failed to build identifier node from supplied expression: {0}", SExpressionParser.UnParse(A_0)));
        }

        if (identifier.DescriptorName != "IDENTIFIER")
        {
            throw new InvalidSExpression(string.Format("Expected identifier was actually a {0}: {1}", identifier.DescriptorName, SExpressionParser.UnParse(A_0)));
        }

        return identifier;
    }

    private MathNode a(string A_0, ParsedSExpression A_1, MathNode[] A_2 = null)
    {
        IInputControlData data;
        ParsedSExpression last;
        InputControlTypes controlType;
        switch (A_0.Substring(1))
        {
            case "ComboBoxControl":
                data = ParsedSExpressionToComboBoxInputControlData.Transform(A_1);
                return b_.a(new ComboBoxControlNodeInfo(data));
            case "ScriptableControl":
                last = A_1.SExpList[A_1.SExpList.Count - 1];
                controlType = (InputControlTypes)Enum.Parse(typeof(InputControlTypes), last.SExpList[0].Value);
                data = ParsedSExpressionToComboBoxInputControlData.Transform("ScriptableControl", controlType, last);
                return b_.a("ScriptableControl", InputControlTypes.ListBoxScriptableControl, data, A_2);
            default:
                DebugTools.DevAssert(true, "CreateInputControl: control not found");
                return null;
        }
    }

    private MathNode a(ParsedSExpression A_0)
    {
        List<ParsedSExpression> list = A_0.SExpList;
        MathNode node = d(list[0]);
        node.Algorithm = list.Last().SExpList[1].Value;
        return node;
    }

    private MathNode a(ParsedSExpression A_0, ParsedSExpression A_1, ParsedSExpression A_2 = null)
    {
        MathNode node = b(A_1);
        IdentifierNodeInfo info = (IdentifierNodeInfo)node.NodeInfo;
        IdLabels label = (IdLabels)new IdLabelToStringConverter().ConvertBack(A_0.Value, typeof(IdLabels), null, null);
        info.IdLabel = label;
        if (A_2 != null)
        {
            node.a(A_2.SExpList[1].Value);
        }
        return node;
    }

    private MathNode[] a(List<ParsedSExpression> A_0)
    {
        return A_0.ConvertAll<MathNode>(e).ToArray();
    }
}
