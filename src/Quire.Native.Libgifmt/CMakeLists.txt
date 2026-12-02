cmake_minimum_required(VERSION 3.24)
if(NOT DEFINED QUIRE_SOURCE OR NOT EXISTS "${QUIRE_SOURCE}/gif_lib.h")
    message(FATAL_ERROR "QUIRE_SOURCE must point to giflib 5.2.2 source")
endif()
project(QuireNativeLibgifmt LANGUAGES C)

set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreadedDLL")
set(CMAKE_C_FLAGS_RELEASE "/O2 /Ob2 /DNDEBUG" CACHE STRING "MSVC Release flags" FORCE)
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}")
set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}")
set(CMAKE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
set(CMAKE_COMPILE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")

add_library(giflib SHARED
    "${QUIRE_SOURCE}/dgif_lib.c" "${QUIRE_SOURCE}/egif_lib.c"
    "${QUIRE_SOURCE}/gifalloc.c" "${QUIRE_SOURCE}/gif_err.c"
    "${QUIRE_SOURCE}/gif_font.c" "${QUIRE_SOURCE}/gif_hash.c"
    "${QUIRE_SOURCE}/openbsd-reallocarray.c")
target_include_directories(giflib PRIVATE "${QUIRE_SOURCE}")
target_compile_definitions(giflib PRIVATE strtok_r=strtok_s)
set_target_properties(giflib PROPERTIES OUTPUT_NAME "libgifmt" PREFIX "" SUFFIX ".dll"
    RUNTIME_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}"
    ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}"
    PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}"
    COMPILE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
target_link_options(giflib PRIVATE "/DEF:${CMAKE_CURRENT_LIST_DIR}/Quire.Native.Libgifmt.def")
