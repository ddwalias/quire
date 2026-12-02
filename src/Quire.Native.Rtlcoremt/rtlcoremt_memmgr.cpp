// Memory-manager settings of rtlcoremt.dll: one global per setting, read and written by its accessor pair.

extern "C" {

int dbg_memory_config;
int memmgr_inhouse_flag;
int memmgr_verbose_flag;
int memmgr_regtest;
bool al_enabled;
int mem_page_size = 0x1000;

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

}
