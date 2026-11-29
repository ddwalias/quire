using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using Quire.EquationEditor.View;
using Quire.Wpf;
using Size = System.Windows.Size;

namespace Quire.Controls.Internal;

internal partial class VisualSymbolicEvaluationNodeEditor
{
    public static readonly DependencyProperty OperatorSelectedProperty;

    public static readonly DependencyProperty CaretOpacityProperty;

    private readonly Fence _symEvalSymbol;

    private readonly List<RubberBandHighlighter> _operandHighlighters = new List<RubberBandHighlighter>();

    private bool OperatorSelected
    {
        get => (bool)GetValue(OperatorSelectedProperty);
        set => SetValue(OperatorSelectedProperty, value);
    }

    private static void OnOperatorSelectedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualSymbolicEvaluationNodeEditor)d).OnOperatorSelectedChanged();
    }

    private static void OnCaretOpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualSymbolicEvaluationNodeEditor)d).OnCaretOpacityChanged((double)e.NewValue);
    }

    static VisualSymbolicEvaluationNodeEditor()
    {
        var selectedMetadata = new FrameworkPropertyMetadata();
        selectedMetadata.AffectsRender = true;
        selectedMetadata.DefaultValue = false;
        selectedMetadata.PropertyChangedCallback += OnOperatorSelectedPropertyChanged;
        OperatorSelectedProperty = DependencyProperty.Register("OperatorSelected", typeof(bool), typeof(VisualSymbolicEvaluationNodeEditor), selectedMetadata);
        var opacityMetadata = new FrameworkPropertyMetadata();
        opacityMetadata.AffectsRender = true;
        opacityMetadata.PropertyChangedCallback += OnCaretOpacityPropertyChanged;
        CaretOpacityProperty = DependencyProperty.Register("CaretOpacity", typeof(double), typeof(VisualSymbolicEvaluationNodeEditor), opacityMetadata);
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

    public VisualSymbolicEvaluationNodeEditor(VisualSymbolicEvaluationNode editNode, VisualMathRegionNode region)
        : base((VisualMathNode)editNode, region)
    {
        _symEvalSymbol = (Fence)editNode.SymEvalSymbol.Clone();
        AddVisualChild(_symEvalSymbol);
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
        RemoveNodeHighlights();
        base.Remove();
    }

    protected override Size MeasureOverride(Size constraint)
    {
        DebugTools.DevAssert(AdornedElement == EditNode, "The symbolic eval editor is not adorning the expected symbolic eval node.");
        _symEvalSymbol.ContentSize = EditNode.SymEvalSymbol.ContentSize;
        _symEvalSymbol.Measure(WpfUtils.SizeInfinity);
        return EditNode.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (!(AdornedElement is VisualSymbolicEvaluationNode visualSymbolicEvaluationNode))
        {
            return finalSize;
        }

        _symEvalSymbol.Arrange(new Rect(visualSymbolicEvaluationNode.SymEvalSymbolTopLeft, _symEvalSymbol.DesiredSize));
        return finalSize;
    }

    private void UpdateOperatorSymbols()
    {
        if (OperatorSelected)
        {
            SetVisibilityOfEditorSymbols(Visibility.Visible);
            System.Windows.Media.Color value = WpfUtils.GdiToWpf(GetCaretColor());
            _symEvalSymbol.MathFormat.FontColor = value;
            _symEvalSymbol.Opacity = 1.0;
        }
        else
        {
            SetVisibilityOfEditorSymbols(Visibility.Hidden);
            RemoveNodeHighlights();
        }

        if (IsCaretBlinkEnabled())
        {
            UpdateCaretBlinking();
        }
    }

    private new void BindToSettings()
    {
        base.BindToSettings();
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretOpacityProperty, "CaretHighlightOpacity");
    }

    protected override void UpdateCaretBlinking()
    {
        var period = 0;
        if (Blink)
        {
            period = GetCaretBlinkPeriod();
        }

        WpfUtils.Blink(_symEvalSymbol, period);
    }

    private void SetVisibilityOfEditorSymbols(Visibility visibility)
    {
        EditNode.SetVisibilityOfOperatorSymbol((visibility == Visibility.Visible) ? Visibility.Hidden : Visibility.Visible);
        _symEvalSymbol.Visibility = visibility;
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

        _operandHighlighters.Clear();
    }

    public void ShowOperatorHighlight(bool show)
    {
        EditNode.SymEvalSymbol.Visibility = (show ? Visibility.Hidden : Visibility.Visible);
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
