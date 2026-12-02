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

}
