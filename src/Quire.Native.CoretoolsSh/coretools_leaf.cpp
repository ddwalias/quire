#include <cstring>
#include <cwchar>
#include <new>

extern "C" int AnsysCudaGetVersion() {
    return 0x2B48;
}

extern "C" int is_righttoleft_language(int language) {
    return language == 12;
}

extern "C" int same_pointers(const void* left, const void* right) {
    return left == right;
}

extern "C" int is_bit_flag_on(int flags, int mask) {
    return (flags & mask) > 0;
}

class type_info_obj {
public:
    int operator!=(const type_info_obj& other) const;
};

int type_info_obj::operator!=(const type_info_obj& other) const {
    return &other != this;
}

extern "C" void CudaDynamicCheckerReleaseProps(void* value) {
    ::operator delete[](*static_cast<void**>(value));
}

extern "C" int DesConfConfigTest() {
    return 0;
}

extern "C" int ProIsBigEndian() {
    return 0;
}

extern "C" int ct_is_oom_enabled() {
    return 0;
}

extern "C" int ct_oom_should_release_memory() {
    return 0;
}

extern "C" int getegid() {
    return 0;
}

extern "C" int geteuid() {
    return 0;
}

extern "C" int gethostsex() {
    return 1;
}

extern "C" int pole_obj_pre_read() {
    return 1;
}

extern "C" int pro_get_time_zone() {
    return 0;
}

extern "C" int pro_getuid() {
    return -1;
}

extern "C" int btk_putenv(const char* value);
extern "C" void xar_free(void* value);

extern "C" int pro_putenv(const char* value) {
    return btk_putenv(value);
}

extern "C" void ptc_va_list_free(void* value) {
    xar_free(value);
}

extern "C" void* xar_alloc(void* area, int type, unsigned int size);

extern "C" void* ptc_va_list_create() {
    return xar_alloc(nullptr, 1, 0x100);
}

extern "C" size_t getmem_area_size(void* value);

extern "C" size_t uncompress_buffer_size(void* value) {
    if (!value) {
        return 0;
    }
    return getmem_area_size(value);
}

extern "C" void* har_access(void* array, unsigned int index, void*, void*);

class btkHArrayImpl {
public:
    void* _GetByIndex(unsigned int index) const;
};

void* btkHArrayImpl::_GetByIndex(unsigned int index) const {
    return har_access(reinterpret_cast<char*>(const_cast<btkHArrayImpl*>(this)) + 16, index, nullptr, nullptr);
}

extern "C" int prowt_check_browser_is_available() {
    return 1;
}

extern "C" int ret_false() {
    return 0;
}

extern "C" int ret_true() {
    return 1;
}

extern "C" int spg_sleep() {
    return 0;
}

extern "C" int vc_is_conferencing_enabled() {
    return 0;
}

extern "C" __declspec(noinline) long watol(const wchar_t* text) {
    if (text == nullptr) {
        return 0;
    }

    return std::wcstol(text, nullptr, 10);
}

extern "C" long watoi(const wchar_t* text) {
    return watol(text);
}

extern "C" wchar_t* wschr(wchar_t* text, wchar_t value) {
    return std::wcschr(text, value);
}

extern "C" wchar_t* wsrchr(wchar_t* text, wchar_t value) {
    return std::wcsrchr(text, value);
}

extern "C" int xdr_void() {
    return 1;
}

extern "C" int xtop_conf_is_PDM_allowed() {
    return 1;
}

extern "C" int xtop_conf_is_PDM_enabled() {
    return 1;
}

extern "C" int xtop_conf_is_in_observer_mode() {
    return 0;
}

extern "C" int xtop_conf_is_in_presenter_mode() {
    return 0;
}

extern "C" int xtop_conf_is_starting_as_observer() {
    return 0;
}

struct ProLogEventType {
public:
    __declspec(noinline) void* Area();
    ProLogEventType& operator=(ProLogEventType&& other);
    ProLogEventType& operator=(const ProLogEventType& other);

private:
    void* area;
    volatile int nextId;

    int GetNewId();
};

void* ProLogEventType::Area() {
    return area;
}

int ProLogEventType::GetNewId() {
    int id = nextId;
    ++id;
    nextId = id;
    return id;
}

ProLogEventType& ProLogEventType::operator=(ProLogEventType&& other) {
    area = other.area;
    nextId = other.nextId;
    return *this;
}

ProLogEventType& ProLogEventType::operator=(const ProLogEventType& other) {
    std::memcpy(this, &other, sizeof(*this));
    return *this;
}

class Subject {
public:
    Subject& operator=(const Subject& other);

private:
    void* vptr;
    void* value;
};

Subject& Subject::operator=(const Subject& other) {
    value = other.value;
    return *this;
}

class ProLogEvent {
public:
    void* Area();

private:
    ProLogEventType* type;
};

void* ProLogEvent::Area() {
    return type->Area();
}

enum CsvDelimiter {
    CsvDelimiterOne = 1,
    CsvDelimiterTwo = 2,
    CsvDelimiterThree = 3
};

class CsvReader {
private:
    unsigned char reserved[0x14];
    unsigned int numRows;
    unsigned char reserved2[0x10];
    unsigned int numColumns;
    unsigned char reserved3[0x1008];
    unsigned int attributes;

public:
    unsigned int GetNumColumns() const;
    unsigned int GetNumRows() const;
    void SetDelimiter(CsvDelimiter delimiter);

private:
    static bool IsComma(wchar_t value);
    static bool IsCr(wchar_t value);
    static bool IsLf(wchar_t value);
    static bool IsTab(wchar_t value);
    void SetAttr(unsigned int value);
    bool IsAttr(unsigned int value) const;
};

unsigned int CsvReader::GetNumColumns() const {
    return numColumns;
}

unsigned int CsvReader::GetNumRows() const {
    return numRows / numColumns;
}

void CsvReader::SetDelimiter(CsvDelimiter delimiter) {
    if (delimiter == CsvDelimiterOne) {
        attributes |= 4;
        attributes &= ~8u;
        return;
    }

    if (delimiter == CsvDelimiterTwo) {
        attributes |= 8;
        attributes &= ~4u;
        return;
    }

    if (delimiter == CsvDelimiterThree) {
        attributes |= 12;
    }
}

bool CsvReader::IsComma(wchar_t value) {
    return value == L',';
}

bool CsvReader::IsCr(wchar_t value) {
    return value == L'\r';
}

bool CsvReader::IsLf(wchar_t value) {
    return value == L'\n';
}

bool CsvReader::IsTab(wchar_t value) {
    return value == L'\t';
}

void CsvReader::SetAttr(unsigned int value) {
    attributes |= value;
}

bool CsvReader::IsAttr(unsigned int value) const {
    return (attributes & value) != 0;
}

struct IEnumWbemClassObject;

class CWMIConnector {
public:
    void SetQueryString(const char* value);

private:
    const char* queryString;
    unsigned char reserved[8];
    IEnumWbemClassObject* wbemClassObject;

    IEnumWbemClassObject* GetWbemClassObjectPointer() const;
};

void CWMIConnector::SetQueryString(const char* value) {
    queryString = value;
}

IEnumWbemClassObject* CWMIConnector::GetWbemClassObjectPointer() const {
    return wbemClassObject;
}

namespace ct {
class RefCntObj {
public:
    bool IsShareable() const;
    bool IsShared() const;

protected:
    unsigned char reserved[8];
    int shared;
    bool shareable;
    bool rcOff;

    bool IsRCOff() const;
};

bool RefCntObj::IsShareable() const {
    return shareable;
}

bool RefCntObj::IsShared() const {
    return shared > 1;
}

bool RefCntObj::IsRCOff() const {
    return rcOff;
}
}

class CriticalEventLoggerManager {
public:
    CriticalEventLoggerManager& operator=(CriticalEventLoggerManager&&);
    CriticalEventLoggerManager& operator=(const CriticalEventLoggerManager&);
};

CriticalEventLoggerManager& CriticalEventLoggerManager::operator=(CriticalEventLoggerManager&&) {
    return *this;
}

CriticalEventLoggerManager& CriticalEventLoggerManager::operator=(const CriticalEventLoggerManager&) {
    return *this;
}

struct HtmlTree {
    void* opaque;
    HtmlTree* parent;
    unsigned char reserved[0x38];
    unsigned int retainCount;
};

extern "C" HtmlTree* html_tree_parent(HtmlTree* tree) {
    return tree ? tree->parent : nullptr;
}

extern "C" void html_tree_retain(HtmlTree* tree) {
    ++tree->retainCount;
}

struct ResourceDllInfo {
    const char* filename;
};

extern "C" const char* resource_dll_filename(ResourceDllInfo* info) {
    return info ? info->filename : nullptr;
}

struct HBITMAP__;
struct POleBitmapHND_st {
    unsigned char reserved[8];
    HBITMAP__* bitmap;
};

HBITMAP__* POleBitmapGetHBitmap(POleBitmapHND_st* bitmap) {
    return bitmap ? bitmap->bitmap : nullptr;
}

struct POleBitmapDC {
    void* dc;
};

extern "C" void* POleBitmapGetDC(POleBitmapDC* bitmap) {
    return bitmap ? bitmap->dc : nullptr;
}

extern "C" void pfaloc_txnhint_set_accdownload(unsigned int* hint) {
    *hint = 11;
}

extern "C" void pfaloc_txnhint_set_batchopend(unsigned int* hint) {
    *hint = 10;
}

extern "C" void pfaloc_txnhint_set_batchopstart(unsigned int* hint, const void* value) {
    hint[0] = 9;
    reinterpret_cast<const void**>(hint)[1] = value;
}

extern "C" void pfaloc_txnhint_set_broad_search(unsigned int* hint) {
    *hint = 18;
}

extern "C" void pfaloc_txnhint_set_copy_associates(unsigned int* hint, const void* second,
                                                    const void* third, unsigned int fourth) {
    hint[0] = 13;
    *reinterpret_cast<unsigned int*>(reinterpret_cast<unsigned char*>(hint) + 8) = fourth;
    reinterpret_cast<const void**>(hint)[2] = second;
    reinterpret_cast<const void**>(hint)[3] = third;
}

extern "C" void pfaloc_txnhint_set_fast_retrieval(unsigned int* hint) {
    *hint = 20;
}

extern "C" void pfaloc_txnhint_set_file(unsigned int* hint, const void* value) {
    hint[0] = 2;
    reinterpret_cast<const void**>(hint)[1] = value;
}

extern "C" void pfaloc_txnhint_set_min_struct_retr(unsigned int* hint) {
    *hint = 21;
}

extern "C" void pfaloc_txnhint_set_mode(unsigned int* hint, unsigned int value) {
    hint[0] = 0;
    hint[2] = value;
}

extern "C" void pfaloc_txnhint_set_overconf(unsigned int* hint, const void* value) {
    hint[0] = 5;
    reinterpret_cast<const void**>(hint)[1] = value;
}

extern "C" void pfaloc_txnhint_set_retrmode(unsigned int* hint, unsigned int value) {
    hint[0] = 6;
    hint[2] = value;
}

extern "C" void pfaloc_txnhint_set_save_copy(unsigned int* hint, const void* file, const void* copy) {
    hint[0] = 19;
    reinterpret_cast<const void**>(hint)[1] = file;
    reinterpret_cast<const void**>(hint)[2] = copy;
}

extern "C" void pfaloc_txnhint_set_second(unsigned int* hint) {
    *hint = 3;
}

extern "C" void pfaloc_txnhint_set_update_pdm_state(unsigned int* hint, const void* value) {
    hint[0] = 14;
    reinterpret_cast<const void**>(hint)[1] = value;
}
