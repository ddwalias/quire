#nullable disable
#pragma warning disable

using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Controls.Plots.Model;
using Quire.Media3D;
using Quire.PersistentDataObjects;
using Quire.Wpf;
using Quire.Controls.Plots.Presenter;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Quire.Controls.Plots.Plot3D.Model;

internal partial class PlotTraceModel3D
{
    internal sealed partial class PropertyNames
    {
        internal const string Color = "Color";
        internal const string RenderColor = "RenderColor";
        internal const string VisualData = "VisualData";
        internal const string CommonRange = "CommonRange";
        internal const string TraceBounds = "TraceBounds";
        internal const string LineStyle = "LineStyle";
        internal const string LineWeight = "LineWeight";
        internal const string Symbol = "Symbol";
        internal const string IsStyleAutomatic = "IsStyleAutomatic";
        internal const string SurfaceFill = "SurfaceFill";

        private PropertyNames()
        {
        }
    }

    private readonly IPlotEquationModel3D _traceEquation;

    private const double DefaultSize = 20.0;

    internal static readonly Rect3D DefaultBounds = new Rect3D
    {
        X = -10.0,
        Y = -10.0,
        Z = -10.0,
        SizeX = 20.0,
        SizeY = 20.0,
        SizeZ = 20.0
    };

    private const string RlStringFormat = "(eval (numeric (plot_3D  {0} {1} {2} {3})))";

    public const string NoDataFound = "no_data_found";

    private static readonly Color _disabledColor = Colors.Gray;

    private PlotTraceVisualData3D _visualData;

    private Rect3D _commonRange = DefaultBounds;

    private Rect3D _traceBounds = Rect3D.Empty;

    private double _lineWeight = 1.0;

    private bool _isStyleAutomatic = true;

    private LineStyle _lineStyle = LineStyle.Solid;

    private TraceSymbol _symbol;

    private Color? _surfaceFill;

    private bool _axesHaveMinMaxErrors;

    private Color _color = Colors.Black;

    private IEngineTrace3DResultParser _engineResultParser = EngineTrace3DResultParser.CreateUnknownParser();

    private Color _renderColor = _disabledColor;

    public PlotTraceModel3D(IPlotEquationModel3D plotEquationModel3D)
    {
        _traceEquation = plotEquationModel3D;
        _traceEquation.RequestEvaluation += FireRequestEvaluation;
        _traceEquation.EquationProxyChanging += DetachCleanErrorsFromExpressionValueChanged;
        _traceEquation.EquationProxyChanged += AttachCleanErrorsToExpressionValueChanged;
        NumberOfPoints = 41;
        UserDefinedLimits = new UserDefinedLimits();
        PropertyChanged += (sender, propertyChangedEventArgs) =>
        {
            ((PlotTraceModel3D)sender).OnPropertyChanged(propertyChangedEventArgs.PropertyName);
        };
    }

    private void AttachCleanErrorsToExpressionValueChanged()
    {
        if (_traceEquation.EquationProxy != null)
        {
            AttachOnTraceEquationSExpressionChanged(_traceEquation.EquationProxy);
        }
    }

    private void DetachCleanErrorsFromExpressionValueChanged()
    {
        if (_traceEquation.EquationProxy != null)
        {
            DetachOnTraceEquationSExpressionChanged(_traceEquation.EquationProxy);
        }
    }

    private void OnPropertyChanged(string propertyName)
    {
        switch (propertyName)
        {
            case "Color":
            case "CalculatingStatus":
            case "SynchronizationStatus":
                UpdateRenderColor();
                break;
        }
    }

    public PlotTraceVisualData3D VisualData
    {
        get
        {
            return _visualData;
        }
        private set
        {
            if (_visualData != value)
            {
                _visualData = value;
                FirePropertyChanged("VisualData");
            }
        }
    }

    public TraceType3D VisualDataTypeOrDefault
    {
        get
        {
            if (VisualData == null)
            {
                return TraceType3D.Undefined;
            }
            return VisualData.TraceType;
        }
    }

    public Rect3D CommonRange
    {
        get
        {
            return _commonRange;
        }
        set
        {
            bool flag = VisualDataTypeOrDefault == TraceType3D.Undefined;
            if (_commonRange != value)
            {
                _commonRange = value;
                FirePropertyChanged("CommonRange");
                flag = true;
            }
            if (flag)
            {
                UpdateVisualData();
            }
        }
    }

    public Rect3D TraceBounds
    {
        get
        {
            return _traceBounds;
        }
        private set
        {
            if (value != _traceBounds)
            {
                _traceBounds = value;
                FirePropertyChanged("TraceBounds");
            }
        }
    }

    public void ResetOnRemoval()
    {
        SetSynchronizationStatus(SynchronizationStatus.Synchronized);
        SetCalculatingStatus(CalculatingStatus.Idle);
        EngineResultParser = EngineTrace3DResultParser.CreateUnknownParser();
    }

    public IPlotEquationModel3D TraceEquation => _traceEquation;

    public double LineWeight
    {
        get
        {
            return _lineWeight;
        }
        set
        {
            _lineWeight = value;
            FirePropertyChanged("LineWeight");
        }
    }

    public bool IsStyleAutomatic
    {
        get
        {
            return _isStyleAutomatic;
        }
        private set
        {
            _isStyleAutomatic = value;
            FirePropertyChanged("IsStyleAutomatic");
        }
    }

    public bool ChangeSymbol(TraceSymbol value)
    {
        Symbol = value;
        return Symbol == value;
    }

    public LineStyle LineStyle
    {
        get
        {
            return _lineStyle;
        }
        set
        {
            if (_lineStyle == value)
            {
                return;
            }
            _lineStyle = value;
            FirePropertyChanged("LineStyle");
        }
    }

    public bool ChangeLineStyle(LineStyle value)
    {
        LineStyle = value;
        return LineStyle == value;
    }

    public TraceStyleState? DoStyleChangeCommand()
    {
        return null;
    }

    public void UndoStyleChangeCommand(TraceStyleState? doData)
    {
        DebugTools.DevAssert(!doData.HasValue, null);
    }

    public TraceSymbol Symbol
    {
        get
        {
            return _symbol;
        }
        set
        {
            if (_symbol == value)
            {
                return;
            }
            _symbol = value;
            FirePropertyChanged("Symbol");
        }
    }

    public Color? SurfaceFill
    {
        get
        {
            return _surfaceFill;
        }
        set
        {
            if (_surfaceFill == value)
            {
                return;
            }
            _surfaceFill = value;
            FirePropertyChanged("SurfaceFill");
        }
    }

    public bool AxesHaveMinMaxErrors
    {
        private get
        {
            return _axesHaveMinMaxErrors;
        }
        set
        {
            if (_axesHaveMinMaxErrors != value)
            {
                _axesHaveMinMaxErrors = value;
                if (_axesHaveMinMaxErrors)
                {
                    UpdateVisualData();
                }
            }
        }
    }

    public UserDefinedLimits UserDefinedLimits { get; private set; }

    public trace3DType GetDataObject(IResultManager resultManager)
    {
        int resultRefId = resultManager == null ? -1 : resultManager.CreateResultRefId(this);
        traceStyleEnumCommonType enumValue = traceStyleEnumCommonType.undefined;
        if (VisualData != null)
        {
            DebugTools.DevAssert(EnumHelper.TryParse(VisualData.TraceType.ToString(), out enumValue, new EnumHelper.EnumHelperSettings
            {
                IgnoreCase = true
            }), null);
        }
        traceStyleType traceStyle = new traceStyleType
        {
            Value = enumValue,
            color = Color.ToString(CultureInfo.InvariantCulture),
            lineweight = LineWeight,
            automaticStyle = IsStyleAutomatic,
            linestyle = (traceLineStyle)Enum.Parse(typeof(traceLineStyle), LineStyle.ToString(), ignoreCase: true),
            symbol = (traceSymbolType)Enum.Parse(typeof(traceSymbolType), Symbol.ToString(), ignoreCase: true)
        };
        string surfaceFill = SurfaceFill.HasValue ? SurfaceFill.Value.ToString(CultureInfo.InvariantCulture) : null;
        return new trace3DType
        {
            traceStyle = traceStyle,
            numofpoints = NumberOfPoints.ToString(CultureInfo.InvariantCulture),
            resultRef = resultRefId,
            resultRefSpecified = resultRefId != -1,
            SurfaceFill = surfaceFill
        };
    }

    public void SetDataObject(trace3DType traceData, IResultManager resultManager)
    {
        resultManager.SetResultIfRefIdSpecified(traceData.resultRef, traceData.resultRefSpecified, this);
        if (!string.IsNullOrEmpty(traceData.numofpoints))
        {
            NumberOfPoints = int.Parse(traceData.numofpoints, CultureInfo.InvariantCulture);
        }
        LineWeight = traceData.traceStyle.lineweight;
        if (!string.IsNullOrEmpty(traceData.traceStyle.color))
        {
            Color = WpfUtils.WpfColorFromName(traceData.traceStyle.color);
        }
        IsStyleAutomatic = traceData.traceStyle.automaticStyle;
        LineStyle = (LineStyle)Enum.Parse(typeof(LineStyle), traceData.traceStyle.linestyle.ToString(), ignoreCase: true);
        Symbol = (TraceSymbol)Enum.Parse(typeof(TraceSymbol), traceData.traceStyle.symbol.ToString(), ignoreCase: true);
        SurfaceFill = string.IsNullOrEmpty(traceData.SurfaceFill) ? null : WpfUtils.WpfColorFromName(traceData.SurfaceFill);
        if (LineStyle == LineStyle.None && Symbol == TraceSymbol.none)
        {
            DebugTools.DevAssert(false, null);
            LineStyle = LineStyle.Solid;
        }
    }

    public Color Color
    {
        get
        {
            return _color;
        }
        set
        {
            if (_color != value)
            {
                _color = value;
                FirePropertyChanged("Color");
            }
        }
    }

    public Color RenderColor
    {
        get
        {
            return _renderColor;
        }
        private set
        {
            if (_renderColor != value)
            {
                _renderColor = value;
                FirePropertyChanged("RenderColor");
            }
        }
    }

    public bool IsInPrinting { get; set; }

    private void UpdateRenderColor()
    {
        RenderColor = ((CalculatingStatus == CalculatingStatus.Calculating || SynchronizationStatus == SynchronizationStatus.Pending || !IsCommitted) ? _disabledColor : Color);
    }

    protected IEngineTrace3DResultParser EngineResultParser
    {
        get
        {
            return _engineResultParser;
        }
        private set
        {
            if (DebugTools.AssertNotNull(value, null).Failed)
            {
                return;
            }
            using (new PropertyChangeUpdateMonitor(this, UpdateVisualDataIfNeeded))
            {
                if (_engineResultParser != null)
                {
                    value.Contains = _engineResultParser.Contains;
                }
                _engineResultParser = value;
                TraceBounds = _engineResultParser.TraceBounds;
                IsNumOfPointsMutable = !_engineResultParser.IsInputRangeFullyConstrained;
                UpdateStyle();
            }
            if (_traceEquation.EquationProxy != null)
            {
                _traceEquation.EquationProxy.Units = EngineResultParser.Units;
            }
            void UpdateVisualDataIfNeeded(IDictionary<string, (object, object)> propsChanged)
            {
                if (!propsChanged.ContainsKey("VisualData"))
                {
                    UpdateVisualData();
                }
            }
        }
    }

    internal TraceType3D TraceType
    {
        get
        {
            if (EngineResultParser == null)
            {
                return TraceType3D.Undefined;
            }
            return EngineResultParser.TraceType;
        }
    }

    public override string Rl
    {
        get
        {
            ClearNodeHandleMapper();
            return string.Format(RlStringFormat, GetReplacedRl(_traceEquation.Expression), ScalingRl, UserDefinedLimits.Rl, NumberOfNodesRl);
        }
    }

    private string ScalingRl => GetReplacedRl(_traceEquation.EquationProxy.ScalingEquation, _traceEquation.EquationProxy.ScalingRl);

    protected string NumberOfNodesRl => VectorFormatHelper.VectorRl(NumberOfNodesX, NumberOfNodesY);

    internal double NumberOfNodesY => NumberOfPoints;

    internal double NumberOfNodesX => NumberOfPoints;

    public override void Commit()
    {
        _traceEquation.Commit();
    }

    protected override void OnPlotCalculatableError(EngineErrorEventArgs args)
    {
        if (DebugTools.AssertNotNull(_traceEquation, null).Passed)
        {
            _traceEquation.PlotCalculatableError = args.EngineError;
        }
        base.OnPlotCalculatableError(args);
    }

    public override void SetResult(IResultNode result)
    {
        EngineResultParser = CreateParser(result);
    }

    internal virtual IEngineTrace3DResultParser CreateParser(IResultNode result)
    {
        if (!(result is IUnitedValueResultNode))
        {
            return EngineTrace3DResultParser.CreateParser(result);
        }
        return EngineTrace3DResultParser.CreatePrintParser(result);
    }

    public void UpdateVisualData()
    {
        if (AxesHaveMinMaxErrors)
        {
            if (VisualData == null || VisualData.TraceType != TraceType3D.Undefined)
            {
                VisualData = PlotTraceVisualData3D.Undefined;
                return;
            }
        }
        else
        {
            VisualData = EngineResultParser.CreateVisualData(TransformForVisual(CommonRange));
            EngineError engineError;
            if (VisualData.HasNoData)
            {
                engineError = new EngineError
                {
                    Message = NoDataFound
                };
            }
            else if (EngineResultParser.Error != null)
            {
                engineError = EngineResultParser.Error;
            }
            else
            {
                engineError = Error;
                if (engineError != null && FindChildWithMatchingId(engineError.NodeHandle) != null)
                {
                    engineError = null;
                }
            }
            OnPlotCalculatableError(new EngineErrorEventArgs(engineError));
        }
    }

    private void UpdateStyle()
    {
        if (IsStyleAutomatic)
        {
            if (EngineResultParser.EngineTraceType == EngineTraceType3D.ScatteredData)
            {
                LineStyle = LineStyle.None;
                Symbol = TraceSymbol.point;
            }
            else
            {
                LineStyle = LineStyle.Solid;
                Symbol = TraceSymbol.none;
            }
        }
    }

    public void UserChangedStyle()
    {
        IsStyleAutomatic = EngineResultParser.EngineTraceType == EngineTraceType3D.ScatteredData ? LineStyle == LineStyle.None && Symbol == TraceSymbol.point : LineStyle == LineStyle.Solid && Symbol == TraceSymbol.none;
    }

    internal Func<double, double, double, bool> Contains
    {
        get
        {
            return EngineResultParser.Contains;
        }
        set
        {
            EngineResultParser.Contains = value;
        }
    }

    public override bool IsCommitted => _traceEquation.IsCommitted;

    public void SetUserDefinedLimits(double xStart, double xEnd, double yStart, double yEnd, double zStart, double zEnd, out bool needsCommit)
    {
        UserDefinedLimits.Set(xStart, xEnd, yStart, yEnd, zStart, zEnd, out var xLimitsChanged, out var yLimitsChanged, out var zLimitsChanged);
        EngineTraceType3D engineTraceType = EngineResultParser.EngineTraceType;
        needsCommit = (xLimitsChanged | yLimitsChanged) && (engineTraceType == EngineTraceType3D.NonParametricSurface || engineTraceType == EngineTraceType3D.Unknown);
    }

    public double SymbolWeight { get; set; }

    private static Transform3D TransformForVisual(Rect3D bounds)
    {
        TranslateTransform3D value = new TranslateTransform3D(-Tools3D.BoxCenter(bounds));
        ScaleTransform3D scaleTransform = new ScaleTransform3D(Tools3D.InverseVector((Vector3D)bounds.Size));
        Transform3DGroup transform3DGroup = new Transform3DGroup
        {
            Children =
            {
                (Transform3D)value,
                (Transform3D)scaleTransform,
                (Transform3D)PlotCommonConstants.Plot3DLogicalToVisualTransform
            }
        };
        ((Freezable)transform3DGroup).Freeze();
        return transform3DGroup;
    }

    public EngineResult EngineResultForSerialization
    {
        get
        {
            if (!IsInPrinting)
            {
                return base.EngineResult;
            }
            return GetPrintResults(base.EngineResult);
        }
    }

    private static EngineResult GetPrintResults(EngineResult sourceResult)
    {
        if (sourceResult.Errors.IsNotEmpty() || sourceResult.SynchronizationStatus != SynchronizationStatus.Synchronized || sourceResult.ResultNode is IEmptyResultNode)
        {
            return sourceResult;
        }
        UnitedValueSimpleResultNode unitedValueSimpleResultNode = null;
        if (sourceResult.ResultNode is IMatrixResultNode { Rows: 4 } matrixResultNode && matrixResultNode[1, 0] is IMatrixResultNode matrixResultNode2)
        {
            unitedValueSimpleResultNode = new UnitedValueSimpleResultNode
            {
                Value = new EmptySimpleResultNode()
            };
            if (matrixResultNode2[2, 0] is IUnitedValueResultNode unitedValueResultNode)
            {
                foreach (Unit unit in unitedValueResultNode.Units)
                {
                    unitedValueSimpleResultNode.AddUnit(unit.CanonicalName, unit.PowerNumerator, unit.PowerDenominator);
                }
            }
        }
        DebugTools.AssertNotNull(unitedValueSimpleResultNode, null);
        return new EngineResult(unitedValueSimpleResultNode, null, SynchronizationStatus.Synchronized);
    }
}
