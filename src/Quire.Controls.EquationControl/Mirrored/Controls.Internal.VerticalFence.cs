using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Quire.EquationEditor.View;

namespace Quire.Controls.Internal;

internal partial class VerticalFence
{
    protected double _glyphGap;

    public override IVisualMathNode this[int index]
    {
        get => null;
        set
        {
        }
    }

    public FormattedText Top => _components[0];

    public FormattedText Bottom => _components[2];

    public new Rect ScreenBounds
    {
        get
        {
            var topLeft = PointToScreen(new Point(0.0, 0.0));
            var bottomRight = PointToScreen(new Point(ActualWidth, ActualHeight));
            return new Rect(topLeft, bottomRight);
        }
    }

    public override Rect ScreenInkBounds => ScreenBounds;

    public new Point ScreenCenterPoint
    {
        get
        {
            var point = new Point(ActualWidth / 2.0, ActualHeight / 2.0);
            return PointToScreen(point);
        }
    }

    public new bool ShowOperatorOnlyWhenActive
    {
        get => false;
        set
        {
        }
    }

    public new bool HideSubTreeFromClicks
    {
        get => false;
        set
        {
        }
    }

    public new bool HideFromClicks
    {
        get => false;
        set
        {
        }
    }

    public new bool IsValid
    {
        get => true;
        set
        {
        }
    }

    public override double TextBaselineY => 0.0;

    public override Geometry Geometry
    {
        get
        {
            return new RectangleGeometry(new Rect(0.0, 0.0, _geometry.Bounds.Width, _geometry.Bounds.Height));
        }
    }

    public VerticalFence(char fenceChar)
        : this(new char[] { fenceChar })
    {
    }

    public VerticalFence(char[] componentChars)
        : base(componentChars)
    {
        UpdateGlyphGap();
    }

    private VerticalFence()
    {
    }

    private void UpdateGlyphGap()
    {
        if (!IsComposable)
        {
            _glyphGap = -_sgap.Top;
        }
        else
        {
            _glyphGap = -_fgap.Top;
        }
    }

    protected override void ReformatComponents()
    {
        base.ReformatComponents();
        UpdateGlyphGap();
    }

    public override object Clone()
    {
        VerticalFence clone = new VerticalFence();
        Clone(clone);
        clone._glyphGap = _glyphGap;
        return clone;
    }

    protected override void OnContextMenuOpening(ContextMenuEventArgs e)
    {
        e.Handled = true;
    }

    public static VerticalFence CreateLeftAngleBracket()
    {
        return new VerticalFence((char)10216);
    }

    public static VerticalFence CreateRightAngleBracket()
    {
        return new VerticalFence((char)10217);
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (!_isFormatValid)
        {
            ReformatComponents();
        }

        var height = ContentSize.Height;
        Size result;
        if (!IsComposable || height <= Single.Height)
        {
            _nSegmentsToUse = 1;
            result = new Size(Single.Width, height);
        }
        else if (height <= Top.Extent + Bottom.Extent)
        {
            _nSegmentsToUse = 2;
            result = new Size(Math.Max(Top.Width, Bottom.Width), height);
        }
        else
        {
            var total = Top.Extent + Middle.Extent + Bottom.Extent;
            var width = Math.Max(Top.Width, Math.Max(Middle.Width, Bottom.Width));
            if (height < total)
            {
                _nSegmentsToUse = 3;
            }
            else
            {
                var middleCount = (int)Math.Ceiling((height - total) / Middle.Extent);
                _nSegmentsToUse = 3 + middleCount;
            }

            result = new Size(width, height);
        }

        FireMeasureOverideCompleted();
        return result;
    }

    protected override void OnRender(DrawingContext dc)
    {
        var gapY = CalculateGlyphGap(Font).Y;
        var loc = new Point(0.0, gapY);
        if (_nSegmentsToUse <= 1)
        {
            var rect = new Rect(0.0, loc.Y - _glyphGap, RenderSize.Width, RenderSize.Height / 2.0);
            dc.PushClip(new RectangleGeometry(rect));
            dc.DrawText(Single, loc);
            dc.Pop();
            rect = new Rect(0.0, loc.Y - _glyphGap + RenderSize.Height / 2.0, RenderSize.Width, RenderSize.Height / 2.0);
            dc.PushClip(new RectangleGeometry(rect));
            dc.DrawText(Single, new Point(loc.X, loc.Y + RenderSize.Height - Single.Extent));
            dc.Pop();
        }
        else if (_nSegmentsToUse == 2)
        {
            var rect = new Rect(0.0, loc.Y - _glyphGap, RenderSize.Width, RenderSize.Height / 2.0);
            dc.PushClip(new RectangleGeometry(rect));
            dc.DrawText(Top, loc);
            dc.Pop();
            rect = new Rect(0.0, loc.Y - _glyphGap + RenderSize.Height / 2.0, RenderSize.Width, RenderSize.Height / 2.0);
            dc.PushClip(new RectangleGeometry(rect));
            dc.DrawText(Bottom, new Point(loc.X, loc.Y + RenderSize.Height - Bottom.Extent));
            dc.Pop();
        }
        else
        {
            DrawAndIncrementY(dc, Top, ref loc);
            var middleHeight = RenderSize.Height - Top.Extent - Bottom.Extent;
            var rect = new Rect(0.0, loc.Y - _glyphGap, RenderSize.Width, middleHeight);
            dc.PushClip(new RectangleGeometry(rect));
            var count = (int)Math.Ceiling(middleHeight / Middle.Extent);
            var middleLoc = loc;
            for (var i = 0; i < count; i++)
            {
                DrawAndIncrementY(dc, Middle, ref middleLoc);
            }

            loc.Y += middleHeight;
            dc.Pop();
            DrawAndIncrementY(dc, Bottom, ref loc);
        }
    }

    public static VerticalFence CreateLeftParen() => new VerticalFence(new char[4] { '⎛', '⎜', '⎝', '(' });

    public static VerticalFence CreateRightParen() => new VerticalFence(new char[4] { '⎞', '⎟', '⎠', ')' });

    public static VerticalFence CreateLeftBracket() => new VerticalFence(new char[4] { '⎡', '⎢', '⎣', '[' });

    public static VerticalFence CreateRightBracket() => new VerticalFence(new char[4] { '⎤', '⎥', '⎦', ']' });

    public static VerticalFence CreateVerticalLine() => new VerticalFence(new char[4] { '|', '|', '|', '|' });

    public static VerticalFence CreateDoubleVerticalLine() => new VerticalFence(new char[4] { '‖', '‖', '‖', '‖' });

    public static VerticalFence CreateIntegralSymbol() => new VerticalFence(new char[4] { '⌠', '⎮', '⌡', '∫' });

    public static VerticalFence CreateProgramSymbol() => new VerticalFence(new char[4] { '｜', '｜', '｜', '｜' });
}
