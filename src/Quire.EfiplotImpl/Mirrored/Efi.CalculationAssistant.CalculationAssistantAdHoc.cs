#nullable disable
#pragma warning disable

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Microsoft.Win32;
using Quire.Mcd;
using Quire.Mpl.Run;

namespace Quire.Efi.CalculationAssistant;

public partial class CalculationAssistantAdHoc
{
    protected partial class InnerTask
    {
        public TaskDefinition taskDef { get; set; }

        public CancellationTokenSource cancelTokenSrc { get; set; }

        public int taskId { get; set; }
    }

    protected partial class ConcurrentQueueWithSignal
    {
        private ConcurrentQueue<ReadinessInfo> m_queue;

        private ManualResetEvent m_available;

        private object m_lock;

        public ConcurrentQueueWithSignal()
        {
            m_queue = new ConcurrentQueue<ReadinessInfo>();
            m_available = new ManualResetEvent(initialState: false);
            m_lock = new object();
        }

        public bool Wait(int timeout)
        {
            return m_available.WaitOne(timeout);
        }

        public void putToQueue(ReadinessInfo param)
        {
            lock (m_lock)
            {
                m_available.Reset();
                m_queue.Enqueue(param);
                if (m_queue.Count > 0)
                {
                    m_available.Set();
                }
            }
        }

        public void putToQueue(List<ReadinessInfo> param)
        {
            lock (m_lock)
            {
                m_available.Reset();
                foreach (ReadinessInfo item in param)
                {
                    m_queue.Enqueue(item);
                }
                if (m_queue.Count > 0)
                {
                    m_available.Set();
                }
            }
        }

        public bool getFromQueue(out ReadinessInfo param)
        {
            lock (m_lock)
            {
                m_available.Reset();
                if (m_queue.TryDequeue(out param))
                {
                    if (m_queue.Count > 0)
                    {
                        m_available.Set();
                    }
                    return true;
                }
                if (m_queue.Count > 0)
                {
                    m_available.Set();
                }
                return false;
            }
        }
    }

    protected partial class ReadinessInfo
    {
        public int subtaskNumber { get; set; }

        public Exception exception { get; set; }

        public ReadinessInfo()
        {
            exception = null;
        }
    }

    // Mathcad declares these literals as fields; they keep the member ordinal of the lambdas below.
    private const string PathToRegistrySettings = "SOFTWARE\\PTC\\Mathcad Prime\\PlotMultithreadingSettings";
    private const string DisableKey = "Disable";
    private const string MaxInstancesKey = "MaxInstances";
    private const string MaxThreadsKey = "MaxThreads";
    private const int defaultThreads = 4;
    private const int defaultMaxInstances = 1;
    private const string ms_threadName = "CalculationSubtaskThread";

    private static int ms_threads = 0;

    private static int ms_maxInstances = 0;

    private static int ms_isSettingsCalled = 0;

    private static object ms_lockSetup = new object();

    private static object ms_lockInstanceCounter = new object();

    private static int ms_instancesCounter = 0;

    private static readonly int ms_waitTimeout = 200;

    private static long ms_overheadTime_mksec = 0L;

    private ConcurrentQueueWithSignal m_queue;

    private List<InnerTask> m_innerTaskList;

    private CancellationTokenSource m_source;

    private List<Thread> m_thrds;

    private bool m_hasException;

    private Exception m_exception;

    private bool m_cancelIsSet;

    public static int Threads
    {
        get
        {
            setup();
            return ms_threads;
        }
    }

    internal static CalculationAssistantAdHoc Instance()
    {
        setup();
        lock (ms_lockInstanceCounter)
        {
            if (ms_instancesCounter < ms_maxInstances)
            {
                Interlocked.Increment(ref ms_instancesCounter);
                return new CalculationAssistantAdHoc();
            }
            return null;
        }
    }

    private CalculationAssistantAdHoc()
    {
        m_queue = new ConcurrentQueueWithSignal();
        m_hasException = false;
        m_exception = null;
    }

    public void StartTasks(List<TaskDefinition> listOfTasks)
    {
        if (listOfTasks.Count > ms_threads)
        {
            throw new ArgumentException($"Number of tasks {listOfTasks.Count} exceeds the limit {ms_threads}.");
        }
        m_innerTaskList = new List<InnerTask>(listOfTasks.Count);
        m_source = new CancellationTokenSource();
        _ = m_source.Token;
        m_hasException = false;
        m_exception = null;
        m_cancelIsSet = false;
        for (int i = 0; i < listOfTasks.Count; i++)
        {
            m_innerTaskList.Add(new InnerTask
            {
                taskDef = listOfTasks[i],
                cancelTokenSrc = m_source,
                taskId = i
            });
        }
        startThreads(m_innerTaskList);
        waitResultTasks();
    }

    public bool HasException(out Exception exception)
    {
        exception = (m_hasException ? m_exception : null);
        return m_hasException;
    }

    public void Abort()
    {
        if (!m_cancelIsSet)
        {
            m_source.Cancel();
            m_cancelIsSet = true;
        }
    }

    public void Release()
    {
        lock (ms_lockInstanceCounter)
        {
            Interlocked.Decrement(ref ms_instancesCounter);
        }
    }

    private void waitResultTasks()
    {
        int num = m_innerTaskList.Count;
        bool flag = false;
        while (num > 0)
        {
            bool isValid = m_queue.Wait(ms_waitTimeout);
            if (!flag)
            {
                flag = Rts.IsCancellationRequested();
                if (flag)
                {
                    m_hasException = true;
                    m_exception = new AbortRequestedException();
                    if (!m_cancelIsSet)
                    {
                        m_source.Cancel();
                        m_cancelIsSet = true;
                    }
                }
            }
            if (!isValid || !m_queue.getFromQueue(out var param))
            {
                continue;
            }
            num--;
            if (!m_hasException && param.exception != null)
            {
                if (!m_cancelIsSet)
                {
                    m_source.Cancel();
                    m_cancelIsSet = true;
                }
                m_hasException = true;
                m_exception = param.exception;
            }
        }
    }

    private static void setup()
    {
        lock (ms_lockSetup)
        {
            // Mathcad nests the settings read instead of returning early; the Release IL keeps that shape.
            if (Interlocked.CompareExchange(ref ms_isSettingsCalled, 1, 0) == 0)
            {
                ms_maxInstances = 1;
                ms_threads = 4;
                RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(PathToRegistrySettings);
                if (registryKey == null)
                {
                    registryKey = Registry.CurrentUser.OpenSubKey(PathToRegistrySettings);
                }
                if (registryKey != null)
                {
                    object value = registryKey.GetValue(MaxInstancesKey);
                    object maxThreadsValue = registryKey.GetValue(MaxThreadsKey);
                    object disableValue = registryKey.GetValue(DisableKey);
                    bool disabled = false;
                    if (disableValue != null)
                    {
                        try
                        {
                            disabled = Convert.ToInt32(disableValue) == 1;
                        }
                        catch (Exception)
                        {
                            disabled = false;
                        }
                        if (disabled)
                        {
                            ms_maxInstances = 0;
                        }
                    }
                    if (!disabled)
                    {
                        if (value != null)
                        {
                            try
                            {
                                ms_maxInstances = Convert.ToInt32(value);
                            }
                            catch (Exception)
                            {
                                ms_maxInstances = 1;
                            }
                            if (ms_maxInstances < 0)
                            {
                                ms_maxInstances = 1;
                            }
                        }
                        if (maxThreadsValue != null)
                        {
                            try
                            {
                                ms_threads = Convert.ToInt32(maxThreadsValue);
                            }
                            catch (Exception)
                            {
                                ms_threads = 4;
                            }
                            if (ms_threads < 2)
                            {
                                ms_threads = 4;
                            }
                        }
                    }
                }
            }
        }
    }

    private static void calculateOverhead()
    {
        int threads = Threads;
        int sampleCount = 400;
        object[] firstValues = new object[sampleCount];
        object[] secondValues = new object[sampleCount];
        List<Interval> intervals = Interval.splitRange(0, sampleCount, threads);
        CalculationAssistantAdHoc assistant = Instance();
        ms_overheadTime_mksec = 0L;
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        if (assistant != null)
        {
            ThreadAbortException abortException = null;
            Exception exception = null;
            try
            {
                List<TaskDefinition> tasks = new List<TaskDefinition>(intervals.Count);
                for (int i = 0; i < intervals.Count; i++)
                {
                    tasks.Add(new TaskDefinition
                    {
                        taskAction = (object source, object destination, CancellationToken token) =>
                        {
                            object[] range = source as object[];
                            object[] outputs = destination as object[];
                            int start = (int)range[0];
                            int end = (int)range[1];
                            object[] first = outputs[0] as object[];
                            object[] second = outputs[1] as object[];
                            // Mathcad tests the bound and the token at the foot of the loop; the Release IL keeps that shape.
                            int index = start;
                            while (index <= end && !token.IsCancellationRequested)
                            {
                                first[index] = 0;
                                second[index] = 0;
                                index++;
                            }
                        },
                        inData = new object[2]
                        {
                            intervals[i].index_start,
                            intervals[i].index_end
                        },
                        outData = new object[2] { firstValues, secondValues }
                    });
                }
                assistant.StartTasks(tasks);
            }
            catch (ThreadAbortException ex)
            {
                assistant.Abort();
                abortException = ex;
            }
            finally
            {
                if (abortException != null)
                {
                    assistant.Release();
                }
                if (assistant.HasException(out exception))
                {
                    assistant.Release();
                }
                else
                {
                    assistant.Release();
                    stopwatch.Stop();
                    ms_overheadTime_mksec = (long)((double)stopwatch.ElapsedTicks * (1000000.0 / (double)Stopwatch.Frequency));
                }
            }
        }
    }

    private void startThreads(List<InnerTask> innerTaskList)
    {
        int count = innerTaskList.Count;
        m_thrds = new List<Thread>();
        for (int i = 0; i < count; i++)
        {
            Thread thread = new Thread((object threadParam) =>
            {
                InnerTask innerTask = threadParam as InnerTask;
                TaskDefinition taskDef = innerTask.taskDef;
                Exception exception = null;
                try
                {
                    Dim.ThreadInit();
                    taskDef.taskAction(taskDef.inData, taskDef.outData, innerTask.cancelTokenSrc.Token);
                }
                catch (AbortRequestedException ex)
                {
                    exception = ex;
                }
                catch (ThreadAbortException ex2)
                {
                    exception = ex2;
                }
                catch (Exception ex3)
                {
                    exception = ex3;
                }
                m_queue.putToQueue(new ReadinessInfo
                {
                    subtaskNumber = innerTask.taskId,
                    exception = exception
                });
            }, Rts.m_worker_stack_size);
            m_thrds.Add(thread);
            thread.Name = ms_threadName;
            thread.Start(innerTaskList[i]);
        }
    }
}
