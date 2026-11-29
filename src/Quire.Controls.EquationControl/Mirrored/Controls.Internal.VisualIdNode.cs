using System.Collections.Generic;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Quire.Controls.Internal;

internal partial class VisualIdNode
{
    public FormattedString Identifier => ((IdentifierNodeInfo)NodeInfo).Value;

    public IdLabels? IdLabel => ((IdentifierNodeInfo)NodeInfo).IdLabelForDisplay;

    public IList<double> CharacterWidths
    {
        get
        {
            if (Children.Count == 0)
            {
                return new List<double>();
            }

            IVisualText text = Children[0] as IVisualText;
            if (text == null)
            {
                return new List<double>();
            }

            return text.CharacterWidths;
        }
    }

    public override INodeInfo NodeInfo
    {
        get => base.NodeInfo;
        set
        {
            base.NodeInfo = value;
            MathFormat.IsItalic = true;
            CreateVisualChildren();
        }
    }

    public override double TextBaselineY
    {
        get
        {
            if (Children.Count == 0)
            {
                return 0.0;
            }

            return ((IVisualText)Children[0]).Baseline;
        }
    }

    public override double EffectiveBaselineY => ((VisualMathNode)this).TextBaselineY;

    public override double EffectiveScriptBaselineY
    {
        get
        {
            if (Children.Count == 0)
            {
                return 0.0;
            }

            return ((IVisualText)Children[0]).SuperscriptBaseline;
        }
    }

    public double CaretNormalHeight
    {
        get
        {
            if (Children.Count == 0)
            {
                return 0.0;
            }
            ExtendedFont font = ((VisualTextSpan)Children[0]).Font;
            return font.FontSize * font.GlyphTypeface.Height;
        }
    }

    public double CaretNormalOffset
    {
        get
        {
            if (Children.Count == 0)
            {
                return 0.0;
            }
            ExtendedFont font = ((VisualTextSpan)Children[0]).Font;
            double num = font.FontSize * font.GlyphTypeface.Baseline;
            return EffectiveBaselineY - num;
        }
    }

    public double CaretSubscriptHeight
    {
        get
        {
            if (Children.Count == 0)
            {
                return 0.0;
            }
            ExtendedFont subscriptFont = ((VisualTextSpan)Children[0]).GetSubscriptFont();
            return subscriptFont.FontSize * subscriptFont.GlyphTypeface.Height;
        }
    }

    public double CaretSubscriptOffset
    {
        get
        {
            if (Children.Count == 0)
            {
                return 0.0;
            }
            VisualTextSpan visualTextSpan = (VisualTextSpan)Children[0];
            ExtendedFont subscriptFont = visualTextSpan.GetSubscriptFont();
            double num = subscriptFont.FontSize * subscriptFont.GlyphTypeface.Baseline;
            return visualTextSpan.SubscriptBaseline - num;
        }
    }

    public override Rect ScreenInkBounds
    {
        get
        {
            var size = MeasureStaticLayout(new Size(double.PositiveInfinity, double.PositiveInfinity));
            if (size == new Size(0.0, 0.0))
            {
                return new Rect(0.0, 0.0, 0.0, 0.0);
            }

            var topLeft = PointToScreen(new Point(0.0, 0.0));
            var bottomRight = PointToScreen(new Point(size.Width, size.Height));
            return new Rect(topLeft, bottomRight);
        }
    }

    private void SetMathFormatPropertiesFromLabelFormat()
    {
        if (NodeInfo == null)
        {
            return;
        }

        var idLabel = IdLabel;
        if (!idLabel.HasValue || idLabel.Value == IdLabels.None)
        {
            MathFormat.IsItalic = true;
            return;
        }

        var dictionary = (IDictionary<IdLabels, ExtendedFont>)GetValue(AttachedProperties.LabeledIdFormatProperty);
        if (dictionary == null || !dictionary.TryGetValue(idLabel.Value, out var value))
        {
            return;
        }

        MathFormat.IsBold = value.FontWeight == FontWeights.Bold;
        MathFormat.IsItalic = value.FontStyle == FontStyles.Italic;
        MathFormat.IsUnderline = value.TextDecorations.SequenceEqual(TextDecorations.Underline);
        if (!EquationControl.GetOverrideLabelColor(this))
        {
            MathFormat.FontColor = ((SolidColorBrush)value.Foreground).Color;
        }
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint)
    {
        return new VisualMathNodeHitTestResult(this, Direction.Indeterminate, Direction.Indeterminate, hitPoint);
    }

    protected override Size MeasureStaticLayout(Size availableSize)
    {
        if (Children.Count == 0)
        {
            return new Size(0.0, 0.0);
        }

        Children[0].Measure(availableSize);
        return Children[0].DesiredSize;
    }

    protected override Size ArrangeStaticLayout(Size finalSize)
    {
        if (Children.Count == 0)
        {
            return new Size(0.0, 0.0);
        }

        Children[0].Arrange(new Rect(finalSize));
        return DesiredSize;
    }

    private void CreateVisualChildren()
    {
        if (NodeInfo == null)
        {
            return;
        }

        Children.Clear();
        SetMathFormatPropertiesFromLabelFormat();
        var visualTextSpan = new VisualTextSpan();
        Children.Add(visualTextSpan);
        visualTextSpan.Inlines = Identifier.WpfTextBlock.Inlines;
    }

    protected ExtendedFont GetDisplayFont()
    {
        return Font;
    }
}
