#nullable disable
#pragma warning disable

using System;
using System.Runtime.InteropServices;
using Quire.EngNotebook.Automation;
using Quire.AutomationServiceEngNote;

namespace Quire;

internal partial class MathcadPrimeEngNoteClassFactory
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
        if (riid == new Guid("BC8764C2-0BD2-4CAC-9C2F-5DDA9719BFC4") || riid == new Guid("B20F0F33-4F67-4849-907C-DE42659FDC27") || riid == new Guid("B18504FB-F7F9-4653-B8C3-38753D45820C") || riid == new Guid("BFF864AC-81A8-4D77-A37F-0682640F1335") || riid == new Guid("00020400-0000-0000-C000-000000000046") || riid == new Guid("00000000-0000-0000-C000-000000000046"))
        {
            ppvObject = Marshal.GetComInterfaceForObject(new Application(new Quire.AutomationServiceEngNote.CMathcadPrimeApplication()), typeof(IMathcadPrimeApplication));
        }
        else
        {
            Marshal.ThrowExceptionForHR(-2147467262);
        }
        return 0;
    }

}
