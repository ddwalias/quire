using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using Quire.EquationEditor.View;
using Quire.Wpf;
using Size = System.Windows.Size;

namespace Quire.Controls.Internal;

internal partial class VisualNthRootNodeEditor
{
    public static readonly DependencyProperty OperatorSelectedProperty;

    public static readonly DependencyProperty CaretOpacityProperty;

    private readonly VisualScaledSymbolNode _rootSymbol;

    private readonly Fence _overbar;

    private readonly List<RubberBandHighlighter> _operandHighlighters = new List<RubberBandHighlighter>();

    private bool OperatorSelected
    {
        get => (bool)GetValue(OperatorSelectedProperty);
        set => SetValue(OperatorSelectedProperty, value);
    }

    private static void OnOperatorSelectedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualNthRootNodeEditor)d).OnOperatorSelectedChanged();
    }

    private static void OnCaretOpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualNthRootNodeEditor)d).OnCaretOpacityChanged((double)e.NewValue);
    }

    static VisualNthRootNodeEditor()
    {
        var selectedMetadata = new FrameworkPropertyMetadata();
        selectedMetadata.AffectsRender = true;
        selectedMetadata.DefaultValue = false;
        selectedMetadata.PropertyChangedCallback += OnOperatorSelectedPropertyChanged;
        OperatorSelectedProperty = DependencyProperty.Register("OperatorSelected", typeof(bool), typeof(VisualNthRootNodeEditor), selectedMetadata);
        var opacityMetadata = new FrameworkPropertyMetadata();
        opacityMetadata.AffectsRender = true;
        opacityMetadata.PropertyChangedCallback += OnCaretOpacityPropertyChanged;
        CaretOpacityProperty = DependencyProperty.Register("CaretOpacity", typeof(double), typeof(VisualNthRootNodeEditor), opacityMetadata);
    }

    private void OnOperatorSelectedChanged()
    {
        UpdateOperatorSymbols();
    }

    protected override void OnCaretColorChanged(System.Drawing.Color color)
    {
        UpdateOperatorSymbols();
    }

    private void OnCaretOpacityChanged(double d)
    {
        UpdateOperatorSymbols();
    }

    public VisualNthRootNodeEditor(VisualNthRootOperatorNode editNode, VisualMathRegionNode region)
        : base((VisualMathNode)editNode, region)
    {
        _rootSymbol = editNode.RootSymbol.Clone();
        AddVisualChild(_rootSymbol);
        _overbar = editNode.Overbar.Clone() as Fence;
        AddVisualChild(_overbar);
        BindToSettings();
    }

    public void SelectOperator(bool selected)
    {
        OperatorSelected = selected;
    }

    public override void GetFocus()
    {
        base.GetFocus();
        SetVisibilityOfEditorSymbols(Visibility.Visible);
    }

    public override void Remove()
    {
        EditNode.SetVisibilityOfOperatorSymbol(Visibility.Visible);
        RemoveHighlighters();
        base.Remove();
    }

    protected override Size MeasureOverride(Size constraint)
    {
        var desiredSize = AdornedElement.DesiredSize;
        if (!(AdornedElement is VisualNthRootOperatorNode visualNthRootOperatorNode))
        {
            return desiredSize;
        }

        var rootSymbol = _rootSymbol;
        var renderSize = visualNthRootOperatorNode.RootSymbol.RenderSize;
        rootSymbol.Width = renderSize.Width;
        var rootSymbol2 = _rootSymbol;
        renderSize = visualNthRootOperatorNode.RootSymbol.RenderSize;
        rootSymbol2.Height = renderSize.Height;
        _rootSymbol.Measure(WpfUtils.SizeInfinity);
        var overbar = _overbar;
        renderSize = visualNthRootOperatorNode.Overbar.RenderSize;
        overbar.Width = renderSize.Width;
        var overbar2 = _overbar;
        renderSize = visualNthRootOperatorNode.Overbar.RenderSize;
        overbar2.Height = renderSize.Height;
        _overbar.Measure(WpfUtils.SizeInfinity);
        return desiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (!(AdornedElement is VisualNthRootOperatorNode visualNthRootOperatorNode))
        {
            return finalSize;
        }

        _rootSymbol.Arrange(new Rect(visualNthRootOperatorNode.RootSymbolTopLeft, _rootSymbol.DesiredSize));
        _overbar.Arrange(new Rect(visualNthRootOperatorNode.OverbarTopLeft, _overbar.DesiredSize));
        return finalSize;
    }

    private void UpdateOperatorSymbols()
    {
        if (OperatorSelected)
        {
            SetVisibilityOfEditorSymbols(Visibility.Visible);
            System.Windows.Media.Color value = WpfUtils.GdiToWpf(GetCaretColor());
            _rootSymbol.MathFormat.FontColor = value;
            _rootSymbol.Opacity = 1.0;
            _overbar.MathFormat.FontColor = value;
            _overbar.Opacity = 1.0;
            if (_operandHighlighters.Count == 0)
            {
                var nodeChildren = ((VisualNthRootOperatorNode)AdornedElement).NodeChildren;
                foreach (var node in nodeChildren)
                {
                    _operandHighlighters.Add(CreateNodeHighlighter(node, HighlightCornerStyle.Rounded, node));
                }
            }
        }
        else
        {
            SetVisibilityOfEditorSymbols(Visibility.Hidden);
            RemoveHighlighters();
        }

        UpdateCaretBlinking();
    }

    private new void BindToSettings()
    {
        base.BindToSettings();
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretOpacityProperty, "CaretHighlightOpacity");
    }

    private void RemoveHighlighters()
    {
        foreach (var operandHighlighter in _operandHighlighters)
        {
            operandHighlighter.Remove();
        }

        _operandHighlighters.Clear();
    }

    protected override void UpdateCaretBlinking()
    {
        var period = 0;
        if (Blink)
        {
            period = GetCaretBlinkPeriod();
        }

        WpfUtils.Blink(new UIElement[2] { _rootSymbol, _overbar }, period);
    }

    private void SetVisibilityOfEditorSymbols(Visibility visibility)
    {
        EditNode.SetVisibilityOfOperatorSymbol((visibility == Visibility.Visible) ? Visibility.Hidden : Visibility.Visible);
        _rootSymbol.Visibility = visibility;
        _overbar.Visibility = visibility;
    }

    public void SetNodeHighlights(params IVisualMathNode[] nodes)
    {
        foreach (var operandHighlighter in _operandHighlighters)
        {
            operandHighlighter.Remove();
        }

        foreach (var node in nodes)
        {
            _operandHighlighters.Add(CreateNodeHighlighter((VisualMathNode)node, HighlightCornerStyle.Rounded, (VisualMathNode)node));
        }
    }

    public void AddNodesHighlight(params IVisualMathNode[] nodes)
    {
        AddNodesHighlight(onlyCorElem: false, nodes);
    }

    public void AddNodesHighlight(bool onlyCorElem, params IVisualMathNode[] nodes)
    {
        var array = new VisualMathNode[nodes.Length];
        for (var i = 0; i < nodes.Length; i++)
        {
            array[i] = (VisualMathNode)nodes[i];
        }

        _operandHighlighters.Add(CreateNodeHighlighter(onlyCorElem, Region.RootNode as VisualMathNode, HighlightCornerStyle.Rounded, array));
    }

    public void RemoveNodeHighlights()
    {
        foreach (var operandHighlighter in _operandHighlighters)
        {
            operandHighlighter.Remove();
        }
    }

    public void ShowOperatorHighlight(bool show)
    {
        EditNode.RootSymbol.Visibility = (show ? Visibility.Hidden : Visibility.Visible);
        EditNode.Overbar.Visibility = (show ? Visibility.Hidden : Visibility.Visible);
        InvalidateVisual();
    }

    public IEnumerable<UIElement> Convert(IEnumerable<IVisualMathNode> unconverted)
    {
        foreach (var node in unconverted)
        {
            foreach (var coreElement in node.CoreElements)
            {
                yield return coreElement;
            }
        }
    }

    protected RubberBandHighlighter CreateNodeHighlighter(bool onlyCoreElem, UIElement root, HighlightCornerStyle style, params VisualMathNode[] node)
    {
        RubberBandHighlighter highlighter;
        if (onlyCoreElem)
        {
            highlighter = new RubberBandHighlighter(root ?? Region, Convert(node));
        }
        else
        {
            highlighter = new RubberBandHighlighter(root ?? Region, node);
        }

        highlighter.CornerStyle = style;
        BindHighlighterProperties(highlighter);
        return highlighter;
    }
}
