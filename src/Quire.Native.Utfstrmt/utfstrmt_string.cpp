// Code-unit string helpers of utfstrmt.dll: length, bounded length, search, compare and copy over 32-bit units.

#include <stddef.h>
#include <errno.h>
#include <stdlib.h>
#include <string.h>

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

int btk_u32clen(unsigned int const* character, void* error)
{
    if (character == nullptr || error == nullptr) {
        return 0;
    }
    unsigned int value = *character;
    if ((value >= 0xd800 && value <= 0xdfff) || value >= 0x110000) {
        errno = EILSEQ;
        return -1;
    }
    return value != 0;
}

int btk_u32sctou32(unsigned int* destination, unsigned int const* source)
{
    if (source == nullptr) {
        return 0;
    }
    unsigned int value = *source;
    if ((value >= 0xd800 && value <= 0xdfff) || value >= 0x110000) {
        errno = EILSEQ;
        return -1;
    }
    *destination = value;
    return value != 0;
}

int btk_u32sclen(unsigned int const* character)
{
    if (character == nullptr) {
        return 0;
    }
    unsigned int value = *character;
    if ((value >= 0xd800 && value <= 0xdfff) || value >= 0x110000) {
        errno = EILSEQ;
        return -1;
    }
    return value != 0;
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

int btk_u32sBeginsWith(unsigned int const* text, unsigned int const* prefix)
{
    for (;;) {
        unsigned int prefixValue = *prefix++;
        unsigned int textValue = *text++;
        if (prefixValue == 0) {
            return true;
        }
        if (textValue != prefixValue) {
            return false;
        }
    }
}

int btk_u16sBeginsWith(unsigned short const* text, unsigned short const* prefix)
{
    for (;;) {
        unsigned short prefixValue = *prefix++;
        unsigned short textValue = *text++;
        if (prefixValue == 0) {
            return 1;
        }
        if (textValue != prefixValue) {
            return 0;
        }
    }
}

int btk_u8sBeginsWith(unsigned char const* text, unsigned char const* prefix)
{
    for (;;) {
        unsigned char prefixValue = *prefix++;
        unsigned char textValue = *text++;
        if (prefixValue == 0) {
            return true;
        }
        if (textValue != prefixValue) {
            return false;
        }
    }
}

unsigned int* btk_u32mcpy(unsigned int* destination, unsigned int const* source, size_t count)
{
    return static_cast<unsigned int*>(memcpy(destination, source, count * sizeof(*destination)));
}

unsigned int* btk_u32mmove(unsigned int* destination, unsigned int const* source, size_t count)
{
    return static_cast<unsigned int*>(memmove(destination, source, count * sizeof(*destination)));
}

unsigned int* btk_u32sdup(unsigned int const* source)
{
    size_t length = static_cast<size_t>(btk_u32slen(source));
    unsigned int* duplicate = static_cast<unsigned int*>(malloc((length + 1) * sizeof(*source)));
    if (duplicate != nullptr) {
        memcpy(duplicate, source, (length + 1) * sizeof(*source));
    }
    return duplicate;
}

unsigned int* btk_u32spcpy(unsigned int* destination, unsigned int const* source)
{
    unsigned int current = *source;
    *destination = current;
    if (current != 0) {
        __int64 const sourceOffset = reinterpret_cast<__int64>(source) - reinterpret_cast<__int64>(destination);
        do {
            ++destination;
            // Volatile keeps the original base/index encoding for the overlapping source and destination addresses.
            current = *reinterpret_cast<volatile unsigned int const*>(reinterpret_cast<__int64>(destination) + sourceOffset);
            *destination = current;
        } while (current != 0);
    }
    return destination;
}

}
