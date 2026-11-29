#nullable disable
using System;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Navigation;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Scoping;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal partial class ax
{
    [MirrorName("a")]
    public static readonly ax a__;

    [MirrorName("b")]
    private readonly a5 b__;

    static ax()
    {
        a__ = new ax(null);
    }

    public ax(a5 A_0)
    {
        b__ = A_0 ?? a5.a_;
    }

    private a5 a()
    {
        return b__;
    }

    public bool b(ref MathNode node, aq options = null)
    {
        b(node);
        return a(ref node, options);
    }

    public MathNode b(MathNode node, aq options = null)
    {
        b(node);
        return a(node, options);
    }

    public MathNode a(MathNode node, aq options = null)
    {
        return a().c().a(node, options, new ay());
    }

    private bool a(ref MathNode node, aq options = null)
    {
        return a().c().a(ref node, new ay(), options, A_3: true);
    }

    private void b(MathNode node)
    {
        a().b().a(node);
    }

    public NavigatorState a(Direction direction, MathNode node, string name)
    {
        return a(direction, node, name, null);
    }

    public NavigatorState a(Direction direction, MathNode node, string name, Fixity? fixity)
    {
        var closure = new a_();
        closure.a__ = this;
        closure.b = name;
        return a(direction, node, closure.a, fixity);
    }

    public NavigatorState a(Direction direction, MathNode node, DelegateFunction0<MathNode> create)
    {
        return b(direction, node, create, null);
    }

    public NavigatorState b(Direction direction, MathNode node, MathNode child)
    {
        return b(direction, node, child, null);
    }

    public NavigatorState a(Direction direction, MathNode node, MathNode child)
    {
        // Mathcad calls bf.b() with callvirt, which Roslyn only emits for a non-new receiver.
        // Mathcad calls the navigation helpers through a local (callvirt); a direct new(...).b() would be call.
        var edit = new bj(a(), direction, node, child);
        return edit.b();
    }

    public NavigatorState a(MathNode node, Direction direction, FormattedString text)
    {
        var closure = new b_();
        closure.a_ = this;
        closure.b = text;
        DelegateFunction0<MathNode> create = closure.a;
        return a(direction, node, create, null);
    }

    public NavigatorState b(MathNode node, int start, int end, string name)
    {
        var closure = new c_();
        closure.a_ = this;
        closure.b = name;
        return a(node, start, end, closure.a, null);
    }

    public NavigatorState a(MathNode node, int start, int end, string name, Fixity? fixity)
    {
        var closure = new d();
        closure.a_ = this;
        closure.b = name;
        return a(node, start, end, closure.a, fixity);
    }

    public NavigatorState a(MathNode node, int start, int end, DelegateFunction0<MathNode> create, Fixity? fixity)
    {
        if (!node.CarriesValue)
        {
            return NavigatorState.Empty;
        }

        if (start == 0 && end == node.NodeInfoValueLength)
        {
            return a(false, node, create);
        }

        var collapsed = start == end;
        if (collapsed && start == 0)
        {
            return b(Direction.Left, node, create, fixity);
        }

        if (collapsed && end == node.NodeInfoValueLength)
        {
            return b(Direction.Right, node, create, fixity);
        }

        var edit = new bk(a(), node, start, end, create(), fixity);
        return edit.b();
    }

    public NavigatorState b(MathNode node, int index, string text)
    {
        return a(node, index, FormattedString.CreateEditable(text));
    }

    public NavigatorState a(MathNode node, int start, int end, string text, CaretInsertionTypes insertionType)
    {
        FormattedString formatted;
        if (insertionType == CaretInsertionTypes.Subscript)
        {
            formatted = FormattedString.CreateEditable();
            formatted.Insert(0, text, 1);
        }
        else
        {
            formatted = FormattedString.CreateEditable(text);
        }

        return b(node, start, end, formatted);
    }

    public NavigatorState b(MathNode node, int start, int end, FormattedString text)
    {
        if (node == null)
        {
            throw new ArgumentNullException("editNode");
        }

        if (!node.CarriesValue)
        {
            throw new ArgumentException("edit node does not carry a value", "editNode");
        }

        if (start > end)
        {
            throw new ArgumentOutOfRangeException("selectionStart");
        }

        if (start < 0 || start > node.NodeInfoValueLength)
        {
            throw new ArgumentOutOfRangeException("selectionStart");
        }

        if (end > node.NodeInfoValueLength)
        {
            throw new ArgumentOutOfRangeException("selectionEnd");
        }

        var dotEdit = a(node, start, end, text);
        if (dotEdit != null)
        {
            return dotEdit.b();
        }

        bf edit = new bo(a(), node, start, end, text);
        return edit.b();
    }

    private bf a(MathNode node, int start, int end, FormattedString text)
    {
        if (text.Length == 1 && text[0] == '.' && !node.DistinctNodeEdges)
        {
            var extended = false;
            if (node.NodeInfo is IdentifierNodeInfo identifier)
            {
                if (start > 0 && identifier.Value[start - 1] == '.' && identifier.Value.GetSubscriptDepthAtPosition(start - 1) == text.GetSubscriptDepthAtPosition(0))
                {
                    start--;
                    extended = true;
                }
                else if (end < identifier.Value.Length && identifier.Value[end] == '.' && identifier.Value.GetSubscriptDepthAtPosition(end) == text.GetSubscriptDepthAtPosition(0))
                {
                    end++;
                    extended = true;
                }
            }
            else
            {
                var stringValue = (StringValueNodeInfo)node.NodeInfo;
                if (start > 0 && stringValue.Value[start - 1] == '.')
                {
                    start--;
                    extended = true;
                }
                else if (end < stringValue.Value.Length && stringValue.Value[end] == '.')
                {
                    end++;
                    extended = true;
                }
            }

            if (extended)
            {
                return new bk(a(), node, start, end, a().e().a("RANGE", Array.Empty<MathNode>()), null);
            }
        }

        return null;
    }

    private NavigatorState a(MathNode node, int start, int end, string text)
    {
        var edit = new bn(a(), node, start, end, text);
        return edit.b();
    }

    private NavigatorState a(Direction direction, MathNode node, DelegateFunction0<MathNode> create, Fixity? fixity)
    {
        var edit = new bg(a(), direction, node, create(), fixity);
        return edit.b();
    }

    private NavigatorState a(Direction direction, MathNode node, MathNode child, Fixity? fixity)
    {
        var edit = new bg(a(), direction, node, child, fixity);
        return edit.b();
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad emits the throw of a null-coalescing throw expression without the pop Roslyn adds")]
    public NavigatorState a(MathNode left, MathNode right, Direction caretSide, string name) => throw MirrorStub.NotImplemented();

    [System.Runtime.CompilerServices.SkipLocalsInit]
    public NavigatorState a(MathNode left, MathNode right, Direction caretSide, MathNode node)
    {
        if (left == null)
        {
            throw new ArgumentNullException("left");
        }

        if (right == null)
        {
            throw new ArgumentNullException("right");
        }

        if (caretSide == Direction.Indeterminate)
        {
            throw new ArgumentException("caretSide");
        }

        if (node == null)
        {
            throw new ArgumentException("mathNode");
        }

        if (node.Descriptor.IgnoreOperandsOnOvertype)
        {
            if (caretSide == Direction.Left)
            {
                return b(Direction.Left, left, node);
            }

            if (caretSide == Direction.Right)
            {
                return b(Direction.Right, right, node);
            }
        }

        var edit = new bl(a(), left, right, caretSide, node);
        return edit.b();
    }

    public ar a(NavigatorState state, Direction direction, out MathNode node)
    {
        var navigation = new bh(a(), state, direction);
        var result = navigation.b();
        node = navigation.g;
        return result;
    }

    public ar a(NavigatorState state, Direction direction)
    {
        MathNode node;
        return a(state, direction, out node);
    }

    public NavigatorState a(TypeoverState typeover)
    {
        var segment = new NavigatorSegment(typeover.LeftNavigatorState, typeover.RightNavigatorState);
        var linear = segment.a(a().f());
        if (linear != null)
        {
            var linearEdit = new ba(a(), linear);
            linearEdit.a(typeover.IncludePrimalChildren);
            linearEdit.a(typeover.NavState);
            return ((bf)linearEdit).b();
        }

        var segmentEdit = new bd(a(), segment);
        segmentEdit.a(typeover.IncludePrimalChildren);
        segmentEdit.a(typeover.NavState);
        return ((bf)segmentEdit).b();
    }

    public NavigatorState a(NavigatorSegment segment, bool includePrimalChildren)
    {
        var edit = new bd(a(), segment);
        edit.a(includePrimalChildren);
        return ((bf)edit).b();
    }

    public NavigatorState b(LinearSegment segment)
    {
        var edit = new ba(a(), segment);
        edit.a(true);
        return ((bf)edit).b();
    }

    public NavigatorState a(LinearSegment segment)
    {
        var edit = new ba(a(), segment);
        edit.a(false);
        return ((bf)edit).b();
    }

    public NavigatorState a(MathNode left, MathNode right, a1 options)
    {
        var edit = new bm(a(), left, right, options);
        return edit.b();
    }

    public NavigatorState a(bool flag, MathNode node, NavigatorState? state, DelegateFunction0<MathNode> create)
    {
        var child = create();
        var edit = new bi(a(), flag, node, state, child);
        return edit.b();
    }

    public NavigatorState a(bool flag, MathNode node, DelegateFunction0<MathNode> create)
    {
        return a(flag, node, null, create);
    }

    public NavigatorState a(bool flag, MathNode node, string name)
    {
        var closure = new e();
        closure.a_ = this;
        closure.b = name;
        return a(flag, node, null, closure.a);
    }

    public NavigatorState a(TypeoverState typeover, string name)
    {
        var closure = new f();
        closure.a_ = this;
        closure.b = name;
        if (a().e().c(closure.b) == null)
        {
            throw new ArgumentException(closure.b, "mathNodeName");
        }

        return a(typeover, closure.a);
    }

    public NavigatorState a(TypeoverState typeover, DelegateFunction0<MathNode> create)
    {
        if (typeover == null)
        {
            throw new ArgumentNullException("typeover");
        }

        var segment = new NavigatorSegment(typeover.LeftNavigatorState, typeover.RightNavigatorState);
        var edit = new be(a(), segment, create());
        edit.a(typeover.IncludePrimalChildren);
        return edit.b();
    }

    public NavigatorState a(NavigatorSegment segment, string name)
    {
        if (a().e().c(name) == null)
        {
            throw new ArgumentException(name, "mathNodeName");
        }

        var child = a().e().a(name, Array.Empty<MathNode>());
        var edit = new be(a(), segment, child);
        return edit.b();
    }

    public NavigatorState a(LinearSegment segment, string name, a1 options = a1.a)
    {
        if (a().e().c(name) == null)
        {
            throw new ArgumentException(name, "mathNodeName");
        }

        var child = a().e().a(name, Array.Empty<MathNode>());
        return a(segment, child, options);
    }

    public NavigatorState a(LinearSegment segment, MathNode node, a1 options)
    {
        var edit = new bb(a(), segment, node, options);
        return edit.b();
    }

    public NavigatorState a(TypeoverState typeover, FormattedString text)
    {
        var segment = new NavigatorSegment(typeover.LeftNavigatorState, typeover.RightNavigatorState);
        var edit = new bc(a(), segment, text);
        edit.a(typeover.IncludePrimalChildren);
        edit.a(typeover.NavState);
        return ((bf)edit).b();
    }

    public NavigatorState a(LinearSegment segment, FormattedString text)
    {
        var navigatorSegment = NavigatorSegment.NavigatorSegmentFromLinearSegment(segment);
        var edit = new bc(a(), navigatorSegment, text);
        return ((bf)edit).b();
    }

    public NavigatorState a(NavigatorState state)
    {
        var edit = new a9(a(), state.Current, state.CaretSide, state.CaretPosition);
        return edit.b();
    }

    public NavigatorState a(MathNode node)
    {
        var edit = new a8(a(), node);
        return edit.b();
    }

    partial class a_
    {
        [MirrorName("a")]
        public ax a__;

        public string b;

        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt")]
        internal MathNode a() => throw MirrorStub.NotImplemented();
    }

    partial class b_
    {
        [MirrorName("a")]
        public ax a_;

        public FormattedString b;

        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt")]
        internal MathNode a() => throw MirrorStub.NotImplemented();
    }

    partial class c_
    {
        [MirrorName("a")]
        public ax a_;

        public string b;

        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt")]
        internal MathNode a() => throw MirrorStub.NotImplemented();
    }

    partial class d
    {
        [MirrorName("a")]
        public ax a_;

        public string b;

        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt")]
        internal MathNode a() => throw MirrorStub.NotImplemented();
    }

    partial class e
    {
        [MirrorName("a")]
        public ax a_;

        public string b;

        internal MathNode a()
        {
            return a_.b__.e().a(b, Array.Empty<MathNode>());
        }
    }

    partial class f
    {
        [MirrorName("a")]
        public ax a_;

        public string b;

        [MirrorStub]
        [MirrorBlocked("Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt")]
        internal MathNode a() => throw MirrorStub.NotImplemented();
    }
}
