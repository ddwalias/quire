#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Quire.Controls.Core;
using Quire.Core;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Transform;

public partial class MathNodeToRlTransformer
{
    public IList<string> TransformForAggregateWithReplacementScalingFactor(MathNode node, MathNode resultScalingFactor, bool isWithinSolveBlock = false)
    {
        var closure = new f_();
        closure.a_ = new List<string>();
        node.SetRlidForTree();
        var scalingFactor = k__;
        k__ = resultScalingFactor;
        var evaluationNodes = MathNode.Utilities.GetEvaluationNodes(node);
        if (evaluationNodes.IsNullOrEmpty())
        {
            var item = Transform(node);
            closure.a_.Add(item);
            Transform(node, closure.a_);
        }
        else
        {
            string bindings = null;
            if (evaluationNodes.Last() == node)
            {
                if (node.DescriptorName == "ScriptableControl")
                {
                    var control = Transform(node);
                    closure.a_.Add(control);
                }
                else
                {
                    closure.a_.Add("nil");
                }
            }
            else
            {
                if (node.DescriptorName != "DEFINITION" && node.DescriptorName != "GLOBAL_DEFINITION")
                {
                    throw new ArgumentException("Logic error: MathNode tree does not have expected definition node at the top");
                }

                a(node, out bindings).Each(closure.b);
            }

            var index = 0;
            foreach (var evaluationNode in evaluationNodes)
            {
                index++;
                a(evaluationNodes, evaluationNode, index, bindings, isWithinSolveBlock).Each(closure.b_ ?? (closure.b_ = closure.a));
            }

            Transform(node, closure.a_);
            if (closure.a_.Count == 5 && !isWithinSolveBlock && evaluationNodes.Count() == 1 && node.Children.Count > 1 && node.Children[1].Children.Count > 1)
            {
                var replacement = new g_();
                replacement.a_ = new List<string>();
                a(node, evaluationNodes, resultScalingFactor).Each(replacement.a);
                if (replacement.a_.Count > 0)
                {
                    closure.a_ = replacement.a_;
                }
            }

            k__ = scalingFactor;
        }

        return closure.a_;
    }

    public static MathNode GetEvaluationNodeForRlIndex(int rlIndex, MathNode rootNode)
    {
        var closure = new h_();
        closure.a_ = rlIndex;
        var evaluationNodes = MathNode.Utilities.GetEvaluationNodes(rootNode);
        if (evaluationNodes == null)
        {
            return null;
        }

        if (evaluationNodes[0].DescriptorName == "ScriptableControl")
        {
            return evaluationNodes[0];
        }

        return a(evaluationNodes).Where(closure.a).SingleOrDefault().Key;
    }

    private string a(MathNode node, IDictionary<string, PositionsToLabel> specialCaseForNoLabel = null)
    {
        var closure = new i_();
        closure.a_ = this;
        closure.b = node;
        closure.c = specialCaseForNoLabel;
        return a("den_{0}:0x{1:x8}", closure.a);
    }

    private string a(string format, Func<string> transform)
    {
        if (!aa_.ContainsKey("IDENTIFIER") || format.IsNullOrEmpty() || transform == null)
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
            return null;
        }

        var value = aa_["IDENTIFIER"];
        aa_.Remove("IDENTIFIER");
        aa_.Add("IDENTIFIER", format);
        try
        {
            return transform();
        }
        finally
        {
            aa_.Remove("IDENTIFIER");
            aa_.Add("IDENTIFIER", value);
        }
    }

    public string Transform(MathNode node, IDictionary<string, PositionsToLabel> specialCaseForNoLabel = null)
    {
        if (node == null)
        {
            throw new ArgumentNullException("node");
        }

        if (node.NoLogicOnlyVisual && node.IsUnary)
        {
            node = node[0];
        }

        var labels = specialCaseForNoLabel == null ? ad : specialCaseForNoLabel.Concat(ad).ToDictionary(b_.b__ ?? (b_.b__ = b_.a_.b), b_.c ?? (b_.c = b_.a_.a));
        var hasLabel = node.Parent != null && labels.ContainsKey(node.Parent.DescriptorName) && labels[node.Parent.DescriptorName].Positions.Contains(node.IndexInParent);
        if (hasLabel)
        {
            ac.Push(labels[node.Parent.DescriptorName].Label);
        }

        try
        {
            if (ab.ContainsKey(node.DescriptorName))
            {
                return ab[node.DescriptorName](node);
            }

            if (!aa_.ContainsKey(node.DescriptorName))
            {
                throw new ArgumentException(string.Format("We do not have an RL format for {0} nodes", node.DescriptorName), "node");
            }

            DebugTools.DevAssert(node.DescriptorName != "FUNCTION_DEFINITION", null);
            return a(node, aa_[node.DescriptorName], specialCaseForNoLabel);
        }
        finally
        {
            if (hasLabel)
            {
                ac.Pop();
            }
        }
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private string aa(MathNode node)
    {
        if (node[1].DescriptorName == "SYMBOLIC_EVALUATION")
        {
            DebugTools.FailAssertion("SExpression:  {0}", node.SExpression);
            return a_.b(this, node);
        }

        if (node[1].DescriptorName == "EVALUATION")
        {
            DebugTools.FailAssertion("SExpression:  {0}", node.SExpression);
            return a_.a(this, node);
        }

        return b(node, "define");
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad stores the named string.Format arguments in string locals; this compiler types the temporaries as object")]
    private string p(MathNode node) => throw MirrorStub.NotImplemented();

    private string m(MathNode node)
    {
        if (MathNode.Utilities.IdLabelOfNode(node[0]) == IdLabels.Keyword)
        {
            IList<MathNode> arguments = f(node[1][0]).ToList();
            var descriptor = DefaultDescriptorTable.Default.GetFunctionOperatorDescriptor(node[0].NodeInfoValueAsString, arguments.Count);
            if (descriptor != null && descriptor.RlFormat != null)
            {
                var text = a(node, arguments, descriptor);
                if (text != null)
                {
                    return text;
                }
            }
        }

        if (l(node))
        {
            return k(node);
        }

        return a(node, h__, null);
    }

    private static string a(string algorithm)
    {
        if (string.IsNullOrEmpty(algorithm))
        {
            return y_[string.Empty];
        }

        var parts = algorithm.Split('-');
        var text = y_.TryGetValue(parts[0], out var value) ? value : y_[string.Empty];
        var options = string.Join(" ", parts.Skip(1).Where(b_.d ?? (b_.d = b_.a_.b)).Select(b_.e ?? (b_.e = b_.a_.a)));
        if (!string.IsNullOrEmpty(options))
        {
            return text + " " + options;
        }

        return text;
    }

    private string k(MathNode node)
    {
        var closure = new k_();
        closure.a_ = node;
        var text = a(closure.a_, h__, null);
        switch (closure.a_.Children[0].NodeInfoValueAsString.ToLower())
        {
            case "numol":
                return text.Substring(0, text.Length - 1) + " " + v_[closure.a_.Children[0].Algorithm] + ")";
            case "genfit":
                return text.Substring(0, text.Length - 1) + " (unboxed " + w_[closure.a_.Children[0].Algorithm] + "))";
            case "polyroots":
                return text.Substring(0, text.Length - 1) + " (unboxed " + x_[closure.a_.Children[0].Algorithm] + "))";
            case "maximize":
                return Regex.Replace(text, "mc_[Mm]aximize{KEYWORD}:0x[0-9A-Fa-f]+", closure.b);
            case "minimize":
                return Regex.Replace(text, "mc_[Mm]inimize{KEYWORD}:0x[0-9A-Fa-f]+", closure.a);
            default:
                return text;
        }
    }

    private string a(MathNode node, MathNode unit, int rlid)
    {
        node.SetConstantRlIdDownTheTree(rlid);
        unit.SetConstantRlIdDownTheTree(rlid);
        var previous = l__;
        string text;
        try
        {
            l__ = true;
            text = Transform(node);
        }
        finally
        {
            l__ = previous;
        }

        var label = (string)new IdLabelToStringConverter().Convert(IdLabels.Unit, typeof(string), null, null);
        var scale = unit.IsPlaceholder ? null : d(unit, label);
        if (!scale.IsNullOrEmpty())
        {
            return $"(op_scale:0x{rlid:x8} {text} {scale})";
        }

        return text;
    }

    private string a(MathNode node, IList<MathNode> arguments, FunctionOperatorDescriptor descriptor)
    {
        if (descriptor.RlFormat == null)
        {
            return null;
        }

        DebugTools.DevAssert(arguments.Count == descriptor.ArgumentCount || descriptor.ArgumentCount == -1, "Number of arguments passed in do not match the FunctionOperatorDescriptor's ArgumentCount");
        var list = new List<object>
        {
            string.Empty,
            node.RLID
        };
        var labels = new Dictionary<string, PositionsToLabel>
        {
            { "ARGUMENT_SEPARATOR", new PositionsToLabel(new int[2] { 0, 1 }, j__) },
            { "ARGUMENT_LIST", new PositionsToLabel(new int[1], j__) },
        };
        var isVariable = new bool[Math.Max(arguments.Count, (descriptor.ArgumentLabels == null) ? 0 : descriptor.ArgumentLabels.Count)];
        if (descriptor.ArgumentLabels != null)
        {
            for (var index = 0; index < descriptor.ArgumentLabels.Count; index++)
            {
                isVariable[index] = descriptor.ArgumentLabels[index] == IdLabels.Variable;
            }

            var start = descriptor.ArgumentCount + 1;
            if (start < isVariable.Length - 1)
            {
                isVariable.Fill(descriptor.ArgumentCount == -1 && descriptor.ArgumentLabels[0] == IdLabels.Variable, start);
            }
        }
        else
        {
            isVariable.Fill(value: false);
        }

        for (var index = 0; index < arguments.Count; index++)
        {
            list.Add(Transform(arguments[index], isVariable[index] ? labels : null));
        }

        if (list.Count > 3 && descriptor.ArgumentCount == -1)
        {
            var closure = new d_();
            closure.a_ = new StringBuilder();
            closure.a_.Append(list[2]);
            list.Skip(3).Each(closure.a);
            list[2] = closure.a_.ToString();
        }

        return string.Format(descriptor.RlFormat, list.ToArray());
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad loads the format string before the Stack locals are created, which a C# string.Format call cannot emit")]
    private string a(MathNode comparison) => throw MirrorStub.NotImplemented();

    partial class c_
    {
        [MirrorStub]
        [MirrorBlocked("Mathcad calls the captured transformer with call; a non-this receiver is emitted as callvirt (same as i_ and j_)")]
        internal string a((MathNode value, MathNode unit) pair) => throw MirrorStub.NotImplemented();
    }

    partial class l_
    {
        [MirrorVerified("Release IL")]
        public l_(int state)
        {
            a_ = state;
            c_ = Environment.CurrentManagedThreadId;
        }

        [MirrorVerified("Release IL")]
        void IDisposable.Dispose()
        {
            int state = a_;
            if (state == -3 || state == 2)
            {
                try
                {
                }
                finally
                {
                    a();
                }
            }

            f = null;
            a_ = -2;
        }

        [MirrorStub]
        [MirrorBlocked("Mathcad lays out the Current block between the case 1 block and the loop check, which a C# switch cannot place; the wrapping fault handler (try/fault calling Dispose) is emitted only by iterator lowering. Same first difference for catch and finally wrappers.")]
        bool IEnumerator.MoveNext() => throw MirrorStub.NotImplemented();

        [MirrorVerified("Release IL")]
        void IEnumerator.Reset() => throw new NotSupportedException();

        [MirrorVerified("Release IL")]
        MathNode IEnumerator<MathNode>.Current => b_;

        [MirrorVerified("Release IL")]
        object IEnumerator.Current => b_;

        [MirrorVerified("Release IL")]
        IEnumerator<MathNode> IEnumerable<MathNode>.GetEnumerator()
        {
            l_ iterator;
            if (a_ == -2 && c_ == Environment.CurrentManagedThreadId)
            {
                a_ = 0;
                iterator = this;
            }
            else
            {
                iterator = new l_(0);
            }

            iterator.d = e_;
            return iterator;
        }

        [MirrorVerified("Release IL")]
        private void a()
        {
            a_ = -1;
            if (f != null)
            {
                f.Dispose();
            }
        }
    }

    partial class h_
    {
        internal bool a(KeyValuePair<MathNode, int> pair) => pair.Value == a_;
    }

    partial class i_
    {
        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured transformer with call; a closure-class receiver is emitted as callvirt")]
        internal string a() => throw MirrorStub.NotImplemented();
    }

    partial class j_
    {
        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured transformer with call; a closure-class receiver is emitted as callvirt")]
        internal string a() => throw MirrorStub.NotImplemented();
    }

    partial class g_
    {
        internal void a(string item) => a_.Add(item);
    }

    partial class f_
    {
        internal void b(string item) => a_.Add(item);

        internal void a(string item) => a_.Add(item);
    }

    partial class e_
    {
        internal void b(string item) => a_.Append(" ").Append(item);

        internal void a(string item) => b_.Append(" ").Append(item);
    }

    partial class d_
    {
        internal void a(object item) => a_.Append(' ').Append(item);
    }

    partial class b_
    {
        static b_()
        {
            a_ = new b_();
        }

        internal string b(KeyValuePair<string, PositionsToLabel> pair) => pair.Key;

        internal PositionsToLabel a(KeyValuePair<string, PositionsToLabel> pair) => pair.Value;

        internal bool b(string key) => z_.ContainsKey(key);

        internal string a(string key) => z_[key];
    }

    partial class k_
    {
        internal string b(Match match) => match.Value + " " + MathNodeToRlTransformer.a(a_.Children[0].AlgorithmSExpression);

        internal string a(Match match) => match.Value + " " + MathNodeToRlTransformer.a(a_.Children[0].AlgorithmSExpression);
    }

    static partial class a_
    {
        internal static Dictionary<string, PositionsToLabel> a(MathNodeToRlTransformer transformer, MathNode node, int index)
        {
            if (transformer.ad.ContainsKey(node.DescriptorName) && transformer.ad[node.DescriptorName].Positions.Contains(index))
            {
                return null;
            }

            var labels = new Dictionary<string, PositionsToLabel>();
            labels.Add(node.DescriptorName, new PositionsToLabel(new int[1] { index }, j__));
            return labels;
        }

        [Conditional("DEBUG")]
        public static void a(string actual, Func<string> expected)
        {
            var text = expected();
            DebugTools.DevAssert(actual == text, string.Format("Actual Rl: {0} " + Environment.NewLine + " Expected Rl: {1}", actual, text));
        }

        internal static string a(MathNodeToRlTransformer transformer, MathNode node, ICollection<MathNode> arguments, FunctionOperatorDescriptor descriptor)
        {
            var closure = new a__();
            closure.a_ = descriptor;
            closure.d = transformer;
            closure.c = new List<object>
            {
                string.Empty,
                node.RLID
            };
            closure.b = null;
            if (closure.a_.ArgumentCount == -1 && closure.a_.ArgumentLabels != null && closure.a_.ArgumentLabels.Count == 1)
            {
                closure.b = closure.a_.ArgumentLabels[0];
            }

            arguments.EachWithIndex(closure.a);
            if (closure.c.Count > 3 && closure.a_.ArgumentCount == -1)
            {
                var joined = new b_();
                joined.a_ = new StringBuilder();
                joined.a_.Append(closure.c[2]);
                closure.c.Skip(3).Each(joined.a);
                closure.c[2] = joined.a_.ToString();
            }

            return string.Format(closure.a_.RlFormat, closure.c.ToArray());
        }

        partial class a__
        {
            internal void a(int index, MathNode node)
            {
                var identifier = node.NodeInfo as IdentifierNodeInfo;
                if (a_.ArgumentCount != -1 && a_.ArgumentLabels != null)
                {
                    b = a_.ArgumentLabels[index];
                }

                if (b.HasValue && identifier != null && identifier.HasNoLabel)
                {
                    c.Add(d.Transform(node, MathNodeToRlTransformer.a_.a(d, node.Parent, node.IndexInParent)));
                }
                else
                {
                    c.Add(d.Transform(node));
                }
            }
        }

        partial class b_
        {
            internal void a(object item) => a_.Append(' ').Append(item);
        }
    }
}
