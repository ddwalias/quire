#include "mutils_alloc.h"

#include <string.h>

namespace mutils {

void mutil_malloc(Efi::ImcAllocator *allocator, unsigned __int64 bytes, void **out) {
    *out = allocator->allocate_array(bytes);
}

void mutil_calloc(Efi::ImcAllocator *allocator, unsigned __int64 count, unsigned __int64 size, void **out) {
    *out = allocator->allocate_array(count * size);
}

void mutil_realloc(Efi::ImcAllocator *allocator, void **out, unsigned __int64 new_bytes, unsigned __int64 old_bytes) {
    if (new_bytes < old_bytes) return;
    void *data = allocator->allocate_array(new_bytes);
    memcpy(data, *out, new_bytes);
    *out = data;
}

}  // namespace mutils
