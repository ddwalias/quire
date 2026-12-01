#nullable disable

using System;

namespace Quire;

internal partial interface IClassFactory2
{
    int CreateInstance(nint pUnkOuter, ref Guid riid, out nint ppvObject);
    int LockServer(bool fLock);
    int GetLicInfo(out LICINFO pLicInfo);
    int RequestLicKey(int dwReserved, out string pbstrKey);
    int CreateInstanceLic(object pUnkOuter, object pUnkReserved, ref Guid riid, string bstrKey, out nint ppvObject);
}
