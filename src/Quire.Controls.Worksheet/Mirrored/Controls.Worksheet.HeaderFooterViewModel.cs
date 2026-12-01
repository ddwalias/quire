using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using Quire.Controls.Core;
using Quire.Controls.Core.BookmarkTags;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.ExcelComponent;
using Quire.Controls.Whiteboard;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

internal partial class HeaderFooterViewModel
{
    public static partial class PropertyNames
    {
        public const string Margin = "Margin";
    }

    private Thickness _margin;

    public WhiteboardItemsCollection CommonItems { get; private set; }

    public WhiteboardItemsCollection UniqueItems { get; private set; }

    public event Action<IPageNumberControl> PageNumberControlMoved = delegate
    {
    };

    public void UpdateItemLocationsAfterGridSizeChanged(Size oldGridCellSize)
    {
        foreach (IWhiteboardItem item in WhiteboardItems.ToList())
        {
            Point itemLocation = GetItemLocation(item);
            Point value = new Point(itemLocation.X / oldGridCellSize.Width, itemLocation.Y / oldGridCellSize.Height);
            SetItemLocation(item, Grid.ConvertGridCoordinatesToDips(value));
        }
    }

    public bool WorksheetHandleDelete()
    {
        if (SelectedItems.Count() > 0)
        {
            DeleteSelectedItems();
            return true;
        }
        return false;
    }

    public event Action<Direction, bool> NavigateOutOfHeaderFooter;

    public event Action<bool> PageNumberControlActivated = delegate
    {
    };

    public Thickness Margin
    {
        get
        {
            return _margin;
        }
        set
        {
            _margin = value;
            OnPropertyChanged("Margin");
        }
    }

    public override Point DefaultInsertionPoint
    {
        get
        {
            return new Point(0.0, 1.0);
        }
    }

    protected override void SetContentWidth(double newWidth)
    {
        _strictMinimumSize.Width = newWidth;
        base.SetContentWidth(newWidth);
        WhiteboardItems.OfType<IResizeToFitWhiteboardItem>().Each((IResizeToFitWhiteboardItem whiteboardItem) =>
        {
            ResizeItemToFit(whiteboardItem, assertIsNotReady: false);
        });
    }

    protected override void SetContentHeight(double newHeight)
    {
        _strictMinimumSize.Height = newHeight;
        base.SetContentHeight(newHeight);
        WhiteboardItems.OfType<IResizeToFitWhiteboardItem>().Each((IResizeToFitWhiteboardItem whiteboardItem) =>
        {
            ResizeItemToFit(whiteboardItem, assertIsNotReady: false);
        });
    }

    public HeaderFooterViewModel(IWhiteboardModel model, bool handleUserInput, Size? gridCellSize)
        : base(model, handleUserInput, gridCellSize)
    {
        Initialize();
    }

    private new void Initialize()
    {
        WhiteboardItems.ParentSupportsInputsOutputs = false;
        CommonItems = new WhiteboardItemsCollection();
        UniqueItems = new WhiteboardItemsCollection();
        MaximumSize = new Size(double.PositiveInfinity, double.PositiveInfinity);
        CreateCommandBinding(EditingCommands.MoveDownByPage, (object param) =>
        {
            NavigateOutOfHeaderFooter(Direction.Down, true);
        });
        CreateCommandBinding(EditingCommands.MoveUpByPage, (object param) =>
        {
            NavigateOutOfHeaderFooter(Direction.Up, true);
        });
    }

    private Size _strictMinimumSize;

    protected override Size StrictMinimumSize
    {
        get
        {
            return _strictMinimumSize;
        }
    }

    protected override void HandleItemAdded(IWhiteboardItem item)
    {
        base.HandleItemAdded(item);
        if (IsUniqueItem(item))
        {
            UniqueItems.Add(item);
        }
        else
        {
            CommonItems.Add(item);
        }
        if (HandleUserInput)
        {
            IResizeToFitWhiteboardItem resizeToFitWhiteboardItem = item as IResizeToFitWhiteboardItem;
            if (resizeToFitWhiteboardItem != null)
            {
                ResizeItemToFit(resizeToFitWhiteboardItem, assertIsNotReady: false);
                resizeToFitWhiteboardItem.RequestResizeToFitOrClearRestriction += HandleRequestResizeToFitOrClearRestriction;
            }
        }
        IExcelComponentControl excelComponentControl = item as IExcelComponentControl;
        if (excelComponentControl != null)
        {
            excelComponentControl.CollapseToIconicIfUnsetState(GetItemIsInPasting(item));
        }
        DependencyObject dependencyObject = item as DependencyObject;
        if (dependencyObject != null)
        {
            BookmarkTag.ClearBookmarkTag(dependencyObject);
        }
    }

    protected override void HandleItemRemoved(IWhiteboardItem item)
    {
        base.HandleItemRemoved(item);
        if (IsUniqueItem(item))
        {
            UniqueItems.Remove(item);
        }
        else
        {
            CommonItems.Remove(item);
        }
        if (item is IResizeToFitWhiteboardItem resizeToFitWhiteboardItem)
        {
            resizeToFitWhiteboardItem.RequestResizeToFitOrClearRestriction -= HandleRequestResizeToFitOrClearRestriction;
        }
    }

    private void HandleRequestResizeToFitOrClearRestriction(IResizeToFitWhiteboardItem element)
    {
        ResizeItemToFit(element, assertIsNotReady: true);
    }

    private void ResizeItemToFit(IResizeToFitWhiteboardItem item, bool assertIsNotReady)
    {
        if (item.ResizeState == ResizeToFitState.ResizingNotInitialized)
        {
            if (assertIsNotReady)
            {
                DebugTools.FailAssertion(null, Array.Empty<object>());
            }
            return;
        }
        if (item.ResizeState != ResizeToFitState.ResizingEnabled)
        {
            WhiteboardViewModel.WhiteboardItemMgr.ClearMaxSize(item);
            return;
        }
        Size size = WhiteboardViewModel.WhiteboardItemMgr.GetSize(item);
        if (DebugTools.DevAssert(size.Width.IsValid() && size.Height.IsValid(), null).Failed)
        {
            return;
        }
        Point itemLocation = WhiteboardViewModel.WhiteboardItemMgr.GetItemLocation(item);
        if (ContentWidth == 0.0 || ContentHeight == 0.0)
        {
            return;
        }
        double maxWidth = ContentWidth + Margin.Right - itemLocation.X;
        double maxHeight = ContentHeight + Margin.Bottom - itemLocation.Y;
        Size newSize;
        double aspectRatio;
        if (maxWidth.IsLessThanOrEqual(0.0) || maxHeight.IsLessThanOrEqual(0.0))
        {
            return;
        }
        newSize = size;
        aspectRatio = newSize.Width / newSize.Height;
        if ((maxWidth / maxHeight).IsGreaterThan(aspectRatio))
        {
            maxWidth = maxHeight * aspectRatio;
        }
        else
        {
            maxHeight = maxWidth / aspectRatio;
        }
        if (newSize.Height.IsGreaterThan(maxHeight))
        {
            newSize.Height = maxHeight;
            newSize.Width = newSize.Height * aspectRatio;
            maxWidth = Math.Min(maxWidth, newSize.Width);
        }
        if (newSize.Width.IsGreaterThan(maxWidth))
        {
            newSize.Width = maxWidth;
            newSize.Height = newSize.Width / aspectRatio;
            maxHeight = Math.Min(maxHeight, newSize.Height);
        }
        if (!newSize.Equals(size))
        {
            WhiteboardViewModel.WhiteboardItemMgr.SetSize(item, newSize);
        }
        WhiteboardViewModel.WhiteboardItemMgr.SetMaxSize(item, new Size(maxWidth, maxHeight));
    }

    protected override void DirectionalMoveHandler(Direction direction)
    {
        DirectionalMoveHandler(direction, allowGrowthDownOrRight: false);
    }

    public override Point GetItemLocation(IWhiteboardItem item)
    {
        if (DebugTools.IsDebug)
        {
            DependencyObject dependencyObject = item as DependencyObject;
            if (dependencyObject != null)
            {
                DebugTools.DevAssert(!dependencyObject.HasLocalValue(WorksheetControl.WorksheetLeftProperty) && !dependencyObject.HasLocalValue(WorksheetControl.WorksheetTopProperty), null);
            }
        }
        return base.GetItemLocation(item);
    }

    public override void SetItemLocation(IWhiteboardItem item, Point location)
    {
        if (DebugTools.IsDebug && item is DependencyObject dependencyObject)
        {
            DebugTools.DevAssert(!dependencyObject.HasLocalValue(WorksheetControl.WorksheetLeftProperty) && !dependencyObject.HasLocalValue(WorksheetControl.WorksheetTopProperty), null);
        }
        base.SetItemLocation(item, location);
        if (item is IPageNumberControl pageNumberControl)
        {
            PageNumberControlMoved(pageNumberControl);
        }
        if (item is IResizeToFitWhiteboardItem resizeToFitItem)
        {
            ResizeItemToFit(resizeToFitItem, assertIsNotReady: false);
        }
    }

    public override void Paste(IDictionary<IWhiteboardItem, Point> pasteItemsAtLocation)
    {
        if (pasteItemsAtLocation.Keys.OfType<PageNumberControl>().Count() > 0 && !UniqueItems.IsNullOrEmpty())
        {
            pasteItemsAtLocation.Remove(pasteItemsAtLocation.Keys.OfType<PageNumberControl>().First());
        }
        if (pasteItemsAtLocation.IsNullOrEmpty() || pasteItemsAtLocation.Any((KeyValuePair<IWhiteboardItem, Point> keyValuePair) =>
        {
            Point value = keyValuePair.Value;
            return value.Y > ContentHeight;
        }))
        {
            return;
        }
        base.Paste(pasteItemsAtLocation);
    }

    protected override void HandleCarriageReturn()
    {
        Point navigationStartLocation = GetNavigationStartLocation(Direction.Down);
        double startY = navigationStartLocation.Y;
        Rect gridArea = Grid.GridArea;
        if (startY >= gridArea.Height)
        {
            NavigateOutOfHeaderFooter(Direction.Down, false);
        }
        else
        {
            DirectionalMoveHandler(Direction.Down, allowGrowthDownOrRight: false);
        }
    }

    protected override IEnumerable<IWhiteboardItem> GetItemsAccordingTabNavigateOrder(IEnumerable<IWhiteboardItem> itemsAccordingTabDirection, FocusNavigationDirection direction, IWhiteboardItem startItem)
    {
        if (startItem == null || !itemsAccordingTabDirection.Skip(itemsAccordingTabDirection.IndexOf(startItem) + 1).Any((IWhiteboardItem item) => WhiteboardViewModel.WhiteboardItemMgr.IsTabNavigatable(item)))
        {
            return itemsAccordingTabDirection;
        }
        return itemsAccordingTabDirection.Skip(itemsAccordingTabDirection.IndexOf(startItem) + 1);
    }

    public override IWhiteboardItem ActiveItem
    {
        get
        {
            return base.ActiveItem;
        }
        set
        {
            IPageNumberControl pageNumberControl = null;
            if (ActiveItem != value)
            {
                pageNumberControl = ActiveItem as IPageNumberControl;
            }
            base.ActiveItem = value;
            if (pageNumberControl != null)
            {
                PageNumberControlActivated(false);
            }
            else if (ActiveItem is IPageNumberControl)
            {
                PageNumberControlActivated(true);
            }
        }
    }

    private static bool IsUniqueItem(IWhiteboardItem item)
    {
        return item is IPageNumberControl;
    }

    public override bool IsValidLocation(IWhiteboardItem item, IDictionary<IWhiteboardItem, Point> newLocations, bool allowGrowthDownOrRight)
    {
        if (item is IResizeToFitWhiteboardItem { ResizeState: ResizeToFitState.ResizingEnabled } resizeToFitWhiteboardItem)
        {
            Point location = newLocations[resizeToFitWhiteboardItem];
            Size size = WhiteboardViewModel.WhiteboardItemMgr.GetSize(resizeToFitWhiteboardItem);
            if (DebugTools.DevAssert(size.Width.IsValid() && size.Height.IsValid(), null).Failed)
            {
                return true;
            }
            double maxX = ContentWidth + Margin.Right - size.Width;
            double maxY = ContentHeight + Margin.Bottom - size.Height;
            if (location.X.IsGreaterThan(maxX) || location.Y.IsGreaterThan(maxY))
            {
                return false;
            }
        }
        return true;
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public HeaderFooterViewModel(IWhiteboardModel model, IAlignmentGrid grid)
        : base(model, grid)
    {
        Initialize();
    }
}
