#nullable disable
#pragma warning disable

using System;
using System.Collections.Generic;
using Quire.Mcd;

namespace Quire.Efi;

internal partial class VectorTrace
{
    public VectorTrace(Trace.Spec spec, Dim xDim, Dim yDim)
        : base(spec, xDim, yDim)
    {
        enumerator = PointEnumerator(spec.reserved);
    }

    public override void Process(Engine engine, int currentTrace)
    {
        engine.ProcessTrace(this, currentTrace);
    }

    private static void Fill(object[] array, object item)
    {
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = item;
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: Mathcad reuses the slots of the two evaluated values for the loop's point values; Roslyn gives the loop variables their own slots, and yield break exits take the inline ret rather than Mathcad's shared exit.")]
    private IEnumerator<Pair<object>> PointEnumerator(object argument) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
