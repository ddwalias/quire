using System.Linq;
using Quire.Core;
using Quire.Calculation;
using Quire.Controls.Core;
using System.Windows;

namespace Quire.Controls.Worksheet;

partial class WorksheetModel
{
    public event global::System.Action<global::Quire.Calculation.Core.ICalculatableContainer, global::Quire.Calculation.Core.ICalculatable> CalculatableAdded;
    public event global::System.Action<global::Quire.Calculation.Core.ICalculatable> CalculatableRemoved;
    public event global::System.Action<global::Quire.Calculation.Core.ICalculatable> CalculatableMoved;
    private global::Quire.Calculation.Core.Support.CalculatableChildHider _childHider;
    public global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable> CalculatableChildren => _childHider.CalculatableChildren;
    public bool ContainsSymbolicEvaluation => CalculatableChildren.Any((global::Quire.Calculation.Core.ICalculatable child) => child is global::Quire.Calculation.Core.ICanContainSymbolicCalculation canContainSymbolicCalculation && canContainSymbolicCalculation.ContainsSymbolicEvaluation);
    public void HandleScriptingRunWorksheetRecalculate(bool flag) => FireCalculationOptionUpdated("RunScriptingOnRecalculate", flag);
    public event global::System.Func<string> GetEngineVersion;
    public event global::System.Action StartEvaluating;
    public event global::System.Action StopEvaluating;
    public event global::System.Action<global::Quire.Calculation.Core.UnitSystems, global::System.Collections.Generic.List<global::Quire.Calculation.Core.UnitDescriptor>, global::System.Collections.Generic.List<global::Quire.Calculation.Core.UnitDescriptor>> UnitSystemUpdated;
    public event global::System.Action<bool> SimplifyUnitsFlagUpdated;
    public event global::System.Action<string, object> CalculationOptionUpdated;
    public event global::System.Action<string, object> SystemVariableUpdated;
    public event global::System.Action RecalculateAllRequested;
    public event global::System.Action<global::Quire.Calculation.Core.ICalculatable> CalculateNowRequested;
    public event global::System.Action StartAutoCalc;
    public event global::System.Action StopAutoCalc;
    public event global::System.Action<global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable>> CommitAndNotifyDependentCalculatables;
    public event Action ContextUnloaded = () => { };
    public event global::System.Action<int, global::System.Windows.Threading.DispatcherPriority> WaitForCalculationIdle;
    public event global::System.Func<string, object> GetEngineOption;
    private bool _isCalculating;
    public bool IsCalculating
    {
        get => _isCalculating;
        set
        {
            if (_isCalculating != value)
            {
                _isCalculating = value;
                FirePropertyChanged(nameof(IsCalculating));
            }
        }
    }
    public bool EvaluatingEnabled { get; set; }
    private global::System.Collections.Generic.IEnumerable<object> GetCalculatables()
    {
        foreach (global::Quire.Controls.Core.IWhiteboardItem item in WhiteboardItems)
        {
            yield return item;
            if (item is global::Quire.Controls.Core.IORegions.IIORegion region)
            {
                global::System.Collections.Generic.IList<global::Quire.Calculation.Core.ICalculatable> calculationOverrides = InputOutputRegionManager.GetCalculationOverrides(region);
                if (calculationOverrides != null)
                {
                    foreach (global::Quire.Calculation.Core.ICalculatable item2 in calculationOverrides)
                    {
                        yield return item2;
                    }
                }
            }
        }
    }
    private void FireCalculatableAdded(global::Quire.Calculation.Core.ICalculatable calc)
    {
        if (CalculatableAdded == null)
        {
            return;
        }
        CalculatableAdded(this, calc);
    }
    private void FireCalculatableRemoved(global::Quire.Calculation.Core.ICalculatable calc)
    {
        if (CalculatableRemoved != null)
        {
            CalculatableRemoved(calc);
        }
    }
    private void FireCalculatableMoved(global::Quire.Calculation.Core.ICalculatable calc)
    {
        if (CalculatableMoved != null)
        {
            CalculatableMoved(calc);
        }
    }
    private void InitializeCalculation()
    {
        _childHider = new global::Quire.Calculation.Core.Support.CalculatableChildHider(GetCalculatables(), FireCalculatableAdded, FireCalculatableRemoved, FireCalculatableMoved, adoptCalculatableContainerChildren: true);
        WhiteboardItems.RangeChanged += HandleCollectionChangedForCalculation;
        _calculationBinder.BindTo(this);
        FireStartEvaluating();
    }
    private void FireStartEvaluating()
    {
        if (StartEvaluating != null)
        {
            StartEvaluating();
        }
    }
    private void FireStopEvaluating()
    {
        if (StopEvaluating != null)
        {
            StopEvaluating();
        }
    }
    private void FireStartAutoCalc()
    {
        if (StartAutoCalc != null)
        {
            StartAutoCalc();
        }
    }
    private void FireStopAutoCalc()
    {
        if (StopAutoCalc != null)
        {
            StopAutoCalc();
        }
    }
    private void HandleCollectionChangedForCalculation(object sender, global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case global::System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                e.NewItems.Cast<object>().Each(HandleItemAdded);
                break;
            case global::System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                e.OldItems.Cast<object>().Each(HandleItemRemoved);
                break;
            case global::System.Collections.Specialized.NotifyCollectionChangedAction.Move:
                e.NewItems.Cast<object>().Each(HandleItemMoved);
                break;
            default:
                global::Quire.DebugTools.FailAssertion("Unsupported action: {0}", e.Action);
                break;
        }
    }
    private void HandleItemMoved(object item)
    {
        CommitItemIfNeeded(item as global::Quire.Controls.Core.IWhiteboardItem);
        _childHider.ChildMoved(item);
        if (item is global::Quire.Controls.Core.IORegions.IIORegion region)
        {
            InputOutputRegionManager.HandleElementRemovedFromParentContainer(region);
            InputOutputRegionManager.HandleElementAddedToParentContainer(region);
        }
    }
    private void HandleItemRemoved(object item)
    {
        _childHider.ChildRemoved(item);
        if (item is global::Quire.Controls.Core.IORegions.IIORegion region)
        {
            InputOutputRegionManager.HandleElementRemovedFromParentContainer(region);
        }
    }
    private void HandleItemAdded(object item)
    {
        _childHider.ChildAdded(item);
        if (item is global::Quire.Controls.Core.IORegions.IIORegion region)
        {
            InputOutputRegionManager.HandleElementAddedToParentContainer(region);
        }
    }
    public void CommitItemIfNeeded(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        global::Quire.Calculation.Core.ICalculatable calculatable = item as global::Quire.Calculation.Core.ICalculatable;
        if (calculatable != null)
        {
            global::Quire.Calculation.Core.ICalculatableInfo info = calculatable as global::Quire.Calculation.Core.ICalculatableInfo;
            if (info == null || !info.IsCommitted)
            {
                calculatable.Commit();
            }
        }
        global::Quire.Calculation.Core.ICalculatableContainer container = item as global::Quire.Calculation.Core.ICalculatableContainer;
        if (container != null && !(container is global::Quire.Calculation.Core.ICalculatableAggregate))
        {
            foreach (global::Quire.Calculation.Core.ICalculatable calculatableChild in container.CalculatableChildren)
            {
                global::Quire.Calculation.Core.ICalculatableInfo childInfo = calculatableChild as global::Quire.Calculation.Core.ICalculatableInfo;
                if (childInfo == null || !childInfo.IsCommitted)
                {
                    calculatableChild.Commit();
                }
            }
        }
    }
    public void CommitItem(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        if (item is global::Quire.Calculation.Core.ICalculatable calculatable)
        {
            calculatable.Commit();
        }
        if (item is global::Quire.Calculation.Core.ICalculatableContainer calculatableContainer && !(calculatableContainer is global::Quire.Calculation.Core.ICalculatableAggregate))
        {
            calculatableContainer.CalculatableChildren.Each((global::Quire.Calculation.Core.ICalculatable childCalc) =>
            {
                childCalc.Commit();
            });
        }
    }
    public void FireCommitAndNotifyDependentCalculatables(global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable> toBeCommitted)
    {
        if (CommitAndNotifyDependentCalculatables != null)
        {
            CommitAndNotifyDependentCalculatables(toBeCommitted);
        }
    }
    public void FireWaitForCalculationIdle()
    {
        FireWaitForCalculationIdle(60, global::Quire.Calculation.Core.CalcResultsProcessingPriorities.DefaultResultDispatchPriority_Background);
    }
    public void FireWaitForCalculationIdle(int seconds, global::System.Windows.Threading.DispatcherPriority priority)
    {
        if (WaitForCalculationIdle != null)
        {
            bool renderingEnabled = global::Quire.Controls.Plots.Plot3D.View.PlotGraphViewport3D.RenderingEnabled;
            try
            {
                global::Quire.Controls.Plots.Plot3D.View.PlotGraphViewport3D.RenderingEnabled = false;
                WaitForCalculationIdle(seconds, priority);
            }
            finally
            {
                global::Quire.Controls.Plots.Plot3D.View.PlotGraphViewport3D.RenderingEnabled = renderingEnabled;
            }
        }
    }
    public string EngineVersion
    {
        get
        {
            if (GetEngineVersion != null)
            {
                return GetEngineVersion();
            }
            return "No Attached Engine";
        }
    }
    private global::Quire.Controls.CalculationOptions _docCalculationOptions;
    public global::Quire.Controls.CalculationOptions DocCalculationOptions
    {
        get => _docCalculationOptions;
        set
        {
            if (_docCalculationOptions == value)
            {
                return;
            }
            if (_docCalculationOptions != null)
            {
                _docCalculationOptions.CalculationOptionChanged -= FireCalculationOptionUpdated;
                _docCalculationOptions.BinOctHexModeOptionChanged -= FireBinOctHexModeOptionUpdated;
            }
            _docCalculationOptions = value;
            _docCalculationOptions.CalculationOptionChanged += FireCalculationOptionUpdated;
            FireCalculationOptionUpdated("strict_comparisons", _docCalculationOptions.StrictComparisions);
            FireCalculationOptionUpdated("strings_indexed_from_origin", _docCalculationOptions.StringsIndexedFromOrigin);
            FireCalculationOptionUpdated("strict_singularity_checking", _docCalculationOptions.StrictSingularityChecking);
            FireCalculationOptionUpdated("units_and_constants_in_symbolics", _docCalculationOptions.UnitsAndConstantsInSymbolics);
            FireCalculationOptionUpdated("number_of_threads", _docCalculationOptions.NumberOfWorkerThreads);
            FireCalculationOptionUpdated("restricted_mode", _docCalculationOptions.RestrictedMode);
            FireCalculationOptionUpdated("symbolic_result_maximum_size", _docCalculationOptions.SymbolicResultMaximumSize);
            FireBinOctHexModeOptionUpdated("bin_oct_hex_mode", _docCalculationOptions.BinOctHexMode);
            _docCalculationOptions.BinOctHexModeOptionChanged += FireBinOctHexModeOptionUpdated;
            IsAutoCalcOn = _docCalculationOptions.IsAutoCalcOn;
            IsCalculationsEnabled = true;
        }
    }
    private void FireBinOctHexModeOptionUpdated(string binOctHexMode, object value)
    {
        global::Quire.EquationEditor.Tree.DefaultDescriptorTable.Default["NUMERIC"].BinOctHexModeOn = (bool)value;
    }
    private void FireCalculationOptionUpdated(string name, object value)
    {
        CalculationOptionUpdated?.Invoke(name, value);
    }
    private global::Quire.Controls.CalculationVariables _docCalculationVariables;
    public global::Quire.Controls.CalculationVariables DocCalculationVariables
    {
        get => _docCalculationVariables;
        set
        {
            if (_docCalculationVariables == value)
            {
                return;
            }
            if (_docCalculationVariables != null)
            {
                _docCalculationVariables.CalculationVariableChanged -= FireSystemVariableUpdated;
            }
            _docCalculationVariables = value;
            _docCalculationVariables.CalculationVariableChanged += FireSystemVariableUpdated;
            FireSystemVariableUpdated("mc_TOL", _docCalculationVariables.Tol);
            FireSystemVariableUpdated("mc_CTOL", _docCalculationVariables.CTol);
            FireSystemVariableUpdated("mc_ORIGIN", _docCalculationVariables.IndexOrigin);
            FireSystemVariableUpdated("mc_PRNCOLWIDTH", _docCalculationVariables.PRNColWidth);
            FireSystemVariableUpdated("mc_PRNPRECISION", _docCalculationVariables.PRNPrecision);
            FireSystemVariableUpdated("mc_CWD", global::Quire.Controls.CalculationVariables.EscapeDirectory(_docCalculationVariables.CurrentWorkingDirectory));
            FireSystemVariableUpdated("rand_seed", _docCalculationVariables.RandSeed);
        }
    }
    private void FireSystemVariableUpdated(string name, object value)
    {
        if (SystemVariableUpdated != null)
        {
            SystemVariableUpdated(name, value);
        }
    }
    private global::Quire.Calculation.Core.UnitSystems _defaultUnitSystem;
    public global::Quire.Calculation.Core.UnitSystems DefaultUnitSystem
    {
        get => _defaultUnitSystem;
        set
        {
            if (_defaultUnitSystem == value && value != global::Quire.Calculation.Core.UnitSystems.Custom)
            {
                return;
            }
            _defaultUnitSystem = value;
            HandleUnitSystemUpdated();
        }
    }
    private global::Quire.Calculation.Core.UnitSystems _customBaseUnitSystem;
    public global::Quire.Calculation.Core.UnitSystems CustomBaseUnitSystem
    {
        get => _customBaseUnitSystem;
        set => _customBaseUnitSystem = value;
    }
    private void FireUnitSystemUpdated(global::Quire.Calculation.Core.UnitSystems unitSystem)
    {
        if (UnitSystemUpdated != null)
        {
            UnitSystemUpdated(unitSystem, null, null);
        }
    }
    public global::System.Collections.Generic.List<global::Quire.Calculation.Core.UnitDescriptor> CustomBaseUnitDescriptors { get; set; }
    public global::System.Collections.Generic.List<global::Quire.Calculation.Core.UnitDescriptor> CustomDerivedUnitDescriptors { get; set; }
    private void HandleUnitSystemUpdated()
    {
        if (UnitSystemUpdated != null)
        {
            if (_defaultUnitSystem == global::Quire.Calculation.Core.UnitSystems.Custom)
            {
                UnitSystemUpdated(_customBaseUnitSystem, CustomBaseUnitDescriptors, CustomDerivedUnitDescriptors);
            }
            else
            {
                UnitSystemUpdated(_defaultUnitSystem, null, null);
            }
        }
    }
    private bool _simplifyUnitSystem = true;
    public bool SimplifyUnitSystem
    {
        get => _simplifyUnitSystem;
        set
        {
            if (_simplifyUnitSystem == value)
            {
                return;
            }
            _simplifyUnitSystem = value;
            FireSimplifyUnitsFlagChanged(SimplifyUnitSystem);
        }
    }
    private void FireSimplifyUnitsFlagChanged(bool simplifyUnitSystem)
    {
        if (SimplifyUnitsFlagUpdated != null)
        {
            SimplifyUnitsFlagUpdated(simplifyUnitSystem);
        }
    }
    private bool _isCalculationsEnabled;
    public bool IsCalculationsEnabled
    {
        get => _isCalculationsEnabled;
        set
        {
            if (_isCalculationsEnabled == value)
            {
                return;
            }
            _isCalculationsEnabled = value;
            if (!_isCalculationsEnabled)
            {
                FireStopEvaluating();
            }
            else
            {
                FireStartEvaluating();
            }
        }
    }
    private global::Quire.Calculation.Core.ICalculatable _lastVisibleCalculatable;
    public global::Quire.Calculation.Core.ICalculatable LastVisibleCalculatable
    {
        get => _lastVisibleCalculatable;
        set => _lastVisibleCalculatable = value;
    }
    private bool _isAutoCalcOn = true;
    public bool IsAutoCalcOn
    {
        get => _isAutoCalcOn;
        set
        {
            _isAutoCalcOn = value;
            if (_isAutoCalcOn)
                FireStartAutoCalc();
            else
                FireStopAutoCalc();
        }
    }
    public global::Quire.Controls.Worksheet.SymbolicEngine SymbolicEngine
    {
        get
        {
            global::System.Enum.TryParse(GetEngineOption("symbolic_engine").ToString(), true, out global::Quire.Controls.Worksheet.SymbolicEngine symbolicEngine);
            return symbolicEngine;
        }
    }
    public void FireRecalculateAll()
    {
        if (RecalculateAllRequested != null)
        {
            RecalculateAllRequested();
        }
    }
    public void FireCalculateNow()
    {
        if (CalculateNowRequested != null)
        {
            CalculateNowRequested(LastVisibleCalculatable);
        }
    }
    public void FireCalculateRegionNow(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        if (item is global::Quire.Calculation.Core.ICalculatable || (item is global::Quire.Calculation.Core.ICalculatableContainer && !(item is global::Quire.Calculation.Core.ICalculatableAggregate)))
        {
            if (item is global::Quire.Controls.Core.IHasPreCalculationAction hasPreCalculationAction)
            {
                hasPreCalculationAction.PreCalculationAction();
            }
            FireStopEvaluating();
            CommitItem(item);
            FireStartEvaluating();
        }
    }
    private void DisposeCalculationContext()
    {
        ContextUnloaded();
        WhiteboardItems.RangeChanged -= HandleCollectionChangedForCalculation;
        if (_docCalculationOptions != null)
        {
            _docCalculationOptions.CalculationOptionChanged -= FireCalculationOptionUpdated;
        }
        if (_docCalculationVariables != null)
        {
            _docCalculationVariables.CalculationVariableChanged -= FireSystemVariableUpdated;
        }
    }
    public event global::System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    private void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new global::System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
    private static IWorksheetItemManager ItemManager => WorksheetViewModel.ItemManager;
    public event Action<IWhiteboardItem, Point> ItemMoved = delegate { };
    private global::Quire.Controls.Worksheet.WorksheetItemPositionComparer _itemPositionComparer;
    private readonly global::Quire.Calculation.CalculationBinder _calculationBinder;
    public WorksheetModel()
    {
        _calculationBinder = new CalculationBinder();
        Initialize();
    }
    private void Initialize()
    {
        WhiteboardItems = new global::Quire.Controls.Core.WhiteboardItemsCollection();
        PageBreaks = new global::Quire.Wpf.ObservableRangeCollection<global::Quire.Controls.Core.IWorksheetPageBreak>();
        _itemPositionComparer = new global::Quire.Controls.Worksheet.WorksheetItemPositionComparer();
        InitializeCalculation();
    }
    public global::Quire.Controls.Core.WhiteboardItemsCollection WhiteboardItems { get; private set; }
    public global::Quire.Controls.Core.ITextStylesManager TextStylesManager { get; set; }
    public global::Quire.Wpf.ObservableRangeCollection<global::Quire.Controls.Core.IWorksheetPageBreak> PageBreaks { get; private set; }
    private global::Quire.Controls.Core.IORegions.IIORegionManager _inputOutputRegionManager;
    public global::Quire.Controls.Core.IORegions.IIORegionManager InputOutputRegionManager
    {
        get => _inputOutputRegionManager;
        set
        {
            if (_inputOutputRegionManager != null)
            {
                _inputOutputRegionManager.ShadowCalculationsChangedNotifier.CollectionChanged -= HandleShadowCalculatableCollectionChanged;
            }
            _inputOutputRegionManager = value;
            if (_inputOutputRegionManager != null)
            {
                _inputOutputRegionManager.ShadowCalculationsChangedNotifier.CollectionChanged += HandleShadowCalculatableCollectionChanged;
            }
        }
    }
    public global::Quire.Controls.Core.BookmarkTags.IBookmarksManager BookmarksManager { get; set; }
    private void HandleShadowCalculatableCollectionChanged(object sender, global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case global::System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                foreach (var pair in e.NewItems.Cast<global::Quire.Pair<global::Quire.Controls.Core.IORegions.IIORegion, global::Quire.Calculation.Core.ICalculatable>>())
                {
                    if (WhiteboardItems.Contains(pair.First as global::Quire.Controls.Core.IWhiteboardItem))
                    {
                        FireCalculatableAdded(pair.Second);
                    }
                }
                break;
            case global::System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                foreach (var pair in e.OldItems.Cast<global::Quire.Pair<global::Quire.Controls.Core.IORegions.IIORegion, global::Quire.Calculation.Core.ICalculatable>>())
                {
                    if (WhiteboardItems.Contains(pair.First as global::Quire.Controls.Core.IWhiteboardItem))
                    {
                        FireCalculatableRemoved(pair.Second);
                    }
                }
                break;
            default:
                global::Quire.DebugTools.FailAssertion("Unsupported action: {0}", e.Action);
                break;
        }
    }
    public void RemoveItem(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        WhiteboardItems.Remove(item);
    }
    public void AddItemAtLocation(object item, global::System.Windows.Point location)
    {
        if (item is global::Quire.Controls.Core.IWorksheetPageBreak worksheetPageBreak)
        {
            ItemManager.SetItemWorksheetLocation(worksheetPageBreak, location);
            PageBreaks.Add(worksheetPageBreak);
            return;
        }
        if (!(item is global::Quire.Controls.Core.IWhiteboardItem whiteboardItem))
        {
            throw new global::System.InvalidOperationException("Bad programmer! Item should be an IWhiteboardItem.");
        }
        ItemManager.SetItemWorksheetLocation(whiteboardItem, location);
        int index = WhiteboardItems.ToList().BinarySearch(whiteboardItem, _itemPositionComparer);
        global::Quire.DebugTools.DevAssert(index <= 0, "The item is already in the list, cannot be added twice");
        WhiteboardItems.Insert(~index, whiteboardItem);
    }
    public void SetItemWorksheetLocation(object item, Point newLocation)
    {
        if (item is IWorksheetPageBreak pagebreak)
        {
            ItemManager.SetItemWorksheetLocation(pagebreak, newLocation);
            return;
        }
        if (!(item is IWhiteboardItem whiteboardItem))
        {
            throw new InvalidOperationException("Bad programmer! Item should be an IWhiteboardItem.");
        }
        DebugTools.DevAssert(WhiteboardItems.Contains(whiteboardItem), "The item is not in the WhiteboardItems list");
        Point itemWorksheetLocation = GetItemWorksheetLocation(whiteboardItem);
        if (itemWorksheetLocation == newLocation)
        {
            return;
        }
        int oldIndex = WhiteboardItems.IndexOf(whiteboardItem);
        int insertIndex;
        if (oldIndex == 0 || _itemPositionComparer.Compare(GetItemWorksheetLocation(WhiteboardItems[oldIndex - 1]), newLocation) <= 0)
        {
            int forwardIndex;
            for (forwardIndex = oldIndex + 1; forwardIndex < WhiteboardItems.Count; forwardIndex++)
            {
                if (_itemPositionComparer.Compare(GetItemWorksheetLocation(WhiteboardItems[forwardIndex]), newLocation) > 0)
                {
                    break;
                }
            }
            insertIndex = forwardIndex - 1;
        }
        else
        {
            int backwardIndex;
            for (backwardIndex = oldIndex - 2; backwardIndex > -1; backwardIndex--)
            {
                if (_itemPositionComparer.Compare(GetItemWorksheetLocation(WhiteboardItems[backwardIndex]), newLocation) <= 0)
                {
                    break;
                }
            }
            insertIndex = backwardIndex + 1;
        }
        ItemManager.SetItemWorksheetLocation(whiteboardItem, newLocation);
        ItemMoved(whiteboardItem, itemWorksheetLocation);
        if (oldIndex != insertIndex)
        {
            WhiteboardItems.Move(oldIndex, insertIndex);
        }
    }
    public global::System.Windows.Point GetItemWorksheetLocation(object item)
    {
        if (item is global::Quire.Controls.Core.IWhiteboardItem whiteboardItem)
        {
            return ItemManager.GetItemWorksheetLocation(whiteboardItem);
        }
        return ItemManager.GetItemWorksheetLocation(item as global::Quire.Controls.Core.IWorksheetPageBreak);
    }
    public IWhiteboardItem FirstItemInDirection(IEnumerable<IWhiteboardItem> items, Direction direction, Point startPoint)
    {
        switch (direction)
        {
            case Direction.Right:
                return items.FirstOrDefault(item => _itemPositionComparer.Compare(startPoint, GetItemWorksheetLocation(item)) < 0);
            case Direction.Left:
                return items.LastOrDefault(item => _itemPositionComparer.Compare(startPoint, GetItemWorksheetLocation(item)) >= 0);
            default:
                throw new NotImplementedException("Currently only finding items to the left & right.");
        }
    }
    public void Dispose()
    {
        DisposeCalculationContext();
    }
    public bool ContainsError(global::Quire.Calculation.Core.EngineError error)
    {
        foreach (global::Quire.Controls.Core.IWhiteboardItem whiteboardItem in WhiteboardItems)
        {
            if (whiteboardItem is global::Quire.Calculation.Core.ICalculationErrorOwner calculationErrorOwner && calculationErrorOwner.ContainsError(error))
            {
                return true;
            }
        }
        return false;
    }
    public void ShowError(global::Quire.Calculation.Core.EngineError error)
    {
        foreach (global::Quire.Controls.Core.IWhiteboardItem whiteboardItem in WhiteboardItems)
        {
            if (whiteboardItem is global::Quire.Calculation.Core.ICalculationErrorOwner calculationErrorOwner && calculationErrorOwner.ContainsError(error))
            {
                if (ItemManager.GetCanActivate(whiteboardItem))
                {
                    calculationErrorOwner.ShowError(error);
                }
                return;
            }
        }
    }
    public global::Quire.Calculation.Core.EngineError CurrentError
    {
        get
        {
            throw new NotImplementedException();
        }
    }
    public WorksheetModel(CalculationBinder binder)
    {
        _calculationBinder = binder;
        Initialize();
    }
}
