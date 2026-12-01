using Quire.Mirror;
using Color = System.Drawing.Color;
using Size = System.Windows.Size;
using Quire.Wpf;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor.View;
using Quire.Controls.InputControls;

namespace Quire.Controls.Internal;

internal partial class VisualBinaryOperatorNodeEditor
{
    public static DependencyProperty OperatorSelectedProperty;

    static VisualBinaryOperatorNodeEditor()
    {
        var metadata = new FrameworkPropertyMetadata();
        metadata.AffectsRender = true;
        metadata.PropertyChangedCallback += OnOperatorSelectedPropertyChanged;
        OperatorSelectedProperty = DependencyProperty.Register("OperatorSelected", typeof(bool), typeof(VisualBinaryOperatorNodeEditor), metadata);
    }

    protected bool _showOperatorHighlight;

    protected System.Windows.Media.Brush _caretBrush;

    private readonly List<RubberBandHighlighter> _highlighters = new List<RubberBandHighlighter>();

    protected Geometry _operatorGeometry;

    public void RemoveNodeHighlights()
    {
        foreach (RubberBandHighlighter highlighter in _highlighters)
        {
            ((Quire.Controls.Core.VisualAdornerBase)highlighter).Remove();
        }
    }

    public override void Remove()
    {
        RemoveNodeHighlights();
        base.Remove();
        ShowOperatorHighlight(false);
    }

    protected override void OnCaretColorChanged(Color color)
    {
        _caretBrush = WpfUtils.CreateSolidWpfBrush(color);
    }

    protected override void UpdateCaretBlinking()
    {
        int blinkPeriod = 0;
        if (Blink)
        {
            blinkPeriod = GetCaretBlinkPeriod();
        }

        WpfUtils.Blink(this, blinkPeriod);
    }

    public VisualBinaryOperatorNodeEditor(VisualBinaryOperatorNode editNode, VisualMathRegionNode region, bool isReadonly, bool addornOperator = false)
        : base(editNode, addornOperator ? editNode : editNode.OperatorElement, region)
    {
        BindToSettings(isReadonly);
        EditNode.OperatorElement.Visibility = Visibility.Hidden;
        Blink = true;
    }

    public VisualBinaryOperatorNodeEditor(VisualBinaryOperatorNode editNode, VisualMathRegionNode region)
        : this(editNode, region, isReadonly: false)
    {
    }

    public void SelectOperator(bool selected)
    {
        OperatorSelected = selected;
    }

    public void SetNodeHighlights(params IVisualMathNode[] nodes)
    {
        RemoveNodeHighlights();
        foreach (var visualMathNode in nodes)
        {
            _highlighters.Add(CreateNodeHighlighter((VisualMathNode)visualMathNode, HighlightCornerStyle.Rounded, (VisualMathNode)visualMathNode));
        }
    }

    public void AddNodesHighlight(params IVisualMathNode[] nodes)
    {
        _highlighters.Add(CreateNodeHighlighter(Region.RootNode as VisualMathNode, HighlightCornerStyle.Rounded, nodes));
    }

    public void AddNodesHighlightOnlyCoreElements(List<List<IVisualMathNode>> linesOfnodes)
    {
        _highlighters.Add(CreateNodeHighlighter(Region.RootNode as VisualMathNode, HighlightCornerStyle.Rounded, ConvertToCoreElements(linesOfnodes, singleBlockHighlight: false)));
    }

    public virtual void ShowOperatorHighlight(bool show)
    {
        EditNode.OperatorElement.Visibility = show ? Visibility.Hidden : (EditNode is IVisualBinaryOperatorNodeWithCustomVisibility visualBinaryOperatorNodeWithCustomVisibility ? visualBinaryOperatorNodeWithCustomVisibility.CustomOperatorVisibility : Visibility.Visible);
        _showOperatorHighlight = show;
        InvalidateVisual();
    }

    protected void BindToSettings(bool isReadonly)
    {
        BindToSettings();
        if (isReadonly)
        {
            WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretColorProperty, "ReadOnlyCaretColor");
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (EditNode.OperatorElement is IGeometryProvider geometryProvider)
        {
            _operatorGeometry = geometryProvider.Geometry.Clone();
        }

        return EditNode.DesiredSize;
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        if (_showOperatorHighlight)
        {
            drawingContext.DrawGeometry(_caretBrush, null, _operatorGeometry);
        }
    }

    private bool OperatorSelected
    {
        get => (bool)GetValue(OperatorSelectedProperty);
        set => SetValue(OperatorSelectedProperty, value);
    }

    private static void OnOperatorSelectedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualBinaryOperatorNodeEditor)d).OnOperatorSelectedChanged((bool)e.NewValue);
    }

    protected virtual void OnOperatorSelectedChanged(bool selected)
    {
        EditNode.OperatorElement.Visibility = selected ? Visibility.Hidden : Visibility.Visible;
        foreach (RubberBandHighlighter highlighter in _highlighters)
        {
            highlighter.Visibility = selected ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
