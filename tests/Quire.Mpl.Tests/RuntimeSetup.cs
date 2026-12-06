using System.Runtime.CompilerServices;
using Quire.Mcd;

// Mathcad's runtime statics are not thread-safe (Dim.intern adds to a shared Hashtable unlocked, as the original
// does), so test classes must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Quire.Mpl.Tests;

/// <summary>
/// Dim's type initialiser reads the unit system of whichever thread touches Dim first. Run it once here, before any
/// test can reach it.
/// </summary>
internal static class RuntimeSetup
{
    [ModuleInitializer]
    internal static void Initialise()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Dim).TypeHandle);
    }
}
