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
EXTERN GetCurrentProcessId:PROC
EXTERN ??_V@YAXPEAX@Z:PROC
EXTERN ??_V@YAXPEAX_K@Z:PROC
EXTERN ??3@YAXPEAX@Z:PROC
EXTERN ??3@YAXPEAX_K@Z:PROC
EXTERN ??2@YAPEAX_K@Z:PROC
EXTERN ?GetNHeaders@btkMPHeaders@@QEBAIXZ:PROC
EXTERN ?GetFieldName@btkNMSRecord@@QEBAPEBDI@Z:PROC
EXTERN ?GetFieldValue@btkNMSRecord@@QEBAPEBDI@Z:PROC
EXTERN ?IsAssociated@btkNMSRecord@@QEBA_NXZ:PROC
EXTERN ?UsePortN@btkNMSServerProxy@@QEAAXI@Z:PROC

.code

PUBLIC ??2@YAPEAX_KPEAX@Z
??2@YAPEAX_KPEAX@Z PROC
    mov rax, rdx
    ret
??2@YAPEAX_KPEAX@Z ENDP

PUBLIC ?_Mysize@?$deque@VbtkFSPath@@V?$allocator@VbtkFSPath@@@std@@@std@@AEAAAEA_KXZ
?_Mysize@?$deque@VbtkFSPath@@V?$allocator@VbtkFSPath@@@std@@@std@@AEAAAEA_KXZ PROC
    lea rax, [rcx+20h]
    ret
?_Mysize@?$deque@VbtkFSPath@@V?$allocator@VbtkFSPath@@@std@@@std@@AEAAAEA_KXZ ENDP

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

PUBLIC baselibmt_array_delete
baselibmt_array_delete PROC
    jmp ??_V@YAXPEAX@Z
baselibmt_array_delete ENDP

PUBLIC baselibmt_array_delete_sized
baselibmt_array_delete_sized PROC
    jmp ??_V@YAXPEAX_K@Z
baselibmt_array_delete_sized ENDP

PUBLIC baselibmt_delete
baselibmt_delete PROC
    jmp ??3@YAXPEAX@Z
baselibmt_delete ENDP

PUBLIC baselibmt_delete_sized
baselibmt_delete_sized PROC
    jmp ??3@YAXPEAX_K@Z
baselibmt_delete_sized ENDP

PUBLIC baselibmt_allocate
baselibmt_allocate PROC
    jmp ??2@YAPEAX_K@Z
baselibmt_allocate ENDP

PUBLIC baselibmt_nms_rec_get_num_fields
baselibmt_nms_rec_get_num_fields PROC
    jmp ?GetNHeaders@btkMPHeaders@@QEBAIXZ
baselibmt_nms_rec_get_num_fields ENDP

PUBLIC baselibmt_nms_rec_is_associated
baselibmt_nms_rec_is_associated PROC
    jmp ?IsAssociated@btkNMSRecord@@QEBA_NXZ
baselibmt_nms_rec_is_associated ENDP

PUBLIC nmsRecGetFieldName
nmsRecGetFieldName PROC
    jmp ?GetFieldName@btkNMSRecord@@QEBAPEBDI@Z
nmsRecGetFieldName ENDP

PUBLIC nmsRecGetFieldValue
nmsRecGetFieldValue PROC
    jmp ?GetFieldValue@btkNMSRecord@@QEBAPEBDI@Z
nmsRecGetFieldValue ENDP

PUBLIC baselibmt_nms_serv_set_default_port
baselibmt_nms_serv_set_default_port PROC
    jmp ?UsePortN@btkNMSServerProxy@@QEAAXI@Z
baselibmt_nms_serv_set_default_port ENDP

PUBLIC baselibmt_get_current_process_id
baselibmt_get_current_process_id PROC
    jmp NEAR PTR baselibmt_get_current_process_id_thunk
baselibmt_get_current_process_id ENDP

baselibmt_pid_seg SEGMENT ALIGN(16) 'CODE'
EXTERN __imp_GetCurrentProcessId:QWORD
PUBLIC baselibmt_get_current_process_id_thunk
baselibmt_get_current_process_id_thunk PROC
    DB 48h
    jmp QWORD PTR [__imp_GetCurrentProcessId]
baselibmt_get_current_process_id_thunk ENDP
baselibmt_pid_seg ENDS

END
