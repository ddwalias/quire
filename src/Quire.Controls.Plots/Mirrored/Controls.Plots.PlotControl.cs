#nullable disable
#pragma warning disable

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Markup;
using Quire.Calculation.Core;
using Quire.Calculation.Core.Trace2DResults;
using Quire.Controls.Core;
using Quire.Controls.Core.Serialization;
using Quire.Controls.Internal;
using Quire.FunctionalitiesLimitation;
using Quire.Wpf;
using Quire.Controls.Plots.Presenter;
using Quire.Controls.Plots.Model;
using Quire.Controls.Plots.ViewModel;
using Quire.Controls.Plots.View;
using Quire.PersistentDataObjects;
using Quire.Core;
using Quire.Controls.Plots.PlotCommands;
using Quire.Undo;

namespace Quire.Controls.Plots;

public partial class PlotControl
{
    public global::Quire.Controls.Plots.PlotTitle PlotTitle => _plotTitle;

    internal global::System.Windows.Visibility ResultEquationsVisibility => _resultEquations.Visibility;

    internal global::System.Windows.Visibility RangeEquationsVisibility => _rangeEquations.Visibility;

    internal const string x0 = "PART_X0";

    internal const string y0 = "PART_Y0";

    internal const string partPlotGraph = "PART_PlotGraph";

    internal const string x1 = "PART_X1";

    internal const string sharedY1 = "PART_SharedY1";

    internal const string y1 = "PART_Y1";

    internal const string x2 = "PART_X2";

    internal const string x3 = "PART_X3";

    internal const string x4 = "PART_X4";

    internal const string x5 = "PART_X5";

    internal const string y2 = "PART_Y2";

    internal const string y3 = "PART_Y3";

    internal const string y4 = "PART_Y4";

    internal const string y5 = "PART_Y5";

    internal const string xSplitter = "PART_xSplitter";

    internal const string ySplitter = "PART_ySplitter";

    internal const string RadialAxis = "PART_PlotGraphRadialAxis";

    internal const string AngularAxis = "PART_PlotGraphAngularAxis";

    internal const string TitleTop = "PART_TitleTop";

    internal const string TitleBottom = "PART_TitleBottom";

    internal const string xAxisTitle = "PART_XAxisTitle";

    internal const string yAxisTitle = "PART_YAxisTitle";

    internal const string InitialPlotTitleText = "Plot Title";

    internal const string InitialXAxisTitleText = "X-axis Title";

    internal const string InitialYAxisTitleText = "Y-axis Title";

    internal const string LegendBelow = "PART_PlotLegendBelow";

    internal const string LegendTopLeft = "PART_PlotLegendTopLeft";

    internal const string LegendTopRight = "PART_PlotLegendTopRight";

    internal const string LegendBottomLeft = "PART_PlotLegendBottomLeft";

    internal const string LegendBottomRight = "PART_PlotLegendBottomRight";

    protected const string PlotGrid = "plotGrid";

    private const string MarkersControl = "PART_MarkersControl";

    public const int NumOfPoints_Step = 100;

    public const int NumberOfPoints_Min = 100;

    public const int NumberOfPoints_Max = 3000;

    private static readonly global::Quire.DoubleComparer _doubleComparer;

    private readonly global::Quire.Controls.Plots.EquationList _resultEquations = new EquationList();

    private readonly global::Quire.Controls.Plots.EquationList _rangeEquations = new EquationList();

    internal readonly global::Quire.Controls.Plots.PlotTitle _plotTitle = new PlotTitle(PlotTitleType.Plot);

    private readonly global::Quire.Controls.Plots.IPlotTitleModel _plotTitleModel;

    private readonly global::Quire.Controls.Plots.ViewModel.PlotTitleViewModel _plotTitleViewModel;

    internal readonly global::Quire.Controls.Plots.PlotTitle XAxisTitle = new PlotTitle(PlotTitleType.XAxis);

    internal readonly global::Quire.Controls.Plots.PlotTitle YAxisTitle = new PlotTitle(PlotTitleType.YAxis);

    private readonly global::System.Collections.Generic.Dictionary<string, global::Quire.Controls.Plots.Presenter.IPlotAxisView> _subregionMap = new Dictionary<string, IPlotAxisView>();

    private readonly global::Quire.Controls.Plots.Presenter.IPlotModel _model;

    private readonly global::Quire.Controls.Plots.ViewModel.PlotViewModel _viewModel;

    private readonly global::Quire.Controls.Plots.IPlotStrategy _plotStrategy;

    private readonly global::Quire.Calculation.Core.Support.CalculatableChildHider _childHider;

    private global::Quire.Controls.Plots.PlotLegend _plotLegend;

    private global::Quire.Controls.Plots.PlotItemAdorner _plotItemAdorner;

    private global::Quire.Controls.Plots.PlotItemPlaceholder[] _rangeLegendsPositions;

    private global::Quire.Controls.Plots.PlotItemPlaceholder[] _resultLegendsPositions;

    private global::Quire.Controls.Plots.PlotItemPlaceholder[] _plotTitlePositions;

    private global::Quire.Controls.Plots.PlotItemPlaceholder _sharedResultLegendPosition;

    private global::Quire.Controls.Plots.PlotItemPlaceholder[] _plotLegendPositions;

    protected global::System.Windows.Controls.Grid _plotGrid;

    private global::System.Windows.Controls.ItemsControl _markersControl;

    private global::System.Windows.Controls.ContentControl _graphPlaceholder;

    private global::Quire.Controls.Plots.PlotGraphAxis _rangeAxis;

    private global::Quire.Controls.Plots.PlotGraphAxis _primaryResultAxis;

    private int _rangeLegendPositionIndex;

    private int _resultLegendPositionIndex;

    private int _plotTitlePositionIndex;

    private int _plotLegendPositionIndex;

    private bool _plotSizeChanging;

    private global::System.Windows.Size _referenceSizeForPostUnfixate = Size.Empty;

    private int _numCells;

    private global::System.Nullable<bool> _xEquationSizeChangingDueToPlotSizeChanged;

    private global::System.Windows.Controls.ContentControl _dropTarget;

    private bool _resizeInProgress;

    private bool _expressionVisibilityChangeInProgress;

    private bool _isActivationPending;

    private bool _resizeEventsInitialized;

    private double _expressionHorizontalExtentBeforeChange;

    private double _graphHeightBeforeShowingLegendBelow = double.NaN;

    private static readonly global::System.Type _typeOfThis;


    public static readonly global::System.Windows.DependencyProperty PlotTypeProperty;

    internal bool IsExpressionVisibilityChangeInProgress => _expressionVisibilityChangeInProgress;

    static PlotControl()
        {
            _doubleComparer = DoubleComparer.DefaultDoubleComparer;
            _typeOfThis = typeof(PlotControl);
            PlotTypeProperty = DependencyProperty.Register("PlotType", typeof(PlotType), _typeOfThis, new PropertyMetadata(PlotType.XY));
            HiddenExpressionsVisibility = Visibility.Collapsed;
            IsDropTargetProperty = DependencyProperty.RegisterAttached("IsDropTarget", typeof(bool), typeof(PlotControl));
            ToggleTicks = new RoutedCommand("ToggleTicks", _typeOfThis);
            ToggleNumbered = new RoutedCommand("ToggleNumbered", _typeOfThis);
            ChangeTraceTypeCommand = new RoutedCommand("ChangeTraceType", _typeOfThis);
            ToggleAxisScalingCommand = new RoutedCommand("ToggleAxisScaling", _typeOfThis);
            TogglePlotTitleVisibilityCommand = new RoutedUICommandWithFunctionalityKey("Toggle Plot Title Visibility", "TogglePlotTitleVisibility", _typeOfThis, EnumFunctionalityKey.PlotsCategoryTogglePlotTitle);
            ToggleAxisTitleVisibilityCommand = new RoutedUICommandWithFunctionalityKey("Toggle Axis Title Visibility", "ToggleAxisTitleVisibility", _typeOfThis, EnumFunctionalityKey.PlotsCategoryToggleAxisTitleVisibility);
            AddVerticalMarkerCommand = MarkersViewModel.AddVerticalMarkerCommand;
            AddHorizontalMarkerCommand = MarkersViewModel.AddHorizontalMarkerCommand;
            AddPointMarkerCommand = MarkersViewModel.AddPointMarkerCommand;
            DeleteMarkerCommand = MarkersViewModel.DeleteMarkerCommand;
            IsCalculatingProperty = DependencyProperty.Register("IsCalculating", typeof(bool), _typeOfThis);
            PlotXMinGapPropertyKey = DependencyProperty.RegisterAttachedReadOnly("PlotXMinGap", typeof(double), _typeOfThis, new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
            PlotYMinGapPropertyKey = DependencyProperty.RegisterAttachedReadOnly("PlotYMinGap", typeof(double), _typeOfThis, new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
            PlotXMinGapProperty = PlotXMinGapPropertyKey.DependencyProperty;
            PlotYMinGapProperty = PlotYMinGapPropertyKey.DependencyProperty;
            ShowCalloutsProperty = DependencyProperty.RegisterAttached("ShowCallouts", typeof(bool), typeof(PlotControl), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));
            TraceLineStyleProperty = DependencyProperty.Register("TraceLineStyle", typeof(string), typeof(PlotControl));
            TraceLineWeightProperty = DependencyProperty.Register("TraceLineWeight", typeof(double?), typeof(PlotControl));
            TraceColorProperty = DependencyProperty.Register("TraceColor", typeof(SolidColorBrush), typeof(PlotControl));
            TraceSymbolProperty = DependencyProperty.Register("TraceSymbol", typeof(string), _typeOfThis);
            SelectedTraceTypeProperty = DependencyProperty.Register("SelectedTraceType", typeof(TraceType?), _typeOfThis);
            SelectedTracesProperty = DependencyProperty.Register("SelectedTraces", typeof(List<IPlotTrace>), typeof(PlotControl), new FrameworkPropertyMetadata(new List<IPlotTrace>(), SelectedTracesChanged));
            global::Quire.Controls.Plots.View.PlotControlBase.ShowAxisExpressionsProperty.OverrideMetadata(_typeOfThis, new PropertyMetadata(HandleShowAxisExpressionsChanged));
            PropertyMetadata val = new PropertyMetadata(new string[9] { "100", "250", "500", "750", "1000", "1500", "2000", "2500", "3000" });
            global::Quire.Controls.Plots.View.PlotControlBase.NumberOfPointsValuesCollectionProperty.OverrideMetadata(_typeOfThis, val);
            ResizableElementAttachedProperties.IsResizingProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(IsResizingChanged));
            FrameworkElement.MinWidthProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(HandleMinWidthChanged));
            FrameworkElement.MinHeightProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(HandleMinHeightChanged));
            IsInPrintingProperty = DocumentAttachedProperties.IsInPrintingProperty.AddOwner(_typeOfThis);
            SnapToGridProperty = DocumentAttachedProperties.SnapToGridProperty.AddOwner(_typeOfThis, new FrameworkPropertyMetadata(DocumentAttachedProperties.SnapToGridProperty.DefaultMetadata.DefaultValue, SnapToGridChanged));
            _changedEvent = EquationControl.ContentChangedEvent.AddOwner(_typeOfThis);
            ContentChangedEvent = CommonRoutedEvents.ContentChangedEvent.AddOwner(_typeOfThis);
            AttachedProperties.ContainedInCollapsedWhiteboardProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(HandleContainedInCollapsedWhiteboardChanged));
        }

    private static void HandleContainedInCollapsedWhiteboardChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        if (sender is PlotControl plotControl)
        {
            plotControl.Graph.TracesUnsorted.Each(trace =>
            {
                AttachedProperties.SetContainedInCollapsedWhiteboard(trace, (bool)args.NewValue);
            });
        }
    }

    // Declared after HandleContainedInCollapsedWhiteboardChanged, as in the original: the field's position sets the closure ordinals of the constructors.
    private global::System.Action _attachGraphSizeChangedOnApplyTemplate;

    private static void HandleMinWidthChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
    {
        ((PlotControl)obj).HandleMinWidthChanged();
    }

    private static void HandleMinHeightChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
    {
        ((PlotControl)obj).HandleMinHeightChanged();
    }

    public PlotControl()
            : this(PlotType.XY, new XYPlotStrategy())
        {
        }

    internal PlotControl(PlotType type, IPlotStrategy strategy)
        {
            EventHandler layoutUpdatedEventHandler = null;
            layoutUpdatedEventHandler = delegate
            {
            LayoutUpdated -= layoutUpdatedEventHandler;
            WpfUtils.ExecuteOnLoad(this, PlotControlLoaded);
            };
            SizeChangedEventHandler sizeChangedEventHandler = null;
            sizeChangedEventHandler = delegate
            {
            SizeChanged -= sizeChangedEventHandler;
            LayoutUpdated += layoutUpdatedEventHandler;
            };
            SizeChanged += sizeChangedEventHandler;
            _plotTitleViewModel = _plotTitle?.ViewModel;
            _plotTitleModel = _plotTitleViewModel?.Model;
            PlotType = type;
            _model = new PlotModel(PlotType, new Size(96.0, 96.0), _plotTitleModel, XAxisTitle?.ViewModel.Model, YAxisTitle?.ViewModel.Model);
            _plotStrategy = strategy;
            InitializeAxes();
            InitializePlotLegend();
            ActiveAxis = _primaryResultAxis;
            _subregionMap["x"] = RangeAxis;
            _subregionMap["y"] = PrimaryResultAxis;
            _viewModel = new PlotViewModel(_model, RangeAxis, PrimaryResultAxis);
            DataContext = ViewModel;
            InitializeComponent();
            Focusable = false;
            _rangeEquations.ActiveEquationChanged += HandleActiveEquationChanged;
            _resultEquations.ActiveEquationChanged += HandleActiveEquationChanged;
            Graph = new PlotGraphControl(PlotType)
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                OnTraceRemoved = GraphTraceRemoved,
                OnTraceAdded = GraphTraceAdded
            };
            Binding binding = new Binding
            {
                Path = new PropertyPath("ShowAxisExpressions"),
                Mode = BindingMode.TwoWay
            };
        BindingOperations.SetBinding(this, global::Quire.Controls.Plots.View.PlotControlBase.ShowAxisExpressionsProperty, binding);
            HasOriginPositioning = _model.HasOriginPositioning;
            new PlotPresenter(this, _model);
        Action<global::Quire.Calculation.Core.ICalculatable> fireCalculatableAdded = FireCalculatableContainerCalculatableAdded;
        Action<global::Quire.Calculation.Core.ICalculatable> fireCalculatableRemoved = FireCalculatableContainerCalculatableRemoved;
            if (ViewModel.Markers != null)
            {
                ViewModel.Markers.CalculatableAdded += FireCalculatableAdded;
                ViewModel.Markers.CalculatableRemoved += FireCalculatableRemoved;
            }
        _childHider = new global::Quire.Calculation.Core.Support.CalculatableChildHider(InternalCalculatables, fireCalculatableAdded, fireCalculatableRemoved, null, adoptCalculatableContainerChildren: true);
            AddHandler(RegionBorder.RequestMoveAndResizeEvent, new RegionBorder.RequestMoveAndResizeHandler(OnRequestMoveAndResize));
            AddHandler(CommonRoutedEvents.TraversedFocusEvent, new CustomRoutedEventHandler<FocusNavigationDirection>(OnTraversedFocusEvent), handledEventsToo: true);
            PropertyChanged += OnPropertyChanged;
            _plotStrategy.GetInitialPlaceholderIndices(this, out var xLegendIndex, out var yLegendIndex, out var plotTitleIndex, out var plotLegendIndex);
            XLegendPositionIndex = xLegendIndex;
            YLegendPositionIndex = yLegendIndex;
            PlotTitlePositionIndex = plotTitleIndex;
            PlotLegendPositionIndex = plotLegendIndex;
            _rangeEquations.DragStarted += PlotItemDragStarted;
            _rangeEquations.DragEnded += PlotItemDragEnded;
            _resultEquations.DragStarted += PlotItemDragStarted;
            _resultEquations.DragEnded += PlotItemDragEnded;
            if (_plotTitle != null)
            {
                _plotTitle.DragStarted += PlotItemDragStarted;
                _plotTitle.DragEnded += PlotItemDragEnded;
                if (_plotTitleViewModel != null)
                {
                    _plotTitleViewModel.PropertyChanged += PlotTitlePropertyChanged;
                }
            }
            if (XAxisTitle != null && YAxisTitle != null)
            {
                XAxisTitle.ViewModel.PropertyChanged += PlotTitlePropertyChanged;
                YAxisTitle.ViewModel.PropertyChanged += PlotTitlePropertyChanged;
            }
            if (_plotLegend != null)
            {
                _plotLegend.DragStarted += PlotItemDragStarted;
                _plotLegend.DragEnded += PlotItemDragEnded;
                if (_plotLegend.ViewModel != null)
                {
                    _plotLegend.ViewModel.PropertyChanged += PlotLegendPropertyChanged;
                }
            }
            PreviewDragOver += PlotControlPreviewDragOver;
            Drop += ContentControlDrop;
            _rangeAxis.HasOriginPositioningOwner = this;
            _primaryResultAxis.HasOriginPositioningOwner = this;
            Axes = new PlotGraphAxis[2] { _rangeAxis, _primaryResultAxis };
        }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override IMathFormat DeserializeMathFormat
    {
        get
        {
            return base.DeserializeMathFormat;
        }
        set
        {
            base.DeserializeMathFormat = value;
            _rangeEquations.DeserializeMathFormat = value;
            _resultEquations.DeserializeMathFormat = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override IDictionary<IdLabels, ExtendedFont> DeserializeLabeledIdFormat
    {
        get
        {
            return base.DeserializeLabeledIdFormat;
        }
        set
        {
            base.DeserializeLabeledIdFormat = value;
            _rangeEquations.DeserializeLabeledIdFormat = value;
            _resultEquations.DeserializeLabeledIdFormat = value;
        }
    }

    private void HandleMinHeightChanged()
    {
        if (Height < MinHeight)
        {
            Height = MinHeight;
        }
    }

    private void HandleMinWidthChanged()
    {
        if (Width < MinWidth)
        {
            Width = MinWidth;
        }
    }

    private void GraphTraceRemoved(PlotTrace trace)
    {
        trace.ErrorChanged -= TraceErrorChanged;
        trace.CalculatingStatusChangedEvent -= HandleTraceCalculatingStatusChanged;
        DependencyPropertyChangeManager.RemovePropertyChangedHandler(PlotTrace.XMinGapProperty, trace, XMinGapPropertyChanged);
        DependencyPropertyChangeManager.RemovePropertyChangedHandler(PlotTrace.YMinGapProperty, trace, YMinGapPropertyChanged);
        DependencyPropertyChangeManager.RemovePropertyChangedHandler(PlotTrace.HasEquationErrorProperty, trace, HasEquationErrorPropertyChanged);
        trace.SetAxis(null, null);
        AttachedProperties.ClearContainedInCollapsedWhiteboard(trace);
    }

    private void GraphTraceAdded(PlotTrace newTrace)
    {
        AttachedProperties.SetContainedInCollapsedWhiteboard(newTrace, AttachedProperties.GetContainedInCollapsedWhiteboard(this));
    }

    protected bool IsResizing => ResizableElementAttachedProperties.GetIsResizing(this);

    private static void IsResizingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        if (!(sender is PlotControl plotControl))
        {
            DebugTools.DevAssert(false, null);
        }
        else
        {
            plotControl.Graph.SetIsResizing(plotControl.IsResizing);
        }
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Release IL: Mathcad keeps the expressionsHidden bool on the evaluation stack across InitializeResizeEventsAfterLoading, SelectAllTraces and ForceMc14GraphSize (no local; the value is consumed by brfalse at #29 of the tail). A C# bool local gives a stloc/ldloc pair and the branch target differs by one (Quire 163 vs Mathcad 162 entries). See docs/mirror/work/lane-controls-worker-b.md")]
    private void PlotControlLoaded() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void SelectAllTraces() {
		SelectedTraces = new List<IPlotTrace>(Traces);
	}

    public override Size PlotGraphSize
    {
        get
        {
            return _model.GraphSize;
        }
    }

    private void InitializeResizeEventsAfterLoading()
    {
        if (_graphPlaceholder != null)
        {
            _graphPlaceholder.SizeChanged += GraphSizeChanged;
        }
        else
        {
            DebugTools.DevAssert(false, null);
            _attachGraphSizeChangedOnApplyTemplate = () =>
            {
                _graphPlaceholder.SizeChanged += GraphSizeChanged;
            };
        }
        SizeChanged += PlotControlSizeChanged;
        LayoutUpdated += OnLayoutUpdated;
        _rangeEquations.SizeChanged += XEquationsSizeChanged;
        _resultEquations.SizeChanged += YEquationsSizeChanged;
        if (_plotLegend != null)
        {
            _plotLegend.SizeChanged += PlotLegendSizeChanged;
        }
        _resizeEventsInitialized = true;
        double eps = 1E-05;
        Size plotGraphSize = PlotGraphSize;
        if (plotGraphSize.IsEmpty)
        {
            _model.GraphSize = new Size(Graph.ActualWidth, Graph.ActualHeight);
        }
        else if (!SerializationHelperUtils.IsConvertedFromMathcad14(this))
        {
            plotGraphSize = PlotGraphSize;
            if (plotGraphSize.Width.IsEqualTo(Graph.ActualWidth, eps))
            {
                plotGraphSize = PlotGraphSize;
                if (plotGraphSize.Height.IsEqualTo(Graph.ActualHeight, eps))
                {
                    goto graphSizeMatches; // Release IL re-reads PlotGraphSize into the same local and skips the reset
                }
            }
            _model.GraphSize = new Size(Graph.ActualWidth, Graph.ActualHeight);
        graphSizeMatches:;
        }
        else
        {
            plotGraphSize = PlotGraphSize;
            if (plotGraphSize.Width.IsEqualTo(0.0, eps))
            {
                goto plotSizeIsZero; // Release IL re-reads PlotGraphSize between the two tests
            }
            plotGraphSize = PlotGraphSize;
            if (!plotGraphSize.Height.IsEqualTo(0.0, eps))
            {
                goto plotSizeChecked; // Release IL: a non-zero height skips the assertion
            }
        plotSizeIsZero: // Release IL: the zero-width test jumps into the assertion
            DebugTools.FailAssertionDoNotThrow("plot changes its size during creation");
            _model.GraphSize = new Size(Graph.ActualWidth, Graph.ActualHeight);
        plotSizeChecked:; // end of the zero-size check
        }
        PostInitializeResizeEventsAfterLoading();
    }

    protected virtual void PostInitializeResizeEventsAfterLoading() {
		_rangeAxis.SetLegendWidthWhenLayoutReady();
		_primaryResultAxis.SetLegendWidthWhenLayoutReady();
		_plotLegend?.SetLegendWidthWhenLayoutReady();
		if (_postInitializeResizeEventsCallback != null)
		{
			_postInitializeResizeEventsCallback();
		}
		_postInitializeResizeEventsCallback = null;
	}

    private void OnPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e) {
		if (e.PropertyName == "GridCellSize")
		{
			UpdatePlaceholders();
		}
	}

    protected override void BindCommands() {
		CommandBindings.Add(new CommandBinding(PlotControlBase.addRowCommand, AddRowCommandExecute, TraceCommandCanExecute));
		CommandBindings.Add(new CommandBinding(PlotControlBase.DeleteTraceCommand, DeleteTraceCommandExecute, TraceCommandCanExecute));
		base.BindCommands();
		CommandBindings.Add(new CommandBinding(PlotControlBase.ChangeTraceSymbolCommand, ChangeTraceSymbolCommandExecute, TraceSymbolCommandCanExecute));
		CommandBindings.Add(new CommandBinding(ChangeTraceTypeCommand, ChangeTraceTypeCommandExecute, TraceCommandCanExecuteByType));
		CommandBindings.Add(new CommandBinding(PlotControlBase.ChangeTraceLineCommand, ChangeTraceLineCommandExecute, TraceLineStyleCommandCanExecute));
		CommandBindings.Add(new CommandBinding(PlotControlBase.ChangeTraceWeightCommand, ChangeTraceWeightCommandExecute, TraceLineWeightCommandCanExecute));
		CommandBindings.Add(new CommandBinding(PlotControlBase.ChangeTraceColorCommand, ChangeTraceColorCommandExecute, TraceCommandCanExecute));
		CommandBindings.Add(new CommandBinding(ToggleAxisScalingCommand, ToggleAxisScalingExecuted, ToggleAxisScalingCanExecute));
		CommandBindings.Add(new CommandBinding(ToggleAxisTitleVisibilityCommand, ToggleAxisTitleVisibilityExecuted, ToggleAxisTitleVisibilityCanExecute));
		CommandBindings.Add(new CommandBinding(EquationCommands.NavigateLeft, NavigateToYEquationListEnd, CanNavigateToYEquationList));
		CommandBindings.Add(new CommandBinding(EquationCommands.NavigateRight, NavigateToXEquationList, CanNavigateToXEquationList));
		CommandBindings.Add(new CommandBinding(EquationCommands.NavigateUp, NavigateToYEquationListStart, CanNavigateToYEquationList));
		CommandBindings.Add(new CommandBinding(EquationCommands.NavigateDown, NavigateToXEquationList, CanNavigateToXEquationList));
		CommandBindings.Add(new CommandBinding(PlotControlBase.ChangeNumOfPointsCommand, ChangeNumOfPointsCommandExecute));
		CommandBindings.Add(new CommandBinding(TogglePlotTitleVisibilityCommand, TogglePlotTitleCommandExecute, TogglePlotTitleCommandCanExecute));
		CommandBindings.Add(new CommandBinding(PlotControlBase.TogglePlotLegendVisibilityCommand, TogglePlotLegendVisibilityExecuted, TogglePlotLegendVisibilityCanExecute));
	}

    protected override global::System.Collections.Generic.List<global::Quire.Controls.EquationControl> BuildEquationList() {
		List<EquationControl> list = new List<EquationControl>();
		AddEquationsFromList(_resultEquations, list);
		AddEquationsFromList(_rangeEquations, list);
		return list;
	}

    protected override global::System.Collections.Generic.List<global::Quire.Controls.Text.RichTextTitle> BuildLabelsList()
    {
        List<global::Quire.Controls.Text.RichTextTitle> list = new List<global::Quire.Controls.Text.RichTextTitle>();
        if (_plotTitleViewModel?.ShowTitle == true)
        {
            list.Add(_plotTitle.Title);
        }
        if (XAxisTitle?.ViewModel?.ShowTitle == true)
        {
            list.Add(XAxisTitle.Title);
        }
        if (YAxisTitle?.ViewModel?.ShowTitle == true)
        {
            list.Add(YAxisTitle.Title);
        }
        if (_plotLegend?.ViewModel?.ShowPlotLegend == true)
        {
            list.AddRange(_plotLegend.PlotLegendListEnumerable.Select((IPlotLegendItem item) => item.LegendLabel));
        }
        return list;
    }

    protected override global::System.Collections.Generic.List<global::Quire.Controls.EquationControl> CreateTickMarksAndMarkersList() {
		return _plotStrategy.BuildEditableAxisRelatedElements(this);
	}

    protected override void OnTraversedFocusEvent(object sender, global::Quire.Wpf.CustomRoutedEventArgs<global::System.Windows.Input.FocusNavigationDirection> args) {
		ActivePlotEquation = (((int)args.Parameter == 0) ? _resultEquations[0] : _rangeEquations[_rangeEquations.EquationCount - 1]);
		ActivePlotEquation.DelegateFocus();
		CustomRoutedEventArgs<FocusNavigationDirection> e2 = new CustomRoutedEventArgs<FocusNavigationDirection>(args.RoutedEvent, args.Parameter);
		ActivePlotEquation.RaiseEvent(e2);
	}

    public override PlotType PlotType
    {
        get
        {
            return (PlotType)GetValue(PlotTypeProperty);
        }
        protected set
        {
            SetValue(PlotTypeProperty, value);
        }
    }

    private static void HandleShowAxisExpressionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (!(d is PlotControl plotControl))
        {
            return;
        }
        if (!(bool)e.NewValue)
        {
            if (!plotControl.IsActiveRegion)
            {
                plotControl.SwitchExpressionsVisibility(HiddenExpressionsVisibility);
            }
        }
        else
        {
            plotControl.SwitchExpressionsVisibility(Visibility.Visible);
        }
    }

    private static readonly global::System.Windows.Visibility HiddenExpressionsVisibility;

    private const string XAxisEquationDataObjectsPropertyName = "XAxisEquationDataObjects";

    private const string PrimaryYAxisEquationDataObjectsPropertyName = "PrimaryYAxisEquationDataObjects";

    public static readonly global::System.Windows.DependencyProperty IsInPrintingProperty;

    public static readonly global::System.Windows.DependencyProperty IsDropTargetProperty;

    // Nested types take a member ordinal; this position matches the ordinals of the closures after it.
    [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.PlotControl+NumberOfPointsAction, Ptc.Controls.Plots")]
    public enum NumberOfPointsAction
    {
        Increase = 0,
        Decrease = 1,
        Set = 2,
    }

    private void SwitchExpressionsVisibility(global::System.Windows.Visibility visibility)
    {
        _expressionVisibilityChangeInProgress = _resultEquations.Visibility != visibility || _rangeEquations.Visibility != visibility;
        if (_expressionVisibilityChangeInProgress)
        {
            _expressionHorizontalExtentBeforeChange = GetExpressionHorizontalExtent();
        }
        _resultEquations.Visibility = visibility;
        _rangeEquations.Visibility = visibility;
        if (_rangeLegendsPositions != null && _resultLegendsPositions != null)
        {
            _rangeLegendsPositions[_rangeLegendPositionIndex].Visibility = visibility;
            _resultLegendsPositions[_resultLegendPositionIndex].Visibility = visibility;
            WpfUtils.ExecuteOnLoad(this, () =>
            {
                _plotStrategy.SetMinWidthHeight(this);
            });
        }
        ShowHidePseudoErrorFrame(visibility);
    }

    private void ShowHidePseudoErrorFrame(global::System.Windows.Visibility equationVisibility)
    {
        if (equationVisibility == HiddenExpressionsVisibility)
        {
            if (ErrorCount() != 0)
            {
                return;
            }
            bool flag = false;
            IPlotTrace[] traces = Traces;
            for (int num = 0; num < traces.Length; num++)
            {
                flag = traces[num].HasEquationError;
                if (flag)
                {
                    break;
                }
            }
            if (!flag)
            {
                return;
            }
            if (PlotErrorFrame == null)
            {
                PlotErrorFrame = CreateErrorFrame(this);
            }
        }
        else
        {
            if (ErrorCount() != 0 || PlotErrorFrame == null)
            {
                return;
            }
            PlotErrorFrame.Remove();
            PlotErrorFrame = null;
        }
    }

    private void CanNavigateToYEquationList(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = ((object)_rangeEquations).Equals((object)WpfUtils.GetFocusedAncestorOfTypeElement<EquationList>(this));
    }

    private void CanNavigateToXEquationList(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = ((object)_resultEquations).Equals((object)WpfUtils.GetFocusedAncestorOfTypeElement<EquationList>(this));
    }

    private void NavigateToYEquationListStart(object sender, ExecutedRoutedEventArgs e)
    {
        _resultEquations.MoveToEquationStart(_resultEquations.EquationCount - 1);
    }

    private void NavigateToYEquationListEnd(object sender, ExecutedRoutedEventArgs e)
    {
        _resultEquations.MoveToEquationEnd(_resultEquations.EquationCount - 1);
    }

    private void NavigateToXEquationList(object sender, ExecutedRoutedEventArgs e)
    {
        _rangeEquations.MoveToEquationStart(0);
    }

    private void XEquationsSizeChanged(object sender, SizeChangedEventArgs e)
    {
        EquationListOrPlotLegendSizeChanged();
    }

    private void YEquationsSizeChanged(object sender, SizeChangedEventArgs e)
    {
        EquationListOrPlotLegendSizeChanged();
    }

    private void PlotLegendSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (!(sender is PlotLegend))
        {
            return;
        }
        EquationListOrPlotLegendSizeChanged();
    }

    private void EquationListOrPlotLegendSizeChanged()
    {
        MakeSureXEquationsNotOutsidePlot(changePlotSize: true);
        MakeSurePlotLegendNotOutsidePlot(changePlotSize: true);
        if (_resultLegendsPositions != null && (_resultLegendPositionIndex == 0 || _resultLegendPositionIndex == 1))
        {
            MakeSureYEquationsNotOutsidePlot(_resultLegendsPositions[_resultLegendPositionIndex], _resultEquations);
        }
    }

    private void PreserveGraphHeightAfterShowingBelowLegend()
    {
        if (double.IsNaN(_graphHeightBeforeShowingLegendBelow))
        {
            return;
        }
        if (Graph == null || _plotLegend == null || PlotLegendPositionIndex != 0)
        {
            _graphHeightBeforeShowingLegendBelow = double.NaN;
            return;
        }
        if (_doubleComparer.Compare(_plotLegend.MinHeight, 0.0) <= 0 || _doubleComparer.Compare(_plotLegend.MaxItemWidth, 0.0) <= 0)
        {
            return;
        }
        if (_doubleComparer.Compare(Graph.ActualHeight, 0.0) <= 0)
        {
            return;
        }
        double num = _graphHeightBeforeShowingLegendBelow - Graph.ActualHeight;
        Height += num;
        _graphHeightBeforeShowingLegendBelow = double.NaN;
    }

    private void MakeSurePlotLegendNotOutsidePlot(bool changePlotSize)
    {
        if (_plotLegend == null || PlotLegendPositions == null || !PlotLegend.ViewModel.ShowPlotLegend)
        {
            return;
        }
        if (_plotGrid == null)
        {
            return;
        }
        if (!IsLoaded)
        {
            return;
        }
        PlotItemPlaceholder plotItemPlaceholder = PlotLegendPositions[_plotLegendPositionIndex];
        int column = Grid.GetColumn(plotItemPlaceholder);
        int columnSpan = Math.Max(Grid.GetColumnSpan(plotItemPlaceholder), 1);
        double columnsWidth = 0.0;
        for (int i = 0; i < columnSpan; i++)
        {
            columnsWidth += _plotGrid.ColumnDefinitions[column + i].ActualWidth;
        }
        int row = Grid.GetRow(plotItemPlaceholder);
        int rowSpan = Math.Max(Grid.GetRowSpan(plotItemPlaceholder), 1);
        double rowsHeight = 0.0;
        for (int j = 0; j < rowSpan; j++)
        {
            rowsHeight += _plotGrid.RowDefinitions[row + j].ActualHeight;
        }
        double legendWidth = _plotLegend.ActualWidth + _plotLegend.Margin.Left + _plotLegend.Margin.Right + plotItemPlaceholder.Padding.Left + plotItemPlaceholder.Padding.Right;
        double legendHeight = _plotLegend.ActualHeight + _plotLegend.Margin.Top + _plotLegend.Margin.Bottom + plotItemPlaceholder.Padding.Top + plotItemPlaceholder.Padding.Bottom;
        double widthOverflow = legendWidth - columnsWidth;
        double heightOverflow = legendHeight - rowsHeight;
        if (_doubleComparer.Compare(widthOverflow, 0.0) <= 0 && _doubleComparer.Compare(heightOverflow, 0.0) <= 0)
        {
            return;
        }
        if (changePlotSize)
        {
            if (_doubleComparer.Compare(widthOverflow, 0.0) > 0)
            {
                Width += widthOverflow;
            }
            if (_doubleComparer.Compare(heightOverflow, 0.0) > 0)
            {
                Height += heightOverflow;
            }
        }
        else
        {
            // Mathcad returns inline when the width does not overflow; an else-if would branch to the shared return.
            if (_doubleComparer.Compare(widthOverflow, 0.0) <= 0)
            {
                return;
            }
            double newWidth = _plotLegend.Width - widthOverflow;
            _plotLegend.Width = Math.Max(newWidth, _plotLegend.MinWidth);
        }
    }

    private void MakeSureXEquationsNotOutsidePlot(bool changePlotSize)
    {
        // One early return per condition: a combined || guard branches differently from Mathcad.
        if (_expressionVisibilityChangeInProgress)
        {
            return;
        }
        if (_rangeLegendPositionIndex != 0 && _rangeLegendPositionIndex != 1)
        {
            return;
        }
        if (_plotGrid == null)
        {
            return;
        }
        if (!IsLoaded)
        {
            return;
        }
        PlotItemPlaceholder plotItemPlaceholder = XLegendsPositions[_rangeLegendPositionIndex];
        int column = Grid.GetColumn(plotItemPlaceholder);
        int columnSpan = Grid.GetColumnSpan(plotItemPlaceholder);
        double columnsWidth = 0.0;
        for (int i = 0; i < columnSpan; i++)
        {
            columnsWidth += _plotGrid.ColumnDefinitions[column + i].ActualWidth;
        }
        double overflowWidth = _rangeEquations.ActualWidth - columnsWidth + _rangeEquations.Margin.Left + _rangeEquations.Margin.Right + plotItemPlaceholder.Padding.Left + plotItemPlaceholder.Padding.Right;
        DebugTools.DevAssert(plotItemPlaceholder.Margin.Left == plotItemPlaceholder.Margin.Right && plotItemPlaceholder.Margin.Left == 0.0, null);
        if (_doubleComparer.Compare(overflowWidth, 0.0) <= 0)
        {
            return;
        }
        if (changePlotSize)
        {
            _xEquationSizeChangingDueToPlotSizeChanged = false;
            Width += overflowWidth;
            return;
        }
        else
        {
            // Mathcad allocates the two equation list locals after the loop index, which needs this nested block.
            EquationList rightMostEquationList = RightMostEquationList;
            EquationList leftMostEquationList = LeftMostEquationList;
            if (_doubleComparer.Compare(rightMostEquationList.ActualWidth, rightMostEquationList.MinWidth) > 0)
            {
                if (rightMostEquationList == _rangeEquations)
                {
                    _xEquationSizeChangingDueToPlotSizeChanged = true;
                }
                if (overflowWidth < rightMostEquationList.Width)
                {
                    rightMostEquationList.Width -= overflowWidth;
                }
                else
                {
                    rightMostEquationList.Width = rightMostEquationList.MinWidth;
                }
            }
            else if (_doubleComparer.Compare(leftMostEquationList.ActualWidth, leftMostEquationList.MinWidth) > 0)
            {
                if (leftMostEquationList == _rangeEquations)
                {
                    _xEquationSizeChangingDueToPlotSizeChanged = true;
                }
                if (overflowWidth < leftMostEquationList.Width)
                {
                    leftMostEquationList.Width -= overflowWidth;
                }
                else
                {
                    leftMostEquationList.Width = leftMostEquationList.MinWidth;
        
        }
    }
        }
    }

    private EquationList RightMostEquationList
    {
        get
        {
            switch (_resultLegendPositionIndex)
            {
            case 0:
                return _rangeEquations;
            case 1:
                return _resultEquations;
            case 2:
            case 4:
                switch (_rangeLegendPositionIndex)
                {
                case 0:
                case 1:
                case 2:
                case 3:
                    return _rangeEquations;
                case 4:
                case 5:
                    return _resultEquations;
                }
                break;
            case 3:
            case 5:
                switch (_rangeLegendPositionIndex)
                {
                case 2:
                case 3:
                    return _rangeEquations;
                case 0:
                case 1:
                case 4:
                case 5:
                    return _resultEquations;
                }
                break;
            }
            throw new Exception("not valid y legend position");
        }
    }

    private EquationList LeftMostEquationList
    {
        get
        {
            if (RightMostEquationList == _rangeEquations)
            {
                return _resultEquations;
            }
            return _rangeEquations;
        }
    }

    private void MakeSureYEquationsNotOutsidePlot(PlotItemPlaceholder equationPlaceholder, EquationList equations)
    {
        if (_plotGrid == null)
        {
            return;
        }
        if (!IsLoaded)
        {
            return;
        }
        int row = Grid.GetRow(equationPlaceholder);
        int rowSpan = Grid.GetRowSpan(equationPlaceholder);
        double rowsHeight = 0.0;
        for (int i = 0; i < rowSpan; i++)
        {
            rowsHeight += _plotGrid.RowDefinitions[row + i].ActualHeight;
        }
        double overflowHeight = equations.ActualHeight - rowsHeight + equations.Margin.Top + equations.Margin.Bottom + equationPlaceholder.Padding.Top + equationPlaceholder.Padding.Bottom;
        DebugTools.DevAssert(equationPlaceholder.Margin.Top == equationPlaceholder.Margin.Bottom && equationPlaceholder.Margin.Top == 0.0, null);
        if (_doubleComparer.Compare(overflowHeight, 0.0) <= 0)
        {
            return;
        }
        if (equations.ActualHeight > overflowHeight)
        {
            Height += overflowHeight;
        }
    }

	private void GraphSizeChanged(object sender, global::System.Windows.SizeChangedEventArgs e)
	{
		if (e.PreviousSize.Height.IsEqualTo(0.0) && e.PreviousSize.Width.IsEqualTo(0.0))
		{
			return;
		}
		double heightChange = e.NewSize.Height - e.PreviousSize.Height;
		double widthChange = e.NewSize.Width - e.PreviousSize.Width;
		if (_plotSizeChanging)
		{
			_plotSizeChanging = false;
			_resizeInProgress = false;
			CorrectHeightIfXEquationSizeIsChanged(heightChange);
			KeepGraphMinSize();
		}
		else if (Math.Abs(widthChange).IsGreaterThan(0.0, 1E-05) || Math.Abs(heightChange).IsGreaterThan(0.0, 1E-05))
		{
			double targetWidth = Width - widthChange;
			double targetHeight = Height - heightChange;
			if (PlotType == PlotType.Polar && (_plotTitle?.ViewModel.ShowTitle == true || _plotLegend?.ViewModel.ShowPlotLegend == true))
			{
				targetWidth = Width;
			}
			if (_expressionVisibilityChangeInProgress)
			{
				_expressionVisibilityChangeInProgress = false;
				if (e.NewSize.Width.IsEqualTo(0.0))
				{
					double extentChange = GetExpressionHorizontalExtent() - _expressionHorizontalExtentBeforeChange;
					if (extentChange > Math.Abs(widthChange) + 1E-05)
					{
						targetWidth = Width + extentChange;
					}
				}
			}
			_resizeInProgress = true;
			_plotSizeChanging = true;
			if (targetWidth < 0.0 || targetHeight < 0.0)
			{
				DebugTools.FailAssertion(null, Array.Empty<object>());
			}
			else
			{
				Width = targetWidth;
				Height = targetHeight;
			}
		}
		_model.GraphSize = new Size(Graph.ActualWidth, Graph.ActualHeight);
	}

	private void OnLayoutUpdated(object sender, global::System.EventArgs e)
	{
		if (_plotSizeChanging)
		{
			_plotSizeChanging = false;
			DebugTools.DevAssert(!_xEquationSizeChangingDueToPlotSizeChanged.HasValue, null);
			KeepGraphMinSize();
		}
		if (!_referenceSizeForPostUnfixate.IsEmpty)
		{
			double widthChange = Width - _referenceSizeForPostUnfixate.Width;
			double heightChange = Height - _referenceSizeForPostUnfixate.Height;
			if (Math.Abs(widthChange).IsGreaterThan(_numCells * GridCellSize.Width, 1E-05) || Math.Abs(heightChange).IsGreaterThan(_numCells * GridCellSize.Height, 1E-05))
			{
				double targetWidth = Width - widthChange;
				double targetHeight = Height - heightChange;
				if (targetWidth < 0.0 || targetHeight < 0.0)
				{
					DebugTools.FailAssertion(null, Array.Empty<object>());
				}
				else
				{
					Width = targetWidth;
					Height = targetHeight;
				}
			}
			_referenceSizeForPostUnfixate = Size.Empty;
			_numCells = 0;
		}
	}

    private void CorrectHeightIfXEquationSizeIsChanged(double verticalChange) {
		if (_xEquationSizeChangingDueToPlotSizeChanged.HasValue)
		{
			if (_doubleComparer.Compare(verticalChange, 0.0) < 0 && _xEquationSizeChangingDueToPlotSizeChanged.Value)
			{
				Height -= verticalChange;
			}
			if (_doubleComparer.Compare(verticalChange, 0.0) > 0 && !_xEquationSizeChangingDueToPlotSizeChanged.Value && DebugTools.DevAssert(Height - verticalChange > 0.0, "Trying to set negative value in Height property.").Passed)
			{
				Height -= verticalChange;
			}
			_xEquationSizeChangingDueToPlotSizeChanged = null;
		}
	}

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("The decompiled goto form still emits callvirt for PlotTitle.ViewModel.ShowTitle where Mathcad emits call, with 88 versus 94 entries. The title/legend test also branches where Mathcad materializes the polar condition.")]
    private void KeepGraphMinSize() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private double GetExpressionHorizontalExtent()
    {
        double num = 0.0;
        PlotItemPlaceholder plotItemPlaceholder = null;
        if (_resultLegendsPositions != null && _resultLegendPositionIndex < _resultLegendsPositions.Length)
        {
            plotItemPlaceholder = _resultLegendsPositions[_resultLegendPositionIndex];
            num += plotItemPlaceholder?.ActualWidth ?? 0.0;
        }
        return num;
    }

    private void PlotControlSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_resizeInProgress)
        {
            return;
        }
        if (!_expressionVisibilityChangeInProgress)
        {
            _plotSizeChanging = true;
        }
        MakeSureXEquationsNotOutsidePlot(changePlotSize: false);
        MakeSurePlotLegendNotOutsidePlot(changePlotSize: false);
        PreserveGraphHeightAfterShowingBelowLegend();
    }

    public bool IsInPrinting => (bool)GetValue(IsInPrintingProperty);

    public static readonly global::System.Windows.Input.RoutedCommand ToggleTicks;

    private void PlaceholderSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (!IsLoaded && IsInPrinting)
        {
            return;
        }
        WpfUtils.ExecuteOnLoad(this, () =>
        {
            PlotItemPlaceholder plotItemPlaceholder = (PlotItemPlaceholder)sender;
            Thickness padding = plotItemPlaceholder.Padding;
            plotItemPlaceholder.AdjustPadding();
            _plotStrategy.SetMinWidthHeight(this);
            DebugTools.DevAssert(SnapToGrid == plotItemPlaceholder.SnapToGrid, null);
            DebugTools.DevAssert(_doubleComparer.Compare(padding.Left, plotItemPlaceholder.Padding.Left) == 0 && _doubleComparer.Compare(padding.Right, plotItemPlaceholder.Padding.Right) == 0 && _doubleComparer.Compare(padding.Top, plotItemPlaceholder.Padding.Top) == 0 && _doubleComparer.Compare(padding.Bottom, plotItemPlaceholder.Padding.Bottom) == 0, null);
        }, HasWorksheetProperties);
    }

    private void InitializeAxes() {
		_plotStrategy.InitializeAxes(XAxisTitle, YAxisTitle, _plotTitle, _rangeEquations, _resultEquations, out _rangeAxis, out _primaryResultAxis);
	}

    private void InitializePlotLegend() {
		_plotLegend = new PlotLegend(PlotType, new PlotLegendViewModel(_model.PlotLegendModel));
		_plotLegend.Header = _plotLegend.Resources["PlotLegend.Header"] as string;
	}

    private void PlotItemDragEnded(global::Quire.Controls.Plots.PlotItem plotItem) {
		PlotItemPlaceholder[] array;
		int num;
		if (plotItem == _rangeEquations)
		{
			array = XLegendsPositions;
			num = XLegendPositionIndex;
		}
		else if (plotItem == _resultEquations)
		{
			array = YLegendsPositions;
			num = YLegendPositionIndex;
		}
		else if (plotItem == _plotLegend)
		{
			array = PlotLegendPositions;
			num = PlotLegendPositionIndex;
		}
		else
		{
			array = PlotTitlePositions;
			num = PlotTitlePositionIndex;
		}
		for (int positionIndex = 0; positionIndex < array.Length; positionIndex++)
		{
			if (num != positionIndex)
			{
				((DependencyObject)array[positionIndex]).ClearValue(UIElement.VisibilityProperty);
			}
		}
		RemovePlotItemAdorner();
		UpdateStaticXPlaceholdersVisibility();
	}

    private void PlotItemDragStarted(global::Quire.Controls.Plots.PlotItem plotItem) {
		PlotItemPlaceholder[] array;
		int num;
		if (plotItem == _rangeEquations)
		{
			array = XLegendsPositions;
			num = XLegendPositionIndex;
			CreatePlotItemAdorner(_rangeEquations);
		}
		else if (plotItem == _resultEquations)
		{
			array = YLegendsPositions;
			num = YLegendPositionIndex;
			CreatePlotItemAdorner(_resultEquations);
		}
		else if (plotItem == _plotLegend)
		{
			array = PlotLegendPositions;
			num = PlotLegendPositionIndex;
			CreatePlotItemAdorner(_plotLegend);
		}
		else
		{
			array = PlotTitlePositions;
			num = PlotTitlePositionIndex;
			if (_plotTitle != null)
			{
				CreatePlotItemAdorner(_plotTitle);
			}
		}
		for (int positionIndex = 0; positionIndex < array.Length; positionIndex++)
		{
			if (num != positionIndex)
			{
				array[positionIndex].Visibility = Visibility.Visible;
			}
		}
	}

    private void PlotTitlePropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "ShowTitle")
        {
            PlotTitleViewModel plotTitleViewModel = sender as PlotTitleViewModel;
            if (plotTitleViewModel == null)
            {
                return;
            }
            PlotTitleType titleType = plotTitleViewModel.TitleType;
            switch (titleType)
            {
                case PlotTitleType.Plot:
                    UpdatePlotTitlePlaceholderVisibility();
                    break;
                case PlotTitleType.XAxis:
                case PlotTitleType.YAxis:
                    UpdateAxisTitlePlaceholderVisibility(plotTitleViewModel);
                    break;
                default:
                    DebugTools.FailAssertionDoNotThrow("Plot Title Type is not recognized after ShowTitle has been changed");
                    break;
            }
        }
    }

    private void PlotLegendPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (!(sender is PlotLegendViewModel))
        {
            return;
        }
        if (e.PropertyName == "ShowPlotLegend")
        {
            UpdatePlotLegendPlaceholderVisibility();
        }
    }

    internal void UpdateStaticXPlaceholdersVisibility()
    {
        if (_rangeLegendsPositions == null || _plotTitlePositions == null || _plotTitle == null)
        {
            return;
        }
        bool showTitle = _plotTitleViewModel.ShowTitle;
        int[] placeholderIndexes = new int[2] { 0, 1 };
        LegendPositions.PlotTitlePosition position = _plotTitleModel.Position;
        if (!showTitle)
        {
            foreach (int index in placeholderIndexes)
            {
                _rangeLegendsPositions[index].ClearValue(UIElement.VisibilityProperty);
            }
            return;
        }
        // Mathcad copies the position into a temporary before the switch; a plain switch on the local does not.
        switch (position switch { var value => value })
        {
            case LegendPositions.PlotTitlePosition.PlotBoundaryTop:
                if (_rangeLegendPositionIndex != 1)
                {
                    _rangeLegendsPositions[1].Visibility = Visibility.Collapsed;
                    _rangeLegendsPositions[0].ClearValue(UIElement.VisibilityProperty);
                    return;
                }
                break;
            case LegendPositions.PlotTitlePosition.PlotBoundaryBottom:
                if (_rangeLegendPositionIndex != 0)
                {
                    _rangeLegendsPositions[0].Visibility = Visibility.Collapsed;
                    _rangeLegendsPositions[1].ClearValue(UIElement.VisibilityProperty);
                    return;
                }
                break;
        }
        foreach (int index in placeholderIndexes)
        {
            _rangeLegendsPositions[index].ClearValue(UIElement.VisibilityProperty);
        }
    }

    private void UpdatePlotTitlePlaceholderVisibility()
    {
        if (!(_plotTitle != null && PlotTitlePositions != null))
        {
            return;
        }
        PlotTitlePositions[_plotTitlePositionIndex].Visibility = _plotTitleViewModel.ShowTitle ? Visibility.Visible : Visibility.Collapsed;
        UpdateStaticXPlaceholdersVisibility();
        WpfUtils.ExecuteOnLoad(this, () =>
        {
            _plotStrategy.SetMinWidthHeight(this);
        }, HasWorksheetProperties);
    }

    private void UpdatePlotLegendPlaceholderVisibility()
    {
        if (!(PlotLegend != null && PlotLegendPositions != null))
        {
            // Mathcad branches on the second null test with brtrue and returns on the fall-through.
            return;
        }
        PlotLegendPositions[_plotLegendPositionIndex].Visibility = PlotLegend.ViewModel.ShowPlotLegend ? Visibility.Visible : Visibility.Collapsed;
    }

    internal void UpdateStaticYPlaceholderVisibility()
    {
        if (!(_resultLegendsPositions != null && YAxisTitlePlaceholder != null && YAxisTitle != null))
        {
            return;
        }
        if (!YAxisTitle.ViewModel.ShowTitle)
        {
            ((DependencyObject)_resultLegendsPositions[0]).ClearValue(UIElement.VisibilityProperty);
        }
        else if (_resultLegendPositionIndex != 0)
        {
            _resultLegendsPositions[0].Visibility = Visibility.Collapsed;
        }
    }

    public void UpdateAxisTitlePlaceholderVisibility(global::Quire.Controls.Plots.ViewModel.PlotTitleViewModel axisTitleViewModel)
    {
        if (!(axisTitleViewModel != null && XAxisTitlePlaceholder != null && YAxisTitlePlaceholder != null))
        {
            return;
        }
        ((axisTitleViewModel.TitleType == PlotTitleType.XAxis) ? XAxisTitlePlaceholder : YAxisTitlePlaceholder).Visibility = axisTitleViewModel.ShowTitle ? Visibility.Visible : Visibility.Collapsed;
        if (axisTitleViewModel.TitleType == PlotTitleType.YAxis)
        {
            UpdateStaticYPlaceholderVisibility();
        }
    }

    private void CreatePlotItemAdorner(global::Quire.Controls.Plots.PlotItem plotItem) {
		RemovePlotItemAdorner();
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(this);
		UIElement visualBrushRectangle = plotItem.VisualBrushRectangle;
		_plotItemAdorner = new PlotItemAdorner(visualBrushRectangle, this);
		adornerLayer.Add(_plotItemAdorner);
	}

    private void RemovePlotItemAdorner()
    {
        if (_plotItemAdorner != null)
        {
            AdornerLayer.GetAdornerLayer(this).Remove(_plotItemAdorner);
            _plotItemAdorner = null;
        }
    }

    private global::System.Windows.Controls.ContentControl DropTarget
    {
        get => _dropTarget;
        set
        {
            if (_dropTarget != null)
            {
                ((global::System.Windows.DependencyObject)_dropTarget).ClearValue(IsDropTargetProperty);
            }
            _dropTarget = value;
            if (_dropTarget != null)
            {
                SetIsDropTarget(_dropTarget, value: true);
            }
        }
    }

    public static void SetIsDropTarget(UIElement element, bool value)
    {
        ((DependencyObject)element).SetValue(IsDropTargetProperty, value);
    }

    public static bool GetIsDropTarget(UIElement element)
    {
        return (bool)((DependencyObject)element).GetValue(IsDropTargetProperty);
    }

    private void PlotControlPreviewDragOver(object sender, global::System.Windows.DragEventArgs e) {
		if (_plotItemAdorner != null)
		{
			Point position = e.GetPosition(this);
			_plotItemAdorner.Left = position.X;
			_plotItemAdorner.Top = position.Y;
			PlotItem plotItem = e.Data.GetData(typeof(PlotItem).Name, autoConvert: true) as PlotItem;
			DropTarget = GetClosestPlaceholder(position, plotItem);
			e.Handled = true;
		}
	}

    private global::System.Windows.Controls.ContentControl GetClosestPlaceholder(global::System.Windows.Point position, global::Quire.Controls.Plots.PlotItem plotItem) {
		bool flag = false;
		ContentControl[] array;
		int num;
		ContentControl[] xLegendsPositions;
		if (plotItem == _rangeEquations)
		{
			xLegendsPositions = XLegendsPositions;
			array = xLegendsPositions;
			num = XLegendPositionIndex;
		}
		else if (plotItem == _resultEquations)
		{
			xLegendsPositions = YLegendsPositions;
			array = xLegendsPositions;
			num = YLegendPositionIndex;
		}
		else if (plotItem == _plotLegend)
		{
			xLegendsPositions = PlotLegendPositions;
			array = xLegendsPositions;
			num = PlotLegendPositionIndex;
		}
		else
		{
			xLegendsPositions = PlotTitlePositions;
			array = xLegendsPositions;
			num = PlotTitlePositionIndex;
		}
		ContentControl contentControl = null;
		Vector val = default;
		xLegendsPositions = array;
		foreach (ContentControl contentControl2 in xLegendsPositions)
		{
			if (!flag || contentControl2 != _sharedResultLegendPosition)
			{
				Rect placeholderBounds = contentControl2.TransformToAncestor(this).TransformBounds(new Rect(0.0, 0.0, contentControl2.ActualWidth, contentControl2.ActualHeight));
				Vector centerOffset = placeholderBounds.TopLeft + (placeholderBounds.BottomRight - placeholderBounds.TopLeft) / 2.0 - position;
				if (contentControl == null || centerOffset.Length < val.Length)
				{
					contentControl = contentControl2;
					val = centerOffset;
				}
			}
		}
		if (contentControl == array[num])
		{
			return null;
		}
		return contentControl;
	}

    private const string PlotTitleDataObjectPropertyName = "PlotTitleDataObject";

    protected override void Commit()
    {
        InternalCalculatables.Each((ICalculatable calc) =>
        {
            calc.Commit();
        });
        CommitAllEquationListWithoutEvent(_resultEquations);
        CommitAllEquationListWithoutEvent(_rangeEquations);
    }

    private static void CommitAllEquationListWithoutEvent(EquationList equationList)
    {
        for (int i = 0; i < equationList.EquationCount; i++)
        {
            equationList[i].Commit(fireEvent: false);
        }
    }

    private void OnRequestMoveAndResize(object sender, global::Quire.Controls.Core.ResizeEventMouseArgs args)
    {
        DragMode dragMode = args.DragMode;
        UIElement sourceElement = args.SourceElement;
        Point startPosition = sourceElement.TranslatePoint(args.StartPoint, this);
        if (sourceElement == this)
        {
            return;
        }
        PlotDragger resizer = new PlotDragger(this, startPosition, dragMode, sourceElement, args.Automation);
        if (args.Automation)
        {
            args.Resizer = resizer;
        }
        args.Handled = true;
    }

    private static bool TraceCanIncrease(IPlotTrace trace)
    {
        if (trace.IsNumOfPointsMutable)
        {
            return trace.NumberOfPoints < 3000;
        }
        return false;
    }

    private static bool TraceCanDecrease(IPlotTrace trace)
    {
        if (trace.IsNumOfPointsMutable)
        {
            return trace.NumberOfPoints > 100;
        }
        return false;
    }

    private bool AnySelectedTrace(Func<IPlotTrace, bool> predicate)
    {
        if (SelectedTraces != null)
        {
            return SelectedTraces.Any(predicate);
        }
        return false;
    }

    private void TogglePlotTitleCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = _plotTitle != null;
    }

    private const string TracesPropertyName = "Traces";

    public static readonly global::System.Windows.Input.RoutedCommand ToggleNumbered;

    public static readonly global::System.Windows.Input.RoutedCommand ChangeTraceTypeCommand;

    public static readonly global::System.Windows.Input.RoutedCommand ToggleAxisScalingCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand TogglePlotTitleVisibilityCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand ToggleAxisTitleVisibilityCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand AddVerticalMarkerCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand AddHorizontalMarkerCommand;

    public static readonly global::System.Windows.Input.RoutedCommand AddPointMarkerCommand;

    public static readonly global::System.Windows.Input.RoutedUICommand DeleteMarkerCommand;

    private void TogglePlotTitleCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        if (_plotTitle == null || Model?.PlotTitleModel == null)
        {
            return;
        }
        new TogglePlotTitleCommand(this).Execute();
        if (_plotTitleViewModel.ShowTitle)
        {
            WpfUtils.ExecuteOnLoad(_plotTitle.Title, () =>
            {
                _plotTitle.Title.Focus();
            });
            WpfUtils.ExecuteOnLoad(_plotTitle.Title, () =>
            {
                _plotTitle.Title.SelectAll();
            });
        }
        else
        {
            DelegateFocus();
        }
        RaiseEvent(new RoutedEventArgs(ContentChangedEvent));
    }

    private void AddRowCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        EquationCommands.InsertRow.Execute(null, ActivePlotEquation);
    }

    private void DeleteTraceCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        EquationList equationList = ActivePlotEquation == _rangeEquations.SelectedItem.Equation ? _rangeEquations : _resultEquations;
        equationList.RequestRemoveItem(equationList.SelectedItem, Direction.Right);
    }

    private void ChangeTraceTypeCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        if (AssertionE.Failed == (AssertionE)DebugTools.DevAssert(e.Parameter is TraceType, null))
        {
            return;
        }
        TraceType traceType = (TraceType)e.Parameter;
        SetTraceType(traceType);
    }

    private void ChangeTraceSymbolCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        if (AssertionE.Failed == (AssertionE)DebugTools.DevAssert(e.Parameter is TraceSymbol, null))
        {
            return;
        }
        TraceSymbol traceSymbol = (TraceSymbol)e.Parameter;
        SetTraceSymbol(traceSymbol);
    }

    private void ChangeTraceLineCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        if (AssertionE.Failed == (AssertionE)DebugTools.DevAssert(e.Parameter is LineStyle, null))
        {
            return;
        }
        LineStyle lineStyle = (LineStyle)e.Parameter;
        SetTraceLineStyle(lineStyle);
    }

    private void ChangeTraceWeightCommandExecute(object sender, ExecutedRoutedEventArgs e)
    {
        if ((AssertionE)DebugTools.DevAssert(e.Parameter is double, null) == AssertionE.Passed)
        {
            SetSelectedTracesLineWeight((double)e.Parameter);
        }
    }

    protected static void TraceCommandCanExecute(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) {
		if (sender is PlotControl plotControl)
		{
			args.CanExecute = plotControl.TraceCommandGenCheck();
		}
	}

    private bool AnySelectedTraceIsForcedToDensityPoints()
    {
        return SelectedTraces.Any(trace => trace.ForcedToDensityVisualization);
    }

    private bool AnySelectedTraceIsRestrictedToDensityPointsOrSolidLine()
    {
        return SelectedTraces.Any(trace => trace.RestrictedToDensityPointsOrSolidLine);
    }

    private bool AllSelectedTracesSupportDensityPoints()
    {
        return SelectedTraces.All(trace => trace.AreDensityPointsSupported);
    }

    private bool IsDensityUsedForAnySelectedTrace()
    {
        return SelectedTraces.Any(trace => trace.ViewModel.IsUsingDensityVisualization);
    }

    protected static void TraceLineWeightCommandCanExecute(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) {
		if (sender is PlotControl plotControl)
		{
			args.CanExecute = plotControl.TraceCommandGenCheck() && !plotControl.IsDensityUsedForAnySelectedTrace();
		}
	}

    private static void TraceSymbolLineCommandCanExecute(object sender, CanExecuteRoutedEventArgs args, Func<object, bool> isTypeAlwaysAllowed)
    {
        if (sender is PlotControl plotControl)
        {
            args.CanExecute = plotControl.TraceCommandGenCheck() && !plotControl.AnySelectedTraceIsForcedToDensityPoints();
            if (args.CanExecute)
            {
                if (args.Parameter == null)
                {
                    args.CanExecute = plotControl.AllSelectedTracesSupportDensityPoints() || !plotControl.AnySelectedTraceIsRestrictedToDensityPointsOrSolidLine();
                }
                else
                {
                    args.CanExecute = isTypeAlwaysAllowed(args.Parameter) || !plotControl.AnySelectedTraceIsRestrictedToDensityPointsOrSolidLine();
                }
            }
        }
    }

    protected static void TraceSymbolCommandCanExecute(object sender, CanExecuteRoutedEventArgs args)
    {
        Func<object, bool> isTypeAlwaysAllowed = (object parameter) => parameter is global::Quire.Controls.Plots.Presenter.TraceSymbol traceSymbol && (traceSymbol == global::Quire.Controls.Plots.Presenter.TraceSymbol.none || traceSymbol == global::Quire.Controls.Plots.Presenter.TraceSymbol.point);
        TraceSymbolLineCommandCanExecute(sender, args, isTypeAlwaysAllowed);
    }

    protected static void TraceLineStyleCommandCanExecute(object sender, CanExecuteRoutedEventArgs args)
    {
        Func<object, bool> isTypeAlwaysAllowed = (object parameter) =>
        {
            if (args.Parameter is global::Quire.Controls.Plots.Presenter.LineStyle)
            {
                global::Quire.Controls.Plots.Presenter.LineStyle lineStyle = (global::Quire.Controls.Plots.Presenter.LineStyle)args.Parameter;
                if (lineStyle != global::Quire.Controls.Plots.Presenter.LineStyle.None)
                {
                    return lineStyle == global::Quire.Controls.Plots.Presenter.LineStyle.Solid;
                }
                return true;
            }
            return false;
        };
        TraceSymbolLineCommandCanExecute(sender, args, isTypeAlwaysAllowed);
    }

    public static void ChangeTraceColorCommandExecute(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) {
		PlotControl plotControl = sender as PlotControl;
		SolidColorBrush solidColorBrush = e.Parameter as SolidColorBrush;
		if (plotControl != null && solidColorBrush != null)
		{
			plotControl.SetTraceColor(solidColorBrush.Color);
		}
	}

    protected bool TraceCommandGenCheck() {
		if (IsActiveRegion)
		{
			if (SelectedTraces != null)
			{
				return SelectedTraces.Count > 0;
			}
			return false;
		}
		return true;
	}

    private static void TraceCommandCanExecuteByType(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e) {
		if (sender is PlotControl plotControl && e.Parameter is TraceType && plotControl.PlotType != PlotType.Polar)
		{
			TraceType traceType = (TraceType)e.Parameter;
			e.CanExecute = plotControl.TraceCommandGenCheck() && plotControl.TraceCanChangeToType(traceType);
		}
	}

    private bool TraceCanChangeToType(global::Quire.Calculation.Core.Trace2DResults.TraceType traceType)
    {
        if (PrimaryResultAxis.IsDiscrete)
        {
            if (traceType != TraceType.Bars)
            {
                return traceType == TraceType.Lines;
            }
            return true;
        }
        if (traceType != TraceType.Bars && traceType != TraceType.Columns)
        {
            return true;
        }
        if (SelectedTraces == null)
        {
            return true;
        }
        IEnumerable<IPlotTrace> source = Traces.Except(SelectedTraces);
        TraceType typeTofind = ((traceType == TraceType.Bars) ? TraceType.Columns : TraceType.Bars);
        return source.All(trace => trace.Type != typeTofind);
    }

    private void ToggleAxisScalingExecuted(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) {
		DebugTools.DevAssert(ActiveAxis != null, null);
		AxisScaling axesScaling = ((ActiveAxis.Scaling == AxisScaling.Linear) ? AxisScaling.Logarithmic : AxisScaling.Linear);
		new AxisSetScalingCommand(ActiveAxis, axesScaling).Execute();
	}

    private static void ToggleAxisScalingCanExecute(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e) {
		if (sender is PlotControl plotControl)
		{
			e.CanExecute = plotControl.IsActiveRegion && plotControl.ActiveAxis != null;
			if (e.CanExecute && plotControl.PlotType == PlotType.Polar)
			{
				e.CanExecute = plotControl.ActiveAxis != plotControl.RangeAxis;
			}
		}
	}

    private void ToggleAxisTitleVisibilityExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        DebugTools.DevAssert(ActiveAxis != null || ActivePlotItem != null, null);
        PlotTitle activeAxis = ((ActiveAxis != null) ? ActiveAxis.AxisTitle : (ActivePlotItem as PlotTitle));
        DebugTools.AssertNotNullDoNotThrow(activeAxis, null);
        new ToggleAxisTitleVisibilityCommand(activeAxis).Execute();
        if (activeAxis.ViewModel.ShowTitle)
        {
            WpfUtils.ExecuteOnLoad(activeAxis.Title, () =>
            {
                activeAxis.Title.Focus();
                activeAxis.Title.SelectAll();
            });
        }
        else
        {
            DelegateFocus();
        }
        WpfUtils.ExecuteOnLoad(this, () =>
        {
            _plotStrategy.SetMinWidthHeight(this);
        }, HasWorksheetProperties);
        RaiseEvent(new RoutedEventArgs(ContentChangedEvent));
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad copies the CanExecuteRoutedEventArgs parameter into a local right after the sender guard (ldarg.1; stloc.1) and reloads that copy for set_CanExecute; C# does not emit a copy of a plain parameter. The guard, the axis checks and the pattern branches are otherwise the source shape.")]
    private static void ToggleAxisTitleVisibilityCanExecute(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void TogglePlotLegendVisibilityExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        PlotControl plotControl = sender as PlotControl;
        DebugTools.AssertNotNullDoNotThrow(plotControl, null);
        if (PlotLegend?.ViewModel == null)
        {
            return;
        }
        if (PlotLegendPositionIndex == 0 && Graph != null && _doubleComparer.Compare(Graph.ActualHeight, 0.0) > 0)
        {
            _graphHeightBeforeShowingLegendBelow = Graph.ActualHeight;
        }
        new TogglePlotLegendVisibilityCommand(plotControl).Execute();
        if (PlotLegend.ViewModel.ShowPlotLegend)
        {
            PlotLegend legend = PlotLegend as PlotLegend;
            PlotLegendItem firstLegendItem = legend?.PlotLegendListEnumerable.FirstOrDefault() as PlotLegendItem;
            if (firstLegendItem?.LegendLabel != null)
            {
                WpfUtils.ExecuteOnLoad(firstLegendItem.LegendLabel, () =>
                {
                    firstLegendItem.LegendLabel.Focus();
                    firstLegendItem.LegendLabel.SelectAll();
                });
            }
        }
        else
        {
            DelegateFocus();
        }
        WpfUtils.ExecuteOnLoad(this, () =>
        {
            _plotStrategy.SetMinWidthHeight(this);
        }, HasWorksheetProperties);
        RaiseEvent(new RoutedEventArgs(ContentChangedEvent));
    }

    private void TogglePlotLegendVisibilityCanExecute(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e) {
		if (sender is PlotControl plotControl)
		{
			e.CanExecute = plotControl.IsActiveRegion && (plotControl.PlotType == PlotType.XY || plotControl.PlotType == PlotType.Polar);
		}
	}

    public new global::System.Windows.Input.CommandBindingCollection CommandBindings => base.CommandBindings;

    protected override void OnTemplateChanged(global::System.Windows.Controls.ControlTemplate oldTemplate, global::System.Windows.Controls.ControlTemplate newTemplate) {
		base.OnTemplateChanged(oldTemplate, newTemplate);
		UnRegisterLegendsToEvents(XLegendsPositions);
		UnRegisterLegendsToEvents(YLegendsPositions);
		UnRegisterLegendsToEvents(PlotTitlePositions);
		UnRegisterLegendsToEvents(PlotLegendPositions);
	}

    protected void UpdatePlaceholders()
    {
        // Positive guard: Mathcad branches to one shared return, while a guard return here is emitted inline.
        if (XLegendsPositions != null && YLegendsPositions != null)
        {
            IEnumerable<PlotItemPlaceholder> placeholders = XLegendsPositions.Concat(YLegendsPositions);
            if (PlotTitlePositions != null)
            {
                placeholders = placeholders.Concat(PlotTitlePositions);
            }
            if (XAxisTitlePlaceholder != null && YAxisTitlePlaceholder != null)
            {
                placeholders = placeholders.Concat(new PlotItemPlaceholder[1] { XAxisTitlePlaceholder }).Concat(new PlotItemPlaceholder[1] { YAxisTitlePlaceholder });
            }
            if (PlotLegendPositions != null)
            {
                placeholders = placeholders.Concat(PlotLegendPositions);
            }
            foreach (PlotItemPlaceholder placeholder in placeholders)
            {
                placeholder.Update(GridCellSize, SnapToGrid);
            }
        }
    }

    public override void OnApplyTemplate() {
		base.OnApplyTemplate();
		using (new CommandScope(new CompoundCommand()))
		{
			_plotStrategy.ApplyPlotTemplate(this);
			_plotStrategy.InitializeLegendPositions(this, out _rangeLegendsPositions, out _resultLegendsPositions, out _plotTitlePositions, out _plotLegendPositions);
			_sharedResultLegendPosition = _resultLegendsPositions[1];
			XLegendPositionIndex = _rangeLegendPositionIndex;
			YLegendPositionIndex = _resultLegendPositionIndex;
			PlotTitlePositionIndex = _plotTitlePositionIndex;
			PlotLegendPositionIndex = _plotLegendPositionIndex;
			DebugTools.DevAssert(_graphPlaceholder == null, null);
			_graphPlaceholder = Template.FindName("PART_PlotGraph", this) as ContentControl;
			if (DebugTools.AssertNotNull(_graphPlaceholder, null).Passed)
			{
				_graphPlaceholder.Content = Graph;
				if (_attachGraphSizeChangedOnApplyTemplate != null)
				{
					_attachGraphSizeChangedOnApplyTemplate();
				}
				_attachGraphSizeChangedOnApplyTemplate = null;
			}
			_plotGrid = Template.FindName("plotGrid", this) as Grid;
			_markersControl = Template.FindName("PART_MarkersControl", this) as ItemsControl;
			DebugTools.DevAssert(_markersControl == null == (ViewModel.Markers == null), null);
		}
		RegisterLegendsToEvents(XLegendsPositions);
		RegisterLegendsToEvents(YLegendsPositions);
		RegisterLegendsToEvents(PlotTitlePositions);
		RegisterLegendsToEvents(PlotLegendPositions);
		if (XAxisTitlePlaceholder != null && YAxisTitlePlaceholder != null)
		{
			RegisterLegendsToEvents(new PlotItemPlaceholder[1] { XAxisTitlePlaceholder });
			RegisterLegendsToEvents(new PlotItemPlaceholder[1] { YAxisTitlePlaceholder });
		}
		if (!ShowAxisExpressions)
		{
			SwitchExpressionsVisibility(HiddenExpressionsVisibility);
		}
		if (IsLoaded || HasWorksheetProperties)
		{
			UpdatePlaceholders();
			UpdateStaticXPlaceholdersVisibility();
			UpdateStaticYPlaceholderVisibility();
		}
	}

    private global::System.Func<global::Quire.Controls.Plots.ViewModel.BaseMarkerViewModel, global::System.Windows.DependencyObject> GetMarkerView => (BaseMarkerViewModel baseMarkerViewModel) => _markersControl.ItemContainerGenerator.ContainerFromItem(baseMarkerViewModel);

    private IEnumerable<DependencyObject> GetElementsForAxis(AxesType axisType, bool useEquations)
    {
        PlotGraphAxis plotGraphAxis = null;
        EquationList equationList = null;
        IEnumerable<AxisMarkerViewModel> markers = null;
        switch (axisType)
        {
        case AxesType.X:
        case AxesType.Angular:
            plotGraphAxis = _rangeAxis;
            equationList = _rangeEquations;
            if (ViewModel.Markers != null)
            {
                markers = ViewModel.Markers.VerticalMarkers;
            }
            break;
        case AxesType.Y:
        case AxesType.Radial:
            plotGraphAxis = _primaryResultAxis;
            equationList = _resultEquations;
            if (ViewModel.Markers != null)
            {
                markers = ViewModel.Markers.HorizontalMarkers;
            }
            break;
        default:
            DebugTools.DevAssert(false, null);
            break;
        }
        if (plotGraphAxis != null)
        {
            yield return plotGraphAxis;
        }
        if (useEquations && equationList != null)
        {
            yield return equationList;
        }
        if (markers != null)
        {
            foreach (AxisMarkerViewModel item in markers)
            {
                yield return GetMarkerView(item);
            }
        }
    }

    protected override void HandleLostFocus(DependencyObject oldFocused, DependencyObject newFocused)
    {
        SetActiveTitleForTextFormat(null);
        ObservableCollection<AxisMarkerViewModel> axisMarkers = ((ViewModel.Markers != null) ? ViewModel.Markers.VerticalMarkers : null);
        IEnumerable<DependencyObject> elementsForAxis = GetElementsForAxis(AxesType.X, useEquations: false);
        if (_rangeAxis.HandleAncestorLostFocus(oldFocused, newFocused, elementsForAxis, axisMarkers))
        {
            return;
        }
        ObservableCollection<AxisMarkerViewModel> axisMarkers2 = ((ViewModel.Markers != null) ? ViewModel.Markers.HorizontalMarkers : null);
        IEnumerable<DependencyObject> elementsForAxis2 = GetElementsForAxis(AxesType.Y, useEquations: false);
        _primaryResultAxis.HandleAncestorLostFocus(oldFocused, newFocused, elementsForAxis2, axisMarkers2);
    }

    protected override void HandleGotFocusOverride(DependencyObject newFocused)
    {
        bool flag = newFocused == this;
        if (flag)
        {
            return;
        }
        ActiveAxis = null;
        ActivePlotItem = null;
        ActiveRichTextTitle = null;
        global::Quire.Controls.Text.RichTextTitle richTextTitle = FindRichTextTitleAncestor(newFocused);
        if (richTextTitle != null)
        {
            SetActiveTitleForTextFormat(richTextTitle);
            PlotItem plotItem = ((DependencyObject)richTextTitle).TryFindVisualAncestor<PlotItem>();
            if (plotItem != null)
            {
                ActivePlotItem = plotItem;
                SelectedTraces = null;
            }
            if (!ShowAxisExpressions)
            {
                SwitchExpressionsVisibility(Visibility.Visible);
            }
            flag = true;
        }
        if (!flag && WpfUtils.FindParentInGroup(newFocused, GetElementsForAxis(AxesType.X, useEquations: true)) != null)
        {
            flag = true;
            ActiveAxis = _rangeAxis;
        }
        if (!flag && WpfUtils.FindParentInGroup(newFocused, GetElementsForAxis(AxesType.Y, useEquations: true)) != null)
        {
            flag = true;
            ActiveAxis = _primaryResultAxis;
        }
        if (flag)
        {
            UpdateTargetAxes();
            // Mathcad emits a separate ret for the fall-through path; a plain trailing if merges it.
            return;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad stores the second and third as-locals; Roslyn keeps the value on the stack (dup) when the local has only two reads (DevAssert and one member access). Declaring the locals first or going through an object temporary still dups")]
    internal global::Quire.Controls.EquationControl GetMarkerEquation(global::Quire.Controls.Plots.ViewModel.BaseMarkerViewModel baseMarkerViewModel) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    internal void HandlePlotGridSplitterMouseDown(object sender, global::System.Windows.Input.MouseButtonEventArgs e) {
		if (!IsKeyboardFocusWithin)
		{
			DelegateFocus();
		}
	}

    protected virtual void RegisterLegendsToEvents(global::System.Collections.Generic.IEnumerable<global::System.Windows.Controls.ContentControl> legendsPositionsArray) {
		if (legendsPositionsArray == null)
		{
			return;
		}
		foreach (ContentControl item in legendsPositionsArray)
		{
			item.SizeChanged += PlaceholderSizeChanged;
		}
	}

    protected void UnRegisterLegendsToEvents(global::System.Collections.Generic.IEnumerable<global::System.Windows.Controls.ContentControl> legendsPositionsArray) {
		if (legendsPositionsArray == null)
		{
			return;
		}
		foreach (ContentControl item in legendsPositionsArray)
		{
			item.SizeChanged -= PlaceholderSizeChanged;
		}
	}

    private void ContentControlDrop(object sender, global::System.Windows.DragEventArgs e) {
		if (e.Data.GetDataPresent(typeof(PlotItem).Name))
		{
			PlotItem plotItem = e.Data.GetData(typeof(PlotItem).Name, autoConvert: true) as PlotItem;
			ContentControl dropTarget = DropTarget;
			if (dropTarget != null)
			{
				int moveToIndex = int.Parse(dropTarget.Tag.ToString(), CultureInfo.InvariantCulture);
				if (plotItem == _rangeEquations)
				{
					MoveLegendXToIndex(moveToIndex);
				}
				else if (plotItem == _resultEquations)
				{
					MoveLegendYToIndex(moveToIndex);
				}
				else if (plotItem == _plotLegend)
				{
					if (PlotLegendPositionIndex != 0 && Graph != null && _doubleComparer.Compare(Graph.ActualHeight, 0.0) > 0)
					{
						_graphHeightBeforeShowingLegendBelow = Graph.ActualHeight;
					}
					MovePlotLegendToIndex(moveToIndex);
					if (PlotLegendPositionIndex == 0)
					{
						PreserveGraphHeightAfterShowingBelowLegend();
					}
				}
				else
				{
					MovePlotTitleToIndex(moveToIndex);
				}
				DropTarget = null;
			}
		}
		e.Handled = true;
	}

    public void MoveLegendXToIndex(int moveToIndex) {
		new ChangeXLegendPositionCommand(this, moveToIndex).Execute();
	}

    public void MoveLegendYToIndex(int moveToIndex) {
		new ChangeYLegendPositionCommand(this, moveToIndex).Execute();
	}

    public void MovePlotTitleToIndex(int moveToIndex) {
		new ChangePlotTitlePositionCommand(this, moveToIndex).Execute();
	}

    public void MovePlotLegendToIndex(int moveToIndex) {
		new ChangPlotLegendPositionCommand(this, moveToIndex).Execute();
	}

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Release IL: four guard shapes failed: early return, positive if, nested if, named bool local isNewEquation (Quire 63 vs Mathcad 58 instructions). See docs/mirror/work/lane-controls-worker-b.md")]
    private void HandleActiveEquationChanged(global::Quire.Controls.Plots.Presenter.IPlotEquation equationControl) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public override void ChangeOriginPositioning(bool newValue) {
		base.ChangeOriginPositioning(newValue);
		PlotControlBase.UpdateHasOriginPositioningOfAxes(newValue, _rangeAxis, _primaryResultAxis);
	}

    public static readonly global::System.Windows.DependencyProperty IsCalculatingProperty;

    public static readonly global::System.Windows.DependencyPropertyKey PlotXMinGapPropertyKey;

    public static readonly global::System.Windows.DependencyPropertyKey PlotYMinGapPropertyKey;

    public static readonly global::System.Windows.DependencyProperty PlotXMinGapProperty;

    public static readonly global::System.Windows.DependencyProperty PlotYMinGapProperty;

    private void XMinGapPropertyChanged(object sender, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (sender is IPlotTrace)
        {
            PlotXMinGap = Traces.Where(trace => trace.Type == ((IPlotTrace)sender).Type).Min(trace => trace.XMinGap);
        }
    }

    private void YMinGapPropertyChanged(object sender, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (sender is IPlotTrace)
        {
            PlotYMinGap = Traces.Where(trace => trace.Type == ((IPlotTrace)sender).Type).Min(trace => trace.YMinGap);
        }
    }

    private static void SnapToGridChanged(global::System.Windows.DependencyObject obj, global::System.Windows.DependencyPropertyChangedEventArgs args) {
		((PlotControl)(object)obj).UpdatePlaceholders();
	}

    public static bool GetShowCallouts(global::System.Windows.UIElement uiElement) {
		return (bool)((DependencyObject)uiElement).GetValue(ShowCalloutsProperty);
	}

    public static void SetShowCallouts(global::System.Windows.UIElement uiElement, bool value) {
		((DependencyObject)uiElement).SetValue(ShowCalloutsProperty, (object)value);
	}

    public global::System.Windows.Media.SolidColorBrush TraceColor
    {
        get => (global::System.Windows.Media.SolidColorBrush)((global::System.Windows.DependencyObject)this).GetValue(TraceColorProperty);
        set => ((global::System.Windows.DependencyObject)this).SetValue(TraceColorProperty, value);
    }

    protected global::Quire.Controls.Plots.PlotGraphControl Graph { get; set; }

    public double PlotXMinGap
    {
        get
        {
            return (double)GetValue(PlotXMinGapProperty);
        }
        private set
        {
            SetValue(PlotXMinGapPropertyKey, value);
        }
    }

    public double PlotYMinGap
    {
        get
        {
            return (double)GetValue(PlotYMinGapProperty);
        }
        private set
        {
            SetValue(PlotYMinGapPropertyKey, value);
        }
    }

    public double XLegendWidthForXamlSerialization
    {
        get
        {
            return RangeAxis.LegendActualWidth;
        }
        set
        {
            RangeAxis.LegendActualWidth = value;
        }
    }

    public double YLegendWidthForXamlSerialization
    {
        get
        {
            return PrimaryResultAxis.LegendActualWidth;
        }
        set
        {
            PrimaryResultAxis.LegendActualWidth = value;
        }
    }

    public bool SnapToGrid
    {
        get
        {
            return (bool)GetValue(SnapToGridProperty);
        }
        set
        {
            SetValue(SnapToGridProperty, value);
        }
    }

    internal PlotItemPlaceholder[] XLegendsPositions => _rangeLegendsPositions;

    internal PlotItemPlaceholder[] YLegendsPositions => _resultLegendsPositions;

    internal PlotItemPlaceholder[] PlotTitlePositions => _plotTitlePositions;

    internal PlotItemPlaceholder[] PlotLegendPositions => _plotLegendPositions;

    internal PlotItemPlaceholder XAxisTitlePlaceholder { get; set; }

    internal PlotItemPlaceholder YAxisTitlePlaceholder { get; set; }

    public int TraceCount => Graph.Count;

    public string TraceLineStyle
    {
        get
        {
            return (string)GetValue(TraceLineStyleProperty);
        }
        set
        {
            SetValue(TraceLineStyleProperty, value);
        }
    }

    public double? TraceLineWeight
    {
        get
        {
            return (double?)GetValue(TraceLineWeightProperty);
        }
        set
        {
            SetValue(TraceLineWeightProperty, value);
        }
    }

    public void SetTraceColor(global::System.Windows.Media.Color color)
    {
        if (SelectedTraces.Count > 0)
        {
            global::Quire.Controls.Plots.PlotCommands.TraceColorCommand command = new TraceColorCommand(SelectedTraces, color);
            command.Execute();
            TraceColor = GetSelectedTracesCommonColor();
        }
    }

    public static readonly global::System.Windows.DependencyProperty SnapToGridProperty;

    public static readonly global::System.Windows.DependencyProperty ShowCalloutsProperty;

    public static readonly global::System.Windows.DependencyProperty TraceLineStyleProperty;

    public static readonly global::System.Windows.DependencyProperty TraceLineWeightProperty;

    public static readonly global::System.Windows.DependencyProperty TraceColorProperty;

    private SolidColorBrush GetSelectedTracesCommonColor()
    {
        Color? color = GetSelectedTracesCommonValueForProperty(trace => trace.Color) as Color?;
        if (color.HasValue)
        {
            return new SolidColorBrush(color.Value);
        }
        return null;
    }

    public string TraceSymbol
    {
        get
        {
            return (string)GetValue(TraceSymbolProperty);
        }
        set
        {
            SetValue(TraceSymbolProperty, value);
        }
    }

    private object GetSelectedTracesCommonValueForProperty(DelegateFunction1<object, IPlotTrace> getPropertyForTrace)
    {
        if (DebugTools.DevAssert(SelectedTraces != null, null) != AssertionE.Passed)
        {
            return null;
        }
        object obj = null;
        if (SelectedTraces.Count > 0)
        {
            obj = getPropertyForTrace(SelectedTraces[0]);
            for (int num = 1; num < SelectedTraces.Count && obj != null; num++)
            {
                if (!obj.Equals(getPropertyForTrace(SelectedTraces[num])))
                {
                    obj = null;
                }
            }
        }
        return obj;
    }

    public static readonly global::System.Windows.DependencyProperty TraceSymbolProperty;

    private string GetSelectedTracesSymbol()
    {
        return GetSelectedTracesCommonValueForProperty(trace => trace.TraceSymbol) as string;
    }

    public string SelectedTracesLineStyle => GetSelectedTracesCommonValueForProperty(trace => trace.TraceLineStyle) as string;

    private static readonly global::System.Windows.DependencyProperty SelectedTraceTypeProperty;

    private global::System.Nullable<global::Quire.Calculation.Core.Trace2DResults.TraceType> GetSelectedTracesType()
    {
        return GetSelectedTracesCommonValueForProperty(trace => trace.Type) as global::System.Nullable<global::Quire.Calculation.Core.Trace2DResults.TraceType>;
    }

    public global::Quire.Calculation.Core.Trace2DResults.TraceType? SelectedTraceType
    {
        get
        {
            return (global::Quire.Calculation.Core.Trace2DResults.TraceType?)GetValue(SelectedTraceTypeProperty);
        }
        set
        {
            SetValue(SelectedTraceTypeProperty, value);
        }
    }

    private List<IPlotTrace> SelectedTracesClone => new List<IPlotTrace>(SelectedTraces);

    public void SetTraceLineStyle(global::Quire.Controls.Plots.Presenter.LineStyle lineStyle)
    {
        List<IPlotTrace> list = ((lineStyle == global::Quire.Controls.Plots.Presenter.LineStyle.None) ? SelectedTraces.FindAll(trace => trace.Symbol != global::Quire.Controls.Plots.Presenter.TraceSymbol.none) : SelectedTracesClone);
        if (list.Count > 0)
        {
            TraceCommands command = new TraceLineCommand(list, lineStyle);
            command.Execute();
            TraceSymbol = GetSelectedTracesSymbol();
            TraceLineStyle = SelectedTracesLineStyle;
        }
    }

    public void SetTraceSymbol(global::Quire.Controls.Plots.Presenter.TraceSymbol symbol)
    {
        List<IPlotTrace> list = ((symbol == global::Quire.Controls.Plots.Presenter.TraceSymbol.none) ? SelectedTraces.FindAll(trace => trace.LineStyle != global::Quire.Controls.Plots.Presenter.LineStyle.None) : SelectedTracesClone);
        if (list.Count > 0)
        {
            TraceCommands command = new TraceSymbolCommand(list, symbol);
            command.Execute();
            TraceSymbol = GetSelectedTracesSymbol();
            TraceLineStyle = SelectedTracesLineStyle;
        }
    }

    private void SetSelectedTracesLineWeight(double value)
    {
        global::Quire.Controls.Plots.PlotCommands.TraceWeightCommand command = new TraceWeightCommand(SelectedTraces, value);
        command.Execute();
        TraceLineWeight = GetSelectedTracesLineWeight();
    }

    private global::System.Nullable<double> GetSelectedTracesLineWeight()
    {
        return GetSelectedTracesCommonValueForProperty(trace => trace.LineWeight) as double?;
    }

    public void SetTraceType(global::Quire.Calculation.Core.Trace2DResults.TraceType traceType)
    {
        global::Quire.Controls.Plots.PlotCommands.TraceTypeCommand command = new TraceTypeCommand(SelectedTraces, traceType);
        command.Execute();
        SelectedTraceType = GetSelectedTracesType();
        TraceSymbol = GetSelectedTracesSymbol();
    }

    public int XLegendPositionIndex
    {
        get
        {
            return _rangeLegendPositionIndex;
        }
        set
        {
            if (XLegendsPositions != null)
            {
                PlotItemPlaceholder plotItemPlaceholderAtOldPosition = XLegendsPositions[_rangeLegendPositionIndex];
                PlotItemPlaceholder plotItemPlaceholderAtNewPosition = XLegendsPositions[value];
                _rangeEquations.Move(plotItemPlaceholderAtNewPosition, plotItemPlaceholderAtOldPosition);
            }
            _rangeLegendPositionIndex = value;
            FireXLegendPositionsIndexChanged();
        }
    }

    public int YLegendPositionIndex
    {
        get
        {
            return _resultLegendPositionIndex;
        }
        set
        {
            if (YLegendsPositions != null)
            {
                PlotItemPlaceholder plotItemPlaceholderAtOldPosition = YLegendsPositions[_resultLegendPositionIndex];
                PlotItemPlaceholder plotItemPlaceholderAtNewPosition = YLegendsPositions[value];
                _resultEquations.Move(plotItemPlaceholderAtNewPosition, plotItemPlaceholderAtOldPosition);
            }
            _resultLegendPositionIndex = value;
            FireYLegendPositionsIndexChanged();
        }
    }

    public int PlotTitlePositionIndex
    {
        get
        {
            return _plotTitlePositionIndex;
        }
        set
        {
            if (_plotTitle == null)
            {
                return;
            }
            if (PlotTitlePositions != null)
            {
                PlotItemPlaceholder plotItemPlaceholderAtOldPosition = PlotTitlePositions[_plotTitlePositionIndex];
                PlotItemPlaceholder plotItemPlaceholderAtNewPosition = PlotTitlePositions[value];
                _plotTitle.Move(plotItemPlaceholderAtNewPosition, plotItemPlaceholderAtOldPosition);
            }
            _plotTitlePositionIndex = value;
            FirePlotTitlePositionsIndexChanged();
        }
    }

    public int PlotLegendPositionIndex
    {
        get => _plotLegendPositionIndex;
        set
        {
            if (PlotLegend == null)
            {
                return;
            }
            if (PlotLegendPositions != null)
            {
                PlotItemPlaceholder plotItemPlaceholderAtOldPosition = PlotLegendPositions[_plotLegendPositionIndex];
                PlotItemPlaceholder plotItemPlaceholder = PlotLegendPositions[value];
                _plotLegend.Move(plotItemPlaceholder, plotItemPlaceholderAtOldPosition);
                if (plotItemPlaceholder.Content is global::System.Windows.FrameworkElement target)
                {
                    if (value >= 1 && value <= 4)
                    {
                        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)target, global::System.Windows.Controls.Control.BackgroundProperty, new global::System.Windows.Data.Binding
                        {
                            Path = new global::System.Windows.PropertyPath("PlotBackgroundType"),
                            Source = this,
                            Converter = BackgroundTypeEToBackgroundConverter.Instance,
                            Mode = global::System.Windows.Data.BindingMode.OneWay
                        });
                    }
                    else
                    {
                        global::System.Windows.Data.BindingOperations.ClearBinding((global::System.Windows.DependencyObject)target, global::System.Windows.Controls.Control.BackgroundProperty);
                    }
                }
            }
            _plotLegendPositionIndex = value;
            FirePlotLegendPositionsIndexChanged();
            EquationListOrPlotLegendSizeChanged();
        }
    }

    private void TraceErrorChanged(global::Quire.Controls.Plots.Presenter.IPlotTrace trace) {
		ShowHideErrorFrame();
		ShowHideErrorMessage();
	}

    protected override bool ErrorIsNotNull => Traces.Any(plotTrace => plotTrace != null && plotTrace.PlotCalculatableError != null);

    private void HandleTraceCalculatingStatusChanged()
    {
        IsCalculating = Traces.Any(trace => trace.CalculatingStatus == CalculatingStatus.Calculating);
    }

    protected override string ErrorMessage
    {
        get
        {
            string result = null;
            if (SelectedTraces != null)
            {
                IPlotTrace plotTrace = SelectedTraces.FirstOrDefault(trace => trace.PlotCalculatableError != null);
                if (plotTrace != null)
                {
                    result = GetErrorMessage(plotTrace.PlotCalculatableError);
                }
            }
            return result;
        }
    }

    public static global::Quire.Controls.Internal.RubberBandHighlighter CreateErrorFrame(global::System.Windows.UIElement element) {
		return new RubberBandHighlighter(element, new List<UIElement>())
		{
			Color = Colors.Transparent,
			CornerStyle = HighlightCornerStyle.RoundedWithBorder
		};
	}

    protected override IWhiteboardItem LastChildItem
    {
        get
        {
            IWhiteboardItem lastChildItem;
            if (_rangeEquations[_rangeEquations.EquationCount - 1] is PlotEquationWOUnit)
            {
                lastChildItem = _rangeEquations[_rangeEquations.EquationCount - 1].Expression;
            }
            else
            {
                lastChildItem = _rangeEquations[_rangeEquations.EquationCount - 1].ScalingItem;
            }
            return lastChildItem;
        }
    }

    protected override IWhiteboardItem FirstChildItem => _resultEquations[0].ExpressionItem;

    public override void DelegateFocus()
    {
        _isActivationPending = true;
        if (!_resizeEventsInitialized)
        {
            LayoutUpdated -= RetryDelegateFocusAfterResizeEventsInitialized;
            LayoutUpdated += RetryDelegateFocusAfterResizeEventsInitialized;
            return;
        }
        try
        {
            if (!ShowAxisExpressions)
            {
                SwitchExpressionsVisibility(Visibility.Visible);
            }
            EquationList equationList = (ActivePlotEquation as UIElement)?.TryFindVisualAncestor<EquationList>();
            if (ActivePlotEquation == null || (equationList != null && equationList.Visibility != Visibility.Visible))
            {
                ActivePlotEquation = _resultEquations[0];
            }
            base.DelegateFocus();
            if (IsLoaded && !IsKeyboardFocusWithin)
            {
                _isActivationPending = false;
            }
        }
        catch (ArgumentOutOfRangeException)
        {
            _isActivationPending = false;
        }
    }

    private void RetryDelegateFocusAfterResizeEventsInitialized(object sender, global::System.EventArgs e)
    {
        if (!_resizeEventsInitialized)
        {
            return;
        }
        LayoutUpdated -= RetryDelegateFocusAfterResizeEventsInitialized;
        DelegateFocus();
    }

    public event global::Quire.Delegate1<int> XLegendPositionsIndexChanged;

    public event global::Quire.Delegate1<int> YLegendPositionsIndexChanged;

    public event global::Quire.Delegate1<global::Quire.Controls.Plots.LegendPositions.PlotTitlePosition> PlotTitlePositionsIndexChanged;

    public event global::Quire.Delegate1<int> PlotLegendPositionsIndexChanged;

    public bool IsCalculating
    {
        get
        {
            return (bool)GetValue(IsCalculatingProperty);
        }
        set
        {
            SetValue(IsCalculatingProperty, value);
        }
    }

    private int IndexByX(global::Quire.Controls.Plots.Presenter.ITraceModel traceModel) {
		return _rangeAxis.EquationList.IndexOf(traceModel.GetEquation(AxesIndex.Range));
	}

    private int IndexByY(global::Quire.Controls.Plots.Presenter.ITraceModel traceModel) {
		return _primaryResultAxis.EquationList.IndexOf(traceModel.GetEquation(AxesIndex.Result));
	}

    private global::System.Func<global::Quire.Controls.Plots.Presenter.ITraceModel, int> VisualOrder
    {
        get
        {
            if (RangeAxis.EquationCount <= PrimaryResultAxis.EquationCount)
            {
                return IndexByY;
            }
            return IndexByX;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad stores the OrderBy result in an IEnumerable local before its ret; Roslyn elides a named local returned directly (checked with a named local: still a direct ret), so the branch offsets differ")]
    private global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Plots.Presenter.ITraceModel> TraceModels
    {
        get
        {
            if (RangeAxis != null && PrimaryResultAxis != null)
            {
                return _model.Traces.OrderBy(VisualOrder);
            }
            return _model.Traces;
        }
    }

    public global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatableResultOwner> ResultOwners => InternalCalculatables.OfType<global::Quire.Calculation.Core.ICalculatableResultOwner>();

    private IEnumerable<ICalculatable> InternalCalculatables
    {
        get
        {
            foreach (ITraceModel traceModel in TraceModels)
            {
                yield return traceModel;
            }
            foreach (ICalculatable axesLimitsExpression in _model.AxesLimitsExpressions)
            {
                yield return axesLimitsExpression;
            }
            if (ViewModel.Markers != null)
            {
                foreach (ICalculatable internalCalculatable in ViewModel.Markers.InternalCalculatables)
                {
                    yield return internalCalculatable;
                }
            }
        }
    }

    public override IEnumerable<ICalculatable> CalculatableChildren => _childHider.CalculatableChildren;

    public IPlotAxisView RangeAxis => _rangeAxis;

    public IPlotAxisView PrimaryResultAxis => _primaryResultAxis;

    public IPlotLegend PlotLegend => _plotLegend;

    private static void SelectedTracesChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs e)
    {
        PlotControl plotControl = d as PlotControl;
        if (AssertionE.Failed == (AssertionE)DebugTools.DevAssert(plotControl != null, null))
        {
            return;
        }
        if (e.OldValue is global::System.Collections.Generic.List<global::Quire.Controls.Plots.Presenter.IPlotTrace> list)
        {
            foreach (global::Quire.Controls.Plots.Presenter.IPlotTrace item in list)
            {
                item.NumberOfPointsChanged -= plotControl.UpdateSelectedTracesNumOfPointsProperty;
                item.IsNumOfPointsMutableChanged -= plotControl.UpdateSelectedTracesNumOfPointsProperty;
            }
        }
        if (e.NewValue is global::System.Collections.Generic.List<global::Quire.Controls.Plots.Presenter.IPlotTrace> list2)
        {
            foreach (global::Quire.Controls.Plots.Presenter.IPlotTrace item2 in list2)
            {
                item2.NumberOfPointsChanged += plotControl.UpdateSelectedTracesNumOfPointsProperty;
                item2.IsNumOfPointsMutableChanged += plotControl.UpdateSelectedTracesNumOfPointsProperty;
            }
        }
        plotControl.ShowHideErrorMessage();
        plotControl.UpdateSelectedTracesNumOfPointsProperty();
    }

    public List<IPlotTrace> SelectedTraces
    {
        get
        {
            return (List<IPlotTrace>)GetValue(SelectedTracesProperty);
        }
        set
        {
            SetValue(SelectedTracesProperty, value);
        }
    }

    protected override bool ShouldSerializeProperty(global::System.Windows.DependencyProperty dp)
    {
        if (dp == SelectedTracesProperty)
        {
            return false;
        }
        return base.ShouldSerializeProperty(dp);
    }

    public PlotViewType Type { get; set; }

    public global::Quire.Controls.Plots.Presenter.IPlotTrace AddTrace()
    {
        PlotTrace plotTrace = Graph.AddTrace();
        plotTrace.ErrorChanged += TraceErrorChanged;
        plotTrace.CalculatingStatusChangedEvent += HandleTraceCalculatingStatusChanged;
        DependencyPropertyChangeManager.AddPropertyChangedHandler(PlotTrace.XMinGapProperty, plotTrace, XMinGapPropertyChanged);
        DependencyPropertyChangeManager.AddPropertyChangedHandler(PlotTrace.YMinGapProperty, plotTrace, YMinGapPropertyChanged);
        DependencyPropertyChangeManager.AddPropertyChangedHandler(PlotTrace.HasEquationErrorProperty, plotTrace, HasEquationErrorPropertyChanged);
        return plotTrace;
    }

    private void HasEquationErrorPropertyChanged(object sender, global::System.Windows.DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs) {
		ShowHidePseudoErrorFrame(_resultEquations.Visibility);
	}

    public void RemoveTrace(global::Quire.Controls.Plots.Presenter.IPlotTrace trace) {
		Graph.RemoveTrace(trace);
	}

    public void FireCalculatableAdded(global::Quire.Calculation.Core.ICalculatable calculatable) {
		if (calculatable is ICalculationHideableChild calculationHideableChild)
		{
			calculationHideableChild.HideFromCalculationContext = HideFromCalculationContext;
		}
		_childHider.ChildAdded(calculatable);
	}

    public void FireCalculatableRemoved(global::Quire.Calculation.Core.ICalculatable calculatable) {
		_childHider.ChildRemoved(calculatable);
	}

    private void FireXLegendPositionsIndexChanged() {
		if (XLegendPositionsIndexChanged != null)
		{
			XLegendPositionsIndexChanged(XLegendPositionIndex);
		}
	}

    private void FireYLegendPositionsIndexChanged() {
		if (YLegendPositionsIndexChanged != null)
		{
			YLegendPositionsIndexChanged(YLegendPositionIndex);
		}
	}

    private void FirePlotTitlePositionsIndexChanged() {
		if (PlotTitlePositionsIndexChanged != null)
		{
			PlotTitlePositionsIndexChanged((LegendPositions.PlotTitlePosition)PlotTitlePositionIndex);
		}
	}

    private void FirePlotLegendPositionsIndexChanged() {
		if (PlotLegendPositionsIndexChanged != null)
		{
			PlotLegendPositionsIndexChanged(PlotLegendPositionIndex);
		}
	}

    public void AddEquations(global::Quire.Controls.Plots.XyEquation xyEquation)
    {
        if (xyEquation != null && xyEquation.XsExpression != null && xyEquation.YsExpression != null)
        {
            RangeAxis.AddEquation(xyEquation.XsExpression);
            PrimaryResultAxis.AddEquation(xyEquation.YsExpression);
        }
        else
        {
            DebugTools.DevAssert(false, null);
        }
    }

    public int ErrorCount() {
		int errorCount = 0;
		for (int index = 0; index < Graph.Count; index++)
		{
			if (Traces[index].PlotCalculatableError != null)
			{
				errorCount++;
			}
		}
		return errorCount;
	}

    public string Error() {
		for (int num = 0; num < Graph.Count; num++)
		{
			if (Traces[num].PlotCalculatableError != null)
			{
				return Traces[num].PlotCalculatableError.ErrorCode;
			}
		}
		return string.Empty;
	}

    internal string ErrorText() {
		for (int num = 0; num < Graph.Count; num++)
		{
			if (Traces[num].PlotCalculatableError != null)
			{
				return GetErrorMessage(Traces[num].PlotCalculatableError) ?? string.Empty;
			}
		}
		return string.Empty;
	}

    protected override void IsActiveRegionChanged(bool newValue)
    {
        base.IsActiveRegionChanged(newValue);
        if (newValue)
        {
            _isActivationPending = false;
            return;
        }
        if (!ShowAxisExpressions)
        {
            SwitchExpressionsVisibility(HiddenExpressionsVisibility);
        }
        SelectAllTraces();
    }

    protected override void IsSelectedChanged(bool newValue)
    {
        base.IsSelectedChanged(newValue);
        if (newValue)
        {
            SelectAllTraces();
        }
    }

    public static readonly global::System.Windows.DependencyProperty SelectedTracesProperty;

    protected override global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Plots.Presenter.IPlotEquation> GetPlotEquations()
    {
        IEnumerable<IPlotEquation> plotEquationsList = new List<IPlotEquation>();
        Axes.Each(axis =>
        {
            if (axis.EquationList != null)
            {
                plotEquationsList = plotEquationsList.Concat(axis.EquationList.Equations);
            }
        });
        return plotEquationsList;
    }

    public global::Quire.Controls.Plots.Presenter.IPlotTrace[] Traces
    {
        get
        {
            AxesIndex longestAxisIndex;
            EquationList longestEquationList;
            if (RangeAxis.EquationCount > PrimaryResultAxis.EquationCount)
            {
                longestAxisIndex = AxesIndex.Range;
                longestEquationList = _rangeEquations;
            }
            else
            {
                longestAxisIndex = AxesIndex.Result;
                longestEquationList = _resultEquations;
            }
            return Graph.TracesUnsorted.OrderBy((PlotTrace trace) => longestEquationList.IndexOf(trace.GetEquation(longestAxisIndex))).Cast<IPlotTrace>().ToArray();
        }
        set
        {
            DebugTools.DevAssert(TraceCount == value.Length, null);
            IPlotTrace[] traces = Traces;
            for (int i = 0; i < value.Length; i++)
            {
                traces[i].SymbolWeight = value[i].SymbolWeight;
                traces[i].SymbolFrequency = value[i].SymbolFrequency;
                if (value[i].LineStyle == LineStyle.None)
                {
                    traces[i].Symbol = value[i].Symbol;
                    traces[i].LineStyle = value[i].LineStyle;
                }
                else
                {
                    traces[i].LineStyle = value[i].LineStyle;
                    traces[i].Symbol = value[i].Symbol;
                }
                traces[i].LineWeight = value[i].LineWeight;
                traces[i].Type = value[i].Type;
                traces[i].Color = value[i].Color;
                traces[i].Label = value[i].Label;
                traces[i].IsNumOfPointsMutable = value[i].IsNumOfPointsMutable;
                traces[i].NumberOfPoints = value[i].NumberOfPoints;
                traces[i].IsCommitted = value[i].IsCommitted;
                traces[i].ResetIsTypeDefault();
                traces[i].CopiedImageBitmap = value[i].CopiedImageBitmap;
                traces[i].ViewPortRect = value[i].ViewPortRect;
            }
        }
    }

    public void UpdateAxisOriginPositions(bool modelHasOriginPositioning) {
		HasOriginPositioning = modelHasOriginPositioning;
		if (HasOriginPositioning)
		{
			_rangeAxis.UpdateAxisOriginPositions();
			_primaryResultAxis.UpdateAxisOriginPositions();
		}
	}

    public override bool HideFromCalculationContext
    {
        get => CalcIsDisabled;
        set
        {
            CompoundCommand cmd;
            bool changed = CalcIsDisabled != value;
            if (changed)
            {
                cmd = new CompoundCommand();
                DelegateFunction0<bool> doMethod = () =>
                {
                    CalcIsDisabled = value;
                    using (new CommandScope(cmd))
                    {
                        foreach (ICalculationHideableChild internalCalculatable in InternalCalculatables)
                        {
                            internalCalculatable.HideFromCalculationContext = value;
                        }
                    }
                    return true;
                };
                Delegate0 undoMethod = () =>
                {
                    cmd.Undo();
                    CalcIsDisabled = !value;
                };
                CommandBuffer.Execute(new UndoableCommand("Change HideFromCalculationContext", doMethod, undoMethod));
            }
        }
    }

    private static global::Quire.PersistentDataObjects.plotEquation[] GetPlotEquationDataObjects(global::Quire.Controls.Plots.Presenter.IPlotAxisView axisView) {
		plotEquation[] array = new plotEquation[axisView.EquationCount];
		for (int num = 0; num < axisView.EquationCount; num++)
		{
			array[num] = axisView[num].GetDataObject();
		}
		return array;
	}

    private static void SetPlotEquationDataObjects(global::Quire.Controls.Plots.Presenter.IPlotAxisView axisView, global::Quire.PersistentDataObjects.plotEquation[] dataObjects) {
		for (int num = 0; num < dataObjects.Length; num++)
		{
			axisView[num].SetDataObject(dataObjects[num]);
		}
	}

    private static void AddEquations(global::Quire.Controls.Plots.Presenter.IPlotAxisView axisView, int count) {
		for (int num = 0; num < count; num++)
		{
			axisView.AddEquation(string.Empty);
		}
	}

    public global::Quire.PersistentDataObjects.plotEquation[] PrimaryYAxisEquationDataObjects
    {
        get => GetPlotEquationDataObjects(PrimaryResultAxis);
        set
        {
            AddEquations(PrimaryResultAxis, value.Length);
            SetPlotEquationDataObjects(PrimaryResultAxis, value);
            AddEquations(RangeAxis, _xEquationsToAdd.Length - 1);
            SetPlotEquationDataObjects(RangeAxis, _xEquationsToAdd);
        }
    }

    public global::Quire.PersistentDataObjects.plotEquation[] XAxisEquationDataObjects
    {
        get => GetPlotEquationDataObjects(RangeAxis);
        set
        {
            RangeAxis.AddEquation(string.Empty);
            _xEquationsToAdd = value;
        }
    }

    public global::Quire.PersistentDataObjects.plotBaseTypeLegend PlotLegendDataObject
    {
        get
        {
            if (_plotLegend == null)
            {
                return null;
            }
            global::Quire.PersistentDataObjects.plotBaseTypeLegend legendData = (global::Quire.PersistentDataObjects.plotBaseTypeLegend)_model.PlotLegendModel.GetRegionPersistentData(null);
            legendData.legendlabelitems = GetPlotLegendItemsDataObjects(_plotLegend);
            return legendData;
        }
        set
        {
            _model.PlotLegendModel.SetRegionPersistentData(null, value);
            if (_plotLegend != null && !double.IsNaN(_model.PlotLegendModel.LegendWidth))
            {
                ((global::Quire.Controls.Plots.Presenter.IPlotLegend)_plotLegend).LegendWidth = _model.PlotLegendModel.LegendWidth;
            }
            if (value != null)
            {
                SetPlotLegendItemsDataObjects(_plotLegend, value.legendlabelitems);
            }
        }
    }

    private static global::Quire.PersistentDataObjects.textType[] GetPlotLegendItemsDataObjects(global::Quire.Controls.Plots.PlotLegend plotLegend)
    {
        global::Quire.PersistentDataObjects.textType[] dataObjects = new global::Quire.PersistentDataObjects.textType[plotLegend.PlotLegendItemsCount];
        global::Quire.Controls.Plots.Presenter.IPlotLegendItem[] items = plotLegend.PlotLegendListEnumerable.ToArray();
        for (int index = 0; index < plotLegend.PlotLegendItemsCount; index++)
        {
            dataObjects[index] = items[index].GetDataObject(null);
        }
        return dataObjects;
    }

    private void SetPlotLegendItemsDataObjects(global::Quire.Controls.Plots.PlotLegend plotLegend, global::Quire.PersistentDataObjects.textType[] legendlabelitems)
    {
        global::Quire.Controls.Plots.Presenter.IPlotLegendItem[] items = plotLegend.PlotLegendListEnumerable.ToArray();
        DebugTools.DevAssert(items.Length == legendlabelitems.Length, "The number of children of PlotLegend does not match the value.");
        for (int index = 0; index < legendlabelitems.Length; index++)
        {
            items[index].SetDataObject(null, legendlabelitems[index]);
        }
    }

    public global::Quire.PersistentDataObjects.plotTitleType PlotTitleDataObject
    {
        get
        {
            if (_plotTitleModel.IsDirty)
            {
                return (global::Quire.PersistentDataObjects.plotTitleType)_plotTitleModel.GetRegionPersistentData(null);
            }
            return null;
        }
        set => _plotTitleModel.SetRegionPersistentData(null, value);
    }

    public global::Quire.PersistentDataObjects.plotTitleType PlotXAxisTitleForXamlSerialization
    {
        get
        {
            global::Quire.Controls.Plots.IPlotTitleModel axisTitleModel = _model.rangeAxis.AxisTitleModel;
            if (axisTitleModel != null && axisTitleModel.IsDirty)
            {
                return (global::Quire.PersistentDataObjects.plotTitleType)_model.rangeAxis.AxisTitleModel.GetRegionPersistentData(null);
            }
            return null;
        }
        set => _model.rangeAxis.AxisTitleModel?.SetRegionPersistentData(null, value);
    }

    public global::Quire.PersistentDataObjects.plotTitleType PlotYAxisTitleForXamlSerialization
    {
        get
        {
            global::Quire.Controls.Plots.IPlotTitleModel axisTitleModel = _model.PrimaryResultAxis.AxisTitleModel;
            if (axisTitleModel != null && axisTitleModel.IsDirty)
            {
                return (global::Quire.PersistentDataObjects.plotTitleType)_model.PrimaryResultAxis.AxisTitleModel.GetRegionPersistentData(null);
            }
            return null;
        }
        set => _model.PrimaryResultAxis.AxisTitleModel?.SetRegionPersistentData(null, value);
    }

    public global::Quire.Controls.Plots.PlotAxis PlotXAxisForXamlSerialization
    {
        get => PlotGraphAxis.GetPlotAxis(RangeAxis);
        set => PlotGraphAxis.SetPlotAxis(RangeAxis, value);
    }

    public global::Quire.Controls.Plots.PlotAxis PlotYAxisForXamlSerialization
    {
        get => PlotGraphAxis.GetPlotAxis(PrimaryResultAxis);
        set => PlotGraphAxis.SetPlotAxis(PrimaryResultAxis, value);
    }

    public global::System.Windows.Size PlotGraphSizeForXamlSerialization
    {
        get => _model.GraphSize;
        set
        {
            _model.GraphSize = value;
            SetGraphSizeForXamlSerialization();
        }
    }

    public virtual void SetGraphSizeForXamlSerialization() {
	}

    public override void EndInit() {
		base.EndInit();
		if (ViewModel != null)
		{
			ViewModel.UpdateFromModel();
		}
		if (_engineResults != null)
		{
			ResultManager.DispatchResults(_engineResults, ResultOwners);
		}
		if (InCustomInitialization)
		{
			InCustomInitialization = false;
		}
	}

    private global::Quire.PersistentDataObjects.plotEquation[] _xEquationsToAdd;

    private global::Quire.Calculation.Core.EngineResult[] _engineResults;

    public global::Quire.Calculation.Core.EngineResult[] EngineResults
    {
        get
        {
            Func<global::Quire.Calculation.Core.ICalculatableResultOwner, global::Quire.Calculation.Core.EngineResult> selector = (global::Quire.Calculation.Core.ICalculatableResultOwner wrapper) =>
            {
                if (!(wrapper is global::Quire.Calculation.Core.IResultOwnerWithSerializableEngineResult resultOwnerWithSerializableEngineResult))
                {
                    return wrapper.EngineResult;
                }
                return resultOwnerWithSerializableEngineResult.EngineResultForSerialization;
            };
            _engineResults = ResultOwners.Select(selector).ToArray();
            return _engineResults;
        }
        set
        {
            _engineResults = value;
        }
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Release IL: three shapes failed: title locals with the legend and axis checks; direct field reads; a named item local with direct reads. Mathcad calls PlotTitleViewModel.get_ShowTitle with call (class is not sealed in either project), Roslyn emits callvirt. See docs/mirror/work/lane-controls-worker-b.md")]
    internal double GraphMinWidth => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    internal double GraphMinHeight
    {
        get
        {
            double num = GridCellSize.Height * 4.0;
            if (_plotLegend == null || !PlotLegend.ViewModel.ShowPlotLegend)
            {
                return num;
            }
            int plotLegendPositionIndex = _plotLegendPositionIndex;
            if (plotLegendPositionIndex < 1 || plotLegendPositionIndex > 4)
            {
                return num;
            }
            return Math.Max(num, _plotLegend.MinHeight + _plotLegend.Margin.Top + _plotLegend.Margin.Bottom);
        }
    }

    internal IPlotModel Model => _model;

    internal Quire.Controls.Plots.ViewModel.PlotViewModel ViewModel => _viewModel;

    public override void Dispose()
    {
        for (int num = Traces.Length - 1; num > -1; num--)
        {
            global::Quire.Controls.Plots.Presenter.IPlotTrace trace = Traces[num];
            RemoveTrace(trace);
        }
        SizeChanged -= PlotControlSizeChanged;
        LayoutUpdated -= OnLayoutUpdated;
        if (_graphPlaceholder != null)
        {
            _graphPlaceholder.SizeChanged -= GraphSizeChanged;
        }
        if (_rangeEquations != null)
        {
            _rangeEquations.SizeChanged -= XEquationsSizeChanged;
        }
        if (_resultEquations != null)
        {
            _resultEquations.SizeChanged -= YEquationsSizeChanged;
        }
        if (_plotLegend != null)
        {
            _plotLegend.SizeChanged -= PlotLegendSizeChanged;
        }
    }

    private static global::System.Xml.XmlNode ConvertToWorkseetXmlDocumentAndValidate(global::Quire.PersistentDataObjects.plotType plotType, bool withOverrides)
    {
        global::System.Xml.XmlDocument xmlDocument = new global::System.Xml.XmlDocument();
        xmlDocument.AppendChild(xmlDocument.CreateElement("worksheet", "http://schemas.mathsoft.com/worksheet50"));
        global::System.Xml.XmlElement xmlElement = xmlDocument.CreateElement("regions", "http://schemas.mathsoft.com/worksheet50");
        global::Quire.PersistentDataObjects.worksheetRegionType regionData = new global::Quire.PersistentDataObjects.worksheetRegionType
        {
            regionid = "0",
            Item = plotType
        };
        using (global::Quire.Xml.XmlNodeWriter xmlWriter = new global::Quire.Xml.XmlNodeWriter(xmlElement))
        {
            try
            {
                global::Quire.PersistentDataObjects.worksheetRegionType.GetXmlSerializer(withOverrides).Serialize(xmlWriter, regionData);
            }
            catch (Exception ex)
            {
                DebugTools.DevAssert(false, string.Format("Plot data object serialization assertion: {0}", ex.Message));
            }
        }
        xmlDocument.FirstChild.AppendChild(xmlElement);
        global::Quire.Serialization.SpiritResolver.InitializeDocument(xmlDocument, global::Quire.Xml.SchemasManager.Worksheet50);
        try
        {
            xmlDocument.Validate(null);
        }
        catch (global::System.Xml.Schema.XmlSchemaValidationException ex2)
        {
            DebugTools.DevAssert(false, string.Format("Plot data object serialization assertion: {0}", ex2.Message));
        }
        return xmlElement.FirstChild.FirstChild;
    }

    [Conditional("DEBUG")]
    private void AssertPlotDataXml(global::Quire.PersistentDataObjects.plotType dummyPlotType)
    {
        global::System.Xml.XmlNode node = ConvertToWorkseetXmlDocumentAndValidate(global::Quire.PlotDataObjects.PlotDataObjectCreator.CreatePlotDataObject(this, _model), withOverrides: false);
        global::System.Xml.XmlNode node2 = ConvertToWorkseetXmlDocumentAndValidate(dummyPlotType, withOverrides: true);
        try
        {
            CompareXmls(node, node2);
        }
        catch (Exception ex)
        {
            DebugTools.DevAssert(false, string.Format("Plot data object serialization assertion: {0}", ex.Message));
        }
    }

    private static void CompareXmls(global::System.Xml.XmlNode node1, global::System.Xml.XmlNode node2)
    {
        if (node1.Name.CompareTo(node2.Name) != 0)
        {
            throw new Exception(string.Format("Found node {0} instead of {1}", node1.Name, node2.Name));
        }
        XmlElement xmlElement = node1 as XmlElement;
        XmlElement element2 = node2 as XmlElement;
        if (xmlElement != null && element2 != null)
        {
            if (xmlElement.ChildNodes.Count != element2.ChildNodes.Count && xmlElement.Name != "numberFormat")
            {
                throw new XmlException(string.Format("Element {0} has different count of child nodes {1} != {2}", xmlElement.Name, xmlElement.ChildNodes.Count, element2.ChildNodes.Count));
            }
            int num = 0;
            for (int i = 0; i < xmlElement.Attributes.Count; i++)
            {
                XmlAttribute xmlAttribute = xmlElement.Attributes[i];
                XmlAttribute xmlAttribute2 = element2.Attributes[xmlAttribute.Name];
                // The comparison follows the if, not inside it: the original's branch layout (null test to the else,
                // then the shared call) is what the Release IL requires.
                if (xmlAttribute2 != null)
                {
                    num++;
                }
                else
                {
                    if (xmlAttribute.SchemaInfo.IsDefault)
                    {
                        continue;
                    }
                    throw new XmlException(string.Format("could not find attribute {0} in node: {1}", xmlAttribute.Name, xmlElement.Name));
                }
                CompareXmls(xmlAttribute, xmlAttribute2);
            }
            string[] source = new string[] { "resultRef" };
            num += source.Count(attrName => element2.Attributes[attrName] != null);
            if (num != element2.Attributes.Count)
            {
                throw new Exception(string.Format("Second element: {0} , has more attributes than expected", element2.Name));
            }
            for (int j = 0; j < xmlElement.ChildNodes.Count; j++)
            {
                CompareXmls(xmlElement.ChildNodes[j], element2.ChildNodes[j]);
            }
        }
        else
        {
            DebugTools.DevAssert(xmlElement == null && element2 == null, "Node types do not match");
        }
        if (string.Compare(node1.Value, node2.Value) != 0)
        {
            if (node1.Name == "legendWidth" || node1.Name == "start" || node1.Name == "end" || node1.Name == "width" || node1.Name == "height")
            {
                double d2 = XmlConvert.ToDouble(node1.Value);
                double d3 = XmlConvert.ToDouble(node2.Value);
                if (CompareDouble(d2, d3, 10))
                {
                    return;
                }
            }
            throw new XmlException(string.Format("value of node {0} doesn't match: {1} != {2}", node1.Name, node1.Value, node2.Value));
        }
    }

    private static bool CompareDouble(double d1, double d2, int digits)
    {
        if (d1.CompareTo(d2) == 0)
        {
            return true;
        }
        double firstLogMagnitude = global::System.Math.Round(global::System.Math.Log10(global::System.Math.Abs(d1)));
        double secondLogMagnitude = global::System.Math.Round(global::System.Math.Log10(global::System.Math.Abs(d2)));
        if (firstLogMagnitude != secondLogMagnitude)
        {
            return false;
        }
        double tolerance = global::System.Math.Pow(10.0, firstLogMagnitude - (double)digits);
        return global::System.Math.Abs(d1 - d2) < tolerance;
    }

    protected virtual bool SetGraphSize(int numCells)
    {
        if (!SerializationHelperUtils.IsConvertedFromMathcad14(this))
        {
            _postInitializeResizeEventsCallback = () =>
            {
                InvalidateMeasure();
                _referenceSizeForPostUnfixate = new Size(Width, Height);
                _numCells = numCells;
            };
            return false;
        }
        if (_model.GraphSize.IsEmpty)
        {
            return false;
        }
        double width = _model.GraphSize.Width;
        double height = _model.GraphSize.Height;
        switch (PlotType)
        {
            case PlotType.XY:
                width /= 5.0 / 6.0;
                height /= 5.0 / 6.0;
                break;
            case PlotType.Polar:
                width /= 0.8;
                height /= 0.8;
                break;
            default:
                DebugTools.DevAssert(false, null);
                break;
        }
        _model.GraphSize = new Size(width, height);
        return true;
    }

    private void ForceMc14GraphSize()
    {
        double eps = 1E-05;
        double widthDifference = _model.GraphSize.Width - Graph.ActualWidth + ActualWidth - Width;
        double heightDifference = _model.GraphSize.Height - Graph.ActualHeight + ActualHeight - Height;
        if (widthDifference.IsEqualTo(0.0, eps) && heightDifference.IsEqualTo(0.0, eps))
        {
            return;
        }
        Width += widthDifference;
        Height += heightDifference;
    }

    private static global::System.Xml.XmlNode BuildPlotXmlNodeFromChildren(string nodeName, global::System.Xml.XmlNode[] nodes, global::System.Xml.XmlNamespaceManager namespaceManager)
    {
        global::System.Xml.XmlElement xmlElement = nodes[0].OwnerDocument.CreateElement(nodeName, namespaceManager.DefaultNamespace);
        foreach (global::System.Xml.XmlNode newChild in nodes)
        {
            xmlElement.AppendChild(newChild);
        }
        return xmlElement;
    }

    public global::System.Collections.Generic.IList<global::Quire.Serialization.IRegionPersistentData> SetRegionPersistentData(global::Quire.Serialization.IDeS11NProvider d11NProvider, object data)
    {
        if (data is global::Quire.PersistentDataObjects.plotType plotType2)
        {
            if (_model.PlotTitleModel != null)
            {
                _model.PlotTitleModel.DeS11NProvider = d11NProvider;
            }
            if (_model.PlotLegendModel != null)
            {
                _model.PlotLegendModel.DeS11NProvider = d11NProvider;
            }
            if (_model.rangeAxis.AxisTitleModel != null && _model.PrimaryResultAxis.AxisTitleModel != null)
            {
                _model.rangeAxis.AxisTitleModel.DeS11NProvider = d11NProvider;
                _model.PrimaryResultAxis.AxisTitleModel.DeS11NProvider = d11NProvider;
            }
            DebugTools.DevAssert(Enum.TryParse<global::Quire.Controls.Core.BackgroundTypeE>(plotType2.backgroundtype.ToString(), ignoreCase: true, out var result), "failed to parse 2Dplot background");
            _model.BackgroundType = result;
            HasOriginPositioning = plotType2.originpositioning;
            ShowAxisExpressions = plotType2.showaxisexpressions;
            _model.PlotXmlNode = (PlotType == PlotType.XY)
                ? BuildPlotXmlNodeFromChildren(global::Quire.Xml.xmlWorksheetNodeNames.xyPlot, (plotType2.Item as global::Quire.PersistentDataObjects.xyPlotType).InnerXml, d11NProvider.NameSpaceManager)
                : BuildPlotXmlNodeFromChildren(global::Quire.Xml.xmlWorksheetNodeNames.polarPlot, (plotType2.Item as global::Quire.PersistentDataObjects.polarPlotType).InnerXml, d11NProvider.NameSpaceManager);
            HideFromCalculationContext = plotType2.disablecalc;
            ViewModel.UpdateFromModel();
            SetGraphSize(1);
            if (_rangeAxis != null)
            {
                _rangeAxis.IsLinearizedRangeAssertEnabled = true;
            }
            if (_primaryResultAxis != null)
            {
                _primaryResultAxis.IsLinearizedRangeAssertEnabled = true;
            }
            return null;
        }
        throw new ArgumentException("should be of plotType");
    }

    public object GetRegionPersistentData(global::Quire.Serialization.IS11NProvider s11NProvider)
    {
        DebugTools.DevAssert(Enum.TryParse<global::Quire.PersistentDataObjects.BackgroundType>(_model.BackgroundType.ToString(), ignoreCase: true, out var result), "failed to parse 2Dplot background");
        if (_model.PlotTitleModel != null)
        {
            _model.PlotTitleModel.S11NProvider = s11NProvider;
        }
        if (_model.PlotLegendModel != null)
        {
            _model.PlotLegendModel.S11NProvider = s11NProvider;
        }
        if (_model.rangeAxis.AxisTitleModel != null && _model.PrimaryResultAxis.AxisTitleModel != null)
        {
            _model.rangeAxis.AxisTitleModel.S11NProvider = s11NProvider;
            _model.PrimaryResultAxis.AxisTitleModel.S11NProvider = s11NProvider;
        }
        global::System.Xml.XmlNode[] innerXml = _model.PlotXmlNode.ChildNodes.Cast<global::System.Xml.XmlNode>().ToArray();
        return new global::Quire.PersistentDataObjects.plotType
        {
            originpositioning = HasOriginPositioning,
            showaxisexpressions = ShowAxisExpressions,
            backgroundtype = result,
            disablecalc = HideFromCalculationContext,
            Item = (PlotType == PlotType.XY) ? ((global::Quire.PersistentDataObjects.plotBaseType)new global::Quire.PersistentDataObjects.xyPlotType
            {
                InnerXml = innerXml
            }) : ((global::Quire.PersistentDataObjects.plotBaseType)new global::Quire.PersistentDataObjects.polarPlotType
            {
                InnerXml = innerXml
            })
        };
    }

    private void ChangeNumOfPointsCommandExecute(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) {
		if (sender is PlotControl && e.Parameter != null)
		{
			PlotControl plotControl = sender as PlotControl;
			if (plotControl.SelectedTracesNumOfPoints != ((Pair<int, bool>)e.Parameter).First)
			{
				plotControl.RaiseEvent(new RoutedEventArgs(_changedEvent));
				UpdateSelectedTracesNumOfPoints(NumberOfPointsAction.Set, (Pair<int, bool>)e.Parameter);
				IsNumberOfPointsAvailableBase = IsNumberOfPointsAvailable;
			}
		}
	}

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Release IL: the Set case tests availability and the two range limits with one shared false exit (Roslyn merges the constant false loads); Mathcad keeps a separate ldc.i4.0 for each failed test before the shared stloc. Every nested ternary, && and if-flag shape gives the shared exit; cause is the compiler merge")]
    public void UpdateTraceNumOfPoints(global::Quire.Controls.Plots.PlotControl.NumberOfPointsAction action, int num) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    // Declared here, after SetGraphSize, as in the original: the field's position sets the closure ordinal of CompareXmls.
    private static readonly global::System.Windows.RoutedEvent _changedEvent;
    private static readonly global::System.Windows.RoutedEvent ContentChangedEvent;

    protected global::System.Action _postInitializeResizeEventsCallback;

    private void UpdateSelectedTracesNumOfPoints(NumberOfPointsAction action, Pair<int, bool> numberOfPointsData)
    {
        TraceCommands command = new TraceSetNumberOfPointsCommand(SelectedTraces, numberOfPointsData, () =>
        {
            Activate(isActive: true);
        }, action);
        command.Execute();
    }

    private void UpdateSelectedTracesNumOfPointsProperty() {
		IsNumberOfPointsAvailableBase = IsNumberOfPointsAvailable;
		SelectedTracesNumOfPoints = ((SelectedTraces == null) ? (-1) : CalculateNumberOfPointsInSelectedTraces());
	}

    private int CalculateNumberOfPointsInSelectedTraces()
    {
        int result = 500;
        if (SelectedTraces.Count > 0)
        {
            int firstSelectedTracesNumberOfPointsValue = SelectedTraces[0].NumberOfPoints;
            result = SelectedTraces.TrueForAll(trace => trace.NumberOfPoints == firstSelectedTracesNumberOfPointsValue) ? firstSelectedTracesNumberOfPointsValue : -1;
        }
        return result;
    }

    private bool IsNumberOfPointsAvailable => AnySelectedTrace(trace => trace.IsNumOfPointsMutable);

    public override int NumberOfPointsMin => 100;

    public override int NumberOfPointsMax => 3000;

    public override void DeserializeEpilog()
    {
        _model.DeserializeEpilog(SerializationHelperUtils.IsConvertedFromMathcad14((global::System.Windows.DependencyObject)this));
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool InCustomInitialization
    {
        get
        {
            return base.InCustomInitialization;
        }
        set
        {
            base.InCustomInitialization = value;
            _rangeEquations.InCustomInitialization = value;
            _resultEquations.InCustomInitialization = value;
        }
    }

    protected override void PropagateTextStyleChangedHandler()
    {
        base.PropagateTextStyleChangedHandler();
        ITextStyleChangedHandler textStyleChangedHandler = TextStyleChangedHandler;
        if (textStyleChangedHandler == null)
        {
            return;
        }
        if (_plotTitle?.Title != null)
        {
            _plotTitle.Title.TextStyleChangedHandler = textStyleChangedHandler;
        }
        if (XAxisTitle?.Title != null)
        {
            XAxisTitle.Title.TextStyleChangedHandler = textStyleChangedHandler;
        }
        if (YAxisTitle?.Title != null)
        {
            YAxisTitle.Title.TextStyleChangedHandler = textStyleChangedHandler;
        }
        if (_plotLegend != null)
        {
            _plotLegend.TextStyleChangedHandler = textStyleChangedHandler;
            foreach (IPlotLegendItem item in _plotLegend.PlotLegendListEnumerable)
            {
                if (item is PlotLegendItem { LegendLabel: not null } plotLegendItem)
                {
                    plotLegendItem.LegendLabel.TextStyleChangedHandler = textStyleChangedHandler;
                }
            }
        }
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Release IL: four shapes failed: null-conditional chain; explicit null checks; pattern binding; named PlotTitle and RichTextTitle locals. Mathcad calls PlotTitle.get_Title and RichTextTitle.ApplyInitialTextFormat with call; Roslyn emits callvirt. See docs/mirror/work/lane-controls-worker-b.md")]
    protected override void PropagateInitialTextFormat() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.Controls.Plots;component/plotcontrol.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }

    private bool _contentLoaded;

}
