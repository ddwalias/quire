using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Quire.Controls.Core;
using Quire.Calculation.Core;
using Quire.Calculation.Core.Trace2DResults;
using Quire.Undo;

namespace Quire.Controls.Plots.Presenter;

internal partial class PlotPresenter
{
    private readonly global::Quire.Controls.Plots.Presenter.IPlotView _view;
    private readonly global::Quire.Controls.Plots.Presenter.IPlotModel _model;
    private readonly Dictionary<IAxisModel, IPlotAxisView> _axesMap = new Dictionary<IAxisModel, IPlotAxisView>();
    private readonly Dictionary<ITraceModel, IPlotTrace> _tracesMap = new Dictionary<ITraceModel, IPlotTrace>();
    private readonly TraceStyleSelector _traceStyleSelector = new TraceStyleSelector();

    public PlotPresenter(IPlotView view, IPlotModel model)
    {
        _view = view;
        _model = model;
        BoundToEvents();
        _axesMap[_model.rangeAxis] = _view.RangeAxis;
        _axesMap[_model.PrimaryResultAxis] = _view.PrimaryResultAxis;
    }

    private void BoundToEvents()
    {
        BoundToAxisViewEvents(_view.RangeAxis, xAxis_EquationAdded, xAxis_EquationRemoved, xAxis_EquationContolChange);
        new AxisPresenter(_view.RangeAxis, _model.rangeAxis);
        BoundToAxisModelEvents(_model.rangeAxis);
        BoundToAxisViewEvents(_view.PrimaryResultAxis, PrimaryYAxis_EquationAdded, PrimaryYAxis_EquationRemoved, PrimaryYAxis_EquationContolChange);
        new AxisPresenter(_view.PrimaryResultAxis, _model.PrimaryResultAxis);
        BoundToAxisModelEvents(_model.PrimaryResultAxis);
        _view.HasOriginPositioningChanged += View_HasOriginPositioningChanged;
        _view.XLegendPositionsIndexChanged += View_XLegendPositionsIndexChanged;
        _view.YLegendPositionsIndexChanged += View_YLegendPositionsIndexChanged;
        _view.PlotTitlePositionsIndexChanged += View_TitlePositionsIndexChanged;
        _view.PlotLegendPositionsIndexChanged += View_PlotLegendPositionsIndexChanged;
        _view.BackgroundTypePropertyChanged += View_BackgroundTypePropertyChanged;
        if (_view.PlotLegend != null)
        {
            _view.PlotLegend.LegendWidthChanged += View_PlotLegendWidthChanged;
        }
        _model.DeserializationFinished += Model_DeserializationFinished;
        _model.DeserializationStarted += Model_DeserializationStarted;
    }

    private static void BoundToAxisViewEvents(IPlotAxisView axisView, Action<int, int> addedEventHandler, Action<IPlotEquation, int, int, Direction> removedEventHandler, Action<IPlotEquation> changedEventHandler)
    {
        axisView.RequestAddEquation += addedEventHandler;
        axisView.EquationRemoved += removedEventHandler;
        axisView.ActiveEquationChanged += changedEventHandler;
    }

    private void BoundToAxisModelEvents(IAxisModel axisModel)
    {
        axisModel.StartExpression.ValueChanged += () =>
        {
            AxisModelLimitsValueChanged(axisModel, isStart: true, isEnd: false);
        };
        axisModel.SecondTickExpression.ValueChanged += () =>
        {
            AxisModelLimitsValueChanged(axisModel, isStart: false, isEnd: false);
        };
        axisModel.EndExpression.ValueChanged += () =>
        {
            AxisModelLimitsValueChanged(axisModel, isStart: false, isEnd: true);
        };
    }

    private void View_YLegendPositionsIndexChanged(int newPositionIndex)
    {
        _model.PrimaryResultAxis.LegendPositionIndex = newPositionIndex;
    }

    private void View_XLegendPositionsIndexChanged(int newPositionIndex)
    {
        _model.rangeAxis.LegendPositionIndex = newPositionIndex;
    }

    private void View_TitlePositionsIndexChanged(LegendPositions.PlotTitlePosition newPosition)
    {
        _model.PlotTitleModel.Position = newPosition;
    }

    private void View_PlotLegendPositionsIndexChanged(int newPositionIndex)
    {
        _model.PlotLegendModel.Position = (LegendPositions.PlotLegendPosition)newPositionIndex;
    }

    private void View_PlotLegendWidthChanged(double width)
    {
        _model.PlotLegendModel.LegendWidth = width;
    }

    private void View_BackgroundTypePropertyChanged(BackgroundTypeE backgroundType)
    {
        _model.BackgroundType = backgroundType;
    }

    private void Model_DeserializationStarted()
    {
        _view.HasOriginPositioningChanged -= View_HasOriginPositioningChanged;
        _view.UpdateAxisOriginPositions(_model.HasOriginPositioning);
        _view.HasOriginPositioningChanged += View_HasOriginPositioningChanged;
        _view.PlotBackgroundType = _model.BackgroundType;
    }

    private void Model_DeserializationFinished()
    {
        _view.XLegendPositionsIndexChanged -= View_XLegendPositionsIndexChanged;
        _view.YLegendPositionsIndexChanged -= View_YLegendPositionsIndexChanged;
        _view.PlotTitlePositionsIndexChanged -= View_TitlePositionsIndexChanged;
        _view.PlotLegendPositionsIndexChanged -= View_PlotLegendPositionsIndexChanged;
        _view.XLegendPositionIndex = _model.rangeAxis.LegendPositionIndex;
        _view.YLegendPositionIndex = _model.PrimaryResultAxis.LegendPositionIndex;
        _view.PlotTitlePositionIndex = (int)_model.PlotTitleModel.Position;
        _view.PlotLegendPositionIndex = (int)_model.PlotLegendModel.Position;
        if (!double.IsNaN(_model.PlotLegendModel.LegendWidth))
        {
            _view.PlotLegend.LegendWidth = _model.PlotLegendModel.LegendWidth;
        }
        _view.XLegendPositionsIndexChanged += View_XLegendPositionsIndexChanged;
        _view.YLegendPositionsIndexChanged += View_YLegendPositionsIndexChanged;
        _view.PlotTitlePositionsIndexChanged += View_TitlePositionsIndexChanged;
        _view.PlotLegendPositionsIndexChanged += View_PlotLegendPositionsIndexChanged;
    }

    private void View_HasOriginPositioningChanged(bool hasOriginPositioningValue)
    {
        _model.HasOriginPositioning = hasOriginPositioningValue;
    }

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.Presenter.PlotPresenter+AddItemCommand, Ptc.Controls.Plots")]
    private partial class AddItemCommand : IUndoableCommand
    {
        private readonly PlotPresenter _presenter;
        private readonly IAxisModel _axis;
        private readonly IAxisModel _otherAxis;
        private readonly IPlotLegendModel _plotLegend;
        private readonly int _index;
        private ITraceModel _trace;
        private IEquationListItem _item;
        private readonly int _previousIndex;

        public AddItemCommand(PlotPresenter presenter, IAxisModel axis, IAxisModel otherAxis, IPlotLegendModel plotLegend, int index, int previousIndex)
        {
            _presenter = presenter;
            _axis = axis;
            _otherAxis = otherAxis;
            _plotLegend = plotLegend;
            _index = index;
            _previousIndex = previousIndex;
        }

        public bool Do()
        {
            _item = _presenter.GetViewAxis(_axis).AddEquation(_index);
            _axis.AddEquation(_item.Equation, _index);
            _trace = _presenter.HandleEquationAdded(_axis, _otherAxis, _plotLegend, null, _index);
            return true;
        }

        public void Undo()
        {
            IEquationItem eq_item = _axis.Equations.FirstOrDefault(item => item.Equation == _item.Equation);
            _presenter.GetViewAxis(_axis).RemoveEquation(_index, _previousIndex, Direction.Indeterminate);
            _presenter.HandleEquationRemoved(_plotLegend, eq_item, _axis.Type, _otherAxis.Type);
        }

        public void Redo()
        {
            _item.ClearTraces();
            _presenter.GetViewAxis(_axis).AddEquation(_index, _item);
            _axis.AddEquation(_item.Equation, _index);
            _presenter.HandleEquationAdded(_axis, _otherAxis, _plotLegend, _trace, _index);
        }

        public string Name => "AddItemCommand";
    }

    [global::Quire.Mirror.MirrorOf("Ptc.Controls.Plots.Presenter.PlotPresenter+RemoveItemCommand, Ptc.Controls.Plots")]
    private partial class RemoveItemCommand : IUndoableCommand
    {
        private readonly PlotPresenter _presenter;
        private readonly IAxisModel _axis;
        private readonly IAxisModel _otherAxis;
        private readonly IPlotLegendModel _plotLegend;
        private readonly int _index;
        private ITraceModel _trace;
        private readonly IPlotEquation _equation;
        private IEquationListItem _item;
        private readonly int _previousItemIndex;
        private readonly Direction _direction;

        public RemoveItemCommand(PlotPresenter presenter, IAxisModel axis, IAxisModel otherAxis, IPlotLegendModel plotLegend, int index, IPlotEquation equation, int priviousItemIndex, Direction direction)
        {
            _presenter = presenter;
            _axis = axis;
            _otherAxis = otherAxis;
            _plotLegend = plotLegend;
            _index = index;
            _equation = equation;
            _previousItemIndex = priviousItemIndex;
            _direction = direction;
        }

        public bool Do()
        {
            IEquationItem eq_item = _axis.Equations.FirstOrDefault(item => item.Equation == _equation);
            _item = _presenter.GetViewAxis(_axis).RemoveEquation(_index, _previousItemIndex, _direction);
            _trace = _presenter.HandleEquationRemoved(_plotLegend, eq_item, _axis.Type, _otherAxis.Type);
            return true;
        }

        public void Undo()
        {
            _item.ClearTraces();
            _presenter.GetViewAxis(_axis).AddEquation(_index, _item);
            _axis.AddEquation(_item.Equation, _index);
            _presenter.HandleEquationAdded(_axis, _otherAxis, _plotLegend, _trace, _index);
            if (_trace != null)
            {
                ResultManager.DispatchResult(_trace);
            }
        }

        public void Redo()
        {
            Do();
        }

        public string Name => "RemoveItemCommand";
    }

    private void PrimaryYAxis_EquationAdded(int index, int previousIndex)
    {
        CommandBuffer.Execute(new AddItemCommand(this, _model.PrimaryResultAxis, _model.rangeAxis, _model.PlotLegendModel, index, previousIndex));
        if (_view.ActivePlotEquation == null)
        {
            _view.ActivePlotEquation = GetViewAxis(_model.PrimaryResultAxis)[0];
        }
    }

    private void xAxis_EquationAdded(int index, int previousIndex)
    {
        CommandBuffer.Execute(new AddItemCommand(this, _model.rangeAxis, _model.PrimaryResultAxis, _model.PlotLegendModel, index, previousIndex));
    }

    private void xAxis_EquationRemoved(IPlotEquation equation, int deletedItemIndex, int priviousItemIndex, Direction direction)
    {
        CommandBuffer.Execute(new RemoveItemCommand(this, _model.rangeAxis, _model.PrimaryResultAxis, _model.PlotLegendModel, deletedItemIndex, equation, priviousItemIndex, direction));
    }

    private void xAxis_EquationContolChange(IPlotEquation equation)
    {
        IEquationItem equationItem = _model.rangeAxis.Equations.FirstOrDefault((IEquationItem item) => item.Equation == equation);
        if (equationItem != null)
        {
            HandleSelectTraces(equationItem.Traces);
        }
    }

    private void PrimaryYAxis_EquationContolChange(IPlotEquation equation)
    {
        IEquationItem equationItem = _model.PrimaryResultAxis.Equations.FirstOrDefault((IEquationItem item) => item.Equation == equation);
        if (equationItem != null)
        {
            HandleSelectTraces(equationItem.Traces);
        }
    }

    private void PrimaryYAxis_EquationRemoved(IPlotEquation equation, int deletedItemIndex, int previousItemIndex, Direction direction)
    {
        CommandBuffer.Execute(new RemoveItemCommand(this, _model.PrimaryResultAxis, _model.rangeAxis, _model.PlotLegendModel, deletedItemIndex, equation, previousItemIndex, direction));
    }

    private ITraceModel HandleEquationAdded(IAxisModel axis1, IAxisModel axis2, IPlotLegendModel plotLegendModel, ITraceModel trace, int index)
    {
        if (axis2.Equations.Count() == 0)
        {
            return null;
        }
        int index2;
        int num;
        if (index >= axis2.Equations.Count())
        {
            num = axis2.Equations.Count() - 1;
            index2 = index - num;
        }
        else
        {
            num = index;
            index2 = 0;
        }
        IEquationItem equationItem = axis1.Equations.ElementAt(index);
        IEquationItem equationItem2 = axis2.Equations.ElementAt(num);
        int tracesOnAxis = _model.Traces.Count((ITraceModel traceModel) => traceModel.GetAxis(AxesTypeToIndex.Index(axis1.Type)) == axis1);
        bool isLastEquation = axis1.Equations.Count() - 1 == tracesOnAxis;
        if (isLastEquation)
        {
            if (trace == null)
            {
                trace = AxesTypeToIndex.Index(axis1.Type) == AxesIndex.Range ? AddTrace(axis1, equationItem, axis2, equationItem2) : AddTrace(axis2, equationItem2, axis1, equationItem);
            }
            else
            {
                _model.AddTrace(trace);
            }
            IPlotTrace plotTrace = _view.AddTrace();
            plotTrace.SetEquation(axis1.Type, equationItem.Equation);
            plotTrace.SetEquation(axis2.Type, equationItem2.Equation);
            if (AxesTypeToIndex.Index(axis1.Type) == AxesIndex.Range)
            {
                plotTrace.SetAxis(GetViewAxis(axis1), GetViewAxis(axis2));
            }
            else
            {
                plotTrace.SetAxis(GetViewAxis(axis2), GetViewAxis(axis1));
            }
            _tracesMap[trace] = plotTrace;
            new TracePresenter(plotTrace, trace);
            _view.FireCalculatableAdded(trace);
            trace.AnalyzedDataChanged += SetCommonRange;
            trace.ValidateTraceVsPlotType += () =>
            {
                CheckTraceVsPlotType(trace);
            };
            equationItem.AddTrace(trace);
            equationItem2.AddTrace(trace, index2);
            GetViewAxis(axis1).AddTraceToEquation(GetViewTrace(trace), equationItem.Equation);
            GetViewAxis(axis2).AddTraceToEquation(GetViewTrace(trace), equationItem2.Equation, index2);
            IPlotLegendItem legendItem = _view.PlotLegend.AddNewItemToPlotLegend(index, GetViewTrace(trace));
            plotLegendModel.AddLegendItem(legendItem, index);
            RearrangeTraces(axis2);
            return trace;
        }
        RearrangeTraces(axis1);
        return null;
    }

    private ITraceModel AddTrace(IAxisModel axis1, IEquationItem equation1, IAxisModel axis2, IEquationItem equation2)
    {
        TraceType defaultTraceType = _model.GetDefaultTraceType();
        ITraceModel traceModel = _model.AddTrace(axis1, equation1, axis2, equation2);
        _traceStyleSelector.ApplyNextStyle(traceModel);
        traceModel.Type = defaultTraceType;
        return traceModel;
    }

    private void HandleSelectTraces(IEnumerable<ITraceModel> Traces)
    {
        List<IPlotTrace> list = new List<IPlotTrace>();
        foreach (ITraceModel Trace in Traces)
        {
            list.Add(GetViewTrace(Trace));
        }
        _view.SelectedTraces = list;
    }

    private ITraceModel HandleEquationRemoved(IPlotLegendModel plotLegendModel, IEquationItem eq_item, AxesType eqAxis, AxesType otherAxis)
    {
        IAxisModel axis = eq_item.Traces.First().GetAxis(AxesTypeToIndex.Index(eqAxis));
        int equationIndex = axis.Equations.ToList().IndexOf(eq_item);
        ITraceModel firstTrace = _model.FirstTraceInAppearanceOrder();
        axis.RemoveEquation(eq_item);
        IAxisModel otherAxisModel = eq_item.Traces.First().GetAxis(AxesTypeToIndex.Index(otherAxis));
        if (_model.Traces.Count() > otherAxisModel.Equations.Count())
        {
            ITraceModel trace = eq_item.Traces.First();
            trace.AnalyzedDataChanged -= SetCommonRange;
            eq_item.RemoveTrace(0);
            IEquationItem equationItem = otherAxisModel.Equations.First(eq => eq.Equation == trace.GetEquation(AxesTypeToIndex.Index(otherAxis)));
            int traceIndex = equationItem.Traces.ToList().IndexOf(trace);
            RemoveTraceFromEquation(traceIndex, equationItem, otherAxisModel);
            RemovePlotLegendItemFromPlotLegend(plotLegendModel, trace);
            _model.RemoveTrace(trace);
            SetCommonRange(trace);
            _view.RemoveTrace(GetViewTrace(trace));
            _view.FireCalculatableRemoved(trace);
            ITraceModel newFirstTrace = _model.FirstTraceInAppearanceOrder();
            if (firstTrace != newFirstTrace && AxesTypeToIndex.Index(eqAxis) == AxesIndex.Range)
            {
                newFirstTrace.RecalculateResultOnPlotTypeChange();
            }
            RearrangeTraces(otherAxisModel);
            return trace;
        }
        List<IEquationItem> equations = axis.Equations.ToList();
        IEquationItem replacement = equations[equationIndex >= equations.Count ? equations.Count - 1 : equationIndex];
        foreach (ITraceModel eqTrace in eq_item.Traces)
        {
            eqTrace.SetEquation(AxesTypeToIndex.Index(eqAxis), replacement);
            GetViewTrace(eqTrace).SetEquation(eqAxis, replacement.Equation);
            if (equationIndex >= equations.Count)
            {
                replacement.AddTrace(eqTrace);
                GetViewAxis(eqTrace.GetAxis(AxesTypeToIndex.Index(eqAxis))).AddTraceToEquation(GetViewTrace(eqTrace), replacement.Equation);
            }
            else
            {
                replacement.AddTrace(eqTrace, 0);
                GetViewAxis(eqTrace.GetAxis(AxesTypeToIndex.Index(eqAxis))).AddTraceToEquation(GetViewTrace(eqTrace), replacement.Equation, 0);
            }
        }
        RearrangeTraces(axis);
        return null;
    }

    private void RemovePlotLegendItemFromPlotLegend(IPlotLegendModel plotLegendModel, ITraceModel trace)
    {
        IPlotLegendItem legendItem = _view.PlotLegend.RemoveTraceFromPlotLegend(GetViewTrace(trace));
        plotLegendModel.RemoveLegendItem(legendItem);
    }

    private void AddTraceToEquation(ITraceModel trace, IEquationItem equationItem, IAxisModel axis)
    {
        equationItem.AddTrace(trace);
        GetViewAxis(axis).AddTraceToEquation(GetViewTrace(trace), equationItem.Equation);
    }

    private void AddTraceToEquation(ITraceModel trace, IEquationItem equationItem, IAxisModel axis, int index)
    {
        equationItem.AddTrace(trace, index);
        GetViewAxis(axis).AddTraceToEquation(GetViewTrace(trace), equationItem.Equation, index);
    }

    private void RemoveTraceFromEquation(int traceIndex, IEquationItem equationItem, IAxisModel axis)
    {
        equationItem.RemoveTrace(traceIndex);
        GetViewAxis(axis).RemoveTraceFromEquation(traceIndex, equationItem.Equation);
    }

    private void RearrangeTraces(IAxisModel axis)
    {
        int num = 0;
        IEnumerable<IEquationItem> equations = axis.Equations;
        foreach (IEquationItem item in equations)
        {
            num++;
            if (equations.Count() <= num)
            {
                break;
            }
            IEquationItem equationItem = equations.ElementAt(num);
            switch (item.Traces.Count())
            {
            case 0:
                if (equationItem != null && equationItem.Traces.Count() != 0)
                {
                    MoveFirstTrace(equationItem, item, axis);
                }
                break;
            default:
                if (equationItem != null)
                {
                    MoveAllButFirstTrace(item, equationItem, axis);
                }
                break;
            case 1:
                break;
            }
        }
    }

    private void MoveFirstTrace(IEquationItem source, IEquationItem target, IAxisModel axis)
    {
        ITraceModel traceModel = source.Traces.First();
        if (traceModel != null)
        {
            traceModel.SetEquation(AxesTypeToIndex.Index(axis.Type), target);
            GetViewTrace(traceModel).SetEquation(axis.Type, target.Equation);
            RemoveTraceFromEquation(0, source, axis);
            AddTraceToEquation(traceModel, target, axis);
        }
    }

    private void MoveAllButFirstTrace(IEquationItem source, IEquationItem target, IAxisModel axis)
    {
        List<ITraceModel> list = source.Traces.Skip(1).ToList();
        int num = 0;
        // Enumerating through IEnumerable<T> is what Mathcad's IL calls; a List<T> loop differs.
        foreach (ITraceModel item in (IEnumerable<ITraceModel>)list)
        {
            item.SetEquation(AxesTypeToIndex.Index(axis.Type), target);
            GetViewTrace(item).SetEquation(axis.Type, target.Equation);
            RemoveTraceFromEquation(1, source, axis);
            AddTraceToEquation(item, target, axis, num++);
        }
    }

    private IPlotAxisView GetViewAxis(IAxisModel axisModel)
    {
        return _axesMap[axisModel];
    }

    private IPlotTrace GetViewTrace(ITraceModel traceModel)
    {
        return _tracesMap[traceModel];
    }

    private void SetCommonRange(ITraceModel traceModel)
    {
        IAxisModel xAxis = traceModel.GetAxis(AxesIndex.Range);
        IAxisModel yAxis = traceModel.GetAxis(AxesIndex.Result);
        IEnumerable<ITraceModel> traces = _model.Traces.Where((ITraceModel trace) => xAxis == trace.GetAxis(AxesIndex.Range) || yAxis == trace.GetAxis(AxesIndex.Result));
        SetRangeAxisCommonRange(traces, xAxis);
        SetResultAxisCommonRange(traces, yAxis);
    }

    private void AxisModelLimitsValueChanged(IAxisModel axisModel, bool isStart, bool isEnd)
    {
        DebugTools.DevAssert(!isStart || !isEnd, null);
        if (isStart)
        {
            axisModel.StartValueChanged();
        }
        AxesType type = axisModel.Type;
        AxesIndex axesIndex = AxesTypeToIndex.Index(type);
        IEnumerable<ITraceModel> enumerable = _model.Traces.Where((ITraceModel trace) => trace.GetAxis(axesIndex) == axisModel);
        switch (axesIndex)
        {
            case AxesIndex.Range:
                if (isStart | isEnd)
                {
                    enumerable.Each((ITraceModel trace) =>
                    {
                        trace.RangeAxisLimitValueChanged();
                    });
                }
                SetRangeAxisCommonRange(enumerable, axisModel);
                break;
            case AxesIndex.Result:
                if (isStart | isEnd)
                {
                    enumerable.Each((ITraceModel trace) =>
                    {
                        trace.ResultAxisLimitValueChanged();
                    });
                }
                SetResultAxisCommonRange(enumerable, axisModel);
                break;
        }
    }

    private static void SetRangeAxisCommonRange(IEnumerable<ITraceModel> traces, IAxisModel xAxis)
    {
        Func<ITraceModel, double?> minSelector;
        if (xAxis.Scaling == AxisScaling.Linear)
        {
            minSelector = (ITraceModel trace) =>
            {
                // The IL re-reads TopLeft after the NaN check.
                Point topLeft = trace.TopLeft;
                if (!double.IsNaN(topLeft.X))
                {
                    topLeft = trace.TopLeft;
                    return topLeft.X;
                }
                return (double?)null;
            };
        }
        else
        {
            minSelector = (ITraceModel trace) => trace.MinPositiveX;
        }
        SetCommonRange(traces, xAxis, minSelector, (ITraceModel trace) =>
        {
            Point bottomRight = trace.BottomRight;
            if (!double.IsNaN(bottomRight.X))
            {
                bottomRight = trace.BottomRight;
                return bottomRight.X;
            }
            return (double?)null;
        });
    }

    private static void SetResultAxisCommonRange(IEnumerable<ITraceModel> traces, IAxisModel yAxis)
    {
        Func<ITraceModel, double?> minSelector;
        if (yAxis.Scaling == AxisScaling.Linear)
        {
            minSelector = (ITraceModel trace) =>
            {
                // The IL re-reads TopLeft after the NaN check.
                Point topLeft = trace.TopLeft;
                if (!double.IsNaN(topLeft.Y))
                {
                    topLeft = trace.TopLeft;
                    return topLeft.Y;
                }
                return (double?)null;
            };
        }
        else
        {
            minSelector = (ITraceModel trace) => trace.MinPositiveY;
        }
        SetCommonRange(traces, yAxis, minSelector, (ITraceModel trace) =>
        {
            Point bottomRight = trace.BottomRight;
            if (!double.IsNaN(bottomRight.Y))
            {
                bottomRight = trace.BottomRight;
                return bottomRight.Y;
            }
            return (double?)null;
        });
    }

    private static void SetCommonRange(IEnumerable<ITraceModel> traces, IAxisModel axis, Func<ITraceModel, double?> minSelector, Func<ITraceModel, double?> maxSelector)
    {
        double? start = traces.Min(minSelector);
        double? end = traces.Max(maxSelector);
        axis.SetRange(start, end);
    }

    private void CheckTraceVsPlotType(ITraceModel traceModel)
    {
        ITraceModel firstTrace = _model.FirstTraceInAppearanceOrder();
        if (firstTrace == null)
        {
            return;
        }
        if (firstTrace != traceModel)
        {
            if ((firstTrace.XIsDiscrete && _model.rangeAxis.Equations.Count() > 1) || (firstTrace.YIsDiscrete && _model.PrimaryResultAxis.Equations.Count() > 1))
            {
                throw new PlotInvalidResultException("PlotControl.Error.ShouldHaveOnlyOneLabelVector");
            }
            return;
        }
        if (firstTrace.XIsDiscrete ^ _model.rangeAxis.IsDiscrete || firstTrace.YIsDiscrete ^ _model.PrimaryResultAxis.IsDiscrete)
        {
            foreach (ITraceModel trace in _model.Traces)
            {
                if (firstTrace != trace)
                {
                    trace.RecalculateResultOnPlotTypeChange();
                }
            }
        }
    }
}

