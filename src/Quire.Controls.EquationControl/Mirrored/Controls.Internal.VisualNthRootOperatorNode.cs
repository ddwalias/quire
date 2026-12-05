using System;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using Quire.Mirror;

namespace Quire.Controls.Internal;

internal partial class VisualNthRootOperatorNode
{
    public static readonly DependencyProperty ContentSizeProperty = DependencyProperty.Register("ContentSize", typeof(Size), typeof(VisualNthRootOperatorNode), new FrameworkPropertyMetadata(default(Size), FrameworkPropertyMetadataOptions.AffectsMeasure));

    private static readonly MathNodeDescriptor _nthRootDescriptor = DefaultDescriptorTable.Default["NTHROOT"];

    private VisualMathNode[] _nodeChildren = new VisualMathNode[_nthRootDescriptor.ChildCount];

    private readonly VisualScaledSymbolNode _rootSymbol = new VisualScaledSymbolNode('√');

    private readonly Fence _overbar = new Overline();

    public static double ROOT_EXPR_TOP_PADDING = 2.0;

    public static double ROOT_EXPR_HORIZONTAL_PADDING = 1.0;

    public static double ROOT_SYMBOL_X_POS_ADJUSTMENT = 3.0;

    public static double ROOT_SYMBOL_Y_POS_ADJUSTMENT = 0.45;

    public static double NTH_EXPR_BOTTOM_PADDING = 1.0;

    public static double ROOT_SYMBOL_RIGHT_MARGIN;

    private NthRootLayoutManager _layout;

    public Size ContentSize
    {
        get => (Size)GetValue(ContentSizeProperty);
        set => SetValue(ContentSizeProperty, value);
    }

    public override IVisualMathNode this[int index]
    {
        get => _nodeChildren[index];
        set
        {
            if (index > _nthRootDescriptor.ChildCount)
            {
                throw new InvalidOperationException(string.Format("Index cannot be greater than {0} when adding child nodes to an NthRoot.", _nthRootDescriptor.ChildCount - 1));
            }

            var node = value as VisualMathNode;
            if (node != null && index == 0)
            {
                if (node is VisualPlaceholderNode)
                {
                    node.ShowOperatorOnlyWhenActive = true;
                }
                else
                {
                    node.ShowOperatorOnlyWhenActive = false;
                }

                var scaledFontSize = FontManager.GetScaledFontSize(MathFormat, FontConstants.ScriptFontSizeRatio);
                DebugTools.DevAssert(node.MathFormat.FontSize == scaledFontSize, null);
            }

            _nodeChildren[index] = node;
            Children.Add(node);
        }
    }

    public VisualMathNode[] NodeChildren => _nodeChildren;

    public VisualScaledSymbolNode RootSymbol => _rootSymbol;

    public Fence Overbar => _overbar;

    public override IVisualMathNode[] NavigatableParts => new IVisualMathNode[1] { RootSymbol };

    public Point RootSymbolTopLeft
    {
        get
        {
            var rootSymbolRect = _layout.RootSymbolRect;
            return rootSymbolRect.TopLeft;
        }
    }

    public Point OverbarTopLeft
    {
        get
        {
            var overbarRect = _layout.OverbarRect;
            return overbarRect.TopLeft;
        }
    }

    public override double TextBaselineY
    {
        get
        {
            if (_layout == null)
            {
                return 0.0;
            }

            return _layout.TextBaselineOffset;
        }
    }

    public override double EffectiveBaselineY
    {
        get
        {
            var effectiveBaselineY = _rootSymbol.EffectiveBaselineY;
            var overbarRect = _layout.OverbarRect;
            return effectiveBaselineY + overbarRect.Top;
        }
    }

    public override double EffectiveScriptBaselineY => _nodeChildren[1].EffectiveScriptBaselineY;

    static VisualNthRootOperatorNode()
    {
    }

    public VisualNthRootOperatorNode()
    {
        ROOT_SYMBOL_RIGHT_MARGIN = _rootSymbol.Margin.Right;
        _nodeChildren = new VisualMathNode[_nthRootDescriptor.ChildCount];
        Children.Add(_rootSymbol);
        Children.Add(_overbar);
    }

    public override void ModifyChildMathFormat(int childIndex, MathFormatValues childMathFormat)
    {
        if (childIndex == 0)
        {
            childMathFormat.FontSize = FontManager.GetScaledFontSize(MathFormat, FontConstants.ScriptFontSizeRatio);
        }
    }

    public void SetVisibilityOfOperatorSymbol(Visibility visibility)
    {
        RootSymbol.Visibility = visibility;
        Overbar.Visibility = visibility;
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        _layout.FindClosestChild(hitPoint, out var childType, out var childIndex, out var childSideHit);
        if (childType == LayoutChildType.Child)
        {
            var node = _nodeChildren[childIndex];
            var transform = TransformToDescendant(node);
            return node.GetNodeAtPoint(transform.Transform(hitPoint));
        }

        if (childIndex == 0 && childSideHit == Direction.Left)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Left, Direction.Indeterminate, hitPoint);
        }

        if (childIndex == 1 && childSideHit == Direction.Right)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Right, Direction.Indeterminate, hitPoint);
        }

        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: predeclaring childItems, operatorPartItems, nodeChildren and i matches Mathcad's slots 0-3 but struct assignments still add dup/temporary locals; the natural decompiled form puts nodeChildren first, then Size and double before the LayoutItem arrays; assigning ContentSize inside each Measure argument adds dup and a second Size temporary. Mathcad's statement-level Size stores are read through ldloca and its arrays/index locals precede the Size temporary.")]
    protected override Size MeasureStaticLayout(Size availableSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        _nodeChildren[0].ArrangeMathNode(_layout.ChildItems[0].Rect);
        _nodeChildren[1].ArrangeMathNode(_layout.ChildItems[1].Rect);
        RootSymbol.ArrangeMathNode(_layout.RootSymbolRect);
        Overbar.ArrangeMathNode(_layout.OverbarRect);
        return DesiredSize;
    }
}
