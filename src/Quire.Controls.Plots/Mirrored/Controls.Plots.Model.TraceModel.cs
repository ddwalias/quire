#nullable disable
#pragma warning disable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Xml;
using System.Windows;
using System.Windows.Media;
using Quire;
using Quire.Calculation.Core;
using Quire.Calculation.Core.Trace2DResults;
using Quire.Controls.Core;
using Quire.Controls.Plots.Presenter;
using Quire.Undo;
using Quire.Wpf;
using Quire.Xml;

namespace Quire.Controls.Plots.Model;

internal partial class TraceModel
{
    public bool IsUsingDensityVisualization
    {
        get
        {
            if (AreDensityPointsSupported)
            {
                if (!ForcedToDensityVisualization)
                {
                    if (RestrictedToDensityPointsOrSolidLine)
                    {
                        return LineStyle == LineStyle.None;
                    }
                    return false;
                }
                return true;
            }
            return false;
        }
    }

    public bool AreDensityPointsSupported => PlotType != PlotType.Polar;

    public bool RestrictedToDensityPointsOrSolidLine
    {
        get
        {
            int finalNumberOfDataPointsToRender = FinalNumberOfDataPointsToRender;
            if (ControlSettings.Instance.MinPointsForDensity <= finalNumberOfDataPointsToRender)
            {
                return finalNumberOfDataPointsToRender < ControlSettings.Instance.MinPointsForForceDensity;
            }
            return false;
        }
    }

    public bool ForcedToDensityVisualization
    {
        get
        {
            if (!ImageRendererModel.HasCachedBitmap)
            {
                return FinalNumberOfDataPointsToRender >= ControlSettings.Instance.MinPointsForForceDensity;
            }
            return true;
        }
    }

    internal TraceModel(global::Quire.Controls.Plots.Presenter.PlotType plotType, global::Quire.Controls.Plots.Presenter.IEquationItem rangeEquationItem, global::Quire.Controls.Plots.Presenter.IEquationItem resultEquationItem, global::Quire.Controls.Plots.Presenter.IAxisModel rangeAxisModel, global::Quire.Controls.Plots.Presenter.IAxisModel resultAxisModel, global::System.Windows.Size viewPortDpi)
    {
        PlotType = plotType;
        _converter = new Trace2DResultConverter(new PlotConverterHelper(this));
        ImageRendererModel = new TraceImageRendererModel(viewPortDpi);
        NumberOfPoints = 500;
        SetEquationWithoutCommit(AxesIndex.Range, rangeEquationItem);
        SetEquationWithoutCommit(AxesIndex.Result, resultEquationItem);
        if (rangeAxisModel != null)
        {
            _axes[0] = rangeAxisModel;
            rangeAxisModel.ScalingChanged += AxesScalingChanged;
            rangeAxisModel.RangeChanged += AxisModelRangeChanged;
        }
        if (resultAxisModel != null)
        {
            _axes[1] = resultAxisModel;
            resultAxisModel.ScalingChanged += AxesScalingChanged;
            resultAxisModel.RangeChanged += AxisModelRangeChanged;
        }
        _analyzedData.SetDefaults();
        TopLeft = new Point(double.NaN, double.NaN);
        BottomRight = new Point(double.NaN, double.NaN);
        _plottingPointsFilter = new PlottingPointsFilter(null, Containes, TraceTypeIsLinearAndAxesScalingIsLinear())
        {
            FilteredPlottingPointsChanged = OnPlottingPointsChanged
        };
    }

    private void AxisModelRangeChanged()
    {
        if (IsUsingDensityVisualization)
        {
            ImageRendererModel.BeginInit();
            ImageRendererModel.DataRange = DataRange;
            ImageRendererModel.EndInit();
        }
        _plottingPointsFilter.PlottingPoints = _analyzedData.PointsCollection != null ? new PointCollection(_analyzedData.PointsCollection) : null;
    }

    public void ResultAxisLimitValueChanged()
    {
        SetAnalyzedData();
    }

    private void UpdateFilteringAllowed()
    {
        _plottingPointsFilter.FilteringAllowed = TraceTypeIsLinearAndAxesScalingIsLinear();
    }

    private void UpdateIsTypeDefault(bool forceUpdate = false)
    {
        if (ResultValid | forceUpdate)
        {
            _isTypeDefault = (_analyzedData.HasMoreThanOneColumn && Type == TraceType.Waterfall) || (!_analyzedData.HasMoreThanOneColumn && Type == TraceType.Lines);
        }
        else
        {
            ResetIsTypeDefault();
        }
    }

    private void SetDefaultType()
    {
        if (!_isTypeDefault.HasValue)
        {
            UpdateIsTypeDefault(forceUpdate: true);
        }
        if (_isTypeDefault.HasValue && _isTypeDefault.Value)
        {
            SetTypeImpl(_analyzedData.HasMoreThanOneColumn ? TraceType.Waterfall : TraceType.Lines, callStyleChanged: true);
        }
    }

    private void AxesScalingChanged(AxisScaling scaling)
    {
        UpdateFilteringAllowed();
        SetAnalyzedData();
    }

    public void RangeAxisLimitValueChanged()
    {
        Commit();
    }

    public bool ResultValid
    {
        get
        {
            return _resultValid;
        }
        set
        {
            _resultValid = value;
            FireResultValidChanged(_resultValid);
        }
    }

    public bool ContainsEmptyEquation
    {
        get
        {
            if (!GetEquation(AxesIndex.Range).IsPlotEquationEmpty)
            {
                return GetEquation(AxesIndex.Result).IsPlotEquationEmpty;
            }
            return true;
        }
    }

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.Model.TraceModel+PlottingPointsForDisplay, Ptc.Controls.Plots")]
    private partial class PlottingPointsForDisplay
    {
        private readonly global::System.Windows.Media.PointCollection _filteredPoints;
        private readonly global::System.Windows.Media.PointCollection _viewPoints;

        public PointCollection ViewPoints => _viewPoints;
        internal PlottingPointsForDisplay(PointCollection filteredPoints, PointCollection viewPoints)
        {
            if (DebugTools.DevAssert((_filteredPoints == null && _viewPoints == null) || (_filteredPoints != null && _viewPoints != null && _filteredPoints.Count == _viewPoints.Count), null).Passed)
            {
                _filteredPoints = filteredPoints;
                _viewPoints = viewPoints;
            }
        }
        internal double GetClosestPlottingCoordinateOnRangeAxis(double value, double threshold)
        {
            double result = double.NaN;
            if (_filteredPoints != null)
            {
                double closestDistance = double.MaxValue;
                foreach (Point filteredPoint in _filteredPoints)
                {
                    double distance = Math.Abs(filteredPoint.X - value);

                    if (distance < threshold && distance < closestDistance)
                    {
                        closestDistance = distance;
                        result = filteredPoint.X;
                    }
                }
            }
            return result;
        }
        internal List<Point> GetGraphPointsForPlottingCoordinateOnRangeAxis(double value)
        {
            List<Point> list = new List<Point>();
            if (!double.IsNaN(value) && _filteredPoints != null && _viewPoints != null)
            {
                for (int i = 0; i < _filteredPoints.Count; i++)
                {
                    Point point = _filteredPoints[i];
                    if (point.X == value)
                    {
                        point = _viewPoints[i];
                        if (point.Y.IsValid())
                        {
                            list.Add(_viewPoints[i]);
                        }
                    }
                }
            }
            return list;
        }
    }

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.Model.TraceModel+TraceAnalyzedData, Ptc.Controls.Plots")]
    private partial struct TraceAnalyzedData
    {
        public global::System.Windows.Media.PointCollection PointsCollection;
        public string[] XLabels;
        public string[] YLabels;
        public global::Quire.Controls.Plots.Model.TraceModel.TraceAnalyzedData.RectBoundPoints RectPoints;
        public global::System.Collections.Generic.IList<global::Quire.Calculation.Core.Unit> RangeUnits;
        public global::System.Collections.Generic.IList<global::Quire.Calculation.Core.Unit> ResultUnits;
        [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.Model.TraceModel+TraceAnalyzedData+RectBoundPoints, Ptc.Controls.Plots")]
        internal partial struct RectBoundPoints
        {
            public double Top;
            public double Left;
            public double Bottom;
            public double Right;
        }

        public bool HasMoreThanOneColumn { get; set; }
        public void SetDefaults()
        {
            PointsCollection = null;
            XLabels = null;
            YLabels = null;
            RectPoints.Top = (RectPoints.Left = (RectPoints.Right = (RectPoints.Bottom = double.NaN)));
            RangeUnits = null;
            ResultUnits = null;
        }
    }

    private readonly global::Quire.Controls.Plots.Model.PlottingPointsFilter _plottingPointsFilter;

    private global::Quire.Controls.Plots.Model.TraceModel.PlottingPointsForDisplay _plottingPointsForDisplay;

    private global::Quire.Controls.Plots.Model.TraceModel.TraceAnalyzedData _analyzedData;

    private readonly global::Quire.Calculation.Core.Trace2DResults.Trace2DResultConverter _converter;

    private const double EffectsMargin = 0.25d;

    private static readonly double[] _effectsTickPattern = new double[3] { 0.25, 0.25, 0.5 };

    private readonly global::Quire.Controls.Plots.Presenter.IAxisModel[] _axes = new global::Quire.Controls.Plots.Presenter.IAxisModel[2];

    private readonly global::Quire.Controls.Plots.Presenter.IEquationItem[] _equations = new global::Quire.Controls.Plots.Presenter.IEquationItem[2];

    private global::Quire.Calculation.Core.Trace2DResults.TraceType _type;

    private bool _isCommitted;

    private global::System.Nullable<bool> _isTypeDefault = true;

    private bool _resultValid;

    public double? MinPositiveX => MinPlottingPointCoordinate(point => point.X > 0 ? point.X : null);

    private double? MinPlottingPointCoordinate(Func<Point, double?> selector)
    {
        if (_plottingPointsFilter.PlottingPoints == null)
        {
            return null;
        }
        return _plottingPointsFilter.PlottingPoints.Select(selector).Min();
    }

    public double? MinPositiveY => MinPlottingPointCoordinate(point => point.Y > 0 ? point.Y : null);

    protected override void OnTraceEquationSExpressionChanged()
    {
        base.OnTraceEquationSExpressionChanged();
        SetIsCommitted(value: false);
    }

    private void FireIsTraceCommitted(bool isTraceCommitted)
    {
        if (IsTraceCommittedChanged != null)
        {
            IsTraceCommittedChanged(isTraceCommitted);
        }
    }

    private void EquationControlRequestEvaluation()
    {
        Commit();
    }

    private static void CalculateRadialRange(IEnumerable<Point> points, out double min, out double max)
    {
        min = double.PositiveInfinity;
        max = double.NegativeInfinity;
        foreach (Point point in points)
        {
            if (!double.IsNaN(point.Y))
            {
                min = Math.Min(min, point.Y);
                max = Math.Max(max, point.Y);
            }
        }
    }

    private PointCollection CalculateRadialTransformByOffset(PointCollection points)
    {
        if (points == null)
        {
            return null;
        }
        double radialPointsStart = _axes[1].GetRadialPointsStart();
        PointCollection pointCollection = new PointCollection();
        foreach (Point point in points)
        {
            if (!point.Y.IsValid() || (_axes[1].StartExpression.IsValueValid && point.Y < radialPointsStart))
            {
                pointCollection.Add(PointExtension.NaN);
            }
            else
            {
                pointCollection.Add(new Point(point.X, point.Y - radialPointsStart));
            }
        }
        return pointCollection;
    }

    private PointCollection CalculatePolarTransformPoints(PointCollection points)
    {
        if (points == null || _axes[1] == null)
        {
            return null;
        }
        PointCollection pointCollection = new PointCollection();
        foreach (Point point in points)
        {
            if (point.X.IsValid() && point.Y.IsValid())
            {
                double x = point.Y * Math.Cos(point.X);
                double y = point.Y * Math.Sin(point.X);
                pointCollection.Add(new Point(x, y));
            }
            else
            {
                pointCollection.Add(PointExtension.NaN);
            }
        }
        return pointCollection;
    }

    private PointCollection CalculateLogTransformPoints(IEnumerable<Point> points)
    {
        if (points == null)
        {
            return null;
        }
        PointCollection pointCollection = new PointCollection();
        foreach (Point point in points)
        {
            double x = point.X;
            double y = point.Y;
            if (_axes[0].Scaling == AxisScaling.Logarithmic)
            {
                x = ((x <= 0.0) ? double.NaN : Math.Log10(x));
            }
            if (_axes[1].Scaling == AxisScaling.Logarithmic)
            {
                y = ((y <= 0.0) ? double.NaN : Math.Log10(y));
            }
            pointCollection.Add(new Point(x, y));
        }
        return pointCollection;
    }

    public IAxisModel GetAxis(AxesIndex axis)
    {
        return _axes[(int)axis];
    }

    public IPlotEquation GetEquation(AxesIndex axis)
    {
        return _equations[(int)axis].Equation;
    }

    public void SetEquation(AxesIndex axis, IEquationItem equationItem)
    {
        SetEquationWithoutCommit(axis, equationItem);
        SetIsCommitted(value: false);
        if (SynchronizationStatus == SynchronizationStatus.Synchronized)
        {
            CommitIfEquationsNotEmpty();
        }
    }

    private void SetEquationWithoutCommit(AxesIndex axis, IEquationItem equationItem)
    {
        DetachAxisEquationEventHandlers(_equations[(int)axis]);
        _equations[(int)axis] = equationItem;
        AttachAxisEquationEventHandlers(_equations[(int)axis]);
    }

    private void AttachAxisEquationEventHandlers(IEquationItem equationItem)
    {
        if (equationItem != null)
        {
            IPlotEquation equation = equationItem.Equation;
            equation.RequestEvaluation += EquationControlRequestEvaluation;
            AttachOnTraceEquationSExpressionChanged(equation);
        }
    }

    private void DetachAxisEquationEventHandlers(IEquationItem equationItem)
    {
        if (equationItem != null)
        {
            IPlotEquation equation = equationItem.Equation;
            DetachOnTraceEquationSExpressionChanged(equation);
            equation.RequestEvaluation -= EquationControlRequestEvaluation;
            ClearEquationError(equation.Expression);
            ClearEquationError(equation.ScalingEquation);
        }
    }

    private void CommitIfEquationsNotEmpty()
    {
        if (!ContainsEmptyEquation)
        {
            Commit();
        }
    }

    public void RecalculateResultOnPlotTypeChange()
    {
        ResultManager.DispatchResult(this);
    }

    public event global::System.Action<bool> ResultValidChanged;

    public event global::System.Action ValidateTraceVsPlotType;

    public event global::System.Action PlottingPointsChanged;

    public event global::System.Action<global::Quire.Controls.Plots.Presenter.ITraceModel> AnalyzedDataChanged;

    public event global::System.Action StyleChanged;

    public event global::System.Action<bool> IsTraceCommittedChanged;

    private void SetPlottingPoints(PointCollection value)
    {
        _plottingPointsFilter.PlottingPoints = value;
    }

    public void UpdatePlottingPointsForDisplay()
    {
        PointCollection points = _plottingPointsFilter.FilteredPointsCollection;
        WpfUtils.DoWork(() =>
        {
            if (_axes[0].Scaling == AxisScaling.Logarithmic || _axes[1].Scaling == AxisScaling.Logarithmic)
            {
                points = CalculateLogTransformPoints(points);
            }
            if (PlotType == PlotType.Polar)
            {
                points = CalculateRadialTransformByOffset(points);
                points = CalculatePolarTransformPoints(points);
            }
        });
        DebugTools.DevAssert(points.Count == PlottingPointsCount, null);
        _plottingPointsForDisplay = new PlottingPointsForDisplay(_plottingPointsFilter.FilteredPointsCollection, points);
    }

    public PointCollection GetPlottingPointsForDisplay()
    {
        return _plottingPointsForDisplay.ViewPoints;
    }

    private int PlottingPointsCount
    {
        get
        {
            if (_plottingPointsFilter == null || _plottingPointsFilter.FilteredPointsCollection == null)
            {
                return 0;
            }
            return _plottingPointsFilter.FilteredPointsCollection.Count;
        }
    }

    private int FinalNumberOfDataPointsToRender
    {
        get
        {
            if (_plottingPointsFilter == null || _plottingPointsFilter.FilteredPointsCollection == null)
            {
                return 0;
            }
            return _plottingPointsFilter.NotNullPointsCount;
        }
    }

    private bool TraceTypeIsLinearAndAxesScalingIsLinear()
    {
        return Type == TraceType.Lines;
    }

    private bool Containes(Point arg)
    {
        if (RangeAxisModel.Contains(arg.X))
        {
            return ResultAxisModel.Contains(arg.Y);
        }
        return false;
    }

    public ITraceImageRendererModel ImageRendererModel { get; private set; }

    public List<Point> GetGraphPointsForPlottingCoordinateOnRangeAxis(double rangeAxisValue)
    {
        if (!DebugTools.AssertNotNull(_plottingPointsForDisplay, null).Passed)
        {
            return new List<Point>();
        }
        return _plottingPointsForDisplay.GetGraphPointsForPlottingCoordinateOnRangeAxis(rangeAxisValue);
    }

    public double GetClosestPlottingCoordinateOnRangeAxis(double value, double threshold)
    {
        if (!DebugTools.AssertNotNull(_plottingPointsForDisplay, null).Passed)
        {
            return double.NaN;
        }
        return _plottingPointsForDisplay.GetClosestPlottingCoordinateOnRangeAxis(value, threshold);
    }

    public PlotType PlotType { get; private set; }

    public Point TopLeft { get; private set; }

    public Point BottomRight { get; private set; }

    public Color Color
    {
        get
        {
            return _color;
        }
        set
        {
            _color = value;
            ImageRendererModel.StyleOwner.Color = _color;
        }
    }

    public TraceSymbol Symbol { get; set; }

    public double SymbolWeight { get; set; }

    public double SymbolFrequency { get; set; }

    private global::Quire.Controls.Plots.Presenter.LineStyle _lineStyle;

    private static readonly global::Quire.Interval _angularRange = new Interval
    {
        Lower = 0.0,
        Upper = Math.PI * 2.0
    };

    public LineStyle LineStyle
    {
        get
        {
            return _lineStyle;
        }
        set
        {
            if (value == _lineStyle)
            {
                return;
            }
            bool wasUsingDensityVisualization = IsUsingDensityVisualization;
            _lineStyle = value;
            bool isUsingDensityVisualization = IsUsingDensityVisualization;
            if (wasUsingDensityVisualization != isUsingDensityVisualization)
            {
                UpdateImageRendererModel();
            }
        }
    }

    public double LineWeight { get; set; }

    public string Label { get; set; }

    public TraceType Type
    {
        get
        {
            return _type;
        }
        set
        {
            if (_type != value)
            {
                SetTypeImpl(value);
                UpdateIsTypeDefault();
                ClearPoints();
                InvalidateEngineResult();
                Commit();
            }
        }
    }

    private void SetTypeImpl(TraceType type, bool callStyleChanged = false)
    {
        callStyleChanged |= _type != type;
        _type = type;
        UpdateFilteringAllowed();
        if (callStyleChanged)
        {
            FireStyleChanged();
        }
    }

    public bool XIsDiscrete { get; private set; }

    public bool YIsDiscrete { get; private set; }

    public XmlNode RegionXmlNode
    {
        get
        {
            XmlDocument xmlDocument = new XmlDocument();
            string namespaceURI = XmlWorksheetData.McdxNameSpaceManager.LookupNamespace(string.Empty);
            XmlElement xmlElement = xmlDocument.CreateElement("trace", namespaceURI);
            XmlElement xmlElement2 = xmlDocument.CreateElement("traceStyle", namespaceURI);
            xmlElement.AppendChild(xmlElement2);
            xmlElement2.AppendChild(xmlDocument.CreateTextNode(Type.ToString().ToLower()));
            xmlElement2.SetAttribute("color", Color.ToString(CultureInfo.InvariantCulture));
            xmlElement2.SetAttribute("symbol", Symbol.ToString());
            xmlElement2.SetAttribute("line-weight", LineWeight.ToString(CultureInfo.InvariantCulture));
            xmlElement2.SetAttribute("line-style", LineStyle.ToString());
            if (IsNumOfPointsMutable)
            {
                xmlElement.SetAttribute("num-of-points", NumberOfPoints.ToString(CultureInfo.InvariantCulture));
            }
            ResultManager.Instance.CreateResultRef(xmlElement, this);
            return xmlElement;
        }
        set
        {
            XmlNode regionNode = value;
            if (regionNode == null)
            {
                throw new ArgumentNullException("value");
            }
            XmlNamespaceManager mcdxNameSpaceManager = XmlWorksheetData.McdxNameSpaceManager;
            XmlNode xmlNode = regionNode.SelectSingleNode("ws:traceStyle", mcdxNameSpaceManager);
            XmlNode xmlNode2 = xmlNode.Attributes["color"];
            Color = TraceColorTable.parseColor(xmlNode2.Value);
            XmlNode xmlNode3 = xmlNode.Attributes["symbol"];
            Symbol = (TraceSymbol)Enum.Parse(typeof(TraceSymbol), xmlNode3.Value);
            XmlNode xmlNode4 = xmlNode.Attributes["line-weight"];
            LineWeight = xmlNode4 != null ? double.Parse(xmlNode4.Value, CultureInfo.InvariantCulture) : 1.0;
            XmlNode xmlNode5 = xmlNode.Attributes["line-style"];
            if (xmlNode5 != null && xmlNode5.Value == "None")
            {
                LineStyle = LineStyle.None;
            }
            else
            {
                LineStyle = xmlNode5 != null ? (LineStyle)Enum.Parse(typeof(LineStyle), xmlNode5.Value) : LineStyle.Solid;
            }
            DebugTools.DevAssert(LineStyle != LineStyle.None || Symbol != TraceSymbol.none, "Illegal trace style: Line-Style and Symbol are both None");
            Type = (TraceType)Enum.Parse(typeof(TraceType), xmlNode.InnerText, ignoreCase: true);
            XmlNode xmlNode6 = regionNode.Attributes["num-of-points"];
            if (xmlNode6 != null)
            {
                NumberOfPoints = int.Parse(xmlNode6.Value, CultureInfo.InvariantCulture);
            }
            SetIsCommitted(value: true);
            ResetIsTypeDefault();
            ResultManager.Instance.UpdateResultRef(regionNode, this);
            FireStyleChanged();
        }
    }

    protected override void OnPlotCalculatableError(EngineErrorEventArgs args)
    {
        base.OnPlotCalculatableError(args);
        IsNumOfPointsMutable = false;
        if (args.EngineError != null)
        {
            ClearPoints();
        }
    }

    private void FireResultValidChanged(bool resultValid)
    {
        if (ResultValidChanged != null)
        {
            ResultValidChanged(resultValid);
        }
    }

    private void OnPlottingPointsChanged()
    {
        UpdatePlottingPointsForDisplay();
        UpdateImageRendererModel();
        if (PlottingPointsChanged != null)
        {
            PlottingPointsChanged();
        }
    }

    private void UpdateImageRendererModel()
    {
        if (IsUsingDensityVisualization)
        {
            ImageRendererModel.BeginInit();
            ImageRendererModel.DataPoints = GetPlottingPointsForDisplay();
            ImageRendererModel.DataRange = DataRange;
            ImageRendererModel.EndInit();
        }
        else
        {
            ImageRendererModel.StopRendering();
        }
    }

    private Rect DataRange
    {
        get
        {
            Rect result;
            if (PlotType.Polar == PlotType)
            {
                double num = ResultAxisModel.LinearizedEnd - ResultAxisModel.LinearizedStart;
                result = new Rect(-num, -num, 2.0 * num, 2.0 * num);
            }
            else
            {
                result = new Rect(RangeAxisModel.LinearizedStart, ResultAxisModel.LinearizedStart, RangeAxisModel.LinearizedEnd - RangeAxisModel.LinearizedStart, ResultAxisModel.LinearizedEnd - ResultAxisModel.LinearizedStart);
            }
            return result;
        }
    }

    private void FireAnalyzedDataChanged()
    {
        Action<ITraceModel> handler = AnalyzedDataChanged;
        if (handler != null)
        {
            handler(this);
        }
    }

    private void FireValidateTraceVsPlotType()
    {
        if (ValidateTraceVsPlotType != null)
        {
            ValidateTraceVsPlotType();
        }
    }

    private void FireStyleChanged()
    {
        if (StyleChanged != null)
        {
            StyleChanged();
        }
    }

    public override string Rl
    {
        get
        {
            ClearNodeHandleMapper();
            string rangeScaling = GetxyplotScalingRl(AxesIndex.Range);
            string resultScaling = GetxyplotScalingRl(AxesIndex.Result);
            string expRl = GetExpRl(AxesIndex.Range);
            string expRl2 = GetExpRl(AxesIndex.Result);
            Interval parameterRange = GetParameterRange();
            bool hasEquations = _equations[0] != null && _equations[1] != null;
            string plotFunction = PlotType == PlotType.XY ? "xyplot2" : "polar_plot";
            if (!hasEquations)
            {
                return "-PLACEHOLDER";
            }
            CultureInfo invariantCulture = CultureInfo.InvariantCulture;
            return string.Format(invariantCulture, "(eval (numeric ({0} {1} {2} {3} {4} (op_scale {5} {3}) (op_scale {6} {3}) {7})))", plotFunction, expRl, expRl2, rangeScaling, resultScaling, parameterRange.Lower, parameterRange.Upper, NumberOfPoints - 1);
        }
    }

    private Interval GetParameterRange()
    {
        IAxisModel rangeAxisModel = RangeAxisModel;
        if (rangeAxisModel.Type != AxesType.Angular)
        {
            return new Interval
            {
                Lower = GetXAxisLimitEditorValue(rangeAxisModel.StartExpression, rangeAxisModel.StartDefault),
                Upper = GetXAxisLimitEditorValue(rangeAxisModel.EndExpression, rangeAxisModel.EndDefault)
            };
        }
        return _angularRange;
    }

    private static double GetXAxisLimitEditorValue(IAxisLimitEditor limitEditor, double defaultValue)
    {
        if (limitEditor != null && limitEditor.IsValueValid)
        {
            return limitEditor.CalculatedValue;
        }
        return defaultValue;
    }

    private IAxisModel RangeAxisModel => _axes[0];

    private IAxisModel ResultAxisModel => _axes[1];

    private string GetxyplotScalingRl(AxesIndex axesType)
    {
        IPlotEquation equation = _equations[(int)axesType].Equation;
        return GetReplacedRl(equation.ScalingEquation, equation.ScalingRl);
    }

    private string GetExpRl(AxesIndex axesType)
    {
        return GetReplacedRl(_equations[(int)axesType].Equation.Expression);
    }

    private void InvalidateEngineResult()
    {
        EngineResult = default;
    }

    public override void Commit()
    {
        FireRequestEvaluation();
    }

    public override void SetError(EngineError error)
    {
        if (error != null)
        {
            _engineResultForSerialization = null;
        }
        base.SetError(error);
    }

    private global::System.Windows.Media.Color _color;

    public override void SetResult(IResultNode result)
    {
        _engineResultForSerialization = null;
        WpfUtils.DoWork(() =>
        {
            DoSetResult(result);
        });
    }

    private void DoSetResult(IResultNode result)
    {
        try
        {
            _plottingPointsFilter.BeginInit();
            using (new CommandScope(new CompoundCommand()))
            {
                ClearPoints();
                try
                {
                    if (result is IEmptyResultNode)
                    {
                        FireValidateTraceVsPlotType();
                        SetAnalyzedData();
                    }
                    else if (result is IMatrixResultNode)
                    {
                        if (AnalyzeResult(result as IMatrixResultNode))
                        {
                            FireValidateTraceVsPlotType();
                            SetAnalyzedData();
                        }
                    }
                    else if (result is ITrace2DResultNode)
                    {
                        if (AnalyzeResult(result as ITrace2DResultNode))
                        {
                            FireValidateTraceVsPlotType();
                            SetAnalyzedData();
                        }
                    }
                    else
                    {
                        DebugTools.DevAssert(false, "Result is not an empty or a matrix result node.");
                        OnPlotCalculatableError(new EngineErrorEventArgs(new EngineError
                        {
                            Message = "PlotControl.Error.ResultIsNotAMatrix"
                        }));
                    }
                }
                catch (PlotInvalidResultException ex)
                {
                    OnPlotCalculatableError(new EngineErrorEventArgs(new EngineError
                    {
                        Message = ex.Message
                    }));
                }
            }
        }
        finally
        {
            _plottingPointsFilter.EndInit();
            DebugTools.DevAssert(NumberOfPointsInResult >= FinalNumberOfDataPointsToRender, null);
        }
    }

    protected override void PreprocessEquationSpecificError()
    {
        base.PreprocessEquationSpecificError();
        ClearPoints();
    }

    protected override void OnEquationSpecificError(ICalculatable equation)
    {
        base.OnEquationSpecificError(equation);
        FireEquationError(Error);
    }

    private void ClearPoints()
    {
        NumberOfPointsInResult = 0;
        _analyzedData.SetDefaults();
        _analyzedData.PointsCollection = new PointCollection();
        SetPlottingPoints(_analyzedData.PointsCollection);
    }

    protected override void BeforeRequestEvaluation()
    {
        SetIsCommitted(value: true);
        ResultValid = false;
        FireEquationError(null);
    }

    private bool AnalyzeResultData(IVectorListResultNode xResult, IVectorListResultNode yResult)
    {
        if (DebugTools.DevAssert((xResult.VectorsType == VectorsType.Columns && Type == TraceType.Boxes && yResult.VectorsType == VectorsType.Rows) || (Type != TraceType.Boxes && yResult.VectorsType == VectorsType.Columns), null).Failed)
        {
            return false;
        }
        XIsDiscrete = xResult.CommonValuesType == ResultValueType.String;
        YIsDiscrete = yResult.CommonValuesType == ResultValueType.String;
        _analyzedData.HasMoreThanOneColumn = xResult.Count > 1 || yResult.Count > 1;
        SetDefaultType();
        _analyzedData.PointsCollection = new PointCollection();
        try
        {
            if (!CreateAllPointsByTraceType(xResult, yResult))
            {
                return false;
            }
            if (YIsDiscrete)
            {
                _analyzedData.YLabels = TraceResultAnalyzer.GetLabels(yResult.Vectors.OfType<IStringListResultNode>().ToList());
            }
            if (XIsDiscrete)
            {
                IList<IStringListResultNode> list = xResult.Vectors.OfType<IStringListResultNode>().ToList();
                if (Type == TraceType.Effects)
                {
                    string[] tickLabels = new string[3] { "(-)", "placeholder", "(+)" };
                    string[] labels = new string[tickLabels.Length * list.Sum((IStringListResultNode vec) => vec.MeaningfulValuesCount)];
                    int labelIndex = 0;
                    foreach (IStringListResultNode item in list)
                    {
                        foreach (string value in item.List)
                        {
                            if (item.IsMeaningfulValue(value))
                            {
                                tickLabels[1] = value;
                                tickLabels.CopyTo(labels, labelIndex);
                                labelIndex += tickLabels.Length;
                            }
                        }
                    }
                    _analyzedData.XLabels = labels;
                }
                else
                {
                    _analyzedData.XLabels = TraceResultAnalyzer.GetLabels(list);
                }
            }
        }
        catch (ArgumentException)
        {
            DebugTools.DevAssert(false, null);
            return false;
        }
        return true;
    }

    private bool CreateAllPointsByTraceType(IVectorListResultNode xResult, IVectorListResultNode yResult)
    {
        IList<IList<double>> list = TraceResultAnalyzer.ToDoubleDataList(xResult);
        IList<IList<double>> yData = TraceResultAnalyzer.ToDoubleDataList(yResult);
        IList<Point> pointsCollection = _analyzedData.PointsCollection;
        if (list.IsNullOrEmpty() || yData.IsNullOrEmpty())
        {
            return false;
        }
        bool result = false;
        switch (Type)
        {
            case TraceType.Lines:
            case TraceType.Columns:
            case TraceType.Bars:
            case TraceType.Stems:
                result = TraceResultAnalyzer.AddOneDataSegment(pointsCollection, list.First(), yData.First(), ensureTrailingNaN: false);
                break;
            case TraceType.Waterfall:
                result = TraceResultAnalyzer.BuildPointsForWaterfall(pointsCollection, list, yData);
                break;
            case TraceType.Boxes:
                result = TraceResultAnalyzer.BuildPointsForBoxes(pointsCollection, list.First(), yData);
                break;
            case TraceType.Errors:
                result = TraceResultAnalyzer.BuildTuplesOfPoints(pointsCollection, list.First(), yData.Take(2).ToArray());
                break;
            case TraceType.Effects:
                result = TraceResultAnalyzer.BuildTuplesOfPoints(pointsCollection, list.First(), yData.Take(2).ToArray(), new double[2] { -0.25, 0.25 });
                break;
        }
        return result;
    }

    private void SetRect(double top, double left, double bottom, double right)
    {
        if (double.IsInfinity(top) || double.IsInfinity(left) || double.IsInfinity(bottom) || double.IsInfinity(right))
        {
            return;
        }
        TopLeft = new Point(left, top);
        BottomRight = new Point(right, bottom);
    }

    private bool AnalyzeResult(IMatrixResultNode matrix)
    {
        string errorMessageCode;
        ITrace2DResultNode plotResult = _converter.ConvertToVectorsForm(matrix, out errorMessageCode);
        if (errorMessageCode.IsNotEmpty())
        {
            throw new PlotInvalidResultException(errorMessageCode);
        }
        AnalyzeVectors(plotResult);
        return true;
    }

    private bool AnalyzeResult(ITrace2DResultNode traceReducedResult)
    {
        AnalyzeVectors(traceReducedResult);
        return true;
    }

    private void AnalyzeVectors(ITrace2DResultNode plotResult)
    {
        PlotInvalidResultException ex = null;
        try
        {
            if (plotResult.TraceResultType == Trace2DResultType.Parametric)
            {
                Interval parameterRange = GetParameterRange();
                if (parameterRange.Upper < parameterRange.Lower)
                {
                    ClearPoints();
                    EngineResultForSerialization = new EngineResult(null, new EngineErrorCollection
                    {
                        new EngineError
                        {
                            Message = "PlotControl.Error.NotValidParameterRangeForParametric"
                        }
                    }, EngineResult.SynchronizationStatus);
                    ex = new PlotInvalidResultException("PlotControl.Error.NotValidParameterRangeForParametric");
                }
            }
            if (ex == null && (!plotResult.DataPoints.IsEmpty || !ImageRendererModel.HasCachedBitmap))
            {
                IVectorListResultNode rangePoints = plotResult.DataPoints.RangePoints;
                IVectorListResultNode resultPoints = plotResult.DataPoints.ResultPoints;
                if (NumberOfPointsInResult == 0)
                {
                    NumberOfPointsInResult = Math.Max(rangePoints.ElementsCount, resultPoints.ElementsCount);
                }
                if (!AnalyzeResultData(rangePoints, resultPoints))
                {
                    ex = new PlotInvalidResultException("PlotControl.Error.OnlyNaNsAndComplex");
                }
            }
            AnalyzeAxisAndTypeData(plotResult);
        }
        catch (Exception resultException)
        {
            DebugTools.FailAssertion(resultException.Message);
            ex = new PlotInvalidResultException("PlotControl.Error.ResultIsNotAMatrix", resultException);
        }
        if (ex == null)
        {
            EngineResultForSerialization = new EngineResult(plotResult, null, EngineResult.SynchronizationStatus);
            return;
        }
        throw ex;
    }

    private void AnalyzeAxisAndTypeData(ITrace2DResultNode plotResult)
    {
        _analyzedData.RectPoints.Left = plotResult.RangeAxisInfo.Min;
        _analyzedData.RectPoints.Right = plotResult.RangeAxisInfo.Max;
        _analyzedData.RangeUnits = plotResult.RangeAxisInfo.Units;
        _analyzedData.RectPoints.Top = plotResult.ResultAxisInfo.Min;
        _analyzedData.RectPoints.Bottom = plotResult.ResultAxisInfo.Max;
        _analyzedData.ResultUnits = plotResult.ResultAxisInfo.Units;
        IsNumOfPointsMutable = plotResult.TraceResultType == Trace2DResultType.Parametric;
        _equations[0].Equation.Units = _analyzedData.RangeUnits;
        _equations[1].Equation.Units = _analyzedData.ResultUnits;
    }

    public AxesType GetRangeAxisType()
    {
        return GetAxis(AxesIndex.Range).Type;
    }

    private int NumberOfPointsInResult { get; set; }

    private void SetAnalyzedData()
    {
        SetPlottingPoints(_analyzedData.PointsCollection == null ? null : new PointCollection(_analyzedData.PointsCollection));
        SetAnalyzedDataForAxis(GetAxis(AxesIndex.Result), _analyzedData.YLabels, SetAnalyzedDataForResultAxis);
        SetAnalyzedDataForAxis(GetAxis(AxesIndex.Range), _analyzedData.XLabels, SetAnalyzedDataForRangeAxis);
        if (PlotType.Polar == PlotType)
        {
            SetPolarPlotRect(_analyzedData.PointsCollection);
        }
        else
        {
            SetRect(_analyzedData.RectPoints.Top, _analyzedData.RectPoints.Left, _analyzedData.RectPoints.Bottom, _analyzedData.RectPoints.Right);
        }
        FireAnalyzedDataChanged();
        ResultValid = true;
    }

    private void SetAnalyzedDataForAxis(IAxisModel axisModel, string[] labels, Action<IAxisModel, string[]> action)
    {
        if (labels != null)
        {
            axisModel.IsDiscrete = true;
            axisModel.MajorTickMarks.Labels = labels;
            axisModel.MajorTickMarks.Count = labels.Length;
            axisModel.ScalingChanged -= AxesScalingChanged;
            axisModel.Scaling = AxisScaling.Linear;
            axisModel.ScalingChanged += AxesScalingChanged;
        }
        else
        {
            axisModel.IsDiscrete = false;
            axisModel.MajorTickMarks.Labels = null;
            axisModel.SetTickMarksPattern(0.0, null);
            axisModel.MajorTickMarks.VisabilityPattern = null;
        }
        axisModel.XIsString = XIsDiscrete;
        axisModel.YIsString = YIsDiscrete;
        action(axisModel, labels);
    }

    private void SetAnalyzedDataForResultAxis(IAxisModel axisModel, string[] labels)
    {
        if (labels != null)
        {
            _analyzedData.RectPoints.Top = 0.0;
            _analyzedData.RectPoints.Bottom = labels.Length - 1;
        }
    }

    private void SetAnalyzedDataForRangeAxis(IAxisModel axisModel, string[] labels)
    {
        if (labels != null)
        {
            if (Type == TraceType.Effects)
            {
                axisModel.SetTickMarksPattern(-0.25, _effectsTickPattern);
                axisModel.MajorTickMarks.VisabilityPattern = new bool[3] { true, false, true };
                _analyzedData.RectPoints.Left = -0.25;
                _analyzedData.RectPoints.Right = (double)(labels.Length / 3 - 1) + 0.25;
            }
            else
            {
                axisModel.SetTickMarksPattern(0.0, null);
                axisModel.MajorTickMarks.VisabilityPattern = null;
                _analyzedData.RectPoints.Left = 0.0;
                _analyzedData.RectPoints.Right = labels.Length - 1;
            }
        }
    }

    private void SetPolarPlotRect(PointCollection points)
    {
        if (points == null)
        {
            SetRect(0.0, 0.0, double.NaN, double.NaN);
            return;
        }
        if (_axes[1].Scaling == AxisScaling.Logarithmic)
        {
            points = CalculateLogTransformPoints(points);
        }
        CalculateRadialRange(points, out double min, out double max);
        if (_axes[1].Scaling == AxisScaling.Logarithmic)
        {
            min = Math.Pow(10.0, min);
            max = Math.Pow(10.0, max);
        }
        SetRect(min, min, max, max);
    }

    public override bool IsCommitted => _isCommitted;

    private void SetIsCommitted(bool value)
    {
        if (value != _isCommitted)
        {
            _isCommitted = value;
            FireIsTraceCommitted(_isCommitted);
        }
    }

    public event global::System.Action<global::Quire.Calculation.Core.EngineError> EquationError;

    protected void FireEquationError(EngineError engineError)
    {
        Action<EngineError> handler = EquationError;
        if (handler != null)
        {
            handler(engineError);
        }
    }

    public bool ShouldNotCopyFullResults { get; set; }

    private static EngineResult CopyMinMaxAndUnitsResults(EngineResult source)
    {
        IResultNode resultNode = null;
        if (source.ResultNode is ITrace2DResultNode trace2DResultNode)
        {
            resultNode = new Trace2DResultNode(trace2DResultNode.RangeAxisInfo, trace2DResultNode.ResultAxisInfo, new TraceDataPoints(), trace2DResultNode.TraceResultType);
        }
        else
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }
        return new EngineResult(resultNode, null, SynchronizationStatus.Synchronized);
    }

    public EngineResult EngineResultForSerialization
    {
        get
        {
            EngineResult engineResult = _engineResultForSerialization ?? EngineResult;
            if (!ShouldNotCopyFullResults)
            {
                return engineResult;
            }
            return CopyMinMaxAndUnitsResults(engineResult);
        }
        private set
        {
            _engineResultForSerialization = value;
        }
    }

    public void ResetIsTypeDefault(bool? value = null)
    {
        _isTypeDefault = value;
    }

    public bool IsTypeDefault
    {
        get
        {
            if (_isTypeDefault.HasValue)
            {
                return _isTypeDefault.Value;
            }
            return false;
        }
    }

    private global::System.Nullable<global::Quire.Calculation.Core.EngineResult> _engineResultForSerialization;

}
