using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows.Threading;
using Quire.Wpf;

namespace Quire.Controls.ExcelComponent.Model;

internal static partial class ChartContainerModelUtils
{
    public static void WaitForChartImagesReady(ICollection<IPublicChartContainerModel> charts, Stopwatch sw)
    {
        if (charts.IsNullOrEmpty())
        {
            DebugTools.LogData("ChartComponentUtils.WaitForChartImagesReady: early return - charts is null or empty");
            return;
        }
        Dispatcher dispatcher = charts.First().Dispatcher;
        DebugTools.LogData("ChartComponentUtils.WaitForChartImagesReady: start - charts is not empty");
        DebugTools.DevAssert(true, null);
        int waitedMs = 0;
        ICollection<IPublicChartContainerModel> pending = null;
        int sleepCount = 0;
        int trials = 0;
        do
        {
            trials++;
            int previousCount = pending?.Count ?? (-1);
            pending = (pending ?? charts).Where(chartModel => !chartModel.IsImageReady).ToList();
            if (pending.Count == previousCount)
            {
                sleepCount++;
                waitedMs += 100;
                Thread.Sleep(100);
            }
            else
            {
                waitedMs = 0;
            }
            WpfUtils.DoEvents(dispatcher, (DispatcherPriority)10);
        }
        while (pending.IsNotEmpty() && waitedMs <= 30000);
        if (pending.Count == 0)
        {
            Thread.Sleep(100);
            WpfUtils.DoEvents(dispatcher, (DispatcherPriority)10);
        }
        string text = string.Format("sleepMsec: {0} | trials: {1} | sleepCnt: {2}", 100, trials, sleepCount);
        DebugTools.LogData("ChartComponentUtils.WaitForChartImagesReady end : " + text);
        if (sw != null)
        {
            // Mathcad has no code here; the test leaves its ldarg.1/pop.
        }
        DebugTools.DevAssert(waitedMs <= 30000, null);
    }
}
