using System;
using System.Collections.Generic;
using Quire.Calculation.Core;
using Quire.Controls.Core;

namespace Quire.Controls.ExcelComponent.Model;

internal partial class ChartTraceCalculatable
{
    // Compile-order device: Roslyn numbers closures by member position, so the members sit in Mathcad's declaration order.
    public ChartTraceCalculatable(IChartMinMaxCalculatable minMax)
    {
        _minMax = minMax;
    }

    public static int TraceIdForChartApp(uint traceId)
    {
        return (int)traceId - 1;
    }

    public IChartComponentCalculatableWrapper XCalculatable
    {
        get
        {
            return _xCalculatable;
        }
        set
        {
            if (_xCalculatable == value)
            {
                return;
            }
            UnHookupChild(_xCalculatable);
            _xCalculatable = value;
            HookupChild(_xCalculatable);
        }
    }

    public IChartComponentCalculatableWrapper YCalculatable
    {
        get
        {
            return _yCalculatable;
        }
        set
        {
            if (_yCalculatable == value)
            {
                return;
            }
            UnHookupChild(_yCalculatable);
            _yCalculatable = value;
            HookupChild(_yCalculatable);
        }
    }

    public SynchronizationStatus SyncStatus
    {
        get
        {
            return _syncStatus;
        }
        private set
        {
            if (_syncStatus == value)
            {
                return;
            }
            _syncStatus = value;
            UpdateChildren(ChartTraceDataToUpdate.SynchronizationStatus);
        }
    }

    public CalculatingStatus CalcStatus
    {
        get
        {
            return _calcStatus;
        }
        private set
        {
            if (_calcStatus == value)
            {
                return;
            }
            _calcStatus = value;
            UpdateChildren(ChartTraceDataToUpdate.CalculatingStatus);
        }
    }

    public const uint FirstTraceId = 1u;

    private readonly IChartMinMaxCalculatable _minMax;

    private readonly NodeHandleMapper _nodeHandleMapper = new NodeHandleMapper();

    private uint _componentHandle;

    private uint _subscriptHandle;

    private uint _traceHandle;

    private uint _xyplotHandle;

    private uint _xMinScaleHandle;

    private uint _xMaxScaleHandle;

    private uint _xMinHandle;

    private uint _xMaxHandle;

    public static readonly string ChartVariableWithLabel = "mc_chart" + IdLabelsExtensions.GetRl(IdLabels.Variable, null);

    private IChartComponentCalculatableWrapper _xCalculatable;

    private IChartComponentCalculatableWrapper _yCalculatable;

    private SynchronizationStatus _syncStatus = (SynchronizationStatus)3;

    private CalculatingStatus _calcStatus = (CalculatingStatus)2;

    public IEnumerable<IChartComponentCalculatableWrapper> ErrorOwners
    {
        get
        {
            if (CurrentError == null)
            {
                yield break;
            }
            if (CurrentError.ErrorSource == this && CurrentError.NodeHandle == 0)
            {
                yield return XCalculatable;
                yield return YCalculatable;
            }
            if (CurrentError.ErrorSource is IChartComponentCalculatableWrapper chartComponentCalculatableWrapper)
            {
                yield return chartComponentCalculatableWrapper;
            }
        }
    }

    public uint TraceId
    {
        get
        {
            uint? traceId;
            switch (YCalculatable.ChartWrapperType)
            {
                case ChartWrapperType.YCommon:
                    traceId = XCalculatable.TraceId ?? 1;
                    break;
                case ChartWrapperType.YTrace:
                    traceId = YCalculatable.TraceId;
                    break;
                default:
                    traceId = null;
                    break;
            }
            if (!traceId.HasValue)
            {
                DebugTools.FailAssertion(XCalculatable.WrappedCalculatable.Rl + " (" + XCalculatable.ChartWrapperType.ToString() + "), " + YCalculatable.WrappedCalculatable.Rl + " (" + YCalculatable.ChartWrapperType.ToString() + ")");
                traceId = 1u;
            }
            return traceId.Value;
        }
    }

    public event Action<ICalculatable> RequestEvaluation;

    public event Func<ICalculatable, string, IResultNode> GetValueOfIdentifierBefore;

    public event Action<ICalculatable> TreatAsUpToDate;

    public string Rl
    {
        [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("InlineArray temp slots: Mathcad puts the xmin buffer in local 2 and xmax in local 1")]
        get
        {
            if (DebugTools.DevAssert(XCalculatable != null && YCalculatable != null, null).Failed)
            {
                return null;
            }
            _nodeHandleMapper.Clear();
            uint handle = 1u;
            _componentHandle = _nodeHandleMapper.Map(this, handle++);
            _subscriptHandle = _nodeHandleMapper.Map(this, handle++);
            _traceHandle = _nodeHandleMapper.Map(this, handle++);
            _xyplotHandle = _nodeHandleMapper.Map(this, handle++);
            _xMinScaleHandle = _nodeHandleMapper.Map(this, handle++);
            _xMaxScaleHandle = _nodeHandleMapper.Map(this, handle++);
            _xMinHandle = _nodeHandleMapper.Map(this, handle++);
            _xMaxHandle = _nodeHandleMapper.Map(this, handle++);
            return string.Format("(fragment {0})", string.Format("(define:0x{0:x8} {1} {2})", _componentHandle, string.Concat(new string[6]
            {
                string.Format("(subscript:0x{0:x8}", _subscriptHandle),
                " ",
                ChartVariableWithLabel,
                " ",
                string.Format("(string \"{0}\"{1}:0x{2:x8})", TraceId, IdLabelsExtensions.EmptyLabelRl, _traceHandle),
                ")"
            }), string.Concat(new string[9]
            {
                string.Format("(eval (numeric (xyplot2:0x{0:x8} ", _xyplotHandle),
                _nodeHandleMapper.GetReplacedRl(XCalculatable, XCalculatable.RhsExpression),
                " ",
                _nodeHandleMapper.GetReplacedRl(YCalculatable, YCalculatable.RhsExpression),
                " (number 1) (number 1) ",
                string.Format("(op_scale:0x{0:x8} {1}xmin{2}:0x{3:x8} {4})", _xMinScaleHandle, "ui_chart_", IdLabelsExtensions.EmptyLabelRl, _xMinHandle, "(number 1)"),
                " ",
                string.Format("(op_scale:0x{0:x8} {1}xmax{2}:0x{3:x8} {4})", _xMaxScaleHandle, "ui_chart_", IdLabelsExtensions.EmptyLabelRl, _xMaxHandle, "(number 1)"),
                " 499)))"
            })));
        }
    }

    public void Commit()
    {
        if (RequestEvaluation != null)
        {
            RequestEvaluation(this);
        }
    }

    public void SetStatusSynchronized()
    {
        if (TreatAsUpToDate != null)
        {
            TreatAsUpToDate(this);
        }
    }

    public void SetSynchronizationStatus(SynchronizationStatus syncStatus)
    {
        SyncStatus = syncStatus;
    }

    public void SetCalculatingStatus(CalculatingStatus computingStatus)
    {
        CalcStatus = computingStatus;
    }

    public void SetResult(IResultNode result)
    {
        if (DebugTools.DevAssert(result is IEmptyResultNode, null).Failed)
        {
            return;
        }
        XCalculatable.SetResult(result);
        YCalculatable.SetResult(result);
    }

    public void SetError(EngineError error)
    {
        if (error != null)
        {
            if (_nodeHandleMapper.GetMappedEquation(error.NodeHandle) is IChartComponentCalculatableWrapper errorSource)
            {
                error.ErrorSource = errorSource;
                error.NodeHandle = _nodeHandleMapper.GetMappedNodeNandle(error.NodeHandle);
            }
            else if (error.NodeHandle == _xMinScaleHandle || error.NodeHandle == _xMaxScaleHandle)
            {
                IChartComponentCalculatableWrapper limit = _minMax.GetLimit((error.NodeHandle == _xMinScaleHandle) ? ChartWrapperType.XMin : ChartWrapperType.XMax);
                if (DebugTools.AssertNotNull(limit, null).Passed && DebugTools.AssertNotNull(limit.Error, null).Passed && (error.OriginalError == null || DebugTools.DevAssert(error.OriginalError.IsEquivalentTo(limit.Error), null).Failed))
                {
                    error.OriginalError = limit.Error;
                }
            }
            else if (error.ErrorSource == this)
            {
                DebugTools.DevAssert(error.NodeHandle <= _xyplotHandle, null);
                if (error.ErrorCode == "illegal_range")
                {
                    IChartComponentCalculatableWrapper limit = _minMax.GetLimit(ChartWrapperType.XMax) ?? _minMax.GetLimit(ChartWrapperType.XMin);
                    if (DebugTools.AssertNotNull(limit, null).Passed)
                    {
                        DebugTools.DevAssert(limit.Error == null, null);
                        limit.SetCustomError("chart_limits_too_close", error);
                    }
                }
                else
                {
                    error.NodeHandle = 0u;
                    error.Argument = 0u;
                }
            }
            else
            {
                DebugTools.FailAssertion(error.Message);
            }
        }
        CurrentError = error;
    }

    public void SetIdentifierLabels(IDictionary<ResolvedId, string[]> idLabelMap)
    {
        Dictionary<ICalculatable, IDictionary<ResolvedId, string[]>> labelsByCalculatable = new Dictionary<ICalculatable, IDictionary<ResolvedId, string[]>>();
        foreach (KeyValuePair<ResolvedId, string[]> item in idLabelMap)
        {
            ResolvedId key = item.Key;
            string[] value = item.Value;
            if (DebugTools.DevAssert(key.Calculatable == this, null).Failed)
            {
                continue;
            }
            ICalculatable mappedEquation = _nodeHandleMapper.GetMappedEquation((uint)key.Tag);
            if (mappedEquation == this)
            {
                if (key.Tag == _subscriptHandle)
                {
                    DebugTools.DevAssert(value.Length == 1 && IdLabelToStringConverter.ConvertBack(value[0], null) == IdLabels.Variable, null);
                }
                else
                {
                    DebugTools.DevAssert(value.Length == 0, null);
                }
                continue;
            }
            IChartComponentCalculatableWrapper chartComponentCalculatableWrapper = mappedEquation as IChartComponentCalculatableWrapper;
            if (DebugTools.AssertNotNull(chartComponentCalculatableWrapper, null).Passed)
            {
                IDictionary<ResolvedId, string[]> labels;
                if (labelsByCalculatable.ContainsKey(chartComponentCalculatableWrapper))
                {
                    labels = labelsByCalculatable[chartComponentCalculatableWrapper];
                }
                else
                {
                    labelsByCalculatable[chartComponentCalculatableWrapper] = labels = new Dictionary<ResolvedId, string[]>();
                }
                labels.Add(new ResolvedId
                {
                    Calculatable = chartComponentCalculatableWrapper,
                    Name = key.Name,
                    Tag = (int)_nodeHandleMapper.GetMappedNodeNandle((uint)key.Tag)
                }, value);
            }
        }
        labelsByCalculatable.Each(calcToLabelsPair =>
        {
            calcToLabelsPair.Key.SetIdentifierLabels(calcToLabelsPair.Value);
        });
    }

    public void SetAutoSelectAlgorithm(IDictionary<int, string> autoAlgorithmMap)
    {
    }

    public void SetRedefinitionWarnings(IList<EngineRedefInfo> warnings)
    {
        if (warnings.IsNotEmpty())
        {
            throw new NotImplementedException();
        }
    }

    public Pair<bool, bool> IsFragment
    {
        get
        {
            if (DebugTools.DevAssert(XCalculatable != null && YCalculatable != null, null).Failed)
            {
                return new Pair<bool, bool>
                {
                    First = true,
                    Second = false
                };
            }
            Pair<bool, bool> xIsFragment = XCalculatable.IsFragment;
            Pair<bool, bool> yIsFragment = YCalculatable.IsFragment;
            DebugTools.DevAssert(xIsFragment.First && yIsFragment.First, null);
            return new Pair<bool, bool>
            {
                First = true,
                Second = xIsFragment.Second && yIsFragment.Second
            };
        }
    }

    public bool IsConnectedToTheEngine
    {
        get
        {
            return _isConnectedToTheEngine;
        }
        set
        {
            _isConnectedToTheEngine = value;
            DebugTools.DevAssert(!_isConnectedToTheEngine || (XCalculatable != null && YCalculatable != null), null);
        }
    }

    public EngineError Error => CurrentError;

    public bool ContainsError(EngineError error)
    {
        return CurrentError == error;
    }

    private bool _isConnectedToTheEngine;

    public void ShowError(EngineError error)
    {
        if (DebugTools.DevAssert(error == CurrentError, null).Failed)
        {
            return;
        }
        ErrorOwners.Each(owner =>
        {
            owner.ShowError(error);
        });
    }

    public EngineError CurrentError
    {
        get
        {
            return _currentError;
        }
        private set
        {
            if (value != null && _currentError == value)
            {
                return;
            }
            _currentError = value;
            DebugTools.DevAssert(_currentError == null || _currentError.ErrorSource == this || _currentError.ErrorSource is IChartComponentCalculatableWrapper, null);
            UpdateChildren(ChartTraceDataToUpdate.Error);
        }
    }

    public void Dispose()
    {
        XCalculatable = null;
        YCalculatable = null;
        DebugTools.DevAssert(!IsConnectedToTheEngine, null);
    }

    private void HookupChild(IChartComponentCalculatableWrapper child)
    {
        if (child == null)
        {
            return;
        }
        child.AddAssociatedTrace(this);
        child.UpdateTraceWithDeserializedError += OnUpdateTraceWithDeserializedError;
    }

    private void UnHookupChild(IChartComponentCalculatableWrapper child)
    {
        if (child == null)
        {
            return;
        }
        child.UpdateTraceWithDeserializedError -= OnUpdateTraceWithDeserializedError;
        child.RemoveAssociatedTrace(this);
    }

    private void OnUpdateTraceWithDeserializedError(IChartComponentCalculatableWrapper wrapper, List<uint> traceIds)
    {
        DebugTools.DevAssert(wrapper.ChartWrapperType.IsTraceOrCommonType(), null);
        if (!traceIds.Contains(TraceId))
        {
            return;
        }
        EngineError error = wrapper.Error;
        if (DebugTools.AssertNotNull(error, null).Failed)
        {
            return;
        }
        EngineError engineError = null;
        if (Error == null)
        {
            engineError = error;
        }
        else if (Error.NodeHandle == 0 && error.NodeHandle == 0 && Error.ErrorCode == error.ErrorCode)
        {
            EngineError engineError2 = error.Clone();
            engineError2.ErrorSource = this;
            engineError = engineError2;
        }
        else
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }
        if (engineError != null)
        {
            _currentError = engineError;
        }
    }

    private void UpdateChildren(ChartTraceDataToUpdate dataToUpdate)
    {
        IChartComponentCalculatableWrapper[] children = new IChartComponentCalculatableWrapper[] { XCalculatable, YCalculatable };
        foreach (IChartComponentCalculatableWrapper child in children)
        {
            if (DebugTools.AssertNotNull(child, null).Passed)
            {
                child.UpdateAssociatedTraceData(dataToUpdate);
            }
        }
    }

    private EngineError _currentError;
}
