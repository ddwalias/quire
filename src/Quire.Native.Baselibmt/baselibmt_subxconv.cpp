#define _CRT_SECURE_NO_WARNINGS
#include <streambuf>
#include <memory>
#include <string>
#include <map>
#include <vector>
#include <algorithm>
#include <cstring>
#include <winsock2.h>
#include <mbstring.h>
#include <ostream>
namespace std { class _Facet_base; }
#define NOMINMAX
#include <Windows.h>
#include <sys/timeb.h>

template std::basic_string<char>::size_type std::basic_string<char>::size() const noexcept;
template<class T> int btkMemCmp(const T* left, const T* right, std::size_t count) { return std::memcmp(left, right, count * sizeof(T)); }
template<class T> T* btkMemCopy(T* destination, const T* source, std::size_t count) { return static_cast<T*>(std::memcpy(destination, source, count * sizeof(T))); }
template<class T> T* btkMemMove(T* destination, const T* source, std::size_t count) { return static_cast<T*>(std::memmove(destination, source, count * sizeof(T))); }
using BaselibStringTree = std::_Tree<std::_Tmap_traits<std::string, std::string, std::less<std::string>, std::allocator<std::pair<const std::string, std::string>>, false>>;
using BaselibStringTreePair = std::pair<const std::string, std::string>;
using BaselibStringTreeNode = std::_Tree_node<BaselibStringTreePair, void*>;
using BaselibStringTreeNodeType = std::_Tree_node<BaselibStringTreePair, void*>;
using BaselibStringTreeValue = std::_Tree_val<std::_Tree_simple_types<BaselibStringTreePair>>;
using BaselibStringValue = std::_String_val<std::_Simple_types<char>>;
template std::size_t BaselibStringTree::size() const noexcept;
template int std::_Narrow_char_traits<char, int>::eof() noexcept;
template char std::_Narrow_char_traits<char, int>::to_char_type(int) noexcept;
template int std::_Narrow_char_traits<char, int>::to_int_type(char) noexcept;
template void std::_Narrow_char_traits<char, int>::assign(char&, const char&) noexcept;
template bool std::_Narrow_char_traits<char, int>::eq(char, char) noexcept;
template bool std::_Narrow_char_traits<char, int>::eq_int_type(int, int) noexcept;
template char* std::pointer_traits<char*>::pointer_to(char&) noexcept;
template std::allocator<char> std::_Default_allocator_traits<std::allocator<char>>::select_on_container_copy_construction(const std::allocator<char>&);

class BtkSubXConv {
public:
    int rc;

    BtkSubXConv();
    void Cleanup() const;
    bool Is2BIG() const;
    bool IsRawOp() const;
    bool Prepare() const;
    void Set2BIG();
    bool Succeeded() const;
};

enum BtkErrorT {};
enum BtkTypeT {};
enum ResponseCheckType {};
enum btkIORC {};

class btkOStream;

class btkOStream {
public:
    std::basic_streambuf<char>* GetOStreamBuf();
private:
    virtual ~btkOStream();
    char reserved[8];
    std::basic_streambuf<char>* outputBuffer;
};

class btkObject {
public:
    virtual btkObject* Clone() const;
    virtual BtkErrorT SerializeTo(btkOStream*) const;
    int GetError() const;
    bool IsError() const;
protected:
    virtual void Recycle();
    void ClearError();
    void SetError(int);
    btkObject& operator=(btkObject const&);
private:
    bool operator==(btkObject const&) const;
    char reserved[4];
    int error;
};

enum errstatus {};

class btkMappedRegion {
public:
    btkMappedRegion();
    ~btkMappedRegion();
    void* Base() const;
    unsigned __int64 Length() const;
    BtkErrorT Invalidate() const;
private:
    btkMappedRegion(const btkMappedRegion&);
    btkMappedRegion& operator=(const btkMappedRegion&);
    bool operator==(btkMappedRegion const&) const;
    void* base;
    unsigned __int64 length;
};

class btkMemMapping {
public:
    static BtkErrorT InvalidateRegion(void*, unsigned __int64);
    explicit operator bool() const;
    bool operator!() const;
    operator void*() const;
private:
    void* handle;
    btkMemMapping(const btkMemMapping&);
    btkMemMapping& operator=(btkMemMapping const&);
    bool operator==(btkMemMapping const&) const;
};

class btkFLock {
public:
    void* operator new(std::size_t);
    class ScopeGuard {
    public:
        void SetLocked(btkFLock&);
        void SetLocked(btkFLock*);
        void Detach();
    private:
        void* value;
    };
    explicit operator bool() const;
    bool operator!() const;
    bool DoesOwnHandle() const;
    void GrantHandleOwnership(bool);
private:
    static BtkErrorT MapRC(unsigned long);
    void* handle;
    char reserved[20];
    bool ownsHandle;
};

class btkFile {
public:
    class AutoCloser {
    public:
        void SetOpen(btkFile&);
        void SetOpen(btkFile*);
        void Detach();
    private:
        void* value;
    };
    explicit operator bool() const;
    bool operator!() const;
    operator void*() const;
private:
    void* handle;
};

class btkMutex {
public:
    void* operator new(std::size_t);
    explicit operator bool() const;
    bool operator!() const;
    operator void*() const;
private:
    static BtkErrorT MapRC(unsigned long);
    static BtkErrorT MapRC();
    void* handle;
};

class btkSemaphore {
public:
    void* operator new(std::size_t);
    explicit operator bool() const;
    bool operator!() const;
    operator void*() const;
    BtkErrorT QueryValue(unsigned int*);
private:
    static BtkErrorT MapRC(unsigned long);
    static BtkErrorT MapRC();
    void* handle;
};

class btkShMem {
public:
    explicit operator bool() const;
    bool operator!() const;
    operator void*() const;
private:
    void* handle;
};

struct _RTL_CRITICAL_SECTION;

struct thrMutexNative {
    void Lock();
    void Unlock();
};

class btkSpinLock {
public:
    void* operator new(std::size_t);
    explicit operator bool() const;
    bool operator!() const;
    bool DoesOwnHandle() const;
    operator _RTL_CRITICAL_SECTION*() const;
    void GrantHandleOwnership(bool);
private:
    void* handle;
    char reserved[8];
    bool ownsHandle;
};

class btkThrEvent {
public:
    void* operator new(std::size_t);
    explicit operator bool() const;
    bool operator!() const;
    operator void*() const;
private:
    static BtkErrorT MapRC(unsigned long);
    static BtkErrorT MapRC();
    void* handle;
};

class btkString {
public:
    operator char const*() const;
    bool IsEmpty() const;
    unsigned __int64 GetSize() const;
    bool StartsWith(char) const;
private:
    char const* data;
};

class btkWString {
public:
    operator wchar_t const*() const;
    unsigned __int64 GetSize() const;
    bool StartsWith(wchar_t) const;
private:
    wchar_t const* data;
};

class btkWZString {
public:
    operator wchar_t const*() const;
    bool IsNull() const;
    unsigned __int64 GetSize() const;
private:
    void swap(btkWZString&);
    wchar_t const* data;
};

class btkZString {
public:
    operator char const*() const;
    bool IsNull() const;
    bool IsEmpty() const;
    unsigned __int64 GetSize() const;
private:
    void swap(btkZString&);
    char const* data;
};

class btkTime {
public:
    operator __int64() const;
private:
    __int64 value;
};

class btkTimeval {
public:
    btkTimeval();
    btkTimeval(const btkTimeval& other);
    long sec() const;
    void FromDouble(double);
    double ToDouble() const;
    void GetTimeOfDay();
    bool IsInfinite() const;
    long mksec() const;
    long msec() const;
    long nsec() const;
    btkTimeval& operator=(const btkTimeval&);
    btkTimeval& operator=(int);
    btkTimeval& operator=(long);
    struct timeval* operator&();
    const struct timeval* operator&() const;
    friend bool operator==(const btkTimeval&, const btkTimeval&);
    friend bool operator==(const btkTimeval&, int);
    friend bool operator==(int, const btkTimeval&);
    friend bool operator!=(const btkTimeval&, int);
private:
    long usecs() const;
    long seconds;
    int reserved;
};

btkTimeval::btkTimeval(const btkTimeval& other) {
    *reinterpret_cast<unsigned __int64*>(this) = *reinterpret_cast<const unsigned __int64*>(std::addressof(other));
}

// The Windows layout is 28 bytes; the three parts copy as 16, 8 and 4 bytes, as in the original.
struct sockaddr_in6 {
    char head[16];
    char middle[8];
    int tail;
};

struct DIRLIST {
    char reserved[0x2c];
    char name[1];
};

class btkIPAddressFactory {
protected:
    virtual bool GetNextHostName(btkString&);
    virtual bool GetNextIPAddress(btkString&);
    virtual bool GetNextSockAddress(sockaddr_in6&);
};

class btkFSPath {
public:
    bool HasHost() const;
    bool HasTail() const;
    bool HasVolume() const;
    bool IsAbsolute() const;
    bool IsRoot() const;
    bool IsEmpty() const;
    bool IsDenormalized() const;
private:
    bool ParseOpaque(void*, wchar_t*, wchar_t const*, wchar_t const*);
    bool ParseOpaque(void*, wchar_t*, wchar_t const*, char const*);
    char reserved[16];
    unsigned short hostFlags;
    unsigned short volumeFlags;
    unsigned short absoluteFlags;
    unsigned short rootFlags;
    int tail;
    int size;
    int denormalized;
};

class elogStream {
public:
    void Disable();
    void Enable(void (*callback)(char const*));
private:
    unsigned char enabled;
    char reserved[7];
    void (*callback)(char const*);
};

class btkCSBuf {
public:
    bool IsEmpty() const;
    bool IsNull() const;
private:
    char const* data;
};

class btkWSBuf {
public:
    bool IsEmpty() const;
    bool IsNull() const;
private:
    wchar_t const* data;
};

class btkIOSerializer;
struct btkSerializerVTable {
    char reserved0[0x28];
    unsigned __int64 (__fastcall* sizeOfChar)(btkIOSerializer*, char);
    char reserved1[0x10];
    unsigned __int64 (__fastcall* sizeOfSignedChar)(btkIOSerializer*, signed char);
    char reserved2[0x10];
    unsigned __int64 (__fastcall* sizeOfShort)(btkIOSerializer*, short);
    char reserved3[0x10];
    unsigned __int64 (__fastcall* sizeOfInt)(btkIOSerializer*, int);
    char reserved4[0x10];
    unsigned __int64 (__fastcall* sizeOfLongLong)(btkIOSerializer*, __int64);
    char reserved5[0x10];
    unsigned __int64 (__fastcall* sizeOfDouble)(btkIOSerializer*, double);
    char reserved6[0x10];
    unsigned __int64 (__fastcall* sizeOfCString)(btkIOSerializer*, char const*);
};

class btkIOSerializer {
public:
    unsigned __int64 SizeOf(signed char);
    unsigned __int64 SizeOf(char);
    unsigned __int64 SizeOf(short);
    unsigned __int64 SizeOf(int);
    unsigned __int64 SizeOf(double);
    unsigned __int64 SizeOf(char const*);
    unsigned __int64 SizeOf(__int64);
private:
    btkSerializerVTable* vtable;
};

class btkByteSerializer {
protected:
    virtual unsigned __int64 SzByte(signed char);
    virtual unsigned __int64 SzChar(char);
    virtual unsigned __int64 SzDouble(double);
    virtual unsigned __int64 SzInt(int);
    virtual unsigned __int64 SzLong(__int64);
    virtual unsigned __int64 SzShort(short);
};

class btkWStrFunc {
public:
    static int CharLen(wchar_t const*);
    static int CharCmp(wchar_t const*, wchar_t const*);
    static int StrCSpn(wchar_t const*, wchar_t const*);
    static int StrColl(wchar_t const*, wchar_t const*);
    static int StrSpn(wchar_t const*, wchar_t const*);
    static void StrToLower(wchar_t*);
    static void StrToUpper(wchar_t*);
    class MBSConv {
    public:
        int GetSize();
    private:
        char reserved[0x4010];
        int size;
    };
    class StrStreamConv {
    public:
        int GetSize();
    private:
        char reserved[0x6030];
        int size;
    };
};

class btkCheckedMemoryBuffer {
public:
    void setCheckBufSize(int);
protected:
    static int getDefaultCheckBufSize();
private:
    char reserved[4];
    int checkBufSize;
};

class btkMBSFunc {
public:
    virtual int isMBMode();
};

class btkStreamBase {
public:
    virtual ~btkStreamBase();
    virtual bool SetBufSize(unsigned __int64);
    btkIOSerializer* GetSerializer();
    void Use(btkIOSerializer* value);
    unsigned __int64 SizeOf(signed char);
    unsigned __int64 SizeOf(char);
    unsigned __int64 SizeOf(short);
    unsigned __int64 SizeOf(int);
    unsigned __int64 SizeOf(double);
    unsigned __int64 SizeOf(char const*);
    unsigned __int64 SizeOf(__int64);
    bool IsBad();
    bool IsGood();
    bool IsOpen();
    bool IsEof();
    bool operator!();
    void SetFail();
protected:
    virtual void OnUseSerializer(btkIOSerializer*);
    virtual void SetState(int);
    void ClearState(int);
    void CheckIORC(btkIORC);
private:
    char reserved[8];
    btkIOSerializer* serializer;
    bool isOpen;
    char reserved1[3];
    union {
        unsigned char isEof;
        unsigned int status;
    };
};

struct DefaultHandleCloser {};
struct PsHandleCloser {};
struct btkStdAllocatorBase { static void Free(void*); };
struct btkStrAllocatorBase { static void Free(void*); };
struct btkSysAllocatorBase { static void Free(void*); static void* ReAlloc(void*, std::size_t); };
template<class T> struct FreeByCxxArrDelete {};
template<class T> struct FreeByCxxDelete {};
template<class T> struct FreeByRCRelease {};
template<class T> struct FreeZStringArray {};
struct _SECURITY_DESCRIPTOR;
struct LogStackAnchorT;

template<class Closer, class Handle>
class btkAutoHandle {
public:
    btkAutoHandle() : handle(reinterpret_cast<Handle>(-1)) {}
    explicit btkAutoHandle(Handle value) : handle(value) {}
    Handle Value() const { return handle; }
    Handle* operator&() { return &handle; }
    bool operator==(Handle value) const { return handle == value; }
    operator Handle() const;
private:
    Handle handle;
};

template<class T, class Deleter>
class btkAutoPtr {
public:
    btkAutoPtr() : value(nullptr) {}
    explicit btkAutoPtr(T* pointer) : value(pointer) {}
    btkAutoPtr(btkAutoPtr&& other) {
        T* pointer = other.value;
        other.value = nullptr;
        value = pointer;
    }
    T* Value() const { return value; }
    T* Release() {
        T* pointer = value;
        value = nullptr;
        return pointer;
    }
    T** operator&() { return &value; }
    typename std::add_lvalue_reference<T>::type operator*() const {
        if constexpr (std::is_void_v<T>) {
            return;
        } else {
            return *value;
        }
    }
    T* operator->() const { return value; }
    bool operator==(const T* pointer) const { return value == pointer; }
    bool operator!=(T* pointer) { return value != pointer; }
    btkAutoPtr& operator=(T* pointer) {
        value = pointer;
        return *this;
    }
    btkAutoPtr& operator=(btkAutoPtr&& other) {
        T* pointer = other.value;
        other.value = nullptr;
        value = pointer;
        return *this;
    }
    operator T*() const;
private:
    T* value;
};

class btkClassXArrayImpl;
class btkRegistryNodeMap;
class btkRegistryDataMap;
class btkMFSEntry;
class xstreambuf;
class btkFSEntryInfo;
class btkImplLogSubStream;
class btkImplLogger;
class btkLogConfig;
class btkNMSRecord;
class btkSocketStream;
class btkEvent;
struct NetAddressT;
class btkSWLabel;
class btkSWVersion;
class thrLocalObject;
class thrMutex;
struct btkLogArea;
struct btkLogTie;
struct thrOnExitFuncReg;
struct thrStartupInfo;
// Element stride 16 in the original's btkXArray<LogOpT> indexing.
struct LogOpT { char reserved[16]; };
// Element stride 152 in the original's btkXArray<btkNMSServiceInfo> indexing.
struct btkNMSServiceInfo { char reserved[152]; };
// Element stride 48 in the original's btkXArray<ftpEntry> indexing.
struct ftpEntry { char reserved[48]; };
namespace httpOtherHeaders { struct OtherHeader; }
class btkEventProcessor {
public:
    class Event {
    public:
        btkEvent* GetEvent();
        void SetEvent(btkEvent* value);
    protected:
        virtual bool OnSignaled();
        virtual bool OnTimeout();
    private:
        btkEvent* event;
    };
};
template<class T> class btkXArray;
template<class T> class btkClassXArray;

class btkPropertyMap {
public:
    class MapPropField;
    virtual unsigned __int64 Count() const;
private:
    btkPropertyMap& operator=(btkPropertyMap const&);
    char reserved[28];
    unsigned int count;
};

class btkFSList {
public:
    unsigned int GetSize() const;
    bool IsEmpty() const;
private:
    char reserved[36];
    unsigned int size;
};
class btkMapIterImpl;
class btkDatagramSocket;
class btkRegistryUnixNode;
// A four-byte value in the original (one 32-bit move per copy).
struct intStruct { char reserved[4]; };
enum LogLevelT {};
class btkQueueIterImpl;
class btkQueueImpl {
protected:
    unsigned int _GetSize() const;
    bool _IsEmpty() const;
    virtual void _FreeAllElems();
private:
    char reserved[28];
    unsigned int size;
};
template<class Key, class Value>
class btkPair {
public:
    btkPair(Key const& keyValue, Value const& valueValue) : key(keyValue), value(valueValue) {}
    Key key;
    Value value;
};

template<class Key, class Value, class ArrayImpl, class IterImpl>
class btkMapBase {
public:
    btkPair<Key, Value>* GetDataPtr() const;
    unsigned int GetSize() const;
    bool IsEmpty() const;
    Key& GetKeyByIndex(unsigned int) const;
private:
    char reserved[8];
    btkPair<Key, Value>* data;
    char reserved2[4];
    unsigned int size;
};

class btkImplLogger { public: struct LogOp; private: btkImplLogger& operator=(btkImplLogger const&); };
// Element stride 24 in the original's btkXArray<LogOp> indexing; the other members are not modeled here.
struct btkImplLogger::LogOp { char reserved[24]; };

template std::vector<btkImplLogger*>::pointer std::vector<btkImplLogger*>::_Unchecked_end() noexcept;
template std::vector<btkImplLogger*>::pointer std::vector<btkImplLogger*>::_Unchecked_begin() noexcept;

template<class T, class ArrayImpl, class IterImpl>
class btkXArrayBase {
public:
    T* GetDataPtr() const;
    unsigned int GetSize() const;
    bool IsEmpty() const;
    T& operator[](unsigned int index) const;
private:
    char reserved[8];
    T* data;
    char reserved2[4];
    unsigned int size;
};

class btkAlwaysEvent;
class btkAppEvent;
class btkMOEvent;
class btkNetAsyncRequest;
class btkSelectEvent;
class btkWaitpidEvent;

class btkBaseEvent {
protected:
    void SetSignaled(bool);
    bool IsSignaled();
    virtual btkAlwaysEvent* GetAlwaysEvent();
    virtual btkAppEvent* GetAppEvent();
    virtual btkMOEvent* GetMOEvent();
    virtual btkSelectEvent* GetSelectEvent();
    virtual btkWaitpidEvent* GetWaitpidEvent();
private:
    bool signaled;
};

class btkAlwaysEvent : public btkBaseEvent {
protected:
    virtual btkAlwaysEvent* GetAlwaysEvent();
};

class btkAppEvent : public btkBaseEvent {
private:
    virtual btkAppEvent* GetAppEvent();
};

class btkMOEvent : public btkBaseEvent {
public:
    void* GetHANDLE();
protected:
    virtual btkMOEvent* GetMOEvent();
private:
    void* handle;
};

class btkSelectEvent {
public:
    unsigned __int64 GetFILEDESCR();
protected:
    virtual btkSelectEvent* GetSelectEvent();
private:
    char reserved[8];
    void* fileDescr;
};

class thrGuard {
public:
    virtual void OnIdle();
private:
    char reserved[0x2c];
    __int64 idleInterval;
};

class btkMemDir {
public:
    btkXArray<btkMFSEntry*>* GetContents() const;
private:
    virtual btkMemDir* GetDir();
    char reserved[48];
    btkXArray<btkMFSEntry*>* contents;
};

class btkMemFile {
private:
    virtual btkMemFile* GetFile();
};

class btkFSEntryInfo {
public:
    bool IsInit() const;
    void Uninit();
    __int64 GetFileSize() const;
    btkTime GetModTime() const;
    virtual bool IsSymbolicLink();
private:
    virtual btkFSEntryInfo* GetFSEntryInfo();
    char reserved[48];
    btkTime modTime;
    bool isFile;
    bool symbolicLink;
    char reserved1[6];
    __int64 fileSize;
    bool initialized;
};

class btkPipeEvent {
private:
    virtual void* GetInfo();
};

class btkMemDir;
class btkMemFile;
class btkMemFSys;

class btkMFSEntry {
public:
    virtual btkMemDir* GetDir();
    virtual btkMemFile* GetFile();
    btkMemFSys* GetFileSys();
    char const* GetName() const;
    btkMemDir* GetParent() const;
    bool IsDir() const;
private:
    bool isDir;
    char reserved1[7];
    char const* name;
    btkMemFSys* fileSys;
    btkMemDir* parent;
};

class btkAcceptSocket;
class btkServerSocket {
public:
    btkAcceptSocket* GetAcceptSocket() const;
    bool IsOpen();
private:
    char reserved[16];
    btkAcceptSocket* acceptSocket;
};

class IStdSBuf {
public:
    void* fd();
private:
    virtual void NativeLayout() = 0;
    char reserved[8];
    void* descriptor;
};

class btkFileBuf {
public:
    void* fd() const;
private:
    virtual void NativeLayout() = 0;
    char reserved[96];
    void* descriptor;
};

class btkIPipeSBuf {
public:
    void* fd();
    bool is_opened() const;
    bool is_timeout();
    btkTimeval get_timeout();
    void set_timeout(btkTimeval);
private:
    virtual void NativeLayout() = 0;
    char reserved[8];
    void* descriptor;
    bool opened;
    char reserved1[3];
    btkTimeval timeoutValue;
    bool timeout;
};

class btkOPipeSBuf {
public:
    bool is_opened() const;
private:
    virtual void NativeLayout() = 0;
    char reserved[16];
    bool opened;
};

class btkMemoryControlOStreamBuf {
public:
    int getLength();
private:
    virtual void NativeLayout() = 0;
    char reserved[20];
    int length;
};

class btkSocketStreamBuf {
public:
    bool is_itimeout();
    errstatus GetError();
private:
    virtual void NativeLayout() = 0;
    char reserved[0x18];
    struct ErrorData {
        char reserved[0x18];
        errstatus error;
    };
    ErrorData* errorData;
    __int64 timeoutValue;
    bool timeout;
};

class btkFSEntry {
public:
    virtual bool IsSymbolicLink();
    bool IsEmpty() const;
    bool IsAbsolute() const;
private:
    virtual btkFSEntryInfo* GetFSEntryInfo();
    char reserved[28];
    unsigned short absoluteFlags;
    char reserved1[6];
    int size;
};

class btkPrivateStorage {
public:
    struct BlobT;
    struct CryptorT;
    static btkPrivateStorage* Instance(btkPrivateStorage**, char const*, CryptorT*);
};

namespace btkRefCountable {
template<class T>
class Ptr {
public:
    Ptr(Ptr&& other) {
        T* pointer = other.value;
        other.value = nullptr;
        value = pointer;
    }
    T* operator->() const { return value; }
    T* Value() const { return value; }
private:
    T* value;
};
}

class WinRegPvtStorageImpl {
public:
    virtual btkPrivateStorage* ResetCryptor(btkPrivateStorage::CryptorT*);
    virtual BtkErrorT Create(wchar_t const*, bool);
};

class btkMTSession {
public:
    bool IsFinished();
private:
    char reserved[0x78];
    bool finished;
};

class btkImplLogStream {
public:
    virtual bool MuteLoggersAreSuppressed() const;
    virtual LogLevelT GetVerboseLevel() const;
private:
    char reserved[0x62];
    bool muted;
    char reserved1[0x25];
    LogLevelT verboseLevel;
};

class btkIMPStreamBuf {
protected:
    virtual int overflow(int);
};

class btkLogger {
public:
    char const* GetFullId() const;
    char const* GetFullParentId() const;
    char const* GetId() const;
private:
    btkLogger& operator=(btkLogger const&);
    char reserved[16];
    char const* fullParentId;
    char const* fullId;
    unsigned int idOffset;
};

class thrThread;
using thrThreadCallback = void(__cdecl*)(thrThread*);
using thrThreadUnhandledCallback = void(__cdecl*)(thrThread*, char*);
class thrThread {
public:
    static unsigned long GetCurrentThreadId();
    void* GetData();
    void SetData(void* value);
    thrThreadCallback GetOnExecute();
    thrThreadCallback SetOnExecute(thrThreadCallback callback);
    thrThreadCallback GetOnTerminate();
    thrThreadCallback SetOnTerminate(thrThreadCallback callback);
    thrThreadUnhandledCallback GetOnUnhandled();
    thrThreadUnhandledCallback SetOnUnhandled(thrThreadUnhandledCallback callback);
protected:
    virtual void OnExecute();
    virtual void OnUnhandled(char* message);
private:
    char reserved[8];
    thrThreadCallback onExecute;
    thrThreadUnhandledCallback onUnhandled;
    thrThreadCallback onTerminate;
    char reserved1[8];
    void* data;
    char reserved2[64];
    void* userExecute;
};

struct thrCondition {
    char reserved[0x28];
    __int64 userCheckOrChange;
};

class btkOPipeStream {
protected:
    virtual void* GetOHandle();
private:
    char reserved[0x28];
    void* outputHandle;
};

class btkIPipeStream {
protected:
    virtual void* GetIHandle();
private:
    char reserved[16];
    void* handle;
};

class btkcStream {
public:
    char const* GetPeerHost();
    int GetPeerPort();
private:
    char const* peerHost;
    int port;
};

class btkSearchPath {
public:
    char* GetSearchPath();
private:
    char* searchPath;
};

class btkAnonymousPipe {
public:
    void* fd();
private:
    void* descriptor;
};

class btkNetAddress {
public:
    int GetPortN() const;
    void SetPortN(int);
private:
    char reserved[8];
    int port;
};

enum btkDNSErr {};
class btkDNSHeader {
public:
    unsigned int GetId() const;
    void SetId(unsigned int);
    char* GetData();
    unsigned __int64 GetHeaderSize();
    btkDNSErr GetOpCode() const;
    int GetResponseCode() const;
    bool IsQuery() const;
    void SetQuery();
private:
    unsigned short id;
    unsigned short flags;
    char reserved[8];
    char data[1];
};

class btkCBuf {
public:
    char* GetData() const;
    int GetSize() const;
    static void MemCpy(char* destination, char const* source, int size);
    static void MemMove(char* destination, char const* source, int size);
private:
    char* data;
};

class btkUBuf {
public:
    void* GetData() const;
    bool IsNull() const;
    bool IsAttached(const btkUBuf&) const;
    int GetSize() const;
    void Swap(btkUBuf&);
protected:
    void Attach(btkUBuf const&);
    void Detach();
private:
    int& bufferSize() const;
    int& numRefs() const;
    void* data;
};

class btkWBuf {
public:
    wchar_t* GetData() const;
    int GetSize() const;
    static void MemCpy(wchar_t* destination, wchar_t const* source, int size);
    static void MemMove(wchar_t* destination, wchar_t const* source, int size);
private:
    wchar_t* data;
};

class btkStreamBufferSize {
public:
    int GetBufferSize();
    virtual bool SetBufferSize(int);
private:
    int size;
};

enum ftpReplyCode_t {};

class btkErrorInfo {
public:
    BtkErrorT GetCode() const;
    void Log() const;
    void LogTo(btkLogger*) const;
    void SetInfo(BtkErrorT, LogLevelT, void*, char const*, ...);
    void SetInfov(BtkErrorT, LogLevelT, void*, char const*, char*);
private:
    char reserved[16];
    BtkErrorT code;
};

class btkMemFSys {
public:
    bool NameIsValid(char const*);
    virtual void OnCreateEntry(btkMFSEntry*);
    virtual void OnRemoveEntry(btkMFSEntry*);
};

class ftpReply {
public:
    bool IsPreliminaryOk();
    bool IsOk();
    bool IsIntermediateOk();
    ftpReplyCode_t GetCode() const;
    btkClassXArray<btkString> const& GetText() const;
private:
    ftpReplyCode_t code;
    char reserved[4];
    char text[8];
};

class btkRegistryKeyBase {
public:
    enum ValueType {};
};

class btkRegistryKey {
public:
    bool IsOpened() const;
    bool IsReadOnly() const;
private:
    char reserved[24];
    void* handle;
};

class btkRegistry {
public:
    btkRegistryKey& GetRootKey();
    bool IsOpened();
    bool IsReadOnly();
private:
    char reserved[24];
    char rootKey[16];
    char reserved1[8];
    void* handle;
};

class btkMemoryArray {
public:
    bool IsOpen();
    bool GetInfo(unsigned int, void*&);
private:
    void* reserved;
    void* openState;
    void** clusters;
    unsigned int count;
};

class ListeningStream {
public:
    bool IsExpired() const;
private:
    char reserved[0x11c];
    bool expired;
};

class btkDNSDomainListFactory {
private:
    bool IsOpen();
    char reserved[0x28];
    void* handle;
};

class _External_Event {
public:
    bool IsCreated();
private:
    void* reserved;
    void* state;
};

class btkRegistryFile {
public:
    bool IsReadOnly();
private:
    char reserved[8];
    void* readOnly;
};

class btkRegistryData {
public:
    int GetLength();
    void* GetBuffer();
    btkRegistryKeyBase::ValueType GetType();
private:
    btkRegistryKeyBase::ValueType type;
    int length;
    void* buffer;
};

class MOHandles {
public:
    int GetSize();
    void** GetHandles();
    int GetIndex(int);
private:
    int size;
    int* indexTable;
    void* handles;
};

struct _WINHTTP_PROXY_INFO;
class btkWinHTTPConnection {
public:
    void* GetHandle() const;
    _WINHTTP_PROXY_INFO* GetAutoProxyInfo() const;
    bool UsesAutoProxy() const;
private:
    void* handle;
    bool usesAutoProxy;
    char reserved[7];
    char proxyInfo[32];
};

enum VersionStyleT {};

class btkSWLabel {
public:
    static const unsigned int F_POINT_RELEASE;
    static const unsigned int F_REVNUM;
    static const unsigned int F_SUBVERSION;
    static const unsigned int F_VERSION;
    int Version() const;
    int PointRelease() const;
    int SubVersion() const;
    int RevNum() const;
    int SpinNum() const;
    VersionStyleT Style() const;
    bool IsDefined() const;
    btkSWVersion VersionInfo() const;
    btkSWLabel& SetVersionInfo(btkSWVersion const&);
private:
    VersionStyleT style;
    int version;
    int pointRelease;
    int subVersion;
    int revNum;
    int spinNum;
};

class btkSWVersion {
public:
    static const unsigned int F_POINT_RELEASE;
    static const unsigned int F_REVNUM;
    static const unsigned int F_SUBVERSION;
    static const unsigned int F_VERSION;
    int Version() const;
    int PointRelease() const;
    int SubVersion() const;
    int RevNum() const;
    int SpinNum() const;
    VersionStyleT Style() const;
    bool IsDefined() const;
private:
    VersionStyleT style;
    int version;
    int pointRelease;
    int subVersion;
    int revNum;
    int spinNum;
};

class btkSWBranch;

class btkXArrayImpl {
public:
    unsigned int _GetSize() const;
    void* _GetDataPtr() const;
private:
    char reserved[8];
    void* data;
    char reserved2[4];
    unsigned int size;
};

btkSelectEvent btkSelectEventVtableAnchor;
thrGuard thrGuardVtableAnchor;

class BlobImplT {
public:
    virtual void const* Data() const;
    virtual unsigned __int64 Size() const;
private:
    char reserved[8];
    void const* data;
    unsigned __int64 size;
};

class btkEvent {
public:
    virtual void* GetInfo();
    virtual int GetKind();
protected:
    virtual bool OnEventSignaled();
    virtual void OnReset();
};

class btkIOSerializer;

class btkStdoutStream {
protected:
    virtual bool OnClose();
};

class btkFileStream {
protected:
    virtual bool OnOpen(char const*, int, btkIOSerializer*);
};

class btkNMSServiceList {
protected:
    virtual bool OnReceiveInfo(btkNMSServiceInfo&);
};

class btkNMSPingProcessor {
public:
    void SetOnWaitCount(int);
protected:
    virtual bool OnWait(int);
private:
    char reserved[56];
    int onWaitCount;
};

class btkNMSServerProxy {
public:
    void UsePortN(unsigned int);
private:
    int reserved;
    unsigned int port;
};

class btkICLStream {
public:
    virtual bool OnWaitTick();
    xstreambuf* GetIXStreamBuf();
    virtual btkTimeval GetITimeout();
    void SetWaitTick(btkTimeval);
private:
    char reserved[8];
    xstreambuf* streamBuf;
    btkTimeval iTimeout;
    char reserved1[4];
    btkTimeval waitTick;
};

class btkMPHeaders {
public:
    struct btkMPHeader;
    unsigned int GetNHeaders() const;
private:
    char reserved[20];
    unsigned int count;
};

struct btkNMSRecordField {
    char const* name;
    char const* value;
};

class btkNMSRecord {
public:
    unsigned int GetNumFields() const;
    char const* GetFieldName(unsigned int index) const;
    char const* GetFieldValue(unsigned int index) const;
    bool IsInternal() const;
    bool IsAssociated() const;
private:
    char reserved[8];
    btkNMSRecordField* fields;
    char reserved1[4];
    unsigned int count;
    char reserved2[32];
    unsigned int internal;
};

class btkSocket {
public:
    int GetPortN() const;
    unsigned __int64 GetSocket() const;
    errstatus GetError() const;
    bool IsOpen();
protected:
    virtual void OnAllocSocket(NetAddressT*);
    virtual void OnFreeSocket();
private:
    unsigned __int64 socket;
    char reserved2[4];
    int port;
    errstatus error;
};

struct btkDNSMessage {
public:
    static void Free(btkDNSMessage*);
    unsigned __int64 GetDataSize();
    unsigned __int64 GetBufSize();
    char* GetDataBuf();
    bool IsEmpty();
    void SetDataSize(unsigned __int64 value);
private:
    unsigned __int64 bufSize;
    unsigned __int64 dataSize;
    char reserved[12];
    char data[1];
};

class btkUniIdCtx {
public:
    void* operator new(std::size_t);
};

class btkIStream {
public:
    std::basic_streambuf<char>* GetIStreamBuf();
private:
    char reserved[8];
    std::basic_streambuf<char>* streambuf;
};

class btkMBStrFunc {
public:
    static void StrToLower(char*);
    static void StrToUpper(char*);
    class PrintfConv {
    public:
        ~PrintfConv();
        char const* GetResult();
    };
    class IstreamConv {
    public:
        char const* GetResult();
    private:
        char reserved[8];
        char const* result;
    };
    class StrStreamConv {
    public:
        int GetSize();
    private:
        char reserved[0x2018];
        int size;
    };
    class WSConv {
    public:
        int GetSize();
    private:
        char reserved[0x2010];
        int size;
    };
};

extern "C" __declspec(dllimport) std::size_t btk_mbscspn(char const*, char const*);
extern "C" __declspec(dllimport) void btk_mbslwr(char*);
extern "C" __declspec(dllimport) std::size_t btk_mbsspn(char const*, char const*);
extern "C" __declspec(dllimport) void btk_mbsupr(char*);
extern "C" __declspec(dllimport) int btk_strcasecoll(char const*, char const*);
extern "C" __declspec(dllimport) int btk_wcscoll(wchar_t const*, wchar_t const*);
extern "C" __declspec(dllimport) int btk_strlwr(char*);
extern "C" __declspec(dllimport) int btk_strupr(char*);
extern "C" __declspec(dllimport) void* btkSysAlloc(std::size_t);
extern "C" __declspec(dllimport) char* btkStrAlloc(std::size_t);
extern "C" __declspec(dllimport) void btkSysFree(void*);
extern "C" __declspec(dllimport) void* btkSysReAlloc(void*, std::size_t);
extern "C" __declspec(dllimport) void btkFree(void*);
extern "C" __declspec(dllimport) BOOL win32CopyFileA(LPCSTR, LPCSTR, BOOL);
extern "C" __declspec(dllimport) BOOL win32CopyFileExA(LPCSTR, LPCSTR, LPPROGRESS_ROUTINE, LPVOID, LPBOOL, DWORD);
extern "C" __declspec(dllimport) BOOL win32CreateDirectoryA(LPCSTR, LPSECURITY_ATTRIBUTES);
extern "C" __declspec(dllimport) BOOL win32CreateDirectoryExA(LPCSTR, LPCSTR, LPSECURITY_ATTRIBUTES);
extern "C" __declspec(dllimport) HANDLE win32CreateFileA(LPCSTR, DWORD, DWORD, LPSECURITY_ATTRIBUTES, DWORD, DWORD, HANDLE);
extern "C" __declspec(dllimport) BOOL win32DeleteFileA(LPCSTR);
extern "C" __declspec(dllimport) DWORD win32ExpandEnvironmentStringsA(LPCSTR, LPSTR, DWORD);
extern "C" __declspec(dllimport) HANDLE win32FindFirstFileA(LPCSTR, LPWIN32_FIND_DATAA);
extern "C" __declspec(dllimport) BOOL win32FindNextFileA(HANDLE, LPWIN32_FIND_DATAA);
extern "C" __declspec(dllimport) BOOL win32GetComputerNameA(LPSTR, LPDWORD);
extern "C" __declspec(dllimport) DWORD win32GetCurrentDirectoryA(DWORD, LPSTR);
extern "C" __declspec(dllimport) DWORD win32GetFileAttributesA(LPCSTR);
extern "C" __declspec(dllimport) DWORD win32GetFullPathNameA(LPCSTR, DWORD, LPSTR, LPSTR*);
extern "C" __declspec(dllimport) UINT win32GetTempFileNameA(LPCSTR, LPCSTR, UINT, LPSTR);
extern "C" __declspec(dllimport) BOOL win32MoveFileA(LPCSTR, LPCSTR);
extern "C" __declspec(dllimport) BOOL win32MoveFileExA(LPCSTR, LPCSTR, DWORD);
extern "C" __declspec(dllimport) LSTATUS win32RegConnectRegistryA(LPCSTR, HKEY, PHKEY);
extern "C" __declspec(dllimport) LSTATUS win32RegCreateKeyExA(HKEY, LPCSTR, DWORD, LPSTR, DWORD, REGSAM, const LPSECURITY_ATTRIBUTES, PHKEY, LPDWORD);
extern "C" __declspec(dllimport) LSTATUS win32RegDeleteKeyA(HKEY, LPCSTR);
extern "C" __declspec(dllimport) LSTATUS win32RegDeleteValueA(HKEY, LPCSTR);
extern "C" __declspec(dllimport) LSTATUS win32RegEnumKeyExA(HKEY, DWORD, LPSTR, LPDWORD, LPDWORD, LPSTR, LPDWORD, PFILETIME);
extern "C" __declspec(dllimport) LSTATUS win32RegEnumValueA(HKEY, DWORD, LPSTR, LPDWORD, LPDWORD, LPDWORD, LPBYTE, LPDWORD);
extern "C" __declspec(dllimport) LSTATUS win32RegOpenKeyA(HKEY, LPCSTR, PHKEY);
extern "C" __declspec(dllimport) LSTATUS win32RegOpenKeyExA(HKEY, LPCSTR, DWORD, REGSAM, PHKEY);
extern "C" __declspec(dllimport) LSTATUS win32RegQueryValueExA(HKEY, LPCSTR, LPDWORD, LPDWORD, LPBYTE, LPDWORD);
extern "C" __declspec(dllimport) LSTATUS win32RegSetValueExA(HKEY, LPCSTR, DWORD, DWORD, const BYTE*, DWORD);
extern "C" __declspec(dllimport) BOOL win32RemoveDirectoryA(LPCSTR);
extern "C" __declspec(dllimport) BOOL win32SetCurrentDirectoryA(LPCSTR);
extern "C" __declspec(dllimport) BOOL win32SetFileAttributesA(LPCSTR, DWORD);
extern "C" __declspec(dllimport) BOOL win32SetVolumeLabelA(LPCSTR, LPCSTR);

class btkLogStream {
public:
    virtual int GetLogCount();
private:
    btkLogStream& operator=(btkLogStream const&);
};

class btkFileLogStream {
public:
    virtual char const* GetFullBaseName() const;
    virtual int GetLogCount();
private:
    char reserved[0x100];
    char const* fullBaseName;
    char reserved1[12];
    int logCount;
};

class btkRegistryUnixNode {
public:
    virtual long GetMSWindowsError() const;
    virtual bool NeedsDelete() const;
    virtual bool GetNSubkeys(int&);
    virtual bool GetNValues(int&);
    virtual btkRegistryNodeMap* GetKeyMapRef() const;
    virtual btkRegistryDataMap* GetValueMapRef() const;
private:
    struct MapStorage {
        char reserved[20];
        int count;
        char remaining[32];
    };
    char reserved[8];
    MapStorage keyMap;
    MapStorage valueMap;
};

enum UniIdTypeT {};
struct UniIdT { char reserved[16]; };

class btkUniId {
public:
    btkUniId();
    btkUniId(UniIdT const&);
    btkUniId& operator=(btkUniId const&);
    btkUniId& operator=(btkUniId&&);
    btkUniId& operator=(UniIdT const&);
    UniIdTypeT GetType() const;
    operator UniIdT const&() const;
    operator UniIdT const*() const;
private:
    UniIdT id;
};

template<class T>
class btkDDtorPtr {
public:
    btkDDtorPtr(void (*)(void*));
    btkDDtorPtr& operator=(T*);
    bool operator==(T const*) const;
    operator T*() const;
private:
    void (*destroy)(void*);
    T* value;
};

struct TreeNodeT {
    bool IsEmpty() const;
    bool IsRoot() const;
    void Retain();
private:
    char reserved[16];
    int references;
    char reserved1[52];
    int size;
};
template<class T> struct ArrDtorNone {};

template<class T, int Capacity, class Allocator, int Policy, class Dtor>
class btkBaseArray {
public:
    int Count() const;
private:
    int count;
};

template<class T>
struct EnvDataT {
    static EnvDataT* VarsToData(T** variables);
};

template<class T>
EnvDataT<T>* EnvDataT<T>::VarsToData(T** variables) {
    return reinterpret_cast<EnvDataT<T>*>(reinterpret_cast<char*>(variables) - 0x10);
}

template struct EnvDataT<char>;
template struct EnvDataT<wchar_t>;

class thrCThread {
public:
    virtual operator thrCThread*();
protected:
    virtual void OnExecute();
};

class thrLocalObject {
public:
    virtual operator thrLocalObject*();
};

class thrMutex {
public:
    virtual operator thrMutex*();
    bool IsInitialized();
private:
    void RegisterUnlock();
    char reserved[16];
    bool initialized;
    char reserved1[3];
    int registered;
};

class thrSemaphore {
public:
    virtual operator thrSemaphore*();
};

class btkLogMemConfig {
public:
    virtual bool IsModified() const;
    virtual BtkErrorT ReRead();
};

class btkIterImpl {
public:
    virtual void* _CurrentPair() const;
};

class btkListIterImpl {
public:
    virtual void* _CurrentPair() const;
    virtual void _RemoveCurrent();
};

class btkQueueIterImpl {
public:
    virtual void* _CurrentPair() const;
    virtual void _RemoveCurrent();
};

class btkSBSFunc {
public:
    virtual int isMBMode();
    virtual int clen(char const*);
};

class btkSocketStream;
class btkStreamSocket;

class btkNetBaseServer {
private:
    enum ServerLoopAction {};
    virtual ServerLoopAction PreprocessRequest(btkSocketStream*);
public:
    virtual bool OnInit();
    virtual ServerLoopAction OnAsyncRequest(btkSocketStream*, btkEvent&);
    virtual ServerLoopAction OnIdle();
    virtual ServerLoopAction OnRequest(btkSocketStream*, bool);
    btkTimeval GetTimeSlice() const;
    void SetTimeSlice(btkTimeval);
private:
    char reserved[128];
    btkTimeval timeSlice;
};

class btkNetBaseConnectionEvent {
public:
    btkNetBaseServer* GetServer();
private:
    char reserved[72];
    btkNetBaseServer* server;
};

class btkSocketStream {
public:
    btkStreamSocket* GetStreamSocket() const;
protected:
    virtual void* GetIHandle();
    virtual void* GetOHandle();
private:
    char reserved[80];
    btkStreamSocket* streamSocket;
};

class btk_httpstream_event {
public:
    virtual void* GetInfo();
private:
    char reserved[24];
    void* info;
};

class httpRequest;
class btkHTTPStreamBase {
public:
    int GetStatus();
    bool IsChunked();
    httpRequest& GetRequest();
    btkICLStream* GetResponseStream();
    bool AllowRedirect(bool);
    bool AllowRetry(bool);
protected:
    virtual bool DoUseURI(char const*, char const*, int, char const*);
    virtual bool OnAuthenticate(char const*, char const*, btkString&, btkString&, bool);
    void SetConnectionFailed();
    void SetNoDiskSpace();
private:
    char reserved[0x250];
    int responseState;
    int status;
    char reserved1[0x29];
    bool chunked;
    char reserved2[0x2bc - 0x282];
    bool allowRetry;
    bool allowRedirect;
};

class btkPathTree {
public:
    btkPathTree(btkPathTree&&);
    bool IsDangling() const;
    bool IsRoot() const;
    bool IsDescendant() const;
private:
    void* node;
};

class btkHTTPStream {
protected:
    virtual bool NeedsRedirection(char const*, btkString&);
};

class btkHTTPBrowserStream {
protected:
    virtual ResponseCheckType checkResponse(bool);
};

class __declspec(novtable) btkProperties {
public:
    btkProperties(btkProperties const&);
    class PropField {
    public:
        bool IsProtected() const;
        bool IsTransient() const;
    private:
        char reserved[20];
        unsigned int flags;
    };
    virtual bool IsAwareOf(char const*) const;
    btkProperties& operator=(btkProperties const&);
protected:
    btkProperties();
private:
    virtual BtkTypeT DoGetNewFieldType(char const*) const;
};

class btkOCLStream {
public:
    virtual ~btkOCLStream();
protected:
    void DoInit(xstreambuf* buffer);
private:
    xstreambuf* buffer;
};

class btkNetThread {
public:
    btkOCLStream& ControlStream();
private:
    bool IsExitSignaled();
protected:
    btkICLStream& SignalStream();
    virtual void OnPostStart();
};

class btkPipedProcess {
public:
    btkOPipeStream& StdIn();
    btkIPipeStream& StdOut();
};

class btkOneIPAddressFactory {
public:
    virtual bool Open();
    virtual void Close();
private:
    bool isOpen;
    bool shouldOpen;
    sockaddr_in6 address;
};

class btkLogOptions {
public:
    void UseHourLogs(bool);
private:
    char reserved[57];
    bool useHourLogs;
};

class httpEntityHeader {
public:
    virtual void Clear();
    bool GetContentLength(__int64&) const;
    void SetContentLength(__int64);
private:
    int value;
    __int64 contentLength;
};;
class httpGeneralHeader { public: virtual void Clear(); private: int value; };
class httpRequestHeader { public: virtual void Clear(); private: int value; };
class httpResponseHeader { public: virtual void Clear(); private: int value; };

class httpCookie {
public:
    void SetDiscard(bool value);
    void SetSecure(bool value);
    bool GetDiscard(bool&);
    bool GetSecure(bool&);
    bool GetRFC2965(bool&);
    void SetRFC2965(bool);
private:
    unsigned int flags;
    char reserved[0x24];
    bool discard;
    char reserved1[0x27];
    bool secure;
    char reserved2[0xF];
    bool rfc2965;
};

struct trap {};
template<class T>
class dsXArray {
public:
    virtual T* GetDataPtr() const;
    virtual unsigned int GetSize() const;
private:
    char reserved[8];
    T* data;
};

template<class T>
T* dsXArray<T>::GetDataPtr() const { return data; }
// This virtual view reads its size from the containing object immediately before the subobject.
template<class T>
unsigned int dsXArray<T>::GetSize() const {
    return *reinterpret_cast<const unsigned int*>(reinterpret_cast<const char*>(this) - 0x18);
}

template class dsXArray<trap>;

template<class T>
class dsArrayIter {
public:
    virtual void SetAtFirst();
    virtual void MoveToNext();
private:
    int state;
};

struct __timeb64;

class btkLocalLogger {
private:
    virtual void Release();
    btkLocalLogger& operator=(btkLocalLogger const&);
};

btkLocalLogger btkLocalLoggerVtableAnchor;

class btkLoggable {
private:
    btkLoggable& operator=(btkLoggable const&);
};

class btkDummyLogStream {
public:
    virtual void AttachLogger(btkImplLogger*);
    virtual void Close();
    virtual void DetachLogger(btkImplLogger*);
    virtual void Release();
    virtual bool LogMessage(__timeb64*, char, btkString const&, btkString const&, int, btkString const&);
    virtual bool MuteLoggersAreSuppressed() const;
    virtual LogLevelT GetVerboseLevel() const;
private:
    btkDummyLogStream& operator=(btkDummyLogStream const&);
};

class btkStdoutLogStream {
public:
    virtual void AttachLogger(btkImplLogger*);
    virtual void DetachLogger(btkImplLogger*);
    virtual void Release();
private:
    btkStdoutLogStream& operator=(btkStdoutLogStream const&);
};

class btkDummyLogger {
public:
    virtual btkLogger* CreateNested(char const*, char const*, BtkErrorT*);
    virtual btkLogger* CreateSibling(char const*, char const*, BtkErrorT*);
    virtual void FinishOp();
    virtual void Release();
    virtual void StartOp(char const*);
private:
    btkDummyLogger& operator=(btkDummyLogger const&);
};

class btkRegistryMSNode {
public:
    virtual bool NeedsDelete() const;
    virtual long GetMSWindowsError() const;
private:
    char reserved[16];
    long windowsError;
};

class btkProcess {
public:
    class IStream {
    public:
        virtual void* GetIHandle();
    };
    class OStream {
    public:
        virtual void* GetOHandle();
    };
    unsigned long GetId() const;
private:
    char reserved[24];
    unsigned long id;
};

class btkDummyLogSubStream {
protected:
    virtual bool OnClose();
public:
    virtual void Flush();
    virtual void Printf(char const*, char*);
    virtual void Release();
    virtual void Write(void*, std::size_t);
};

class btkForkIStream {
private:
    virtual bool OnClose();
};

class btkStderrStream {
protected:
    virtual bool OnClose();
};

class btkStdinStream {
protected:
    virtual bool OnClose();
};

class btkNetBaseThread {
protected:
    virtual bool OnPreStart();
    virtual void OnPostStart();
    virtual void AtFork(bool);
public:
    class ExitEvent {
    private:
        virtual void* GetInfo();
    };
};

class btkIOStreamBuf {
protected:
    virtual __int64 showmanyc();
};

class btkIStreamBuf {
protected:
    virtual __int64 showmanyc();
};

class btkOStreamBuf {
protected:
    virtual __int64 showmanyc();
};

class btkRandomBuf {
protected:
    virtual __int64 showmanyc();
};

class xbrowserstreambuf {
protected:
    virtual unsigned __int64 GetBufSize();
    virtual btkBaseEvent* GetOutputEvent();
    virtual std::basic_streambuf<char>* OnGetTryOBuf();
    virtual void OnFreeTryOBuf();
    virtual bool IsITimeout();
private:
    // Match Mathcad's timeout byte at offset 0xE8.
    char reserved[0xe0];
    bool iTimeout;
};

class btkWinHTTPStreamBuf {
protected:
    virtual unsigned __int64 GetBufSize();
    virtual bool IsITimeout();
private:
    // Match Mathcad's timeout byte at offset 0xE8.
    char reserved[0xe0];
    bool iTimeout;
};

class xfakebuf {
protected:
    virtual int Read(void*, int);
    virtual unsigned __int64 GetBufSize();
    virtual unsigned __int64 SetBufSize(unsigned __int64);
    virtual bool IsITimeout();
    virtual void SetITimeout(btkTimeval);
    virtual btkBaseEvent* GetOutputEvent();
    virtual std::basic_streambuf<char>* OnGetTryOBuf();
    virtual void OnFreeTryOBuf();
};

class xipipebuf {
public:
    virtual bool IsITimeout();
private:
    virtual unsigned __int64 GetBufSize();
    virtual btkBaseEvent* GetOutputEvent();
    virtual std::basic_streambuf<char>* OnGetTryOBuf();
    virtual void OnFreeTryOBuf();
    virtual unsigned __int64 SetBufSize(unsigned __int64);
    char reserved[0x34];
    bool iTimeout;
};

class xistdbuf {
private:
    virtual unsigned __int64 GetBufSize();
    virtual btkBaseEvent* GetOutputEvent();
    virtual std::basic_streambuf<char>* OnGetTryOBuf();
    virtual void OnFreeTryOBuf();
    virtual unsigned __int64 SetBufSize(unsigned __int64);
};

class xopipebuf {
private:
    virtual unsigned __int64 GetBufSize();
    virtual btkBaseEvent* GetInputEvent();
    virtual btkBaseEvent* GetOutputEvent();
    virtual std::basic_streambuf<char>* OnGetTryIBuf();
    virtual std::basic_streambuf<char>* OnGetTryOBuf();
    virtual void OnFreeTryIBuf();
    virtual unsigned __int64 SetBufSize(unsigned __int64);
};

class xostdbuf {
private:
    virtual unsigned __int64 GetBufSize();
    virtual btkBaseEvent* GetInputEvent();
    virtual btkBaseEvent* GetOutputEvent();
    virtual std::basic_streambuf<char>* OnGetTryIBuf();
    virtual std::basic_streambuf<char>* OnGetTryOBuf();
    virtual void OnFreeTryIBuf();
    virtual unsigned __int64 SetBufSize(unsigned __int64);
};

class xsocketbuf {
public:
    virtual bool IsITimeout();
private:
    virtual unsigned __int64 GetBufSize();
    virtual unsigned __int64 SetBufSize(unsigned __int64);
    char reserved[0x40];
    bool iTimeout;
};

class xstreambuf {
public:
    virtual bool IsITimeout();
    virtual void SetITimeout(btkTimeval);
    bool IsEof();
    std::basic_streambuf<char>* GetBuf();
private:
    std::basic_streambuf<char>* buffer;
    bool reserved;
    bool eof;
protected:
    void SetEofReached();
};

BtkSubXConv::BtkSubXConv() : rc(0) {}

const unsigned int btkSWLabel::F_POINT_RELEASE = 2;
const unsigned int btkSWLabel::F_REVNUM = 8;
const unsigned int btkSWLabel::F_SUBVERSION = 4;
const unsigned int btkSWLabel::F_VERSION = 1;
bool btkSWLabel::IsDefined() const { return !(static_cast<unsigned int>(version) >> 31); }
const unsigned int btkSWVersion::F_POINT_RELEASE = 2;
const unsigned int btkSWVersion::F_REVNUM = 8;
const unsigned int btkSWVersion::F_SUBVERSION = 4;
const unsigned int btkSWVersion::F_VERSION = 1;
bool btkSWVersion::IsDefined() const { return !(static_cast<unsigned int>(version) >> 31); }

void* btkProcess::IStream::GetIHandle() { return reinterpret_cast<void*>(-1); }
void* btkProcess::OStream::GetOHandle() { return reinterpret_cast<void*>(-1); }
void* btkSocketStream::GetIHandle() { return reinterpret_cast<void*>(-1); }
void* btkSocketStream::GetOHandle() { return reinterpret_cast<void*>(-1); }

void btkFLock::ScopeGuard::SetLocked(btkFLock& other) { value = &other; }
void btkFLock::ScopeGuard::SetLocked(btkFLock* other) { value = other; }
void btkFLock::ScopeGuard::Detach() { value = nullptr; }
void btkFile::AutoCloser::SetOpen(btkFile& other) { value = &other; }
void btkFile::AutoCloser::SetOpen(btkFile* other) { value = other; }
void btkFile::AutoCloser::Detach() { value = nullptr; }

void BtkSubXConv::Cleanup() const {}

bool BtkSubXConv::IsRawOp() const {
    return false;
}

bool BtkSubXConv::Is2BIG() const {
    return rc == -7;
}

bool BtkSubXConv::Prepare() const {
    return true;
}

void BtkSubXConv::Set2BIG() {
    rc = -7;
}

bool BtkSubXConv::Succeeded() const {
    return rc >= 0;
}

btkObject* btkObject::Clone() const {
    return nullptr;
}

bool btkObject::operator==(btkObject const&) const { return false; }
BtkErrorT btkObject::SerializeTo(btkOStream*) const { return static_cast<BtkErrorT>(0x20); }
int btkObject::GetError() const { return error; }
bool btkObject::IsError() const { return error != 0; }
void btkObject::ClearError() { error = 0; }
void btkObject::SetError(int value) { error = value; }
btkMappedRegion::btkMappedRegion() : base(nullptr), length(0) {}
btkMappedRegion::btkMappedRegion(btkMappedRegion const&) {}
btkMappedRegion::~btkMappedRegion() {}
btkMappedRegion& btkMappedRegion::operator=(btkMappedRegion const&) { return *this; }
bool btkMappedRegion::operator==(btkMappedRegion const&) const { return false; }
BtkErrorT btkMappedRegion::Invalidate() const {
    if (base != nullptr && length == 0) {
        return static_cast<BtkErrorT>(0x23);
    }
    return static_cast<BtkErrorT>(0);
}
BtkErrorT btkMemMapping::InvalidateRegion(void* base, unsigned __int64 length) {
    if (base == nullptr || length == 0) {
        return static_cast<BtkErrorT>(0x23);
    }
    return static_cast<BtkErrorT>(0);
}
btkMemMapping::btkMemMapping(const btkMemMapping&) {}
bool btkMemMapping::operator==(btkMemMapping const&) const { return false; }

btkFLock::operator bool() const { return handle != nullptr; }
bool btkFLock::operator!() const { return handle == nullptr; }
BtkErrorT btkFLock::MapRC(unsigned long) { return static_cast<BtkErrorT>(1); }
BtkErrorT btkMutex::MapRC(unsigned long) { return static_cast<BtkErrorT>(1); }
BtkErrorT btkMutex::MapRC() { return static_cast<BtkErrorT>(1); }
BtkErrorT btkSemaphore::MapRC(unsigned long) { return static_cast<BtkErrorT>(1); }
BtkErrorT btkSemaphore::MapRC() { return static_cast<BtkErrorT>(1); }
BtkErrorT btkThrEvent::MapRC(unsigned long) { return static_cast<BtkErrorT>(1); }
BtkErrorT btkThrEvent::MapRC() { return static_cast<BtkErrorT>(1); }
btkFile::operator bool() const { return handle != nullptr; }
bool btkFile::operator!() const { return handle == nullptr; }
btkMemMapping::operator bool() const { return handle != nullptr; }
bool btkMemMapping::operator!() const { return handle == nullptr; }
btkMutex::operator bool() const { return handle != nullptr; }
bool btkMutex::operator!() const { return handle == nullptr; }
btkSemaphore::operator bool() const { return handle != nullptr; }
bool btkSemaphore::operator!() const { return handle == nullptr; }
btkShMem::operator bool() const { return handle != nullptr; }
bool btkShMem::operator!() const { return handle == nullptr; }
btkSpinLock::operator bool() const { return handle != nullptr; }
bool btkSpinLock::operator!() const { return handle == nullptr; }
bool btkFLock::DoesOwnHandle() const { return ownsHandle; }
bool btkSpinLock::DoesOwnHandle() const { return ownsHandle; }
btkThrEvent::operator bool() const { return handle != nullptr; }
bool btkThrEvent::operator!() const { return handle == nullptr; }

btkFile::operator void*() const { return handle; }
btkMemMapping::operator void*() const { return handle; }
btkMutex::operator void*() const { return handle; }
btkSemaphore::operator void*() const { return handle; }
btkShMem::operator void*() const { return handle; }
btkSpinLock::operator _RTL_CRITICAL_SECTION*() const {
    return static_cast<_RTL_CRITICAL_SECTION*>(handle);
}
void btkSpinLock::GrantHandleOwnership(bool value) { ownsHandle = value; }
btkThrEvent::operator void*() const { return handle; }

btkString::operator char const*() const { return data; }
bool btkString::IsEmpty() const { return *data == '\0'; }
unsigned __int64 btkString::GetSize() const { return static_cast<unsigned __int64>(*reinterpret_cast<const int*>(data - 8) - 1); }
bool btkCSBuf::IsEmpty() const { return *data == '\0'; }
bool btkCSBuf::IsNull() const { return data == nullptr; }
bool btkWSBuf::IsEmpty() const { return *data == L'\0'; }
bool btkWSBuf::IsNull() const { return data == nullptr; }
btkWString::operator wchar_t const*() const { return data; }
unsigned __int64 btkWString::GetSize() const { return static_cast<__int64>(static_cast<int>((static_cast<unsigned __int64>(static_cast<__int64>(*reinterpret_cast<const int*>(reinterpret_cast<const char*>(data) - 8))) >> 1)) - 1); }
btkWZString::operator wchar_t const*() const { return data; }
bool btkWZString::IsNull() const { return data == nullptr; }
unsigned __int64 btkWZString::GetSize() const { return static_cast<__int64>(static_cast<int>((static_cast<unsigned __int64>(static_cast<__int64>(*reinterpret_cast<const int*>(reinterpret_cast<const char*>(data) - 8))) >> 1)) - 1); }
btkZString::operator char const*() const { return data; }
bool btkZString::IsNull() const { return data == nullptr; }
bool btkZString::IsEmpty() const { return *data == '\0'; }
void btkZString::swap(btkZString& other) {
    char const* first = data;
    char const* second = other.data;
    other.data = first;
    data = second;
}
void btkWZString::swap(btkWZString& other) {
    wchar_t const* first = data;
    wchar_t const* second = other.data;
    other.data = first;
    data = second;
}
bool btkString::StartsWith(char c) const { return *static_cast<char const*>(*this) == c; }
bool btkWString::StartsWith(wchar_t c) const { return *static_cast<wchar_t const*>(*this) == c; }
bool operator!=(btkTime const& left, btkTime const& right) { return static_cast<__int64>(left) != static_cast<__int64>(right); }
bool operator<(btkTime const& left, btkTime const& right) { return static_cast<__int64>(left) < static_cast<__int64>(right); }
bool operator<=(btkTime const& left, btkTime const& right) { return static_cast<__int64>(left) <= static_cast<__int64>(right); }
bool operator>(btkTime const& left, btkTime const& right) { return static_cast<__int64>(left) > static_cast<__int64>(right); }
bool operator>=(btkTime const& left, btkTime const& right) { return static_cast<__int64>(left) >= static_cast<__int64>(right); }
unsigned __int64 btkZString::GetSize() const { return static_cast<unsigned __int64>(*reinterpret_cast<const int*>(data - 8) - 1); }
btkTime::operator __int64() const { return value; }

template<class Closer, class Handle>
btkAutoHandle<Closer, Handle>::operator Handle() const {
    return handle;
}

template<class T, class Deleter>
btkAutoPtr<T, Deleter>::operator T*() const {
    return value;
}

template class btkAutoHandle<DefaultHandleCloser, void*>;
template class btkAutoHandle<PsHandleCloser, void*>;
template class btkAutoPtr<char, FreeByCxxArrDelete<char>>;
template class btkAutoPtr<char, btkStdAllocatorBase>;
template class btkAutoPtr<char, btkStrAllocatorBase>;
template class btkAutoPtr<unsigned long, btkStdAllocatorBase>;
template class btkAutoPtr<char*, FreeZStringArray<char>>;
template class btkAutoPtr<wchar_t*, FreeZStringArray<wchar_t>>;
template class btkAutoPtr<_SECURITY_DESCRIPTOR, btkStdAllocatorBase>;
template class btkAutoPtr<void, btkSysAllocatorBase>;
template class btkAutoPtr<wchar_t, FreeByCxxArrDelete<wchar_t>>;
template class btkAutoPtr<wchar_t, btkStdAllocatorBase>;
template class btkAutoPtr<wchar_t, btkStrAllocatorBase>;
template class btkAutoPtr<LogStackAnchorT, FreeByCxxDelete<LogStackAnchorT>>;
template class btkAutoPtr<btkLogger, FreeByRCRelease<btkLogger>>;
template btkAutoPtr<char, btkStrAllocatorBase>::btkAutoPtr(btkAutoPtr<char, btkStrAllocatorBase>&&);
template class btkRefCountable::Ptr<btkPrivateStorage::CryptorT>;
template BaselibStringTreeNode*&& std::move<BaselibStringTreeNode*&>(BaselibStringTreeNode*&);
template btkImplLogger*&& std::move<btkImplLogger*&>(btkImplLogger*&);
template btkRefCountable::Ptr<btkPrivateStorage::CryptorT>&& std::move<btkRefCountable::Ptr<btkPrivateStorage::CryptorT>&>(btkRefCountable::Ptr<btkPrivateStorage::CryptorT>&);
template std::allocator<char>&& std::move<std::allocator<char>&>(std::allocator<char>&);
template std::allocator<BaselibStringTreeNode>&& std::move<std::allocator<BaselibStringTreeNode>&>(std::allocator<BaselibStringTreeNode>&);
template std::string&& std::move<std::string&>(std::string&);
template std::map<std::string, std::string>&& std::move<std::map<std::string, std::string>&>(std::map<std::string, std::string>&);
template std::tuple<std::string&&>&& std::move<std::tuple<std::string&&>&>(std::tuple<std::string&&>&);
template btkFSPath&& std::move<btkFSPath&>(btkFSPath&);
template btkSWBranch&& std::move<btkSWBranch&>(btkSWBranch&);
template btkSWVersion&& std::move<btkSWVersion&>(btkSWVersion&);
template unsigned __int64&& std::move<unsigned __int64&>(unsigned __int64&);

template<class T, class ArrayImpl, class IterImpl>
T* btkXArrayBase<T, ArrayImpl, IterImpl>::GetDataPtr() const { return data; }
template<class T, class ArrayImpl, class IterImpl>
unsigned int btkXArrayBase<T, ArrayImpl, IterImpl>::GetSize() const { return size; }
template<class T, class ArrayImpl, class IterImpl>
bool btkXArrayBase<T, ArrayImpl, IterImpl>::IsEmpty() const { return size == 0; }

template<>
int& btkXArrayBase<int, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
httpOtherHeaders::OtherHeader*& btkXArrayBase<httpOtherHeaders::OtherHeader*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkLogArea*& btkXArrayBase<btkLogArea*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkLogTie*& btkXArrayBase<btkLogTie*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkMPHeaders::btkMPHeader*& btkXArrayBase<btkMPHeaders::btkMPHeader*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
thrOnExitFuncReg*& btkXArrayBase<thrOnExitFuncReg*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
thrStartupInfo*& btkXArrayBase<thrStartupInfo*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkXArray<void*>*& btkXArrayBase<btkXArray<void*>*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkEventProcessor::Event*& btkXArrayBase<btkEventProcessor::Event*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkEvent*& btkXArrayBase<btkEvent*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkFSEntryInfo*& btkXArrayBase<btkFSEntryInfo*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkImplLogSubStream*& btkXArrayBase<btkImplLogSubStream*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkImplLogger*& btkXArrayBase<btkImplLogger*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkLogConfig*& btkXArrayBase<btkLogConfig*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkNMSRecord*& btkXArrayBase<btkNMSRecord*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkSocketStream*& btkXArrayBase<btkSocketStream*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
thrLocalObject*& btkXArrayBase<thrLocalObject*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
thrMutex*& btkXArrayBase<thrMutex*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
void*& btkXArrayBase<void*, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkString& btkXArrayBase<btkString, btkClassXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkImplLogger::LogOp& btkXArrayBase<btkImplLogger::LogOp, btkClassXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
LogOpT& btkXArrayBase<LogOpT, btkXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
btkNMSServiceInfo& btkXArrayBase<btkNMSServiceInfo, btkClassXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }
template<>
ftpEntry& btkXArrayBase<ftpEntry, btkClassXArrayImpl, btkIterImpl>::operator[](unsigned int index) const { return data[index]; }

// The map iterator impl interface. Slot 4 returns the entry's key, and the entry's value is 8 bytes after it.
template<class Key>
class btkMapIterImplBase {
public:
    virtual void SetAtFirst() = 0;
    virtual bool Finished() const = 0;
    virtual void MoveToNext() = 0;
    virtual void* Current() const = 0;
    virtual Key& CurrentKey() const = 0;
    virtual void RemoveCurrent() = 0;
};

template<class Key, class Value>
class btkMapIterBase {
public:
    Key& CurrentKey() const;
    Value& Current() const;
private:
    char reserved[8];
    btkMapIterImplBase<Key>* impl;
};

template<class Key, class Value> Key& btkMapIterBase<Key, Value>::CurrentKey() const { return impl->CurrentKey(); }
template<class Key, class Value> Value& btkMapIterBase<Key, Value>::Current() const {
    return *reinterpret_cast<Value*>(reinterpret_cast<char*>(&impl->CurrentKey()) + 8);
}

template class btkMapIterBase<int, btkDatagramSocket*>;
template class btkMapIterBase<char const*, btkLogArea*>;
template class btkMapIterBase<char const*, btkPropertyMap::MapPropField*>;
template class btkMapIterBase<char const*, btkImplLogger*>;
template class btkMapIterBase<char const*, intStruct>;
template class btkMapIterBase<btkString, char*>;
template class btkMapIterBase<btkString, btkRegistryData*>;
template class btkMapIterBase<btkString, btkRegistryUnixNode*>;
template class btkMapIterBase<btkString, btkString>;
template class btkMapIterBase<btkString, httpCookie>;
template class btkMapIterBase<btkString, LogLevelT>;

// The iterator impl interface: the vtable order of the iterator family (SetAtFirst, Finished, MoveToNext,
// Current, CurrentKey, RemoveCurrent). CurrentKey is used by the map iterators only.
template<class Element>
class btkIterImplBase {
public:
    virtual void SetAtFirst() = 0;
    virtual bool Finished() const = 0;
    virtual void MoveToNext() = 0;
    virtual Element& Current() const = 0;
    virtual void* CurrentKey() const = 0;
    virtual void RemoveCurrent() = 0;
};

template<class Element>
class btkIterBase {
public:
    void SetAtFirst();
    bool Finished() const;
    void MoveToNext();
    Element& Current() const;
    void RemoveCurrent();
private:
    char reserved[8];
    btkIterImplBase<Element>* impl;
};

template<class Element> void btkIterBase<Element>::SetAtFirst() { impl->SetAtFirst(); }
template<class Element> bool btkIterBase<Element>::Finished() const { return impl->Finished(); }
template<class Element> void btkIterBase<Element>::MoveToNext() { impl->MoveToNext(); }
template<class Element> Element& btkIterBase<Element>::Current() const { return impl->Current(); }
template<class Element> void btkIterBase<Element>::RemoveCurrent() { impl->RemoveCurrent(); }

template class btkIterBase<char*>;
template class btkIterBase<httpOtherHeaders::OtherHeader*>;
template class btkIterBase<btkLogArea*>;
template class btkIterBase<btkMPHeaders::btkMPHeader*>;
template class btkIterBase<thrStartupInfo*>;
template class btkIterBase<btkXArray<void*>*>;
template class btkIterBase<btkEventProcessor::Event*>;
template class btkIterBase<btkPropertyMap::MapPropField*>;
template class btkIterBase<btkAlwaysEvent*>;
template class btkIterBase<btkAppEvent*>;
template class btkIterBase<btkDatagramSocket*>;
template class btkIterBase<btkEvent*>;
template class btkIterBase<btkFSEntryInfo*>;
template class btkIterBase<btkImplLogSubStream*>;
template class btkIterBase<btkImplLogger*>;
template class btkIterBase<btkLogStream*>;
template class btkIterBase<btkMFSEntry*>;
template class btkIterBase<btkMOEvent*>;
template class btkIterBase<btkMTSession*>;
template class btkIterBase<btkNetAsyncRequest*>;
template class btkIterBase<btkRegistryData*>;
template class btkIterBase<btkRegistryUnixNode*>;
template class btkIterBase<btkSelectEvent*>;
template class btkIterBase<thrLocalObject*>;
template class btkIterBase<void*>;
template class btkIterBase<btkNMSServiceInfo>;
template class btkIterBase<intStruct>;
template class btkIterBase<sockaddr_in6>;
template class btkIterBase<btkString>;
template class btkIterBase<httpCookie>;
template class btkIterBase<LogLevelT>;

template class btkPair<int, btkDatagramSocket*>;
template class btkPair<btkImplLogger*, btkLogTie*>;
template class btkPair<void*, void*>;
template class btkPair<char const*, btkLogArea*>;
template class btkPair<char const*, btkPropertyMap::MapPropField*>;
template class btkPair<char const*, btkImplLogger*>;
template class btkPair<char const*, btkLogStream*>;
template class btkPair<char const*, intStruct>;
template class btkPair<char const*, BtkTypeT>;

// Types without an operator[] definition here are instantiated without it on purpose (C4661 is expected).
#pragma warning(push)
#pragma warning(disable : 4661)
template class btkXArrayBase<char, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<int, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<char*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<httpOtherHeaders::OtherHeader*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkLogArea*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkLogTie*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkMPHeaders::btkMPHeader*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<thrOnExitFuncReg*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<thrStartupInfo*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkXArray<void*>*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkEventProcessor::Event*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkEvent*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkFSEntryInfo*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkImplLogSubStream*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkImplLogger*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkLogConfig*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkNMSRecord*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkSocketStream*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<thrLocalObject*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<thrMutex*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<void*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkImplLogger::LogOp, btkClassXArrayImpl, btkIterImpl>;
template class btkXArrayBase<LogOpT, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkNMSServiceInfo, btkClassXArrayImpl, btkIterImpl>;
template class btkXArrayBase<ftpEntry, btkClassXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkString, btkClassXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkMOEvent*, btkXArrayImpl, btkIterImpl>;
template class btkXArrayBase<btkNetAsyncRequest*, btkXArrayImpl, btkIterImpl>;
#pragma warning(pop)

template<class Key, class Value, class ArrayImpl, class IterImpl>
btkPair<Key, Value>* btkMapBase<Key, Value, ArrayImpl, IterImpl>::GetDataPtr() const {
    return data;
}
template<class Key, class Value, class ArrayImpl, class IterImpl>
unsigned int btkMapBase<Key, Value, ArrayImpl, IterImpl>::GetSize() const { return size; }
template<class Key, class Value, class ArrayImpl, class IterImpl>
bool btkMapBase<Key, Value, ArrayImpl, IterImpl>::IsEmpty() const { return size == 0; }
template<class Key, class Value, class ArrayImpl, class IterImpl>
Key& btkMapBase<Key, Value, ArrayImpl, IterImpl>::GetKeyByIndex(unsigned int index) const { return data[index].key; }

template class btkMapBase<char const*, btkPropertyMap::MapPropField*, btkXArrayImpl, btkMapIterImpl>;
template class btkMapBase<int, btkDatagramSocket*, btkXArrayImpl, btkMapIterImpl>;
template class btkMapBase<void*, void*, btkXArrayImpl, btkMapIterImpl>;
template class btkMapBase<char const*, intStruct, btkClassXArrayImpl, btkMapIterImpl>;
template class btkMapBase<btkString, char*, btkClassXArrayImpl, btkMapIterImpl>;
template class btkMapBase<btkString, btkRegistryData*, btkClassXArrayImpl, btkMapIterImpl>;
template class btkMapBase<btkString, btkRegistryUnixNode*, btkClassXArrayImpl, btkMapIterImpl>;
template class btkMapBase<btkString, btkString, btkClassXArrayImpl, btkMapIterImpl>;
template class btkMapBase<btkString, LogLevelT, btkClassXArrayImpl, btkMapIterImpl>;

template<class T, class QueueImpl, class IterImpl>
class btkQueueBase {
public:
    unsigned int Size() const;
    bool IsEmpty() const;
private:
    char reserved[36];
    unsigned int size;
};

template<class T, class ArrayImpl, class IterImpl>
class btkStackBase {
public:
    unsigned int Size() const;
    bool IsEmpty() const;
private:
    char reserved[20];
    unsigned int size;
};

template<class T, class ArrayImpl, class IterImpl>
class btkSetBase {
public:
    unsigned int GetSize() const;
private:
    char reserved[20];
    unsigned int size;
};

template<class T, class QueueImpl, class IterImpl>
unsigned int btkQueueBase<T, QueueImpl, IterImpl>::Size() const { return size; }
template<class T, class QueueImpl, class IterImpl>
bool btkQueueBase<T, QueueImpl, IterImpl>::IsEmpty() const { return size == 0; }
template<class T, class ArrayImpl, class IterImpl>
unsigned int btkStackBase<T, ArrayImpl, IterImpl>::Size() const { return size; }
template<class T, class ArrayImpl, class IterImpl>
bool btkStackBase<T, ArrayImpl, IterImpl>::IsEmpty() const { return size == 0; }
template<class T, class ArrayImpl, class IterImpl>
unsigned int btkSetBase<T, ArrayImpl, IterImpl>::GetSize() const { return size; }

template class btkQueueBase<void*, btkQueueImpl, btkQueueIterImpl>;
template class btkQueueBase<btkLogArea*, btkQueueImpl, btkQueueIterImpl>;
template class btkStackBase<void*, btkXArrayImpl, btkIterImpl>;
template class btkStackBase<btkLogger*, btkXArrayImpl, btkIterImpl>;
template class btkSetBase<btkEventProcessor::Event*, btkXArrayImpl, btkIterImpl>;
template class btkSetBase<btkString, btkClassXArrayImpl, btkIterImpl>;
unsigned int btkQueueImpl::_GetSize() const { return size; }
bool btkQueueImpl::_IsEmpty() const { return size == 0; }
void btkQueueImpl::_FreeAllElems() { size = 0; }

void btkBaseEvent::SetSignaled(bool value) { signaled = value; }
bool btkBaseEvent::IsSignaled() { return signaled; }
btkAlwaysEvent* btkBaseEvent::GetAlwaysEvent() {
    return nullptr;
}
 btkAlwaysEvent* btkAlwaysEvent::GetAlwaysEvent() { return this; }

btkAppEvent* btkBaseEvent::GetAppEvent() {
    return nullptr;
}
 btkAppEvent* btkAppEvent::GetAppEvent() { return this; }

btkMOEvent* btkBaseEvent::GetMOEvent() {
    return nullptr;
}
 btkMOEvent* btkMOEvent::GetMOEvent() { return this; }

btkMemDir* btkMemDir::GetDir() { return this; }
btkMemFile* btkMemFile::GetFile() { return this; }
btkFSEntryInfo* btkFSEntryInfo::GetFSEntryInfo() { return this; }
bool btkFSEntryInfo::IsInit() const { return initialized; }
__int64 btkFSEntryInfo::GetFileSize() const { return fileSize; }
btkTime btkFSEntryInfo::GetModTime() const { return modTime; }
void btkFSEntryInfo::Uninit() { initialized = false; }
bool btkFSEntryInfo::IsSymbolicLink() {
    if (!initialized) return false;
    return symbolicLink;
}
int btkWStrFunc::CharLen(wchar_t const*) { return 1; }
int btkWStrFunc::StrCSpn(wchar_t const* text, wchar_t const* chars) { return static_cast<int>(wcscspn(text, chars)); }
int btkWStrFunc::StrColl(wchar_t const* left, wchar_t const* right) { return btk_wcscoll(left, right); }
int btkWStrFunc::StrSpn(wchar_t const* text, wchar_t const* chars) { return static_cast<int>(wcsspn(text, chars)); }
void btkWStrFunc::StrToLower(wchar_t* text) { _wcslwr(text); }
void btkWStrFunc::StrToUpper(wchar_t* text) { _wcsupr(text); }
void btkMBStrFunc::StrToLower(char* text) { btk_mbslwr(text); }
void btkMBStrFunc::StrToUpper(char* text) { btk_mbsupr(text); }
int Strcasecmp(char const* left, char const* right) { return btk_strcasecoll(left, right); }
int Strcasecmp(wchar_t const* left, wchar_t const* right) { return _wcsicmp(left, right); }
int Strcspn(char const* text, char const* chars) { return static_cast<int>(strcspn(text, chars)); }
int Strcspn(wchar_t const* text, wchar_t const* chars) { return static_cast<int>(wcscspn(text, chars)); }
int Strspn(char const* text, char const* chars) { return static_cast<int>(strspn(text, chars)); }
int Strspn(wchar_t const* text, wchar_t const* chars) { return static_cast<int>(wcsspn(text, chars)); }
std::size_t mbscspn(char const* text, char const* chars) { return btk_mbscspn(text, chars); }
void mbslwr(char* text) { btk_mbslwr(text); }
std::size_t mbsspn(char const* text, char const* chars) { return btk_mbsspn(text, chars); }
void mbsupr(char* text) { btk_mbsupr(text); }
void sbslwr(char* text) { btk_strlwr(text); }
void sbsupr(char* text) { btk_strupr(text); }
void* btkFLock::operator new(std::size_t size) { return btkSysAlloc(size); }
void* btkMutex::operator new(std::size_t size) { return btkSysAlloc(size); }
void* btkSemaphore::operator new(std::size_t size) { return btkSysAlloc(size); }
void* btkSpinLock::operator new(std::size_t size) { return btkSysAlloc(size); }
void* btkThrEvent::operator new(std::size_t size) { return btkSysAlloc(size); }
void* btkUniIdCtx::operator new(std::size_t size) { return btkSysAlloc(size); }
void btkDNSMessage::Free(btkDNSMessage* value) { btkFree(value); }
void btkStdAllocatorBase::Free(void* value) { btkFree(value); }
void btkSysAllocatorBase::Free(void* value) { btkSysFree(value); }
void* btkSysAllocatorBase::ReAlloc(void* value, std::size_t size) { return btkSysReAlloc(value, size); }
void thrMutexNative::Lock() { EnterCriticalSection(reinterpret_cast<LPCRITICAL_SECTION>(this)); }
void thrMutexNative::Unlock() { LeaveCriticalSection(reinterpret_cast<LPCRITICAL_SECTION>(this)); }
extern "C" void btkStringToLower(char* text) { btk_mbslwr(text); }
extern "C" void btkStringToUpper(char* text) { btk_mbsupr(text); }
extern "C" void btkWStringToLower(wchar_t* text) { _wcslwr(text); }
extern "C" void btkWStringToUpper(wchar_t* text) { _wcsupr(text); }
extern "C" BOOL uCopyFile(LPCSTR existing, LPCSTR destination, BOOL failIfExists) { return win32CopyFileA(existing, destination, failIfExists); }
extern "C" BOOL uCopyFileEx(LPCSTR existing, LPCSTR destination, LPPROGRESS_ROUTINE progress, LPVOID data, LPBOOL cancel, DWORD flags) { return win32CopyFileExA(existing, destination, progress, data, cancel, flags); }
extern "C" BOOL uCreateDirectory(LPCSTR path, LPSECURITY_ATTRIBUTES attributes) { return win32CreateDirectoryA(path, attributes); }
extern "C" BOOL uCreateDirectoryEx(LPCSTR templatePath, LPCSTR path, LPSECURITY_ATTRIBUTES attributes) { return win32CreateDirectoryExA(templatePath, path, attributes); }
extern "C" HANDLE uCreateFile(LPCSTR path, DWORD access, DWORD sharing, LPSECURITY_ATTRIBUTES attributes, DWORD creation, DWORD flags, HANDLE templateFile) { return win32CreateFileA(path, access, sharing, attributes, creation, flags, templateFile); }
extern "C" BOOL uDeleteFile(LPCSTR path) { return win32DeleteFileA(path); }
extern "C" DWORD uExpandEnvironmentStrings(LPCSTR source, LPSTR destination, DWORD size) { return win32ExpandEnvironmentStringsA(source, destination, size); }
extern "C" HANDLE uFindFirstFile(LPCSTR pattern, LPWIN32_FIND_DATAA data) { return win32FindFirstFileA(pattern, data); }
extern "C" BOOL uFindNextFile(HANDLE search, LPWIN32_FIND_DATAA data) { return win32FindNextFileA(search, data); }
extern "C" BOOL uGetComputerName(LPSTR name, LPDWORD size) { return win32GetComputerNameA(name, size); }
extern "C" DWORD uGetCurrentDirectory(DWORD size, LPSTR path) { return win32GetCurrentDirectoryA(size, path); }
extern "C" DWORD uGetFileAttributes(LPCSTR path) { return win32GetFileAttributesA(path); }
extern "C" DWORD uGetFullPathName(LPCSTR path, DWORD size, LPSTR output, LPSTR* filePart) { return win32GetFullPathNameA(path, size, output, filePart); }
extern "C" UINT uGetTempFileName(LPCSTR path, LPCSTR prefix, UINT unique, LPSTR output) { return win32GetTempFileNameA(path, prefix, unique, output); }
extern "C" BOOL uMoveFile(LPCSTR existing, LPCSTR destination) { return win32MoveFileA(existing, destination); }
extern "C" BOOL uMoveFileEx(LPCSTR existing, LPCSTR destination, DWORD flags) { return win32MoveFileExA(existing, destination, flags); }
extern "C" LSTATUS uRegConnectRegistry(LPCSTR machine, HKEY key, PHKEY result) { return win32RegConnectRegistryA(machine, key, result); }
extern "C" LSTATUS uRegCreateKeyEx(HKEY key, LPCSTR subkey, DWORD reserved, LPSTR className, DWORD options, REGSAM access, const LPSECURITY_ATTRIBUTES attributes, PHKEY result, LPDWORD disposition) { return win32RegCreateKeyExA(key, subkey, reserved, className, options, access, attributes, result, disposition); }
extern "C" LSTATUS uRegDeleteKey(HKEY key, LPCSTR subkey) { return win32RegDeleteKeyA(key, subkey); }
extern "C" LSTATUS uRegDeleteValue(HKEY key, LPCSTR value) { return win32RegDeleteValueA(key, value); }
extern "C" LSTATUS uRegEnumKeyEx(HKEY key, DWORD index, LPSTR name, LPDWORD nameSize, LPDWORD reserved, LPSTR className, LPDWORD classSize, PFILETIME modified) { return win32RegEnumKeyExA(key, index, name, nameSize, reserved, className, classSize, modified); }
extern "C" LSTATUS uRegEnumValue(HKEY key, DWORD index, LPSTR name, LPDWORD nameSize, LPDWORD reserved, LPDWORD type, LPBYTE data, LPDWORD dataSize) { return win32RegEnumValueA(key, index, name, nameSize, reserved, type, data, dataSize); }
extern "C" LSTATUS uRegOpenKey(HKEY key, LPCSTR subkey, PHKEY result) { return win32RegOpenKeyA(key, subkey, result); }
extern "C" LSTATUS uRegOpenKeyEx(HKEY key, LPCSTR subkey, DWORD options, REGSAM access, PHKEY result) { return win32RegOpenKeyExA(key, subkey, options, access, result); }
extern "C" LSTATUS uRegQueryValueEx(HKEY key, LPCSTR value, LPDWORD reserved, LPDWORD type, LPBYTE data, LPDWORD dataSize) { return win32RegQueryValueExA(key, value, reserved, type, data, dataSize); }
extern "C" LSTATUS uRegSetValueEx(HKEY key, LPCSTR value, DWORD reserved, DWORD type, const BYTE* data, DWORD dataSize) { return win32RegSetValueExA(key, value, reserved, type, data, dataSize); }
extern "C" BOOL uRemoveDirectory(LPCSTR path) { return win32RemoveDirectoryA(path); }
extern "C" BOOL uSetCurrentDirectory(LPCSTR path) { return win32SetCurrentDirectoryA(path); }
extern "C" BOOL uSetFileAttributes(LPCSTR path, DWORD attributes) { return win32SetFileAttributesA(path, attributes); }
extern "C" BOOL uSetVolumeLabel(LPCSTR root, LPCSTR label) { return win32SetVolumeLabelA(root, label); }
template<class T> T* AllocChars(std::size_t size) { return reinterpret_cast<T*>(btkStrAlloc(size)); }
template char* AllocChars<char>(std::size_t);
unsigned long hton_int(unsigned long value) { return htonl(value); }
short hton_short(short value) { return static_cast<short>(htons(static_cast<unsigned short>(value))); }
unsigned long ntoh_int(unsigned long value) { return ntohl(value); }
short ntoh_short(short value) { return static_cast<short>(ntohs(static_cast<unsigned short>(value))); }
int btkCheckedMemoryBuffer::getDefaultCheckBufSize() { return 0x20; }
void btkCheckedMemoryBuffer::setCheckBufSize(int value) { if (value <= 0) return; checkBufSize = value; }
int btkMBSFunc::isMBMode() { return 1; }
int btkSBSFunc::clen(char const*) { return 1; }
int uriGetEscapedSize() { return 3; }
bool uriIs8Bits(wchar_t value) { return static_cast<unsigned short>(value) > 0x7f; }
bool uriIsDigit(char value) { return static_cast<unsigned char>(value - '0') <= 9; }
bool uriIsDigit(wchar_t value) { return static_cast<unsigned short>(value - L'0') <= 9; }
bool uriIsEscape(char value) { return value == '%'; }
bool uriIsEscape(wchar_t value) { return value == L'%'; }
bool uriIsHexDigit(char value) {
    return static_cast<unsigned char>(value - '0') <= 9 || static_cast<unsigned char>((value | 0x20) - 'a') <= 5;
}
bool uriIsHexDigit(wchar_t value) {
    return static_cast<unsigned short>(value - L'0') <= 9 || static_cast<unsigned short>((value | 0x20) - L'a') <= 5;
}
bool IsEof(btkIORC result) { return result == static_cast<btkIORC>(2); }
bool IsSuccess(btkIORC result) { return result == static_cast<btkIORC>(0); }
BtkErrorT WinRegPvtStorageImpl::Create(wchar_t const*, bool) { return static_cast<BtkErrorT>(0x20); }
__int64 FileInfo_GetModTime(struct _stat64 const& info) { return info.st_mtime; }
__int64 FileInfo_GetSize(struct _stat64 const& info) { return info.st_size; }
bool btkMTSession::IsFinished() { return finished; }
bool btkImplLogStream::MuteLoggersAreSuppressed() const { return muted; }
LogLevelT btkImplLogStream::GetVerboseLevel() const { return verboseLevel; }
int btkIMPStreamBuf::overflow(int) { return -1; }
int print_stack_to_file(char*, int) { return -1; }
extern "C" __int64 thrCondition_GetUserCheckOrChange(thrCondition const* condition) { return condition->userCheckOrChange; }
extern "C" void* thrThread_GetData(thrThread* thread) { return thread->GetData(); }
extern "C" void* thrThread_GetUserExecute(thrThread* thread) { return *reinterpret_cast<void**>(reinterpret_cast<char*>(thread) + 0x78); }
extern "C" void* thrThread_GetUserTerminate(thrThread* thread) { return *reinterpret_cast<void**>(reinterpret_cast<char*>(thread) + 0x88); }
extern "C" void* thrThread_GetUserUnhandled(thrThread* thread) { return *reinterpret_cast<void**>(reinterpret_cast<char*>(thread) + 0x80); }
extern "C" thrThreadCallback thrThread_SetUserExecute(thrThread* thread, thrThreadCallback callback) {
    auto* field = reinterpret_cast<thrThreadCallback*>(reinterpret_cast<char*>(thread) + 0x78);
    thrThreadCallback previous = *field;
    *field = callback;
    return previous;
}
extern "C" thrThreadCallback thrThread_SetUserTerminate(thrThread* thread, thrThreadCallback callback) {
    auto* field = reinterpret_cast<thrThreadCallback*>(reinterpret_cast<char*>(thread) + 0x88);
    thrThreadCallback previous = *field;
    *field = callback;
    return previous;
}
extern "C" thrThreadUnhandledCallback thrThread_SetUserUnhandled(thrThread* thread, thrThreadUnhandledCallback callback) {
    auto* field = reinterpret_cast<thrThreadUnhandledCallback*>(reinterpret_cast<char*>(thread) + 0x80);
    thrThreadUnhandledCallback previous = *field;
    *field = callback;
    return previous;
}
void* Event_GetWaitHandle(void* value) { return value; }
std::basic_streambuf<char>* btkOStream::GetOStreamBuf() { return outputBuffer; }
void* btkOPipeStream::GetOHandle() { return outputHandle; }
unsigned __int64 btkByteSerializer::SzByte(signed char) { return 1; }
unsigned __int64 btkByteSerializer::SzChar(char) { return 1; }
unsigned __int64 btkByteSerializer::SzDouble(double) { return 8; }
unsigned __int64 btkByteSerializer::SzInt(int) { return 4; }
unsigned __int64 btkByteSerializer::SzLong(__int64) { return 8; }
unsigned __int64 btkByteSerializer::SzShort(short) { return 2; }
BtkErrorT btkLogMemConfig::ReRead() { return static_cast<BtkErrorT>(0x20); }
BtkErrorT btkSemaphore::QueryValue(unsigned int*) { return static_cast<BtkErrorT>(0x20); }
btkProperties::btkProperties() {}
btkProperties::btkProperties(btkProperties const&) {}
BtkTypeT btkProperties::DoGetNewFieldType(char const*) const { return static_cast<BtkTypeT>(0x1f); }
ResponseCheckType btkHTTPBrowserStream::checkResponse(bool) { return static_cast<ResponseCheckType>(2); }
int xfakebuf::Read(void*, int) { return -1; }
unsigned __int64 xfakebuf::SetBufSize(unsigned __int64) { return 1; }
void* btkNetBaseThread::ExitEvent::GetInfo() { return this; }
void* btkPipeEvent::GetInfo() { return this; }

btkSelectEvent* btkBaseEvent::GetSelectEvent() {
    return nullptr;
}

btkWaitpidEvent* btkBaseEvent::GetWaitpidEvent() {
    return nullptr;
}

btkMemDir* btkMFSEntry::GetDir() {
    return nullptr;
}

btkMemFile* btkMFSEntry::GetFile() {
    return nullptr;
}

void* btkEvent::GetInfo() {
    return nullptr;
}

int btkEvent::GetKind() {
    return 0;
}

bool btkStdoutStream::OnClose() { return true; }
bool btkEvent::OnEventSignaled() { return true; }
bool WouldBlock(btkIORC value) { return static_cast<int>(value) == 1; }
void elogStream::Disable() { *reinterpret_cast<unsigned char*>(this) = 0; }
void elogStream::Enable(void (*callbackFunction)(char const*)) {
    enabled = 1;
    callback = callbackFunction;
}
bool btkFileStream::OnOpen(char const*, int, btkIOSerializer*) { return true; }
void httpCookie::SetDiscard(bool value) {
    flags |= 0x20;
    discard = value;
}
void httpCookie::SetSecure(bool value) {
    flags |= 0x40;
    secure = value;
}
bool btkNMSServiceList::OnReceiveInfo(btkNMSServiceInfo&) { return true; }
bool btkEventProcessor::Event::OnSignaled() { return true; }
bool btkEventProcessor::Event::OnTimeout() { return true; }
bool btkNMSPingProcessor::OnWait(int) { return true; }
void btkNMSPingProcessor::SetOnWaitCount(int value) { onWaitCount = value; }
void btkNMSServerProxy::UsePortN(unsigned int value) { port = value; }
bool btkICLStream::OnWaitTick() { return true; }
btkTimeval::btkTimeval() : seconds(0), reserved(0) {}
btkTimeval& btkTimeval::operator=(const btkTimeval& other) {
    *reinterpret_cast<unsigned __int64*>(this) = *reinterpret_cast<const unsigned __int64*>(std::addressof(other));
    return *this;
}
btkTimeval& btkTimeval::operator=(int value) {
    seconds = value;
    reserved = 0;
    return *this;
}
btkTimeval& btkTimeval::operator=(long value) {
    seconds = value;
    reserved = 0;
    return *this;
}
struct timeval* btkTimeval::operator&() {
    return seconds == 0x7fffffff ? nullptr : reinterpret_cast<struct timeval*>(this);
}
const struct timeval* btkTimeval::operator&() const {
    return seconds == 0x7fffffff ? nullptr : reinterpret_cast<const struct timeval*>(this);
}
btkTimeval btkICLStream::GetITimeout() { return iTimeout; }
void btkICLStream::SetWaitTick(btkTimeval value) { waitTick = value; }
void btkNetBaseServer::SetTimeSlice(btkTimeval value) { timeSlice = value; }
btkTimeval btkNetBaseServer::GetTimeSlice() const { return timeSlice; }

unsigned int btkMPHeaders::GetNHeaders() const { return count; }
unsigned int btkNMSRecord::GetNumFields() const { return count; }
char const* btkNMSRecord::GetFieldName(unsigned int index) const { return fields[index].name; }
char const* btkNMSRecord::GetFieldValue(unsigned int index) const { return fields[index].value; }
int btkSocket::GetPortN() const { return port; }
errstatus btkSocket::GetError() const { return error; }
bool btkSocket::IsOpen() { return socket != static_cast<unsigned __int64>(-1); }
unsigned __int64 btkSocket::GetSocket() const { return socket; }
unsigned __int64 btkDNSMessage::GetDataSize() { return dataSize; }
unsigned __int64 btkDNSMessage::GetBufSize() { return bufSize; }
char* btkDNSMessage::GetDataBuf() { return data; }
bool btkDNSMessage::IsEmpty() { return dataSize == 0; }
void btkDNSMessage::SetDataSize(unsigned __int64 value) { dataSize = value; }
bool TreeNodeT::IsEmpty() const { return size == 0; }
bool TreeNodeT::IsRoot() const { return *reinterpret_cast<void* const*>(this) == this; }
std::basic_streambuf<char>* btkIStream::GetIStreamBuf() { return streambuf; }
char const* btkMBStrFunc::IstreamConv::GetResult() { return result; }
btkEvent* btkEventProcessor::Event::GetEvent() { return event; }
void btkEventProcessor::Event::SetEvent(btkEvent* value) { event = value; }
unsigned __int64 btkMappedRegion::Length() const { return length; }
void* btkMappedRegion::Base() const { return base; }

int btkLogStream::GetLogCount() {
    return 0;
}
int btkFileLogStream::GetLogCount() { return logCount; }
char const* btkFileLogStream::GetFullBaseName() const { return fullBaseName; }

long btkRegistryUnixNode::GetMSWindowsError() const {
    return 0;
}
bool btkRegistryUnixNode::NeedsDelete() const { return false; }
bool btkRegistryUnixNode::GetNSubkeys(int& count) { count = keyMap.count; return true; }
bool btkRegistryUnixNode::GetNValues(int& count) { count = valueMap.count; return true; }

UniIdTypeT btkUniId::GetType() const {
    return static_cast<UniIdTypeT>(0);
}

btkUniId::operator UniIdT const&() const { return id; }
btkUniId::operator UniIdT const*() const { return &id; }
btkUniId::btkUniId() : id() {}
btkUniId::btkUniId(UniIdT const& value) : id(value) {}
btkUniId& btkUniId::operator=(btkUniId const& other) { id = other.id; return *this; }
btkUniId& btkUniId::operator=(btkUniId&& other) { id = other.id; return *this; }
btkUniId& btkUniId::operator=(UniIdT const& value) { id = value; return *this; }

template<class T>
btkDDtorPtr<T>::operator T*() const { return value; }

template<class T> btkDDtorPtr<T>::btkDDtorPtr(void (*destructor)(void*)) : destroy(destructor), value(nullptr) {}
template<class T> btkDDtorPtr<T>& btkDDtorPtr<T>::operator=(T* pointer) { value = pointer; return *this; }
template<class T> bool btkDDtorPtr<T>::operator==(T const* pointer) const { return value == pointer; }
template class btkDDtorPtr<wchar_t*>;
template class btkDDtorPtr<void>;

template<class T, int Capacity, class Allocator, int Policy, class Dtor>
int btkBaseArray<T, Capacity, Allocator, Policy, Dtor>::Count() const {
    return count;
}

template class btkBaseArray<TreeNodeT*, 3, btkSysAllocatorBase, 0, ArrDtorNone<TreeNodeT*>>;

thrCThread::operator thrCThread*() { return this; }
void thrCThread::OnExecute() {
    using Callback = void (__fastcall*)(thrCThread*);
    (*reinterpret_cast<Callback const*>(reinterpret_cast<const char*>(this) + 0x78))(this);
}
thrLocalObject::operator thrLocalObject*() { return this; }
thrMutex::operator thrMutex*() { return this; }
void thrMutex::RegisterUnlock() { registered = 0; }
bool thrMutex::IsInitialized() { return initialized; }
thrSemaphore::operator thrSemaphore*() { return this; }

bool btkLogMemConfig::IsModified() const {
    return false;
}

void* btkIterImpl::_CurrentPair() const { return nullptr; }
void* btkListIterImpl::_CurrentPair() const { return nullptr; }
void* btkQueueIterImpl::_CurrentPair() const { return nullptr; }
int btkSBSFunc::isMBMode() { return 0; }

btkNetBaseServer::ServerLoopAction btkNetBaseServer::PreprocessRequest(btkSocketStream*) {
    return static_cast<ServerLoopAction>(0);
}

bool btkNetBaseServer::OnInit() { return true; }
 btkNetBaseServer::ServerLoopAction btkNetBaseServer::OnAsyncRequest(btkSocketStream*, btkEvent&) { return static_cast<ServerLoopAction>(1); }
 btkNetBaseServer::ServerLoopAction btkNetBaseServer::OnIdle() { return static_cast<ServerLoopAction>(1); }
 btkNetBaseServer::ServerLoopAction btkNetBaseServer::OnRequest(btkSocketStream*, bool) { return static_cast<ServerLoopAction>(2); }
bool btkHTTPStreamBase::DoUseURI(char const*, char const*, int, char const*) { return true; }
bool btkHTTPStreamBase::OnAuthenticate(char const*, char const*, btkString&, btkString&, bool) { return false; }
int btkHTTPStreamBase::GetStatus() { return status; }
bool btkHTTPStreamBase::IsChunked() { return chunked; }
bool btkHTTPStreamBase::AllowRedirect(bool allow) { bool previous = allowRedirect; allowRedirect = allow; return previous; }
bool btkHTTPStreamBase::AllowRetry(bool allow) { bool previous = allowRetry; allowRetry = allow; return previous; }
void btkHTTPStreamBase::SetConnectionFailed() { status = -2; }
void btkHTTPStreamBase::SetNoDiskSpace() { status = -7; }
httpRequest& btkHTTPStreamBase::GetRequest() { return *reinterpret_cast<httpRequest*>(reinterpret_cast<char*>(this) + 0x48); }
btkICLStream* btkHTTPStreamBase::GetResponseStream() { return responseState == 2 ? reinterpret_cast<btkICLStream*>(this) : nullptr; }
unsigned __int64 xbrowserstreambuf::GetBufSize() {
    auto buffer = *reinterpret_cast<char* const*>(reinterpret_cast<const char*>(this) + 0x20);
    int offset = *reinterpret_cast<const int*>(buffer + 8);
    return *reinterpret_cast<const int*>(reinterpret_cast<const char*>(this) + offset + 0x28);
}
unsigned __int64 btkWinHTTPStreamBuf::GetBufSize() {
    auto buffer = *reinterpret_cast<char* const*>(reinterpret_cast<const char*>(this) + 0x20);
    int offset = *reinterpret_cast<const int*>(buffer + 8);
    return *reinterpret_cast<const int*>(reinterpret_cast<const char*>(this) + offset + 0x28);
}
bool btkPathTree::IsDangling() const { return node == nullptr; }
btkPathTree::btkPathTree(btkPathTree&& other) : node(other.node) { other.node = nullptr; }
bool btkPathTree::IsRoot() const { return node == nullptr ? false : node == *static_cast<void* const*>(node); }
bool btkPathTree::IsDescendant() const { return node != nullptr && node != *static_cast<void* const*>(node); }
void btkFLock::GrantHandleOwnership(bool owns) {
    if (handle != nullptr) {
        ownsHandle = owns;
    }
}
bool btkHTTPStream::NeedsRedirection(char const*, btkString&) { return false; }
bool btkProperties::IsAwareOf(char const*) const { return true; }
bool btkNetThread::IsExitSignaled() { return true; }
bool btkDummyLogStream::MuteLoggersAreSuppressed() const { return true; }
LogLevelT btkDummyLogStream::GetVerboseLevel() const { return static_cast<LogLevelT>(-1); }
bool btkDummyLogStream::LogMessage(__timeb64*, char, btkString const&, btkString const&, int, btkString const&) {
    return true;
}
void btkDummyLogStream::AttachLogger(btkImplLogger*) {}
void btkDummyLogStream::Close() {}
void btkDummyLogStream::DetachLogger(btkImplLogger*) {}
void btkDummyLogStream::Release() {}
btkDummyLogStream& btkDummyLogStream::operator=(btkDummyLogStream const&) { return *this; }
btkDummyLogger& btkDummyLogger::operator=(btkDummyLogger const&) { return *this; }
btkImplLogger& btkImplLogger::operator=(btkImplLogger const&) { return *this; }
btkLocalLogger& btkLocalLogger::operator=(btkLocalLogger const&) { return *this; }
btkLogStream& btkLogStream::operator=(btkLogStream const&) { return *this; }
btkLoggable& btkLoggable::operator=(btkLoggable const&) { return *this; }
btkLogger& btkLogger::operator=(btkLogger const&) { return *this; }
btkMemMapping& btkMemMapping::operator=(btkMemMapping const&) { return *this; }
btkObject& btkObject::operator=(btkObject const&) { return *this; }
btkProperties& btkProperties::operator=(btkProperties const&) { return *this; }
btkPropertyMap& btkPropertyMap::operator=(btkPropertyMap const&) { return *this; }
btkStdoutLogStream& btkStdoutLogStream::operator=(btkStdoutLogStream const&) { return *this; }
void btkStdoutLogStream::AttachLogger(btkImplLogger*) {}
void btkStdoutLogStream::DetachLogger(btkImplLogger*) {}
void btkStdoutLogStream::Release() {}
void btkDummyLogger::FinishOp() {}
btkLogger* btkDummyLogger::CreateNested(char const*, char const*, BtkErrorT*) { return reinterpret_cast<btkLogger*>(this); }
btkLogger* btkDummyLogger::CreateSibling(char const*, char const*, BtkErrorT*) { return reinterpret_cast<btkLogger*>(this); }
void btkDummyLogger::Release() {}
void btkDummyLogger::StartOp(char const*) {}
void btkDummyLogSubStream::Flush() {}
void btkDummyLogSubStream::Printf(char const*, char*) {}
void btkDummyLogSubStream::Release() {}
void btkDummyLogSubStream::Write(void*, std::size_t) {}
void btkLocalLogger::Release() {}
btkSelectEvent* btkSelectEvent::GetSelectEvent() { return this; }
void thrGuard::OnIdle() {}
btkMBStrFunc::PrintfConv::~PrintfConv() {}
char const* btkMBStrFunc::PrintfConv::GetResult() { return reinterpret_cast<char const*>(this); }
void __empty_global_delete(void*) noexcept {}
void __empty_global_delete(void*, std::size_t) noexcept {}
void btkStrBufRegistryActivate(bool) {}
void btkStrBufRegistryDump() {}
void btkObject::Recycle() {}
void btkStreamBase::OnUseSerializer(btkIOSerializer*) {}
void btkStreamBase::SetFail() { status |= 2; }
void btkStreamBase::SetState(int value) { status |= value; }
void btkStreamBase::ClearState(int value) { status &= ~value; }
void btkStreamBase::CheckIORC(btkIORC value) {
    switch (static_cast<int>(value)) {
    case 2:
        SetState(1);
        break;
    case 3:
        SetState(4);
        break;
    case 4:
        SetState(2);
        break;
    }
}
void btkErrorInfo::Log() const {}
void btkErrorInfo::LogTo(btkLogger*) const {}
void btkMemFSys::OnCreateEntry(btkMFSEntry*) {}
void btkMemFSys::OnRemoveEntry(btkMFSEntry*) {}
void btkEvent::OnReset() {}
void btkSocket::OnAllocSocket(NetAddressT*) {}
void btkSocket::OnFreeSocket() {}
void btkListIterImpl::_RemoveCurrent() {}
void btkQueueIterImpl::_RemoveCurrent() {}
void btkNetThread::OnPostStart() {}
void btkNetBaseThread::OnPostStart() {}
void btkNetBaseThread::AtFork(bool) {}
void xfakebuf::SetITimeout(btkTimeval) {}
void xstreambuf::SetITimeout(btkTimeval) {}
void xstreambuf::SetEofReached() { eof = true; }
void xbrowserstreambuf::OnFreeTryOBuf() {}
void xfakebuf::OnFreeTryOBuf() {}
void xipipebuf::OnFreeTryOBuf() {}
void xistdbuf::OnFreeTryOBuf() {}
void xopipebuf::OnFreeTryIBuf() {}
void xostdbuf::OnFreeTryIBuf() {}
bool btkRegistryMSNode::NeedsDelete() const { return true; }
void btkLogOptions::UseHourLogs(bool value) { useHourLogs = value; }
void httpEntityHeader::Clear() { value = 0; }
void httpGeneralHeader::Clear() { value = 0; }
void httpRequestHeader::Clear() { value = 0; }
void httpResponseHeader::Clear() { value = 0; }
template<class T>
void dsArrayIter<T>::SetAtFirst() { state = 0; }
template<class T>
void dsArrayIter<T>::MoveToNext() { ++state; }
template class dsArrayIter<trap>;
void TreeNodeT::Retain() { ++references; }
long btkRegistryMSNode::GetMSWindowsError() const { return windowsError; }
unsigned long btkProcess::GetId() const { return id; }
bool btkDummyLogSubStream::OnClose() { return true; }
bool btkForkIStream::OnClose() { return true; }
bool btkStderrStream::OnClose() { return true; }
bool btkStdinStream::OnClose() { return true; }
bool btkNetBaseThread::OnPreStart() { return true; }

btkMemFSys* btkMFSEntry::GetFileSys() { return fileSys; }
char const* btkMFSEntry::GetName() const { return name; }
btkMemDir* btkMFSEntry::GetParent() const { return parent; }
bool btkMFSEntry::IsDir() const { return isDir; }
btkAcceptSocket* btkServerSocket::GetAcceptSocket() const { return acceptSocket; }
void* btk_httpstream_event::GetInfo() { return info; }
btkNetBaseServer* btkNetBaseConnectionEvent::GetServer() { return server; }
btkStreamSocket* btkSocketStream::GetStreamSocket() const { return streamSocket; }
bool btkServerSocket::IsOpen() { return acceptSocket != nullptr; }
void* IStdSBuf::fd() { return descriptor; }
void* btkFileBuf::fd() const { return descriptor; }
void* btkIPipeSBuf::fd() { return descriptor; }
bool btkIPipeSBuf::is_opened() const { return opened; }
bool btkIPipeSBuf::is_timeout() { return timeout; }
btkTimeval btkIPipeSBuf::get_timeout() { return timeoutValue; }
void btkIPipeSBuf::set_timeout(btkTimeval value) { timeoutValue = value; }
bool httpEntityHeader::GetContentLength(__int64& length) const {
    if ((value & 0x10) != 0) {
        length = contentLength;
        return true;
    }
    return false;
}
void httpEntityHeader::SetContentLength(__int64 length) {
    value |= 0x10;
    contentLength = length;
}
bool httpCookie::GetDiscard(bool& value) {
    if ((flags & 0x20) != 0) {
        value = discard;
        return true;
    }
    return false;
}
bool httpCookie::GetSecure(bool& value) {
    if ((flags & 0x40) != 0) {
        value = secure;
        return true;
    }
    return false;
}
bool httpCookie::GetRFC2965(bool& value) {
    if ((flags & 0x800) != 0) {
        value = rfc2965;
        return true;
    }
    return false;
}
void httpCookie::SetRFC2965(bool value) {
    flags |= 0x800;
    rfc2965 = value;
}
bool btkOPipeSBuf::is_opened() const { return opened; }
int btkMemoryControlOStreamBuf::getLength() { return length; }
bool btkSocketStreamBuf::is_itimeout() { return timeout; }
errstatus btkSocketStreamBuf::GetError() { return errorData->error; }
btkFSEntryInfo* btkFSEntry::GetFSEntryInfo() { return nullptr; }
bool btkFSEntry::IsSymbolicLink() { return false; }
bool btkFSEntry::IsEmpty() const { return size <= 0; }
bool btkFSEntry::IsAbsolute() const { return static_cast<short>(absoluteFlags) >= 0; }
btkPrivateStorage* btkPrivateStorage::Instance(btkPrivateStorage**, char const*, CryptorT*) {
    return nullptr;
}
btkPrivateStorage* WinRegPvtStorageImpl::ResetCryptor(btkPrivateStorage::CryptorT*) { return nullptr; }
char const* btkLogger::GetFullId() const { return fullId; }
char const* btkLogger::GetFullParentId() const { return fullParentId; }
char const* btkLogger::GetId() const { return reinterpret_cast<char const*>(reinterpret_cast<unsigned __int64>(fullId) + idOffset); }
void* thrThread::GetData() { return data; }
void thrThread::SetData(void* value) { data = value; }
void thrThread::OnExecute() { onExecute(this); }
void thrThread::OnUnhandled(char* message) { onUnhandled(this, message); }
thrThreadCallback thrThread::GetOnExecute() { return onExecute; }
thrThreadCallback thrThread::SetOnExecute(thrThreadCallback callback) {
    thrThreadCallback previous = onExecute;
    onExecute = callback;
    return previous;
}
thrThreadCallback thrThread::GetOnTerminate() { return onTerminate; }
thrThreadCallback thrThread::SetOnTerminate(thrThreadCallback callback) {
    thrThreadCallback previous = onTerminate;
    onTerminate = callback;
    return previous;
}
thrThreadUnhandledCallback thrThread::GetOnUnhandled() { return onUnhandled; }
thrThreadUnhandledCallback thrThread::SetOnUnhandled(thrThreadUnhandledCallback callback) {
    thrThreadUnhandledCallback previous = onUnhandled;
    onUnhandled = callback;
    return previous;
}
btkIOSerializer* btkStreamBase::GetSerializer() { return serializer; }
void btkStreamBase::Use(btkIOSerializer* value) {
    serializer = value;
    OnUseSerializer(value);
}
bool btkStreamBase::IsBad() { return ((status >> 2) & 1) != 0; }
bool btkStreamBase::IsGood() { return status == 0; }
bool btkStreamBase::IsOpen() { return isOpen; }
bool btkStreamBase::operator!() { return !isOpen || status != 0; }
void* btkIPipeStream::GetIHandle() { return handle; }
int btkcStream::GetPeerPort() { return port; }
char const* btkcStream::GetPeerHost() { return peerHost; }
char* btkSearchPath::GetSearchPath() { return searchPath; }
void* btkAnonymousPipe::fd() { return descriptor; }
int btkNetAddress::GetPortN() const { return port; }
void btkNetAddress::SetPortN(int value) { port = value; }
unsigned int btkDNSHeader::GetId() const { return id; }
void btkDNSHeader::SetId(unsigned int value) { id = static_cast<unsigned short>(value); }
char* btkDNSHeader::GetData() { return data; }
unsigned __int64 btkDNSHeader::GetHeaderSize() { return 12; }
btkDNSErr btkDNSHeader::GetOpCode() const { return static_cast<btkDNSErr>((*reinterpret_cast<unsigned int const*>(this) >> 19) & 0xf); }
int btkDNSHeader::GetResponseCode() const { return reinterpret_cast<unsigned char const*>(this)[3] & 0xf; }
bool btkDNSHeader::IsQuery() const { return ((*reinterpret_cast<unsigned int const*>(this) >> 23) & 1) == 0; }
void btkDNSHeader::SetQuery() { *reinterpret_cast<unsigned int*>(this) &= 0xff7fffff; }
int btkWStrFunc::CharCmp(wchar_t const* first, wchar_t const* second) {
    wchar_t const firstValue = *first;
    if (firstValue == *second) {
        return 0;
    }
    return firstValue > *second ? 1 : -1;
}
bool btkMemFSys::NameIsValid(char const* name) {
    if (name != nullptr) {
        return *name == '/';
    }
    return false;
}
bool Is64BaseCharacter(char c) {
    if (static_cast<unsigned char>(c - 'A') <= 25) {
        return true;
    }
    if (static_cast<unsigned char>(c - 'a') <= 25) {
        return true;
    }
    if (static_cast<unsigned char>(c - '0') <= 9) {
        return true;
    }
    if ((static_cast<unsigned char>(c - '+') & 0xFB) == 0) {
        return true;
    }
    return c == '=';
}
char uriEscape4(char c) {
    unsigned char nibble = static_cast<unsigned char>(c) & 0x0F;
    return static_cast<char>((nibble >= 10 ? 'W' : '0') + nibble);
}
wchar_t uriEscape4(wchar_t c) {
    unsigned short nibble = static_cast<unsigned short>(c) & 0x0F;
    return static_cast<wchar_t>((nibble >= 10 ? L'W' : L'0') + nibble);
}
char uriUnescape4(char c) {
    if (c <= '9') {
        return static_cast<char>(c - '0');
    }
    return static_cast<char>((c | 0x20) - 'W');
}
wchar_t uriUnescape4(wchar_t c) {
    if (c <= L'9') {
        return static_cast<wchar_t>(c - L'0');
    }
    return static_cast<wchar_t>((c | 0x20) - L'W');
}
char* btkCBuf::GetData() const { return data; }
int btkCBuf::GetSize() const { return *reinterpret_cast<const int*>(reinterpret_cast<const char*>(data) - 8) - 1; }
void btkCBuf::MemCpy(char* destination, char const* source, int size) { std::memcpy(destination, source, static_cast<__int64>(size)); }
void btkCBuf::MemMove(char* destination, char const* source, int size) { std::memmove(destination, source, static_cast<__int64>(size)); }
void* btkUBuf::GetData() const { return data; }
bool btkUBuf::IsNull() const { return data == nullptr; }
bool btkUBuf::IsAttached(const btkUBuf& other) const { return data == other.data; }
void btkUBuf::Attach(btkUBuf const& other) { data = other.data; }
void btkUBuf::Detach() { data = nullptr; }
void btkUBuf::Swap(btkUBuf& other) {
    void* first = data;
    void* second = other.data;
    other.data = first;
    data = second;
}
int btkUBuf::GetSize() const { return *reinterpret_cast<const int*>(reinterpret_cast<const char*>(data) - 8); }
int& btkUBuf::bufferSize() const { return *reinterpret_cast<int*>(reinterpret_cast<char*>(data) - 8); }
int& btkUBuf::numRefs() const { return *reinterpret_cast<int*>(reinterpret_cast<char*>(data) - 0x18); }
wchar_t* btkWBuf::GetData() const { return data; }
int btkWBuf::GetSize() const { return static_cast<int>((static_cast<unsigned __int64>(static_cast<__int64>(*reinterpret_cast<const int*>(reinterpret_cast<const char*>(data) - 8))) >> 1) - 1); }
void btkWBuf::MemCpy(wchar_t* destination, wchar_t const* source, int size) { std::memcpy(destination, source, static_cast<__int64>(size) * sizeof(wchar_t)); }
void btkWBuf::MemMove(wchar_t* destination, wchar_t const* source, int size) { std::memmove(destination, source, static_cast<__int64>(size) * sizeof(wchar_t)); }
int btkStreamBufferSize::GetBufferSize() { return size; }
bool btkStreamBufferSize::SetBufferSize(int value) { size = value; return true; }
int btkWStrFunc::MBSConv::GetSize() { return size; }
int btkWStrFunc::StrStreamConv::GetSize() { return size; }
int btkMBStrFunc::StrStreamConv::GetSize() { return size; }
int btkMBStrFunc::WSConv::GetSize() { return size; }
unsigned __int64 btkPropertyMap::Count() const { return count; }
unsigned int btkFSList::GetSize() const { return size; }
bool btkFSList::IsEmpty() const { return size == 0; }
ftpReplyCode_t ftpReply::GetCode() const { return code; }
bool ftpReply::IsOk() { return static_cast<unsigned int>(code) - 200u < 100u; }
bool ftpReply::IsIntermediateOk() { return static_cast<unsigned int>(code) - 300u < 100u; }
bool ftpReply::IsPreliminaryOk() {
    int relativeCode = static_cast<int>(code) - 100;
    return static_cast<unsigned int>(relativeCode) < 100;
}
unsigned long Error_GetLast() { return ::GetLastError(); }
void Event_Free(void* handle) { ::CloseHandle(handle); }
void Event_Reset(void* handle) { ::ResetEvent(handle); }
void Event_Set(void* handle) { ::SetEvent(handle); }
void IOStream_Close(void* handle) { ::CloseHandle(handle); }
unsigned long thrThread::GetCurrentThreadId() { return ::GetCurrentThreadId(); }
void Process_Free(void* handle) { ::CloseHandle(handle); }
void* Process_GetCurrent() { return ::GetCurrentProcess(); }
unsigned long Process_GetCurrentId() { return ::GetCurrentProcessId(); }
extern "C" void btkPsClose(void* handle) { ::CloseHandle(handle); }
extern "C" void* btkPsGetCurProcess() { return ::GetCurrentProcess(); }
extern "C" unsigned long btkPsGetCurProcessID() { return ::GetCurrentProcessId(); }
extern "C" unsigned long btkPsGetProcessID(void* handle) { return ::GetProcessId(handle); }
extern "C" unsigned long thrThread_GetCurrentThreadId() { return ::GetCurrentThreadId(); }
btkClassXArray<btkString> const& ftpReply::GetText() const { return *reinterpret_cast<btkClassXArray<btkString> const*>(text); }
BtkErrorT btkErrorInfo::GetCode() const { return code; }
void btkErrorInfo::SetInfo(BtkErrorT error, LogLevelT, void*, char const*, ...) { code = error; }
void btkErrorInfo::SetInfov(BtkErrorT error, LogLevelT, void*, char const*, char*) { code = error; }
void* btkRegistryData::GetBuffer() { return buffer; }
btkRegistryKeyBase::ValueType btkRegistryData::GetType() { return type; }
int btkRegistryData::GetLength() { return length; }
btkRegistryKey& btkRegistry::GetRootKey() { return *reinterpret_cast<btkRegistryKey*>(rootKey); }
bool btkRegistry::IsOpened() { return handle != nullptr; }
bool btkRegistry::IsReadOnly() { return *reinterpret_cast<const int*>(reinterpret_cast<const char*>(this) + 0x10) == 1; }
bool btkRegistryKey::IsOpened() const { return handle != nullptr; }
bool btkRegistryKey::IsReadOnly() const { return *reinterpret_cast<const int*>(*reinterpret_cast<const char* const*>(reinterpret_cast<const char*>(this) + 0x10) + 0x10) == 1; }
bool btkMemoryArray::IsOpen() { return openState != nullptr; }
bool ListeningStream::IsExpired() const { return expired; }
bool btkDNSDomainListFactory::IsOpen() { return handle != nullptr; }
bool _External_Event::IsCreated() { return state != reinterpret_cast<void*>(-1); }
bool btkRegistryFile::IsReadOnly() { return readOnly == nullptr; }
int MOHandles::GetSize() { return size; }
int MOHandles::GetIndex(int index) { return indexTable[index]; }
bool btkNMSRecord::IsInternal() const { return internal == 0xffffffffu; }
bool btkNMSRecord::IsAssociated() const { return internal + 1u > 1u; }
bool btkProperties::PropField::IsProtected() const { return flags & 1; }
bool btkProperties::PropField::IsTransient() const { return (flags >> 1) & 1; }
void** MOHandles::GetHandles() { return static_cast<void**>(handles); }
btkXArray<btkMFSEntry*>* btkMemDir::GetContents() const { return contents; }
xstreambuf* btkICLStream::GetIXStreamBuf() { return streamBuf; }
btkRegistryNodeMap* btkRegistryUnixNode::GetKeyMapRef() const { return reinterpret_cast<btkRegistryNodeMap*>(const_cast<btkRegistryUnixNode::MapStorage*>(&keyMap)); }
btkRegistryDataMap* btkRegistryUnixNode::GetValueMapRef() const { return reinterpret_cast<btkRegistryDataMap*>(const_cast<btkRegistryUnixNode::MapStorage*>(&valueMap)); }
unsigned __int64 btkSelectEvent::GetFILEDESCR() { return reinterpret_cast<unsigned __int64>(fileDescr); }
void* btkMOEvent::GetHANDLE() { return handle; }
void* btkWinHTTPConnection::GetHandle() const { return handle; }
_WINHTTP_PROXY_INFO* btkWinHTTPConnection::GetAutoProxyInfo() const { return reinterpret_cast<_WINHTTP_PROXY_INFO*>(const_cast<char*>(proxyInfo)); }
bool btkWinHTTPConnection::UsesAutoProxy() const { return usesAutoProxy; }
int btkSWLabel::PointRelease() const { return pointRelease; }
int btkSWVersion::PointRelease() const { return pointRelease; }
int btkSWLabel::Version() const { return version; }
int btkSWVersion::Version() const { return version; }
int btkSWLabel::SubVersion() const { return subVersion; }
int btkSWVersion::SubVersion() const { return subVersion; }
int btkSWLabel::RevNum() const { return revNum; }
int btkSWVersion::RevNum() const { return revNum; }
int btkSWLabel::SpinNum() const { return spinNum; }
int btkSWVersion::SpinNum() const { return spinNum; }
unsigned int btkXArrayImpl::_GetSize() const { return size; }
void* btkXArrayImpl::_GetDataPtr() const { return data; }
VersionStyleT btkSWLabel::Style() const { return style; }
VersionStyleT btkSWVersion::Style() const { return style; }
btkSWVersion btkSWLabel::VersionInfo() const { return *reinterpret_cast<btkSWVersion const*>(this); }
btkSWLabel& btkSWLabel::SetVersionInfo(btkSWVersion const& value) {
    *reinterpret_cast<btkSWVersion*>(this) = value;
    return *this;
}
void const* BlobImplT::Data() const { return data; }
unsigned __int64 BlobImplT::Size() const { return size; }
long btkTimeval::sec() const { return seconds; }
void btkTimeval::FromDouble(double value) {
    seconds = static_cast<long>(value);
    reserved = static_cast<int>((value - static_cast<double>(seconds)) * 1000000.0);
}
double btkTimeval::ToDouble() const { return static_cast<double>(seconds) + static_cast<double>(reserved) / 1000000.0; }
__declspec(safebuffers) void btkTimeval::GetTimeOfDay() {
    struct __timeb64 value;
#pragma warning(suppress : 4996)
    _ftime64(&value);
    seconds = static_cast<long>(value.time);
    reserved = static_cast<int>(value.millitm) * 1000;
}
bool btkTimeval::IsInfinite() const { return seconds == 0x7fffffff; }
long btkTimeval::mksec() const { return seconds * 1000000 + reserved; }
long btkTimeval::msec() const { return seconds * 1000 + reserved / 1000; }
long btkTimeval::usecs() const { return seconds * 1000000 + reserved; }
long btkTimeval::nsec() const { return (seconds * 1000000 + reserved) * 1000; }
bool operator==(const btkTimeval& left, const btkTimeval& right) {
    return left.seconds == right.seconds && left.reserved == right.reserved;
}
// Mathcad's operator!= calls this exported equality operator; preserve the call boundary.
__declspec(noinline) bool operator==(const btkTimeval& left, int right) {
    return left.seconds == right && left.reserved == 0;
}
bool operator==(int left, const btkTimeval& right) {
    return right.seconds == left && right.reserved == 0;
}
__declspec(noinline) bool operator!=(const btkTimeval& left, int right) {
    return !(left == right);
}

extern "C" int btkcIStreamGetPort(void* stream) {
    return *reinterpret_cast<int*>(static_cast<char*>(stream) + 8);
}

extern "C" char const* btkcIStreamGetHost(void* stream) {
    return *static_cast<char const**>(stream);
}

extern "C" int btkcOStreamGetPort(void* stream) {
    return *reinterpret_cast<int*>(static_cast<char*>(stream) + 8);
}

extern "C" char const* btkcOStreamGetHost(void* stream) {
    return *static_cast<char const**>(stream);
}

extern "C" int nmsRecArrCount(void* records) {
    return *reinterpret_cast<int*>(static_cast<char*>(records) + 20);
}

extern "C" int Cmp_integers(int const* left, int const* right) { return *left - *right; }

__int64 btkIOStreamBuf::showmanyc() { return 0; }
__int64 btkIStreamBuf::showmanyc() { return 0; }
__int64 btkOStreamBuf::showmanyc() { return 0; }
__int64 btkRandomBuf::showmanyc() { return 0; }

int uuid_mac_address(unsigned char*, unsigned __int64) { return 0; }
bool Process_CanWait(void*) { return true; }
bool Process_CheckZombie(void*) { return false; }
bool btkIPAddressFactory::GetNextHostName(btkString&) { return false; }
bool btkIPAddressFactory::GetNextIPAddress(btkString&) { return false; }
bool btkIPAddressFactory::GetNextSockAddress(sockaddr_in6&) { return false; }
bool ParseASCTimeDate(char const*, btkTime&) { return false; }
bool btkFSPath::ParseOpaque(void*, wchar_t*, wchar_t const*, wchar_t const*) { return false; }
bool btkFSPath::ParseOpaque(void*, wchar_t*, wchar_t const*, char const*) { return false; }
char const* DirList_Name(DIRLIST const& entry) { return entry.name; }
bool btkFSPath::HasHost() const { return static_cast<short>(hostFlags) >= 0; }
bool btkFSPath::HasTail() const { return (static_cast<unsigned int>(tail) >> 31) == 0; }
bool btkFSPath::HasVolume() const { return static_cast<short>(volumeFlags) >= 0; }
bool btkFSPath::IsAbsolute() const { return static_cast<short>(absoluteFlags) >= 0; }
bool btkFSPath::IsRoot() const { return static_cast<short>(absoluteFlags) >= 0 && size == static_cast<short>(rootFlags); }
bool btkFSPath::IsEmpty() const { return size <= 0; }
bool btkFSPath::IsDenormalized() const { return ((denormalized >> 2) & 1) != 0; }
btkICLStream& btkNetThread::SignalStream() { return *reinterpret_cast<btkICLStream*>(reinterpret_cast<char*>(this) + 0x30); }
btkOCLStream& btkNetThread::ControlStream() { return *reinterpret_cast<btkOCLStream*>(reinterpret_cast<char*>(this) + 0xd0); }
void btkOCLStream::DoInit(xstreambuf* value) { buffer = value; }
btkOPipeStream& btkPipedProcess::StdIn() { return *reinterpret_cast<btkOPipeStream*>(reinterpret_cast<char*>(this) + 0x28); }
btkIPipeStream& btkPipedProcess::StdOut() { return *reinterpret_cast<btkIPipeStream*>(reinterpret_cast<char*>(this) + 0xb0); }
bool btkOneIPAddressFactory::Open() { return isOpen = shouldOpen; }
void btkOneIPAddressFactory::Close() { isOpen = false; }
bool btkMemoryArray::GetInfo(unsigned int index, void*& info) {
    if (index >= count) {
        return false;
    }
    void* cluster = clusters[index];
    if (cluster == nullptr) {
        return false;
    }
    info = *static_cast<void**>(cluster);
    return true;
}
bool btkStreamBase::SetBufSize(unsigned __int64) { return false; }
unsigned __int64 btkIOSerializer::SizeOf(signed char value) { return vtable->sizeOfSignedChar(this, value); }
unsigned __int64 btkIOSerializer::SizeOf(char value) { return vtable->sizeOfChar(this, value); }
unsigned __int64 btkIOSerializer::SizeOf(short value) { return vtable->sizeOfShort(this, value); }
unsigned __int64 btkIOSerializer::SizeOf(int value) { return vtable->sizeOfInt(this, value); }
unsigned __int64 btkIOSerializer::SizeOf(__int64 value) { return vtable->sizeOfLongLong(this, value); }
unsigned __int64 btkIOSerializer::SizeOf(double value) { return vtable->sizeOfDouble(this, value); }
unsigned __int64 btkIOSerializer::SizeOf(char const* value) { return vtable->sizeOfCString(this, value); }
unsigned __int64 btkStreamBase::SizeOf(signed char value) { return serializer->SizeOf(value); }
unsigned __int64 btkStreamBase::SizeOf(char value) { return serializer->SizeOf(value); }
unsigned __int64 btkStreamBase::SizeOf(short value) { return serializer->SizeOf(value); }
unsigned __int64 btkStreamBase::SizeOf(int value) { return serializer->SizeOf(value); }
unsigned __int64 btkStreamBase::SizeOf(__int64 value) { return serializer->SizeOf(value); }
unsigned __int64 btkStreamBase::SizeOf(double value) { return serializer->SizeOf(value); }
unsigned __int64 btkStreamBase::SizeOf(char const* value) { return serializer->SizeOf(value); }
extern "C" bool GetSignalThreadNeeded() { return false; }

#define DEFINE_STREAMBUF_DEFAULTS(type) \
    unsigned __int64 type::GetBufSize() { return 0; } \
    btkBaseEvent* type::GetOutputEvent() { return nullptr; } \
    std::basic_streambuf<char>* type::OnGetTryOBuf() { return nullptr; } \
    unsigned __int64 type::SetBufSize(unsigned __int64) { return 0; }

DEFINE_STREAMBUF_DEFAULTS(xipipebuf)
DEFINE_STREAMBUF_DEFAULTS(xistdbuf)
DEFINE_STREAMBUF_DEFAULTS(xopipebuf)
DEFINE_STREAMBUF_DEFAULTS(xostdbuf)

#undef DEFINE_STREAMBUF_DEFAULTS

btkBaseEvent* xopipebuf::GetInputEvent() { return nullptr; }
std::basic_streambuf<char>* xopipebuf::OnGetTryIBuf() { return nullptr; }
btkBaseEvent* xostdbuf::GetInputEvent() { return nullptr; }
std::basic_streambuf<char>* xostdbuf::OnGetTryIBuf() { return nullptr; }

unsigned __int64 xsocketbuf::GetBufSize() {
    return 0;
}

unsigned __int64 xsocketbuf::SetBufSize(unsigned __int64) {
    return 0;
}
bool xipipebuf::IsITimeout() { return iTimeout; }
bool xsocketbuf::IsITimeout() { return iTimeout; }
bool btkWinHTTPStreamBuf::IsITimeout() { return iTimeout; }

btkBaseEvent* xbrowserstreambuf::GetOutputEvent() { return nullptr; }
std::basic_streambuf<char>* xbrowserstreambuf::OnGetTryOBuf() { return nullptr; }
bool xbrowserstreambuf::IsITimeout() { return iTimeout; }

btkBaseEvent* xfakebuf::GetOutputEvent() { return nullptr; }
unsigned __int64 xfakebuf::GetBufSize() { return 1; }
std::basic_streambuf<char>* xfakebuf::OnGetTryOBuf() { return nullptr; }
bool xfakebuf::IsITimeout() { return false; }
bool xstreambuf::IsITimeout() { return false; }
bool xstreambuf::IsEof() { return eof; }
std::basic_streambuf<char>* xstreambuf::GetBuf() { return buffer; }
// Mathcad masks the EOF status byte to its low bit.
bool btkStreamBase::IsEof() { return isEof & 1; }

template char* std::addressof<char>(char&) noexcept;
template char** std::addressof<char*>(char*&) noexcept;
template btkFSPath** std::addressof<btkFSPath*>(btkFSPath*&) noexcept;
template btkImplLogger** std::addressof<btkImplLogger*>(btkImplLogger*&) noexcept;
template std::string* std::addressof<std::string>(std::string&) noexcept;
template char* std::_Unfancy<char>(char*);
template btkImplLogger** std::_Unfancy<btkImplLogger*>(btkImplLogger**);
template btkFSPath* std::_Unfancy<btkFSPath>(btkFSPath*);
template char*& std::forward<char*&>(char*&);
template btkFSPath*& std::forward<btkFSPath*&>(btkFSPath*&);
template btkFSPath&& std::forward<btkFSPath>(btkFSPath&);
template btkImplLogger*&& std::forward<btkImplLogger*>(btkImplLogger*&);
template std::size_t std::_Get_size_of_n<true>(std::size_t);
template std::size_t std::_Convert_size<std::size_t, std::size_t>(std::size_t) noexcept;
template btkAutoPtr<char, btkStrAllocatorBase>&& std::move<btkAutoPtr<char, btkStrAllocatorBase>&>(btkAutoPtr<char, btkStrAllocatorBase>&) noexcept;
template const BaselibStringTreeValue* std::addressof<const BaselibStringTreeValue>(const BaselibStringTreeValue&) noexcept;
template BaselibStringTreeNode** std::addressof<BaselibStringTreeNode*>(BaselibStringTreeNode*&) noexcept;
template BaselibStringTreePair* std::addressof<BaselibStringTreePair>(BaselibStringTreePair&) noexcept;
template std::_Container_proxy* std::addressof<std::_Container_proxy>(std::_Container_proxy&) noexcept;
template BaselibStringValue* std::addressof<BaselibStringValue>(BaselibStringValue&) noexcept;
template BaselibStringTree* std::addressof<BaselibStringTree>(BaselibStringTree&) noexcept;
template BaselibStringTreeValue* std::addressof<BaselibStringTreeValue>(BaselibStringTreeValue&) noexcept;
template std::basic_stringbuf<char>* std::addressof<std::basic_stringbuf<char>>(std::basic_stringbuf<char>&) noexcept;
template void std::_Construct_in_place<char*, char*&>(char*&, char*&);
template void std::_Construct_in_place<char*, char* const&>(char*&, char* const&);
template void std::_Construct_in_place<BaselibStringTreeNode*, BaselibStringTreeNode*&>(BaselibStringTreeNode*&, BaselibStringTreeNode*&);
template void std::_Construct_in_place<BaselibStringTreeNode*, BaselibStringTreeNode* const&>(BaselibStringTreeNode*&, BaselibStringTreeNode* const&);
template void std::_Construct_in_place<btkFSPath*, btkFSPath*&>(btkFSPath*&, btkFSPath*&);
template void std::_Construct_in_place<btkImplLogger*, btkImplLogger* const&>(btkImplLogger*&, btkImplLogger* const&);
template void std::_Destroy_in_place<char*>(char*&);
template void std::_Destroy_in_place<BaselibStringTreeNode*>(BaselibStringTreeNode*&);
template void std::_Destroy_in_place<btkFSPath*>(btkFSPath*&);
template void std::_Destroy_range<std::allocator<btkImplLogger*>>(btkImplLogger**, btkImplLogger** const, std::allocator<btkImplLogger*>&) noexcept;
template btkFSPath** std::_Uninitialized_backout<btkFSPath**>::_Release();
template btkImplLogger** std::_Uninitialized_backout_al<std::allocator<btkImplLogger*>>::_Release();
template std::_Uninitialized_backout<btkFSPath**>::_Uninitialized_backout(btkFSPath**);
template std::_Uninitialized_backout_al<std::allocator<btkImplLogger*>>::_Uninitialized_backout_al(btkImplLogger**, std::allocator<btkImplLogger*>&);
template void std::_Uninitialized_backout<btkFSPath**>::_Emplace_back<btkFSPath*&>(btkFSPath*&);
template void std::_Uninitialized_backout_al<std::allocator<btkImplLogger*>>::_Emplace_back<btkImplLogger*>(btkImplLogger*&&);
template std::_Uninitialized_backout<btkFSPath**>::~_Uninitialized_backout();
template std::_Uninitialized_backout_al<std::allocator<btkImplLogger*>>::~_Uninitialized_backout_al();
template void std::_Adl_verify_range<btkFSPath**, btkFSPath**>(btkFSPath** const&, btkFSPath** const&);
template btkFSPath** std::_Copy_memmove<btkFSPath**, btkFSPath**>(btkFSPath**, btkFSPath**, btkFSPath**);
template btkImplLogger** std::_Copy_memmove<btkImplLogger**, btkImplLogger**>(btkImplLogger**, btkImplLogger**, btkImplLogger**);
template std::size_t const& std::min<std::size_t>(std::size_t const&, std::size_t const&);
template std::_Facet_base*& std::forward<std::_Facet_base*&>(std::_Facet_base*&) noexcept;
template std::basic_ostream<char>& std::endl<char, std::char_traits<char>>(std::basic_ostream<char>&);
template std::basic_ostream<char>& std::ends<char, std::char_traits<char>>(std::basic_ostream<char>&);
template void std::_Pocma<std::allocator<BaselibStringTreeNode>>(std::allocator<BaselibStringTreeNode>&, std::allocator<BaselibStringTreeNode>&) noexcept;
template void std::_Seek_wrapped<btkFSPath**, btkFSPath**>(btkFSPath**&, btkFSPath**&&);
template btkFSPath** std::_Uninitialized_value_construct_n_unchecked1<btkFSPath**, std::size_t>(btkFSPath**, std::size_t);
template void std::_Deallocate_plain<std::allocator<std::_Container_proxy>>(std::allocator<std::_Container_proxy>&, std::_Container_proxy* const) noexcept;
template void std::_Delete_plain_internal<std::allocator<std::_Container_proxy>>(std::allocator<std::_Container_proxy>&, std::_Container_proxy* const) noexcept;
template void BaselibStringTreeNodeType::_Freenode0<std::allocator<BaselibStringTreeNodeType>>(std::allocator<BaselibStringTreeNodeType>&, BaselibStringTreeNodeType*) noexcept;
template int btkMemCmp<char>(const char*, const char*, std::size_t);
template char* btkMemCopy<char>(char*, const char*, std::size_t);
template wchar_t* btkMemCopy<wchar_t>(wchar_t*, const wchar_t*, std::size_t);
template char* btkMemMove<char>(char*, const char*, std::size_t);
template wchar_t* btkMemMove<wchar_t>(wchar_t*, const wchar_t*, std::size_t);
using BaselibStringTreeTraits = std::_Tmap_traits<std::string, std::string, std::less<std::string>, std::allocator<BaselibStringTreePair>, false>;
template BaselibStringTreeNode*& std::forward<BaselibStringTreeNode*&>(BaselibStringTreeNode*&) noexcept;
template btkFSPath*& std::forward<btkFSPath*&>(btkFSPath*&) noexcept;
template char* const& std::forward<char* const&>(char* const&) noexcept;
template BaselibStringTreeNode* const& std::forward<BaselibStringTreeNode* const&>(BaselibStringTreeNode* const&) noexcept;
template btkImplLogger* const& std::forward<btkImplLogger* const&>(btkImplLogger* const&) noexcept;
template const std::less<std::string>& std::forward<const std::less<std::string>&>(const std::less<std::string>&) noexcept;
template const std::piecewise_construct_t& std::forward<const std::piecewise_construct_t&>(const std::piecewise_construct_t&) noexcept;
template const std::allocator<char>& std::forward<const std::allocator<char>&>(const std::allocator<char>&) noexcept;
template btkFSPath**&& std::forward<btkFSPath**>(btkFSPath**&) noexcept;
template BaselibStringTreeNode*&& std::forward<BaselibStringTreeNode*>(BaselibStringTreeNode*&) noexcept;
template std::_Container_base12*&& std::forward<std::_Container_base12*>(std::_Container_base12*&) noexcept;
template btkImplLogger*&& std::forward<btkImplLogger*>(btkImplLogger*&) noexcept;
template std::_Zero_then_variadic_args_t&& std::forward<std::_Zero_then_variadic_args_t>(std::_Zero_then_variadic_args_t&) noexcept;
template std::allocator<char>&& std::forward<std::allocator<char>>(std::allocator<char>&) noexcept;
template std::string&& std::forward<std::string>(std::string&) noexcept;
template std::tuple<std::string&&>&& std::forward<std::tuple<std::string&&>>(std::tuple<std::string&&>&) noexcept;
template std::tuple<>&& std::forward<std::tuple<>>(std::tuple<>&) noexcept;
template btkFSPath&& std::forward<btkFSPath>(btkFSPath&) noexcept;
template bool&& std::forward<bool>(bool&) noexcept;
template auto std::_To_address<btkFSPath**>(btkFSPath** const&) noexcept;
template auto std::_To_address<btkImplLogger**>(btkImplLogger** const&) noexcept;
template decltype(auto) std::_Get_unwrapped<btkFSPath** const&>(btkFSPath** const&) noexcept;
template decltype(auto) std::_Get_unwrapped<btkImplLogger** const&>(btkImplLogger** const&) noexcept;
template BaselibStringTreeNode* std::exchange<BaselibStringTreeNode*, std::nullptr_t>(BaselibStringTreeNode*&, std::nullptr_t&&) noexcept;
template std::_Container_proxy* std::exchange<std::_Container_proxy*, std::nullptr_t>(std::_Container_proxy*&, std::nullptr_t&&) noexcept;
template std::_Facet_base* std::exchange<std::_Facet_base*, std::nullptr_t>(std::_Facet_base*&, std::nullptr_t&&) noexcept;
template BaselibStringTreeNode* std::exchange<BaselibStringTreeNode*, BaselibStringTreeNode*&>(BaselibStringTreeNode*&, BaselibStringTreeNode*&) noexcept;
template char* const& std::max<char*>(char* const&, char* const&);
template std::size_t const& std::max<std::size_t>(std::size_t const&, std::size_t const&);
template void std::_Construct_in_place<std::_Container_proxy, std::_Container_base12*>(std::_Container_proxy&, std::_Container_base12*&&);
template std::_Container_proxy* std::_Unfancy<std::_Container_proxy>(std::_Container_proxy*);
template btkImplLogger** std::_Unfancy_maybe_null<btkImplLogger*>(btkImplLogger**);
template auto std::_Idl_distance<btkFSPath**, btkFSPath**>(btkFSPath** const&, btkFSPath** const&);
template std::tuple<> std::forward_as_tuple<>();
template std::tuple<std::string&&> std::forward_as_tuple<std::string>(std::string&&);
