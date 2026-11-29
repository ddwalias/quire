using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire;

namespace Quire.Controls.Internal;

internal partial class VisualStringNode
{
    public static readonly DependencyProperty TextProperty;

    private const char _leftQuote = '“';

    private const char _rightQuote = '”';

    private double _baseline;
    private double _exponentBaseline;
    protected FormattedText _formattedText;
    private IList<double> _characterWidths;

    public override double TextBaselineY => _baseline;

    public override string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public Rect HighlightRect()
    {
        Rect result = ComputeAlignmentBox();
        result.Inflate(1.0, 1.0);
        return result;
    }

    protected static void TextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualStringNode)d).FireTextChanged(e);
    }

    protected void FireTextChanged(DependencyPropertyChangedEventArgs e)
    {
        UpdateText();
        if (TextChanged != null)
        {
            TextChanged((string)e.NewValue);
        }
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        _alignmentPoint = new Point(0.0, FormattedNodeText.Baseline / 2.0);
        return new Size(_formattedText.WidthIncludingTrailingWhitespace, _formattedText.Height);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        dc.DrawText(_formattedText, new Point(0.0, 0.0));
    }

    private Rect ComputeAlignmentBox()
    {
        return new Rect(0.0, 0.0, _formattedText.WidthIncludingTrailingWhitespace, _formattedText.Height);
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }

    public override double EffectiveBaselineY => _baseline;

    public override double EffectiveScriptBaselineY => _exponentBaseline;

    public override FormattedText FormattedNodeText
    {
        get
        {
            if (_formattedText == null)
            {
                UpdateText();
            }

            return _formattedText;
        }
    }

    public override IList<double> CharacterWidths
    {
        get
        {
            UpdateText();
            return _characterWidths;
        }
    }

    public override INodeInfo NodeInfo
    {
        get => base.NodeInfo;
        set
        {
            base.NodeInfo = value;
            ValueNodeInfo valueInfo = value as ValueNodeInfo;
            if (valueInfo == null)
            {
                ((VisualTextNodeForEditor)this).Text = string.Empty;
                return;
            }

            ((VisualTextNodeForEditor)this).Text = valueInfo.Value.ToString();
        }
    }

    public Geometry Geometry => ((VisualTextNodeForEditor)this).FormattedNodeText.BuildGeometry(new Point(0.0, 0.0));

    public override IList<double> ScreenCharacterWidths
    {
        get
        {
            IList<double> widths = ((VisualTextNodeForEditor)this).CharacterWidths;
            Point origin = PointToScreen(new Point(0.0, 0.0));
            for (int i = 0; i < widths.Count; i++)
            {
                Point charPoint = new Point(widths[i], 0.0);
                widths[i] = PointToScreen(charPoint).X - origin.X;
            }

            return widths;
        }
    }

    public VisualStringNode()
    {
    }

    public override Rect ScreenInkBounds
    {
        get
        {
            var inkRect = new Rect(_formattedText.OverhangLeading, _formattedText.Height + _formattedText.OverhangAfter - _formattedText.Extent, _formattedText.WidthIncludingTrailingWhitespace - _formattedText.OverhangLeading - _formattedText.OverhangTrailing, _formattedText.Extent);
            return new Rect(PointToScreen(inkRect.TopLeft), PointToScreen(inkRect.BottomRight));
        }
    }

    public override event Delegate1<string> TextChanged;

    static VisualStringNode()
    {
        var metadata = new FrameworkPropertyMetadata();
        metadata.DefaultValue = string.Empty;
        metadata.AffectsMeasure = true;
        metadata.AffectsRender = true;
        metadata.PropertyChangedCallback = TextPropertyChanged;
        TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(VisualStringNode), metadata);
    }

    private void UpdateText()
    {
        var text = _leftQuote + Text + _rightQuote;
        var currentUICulture = CultureInfo.CurrentUICulture;
        var flowDirection = FlowDirection.LeftToRight;
        var fontTypeface = Font.FontTypeface;
        var fontSize = Font.FontSize;
        var foreground = Font.Foreground;
        _formattedText = new FormattedText(text, currentUICulture, flowDirection, fontTypeface, fontSize, foreground);
        _baseline = _formattedText.Baseline;
        _exponentBaseline = _baseline - ExtendedFont.SafeComputeInkBoundingBox(Font.n_Run).Height;
        _characterWidths = new List<double>(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            _characterWidths.Add(new FormattedText(text.Substring(i, 1), currentUICulture, flowDirection, fontTypeface, fontSize, foreground).WidthIncludingTrailingWhitespace);
        }
    }
}
