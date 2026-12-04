OPTION CASEMAP:NONE

EXTERN __imp_GetCurrentProcessId:QWORD
EXTERN __imp__gmtime64:QWORD
EXTERN __imp__isnan:QWORD
EXTERN __imp_isprint:QWORD
EXTERN __imp_wcstod:QWORD

.code

PUBLIC dummy_action
dummy_action PROC
    DB 0C2h, 0, 0
dummy_action ENDP

PUBLIC pro_set_input_devices_allowed
pro_set_input_devices_allowed PROC
    DB 0C2h, 0, 0
pro_set_input_devices_allowed ENDP

PUBLIC register_memmory_trailfile_funcs
register_memmory_trailfile_funcs PROC
    DB 0C2h, 0, 0
register_memmory_trailfile_funcs ENDP

PUBLIC set_debug_memory_leak_tracer
set_debug_memory_leak_tracer PROC
    DB 0C2h, 0, 0
set_debug_memory_leak_tracer ENDP

PUBLIC vconf_register_groove_locations
vconf_register_groove_locations PROC
    DB 0C2h, 0, 0
vconf_register_groove_locations ENDP

PUBLIC xtop_conf_init
xtop_conf_init PROC
    DB 0C2h, 0, 0
xtop_conf_init ENDP

PUBLIC xtop_conf_init_late_after_wf
xtop_conf_init_late_after_wf PROC
    DB 0C2h, 0, 0
xtop_conf_init_late_after_wf ENDP

PUBLIC xtop_conf_init_late_before_wf
xtop_conf_init_late_before_wf PROC
    DB 0C2h, 0, 0
xtop_conf_init_late_before_wf ENDP

PUBLIC xtop_conf_start_conference
xtop_conf_start_conference PROC
    DB 0C2h, 0, 0
xtop_conf_start_conference ENDP

PUBLIC xtop_conf_stop_conference
xtop_conf_stop_conference PROC
    DB 0C2h, 0, 0
xtop_conf_stop_conference ENDP

PUBLIC ?rtl_trunc@pfaFileBuf@@EEAA_N_J@Z
?rtl_trunc@pfaFileBuf@@EEAA_N_J@Z PROC
    DB 32h, 0C0h, 0C3h
?rtl_trunc@pfaFileBuf@@EEAA_N_J@Z ENDP

PUBLIC getpid
getpid PROC
    DB 48h
    jmp QWORD PTR [__imp_GetCurrentProcessId]
getpid ENDP

PUBLIC pros_gmtime
pros_gmtime PROC
    DB 48h
    jmp QWORD PTR [__imp__gmtime64]
pros_gmtime ENDP

PUBLIC pro_is_nan
pro_is_nan PROC
    movsd xmm0, QWORD PTR [rcx]
    DB 48h
    jmp QWORD PTR [__imp__isnan]
pro_is_nan ENDP

PUBLIC pro_iswprint
pro_iswprint PROC
    cmp cx, 07Fh
    jbe pro_iswprint_ascii
    mov eax, 1
    ret
pro_iswprint_ascii:
    movsx ecx, cl
    DB 48h
    jmp QWORD PTR [__imp_isprint]
pro_iswprint ENDP

PUBLIC watof
watof PROC
    test rcx, rcx
    jne watof_parse
    xorps xmm0, xmm0
    ret
watof_parse:
    xor edx, edx
    DB 48h
    jmp QWORD PTR [__imp_wcstod]
watof ENDP

END
