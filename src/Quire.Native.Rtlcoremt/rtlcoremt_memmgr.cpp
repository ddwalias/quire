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

}
