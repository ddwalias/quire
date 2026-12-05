using System;
using System.Windows;
using System.Runtime.InteropServices;
using Quire.Serialization;
using Quire.Calculation;
using Quire.FunctionalitiesLimitation;
using Quire.Automation;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.ChartAppLib;
using Quire.PersistentData;
using Quire.Core;
using Quire.OLE;
namespace Quire.Controls.ExcelComponent.Model;

public partial class ChartContainerModel
{
    public ChartContainerModel()
        : base(new global::Quire.PtcOleInterop.OleSite(), false)
    {
        _converter = new global::Quire.Calculation.Core.Trace2DResults.Trace2DResultConverter(new ChartResultConverterHelper(this));
    }

    protected override bool CheckOleActiveState => false;

    public bool IsImageFrozen => ImageFreezeSources != ImageFreezeSources.None;

    public void AddImageFreezeSource(ImageFreezeSources source, bool forceRun = false)
    {
        if (forceRun)
        {
            Run();
        }
        AddOrRemoveImageFreezeSource(source, add: true);
    }

    public void RemoveImageFreezeSource(ImageFreezeSources source)
    {
        AddOrRemoveImageFreezeSource(source, add: false);
    }

    public double[,] DataLimits
    {
        get
        {
            if (_dataLimitsDict.IsNullOrEmpty())
            {
                return null;
            }
            double[,] array = new double[4, 2];
            double[,] existingLimits = _dataLimitsDict.Values.First();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    array[i, j] = existingLimits[i, j];
                }
            }
            foreach (double[,] item in _dataLimitsDict.Values.Skip(1))
            {
                for (int k = 0; k < 4; k++)
                {
                    array[k, 0] = Math.Min(array[k, 0], item[k, 0]);
                    array[k, 1] = Math.Max(array[k, 1], item[k, 1]);
                }
            }
            return array;
        }
    }

    private ImageFreezeSources ImageFreezeSources { get; set; }

    internal ChartAppOLE ChartObject => (ChartAppOLE)GetOleObject(forceRun: true);

    public bool IsImageReady
    {
        get
        {
            try
            {
                bool isOleSiteManagerRunning = IsOleSiteManagerRunning;
                bool flag = !isOleSiteManagerRunning || ChartObject.isImageReady() != 0;
                if (flag)
                {
                    DebugTools.LogData(string.Format("ChartContainerModel.IsImageReady: IsOleSiteManagerRunning: {0}, returning {1}", isOleSiteManagerRunning, flag));
                }
                return flag;
            }
            catch (Exception ex)
            {
                DebugTools.LogData(string.Format("ChartContainerModel.IsImageReady: Exception {0}, returning true", ex.Message));
                DebugTools.FailAssertion(ex);
                return true;
            }
        }
    }

    public void ForceUnfreezeImage(bool force)
    {
        if (!IsOleSiteManagerRunning)
        {
            return;
        }
        ApplyImageFrozenState(force ? new bool?(false) : (bool?)null);
    }

    public override bool ShouldSkipUnchangedValueMultiThreaded(string place)
    {
        if (uint.TryParse(place, out var result))
        {
            lock (_dataLimitsLock)
            {
                return _dataLimitsDict.IsNotEmpty() && _dataLimitsDict.ContainsKey(result);
            }
        }
        return false;
    }

    private static ChartMinMax CreateEmptyChartMinMax()
    {
        return new ChartMinMax
        {
            m_X = new MinMax
            {
                m_Min = double.NaN,
                m_Max = double.NaN
            },
            m_Y = new MinMax
            {
                m_Min = double.NaN,
                m_Max = double.NaN
            },
            m_Y2 = new MinMax
            {
                m_Min = double.NaN,
                m_Max = double.NaN
            },
            m_Z = new MinMax
            {
                m_Min = double.NaN,
                m_Max = double.NaN
            }
        };
    }

    private void AddOrRemoveImageFreezeSource(ImageFreezeSources source, bool add)
    {
        bool isImageFrozen = IsImageFrozen;
        if (add)
        {
            if (source != ImageFreezeSources.AsynchronousCalculation && ImageFreezeSources.HasFlag(source & ~ImageFreezeSources.AsynchronousCalculation))
            {
                DebugTools.FailAssertionDoNotThrow(source.ToString() + " => " + ImageFreezeSources);
            }
            ImageFreezeSources |= source;
        }
        else
        {
            ImageFreezeSources &= ~source;
        }
        bool previousImageFrozenState = IsImageFrozen;
        if (previousImageFrozenState == isImageFrozen)
        {
            DebugTools.LogData(string.Format("ChartContainerModel.AddOrRemoveImageFreezeSource: {0}: Skip because no change", previousImageFrozenState));
        }
        else if (!IsOleSiteManagerRunning)
        {
            DebugTools.LogData(string.Format("ChartContainerModel.AddOrRemoveImageFreezeSource: {0}: Skip because not running", previousImageFrozenState));
        }
        else
        {
            ApplyImageFrozenState();
        }
    }

    private void ApplyImageFrozenState(bool? frozenOverride = null)
    {
        bool shouldFreeze = frozenOverride ?? IsImageFrozen;
        DebugTools.LogData(string.Format("ChartContainerModel.ApplyImageFrozenState: {0}: Start", shouldFreeze));
        try
        {
            if (shouldFreeze)
            {
                ChartObject.setFreezeImage();
            }
            else
            {
                ChartObject.setUnFreezeImage();
            }
        }
        catch (Exception ex)
        {
            DebugTools.FailAssertion(ex);
        }
        finally
        {
            // Debug.Assert is [Conditional("DEBUG")]: the call keeps the empty finally region in Release IL.
            System.Diagnostics.Debug.Assert(true);
        }
    }

    private void SetHelpServerPathIfRunning()
    {
        if (IsOleSiteManagerRunning && HelpServerPath.IsNotEmpty())
        {
            string text = HelpServerPath;
            if (text.Contains(Urls.DefaultUrlParam))
            {
                text = text.Substring(0, HelpServerPath.LastIndexOf(Urls.DefaultUrlParam, StringComparison.Ordinal));
            }
            ChartObject.setHelpPath(text);
        }
    }

    public void SetRect(Int32Rect rectInPixels)
    {
        try
        {
            DebugTools.LogData("ChartContainer.ApplyRect: Start: " + ((Int32Rect)rectInPixels).ToString());
            ChartObject.setRect(rectInPixels.Width, rectInPixels.Height);
            DebugTools.LogData("ChartContainer.ApplyRect: End: " + ((Int32Rect)rectInPixels).ToString());
        }
        catch (Exception ex)
        {
            DebugTools.LogData("ChartContainer.ApplyRect: Failed: " + ex.Message);
            DebugTools.FailAssertion(ex);
        }
    }

    private void SetTrace(uint traceId, global::Mathcad.IMatrixValue value, global::Quire.Calculation.IValueToIResultNodeTransform resultsTransform)
    {
        DebugTools.LogData(string.Format("ChartContainerModel.SetTrace: {0}: Start", traceId));
        if (!CurrentTraceIds.Contains(traceId))
        {
            return;
        }

        // Release IL casts through object: the Mathcad matrix type does not implement IAutomationValue, so the cast stays a castclass.
        IResultNode resultNode = resultsTransform.Transform((IAutomationValue)(object)value);
        string errorMessageCode;
        ITrace2DResultNode trace2DResultNode = _converter.ConvertToVectorsForm(resultNode as IMatrixResultNode, out errorMessageCode);
        if (errorMessageCode.IsNotEmpty())
        {
            throw new Exception(OleDataExchangeContainerModel<chartContainerType>.ConvertToEngineError(ChartComponentErrors.AddChartPrefix(errorMessageCode), 0));
        }

        string message = OleDataExchangeContainerModel<chartContainerType>.ConvertToEngineError("chart_only_nans_and_complex", 0);
        if (trace2DResultNode.DataPoints.RangePoints.CommonValuesType != ResultValueType.Numeric || trace2DResultNode.DataPoints.ResultPoints.CommonValuesType != ResultValueType.Numeric)
        {
            throw new Exception(message);
        }

        lock (_dataLimitsLock)
        {
            _dataLimitsDict = _dataLimitsDict ?? new Dictionary<uint, double[,]>();
            _dataLimitsDict[traceId] = new double[4, 2]
            {
                { trace2DResultNode.RangeAxisInfo.Min, trace2DResultNode.RangeAxisInfo.Max },
                { trace2DResultNode.ResultAxisInfo.Min, trace2DResultNode.ResultAxisInfo.Max },
                { trace2DResultNode.ResultAxisInfo.Min, trace2DResultNode.ResultAxisInfo.Max },
                { double.NaN, double.NaN },
            };
        }

        IList<IList<double>> rangeData = global::Quire.Calculation.Core.Trace2DResults.TraceResultAnalyzer.ToDoubleDataList(trace2DResultNode.DataPoints.RangePoints);
        IList<IList<double>> resultData = global::Quire.Calculation.Core.Trace2DResults.TraceResultAnalyzer.ToDoubleDataList(trace2DResultNode.DataPoints.ResultPoints);
        DebugTools.DevAssert(rangeData[0].Count == resultData[0].Count, null);
        int pointsPerRow = rangeData[0].Count;
        int rowCount = Math.Max(rangeData.Count, resultData.Count);
        int valueCount = pointsPerRow * rowCount;
        double[] xValues = new double[valueCount];
        double[] yValues = new double[valueCount];
        var sources = new[]
        {
            new { data = rangeData, arr = xValues },
            new { data = resultData, arr = yValues },
        };
        foreach (var source in sources)
        {
            IList<IList<double>> data = source.data;
            double[] arr = source.arr;
            int row = 0;
            int offset = 0;
            while (row < rowCount)
            {
                int index = (row < data.Count) ? row : (data.Count - 1);
                data[index].CopyTo(arr, offset);
                row++;
                offset += pointsPerRow;
            }
        }

        bool hasNumericPoint = false;
        for (int i = 0; i < valueCount && !hasNumericPoint; i++)
        {
            if (!double.IsNaN(xValues[i]) && !double.IsNaN(yValues[i]))
            {
                hasNumericPoint = true;
            }
        }

        if (!hasNumericPoint)
        {
            throw new Exception(message);
        }

        AddImageFreezeSource(ImageFreezeSources.AsynchronousCalculation);
        try
        {
            ChartMinMax minMax = CreateEmptyChartMinMax();
            minMax.m_X = new MinMax
            {
                m_Min = trace2DResultNode.RangeAxisInfo.Min,
                m_Max = trace2DResultNode.RangeAxisInfo.Max,
            };
            minMax.m_Y = new MinMax
            {
                m_Min = trace2DResultNode.ResultAxisInfo.Min,
                m_Max = trace2DResultNode.ResultAxisInfo.Max,
            };
            TraceData traceData = new TraceData
            {
                m_type = ChartAppType.xy_chart,
                m_minMax = minMax,
                m_arrXLength = xValues.Length,
                m_arrYLength = yValues.Length,
                m_arrZLength = 0,
                m_sectionLength = pointsPerRow,
                m_X = xValues,
                m_Y = yValues,
                m_Z = null,
                m_uniqueId = ChartTraceCalculatable.TraceIdForChartApp(traceId),
            };
            ChartObject.setTraceData(ref traceData);
        }
        catch (Exception ex)
        {
            RemoveImageFreezeSource(ImageFreezeSources.AsynchronousCalculation);
            if (ex is COMException)
            {
                throw new Exception(ComExceptionEngineErrorCode, ex);
            }

            throw;
        }
    }

    public void ClearTracesAndLimits()
    {
        DebugTools.LogData("ChartContainerModel.ClearTraces: Start");
        lock (_dataLimitsLock)
        {
            _dataLimitsDict = null;
        }

        AddImageFreezeSource(ImageFreezeSources.SynchronousUpdate);
        try
        {
            int num = 0;
            foreach (uint currentTraceId in CurrentTraceIds)
            {
                TraceData data = new TraceData
                {
                    m_type = ChartAppType.xy_chart,
                    m_minMax = CreateEmptyChartMinMax(),
                    m_arrXLength = 0,
                    m_arrYLength = 0,
                    m_arrZLength = 0,
                    m_sectionLength = 0,
                    m_X = null,
                    m_Y = null,
                    m_Z = null,
                    m_uniqueId = ChartTraceCalculatable.TraceIdForChartApp(currentTraceId),
                };
                ChartObject.setTraceData(ref data);
                num++;
            }

            // The block keeps the chart-object and ChartMinMax locals after the loop locals, and the chart-object local keeps the Mathcad call order (IL).
            {
                ChartAppOLE chartObject = ChartObject;
                ChartMinMax data2 = CreateEmptyChartMinMax();
                chartObject.setChartMinMax(ref data2);
            }
        }
        catch (Exception ex)
        {
            DebugTools.FailAssertion(ex);
        }
        finally
        {
            RemoveImageFreezeSource(ImageFreezeSources.SynchronousUpdate);
        }
    }
}
