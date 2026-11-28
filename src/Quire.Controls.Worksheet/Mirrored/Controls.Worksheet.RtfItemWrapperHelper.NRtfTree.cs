#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Net.Sgoliver.NRtfTree.Core;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Services;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class RtfItemWrapperHelper
{
    private readonly IEngineeringDocument _engineeringDocument;

    private readonly IWorksheetPageManager _worksheetPageManager;

    private readonly IItemLocationStrategy _itemLocationStrategyDefault;

    private AreaItemLocationInWorksheetStrategy _itemLocationStrategyWorksheetArea;

    private readonly IWorksheetControl _worksheet;

    private readonly IWorksheetItemManager _worksheetItemManager;

    private readonly Dictionary<Brush, BitmapSource> _lineSeparators = new Dictionary<Brush, BitmapSource>();

    private IItemLocationStrategy ItemLocationStrategy => _itemLocationStrategyWorksheetArea ?? _itemLocationStrategyDefault;

    private bool IsInWorksheetMode => ItemLocationStrategy is ItemLocationInWorksheetStrategy;

    private BitmapSource GetLineSeparator(Brush color)
    {
        if (!_lineSeparators.ContainsKey(color))
        {
            DrawingVisual drawingVisual = new DrawingVisual();
            Rect rect = new Rect(0.0, 0.0, _worksheetPageManager.PageLayout.PageBodyWidth, 1.0);
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                drawingContext.DrawRectangle(color, new Pen(), rect);
            }
            Size screenDpiForApplication = ImageUtils.GetScreenDpiForApplication();
            _lineSeparators.Add(color, ImageUtils.CreateBitmapFromVisual(screenDpiForApplication.Width, screenDpiForApplication.Height, rect, drawingVisual));
        }
        return _lineSeparators[color];
    }

    public RtfItemWrapperHelper(IEngineeringDocument engineeringDocument, IWorksheetControl worksheet, bool handleAsWholeDocument)
    {
        _worksheetPageManager = worksheet.PageManager;
        _itemLocationStrategyDefault = handleAsWholeDocument
            ? new ItemLocationInWorksheetStrategy(_worksheetPageManager)
            : new ItemLocationInWhiteboardStrategyOnePage(_worksheetPageManager);
        _engineeringDocument = engineeringDocument;
        _worksheet = worksheet;
        _worksheetItemManager = AppServiceRegistry.GetService<IWorksheetItemManager>();
    }

    public RtfItemImage CreateAreaSeparateLine(ICollapsibleAreaControl area, bool onTop)
    {
        DebugTools.DevAssert(IsInWorksheetMode, null);
        DebugTools.DevAssert(onTop || !area.IsCollapsed, null);
        double top = onTop ? _worksheetItemManager.GetItemTop(area) : _worksheetItemManager.GetItemBottom(area);
        Brush color = (onTop && area.IsCollapsed && area.AreaHasErrors) ? Brushes.Red : Brushes.Black;
        return CreateRtfItemFromImage(GetLineSeparator(color), new Point(0.0, top), noLeftTrim: true);
    }

    public void PrePrintUpdateWorksheetLayout(IEnumerable<IWhiteboardItem> items)
    {
        ItemLocationStrategy.PrePrintUpdateWorksheetLayout(_worksheet, items);
    }

    public void PostPrintUpdateWorksheetLayout()
    {
        ItemLocationStrategy.PostPrintUpdateWorksheetLayout(_worksheet);
    }

    public void PreAreaInWorksheetProcessing(ICollapsibleAreaControl parrentContainer)
    {
        DebugTools.DevAssert(parrentContainer != null && IsInWorksheetMode, null);
        _itemLocationStrategyWorksheetArea = new AreaItemLocationInWorksheetStrategy(_worksheetPageManager, _worksheetItemManager, _worksheetItemManager.GetItemRect(parrentContainer).Location);
    }

    public void PostAreaInWorksheetProcessing()
    {
        DebugTools.AssertNotNull(_itemLocationStrategyWorksheetArea, null);
        _itemLocationStrategyWorksheetArea = null;
    }

    public RtfItemImage CreateRtfItemImage(IWhiteboardItem item, RegionImageSettings imageSettings)
    {
        BitmapSource image = CreateImage(item, imageSettings, out Rect cloneBounds);
        Size architectureIndependentSize = ImageUtils.GetArchitectureIndependentSize(image);
        return CreateRtfItemFromImage(image, CalculateItemMeaningfulPartBounds(item, cloneBounds, architectureIndependentSize), noLeftTrim: false);
    }

    public RtfItemImage CreateRtfItemFromImage(BitmapSource image, Point location, bool noLeftTrim)
    {
        Size architectureIndependentSize = ImageUtils.GetArchitectureIndependentSize(image);
        return CreateRtfItemFromImage(image, new Rect(location, architectureIndependentSize), noLeftTrim);
    }

    public RtfItemImage CreateRtfItemFromImage(BitmapSource image, Rect layoutRectangle, bool noLeftTrim)
    {
        RtfItemImage rtfItemImage = new RtfItemImage(image, noLeftTrim);
        int pageIndex = ItemLocationStrategy.GetPageIndex(layoutRectangle.Location);
        rtfItemImage.Init(pageIndex, layoutRectangle);
        return rtfItemImage;
    }

    public RtfItemModel CreateRtfItemModel(IRichTextWithEmbeddedItem textBox)
    {
        Rect flowDocumentRect = textBox.FlowDocumentRect;
        bool isRegionBorderVisible = WhiteboardDependencyProperties.GetIsRegionBorderVisible(textBox as DependencyObject);
        Brush borderColor = RegionBorder.GetRegionBorder(textBox as DependencyObject)?.BorderBrush;
        RtfItemModel rtfItemModel = new RtfItemModel(CreateText(textBox), flowDocumentRect.Size, textBox.Document.Background, isRegionBorderVisible, borderColor);
        Rect clippingRect = CalculateItemMeaningfulPartBounds(textBox, flowDocumentRect, flowDocumentRect.Size);
        bool autoWidth = textBox.WhiteboardItems.IsNotEmpty() && textBox.Lines.Skip(1).IsNullOrEmpty();
        rtfItemModel.Init(_worksheetPageManager.GetPageIndex(clippingRect.Y, roundUpIfNeeded: false), clippingRect, autoWidth);
        return rtfItemModel;
    }

    public bool CopyItemAsImageToDataObject(DataObject dataObject, IWhiteboardItem item, RegionImageSettings imageSettings)
    {
        using CopyWidgetBase popup = _engineeringDocument.CreateCopyWidget();
        FrameworkElement whiteboardItem = _engineeringDocument.PrepareRegionCloneForImage(item, imageSettings, popup);
        return WpfClipboard.CopyItemAsImageToDataObject(dataObject, whiteboardItem);
    }

    public RtfTree PrepareRtf(IEnumerable<IRtfItemBase> items, bool isSavingWholeDocument)
    {
        Size pageSize = new Size(_worksheetPageManager.PageLayout.PageWidth, _worksheetPageManager.PageLayout.PageHeight);
        return RtfDocConstructor.PrepareRtf(items, pageSize, ItemLocationStrategy.GetPageBodySize, isSavingWholeDocument);
    }

    private Rect CalculateItemMeaningfulPartBounds(IWhiteboardItem whiteboardItem, Rect cloneBounds, Size rtfContentFullSize)
    {
        Point itemRectLocationInWhiteboard = ItemLocationStrategy.GetItemRectLocationInWhiteboard(whiteboardItem);
        itemRectLocationInWhiteboard.Offset(cloneBounds.X, cloneBounds.Y);
        Rect? itemClipping = ItemLocationStrategy.GetItemClipping(whiteboardItem, cloneBounds, out Rect? stickingPartRect);
        Rect descendantBounds = _worksheetItemManager.GetDescendantBounds(whiteboardItem);
        if (itemClipping.HasValue && DebugTools.AssertNotNull(whiteboardItem as FrameworkElement, null).Passed)
        {
            rtfContentFullSize = ClipToCloneBounds(descendantBounds, cloneBounds, rtfContentFullSize, itemClipping.Value);
        }
        if (stickingPartRect.HasValue)
        {
            Rect stickingPart = stickingPartRect.Value;
            if (!stickingPart.IsEmpty)
            {
                stickingPart = stickingPartRect.Value;
                if (stickingPart.Height != 0.0)
                {
                    stickingPart = stickingPartRect.Value;
                    if (stickingPart.Width != 0.0)
                    {
                        itemRectLocationInWhiteboard.Y = _worksheetPageManager.PageLayout.PageBodyHeight * (double)(_worksheetPageManager.GetPageIndex(itemRectLocationInWhiteboard.Y, roundUpIfNeeded: false) + 1);
                        rtfContentFullSize.Height += ClipToCloneBounds(descendantBounds, cloneBounds, rtfContentFullSize, stickingPartRect.Value).Height;
                    }
                }
            }
        }
        return new Rect(itemRectLocationInWhiteboard, rtfContentFullSize);
    }

    private static Size ClipToCloneBounds(Rect originalBounds, Rect cloneBounds, Size rtfContentFullSize, Rect clipRectGeometry)
    {
        Rect originalClip = Rect.Intersect(originalBounds, clipRectGeometry);
        Rect cloneClip = Rect.Intersect(cloneBounds, clipRectGeometry);
        if (originalClip.Height < originalBounds.Height)
        {
            rtfContentFullSize.Height = Math.Min(cloneClip.Height, rtfContentFullSize.Height);
        }
        if (originalClip.Width < originalBounds.Width)
        {
            rtfContentFullSize.Width = Math.Min(cloneClip.Width, rtfContentFullSize.Width);
        }
        return rtfContentFullSize;
    }

    private BitmapSource CreateImage(IWhiteboardItem whiteboardItem, RegionImageSettings imageSettings, out Rect cloneBounds)
    {
        // The result local precedes the using variable in Mathcad's local slots.
        BitmapSource image;
        using (CopyWidgetBase popup = _engineeringDocument.CreateCopyWidget())
        {
            FrameworkElement frameworkElement = _engineeringDocument.PrepareRegionCloneForImage(whiteboardItem, imageSettings, popup);
            cloneBounds = VisualTreeHelper.GetDescendantBounds(frameworkElement);
            image = ImageUtils.CreateBitmapFromElementUsingScreenDpi(frameworkElement);
        }
        return image;
    }

    public RtfTree CreateText(IRichTextWithEmbeddedItem richText)
    {
        return RtfHelper.TextboxToRtf(richText.WhiteboardItems.Any() ? richText.CloneRichText(_engineeringDocument) : richText, richText.WhiteboardItems.Count);
    }
}
