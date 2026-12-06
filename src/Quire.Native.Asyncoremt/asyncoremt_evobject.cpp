// btkEvObject, btkEvBaseHandler and btkEvCompletionQueue members of asyncoremt.dll that read only their own fields.

enum BtkErrorT {};
struct EvEventT;
class btkEvHandler;

class btkLogger;

class btkEvObject {
protected:
    virtual bool CanNotifyDirectly() const;
    bool IsActive() const;
    int IsEvqMask(int mask) const;
    int IsEvsMask(int mask) const;
    void SetEvqMask(int mask);
    void SetEvsMask(int mask);
    void ClearEvqMask(int mask);
    void ClearEvsMask(int mask);
private:
    virtual btkLogger* GetBaseLogger() const;
    char reserved[0x8];
    int evsMask;
    char reserved2[0x34];
    int evqMask;
    char reserved3[0x10];
    int activeCount;
};

bool btkEvObject::CanNotifyDirectly() const
{
    return false;
}

btkLogger* btkEvObject::GetBaseLogger() const
{
    return nullptr;
}

bool btkEvObject::IsActive() const
{
    return activeCount > 0;
}

int btkEvObject::IsEvqMask(int mask) const
{
    return (evqMask & mask) != 0;
}

int btkEvObject::IsEvsMask(int mask) const
{
    return (evsMask & mask) != 0;
}

void btkEvObject::SetEvqMask(int mask)
{
    evqMask |= mask;
}

void btkEvObject::SetEvsMask(int mask)
{
    evsMask |= mask;
}

void btkEvObject::ClearEvqMask(int mask)
{
    evqMask &= ~mask;
}

void btkEvObject::ClearEvsMask(int mask)
{
    evsMask &= ~mask;
}

class btkEvBaseHandler {
public:
    EvEventT* GetEvent() const;
private:
    bool operator==(btkEvBaseHandler const&);
    virtual bool DoDisableLow();
    virtual bool DoEnableLow(bool);
    char reserved[0x8];
    EvEventT* event;
};

EvEventT* btkEvBaseHandler::GetEvent() const
{
    return event;
}

bool btkEvBaseHandler::operator==(btkEvBaseHandler const&)
{
    return false;
}

bool btkEvBaseHandler::DoDisableLow()
{
    return false;
}

bool btkEvBaseHandler::DoEnableLow(bool)
{
    return false;
}

class btkEvCompletionQueue {
public:
    unsigned __int64 GetFailID() const;
    btkEvHandler* GetQueHandler() const;
private:
    bool operator==(btkEvCompletionQueue const&);
    char reserved[0x8];
    unsigned __int64 failId;
    btkEvHandler* queHandler;
};

unsigned __int64 btkEvCompletionQueue::GetFailID() const
{
    return failId;
}

btkEvHandler* btkEvCompletionQueue::GetQueHandler() const
{
    return queHandler;
}

bool btkEvCompletionQueue::operator==(btkEvCompletionQueue const&)
{
    return false;
}
