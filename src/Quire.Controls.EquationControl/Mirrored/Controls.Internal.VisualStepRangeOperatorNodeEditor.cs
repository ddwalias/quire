using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using Quire.EquationEditor.View;
using Quire.Wpf;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace Quire.Controls.Internal;

internal partial class VisualStepRangeOperatorNodeEditor
{
    public static readonly DependencyProperty NodeSideProperty;

    public static readonly DependencyProperty CaretOpacityProperty;

    private readonly VisualSymbolNode _commaSymbol;

    private readonly VisualSymbolNode _doubleDotSymbol;

    private readonly List<RubberBandHighlighter> _operandHighlighters = new List<RubberBandHighlighter>();

    private readonly double _yOffset;

    public Direction NodeSide
    {
        get => (Direction)GetValue(NodeSideProperty);
        set => SetValue(NodeSideProperty, value);
    }

    private double CaretOpacity => (double)GetValue(CaretOpacityProperty);

    private static void OnCaretOpacityPropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        ((VisualStepRangeOperatorNodeEditor)o).OnCaretOpacityChanged((double)e.NewValue);
    }

    private static void OnNodeSidePropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        ((VisualStepRangeOperatorNodeEditor)o).OnNodeSideChanged((Direction)e.NewValue);
    }

    static VisualStepRangeOperatorNodeEditor()
    {
        var sideMetadata = new FrameworkPropertyMetadata();
        sideMetadata.DefaultValue = Direction.Indeterminate;
        sideMetadata.AffectsArrange = true;
        sideMetadata.PropertyChangedCallback += OnNodeSidePropertyChanged;
        NodeSideProperty = DependencyProperty.Register("NodeSide", typeof(Direction), typeof(VisualStepRangeOperatorNodeEditor), sideMetadata);
        var opacityMetadata = new FrameworkPropertyMetadata();
        opacityMetadata.AffectsRender = true;
        opacityMetadata.PropertyChangedCallback += OnCaretOpacityPropertyChanged;
        CaretOpacityProperty = DependencyProperty.Register("CaretOpacity", typeof(double), typeof(VisualStepRangeOperatorNodeEditor), opacityMetadata);
    }

    private void OnNodeSideChanged(Direction direction)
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

    public VisualStepRangeOperatorNodeEditor(VisualStepRangeOperatorNode editNode, VisualMathRegionNode region)
        : base((VisualMathNode)editNode, region)
    {
        _commaSymbol = ((VisualSymbolNode)editNode.OperatorSymbols[0]).Clone();
        AddVisualChild(_commaSymbol);
        _doubleDotSymbol = ((VisualSymbolNode)editNode.OperatorSymbols[1]).Clone();
        AddVisualChild(_doubleDotSymbol);
        BindToSettings();
        var origin = editNode.OperatorSymbols[0].TransformToAncestor(editNode).Transform(new Point(0.0, 0.0));
        _yOffset = origin.Y;
    }

    public override void GetFocus()
    {
        base.GetFocus();
        SetVisibilityOfEditorSymbols(Visibility.Visible);
    }

    public override void Remove()
    {
        EditNode.SetVisibilityOfOperatorSymbols(Visibility.Visible);
        RemoveHighlighters();
        base.Remove();
    }

    protected override Size MeasureOverride(Size constraint)
    {
        var desiredSize = AdornedElement.DesiredSize;
        if (!(AdornedElement is VisualStepRangeOperatorNode))
        {
            return desiredSize;
        }

        _commaSymbol.Measure(WpfUtils.SizeInfinity);
        _doubleDotSymbol.Measure(WpfUtils.SizeInfinity);
        return desiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (!(AdornedElement is VisualStepRangeOperatorNode visualStepRangeOperatorNode))
        {
            return finalSize;
        }

        var width = visualStepRangeOperatorNode.Operands[0].DesiredSize.Width;
        _commaSymbol.Arrange(new Rect(new Point(width, _yOffset), _commaSymbol.DesiredSize));
        width = visualStepRangeOperatorNode.Operands[0].DesiredSize.Width + visualStepRangeOperatorNode.OperatorSymbols[0].DesiredSize.Width + visualStepRangeOperatorNode.Operands[1].DesiredSize.Width;
        _doubleDotSymbol.Arrange(new Rect(new Point(width, _yOffset), _doubleDotSymbol.DesiredSize));
        return finalSize;
    }

    private new void BindToSettings()
    {
        base.BindToSettings();
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretOpacityProperty, "CaretHighlightOpacity");
    }

    private void UpdateOperatorSymbols()
    {
        if (NodeSide == Direction.Indeterminate)
        {
            RemoveHighlighters();
        }
        else if (_operandHighlighters.Count == 0)
        {
            var operands = ((VisualStepRangeOperatorNode)AdornedElement).Operands;
            foreach (var operand in operands)
            {
                _operandHighlighters.Add(CreateNodeHighlighter(operand, HighlightCornerStyle.Rounded, operand));
            }
        }

        SetVisibilityOfEditorSymbols(Visibility.Visible);
        System.Windows.Media.Color value = WpfUtils.GdiToWpf(GetCaretColor());
        if (NodeSide == Direction.Left)
        {
            _commaSymbol.MathFormat.FontColor = value;
            _commaSymbol.Opacity = 1.0;
            _doubleDotSymbol.MathFormat.FontColor = value;
            _doubleDotSymbol.Opacity = CaretOpacity;
        }
        else if (NodeSide == Direction.Right)
        {
            _commaSymbol.MathFormat.FontColor = value;
            _commaSymbol.Opacity = CaretOpacity;
            _doubleDotSymbol.MathFormat.FontColor = value;
            _doubleDotSymbol.Opacity = 1.0;
        }
        else
        {
            SetVisibilityOfEditorSymbols(Visibility.Hidden);
        }

        if (IsCaretBlinkEnabled())
        {
            UpdateCaretBlinking();
        }
    }

    private void RemoveHighlighters()
    {
        foreach (var operandHighlighter in _operandHighlighters)
        {
            operandHighlighter.Remove();
        }

        _operandHighlighters.Clear();
    }

    private VisualSymbolNode GetSymbolNode()
    {
        VisualSymbolNode result = null;
        if (NodeSide == Direction.Left)
        {
            result = _commaSymbol;
        }
        else if (NodeSide == Direction.Right)
        {
            result = _doubleDotSymbol;
        }

        return result;
    }

    protected override void UpdateCaretBlinking()
    {
        var symbolNode = GetSymbolNode();
        if (symbolNode != null)
        {
            var period = 0;
            if (Blink)
            {
                period = GetCaretBlinkPeriod();
            }

            WpfUtils.Blink(symbolNode, period);
        }
    }

    private void SetVisibilityOfEditorSymbols(Visibility visibility)
    {
        EditNode.SetVisibilityOfOperatorSymbols((visibility == Visibility.Visible) ? Visibility.Hidden : Visibility.Visible);
        _commaSymbol.Visibility = visibility;
        _doubleDotSymbol.Visibility = visibility;
    }
}
