EXTERN __imp_ucol_open_68:QWORD
EXTERN __imp_ucol_close_68:QWORD
EXTERN __imp_ucol_strcoll_68:QWORD
EXTERN __imp_ucol_setAttribute_68:QWORD
EXTERN __imp_btkLangToPosixLocale:QWORD
EXTERN __imp_btkLangGetPosixLocale:QWORD
EXTERN __imp_uTranslateError:QWORD
EXTERN ucol_open_68:PROC
EXTERN ucol_close_68:PROC

.code

PUBLIC btkUCol_CreateNew
btkUCol_CreateNew PROC FRAME
    DB 40h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rdi, rcx
    test rcx, rcx
    je short btkUCol_CreateNew_null
    mov QWORD PTR [rsp+38h], rbx
    mov DWORD PTR [rsp+30h], 0
    cmp edx, 14h
    ja short btkUCol_CreateNew_default_locale
    mov ecx, edx
    call QWORD PTR [__imp_btkLangToPosixLocale]
    jmp short btkUCol_CreateNew_open
btkUCol_CreateNew_default_locale:
    call QWORD PTR [__imp_btkLangGetPosixLocale]
btkUCol_CreateNew_open:
    lea rdx, [rsp+30h]
    mov rcx, rax
    call ucol_open_68
    mov ecx, DWORD PTR [rsp+30h]
    mov QWORD PTR [rdi], rax
    call QWORD PTR [__imp_uTranslateError]
    mov ebx, eax
    test eax, eax
    je short btkUCol_CreateNew_epilog
    mov rcx, QWORD PTR [rdi]
    test rcx, rcx
    je short btkUCol_CreateNew_epilog
    call ucol_close_68
btkUCol_CreateNew_return:
    mov eax, ebx
btkUCol_CreateNew_epilog:
    mov rbx, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    ret
btkUCol_CreateNew_null:
    mov eax, 23h
    add rsp, 20h
    pop rdi
    ret
btkUCol_CreateNew ENDP

PUBLIC btkUCol_WStrColl
btkUCol_WStrColl PROC
    DB 0E9h, 0Ch, 0, 0, 0
    jmp QWORD PTR [__imp_ucol_open_68]
    jmp QWORD PTR [__imp_ucol_close_68]
btkUCol_WStrColl_strcoll:
    jmp QWORD PTR [__imp_ucol_strcoll_68]
    jmp QWORD PTR [__imp_ucol_setAttribute_68]
btkUCol_WStrColl ENDP

END
