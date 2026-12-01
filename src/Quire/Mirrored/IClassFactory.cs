#nullable disable

using System;

namespace Quire;

internal partial interface IClassFactory
{
    int CreateInstance(nint pUnkOuter, ref Guid riid, out nint ppvObject);
    int LockServer(bool fLock);
}
