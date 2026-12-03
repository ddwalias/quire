extern "C" {
extern volatile int coreutils_data_43d524;
volatile int coreutils_data_43a908 = 0;
volatile int coreutils_data_43a6ec = 0;
volatile int coreutils_data_2f342c = -1;
volatile unsigned char coreutils_data_450f58[4] = {0};
volatile int coreutils_data_2f5b9c = 0;
void* volatile coreutils_data_43b1d0 = nullptr;
void* volatile coreutils_data_43def8 = nullptr;
void* volatile coreutils_data_43df00 = nullptr;
void* volatile coreutils_data_2f5c30 = nullptr;
void* volatile coreutils_data_445368 = nullptr;
void* volatile coreutils_data_2f6148 = nullptr;
void* volatile coreutils_data_451238 = nullptr;

int get_abort_config_read(void) { return 0; }
int get_polynomial_degree(const int* value) { return *value; }
void* ptcs_len(void* const* value) { return *value; }
int dll_export_function(void) { return 1; }
int pro_color_from_true_color(void) { return 2; }
int get_invis_mdls_list_size(void) { return 21; }
int get_newer_creo_wrapper_msg_id(void) { return 0x00e4504f; }
int get_save_ver(void) { return 2794; }

void ProMdlReplace_dont_regen_set(int value) { coreutils_data_43a908 = value; }
void ProMdlReplace_set(int value) { coreutils_data_43a6ec = value; }
void msg_set_timestamp_state(int value) { coreutils_data_2f342c = value; }
void set_windchill_ready(unsigned char value) { coreutils_data_450f58[0] = value; }
void trl_set_input_version(int value) { coreutils_data_2f5b9c = value; }
void pro_dir_ui_set_icon_func(void* value) { coreutils_data_43b1d0 = value; }
void set_msg_display_collect_func_ptr(void* value) { coreutils_data_43def8 = value; }
void set_msg_display_collect_string_func_ptr(void* value) { coreutils_data_43df00 = value; }
void set_plp_hook(void* value) { coreutils_data_2f5c30 = value; }
void set_ugc_crash_func(void* value) { coreutils_data_445368 = value; }
void tc_set_single_step_notify(void* value) { coreutils_data_2f6148 = value; }
void zstorage_set_wrapper_generator(void* value) { coreutils_data_451238 = value; }
void zap_set_digisign(int value) { coreutils_data_43d524 = value; }

int set_stamp_maj_val(int* output, int value) { *output = value; return value; }
int proRefColorSetId(void* color, int value) { *(int*)((char*)color + 0x40) = value; return 0; }
int proRefColorGetId(const void* color, int* output) { *output = *(const int*)((const char*)color + 0x40); return 0; }
int proRefColorSetTransmission(void* color, double value) { *(double*)((char*)color + 0x38) = value; return 0; }
void* get_polynomial_coeffs(void* polynomial, void** output) { *output = (char*)polynomial + 8; return *output; }
size_t hashmap_size(const void* map) { return map ? ((const size_t*)map)[2] : 0; }
size_t hashset_size(const void* set) { return set ? ((const size_t*)set)[2] : 0; }
char coreutils_data_1bfa40[1] = {0};
char coreutils_data_2f2d30[7] = {0};
char coreutils_data_1c1660[4] = {'4', '5', 0, 0};
char* volatile coreutils_data_240038 = coreutils_data_1bfa40;
char* volatile coreutils_data_240040 = coreutils_data_1bfa40;
char* volatile coreutils_data_2434e0 = coreutils_data_1c1660;
char* volatile coreutils_data_2f2f40 = coreutils_data_2f2d30;
void* volatile coreutils_data_2f57e8 = nullptr;
void* volatile coreutils_data_2f57e0 = nullptr;
void* volatile coreutils_data_2f6160 = nullptr;

char* product_title(void) { return coreutils_data_240038; }
void set_appl_window_title(char* value) { coreutils_data_240040 = value; }
char* get_Protk_MajVer_String(void) { return coreutils_data_2434e0; }
char* msg_get_default_value(void) { return coreutils_data_2f2f40; }
void* config_mapkey_get_admin_legacy_conflict_info(void) { return coreutils_data_2f57e8; }
void* config_mapkey_get_user_legacy_conflict_info(void) { return coreutils_data_2f57e0; }
void* tc_get_trail_critical_error_message(void) { return coreutils_data_2f6160; }

int get_enable_it_15203978_lightpdm_research(void);
int get_enable_it_16687990__lwpdm_mvp(void);
int lwpdm_repos_enabled(void) { return get_enable_it_15203978_lightpdm_research(); }
int lwpdm_sites_enabled(void) { return get_enable_it_16687990__lwpdm_mvp(); }

}
