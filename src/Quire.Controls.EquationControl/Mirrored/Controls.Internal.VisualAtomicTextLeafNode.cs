using System.Windows;
using System;
using System.Globalization;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;

namespace Quire.Controls.Internal;

internal partial class VisualAtomicTextLeafNode
{
    private FormattedText _formattedText;

    private Geometry _geometry;

    private double _baseline;

    protected Rect _inkBounds;

    protected string AtomicText { get; set; }

    public override double TextBaselineY => _baseline;

    public override double EffectiveBaselineY => 0.0;

    public override double EffectiveScriptBaselineY => 0.0;

    internal Rect SymbolBounds
    {
        get
        {
            UpdateText();
            return new Rect(GetXCoordinate(), 0.0, _formattedText.Width, _formattedText.Height);
        }
    }

    public override INodeInfo NodeInfo
    {
        get => base.NodeInfo;
        set
        {
            base.NodeInfo = value;
            if (!(value is ValueNodeInfo valueNodeInfo))
            {
                AtomicText = string.Empty;
            }
            else
            {
                AtomicText = valueNodeInfo.Value.ToString();
            }
        }
    }

    protected double LeftMargin
    {
        get => Margin.Left;
        set => Margin = new Thickness(value, Margin.Top, Margin.Right, Margin.Bottom);
    }

    protected double RightMargin
    {
        get => Margin.Right;
        set => Margin = new Thickness(Margin.Left, Margin.Top, value, Margin.Bottom);
    }

    public override Rect ScreenInkBounds
    {
        get
        {
            var inkBounds = _inkBounds;
            inkBounds.Offset(0.0, _baseline);
            var topLeft = PointToScreen(inkBounds.TopLeft);
            var bottomRight = PointToScreen(inkBounds.BottomRight);
            return new Rect(topLeft, bottomRight);
        }
    }

    public virtual Geometry Geometry
    {
        get
        {
            if (_geometry == null)
            {
                _geometry = _formattedText.BuildGeometry(new Point(GetXCoordinate(), 0.0));
            }

            return _geometry;
        }
    }

    public VisualAtomicTextLeafNode()
    {
        SetOperatorFontProperties(MathFormat);
    }

    protected void SetHorizontalMargins(double newMargin)
    {
        Margin = new Thickness(newMargin, Margin.Top, newMargin, Margin.Bottom);
    }

    private double GetXCoordinate()
    {
        return Math.Min(LeftMargin, 0.0);
    }

    private void UpdateText()
    {
        _geometry = null;
        _formattedText = null;
        _inkBounds = default;
        _baseline = 0.0;
        if (string.IsNullOrEmpty(AtomicText) || Font == null)
        {
            return;
        }

        var atomicText = AtomicText;
        var currentUICulture = CultureInfo.CurrentUICulture;
        var flowDirection = FlowDirection.LeftToRight;
        var font = Font;
        var fontTypeface = font.FontTypeface;
        var fontSize = font.FontSize;
        var foreground = font.Foreground;
        var textDecorations = font.TextDecorations;
        _formattedText = new FormattedText(atomicText, currentUICulture, flowDirection, fontTypeface, fontSize, foreground);
        _formattedText.SetTextDecorations(textDecorations);
        var glyphRun = ExtendedFont.GenerateGlyphRun(atomicText, font.GlyphTypeface.FontUri, font.FontSize);
        _inkBounds = ExtendedFont.SafeComputeInkBoundingBox(glyphRun);
        _baseline = glyphRun.BaselineOrigin.Y;
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        return SymbolBounds.Size;
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        return DesiredSize;
    }

    protected override void OnRender(DrawingContext dc)
    {
        UpdateText();
        dc.DrawText(_formattedText, new Point(GetXCoordinate(), 0.0));
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        if (hitPoint.X <= 0.0)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Left, Direction.Indeterminate, hitPoint);
        }

        if (hitPoint.X >= DesiredSize.Width)
        {
            return new VisualMathNodeHitTestResult(this, Direction.Right, Direction.Indeterminate, hitPoint);
        }

        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }

    object ICloneable.Clone()
    {
        return Clone();
    }

    public VisualAtomicTextLeafNode Clone()
    {
        return new VisualAtomicTextLeafNode
        {
            NodeInfo = (INodeInfo)NodeInfo.Clone()
        };
    }
}
