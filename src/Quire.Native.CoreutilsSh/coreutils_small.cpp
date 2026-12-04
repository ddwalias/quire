extern "C" {
extern volatile int coreutils_data_43d524;
extern volatile int coreutils_data_444eac;
extern volatile int coreutils_data_444fb4;
extern int coreutils_data_27b9c4;
extern int coreutils_data_43d450;
extern int coreutils_data_43d4b0;
extern const wchar_t coreutils_data_248978[12];
void* coreutils_data_276d30 = const_cast<wchar_t*>(coreutils_data_248978);
extern const wchar_t coreutils_data_248978[12] = L"mapkeys.pro";
volatile int coreutils_data_43a908 = 0;
volatile int coreutils_data_43a6ec = 0;
volatile int coreutils_data_2f342c = -1;
volatile unsigned char coreutils_data_450f58[4] = {0};
volatile int coreutils_data_2f5b9c = 0;
void* volatile coreutils_data_43b1d0 = nullptr;
void* volatile coreutils_data_43def0 = nullptr;
void* volatile coreutils_data_43def8 = nullptr;
void* volatile coreutils_data_43df00 = nullptr;
void* volatile coreutils_data_43df08 = nullptr;
void* volatile coreutils_data_2f5c30 = nullptr;
void* volatile coreutils_data_445368 = nullptr;
void* volatile coreutils_data_2f6148 = nullptr;
void* volatile coreutils_data_451238 = nullptr;
volatile unsigned char coreutils_data_2f1a6e[4] = {1, 0, 0x49, 0};
volatile unsigned char coreutils_data_450d8b[4] = {0};

int get_abort_config_read(void) { return 0; }
int get_polynomial_degree(const int* value) { return *value; }
void* ptcs_len(void* const* value) { return *value; }
int dll_export_function(void) { return 1; }
int pro_color_from_true_color(void) { return 2; }
int get_invis_mdls_list_size(void) { return 21; }
int get_newer_creo_wrapper_msg_id(void) { return 0x00e4504f; }
int get_save_ver(void) { return 2794; }
int ugc_inst_type(int value) { return static_cast<unsigned int>(value - 50) <= 1u; }
int get_surf_color_ind(const void* colors, int index) {
    if (colors) return reinterpret_cast<const int*>(static_cast<const char*>(colors) + 0x10)[index];
    return -1;
}
int get_intmtx_val(const int* matrix, int row, int column) {
    return matrix[2 + row * matrix[0] + column];
}
void put_intmtx_val(int* matrix, int row, int column, int value) {
    matrix[2 + row * matrix[0] + column] = value;
}
int so_roll_to(int* state, int value) {
    int previous = state[0];
    if (value >= -1 && value < state[2]) state[0] = value;
    return previous;
}
double so_candidate_len_sqr(const double* candidate) {
    return candidate[12] * candidate[12];
}
void zero_translation(double* value) {
    value[9] = 0.0;
    value[10] = 0.0;
    value[11] = 0.0;
}
void zero_translation_matrix4(double* value) {
    value[12] = 0.0;
    value[13] = 0.0;
    value[14] = 0.0;
}
int proRefColorGetDescription(const void* color, void** value) {
    *value = *reinterpret_cast<void* const*>(static_cast<const char*>(color) + 0xb0);
    return 0;
}
int proRefColorGetKeywords(const void* color, void** value) {
    *value = *reinterpret_cast<void* const*>(static_cast<const char*>(color) + 0xb8);
    return 0;
}
int proRefColorGetLabel(const void* color, void** value) {
    *value = *reinterpret_cast<void* const*>(static_cast<const char*>(color) + 0xa8);
    return 0;
}
int proRefColorGetName(const void* color, void** value) {
    *value = *reinterpret_cast<void* const*>(static_cast<const char*>(color) + 0x90);
    return 0;
}
int proRefColorGetSurfpropptr(const void* color, void** value) {
    *value = *reinterpret_cast<void* const*>(static_cast<const char*>(color) + 0xa0);
    return 0;
}
int proRefColorGetTransmission(const void* color, void** value) {
    *value = *reinterpret_cast<void* const*>(static_cast<const char*>(color) + 0x38);
    return 0;
}
int proRefColorSetRGB(double* color, double red, double green, double blue) {
    color[0] = red;
    color[1] = green;
    color[2] = blue;
    return 0;
}
int proRefColorarrayindexGetRefColor(const void* colors, int index, void** output) {
    *output = (void*)((const char*)colors + static_cast<long long>(index) * 0xc8);
    return 0;
}
int denom_decimal_places(int value) {
    int result = 0;
    while (value > 1) {
        value >>= 1;
        ++result;
    }
    return result;
}
int is_true_color(int value) {
    return value > 0 && (value & 0x20000000) != 0;
}
int dbmsop_info_is_valid(const char* info) {
    int result = 0;
    if (info) result = *reinterpret_cast<const int*>(info + 0x220) == 0x2437;
    return result;
}
int ugc_has_ancestor(const void* object) {
    const wchar_t* ancestor = *reinterpret_cast<const wchar_t* const*>(static_cast<const char*>(object) + 0x2030);
    int result = 0;
    if (ancestor) result = *ancestor != L'\0';
    return result;
}
int compare_int64(long long left, long long right) {
    const long long difference = left - right;
    if (difference < 0) return -1;
    return difference > 0;
}
int sign(double value) { return value > 0.0 ? 1 : -1; }
int uobj_reset(void* object) {
    if (!object) return 99;
    *reinterpret_cast<long long*>(static_cast<char*>(object) + 4) = 0;
    *static_cast<int*>(object) = 0;
    return 0;
}
const void* menu_item_shorthelp(const void* item) {
    if (*reinterpret_cast<const unsigned short*>(static_cast<const char*>(item) + 0x304) == 1)
        return *reinterpret_cast<void* const*>(static_cast<const char*>(item) + 0x10);
    return static_cast<const char*>(item) + 0xa0;
}
const void* menu_item_string_ws(const void* item) {
    if (*reinterpret_cast<const unsigned short*>(static_cast<const char*>(item) + 0x304) == 1)
        return *reinterpret_cast<void* const*>(item);
    return item;
}
int get_update_assembly_graphics(void) {
    return coreutils_data_43d450 != 0 ? coreutils_data_27b9c4 : 0;
}
int get_enable_occlusion_culling(void) {
    return coreutils_data_43d4b0 != 0;
}
void mapkey_config_file_get(void** value) {
    if (value) *value = coreutils_data_276d30;
}
void* geom_sret_get_info_handle(const void* value) {
    return *reinterpret_cast<void* const*>(*reinterpret_cast<void* const*>(static_cast<const char*>(value) + 8));
}
void* enttools_sret_get_info_handle(const void* value) {
    return *reinterpret_cast<void* const*>(static_cast<const char*>(*reinterpret_cast<void* const*>(static_cast<const char*>(value) + 8)) + 8);
}
void* pgltools_sret_get_info_handle(const void* value) {
    return *reinterpret_cast<void* const*>(static_cast<const char*>(*reinterpret_cast<void* const*>(static_cast<const char*>(value) + 8)) + 0x10);
}
void* AVLGetNodeData(const void* node) {
    if (node) return *(void* const*)((const char*)node + 0x18);
    return nullptr;
}
unsigned __int64 AVLGetSize(const void* node) {
    if (node) return *(const unsigned __int64*)((const char*)node + 0x28);
    return 0;
}

namespace cu {
class ddtReadWriteIntf {
public:
    ddtReadWriteIntf& operator=(const ddtReadWriteIntf&);
};

ddtReadWriteIntf& ddtReadWriteIntf::operator=(const ddtReadWriteIntf&) { return *this; }
}

void ProMdlReplace_dont_regen_set(int value) { coreutils_data_43a908 = value; }
void ProMdlReplace_set(int value) { coreutils_data_43a6ec = value; }
void msg_set_timestamp_state(int value) { coreutils_data_2f342c = value; }
void set_windchill_ready(unsigned char value) { coreutils_data_450f58[0] = value; }
void trl_set_input_version(int value) { coreutils_data_2f5b9c = value; }
void pro_dir_ui_set_icon_func(void* value) { coreutils_data_43b1d0 = value; }
void set_msg_display_collect_func_ptr(void* value) { coreutils_data_43def8 = value; }
void set_msg_display_collect_string_func_ptr(void* value) { coreutils_data_43df00 = value; }
int set_msg_next_msg_ui_flush_func_ptr(void* value) { coreutils_data_43df08 = value; return 0; }
int set_msg_putwstr_func_ptr(void* value) { coreutils_data_43def0 = value; return 0; }
void set_plp_hook(void* value) { coreutils_data_2f5c30 = value; }
void set_ugc_crash_func(void* value) { coreutils_data_445368 = value; }
void tc_set_single_step_notify(void* value) { coreutils_data_2f6148 = value; }
void zstorage_set_wrapper_generator(void* value) { coreutils_data_451238 = value; }
void zap_set_digisign(int value) { coreutils_data_43d524 = value; }

int set_stamp_maj_val(int* output, int value) { *output = value; return value; }
int proRefColorSetId(void* color, int value) { *(int*)((char*)color + 0x40) = value; return 0; }
int proRefColorGetId(const void* color, int* output) { *output = *(const int*)((const char*)color + 0x40); return 0; }
int proRefColorSetSurfpropptr(void* color, void* value) { *(void**)((char*)color + 0xa0) = value; return 0; }
int proRefColorSetTransmission(void* color, double value) { *(double*)((char*)color + 0x38) = value; return 0; }
void* get_polynomial_coeffs(void* polynomial, void** output) { *output = (char*)polynomial + 8; return *output; }
size_t hashmap_size(const void* map) { return map ? ((const size_t*)map)[2] : 0; }
size_t hashset_size(const void* set) { return set ? ((const size_t*)set)[2] : 0; }
char coreutils_data_1bfa40[4] = {0};
char coreutils_data_2f2d30[12] = {0};
char coreutils_data_2f2d3c[4] = {0};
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

unsigned char coreutils_data_247f40[32] = { 0x07, 0xce, 0x19, 0x51, 0xda, 0x1b, 0xec, 0x3f, 0x5c, 0x8f, 0xc2, 0xf5, 0x28, 0x5c, 0xdf, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x33, 0x33, 0x33, 0x33, 0x33, 0x33, 0xd3, 0x3f };
unsigned char coreutils_data_247e70[32] = { 0x07, 0xce, 0x19, 0x51, 0xda, 0x1b, 0xec, 0x3f, 0x4a, 0x0c, 0x02, 0x2b, 0x87, 0x16, 0xa9, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x33, 0x33, 0x33, 0x33, 0x33, 0x33, 0xd3, 0x3f };
unsigned char coreutils_data_247c00[32] = { 0x07, 0xce, 0x19, 0x51, 0xda, 0x1b, 0xec, 0x3f, 0x91, 0xed, 0x7c, 0x3f, 0x35, 0x5e, 0xee, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x33, 0x33, 0x33, 0x33, 0x33, 0x33, 0xd3, 0x3f };
unsigned char coreutils_data_247da0[32] = { 0x6e, 0xa3, 0x01, 0xbc, 0x05, 0x12, 0xb4, 0x3f, 0x91, 0xed, 0x7c, 0x3f, 0x35, 0x5e, 0xee, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x33, 0x33, 0x33, 0x33, 0x33, 0x33, 0xd3, 0x3f };
unsigned char coreutils_data_248010[32] = { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x9a, 0x99, 0x99, 0x99, 0x99, 0x99, 0xd9, 0x3f };
unsigned char coreutils_data_247cd0[32] = { 0x66, 0x66, 0x66, 0x66, 0x66, 0x66, 0xde, 0x3f, 0x90, 0x84, 0x7d, 0x3b, 0x89, 0x88, 0xe5, 0x3f, 0x66, 0x66, 0x66, 0x66, 0x66, 0x66, 0xee, 0x3f, 0x33, 0x33, 0x33, 0x33, 0x33, 0x33, 0xd3, 0x3f };
unsigned char coreutils_data_247a60[32] = { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0xcd, 0xcc, 0xcc, 0xcc, 0xcc, 0xcc, 0xec, 0x3f };
unsigned char coreutils_data_2478c0[32] = { 0x07, 0xce, 0x19, 0x51, 0xda, 0x1b, 0xec, 0x3f, 0x91, 0xed, 0x7c, 0x3f, 0x35, 0x5e, 0xee, 0x3f, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xf0, 0x3f, 0x33, 0x33, 0x33, 0x33, 0x33, 0x33, 0xd3, 0x3f };
unsigned char coreutils_data_1ed2c8[24] = { 0x49, 0x00, 0x6e, 0x00, 0x74, 0x00, 0x72, 0x00, 0x61, 0x00, 0x6c, 0x00, 0x69, 0x00, 0x6e, 0x00, 0x6b, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
unsigned char coreutils_data_2431c9[16] = { 0x56, 0x65, 0x72, 0x73, 0x69, 0x6f, 0x6e, 0x20, 0x51, 0x2d, 0x31, 0x33, 0x2d, 0x35, 0x32, 0x00 };
void* volatile coreutils_data_2f57c8 = nullptr;
void* volatile coreutils_data_2f5ba0 = nullptr;
void* volatile coreutils_data_2f5be0 = nullptr;
volatile double coreutils_data_27b9d0 = 1.0;
volatile double coreutils_data_243690 = 0.7;
volatile int coreutils_data_243684 = 0x20fbfbfc;
volatile int coreutils_data_243698 = 0x20eef0f1;
extern volatile int coreutils_data_450b80;
void* get_def_sheet_metal_color(void) { return coreutils_data_247f40; }
void* get_def_true_solid_color(void) { return coreutils_data_247e70; }
void* get_default_color(void) { return coreutils_data_247c00; }
void* get_default_facet_color(void) { return coreutils_data_247da0; }
void* get_default_hilite_color(void) { return coreutils_data_248010; }
void* get_default_quilt_color(void) { return coreutils_data_247cd0; }
void* get_pre_wildfire_default_color(void) { return coreutils_data_247a60; }
void* get_wildfire_default_color(void) { return coreutils_data_2478c0; }
void* get_db_name_intralink(void) { return coreutils_data_1ed2c8; }
void* get_version_namenum_(void) { return coreutils_data_2431c9; }
void* volatile* get_fname_array_ptr(void) { return &coreutils_data_2f57c8; }
void* volatile* get_intchg_layer_funct(void) { return &coreutils_data_2f5ba0; }
void* volatile* get_intchg_layer_simp(void) { return &coreutils_data_2f5be0; }

double get_designate_area_x_offset_factor(void) { return coreutils_data_27b9d0; }
double get_preselection_transparency(void) { return coreutils_data_243690; }
void set_top_level_storage_error(void) { coreutils_data_450b80 = 1; }
int get_default_blended_bg_colors(int* first, int* second) { *first = coreutils_data_243684; *second = coreutils_data_243698; return 0; }
int get_true_color_index_value(int value) { return (value >> 24) & 31; }
void so_reinit(int* value) { *value = -1; }
void zap_engine_stop(void) { coreutils_data_2f1a6e[0] = 0; }
int zdummy_shm_api_bound(void) { return coreutils_data_450d8b[0]; }
void zstorage_set_disallow_legacy_browser(void) { coreutils_data_450d8b[1] = 1; }
int obj_saved_in_cur_dir(int value) { coreutils_data_444eac = value; return 0; }
int override_orig_dir(int value) { coreutils_data_444fb4 = value; return 0; }
int is_same_texture(const void* first, const void* second) { return first == second; }

}

