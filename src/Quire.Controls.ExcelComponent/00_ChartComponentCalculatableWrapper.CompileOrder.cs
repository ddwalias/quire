using System;
using System.Collections.Generic;
using System.ComponentModel;
using Quire.Calculation.Core;
using Quire.Controls.Core;

namespace Quire.Controls.ExcelComponent.Model;

internal partial class ChartComponentCalculatableWrapper
{
    // Compile-order device: Roslyn numbers closures by member position, so the members sit in Mathcad's declaration order.
    private BaseComponentEquationType ComponentEquationType { get; set; }

    public ChartComponentCalculatableWrapper(ICalculatable wrappedCalculatable)
        : base(wrappedCalculatable)
    {
        if (wrappedCalculatable is IEquationControl equationControl)
        {
            equationControl.OverrideIdLabelByResolvedForDefinitionLhs = true;
        }
    }

    public static string ConstructRl(ChartWrapperType type, string rhsExpression)
    {
        string rlIdWithLabel = GetRlIdWithLabel(type);
        if (rlIdWithLabel == null)
        {
            return null;
        }
        return string.Format("(define {0}:0x{1:x8} {2})", rlIdWithLabel, LhsTag, rhsExpression);
    }

    public static string ConstructAxisExpression(ChartWrapperType chartType, uint? index)
    {
        bool hasValue = index.HasValue;
        if (DebugTools.DevAssert(ChartComponentConstants.TypeToIdentifier.TryGetValue(chartType, out var value) || hasValue == value.Second, null).Failed)
        {
            return null;
        }
        string text = ChartTypeToIdentifier(chartType);
        if (DebugTools.AssertNotNull(text, null).Failed)
        {
            return null;
        }
        if (!hasValue)
        {
            return string.Format("(:= (@LABEL VARIABLE {0}) @PLACEHOLDER)", text);
        }
        return string.Format("(:= (@INDEX (@LABEL VARIABLE {0}) {1}) @PLACEHOLDER)", text, index);
    }

    public event Action<IChartComponentCalculatableWrapper> ChartTypeChanged;

    public event Action<IChartComponentCalculatableWrapper, List<uint>> UpdateTraceWithDeserializedError;

    public global::System.Nullable<uint> TraceId { get; private set; }

    public ChartWrapperType ChartWrapperType
    {
        get
        {
            return _chartType;
        }
        private set
        {
            if (_chartType == value)
            {
                return;
            }
            if (!_chartType.IsUnknownType())
            {
                PreviousChartType = CustomErrorType == OleWrapperCustomErrorType.Placement ? ChartWrapperType.Invalid : _chartType;
            }
            _chartType = value;
            if (_chartType.IsValidOrUnknownType())
            {
                ClearAllErrors();
            }
            if (ChartTypeChanged != null)
            {
                ChartTypeChanged(this);
            }
            if (!_chartType.IsUnknownType())
            {
                PreviousChartType = ChartWrapperType.Unknown;
            }
            DebugTools.DevAssert(_chartType == value, null);
        }
    }

    public void UpdateIdentifierLabelsIfNeeded()
    {
        IEquationControl equationControl = WrappedCalculatable as IEquationControl;
        if (_chartType.IsValidType() && IsInputEquation && equationControl != null)
        {
            if (DebugTools.DevAssert(equationControl.OverrideIdLabelByResolvedForDefinitionLhs, null).Failed)
            {
                equationControl.OverrideIdLabelByResolvedForDefinitionLhs = true;
            }
            if (_identifierHandle.HasValue)
            {
                SetIdentifierLabelsAux(new Dictionary<ResolvedId, string[]>
                {
                    {
                        new ResolvedId
                        {
                            Calculatable = WrappedCalculatable,
                            Tag = (int)_identifierHandle.Value,
                            Name = _identifier
                        },
                        new string[1] { IdLabelToStringConverter.Convert(IdLabels.Keyword, null) }
                    }
                });
            }
        }
    }

    public ChartWrapperType PreviousChartType { get; private set; }

    public ChartWrapperType ResetChartWrapperType()
    {
        ChartWrapperType = ChartWrapperType.Unknown;
        ChartWrapperType previousChartType = PreviousChartType;
        PreviousChartType = ChartWrapperType.Unknown;
        return previousChartType;
    }

    public string RlIdWithLabel => GetRlIdWithLabel(ChartWrapperType);

    public void AddAssociatedTrace(IChartTraceCalculatable trace)
    {
        if (DebugTools.DevAssert(!_traceCalcs.Contains(trace), null).Failed)
        {
            return;
        }
        DebugTools.DevAssert(!IsConnectedToTheEngine, null);
        _traceCalcs.Add(trace);
        if (TraceAffectsCalcData(trace))
        {
            UpdateAssociatedTraceData(ChartTraceDataToUpdate.All);
        }
    }

    public bool HasAssociatedTraces()
    {
        return _traceCalcs.Count != 0;
    }

    public void RemoveAssociatedTrace(IChartTraceCalculatable trace)
    {
        if (DebugTools.DevAssert(_traceCalcs.Contains(trace), null).Failed)
        {
            return;
        }
        _traceCalcs.Remove(trace);
        if (TraceAffectsCalcData(trace))
        {
            UpdateAssociatedTraceData(ChartTraceDataToUpdate.All);
        }
    }

    private const uint LhsTag = 65535u;

    private readonly List<IChartTraceCalculatable> _traceCalcs = new List<IChartTraceCalculatable>();

    private string _identifier;

    private uint? _identifierHandle;

    private ChartWrapperType _chartType;

    public void UpdateAssociatedTraceData(ChartTraceDataToUpdate dataToUpdate)
    {
        DebugTools.DevAssert(dataToUpdate != ChartTraceDataToUpdate.None, null);
        if (dataToUpdate.HasFlag(ChartTraceDataToUpdate.Error) && CustomErrorType == OleWrapperCustomErrorType.None)
        {
            IChartTraceCalculatable chartTraceCalculatable = _traceCalcs.FirstOrDefault(trace => trace.ErrorOwners.Contains(this));
            if (chartTraceCalculatable == null)
            {
                SetError(null);
            }
            else
            {
                EngineError engineError = chartTraceCalculatable.CurrentError;
                if (DebugTools.AssertNotNull(engineError, null).Passed)
                {
                    if (engineError.ErrorSource == chartTraceCalculatable)
                    {
                        engineError = engineError.Clone();
                        engineError.ErrorSource = this;
                        engineError.NodeHandle = 0u;
                        engineError.Argument = 0u;
                    }
                    else
                    {
                        DebugTools.DevAssert(engineError.ErrorSource == this, null);
                    }
                }
                SetError(engineError);
            }
        }
        if (dataToUpdate.HasFlag(ChartTraceDataToUpdate.SynchronizationStatus))
        {
            SynchronizationStatus synchronizationStatus = _traceCalcs.Select(trace => trace.SyncStatus).Aggregate(SynchronizationStatus.Synchronized, (common, current) =>
            {
                if (current != SynchronizationStatus.Pending)
                {
                    return common;
                }
                return current;
            });
            SetSynchronizationStatus(synchronizationStatus);
        }
        if (dataToUpdate.HasFlag(ChartTraceDataToUpdate.CalculatingStatus))
        {
            CalculatingStatus calculatingStatus = _traceCalcs.Select(trace => trace.CalcStatus).Aggregate(CalculatingStatus.Idle, (common, current) =>
            {
                if (current != CalculatingStatus.Calculating)
                {
                    return common;
                }
                return current;
            });
            SetCalculatingStatus(calculatingStatus);
        }
        if (!PreviousChartType.IsCommonTraceType())
        {
            if (ChartWrapperType.IsIndexedTraceType())
            {
                DebugTools.DevAssert(_traceCalcs.Count <= 1, null);
            }
            else if (ChartWrapperType == ChartWrapperType.Invalid)
            {
                DebugTools.DevAssert(_traceCalcs.Count == 0, null);
            }
        }
    }

    public void HandleRequestEvaluationAux()
    {
        base.HandleRequestEvaluation(WrappedCalculatable);
    }

    public override bool IsInputEquation => ComponentEquationType == BaseComponentEquationType.Input;

    public override bool IsUnknownEquation => ComponentEquationType == BaseComponentEquationType.Unknown;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override EngineResult EngineResult
    {
        get
        {
            return base.EngineResult;
        }
        set
        {
            string text = null;
            if (value.Errors.IsNotEmpty())
            {
                DebugTools.DevAssert(value.Errors.Count == 1, null);
                if (value.SerializationTag != null)
                {
                    DebugTools.DevAssert(ChartWrapperType.IsTraceOrCommonType(), null);
                    text = value.SerializationTag;
                    value.SerializationTag = null;
                }
            }
            base.EngineResult = value;
            if (text != null)
            {
                List<uint> list = new List<uint>();
                string[] array = text.Split(',');
                for (int i = 0; i < array.Length; i++)
                {
                    if (DebugTools.DevAssert(uint.TryParse(array[i], out var result), null).Passed)
                    {
                        list.Add(result);
                    }
                }
                if (UpdateTraceWithDeserializedError != null)
                {
                    UpdateTraceWithDeserializedError(this, list);
                }
            }
        }
    }

    public override EngineResult EngineResultForSerialization
    {
        get
        {
            EngineResult engineResultForSerialization = base.EngineResultForSerialization;
            if (ChartWrapperType.IsTraceOrCommonType() && engineResultForSerialization.Errors.IsNotEmpty() && GetCustomErrorType(engineResultForSerialization.Errors.First().ErrorCode) == OleWrapperCustomErrorType.None)
            {
                DebugTools.DevAssert(engineResultForSerialization.SerializationTag == null, null);
                string text = string.Join(",", AllTracesWithError.Select(trace => trace.TraceId));
                if (text.IsNotEmpty())
                {
                    engineResultForSerialization.SerializationTag = text;
                }
            }
            return engineResultForSerialization;
        }
    }

    public override Pair<bool, bool> IsFragment => new Pair<bool, bool>
    {
        First = ChartWrapperType.IsUnknownType() ? PreviousChartType.IsTraceOrCommonType() : this.IsTraceOrCommonExpression(),
        Second = !ChartWrapperType.IsUnknownType()
    };

    protected override OleWrapperCustomErrorType GetCustomErrorType(string errorCode)
    {
        OleWrapperCustomErrorType customErrorType = base.GetCustomErrorType(errorCode);
        if (customErrorType != OleWrapperCustomErrorType.None)
        {
            return customErrorType;
        }
        switch (errorCode)
        {
            case "chart_invalid_identifier":
            case "chart_invalid_index":
                return OleWrapperCustomErrorType.Formatting;
            case "chart_duplicate_trace_expression":
            case "chart_duplicate_limit_expression":
                return OleWrapperCustomErrorType.Placement;
            default:
                if (!ChartMinMaxCalculatable.IsLimitsCalculationRelatedCustomError(errorCode))
                {
                    return OleWrapperCustomErrorType.None;
                }
                return OleWrapperCustomErrorType.Calculation;
        }
    }

    public override bool IsOutputEquation => ComponentEquationType == BaseComponentEquationType.Output;

    public override bool IsInvalidEquation => ComponentEquationType == BaseComponentEquationType.Invalid;

    protected override void ClearEquationType()
    {
        ComponentEquationType = BaseComponentEquationType.Unknown;
        ChartWrapperType = ChartWrapperType.Unknown;
    }

    public override void SetIdentifierLabels(IDictionary<ResolvedId, string[]> idLabelMap)
    {
        DebugTools.DevAssert(idLabelMap.IsNullOrEmpty() || !idLabelMap.Keys.Any(id => (long)id.Tag == 65535), null);
        SetIdentifierLabelsAux(idLabelMap);
    }

    protected override void HandleRequestEvaluation(ICalculatable calc)
    {
        bool isConnectedToTheEngine = IsConnectedToTheEngine;
        if (!HideFromCalculationContext)
        {
            ChartWrapperType chartWrapperType = ChartWrapperType;
            UpdateEquationAndChartWrapperType();
            if (chartWrapperType == ChartWrapperType && ChartWrapperType.IsValidType())
            {
                _traceCalcs.Each(traceCalc =>
                {
                    traceCalc.Commit();
                });
            }
        }
        else
        {
            DebugTools.DevAssert(ChartWrapperType.IsUnknownType(), null);
        }
        if (isConnectedToTheEngine == IsConnectedToTheEngine)
        {
            HandleRequestEvaluationAux();
        }
    }

    public override string Rl
    {
        get
        {
            string text = ConstructRl(ChartWrapperType, RhsExpression);
            if (text.IsNotEmpty())
            {
                return text;
            }
            return "-PLACEHOLDER";
        }
    }

    private void SetIdentifierLabelsAux(IDictionary<ResolvedId, string[]> idLabelMap)
    {
        base.SetIdentifierLabels(idLabelMap);
    }

    internal static string ChartTypeToIdentifier(ChartWrapperType chartType)
    {
        if (!ChartComponentConstants.TypeToIdentifier.TryGetValue(chartType, out var value))
        {
            return null;
        }
        return value.First;
    }

    internal static ChartWrapperType IdentifierToChartType(string identifier, uint? index)
    {
        ChartWrapperType result = ChartWrapperType.Invalid;
        // The ternary is what makes Roslyn emit HasValue then cgt.un, as in Mathcad.
        bool hasValue = index.HasValue ? true : false;
        foreach (ChartWrapperType key in ChartComponentConstants.TypeToIdentifier.Keys)
        {
            Pair<string, bool> pair = ChartComponentConstants.TypeToIdentifier[key];
            if (pair.First == identifier && pair.Second == hasValue)
            {
                result = key;
            }
        }
        return result;
    }

    internal bool TraceAffectsCalcData(IChartTraceCalculatable trace)
    {
        if (!trace.ErrorOwners.Contains(this) && trace.SyncStatus == SynchronizationStatus.Synchronized)
        {
            return trace.CalcStatus != CalculatingStatus.Idle;
        }
        return true;
    }

    private static string GetRlIdWithLabel(ChartWrapperType type)
    {
        string text = ChartTypeToIdentifier(type);
        if (text == null)
        {
            return null;
        }
        return "ui_chart_" + text.ToLower() + IdLabelsExtensions.EmptyLabelRl;
    }

    private void UpdateEquationAndChartWrapperType()
    {
        BaseComponentEquationType componentEquationType = BaseComponentEquationType.Invalid;
        ChartWrapperType chartWrapperType = ChartWrapperType.Invalid;
        string lhsExpression = null;
        string rhsExpression = null;
        uint? index = null;
        uint? identifierHandle = null;
        bool isInput;
        string identifier = null;
        string text = "WronglyFormattedInput.Error.Key";
        if (IsSupportedWrappedCalculatable && ChartComponentRlParser.ParseChartComponentEquationRl(WrappedCalculatable.Rl, out isInput, out lhsExpression, out rhsExpression))
        {
            text = ChartComponentRlParser.SeparateIdentifierVsIndex(lhsExpression, out var identifierWithHandle, out identifier, out index);
            if (text == null)
            {
                if (!index.HasValue || index >= 1)
                {
                    componentEquationType = (isInput ? BaseComponentEquationType.Input : BaseComponentEquationType.Output);
                    uint[] second = NodeHandleMapper.GetNodesAndHandles(identifierWithHandle).Second;
                    identifierHandle = (DebugTools.DevAssert(second.IsNotEmpty(), null).Passed ? new uint?(second[0]) : ((uint?)null));
                    chartWrapperType = IdentifierToChartType(identifier, index);
                    if (!chartWrapperType.IsValidType())
                    {
                        text = "chart_invalid_identifier";
                    }
                }
                else
                {
                    text = "chart_invalid_index";
                }
            }
        }
        LhsExpression = lhsExpression;
        RhsExpression = rhsExpression;
        TraceId = index;
        _identifier = identifier;
        _identifierHandle = identifierHandle;
        if (text != null || CustomErrorType == OleWrapperCustomErrorType.Formatting)
        {
            if (DebugTools.IsDebug && text != null)
            {
                DebugTools.DevAssert(GetCustomErrorType(text) == OleWrapperCustomErrorType.Formatting, null);
            }
            SetCustomError(text);
        }
        ComponentEquationType = componentEquationType;
        ChartWrapperType = chartWrapperType;
        DebugTools.DevAssert((IsValidEquation && ChartWrapperType.IsValidType()) == (CustomErrorType != OleWrapperCustomErrorType.Formatting), null);
    }

    private IEnumerable<IChartTraceCalculatable> AllTracesWithError => _traceCalcs.Where(trace => trace.ErrorOwners.Contains(this));
}
