using System;
using System.Windows;
using System.Windows.Media;
using Quire.EquationEditor.View;
using System.Collections.Generic;
using Quire.Core;
using Quire.Mirror;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal partial class VisualMultiLineAligningBinaryOperatorNode
{
    private bool? _isMultiline;

    private double _secondArgumentVOffsetForArrange;
    private double _firstArgumentVOffsetForArrange;
    private double _secondArgumentHOffsetForArrange;
    private double _selfHoffsetForArrange;
    private Point _operatorTopLeft;

    private double CurrentBaseLine => Math.Max(FirstVariantLineNode.BottomLineBaseLine, SecondVariantLineNode.TopLineBaseLine);

    private double FirstNodeAndOperandWidth
    {
        get
        {
            double bottomLineWidth = FirstVariantLineNode.BottomLineWidth;
            Size desiredSize = _operator.DesiredSize;
            return bottomLineWidth + desiredSize.Width;
        }
    }

    protected override bool HasFirstOperandAtLeft => true;

    protected override bool HasFirstOperandAbove => FirstVariantLineNode.IsMultiline;

    public VisualMultiLineAligningBinaryOperatorNode(VisualSymbolNode opSymbol)
        : base(opSymbol)
    {
    }

    private double ComputeTopLineBaseLine()
    {
        if (!FirstVariantLineNode.IsMultiline)
        {
            if (!SecondVariantLineNode.IsMultiline)
            {
                return Math.Max(FirstMathNode.TextBaselineY, SecondMathNode.TextBaselineY);
            }

            return Math.Max(FirstMathNode.TextBaselineY, SecondVariantLineNode.TopLineBaseLine);
        }

        return FirstVariantLineNode.TopLineBaseLine;
    }

    public override bool IsMultiline
    {
        get
        {
            var isMultiline = _isMultiline;
            if (!isMultiline.HasValue)
            {
                return (_isMultiline = FirstVariantLineNode.IsMultiline || SecondVariantLineNode.IsMultiline).Value;
            }

            return isMultiline == true;
        }
    }

    protected void ComputeCurrentValues(bool recreateZeroCache)
    {
        _tlwCurrent = FirstVariantLineNode.IsMultiline
            ? FirstVariantLineNode.TopLineWidth
            : SecondVariantLineNode.IsMultiline
                ? SecondVariantLineNode.TopLineWidth
                : FirstMathNode.DesiredSize.Width + _operator.DesiredSize.Width + SecondMathNode.DesiredSize.Width;
        _blblCurrent = SecondVariantLineNode.IsMultiline ? SecondVariantLineNode.BottomLineBaseLine : Math.Max(FirstVariantLineNode.BottomLineBaseLine, SecondMathNode.TextBaselineY);
        _blwCurrent = SecondVariantLineNode.IsMultiline
            ? SecondVariantLineNode.BottomLineWidth
            : FirstVariantLineNode.BottomLineWidth + _operator.DesiredSize.Width + SecondMathNode.DesiredSize.Width;
        _tlhCurrent = FirstVariantLineNode.IsMultiline
            ? FirstVariantLineNode.TopLineHeight
            : SecondVariantLineNode.IsMultiline
                ? Math.Max(FirstVariantLineNode.BottomLineHeight, CurrentBaseLine - SecondVariantLineNode.TopLineBaseLine + SecondVariantLineNode.TopLineHeight)
                : TotalHeight;
        _blhCurrent = SecondVariantLineNode.IsMultiline
            ? SecondVariantLineNode.BottomLineHeight
            : FirstVariantLineNode.IsMultiline
                ? Math.Max(FirstVariantLineNode.BottomLineHeight, SecondVariantLineNode.TopLineHeight + CurrentBaseLine - SecondVariantLineNode.TopLineBaseLine)
                : TotalHeight;
        if (!_tlwCurrent.IsValid() || !_blblCurrent.IsValid() || !_blwCurrent.IsValid() || !_tlhCurrent.IsValid() || !_blhCurrent.IsValid() || !_topLineBaseline.IsValid())
        {
            DebugTools.DevAssert(false, null);
        }

        if (recreateZeroCache)
        {
            CacheZeroValues();
        }
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        _topLineBaseline = 0.0;
        _effectiveBaseline = 0.0;
        _effectiveScriptBaseline = 0.0;
        var isZeroOffset = InTopLineVOffset == 0.0 && InBottomLineVOffset == 0.0 && InHOffset == 0.0;
        DebugTools.DevAssert(FirstVariantLineNode.MeasureCallFromRoot == 0 && SecondVariantLineNode.MeasureCallFromRoot == 0, null);
        InsureZeroOffsetsIfNeeded();
        var isRootCall = MeasureCallFromRoot == 0;
        if (isRootCall)
        {
            SetMeasureCallFromRoot(MeasureCallFromRoot + 1);
        }

        if (MeasureCallFromRoot < 2)
        {
            SetMeasureCallFromRootOnChildren(MeasureCallFromRoot);
            FirstMathNode.MeasureMathNode(WpfUtils.SizeInfinity);
            SecondMathNode.MeasureMathNode(WpfUtils.SizeInfinity);
            OperatorElement.MeasureMathNode(WpfUtils.SizeInfinity);
        }
        else
        {
            DebugTools.DevAssert(!isZeroOffset, null);
        }

        SetMeasureCallFromRootOnChildren(MeasureCallFromRoot + 1);
        ClearCurrentValuesCache();
        if (isZeroOffset)
        {
            ClearZeroCache();
        }

        if (IsMultiline)
        {
            FirstVariantLineNode.UseZeroCache = true;
            SecondVariantLineNode.UseZeroCache = true;
            var firstOffset = CurrentBaseLine - FirstVariantLineNode.BottomLineBaseLine;
            var secondOffset = Math.Max(0.0, FirstVariantLineNode.BottomLineHeight - FirstVariantLineNode.BottomLineBaseLine - (SecondVariantLineNode.TopLineHeight - SecondVariantLineNode.TopLineBaseLine));
            if (FirstVariantLineNode.IsMultiline)
            {
                FirstVariantLineNode.InTopLineVOffset = InTopLineVOffset;
                if (SecondVariantLineNode.IsMultiline)
                {
                    SecondVariantLineNode.InBottomLineVOffset = InBottomLineVOffset;
                    FirstVariantLineNode.InBottomLineVOffset = firstOffset;
                    SecondVariantLineNode.InTopLineVOffset = secondOffset;
                }
                else
                {
                    FirstVariantLineNode.InBottomLineVOffset = firstOffset + InBottomLineVOffset;
                }
            }
            else
            {
                DebugTools.DevAssert(SecondVariantLineNode.IsMultiline, null);
                SecondVariantLineNode.InBottomLineVOffset = InBottomLineVOffset;
                _firstArgumentVOffsetForArrange = firstOffset;
                SecondVariantLineNode.InTopLineVOffset = InTopLineVOffset + secondOffset;
            }

            if (FirstVariantLineNode.IsMultiline)
            {
                FirstVariantLineNode.InHOffset = InHOffset;
            }
            else
            {
                _selfHoffsetForArrange = InHOffset;
            }

            if (SecondVariantLineNode.IsMultiline)
            {
                if (FirstVariantLineNode.IsMultiline)
                {
                    SecondVariantLineNode.InHOffset = FirstNodeAndOperandWidth;
                }
                else
                {
                    SecondVariantLineNode.InHOffset = InHOffset + FirstNodeAndOperandWidth;
                }

                _secondArgumentHOffsetForArrange = SecondVariantLineNode.InHOffset;
            }

            FirstVariantLineNode.UseZeroCache = false;
            SecondVariantLineNode.UseZeroCache = false;
            FirstMathNode.MeasureMathNode(WpfUtils.SizeInfinity);
            SecondMathNode.MeasureMathNode(WpfUtils.SizeInfinity);
            _secondArgumentVOffsetForArrange = CurrentBaseLine - SecondVariantLineNode.TopLineBaseLine + FirstVariantLineNode.TotalLinesHeightAboveBottom;
            _effectiveScriptBaseline = FirstMathNode.EffectiveScriptBaselineY;
            _effectiveBaseline = Math.Max(_firstArgumentVOffsetForArrange + FirstMathNode.EffectiveBaselineY, _secondArgumentVOffsetForArrange + SecondMathNode.EffectiveBaselineY);
            _height = Math.Max(FirstVariantLineNode.TotalHeight, SecondVariantLineNode.TotalHeight + _secondArgumentVOffsetForArrange);
            _width = Math.Max(Math.Max(FirstMathNode.DesiredSize.Width, SecondMathNode.DesiredSize.Width), FirstNodeAndOperandWidth + SecondVariantLineNode.TopLineWidth - _secondArgumentHOffsetForArrange);
            _topLineBaseline = ComputeTopLineBaseLine();
        }
        else
        {
            DebugTools.DevAssert(InBottomLineVOffset == 0.0 && InTopLineVOffset == 0.0 && InHOffset == 0.0, null);
            _width = OperatorElement.DesiredSize.Width + SecondMathNode.DesiredSize.Width + FirstMathNode.DesiredSize.Width;
            _topLineBaseline = Math.Max(FirstMathNode.TextBaselineY, SecondMathNode.TextBaselineY);
            _firstArgumentVOffsetForArrange = _topLineBaseline - FirstMathNode.TextBaselineY;
            _secondArgumentVOffsetForArrange = _topLineBaseline - SecondMathNode.TextBaselineY;
            _effectiveBaseline = Math.Max(_operator.EffectiveBaselineY, Math.Max(FirstMathNode.EffectiveBaselineY, SecondMathNode.EffectiveBaselineY));
            _effectiveScriptBaseline = Math.Min(_operator.EffectiveScriptBaselineY, Math.Min(FirstMathNode.EffectiveScriptBaselineY, SecondMathNode.EffectiveScriptBaselineY));
            _height = _topLineBaseline + Math.Max(FirstMathNode.DepthBelowBaseline, SecondMathNode.DepthBelowBaseline);
        }

        SetMeasureCallFromRootOnChildren(0);
        if (isRootCall)
        {
            SetMeasureCallFromRoot(0);
        }

        ComputeCurrentValues(isZeroOffset);
        DebugTools.DevAssert(FirstMathNode.IsMeasureValid && SecondMathNode.IsMeasureValid, null);
        return new Size(_width, _height);
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        FirstMathNode.ArrangeMathNode(new Rect(new Point(_selfHoffsetForArrange, _firstArgumentVOffsetForArrange), FirstMathNode.DesiredSize));
        var operatorX = _selfHoffsetForArrange + FirstVariantLineNode.BottomLineWidth;
        _operatorTopLeft = new Point(operatorX, _secondArgumentVOffsetForArrange + SecondVariantLineNode.TopLineBaseLine - _operator.TextBaselineY);
        _operator.ArrangeMathNode(new Rect(_operatorTopLeft, _operator.DesiredSize));
        var secondMathNode = SecondMathNode;
        secondMathNode.ArrangeMathNode(new Rect(new Point(operatorX + _operator.DesiredSize.Width - _secondArgumentHOffsetForArrange, _secondArgumentVOffsetForArrange), SecondMathNode.DesiredSize));
        _operatorExtendedRectangle = ComputeOperatorRectangle();
        return DesiredSize;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked three shapes: the ternary and statement forms reverse the VisualSymbolNode/Rect local order; a type-pattern switch allocates Rect in slot 0, VisualSymbolNode in slot 1, then another Rect in slot 2, while Mathcad uses VisualSymbolNode slot 0 and Rect slot 1. The switch form also copies the branch Rect through an extra local.")]
    protected virtual Rect GetSymbolRectangle() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private Rect ComputeOperatorRectangle()
    {
        var symbolRectangle = GetSymbolRectangle();
        var topLeft = new Point(FirstVariantLineNode.BottomLineWidth + _selfHoffsetForArrange, FirstVariantLineNode.TotalLinesHeightAboveBottom + _firstArgumentVOffsetForArrange);
        var bottomRight = new Point(topLeft.X + _operator.DesiredSize.Width, _secondArgumentVOffsetForArrange + SecondVariantLineNode.TopLineHeight);
        var lineRect = new Rect(topLeft, bottomRight);
        symbolRectangle.Y = lineRect.Y;
        symbolRectangle.Height = lineRect.Height;
        return symbolRectangle;
    }

    protected override Geometry GetFirstChildRectangle()
    {
        var offset = new Point(_selfHoffsetForArrange, _firstArgumentVOffsetForArrange);
        var mainRect = new Rect(FirstMathNode.DesiredSize);
        IList<Rect> rectsToExclude = null;
        if (FirstVariantLineNode.IsMultiline)
        {
            var topRect = new Rect(new Point(-_selfHoffsetForArrange, 0.0), new Size(InHOffset, FirstVariantLineNode.TopLineHeight));
            var bottomRect = new Rect(new Point(FirstVariantLineNode.BottomLineWidth, FirstVariantLineNode.TotalLinesHeightAboveBottom), new Size(Math.Max(0.0, FirstMathNode.DesiredSize.Width - FirstVariantLineNode.BottomLineWidth), FirstVariantLineNode.BottomLineHeight));
            rectsToExclude = new Rect[2] { topRect, bottomRect };
        }

        return GetOffsetAndExcludeRectangles(offset, mainRect, rectsToExclude);
    }

    protected override Geometry GetSecondChildRectangle()
    {
        var offset = new Point(_selfHoffsetForArrange + FirstNodeAndOperandWidth - _secondArgumentHOffsetForArrange, _secondArgumentVOffsetForArrange);
        var mainRect = new Rect(SecondMathNode.DesiredSize);
        IList<Rect> rectsToExclude = null;
        if (SecondVariantLineNode.IsMultiline)
        {
            var topRect = new Rect(new Size(_selfHoffsetForArrange + FirstNodeAndOperandWidth, SecondVariantLineNode.TopLineHeight));
            var bottomRect = new Rect(new Point(SecondVariantLineNode.BottomLineWidth, SecondVariantLineNode.TotalLinesHeightAboveBottom), new Size(Math.Ceiling(SecondMathNode.DesiredSize.Width - SecondVariantLineNode.BottomLineWidth), SecondVariantLineNode.BottomLineHeight));
            rectsToExclude = new Rect[2] { topRect, bottomRect };
        }

        return GetOffsetAndExcludeRectangles(offset, mainRect, rectsToExclude);
    }
}
