// Memory-ordering accessors of rtlcoremt.dll: a fence around a plain load or store.

#include <intrin.h>

extern "C" {

int btkMbRd32(int const* source)
{
    int value = *source;
    _mm_lfence();
    return value;
}

int btkMbRdAcq32(int const* source)
{
    int value = *source;
    _mm_mfence();
    return value;
}

void btkMbRelWr32(int volatile* target, int value)
{
    _mm_mfence();
    *target = value;
}

void btkMbRelWr64(__int64 volatile* target, __int64 value)
{
    _mm_mfence();
    *target = value;
}

void btkMbRelWrPtr(void* volatile* target, void* value)
{
    _mm_mfence();
    *target = value;
}

void btkMbWr32(int volatile* target, int value)
{
    _mm_sfence();
    *target = value;
}

void btkMbWr64(__int64 volatile* target, __int64 value)
{
    _mm_sfence();
    *target = value;
}

void btkMbWrPtr(void* volatile* target, void* value)
{
    _mm_sfence();
    *target = value;
}

__int64 btkMbRd64(__int64 const* source)
{
    __int64 value = *source;
    _mm_lfence();
    return value;
}

void* btkMbRdPtr(void* const* source)
{
    void* value = *source;
    _mm_lfence();
    return value;
}

__int64 btkMbRdAcq64(__int64 const* source)
{
    __int64 value = *source;
    _mm_mfence();
    return value;
}

void* btkMbRdAcqPtr(void* const* source)
{
    void* value = *source;
    _mm_mfence();
    return value;
}

}
