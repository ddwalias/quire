cmake_minimum_required(VERSION 3.24)

if(NOT DEFINED QUIRE_SOURCE OR NOT EXISTS "${QUIRE_SOURCE}/CMakeLists.txt")
    message(FATAL_ERROR "QUIRE_SOURCE must point to extracted libpng 1.6.58")
endif()
if(NOT DEFINED QUIRE_ZLIB_SOURCE OR NOT EXISTS "${QUIRE_ZLIB_SOURCE}/CMakeLists.txt")
    message(FATAL_ERROR "QUIRE_ZLIB_SOURCE must point to extracted zlib-ng 2.2.4")
endif()

set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreadedDLL")
set(CMAKE_C_FLAGS_RELEASE "/O2 /Ob2 /DNDEBUG" CACHE STRING "MSVC Release flags" FORCE)
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}")
set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}")
set(CMAKE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
set(CMAKE_COMPILE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")

set(PNG_SHARED ON CACHE BOOL "Build the shared libpng library" FORCE)
set(PNG_STATIC OFF CACHE BOOL "Do not build the static libpng library" FORCE)
set(PNG_TESTS OFF CACHE BOOL "Do not build libpng tests" FORCE)
set(PNG_TOOLS OFF CACHE BOOL "Do not build libpng tools" FORCE)
set(PNG_FRAMEWORK OFF CACHE BOOL "Do not build a framework" FORCE)
set(PNG_HARDWARE_OPTIMIZATIONS ON CACHE BOOL "Enable upstream x86 SIMD optimizations" FORCE)

project(QuireNativeLibpngmt LANGUAGES C CXX)
set(BUILD_SHARED_LIBS ON CACHE BOOL "Build zlib-ng as a shared library" FORCE)
set(ZLIB_COMPAT ON CACHE BOOL "Expose the zlib-compatible API" FORCE)
set(ZLIB_ENABLE_TESTS OFF CACHE BOOL "Do not build zlib-ng tests" FORCE)
set(ZLIBNG_ENABLE_TESTS OFF CACHE BOOL "Do not build zlib-ng tests" FORCE)
set(WITH_GTEST OFF CACHE BOOL "Do not fetch or build gtest" FORCE)
set(WITH_FUZZERS OFF CACHE BOOL "Do not build fuzz targets" FORCE)
set(WITH_BENCHMARKS OFF CACHE BOOL "Do not build benchmarks" FORCE)
add_subdirectory("${QUIRE_ZLIB_SOURCE}" upstream-zlib)
set_target_properties(zlib PROPERTIES
    OUTPUT_NAME "zlib-ngmt" PREFIX "" SUFFIX ".dll"
    RUNTIME_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}zlib"
    ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}"
    PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}"
    COMPILE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
target_link_options(zlib PRIVATE "/DEF:${CMAKE_CURRENT_LIST_DIR}/../Quire.Native.ZlibNgmt/Quire.Native.ZlibNgmt.def")
target_include_directories(zlib INTERFACE "$<BUILD_INTERFACE:${QUIRE_ZLIB_SOURCE}>")
add_library(ZLIB::ZLIB ALIAS zlib)
set(ZLIB_FOUND TRUE)
set(ZLIB_LIBRARY zlib)
set(ZLIB_INCLUDE_DIR "${QUIRE_ZLIB_SOURCE}" "${CMAKE_CURRENT_BINARY_DIR}/upstream-zlib")
set(ZLIB_VERSION_STRING "1.3.1.zlib-ng")
# zlib-ng generates the compat zlib.h into its binary directory; libpng's generator sources need it before zlib builds.
set(ZLIB_INCLUDE_DIRS "${QUIRE_ZLIB_SOURCE}" "${CMAKE_CURRENT_BINARY_DIR}/upstream-zlib")
set(ZLIB_LIBRARIES zlib)
add_subdirectory("${QUIRE_SOURCE}" upstream)
set_target_properties(png_shared PROPERTIES
    OUTPUT_NAME "libpngmt" PREFIX "" SUFFIX ".dll"
    DEFINE_SYMBOL ""
    RUNTIME_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}"
    ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}"
    PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}"
    COMPILE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
target_compile_options(png_shared PRIVATE /U_WINDLL)
target_link_options(png_shared PRIVATE "/DEF:${CMAKE_CURRENT_LIST_DIR}/Quire.Native.Libpngmt.def")
