#include <windows.h>

// Synchronization wrappers of rtlcoremt.dll. Each keeps a state byte at offset 0; the bits set in 0xa0
// name the kind of primitive the object owns. Every wrapper has placement operators that return the
// address they are given and do nothing on delete.

class btkCondVariable {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnCV() const;
    bool IsInitialized() const;
    CONDITION_VARIABLE* GetCV() const;

private:
    bool operator==(btkCondVariable const& other);
    unsigned __int64 state;
    void* handle;
};

class btkReRWLock {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool IsInitialized() const;

private:
    bool operator==(btkReRWLock const& other);
    unsigned char state;
};

class btkSRWLock {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnRWLock() const;
    bool IsInitialized() const;
    SRWLOCK* GetRWLock() const;

private:
    bool operator==(btkSRWLock const& other);
    unsigned __int64 state;
    void* handle;
};

class btkThrMutex {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnMutex() const;
    bool IsInitialized() const;
    CRITICAL_SECTION* GetMutex() const;

private:
    bool operator==(btkThrMutex const& other);
    unsigned __int64 state;
    void* handle;
};

class btkTlsKey {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
    bool DoesOwnKey() const;
    bool IsInitialized() const;
    unsigned long GetKey() const;

private:
    bool operator==(btkTlsKey const& other);
    unsigned char state;
    unsigned long handle;
};

void* btkCondVariable::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkCondVariable::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkReRWLock::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkReRWLock::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkSRWLock::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkSRWLock::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkThrMutex::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkThrMutex::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

void* btkTlsKey::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

void btkTlsKey::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

bool btkCondVariable::DoesOwnCV() const
{
    return (state & 0xa0) == 0xa0;
}

bool btkCondVariable::IsInitialized() const
{
    return (state & 0x80) != 0;
}

bool btkReRWLock::IsInitialized() const
{
    unsigned __int64 flags = *reinterpret_cast<unsigned __int64 const*>(this);
    return (flags >> 7) & 1;
}

bool btkTlsKey::DoesOwnKey() const
{
    return (state & 0xa0) == 0xa0;
}

bool btkSRWLock::IsInitialized() const
{
    return (state & 0x80) != 0;
}

bool btkThrMutex::IsInitialized() const
{
    return (state & 0x80) != 0;
}

bool btkTlsKey::IsInitialized() const
{
    unsigned __int64 flags = *reinterpret_cast<unsigned __int64 const*>(this);
    return (flags >> 7) & 1;
}

unsigned long btkTlsKey::GetKey() const
{
    unsigned __int64 flags = *reinterpret_cast<unsigned __int64 const*>(this);
    if ((flags & 0x81) == 0x80) {
        unsigned int key = *reinterpret_cast<unsigned int const*>(reinterpret_cast<unsigned char const*>(this) + 8);
        if (flags & 4) {
            return key;
        }
        return *reinterpret_cast<unsigned int const*>(static_cast<unsigned __int64>(key) + 8);
    }
    return static_cast<unsigned long>(-1);
}

bool btkThrMutex::DoesOwnMutex() const
{
    return (state & 0xa0) == 0xa0;
}

bool btkSRWLock::DoesOwnRWLock() const
{
    return (state & 0xa0) == 0xa0;
}

// The handle is either the object itself (bit 4 set) or a pointer to a holder whose handle is at +8.
CONDITION_VARIABLE* btkCondVariable::GetCV() const
{
    if ((state & 0x81) == 0x80) {
        if (state & 4) {
            return static_cast<CONDITION_VARIABLE*>(handle);
        }
        return static_cast<CONDITION_VARIABLE*>(static_cast<void**>(handle)[1]);
    }
    return nullptr;
}

CRITICAL_SECTION* btkThrMutex::GetMutex() const
{
    if ((state & 0x81) == 0x80) {
        if (state & 4) {
            return static_cast<CRITICAL_SECTION*>(handle);
        }
        return static_cast<CRITICAL_SECTION*>(static_cast<void**>(handle)[1]);
    }
    return nullptr;
}

SRWLOCK* btkSRWLock::GetRWLock() const
{
    if ((state & 0x81) != 0x80) {
        return nullptr;
    }
    if (state & 4) {
        return static_cast<SRWLOCK*>(handle);
    }
    if (state & 2) {
        return static_cast<SRWLOCK*>(static_cast<void**>(handle)[1]);
    }
    return nullptr;
}

bool btkCondVariable::operator==(btkCondVariable const& other)
{
    (void)other;
    return false;
}

bool btkReRWLock::operator==(btkReRWLock const& other)
{
    (void)other;
    return false;
}

bool btkSRWLock::operator==(btkSRWLock const& other)
{
    (void)other;
    return false;
}

bool btkThrMutex::operator==(btkThrMutex const& other)
{
    (void)other;
    return false;
}

bool btkTlsKey::operator==(btkTlsKey const& other)
{
    (void)other;
    return false;
}
