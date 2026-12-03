#nullable disable
using System;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonBorder
{
    [MirrorVerified("Release IL")]
    public RibbonBorder() { }

    [MirrorVerified("Release IL")]
    private static bool IsThicknessValid(object value) => LayoutHelpers.IsThicknessValid(value);

    [MirrorVerified("Release IL")]
    private static void OnColorClassChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((RibbonBorder)d).OnColorClassChanged(e);

    [MirrorVerified("Release IL")]
    private void OnColorClassChanged(DependencyPropertyChangedEventArgs e) => UpdateVisualState();

    [MirrorVerified("Release IL")]
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e) => base.OnPropertyChanged(e);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsRibbonPanelProperty;

    [MirrorVerified("Release IL")]
    public bool IsRibbonPanel { get => (bool)base.GetValue(IsRibbonPanelProperty); set => base.SetValue(IsRibbonPanelProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty InnerBorderProperty;

    [MirrorVerified("Release IL")]
    public bool InnerBorder { get => (bool)base.GetValue(InnerBorderProperty); set => base.SetValue(InnerBorderProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AutoAnimationProperty;

    [MirrorVerified("Release IL")]
    public bool AutoAnimation { get => (bool)base.GetValue(AutoAnimationProperty); set => base.SetValue(AutoAnimationProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderThicknessProperty;

    [MirrorVerified("Release IL")]
    public Thickness BorderThickness { get => (Thickness)base.GetValue(BorderThicknessProperty); set => base.SetValue(BorderThicknessProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LightBorderThicknessProperty;

    [MirrorVerified("Release IL")]
    public Thickness LightBorderThickness { get => (Thickness)base.GetValue(LightBorderThicknessProperty); set => base.SetValue(LightBorderThicknessProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderStateProperty;

    [MirrorVerified("Release IL")]
    public eRibbonBarRenderingState BorderState { get => (eRibbonBarRenderingState)base.GetValue(BorderStateProperty); set => base.SetValue(BorderStateProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ColorClassProperty;

    [MirrorVerified("Release IL")]
    public string ColorClass { get => (string)base.GetValue(ColorClassProperty); set => base.SetValue(ColorClassProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CornerRadiusProperty;

    [MirrorVerified("Release IL")]
    public CornerRadius CornerRadius { get => (CornerRadius)base.GetValue(CornerRadiusProperty); set => base.SetValue(CornerRadiusProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BackgroundProperty;

    [MirrorVerified("Release IL")]
    public Brush Background { get => (Brush)base.GetValue(BackgroundProperty); set => base.SetValue(BackgroundProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderBrush { get => (Brush)base.GetValue(BorderBrushProperty); set => base.SetValue(BorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty TopHighlightProperty;

    [MirrorVerified("Release IL")]
    public Brush TopHighlight { get => (Brush)base.GetValue(TopHighlightProperty); set => base.SetValue(TopHighlightProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LightBorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush LightBorderBrush { get => (Brush)base.GetValue(LightBorderBrushProperty); set => base.SetValue(LightBorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PaddingProperty;

    [MirrorVerified("Release IL")]
    public Thickness Padding { get => (Thickness)base.GetValue(PaddingProperty); set => base.SetValue(PaddingProperty, value); }

    partial class RenderOverlayBrushes
    {
        [MirrorVerified("Release IL")]
        public RenderOverlayBrushes() { }
    }

    private StreamGeometry m_BackgroundGeometry;

    private StreamGeometry m_BorderGeometry;

    private StreamGeometry m_BorderGeometryMouseOver;

    private StreamGeometry m_LightBorderGeometry;

    private StreamGeometry m_LightBorderGeometryMouseOver;

    private const double FadeDuration = 0.4;

    private RenderOverlayBrushes m_RenderBrushes;

    private bool m_UseGeometry;

    private Rect m_SelectedTabRect;

    private object m_ResourceAccessLock = new object();

    internal Rect SelectedTabRect
    {
        get
        {
            return m_SelectedTabRect;
        }
        set
        {
            m_SelectedTabRect = value;
            InvalidateVisual();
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
                    return AutoAnimation;
                }
                return false;
            }
            return false;
        }
    }

    static RibbonBorder()
    {
        PaddingProperty = DependencyProperty.Register("Padding", typeof(Thickness), typeof(RibbonBorder), new FrameworkPropertyMetadata(default(Thickness), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(RibbonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BackgroundProperty = Panel.BackgroundProperty.AddOwner(typeof(RibbonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        LightBorderBrushProperty = DependencyProperty.Register("LightBorderBrush", typeof(Brush), typeof(RibbonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(RibbonBorder), new FrameworkPropertyMetadata(new CornerRadius(0.0), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender), IsCornerRadiusValid);
        ColorClassProperty = DependencyProperty.Register("ColorClass", typeof(string), typeof(RibbonBorder), new FrameworkPropertyMetadata(RibbonColors.RibbonBarClass, FrameworkPropertyMetadataOptions.AffectsRender, OnColorClassChanged));
        BorderStateProperty = DependencyProperty.Register("BorderState", typeof(eRibbonBarRenderingState), typeof(RibbonBorder), new FrameworkPropertyMetadata(eRibbonBarRenderingState.Normal, FrameworkPropertyMetadataOptions.AffectsRender, OnRibbonBarStateChanged));
        TopHighlightProperty = DependencyProperty.Register("TopHighlight", typeof(Brush), typeof(RibbonBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BorderThicknessProperty = DependencyProperty.Register("BorderThickness", typeof(Thickness), typeof(RibbonBorder), new FrameworkPropertyMetadata(new Thickness(0.0), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        LightBorderThicknessProperty = DependencyProperty.Register("LightBorderThickness", typeof(Thickness), typeof(RibbonBorder), new FrameworkPropertyMetadata(new Thickness(0.0), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), IsThicknessValid);
        InnerBorderProperty = DependencyProperty.Register("InnerBorder", typeof(bool), typeof(RibbonBorder), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        AutoAnimationProperty = DependencyProperty.Register("AutoAnimation", typeof(bool), typeof(RibbonBorder), new FrameworkPropertyMetadata(true));
        IsRibbonPanelProperty = DependencyProperty.Register("IsRibbonPanel", typeof(bool), typeof(RibbonBorder), new FrameworkPropertyMetadata(false));
    }

    private static void OnRibbonBarStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        RibbonBorder ribbonBorder = (RibbonBorder)d;
        eRibbonBarRenderingState oldState = (eRibbonBarRenderingState)e.OldValue;
        eRibbonBarRenderingState newState = (eRibbonBarRenderingState)e.NewValue;
        ribbonBorder.UpdateOverlay(oldState, newState);
        ribbonBorder.UpdateVisualState();
    }

    private void UpdateOverlay(eRibbonBarRenderingState oldState, eRibbonBarRenderingState newState)
    {
        if (newState == eRibbonBarRenderingState.Hover || (oldState == eRibbonBarRenderingState.Hover && newState == eRibbonBarRenderingState.Normal))
        {
            CreateRendererOverlayBrushes(eRibbonBarRenderingState.Hover);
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
            LightBorderBrush = null;
            InvalidateVisual();
            return;
        }
        eRibbonBarRenderingState eRibbonBarRenderingState2 = BorderState;
        if (AnimationEnabled && eRibbonBarRenderingState2 == eRibbonBarRenderingState.Hover)
        {
            eRibbonBarRenderingState2 = eRibbonBarRenderingState.Normal;
        }
        string text = colorClass + GetStateKey(eRibbonBarRenderingState2);
        SetValue(BackgroundProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.Background)).ProvideValue(null));
        SetValue(BorderBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.Border)).ProvideValue(null));
        SetValue(LightBorderBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.BorderLight)).ProvideValue(null));
        SetValue(TopHighlightProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.TopHighlight)).ProvideValue(null));
        if (AnimationEnabled && BorderState == eRibbonBarRenderingState.Hover)
        {
            RenderOverlayBrushes renderOverlayBrushes = GetRenderOverlayBrushes();
            if (renderOverlayBrushes != null)
            {
                Duration duration = new Duration(TimeSpan.FromSeconds(0.4));
                DoubleAnimation animation = new DoubleAnimation(0.3, 1.0, duration);
                renderOverlayBrushes.BeginAnimation(animation);
            }
        }
        else if (AnimationEnabled && BorderState == eRibbonBarRenderingState.Normal)
        {
            RenderOverlayBrushes renderOverlayBrushes2 = GetRenderOverlayBrushes();
            if (renderOverlayBrushes2 != null)
            {
                Duration duration2 = new Duration(TimeSpan.FromSeconds(0.4));
                DoubleAnimation doubleAnimation = new DoubleAnimation(1.0, 0.0, duration2);
                doubleAnimation.Completed += AnimationCompleted;
                renderOverlayBrushes2.BeginAnimation(doubleAnimation);
            }
        }
        else
        {
            InvalidateVisual();
        }
    }

    private void AnimationCompleted(object sender, EventArgs e)
    {
        if (BorderState == eRibbonBarRenderingState.Normal)
        {
            DestroyRendererOverlayBrushes();
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        UIElement child = Child;
        Size thicknessSize = LayoutHelpers.GetThicknessSize(BorderThickness);
        Size thicknessSize2 = LayoutHelpers.GetThicknessSize(LightBorderThickness);
        thicknessSize.Height += thicknessSize2.Height;
        thicknessSize.Width += thicknessSize2.Width;
        Size thicknessSize3 = LayoutHelpers.GetThicknessSize(Padding);
        if (child != null)
        {
            Size result = new Size(thicknessSize.Width + thicknessSize3.Width, thicknessSize.Height + thicknessSize3.Height);
            Size availableSize = new Size(Math.Max(0.0, (double)(constraint.Width - result.Width)), Math.Max(0.0, (double)(constraint.Height - result.Height)));
            child.Measure(availableSize);
            Size desiredSize = child.DesiredSize;
            result.Width = desiredSize.Width + result.Width;
            result.Height = desiredSize.Height + result.Height;
            return result;
        }
        return new Size(thicknessSize.Width + thicknessSize3.Width, thicknessSize.Height + thicknessSize3.Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Rect bounds = new Rect(finalSize);
        Thickness borderThickness = BorderThickness;
        Thickness lightBorderThickness = LightBorderThickness;
        Rect r = LayoutHelpers.DeflateRect(bounds, borderThickness);
        r = LayoutHelpers.DeflateRect(r, lightBorderThickness);
        UIElement child = Child;
        if (child != null)
        {
            child.Arrange(LayoutHelpers.DeflateRect(r, Padding));
        }
        m_BackgroundGeometry = null;
        m_BorderGeometry = null;
        m_BorderGeometryMouseOver = null;
        m_LightBorderGeometry = null;
        m_LightBorderGeometryMouseOver = null;
        m_UseGeometry = false;
        if (finalSize.IsEmpty || LayoutHelpers.IsZero(r.Width) || LayoutHelpers.IsZero(r.Height) || r.IsEmpty)
        {
            return finalSize;
        }
        CornerRadius cornerRadius = CornerRadius;
        _ = BorderBrush;
        _ = LightBorderBrush;
        if (!LayoutHelpers.IsZero(r.Width) && !LayoutHelpers.IsZero(r.Height) && !r.IsEmpty)
        {
            Rect rect = LayoutHelpers.DeflateRect(bounds, borderThickness);
            m_BackgroundGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx = m_BackgroundGeometry.Open())
            {
                LayoutHelpers.CreateGeometry(ctx, rect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: false));
            }
            m_BackgroundGeometry.Freeze();
        }
        else
        {
            m_BackgroundGeometry = null;
        }
        if (!LayoutHelpers.IsZero(bounds.Width) && !LayoutHelpers.IsZero(bounds.Height) && !bounds.IsEmpty && !LayoutHelpers.IsEmpty(borderThickness))
        {
            m_BorderGeometryMouseOver = new StreamGeometry();
            Rect borderRect = bounds;
            using (StreamGeometryContext ctx2 = m_BorderGeometryMouseOver.Open())
            {
                LayoutHelpers.CreateGeometry(ctx2, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: true));
                borderRect = LayoutHelpers.DeflateRect(borderRect, borderThickness);
                LayoutHelpers.CreateGeometry(ctx2, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: true));
            }
            m_BorderGeometryMouseOver.Freeze();
            if (!LayoutHelpers.IsEmpty(lightBorderThickness))
            {
                m_LightBorderGeometryMouseOver = new StreamGeometry();
                using (StreamGeometryContext ctx3 = m_LightBorderGeometryMouseOver.Open())
                {
                    LayoutHelpers.CreateGeometry(ctx3, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, lightBorderThickness, isOutterBorder: false));
                    borderRect = LayoutHelpers.DeflateRect(borderRect, lightBorderThickness);
                    LayoutHelpers.CreateGeometry(ctx3, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, lightBorderThickness, isOutterBorder: true));
                }
                m_LightBorderGeometryMouseOver.Freeze();
            }
            bounds.Width--;
            bounds.Height--;
            borderRect = bounds;
            m_BorderGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx4 = m_BorderGeometry.Open())
            {
                LayoutHelpers.CreateGeometry(ctx4, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: true));
                borderRect = LayoutHelpers.DeflateRect(borderRect, borderThickness);
                LayoutHelpers.CreateGeometry(ctx4, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, borderThickness, isOutterBorder: true));
            }
            m_BorderGeometry.Freeze();
            if (!LayoutHelpers.IsEmpty(lightBorderThickness))
            {
                borderRect = bounds;
                if (InnerBorder)
                {
                    borderRect.Inflate(-1.0, -1.0);
                }
                else
                {
                    borderRect.X++;
                    borderRect.Y++;
                }
                m_LightBorderGeometry = new StreamGeometry();
                cornerRadius = new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight + 1.0, cornerRadius.BottomRight, cornerRadius.BottomLeft + 2.0);
                using (StreamGeometryContext ctx5 = m_LightBorderGeometry.Open())
                {
                    LayoutHelpers.CreateGeometry(ctx5, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, lightBorderThickness, isOutterBorder: false));
                    borderRect = LayoutHelpers.DeflateRect(borderRect, lightBorderThickness);
                    LayoutHelpers.CreateGeometry(ctx5, borderRect, new LayoutHelpers.RadiusDescription(cornerRadius, lightBorderThickness, isOutterBorder: true));
                }
                m_LightBorderGeometry.Freeze();
            }
            m_UseGeometry = true;
        }
        return finalSize;
    }

    protected override void OnRender(DrawingContext dc)
    {
        RenderOverlayBrushes renderOverlayBrushes = GetRenderOverlayBrushes();
        Brush brush = null;
        if (m_BackgroundGeometry != null)
        {
            brush = Background;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, m_BackgroundGeometry);
            }
            if (renderOverlayBrushes != null && renderOverlayBrushes.Background != null)
            {
                brush = renderOverlayBrushes.Background;
                dc.DrawGeometry(brush, null, m_BackgroundGeometry);
            }
            brush = TopHighlight;
            if (brush != null)
            {
                double num = 15.0;
                if (IsRibbonPanel)
                {
                    num += Padding.Top + 2.0;
                }
                dc.PushClip(m_BackgroundGeometry);
                dc.DrawRectangle(brush, null, new Rect(0.0, 0.0, RenderSize.Width, num));
                if (renderOverlayBrushes != null && renderOverlayBrushes.TopHighlight != null)
                {
                    brush = renderOverlayBrushes.TopHighlight;
                    dc.DrawRectangle(brush, null, new Rect(0.0, 0.0, RenderSize.Width, num));
                }
                dc.Pop();
            }
        }
        bool flag = false;
        if (!LayoutHelpers.IsEmpty(m_SelectedTabRect))
        {
            RectangleGeometry geometry = new RectangleGeometry(new Rect(RenderSize));
            RectangleGeometry geometry2 = new RectangleGeometry(new Rect(m_SelectedTabRect.X, 0.0, m_SelectedTabRect.Width, 1.0));
            CombinedGeometry clipGeometry = new CombinedGeometry(GeometryCombineMode.Exclude, geometry, geometry2);
            dc.PushClip(clipGeometry);
            flag = true;
        }
        if (m_LightBorderGeometry != null)
        {
            brush = LightBorderBrush;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, m_LightBorderGeometry);
            }
        }
        if (m_BorderGeometry != null)
        {
            brush = BorderBrush;
            if (brush != null)
            {
                dc.DrawGeometry(brush, null, m_BorderGeometry);
            }
        }
        if (renderOverlayBrushes != null && renderOverlayBrushes.LightBorderBrush != null && renderOverlayBrushes.LightBorderBrush.Opacity > 0.0 && m_LightBorderGeometryMouseOver != null)
        {
            brush = renderOverlayBrushes.LightBorderBrush;
            dc.DrawGeometry(brush, null, m_LightBorderGeometryMouseOver);
        }
        if (renderOverlayBrushes != null && renderOverlayBrushes.BorderBrush != null && renderOverlayBrushes.BorderBrush.Opacity > 0.0 && m_BorderGeometryMouseOver != null)
        {
            brush = renderOverlayBrushes.BorderBrush;
            dc.DrawGeometry(brush, null, m_BorderGeometryMouseOver);
        }
        if (flag)
        {
            dc.Pop();
        }
        if (!LayoutHelpers.IsEmpty(m_SelectedTabRect) && Background != null)
        {
            brush = Background;
            if (brush is LinearGradientBrush && ((LinearGradientBrush)brush).GradientStops.Count > 0)
            {
                brush = new SolidColorBrush(((LinearGradientBrush)brush).GradientStops[0].Color);
            }
            dc.DrawRectangle(brush, null, new Rect(m_SelectedTabRect.X, 0.0, m_SelectedTabRect.Width, 1.0));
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

    private void CreateRendererOverlayBrushes(eRibbonBarRenderingState renderingState)
    {
        lock (m_ResourceAccessLock)
        {
            m_RenderBrushes = new RenderOverlayBrushes();
            string colorClass = ColorClass;
            if (colorClass != "")
            {
                string text = colorClass + GetStateKey(renderingState);
                Brush brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.Background)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.Background = brush.Clone();
                }
                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.Border)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.BorderBrush = brush.Clone();
                }
                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.BorderLight)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.LightBorderBrush = brush.Clone();
                }
                brush = TryFindResource(new ComponentResourceKey(typeof(Ribbon), text + RibbonBarPartColorKeys.TopHighlight)) as Brush;
                if (brush != null)
                {
                    m_RenderBrushes.TopHighlight = brush.Clone();
                }
            }
        }
    }

    private string GetStateKey(eRibbonBarRenderingState renderingState)
    {
        switch (renderingState)
        {
            case eRibbonBarRenderingState.Normal:
                return RibbonBarStateColorKeys.Normal;
            case eRibbonBarRenderingState.Hover:
                return RibbonBarStateColorKeys.Hover;
            default:
                return RibbonBarStateColorKeys.Normal;
        }
    }

    partial class RenderOverlayBrushes
    {
        public Brush Background;

        public Brush TopHighlight;

        public Brush BorderBrush;

        public Brush LightBorderBrush;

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
            if (LightBorderBrush != null)
            {
                LightBorderBrush.BeginAnimation(Brush.OpacityProperty, animation1);
            }
            if (TopHighlight != null)
            {
                TopHighlight.BeginAnimation(Brush.OpacityProperty, animation1);
            }
        }
    }
}
