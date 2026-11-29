using System;
using System.Windows;
using System.Windows.Media;
using Quire.EquationEditor.View;
using System.Collections.Generic;
using Quire.Core;
using Quire.EquationEditor.Tree;

namespace Quire.Controls.Internal;

internal partial class VisualSymbolicEvaluationNode
{
    private static readonly MathNodeDescriptor _symEvalDescriptor = DefaultDescriptorTable.Default["SYMBOLIC_EVALUATION"];

    private readonly VisualMathNode[] _nodeChildren = new VisualMathNode[_symEvalDescriptor.ChildCount];

    private readonly Fence _symEvalSymbol = HorizontalFence.CreateRightwardsArrow();

    private const double KEYWORD_HORIZONTAL_PADDING = 4.0;

    private SymbolicEvaluationLayoutManager _layout;

    private const int _expressionOperandIndex = 0;

    private const int _keywordsOperandIndex = 1;

    private const int _resultOperandIndex = 2;

    public VisualSymbolicEvaluationNode()
    {
        Children.Add(_symEvalSymbol);
    }

    public override bool IsMonoLine
    {
        get => VisualSymbolNode.GetIsMonoLine(SymEvalSymbol);
        set => VisualSymbolNode.SetIsMonoLine(SymEvalSymbol, value);
    }

    public override IVisualMathNode this[int index]
    {
        get => _nodeChildren[index];
        set
        {
            if (index > _symEvalDescriptor.ChildCount)
            {
                throw new InvalidOperationException(string.Format("Index cannot be greater than {0} when adding child nodes to a symbolic evaluation.", _symEvalDescriptor.ChildCount - 1));
            }

            VisualMathNode visualMathNode = (VisualMathNode)value;
            if (index == 1)
            {
                if (visualMathNode is VisualPlaceholderNode)
                {
                    visualMathNode.ShowOperatorOnlyWhenActive = true;
                }
                else
                {
                    visualMathNode.ShowOperatorOnlyWhenActive = false;
                }
            }

            _nodeChildren[index] = visualMathNode;
            Children.Add(visualMathNode);
        }
    }

    private SymbolicEvaluationLayoutManager Layout
    {
        get
        {
            if (_layout == null)
            {
                Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            }

            return _layout;
        }
        set => _layout = value;
    }

    public override IEnumerable<UIElement> CoreElements
    {
        get
        {
            yield return SymEvalSymbol;
            yield return (UIElement)this[1];
        }
    }

    public VisualMathNode[] NodeChildren => _nodeChildren;

    public Fence SymEvalSymbol => _symEvalSymbol;

    public Point SymEvalSymbolTopLeft
    {
        get
        {
            Rect symEvalSymbolRect = Layout.SymEvalSymbolRect;
            return symEvalSymbolRect.TopLeft;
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

            return Layout.TextBaselineOffset;
        }
    }

    public override double EffectiveBaselineY => TextBaselineY;

    public override double EffectiveScriptBaselineY => _nodeChildren[2].EffectiveScriptBaselineY;

    public override IVisualMathNode[] NavigatableParts => new IVisualMathNode[1] { SymEvalSymbol };

    public void SetVisibilityOfOperatorSymbol(Visibility visibility)
    {
        SymEvalSymbol.Visibility = visibility;
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        Layout.FindClosestChild(hitPoint, out var childType, out var childIndex, out var _);
        if (childType == LayoutChildType.Child)
        {
            VisualMathNode visualMathNode = _nodeChildren[childIndex];
            GeneralTransform generalTransform = TransformToDescendant(visualMathNode);
            return visualMathNode.GetNodeAtPoint(generalTransform.Transform(hitPoint));
        }

        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, childIndex, hitPoint);
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        NodeChildren.Each(child =>
        {
            child.Measure(availableSize);
        });
        var keywordsSize = NodeChildren[1].DesiredSize;
        SymEvalSymbol.ContentSize = new Size(keywordsSize.Width + 4.0, keywordsSize.Height);
        SymEvalSymbol.Measure(availableSize);
        var childItems = new LayoutItem[3]
        {
            new LayoutItem(_nodeChildren[0].DesiredSize, _nodeChildren[0].TextBaselineY),
            new LayoutItem(_nodeChildren[1].DesiredSize, _nodeChildren[1].TextBaselineY),
            new LayoutItem(_nodeChildren[2].DesiredSize, _nodeChildren[2].TextBaselineY)
        };
        var operatorPartItems = new LayoutItem[1]
        {
            new LayoutItem(SymEvalSymbol.DesiredSize, _symEvalSymbol.TextBaselineY)
        };
        Layout = new SymbolicEvaluationLayoutManager(childItems, operatorPartItems);
        Layout.Arrange();
        return Layout.DesiredSize;
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        NodeChildren.EachWithIndex((index, child) =>
        {
            child.ArrangeMathNode(Layout.ChildItems[index].Rect);
        });
        SymEvalSymbol.ArrangeMathNode(_layout.SymEvalSymbolRect);
        return DesiredSize;
    }
}
