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
        var customVisibility = EditNode is IVisualBinaryOperatorNodeWithCustomVisibility visualBinaryOperatorNodeWithCustomVisibility ? visualBinaryOperatorNodeWithCustomVisibility.CustomOperatorVisibility : Visibility.Visible;
        EditNode.OperatorElement.Visibility = show ? Visibility.Hidden : customVisibility;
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

    [MirrorStub]
    [MirrorBlocked("Depends on the static constructor, which is not yet mirrored (Mathcad uses a dup on the metadata receiver that Roslyn does not emit)")]
    private bool OperatorSelected { get => throw MirrorStub.NotImplemented(); set => throw MirrorStub.NotImplemented(); }

    [MirrorStub]
    [MirrorBlocked("Registered through the static constructor, which is not yet mirrored")]
    private static void OnOperatorSelectedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("Mathcad uses a dup on the highlighter visibility receiver that the ternary emit here does not reproduce")]
    protected virtual void OnOperatorSelectedChanged(bool selected) => throw MirrorStub.NotImplemented();
}
