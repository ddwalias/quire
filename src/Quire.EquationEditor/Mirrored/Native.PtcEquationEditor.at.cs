#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Transform;
using Quire.License;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class at
{
    [MirrorName("a")]
    private readonly r a__;

    [MirrorName("b")]
    private readonly List<NavigatorState> b__ = new List<NavigatorState>();

    [MirrorName("c")]
    public static readonly at c__;

    [MirrorName("d")]
    private static readonly string d_;

    static at()
    {
        c__ = new at(r.a_);
        d_ = CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator;
    }

    public at(r A_0)
    {
        a__ = A_0 ?? r.a_;
    }

    [IteratorStateMachine(typeof(c_))]
    private IEnumerable<Delegate2<LinkedListNode<MathNodeAnalysisHandle>, aq>> a(aq options)
    {
        var iterator = new c_(-2);
        iterator.d_ = this;
        iterator.f_ = options;
        return iterator;
    }

    public IEnumerable<NavigatorState> a(LinkedList<MathNodeAnalysisHandle> nodes, aq options)
    {
        b__.Clear();
        a(nodes, options, a(options));
        return b__;
    }

    private void a(LinkedList<MathNodeAnalysisHandle> nodes, aq options, IEnumerable<Delegate2<LinkedListNode<MathNodeAnalysisHandle>, aq>> rules)
    {
        var current = nodes.First;
        options = options ?? new aq();
        while (current != null)
        {
            foreach (var rule in rules)
            {
                rule(current, options);
            }

            current = current.Next;
        }
    }

    [SkipLocalsInit]
    private void j(LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        if (current == null || current.Next == null)
        {
            return;
        }

        if (@as.a(current.Next) && current.Next.Value.Node.Temporal && !current.Next.Value.Node.IsChildAllowed(current.Value.Node.DescriptorName, 0))
        {
            current.List.Remove(current.Next);
        }
    }

    private void i(LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        if (current != null && current.Value.Node.DescriptorName == "ARGUMENT_LIST" && current.Value.Node[0].DescriptorName == "ARGUMENT_SEPARATOR" && (current.Previous == null || (current.Previous.Value.Node.DescriptorName != "APPLY" && current.Previous.Value.Node.DescriptorName != "FUNCTION_DEFINITION")))
        {
            var emptyName = a__.a("EMPTY_FUNCTION_NAME", Array.Empty<MathNode>());
            current.List.AddBefore(current, new MathNodeAnalysisHandle(emptyName));
            var apply = a__.a("APPLY", Array.Empty<MathNode>());
            current.List.AddBefore(current, new MathNodeAnalysisHandle(apply));
        }
    }

    private void h(LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        MathNode replacement = null;
        if (!@as.b(current.Previous) && !@as.a(current))
        {
            replacement = a__.a(current.Value.Node, a_.a ?? (a_.a = new Predicate<IMathNodeDescriptor>(@as.a)));
            if (replacement != null && current.Previous != null)
            {
                a(bq.c(Direction.Right, current.Previous.Value.Node).f());
            }
        }

        if (@as.b(current.Previous) && @as.a(current))
        {
            replacement = a__.a(current.Value.Node, a_.b ?? (a_.b = new Predicate<IMathNodeDescriptor>(@as.b)));
            if (current.Previous != null)
            {
                var previous = current.Previous.Value.Node;
                if (current.Previous.Value.Node.Fixity == Fixity.Outfix)
                {
                    replacement = null;
                }

                if (previous.ContainerSlots.Length != 0 && previous.ContainerSlots[previous.ContainerSlots.Length - 1] == previous.ChildCount - 1)
                {
                    replacement = null;
                }
            }
        }

        if (replacement != null)
        {
            current.Value = new MathNodeAnalysisHandle(replacement);
        }
    }

    [SkipLocalsInit]
    private void g(LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        if (@as.b(current.Previous) && @as.a(current))
        {
            current.List.AddBefore(current, new MathNodeAnalysisHandle(a__.c()));
        }

        if (@as.b(current) && current.Next == null)
        {
            current.List.AddAfter(current, new MathNodeAnalysisHandle(a__.c()));
        }
    }

    private Delegate2<LinkedListNode<MathNodeAnalysisHandle>, aq> a(string name)
    {
        var closure = new b_();
        closure.a_ = this;
        closure.b = name;
        return closure.a;
    }

    private void a(string name, LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        if (!@as.b(current.Previous) && !@as.a(current))
        {
            _ = current.Previous.Value;
            var node = a__.a(name, Array.Empty<MathNode>());
            a(new NavigatorState(node));
            current.List.AddBefore(current, new MathNodeAnalysisHandle(node));
            options.c = true;
        }
    }

    private void f(LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        if (!options.e)
        {
            return;
        }

        if (current.Previous == null || !current.Previous.Value.Node.IsImplicit)
        {
            return;
        }

        if (options.a == current.Previous.Value.Node)
        {
            return;
        }

        var isNewNode = options.a == current.Value.Node;
        if (!@as.a(current))
        {
            var replacement = a__.a(current.Value.Node, a_.a ?? (a_.a = new Predicate<IMathNodeDescriptor>(@as.a)));
            if (replacement == null)
            {
                return;
            }

            current.Value = new MathNodeAnalysisHandle(replacement);
            current.List.Remove(current.Previous);
            if (!isNewNode)
            {
                a(bq.c(Direction.Right, current.Previous.Value.Node).f());
            }
            else
            {
                options.b = Direction.Right;
            }
        }
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad materializes IsInfix && !HasContainerSlot as a bool with ceq before branching, which this compiler never emits")]
    private void e(LinkedListNode<MathNodeAnalysisHandle> current, aq options) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Mathcad compares the two nodes with ceq and brfalse where this compiler emits bne.un")]
    private void d(LinkedListNode<MathNodeAnalysisHandle> current, aq options) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Mathcad keeps the first bool operand on the stack across the isBase assignment, which this compiler spills to a local")]
    private void c(LinkedListNode<MathNodeAnalysisHandle> current, aq options) => throw MirrorStub.NotImplemented();

    private static string a(string text, out string suffix)
    {
        DebugTools.DevAssert(!string.IsNullOrEmpty(text) && char.IsDigit(text[0]), "SubstringLastNumericValue function gets incorrect parameters");
        int index;
        for (index = 0; index < text.Length && (char.IsDigit(text[index]) || char.ToString(text[index]) == d_); index++)
        {
        }

        var result = text.Substring(0, index);
        suffix = text.Substring(index);
        return result;
    }

    private void b(LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        if (current.Previous == null)
        {
            return;
        }

        var currentNode = current.Value.Node;
        if (currentNode.NoLogicOnlyVisual && currentNode.IsUnary)
        {
            currentNode = currentNode[0];
        }

        var isCurrentText = currentNode.CarriesValue && !currentNode.ExplicitValue;
        var previousNode = current.Previous.Value.Node;
        var isPreviousText = previousNode.CarriesValue && !previousNode.ExplicitValue;
        if (!isCurrentText || !isPreviousText)
        {
            return;
        }

        MathNode merged;
        var previousIdentifier = previousNode.NodeInfo as IdentifierNodeInfo;
        var currentIdentifier = currentNode.NodeInfo as IdentifierNodeInfo;
        if (previousIdentifier == null && currentIdentifier == null)
        {
            var previousText = (StringValueNodeInfo)previousNode.NodeInfo;
            var currentText = (StringValueNodeInfo)currentNode.NodeInfo;
            var text = string.Concat(previousText.Value, currentText.Value);
            merged = a__.b(text);
        }
        else
        {
            FormattedString first;
            if (previousIdentifier != null)
            {
                first = previousIdentifier.Value;
            }
            else
            {
                first = FormattedString.CreateEditable(((StringValueNodeInfo)previousNode.NodeInfo).Value);
            }

            FormattedString second;
            if (currentIdentifier != null)
            {
                second = currentIdentifier.Value;
            }
            else
            {
                second = FormattedString.CreateEditable(((StringValueNodeInfo)currentNode.NodeInfo).Value);
            }

            var combined = first.Clone();
            combined.Append(second);
            merged = a__.a(combined);
            if (merged != null && merged.NodeInfo is IdentifierNodeInfo mergedIdentifier)
            {
                if (currentIdentifier != null && previousNode == options.a && (previousIdentifier == null || previousIdentifier.HasNoLabel))
                {
                    mergedIdentifier.IdLabel = currentIdentifier.IdLabel;
                }
                else if (previousIdentifier != null)
                {
                    mergedIdentifier.IdLabel = previousIdentifier.IdLabel;
                }
            }
        }

        if (merged == null || !merged.IsValid || !a(merged, options.f))
        {
            return;
        }

        if (merged.IsPlaceholder)
        {
            a(new NavigatorState(merged));
        }
        else
        {
            var caretPosition = merged.NodeInfoValueLength - currentNode.NodeInfoValueLength;
            a(new NavigatorState(merged, caretPosition, NavigatorState.DefaultCaretInsertionType(merged, caretPosition)));
        }

        current.List.Remove(current.Previous);
        current.Value = new MathNodeAnalysisHandle(merged);
    }

    private static bool a(MathNode node, bool allowCapital)
    {
        if (!MathNodeToXmlTransform.IsBaseNumericNode(node))
        {
            return true;
        }

        if (node.IsBinOctHexModeOn && LicenseManager.Instance.HasValidLicense)
        {
            if (MathNodeToXmlTransform.IsCapitalBaseNumericNode(node))
            {
                return allowCapital;
            }

            return true;
        }

        return false;
    }

    private void a(LinkedListNode<MathNodeAnalysisHandle> current, aq options)
    {
        var previous = current.Previous;
        if (previous == null)
        {
            return;
        }

        var node = current.Value.Node;
        if (node.NoLogicOnlyVisual && node.IsUnary)
        {
            node = node[0];
        }

        var isPlaceholder = previous.Value.Node.IsPlaceholder;
        if (!@as.a(current) & isPlaceholder)
        {
            current.List.Remove(previous);
            if (node.DescriptorName == "ARGUMENT_LIST" && node[0].DescriptorName != "ARGUMENT_SEPARATOR" && current.Next != null && (current.Next.Value.Node.DescriptorName == "DEFINITION" || current.Next.Value.Node.DescriptorName == "GLOBAL_DEFINITION"))
            {
                var inserted = current.List.AddBefore(current, new MathNodeAnalysisHandle(node[0]));
                current.List.Remove(current);
                a(bq.c(Direction.Left, inserted.Value.Node).f());
            }
            else
            {
                a(bq.c(Direction.Left, node).f());
            }

            return;
        }

        if (node.DescriptorName == "EMPTY_FUNCTION_NAME" && previous.Value.Node.DescriptorName != "IDENTIFIER")
        {
            return;
        }

        if (node.IsPlaceholder && !@as.b(current.Previous))
        {
            current.List.Remove(current);
            a(bq.c(Direction.Right, previous.Value.Node).f());
        }
    }

    private void a(NavigatorState state)
    {
        if (state.Current == null)
        {
            return;
        }

        b__.Add(state);
    }

    static partial class a_
    {
        public static Predicate<IMathNodeDescriptor> a;

        public static Predicate<IMathNodeDescriptor> b;
    }

    partial class b_
    {
        [MirrorName("a")]
        public at a_;

        public string b;

        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured at.a with call; a closure-class receiver is emitted as callvirt")]
        internal void a(LinkedListNode<MathNodeAnalysisHandle> current, aq options) => throw MirrorStub.NotImplemented();
    }
}
