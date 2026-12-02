// Small members of rtlcoremt.dll: equality operators that always report inequality, the empty hooks of the
// single-consumer queue, and the system-size getters, which read one global each.

#include <intrin.h>

class btkNonCopyable {
private:
    bool operator==(btkNonCopyable const& other);
};

struct btkLibCtx {
public:
    bool operator==(btkLibCtx const& other) const;
};

class btkMPSCQueueBase {
protected:
    virtual void DoSetNonEmpty(int count);

private:
    virtual void ResetNonEmpty();
    virtual void SetAlmostEmpty();
    virtual bool SetEmpty();
};

class btkMPSCQueueImpl : public btkMPSCQueueBase {
private:
    virtual void DoResetNonEmpty();
    virtual void DoSetEmpty();
    virtual void OnEmpty();
    virtual void SetAlmostEmpty();

    unsigned char reserved[0x18];
    int almostEmptyCount;
};

bool btkNonCopyable::operator==(btkNonCopyable const& other)
{
    (void)other;
    return false;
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

extern "C" {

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

}
