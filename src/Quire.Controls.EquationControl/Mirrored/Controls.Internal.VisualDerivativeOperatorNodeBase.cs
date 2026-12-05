using Quire.Mirror;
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

    protected VisualDerivativeOperatorNodeBase(MathNodeDescriptor descriptor)
    {
        _derivativeDescriptor = descriptor;
        _derivativeSymbol = new VisualDerivativeSymbolNode(_derivativeDescriptor.OperatorSymbol);
        _nodeChildren = new VisualMathNode[_derivativeDescriptor.ChildCount];
        Children.Add(_derivativeSymbol);
    }

    public override void ModifyChildMathFormat(int childIndex, MathFormatValues childMathFormat)
    {
        if (childIndex == 1)
        {
            childMathFormat.FontSize = VisualMathNode.FontManager.GetScaledFontSize(MathFormat, FontConstants.ScriptFontSizeRatio);
        }
    }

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

    public override IEnumerable<UIElement> CoreElements
    {
        get
        {
            yield return _derivativeSymbol;
            yield return (UIElement)this[0];
            yield return (UIElement)this[1];
        }
    }

    public VisualMathNode[] NodeChildren => _nodeChildren;

    public VisualDerivativeSymbolNode OperatorSymbol => _derivativeSymbol;

    public Point OperatorSymbolTopLeft
    {
        get
        {
            var operatorSymbolRect = _layout.OperatorSymbolRect;
            return operatorSymbolRect.TopLeft;
        }
    }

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

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked: with num, childItems, operatorPartItems, nodeChildren, i and desiredSize declared up front, the slots match Mathcad and only the 'width' sum differs. Mathcad keeps width + desiredSize.Width on the evaluation stack across the store of desiredSize, so it has no num2 local; the C# statement form needs num2 (stloc.s 6; ldloc.s 6), and the expression form that keeps it on the stack uses dup and a temporary")]
    protected override Size MeasureStaticLayout(Size availableSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        _nodeChildren[0].ArrangeMathNode(_layout.VariableOperandRect);
        _nodeChildren[1].ArrangeMathNode(_layout.OrderOperandRect);
        _nodeChildren[2].ArrangeMathNode(_layout.ExpressionOperandRect);
        OperatorSymbol.ArrangeMathNode(_layout.OperatorSymbolRect);
        return DesiredSize;
    }

    public override VisualMathNode Child
    {
        get => _nodeChildren[2];
        set => this[2] = value;
    }

    public override VisualMathNode OperatorElement => OperatorSymbol;

    public IVisualMathNode Operator => OperatorSymbol;

    IVisualMathNode IVisualUnaryOperatorNode.Child
    {
        get => Child;
        set => Child = (VisualMathNode)value;
    }

    public override IVisualMathNode[] NavigatableParts => new IVisualMathNode[] { ((VisualUnaryOperatorNodeForEditor)this).OperatorElement };
}
