using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Core;
using Quire.EquationEditor.View;

namespace Quire.Controls.Internal;

internal partial class VisualSubscriptOperatorNode
{
    private double _stapleTop;
    private double _secondOperandTop;
    private double _effectiveBaseline;
    private const double PAD = 1d;

    public override double TextBaselineY => FirstMathNode.TextBaselineY;

    public override IEnumerable<UIElement> CoreElements
    {
        get
        {
            yield return OperatorElement;
            yield return (UIElement)SecondOperand;
        }
    }

    public override double EffectiveBaselineY => _effectiveBaseline;

    public override double EffectiveScriptBaselineY => FirstMathNode.EffectiveScriptBaselineY;

    public VisualSubscriptOperatorNode()
        : base(new VisualSymbolNode('⊏'))
    {
        SetOperatorSymbolFontSize(MathFormat);
    }

    public override void ModifyChildMathFormat(int childIndex, MathFormatValues childMathFormat)
    {
        if (childIndex == 1)
        {
            childMathFormat.FontSize = FontManager.GetScaledFontSize(MathFormat, FontConstants.ScriptFontSizeRatio);
        }
    }

    protected override void OnSecondOperandChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnSecondOperandChanged(e);
        double scaledFontSize = FontManager.GetScaledFontSize(MathFormat, FontConstants.ScriptFontSizeRatio);
        DebugTools.DevAssert(SecondMathNode.MathFormat.FontSize == scaledFontSize, null);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var firstMathNode = FirstMathNode;
        var secondMathNode = SecondMathNode;
        firstMathNode.Measure(availableSize);
        _operator.Measure(availableSize);
        secondMathNode.Measure(availableSize);
        _stapleTop = firstMathNode.DesiredSize.Height;
        _secondOperandTop = firstMathNode.EffectiveBaselineY;
        var width = firstMathNode.DesiredSize.Width + secondMathNode.DesiredSize.Width;
        var height = Math.Max(_secondOperandTop + secondMathNode.DesiredSize.Height, _stapleTop + _operator.DesiredSize.Height);
        _effectiveBaseline = _secondOperandTop + secondMathNode.EffectiveBaselineY;
        FireMeasureOverideCompleted();
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var firstMathNode = FirstMathNode;
        var secondMathNode = SecondMathNode;
        firstMathNode.Arrange(new Rect(firstMathNode.DesiredSize));
        var operatorX = firstMathNode.DesiredSize.Width - _operator.DesiredSize.Width;
        _operator.Arrange(new Rect(new Point(operatorX, _stapleTop), _operator.DesiredSize));
        var secondX = firstMathNode.DesiredSize.Width;
        var secondOrigin = new Point(secondX, _secondOperandTop);
        secondMathNode.Arrange(new Rect(secondOrigin, secondMathNode.DesiredSize));
        return DesiredSize;
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        var visualSymbolNode = OperatorElement as VisualSymbolNode;
        Rect symbolBounds;
        if (visualSymbolNode != null)
        {
            symbolBounds = visualSymbolNode.SymbolBounds;
        }
        else
        {
            symbolBounds = new Rect(new Size(OperatorElement.Width, OperatorElement.Height));
        }

        var operatorPoint = TransformToDescendant(OperatorElement).Transform(hitPoint);
        if (symbolBounds.Contains(operatorPoint))
        {
            return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
        }

        if (hitPoint.X > ActualWidth && operatorPoint.Y < symbolBounds.Top)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Right, Direction.Indeterminate, hitPoint);
        }

        if (operatorPoint.X < symbolBounds.Left || operatorPoint.Y < symbolBounds.Top)
        {
            var firstTransform = TransformToDescendant(FirstMathNode);
            return FirstMathNode.GetNodeAtPoint(firstTransform.Transform(hitPoint));
        }

        if (operatorPoint.X > symbolBounds.Right)
        {
            var secondTransform = TransformToDescendant(SecondMathNode);
            return SecondMathNode.GetNodeAtPoint(secondTransform.Transform(hitPoint));
        }

        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }

    public override void HandleMathFormatChanged(DependencyPropertyChangedEventArgs e)
    {
        base.HandleMathFormatChanged(e);
        SetOperatorSymbolFontSize(MathFormat);
    }

    private void SetOperatorSymbolFontSize(IMathFormat mathFormat)
    {
        _operator.MathFormat.FontSize = FontManager.GetScaledFontSize(mathFormat, FontConstants.ScriptFontSizeRatio);
    }
}
