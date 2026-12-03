// Platform constants and thread-cleanup hooks of rtlcoremt.dll.

#include <windows.h>
#include <time.h>


extern "C" {

extern char const env_path_name[] = "PATH";
extern wchar_t const env_path_name_w[] = L"PATH";
extern char const library_extension[] = "dll";
extern wchar_t const library_extension_w[] = L"dll";
extern char const executable_extension[] = "exe";
extern wchar_t const executable_extension_w[] = L"exe";
extern char const library_prefix[] = "";
extern wchar_t const library_prefix_w[] = L"";
extern char const processor_machine[] = "x86e_win64";
extern wchar_t const processor_machine_w[] = L"x86e_win64";
extern unsigned __int64 boot_time;
extern unsigned int sys_limit_table[14] = {};


char const* btkGetEnvLibPathName(void)
{
    return env_path_name;
}

wchar_t const* btkGetEnvLibPathNameW(void)
{
    return env_path_name_w;
}

char const* btkGetEnvPathName(void)
{
    return env_path_name;
}

wchar_t const* btkGetEnvPathNameW(void)
{
    return env_path_name_w;
}

char const* btkGetExeExt(void)
{
    return executable_extension;
}

wchar_t const* btkGetExeExtW(void)
{
    return executable_extension_w;
}

char const* btkGetLibExt(void)
{
    return library_extension;
}

wchar_t const* btkGetLibExtW(void)
{
    return library_extension_w;
}

char const* btkGetLibPrefix(void)
{
    return library_prefix;
}

wchar_t const* btkGetLibPrefixW(void)
{
    return library_prefix_w;
}

char const* btkGetProMachine(void)
{
    return processor_machine;
}

wchar_t const* btkGetProMachineW(void)
{
    return processor_machine_w;
}

int btkGetIsOSWin64(void)
{
    return 1;
}

unsigned __int64 btkGetUpTime(void)
{
    unsigned __int64 start = boot_time;
    unsigned __int64 current = 0;
    _time64(reinterpret_cast<__time64_t*>(&current));
    if (start == 0) {
        start = current;
    }
    return current - start;
}

int btkGetSysLimit(int index)
{
    if (index >= 0 && index <= 13) {
        return static_cast<int>(sys_limit_table[index]);
    }
    return -1;
}

wchar_t btkGetEnvSepW(void)
{
    return L';';
}

wchar_t btkGetPathSepW(void)
{
    return L'\\';
}

int btkThrPushCleanupCb(void)
{
    return 45;
}

int btkThrPushSetupCb(void)
{
    return 45;
}

int rtl_iswascii(wchar_t character)
{
    return character < 0x80;
}

// The OS version block is filled at start-up; it starts zeroed in the image.
struct btkOsVersionInfo {
    unsigned char block[16];
    unsigned int tail;
};

btkOsVersionInfo btk_os_version;

void btkGetOSVersion(btkOsVersionInfo* info)
{
    if (info != nullptr) {
        *info = btk_os_version;
    }
}

unsigned __int64 btk_strnlen(char const* text, unsigned __int64 maxlen)
{
    char const* end = text;
    while (maxlen != 0 && *end != 0) {
        ++end;
        --maxlen;
    }
    return end - text;
}

wchar_t* btk_wcsnchr(wchar_t const* text, wchar_t character, unsigned __int64 count)
{
    while (count != 0) {
        wchar_t current = *text;
        if (current == 0) {
            break;
        }
        if (current == character) {
            return const_cast<wchar_t*>(text);
        }
        ++text;
        --count;
    }
    return nullptr;
}

wchar_t* btk_wcsnrchr(wchar_t const* text, wchar_t character, unsigned __int64 count)
{
    wchar_t const* result = nullptr;
    while (count != 0 && *text != 0) {
        if (*text == character) {
            result = text;
        }
        ++text;
        --count;
    }
    return const_cast<wchar_t*>(result);
}

}
