; Jump-through-slot thunks of rtlcoremt.dll whose slot holds a constant (not an image pointer).
; MSVC emits pointer tail calls as mov/jmp reg, but the original encodes them as REX.W jmp [slot]
; (48 FF 25 disp32); db 48h reproduces that encoding, which no C or C++ source gives (D10/D20 native rule).

EXTERN mem_hook_B3B0:PROC
EXTERN mem_helper_24700:PROC
EXTERN mem_helper_69E0:PROC
EXTERN mem_helper_42B90:PROC
EXTERN mem_helper_1790:PROC
EXTERN mem_hook_counter:DWORD
EXTERN mem_hook_status:DWORD
EXTERN __imp_??1_Lockit@std@@QEAA@XZ:QWORD
EXTERN __imp_?_Xlength_error@std@@YAXPEBD@Z:QWORD
EXTERN __imp_?_Xout_of_range@std@@YAXPEBD@Z:QWORD
INCLUDELIB msvcprt.lib



.code
; Hooked allocator wrappers use the original call followed by an indirect tail jump (D10/D20).
PUBLIC mem_target_01BAB0
mem_target_01BAB0 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E470]
mem_target_01BAB0 ENDP

PUBLIC mem_target_01BAD0
mem_target_01BAD0 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E478]
mem_target_01BAD0 ENDP

PUBLIC mem_target_01BC90
mem_target_01BC90 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E4C0]
mem_target_01BC90 ENDP

PUBLIC mem_target_01BCB0
mem_target_01BCB0 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E4C8]
mem_target_01BCB0 ENDP

PUBLIC mem_target_01BD10
mem_target_01BD10 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E4E0]
mem_target_01BD10 ENDP

PUBLIC mem_target_01BD50
mem_target_01BD50 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E4F0]
mem_target_01BD50 ENDP

PUBLIC mem_target_01BD70
mem_target_01BD70 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E4F8]
mem_target_01BD70 ENDP

PUBLIC mem_target_01BD90
mem_target_01BD90 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E500]
mem_target_01BD90 ENDP

PUBLIC mem_target_01BE20
mem_target_01BE20 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E520]
mem_target_01BE20 ENDP

PUBLIC mem_target_01BE40
mem_target_01BE40 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E528]
mem_target_01BE40 ENDP

PUBLIC mem_target_01BE60
mem_target_01BE60 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E530]
mem_target_01BE60 ENDP

PUBLIC mem_target_01BE80
mem_target_01BE80 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05E538]
mem_target_01BE80 ENDP

PUBLIC mem_target_02A5C0
mem_target_02A5C0 PROC FRAME
    sub rsp, 28h
    .allocstack 28h
    .endprolog
    call mem_hook_B3B0
    add rsp, 28h
    DB 48h
    jmp QWORD PTR [mem_slot_05EA90]
mem_target_02A5C0 ENDP

; Hooked allocator forwarding wrappers preserve the original argument register.
; Memory initialization wrappers preserve their arguments before tail-jumping through the allocator slot.
PUBLIC mem_target_001B40
mem_target_001B40 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    lea rcx, mem_hook_counter
    call mem_helper_24700
    cmp eax, 1
    jne mem_target_001B40_ready
    mov DWORD PTR [mem_hook_status], 0A2h
    call mem_helper_69E0
    mov DWORD PTR [mem_hook_status], eax
mem_target_001B40_ready:
    lea rcx, mem_helper_1790
    call mem_helper_42B90
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_target_001B40 ENDP

PUBLIC mem_target_001B90
mem_target_001B90 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rdi, rcx
    mov rbx, rdx
    lea rcx, mem_hook_counter
    call mem_helper_24700
    cmp eax, 1
    jne mem_target_001B90_ready
    mov DWORD PTR [mem_hook_status], 0A2h
    call mem_helper_69E0
    mov DWORD PTR [mem_hook_status], eax
mem_target_001B90_ready:
    lea rcx, mem_helper_1790
    call mem_helper_42B90
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
mem_target_001B90 ENDP

PUBLIC mem_target_001BF0
mem_target_001BF0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    lea rcx, mem_hook_counter
    call mem_helper_24700
    cmp eax, 1
    jne mem_target_001BF0_ready
    mov DWORD PTR [mem_hook_status], 0A2h
    call mem_helper_69E0
    mov DWORD PTR [mem_hook_status], eax
mem_target_001BF0_ready:
    lea rcx, mem_helper_1790
    call mem_helper_42B90
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_target_001BF0 ENDP

PUBLIC mem_target_001C40
mem_target_001C40 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    lea rcx, mem_hook_counter
    call mem_helper_24700
    cmp eax, 1
    jne mem_target_001C40_ready
    mov DWORD PTR [mem_hook_status], 0A2h
    call mem_helper_69E0
    mov DWORD PTR [mem_hook_status], eax
mem_target_001C40_ready:
    lea rcx, mem_helper_1790
    call mem_helper_42B90
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05D008]
mem_target_001C40 ENDP

PUBLIC mem_target_001C90
mem_target_001C90 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rdi, rcx
    mov rbx, rdx
    lea rcx, mem_hook_counter
    call mem_helper_24700
    cmp eax, 1
    jne mem_target_001C90_ready
    mov DWORD PTR [mem_hook_status], 0A2h
    call mem_helper_69E0
    mov DWORD PTR [mem_hook_status], eax
mem_target_001C90_ready:
    lea rcx, mem_helper_1790
    call mem_helper_42B90
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05D010]
mem_target_001C90 ENDP

PUBLIC mem_target_001CF0
mem_target_001CF0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    lea rcx, mem_hook_counter
    call mem_helper_24700
    cmp eax, 1
    jne mem_target_001CF0_ready
    mov DWORD PTR [mem_hook_status], 0A2h
    call mem_helper_69E0
    mov DWORD PTR [mem_hook_status], eax
mem_target_001CF0_ready:
    lea rcx, mem_helper_1790
    call mem_helper_42B90
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
mem_target_001CF0 ENDP

PUBLIC mem_target_01AD70
mem_target_01AD70 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E250]
mem_target_01AD70 ENDP
PUBLIC mem_target_01AD90
mem_target_01AD90 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E258]
mem_target_01AD90 ENDP
PUBLIC mem_target_01ADB0
mem_target_01ADB0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E260]
mem_target_01ADB0 ENDP
PUBLIC mem_target_01AE90
mem_target_01AE90 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E280]
mem_target_01AE90 ENDP
PUBLIC mem_target_01AF10
mem_target_01AF10 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E298]
mem_target_01AF10 ENDP
PUBLIC mem_target_01AF30
mem_target_01AF30 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E2A0]
mem_target_01AF30 ENDP
PUBLIC mem_target_01AF50
mem_target_01AF50 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E2A8]
mem_target_01AF50 ENDP
PUBLIC mem_target_01B0E0
mem_target_01B0E0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E2E0]
mem_target_01B0E0 ENDP
PUBLIC mem_target_01B100
mem_target_01B100 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E2E8]
mem_target_01B100 ENDP
PUBLIC mem_target_01B150
mem_target_01B150 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E2F8]
mem_target_01B150 ENDP
PUBLIC mem_target_01B170
mem_target_01B170 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E300]
mem_target_01B170 ENDP
PUBLIC mem_target_01B190
mem_target_01B190 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E308]
mem_target_01B190 ENDP
PUBLIC mem_target_01B330
mem_target_01B330 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E340]
mem_target_01B330 ENDP
PUBLIC mem_target_01B3B0
mem_target_01B3B0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, ecx
    call mem_hook_B3B0
    mov ecx, ebx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E358]
mem_target_01B3B0 ENDP
PUBLIC mem_target_01B400
mem_target_01B400 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, ecx
    call mem_hook_B3B0
    mov ecx, ebx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E368]
mem_target_01B400 ENDP
PUBLIC mem_target_01B7C0
mem_target_01B7C0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E3D8]
mem_target_01B7C0 ENDP
PUBLIC mem_target_01B830
mem_target_01B830 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E3E8]
mem_target_01B830 ENDP
PUBLIC mem_target_01B850
mem_target_01B850 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E3F0]
mem_target_01B850 ENDP
PUBLIC mem_target_01B8F0
mem_target_01B8F0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E410]
mem_target_01B8F0 ENDP
PUBLIC mem_target_01B910
mem_target_01B910 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E418]
mem_target_01B910 ENDP
PUBLIC mem_target_01B930
mem_target_01B930 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E420]
mem_target_01B930 ENDP
PUBLIC mem_target_01B980
mem_target_01B980 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E430]
mem_target_01B980 ENDP
PUBLIC mem_target_01B9D0
mem_target_01B9D0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E440]
mem_target_01B9D0 ENDP
PUBLIC mem_target_01BA50
mem_target_01BA50 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E458]
mem_target_01BA50 ENDP
PUBLIC mem_target_01BA70
mem_target_01BA70 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E460]
mem_target_01BA70 ENDP
PUBLIC mem_target_01BA90
mem_target_01BA90 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E468]
mem_target_01BA90 ENDP
PUBLIC mem_target_01BC70
mem_target_01BC70 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E4B8]
mem_target_01BC70 ENDP
PUBLIC mem_target_01BD30
mem_target_01BD30 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, ecx
    call mem_hook_B3B0
    mov ecx, ebx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E4E8]
mem_target_01BD30 ENDP
PUBLIC mem_target_01BDB0
mem_target_01BDB0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E508]
mem_target_01BDB0 ENDP
PUBLIC mem_target_01BE00
mem_target_01BE00 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E518]
mem_target_01BE00 ENDP
PUBLIC mem_target_0290D0
mem_target_0290D0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EAC8]
mem_target_0290D0 ENDP
PUBLIC mem_target_0291F0
mem_target_0291F0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EB30]
mem_target_0291F0 ENDP
PUBLIC mem_target_029210
mem_target_029210 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EAF8]
mem_target_029210 ENDP
PUBLIC mem_target_029300
mem_target_029300 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E6E0]
mem_target_029300 ENDP
PUBLIC mem_target_0296A0
mem_target_0296A0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA40]
mem_target_0296A0 ENDP
PUBLIC mem_target_029710
mem_target_029710 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA48]
mem_target_029710 ENDP
PUBLIC mem_target_029730
mem_target_029730 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EB10]
mem_target_029730 ENDP
PUBLIC mem_target_029750
mem_target_029750 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EB18]
mem_target_029750 ENDP
PUBLIC mem_target_029830
mem_target_029830 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E990]
mem_target_029830 ENDP
PUBLIC mem_target_029850
mem_target_029850 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA00]
mem_target_029850 ENDP
PUBLIC mem_target_029870
mem_target_029870 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA08]
mem_target_029870 ENDP
PUBLIC mem_target_0299D0
mem_target_0299D0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA20]
mem_target_0299D0 ENDP
PUBLIC mem_target_0299F0
mem_target_0299F0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA28]
mem_target_0299F0 ENDP
PUBLIC mem_target_029CC0
mem_target_029CC0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E8B8]
mem_target_029CC0 ENDP
PUBLIC mem_target_029D10
mem_target_029D10 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E8C8]
mem_target_029D10 ENDP
PUBLIC mem_target_029DF0
mem_target_029DF0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E8F0]
mem_target_029DF0 ENDP
PUBLIC mem_target_02A010
mem_target_02A010 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA38]
mem_target_02A010 ENDP
PUBLIC mem_target_02A450
mem_target_02A450 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA80]
mem_target_02A450 ENDP
PUBLIC mem_target_02A5E0
mem_target_02A5E0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05EA88]
mem_target_02A5E0 ENDP
PUBLIC mem_target_02A750
mem_target_02A750 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E900]
mem_target_02A750 ENDP
PUBLIC mem_target_02A770
mem_target_02A770 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E8F8]
mem_target_02A770 ENDP
PUBLIC mem_target_02A790
mem_target_02A790 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E928]
mem_target_02A790 ENDP
PUBLIC mem_target_02A7E0
mem_target_02A7E0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rcx
    call mem_hook_B3B0
    mov rcx, rbx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E938]
mem_target_02A7E0 ENDP
PUBLIC mem_target_02A910
mem_target_02A910 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, ecx
    call mem_hook_B3B0
    mov ecx, ebx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E780]
mem_target_02A910 ENDP
PUBLIC mem_target_02A930
mem_target_02A930 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E788]
mem_target_02A930 ENDP
PUBLIC mem_target_02AC20
mem_target_02AC20 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E798]
mem_target_02AC20 ENDP
PUBLIC mem_target_02AC40
mem_target_02AC40 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7E0]
mem_target_02AC40 ENDP
PUBLIC mem_target_02AC60
mem_target_02AC60 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7C0]
mem_target_02AC60 ENDP
PUBLIC mem_target_02AC80
mem_target_02AC80 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7B0]
mem_target_02AC80 ENDP
PUBLIC mem_target_02ACA0
mem_target_02ACA0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7E8]
mem_target_02ACA0 ENDP
PUBLIC mem_target_02ACC0
mem_target_02ACC0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7D8]
mem_target_02ACC0 ENDP
PUBLIC mem_target_02ACE0
mem_target_02ACE0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7D0]
mem_target_02ACE0 ENDP
PUBLIC mem_target_02AD00
mem_target_02AD00 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E790]
mem_target_02AD00 ENDP
PUBLIC mem_target_02AD20
mem_target_02AD20 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7C8]
mem_target_02AD20 ENDP
PUBLIC mem_target_02AD40
mem_target_02AD40 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7B8]
mem_target_02AD40 ENDP
PUBLIC mem_target_02AD60
mem_target_02AD60 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7A8]
mem_target_02AD60 ENDP
PUBLIC mem_target_02AD80
mem_target_02AD80 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7A0]
mem_target_02AD80 ENDP
PUBLIC mem_target_02ADA0
mem_target_02ADA0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7F8]
mem_target_02ADA0 ENDP
PUBLIC mem_target_02ADC0
mem_target_02ADC0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E7F0]
mem_target_02ADC0 ENDP
PUBLIC mem_target_02ADE0
mem_target_02ADE0 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E808]
mem_target_02ADE0 ENDP
PUBLIC mem_target_02AE00
mem_target_02AE00 PROC FRAME
    DB 40h
    push rbx
    .pushreg rbx
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, cx
    call mem_hook_B3B0
    movzx ecx, bx
    add rsp, 20h
    pop rbx
    DB 48h
    jmp QWORD PTR [mem_slot_05E800]
mem_target_02AE00 ENDP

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

; Memory hook exports retain the original 48 FF 25 jump-through-slot encoding.
PUBLIC btk_wfopen
btk_wfopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6E8]
btk_wfopen ENDP

PUBLIC btk_wfreopen
btk_wfreopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6F8]
btk_wfreopen ENDP

PUBLIC btk_wfsopen
btk_wfsopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6F0]
btk_wfsopen ENDP

PUBLIC btk_wpopen
btk_wpopen PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E708]
btk_wpopen ENDP

PUBLIC checkmem_chain
checkmem_chain PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E470]
checkmem_chain ENDP

PUBLIC dbg_print_memory_usage
dbg_print_memory_usage PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4C8]
dbg_print_memory_usage ENDP

PUBLIC debug_xar_invalid
debug_xar_invalid PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E340]
debug_xar_invalid ENDP

PUBLIC default_memmgr
default_memmgr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E538]
default_memmgr ENDP

PUBLIC empty_pool
empty_pool PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E258]
empty_pool ENDP

PUBLIC empty_pool_mopt
empty_pool_mopt PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E298]
empty_pool_mopt ENDP

PUBLIC empty_zone
empty_zone PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3F0]
empty_zone ENDP

PUBLIC free_pool
free_pool PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E260]
free_pool ENDP

PUBLIC free_pool_mopt
free_pool_mopt PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2A0]
free_pool_mopt ENDP

PUBLIC free_zone
free_zone PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3E8]
free_zone ENDP

PUBLIC get_in_debug_memory_loop
get_in_debug_memory_loop PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4E0]
get_in_debug_memory_loop ENDP

PUBLIC get_memory_usage
get_memory_usage PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4A8]
get_memory_usage ENDP

PUBLIC get_memory_usage_low
get_memory_usage_low PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4B0]
get_memory_usage_low ENDP

PUBLIC get_out_of_memory_status
get_out_of_memory_status PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E478]
get_out_of_memory_status ENDP

PUBLIC getmem
getmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E420]
getmem ENDP

PUBLIC getmem_LOC
getmem_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E540]
getmem_LOC ENDP

PUBLIC getmem_align16_LOC
getmem_align16_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E548]
getmem_align16_LOC ENDP

PUBLIC getmem_area_find_memmgr
getmem_area_find_memmgr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E468]
getmem_area_find_memmgr ENDP

PUBLIC getmem_area_size
getmem_area_size PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E460]
getmem_area_size ENDP

PUBLIC getmem_null
getmem_null PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E430]
getmem_null ENDP

PUBLIC getmem_null_LOC
getmem_null_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E570]
getmem_null_LOC ENDP

PUBLIC getmem_null_align16
getmem_null_align16 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E440]
getmem_null_align16 ENDP

PUBLIC getmem_null_align16_LOC
getmem_null_align16_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E550]
getmem_null_align16_LOC ENDP

PUBLIC har_access
har_access PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E590]
har_access ENDP

PUBLIC har_append
har_append PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E598]
har_append ENDP

PUBLIC har_remove
har_remove PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E5A0]
har_remove ENDP

PUBLIC har_shrink
har_shrink PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E5A8]
har_shrink ENDP

PUBLIC init_memory
init_memory PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4C0]
init_memory ENDP

PUBLIC init_memory_management
init_memory_management PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4B8]
init_memory_management ENDP

PUBLIC memmgr_alloc_pool
memmgr_alloc_pool PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E240]
memmgr_alloc_pool ENDP

PUBLIC memmgr_alloc_pool_mopt
memmgr_alloc_pool_mopt PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E278]
memmgr_alloc_pool_mopt ENDP

PUBLIC memmgr_allow_auto_clumps
memmgr_allow_auto_clumps PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E510]
memmgr_allow_auto_clumps ENDP

PUBLIC memmgr_debug_info
memmgr_debug_info PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E488]
memmgr_debug_info ENDP

PUBLIC memmgr_for_current_thread
memmgr_for_current_thread PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4F8]
memmgr_for_current_thread ENDP

PUBLIC memmgr_getmem
memmgr_getmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E428]
memmgr_getmem ENDP

PUBLIC memmgr_getmem_LOC
memmgr_getmem_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E558]
memmgr_getmem_LOC ENDP

PUBLIC memmgr_getmem_noclump_LOC
memmgr_getmem_noclump_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E568]
memmgr_getmem_noclump_LOC ENDP

PUBLIC memmgr_getmem_null
memmgr_getmem_null PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E438]
memmgr_getmem_null ENDP

PUBLIC memmgr_getmem_null_LOC
memmgr_getmem_null_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E560]
memmgr_getmem_null_LOC ENDP

PUBLIC memmgr_rlsq_handler
memmgr_rlsq_handler PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E528]
memmgr_rlsq_handler ENDP

PUBLIC memmgr_style
memmgr_style PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4F0]
memmgr_style ENDP

PUBLIC memmgr_uses_mutex
memmgr_uses_mutex PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E518]
memmgr_uses_mutex ENDP

PUBLIC memmgr_visit_all
memmgr_visit_all PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E480]
memmgr_visit_all ENDP

PUBLIC memmgr_xar_alloc
memmgr_xar_alloc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2B8]
memmgr_xar_alloc ENDP

PUBLIC memmgr_xar_alloc_LOC
memmgr_xar_alloc_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E378]
memmgr_xar_alloc_LOC ENDP

PUBLIC memmgr_xar_alloc_empty
memmgr_xar_alloc_empty PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2C8]
memmgr_xar_alloc_empty ENDP

PUBLIC memmgr_xar_alloc_empty_LOC
memmgr_xar_alloc_empty_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E388]
memmgr_xar_alloc_empty_LOC ENDP

PUBLIC memmgr_xar_growth_begin
memmgr_xar_growth_begin PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E350]
memmgr_xar_growth_begin ENDP

PUBLIC pool_getmem_LOC
pool_getmem_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E578]
pool_getmem_LOC ENDP

PUBLIC pool_mopt_getmem
pool_mopt_getmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E280]
pool_mopt_getmem ENDP

PUBLIC pool_mopt_relmem
pool_mopt_relmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E290]
pool_mopt_relmem ENDP

PUBLIC pool_mopt_rlsmem
pool_mopt_rlsmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E288]
pool_mopt_rlsmem ENDP

PUBLIC pool_rlsmem
pool_rlsmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E250]
pool_rlsmem ENDP

PUBLIC pool_set_readonly
pool_set_readonly PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E268]
pool_set_readonly ENDP

PUBLIC register_clump_size
register_clump_size PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2A8]
register_clump_size ENDP

PUBLIC relocmem
relocmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E450]
relocmem ENDP

PUBLIC relocmem_LOC
relocmem_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E580]
relocmem_LOC ENDP

PUBLIC report_memory_leaks
report_memory_leaks PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E4E8]
report_memory_leaks ENDP

PUBLIC rls_memmgr_for_cur_thread
rls_memmgr_for_cur_thread PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E520]
rls_memmgr_for_cur_thread ENDP

PUBLIC rlsmem
rlsmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E458]
rlsmem ENDP

PUBLIC rtl_iswrtol
rtl_iswrtol PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E7F8]
rtl_iswrtol ENDP

PUBLIC rtl_mbstowcs
rtl_mbstowcs PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E890]
rtl_mbstowcs ENDP

PUBLIC rtl_wcstombs
rtl_wcstombs PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E898]
rtl_wcstombs ENDP

PUBLIC set_peak_memusage_callback
set_peak_memusage_callback PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E508]
set_peak_memusage_callback ENDP

PUBLIC shared_memmgr
shared_memmgr PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E530]
shared_memmgr ENDP

PUBLIC static_memory_getmem
static_memory_getmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E448]
static_memory_getmem ENDP

PUBLIC update_peak_memusage
update_peak_memusage PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E500]
update_peak_memusage ENDP

PUBLIC win32CopyFileA
win32CopyFileA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EA98]
win32CopyFileA ENDP

PUBLIC win32CopyFileExA
win32CopyFileExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAA0]
win32CopyFileExA ENDP

PUBLIC win32CreateDirectoryA
win32CreateDirectoryA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAA8]
win32CreateDirectoryA ENDP

PUBLIC win32CreateDirectoryExA
win32CreateDirectoryExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAB0]
win32CreateDirectoryExA ENDP

PUBLIC win32CreateFileA
win32CreateFileA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAB8]
win32CreateFileA ENDP

PUBLIC win32CreateProcessA
win32CreateProcessA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAC0]
win32CreateProcessA ENDP

PUBLIC win32DeleteFileA
win32DeleteFileA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAC8]
win32DeleteFileA ENDP

PUBLIC win32ExpandEnvironmentStringsA
win32ExpandEnvironmentStringsA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAD0]
win32ExpandEnvironmentStringsA ENDP

PUBLIC win32FindFirstFileA
win32FindFirstFileA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAD8]
win32FindFirstFileA ENDP

PUBLIC win32FindNextFileA
win32FindNextFileA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAE0]
win32FindNextFileA ENDP

PUBLIC win32GetComputerNameA
win32GetComputerNameA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAE8]
win32GetComputerNameA ENDP

PUBLIC win32GetCurrentDirectoryA
win32GetCurrentDirectoryA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAF0]
win32GetCurrentDirectoryA ENDP

PUBLIC win32GetDriveTypeA
win32GetDriveTypeA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB30]
win32GetDriveTypeA ENDP

PUBLIC win32GetFileAttributesA
win32GetFileAttributesA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EAF8]
win32GetFileAttributesA ENDP

PUBLIC win32GetFullPathNameA
win32GetFullPathNameA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6C8]
win32GetFullPathNameA ENDP

PUBLIC win32GetTempFileNameA
win32GetTempFileNameA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6D0]
win32GetTempFileNameA ENDP

PUBLIC win32GetUserNameA
win32GetUserNameA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6D8]
win32GetUserNameA ENDP

PUBLIC win32LoadLibraryA
win32LoadLibraryA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6E0]
win32LoadLibraryA ENDP

PUBLIC win32MoveFileA
win32MoveFileA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB00]
win32MoveFileA ENDP

PUBLIC win32MoveFileExA
win32MoveFileExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB08]
win32MoveFileExA ENDP

PUBLIC win32RegConnectRegistryA
win32RegConnectRegistryA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB38]
win32RegConnectRegistryA ENDP

PUBLIC win32RegCreateKeyExA
win32RegCreateKeyExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB40]
win32RegCreateKeyExA ENDP

PUBLIC win32RegDeleteKeyA
win32RegDeleteKeyA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB48]
win32RegDeleteKeyA ENDP

PUBLIC win32RegDeleteKeyExA
win32RegDeleteKeyExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB50]
win32RegDeleteKeyExA ENDP

PUBLIC win32RegDeleteValueA
win32RegDeleteValueA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB58]
win32RegDeleteValueA ENDP

PUBLIC win32RegEnumKeyExA
win32RegEnumKeyExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E690]
win32RegEnumKeyExA ENDP

PUBLIC win32RegEnumValueA
win32RegEnumValueA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E698]
win32RegEnumValueA ENDP

PUBLIC win32RegOpenKeyA
win32RegOpenKeyA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6A0]
win32RegOpenKeyA ENDP

PUBLIC win32RegOpenKeyExA
win32RegOpenKeyExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6A8]
win32RegOpenKeyExA ENDP

; Memory hook exports retain the original 48 FF 25 jump-through-slot encoding.
PUBLIC mem_thunk_0062
mem_thunk_0062 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0062 ENDP

PUBLIC mem_thunk_0064
mem_thunk_0064 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D008]
mem_thunk_0064 ENDP

PUBLIC mem_thunk_0067
mem_thunk_0067 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0067 ENDP

PUBLIC mem_thunk_0068
mem_thunk_0068 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0068 ENDP

PUBLIC mem_thunk_0071
mem_thunk_0071 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0071 ENDP

PUBLIC mem_thunk_0073
mem_thunk_0073 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0073 ENDP

PUBLIC mem_thunk_0075
mem_thunk_0075 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0075 ENDP

PUBLIC mem_thunk_0077
mem_thunk_0077 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0077 ENDP

PUBLIC mem_thunk_0080
mem_thunk_0080 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0080 ENDP

PUBLIC mem_thunk_0081
mem_thunk_0081 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0081 ENDP

PUBLIC mem_thunk_0082
mem_thunk_0082 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
mem_thunk_0082 ENDP

PUBLIC mem_thunk_0083
mem_thunk_0083 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
mem_thunk_0083 ENDP

PUBLIC mem_thunk_0084
mem_thunk_0084 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
mem_thunk_0084 ENDP

PUBLIC mem_thunk_0088
mem_thunk_0088 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0088 ENDP

PUBLIC mem_thunk_0089
mem_thunk_0089 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0089 ENDP

PUBLIC mem_thunk_0092
mem_thunk_0092 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0092 ENDP

PUBLIC mem_thunk_0093
mem_thunk_0093 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0093 ENDP

PUBLIC mem_thunk_0095
mem_thunk_0095 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0095 ENDP

PUBLIC mem_thunk_0096
mem_thunk_0096 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0096 ENDP

PUBLIC mem_thunk_0098
mem_thunk_0098 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0098 ENDP

PUBLIC mem_thunk_0099
mem_thunk_0099 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0099 ENDP

PUBLIC mem_thunk_0101
mem_thunk_0101 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0101 ENDP

PUBLIC mem_thunk_0102
mem_thunk_0102 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0102 ENDP

PUBLIC mem_thunk_0146
mem_thunk_0146 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0146 ENDP

PUBLIC mem_thunk_0147
mem_thunk_0147 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D008]
mem_thunk_0147 ENDP

PUBLIC mem_thunk_0149
mem_thunk_0149 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0149 ENDP

PUBLIC mem_thunk_0150
mem_thunk_0150 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0150 ENDP

PUBLIC mem_thunk_0151
mem_thunk_0151 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0151 ENDP

PUBLIC mem_thunk_0152
mem_thunk_0152 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0152 ENDP

PUBLIC mem_thunk_0153
mem_thunk_0153 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0153 ENDP

PUBLIC mem_thunk_0154
mem_thunk_0154 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0154 ENDP

PUBLIC mem_thunk_0155
mem_thunk_0155 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0155 ENDP

PUBLIC mem_thunk_0156
mem_thunk_0156 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
mem_thunk_0156 ENDP

PUBLIC mem_thunk_0157
mem_thunk_0157 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
mem_thunk_0157 ENDP

PUBLIC mem_thunk_0158
mem_thunk_0158 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
mem_thunk_0158 ENDP

PUBLIC mem_thunk_0159
mem_thunk_0159 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0159 ENDP

PUBLIC mem_thunk_0160
mem_thunk_0160 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0160 ENDP

PUBLIC mem_thunk_0161
mem_thunk_0161 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0161 ENDP

PUBLIC mem_thunk_0162
mem_thunk_0162 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0162 ENDP

PUBLIC mem_thunk_0163
mem_thunk_0163 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0163 ENDP

PUBLIC mem_thunk_0164
mem_thunk_0164 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0164 ENDP

PUBLIC mem_thunk_0165
mem_thunk_0165 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0165 ENDP

PUBLIC mem_thunk_0166
mem_thunk_0166 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0166 ENDP

PUBLIC mem_thunk_0167
mem_thunk_0167 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0167 ENDP

PUBLIC mem_thunk_0168
mem_thunk_0168 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0168 ENDP

PUBLIC mem_thunk_0169
mem_thunk_0169 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0169 ENDP

PUBLIC mem_thunk_0170
mem_thunk_0170 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0170 ENDP

PUBLIC mem_thunk_0171
mem_thunk_0171 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0171 ENDP

PUBLIC mem_thunk_0172
mem_thunk_0172 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0172 ENDP

PUBLIC mem_thunk_0173
mem_thunk_0173 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0173 ENDP

PUBLIC mem_thunk_0174
mem_thunk_0174 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
mem_thunk_0174 ENDP

PUBLIC mem_thunk_0210
mem_thunk_0210 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0210 ENDP

PUBLIC mem_thunk_0212
mem_thunk_0212 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0212 ENDP

PUBLIC mem_thunk_0213
mem_thunk_0213 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0213 ENDP

PUBLIC mem_thunk_0215
mem_thunk_0215 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0215 ENDP

PUBLIC mem_thunk_0216
mem_thunk_0216 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0216 ENDP

PUBLIC mem_thunk_0217
mem_thunk_0217 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
mem_thunk_0217 ENDP

PUBLIC mem_thunk_0267
mem_thunk_0267 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
mem_thunk_0267 ENDP

PUBLIC mem_thunk_0268
mem_thunk_0268 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
mem_thunk_0268 ENDP

PUBLIC mem_thunk_0269
mem_thunk_0269 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
mem_thunk_0269 ENDP

PUBLIC mem_thunk_0270
mem_thunk_0270 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
mem_thunk_0270 ENDP

PUBLIC mem_thunk_0271
mem_thunk_0271 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
mem_thunk_0271 ENDP

PUBLIC mem_thunk_0272
mem_thunk_0272 PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
mem_thunk_0272 ENDP

PUBLIC btkAlloc
btkAlloc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D008]
btkAlloc ENDP

PUBLIC btkFree
btkFree PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D018]
btkFree ENDP

PUBLIC btkReAlloc
btkReAlloc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D010]
btkReAlloc ENDP

PUBLIC btkSysAlloc
btkSysAlloc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D020]
btkSysAlloc ENDP

PUBLIC btkSysFree
btkSysFree PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D030]
btkSysFree ENDP

PUBLIC btkSysReAlloc
btkSysReAlloc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05D028]
btkSysReAlloc ENDP

PUBLIC win32RegQueryValueExA
win32RegQueryValueExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6B8]
win32RegQueryValueExA ENDP

PUBLIC win32RegSetValueExA
win32RegSetValueExA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E6C0]
win32RegSetValueExA ENDP

PUBLIC win32RemoveDirectoryA
win32RemoveDirectoryA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB10]
win32RemoveDirectoryA ENDP

PUBLIC win32SetCurrentDirectoryA
win32SetCurrentDirectoryA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB18]
win32SetCurrentDirectoryA ENDP

PUBLIC win32SetFileAttributesA
win32SetFileAttributesA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB20]
win32SetFileAttributesA ENDP

PUBLIC xar_alloc
xar_alloc PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2B0]
xar_alloc ENDP

PUBLIC xar_alloc_LOC
xar_alloc_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E370]
xar_alloc_LOC ENDP

PUBLIC xar_alloc_empty
xar_alloc_empty PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2C0]
xar_alloc_empty ENDP

PUBLIC xar_alloc_empty_LOC
xar_alloc_empty_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E380]
xar_alloc_empty_LOC ENDP

PUBLIC xar_append
xar_append PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2D0]
xar_append ENDP

PUBLIC xar_append_LOC
xar_append_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E390]
xar_append_LOC ENDP

PUBLIC xar_count
xar_count PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2F8]
xar_count ENDP

PUBLIC xar_count_if_valid
xar_count_if_valid PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E300]
xar_count_if_valid ENDP

PUBLIC xar_cpy
xar_cpy PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E348]
xar_cpy ENDP

PUBLIC xar_cpy_LOC
xar_cpy_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3B0]
xar_cpy_LOC ENDP

PUBLIC xar_extend
xar_extend PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2D8]
xar_extend ENDP

PUBLIC xar_extend_LOC
xar_extend_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E398]
xar_extend_LOC ENDP

PUBLIC xar_free
xar_free PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2E0]
xar_free ENDP

PUBLIC xar_growth_begin
xar_growth_begin PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E358]
xar_growth_begin ENDP

PUBLIC xar_growth_end
xar_growth_end PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E360]
xar_growth_end ENDP

PUBLIC xar_growth_end_LOC
xar_growth_end_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3C8]
xar_growth_end_LOC ENDP

PUBLIC xar_insert
xar_insert PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E328]
xar_insert ENDP

PUBLIC xar_insert_LOC
xar_insert_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3A8]
xar_insert_LOC ENDP

PUBLIC xar_last
xar_last PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2E8]
xar_last ENDP

PUBLIC xar_max_count_get
xar_max_count_get PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E368]
xar_max_count_get ENDP

PUBLIC xar_params
xar_params PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E320]
xar_params ENDP

PUBLIC xar_remove
xar_remove PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E330]
xar_remove ENDP

PUBLIC xar_replicate
xar_replicate PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E338]
xar_replicate ENDP

PUBLIC xar_replicate_LOC
xar_replicate_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3B8]
xar_replicate_LOC ENDP

PUBLIC xar_reserved_size
xar_reserved_size PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E308]
xar_reserved_size ENDP

PUBLIC xar_resize
xar_resize PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E310]
xar_resize ENDP

PUBLIC xar_resize_LOC
xar_resize_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3A0]
xar_resize_LOC ENDP

PUBLIC xar_resize_w_check
xar_resize_w_check PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E318]
xar_resize_w_check ENDP

PUBLIC xar_resize_w_check_LOC
xar_resize_w_check_LOC PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3C0]
xar_resize_w_check_LOC ENDP

PUBLIC xar_shrink
xar_shrink PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E2F0]
xar_shrink ENDP

PUBLIC zone_get_owner
zone_get_owner PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E410]
zone_get_owner ENDP

PUBLIC zone_get_size
zone_get_size PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3D8]
zone_get_size ENDP

PUBLIC zone_getmem
zone_getmem PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E3F8]
zone_getmem ENDP

PUBLIC zone_rollback
zone_rollback PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E400]
zone_rollback ENDP

PUBLIC zone_update_thread
zone_update_thread PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05E418]
zone_update_thread ENDP


; Reproduced internal allocator forwarding bodies preserve arguments across the shared hook.
PUBLIC mem_target_01ACC0
mem_target_01ACC0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E238]
mem_target_01ACC0 ENDP

PUBLIC mem_target_01AE00
mem_target_01AE00 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E270]
mem_target_01AE00 ENDP

PUBLIC mem_target_01B780
mem_target_01B780 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3D0]
mem_target_01B780 ENDP

PUBLIC mem_target_01BBA0
mem_target_01BBA0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov edi, ecx
    call mem_hook_B3B0
    mov edx, ebx
    mov ecx, edi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E4A0]
mem_target_01BBA0 ENDP

PUBLIC mem_target_01C090
mem_target_01C090 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E588]
mem_target_01C090 ENDP

PUBLIC mem_target_029770
mem_target_029770 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9F8]
mem_target_029770 ENDP

PUBLIC mem_target_0297D0
mem_target_0297D0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9F0]
mem_target_0297D0 ENDP

PUBLIC mem_target_029800
mem_target_029800 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB28]
mem_target_029800 ENDP

; Preserve the original run of four indirect tail jumps in this export extent.
PUBLIC win32SetVolumeLabelA
win32SetVolumeLabelA PROC
    DB 48h
    jmp QWORD PTR [mem_slot_05EB28]
    jmp QWORD PTR [__imp_??1_Lockit@std@@QEAA@XZ]
    jmp QWORD PTR [__imp_?_Xlength_error@std@@YAXPEBD@Z]
    jmp QWORD PTR [__imp_?_Xout_of_range@std@@YAXPEBD@Z]
win32SetVolumeLabelA ENDP

PUBLIC mem_target_029890
mem_target_029890 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA10]
mem_target_029890 ENDP

PUBLIC mem_target_0298C0
mem_target_0298C0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov esi, ecx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov ecx, esi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E980]
mem_target_0298C0 ENDP

PUBLIC mem_target_029900
mem_target_029900 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9E8]
mem_target_029900 ENDP

PUBLIC mem_target_029A10
mem_target_029A10 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA30]
mem_target_029A10 ENDP

PUBLIC mem_target_029A40
mem_target_029A40 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E998]
mem_target_029A40 ENDP

PUBLIC mem_target_029A70
mem_target_029A70 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9A0]
mem_target_029A70 ENDP

PUBLIC mem_target_029AA0
mem_target_029AA0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9A8]
mem_target_029AA0 ENDP

PUBLIC mem_target_029AD0
mem_target_029AD0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9B0]
mem_target_029AD0 ENDP

PUBLIC mem_target_029B00
mem_target_029B00 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9B8]
mem_target_029B00 ENDP

PUBLIC mem_target_029B30
mem_target_029B30 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9C0]
mem_target_029B30 ENDP

PUBLIC mem_target_029B60
mem_target_029B60 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA50]
mem_target_029B60 ENDP

PUBLIC mem_target_029B90
mem_target_029B90 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9C8]
mem_target_029B90 ENDP

PUBLIC mem_target_029BC0
mem_target_029BC0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9D0]
mem_target_029BC0 ENDP

PUBLIC mem_target_029BF0
mem_target_029BF0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9D8]
mem_target_029BF0 ENDP

PUBLIC mem_target_029C20
mem_target_029C20 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E9E0]
mem_target_029C20 ENDP

PUBLIC mem_target_029C50
mem_target_029C50 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E838]
mem_target_029C50 ENDP

PUBLIC mem_target_029C80
mem_target_029C80 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E840]
mem_target_029C80 ENDP

PUBLIC mem_target_029CE0
mem_target_029CE0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8C0]
mem_target_029CE0 ENDP

PUBLIC mem_target_029D30
mem_target_029D30 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8D0]
mem_target_029D30 ENDP

PUBLIC mem_target_029D60
mem_target_029D60 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8D8]
mem_target_029D60 ENDP

PUBLIC mem_target_029D90
mem_target_029D90 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8E0]
mem_target_029D90 ENDP

PUBLIC mem_target_029DC0
mem_target_029DC0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8E8]
mem_target_029DC0 ENDP

PUBLIC mem_target_029E10
mem_target_029E10 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E940]
mem_target_029E10 ENDP

PUBLIC mem_target_029E40
mem_target_029E40 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E950]
mem_target_029E40 ENDP

PUBLIC mem_target_029E80
mem_target_029E80 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E948]
mem_target_029E80 ENDP

PUBLIC mem_target_029EB0
mem_target_029EB0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E970]
mem_target_029EB0 ENDP

PUBLIC mem_target_029EF0
mem_target_029EF0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov esi, ecx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov ecx, esi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E958]
mem_target_029EF0 ENDP

PUBLIC mem_target_029F30
mem_target_029F30 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov ebp, ecx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov ecx, ebp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E968]
mem_target_029F30 ENDP

PUBLIC mem_target_029F80
mem_target_029F80 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov esi, ecx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov ecx, esi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E960]
mem_target_029F80 ENDP

PUBLIC mem_target_029FC0
mem_target_029FC0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov ebp, ecx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov ecx, ebp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E978]
mem_target_029FC0 ENDP

PUBLIC mem_target_02A380
mem_target_02A380 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA58]
mem_target_02A380 ENDP

PUBLIC mem_target_02A3B0
mem_target_02A3B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA68]
mem_target_02A3B0 ENDP

PUBLIC mem_target_02A3F0
mem_target_02A3F0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov edi, ecx
    call mem_hook_B3B0
    mov rdx, rbx
    mov ecx, edi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA70]
mem_target_02A3F0 ENDP

PUBLIC mem_target_02A420
mem_target_02A420 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA78]
mem_target_02A420 ENDP

PUBLIC mem_target_02A4A0
mem_target_02A4A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA60]
mem_target_02A4A0 ENDP

PUBLIC mem_target_02A560
mem_target_02A560 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov edi, ecx
    call mem_hook_B3B0
    mov rdx, rbx
    mov ecx, edi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E700]
mem_target_02A560 ENDP

PUBLIC mem_target_02A600
mem_target_02A600 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8B0]
mem_target_02A600 ENDP

PUBLIC mem_target_02A630
mem_target_02A630 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E908]
mem_target_02A630 ENDP

PUBLIC mem_target_02A670
mem_target_02A670 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E910]
mem_target_02A670 ENDP

PUBLIC mem_target_02A6A0
mem_target_02A6A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E918]
mem_target_02A6A0 ENDP

PUBLIC mem_target_02A6E0
mem_target_02A6E0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8A0]
mem_target_02A6E0 ENDP

PUBLIC mem_target_02A710
mem_target_02A710 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E8A8]
mem_target_02A710 ENDP

PUBLIC mem_target_02A7B0
mem_target_02A7B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E930]
mem_target_02A7B0 ENDP

PUBLIC mem_target_02A800
mem_target_02A800 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E920]
mem_target_02A800 ENDP

PUBLIC mem_target_02A850
mem_target_02A850 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E848]
mem_target_02A850 ENDP

PUBLIC mem_target_02A890
mem_target_02A890 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, dx
    mov rdi, rcx
    call mem_hook_B3B0
    movzx edx, bx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E860]
mem_target_02A890 ENDP

PUBLIC mem_target_02A8C0
mem_target_02A8C0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E850]
mem_target_02A8C0 ENDP

PUBLIC mem_target_02A950
mem_target_02A950 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E858]
mem_target_02A950 ENDP

PUBLIC mem_target_02A9A0
mem_target_02A9A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    movzx edi, dx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    movzx edx, di
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E868]
mem_target_02A9A0 ENDP

PUBLIC mem_target_02AA60
mem_target_02AA60 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E880]
mem_target_02AA60 ENDP

PUBLIC mem_target_02AAB0
mem_target_02AAB0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E870]
mem_target_02AAB0 ENDP

PUBLIC mem_target_02AB00
mem_target_02AB00 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E878]
mem_target_02AB00 ENDP

PUBLIC mem_target_02AB40
mem_target_02AB40 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E888]
mem_target_02AB40 ENDP

PUBLIC mem_target_02AB80
mem_target_02AB80 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E830]
mem_target_02AB80 ENDP

PUBLIC mem_target_02ABB0
mem_target_02ABB0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E820]
mem_target_02ABB0 ENDP

PUBLIC mem_target_02ABE0
mem_target_02ABE0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E828]
mem_target_02ABE0 ENDP

PUBLIC mem_target_02AE20
mem_target_02AE20 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, dx
    movzx edi, cx
    call mem_hook_B3B0
    movzx edx, bx
    movzx ecx, di
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E810]
mem_target_02AE20 ENDP

PUBLIC mem_target_02AE50
mem_target_02AE50 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    movzx ebx, dx
    movzx edi, cx
    call mem_hook_B3B0
    movzx edx, bx
    movzx ecx, di
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E818]
mem_target_02AE50 ENDP

PUBLIC mem_target_01AD00
mem_target_01AD00 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r9d
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9d, ebx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E240]
mem_target_01AD00 ENDP

PUBLIC mem_target_01ADD0
mem_target_01ADD0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E268]
mem_target_01ADD0 ENDP

PUBLIC mem_target_01AE40
mem_target_01AE40 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r9d
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9d, ebx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E278]
mem_target_01AE40 ENDP

PUBLIC mem_target_01AEB0
mem_target_01AEB0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E288]
mem_target_01AEB0 ENDP

PUBLIC mem_target_01AEE0
mem_target_01AEE0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E290]
mem_target_01AEE0 ENDP

PUBLIC mem_target_01AFB0
mem_target_01AFB0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r9d
    mov edi, r8d
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9d, ebx
    mov r8d, edi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E2B8]
mem_target_01AFB0 ENDP

PUBLIC mem_target_01B030
mem_target_01B030 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E2C8]
mem_target_01B030 ENDP

PUBLIC mem_target_01B380
mem_target_01B380 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E350]
mem_target_01B380 ENDP

PUBLIC mem_target_01B470
mem_target_01B470 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov ebx, r9d
    mov edi, r8d
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9d, ebx
    mov r8d, edi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E378]
mem_target_01B470 ENDP

PUBLIC mem_target_01B500
mem_target_01B500 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E388]
mem_target_01B500 ENDP

PUBLIC mem_target_01B950
mem_target_01B950 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E428]
mem_target_01B950 ENDP

PUBLIC mem_target_01B9A0
mem_target_01B9A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E438]
mem_target_01B9A0 ENDP

PUBLIC mem_target_01B9F0
mem_target_01B9F0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E448]
mem_target_01B9F0 ENDP

PUBLIC mem_target_01BA20
mem_target_01BA20 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E450]
mem_target_01BA20 ENDP

PUBLIC mem_target_01BAF0
mem_target_01BAF0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E480]
mem_target_01BAF0 ENDP

PUBLIC mem_target_01BB30
mem_target_01BB30 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E488]
mem_target_01BB30 ENDP

PUBLIC mem_target_01BBD0
mem_target_01BBD0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E4A8]
mem_target_01BBD0 ENDP

PUBLIC mem_target_01BC20
mem_target_01BC20 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E4B0]
mem_target_01BC20 ENDP

PUBLIC mem_target_01BDD0
mem_target_01BDD0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov edi, ecx
    call mem_hook_B3B0
    mov edx, ebx
    mov ecx, edi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E510]
mem_target_01BDD0 ENDP

PUBLIC mem_target_01BEA0
mem_target_01BEA0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E540]
mem_target_01BEA0 ENDP

PUBLIC mem_target_01BED0
mem_target_01BED0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E548]
mem_target_01BED0 ENDP

PUBLIC mem_target_01BF00
mem_target_01BF00 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E550]
mem_target_01BF00 ENDP

PUBLIC mem_target_01BF30
mem_target_01BF30 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E558]
mem_target_01BF30 ENDP

PUBLIC mem_target_01BF70
mem_target_01BF70 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E560]
mem_target_01BF70 ENDP

PUBLIC mem_target_01BFB0
mem_target_01BFB0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E568]
mem_target_01BFB0 ENDP

PUBLIC mem_target_01BFF0
mem_target_01BFF0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E570]
mem_target_01BFF0 ENDP

PUBLIC mem_target_01C020
mem_target_01C020 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E578]
mem_target_01C020 ENDP

PUBLIC mem_target_01C050
mem_target_01C050 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E580]
mem_target_01C050 ENDP

PUBLIC mem_target_01C0E0
mem_target_01C0E0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E590]
mem_target_01C0E0 ENDP

PUBLIC mem_target_01C130
mem_target_01C130 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E598]
mem_target_01C130 ENDP

PUBLIC mem_target_01C170
mem_target_01C170 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E5A0]
mem_target_01C170 ENDP

PUBLIC mem_target_01C1B0
mem_target_01C1B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E5A8]
mem_target_01C1B0 ENDP

PUBLIC mem_target_028F30
mem_target_028F30 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EA98]
mem_target_028F30 ENDP

PUBLIC mem_target_028F70
mem_target_028F70 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAA0]
mem_target_028F70 ENDP

PUBLIC mem_target_028FC0
mem_target_028FC0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAA8]
mem_target_028FC0 ENDP

PUBLIC mem_target_028FF0
mem_target_028FF0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAB0]
mem_target_028FF0 ENDP

PUBLIC mem_target_029030
mem_target_029030 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 40h
    .allocstack 40h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+50h]
    mov rbp, QWORD PTR [rsp+58h]
    mov rsi, QWORD PTR [rsp+60h]
    add rsp, 40h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAB8]
mem_target_029030 ENDP

PUBLIC mem_target_029080
mem_target_029080 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 50h
    .allocstack 50h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+60h]
    mov rbp, QWORD PTR [rsp+68h]
    mov rsi, QWORD PTR [rsp+70h]
    add rsp, 50h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAC0]
mem_target_029080 ENDP

PUBLIC mem_target_0290F0
mem_target_0290F0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAD0]
mem_target_0290F0 ENDP

PUBLIC mem_target_029130
mem_target_029130 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAD8]
mem_target_029130 ENDP

PUBLIC mem_target_029160
mem_target_029160 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAE0]
mem_target_029160 ENDP

PUBLIC mem_target_029190
mem_target_029190 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAE8]
mem_target_029190 ENDP

PUBLIC mem_target_0291C0
mem_target_0291C0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov edi, ecx
    call mem_hook_B3B0
    mov rdx, rbx
    mov ecx, edi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EAF0]
mem_target_0291C0 ENDP

PUBLIC mem_target_029230
mem_target_029230 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6C8]
mem_target_029230 ENDP

PUBLIC mem_target_029280
mem_target_029280 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6D0]
mem_target_029280 ENDP

PUBLIC mem_target_0292D0
mem_target_0292D0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6D8]
mem_target_0292D0 ENDP

PUBLIC mem_target_029320
mem_target_029320 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB00]
mem_target_029320 ENDP

PUBLIC mem_target_029350
mem_target_029350 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB08]
mem_target_029350 ENDP

PUBLIC mem_target_029390
mem_target_029390 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB38]
mem_target_029390 ENDP

PUBLIC mem_target_0293D0
mem_target_0293D0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 50h
    .allocstack 50h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+60h]
    mov rbp, QWORD PTR [rsp+68h]
    mov rsi, QWORD PTR [rsp+70h]
    add rsp, 50h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB40]
mem_target_0293D0 ENDP

PUBLIC mem_target_029420
mem_target_029420 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB48]
mem_target_029420 ENDP

PUBLIC mem_target_029450
mem_target_029450 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r9d
    mov edi, r8d
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9d, ebx
    mov r8d, edi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB50]
mem_target_029450 ENDP

PUBLIC mem_target_0294A0
mem_target_0294A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB58]
mem_target_0294A0 ENDP

PUBLIC mem_target_0294D0
mem_target_0294D0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 40h
    .allocstack 40h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+50h]
    mov rbp, QWORD PTR [rsp+58h]
    mov rsi, QWORD PTR [rsp+60h]
    add rsp, 40h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E690]
mem_target_0294D0 ENDP

PUBLIC mem_target_029520
mem_target_029520 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 40h
    .allocstack 40h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+50h]
    mov rbp, QWORD PTR [rsp+58h]
    mov rsi, QWORD PTR [rsp+60h]
    add rsp, 40h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E698]
mem_target_029520 ENDP

PUBLIC mem_target_029570
mem_target_029570 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6A0]
mem_target_029570 ENDP

PUBLIC mem_target_0295B0
mem_target_0295B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov ebx, r9d
    mov edi, r8d
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9d, ebx
    mov r8d, edi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6A8]
mem_target_0295B0 ENDP

PUBLIC mem_target_02A470
mem_target_02A470 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6E8]
mem_target_02A470 ENDP

PUBLIC mem_target_02A4E0
mem_target_02A4E0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6F0]
mem_target_02A4E0 ENDP

PUBLIC mem_target_02A520
mem_target_02A520 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6F8]
mem_target_02A520 ENDP

PUBLIC mem_target_02A590
mem_target_02A590 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E708]
mem_target_02A590 ENDP

PUBLIC mem_target_02A9E0
mem_target_02A9E0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E890]
mem_target_02A9E0 ENDP

PUBLIC mem_target_02AA20
mem_target_02AA20 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E898]
mem_target_02AA20 ENDP

PUBLIC mem_target_01AF70
mem_target_01AF70 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov edi, edx
    mov esi, ecx
    call mem_hook_B3B0
    mov r8d, ebx
    mov edx, edi
    mov ecx, esi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E2B0]
mem_target_01AF70 ENDP

PUBLIC mem_target_01B000
mem_target_01B000 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov edi, ecx
    call mem_hook_B3B0
    mov edx, ebx
    mov ecx, edi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E2C0]
mem_target_01B000 ENDP

PUBLIC mem_target_01B070
mem_target_01B070 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E2D0]
mem_target_01B070 ENDP

PUBLIC mem_target_01B0B0
mem_target_01B0B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E2D8]
mem_target_01B0B0 ENDP

PUBLIC mem_target_01B120
mem_target_01B120 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E2F0]
mem_target_01B120 ENDP

PUBLIC mem_target_01B1B0
mem_target_01B1B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E310]
mem_target_01B1B0 ENDP

PUBLIC mem_target_01B1E0
mem_target_01B1E0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E318]
mem_target_01B1E0 ENDP

PUBLIC mem_target_01B210
mem_target_01B210 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E320]
mem_target_01B210 ENDP

PUBLIC mem_target_01B260
mem_target_01B260 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E328]
mem_target_01B260 ENDP

PUBLIC mem_target_01B2B0
mem_target_01B2B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E330]
mem_target_01B2B0 ENDP

PUBLIC mem_target_01B2F0
mem_target_01B2F0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, r8d
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8d, ebx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E338]
mem_target_01B2F0 ENDP

PUBLIC mem_target_01B350
mem_target_01B350 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E348]
mem_target_01B350 ENDP

PUBLIC mem_target_01B3D0
mem_target_01B3D0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E360]
mem_target_01B3D0 ENDP

PUBLIC mem_target_01B420
mem_target_01B420 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov esi, edx
    mov ebp, ecx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov edx, esi
    mov ecx, ebp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E370]
mem_target_01B420 ENDP

PUBLIC mem_target_01B4C0
mem_target_01B4C0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov edi, edx
    mov esi, ecx
    call mem_hook_B3B0
    mov r8, rbx
    mov edx, edi
    mov ecx, esi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E380]
mem_target_01B4C0 ENDP

PUBLIC mem_target_01B550
mem_target_01B550 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E390]
mem_target_01B550 ENDP

PUBLIC mem_target_01B5A0
mem_target_01B5A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E398]
mem_target_01B5A0 ENDP

PUBLIC mem_target_01B5E0
mem_target_01B5E0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3A0]
mem_target_01B5E0 ENDP

PUBLIC mem_target_01B620
mem_target_01B620 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3A8]
mem_target_01B620 ENDP

PUBLIC mem_target_01B670
mem_target_01B670 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3B0]
mem_target_01B670 ENDP

PUBLIC mem_target_01B6B0
mem_target_01B6B0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r9
    mov edi, r8d
    mov esi, edx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8d, edi
    mov edx, esi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+30h]
    mov rbp, QWORD PTR [rsp+38h]
    mov rsi, QWORD PTR [rsp+40h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3B8]
mem_target_01B6B0 ENDP

PUBLIC mem_target_01B700
mem_target_01B700 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov edi, edx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov edx, edi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3C0]
mem_target_01B700 ENDP

PUBLIC mem_target_01B740
mem_target_01B740 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rsi
    .savereg rsi, 10h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, r8
    mov rdi, rdx
    mov rsi, rcx
    call mem_hook_B3B0
    mov r8, rbx
    mov rdx, rdi
    mov rcx, rsi
    mov rbx, QWORD PTR [rsp+30h]
    mov rsi, QWORD PTR [rsp+38h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3C8]
mem_target_01B740 ENDP

PUBLIC mem_target_01B870
mem_target_01B870 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E3F8]
mem_target_01B870 ENDP

PUBLIC mem_target_01B8A0
mem_target_01B8A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov rbx, rdx
    mov rdi, rcx
    call mem_hook_B3B0
    mov rdx, rbx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E400]
mem_target_01B8A0 ENDP

PUBLIC mem_target_029650
mem_target_029650 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov rbx, r9
    mov rdi, r8
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9, rbx
    mov r8, rdi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6B8]
mem_target_029650 ENDP

PUBLIC mem_target_0296C0
mem_target_0296C0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    mov QWORD PTR [rsp+10h], rbp
    .savereg rbp, 10h
    mov QWORD PTR [rsp+18h], rsi
    .savereg rsi, 18h
    push rdi
    .pushreg rdi
    sub rsp, 30h
    .allocstack 30h
    .endprolog
    mov ebx, r9d
    mov edi, r8d
    mov rsi, rdx
    mov rbp, rcx
    call mem_hook_B3B0
    mov r9d, ebx
    mov r8d, edi
    mov rdx, rsi
    mov rcx, rbp
    mov rbx, QWORD PTR [rsp+40h]
    mov rbp, QWORD PTR [rsp+48h]
    mov rsi, QWORD PTR [rsp+50h]
    add rsp, 30h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05E6C0]
mem_target_0296C0 ENDP

PUBLIC mem_target_0297A0
mem_target_0297A0 PROC FRAME
    mov QWORD PTR [rsp+8], rbx
    .savereg rbx, 8h
    push rdi
    .pushreg rdi
    sub rsp, 20h
    .allocstack 20h
    .endprolog
    mov ebx, edx
    mov rdi, rcx
    call mem_hook_B3B0
    mov edx, ebx
    mov rcx, rdi
    mov rbx, QWORD PTR [rsp+30h]
    add rsp, 20h
    pop rdi
    DB 48h
    jmp QWORD PTR [mem_slot_05EB20]
mem_target_0297A0 ENDP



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

mem_slot_05E240 QWORD OFFSET mem_target_01AD00
mem_slot_05E250 QWORD OFFSET mem_target_01AD70
mem_slot_05E258 QWORD OFFSET mem_target_01AD90
mem_slot_05E260 QWORD OFFSET mem_target_01ADB0
mem_slot_05E268 QWORD OFFSET mem_target_01ADD0
mem_slot_05E278 QWORD OFFSET mem_target_01AE40
mem_slot_05E280 QWORD OFFSET mem_target_01AE90
mem_slot_05E288 QWORD OFFSET mem_target_01AEB0
mem_slot_05E290 QWORD OFFSET mem_target_01AEE0
mem_slot_05E298 QWORD OFFSET mem_target_01AF10
mem_slot_05E2A0 QWORD OFFSET mem_target_01AF30
mem_slot_05E2A8 QWORD OFFSET mem_target_01AF50
mem_slot_05E2B8 QWORD OFFSET mem_target_01AFB0
mem_slot_05E2C8 QWORD OFFSET mem_target_01B030
mem_slot_05E340 QWORD OFFSET mem_target_01B330
mem_slot_05E350 QWORD OFFSET mem_target_01B380
mem_slot_05E378 QWORD OFFSET mem_target_01B470
mem_slot_05E388 QWORD OFFSET mem_target_01B500
mem_slot_05E3E8 QWORD OFFSET mem_target_01B830
mem_slot_05E3F0 QWORD OFFSET mem_target_01B850
mem_slot_05E420 QWORD OFFSET mem_target_01B930
mem_slot_05E428 QWORD OFFSET mem_target_01B950
mem_slot_05E430 QWORD OFFSET mem_target_01B980
mem_slot_05E438 QWORD OFFSET mem_target_01B9A0
mem_slot_05E440 QWORD OFFSET mem_target_01B9D0
mem_slot_05E448 QWORD OFFSET mem_target_01B9F0
mem_slot_05E450 QWORD OFFSET mem_target_01BA20
mem_slot_05E458 QWORD OFFSET mem_target_01BA50
mem_slot_05E460 QWORD OFFSET mem_target_01BA70
mem_slot_05E468 QWORD OFFSET mem_target_01BA90
mem_slot_05E470 QWORD OFFSET mem_target_01BAB0
mem_slot_05E478 QWORD OFFSET mem_target_01BAD0
mem_slot_05E480 QWORD OFFSET mem_target_01BAF0
mem_slot_05E488 QWORD OFFSET mem_target_01BB30
mem_slot_05E4A8 QWORD OFFSET mem_target_01BBD0
mem_slot_05E4B0 QWORD OFFSET mem_target_01BC20
mem_slot_05E4B8 QWORD OFFSET mem_target_01BC70
mem_slot_05E4C0 QWORD OFFSET mem_target_01BC90
mem_slot_05E4C8 QWORD OFFSET mem_target_01BCB0
mem_slot_05E4E0 QWORD OFFSET mem_target_01BD10
mem_slot_05E4E8 QWORD OFFSET mem_target_01BD30
mem_slot_05E4F0 QWORD OFFSET mem_target_01BD50
mem_slot_05E4F8 QWORD OFFSET mem_target_01BD70
mem_slot_05E500 QWORD OFFSET mem_target_01BD90
mem_slot_05E508 QWORD OFFSET mem_target_01BDB0
mem_slot_05E510 QWORD OFFSET mem_target_01BDD0
mem_slot_05E518 QWORD OFFSET mem_target_01BE00
mem_slot_05E520 QWORD OFFSET mem_target_01BE20
mem_slot_05E528 QWORD OFFSET mem_target_01BE40
mem_slot_05E530 QWORD OFFSET mem_target_01BE60
mem_slot_05E538 QWORD OFFSET mem_target_01BE80
mem_slot_05E540 QWORD OFFSET mem_target_01BEA0
mem_slot_05E548 QWORD OFFSET mem_target_01BED0
mem_slot_05E550 QWORD OFFSET mem_target_01BF00
mem_slot_05E558 QWORD OFFSET mem_target_01BF30
mem_slot_05E560 QWORD OFFSET mem_target_01BF70
mem_slot_05E568 QWORD OFFSET mem_target_01BFB0
mem_slot_05E570 QWORD OFFSET mem_target_01BFF0
mem_slot_05E578 QWORD OFFSET mem_target_01C020
mem_slot_05E580 QWORD OFFSET mem_target_01C050
mem_slot_05E590 QWORD OFFSET mem_target_01C0E0
mem_slot_05E598 QWORD OFFSET mem_target_01C130
mem_slot_05E5A0 QWORD OFFSET mem_target_01C170
mem_slot_05E5A8 QWORD OFFSET mem_target_01C1B0
mem_slot_05E690 QWORD OFFSET mem_target_0294D0
mem_slot_05E698 QWORD OFFSET mem_target_029520
mem_slot_05E6A0 QWORD OFFSET mem_target_029570
mem_slot_05E6A8 QWORD OFFSET mem_target_0295B0
mem_slot_05E6C8 QWORD OFFSET mem_target_029230
mem_slot_05E6D0 QWORD OFFSET mem_target_029280
mem_slot_05E6D8 QWORD OFFSET mem_target_0292D0
mem_slot_05E6E0 QWORD OFFSET mem_target_029300
mem_slot_05E6E8 QWORD OFFSET mem_target_02A470
mem_slot_05E6F0 QWORD OFFSET mem_target_02A4E0
mem_slot_05E6F8 QWORD OFFSET mem_target_02A520
mem_slot_05E708 QWORD OFFSET mem_target_02A590
mem_slot_05E7F8 QWORD OFFSET mem_target_02ADA0
mem_slot_05E890 QWORD OFFSET mem_target_02A9E0
mem_slot_05E898 QWORD OFFSET mem_target_02AA20
mem_slot_05EA98 QWORD OFFSET mem_target_028F30
mem_slot_05EAA0 QWORD OFFSET mem_target_028F70
mem_slot_05EB28 QWORD OFFSET mem_target_029800
mem_slot_05EAA8 QWORD OFFSET mem_target_028FC0
mem_slot_05EAB0 QWORD OFFSET mem_target_028FF0
mem_slot_05EAB8 QWORD OFFSET mem_target_029030
mem_slot_05EAC0 QWORD OFFSET mem_target_029080
mem_slot_05EAC8 QWORD OFFSET mem_target_0290D0
mem_slot_05EAD0 QWORD OFFSET mem_target_0290F0
mem_slot_05EAD8 QWORD OFFSET mem_target_029130
mem_slot_05EAE0 QWORD OFFSET mem_target_029160
mem_slot_05EAE8 QWORD OFFSET mem_target_029190
mem_slot_05EAF0 QWORD OFFSET mem_target_0291C0
mem_slot_05EAF8 QWORD OFFSET mem_target_029210
mem_slot_05EB00 QWORD OFFSET mem_target_029320
mem_slot_05EB08 QWORD OFFSET mem_target_029350
mem_slot_05EB30 QWORD OFFSET mem_target_0291F0
mem_slot_05EB38 QWORD OFFSET mem_target_029390
mem_slot_05EB40 QWORD OFFSET mem_target_0293D0
mem_slot_05EB48 QWORD OFFSET mem_target_029420
mem_slot_05EB50 QWORD OFFSET mem_target_029450
mem_slot_05EB58 QWORD OFFSET mem_target_0294A0

mem_slot_05D008 QWORD OFFSET mem_target_001C40
mem_slot_05D010 QWORD OFFSET mem_target_001C90
mem_slot_05D018 QWORD OFFSET mem_target_001CF0
mem_slot_05D020 QWORD OFFSET mem_target_001B40
mem_slot_05D028 QWORD OFFSET mem_target_001B90
mem_slot_05D030 QWORD OFFSET mem_target_001BF0
mem_slot_05E2B0 QWORD OFFSET mem_target_01AF70
mem_slot_05E2C0 QWORD OFFSET mem_target_01B000
mem_slot_05E2D0 QWORD OFFSET mem_target_01B070
mem_slot_05E2D8 QWORD OFFSET mem_target_01B0B0
mem_slot_05E2E0 QWORD OFFSET mem_target_01B0E0
mem_slot_05E2E8 QWORD OFFSET mem_target_01B100
mem_slot_05E2F0 QWORD OFFSET mem_target_01B120
mem_slot_05E2F8 QWORD OFFSET mem_target_01B150
mem_slot_05E300 QWORD OFFSET mem_target_01B170
mem_slot_05E308 QWORD OFFSET mem_target_01B190
mem_slot_05E310 QWORD OFFSET mem_target_01B1B0
mem_slot_05E318 QWORD OFFSET mem_target_01B1E0
mem_slot_05E320 QWORD OFFSET mem_target_01B210
mem_slot_05E328 QWORD OFFSET mem_target_01B260
mem_slot_05E330 QWORD OFFSET mem_target_01B2B0
mem_slot_05E338 QWORD OFFSET mem_target_01B2F0
mem_slot_05E348 QWORD OFFSET mem_target_01B350
mem_slot_05E358 QWORD OFFSET mem_target_01B3B0
mem_slot_05E360 QWORD OFFSET mem_target_01B3D0
mem_slot_05E368 QWORD OFFSET mem_target_01B400
mem_slot_05E370 QWORD OFFSET mem_target_01B420
mem_slot_05E380 QWORD OFFSET mem_target_01B4C0
mem_slot_05E390 QWORD OFFSET mem_target_01B550
mem_slot_05E398 QWORD OFFSET mem_target_01B5A0
mem_slot_05E3A0 QWORD OFFSET mem_target_01B5E0
mem_slot_05E3A8 QWORD OFFSET mem_target_01B620
mem_slot_05E3B0 QWORD OFFSET mem_target_01B670
mem_slot_05E3B8 QWORD OFFSET mem_target_01B6B0
mem_slot_05E3C0 QWORD OFFSET mem_target_01B700
mem_slot_05E3C8 QWORD OFFSET mem_target_01B740
mem_slot_05E3D8 QWORD OFFSET mem_target_01B7C0
mem_slot_05E3F8 QWORD OFFSET mem_target_01B870
mem_slot_05E400 QWORD OFFSET mem_target_01B8A0
mem_slot_05E410 QWORD OFFSET mem_target_01B8F0
mem_slot_05E418 QWORD OFFSET mem_target_01B910
mem_slot_05E6B8 QWORD OFFSET mem_target_029650
mem_slot_05E6C0 QWORD OFFSET mem_target_0296C0
mem_slot_05EB10 QWORD OFFSET mem_target_029730
mem_slot_05EB18 QWORD OFFSET mem_target_029750
mem_slot_05EB20 QWORD OFFSET mem_target_0297A0

END
