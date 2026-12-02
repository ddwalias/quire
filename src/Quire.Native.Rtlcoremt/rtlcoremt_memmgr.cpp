#include <intrin.h>

// Memory-manager settings of rtlcoremt.dll: one global per setting, read and written by its accessor pair.

extern "C" {

int dbg_memory_config;
int memmgr_inhouse_flag;
int memmgr_verbose_flag;
int memmgr_regtest;
bool al_enabled;
int mem_page_size = 0x1000;

long mem_helper_24700(long volatile* value);
long mem_helper_246E0(long volatile* value);
int mem_helper_69E0(void);
void mem_helper_6790(void);
int mem_helper_42B90(void* callback);
void mem_helper_1790(void);
void* mem_helper_42B54(void* callback);

int get_dbg_memory_config(void)
{
    return dbg_memory_config;
}

int set_dbg_memory_config(int value)
{
    int previous = dbg_memory_config;
    dbg_memory_config = value;
    return previous;
}

int get_memmgr_inhouse(void)
{
    return memmgr_inhouse_flag;
}

void set_memmgr_inhouse(int value)
{
    memmgr_inhouse_flag = value;
}

int memmgr_verbose(void)
{
    return memmgr_verbose_flag;
}

void set_memmgr_verbose(int value)
{
    memmgr_verbose_flag = value;
}

void set_memmgr_regtest(int value)
{
    memmgr_regtest = value;
}

bool isALEnabled(void)
{
    return al_enabled;
}

void SetAL(bool value)
{
    al_enabled = value;
}

int btkGetMemPageSize(void)
{
    return mem_page_size;
}

// These original hook callers remain parked until the shared memory subsystem is reproduced.

// Allocator root bodies and remaining hook callers stay parked until their shared helpers are reproduced.
void mem_target_001B40(void) {}
void mem_target_001B90(void) {}
void mem_target_001BF0(void) {}
void mem_target_001C40(void) {}
void mem_target_001C90(void) {}
void mem_target_001CF0(void) {}

#pragma section(".data$memhook", read, write)
__declspec(allocate(".data$memhook")) long mem_hook_counter;
__declspec(allocate(".data$memhook")) int mem_hook_status = 0x21;

void* mem_helper_42B54(void* callback)
{
    (void)callback;
    return nullptr;
}

void mem_helper_1790(void)
{
    if (mem_helper_246E0(&mem_hook_counter) == 0)
    {
        mem_helper_6790();
        mem_hook_status = 0x21;
    }
}

int mem_hook_B3B0(void)
{
    long count = mem_helper_24700(&mem_hook_counter);
    int result;
    if (count == 1)
    {
        mem_hook_status = 0xA2;
        result = mem_helper_69E0();
        mem_hook_status = result;
    }
    else
    {
        result = mem_hook_status;
    }
    mem_helper_42B90(reinterpret_cast<void*>(&mem_helper_1790));
    return result;
}

void* getmem(size_t size);

void* btkStrAlloc(size_t size)
{
    return getmem(size == 0 ? 1 : size);
}

}

