#nullable disable
#pragma warning disable

using System;
using System.Runtime.InteropServices;
using Quire.EngNotebookPlus.Automation;
using Quire.AutomationServiceEngNotePlus;

namespace Quire;

internal partial class MathcadPrimeEngNotePlusClassFactory
{
    public int CreateInstance(nint pUnkOuter, ref Guid riid, out nint ppvObject)
    {
        ppvObject = IntPtr.Zero;
        MathcadPrimeComServerManager.Instance.ClosePrimeWindow();
        Marshal.ThrowExceptionForHR(-2147023174);
        return 1;
    }

    public int LockServer(bool fLock)
    {
        return 0;
    }

    public int GetLicInfo(out LICINFO pLicInfo)
    {
        pLicInfo = new LICINFO
        {
            cbLicInfo = Marshal.SizeOf(typeof(LICINFO)),
            fRuntimeKeyAvail = 0,
            fLicVerified = 1
        };
        return 0;
    }

    public int RequestLicKey(int dwReserved, out string pbstrKey)
    {
        pbstrKey = MathcadPrimeComServerManager.Instance.RuntimeKeyHex;
        return 0;
    }

    public int CreateInstanceLic(object pUnkOuter, object pUnkReserved, ref Guid riid, [In][MarshalAs(UnmanagedType.BStr)] string bstrKey, out nint ppvObject)
    {
        ppvObject = IntPtr.Zero;
        if (!MathcadPrimeComServerManager.Instance.ValidateEngNotebookLicKey(bstrKey))
        {
            MathcadPrimeComServerManager.Instance.ClosePrimeWindow();
            Marshal.ThrowExceptionForHR(-2147221230);
            return 1;
        }
        if (pUnkOuter != null)
        {
            Marshal.ThrowExceptionForHR(-2147221232);
        }
        if (riid == new Guid("C5269DFE-B219-41F3-A8B1-AA5B96807198") || riid == new Guid("C78F87C6-E5E1-428F-8126-EE066CC0F95F") || riid == new Guid("CB1B5182-5710-4ECB-B154-6853A22CE2DC") || riid == new Guid("CD723889-9B5D-4F8E-ADDA-7E25DFB86EBA") || riid == new Guid("00020400-0000-0000-C000-000000000046") || riid == new Guid("00000000-0000-0000-C000-000000000046"))
        {
            ppvObject = Marshal.GetComInterfaceForObject(new Application(new Quire.AutomationServiceEngNotePlus.CMathcadPrimeApplication()), typeof(IMathcadPrimeApplication));
        }
        else
        {
            Marshal.ThrowExceptionForHR(-2147467262);
        }
        return 0;
    }

}
