#nullable disable
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Quire.Mirror;

namespace Quire.Native.PtcEquationEditor;

internal sealed partial class bs
{
    [MirrorVerified("Release IL")]
    internal static ReadOnlySpan<b> b<a, b>(in a value, int length)
    {
        return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<a, b>(ref Unsafe.AsRef(in value)), length);
    }

    [MirrorVerified("Release IL")]
    internal static ref b a<a, b>(ref a value, int index)
    {
        return ref Unsafe.Add(ref Unsafe.As<a, b>(ref value), index);
    }
}
