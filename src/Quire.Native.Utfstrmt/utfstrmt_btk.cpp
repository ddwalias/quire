// Leaf exports of utfstrmt.dll that need no other code of the DLL.

#include <stddef.h>

extern "C" {

int btkUtfTypeUsedAsWide(void)
{
    return 2;
}

int btkUtfTypeFromBOM(int* type, unsigned char const* text, size_t count)
{
    if (count < 2) {
        return 0;
    }
    unsigned char first = text[0];
    if (first == 0) {
        if (count >= 4 && text[1] == 0 && text[2] == 0xfe && text[3] == 0xff) {
            *type = 5;
            return 4;
        }
        return 0;
    }
    if (first == 0xef) {
        if (count >= 3 && text[1] == 0xbb && text[2] == 0xbf) {
            *type = 1;
            return 3;
        }
        return 0;
    }
    if (first == 0xfe) {
        if (text[1] == 0xff) {
            *type = 3;
            return 2;
        }
        return 0;
    }
    if (first == 0xff && text[1] == 0xfe) {
        if (count >= 4 && text[2] == 0 && text[3] == 0) {
            *type = 4;
            return 4;
        }
        *type = 2;
        return 2;
    }
    return 0;
}



}
