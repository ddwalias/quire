using Quire.EquationEditor.View;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Quire.Core;
using Quire.Mirror;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal partial class VisualLinearUnaryNode
{
    public static readonly DependencyProperty ChildProperty;

    private readonly VisualSymbolNode _operator;

    private readonly bool _isPrefix;

    private static readonly double SymbolEdge;

    static VisualLinearUnaryNode()
    {
        SymbolEdge = 1.0;
        var metadata = new FrameworkPropertyMetadata();
        metadata.DefaultValue = null;
        metadata.AffectsRender = true;
        metadata.AffectsArrange = true;
        metadata.AffectsMeasure = true;
        metadata.PropertyChangedCallback = OperandChanged;
        ChildProperty = DependencyProperty.Register("Child", typeof(VisualMathNode), typeof(VisualLinearUnaryNode), metadata);
    }

    public VisualLinearUnaryNode(VisualSymbolNode operatorSymbol, bool isPrefix)
    {
        _operator = operatorSymbol;
        Children.Add(_operator);
        _isPrefix = isPrefix;
    }

    public override IEnumerable<UIElement> CoreElements
    {
        get
        {
            yield return OperatorElement;
        }
    }

    public override Rect ScreenInkBounds => _operator.ScreenInkBounds;

    public override double EffectiveBaselineY => ((VisualUnaryOperatorNodeForEditor)this).Child.EffectiveBaselineY;

    public override double EffectiveScriptBaselineY => ((VisualUnaryOperatorNodeForEditor)this).Child.EffectiveScriptBaselineY;

    public override double TextBaselineY => ((VisualUnaryOperatorNodeForEditor)this).Child.TextBaselineY;

    public override VisualMathNode OperatorElement => _operator;

    public IVisualMathNode Operator => _operator;

    public override IVisualMathNode this[int index]
    {
        get
        {
            if (index == 0)
            {
                // Mathcad reads the base accessor with callvirt; the cast binds the call to VisualUnaryOperatorNodeForEditor.Child.
                return ((VisualUnaryOperatorNodeForEditor)this).Child;
            }

            return null;
        }

        set
        {
            if (index == 0)
            {
                // Same accessor binding as the getter above.
                ((VisualUnaryOperatorNodeForEditor)this).Child = value as VisualMathNode;
                return;
            }

            base[index] = value;
        }
    }

    public override VisualMathNode Child
    {
        get => (VisualMathNode)GetValue(ChildProperty);
        set => SetValue(ChildProperty, value);
    }

    IVisualMathNode IVisualUnaryOperatorNode.Child
    {
        get => Child;
        set => Child = (VisualMathNode)value;
    }

    public override IVisualMathNode[] NavigatableParts => new IVisualMathNode[1] { OperatorElement };

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        var depth = 0.0;
        var width = 0.0;
        foreach (VisualMathNode child in Children)
        {
            child.Measure(WpfUtils.SizeInfinity);
            width += child.DesiredSize.Width;
            depth = Math.Max(depth, child.DepthBelowBaseline);
        }

        var height = TextBaselineY + depth;
        return new Size(width, height);
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        var child = Child;
        var x = 0.0;
        if (_isPrefix)
        {
            x += ArrangeChild(_operator, x);
            x += ArrangeChild(child, x);
        }
        else
        {
            x += ArrangeChild(child, x);
            x += ArrangeChild(_operator, x);
        }

        var width = x;
        return new Size(width, DesiredSize.Height);
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        // Locals are declared up front so the slots follow the original order (symbol, edges, point, bounds, transform).
        VisualSymbolNode symbolNode = OperatorElement as VisualSymbolNode;
        double leftEdge;
        double rightEdge;
        Point val;
        Rect symbolBounds;
        GeneralTransform generalTransform;
        if (symbolNode != null)
        {
            symbolBounds = symbolNode.SymbolBounds;
            leftEdge = symbolBounds.Left + SymbolEdge;
            symbolBounds = symbolNode.SymbolBounds;
            rightEdge = symbolBounds.Right - SymbolEdge;
        }
        else
        {
            leftEdge = 0.0;
            rightEdge = OperatorElement.ActualWidth;
        }
        val = TransformToDescendant(OperatorElement).Transform(hitPoint);
        if (val.X >= leftEdge && val.X <= rightEdge)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
        }
        if (_isPrefix && val.X <= leftEdge)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Left, Direction.Indeterminate, hitPoint);
        }
        if (!_isPrefix && val.X >= rightEdge)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Right, Direction.Indeterminate, hitPoint);
        }
        generalTransform = TransformToDescendant(Child);
        return Child.GetNodeAtPoint(generalTransform.Transform(hitPoint));
    }
}
