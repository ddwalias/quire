#nullable disable
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Quire.EquationEditor.View;
using Quire.Wpf;

namespace Quire.Controls.Internal;

[global::Quire.Mirror.MirrorOf("Ptc.Controls.Internal.VisualVariantLineBinaryOperatorNode, Ptc.Controls.EquationControl")]
internal abstract partial class VisualVariantLineBinaryOperatorNode : global::Quire.Controls.Internal.VisualLinearBinaryOperatorNode, global::Quire.EquationEditor.View.IVisualVariantLineBinaryOperatorNode, global::Quire.EquationEditor.View.IVisualBinaryOperatorNode, global::Quire.EquationEditor.View.IVisualMathNode, global::Quire.EquationEditor.View.IVisualNode, global::Quire.EquationEditor.View.IVisualVariantLineBinaryOperatorValues
{
    protected double _effectiveBaseline;
    protected double _effectiveScriptBaseline;
    private double _inBottomLineVOffset;
    private double _inHOffset;
    private double _inTopLineVOffset;
    protected double _blblCurrent;
    protected double _blhCurrent;
    protected double _tlhCurrent;
    protected double _blwCurrent;
    protected double _tlwCurrent;
    private double _blbl0 = double.NaN;
    private double _tlbl0 = double.NaN;
    private double _blh0 = double.NaN;
    private double _tlh0 = double.NaN;
    private double _blw0 = double.NaN;
    private double _tlw0 = double.NaN;
    private double _th0 = double.NaN;
    protected double _height;
    protected double _width;
    protected global::System.Windows.Rect _operatorExtendedRectangle;
    public static readonly global::System.Windows.DependencyProperty DoRenderProperty = DependencyProperty.Register("DoRender", typeof(bool), typeof(VisualVariantLineBinaryOperatorNode), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));
    private static global::System.Collections.Generic.IList<global::System.Windows.Media.Color> _colorsTable;
    public int MeasureCallFromRoot { get; private set; }
    protected global::Quire.EquationEditor.View.IVisualVariantLineBinaryOperatorValues FirstVariantLineNode { get; private set; }
    protected global::Quire.EquationEditor.View.IVisualVariantLineBinaryOperatorValues SecondVariantLineNode { get; private set; }
    public virtual bool IsMultiline => false;
    public double TotalLinesHeightAboveBottom => TotalHeight - BottomLineHeight;
    public override double EffectiveBaselineY => _effectiveBaseline;
    public override double EffectiveScriptBaselineY => _effectiveScriptBaseline;
    public double InBottomLineVOffset
    {
        get
        {
            return _inBottomLineVOffset;
        }
        set
        {
            if (value == _inBottomLineVOffset)
            {
                return;
            }

            if (_inBottomLineVOffset >= value && (value != 0.0 || MeasureCallFromRoot >= 2))
            {
                DebugTools.DevAssert(false, null);
            }

            _inBottomLineVOffset = value;
            InvalidateMeasure();
        }
    }
    public double InHOffset
    {
        get
        {
            return _inHOffset;
        }
        set
        {
            if (value == _inHOffset)
            {
                return;
            }

            if (_inHOffset >= value && (value != 0.0 || MeasureCallFromRoot >= 2))
            {
                DebugTools.DevAssert(false, null);
            }

            _inHOffset = value;
            InvalidateMeasure();
        }
    }
    public double InTopLineVOffset
    {
        get
        {
            return _inTopLineVOffset;
        }
        set
        {
            if (value == _inTopLineVOffset)
            {
                return;
            }

            if (_inTopLineVOffset >= value && (value != 0.0 || MeasureCallFromRoot >= 2))
            {
                DebugTools.DevAssert(false, null);
            }

            _inTopLineVOffset = value;
            InvalidateMeasure();
        }
    }
    public double TopLineBaseLine
    {
        get
        {
            if (!UseZeroCache)
            {
                return _topLineBaseline;
            }

            return _tlbl0;
        }
    }
    public double TopLineHeight
    {
        get
        {
            if (!UseZeroCache)
            {
                return _tlhCurrent;
            }

            return _tlh0;
        }
    }
    public double TopLineWidth
    {
        get
        {
            if (!UseZeroCache)
            {
                return _tlwCurrent;
            }

            return _tlw0;
        }
    }
    public double BottomLineBaseLine
    {
        get
        {
            if (!UseZeroCache)
            {
                return _blblCurrent;
            }

            return _blbl0;
        }
    }
    public double BottomLineHeight
    {
        get
        {
            if (!UseZeroCache)
            {
                return _blhCurrent;
            }

            return _blh0;
        }
    }
    public double BottomLineWidth
    {
        get
        {
            if (!UseZeroCache)
            {
                return _blwCurrent;
            }

            return _blw0;
        }
    }
    public double TotalHeight
    {
        get
        {
            if (!UseZeroCache)
            {
                return _height;
            }

            return _th0;
        }
    }
    public bool UseZeroCache { get; set; }
    public override global::System.Windows.Rect ScreenInkBounds
    {
        get
        {
            if (!DebugTools.DevAssert(!IsMultiline, null).Passed)
            {
                return Rect.Empty;
            }

            return base.ScreenInkBounds;
        }
    }
    protected abstract bool HasFirstOperandAtLeft { get; }
    protected abstract bool HasFirstOperandAbove { get; }
    protected bool HasSecondOperandBelow => SecondVariantLineNode.IsMultiline;
    public bool DoRender
    {
        get
        {
            return (bool)GetValue(DoRenderProperty);
        }
        set
        {
            SetValue(DoRenderProperty, value);
        }
    }
    private static global::System.Collections.Generic.IList<global::System.Windows.Media.Color> ColorsTable => _colorsTable ?? (_colorsTable = ColorUtilities.BuildDistributedDistinctColorsTable());
    public void ResetOffsets()
    {
        InHOffset = 0.0;
        InBottomLineVOffset = 0.0;
        InTopLineVOffset = 0.0;
    }
    public void SetMeasureCallFromRoot(int callNumber)
    {
        if (MeasureCallFromRoot >= callNumber && callNumber != 0)
        {
            DebugTools.DevAssert(false, null);
        }

        MeasureCallFromRoot = callNumber;
    }
    protected override void OnFirstOperandChanged(global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        base.OnFirstOperandChanged(e);
        FirstVariantLineNode = Convert2VariantLineNode(FirstMathNode, firstNode: true);
    }
    protected override void OnSecondOperandChanged(global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        base.OnSecondOperandChanged(e);
        SecondVariantLineNode = Convert2VariantLineNode(SecondMathNode, firstNode: false);
    }
    private static global::Quire.EquationEditor.View.IVisualVariantLineBinaryOperatorValues Convert2VariantLineNode(global::Quire.Controls.Internal.VisualMathNode mathNode, bool firstNode)
    {
        if (mathNode is IVisualVariantLineBinaryOperatorNode result)
        {
            return result;
        }

        return new SingleLine2VariantAddaptor(mathNode, firstNode);
    }
    protected VisualVariantLineBinaryOperatorNode() : base(null) { }
    protected VisualVariantLineBinaryOperatorNode(global::Quire.Controls.Internal.VisualSymbolNode opSymbol) : base(opSymbol) { }
    protected void InsureZeroOffsetsIfNeeded()
    {
        if (MeasureCallFromRoot > 0)
        {
            return;
        }

        DebugTools.DevAssert(!(Parent is VisualVariantLineBinaryOperatorNode) || !(Parent as VisualVariantLineBinaryOperatorNode).IsMeasureValid, null);
        DebugTools.DevAssert(InTopLineVOffset == 0.0 && FirstVariantLineNode.InTopLineVOffset == 0.0 && SecondVariantLineNode.InTopLineVOffset == 0.0 && InBottomLineVOffset == 0.0 && FirstVariantLineNode.InBottomLineVOffset == 0.0 && SecondVariantLineNode.InBottomLineVOffset == 0.0 && InHOffset == 0.0 && FirstVariantLineNode.InHOffset == 0.0 && SecondVariantLineNode.InHOffset == 0.0, null);
        ResetOffsets();
        FirstVariantLineNode.InTopLineVOffset = 0.0;
        SecondVariantLineNode.InTopLineVOffset = 0.0;
        FirstVariantLineNode.InBottomLineVOffset = 0.0;
        SecondVariantLineNode.InBottomLineVOffset = 0.0;
        FirstVariantLineNode.InHOffset = 0.0;
        SecondVariantLineNode.InHOffset = 0.0;
    }
    protected void ClearCurrentValuesCache()
    {
        _tlhCurrent = double.NaN;
        _tlwCurrent = double.NaN;
        _blblCurrent = double.NaN;
        _blhCurrent = double.NaN;
        _blwCurrent = double.NaN;
    }
    protected void ClearZeroCache()
    {
        if (UseZeroCache)
        {
            DebugTools.DevAssert(false, null);
        }

        _blbl0 = double.NaN;
        _tlbl0 = double.NaN;
        _blh0 = double.NaN;
        _tlh0 = double.NaN;
        _blw0 = double.NaN;
        _tlw0 = double.NaN;
        _th0 = double.NaN;
    }
    protected void CacheZeroValues()
    {
        if (UseZeroCache)
        {
            DebugTools.DevAssert(false, null);
        }

        _tlh0 = TopLineHeight;
        _blh0 = BottomLineHeight;
        _tlbl0 = TopLineBaseLine;
        _blbl0 = BottomLineBaseLine;
        _tlw0 = TopLineWidth;
        _blw0 = BottomLineWidth;
        _th0 = TotalHeight;
        if (!TopLineHeight.IsValid() || !BottomLineHeight.IsValid() || !TopLineBaseLine.IsValid() || !BottomLineBaseLine.IsValid() || !TopLineWidth.IsValid() || !BottomLineWidth.IsValid() || !TotalHeight.IsValid())
        {
            DebugTools.DevAssert(false, null);
        }
    }
    protected override void OnRender(global::System.Windows.Media.DrawingContext dc) => base.OnRender(dc);
    private global::System.Windows.Point GetHitPointRelativeToSubNode(global::System.Windows.Point hitPoint, global::System.Windows.Media.Visual subNode)
    {
        return TransformToDescendant(subNode).Transform(hitPoint);
    }
    protected global::System.Windows.Media.HitTestResult GetDescendantOfOperand(global::System.Windows.Point hitPoint, global::Quire.Controls.Internal.VisualMathNode operand)
    {
        if (!operand.HideSubTreeFromClicks)
        {
            return operand.GetNodeAtPoint(GetHitPointRelativeToSubNode(hitPoint, operand));
        }

        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }
    internal override global::System.Windows.Media.HitTestResult GetNodeAtPoint(global::System.Windows.Point hitPoint)
    {
        VisualMathNode nodeAtPoint = GetVisualMathNodeAtPoint(hitPoint);
        if (nodeAtPoint != this)
        {
            return GetDescendantOfOperand(hitPoint, nodeAtPoint);
        }

        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }
    protected virtual global::Quire.Controls.Internal.VisualMathNode GetVisualMathNodeAtPoint(global::System.Windows.Point hitPoint)
    {
        VisualMathNode result;
        if (hitPoint.Y < _operatorExtendedRectangle.Top && HasFirstOperandAbove)
        {
            result = FirstMathNode;
        }
        else if (_operatorExtendedRectangle.Bottom < hitPoint.Y && HasSecondOperandBelow)
        {
            result = SecondMathNode;
        }
        else
        {
            result = HasFirstOperandAtLeft && hitPoint.X < _operatorExtendedRectangle.Left
                ? FirstMathNode
                : hitPoint.X < _operatorExtendedRectangle.Right ? this : SecondMathNode;
        }

        return result;
    }
    protected abstract global::System.Windows.Media.Geometry GetFirstChildRectangle();
    protected abstract global::System.Windows.Media.Geometry GetSecondChildRectangle();
    protected static global::System.Windows.Media.Geometry GetOffsetAndExcludeRectangles(global::System.Windows.Point offset, global::System.Windows.Rect mainRect, global::System.Collections.Generic.IEnumerable<global::System.Windows.Rect> rectsToExclude)
    {
        mainRect.Offset(offset.X, offset.Y);
        Geometry geometry = new RectangleGeometry(mainRect);
        if (rectsToExclude.IsNotEmpty())
        {
            foreach (Rect rect in rectsToExclude)
            {
                Rect current = rect;
                current.Offset(offset.X, offset.Y);
                geometry = new CombinedGeometry(GeometryCombineMode.Exclude, geometry, new RectangleGeometry(current));
            }
        }

        return geometry;
    }
    protected void SetMeasureCallFromRootOnChildren(int callNumber)
    {
        if (FirstVariantLineNode.IsMultiline)
        {
            FirstVariantLineNode.SetMeasureCallFromRoot(callNumber);
        }

        if (SecondVariantLineNode.IsMultiline)
        {
            SecondVariantLineNode.SetMeasureCallFromRoot(callNumber);
        }
    }
    private global::System.Windows.Media.Color GetColorForDepth(int idx)
    {
        int index = idx % ColorsTable.Count;
        if (index < 0)
        {
            index += ColorsTable.Count;
        }

        return ColorsTable[index];
    }
    [System.Diagnostics.Conditional("EQUATION_WRAPPING_DEBUG")]
    protected void ComputeDepth_DEBUG()
    {
    }
    [System.Diagnostics.Conditional("EQUATION_WRAPPING_DEBUG")]
    private void Init_EQUATION_WRAPPING_DEBUG_properties()
    {
    }
    [System.Diagnostics.Conditional("EQUATION_WRAPPING_DEBUG")]
    private void OnRender_EQUATION_WRAPPING_DEBUG(global::System.Windows.Media.DrawingContext dc)
    {
    }
}
