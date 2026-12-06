// btkEvSinkRegistry and the move constructors of the sink records of asyncoremt.dll. A sink entry is 0x20 bytes: its
// handler at +0, its id at +8 and its context at +0x10.

class btkEvHandler;

struct btkEvSinkEntry {
    btkEvHandler* handler;
    unsigned short id;
    char reserved[0x6];
    void* context;
    char reserved2[0x8];
};

class btkEvSinkRegistry {
public:
    bool SinkExists(btkEvHandler const* handler, void const* context) const;
private:
    void* reserved;
    btkEvSinkEntry* begin;
    btkEvSinkEntry* end;
    void* reserved2;
    unsigned int reserved3;
};

bool btkEvSinkRegistry::SinkExists(btkEvHandler const* handler, void const* context) const
{
    for (btkEvSinkEntry const* entry = begin; entry != end; ++entry) {
        if (entry->handler == handler && entry->context == context) {
            return true;
        }
    }
    return false;
}

struct VoidCtxSinkT {
    VoidCtxSinkT(VoidCtxSinkT&&);
private:
    void* first;
    unsigned int id;
    void* second;
    void* third;
};

VoidCtxSinkT::VoidCtxSinkT(VoidCtxSinkT&& other) : first(other.first), id(other.id), second(other.second), third(other.third)
{
    other.first = nullptr;
    other.third = nullptr;
}

struct MsgCtxSinkT {
    MsgCtxSinkT(MsgCtxSinkT&&);
private:
    void* first;
    unsigned int id;
    void* second;
    void* third;
};

MsgCtxSinkT::MsgCtxSinkT(MsgCtxSinkT&& other) : first(other.first), id(other.id), second(other.second), third(other.third)
{
    other.first = nullptr;
    other.second = nullptr;
    other.third = nullptr;
}
