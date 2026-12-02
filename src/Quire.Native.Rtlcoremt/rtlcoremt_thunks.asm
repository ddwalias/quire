; Jump-through-slot thunks of rtlcoremt.dll whose slot holds a constant (not an image pointer).
; MSVC emits pointer tail calls as mov/jmp reg, but the original encodes them as REX.W jmp [slot]
; (48 FF 25 disp32); db 48h reproduces that encoding, which no C or C++ source gives (D10/D20 native rule).

EXTERN mem_target_01ACC0:PROC
EXTERN mem_target_01AE00:PROC
EXTERN mem_target_01B780:PROC
EXTERN mem_target_01BBA0:PROC
EXTERN mem_target_01C090:PROC
EXTERN mem_target_0296A0:PROC
EXTERN mem_target_029710:PROC
EXTERN mem_target_029770:PROC
EXTERN mem_target_0297D0:PROC
EXTERN mem_target_029830:PROC
EXTERN mem_target_029850:PROC
EXTERN mem_target_029870:PROC
EXTERN mem_target_029890:PROC
EXTERN mem_target_0298C0:PROC
EXTERN mem_target_029900:PROC
EXTERN mem_target_0299D0:PROC
EXTERN mem_target_0299F0:PROC
EXTERN mem_target_029A10:PROC
EXTERN mem_target_029A40:PROC
EXTERN mem_target_029A70:PROC
EXTERN mem_target_029AA0:PROC
EXTERN mem_target_029AD0:PROC
EXTERN mem_target_029B00:PROC
EXTERN mem_target_029B30:PROC
EXTERN mem_target_029B60:PROC
EXTERN mem_target_029B90:PROC
EXTERN mem_target_029BC0:PROC
EXTERN mem_target_029BF0:PROC
EXTERN mem_target_029C20:PROC
EXTERN mem_target_029C50:PROC
EXTERN mem_target_029C80:PROC
EXTERN mem_target_029CC0:PROC
EXTERN mem_target_029CE0:PROC
EXTERN mem_target_029D10:PROC
EXTERN mem_target_029D30:PROC
EXTERN mem_target_029D60:PROC
EXTERN mem_target_029D90:PROC
EXTERN mem_target_029DC0:PROC
EXTERN mem_target_029DF0:PROC
EXTERN mem_target_029E10:PROC
EXTERN mem_target_029E40:PROC
EXTERN mem_target_029E80:PROC
EXTERN mem_target_029EB0:PROC
EXTERN mem_target_029EF0:PROC
EXTERN mem_target_029F30:PROC
EXTERN mem_target_029F80:PROC
EXTERN mem_target_029FC0:PROC
EXTERN mem_target_02A010:PROC
EXTERN mem_target_02A380:PROC
EXTERN mem_target_02A3B0:PROC
EXTERN mem_target_02A3F0:PROC
EXTERN mem_target_02A420:PROC
EXTERN mem_target_02A450:PROC
EXTERN mem_target_02A4A0:PROC
EXTERN mem_target_02A560:PROC
EXTERN mem_target_02A5C0:PROC
EXTERN mem_target_02A5E0:PROC
EXTERN mem_target_02A600:PROC
EXTERN mem_target_02A630:PROC
EXTERN mem_target_02A670:PROC
EXTERN mem_target_02A6A0:PROC
EXTERN mem_target_02A6E0:PROC
EXTERN mem_target_02A710:PROC
EXTERN mem_target_02A750:PROC
EXTERN mem_target_02A770:PROC
EXTERN mem_target_02A790:PROC
EXTERN mem_target_02A7B0:PROC
EXTERN mem_target_02A7E0:PROC
EXTERN mem_target_02A800:PROC
EXTERN mem_target_02A850:PROC
EXTERN mem_target_02A890:PROC
EXTERN mem_target_02A8C0:PROC
EXTERN mem_target_02A910:PROC
EXTERN mem_target_02A930:PROC
EXTERN mem_target_02A950:PROC
EXTERN mem_target_02A9A0:PROC
EXTERN mem_target_02AA60:PROC
EXTERN mem_target_02AAB0:PROC
EXTERN mem_target_02AB00:PROC
EXTERN mem_target_02AB40:PROC
EXTERN mem_target_02AB80:PROC
EXTERN mem_target_02ABB0:PROC
EXTERN mem_target_02ABE0:PROC
EXTERN mem_target_02AC20:PROC
EXTERN mem_target_02AC40:PROC
EXTERN mem_target_02AC60:PROC
EXTERN mem_target_02AC80:PROC
EXTERN mem_target_02ACA0:PROC
EXTERN mem_target_02ACC0:PROC
EXTERN mem_target_02ACE0:PROC
EXTERN mem_target_02AD00:PROC
EXTERN mem_target_02AD20:PROC
EXTERN mem_target_02AD40:PROC
EXTERN mem_target_02AD60:PROC
EXTERN mem_target_02AD80:PROC
EXTERN mem_target_02ADC0:PROC
EXTERN mem_target_02ADE0:PROC
EXTERN mem_target_02AE00:PROC
EXTERN mem_target_02AE20:PROC
EXTERN mem_target_02AE50:PROC

.code
PUBLIC btkThrGetCurThreadID
btkThrGetCurThreadID PROC
    DB 48h
    jmp QWORD PTR [btkThrGetCurThreadID_slot]
btkThrGetCurThreadID ENDP

PUBLIC btkYield
btkYield PROC
    DB 48h
    jmp QWORD PTR [btkYield_slot]
btkYield ENDP

PUBLIC btk_searchenv
btk_searchenv PROC
    DB 48h
    jmp QWORD PTR [btk_searchenv_slot]
btk_searchenv ENDP

PUBLIC btk_makepath
btk_makepath PROC
    DB 48h
    jmp QWORD PTR [btk_makepath_slot]
btk_makepath ENDP

PUBLIC btk_fullpath
btk_fullpath PROC
    DB 48h
    jmp QWORD PTR [btk_fullpath_slot]
btk_fullpath ENDP

PUBLIC btk_splitpath
btk_splitpath PROC
    DB 48h
    jmp QWORD PTR [btk_splitpath_slot]
btk_splitpath ENDP

PUBLIC btk_funlockfile
btk_funlockfile PROC
    DB 48h
    jmp QWORD PTR [btk_funlockfile_slot]
btk_funlockfile ENDP

PUBLIC btk_flockfile
btk_flockfile PROC
    DB 48h
    jmp QWORD PTR [btk_flockfile_slot]
btk_flockfile ENDP

PUBLIC btk_mbsrchr
btk_mbsrchr PROC
    DB 48h
    jmp QWORD PTR [btk_mbsrchr_slot]
btk_mbsrchr ENDP

PUBLIC btk_mbsrev
btk_mbsrev PROC
    DB 48h
    jmp QWORD PTR [btk_mbsrev_slot]
btk_mbsrev ENDP

PUBLIC btk_mbsset
btk_mbsset PROC
    DB 48h
    jmp QWORD PTR [btk_mbsset_slot]
btk_mbsset ENDP

PUBLIC btk_mbsnbcpy
btk_mbsnbcpy PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnbcpy_slot]
btk_mbsnbcpy ENDP

PUBLIC btk_mbsspnp
btk_mbsspnp PROC
    DB 48h
    jmp QWORD PTR [btk_mbsspnp_slot]
btk_mbsspnp ENDP

PUBLIC rtl_mbsstr
rtl_mbsstr PROC
    DB 48h
    jmp QWORD PTR [rtl_mbsstr_slot]
rtl_mbsstr ENDP

PUBLIC btk_mbstok
btk_mbstok PROC
    DB 48h
    jmp QWORD PTR [btk_mbstok_slot]
btk_mbstok ENDP

PUBLIC btk_mbsnbcoll
btk_mbsnbcoll PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnbcoll_slot]
btk_mbsnbcoll ENDP

PUBLIC btk_mbstrlen
btk_mbstrlen PROC
    DB 48h
    jmp QWORD PTR [btk_mbstrlen_slot]
btk_mbstrlen ENDP

PUBLIC btk_mbccpy
btk_mbccpy PROC
    DB 48h
    jmp QWORD PTR [btk_mbccpy_slot]
btk_mbccpy ENDP

PUBLIC btk_mbspbrk
btk_mbspbrk PROC
    DB 48h
    jmp QWORD PTR [btk_mbspbrk_slot]
btk_mbspbrk ENDP

PUBLIC btk_ismbstrail
btk_ismbstrail PROC
    DB 48h
    jmp QWORD PTR [btk_ismbstrail_slot]
btk_ismbstrail ENDP

PUBLIC btk_mbsnset
btk_mbsnset PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnset_slot]
btk_mbsnset ENDP

PUBLIC btk_mbsnbicmp
btk_mbsnbicmp PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnbicmp_slot]
btk_mbsnbicmp ENDP

PUBLIC btk_mbsninc
btk_mbsninc PROC
    DB 48h
    jmp QWORD PTR [btk_mbsninc_slot]
btk_mbsninc ENDP

PUBLIC btk_mbsnbcmp
btk_mbsnbcmp PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnbcmp_slot]
btk_mbsnbcmp ENDP

PUBLIC btk_mbsnicoll
btk_mbsnicoll PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnicoll_slot]
btk_mbsnicoll ENDP

PUBLIC btk_mbsnbcat
btk_mbsnbcat PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnbcat_slot]
btk_mbsnbcat ENDP

PUBLIC btk_mbslen
btk_mbslen PROC
    DB 48h
    jmp QWORD PTR [btk_mbslen_slot]
btk_mbslen ENDP

PUBLIC btk_mbsinc
btk_mbsinc PROC
    DB 48h
    jmp QWORD PTR [btk_mbsinc_slot]
btk_mbsinc ENDP

PUBLIC btk_mbsicoll
btk_mbsicoll PROC
    DB 48h
    jmp QWORD PTR [btk_mbsicoll_slot]
btk_mbsicoll ENDP

PUBLIC btk_mbsicmp
btk_mbsicmp PROC
    DB 48h
    jmp QWORD PTR [btk_mbsicmp_slot]
btk_mbsicmp ENDP

PUBLIC btk_mbsdec
btk_mbsdec PROC
    DB 48h
    jmp QWORD PTR [btk_mbsdec_slot]
btk_mbsdec ENDP

PUBLIC btk_mbscoll
btk_mbscoll PROC
    DB 48h
    jmp QWORD PTR [btk_mbscoll_slot]
btk_mbscoll ENDP

PUBLIC btk_mbscmp
btk_mbscmp PROC
    DB 48h
    jmp QWORD PTR [btk_mbscmp_slot]
btk_mbscmp ENDP

PUBLIC btk_mbsnicmp
btk_mbsnicmp PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnicmp_slot]
btk_mbsnicmp ENDP

PUBLIC btk_mbsnbicoll
btk_mbsnbicoll PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnbicoll_slot]
btk_mbsnbicoll ENDP

PUBLIC btk_mbsnbset
btk_mbsnbset PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnbset_slot]
btk_mbsnbset ENDP

PUBLIC btk_mbschr
btk_mbschr PROC
    DB 48h
    jmp QWORD PTR [btk_mbschr_slot]
btk_mbschr ENDP

PUBLIC btk_mbsbtype
btk_mbsbtype PROC
    DB 48h
    jmp QWORD PTR [btk_mbsbtype_slot]
btk_mbsbtype ENDP

PUBLIC btk_mbsncat
btk_mbsncat PROC
    DB 48h
    jmp QWORD PTR [btk_mbsncat_slot]
btk_mbsncat ENDP

PUBLIC btk_mbsnextc
btk_mbsnextc PROC
    DB 48h
    jmp QWORD PTR [btk_mbsnextc_slot]
btk_mbsnextc ENDP

PUBLIC btk_mbsncmp
btk_mbsncmp PROC
    DB 48h
    jmp QWORD PTR [btk_mbsncmp_slot]
btk_mbsncmp ENDP

PUBLIC btk_mbsncoll
btk_mbsncoll PROC
    DB 48h
    jmp QWORD PTR [btk_mbsncoll_slot]
btk_mbsncoll ENDP

PUBLIC btk_ismbslead
btk_ismbslead PROC
    DB 48h
    jmp QWORD PTR [btk_ismbslead_slot]
btk_ismbslead ENDP

PUBLIC btk_mbsncpy
btk_mbsncpy PROC
    DB 48h
    jmp QWORD PTR [btk_mbsncpy_slot]
btk_mbsncpy ENDP

PUBLIC btk_mbbtype
btk_mbbtype PROC
    DB 48h
    jmp QWORD PTR [btk_mbbtype_slot]
btk_mbbtype ENDP

PUBLIC btk_ungetwc
btk_ungetwc PROC
    DB 48h
    jmp QWORD PTR [btk_ungetwc_slot]
btk_ungetwc ENDP

PUBLIC btk_ungetc
btk_ungetc PROC
    DB 48h
    jmp QWORD PTR [btk_ungetc_slot]
btk_ungetc ENDP

PUBLIC btk_setvbuf
btk_setvbuf PROC
    DB 48h
    jmp QWORD PTR [btk_setvbuf_slot]
btk_setvbuf ENDP

PUBLIC rtl_getcwd
rtl_getcwd PROC
    DB 48h
    jmp QWORD PTR [rtl_getcwd_slot]
rtl_getcwd ENDP

PUBLIC btk_setbuf
btk_setbuf PROC
    DB 48h
    jmp QWORD PTR [btk_setbuf_slot]
btk_setbuf ENDP

PUBLIC btk_feof
btk_feof PROC
    DB 48h
    jmp QWORD PTR [btk_feof_slot]
btk_feof ENDP

PUBLIC btk_ferror
btk_ferror PROC
    DB 48h
    jmp QWORD PTR [btk_ferror_slot]
btk_ferror ENDP

PUBLIC btk_fileno
btk_fileno PROC
    DB 48h
    jmp QWORD PTR [btk_fileno_slot]
btk_fileno ENDP

PUBLIC btk_mbsdup
btk_mbsdup PROC
    DB 48h
    jmp QWORD PTR [btk_mbsdup_slot]
btk_mbsdup ENDP

PUBLIC btk_mbscat
btk_mbscat PROC
    DB 48h
    jmp QWORD PTR [btk_mbscat_slot]
btk_mbscat ENDP

PUBLIC btk_mbscpy
btk_mbscpy PROC
    DB 48h
    jmp QWORD PTR [btk_mbscpy_slot]
btk_mbscpy ENDP

; Memory hook exports retain the original 48 FF 25 jump-through-slot encoding.
PUBLIC alloc_memmgr
alloc_memmgr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4A0]
alloc_memmgr ENDP

PUBLIC alloc_pool
alloc_pool PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E238]
alloc_pool ENDP

PUBLIC alloc_pool_mopt
alloc_pool_mopt PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E270]
alloc_pool_mopt ENDP

PUBLIC alloc_zone
alloc_zone PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3D0]
alloc_zone ENDP

PUBLIC alloc_zone_LOC
alloc_zone_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E588]
alloc_zone_LOC ENDP

PUBLIC btk_access
btk_access PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9F8]
btk_access ENDP

PUBLIC btk_btowc
btk_btowc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E780]
btk_btowc ENDP

PUBLIC btk_chdir
btk_chdir PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA08]
btk_chdir ENDP

PUBLIC btk_chmod
btk_chmod PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9F0]
btk_chmod ENDP

PUBLIC btk_creat
btk_creat PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9E8]
btk_creat ENDP

PUBLIC btk_execv
btk_execv PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E940]
btk_execv ENDP

PUBLIC btk_execve
btk_execve PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E950]
btk_execve ENDP

PUBLIC btk_execvp
btk_execvp PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E948]
btk_execvp ENDP

PUBLIC btk_execvpe
btk_execvpe PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E970]
btk_execvpe ENDP

PUBLIC btk_fclose
btk_fclose PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA88]
btk_fclose ENDP

PUBLIC btk_fdopen
btk_fdopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA70]
btk_fdopen ENDP

PUBLIC btk_findfirst
btk_findfirst PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E998]
btk_findfirst ENDP

PUBLIC btk_findfirst64
btk_findfirst64 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9A0]
btk_findfirst64 ENDP

PUBLIC btk_findfirsti64
btk_findfirsti64 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9A8]
btk_findfirsti64 ENDP

PUBLIC btk_findnext
btk_findnext PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9B0]
btk_findnext ENDP

PUBLIC btk_findnext64
btk_findnext64 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9B8]
btk_findnext64 ENDP

PUBLIC btk_findnexti64
btk_findnexti64 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9C0]
btk_findnexti64 ENDP

PUBLIC btk_fopen
btk_fopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA58]
btk_fopen ENDP

PUBLIC btk_freopen
btk_freopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA68]
btk_freopen ENDP

PUBLIC btk_fsopen
btk_fsopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA60]
btk_fsopen ENDP

PUBLIC btk_getcwd
btk_getcwd PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA10]
btk_getcwd ENDP

PUBLIC btk_getdcwd
btk_getdcwd PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E980]
btk_getdcwd ENDP

PUBLIC btk_getenv
btk_getenv PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA40]
btk_getenv ENDP

PUBLIC btk_iswalnum
btk_iswalnum PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E790]
btk_iswalnum ENDP

PUBLIC btk_iswalpha
btk_iswalpha PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E798]
btk_iswalpha ENDP

PUBLIC btk_iswascii
btk_iswascii PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7A0]
btk_iswascii ENDP

PUBLIC btk_iswcntrl
btk_iswcntrl PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7A8]
btk_iswcntrl ENDP

PUBLIC btk_iswctype
btk_iswctype PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E810]
btk_iswctype ENDP

PUBLIC btk_iswdigit
btk_iswdigit PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7B0]
btk_iswdigit ENDP

PUBLIC btk_iswgraph
btk_iswgraph PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7B8]
btk_iswgraph ENDP

PUBLIC btk_iswlower
btk_iswlower PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7C0]
btk_iswlower ENDP

PUBLIC btk_iswprint
btk_iswprint PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7C8]
btk_iswprint ENDP

PUBLIC btk_iswpunct
btk_iswpunct PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7D0]
btk_iswpunct ENDP

PUBLIC btk_iswrtol
btk_iswrtol PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7F0]
btk_iswrtol ENDP

PUBLIC btk_iswspace
btk_iswspace PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7D8]
btk_iswspace ENDP

PUBLIC btk_iswupper
btk_iswupper PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7E0]
btk_iswupper ENDP

PUBLIC btk_iswxdigit
btk_iswxdigit PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7E8]
btk_iswxdigit ENDP

PUBLIC btk_mbclen
btk_mbclen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8B8]
btk_mbclen ENDP

PUBLIC btk_mblen
btk_mblen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E838]
btk_mblen ENDP

PUBLIC btk_mbrlen
btk_mbrlen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E840]
btk_mbrlen ENDP

PUBLIC btk_mbrtowc
btk_mbrtowc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E858]
btk_mbrtowc ENDP

PUBLIC btk_mbscspn
btk_mbscspn PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8C0]
btk_mbscspn ENDP

PUBLIC btk_mbslwr
btk_mbslwr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8C8]
btk_mbslwr ENDP

PUBLIC btk_mbsnbcnt
btk_mbsnbcnt PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8D0]
btk_mbsnbcnt ENDP

PUBLIC btk_mbsnccnt
btk_mbsnccnt PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8D8]
btk_mbsnccnt ENDP

PUBLIC btk_mbsrtowcs
btk_mbsrtowcs PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E880]
btk_mbsrtowcs ENDP

PUBLIC btk_mbsspn
btk_mbsspn PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8E0]
btk_mbsspn ENDP

PUBLIC btk_mbsstr
btk_mbsstr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8E8]
btk_mbsstr ENDP

PUBLIC btk_mbstowcs
btk_mbstowcs PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E878]
btk_mbstowcs ENDP

PUBLIC btk_mbsupr
btk_mbsupr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8F0]
btk_mbsupr ENDP

PUBLIC btk_mbtowc
btk_mbtowc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E848]
btk_mbtowc ENDP

PUBLIC btk_mbtowc_2
btk_mbtowc_2 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E850]
btk_mbtowc_2 ENDP

PUBLIC btk_mkdir
btk_mkdir PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E990]
btk_mkdir ENDP

PUBLIC btk_mktemp
btk_mktemp PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E938]
btk_mktemp ENDP

PUBLIC btk_pclose
btk_pclose PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA80]
btk_pclose ENDP

PUBLIC btk_popen
btk_popen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA78]
btk_popen ENDP

PUBLIC btk_putenv
btk_putenv PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA48]
btk_putenv ENDP

PUBLIC btk_remove
btk_remove PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA28]
btk_remove ENDP

PUBLIC btk_rename
btk_rename PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA30]
btk_rename ENDP

PUBLIC btk_rmdir
btk_rmdir PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA00]
btk_rmdir ENDP

PUBLIC btk_spawnv
btk_spawnv PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E958]
btk_spawnv ENDP

PUBLIC btk_spawnve
btk_spawnve PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E968]
btk_spawnve ENDP

PUBLIC btk_spawnvp
btk_spawnvp PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E960]
btk_spawnvp ENDP

PUBLIC btk_spawnvpe
btk_spawnvpe PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E978]
btk_spawnvpe ENDP

PUBLIC btk_stat
btk_stat PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA50]
btk_stat ENDP

PUBLIC btk_stat64
btk_stat64 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9C8]
btk_stat64 ENDP

PUBLIC btk_stati64
btk_stati64 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9D0]
btk_stati64 ENDP

PUBLIC btk_strcasecmp
btk_strcasecmp PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8A0]
btk_strcasecmp ENDP

PUBLIC btk_strcasecoll
btk_strcasecoll PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E910]
btk_strcasecoll ENDP

PUBLIC btk_strcoll
btk_strcoll PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8B0]
btk_strcoll ENDP

PUBLIC btk_strftime
btk_strftime PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E920]
btk_strftime ENDP

PUBLIC btk_strlwr
btk_strlwr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E900]
btk_strlwr ENDP

PUBLIC btk_strncasecmp
btk_strncasecmp PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8A8]
btk_strncasecmp ENDP

PUBLIC btk_strncasecoll
btk_strncasecoll PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E918]
btk_strncasecoll ENDP

PUBLIC btk_strncoll
btk_strncoll PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E908]
btk_strncoll ENDP

PUBLIC btk_strupr
btk_strupr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E8F8]
btk_strupr ENDP

PUBLIC btk_system
btk_system PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA38]
btk_system ENDP

PUBLIC btk_tempnam
btk_tempnam PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E930]
btk_tempnam ENDP

PUBLIC btk_tmpfile
btk_tmpfile PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA90]
btk_tmpfile ENDP

PUBLIC btk_tmpnam
btk_tmpnam PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E928]
btk_tmpnam ENDP

PUBLIC btk_towctrans
btk_towctrans PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E818]
btk_towctrans ENDP

PUBLIC btk_towlower
btk_towlower PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E800]
btk_towlower ENDP

PUBLIC btk_towupper
btk_towupper PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E808]
btk_towupper ENDP

PUBLIC btk_unlink
btk_unlink PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA20]
btk_unlink ENDP

PUBLIC btk_utime
btk_utime PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9D8]
btk_utime ENDP

PUBLIC btk_utime64
btk_utime64 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E9E0]
btk_utime64 ENDP

PUBLIC btk_wcrtomb
btk_wcrtomb PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E868]
btk_wcrtomb ENDP

PUBLIC btk_wcscasecmp
btk_wcscasecmp PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E820]
btk_wcscasecmp ENDP

PUBLIC btk_wcscoll
btk_wcscoll PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E830]
btk_wcscoll ENDP

PUBLIC btk_wcsncasecmp
btk_wcsncasecmp PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E828]
btk_wcsncasecmp ENDP

PUBLIC btk_wcsrtombs
btk_wcsrtombs PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E870]
btk_wcsrtombs ENDP

PUBLIC btk_wcstombs
btk_wcstombs PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E888]
btk_wcstombs ENDP

PUBLIC btk_wctob
btk_wctob PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E788]
btk_wctob ENDP

PUBLIC btk_wctomb
btk_wctomb PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E860]
btk_wctomb ENDP

PUBLIC btk_wfdopen
btk_wfdopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E700]
btk_wfdopen ENDP

.data
btkThrGetCurThreadID_slot QWORD 059B26h
btkYield_slot QWORD 059DE6h
btk_searchenv_slot QWORD 05C206h
btk_makepath_slot QWORD 05C1C6h
btk_fullpath_slot QWORD 05C1BAh
btk_splitpath_slot QWORD 05C1D2h
btk_funlockfile_slot QWORD 05BE46h
btk_flockfile_slot QWORD 05BE38h
btk_mbsrchr_slot QWORD 05C49Ch
btk_mbsrev_slot QWORD 05C4A8h
btk_mbsset_slot QWORD 05C4B2h
btk_mbsnbcpy_slot QWORD 05C3E2h
btk_mbsspnp_slot QWORD 05C4C6h
rtl_mbsstr_slot QWORD 05C4D2h
btk_mbstok_slot QWORD 05C4DCh
btk_mbsnbcoll_slot QWORD 05C3C8h
btk_mbstrlen_slot QWORD 05C196h
btk_mbccpy_slot QWORD 05C4FAh
btk_mbspbrk_slot QWORD 05C490h
btk_ismbstrail_slot QWORD 05C512h
btk_mbsnset_slot QWORD 05C484h
btk_mbsnbicmp_slot QWORD 05C3EEh
btk_mbsninc_slot QWORD 05C478h
btk_mbsnbcmp_slot QWORD 05C3BCh
btk_mbsnicoll_slot QWORD 05C46Ah
btk_mbsnbcat_slot QWORD 05C3B0h
btk_mbslen_slot QWORD 05C39Ch
btk_mbsinc_slot QWORD 05C392h
btk_mbsicoll_slot QWORD 05C386h
btk_mbsicmp_slot QWORD 05C37Ah
btk_mbsdec_slot QWORD 05C370h
btk_mbscoll_slot QWORD 05C358h
btk_mbscmp_slot QWORD 05C34Eh
btk_mbsnicmp_slot QWORD 05C45Eh
btk_mbsnbicoll_slot QWORD 05C3FCh
btk_mbsnbset_slot QWORD 05C40Ah
btk_mbschr_slot QWORD 05C344h
btk_mbsbtype_slot QWORD 05C338h
btk_mbsncat_slot QWORD 05C416h
btk_mbsnextc_slot QWORD 05C452h
btk_mbsncmp_slot QWORD 05C42Eh
btk_mbsncoll_slot QWORD 05C43Ah
btk_ismbslead_slot QWORD 05C504h
btk_mbsncpy_slot QWORD 05C446h
btk_mbbtype_slot QWORD 05C32Ch
btk_ungetwc_slot QWORD 05C056h
btk_ungetc_slot QWORD 05BE2Eh
btk_setvbuf_slot QWORD 05BE24h
rtl_getcwd_slot QWORD 05C520h
btk_setbuf_slot QWORD 05C664h
btk_feof_slot QWORD 05C5E2h
btk_ferror_slot QWORD 05C5EAh
btk_fileno_slot QWORD 05C5FCh
btk_mbsdup_slot QWORD 05C76Ch
btk_mbscat_slot QWORD 05C776h
btk_mbscpy_slot QWORD 05C780h

mem_slot_05E238 QWORD OFFSET mem_target_01ACC0
mem_slot_05E270 QWORD OFFSET mem_target_01AE00
mem_slot_05E3D0 QWORD OFFSET mem_target_01B780
mem_slot_05E4A0 QWORD OFFSET mem_target_01BBA0
mem_slot_05E588 QWORD OFFSET mem_target_01C090
mem_slot_05E700 QWORD OFFSET mem_target_02A560
mem_slot_05E780 QWORD OFFSET mem_target_02A910
mem_slot_05E788 QWORD OFFSET mem_target_02A930
mem_slot_05E790 QWORD OFFSET mem_target_02AD00
mem_slot_05E798 QWORD OFFSET mem_target_02AC20
mem_slot_05E7A0 QWORD OFFSET mem_target_02AD80
mem_slot_05E7A8 QWORD OFFSET mem_target_02AD60
mem_slot_05E7B0 QWORD OFFSET mem_target_02AC80
mem_slot_05E7B8 QWORD OFFSET mem_target_02AD40
mem_slot_05E7C0 QWORD OFFSET mem_target_02AC60
mem_slot_05E7C8 QWORD OFFSET mem_target_02AD20
mem_slot_05E7D0 QWORD OFFSET mem_target_02ACE0
mem_slot_05E7D8 QWORD OFFSET mem_target_02ACC0
mem_slot_05E7E0 QWORD OFFSET mem_target_02AC40
mem_slot_05E7E8 QWORD OFFSET mem_target_02ACA0
mem_slot_05E7F0 QWORD OFFSET mem_target_02ADC0
mem_slot_05E800 QWORD OFFSET mem_target_02AE00
mem_slot_05E808 QWORD OFFSET mem_target_02ADE0
mem_slot_05E810 QWORD OFFSET mem_target_02AE20
mem_slot_05E818 QWORD OFFSET mem_target_02AE50
mem_slot_05E820 QWORD OFFSET mem_target_02ABB0
mem_slot_05E828 QWORD OFFSET mem_target_02ABE0
mem_slot_05E830 QWORD OFFSET mem_target_02AB80
mem_slot_05E838 QWORD OFFSET mem_target_029C50
mem_slot_05E840 QWORD OFFSET mem_target_029C80
mem_slot_05E848 QWORD OFFSET mem_target_02A850
mem_slot_05E850 QWORD OFFSET mem_target_02A8C0
mem_slot_05E858 QWORD OFFSET mem_target_02A950
mem_slot_05E860 QWORD OFFSET mem_target_02A890
mem_slot_05E868 QWORD OFFSET mem_target_02A9A0
mem_slot_05E870 QWORD OFFSET mem_target_02AAB0
mem_slot_05E878 QWORD OFFSET mem_target_02AB00
mem_slot_05E880 QWORD OFFSET mem_target_02AA60
mem_slot_05E888 QWORD OFFSET mem_target_02AB40
mem_slot_05E8A0 QWORD OFFSET mem_target_02A6E0
mem_slot_05E8A8 QWORD OFFSET mem_target_02A710
mem_slot_05E8B0 QWORD OFFSET mem_target_02A600
mem_slot_05E8B8 QWORD OFFSET mem_target_029CC0
mem_slot_05E8C0 QWORD OFFSET mem_target_029CE0
mem_slot_05E8C8 QWORD OFFSET mem_target_029D10
mem_slot_05E8D0 QWORD OFFSET mem_target_029D30
mem_slot_05E8D8 QWORD OFFSET mem_target_029D60
mem_slot_05E8E0 QWORD OFFSET mem_target_029D90
mem_slot_05E8E8 QWORD OFFSET mem_target_029DC0
mem_slot_05E8F0 QWORD OFFSET mem_target_029DF0
mem_slot_05E8F8 QWORD OFFSET mem_target_02A770
mem_slot_05E900 QWORD OFFSET mem_target_02A750
mem_slot_05E908 QWORD OFFSET mem_target_02A630
mem_slot_05E910 QWORD OFFSET mem_target_02A670
mem_slot_05E918 QWORD OFFSET mem_target_02A6A0
mem_slot_05E920 QWORD OFFSET mem_target_02A800
mem_slot_05E928 QWORD OFFSET mem_target_02A790
mem_slot_05E930 QWORD OFFSET mem_target_02A7B0
mem_slot_05E938 QWORD OFFSET mem_target_02A7E0
mem_slot_05E940 QWORD OFFSET mem_target_029E10
mem_slot_05E948 QWORD OFFSET mem_target_029E80
mem_slot_05E950 QWORD OFFSET mem_target_029E40
mem_slot_05E958 QWORD OFFSET mem_target_029EF0
mem_slot_05E960 QWORD OFFSET mem_target_029F80
mem_slot_05E968 QWORD OFFSET mem_target_029F30
mem_slot_05E970 QWORD OFFSET mem_target_029EB0
mem_slot_05E978 QWORD OFFSET mem_target_029FC0
mem_slot_05E980 QWORD OFFSET mem_target_0298C0
mem_slot_05E990 QWORD OFFSET mem_target_029830
mem_slot_05E998 QWORD OFFSET mem_target_029A40
mem_slot_05E9A0 QWORD OFFSET mem_target_029A70
mem_slot_05E9A8 QWORD OFFSET mem_target_029AA0
mem_slot_05E9B0 QWORD OFFSET mem_target_029AD0
mem_slot_05E9B8 QWORD OFFSET mem_target_029B00
mem_slot_05E9C0 QWORD OFFSET mem_target_029B30
mem_slot_05E9C8 QWORD OFFSET mem_target_029B90
mem_slot_05E9D0 QWORD OFFSET mem_target_029BC0
mem_slot_05E9D8 QWORD OFFSET mem_target_029BF0
mem_slot_05E9E0 QWORD OFFSET mem_target_029C20
mem_slot_05E9E8 QWORD OFFSET mem_target_029900
mem_slot_05E9F0 QWORD OFFSET mem_target_0297D0
mem_slot_05E9F8 QWORD OFFSET mem_target_029770
mem_slot_05EA00 QWORD OFFSET mem_target_029850
mem_slot_05EA08 QWORD OFFSET mem_target_029870
mem_slot_05EA10 QWORD OFFSET mem_target_029890
mem_slot_05EA20 QWORD OFFSET mem_target_0299D0
mem_slot_05EA28 QWORD OFFSET mem_target_0299F0
mem_slot_05EA30 QWORD OFFSET mem_target_029A10
mem_slot_05EA38 QWORD OFFSET mem_target_02A010
mem_slot_05EA40 QWORD OFFSET mem_target_0296A0
mem_slot_05EA48 QWORD OFFSET mem_target_029710
mem_slot_05EA50 QWORD OFFSET mem_target_029B60
mem_slot_05EA58 QWORD OFFSET mem_target_02A380
mem_slot_05EA60 QWORD OFFSET mem_target_02A4A0
mem_slot_05EA68 QWORD OFFSET mem_target_02A3B0
mem_slot_05EA70 QWORD OFFSET mem_target_02A3F0
mem_slot_05EA78 QWORD OFFSET mem_target_02A420
mem_slot_05EA80 QWORD OFFSET mem_target_02A450
mem_slot_05EA88 QWORD OFFSET mem_target_02A5E0
mem_slot_05EA90 QWORD OFFSET mem_target_02A5C0

END
