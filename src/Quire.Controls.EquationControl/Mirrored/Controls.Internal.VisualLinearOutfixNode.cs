using System;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor.View;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal partial class VisualLinearOutfixNode
{
    protected VisualMathNode _child;

    protected Fence _leftFence;

    protected Fence _rightFence;

    private readonly DelegateFunction0<Fence> _leftFenceFactory;

    private readonly DelegateFunction0<Fence> _rightFenceFactory;

    private double _opacity = 1.0;

    private double _x;

    private double _y;

    private bool _horizontal = true;

    private static readonly double SymbolEdge = 1.0;

    public override double TextBaselineY => _child.TextBaselineY + _y;

    public override double EffectiveBaselineY => _child.EffectiveBaselineY + _y;

    public override double EffectiveScriptBaselineY => ExtendedFont.SafeComputeInkBoundingBox(Font.n_Run).Height;

    public override IVisualMathNode LeftFence => _leftFence;

    public override IVisualMathNode RightFence => _rightFence;

    public IVisualMathNode Child
    {
        get => _child;
        set
        {
            Children.Clear();
            _child = (VisualMathNode)value;
            Children.Add(_leftFence);
            Children.Add(_child);
            Children.Add(_rightFence);
        }
    }

    public override IVisualMathNode this[int index]
    {
        get
        {
            if (index == 0)
            {
                return Child;
            }

            return null;
        }

        set
        {
            if (index == 0)
            {
                Child = value;
                return;
            }

            base[index] = value;
        }
    }

    public override VisualMathNode[] NodeChildren
    {
        get
        {
            if (!(Children[1] is VisualMathNode visualMathNode))
            {
                return new VisualMathNode[0];
            }

            return new VisualMathNode[1] { visualMathNode };
        }
    }

    public override Size DesiredSizeWithoutFences => ((UIElement)Child).DesiredSize;

    public override bool Horizontal => _horizontal;

    public static VisualLinearOutfixNode CreateParens()
    {
        return new VisualLinearOutfixNode(VerticalFence.CreateLeftParen, VerticalFence.CreateRightParen);
    }

    public static VisualLinearOutfixNode CreateAbsoluteValue()
    {
        return new VisualLinearOutfixNode(VerticalFence.CreateVerticalLine, VerticalFence.CreateVerticalLine);
    }

    public static VisualLinearOutfixNode CreateDeterminate()
    {
        return new VisualLinearOutfixNode(VerticalFence.CreateDoubleVerticalLine, VerticalFence.CreateDoubleVerticalLine);
    }

    public VisualLinearOutfixNode()
        : this(VerticalFence.CreateLeftParen, VerticalFence.CreateRightParen)
    {
    }

    public VisualLinearOutfixNode(DelegateFunction0<Fence> leftFenceFactory, DelegateFunction0<Fence> rightFenceFactory)
        : this(horizontal: true, leftFenceFactory, rightFenceFactory)
    {
    }

    public VisualLinearOutfixNode(bool horizontal, DelegateFunction0<Fence> leftFenceFactory, DelegateFunction0<Fence> rightFenceFactory)
    {
        _horizontal = horizontal;
        _leftFenceFactory = leftFenceFactory;
        _rightFenceFactory = rightFenceFactory;
        CreateFences();
    }

    public override void SetParensVisibility(Visibility visibility)
    {
        _leftFence.Visibility = visibility;
        _rightFence.Visibility = visibility;
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        var frameworkElement = (FrameworkElement)Child;
        frameworkElement.Measure(availableSize);
        var desiredSize = frameworkElement.DesiredSize;
        _leftFence.ContentSize = desiredSize;
        _leftFence.Measure(WpfUtils.SizeInfinity);
        _rightFence.ContentSize = desiredSize;
        _rightFence.Measure(WpfUtils.SizeInfinity);
        var result = desiredSize;
        if (Horizontal)
        {
            result.Height = Math.Max(desiredSize.Height, Math.Max(_leftFence.DesiredSize.Height, _rightFence.DesiredSize.Height));
            result.Width += _leftFence.DesiredSize.Width + _rightFence.DesiredSize.Width;
            _x = _leftFence.DesiredSize.Width + _rightFence.DesiredSize.Width;
            _y = result.Height / 2.0 - desiredSize.Height / 2.0;
        }
        else
        {
            result.Width = Math.Max(desiredSize.Width, Math.Max(_leftFence.DesiredSize.Width, _rightFence.DesiredSize.Width));
            result.Height += _leftFence.DesiredSize.Height + _rightFence.DesiredSize.Height;
            _x = result.Width / 2.0 - desiredSize.Width / 2.0;
            _y = _leftFence.DesiredSize.Height + _rightFence.DesiredSize.Height;
        }

        return result;
    }

    private void CreateFences()
    {
        if (_leftFence != null)
        {
            Children.Remove(_leftFence);
        }

        if (_rightFence != null)
        {
            Children.Remove(_rightFence);
        }

        _leftFence = CreateLeftFence();
        _leftFence.Opacity = _opacity;
        _rightFence = CreateRightFence();
        _rightFence.Opacity = _opacity;
        Children.Add(_leftFence);
        Children.Add(_rightFence);
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        if (Horizontal)
        {
            var x = 0.0;
            _leftFence.Arrange(new Rect(new Point(x, (DesiredSize.Height - _leftFence.DesiredSize.Height) / 2.0), _leftFence.DesiredSize));
            x += _leftFence.DesiredSize.Width;
            if (Child != null)
            {
                var frameworkElement = (FrameworkElement)Child;
                frameworkElement.Arrange(new Rect(new Point(x, _y), frameworkElement.DesiredSize));
                x += frameworkElement.DesiredSize.Width;
            }

            _rightFence.Arrange(new Rect(new Point(x, (DesiredSize.Height - _rightFence.DesiredSize.Height) / 2.0), _rightFence.DesiredSize));
            return DesiredSize;
        }
        else
        {
            // Mathcad numbers the vertical locals after the horizontal ones.
            var y = 0.0;
            _rightFence.Arrange(new Rect(new Point((DesiredSize.Width - _rightFence.DesiredSize.Width) / 2.0, y), _rightFence.DesiredSize));
            y += _rightFence.DesiredSize.Height;
            if (Child != null)
            {
                var frameworkElement2 = (FrameworkElement)Child;
                frameworkElement2.Arrange(new Rect(new Point(_x, y), frameworkElement2.DesiredSize));
                y += frameworkElement2.DesiredSize.Height;
            }

            _leftFence.Arrange(new Rect(new Point((DesiredSize.Width - _rightFence.DesiredSize.Width) / 2.0, y), _leftFence.DesiredSize));
            return DesiredSize;
        }
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        if (!HideFromClicks)
        {
            var leftPoint = TransformToDescendant((Visual)LeftFence).Transform(hitPoint);
            var leftEdge = SymbolEdge;
            var leftInner = _leftFence.ActualWidth - SymbolEdge;
            var rightEdge = SymbolEdge;
            var rightInner = _rightFence.ActualWidth - SymbolEdge;
            if (leftPoint.X < leftEdge)
            {
                return new VisualMathNodeHitTestResult(this, Direction.Left, Direction.Indeterminate, hitPoint);
            }

            if (leftPoint.X < leftInner)
            {
                return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Left, hitPoint);
            }

            var rightPoint = TransformToDescendant((Visual)RightFence).Transform(hitPoint);
            if (rightPoint.X > rightInner)
            {
                return new VisualMathNodeHitTestResult(this, Direction.Right, Direction.Indeterminate, hitPoint);
            }

            if (rightPoint.X > rightEdge)
            {
                return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Right, hitPoint);
            }
        }

        var transform = TransformToDescendant(_child);
        return _child.GetNodeAtPoint(transform.Transform(hitPoint));
    }

    private Fence CreateLeftFence()
    {
        return _leftFenceFactory();
    }

    private Fence CreateRightFence()
    {
        return _rightFenceFactory();
    }
}
