using System;
using System.Windows;
using Quire.Controls.Core;
using Quire.Wpf;
using Quire.EquationEditor.View;
using System.Collections.Generic;
using System.Windows.Media;

namespace Quire.Controls.Internal;

internal partial class VisualLinearBinaryOperatorNode
{
    private double _effectiveBaseline;

    private double _effectiveScriptBaseline;

    private double _currentSeparation;

    protected readonly VisualSymbolNode _operator;
    protected double _topLineBaseline;

    public override bool IsMonoLine
    {
        get => VisualSymbolNode.GetIsMonoLine(OperatorElement);
        set => VisualSymbolNode.SetIsMonoLine(OperatorElement, value);
    }

    public override IVisualMathNode Operator => _operator;

    public override IEnumerable<UIElement> CoreElements
    {
        get
        {
            yield return OperatorElement;
        }
    }

    public override VisualMathNode OperatorElement => _operator;

    public override Rect ScreenInkBounds => _operator.ScreenInkBounds;

    public VisualLinearBinaryOperatorNode()
        : this(null)
    {
    }

    public VisualLinearBinaryOperatorNode(VisualSymbolNode opSymbol)
    {
        _topLineBaseline = 0.0;
        _operator = opSymbol;
        Children.Add(_operator);
    }

    public override double EffectiveBaselineY => _effectiveBaseline;

    public override double EffectiveScriptBaselineY => _effectiveScriptBaseline;

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        double separation = 0.0;
        separation += ArrangeChild(FirstMathNode, separation);
        _currentSeparation = separation;
        separation += ArrangeChild(_operator, separation);
        _currentSeparation = separation - _currentSeparation;
        ArrangeChild(SecondMathNode, separation);
        return DesiredSize;
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        _topLineBaseline = 0.0;
        _effectiveBaseline = 0.0;
        _effectiveScriptBaseline = 0.0;
        double maxDepth = 0.0;
        double totalWidth = 0.0;
        foreach (VisualMathNode child in Children)
        {
            child.MeasureMathNode(WpfUtils.SizeInfinity);
            if (child == OperatorElement)
            {
                totalWidth += child.DesiredSize.Width;
            }
            else
            {
                totalWidth += child.DesiredSize.Width;
                _topLineBaseline = Math.Max(_topLineBaseline, child.TextBaselineY);
                _effectiveBaseline = Math.Max(_effectiveBaseline, child.EffectiveBaselineY);
                _effectiveScriptBaseline = Math.Min(_effectiveScriptBaseline, child.EffectiveScriptBaselineY);
                maxDepth = Math.Max(maxDepth, child.DepthBelowBaseline);
            }
        }

        double height = _topLineBaseline + maxDepth;
        return new Size(totalWidth, height);
    }

    public override double TextBaselineY => _topLineBaseline;

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        var visualSymbolNode = OperatorElement as VisualSymbolNode;
        double left;
        double right;
        if (visualSymbolNode != null)
        {
            left = visualSymbolNode.SymbolBounds.Left;
            right = visualSymbolNode.SymbolBounds.Right;
        }
        else
        {
            left = 0.0;
            right = OperatorElement.ActualWidth;
        }

        var point = TransformToDescendant(OperatorElement).Transform(hitPoint);
        if (point.X >= left && point.X < right)
        {
            // Mathcad tests the pattern first and returns from the else branch after the visibility check.
            if (DataContext is IEquationControl { IsScriptableControl: not false })
            {
                if (visualSymbolNode.Visibility == Visibility.Visible)
                {
                    return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
                }
            }
            else
            {
                return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
            }
        }

        if (FirstMathNode.Visibility == Visibility.Visible && point.X < right)
        {
            if (FirstMathNode.HideSubTreeFromClicks)
            {
                return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
            }

            var firstTransform = TransformToDescendant(FirstMathNode);
            return FirstMathNode.GetNodeAtPoint(firstTransform.Transform(hitPoint));
        }

        if (SecondMathNode.HideSubTreeFromClicks)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
        }
        else
        {
            // Mathcad scopes the second transform inside a block, which fixes the local numbering.
            var secondTransform = TransformToDescendant(SecondMathNode);
            return SecondMathNode.GetNodeAtPoint(secondTransform.Transform(hitPoint));
        }
    }
}
