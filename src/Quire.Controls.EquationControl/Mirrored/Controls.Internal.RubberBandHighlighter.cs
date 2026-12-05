using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using Quire.Mirror;
using Quire.Wpf;
using Size = System.Windows.Size;
using Point = System.Windows.Point;

namespace Quire.Controls.Internal;

public partial class RubberBandHighlighter
{
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register("Color", typeof(System.Drawing.Color), typeof(RubberBandHighlighter), new FrameworkPropertyMetadata(System.Drawing.Color.Black, FrameworkPropertyMetadataOptions.AffectsRender, OnColorChanged));

    public static DependencyProperty BorderColorProperty = DependencyProperty.Register("BorderColor", typeof(System.Drawing.Color), typeof(RubberBandHighlighter), new FrameworkPropertyMetadata(System.Drawing.Color.Red, FrameworkPropertyMetadataOptions.AffectsRender, OnBorderColorChanged));

    public static readonly DependencyProperty CornerStyleProperty = DependencyProperty.Register("CornerStyle", typeof(HighlightCornerStyle), typeof(RubberBandHighlighter), new FrameworkPropertyMetadata(HighlightCornerStyle.Rounded, FrameworkPropertyMetadataOptions.AffectsRender));

    private System.Windows.Media.Brush _brush;

    private System.Windows.Media.Pen _pen;

    private IList<UIElement> _excludedElements;

    private Direction[] _excludedElementsExtendDirections;

    private List<List<UIElement>> _linesElements;

    private const double PAD = 0.0;

    private bool _areAllElementsEmpty;

    private List<Rect> _boundsPerLine;

    public System.Windows.Media.Color Color
    {
        get => WpfUtils.GdiToWpf((System.Drawing.Color)GetValue(ColorProperty));
        set => SetValue(ColorProperty, WpfUtils.WpfToGdi(value));
    }

    public System.Windows.Media.Color BorderColor
    {
        get => WpfUtils.GdiToWpf((System.Drawing.Color)GetValue(BorderColorProperty));
        set => SetValue(BorderColorProperty, WpfUtils.WpfToGdi(value));
    }

    public HighlightCornerStyle CornerStyle
    {
        get => (HighlightCornerStyle)GetValue(CornerStyleProperty);
        set => SetValue(CornerStyleProperty, value);
    }

    public RubberBandHighlighter(UIElement commonContainer, params UIElement[] elements)
        : this(commonContainer, (IEnumerable<UIElement>)elements)
    {
    }

    public RubberBandHighlighter(UIElement commonContainer, IEnumerable<UIElement> elements)
        : this(commonContainer, new List<List<UIElement>>
        {
            new List<UIElement>(elements)
        }, null, null)
    {
    }

    public RubberBandHighlighter(UIElement commonContainer, IEnumerable<UIElement> elements, IEnumerable<UIElement> excludedElements, Direction[] excludedElementsExtendDirections)
        : this(commonContainer, new List<List<UIElement>>
        {
            new List<UIElement>(elements)
        }, excludedElements, excludedElementsExtendDirections)
    {
    }

    public RubberBandHighlighter(UIElement commonContainer, List<List<UIElement>> elements, IEnumerable<UIElement> excludedElements, Direction[] excludedElementsExtendDirections)
        : base(commonContainer, trackVisibility: true)
    {
        Initialize();
        LinesElements = elements;
        _excludedElements = ((excludedElements == null) ? null : new List<UIElement>(excludedElements));
        _excludedElementsExtendDirections = excludedElementsExtendDirections;
    }

    public List<List<UIElement>> LinesElements
    {
        get => _linesElements;
        private set
        {
            _linesElements = value;
            _boundsPerLine = null;
            _areAllElementsEmpty = _linesElements.IsNullOrEmpty() || _linesElements.All((List<UIElement> list) => list.IsNullOrEmpty());
        }
    }

    public List<Rect> BoundsPerLine
    {
        get
        {
            if (_areAllElementsEmpty)
            {
                return new List<Rect>
                {
                    new Rect(AdornedElement.RenderSize)
                };
            }

            if (_boundsPerLine != null)
            {
                return _boundsPerLine;
            }

            _boundsPerLine = ComputeLinesRects();
            if (DebugTools.IsDebug)
            {
                var linesRects = ComputeLinesRects(extendMonoLines: false);
                DebugTools.DevAssert(AreLinesRectanglesNotIntersect_DEBUG(linesRects), null);
            }

            return _boundsPerLine;
        }
    }

    [MirrorStub]
    [MirrorBlocked("re-checked five shapes: type/property patterns put the nested locals in the wrong slots; conditional access adds dup/null scaffolding; explicit as locals plus nested guards put the interface and math-node locals in reversed slots; upfront six-slot declarations with early returns shorten the count guards and duplicate false returns; nested guards restore Mathcad's slots and long common false branches, but Roslyn branches on IsInputsAreaShown to the second path while Mathcad branches false to the true return (and falls through to the second path).")]
    private bool IsParentVisibilitySensitive => throw MirrorStub.NotImplemented();

    private VisualMathNode ResizableParentNode
    {
        get
        {
            if (_linesElements != null && _linesElements.Count > 0 && _linesElements[0].Count > 0)
            {
                VisualMathNode visualMathNode = _linesElements[0][0] as VisualMathNode;
                if (visualMathNode != null)
                {
                    VisualInputScriptableControlNode parentNode = visualMathNode.ParentNode as VisualInputScriptableControlNode;
                    if (parentNode != null)
                    {
                        return parentNode;
                    }
                }
            }

            if (_linesElements != null && _linesElements.Count > 0 && _linesElements[0].Count > 0)
            {
                VisualMathNode visualMathNode = _linesElements[0][0] as VisualMathNode;
                if (visualMathNode != null)
                {
                    VisualMathNode parentMathNode = visualMathNode.ParentNode as VisualMathNode;
                    if (parentMathNode != null)
                    {
                        VisualInputScriptableControlNode parentNode = parentMathNode.ParentNode as VisualInputScriptableControlNode;
                        if (parentNode != null)
                        {
                            return parentNode;
                        }
                    }
                }
            }

            return null;
        }
    }

    private static void OnColorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        ((RubberBandHighlighter)sender).SetBrush(WpfUtils.GdiToWpf((System.Drawing.Color)args.NewValue));
    }

    private static void OnBorderColorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        ((RubberBandHighlighter)sender).SetPen(WpfUtils.GdiToWpf((System.Drawing.Color)args.NewValue));
    }

    private void InvalidateBoundsCache()
    {
        _boundsPerLine = null;
    }

    private List<Rect> ComputeLinesRects(bool extendMonoLines = true)
    {
        List<Rect> list = null;
        if (LinesElements.IsNotEmpty())
        {
            list = new List<Rect>(LinesElements.Count);
            var left = double.PositiveInfinity;
            var blockStart = 0;
            var firstBlockStart = 0;
            foreach (var linesElement in LinesElements)
            {
                var first = (linesElement.IsNullOrEmpty() ? null : linesElement.First());
                if (extendMonoLines && first != null && VisualSymbolNode.GetIsMonoLine(first))
                {
                    var childRect = GetChildRect(first);
                    left = childRect.Left;
                    if (blockStart != 0)
                    {
                        UnionBlocksRange(list, blockStart, list.Count - blockStart);
                        ExtendToRight(list, blockStart, left);
                    }
                    else
                    {
                        firstBlockStart = list.Count;
                    }

                    blockStart = list.Count;
                }

                list.Add(GetBoundingRect(linesElement, left));
            }

            if (extendMonoLines && firstBlockStart != blockStart)
            {
                UnionBlocksRange(list, firstBlockStart, blockStart - firstBlockStart);
            }
        }

        return list;
    }

    private static void ExtendToRight(List<Rect> linesRects, int startIndex, double right)
    {
        for (var i = startIndex; i < linesRects.Count; i++)
        {
            var rect = linesRects[i];
            linesRects[i] = new Rect(rect.TopLeft, new Point(right, rect.Bottom));
        }
    }

    private static void UnionBlocksRange(List<Rect> linesRects, int startIndex, int count)
    {
        if (DebugTools.DevAssert(linesRects != null && count >= 0 && startIndex + count <= linesRects.Count, null).Failed)
        {
            return;
        }

        var end = startIndex + count;
        var value = linesRects[startIndex];
        for (var i = startIndex + 1; i < end; i++)
        {
            value.Union(linesRects[i]);
        }

        linesRects.RemoveRange(startIndex + 1, count - 1);
        linesRects[startIndex] = value;
    }

    private bool AreLinesRectanglesNotIntersect_DEBUG(List<Rect> linesRects)
    {
        bool result = true;
        if (linesRects == null)
        {
            return true;
        }

        for (int i = 1; i < linesRects.Count; i++)
        {
            if (ContainsStepRangeAndItsDescendants(i - 1, i) ? true : ContainsStepRangeAndItsDescendants(i, i - 1))
            {
                continue;
            }

            Rect intersection = Rect.Intersect(linesRects[i - 1], linesRects[i]);
            if (DoubleComparer.DefaultDoubleComparer.Compare(intersection.Height, 0.0) == 1 && DoubleComparer.DefaultDoubleComparer.Compare(intersection.Width, 0.0) == 1)
            {
                result = false;
                break;
            }
        }

        return result;
    }

    private bool ContainsStepRangeAndItsDescendants(int idx, int otherIdx)
    {
        var stepRange = LinesElements[idx].OfType<VisualStepRangeOperatorNode>().FirstOrDefault();
        if (stepRange == null)
        {
            return false;
        }

        return LinesElements[otherIdx].Exists((UIElement element) => element.IsDescendantOf(stepRange));
    }

    private Rect[] GetInteriorBounds(Rect bounds)
    {
        var array = new Rect[0];
        if (_excludedElements != null)
        {
            array = new Rect[_excludedElements.Count];
            for (var i = 0; i < array.Length; i++)
            {
                var childRect = GetChildRect(_excludedElements[i]);
                if (_excludedElementsExtendDirections != null)
                {
                    var left = childRect.Left;
                    var right = childRect.Right;
                    var top = childRect.Top;
                    var bottom = childRect.Bottom;
                    var directions = _excludedElementsExtendDirections;
                    for (var j = 0; j < directions.Length; j++)
                    {
                        switch (directions[j])
                        {
                            case Direction.Left:
                                left = bounds.Left;
                                break;
                            case Direction.Right:
                                right = bounds.Right;
                                break;
                            case Direction.Up:
                                top = bounds.Top;
                                break;
                            case Direction.Down:
                                bottom = bounds.Bottom;
                                break;
                        }
                    }

                    array[i] = new Rect(new Point(left, top), new Point(right, bottom));
                }
                else
                {
                    array[i] = childRect;
                }
            }
        }

        return array;
    }

    public void FitAroundElements(List<List<UIElement>> list, IList<UIElement> excludedList, Direction[] excludedElementsExtendDirections)
    {
        LinesElements = list;
        _excludedElements = excludedList;
        _excludedElementsExtendDirections = excludedElementsExtendDirections;
        InvalidateVisual();
    }

    private void Initialize()
    {
        Add();
        SetBrush(Color);
        SetPen(BorderColor);
        IsHitTestVisible = false;
    }

    protected override void Add()
    {
        base.Add();
        if (AdornedFrameworkElement != null)
        {
            AdornedFrameworkElement.SizeChanged += OnAdornedElementSizeChanged;
        }
    }

    public override void Remove()
    {
        if (AdornedFrameworkElement != null)
        {
            AdornedFrameworkElement.SizeChanged -= OnAdornedElementSizeChanged;
        }

        base.Remove();
    }

    private void OnAdornedElementSizeChanged(object sender, SizeChangedEventArgs e)
    {
        InvalidateBoundsCache();
        InvalidateVisual();
    }

    private Rect GetBoundingRect(ICollection<UIElement> elements, double left = double.PositiveInfinity)
    {
        if (DebugTools.DevAssert(elements.Count != 0, null).Failed)
        {
            return new Rect(AdornedElement.RenderSize);
        }

        var top = double.PositiveInfinity;
        var bottom = double.NegativeInfinity;
        var right = double.NegativeInfinity;
        var parentRight = double.PositiveInfinity;
        var parentLeft = double.PositiveInfinity;
        if (ResizableParentNode != null)
        {
            var parentRect = GetChildRect(ResizableParentNode);
            parentRight = parentRect.Right;
            parentLeft = parentRect.Left;
        }

        foreach (var element in elements)
        {
            if (!DebugTools.AssertNotNull(element, null).Failed && element.IsDescendantOf(AdornedElement))
            {
                var childRect = GetChildRect(element);
                top = Math.Min(top, childRect.Top);
                bottom = Math.Max(bottom, childRect.Bottom);
                left = ((parentRight < childRect.Left) ? parentLeft : Math.Min(left, childRect.Left));
                right = Math.Max(right, Math.Min(parentRight, childRect.Right));
            }
        }

        return new Rect(new Point(left - 0.0, top), new Point(right + 0.0, bottom));
    }

    private Rect GetChildRect(UIElement child)
    {
        GeneralTransform generalTransform = child.TransformToVisual(AdornedElement);
        var geometryProvider = child as IGeometryProvider;
        var binaryOperator = geometryProvider == null ? null : child.GetVisualParent() as IVisualBinaryOperatorNode;
        Rect rect;
        Rect val = Rect.Empty;
        if (binaryOperator != null && (binaryOperator.CoreElements.Contains(child) || binaryOperator.CoreElementsTopLine.Contains(child)))
        {
            val = geometryProvider.Geometry.Bounds;
            if (val != Rect.Empty)
            {
                rect = new Rect(0.0, val.Top, child.RenderSize.Width, val.Height);
            }
            else
            {
                rect = new Rect(0.0, 0.0, child.DesiredSize.Width, 1.0);
            }
        }
        else
        {
            rect = new Rect(child.DesiredSize);
        }

        return generalTransform.TransformBounds(rect);
    }

    private void SetBrush(System.Windows.Media.Color color)
    {
        if (color == Colors.Transparent)
        {
            _brush = null;
            return;
        }

        var brush = new SolidColorBrush(color);
        brush.Freeze();
        _brush = brush;
    }

    private void SetPen(System.Windows.Media.Color color)
    {
        if (color == Colors.Transparent)
        {
            _pen = null;
            return;
        }

        var pen = new System.Windows.Media.Pen(new SolidColorBrush(color), 1.0);
        pen.Freeze();
        _pen = pen;
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (!IsClipEnabled)
        {
            IsClipEnabled = true;
        }

        return base.MeasureOverride(constraint);
    }

    protected override void OnRender(DrawingContext dc)
    {
        InvalidateBoundsCache();
        List<Rect> boundsPerLine = BoundsPerLine;
        if (boundsPerLine.IsNullOrEmpty())
        {
            return;
        }
        Rect rect = ((IEnumerable<Rect>)boundsPerLine).Aggregate(Rect.Empty, (Func<Rect, Rect, Rect>)Rect.Union);
        if (DebugTools.DevAssert(rect != Rect.Empty, null).Failed)
        {
            return;
        }
        // Mathcad's local slots put the bounds array before the switch value and the Geometry seed.
        Rect[] interiorBounds;
        double radius = 0.0;
        System.Windows.Media.Pen borderPen = null;
        HighlightCornerStyle cornerStyle = CornerStyle;
        switch (cornerStyle)
        {
            case HighlightCornerStyle.Squared:
                break;
            case HighlightCornerStyle.Rounded:
                radius = 3.0;
                break;
            case HighlightCornerStyle.RoundedWithBorder:
                radius = 3.0;
                borderPen = _pen;
                break;
        }
        interiorBounds = GetInteriorBounds(rect);
        if (interiorBounds.Length == 0)
        {
            boundsPerLine.Each((Rect lineRect) =>
            {
                RenderGeometry(dc, borderPen, new RectangleGeometry(lineRect, radius, radius));
            });
            return;
        }
        DebugTools.DevAssert(boundsPerLine.Count == 1, null);
        Geometry seed = new RectangleGeometry(rect, radius, radius);
        seed = interiorBounds.Aggregate(seed, (Geometry currentGeometry, Rect excludeRect) => new CombinedGeometry(GeometryCombineMode.Exclude, currentGeometry, new RectangleGeometry(excludeRect, radius, radius)));
        RenderGeometry(dc, borderPen, seed);
    }

    private void RenderGeometry(DrawingContext dc, System.Windows.Media.Pen borderPen, Geometry bounds)
    {
        if ((borderPen != null && !IsParentVisibilitySensitive) || _brush != null)
        {
            dc.DrawGeometry(_brush, borderPen, bounds);
        }
    }

    static RubberBandHighlighter()
    {
    }
}
