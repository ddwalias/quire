#nullable disable
#pragma warning disable

using System;
using System.Runtime.InteropServices;
using Quire.Automation;

namespace Quire;

internal partial class MathcadPrimeClassFactoryObsolete
{
    public int CreateInstance(nint pUnkOuter, ref Guid riid, out nint ppvObject)
    {
        ppvObject = IntPtr.Zero;
        if (pUnkOuter != IntPtr.Zero)
        {
            Marshal.ThrowExceptionForHR(-2147221232);
        }
        if (riid == new Guid("A027C8B4-F77A-4b1e-BE41-8B76FC865F25") || riid == new Guid("A297208B-C701-4a2a-85B9-FCEC8115F0C6") || riid == new Guid("A3E4E622-5CFF-4973-96EB-1E3EAB5151C8") || riid == new Guid("00020400-0000-0000-C000-000000000046") || riid == new Guid("00000000-0000-0000-C000-000000000046"))
        {
            ppvObject = Marshal.GetComInterfaceForObject(new ApplicationObsolete(new CMathcadPrimeApplication(isUiInteractiveModeDisabled: false)), typeof(IMathcadPrimeApplication));
        }
        else
        {
            Marshal.ThrowExceptionForHR(-2147467262);
        }
        return 0;
    }

    public int LockServer(bool fLock)
    {
        return 0;
    }

}
