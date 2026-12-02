// Code-unit string helpers of utfstrmt.dll: length, bounded length, search, compare and copy over 32-bit units.

#include <stddef.h>

extern "C" {

__int64 btk_u32slen(unsigned int const* string)
{
    unsigned int const* end = string;
    while (*end != 0) {
        ++end;
    }
    return end - string;
}

__int64 btk_u32snlen(unsigned int const* text, size_t maxCount)
{
    unsigned int const* end = text;
    while (maxCount != 0 && *end != 0) {
        ++end;
        --maxCount;
    }
    return end - text;
}

unsigned int const* btk_u32mchr(unsigned int const* text, unsigned int value, size_t count)
{
    while (count != 0) {
        if (*text == value) {
            return text;
        }
        ++text;
        --count;
    }
    return nullptr;
}

unsigned int const* btk_u32srchr(unsigned int const* text, unsigned int value)
{
    if (text == nullptr) {
        return nullptr;
    }
    unsigned int const* found = nullptr;
    for (;;) {
        unsigned int current = *text;
        if (current == value) {
            found = text;
        }
        if (current == 0) {
            return found;
        }
        ++text;
    }
}

}
