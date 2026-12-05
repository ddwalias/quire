#pragma once

#include "efi_alloc.h"
#include "efi_export.h"

namespace mutils {

EFI_EXPORT void mutil_malloc(Efi::ImcAllocator *allocator, unsigned __int64 bytes, void **out);
EFI_EXPORT void mutil_calloc(Efi::ImcAllocator *allocator, unsigned __int64 count, unsigned __int64 size, void **out);
EFI_EXPORT void mutil_realloc(Efi::ImcAllocator *allocator, void **out, unsigned __int64 new_bytes, unsigned __int64 old_bytes);
EFI_EXPORT double **allocRealColArr(const Efi::aMatrix *matrix);

}  // namespace mutils
