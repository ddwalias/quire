; Jump-through-slot thunks of rtlcoremt.dll whose slot holds a constant (not an image pointer).
; MSVC emits pointer tail calls as mov/jmp reg, but the original encodes them as REX.W jmp [slot]
; (48 FF 25 disp32); db 48h reproduces that encoding, which no C or C++ source gives (D10/D20 native rule).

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

END
