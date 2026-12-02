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
int mem_helper_69E0(void);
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
void mem_target_01ACC0(void) {}
void mem_target_01AE00(void) {}
void mem_target_01B780(void) {}
void mem_target_01BBA0(void) {}
void mem_target_01C090(void) {}
void mem_target_0296A0(void) {}
void mem_target_029710(void) {}
void mem_target_029770(void) {}
void mem_target_0297D0(void) {}
void mem_target_029830(void) {}
void mem_target_029850(void) {}
void mem_target_029870(void) {}
void mem_target_029890(void) {}
void mem_target_0298C0(void) {}
void mem_target_029900(void) {}
void mem_target_0299D0(void) {}
void mem_target_0299F0(void) {}
void mem_target_029A10(void) {}
void mem_target_029A40(void) {}
void mem_target_029A70(void) {}
void mem_target_029AA0(void) {}
void mem_target_029AD0(void) {}
void mem_target_029B00(void) {}
void mem_target_029B30(void) {}
void mem_target_029B60(void) {}
void mem_target_029B90(void) {}
void mem_target_029BC0(void) {}
void mem_target_029BF0(void) {}
void mem_target_029C20(void) {}
void mem_target_029C50(void) {}
void mem_target_029C80(void) {}
void mem_target_029CC0(void) {}
void mem_target_029CE0(void) {}
void mem_target_029D10(void) {}
void mem_target_029D30(void) {}
void mem_target_029D60(void) {}
void mem_target_029D90(void) {}
void mem_target_029DC0(void) {}
void mem_target_029DF0(void) {}
void mem_target_029E10(void) {}
void mem_target_029E40(void) {}
void mem_target_029E80(void) {}
void mem_target_029EB0(void) {}
void mem_target_029EF0(void) {}
void mem_target_029F30(void) {}
void mem_target_029F80(void) {}
void mem_target_029FC0(void) {}
void mem_target_02A010(void) {}
void mem_target_02A380(void) {}
void mem_target_02A3B0(void) {}
void mem_target_02A3F0(void) {}
void mem_target_02A420(void) {}
void mem_target_02A450(void) {}
void mem_target_02A4A0(void) {}
void mem_target_02A560(void) {}
void mem_target_02A5C0(void) {}
void mem_target_02A5E0(void) {}
void mem_target_02A600(void) {}
void mem_target_02A630(void) {}
void mem_target_02A670(void) {}
void mem_target_02A6A0(void) {}
void mem_target_02A6E0(void) {}
void mem_target_02A710(void) {}
void mem_target_02A750(void) {}
void mem_target_02A770(void) {}
void mem_target_02A790(void) {}
void mem_target_02A7B0(void) {}
void mem_target_02A7E0(void) {}
void mem_target_02A800(void) {}
void mem_target_02A850(void) {}
void mem_target_02A890(void) {}
void mem_target_02A8C0(void) {}
void mem_target_02A910(void) {}
void mem_target_02A930(void) {}
void mem_target_02A950(void) {}
void mem_target_02A9A0(void) {}
void mem_target_02AA60(void) {}
void mem_target_02AAB0(void) {}
void mem_target_02AB00(void) {}
void mem_target_02AB40(void) {}
void mem_target_02AB80(void) {}
void mem_target_02ABB0(void) {}
void mem_target_02ABE0(void) {}
void mem_target_02AC20(void) {}
void mem_target_02AC40(void) {}
void mem_target_02AC60(void) {}
void mem_target_02AC80(void) {}
void mem_target_02ACA0(void) {}
void mem_target_02ACC0(void) {}
void mem_target_02ACE0(void) {}
void mem_target_02AD00(void) {}
void mem_target_02AD20(void) {}
void mem_target_02AD40(void) {}
void mem_target_02AD60(void) {}
void mem_target_02AD80(void) {}
void mem_target_02ADC0(void) {}
void mem_target_02ADE0(void) {}
void mem_target_02AE00(void) {}
void mem_target_02AE20(void) {}
void mem_target_02AE50(void) {}
void mem_target_01AD00(void) {}
void mem_target_01AD70(void) {}
void mem_target_01AD90(void) {}
void mem_target_01ADB0(void) {}
void mem_target_01ADD0(void) {}
void mem_target_01AE40(void) {}
void mem_target_01AE90(void) {}
void mem_target_01AEB0(void) {}
void mem_target_01AEE0(void) {}
void mem_target_01AF10(void) {}
void mem_target_01AF30(void) {}
void mem_target_01AF50(void) {}
void mem_target_01AFB0(void) {}
void mem_target_01B030(void) {}
void mem_target_01B330(void) {}
void mem_target_01B380(void) {}
void mem_target_01B470(void) {}
void mem_target_01B500(void) {}
void mem_target_01B830(void) {}
void mem_target_01B850(void) {}
void mem_target_01B930(void) {}
void mem_target_01B950(void) {}
void mem_target_01B980(void) {}
void mem_target_01B9A0(void) {}
void mem_target_01B9D0(void) {}
void mem_target_01B9F0(void) {}
void mem_target_01BA20(void) {}
void mem_target_01BA50(void) {}
void mem_target_01BA70(void) {}
void mem_target_01BA90(void) {}
void mem_target_01BAB0(void) {}
void mem_target_01BAD0(void) {}
void mem_target_01BAF0(void) {}
void mem_target_01BB30(void) {}
void mem_target_01BBD0(void) {}
void mem_target_01BC20(void) {}
void mem_target_01BC70(void) {}
void mem_target_01BC90(void) {}
void mem_target_01BCB0(void) {}
void mem_target_01BD10(void) {}
void mem_target_01BD30(void) {}
void mem_target_01BD50(void) {}
void mem_target_01BD70(void) {}
void mem_target_01BD90(void) {}
void mem_target_01BDB0(void) {}
void mem_target_01BDD0(void) {}
void mem_target_01BE00(void) {}
void mem_target_01BE20(void) {}
void mem_target_01BE40(void) {}
void mem_target_01BE60(void) {}
void mem_target_01BE80(void) {}
void mem_target_01BEA0(void) {}
void mem_target_01BED0(void) {}
void mem_target_01BF00(void) {}
void mem_target_01BF30(void) {}
void mem_target_01BF70(void) {}
void mem_target_01BFB0(void) {}
void mem_target_01BFF0(void) {}
void mem_target_01C020(void) {}
void mem_target_01C050(void) {}
void mem_target_01C0E0(void) {}
void mem_target_01C130(void) {}
void mem_target_01C170(void) {}
void mem_target_01C1B0(void) {}
void mem_target_028F30(void) {}
void mem_target_028F70(void) {}
void mem_target_028FC0(void) {}
void mem_target_028FF0(void) {}
void mem_target_029030(void) {}
void mem_target_029080(void) {}
void mem_target_0290D0(void) {}
void mem_target_0290F0(void) {}
void mem_target_029130(void) {}
void mem_target_029160(void) {}
void mem_target_029190(void) {}
void mem_target_0291C0(void) {}
void mem_target_0291F0(void) {}
void mem_target_029210(void) {}
void mem_target_029230(void) {}
void mem_target_029280(void) {}
void mem_target_0292D0(void) {}
void mem_target_029300(void) {}
void mem_target_029320(void) {}
void mem_target_029350(void) {}
void mem_target_029390(void) {}
void mem_target_0293D0(void) {}
void mem_target_029420(void) {}
void mem_target_029450(void) {}
void mem_target_0294A0(void) {}
void mem_target_0294D0(void) {}
void mem_target_029520(void) {}
void mem_target_029570(void) {}
void mem_target_0295B0(void) {}
void mem_target_02A470(void) {}
void mem_target_02A4E0(void) {}
void mem_target_02A520(void) {}
void mem_target_02A590(void) {}
void mem_target_02A9E0(void) {}
void mem_target_02AA20(void) {}
void mem_target_02ADA0(void) {}

// Allocator root bodies and remaining hook callers stay parked until their shared helpers are reproduced.
void mem_target_001B40(void) {}
void mem_target_001B90(void) {}
void mem_target_001BF0(void) {}
void mem_target_001C40(void) {}
void mem_target_001C90(void) {}
void mem_target_001CF0(void) {}
void mem_target_01AF70(void) {}
void mem_target_01B000(void) {}
void mem_target_01B070(void) {}
void mem_target_01B0B0(void) {}
void mem_target_01B0E0(void) {}
void mem_target_01B100(void) {}
void mem_target_01B120(void) {}
void mem_target_01B150(void) {}
void mem_target_01B170(void) {}
void mem_target_01B190(void) {}
void mem_target_01B1B0(void) {}
void mem_target_01B1E0(void) {}
void mem_target_01B210(void) {}
void mem_target_01B260(void) {}
void mem_target_01B2B0(void) {}
void mem_target_01B2F0(void) {}
void mem_target_01B350(void) {}
void mem_target_01B3B0(void) {}
void mem_target_01B3D0(void) {}
void mem_target_01B400(void) {}
void mem_target_01B420(void) {}
void mem_target_01B4C0(void) {}
void mem_target_01B550(void) {}
void mem_target_01B5A0(void) {}
void mem_target_01B5E0(void) {}
void mem_target_01B620(void) {}
void mem_target_01B670(void) {}
void mem_target_01B6B0(void) {}
void mem_target_01B700(void) {}
void mem_target_01B740(void) {}
void mem_target_01B7C0(void) {}
void mem_target_01B870(void) {}
void mem_target_01B8A0(void) {}
void mem_target_01B8F0(void) {}
void mem_target_01B910(void) {}
void mem_target_029650(void) {}
void mem_target_0296C0(void) {}
void mem_target_029730(void) {}
void mem_target_029750(void) {}
void mem_target_0297A0(void) {}

void* mem_helper_42B54(void* callback)
{
    (void)callback;
    return nullptr;
}

#pragma section(".data$memhook", read, write)
__declspec(allocate(".data$memhook")) long mem_hook_counter;
__declspec(allocate(".data$memhook")) int mem_hook_status = 0x21;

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

