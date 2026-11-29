#nullable disable
using System;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock.Primitives;

public partial class DocumentTabBorder
{
    [MirrorVerified("Release IL")]
    public DocumentTabBorder() { }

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
    public static readonly DependencyProperty BottomBorderBrushProperty;

    [MirrorVerified("Release IL")]
    public Brush BottomBorderBrush { get => (Brush)base.GetValue(BottomBorderBrushProperty); set => base.SetValue(BottomBorderBrushProperty, value); }

    private PathGeometry m_BorderGeometry;

    private PathGeometry m_BorderInnerGeometry;

    static DocumentTabBorder()
    {
        BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(DocumentTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BorderInnerBrushProperty = DependencyProperty.Register("BorderInnerBrush", typeof(Brush), typeof(DocumentTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BackgroundProperty = Panel.BackgroundProperty.AddOwner(typeof(DocumentTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        BottomBorderBrushProperty = DependencyProperty.Register("BottomBorderBrush", typeof(Brush), typeof(DocumentTabBorder), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (Child != null)
        {
            Size availableSize = constraint;
            availableSize.Width = Math.Max(0.0, (double)(availableSize.Width - 4.0));
            availableSize.Height = Math.Max(0.0, (double)(availableSize.Height - 4.0));
            Child.Measure(availableSize);
            Size arrangeBounds = Child.DesiredSize;
            arrangeBounds.Width += 4.0;
            arrangeBounds.Height += 4.0;
            arrangeBounds.Width += arrangeBounds.Height + 2.0;
            LayoutHelpers.NormalizeMeasureBounds(ref arrangeBounds);
            return arrangeBounds;
        }
        return base.MeasureOverride(constraint);
    }

    protected override Size ArrangeOverride(Size arrangeSize)
    {
        Rect finalRect = default;
        finalRect.Width = Math.Max(0.0, (double)(arrangeSize.Width - 2.0 - arrangeSize.Height));
        finalRect.Height = Math.Max(0.0, (double)(arrangeSize.Height - 4.0));
        finalRect.X = Math.Min(arrangeSize.Height, arrangeSize.Width);
        finalRect.Y = Math.Min(2.0, arrangeSize.Height);
        if (Child != null)
        {
            Child.Arrange(finalRect);
        }
        m_BorderGeometry = new PathGeometry();
        m_BorderGeometry.Figures.Add(new PathFigure(new Point(0.0, arrangeSize.Height), new PathSegment[6]
        {
            new LineSegment(new Point(arrangeSize.Height - 3.0, 3.0), isStroked: true),
            new LineSegment(new Point(arrangeSize.Height, 1.5), isStroked: true),
            new LineSegment(new Point(arrangeSize.Height + 3.0, 0.5), isStroked: true),
            new LineSegment(new Point(arrangeSize.Width - 4.0, 0.5), isStroked: true),
            new ArcSegment(new Point(arrangeSize.Width - 0.5, 4.0), new Size(3.5, 3.5), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true),
            new LineSegment(new Point(arrangeSize.Width - 0.5, arrangeSize.Height), isStroked: true)
        }, closed: false));
        m_BorderInnerGeometry = new PathGeometry();
        m_BorderInnerGeometry.Figures.Add(new PathFigure(new Point(1.0, arrangeSize.Height), new PathSegment[6]
        {
            new LineSegment(new Point(arrangeSize.Height - 3.0, 4.0), isStroked: true),
            new LineSegment(new Point(arrangeSize.Height, 2.5), isStroked: true),
            new LineSegment(new Point(arrangeSize.Height + 3.0, 1.5), isStroked: true),
            new LineSegment(new Point(arrangeSize.Width - 5.0, 1.5), isStroked: true),
            new ArcSegment(new Point(arrangeSize.Width - 1.5, 5.0), new Size(3.5, 3.5), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true),
            new LineSegment(new Point(arrangeSize.Width - 1.5, arrangeSize.Height), isStroked: true)
        }, closed: false));
        return arrangeSize;
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        if (m_BorderGeometry == null || (Background == null && BorderBrush == null))
        {
            return;
        }
        {
            Pen pen = null;
            if (BorderBrush != null)
            {
                pen = new Pen(BorderBrush, 1.0);
            }
            drawingContext.DrawGeometry(Background, pen, m_BorderGeometry);
            if (BorderInnerBrush != null)
            {
                pen = new Pen(BorderInnerBrush, 1.0);
                drawingContext.DrawGeometry(null, pen, m_BorderInnerGeometry);
            }
            if (BottomBorderBrush != null)
            {
                drawingContext.DrawLine(new Pen(BottomBorderBrush, 1.2), new Point(0.0, ActualHeight - 0.5), new Point(ActualWidth - 1.0, ActualHeight - 0.5));
            }
            if (VisualXSnappingGuidelines == null)
            {
                double[] guidelinesX = new double[2];
                guidelinesX[1] = ActualWidth;
                VisualXSnappingGuidelines = new DoubleCollection(guidelinesX);
            }
            if (VisualYSnappingGuidelines == null)
            {
                double[] guidelinesY = new double[2];
                guidelinesY[1] = ActualHeight;
                VisualYSnappingGuidelines = new DoubleCollection(guidelinesY);
            }
        }
    }
}
