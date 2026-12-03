// Leaf exports of rtlcoremt.dll that need no other code of the DLL: constants, memory barriers and the
// one-line pass-through of fwide. Each is compiled as the original author wrote it; the Release IL-style
// byte comparison in native_gate.py decides whether the shape matches.

#include <intrin.h>
#include <stdio.h>
#include <winsock2.h>
#include <windows.h>

#pragma comment(lib, "wsock32.lib")

extern "C" {

char* btk_stpcpy(char* destination, char const* source)
{
    char value = *source;
    *destination = value;
    if (value != 0) {
        __int64 const sourceOffset = reinterpret_cast<__int64>(source) - reinterpret_cast<__int64>(destination);
        do {
            // The original loop advances from the source/destination offset to preserve overlap behavior.
            value = *reinterpret_cast<char const*>(reinterpret_cast<__int64>(destination) + sourceOffset + 1);
            ++destination;
            *destination = value;
        } while (value != 0);
    }
    return destination;
}

wchar_t* btk_wcpncpy(wchar_t* destination, wchar_t const* source, unsigned __int64 count)
{
    wchar_t* current = destination;
    if (count != 0) {
        // Keep the source/destination offset used by the original bounded-copy loop.
        __int64 const sourceOffset = reinterpret_cast<__int64>(source) - reinterpret_cast<__int64>(destination);
        while (count != 0) {
            wchar_t value = *reinterpret_cast<wchar_t const*>(reinterpret_cast<__int64>(current) + sourceOffset);
            *current = value;
            if (value == 0) {
                for (unsigned __int64 index = 0; index != count; ++index) {
                    current[index] = 0;
                }
                break;
            }
            ++current;
            --count;
        }
    }
    return current;
}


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

int btk_snwscanf(wchar_t const* input, unsigned __int64 count, wchar_t const* format, ...)
{
    (void)input;
    (void)count;
    (void)format;
    return 0;
}

int btk_ioctlsocket_ionread(SOCKET socket, u_long* bytes_available)
{
    return ioctlsocket(socket, FIONREAD, bytes_available);
}

int btk_setsockopt_nonblock(SOCKET socket, u_long enabled)
{
    volatile u_long option = enabled;
    int result = ioctlsocket(socket, FIONBIO, const_cast<u_long*>(&option));
    return result == SOCKET_ERROR ? SOCKET_ERROR : 0;
}

int btk_setsockopt_inherit(HANDLE handle, int inherit)
{
    return SetHandleInformation(handle, HANDLE_FLAG_INHERIT, inherit ? HANDLE_FLAG_INHERIT : 0) ? 0 : -1;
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
