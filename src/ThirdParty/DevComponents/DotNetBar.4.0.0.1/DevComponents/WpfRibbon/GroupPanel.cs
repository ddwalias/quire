#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class GroupPanel
{
    [MirrorVerified("Release IL")]
    public override ButtonPanel Copy(bool deepCopy) => CloningMachine.Clone(this, deepCopy);

    [MirrorVerified("Release IL")]
    public GroupPanel() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BorderBrush { get => (Brush)base.GetValue(BorderBrushProperty); set => base.SetValue(BorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LightBorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush LightBorderBrush { get => (Brush)base.GetValue(LightBorderBrushProperty); set => base.SetValue(LightBorderBrushProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CornerRadiusProperty;

    [MirrorVerified("Release IL")]
    public CornerRadius CornerRadius { get => (CornerRadius)base.GetValue(CornerRadiusProperty); set => base.SetValue(CornerRadiusProperty, value); }

    private StreamGeometry m_BackgroundGeometry;

    private StreamGeometry m_BorderGeometry;

    private StreamGeometry m_LightBorderGeometry;

    private Pen m_DividerPen;

    private Pen m_DividerPenLight;

    static GroupPanel()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(GroupPanel), new FrameworkPropertyMetadata(typeof(GroupPanel)));
        BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(GroupPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender, OnBorderBrushChanged));
        LightBorderBrushProperty = DependencyProperty.Register("LightBorderBrush", typeof(Brush), typeof(GroupPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender, OnLightBorderBrushChanged));
        CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(GroupPanel), new FrameworkPropertyMetadata(new CornerRadius(0.0), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender), IsCornerRadiusValid);
    }

    protected override void OnRender(DrawingContext dc)
    {
        Brush background = Background;
        if (m_BackgroundGeometry != null)
        {
            if (background != null)
            {
                dc.DrawGeometry(background, null, m_BackgroundGeometry);
            }
        }
        else
        {
            base.OnRender(dc);
        }
        background = LightBorderBrush;
        if (m_LightBorderGeometry != null && background != null)
        {
            dc.DrawGeometry(background, null, m_LightBorderGeometry);
        }
        background = BorderBrush;
        if (m_BorderGeometry != null && background != null)
        {
            dc.DrawGeometry(background, null, m_BorderGeometry);
        }
        bool horizontal = Orientation == eButtonPanelOrientation.Horizontal;
        if (m_DividerPen == null && m_DividerPenLight == null)
        {
            return;
        }
        if (horizontal)
        {
            foreach (UIElement child in Children)
            {
                if (child.Visibility == Visibility.Visible)
                {
                    Rect layoutSlot = LayoutInformation.GetLayoutSlot(child as FrameworkElement);
                    double x = Math.Round(layoutSlot.Right) + 0.5;
                    dc.DrawLine(m_DividerPen, new Point(x, layoutSlot.Y), new Point(x, layoutSlot.Bottom));
                    if (m_DividerPenLight != null)
                    {
                        x++;
                        dc.DrawLine(m_DividerPenLight, new Point(x, layoutSlot.Y), new Point(x, layoutSlot.Bottom));
                    }
                }
            }
        }
        else
        {
            foreach (UIElement child2 in Children)
            {
                if (child2.Visibility == Visibility.Visible)
                {
                    Rect layoutSlot2 = LayoutInformation.GetLayoutSlot(child2 as FrameworkElement);
                    double y = Math.Round(layoutSlot2.Bottom) + 0.5;
                    dc.DrawLine(m_DividerPen, new Point(layoutSlot2.X, y), new Point(layoutSlot2.Right, y));
                    if (m_DividerPenLight != null)
                    {
                        y++;
                        dc.DrawLine(m_DividerPenLight, new Point(layoutSlot2.X, y), new Point(layoutSlot2.Right, y));
                    }
                }
            }
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        Size result = base.MeasureOverride(constraint);
        if (BorderBrush != null)
        {
            result.Width += 2.0;
            result.Height += 2.0;
        }
        return result;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        m_BackgroundGeometry = null;
        m_BorderGeometry = null;
        m_LightBorderGeometry = null;
        Rect outer = new Rect(finalSize);
        if (BorderBrush != null)
        {
            outer.Inflate(-1.0, -1.0);
        }
        ArrangeInternal(outer);
        Thickness thickness = new Thickness(1.0);
        Rect border = new Rect(finalSize);
        CornerRadius cornerRadius = CornerRadius;
        _ = BorderBrush;
        Brush lightBorderBrush = LightBorderBrush;
        if (!LayoutHelpers.IsZero(outer.Width) && !LayoutHelpers.IsZero(outer.Height) && !outer.IsEmpty)
        {
            m_BackgroundGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx = m_BackgroundGeometry.Open())
            {
                LayoutHelpers.CreateGeometry(ctx, outer, new LayoutHelpers.RadiusDescription(cornerRadius, thickness, isOutterBorder: false));
            }
            ((Freezable)m_BackgroundGeometry).Freeze();
        }
        if (!LayoutHelpers.IsZero(border.Width) && !LayoutHelpers.IsZero(border.Height) && !border.IsEmpty)
        {
            m_BorderGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx2 = m_BorderGeometry.Open())
            {
                LayoutHelpers.CreateGeometry(ctx2, border, new LayoutHelpers.RadiusDescription(cornerRadius, thickness, isOutterBorder: true));
                border = LayoutHelpers.DeflateRect(border, thickness);
                LayoutHelpers.CreateGeometry(ctx2, border, new LayoutHelpers.RadiusDescription(cornerRadius, thickness, isOutterBorder: true));
            }
            ((Freezable)m_BorderGeometry).Freeze();
            if (lightBorderBrush != null)
            {
                m_LightBorderGeometry = new StreamGeometry();
                using (StreamGeometryContext ctx3 = m_LightBorderGeometry.Open())
                {
                    LayoutHelpers.CreateGeometry(ctx3, border, new LayoutHelpers.RadiusDescription(cornerRadius, thickness, isOutterBorder: false));
                    border.Inflate(-1.0, -1.0);
                    LayoutHelpers.CreateGeometry(ctx3, border, new LayoutHelpers.RadiusDescription(cornerRadius, thickness, isOutterBorder: true));
                }
                ((Freezable)m_LightBorderGeometry).Freeze();
            }
        }
        return finalSize;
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

    private static void OnBorderBrushChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        ((GroupPanel)sender).OnBorderBrushChanged(e.OldValue as Brush, e.NewValue as Brush);
    }

    private void OnBorderBrushChanged(Brush oldBrush, Brush newBrush)
    {
        m_DividerPen = null;
        if (newBrush != null)
        {
            Brush brush = newBrush.Clone();
            brush.Opacity = 0.35;
            ((Freezable)brush).Freeze();
            m_DividerPen = new Pen(brush, 1.0);
            ((Freezable)m_DividerPen).Freeze();
        }
    }

    private static void OnLightBorderBrushChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        ((GroupPanel)sender).OnLightBorderBrushChanged(e.OldValue as Brush, e.NewValue as Brush);
    }

    private void OnLightBorderBrushChanged(Brush oldBrush, Brush newBrush)
    {
        m_DividerPenLight = null;
        if (newBrush != null)
        {
            Brush brush = newBrush.Clone();
            brush.Opacity = 0.5;
            ((Freezable)brush).Freeze();
            m_DividerPenLight = new Pen(brush, 1.0);
            ((Freezable)m_DividerPenLight).Freeze();
        }
    }

    protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
    {
        base.OnVisualChildrenChanged(visualAdded, visualRemoved);
        if (visualAdded is ButtonDropDown)
        {
            ((ButtonDropDown)visualAdded).RenderBorder = false;
        }
        if (visualRemoved is ButtonDropDown)
        {
            ((ButtonDropDown)visualRemoved).RenderBorder = true;
        }
    }
}
