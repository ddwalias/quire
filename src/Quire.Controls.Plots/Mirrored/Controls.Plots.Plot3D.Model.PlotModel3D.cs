#nullable disable
#pragma warning disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows.Media.Media3D;
using System.Xml;
using Quire;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Controls.Plots.Model;
using Quire.Controls.Plots.Presenter;
using Quire.PersistentDataObjects;
using Quire.Serialization;
using Quire.Xml;

namespace Quire.Controls.Plots.Plot3D.Model;

public partial class PlotModel3D
{
    public event global::System.Action<global::Quire.Controls.Plots.Plot3D.Model.IPlotTraceModel3D, int> TraceInserted;

    public event global::System.Action<global::Quire.Controls.Plots.Plot3D.Model.IPlotTraceModel3D> TraceRemoved;

    public event global::System.Action<int, int, global::Quire.Controls.Plots.Plot3D.Model.IPlotEquationModel3D> EquationAdded;

    public event global::System.Action<int, int, global::Quire.Direction> EquationRemoved;

    internal IEnumerable<IPlotEquationModel3D> Equations => _equationListModel3D;

    internal IEnumerable<IPlotTraceModel3D> Traces => _traces;

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.Plot3D.Model.PlotModel3D+PropertyNames, Ptc.Controls.Plots")]
    internal sealed partial class PropertyNames : global::Quire.Controls.Plots.Model.PlotModelBase.PropertyNames
    {
        internal const string PlotCameraType = "PlotCameraType";
        internal const string CameraTransform = "CameraTransform";
        internal const string SynchronizationStatus = "SynchronizationStatus";
        private PropertyNames() { }
    }

    private const string EquationIndexValueShouldBeValid = "Equation index Value should be valid";

    private const string EquationListShouldBeNonEmpty = "Equation list should be non empty";

    private const string DirectionShouldBeValid = "Direction should be valid";

    private readonly global::System.Collections.Generic.IList<global::Quire.Controls.Plots.Plot3D.Model.IPlotTraceModel3D> _traces = new global::System.Collections.Generic.List<global::Quire.Controls.Plots.Plot3D.Model.IPlotTraceModel3D>();

    private readonly global::Quire.Controls.Plots.Plot3D.Model.IEquationListModel3D _equationListModel3D = new global::Quire.Controls.Plots.Plot3D.Model.EquationListModel3D();

    private global::Quire.Controls.Plots.Presenter.IAxisModel _xAxis;

    private global::Quire.Controls.Plots.Presenter.IAxisModel _yAxis;

    private global::Quire.Controls.Plots.Presenter.IAxisModel _zAxis;

    private double _xStart = double.NaN;

    private double _xEnd = double.NaN;

    private double _yStart = double.NaN;

    private double _yEnd = double.NaN;

    private double _zStart = double.NaN;

    private double _zEnd = double.NaN;

    public override IEnumerable<ICalculatable> GetHiddenAndVisibleCalculatables()
    {
        if (AssertThatAxisAndAxisCalculatableIsNotNull(_xAxis))
        {
            foreach (ICalculatable calculatable in _xAxis.AxisCalculatables)
            {
                yield return calculatable;
            }
        }
        if (AssertThatAxisAndAxisCalculatableIsNotNull(_yAxis))
        {
            foreach (ICalculatable calculatable in _yAxis.AxisCalculatables)
            {
                yield return calculatable;
            }
        }
        if (AssertThatAxisAndAxisCalculatableIsNotNull(_zAxis))
        {
            foreach (ICalculatable calculatable in _zAxis.AxisCalculatables)
            {
                yield return calculatable;
            }
        }
        if (DebugTools.AssertNotNull(_traces, null).Passed)
        {
            foreach (IPlotTraceModel3D trace in _traces)
            {
                yield return trace;
            }
        }
    }

    private static bool AssertThatAxisAndAxisCalculatableIsNotNull(IAxisModel axisModel)
    {
        if (DebugTools.AssertNotNull(axisModel, null).Passed)
        {
            return DebugTools.AssertNotNull(axisModel.AxisCalculatables, null).Passed;
        }
        return false;
    }

    public SynchronizationStatus SynchronizationStatus
    {
        get
        {
            return _synchronizationStatus;
        }
        private set
        {
            if (_synchronizationStatus != value)
            {
                _synchronizationStatus = value;
                FirePropertyChanged("SynchronizationStatus");
            }
        }
    }

    private void AttachAxisEventHandlers(IAxisModel axisModel)
    {
        if (axisModel != null)
        {
            axisModel.Changed += OnChanged;
            axisModel.PropertyChanged += AxisPropertyChanged;
            axisModel.RangeChanged += AxisRangeChanged;
            AttachOrDetachLimitEditorEventHandlers(axisModel, null, attach: true);
        }
    }

    private void DetachAxisEventHandlers(IAxisModel axisModel)
    {
        if (axisModel != null)
        {
            axisModel.Changed -= OnChanged;
            axisModel.PropertyChanged -= AxisPropertyChanged;
            axisModel.RangeChanged -= AxisRangeChanged;
            AttachOrDetachLimitEditorEventHandlers(axisModel, null, attach: false);
        }
    }

    private void AxisRangeChanged()
    {
        SetRangeOnTraces(GetAxesRange());
    }

    private global::Quire.Calculation.Core.SynchronizationStatus _synchronizationStatus = global::Quire.Calculation.Core.SynchronizationStatus.Synchronized;

    private void AttachOrDetachLimitEditorEventHandlers(IAxisModel axisModel, string propertyName, bool attach)
    {
        IAxisLimitEditor startLimit = null;
        IAxisLimitEditor secondTickLimit = null;
        IAxisLimitEditor endLimit = null;
        if (propertyName.IsNullOrEmpty())
        {
            startLimit = axisModel.StartExpression;
            secondTickLimit = axisModel.SecondTickExpression;
            endLimit = axisModel.EndExpression;
        }
        else
        {
            switch (propertyName)
            {
                case "StartExpression":
                    startLimit = axisModel.StartExpression;
                    break;
                case "SecondTickExpression":
                    secondTickLimit = axisModel.SecondTickExpression;
                    break;
                case "EndExpression":
                    endLimit = axisModel.EndExpression;
                    break;
                default:
                    DebugTools.DevAssert(false);
                    break;
            }
        }
        Action<IAxisLimitEditor, Action> attachOrDetach = (IAxisLimitEditor limit, Action valueChangedHandler) =>
        {
            if (limit != null)
            {
                if (attach)
                {
                    limit.ValueChanged += valueChangedHandler;
                    limit.HasErrorsChanged += AxisExpressionHasErrorsChanged;
                }
                else
                {
                    limit.ValueChanged -= valueChangedHandler;
                    limit.HasErrorsChanged -= AxisExpressionHasErrorsChanged;
                }
            }
        };
        attachOrDetach(startLimit, UpdateLimitsAndBounds);
        attachOrDetach(secondTickLimit, UpdateCommonTraceBounds);
        attachOrDetach(endLimit, UpdateLimitsAndBounds);
    }

    private void AxisPropertyChanged(object sender, PropertyChangedEventArgs eArgs)
    {
        IAxisModel axisModel = sender as IAxisModel;
        switch (eArgs.PropertyName)
        {
            case "StartExpression":
            case "SecondTickExpression":
            case "EndExpression":
                AttachOrDetachLimitEditorEventHandlers(axisModel, eArgs.PropertyName, attach: true);
                break;
        }
    }

    private void UpdateLimitsAndBounds()
    {
        UpdateCommonTraceBounds();
        _xStart = AxisLimitEditorCalculatedValue(XAxis.StartExpression);
        _xEnd = AxisLimitEditorCalculatedValue(XAxis.EndExpression);
        _yStart = AxisLimitEditorCalculatedValue(YAxis.StartExpression);
        _yEnd = AxisLimitEditorCalculatedValue(YAxis.EndExpression);
        _zStart = AxisLimitEditorCalculatedValue(ZAxis.StartExpression);
        _zEnd = AxisLimitEditorCalculatedValue(ZAxis.EndExpression);
        foreach (IPlotTraceModel3D trace in _traces)
        {
            trace.SetUserDefinedLimits(_xStart, _xEnd, _yStart, _yEnd, _zStart, _zEnd, out bool limitsChanged);
            if (limitsChanged)
            {
                trace.Commit();
            }
        }
    }

    private static double AxisLimitEditorCalculatedValue(IAxisLimitEditor axisLimitEditor)
    {
        if (!HasValidUserDefinedValue(axisLimitEditor))
        {
            return double.NaN;
        }
        return axisLimitEditor.CalculatedValue;
    }

    private void UpdateCommonTraceBounds()
    {
        Rect3D commonTraceBounds = GetCommonTraceBounds();
        Rect3D commonRange = CalculateInitialCommonRange(commonTraceBounds);
        IAxisModel[] axes = new IAxisModel[] { _xAxis, _yAxis, _zAxis };
        axes.Each(axis => axis.RangeChanged -= AxisRangeChanged);
        try
        {
            SetRangeOnAxes(commonRange);
        }
        finally
        {
            axes.Each(axis => axis.RangeChanged += AxisRangeChanged);
        }
        AxisRangeChanged();
    }

    private void AxisExpressionHasErrorsChanged()
    {
        SetAxesHaveMinMaxErrors(AxisHasMinMaxErrors(XAxis) || AxisHasMinMaxErrors(YAxis) || AxisHasMinMaxErrors(ZAxis));
    }

    private static bool AxisHasMinMaxErrors(IAxisModel axis)
    {
        if (!axis.StartExpression.HasErrors)
        {
            return axis.EndExpression.HasErrors;
        }
        return true;
    }

    private void SetAxesHaveMinMaxErrors(bool axesHaveErrors)
    {
        _traces.Each(trace => trace.AxesHaveMinMaxErrors = axesHaveErrors);
    }

    public IAxisModel XAxis
    {
        get
        {
            return _xAxis;
        }
        set
        {
            DetachAxisEventHandlers(_xAxis);
            _xAxis = value;
            AttachAxisEventHandlers(_xAxis);
        }
    }

    public IAxisModel YAxis
    {
        get
        {
            return _yAxis;
        }
        set
        {
            DetachAxisEventHandlers(_yAxis);
            _yAxis = value;
            AttachAxisEventHandlers(_yAxis);
        }
    }

    public IAxisModel ZAxis
    {
        get
        {
            return _zAxis;
        }
        set
        {
            DetachAxisEventHandlers(_zAxis);
            _zAxis = value;
            AttachAxisEventHandlers(_zAxis);
        }
    }

    public Transform3D CameraTransform
    {
        get
        {
            return _cameraTransform;
        }
        set
        {
            _cameraTransform = value;
            OnPropertyChanged("CameraTransform");
        }
    }

    public CameraType3D PlotCameraType
    {
        get
        {
            return _plotCameraType;
        }
        set
        {
            if (value != PlotCameraType)
            {
                _plotCameraType = value;
                OnPropertyChanged("PlotCameraType");
            }
        }
    }

    private void TracePlotCalculatableError(object sender, EngineErrorEventArgs e)
    {
        OnPlotCalculatableError(e);
    }

    private void RemoveTrace(IPlotTraceModel3D trace)
    {
        trace.ResetOnRemoval();
        trace.PropertyChanged -= TracePropertyChanged;
        trace.Changed -= OnChanged;
        trace.PlotCalculatableError -= TracePlotCalculatableError;
        DebugTools.DevAssert(_traces.Remove(trace), null);
        FireTraceRemoved(trace);
    }

    private global::System.Windows.Media.Media3D.Transform3D _cameraTransform = global::System.Windows.Media.Media3D.Transform3D.Identity;

    private global::Quire.Controls.Core.CameraType3D _plotCameraType;

    private void ComputeTotalTracesSynchronizationStatus()
    {
        SynchronizationStatus = _traces.Any(trace => trace.SynchronizationStatus == SynchronizationStatus.Pending) ? SynchronizationStatus.Pending : SynchronizationStatus.Synchronized;
    }

    private void TracePropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs args)
    {
        IPlotTraceModel3D trace = sender as IPlotTraceModel3D;
        if (AssertionE.Failed == (AssertionE)DebugTools.DevAssert(trace != null, null, Array.Empty<object>()))
        {
            return;
        }
        switch (args.PropertyName)
        {
            case "TraceBounds":
                UpdateCommonTraceBounds();
                break;
            case "CalculatingStatus":
                ComputeTotalTracesCalculationStatus();
                break;
            case "SynchronizationStatus":
                ComputeTotalTracesSynchronizationStatus();
                break;
            case "Error":
                HasError = _traces.Any(traceModel => traceModel.Error != null);
                break;
        }
    }

    private void SetRangeOnAxes(Rect3D newRange)
    {
        SetRangeOnAxis(newRange.X, newRange.SizeX, XAxis);
        SetRangeOnAxis(newRange.Y, newRange.SizeY, YAxis);
        SetRangeOnAxis(newRange.Z, newRange.SizeZ, ZAxis);
    }

    private static void SetRangeOnAxis(double start, double size, IAxisModel axisModel)
    {
        double value = start + size;
        axisModel.SetRange(start, value);
    }

    private Rect3D GetCommonTraceBounds()
    {
        Rect3D result = Rect3D.Empty;
        foreach (IPlotTraceModel3D trace in _traces.Where(traceModel => traceModel.TraceBounds != Rect3D.Empty))
        {
            result.Union(trace.TraceBounds);
        }
        return result;
    }

    private void SetRangeOnTraces(Rect3D newRange)
    {
        foreach (IPlotTraceModel3D trace in _traces)
        {
            trace.CommonRange = newRange;
        }
    }

    protected Rect3D CalculateInitialCommonRange(Rect3D commonTraceBounds)
    {
        Interval commonInterval = GetCommonInterval(_xAxis, commonTraceBounds.X, commonTraceBounds.X + commonTraceBounds.SizeX);
        Interval yInterval = GetCommonInterval(_yAxis, commonTraceBounds.Y, commonTraceBounds.Y + commonTraceBounds.SizeY);
        Interval zInterval = GetCommonInterval(_zAxis, commonTraceBounds.Z, commonTraceBounds.Z + commonTraceBounds.SizeZ);
        return new Rect3D
        {
            X = commonInterval.Lower,
            SizeX = commonInterval.Width,
            Y = yInterval.Lower,
            SizeY = yInterval.Width,
            Z = zInterval.Lower,
            SizeZ = zInterval.Width
        };
    }

    private Rect3D GetAxesRange()
    {
        return new Rect3D
        {
            X = _xAxis.LinearizedStart,
            SizeX = _xAxis.LinearizedEnd - _xAxis.LinearizedStart,
            Y = _yAxis.LinearizedStart,
            SizeY = _yAxis.LinearizedEnd - _yAxis.LinearizedStart,
            Z = _zAxis.LinearizedStart,
            SizeZ = _zAxis.LinearizedEnd - _zAxis.LinearizedStart
        };
    }

    private static Interval GetCommonInterval(IAxisModel axisModel, double lowerBoundOfTraces, double upperBoundOfTraces)
    {
        Interval result;
        if (axisModel != null)
        {
            if (HasValidUserDefinedValue(axisModel.StartExpression))
            {
                result.Lower = axisModel.Start;
            }
            else if (double.IsNaN(lowerBoundOfTraces) || double.IsInfinity(lowerBoundOfTraces))
            {
                result.Lower = axisModel.StartDefault;
            }
            else
            {
                result.Lower = lowerBoundOfTraces;
            }
            if (HasValidUserDefinedValue(axisModel.EndExpression))
            {
                result.Upper = axisModel.End;
            }
            else if (double.IsNaN(upperBoundOfTraces) || double.IsInfinity(upperBoundOfTraces))
            {
                result.Upper = axisModel.EndDefault;
            }
            else
            {
                result.Upper = upperBoundOfTraces;
            }
        }
        else
        {
            result.Lower = lowerBoundOfTraces;
            result.Upper = upperBoundOfTraces;
        }
        if (result.Upper <= result.Lower)
        {
            result.Upper = result.Lower;
        }
        return result;
    }

    private static bool HasValidUserDefinedValue(IAxisLimitEditor axisLimitEditor)
    {
        if (axisLimitEditor != null && !axisLimitEditor.IsDefaultValue)
        {
            return axisLimitEditor.IsValueValid;
        }
        return false;
    }

    private void ComputeTotalTracesCalculationStatus()
    {
        IsCalculating = _traces.Any(trace => trace.CalculatingStatus == CalculatingStatus.Calculating);
    }

    private void FireTraceInserted(IPlotTraceModel3D trace, int index)
    {
        if (TraceInserted != null)
        {
            TraceInserted(trace, index);
        }
    }

    private void FireTraceRemoved(IPlotTraceModel3D trace)
    {
        if (TraceRemoved != null)
        {
            TraceRemoved(trace);
        }
    }

    public void Dispose()
    {
        for (int i = _traces.Count - 1; i >= 0; i--)
        {
            RemoveTrace(_traces[i]);
        }
        XAxis = null;
        YAxis = null;
        ZAxis = null;
    }

    public override bool SetDataObject(IDeS11NProvider de11NProvider, plotType dataObject, IResultManager resultManager)
    {
        IsDeserializing = true;
        Plot3DType plot3D = dataObject.Item as Plot3DType;
        if (plot3D == null)
        {
            throw new SerializationException("3d plot element was not found");
        }
        ShowAxisExpressions = dataObject.showaxisexpressions;
        BackgroundTypeE backgroundType;
        if (EnumHelper.TryParse(dataObject.backgroundtype.ToString(), out backgroundType, new EnumHelper.EnumHelperSettings { IgnoreCase = true, AssertOnParseFailure = true }))
        {
            PlotBackgroundType = backgroundType;
        }
        CameraType3D cameraType;
        EnumHelper.TryParse(plot3D.CameraType.ToString(), out cameraType, new EnumHelper.EnumHelperSettings { IgnoreCase = true, AssertOnParseFailure = true });
        PlotCameraType = cameraType;
        axes3Type axes = plot3D.axes;
        if (de11NProvider != null)
        {
            XmlElement axesElement = de11NProvider.XmlContentDocument.CreateElement("axes", de11NProvider.NameSpaceManager.DefaultNamespace);
            axesElement.AppendChild(de11NProvider.XmlContentDocument.ImportNode(plot3D.axes.xAxisRaw, deep: true));
            axesElement.AppendChild(de11NProvider.XmlContentDocument.ImportNode(plot3D.axes.yAxisRaw, deep: true));
            axesElement.AppendChild(de11NProvider.XmlContentDocument.ImportNode(plot3D.axes.zAxisRaw, deep: true));
            using (XmlNodeReader reader = new XmlNodeReader(axesElement))
            {
                axes = axes3Type.XmlSerializer.Deserialize(reader) as axes3Type;
            }
        }
        if (DebugTools.AssertNotNull(axes, null, Array.Empty<object>()).Passed)
        {
            XAxis.SetDataObject(axes.xAxis, resultManager);
            YAxis.SetDataObject(axes.yAxis, resultManager);
            ZAxis.SetDataObject(axes.zAxis, resultManager);
        }
        if (plot3D.plotEquations.Length != plot3D.traces.Length)
        {
            throw new InvalidEnumArgumentException("traces and equations count are not match");
        }
        int equationCount = plot3D.plotEquations.Count();
        for (int i = _equationListModel3D.Count; i < equationCount; i++)
        {
            AddNewEquation(i, i - 1);
        }
        for (int j = 0; j < equationCount; j++)
        {
            _equationListModel3D[j].SetDataObject(plot3D.plotEquations[j]);
            _traces[j].SetDataObject(plot3D.traces[j], resultManager);
        }
        MatrixOfDoubles cameraTransformMatrix = plot3D.CameraTransformMatrix;
        if (cameraTransformMatrix != null)
        {
            double[] cells = cameraTransformMatrix.Cells;
            if (cameraTransformMatrix.Rows == 4.ToString() && cameraTransformMatrix.Columns == 4.ToString() && cells != null && cells.Length == 16)
            {
                Matrix3D cameraMatrix = new Matrix3D(cells[0], cells[1], cells[2], cells[3], cells[4], cells[5], cells[6], cells[7], cells[8], cells[9], cells[10], cells[11], cells[12], cells[13], cells[14], cells[15]);
                CameraTransform = new MatrixTransform3D(cameraMatrix);
            }
            else
            {
                DebugTools.DevAssert(false, null, Array.Empty<object>());
            }
        }
        GraphSizeDataObject = plot3D.graphsize;
        IsDeserializing = false;
        return dataObject.disablecalc;
    }

    public override plotType GetDataObject(IS11NProvider s11NProvider, IResultManager resultManager, bool hideFromCalculation)
    {
        axes3Type axes = new axes3Type
        {
            xAxis = XAxis.GetDataObject(resultManager) as xAxis,
            yAxis = YAxis.GetDataObject(resultManager) as yAxis,
            zAxis = ZAxis.GetDataObject(resultManager) as zAxis
        };
        Matrix3D cameraMatrix = CameraTransform.Value;
        MatrixOfDoubles cameraTransformMatrix = new MatrixOfDoubles
        {
            Rows = 4.ToString(),
            Columns = 4.ToString(),
            Cells = new double[]
            {
                cameraMatrix.M11, cameraMatrix.M12, cameraMatrix.M13, cameraMatrix.M14,
                cameraMatrix.M21, cameraMatrix.M22, cameraMatrix.M23, cameraMatrix.M24,
                cameraMatrix.M31, cameraMatrix.M32, cameraMatrix.M33, cameraMatrix.M34,
                cameraMatrix.OffsetX, cameraMatrix.OffsetY, cameraMatrix.OffsetZ, cameraMatrix.M44
            }
        };
        if (s11NProvider != null)
        {
            XmlElement axesElement = s11NProvider.XmlContentDocument.CreateElement("axes", s11NProvider.NameSpaceManager.DefaultNamespace);
            using (XmlNodeWriter writer = new XmlNodeWriter(axesElement))
            {
                axes3Type.XmlSerializer.Serialize(writer, axes);
            }
            axes.xAxisRaw = axesElement.LastChild.SelectSingleNode(XmlQualifiedName.ToString(xmlWorksheetNodeNames.xAxis, "ws"), s11NProvider.NameSpaceManager);
            axes.yAxisRaw = axesElement.LastChild.SelectSingleNode(XmlQualifiedName.ToString(xmlWorksheetNodeNames.yAxis, "ws"), s11NProvider.NameSpaceManager);
            axes.zAxisRaw = axesElement.LastChild.SelectSingleNode(XmlQualifiedName.ToString(xmlWorksheetNodeNames.zAxis, "ws"), s11NProvider.NameSpaceManager);
        }
        Plot3DTypeCameraType cameraType;
        EnumHelper.TryParse(PlotCameraType.ToString(), out cameraType, new EnumHelper.EnumHelperSettings { IgnoreCase = true, AssertOnParseFailure = true });
        Plot3DType plot3D = new Plot3DType
        {
            traces = _traces.Collect(trace => trace.GetDataObject(resultManager)).ToArray(),
            axes = axes,
            plotEquations = _equationListModel3D.GetDataObject(resultManager),
            CameraTransformMatrix = cameraTransformMatrix,
            CameraType = cameraType,
            graphsize = GraphSizeDataObject
        };
        BackgroundType backgroundType;
        EnumHelper.TryParse(PlotBackgroundType.ToString(), out backgroundType, new EnumHelper.EnumHelperSettings { IgnoreCase = true, AssertOnParseFailure = true });
        return new plotType
        {
            Item = plot3D,
            showaxisexpressions = ShowAxisExpressions,
            backgroundtype = backgroundType,
            disablecalc = hideFromCalculation
        };
    }

    internal virtual IPlotEquationModel3D CreateEquationModel()
    {
    return new PlotEquationModel3D();
    }

    internal virtual IPlotTraceModel3D CreateTraceModel(IPlotEquationModel3D plotEquationModel)
    {
    return new PlotTraceModel3D(plotEquationModel)
    {
        Contains = Contains
    };
    }

    public IPlotEquationModel3D AddNewEquation(int index, int previousIndex)
    {
    IPlotEquationModel3D plotEquationModel3D = CreateEquationModel();
    IPlotTraceModel3D trace = CreateTraceModel(plotEquationModel3D);
    plotEquationModel3D.Trace = trace;
    return AddEquation(plotEquationModel3D, index, previousIndex);
    }

    private bool Contains(double xCordinate, double yCoordinate, double zCoordinate)
    {
    if (_xAxis.Contains(xCordinate) && _yAxis.Contains(yCoordinate))
    {
        return _zAxis.Contains(zCoordinate);
    }
    return false;
    }

    public IPlotEquationModel3D AddEquation(IPlotEquationModel3D equationModel, int index, int previousIndex)
    {
    if (DebugTools.AssertNotNull(equationModel, null).Failed)
    {
        return null;
    }
    CheckAndCorrectIndicesForAddOperation(ref index, ref previousIndex, _equationListModel3D);
    _equationListModel3D.Insert(index, equationModel);
    FireEquationAdded(index, previousIndex, equationModel);
    InsertTrace(index, equationModel.Trace);
    return equationModel;
    }

    private void InsertTrace(int index, IPlotTraceModel3D trace)
    {
    trace.PropertyChanged += TracePropertyChanged;
    trace.Changed += OnChanged;
    trace.PlotCalculatableError += TracePlotCalculatableError;
    _traces.Insert(index, trace);
    trace.SetUserDefinedLimits(_xStart, _xEnd, _yStart, _yEnd, _zStart, _zEnd, out var _);
    ComputeTotalTracesSynchronizationStatus();
    FireTraceInserted(trace, index);
    }

    private void FireEquationAdded(int index, int previousindex, IPlotEquationModel3D plotEquationModel)
    {
    if (EquationAdded != null)
    {
        EquationAdded(index, previousindex, plotEquationModel);
    }
    }

    public IPlotEquationModel3D RemoveEquation(IPlotEquation equation, int deletedItemIndex, int previousItemIndex, Direction direction)
    {
    if (DebugTools.DevAssert(ConditionsAreValidForDeleteOperation(deletedItemIndex, previousItemIndex, _equationListModel3D), "Equation list should be non empty").Failed)
    {
        return null;
    }
    CheckAndCorrectDirection(ref direction);
    IPlotEquationModel3D plotEquationModel3D = _equationListModel3D[deletedItemIndex];
    DebugTools.DevAssert(plotEquationModel3D.EquationProxy == equation, null);
    _equationListModel3D.RemoveAt(deletedItemIndex);
    RemoveTrace(plotEquationModel3D.Trace);
    FireEquationRemoved(deletedItemIndex, previousItemIndex, direction);
    return plotEquationModel3D;
    }

    private void FireEquationRemoved(int deletedItemIndex, int priviousItemIndex, Direction direction)
    {
    if (EquationRemoved != null)
    {
        EquationRemoved(deletedItemIndex, priviousItemIndex, direction);
    }
    }

    private static void CheckAndCorrectDirection(ref Direction direction)
    {
    if (DebugTools.DevAssert(direction == Direction.Left || direction == Direction.Right || direction == Direction.Indeterminate, "Direction should be valid").Failed)
    {
        direction = Direction.Left;
    }
    }

    private static bool ConditionsAreValidForDeleteOperation(int index, int previousIndex, IEquationListModel3D list)
    {
    bool isEmpty = list.Count == 0;
    bool previousIndexInRange = 0 <= previousIndex && previousIndex < list.Count;
    bool indexInRange = ((previousIndex <= index && index < list.Count) & previousIndexInRange) && Math.Abs(index - previousIndex) <= 1;
    return !isEmpty & indexInRange;
    }

    private static bool IndicesAreValidForAddOperation(int index, int previousIndex, IEquationListModel3D list)
    {
    bool isEmpty = list.Count == 0;
    bool isStart = index == 0 && previousIndex == 0;
    bool previousIndexInRange = 0 <= previousIndex && previousIndex < list.Count;
    bool indexInRange = ((previousIndex <= index && index <= list.Count) & previousIndexInRange) && Math.Abs(index - previousIndex) <= 1;
    if (!(isEmpty & isStart))
    {
        return !isEmpty & indexInRange;
    }
    return true;
    }

    private void CheckAndCorrectIndicesForAddOperation(ref int index, ref int previousIndex, IEquationListModel3D list)
    {
    if (DebugTools.DevAssert(IndicesAreValidForAddOperation(index, previousIndex, _equationListModel3D), "Equation index Value should be valid").Failed)
    {
        index = list.Count;
        previousIndex = Math.Max(list.Count - 1, 0);
    }
    }

    public PlotModel3D() { }

}
