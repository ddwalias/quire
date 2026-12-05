using System;
using System.Windows;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.Controls.Internal;

internal partial class HorizontalFence
{
    public static DependencyProperty VerticalMarginProperty;

    public FormattedText Left => First;

    public FormattedText Right => Last;

    private GlyphGap LeftGap => _fgap;

    private GlyphGap MiddleGap => _mgap;

    private GlyphGap RightGap => _lgap;

    private GlyphGap SingleGap => _sgap;

    private Size LeftSize { get; set; }

    private Size MiddleSize { get; set; }

    private Size RightSize { get; set; }

    private Size SingleSize { get; set; }

    public override Rect ScreenInkBounds => ScreenBounds;

    public override Geometry Geometry
    {
        get
        {
            var height = 0.0;
            if (!_geometry.IsEmpty())
            {
                Rect bounds;
                if (_reverseCoordinates)
                {
                    bounds = _geometry.Bounds;
                    height = bounds.Width;
                }
                else
                {
                    bounds = _geometry.Bounds;
                    height = bounds.Height;
                }
            }

            return new RectangleGeometry(new Rect(0.0, VerticalMargin, RenderSize.Width, height));
        }
    }

    public double VerticalMargin => (double)GetValue(VerticalMarginProperty);

    public override double TextBaselineY
    {
        get
        {
            if (_components[3] != null)
            {
                return _components[3].Baseline;
            }

            return 0.0;
        }
    }

    public override double EffectiveBaselineY => 0.0;

    public override double EffectiveScriptBaselineY => 0.0;

    static HorizontalFence()
    {
        var metadata = new FrameworkPropertyMetadata();
        metadata.DefaultValue = 0.0;
        metadata.AffectsMeasure = true;
        metadata.AffectsParentMeasure = true;
        VerticalMarginProperty = DependencyProperty.Register("VerticalMargin", typeof(double), typeof(HorizontalFence), metadata);
    }

    private HorizontalFence()
    {
    }

    public HorizontalFence(char fenceChar)
        : this(new char[1] { fenceChar })
    {
    }

    public HorizontalFence(char fenceChar, bool stretchable, bool reverseCoordinates)
        : this(new char[1] { fenceChar }, stretchable, reverseCoordinates)
    {
    }

    public HorizontalFence(char[] componentChars)
        : this(componentChars, stretchable: true, reverseCoordinates: false)
    {
    }

    public HorizontalFence(char[] componentChars, bool stretchable, bool reverseCoordinates)
        : base(componentChars)
    {
        _stretchable = stretchable;
        _reverseCoordinates = reverseCoordinates;
        UpdateSizeProperties();
    }

    private void UpdateSizeProperties()
    {
        SingleSize = ((!_reverseCoordinates) ? new Size(Single.Width - (SingleGap.Left + SingleGap.Right), Single.Extent) : new Size(Single.Extent - (SingleGap.Top + SingleGap.Bottom), Single.Width));
        if (IsComposable)
        {
            if (!_reverseCoordinates)
            {
                LeftSize = new Size(double.IsPositiveInfinity(LeftGap.Left) ? 0.0 : (Left.Width - (LeftGap.Left + LeftGap.Right)), Left.Extent);
                MiddleSize = new Size(Middle.Width - (MiddleGap.Left + MiddleGap.Right), Middle.Extent);
                RightSize = new Size(double.IsPositiveInfinity(RightGap.Left) ? 0.0 : (Right.Width - (RightGap.Left + RightGap.Right)), Right.Extent);
            }
            else
            {
                LeftSize = new Size(double.IsPositiveInfinity(LeftGap.Top) ? 0.0 : (Left.Extent - (LeftGap.Top + LeftGap.Bottom)), Left.Width);
                MiddleSize = new Size(Middle.Extent - (MiddleGap.Top + MiddleGap.Bottom), Middle.Width);
                RightSize = new Size(double.IsPositiveInfinity(RightGap.Top) ? 0.0 : (Right.Extent - (RightGap.Top + RightGap.Bottom)), Right.Width);
            }
        }
    }

    protected override void ReformatComponents()
    {
        base.ReformatComponents();
        UpdateSizeProperties();
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (!_isFormatValid)
        {
            ReformatComponents();
        }
        if (!IsComposable && _stretchable)
        {
            double height = !_geometry.IsEmpty() ? _geometry.Bounds.Height : 0.0;
            return new Size(Math.Min(9999.0, constraint.Width), height + VerticalMargin * 2.0);
        }
        double width = ContentSize.Width;
        Size result;
        if (!IsComposable || width <= SingleSize.Width)
        {
            _nSegmentsToUse = 1;
            result = SingleSize;
        }
        else if (width <= LeftSize.Width + RightSize.Width)
        {
            _nSegmentsToUse = 2;
            result = new Size(LeftSize.Width + RightSize.Width, Math.Max(LeftSize.Height, RightSize.Height));
        }
        else
        {
            double maxHeight;
            if (!_reverseCoordinates)
            {
                maxHeight = Math.Max(Left.Height, Math.Max(Middle.Height, Right.Height));
            }
            else
            {
                maxHeight = Math.Max(Left.Width, Math.Max(Middle.Width, Right.Width));
            }
            double remaining = ContentSize.Width - (LeftSize.Width + RightSize.Width);
            int middleCount = (int)Math.Ceiling(remaining / MiddleSize.Width);
            _nSegmentsToUse = 2 + middleCount;
            result = new Size(ContentSize.Width, maxHeight);
        }
        FireMeasureOverideCompleted();
        return result;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the existing form puts method-level loc before Mathcad's count/top/RenderSize/Bounds/loop locals; scoping the post-stretch path in an else block still creates extra Size/float locals and the top ternary branches opposite to Mathcad; removing the special-branch Size local places count at slot 0, but the top condition branch remains opposite and the tail has more locals than Mathcad. Mathcad orders count, top, Size, Bounds Rect, loop index, loc, then num6/rect/second loop index.")]
    protected override void OnRender(DrawingContext dc) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void DrawAndIncrementX(DrawingContext dc, FormattedText text, GlyphGap gap, ref Point loc)
    {
        if (!_reverseCoordinates)
        {
            loc.X -= gap.Left;
            dc.DrawText(text, loc);
            loc.X += text.Width - gap.Right;
        }
        else
        {
            loc.X -= gap.Top;
            DrawRotatedText(dc, text, loc);
            loc.X += text.Extent - gap.Bottom;
        }
    }

    private static void DrawRotatedText(DrawingContext dc, FormattedText text, Point loc)
    {
        var identity = Matrix.Identity;
        identity.Translate(-loc.X, -loc.Y);
        identity.Rotate(-90.0);
        identity.Translate(0.0, text.Width);
        identity.Translate(loc.X, loc.Y);
        dc.PushTransform(new MatrixTransform(identity));
        dc.DrawText(text, loc);
        dc.Pop();
    }

    internal override HitTestResult GetNodeAtPoint(Point hitPoint) => null;

    public override object Clone()
    {
        var clone = new HorizontalFence();
        Clone(clone);
        clone.SingleSize = SingleSize;
        clone.LeftSize = LeftSize;
        clone.MiddleSize = MiddleSize;
        clone.RightSize = RightSize;
        return clone;
    }

    public static HorizontalFence CreateLowerAngleBracket() => new HorizontalFence('⟨', stretchable: false, reverseCoordinates: true);

    public static HorizontalFence CreateUpperAngleBracket() => new HorizontalFence('⟩', stretchable: false, reverseCoordinates: true);

    public static HorizontalFence CreateRightwardsArrow() => new HorizontalFence(new char[4] { ' ', '―', '→', '→' });
}
