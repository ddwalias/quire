using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree.Navigation;
using Quire.Wpf;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace Quire.Controls.Internal;

internal partial class VisualIdentifierNodeEditor
{
    public static readonly DependencyProperty CaretPositionProperty = DependencyProperty.Register("CaretPosition", typeof(int), typeof(VisualIdentifierNodeEditor), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public static readonly DependencyProperty CaretInsertionTypeProperty = DependencyProperty.Register("CaretInsertionType", typeof(CaretInsertionTypes), typeof(VisualIdentifierNodeEditor), new FrameworkPropertyMetadata(CaretInsertionTypes.Normal, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public static readonly DependencyProperty CaretHighlightColorProperty = DependencyProperty.Register("CaretHighlightColor", typeof(System.Drawing.Color), typeof(VisualIdentifierNodeEditor), new FrameworkPropertyMetadata(System.Drawing.Color.Black, FrameworkPropertyMetadataOptions.AffectsRender, OnCaretHighlightColorChanged));

    public static readonly DependencyProperty CaretHighlightOpacityProperty = DependencyProperty.Register("CaretHighlightOpacity", typeof(double), typeof(VisualIdentifierNodeEditor), new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender, OnCaretHighlightOpacityChanged));

    private readonly Caret _caret = new Caret();

    private readonly System.Windows.Shapes.Rectangle _highlightBox = new System.Windows.Shapes.Rectangle();

    private double _highlightX;

    private System.Windows.Media.Brush _highlightBrush = System.Windows.Media.Brushes.Bisque;

    public int CaretPosition
    {
        get => (int)GetValue(CaretPositionProperty);
        set => SetValue(CaretPositionProperty, value);
    }

    public CaretInsertionTypes CaretInsertionType
    {
        get => (CaretInsertionTypes)GetValue(CaretInsertionTypeProperty);
        set => SetValue(CaretInsertionTypeProperty, value);
    }

    static VisualIdentifierNodeEditor()
    {
    }

    private static void OnCaretHighlightColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualIdentifierNodeEditor)d).OnHighlightColorChanged((System.Drawing.Color)e.NewValue);
    }

    private static void OnCaretHighlightOpacityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((VisualIdentifierNodeEditor)d).OnHighlightOpacityChanged((double)e.NewValue);
    }

    public VisualIdentifierNodeEditor(VisualIdNode editNode, VisualMathRegionNode region)
        : base((VisualMathNode)editNode, region)
    {
        BindProperties();
        HookupEvents();
        InitializeCaret();
        InitializeHighlightBox();
    }

    private void BindProperties()
    {
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretHighlightColorProperty, "TypeoverColor");
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretHighlightOpacityProperty, "CaretHighlightOpacity");
    }

    private void HookupEvents()
    {
    }

    private void UnhookEvents()
    {
    }

    private void InitializeCaret()
    {
        AddVisualChild(_caret.Line);
    }

    private void InitializeHighlightBox()
    {
        _highlightBox.BeginInit();
        _highlightBox.Fill = _highlightBrush;
        _highlightBox.Opacity = 0.4;
        _highlightBox.Width = 0.0;
        _highlightBox.EndInit();
        AddVisualChild(_highlightBox);
    }

    public void SetSelection(int start, int end)
    {
        UpdateMeasure();
        _highlightX = GlyphIndexToX(start);
        _highlightBox.Width = GlyphIndexToX(end) - _highlightX;
    }

    private double GlyphIndexToX(int index)
    {
        var x = 0.0;
        var characterWidths = EditNode.CharacterWidths;
        for (var i = 0; i < index; i++)
        {
            x += characterWidths[i];
        }

        return x;
    }

    private void UpdateCaretPosition()
    {
        var x = GlyphIndexToX(CaretPosition);
        var top = (CaretInsertionType == CaretInsertionTypes.Normal) ? EditNode.CaretNormalOffset : EditNode.CaretSubscriptOffset;
        var bottom = top + ((CaretInsertionType == CaretInsertionTypes.Normal) ? EditNode.CaretNormalHeight : EditNode.CaretSubscriptHeight);
        _caret.Line.BeginInit();
        _caret.Line.X1 = x;
        _caret.Line.Y1 = top;
        _caret.Line.X2 = x;
        _caret.Line.Y2 = bottom;
        _caret.Line.EndInit();
    }

    private void UpdateMeasure()
    {
        UpdateCaretPosition();
    }

    protected override Size MeasureOverride(Size constraint)
    {
        UpdateCaretPosition();
        _caret.Line.Measure(constraint);
        _highlightBox.Height = _caret.Line.DesiredSize.Height;
        var rect = new Rect(EditNode.DesiredSize);
        rect.Inflate(Math.Max(_caret.Line.DesiredSize.Width, _highlightBox.Width), 2.0);
        return rect.Size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _caret.Line.Arrange(new Rect(finalSize));
        _highlightBox.Arrange(new Rect(new Point(_highlightX, 0.0), new Size(_highlightBox.Width, _highlightBox.Height)));
        return base.ArrangeOverride(finalSize);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        drawingContext.DrawRectangle(System.Windows.Media.Brushes.Transparent, null, new Rect(EditNode.DesiredSize));
    }

    protected void OnEditNodeMouseMove(object sender, MouseEventArgs e)
    {
        if (Mouse.Captured == EditNode)
        {
            var position = e.GetPosition(EditNode);
            FireLeftButtonDrag(position.X, position.Y);
            e.Handled = true;
        }
    }

    protected void OnEditNodeMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 1)
        {
            var position = e.GetPosition(this);
            FireLeftButtonDown(position.X, position.Y);
            e.Handled = true;
        }
    }

    protected void OnEditNodeMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true;
        Mouse.Capture(null);
    }

    private void OnHighlightColorChanged(System.Drawing.Color color)
    {
        _highlightBrush = WpfUtils.ChangeBrushColor(_highlightBrush, color);
    }

    public override void Remove()
    {
        UnhookEvents();
        base.Remove();
    }

    public void UnsetSelection()
    {
        _highlightX = 0.0;
        _highlightBox.Width = 0.0;
    }

    public void SetCaretType(bool isReadWrite)
    {
        if (isReadWrite)
        {
            _caret.Color = MathcadSettings.Instance.CaretColor;
        }
        else
        {
            _caret.Color = MathcadSettings.Instance.ReadOnlyCaretColor;
        }
    }

    protected override void OnCaretColorChanged(System.Drawing.Color color)
    {
        _caret.Color = color;
    }

    protected override void UpdateCaretBlinking()
    {
        _caret.Blink = base.Blink;
    }

    private void OnHighlightOpacityChanged(double opacity)
    {
        _highlightBrush.Opacity = opacity;
    }
}
