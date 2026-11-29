using System.Collections.Specialized;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Shapes;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;
using Quire.Controls.Worksheet;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Quire.Controls;

public partial class ScrollViewerGrid
{
    private readonly DocumentScrollViewer _scrollViewer;
    private string _scrollViewerToolTipHeader;
    private readonly global::System.Windows.Shapes.Rectangle _clippingRectangle;

    public ScrollViewerGrid(EngineeringDocument engineeringDocument)
    {
        _scrollViewer = new DocumentScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            Focusable = false
        };
        _clippingRectangle = new global::System.Windows.Shapes.Rectangle
        {
            Name = "ClippingRectangleControl",
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Stretch,
            Fill = TryFindResource("WorksheetBackgroundBrush") as LinearGradientBrush,
            IsHitTestVisible = false
        };
        UpdateEngineeringDocument(engineeringDocument);
        Children.Add(_scrollViewer);
        Children.Add(_clippingRectangle);
        _scrollViewer.ScrollChanged += OnScrollChanged;
        _scrollViewer.Loaded += SetTooltipAndMinScrollbarThumbSize;
    }

    public EngineeringDocument EngineeringDocumentInstance { get; private set; }

    private string ScrollViewerToolTipHeader
    {
        get => _scrollViewerToolTipHeader ??= EngineeringDocumentInstance.Resources[ScrollViewerToolTipHeaderKey] as string;
    }

    private global::Quire.Controls.Worksheet.IWorksheetControl Worksheet => EngineeringDocumentInstance.Worksheet;

    public void StopUpdates()
    {
        _scrollViewer.ScrollChanged -= OnScrollChanged;
        Worksheet.PageManager.Pages.CollectionChanged -= OnPagesCollectionChanged;
        Worksheet.StartingPageNumberChanged -= OnStartingPageNumberChanged;
    }

    private void OnStartingPageNumberChanged() => UpdatePageNumbersTooltip();
    private const string ScrollViewerToolTipHeaderKey = "ScrollViewerToolTipHeader";

    private void SetTooltipAndMinScrollbarThumbSize(object sender, RoutedEventArgs e)
    {
        if (_scrollViewer.VerticalScrollBar != null && _scrollViewer.VerticalScrollBar.Track != null)
        {
            _scrollViewer.VerticalScrollBar.Track.Resources[SystemParameters.VerticalScrollBarButtonHeightKey] = 100.0;
            SuperToolTip superToolTip = new SuperToolTip
            {
                PlacementTarget = _scrollViewer.VerticalScrollBar.Track.Thumb,
                Placement = PlacementMode.Mouse,
                HorizontalOffset = -80.0,
                VerticalOffset = -20.0,
                StaysOpen = true
            };
            ToolTipService.SetIsEnabled((DependencyObject)_scrollViewer.VerticalScrollBar, value: false);
            Binding binding = new Binding
            {
                Source = _scrollViewer.VerticalScrollBar,
                Path = new PropertyPath(UIElement.IsMouseOverProperty),
                Mode = BindingMode.OneWay
            };
            BindingOperations.SetBinding((DependencyObject)superToolTip, System.Windows.Controls.ToolTip.IsOpenProperty, binding);
            _scrollViewer.VerticalScrollBar.ToolTip = superToolTip;
            UpdatePageNumbersTooltip();
        }
    }

    internal void UpdateEngineeringDocument(EngineeringDocument engineeringDocument)
    {
        DebugTools.DevAssert(engineeringDocument != null, "EngineeringDocument should not be null.");
        if (EngineeringDocumentInstance != null)
        {
            Worksheet.PageManager.Pages.CollectionChanged -= OnPagesCollectionChanged;
        }
        EngineeringDocumentInstance = engineeringDocument;
        Worksheet.PageManager.Pages.CollectionChanged += OnPagesCollectionChanged;
        Worksheet.StartingPageNumberChanged += OnStartingPageNumberChanged;
        AdornerDecorator content = new AdornerDecorator
        {
            Child = EngineeringDocumentInstance
        };
        _scrollViewer.Content = content;
    }

    private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        DebugTools.DevAssert(_scrollViewer != null && _scrollViewer == sender as ScrollViewer, "ScrollViewer should not be null and should not be changed in ScrollViewerGrid.");
        if (e.Source != _scrollViewer)
        {
            return;
        }

        if (Worksheet.PageCount > 0)
        {
            UIElement content = (UIElement)_scrollViewer.Content;
            UIElement worksheetElement = (UIElement)Worksheet;
            DebugTools.DevAssert(content != null && worksheetElement != null, "The ScrollViewer.Content and IWorksheetControl instances should be by type of UIElement(s).");
            Worksheet.UpdateWorksheetLayoutOnScrollChanged(content.TranslatePoint(new Point(0.0, e.VerticalOffset), worksheetElement).Y, content.TranslatePoint(new Point(0.0, e.ViewportHeight), worksheetElement).Y);
        }

        if (e.ExtentWidthChange != 0.0 || e.ViewportWidthChange != 0.0 || e.ViewportHeightChange != 0.0 || e.ExtentHeightChange != 0.0)
        {
            _clippingRectangle.Width = _scrollViewer.ViewportWidth;
            double actualWidth = EngineeringDocumentInstance.ActualWidth;
            double left = EngineeringDocumentInstance.TranslatePoint(new Point(actualWidth, 0.0), _clippingRectangle).X;
            _clippingRectangle.Clip = new RectangleGeometry(new Rect(left, 0.0, _clippingRectangle.ActualWidth, _clippingRectangle.ActualHeight));
        }

        UpdatePageNumbersTooltip();
    }

    private void UpdatePageNumbersTooltip()
    {
        if (_scrollViewer.ExtentHeight > 0.0)
        {
            string text = Worksheet.PageManager.VisiblePagesRangeToString(Worksheet.StartingPageNumber);
            _scrollViewer.TooltipText = ScrollViewerToolTipHeader + " " + text;
        }
    }

    private void OnPagesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (Worksheet.PageManager.IsVisiblePagesLoaded)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    UIElement content = (UIElement)_scrollViewer.Content;
                    UIElement worksheetElement = (UIElement)Worksheet;
                    DebugTools.DevAssert(content != null && worksheetElement != null, "The ScrollViewer.Content and IWorksheetControl instances should be by type of UIElement(s).");
                    Worksheet.PageManager.UpdateVisiblePagesOnPageAddedIfNeeded(e.NewStartingIndex, content.TranslatePoint(new Point(0.0, _scrollViewer.VerticalOffset), worksheetElement).Y, content.TranslatePoint(new Point(0.0, _scrollViewer.ViewportHeight), worksheetElement).Y, Worksheet.WorksheetPageLayoutDisplayHeight);
                    break;
                case NotifyCollectionChangedAction.Remove:
                    Worksheet.PageManager.UpdateVisiblePagesOnPageRemovedIfNeeded(e.OldStartingIndex);
                    break;
            }
        }
    }

}
