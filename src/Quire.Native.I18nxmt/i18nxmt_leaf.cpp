extern "C" void ucol_close_68(void* collator);
extern "C" void ucol_setAttribute_68(void* collator, int attribute, int value, int* status);
extern "C" __declspec(dllimport) int uTranslateError(int status);

extern "C" int btkUCol_Dispose(void** collator) {
    if (collator == nullptr || *collator == nullptr) {
        return 0;
    }

    ucol_close_68(*collator);
    *collator = nullptr;
    return 1;
}

extern "C" void btkUCol_SetAttribute(void* collator, int attribute, int value) {
    int status = 0;
    ucol_setAttribute_68(collator, attribute, value, &status);
    uTranslateError(status);
}
