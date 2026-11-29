using System.Windows;
using Quire.Controls.Core;
using Quire.Wpf;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Shapes;
using System.Windows.Media;
using Quire.EquationEditor;
using Quire.EquationEditor.View;

namespace Quire.Controls.Internal;

internal partial class VisualScoper
{
    public static DependencyProperty CaretSideProperty = DependencyProperty.Register("CaretSide", typeof(Direction), typeof(VisualScoper), new FrameworkPropertyMetadata(Direction.Indeterminate, FrameworkPropertyMetadataOptions.AffectsArrange));

    public static DependencyProperty ScoperModeProperty = DependencyProperty.Register("ScoperMode", typeof(EquationEditModeEnum), typeof(VisualScoper), new FrameworkPropertyMetadata(EquationEditModeEnum.Scope, FrameworkPropertyMetadataOptions.AffectsRender, OnScoperModePropertyChanged));

    private readonly Caret _caret = new Caret();

    private readonly Line _caretLine;

    private RubberBandHighlighter _highlighter;

    private readonly VisualMathRegionNode _region;

    protected override void OnLostFocus(object sender, RoutedEventArgs eventArgs)
    {
        if (LostFocus != null)
        {
            LostFocus.Invoke();
        }
    }

    protected override void OnLostFocus(RoutedEventArgs e)
    {
        if (LostFocus != null)
        {
            LostFocus.Invoke();
        }
    }

    public override void Remove()
    {
        if (_highlighter != null)
        {
            ((VisualAdornerBase)_highlighter).Remove();
        }

        base.Remove();
    }

    protected override void UpdateCaretBlinking()
    {
        _caret.Blink = base.Blink;
    }

    public void SetCaret(bool isReadWrite)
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

    private void BindToTypeover()
    {
        WpfUtils.BindToSetting(MathcadSettings.Instance, _highlighter, RubberBandHighlighter.ColorProperty, "TypeoverColor");
        WpfUtils.BindToSetting(MathcadSettings.Instance, _highlighter, UIElement.OpacityProperty, "CaretHighlightOpacity");
        _highlighter.CornerStyle = (HighlightCornerStyle)2;
    }

    public Direction CaretSide
    {
        private get => (Direction)GetValue(CaretSideProperty);
        set => SetValue(CaretSideProperty, value);
    }

    public EquationEditModeEnum EditMode
    {
        set => SetValue(ScoperModeProperty, value);
    }

    public new event Delegate0 LostFocus;

    public static void OnScoperModePropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        ((VisualScoper)sender).OnScoperModeChanged((EquationEditModeEnum)args.NewValue);
    }

    public VisualScoper(VisualMathRegionNode mathRegion)
        : base(mathRegion, mathRegion.RootNode as FrameworkElement, mathRegion)
    {
        _caretLine = _caret.Line;
        _region = mathRegion;
        AddVisualChild(_caretLine);
    }

    public void Highlight(List<List<IVisualMathNode>> scopedNodes, IList<IVisualMathNode> excludedNodes, Direction[] primalChildTypeoverExtendDirections, bool singleBlockHighlight = false)
    {
        if (_highlighter == null)
        {
            CreateHighlighter(scopedNodes, excludedNodes, primalChildTypeoverExtendDirections, singleBlockHighlight);
        }
        else
        {
            UpdateHighlight(scopedNodes, excludedNodes, primalChildTypeoverExtendDirections, singleBlockHighlight);
        }

        InvalidateArrange();
    }

    protected override void OnCaretColorChanged(System.Drawing.Color color)
    {
        _caret.Color = color;
    }

    private void CreateHighlighter(List<List<IVisualMathNode>> scopedNodes, IEnumerable<IVisualMathNode> excludedNodes, Direction[] primalChildTypeoverExtendDirections, bool singleBlockHighlight)
    {
        if (excludedNodes == null)
        {
            _highlighter = new RubberBandHighlighter(_region.RootNode as UIElement, ConvertToCoreElements(scopedNodes, singleBlockHighlight), null, null);
        }
        else
        {
            _highlighter = new RubberBandHighlighter(_region.RootNode as UIElement, ConvertToCoreElements(scopedNodes, singleBlockHighlight), Convert(excludedNodes, useLinearScopingHighlight: false), primalChildTypeoverExtendDirections);
        }

        BindToScopeSettings();
    }

    private void UpdateHighlight(List<List<IVisualMathNode>> scopedNodes, IEnumerable<IVisualMathNode> excludedNodes, Direction[] primalChildTypeoverExtendDirections, bool singleBlockHighlight)
    {
        if (excludedNodes == null)
        {
            _highlighter.FitAroundElements(ConvertToCoreElements(scopedNodes, singleBlockHighlight), null, null);
        }
        else
        {
            _highlighter.FitAroundElements(ConvertToCoreElements(scopedNodes, singleBlockHighlight), new List<UIElement>(Convert(excludedNodes, useLinearScopingHighlight: false)), primalChildTypeoverExtendDirections);
        }
    }

    private void BindToScopeSettings()
    {
        WpfUtils.BindToSetting(MathcadSettings.Instance, _highlighter, RubberBandHighlighter.ColorProperty, "ScopeColor");
        WpfUtils.BindToSetting(MathcadSettings.Instance, _highlighter, UIElement.OpacityProperty, "ScopeOpacity");
        _highlighter.CornerStyle = HighlightCornerStyle.Rounded;
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (_caretLine != null)
        {
            _caretLine.Measure(constraint);
        }

        if (_highlighter != null)
        {
            _highlighter.Measure(constraint);
        }

        return base.MeasureOverride(constraint);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_highlighter == null || _highlighter.BoundsPerLine == null || CaretSide == Direction.Indeterminate)
        {
            return finalSize;
        }

        var caretBounds = CaretSide == Direction.Left ? _highlighter.BoundsPerLine.First() : _highlighter.BoundsPerLine.Last();
        if (caretBounds.Left.IsValid() && caretBounds.Right.IsValid() && caretBounds.Top.IsValid() && caretBounds.Bottom.IsValid())
        {
            _caretLine.BeginInit();
            _caretLine.X1 = CaretSide == Direction.Left ? caretBounds.Left : caretBounds.Right;
            _caretLine.X2 = _caretLine.X1;
            _caretLine.Y1 = caretBounds.Top;
            _caretLine.Y2 = caretBounds.Bottom;
            _caretLine.EndInit();
        }

        var size = finalSize;
        size.Width += 1.0;
        _caretLine.Arrange(new Rect(new Point(0.0, 0.0), size));
        return base.ArrangeOverride(size);
    }

    public static IEnumerable<UIElement> Convert(IEnumerable<IVisualMathNode> unconverted, bool useLinearScopingHighlight)
    {
        foreach (var item in unconverted)
        {
            if (!useLinearScopingHighlight)
            {
                yield return (UIElement)item;
                continue;
            }

            foreach (var coreElement in item.CoreElements)
            {
                yield return coreElement;
            }
        }
    }

    private void OnScoperModeChanged(EquationEditModeEnum newMode)
    {
        switch (newMode)
        {
            case EquationEditModeEnum.Scope:
                BindToScopeSettings();
                break;
            case EquationEditModeEnum.Typeover:
                BindToTypeover();
                break;
        }
    }
}
