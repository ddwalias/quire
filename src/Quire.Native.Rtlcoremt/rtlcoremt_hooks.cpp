// Hook setters and swap helpers of rtlcoremt.dll.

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

}
