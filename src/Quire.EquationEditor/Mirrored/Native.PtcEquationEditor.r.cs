#nullable disable
using System;
using Quire.Controls.Core;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class r
{
    [MirrorName("a")]
    public static readonly r a_;

    [MirrorName("b")]
    private readonly string b_;

    [MirrorName("c")]
    private readonly string c_;

    [MirrorName("d")]
    private readonly MathNodeDescriptorTable d_;

    static r()
    {
        a_ = new r(DefaultDescriptorTable.Default, "PLACEHOLDER", "GROUPING");
    }

    public r(MathNodeDescriptorTable table, string defaultName, string groupingName)
    {
        if (table[defaultName].ChildCount != 0)
        {
            throw new ArgumentException("Default node cannot have any children (stick to Placeholder, damn you!)");
        }

        d_ = table;
        c_ = defaultName;
        b_ = groupingName;
    }

    public MathNodeDescriptor c(string name)
    {
        if (!d_.ContainsKey(name))
        {
            return null;
        }

        return d_[name];
    }

    public string a(string name, int index)
    {
        var descriptor = d_[name];
        if (descriptor != null && descriptor.DefaultNodeOverrides.ContainsKey(index))
        {
            return descriptor.DefaultNodeOverrides[index];
        }

        return d();
    }

    public MathNode c()
    {
        return a(c_, Array.Empty<MathNode>());
    }

    public MathNodeDescriptor a(string text, MathNodeDescriptor descriptor)
    {
        if (descriptor != null && d_.IsMatchingDescriptor(descriptor, text))
        {
            return descriptor;
        }

        if (string.IsNullOrEmpty(text))
        {
            return d_[c_];
        }

        return d_.FindMatchingValueDescriptor(text);
    }

    public MathNode a(string text, IdLabels label)
    {
        return a(text, new IdentifierNodeInfo
        {
            IdLabel = label
        });
    }

    public MathNode a(string text, INodeInfo info)
    {
        var descriptor = a(text, (MathNodeDescriptor)null);
        if (descriptor == null)
        {
            return null;
        }

        info?.ClearValue();
        var node = new MathNode(descriptor, info);
        new RootMathNode(node);
        if (descriptor.CarriesValue)
        {
            node.NodeInfo.SetValue(text);
        }

        return node;
    }

    public MathNode a(FormattedString text, INodeInfo info)
    {
        if (text.IsSimpleString)
        {
            return a(text.Text, info);
        }

        var descriptor = d_.FindMatchingValueDescriptor(text);
        if (descriptor == null)
        {
            return null;
        }

        info?.ClearValue();
        var node = new MathNode(descriptor, info);
        ((IdentifierNodeInfo)node.NodeInfo).Value = text;
        new RootMathNode(node);
        return node;
    }

    public static MathNode e(r owner, INodeInfo info, MathNode[] arguments)
    {
        var rows = 1;
        var columns = 1;
        var children = new MathNode[0];
        if (arguments.Length != 0)
        {
            if (arguments.Length < 2 || !int.TryParse(arguments[0].NodeInfoValueAsString, out rows) || !int.TryParse(arguments[1].NodeInfoValueAsString, out columns) || rows * columns == 0)
            {
                throw new ArgumentException("First two arguments should specify row count and column count of a non-empty matrix");
            }

            var count = arguments.Length - 2;
            children = new MathNode[count];
            Array.Copy(arguments, 2, children, 0, count);
        }

        var node = owner.a(rows, columns, children);
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        var viewport = new TableSize((matrix.FullSize.Rows > 12) ? 12 : matrix.FullSize.Rows, (matrix.FullSize.Columns > 12) ? 12 : matrix.FullSize.Columns);
        if (viewport != matrix.FullSize)
        {
            matrix.ViewportSize = viewport;
        }

        return node;
    }

    public static MathNode d(r owner, INodeInfo info, MathNode[] arguments)
    {
        var rows = 1;
        var columns = 1;
        var children = new MathNode[0];
        if (arguments != null && arguments.Length != 0)
        {
            columns = arguments.Length;
            children = new MathNode[columns];
            Array.Copy(arguments, 0, children, 0, columns);
        }

        var node = owner.a(new TableSize(rows, columns), 0, new TableCoordinate(0, 0), new TableSize(rows, columns), false, false, info, children);
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        var viewport = new TableSize((matrix.FullSize.Rows > 12) ? 12 : matrix.FullSize.Rows, (matrix.FullSize.Columns > 12) ? 12 : matrix.FullSize.Columns);
        if (viewport != matrix.FullSize)
        {
            matrix.ViewportSize = viewport;
        }

        return node;
    }

    public static MathNode c(r owner, INodeInfo info, MathNode[] arguments)
    {
        var rows = 1;
        var columns = 1;
        var children = new MathNode[0];
        if (arguments != null && arguments.Length != 0)
        {
            columns = arguments.Length;
            children = new MathNode[columns];
            Array.Copy(arguments, 0, children, 0, columns);
        }

        var node = owner.a(new TableSize(rows, columns), 0, new TableCoordinate(0, 0), new TableSize(rows, columns), false, false, info, children);
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        var viewport = new TableSize((matrix.FullSize.Rows > 12) ? 12 : matrix.FullSize.Rows, matrix.FullSize.Columns);
        if (viewport != matrix.FullSize)
        {
            matrix.ViewportSize = viewport;
        }

        return node;
    }

    public MathNode a(TableSize viewportSize, int origin, TableCoordinate viewportOffset, TableSize fullSize, bool isInResult, bool showIndices, INodeInfo info, params MathNode[] children)
    {
        int count;
        if (isInResult)
        {
            count = viewportSize.Rows * viewportSize.Columns;
        }
        else
        {
            count = fullSize.Rows * fullSize.Columns;
        }

        var descriptor = d_["ScriptableControl"];
        children = a(children, count, descriptor);
        var node = new MathNode(descriptor, info, children);
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        matrix.FullSize = fullSize;
        matrix.ViewportSize = viewportSize;
        matrix.ViewportOffset = viewportOffset;
        matrix.Origin = origin;
        matrix.IsInResult = isInResult;
        matrix.ShowIndices = showIndices;
        return node;
    }

    public MathNode b(TableSize viewportSize, int origin, TableCoordinate viewportOffset, TableSize fullSize, bool isInResult, bool showIndices, params MathNode[] children)
    {
        int count;
        if (isInResult)
        {
            count = viewportSize.Rows * viewportSize.Columns;
        }
        else
        {
            count = fullSize.Rows * fullSize.Columns;
        }

        var descriptor = d_["ScriptableControl"];
        children = a(children, count, descriptor);
        var node = new MathNode(descriptor, children);
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        matrix.FullSize = fullSize;
        matrix.ViewportSize = viewportSize;
        matrix.ViewportOffset = viewportOffset;
        matrix.Origin = origin;
        matrix.IsInResult = isInResult;
        matrix.ShowIndices = showIndices;
        return node;
    }

    public static MathNode b(r owner, INodeInfo info, MathNode[] arguments)
    {
        var rows = 1;
        var columns = 1;
        var children = new MathNode[0];
        if (arguments != null && arguments.Length != 0)
        {
            if (arguments.Length == 2 || !int.TryParse(arguments[0].NodeInfoValueAsString, out rows) || !int.TryParse(arguments[1].NodeInfoValueAsString, out columns) || rows * columns == 0)
            {
                throw new ArgumentException("First two arguments should specify row count and column count of a non-empty matrix");
            }

            var count = arguments.Length - 2;
            children = new MathNode[count];
            Array.Copy(arguments, 2, children, 0, count);
        }

        var node = owner.b(new TableSize(rows, columns), 0, new TableCoordinate(0, 0), new TableSize(rows, columns), false, false, children);
        node.NodeInfo = info;
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        var viewport = new TableSize((matrix.FullSize.Rows > 12) ? 12 : matrix.FullSize.Rows, (matrix.FullSize.Columns > 12) ? 12 : matrix.FullSize.Columns);
        if (viewport != matrix.FullSize)
        {
            matrix.ViewportSize = viewport;
        }

        return node;
    }

    public MathNode a(int rows, int columns, params MathNode[] children)
    {
        return a(new TableSize(rows, columns), 0, new TableCoordinate(0, 0), new TableSize(rows, columns), false, false, children);
    }

    public MathNode a(TableSize size, MatrixFormat format, params MathNode[] children)
    {
        var descriptor = d_["MATRIX"];
        var count = size.Rows * size.Columns;
        children = a(children, count, descriptor);
        var node = new MathNode(descriptor, children);
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        matrix.MatrixFormat = format;
        matrix.FullSize = size;
        return node;
    }

    public MathNode a(TableSize viewportSize, int origin, TableCoordinate viewportOffset, TableSize fullSize, bool isInResult, bool showIndices, params MathNode[] children)
    {
        int count;
        if (isInResult)
        {
            count = viewportSize.Rows * viewportSize.Columns;
        }
        else
        {
            count = fullSize.Rows * fullSize.Columns;
        }

        var descriptor = d_["MATRIX"];
        children = a(children, count, descriptor);
        var node = new MathNode(descriptor, children);
        var matrix = (MatrixNodeInfo)node.NodeInfo;
        matrix.FullSize = fullSize;
        matrix.ViewportSize = viewportSize;
        matrix.ViewportOffset = viewportOffset;
        matrix.Origin = origin;
        matrix.IsInResult = isInResult;
        matrix.ShowIndices = showIndices;
        return node;
    }

    public static MathNode a(r owner, INodeInfo info, MathNode[] arguments)
    {
        if (info == null && arguments.Length == 1)
        {
            info = arguments[0].NodeInfo;
        }

        return owner.a("COLLAPSED_MATRIX", info, Array.Empty<MathNode>());
    }

    public MathNode a(FormattedString text, IdLabels? label, int count)
    {
        var function = a(text);
        var arguments = a(new MathNode[0], count, null);
        return a(function, label, arguments);
    }

    public MathNode a(MathNode function, IdLabels? label, params MathNode[] arguments)
    {
        var argumentList = a(arguments);
        var children = new MathNode[1] { function };
        if (argumentList != null)
        {
            children = new MathNode[2] { function, argumentList };
        }

        var apply = a("APPLY", children);
        if (apply[0].NodeInfo is IdentifierNodeInfo identifier && label.HasValue)
        {
            identifier.IdLabel = label;
        }

        return apply;
    }

    public MathNode a(params MathNode[] arguments)
    {
        var list = a("ARGUMENT_LIST", Array.Empty<MathNode>());
        if (arguments.Length != 0)
        {
            var joined = arguments[0];
            for (var index = 1; index < arguments.Length; index++)
            {
                joined = a("ARGUMENT_SEPARATOR", joined, arguments[index]);
            }

            list[0] = joined;
        }

        return list;
    }

    public MathNode b(string name, INodeInfo info, params MathNode[] arguments)
    {
        var descriptor = d_[name];
        MathNode node;
        if (descriptor.az != null)
        {
            node = descriptor.az(this, info, arguments);
        }
        else
        {
            var count = Math.Max(descriptor.ChildCount, arguments.Length);
            var children = a(arguments, count, descriptor);
            node = new MathNode(descriptor, info, children);
        }

        new RootMathNode(node);
        return node;
    }

    private MathNode[] a(MathNode[] nodes, int count, IMathNodeDescriptor descriptor)
    {
        var result = new MathNode[count];
        nodes.CopyTo(result, 0);
        for (var index = nodes.Length; index < result.Length; index++)
        {
            if (descriptor != null && descriptor.DefaultNodeOverrides.ContainsKey(index))
            {
                result[index] = a(descriptor.DefaultNodeOverrides[index], Array.Empty<MathNode>());
            }
            else
            {
                result[index] = a(c_, Array.Empty<MathNode>());
            }
        }

        return result;
    }

    public MathNode a(IMathNodeDescriptor descriptor, Predicate<IMathNodeDescriptor> matches)
    {
        var alternates = descriptor.Alternates;
        foreach (var name in alternates)
        {
            if (matches(d_[name]))
            {
                return a(name, Array.Empty<MathNode>());
            }
        }

        return null;
    }

    public MathNode a()
    {
        return a(b_, Array.Empty<MathNode>());
    }

    public MathNode a(string text)
    {
        var node = a("STRING", Array.Empty<MathNode>());
        node.NodeInfo.SetValue(text ?? string.Empty);
        return node;
    }

    public MathNode a(INodeInfo info)
    {
        return b("ComboBoxControl", info);
    }

    [System.Runtime.CompilerServices.SkipLocalsInit]
    internal MathNode a(string name, InputControlTypes type, IInputControlData data, MathNode[] children)
    {
        switch (type)
        {
            case InputControlTypes.ComboBoxControl:
                return b("ComboBoxControl", (data != null) ? new ComboBoxControlNodeInfo(data) : new ComboBoxControlNodeInfo());
            default:
                DebugTools.FailAssertion(null, Array.Empty<object>());
                break;
            case InputControlTypes.ListBoxScriptableControl:
            case InputControlTypes.SliderScriptableControl:
            case InputControlTypes.ButtonScriptableControl:
            case InputControlTypes.TextBoxScriptableControl:
            case InputControlTypes.CheckBoxScriptableControl:
            case InputControlTypes.RadioButtonScriptableControl:
                break;
        }

        if (name != null)
        {
            return b(name, (data != null) ? new InputScriptableWithInputNodeInfo(data) : new InputScriptableWithInputNodeInfo(name, type), children);
        }

        return null;
    }

    private MathNode a(string name, INodeInfo info, params MathNode[] children)
    {
        return new MathNode(d_[name], info, children);
    }

    public MathNode a(string text, bool negate = false)
    {
        var node = a("NUMERIC", Array.Empty<MathNode>());
        node.NodeInfo.SetValue(text);
        if (!negate)
        {
            return node;
        }

        return a("NEGATION", node);
    }

    public MathNode a(string numerator, string denominator, bool negate)
    {
        var top = a(numerator, negate);
        var bottom = a(denominator, false);
        return a("DIVISION", top, bottom);
    }

    public MathNode a(string left, bool negateLeft, string right, bool subtract)
    {
        var first = a(left, negateLeft);
        var second = a(right, false);
        return a(subtract ? "SUBTRACTION" : "ADDITION", first, second);
    }
}
