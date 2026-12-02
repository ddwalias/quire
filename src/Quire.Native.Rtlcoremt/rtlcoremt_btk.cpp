// Leaf exports of rtlcoremt.dll that need no other code of the DLL: constants, memory barriers and the
// one-line pass-through of fwide. Each is compiled as the original author wrote it; the Release IL-style
// byte comparison in native_gate.py decides whether the shape matches.

#include <intrin.h>
#include <stdio.h>

extern "C" {

int btkGetEndianess(void)
{
    return 0;
}

char btkGetEnvSep(void)
{
    return ';';
}

char btkGetPathSep(void)
{
    return '\\';
}

int btkGetSwapSize(void)
{
    return 0;
}

void btkMbAcquire(void)
{
    _mm_mfence();
}

void btkMbFence(void)
{
    _mm_mfence();
}

void btkMbRead(void)
{
    _mm_lfence();
}

void btkMbRelease(void)
{
    _mm_mfence();
}

void btkMbWrite(void)
{
    _mm_sfence();
}

void btkUnicodeEnable(void)
{
}

int btk_fwide(void* stream, int mode)
{
    (void)stream;
    return mode;
}

}

// Flags behind the segment-data queries; the setters that write them are not mirrored yet.
extern "C" {

int btk_seg_data_level = -1;
void* btk_seg_data_access_cb;
unsigned int btk_processor_count = 1;

int btkIsSegDataAllowed(int mode)
{
    if (mode != 0) {
        return 0;
    }
    return btk_seg_data_level > 0;
}

void btkSetSegDataAccessCb(int mode, void* callback)
{
    if (mode == 0) {
        btk_seg_data_access_cb = callback;
    }
}

int btkGetProcessorStatus(int* status, unsigned int index)
{
    if (status == nullptr || index >= btk_processor_count) {
        return 0x23;
    }
    *status = 1;
    return 0;
}

}
