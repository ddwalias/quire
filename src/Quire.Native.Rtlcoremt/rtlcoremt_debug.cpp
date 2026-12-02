// Debug and diagnostics hooks of rtlcoremt.dll. In a shipping build these report nothing: they return the
// value of a disabled facility (zero, or -1 for a failed count), or do nothing.

#include <stdarg.h>

extern "C" {

int checkmem_block(void)
{
    return 0;
}

void* debug_getmem(void)
{
    return nullptr;
}

int debug_getmem_area(void)
{
    return 1;
}

void* debug_getmem_chain_start(void)
{
    return nullptr;
}

int debug_isclump_pointer(void)
{
    return 0;
}

void debug_memory_loop(void)
{
}

int debug_user_xar_memusage(void)
{
    return 0;
}

int debug_xar_force_ext_no(void)
{
    return 0;
}

int debug_xar_memusage(void)
{
    return 0;
}

int btk_vscprintf(char const* format, va_list arguments)
{
    (void)format;
    (void)arguments;
    return -1;
}

int btk_vscwprintf(wchar_t const* format, va_list arguments)
{
    (void)format;
    (void)arguments;
    return -1;
}

}
