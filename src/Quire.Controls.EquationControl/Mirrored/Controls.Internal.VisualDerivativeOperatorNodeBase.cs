using System;
using System.Windows;
using Quire.EquationEditor.View;
using System.Collections.Generic;
using System.Windows.Media;
using Quire.Core;
using Quire.EquationEditor.Tree;
using Quire.Controls.Core;

namespace Quire.Controls.Internal;

internal partial class VisualDerivativeOperatorNodeBase
{
    protected readonly MathNodeDescriptor _derivativeDescriptor;

    private readonly VisualMathNode[] _nodeChildren;

    private readonly VisualDerivativeSymbolNode _derivativeSymbol;

    private DerivativeLayoutManager _layout;

    private const int _variableOperandIndex = 0;

    private const int _orderOperandIndex = 1;

    private const int _expressionOperandIndex = 2;

    public VisualMathNode[] NodeChildren => _nodeChildren;

    public VisualDerivativeSymbolNode OperatorSymbol => _derivativeSymbol;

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

    public override double EffectiveBaselineY => Math.Max(((VisualMathNode)_derivativeSymbol).EffectiveBaselineY, _nodeChildren[2].EffectiveBaselineY);

    public override double EffectiveScriptBaselineY => Math.Min(((VisualMathNode)_derivativeSymbol).EffectiveScriptBaselineY, _nodeChildren[2].EffectiveScriptBaselineY);

    public override VisualMathNode OperatorElement => OperatorSymbol;

    public IVisualMathNode Operator => OperatorSymbol;

    public override IVisualMathNode[] NavigatableParts => new IVisualMathNode[] { ((VisualUnaryOperatorNodeForEditor)this).OperatorElement };

    public override IVisualMathNode this[int index]
    {
        get => _nodeChildren[index];
        set
        {
            if (index > 2)
            {
                throw new InvalidOperationException(string.Format("Index cannot be greater than {0} when adding childnodes to a derivative operator.", _derivativeDescriptor.ChildCount));
            }

            var visualMathNode = value as VisualMathNode;
            _nodeChildren[index] = visualMathNode;
            if (visualMathNode != null && index == 1)
            {
                var scaledFontSize = FontManager.GetScaledFontSize(MathFormat, FontConstants.ScriptFontSizeRatio);
                DebugTools.DevAssert(visualMathNode.MathFormat.FontSize == scaledFontSize, null);
            }

            var navigablePartCount = _derivativeDescriptor.NavigablePartCount;
            if (Children.Count > index + navigablePartCount)
            {
                Children[index + navigablePartCount] = visualMathNode;
            }
            else
            {
                Children.Add(visualMathNode);
            }

            if (index == 1)
            {
                CopyOrderOperandToOrderSymbol();
                UpdateOrderOperandInactiveVisibility();
            }
        }
    }

    public override IEnumerable<UIElement> CoreElements
    {
        get
        {
            yield return _derivativeSymbol;
            yield return (UIElement)this[0];
            yield return (UIElement)this[1];
        }
    }

    public Point OperatorSymbolTopLeft
    {
        get
        {
            var operatorSymbolRect = _layout.OperatorSymbolRect;
            return operatorSymbolRect.TopLeft;
        }
    }

    public override VisualMathNode Child
    {
        get => _nodeChildren[2];
        set => this[2] = value;
    }

    IVisualMathNode IVisualUnaryOperatorNode.Child
    {
        get => Child;
        set => Child = (VisualMathNode)value;
    }

    protected VisualDerivativeOperatorNodeBase(MathNodeDescriptor descriptor)
    {
        _derivativeDescriptor = descriptor;
        _derivativeSymbol = new VisualDerivativeSymbolNode(_derivativeDescriptor.OperatorSymbol);
        _nodeChildren = new VisualMathNode[_derivativeDescriptor.ChildCount];
        Children.Add(_derivativeSymbol);
    }

    private void CopyOrderOperandToOrderSymbol()
    {
        if (this[1] is VisualMathNode orderOperand)
        {
            _derivativeSymbol.CopyToOrderSymbol(orderOperand);
        }
    }

    private void UpdateOrderOperandInactiveVisibility()
    {
        if (this[1] is VisualPlaceholderNode visualPlaceholderNode)
        {
            visualPlaceholderNode.ShowOperatorOnlyWhenActive = true;
            _derivativeSymbol.SetOrderSymbolShowOperatorOnlyWhenActive(show: true);
        }
    }

    public void SetVisibilityOfOperatorSymbol(Visibility visibility)
    {
        OperatorSymbol.Visibility = visibility;
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        _layout.FindClosestChild(hitPoint, out var childType, out var childIndex, out var childSideHit);
        if (childType == LayoutChildType.Child)
        {
            var visualMathNode = _nodeChildren[childIndex];
            var transform = TransformToDescendant(visualMathNode);
            return visualMathNode.GetNodeAtPoint(transform.Transform(hitPoint));
        }

        return new VisualMathNodeHitTestResult(this, childSideHit, Direction.Indeterminate, hitPoint);
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        var nodeChildren = _nodeChildren;
        for (var i = 0; i < nodeChildren.Length; i++)
        {
            nodeChildren[i].MeasureMathNode(availableSize);
        }

        var symbolOffset = _nodeChildren[1].EffectiveBaselineY - _nodeChildren[0].EffectiveScriptBaselineY;
        OperatorSymbol.DerivativeSymbolVerticalOffset = symbolOffset;
        var operatorSymbol = OperatorSymbol;
        var width = _nodeChildren[0].DesiredSize.Width + _nodeChildren[1].DesiredSize.Width;
        operatorSymbol.BaseOperandsSize = new Size(width, _nodeChildren[0].DesiredSize.Height + symbolOffset);
        OperatorSymbol.MeasureMathNode(availableSize);
        var childItems = new LayoutItem[3]
        {
            new LayoutItem(_nodeChildren[0].DesiredSize),
            new LayoutItem(_nodeChildren[1].DesiredSize),
            new LayoutItem(_nodeChildren[2].DesiredSize, _nodeChildren[2].TextBaselineY)
        };
        var operatorPartItems = new LayoutItem[1]
        {
            new LayoutItem(OperatorSymbol.DesiredSize, OperatorSymbol.TextBaselineY)
        };
        _layout = new DerivativeLayoutManager(childItems, operatorPartItems, _derivativeDescriptor)
        {
            DerivativeSymbolVerticalOffset = symbolOffset,
            BaseOperandsOffset = OperatorSymbol.BaseOperandsOffset
        };
        _layout.Arrange();
        return _layout.DesiredSize;
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        _nodeChildren[0].ArrangeMathNode(_layout.VariableOperandRect);
        _nodeChildren[1].ArrangeMathNode(_layout.OrderOperandRect);
        _nodeChildren[2].ArrangeMathNode(_layout.ExpressionOperandRect);
        OperatorSymbol.ArrangeMathNode(_layout.OperatorSymbolRect);
        return DesiredSize;
    }
}
