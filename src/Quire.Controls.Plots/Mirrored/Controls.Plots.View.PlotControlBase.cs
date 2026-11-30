using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.Internal;
using Quire.Controls.Plots.PlotCommands;
using Quire.Controls.Plots.Presenter;
using Quire.Controls.Plots.ViewModel;
using Quire.Controls.Text;
using Quire.DevComponents.WpfRibbon;
using Quire.Core;
using Quire.EquationEditor.View;
using Quire.FunctionalitiesLimitation;
using Quire.Services;
using Quire.Undo;
using Quire.Wpf;

namespace Quire.Controls.Plots.View;

public abstract partial class PlotControlBase
{
    public virtual bool HighlightAll(string text, FindOptions options)
    {
        throw new NotImplementedException();
    }

    public virtual bool FindOncePrivate(string text, bool startFromCaret, LogicalDirection direction, FindOptions options, List<Pair<int, int>> subscriptPositions)
    {
        bool findInMath = (options & FindOptions.FindInMath) != 0;
        bool findInText = (options & FindOptions.FindInText) != 0;
        if (!findInMath && !findInText)
        {
            return false;
        }
        ISearchableRegion searchableRegion = null;
        if (startFromCaret)
        {
            searchableRegion = GetActiveSearchableRegion();
        }
        IEnumerator<IFindRestrictor> searchableEnumerator = GetISearchableEnumerator(searchableRegion, direction, findInMath, findInText);
        bool found = false;
        bool hasCurrent = searchableEnumerator.MoveNext();
        startFromCaret = (startFromCaret & hasCurrent) && searchableRegion != null && searchableEnumerator.Current.SearchableRegion == searchableRegion;
        while (hasCurrent && !found)
        {
            found = searchableEnumerator.Current.FindOnce(text, startFromCaret, direction, options, subscriptPositions);
            startFromCaret = false;
            if (found)
            {
                ISearchableRegion foundRegion = searchableEnumerator.Current.SearchableRegion;
                IPlotEquation plotEquation = GetPlotEquations().FirstOrDefault(eq => eq.ContainedEquationControls.Contains(foundRegion));
                if (plotEquation != null)
                {
                    ActivePlotEquation = plotEquation;
                }
                Activate(isActive: true);
            }
            hasCurrent = searchableEnumerator.MoveNext();
        }
        return found;
    }

    private ISearchableRegion GetActiveSearchableRegion()
    {
        if (ActiveRichTextTitle != null)
        {
            return ActiveRichTextTitle;
        }
        return ActivePlotEquation?.FocusedEquation;
    }

    private IEnumerator<IFindRestrictor> GetISearchableEnumerator(ISearchableRegion from, LogicalDirection direction, bool findInMath, bool findInText)
    {
        List<IFindRestrictor> searchableRegions = GetSearchableRegions(findInMath, findInText);
        if (direction == LogicalDirection.Backward)
        {
            searchableRegions.Reverse();
        }
        int index = from == null ? 0 : searchableRegions.FindIndex(item => item.SearchableRegion == from);
        if (index == -1)
        {
            index = 0;
        }
        return searchableRegions.Skip(index).GetEnumerator();
    }

    private List<IFindRestrictor> GetSearchableRegions(bool findInMath, bool findInText)
    {
        List<IFindRestrictor> list = new List<IFindRestrictor>();
        if (findInMath)
        {
            list.AddRange(
                (from equation in BuildEquationList()
                 select WhiteboardItemSearchRestrictor.CreateFindRestrictor(equation, this) into restrictor
                 where restrictor != null
                 select restrictor).ToList());
        }
        if (findInText)
        {
            List<RichTextTitle> labels = BuildLabelsList();
            if (labels != null)
            {
                list.AddRange(
                    (from text in labels
                     select WhiteboardItemSearchRestrictor.CreateFindRestrictor(text, this) into restrictor
                     where restrictor != null
                     select restrictor).ToList());
            }
        }
        return SortRegionsByLocation(list);
    }

    private List<IFindRestrictor> SortRegionsByLocation(List<IFindRestrictor> regions)
    {
        return (from item in
                    (from findRestrictor in regions
                     select new
                     {
                         Restrictor = findRestrictor,
                         Position = GetTopLeftPosition(findRestrictor.SearchableRegion)
                     } into item
                     where item.Position.HasValue
                     select item).OrderBy(item => item.Position.Value.Y).ThenBy(item => item.Position.Value.X)
                select item.Restrictor).ToList();
    }

    private Point? GetTopLeftPosition(ISearchableRegion region)
    {
        if (region is FrameworkElement { IsLoaded: not false } frameworkElement)
        {
            try
            {
                return frameworkElement.TranslatePoint(new Point(0.0, 0.0), this);
            }
            catch
            {
                return null;
            }
        }
        return null;
    }

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.View.PlotControlBase+PropertyNames, Ptc.Controls.Plots")]
    public static class PropertyNames
    {
        public const string ActivePlotEquation = "ActivePlotEquation";
        public const string GridCellSize = "GridCellSize";
        public const string CurrentTextFormat = "CurrentTextFormat";
    }

    public const string FirstPropertyForXamlSerializationPropertyName = "FirstPropertyForXamlSerialization";

    private static readonly global::System.Type _typeOfThis;

    public static readonly global::System.Windows.Input.RoutedCommand addRowCommand;

    public static readonly global::System.Windows.Input.RoutedCommand DeleteTraceCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand TogglePlotLegendVisibilityCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand ToggleGridLinesCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand ChangeGridLineColorCommand;

    protected virtual void BindCommands()
    {
        CommandBindings.Add(new CommandBinding(RegionCommands.ChangePlotBackgroundCommand, ChangeBackgroundCommandExecute));
        CommandBindings.Add(new CommandBinding(RegionCommands.ChangePlotBackgroundGrayCommand, ChangeBackgroundCommandExecute));
        CommandBindings.Add(new CommandBinding(PlotControl.ToggleTicks, ToggleTicksExecuted, CanExecuteCommandWithBooleanParameterOnTargetAxes));
        CommandBindings.Add(new CommandBinding(PlotControl.ToggleNumbered, ToggleNumberedExecuted, CanExecuteCommandWithBooleanParameterOnTargetAxes));
        WpfUtils.AddPreemptiveCommandBinding(this, EquationCommands.Commit, (sender, args) =>
        {
            Commit();
        }, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, EquationCommands.ToggleHideFromCalculationContext, OnToggleHideFromCalculationContext, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, EquationCommands.SetNumberFormatFieldCommand, OnSetNumberFormatPropertyPreview, null, bindingMarksEventAsHandled: true);
        WpfUtils.AddPreemptiveCommandBinding(this, EquationCommands.ClearResultFormat, OnClearResultFormatPreview, CanClearResultFormat, bindingMarksEventAsHandled: true);
        CommandBindings.Add(new CommandBinding(EquationCommands.Traverse, OnTraverseForward, OnCanTraverseForward));
        CommandBindings.Add(new CommandBinding(EquationCommands.BackwardsTraverse, OnTraverseBackward, OnCanTraverseBackwards));
        CommandBindings.Add(new CommandBinding(ActivateCommand, ActivateExecuted));
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.ClearMathFormatCommand, null, CanExecuteMathFormatCommandPreview, bindingMarksEventAsHandled: false);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.IncreaseFontSizeCommand, null, CanExecuteMathFormatCommandPreview, bindingMarksEventAsHandled: false);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.DecreaseFontSizeCommand, null, CanExecuteMathFormatCommandPreview, bindingMarksEventAsHandled: false);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.ChangeFontColorCommand, null, CanExecuteMathFormatCommandPreview, bindingMarksEventAsHandled: false);
        WpfUtils.AddPreemptiveCommandBinding(this, MathFormat.ChangeHighlightColorCommand, null, CanExecuteMathFormatCommandPreview, bindingMarksEventAsHandled: false);
        CommandBindings.Add(new CommandBinding(ToggleGridLinesCommand, ToggleGridLinesExecuted, CanExecuteToggleGridLines));
        CommandBindings.Add(new CommandBinding(ChangeGridLineColorCommand, ChangeGridLineColorExecuted, CanExecuteChangeGridLineColor));
        CommandBindings.Add(new CommandBinding(RichTextBase.ApplyTextStyleCommand, HandleApplyTextStyleCommand, CanExecuteApplyTextStyleCommand));
    }

    static PlotControlBase()
    {
        _typeOfThis = typeof(PlotControlBase);
        addRowCommand = new RoutedCommand("AddRow", _typeOfThis);
        DeleteTraceCommand = new RoutedCommand("DeleteTrace", _typeOfThis);
        TogglePlotLegendVisibilityCommand = new RoutedUICommandWithFunctionalityKey("Toggle Plot Legend Visibility", "TogglePlotLegendVisibility", _typeOfThis, EnumFunctionalityKey.PlotsCategoryTogglePlotLegendVisibility);
        ToggleGridLinesCommand = new RoutedUICommandWithFunctionalityKey("ToggleGridLines", "ToggleGridLines", _typeOfThis, EnumFunctionalityKey.PlotsCategoryTogglePlotGridlines);
        ChangeGridLineColorCommand = new RoutedUICommandWithFunctionalityKey("ChangeGridLineColor", "ChangeGridLineColor", _typeOfThis, EnumFunctionalityKey.PlotsCategoryChangePlotGridlinesColor);
        ChangeTraceLineCommand = new RoutedCommand("ChangeTraceLine", _typeOfThis);
        ChangeTraceWeightCommand = new RoutedCommand("ChangeTraceWeight", _typeOfThis);
        ChangeTraceColorCommand = new RoutedCommand("ChangeTraceColor", _typeOfThis);
        ChangeTraceSymbolCommand = new RoutedCommand("ChangeTraceSymbol", _typeOfThis);
        ActivateCommand = PlotViewModel.ActivateCommand;
        ChangeOriginPositioningCommand = new RoutedUICommandWithFunctionalityKey("Change Origin Positioning", "ChangeOriginPositioningCommand", _typeOfThis, EnumFunctionalityKey.UndefinedKeyCommand);
        HasOriginPositioningProperty = DependencyProperty.Register("HasOriginPositioning", typeof(bool), typeof(FrameworkElement), new PropertyMetadata(false, HasOriginPositioningPropertyChanged));
        _showGridLinesProperty = DependencyProperty.Register("ShowGridLines", typeof(bool), _typeOfThis, new PropertyMetadata(false));
        _gridLineColorProperty = DependencyProperty.Register("GridLineColor", typeof(Brush), _typeOfThis, new PropertyMetadata(new SolidColorBrush(PlotCommonConstants.DefaultGridLineColor)));
        ChangeNumOfPointsCommand = new RoutedCommand("ChangeNumOfPoints", _typeOfThis);
        SelectedTracesNumOfPointsProperty = DependencyProperty.Register("SelectedTracesNumOfPoints", typeof(int), _typeOfThis, new PropertyMetadata(-1));
        IsNumberOfPointsAvailableBaseProperty = DependencyProperty.Register("IsNumberOfPointsAvailableBase", typeof(bool), _typeOfThis, new PropertyMetadata(false));
        NumberOfPointsValuesCollectionProperty = DependencyProperty.Register("NumberOfPointsValuesCollection", typeof(IEnumerable<string>), _typeOfThis);
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(_typeOfThis));
        WhiteboardDependencyProperties.IsActiveProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(IsActiveRegionChanged));
        WhiteboardDependencyProperties.IsSelectedProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(IsSelectedChanged));
        WorksheetPropertiesManager.RegisterToWorksheetPropertyNotifications(_typeOfThis);
        EngineErrorMessages.MergeDictionary(ResourceProvider<AxisLimitsErrorsDictionary>.Instance);
        _showTicksProperty = PlotCommonProperties.ShowTicksProperty.AddOwner(_typeOfThis);
        _showNumbersProperty = PlotCommonProperties.ShowNumbersProperty.AddOwner(_typeOfThis);
        PlotBackgroundTypeProperty = AttachedProperties.PlotBackgroundTypeProperty.AddOwner(_typeOfThis, new PropertyMetadata(BackgroundTypeE.Undefined, OnBackgroundTypeChanged));
        CalcIsDisabledProperty = EquationControl.CalcIsDisabledProperty.AddOwner(_typeOfThis);
        DisplayNumberFormatProperty = EquationControl.DisplayNumberFormatProperty.AddOwner(_typeOfThis);
        ShowAxisExpressionsProperty = PlotCommonProperties.ShowAxisExpressionsProperty.AddOwner(_typeOfThis);
    }

    private static readonly global::System.Windows.DependencyProperty _showTicksProperty;

    private static readonly global::System.Windows.DependencyProperty _showNumbersProperty;

    private global::Quire.Controls.Plots.PlotGraphAxis[] _targetAxes;

    protected PlotControlBase()
    {
        BindCommands();
        MathFormatElements = new List<ICurrentMathFormatProperty>();
        AddHandler(UIElement.LostFocusEvent, new RoutedEventHandler(HandleLostFocus), handledEventsToo: true);
        AddHandler(UIElement.GotFocusEvent, new RoutedEventHandler(HandleGotFocus), handledEventsToo: true);
    }

    public IPlotEquation ActivePlotEquation
    {
        get
        {
            return _activePlotEquation;
        }
        set
        {
            if (_activePlotEquation != value)
            {
                _activePlotEquation = value;
                FirePropertyChanged("ActivePlotEquation");
            }
        }
    }

    protected abstract void Commit();

    public static readonly global::System.Windows.Input.RoutedCommand ChangeTraceLineCommand;

    public static readonly global::System.Windows.Input.RoutedCommand ChangeTraceWeightCommand;

    public static readonly global::System.Windows.Input.RoutedCommand ChangeTraceColorCommand;

    public static readonly global::System.Windows.Input.RoutedCommand ChangeTraceSymbolCommand;

    public static readonly global::System.Windows.Input.RoutedCommand ActivateCommand;

    private global::Quire.Controls.Plots.Presenter.IPlotEquation _activePlotEquation;

    public virtual void DelegateFocus()
    {
        EquationControl equation = ActivePlotEquation.ActiveEquation;
        bool plotSuppressBringIntoView = !AttachedProperties.GetIsBringToView(this);
        DebugTools.DevAssert(equation.IsLoaded || !plotSuppressBringIntoView, null);
        WpfUtils.ExecuteOnLoad(equation, () =>
        {
            if (DebugTools.DevAssert(equation == ActivePlotEquation?.ActiveEquation, null).Passed)
            {
                AttachedProperties.SuppressBringIntoViewIfNeededAndExecute(equation, () =>
                {
                    ActivePlotEquation.DelegateFocus();
                }, plotSuppressBringIntoView);
            }
        });
    }

    public event global::System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

    public void HandleMathFormatChanged(DependencyPropertyChangedEventArgs e)
    {
    }

    public event global::System.Action<global::Quire.Controls.Core.IWhiteboardItem> OnGotFocusEvent = delegate { };

    public event global::System.Action<global::Quire.Controls.Core.IWhiteboardItem, global::Quire.Direction> RequestRemove = delegate { };

    public double VerticalAlignmentOffset => 0.0;

    public bool IsEmpty => false;

    public void Activate(bool isActive)
    {
        if (isActive && !IsKeyboardFocusWithin)
        {
            AppServiceRegistry.GetService<IFrameworkElementFacade>().ExecuteOnLoad(this, DelegateFocus);
        }
    }

    public Vector? NavigateIntoItem(Direction direction)
    {
        Vector? result = null;
        Activate(isActive: true);
        IWhiteboardItem whiteboardItem = null;
        switch (direction)
        {
            case Direction.Left:
            case Direction.Up:
                whiteboardItem = LastChildItem;
                break;
            case Direction.Right:
            case Direction.Down:
                whiteboardItem = FirstChildItem;
                break;
        }
        if (whiteboardItem != null)
        {
            result = whiteboardItem.NavigateIntoItem(direction);
        }
        return result;
    }

    public void SimulateMouseClick(Point location, int numberOfClicks)
    {
        Activate(isActive: true);
    }

    public bool IgnoreForHorizontalMovementAndWidth => false;

    protected virtual IWhiteboardItem LastChildItem
    {
        get
        {
            throw new NotImplementedException();
        }
    }

    protected virtual IWhiteboardItem FirstChildItem
    {
        get
        {
            throw new NotImplementedException();
        }
    }

    protected EquationControl ActiveEquation
    {
        get
        {
            return _activeEquation;
        }
        set
        {
            if (_activeEquation != null)
            {
                _activeEquation.PropertyChanged -= EquationControlPropertyChangedHandler;
            }
            _activeEquation = value;
            if (_activeEquation != null)
            {
                _activeEquation.PropertyChanged += EquationControlPropertyChangedHandler;
            }
            EquationControlPropertyChangedHandler(_activeEquation, new PropertyChangedEventArgs("CurrentIdLabel"));
            EquationControlPropertyChangedHandler(_activeEquation, new PropertyChangedEventArgs("CurrentDisplayIdLabel"));
            UpdateMathFormat();
        }
    }

    private void EquationControlPropertyChangedHandler(object sender, PropertyChangedEventArgs propertyChangedEventArgs)
    {
        ICurrentIdLabelProperty currentIdLabelProperty = sender as ICurrentIdLabelProperty;
        if (currentIdLabelProperty != null && propertyChangedEventArgs.PropertyName == "CurrentIdLabel")
        {
            CurrentIdLabel = currentIdLabelProperty.CurrentIdLabel;
        }
        if (currentIdLabelProperty != null && propertyChangedEventArgs.PropertyName == "CurrentDisplayIdLabel")
        {
            CurrentDisplayIdLabel = currentIdLabelProperty.CurrentDisplayIdLabel;
        }
    }

    public Size GridCellSize
    {
        get
        {
            try
            {
                return WorksheetPropertiesManager.GetWorksheetProperties(this).GridCellSize;
            }
            catch (DevAssertionException)
            {
                return new Size(WpfUtils.InchesToDips(0.2), WpfUtils.InchesToDips(0.2));
            }
        }
    }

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
            IdLabels? idLabels = value == IdLabels.None ? null : value;
            if (_currentDisplayIdLabel == idLabels)
            {
                return;
            }
            _currentDisplayIdLabel = idLabels;
            FirePropertyChanged("CurrentDisplayIdLabel");
        }
    }

    protected override void OnPreviewGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnPreviewGotKeyboardFocus(e);
        ActiveEquation = (e.OriginalSource as DependencyObject).TryFindAncestorIncludingSelf<EquationControl>();
    }

    protected void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    private static void ChangeBackgroundCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        if ((AssertionE)DebugTools.DevAssert(sender is PlotControlBase, null) == AssertionE.Failed)
        {
            return;
        }
        try
        {
            BackgroundTypeE newPropValue = (BackgroundTypeE)Enum.Parse(typeof(BackgroundTypeE), e.Parameter.ToString());
            SetRegionPropertyCommand<PlotControlBase, BackgroundTypeE> command = new SetRegionPropertyCommand<PlotControlBase, BackgroundTypeE>(sender as PlotControlBase, newPropValue, "Set Background", AttachedProperties.GetPlotBackgroundType, AttachedProperties.SetPlotBackgroundType);
            command.Execute();
        }
        catch (ArgumentException ex)
        {
            DebugTools.DevAssert(false, ex.Message);
        }
    }

    private static void OnBackgroundTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        ((PlotControlBase)(object)d).OnBackgroundTypeChanged((BackgroundTypeE)args.NewValue);
    }

    public event global::Quire.Delegate1<global::Quire.Controls.Core.BackgroundTypeE> BackgroundTypePropertyChanged;

    protected virtual void OnBackgroundTypeChanged(BackgroundTypeE newValue)
    {
        if (BackgroundTypePropertyChanged != null)
        {
            BackgroundTypePropertyChanged(newValue);
        }
    }

    public BackgroundTypeE PlotBackgroundType
    {
        get
        {
            return (BackgroundTypeE)((DependencyObject)this).GetValue(PlotBackgroundTypeProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(PlotBackgroundTypeProperty, (object)value);
        }
    }

    public bool IsActiveRegion => WhiteboardDependencyProperties.GetIsActive(this);

    public event global::System.Action<global::Quire.Calculation.Core.ICalculatableContainer, global::Quire.Calculation.Core.ICalculatable> CalculatableAdded;

    public event global::System.Action<global::Quire.Calculation.Core.ICalculatable> CalculatableRemoved;

    public event global::System.Action<global::Quire.Calculation.Core.ICalculatable> CalculatableMoved;

    protected void FireCalculatableContainerCalculatableAdded(ICalculatable calculatable)
    {
        if (CalculatableAdded != null)
        {
            CalculatableAdded(this, calculatable);
        }
    }

    protected void FireCalculatableContainerCalculatableRemoved(ICalculatable calculatable)
    {
        if (CalculatableRemoved != null)
        {
            CalculatableRemoved(calculatable);
        }
    }

    protected virtual void FireCalculatableMoved(ICalculatable calculatable)
    {
        if (CalculatableMoved != null)
        {
            CalculatableMoved(calculatable);
        }
    }

    private global::Quire.Controls.EquationControl _activeEquation;

    private global::System.Nullable<global::Quire.Controls.Core.IdLabels> _currentIdLabel;

    private global::System.Nullable<global::Quire.Controls.Core.IdLabels> _currentDisplayIdLabel;

    public static readonly global::System.Windows.DependencyProperty PlotBackgroundTypeProperty;

    private static readonly global::System.Windows.DependencyProperty CalcIsDisabledProperty;

    public virtual IEnumerable<ICalculatable> CalculatableChildren
    {
        get
        {
            yield break;
        }
    }

    public bool IsTabNavigatable => !CalcIsDisabled;

    public bool CalcIsDisabled
    {
        get
        {
            return (bool)((DependencyObject)this).GetValue(CalcIsDisabledProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(CalcIsDisabledProperty, (object)value);
        }
    }

    public bool HasOriginPositioning
    {
        get
        {
            return (bool)((DependencyObject)this).GetValue(HasOriginPositioningProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(HasOriginPositioningProperty, (object)value);
        }
    }

    public bool CanHideFromCalculationContext => true;

    public abstract bool HideFromCalculationContext { get; set; }

    protected abstract bool ErrorIsNotNull { get; }

    protected abstract string ErrorMessage { get; }

    public event global::Quire.Delegate1<bool> HasOriginPositioningChanged;

    internal void FireHasOriginPositioningChanged()
    {
        if (HasOriginPositioningChanged != null)
        {
            HasOriginPositioningChanged(HasOriginPositioning);
        }
    }

    private static void ChangeOriginPositioningCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        if (sender is PlotControlBase && e.Parameter is ButtonCommandParameter)
        {
            (sender as PlotControlBase).ChangeOriginPositioning(!((ButtonCommandParameter)e.Parameter).IsChecked);
        }
        else
        {
            DebugTools.DevAssert(false, null);
        }
    }

    public virtual void ChangeOriginPositioning(bool newValue)
    {
    }

    protected void BindChangeOriginPositioningCommand()
    {
        CommandBindings.Add(new CommandBinding(ChangeOriginPositioningCommand, ChangeOriginPositioningCommandExecute));
    }

    protected static void UpdateHasOriginPositioningOfAxes(bool newValue, PlotGraphAxis rangeAxis, PlotGraphAxis primaryResultAxis)
    {
        using (new CommandScope("Call undoable cmds for updating HasOriginPositioning of x and y axis"))
        {
            int index = rangeAxis.PositionTickMark;
            int primaryAxisPosition = primaryResultAxis.PositionTickMark;
            if (newValue)
            {
                primaryResultAxis.FindClosestTickValueToZero(ref index);
                rangeAxis.FindClosestTickValueToZero(ref primaryAxisPosition);
            }
            new AxisSetTickNumberCommand(rangeAxis, index, newValue).Execute();
            new AxisSetTickNumberCommand(primaryResultAxis, primaryAxisPosition, newValue).Execute();
        }
    }

    private void HandleLostFocus(object sender, RoutedEventArgs e)
    {
        DependencyObject val = e.OriginalSource as DependencyObject;
        IInputElement focusedElement = FocusManager.GetFocusedElement(FocusManager.GetFocusScope(val));
        DependencyObject newFocused = focusedElement as DependencyObject;
        HandleLostFocus(val, newFocused);
    }

    private void HandleGotFocus(object sender, RoutedEventArgs e)
    {
        if (e.Handled)
        {
            ICanBlockFocus canBlockFocus = CanBlockFocusUtils.TryFindICanBlockFocusAncestorUntilGivenAncestorIsReached(e, this);
            if (canBlockFocus != null && canBlockFocus.BlockFocus)
            {
                return;
            }
        }
        HandleGotFocusOverride(e.OriginalSource as DependencyObject);
        OnGotFocusEvent(this);
    }

    protected abstract void HandleLostFocus(global::System.Windows.DependencyObject oldFocused, global::System.Windows.DependencyObject newFocused);

    protected virtual void HandleGotFocusOverride(DependencyObject newFocused)
    {
    }

    private static void OnToggleHideFromCalculationContext(object sender, ExecutedRoutedEventArgs e)
    {
        if (sender is PlotControlBase)
        {
            (sender as PlotControlBase).HideFromCalculationContext = !(sender as PlotControlBase).HideFromCalculationContext;
            e.Handled = true;
        }
    }

    protected static void HasOriginPositioningPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (dependencyObject is PlotControlBase && dependencyPropertyChangedEventArgs.NewValue is bool)
        {
            (dependencyObject as PlotControlBase).FireHasOriginPositioningChanged();
        }
    }

    public NumberFormat CurrentNumberFormat
    {
        get
        {
            return _currentNumberFormat;
        }
        set
        {
            if (_currentNumberFormat != value)
            {
                _currentNumberFormat = value;
                FirePropertyChanged("CurrentNumberFormat");
            }
        }
    }

    public NumberFormat DisplayNumberFormat
    {
        get
        {
            return (NumberFormat)((DependencyObject)this).GetValue(DisplayNumberFormatProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(DisplayNumberFormatProperty, (object)value);
        }
    }

    protected static NumberFormat CreateLocalNumberFormatIfNeeded(PlotGraphAxis axis)
    {
        if (!axis.HasLocalValue(PlotGraphAxis.DisplayNumberFormatProperty))
        {
            DebugTools.DevAssert(axis.DisplayNumberFormat != null, null);
            axis.DisplayNumberFormat = ((axis.DisplayNumberFormat != null) ? axis.DisplayNumberFormat.Clone() : new NumberFormat());
        }
        return axis.DisplayNumberFormat;
    }

    public RichTextTitle ActiveRichTextTitle
    {
        get
        {
            return _activeRichTextTitle;
        }
        set
        {
            if (_activeRichTextTitle != value)
            {
                _activeRichTextTitle = value;
                FirePropertyChanged("IsSubscript");
                FirePropertyChanged("IsSuperscript");
                FirePropertyChanged("ActiveRichTextTitle");
            }
        }
    }

    public PlotItem ActivePlotItem
    {
        get
        {
            return _activePlotItem;
        }
        set
        {
            if (_activePlotItem != value)
            {
                _activePlotItem = value;
                FirePropertyChanged("ActivePlotItem");
            }
        }
    }

    public PlotGraphAxis ActiveAxis
    {
        get
        {
            return _activeAxis;
        }
        set
        {
            if (_activeAxis != value)
            {
                _activeAxis = value;
                UpdateTargetAxes();
                FirePropertyChanged("ActiveAxis");
            }
        }
    }

    protected void UpdateTargetAxes()
    {
        if (ActivePlotItem != null)
        {
            TargetAxes = null;
            return;
        }
        TargetAxes = ((IsActiveRegion && ActiveAxis != null) ? new PlotGraphAxis[1] { ActiveAxis } : Axes);
    }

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

    public void ShowError(EngineError error)
    {
        foreach (ICalculatable calculatableChild in CalculatableChildren)
        {
            if (calculatableChild is ICalculationErrorOwner calculationErrorOwner && calculationErrorOwner.ContainsError(error))
            {
                calculationErrorOwner.ShowError(error);
                break;
            }
        }
    }

    public EngineError CurrentError
    {
        get
        {
            ICalculationErrorOwner errorOwner = WpfUtils.GetFocusedAncestorOfTypeElement<EquationControl>(this);
            return errorOwner?.CurrentError;
        }
    }

    protected virtual bool ErrorFrameShouldBeVisible => ErrorIsNotNull;

    public bool ShowAxisExpressions
    {
        get
        {
            return (bool)((DependencyObject)this).GetValue(ShowAxisExpressionsProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(ShowAxisExpressionsProperty, (object)value);
        }
    }

    public abstract global::System.Windows.Size PlotGraphSize { get; }

    public abstract global::Quire.Controls.Plots.Presenter.PlotType PlotType { get; protected set; }

    protected void ShowHideErrorFrame()
    {
        if (ErrorFrameShouldBeVisible)
        {
            if (PlotErrorFrame == null)
            {
                PlotErrorFrame = PlotControl.CreateErrorFrame(this);
            }
        }
        else if (PlotErrorFrame != null)
        {
            PlotErrorFrame.Remove();
            PlotErrorFrame = null;
        }
    }

    protected void HideErrorMessage()
    {
        if (ErrorAdorner != null)
        {
            ErrorAdorner.Remove();
            ErrorAdorner = null;
        }
    }

    protected void ShowErrorMessage(string errorMessage)
    {
        ErrorAdorner = new NodeMessageAdorner(this, errorMessage, NodeMessageAdornerType.Error);
    }

    protected void ShowHideErrorMessage()
    {
        HideErrorMessage();
        string errorMessage = ErrorMessage;
        if (ErrorMessage != null)
        {
            ShowErrorMessage(errorMessage);
        }
    }

    protected static void ToggleTicksExecuted(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
    {
        if (sender is PlotControlBase plotControlBase)
        {
            plotControlBase.ToggleTicks(executedRoutedEventArgs.Parameter);
        }
    }

    public bool ShowGridLines
    {
        get
        {
            return (bool)((DependencyObject)this).GetValue(_showGridLinesProperty);
        }
        protected set
        {
            ((DependencyObject)this).SetValue(_showGridLinesProperty, (object)value);
        }
    }

    public static readonly global::System.Windows.Input.RoutedUICommand ChangeOriginPositioningCommand;

    public static readonly global::System.Windows.DependencyProperty HasOriginPositioningProperty;

    protected global::Quire.Controls.Internal.RubberBandHighlighter PlotErrorFrame;

    protected global::Quire.Controls.Core.NodeMessageAdorner ErrorAdorner;

    private global::Quire.Controls.Core.NumberFormat _currentNumberFormat;

    public static readonly global::System.Windows.DependencyProperty DisplayNumberFormatProperty;

    private global::Quire.Controls.Text.RichTextTitle _activeRichTextTitle;

    private global::Quire.Controls.Plots.PlotItem _activePlotItem;

    protected global::Quire.Controls.Plots.PlotGraphAxis _activeAxis;

    public static readonly global::System.Windows.DependencyProperty ShowAxisExpressionsProperty;

    private static readonly global::System.Windows.DependencyProperty _showGridLinesProperty;

    private bool GetShowGridLines()
    {
        if (TargetAxes == null)
        {
            return false;
        }
        return TargetAxes.GetCommonValue(plotGraphAxis => plotGraphAxis.ShowGridLines, defaultValue: false);
    }

    private static void ToggleGridLinesExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        if (sender is PlotControlBase plotControlBase)
        {
            plotControlBase.ToggleGridLines(e.Parameter);
        }
    }

    public Brush GridLineColor
    {
        get
        {
            return (Brush)((DependencyObject)this).GetValue(_gridLineColorProperty);
        }
        protected set
        {
            ((DependencyObject)this).SetValue(_gridLineColorProperty, (object)value);
        }
    }

    private Brush GetGridLineColor()
    {
        if (TargetAxes == null || TargetAxes.Length == 0)
        {
            return GridLineColor;
        }
        return new SolidColorBrush(TargetAxes[0].GridLineColor);
    }

    private void UpdateShowGridLines()
    {
        ShowGridLines = GetShowGridLines();
    }

    private void UpdateGridLineColor()
    {
        GridLineColor = GetGridLineColor();
    }

    private void UpdateGridLines()
    {
        UpdateShowGridLines();
        UpdateGridLineColor();
    }

    private static readonly global::System.Windows.DependencyProperty _gridLineColorProperty;

    private void ToggleGridLines(object parameter)
    {
        bool newValue = GetNewValue(ShowGridLines, parameter);
        ExecuteAxesSetPropertyCommand(newValue, (plotGraphAxis, value) =>
        {
            plotGraphAxis.ShowGridLines = value;
        }, plotGraphAxis => plotGraphAxis.ShowGridLines);
        UpdateShowGridLines();
    }

    private static void CanExecuteToggleGridLines(object sender, CanExecuteRoutedEventArgs e)
    {
        if (sender is PlotControlBase { ActiveAxis: not null } && (sender is XYPlotControl || sender is PolarPlotControl))
        {
            e.CanExecute = true;
        }
    }

    private static void ChangeGridLineColorExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        if (sender is PlotControlBase plotControlBase && e.Parameter is SolidColorBrush parameter)
        {
            plotControlBase.ChangeGridLineColor(parameter);
        }
    }

    private void ChangeGridLineColor(object parameter)
    {
        if (parameter is SolidColorBrush solidColorBrush)
        {
            ExecuteAxesSetPropertyCommand(solidColorBrush.Color, (plotGraphAxis, value) =>
            {
                plotGraphAxis.GridLineColor = value;
            }, plotGraphAxis => plotGraphAxis.GridLineColor, "Set grid line color");
            UpdateGridLineColor();
        }
    }

    private static void CanExecuteChangeGridLineColor(object sender, CanExecuteRoutedEventArgs e)
    {
        if (sender is PlotControlBase plotControlBase)
        {
            e.CanExecute = plotControlBase.ShowGridLines;
        }
    }

    private void ToggleTicks(object parameter)
    {
        ExecuteAxesSetPropertyCommand(GetNewValue(ShowTicks, parameter), (plotGraphAxis, value) =>
        {
            plotGraphAxis.ShowTicks = value;
        }, plotGraphAxis => plotGraphAxis.ShowTicks);
    }

    private bool GetNewValue(bool currentValue, object parameter)
    {
        if (IsActiveRegion)
        {
            return !currentValue;
        }
        if (parameter is bool)
        {
            return !(bool)parameter;
        }
        return !currentValue;
    }

    private void ExecuteAxesSetPropertyCommand(bool newValue, Action<PlotGraphAxis, bool> set, Func<PlotGraphAxis, bool> get)
    {
        if (CanExecuteCommandsOnTargetAxes)
        {
            CommandBuffer.Execute(new AxesSetPropertyCommand(TargetAxes, newValue, set, get));
        }
    }

    private void ExecuteAxesSetPropertyCommand<T>(T newValue, Action<PlotGraphAxis, T> set, Func<PlotGraphAxis, T> get, string name = null)
    {
        if (CanExecuteCommandsOnTargetAxes)
        {
            CommandBuffer.Execute(new AxesSetPropertyCommand<T>(TargetAxes, newValue, set, get, name));
        }
    }

    private bool CanExecuteCommandsOnTargetAxes => TargetAxes != null;

    public bool ShowTicks
    {
        get
        {
            return (bool)((DependencyObject)this).GetValue(_showTicksProperty);
        }
        protected set
        {
            ((DependencyObject)this).SetValue(_showTicksProperty, (object)value);
        }
    }

    private bool GetShowTicks()
    {
        if (TargetAxes == null)
        {
            return false;
        }
        return TargetAxes.GetCommonValue(plotGraphAxis => plotGraphAxis.ShowTicks, (bool)PlotGraphAxis.ShowTicksProperty.DefaultMetadata.DefaultValue);
    }

    public bool ShowNumbers
    {
        get
        {
            return (bool)((DependencyObject)this).GetValue(_showNumbersProperty);
        }
        protected set
        {
            ((DependencyObject)this).SetValue(_showNumbersProperty, (object)value);
        }
    }

    private bool GetShowNumbers()
    {
        if (TargetAxes == null)
        {
            return false;
        }
        return TargetAxes.GetCommonValue(plotGraphAxis => plotGraphAxis.ShowNumbers, (bool)PlotGraphAxis.ShowNumbersProperty.DefaultMetadata.DefaultValue);
    }

    protected PlotGraphAxis[] Axes
    {
        get
        {
            return _axes;
        }
        set
        {
            if (_axes != value)
            {
                _axes = value;
                UpdateTargetAxes();
            }
        }
    }

    protected static void CanExecuteCommandWithBooleanParameterOnTargetAxes(object sender, CanExecuteRoutedEventArgs e)
    {
        if (sender is PlotControlBase plotControlBase && e.Parameter is bool)
        {
            e.CanExecute = plotControlBase.CanExecuteCommandsOnTargetAxes;
        }
    }

    protected static void ToggleNumberedExecuted(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
    {
        if (sender is PlotControlBase plotControlBase)
        {
            plotControlBase.ToggleNumbered(executedRoutedEventArgs.Parameter);
        }
    }

    private global::Quire.Controls.Plots.PlotGraphAxis[] _axes;

    private void ToggleNumbered(object parameter)
    {
        ExecuteAxesSetPropertyCommand(GetNewValue(ShowNumbers, parameter), (plotGraphAxis, value) =>
        {
            plotGraphAxis.ShowNumbers = value;
        }, plotGraphAxis => plotGraphAxis.ShowNumbers);
    }

    protected static void IsActiveRegionChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (dependencyObject is PlotControlBase && dependencyPropertyChangedEventArgs.NewValue is bool)
        {
            (dependencyObject as PlotControlBase).IsActiveRegionChanged((bool)dependencyPropertyChangedEventArgs.NewValue);
        }
    }

    protected virtual void IsActiveRegionChanged(bool newValue)
    {
        UpdateTargetAxes();
    }

    private static void IsSelectedChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (dependencyObject is PlotControlBase && dependencyPropertyChangedEventArgs.NewValue is bool)
        {
            (dependencyObject as PlotControlBase).IsSelectedChanged((bool)dependencyPropertyChangedEventArgs.NewValue);
        }
    }

    protected virtual void IsSelectedChanged(bool newValue)
    {
        MathFormatElements = (newValue ? GetPlotEquations() : null);
    }

    protected abstract global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Plots.Presenter.IPlotEquation> GetPlotEquations();

    public void OnWorksheetPropertiesChanged(string[] propertyNames, IWorksheetProperties oldProperties, IWorksheetProperties newProperties)
    {
        foreach (string text in propertyNames)
        {
            if (text == "GridCellSize")
            {
                FirePropertyChanged(text);
            }
        }
    }

    protected override bool ShouldSerializeProperty(global::System.Windows.DependencyProperty dp) => base.ShouldSerializeProperty(dp);

    public new bool ShouldSerializeResources()
    {
        return false;
    }

    protected void OnTraverseForward(object sender, ExecutedRoutedEventArgs e)
    {
        OnTraverse((FocusNavigationDirection)0);
    }

    protected void OnTraverseBackward(object sender, ExecutedRoutedEventArgs e)
    {
        OnTraverse((FocusNavigationDirection)1);
    }

    protected void OnCanTraverseForward(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = GetNextTraversalItem(1) != null;
    }

    protected void OnCanTraverseBackwards(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = GetNextTraversalItem(-1) != null;
    }

    protected abstract global::System.Collections.Generic.List<global::Quire.Controls.EquationControl> BuildEquationList();

    protected virtual List<RichTextTitle> BuildLabelsList()
    {
        return null;
    }

    protected virtual List<EquationControl> CreateTickMarksAndMarkersList()
    {
        return null;
    }

    private UIElement GetNextTraversalItem(int step)
    {
        IList<EquationControl> list;
        bool isCyclic;
        if (ActivePlotEquation.ActiveEquation == ActiveEquation)
        {
            list = BuildEquationList();
            isCyclic = false;
        }
        else
        {
            list = CreateTickMarksAndMarkersList();
            isCyclic = true;
        }
        int nextTraversalIndex = GetNextTraversalIndex(list, ActiveEquation, step, isCyclic);
        if (nextTraversalIndex != -1)
        {
            return list[nextTraversalIndex];
        }
        return null;
    }

    public static int GetNextTraversalIndex(IList<EquationControl> items, EquationControl active, int step, bool isCyclic)
    {
        if (items == null)
        {
            return -1;
        }
        int num = items.IndexOf(active);
        int itemCount = items.Count();
        int foundIndex = -1;
        int attemptCount = 1;
        int candidateIndex;
        do
        {
            candidateIndex = num + step * attemptCount;
            if (isCyclic)
            {
                candidateIndex %= itemCount;
                if (candidateIndex < 0)
                {
                    candidateIndex += itemCount;
                }
            }
            if (candidateIndex >= 0 && candidateIndex < itemCount)
            {
                foundIndex = candidateIndex;
            }
            attemptCount++;
        }
        while (attemptCount < itemCount && foundIndex == -1 && candidateIndex >= 0 && candidateIndex < itemCount);
        return foundIndex;
    }

    protected virtual void OnTraversedFocusEvent(object sender, CustomRoutedEventArgs<FocusNavigationDirection> args)
    {
    }

    private void OnTraverse(FocusNavigationDirection direction)
    {
        int step;
        if ((int)direction == 0)
        {
            step = 1;
        }
        else
        {
            DebugTools.DevAssert((int)direction == 1, null);
            step = -1;
        }
        UIElement nextTraversalItem = GetNextTraversalItem(step);
        DebugTools.DevAssert(nextTraversalItem != null, null);
        ActivateCommand.Execute(null, nextTraversalItem);
        nextTraversalItem.RaiseEvent(new CustomRoutedEventArgs<FocusNavigationDirection>(CommonRoutedEvents.TraversedFocusEvent, direction));
    }

    protected void AddEquationsFromList(EquationList equationList, List<EquationControl> list)
    {
        for (int num = 0; num < equationList.EquationCount; num++)
        {
            list.Add(equationList[num].Exp);
            if (!(equationList[num] is PlotEquationWOUnit))
            {
                list.Add(equationList[num].Scaling);
            }
        }
    }

    protected static void ActivateExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.OriginalSource is PlotControlBase)
        {
            PlotControlBase plotControlBase = e.OriginalSource as PlotControlBase;
            if (!plotControlBase.IsActiveRegion)
            {
                plotControlBase.DelegateFocus();
            }
        }
        else if (e.OriginalSource is UIElement)
        {
            (e.OriginalSource as UIElement).Focus();
        }
        else
        {
            DebugTools.DevAssert(false, null);
        }
    }

    protected PlotGraphAxis[] TargetAxes
    {
        get
        {
            return _targetAxes;
        }
        set
        {
            if (_targetAxes != value)
            {
                if (_targetAxes != null)
                {
                    PlotGraphAxis[] targetAxes = _targetAxes;
                    foreach (PlotGraphAxis obj in targetAxes)
                    {
                        obj.NumberFormatChanged -= PlotGraphAxisNumberFormatChanged;
                        obj.ShowTicksChanged -= UpdateShowTicks;
                        obj.ShowNumbersChanged -= UpdateShowNumbers;
                        obj.ShowGridLinesChanged -= UpdateShowGridLines;
                    }
                }
                _targetAxes = value;
                if (_targetAxes != null)
                {
                    PlotGraphAxis[] targetAxes = _targetAxes;
                    foreach (PlotGraphAxis targetAxis in targetAxes)
                    {
                        targetAxis.NumberFormatChanged += PlotGraphAxisNumberFormatChanged;
                        targetAxis.ShowTicksChanged += UpdateShowTicks;
                        targetAxis.ShowNumbersChanged += UpdateShowNumbers;
                        targetAxis.ShowGridLinesChanged += UpdateGridLines;
                    }
                }
                UpdateCurrentNumberFormat();
                UpdateShowTicks();
                UpdateShowNumbers();
                UpdateGridLines();
            }
        }
    }

    private void UpdateShowNumbers()
    {
        ShowNumbers = GetShowNumbers();
    }

    private void UpdateShowTicks()
    {
        ShowTicks = GetShowTicks();
    }

    private void OnSetNumberFormatPropertyPreview(object sender, ExecutedRoutedEventArgs args)
    {
        using (new CommandScope(args.Command.ToString()))
        {
            PlotGraphAxis[] targetAxes = TargetAxes;
            for (int num = 0; num < targetAxes.Length; num++)
            {
                CreateLocalNumberFormatIfNeeded(targetAxes[num]).SetPropertyValueWithCommand((SetPropertyValueCommandParameter)args.Parameter);
            }
        }
        args.Handled = true;
        UpdateCurrentNumberFormat();
    }

    private void UpdateCurrentNumberFormat()
    {
        CurrentNumberFormat = TargetAxes != null ? NumberFormat.GetCommonNumberFormat(TargetAxes.Select(axis => axis.DisplayNumberFormat), null) : null;
    }

    protected void OnClearResultFormatPreview(object sender, ExecutedRoutedEventArgs args)
    {
        using (new CommandScope(args.Command.ToString()))
        {
            PlotGraphAxis[] targetAxes = TargetAxes;
            for (int num = 0; num < targetAxes.Length; num++)
            {
                targetAxes[num].ClearDisplayNumberFormatWithCommand();
            }
        }
        args.Handled = true;
    }

    private void CanClearResultFormat(object sender, CanExecuteRoutedEventArgs args)
    {
        args.CanExecute = TargetAxes != null && TargetAxes.Any(axis => axis.HasLocalValue(DisplayNumberFormatProperty));
    }

    public abstract void Dispose();

    private void PlotGraphAxisNumberFormatChanged(NumberFormat numberFormat, bool isLocal)
    {
        UpdateCurrentNumberFormat();
    }

    protected string GetErrorMessage(EngineError error)
    {
        string result = null;
        if (error != null)
        {
            string errorCode = error.ErrorCode;
            result = Resources[errorCode] as string;
            string text;
            if (!string.IsNullOrEmpty(result))
            {
                string format = result;
                object[] array = error.ErrorMessageArguments.ToArray();
                text = string.Format(format, (ReadOnlySpan<object>)array);
            }
            else
            {
                text = error.ResourceString;
            }
            result = text;
        }
        return result;
    }

    public abstract int NumberOfPointsMin { get; }

    public abstract int NumberOfPointsMax { get; }

    public int SelectedTracesNumOfPoints
    {
        get
        {
            return (int)((DependencyObject)this).GetValue(SelectedTracesNumOfPointsProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(SelectedTracesNumOfPointsProperty, (object)value);
        }
    }

    public bool IsNumberOfPointsAvailableBase
    {
        get
        {
            return (bool)((DependencyObject)this).GetValue(IsNumberOfPointsAvailableBaseProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(IsNumberOfPointsAvailableBaseProperty, (object)value);
        }
    }

    public IEnumerable<string> NumberOfPointsValuesCollection
    {
        get
        {
            return ((DependencyObject)this).GetValue(NumberOfPointsValuesCollectionProperty) as IEnumerable<string>;
        }
        set
        {
            ((DependencyObject)this).SetValue(NumberOfPointsValuesCollectionProperty, (object)value);
        }
    }

    protected internal bool HasWorksheetProperties => WorksheetPropertiesManager.HasWorksheetProperties(this);

    public virtual void DeserializeEpilog()
    {
    }

    public MathFormat MathFormat
    {
        get
        {
            return _mathFormat;
        }
        private set
        {
            _mathFormat = value;
            FirePropertyChanged("CurrentMathFormat");
        }
    }

    public MathFormat CurrentMathFormat
    {
        get
        {
            return MathFormat;
        }
        set
        {
            throw new NotImplementedException();
        }
    }

    public static readonly global::System.Windows.Input.RoutedCommand ChangeNumOfPointsCommand;

    public static readonly global::System.Windows.DependencyProperty SelectedTracesNumOfPointsProperty;

    public static readonly global::System.Windows.DependencyProperty IsNumberOfPointsAvailableBaseProperty;

    public static readonly global::System.Windows.DependencyProperty NumberOfPointsValuesCollectionProperty;

    private global::Quire.Controls.Core.MathFormat _mathFormat;

    private void UpdateMathFormat()
    {
        ICurrentMathFormatProperty currentMathFormatProperty = GetPlotEquations().FirstOrDefault(equation => equation.ContainedEquationControls.Contains(ActiveEquation));
        MathFormatElements = currentMathFormatProperty == null ? null : new List<ICurrentMathFormatProperty> { currentMathFormatProperty };
    }

    public TextFormat CurrentTextFormat
    {
        get
        {
            return ActiveRichTextTitle?.CurrentTextFormat;
        }
        set
        {
            if (ActiveRichTextTitle != null)
            {
                ActiveRichTextTitle.CurrentTextFormat = value;
            }
        }
    }

    protected void SetActiveTitleForTextFormat(RichTextTitle title)
    {
        if (ActiveRichTextTitle == title)
        {
            return;
        }
        if (ActiveRichTextTitle != null)
        {
            ActiveRichTextTitle.PropertyChanged -= OnActiveTitlePropertyChanged;
        }
        ActiveRichTextTitle = title;
        if (ActiveRichTextTitle != null)
        {
            ActiveRichTextTitle.PropertyChanged += OnActiveTitlePropertyChanged;
        }
        FirePropertyChanged("CurrentTextFormat");
        FirePropertyChanged("CurrentProofingLanguage");
    }

    private void OnActiveTitlePropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
        case "CurrentTextFormat":
            FirePropertyChanged("CurrentTextFormat");
            break;
        case "CurrentProofingLanguage":
            FirePropertyChanged("CurrentProofingLanguage");
            break;
        case "IsSubscript":
        case "IsSuperscript":
            FirePropertyChanged(e.PropertyName);
            break;
        }
    }

    protected RichTextTitle FindRichTextTitleAncestor(DependencyObject element)
    {
        return element.TryFindAncestorIncludingSelf<RichTextTitle>();
    }

    public void ApplyTextFormatPropertyValueToControl(DependencyProperty property, object value, Block block = null)
    {
        ITextFormatCreation textFormatCreation = (ITextFormatCreation)ActiveRichTextTitle;
        if (textFormatCreation != null)
        {
            textFormatCreation.ApplyTextFormatPropertyValueToControl(property, value, block);
        }
    }

    public void SetTextFormatPropertyValue(DependencyProperty property, object value, bool isUndoRedo)
    {
        ITextFormatOwner textFormatOwner = (ITextFormatOwner)ActiveRichTextTitle;
        if (textFormatOwner != null)
        {
            textFormatOwner.SetTextFormatPropertyValue(property, value, isUndoRedo);
        }
    }

    private void HandleApplyTextStyleCommand(object sender, ExecutedRoutedEventArgs e)
    {
        if (!_isExecutingApplyTextStyleCommand && ActiveRichTextTitle != null)
        {
            try
            {
                _isExecutingApplyTextStyleCommand = true;
                RichTextBase.ApplyTextStyleCommand.Execute(e.Parameter, ActiveRichTextTitle);
            }
            finally
            {
                _isExecutingApplyTextStyleCommand = false;
            }
            e.Handled = true;
        }
    }

    private void CanExecuteApplyTextStyleCommand(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = ActiveRichTextTitle != null;
        e.Handled = true;
    }

    public ITextStyleChangedHandler TextStyleChangedHandler
    {
        get
        {
            return _textStyleChangedHandler;
        }
        set
        {
            if (_textStyleChangedHandler == value)
            {
                return;
            }
            _textStyleChangedHandler = value;
            PropagateTextStyleChangedHandler();
        }
    }

    protected virtual void PropagateTextStyleChangedHandler()
    {
    }

    public TextFormat InitialTextFormat
    {
        get
        {
            return _initialTextFormat;
        }
        set
        {
            if (_initialTextFormat == value)
            {
                return;
            }
            _initialTextFormat = value;
            PropagateInitialTextFormat();
        }
    }

    protected virtual void PropagateInitialTextFormat()
    {
    }

    public IEnumerable<ICurrentMathFormatProperty> MathFormatElements
    {
        get
        {
            return _mathFormatElements;
        }
        private set
        {
            if (_mathFormatElements == value)
            {
                return;
            }
            _mathFormatElements = value;
            MathFormat = (_mathFormatElements.IsNullOrEmpty() ? null : new MathFormat(this));
        }
    }

    private void CanExecuteMathFormatCommandPreview(object sender, CanExecuteRoutedEventArgs args)
    {
        if (MathFormat != null)
        {
            return;
        }
        args.CanExecute = false;
        args.Handled = true;
    }

    public bool FirstPropertyForXamlSerialization
    {
        get
        {
            return true;
        }
        set
        {
            InCustomInitialization = true;
            ReadDeserializationFormatsForPaste();
        }
    }

    private void ReadDeserializationFormatsForPaste()
    {
        if (DebugTools.DevAssert(MathFormatForPaste.Instance != null && MathFormatForPaste.Instance.DocumentMathFormat != null && MathFormatForPaste.Instance.DocumentLabeledIdFormat != null, null).Failed)
        {
            return;
        }
        DeserializeMathFormat = MathFormatForPaste.Instance.DocumentMathFormat;
        DeserializeLabeledIdFormat = MathFormatForPaste.Instance.DocumentLabeledIdFormat;
    }

    public virtual IMathFormat DeserializeMathFormat
    {
        get
        {
            return _deserializeMathFormat;
        }
        set
        {
            if (_deserializeMathFormat != value)
            {
                _deserializeMathFormat = value;
                GetPlotEquations().Each(equation =>
                {
                    equation.DeserializeMathFormat = value;
                });
            }
        }
    }

    private bool _isExecutingApplyTextStyleCommand;

    private global::Quire.ITextStyleChangedHandler _textStyleChangedHandler;

    private global::Quire.Core.TextFormat _initialTextFormat;

    private global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.ICurrentMathFormatProperty> _mathFormatElements;

    private global::Quire.Controls.Core.IMathFormat _deserializeMathFormat;

    public virtual IDictionary<IdLabels, ExtendedFont> DeserializeLabeledIdFormat
    {
        get
        {
            return _deserializeLabeledIdFormat;
        }
        set
        {
            if (_deserializeLabeledIdFormat != value)
            {
                _deserializeLabeledIdFormat = value;
                GetPlotEquations().Each(equation =>
                {
                    equation.DeserializeLabeledIdFormat = value;
                });
            }
        }
    }

    private global::System.Collections.Generic.IDictionary<global::Quire.Controls.Core.IdLabels, global::Quire.Controls.Core.ExtendedFont> _deserializeLabeledIdFormat;

    public virtual bool InCustomInitialization
    {
        get
        {
            return _inCustomInitialization;
        }
        set
        {
            if (value != _inCustomInitialization)
            {
                _inCustomInitialization = value;
                GetPlotEquations().Each(equation =>
                {
                    equation.InCustomInitialization = value;
                });
            }
        }
    }

    private bool _inCustomInitialization;

    public IEnumerable<NodeMessageAdorner> NodeMessageAdorners
    {
        get
        {
            List<NodeMessageAdorner> list = new List<NodeMessageAdorner>();
            if (ErrorAdorner != null)
            {
                list.Add(ErrorAdorner);
            }
            return list;
        }
    }

    public string GetHelpContext()
    {
        if (ActivePlotEquation.FocusedEquation == null)
        {
            return null;
        }
        return ActivePlotEquation.FocusedEquation.GetHelpContext();
    }

    IUIElementArrangeInfoProvider IHasChildArrangeInfoProvider.ChildArrangeInfoProvider => HasUIElementArrangeInfoProviderExtension.ArrangeInfoProvider;

    public XmlLanguage CurrentProofingLanguage
    {
        get
        {
            return ActiveRichTextTitle?.CurrentProofingLanguage;
        }
        private set
        {
            if (ActiveRichTextTitle != null && !object.Equals(ActiveRichTextTitle.CurrentProofingLanguage, value))
            {
                ActiveRichTextTitle.Document.Language = value;
            }
        }
    }

    public bool IsSubscript
    {
        get
        {
            if (ActiveRichTextTitle == null)
            {
                return false;
            }
            return ActiveRichTextTitle.IsSubscript;
        }
    }

    public bool IsSuperscript
    {
        get
        {
            if (ActiveRichTextTitle == null)
            {
                return false;
            }
            return ActiveRichTextTitle.IsSuperscript;
        }
    }

    private global::System.Windows.Markup.XmlLanguage _currentProofingLanguage;

}
