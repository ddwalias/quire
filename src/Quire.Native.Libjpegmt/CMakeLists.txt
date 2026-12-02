cmake_minimum_required(VERSION 3.24)
if(NOT DEFINED QUIRE_SOURCE OR NOT EXISTS "${QUIRE_SOURCE}/jpeglib.h")
    message(FATAL_ERROR "QUIRE_SOURCE must point to the IJG libjpeg 10 source root")
endif()
project(QuireNativeLibjpegmt LANGUAGES C)

set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreadedDLL")
set(CMAKE_C_FLAGS_RELEASE "/O2 /Ob2 /DNDEBUG" CACHE STRING "MSVC Release flags" FORCE)
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}")
set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}")
set(CMAKE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
set(CMAKE_COMPILE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
configure_file("${QUIRE_SOURCE}/jconfig.vc" "${CMAKE_CURRENT_BINARY_DIR}/jconfig.h" COPYONLY)

set(jpeg_sources
    jaricom.c jcapimin.c jcapistd.c jcarith.c jccoefct.c jccolor.c jcdctmgr.c
    jchuff.c jcinit.c jcmainct.c jcmarker.c jcmaster.c jcomapi.c jcparam.c
    jcprepct.c jcsample.c jctrans.c jdapimin.c jdapistd.c jdarith.c jdatadst.c
    jdatasrc.c jdcoefct.c jdcolor.c jddctmgr.c jdhuff.c jdinput.c jdmainct.c
    jdmarker.c jdmaster.c jdmerge.c jdpostct.c jdsample.c jdtrans.c jerror.c
    jfdctflt.c jfdctfst.c jfdctint.c jidctflt.c jidctfst.c jidctint.c jquant1.c
    jquant2.c jutils.c jmemmgr.c jmemnobs.c transupp.c)
list(TRANSFORM jpeg_sources PREPEND "${QUIRE_SOURCE}/")
add_library(libjpeg SHARED ${jpeg_sources})
target_include_directories(libjpeg PRIVATE "${QUIRE_SOURCE}" "${CMAKE_CURRENT_BINARY_DIR}")
set_target_properties(libjpeg PROPERTIES OUTPUT_NAME "libjpegmt" PREFIX "" SUFFIX ".dll"
    RUNTIME_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}"
    ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${QUIRE_OUTPUT_DIR}"
    PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}"
    COMPILE_PDB_OUTPUT_DIRECTORY_RELEASE "${QUIRE_INT_DIR}")
if(QUIRE_JPEG_FULL_EXPORTS)
    target_link_options(libjpeg PRIVATE "/DEF:${CMAKE_CURRENT_LIST_DIR}/Quire.Native.Libjpegmt.all.def")
else()
    target_link_options(libjpeg PRIVATE "/DEF:${CMAKE_CURRENT_LIST_DIR}/Quire.Native.Libjpegmt.def")
endif()
