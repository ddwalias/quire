using System;
using System.Collections.Generic;
using System.Drawing;
using Size = System.Windows.Size;
using System.Linq;
using System.Windows;
using Quire.Controls.Core;
using Quire.EquationEditor.View;
using Quire.Wpf;

namespace Quire.Controls.Internal;

internal abstract partial class VisualMathNodeEditor<TVisualNodeType>
{
    private CaretAdorner _caret;

    protected static readonly DependencyProperty CaretBlinkPeriodProperty;

    protected static readonly DependencyProperty CaretBlinkProperty;

    protected static readonly DependencyProperty CaretColorProperty;

    protected TVisualNodeType EditNode;

    public readonly VisualMathRegionNode Region;

    private bool _blink;

    public bool Blink
    {
        get
        {
            if (_blink)
            {
                return IsCaretBlinkEnabled();
            }

            return false;
        }
        set
        {
            _blink = value;
        }
    }

    public event Delegate2<double, double> LeftButtonDown;

    public event Delegate2<double, double> LeftButtonDrag;

    static VisualMathNodeEditor()
    {
        var colorMetadata = new FrameworkPropertyMetadata
        {
            AffectsRender = true
        };
        colorMetadata.PropertyChangedCallback += OnCaretColorPropertyChanged;
        CaretColorProperty = DependencyProperty.Register("CaretColor", typeof(Color), typeof(VisualMathNodeEditor<TVisualNodeType>), colorMetadata);
        var blinkMetadata = new FrameworkPropertyMetadata();
        blinkMetadata.DefaultValue = false;
        var blinkCallbackMetadata = blinkMetadata;
        blinkCallbackMetadata.PropertyChangedCallback += OnCaretBlinkPropertyChanged;
        CaretBlinkProperty = DependencyProperty.Register("CaretBlink", typeof(bool), typeof(VisualMathNodeEditor<TVisualNodeType>), blinkCallbackMetadata);
        var periodMetadata = new FrameworkPropertyMetadata();
        periodMetadata.PropertyChangedCallback += OnCaretBlinkPeriodPropertyChanged;
        CaretBlinkPeriodProperty = DependencyProperty.Register("CaretBlinkPeriod", typeof(int), typeof(VisualMathNodeEditor<TVisualNodeType>), periodMetadata);
        DocumentAttachedProperties.DocumentIsActiveProperty.OverrideMetadata(typeof(VisualMathNodeEditor<TVisualNodeType>), new FrameworkPropertyMetadata(DocumentAttachedProperties.DocumentIsActiveProperty.DefaultMetadata.DefaultValue, OnCaretBlinkPropertyChanged));
    }

    private static void OnCaretColorPropertyChanged(DependencyObject caret, DependencyPropertyChangedEventArgs e)
    {
        ((VisualMathNodeEditor<TVisualNodeType>)caret).OnCaretColorChanged((Color)e.NewValue);
    }

    private static void OnCaretBlinkPropertyChanged(DependencyObject caret, DependencyPropertyChangedEventArgs e)
    {
        ((VisualMathNodeEditor<TVisualNodeType>)caret).OnCaretBlinkChanged((bool)e.NewValue);
    }

    private static void OnCaretBlinkPeriodPropertyChanged(DependencyObject caret, DependencyPropertyChangedEventArgs e)
    {
        ((VisualMathNodeEditor<TVisualNodeType>)caret).OnCaretBlinkPeriodChanged((int)e.NewValue);
    }

    protected VisualMathNodeEditor(VisualMathNode editNode, VisualMathRegionNode region)
        : this(editNode, (FrameworkElement)null, region)
    {
    }

    protected VisualMathNodeEditor(VisualMathNode editNode, FrameworkElement adornedElement, VisualMathRegionNode region)
        : base(adornedElement ?? editNode)
    {
        Region = region;
        Focusable = false;
        IsHitTestVisible = false;
        FocusVisualStyle = null;
        if (!AdornedElement.IsVisible || !TrySetClipEnabled())
        {
            AdornedElement.IsVisibleChanged += AdornedElementOnIsVisibleChanged;
        }

        EditNode = (TVisualNodeType)editNode;
        EditNode.FocusVisualStyle = null;
        HookupEvents();
        Blink = true;
    }

    private bool TrySetClipEnabled()
    {
        try
        {
            IsClipEnabled = true;
        }
        catch
        {
        }

        return IsClipEnabled;
    }

    private void AdornedElementOnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (AdornedElement.IsVisible && TrySetClipEnabled())
        {
            AdornedElement.IsVisibleChanged -= AdornedElementOnIsVisibleChanged;
        }
    }

    protected void BindToSettings()
    {
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretColorProperty, "CaretColor");
        WpfUtils.BindToSetting(MathcadSettings.Instance, this, CaretBlinkPeriodProperty, "CaretBlinkPeriod");
    }

    private void HookupEvents()
    {
        Region.Deactivated += OnRegionDeactivated;
        EditNode.MeasureOverideCompleted += InvalidateMeasure;
        if (DebugTools.IsDebug)
        {
            LayoutUpdated += OnLayoutUpdatedForDebug;
        }
    }

    private void OnLayoutUpdatedForDebug(object sender, EventArgs e)
    {
    }

    private void OnRegionDeactivated()
    {
        Remove();
    }

    public override void Remove()
    {
        base.Remove();
        ShowDefaultCaret(Direction.Indeterminate);
        Region.Deactivated -= OnRegionDeactivated;
        EditNode.MeasureOverideCompleted -= InvalidateMeasure;
        LayoutUpdated -= OnLayoutUpdatedForDebug;
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (AdornedElement.IsMeasureValid)
        {
            return base.MeasureOverride(constraint);
        }

        return default;
    }

    public virtual void GetFocus()
    {
        EditNode.Focus();
    }

    public void ShowDefaultCaret(Direction caretSide)
    {
        if (_caret != null && _caret.CaretSide == caretSide)
        {
            return;
        }

        if (_caret != null)
        {
            _caret.Remove();
        }

        if (caretSide == Direction.Indeterminate)
        {
            return;
        }

        _caret = new CaretAdorner(EditNode, caretSide);
    }

    public virtual void SetCaretType(bool isReadWrite)
    {
        if (_caret != null)
        {
            _caret.SetCaretType(isReadWrite);
        }
    }

    protected void FireLeftButtonDown(double x, double y)
    {
        if (LeftButtonDown != null)
        {
            LeftButtonDown(x, y);
        }
    }

    protected void FireLeftButtonDrag(double x, double y)
    {
        if (LeftButtonDrag != null)
        {
            LeftButtonDrag(x, y);
        }
    }

    protected virtual void BindHighlighterProperties(RubberBandHighlighter highlighter)
    {
        WpfUtils.BindToSetting(MathcadSettings.Instance, highlighter, RubberBandHighlighter.ColorProperty, "NearestNeighborColor");
        WpfUtils.BindToSetting(MathcadSettings.Instance, highlighter, UIElement.OpacityProperty, "NearestNeighborOpacity");
    }

    protected RubberBandHighlighter CreateNodeHighlighter(UIElement root, HighlightCornerStyle style, params IVisualMathNode[] node)
    {
        return CreateNodeHighlighter(root, style, new List<List<UIElement>> { node.OfType<UIElement>().ToList() });
    }

    protected RubberBandHighlighter CreateNodeHighlighter(UIElement root, HighlightCornerStyle style, List<List<UIElement>> elementsToHighlight)
    {
        var highlighter = new RubberBandHighlighter(root ?? Region, elementsToHighlight, null, null)
        {
            CornerStyle = style
        };
        BindHighlighterProperties(highlighter);
        return highlighter;
    }

    protected abstract void OnCaretColorChanged(Color color);

    protected virtual void OnCaretBlinkChanged(bool isCaretBlinkEnabled)
    {
        Blink = isCaretBlinkEnabled;
        UpdateCaretBlinking();
    }

    protected virtual void OnCaretBlinkPeriodChanged(int period)
    {
        UpdateCaretBlinking();
    }

    protected abstract void UpdateCaretBlinking();

    protected int GetCaretBlinkPeriod()
    {
        return (int)GetValue(CaretBlinkPeriodProperty);
    }

    protected Color GetCaretColor()
    {
        return (Color)GetValue(CaretColorProperty);
    }

    protected bool IsCaretBlinkEnabled()
    {
        return MathcadSettings.Instance.CaretBlink;
    }

    protected static List<List<UIElement>> ConvertToCoreElements(List<List<IVisualMathNode>> linesOfnodes, bool singleBlockHighlight)
    {
        DebugTools.DevAssert(!singleBlockHighlight || (singleBlockHighlight && linesOfnodes.Count == 1), null);
        var result = new List<List<UIElement>>(linesOfnodes.Count);
        List<UIElement> previousLine = null;
        foreach (var line in linesOfnodes)
        {
            var currentLine = new List<UIElement>();
            result.Add(currentLine);
            for (var i = 0; i < line.Count; i++)
            {
                var node = line[i];
                var topLine = node.CoreElementsTopLine;
                if (topLine.IsNotEmpty())
                {
                    if (singleBlockHighlight)
                    {
                        currentLine.AddRange(node.CoreElementsTopLine);
                    }
                    else if (DebugTools.DevAssert(i == 0 && previousLine != null, null).Passed)
                    {
                        previousLine.AddRange(topLine);
                    }
                }

                currentLine.AddRange(node.CoreElements);
            }

            previousLine = currentLine;
        }

        return result;
    }
}
