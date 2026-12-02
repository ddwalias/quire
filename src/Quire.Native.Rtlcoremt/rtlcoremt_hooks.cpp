// Hook setters and swap helpers of rtlcoremt.dll.

#include <intrin.h>

extern "C" {

void* debug_memory_func;
void* memmgr_msg_func;

void set_debug_memory_func(void* function)
{
    debug_memory_func = function;
}

void set_memmgr_msg_func(void* function)
{
    memmgr_msg_func = function;
}

void swap_ints(int* first, int* second)
{
    int value = *first;
    *first = *second;
    *second = value;
}

void swap_doubles(double* first, double* second)
{
    unsigned __int64 bits = *reinterpret_cast<unsigned __int64*>(second);
    double value = *first;
    *reinterpret_cast<unsigned __int64*>(first) = bits;
    *second = value;
}

long mem_helper_24700(long volatile* value)
{
    return _InterlockedIncrement(value);
}

int mem_helper_69E0(void)
{
    return 0;
}

void* mem_helper_42B54(void* callback);

int mem_helper_42B90(void* callback)
{
    return mem_helper_42B54(callback) ? 0 : -1;
}

void mem_helper_1790(void)
{
}

}
