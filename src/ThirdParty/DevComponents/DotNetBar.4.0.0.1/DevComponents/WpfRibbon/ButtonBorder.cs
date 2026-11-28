#nullable disable
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ButtonBorder
{
    [MirrorVerified("Release IL")]
    private static void OnButtonClassChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ButtonBorder)d).UpdateVisualState();

    [MirrorVerified("Release IL")]
    private static bool IsThicknessValid(object value) => LayoutHelpers.IsThicknessValid(value);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty RenderBorderProperty;

    [MirrorVerified("Release IL")]
    public bool RenderBorder { get => (bool)base.GetValue(RenderBorderProperty); set => base.SetValue(RenderBorderProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ColorClassProperty;

    [MirrorVerified("Release IL")]
    public string ColorClass { get => (string)base.GetValue(ColorClassProperty); set => base.SetValue(ColorClassProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CornerRadiusProperty;

    [MirrorVerified("Release IL")]
    public CornerRadius CornerRadius { get => (CornerRadius)base.GetValue(CornerRadiusProperty); set => base.SetValue(CornerRadiusProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ButtonStateProperty;

    [MirrorVerified("Release IL")]
    public eButtonRenderingState ButtonState { get => (eButtonRenderingState)base.GetValue(ButtonStateProperty); set => base.SetValue(ButtonStateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BackgroundProperty;

    [MirrorVerified("Release IL")]
    public Brush Background { get => (Brush)base.GetValue(BackgroundProperty); set => base.SetValue(BackgroundProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TopHighlightProperty;

    [MirrorVerified("Release IL")]
    public Brush TopHighlight { get => (Brush)base.GetValue(TopHighlightProperty); set => base.SetValue(TopHighlightProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BottomHighlightProperty;

    [MirrorVerified("Release IL")]
    public Brush BottomHighlight { get => (Brush)base.GetValue(BottomHighlightProperty); set => base.SetValue(BottomHighlightProperty, value); }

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
    internal bool Animation { get => m_Animation; set => m_Animation = value; }

    private StreamGeometry m_BackgroundGeometry;

    private StreamGeometry m_BorderGeometry;

    private StreamGeometry m_LightBorderGeometry;

    private RenderOverlayBrushes m_RenderBrushes;

    private const double FadeDuration = 0.08;

    private Rect m_ExpandBounds = Rect.Empty;

    private StreamGeometry m_ExpandGeometry;

    private bool m_Animation = true;

    private Rect m_MouseOverInactiveRect = Rect.Empty;

    private static Brush InactiveMouseOverBrush;

    private object m_ResourceAccessLock = new object();

    internal Rect ExpandBounds
    {
        get => m_ExpandBounds;
        set
        {
            m_ExpandBounds = value;
            Rect slot = new Rect(RenderSize);
            slot = LayoutInformation.GetLayoutSlot(this);
            m_ExpandGeometry = null;
            if (m_ExpandBounds.Right >= slot.Right && LayoutHelpers.IsClose(m_ExpandBounds.Y, slot.Y) && m_ExpandBounds.Bottom >= slot.Bottom)
            {
                m_ExpandGeometry = new StreamGeometry();
                using (StreamGeometryContext context = m_ExpandGeometry.Open())
                {
                    context.BeginFigure(new Point(m_ExpandBounds.X - 1.0, m_ExpandBounds.Y), isFilled: true, isClosed: true);
                    context.LineTo(new Point(m_ExpandBounds.X - 1.0, m_ExpandBounds.Bottom), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(m_ExpandBounds.X, m_ExpandBounds.Bottom), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(m_ExpandBounds.X, m_ExpandBounds.Y), isStroked: false, isSmoothJoin: false);
                }

                m_ExpandGeometry.Freeze();
            }
            else if (LayoutHelpers.IsClose(m_ExpandBounds.X, slot.X) && LayoutHelpers.IsClose(m_ExpandBounds.Y, slot.Y) && m_ExpandBounds.Bottom >= slot.Bottom)
            {
                m_ExpandGeometry = new StreamGeometry();
                using (StreamGeometryContext context = m_ExpandGeometry.Open())
                {
                    context.BeginFigure(new Point(m_ExpandBounds.Right - 1.0, m_ExpandBounds.Y), isFilled: true, isClosed: true);
                    context.LineTo(new Point(m_ExpandBounds.Right - 1.0, m_ExpandBounds.Bottom), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(m_ExpandBounds.Right, m_ExpandBounds.Bottom), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(m_ExpandBounds.Right, m_ExpandBounds.Y), isStroked: false, isSmoothJoin: false);
                }

                m_ExpandGeometry.Freeze();
            }
            else if (LayoutHelpers.IsClose(m_ExpandBounds.X, slot.X) && m_ExpandBounds.Bottom >= slot.Bottom && m_ExpandBounds.Right >= slot.Right)
            {
                m_ExpandGeometry = new StreamGeometry();
                using (StreamGeometryContext context = m_ExpandGeometry.Open())
                {
                    context.BeginFigure(new Point(slot.X, m_ExpandBounds.Y - 1.0), isFilled: true, isClosed: true);
                    context.LineTo(new Point(slot.Right, m_ExpandBounds.Y - 1.0), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(slot.Right, m_ExpandBounds.Y), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(slot.X, m_ExpandBounds.Y), isStroked: false, isSmoothJoin: false);
                }

                m_ExpandGeometry.Freeze();
            }
            else if (LayoutHelpers.IsClose(m_ExpandBounds.X, slot.X) && LayoutHelpers.IsClose(m_ExpandBounds.Y, slot.Y) && m_ExpandBounds.Right >= slot.Right)
            {
                m_ExpandGeometry = new StreamGeometry();
                using (StreamGeometryContext context = m_ExpandGeometry.Open())
                {
                    context.BeginFigure(new Point(m_ExpandBounds.X, m_ExpandBounds.Bottom - 1.0), isFilled: true, isClosed: true);
                    context.LineTo(new Point(m_ExpandBounds.Right, m_ExpandBounds.Bottom - 1.0), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(m_ExpandBounds.Right, m_ExpandBounds.Bottom), isStroked: false, isSmoothJoin: false);
                    context.LineTo(new Point(m_ExpandBounds.X, m_ExpandBounds.Bottom), isStroked: false, isSmoothJoin: false);
                }

                m_ExpandGeometry.Freeze();
            }
        }
    }

    internal Rect MouseOverInactiveRect
    {
        get => m_MouseOverInactiveRect;
        set
        {
            if (m_MouseOverInactiveRect != value)
            {
                m_MouseOverInactiveRect = value;
                InvalidateVisual();
            }
        }
    }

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

    static ButtonBorder()
    {
        BorderThicknessProperty = DependencyProperty.Register("BorderThickness", typeof(Thickness), typeof(ButtonBorder), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        PaddingProperty = DependencyProperty.Register("Padding", typeof(Thickness), typeof(ButtonBorder), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(ButtonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BackgroundProperty = Panel.BackgroundProperty.AddOwner(typeof(ButtonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        LightBorderBrushProperty = DependencyProperty.Register("LightBorderBrush", typeof(Brush), typeof(ButtonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        TopHighlightProperty = DependencyProperty.Register("TopHighlight", typeof(Brush), typeof(ButtonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BottomHighlightProperty = DependencyProperty.Register("BottomHighlight", typeof(Brush), typeof(ButtonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ButtonBorder), new FrameworkPropertyMetadata(new CornerRadius(0.0), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender), IsCornerRadiusValid);
        ButtonStateProperty = DependencyProperty.Register("ButtonState", typeof(eButtonRenderingState), typeof(ButtonBorder), new FrameworkPropertyMetadata(eButtonRenderingState.Normal, FrameworkPropertyMetadataOptions.AffectsRender, OnButtonStateChanged));
        ColorClassProperty = DependencyProperty.Register("ColorClass", typeof(string), typeof(ButtonBorder), new FrameworkPropertyMetadata(RibbonColors.ButtonClass, FrameworkPropertyMetadataOptions.AffectsRender, OnButtonClassChanged));
        RenderBorderProperty = DependencyProperty.Register("RenderBorder", typeof(bool), typeof(ButtonBorder), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));
    }

    private static void OnButtonStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonBorder buttonBorder = (ButtonBorder)d;
        eButtonRenderingState oldState = (eButtonRenderingState)e.OldValue;
        eButtonRenderingState newState = (eButtonRenderingState)e.NewValue;
        buttonBorder.UpdateOverlay(oldState, newState);
        buttonBorder.UpdateVisualState();
    }

    private void UpdateOverlay(eButtonRenderingState oldState, eButtonRenderingState newState)
    {
        if (newState == eButtonRenderingState.Hover || (oldState == eButtonRenderingState.Hover && newState == eButtonRenderingState.Normal))
        {
            CreateRendererOverlayBrushes(eButtonRenderingState.Hover);
        }
        else if (newState == eButtonRenderingState.CheckedHover || (oldState == eButtonRenderingState.CheckedHover && newState == eButtonRenderingState.Checked))
        {
            CreateRendererOverlayBrushes(eButtonRenderingState.CheckedHover);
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
            TopHighlight = null;
            BorderBrush = null;
            LightBorderBrush = null;
            BottomHighlight = null;
            InvalidateVisual();
            return;
        }

        eButtonRenderingState renderingState = ButtonState;
        if (AnimationEnabled)
        {
            if (renderingState == eButtonRenderingState.Hover)
            {
                renderingState = eButtonRenderingState.Normal;
            }
            else if (renderingState == eButtonRenderingState.CheckedHover)
            {
                renderingState = eButtonRenderingState.Checked;
            }
        }

        string key = "";
        if (colorClass.EndsWith("WithBackground") && renderingState != eButtonRenderingState.Normal)
        {
            key = colorClass.Substring(0, colorClass.Length - 14) + GetStateKey(renderingState);
        }
        else
        {
            key = colorClass + GetStateKey(renderingState);
        }
        SetValue(BackgroundProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.Background)).ProvideValue(null));
        SetValue(TopHighlightProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.TopHighlight)).ProvideValue(null));
        SetValue(BottomHighlightProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.BottomHighlight)).ProvideValue(null));
        SetValue(BorderBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.Border)).ProvideValue(null));
        SetValue(LightBorderBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.BorderLight)).ProvideValue(null));
        if (AnimationEnabled && (ButtonState == eButtonRenderingState.Hover || ButtonState == eButtonRenderingState.CheckedHover))
        {
            RenderOverlayBrushes brushes = GetRenderOverlayBrushes();
            if (brushes != null)
            {
                Duration duration = new Duration(TimeSpan.FromSeconds(0.08));
                DoubleAnimation animation = new DoubleAnimation(0.3, 1.0, duration);
                brushes.BeginAnimation(animation);
            }
        }
        else if (AnimationEnabled && (ButtonState == eButtonRenderingState.Normal || ButtonState == eButtonRenderingState.Checked))
        {
            RenderOverlayBrushes brushes = GetRenderOverlayBrushes();
            if (brushes != null)
            {
                Duration duration = new Duration(TimeSpan.FromSeconds(0.08));
                DoubleAnimation animation = new DoubleAnimation(1.0, 0.0, duration);
                animation.Completed += OverlayAnimationCompleted;
                brushes.LightBorderPen = null;
                brushes.BeginAnimation(animation);
            }
        }
        else
        {
            InvalidateVisual();
        }
    }

    private void OverlayAnimationCompleted(object sender, EventArgs e)
    {
        if (ButtonState == eButtonRenderingState.Normal || ButtonState == eButtonRenderingState.Checked)
        {
            DestroyRendererOverlayBrushes();
        }
    }

    private string GetStateKey(eButtonRenderingState renderingState)
    {
        switch (renderingState)
        {
            case eButtonRenderingState.Normal:
                return ButtonStateColorKeys.Normal;
            case eButtonRenderingState.Hover:
                return ButtonStateColorKeys.Hover;
            case eButtonRenderingState.Pressed:
                return ButtonStateColorKeys.Pressed;
            case eButtonRenderingState.Checked:
                return ButtonStateColorKeys.Checked;
            case eButtonRenderingState.CheckedHover:
                return ButtonStateColorKeys.CheckedHover;
            case eButtonRenderingState.Disabled:
                return ButtonStateColorKeys.Disabled;
            case eButtonRenderingState.Expanded:
                return ButtonStateColorKeys.Expanded;
            default:
                return ButtonStateColorKeys.Normal;
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        UIElement child = Child;
        Size borderSize = new Size(2.0, 2.0);
        if (RenderBorder)
        {
            borderSize = LayoutHelpers.GetThicknessSize(BorderThickness);
            borderSize.Height += 2.0;
            borderSize.Width += 2.0;
        }

        Size paddingSize = LayoutHelpers.GetThicknessSize(Padding);
        if (child != null)
        {
            Size result = new Size(borderSize.Width + paddingSize.Width, borderSize.Height + paddingSize.Height);
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Size desiredSize = child.DesiredSize;
            result.Width = Math.Ceiling(desiredSize.Width + result.Width);
            result.Height = Math.Ceiling(desiredSize.Height + result.Height);
            return result;
        }

        return new Size(borderSize.Width + paddingSize.Width, borderSize.Height + paddingSize.Height);
    }

    protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
    {
        HitTestResult hitTestResult = base.HitTestCore(hitTestParameters);
        if (hitTestResult == null || hitTestResult.VisualHit == null)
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

    protected override Size ArrangeOverride(Size finalSize)
    {
        Thickness borderThickness = BorderThickness;
        Rect outerRect = new Rect(finalSize);
        Rect innerRect = LayoutHelpers.DeflateRect(outerRect, borderThickness);
        if (RenderBorder)
        {
            innerRect.Inflate(-1.0, -1.0);
        }

        m_BackgroundGeometry = null;
        UIElement child = Child;
        if (child != null)
        {
            Rect finalRect = LayoutHelpers.DeflateRect(innerRect, Padding);
            child.Arrange(finalRect);
        }

        innerRect = outerRect;
        if (RenderBorder)
        {
            innerRect.Inflate(-1.0, -1.0);
        }

        CornerRadius cornerRadius = CornerRadius;
        _ = BorderBrush;
        _ = LightBorderBrush;
        if (!LayoutHelpers.IsZero(innerRect.Width) && !LayoutHelpers.IsZero(innerRect.Height) && !innerRect.IsEmpty)
        {
            m_BackgroundGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx = m_BackgroundGeometry.Open())
            {
                LayoutHelpers.CreateGeometry(ctx, innerRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: false));
            }

            m_BackgroundGeometry.Freeze();
        }
        else
        {
            m_BackgroundGeometry = null;
        }

        if (!LayoutHelpers.IsZero(outerRect.Width) && !LayoutHelpers.IsZero(outerRect.Height) && !outerRect.IsEmpty)
        {
            m_BorderGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx = m_BorderGeometry.Open())
            {
                LayoutHelpers.CreateGeometry(ctx, outerRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: true));
                outerRect = LayoutHelpers.DeflateRect(outerRect, borderThickness);
                LayoutHelpers.CreateGeometry(ctx, outerRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: true));
            }

            m_BorderGeometry.Freeze();
            m_LightBorderGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx = m_LightBorderGeometry.Open())
            {
                LayoutHelpers.CreateGeometry(ctx, outerRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: false));
                outerRect.Inflate(-1.0, -1.0);
                LayoutHelpers.CreateGeometry(ctx, outerRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: true));
            }

            m_LightBorderGeometry.Freeze();
            return finalSize;
        }

        m_BackgroundGeometry = null;
        m_BorderGeometry = null;
        m_LightBorderGeometry = null;
        return finalSize;
    }

    protected override void OnRender(DrawingContext dc)
    {
        RenderOverlayBrushes overlay = GetRenderOverlayBrushes();
        Brush brush = null;
        float highlightSplit = 0.4f;
        if (m_BackgroundGeometry != null)
        {
            brush = Background;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, m_BackgroundGeometry);
            }

            if (overlay != null && overlay.Background != null)
            {
                brush = overlay.Background;
                dc.DrawGeometry(brush, null, m_BackgroundGeometry);
            }

            brush = TopHighlight;
            if (brush != null || (overlay != null && overlay.TopHighlight != null))
            {
                dc.PushClip(new RectangleGeometry(new Rect(0.0, 0.0, ActualWidth, ActualHeight * (double)highlightSplit)));
                if (brush != null)
                {
                    dc.DrawGeometry(brush, null, m_BackgroundGeometry);
                }

                if (overlay != null && overlay.TopHighlight != null)
                {
                    brush = overlay.TopHighlight;
                    dc.DrawGeometry(brush, null, m_BackgroundGeometry);
                }

                dc.Pop();
            }

            brush = BottomHighlight;
            if (brush != null || (overlay != null && overlay.BottomHighlight != null))
            {
                dc.PushClip(new RectangleGeometry(new Rect(0.0, ActualHeight * (double)highlightSplit, ActualWidth, ActualHeight * (double)(1f - highlightSplit))));
                if (brush != null)
                {
                    dc.DrawGeometry(brush, null, m_BackgroundGeometry);
                }

                if (overlay != null && overlay.BottomHighlight != null)
                {
                    brush = overlay.BottomHighlight;
                    dc.DrawGeometry(brush, null, m_BackgroundGeometry);
                }

                dc.Pop();
            }

            if (!m_MouseOverInactiveRect.IsEmpty)
            {
                dc.PushClip(m_BackgroundGeometry);
                dc.DrawRectangle(GetInactiveMouseOverBrush(), null, m_MouseOverInactiveRect);
                dc.Pop();
            }
        }

        bool renderBorder = RenderBorder;
        if (renderBorder && m_LightBorderGeometry != null)
        {
            brush = LightBorderBrush;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, m_LightBorderGeometry);
            }

            if (overlay != null && overlay.LightBorderBrush != null)
            {
                brush = overlay.LightBorderBrush;
                dc.DrawGeometry(brush, null, m_LightBorderGeometry);
            }
        }

        if (overlay != null && overlay.BorderBrush != null && overlay.LightBorderPen != null && !LayoutHelpers.IsEmpty(m_ExpandBounds) && m_BackgroundGeometry != null)
        {
            dc.PushClip(m_BackgroundGeometry);
            dc.DrawRectangle(null, overlay.LightBorderPen, m_ExpandBounds);
            dc.Pop();
        }

        if (m_BorderGeometry != null)
        {
            brush = BorderBrush;
            if (brush != null)
            {
                if (renderBorder)
                {
                    dc.DrawGeometry(brush, null, m_BorderGeometry);
                }

                if (m_ExpandGeometry != null)
                {
                    dc.DrawGeometry(brush, null, m_ExpandGeometry);
                }
            }

            if (overlay != null && overlay.BorderBrush != null)
            {
                brush = overlay.BorderBrush;
                if (renderBorder)
                {
                    dc.DrawGeometry(brush, null, m_BorderGeometry);
                }

                if (m_ExpandGeometry != null)
                {
                    dc.DrawGeometry(brush, null, m_ExpandGeometry);
                }
            }
        }
    }

    private static bool IsCornerRadiusValid(object value)
    {
        CornerRadius cornerRadius = (CornerRadius)value;
        if (cornerRadius.BottomLeft >= 0.0 && cornerRadius.BottomRight >= 0.0 && cornerRadius.TopLeft >= 0.0 && cornerRadius.TopRight >= 0.0)
        {
            return true;
        }

        return false;
    }

    private static Brush GetInactiveMouseOverBrush()
    {
        if (InactiveMouseOverBrush == null)
        {
            InactiveMouseOverBrush = new SolidColorBrush(Color.FromArgb(128, byte.MaxValue, byte.MaxValue, byte.MaxValue));
            InactiveMouseOverBrush.Freeze();
        }

        return InactiveMouseOverBrush;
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

    private void CreateRendererOverlayBrushes(eButtonRenderingState renderingState)
    {
        lock (m_ResourceAccessLock)
        {
            m_RenderBrushes = new RenderOverlayBrushes();
            string colorClass = ColorClass;
            if (colorClass != "")
            {
                string key = colorClass + GetStateKey(renderingState);
                if (colorClass.EndsWith("WithBackground"))
                {
                    key = colorClass.Substring(0, colorClass.Length - 14) + GetStateKey(renderingState);
                }

                Brush brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.Background)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.Background = brush.Clone();
                }

                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.TopHighlight)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.TopHighlight = brush.Clone();
                }

                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.BottomHighlight)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.BottomHighlight = brush.Clone();
                }

                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.Border)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.BorderBrush = brush.Clone();
                }

                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), key + ButtonPartColorKeys.BorderLight)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.LightBorderBrush = brush.Clone();
                    m_RenderBrushes.LightBorderPen = new Pen(brush, 1.0);
                }
            }
        }
    }

    public ButtonBorder() { }

    partial class RenderOverlayBrushes
    {
        public Brush Background;

        public Brush TopHighlight;

        public Brush BottomHighlight;

        public Brush BorderBrush;

        public Brush LightBorderBrush;

        public Pen LightBorderPen;

        internal void BeginAnimation(DoubleAnimation animation1)
        {
            if (Background != null)
            {
                Background.BeginAnimation(Brush.OpacityProperty, animation1);
            }

            if (TopHighlight != null)
            {
                TopHighlight.BeginAnimation(Brush.OpacityProperty, animation1);
            }

            if (BottomHighlight != null)
            {
                BottomHighlight.BeginAnimation(Brush.OpacityProperty, animation1);
            }

            if (BorderBrush != null)
            {
                BorderBrush.BeginAnimation(Brush.OpacityProperty, animation1);
            }

            if (LightBorderBrush != null)
            {
                LightBorderBrush.BeginAnimation(Brush.OpacityProperty, animation1);
            }
        }

        [MirrorVerified("Release IL")]
        public RenderOverlayBrushes() { }
    }
}
