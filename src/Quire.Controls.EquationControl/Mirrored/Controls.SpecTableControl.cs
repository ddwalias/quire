#nullable disable
using System.Windows.Controls;
using System.Xml;
using Quire.Controls.Core.Serialization;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using Quire.PersistentDataObjects;
using Quire.Wpf;
using Quire.Xml;
using Quire.Calculation.Core;
using Quire.EquationEditor;
using Quire.Controls.Core;
using Quire.EquationEditor.SpecTable;
using Quire.Controls.Core.IORegions;
using Quire.Controls.Core.Whiteboard;
using Quire.Matrices;
using Quire.PersistentData;
using Quire.Undo;
using System.Windows;
using Quire.EquationEditor.SpecTable.Model;
using System.Windows.Input;
using System.Windows.Media;
using System;
using System.ComponentModel;
using Quire.Services;

namespace Quire.Controls;

[global::Quire.Mirror.MirrorOf("Ptc.Controls.SpecTableControl, Ptc.Controls.EquationControl")]
public partial class SpecTableControl : global::System.Windows.Controls.ContentControl, global::Quire.Controls.ISpecTableControl, global::Quire.Controls.Core.IDitaRegion, global::Quire.Serialization.IPersistentDataProvider, global::Quire.Calculation.Core.ICalculatableContainer, global::Quire.Calculation.Core.ICalculationHideableChild, global::System.ComponentModel.INotifyPropertyChanged, global::Quire.Controls.Core.IDelegateFocus, global::Quire.Controls.Core.ISearchableRegion, global::Quire.Controls.Core.IWhiteboardItem, global::Quire.Controls.Core.IHelpContext, global::Quire.Calculation.Core.ICalculationErrorOwner, global::Quire.Controls.Core.IORegions.IInputRegion, global::Quire.Controls.Core.IORegions.IIORegion, global::Quire.Controls.Core.IORegions.IIORegionBase, global::Quire.Controls.Core.IORegions.IIOCalculatableContainerRegion, global::Quire.Controls.ICurrentIdLabelProperty, global::Quire.Controls.Core.IMathFormatOwner, global::Quire.Controls.Core.ICurrentMathFormatProperty, global::Quire.Controls.Core.IMathFormatForDeserialization, global::Quire.Controls.Core.ISupportCustomInitialization, global::Quire.Controls.Core.IHasChildArrangeInfoProvider
{
    private static readonly Type _typeOfThis;
    public static readonly DependencyProperty CalcIsDisabledProperty;
    public static readonly DependencyProperty SynchronizationStatusProperty;
    public static readonly DependencyProperty CalculatingStatusProperty;
    private const string FirstPropertyForXamlSerializationPropertyName = "FirstPropertyForXamlSerialization";
    private readonly global::Quire.Calculation.Core.Support.CalculatableChildHider _childHider;
    internal readonly global::Quire.Controls.SpecTableView View;
    internal readonly global::Quire.EquationEditor.SpecTable.ISpecTableModel Model;
    internal readonly global::Quire.EquationEditor.SpecTable.SpecTableCellMap Map = new global::Quire.EquationEditor.SpecTable.SpecTableCellMap();
    private global::Quire.Controls.EquationControl _currentCell;
    public static readonly RoutedEvent ChangedEvent;
    private global::System.Nullable<global::Quire.Controls.Core.IdLabels> _currentDisplayIdLabel;
    private static void HandleCalcIsDisabledChanged(System.Windows.DependencyObject d, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        SpecTableControl table = d as SpecTableControl;
        if (table != null)
        {
            table.FireContentAndRegionChangedEvents(IORegionChangeType.CalcIsDisabledStatus);
        }
    }
    public bool CalcIsDisabled
    {
        get => (bool)GetValue(CalcIsDisabledProperty);
        set => SetValue(CalcIsDisabledProperty, value);
    }
    public event global::System.Action<global::Quire.Calculation.Core.ICalculatableContainer, global::Quire.Calculation.Core.ICalculatable> CalculatableAdded;
    public event global::System.Action<global::Quire.Calculation.Core.ICalculatable> CalculatableRemoved;
    public event global::System.Action<global::Quire.Calculation.Core.ICalculatable> CalculatableMoved;
    public event global::System.Action<global::Quire.Controls.Core.IWhiteboardItem> OnGotFocusEvent = delegate { };
    public event global::System.Action<global::Quire.Controls.Core.IWhiteboardItem, global::Quire.Direction> RequestRemove = delegate { };
    public double VerticalAlignmentOffset => View.VerticalAlignmentOffset;
    public bool IsEmpty => false;
    public void Activate(bool isActive)
    {
        if (isActive)
        {
            AppServiceRegistry.GetService<IFrameworkElementFacade>().ExecuteOnLoad(this, DelegateFocus);
        }
    }
    private void OnTraversedFocusEvent(object sender, global::Quire.Wpf.CustomRoutedEventArgs<global::System.Windows.Input.FocusNavigationDirection> args)
    {
        if (args.Parameter == FocusNavigationDirection.Next)
        {
            Model.HandleNavigateToFirstCell();
        }
        else
        {
            Model.HandleNavigateToLastCell();
        }
    }
    public global::System.Nullable<global::System.Windows.Vector> NavigateIntoItem(global::Quire.Direction direction)
    {
        Vector? result = null;
        Activate(true);
        IEquationModel equationModel = null;
        IEquationControl equationControl = null;
        switch (direction)
        {
            case Direction.Left:
            case Direction.Up:
                ISpecTableColumn lastColumn = GetColumnFromIndex(Columns - 1);
                equationModel = lastColumn.GetDataCell(lastColumn.DataCellCount - 1);
                break;
            case Direction.Right:
            case Direction.Down:
                equationModel = GetColumnFromIndex(0).Header;
                break;
        }

        if (equationModel != null)
        {
            equationControl = Map.GetAssociatedView(equationModel);
            if (equationControl != null)
            {
                result = equationControl.NavigateIntoItem(direction);
            }
        }

        return result;
    }
    public void SimulateMouseClick(System.Windows.Point location, int numberOfClicks)
    {
        Activate(true);
    }
    protected override void OnPreviewGotKeyboardFocus(global::System.Windows.Input.KeyboardFocusChangedEventArgs e)
    {
        base.OnPreviewGotKeyboardFocus(e);
        _currentCell = null;
    }
    public event global::System.Windows.RoutedEventHandler Changed
    {
        add => AddHandler(ChangedEvent, value);
        remove => RemoveHandler(ChangedEvent, value);
    }
    private static void HandleIOTagPropertyChanged(global::System.Windows.DependencyObject depObj, global::System.Windows.DependencyPropertyChangedEventArgs args)
    {
        IOTagType oldTag = (IOTagType)args.OldValue;
        IOTagType newTag = (IOTagType)args.NewValue;
        bool wasInput = oldTag.HasFlag(IOTagType.Input);
        bool isInput = newTag.HasFlag(IOTagType.Input);
        if (wasInput != isInput)
        {
            ((SpecTableControl)depObj).View.FireInputTagChanged(isInput);
        }
    }
    private static void IsActiveRegionChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        if (d is SpecTableControl table && e.NewValue is bool)
        {
            table.IsActive = (bool)e.NewValue;
        }
    }
    public bool IsActive
    {
        get;
        set;
    }

    global::Quire.Controls.Core.IEquationControl global::Quire.Controls.ISpecTableControl.ActiveCell => ActiveCell;
    static SpecTableControl()
    {
        _typeOfThis = typeof(SpecTableControl);
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(_typeOfThis));
        WhiteboardDependencyProperties.IsActiveProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(IsActiveRegionChanged));
        SynchronizationStatusProperty = EquationControl.SynchronizationStatusProperty.AddOwner(_typeOfThis);
        CalculatingStatusProperty = EquationControl.CalculatingStatusProperty.AddOwner(_typeOfThis);
        IOTag.IOTagProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(HandleIOTagPropertyChanged));
        CalcIsDisabledProperty = AttachedProperties.CalcIsDisabledProperty.AddOwner(_typeOfThis, new FrameworkPropertyMetadata(HandleCalcIsDisabledChanged));
        ChangedEvent = CommonRoutedEvents.ContentChangedEvent.AddOwner(_typeOfThis);
    }
    public SpecTableControl()
        : this(new SpecTableModel())
    {
    }
    public SpecTableControl(int rows, int columns)
        : this(new SpecTableModel(rows, columns))
    {
    }
    public SpecTableControl(string[,] data)
        : this(new SpecTableModel(data))
    {
    }
    public static Quire.Controls.SpecTableControl DefinitionListToSpecTable(System.Collections.Generic.List<Quire.EquationEditor.Tree.MathNode> definionsList)
    {
        ISpecTableModel model = SpecTableModel.DefinitionsListToSpecTableModel(definionsList);
        if (model == null)
        {
            return null;
        }

        return new SpecTableControl(model);
    }
    internal SpecTableControl(global::Quire.EquationEditor.SpecTable.ISpecTableModel model)
    {
        MathFormat = new MathFormat(this);
        Focusable = false;
        if (CommandBuffer.CurrentInstance == null)
        {
            CommandBuffer.CurrentInstance = new CommandBuffer();
        }
        Model = model;
        Model.ColumnAdded += HandleNewColumn;
        Model.ColumnRemoved += HandleRemovedColumn;
        Model.RequestRemove += FireRequestRemove;
        View = new SpecTableView(model.IsRestrictedReadOnly);
        View.MathFormat.SetPropertiesFrom(MathFormat);
        BindCommands();
        HookUpAllViewEventsToContentChanged(View);
        EquationTriadBuilder triadBuilder = new EquationTriadBuilder();
        new SpecTablePresenter(Model, View, triadBuilder, Map);
        _childHider = new global::Quire.Calculation.Core.Support.CalculatableChildHider(Model.GetWrappedColumns().Cast<object>(), FireCalculatableAdded, FireCalculatableRemoved, null, adoptCalculatableContainerChildren: false);
        foreach (ISpecTableColumn column in Model.Columns)
        {
            HandleNewColumn(column, addToHider: false);
        }
        Content = View;
        AddHandler(CommonRoutedEvents.TraversedFocusEvent, new CustomRoutedEventHandler<FocusNavigationDirection>(OnTraversedFocusEvent), handledEventsToo: true);
        AddHandler(UIElement.GotFocusEvent, new RoutedEventHandler(HandleGotFocus), handledEventsToo: true);
        View.RequestCopySelection += HandleCopySelection;
    }

    global::Quire.Controls.Core.IUIElementArrangeInfoProvider global::Quire.Controls.Core.IHasChildArrangeInfoProvider.ChildArrangeInfoProvider => HasUIElementArrangeInfoProviderExtension.ArrangeInfoProvider;
    private void BindCommands()
    {
        WpfUtils.AddPreemptiveCommandBinding(this, EquationCommands.ToggleHideFromCalculationContext, OnToggleHideFromCalculationContext, null, bindingMarksEventAsHandled: true);
        CommandBindings.Add(new CommandBinding(EquationCommands.NavigateLeft, OnNavigateLeft, CanNavigateLeft));
        CommandBindings.Add(new CommandBinding(EquationCommands.NavigateRight, OnNavigateRight, CanNavigateRight));
        CommandBindings.Add(new CommandBinding(EquationCommands.NavigateUp, OnNavigateUp, CanNavigateUp));
        CommandBindings.Add(new CommandBinding(EquationCommands.NavigateDown, OnNavigateDown, CanNavigateDown));
        CommandBindings.Add(new CommandBinding(EquationCommands.NavigateLeftByTerm, OnNavigateLeftBuyTerm));
        CommandBindings.Add(new CommandBinding(EquationCommands.NavigateRightByTerm, OnNavigateRightByTerm));
        WpfUtils.AddPreemptiveCommandBinding(this, EquationCommands.Commit, HandleOnPreviewCommit, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.ClearMathFormatCommand, ExecuteClearMathFormat, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.IncreaseFontSizeCommand, ExecuteIncreaseFontSize, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.DecreaseFontSizeCommand, ExecuteDecreaseFontSize, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.ChangeFontColorCommand, ExecuteChangeFontColor, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.ChangeHighlightColorCommand, ExecuteChangeHighlightColor, null, bindingMarksEventAsHandled: true);
    }
    private void ExecuteClearMathFormat(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        MathFormat.ClearFormat();
    }
    private void ExecuteIncreaseFontSize(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        MathFormat.IncreaseFontSize();
    }
    private void ExecuteDecreaseFontSize(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        MathFormat.DecreaseFontSize();
    }
    private void ExecuteChangeFontColor(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        MathFormat.ChangeFontColor((Color)e.Parameter);
    }
    private void ExecuteChangeHighlightColor(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        MathFormat.ChangeHighlightColor((Color?)e.Parameter);
    }
    private void CanNavigateDown(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = Model.CanNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Down, false);
    }
    private void CanNavigateUp(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = Model.CanNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Up, false);
    }
    private void CanNavigateRight(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = Model.CanNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Right, false);
    }
    private void CanNavigateLeft(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = Model.CanNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Left, false);
    }
    private void OnNavigateRightByTerm(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        Model.HandleNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Right, true);
    }
    private void OnNavigateLeftBuyTerm(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        Model.HandleNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Left, true);
    }
    private void OnNavigateDown(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        Model.HandleNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Down, false);
    }
    private void OnNavigateUp(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        Model.HandleNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Up, false);
    }
    private void OnNavigateRight(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        Model.HandleNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Right, false);
    }
    private void OnNavigateLeft(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        Model.HandleNavigationBetweenCells(Map.GetAssociatedModel(ActiveCell), Direction.Left, false);
    }
    private void HandleOnPreviewCommit(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        Commit();
        e.Handled = true;
    }
    private void Commit()
    {
        Model.Commit();
    }
    private void HookUpAllViewEventsToContentChanged(global::Quire.Controls.SpecTableView view)
    {
        view.AddColumn += HandleContentChangeEvent;
        view.AddRow += HandleContentChangeEvent;
        view.DeleteColumn += HandleContentChangeEvent;
        view.DeleteRow += HandleContentChangeEvent;
        view.CellAdded += HandleCellAddedEvent;
    }
    private void HandleCellAddedEvent(IEquationControl arg)
    {
        EquationControl cell = arg as EquationControl;
        if (cell == null)
        {
            return;
        }

        cell.GotKeyboardFocus += HandleCellGotKeyboardFocus;
        cell.LostKeyboardFocus += HandleCellLostKeyboardFocus;
        cell.RequestEvaluation += HandleRequestEvaluation;
    }
    private void HandleRequestEvaluation(Quire.Calculation.Core.ICalculatable calculatable)
    {
        Commit();
    }
    public void HandleCellLostKeyboardFocus(object sender, RoutedEventArgs e)
    {
        ICurrentIdLabelProperty cell = sender as ICurrentIdLabelProperty;
        if (cell != null)
        {
            cell.PropertyChanged -= CellPropertyChangedHandler;
        }
    }
    public void HandleCellGotKeyboardFocus(object sender, RoutedEventArgs e)
    {
        ICurrentIdLabelProperty cell = sender as ICurrentIdLabelProperty;
        if (cell != null)
        {
            cell.PropertyChanged += CellPropertyChangedHandler;
        }

        CellPropertyChangedHandler(sender, new PropertyChangedEventArgs(nameof(CurrentIdLabel)));
        CellPropertyChangedHandler(sender, new PropertyChangedEventArgs(nameof(CurrentDisplayIdLabel)));
    }
    private void CellPropertyChangedHandler(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)
    {
        ICurrentIdLabelProperty idLabelProperty = sender as ICurrentIdLabelProperty;
        if (idLabelProperty != null && e.PropertyName == "CurrentIdLabel")
        {
            CurrentIdLabel = idLabelProperty.CurrentIdLabel;
        }

        if (idLabelProperty != null && e.PropertyName == "CurrentDisplayIdLabel")
        {
            CurrentDisplayIdLabel = idLabelProperty.CurrentDisplayIdLabel;
        }
    }
    private void FireChangedEvent()
    {
        RaiseEvent(new RoutedEventArgs(SpecTableControl.ChangedEvent, this));
    }
    private void HandleContentChangeEvent(object arg1, global::Quire.Direction arg2)
    {
        FireChangedEvent();
    }
    private void HandleContentChangeEvent(object arg1)
    {
        FireChangedEvent();
    }
    public ISpecTableColumn GetActiveColumn()
    {
        return GetColumnFromIndex(ActiveCellCoordinate.Column);
    }
    public Quire.EquationEditor.SpecTable.Model.ISpecTableColumn GetColumnFromIndex(int index)
    {
        return Model.GetColumn(index);
    }
    public EquationControl ActiveCell => View.ActiveCell;
    public TableCoordinate ActiveCellCoordinate
    {
        get
        {
            EquationControl activeCell = ActiveCell;
            if (activeCell == null)
            {
                throw new InvalidOperationException("There is no active cell, likely the table does not have keyboard focus");
            }
            return new TableCoordinate(Grid.GetRow(activeCell), Grid.GetColumn(activeCell));
        }
    }
    public string ActiveCellSExpression
    {
        get
        {
            EquationControl activeCell = ActiveCell;
            if (activeCell == null)
            {
                throw new InvalidOperationException("There is no active cell, likely the table does not have keyboard focus");
            }
            return activeCell.EquationSExpression;
        }
    }
    public int NumberOfColumns => Model.ColumnCount;
    public bool FirstPropertyForXamlSerialization => true;
    public SynchronizationStatus SynchronizationStatus
    {
        get => (SynchronizationStatus)GetValue(SynchronizationStatusProperty);
        set => SetValue(SynchronizationStatusProperty, value);
    }
    public CalculatingStatus CalculatingStatus
    {
        get => (CalculatingStatus)GetValue(CalculatingStatusProperty);
        set => SetValue(CalculatingStatusProperty, value);
    }
    public int ErrorCount
    {
        get
        {
            int num = 0;
            foreach (ISpecTableColumn column in Model.Columns)
            {
                foreach (IEquationModel item in column)
                {
                    ICalculatableInfo calculatableInfo = Map.GetAssociatedView(item) as EquationControl;
                    num += calculatableInfo.ErrorCount;
                }
            }
            return num;
        }
    }
    public void DelegateFocus()
    {
        UIElement cellToActivate = _currentCell ?? ActiveCell;
        _currentCell = null;
        bool shouldFocus = false;
        if (cellToActivate != null && cellToActivate.Focusable)
        {
            shouldFocus = true;
            if (!SpecTableView.GetIsSpecTableCellVisible(cellToActivate))
            {
                ((DependencyObject)cellToActivate).SetValue(SpecTableView.IsSpecTableCellVisibleProperty, true);
            }
        }
        else if (View.Children.Count > 0)
        {
            foreach (UIElement child in View.Children)
            {
                if (child.Focusable)
                {
                    cellToActivate = child;
                    shouldFocus = true;
                    break;
                }
            }
        }
        if (shouldFocus)
        {
            AttachedProperties.SuppressBringIntoViewIfNeededAndExecute(cellToActivate, () => cellToActivate.Focus(), !AttachedProperties.GetIsBringToView(this));
        }
    }
    private void HandleNewColumn(global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn arg)
    {
        HandleNewColumn(arg, addToHider: true);
    }
    private void HandleNewColumn(global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn arg, bool addToHider)
    {
        SpecTableCalculatableWrapper columnWrapper = Model.GetColumnWrapper(arg);
        if (columnWrapper != null)
        {
            columnWrapper.PropertyChanged += HandleColumnCalculatingStatusChanged;
            columnWrapper.PropertyChanged += HandleColumnSynchronizationStatusChanged;
            columnWrapper.HideFromCalculationContext = HideFromCalculationContext;
            columnWrapper.RequestShowError += HandleRequestShowError;
            if (addToHider)
            {
                _childHider.ChildAdded(columnWrapper);
            }
        }

        FireContentChangedEvents();
        if (arg.Header != null)
        {
            arg.Header.ExpressionValueChanged += FireContentChangedEvents;
        }
    }
    public void FireContentAndRegionChangedEvents(global::Quire.Controls.Core.IORegions.IORegionChangeType type)
    {
        RaiseEvent(new RoutedEventArgs(CommonRoutedEvents.ContentChangedEvent));
        if (IORegionChanged != null)
        {
            IORegionChanged(this, type);
        }
    }
    public void FireContentChangedEvents()
    {
        FireContentAndRegionChangedEvents(IORegionChangeType.Content);
    }
    private void HandleRemovedColumn(global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn arg)
    {
        SpecTableCalculatableWrapper columnWrapper = Model.GetColumnWrapper(arg);
        if (columnWrapper != null)
        {
            columnWrapper.PropertyChanged -= HandleColumnCalculatingStatusChanged;
            columnWrapper.PropertyChanged -= HandleColumnSynchronizationStatusChanged;
            _childHider.ChildRemoved(columnWrapper);
        }

        FireContentChangedEvents();
    }
    private void HandleColumnSynchronizationStatusChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != "SynchronizationStatus")
        {
            return;
        }

        {
            SynchronizationStatus = Model.GetWrappedColumns().Any(column => column.SynchronizationStatus == SynchronizationStatus.Pending)
                ? SynchronizationStatus.Pending
                : SynchronizationStatus.Synchronized;
        }
    }
    private void HandleColumnCalculatingStatusChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != "CalculatingStatus")
        {
            return;
        }

        CalculatingStatus = Model.GetWrappedColumns().Any(column => column.CalculatingStatus == CalculatingStatus.Calculating)
            ? CalculatingStatus.Calculating
            : CalculatingStatus.Idle;
    }
    private void FireCalculatableAdded(global::Quire.Calculation.Core.ICalculatable wrapper)
    {
        if (CalculatableAdded != null)
        {
            CalculatableAdded(this, wrapper);
        }
    }
    private void FireCalculatableRemoved(ICalculatable wrapper)
    {
        if (CalculatableRemoved != null)
        {
            CalculatableRemoved.Invoke(wrapper);
        }
    }
    public void FireRequestRemove()
    {
        try
        {
            _currentCell = ActiveCell;
        }
        catch
        {
        }

        RequestRemove(this, Direction.Left);
    }
    public bool HighlightAll(string text, FindOptions options)
    {
        throw new NotImplementedException();
    }
    private global::System.Collections.Generic.List<global::Quire.Controls.Core.IFindRestrictor> SearchableRegions
    {
        get
        {
            var searchableRegions = new global::System.Collections.Generic.List<global::Quire.Controls.Core.IFindRestrictor>();
            foreach (global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn column in Model.Columns)
            {
                searchableRegions.AddRange(column.Select(cell => WhiteboardItemSearchRestrictor.CreateFindRestrictor(Map.GetAssociatedView(cell) as global::Quire.Controls.EquationControl, this)));
            }
            return searchableRegions;
        }
    }
        private global::System.Collections.Generic.IEnumerator<global::Quire.Controls.Core.IFindRestrictor> GetISearchableEnumerator(global::Quire.Controls.EquationControl from, global::System.Windows.Documents.LogicalDirection direction)
        {
            List<IFindRestrictor> searchableRegions = SearchableRegions;
            if (direction == global::System.Windows.Documents.LogicalDirection.Backward)
            {
                searchableRegions.Reverse();
            }
            int count = from == null ? 0 : searchableRegions.FindIndex((IFindRestrictor item) => item.SearchableRegion == from);
            return searchableRegions.Skip(count).GetEnumerator();
        }
    public bool FindOncePrivate(string text, bool startFromCaret, global::System.Windows.Documents.LogicalDirection direction, global::Quire.Controls.Core.FindOptions options, global::System.Collections.Generic.List<global::Quire.Pair<int, int>> subscriptPositions)
    {
        IEnumerator<IFindRestrictor> searchableEnumerator = GetISearchableEnumerator(startFromCaret ? ActiveCell : null, direction);
        bool found = false;
        bool hasCurrent = searchableEnumerator.MoveNext();
        startFromCaret = (startFromCaret & hasCurrent) && searchableEnumerator.Current.SearchableRegion == ActiveCell;
        while (hasCurrent && !found)
        {
            found = searchableEnumerator.Current.FindOnce(text, startFromCaret, direction, options, subscriptPositions);
            startFromCaret = false;
            hasCurrent = searchableEnumerator.MoveNext();
        }

        return found;
    }
    [System.Windows.Markup.DependsOn("FirstPropertyForXamlSerialization")]
    public object PersistentData
    {
        get
        {
            return GetRegionPersistentData(null);
        }
        set
        {
            SetRegionPersistentData(null, value);
        }
    }
    public override void EndInit()
    {
        base.EndInit();
        ResultManager.DispatchResults(_engineResults, Model.GetWrappedColumns().Cast<ICalculatableResultOwner>());
        if (InCustomInitialization)
        {
            InCustomInitialization = false;
        }
    }
    private global::Quire.Calculation.Core.EngineResult[] _engineResults;

    public global::Quire.Calculation.Core.EngineResult[] EngineResults
    {
        get
        {
            _engineResults = Model.GetWrappedColumns().Select(wrapper => wrapper.EngineResult).ToArray();
            return _engineResults;
        }
        set => _engineResults = value;
    }
    public global::System.Collections.Generic.IList<global::Quire.Serialization.IRegionPersistentData> SetRegionPersistentData(global::Quire.Serialization.IDeS11NProvider d11NProvider, object data)
    {
        if (data is worksheetRegionTypeSpectable spectable)
        {
            if (spectable.math[0].InnerXml != null && spectable.math[0].InnerXml.Length > 1)
            {
                XmlNode formattingNode = spectable.math[0].InnerXml[1];
                if (formattingNode.Name == "formattingOverride")
                {
                    using XmlNodeReader reader = new XmlNodeReader(formattingNode);
                    new MathFormatSerializer("formattingOverride", "http://schemas.mathsoft.com/worksheet50", MathFormat, ignoreUnsetProperty: false).ReadXml(reader);
                }
            }

            Model.SetColumnsRegionPersistentData(spectable.math);
            HideFromCalculationContext = spectable.disablecalc;
            return null;
        }

        throw new ArgumentException("data should be of regionTypeSpectable");
    }
    public object GetRegionPersistentData(global::Quire.Serialization.IS11NProvider s11NProvider)
    {
        worksheetRegionTypeSpectable spectable = new worksheetRegionTypeSpectable
        {
            math = Model.GetColumnsRegionPersistentData(),
            disablecalc = HideFromCalculationContext
        };
        if (MathFormat.AreAnyPropertiesSet)
        {
            mathType[] columns = spectable.math;
            foreach (mathType column in columns)
            {
                XmlDocument document = new XmlDocument();
                using (XmlNodeWriter writer = new XmlNodeWriter(document))
                {
                    new MathFormatSerializer("formattingOverride", "http://schemas.mathsoft.com/worksheet50", MathFormat).WriteXml(writer);
                }

                XmlNode contentNode = column.InnerXml[0];
                column.InnerXml = new XmlNode[2];
                column.InnerXml[0] = contentNode;
                column.InnerXml[1] = document.FirstChild;
            }
        }

        return spectable;
    }
    public bool IsCalculating
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }
    public int DataRows
    {
        get
        {
            if (Model.ColumnCount <= 0)
            {
                return 0;
            }
            return Model.GetColumn(0).DataCellCount;
        }
    }
    public int Columns => Model.ColumnCount;
    public string RegionSExpression => Model.SExpression;
    public global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable> CalculatableChildren => _childHider.CalculatableChildren;
    public bool ContainsError(EngineError error)
    {
        foreach (ICalculatable calculatableChild in CalculatableChildren)
        {
            if (calculatableChild is ICalculationErrorOwner calculationErrorOwner && calculationErrorOwner.ContainsError(error))
            {
                return true;
            }
        }
        return false;
    }
    public void ShowError(global::Quire.Calculation.Core.EngineError error)
    {
        foreach (ICalculatable child in CalculatableChildren)
        {
            if (child is SpecTableCalculatableWrapper wrapper && wrapper.ContainsError(error))
            {
                ShowError(wrapper, error);
                break;
            }
        }
    }
    public EngineError CurrentError
    {
        get
        {
            ICalculationErrorOwner calculationErrorOwner = (ICalculationErrorOwner)ActiveCell;
            if (calculationErrorOwner != null)
            {
                return calculationErrorOwner.CurrentError;
            }
            return null;
        }
    }
    private void HandleRequestShowError(object sender, global::Quire.Calculation.Core.RequestShowErrorEventArgs e)
    {
        if (sender is not SpecTableCalculatableWrapper wrapper)
        {
            return;
        }

        EngineError error = e.Error;
        ShowError(wrapper, error);
    }
    private void ShowError(global::Quire.EquationEditor.SpecTable.Model.SpecTableCalculatableWrapper wrapper, global::Quire.Calculation.Core.EngineError error)
    {
        if (wrapper.Error == null)
        {
            error.IsRuntime = true;
            wrapper.SetError(error);
        }

        ICalculationErrorOwner errorCell = Map.GetAssociatedView(wrapper.Column.ErrorCell);
        if (errorCell != null)
        {
            errorCell.ShowError(error);
        }
    }
    public override bool ShouldSerializeContent()
    {
        return false;
    }
    public bool CanHideFromCalculationContext => true;
    public bool HideFromCalculationContext
    {
        get => CalcIsDisabled;
        set
        {
            switch ((CalcIsDisabled == value) == false)
            {
                case true:
                    break;
                default:
                    return;
            }
            CompoundCommand cmd = new CompoundCommand();
            DelegateFunction0<bool> doMethod = () =>
            {
                CalcIsDisabled = value;
                FirePropertyChanged("HideFromCalculationContext");
                using (new CommandScope(cmd))
                {
                    foreach (global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn column in Model.Columns)
                    {
                        ((ICalculationHideableChild)(object)Model.GetColumnWrapper(column)).HideFromCalculationContext = value;
                    }
                }
                return true;
            };
            Delegate0 undoMethod = () =>
            {
                cmd.Undo();
                CalcIsDisabled = !value;
                FirePropertyChanged("HideFromCalculationContext");
            };
            CommandBuffer.Execute(new UndoableCommand("Change HideFromCalculationContext", doMethod, undoMethod));
        }
    }
    private void OnToggleHideFromCalculationContext(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        HideFromCalculationContext = !HideFromCalculationContext;
        e.Handled = true;
    }
    public event global::System.ComponentModel.PropertyChangedEventHandler PropertyChanged = delegate { };
    private void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    protected override void OnLostKeyboardFocus(global::System.Windows.Input.KeyboardFocusChangedEventArgs e)
    {
        if (!IsKeyboardFocusWithin)
        {
            EquationControl equationControl = SpecTableView.FindCellFromDecendent(e.OldFocus as FrameworkElement);
            if (equationControl != null)
            {
                _currentCell = equationControl;
            }
        }
        base.OnLostKeyboardFocus(e);
    }
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        DelegateFocus();
    }
    public global::System.Collections.Generic.IList<string> GetDefinedIdentifierSExpressions()
    {
        IList<string> expressions = new List<string>();
        foreach (ISpecTableColumn column in Model.Columns)
        {
            foreach (string expression in column.Header.GetDefinedIdentifierSExpressions())
            {
                expressions.Add(expression);
            }
        }

        return expressions;
    }
    public bool SubstituteAndCommitInputValue(string sExpr, string valueSExpr, string scalingSExpr)
    {
        return Model.SubstituteAndCommitInputValue(sExpr, valueSExpr, scalingSExpr, IsActive);
    }
    public bool IsSuitableForInputTaggingPrivate()
    {
        bool suitable = true;
        List<ISpecTableColumn> columns = Model.Columns;
        int emptyColumns = 0;
        for (int i = 0; (i < columns.Count) & suitable; i++)
        {
            ISpecTableColumn column = columns[i];
            if (column.IsEmpty)
            {
                emptyColumns++;
            }
            else
            {
                suitable = column.Header.EquationRoot.DescriptorName == "IDENTIFIER";
            }
        }

        if (suitable)
        {
            suitable = columns.Count != emptyColumns;
        }

        return suitable;
    }
    public void ActivateAndScopeIdentifierPrivate(string idSExpr)
    {
        ISpecTableColumn column = GetLastColumnWithMatchingId(idSExpr);
        if (column == null)
        {
            return;
        }

        column.Header.ScopeNode(column.Header.EquationRoot);
        IEquationModel cellModel = column.Header;
        EquationControl cell = Map.GetAssociatedView(cellModel) as EquationControl;
        if (DebugTools.AssertNotNull(cell, null).Passed)
        {
            cell.Activate(true);
        }
    }
    private global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn GetLastColumnWithMatchingId(string idSExpr)
    {
        global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn column = Model.Columns.LastOrDefault(candidate => candidate.Header.EquationSExpression == idSExpr);
        if (!DebugTools.DevAssert(column.IsNotEmpty() && column.Header.EquationRoot.DescriptorName == "IDENTIFIER", null).Failed)
        {
            return column;
        }
        return null;
    }
    public string GetDefinitionSExpression(string idSExpr)
    {
        ISpecTableColumn column = GetLastColumnWithMatchingId(idSExpr);
        if (column == null)
        {
            return null;
        }

        return column.GetAllValuesScaledSExpression;
    }
    public global::Quire.Undo.UndoableCommand CreateToggleInputCommand(global::System.Action<global::Quire.Controls.Core.IORegions.IInputRegion, bool> toggleInputTag, bool setTag)
    {
        global::Quire.EquationEditor.SpecTable.Model.ISpecTableMemento undoMemento = Model.CreateMemento();
        global::Quire.EquationEditor.SpecTable.Model.ISpecTableMemento redoMemento = null;
        DelegateFunction0<bool> doMethod = () =>
        {
            bool isActive = IsActive;
            if (setTag)
            {
                using (new CommandScope(new CompoundCommand()))
                {
                    Model.RemoveEmptyColumns();
                }
                Commit();
            }
            toggleInputTag(this, setTag);
            if (isActive)
            {
                Model.HandleNavigateToFirstCell();
            }
            return true;
        };
        Delegate0 undoMethod = () =>
        {
            redoMemento = Model.CreateMemento();
            ToggleInput(!setTag, undoMemento, toggleInputTag);
        };
        Delegate0 redoMethod = () =>
        {
            if (DebugTools.AssertNotNull(redoMemento, null).Failed)
            {
                return;
            }
            ToggleInput(setTag, redoMemento, toggleInputTag);
        };
        return new UndoableCommand("SpecTablePreSetInput", doMethod, undoMethod, redoMethod);
    }
    private void ToggleInput(bool isSetTag, global::Quire.EquationEditor.SpecTable.Model.ISpecTableMemento memento, global::System.Action<global::Quire.Controls.Core.IORegions.IInputRegion, bool> toggleInputTag)
    {
        if (!isSetTag)
        {
            toggleInputTag(this, false);
        }

        bool isActive = IsActive;
        memento.Restore(Model);
        Commit();
        if (isActive)
        {
            Model.HandleNavigateToFirstCell();
        }

        if (isSetTag)
        {
            toggleInputTag(this, true);
        }
    }
    public global::Quire.Calculation.Core.ICalculatable GetCalculatableBySExpression(string sExpr)
    {
        foreach (global::Quire.EquationEditor.SpecTable.Model.ISpecTableColumn column in Model.Columns)
        {
            if (column.Header.GetDefinedIdentifierSExpressions().Any(expression => expression.Equals(sExpr)))
            {
                return Model.GetColumnWrapper(column);
            }
        }
        return null;
    }
    public event global::System.Action<global::System.Windows.DependencyObject, global::Quire.Controls.Core.IORegions.IORegionChangeType> IORegionChanged;
    private global::System.Nullable<global::Quire.Controls.Core.IdLabels> _currentIdLabel;

    public IdLabels? CurrentIdLabel
    {
        get
        {
            return _currentIdLabel;
        }
        set
        {
            _currentIdLabel = value;
            if (_currentIdLabel == IdLabels.None)
            {
                _currentIdLabel = null;
            }

            FirePropertyChanged("CurrentIdLabel");
        }
    }
    public IdLabels? CurrentDisplayIdLabel
    {
        get
        {
            return _currentDisplayIdLabel;
        }
        set
        {
            _currentDisplayIdLabel = value;
            if (_currentDisplayIdLabel == IdLabels.None)
            {
                _currentDisplayIdLabel = null;
            }

            FirePropertyChanged("CurrentDisplayIdLabel");
        }
    }
    private void HandleCopySelection(int cellIndexA, int cellIndexB)
    {
        DiscreteRect selected = MatrixHelper.RectFromCornerIndices(cellIndexA, cellIndexB, Model.ColumnCount);
        if (selected.Top <= 1)
        {
            int rows = selected.Bottom - 1;
            if (rows < 1)
            {
                rows = 1;
            }

            SpecTableControl copy = new SpecTableControl(rows, selected.Width + 1);
            int copyColumnIndex = 0;
            for (int columnIndex = selected.Left; columnIndex <= selected.Right; columnIndex++)
            {
                ISpecTableColumn source = GetColumnFromIndex(columnIndex);
                ISpecTableColumn target = copy.GetColumnFromIndex(copyColumnIndex++);
                if (selected.Top < 1)
                {
                    target.Header.EquationRoot = source.Header.EquationRoot.Clone();
                }

                if (selected.Bottom > 0)
                {
                    target.ScalingFactor.EquationRoot = source.ScalingFactor.EquationRoot.Clone();
                }

                if (selected.Bottom > 1)
                {
                    for (int row = 2; row <= selected.Bottom; row++)
                    {
                        target.GetCell(row).EquationRoot = source.GetCell(row).EquationRoot.Clone();
                    }
                }
            }

            RaiseEvent(new CustomRoutedEventArgs<IWhiteboardItem>(CommonRoutedEvents.CopySingleItemNoImageEvent, copy));
        }
        else
        {
            MathNode matrix = Model.CreateMatrixFromTableCells(selected);
            WpfClipboard.Current.SetSExpression(matrix.SExpression);
        }
    }
    private void HandleGotFocus(object sender, global::System.Windows.RoutedEventArgs e)
    {
        if (e.Handled && (CanBlockFocusUtils.TryFindICanBlockFocusAncestorUntilGivenAncestorIsReached(e, this)?.BlockFocus ?? false))
        {
            return;
        }

        OnGotFocusEvent(this);
    }
    public void HandleMathFormatChanged(global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        if (e.Property == MathFormatAttachedProperties.HighlightColorProperty)
        {
            Background = new SolidColorBrush((Color)e.NewValue);
            Background.Freeze();
            InvalidateVisual();
            return;
        }

        View.SetValue(e.Property, e.NewValue);
        foreach (EquationControl cell in Map.Views.OfType<EquationControl>())
        {
            cell.SetValue(e.Property, e.NewValue);
            HandleOverrideLabelColor(e, cell);
        }

        HandleOverrideLabelColor(e, this);
    }
    private void HandleOverrideLabelColor(global::System.Windows.DependencyPropertyChangedEventArgs e, global::System.Windows.DependencyObject obj)
    {
        if (e.Property == MathFormatAttachedProperties.FontColorProperty)
        {
            if (MathFormat.IsFontColorSet)
            {
                EquationControl.SetOverrideLabelColor(obj, true);
            }
            else
            {
                EquationControl.ClearOverrideLabelColor(obj);
            }
        }
    }
    public MathFormat MathFormat
    {
        get;
        set;
    }
    [System.Windows.Markup.DependsOn("FirstPropertyForXamlSerialization")]
    public global::Quire.Controls.Core.StaticMathFormat MathFormatForSerialize
    {
        get
        {
            return MathFormat.ToStaticMathFormat();
        }
        set
        {
            MathFormat.FromStaticMathFormat(value);
        }
    }
    public MathFormat CurrentMathFormat
    {
        get => MathFormat;
        set => throw new NotImplementedException();
    }
    public global::Quire.Controls.Core.IMathFormat DeserializeMathFormat
    {
        set
        {
            View.DeserializeMathFormat = value;
        }
    }
    public global::System.Collections.Generic.IDictionary<global::Quire.Controls.Core.IdLabels, global::Quire.Controls.Core.ExtendedFont> DeserializeLabeledIdFormat
    {
        set
        {
            View.DeserializeLabeledIdFormat = value;
        }
    }
    public bool InCustomInitialization
    {
        get
        {
            return Model.InCustomInitialization;
        }
        set
        {
            Model.InCustomInitialization = value;
            if (!value)
            {
                DeserializeLabeledIdFormat = null;
                DeserializeMathFormat = null;
            }
        }
    }
    public string GetHelpContext()
    {
        if (ActiveCell == null)
        {
            return null;
        }
        return ActiveCell.GetHelpContext();
    }
    internal Quire.Controls.EquationControl GetCellAt(int row, int column)
    {
        return View.GetCellAt(row, column);
    }
}
