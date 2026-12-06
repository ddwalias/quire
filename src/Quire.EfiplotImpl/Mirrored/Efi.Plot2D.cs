#nullable disable
#pragma warning disable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Quire.Efi.CalculationAssistant;
using Quire.Mcd;
using Quire.Mpl.Run;

namespace Quire.Efi;

public partial class Plot2D
{
    private partial class RangeEnumerator : IEnumerator<double>, IEnumerator, IDisposable
    {
        private readonly RngVal m_range;

        private readonly int count;

        private int step;

        public double Current => m_range.get(step);

        object IEnumerator.Current => Current;

        public RangeEnumerator(RngVal range)
        {
            m_range = range;
            count = range.Rsize;
        }

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            return ++step < count;
        }

        public void Reset()
        {
            step = 0;
        }
    }

    private partial struct arg_desc
    {
        public int m_pos;

        public RngVal m_rng;

        public int rsize;

        public int m_idx;

        public void FetchInto(object[] args, int i)
        {
            args[m_pos] = m_rng.range_get(i);
        }

        public void Restore(object[] args)
        {
            args[m_pos] = m_rng;
        }
    }

    private partial struct args
    {
        public object[] argv;

        public arg_desc[] rngs;

        public int nrngs;

        public int jsize;

        public bool singleton;

        public object arg
        {
            get
            {
                if (!singleton)
                {
                    return argv;
                }
                return argv[0];
            }
        }

        public args(object v)
        {
            argv = v as object[];
            if (argv == null)
            {
                singleton = true;
                argv = new object[1] { v };
            }
            else
            {
                singleton = false;
            }
            int num = argv.Length;
            jsize = 1;
            rngs = null;
            nrngs = 0;
            for (int i = 0; i < num; i++)
            {
                if (argv[i] is RngVal rngVal)
                {
                    if (nrngs == 0)
                    {
                        rngs = new arg_desc[num - i];
                    }
                    rngs[nrngs].m_rng = rngVal;
                    rngs[nrngs].m_pos = i;
                    rngs[nrngs].m_idx = 0;
                    rngs[nrngs].rsize = rngVal.Rsize;
                    jsize *= rngVal.Rsize;
                    nrngs++;
                }
            }
        }

        public bool Incr()
        {
            int num = 0;
            do
            {
                if (++rngs[num].m_idx < rngs[num].rsize)
                {
                    rngs[num].FetchInto(argv, rngs[num].m_idx);
                    return true;
                }
                rngs[num].m_idx = 0;
                rngs[num].FetchInto(argv, 0);
            }
            while (++num < nrngs);
            return false;
        }

        public void Init()
        {
            for (int i = 0; i < nrngs; i++)
            {
                rngs[i].FetchInto(argv, 0);
            }
        }

        public void Restore()
        {
            for (int i = 0; i < nrngs; i++)
            {
                rngs[i].Restore(argv);
            }
        }
    }

    public double no_min_max;

    public double default_lo;

    public double default_hi;

    public int default_n;

    public Plot2D()
    {
        no_min_max = 0.0;
        default_lo = -10.0;
        default_hi = 10.0;
        default_n = 1000;
    }

    public RngVal plot_range(double lo, double hi, int n)
    {
        return RngVal.IncrRange(lo, (hi - lo) / (double)(n - 1), hi, Dim.identity);
    }

    private RngVal plot_range(double lo, double hi)
    {
        return plot_range(lo, hi, default_n);
    }

    private RngVal plot_range()
    {
        return plot_range(default_lo, default_hi, default_n);
    }

    private RngVal plot_range(int n)
    {
        return plot_range(default_lo, default_hi, n);
    }

    public RngVal plot_range(object[] args)
    {
        switch (args.Length)
        {
            case 0:
                return plot_range();
            case 1:
                return plot_range(((DimVal)args[0]).asInt(3u));
            case 2:
                return plot_range(((DimVal)args[0]).asReal(3u), ((DimVal)args[1]).asReal(4u));
            case 3:
                return plot_range(((DimVal)args[0]).asReal(3u), ((DimVal)args[1]).asReal(4u), ((DimVal)args[2]).asInt(5u));
            default:
                AppException.Raise((args.Length == 1) ? "too few arguments" : "too many arguments");
                return null;
        }
    }

    private object parametric_quickplot(object[] args)
    {
        switch (args.Length)
        {
            case 2:
                return parametric_quickplot((DimVal)args[0], (DimVal)args[1]);
            case 3:
                return parametric_plot((DimVal)args[0], (DimVal)args[1], (DimVal)args[2]);
            case 4:
                return parametric_quickplot((DimVal)args[0], (DimVal)args[1], ((DimVal)args[2]).asReal(3u), ((DimVal)args[3]).asReal(4u));
            case 5:
                return parametric_quickplot((DimVal)args[0], (DimVal)args[1], ((DimVal)args[2]).asReal(3u), ((DimVal)args[3]).asReal(4u), ((DimVal)args[4]).asInt(5u));
            default:
                AppException.Raise((args.Length < 2) ? "too few arguments" : "too many arguments");
                return null;
        }
    }

    private object parametric_quickplot(DimVal xf, DimVal yf)
    {
        return parametric_plot(xf, yf, plot_range());
    }

    private object parametric_quickplot(DimVal xf, DimVal yf, double lo, double hi)
    {
        return parametric_plot(xf, yf, plot_range(lo, hi));
    }

    private object parametric_quickplot(DimVal xf, DimVal yf, double lo, double hi, int n)
    {
        return parametric_plot(xf, yf, plot_range(lo, hi, n));
    }

    public object parametric_plot(DimVal xf, DimVal yf, DimVal points)
    {
        Function fn = xf.asFunction(1u);
        Function fn2 = yf.asFunction(2u);
        int isize = points.Isize;
        MatVal xValues = new MatVal(isize);
        MatVal yValues = new MatVal(isize);
        double xmin = double.PositiveInfinity;
        double xmax = double.NegativeInfinity;
        double ymin = double.PositiveInfinity;
        double ymax = double.NegativeInfinity;
        for (int i = 0; i < isize; i++)
        {
            DimVal p = points.iterator_get(i);
            eval(fn, p, i, xValues, ref xmin, ref xmax);
            eval(fn2, p, i, yValues, ref ymin, ref ymax);
        }
        MatVal result = new MatVal(7)
        {
            m_dim = Dim.identity
        };
        Dim dim = xValues.m_dim;
        Dim yDim = yValues.m_dim;
        xValues.m_dim = yDim;
        xValues.setcolumn(1, yValues);
        xValues.m_dim = Dim.identity;
        result.set_ptrs_1(0, xValues);
        result.set_1(1, (xmin == double.PositiveInfinity) ? no_min_max : xmin);
        result.set_1(2, (xmax == double.NegativeInfinity) ? no_min_max : xmax);
        result.set_1(3, 1.0, dim);
        result.set_1(4, (ymin == double.PositiveInfinity) ? no_min_max : ymin);
        result.set_1(5, (ymax == double.NegativeInfinity) ? no_min_max : ymax);
        result.set_1(6, 1.0, yDim);
        return result;
    }

    public object format_xy_plot(DimVal kind, DimVal xs, DimVal ys)
    {
        MatVal x = xs.asMatrix(1u);
        MatVal y = ys.asMatrix(2u);
        nan_fill(ref x, ref y);
        int rows = x.Rows;
        int cols = x.Cols;
        int cols2 = y.Cols;
        double num = double.PositiveInfinity;
        double maximum = double.NegativeInfinity;
        double minimum = double.PositiveInfinity;
        double otherValue = double.NegativeInfinity;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                double r = x.get_real(i, j);
                if (r > maximum)
                {
                    maximum = r;
                }
                if (r < num)
                {
                    num = r;
                }
                if (MatVal.IsPtrNan(ref r))
                {
                    object obj = x.get_2(i, j);
                    if (obj is RngVal)
                    {
                        x.set_2(i, j, MatVal.Singleton(NumVal.ZeroId));
                    }
                    else if (obj is MatVal)
                    {
                        AppException.Raise("may not be nested");
                    }
                }
            }
            for (int k = 0; k < cols2; k++)
            {
                double r2 = y.get_real(i, k);
                if (r2 > otherValue)
                {
                    otherValue = r2;
                }
                if (r2 < minimum)
                {
                    minimum = r2;
                }
                if (MatVal.IsPtrNan(ref r2))
                {
                    object value = y.get_2(i, k);
                    if (value is RngVal)
                    {
                        y.set_2(i, k, MatVal.Singleton(NumVal.ZeroId));
                    }
                    else if (value is MatVal)
                    {
                        AppException.Raise("may not be nested");
                    }
                }
            }
        }
        MatVal matVal = new MatVal(9);
        matVal.m_dim = Dim.identity;
        Dim d = x.DivideByDefaultDimension();
        Dim d2 = y.DivideByDefaultDimension();
        matVal.set_ptrs_1(0, x);
        matVal.set_ptrs_1(1, y);
        matVal.set_1(2, (num == double.PositiveInfinity) ? no_min_max : num);
        matVal.set_1(3, (maximum == double.NegativeInfinity) ? no_min_max : maximum);
        matVal.set_1(4, 1.0, d);
        matVal.set_1(5, (minimum == double.PositiveInfinity) ? no_min_max : minimum);
        matVal.set_1(6, (otherValue == double.NegativeInfinity) ? no_min_max : otherValue);
        matVal.set_1(7, 1.0, d2);
        matVal.set_1(8, kind);
        return matVal;
    }

    private void eval(Function fn, DimVal p, int i, MatVal xres, ref double xmin, ref double xmax)
    {
        try
        {
            object x = fn.DynCall(p);
            xres.set_1(i, x);
            double num = xres.get_real(i);
            if (num > xmax)
            {
                xmax = num;
            }
            if (num < xmin)
            {
                xmin = num;
            }
        }
        catch (Exception)
        {
            xres.set_1(i, NumVal.NaN);
        }
    }

    private object ev(Function f, DimVal p)
    {
        try
        {
            return f.DynCall(p);
        }
        catch (Exception)
        {
            return NumVal.mcNaN;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: the body matches Mathcad entry for entry (153 entries), but the lambda ordinal is 21, not Mathcad's 18 (<try_calc_mt_values>b__18_0): the three generated nested types (RangeEnumerator, arg_desc, args) compile before the hand-written members and shift the closure ordinal by three. Same blocker as MultiRangeEnumerator. Measured shapes: flat guard with return false, entry 2 (branch sense); nested guard with a TaskDefinition local, entry 31 (receiver order of Add and the object initializer temporary); nested guard with the initializer inside tasks.Add, body EQUAL but ldftn b__21_0 against b__18_0 at call 7.")]
    private bool try_calc_mt_values(Function xfn, Function yfn, int index_start, int size, DimVal points, ref MatVal xres, ref MatVal yres) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public object eval_parametric_plot(uint x_tag, DimVal xf, DimVal yf, DimVal points)
    {
        Function function = xf.asFunctionN(1, 1u);
        Function function2 = yf.asFunctionN(1, 2u);
        int isize = points.Isize;
        MatVal xres = MatVal.reserve(isize);
        MatVal yres = MatVal.reserve(isize);
        if (!try_calc_mt_values(function, function2, 0, isize, points, ref xres, ref yres))
        {
            if (Rts.IsCancellationRequested())
            {
                throw new AbortRequestedException();
            }
            for (int i = 0; i < isize; i++)
            {
                DimVal p = points.iterator_get(i);
                xres.PushRaw(ev(function, p));
                yres.PushRaw(ev(function2, p));
            }
        }
        if (isIdentityFunction(function) && !isIdentityFunction(function2))
        {
            massageData(x_tag, ref yres, ref xres, function2);
        }
        else if (isIdentityFunction(function2) && !isIdentityFunction(function))
        {
            massageData(x_tag, ref xres, ref yres, function);
        }
        else
        {
            massageData(x_tag, ref yres, ref xres, function2);
            massageData(x_tag, ref xres, ref yres, function);
        }
        return MatVal.Triple(new StrVal("parametric"), xres, yres);
    }

    private bool try_calc_mt_range(Function xf, Function yf, object[] args, arg_desc[] rngs, int nrngs, bool bmanyrng, out DimVal xs, out int xrngs, out DimVal ys, out int yrngs)
    {
        xs = null;
        ys = null;
        xrngs = 0;
        yrngs = 0;
        int count = rngs[0].rsize;
        if (bmanyrng)
        {
            for (int i = 1; i < nrngs; i++)
            {
                count *= rngs[i].rsize;
            }
        }
        if (count > CalculationAssistantAdHoc.Threads)
        {
            int threads = CalculationAssistantAdHoc.Threads;
            object[] xValues = new object[count];
            object[] yValues = new object[count];
            List<Interval> intervals = Interval.splitRange(0, count, threads);
            CalculationAssistantAdHoc assistant = CalculationAssistantAdHoc.Instance();
            if (assistant != null)
            {
                ThreadAbortException abortException = null;
                Exception exception = null;
                try
                {
                    List<TaskDefinition> tasks = new List<TaskDefinition>(intervals.Count);
                    for (int j = 0; j < intervals.Count; j++)
                    {
                        tasks.Add(new TaskDefinition
                        {
                            taskAction = (object source, object destination, CancellationToken token) =>
                            {
                                object[] inputs = source as object[];
                                object[] outputs = destination as object[];
                                Function xfn = inputs[0] as Function;
                                Function yfn = inputs[1] as Function;
                                int start = (int)inputs[2];
                                int end = (int)inputs[3];
                                object[] argValues = inputs[4] as object[];
                                object[] scratch = new object[argValues.Length];
                                for (int k = 0; k < argValues.Length; k++)
                                {
                                    scratch[k] = argValues[k];
                                }
                                object[] xOut = outputs[0] as object[];
                                object[] yOut = outputs[1] as object[];
                                if (bmanyrng)
                                {
                                    IEnumerator<object[]> enumerator = ArgumentEnumerator(scratch);
                                    for (int l = 0; l <= end && enumerator.MoveNext() && !token.IsCancellationRequested; l++)
                                    {
                                        if (l >= start)
                                        {
                                            xOut[l] = eval(xfn, enumerator.Current);
                                            yOut[l] = eval(yfn, enumerator.Current);
                                        }
                                    }
                                }
                                else
                                {
                                    arg_desc[] rangeArgs = inputs[5] as arg_desc[];
                                    for (int m = start; m <= end && !token.IsCancellationRequested; m++)
                                    {
                                        for (int n = 0; n < nrngs; n++)
                                        {
                                            rangeArgs[n].FetchInto(scratch, m);
                                        }
                                        xOut[m] = eval(xfn, scratch);
                                        yOut[m] = eval(yfn, scratch);
                                    }
                                }
                            },
                            inData = new object[6]
                            {
                                xf,
                                yf,
                                intervals[j].index_start,
                                intervals[j].index_end,
                                args,
                                rngs
                            },
                            outData = new object[2] { xValues, yValues }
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
                        throw abortException;
                    }
                    if (assistant.HasException(out exception))
                    {
                        assistant.Release();
                        throw exception;
                    }
                    assistant.Release();
                    MatVal xMat = MatVal.reserve(count);
                    MatVal yMat = MatVal.reserve(count);
                    for (int p = 0; p < count; p++)
                    {
                        xMat.PushRaw1(xValues[p]);
                        yMat.PushRaw1(yValues[p]);
                    }
                    if (bmanyrng)
                    {
                        object[] firstValues = new object[nrngs];
                        for (int q = 0; q < nrngs; q++)
                        {
                            firstValues[q] = rngs[q].m_rng.range_get(0);
                        }
                        DimVal o = eval(xf, firstValues) as DimVal;
                        xs = xMat.SetDim(DimVal.DimOf(o));
                        o = eval(yf, firstValues) as DimVal;
                        ys = yMat.SetDim(DimVal.DimOf(o));
                    }
                    else
                    {
                        xs = xMat;
                        ys = yMat;
                    }
                    xrngs = nrngs;
                    yrngs = nrngs;
                }
                return true;
            }
            return false;
        }
        return false;
    }

    private object[] BuildArguments(IEnumerator<double>[] arguments)
    {
        object[] array = new object[arguments.Length];
        for (int i = 0; i < arguments.Length; i++)
        {
            array[i] = new NumVal(arguments[i].Current);
        }
        return array;
    }

    private IEnumerator<object[]> ArgumentEnumerator(object[] ranges)
    {
        System.Diagnostics.Trace.Assert(ranges != null, "ranges != null");
        IEnumerator<double>[] array = new IEnumerator<double>[ranges.Length];
        int num = 1;
        for (int i = 0; i < ranges.Length; i++)
        {
            RngVal rngVal = ranges[i] as RngVal;
            if (rngVal == null)
            {
                AppException.Raise("too many range variables");
            }
            num *= rngVal.Rsize;
            array[i] = new RangeEnumerator(rngVal);
        }
        return MultiRangeEnumerator(array);
    }

    private void nan_fill(ref MatVal x, ref MatVal y)
    {
        int rows = x.Rows;
        int cols = x.Cols;
        int rows2 = y.Rows;
        int cols2 = y.Cols;
        if (rows == rows2)
        {
            return;
        }
        if (rows2 < rows)
        {
            y = y.ReAllocate(rows, cols2);
            for (int i = 0; i < cols2; i++)
            {
                for (int j = rows2; j < rows; j++)
                {
                    y.set_2(j, i, double.NaN);
                }
            }
            return;
        }
        x = x.ReAllocate(rows2, cols);
        for (int k = 0; k < cols; k++)
        {
            for (int l = rows; l < rows2; l++)
            {
                x.set_2(l, k, double.NaN);
            }
        }
    }

    public bool isIdentityFunction(Function fn)
    {
        try
        {
            if ((ev(fn, new NumVal(-123.4)) as NumVal).asReal() != -123.4)
            {
                return false;
            }
            if ((ev(fn, new NumVal(0)) as NumVal).asReal() != 0.0)
            {
                return false;
            }
            if ((ev(fn, new NumVal(567.8)) as NumVal).asReal() != 567.8)
            {
                return false;
            }
        }
        catch (Exception)
        {
            return false;
        }
        return true;
    }

    public object rangeize(Function f, object[] args)
    {
        int nrngs;
        return rangeize(f, args, out nrngs);
    }

    public object rangeize(Function f, object[] args, out int nrngs)
    {
        int num = args.Length;
        arg_desc[] array = null;
        nrngs = 0;
        for (int i = 0; i < num; i++)
        {
            if (args[i] is RngVal rngVal)
            {
                if (nrngs == 0)
                {
                    array = new arg_desc[num - i];
                }
                else if (rngVal != array[0].m_rng)
                {
                    AppException.Raise("too many range variables");
                }
                array[nrngs].m_rng = rngVal;
                array[nrngs].m_pos = i;
                array[nrngs].m_idx = 0;
                array[nrngs].rsize = rngVal.Rsize;
                nrngs++;
            }
        }
        if (nrngs == 0)
        {
            return f.Apply(args);
        }
        MatVal matVal = MatVal.reserve(array[0].rsize);
        for (int j = 0; j < array[0].rsize; j++)
        {
            for (int k = 0; k < nrngs; k++)
            {
                array[k].FetchInto(args, j);
            }
            object obj = null;
            try
            {
                obj = f.Apply(args);
            }
            catch (Exception)
            {
                obj = NumVal.mcNaN;
            }
            matVal.PushRaw1(obj);
        }
        for (int l = 0; l < nrngs; l++)
        {
            array[l].Restore(args);
        }
        return matVal;
    }

    public object range_eval(Function f, object args)
    {
        f.AssertFullApp(1);
        if (args == null)
        {
            return f.Call(args);
        }
        args args2 = new args(args);
        if (args2.nrngs == 0)
        {
            return f.Call(args);
        }
        MatVal matVal = MatVal.reserve(args2.jsize);
        args2.Init();
        do
        {
            matVal.PushRaw(f.Call(args2.arg));
        }
        while (args2.Incr());
        args2.Restore();
        return matVal;
    }

    private static object eval(Function xf, object[] argsX)
    {
        // The Release IL stores the result in this local and returns it after the try block.
        object obj = null;
        try
        {
            obj = xf.Apply(argsX);
        }
        catch (Exception)
        {
            obj = NumVal.mcNaN;
        }
        return obj;
    }

    public void massageData(uint error_handle, ref MatVal ys, ref MatVal xs, object Fd)
    {
        Function f = Fd as Function;
        double firstX = xs.get_real_mixed_handle(0, error_handle);
        double lastX = xs.get_real_mixed_handle(xs.Rows - 1, error_handle);
        double step = Math.PI / 7.0;
        int nanCount = 0;
        int probeCount = 5;
        // Mathcad allocates these method-level locals before the loop counters; the Release IL keeps that slot order.
        int[] flags;
        int inserted;
        for (int i = 1; i <= probeCount; i++)
        {
            NumVal leftProbe = ev(f, new NumVal(firstX - (double)i * step)) as NumVal;
            if (leftProbe == NumVal.mcNaN)
            {
                nanCount++;
            }
            NumVal rightProbe = ev(f, new NumVal(lastX + (double)i * step)) as NumVal;
            if (rightProbe == NumVal.mcNaN)
            {
                nanCount++;
            }
        }
        if (nanCount == 2 * probeCount)
        {
            return;
        }
        if (!(ys.get_1(0) is NumVal))
        {
            return;
        }
        flags = new int[ys.Rows];
        for (int j = 0; j < ys.Rows; j++)
        {
            flags[j] = 0;
        }
        inserted = 0;
        for (int k = 2; k < ys.Rows - 3; k++)
        {
            double yA = ys.get_real_mixed(k - 1);
            double yB = ys.get_real_mixed(k);
            double yC = ys.get_real_mixed(k + 1);
            double stepBC = yC - yB;
            double stepAB = yB - yA;
            if (!(yC * yB < 0.0) || !(stepBC * stepAB < 0.0))
            {
                continue;
            }
            double yD = ys.get_real_mixed(k - 2);
            double stepDA = yA - yD;
            if (!(stepDA * stepAB > 0.0))
            {
                continue;
            }
            double yE = ys.get_real_mixed(k + 2);
            double stepCE = yE - yC;
            double stepEF = ys.get_real_mixed(k + 3) - yE;
            if (!(stepCE * stepEF > 0.0) || !(stepCE * stepDA > 0.0))
            {
                continue;
            }
            double xB = xs.get_real_mixed(k);
            double xC = xs.get_real_mixed(k + 1);
            step = (xC - xB) / 10000.0;
            double previous = yC;
            bool monotone = true;
            nanCount = 0;
            for (int l = 1; l <= probeCount; l++)
            {
                double probeX = xC - (double)l * step;
                NumVal probe = ev(f, new NumVal(probeX)) as NumVal;
                if (probe == NumVal.mcNaN)
                {
                    nanCount++;
                    continue;
                }
                double probeY = probe.asReal();
                if (stepCE < 0.0)
                {
                    if (probeY < previous)
                    {
                        monotone = false;
                        break;
                    }
                }
                else if (probeY > previous)
                {
                    monotone = false;
                    break;
                }
                previous = probeY;
            }
            if (!monotone || nanCount == probeCount)
            {
                continue;
            }
            previous = yB;
            nanCount = 0;
            for (int m = 1; m < 5; m++)
            {
                double probeX2 = xB + (double)m * step;
                NumVal probe2 = ev(f, new NumVal(probeX2)) as NumVal;
                if (probe2 == NumVal.mcNaN)
                {
                    nanCount++;
                    continue;
                }
                double probeY2 = probe2.asReal();
                if (stepAB < 0.0)
                {
                    if (probeY2 > previous)
                    {
                        monotone = false;
                        break;
                    }
                }
                else if (probeY2 < previous)
                {
                    monotone = false;
                    break;
                }
                previous = probeY2;
            }
            if (monotone && nanCount != probeCount)
            {
                inserted++;
                flags[k++] = 1;
            }
        }
        if (inserted > 0)
        {
            MatVal ysOut = MatVal.reserve(ys.Rows + inserted);
            MatVal xsOut = MatVal.reserve(ys.Rows + inserted);
            for (int n = 0; n < ys.Rows; n++)
            {
                ysOut.PushRaw(ys.get_1(n));
                xsOut.PushRaw(xs.get_1(n));
                if (flags[n] == 1)
                {
                    ysOut.PushRaw1(NumVal.mcNaN);
                    xsOut.PushRaw1(NumVal.mcNaN);
                }
            }
            xs = xsOut;
            ys = ysOut;
        }
    }

    public void eval_range_plot(Function xf, Function yf, object[] args, out DimVal xs, out int xrngs, out DimVal ys, out int yrngs)
    {
        int argCount = args.Length;
        arg_desc[] rngs = null;
        int nrngs = 0;
        bool nonRange = false;
        bool manyRanges = false;
        for (int i = 0; i < argCount; i++)
        {
            RngVal rng = args[i] as RngVal;
            if (rng != null)
            {
                if (nrngs == 0)
                {
                    rngs = new arg_desc[argCount - i];
                }
                else if (rng != rngs[0].m_rng)
                {
                    if (nonRange)
                    {
                        AppException.Raise("too many range variables");
                    }
                    else
                    {
                        manyRanges = true;
                    }
                }
                rngs[nrngs].m_rng = rng;
                rngs[nrngs].m_pos = i;
                rngs[nrngs].m_idx = 0;
                rngs[nrngs].rsize = rng.Rsize;
                nrngs++;
            }
            else
            {
                nonRange = true;
            }
        }
        if (nrngs == 0)
        {
            xs = eval(xf, args) as DimVal;
            ys = eval(yf, args) as DimVal;
            xrngs = nrngs;
            yrngs = nrngs;
            return;
        }
        if (nonRange & manyRanges)
        {
            AppException.Raise("too many range variables");
        }
        if (!try_calc_mt_range(xf, yf, args, rngs, nrngs, manyRanges, out xs, out xrngs, out ys, out yrngs))
        {
            if (Rts.IsCancellationRequested())
            {
                throw new AbortRequestedException();
            }
            // The IL allocates the sizes and result matrices after the loop variables; a nested block gives that slot order.
            {
                int rsize = rngs[0].rsize;
                if (manyRanges)
                {
                    for (int k = 1; k < nrngs; k++)
                    {
                        rsize *= rngs[k].rsize;
                    }
                }
                MatVal xres = MatVal.reserve(rsize);
                MatVal yres = MatVal.reserve(rsize);
                if (manyRanges)
                {
                    IEnumerator<object[]> enumerator = ArgumentEnumerator(args);
                    while (enumerator.MoveNext())
                    {
                        xres.PushRaw(eval(xf, enumerator.Current) as DimVal);
                        yres.PushRaw(eval(yf, enumerator.Current) as DimVal);
                    }
                    object[] first = new object[argCount];
                    for (int k = 0; k < argCount; k++)
                    {
                        first[k] = rngs[k].m_rng.range_get(0);
                    }
                    DimVal template = eval(xf, first) as DimVal;
                    xs = xres.SetDim(DimVal.DimOf(template));
                    template = eval(yf, first) as DimVal;
                    ys = yres.SetDim(DimVal.DimOf(template));
                }
                else
                {
                    object[] scratch = new object[argCount];
                    for (int k = 0; k < argCount; k++)
                    {
                        scratch[k] = args[k];
                    }
                    for (int i = 0; i < rngs[0].rsize; i++)
                    {
                        for (int k = 0; k < nrngs; k++)
                        {
                            rngs[k].FetchInto(scratch, i);
                        }
                        xres.PushRaw1(eval(xf, scratch) as DimVal);
                        yres.PushRaw1(eval(yf, scratch) as DimVal);
                    }
                    xs = xres;
                    ys = yres;
                }
            }
            xrngs = nrngs;
            yrngs = nrngs;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: Mathcad keeps the odometer index a plain local and branches to the reset path with the yield as fall-through; Roslyn hoists the index into a state-machine field because its scope contains a yield. Measured: direct loop, entry 34 (index hoisted); goto restart, entry 49 (branch layout); continue-based reset, entry 49 (same layout). The iterator ordinal is also shifted by the three generated nested types (d__27 against Mathcad d__24).")]
    private IEnumerator<object[]> MultiRangeEnumerator(IEnumerator<double>[] arguments) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
