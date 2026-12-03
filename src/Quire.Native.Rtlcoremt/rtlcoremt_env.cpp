// Platform constants and thread-cleanup hooks of rtlcoremt.dll.

extern "C" {

int btkGetIsOSWin64(void)
{
    return 1;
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
