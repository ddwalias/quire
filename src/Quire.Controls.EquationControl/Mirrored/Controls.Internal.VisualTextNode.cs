using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;

namespace Quire.Controls.Internal;

internal partial class VisualTextNode
{
    public static DependencyProperty TextProperty;

    protected double _baseline;

    protected double _exponentBaseline;

    protected FormattedText _formattedText;

    protected IList<double> _characterWidths;

    public override INodeInfo NodeInfo
    {
        get => base.NodeInfo;
        set
        {
            base.NodeInfo = value;
            if (!(value is ValueNodeInfo valueNodeInfo))
            {
                Text = string.Empty;
            }
            else
            {
                Text = valueNodeInfo.Value.ToString();
            }
        }
    }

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

    public override string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public override double TextBaselineY => _baseline;

    public override double EffectiveBaselineY => _baseline;

    public override double EffectiveScriptBaselineY => _exponentBaseline;

    public Geometry Geometry => FormattedNodeText.BuildGeometry(new Point(0.0, 0.0));

    public override Rect ScreenInkBounds
    {
        get
        {
            var inkRect = new Rect(_formattedText.OverhangLeading, _formattedText.Height + _formattedText.OverhangAfter - _formattedText.Extent, _formattedText.WidthIncludingTrailingWhitespace - _formattedText.OverhangLeading - _formattedText.OverhangTrailing, _formattedText.Extent);
            return new Rect(PointToScreen(inkRect.TopLeft), PointToScreen(inkRect.BottomRight));
        }
    }

    public override IList<double> CharacterWidths
    {
        get
        {
            if (_characterWidths == null)
            {
                UpdateText();
            }

            return _characterWidths;
        }
    }

    public override IList<double> ScreenCharacterWidths
    {
        get
        {
            var characterWidths = CharacterWidths;
            var origin = PointToScreen(new Point(0.0, 0.0));
            for (var i = 0; i < characterWidths.Count; i++)
            {
                var point = new Point(characterWidths[i], 0.0);
                characterWidths[i] = PointToScreen(point).X - origin.X;
            }

            return characterWidths;
        }
    }

    public override event Delegate1<string> TextChanged;

    static VisualTextNode()
    {
        var metadata = new FrameworkPropertyMetadata();
        metadata.DefaultValue = string.Empty;
        metadata.AffectsMeasure = true;
        metadata.AffectsRender = true;
        metadata.PropertyChangedCallback = TextPropertyChanged;
        TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(VisualTextNode), metadata);
    }

    protected virtual ExtendedFont GetDisplayFont()
    {
        return Font;
    }

    public Rect HighlightRect()
    {
        var result = ComputeAlignmentBox();
        result.Inflate(1.0, 1.0);
        return result;
    }

    protected static void TextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualTextNode)d).FireTextChanged(e);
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
        UpdateText();
        dc.DrawText(_formattedText, new Point(0.0, 0.0));
    }

    protected virtual void UpdateText()
    {
        var text = Text;
        var currentUICulture = CultureInfo.CurrentUICulture;
        var flowDirection = FlowDirection.LeftToRight;
        var displayFont = GetDisplayFont();
        var fontTypeface = displayFont.FontTypeface;
        var fontSize = displayFont.FontSize;
        var foreground = displayFont.Foreground;
        var textDecorations = displayFont.TextDecorations;
        _formattedText = new FormattedText(text, currentUICulture, flowDirection, fontTypeface, fontSize, foreground);
        _formattedText.SetTextDecorations(textDecorations);
        if (text == string.Empty)
        {
            return;
        }

        _baseline = _formattedText.Baseline;
        _exponentBaseline = _baseline - ExtendedFont.SafeComputeInkBoundingBox(Font.n_Run).Height;
        _characterWidths = new List<double>(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            _characterWidths.Add(new FormattedText(text.Substring(i, 1), currentUICulture, flowDirection, fontTypeface, fontSize, foreground).WidthIncludingTrailingWhitespace);
        }
    }

    private Rect ComputeAlignmentBox()
    {
        return new Rect(0.0, 0.0, _formattedText.WidthIncludingTrailingWhitespace, _formattedText.Height);
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }
}
