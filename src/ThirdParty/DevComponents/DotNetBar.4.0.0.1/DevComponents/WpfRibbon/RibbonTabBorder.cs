#nullable disable
using System;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonTabBorder
{
    [MirrorVerified("Release IL")]
    public RibbonTabBorder() { }

    [MirrorVerified("Release IL")]
    private static bool IsThicknessValid(object value) => LayoutHelpers.IsThicknessValid(value);

    [MirrorVerified("Release IL")]
    private static void OnTabClassChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((RibbonTabBorder)d).UpdateVisualState();

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PaddingProperty;

    [MirrorVerified("Release IL")]
    public Thickness Padding { get => (Thickness)base.GetValue(PaddingProperty); set => base.SetValue(PaddingProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BackgroundProperty;

    [MirrorVerified("Release IL")]
    public Brush Background { get => (Brush)base.GetValue(BackgroundProperty); set => base.SetValue(BackgroundProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderBrush { get => (Brush)base.GetValue(BorderBrushProperty); set => base.SetValue(BorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderInnerBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderInnerBrush { get => (Brush)base.GetValue(BorderInnerBrushProperty); set => base.SetValue(BorderInnerBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderOuterBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderOuterBrush { get => (Brush)base.GetValue(BorderOuterBrushProperty); set => base.SetValue(BorderOuterBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ColorClassProperty;

    [MirrorVerified("Release IL")]
    public string ColorClass { get => (string)base.GetValue(ColorClassProperty); set => base.SetValue(ColorClassProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TabStateProperty;

    [MirrorVerified("Release IL")]
    public eRibbonTabRenderingState TabState { get => (eRibbonTabRenderingState)base.GetValue(TabStateProperty); set => base.SetValue(TabStateProperty, value); }

    [MirrorVerified("Release IL")]
    internal bool Animation { get => m_Animation; set => m_Animation = value; }

    partial class RenderOverlayBrushes
    {
        [MirrorVerified("Release IL")]
        public RenderOverlayBrushes() { }
    }

    private int m_CornerSize = 3;

    private StreamGeometry m_SelectedBackgroundGeometry;

    private StreamGeometry m_SelectedBorderGeometry;

    private StreamGeometry m_SelectedBorderInnerGeometry;

    private StreamGeometry m_BackgroundGeometry;

    private StreamGeometry m_BorderGeometry;

    private StreamGeometry m_BorderInnerGeometry;

    private StreamGeometry m_BorderOuterGeometry;

    private bool m_Animation = true;

    private const double FadeDuration = 0.2;

    private RenderOverlayBrushes m_RenderBrushes;

    private double m_SizeReducedFactor;

    private Brush m_SeparatorBrush;

    private Pen m_SeparatorPen;

    private object m_ResourceAccessLock = new object();

    private bool AnimationEnabled
    {
        get
        {
            if (SystemParameters.PowerLineStatus == PowerLineStatus.Online && SystemParameters.ClientAreaAnimation && RenderCapability.Tier > 0)
            {
                if (IsEnabled)
                {
                    return m_Animation;
                }
                return false;
            }
            return false;
        }
    }

    static RibbonTabBorder()
    {
        PaddingProperty = DependencyProperty.Register("Padding", typeof(Thickness), typeof(RibbonTabBorder), new FrameworkPropertyMetadata(new Thickness(10.0, 0.0, 10.0, 0.0), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(RibbonTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BorderInnerBrushProperty = DependencyProperty.Register("BorderInnerBrush", typeof(Brush), typeof(RibbonTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BorderOuterBrushProperty = DependencyProperty.Register("BorderOuterBrush", typeof(Brush), typeof(RibbonTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BackgroundProperty = Panel.BackgroundProperty.AddOwner(typeof(RibbonTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        TabStateProperty = DependencyProperty.Register("TabState", typeof(eRibbonTabRenderingState), typeof(RibbonTabBorder), new FrameworkPropertyMetadata(eRibbonTabRenderingState.Normal, FrameworkPropertyMetadataOptions.AffectsRender, OnTabStateChanged));
        ColorClassProperty = DependencyProperty.Register("ColorClass", typeof(string), typeof(RibbonTabBorder), new FrameworkPropertyMetadata(RibbonColors.RibbonTabClass, FrameworkPropertyMetadataOptions.AffectsRender, OnTabClassChanged));
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        eRibbonTabRenderingState tabState = TabState;
        StreamGeometry streamGeometry = m_BackgroundGeometry;
        StreamGeometry streamGeometry2 = m_BorderGeometry;
        StreamGeometry streamGeometry3 = m_BorderInnerGeometry;
        if (tabState == eRibbonTabRenderingState.Selected || tabState == eRibbonTabRenderingState.HoverSelected)
        {
            streamGeometry = m_SelectedBackgroundGeometry;
            streamGeometry2 = m_SelectedBorderGeometry;
            streamGeometry3 = m_SelectedBorderInnerGeometry;
        }
        RenderOverlayBrushes renderOverlayBrushes = GetRenderOverlayBrushes();
        Brush brush = null;
        if (streamGeometry != null)
        {
            brush = Background;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, streamGeometry);
            }
            if (renderOverlayBrushes != null && renderOverlayBrushes.Background != null)
            {
                brush = renderOverlayBrushes.Background;
                dc.DrawGeometry(brush, null, streamGeometry);
            }
        }
        if (m_BorderOuterGeometry != null)
        {
            brush = BorderOuterBrush;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, m_BorderOuterGeometry);
            }
            if (renderOverlayBrushes != null && renderOverlayBrushes.BorderOuterBrush != null)
            {
                brush = renderOverlayBrushes.BorderOuterBrush;
                dc.DrawGeometry(brush, null, m_BorderOuterGeometry);
            }
        }
        if (streamGeometry3 != null)
        {
            brush = BorderInnerBrush;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, streamGeometry3);
            }
            if (renderOverlayBrushes != null && renderOverlayBrushes.BorderInnerBrush != null)
            {
                brush = renderOverlayBrushes.BorderInnerBrush;
                dc.DrawGeometry(brush, null, streamGeometry3);
            }
        }
        if (streamGeometry2 != null)
        {
            brush = BorderBrush;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, streamGeometry2);
            }
            if (renderOverlayBrushes != null && renderOverlayBrushes.BorderBrush != null)
            {
                brush = renderOverlayBrushes.BorderBrush;
                dc.DrawGeometry(brush, null, streamGeometry2);
            }
        }
        if (m_SizeReducedFactor > 0.0 && m_SizeReducedFactor < 0.8)
        {
            Pen separatorPen = GetSeparatorPen();
            if (separatorPen != null)
            {
                dc.DrawLine(separatorPen, new Point(DesiredSize.Width - 1.5, 0.0), new Point(DesiredSize.Width - 1.5, DesiredSize.Height + 3.0));
            }
        }
    }

    private Pen GetSeparatorPen()
    {
        if (m_SeparatorPen != null)
        {
            return m_SeparatorPen;
        }
        if (m_SeparatorBrush == null)
        {
            m_SeparatorBrush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.RibbonTabSeparator)) as Brush;
        }
        if (m_SeparatorBrush == null)
        {
            return null;
        }
        m_SeparatorPen = new Pen(m_SeparatorBrush, 1.0);
        return m_SeparatorPen;
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad initializes the Size result with newobj plus stloc; Roslyn emits an in-place ctor call for the new Size(...) local (first difference at #1)")]
    protected override Size MeasureOverride(Size constraint) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private Rect GetInnerRect(Rect r)
    {
        r.Inflate(-1.0, 0.0);
        r.Offset(0.0, 1.0);
        r.Height--;
        return r;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        m_SelectedBackgroundGeometry = null;
        m_SelectedBorderGeometry = null;
        m_SelectedBorderInnerGeometry = null;
        m_BackgroundGeometry = null;
        m_BorderGeometry = null;
        m_BorderInnerGeometry = null;
        Rect bounds = new Rect(finalSize);
        bounds.Inflate((double)(-m_CornerSize), 0.0);
        if (LayoutHelpers.IsZero(finalSize.Width) || LayoutHelpers.IsZero(finalSize.Height) || LayoutHelpers.GreaterThan(0.0, bounds.Width))
        {
            return finalSize;
        }
        CornerRadius rad = new CornerRadius(m_CornerSize, m_CornerSize, m_CornerSize - 1, m_CornerSize - 1);
        m_SelectedBackgroundGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx = m_SelectedBackgroundGeometry.Open())
        {
            Rect innerRect = GetInnerRect(bounds);
            CreateTabGeometry(ctx, innerRect, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: false), isBorder: false);
        }
        m_SelectedBorderGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx2 = m_SelectedBorderGeometry.Open())
        {
            CreateTabGeometry(ctx2, bounds, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
            Rect innerRect2 = GetInnerRect(bounds);
            CreateTabGeometry(ctx2, innerRect2, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
        }
        m_SelectedBorderInnerGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx3 = m_SelectedBorderInnerGeometry.Open())
        {
            Rect borderRect = bounds;
            borderRect.Inflate(-1.0, -1.0);
            CreateTabGeometry(ctx3, borderRect, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
            Rect innerRect3 = GetInnerRect(borderRect);
            CreateTabGeometry(ctx3, innerRect3, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
        }
        rad = new CornerRadius(m_CornerSize, m_CornerSize, 0.0, 0.0);
        m_BackgroundGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx4 = m_BackgroundGeometry.Open())
        {
            Rect innerRect4 = GetInnerRect(bounds);
            CreateTabGeometry(ctx4, innerRect4, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: false), isBorder: false);
        }
        m_BorderGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx5 = m_BorderGeometry.Open())
        {
            CreateTabGeometry(ctx5, bounds, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
            Rect innerRect5 = GetInnerRect(bounds);
            CreateTabGeometry(ctx5, innerRect5, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
        }
        m_BorderOuterGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx6 = m_BorderOuterGeometry.Open())
        {
            Rect innerRect = bounds;
            innerRect.Inflate(1.0, 0.0);
            CreateTabGeometry(ctx6, innerRect, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
            Rect innerRect6 = GetInnerRect(innerRect);
            CreateTabGeometry(ctx6, innerRect6, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
        }
        m_BorderInnerGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx7 = m_BorderInnerGeometry.Open())
        {
            Rect outerRect = bounds;
            outerRect.Inflate(-1.0, -1.0);
            CreateTabGeometry(ctx7, outerRect, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
            Rect innerRect7 = GetInnerRect(outerRect);
            CreateTabGeometry(ctx7, innerRect7, new LayoutHelpers.RadiusDescription(rad, new Thickness(1.0), isOutterBorder: true), isBorder: false);
        }
        UIElement child = Child;
        if (child != null)
        {
            bounds.Inflate(-2.0, (double)(-m_CornerSize));
            _ = Padding;
            Size desiredSize = child.DesiredSize;
            if (LayoutHelpers.GreaterThan(bounds.Width, desiredSize.Width))
            {
                double num = (bounds.Width - desiredSize.Width) / 2.0;
                bounds.X += num;
                bounds.Width = desiredSize.Width;
            }
            child.Arrange(bounds);
        }
        return finalSize;
    }

    private void CreateTabGeometry(StreamGeometryContext ctx, Rect rect, LayoutHelpers.RadiusDescription rd, bool isBorder)
    {
        Point point = new Point(rect.X, rect.Y + rd.TopLeft.Y);
        Point point2 = new Point(rect.X + rd.TopLeft.X, rect.Y);
        Point point3 = new Point(rect.Right - rd.TopRight.X, rect.Y);
        Point point4 = new Point(rect.Right, rect.Y + rd.TopRight.Y);
        Point point5 = new Point(rect.Right, rect.Bottom - rd.BottomRight.Y);
        Point point6 = new Point(rect.Right + rd.BottomRight.X, rect.Bottom);
        Point val = new Point(rect.X - rd.BottomLeft.X, rect.Bottom);
        Point point7 = new Point(rect.X, rect.Bottom - rd.BottomLeft.Y);
        if (point.Y > val.Y)
        {
            point.Y = rect.Y + rect.Height / 2.0;
            point7.Y = point.Y;
        }
        if (point2.X > point3.X)
        {
            point2.X = rect.X + rect.Width / 2.0;
            point3.X = point2.X;
        }
        if (point4.Y > point5.Y)
        {
            point4.Y = rect.Y + rect.Height / 2.0;
            point5.Y = point4.Y;
        }
        if (val.X > point6.X)
        {
            val.X = rect.X + rect.Width / 2.0;
            point6.X = val.X;
        }
        if (isBorder)
        {
            ctx.BeginFigure(val, isFilled: false, isClosed: false);
        }
        else
        {
            ctx.BeginFigure(val, isFilled: true, isClosed: true);
        }
        Size size = new Size(Math.Max(0.0, rect.X - val.X), Math.Max(0.0, rect.Bottom - point7.Y));
        if (!LayoutHelpers.IsZero(size))
        {
            ctx.ArcTo(point7, size, 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(point, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(point2.X - rect.X, 0.0), Math.Max(0.0, point.Y - rect.Y));
        if (!LayoutHelpers.IsZero(size))
        {
            ctx.ArcTo(point2, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(point3, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, rect.Right - point3.X), Math.Max(0.0, point4.Y - rect.Y));
        if (!LayoutHelpers.IsZero(size))
        {
            ctx.ArcTo(point4, size, 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
        }
        ctx.LineTo(point5, isStroked: true, isSmoothJoin: false);
        size = new Size(Math.Max(0.0, point6.X - rect.Right), Math.Max(0.0, rect.Bottom - point5.Y));
        if (!LayoutHelpers.IsZero(size))
        {
            ctx.ArcTo(point6, size, 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: false);
        }
        if (!isBorder)
        {
            ctx.LineTo(val, isStroked: true, isSmoothJoin: false);
        }
    }

    protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
    {
        HitTestResult hitTestResult = base.HitTestCore(hitTestParameters);
        if (hitTestResult == null)
        {
            Point hitPoint = hitTestParameters.HitPoint;
            if (hitPoint.X >= 0.0)
            {
                hitPoint = hitTestParameters.HitPoint;
                if (hitPoint.Y >= 0.0)
                {
                    hitPoint = hitTestParameters.HitPoint;
                    double x = hitPoint.X;
                    Size renderSize = RenderSize;
                    if (x <= renderSize.Width)
                    {
                        hitPoint = hitTestParameters.HitPoint;
                        double y = hitPoint.Y;
                        renderSize = RenderSize;
                        if (y < renderSize.Height)
                        {
                            hitTestResult = new PointHitTestResult(this, hitTestParameters.HitPoint);
                        }
                    }
                }
            }
        }
        return hitTestResult;
    }

    private static void OnTabStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        RibbonTabBorder ribbonTabBorder = (RibbonTabBorder)d;
        eRibbonTabRenderingState oldState = (eRibbonTabRenderingState)e.OldValue;
        eRibbonTabRenderingState newState = (eRibbonTabRenderingState)e.NewValue;
        ribbonTabBorder.UpdateOverlay(oldState, newState);
        ribbonTabBorder.UpdateVisualState();
    }

    private void UpdateOverlay(eRibbonTabRenderingState oldState, eRibbonTabRenderingState newState)
    {
        if (newState == eRibbonTabRenderingState.Hover || (oldState == eRibbonTabRenderingState.Hover && newState == eRibbonTabRenderingState.Normal))
        {
            CreateRendererOverlayBrushes(eRibbonTabRenderingState.Hover);
        }
        else if (newState == eRibbonTabRenderingState.HoverSelected || (oldState == eRibbonTabRenderingState.HoverSelected && newState == eRibbonTabRenderingState.Selected))
        {
            CreateRendererOverlayBrushes(eRibbonTabRenderingState.HoverSelected);
        }
        else
        {
            DestroyRendererOverlayBrushes();
        }
    }

    private void UpdateVisualState()
    {
        string colorClass = ColorClass;
        if (colorClass == "")
        {
            Background = null;
            BorderBrush = null;
            BorderInnerBrush = null;
            BorderOuterBrush = null;
            InvalidateVisual();
            return;
        }
        eRibbonTabRenderingState renderingState = TabState;
        if (AnimationEnabled)
        {
            if (renderingState == eRibbonTabRenderingState.Hover)
            {
                renderingState = eRibbonTabRenderingState.Normal;
            }
            else if (renderingState == eRibbonTabRenderingState.HoverSelected)
            {
                renderingState = eRibbonTabRenderingState.Selected;
            }
        }
        string text = colorClass + GetStateKey(renderingState);
        SetValue(BackgroundProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.Background)).ProvideValue(null));
        SetValue(BorderBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.Border)).ProvideValue(null));
        SetValue(BorderInnerBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.BorderInner)).ProvideValue(null));
        SetValue(BorderOuterBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.BorderOuter)).ProvideValue(null));
        m_SeparatorPen = null;
        m_SeparatorBrush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.RibbonTabSeparator)) as Brush;
        if (AnimationEnabled && (TabState == eRibbonTabRenderingState.Hover || TabState == eRibbonTabRenderingState.HoverSelected))
        {
            RenderOverlayBrushes renderOverlayBrushes = GetRenderOverlayBrushes();
            if (renderOverlayBrushes != null)
            {
                Duration duration = new Duration(TimeSpan.FromSeconds(0.2));
                DoubleAnimation animation = new DoubleAnimation(0.3, 1.0, duration);
                renderOverlayBrushes.BeginAnimation(animation);
            }
        }
        else if (AnimationEnabled && (TabState == eRibbonTabRenderingState.Normal || TabState == eRibbonTabRenderingState.Selected))
        {
            RenderOverlayBrushes renderOverlayBrushes2 = GetRenderOverlayBrushes();
            if (renderOverlayBrushes2 != null)
            {
                Duration duration2 = new Duration(TimeSpan.FromSeconds(0.2));
                DoubleAnimation animation2 = new DoubleAnimation(1.0, 0.0, duration2);
                renderOverlayBrushes2.BeginAnimation(animation2);
            }
        }
        else
        {
            InvalidateVisual();
        }
    }

    private string GetStateKey(eRibbonTabRenderingState renderingState)
    {
        switch (renderingState)
        {
            case eRibbonTabRenderingState.Normal:
                return RibbonTabStateColorKeys.Normal;
            case eRibbonTabRenderingState.Selected:
                return RibbonTabStateColorKeys.Selected;
            case eRibbonTabRenderingState.Hover:
                return RibbonTabStateColorKeys.Hover;
            case eRibbonTabRenderingState.HoverSelected:
                return RibbonTabStateColorKeys.HoverSelected;
            case eRibbonTabRenderingState.Focused:
                return RibbonTabStateColorKeys.Focused;
            default:
                return RibbonTabStateColorKeys.Normal;
        }
    }

    private RenderOverlayBrushes GetRenderOverlayBrushes()
    {
        if (!IsEnabled || !AnimationEnabled)
        {
            return null;
        }
        return m_RenderBrushes;
    }

    private void DestroyRendererOverlayBrushes()
    {
        lock (m_ResourceAccessLock)
        {
            m_RenderBrushes = null;
        }
    }

    private void CreateRendererOverlayBrushes(eRibbonTabRenderingState renderingState)
    {
        lock (m_ResourceAccessLock)
        {
            m_RenderBrushes = new RenderOverlayBrushes();
            string colorClass = ColorClass;
            if (colorClass != "")
            {
                string text = colorClass + GetStateKey(renderingState);
                Brush brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.Background)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.Background = brush.Clone();
                }
                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.Border)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.BorderBrush = brush.Clone();
                }
                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.BorderInner)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.BorderInnerBrush = brush.Clone();
                }
                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonTabPartColorKeys.BorderOuter)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.BorderOuterBrush = brush.Clone();
                }
            }
        }
    }

    partial class RenderOverlayBrushes
    {
        public Brush Background;

        public Brush BorderBrush;

        public Brush BorderInnerBrush;

        public Brush BorderOuterBrush;

        internal void BeginAnimation(DoubleAnimation animation1)
        {
            if (Background != null)
            {
                Background.BeginAnimation(Brush.OpacityProperty, animation1);
            }
            if (BorderBrush != null)
            {
                BorderBrush.BeginAnimation(Brush.OpacityProperty, animation1);
            }
            if (BorderInnerBrush != null)
            {
                BorderInnerBrush.BeginAnimation(Brush.OpacityProperty, animation1);
            }
            if (BorderOuterBrush != null)
            {
                BorderOuterBrush.BeginAnimation(Brush.OpacityProperty, animation1);
            }
        }
    }
}
