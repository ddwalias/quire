EXTERN __imp_btkAoCasPtr:QWORD
EXTERN __imp_btkAoSwapPtr:QWORD
EXTERN __imp_DeleteCriticalSection:QWORD
EXTERN __imp__filelengthi64:QWORD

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

END
