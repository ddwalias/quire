// Small members of rtlcoremt.dll: equality operators that always report inequality, the empty hooks of the
// single-consumer queue, and the system-size getters, which read one global each.

#include <intrin.h>

extern "C" long mem_helper_24700(long volatile* value);

class btkNonCopyable {
private:
    bool operator==(btkNonCopyable const& other);
};

struct btkLibCtx {
public:
    btkLibCtx(btkLibCtx const& other);
    static btkLibCtx* GetCurrent();
    bool operator==(btkLibCtx const& other) const;
    void Retain();

private:
    unsigned char reserved[0x20];
    long refCount;
    unsigned char reserved0[0x48 - 0x24];
    unsigned __int64 cache0;
    unsigned __int64 cache1;
    unsigned __int64 cache2;
    unsigned __int64 cache3;
    unsigned char reserved1[0x168 - 0x68];
    unsigned __int64 tail0;
    unsigned __int64 tail1;
};

template <typename T>
class BaseInfoT {
public:
    static void* operator new(unsigned __int64 size, void* where);
    static void operator delete(void* pointer, void* where);
};

struct btkSysAllocatorBase;

struct BtkMpscSetNonEmptyDispatch {
    virtual void Reserved();
    virtual int SetNonEmpty(void* node, bool& flag);
};

extern "C" btkLibCtx* current_lib_ctx = nullptr;

class btkMPSCQueueBase {
public:
    struct Node;
    btkMPSCQueueBase& operator=(btkMPSCQueueBase const& other);

protected:
    virtual void DoSetNonEmpty(int count);
    virtual int OnNonEmpty(Node* node);

private:
    virtual int SetNonEmpty(Node* node, bool& flag);
    virtual void ResetNonEmpty();
    virtual void SetAlmostEmpty();
    virtual bool SetEmpty();

    // Queue state after the vtable pointer; the derived queue counts from the end of this block.
    unsigned __int64 state[3];
};

class btkMPSCQueueImpl : public btkMPSCQueueBase {
public:
    btkMPSCQueueImpl& operator=(btkMPSCQueueImpl&& other);
    btkMPSCQueueImpl& operator=(btkMPSCQueueImpl const& other);

private:
    virtual void DoResetNonEmpty();
    virtual void DoSetEmpty();
    virtual void OnEmpty();
    virtual void SetAlmostEmpty();
    virtual int SetNonEmpty(Node* node, bool& flag);

    int almostEmptyCount;
    unsigned char waitingCount;
    unsigned char hasWaiters;
};

btkMPSCQueueImpl& btkMPSCQueueImpl::operator=(btkMPSCQueueImpl const& other)
{
    btkMPSCQueueBase::operator=(other);
    almostEmptyCount = other.almostEmptyCount;
    waitingCount = other.waitingCount;
    hasWaiters = other.hasWaiters;
    return *this;
}

btkMPSCQueueImpl& btkMPSCQueueImpl::operator=(btkMPSCQueueImpl&& other)
{
    btkMPSCQueueBase::operator=(other);
    almostEmptyCount = other.almostEmptyCount;
    waitingCount = other.waitingCount;
    hasWaiters = other.hasWaiters;
    return *this;
}

btkMPSCQueueBase& btkMPSCQueueBase::operator=(btkMPSCQueueBase const& other)
{
    state[0] = other.state[0];
    state[1] = other.state[1];
    state[2] = other.state[2];
    return *this;
}

bool btkNonCopyable::operator==(btkNonCopyable const& other)
{
    (void)other;
    return false;
}

btkLibCtx* btkLibCtx::GetCurrent()
{
    return current_lib_ctx;
}

btkLibCtx::btkLibCtx(btkLibCtx const& other)
{
    (void)other;
    cache0 = 0;
    cache1 = 0;
    cache2 = 0;
    cache3 = 0;
    tail0 = 0;
    tail1 = 0;
}

void btkLibCtx::Retain()
{
    mem_helper_24700(&refCount);
}

bool btkLibCtx::operator==(btkLibCtx const& other) const
{
    (void)other;
    return false;
}

void btkMPSCQueueBase::DoSetNonEmpty(int count)
{
    (void)count;
}

int btkMPSCQueueBase::OnNonEmpty(Node* node)
{
    (void)node;
    return -1;
}

int btkMPSCQueueBase::SetNonEmpty(Node* node, bool& flag)
{
    return reinterpret_cast<BtkMpscSetNonEmptyDispatch*>(this)->SetNonEmpty(node, flag);
}

void btkMPSCQueueBase::ResetNonEmpty()
{
}

void btkMPSCQueueBase::SetAlmostEmpty()
{
}

bool btkMPSCQueueBase::SetEmpty()
{
    return true;
}

void btkMPSCQueueImpl::DoResetNonEmpty()
{
}

void btkMPSCQueueImpl::DoSetEmpty()
{
}

void btkMPSCQueueImpl::OnEmpty()
{
}

void btkMPSCQueueImpl::SetAlmostEmpty()
{
    _InterlockedIncrement(reinterpret_cast<long volatile*>(&almostEmptyCount));
}

int btkMPSCQueueImpl::SetNonEmpty(Node* node, bool& flag)
{
    if (_InterlockedExchangeAdd(reinterpret_cast<long volatile*>(&almostEmptyCount), -1) != 1) {
        return -1;
    }
    flag = true;
    return reinterpret_cast<BtkMpscSetNonEmptyDispatch*>(this)->SetNonEmpty(node, flag);
}

template <typename T>
void* BaseInfoT<T>::operator new(unsigned __int64 size, void* where)
{
    (void)size;
    return where;
}

template <typename T>
void BaseInfoT<T>::operator delete(void* pointer, void* where)
{
    (void)pointer;
    (void)where;
}

template class BaseInfoT<struct btkSysAllocatorBase>;

extern "C" {

unsigned char unicode_disabled_flag[8] = { 1, 0, 0, 0, 0, 0, 1, 0 };

int btkUnicodeIsEnabled(void)
{
    return unicode_disabled_flag[0] == 0;
}

unsigned __int64 total_mem_size;
unsigned __int64 available_mem_size;
unsigned __int64 default_thread_stack_size;
unsigned __int64 boot_time;
unsigned __int64 min_thread_stack_size = 0x10000;

unsigned __int64 btkGetTotalMemSize(void)
{
    return total_mem_size;
}

unsigned __int64 btkGetAvailableMemSize(void)
{
    return available_mem_size;
}

unsigned __int64 btkGetDefaultThreadStackSize(void)
{
    return default_thread_stack_size;
}

unsigned __int64 btkGetBootTime(void)
{
    return boot_time;
}

unsigned __int64 btkGetMinThreadStackSize(void)
{
    return min_thread_stack_size;
}


unsigned short* btk_wcpcpy(unsigned short* destination, unsigned short const* source)
{
    unsigned short current = *source;
    *destination = current;
    if (current != 0) {
        __int64 const sourceOffset = reinterpret_cast<__int64>(source) - reinterpret_cast<__int64>(destination);
        do {
            ++destination;
            // Volatile preserves the original overlapping source/destination base-index load encoding.
            current = *reinterpret_cast<volatile unsigned short const*>(reinterpret_cast<__int64>(destination) + sourceOffset);
            *destination = current;
        } while (current != 0);
    }
    return destination;
}

}
