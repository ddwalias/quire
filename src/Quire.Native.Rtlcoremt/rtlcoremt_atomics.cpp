// Atomic read-modify-write helpers of rtlcoremt.dll. Each is a single interlocked instruction plus the
// result adjustment, so the bodies are written with the MSVC intrinsics.

#include <intrin.h>

extern "C" {

long btkAoAdd32(long volatile* target, long value)
{
    return _InterlockedExchangeAdd(target, value) + value;
}

long btkAoAnd32(long volatile* target, long value)
{
    return _InterlockedAnd(target, value) & value;
}

long btkAoCas32(long volatile* target, long comparand, long exchange)
{
    return _InterlockedCompareExchange(target, exchange, comparand);
}

long btkAoDec32(long volatile* target)
{
    return _InterlockedDecrement(target);
}

long btkAoInc32(long volatile* target)
{
    return _InterlockedIncrement(target);
}

__int64 btkAoInc64(__int64 volatile* target)
{
    return _InterlockedIncrement64(target);
}

long btkAoSwap32(long volatile* target, long value)
{
    return _InterlockedExchange(target, value);
}

__int64 btkAoAdd64(__int64 volatile* target, __int64 value)
{
    return _InterlockedExchangeAdd64(target, value) + value;
}

__int64 btkAoAnd64(__int64 volatile* target, __int64 value)
{
    return _InterlockedAnd64(target, value) & value;
}

long btkAoOr32(long volatile* target, long value)
{
    return _InterlockedOr(target, value) | value;
}

__int64 btkAoOr64(__int64 volatile* target, __int64 value)
{
    return _InterlockedOr64(target, value) | value;
}

long btkAoXor32(long volatile* target, long value)
{
    return _InterlockedXor(target, value) ^ value;
}

__int64 btkAoXor64(__int64 volatile* target, __int64 value)
{
    return _InterlockedXor64(target, value) ^ value;
}

__int64 btkAoCas64(__int64 volatile* target, __int64 comparand, __int64 exchange)
{
    return _InterlockedCompareExchange64(target, exchange, comparand);
}

void* btkAoCasPtr(void* volatile* target, void* comparand, void* exchange)
{
    return _InterlockedCompareExchangePointer(target, exchange, comparand);
}

__int64 btkAoDec64(__int64 volatile* target)
{
    return _InterlockedDecrement64(target);
}

__int64 btkAoSwap64(__int64 volatile* target, __int64 value)
{
    return _InterlockedExchange64(target, value);
}

void* btkAoSwapPtr(void* volatile* target, void* value)
{
    return _InterlockedExchangePointer(target, value);
}

}
