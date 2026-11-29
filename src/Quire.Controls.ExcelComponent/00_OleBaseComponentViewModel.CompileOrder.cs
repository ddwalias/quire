using System;
using System.Collections.Generic;
using System.Windows;
using Quire.Controls.Core;
using Quire.Controls.Whiteboard;
using Quire.Core;
using Quire.Undo;

using System.Windows.Input;
using Quire.Calculation.Core;
using Quire.Controls.ExcelComponent.Model;
using Quire.Controls.ExcelComponent.View;
using Quire.Controls.Mathboard;
using Quire.Wpf;
using Quire.Calculation;
using Quire;
using System.Linq;
using System.Windows.Documents;
using Quire.Controls.Core.Whiteboard;
namespace Quire.Controls.ExcelComponent.ViewModel;

public abstract partial class OleBaseComponentViewModel
{
    // Compile-order device: Roslyn numbers closures by member position, so the members sit in Mathcad's declaration order.
    private RelayCommand _toggleInputSectionVisibilityCommand;

    private RelayCommand _toggleOutputSectionVisibilityCommand;

    public ICommand ToggleInputSectionVisibilityCommand => _toggleInputSectionVisibilityCommand ?? (_toggleInputSectionVisibilityCommand = new RelayCommand(param =>
    {
        CommandBuffer.Execute(new ToggleSectionVisibilityCommand(this, isInputSection: true));
    }));

    public ICommand ToggleOutputSectionVisibilityCommand => _toggleOutputSectionVisibilityCommand ?? (_toggleOutputSectionVisibilityCommand = new RelayCommand(param =>
    {
        CommandBuffer.Execute(new ToggleSectionVisibilityCommand(this, isInputSection: false));
    }));

    private static readonly Type _typeOfThis = typeof(OleBaseComponentViewModel);

    public static readonly RoutedCommand ToggleInputSectionVisibility = new RoutedCommand("ToggleInputSectionVisibility", _typeOfThis);

    public static readonly RoutedCommand ToggleOutputSectionVisibility = new RoutedCommand("ToggleOutputSectionVisibility", _typeOfThis);

    private readonly OleBaseComponentModel _model;

    private bool _isInputSectionVisible;

    private bool _isOutputSectionVisible;

    protected internal static IOleBaseComponentItemManager OleComponentItemMgr => global::Quire.Controls.ExcelComponent.Model.OleBaseComponentModel.OleComponentItemMgr;

    protected OleBaseComponentViewModel(OleBaseComponentModel model, Size? gridCellSize)
        : this(model, new RestrictedAreaAlignmentGrid(gridCellSize))
    {
    }

    protected OleBaseComponentViewModel(OleBaseComponentModel model, IRestrictedAreaAlignmentGrid grid)
        : base(model, grid)
    {
        _model = (OleBaseComponentModel)_mathboardModel;
        Init();
    }

    protected OleBaseComponentViewModel(OleBaseComponentViewModel original)
        : base(original)
    {
        _model = (OleBaseComponentModel)_mathboardModel;
        _alignmentGrid = new RestrictedAreaAlignmentGrid(original._alignmentGrid.GridCellSize);
        Init();
        _isInputSectionVisible = original._isInputSectionVisible;
        _isOutputSectionVisible = original._isOutputSectionVisible;
        InputSectionActualHeight = original.InputSectionActualHeight;
        OutputSectionActualHeight = original.OutputSectionActualHeight;
        ContentSize = original.ContentSize;
    }

    private void Init()
    {
        _model.PropertyChanged += (o, e) =>
        {
            OnPropertyChanged(e.PropertyName);
        };
        _model.OleComponentChildErrorChanged += wrapper =>
        {
            IndicateHiddenErrors();
        };
        InputItems = new WhiteboardItemsCollection();
        OutputItems = new WhiteboardItemsCollection();
        SectionsMinimumHeight = DefaultSectionsMinimumHeight;
        ContentSize = new Size(300.0, 300.0);
        _isInputSectionVisible = true;
        _isOutputSectionVisible = true;
    }

    public virtual void EndInit()
    {
    }

    public bool ShouldAlignOleContainerItemWithGridLines => OutputSectionExists;

    private double AlignHeightWithGridLines(double height, bool isOleContainerItem)
    {
        // Single exit: Release IL returns the value through one local, an early return differs.
        double alignedHeight;
        if (!isOleContainerItem || ShouldAlignOleContainerItemWithGridLines)
        {
            alignedHeight = Math.Round(height / _alignmentGrid.GridCellSize.Height) * _alignmentGrid.GridCellSize.Height;
        }
        else
        {
            alignedHeight = height;
        }
        return alignedHeight;
    }

    private void ClearRestrictedArea()
    {
        if (OleContainerItem != null)
        {
            ((IRestrictedAreaAlignmentGrid)_alignmentGrid).RestrictedAreas.Remove(OleContainerItem);
        }
    }

    private void SetRestrictedArea()
    {
        if (OleContainerItem != null)
        {
            Pair<double, double> value = new Pair<double, double>(InputSectionActualHeight, InputSectionActualHeight + OleContainerItemHeight);
            Dictionary<object, Pair<double, double>> restrictedAreas = ((IRestrictedAreaAlignmentGrid)_alignmentGrid).RestrictedAreas;
            if (restrictedAreas.ContainsKey(OleContainerItem))
            {
                restrictedAreas[OleContainerItem] = value;
            }
            else
            {
                restrictedAreas.Add(OleContainerItem, value);
            }
        }
    }

    public void IndicateHiddenErrors()
    {
        bool hasHiddenError = false;
        if (!IsInputSectionVisible)
        {
            hasHiddenError = InputItems.Any(item => item is ICalculatableInfo calculatableInfo && calculatableInfo.ErrorCount > 0);
        }
        if (!hasHiddenError && !IsOutputSectionVisible)
        {
            hasHiddenError = OutputItems.Any(item => item is ICalculatableInfo calculatableInfo && calculatableInfo.ErrorCount > 0);
        }
        _model.SetErrorInHiddenSection(hasHiddenError);
    }

    public EngineError Error => _model.Error;

    public IOleContainerItem OleContainerItem => _model.OleContainerItem;

    private void SetOleContainerItem(IOleContainerItem container)
    {
        if (DebugTools.DevAssert(OleContainerItem == null && container != null, null).Failed)
        {
            return;
        }
        _model.OleContainerItem = container;
        IOleContainerItemViewModel viewModel = container.ViewModel;
        if (DebugTools.AssertNotNull(viewModel, null).Passed)
        {
            viewModel.MinSizeChanged += OleContainerMinSizeChanged;
        }
        OleComponentItemMgr.ExecuteOnLoad(OleContainerItem, () =>
        {
            for (uint i = 0u; i < _model.BlockSectionCount; i++)
            {
                if (string.IsNullOrEmpty(_sectionIndicators[i].Text))
                {
                    _sectionIndicators[i].Text = _model.GetBlockSectionName(i);
                }
            }
            OnLoadOleContainerItem();
            UpdateSectionHeights();
        });
    }

    protected virtual void OnLoadOleContainerItem()
    {
    }

    private IOleContainerItemViewModel OleContainerItemViewModel
    {
        get
        {
            if (!DebugTools.AssertNotNull(OleContainerItem, null).Failed)
            {
                return OleContainerItem.ViewModel;
            }
            return null;
        }
    }

    internal double OleContainerItemTop
    {
        get
        {
            if (OleContainerItem != null)
            {
                Point itemOleComponentLocation = OleComponentItemMgr.GetItemOleComponentLocation(OleContainerItem);
                return itemOleComponentLocation.Y;
            }
            return double.NaN;
        }
        set
        {
            if (OleContainerItem != null)
            {
                ClearRestrictedArea();
                Point nearestIntersectionPointDisregardingBounds = _alignmentGrid.GetNearestIntersectionPointDisregardingBounds(new Point(0.0, value), GridRestriction.Assert, Direction.Down);
                OleComponentItemMgr.SetItemOleComponentLocation(OleContainerItem, nearestIntersectionPointDisregardingBounds);
                base.SetItemLocation(OleContainerItem, default);
                SetRestrictedArea();
            }
        }
    }

    internal Size OleContainerItemSize
    {
        get
        {
            if (OleContainerItem != null)
            {
                return OleComponentItemMgr.GetSize(OleContainerItem);
            }
            return Size.Empty;
        }
    }

    protected double OleContainerItemHeight
    {
        get
        {
            Size oleContainerItemSize = OleContainerItemSize;
            return oleContainerItemSize.Height;
        }
    }

    protected double OleContainerItemWidth
    {
        get
        {
            Size oleContainerItemSize = OleContainerItemSize;
            return oleContainerItemSize.Width;
        }
    }

    public abstract bool OutputSectionExists { get; }

    public WhiteboardItemsCollection InputItems { get; private set; }

    public WhiteboardItemsCollection OutputItems { get; private set; }

    public bool IsInputSectionVisible
    {
        get
        {
            return _isInputSectionVisible;
        }
        set
        {
            SetInputSectionVisibilityState(value);
        }
    }

    protected void SetInputSectionVisibilityState(bool bVisible, bool bMoveInsertionPoint = true)
    {
        if (IsInputSectionVisible != bVisible)
        {
            _isInputSectionVisible = bVisible;
            OnPropertyChanged("IsInputSectionVisible");
            DeselectItems();
            UpdateMinimumHeight();
            if (IsInputSectionVisible)
            {
                ContentHeight += InputSectionIndicator.Height;
            }
            else
            {
                ContentHeight -= InputSectionIndicator.Height;
            }
            SetRestrictedArea();
            if ((OleContainerItem != null && WhiteboardViewModel.WhiteboardItemMgr.IsItemLoaded(OleContainerItem)) & bMoveInsertionPoint)
            {
                if (IsInputSectionVisible)
                {
                    if (IsOutputSectionVisible)
                    {
                        Point insertionPoint = InsertionPoint;
                        insertionPoint.Offset(0.0, InputSectionActualHeight - _alignmentGrid.GridCellSize.Height);
                        InsertionPoint = _alignmentGrid.GetNearestIntersectionInDirection(insertionPoint, Direction.Down);
                    }
                    else
                    {
                        InsertionPoint = _alignmentGrid.GetNearestIntersectionInDirection(new Point(_alignmentGrid.GridCellSize.Width, InputSectionActualTop), Direction.Down);
                    }
                }
                else if (IsOutputSectionVisible)
                {
                    Rect val = new Rect(0.0, OutputSectionIndicator.Top, OleContainerItemWidth, OutputSectionIndicator.Height);
                    if (!val.Contains(InsertionPoint))
                    {
                        InsertionPoint = _alignmentGrid.GetNearestIntersectionInDirection(new Point(_alignmentGrid.GridCellSize.Width, OutputSectionActualTop), Direction.Down);
                    }
                    else
                    {
                        InsertionPoint = new Point(InsertionPoint.X, InsertionPoint.Y - InputSectionIndicator.Height);
                    }
                }
                else
                {
                    IsCrosshairVisible = false;
                }
            }
            IndicateHiddenErrors();
        }
    }

    private double InputSectionActualTop
    {
        get
        {
            if (!IsInputSectionVisible)
            {
                return 0.0;
            }
            return InputSectionIndicator.Top;
        }
    }

    public double InputSectionActualHeight
    {
        get
        {
            if (!IsInputSectionVisible)
            {
                return 0.0;
            }
            return InputSectionIndicator.Height;
        }
        set
        {
            if (IsInputSectionVisible || InputSectionIndicator.Height == 0.0)
            {
                InputSectionIndicator.Height = value;
            }
        }
    }

    public bool IsOutputSectionVisible
    {
        get
        {
            if (OutputSectionExists)
            {
                return _isOutputSectionVisible;
            }
            return false;
        }
        set
        {
            SetOutputSectionVisibilityState(value);
        }
    }

    protected void SetOutputSectionVisibilityState(bool bVisible, bool bMoveInsertionPoint = true)
    {
        if (IsOutputSectionVisible != bVisible)
        {
            _isOutputSectionVisible = bVisible;
            OnPropertyChanged("IsOutputSectionVisible");
            UpdateMinimumHeight();
            DeselectItems();
            bool flag = (OleContainerItem != null && WhiteboardViewModel.WhiteboardItemMgr.IsItemLoaded(OleContainerItem)) & bMoveInsertionPoint;
            if (IsOutputSectionVisible)
            {
                ContentHeight += OutputSectionIndicator.Height;
                if (flag && !IsInputSectionVisible)
                {
                    InsertionPoint = _alignmentGrid.GetNearestIntersectionInDirection(new Point(_alignmentGrid.GridCellSize.Width, OutputSectionActualTop), Direction.Down);
                }
            }
            else
            {
                if (flag)
                {
                    if (IsInputSectionVisible)
                    {
                        Rect val = new Rect(0.0, InputSectionIndicator.Top, OleContainerItemWidth, InputSectionIndicator.Height);
                        if (!val.Contains(InsertionPoint))
                        {
                            InsertionPoint = _alignmentGrid.GetNearestIntersectionInDirection(new Point(_alignmentGrid.GridCellSize.Width, InputSectionActualTop), Direction.Down);
                        }
                    }
                    else
                    {
                        IsCrosshairVisible = false;
                    }
                }
                ContentHeight -= OutputSectionIndicator.Height;
            }
            IndicateHiddenErrors();
        }
    }

    private double OutputSectionActualTop => InputSectionActualHeight + OleContainerItemHeight;

    public double OutputSectionActualHeight
    {
        get
        {
            if (!IsOutputSectionVisible)
            {
                return 0.0;
            }
            return OutputSectionIndicator.Height;
        }
        set
        {
            if (IsOutputSectionVisible || OutputSectionIndicator.Height == 0.0)
            {
                OutputSectionIndicator.Height = value;
            }
        }
    }

    public SectionIndicatorInfo InputSectionIndicator
    {
        get
        {
            return _sectionIndicators[0];
        }
        set
        {
            _sectionIndicators[0] = value;
        }
    }

    public SectionIndicatorInfo OutputSectionIndicator
    {
        get
        {
            return _sectionIndicators[1];
        }
        set
        {
            _sectionIndicators[1] = value;
        }
    }

    private void UpdateSectionHeights()
    {
        SetRestrictedArea();
        SetIndicatorsDimensions();
        OutputSectionActualHeight = ContentSize.Height - OutputSectionActualTop;
    }

    private bool ExpandSectionIfNeeded(IWhiteboardItem item)
    {
        return ExpandSectionIfNeeded(new IWhiteboardItem[1] { item });
    }

    private bool ExpandSectionIfNeeded(IEnumerable<IWhiteboardItem> items)
    {
        bool result = false;
        if (!IsInputSectionVisible && InputItems.Any(items.Contains<IWhiteboardItem>))
        {
            SetInputSectionVisibilityState(bVisible: true, bMoveInsertionPoint: false);
            result = true;
        }
        if (!IsOutputSectionVisible && OutputItems.Any(items.Contains<IWhiteboardItem>))
        {
            SetOutputSectionVisibilityState(bVisible: true, bMoveInsertionPoint: false);
            result = true;
        }
        return result;
    }

    private void DeselectItems()
    {
        if (HasSelectedItems)
        {
            List<IWhiteboardItem> list = new List<IWhiteboardItem>();
            IEnumerable<IWhiteboardItem> enumerable = InputItems.Intersect(SelectedItems);
            IEnumerable<IWhiteboardItem> enumerable2 = OutputItems.Intersect(SelectedItems);
            bool flag = !enumerable.IsNullOrEmpty();
            bool hasOutputSelection = !enumerable2.IsNullOrEmpty();
            bool hasSelectionInBothSections = hasOutputSelection & flag;
            if ((!IsInputSectionVisible & hasSelectionInBothSections) || (!IsOutputSectionVisible & hasSelectionInBothSections))
            {
                list.AddRange(SelectedItems);
            }
            else
            {
                if (!IsInputSectionVisible & flag)
                {
                    list.AddRange(enumerable);
                }
                if (!IsOutputSectionVisible & hasOutputSelection)
                {
                    list.AddRange(enumerable2);
                }
            }
            UnSelectItems(list);
        }
        if (ActiveItem != null && ((!IsInputSectionVisible && InputItems.Contains(ActiveItem)) || (!IsOutputSectionVisible && OutputItems.Contains(ActiveItem))))
        {
            ActiveItem = null;
        }
    }

    protected override void SetupCommandBindings()
    {
        base.SetupCommandBindings();
        CreateCommandBinding(ToggleInputSectionVisibility, ToggleInputSectionVisibilityCommand.Execute);
        CreateCommandBinding(ToggleOutputSectionVisibility, ToggleOutputSectionVisibilityCommand.Execute);
    }

    protected override void HandleChildItemGotFocus(IWhiteboardItem item)
    {
        ExpandSectionIfNeeded(item);
        base.HandleChildItemGotFocus(item);
    }

    protected override SeparateOverlappedItemsCommand CreateSeparateOverlappedItemsCommand(IEnumerable<IWhiteboardItem> itemsToSeparate, Dimension dimension)
    {
        return new SeparateOverlappedItemsCommand(this, itemsToSeparate, dimension, allowGrowthDownOrRight: true, OleComponentItemMgr);
    }

    protected override void ActivateItem(IWhiteboardItem item)
    {
        WhiteboardViewModel.WhiteboardItemMgr.SuppressBringIntoViewIfNeededAndExecute(item, () =>
        {
            base.ActivateItem(item);
        }, WhiteboardViewModel.WhiteboardItemMgr.IsSuppressBringIntoView(OleContainerItem));
    }

    protected override void SimulateItemClickAndFireActivated(IWhiteboardItem item, Point location, int numberOfClicks)
    {
        if (item == OleContainerItem)
        {
            Activate(isActive: true);
            return;
        }
        WhiteboardViewModel.WhiteboardItemMgr.SuppressBringIntoViewIfNeededAndExecute(item, () =>
        {
            base.SimulateItemClickAndFireActivated(item, location, numberOfClicks);
        }, WhiteboardViewModel.WhiteboardItemMgr.IsSuppressBringIntoView(OleContainerItem));
    }

    public override PasteItemsCommand GetPasteItemsCommand(string commandName, IDictionary<IWhiteboardItem, Point> pasteItemsAtLocation)
    {
        return new PasteOleComponentItemsCommand(this, commandName, pasteItemsAtLocation);
    }

    public override bool FindOncePrivate(string text, bool startFromCaret, LogicalDirection direction, FindOptions options, List<Pair<int, int>> subscriptPositions)
    {
        if (WhiteboardItems == null)
        {
            return false;
        }
        IWhiteboardItem activeItem = ActiveOrSelectedItems.FirstOrDefault();
        Point startPoint = (activeItem != null) ? GetItemLocation(activeItem) : ((direction == LogicalDirection.Forward) ? new Point(double.NegativeInfinity, double.NegativeInfinity) : new Point(double.PositiveInfinity, double.PositiveInfinity));
        IEnumerable<WhiteboardItemSearchRestrictor> restrictors = from restrictor in ((direction == LogicalDirection.Forward) ? WhiteboardItems.Where(item =>
            {
                return _whiteboardModel.PositionComparer.Compare(startPoint, GetItemLocation(item)) <= 0;
            }) : WhiteboardItems.Where(item =>
            {
                return _whiteboardModel.PositionComparer.Compare(GetItemLocation(item), startPoint) <= 0;
            }).Reverse()).Select(WhiteboardItemSearchRestrictor.TryCreateFindRestrictor)
            where restrictor != null
            select restrictor;
        bool found = false;
        foreach (WhiteboardItemSearchRestrictor restrictor in restrictors)
        {
            if (found)
            {
                break;
            }
            if (!IsInputSectionVisible && InputItems.Contains(restrictor.SearchableRegion as IWhiteboardItem))
            {
                SetInputSectionVisibilityState(bVisible: true);
            }
            else if (!IsOutputSectionVisible && OutputItems.Contains(restrictor.SearchableRegion as IWhiteboardItem))
            {
                SetOutputSectionVisibilityState(bVisible: true);
            }
            found = restrictor.FindOnce(text, startFromCaret, direction, options, subscriptPositions);
            startFromCaret = false;
        }
        return found;
    }

    public override bool IsCrosshairVisible
    {
        get
        {
            if (base.IsCrosshairVisible)
            {
                if (!IsInputSectionVisible)
                {
                    return IsOutputSectionVisible;
                }
                return true;
            }
            return false;
        }
        set
        {
            base.IsCrosshairVisible = value && (IsInputSectionVisible || IsOutputSectionVisible);
        }
    }

    public override bool CanAddItems
    {
        get
        {
            if (base.CanAddItems)
            {
                return IsCrosshairVisible;
            }
            return false;
        }
    }

    protected override bool IsValidInsertionPoint(Point pt)
    {
        return !((IRestrictedAreaAlignmentGrid)_alignmentGrid).IsWithinRestrictedArea(pt);
    }

    protected override Point GetNextIntersectionForMove(Point currentLocation, Direction direction)
    {
        return ((IRestrictedAreaAlignmentGrid)_alignmentGrid).GetNextIntersectionIgnoringRestrictedAreas(currentLocation, direction);
    }

    public override void FireChildCausedResize(Size oldSize, Size newSize)
    {
        base.FireChildCausedResize(oldSize, newSize);
        UpdateSectionHeights();
    }

    protected override void SelectedItemsAddNew(IEnumerable<IWhiteboardItem> items)
    {
        items = items.Where(item => !item.Equals(OleContainerItem)).ToList();
        if (items.Any())
        {
            ExpandSectionIfNeeded(items);
            base.SelectedItemsAddNew(items);
        }
    }

    protected override void HandleItemRemoved(IWhiteboardItem item)
    {
        if (InputItems.Contains(item))
        {
            InputItems.Remove(item);
        }
        else if (OutputItems.Contains(item))
        {
            OutputItems.Remove(item);
        }
        base.HandleItemRemoved(item);
    }

    protected override bool CanTraverse(FocusNavigationDirection direction)
    {
        bool result = false;
        IWhiteboardItem whiteboardItem = PredictFocus(direction);
        if (whiteboardItem != null)
        {
            result = !(whiteboardItem is FrameworkElement frameworkElement) || frameworkElement.IsVisible;
        }
        return result;
    }

    public override void TabInto(FocusNavigationDirection dir)
    {
        IWhiteboardItem target = (dir == FocusNavigationDirection.Next) ? WhiteboardItems.First(item => WhiteboardViewModel.WhiteboardItemMgr.IsTabNavigatable(item)) : WhiteboardItems.Last(item => WhiteboardViewModel.WhiteboardItemMgr.IsTabNavigatable(item));
        if (target is FrameworkElement { IsVisible: not false })
        {
            WhiteboardViewModel.WhiteboardItemMgr.TabInto(target, dir);
        }
        else
        {
            Activate(isActive: true);
        }
    }

    public override Vector? NavigateInto(Direction direction, Point point)
    {
        Vector? val = null;
        IOleContainerItem oleContainerItem = GetChildItemFromLocation(point) as IOleContainerItem;
        switch (direction)
        {
            case Direction.Left:
                if (oleContainerItem != null)
                {
                    val = new Vector(-OleContainerItemWidth - _alignmentGrid.GridCellSize.Width, 0.0);
                }
                break;
            case Direction.Right:
                if (oleContainerItem != null)
                {
                    val = new Vector(OleContainerItemWidth + _alignmentGrid.GridCellSize.Width, 0.0);
                }
                break;
            case Direction.Up:
                if (oleContainerItem != null || (!IsInputSectionVisible && !IsOutputSectionVisible))
                {
                    val = new Vector(0.0, -OleContainerItemHeight - _alignmentGrid.GridCellSize.Height);
                }
                break;
            case Direction.Down:
                if (oleContainerItem != null || (!IsInputSectionVisible && !IsOutputSectionVisible))
                {
                    val = new Vector(0.0, OleContainerItemHeight + _alignmentGrid.GridCellSize.Height);
                }
                break;
        }
        return val ?? base.NavigateInto(direction, point);
    }

    public override Point GetItemLocation(IWhiteboardItem item)
    {
        return OleComponentItemMgr.GetItemOleComponentLocation(item);
    }

    public override void SetItemLocation(IWhiteboardItem item, Point location)
    {
        Point location2 = location;
        if (item == OleContainerItem)
        {
            OleComponentItemMgr.SetItemOleComponentLocation(item, location);
            SetRestrictedArea();
            return;
        }
        if (OutputItems.Contains(item))
        {
            location2.Offset(0.0, -(InputSectionIndicator.Height + OleContainerItemHeight));
        }
        if (location2.Y.IsGreaterThanOrEqual(0.0) && location2.X.IsGreaterThanOrEqual(0.0))
        {
            OleComponentItemMgr.SetItemOleComponentLocation(item, location);
            base.SetItemLocation(item, location2);
        }
        _model.UpdateCustomErrorBasedOnPlacement(item);
    }

    public override void AddItemAtLocation(IWhiteboardItem item, Point location)
    {
        if (!IsInputSectionVisible)
        {
            location.Offset(0.0, InputSectionIndicator.Height);
        }
        base.AddItemAtLocation(item, location);
    }

    private readonly IList<IWhiteboardItem> _itemsToBeAdded = new List<IWhiteboardItem>();

    protected override void HandleItemAdded(IWhiteboardItem item)
    {
        base.HandleItemAdded(item);
        if (item is IOleContainerItem oleContainerItem)
        {
            SetOleContainerItem(oleContainerItem);
            OleComponentItemMgr.ExecuteOnLoad(OleContainerItem, () =>
            {
                _itemsToBeAdded.Each(AddItemToAppropriateSection);
                _itemsToBeAdded.Clear();
            });
        }
        else if (OleContainerItem != null)
        {
            OleComponentItemMgr.ExecuteOnLoad(OleContainerItem, () =>
            {
                AddItemToAppropriateSection(item);
            });
        }
        else
        {
            _itemsToBeAdded.Add(item);
        }
    }

    private void AddItemToAppropriateSection(IWhiteboardItem item)
    {
        Point itemOleComponentLocation = OleComponentItemMgr.GetItemOleComponentLocation(item);
        Point itemOleComponentLocation2 = OleComponentItemMgr.GetItemOleComponentLocation(OleContainerItem);
        double num = itemOleComponentLocation2.Y + OleContainerItemHeight;
        if (itemOleComponentLocation.Y < num)
        {
            if (OutputItems.Contains(item))
            {
                OutputItems.Remove(item);
            }
            WhiteboardViewModel.WhiteboardItemMgr.SetItemLocation(item, itemOleComponentLocation);
            if (!InputItems.Contains(item))
            {
                InputItems.Add(item);
            }
        }
        else
        {
            Point point = itemOleComponentLocation;
            point.Y -= num;
            if (InputItems.Contains(item))
            {
                InputItems.Remove(item);
            }
            WhiteboardViewModel.WhiteboardItemMgr.SetItemLocation(item, point);
            if (!OutputItems.Contains(item))
            {
                OutputItems.Add(item);
            }
        }
        IndicateHiddenErrors();
    }

    public override IEnumerable<IWhiteboardItem> RecursivelyEnumerateDescendantItemssBypassWhiteboard()
    {
        return WhiteboardViewModel.RecursivelyEnumerateDescendantsIgnoringTypes(WhiteboardItems, typeof(IOleContainerItem));
    }

    protected override bool ItemsOverlapped(IEnumerable<IWhiteboardItem> items)
    {
        return OleComponentItemMgr.ItemsOverlapped(items);
    }

    public override Rect GetItemRect(IWhiteboardItem item)
    {
        Rect itemRect = OleComponentItemMgr.GetItemRect(item);
        if (!IsInputSectionVisible)
        {
            itemRect.Offset(0.0, -InputSectionIndicator.Height);
        }
        return itemRect;
    }

    public override IEnumerable<IWhiteboardItem> SortItemsByLocation(IEnumerable<IWhiteboardItem> items, bool descending)
    {
        return OleComponentItemMgr.SortItemsByLocation(items, descending);
    }

    protected override IWhiteboardItem GetChildItemFromLocation(Point oleContainerItemPoint)
    {
        if (!IsInputSectionVisible)
        {
            oleContainerItemPoint.Offset(0.0, InputSectionIndicator.Height);
        }
        return WhiteboardItems.Reverse().FirstOrDefault(whiteboardItem =>
        {
            return OleComponentItemMgr.GetItemRect(whiteboardItem).ContainsAccountingForMeasurementError(oleContainerItemPoint);
        });
    }

    protected override void SetInsertionPoint(Point insertionPoint)
    {
        DebugTools.DevAssert(OleContainerItemTop.IsValid(), null);
        double num;
        Size gridCellSize = Grid.GridCellSize;
        num = gridCellSize.Height / 2.0;
        if (IsInputSectionVisible && insertionPoint.Y.IsBetween(OleContainerItemTop - num, OleContainerItemTop, isInclusive: false))
        {
            insertionPoint.Y -= num;
        }
        else if (IsOutputSectionVisible && insertionPoint.Y.IsBetween(OutputSectionActualTop, OutputSectionActualTop + num, isInclusive: false))
        {
            insertionPoint.Y += num;
        }
        base.SetInsertionPoint(insertionPoint);
        Point insertionPoint2;
        if (IsInputSectionVisible && !IsOutputSectionVisible)
        {
            insertionPoint2 = InsertionPoint;
            DebugTools.DevAssert(insertionPoint2.Y.IsLessThan(OleContainerItemTop), null);
        }
        else if (!IsInputSectionVisible && IsOutputSectionVisible)
        {
            insertionPoint2 = InsertionPoint;
            DebugTools.DevAssert(insertionPoint2.Y.IsGreaterThan(OutputSectionActualTop), null);
        }
    }

    public override bool IsValidLocation(IWhiteboardItem item, IDictionary<IWhiteboardItem, Point> newLocations, bool allowGrowthDownOrRight)
    {
        if (!newLocations.Keys.Contains(OleContainerItem))
        {
            Point location = newLocations[item];
            double containerBottom = OleContainerItemTop + OleContainerItemHeight;
            if (OutputItems.Contains(item) && location.Y <= containerBottom)
            {
                return false;
            }
        }
        IDictionary<IWhiteboardItem, Point> adjustedLocations = newLocations;
        if (!IsInputSectionVisible)
        {
            adjustedLocations = newLocations.ToDictionary(origEntry => origEntry.Key, origEntry =>
            {
                Point value = origEntry.Value;
                value.Offset(0.0, -InputSectionIndicator.Height);
                return value;
            });
        }
        return base.IsValidLocation(item, adjustedLocations, allowGrowthDownOrRight);
    }

    public override bool HandleMouseDown(IWhiteboardControl sender, Point position, MouseButton button)
    {
        if (button == MouseButton.Right && sender is IOleBaseComponentControl)
        {
            Rect itemRect = WhiteboardViewModel.WhiteboardItemMgr.GetItemRect(OleContainerItem);
            itemRect.Offset(0.0, OleContainerItemTop);
            if (itemRect.Contains(position))
            {
                return true;
            }
        }
        return base.HandleMouseDown(sender, position, button);
    }

    public override void RestoreSavedState()
    {
        if (IsInputSectionVisible || IsOutputSectionVisible)
        {
            base.RestoreSavedState();
        }
    }

    public Size Measure(Size availableSize)
    {
        WhiteboardItems.Each(item =>
        {
            OleComponentItemMgr.Measure(item, availableSize);
        });
        return availableSize;
    }

    private Size GetOleContainerItemMinSize(bool useDefault = false)
    {
        Size result = useDefault ? OleContainerItemViewModel.DefaultMinSize : OleContainerItemViewModel.MinSize;
        result.Height = AlignHeightWithGridLines(result.Height, isOleContainerItem: true);
        return result;
    }

    private void OleContainerMinSizeChanged(bool allowResize)
    {
        MinimumSize = FindMinimumSize();
        Size oleContainerItemMinSize = GetOleContainerItemMinSize();
        if (allowResize && (OleContainerItemSize.Height < oleContainerItemMinSize.Height || OleContainerItemSize.Width < oleContainerItemMinSize.Width))
        {
            ForceOleComponentResizeDueToOleContainerItemResize(setExplicitMinHeight: false);
        }
    }

    protected void ForceOleComponentResizeDueToOleContainerItemResize(bool setExplicitMinHeight)
    {
        bool isInternalResizing = IsInternalResizing;
        IsInternalResizing = true;
        Size oleContainerItemMinSize = GetOleContainerItemMinSize();
        Size oleContainerItemSize = OleContainerItemSize;
        double num = Math.Max(oleContainerItemMinSize.Width, oleContainerItemSize.Width);
        double newHeight = setExplicitMinHeight ? oleContainerItemMinSize.Height : Math.Max(oleContainerItemMinSize.Height, oleContainerItemSize.Height);
        Size newSize = new Size(num, newHeight);
        SetItemSize(OleContainerItem, newSize);
        OnResizeOleContainerItem();
        IsInternalResizing = isInternalResizing;
    }

    internal double SectionsMinimumHeight { get; set; }

    private double GetMinimumContentHeight(double containerHeight)
    {
        double num = 0.0;
        if (IsInputSectionVisible)
        {
            num = SectionsMinimumHeight;
        }
        if (IsOutputSectionVisible)
        {
            num += SectionsMinimumHeight;
        }
        return num + containerHeight;
    }

    private double GetMinimumContentHeight()
    {
        if (DebugTools.AssertNotNull(OleContainerItemViewModel, null).Passed)
        {
            return GetMinimumContentHeight(GetOleContainerItemMinSize().Height);
        }
        return 0.0;
    }

    private void UpdateMinimumHeight()
    {
        _strictMinimumSize.Height = GetMinimumContentHeight();
        MinimumHeight = _strictMinimumSize.Height;
    }

    protected Size FindMinimumSize(bool useDefault)
    {
        if (DebugTools.AssertNotNull(OleContainerItemViewModel, null).Passed)
        {
            return _strictMinimumSize = FindMinimumSize(GetOleContainerItemMinSize(useDefault));
        }
        return default;
    }

    private Size FindMinimumSize(Size oleContainerItemMinimalSize)
    {
        double num;
        double contentHeight;
        if (IsResizing || IsInternalResizing)
        {
            num = Math.Max(oleContainerItemMinimalSize.Width, GetRightMostItemEdge(InputItems.Union(OutputItems)));
            contentHeight = AlignHeightWithGridLines(oleContainerItemMinimalSize.Height, isOleContainerItem: true);
            if (IsInputSectionVisible)
            {
                contentHeight += Math.Max(InputSectionActualHeight, GetLowestItemEdge(InputItems));
            }
            if (IsOutputSectionVisible)
            {
                contentHeight += Math.Max(OutputSectionActualHeight, GetLowestItemEdge(OutputItems) - OutputSectionActualTop);
            }
        }
        else
        {
            num = oleContainerItemMinimalSize.Width;
            contentHeight = GetMinimumContentHeight(AlignHeightWithGridLines(oleContainerItemMinimalSize.Height, isOleContainerItem: true));
        }
        return new Size(num, contentHeight);
    }

    protected override Size FindMinimumSize()
    {
        return FindMinimumSize(useDefault: false);
    }

    protected override Size StrictMinimumSize => _strictMinimumSize;

    private void OnResizeOleContainerItem()
    {
        SetRestrictedArea();
    }

    private Size AdjustOleContainerItemSize(Size oleContainerItemSize)
    {
        double num = AlignHeightWithGridLines(oleContainerItemSize.Height, isOleContainerItem: true);
        double heightReduction = oleContainerItemSize.Height - num;
        ContentSize = new Size(ContentSize.Width, ContentSize.Height - heightReduction);
        oleContainerItemSize.Height = num;
        OleComponentItemMgr.SetSize(OleContainerItem, oleContainerItemSize);
        OnResizeOleContainerItem();
        return oleContainerItemSize;
    }

    public override void UpdateSizeLimits(Size maximumSize)
    {
        SectionsMinimumHeight = DefaultSectionsMinimumHeight;
        base.UpdateSizeLimits(MaximumSize);
    }

    protected double DefaultSectionsMinimumHeight
    {
        get
        {
            Size gridCellSize = Grid.GridCellSize;
            return gridCellSize.Height * 3.0;
        }
    }

    protected Size OleContainerItemInitialSize
    {
        get
        {
            Size result = OleContainerItemViewModel.EstablishInitialSize();
            result.Height = AlignHeightWithGridLines(result.Height, isOleContainerItem: true);
            return result;
        }
    }

    internal void SetInitialSize()
    {
        DebugTools.DevAssert(IsInputSectionVisible && (IsOutputSectionVisible || !OutputSectionExists), null);
        Size oleContainerItemInitialSize = OleContainerItemInitialSize;
        double sectionTop = GetSectionInitialHeight();
        OleContainerItemTop = sectionTop;
        InputSectionIndicator.Height = OleContainerItemTop;
        double inputSectionsHeight = InputSectionActualHeight + (OutputSectionExists ? sectionTop : 0.0);
        double width = oleContainerItemInitialSize.Width;
        double contentHeight = oleContainerItemInitialSize.Height + inputSectionsHeight;
        SetItemSize(OleContainerItem, oleContainerItemInitialSize);
        MinimumSize = FindMinimumSize();
        double outputOverflow = 0.0;
        if (OutputSectionExists)
        {
            double outputHeight = contentHeight - OutputSectionActualTop;
            if (DebugTools.DevAssert(outputHeight.IsGreaterThanOrEqual(SectionsMinimumHeight), null).Passed)
            {
                OutputSectionActualHeight = outputHeight;
            }
            else
            {
                outputOverflow = SectionsMinimumHeight - outputHeight;
                OutputSectionActualHeight = SectionsMinimumHeight;
            }
        }
        else
        {
            OutputSectionActualHeight = SectionsMinimumHeight;
        }
        ContentSize = new Size(width, contentHeight + outputOverflow);
        SetRestrictedArea();
    }

    protected abstract double GetSectionInitialHeight();

    internal void OnSizeChanged(object sender, SizeChangedEventArgs eArgs)
    {
        Size originalSize;
        Size adjustedSize;
        if (eArgs.PreviousSize == default(Size))
        {
            return;
        }
        originalSize = new Size
        {
            Width = OleContainerItemWidth,
            Height = OleContainerItemHeight
        };
        adjustedSize = originalSize;
        if (eArgs.HeightChanged)
        {
            adjustedSize.Height = Math.Max(GetOleContainerItemMinSize(false).Height, eArgs.NewSize.Height - InputSectionActualHeight - OutputSectionActualHeight);
        }
        if (eArgs.WidthChanged)
        {
            adjustedSize.Width = eArgs.NewSize.Width;
        }
        if (IsResizing || IsInternalResizing)
        {
            if (_previousResizeData == null)
            {
                _previousResizeData = FillOleComponentResizeData(eArgs.PreviousSize);
            }
            if (eArgs.HeightChanged)
            {
                OnResizeOleContainerItem();
                if (IsPointInDeadArea(InsertionPoint, OleContainerItemTop))
                {
                    NavigateInto(Direction.Down, new Point(InsertionPoint.X, InsertionPoint.Y + Grid.GridCellSize.Height));
                }
            }
        }
        else
        {
            adjustedSize = AdjustOleContainerItemSize(adjustedSize);
        }
        if (adjustedSize != originalSize)
        {
            SetItemSize(OleContainerItem, adjustedSize, DragMode.None);
        }
        UpdateSectionHeights();
    }

    private bool IsInternalResizing { get; set; }

    internal bool IsResizing
    {
        get
        {
            return OleContainerItem.IsResizing;
        }
        set
        {
            OleContainerItem.IsResizing = value;
            if (value)
            {
                DebugTools.DevAssert(_previousResizeData == null, null);
                return;
            }
            AdjustOleContainerItemSize(OleContainerItemSize);
            ReconcileOutputItemsLocations();
            MinimumSize = FindMinimumSize();
            _previousResizeData = null;
        }
    }

    private Size _strictMinimumSize;

    public override Size ResizeAndNotify(IEnumerable<IWhiteboardItem> list, Size oldSize)
    {
        Size newSize = oldSize;
        List<IWhiteboardItem> affectedItems = new List<IWhiteboardItem>();
        IEnumerable<IWhiteboardItem> inputItems = list.Intersect(InputItems);
        if (IsInputSectionVisible && inputItems.Any() && !list.Contains(OleContainerItem))
        {
            double lowestItemEdge = GetLowestItemEdge(inputItems);
            if (lowestItemEdge > InputSectionActualHeight)
            {
                OleContainerItemTop = (_alignmentGrid as IRestrictedAreaAlignmentGrid).GetNextIntersectionIgnoringRestrictedAreas(new Point(0.0, lowestItemEdge), Direction.Down).Y;
                InputSectionIndicator.Height = OleContainerItemTop;
                ReconcileOutputItemsLocations();
                newSize.Height = OleContainerItemTop + OleContainerItemHeight + OutputSectionActualHeight;
            }
            affectedItems.AddRange(inputItems);
        }
        if (list.Contains(OleContainerItem))
        {
            OleContainerItemTop = OleComponentItemMgr.GetItemOleComponentLocation(OleContainerItem).Y;
            InputSectionIndicator.Height = OleContainerItemTop;
            OutputItems.Each(item =>
            {
                Point itemOleComponentLocation = OleComponentItemMgr.GetItemOleComponentLocation(item);
                itemOleComponentLocation.Y -= InputSectionIndicator.Height + OleContainerItemHeight;
                WhiteboardViewModel.WhiteboardItemMgr.SetItemLocation(item, itemOleComponentLocation);
            });
            double height = (IsInputSectionVisible ? OleContainerItemTop : 0.0) + OleContainerItemHeight + OutputSectionActualHeight;
            if (height > newSize.Height)
            {
                newSize.Height = height;
            }
        }
        IEnumerable<IWhiteboardItem> outputItems = list.Intersect(OutputItems);
        if (outputItems.Any())
        {
            double lowestOutputEdge = GetLowestItemEdge(outputItems);
            if (lowestOutputEdge > oldSize.Height)
            {
                lowestOutputEdge = AlignHeightWithGridLines(lowestOutputEdge + 0.5 * _alignmentGrid.GridCellSize.Height, isOleContainerItem: false);
                OutputSectionIndicator.Height = lowestOutputEdge - OutputSectionActualTop;
                newSize.Height = InputSectionActualHeight + OleContainerItemHeight + OutputSectionActualHeight;
            }
            affectedItems.AddRange(outputItems);
        }
        double rightMostItemEdge = GetRightMostItemEdge(affectedItems);
        if (rightMostItemEdge > oldSize.Width)
        {
            newSize.Width = rightMostItemEdge;
        }
        if (newSize != ContentSize)
        {
            FireChildCausedResize(ContentSize, newSize);
        }
        UpdateSectionHeights();
        OnResizeOleContainerItem();
        IEnumerable<IWhiteboardItem> sortedItems = SortItemsByLocation(list, descending: false);
        _model.UpdateCalculationPosition(sortedItems);
        return newSize;
    }

    protected override void HandleChildSizeChanged(IWhiteboardItem item, Size oldSize, Size newSize)
    {
        Size contentSize;
        if (InputItems.Contains(item))
        {
            if (IsInputSectionVisible)
            {
                contentSize = ContentSize;
                double itemBottom = GetItemBottom(item);
                double itemRightEdge;
                int numberOfLines;
                IEnumerable<IWhiteboardItem> itemsToMove;
                Point nextIntersectionIgnoringRestrictedAreas;
                if (itemBottom.IsGreaterThan(InputSectionActualHeight))
                {
                    nextIntersectionIgnoringRestrictedAreas = (_alignmentGrid as IRestrictedAreaAlignmentGrid).GetNextIntersectionIgnoringRestrictedAreas(new Point(0.0, itemBottom), Direction.Down);
                    numberOfLines = (int)((nextIntersectionIgnoringRestrictedAreas.Y - OleContainerItemTop) / Grid.GridCellSize.Height);
                    itemsToMove = WhiteboardItems.Except(InputItems);
                    CommandBuffer.ExecuteAndAttach(new PushItemsDownCommand(this, numberOfLines, itemsToMove));
                    contentSize.Height = OleContainerItemTop + OleContainerItemHeight + OutputSectionActualHeight;
                }
                itemRightEdge = GetItemRightEdge(item);
                if (itemRightEdge.IsGreaterThan(ContentSize.Width))
                {
                    contentSize.Width = itemRightEdge;
                }
                if (!ContentSize.IsEqualTo(contentSize))
                {
                    FireChildCausedResize(ContentSize, contentSize);
                }
            }
        }
        else if (OutputItems.Contains(item) && IsOutputSectionVisible)
        {
            base.HandleChildSizeChanged(item, oldSize, newSize);
            double contentHeight = ContentHeight;
            double gridRowCount = (contentHeight / _alignmentGrid.GridCellSize.Height).Ceiling();
            double alignedContentHeight = gridRowCount * _alignmentGrid.GridCellSize.Height;
            ContentHeight = alignedContentHeight;
            OutputSectionActualHeight = ContentSize.Height - OutputSectionActualTop;
        }
        UpdateSectionHeights();
    }

    private bool IsPointInDeadArea(Point point, double oleContainerItemTop)
    {
        Rect val = new Rect(new Point(0.0, oleContainerItemTop), OleContainerItemSize);
        return val.Contains(point);
    }

    private void ReconcileOutputItemsLocations()
    {
        UpdateItemsLocation(isOutput: true);
    }

    public override void InsertVerticalSpace(int numberOfLines, bool pushInsertionPoint, bool ignoreItemsOnCurrentLine)
    {
        Point insertionPoint = InsertionPoint;
        if (insertionPoint.Y < InputSectionActualHeight)
        {
            InputSectionActualHeight += (double)numberOfLines * Grid.GridCellSize.Height;
        }
        InsertSpaceCommand command = new InsertSpaceCommand(this, numberOfLines, pushInsertionPoint, ignoreItemsOnCurrentLine, new IWhiteboardItem[] { OleContainerItem });
        command.Execute();
    }

    private bool CheckCanDeleteInInput()
    {
        double height = Grid.GridCellSize.Height;
        DoubleComparer defaultDoubleComparer = DoubleComparer.DefaultDoubleComparer;
        double inputHeightAfterDeletion = OleContainerItemTop - height;
        if (defaultDoubleComparer.Compare(inputHeightAfterDeletion, SectionsMinimumHeight) == -1)
        {
            return false;
        }
        return !InputItems.Any(item =>
        {
            Rect itemRect = GetItemRect(item);
            if (itemRect.Bottom.IsGreaterThanOrEqual(inputHeightAfterDeletion))
            {
                Point location = GetItemLocation(item);
                double y = location.Y;
                location = InsertionPoint;
                return y.IsLessThanOrEqual(location.Y);
            }
            return false;
        });
    }

    private bool CheckCanDeleteInOutput(Direction direction)
    {
        double height = Grid.GridCellSize.Height;
        DoubleComparer comparer = DoubleComparer.DefaultDoubleComparer;
        double containerBottom = InputSectionActualHeight + OleContainerItemSize.Height;
        double oneCellBelowContainer = containerBottom + height;
        double outputHeightAfterDeletion = ContentHeight - containerBottom - height;
        double oneCellAboveContentBottom = ContentHeight - height;
        if (comparer.Compare(outputHeightAfterDeletion, SectionsMinimumHeight) == -1)
        {
            return false;
        }
        bool canDelete = true;
        int includeItemOnRow = 0;
        if (direction == Direction.Up)
        {
            includeItemOnRow = -1;
            canDelete = !OutputItems.Any(item =>
            {
                double top = GetItemRect(item).Y - item.VerticalAlignmentOffset;
                if (top <= oneCellBelowContainer)
                {
                    return comparer.Compare(top, InsertionPoint.Y) >= 0;
                }
                return false;
            });
        }
        if (canDelete)
        {
            canDelete = !OutputItems.Any(item =>
            {
                Rect itemRect = GetItemRect(item);
                if (itemRect.Bottom > oneCellAboveContentBottom)
                {
                    return comparer.Compare(itemRect.Top, InsertionPoint.Y) <= includeItemOnRow;
                }
                return false;
            });
        }
        return canDelete;
    }

    protected override bool CanDeleteVerticalSpace(Direction direction)
    {
        Point insertionPoint = InsertionPoint;
        if (insertionPoint.Y <= InputSectionActualHeight ? CheckCanDeleteInInput() : CheckCanDeleteInOutput(direction))
        {
            return base.CanDeleteVerticalSpace(direction);
        }
        return false;
    }

    public override void DeleteVerticalSpaceAbove(int numberOfLines)
    {
        DeleteSpaceCommandForOleComponent command = new DeleteSpaceCommandForOleComponent(this, numberOfLines, Direction.Up);
        command.Execute();
    }

    public override void DeleteVerticalSpaceBelow(int numberOfLines)
    {
        DeleteSpaceCommandForOleComponent command = new DeleteSpaceCommandForOleComponent(this, numberOfLines, Direction.Down);
        command.Execute();
    }

    protected override void HandleCarriageReturn()
    {
        if (ActiveOrSelectedItems.IsNullOrEmpty())
        {
            InsertVerticalSpace(1, pushInsertionPoint: true, ignoreItemsOnCurrentLine: false);
            return;
        }
        double height = Grid.GridCellSize.Height;
        Point insertionPointAfterCarriageReturn = GetInsertionPointAfterCarriageReturn();
        bool flag = insertionPointAfterCarriageReturn.Y < OleContainerItemTop + OleContainerItemSize.Height && insertionPointAfterCarriageReturn.Y >= OleContainerItemTop - height / 2.0;
        if ((insertionPointAfterCarriageReturn.Y > ContentHeight) | flag)
        {
            if (flag)
            {
                InsertionPoint = new Point(insertionPointAfterCarriageReturn.X, insertionPointAfterCarriageReturn.Y - height);
            }
            InsertVerticalSpace(1, pushInsertionPoint: true, ignoreItemsOnCurrentLine: true);
        }
        InsertionPoint = insertionPointAfterCarriageReturn;
    }

    protected override void SetIndicatorsDimensions()
    {
        if (OutputSectionActualTop.IsValid())
        {
            OutputSectionIndicator.Top = OutputSectionActualTop;
        }
    }

    public override void HandleGridCellSizeChanged(Size oldSize, Size newSize)
    {
        Point insertionPoint = InsertionPoint;
        bool flag = insertionPoint.Y > OleContainerItemTop;
        if (flag)
        {
            insertionPoint.Y -= OutputSectionActualTop;
        }
        double num = newSize.Width / oldSize.Width;
        double heightScale = newSize.Height / oldSize.Height;
        Grid.GridCellSize = newSize;
        MaximumSize = new Size(MaximumSize.Width * num, MaximumSize.Height * heightScale);
        UpdateSizeLimits(MaximumSize);
        UpdateItemsLocation(isOutput: false, num, heightScale);
        InputSectionIndicator.Height = 0.0;
        OleContainerItemTop = Math.Max(Math.Max(OleContainerItemTop * heightScale, SectionsMinimumHeight), GetLowestItemEdge(InputItems));
        InputSectionIndicator.Height = OleContainerItemTop;
        OleContainerItem.ViewModel.MinSizeChanged -= OleContainerMinSizeChanged;
        OleContainerItem.IsResizing = true;
        Size oleContainerItemMinSize = GetOleContainerItemMinSize(false);
        OleComponentItemMgr.SetSize(OleContainerItem, new Size(Math.Max(oleContainerItemMinSize.Width, OleContainerItemSize.Width * num), Math.Max(oleContainerItemMinSize.Height, OleContainerItemSize.Height * heightScale)));
        OleContainerItem.IsResizing = false;
        SetRestrictedArea();
        OleContainerItem.ViewModel.MinSizeChanged += OleContainerMinSizeChanged;
        UpdateItemsLocation(isOutput: true, num, heightScale);
        OutputSectionIndicator.Top = OutputSectionActualTop;
        double outputSectionContentHeight = GetLowestItemEdge(OutputItems) - OutputSectionActualTop;
        OutputSectionIndicator.Height = Math.Max(outputSectionContentHeight, Math.Max(AlignHeightWithGridLines(OutputSectionIndicator.Height * heightScale, isOleContainerItem: false), SectionsMinimumHeight));
        UpdateSizeLimits(MaximumSize);
        ContentSize = new Size(Math.Max(OleContainerItemSize.Width, GetRightMostItemEdge(InputItems.Union(OutputItems))), OutputSectionActualTop + OutputSectionActualHeight);
        if (IsCrosshairVisible)
        {
            double insertionX = insertionPoint.X * num;
            double insertionY = insertionPoint.Y * heightScale;
            if (insertionX < newSize.Width)
            {
                insertionX = newSize.Width;
            }
            if (insertionY < newSize.Height)
            {
                insertionY = newSize.Height;
            }
            InsertionPoint = ((!flag) ? new Point(insertionX, insertionY) : new Point(insertionX, OutputSectionActualTop + insertionY));
        }
    }

    private void UpdateItemsLocation(bool isOutput, double xRatio = 1.0, double yRatio = 1.0)
    {
        List<IWhiteboardItem> list = (isOutput ? OutputItems : InputItems).ToList();
        double num = (isOutput ? (InputSectionIndicator.Height + OleContainerItemHeight) : 0.0);
        foreach (IWhiteboardItem item in list)
        {
            Point itemLocation = OleComponentItemMgr.GetItemLocation(item);
            Point itemOleComponentLocation = OleComponentItemMgr.GetItemOleComponentLocation(item);
            Point location = new Point(itemLocation.X * xRatio, itemLocation.Y * yRatio);
            Point val = new Point(itemOleComponentLocation.X * xRatio, num + itemLocation.Y * yRatio);
            if (!val.IsEqualTo(itemOleComponentLocation))
            {
                OleComponentItemMgr.SetItemOleComponentLocation(item, val);
                base.SetItemLocation(item, location);
            }
        }
    }

    public IResizeData StoreResizeData(Size oldSize, Size newSize)
    {
        IResizeData result;
        if (IsResizing && _previousResizeData != null)
        {
            result = _previousResizeData;
            _previousResizeData = null;
        }
        else
        {
            result = FillOleComponentResizeData(oldSize);
        }
        return result;
    }

    public void RestoreResizeData(IResizeData resizeData)
    {
        OleComponentResizeData oleComponentResizeData = (OleComponentResizeData)resizeData;
        if (oleComponentResizeData != null)
        {
            Size oldSize = oleComponentResizeData.OldSize;
            if (oleComponentResizeData.InputSectionHeight <= 0.0)
            {
                if (IsInputSectionVisible)
                {
                    oldSize.Height += InputSectionActualHeight;
                }
            }
            else if (!IsInputSectionVisible && DebugTools.DevAssert(oldSize.Height > oleComponentResizeData.InputSectionHeight, null).Passed)
            {
                oldSize.Height -= oleComponentResizeData.InputSectionHeight;
            }
            if (oleComponentResizeData.OutputSectionHeight <= 0.0)
            {
                if (IsOutputSectionVisible)
                {
                    oldSize.Height += OutputSectionActualHeight;
                }
            }
            else if (!IsOutputSectionVisible && DebugTools.DevAssert(oldSize.Height > oleComponentResizeData.OutputSectionHeight, null).Passed)
            {
                oldSize.Height -= oleComponentResizeData.OutputSectionHeight;
            }
            ContentSize = oldSize;
            Size oleContainerItemMinSize = GetOleContainerItemMinSize(false);
            Size oleContainerItemSize = oleComponentResizeData.OleContainerItemSize;
            Size size = new Size
            {
                Width = Math.Max(oleContainerItemMinSize.Width, oleContainerItemSize.Width),
                Height = Math.Max(oleContainerItemMinSize.Height, oleContainerItemSize.Height)
            };
            OleContainerItemTop = oleComponentResizeData.OleContainerItemTop;
            SetItemSize(OleContainerItem, size, DragMode.None);
            InputSectionActualHeight = OleContainerItemTop;
            OutputSectionActualHeight = ContentHeight - InputSectionActualHeight - OleContainerItemHeight;
            ReconcileOutputItemsLocations();
        }
    }

    private OleComponentResizeData _previousResizeData;

    private OleComponentResizeData FillOleComponentResizeData(Size oldSize)
    {
        Dictionary<IWhiteboardItem, Point> locationMap = OutputItems.ToDictionary(item => item, GetItemLocation);
        Size oldMinSize = FindMinimumSize(OleContainerItemSize);
        return new OleComponentResizeData(oldSize, oldMinSize, OleContainerItemTop, OleContainerItemWidth, OleContainerItemHeight, InputSectionActualHeight, OutputSectionActualHeight, locationMap);
    }

    public bool CanInsertOutputExpression
    {
        get
        {
            bool result = false;
            if (IsCrosshairVisible)
            {
                result = new Rect(0.0, OutputSectionActualTop, OleContainerItemWidth, OutputSectionActualHeight).ContainsAccountingForMeasurementError(InsertionPoint);
            }
            return result;
        }
    }

    public bool CanInsertInputExpression
    {
        get
        {
            bool result = false;
            if (IsCrosshairVisible)
            {
                result = new Rect(0.0, InputSectionActualTop, OleContainerItemWidth, InputSectionActualHeight).ContainsAccountingForMeasurementError(InsertionPoint);
            }
            return result;
        }
    }

    protected void PostClone()
    {
        WhiteboardItems.Each(HandleItemAdded);
    }
}
