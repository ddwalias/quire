#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using Quire.Core;

namespace Quire.EquationEditor.Tree.Transform;

public partial class MathNodeToRlTransformer
{
    private string b(MathNode node, string keyword)
    {
        string result;
        if (node[0].DescriptorName == "FUNCTION_DEFINITION")
        {
            var definition = node[0];
            var name = definition[0];
            var body = node[1];
            result = string.Format("({0}:0x{1:x8} {2} {3})", keyword, node.RLID, Transform(name), c(definition, Transform(body)));
        }
        else
        {
            var left = node[0];
            var right = node[1];
            result = string.Format("({0}:0x{1:x8} {2} {3})", keyword, node.RLID, Transform(left), Transform(right));
        }

        return result;
    }

    private string j(MathNode node)
    {
        var result = $"{RL_NIL}:0x{node.RLID:x8}";
        if (node.NodeInfo is not IComboBoxControlNodeInfo info)
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
            return result;
        }

        var value = info.Value;
        var items = from tuple in value.GetUnitedValuesForSelectedRowRl()
                    select a(tuple.value, tuple.unit, node.RLID);
        if (value.IsValid())
        {
            if (value.Cols != 1)
            {
                return $"(op_matrix:0x{node.RLID:x8} (unboxed {value.Cols}) (unboxed 1) (list {string.Join(" ", items)}))";
            }

            return items.First();
        }

        return result;
    }

    private static IEnumerable<MathNode> f(MathNode node)
    {
        if (node.DescriptorName != "ARGUMENT_SEPARATOR")
        {
            yield return node;
            yield break;
        }

        foreach (var item in f(node[0]))
        {
            yield return item;
        }

        yield return node[1];
    }

    private IEnumerable<string> a(MathNode node, out string bindings)
    {
        List<string> list;
        var format = node.DescriptorName == "DEFINITION" ? "(define:0x{0:x8} {1} {2})" : "(global:0x{0:x8} {1} {2})";
        var bindingsFormat = "(%bindings {0})";
        var body = string.Format("(progn:0x{0:x8} ,%!)", UnquotedTag);
        bindings = null;
        var target = node[0];
        if (target.DescriptorName == "FUNCTION_DEFINITION")
        {
            var name = target[0];
            _ = target[1];
            if (node[1].DescriptorName == "ScriptableControl")
            {
                body = Transform(node[1]);
            }

            string undefine;
            var lambda = a(target, body, out undefine);
            var function = Transform(name);
            list = new List<string> { string.Format(format, node.RLID, function, lambda) };
            if (node[1].DescriptorName != "ScriptableControl")
            {
                list.Add(string.Format("(undefine:0x{0:x8} {1})", node.RLID, undefine));
            }
        }
        else
        {
            bindings = Transform(target);
            if (node[1].DescriptorName == "EVALUATION")
            {
                var wrapped = string.Format(bindingsFormat, bindings);
                var scale = node[1][1];
                var scaled = Transform(scale).Trim().IsNotEmpty() ? string.Format("(op_scale {0} {1})", body, c__) : body;
                list = new List<string> { string.Format(format, node.RLID, wrapped, scaled) };
                bindings = a(target, (IDictionary<string, PositionsToLabel>)null);
            }
            else if (node[1].DescriptorName == "ScriptableControl")
            {
                var script = Transform(node[1]);
                list = new List<string> { string.Format(format, node.RLID, bindings, script) };
            }
            else
            {
                list = new List<string> { string.Format(format, node.RLID, bindings, body) };
            }
        }

        return list;
    }

    partial class a_
    {
        public static string b(MathNodeToRlTransformer transformer, MathNode node)
        {
            var format = "(define-symeval:0x{0:x8} {1} {2} {3})";
            var lambdaFormat = "(define-symeval:0x{0:x8} {1} (lambda:0x{2:x8} ({3}) {4}) {5})";
            var left = node[0];
            var first = node[1][0];
            var second = node[1][1];
            if (node[0].DescriptorName == "FUNCTION_DEFINITION")
            {
                var name = left[0];
                var parameters = left[1];
                return string.Format(lambdaFormat, node.RLID, transformer.Transform(name, a(transformer, left, 0)), left.RLID,
                    transformer.Transform(parameters, a(transformer, left, 1)), transformer.Transform(first), transformer.Transform(second));
            }

            return string.Format(format, node.RLID, transformer.Transform(left, a(transformer, node, 0)), transformer.Transform(first), transformer.Transform(second));
        }

        public static string a(MathNodeToRlTransformer transformer, MathNode node)
        {
            var format = "(define-eval:0x{1:x8} {2} (numeric {3}) {4})";
            var lambdaFormat = "(define-eval:0x{1:x8} {2} (lambda:0x{3:x8} ({4}) {5}) {6})";
            var left = node[0];
            var right = node[1];
            var first = right[0];
            var second = right[1];
            if (left.DescriptorName == "FUNCTION_DEFINITION")
            {
                var name = left[0];
                var parameters = left[1];
                return string.Format(lambdaFormat, string.Empty, node.RLID, transformer.Transform(name, a(transformer, left, 0)), left.RLID,
                    transformer.Transform(parameters, a(transformer, left, 1)), transformer.Transform(first), transformer.Transform(second));
            }

            return string.Format(format, string.Empty, node.RLID, transformer.Transform(left, a(transformer, node, 0)), transformer.Transform(first), transformer.Transform(second));
        }

        internal static string a(MathNodeToRlTransformer transformer, MathNode node, string keyword)
        {
            if (node[0].DescriptorName == "FUNCTION_DEFINITION")
            {
                var lambdaFormat = "(" + keyword + ":0x{1:x8} {3} (lambda:0x{2:x8} ({4}) {5}))";
                var definition = node[0];
                var name = definition[0];
                var parameters = definition[1];
                var body = node[1];
                return string.Format(lambdaFormat, string.Empty, node.RLID, definition.RLID, transformer.Transform(name, a(transformer, definition, 0)),
                    transformer.Transform(parameters, a(transformer, definition, 1)), transformer.Transform(body));
            }

            var format = "(" + keyword + ":0x{1:x8} {2} {3})";
            var left = node[0];
            var right = node[1];
            return string.Format(format, string.Empty, node.RLID, transformer.Transform(left, a(transformer, node, 0)), transformer.Transform(right));
        }
    }
}
