using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor;
using Quire.Mirror;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal partial class VisualOutfixNodeEditor
{
    public static readonly DependencyProperty NodeSideProperty;
    public static readonly DependencyProperty CaretOpacityProperty;
    public static readonly DependencyProperty ScoperModeProperty;
    public static readonly DependencyProperty ScopeColorProperty;
    public static readonly DependencyProperty ScopeOpacityProperty;

    protected readonly Fence _leftFence;
    protected readonly Fence _rightFence;
    protected RubberBandHighlighter _highlighter;
    protected Point _firstFenceOffset;

    public Direction NodeSide
    {
        get => (Direction)GetValue(NodeSideProperty);
        set => SetValue(NodeSideProperty, value);
    }

    public EquationEditModeEnum EditMode
    {
        set => SetValue(ScoperModeProperty, value);
    }

    protected double CaretOpacity => (double)GetValue(CaretOpacityProperty);

    private static void OnScoperModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualOutfixNodeEditor)d).UpdateTypeover((EquationEditModeEnum)e.NewValue);
    }

    private static void OnScopeOpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualOutfixNodeEditor)d).OnCaretOpacityChanged((double)e.NewValue);
    }

    private static void OnCaretOpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualOutfixNodeEditor)d).OnCaretOpacityChanged((double)e.NewValue);
    }

    private static void OnNodeSidePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualOutfixNodeEditor)d).OnNodeSideChanged((Direction)e.NewValue);
    }

    private static void OnScopeColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualOutfixNodeEditor)d).OnScopeColorChanged((System.Drawing.Color)e.NewValue);
    }

    static VisualOutfixNodeEditor()
    {
        FrameworkPropertyMetadata nodeSideMetadata = new FrameworkPropertyMetadata();
        nodeSideMetadata.DefaultValue = Direction.Indeterminate;
        nodeSideMetadata.AffectsArrange = true;
        nodeSideMetadata.PropertyChangedCallback += OnNodeSidePropertyChanged;
        NodeSideProperty = DependencyProperty.Register("NodeSide", typeof(Direction), typeof(VisualOutfixNodeEditor), nodeSideMetadata);
        FrameworkPropertyMetadata caretOpacityMetadata = new FrameworkPropertyMetadata();
        caretOpacityMetadata.AffectsRender = true;
        caretOpacityMetadata.PropertyChangedCallback += OnCaretOpacityPropertyChanged;
        CaretOpacityProperty = DependencyProperty.Register("CaretOpacity", typeof(double), typeof(VisualOutfixNodeEditor), caretOpacityMetadata);
        FrameworkPropertyMetadata scopeColorMetadata = new FrameworkPropertyMetadata();
        scopeColorMetadata.AffectsRender = true;
        scopeColorMetadata.PropertyChangedCallback += OnScopeColorPropertyChanged;
        scopeColorMetadata.DefaultValue = System.Drawing.Color.Transparent;
        ScopeColorProperty = DependencyProperty.Register("ScopeColor", typeof(System.Drawing.Color), typeof(VisualOutfixNodeEditor), scopeColorMetadata);
        FrameworkPropertyMetadata scopeOpacityMetadata = new FrameworkPropertyMetadata();
        scopeOpacityMetadata.AffectsRender = true;
        scopeOpacityMetadata.PropertyChangedCallback += OnScopeOpacityPropertyChanged;
        ScopeOpacityProperty = DependencyProperty.Register("ScopeOpacity", typeof(double), typeof(VisualOutfixNodeEditor), scopeOpacityMetadata);
        FrameworkPropertyMetadata scoperModeMetadata = new FrameworkPropertyMetadata();
        scoperModeMetadata.AffectsRender = true;
        scoperModeMetadata.DefaultValue = EquationEditModeEnum.Scope;
        scoperModeMetadata.PropertyChangedCallback += OnScoperModePropertyChanged;
        ScoperModeProperty = DependencyProperty.Register("ScoperMode", typeof(EquationEditModeEnum), typeof(VisualOutfixNodeEditor), scoperModeMetadata);
    }

    public VisualOutfixNodeEditor(VisualOutfixNode editNode, VisualMathRegionNode region)
        : base(editNode, region)
    {
        Fence fence = editNode.LeftFence as Fence;
        _leftFence = fence.Clone() as Fence;
        AddVisualChild(_leftFence);
        Fence fence2 = editNode.RightFence as Fence;
        _rightFence = fence2.Clone() as Fence;
        AddVisualChild(_rightFence);
        GeneralTransform transform;
        if (editNode.Horizontal)
        {
            transform = fence.TransformToAncestor(editNode);
        }
        else
        {
            transform = fence2.TransformToAncestor(editNode);
        }
        _firstFenceOffset = transform.Transform(new Point(0.0, 0.0));
        EditNode.SetParensVisibility(Visibility.Hidden);
        BindToSettings();
    }

    public override void GetFocus()
    {
        base.GetFocus();
        SetParensEditorVisibility(Visibility.Visible);
    }

    public override void Remove()
    {
        EditNode.SetParensVisibility(Visibility.Visible);
        if (_highlighter != null)
        {
            _highlighter.Remove();
        }
        _highlighter = null;
        base.Remove();
    }

    private new void BindToSettings()
    {
        base.BindToSettings();
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretOpacityProperty, "CaretHighlightOpacity");
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, ScopeOpacityProperty, "NearestNeighborOpacity");
    }

    private void UpdateTypeover(EquationEditModeEnum mode)
    {
        if (mode != EquationEditModeEnum.Typeover)
        {
            UpdateParens((Direction)GetValue(NodeSideProperty));
            return;
        }
        RemoveHighlight();
        _highlighter = new RubberBandHighlighter(this, this);
        _highlighter.CornerStyle = HighlightCornerStyle.Rounded;
        BindHighlighterProperties(_highlighter, EquationEditModeEnum.Typeover);
        SetParensEditorVisibility(Visibility.Hidden);
    }

    protected void RemoveHighlight()
    {
        if (_highlighter != null)
        {
            _highlighter.Remove();
        }
    }

    protected Fence GetFence()
    {
        Fence result = null;
        if (NodeSide == Direction.Left)
        {
            result = _leftFence;
        }
        else if (NodeSide == Direction.Right)
        {
            result = _rightFence;
        }
        return result;
    }

    protected override void UpdateCaretBlinking()
    {
        Fence fence = GetFence();
        if (fence != null)
        {
            int period = 0;
            if (Blink)
            {
                period = GetCaretBlinkPeriod();
            }
            WpfUtils.Blink(fence, period);
        }
    }

    protected void SetParensEditorVisibility(Visibility visibility)
    {
        EditNode.SetParensVisibility((visibility == Visibility.Visible) ? Visibility.Hidden : Visibility.Visible);
        _leftFence.Visibility = visibility;
        _rightFence.Visibility = visibility;
    }

    public new void SetCaretType(bool isReadWrite)
    {
        if (!isReadWrite)
        {
            WpfUtils.BindToSetting(MathcadSettings.Instance, this, VisualMathNodeEditor<VisualOutfixNode>.CaretColorProperty, "ReadOnlyCaretColor");
        }
        base.SetCaretType(isReadWrite);
    }

    private void OnNodeSideChanged(Direction direction)
    {
        UpdateParens(direction);
    }

    protected override void OnCaretColorChanged(System.Drawing.Color color)
    {
        UpdateParens((Direction)GetValue(NodeSideProperty));
    }

    private void OnCaretOpacityChanged(double d)
    {
        UpdateParens((Direction)GetValue(NodeSideProperty));
    }

    private void OnScopeColorChanged(System.Drawing.Color color)
    {
        UpdateParens((Direction)GetValue(NodeSideProperty));
    }

    protected override Size MeasureOverride(Size constraint)
    {
        var size = new Size(10.0, 10.0);
        var visualOutfixNode = AdornedElement as VisualOutfixNode;
        if (AdornedElement != null)
        {
            size = visualOutfixNode?.DesiredSizeWithoutFences ?? AdornedElement.DesiredSize;
        }

        _leftFence.ContentSize = size;
        _leftFence.Measure(WpfUtils.SizeInfinity);
        _rightFence.ContentSize = size;
        _rightFence.Measure(WpfUtils.SizeInfinity);
        if (visualOutfixNode != null && !visualOutfixNode.Horizontal)
        {
            size.Width = _leftFence.DesiredSize.Width;
            size.Height += _leftFence.DesiredSize.Height + _rightFence.DesiredSize.Height;
        }
        else
        {
            size.Height = _leftFence.DesiredSize.Height;
            size.Width += _leftFence.DesiredSize.Width + _rightFence.DesiredSize.Width;
        }

        return size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var outfixNode = AdornedElement as VisualOutfixNode;
        if (outfixNode != null && !outfixNode.Horizontal)
        {
            var y = 0.0;
            _rightFence.Arrange(new Rect(new Point(_firstFenceOffset.X, y), _rightFence.DesiredSize));
            y += DesiredSize.Height;
            y -= _leftFence.DesiredSize.Height;
            _leftFence.Arrange(new Rect(new Point(_firstFenceOffset.X, y), _leftFence.DesiredSize));
            return DesiredSize;
        }
        else
        {
            // Mathcad scopes the horizontal locals in an else block, which fixes the local numbering.
            var x = 0.0;
            _leftFence.Arrange(new Rect(new Point(x, _firstFenceOffset.Y), _leftFence.DesiredSize));
            x += DesiredSize.Width;
            x -= _rightFence.DesiredSize.Width;
            _rightFence.Arrange(new Rect(new Point(x, _firstFenceOffset.Y), _rightFence.DesiredSize));
            return DesiredSize;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the natural source form stores Region.RootNode and nodeChildren into locals before constructing the highlighter, while Mathcad keeps RootNode on the stack and does a nodeChildren store/reload; an assignment-expression form adds dup instead of the required store/reload. A source switch over direction lowers to brfalse plus a second compare and unconditional branch (106 instructions), versus Mathcad's two brtrue/br.un branches (99 instructions); the prior if-chain variant has the same branch-polarity mismatch.")]
    protected virtual void UpdateParens(Direction direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected void BindHighlighterProperties(RubberBandHighlighter highlighter, EquationEditModeEnum mode)
    {
        if (mode == EquationEditModeEnum.Scope)
        {
            BindingOperations.ClearBinding(highlighter, RubberBandHighlighter.ColorProperty);
            highlighter.SetValue(RubberBandHighlighter.ColorProperty, System.Drawing.Color.Transparent);
        }
        else if (mode == EquationEditModeEnum.Typeover)
        {
            WpfUtils.BindToSetting(MathcadSettings.Instance, highlighter, RubberBandHighlighter.ColorProperty, "TypeoverColor");
            highlighter.Opacity = CaretOpacity;
        }
    }
}
