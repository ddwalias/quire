using System.Windows;
using Quire.EquationEditor.View;
using System;
using System.Collections.Generic;
using System.Windows.Media;
using Quire.Core;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal partial class VisualMultiLineWrappingBinaryOperatorNode
{
    private double _firstNodeArrangeVoffset;
    private double _secondNodeArrangeVoffset;
    private double _firstNodeArrangeHoffset;
    private double _secondNodeArrangeHOffset;
    private readonly VisualWrappingSign _wrappingSign;
    private Rect _wrappingSignHitRectangle = Rect.Empty;
    private Point _firstOperandTopLeft;
    private Point _secondOperandTopLeft;
    private Point _operatorTopLeft;
    private Point _wrappingSignTopLeft;

    public override bool IsMultiline => true;

    public VisualWrappingSign WrappingSign => _wrappingSign;

    protected override bool HasFirstOperandAbove => true;

    protected override bool HasFirstOperandAtLeft => false;

    private Rect ComputeOperatorRectangle()
    {
        Point val = new Point(_operatorTopLeft.X, _firstNodeArrangeVoffset + FirstMathNode.DesiredSize.Height);
        Point bottomRight = new Point(_operatorTopLeft.X + _operator.DesiredSize.Width, _secondOperandTopLeft.Y + SecondVariantLineNode.TopLineHeight);
        return new Rect(val, bottomRight);
    }

    public VisualMultiLineWrappingBinaryOperatorNode(VisualSymbolNode opSymbol)
        : base(opSymbol)
    {
        _wrappingSign = new VisualWrappingSign();
        Children.Add(_wrappingSign);
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        _topLineBaseline = 0.0;
        _effectiveBaseline = 0.0;
        _effectiveScriptBaseline = 0.0;
        _wrappingSignHitRectangle = Rect.Empty;
        InsureZeroOffsetsIfNeeded();
        var isRootCall = MeasureCallFromRoot == 0;
        if (isRootCall)
        {
            SetMeasureCallFromRoot(MeasureCallFromRoot + 1);
        }

        var isZeroOffset = InTopLineVOffset == 0.0 && InBottomLineVOffset == 0.0 && InHOffset == 0.0;
        if (isZeroOffset)
        {
            ClearZeroCache();
        }

        DebugTools.DevAssert(FirstVariantLineNode.MeasureCallFromRoot == 0 && SecondVariantLineNode.MeasureCallFromRoot == 0, null);
        SetMeasureCallFromRootOnChildren(MeasureCallFromRoot);
        _operator.MeasureMathNode(availableSize);
        WrappingSign.MeasureMathNode(availableSize);
        if (FirstVariantLineNode.IsMultiline)
        {
            FirstVariantLineNode.InTopLineVOffset = InTopLineVOffset;
            FirstVariantLineNode.InHOffset = InHOffset;
        }
        else
        {
            _firstNodeArrangeVoffset = InTopLineVOffset;
            _firstNodeArrangeHoffset = InHOffset;
        }

        if (SecondVariantLineNode.IsMultiline)
        {
            SecondVariantLineNode.InBottomLineVOffset = InBottomLineVOffset;
            IVisualVariantLineBinaryOperatorValues secondVariantLineNode = SecondVariantLineNode;
            secondVariantLineNode.InHOffset = _operator.DesiredSize.Width;
        }
        else
        {
            _secondNodeArrangeVoffset = InBottomLineVOffset;
            _secondNodeArrangeHOffset = _operator.DesiredSize.Width;
        }

        _secondNodeArrangeVoffset += VisualMatrixContents.GeneralRowSpacing;
        FirstMathNode.MeasureMathNode(availableSize);
        SecondMathNode.MeasureMathNode(availableSize);
        SetMeasureCallFromRootOnChildren(0);
        if (isRootCall)
        {
            SetMeasureCallFromRoot(0);
        }

        ComputeCurrentValues(isZeroOffset);
        DebugTools.DevAssert(FirstMathNode.IsMeasureValid && SecondMathNode.IsMeasureValid, null);
        return new Size(_width, _height);
    }

    protected void ComputeCurrentValues(bool recreateZeroCache)
    {
        if (FirstVariantLineNode.IsMultiline)
        {
            _tlhCurrent = FirstVariantLineNode.TopLineHeight;
            _topLineBaseline = FirstVariantLineNode.TopLineBaseLine;
            _tlwCurrent = FirstVariantLineNode.TopLineWidth;
        }
        else
        {
            _tlhCurrent = FirstMathNode.DesiredSize.Height + InTopLineVOffset;
            _topLineBaseline = FirstMathNode.TextBaselineY;
            _tlwCurrent = FirstMathNode.DesiredSize.Width + InHOffset;
            _tlwCurrent += WrappingSign.DesiredSize.Width;
        }

        if (SecondVariantLineNode.IsMultiline)
        {
            _blhCurrent = SecondVariantLineNode.BottomLineHeight;
            _blblCurrent = SecondVariantLineNode.BottomLineBaseLine;
            _blwCurrent = SecondVariantLineNode.BottomLineWidth;
        }
        else
        {
            _blhCurrent = SecondMathNode.DesiredSize.Height + InBottomLineVOffset;
            _blblCurrent = SecondMathNode.TextBaselineY + InBottomLineVOffset;
            _blwCurrent = SecondMathNode.DesiredSize.Width + _operator.DesiredSize.Width;
        }

        var signRight = 0.0;
        signRight = _firstNodeArrangeHoffset + FirstVariantLineNode.BottomLineWidth + WrappingSign.DesiredSize.Width;
        _width = Math.Max(0.0, Math.Max(Math.Max(FirstMathNode.DesiredSize.Width + _firstNodeArrangeHoffset, signRight), SecondMathNode.DesiredSize.Width + _secondNodeArrangeHOffset));
        _effectiveScriptBaseline = FirstMathNode.EffectiveScriptBaselineY;
        _effectiveBaseline = _firstNodeArrangeVoffset + FirstMathNode.DesiredSize.Height + _secondNodeArrangeVoffset + SecondMathNode.EffectiveBaselineY;
        _height = _firstNodeArrangeVoffset + FirstMathNode.DesiredSize.Height + _secondNodeArrangeVoffset + SecondMathNode.DesiredSize.Height;
        if (recreateZeroCache)
        {
            CacheZeroValues();
        }
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        _firstOperandTopLeft = new Point(_firstNodeArrangeHoffset, 0.0);
        FirstMathNode.ArrangeMathNode(new Rect(_firstOperandTopLeft, FirstMathNode.DesiredSize));
        _wrappingSignTopLeft = new Point(_firstOperandTopLeft.X + FirstVariantLineNode.BottomLineWidth, FirstVariantLineNode.TotalLinesHeightAboveBottom + FirstVariantLineNode.BottomLineBaseLine - WrappingSign.TextBaselineY + WrappingSign.YOffset);
        WrappingSign.ArrangeMathNode(new Rect(_wrappingSignTopLeft, WrappingSign.DesiredSize));
        _wrappingSignHitRectangle = ComputeWrappingSignRectangle();
        var secondBaseline = _firstNodeArrangeVoffset + FirstMathNode.DesiredSize.Height + _secondNodeArrangeVoffset + SecondVariantLineNode.TopLineBaseLine;
        _operatorTopLeft = new Point(0.0, secondBaseline - _operator.TextBaselineY);
        _operator.ArrangeMathNode(new Rect(_operatorTopLeft, _operator.DesiredSize));
        _secondOperandTopLeft = new Point(_secondNodeArrangeHOffset, secondBaseline - SecondMathNode.TextBaselineY);
        SecondMathNode.ArrangeMathNode(new Rect(_secondOperandTopLeft, SecondMathNode.DesiredSize));
        _operatorExtendedRectangle = ComputeOperatorRectangle();
        return DesiredSize;
    }

    private Rect ComputeWrappingSignRectangle()
    {
        var top = _firstNodeArrangeVoffset + FirstMathNode.DesiredSize.Height - FirstVariantLineNode.BottomLineHeight;
        var bottom = _firstNodeArrangeVoffset + FirstMathNode.DesiredSize.Height;
        var left = _wrappingSignTopLeft.X;
        var right = _wrappingSignTopLeft.X + WrappingSign.DesiredSize.Width;
        return new Rect(new Point(left, top), new Point(right, bottom));
    }

    protected override VisualMathNode GetVisualMathNodeAtPoint(Point hitPoint)
    {
        if (_wrappingSignHitRectangle.IsEmpty || !(hitPoint.Y < _wrappingSignHitRectangle.Bottom) || !(_wrappingSignHitRectangle.Left < hitPoint.X) || ((!FirstVariantLineNode.IsMultiline || !(_wrappingSignHitRectangle.Top < hitPoint.Y)) && FirstVariantLineNode.IsMultiline))
        {
            return base.GetVisualMathNodeAtPoint(hitPoint);
        }

        return this;
    }

    protected override Geometry GetFirstChildRectangle()
    {
        var rect = new Rect(FirstMathNode.DesiredSize);
        rect.Offset(_firstOperandTopLeft.X, _firstOperandTopLeft.Y);
        var excluded = !FirstVariantLineNode.IsMultiline ? default(Rect) : new Rect(0.0, 0.0, InHOffset, FirstVariantLineNode.TopLineHeight);
        return new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(rect), new RectangleGeometry(excluded));
    }

    protected override Geometry GetSecondChildRectangle()
    {
        IList<Rect> rectsToExclude = null;
        if (SecondVariantLineNode.IsMultiline)
        {
            var operatorRect = new Rect(0.0, 0.0, _operator.DesiredSize.Width, SecondVariantLineNode.TopLineHeight);
            var bottomRect = new Rect(SecondVariantLineNode.BottomLineWidth, SecondVariantLineNode.TotalLinesHeightAboveBottom, DesiredSize.Width - SecondVariantLineNode.BottomLineWidth, SecondVariantLineNode.BottomLineHeight);
            rectsToExclude = new Rect[2] { bottomRect, operatorRect };
        }

        return GetOffsetAndExcludeRectangles(_secondOperandTopLeft, new Rect(SecondMathNode.DesiredSize), rectsToExclude);
    }

    public override IEnumerable<UIElement> CoreElementsTopLine
    {
        get
        {
            yield return WrappingSign;
        }
    }
}
