#nullable disable
#pragma warning disable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Quire.Mcd;
using Quire.Mpl.Run;

namespace Quire.Efi;

internal partial class RangeTrace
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

    public RangeTrace(Spec spec, Dim xDim, Dim yDim)
        : base(spec, xDim, yDim)
    {
        enumerator = PointEnumerator(spec.reserved as object[]);
    }

    public override void Process(Engine engine, int currentTrace)
    {
        engine.ProcessTrace(this, currentTrace);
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

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: MoveNext calls match Mathcad only with the yield inside the success branch, and then the index local is hoisted into a state-machine field (<index>5__2) because Roslyn hoists every local whose scope contains a yield; Mathcad keeps it a plain local. Moving the yield out of its scope changes the call order.")]
    private IEnumerator<object[]> MultiRangeEnumerator(IEnumerator<double>[] arguments) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private IEnumerator<object[]> ArgumentEnumerator(object[] ranges)
    {
        System.Diagnostics.Trace.Assert(ranges != null, "ranges != null");
        IEnumerator<double>[] array = new IEnumerator<double>[ranges.Length];
        int num = 1;
        for (int i = 0; i < ranges.Length; i++)
        {
            RngVal rngVal = ranges[i] as RngVal;
            num *= rngVal.Rsize;
            array[i] = new RangeEnumerator(rngVal);
        }
        Size = num;
        return MultiRangeEnumerator(array);
    }

    private IEnumerator<Pair<object>> PointEnumerator(object[] ranges)
    {
        IEnumerator<object[]> arguments = ArgumentEnumerator(ranges);
        while (arguments.MoveNext())
        {
            object xValue = Util.Evaluate(lambdaX, arguments.Current);
            object yValue = Util.Evaluate(lambdaY, arguments.Current);
            yield return new Pair<object>(xValue, yValue);
        }
    }
}
