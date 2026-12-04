EXTERN __imp_btkAoCasPtr:QWORD
EXTERN __imp_btkAoSwapPtr:QWORD
EXTERN __imp_DeleteCriticalSection:QWORD
EXTERN __imp__filelengthi64:QWORD
EXTERN __imp_free:QWORD
EXTERN __imp__mbschr:QWORD
EXTERN strchr:PROC
EXTERN strrchr:PROC
EXTERN wcschr:PROC
EXTERN wcsrchr:PROC
EXTERN memchr:PROC
EXTERN strstr:PROC
EXTERN wcsstr:PROC

.code

PUBLIC baselibmt_ao_cas_waiter
baselibmt_ao_cas_waiter PROC
    DB 48h
    jmp QWORD PTR [__imp_btkAoCasPtr]
baselibmt_ao_cas_waiter ENDP

PUBLIC baselibmt_ao_cas_event
baselibmt_ao_cas_event PROC
    DB 48h
    jmp QWORD PTR [__imp_btkAoCasPtr]
baselibmt_ao_cas_event ENDP

PUBLIC baselibmt_ao_swap_waiter
baselibmt_ao_swap_waiter PROC
    DB 48h
    jmp QWORD PTR [__imp_btkAoSwapPtr]
baselibmt_ao_swap_waiter ENDP

PUBLIC baselibmt_thr_mutex_dtor
baselibmt_thr_mutex_dtor PROC
    DB 48h
    jmp QWORD PTR [__imp_DeleteCriticalSection]
baselibmt_thr_mutex_dtor ENDP

PUBLIC baselibmt_file_get_size
baselibmt_file_get_size PROC
    DB 48h
    jmp QWORD PTR [__imp__filelengthi64]
baselibmt_file_get_size ENDP

PUBLIC baselibmt_thr_startup_delete
baselibmt_thr_startup_delete PROC
    DB 48h
    jmp QWORD PTR [__imp_free]
baselibmt_thr_startup_delete ENDP

PUBLIC baselibmt_mbschr
baselibmt_mbschr PROC
    DB 48h
    jmp QWORD PTR [__imp__mbschr]
baselibmt_mbschr ENDP

PUBLIC baselibmt_strchr
baselibmt_strchr PROC
    jmp strchr
baselibmt_strchr ENDP

PUBLIC baselibmt_strrchr
baselibmt_strrchr PROC
    jmp strrchr
baselibmt_strrchr ENDP

PUBLIC baselibmt_wcschr
baselibmt_wcschr PROC
    jmp wcschr
baselibmt_wcschr ENDP

PUBLIC baselibmt_wcsrchr
baselibmt_wcsrchr PROC
    jmp wcsrchr
baselibmt_wcsrchr ENDP

PUBLIC baselibmt_memchr
baselibmt_memchr PROC
    jmp memchr
baselibmt_memchr ENDP

PUBLIC baselibmt_strstr
baselibmt_strstr PROC
    jmp strstr
baselibmt_strstr ENDP

PUBLIC baselibmt_wcsstr
baselibmt_wcsstr PROC
    jmp wcsstr
baselibmt_wcsstr ENDP

END
