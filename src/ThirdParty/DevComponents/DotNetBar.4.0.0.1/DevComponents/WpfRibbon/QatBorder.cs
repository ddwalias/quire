#nullable disable
using System.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class QatBorder
{
    [MirrorVerified("Release IL")]
    private static bool IsZero(double value) => Math.Abs(value) < 2.220446049250313E-15;

    [MirrorVerified("Release IL")]
    public QatBorder() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BackgroundProperty;

    [MirrorVerified("Release IL")]
    public Brush Background { get => (Brush)base.GetValue(BackgroundProperty); set => base.SetValue(BackgroundProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderBrush { get => (Brush)base.GetValue(BorderBrushProperty); set => base.SetValue(BorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LightBorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush LightBorderBrush { get => (Brush)base.GetValue(LightBorderBrushProperty); set => base.SetValue(LightBorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderThicknessProperty;

    [MirrorVerified("Release IL")]
    public Thickness BorderThickness { get => (Thickness)base.GetValue(BorderThicknessProperty); set => base.SetValue(BorderThicknessProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PaddingProperty;

    [MirrorVerified("Release IL")]
    public Thickness Padding { get => (Thickness)base.GetValue(PaddingProperty); set => base.SetValue(PaddingProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsBorderVisibleProperty;

    [MirrorVerified("Release IL")]
    public bool IsBorderVisible { get => (bool)base.GetValue(IsBorderVisibleProperty); set => base.SetValue(IsBorderVisibleProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsBackgroundVisibleProperty;

    [MirrorVerified("Release IL")]
    public bool IsBackgroundVisible { get => (bool)base.GetValue(IsBackgroundVisibleProperty); set => base.SetValue(IsBackgroundVisibleProperty, value); }

    private StreamGeometry m_BackgroundGeometry;

    private StreamGeometry m_BorderGeometry;

    private StreamGeometry m_LightBorderGeometry;

    private const int ArcWidth = 12;

    private bool RendersBorder
    {
        get
        {
            if (IsBorderVisible && Child is QatPanel { HasOnlyCustomizeItem: not false })
            {
                return false;
            }
            return IsBorderVisible;
        }
    }

    static QatBorder()
    {
        BorderThicknessProperty = DependencyProperty.Register("BorderThickness", typeof(Thickness), typeof(QatBorder), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        PaddingProperty = DependencyProperty.Register("Padding", typeof(Thickness), typeof(QatBorder), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(QatBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BackgroundProperty = Panel.BackgroundProperty.AddOwner(typeof(QatBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        LightBorderBrushProperty = DependencyProperty.Register("LightBorderBrush", typeof(Brush), typeof(QatBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        IsBorderVisibleProperty = DependencyProperty.Register("IsBorderVisible", typeof(bool), typeof(QatBorder), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.AffectsParentArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        IsBackgroundVisibleProperty = DependencyProperty.Register("IsBackgroundVisible", typeof(bool), typeof(QatBorder), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
    }

    private static bool IsThicknessValid(object value)
    {
        Thickness thickness = (Thickness)value;
        if (thickness.Left >= 0.0 && thickness.Right >= 0.0 && thickness.Top >= 0.0 && thickness.Bottom >= 0.0)
        {
            if (double.IsNaN(thickness.Left) || double.IsNaN(thickness.Right) || double.IsNaN(thickness.Top) || double.IsNaN(thickness.Bottom))
            {
                return false;
            }
            if (double.IsPositiveInfinity(thickness.Left) || double.IsPositiveInfinity(thickness.Right) || double.IsPositiveInfinity(thickness.Top) || double.IsPositiveInfinity(thickness.Bottom))
            {
                return false;
            }
            if (!double.IsNegativeInfinity(thickness.Left) && !double.IsNegativeInfinity(thickness.Right) && !double.IsNegativeInfinity(thickness.Top) && !double.IsNegativeInfinity(thickness.Bottom))
            {
                return true;
            }
        }
        return false;
    }

    protected override Size MeasureOverride(Size constraint)
    {
        UIElement child = Child;
        if (!RendersBorder)
        {
            child.Measure(constraint);
            return child.DesiredSize;
        }
        Size borderSize = GetThicknessSize(BorderThickness);
        Size paddingSize = GetThicknessSize(Padding);
        if (child != null)
        {
            Size result = new Size(paddingSize.Width + ArcWidth + 2.0, paddingSize.Height);
            Size availableSize = new Size(Math.Max(0.0, (double)(constraint.Width - result.Width)), Math.Max(0.0, (double)(constraint.Height - result.Height)));
            child.Measure(availableSize);
            Size desiredSize = child.DesiredSize;
            result.Width = desiredSize.Width + result.Width;
            result.Height = desiredSize.Height + result.Height;
            return result;
        }
        return new Size(borderSize.Width + paddingSize.Width, borderSize.Height + paddingSize.Height);
    }

    private QatCustomizeButton GetQatCustomizeButton()
    {
        if (Child is QatPanel)
        {
            QatPanel qatPanel = Child as QatPanel;
            for (int i = qatPanel.Children.Count - 1; i >= 0; i--)
            {
                if (qatPanel.Children[i] is QatCustomizeButton)
                {
                    return qatPanel.Children[i] as QatCustomizeButton;
                }
                if (qatPanel.Children[i].Visibility == Visibility.Visible)
                {
                    break;
                }
            }
        }
        return null;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        UIElement child = Child;
        if (!RendersBorder)
        {
            if (child != null)
            {
                child.Arrange(new Rect(finalSize));
            }
            return finalSize;
        }
        Thickness borderThickness = BorderThickness;
        Rect bounds = new Rect(finalSize);
        Rect rect = DeflateRect(bounds, borderThickness);
        rect.Inflate(0.0, -1.0);
        rect.X += 0.5;
        rect.Width -= 0.5;
        if (child != null)
        {
            int leftOffset = 7;
            Rect childBounds = new Rect(bounds.X + (double)leftOffset, bounds.Y, bounds.Width - (double)leftOffset, bounds.Height);
            child.Arrange(DeflateRect(childBounds, Padding));
        }
        QatCustomizeButton customizeButton = GetQatCustomizeButton();
        if (customizeButton != null)
        {
            rect.Width -= customizeButton.DesiredSize.Width;
            bounds.Width -= customizeButton.DesiredSize.Width;
        }
        _ = BorderBrush;
        _ = LightBorderBrush;
        if (!IsZero(rect.Width) && !IsZero(rect.Height))
        {
            m_BackgroundGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx = m_BackgroundGeometry.Open())
            {
                CreateGeometry(ctx, rect);
            }
            m_BackgroundGeometry.Freeze();
        }
        else
        {
            m_BackgroundGeometry = null;
        }
        if (!IsZero(bounds.Width) && !IsZero(bounds.Height) && !bounds.IsEmpty)
        {
            if (LightBorderBrush != null)
            {
                m_LightBorderGeometry = new StreamGeometry();
                using (StreamGeometryContext ctx2 = m_LightBorderGeometry.Open())
                {
                    Rect lightRect = bounds;
                    lightRect.X--;
                    lightRect.Width += 1.5;
                    CreateGeometry(ctx2, lightRect);
                }
                m_LightBorderGeometry.Freeze();
                bounds.Inflate(0.0, -1.0);
            }
            else
            {
                m_LightBorderGeometry = null;
            }
            m_BorderGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx3 = m_BorderGeometry.Open())
            {
                bounds.Inflate(-0.5, -0.5);
                CreateGeometry(ctx3, bounds);
            }
            m_BorderGeometry.Freeze();
            return finalSize;
        }
        m_BackgroundGeometry = null;
        m_BorderGeometry = null;
        return finalSize;
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (!RendersBorder || (Child is QatPanel && ((QatPanel)Child).IsCompleteOverflow))
        {
            return;
        }
        if (IsBackgroundVisible)
        {
            if (m_LightBorderGeometry != null && LightBorderBrush != null)
            {
                dc.DrawGeometry(LightBorderBrush, null, m_LightBorderGeometry);
            }
            if (m_BackgroundGeometry != null && Background != null)
            {
                dc.DrawGeometry(Background, null, m_BackgroundGeometry);
            }
        }
        if (m_BorderGeometry != null && BorderBrush != null)
        {
            dc.DrawGeometry(null, new Pen(BorderBrush, 1.0), m_BorderGeometry);
        }
    }

    private static void CreateGeometry(StreamGeometryContext ctx, Rect rect)
    {
        ctx.BeginFigure(rect.Location, isFilled: true, isClosed: true);
        ctx.BezierTo(rect.Location, new Point(rect.X + 10.0, rect.Y + 2.0), new Point(rect.X + 12.0, rect.Bottom - 5.0), isStroked: true, isSmoothJoin: true);
        ctx.LineTo(new Point(rect.X + 12.0, rect.Bottom), isStroked: true, isSmoothJoin: true);
        ctx.LineTo(new Point(rect.Right - 9.0, rect.Bottom), isStroked: true, isSmoothJoin: true);
        ctx.ArcTo(new Point(rect.Right - 9.0, rect.Y), new Size(52.0, rect.Height), 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: true);
        ctx.LineTo(rect.Location, isStroked: true, isSmoothJoin: true);
    }

    private static Rect DeflateRect(Rect r, Thickness thick)
    {
        return new Rect(r.Left + thick.Left, r.Top + thick.Top, Math.Max(0.0, (double)(r.Width - thick.Left - thick.Right)), Math.Max(0.0, (double)(r.Height - thick.Top - thick.Bottom)));
    }

    private static Size GetThicknessSize(Thickness t)
    {
        return new Size(t.Left + t.Right, t.Top + t.Bottom);
    }
}
