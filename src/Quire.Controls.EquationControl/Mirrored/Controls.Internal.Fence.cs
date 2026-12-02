using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Mirror;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal abstract partial class Fence
{
    public static readonly DependencyProperty ContentSizeProperty;

    protected bool _stretchable = true;

    protected bool _reverseCoordinates;

    protected FormattedText[] _components = new FormattedText[4];

    protected bool _isFormatValid;

    protected int _nSegmentsToUse;

    protected GlyphGap _sgap;

    protected GlyphGap _fgap;

    protected GlyphGap _mgap;

    protected GlyphGap _lgap;

    protected Geometry _geometry;

    private char[] _componentChars;

    public Size ContentSize
    {
        get => (Size)GetValue(ContentSizeProperty);
        set => SetValue(ContentSizeProperty, value);
    }

    public override double EffectiveBaselineY => throw new NotImplementedException();

    public override double EffectiveScriptBaselineY => throw new NotImplementedException();

    public virtual Geometry Geometry => throw new NotImplementedException();

    public bool IsComposable => _components[1] != null;

    public FormattedText First => _components[0];

    public FormattedText Last => _components[2];

    public FormattedText Middle => _components[1];

    public FormattedText Single => _components[3];

    static Fence()
    {
        var metadata = new FrameworkPropertyMetadata();
        metadata.AffectsMeasure = true;
        metadata.AffectsRender = true;
        ContentSizeProperty = DependencyProperty.Register("ContentSize", typeof(Size), typeof(Fence), metadata);
    }

    protected Fence(char[] componentChars)
    {
        if (componentChars.Length != 1 && componentChars.Length != 4)
        {
            throw new ArgumentException("Must contain exactly 1 or 4 characters: single or first, middle, last and single", "componentChars");
        }

        _componentChars = componentChars;
        SetOperatorFontProperties(MathFormat);
        var font = FontManager.GetFont(MathFormat);
        GenerateFenceComponents(font);
    }

    protected Fence()
    {
    }

    public override void HandleMathFormatChanged(DependencyPropertyChangedEventArgs e)
    {
        base.HandleMathFormatChanged(e);
        if (e.Property == MathFormatAttachedProperties.FontSizeProperty || e.Property == MathFormatAttachedProperties.FontColorProperty)
        {
            _isFormatValid = false;
        }
    }

    private void GenerateFenceComponents(ExtendedFont font)
    {
        if (_componentChars.Length == 1)
        {
            _components[0] = _components[1] = _components[2] = null;
            _components[3] = new FormattedText(_componentChars[0].ToString(), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, font.FontTypeface, font.FontSize, font.Foreground);
        }
        else
        {
            for (var i = 0; i < 4; i++)
            {
                _components[i] = new FormattedText(_componentChars[i].ToString(), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, font.FontTypeface, font.FontSize, font.Foreground);
            }
        }

        UpdateGlyphGaps(font);
        _geometry = _components[3].BuildGeometry(new Point(0.0, 0.0));
        _isFormatValid = true;
    }

    private void UpdateGlyphGaps(ExtendedFont font)
    {
        _sgap = CalculateGlyphGap(Single.Text[0], font);
        if (IsComposable)
        {
            _fgap = CalculateGlyphGap(First.Text[0], font);
            _mgap = CalculateGlyphGap(Middle.Text[0], font);
            _lgap = CalculateGlyphGap(Last.Text[0], font);
        }
    }

    protected virtual void ReformatComponents()
    {
        Brush foregroundBrush = new SolidColorBrush(MathFormat.FontColor ?? Colors.Black);
        var fontSize = WpfUtils.PointsToDips(MathFormat.FontSize ?? 11.0);
        var components = _components;
        foreach (var component in components)
        {
            if (component != null)
            {
                component.SetForegroundBrush(foregroundBrush);
                component.SetFontSize(fontSize);
            }
        }

        UpdateGlyphGaps(Font);
        _geometry = _components[3].BuildGeometry(new Point(0.0, 0.0));
        _isFormatValid = true;
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint) => throw new NotImplementedException();

    public virtual object Clone() => throw new NotImplementedException();

    protected void Clone(Fence clone)
    {
        clone._stretchable = _stretchable;
        clone._reverseCoordinates = _reverseCoordinates;
        clone._sgap = _sgap;
        clone._fgap = _fgap;
        clone._mgap = _mgap;
        clone._lgap = _lgap;
        clone._nSegmentsToUse = _nSegmentsToUse;
        clone._geometry = _geometry;
        clone._componentChars = _componentChars;
        clone.MathFormat.SetPropertiesFrom(MathFormat);
        var font = Font;
        clone._components = new FormattedText[_components.Length];
        for (var i = 0; i < 4; i++)
        {
            if (_components[i] == null)
            {
                clone._components[i] = null;
            }
            else
            {
                clone._components[i] = new FormattedText(_components[i].Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, font.FontTypeface, font.FontSize, font.Foreground);
            }
        }
    }

    protected Point CalculateGlyphGap(ExtendedFont font)
    {
        if (!font.FontTypeface.TryGetGlyphTypeface(out var glyphTypeface))
        {
            glyphTypeface = new GlyphTypeface(new Uri("pack://application:,,,/Quire.Controls.Core;component/Fonts/mathcadunimathprime.otf"));
        }

        var glyphRun = ExtendedFont.GenerateGlyphRun((_components[0] == null) ? Single.Text : Middle.Text, glyphTypeface.FontUri, font.FontSize);
        return new Point(
            glyphRun.ComputeAlignmentBox().Left - ExtendedFont.SafeComputeInkBoundingBox(glyphRun).Left,
            glyphRun.ComputeAlignmentBox().Top - ExtendedFont.SafeComputeInkBoundingBox(glyphRun).Top);
    }

    private GlyphGap CalculateGlyphGap(char c, ExtendedFont font)
    {
        if (!font.FontTypeface.TryGetGlyphTypeface(out var glyphTypeface))
        {
            return new GlyphGap
            {
                Top = 0.0,
                Left = 0.0,
                Bottom = 0.0,
                Right = 0.0
            };
        }

        var glyphRun = ExtendedFont.GenerateGlyphRun(c.ToString(), glyphTypeface.FontUri, font.FontSize);
        var alignment = glyphRun.ComputeAlignmentBox();
        var ink = ExtendedFont.SafeComputeInkBoundingBox(glyphRun);
        return new GlyphGap
        {
            Top = Math.Max(0.0, ink.Top - alignment.Top),
            Left = Math.Max(0.0, ink.Left - alignment.Left),
            Bottom = Math.Max(0.0, alignment.Bottom - ink.Bottom),
            Right = Math.Max(0.0, alignment.Right - ink.Right)
        };
    }

    protected virtual void DrawAndIncrementY(DrawingContext dc, FormattedText text, ref Point loc)
    {
        dc.DrawText(text, loc);
        loc.Y += text.Extent;
    }

    protected virtual void DrawAndIncrementX(DrawingContext dc, FormattedText text, ref Point loc)
    {
        dc.DrawText(text, loc);
        loc.X += text.Width;
    }

    protected override void OnShowOperatorOnlyWhenActiveChanged(bool value)
    {
        if (value)
        {
            var binding = new Binding();
            binding.Source = this;
            binding.Path = new PropertyPath(EquationControl.ActiveNonNavigatableElementOpacityProperty);
            SetBinding(UIElement.OpacityProperty, binding);
        }
    }

    protected partial struct GlyphGap
    {
        public double Top { get; set; }

        public double Bottom { get; set; }

        public double Left { get; set; }

        public double Right { get; set; }
    }
}
